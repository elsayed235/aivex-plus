namespace AivexPlus.Web.Data;

public enum Kind { Text, Email, Phone, Url, Number, Color, Image, Switch, Choice, Secret }

public record TextDef(string Key, string Section, string LabelEn, string LabelAr, string En, string Ar, bool Long = false);

/// <param name="Css">For colours: the CSS variable this setting drives.</param>
/// <param name="Mode">For colours: "light" or "dark".</param>
public record SettingDef(string Key, string Section, string LabelEn, string LabelAr, Kind Kind, string Default,
    string[]? Options = null, string? Css = null, string? Mode = null, string HintEn = "", string HintAr = "");

/// <summary>Which fields the entries of a list have. A null label means the field is not used.</summary>
public record CollectionDef(string Key, string Section, string NameEn, string NameAr, string OneEn, string OneAr,
    string TitleEn = "Title", string TitleAr = "العنوان", string? TextEn = null, string? TextAr = null,
    bool Bullets = false, bool Image = false, bool Color = false, bool Coordinates = false, string? Parent = null);

/// <param name="Anchor">Id of the section on the public page, used by the live preview. Null hides the preview.</param>
public record SectionDef(string Key, string Group, string NameEn, string NameAr, string DescEn, string DescAr, string? Anchor, bool CanHide = false);

/// <summary>
/// The single list of everything that can be edited. The dashboard builds its forms from it and the site reads
/// its defaults from it, so a new text or image only needs one line here and its use in the view.
/// </summary>
public static class Catalog
{
    public static readonly SectionDef[] Sections =
    [
        new("header", "site", "Header and logo", "الهيدر واللوجو", "Logo, company name and menu labels.", "اللوجو واسم الشركة وكلمات القائمة.", "top"),
        new("hero", "site", "Hero", "الواجهة", "The first thing visitors see, with a photo for each theme.", "أول ما يراه الزائر، وصورة لكل وضع.", "top"),
        new("services", "site", "Services", "الخدمات", "Service cards and the details each one opens.", "كروت الخدمات والتفاصيل التي تفتحها.", "services", true),
        new("goods", "site", "Goods", "البضائع", "Product groups on the moving train.", "فئات البضائع على القطار المتحرك.", "goods", true),
        new("reach", "site", "Trade routes", "خطوط التجارة", "The globe, its regions and their ports.", "الكرة الأرضية ومناطقها وموانئها.", "reach", true),
        new("steps", "site", "How it works", "خطوات العمل", "The steps of an order.", "خطوات الطلبية.", "steps", true),
        new("about", "site", "Company", "عن الشركة", "Company story, vision and registration details.", "قصة الشركة ورؤيتها وبيانات التسجيل.", "about", true),
        new("quote", "site", "Quote form", "فورم عرض السعر", "Form labels, messages and the shipping label.", "خانات الفورم والرسائل وبطاقة الشحن.", "quote", true),
        new("footer", "site", "Footer and contact", "الفوتر والتواصل", "Phone, email, address and social links.", "التليفون والإيميل والعنوان وروابط السوشيال.", "foot"),
        new("colors", "settings", "Colours", "الألوان", "Separate palettes for light and dark mode.", "بالتة لكل من اللايت والدارك.", "top"),
        new("general", "settings", "Search and defaults", "محركات البحث والإعدادات", "Google title and description, default language and theme.", "عنوان ووصف جوجل، واللغة والوضع الافتراضي.", null),
        new("mail", "settings", "Email alerts", "تنبيهات الإيميل", "Get an email for every new quote request.", "استقبل إيميل مع كل طلب عرض سعر.", null),
    ];

    public static readonly CollectionDef[] Collections =
    [
        new("services", "services", "Services", "الخدمات", "service", "خدمة", "Name", "الاسم", "Short description", "وصف قصير", Bullets: true, Image: true),
        new("goods", "goods", "Product groups", "فئات البضائع", "product group", "فئة", "Name", "الاسم", "Examples", "أمثلة", Color: true),
        new("regions", "reach", "Regions", "المناطق", "region", "منطقة", "Name", "الاسم", Coordinates: true),
        new("ports", "reach", "Ports", "الموانئ", "port", "ميناء", "Name", "الاسم", Coordinates: true, Parent: "regions"),
        new("steps", "steps", "Steps", "الخطوات", "step", "خطوة", "Title", "العنوان", "Description", "الوصف"),
        new("values", "about", "Vision and commitments", "الرؤية والالتزامات", "block", "فقرة", "Title", "العنوان", "Text", "النص"),
        new("facts", "about", "Company details", "بيانات الشركة", "detail", "بيان", "Label", "البيان", "Value", "القيمة"),
    ];

    public static readonly TextDef[] Texts =
    [
        // header
        new("nav.services", "header", "Menu: services", "القائمة: الخدمات", "Services", "الخدمات"),
        new("nav.goods", "header", "Menu: goods", "القائمة: البضائع", "Goods", "البضائع"),
        new("nav.reach", "header", "Menu: trade routes", "القائمة: خطوط التجارة", "Trade routes", "خطوط التجارة"),
        new("nav.steps", "header", "Menu: how it works", "القائمة: خطوات العمل", "How it works", "خطوات العمل"),
        new("nav.about", "header", "Menu: company", "القائمة: عن الشركة", "Company", "عن الشركة"),
        // hero
        new("hero.title", "hero", "Headline", "العنوان الرئيسي", "Import and export, run from Dubai", "استيراد وتصدير، من دبي إلى العالم"),
        new("hero.text", "hero", "Introduction", "المقدمة",
            "AIVEX PLUS TRADING LLC is one of the most modern, integrated trading companies in the UAE. We marked our presence in the market as general traders in 2014.",
            "ايفيكس بلس للتجارة ذ.م.م من أحدث شركات التجارة المتكاملة في الإمارات. بدأنا حضورنا في السوق كتجّار عامّين عام 2014.", true),
        new("hero.primary", "hero", "Main button", "الزر الأساسي", "Request a quote", "اطلب عرض سعر"),
        new("hero.secondary", "hero", "Second button", "الزر الثاني", "See our services", "شاهد خدماتنا"),
        // services
        new("services.title", "services", "Section title", "عنوان القسم", "What we do", "خدماتنا"),
        new("services.lead", "services", "Section introduction", "مقدمة القسم", "Six services that cover the trade from supplier to buyer. Pick one to see what it includes.", "ست خدمات تغطي التجارة من المورّد إلى المشتري. اختر خدمة لتعرف ما تشمله.", true),
        new("services.request", "services", "Button in the details window", "زر نافذة التفاصيل", "Request this service", "اطلب هذه الخدمة"),
        new("services.close", "services", "Close button", "زر الإغلاق", "Close", "إغلاق"),
        // goods
        new("goods.title", "goods", "Section title", "عنوان القسم", "Goods we trade", "بضائع نتاجر بها"),
        new("goods.lead", "goods", "Section introduction", "مقدمة القسم", "General trading covers many product groups at once. Some goods, such as medicines, need extra approvals first.", "التجارة العامة تجمع فئات كثيرة من المنتجات. وبعض البضائع، مثل الأدوية، تحتاج إلى موافقات إضافية أولًا.", true),
        // reach
        new("reach.title", "reach", "Section title", "عنوان القسم", "Dubai sits between the markets", "دبي في منتصف الطريق بين الأسواق"),
        new("reach.lead", "reach", "Section introduction", "مقدمة القسم", "Choose a region to see its main ports and how far they are from Dubai. Drag the globe to look around.", "اختر منطقة لترى أهم موانئها وبُعدها عن دبي. ويمكنك تحريك الكرة بيدك.", true),
        new("reach.note", "reach", "Note under the ports", "ملاحظة أسفل الموانئ", "Straight-line distances, approximate. The ports are world trade hubs, not company branches.", "المسافات تقريبية بخط مستقيم. والموانئ مراكز تجارة عالمية وليست فروعًا للشركة.", true),
        new("reach.home", "reach", "Name of the starting point", "اسم نقطة البداية", "Dubai", "دبي"),
        // steps
        new("steps.title", "steps", "Section title", "عنوان القسم", "How an order moves", "كيف تتحرك طلبيتك"),
        new("steps.lead", "steps", "Section introduction", "مقدمة القسم", "Five steps, from your first message to goods at your door.", "خمس خطوات من أول رسالة حتى وصول البضاعة إلى بابك.", true),
        new("steps.alt", "steps", "Photo description, for screen readers", "وصف الصورة لقارئ الشاشة", "Container yard seen from above", "ساحة حاويات من الأعلى"),
        // about
        new("about.title", "about", "Section title", "عنوان القسم", "About AIVEX PLUS TRADING LLC", "عن ايفيكس بلس للتجارة ذ.م.م"),
        new("about.lead", "about", "Main paragraph", "الفقرة الرئيسية",
            "At AIVEX PLUS TRADING LLC, we are committed to delivering high-quality products and reliable trading solutions to customers across the United Arab Emirates and international markets. Through our customer-focused approach, professional management, and strong supplier network, we strive to meet the diverse needs of businesses and consumers across multiple industries.",
            "في ايفيكس بلس للتجارة ذ.م.م، نلتزم بتقديم منتجات عالية الجودة وحلول تجارية موثوقة لعملائنا في الإمارات العربية المتحدة والأسواق الدولية. وبتركيزنا على العميل وإدارتنا المهنية وشبكة مورّدينا القوية، نسعى إلى تلبية الاحتياجات المتنوعة للشركات والمستهلكين في قطاعات متعددة.", true),
        new("about.since", "about", "Line above the year", "السطر فوق السنة", "General traders since", "في التجارة العامة منذ"),
        new("about.year", "about", "Year", "السنة", "2014", "2014"),
        new("about.facts", "about", "Title of the details card", "عنوان بطاقة البيانات", "Company details", "بيانات الشركة"),
        new("about.alt", "about", "Photo description, for screen readers", "وصف الصورة لقارئ الشاشة", "Stacked shipping containers", "حاويات شحن مرصوصة"),
        // quote
        new("quote.title", "quote", "Section title", "عنوان القسم", "Request a quote", "اطلب عرض سعر"),
        new("quote.lead", "quote", "Section introduction", "مقدمة القسم", "Tell us what you want moved. The shipping label fills in as you type.", "أخبرنا بما تريد نقله. وستمتلئ بطاقة الشحن وأنت تكتب.", true),
        new("quote.service", "quote", "Field: service", "خانة: الخدمة", "Service", "الخدمة"),
        new("quote.goods", "quote", "Field: goods", "خانة: البضاعة", "Goods", "البضاعة"),
        new("quote.from", "quote", "Field: from", "خانة: من", "From", "من"),
        new("quote.to", "quote", "Field: to", "خانة: إلى", "To", "إلى"),
        new("quote.name", "quote", "Field: name", "خانة: الاسم", "Your name", "اسمك"),
        new("quote.email", "quote", "Field: email", "خانة: البريد", "Email", "البريد الإلكتروني"),
        new("quote.details", "quote", "Field: details", "خانة: التفاصيل", "Quantity and details", "الكمية والتفاصيل"),
        new("quote.send", "quote", "Send button", "زر الإرسال", "Send request", "أرسل الطلب"),
        new("quote.sending", "quote", "Button while sending", "الزر أثناء الإرسال", "Sending…", "جارٍ الإرسال…"),
        new("quote.doneTitle", "quote", "Success: title", "رسالة النجاح: العنوان", "Your request arrived", "وصلنا طلبك"),
        new("quote.doneText", "quote", "Success: text", "رسالة النجاح: النص", "Thank you. We will review it and reply to your email.", "شكرًا لك. سنراجع الطلب ونرد على بريدك الإلكتروني.", true),
        new("quote.again", "quote", "New request button", "زر طلب جديد", "New request", "طلب جديد"),
        new("quote.errGoods", "quote", "Error: no goods", "خطأ: البضاعة ناقصة", "Enter the goods first.", "اكتب نوع البضاعة أولًا."),
        new("quote.errName", "quote", "Error: no name", "خطأ: الاسم ناقص", "Enter your name.", "اكتب اسمك."),
        new("quote.errEmail", "quote", "Error: wrong email", "خطأ: البريد غير صحيح", "Enter a valid email, such as name@company.com", "اكتب بريدًا إلكترونيًا صحيحًا، مثل name@company.com"),
        new("quote.errSend", "quote", "Error: sending failed", "خطأ: فشل الإرسال", "Your request was not sent. Check your connection and try again.", "لم يُرسل طلبك. تأكد من الاتصال وحاول مرة أخرى."),
        new("quote.errLimit", "quote", "Error: too many requests", "خطأ: طلبات كثيرة", "Too many requests in a short time. Try again in a few minutes.", "طلبات كثيرة في وقت قصير. حاول بعد بضع دقائق."),
        new("tag.by", "quote", "Shipping label: requested by", "بطاقة الشحن: مقدّم الطلب", "Requested by", "مقدّم الطلب"),
        new("tag.from", "quote", "Shipping label: empty origin", "بطاقة الشحن: بلد الشحن", "Origin", "بلد الشحن"),
        new("tag.to", "quote", "Shipping label: empty destination", "بطاقة الشحن: الوجهة", "Dubai", "دبي"),
        new("tag.goods", "quote", "Shipping label: empty goods", "بطاقة الشحن: البضاعة", "Your goods", "نوع البضاعة"),
        new("tag.name", "quote", "Shipping label: empty name", "بطاقة الشحن: الاسم", "Your name", "اسمك"),
        // footer
        new("footer.text", "footer", "Text under the logo", "النص أسفل اللوجو", "Aivex Plus Trading L.L.C, general trading, Dubai, United Arab Emirates.", "ايفيكس بلس للتجارة ذ.م.م، تجارة عامة، دبي، الإمارات العربية المتحدة.", true),
        new("footer.pages", "footer", "Links title", "عنوان الروابط", "Pages", "الصفحات"),
        new("footer.contact", "footer", "Contact title", "عنوان التواصل", "Contact", "التواصل"),
        new("footer.phone", "footer", "Label: phone", "كلمة: الهاتف", "Phone", "الهاتف"),
        new("footer.whatsapp", "footer", "Label: WhatsApp", "كلمة: واتساب", "WhatsApp", "واتساب"),
        new("footer.email", "footer", "Label: email", "كلمة: البريد", "Email", "البريد الإلكتروني"),
        new("footer.address", "footer", "Label: address", "كلمة: العنوان", "Office address", "عنوان المكتب"),
        new("footer.addressValue", "footer", "Office address", "عنوان المكتب بالتفصيل", "", "", true),
        new("footer.end", "footer", "Last line ({year} becomes the current year)", "آخر سطر ({year} تتحول للسنة الحالية)", "© {year} Aivex Plus Trading L.L.C. All rights reserved.", "© {year} ايفيكس بلس للتجارة ذ.م.م. جميع الحقوق محفوظة."),
        // general
        new("seo.title", "general", "Browser and Google title", "عنوان المتصفح وجوجل", "Aivex Plus Trading L.L.C | General trading in Dubai", "ايفيكس بلس للتجارة ذ.م.م | تجارة عامة في دبي"),
        new("seo.description", "general", "Google description", "وصف جوجل", "Aivex Plus Trading is a Dubai general trading company for import, export, wholesale and distribution across the UAE and the GCC.", "ايفيكس بلس للتجارة شركة تجارة عامة في دبي للاستيراد والتصدير والجملة والتوزيع في الإمارات والخليج.", true),
    ];

    public static readonly SettingDef[] Settings =
    [
        new("brand.name", "header", "Company name in the logo", "اسم الشركة في اللوجو", Kind.Text, "AIVEX PLUS", HintEn: "Also on the ship, the shipping label and the big name in the footer.", HintAr: "يظهر أيضًا على السفينة وبطاقة الشحن والاسم الكبير في الفوتر."),
        new("brand.short", "header", "Short name on the crane container", "الاسم المختصر على حاوية الونش", Kind.Text, "AIVEX"),
        new("brand.logo", "header", "Logo", "اللوجو", Kind.Image, "", HintEn: "Leave empty for the current A+ mark.", HintAr: "اتركه فارغًا لاستخدام علامة ‎A+‎ الحالية."),
        new("brand.logoOnly", "header", "The logo already contains the company name", "اللوجو فيه اسم الشركة بالفعل", Kind.Switch, "0", HintEn: "Hides the name written beside the logo.", HintAr: "يخفي الاسم المكتوب بجانب اللوجو."),
        new("brand.icon", "header", "Browser tab icon", "أيقونة المتصفح", Kind.Image, ""),

        new("hero.day", "hero", "Photo in light mode", "صورة اللايت مود", Kind.Image, "/img/hero-day.webp"),
        new("hero.dusk", "hero", "Photo in dark mode", "صورة الدارك مود", Kind.Image, "/img/hero-dusk.webp"),
        new("steps.photo", "steps", "Photo", "الصورة", Kind.Image, "/img/yard.webp"),
        new("about.photo", "about", "Photo", "الصورة", Kind.Image, "/img/containers.webp"),
        new("reach.lat", "reach", "Starting point latitude", "خط عرض نقطة البداية", Kind.Number, "25.2"),
        new("reach.lon", "reach", "Starting point longitude", "خط طول نقطة البداية", Kind.Number, "55.3"),

        new("show.services", "services", "Show this section", "إظهار القسم", Kind.Switch, "1"),
        new("show.goods", "goods", "Show this section", "إظهار القسم", Kind.Switch, "1"),
        new("show.reach", "reach", "Show this section", "إظهار القسم", Kind.Switch, "1"),
        new("show.steps", "steps", "Show this section", "إظهار القسم", Kind.Switch, "1"),
        new("show.about", "about", "Show this section", "إظهار القسم", Kind.Switch, "1"),
        new("show.quote", "quote", "Show this section", "إظهار القسم", Kind.Switch, "1"),
        new("show.port", "footer", "Show the ship drawing above the footer", "إظهار رسمة السفينة فوق الفوتر", Kind.Switch, "1"),
        new("show.word", "footer", "Show the big company name at the end", "إظهار اسم الشركة الكبير في آخر الصفحة", Kind.Switch, "1"),

        new("contact.phone", "footer", "Phone", "الهاتف", Kind.Phone, "", HintEn: "Empty contact details are hidden on the site.", HintAr: "أي خانة فارغة لا تظهر في الموقع."),
        new("contact.whatsapp", "footer", "WhatsApp", "واتساب", Kind.Phone, "", HintEn: "With the country code, such as +971 50 000 0000", HintAr: "مع كود الدولة، مثل ‎+971 50 000 0000"),
        new("contact.email", "footer", "Email", "البريد الإلكتروني", Kind.Email, ""),
        new("contact.map", "footer", "Google Maps link", "رابط خرائط جوجل", Kind.Url, ""),
        new("social.linkedin", "footer", "LinkedIn", "LinkedIn", Kind.Url, ""),
        new("social.instagram", "footer", "Instagram", "Instagram", Kind.Url, ""),
        new("social.facebook", "footer", "Facebook", "Facebook", Kind.Url, ""),
        new("social.x", "footer", "X", "X", Kind.Url, ""),

        new("color.light.accent", "colors", "Buttons and highlights", "الأزرار والتمييز", Kind.Color, "#d2341d", Css: "--c7", Mode: "light"),
        new("color.light.brand", "colors", "Selected items", "العناصر المختارة", Kind.Color, "#0f4a58", Css: "--c6", Mode: "light"),
        new("color.light.bg", "colors", "Background", "الخلفية", Kind.Color, "#ffffff", Css: "--c0", Mode: "light"),
        new("color.light.band", "colors", "Alternate section background", "خلفية الأقسام بالتبادل", Kind.Color, "#f0f5f6", Css: "--c4", Mode: "light"),
        new("color.light.ink", "colors", "Text", "النصوص", Kind.Color, "#0b2229", Css: "--c1", Mode: "light"),
        new("color.light.footer", "colors", "Footer", "الفوتر", Kind.Color, "#0d3d49", Css: "--c14", Mode: "light"),
        new("color.dark.accent", "colors", "Buttons and highlights", "الأزرار والتمييز", Kind.Color, "#ff7259", Css: "--c7", Mode: "dark"),
        new("color.dark.brand", "colors", "Selected items", "العناصر المختارة", Kind.Color, "#1f6978", Css: "--c6", Mode: "dark"),
        new("color.dark.bg", "colors", "Background", "الخلفية", Kind.Color, "#0b1519", Css: "--c0", Mode: "dark"),
        new("color.dark.band", "colors", "Alternate section background", "خلفية الأقسام بالتبادل", Kind.Color, "#111e23", Css: "--c4", Mode: "dark"),
        new("color.dark.ink", "colors", "Text", "النصوص", Kind.Color, "#eef4f5", Css: "--c1", Mode: "dark"),
        new("color.dark.footer", "colors", "Footer", "الفوتر", Kind.Color, "#081a20", Css: "--c14", Mode: "dark"),

        new("site.lang", "general", "Default language", "اللغة الافتراضية", Kind.Choice, "en", ["en|English|الإنجليزية", "ar|Arabic|العربية"]),
        new("site.theme", "general", "Default theme", "الوضع الافتراضي", Kind.Choice, "auto", ["auto|Same as the visitor's device|حسب جهاز الزائر", "light|Light|لايت", "dark|Dark|دارك"]),
        new("seo.image", "general", "Image shown when the link is shared", "الصورة التي تظهر عند مشاركة الرابط", Kind.Image, "/img/hero-day.webp"),
        new("seo.index", "general", "Allow Google to list the site", "السماح لجوجل بإظهار الموقع", Kind.Switch, "1"),

        new("mail.on", "mail", "Send an email for each new request", "إرسال إيميل مع كل طلب جديد", Kind.Switch, "0"),
        new("mail.to", "mail", "Send to", "يُرسل إلى", Kind.Email, ""),
        new("mail.from", "mail", "Sender address", "عنوان المُرسل", Kind.Email, ""),
        new("mail.host", "mail", "SMTP server", "سيرفر SMTP", Kind.Text, "", HintEn: "Your email provider gives you these details.", HintAr: "هذه البيانات من مزوّد البريد الإلكتروني."),
        new("mail.port", "mail", "Port", "المنفذ", Kind.Number, "587"),
        new("mail.user", "mail", "User name", "اسم المستخدم", Kind.Text, ""),
        new("mail.password", "mail", "Password", "كلمة المرور", Kind.Secret, "", HintEn: "Stored encrypted. Leave empty to keep the current one.", HintAr: "تُحفظ مشفّرة. اتركها فارغة للإبقاء على الحالية."),
    ];

    public static readonly Dictionary<string, TextDef> TextByKey = Texts.ToDictionary(t => t.Key);
    public static readonly Dictionary<string, SettingDef> SettingByKey = Settings.ToDictionary(s => s.Key);
    public static CollectionDef? Collection(string key) => Array.Find(Collections, c => c.Key == key);
    public static SectionDef? Section(string key) => Array.Find(Sections, s => s.Key == key);
}
