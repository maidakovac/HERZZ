using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Herzz.Services.Database.Configurations;

public class AppointmentConfiguration :
    IEntityTypeConfiguration<Appointment>,
    IEntityTypeConfiguration<AppointmentStatusHistoryEntry>,
    IEntityTypeConfiguration<Review>,
    IEntityTypeConfiguration<Payment>,
    IEntityTypeConfiguration<Refund>,
    IEntityTypeConfiguration<LoyaltySettings>,
    IEntityTypeConfiguration<LoyaltyTransaction>
{
    // Vrijednosti u SQL filterima odgovaraju enumima AppointmentStatusCode.Cancelled i PaymentStatus.Succeeded.
    private const string NotCancelledFilter = "[StatusId] <> 4";
    private const string SucceededPaymentFilter = "[Status] = 2";

    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.Property(x => x.CancellationNote).HasMaxLength(500);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasIndex(x => new { x.EmployeeId, x.StartsAtUtc }).IsUnique().HasFilter(NotCancelledFilter);
        builder.HasIndex(x => new { x.ClientId, x.StartsAtUtc }).IsUnique().HasFilter(NotCancelledFilter);
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Appointments_Period", "[EndsAtUtc] > [StartsAtUtc]");
            table.HasCheckConstraint("CK_Appointments_Discount", "[DiscountAmount] >= 0 AND [DiscountAmount] <= [Price]");
        });

        builder.HasOne(x => x.Client).WithMany().HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CancellationReason).WithMany().HasForeignKey(x => x.CancellationReasonId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<AppointmentStatusHistoryEntry> builder)
    {
        builder.Property(x => x.Note).HasMaxLength(500);
        builder.HasOne(x => x.Appointment).WithMany(x => x.StatusHistory).HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Status).WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ChangedByUser).WithMany().HasForeignKey(x => x.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.Property(x => x.Comment).HasMaxLength(1000);
        builder.ToTable(table => table.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));
        builder.HasOne(x => x.Appointment).WithOne(x => x.Review).HasForeignKey<Review>(x => x.AppointmentId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(x => x.Currency).HasMaxLength(3);
        builder.HasIndex(x => x.StripeSessionId).IsUnique();
        builder.HasIndex(x => x.AppointmentId).IsUnique().HasFilter(SucceededPaymentFilter);
        builder.HasOne(x => x.Appointment).WithMany(x => x.Payments).HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.HasOne(x => x.Payment).WithOne(x => x.Refund).HasForeignKey<Refund>(x => x.PaymentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.RequestedByUser).WithMany().HasForeignKey(x => x.RequestedByUserId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<LoyaltySettings> builder)
    {
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_LoyaltySettings_AmountPerPoint", "[AmountPerPoint] > 0");
            table.HasCheckConstraint("CK_LoyaltySettings_PointsForDiscount", "[PointsForDiscount] > 0");
            table.HasCheckConstraint("CK_LoyaltySettings_DiscountPercent", "[DiscountPercent] > 0 AND [DiscountPercent] < 100");
        });
        builder.HasOne(x => x.UpdatedByUser).WithMany().HasForeignKey(x => x.UpdatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<LoyaltyTransaction> builder)
    {
        builder.HasIndex(x => new { x.AppointmentId, x.Type }).IsUnique();
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Appointment).WithMany().HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.Restrict);
    }
}
