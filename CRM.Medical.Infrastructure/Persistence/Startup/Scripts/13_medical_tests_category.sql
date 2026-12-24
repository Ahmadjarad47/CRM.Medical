ALTER TABLE IF EXISTS medical_tests
    ADD COLUMN IF NOT EXISTS "CategoryMedicalId" integer NULL;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'medical_tests'
          AND column_name = 'Category'
    ) THEN
        INSERT INTO category_medical ("NameAr", "NameEn", "DisplayOrder", "IsActive", "CreatedAt")
        SELECT DISTINCT
            NULLIF(BTRIM("Category"), ''),
            NULLIF(BTRIM("Category"), ''),
            0,
            TRUE,
            NOW() AT TIME ZONE 'UTC'
        FROM medical_tests
        WHERE "Category" IS NOT NULL
          AND BTRIM("Category") <> ''
          AND NOT EXISTS (
              SELECT 1
              FROM category_medical cm
              WHERE cm."NameEn" = BTRIM(medical_tests."Category")
          );

        INSERT INTO category_medical ("NameAr", "NameEn", "DisplayOrder", "IsActive", "CreatedAt")
        SELECT 'غير مصنف', 'Uncategorized', 0, TRUE, NOW() AT TIME ZONE 'UTC'
        WHERE NOT EXISTS (SELECT 1 FROM category_medical);

        UPDATE medical_tests mt
        SET "CategoryMedicalId" = cm."Id"
        FROM category_medical cm
        WHERE mt."CategoryMedicalId" IS NULL
          AND BTRIM(mt."Category") <> ''
          AND cm."NameEn" = BTRIM(mt."Category");

        UPDATE medical_tests
        SET "CategoryMedicalId" = (SELECT "Id" FROM category_medical ORDER BY "Id" LIMIT 1)
        WHERE "CategoryMedicalId" IS NULL;

        ALTER TABLE medical_tests DROP COLUMN "Category";
    END IF;
END $$;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'medical_tests'
          AND column_name = 'CategoryMedicalId'
          AND is_nullable = 'YES'
    ) THEN
        UPDATE medical_tests
        SET "CategoryMedicalId" = (SELECT "Id" FROM category_medical ORDER BY "Id" LIMIT 1)
        WHERE "CategoryMedicalId" IS NULL;

        ALTER TABLE medical_tests
            ALTER COLUMN "CategoryMedicalId" SET NOT NULL;
    END IF;
END $$;

CREATE INDEX IF NOT EXISTS "IX_medical_tests_CategoryMedicalId"
    ON medical_tests ("CategoryMedicalId");

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'medical_tests'
          AND column_name = 'CategoryMedicalId'
    )
    AND EXISTS (
        SELECT 1
        FROM information_schema.tables
        WHERE table_schema = 'public'
          AND table_name = 'category_medical'
    )
    AND NOT EXISTS (
        SELECT 1
        FROM information_schema.table_constraints
        WHERE table_schema = 'public'
          AND table_name = 'medical_tests'
          AND constraint_name = 'FK_medical_tests_category_medical_CategoryMedicalId'
    ) THEN
        ALTER TABLE medical_tests
            ADD CONSTRAINT "FK_medical_tests_category_medical_CategoryMedicalId"
            FOREIGN KEY ("CategoryMedicalId")
            REFERENCES category_medical ("Id")
            ON DELETE RESTRICT;
    END IF;
END $$;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'medical_tests'
          AND column_name = 'Status'
          AND character_maximum_length = 64
    ) THEN
        UPDATE medical_tests
        SET "Status" = CASE
            WHEN LOWER(BTRIM("Status")) IN ('confirm', 'confirmed', 'active') THEN 'Confirm'
            WHEN LOWER(BTRIM("Status")) IN ('cancel', 'cancelled', 'canceled', 'archived') THEN 'Cancel'
            ELSE 'Pending'
        END;

        ALTER TABLE medical_tests
            ALTER COLUMN "Status" TYPE character varying(32);
    END IF;
END $$;
