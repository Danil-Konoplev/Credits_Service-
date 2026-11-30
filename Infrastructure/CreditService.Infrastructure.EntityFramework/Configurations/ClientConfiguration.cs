using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CreditService.Domain.Entities;
using CreditService.ValueObjects;

namespace CreditService.Infrastructure.EntityFramework.Configurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            // FullName value object
            builder.Property(x => x.FullName)
                .IsRequired()
                .HasConversion(
                    fullName => fullName.Value,
                    value => new FullName(value));

            // PassportNumber value object
            builder.Property(x => x.PassportNumber)
                .IsRequired()
                .HasConversion(
                    passport => passport.Value,
                    value => new PassportNumber(value));

            builder.Property(x => x.BirthDate)
                .IsRequired()
                .HasConversion(
                    src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                    dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));

            builder.HasMany(x => x.Loans)
                .WithOne(x => x.Client)
                .HasForeignKey("ClientId")
                .OnDelete(DeleteBehavior.Restrict);


            builder.ToTable("Clients");
        }
    }
}