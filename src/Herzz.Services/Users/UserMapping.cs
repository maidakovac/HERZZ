using System.Linq.Expressions;
using Herzz.Model.Users;
using Herzz.Services.Database;

namespace Herzz.Services.Users;

public static class UserMapping
{
    public static readonly Expression<Func<User, UserResponse>> ToResponse = user => new UserResponse
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Username = user.Username,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        CityId = user.CityId,
        CityName = user.City.Name,
        ImageId = user.ImageId,
        Roles = user.UserRoles.Select(x => x.Role.Name).ToList()
    };
}
