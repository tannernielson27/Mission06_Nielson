using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Mission06_Nielson.Models;

var builder = WebApplication.CreateBuilder(args);

// Resolve DB path from content root (same logic as DbContext below)
var connStr = builder.Configuration["ConnectionStrings:MovieConnection"];
if (connStr != null && connStr.TrimStart().StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
{
    var fileName = connStr.Replace("Data Source=", "").Trim();
    if (!Path.IsPathRooted(fileName))
        connStr = $"Data Source={Path.Combine(builder.Environment.ContentRootPath, fileName)}";
}

// Ensure Movies table has CategoryId/CopiedToPlex (fixes old DBs that weren't migrated)
if (!string.IsNullOrEmpty(connStr))
{
    try
    {
        using var conn = new SqliteConnection(connStr);
        conn.Open();
        var hasCategoryId = false;
        var hasCopiedToPlex = false;
        var hasOldCategory = false;
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "PRAGMA table_info(Movies);";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var name = r.GetString(1);
                if (name == "CategoryId") hasCategoryId = true;
                if (name == "CopiedToPlex") hasCopiedToPlex = true;
                if (name == "Category") hasOldCategory = true;
            }
        }
        if (hasOldCategory) { using var cmd = conn.CreateCommand(); cmd.CommandText = "ALTER TABLE Movies DROP COLUMN Category;"; cmd.ExecuteNonQuery(); }
        if (!hasCategoryId) { using var cmd = conn.CreateCommand(); cmd.CommandText = "ALTER TABLE Movies ADD COLUMN CategoryId INTEGER NULL;"; cmd.ExecuteNonQuery(); }
        if (!hasCopiedToPlex) { using var cmd = conn.CreateCommand(); cmd.CommandText = "ALTER TABLE Movies ADD COLUMN CopiedToPlex INTEGER NOT NULL DEFAULT 0;"; cmd.ExecuteNonQuery(); }
        using (var cmd = conn.CreateCommand()) { cmd.CommandText = "CREATE TABLE IF NOT EXISTS Categories (CategoryId INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, CategoryName TEXT NOT NULL);"; cmd.ExecuteNonQuery(); }
        using (var cmd = conn.CreateCommand()) { cmd.CommandText = "CREATE INDEX IF NOT EXISTS IX_Movies_CategoryId ON Movies(CategoryId);"; cmd.ExecuteNonQuery(); }
    }
    catch { /* ignore if DB not created yet */ }
}

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MovieContext>(options =>
{
    options.UseSqlite(connStr);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
