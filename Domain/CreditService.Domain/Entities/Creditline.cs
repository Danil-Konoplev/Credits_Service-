using CreditService.Domain.Base;
using CreditService.Domain.Exceptions;
using CreditService.ValueObjects;

namespace CreditService.Domain.Entities
{
   
    public class CreditLine : Entity<Guid>
    {
        public Bank Bank { get; } = default!;

        public string Name { get; }

        public LoanAmount MinAmount { get; }

        public LoanAmount MaxAmount { get; }

        public InterestRate MinInterestRate { get; }

        public InterestRate MaxInterestRate { get; }

        public LoanTermMonths MinTermMonths { get; }

        public LoanTermMonths MaxTermMonths { get; }

        protected CreditLine() : base(Guid.Empty)
        {
            Name = string.Empty;
        }

        public CreditLine(
            Bank bank,
            string name,
            LoanAmount minAmount,
            LoanAmount maxAmount,
            InterestRate minInterestRate,
            InterestRate maxInterestRate,
            LoanTermMonths minTermMonths,
            LoanTermMonths maxTermMonths)
            : base(Guid.NewGuid())
        {
            Bank = bank ?? throw new ArgumentNullEntityException(nameof(bank));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullEntityException(nameof(name));

            Name = name;
            MinAmount = minAmount ?? throw new ArgumentNullEntityException(nameof(minAmount));
            MaxAmount = maxAmount ?? throw new ArgumentNullEntityException(nameof(maxAmount));
            MinInterestRate = minInterestRate ?? throw new ArgumentNullEntityException(nameof(minInterestRate));
            MaxInterestRate = maxInterestRate ?? throw new ArgumentNullEntityException(nameof(maxInterestRate));
            MinTermMonths = minTermMonths ?? throw new ArgumentNullEntityException(nameof(minTermMonths));
            MaxTermMonths = maxTermMonths ?? throw new ArgumentNullEntityException(nameof(maxTermMonths));
        }
    }
}