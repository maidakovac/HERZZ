namespace Herzz.Services.Database;

public interface IHasImage
{
    int? ImageId { get; }
    StoredImage? Image { set; }
}
