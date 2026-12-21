# 05 • SOLID Principles
SOLID gồm 5 nguyên tắc thiết kế hướng đối tượng. Chúng giúp quản lý sự phụ thuộc giữa các thành phần khi yêu cầu thay đổi.

| Nguyên tắc | Ý nghĩa và ví dụ | Lợi ích và giới hạn |
| --- | --- | --- |
| S • Single Responsibility | Gom những gì thay đổi vì cùng một lý do. Tách tính điểm khỏi định dạng phiếu điểm. | Đổi mẫu phiếu ít ảnh hưởng cách tính. Chia nhỏ quá mức làm luồng khó đọc. |
| O • Open/Closed | Cho phép mở rộng hành vi qua điểm thay thế ổn định. Thêm bộ xuất PDF bên cạnh CSV. | Giảm sửa luồng cũ. Tạo điểm mở rộng khi chỉ có một định dạng có thể là quá sớm. |
| L • Liskov Substitution | Kiểu con phải giữ cam kết hành vi của kiểu gốc. Bộ đọc chỉ cho phép đọc không thể thay thế bộ lưu hứa hỗ trợ cả ghi. | Thay thế an toàn. Cần mô tả rõ đầu vào, đầu ra và cách báo lỗi. |
| I • Interface Segregation | Mỗi bên chỉ phụ thuộc thao tác mình cần. Màn hình xem điểm chỉ cần đọc. | Giảm phụ thuộc thừa. Quá nhiều interface nhỏ gây khó tìm. |
| D • Dependency Inversion | Quy tắc cấp cao và chi tiết triển khai cùng phụ thuộc vào hợp đồng trừu tượng. Lớp tra điểm chỉ biết IScoreReader. | Dễ thay nguồn dữ liệu. Tốn thêm lớp khi bài toán rất nhỏ. |

## Ví dụ C# • ISP và DIP

```csharp
public interface IScoreReader
{
    int ReadScore(int studentId);
}

public class GradeReport(IScoreReader reader)
{
    public string GetLabel(int id)
        => reader.ReadScore(id) >= 50 ? "Pass" : "Fail";
}
```

Giả sử hợp đồng ReadScore trả điểm hợp lệ. GradeReport chỉ yêu cầu đọc. Khi test, có thể truyền vào một bộ đọc giả trả về 50 và kỳ vọng “Pass”. Khi dùng thật, bộ đọc có thể lấy dữ liệu từ tệp. Việc truyền đối tượng vào constructor là Dependency Injection, một cách thực hiện DIP.

> Tự kiểm tra • Nếu điểm đã có sẵn, hàm xếp loại chỉ cần nhận một con số. Lúc nào việc thêm IScoreReader mới tạo ra lợi ích?

## Nguồn tham khảo

- Robert C. Martin · [Solid Relevance](https://blog.cleancoder.com/uncle-bob/2020/10/18/Solid-Relevance.html)

Đối chiếu ngày 20/12/2026. Ví dụ minh họa được viết riêng cho bài đọc.

---

[Mục lục](overview.md) · [Bài tiếp theo · 10 Design Patterns](design-patterns.md)
