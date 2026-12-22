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

    [Theory]
    [InlineData(199_999, 199_999)]
    [InlineData(200_000, 176_000)]
    [InlineData(200_001, 176_001)]
    [InlineData(500_000, 440_000)]
    [InlineData(1_000_000, 920_000)]
    public void Student_applies_discount_correctly(int subtotal, int expected)
    {
        var pricing = new Pricing(new Student());
        decimal actual = pricing.Payable(subtotal);
        Assert.Equal((decimal)expected, actual);
    }

    public static TheoryData<decimal, decimal> StudentCapCases => new()
    {
        { 666_666m, 79_999.92m },
        { 666_667m, 80_000m },
        { 666_668m, 80_000m }
    };

    [Theory]
    [MemberData(nameof(StudentCapCases))]
    public void Student_caps_discount_before_rounding(decimal subtotal, decimal expected) =>
        Assert.Equal(expected, new Student().Amount(subtotal));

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
