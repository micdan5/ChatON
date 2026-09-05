
CREATE TABLE IF NOT EXISTS users (
  id SERIAL PRIMARY KEY,
  username TEXT,
  password TEXT NOT NULL,
  email TEXT NOT NULL,
  phonenumber TEXT NOT NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  buddies INT[],
  profileimage INT,
  profileimages INT[],
  profileimagestime BIGINT,
  profileimagestimestamps JSONB,
  status TEXT DEFAULT "Greet Me, Im New Here!",
  uuid TEXT,
  birthday DATE DEFAULT CURRENT_DATE,
  deleted BOOLEAN DEFAULT FALSE,
  showphonenumber BOOLEAN DEFAULT FALSE,
  blind BOOLEAN DEFAULT FALSE,
  blocked INT[],
  buddygroups JSONB,
  chatsesidwithblockednotifications INT[]



);

ALTER TABLE users
  ADD COLUMN IF NOT EXISTS username TEXT,
  ADD COLUMN IF NOT EXISTS password TEXT,
  ADD COLUMN IF NOT EXISTS email TEXT,
  ADD COLUMN IF NOT EXISTS phonenumber TEXT,
  ADD COLUMN IF NOT EXISTS created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  ADD COLUMN IF NOT EXISTS buddies INT[],
  ADD COLUMN IF NOT EXISTS profileimage INT,
  ADD COLUMN IF NOT EXISTS profileimages INT[],
  ADD COLUMN IF NOT EXISTS profileimagestime BIGINT,
  ADD COLUMN IF NOT EXISTS profileimagestimestamps JSONB,
  ADD COLUMN IF NOT EXISTS status TEXT DEFAULT "Greet Me, Im New Here!",
  ADD COLUMN IF NOT EXISTS uuid TEXT,
  ADD COLUMN IF NOT EXISTS birthday DATE DEFAULT CURRENT_DATE,
  ADD COLUMN IF NOT EXISTS deleted BOOLEAN DEFAULT FALSE,
  ADD COLUMN IF NOT EXISTS showphonenumber BOOLEAN DEFAULT FALSE,
  ADD COLUMN IF NOT EXISTS blind BOOLEAN DEFAULT FALSE,
  ADD COLUMN IF NOT EXISTS buddygroups JSONB,
  ADD COLUMN IF NOT EXISTS blocked INT[],
  ADD COLUMN IF NOT EXISTS chatsesidwithblockednotifications INT[];
