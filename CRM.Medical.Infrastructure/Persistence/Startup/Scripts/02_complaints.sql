ALTER TABLE IF EXISTS "complaints"
    ADD COLUMN IF NOT EXISTS "Note" character varying(4000) NULL;
