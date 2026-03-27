using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PW2_Gruppo2.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_Addresses_AddressId",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Addresses_AddressId",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Companies_CompanyId",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Groups_Category_CategoryId",
                table: "Groups");

            migrationBuilder.DropForeignKey(
                name: "FK_Groups_Contacts_ContactId",
                table: "Groups");

            migrationBuilder.DropForeignKey(
                name: "FK_MailAddresses_Contacts_ContactId",
                table: "MailAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_MailAddresses_MailAddressesTypes_TypeId",
                table: "MailAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_PhoneNumbers_Contacts_ContactId",
                table: "PhoneNumbers");

            migrationBuilder.DropForeignKey(
                name: "FK_PhoneNumbers_PhoneNumbersTypes_TypeId",
                table: "PhoneNumbers");

            migrationBuilder.DropIndex(
                name: "IX_PhoneNumbers_ContactId",
                table: "PhoneNumbers");

            migrationBuilder.DropIndex(
                name: "IX_PhoneNumbers_TypeId",
                table: "PhoneNumbers");

            migrationBuilder.DropIndex(
                name: "IX_MailAddresses_ContactId",
                table: "MailAddresses");

            migrationBuilder.DropIndex(
                name: "IX_MailAddresses_TypeId",
                table: "MailAddresses");

            migrationBuilder.DropIndex(
                name: "IX_Groups_CategoryId",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Groups_ContactId",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_AddressId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_CompanyId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Companies_AddressId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "ContactId",
                table: "PhoneNumbers");

            migrationBuilder.DropColumn(
                name: "TypeId",
                table: "PhoneNumbers");

            migrationBuilder.DropColumn(
                name: "ContactId",
                table: "MailAddresses");

            migrationBuilder.DropColumn(
                name: "TypeId",
                table: "MailAddresses");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "ContactId",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "Companies");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneNumbers_IdContact",
                table: "PhoneNumbers",
                column: "IdContact");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneNumbers_IdType",
                table: "PhoneNumbers",
                column: "IdType");

            migrationBuilder.CreateIndex(
                name: "IX_MailAddresses_IdContact",
                table: "MailAddresses",
                column: "IdContact");

            migrationBuilder.CreateIndex(
                name: "IX_MailAddresses_IdType",
                table: "MailAddresses",
                column: "IdType");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_IdContact",
                table: "Groups",
                column: "IdContact");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_IdAddress",
                table: "Contacts",
                column: "IdAddress",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_IdCompany",
                table: "Contacts",
                column: "IdCompany");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_IdContactType",
                table: "Contacts",
                column: "IdContactType");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_IdAddress",
                table: "Companies",
                column: "IdAddress",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_Addresses_IdAddress",
                table: "Companies",
                column: "IdAddress",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Addresses_IdAddress",
                table: "Contacts",
                column: "IdAddress",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Companies_IdCompany",
                table: "Contacts",
                column: "IdCompany",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_ContactTypes_IdContactType",
                table: "Contacts",
                column: "IdContactType",
                principalTable: "ContactTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Category_IdCategory",
                table: "Groups",
                column: "IdCategory",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Contacts_IdContact",
                table: "Groups",
                column: "IdContact",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MailAddresses_Contacts_IdContact",
                table: "MailAddresses",
                column: "IdContact",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MailAddresses_MailAddressesTypes_IdType",
                table: "MailAddresses",
                column: "IdType",
                principalTable: "MailAddressesTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhoneNumbers_Contacts_IdContact",
                table: "PhoneNumbers",
                column: "IdContact",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhoneNumbers_PhoneNumbersTypes_IdType",
                table: "PhoneNumbers",
                column: "IdType",
                principalTable: "PhoneNumbersTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Companies_Addresses_IdAddress",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Addresses_IdAddress",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Companies_IdCompany",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_ContactTypes_IdContactType",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Groups_Category_IdCategory",
                table: "Groups");

            migrationBuilder.DropForeignKey(
                name: "FK_Groups_Contacts_IdContact",
                table: "Groups");

            migrationBuilder.DropForeignKey(
                name: "FK_MailAddresses_Contacts_IdContact",
                table: "MailAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_MailAddresses_MailAddressesTypes_IdType",
                table: "MailAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_PhoneNumbers_Contacts_IdContact",
                table: "PhoneNumbers");

            migrationBuilder.DropForeignKey(
                name: "FK_PhoneNumbers_PhoneNumbersTypes_IdType",
                table: "PhoneNumbers");

            migrationBuilder.DropIndex(
                name: "IX_PhoneNumbers_IdContact",
                table: "PhoneNumbers");

            migrationBuilder.DropIndex(
                name: "IX_PhoneNumbers_IdType",
                table: "PhoneNumbers");

            migrationBuilder.DropIndex(
                name: "IX_MailAddresses_IdContact",
                table: "MailAddresses");

            migrationBuilder.DropIndex(
                name: "IX_MailAddresses_IdType",
                table: "MailAddresses");

            migrationBuilder.DropIndex(
                name: "IX_Groups_IdContact",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_IdAddress",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_IdCompany",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_IdContactType",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Companies_IdAddress",
                table: "Companies");

            migrationBuilder.AddColumn<int>(
                name: "ContactId",
                table: "PhoneNumbers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TypeId",
                table: "PhoneNumbers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContactId",
                table: "MailAddresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TypeId",
                table: "MailAddresses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Groups",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ContactId",
                table: "Groups",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AddressId",
                table: "Contacts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Contacts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AddressId",
                table: "Companies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PhoneNumbers_ContactId",
                table: "PhoneNumbers",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneNumbers_TypeId",
                table: "PhoneNumbers",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_MailAddresses_ContactId",
                table: "MailAddresses",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_MailAddresses_TypeId",
                table: "MailAddresses",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_CategoryId",
                table: "Groups",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_ContactId",
                table: "Groups",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_AddressId",
                table: "Contacts",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_CompanyId",
                table: "Contacts",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_AddressId",
                table: "Companies",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_Addresses_AddressId",
                table: "Companies",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Addresses_AddressId",
                table: "Contacts",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Companies_CompanyId",
                table: "Contacts",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Category_CategoryId",
                table: "Groups",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Contacts_ContactId",
                table: "Groups",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MailAddresses_Contacts_ContactId",
                table: "MailAddresses",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MailAddresses_MailAddressesTypes_TypeId",
                table: "MailAddresses",
                column: "TypeId",
                principalTable: "MailAddressesTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PhoneNumbers_Contacts_ContactId",
                table: "PhoneNumbers",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PhoneNumbers_PhoneNumbersTypes_TypeId",
                table: "PhoneNumbers",
                column: "TypeId",
                principalTable: "PhoneNumbersTypes",
                principalColumn: "Id");
        }
    }
}
