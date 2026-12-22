# Observer | Output 3 — Cảnh báo giá theo ngưỡng

[Mục lục học tập](README.md) / [Output 1](observer.md) / [Output 2](observer-dotnet.md)

## Đề bài nâng cao

Nhiều người theo dõi giá của cùng một sản phẩm, mỗi người có ngưỡng riêng. Chỉ thông báo khi giá từ trên ngưỡng giảm xuống bằng hoặc thấp hơn ngưỡng. Người dùng có thể ngừng theo dõi. Không kết nối sàn thương mại điện tử hoặc gửi thông báo thật.

### Quy tắc nghiệp vụ

- Giá và ngưỡng không âm, dùng decimal. Giá không đổi không phát event.
- Công thức cắt ngưỡng: Previous > threshold và Current <= threshold.
- Giá tiếp tục giảm dưới ngưỡng không báo lặp; tăng trở lại trên ngưỡng sẽ cho phép thông báo lần giảm sau.
- Đăng ký khi giá đã dưới ngưỡng không phát cảnh báo ngay. Hủy đăng ký bằng Dispose.
- Mỗi subscriber tự đánh giá ngưỡng; Publisher không biết các ngưỡng cụ thể.

Ví dụ người theo dõi đặt ngưỡng 100.000 đ, giá khởi đầu 120.000 đ:

| Giá mới | Thông báo? | Lý do |
| ---: | --- | --- |
| 100.001 | Không | Còn trên ngưỡng |
| 100.000 | Có | Vừa chạm ngưỡng |
| 90.000 | Không | Đã ở dưới ngưỡng |
| 110.000 | Không | Giá tăng vượt ngưỡng |
| 95.000 | Có | Cắt ngưỡng lần tiếp theo |

## Thiết kế

![PriceTracker phát PriceChanged; PriceAlert theo dõi ngưỡng và triển khai IDisposable](maps/observer-price-uml.svg)

- PriceTracker: kiểm tra giá, lưu trạng thái, phát event kèm Previous/Current.
- PriceAlert: đăng ký event, kiểm tra điều kiện, gọi delegate nhận thông báo, hủy đăng ký khi Dispose.
- PriceChangedEventArgs: mang thông tin giá trước và sau thay đổi.

## Code Sample

```csharp
var product = new PriceTracker(120_000m);
using var alert = new PriceAlert(
    product, 100_000m,
    price => Console.WriteLine($"Alert: {price} VND"));

product.ChangePrice(100_000m); // Alert: 100000 VND
product.ChangePrice(90_000m);  // Không báo lại
product.ChangePrice(110_000m); // Giá tăng vượt ngưỡng
product.ChangePrice(95_000m);  // Alert: 95000 VND
```

[Code: PriceAlerts.cs](lab/Demo/PriceAlerts.cs) · [Demo: Program.cs](lab/Demo/Program.cs)

## Kiểm thử

```csharp
[Theory]
[InlineData(100_001, 0)]
[InlineData(100_000, 1)]
[InlineData(99_999, 1)]
public void Notifies_only_at_or_below_threshold(int nextPrice, int expectedCount)
{
    var product = new PriceTracker(120_000m);
    var alerts = new List<decimal>();
    using var alert = new PriceAlert(product, 100_000m, alerts.Add);
    product.ChangePrice(nextPrice);
    Assert.Equal(expectedCount, alerts.Count);
}
```

[12 test: PriceAlertTests.cs](lab/Tests/PriceAlertTests.cs) gồm 3 dữ liệu biên, không báo lặp, cắt lại ngưỡng, nhiều subscriber, Dispose, đăng ký khi dưới ngưỡng, giá không hợp lệ, giá không đổi và dữ liệu event.

```powershell
dotnet test docs/01-learning/lab/Tests --filter "FullyQualifiedName~PriceAlertTests"
```

**Tự thực hành:** thêm một test cho ngưỡng 0, giá từ 1 xuống 0 rồi giữ 0. Viết test kỳ vọng chỉ báo một lần. Tiếp theo, kiểm tra hai subscriber có cùng ngưỡng có nhận thông báo độc lập không. Giải thích vì sao không thêm if cho từng subscriber vào PriceTracker.

**Giới hạn:** lab trong bộ nhớ, đồng bộ, không thread-safe, lỗi callback có thể truyền ra caller. Dispose giúp tránh đăng ký tồn tại không cần thiết. Không mô phỏng thông báo bền vững, retry, callback bất đồng bộ hoặc kết nối giá thật.

## Kết quả kiểm chứng

| Output | Test | Kết quả |
| --- | ---: | --- |
| Order Tracking | 7 | 7/7 |
| ObservableCollection | 4 | 4/4 |
| Price Alerts | 12 | 12/12 |
| Tổng Observer | 23 | 23/23 |
| Regression Strategy + Observer | 62 | 62/62 |

Kiểm thử bằng .NET 10 và xUnit. Kết quả trên xác nhận hành vi của lab tham khảo; bài tự thực hành và mentor review chưa ghi nhận.

## Câu hỏi review

1. Khi nào nên dùng Observer thay vì Strategy hoặc gọi trực tiếp method?
2. Tại sao việc Dispose hoặc Unsubscribe quan trọng?
3. Nếu một observer ném exception, các observer sau có được gọi không?
4. Vì sao không chỉ kiểm tra Current <= threshold?
5. Observer đồng bộ khác message queue ở điểm nào?

[Mục lục học tập](README.md)
