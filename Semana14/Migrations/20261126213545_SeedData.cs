using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Semana14.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "DocumentNumber", "Email", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "45678912", "ana.torres@correo.com", "Ana", "Torres" },
                    { 2, "47851236", "luis.ramirez@correo.com", "Luis", "Ramirez" },
                    { 3, "41236598", null, "Maria", "Quispe" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Teclado", 45.5 },
                    { 2, "Mouse", 25.0 },
                    { 3, "Monitor 24", 520.0 },
                    { 4, "USB 32GB", 18.899999999999999 }
                });

            migrationBuilder.InsertData(
                table: "Invoices",
                columns: new[] { "InvoiceId", "CustomerId", "Date", "InvoiceNumber", "Total" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "F001-0001", 116.0 },
                    { 2, 2, new DateTime(2026, 11, 21, 15, 30, 0, 0, DateTimeKind.Unspecified), "F001-0002", 520.0 }
                });

            migrationBuilder.InsertData(
                table: "Details",
                columns: new[] { "DetailId", "Amount", "InvoiceId", "Price", "ProductId", "SubTotal" },
                values: new object[,]
                {
                    { 1, 2, 1, 45.5, 1, 91.0 },
                    { 2, 1, 1, 25.0, 2, 25.0 },
                    { 3, 1, 2, 520.0, 3, 520.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Details",
                keyColumn: "DetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Details",
                keyColumn: "DetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Details",
                keyColumn: "DetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2);
        }
    }
}
