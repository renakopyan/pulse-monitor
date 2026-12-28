CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE TABLE IF NOT EXISTS public.monitors (
    id integer GENERATED ALWAYS AS IDENTITY,
    name text NOT NULL,
    url text NOT NULL,
    interval_seconds integer NOT NULL DEFAULT 60,
    is_active boolean NOT NULL DEFAULT TRUE,
    created_at timestamp with time zone NOT NULL DEFAULT (now()),
    CONSTRAINT monitors_pkey PRIMARY KEY (id),
    CONSTRAINT monitors_interval_seconds_check CHECK (interval_seconds BETWEEN 10 AND 3600),
    CONSTRAINT monitors_name_check CHECK (btrim(name) <> ''),
    CONSTRAINT monitors_url_check CHECK (btrim(url) <> '')
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261221074618_InitialCreate', '10.0.15');

COMMIT;

