using Workshop;

public class OrderingTests
{
    [Fact]
    public void Same_list_can_change_order()
    {
        var prices = new List<int> { 40, 0, 20, 20 };
        prices.Sort(Ordering.Ascending);
        Assert.Equal(new[] { 0, 20, 20, 40 }, prices);
        prices.Sort(Ordering.Descending);
        Assert.Equal(new[] { 40, 20, 20, 0 }, prices);
    }

    [Fact]
    public void Descending_handles_extreme_values() =>
        Assert.True(Ordering.Descending.Compare(int.MaxValue, int.MinValue) < 0);
}
