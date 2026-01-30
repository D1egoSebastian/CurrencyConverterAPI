using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CurrencyConverter.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixExchangeRateTypos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToCurrenyCode",
                table: "Exchangerate",
                newName: "ToCurrencyCode");

            migrationBuilder.RenameColumn(
                name: "FromCurrenyCode",
                table: "Exchangerate",
                newName: "FromCurrencyCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToCurrencyCode",
                table: "Exchangerate",
                newName: "ToCurrenyCode");

            migrationBuilder.RenameColumn(
                name: "FromCurrencyCode",
                table: "Exchangerate",
                newName: "FromCurrenyCode");
        }
    }
}
