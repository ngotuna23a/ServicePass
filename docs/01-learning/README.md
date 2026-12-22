# Knowledge & Skills

Tài liệu học tập được tổ chức theo chủ đề. Phạm vi hiện tại gồm Top-down Approach, 5 nguyên tắc SOLID và 2 Design Patterns (Strategy, Observer) trong danh sách 10 Design Patterns.

## Learning Roadmap

![Sơ đồ lộ trình học tập do người học tự vẽ bằng XMind](maps/knowledge-and-skills.png)

[Tải bản XMind gốc](maps/knowledge-and-skills.xmind) · [Xem ảnh](maps/knowledge-and-skills.png) · [Quay lại ServicePass](../../README.md)

Sơ đồ ghi nhận phạm vi học tập, tiến độ được theo dõi trong bảng bên dưới. Bản XMind và ảnh xem trước được cập nhật cùng nhau khi bổ sung chủ đề.

## Nội dung học

| Chủ đề | Nội dung | Trạng thái |
| --- | --- | --- |
| [Top-down](top-down.md) | Phân rã vấn đề, XMind, điều kiện dừng | Đã vẽ roadmap |
| [SOLID](solid.md) | 5 nguyên tắc thiết kế, ví dụ C#, interface và DI | Đã học và làm bài hỏi đáp |
| [Strategy · Output 1](strategy.md) | Tính phí giao hàng, Class Diagram, Sequence Diagram, code và xUnit | Đã thêm SameDay |
| [Strategy · Output 2](dotnet.md) | IComparer và List.Sort trong .NET | Đã thêm EvenFirst |
| [Strategy · Output 3](exercise.md) | Giảm giá, giới hạn, làm tròn, Boundary Testing | Đã thêm Student |
| [Observer · Output 1](observer.md) | Theo dõi đơn hàng, Class Diagram, Sequence Diagram, code và xUnit | Lab sẵn sàng, chờ tự thực hành |
| [Observer · Output 2](observer-dotnet.md) | ObservableCollection và CollectionChanged | Lab sẵn sàng, chờ tự thực hành |
| [Observer · Output 3](observer-exercise.md) | Cảnh báo giá, ngưỡng, Dispose, xUnit | Lab sẵn sàng, chờ tự thực hành |
| 8 Design Patterns còn lại | Theo Learning Roadmap | Chưa học chuyên sâu |

**Sơ đồ Strategy:** [4 cách nhận hàng](maps/shipping.svg) · [Shipping Class Diagram](maps/strategy-shipping-uml.svg) · [Shipping Sequence Diagram](maps/strategy-shipping-sequence.svg) · [Sắp xếp trong .NET](maps/strategy-ordering-uml.svg) · [Giảm giá thành viên](maps/strategy-discount-uml.svg).

[Sơ đồ phân rã bài tính phí giao hàng trước khi mở rộng SameDay](maps/lesson.svg) · [Bản XMind minh họa ban đầu](maps/lesson.xmind)

**Sơ đồ Observer:** [Ví dụ đơn hàng](maps/observer-order.svg) · [Class Diagram](maps/observer-order-uml.svg) · [Sequence Diagram](maps/observer-order-sequence.svg) · [ObservableCollection](maps/observer-dotnet.svg) · [Cảnh báo giá](maps/observer-price-uml.svg).

## Phòng thực hành C# và xUnit

Dùng .NET 10 SDK. Chạy từ thư mục gốc repository. Lần đầu cần mạng để restore package kiểm thử. Lab độc lập với web, không cần SQL Server.

```powershell
dotnet run --project docs/01-learning/lab/Demo
dotnet test docs/01-learning/lab/Tests
```

Kết quả hiện tại của [chương trình](lab/Demo/Program.cs):

```text
Standard: 320000 VND
Express: 340000 VND
Pickup: 300000 VND
SameDay: 360000 VND
0, 20, 40
40, 20, 0
2, 4, 8, 3, 5, 7
VIP: 2500000 VND
Student: 920000 VND
--- Observer: order tracking ---
Email preview: Shipping
Screen: Shipping
Screen: Delivered
--- Observer: ObservableCollection ---
Cart: Add
Cart: Remove
--- Observer: price alerts ---
Alert: 100000 VND
Alert: 95000 VND
```

**62/62 test đạt** (39 Strategy + 23 Observer). [Kết quả kiểm chứng Observer](observer-exercise.md#kết-quả-kiểm-chứng) · Bài tự thực hành Observer và mentor review đang chờ. Strategy: bộ mẫu ban đầu 22 test, sau thực hành 29 test, sau review 39 test.

[Kết quả thực hành, commit và câu hỏi review](practice-results.md).

## Tự kiểm tra trước khi mentor review

- Giải thích được vì sao chọn giá trị ngay dưới, đúng và ngay trên ngưỡng.
- Phân biệt SRP với ISP, OCP với DIP và đưa ra phản ví dụ cho LSP.
- Chỉ ra nơi chọn Strategy và phần logic ổn định.
- Phân biệt Unit Test cho policy và Unit Test cho tổng tiền sau làm tròn.
- Nêu trường hợp có thể dùng tham số hoặc một hàm đơn giản thay cho nhiều class.

Kết quả test ghi nhận hành vi của lab. Việc vận dụng vào ServicePass và đánh giá mức độ thành thạo cần được kiểm chứng tiếp.
