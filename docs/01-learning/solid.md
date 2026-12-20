# 05 • SOLID Principles
SOLID gồm năm nguyên tắc thiết kế hướng đối tượng. Chúng giúp xác định phần nào cần thay đổi độc lập và phần nào cần giữ hành vi ổn định. Cách áp dụng phụ thuộc vào vấn đề thực tế.

| Nguyên tắc | Ý nghĩa và ví dụ ServicePass | Lợi ích và chi phí |
| --- | --- | --- |
| S • Single Responsibility | Gom phần có cùng lý do thay đổi. Tách quy tắc tính tiền khỏi việc in biên nhận. | Sửa mẫu in ít tác động đến phép tính. Chia quá nhỏ làm khó theo dõi luồng. |
| O • Open/Closed | Khi có nhiều cách nhắc hạn, thêm quy tắc mới mà ít phải sửa luồng đang chạy. | Dễ mở rộng. Một quy tắc duy nhất có thể chỉ cần một hàm. |
| L • Liskov Substitution | Mọi lớp thay thế phải giữ cam kết của kiểu gốc. Nếu cam kết trả số dư theo VND, lớp tự đổi sang nghìn đồng sẽ làm sai bên gọi. | Thay thế an toàn. Cần mô tả cả đơn vị, lỗi và trường hợp biên. |
| I • Interface Segregation | Màn hình chỉ đọc số dư chỉ cần quyền đọc qua interface, không cần phụ thuộc thao tác ghi. | Giảm phụ thuộc. Quá nhiều interface nhỏ làm khó tìm đúng nơi sửa. |
| D • Dependency Inversion | Logic nghiệp vụ phụ thuộc vào hợp đồng đọc dữ liệu. Lớp dùng SQL thực hiện hợp đồng đó. | Có thể thay nguồn dữ liệu khi test. Tốn thêm lớp nếu chưa có nhu cầu thay thế. |

## Ví dụ C# về ISP và DIP
Cho hàm tính tiền nhận một nguồn chỉ có thao tác đọc. Khi kiểm thử, có thể cung cấp bản giả trả về 2 triệu mà không cần kết nối SQL Server.

```csharp
public interface IPaymentReader
{
    decimal TotalPaid(int serviceId);
}

public class BalanceQuery(IPaymentReader reader)
{
    public decimal Remaining(int id, decimal fee)
        => fee - reader.TotalPaid(id);
}
```

> Tự kiểm tra • Nếu đã có tổng phí và tổng đã trả ở đầu vào, hàm tính số dư có cần biết IPaymentReader không? Hãy thử giải thích khi nào chỉ cần truyền hai số.

## Nguồn tham khảo

Đối chiếu ngày 20/12/2026. Ví dụ và đề xuất cho ServicePass dùng dữ liệu giả lập.

- Robert C. Martin · [Solid Relevance](https://blog.cleancoder.com/uncle-bob/2020/10/18/Solid-Relevance.html)

*Code minh họa để đọc. Chưa thực thi trên .NET.*

---

[ServicePass](../../README.md) · [Mục lục bài đọc](../01-learning/overview.md) · [Tiếp theo · 10 Design Patterns](../01-learning/design-patterns.md)
