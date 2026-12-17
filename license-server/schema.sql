CREATE TABLE IF NOT EXISTS licenses (
  key_hash TEXT PRIMARY KEY,
  status TEXT NOT NULL CHECK (status IN ('active', 'revoked')),
  expires_at INTEGER,
  max_devices INTEGER NOT NULL DEFAULT 1 CHECK (max_devices BETWEEN 1 AND 100),
  created_at INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS activations (
  key_hash TEXT NOT NULL REFERENCES licenses(key_hash) ON DELETE CASCADE,
  device_id TEXT NOT NULL,
  token_hash TEXT NOT NULL UNIQUE,
  created_at INTEGER NOT NULL,
  PRIMARY KEY (key_hash, device_id)
);

CREATE INDEX IF NOT EXISTS idx_activations_token_hash ON activations(token_hash);
