using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AivexPlus.Web.Data;

/// <summary>One piece of copy in both languages. A missing language falls back to the other.</summary>
public readonly record struct Loc(string En, string Ar)
{
    public string For(bool arabic) => arabic
        ? (string.IsNullOrWhiteSpace(Ar) ? En : Ar)
        : (string.IsNullOrWhiteSpace(En) ? Ar : En);
    public bool IsEmpty => string.IsNullOrWhiteSpace(En) && string.IsNullOrWhiteSpace(Ar);
}

/// <summary>An edited text. Untouched texts have no row and use the default in <see cref="Catalog"/>.</summary>
public class ContentText
{
    [Key, MaxLength(80)] public string Key { get; set; } = "";
    public string En { get; set; } = "";
    public string Ar { get; set; } = "";
}

/// <summary>An edited setting (image path, colour, contact detail, switch...). Same fallback rule as texts.</summary>
public class SiteSetting
{
    [Key, MaxLength(80)] public string Key { get; set; } = "";
    public string Value { get; set; } = "";
}

/// <summary>An entry in one of the site's lists: a service, a product group, a step, a port...</summary>
public class ContentItem
{
    public int Id { get; set; }
    [MaxLength(40)] public string Collection { get; set; } = "";
    public int? ParentId { get; set; }
    public int SortOrder { get; set; }
    public bool Visible { get; set; } = true;
    public string TitleEn { get; set; } = "";
    public string TitleAr { get; set; } = "";
    public string TextEn { get; set; } = "";
    public string TextAr { get; set; } = "";
    /// <summary>One bullet per line.</summary>
    public string BulletsEn { get; set; } = "";
    public string BulletsAr { get; set; } = "";
    public string Image { get; set; } = "";
    public string Color { get; set; } = "";
    public double Lat { get; set; }
    public double Lon { get; set; }

    public Loc Title => new(TitleEn, TitleAr);
    public Loc Text => new(TextEn, TextAr);

    /// <summary>Bullets paired line by line across the two languages.</summary>
    public IEnumerable<Loc> Bullets()
    {
        var en = Lines(BulletsEn);
        var ar = Lines(BulletsAr);
        for (var i = 0; i < Math.Max(en.Length, ar.Length); i++)
            yield return new(en.ElementAtOrDefault(i) ?? "", ar.ElementAtOrDefault(i) ?? "");
    }

    static string[] Lines(string s) =>
        s.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

public class MediaFile
{
    public int Id { get; set; }
    public string Path { get; set; } = "";
    public string Name { get; set; } = "";
    public long Size { get; set; }
    public DateTime UploadedAt { get; set; }
}

public enum QuoteStatus { New, InProgress, Done }

public class QuoteRequest
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public QuoteStatus Status { get; set; }
    public string Service { get; set; } = "";
    public string Goods { get; set; } = "";
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Details { get; set; } = "";
    public string Language { get; set; } = "en";
    public string AdminNote { get; set; } = "";
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<ContentText> Texts => Set<ContentText>();
    public DbSet<SiteSetting> Settings => Set<SiteSetting>();
    public DbSet<ContentItem> Items => Set<ContentItem>();
    public DbSet<MediaFile> Media => Set<MediaFile>();
    public DbSet<QuoteRequest> Quotes => Set<QuoteRequest>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<ContentItem>().HasIndex(x => new { x.Collection, x.ParentId, x.SortOrder });
        b.Entity<ContentItem>().HasOne<ContentItem>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<QuoteRequest>().HasIndex(x => new { x.Status, x.CreatedAt });
    }
}
