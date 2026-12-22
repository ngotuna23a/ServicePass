using Workshop;

public class OrderTrackingTests
{
    [Fact]
    public void Broadcasts_to_both_observers()
    {
        var tracker = new OrderTracker();
        var messages = new List<string>();
        var screen = new TrackingScreen();
        tracker.Subscribe(new EmailPreview(messages.Add));
        tracker.Subscribe(screen);

        tracker.ChangeStatus(OrderStatus.Shipping);

        Assert.Equal("Email preview: Shipping", Assert.Single(messages));
        Assert.Equal(OrderStatus.Shipping, screen.LastStatus);
        Assert.Equal(OrderStatus.Shipping, tracker.Status);
    }

    [Fact]
    public void Unsubscribed_observer_receives_no_further_updates()
    {
        var tracker = new OrderTracker();
        var screen = new TrackingScreen();
        tracker.Subscribe(screen);
        tracker.ChangeStatus(OrderStatus.Shipping);
        tracker.Unsubscribe(screen);
        tracker.ChangeStatus(OrderStatus.Delivered);

        Assert.Equal(OrderStatus.Shipping, screen.LastStatus);
        Assert.Equal(OrderStatus.Delivered, tracker.Status);
    }

    [Fact]
    public void Duplicate_subscription_does_not_duplicate_notification()
    {
        var tracker = new OrderTracker();
        var messages = new List<string>();
        var email = new EmailPreview(messages.Add);
        tracker.Subscribe(email);
        tracker.Subscribe(email);
        tracker.ChangeStatus(OrderStatus.Shipping);
        Assert.Single(messages);
    }

    [Fact]
    public void Unchanged_status_does_not_notify()
    {
        var tracker = new OrderTracker();
        var screen = new TrackingScreen();
        tracker.Subscribe(screen);
        tracker.ChangeStatus(OrderStatus.Created);
        Assert.Null(screen.LastStatus);
    }

    [Fact]
    public void Self_unsubscription_does_not_interrupt_later_observers()
    {
        var tracker = new OrderTracker();
        var count = 0;
        var observer = new CallbackObserver();
        observer.Callback = () => { count++; tracker.Unsubscribe(observer); };
        var screen = new TrackingScreen();
        tracker.Subscribe(observer);
        tracker.Subscribe(screen);
        tracker.ChangeStatus(OrderStatus.Shipping);
        tracker.ChangeStatus(OrderStatus.Delivered);
        Assert.Equal(1, count);
        Assert.Equal(OrderStatus.Delivered, screen.LastStatus);
    }

    [Fact]
    public void Rejects_invalid_status_without_changing_state()
    {
        var tracker = new OrderTracker();
        var screen = new TrackingScreen();
        tracker.Subscribe(screen);
        Assert.Throws<ArgumentOutOfRangeException>(() => tracker.ChangeStatus((OrderStatus)999));
        Assert.Equal(OrderStatus.Created, tracker.Status);
        Assert.Null(screen.LastStatus);
    }

    [Fact]
    public void Can_update_without_observers()
    {
        var tracker = new OrderTracker();
        tracker.ChangeStatus(OrderStatus.Delivered);
        Assert.Equal(OrderStatus.Delivered, tracker.Status);
    }

    private sealed class CallbackObserver : IOrderObserver
    {
        public Action Callback { get; set; } = () => { };
        public void Update(OrderStatus status) => Callback();
    }
}
