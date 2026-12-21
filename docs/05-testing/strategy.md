# Chiến lược kiểm thử ServicePass

[30 Acceptance Criteria](../02-product/business-rules.md) · [Rủi ro](../03-architecture/security-and-risks.md) · [Thiết kế dữ liệu](../03-architecture/system-design.md)

**Kế hoạch kiểm thử P0.** Ưu tiên phát hiện sai số dư, truy cập chéo và mất dữ liệu trước khi kiểm tra tiện ích mở rộng. Dùng dữ liệu giả lập, ngày cố định theo giờ Việt Nam, hai tài khoản A và B cùng có gói tên Khóa A. Dùng database kiểm thử riêng, cùng loại với database dự kiến triển khai.

## Kiểm tra bản đầu · 21/12/2026

- .NET SDK 10.0.405 trên Linux. Chạy `dotnet test ServicePass.slnx` từ thư mục gốc. [11 trường hợp](../../ServicePass.Tests/Unit/PeriodTests.cs) đạt, gồm ngày biên, năm nhuận, phí nguyên dương và điều kiện nhập khoản kỳ tới.
- Đã sinh SQL script và kiểm tra model khớp migration bằng EF Core. Chủ dự án xác nhận đã chạy migration đầu trên SQL Server Express, thêm và sửa dịch vụ, đọc lại sau khởi động, thử tài khoản khác, cảnh báo sắp hết hạn và validation.
- Smoke test trình duyệt với bản sao tạm dùng EF InMemory và giá trị phiên bản giả lập. Đăng ký, đăng nhập, đăng xuất, tạo và sửa hồ sơ thành công. Khoản kỳ tới vượt tổng phí bị từ chối. Tài khoản B đọc hoặc sửa hồ sơ A nhận 404, POST thiếu token nhận 400.
- Cần thử sửa cùng hồ sơ ở hai tab. Tab lưu sau phải nhận 409 và không ghi đè bản mới. Chưa xác nhận toàn bộ AC.

## Thanh toán · [Issue #7](https://github.com/ngotuna23a/ServicePass/issues/7)

- .NET 10 trên Linux, `dotnet test ServicePass.slnx` đạt 29/29, gồm [18 trường hợp mới](../../ServicePass.Tests/Unit/PaymentTests.cs). Đã sinh SQL nâng cấp và kiểm tra model khớp migration.
- Smoke test HTTP trên bản sao EF InMemory với phiên bản hàng giả lập. Đã thử xác nhận ngày, quá hạn 4 ngày, trả 300.000 trên 1 triệu, gửi lại không nhân đôi, đổi khoản cùng mã nhận 409, vượt số dư bị từ chối, trả nốt 700.000 và đọc lịch sử. GET và POST của tài khoản khác nhận 404.
- Còn chờ SQL Server Express. [Chạy AddPayments](../../README.md), kiểm tra gói cũ còn nguyên, chạy AC-29–30, ghi một khoản, khởi động lại và đối chiếu lịch sử. Mở hai tab trên cùng số dư 1 triệu, mỗi tab ghi 700.000. Chỉ một khoản được lưu, tab còn lại nhận 409, số dư cuối 300.000.

## Ma trận kiểm tra

| AC | Cấp kiểm tra chính | Kết quả cần đối chiếu |
| --- | --- | --- |
| 01–03 | Unit và Integration | Ngày bắt đầu, tổng phí và khoản ghi hợp lệ. Bị từ chối thì không phát sinh bản ghi |
| 04–07 | Unit và Integration | Trả một phần, trả đủ, hết hạn còn thiếu và chưa biết hạn. Đọc lại lịch sử sau khi mở phiên dữ liệu mới |
| 08–12 | Unit và Integration | Sửa phí, thay một khoản, hủy sửa và đổi hạn. Không cộng hai lần khoản cũ |
| 13–14 | Integration | Gói trả một lần và kỳ độc lập không dùng chung lịch sử |
| 15–18 | Unit | Trước ngưỡng, đúng ngưỡng, đúng ngày và ngày sau. Kiểm tra cả hai nhãn khi còn nợ |
| 19–21 | Integration và E2E | Đăng nhập, đăng xuất, truy cập chéo. Kiểm tra cả kết quả hiển thị và dữ liệu sau yêu cầu bị từ chối |
| 22–24 | Unit và Integration | Khoản kỳ tới tùy chọn, số dư và trả đủ. Áp dụng BR-17–18 |
| 25–28 | Integration và E2E | Kiểm tra quyền hủy, số dư sau hủy và khi gửi lại cùng mã hoặc mã mới |
| 29–30 | Unit và E2E | Cảnh báo cho hạn ngoài kỳ và xác nhận lại sau khi đổi ngày |

## Kịch bản bổ sung

| ID | Cách thử | Kết quả mong đợi |
| --- | --- | --- |
| T1 · R2 | Hai phiên cùng đọc số dư 1 triệu và cùng ghi 700.000 | Chỉ một lần thành công, còn 300.000, lịch sử tăng một dòng |
| T2 · R3 | Mô phỏng lỗi trong database test sau khi thêm khoản nhưng trước khi lưu xong thay đổi hạn | Đọc từ phiên khác vẫn thấy số dư, hạn và số dòng ban đầu |
| T3 · R4 | Gửi lại cùng một yêu cầu 200.000 khi còn 1 triệu | Chỉ ghi một lần với cùng mã yêu cầu. Hai thao tác mới cùng số tiền vẫn có thể hợp lệ. |
| T4 · R5 | Gói kết thúc 29/02/2028, xem ngày 22/02, 29/02 và 01/03 | Sắp hết hạn, hết hạn hôm nay, đã hết hạn |
| T5 · R1 | Phiên B mở lịch sử A, sửa khoản A hoặc gửi form ghi thiếu xác thực chống CSRF | Từ chối, không lộ dữ liệu A và không đổi số dư. Tách từng trường hợp để xác định nguyên nhân |
| T6 · R8 | Xem log và ảnh bằng chứng sau lỗi đăng nhập hoặc nhập sai | Không chứa thông tin đăng nhập, dữ liệu form hoặc secret |

## E2E thủ công cho mentor

1. A đăng nhập, tạo khóa 3 triệu đến 30/11. Ghi 800.000 và 1.200.000. Đặt hạn trả 15/09 và xem tại ngày giả lập 14/09.
2. Kiểm tra số dư 1 triệu và cảnh báo thanh toán. Ghi nốt 1 triệu. Mở lại thấy 3 khoản, số dư 0, hết cảnh báo trả tiền nhưng vẫn học đến 30/11.
3. Đăng xuất, đăng nhập B. Xác minh gói cùng tên của B có lịch sử riêng. Trở lại A để kiểm tra dữ liệu không đổi.

## Regression và bằng chứng

Khi sửa lỗi, lưu tình huống tái hiện, chạy lại trước và sau sửa, sau đó chạy nhóm AC liên quan. Trước demo, chạy toàn bộ P0 đã duyệt, gồm kiểm tra truy cập chéo và ghi đồng thời. Nếu còn sai số dư hoặc sai quyền, chưa đánh dấu đạt.

Mỗi kết quả cần có commit, môi trường, ID, dữ liệu giả lập, mong đợi, thực tế, trạng thái và link bằng chứng đã rà soát. Phân biệt chưa chạy, bị chặn, đạt và lỗi.
