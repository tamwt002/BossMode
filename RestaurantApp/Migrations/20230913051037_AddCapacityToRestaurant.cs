using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantApp.Migrations
{
    public partial class AddCapacityToRestaurant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Restaurant",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("UPDATE Restaurant SET Capacity=75 WHERE Id = 1");
            migrationBuilder.Sql("UPDATE Restaurant SET Capacity=45 WHERE Id = 2");
            migrationBuilder.Sql("UPDATE Restaurant SET Capacity=60 WHERE Id = 3");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Restaurant");
        }
    }
}
