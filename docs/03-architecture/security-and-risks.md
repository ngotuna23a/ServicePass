# Quyền truy cập, dữ liệu và rủi ro

[arc42 §8 và §11](overview.md) · [Luồng lưu](system-design.md) · [Business Rules](../02-product/business-rules.md)

**Yêu cầu thiết kế cho P0 · Đã thử truy cập chéo trên dữ liệu tạm. Chờ kiểm tra trên SQL Server.** Mỗi người chỉ quản lý hồ sơ thuộc tài khoản của mình. Mentor review bằng dữ liệu giả lập, không có quyền xem mặc định trên tài khoản khác.

## Ranh giới dữ liệu

| Thao tác | Quyền dự kiến | Điều kiện kiểm tra |
| --- | --- | --- |
| Đăng ký và đăng nhập | Khách | Identity quản lý thông tin xác thực. Không tạo thêm bảng mật khẩu |
| Danh sách, chi tiết, lịch sử, số tổng và cảnh báo | Chủ hồ sơ | Lọc theo tài khoản trước khi tính tổng hoặc hiển thị, kể cả khi hai gói trùng tên |
| Tạo kỳ | Người đã đăng nhập | Lấy OwnerId trên server. Form không được quyết định chủ sở hữu |
| Sửa kỳ, ghi hoặc sửa khoản trả | Chủ hồ sơ | Đối chiếu tài khoản, kỳ và khoản trả trong cùng phạm vi. Kiểm tra lại khi lưu |
| Xóa vĩnh viễn, đổi chủ, xem hộ | Chưa thuộc P0 | Không cung cấp luồng này. Chủ hồ sơ được hủy sau xác nhận và giữ dấu vết theo BR-19 |

## Yêu cầu trước demo

- Bảo vệ trang riêng và mọi thao tác ghi trên server. Khi không có quyền, không trả chi tiết hồ sơ hoặc thay đổi dữ liệu. Kiểm tra cả phiên đã đăng xuất.
- Đề xuất HTTPS, chống CSRF cho form thay đổi dữ liệu, không dùng GET để ghi. Chỉ nhận các trường cho phép sửa. Tính số dư và trạng thái trên server.
- Dùng tài khoản, ngày và khoản tiền giả lập. Không đưa CSV gốc, ảnh biên lai, dữ liệu đăng nhập hoặc chuỗi kết nối chứa mật khẩu vào Git. Dùng cấu hình riêng của môi trường phát triển cho secret.
- Khi có lỗi chỉ ghi mã lỗi và mã đối chiếu cần thiết. Không ghi mật khẩu, cookie, token, nội dung form hoặc thông tin thanh toán vào log. Kiểm tra cả ảnh và log trước khi đính kèm bằng chứng.
- Trước khi cho người dùng thật truy cập, cần quyết định môi trường, khôi phục tài khoản, thời hạn lưu, xóa dữ liệu và sao lưu. Demo local chưa đáp ứng mặc định các điều kiện này.

## Risk Assessment

Mức dưới đây là ưu tiên xử lý theo hậu quả dự kiến, chưa phải tần suất đo được.

| ID | Mức | Điều có thể xảy ra | Kiểm soát và dấu hiệu cần dừng |
| --- | --- | --- | --- |
| R1 | Cao | Lộ hoặc sửa dữ liệu tài khoản khác | AC-19–21. Nếu thấy cả số tổng của người khác, dừng demo và sửa quyền trước |
| R2 | Cao | Hai lần ghi đồng thời khiến số dư âm | Kiểm tra phiên bản kỳ và lưu trong giao dịch. Chỉ một khoản được chấp nhận khi tổng vượt phí |
| R3 | Cao | Lỗi giữa lúc ghi để lại hạn trả sai | Thử gián đoạn trước khi hoàn tất. Đọc lại phải có toàn bộ trạng thái cũ hoặc mới |
| R4 | Cao | Ghi trùng nhưng cả hai khoản đều hợp lệ | Thử gửi lại một lần lưu. Kiểm tra AC-25–28 cho hủy và chống gửi lặp |
| R5 | Vừa | Cảnh báo sai ngày hoặc không được nhìn thấy | AC-15–18 với ngày cố định. Khảo sát riêng kênh nhắc, không hứa nhắc ngoài app |
| R6 | Vừa | Người dùng bỏ cập nhật | So sánh số thao tác khi tạo và ghi lần hai. Giữ dữ liệu kỳ tới tùy chọn |
| R7 | Cao | Không đủ 49 giờ | Nếu ngày 7 chưa lưu và đọc riêng được hai tài khoản, hoãn P1/P2 và review P0. Giữ kiểm thử quyền và tiền |
| R8 | Cao | Dữ liệu thật lọt vào repo | Dùng dữ liệu giả, kiểm tra diff và log. Dừng công khai nếu phát hiện thông tin riêng |

## Nguồn thiết kế

Microsoft Learn, đối chiếu ngày 21/12/2026. [Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resource-based?view=aspnetcore-10.0) cho kiểm tra quyền theo hồ sơ, [Antiforgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0) cho form và [App secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0) cho cấu hình phát triển.
