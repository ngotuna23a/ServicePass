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
