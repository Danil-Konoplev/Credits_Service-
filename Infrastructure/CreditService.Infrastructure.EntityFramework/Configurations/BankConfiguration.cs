using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CreditService.Domain.Entities;

namespace CreditService.Infrastructure.EntityFramework.Configurations
{
    public class BankConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasMany(x => x.CreditLines)
                .WithOne(x => x.Bank)
                .HasForeignKey("BankId")
                .OnDelete(DeleteBehavior.Cascade);


            builder.ToTable("Banks");
        }
    }
}