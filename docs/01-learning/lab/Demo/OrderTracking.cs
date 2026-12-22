namespace Workshop;

public enum OrderStatus
{
    Created,
    Shipping,
    Delivered
}

public interface IOrderObserver
{
    void Update(OrderStatus status);
}

public sealed class OrderTracker
{
    private readonly List<IOrderObserver> _observers = [];

    public OrderStatus Status { get; private set; } = OrderStatus.Created;

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IOrderObserver observer) => _observers.Remove(observer);

    public void ChangeStatus(OrderStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));
        if (Status == status)
            return;

        Status = status;
        foreach (var observer in _observers.ToArray())
            observer.Update(status);
    }
}

public sealed class EmailPreview(Action<string> write) : IOrderObserver
{
    public void Update(OrderStatus status) => write($"Email preview: {status}");
}

public sealed class TrackingScreen : IOrderObserver
{
    public OrderStatus? LastStatus { get; private set; }

    public void Update(OrderStatus status) => LastStatus = status;
}
