# Nhánh 1 · SOLID qua một lần sửa code

[Mục lục học tập](README.md) / [Top-down](top-down.md) / [Tiếp theo · Strategy](strategy.md)

SOLID gồm 5 nguyên tắc giúp ta dự đoán thay đổi sẽ lan tới đâu. Thử đọc đoạn C# minh họa này và tìm ba yêu cầu khiến bạn phải mở cùng một method.

```csharp
decimal Quote(decimal subtotal, string method)
{
    decimal fee = method == "express" ? 40_000m
                : method == "pickup" ? 0m
                : subtotal >= 500_000m ? 0m : 20_000m;
    Console.WriteLine($"Phải trả {subtotal + fee} đ");
    return subtotal + fee;
}
```

Đổi định dạng hóa đơn, đổi ngưỡng miễn phí, thêm giao hỏa tốc đều chạm `Quote`. Gõ sai `"express"` còn bị tính như giao thường. Hãy tách từng vấn đề. Các đoạn dưới là ví dụ rút gọn. [Shipping.cs](lab/Demo/Shipping.cs) chứa phiên bản chạy được.

## S · Single Responsibility Principle

**Ai yêu cầu thay đổi này?** Gom những việc thay đổi cùng một lý do. Tách những việc do các bên khác nhau quyết định.

Ban vận hành đổi giá giao. Người thiết kế hóa đơn đổi cách hiển thị. Nếu cả hai sửa `Quote`, một thay đổi văn bản buộc ta kiểm tra lại logic giá. Sau khi tách, class tính tiền trả về số, nơi hiển thị tự định dạng.

```csharp
decimal total = checkout.Total(300_000m);
Console.WriteLine($"Phải trả {total:N0} đ");
```

Thử xóa dòng in. Test tính tiền phải vẫn chạy. Một class có thể chứa nhiều method cùng phục vụ tính giá. Đếm số method không giúp xác định SRP.

## O · Open/Closed Principle

**Thêm biến thể có buộc sửa logic ổn định?** Chọn trục thay đổi thường gặp để có thể mở rộng hành vi mà giữ nguyên phần đã kiểm chứng.

Trước đây mỗi cách giao thêm một nhánh vào `Quote`. Giờ tạo một implementation mới.

```csharp
public sealed class SameDay : IShippingFee
{
    public decimal Calculate(decimal subtotal) => 60_000m;
}
```

Nơi chọn cách giao cần biết `SameDay`. Phép cộng trong `Checkout.Total` vẫn giữ nguyên. Test kiểm chứng là đơn 300.000 đ thành 360.000 đ, và toàn bộ test cũ vẫn qua. Nếu chỉ có một công thức ít thay đổi, một hàm đơn giản có thể rẻ hơn cả hệ thống class.

## L · Liskov Substitution Principle

**Đổi implementation thì lời hứa nào phải giữ?** Mọi kiểu triển khai phải dùng được ở nơi chấp nhận kiểu gốc mà vẫn giữ đúng hành vi đã cam kết.

Hợp đồng `IShippingFee` trong bài nhận tiền hàng không âm, bao gồm 0. Trả về phí không âm theo đơn vị đồng, không sửa đơn hàng. Mỗi cách giao có thể trả về số tiền khác nhau.

```csharp
// Vi phạm vì từ chối đầu vào 0 vốn hợp lệ.
public decimal Calculate(decimal subtotal) =>
    subtotal == 0 ? throw new ArgumentException() : 20_000m;

// Một chính sách phí cố định chấp nhận cả 0.
public decimal Calculate(decimal subtotal) => 20_000m;
```

Một implementation trả phí −1 cũng vi phạm vì làm yếu cam kết đầu ra. `Checkout` phát hiện lỗi đó bằng guard. Guard giúp phát hiện lỗi, còn implementation vẫn phải được sửa. Hãy thử cùng đầu vào 0 cho từng cách nhận và kiểm tra kết quả theo hợp đồng chung.

## I · Interface Segregation Principle

**Bên gọi thực sự cần gì?** Tránh buộc bên gọi phụ thuộc vào thao tác nó không dùng.

```csharp
// Trước: điểm nhận tại quầy phải giả vờ hỗ trợ in vận đơn.
interface ICarrier
{
    decimal Calculate(decimal subtotal);
    void PrintLabel();
}

// Sau: Checkout chỉ nhận phần tính phí.
interface IShippingFee { decimal Calculate(decimal subtotal); }
interface ILabelPrinter { void PrintLabel(); }
```

`Pickup` chỉ triển khai `IShippingFee`. Không cần tạo `PrintLabel` rỗng hoặc ném `NotSupportedException`. Nếu hiện chưa có yêu cầu in, có thể bỏ luôn `ILabelPrinter` như trong lab.

**Phân biệt S và I.** S hỏi vì sao một module phải sửa. I hỏi một client phải biết bao nhiêu thao tác để làm việc của nó.

## D · Dependency Inversion Principle

**Quy tắc cấp cao đang phụ thuộc vào chi tiết nào?** Cả phần tính tổng và phần tính phí cùng dựa vào một hợp đồng do nhu cầu tính tổng xác định.

```csharp
// Trước: Checkout tự chọn giao nhanh.
var shipping = new Express();

// Sau: nơi khởi tạo chọn, Checkout chỉ biết IShippingFee.
var checkout = new Checkout(new Express());
```

Trong `Checkout(IShippingFee shipping)`, tham số ở tên class là cú pháp primary constructor. Đưa đối tượng từ ngoài vào là Constructor Injection. DIP là hướng phụ thuộc trong thiết kế. Truyền thẳng kiểu `Express` vào constructor vẫn là injection nhưng chưa tách khỏi loại giao cụ thể. Bài này không cần DI container.

**Phân biệt O và D.** O nhìn vào phần phải sửa khi thêm cách giao. D nhìn vào kiểu mà code tính tổng phải biết khi biên dịch.

## Kiểm tra khả năng giải thích

| Tình huống | Hãy đoán trước | Đối chiếu |
| --- | --- | --- |
| Đổi màu hóa đơn phải sửa công thức | Trách nhiệm nào bị trộn? | S · tính tiền và trình bày |
| Cứ thêm cách giao lại sửa phép cộng | Phần ổn định nào bị chạm? | O · Checkout |
| Tự lấy hàng ném lỗi với giỏ 0 đ | Đầu vào nào bị thu hẹp? | L · giỏ 0 hợp lệ |
| Tự lấy hàng buộc phải in vận đơn | Ai cần phương thức này? | I · tách bên in |
| Checkout chỉ nhận Express | Có thể truyền Pickup không? | D · đổi sang hợp đồng tính phí |

Thử giải thích vì sao một thay đổi có thể liên quan nhiều nguyên tắc. Ví dụ, tách `IShippingFee` vừa giúp đổi cách giao vừa giảm phụ thuộc. Chỉ có interface vẫn chưa bảo đảm các cách giao giữ đúng hợp đồng.

Đọc thêm [Microsoft · Các nguyên tắc thiết kế ứng dụng](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles) và [Robert C. Martin · Lý do thay đổi](https://blog.cleancoder.com/uncle-bob/2014/05/08/SingleReponsibilityPrinciple.html).
