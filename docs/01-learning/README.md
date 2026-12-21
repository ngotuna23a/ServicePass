# Kế hoạch học tập và thực hành Software Engineering

[Mind Map tổng quan](overview.md) · [Top-down với XMind](maps/top-down.svg) · [Bản đồ 10 Design Patterns](maps/patterns.svg)

Mỗi bài có thể đọc độc lập. Hãy thử kể lại ví dụ bằng lời của mình trước khi xem lời giải thích. Các đoạn C# minh họa ý tưởng, có thể lược bỏ lớp phụ và chưa được chạy kiểm thử.

| Bài đọc | Trọng tâm |
| --- | --- |
| [01 · Top-down Approach và XMind](top-down.md) | Chia việc tìm sách thành các bước nhỏ và xác định điểm dừng. |
| [02 · Product Research](product-research.md) | Tìm lý do người học khó đặt phòng trước khi đề xuất giải pháp. |
| [03 · Clean Code](clean-code.md) | Đọc và đặt lại tên cho hàm chuyển đổi thời gian. |
| [04 · Code Quality](code-quality.md) | Kiểm tra trường hợp biên của quy tắc tính điểm. |
| [05 · SOLID Principles](solid.md) | Nhận ra 5 nguyên tắc qua các tình huống thay đổi yêu cầu. |
| [06 · 10 Design Patterns](design-patterns.md) | Phân biệt 3 nhóm qua 10 sơ đồ và ví dụ C#. |
| [07 · Autonomy at Work](autonomy.md) | Tự quyết các việc trong phạm vi và báo sớm khi gặp trở ngại. |

## Kế hoạch kỹ năng triển khai

**Trạng thái dự kiến** — Các nhóm dưới đây bổ sung cho 7 bài đọc kiến thức nền. Bắt đầu bằng ví dụ nhỏ, ghi kết quả thực hành rồi mới liên hệ với phần triển khai. Các bước này chưa làm thay đổi tính năng, stack hoặc thời hạn dự án.

### C# và MVC

- **Nội dung** — OOP, Collections, LINQ, Exception Handling, Dependency Injection và trách nhiệm Model, View, Controller.
- **Thực hành đề xuất** — Viết ví dụ lọc danh sách sách, xử lý đầu vào sai và lần theo một yêu cầu xem chi tiết sách trong MVC.
- **Bằng chứng** — Đoạn code tự viết, dữ liệu đầu vào, kết quả chạy và lời giải thích vì sao đặt logic ở vị trí đó.

### Requirements và Acceptance Criteria

- **Nội dung** — Luồng chính, trường hợp lỗi, Business Rules và tiêu chí Given/When/Then.
- **Thực hành đề xuất** — Với yêu cầu “mượn sách”, chỉ ra điều kiện được mượn, trường hợp hết sách và kết quả mong đợi.
- **Bằng chứng** — Yêu cầu được liên kết với tiêu chí kiểm tra. [Business Rules hiện có](../02-product/business-rules.md) là bản đề xuất để review, chưa phải quyết định đã duyệt.

### Database Design và EF Core

- **Nội dung** — Entity, khóa chính, khóa ngoại, quan hệ, ràng buộc và Migrations.
- **Thực hành đề xuất** — Vẽ ERD nhỏ cho sách và lượt mượn. Lưu một lượt mượn rồi mở lại để kiểm tra quan hệ.
- **Bằng chứng** — ERD khớp schema, Migration và kết quả lưu, đọc lại, từ chối dữ liệu không hợp lệ.

### Testing và Debugging

- **Nội dung** — Unit Test cho quy tắc, Integration Test cho tương tác lưu trữ và kiểm tra luồng trên giao diện.
- **Thực hành đề xuất** — Kiểm tra giới hạn số sách được mượn, thử lưu rồi đọc lại và dùng breakpoint để tìm nguyên nhân khi kết quả sai.
- **Bằng chứng** — Lệnh hoặc bước tái hiện, kết quả thực tế, kết quả mong đợi và test bổ sung cho lỗi đã sửa.

### Git và Code Review

- **Nội dung** — Đọc diff, chọn thay đổi đưa vào commit, viết message rõ nghĩa và tự review.
- **Thực hành đề xuất** — Review một thay đổi nhỏ. Kiểm tra nó có đáp ứng yêu cầu, có lỗi biên hoặc có nội dung ngoài phạm vi không.
- **Bằng chứng** — Commit gắn với mục tiêu và kết quả kiểm tra. Giữ main là nhánh thường xuyên, tạo nhánh riêng cho thay đổi lớn hoặc thử nghiệm độc lập.

### CI và Deployment

- **Nội dung** — GitHub Actions cho build/test, cấu hình môi trường và hướng dẫn chạy ứng dụng.
- **Thực hành đề xuất** — Khi đã có ứng dụng và tests, tạo workflow chạy lại các bước build/test. Chuẩn bị hướng dẫn chạy bản demo từ một checkout mới.
- **Bằng chứng** — Link workflow run thành công và các bước chạy lại đã được thử. Ghi rõ demo chạy local hay đã triển khai lên môi trường có thể truy cập.

## Thứ tự thực hiện dự kiến

1. Trong giai đoạn hiện tại, đọc kiến thức nền, làm ví dụ C# nhỏ và làm rõ Requirements, Acceptance Criteria.
2. Khi chốt phạm vi triển khai, phác thảo dữ liệu và kiến trúc. Học MVC và EF Core cùng một luồng có thể lưu rồi đọc lại.
3. Viết test và debug cùng từng thay đổi. Dùng Git và tự review xuyên suốt.
4. Khi luồng đầu tiên có thể build và test, đưa các bước đó vào CI. Hoàn thiện hướng dẫn chạy bản demo trước buổi review.

## Kiến trúc và bằng chứng

Tài liệu kiến trúc theo arc42 sẽ được bổ sung theo tiến độ. README chính giữ phần tóm tắt và liên kết đến tài liệu chi tiết khi có. Sơ đồ C4 làm rõ hệ thống và thành phần. ERD làm rõ dữ liệu. Mỗi quyết định quan trọng cần nêu vấn đề, lý do lựa chọn, hệ quả và cách kiểm chứng.

Với mỗi chủ đề, ưu tiên giải thích được một ví dụ và giới hạn của cách làm. Không đặt số lượng test hoặc số Design Pattern sử dụng làm tiêu chí thay cho hành vi đúng.

## Cách ghi nhận tiến độ

| Cột | Khi nào ghi nhận? |
| --- | --- |
| Research | Tự nêu định nghĩa, mục đích, ưu điểm, hạn chế và nguồn đã đọc. |
| Practice | Tự vẽ một nhánh, viết ví dụ hoặc chạy một phép thử và mô tả kết quả. |
| Applied | Có phần triển khai thực tế và giải thích được lựa chọn. Với Design Pattern không phù hợp, ghi Không áp dụng và lý do. |
| Evidence | Gắn liên kết đến đúng bài viết, sơ đồ hoặc kết quả đã thực hiện. |

## Bài tập tự kiểm tra

- Vẽ lại một nhánh Top-down cho việc tìm sách theo tác giả. Nếu có hai tác giả trùng tên thì sao?
- Thử thiết kế một câu hỏi phỏng vấn về lần đặt phòng gần nhất mà không gợi ý câu trả lời.
- Với từng Design Pattern, thử bỏ mẫu đó đi. Việc nào trở nên khó hơn? Việc nào đơn giản hơn?
- Viết cập nhật ngắn về một việc đã làm, một điểm còn vướng và bước tiếp theo.

Tài liệu tham khảo và sơ đồ có sẵn để đọc. Chỉ ghi nhận kết quả tự học khi có bài làm tương ứng.
