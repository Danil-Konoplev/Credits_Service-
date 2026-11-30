using CreditService.Domain.Base;
using CreditService.Domain.Exceptions;
using CreditService.ValueObjects;

namespace CreditService.Domain.Entities
{
    public class Loan : Entity<Guid>
    {
        public Client Client { get; } = default!;

       
        public CreditLine CreditLine { get; } = default!;

        
        public LoanAmount RequestedAmount { get; } = default!;

       
        public LoanAmount? ApprovedAmount { get; private set; }

        
        public InterestRate? ApprovedRate { get; private set; }

        
        public LoanTermMonths? ApprovedTermMonths { get; private set; }

       
        public LoanTermMonths RequestedTermMonths { get; } = default!;

        public LoanStatus Status { get; private set; }

        public DateTime ApplicationDate { get; }

        public DateTime? ApprovalDate { get; private set; }

        
        public int? PaymentDayOfMonth { get; private set; }

        protected Loan() : base(Guid.Empty) { }

        public Loan(Client client, CreditLine creditLine, LoanAmount requestedAmount,
                    LoanTermMonths requestedTermMonths, DateTime applicationDate)
            : this(Guid.NewGuid(), client, creditLine, requestedAmount, requestedTermMonths, applicationDate) { }

        protected Loan(Guid id, Client client, CreditLine creditLine,
                       LoanAmount requestedAmount, LoanTermMonths requestedTermMonths,
                       DateTime applicationDate,
                       LoanStatus status = LoanStatus.Pending,
                       DateTime? approvalDate = null,
                       int? paymentDayOfMonth = null,
                       LoanAmount? approvedAmount = null,
                       InterestRate? approvedRate = null,
                       LoanTermMonths? approvedTermMonths = null)
            : base(id)
        {
            Client = client ?? throw new ArgumentNullValueException(nameof(client));
            CreditLine = creditLine ?? throw new ArgumentNullEntityException(nameof(creditLine));
            RequestedAmount = requestedAmount ?? throw new ArgumentNullValueException(nameof(requestedAmount));
            RequestedTermMonths = requestedTermMonths ?? throw new ArgumentNullValueException(nameof(requestedTermMonths));

            if (approvalDate is not null && approvalDate < applicationDate)
                throw new InvalidLoanDateException(this, approvalDate.Value);

            ApplicationDate = applicationDate;
            ApprovalDate = approvalDate;
            PaymentDayOfMonth = paymentDayOfMonth;
            ApprovedAmount = approvedAmount;
            ApprovedRate = approvedRate;
            ApprovedTermMonths = approvedTermMonths;
            Status = status;
        }

       
        internal void Approve(
            int paymentDayOfMonth,
            LoanAmount? approvedAmount = null,
            InterestRate? approvedRate = null,
            LoanTermMonths? approvedTermMonths = null)
        {
            if (Status != LoanStatus.Pending)
                throw new InvalidLoanStatusTransitionException(this, Status, LoanStatus.Approved);

            Status = LoanStatus.Approved;
            ApprovalDate = DateTime.UtcNow;
            PaymentDayOfMonth = paymentDayOfMonth;
            ApprovedAmount = approvedAmount ?? RequestedAmount;
            ApprovedRate = approvedRate ?? CreditLine.MinInterestRate;
            ApprovedTermMonths = approvedTermMonths ?? RequestedTermMonths;
        }

        
        internal void Reject()
        {
            if (Status != LoanStatus.Pending)
                throw new InvalidLoanStatusTransitionException(this, Status, LoanStatus.Rejected);

            Status = LoanStatus.Rejected;
        }

        public void Activate()
        {
            if (Status != LoanStatus.Approved)
                throw new InvalidLoanStatusTransitionException(this, Status, LoanStatus.Active);

            Status = LoanStatus.Active;
        }
    }
}