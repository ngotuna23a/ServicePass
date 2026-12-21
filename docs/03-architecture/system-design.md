# Thiết kế ServicePass · C4 và ERD

[arc42](overview.md) · [Business Rules](../02-product/business-rules.md) · [User Stories](../02-product/user-stories.md)

**Dự thảo để review.** Đã chốt tài khoản riêng và ASP.NET Core Identity. Đã chọn MVC, EF Core và SQL Server 2022. Sơ đồ là thiết kế trước triển khai. Migration đầu tiên có Identity và ServicePeriods. Bản đầu đã chạy trên SQL Server Express. Migration AddPayments thêm Payments với RequestId kiểu uniqueidentifier. CancelledAt vẫn là dự kiến.

## C4 cấp 1 · System Context

```mermaid
flowchart LR
  V["Nhà cung cấp dịch vụ"] -->|"Cung cấp thông tin ngoài ứng dụng"| U["Người quản lý nhiều gói"]
  U -->|"Nhập gói và khoản đã trả"| S["ServicePass · Ứng dụng web"]
  S -->|"Trả về hạn dùng, hạn trả và số dư riêng"| U
```

Người dùng thanh toán trực tiếp bên ngoài hệ thống. Không có API của nhà cung cấp hoặc ngân hàng trong P0.

## C4 cấp 2 · Containers

```mermaid
flowchart LR
  U["Người dùng qua trình duyệt"]
  subgraph SP["ServicePass"]
    W["Web · ASP.NET Core MVC và Identity"]
    D[("SQL Server · Tài khoản, dịch vụ và khoản trả")]
    W -->|"EF Core · Đọc và ghi"| D
  end
  U -->|"HTTPS · Đăng nhập và quản lý hồ sơ"| W
```

Một ứng dụng web xử lý cả giao diện và nghiệp vụ để giảm công sức triển khai trong 14 ngày. Identity xác thực tài khoản. Ứng dụng kiểm tra quyền đối với từng dữ liệu nghiệp vụ. P0 tính cảnh báo khi mở trang, chưa cần tác vụ gửi email.

## ERD logic

```mermaid
erDiagram
  USER ||--o{ SERVICE_PERIOD : owns
  SERVICE_PERIOD ||--o{ PAYMENT : records
  USER {
    string Id PK
  }
  SERVICE_PERIOD {
    int Id PK
    string OwnerId FK
    string Name
    string Provider
    string Category
    date StartDate
    date EndDate
    decimal TotalFee
    binary RowVersion
    date NextDueDate
    decimal NextPaymentAmount
  }
  PAYMENT {
    int Id PK
    int ServicePeriodId FK
    date PaidOn
    decimal Amount
    datetime CancelledAt
    string RequestId
  }
```

- USER đại diện tài khoản Identity. Sơ đồ lược bỏ các bảng phụ của Identity. Mỗi kỳ có đúng một chủ, mỗi khoản trả thuộc đúng một kỳ.
- Provider, Category, NextDueDate và NextPaymentAmount có thể trống. Mỗi kỳ định kỳ được tạo độc lập. Hai kỳ cùng tên không dùng chung lịch sử.
- Đề xuất dùng decimal(18,0) cho VND và date cho ngày. Đặt ràng buộc ngày bắt đầu không sau ngày cuối, phí và khoản trả dương. Tính số dư, trạng thái và cảnh báo khi đọc.
- Đề xuất lập chỉ mục theo OwnerId và EndDate để xem danh sách, theo ServicePeriodId và PaidOn để tra lịch sử. Kiểm chứng bằng truy vấn thực khi triển khai.

## Luồng lưu an toàn dự kiến

1. Lấy mã tài khoản từ phiên đăng nhập. Khi tạo kỳ, gán chủ sở hữu trên server. Khi đọc hoặc sửa, giới hạn truy vấn theo chủ và mã kỳ. Tra khoản trả qua kỳ tương ứng.
2. Đọc lại tổng đã trả trong giao dịch. Khi sửa, trừ khoản cũ rồi cộng khoản thay thế. Kiểm tra BR-03–11 và BR-17–18 trước khi lưu.
3. Lưu khoản và các trường kỳ tới cùng nhau. Đề xuất kiểm soát cập nhật đồng thời trên hồ sơ kỳ bằng phiên bản bản ghi. Mỗi thay đổi khoản trả phải cập nhật phiên bản của kỳ. Khi xung đột, hủy giao dịch và yêu cầu tải lại.

## Bài kiểm tra trước demo

- Dùng hai tài khoản giả lập, mỗi bên có một khóa cùng tên. Chạy AC-19–21 cả trên danh sách và qua yêu cầu trực tiếp. Kiểm tra cả số tổng và cảnh báo.
- Mở hai tab cùng hồ sơ còn thiếu một triệu. Mỗi tab ghi 700.000 đồng. Mong đợi chỉ một lần thành công, số dư 300.000 đồng và lịch sử không trùng.
- Chạy AC-22–24 với số tiền kỳ tới có và không có giá trị. Mở lại để đối chiếu. Chưa có kết quả chạy.

## Ràng buộc dữ liệu đề xuất cho ADR-001–003

| Thành phần | Kiểm tra tại nơi lưu | Kiểm tra qua ứng dụng và giao dịch |
| --- | --- | --- |
| Tài khoản và kỳ | OwnerId bắt buộc, tham chiếu tài khoản tồn tại | Lấy chủ từ phiên. Lọc theo chủ trước cả khi tổng hợp |
| Kỳ dịch vụ | Tên bắt buộc, tổng phí dương, ngày đầu không sau ngày cuối | Khi giảm phí, đọc lại tổng đã ghi và từ chối nếu số dư âm |
| Khoản trả | Khóa ngoại tới đúng kỳ, số tiền dương, ngày trả bắt buộc | Đọc theo chủ và kỳ, kiểm tra tổng sau thay đổi và phiên bản hồ sơ |
| Kỳ tới | Cho phép trống. Có tiền thì bắt buộc có hạn và tiền dương | So sánh với số dư mới và xóa cả hai trường khi trả đủ |

Đề xuất chặn xóa dây chuyền lịch sử khi xóa kỳ hoặc tài khoản. Chưa có chức năng xóa tài khoản trong P0. Khóa ngoại không tự kiểm tra quyền người đang đăng nhập.

RowVersion là phương án kiểm soát đồng thời trên kỳ. Khi ghi, sửa hoặc hủy khoản, cập nhật cả kỳ trong cùng giao dịch. CancelledAt để trống khi khoản còn hiệu lực. Khi hủy, giữ dòng với thời điểm hủy và loại khỏi tổng.

Đặt ràng buộc duy nhất ghép ServicePeriodId với RequestId. Cùng mã và nội dung thì trả kết quả đã ghi, khác nội dung thì từ chối. Luôn kiểm tra chủ sở hữu trước khi đối chiếu. Đề xuất lưu dấu nhận diện nội dung gốc để đối chiếu cả khi khoản đã được sửa. Không tạo lại khoản đã hủy khi phát lại yêu cầu cũ.

[Xem D1–D7 và các lựa chọn thay thế](decisions.md) · [Kiểm thử T1–T6](../05-testing/strategy.md)
