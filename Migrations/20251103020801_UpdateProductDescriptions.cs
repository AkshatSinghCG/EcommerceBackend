using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceApi.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "15.6-inch 4K display, Intel i7 12th Gen, 16GB RAM, 1TB SSD, NVIDIA RTX 3060, Windows 11 Pro - Perfect for work and gaming", "Ultrabook Pro Laptop" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "6.7-inch OLED display, 5G, 256GB storage, 12GB RAM, Triple camera system (48MP main), All-day battery life with fast charging", "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?auto=format&fit=crop&w=600&h=400", "Smartphone X14", 799.00m, 4.7999999999999998, 410, 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "27-inch 4K UHD IPS Display, HDR 400, 144Hz refresh rate, 1ms response time, AMD FreeSync Premium - Perfect for content creation", "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=600&h=400", "4K UHD Monitor", 350.00m, 4.7000000000000002, 220, 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Active noise cancelling, 40-hour battery life, Bluetooth 5.2, Hi-Res Audio certified, Built-in mic with voice assistant support", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=600&h=400", "NoiseGuard Pro Headphones", 199.99m, 4.4000000000000004, 95, 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Always-on AMOLED display, 5-day battery life, Advanced health monitoring, GPS, 50m water resistance, Sleep tracking", "https://images.unsplash.com/photo-1546868871-7041f2a55e12?auto=format&fit=crop&w=600&h=400", "SmartWatch Elite", 249.00m, 4.0999999999999996, 60, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Hot-swappable switches, RGB backlight, PBT keycaps, USB-C, N-key rollover, Customizable macros, Palm rest included", "https://images.unsplash.com/photo-1601445638532-3c6f6c3aa1d6?auto=format&fit=crop&w=600&h=400", "Pro Mechanical Keyboard", 80.00m, 4.5, 76, 75 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "NVMe PCIe 4.0, 7000MB/s read speeds, 5300MB/s write speeds, 5-year warranty, Hardware encryption", "https://images.unsplash.com/photo-1597872200969-2b65d56bd16b?auto=format&fit=crop&w=600&h=400", "Ultra SSD 1TB", 120.00m, 4.5999999999999996, 89, 55 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Description", "Name" },
                values: new object[] { "4K Ultra HD, 60fps, Auto-focus, Built-in ring light, Dual stereo mics, Privacy shutter, Streaming software included", "StreamPro Webcam" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "25,000 DPI optical sensor, 100-hour battery life, 8 programmable buttons, Ergonomic design, Quick charging", "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?auto=format&fit=crop&w=600&h=400", "Precision Wireless Mouse", 25.50m, 4.2000000000000002, 40, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Description", "Name" },
                values: new object[] { "8-in-1 adapter: HDMI 4K, 100W PD charging, 2x USB 3.0, SD/microSD, Ethernet, 3.5mm audio - Aluminum design", "MultiPort USB-C Hub" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Comprehensive guide to React 18, Hooks, Redux Toolkit, and Next.js. Includes real-world projects and deployment strategies. 2025 Edition", "Modern Web Development with React" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Advanced C# programming with latest features: Pattern matching, Records, Top-level statements, Minimal APIs, and Cloud-native development", "C# 12 and .NET 9 Masterclass" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Master Python with pandas, NumPy, scikit-learn, and TensorFlow. Includes machine learning projects and data visualization techniques", "https://images.unsplash.com/photo-1515524738708-327f6b0037a7?auto=format&fit=crop&w=600&h=400", "Python for Data Science", 39.99m, 4.4000000000000004, 210, 70 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "F. Scott Fitzgerald's masterpiece with detailed annotations, historical context, and literary analysis. Includes rare author letters", "https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&w=600&h=400", "The Great Gatsby (Annotated)", 12.99m, 4.2000000000000002, 540, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Award-winning science fiction novel exploring parallel universes, quantum computing, and the nature of consciousness. International bestseller", "https://images.unsplash.com/photo-1518498506827-c2def3c4431c?auto=format&fit=crop&w=600&h=400", "Quantum Horizon", 18.50m, 4.0999999999999996, 230, 120 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "100+ recipes from 30 countries, with step-by-step photos, ingredient substitutions, and cultural insights. Perfect for home chefs", "https://images.unsplash.com/photo-1589118949245-7d38baf380d6?auto=format&fit=crop&w=600&h=400", "Global Kitchen: A Culinary Journey", 22.00m, 3.8999999999999999, 45, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Comprehensive history of Ancient Rome from founding to fall. Features new archaeological discoveries and scholarly interpretations", "https://images.unsplash.com/photo-1505664194779-8beaceb93744?auto=format&fit=crop&w=600&h=400", "SPQR: Imperial Rome", 29.99m, 4.0, 32, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Gripping psychological thriller about a cold case detective facing her darkest investigation yet. Best Mystery Award 2025", "The Silent Witness" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "Description", "Name" },
                values: new object[] { "In-depth biographies of 10 revolutionary tech leaders, featuring exclusive interviews and behind-the-scenes insights", "Tech Titans: Innovators Who Changed the World" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Contemporary poetry collection exploring themes of technology, nature, and human connection in the digital age. Award-winning anthology", "Verses of Tomorrow" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Waterproof and breathable winter jacket with thermal insulation, removable hood, multiple pockets, and reflective details. -20°C rated", "https://images.unsplash.com/photo-1551028719-00167b16eac5?auto=format&fit=crop&w=600&h=400", "Premium Winter Jacket", 120.00m, 4.4000000000000004, 11, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Tailored fit dress shirt in Egyptian cotton (120s), wrinkle-resistant, mother-of-pearl buttons, French cuffs. Perfect for formal occasions", "https://images.unsplash.com/photo-1563630423918-b58f07336ac5?auto=format&fit=crop&w=600&h=400", "Designer Dress Shirt", 45.00m, 4.0, 47, 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Lightweight running shoes with responsive cushioning, breathable mesh upper, carbon fiber plate, and superior grip. Perfect for marathons", "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=600&h=400", "Performance Sneakers", 75.00m, 4.2999999999999998, 66, 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Slim-fit jeans in Japanese selvedge denim, hand-distressed details, reinforced stitching, and eco-friendly washing process", "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=600&h=400", "Premium Denim Jeans", 40.00m, 4.0999999999999996, 140, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Premium cotton-blend hoodie with brushed interior, kangaroo pocket, ribbed cuffs, and adjustable drawstring hood. Athletic fit", "https://images.unsplash.com/photo-1556821840-3a63f95609a7?auto=format&fit=crop&w=600&h=400", "Luxury Hoodie", 35.00m, 3.8999999999999999, 22, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "ReviewCount", "StockQuantity" },
                values: new object[] { "100% organic cotton t-shirt, pre-shrunk, enzyme-washed for softness, reinforced shoulder seams. Sustainable production", "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=600&h=400", "Organic Cotton T-Shirt", 15.00m, 90, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "100% merino wool beanie, temperature-regulating, moisture-wicking, double-layered for warmth. One size fits most", "https://images.unsplash.com/photo-1576871337632-b9aef4c17ab9?auto=format&fit=crop&w=600&h=400", "Merino Wool Beanie", 12.00m, 4.2000000000000002, 33, 300 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Quick-dry cargo shorts with UPF 50+ protection, zip-off legs, multiple secure pockets. Perfect for hiking and travel", "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?auto=format&fit=crop&w=600&h=400", "Adventure Cargo Shorts", 28.00m, 3.8999999999999999, 27, 110 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Handcrafted full-grain leather belt with brass buckle, hand-burnished edges, and traditional saddle stitching. Made in Italy", "https://images.unsplash.com/photo-1553531889-e6cf4d692b1b?auto=format&fit=crop&w=600&h=400", "Artisan Leather Belt", 22.00m, 4.0999999999999996, 55, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "3-pack moisture-wicking socks with arch compression, cushioned heel, and seamless toe. Perfect for running and sports", "https://images.unsplash.com/photo-1586350977771-b3b0abd50c82?auto=format&fit=crop&w=600&h=400", "Athletic Performance Socks", 10.00m, 3.7999999999999998, 9, 400 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Single-origin Arabica beans from Ethiopian highlands, medium roast, Fair Trade certified. Notes of berries and dark chocolate", "https://images.unsplash.com/photo-1447933601403-0c6688de566e?auto=format&fit=crop&w=600&h=400", "Organic Coffee Beans", 12.99m, 4.5, 300, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Locally sourced, antibiotic-free chicken breast. Individually vacuum-sealed portions, perfect for meal prep", "https://images.unsplash.com/photo-1604503468506-a8da13d82791?auto=format&fit=crop&w=600&h=400", "Free-Range Chicken Breast", 5.99m, 4.2999999999999998, 29, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Stone-ground wheat, naturally leavened sourdough bread. No preservatives, baked fresh daily. High in fiber and protein", "Artisan Whole Wheat Bread" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "ReviewCount", "StockQuantity" },
                values: new object[] { "Whole grain blend with quinoa, almonds, and dried berries. No artificial colors or preservatives. Rich in fiber and omega-3", "https://images.unsplash.com/photo-1557442829-c73b3530716f?auto=format&fit=crop&w=600&h=400", "Premium Breakfast Cereal", 4.80m, 110, 250 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Large brown eggs from free-range hens. Certified organic, rich in omega-3. From local family farms", "https://images.unsplash.com/photo-1582722872445-44dc5f7e3c8f?auto=format&fit=crop&w=600&h=400", "Farm-Fresh Eggs", 3.20m, 4.0999999999999996, 64, 600 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Hand-picked Honeycrisp apples from certified organic orchards. Sweet-tart flavor, perfect for snacking or baking", "https://images.unsplash.com/photo-1568702846914-96b305d2aaeb?auto=format&fit=crop&w=600&h=400", "Organic Apples", 3.99m, 4.2000000000000002, 75, 500 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Whole milk from grass-fed cows, pasteurized at low temperatures to preserve nutrients. No hormones or antibiotics", "https://images.unsplash.com/photo-1563636619-e9143da7973b?auto=format&fit=crop&w=600&h=400", "Fresh Organic Milk", 4.50m, 4.0, 43, 300 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Bronze-cut Italian spaghetti made from durum wheat semolina. Rough texture perfect for sauce adhesion", "https://images.unsplash.com/photo-1551462147-37885acc36f1?auto=format&fit=crop&w=600&h=400", "Premium Pasta", 1.50m, 3.7999999999999998, 8, 700 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Organic Cavendish bananas, ethically sourced. Perfect ripeness guaranteed, rich in potassium and fiber", "https://images.unsplash.com/photo-1528825871115-3581a5387919?auto=format&fit=crop&w=600&h=400", "Fresh Bananas", 1.99m, 3.7000000000000002, 20, 800 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40,
                columns: new[] { "Description", "Name" },
                values: new object[] { "100% pure orange juice from Florida oranges, cold-pressed daily. No added sugars or preservatives", "Fresh-Squeezed Orange Juice" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Advanced running shoes with responsive cushioning, carbon fiber plate, breathable mesh, and superior energy return. Available in multiple sizes", "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=600&h=400", "Pro Performance Running Shoes", 85.00m, 4.2000000000000002, 130, 70 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Professional-grade tennis racket with graphite composite frame, 100 sq inch head, 16x19 string pattern. Includes protective cover", "https://images.unsplash.com/photo-1595435934249-5df7ed86e1c0?auto=format&fit=crop&w=600&h=400", "Elite Tennis Racket", 55.00m, 4.2999999999999998, 88, 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Official NBA size basketball, genuine leather construction, advanced moisture-wicking technology. Perfect for indoor/outdoor play", "https://images.unsplash.com/photo-1546519638-68e109498ffc?auto=format&fit=crop&w=600&h=400", "Premium Basketball", 24.99m, 4.0, 55, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "FIFA-approved size 5 soccer ball, thermal-bonded seamless construction, premium TPU cover with textured surface for better control", "https://images.unsplash.com/photo-1552667466-07770ae110d0?auto=format&fit=crop&w=600&h=400", "Pro Soccer Ball", 22.00m, 4.0999999999999996, 40, 120 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "CPSC-certified bicycle helmet with MIPS protection system, adjustable fit, 18 vents, and removable visor. Aerodynamic design", "https://images.unsplash.com/photo-1557803175-2d5c1dca7c63?auto=format&fit=crop&w=600&h=400", "Advanced Safety Bike Helmet", 45.00m, 4.0999999999999996, 19, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 46,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Extra-thick (6mm) non-slip yoga mat, eco-friendly TPE material, alignment lines for proper positioning, includes carrying strap", "https://images.unsplash.com/photo-1592432678016-e910b452f9a2?auto=format&fit=crop&w=600&h=400", "Premium Yoga Mat", 18.00m, 4.2000000000000002, 70, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 47,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "5-25lb adjustable dumbbell pair, quick-change weight selection, knurled chrome handles, compact storage design", "https://images.unsplash.com/photo-1583454110551-21f2fa2afe61?auto=format&fit=crop&w=600&h=400", "Adjustable Dumbbell Set", 15.00m, 3.8999999999999999, 12, 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 48,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Premium 3-piece construction golf balls, urethane cover, optimized dimple pattern for reduced drag. Pack of 12", "https://images.unsplash.com/photo-1535131749006-b7f58c99034b?auto=format&fit=crop&w=600&h=400", "Tour Pro Golf Balls", 30.00m, 4.0, 22, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 49,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Adjustable length speed rope with ball bearings, lightweight aluminum handles, includes spare cable and carrying case", "Pro Speed Jump Rope" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 50,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "ReviewCount", "StockQuantity" },
                values: new object[] { "32oz vacuum-insulated stainless steel water bottle, keeps drinks cold 24hrs/hot 12hrs, leak-proof lid with sport cap", "https://images.unsplash.com/photo-1523362628745-0c100150b504?auto=format&fit=crop&w=600&h=400", "Insulated Sports Bottle", 20.00m, 25, 300 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "A powerful laptop for all your needs.", "Laptop" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Ergonomic wireless mouse.", "https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?auto=format&fit=crop&w=600&h=400", "Wireless Mouse", 25.50m, 4.2000000000000002, 40, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Keyboard with tactile switches.", "https://images.unsplash.com/photo-1601445638532-3c6f6c3aa1d6?auto=format&fit=crop&w=600&h=400", "Mechanical Keyboard", 80.00m, 4.5, 76, 75 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A 27-inch 4K UHD Monitor.", "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=600&h=400", "4K Monitor", 350.00m, 4.7000000000000002, 220, 30 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Noise-cancelling over-ear headphones.", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=600&h=400", "Bluetooth Headphones", 199.99m, 4.4000000000000004, 95, 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Latest model smartphone.", "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?auto=format&fit=crop&w=600&h=400", "Smartphone", 799.00m, 4.7999999999999998, 410, 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Fitness tracking smart watch.", "https://images.unsplash.com/photo-1546868871-7041f2a55e12?auto=format&fit=crop&w=600&h=400", "Smart Watch", 249.00m, 4.0999999999999996, 60, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Description", "Name" },
                values: new object[] { "1080p HD webcam for streaming.", "Webcam" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "1TB portable solid state drive.", "https://images.unsplash.com/photo-1597872200969-2b65d56bd16b?auto=format&fit=crop&w=600&h=400", "Portable SSD", 120.00m, 4.5999999999999996, 89, 55 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Description", "Name" },
                values: new object[] { "8-in-1 USB-C adapter hub.", "USB-C Hub" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Learn React from scratch.", "React Book" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Description", "Name" },
                values: new object[] { "In-depth guide to C#.", "C# Programming" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A classic novel.", "https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&w=600&h=400", "The Great Gatsby", 12.99m, 4.2000000000000002, 540, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A best-selling science fiction novel.", "https://images.unsplash.com/photo-1518498506827-c2def3c4431c?auto=format&fit=crop&w=600&h=400", "Sci-Fi Novel", 18.50m, 4.0999999999999996, 230, 120 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "100 easy recipes.", "https://images.unsplash.com/photo-1589118949245-7d38baf380d6?auto=format&fit=crop&w=600&h=400", "Cookbook", 22.00m, 3.8999999999999999, 45, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A detailed look at the Roman Empire.", "https://images.unsplash.com/photo-1505664194779-8beaceb93744?auto=format&fit=crop&w=600&h=400", "History of Rome", 29.99m, 4.0, 32, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Introduction to Python programming.", "https://images.unsplash.com/photo-1515524738708-327f6b0037a7?auto=format&fit=crop&w=600&h=400", "Python for Beginners", 39.99m, 4.4000000000000004, 210, 70 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                columns: new[] { "Description", "Name" },
                values: new object[] { "A gripping mystery.", "Mystery Thriller" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Biography of a famous figure.", "Biography" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                columns: new[] { "Description", "Name" },
                values: new object[] { "A collection of modern poetry.", "Poetry Collection" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A comfortable cotton t-shirt.", "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=600&h=400", "T-Shirt", 15.00m, 4.0, 90, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Blue denim jeans.", "https://images.unsplash.com/photo-1542272604-787c3835535d?auto=format&fit=crop&w=600&h=400", "Jeans", 40.00m, 4.0999999999999996, 140, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A warm fleece hoodie.", "https://images.unsplash.com/photo-1556821840-3a63f95609a7?auto=format&fit=crop&w=600&h=400", "Hoodie", 35.00m, 3.8999999999999999, 22, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Running sneakers.", "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=600&h=400", "Sneakers", 75.00m, 4.2999999999999998, 66, 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 25,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A warm winter beanie.", "https://images.unsplash.com/photo-1576871337632-b9aef4c17ab9?auto=format&fit=crop&w=600&h=400", "Beanie", 12.00m, 4.2000000000000002, 33, 300 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 26,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "ReviewCount", "StockQuantity" },
                values: new object[] { "A formal cotton dress shirt.", "https://images.unsplash.com/photo-1563630423918-b58f07336ac5?auto=format&fit=crop&w=600&h=400", "Dress Shirt", 45.00m, 47, 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 27,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A 3-pack of cotton socks.", "https://images.unsplash.com/photo-1586350977771-b3b0abd50c82?auto=format&fit=crop&w=600&h=400", "Socks", 10.00m, 3.7999999999999998, 9, 400 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 28,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A waterproof winter jacket.", "https://images.unsplash.com/photo-1551028719-00167b16eac5?auto=format&fit=crop&w=600&h=400", "Winter Jacket", 120.00m, 4.4000000000000004, 11, 40 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 29,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Casual cargo shorts.", "https://images.unsplash.com/photo-1591195853828-11db59a44f6b?auto=format&fit=crop&w=600&h=400", "Shorts", 28.00m, 3.8999999999999999, 27, 110 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 30,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A genuine leather belt.", "https://images.unsplash.com/photo-1553531889-e6cf4d692b1b?auto=format&fit=crop&w=600&h=400", "Leather Belt", 22.00m, 4.0999999999999996, 55, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 31,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "1kg of fresh apples.", "https://images.unsplash.com/photo-1568702846914-96b305d2aaeb?auto=format&fit=crop&w=600&h=400", "Apples", 3.99m, 4.2000000000000002, 75, 500 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 32,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "1 gallon of whole milk.", "https://images.unsplash.com/photo-1563636619-e9143da7973b?auto=format&fit=crop&w=600&h=400", "Milk", 4.50m, 4.0, 43, 300 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 33,
                columns: new[] { "Description", "Name" },
                values: new object[] { "A loaf of whole wheat bread.", "Bread" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 34,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "ReviewCount", "StockQuantity" },
                values: new object[] { "A dozen large eggs.", "https://images.unsplash.com/photo-1582722872445-44dc5f7e3c8f?auto=format&fit=crop&w=600&h=400", "Eggs", 3.20m, 64, 600 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 35,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "1lb of boneless chicken breast.", "https://images.unsplash.com/photo-1604503468506-a8da13d82791?auto=format&fit=crop&w=600&h=400", "Chicken Breast", 5.99m, 4.2999999999999998, 29, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 36,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A box of spaghetti.", "https://images.unsplash.com/photo-1551462147-37885acc36f1?auto=format&fit=crop&w=600&h=400", "Pasta", 1.50m, 3.7999999999999998, 8, 700 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 37,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A bag of whole bean coffee.", "https://images.unsplash.com/photo-1447933601403-0c6688de566e?auto=format&fit=crop&w=600&h=400", "Coffee", 12.99m, 4.5, 300, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 38,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A bunch of bananas.", "https://images.unsplash.com/photo-1528825871115-3581a5387919?auto=format&fit=crop&w=600&h=400", "Bananas", 1.99m, 3.7000000000000002, 20, 800 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 39,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A box of breakfast cereal.", "https://images.unsplash.com/photo-1557442829-c73b3530716f?auto=format&fit=crop&w=600&h=400", "Cereal", 4.80m, 4.0999999999999996, 110, 250 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 40,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Half-gallon of orange juice.", "Orange Juice" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 41,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Official size basketball.", "https://images.unsplash.com/photo-1546519638-68e109498ffc?auto=format&fit=crop&w=600&h=400", "Basketball", 24.99m, 4.0, 55, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 42,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Size 5 soccer ball.", "https://images.unsplash.com/photo-1552667466-07770ae110d0?auto=format&fit=crop&w=600&h=400", "Soccer Ball", 22.00m, 4.0999999999999996, 40, 120 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 43,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A non-slip yoga mat.", "https://images.unsplash.com/photo-1592432678016-e910b452f9a2?auto=format&fit=crop&w=600&h=400", "Yoga Mat", 18.00m, 4.2000000000000002, 70, 200 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 44,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Set of 5lb dumbbells.", "https://images.unsplash.com/photo-1583454110551-21f2fa2afe61?auto=format&fit=crop&w=600&h=400", "Dumbbells", 15.00m, 3.8999999999999999, 12, 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 45,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A lightweight tennis racket.", "https://images.unsplash.com/photo-1595435934249-5df7ed86e1c0?auto=format&fit=crop&w=600&h=400", "Tennis Racket", 55.00m, 4.2999999999999998, 88, 60 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 46,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A 32oz insulated water bottle.", "https://images.unsplash.com/photo-1523362628745-0c100150b504?auto=format&fit=crop&w=600&h=400", "Water Bottle", 20.00m, 4.0, 25, 300 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 47,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "Men's running shoes, size 10.", "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=600&h=400", "Running Shoes", 85.00m, 4.2000000000000002, 130, 70 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 48,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "Rating", "ReviewCount", "StockQuantity" },
                values: new object[] { "A CPSC-certified bike helmet.", "https://images.unsplash.com/photo-1557803175-2d5c1dca7c63?auto=format&fit=crop&w=600&h=400", "Bicycle Helmet", 45.00m, 4.0999999999999996, 19, 90 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 49,
                columns: new[] { "Description", "Name" },
                values: new object[] { "A speed jump rope.", "Jump Rope" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 50,
                columns: new[] { "Description", "ImageUrl", "Name", "Price", "ReviewCount", "StockQuantity" },
                values: new object[] { "A dozen golf balls.", "https://images.unsplash.com/photo-1535131749006-b7f58c99034b?auto=format&fit=crop&w=600&h=400", "Golf Balls", 30.00m, 22, 100 });
        }
    }
}
