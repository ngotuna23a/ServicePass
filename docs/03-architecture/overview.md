# ServicePass · Kiến trúc theo arc42

[Bản đề xuất](../../README.md) · [Quy tắc và Acceptance Criteria](../02-product/business-rules.md) · [Mẫu dùng thử](../02-product/walkthrough.md)

**Bản dự thảo để review.** Chưa chốt stack, mô hình truy cập hoặc triển khai. Các mục giữ số thứ tự arc42 để dễ cập nhật theo tiến độ.

## 1. Mục tiêu và yêu cầu

Người dùng cần phân biệt hạn sử dụng của từng gói với hạn trả và số dư cho nhà cung cấp. [Khảo sát thăm dò](../02-product/survey-2026-12-21.md) ghi nhận 9/15 phiếu sẵn sàng cập nhật nếu đơn giản. [Wireframe](../02-product/user-flow.md) đề xuất chỉ bắt buộc tên, hai ngày và tổng phí. Mentor cần đối chiếu quy tắc với kết quả demo. Ưu tiên tính đúng của số dư, khả năng phân biệt hai mốc và khả năng đọc lại dữ liệu.

## 2. Ràng buộc

Một người vừa học C# vừa phát triển trong 14 ngày, dự kiến 42–56 giờ. Repo công khai chỉ dùng dữ liệu giả lập. Nhập thủ công, không kết nối ngân hàng hoặc hệ thống của trung tâm. Chưa đặt mục tiêu chạy công khai.

## 3. Bối cảnh và phạm vi

Người dùng đọc thông tin từ nhà cung cấp và tự nhập vào ServicePass. Ứng dụng trả về tình trạng dựa trên dữ liệu đã ghi. Nhà cung cấp là nguồn thông tin bên ngoài, không có luồng API. Người dùng tự thanh toán bên ngoài ứng dụng. Một khoản vay riêng không thuộc số dư học phí.

## 4. Chiến lược đề xuất

Bắt đầu với một ứng dụng web MVC và một cơ sở dữ liệu. Tách phép tính tiền và so sánh ngày khỏi giao diện để kiểm thử với ngày cố định. Tính số dư từ các khoản đã lưu, tránh duy trì hai số liệu có thể lệch nhau. Khi ghi, cần kiểm tra và lưu thay đổi cùng nhau để tránh tình trạng đã thêm khoản trả nhưng vẫn còn hạn chờ sai.

## 6. Luồng cần kiểm chứng

Khi mở danh sách, lấy ngày địa phương một lần cho cả lượt xem. Tính hai nhãn độc lập theo BR-14 và BR-15. Giữ cảnh báo nợ khi gói hết hiệu lực. Sau khi trả đủ, chỉ đánh giá tiếp thời hạn sử dụng.

Khi ghi một khoản, đọc lại tổng phí và lịch sử, kiểm tra số tiền, tính số dư dự kiến và xác định hạn trả. Nếu dữ liệu sai hoặc lưu thất bại, giữ nguyên hồ sơ. Sau khi lưu thành công, mở lại và đối chiếu cả số dư lẫn hạn học. Thử AC-03 đến AC-05, sau đó thử sửa sai theo AC-09 và AC-10 nếu được duyệt.

## 9. Quyết định đang mở

| Vấn đề | Hướng đề xuất và lý do | Hệ quả nếu chọn phương án khác |
| --- | --- | --- |
| Nhắc bằng kênh nào? | Tính cảnh báo khi mở ứng dụng, tránh cần tác vụ nền trong bản demo. | Nếu người dùng cần nhắc khi đóng app, phải đánh giá lại kênh gửi, quyền nhận và cách tránh gửi lặp. |
| Theo dõi gói định kỳ thế nào? | US-06 cho tạo từng kỳ để giữ độc lập lịch sử. | Tự sinh kỳ cần xử lý ngày cuối tháng, thay đổi giá và hủy gia hạn. |
| Ai truy cập demo? | Một người dùng trên máy cá nhân, chỉ chạy ở localhost, dữ liệu giả lập. Giảm thời gian cấu hình và kiểm thử tài khoản. | Nếu nhiều tài khoản, phải xác định chủ sở hữu, đăng nhập, phân quyền và kiểm thử truy cập chéo trước khi chia sẻ. |
| Cần lưu khoản kỳ tới? | Ban đầu chỉ lưu hạn trả vì các khoản đóng có thể khác nhau. | Nếu lưu thêm số tiền kỳ tới, cần quy tắc cập nhật sau khi trả một phần và kiểm tra với số dư. |
| Sửa nhầm thế nào? | Cho sửa số tiền sau xác nhận để khôi phục số dư đúng trong demo cá nhân. | Nếu cần truy vết mọi chỉnh sửa, cân nhắc bút toán điều chỉnh và bổ sung kiểm thử lịch sử. |

## 10. Kịch bản chất lượng

| Mục tiêu | Kiểm tra dự kiến | Điều kiện đạt |
| --- | --- | --- |
| Ngày biên | AC-15 đến AC-18, cố định ngày xem | Nhãn đến hạn và hết hạn đúng từng ngày. Khi trả đủ chỉ mất nhãn thanh toán |
| Dễ nhập | US-01, AC-13 | Có thể lưu gói với bốn trường bắt buộc, không cần nhập lịch trả |
| Toàn vẹn | AC-03, AC-08 và thử lỗi khi lưu | Không có khoản thừa, số dư âm hoặc thay đổi dở dang sau khi mở lại |
| Độc lập hai mốc | AC-05, AC-06, AC-10 | Thay đổi thanh toán giữ nguyên ngày cuối. Hết hạn học vẫn xem được số dư |
| Dễ hiểu | Phiếu A, B và tình huống thiếu dữ liệu | Ghi từng câu trả lời đúng hoặc sai, đặc biệt trường hợp không suy ra được số tiền kỳ sau |
| Lưu bền vững | Đóng và khởi động lại ứng dụng sau AC-04 | Đủ 3 khoản, còn 700.000 đồng, hạn trả 15/09, hạn học 30/11 |

## 11. Rủi ro

Bỏ sót một lần nhập làm số dư sai. Hiển thị lịch sử để đối chiếu. Ngày hợp đồng có thể khác quyền sử dụng thực tế nếu dịch vụ bị gián đoạn. Ghi rõ nguồn ngày do người dùng nhập. Khảo sát chưa kiểm chứng việc duy trì cập nhật. Nếu người dùng ít mở app, cả hai cảnh báo có thể bị bỏ lỡ. Thử hỏi về lần nhắc gần nhất và hành động thực tế trước khi quyết định thêm kênh gửi.

## Các phần cập nhật tiếp

Sau khi chốt phạm vi và chế độ demo, bổ sung mục 5 về thành phần, 7 về triển khai và 8 về quy ước chung. Mục 12 sẽ tập hợp thuật ngữ khi cần mở rộng [định nghĩa nghiệp vụ](../02-product/business-rules.md). Ghi quyết định đã duyệt cùng căn cứ và hệ quả ở mục 9.
