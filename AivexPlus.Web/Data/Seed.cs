using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AivexPlus.Web.Data;

/// <summary>Creates the database, the starting lists and the first admin. Safe to run on every start.</summary>
public static class Seed
{
    const string SeededKey = "system.seeded";

    public static async Task RunAsync(IServiceProvider root)
    {
        using var scope = root.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        if (!await db.Settings.AnyAsync(s => s.Key == SeededKey))
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            await AddListsAsync(db);
            db.Settings.Add(new() { Key = SeededKey, Value = "1" });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }

        var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        if (await users.Users.AnyAsync()) return;
        var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Seed");
        var cfg = sp.GetRequiredService<IConfiguration>();
        var (email, password) = (cfg["Admin:Email"], cfg["Admin:Password"]);
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            log.LogWarning("No admin account exists. Set Admin__Email and Admin__Password and restart to create one.");
            return;
        }
        var made = await users.CreateAsync(new IdentityUser { UserName = email, Email = email, EmailConfirmed = true, LockoutEnabled = true }, password);
        if (made.Succeeded) log.LogInformation("Created the first admin account.");
        else log.LogError("Could not create the first admin: {Errors}", string.Join(" ", made.Errors.Select(e => e.Description)));
    }

    static async Task AddListsAsync(AppDbContext db)
    {
        var order = 0;
        ContentItem Add(string collection, string en, string ar, string textEn = "", string textAr = "")
        {
            var item = new ContentItem { Collection = collection, SortOrder = order++, TitleEn = en, TitleAr = ar, TextEn = textEn, TextAr = textAr };
            db.Items.Add(item);
            return item;
        }

        void Service(string img, string en, string ar, string textEn, string textAr, string[] bulletsEn, string[] bulletsAr)
        {
            var s = Add("services", en, ar, textEn, textAr);
            (s.Image, s.BulletsEn, s.BulletsAr) = ($"/img/{img}.webp", string.Join('\n', bulletsEn), string.Join('\n', bulletsAr));
        }
        Service("import", "Import", "الاستيراد", "We buy goods from suppliers abroad and bring them into the UAE market.", "نشتري البضاعة من مورّديها في الخارج وندخلها إلى سوق الإمارات.",
            ["Finding suppliers and comparing offers", "Following the shipment by sea, air or road", "Preparing customs clearance documents"],
            ["البحث عن المورّد ومقارنة العروض", "متابعة الشحن البحري أو الجوي أو البري", "تجهيز مستندات التخليص الجمركي"]);
        Service("export", "Export", "التصدير", "We prepare goods and ship them to the buyer’s country.", "نجهّز البضاعة ونشحنها إلى المشتري في بلده.",
            ["Collecting goods and packing them for shipping", "Export invoices and certificates of origin", "Booking freight to the arrival port"],
            ["تجميع البضاعة وتغليفها للشحن", "فواتير التصدير وشهادات المنشأ", "حجز الشحن حتى ميناء الوصول"]);
        Service("reexport", "Re-export", "إعادة التصدير", "Goods land in Dubai, then leave for a third market.", "تصل البضاعة إلى دبي ثم تخرج منها إلى سوق ثالث.",
            ["Receiving the shipment in Dubai", "Splitting it to suit each market", "Exit documents for the next destination"],
            ["استلام الشحنة في دبي", "إعادة تقسيمها حسب طلب كل سوق", "مستندات الخروج إلى الوجهة التالية"]);
        Service("wholesale", "Wholesale", "تجارة الجملة", "Volume sales to companies, distributors and shops.", "بيع بالكميات للشركات والموزّعين والمتاجر.",
            ["Supplying quantities to order", "Many product groups from one supplier", "A quote for each order"],
            ["توريد كميات بحسب الطلب", "فئات متعددة من مورّد واحد", "عرض سعر لكل طلبية"]);
        Service("storage", "Storage", "التخزين", "We hold goods between arrival and delivery.", "نحفظ البضاعة بين وصولها وموعد تسليمها.",
            ["Receiving and counting goods", "Sorting by product and order", "Getting them ready to leave"],
            ["استلام البضاعة وعدّها", "ترتيبها حسب الصنف والطلبية", "تجهيزها للخروج"]);
        Service("distribution", "Distribution", "التوزيع", "We move orders from the store to customers across the UAE.", "ننقل الطلبات من المخزن إلى العملاء داخل الإمارات.",
            ["Splitting shipments across delivery points", "Agreeing delivery times", "Confirming delivery"],
            ["تقسيم الشحنة على نقاط التسليم", "تنسيق مواعيد الاستلام", "تأكيد التسليم"]);

        foreach (var (en, ar, textEn, textAr, color) in new[]
        {
            ("Food and beverages", "مواد غذائية ومشروبات", "Rice, oils, canned food", "أرز، زيوت، معلبات", "#b93620"),
            ("Electronics and appliances", "إلكترونيات وأجهزة", "Phones, screens, home appliances", "هواتف، شاشات، أجهزة منزلية", "#0f5c69"),
            ("Textiles and garments", "أقمشة وملابس", "Fabrics, ready-made clothing", "أقمشة، ملابس جاهزة", "#2c5f9e"),
            ("Building materials", "مواد بناء", "Tiles, steel, paints", "سيراميك، حديد، دهانات", "#8a4a16"),
            ("Furniture and homeware", "أثاث ومستلزمات منزلية", "Furniture, kitchenware", "أثاث، أدوات مطبخ", "#7f3b2c"),
            ("Machinery and equipment", "معدات وآلات", "Pumps, generators, tools", "مضخات، مولدات، عِدد", "#0d3d49"),
            ("Toys and gifts", "ألعاب وهدايا", "Children’s toys, gifts", "ألعاب أطفال، هدايا", "#a02a50"),
            ("Auto parts", "قطع غيار سيارات", "Tyres, batteries, filters", "إطارات، بطاريات، فلاتر", "#41535a"),
        }) Add("goods", en, ar, textEn, textAr).Color = color;

        Add("steps", "Request", "الطلب", "You tell us the goods, quantity and destination.", "تخبرنا بالبضاعة والكمية وبلد الوصول.");
        Add("steps", "Sourcing and quote", "البحث وعرض السعر", "We look for suppliers and send you the price and delivery terms.", "نبحث عن المورّدين ونرسل لك السعر وشروط التسليم.");
        Add("steps", "Agreement", "الاتفاق", "We put the specification, price and dates in writing.", "نثبّت المواصفات والسعر والمواعيد كتابةً.");
        Add("steps", "Shipping and customs", "الشحن والجمارك", "The goods move with their shipping and clearance papers.", "تتحرك البضاعة ومعها مستندات الشحن والتخليص.");
        Add("steps", "Delivery", "التسليم", "You receive the goods and check them against the order.", "تستلم البضاعة وتطابقها مع الطلب.");

        Add("facts", "Trade name", "الاسم التجاري", "AIVEX PLUS TRADING L.L.C", "ايفيكس بلس للتجارة ذ.م.م");
        Add("facts", "Legal form", "الشكل القانوني", "LLC, single owner", "ذات مسؤولية محدودة، الشخص الواحد");
        Add("facts", "Activity", "النشاط", "General trading", "تجارة عامة");
        Add("facts", "Licence number", "رقم الرخصة", "719909", "719909");
        Add("facts", "Dubai Chambers membership", "رقم عضوية غرف دبي", "242308", "242308");

        // Client copy, word for word; the short headings are ours.
        Add("values", "Our vision", "رؤيتنا",
            "Our vision is to establish AIVEX PLUS TRADING LLC as a trusted and leading general trading, wholesale, and distribution company in the UAE and the wider GCC region. We aim to build a strong presence in the regional market through the import, export, wholesale, and distribution of a diverse range of business and consumer products, sourced from reputable manufacturers and suppliers worldwide.",
            "رؤيتنا أن نرسّخ مكانة ايفيكس بلس للتجارة ذ.م.م كشركة رائدة وموثوقة في التجارة العامة والجملة والتوزيع في الإمارات ومنطقة الخليج. ونهدف إلى بناء حضور قوي في السوق الإقليمي عبر استيراد وتصدير وبيع وتوزيع تشكيلة متنوعة من المنتجات للشركات والمستهلكين، من مصنّعين ومورّدين معروفين حول العالم.");
        Add("values", "Our objective", "هدفنا",
            "Our primary objective is to develop long-term business relationships built on trust, transparency, product quality, and competitive pricing. By combining our market knowledge, commercial expertise, and efficient supply chain capabilities, we aim to provide our customers with comprehensive trading solutions that deliver genuine value.",
            "هدفنا الأساسي بناء علاقات عمل طويلة الأمد تقوم على الثقة والشفافية وجودة المنتج والأسعار التنافسية. وبالجمع بين معرفتنا بالسوق وخبرتنا التجارية وكفاءة سلسلة التوريد لدينا، نقدّم لعملائنا حلولًا تجارية شاملة ذات قيمة حقيقية.");
        Add("values", "Who we serve", "من نخدم",
            "As a UAE-based general trading company, AIVEX PLUS TRADING LLC is equipped to serve businesses of different sizes, from individual requirements to large-scale corporate and wholesale orders. We continuously seek opportunities to expand our product portfolio, strengthen our international sourcing network, and improve our distribution capabilities.",
            "بصفتنا شركة تجارة عامة مقرّها الإمارات، نخدم الشركات بمختلف أحجامها، من الاحتياجات الفردية إلى طلبيات الشركات والجملة الكبيرة. ونسعى باستمرار إلى توسيع تشكيلة منتجاتنا وتقوية شبكة التوريد الدولية وتطوير قدراتنا في التوزيع.");
        Add("values", "Our commitment", "التزامنا",
            "We believe that our success is driven by customer satisfaction, dependable partnerships, and continuous improvement. Our commitment is to exceed expectations by providing quality products, competitive prices, and professional services, positioning AIVEX PLUS TRADING LLC as a reliable trading partner in the UAE and beyond.",
            "نؤمن أن نجاحنا يقوم على رضا العملاء والشراكات الموثوقة والتحسين المستمر. ونلتزم بتجاوز التوقعات عبر منتجات جيدة وأسعار تنافسية وخدمات مهنية، لتكون ايفيكس بلس للتجارة ذ.م.م شريكًا تجاريًا موثوقًا في الإمارات وخارجها.");

        var regions = new (string En, string Ar, double Lon, double Lat, (string En, string Ar, double Lat, double Lon)[] Ports)[]
        {
            ("Asia", "آسيا", 70, 22, [("Shanghai", "شنغهاي", 31.2, 121.5), ("Mumbai", "مومباي", 19, 72.8), ("Singapore", "سنغافورة", 1.3, 103.8)]),
            ("Africa", "أفريقيا", 38, 6, [("Alexandria", "الإسكندرية", 31.2, 29.9), ("Mombasa", "مومباسا", -4, 39.7), ("Durban", "ديربان", -29.9, 31)]),
            ("Europe", "أوروبا", 30, 36, [("Piraeus", "بيرايوس", 37.9, 23.6), ("Genoa", "جنوة", 44.4, 8.9), ("Rotterdam", "روتردام", 51.9, 4.5)]),
            ("Gulf and Red Sea", "الخليج والبحر الأحمر", 50, 24, [("Aqaba", "العقبة", 29.5, 35), ("Dammam", "الدمام", 26.4, 50.1), ("Jeddah", "جدة", 21.5, 39.2)]),
        };
        foreach (var r in regions)
        {
            var region = Add("regions", r.En, r.Ar);
            (region.Lat, region.Lon) = (r.Lat, r.Lon);
            await db.SaveChangesAsync(); // gives the region its id for the ports below
            foreach (var p in r.Ports)
            {
                var port = Add("ports", p.En, p.Ar);
                (port.ParentId, port.Lat, port.Lon) = (region.Id, p.Lat, p.Lon);
            }
        }
    }
}
