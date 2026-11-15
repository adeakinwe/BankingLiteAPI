using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankingLite.Api.Migrations
{
    /// <inheritdoc />
    public partial class ext_payment_mgrt4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Payload",
                table: "ExternalPayment",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Payload",
                table: "ExternalPayment");
        }
    }
}
