# Design Pattern 2 · Observer | Output 1 — Theo dõi đơn hàng

[Mục lục học tập](README.md) / [Strategy](strategy.md) / [Output 2 · Observer trong .NET](observer-dotnet.md)

## Định nghĩa và mục đích

Observer thuộc nhóm Behavioral Design Patterns. Một đối tượng phát thông báo (Publisher hoặc Subject) cho các đối tượng đang theo dõi (Observers hoặc Subscribers) khi trạng thái của nó thay đổi.

Ví dụ: khi đơn hàng chuyển sang **Shipping**, màn hình theo dõi cần cập nhật và hệ thống có thể thông báo cho khách. Nơi quản lý trạng thái không cần chứa logic hiển thị hoặc tạo nội dung email.

![Ví dụ đơn hàng chuyển trạng thái và thông báo đến hai observer](maps/observer-order.svg)

| Vai trò | Trong ví dụ |
| --- | --- |
| Subject / Publisher | OrderTracker: giữ trạng thái, quản lý đăng ký, gửi thông báo |
| Observer | IOrderObserver: hợp đồng nhận Update |
| Concrete Observer | EmailPreview, TrackingScreen: phản ứng độc lập |
| Client | Program: tạo và đăng ký các đối tượng |

## UML Class Diagram

![OrderTracker và các implementation của IOrderObserver](maps/observer-order-uml.svg)

Publisher phụ thuộc interface thay vì từng class cụ thể. Thêm một observer mới không yêu cầu sửa ChangeStatus nếu hợp đồng Update vẫn đáp ứng được nhu cầu. Quan hệ với Strategy: Strategy chọn một cách xử lý; Observer thông báo đến 0 hoặc nhiều đối tượng đang đăng ký.

## Code Sample

```csharp
var order = new OrderTracker();
var email = new EmailPreview(Console.WriteLine);
var screen = new TrackingScreen();

order.Subscribe(email);
order.Subscribe(screen);
order.ChangeStatus(OrderStatus.Shipping);
Console.WriteLine($"Screen: {screen.LastStatus}");

order.Unsubscribe(email);
order.ChangeStatus(OrderStatus.Delivered);
Console.WriteLine($"Screen: {screen.LastStatus}");
```

[Implementation: OrderTracking.cs](lab/Demo/OrderTracking.cs) · [Demo: Program.cs](lab/Demo/Program.cs)

Kết quả: email preview và screen đều nhận Shipping, chỉ screen nhận Delivered sau khi email hủy đăng ký. EmailPreview chỉ ghi ra nơi nhận dữ liệu đã cấu hình, không gửi email thật.

## Sequence Diagram

![Luồng OrderTracker gửi hai lần Update sau ChangeStatus](maps/observer-order-sequence.svg)

Đây là luồng đồng bộ. ChangeStatus kiểm tra đầu vào và bỏ qua trạng thái không đổi, sau đó cập nhật Status và gọi Update trên bản sao danh sách observer. Bản sao cho phép một observer hủy đăng ký trong callback mà không làm hỏng vòng lặp; thay đổi đăng ký ảnh hưởng lần thông báo tiếp theo. Không tự động gửi lại trạng thái khi đăng ký.

## Unit Test

```csharp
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
}
```

[7 test: OrderTrackingTests.cs](lab/Tests/OrderTrackingTests.cs) kiểm tra nhiều observer, hủy đăng ký, tránh đăng ký trùng, trạng thái không thay đổi, hủy đăng ký trong callback, giá trị enum sai và danh sách observer rỗng.

```powershell
dotnet test docs/01-learning/lab/Tests --filter "FullyQualifiedName~OrderTrackingTests"
```

**Tự thực hành:** tạo SmsPreview triển khai IOrderObserver; dùng danh sách message trong test thay vì gửi SMS thật. Thêm test chứng minh đăng ký nhận đúng trạng thái và hủy đăng ký không nhận trạng thái sau. Giữ nguyên OrderTracker.

## Ưu điểm, nhược điểm và giới hạn

- Ưu: giảm phụ thuộc vào các class xử lý thông báo; số observer có thể thay đổi tại runtime; test riêng từng phản ứng.
- Nhược: khó lần luồng khi nhiều callback; quên hủy đăng ký có thể giữ đối tượng sống lâu hơn dự kiến; lỗi hoặc callback chậm có thể ảnh hưởng publisher.
- Ví dụ này đơn luồng, đồng bộ, lỗi callback được truyền cho caller và có thể ngăn observer phía sau nhận thông báo. Không có retry, đảm bảo giao thông báo, kiểm tra luồng trạng thái nghiệp vụ hay xử lý reentrant. Không dùng thay hàng đợi message.
- Nếu chỉ cần gọi một handler ổn định và không cần đăng ký động, gọi method trực tiếp đơn giản hơn.

**Mẹo nhớ:** Strategy = chọn một cách làm; Observer = một thay đổi, nhiều người quan tâm.

[Tiếp theo · Output 2: Observer trong .NET](observer-dotnet.md)
