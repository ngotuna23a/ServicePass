namespace Workshop;

public static class Ordering
{
    public static IComparer<int> Ascending { get; } = Comparer<int>.Default;
    public static IComparer<int> Descending { get; } =
        Comparer<int>.Create((a, b) => b.CompareTo(a));
}
