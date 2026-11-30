using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CreditService.Domain.Entities;
using CreditService.ValueObjects;

namespace CreditService.Infrastructure.EntityFramework.Configurations
{
    public class CreditLineConfiguration : IEntityTypeConfiguration<CreditLine>
    {
        public void Configure(EntityTypeBuilder<CreditLine> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(300);

            // LoanAmount value objects
            builder.Property(x => x.MinAmount)
                .IsRequired()
                .HasConversion(
                    amount => amount.Value,
                    value => new LoanAmount(value));

            builder.Property(x => x.MaxAmount)
                .IsRequired()
                .HasConversion(
                    amount => amount.Value,
                    value => new LoanAmount(value));

            // InterestRate value objects
            builder.Property(x => x.MinInterestRate)
                .IsRequired()
                .HasConversion(
                    rate => rate.Value,
                    value => new InterestRate(value));

            builder.Property(x => x.MaxInterestRate)
                .IsRequired()
                .HasConversion(
                    rate => rate.Value,
                    value => new InterestRate(value));

            // LoanTermMonths value objects
            builder.Property(x => x.MinTermMonths)
                .IsRequired()
                .HasConversion(
                    term => term.Value,
                    value => new LoanTermMonths(value));

            builder.Property(x => x.MaxTermMonths)
                .IsRequired()
                .HasConversion(
                    term => term.Value,
                    value => new LoanTermMonths(value));

            // Relationship to Bank (shadow FK property)
            builder.HasOne(x => x.Bank)
                .WithMany(x => x.CreditLines)
                .HasForeignKey("BankId")
                .OnDelete(DeleteBehavior.Cascade);


            builder.ToTable("CreditLines");
        }
    }
}