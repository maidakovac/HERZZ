using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Database;

public class HerzzDbContext(DbContextOptions<HerzzDbContext> options) : DbContext(options)
{
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AppointmentStatus> AppointmentStatuses => Set<AppointmentStatus>();
    public DbSet<AppointmentStatusHistoryEntry> AppointmentStatusHistory => Set<AppointmentStatusHistoryEntry>();
    public DbSet<BlacklistEntry> BlacklistEntries => Set<BlacklistEntry>();
    public DbSet<CancellationReason> CancellationReasons => Set<CancellationReason>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<EmployeeAbsence> EmployeeAbsences => Set<EmployeeAbsence>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeService> EmployeeServices => Set<EmployeeService>();
    public DbSet<EmployeeWorkingHours> EmployeeWorkingHours => Set<EmployeeWorkingHours>();
    public DbSet<StoredImage> Images => Set<StoredImage>();
    public DbSet<LoyaltySettings> LoyaltySettings => Set<LoyaltySettings>();
    public DbSet<LoyaltyTransaction> LoyaltyTransactions => Set<LoyaltyTransaction>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<PasswordResetCode> PasswordResetCodes => Set<PasswordResetCode>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<RevokedToken> RevokedTokens => Set<RevokedToken>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<SalonWorkingHours> SalonWorkingHours => Set<SalonWorkingHours>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<ServiceView> ServiceViews => Set<ServiceView>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<decimal>().HavePrecision(10, 2);
        configurationBuilder.Properties<string>().HaveMaxLength(200);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HerzzDbContext).Assembly);
    }
}
