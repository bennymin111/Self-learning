namespace Oms.Domain.ValueObjects;

public sealed record Money(decimal Amount, string Currency)
{
    public static Money operator +(Money left, Money right)
    {
        if (!string.Equals(left.Currency, right.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Cannot add Money with different currencies: '{left.Currency}' and '{right.Currency}'.");
        }

        return new Money(left.Amount + right.Amount, left.Currency);
    }

    public override string ToString() => $"{Amount:N2} {Currency}";
}
