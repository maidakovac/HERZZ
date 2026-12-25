namespace Herzz.Services.Database;

public interface INamedEntity : IEntity
{
    string Name { get; }
}
