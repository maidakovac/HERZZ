namespace Herzz.Model.Constants;

public static class ValidationPatterns
{
    public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
    public const string EmailMessage = "Unesite email u formatu ime@domena.com.";

    public const string Phone = @"^\+387\d{8,9}$";
    public const string PhoneMessage = "Unesite telefon u formatu +38761234567.";

    public const string Username = "^[a-zA-Z0-9._]{3,30}$";
    public const string UsernameMessage = "Korisničko ime ima 3 do 30 znakova: slova, brojevi, tačka i donja crta.";

    public const string Password = @"^(?=.*[A-Za-z])(?=.*\d).{8,64}$";
    public const string PasswordMessage = "Lozinka ima 8 do 64 znaka, uz najmanje jedno slovo i jedan broj.";
}
