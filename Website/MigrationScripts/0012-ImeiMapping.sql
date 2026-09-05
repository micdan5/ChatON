-- this shit is a fucking privacy biohazard, i want whoever will work next to perhaps disable this just in case
CREATE TABLE IF NOT EXISTS imeimap (
	imei TEXT PRIMARY KEY,
	registered_to INT,
	osversion TEXT,
	model TEXT,
	platform TEXT,
	imsi TEXT

);

ALTER TABLE imeimap
	ADD COLUMN IF NOT EXISTS registered_to INT,
	ADD COLUMN IF NOT EXISTS osversion TEXT,
	ADD COLUMN IF NOT EXISTS model TEXT,
	ADD COLUMN IF NOT EXISTS platform TEXT,
	ADD COLUMN IF NOT EXISTS imsi TEXT;


CREATE INDEX IF NOT EXISTS registered_to_index ON imeimap(registered_to);

ALTER TABLE users
  ADD COLUMN IF NOT EXISTS owned_imeis TEXT[];
