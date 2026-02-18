using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mission06_Nielson.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMovieModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "MovieCollection");

            migrationBuilder.AlterColumn<string>(
                name: "Rating",
                table: "MovieCollection",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<bool>(
                name: "Edited",
                table: "MovieCollection",
                type: "INTEGER",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Director",
                table: "MovieCollection",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "MovieCollection",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CopiedToPlex",
                table: "MovieCollection",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CategoryName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieCollection_CategoryId",
                table: "MovieCollection",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_MovieCollection_Categories_CategoryId",
                table: "MovieCollection",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MovieCollection_Categories_CategoryId",
                table: "MovieCollection");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_MovieCollection_CategoryId",
                table: "MovieCollection");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "MovieCollection");

            migrationBuilder.DropColumn(
                name: "CopiedToPlex",
                table: "MovieCollection");

            migrationBuilder.AlterColumn<string>(
                name: "Rating",
                table: "MovieCollection",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Edited",
                table: "MovieCollection",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<string>(
                name: "Director",
                table: "MovieCollection",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "MovieCollection",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
