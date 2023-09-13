using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantApp.Migrations
{
    public partial class AddBookingFeeToRestaurant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BookingFee",
                table: "Restaurant",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("UPDATE Restaurant SET BookingFee=75 WHERE Id = 1");
            migrationBuilder.Sql("UPDATE Restaurant SET BookingFee=100 WHERE Id = 2");
            migrationBuilder.Sql("UPDATE Restaurant SET BookingFee=100 WHERE Id = 3");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingFee",
                table: "Restaurant");
        }
    }
}
