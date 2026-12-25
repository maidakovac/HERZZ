using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Herzz.Services.Database.Configurations;

public class SalonConfiguration :
    IEntityTypeConfiguration<Service>,
    IEntityTypeConfiguration<Employee>,
    IEntityTypeConfiguration<EmployeeService>,
    IEntityTypeConfiguration<EmployeeWorkingHours>,
    IEntityTypeConfiguration<EmployeeAbsence>,
    IEntityTypeConfiguration<SalonWorkingHours>,
    IEntityTypeConfiguration<ServiceView>,
    IEntityTypeConfiguration<Recommendation>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Services_Price", "[Price] > 0");
            table.HasCheckConstraint("CK_Services_DurationMinutes", "[DurationMinutes] > 0");
        });

        builder.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Image).WithMany().HasForeignKey(x => x.ImageId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.Property(x => x.FirstName).HasMaxLength(50);
        builder.Property(x => x.LastName).HasMaxLength(50);
        builder.Property(x => x.PhoneNumber).HasMaxLength(20);
        builder.Property(x => x.Biography).HasMaxLength(1000);

        builder.HasOne(x => x.Image).WithMany().HasForeignKey(x => x.ImageId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<EmployeeService> builder)
    {
        builder.HasKey(x => new { x.EmployeeId, x.ServiceId });
        builder.HasOne(x => x.Employee).WithMany(x => x.EmployeeServices).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Service).WithMany(x => x.EmployeeServices).HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<EmployeeWorkingHours> builder)
    {
        builder.HasIndex(x => new { x.EmployeeId, x.DayOfWeek }).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint("CK_EmployeeWorkingHours_Period", "[EndsAt] > [StartsAt]"));
        builder.HasOne(x => x.Employee).WithMany(x => x.WorkingHours).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<EmployeeAbsence> builder)
    {
        builder.ToTable(table => table.HasCheckConstraint("CK_EmployeeAbsences_Period", "[EndDate] >= [StartDate]"));
        builder.HasOne(x => x.Employee).WithMany(x => x.Absences).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<SalonWorkingHours> builder)
    {
        builder.HasIndex(x => x.DayOfWeek).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint("CK_SalonWorkingHours_Period", "[ClosesAt] > [OpensAt]"));
        builder.HasOne(x => x.UpdatedByUser).WithMany().HasForeignKey(x => x.UpdatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<ServiceView> builder)
    {
        builder.HasIndex(x => new { x.UserId, x.ServiceId });
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<Recommendation> builder)
    {
        builder.Property(x => x.Explanation).HasMaxLength(500);
        builder.HasIndex(x => new { x.UserId, x.CreatedAtUtc });
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Cascade);
    }
}
