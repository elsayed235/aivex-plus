using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;
using AivexPlus.Web.Data;
using AivexPlus.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AivexPlus.Web.Areas.Admin.Controllers;

public record SectionForm(SectionDef Section, SiteContent Content, IFormCollection? Posted, Dictionary<string, string> Errors)
{
    public Loc Text(string key) => Posted is { } p ? new(p[$"t:{key}:en"].ToString(), p[$"t:{key}:ar"].ToString()) : Content.T(key);
    public string Setting(string key) => Posted is { } p ? p["s:" + key].LastOrDefault() ?? "" : Content.S(key);
}

/// <summary>One editor for every section. Its fields come from <see cref="Catalog"/>.</summary>
public partial class SectionsController(AppDbContext db, SiteContentStore store, Mailer mailer) : AdminController
{
    [HttpGet("/admin/content/{key}")]
    public async Task<IActionResult> Edit(string key) =>
        Catalog.Section(key) is { } s ? View(new SectionForm(s, await store.GetAsync(), null, [])) : NotFound();

    [HttpPost("/admin/content/{key}")]
    public async Task<IActionResult> Edit(string key, IFormCollection form)
    {
        if (Catalog.Section(key) is not { } section) return NotFound();
        var errors = new Dictionary<string, string>();
        var texts = await db.Texts.ToDictionaryAsync(t => t.Key);
        var settings = await db.Settings.ToDictionaryAsync(s => s.Key);

        foreach (var d in Catalog.Texts.Where(t => t.Section == key))
        {
            if (!form.ContainsKey($"t:{d.Key}:en")) continue;
            var (en, ar) = (Clean(form[$"t:{d.Key}:en"]), Clean(form[$"t:{d.Key}:ar"]));
            texts.TryGetValue(d.Key, out var row);
            if (en == d.En && ar == d.Ar) { if (row is not null) db.Texts.Remove(row); }
            else if (row is null) db.Texts.Add(new() { Key = d.Key, En = en, Ar = ar });
            else (row.En, row.Ar) = (en, ar);
        }

        foreach (var d in Catalog.Settings.Where(s => s.Section == key))
        {
            var name = "s:" + d.Key;
            if (!form.ContainsKey(name)) continue;
            var value = Clean(form[name].LastOrDefault()); // a switch posts a hidden 0 first, then 1 when on
            if (Check(d, value) is { } error) { errors[d.Key] = error; continue; }
            if (d.Kind == Kind.Secret)
            {
                if (value == "") continue;
                value = mailer.Protect(value);
            }
            settings.TryGetValue(d.Key, out var row);
            if (value == d.Default) { if (row is not null) db.Settings.Remove(row); }
            else if (row is null) db.Settings.Add(new() { Key = d.Key, Value = value });
            else row.Value = value;
        }

        if (key == "mail" && form["s:mail.on"].LastOrDefault() == "1")
            foreach (var need in new[] { "mail.to", "mail.host" })
                if (string.IsNullOrWhiteSpace(form["s:" + need])) errors.TryAdd(need, L("Needed when email alerts are on.", "مطلوب عند تشغيل التنبيهات."));

        if (errors.Count > 0) return View(new SectionForm(section, await store.GetAsync(), form, errors));
        await db.SaveChangesAsync();
        store.Clear();
        Toast("Saved. The site is updated.", "تم الحفظ والموقع اتحدّث.");
        return RedirectToAction(nameof(Edit), new { key });
    }

    /// <summary>Puts a section's texts and settings back to the original design. Lists are not touched.</summary>
    [HttpPost("/admin/content/{key}/reset")]
    public async Task<IActionResult> Reset(string key)
    {
        var textKeys = Catalog.Texts.Where(t => t.Section == key).Select(t => t.Key).ToList();
        var settingKeys = Catalog.Settings.Where(s => s.Section == key).Select(s => s.Key).ToList();
        await db.Texts.Where(t => textKeys.Contains(t.Key)).ExecuteDeleteAsync();
        await db.Settings.Where(s => settingKeys.Contains(s.Key)).ExecuteDeleteAsync();
        store.Clear();
        Toast("Original content restored.", "رجع المحتوى الأصلي.");
        return RedirectToAction(nameof(Edit), new { key });
    }

    [HttpPost("/admin/mail/test")]
    public async Task<IActionResult> TestMail()
    {
        try { await mailer.SendTestAsync(); Toast("Test email sent. Check the inbox.", "تم إرسال إيميل تجريبي. راجع صندوق الوارد."); }
        catch (Exception e) { Toast("The email was not sent: " + e.Message, "لم يُرسل الإيميل: " + e.Message, error: true); }
        return RedirectToAction(nameof(Edit), new { key = "mail" });
    }

    string? Check(SettingDef d, string v) => d.Kind switch
    {
        Kind.Color when !Hex().IsMatch(v) => L("Use a colour such as #0f4a58.", "اكتب لونًا مثل ‎#0f4a58"),
        Kind.Switch when v is not ("0" or "1") => L("Choose on or off.", "اختر تشغيل أو إيقاف."),
        Kind.Choice when !d.Options!.Any(o => o.StartsWith(v + "|")) => L("Choose one of the options.", "اختر من القائمة."),
        Kind.Number when !double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out _) => L("Enter a number.", "اكتب رقمًا."),
        Kind.Email when v != "" && !MailAddress.TryCreate(v, out _) => L("Enter a valid email.", "اكتب بريدًا إلكترونيًا صحيحًا."),
        Kind.Url when v != "" && !(Uri.TryCreate(v, UriKind.Absolute, out var u) && u.Scheme is "http" or "https") => L("Start the link with https://", "ابدأ الرابط بـ ‎https://"),
        Kind.Image when !IsImage(v) => L("Choose an image from the library.", "اختر صورة من المكتبة."),
        _ => null,
    };

    internal static bool IsImage(string v) => v == "" || ImagePath().IsMatch(v);
    internal static string Clean(string? s) => (s ?? "").ReplaceLineEndings("\n").Trim();

    [GeneratedRegex("^#[0-9a-fA-F]{6}$")] internal static partial Regex Hex();
    [GeneratedRegex(@"^/(img|media)/[\w.-]+$")] private static partial Regex ImagePath();
}

/// <summary>Add, edit, order, hide and delete entries of the lists in <see cref="Catalog.Collections"/>.</summary>
public class ItemsController(AppDbContext db, SiteContentStore store) : AdminController
{
    [HttpGet("/admin/items/new")]
    public async Task<IActionResult> New(string collection, int? parent)
    {
        if (Catalog.Collection(collection) is not { } def || !await ParentOk(def, parent)) return NotFound();
        return View("Edit", new ContentItem { Collection = collection, ParentId = parent, Color = def.Color ? "#0f5c69" : "" });
    }

    [HttpGet("/admin/items/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        if (await db.Items.FindAsync(id) is not { } item) return NotFound();
        ViewData["Ports"] = await db.Items.Where(i => i.ParentId == id).OrderBy(i => i.SortOrder).ToListAsync();
        return View(item);
    }

    [HttpPost("/admin/items/save")]
    public async Task<IActionResult> Save([Bind("Id,Collection,ParentId,Visible,TitleEn,TitleAr,TextEn,TextAr,BulletsEn,BulletsAr,Image,Color,Lat,Lon")] ContentItem input)
    {
        if (Catalog.Collection(input.Collection) is not { } def || !await ParentOk(def, input.ParentId)) return NotFound();
        foreach (var p in typeof(ContentItem).GetProperties().Where(p => p.PropertyType == typeof(string) && p.CanWrite))
            p.SetValue(input, SectionsController.Clean((string?)p.GetValue(input)));

        // Empty text boxes arrive as null, which MVC reports as "required"; our own rules below decide instead.
        foreach (var key in ModelState.Keys.Where(k => k is not ("Lat" or "Lon")).ToList()) ModelState.Remove(key);
        if (input.TitleEn == "" && input.TitleAr == "") ModelState.AddModelError("TitleEn", L("Fill this in at least one language.", "املأ هذه الخانة بلغة واحدة على الأقل."));
        if (def.Image && !SectionsController.IsImage(input.Image)) ModelState.AddModelError("Image", L("Choose an image from the library.", "اختر صورة من المكتبة."));
        if (def.Color && !SectionsController.Hex().IsMatch(input.Color)) ModelState.AddModelError("Color", L("Use a colour such as #0f4a58.", "اكتب لونًا مثل ‎#0f4a58"));
        if (def.Coordinates && (input.Lat is < -90 or > 90 || input.Lon is < -180 or > 180))
            ModelState.AddModelError("Lat", L("Latitude is between -90 and 90, longitude between -180 and 180.", "خط العرض بين ‎-90 و90، وخط الطول بين ‎-180 و180."));
        if (!ModelState.IsValid) return View("Edit", input);

        if (input.Id == 0)
        {
            input.SortOrder = (await db.Items.Where(i => i.Collection == input.Collection).MaxAsync(i => (int?)i.SortOrder) ?? 0) + 1;
            db.Items.Add(input);
        }
        else
        {
            var item = await db.Items.FirstOrDefaultAsync(i => i.Id == input.Id && i.Collection == input.Collection);
            if (item is null) return NotFound();
            (input.SortOrder, input.ParentId) = (item.SortOrder, item.ParentId);
            db.Entry(item).CurrentValues.SetValues(input);
        }
        await db.SaveChangesAsync();
        store.Clear();
        Toast("Saved. The site is updated.", "تم الحفظ والموقع اتحدّث.");
        // A new region has no ports yet, so keep its page open to add them.
        return input.Collection == "regions" ? RedirectToAction(nameof(Edit), new { id = input.Id }) : Back(def, input.ParentId);
    }

    [HttpPost("/admin/items/{id:int}/delete")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Items.FindAsync(id) is not { } item) return NotFound();
        db.Items.Remove(item);
        await db.SaveChangesAsync();
        store.Clear();
        Toast("Deleted.", "تم الحذف.");
        return Back(Catalog.Collection(item.Collection)!, item.ParentId);
    }

    [HttpPost("/admin/items/{id:int}/visible")]
    public async Task<IActionResult> Visible(int id, bool on)
    {
        if (await db.Items.Where(i => i.Id == id).ExecuteUpdateAsync(s => s.SetProperty(i => i.Visible, on)) == 0) return NotFound();
        store.Clear();
        return Ok();
    }

    [HttpPost("/admin/items/order")]
    public async Task<IActionResult> Order(string collection, int[] ids)
    {
        var items = await db.Items.Where(i => i.Collection == collection && ids.Contains(i.Id)).ToListAsync();
        // Reuse the same slots so entries of other regions keep their place.
        var slots = items.Select(i => i.SortOrder).Order().ToList();
        var n = 0;
        foreach (var id in ids.Distinct())
            if (items.Find(i => i.Id == id) is { } item) item.SortOrder = slots[n++];
        await db.SaveChangesAsync();
        store.Clear();
        return Ok();
    }

    async Task<bool> ParentOk(CollectionDef def, int? parent) => def.Parent is null
        ? parent is null
        : await db.Items.AnyAsync(i => i.Id == parent && i.Collection == def.Parent);

    IActionResult Back(CollectionDef def, int? parent) => parent is null
        ? Redirect($"/admin/content/{def.Section}#list-{def.Key}")
        : RedirectToAction(nameof(Edit), new { id = parent });
}

public class MediaController(AppDbContext db, MediaStore media) : AdminController
{
    [HttpGet("/admin/media")]
    public async Task<IActionResult> Index() => View(await media.ListAsync());

    [HttpGet("/admin/media/list")]
    public async Task<IActionResult> List() => Json(await media.ListAsync());

    [HttpPost("/admin/media/upload"), RequestSizeLimit(MediaStore.MaxBytes + 65536)]
    public async Task<IActionResult> Upload(IFormFile? file)
    {
        var saved = file is null ? null : await media.SaveAsync(file);
        return saved is null
            ? BadRequest(new { error = L("Use a JPG, PNG, WebP, AVIF, SVG or ICO image up to 10 MB.", "استخدم صورة JPG أو PNG أو WebP أو AVIF أو SVG أو ICO بحد أقصى 10 ميجا.") })
            : Json(new { path = saved.Path, name = saved.Name });
    }

    [HttpPost("/admin/media/{id:int}/delete")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await db.Media.FindAsync(id) is not { } file) return NotFound();
        if (await media.DeleteAsync(file)) Toast("Image deleted.", "تم حذف الصورة.");
        else Toast("This image is used on the site. Replace it there first.", "الصورة مستخدمة في الموقع. بدّلها هناك أولًا.", error: true);
        return RedirectToAction(nameof(Index));
    }
}
