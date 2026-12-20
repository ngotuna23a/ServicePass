# 04 • Code Quality
Code Quality phản ánh mức độ phần mềm đáp ứng yêu cầu và khả năng duy trì chất lượng khi thay đổi. Clean Code giúp người đọc hiểu hàm. Test giúp phát hiện một hàm rất dễ đọc nhưng tính sai ngày.

## Ví dụ lỗi lệch một ngày
Giả sử học viên được học đến hết 30/11 theo ngày địa phương. Tại ngày 30/11, điều kiện today >= expiresOn sẽ báo hết hạn sớm một ngày. Với quy ước này, dùng phép so sánh sau.

```csharp
static bool IsExpired(DateOnly today, DateOnly expiresOn)
    => today > expiresOn;
```

## Test cases dự kiến
| Đầu vào giả lập | Kết quả mong đợi | Rủi ro cần bắt |
| --- | --- | --- |
| 29/11, 30/11, 01/12 | Còn hạn, còn hạn, hết hạn | Sai điều kiện ở ngày biên |
| Phí 3 triệu, đóng 1 + 1 triệu | Còn 1 triệu | Bỏ sót lần đóng đầu |
| Đóng nốt 1 triệu | Số dư 0, hạn học giữ nguyên | Gắn nhầm hết nợ với hết hạn |
| Đang nợ 1 triệu, nhập 1,2 triệu | Đề xuất từ chối và giữ số dư cũ | Số dư âm ngoài phạm vi MVP |
| Mở lại hồ sơ đã lưu | Lịch sử và số dư khớp | Mất dữ liệu hoặc ghi trùng |

## Checklist khi review
- Correctness và Reliability. Kiểm tra giá trị mong đợi, thao tác lặp và lỗi lưu.
- Readability và Maintainability. Tìm xem quy tắc ngày cuối được định nghĩa ở mấy nơi.
- Testability. Truyền ngày kiểm tra vào hàm để test không phụ thuộc ngày chạy máy.
- Security. Chỉ dùng dữ liệu giả lập trong repo và ảnh demo, không đưa thông tin học viên thật vào log.
- Performance. Chỉ tối ưu khi đo được thao tác chậm với bộ dữ liệu đại diện.

> Đánh đổi • Test và review tốn thời gian ban đầu nhưng giúp phát hiện lỗi khi sửa code. Coverage cao vẫn có thể bỏ sót ngày biên. Bảng trên là thiết kế test, chưa có kết quả chạy.

## Nguồn tham khảo

Đối chiếu ngày 20/12/2026. Ví dụ và đề xuất cho ServicePass dùng dữ liệu giả lập.

- ISO · [ISO/IEC 25010:2023, mô tả công khai](https://www.iso.org/standard/78176.html)
- Google Engineering Practices · [What to look for in a code review](https://google.github.io/eng-practices/review/reviewer/looking-for.html)

*Code minh họa để đọc. Chưa thực thi trên .NET.*

---

[ServicePass](../../README.md) · [Mục lục bài đọc](../01-learning/overview.md) · [Tiếp theo · SOLID Principles](../01-learning/solid.md)
