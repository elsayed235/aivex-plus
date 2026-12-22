using AivexPlus.Web.Data;
using AivexPlus.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AivexPlus.Web.Areas.Admin.Controllers;

public record Overview(int New, int InProgress, int Done, List<QuoteRequest> Latest, List<(string En, string Ar, string Url)> Missing);

public class HomeController(AppDbContext db, SiteContentStore store) : AdminController
{
    [HttpGet("/admin")]
    public async Task<IActionResult> Index()
    {
        var c = await store.GetAsync();
        var counts = await db.Quotes.GroupBy(q => q.Status).Select(g => new { g.Key, N = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.N);
        var missing = new List<(string, string, string)>();
        if (c.S("contact.phone") == "" && c.S("contact.whatsapp") == "") missing.Add(("Add a phone or WhatsApp number", "أضف رقم تليفون أو واتساب", "/admin/content/footer"));
        if (c.S("contact.email") == "") missing.Add(("Add the company email", "أضف إيميل الشركة", "/admin/content/footer"));
        if (c.T("footer.addressValue").IsEmpty) missing.Add(("Add the office address", "أضف عنوان المكتب", "/admin/content/footer"));
        if (c.S("brand.logo") == "") missing.Add(("Upload the company logo", "ارفع لوجو الشركة", "/admin/content/header"));
        if (!c.On("mail.on")) missing.Add(("Turn on email alerts for new requests", "شغّل تنبيهات الإيميل للطلبات الجديدة", "/admin/content/mail"));
        return View(new Overview(counts.GetValueOrDefault(QuoteStatus.New), counts.GetValueOrDefault(QuoteStatus.InProgress), counts.GetValueOrDefault(QuoteStatus.Done),
            await db.Quotes.AsNoTracking().OrderByDescending(q => q.Id).Take(6).ToListAsync(), missing));
    }
}

public record QuoteList(List<QuoteRequest> Items, QuoteStatus? Status, string Search, int Page, int Pages, int Total);

public class QuotesController(AppDbContext db) : AdminController
{
    const int PageSize = 25;

    [HttpGet("/admin/requests")]
    public async Task<IActionResult> Index(QuoteStatus? status, string? q, int page = 1)
    {
        var query = db.Quotes.AsNoTracking();
        if (status is not null) query = query.Where(x => x.Status == status);
        q = q?.Trim() ?? "";
        if (q != "")
        {
            var like = "%" + q.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";
            query = query.Where(x => EF.Functions.Like(x.Name, like, "\\") || EF.Functions.Like(x.Email, like, "\\") || EF.Functions.Like(x.Goods, like, "\\"));
        }
        var total = await query.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        page = Math.Clamp(page, 1, pages);
        return View(new QuoteList(await query.OrderByDescending(x => x.Id).Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(), status, q, page, pages, total));
    }

    [HttpGet("/admin/requests/{id:int}")]
    public async Task<IActionResult> Show(int id) => await db.Quotes.FindAsync(id) is { } q ? View(q) : NotFound();

    [HttpPost("/admin/requests/{id:int}")]
    public async Task<IActionResult> Show(int id, QuoteStatus status, string? note)
    {
        if (await db.Quotes.FindAsync(id) is not { } q) return NotFound();
        if (!Enum.IsDefined(status)) return BadRequest();
        (q.Status, q.AdminNote) = (status, note?.Trim() ?? "");
        await db.SaveChangesAsync();
        Toast("Saved.", "تم الحفظ.");
        return RedirectToAction(nameof(Show), new { id });
    }

    [HttpPost("/admin/requests/{id:int}/delete")]
    public async Task<IActionResult> Delete(int id)
    {
        await db.Quotes.Where(q => q.Id == id).ExecuteDeleteAsync();
        Toast("Request deleted.", "تم حذف الطلب.");
        return RedirectToAction(nameof(Index));
    }
}

/// <summary>The unread badge in the sidebar.</summary>
public class NewQuotesViewComponent(AppDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync() => Content((await db.Quotes.CountAsync(q => q.Status == QuoteStatus.New)).ToString());
}
