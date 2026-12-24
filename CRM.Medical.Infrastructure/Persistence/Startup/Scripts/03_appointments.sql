ALTER TABLE IF EXISTS "appointments"
    ADD COLUMN IF NOT EXISTS "AvailabilityId" integer NULL,
    ADD COLUMN IF NOT EXISTS "AttachmentUrl" character varying(2048) NULL,
    ADD COLUMN IF NOT EXISTS "Age" integer NULL,
    ADD COLUMN IF NOT EXISTS "Gender" character varying(64) NULL,
    ADD COLUMN IF NOT EXISTS "PatientLatitude" double precision NULL,
    ADD COLUMN IF NOT EXISTS "PatientLongitude" double precision NULL,
    ADD COLUMN IF NOT EXISTS "PatientLocationType" character varying(32) NOT NULL DEFAULT 'ComeToUs',
    ADD COLUMN IF NOT EXISTS "MedicalTestCompletionStatus" character varying(64) NULL;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'appointments'
          AND column_name = 'PatientLocationType'
    ) THEN
        UPDATE "appointments"
        SET "PatientLocationType" = 'ComeToUs'
        WHERE "PatientLocationType" IS NULL OR BTRIM("PatientLocationType") = '';
    END IF;
END $$;

CREATE INDEX IF NOT EXISTS "IX_appointments_AvailabilityId"
    ON "appointments" ("AvailabilityId");

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'appointments'
    )
    AND EXISTS (
        SELECT 1
        FROM information_schema.tables
        WHERE table_schema = 'public' AND table_name = 'availabilities'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM information_schema.table_constraints
        WHERE table_schema = 'public'
          AND table_name = 'appointments'
          AND constraint_name = 'FK_appointments_availabilities_AvailabilityId'
    ) THEN
        ALTER TABLE "appointments"
            ADD CONSTRAINT "FK_appointments_availabilities_AvailabilityId"
            FOREIGN KEY ("AvailabilityId")
            REFERENCES "availabilities" ("Id")
            ON DELETE RESTRICT;
    END IF;
END $$;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'appointments'
          AND column_name = 'TestRequestId'
          AND is_nullable = 'NO'
    ) THEN
        ALTER TABLE "appointments"
            ALTER COLUMN "TestRequestId" DROP NOT NULL;
    END IF;
END $$;
