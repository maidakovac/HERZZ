using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Herzz.Services.Database;

/// <summary>SQL Server ne pamti vremensku zonu, pa se pročitana vrijednost označava kao UTC.</summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
