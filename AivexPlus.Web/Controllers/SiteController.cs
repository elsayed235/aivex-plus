using System.ComponentModel.DataAnnotations;
using AivexPlus.Web.Data;
using AivexPlus.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AivexPlus.Web.Controllers;

public class QuoteInput
{
    public int? Service { get; set; }
    [Required, MaxLength(200)] public string Goods { get; set; } = "";
    [MaxLength(120)] public string? From { get; set; }
    [MaxLength(120)] public string? To { get; set; }
    [Required, MaxLength(120)] public string Name { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = "";
    [MaxLength(4000)] public string? Details { get; set; }
    /// <summary>Hidden from people. Only bots fill it in.</summary>
    public string? Website { get; set; }
    public string? Lang { get; set; }
}

public class SiteController(SiteContentStore store) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Home()
    {
        var chosen = Request.Cookies["aivex-lang"];
        return await Page(chosen is "en" or "ar" ? chosen : (await store.GetAsync()).S("site.lang"));
    }

    [HttpGet("/{lang:regex(^(en|ar)$)}")]
    public async Task<IActionResult> Page(string lang)
    {
        var content = await store.GetAsync();
        ViewData["Content"] = content;
        ViewData["Ar"] = lang == "ar";
        return View("Index", content);
    }

    [HttpPost("/quote"), EnableRateLimiting("quote")]
    public async Task<IActionResult> Quote(QuoteInput input, [FromServices] AppDbContext db, [FromServices] Mailer mailer)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (!string.IsNullOrEmpty(input.Website)) return Ok();
        var content = await store.GetAsync();
        if (!content.Shows("quote")) return NotFound();

        var quote = new QuoteRequest
        {
            CreatedAt = DateTime.UtcNow,
            Service = content.List("services").Find(s => s.Id == input.Service)?.Title.For(false) ?? "",
            Goods = input.Goods.Trim(),
            From = input.From?.Trim() ?? "",
            To = input.To?.Trim() ?? "",
            Name = input.Name.Trim(),
            Email = input.Email.Trim(),
            Details = input.Details?.Trim() ?? "",
            Language = input.Lang == "ar" ? "ar" : "en",
        };
        db.Quotes.Add(quote);
        await db.SaveChangesAsync();
        _ = Task.Run(() => mailer.NotifyAsync(quote)); // the visitor should not wait for the mail server
        return Ok();
    }

    [HttpGet("/robots.txt")]
    public async Task<IActionResult> Robots() => Content((await store.GetAsync()).On("seo.index")
        ? $"User-agent: *\nDisallow: /admin\nSitemap: {Request.Scheme}://{Request.Host}/sitemap.xml\n"
        : "User-agent: *\nDisallow: /\n", "text/plain");

    [HttpGet("/sitemap.xml")]
    public IActionResult Sitemap()
    {
        var root = $"{Request.Scheme}://{Request.Host}";
        return Content($"""
            <?xml version="1.0" encoding="UTF-8"?>
            <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9"><url><loc>{root}/en</loc></url><url><loc>{root}/ar</loc></url></urlset>
            """, "application/xml");
    }

    [Route("/error"), IgnoreAntiforgeryToken]
    public IActionResult Error() => Content("Something went wrong. Please try again. / حدث خطأ، حاول مرة أخرى.", "text/plain; charset=utf-8");
}
