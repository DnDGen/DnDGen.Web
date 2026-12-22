// Test-only: sends every API request to the locally running function apps instead of the live hosts.
// Loaded by vitest.config.ci.integration.ts when LOCAL_APIS is set, which scripts/test-with-local-apis.mjs does.
import apis from './local-apis.json';

const open = XMLHttpRequest.prototype.open as (...args: unknown[]) => void;

XMLHttpRequest.prototype.open = function (this: XMLHttpRequest, method: string, url: string | URL, ...rest: unknown[]) {
  let target = String(url);
  const match = /^https:\/\/([^/]+\.dndgen\.com)(\/.*)$/.exec(target);

  if (match) {
    const api = apis.find(a => a.host === match[1]);
    // An unlisted host must not fall through to the live site.
    if (!api) throw new Error(`No local API for ${match[1]}: add it to local-apis.json`);

    target = `http://localhost:${api.port}${match[2]}`;
  }

  open.call(this, method, target, ...rest);
} as typeof XMLHttpRequest.prototype.open;
