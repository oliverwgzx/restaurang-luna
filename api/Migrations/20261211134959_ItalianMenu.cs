using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurang_luna.Migrations
{
    /// <inheritdoc />
    public partial class ItalianMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 9);

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 1,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Tunt skuren oxfilé, rucola, kapris och lagrad parmesan.", "Carpaccio di manzo", null, 195.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 2,
                columns: new[] { "Description", "IsPopular", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Krämig burrata, grillad radicchio, blodapelsin och pistage.", true, "Burrata e radicchio", null, 175.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 3,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Carnaroliris, svart tryffel, brynt smör och parmesan.", "Risotto al tartufo", null, 285.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 4,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Handgjord pasta fylld med hummer, saffran och basilika.", "Ravioli all'aragosta", null, 325.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 5,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Långkokt kalvlägg, saffransrisotto och gremolata.", "Ossobuco alla milanese", null, 365.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 6,
                columns: new[] { "Description", "IsPopular", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Mascarpone, espresso och mörk choklad.", true, "Tiramisù", null, 135.0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 1,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Classic pasta with creamy egg sauce, pancetta, and parmesan.", "Spaghetti Carbonara", "https://vasterbottensost.com/wp-content/uploads/2025/03/carbonara.jpg", 120.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 2,
                columns: new[] { "Description", "IsPopular", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Spicy tomato sauce with garlic, chili, and fresh parsley.", false, "Penne Arrabbiata", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS-3mx7DCimLIn1_B7a5JbY8SvzPT4jpahzeQ&s", 100.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 3,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Rich butter and parmesan sauce with silky fettuccine pasta.", "Fettuccine Alfredo", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQpfJYxux157r0GogK-XhDhxjnTvmQYVgaPUg&s", 140.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 4,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Layered pasta with beef ragù, béchamel, and parmesan.", "Lasagna Bolognese", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRkkjn3cMbzsNByc3-WkOob9H0c3ioINWgE5g&s", 160.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 5,
                columns: new[] { "Description", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Wood-fired pizza with tomato, mozzarella, and fresh basil.", "Margherita Pizza", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSpBDIHxbtMe_C5SJhO2AujarCzMCKXQpO6Qw&s", 110.0 });

            migrationBuilder.UpdateData(
                table: "Menus",
                keyColumn: "MenuId",
                keyValue: 6,
                columns: new[] { "Description", "IsPopular", "MenuItem", "PictureUrl", "Price" },
                values: new object[] { "Full-bodied Italian red wine, served by the glass.", false, "Red Wine (Glass)", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTLeLeVxyjldu8sSuMuPdL3EgzMT8Y68uWECg&s", 75.0 });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "MenuId", "Description", "IsPopular", "MenuItem", "PictureUrl", "Price" },
                values: new object[,]
                {
                    { 7, "Crisp Italian white wine, served chilled by the glass.", false, "White Wine (Glass)", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSiRqs99I_sHPJ6eWHmEKrMYo66ZWYNLDNnqg&s", 75.0 },
                    { 8, "Strong Italian coffee served in a small cup.", true, "Espresso", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRqpOw-kv9-J1OzjJICx_KZEU-KhhLYfYKF1w&s", 40.0 },
                    { 9, "Classic Italian dessert with mascarpone and espresso.", true, "Tiramisu", "https://staticcookist.akamaized.net/wp-content/uploads/sites/22/2024/09/THUMB-VIDEO-2_rev1-56.jpeg", 90.0 }
                });
        }
    }
}
