-- weird way of checking but ehh 
CREATE TABLE IF NOT EXISTS timestampchats (
	-- user id
	id SERIAL PRIMARY KEY,
	user_id INT NOT NULL,
	chatswithtimestamp JSONB DEFAULT '[]'::jsonb

);

ALTER TABLE timestampBuddy
	ADD COLUMN IF NOT EXISTS id SERIAL PRIMARY KEY,
	ADD COLUMN IF NOT EXISTS user_id INT,
	--  both synchronized
	ADD COLUMN IF NOT EXISTS chatswithtimestamp JSONB DEFAULT '[]'::jsonb;

CREATE INDEX IF NOT EXISTS userid_index ON timestampchats(user_id);