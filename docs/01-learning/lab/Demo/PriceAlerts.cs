namespace Workshop;

public sealed class PriceChangedEventArgs(decimal previous, decimal current) : EventArgs
{
    public decimal Previous { get; } = previous;
    public decimal Current { get; } = current;
}

public sealed class PriceTracker
{
    public PriceTracker(decimal initialPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialPrice);
        Price = initialPrice;
    }

    public decimal Price { get; private set; }
    public event EventHandler<PriceChangedEventArgs>? PriceChanged;

    public void ChangePrice(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        if (Price == price)
            return;

        decimal previous = Price;
        Price = price;
        PriceChanged?.Invoke(this, new PriceChangedEventArgs(previous, price));
    }
}

public sealed class PriceAlert : IDisposable
{
    private readonly PriceTracker _tracker;
    private readonly decimal _threshold;
    private readonly Action<decimal> _notify;
    private bool _disposed;

    public PriceAlert(PriceTracker tracker, decimal threshold, Action<decimal> notify)
    {
        ArgumentNullException.ThrowIfNull(tracker);
        ArgumentNullException.ThrowIfNull(notify);
        ArgumentOutOfRangeException.ThrowIfNegative(threshold);
        _tracker = tracker;
        _threshold = threshold;
        _notify = notify;
        _tracker.PriceChanged += OnPriceChanged;
    }

    private void OnPriceChanged(object? sender, PriceChangedEventArgs args)
    {
        if (!_disposed && args.Previous > _threshold && args.Current <= _threshold)
            _notify(args.Current);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _tracker.PriceChanged -= OnPriceChanged;
    }
}
