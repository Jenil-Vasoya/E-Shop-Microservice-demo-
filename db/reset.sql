-- WARNING: THIS DESTROYS ALL DATA IN THE E-COMMERCE SCHEMAS!
-- DROP AND RECREATE SCHEMAS

DROP SCHEMA IF EXISTS identity CASCADE;
DROP SCHEMA IF EXISTS catalog CASCADE;
DROP SCHEMA IF EXISTS cart CASCADE;
DROP SCHEMA IF EXISTS ordering CASCADE;
DROP SCHEMA IF EXISTS payment CASCADE;
DROP SCHEMA IF EXISTS notification CASCADE;
DROP SCHEMA IF EXISTS delivery CASCADE;

\echo 'Schemas dropped successfully. Re-running initialization...'

-- Run init script (can be run directly in psql or via client)
\i init.sql
