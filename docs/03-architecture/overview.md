# ServicePass · Kiến trúc theo arc42

[Bản đề xuất](../../README.md) · [Quy tắc và Acceptance Criteria](../02-product/business-rules.md) · [Mẫu dùng thử](../02-product/walkthrough.md)

**Bản dự thảo để review.** Đã chọn Multi-user và ASP.NET Core Identity. Chủ dự án đã chọn SQL Server 2022 và demo local. Đã triển khai tài khoản và hồ sơ dịch vụ trong bản local. Các mục giữ số thứ tự arc42 để dễ cập nhật theo tiến độ.

## 1. Mục tiêu và yêu cầu

Người dùng cần phân biệt hạn sử dụng của từng gói với hạn trả và số dư cho nhà cung cấp. [Khảo sát thăm dò](../02-product/survey-2026-12-21.md) ghi nhận 9/15 phiếu sẵn sàng cập nhật nếu đơn giản. [Wireframe](../02-product/user-flow.md) đề xuất chỉ bắt buộc tên, hai ngày và tổng phí. Mentor cần đối chiếu quy tắc với kết quả demo. Ưu tiên tính đúng của số dư, khả năng phân biệt hai mốc và khả năng đọc lại dữ liệu.

## 2. Ràng buộc

Một người vừa học C# vừa phát triển trong 14 ngày, dự kiến 42–56 giờ. Repo công khai chỉ dùng dữ liệu giả lập. Nhập thủ công, không kết nối ngân hàng hoặc hệ thống của trung tâm. Chưa đặt mục tiêu chạy công khai.

## 3. Bối cảnh và phạm vi

Người dùng đọc thông tin từ nhà cung cấp và tự nhập vào ServicePass. Ứng dụng trả về tình trạng dựa trên dữ liệu đã ghi. Nhà cung cấp là nguồn thông tin bên ngoài, không có luồng API. Người dùng tự thanh toán bên ngoài ứng dụng. Một khoản vay riêng không thuộc số dư học phí.

## 4. Chiến lược đã chọn

[Ba lớp logic và quy ước C#](project-structure.md) · Tổ chức trong một Web project.

Bắt đầu với một ứng dụng web MVC và một cơ sở dữ liệu. Tách phép tính tiền và so sánh ngày khỏi giao diện để kiểm thử với ngày cố định. Tính số dư từ các khoản đã lưu, tránh duy trì hai số liệu có thể lệch nhau. Khi ghi, cần kiểm tra và lưu thay đổi cùng nhau để tránh tình trạng đã thêm khoản trả nhưng vẫn còn hạn chờ sai.

## 5. Thành phần và dữ liệu

Bản đầu dùng [AppDbContext](../../ServicePass.Web/Data/AppDbContext.cs) cho Identity và ServicePeriods. [ServicesController](../../ServicePass.Web/Controllers/ServicesController.cs) lấy OwnerId từ tài khoản đăng nhập, lọc theo chủ sở hữu trước khi đọc hoặc sửa. [ServiceInput](../../ServicePass.Web/ViewModels/ServiceInput.cs) kiểm tra ngày và tiền. [Deadline](../../ServicePass.Web/Services/Deadline.cs) xác định trạng thái sử dụng theo ngày Việt Nam. Mỗi kỳ có nhiều [khoản trả](../../ServicePass.Web/Models/Payment.cs). Số dư tính từ tổng phí trừ tổng đã ghi. Cảnh báo thanh toán dựa trên số dư và hạn trả, độc lập với ngày sử dụng.


[Xem C4 và ERD dự kiến](system-design.md). Tài khoản sở hữu từng hồ sơ dịch vụ. Khoản trả kế thừa quyền truy cập của hồ sơ.

## 6. Luồng cần kiểm chứng

[ScheduleInput](../../ServicePass.Web/ViewModels/ScheduleInput.cs) so sánh hạn trả với hai ngày biên. Máy chủ chỉ nhận xác nhận khớp bộ ba ngày hiện tại. Khi trả đủ, xóa hạn chờ và tiền kỳ tới. Khi trả một phần, người dùng chọn giữ, thay hoặc bỏ hạn và nhập lại số tiền dự kiến nếu biết.

Khi ghi khoản trả, EF Core lưu dòng mới và cập nhật hàng kỳ trong cùng lần SaveChanges. Việc cập nhật này buộc kiểm tra rowversion kể cả khi lịch không đổi. Chỉ mục duy nhất theo kỳ và RequestId chống ghi trùng. Cần thử lại trên hai tab với SQL Server.


Khi mở danh sách, lấy ngày địa phương một lần cho cả lượt xem. Tính hai nhãn độc lập theo BR-14 và BR-15. Giữ cảnh báo nợ khi gói hết hiệu lực. Sau khi trả đủ, chỉ đánh giá tiếp thời hạn sử dụng.

Khi ghi một khoản, đọc lại tổng phí và lịch sử, kiểm tra số tiền, tính số dư dự kiến và xác định hạn trả. Nếu dữ liệu sai hoặc lưu thất bại, giữ nguyên hồ sơ. Sau khi lưu thành công, mở lại và đối chiếu cả số dư lẫn hạn học. Thử AC-03 đến AC-05, sau đó thử sửa sai theo AC-09 và AC-10.

## 7. Triển khai dự kiến

Demo local bằng hai tài khoản với dữ liệu giả lập. Chưa chọn hosting hoặc cho phép truy cập công khai.

## 8. Quy ước chung

Kiểm tra chủ sở hữu trên máy chủ trước khi đọc hoặc ghi. Dùng ngày địa phương Việt Nam và tiền VND. Không lưu số dư như một giá trị có thể sửa độc lập.

## 9. Quyết định của chủ dự án ngày 21/12/2026

[5 ADR và 7 quyết định đã chốt](decisions.md) ghi nhận lựa chọn của chủ dự án, chưa có mentor review.

| Quyết định | Lý do và hệ quả |
| --- | --- |
| Multi-user và ASP.NET Core Identity thay cho một hồ sơ chung | Mỗi người có dữ liệu riêng. Phải kiểm tra quyền trên từng hồ sơ và khoản trả, kể cả khi đã đăng nhập. |
| Nhập một lần, nhiều đợt hoặc từng kỳ thủ công | Giảm xử lý lịch tự động. Người dùng tự tạo kỳ tiếp theo. |
| Số tiền kỳ tới tùy chọn, sửa khoản đã ghi sau xác nhận | Cho phép thiếu thông tin, cần kiểm tra lại số dư và tránh giữ số tiền cũ sai. |
| Cảnh báo trong app trước 7 ngày, email để sau | Không cần gửi nền trong P0. Người ít mở app có thể bỏ lỡ hạn. |

## 10. Kịch bản chất lượng

[Chiến lược kiểm thử và ma trận AC-01–30](../05-testing/strategy.md) · 29 unit test đạt. Chờ kiểm thử phần thanh toán trên SQL Server.

| Mục tiêu | Kiểm tra dự kiến | Điều kiện đạt |
| --- | --- | --- |
| Phân tách tài khoản | AC-19–21 với hai tài khoản | Không đọc hoặc thay đổi được dữ liệu người khác, kể cả khi biết mã hồ sơ |
| Ngày biên | AC-15 đến AC-18, cố định ngày xem | Nhãn đến hạn và hết hạn đúng từng ngày. Khi trả đủ chỉ mất nhãn thanh toán |
| Dễ nhập | US-01, AC-13 | Có thể lưu gói với bốn trường bắt buộc, không cần nhập lịch trả |
| Toàn vẹn | AC-03, AC-08 và thử lỗi khi lưu | Không có khoản thừa, số dư âm hoặc thay đổi dở dang sau khi mở lại |
| Độc lập hai mốc | AC-05, AC-06, AC-10 | Thay đổi thanh toán giữ nguyên ngày cuối. Hết hạn học vẫn xem được số dư |
| Dễ hiểu | Phiếu A, B và tình huống thiếu dữ liệu | Ghi từng câu trả lời đúng hoặc sai, đặc biệt trường hợp không suy ra được số tiền kỳ sau |
| Lưu bền vững | Đóng và khởi động lại ứng dụng sau AC-04 | Đủ 3 khoản, còn 700.000 đồng, hạn trả 15/09, hạn học 30/11 |
| Hủy và chống ghi lặp | AC-25–28 | Giữ dấu vết, không trừ hoặc ghi lặp cùng yêu cầu |
| Hạn ngoài kỳ | AC-29–30 | Xác nhận đúng bộ ba ngày, hiển thị hai trạng thái độc lập |

## 11. Rủi ro

[Quyền truy cập và 8 rủi ro](security-and-risks.md) gồm tiêu chí dừng demo khi sai quyền hoặc sai số dư.

Bỏ sót một lần nhập làm số dư sai. Hiển thị lịch sử để đối chiếu. Ngày hợp đồng có thể khác quyền sử dụng thực tế nếu dịch vụ bị gián đoạn. Ghi rõ nguồn ngày do người dùng nhập. Khảo sát chưa kiểm chứng việc duy trì cập nhật. Nếu người dùng ít mở app, cả hai cảnh báo có thể bị bỏ lỡ. Thử hỏi về lần nhắc gần nhất và hành động thực tế trước khi quyết định thêm kênh gửi.

## 12. Thuật ngữ

**Kỳ dịch vụ** là khoảng sử dụng có tổng phí riêng. **Đợt trả** là một lần đóng tiền trong kỳ. **Số dư** là tổng phí trừ các khoản đã ghi. **Số tiền kỳ tới** là khoản dự kiến cho lần trả tiếp theo, có thể chưa biết.
