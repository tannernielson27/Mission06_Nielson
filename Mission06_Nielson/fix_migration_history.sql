-- Run this once against "JoelHiltonMovieCollection (2).sqlite" to fix the partial migration.
-- Then run: dotnet ef database update

-- Mark UpdateMovieModel as applied so EF skips it (Categories already existed, so it failed partway)
INSERT OR IGNORE INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260217173728_UpdateMovieModel', '10.0.2');

-- Add index if missing (migration didn't get this far)
CREATE INDEX IF NOT EXISTS "IX_MovieCollection_CategoryId" ON "MovieCollection" ("CategoryId");
