using Workshop;

public class DiscountTests
{
    [Fact]
    public void Same_basket_has_different_prices()
    {
        Assert.Equal(100_000m, new Pricing(new Regular()).Payable(100_000m));
        Assert.Equal(95_000m, new Pricing(new Silver()).Payable(100_000m));
        Assert.Equal(90_000m, new Pricing(new Gold()).Payable(100_000m));
        Assert.Equal(80_000m, new Pricing(new Vip()).Payable(100_000m));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2_499_995, 1_999_996)]
    [InlineData(2_500_000, 2_000_000)]
    [InlineData(2_500_005, 2_000_005)]
    [InlineData(3_000_000, 2_500_000)]
    public void Vip_caps_discount(int subtotal, int expected) =>
        Assert.Equal((decimal)expected, new Pricing(new Vip()).Payable(subtotal));

    [Fact]
    public void Rounds_half_dong_on_discount() =>
        Assert.Equal(4m, new Pricing(new Gold()).Payable(5m));

    [Fact]
    public void Rejects_negative_basket() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Pricing(new Regular()).Payable(-1m));

    [Fact]
    public void Rejects_fractional_dong() =>
        Assert.Throws<ArgumentException>(() => new Pricing(new Regular()).Payable(1.5m));

    private sealed class FixedDiscount(decimal value) : IDiscount
    {
        public decimal Amount(decimal subtotal) => value;
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Rejects_invalid_policy(int value) =>
        Assert.Throws<InvalidOperationException>(() => new Pricing(new FixedDiscount(value)).Payable(100m));
}
