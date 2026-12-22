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

    [Fact]
    public void EvenFirst_sorts_even_numbers_before_odd()
    {
        // Arrange
        var numbers = new List<int> { 5, 2, 8, 3, 4, 7 };
        // Act
        numbers.Sort(Ordering.EvenFirst);
        // Assert
        Assert.Equal(new[] { 2, 4, 8, 3, 5, 7 }, numbers);
    }

    [Fact]
    public void EvenFirst_sorts_negatives_zero_and_duplicates_within_each_group()
    {
        var numbers = new List<int> { -1, 0, -4, 3, -3, 2, -3, 0 };
        numbers.Sort(Ordering.EvenFirst);
        Assert.Equal(new[] { -4, 0, 0, 2, -3, -3, -1, 3 }, numbers);
    }

    [Fact]
    public void EvenFirst_handles_extreme_values_within_each_group()
    {
        var numbers = new List<int> { int.MaxValue, 2, -3, int.MinValue };
        numbers.Sort(Ordering.EvenFirst);
        Assert.Equal(new[] { int.MinValue, 2, -3, int.MaxValue }, numbers);
    }

    [Fact]
    public void EvenFirst_keeps_empty_list_empty()
    {
        var numbers = new List<int>();
        numbers.Sort(Ordering.EvenFirst);
        Assert.Empty(numbers);
    }

    [Fact]
    public void EvenFirst_preserves_single_element()
    {
        var numbers = new List<int> { -1 };
        numbers.Sort(Ordering.EvenFirst);
        Assert.Equal(-1, Assert.Single(numbers));
    }
}
