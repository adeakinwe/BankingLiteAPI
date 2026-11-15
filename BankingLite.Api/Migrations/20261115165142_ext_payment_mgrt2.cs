using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankingLite.Api.Migrations
{
    /// <inheritdoc />
    public partial class ext_payment_mgrt2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "idempotency_key",
                table: "ExternalPayment",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "idempotency_key",
                table: "ExternalPayment");
        }
    }
}
