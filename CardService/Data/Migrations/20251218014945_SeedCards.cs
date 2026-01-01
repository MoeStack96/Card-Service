using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardService.Migrations
{
    /// <inheritdoc />
    public partial class SeedCards : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "PlayerName", "Number", "Team", "Position", "Rarity", "ImageUrl" },
                values: new object[,]
                {
                    { "1", "Johan Brattberg", 1, "Helsingborg IF", "Målvakt", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Johan_Brattberg.jpg" },
                    { "2", "Emil Rådahl", 30, "Helsingborg IF", "Målvakt", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Emil_Radahl.jpg" },
                    { "3", "Wilhelm Nilsson", 3, "Helsingborg IF", "Back", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Wilhelm_Nilsson.jpg" },
                    { "4", "Marcus Mustać Gudmann", 4, "Helsingborg IF", "Back", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Marcus_Mustac_Gudmann.jpg" },
                    { "5", "Simon Bengtsson", 5, "Helsingborg IF", "Back", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Simon_Bengtsson.jpg" },
                    { "6", "Ture Görefält", 15, "Helsingborg IF", "Back", "Common", "https://www.hif.se/wp-content/uploads/2025/03/webbsida-1.png" },
                    { "7", "Benjamin Örn", 19, "Helsingborg IF", "Back", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Benjamin_Orn.jpg" },
                    { "8", "Max Bjurström", 22, "Helsingborg IF", "Back", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Max_Bjurstrom.jpg" },
                    { "9", "William Westerlund", 23, "Helsingborg IF", "Back", "Common", "https://www.hif.se/wp-content/uploads/2025/03/William_Westerlund.jpg" },
                    { "10", "Samuel Asoma", 6, "Helsingborg IF", "Mittfältare", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Samuel_Asoma.jpg" },
                    { "11", "Ervin Gigović", 8, "Helsingborg IF", "Mittfältare", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Ervin_Gigovic.jpg" },
                    { "12", "Lukas Kjellnäs", 14, "Helsingborg IF", "Mittfältare", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Lukas_Kjellnas.jpg" },
                    { "13", "Casper Ljung", 18, "Helsingborg IF", "Mittfältare", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Casper_Ljung.jpg" },
                    { "14", "Alvin Nordin", 31, "Helsingborg IF", "Mittfältare", "Common", "https://www.hif.se/wp-content/uploads/2025/03/AlvinNordin_720x720.png" },
                    { "15", "Wilhelm Loeper", 7, "Helsingborg IF", "Forward", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Wilhelm_Loeper.jpg" },
                    { "16", "Adam Akimey", 9, "Helsingborg IF", "Forward", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Akimey720x720.png" },
                    { "17", "Max Svensson", 10, "Helsingborg IF", "Forward", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Max_Svensson.jpg" },
                    { "18", "Alexander Johansson", 16, "Helsingborg IF", "Forward", "Common", "https://www.hif.se/wp-content/uploads/2025/07/AlleJohansson_hemsida.png" },
                    { "19", "Baker Amer", 20, "Helsingborg IF", "Forward", "Common", "https://www.hif.se/wp-content/uploads/2025/03/Baker_Amer.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValues: new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19" });
        }
    }
}
