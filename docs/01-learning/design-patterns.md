# 06 • Mười Design Patterns
Design Pattern mô tả cách tổ chức các đối tượng để giải một vấn đề thường gặp. Hãy xác định phần thường xuyên thay đổi trước khi chọn pattern.

## Creational • Tạo đối tượng
| Pattern | Cơ chế và ví dụ | Lợi ích và đánh đổi |
| --- | --- | --- |
| Singleton | Giữ một instance dùng chung, ví dụ bộ cấu hình chỉ đọc. | Dùng chung nhất quán. Trạng thái mutable dễ làm test ảnh hưởng nhau. |
| Factory Method | Lớp con chọn đối tượng cần tạo, ví dụ từng loại trình xuất tạo writer riêng. | Thêm định dạng dễ hơn. Phải duy trì hệ lớp tạo writer. |
| Builder | Tạo hồ sơ test theo từng bước như thêm dịch vụ rồi thêm khoản trả. | Dễ đọc khi có nhiều tùy chọn. Thừa với dữ liệu ít trường. |

## Structural • Ghép các thành phần
| Pattern | Cơ chế và ví dụ | Lợi ích và đánh đổi |
| --- | --- | --- |
| Adapter | Đổi dữ liệu ngày của nhà cung cấp sang kiểu mà ứng dụng cần. | Cô lập định dạng ngoài. Cần xử lý ngày mơ hồ. |
| Facade | Cung cấp một lời gọi lấy hạn và số dư từ nhiều nguồn. | Bên gọi đơn giản. Facade có thể ôm quá nhiều nghiệp vụ. |
| Decorator | Bọc bộ đọc dữ liệu để đo thời gian mà vẫn giữ interface cũ. | Thêm hành vi linh hoạt. Nhiều lớp bọc khó debug. |

## Behavioral • Phối hợp hành vi
| Pattern | Cơ chế và ví dụ | Lợi ích và đánh đổi |
| --- | --- | --- |
| Strategy | Chọn giữa cách nhắc trước 7 ngày và cách nhắc theo loại gói. | Dễ thay thuật toán. Một ngưỡng cố định chỉ cần tham số. |
| Observer | Khi ghi khoản trả, các bên đăng ký nhận sự kiện để làm mới dữ liệu. | Ít phụ thuộc trực tiếp. Khó theo dõi thứ tự và lỗi xử lý. |
| Command | Đóng gói thao tác ghi khoản trả thành đối tượng chứa dữ liệu và hành động. | Dễ xếp hàng. Cần tránh ghi tiền trùng khi thử lại. |
| State | Đổi hành vi theo trạng thái, ví dụ gói đã hủy không cho gia hạn. | Gom luật chuyển trạng thái. Nhãn còn hạn hoặc hết hạn chỉ cần so ngày. |

> Gợi ý cho MVP • Chưa có lý do áp dụng đủ 10 mẫu. Bắt đầu bằng hàm tính số dư và phép so sánh ngày. Xem lại khi xuất hiện nhu cầu thay thế hành vi.

## Nguồn tham khảo

Đối chiếu ngày 20/12/2026. Ví dụ và đề xuất cho ServicePass dùng dữ liệu giả lập.

- Refactoring.Guru · [The Catalog of Design Patterns](https://refactoring.guru/design-patterns/catalog)

---

[ServicePass](../../README.md) · [Mục lục bài đọc](../01-learning/overview.md) · [Tiếp theo · Autonomy at Work](../01-learning/autonomy.md)
