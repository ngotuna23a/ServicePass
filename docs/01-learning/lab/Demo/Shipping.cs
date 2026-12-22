namespace Workshop;

public interface IShippingFee
{
    decimal Calculate(decimal subtotal);
}

public sealed class Standard : IShippingFee
{
    public decimal Calculate(decimal subtotal) => subtotal >= 500_000m ? 0m : 20_000m;
}

public sealed class Express : IShippingFee
{
    public decimal Calculate(decimal subtotal) => 40_000m;
}

public sealed class Pickup : IShippingFee
{
    public decimal Calculate(decimal subtotal) => 0m;
}

public sealed class SameDay : IShippingFee
{
    public decimal Calculate(decimal subtotal) => 60_000m;
}

public sealed class Checkout(IShippingFee shipping)
{
    public decimal Total(decimal subtotal)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subtotal);
        decimal fee = shipping.Calculate(subtotal);
        if (fee < 0)
            throw new InvalidOperationException("Phí vận chuyển không được âm.");
        return subtotal + fee;
    }
}
