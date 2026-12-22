using Workshop;

public class PriceAlertTests
{
    [Theory]
    [InlineData(100_001, 0)]
    [InlineData(100_000, 1)]
    [InlineData(99_999, 1)]
    public void Notifies_only_at_or_below_threshold(int nextPrice, int expectedCount)
    {
        var product = new PriceTracker(120_000m);
        var alerts = new List<decimal>();
        using var alert = new PriceAlert(product, 100_000m, alerts.Add);
        product.ChangePrice(nextPrice);
        Assert.Equal(expectedCount, alerts.Count);
    }

    [Fact]
    public void Staying_below_threshold_does_not_repeat_alert()
    {
        var product = new PriceTracker(120_000m);
        var alerts = new List<decimal>();
        using var alert = new PriceAlert(product, 100_000m, alerts.Add);
        product.ChangePrice(100_000m);
        product.ChangePrice(90_000m);
        product.ChangePrice(90_000m);
        Assert.Equal(100_000m, Assert.Single(alerts));
    }

    [Fact]
    public void Recrossing_threshold_after_price_recovers_notifies_again()
    {
        var product = new PriceTracker(120_000m);
        var alerts = new List<decimal>();
        using var alert = new PriceAlert(product, 100_000m, alerts.Add);
        product.ChangePrice(100_000m);
        product.ChangePrice(110_000m);
        product.ChangePrice(95_000m);
        Assert.Equal(new decimal[] { 100_000m, 95_000m }, alerts);
    }

    [Fact]
    public void Subscribers_use_independent_thresholds()
    {
        var product = new PriceTracker(120_000m);
        var first = new List<decimal>();
        var second = new List<decimal>();
        using var firstAlert = new PriceAlert(product, 100_000m, first.Add);
        using var secondAlert = new PriceAlert(product, 80_000m, second.Add);
        product.ChangePrice(95_000m);
        product.ChangePrice(80_000m);
        Assert.Equal(95_000m, Assert.Single(first));
        Assert.Equal(80_000m, Assert.Single(second));
    }

    [Fact]
    public void Disposed_alert_is_unsubscribed()
    {
        var product = new PriceTracker(120_000m);
        var alerts = new List<decimal>();
        using var alert = new PriceAlert(product, 100_000m, alerts.Add);
        alert.Dispose();
        alert.Dispose();
        product.ChangePrice(90_000m);
        Assert.Empty(alerts);
    }

    [Fact]
    public void Subscribing_below_threshold_does_not_notify_immediately()
    {
        var product = new PriceTracker(90_000m);
        var alerts = new List<decimal>();
        using var alert = new PriceAlert(product, 100_000m, alerts.Add);
        product.ChangePrice(80_000m);
        Assert.Empty(alerts);
    }

    [Fact]
    public void Invalid_price_is_rejected_without_notification()
    {
        var product = new PriceTracker(120_000m);
        var alerts = new List<decimal>();
        using var alert = new PriceAlert(product, 100_000m, alerts.Add);
        Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangePrice(-1m));
        Assert.Equal(120_000m, product.Price);
        Assert.Empty(alerts);
    }

    [Fact]
    public void Invalid_initial_price_and_threshold_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PriceTracker(-1m));
        var product = new PriceTracker(1m);
        Assert.Throws<ArgumentOutOfRangeException>(() => new PriceAlert(product, -1m, _ => { }));
    }

    [Fact]
    public void Unchanged_price_does_not_raise_event()
    {
        var product = new PriceTracker(120_000m);
        var calls = 0;
        product.PriceChanged += (_, _) => calls++;
        product.ChangePrice(120_000m);
        Assert.Equal(0, calls);
    }

    [Fact]
    public void Event_contains_previous_and_current_price()
    {
        var product = new PriceTracker(120_000m);
        PriceChangedEventArgs? received = null;
        product.PriceChanged += (_, args) => received = args;
        product.ChangePrice(90_000m);
        Assert.NotNull(received);
        Assert.Equal(120_000m, received.Previous);
        Assert.Equal(90_000m, received.Current);
    }
}
