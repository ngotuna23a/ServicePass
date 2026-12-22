# Observer | Output 2 — Ví dụ trong .NET

[Mục lục học tập](README.md) / [Output 1](observer.md) / [Output 3](observer-exercise.md)

## `ObservableCollection<T>`

`ObservableCollection<T>` là collection có sẵn trong .NET, hỗ trợ thông báo thay đổi thông qua event `CollectionChanged`. Khi thêm, xóa, thay thế, di chuyển hoặc reset collection, subscriber có thể phản ứng với thông tin tương ứng trong event args.

![Luồng thông báo CollectionChanged của ObservableCollection](maps/observer-dotnet.svg)

| Observer tự viết | Ví dụ trong .NET |
| --- | --- |
| OrderTracker | ObservableCollection&lt;T&gt; |
| Subscribe / Unsubscribe | += / -= |
| Update | NotifyCollectionChangedEventHandler |
| Dữ liệu truyền đến observer | NotifyCollectionChangedEventArgs |

```csharp
using System.Collections.ObjectModel;
using System.Collections.Specialized;

var cart = new ObservableCollection<string>();

NotifyCollectionChangedEventHandler handler =
    (_, args) => Console.WriteLine(args.Action);

cart.CollectionChanged += handler;
cart.Add("Book");     // Add
cart.Remove("Book");  // Remove
cart.CollectionChanged -= handler;
cart.Add("Pen");      // Không còn thông báo cho handler
```

Event là cơ chế thực hiện Observer thường gặp trong C#: publisher phát event, các subscriber đăng ký delegate. Subscriber không cần implement interface riêng trong ví dụ này. Giữ tham chiếu handler nếu cần hủy đăng ký; tạo lambda mới không nhất thiết hủy được handler cũ. Sự thay đổi thuộc tính bên trong một item không đồng nghĩa với thay đổi collection.

## Unit Test

```csharp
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
```

[4 test: CollectionObserverTests.cs](lab/Tests/CollectionObserverTests.cs): Add/Remove và dữ liệu item, hủy đăng ký, Replace, Reset.

```powershell
dotnet test docs/01-learning/lab/Tests --filter "FullyQualifiedName~CollectionObserverTests"
```

**Tự thực hành:** tạo hai handler độc lập, một handler cập nhật số lượng trong giỏ, một handler ghi lịch sử Action. Hủy handler ghi lịch sử và dự đoán kết quả khi thêm item tiếp theo.

Nguồn: [Microsoft Learn — ObservableCollection](https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-collections-objectmodel-observablecollection%7Bt%7D) · [CollectionChanged event](https://learn.microsoft.com/en-us/dotnet/api/system.collections.objectmodel.observablecollection-1.collectionchanged?view=net-10.0).

[Tiếp theo · Output 3: Cảnh báo giá](observer-exercise.md)
