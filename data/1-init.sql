-- ==========================================
-- 1. Create User (Set Password and Tablespace)
-- ==========================================
CREATE USER commune IDENTIFIED BY "Commune123"
  DEFAULT TABLESPACE users
  TEMPORARY TABLESPACE temp
  QUOTA UNLIMITED ON users;

-- ==========================================
-- 2. Grant Login Permission (Required, otherwise unable to connect)
-- ==========================================
GRANT CREATE SESSION TO commune;

-- ==========================================
-- 3. Grant Common Development Permissions (Individual Grants, Clear and Controllable)
-- ==========================================
-- Basic object creation permissions
GRANT CREATE TABLE TO commune;
GRANT CREATE VIEW TO commune;       
GRANT CREATE SEQUENCE TO commune;
GRANT CREATE PROCEDURE TO commune;
GRANT CREATE TRIGGER TO commune;
GRANT CREATE TYPE TO commune;

-- ==========================================
-- 4. Grant "Resource" Role (Optional, as a fallback for other miscellaneous permissions)
-- Note: In some versions RESOURCE includes CREATE VIEW, but in older versions or specific environments it may not.
-- Since CREATE VIEW was granted separately above, granting RESOURCE here is just for convenience.
-- ==========================================
GRANT RESOURCE TO commune;

-- ==========================================
-- 5. Grant Tablespace Quota (Prevent table creation failure due to insufficient space)
-- ==========================================
GRANT UNLIMITED TABLESPACE TO commune;

-- ==========================================
-- 6. (Optional) If cross-user queries or advanced permissions are needed
-- ==========================================
-- GRANT SELECT ANY TABLE TO commune;   -- Query tables of any user (use with caution)
-- GRANT CREATE ANY TABLE TO commune;   -- Create tables under any schema (use with caution)