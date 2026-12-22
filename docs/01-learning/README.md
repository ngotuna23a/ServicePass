# Buổi 01 · Từ một đơn hàng đến SOLID và Strategy

**Thử trả lời trước khi đọc.** Một cửa hàng miễn phí giao thường từ 500.000 đ. Ngày mai cửa hàng thêm giao hỏa tốc. Phần nào cần viết thêm? Phần nào phải giữ nguyên? Làm sao chứng minh khách chọn giao thường vẫn nhận đúng giá?

![Phân rã bài học thành 5 nguyên tắc SOLID và 3 đầu ra Strategy](maps/lesson.svg)

[Mở sơ đồ lớn](maps/lesson.svg) · [Tải bản XMind để chỉnh sửa](maps/lesson.xmind) · [Quay lại ServicePass](../../README.md)

## Lộ trình 120 phút

| Thời gian | Đọc theo thứ tự | Tự làm trước khi xem lời giải |
| --- | --- | --- |
| 15 phút | [Top-down](top-down.md) | Vẽ lại cây phân rã từ một yêu cầu đến 3 test biên |
| 35 phút | [Nhánh 1 · SOLID](solid.md) | Chỉ ra 5 vấn đề thiết kế và giải thích cách sửa |
| 25 phút | [Nhánh 2 · Strategy](strategy.md) | Dự đoán tổng tiền, chạy test, tạo lỗi rồi sửa lại |
| 10 phút | [Strategy trong .NET](dotnet.md) | Đổi cách sắp xếp cùng một danh sách |
| 35 phút | [Bài nâng cao](exercise.md) | Viết policy giảm giá và test cho mức trần |

## Phòng thực hành

Dùng .NET 10 SDK. Chạy từ thư mục gốc repository trên phiên bản có bài học. Lần đầu cần mạng để restore các package kiểm thử. Lab độc lập với web, không cần SQL Server.

```powershell
dotnet run --project docs/01-learning/lab/Demo
dotnet test docs/01-learning/lab/Tests
```

Kết quả mẫu của [chương trình](lab/Demo/Program.cs) và 22 trường hợp xUnit gồm 9 về vận chuyển, 2 về sắp xếp và 11 về giảm giá.

```text
Standard: 320000 VND
Express: 340000 VND
Pickup: 300000 VND
0, 20, 40
40, 20, 0
VIP: 2500000 VND
```

## Tự kiểm tra trước khi báo cáo

- [ ] Không nhìn sơ đồ, giải thích được vì sao chọn 3 giá trị quanh ngưỡng.
- [ ] Phân biệt được SRP với ISP, OCP với DIP và đưa ra một phản ví dụ cho LSP.
- [ ] Thêm một cách giao, viết test và chỉ ra nơi chọn cách giao.
- [ ] Nêu được phần cố định và phần thay đổi trong cả 3 ví dụ.
- [ ] Đưa mentor xem bài tự làm, kết quả test và một quyết định thiết kế có đánh đổi.

Code mẫu và test đi kèm là tài liệu tham khảo. Các mục trên dành cho lần tự thực hành.
