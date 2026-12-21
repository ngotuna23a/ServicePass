# User Flow và Wireframe

**Bản mẫu tĩnh để review** · [6 User Stories](user-stories.md) · [Quy tắc và tình huống kiểm tra](business-rules.md) · [Mở hình lớn](wireframes.svg)

![Tạo khóa A, xem hạn trả của khóa A cạnh hạn dùng của gym B, ghi khoản cuối và kiểm tra ngày học không đổi](wireframes.svg)

Ví dụ ngày 14/09 minh họa trả sớm một ngày. [Phiếu dùng thử](walkthrough.md) dùng cùng số tiền nhưng trả đúng ngày 15/09. Cả hai đều phải giữ ngày cuối 30/11. Các nút trong hình chỉ để minh họa.

## Tài khoản và quyền truy cập

Đăng ký hoặc đăng nhập qua ASP.NET Core Identity trước màn hình 01. Mở danh sách riêng của tài khoản. Sau khi đăng xuất, các trang có dữ liệu yêu cầu đăng nhập lại. Bốn màn hình trên minh họa phần nghiệp vụ. Bản vẽ chưa thể hiện màn hình Identity hoặc trường tùy chọn “Số tiền kỳ tới” cạnh hạn trả.

## Luồng tạo và ghi khoản trả

```mermaid
flowchart TD
  A["Danh sách dịch vụ"] --> B["Thêm dịch vụ hoặc kỳ mới"]
  B --> C{"Tên, ngày và phí hợp lệ?"}
  C -->|Không| D["Giữ nội dung và chỉ rõ trường lỗi"]
  D --> B
  C -->|Có| P["Lưu hồ sơ mới"]
  P --> E["Mở hồ sơ"]
  A -->|Chọn gói đã lưu| E
  E --> F["Nhập khoản đã trả"]
  F --> G{"Số tiền dương và không vượt số dư?"}
  G -->|Không| F
  G -->|Có| H{"Còn thiếu sau khi ghi?"}
  H -->|Có| I["Xác nhận hạn và số tiền kỳ tới nếu có"]
  H -->|Không| J["Gỡ hạn và số tiền kỳ tới khi lưu"]
  I --> K{"Xác nhận lưu?"}
  J --> K
  K -->|Hủy| L["Giữ hồ sơ ban đầu"]
  K -->|Đồng ý| M["Lưu khoản và hạn trả cùng nhau"]
  M --> N["Đọc lại lịch sử, số dư và hai mốc"]
  L --> A
  N --> A
```

Nếu đã trả đủ, ẩn thao tác ghi thêm. Khi sửa một khoản đã có, thay số tiền trên đúng dòng trong bản xem trước và kiểm tra lại tổng theo BR-10. Nếu lưu thất bại, giữ nguyên hồ sơ đã lưu và báo lỗi trước khi thử lại.

## Sửa sai và gửi lại

Chủ hồ sơ xem trước số dư và xác nhận trước khi hủy. Dòng đã hủy vẫn hiện trong lịch sử, không cộng vào tổng. Khi gửi lại yêu cầu tạo khoản do mất kết nối, dùng lại mã của lần gửi đầu. Xem [AC-25–28](business-rules.md).

## Ba bài thử cho mentor

| Tác vụ | Câu hỏi khi quan sát | Dấu hiệu cần sửa |
| --- | --- | --- |
| Chỉ đưa màn hình 02 | Việc nào đến trước và liên quan đến gói nào? | Chọn Gym B trước ngày trả 15/09 của Khóa A hoặc hiểu Gym B còn nợ |
| Che màn hình 04 và đưa màn hình 03 | Sau khi ghi đủ, ngày nào sẽ biến mất? | Người thử nghĩ ngày 30/11 bị xóa hoặc gia hạn |
| Thay khoản cuối bằng 300.000 đồng | Còn thiếu bao nhiêu và có đổi hạn không? | Ghi nhầm 700.000 đồng là số tiền bắt buộc của kỳ tới hoặc tự dời hạn |

Khi so sánh với công cụ đang dùng, dùng [phiếu ghi](walkthrough.md#phiếu-ghi-trống). Ghi riêng thời gian tra cứu, nhập mới và cập nhật. Với wireframe chỉ đo khả năng đọc hiểu. Chưa có số liệu về tốc độ thao tác trên ứng dụng.
