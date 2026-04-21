-- Database-per-service pattern: shared PostgreSQL instance, separate schemas
CREATE EXTENSION IF NOT EXISTS "pgcrypto";

CREATE SCHEMA IF NOT EXISTS user_db;
CREATE SCHEMA IF NOT EXISTS profile_db;

-- profile_db.profiles — owned by profile-service (Go)
CREATE TABLE IF NOT EXISTS profile_db.profiles (
    id          UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    base64_data TEXT NOT NULL,
    mime_type   VARCHAR(100),
    file_name   VARCHAR(255),
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

-- user_db.users — owned by user-service (C#)
CREATE TABLE IF NOT EXISTS user_db.users (
    id          BIGSERIAL PRIMARY KEY,
    first_name  VARCHAR(100) NOT NULL,
    last_name   VARCHAR(100) NOT NULL,
    email       VARCHAR(255) NOT NULL,
    phone       VARCHAR(50)  NOT NULL,
    birth_day   DATE         NOT NULL,
    occupation  VARCHAR(100) NOT NULL,
    sex         VARCHAR(10)  NOT NULL CHECK (sex IN ('Male','Female')),
    profile_id  UUID         NOT NULL,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_users_email ON user_db.users(email);
CREATE INDEX IF NOT EXISTS idx_users_profile_id ON user_db.users(profile_id);
