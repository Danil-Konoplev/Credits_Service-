using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CreditService.Domain.Entities;
using CreditService.ValueObjects;

namespace CreditService.Infrastructure.EntityFramework.Configurations
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            // RequestedAmount (обязательное поле)
            builder.Property(x => x.RequestedAmount)
                .IsRequired()
                .HasConversion(
                    amount => amount.Value,
                    value => new LoanAmount(value));

            // ApprovedAmount (необязательное)
            builder.Property(x => x.ApprovedAmount)
                .HasConversion(
                    amount => amount != null ? (decimal?)amount.Value : null,
                    value => value.HasValue ? new LoanAmount(value.Value) : null);

            // RequestedTermMonths (обязательное)
            builder.Property(x => x.RequestedTermMonths)
                .IsRequired()
                .HasConversion(
                    term => term.Value,
                    value => new LoanTermMonths(value));

            // ApprovedTermMonths (необязательное)
            builder.Property(x => x.ApprovedTermMonths)
                .HasConversion(
                    term => term != null ? (int?)term.Value : null,
                    value => value.HasValue ? new LoanTermMonths(value.Value) : null);

            // ApprovedRate (необязательное)
            builder.Property(x => x.ApprovedRate)
                .HasConversion(
                    rate => rate != null ? (decimal?)rate.Value : null,
                    value => value.HasValue ? new InterestRate(value.Value) : null);

            // LoanStatus хранится как int
            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<int>();

            // ApplicationDate — UTC
            builder.Property(x => x.ApplicationDate)
                .IsRequired()
                .HasConversion(
                    src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                    dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));

            // ApprovalDate — необязательный, UTC
            builder.Property(x => x.ApprovalDate)
                .HasConversion(
                    src => src.HasValue
                        ? (DateTime?)(src.Value.Kind == DateTimeKind.Utc ? src.Value : DateTime.SpecifyKind(src.Value, DateTimeKind.Utc))
                        : null,
                    dst => dst.HasValue
                        ? (DateTime?)(dst.Value.Kind == DateTimeKind.Utc ? dst.Value : DateTime.SpecifyKind(dst.Value, DateTimeKind.Utc))
                        : null);

            builder.Property(x => x.PaymentDayOfMonth);

            // Связь с клиентом
            builder.HasOne(x => x.Client)
                .WithMany(x => x.Loans)
                .HasForeignKey("ClientId")
                .OnDelete(DeleteBehavior.Restrict);

            // Связь с кредитной линией
            builder.HasOne(x => x.CreditLine)
                .WithMany()
                .HasForeignKey("CreditLineId")
                .OnDelete(DeleteBehavior.Restrict);


            builder.ToTable("Loans");
        }
    }
}