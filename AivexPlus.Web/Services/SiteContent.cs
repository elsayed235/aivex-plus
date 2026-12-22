using System.Globalization;
using System.Text;
using AivexPlus.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace AivexPlus.Web.Services;

/// <summary>Read-only snapshot of everything the public page shows.</summary>
public sealed class SiteContent(Dictionary<string, ContentText> texts, Dictionary<string, string> settings, List<ContentItem> items)
{
    readonly ILookup<string, ContentItem> _items = items.ToLookup(i => i.Collection);

    public Loc T(string key) => texts.TryGetValue(key, out var t) ? new(t.En, t.Ar)
        : Catalog.TextByKey.TryGetValue(key, out var d) ? new(d.En, d.Ar)
        : throw new KeyNotFoundException($"Unknown text '{key}'");

    public string S(string key) => settings.TryGetValue(key, out var v) ? v
        : Catalog.SettingByKey.TryGetValue(key, out var d) ? d.Default
        : throw new KeyNotFoundException($"Unknown setting '{key}'");

    public bool On(string key) => S(key) == "1";
    public double Num(string key) => double.TryParse(S(key), CultureInfo.InvariantCulture, out var n) ? n : 0;

    public IEnumerable<ContentItem> All(string collection) => _items[collection];
    public List<ContentItem> List(string collection, int? parent = null) =>
        _items[collection].Where(i => i.Visible && (parent is null || i.ParentId == parent)).ToList();

    /// <summary>A section shows when it is switched on and, if it is built from a list, the list has entries.</summary>
    public bool Shows(string section) => On("show." + section) && section switch
    {
        "services" or "goods" or "steps" => List(section).Count > 0,
        "reach" => List("regions").Any(r => List("ports", r.Id).Count > 0),
        _ => true,
    };

    /// <summary>CSS for colours that differ from the design, plus readable text on the accent colour.</summary>
    public string BrandCss()
    {
        var css = new StringBuilder();
        foreach (var mode in new[] { "light", "dark" })
        {
            css.Append(mode == "light" ? ":root{" : ":root[data-mode=dark]{");
            foreach (var c in Catalog.Settings.Where(s => s.Mode == mode && S(s.Key) != s.Default))
            {
                css.Append(c.Css).Append(':').Append(S(c.Key)).Append(';');
                if (c.Css == "--c7") css.Append("--c8:").Append(TextOn(S(c.Key))).Append(';');
            }
            css.Append('}');
        }
        if (S("color.dark.accent") != Catalog.SettingByKey["color.dark.accent"].Default)
            css.Append(":root{--glow:").Append(S("color.dark.accent")).Append('}');
        return css.ToString();
    }

    static string TextOn(string hex)
    {
        double Channel(int i)
        {
            var v = Convert.ToInt32(hex.Substring(i, 2), 16) / 255.0;
            return v <= .03928 ? v / 12.92 : Math.Pow((v + .055) / 1.055, 2.4);
        }
        var l = .2126 * Channel(1) + .7152 * Channel(3) + .0722 * Channel(5);
        return 1.05 / (l + .05) >= (l + .05) / .055 ? "#ffffff" : "#0b1519";
    }
}

/// <summary>Keeps the snapshot in memory; the dashboard calls <see cref="Clear"/> after each change.</summary>
public sealed class SiteContentStore(IServiceScopeFactory scopes)
{
    volatile SiteContent? _current;
    int _version;

    public async Task<SiteContent> GetAsync()
    {
        if (_current is { } hit) return hit;
        var version = Volatile.Read(ref _version);
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var made = new SiteContent(
            await db.Texts.AsNoTracking().ToDictionaryAsync(t => t.Key),
            await db.Settings.AsNoTracking().ToDictionaryAsync(s => s.Key, s => s.Value),
            await db.Items.AsNoTracking().OrderBy(i => i.SortOrder).ThenBy(i => i.Id).ToListAsync());
        // A save that landed while we were reading makes this snapshot stale: use it once, do not keep it.
        if (version == Volatile.Read(ref _version)) _current = made;
        return made;
    }

    public void Clear() { Interlocked.Increment(ref _version); _current = null; }
}
