// Runs the website integration tests against this checkout's APIs, running locally.
// Needs the .NET SDK, and azurite and azure-functions-core-tools@4 installed globally.
// Usage (from dndgen-web): npm run test:integration:local -- [--api=RollGen] <extra ng test arguments>
// With --api, starts only that API, the Web API (which serves the view models) and any it alsoNeeds in
// local-apis.json, and runs only that API's tests.
import { execSync, spawn, spawnSync } from 'node:child_process';
import { closeSync, mkdirSync, mkdtempSync, openSync, readFileSync, rmSync } from 'node:fs';
import { freemem, tmpdir, totalmem } from 'node:os';
import { join, resolve } from 'node:path';
import allApis from '../local-apis.json' with { type: 'json' };

const args = process.argv.slice(2);
const apiArg = args.find(arg => arg.startsWith('--api='));
const testArgs = args.filter(arg => arg !== apiArg);
const onlyApi = apiArg?.slice('--api='.length);

let apis = allApis;
let testScript = 'test:integration:ci';
if (onlyApi) {
  const chosen = allApis.find(api => api.project === `DnDGen.Api.${onlyApi}`);
  if (!chosen || onlyApi === 'Web') throw new Error(`--api must name a generator API, such as RollGen, not ${onlyApi}`);
  // Some pages also call another generator API: the dungeon page validates its encounters with EncounterGen.
  const wanted = [chosen.project, 'DnDGen.Api.Web', ...(chosen.alsoNeeds ?? [])];
  apis = allApis.filter(api => wanted.includes(api.project));
  testScript += `:${onlyApi.toLowerCase()}`;
}

const windows = process.platform === 'win32';
const website = resolve(import.meta.dirname, '..');
const temp = tmpdir();
const workPrefix = join(temp, 'dndgen-local-apis-');
const work = mkdtempSync(workPrefix);
const running = [];

const usedMemory = () => totalmem() - freemem();
const startMemory = usedMemory();
let peakMemory = startMemory;
const sampleMemory = () => {
  const used = usedMemory();
  peakMemory = Math.max(peakMemory, used);
};
const sampler = setInterval(sampleMemory, 1000);
const gibibytes = bytes => (bytes / 2 ** 30).toFixed(1);

const started = Date.now();
const report = step => {
  const elapsed = Date.now() - started;
  const seconds = Math.round(elapsed / 1000);
  console.log(`[local-apis] ${step} at ${seconds}s`);
};

function start(name, command, cwd, env = {}) {
  const log = join(work, `${name}.log`);
  const output = openSync(log, 'w');
  const childEnv = { ...process.env, ...env };
  const child = spawn(command, { cwd, env: childEnv, shell: true, detached: !windows, stdio: ['ignore', output, output] });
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
    const output = readFileSync(api.log, 'utf8');
    if (output.includes('Worker process started and initialized')) return;
    await new Promise(done => setTimeout(done, 1000));
  }
  const output = readFileSync(api.log, 'utf8');
  console.log(output);
  throw new Error(`${api.project} did not start`);
}

process.on('SIGINT', () => { stopAll(); process.exit(130); });

let status = 1;
try {
  // One at a time, because the projects share DnDGen.Api.
  for (const { project } of apis) {
    const source = join(website, '..', project);
    const published = join(work, project);
    execSync(`dotnet publish "${source}" --configuration Release --output "${published}" --verbosity quiet --nologo`,
      { stdio: 'inherit' });
  }
  report('APIs published');

  const azuriteData = join(work, 'azurite');
  mkdirSync(azuriteData);
  start('azurite', `azurite --silent --location "${azuriteData}"`, work);

  const functionApps = apis.map(api => {
    const published = join(work, api.project);
    const app = start(api.project, `func start --port ${api.port} --cors "*"`, published, {
      AzureWebJobsStorage: 'UseDevelopmentStorage=true',
      FUNCTIONS_WORKER_RUNTIME: 'dotnet-isolated',
    });
    return { ...api, ...app };
  });
  for (const api of functionApps) await waitFor(api);
  report('APIs started');

  const testCommand = ['npm', 'run', testScript, '--', ...testArgs].join(' ');
  const testEnv = { ...process.env, LOCAL_APIS: 'true' };
  const tests = spawnSync(testCommand, { cwd: website, env: testEnv, stdio: 'inherit', shell: true });
  report('Tests finished');
  status = tests.status ?? 1;

  const filtered = testArgs.some(arg => arg.startsWith('--filter'));
  // Guards against a redirect that silently stops working, leaving the tests on the live APIs.
  for (const api of functionApps) {
    const output = readFileSync(api.log, 'utf8');
    const requests = output.split("Executing 'Functions.").length - 1;
    console.log(`[local-apis] ${api.project} handled ${requests} requests`);
    // A filtered run need not touch every API.
    if (requests === 0 && !filtered) {
      console.error(`[local-apis] ${api.project} was never called`);
      status = 1;
    }
  }
  if (status !== 0) {
    for (const api of functionApps) {
      const output = readFileSync(api.log, 'utf8');
      const errors = output.split('\n').filter(line => /exception|\berror\b|fail/i.test(line));
      const firstErrors = errors.slice(0, 20).join('\n');
      if (errors.length) console.log(`--- ${api.project} ---\n${firstErrors}`);
    }
  }
  const extraMemory = gibibytes(peakMemory - startMemory);
  const totalMemory = totalmem();
  console.log(`[local-apis] Peak extra memory: ${extraMemory} GiB of ${gibibytes(totalMemory)} GiB`);
} finally {
  stopAll();
  try {
    rmSync(work, { recursive: true, force: true, maxRetries: 5, retryDelay: 500 });
  } catch {
    // A stopping process can still hold a file; the temp folder is harmless.
  }
}
process.exit(status);
