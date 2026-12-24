ALTER TABLE IF EXISTS "banners"
    ADD COLUMN IF NOT EXISTS "DisplayMode" integer NOT NULL DEFAULT 1;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'banners'
          AND column_name = 'Type'
    ) THEN
        UPDATE "banners"
        SET "DisplayMode" = CASE lower(trim("Type"))
            WHEN 'full' THEN 1
            WHEN 'large' THEN 2
            WHEN 'larg' THEN 2
            WHEN 'small' THEN 3
            WHEN 'xsmall' THEN 4
            ELSE 1
        END
        WHERE "Type" IS NOT NULL AND trim("Type") <> '';

        ALTER TABLE "banners" DROP COLUMN "Type";
    END IF;
END $$;

CREATE INDEX IF NOT EXISTS "IX_banners_DisplayMode"
    ON "banners" ("DisplayMode");
