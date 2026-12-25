namespace Herzz.Services.Database;

public class StoredImage
{
    public int Id { get; set; }
    public byte[] Content { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
}
