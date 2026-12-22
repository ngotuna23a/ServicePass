namespace Workshop;

public static class Ordering
{
    public static IComparer<int> Ascending { get; } = Comparer<int>.Default;
    public static IComparer<int> Descending { get; } =
        Comparer<int>.Create((a, b) => b.CompareTo(a));

    public static IComparer<int> EvenFirst { get; } =
        Comparer<int>.Create((a, b) =>
        {
            int parityOrder = (a % 2 != 0).CompareTo(b % 2 != 0);
            return parityOrder == 0 ? a.CompareTo(b) : parityOrder;
        });
}
