using AivexPlus.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace AivexPlus.Web.Services;

public record MediaItem(string Path, string Name, int? Id, long Size, bool InUse);

/// <summary>Uploaded images live outside wwwroot so a new release never overwrites them.</summary>
public sealed class MediaStore(AppDbContext db, StoragePaths paths, IWebHostEnvironment env, SiteContentStore store)
{
    public const long MaxBytes = 10 * 1024 * 1024;

    static readonly Dictionary<string, Func<byte[], bool>> Types = new()
    {
        [".jpg"] = h => h is [0xFF, 0xD8, 0xFF, ..],
        [".png"] = h => h is [0x89, 0x50, 0x4E, 0x47, ..],
        [".webp"] = h => h.AsSpan().StartsWith("RIFF"u8) && h.AsSpan(8).StartsWith("WEBP"u8),
        [".avif"] = h => h.AsSpan(4).StartsWith("ftypavif"u8),
        [".ico"] = h => h is [0, 0, 1, 0, ..],
        [".svg"] = h => System.Text.Encoding.UTF8.GetString(h).TrimStart('\uFEFF', ' ', '\r', '\n', '\t') is var s && (s.StartsWith("<svg") || s.StartsWith("<?xml") || s.StartsWith("<!--")),
    };

    /// <returns>The saved file, or null when it is not an image type we accept.</returns>
    public async Task<MediaFile?> SaveAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext == ".jpeg") ext = ".jpg";
        if (file.Length is 0 or > MaxBytes || !Types.TryGetValue(ext, out var matches)) return null;

        await using var input = file.OpenReadStream();
        var head = new byte[64];
        await input.ReadAtLeastAsync(head, head.Length, throwOnEndOfStream: false);
        if (!matches(head)) return null;
        input.Position = 0;

        var name = Guid.NewGuid().ToString("N") + ext;
        await using (var output = File.Create(Path.Combine(paths.Media, name))) await input.CopyToAsync(output);
        var media = new MediaFile { Path = "/media/" + name, Name = Path.GetFileName(file.FileName), Size = file.Length, UploadedAt = DateTime.UtcNow };
        db.Media.Add(media);
        await db.SaveChangesAsync();
        return media;
    }

    public async Task<List<MediaItem>> ListAsync()
    {
        var used = await UsedAsync();
        var uploads = await db.Media.AsNoTracking().OrderByDescending(m => m.Id).ToListAsync();
        var builtIn = new DirectoryInfo(Path.Combine(env.WebRootPath, "img")).GetFiles("*.webp").OrderBy(f => f.Name);
        return [
            .. uploads.Select(m => new MediaItem(m.Path, m.Name, m.Id, m.Size, used.Contains(m.Path))),
            .. builtIn.Select(f => new MediaItem("/img/" + f.Name, f.Name, null, f.Length, used.Contains("/img/" + f.Name))),
        ];
    }

    /// <returns>False when the image is still shown somewhere on the site.</returns>
    public async Task<bool> DeleteAsync(MediaFile media)
    {
        if ((await UsedAsync()).Contains(media.Path)) return false;
        db.Media.Remove(media);
        await db.SaveChangesAsync();
        File.Delete(Path.Combine(paths.Media, Path.GetFileName(media.Path)));
        return true;
    }

    async Task<HashSet<string>> UsedAsync()
    {
        var c = await store.GetAsync();
        return [.. Catalog.Settings.Where(s => s.Kind == Kind.Image).Select(s => c.S(s.Key)), .. c.All("services").Select(i => i.Image)];
    }
}

public sealed record StoragePaths(string Root)
{
    public string Media => Path.Combine(Root, "media");
    public string Keys => Path.Combine(Root, "keys");
    public string Database => Path.Combine(Root, "aivex.db");
}
