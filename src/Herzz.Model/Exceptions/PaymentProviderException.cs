namespace Herzz.Model.Exceptions;

public class PaymentProviderException(Exception innerException)
    : Exception("Servis za plaćanje trenutno nije dostupan. Pokušajte ponovo.", innerException);
