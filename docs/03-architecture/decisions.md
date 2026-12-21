# Architecture Decision Records

[arc42 §9](overview.md) · [C4 và ERD](system-design.md) · [Kiểm thử](../05-testing/strategy.md)

**21/12/2026** · Chủ dự án đã xác nhận D1–D7. “Đã chọn” chỉ thể hiện lựa chọn của chủ dự án. Đã bắt đầu triển khai. Chờ mentor review.

## ADR-001 · Công nghệ web và lưu trữ · Đã chọn

Cần học C# và demo một ứng dụng web có lưu trữ trong 14 ngày. Chọn C# trên .NET 10, ASP.NET Core MVC với Razor Views và Bootstrap 5, EF Core với SQL Server 2022, xUnit. Tận dụng môi trường Windows và Visual Studio hiện có. So với frontend tách riêng và Web API, cách này giảm số phần phải kết nối. Đổi lại, giao diện gắn với ứng dụng server và cần chuẩn bị SQL Server cho integration test. Xác minh bằng một lần tạo, lưu, mở lại hồ sơ và kiểm tra tài khoản khác.

## ADR-002 · Tổ chức ba lớp logic · Đã chọn

Controller có thể phải kiểm tra quyền, tính tiền và lưu lịch sử trong cùng hành động. Chọn tách giao diện, nghiệp vụ và dữ liệu trong một Web project, kèm một Test project. So với đặt hết trong controller, cách này giúp kiểm thử phép tính độc lập. So với nhiều class library, giảm cấu hình nhưng phải giữ ranh giới bằng review. Xem [trách nhiệm và quy ước](project-structure.md).

## ADR-003 · Số dư từ lịch sử · Đã chọn

BR-05 quy định số dư bằng tổng phí trừ các khoản hợp lệ. Chọn tính khi đọc thay vì duy trì thêm cột số dư. Tránh ghi lệch hai giá trị khi sửa khoản cũ. Chi phí là phép tổng hợp khi đọc, cần đo trước khi cân nhắc lưu sẵn. Khi ghi phải kiểm tra đồng thời cả hồ sơ kỳ, kể cả lúc chỉ thêm khoản. Kiểm chứng với AC-04–12 và T1–T2.

## ADR-004 · Tài khoản và quyền · Đã chọn

Mỗi người có dữ liệu riêng nên chọn Multi-user với ASP.NET Core Identity thay cho một hồ sơ dùng chung. Identity phụ trách xác thực. Ứng dụng phải giới hạn truy vấn theo tài khoản cho cả khoản trả và dữ liệu tổng hợp. Hệ quả là cần thêm thời gian kiểm tra AC-19–21 với hai tài khoản. [Ranh giới dữ liệu](security-and-risks.md).

## ADR-005 · Nhắc hạn trong ứng dụng · Đã chọn

Hai mốc có thể khác nhau. Hiện hai nhãn độc lập khi mở ứng dụng, mặc định trước 7 ngày. So với gửi email ngay trong MVP, cách này tránh vận hành lịch gửi nhưng có thể bỏ lỡ khi người dùng không mở app. Kiểm tra AC-15–18 và hỏi lại về kênh nhắc khi dùng thử. Xem xét email sau MVP.

## Quyết định D1–D7

| ID | Đã chọn | Hệ quả cần biết |
| --- | --- | --- |
| D1 | Duyệt ADR-001 | Dùng chung hệ quản trị SQL Server cho kiểm thử tích hợp và demo, tách database |
| D2 | Duyệt ADR-002 và ADR-003 | Một Web, một Tests, số dư tính từ lịch sử. Cần chống xung đột khi ghi |
| D3 | Cho trả gộp trong một hồ sơ, không phân bổ chéo | Một lần trả tạo một dòng, không tự đếm số đợt |
| D4 | Duyệt chi tiết BR-17–18 | Nếu nhập tiền kỳ tới thì cần hạn, số tiền dương và không vượt số dư. Sau thay đổi, xác nhận lại hoặc bỏ trống |
| D5 | Cho hủy khoản ghi nhầm có xác nhận và giữ dấu vết | Thêm trạng thái hủy, quyền và test tính lại số dư. Nếu hoãn, chưa thể sửa lỗi ghi trùng cả dòng |
| D6 | Dùng mã riêng cho mỗi lần gửi mới để chống ghi lặp | Cần ràng buộc duy nhất theo kỳ và mã gửi. Hai lần trả thật cùng số tiền vẫn hợp lệ |
| D7 | Demo local bằng hai tài khoản giả lập | Chưa phát hành Internet. Nếu cần thử từ xa, đánh giá lại hosting và bảo vệ dữ liệu trước |

D5 và D6 đã được phản ánh trong [ERD](system-design.md) và [BR-19–20, AC-25–28](../02-product/business-rules.md). Migration đầu tiên chỉ gồm Identity và kỳ dịch vụ.
