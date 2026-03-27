using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PW2_Gruppo2.Migrations
{
    /// <inheritdoc />
    public partial class UpgradeMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Contacts_IdAddress",
                table: "Contacts");

            migrationBuilder.AlterColumn<int>(
                name: "IdAddress",
                table: "Contacts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_IdAddress",
                table: "Contacts",
                column: "IdAddress",
                unique: true,
                filter: "[IdAddress] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Contacts_IdAddress",
                table: "Contacts");

            migrationBuilder.AlterColumn<int>(
                name: "IdAddress",
                table: "Contacts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_IdAddress",
                table: "Contacts",
                column: "IdAddress",
                unique: true);
        }
    }
}
