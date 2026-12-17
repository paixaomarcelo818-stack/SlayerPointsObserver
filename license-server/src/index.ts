interface Env {
  LICENSES: D1Database;
  ADMIN_TOKEN: string;
}

const json = (data: unknown, status = 200) =>
  new Response(JSON.stringify(data), {
    status,
    headers: { "content-type": "application/json; charset=utf-8", "cache-control": "no-store" },
  });

const hex = (bytes: Uint8Array) => Array.from(bytes, b => b.toString(16).padStart(2, "0")).join("");
const randomToken = () => {
  const bytes = new Uint8Array(32);
  crypto.getRandomValues(bytes);
  return hex(bytes);
};
const digest = async (value: string) =>
  hex(new Uint8Array(await crypto.subtle.digest("SHA-256", new TextEncoder().encode(value))));

async function readBody(request: Request): Promise<Record<string, unknown> | null> {
  try {
    const value = await request.json();
    return value && typeof value === "object" ? value as Record<string, unknown> : null;
  } catch { return null; }
}

export default {
  async fetch(request: Request, env: Env): Promise<Response> {
    const url = new URL(request.url);
    if (request.method === "GET" && url.pathname === "/health") return json({ ok: true, service: "NEXUS License API" });

    if (request.method === "POST" && url.pathname === "/v1/activate") {
      const body = await readBody(request);
      const key = typeof body?.key === "string" ? body.key.trim().toUpperCase() : "";
      const deviceId = typeof body?.deviceId === "string" ? body.deviceId.trim() : "";
      if (!key || key.length > 128 || !deviceId || deviceId.length > 128) return json({ error: "invalid_request" }, 400);

      const keyHash = await digest(key);
      const license = await env.LICENSES.prepare(
        "SELECT status, expires_at, max_devices FROM licenses WHERE key_hash = ?"
      ).bind(keyHash).first<{ status: string; expires_at: number | null; max_devices: number }>();
      if (!license || license.status !== "active") return json({ error: "license_invalid" }, 403);
      if (license.expires_at !== null && license.expires_at <= Math.floor(Date.now() / 1000)) return json({ error: "license_expired" }, 403);

      const existing = await env.LICENSES.prepare(
        "SELECT token_hash FROM activations WHERE key_hash = ? AND device_id = ?"
      ).bind(keyHash, deviceId).first<{ token_hash: string }>();
      const count = await env.LICENSES.prepare(
        "SELECT COUNT(*) AS total FROM activations WHERE key_hash = ?"
      ).bind(keyHash).first<{ total: number }>();
      if (!existing && (count?.total ?? 0) >= license.max_devices) return json({ error: "device_limit_reached" }, 403);

      const token = randomToken();
      const tokenHash = await digest(token);
      await env.LICENSES.prepare(
        "INSERT INTO activations (key_hash, device_id, token_hash, created_at) VALUES (?, ?, ?, ?) " +
        "ON CONFLICT(key_hash, device_id) DO UPDATE SET token_hash = excluded.token_hash, created_at = excluded.created_at"
      ).bind(keyHash, deviceId, tokenHash, Math.floor(Date.now() / 1000)).run();
      return json({ ok: true, token });
    }

    if (request.method === "POST" && url.pathname === "/v1/validate") {
      const body = await readBody(request);
      const token = typeof body?.token === "string" ? body.token : "";
      if (!token || token.length > 256) return json({ error: "invalid_request" }, 400);
      const tokenHash = await digest(token);
      const row = await env.LICENSES.prepare(
        "SELECT l.status, l.expires_at FROM activations a JOIN licenses l ON l.key_hash = a.key_hash WHERE a.token_hash = ?"
      ).bind(tokenHash).first<{ status: string; expires_at: number | null }>();
      const valid = !!row && row.status === "active" &&
        (row.expires_at === null || row.expires_at > Math.floor(Date.now() / 1000));
      return json({ valid }, valid ? 200 : 403);
    }

    if (request.method === "POST" && url.pathname === "/admin/licenses") {
      if (!env.ADMIN_TOKEN || request.headers.get("authorization") !== `Bearer ${env.ADMIN_TOKEN}`) return json({ error: "unauthorized" }, 401);
      const body = await readBody(request);
      const maxDevices = Number(body?.maxDevices ?? 1);
      const expiresAt = body?.expiresAt === null || body?.expiresAt === undefined ? null : Number(body.expiresAt);
      if (!Number.isInteger(maxDevices) || maxDevices < 1 || maxDevices > 100 ||
          (expiresAt !== null && (!Number.isInteger(expiresAt) || expiresAt <= Math.floor(Date.now() / 1000)))) {
        return json({ error: "invalid_license_options" }, 400);
      }
      const key = `NEXUS-${randomToken().slice(0, 4).toUpperCase()}-${randomToken().slice(0, 4).toUpperCase()}-${randomToken().slice(0, 4).toUpperCase()}-${randomToken().slice(0, 4).toUpperCase()}`;
      await env.LICENSES.prepare(
        "INSERT INTO licenses (key_hash, status, expires_at, max_devices, created_at) VALUES (?, 'active', ?, ?, ?)"
      ).bind(await digest(key), expiresAt, maxDevices, Math.floor(Date.now() / 1000)).run();
      return json({ key, maxDevices, expiresAt }, 201);
    }

    if (request.method === "POST" && url.pathname === "/admin/revoke") {
      if (!env.ADMIN_TOKEN || request.headers.get("authorization") !== `Bearer ${env.ADMIN_TOKEN}`) return json({ error: "unauthorized" }, 401);
      const body = await readBody(request);
      const key = typeof body?.key === "string" ? body.key.trim().toUpperCase() : "";
      if (!key) return json({ error: "invalid_request" }, 400);
      const result = await env.LICENSES.prepare("UPDATE licenses SET status = 'revoked' WHERE key_hash = ?")
        .bind(await digest(key)).run();
      return json({ revoked: result.meta.changes > 0 });
    }

    return json({ error: "not_found" }, 404);
  },
};
