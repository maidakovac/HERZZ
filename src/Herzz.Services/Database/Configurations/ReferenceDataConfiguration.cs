using Herzz.Model.Constants;
using Herzz.Model.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Herzz.Services.Database.Configurations;

public class ReferenceDataConfiguration :
    IEntityTypeConfiguration<City>,
    IEntityTypeConfiguration<Role>,
    IEntityTypeConfiguration<ServiceCategory>,
    IEntityTypeConfiguration<AppointmentStatus>,
    IEntityTypeConfiguration<CancellationReason>,
    IEntityTypeConfiguration<StoredImage>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasData(
            new City { Id = 1, Name = "Mostar" },
            new City { Id = 2, Name = "Čapljina" },
            new City { Id = 3, Name = "Stolac" },
            new City { Id = 4, Name = "Konjic" },
            new City { Id = 5, Name = "Jablanica" },
            new City { Id = 6, Name = "Trebinje" },
            new City { Id = 7, Name = "Široki Brijeg" },
            new City { Id = 8, Name = "Sarajevo" });
    }

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasData(
            new Role { Id = 1, Name = RoleNames.Admin },
            new Role { Id = 2, Name = RoleNames.Client });
    }

    public void Configure(EntityTypeBuilder<ServiceCategory> builder)
    {
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasData(
            new ServiceCategory { Id = 1, Name = "Frizure", Description = "Šišanje, feniranje, farbanje i njega kose." },
            new ServiceCategory { Id = 2, Name = "Nokti", Description = "Njega i uljepšavanje noktiju ruku i stopala." },
            new ServiceCategory { Id = 3, Name = "Šminkanje", Description = "Šminka za svaki dan i posebne prilike." });
    }

    public void Configure(EntityTypeBuilder<AppointmentStatus> builder)
    {
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasData(
            new AppointmentStatus { Id = AppointmentStatusCode.Created, Name = "Kreiran", Description = "Rezervacija čeka potvrdu salona." },
            new AppointmentStatus { Id = AppointmentStatusCode.Confirmed, Name = "Potvrđen", Description = "Salon je potvrdio termin i moguće ga je platiti." },
            new AppointmentStatus { Id = AppointmentStatusCode.Paid, Name = "Plaćen", Description = "Termin je plaćen online." },
            new AppointmentStatus { Id = AppointmentStatusCode.Cancelled, Name = "Otkazan", Description = "Termin je otkazan." },
            new AppointmentStatus { Id = AppointmentStatusCode.Completed, Name = "Završen", Description = "Usluga je izvršena." });
    }

    public void Configure(EntityTypeBuilder<CancellationReason> builder)
    {
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasData(
            new CancellationReason { Id = 1, Name = "Klijent je odustao", IsNoShow = false },
            new CancellationReason { Id = 2, Name = "Klijent je spriječen", IsNoShow = false },
            new CancellationReason { Id = 3, Name = "Radnica nije dostupna", IsNoShow = false },
            new CancellationReason { Id = 4, Name = "Klijent se nije pojavio", IsNoShow = true });
    }

    public void Configure(EntityTypeBuilder<StoredImage> builder)
    {
        builder.Property(x => x.ContentType).HasMaxLength(50);
    }
}
