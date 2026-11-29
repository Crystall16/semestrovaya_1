ALTER TABLE matches ADD COLUMN IF NOT EXISTS code VARCHAR(32);

UPDATE matches SET code = replace(gen_random_uuid()::text, '-', '') WHERE code IS NULL;

ALTER TABLE matches ALTER COLUMN code SET NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS matches_code_key ON matches (code);
