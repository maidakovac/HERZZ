namespace Herzz.Model.Exceptions;

/// <summary>Greška vezana za jedno polje forme, prikazuje se ispod tog polja.</summary>
public class FieldValidationException(string field, string message) : BusinessException(message)
{
    public string Field { get; } = field;
}
