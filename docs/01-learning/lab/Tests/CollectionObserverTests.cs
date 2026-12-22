using System.Collections.ObjectModel;
using System.Collections.Specialized;

public class CollectionObserverTests
{
    [Fact]
    public void Add_and_remove_notify_with_expected_item()
    {
        var cart = new ObservableCollection<string>();
        var events = new List<NotifyCollectionChangedEventArgs>();
        cart.CollectionChanged += (_, args) => events.Add(args);
        cart.Add("Book");
        cart.Remove("Book");

        Assert.Equal(2, events.Count);
        Assert.Equal(NotifyCollectionChangedAction.Add, events[0].Action);
        Assert.Equal("Book", events[0].NewItems![0]);
        Assert.Equal(NotifyCollectionChangedAction.Remove, events[1].Action);
        Assert.Equal("Book", events[1].OldItems![0]);
    }

    [Fact]
    public void Remove_handler_stops_notifications()
    {
        var cart = new ObservableCollection<string>();
        var calls = 0;
        NotifyCollectionChangedEventHandler handler = (_, _) => calls++;
        cart.CollectionChanged += handler;
        cart.Add("Book");
        cart.CollectionChanged -= handler;
        cart.Add("Pen");
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Replacing_item_reports_old_and_new_values()
    {
        var cart = new ObservableCollection<string> { "Book" };
        NotifyCollectionChangedEventArgs? change = null;
        cart.CollectionChanged += (_, args) => change = args;
        cart[0] = "Pen";

        Assert.NotNull(change);
        Assert.Equal(NotifyCollectionChangedAction.Replace, change.Action);
        Assert.Equal("Book", change.OldItems![0]);
        Assert.Equal("Pen", change.NewItems![0]);
    }

    [Fact]
    public void Clear_reports_reset()
    {
        var cart = new ObservableCollection<string> { "Book" };
        NotifyCollectionChangedAction? action = null;
        cart.CollectionChanged += (_, args) => action = args.Action;
        cart.Clear();
        Assert.Equal(NotifyCollectionChangedAction.Reset, action);
        Assert.Empty(cart);
    }
}
