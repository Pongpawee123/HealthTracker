using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthTracker.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$R3Mvu8p98Ktmj2skCxTTWe5b6IX5GS6Z6g0jBK7FXSLnouyIGV9xm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$xs1E3mwLmJp0r93YD8WWCemuyLoQuHSxCNFtOaCRwZQPlf6ZhUrHi");
        }
    }
}
