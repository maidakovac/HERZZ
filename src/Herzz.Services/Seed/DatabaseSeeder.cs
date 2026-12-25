using Herzz.Model.Constants;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Herzz.Services.Seed;

public sealed class DatabaseSeeder(
    HerzzDbContext db, IOptions<SeedOptions> options, ILogger<DatabaseSeeder> logger)
{
    private const string TestPassword = "test";
    private static readonly TimeOnly SaturdayStart = new(9, 0);
    private static readonly TimeOnly SaturdayEnd = new(15, 0);

    private static readonly DayOfWeek[] Weekdays =
        [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday];

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(TestPassword);
        var roles = await db.Roles.ToDictionaryAsync(x => x.Name, cancellationToken);
        var cities = await db.Cities.OrderBy(x => x.Id).ToListAsync(cancellationToken);
        var categories = await db.ServiceCategories.ToDictionaryAsync(x => x.Name, cancellationToken);
        var reasons = await db.CancellationReasons.OrderBy(x => x.Id).ToListAsync(cancellationToken);

        User CreateUser(string firstName, string lastName, string username, string role, int number) => new()
        {
            FirstName = firstName,
            LastName = lastName,
            Username = username,
            Email = CreateEmail(username),
            PhoneNumber = $"+38761000{number:000}",
            PasswordHash = passwordHash,
            CreatedAtUtc = now.AddDays(-90),
            City = cities[number % cities.Count],
            UserRoles = [new UserRole { Role = roles[role] }]
        };

        var admin = CreateUser("Maida", "Kovač", "desktop", RoleNames.Admin, 0);
        User[] clients =
        [
            CreateUser("Zerina", "Musić", "mobile", RoleNames.Client, 1),
            CreateUser("Amina", "Delić", "amina", RoleNames.Client, 2),
            CreateUser("Lejla", "Hodžić", "lejla", RoleNames.Client, 3),
            CreateUser("Ivana", "Marić", "ivana", RoleNames.Client, 4),
            CreateUser("Sara", "Kolak", "sara", RoleNames.Client, 5),
            CreateUser("Nejra", "Tanović", "nejra", RoleNames.Client, 6)
        ];
        var blockedClient = CreateUser("Dina", "Perić", "blokirana", RoleNames.Client, 7);

        var services = CreateServices(categories);
        var employees = CreateEmployees(services, now);

        db.Users.AddRange([admin, .. clients, blockedClient]);
        db.Services.AddRange(services.Values);
        db.Employees.AddRange(employees);
        db.SalonWorkingHours.AddRange(CreateSalonHours(admin));

        var loyaltySettings = new LoyaltySettings
        {
            AmountPerPoint = 5,
            PointsForDiscount = 100,
            DiscountPercent = 20,
            UpdatedAtUtc = now,
            UpdatedByUser = admin
        };
        db.LoyaltySettings.Add(loyaltySettings);

        new AppointmentSeeder(db, admin, clients, blockedClient, employees, reasons, loyaltySettings, now).AddAppointments();

        db.BlacklistEntries.Add(new BlacklistEntry
        {
            User = blockedClient,
            Reason = "Više puta se nije pojavila na zakazanom terminu.",
            CreatedAtUtc = now.AddDays(-1),
            CreatedByUser = admin
        });
        db.ServiceViews.AddRange(CreateServiceViews(clients, [.. services.Values], now));

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Testni podaci su upisani u bazu");
    }

    private string CreateEmail(string username)
    {
        var parts = options.Value.Mailbox.Split('@');
        if (parts.Length != 2)
        {
            throw new InvalidOperationException("SMTP_USERNAME u .env fajlu mora biti email adresa.");
        }

        return $"{parts[0]}+{username}@{parts[1]}";
    }

    private static Dictionary<string, Service> CreateServices(Dictionary<string, ServiceCategory> categories)
    {
        Service Create(string category, string name, string description, int minutes, decimal price, string image) => new()
        {
            Category = categories[category],
            Name = name,
            Description = description,
            DurationMinutes = minutes,
            Price = price,
            IsActive = true,
            Image = LoadImage(image)
        };

        Service[] services =
        [
            Create("Frizure", "Šišanje", "Šišanje prilagođeno obliku lica i tipu kose.", 30, 20, "sisanje.png"),
            Create("Frizure", "Feniranje", "Pranje i feniranje za volumen i sjaj.", 30, 15, "feniranje.png"),
            Create("Frizure", "Farbanje", "Farbanje cijele dužine uz savjet o nijansi.", 180, 150, "farbanje.png"),
            Create("Frizure", "Pramenovi", "Pramenovi u foliji za prirodan prelaz boje.", 180, 150, "pramenovi.png"),
            Create("Frizure", "Tretman kose", "Dubinska hidratacija suhe i oštećene kose.", 45, 35, "tretman-kose.png"),
            Create("Nokti", "Manikir", "Oblikovanje noktiju, njega zanoktica i lakiranje.", 45, 30, "manikir.png"),
            Create("Nokti", "Gel lak", "Dugotrajni gel lak u boji po izboru.", 60, 40, "gel-lak.png"),
            Create("Nokti", "Pedikir", "Njega stopala i noktiju uz lakiranje.", 60, 45, "pedikir.png"),
            Create("Šminkanje", "Profesionalno šminkanje", "Šminka za posebne prilike i fotografisanje.", 45, 50, "profesionalno-sminkanje.png"),
            Create("Šminkanje", "Večernja šminka", "Izražena šminka za večernje izlaske.", 60, 60, "vecernja-sminka.png"),
            Create("Šminkanje", "Oblikovanje obrva", "Oblikovanje obrva prema crtama lica.", 30, 15, "oblikovanje-obrva.png")
        ];

        return services.ToDictionary(x => x.Name);
    }

    private static Employee[] CreateEmployees(Dictionary<string, Service> services, DateTime now)
    {
        TimeOnly morning = new(9, 0), morningEnd = new(17, 0), midday = new(12, 0), evening = new(20, 0);

        Employee Create(
            string firstName, string lastName, int number, string biography, string image,
            TimeOnly start, TimeOnly end, params string[] serviceNames) => new()
        {
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = $"+38762000{number:000}",
            Biography = biography,
            IsActive = true,
            Image = LoadImage(image),
            EmployeeServices = [.. serviceNames.Select(name => new EmployeeService { Service = services[name] })],
            WorkingHours =
            [
                .. Weekdays.Select(day => new EmployeeWorkingHours { DayOfWeek = day, StartsAt = start, EndsAt = end }),
                new EmployeeWorkingHours { DayOfWeek = DayOfWeek.Saturday, StartsAt = SaturdayStart, EndsAt = SaturdayEnd }
            ]
        };

        var belma = Create("Belma", "Bašić", 1, "Frizerka specijalizovana za boju i pramenove.", "radnica-belma.png",
            morning, morningEnd, "Šišanje", "Feniranje", "Farbanje", "Pramenovi");
        var alma = Create("Alma", "Hadžić", 2, "Frizerka posvećena njezi i oblikovanju kose.", "radnica-alma.png",
            midday, evening, "Šišanje", "Feniranje", "Tretman kose", "Farbanje");
        var ena = Create("Ena", "Avdić", 3, "Stručnjakinja za njegu noktiju.", "radnica-ena.png",
            morning, morningEnd, "Manikir", "Gel lak", "Pedikir");
        var selma = Create("Selma", "Memić", 4, "Šminkerka za svakodnevne i svečane prilike.", "radnica-selma.png",
            midday, evening, "Profesionalno šminkanje", "Večernja šminka", "Oblikovanje obrva");

        var today = SalonClock.LocalDate(now);
        ena.Absences.Add(new EmployeeAbsence
        {
            StartDate = today.AddDays(21),
            EndDate = today.AddDays(25),
            Reason = "Godišnji odmor"
        });

        return [belma, alma, ena, selma];
    }

    private static IEnumerable<SalonWorkingHours> CreateSalonHours(User admin) =>
    [
        .. Weekdays.Select(day => new SalonWorkingHours
        {
            DayOfWeek = day,
            OpensAt = new TimeOnly(9, 0),
            ClosesAt = new TimeOnly(20, 0),
            UpdatedByUser = admin
        }),
        new SalonWorkingHours
        {
            DayOfWeek = DayOfWeek.Saturday,
            OpensAt = SaturdayStart,
            ClosesAt = SaturdayEnd,
            UpdatedByUser = admin
        }
    ];

    private static IEnumerable<ServiceView> CreateServiceViews(User[] clients, Service[] services, DateTime now) =>
        clients.SelectMany((client, clientIndex) => Enumerable.Range(0, 5).Select(view => new ServiceView
        {
            User = client,
            Service = services[(clientIndex * 2 + view) % services.Length],
            ViewedAtUtc = now.AddDays(-view - 1)
        }));

    private static StoredImage LoadImage(string fileName)
    {
        using var stream = typeof(DatabaseSeeder).Assembly.GetManifestResourceStream(fileName)
            ?? throw new InvalidOperationException($"Slika {fileName} nije ugrađena u projekat.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return new StoredImage { Content = memory.ToArray(), ContentType = "image/png" };
    }
}
