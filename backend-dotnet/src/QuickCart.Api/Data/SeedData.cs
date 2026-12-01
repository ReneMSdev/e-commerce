using QuickCart.Api.Domain;

namespace QuickCart.Api.Data;

/// <summary>
/// Starter catalog, generated from the frontend's original dummy data
/// (frontend/assets/assets.js). Applied by the InitialCreate migration.
/// IDs are fixed so links stay stable; the first two match the examples in
/// api-spec/openapi.yaml. "Garmin Venu 2" is filed under Watch (the dummy
/// data had it under Earphone).
///
/// FROZEN: this is migration history. Editing it makes the next migration
/// update or delete these rows in every database, overwriting whatever
/// sellers have changed since. Add new demo data another way.
/// </summary>
public static class SeedData
{
    public static readonly Product[] Products =
    [
        new()
        {
            Id = Guid.Parse("3f6c1a52-8b1e-4d6a-9c2f-1a7e5b9d0c11"),
            Name = "Apple AirPods Pro 2nd gen",
            Description = "Apple AirPods Pro (2nd Gen) with MagSafe Case (USB-C) provide excellent sound, active noise cancellation, and a comfortable fit. The USB-C case ensures quick charging, and they pair seamlessly with Apple devices for an effortless audio experience.",
            Category = Category.Earphone,
            Price = 499.99m,
            OfferPrice = 399.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/k4dafzhwhgcn5tnoylrw.webp", "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/j212frakb8hdrhvhajhg.webp", "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/imwuugqxsajuwqpkegb5.webp", "https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/k1oqaslw5tb3ebw01vvj.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 7, 16, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("8d2e4b71-0c3f-4e9a-b5d6-2f8a1c7e3b22"),
            Name = "Bose QuietComfort 45",
            Description = "The Bose QuietComfort 45 headphones are engineered for exceptional sound quality and unparalleled noise cancellation. With a 24-hour battery life and comfortable, lightweight design, these headphones deliver premium audio for any environment. Whether on a flight, in the office, or at home, the Bose QC45 blocks out distractions, offering an immersive listening experience.",
            Category = Category.Headphone,
            Price = 429.99m,
            OfferPrice = 329.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/m16coelz8ivkk9f0nwrz.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 8, 30, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("6eeb1b20-59b1-5477-b0ef-8e1ec70ac637"),
            Name = "Samsung Galaxy S23",
            Description = "The Samsung Galaxy S23 offers an all-encompassing mobile experience with its advanced AMOLED display, offering vibrant visuals and smooth interactions. Equipped with top-of-the-line fitness tracking features and cutting-edge technology, this phone delivers outstanding performance. With powerful hardware, a sleek design, and long battery life, the S23 is perfect for those who demand the best in mobile innovation.",
            Category = Category.Smartphone,
            Price = 899.99m,
            OfferPrice = 799.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/xjd4eprpwqs7odbera1w.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 9, 26, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("43f724d6-6313-52a5-9e9a-d24b444e12ee"),
            Name = "Garmin Venu 2",
            Description = "The Garmin Venu 2 smartwatch blends advanced fitness tracking with sophisticated design, offering a wealth of features such as heart rate monitoring, GPS, and sleep tracking. Built with a 24-hour battery life, this watch is ideal for fitness enthusiasts and anyone looking to enhance their daily lifestyle. With a stunning AMOLED display and customizable watch faces, the Venu 2 combines technology with style seamlessly.",
            Category = Category.Watch,
            Price = 399.99m,
            OfferPrice = 349.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/hdfi4u3fmprazpnrnaga.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 10, 17, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("52cd3423-9ab2-54a5-9734-5b676940830b"),
            Name = "PlayStation 5",
            Description = "The PlayStation 5 takes gaming to the next level with ultra-HD graphics, a powerful 825GB SSD, and ray tracing technology for realistic visuals. Whether you're into high-action games or immersive storytelling, the PS5 delivers fast loading times, seamless gameplay, and stunning visuals. It's a must-have for any serious gamer looking for the ultimate gaming experience.",
            Category = Category.Accessories,
            Price = 599.99m,
            OfferPrice = 499.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/dd3l13vfoartrgbvkkh5.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 11, 43, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("8de13a7f-1cac-59d9-9b54-4a8124ca6ce3"),
            Name = "Canon EOS R5",
            Description = "The Canon EOS R5 is a game-changing mirrorless camera with a 45MP full-frame sensor, offering ultra-high resolution and the ability to shoot 8K video. Whether you're capturing professional-quality stills or cinematic video footage, this camera delivers exceptional clarity, speed, and color accuracy. With advanced autofocus and in-body stabilization, the R5 is ideal for photographers and videographers alike.",
            Category = Category.Camera,
            Price = 4199.99m,
            OfferPrice = 3899.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/r5h370zuujvrw461c6wy.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 16, 28, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("2d8608ad-d93b-5fa0-964e-e54050aec96a"),
            Name = "MacBook Pro 16",
            Description = "The MacBook Pro 16, powered by Apple's M2 Pro chip, offers outstanding performance with 16GB RAM and a 512GB SSD. Whether you're editing high-resolution video, developing software, or multitasking with ease, this laptop can handle the toughest tasks. It features a stunning Retina display with True Tone technology, making it a top choice for professionals in creative industries or anyone who demands premium performance in a portable form.",
            Category = Category.Laptop,
            Price = 2799.99m,
            OfferPrice = 2499.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/rzri7kytphxalrm9rubd.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 19, 37, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("0b94855c-1857-554e-b963-bac73bdf3b63"),
            Name = "Sony WF-1000XM5",
            Description = "Sony WF-1000XM5 true wireless earbuds deliver immersive sound with Hi-Res Audio and advanced noise cancellation technology. Designed for comfort and quality, they provide a stable, snug fit for a secure listening experience. Whether you're working out or traveling, these earbuds will keep you connected with the world around you while enjoying rich, clear sound.",
            Category = Category.Earphone,
            Price = 349.99m,
            OfferPrice = 299.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/e3zjaupyumdkladmytke.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 21, 26, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("0a3f5b1f-641b-573c-8fca-688d1cbd2312"),
            Name = "Samsung Projector 4k",
            Description = "The Samsung 4K Projector offers an immersive cinematic experience with ultra-high-definition visuals and realistic color accuracy. Equipped with a built-in speaker, it delivers rich sound quality to complement its stunning 4K resolution. Perfect for movie nights, gaming, or presentations, this projector is the ultimate choice for creating an at-home theater experience or professional setting.",
            Category = Category.Accessories,
            Price = 1699.99m,
            OfferPrice = 1499.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/qqdcly8a8vkyciy9g0bw.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 22, 6, TimeSpan.Zero),
        },
        new()
        {
            Id = Guid.Parse("187e1af2-14aa-50fb-8d6f-b2884512ad55"),
            Name = "ASUS ROG Zephyrus G16",
            Description = "The ASUS ROG Zephyrus G16 gaming laptop is powered by the Intel Core i9 processor and features an RTX 4070 GPU, delivering top-tier gaming and performance. With 16GB of RAM and a 1TB SSD, this laptop is designed for gamers who demand extreme power, speed, and storage. Equipped with a stunning 16-inch display, it's built to handle the most demanding titles and applications with ease.",
            Category = Category.Laptop,
            Price = 2199.99m,
            OfferPrice = 1999.99m,
            Images = ["https://raw.githubusercontent.com/avinashdm/gs-images/main/quickcart/wig1urqgnkeyp4t2rtso.webp"],
            CreatedAt = new DateTimeOffset(2025, 2, 4, 11, 30, 19, TimeSpan.Zero),
        },
    ];
}
