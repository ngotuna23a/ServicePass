# ServicePass

**Học kiến thức nền** · [7 chủ đề độc lập](docs/01-learning/overview.md) · [10 Design Patterns kèm 10 sơ đồ](docs/01-learning/design-patterns.md)

## Project Summary

**ServicePass — Quản lý thời hạn dịch vụ và thanh toán cá nhân**

Ngày phải trả tiền cho một dịch vụ có thể đến trước ngày hết hạn sử dụng. ServicePass là ứng dụng Web được đề xuất để giúp cá nhân trả lời ba câu hỏi trong cùng một hồ sơ. **Dịch vụ còn hạn đến khi nào? Còn phải trả bao nhiêu? Khi nào đến hạn trả?**

| Hạng mục | Thông tin |
| --- | --- |
| Current phase | Implementation · Ghi nhận thanh toán và cảnh báo |
| Project status | Owner confirmed · Pending mentor review |
| Project duration | Dự kiến 14 ngày, 3–4 giờ/ngày |
| Hình thức | Dự án cá nhân, 1 developer, repository public trên GitHub |
| Learning objectives | Học Software Engineering, thực hành C# và giải thích lựa chọn kỹ thuật bằng bằng chứng |
| Kết quả hiện có | Giao diện tiếng Việt, đăng ký và đăng nhập, thêm, xem và sửa kỳ dịch vụ. Ghi khoản trả, tra lịch sử, xem số dư và hai hạn riêng. 29 unit test đạt |

## Chạy bản đầu tiên trên Windows

Cần .NET 10 SDK và SQL Server LocalDB hoặc SQL Server 2022. Mở PowerShell tại thư mục chứa [ServicePass.slnx](ServicePass.slnx). Mặc định dùng LocalDB. Nếu dùng SQL Server 2022, bỏ dấu `#` trước dòng cấu hình kết nối và thay `localhost` bằng tên instance trong SSMS nếu cần. Chỉ dùng database thử nghiệm riêng.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
# $env:ConnectionStrings__ServicePass = 'Server=localhost;Database=ServicePassDev;Trusted_Connection=True;TrustServerCertificate=True'
dotnet tool restore
dotnet restore ServicePass.slnx
dotnet ef database update --project ServicePass.Web --startup-project ServicePass.Web
dotnet run --project ServicePass.Web --launch-profile ServicePass
```

Lệnh update tạo hoặc cập nhật database ServicePassDev. Truy cập [localhost](https://localhost:7236). Nếu máy chưa tin cậy chứng chỉ HTTPS local, chạy `dotnet dev-certs https --trust`. Khi dùng biến môi trường, chạy ứng dụng trong cùng cửa sổ PowerShell.

**Thử trong 2 phút.** Đăng ký tài khoản giả lập, thêm “Khóa A” với tổng phí 3.000.000 đồng, hạn trả trước ngày hết hạn sử dụng và số tiền kỳ tới 500.000 đồng. Sửa ngày hết hạn rồi đăng nhập lại để đối chiếu hai ngày. Số tiền kỳ tới chỉ là dự kiến. Chọn **Ghi khoản trả và xem lịch sử**, ghi 500.000 đồng và kiểm tra số dư 2.500.000 đồng. Khi trả đủ, hạn chờ được xóa. Bản này chưa hỗ trợ sửa, hủy khoản trả hoặc gửi thông báo ngoài ứng dụng.

**Nâng cấp từ bản đầu.** Dừng ứng dụng và chạy lại lệnh database update ở trên trên đúng instance. Migration `AddPayments` thêm bảng Payments. Các gói cũ khởi đầu với 0 đồng được ghi nhận. Hãy nhập khoản thực trả nếu có. Hạn ngoài kỳ sử dụng cần xác nhận khi lưu. [Xem Issue #7](https://github.com/ngotuna23a/ServicePass/issues/7).

**Trọng tâm review** là mức độ thực tế của vấn đề, giá trị của việc theo dõi hai loại hạn và phạm vi phù hợp cho 14 ngày. [Xem câu hỏi dành cho mentor](#13-open-questions-for-mentor).

**Chủ dự án xác nhận ngày 21/12/2026** · Ưu tiên cá nhân quản lý nhiều dịch vụ trả phí. Mỗi tài khoản có dữ liệu riêng. [Xem thiết kế C4 và ERD dự kiến](docs/03-architecture/system-design.md). Mentor chưa phản hồi.

[Xem 4 màn hình](docs/02-product/user-flow.md) · [Đánh giá và chọn đề tài](docs/02-product/topic-selection.md) · [Mind Map ServicePass](docs/02-product/maps/servicepass.svg) · [So sánh 6 phương án](docs/02-product/desk-research.md) · [21 Business Rules](docs/02-product/business-rules.md)

## Table of Contents

| Đề tài và phạm vi | Kế hoạch và đánh giá |
| --- | --- |
| [1. Project Introduction](#1-project-introduction) | [8. Technology Stack](#8-technology-stack) |
| [2. Target Users and Pain Points](#2-target-users-and-pain-points) | [9. Learning and Research](#9-learning-and-research) |
| [3. Proposed Solution](#3-proposed-solution) | [10. Expected Outcomes and Success Criteria](#10-expected-outcomes-and-success-criteria) |
| [4. Product Research](#4-product-research) | [11. Project Progress](#11-project-progress) |
| [5. Proposed MVP Scope](#5-proposed-mvp-scope) | [12. Documentation Index](#12-documentation-index) |
| [6. Core Features](#6-core-features) | [13. Open Questions for Mentor](#13-open-questions-for-mentor) |
| [7. Feasibility and Limitations](#7-feasibility-and-limitations) | [14. References](#14-references) |

## 1. Project Introduction

### Background

Gói gym, khóa học online và các subscription cá nhân có thể có thời hạn sử dụng và lịch thanh toán khác nhau. Với dịch vụ trả nhiều đợt, ngày hết quyền sử dụng và ngày đến hạn trả tiền là hai mốc riêng.

### Motivation

Đề tài tạo cơ hội học cách đi từ một tình huống đời thường đến yêu cầu có thể kiểm thử. Người học sẽ phải làm rõ ý nghĩa của ngày, số tiền và trạng thái trước khi chọn cách triển khai bằng C#.

### Problem Statement

**Hypothesis** — Khi thông tin nằm rải rác trong tin nhắn, hóa đơn và lịch cá nhân, người dùng có thể nhầm hai loại hạn hoặc phải cộng lại nhiều khoản để biết số dư. Chưa rõ khó khăn này xảy ra thường xuyên đến đâu và có đáng để người dùng nhập dữ liệu thủ công hay không.

### Project Objectives

- **Nghiên cứu** — Xác định ai gặp vấn đề, họ đang xử lý ra sao và bằng chứng nào đủ để chọn đề tài.
- **Học tập** — Thực hành phân tích, thiết kế và đánh giá chất lượng. Trình bày được lý do chọn hoặc bỏ một kỹ thuật.
- **Sản phẩm** — Xây dựng một luồng cá nhân có thể demo từ ghi nhận dịch vụ đến kiểm tra hạn và số tiền còn phải trả.

## 2. Target Users and Pain Points

Ưu tiên thử với người quản lý nhiều gói, đối chiếu với người chỉ dùng một gói. Nhóm từ 4 gói trở lên mới có 3 phản hồi.

| Nhóm người dùng | Pain Point giả định | Điều cần kiểm chứng |
| --- | --- | --- |
| Người mua gói gym hoặc khóa học có thời hạn | Khó nhớ ngày hết quyền sử dụng | Họ tra cứu hạn bằng cách nào và có từng bỏ lỡ không? |
| Người dùng nhiều subscription cá nhân | Phải mở nhiều nơi để biết dịch vụ nào sắp hết hạn | Việc xem chung có giúp họ quyết định sớm hơn không? |
| Người trả phí dịch vụ theo đợt | Khó đối chiếu số dư và phân biệt ngày trả với ngày hết hạn | Họ có cần xem cả hai mốc khi lập kế hoạch chi tiêu không? |

> **Tình huống minh họa, dữ liệu giả lập.** Một khóa học giá 3.000.000 đồng, đã trả hai đợt 800.000 đồng và 1.200.000 đồng. Đợt cuối đến hạn ngày 15/09, quyền học kéo dài đến 30/11. Nếu chỉ ghi ngày kết thúc khóa học, người học có thể bỏ sót khoản 1.000.000 đồng cần trả trước đó.

## 3. Proposed Solution

Cho phép người dùng ghi nhận một dịch vụ và cập nhật các khoản đã trả trong cùng hồ sơ.

| Nhóm thông tin | Dữ liệu dự kiến |
| --- | --- |
| Dịch vụ | Tên, nhà cung cấp và loại tùy chọn, trạng thái tính từ ngày |
| Thời hạn | Start date, Expiration date, Payment due date nếu có |
| Thanh toán | Total amount, Paid amount, Remaining balance, Payment history |

**Luồng sử dụng dự kiến**

1. Nhập tên, ngày bắt đầu, ngày cuối và tổng phí của một kỳ. Thêm hạn trả nếu biết.
2. Ghi từng khoản đã trả. Hệ thống dự kiến tổng hợp lịch sử để tính số còn lại.
3. Mở lại hồ sơ để xem trạng thái sử dụng, số dư và ngày đến hạn thanh toán.
4. Kiểm tra riêng cảnh báo sử dụng và thanh toán trong ứng dụng. Người dùng tự quyết định hành động tiếp theo.

### Điểm khác biệt cần kiểm chứng

Với học viên trả phí tại nhiều trung tâm, ServicePass đề xuất gom các khóa vào một danh sách cá nhân. Mỗi hồ sơ tách **trạng thái sử dụng** khỏi **trạng thái thanh toán** và cho phép ghi các khoản có giá trị khác nhau.

- Khi trả đủ ngày 15/09, học viên vẫn thấy quyền học còn đến hết 30/11.
- Nếu khóa đã hết hạn nhưng còn nợ, hồ sơ vẫn giữ số dư và lịch sử. Tổng còn nợ có thể khác số phải đóng ở kỳ tiếp theo.

Lợi ích cần đo là số lần phải chuyển ứng dụng để tra cứu so với công sức nhập từng khoản. [Xem 21 Business Rules và 30 tình huống kiểm tra](docs/02-product/business-rules.md).

## 4. Product Research

**[Khảo sát sơ bộ ngày 21/12/2026](docs/02-product/survey-2026-12-21.md)** · 12/15 phiếu ghi nhận ít nhất một sự cố. 10 chọn nhắc hết hạn, 7 chọn nhắc thanh toán và 9 sẵn sàng nhập nếu đơn giản. Chưa kiểm chứng kênh nhắc hoặc khả năng duy trì.

| Nội dung | Trạng thái | Việc cần làm |
| --- | --- | --- |
| User Research | 15 phản hồi thăm dò | Xác định nhóm người dùng, hoàn cảnh phát sinh vấn đề và hậu quả |
| Existing Solutions | Đã đối chiếu 6 phương án qua nguồn công khai | Ưu tiên Payment Calendar. Sheets và Calendar chỉ làm mốc so sánh |
| Competitor Analysis | Đã đọc mô tả, chưa dùng thử | Dùng cùng kịch bản trả nhiều đợt để đối chiếu cách thể hiện hai mốc ngày, số dư và thao tác cần thiết |
| Differentiation | Hypothesis | Kiểm tra lợi ích của việc xem cả thời hạn và nghĩa vụ thanh toán trong một hồ sơ cá nhân |

**Kết quả đối chiếu sơ bộ** — Google Calendar, Google Sheets, Bobby và Sổ Thu Chi MISA giải quyết từng phần của bài toán. Payment Calendar đã hỗ trợ trả góp và subscription. Thinkific cho phép xem hạn học và giao dịch trong chi tiết đơn hàng. Nếu học viên đã tra cứu thuận tiện tại một cổng duy nhất, họ có thể không cần nhập lại dữ liệu. [Bảng so sánh, nguồn và kịch bản dùng thử](docs/02-product/desk-research.md).

**Research Questions**

- Lần gần nhất người dùng cần đối chiếu hạn và số tiền, họ thực hiện những bước nào?
- Bước nào gây nhầm lẫn và hậu quả cụ thể là gì?
- Khi nào cách làm hiện tại đã đủ tốt để người dùng không cần thêm một ứng dụng?

**Kế hoạch kiểm chứng** — Dùng [15 phản hồi tổng hợp](docs/02-product/survey-2026-12-21.md) và [đối chiếu sản phẩm](docs/02-product/desk-research.md). Không tổ chức phỏng vấn trong MVP. Tự thử chỉ kiểm tra chức năng. Chưa thể kết luận người dùng sẽ duy trì nhập liệu.

## 5. Proposed MVP Scope

**Đã chọn P0 cho 14 ngày.** Hỗ trợ trả một lần, nhiều đợt hoặc nhập thủ công từng kỳ. Cho phép nhập số tiền kỳ tới nếu biết và sửa hoặc hủy khoản đã ghi sau xác nhận, giữ dấu vết và chống gửi lặp. Cả hai loại hạn mặc định cảnh báo trước 7 ngày trong app. Email để sau MVP. P1 và P2 vẫn là đề xuất.

| Priority | Phạm vi |
| --- | --- |
| P0 | Accounts, Service Management, Payment Management, Basic Expiration Reminder, Payment Reminder, Essential Data Persistence, Input Validation |
| P1 | Dashboard, Search and Filtering, Enhanced Payment History, nhắc trước gia hạn, theo dõi buổi |
| P2 | Advanced Data Management, Email Notification, Push Notification, Export, Advanced Analytics |

Số dư chỉ tính khoản còn thiếu với nhà cung cấp trong kỳ đang theo dõi. Không suy ra số tiền kỳ tới hoặc số kỳ còn lại từ một ngày đến hạn.

**Out of Scope** — Khoản vay ngân hàng, tự chia lịch trả, Online payment integration, Automatic renewal, AI integration, Mobile application, Điểm danh tự động và Microservices.

## 6. Core Features

| Feature | Description | User Value | Priority | Status |
| --- | --- | --- | --- | --- |
| Accounts | Đăng ký, đăng nhập và đăng xuất qua ASP.NET Core Identity | Chỉ truy cập dữ liệu của mình | P0 | Selected |
| Service Management | Thêm, xem, sửa dịch vụ và thời hạn. Trạng thái được tính theo ngày | Tra cứu quyền sử dụng | P0 | Selected |
| Payment Management | Ghi từng khoản thủ công, xem lịch sử, số dư, hạn và số tiền kỳ tới nếu biết | Đối chiếu khoản còn phải trả | P0 | Selected |
| Basic Expiration Reminder | Đánh dấu dịch vụ sắp hết hạn ngay trong danh sách | Nhận biết hạn khi mở ứng dụng | P0 | Selected |
| Payment Reminder | Đánh dấu sắp đến hạn, đến hạn hôm nay hoặc quá hạn nếu còn thiếu và biết ngày trả | Phân biệt với hạn dùng | P0 | Selected |
| Essential Data Persistence | Lưu và đọc lại dịch vụ cùng các khoản đã ghi | Tiếp tục theo dõi giữa các lần sử dụng | P0 | Selected |
| Input Validation | Kiểm tra trường bắt buộc, thứ tự ngày và số tiền | Giảm sai sót khi nhập | P0 | Selected |
| Dashboard | Tổng hợp dịch vụ và khoản còn phải trả | Nắm tình hình chung | P1 | Proposed |
| Search and Filtering | Tìm theo tên, lọc theo trạng thái | Tra cứu nhanh khi danh sách dài | P1 | Proposed |
| Enhanced Payment History | Lọc lịch sử theo khoảng thời gian và đối chiếu các đợt | Rà soát khoản đã trả theo kỳ | P1 | Proposed |
| Renewal Reminder | Nhắc trước ngày gia hạn do người dùng nhập | Có thời gian xem xét hủy | P1 | Proposed |
| Session Tracking | Ghi số buổi theo điều kiện từng gói | Phân biệt buổi với ngày còn lại | P1 | Proposed |
| Advanced Data Management | Quản lý nhiều bản ghi cùng lúc | Giảm thao tác lặp | P2 | Proposed |
| Email Notification | Gửi nhắc hạn qua email | Xem nhắc nhở ngoài ứng dụng | P2 | Proposed |
| Push Notification | Gửi thông báo qua trình duyệt khi được phép | Nhận thông báo trên thiết bị | P2 | Proposed |
| Export | Xuất bản ghi để dùng trong công cụ khác | Tự lưu và đối chiếu dữ liệu | P2 | Proposed |
| Advanced Analytics | Phân tích chi phí qua nhiều kỳ | Nhận biết thay đổi chi tiêu | P2 | Proposed |

**Giới hạn MVP** — P0 chỉ hiện cảnh báo khi mở ứng dụng. Lịch sử cơ bản nằm trong Payment Management. Với gói định kỳ, chỉ theo dõi một kỳ có ngày cuối và phí xác định. Chưa tự tạo kỳ mới. [Căn cứ ưu tiên và các lựa chọn mở](docs/02-product/user-stories.md).

## 7. Feasibility and Limitations

**Giới hạn của MVP** — Người dùng tự ghi các khoản đã trả. Thiếu một lần nhập sẽ làm sai số dư vì chưa có đồng bộ với nhà cung cấp. Ứng dụng chỉ lưu một hạn trả tiếp theo, chưa tự chia lịch trả và chưa gửi thông báo khi đóng ứng dụng. Một bảng tính có thể đã đáp ứng đủ nhu cầu này.

Đã có [bản mẫu tĩnh trước và sau thanh toán](docs/02-product/walkthrough.md). Bản chạy local hiện chỉ có hồ sơ dịch vụ. Chưa thử với người dùng.

### Kế hoạch 14 ngày dự kiến

Ngày 1 tính từ khi thống nhất bắt đầu đợt triển khai. Chưa ấn định ngày lịch. Dự trù 49 giờ, gồm cả học và kiểm thử.

| Ngày | Giờ | Kết quả cần có |
| --- | ---: | --- |
| 1–2 | 7 | Thử bản mẫu, ghi giới hạn bằng chứng, rà soát thiết kế dữ liệu và quyền truy cập |
| 3–5 | 11 | Thiết lập Identity, tạo và xem hồ sơ theo tài khoản |
| 6–7 | 7 | Demo tạo, sửa và mở lại hồ sơ. Kiểm tra cách ly hai tài khoản |
| 8–10 | 10 | Ghi khoản trả, kiểm tra số dư, hạn trả và trường hợp nhập sai theo phạm vi duyệt |
| 11–12 | 7 | Kiểm tra cảnh báo ngày biên, dữ liệu sau khởi động lại và các tình huống P0, gồm kiểm tra truy cập chéo |
| 13–14 | 7 | Sửa lỗi, cập nhật arc42, ghi kết quả thực tế và demo luồng trước/sau thanh toán |

| Khía cạnh | Đánh giá và rủi ro | Mitigation |
| --- | --- | --- |
| Technical Feasibility | Nhập liệu, tính số dư và so sánh ngày có thể chia thành các bài toán nhỏ. Tích hợp Web và lưu trữ còn chưa được thử. | Khi được duyệt, kiểm tra sớm một luồng ghi và đọc lại dữ liệu |
| Time Feasibility | 14 ngày tương đương 42–56 giờ cho cả học, nghiên cứu, phát triển và kiểm thử. Thời gian dành cho code phụ thuộc kết quả chọn đề tài. | Ưu tiên một kịch bản P0, dành thời gian kiểm tra trước khi mở rộng |
| Resource Constraints | Một developer mới học C# phải tự thiết kế, viết code và kiểm thử | Dùng dữ liệu giả lập, giới hạn số màn hình, tận dụng công cụ quen thuộc |
| Business Feasibility | Chưa rõ nhu cầu đủ thường xuyên để duy trì thói quen nhập liệu | So sánh với cách làm hiện tại và hỏi về những lần người dùng từng bỏ ghi chép |

**Scope Reduction Strategy** — Hoãn P2, sau đó bỏ P1 nếu thiếu thời gian. Nếu P0 vẫn quá rộng, đề nghị mentor giới hạn đối tượng vào một loại dịch vụ trả nhiều đợt và dùng một mốc nhắc hạn cố định. Giữ kiểm tra dữ liệu, lưu trữ và kiểm thử luồng chính. Mọi thay đổi P0 cần được xem xét lại.

## 8. Technology Stack

[7 quyết định đã xác nhận](docs/03-architecture/decisions.md) · [Cấu trúc Solution dự kiến](docs/03-architecture/project-structure.md)

Đã chọn ASP.NET Core Identity cho đăng ký và đăng nhập. Đã chốt MVC, EF Core, SQL Server 2022 và xUnit theo [arc42](docs/03-architecture/overview.md). Demo local bằng hai tài khoản giả lập. Multi-user làm tăng thời gian kiểm thử trong ngân sách 49 giờ.

| Công nghệ hoặc công cụ | Lý do lựa chọn |
| --- | --- |
| C# | Rèn lập trình hướng đối tượng và mô hình hóa quy tắc ngày, tiền |
| .NET 10 LTS | Dùng một nền tảng chung cho ứng dụng và bài tập C# |
| ASP.NET Core MVC | Tổ chức xử lý yêu cầu Web theo trách nhiệm của Model, View và Controller |
| Razor Views | Tạo biểu mẫu và trang hiển thị từ phía server |
| Bootstrap 5 | Giảm thời gian tự thiết kế bố cục, bảng và biểu mẫu |
| SQL Server 2022 | Thực hành mô hình quan hệ giữa dịch vụ và các khoản thanh toán |
| Entity Framework Core | Ánh xạ đối tượng C# với dữ liệu và thực hành truy vấn |
| xUnit | Kiểm tra quy tắc tính số dư và các trường hợp biên về ngày |
| GitHub | Quản lý phiên bản, bằng chứng học tập và phản hồi của mentor |
| Visual Studio 2026 | Phát triển và debug C# trong môi trường Windows dự kiến |
| XMind | Phân rã đề tài theo Top-down Approach và chỉ ra những giả định cần kiểm tra |

## 9. Learning and Research

| Chủ đề | Mục tiêu học |
| --- | --- |
| [Top-down Approach using XMind](docs/01-learning/top-down.md) | Phân rã từ nhu cầu đến câu hỏi, luồng và công việc có thể kiểm tra |
| [Product Research](docs/01-learning/product-research.md) | Phân biệt giả định với bằng chứng và đánh giá phương án thay thế |
| [Clean Code](docs/01-learning/clean-code.md) | Đặt tên rõ nghĩa, chia method và kiểm tra hành vi sau refactor |
| [Code Quality](docs/01-learning/code-quality.md) | Tự review tính đúng, khả năng đọc và khả năng kiểm thử |
| [SOLID Principles](docs/01-learning/solid.md) | Giải thích năm nguyên tắc và cân nhắc chi phí tách trách nhiệm |
| [10 Design Patterns](docs/01-learning/design-patterns.md) | So sánh từng pattern với giải pháp đơn giản hơn, xác định khi nào nên dùng hoặc bỏ qua |
| [Autonomy at Work](docs/01-learning/autonomy.md) | Tự lập kế hoạch, xử lý trở ngại và biết khi nào cần xin ý kiến |
| arc42 | Duy trì tài liệu kiến trúc theo giai đoạn, giải thích quyết định và gắn với bằng chứng kiểm tra |
| C4 Model | Chọn mức sơ đồ phù hợp để giải thích ranh giới hệ thống và các thành phần chính |

### Kỹ năng triển khai và kiểm chứng · kế hoạch

Các nhóm dưới đây là mục tiêu tự học. Kết quả kiểm thử ứng dụng được ghi riêng trong tài liệu kiểm thử.

| Nhóm | Mục tiêu học |
| --- | --- |
| [C# and ASP.NET Core MVC](docs/01-learning/README.md#c-và-mvc) | Giải thích OOP, Collections, LINQ, Exception Handling, Dependency Injection và luồng yêu cầu MVC. |
| [Requirements and Acceptance Criteria](docs/01-learning/README.md#requirements-và-acceptance-criteria) | Chuyển yêu cầu thành luồng chính, quy tắc và tình huống Given/When/Then. |
| [Database Design and EF Core](docs/01-learning/README.md#database-design-và-ef-core) | Mô tả quan hệ dữ liệu, ràng buộc, Migrations và cách lưu rồi đọc lại. |
| [Testing and Debugging](docs/01-learning/README.md#testing-và-debugging) | Chọn Unit Test, Integration Test và kiểm tra giao diện phù hợp với từng hành vi. |
| [Git and Code Review](docs/01-learning/README.md#git-và-code-review) | Đọc diff, tạo commit có ý nghĩa và review một thay đổi trước khi đưa lên main. |
| [CI and Deployment](docs/01-learning/README.md#ci-và-deployment) | Tự động build/test và mô tả cách cài đặt, chạy, triển khai bản demo. |

[Xem Mind Map tổng quan](docs/01-learning/maps/overview.svg) · [Cách phân rã Top-down](docs/01-learning/top-down.md)

Các bài đọc trên là tài liệu tham khảo. Ma trận bên dưới dành cho kết quả tự nghiên cứu và thực hành có thể kiểm tra.

### Learning Progress Matrix

Dấu **—** nghĩa là chưa có bằng chứng được ghi nhận. Các cột được đánh giá độc lập theo [kế hoạch học tập](docs/01-learning/README.md). Cột Applied dành cho giai đoạn vận dụng. Với Design Pattern không phù hợp, có thể ghi **Không áp dụng** kèm lý do trong Evidence. Bài đọc và sơ đồ minh họa chưa phải kết quả tự học.

| Topic | Research | Practice | Applied | Evidence |
| --- | --- | --- | --- | --- |
| Top-down Approach using XMind | — | — | — | — |
| Product Research | Khảo sát sơ bộ | — | — | [15 phản hồi tổng hợp](docs/02-product/survey-2026-12-21.md) |
| Clean Code | — | — | — | — |
| Code Quality | — | — | — | — |
| SOLID Principles | — | — | — | — |
| Singleton | — | — | — | — |
| Factory Method | — | — | — | — |
| Builder | — | — | — | — |
| Adapter | — | — | — | — |
| Facade | — | — | — | — |
| Decorator | — | — | — | — |
| Strategy | — | — | — | — |
| Observer | — | — | — | — |
| Command | — | — | — | — |
| State | — | — | — | — |
| Autonomy at Work | — | — | — | — |
| arc42 | — | — | — | — |
| C4 Model | — | — | — | — |
| C# and ASP.NET Core MVC | — | — | — | — |
| Requirements and Acceptance Criteria | — | — | — | — |
| Database Design and EF Core | — | — | — | — |
| Testing and Debugging | — | — | — | — |
| Git and Code Review | — | — | — | — |
| CI and Deployment | — | — | — | — |

## 10. Expected Outcomes and Success Criteria

| Kết quả dự kiến | Tiêu chí đánh giá |
| --- | --- |
| Learning outcomes | Người học tự giải thích được chủ đề, minh họa bằng bài làm và nêu giới hạn. Mỗi pattern có nhận xét riêng về khả năng áp dụng. |
| Product outcomes | Có bằng chứng về tình huống sử dụng, cách xử lý hiện tại và lý do giữ, thu hẹp hoặc thay đổi đề tài. |
| Documentation quality | Mentor có thể đi từ nhận định đến nguồn hoặc bài thực hành, mở được các link và phân biệt kế hoạch với kết quả. |
| MVP completion | Demo được P0 với dữ liệu giả lập. Mở lại thấy đúng số dư, phân biệt được hai loại hạn, cảnh báo đúng mốc và từ chối dữ liệu sai theo tiêu chí đã thống nhất. Có kết quả kiểm thử tái hiện được. |

## 11. Project Progress

| Hạng mục | Trạng thái thực tế |
| --- | --- |
| Current Phase | Implementation · Ghi nhận thanh toán và cảnh báo |
| Completed | Đã có 15 phản hồi, đề xuất, kế hoạch học tập, đối chiếu 6 phương án qua tài liệu, 21 Business Rules, 30 tình huống kiểm tra, 8 User Stories, wireframe và dự thảo arc42 |
| In Progress | Kiểm tra migration AddPayments và ghi đồng thời trên SQL Server, tiếp tục kiểm chứng nhu cầu. Chưa có kết quả đánh giá của mentor. |
| Pending | Tự vẽ lại Mind Map, thực hành, tự thử công cụ nếu có điều kiện và nhận mentor review. Chưa triển khai sửa và hủy khoản trả. |
| Next Steps | [Issue #5](https://github.com/ngotuna23a/ServicePass/issues/5) · So sánh với Payment Calendar bằng dữ liệu giả lập nếu có iPhone. Ghi giới hạn và xin mentor review |

## 12. Documentation Index

| Tài liệu | Nội dung |
| --- | --- |
| [Documentation](docs/README.md) | Điều hướng, quy ước viết bài và cách ghi nguồn |
| [Learning and Research](docs/01-learning/README.md) | Lộ trình học tập, bài thực hành và tiêu chí đánh giá |
| [Product Research](docs/02-product/README.md) | Kịch bản khảo sát, đối chiếu giải pháp và tiêu chí chọn đề tài |
| [User Stories](docs/02-product/user-stories.md) | Liên kết ưu tiên, quy tắc và tiêu chí kiểm tra |
| [Business Rules](docs/02-product/business-rules.md) | 21 quy tắc và 30 tình huống Given/When/Then để review |
| [User Flow và Wireframe](docs/02-product/user-flow.md) | 4 màn hình, luồng ghi tiền và 3 bài thử |
| [Mẫu dùng thử](docs/02-product/walkthrough.md) | Phiếu A, B và cách ghi nhận kết quả |
| [Quyền và rủi ro](docs/03-architecture/security-and-risks.md) | Phạm vi từng tài khoản, dữ liệu riêng và 8 rủi ro |
| [Testing Strategy](docs/05-testing/strategy.md) | Kế hoạch cho 30 AC và kết quả bước đầu. Chờ integration test trên SQL Server |
| [5 ADR](docs/03-architecture/decisions.md) | 5 quyết định đã chọn, chờ triển khai |
| [Kiến trúc theo arc42](docs/03-architecture/overview.md) | Ràng buộc, luồng dự kiến, phương án demo và rủi ro |
| [Project AGENTS](AGENTS.md) | Quy ước hỗ trợ người học và Git workflow |

## 13. Open Questions for Mentor

1. ServicePass có phù hợp với mục tiêu học Software Engineering và C# trong 14 ngày không?
2. Bảy nhóm P0 có quá rộng cho một developer mới học C# không? Nếu cần giảm, nên giới hạn luồng nào trước?
3. Có nên thử hai loại cảnh báo trong app trước khi đầu tư vào thông báo ngoài ứng dụng?
4. Luồng xác nhận lại số tiền kỳ tới sau khi trả một phần có dễ hiểu không?
5. Demo hai tài khoản và kiểm thử quyền AC-19–21 đã đủ cho đợt review đầu chưa?
6. Chủ đề nào cần nghiên cứu sâu hơn và mentor kỳ vọng bằng chứng thực hành ở mức nào?

## 14. References

Nguồn kỹ thuật nằm cuối [từng bài đọc](docs/01-learning/overview.md). [Tài liệu sản phẩm](docs/02-product/desk-research.md) được dùng để đối chiếu sơ bộ các công cụ. Số tiền và ngày trong ví dụ là dữ liệu giả lập.
