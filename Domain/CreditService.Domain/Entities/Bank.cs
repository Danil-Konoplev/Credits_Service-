using CreditService.Domain.Base;
using CreditService.Domain.Exceptions;
using CreditService.ValueObjects;

namespace CreditService.Domain.Entities
{
    public class Bank : Entity<Guid>
    {
        private readonly List<CreditLine> _creditLines = [];

        public string Name { get; }

        public IReadOnlyList<CreditLine> CreditLines => _creditLines.AsReadOnly();

        protected Bank() : base(Guid.Empty) { }

        public Bank(string name) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullEntityException(nameof(name));

            Name = name;
        }

        public void AddCreditLine(CreditLine creditLine)
        {
            if (creditLine == null) throw new ArgumentNullEntityException(nameof(creditLine));
            _creditLines.Add(creditLine);
        }

      
        public void ApproveLoan(
            Loan loan,
            int paymentDayOfMonth,
            LoanAmount? approvedAmount = null,
            InterestRate? approvedRate = null,
            LoanTermMonths? approvedTermMonths = null)
        {
            if (loan == null) throw new ArgumentNullEntityException(nameof(loan));

            if (paymentDayOfMonth < 1 || paymentDayOfMonth > 28)
                throw new InvalidPaymentDayException(paymentDayOfMonth);

            loan.Approve(paymentDayOfMonth, approvedAmount, approvedRate, approvedTermMonths);
        }

        
        public void RejectLoan(Loan loan)
        {
            if (loan == null) throw new ArgumentNullEntityException(nameof(loan));

            loan.Reject();
        }
    }
}