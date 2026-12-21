# Cấu trúc Solution và Coding Conventions

[ADR-002](decisions.md) · [Thiết kế dữ liệu](system-design.md) · [Quy ước hiện hành](../../AGENTS.md)

**Cấu trúc đã chọn** · Đã tạo [Solution](../../ServicePass.slnx) gồm ServicePass.Web và ServicePass.Tests. Ba lớp là cách chia trách nhiệm trong cùng ứng dụng. Chỉ Web cần triển khai.

| Thành phần dự kiến | Trách nhiệm | Giới hạn |
| --- | --- | --- |
| ServicePass.Web/Controllers | Nhận HTTP, xác định tài khoản, kiểm tra dữ liệu đầu vào và trả kết quả | Không tính số dư hoặc nhận OwnerId từ form |
| ServicePass.Web/Views, ViewModels, wwwroot | Hiển thị form, lỗi và hai nhãn. Chỉ đưa ra các trường được xem hoặc sửa | Không dùng entity dữ liệu làm form cập nhật trực tiếp |
| ServicePass.Web/Models, Services | Quy tắc tiền, ngày và điều phối ghi một khoản | Phép tính nhận dữ liệu và ngày tham chiếu rõ ràng để test độc lập |
| ServicePass.Web/Data | DbContext, ánh xạ, truy vấn có phạm vi, giao dịch, migration | Không tự quyết định có gia hạn hoặc xóa lịch sử |
| ServicePass.Tests/Unit | Kiểm tra số dư và ngày biên | Không cần database |
| ServicePass.Tests/Integration | Kiểm tra truy cập, lưu và đọc lại qua ứng dụng | Chỉ dùng database thử nghiệm |

## Ví dụ phân chia một yêu cầu

Khi người dùng sửa khoản đã ghi, controller lấy tài khoản từ phiên và nhận số tiền thay thế. Service yêu cầu đọc đúng khoản thuộc kỳ của người đó, kiểm tra lại tổng, số dư và dữ liệu kỳ tới. Lớp dữ liệu lưu các thay đổi trong một giao dịch. Nếu hồ sơ đã thay đổi, trả về yêu cầu tải lại. View hiển thị kết quả sau khi lưu thành công.

## Checklist khi review C#

- Dùng PascalCase cho type, property và method. Dùng camelCase cho biến cục bộ và tham số, _camelCase cho private instance field. Tên interface bắt đầu bằng I, method trả về Task có hậu tố Async.
- Tên mô tả nghiệp vụ, chẳng hạn RemainingBalance và NextPaymentAmount. Dùng decimal cho VND, ngày theo lịch Việt Nam, thử truyền ngày vào hàm tính cảnh báo.
- Một nơi tính số dư theo BR-05. Không lặp công thức trong Razor và controller. Chỉ thêm interface hoặc Design Pattern khi có nhu cầu cụ thể.
- Mỗi thay đổi nghiệp vụ nêu ID của quy tắc, tình huống kiểm tra, kết quả và giới hạn. Không đưa thông tin riêng vào log hay Git.
