# Nhánh 2 · Strategy | 1/3 · Tính phí giao hàng

[Mục lục học tập](README.md) / [SOLID](solid.md) / [Tiếp theo · Strategy trong .NET](dotnet.md)

**Strategy** là Behavioral Design Pattern đóng gói các cách thực hiện cùng một công việc sau một hợp đồng chung. Bên gọi chọn cách phù hợp, đối tượng đang xử lý ủy quyền công việc cho cách đã chọn.

![Giỏ 300.000 đ, 4 cách nhận hàng và tổng phải trả tương ứng](maps/shipping.svg)

## Nhìn từ phía khách hàng

Phép tính “tiền hàng cộng phí” giữ nguyên. Cách tính phí thay đổi. Nếu có hai lựa chọn hiếm khi đổi, `switch` có thể là đủ. Khi mỗi lựa chọn có điều kiện và test riêng, tách Strategy giúp đọc một quy tắc mà không phải hiểu tất cả quy tắc khác.

```csharp
// Trước khi tách, nơi báo giá biết mọi công thức.
decimal fee = method switch
{
    "standard" => subtotal >= 500_000m ? 0m : 20_000m,
    "express" => 40_000m,
    "pickup" => 0m,
    "sameDay" => 60_000m,
    _ => throw new ArgumentException("Cách nhận không hợp lệ.")
};
```

## Nhìn từ phía code

![UML Class Diagram — Checkout, IShippingFee và 4 cách tính phí](maps/strategy-shipping-uml.svg)

Mũi tên nét đứt, đầu tam giác rỗng biểu thị class triển khai interface (Realization). Checkout giữ tham chiếu đến một IShippingFee (Association).

| Vai trò | Trong bài | Nhiệm vụ |
| --- | --- | --- |
| Client | [Program.cs](lab/Demo/Program.cs) | Tạo đối tượng và chọn cách giao |
| Context | Checkout | Kiểm tra tiền hàng, gọi tính phí, kiểm tra phí và cộng tổng |
| Strategy | IShippingFee | Quy định cách gọi Calculate |
| Concrete Strategy | Standard, Express, Pickup, SameDay | Thực hiện từng công thức |

```csharp
var checkout = new Checkout(new Standard());
decimal total = checkout.Total(300_000m);
```

Đọc [Shipping.cs](lab/Demo/Shipping.cs) theo thứ tự gọi. `new Standard()` tạo đối tượng biết tính phí. `new Checkout(...)` nhận đối tượng đó qua interface. Đến `shipping.Calculate(subtotal)`, C# gọi implementation của Standard. Phí là 20.000 đ, kết quả là 320.000 đ. Hậu tố `m` biểu thị kiểu `decimal`, dấu `_` giúp đọc số.

Muốn giao nhanh, tạo `new Checkout(new Express())`. Trong mẫu này mỗi Checkout dùng một lựa chọn suốt vòng đời của nó. Logic chọn vẫn tồn tại ở Client. Demo chạy lần lượt bốn phương án, chưa có giao diện nhập lựa chọn.

## Sequence Diagram — luồng tính phí tại runtime

![Sequence Diagram — Program gọi Checkout.Total, Checkout gọi SameDay.Calculate và trả tổng tiền](maps/strategy-shipping-sequence.svg)

Ví dụ bắt đầu sau khi Client tạo `new Checkout(new SameDay())`. Checkout kiểm tra đầu vào, ủy quyền tính phí cho implementation của `IShippingFee`, kiểm tra khoản phí rồi cộng vào tiền hàng. Mũi tên nét đứt thể hiện giá trị trả về. Sơ đồ minh họa luồng thành công; các trường hợp lỗi được kiểm tra trong Unit Test bên dưới.

## Dùng unit test để phát hiện lỗi

Unit test kiểm tra một hành vi nhỏ với đầu vào và kết quả xác định. xUnit dùng `[Fact]` cho một trường hợp và `[Theory]` cho cùng một hành vi chạy nhiều bộ dữ liệu.

```csharp
[Fact]
public void Standard_is_free_exactly_at_threshold()
{
    var checkout = new Checkout(new Standard());      // Arrange
    decimal actual = checkout.Total(500_000m);       // Act
    Assert.Equal(500_000m, actual);                   // Assert
}
```

Arrange chuẩn bị đối tượng, Act chạy hành vi, Assert so sánh kết quả kỳ vọng với kết quả thật. Trong [ShippingTests.cs](lab/Tests/ShippingTests.cs), mỗi `InlineData` truyền một cặp tiền hàng và tổng mong đợi vào cùng method. Không viết lại công thức vào Assert vì có thể lặp lại chính lỗi cần tìm.

**Thử nghiệm trên bản cá nhân**

1. Chạy lệnh dưới đây và quan sát 4 trường hợp.
2. Trong `Standard.Calculate`, đổi `>=` thành `>`. Chạy lại và dự đoán dòng đỏ.
3. Đơn đúng 500.000 đ sẽ bị cộng thêm 20.000 đ. Test mong 500.000, kết quả lỗi là 520.000.
4. Sửa lại `>=` rồi chạy cả bộ test. Không giữ thay đổi cố ý gây lỗi.

```powershell
dotnet test docs/01-learning/lab/Tests --filter "FullyQualifiedName~Standard_waives_fee_from_threshold"
```

**Vì sao test có FixedFee?** Đây là stub trả số đã định trước. Truyền 15.000 đ để kiểm tra phép cộng riêng, truyền −1 để kiểm tra guard. Nếu stub đúng mà giao thường sai, hãy xem lại Standard trước khi sửa Checkout.

## Khi nào nên dừng?

Nếu chỉ thay một con số, một tham số có thể đủ. Nếu quy tắc là một biểu thức ngắn và không có trạng thái, C# còn cho phép truyền hàm bằng `Func<decimal, decimal>`. Strategy dạng class đáng cân nhắc khi cần tên nghiệp vụ rõ, nhiều điều kiện hoặc dependency riêng. Chi phí là thêm class và phải lần theo nơi chọn đối tượng.

Đọc thêm [Strategy · cấu trúc, lợi ích và giới hạn](https://refactoring.guru/design-patterns/strategy).

## Phần mở rộng — SameDay

Giao trong ngày có phí cố định 60.000 đ. Thêm class SameDay triển khai IShippingFee, giữ nguyên Checkout. Program chọn Strategy mới khi tạo Checkout.

| Tiền hàng | Tổng kỳ vọng |
| ---: | ---: |
| 0 | 60.000 |
| 300.000 | 360.000 |
| 500.000 | 560.000 |
| 600.000 | 660.000 |

Unit Test sử dụng Theory và InlineData cho 4 trường hợp này. [Code](lab/Demo/Shipping.cs) · [13 test](lab/Tests/ShippingTests.cs) · [Kết quả thực hành](practice-results.md)
