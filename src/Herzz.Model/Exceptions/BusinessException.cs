namespace Herzz.Model.Exceptions;

/// <summary>Zahtjev krši poslovno pravilo; poruka se prikazuje korisniku.</summary>
public class BusinessException(string message) : Exception(message);
