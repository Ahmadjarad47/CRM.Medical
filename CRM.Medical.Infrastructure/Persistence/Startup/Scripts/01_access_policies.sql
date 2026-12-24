ALTER TABLE IF EXISTS "access_policies"
    ADD COLUMN IF NOT EXISTS "SubjectKey" character varying(256) NOT NULL DEFAULT '',
    ADD COLUMN IF NOT EXISTS "ValidFrom" timestamp with time zone NULL,
    ADD COLUMN IF NOT EXISTS "ValidTo" timestamp with time zone NULL,
    ADD COLUMN IF NOT EXISTS "DeletedAt" timestamp with time zone NULL,
    ADD COLUMN IF NOT EXISTS "UpdatedByUserId" character varying(450) NULL;

DO $$
DECLARE effect_data_type text;
DECLARE subject_type_data_type text;
DECLARE has_legacy_name_column boolean;
BEGIN
    SELECT data_type
    INTO effect_data_type
    FROM information_schema.columns
    WHERE table_schema = 'public'
      AND table_name = 'access_policies'
      AND column_name = 'Effect';

    IF effect_data_type IN ('smallint', 'integer', 'bigint') THEN
        ALTER TABLE IF EXISTS "access_policies"
        ALTER COLUMN "Effect" TYPE character varying(16)
        USING CASE
            WHEN "Effect" = 0 THEN 'Deny'
            WHEN "Effect" = 1 THEN 'Allow'
            ELSE "Effect"::text
        END;
    ELSIF effect_data_type IN ('character varying', 'text') THEN
        UPDATE "access_policies"
        SET "Effect" = CASE lower("Effect")
            WHEN 'deny' THEN 'Deny'
            WHEN 'allow' THEN 'Allow'
            ELSE "Effect"
        END
        WHERE "Effect" IS NOT NULL;
    END IF;

    SELECT data_type
    INTO subject_type_data_type
    FROM information_schema.columns
    WHERE table_schema = 'public'
      AND table_name = 'access_policies'
      AND column_name = 'SubjectType';

    IF subject_type_data_type IN ('smallint', 'integer', 'bigint') THEN
        ALTER TABLE IF EXISTS "access_policies"
        ALTER COLUMN "SubjectType" TYPE character varying(64)
        USING CASE
            WHEN "SubjectType" = 0 THEN 'User'
            WHEN "SubjectType" = 1 THEN 'Role'
            ELSE "SubjectType"::text
        END;
    ELSIF subject_type_data_type IN ('character varying', 'text') THEN
        UPDATE "access_policies"
        SET "SubjectType" = CASE lower("SubjectType")
            WHEN 'user' THEN 'User'
            WHEN 'role' THEN 'Role'
            WHEN 'authenticated' THEN 'Authenticated'
            WHEN 'all' THEN 'All'
            ELSE "SubjectType"
        END
        WHERE "SubjectType" IS NOT NULL;
    END IF;

    SELECT EXISTS(
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'access_policies'
          AND column_name = 'Name')
    INTO has_legacy_name_column;

    IF has_legacy_name_column THEN
        EXECUTE 'UPDATE "access_policies" SET "Name" = '''' WHERE "Name" IS NULL;';
        EXECUTE 'ALTER TABLE "access_policies" ALTER COLUMN "Name" SET DEFAULT '''';';
    END IF;
END $$;
