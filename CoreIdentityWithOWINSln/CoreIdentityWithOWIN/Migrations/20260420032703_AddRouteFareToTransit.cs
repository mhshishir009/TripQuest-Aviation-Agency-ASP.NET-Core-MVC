using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreIdentityWithOWIN.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteFareToTransit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "RouteFare",
                table: "TransitRouteFlights",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RouteFare",
                table: "TransitRouteFlights");
        }
    }
}
