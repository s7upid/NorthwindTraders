import http from "node:http";

const url = process.env.API_WAIT_URL ?? "http://localhost:5249/health/live";
const timeoutMs = Number(process.env.API_WAIT_TIMEOUT_MS ?? 180000);
const intervalMs = Number(process.env.API_WAIT_INTERVAL_MS ?? 1500);

function ping(targetUrl) {
  return new Promise((resolve) => {
    const req = http.get(targetUrl, (res) => {
      res.resume();
      resolve(res.statusCode >= 200 && res.statusCode < 300);
    });

    req.setTimeout(3000, () => req.destroy());
    req.on("error", () => resolve(false));
    req.on("timeout", () => resolve(false));
  });
}

async function waitForApi() {
  const start = Date.now();

  // Keep trying until timeout; this avoids the SPA starting before API is listening.
  while (Date.now() - start < timeoutMs) {
    const ok = await ping(url);
    if (ok) {
      console.log(`API is ready: ${url}`);
      return;
    }

    await new Promise((r) => setTimeout(r, intervalMs));
  }

  console.error(`Timed out waiting for API at ${url}`);
  process.exit(1);
}

await waitForApi();
