using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantApp.Migrations
{
    public partial class CreateBanquet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Banquet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RestaurantId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banquet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Banquet_Restaurant_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Banquet_RestaurantId",
                table: "Banquet",
                column: "RestaurantId");

            migrationBuilder.InsertData(
                table: "Banquet",
                columns: new[] { "Name", "RestaurantId" },
                values: new object[,] {
                    { "Share Banquet $55PP", 1 },
                    { "Feast Banquet $70PP", 1 },
                    { "Banquet A", 2 },
                    { "Banquet B", 2 },
                    { "Papas Fritas", 3 },
                    { "Smokey Chicken", 3 },
                    { "Taquitos Dorados", 3 },
                    { "Nachos", 3 },
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Banquet");
        }
    }
}
