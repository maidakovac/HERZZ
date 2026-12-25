using Herzz.Model.Exceptions;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Images;

public sealed class ImageService(HerzzDbContext db, CurrentUser currentUser)
{
    /// <summary>Slike usluga i radnica vide svi prijavljeni, a sliku profila samo vlasnik i administrator.</summary>
    public async Task<StoredImage> GetAsync(int id, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var isAdmin = currentUser.IsAdmin;

        return await db.Images
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Where(x => isAdmin || !db.Users.Any(user => user.ImageId == x.Id && user.Id != userId))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Slika nije pronađena.");
    }

    /// <summary>Postavlja novu sliku i briše staru. Snima servis koji je pozvao metodu.</summary>
    public async Task ReplaceAsync(IHasImage owner, IFormFile file, CancellationToken cancellationToken)
    {
        var image = await ImageReader.ReadAsync(file, cancellationToken);
        Remove(owner);
        owner.Image = image;
    }

    public void Remove(IHasImage owner)
    {
        if (owner.ImageId is not null)
        {
            db.Images.Remove(new StoredImage { Id = owner.ImageId.Value });
        }
    }
}
