using Workshop;

public class ShippingTests
{
    [Theory]
    [InlineData(0, 20_000)]
    [InlineData(499_999, 519_999)]
    [InlineData(500_000, 500_000)]
    [InlineData(500_001, 500_001)]
    public void Standard_waives_fee_from_threshold(int subtotal, int expected)
    {
        var checkout = new Checkout(new Standard());
        decimal actual = checkout.Total(subtotal);
        Assert.Equal((decimal)expected, actual);
    }

    [Fact]
    public void Express_keeps_fee_above_threshold() =>
        Assert.Equal(640_000m, new Checkout(new Express()).Total(600_000m));

    [Fact]
    public void Pickup_adds_no_fee() =>
        Assert.Equal(300_000m, new Checkout(new Pickup()).Total(300_000m));

    [Theory]
    [InlineData(0, 60_000)]
    [InlineData(300_000, 360_000)]
    [InlineData(500_000, 560_000)]
    [InlineData(600_000, 660_000)]
    public void SameDay_adds_fixed_fee(int subtotal, int expected)
    {
        var checkout = new Checkout(new SameDay());
        decimal actual = checkout.Total(subtotal);
        Assert.Equal((decimal)expected, actual);
    }

    [Fact]
    public void Rejects_negative_subtotal() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Checkout(new Pickup()).Total(-1m));

    private sealed class FixedFee(decimal value) : IShippingFee
    {
        public decimal Calculate(decimal subtotal) => value;
    }

    [Fact]
    public void New_fee_works_without_changing_checkout() =>
        Assert.Equal(315_000m, new Checkout(new FixedFee(15_000m)).Total(300_000m));

    [Fact]
    public void Rejects_broken_fee_contract() =>
        Assert.Throws<InvalidOperationException>(() => new Checkout(new FixedFee(-1m)).Total(1m));
}
