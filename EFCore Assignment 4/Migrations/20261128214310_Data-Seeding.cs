using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EFCore_Assignment_4.Migrations
{
    /// <inheritdoc />
    public partial class DataSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Branch_PhoneNumber",
                table: "Branches");

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "khaled.hassan@nationalbank.com", "Khaled Hassan", new DateTime(2015, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01001112233" },
                    { 2, "sara.mahmoud@nationalbank.com", "Sara Mahmoud", new DateTime(2018, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01002223344" },
                    { 3, "omar.fathy@nationalbank.com", "Omar Fathy", new DateTime(2020, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01003334455" }
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Branch_PhoneNumber",
                table: "Branches",
                sql: "PhoneNumber LIKE '0%' AND LEN(PhoneNumber) >= 10 AND LEN(PhoneNumber) <= 20");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Branch_PhoneNumber",
                table: "Branches");

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Branch_PhoneNumber",
                table: "Branches",
                sql: "PhoneNumber LIKE '01%' AND LEN(PhoneNumber) >= 10 AND LEN(PhoneNumber) <= 20");
        }
    }
}
