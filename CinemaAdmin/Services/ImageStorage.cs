namespace CinemaAdmin.Services;

public sealed class RuleException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}

public interface IImageStorage
{
    Task ValidateAsync(IFormFile? image, string field);
    Task<string?> SaveAsync(IFormFile? image);
    void Delete(string? path);
}

public sealed class LocalImageStorage(IWebHostEnvironment environment) : IImageStorage
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".webp"];
    private string UploadDirectory => Path.Combine(environment.WebRootPath, "uploads");

    public async Task ValidateAsync(IFormFile? image, string field)
    {
        if (image is null) return;
        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (image.Length <= 0 || image.Length > MaxBytes || !Extensions.Contains(ext))
            throw new RuleException(field, "Choose a JPG, PNG or WebP image up to 5 MB.");
        using var input = image.OpenReadStream();
        byte[] header = new byte[12];
        var count = await input.ReadAtLeastAsync(header, header.Length, false);
        bool valid = ext switch {
            ".jpg" or ".jpeg" => count >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff,
            ".png" => count >= 8 && header.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}),
            ".webp" => count >= 12 && System.Text.Encoding.ASCII.GetString(header,0,4) == "RIFF" &&
                       System.Text.Encoding.ASCII.GetString(header,8,4) == "WEBP",
            _ => false
        };
        if (!valid) throw new RuleException(field, "The file content does not match its image type.");
    }

    public async Task<string?> SaveAsync(IFormFile? image)
    {
        if (image is null) return null;
        Directory.CreateDirectory(UploadDirectory);
        var name = Guid.NewGuid().ToString("N") + Path.GetExtension(image.FileName).ToLowerInvariant();
        var file = Path.Combine(UploadDirectory, name);
        try {
            await using var output = new FileStream(file, FileMode.CreateNew);
            await image.CopyToAsync(output);
            return "/uploads/" + name;
        } catch { if (File.Exists(file)) File.Delete(file); throw; }
    }

    public void Delete(string? path)
    {
        if (path is null || !path.StartsWith("/uploads/", StringComparison.Ordinal)) return;
        var name = Path.GetFileName(path);
        if (name.Length == 0) return;
        var file = Path.Combine(UploadDirectory, name);
        if (File.Exists(file)) File.Delete(file);
    }
}
