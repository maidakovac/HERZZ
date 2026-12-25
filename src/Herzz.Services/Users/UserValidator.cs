using Herzz.Model.Exceptions;
using Herzz.Model.Users;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Users;

/// <summary>Provjere podataka korisnika koje zahtijevaju bazu, zajedničke za registraciju i izmjenu.</summary>
public sealed class UserValidator(HerzzDbContext db)
{
    public async Task ValidateAsync(ProfileRequest request, int? userId, CancellationToken cancellationToken)
    {
        if (await db.Users.AnyAsync(x => x.Email == request.Email && x.Id != userId, cancellationToken))
        {
            throw new FieldValidationException(nameof(request.Email), "Email već koristi drugi nalog.");
        }

        if (!await db.Cities.AnyAsync(x => x.Id == request.CityId, cancellationToken))
        {
            throw new FieldValidationException(nameof(request.CityId), "Odabrani grad ne postoji.");
        }
    }
}
