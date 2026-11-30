namespace CreditService.Domain.Entities;

public class InvalidPaymentDayException(int day)
    : ArgumentException($"День платежа {day} некорректен. Допустимые значения: от 1 до 28.")
{
    public int Day => day;
}