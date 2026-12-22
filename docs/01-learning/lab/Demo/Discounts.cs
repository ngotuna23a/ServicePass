namespace Workshop;

public interface IDiscount
{
    // Raw discount before rounding, for a non-negative subtotal.
    decimal Amount(decimal subtotal);
}

public sealed class Regular : IDiscount
{
    public decimal Amount(decimal subtotal) => 0m;
}

public sealed class Silver : IDiscount
{
    public decimal Amount(decimal subtotal) => subtotal * 0.05m;
}

public sealed class Gold : IDiscount
{
    public decimal Amount(decimal subtotal) => subtotal * 0.10m;
}

public sealed class Vip : IDiscount
{
    public decimal Amount(decimal subtotal) => Math.Min(500_000m, subtotal * 0.20m);
}

public sealed class Pricing(IDiscount discount)
{
    public decimal Payable(decimal subtotal)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subtotal);
        if (subtotal != decimal.Truncate(subtotal))
            throw new ArgumentException("Giá phải là số nguyên đồng.", nameof(subtotal));

        decimal amount = discount.Amount(subtotal);
        if (amount < 0 || amount > subtotal)
            throw new InvalidOperationException("Khoản giảm nằm ngoài giới hạn.");

        return subtotal - decimal.Round(amount, 0, MidpointRounding.AwayFromZero);
    }
}
