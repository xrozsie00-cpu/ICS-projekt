using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GameLauncher.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ExpandSeedSampleData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Studios",
                columns: new[] { "Id", "Country", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "USA", "American game studio behind Half-Life and Portal.", "Valve" },
                    { new Guid("12121212-1212-1212-1212-121212121212"), "USA", "Independent studio known for stylized action games.", "Supergiant Games" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Poland", "Polish game studio known for story-driven RPGs.", "CD Projekt Red" },
                    { new Guid("34343434-3434-3434-3434-343434343434"), "Sweden", "Swedish studio behind the sandbox hit Minecraft.", "Mojang Studios" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FirstName", "LastName", "Username" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333333"), "alice.novak@example.com", "Alice", "Novak", "alice.n" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "bob.svoboda@example.com", "Bob", "Svoboda", "bob.s" },
                    { new Guid("56565656-5656-5656-5656-565656565656"), "clara.dvorak@example.com", "Clara", "Dvorak", "clara.d" },
                    { new Guid("78787878-7878-7878-7878-787878787878"), "david.marek@example.com", "David", "Marek", "david.m" }
                });

            migrationBuilder.InsertData(
                table: "GameTitles",
                columns: new[] { "Id", "Category", "Description", "Name", "PegiRating", "StudioId" },
                values: new object[,]
                {
                    { new Guid("10101010-1010-1010-1010-101010101010"), "Sandbox", "Creative sandbox game focused on building, survival and exploration.", "Minecraft", 7, new Guid("34343434-3434-3434-3434-343434343434") },
                    { new Guid("13131313-1313-1313-1313-131313131313"), "Action RPG", "Action RPG with narrated storytelling and hand-painted visuals.", "Bastion", 12, new Guid("12121212-1212-1212-1212-121212121212") },
                    { new Guid("88888888-8888-8888-8888-888888888888"), "FPS", "Sci-fi first-person shooter focused on physics and storytelling.", "Half-Life 2", 16, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("99999999-9999-9999-9999-999999999999"), "Puzzle", "Puzzle-platform game based on portals and co-op challenges.", "Portal 2", 12, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "RPG", "Open-world fantasy RPG following Geralt of Rivia.", "The Witcher 3", 18, new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("efefefef-efef-efef-efef-efefefefefef"), "Roguelike", "Fast-paced roguelike dungeon crawler inspired by Greek mythology.", "Hades", 12, new Guid("12121212-1212-1212-1212-121212121212") }
                });

            migrationBuilder.InsertData(
                table: "Libraries",
                columns: new[] { "Id", "Name", "UserId" },
                values: new object[,]
                {
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Alice Main Library", new Guid("33333333-3333-3333-3333-333333333333") },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "Alice Favorites", new Guid("33333333-3333-3333-3333-333333333333") },
                    { new Guid("77777777-7777-7777-7777-777777777777"), "Bob Collection", new Guid("44444444-4444-4444-4444-444444444444") },
                    { new Guid("90909090-9090-9090-9090-909090909090"), "Clara Story Games", new Guid("56565656-5656-5656-5656-565656565656") },
                    { new Guid("abababab-abab-abab-abab-abababababab"), "David Sandbox Library", new Guid("78787878-7878-7878-7878-787878787878") },
                    { new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd"), "David Co-op Nights", new Guid("78787878-7878-7878-7878-787878787878") }
                });

            migrationBuilder.InsertData(
                table: "LibraryGameTitles",
                columns: new[] { "Id", "GameTitleId", "LibraryId" },
                values: new object[,]
                {
                    { new Guid("14141414-1414-1414-1414-141414141414"), new Guid("efefefef-efef-efef-efef-efefefefefef"), new Guid("90909090-9090-9090-9090-909090909090") },
                    { new Guid("15151515-1515-1515-1515-151515151515"), new Guid("13131313-1313-1313-1313-131313131313"), new Guid("90909090-9090-9090-9090-909090909090") },
                    { new Guid("16161616-1616-1616-1616-161616161616"), new Guid("10101010-1010-1010-1010-101010101010"), new Guid("abababab-abab-abab-abab-abababababab") },
                    { new Guid("17171717-1717-1717-1717-171717171717"), new Guid("99999999-9999-9999-9999-999999999999"), new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd") },
                    { new Guid("18181818-1818-1818-1818-181818181818"), new Guid("efefefef-efef-efef-efef-efefefefefef"), new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd") },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("88888888-8888-8888-8888-888888888888"), new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new Guid("99999999-9999-9999-9999-999999999999"), new Guid("55555555-5555-5555-5555-555555555555") },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("77777777-7777-7777-7777-777777777777") },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), new Guid("99999999-9999-9999-9999-999999999999"), new Guid("66666666-6666-6666-6666-666666666666") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("14141414-1414-1414-1414-141414141414"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("15151515-1515-1515-1515-151515151515"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("16161616-1616-1616-1616-161616161616"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("17171717-1717-1717-1717-171717171717"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("18181818-1818-1818-1818-181818181818"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"));

            migrationBuilder.DeleteData(
                table: "LibraryGameTitles",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"));

            migrationBuilder.DeleteData(
                table: "GameTitles",
                keyColumn: "Id",
                keyValue: new Guid("10101010-1010-1010-1010-101010101010"));

            migrationBuilder.DeleteData(
                table: "GameTitles",
                keyColumn: "Id",
                keyValue: new Guid("13131313-1313-1313-1313-131313131313"));

            migrationBuilder.DeleteData(
                table: "GameTitles",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"));

            migrationBuilder.DeleteData(
                table: "GameTitles",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"));

            migrationBuilder.DeleteData(
                table: "GameTitles",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "GameTitles",
                keyColumn: "Id",
                keyValue: new Guid("efefefef-efef-efef-efef-efefefefefef"));

            migrationBuilder.DeleteData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.DeleteData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"));

            migrationBuilder.DeleteData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("90909090-9090-9090-9090-909090909090"));

            migrationBuilder.DeleteData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("abababab-abab-abab-abab-abababababab"));

            migrationBuilder.DeleteData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("cdcdcdcd-cdcd-cdcd-cdcd-cdcdcdcdcdcd"));

            migrationBuilder.DeleteData(
                table: "Studios",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Studios",
                keyColumn: "Id",
                keyValue: new Guid("12121212-1212-1212-1212-121212121212"));

            migrationBuilder.DeleteData(
                table: "Studios",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Studios",
                keyColumn: "Id",
                keyValue: new Guid("34343434-3434-3434-3434-343434343434"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("56565656-5656-5656-5656-565656565656"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("78787878-7878-7878-7878-787878787878"));
        }
    }
}
