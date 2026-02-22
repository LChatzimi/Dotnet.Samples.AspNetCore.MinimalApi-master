-- Create application user and development database, set privileges
-- This script runs as the superuser defined by POSTGRES_USER/POSTGRES_PASSWORD

-- Create the application user
DO
$$
BEGIN
   IF NOT EXISTS (
       SELECT FROM pg_catalog.pg_roles WHERE rolname = 'players_user'
   ) THEN
       CREATE ROLE players_user WITH LOGIN PASSWORD 'secret';
   END IF;
END
$$;

-- Create the development database if it doesn't exist
SELECT 'CREATE DATABASE playersdb_dev' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'playersdb_dev') \gexec

-- Grant ownership to the application user
ALTER DATABASE playersdb_dev OWNER TO players_user;

-- Connect to playersdb_dev and create the Players table for the sample model
\connect playersdb_dev

CREATE TABLE IF NOT EXISTS "Players" (
  "Id" serial PRIMARY KEY,
  "FirstName" text,
  "MiddleName" text,
  "LastName" text,
  "DateOfBirth" timestamptz,
  "SquadNumber" integer,
  "Position" text,
  "AbbrPosition" text,
  "League" text,
  "Starting11" boolean
);

-- Grant privileges
GRANT ALL PRIVILEGES ON DATABASE playersdb_dev TO players_user;
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO players_user;
