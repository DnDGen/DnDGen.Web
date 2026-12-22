// Runs the website integration tests against this checkout's APIs, all running locally.
// Needs the .NET SDK, and azurite and azure-functions-core-tools@4 installed globally.
// Usage (from dndgen-web): npm run test:integration:local -- <extra ng test arguments>
import { execSync, spawn, spawnSync } from 'node:child_process';
import { closeSync, mkdirSync, mkdtempSync, openSync, readFileSync, rmSync } from 'node:fs';
import { freemem, tmpdir, totalmem } from 'node:os';
import { join, resolve } from 'node:path';
import apis from '../local-apis.json' with { type: 'json' };

const windows = process.platform === 'win32';
const website = resolve(import.meta.dirname, '..');
const work = mkdtempSync(join(tmpdir(), 'dndgen-local-apis-'));
const running = [];

const usedMemory = () => totalmem() - freemem();
const startMemory = usedMemory();
let peakMemory = startMemory;
const sampler = setInterval(() => (peakMemory = Math.max(peakMemory, usedMemory())), 1000);

const started = Date.now();
const report = step => console.log(`[local-apis] ${step} at ${Math.round((Date.now() - started) / 1000)}s`);

function start(name, command, cwd, env = {}) {
  const log = join(work, `${name}.log`);
  const output = openSync(log, 'w');
  const child = spawn(command, { cwd, env: { ...process.env, ...env }, shell: true, detached: !windows, stdio: ['ignore', output, output] });
  closeSync(output);
  running.push(child);
  return { log, child };
}

function stopAll() {
  clearInterval(sampler);
  for (const child of running) {
    try {
      if (windows) execSync(`taskkill /T /F /PID ${child.pid}`, { stdio: 'ignore' });
      else process.kill(-child.pid);
    } catch {
      // Already stopped.
    }
  }
}

async function waitFor(api, timeoutSeconds = 120) {
  const deadline = Date.now() + timeoutSeconds * 1000;
  while (Date.now() < deadline && api.child.exitCode === null) {
    if (readFileSync(api.log, 'utf8').includes('Worker process started and initialized')) return;
    await new Promise(done => setTimeout(done, 1000));
  }
  console.log(readFileSync(api.log, 'utf8'));
  throw new Error(`${api.project} did not start`);
}

process.on('SIGINT', () => { stopAll(); process.exit(130); });

let status = 1;
try {
  // One at a time, because the projects share DnDGen.Api.
  for (const { project } of apis) {
    execSync(`dotnet publish "${join(website, '..', project)}" --configuration Release --output "${join(work, project)}" --verbosity quiet --nologo`,
      { stdio: 'inherit' });
  }
  report('APIs published');

  mkdirSync(join(work, 'azurite'));
  start('azurite', `azurite --silent --location "${join(work, 'azurite')}"`, work);

  const functionApps = apis.map(api => ({
    ...api,
    ...start(api.project, `func start --port ${api.port} --cors "*"`, join(work, api.project), {
      AzureWebJobsStorage: 'UseDevelopmentStorage=true',
      FUNCTIONS_WORKER_RUNTIME: 'dotnet-isolated',
    }),
  }));
  for (const api of functionApps) await waitFor(api);
  report('APIs started');

  const tests = spawnSync(['npm', 'run', 'test:integration:ci', '--', ...process.argv.slice(2)].join(' '),
    { cwd: website, env: { ...process.env, LOCAL_APIS: 'true' }, stdio: 'inherit', shell: true });
  report('Tests finished');
  status = tests.status ?? 1;

  const filtered = process.argv.some(arg => arg.startsWith('--filter'));
  // Guards against a redirect that silently stops working, leaving the tests on the live APIs.
  for (const api of functionApps) {
    const requests = readFileSync(api.log, 'utf8').split("Executing 'Functions.").length - 1;
    console.log(`[local-apis] ${api.project} handled ${requests} requests`);
    // A filtered run need not touch every API.
    if (requests === 0 && !filtered) {
      console.error(`[local-apis] ${api.project} was never called`);
      status = 1;
    }
  }
  if (status !== 0) {
    for (const api of functionApps) {
      const errors = readFileSync(api.log, 'utf8').split('\n').filter(line => /exception|\berror\b|fail/i.test(line));
      if (errors.length) console.log(`--- ${api.project} ---\n${errors.slice(0, 20).join('\n')}`);
    }
  }
  console.log(`[local-apis] Peak extra memory: ${((peakMemory - startMemory) / 2 ** 30).toFixed(1)} GiB of ${(totalmem() / 2 ** 30).toFixed(1)} GiB`);
} finally {
  stopAll();
  try {
    rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 500 });
  } catch {
    // A stopping process can still hold a file; the temp folder is harmless.
  }
}
process.exit(status);
