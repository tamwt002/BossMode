using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantApp.Migrations
{
    public partial class SeedOpeningHours : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Restaurant SET OpeningDays = '2,3,4,5,6,7' WHERE ID = 1");
            migrationBuilder.Sql("UPDATE Restaurant SET OpeningHours = '12,13,17,18,19,20' WHERE ID = 1");
            migrationBuilder.Sql("UPDATE Restaurant SET OpeningDays = '3,4,5,6,7' WHERE ID = 2");
            migrationBuilder.Sql("UPDATE Restaurant SET OpeningHours = '10,11,12,13,17,18,19,20' WHERE ID = 2");
            migrationBuilder.Sql("UPDATE Restaurant SET OpeningDays = '1,2,3,4,5,6,7' WHERE ID = 3");
            migrationBuilder.Sql("UPDATE Restaurant SET OpeningHours = '17,18,19,20,21,22' WHERE ID = 3");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
