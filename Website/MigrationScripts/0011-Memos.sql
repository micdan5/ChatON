-- weird way of checking but ehh 
CREATE TABLE IF NOT EXISTS timestampmemos (
	-- user id
	id SERIAL PRIMARY KEY,
	user_id INT,
	memowithtimestamp JSONB DEFAULT '[]'::jsonb

);

ALTER TABLE timestampmemos
	ADD COLUMN IF NOT EXISTS user_id INT,
	--  both synchronized
	ADD COLUMN IF NOT EXISTS memowithtimestamp JSONB DEFAULT '[]'::jsonb;

CREATE INDEX IF NOT EXISTS userid_index ON timestampmemos(user_id);

ALTER TABLE users
  ADD COLUMN IF NOT EXISTS memo TEXT,
  ADD COLUMN IF NOT EXISTS memotime BIGINT;
