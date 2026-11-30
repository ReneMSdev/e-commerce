using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuickCart.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                    category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    offer_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    images = table.Column<string[]>(type: "text[]", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "id", "category", "created_at", "description", "images", "name", "offer_price", "price" },
                values: new object[,]
                {
                    { new Guid("0a3f5b1f-641b-573c-8fca-688d1cbd2312"), "Accessories", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 22, 6, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The Samsung 4K Projector offers an immersive cinematic experience with ultra-high-definition visuals and realistic color accuracy. Equipped with a built-in speaker, it delivers rich sound quality to complement its stunning 4K resolution. Perfect for movie nights, gaming, or presentations, this projector is the ultimate choice for creating an at-home theater experience or professional setting.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/qqdcly8a8vkyciy9g0bw.webp" }, "Samsung Projector 4k", 1499.99m, 1699.99m },
                    { new Guid("0b94855c-1857-554e-b963-bac73bdf3b63"), "Earphone", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 21, 26, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Sony WF-1000XM5 true wireless earbuds deliver immersive sound with Hi-Res Audio and advanced noise cancellation technology. Designed for comfort and quality, they provide a stable, snug fit for a secure listening experience. Whether you're working out or traveling, these earbuds will keep you connected with the world around you while enjoying rich, clear sound.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/e3zjaupyumdkladmytke.webp" }, "Sony WF-1000XM5", 299.99m, 349.99m },
                    { new Guid("187e1af2-14aa-50fb-8d6f-b2884512ad55"), "Laptop", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 30, 19, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The ASUS ROG Zephyrus G16 gaming laptop is powered by the Intel Core i9 processor and features an RTX 4070 GPU, delivering top-tier gaming and performance. With 16GB of RAM and a 1TB SSD, this laptop is designed for gamers who demand extreme power, speed, and storage. Equipped with a stunning 16-inch display, it's built to handle the most demanding titles and applications with ease.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/wig1urqgnkeyp4t2rtso.webp" }, "ASUS ROG Zephyrus G16", 1999.99m, 2199.99m },
                    { new Guid("2d8608ad-d93b-5fa0-964e-e54050aec96a"), "Laptop", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 19, 37, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The MacBook Pro 16, powered by Apple's M2 Pro chip, offers outstanding performance with 16GB RAM and a 512GB SSD. Whether you're editing high-resolution video, developing software, or multitasking with ease, this laptop can handle the toughest tasks. It features a stunning Retina display with True Tone technology, making it a top choice for professionals in creative industries or anyone who demands premium performance in a portable form.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/rzri7kytphxalrm9rubd.webp" }, "MacBook Pro 16", 2499.99m, 2799.99m },
                    { new Guid("3f6c1a52-8b1e-4d6a-9c2f-1a7e5b9d0c11"), "Earphone", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 7, 16, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Apple AirPods Pro (2nd Gen) with MagSafe Case (USB-C) provide excellent sound, active noise cancellation, and a comfortable fit. The USB-C case ensures quick charging, and they pair seamlessly with Apple devices for an effortless audio experience.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/k4dafzhwhgcn5tnoylrw.webp", "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/j212frakb8hdrhvhajhg.webp", "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/imwuugqxsajuwqpkegb5.webp", "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/k1oqaslw5tb3ebw01vvj.webp" }, "Apple AirPods Pro 2nd gen", 399.99m, 499.99m },
                    { new Guid("43f724d6-6313-52a5-9e9a-d24b444e12ee"), "Watch", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 10, 17, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The Garmin Venu 2 smartwatch blends advanced fitness tracking with sophisticated design, offering a wealth of features such as heart rate monitoring, GPS, and sleep tracking. Built with a 24-hour battery life, this watch is ideal for fitness enthusiasts and anyone looking to enhance their daily lifestyle. With a stunning AMOLED display and customizable watch faces, the Venu 2 combines technology with style seamlessly.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/hdfi4u3fmprazpnrnaga.webp" }, "Garmin Venu 2", 349.99m, 399.99m },
                    { new Guid("52cd3423-9ab2-54a5-9734-5b676940830b"), "Accessories", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 11, 43, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The PlayStation 5 takes gaming to the next level with ultra-HD graphics, a powerful 825GB SSD, and ray tracing technology for realistic visuals. Whether you're into high-action games or immersive storytelling, the PS5 delivers fast loading times, seamless gameplay, and stunning visuals. It's a must-have for any serious gamer looking for the ultimate gaming experience.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/dd3l13vfoartrgbvkkh5.webp" }, "PlayStation 5", 499.99m, 599.99m },
                    { new Guid("6eeb1b20-59b1-5477-b0ef-8e1ec70ac637"), "Smartphone", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 9, 26, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The Samsung Galaxy S23 offers an all-encompassing mobile experience with its advanced AMOLED display, offering vibrant visuals and smooth interactions. Equipped with top-of-the-line fitness tracking features and cutting-edge technology, this phone delivers outstanding performance. With powerful hardware, a sleek design, and long battery life, the S23 is perfect for those who demand the best in mobile innovation.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/xjd4eprpwqs7odbera1w.webp" }, "Samsung Galaxy S23", 799.99m, 899.99m },
                    { new Guid("8d2e4b71-0c3f-4e9a-b5d6-2f8a1c7e3b22"), "Headphone", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 8, 30, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The Bose QuietComfort 45 headphones are engineered for exceptional sound quality and unparalleled noise cancellation. With a 24-hour battery life and comfortable, lightweight design, these headphones deliver premium audio for any environment. Whether on a flight, in the office, or at home, the Bose QC45 blocks out distractions, offering an immersive listening experience.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/m16coelz8ivkk9f0nwrz.webp" }, "Bose QuietComfort 45", 329.99m, 429.99m },
                    { new Guid("8de13a7f-1cac-59d9-9b54-4a8124ca6ce3"), "Camera", new DateTimeOffset(new DateTime(2025, 2, 4, 11, 16, 28, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The Canon EOS R5 is a game-changing mirrorless camera with a 45MP full-frame sensor, offering ultra-high resolution and the ability to shoot 8K video. Whether you're capturing professional-quality stills or cinematic video footage, this camera delivers exceptional clarity, speed, and color accuracy. With advanced autofocus and in-body stabilization, the R5 is ideal for photographers and videographers alike.", new[] { "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/r5h370zuujvrw461c6wy.webp" }, "Canon EOS R5", 3899.99m, 4199.99m }
                });

            migrationBuilder.CreateIndex(
                name: "ix_products_category",
                table: "products",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "ix_products_created_at",
                table: "products",
                column: "created_at");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "products");
        }
    }
}
