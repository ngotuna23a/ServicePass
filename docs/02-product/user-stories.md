# User Stories và ưu tiên MVP

**Dự thảo sau [khảo sát 15 phản hồi](survey-2026-12-21.md)** · [Business Rules và Acceptance Criteria](business-rules.md) · [Phạm vi](../../README.md#5-proposed-mvp-scope)

Mỗi dòng mô tả một nhu cầu dự kiến của người dùng. Các câu dưới đây là diễn giải để thiết kế, không phải trích dẫn người tham gia. Chưa chạy kiểm thử.

## Luồng P0 đã chọn

| ID | Là người quản lý dịch vụ, tôi muốn… | Căn cứ | Quy tắc và cách kiểm tra |
| --- | --- | --- | --- |
| US-01 | Tạo gói bằng ít thông tin để không phải khai báo lịch trả khi đã trả một lần | 9/15 sẵn sàng nếu đơn giản | BR-01, 02, 12 · AC-01, 02, 13 |
| US-02 | Mở lại lịch sử và số dư để biết còn thiếu bao nhiêu mà không cộng tay | 5/15 chọn lịch sử, 4/15 chọn theo dõi tiền | BR-03–08 · AC-03–07 |
| US-03 | Biết khoản sắp đến hạn hoặc đã trễ dù gói vẫn còn dùng được | 7/15 chọn nhắc thanh toán | BR-08, 15 · AC-16–18 |
| US-04 | Biết ngày cuối được dùng kể cả khi đã đóng đủ | 10/15 chọn nhắc hết hạn | BR-01, 06, 14 · AC-05, 15, 17 |
| US-05 | Chỉnh phí hoặc sửa số tiền ghi nhầm mà không làm sai lịch sử | Rủi ro nhập tay, xác nhận trước khi sửa | BR-09–11 · AC-08–12 |
| US-06 | Ghi kỳ mới của gói định kỳ mà vẫn xem riêng kỳ cũ | 13/15 có trả hàng tháng, chưa đo mức chịu nhập lại | BR-12, 13 · AC-14 |
| US-07 | Đăng ký, đăng nhập và chỉ xem hoặc sửa dữ liệu của mình | Quyết định Multi-user và Identity | BR-16 · AC-19–21 |
| US-08 | Nhập riêng số tiền đợt tới nếu biết để phân biệt với tổng còn thiếu | Quyết định cho phép nhập tùy chọn | BR-17–18 · AC-22–24 |

Kiểm tra dữ liệu và khả năng đọc lại áp dụng cho mọi luồng. Với P0, dùng một biểu mẫu chung. Gói đã trả một lần chỉ cần ghi một khoản đủ. Không bắt nhập số kỳ, ngày trả kế tiếp hoặc số tiền của kỳ tới. Khi có số tiền kỳ tới, hiển thị riêng cạnh hạn trả.

## Đánh đổi trong 14 ngày

- **P0** gồm tài khoản riêng qua ASP.NET Core Identity, hồ sơ dịch vụ, ghi khoản trả và lịch sử cơ bản, hai cảnh báo trong app, lưu dữ liệu và validation. Cảnh báo trong app rẻ hơn về phạm vi triển khai nhưng chỉ có tác dụng khi mở app. Cần thử trước khi coi đây là giải pháp đủ tốt.
- **P1 có điều kiện** gồm tìm kiếm, dashboard, lọc lịch sử, nhắc trước gia hạn và số buổi. Dù 4/15 chọn số buổi, mỗi nơi có quy tắc trừ buổi khác nhau. Cần ví dụ thực trước khi thêm. Không suy ra số buổi từ số ngày.
- **P2** gồm email, push, xuất dữ liệu, thao tác hàng loạt và thống kê. Nếu người dùng ít mở app, xem lại ưu tiên kênh nhắc trước khi mở rộng dashboard.
- **Chưa làm** tự thu tiền, tự sinh kỳ, OCR, liên kết ngân hàng. Đề xuất giảm phạm vi khi thiếu giờ bằng cách giữ một loại dịch vụ demo và hai mốc ngày, xin ý kiến mentor trước khi cắt P0.

## Câu hỏi cho buổi review

1. Một gói đã trả trước có cần nhập tổng phí nếu người dùng chỉ muốn theo dõi ngày? Bản mẫu hiện vẫn yêu cầu phí.
2. Khi trả một phần, cách xác nhận lại khoản kỳ tới có dễ hiểu không?
3. Khi ghi trùng cả khoản, cần cơ chế hủy hay chỉ sửa số tiền? BR-10 chưa xử lý hủy giao dịch.
4. Người dùng có dự định mở app trước ngày đến hạn hay kỳ vọng thông báo bên ngoài?
