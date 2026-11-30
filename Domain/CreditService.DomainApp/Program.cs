using CreditService.Domain;
using CreditService.Domain.Entities;
using CreditService.ValueObjects;

namespace CreditService.DomainApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var bank = new Bank("Сбербанк");
            var creditLine = new CreditLine(
                bank,
                "Потребительский кредит",
                minAmount: new LoanAmount(50_000m),
                maxAmount: new LoanAmount(1_000_000m),
                minInterestRate: new InterestRate(10.0m),
                maxInterestRate: new InterestRate(25.0m),
                minTermMonths: new LoanTermMonths(6),
                maxTermMonths: new LoanTermMonths(60));
            bank.AddCreditLine(creditLine);

            Console.WriteLine($"Банк: {bank.Name}");
            Console.WriteLine($"Кредитная линейка: {creditLine.Name}");

            
            var fullName = new FullName("Иванов Иван Иванович");
            var passport = new PassportNumber("1234 567890");
            var birthDate = new DateTime(1990, 5, 15);
            var client = new Client(fullName, passport, birthDate);

            Console.WriteLine($"\nКлиент создан: {client.FullName}, паспорт: {client.PassportNumber}");

            
            var requestedAmount = new LoanAmount(500_000m);
            var requestedTerm = new LoanTermMonths(36);
            var loan = client.ApplyForLoan(creditLine, requestedAmount, requestedTerm);

            Console.WriteLine($"Заявка подана. Статус: {loan.Status}, " +
                              $"запрошено: {loan.RequestedAmount} руб., срок: {loan.RequestedTermMonths} мес.");

            
            var approvedAmount = new LoanAmount(400_000m);
            var approvedRate = new InterestRate(15.0m);
            var approvedTerm = new LoanTermMonths(24);
            bank.ApproveLoan(loan, paymentDayOfMonth: 10, approvedAmount, approvedRate, approvedTerm);

            Console.WriteLine($"Заявка одобрена банком. Статус: {loan.Status}");
            Console.WriteLine($"  Одобренная сумма: {loan.ApprovedAmount} руб. " +
                              $"(запрошено: {loan.RequestedAmount})");
            Console.WriteLine($"  Ставка: {loan.ApprovedRate}%");
            Console.WriteLine($"  Срок: {loan.ApprovedTermMonths} мес. " +
                              $"(запрошено: {loan.RequestedTermMonths})");
            Console.WriteLine($"  День ежемесячного платежа: {loan.PaymentDayOfMonth}-е число");

            
            loan.Activate();
            Console.WriteLine($"\nКредит активирован. Статус: {loan.Status}");
        }
    }
}