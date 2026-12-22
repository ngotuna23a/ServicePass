using System.Collections.ObjectModel;
using Workshop;

foreach (IShippingFee method in new IShippingFee[] { new Standard(), new Express(), new Pickup(), new SameDay() })
    Console.WriteLine($"{method.GetType().Name}: {new Checkout(method).Total(300_000m)} VND");

var prices = new List<int> { 40, 0, 20 };
prices.Sort(Ordering.Ascending);
Console.WriteLine(string.Join(", ", prices));
prices.Sort(Ordering.Descending);
Console.WriteLine(string.Join(", ", prices));

var numbers = new List<int> { 5, 2, 8, 3, 4, 7 };
numbers.Sort(Ordering.EvenFirst);
Console.WriteLine(string.Join(", ", numbers));

Console.WriteLine($"VIP: {new Pricing(new Vip()).Payable(3_000_000m)} VND");
Console.WriteLine($"Student: {new Pricing(new Student()).Payable(1_000_000m)} VND");

Console.WriteLine("--- Observer: order tracking ---");
var tracker = new OrderTracker();
var email = new EmailPreview(Console.WriteLine);
var screen = new TrackingScreen();
tracker.Subscribe(email);
tracker.Subscribe(screen);
tracker.ChangeStatus(OrderStatus.Shipping);
Console.WriteLine($"Screen: {screen.LastStatus}");
tracker.Unsubscribe(email);
tracker.ChangeStatus(OrderStatus.Delivered);
Console.WriteLine($"Screen: {screen.LastStatus}");

Console.WriteLine("--- Observer: ObservableCollection ---");
var cart = new ObservableCollection<string>();
cart.CollectionChanged += (_, args) => Console.WriteLine($"Cart: {args.Action}");
cart.Add("Book");
cart.Remove("Book");

Console.WriteLine("--- Observer: price alerts ---");
var product = new PriceTracker(120_000m);
using var alert = new PriceAlert(product, 100_000m, price => Console.WriteLine($"Alert: {price} VND"));
product.ChangePrice(100_000m);
product.ChangePrice(90_000m);
product.ChangePrice(110_000m);
product.ChangePrice(95_000m);
