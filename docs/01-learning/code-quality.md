# 04 • Code Quality
Code Quality là mức độ code đáp ứng yêu cầu và có thể được kiểm tra, sửa đổi, vận hành ổn định. Clean Code đóng góp vào khả năng đọc. Một hàm tên rất rõ vẫn có thể sai ở giá trị biên.

## Ví dụ • Điều kiện đạt bài thi

Quy ước giả lập là điểm hợp lệ từ 0 đến 100, đạt từ 50 trở lên. Viết score > 50 sẽ loại nhầm điểm 50. Hàm dưới đây còn phân biệt điểm nhập sai với kết quả trượt.

```csharp
static bool HasPassed(int score)
{
    if (score < 0 || score > 100)
        throw new ArgumentOutOfRangeException(nameof(score));

    return score >= 50;
}
```

| Đầu vào | Kết quả mong đợi | Điều cần kiểm tra |
| --- | --- | --- |
| -1 và 101 | Báo lỗi đối số | Ngoài miền hợp lệ |
| 0 và 49 | false | Biên dưới và ngay trước ngưỡng |
| 50 và 51 | true | Đúng ngưỡng và ngay sau ngưỡng |
| 100 | true | Biên trên hợp lệ |

## Đọc chất lượng từ nhiều tín hiệu

- Correctness và Reliability. So sánh đầu ra với yêu cầu, thử cả lỗi và tình huống lặp.
- Maintainability và Testability. Có thể đổi ngưỡng ở một nơi và kiểm tra độc lập hay không?
- Security và Performance. Kiểm tra quyền truy cập dữ liệu, đo thời gian với đầu vào đại diện trước khi tối ưu.
- Static Analysis phát hiện một số vấn đề khi chưa chạy code. Code Review giúp đối chiếu thiết kế và ý định với yêu cầu.
- Coverage cho biết phần code đã được chạy qua. Cyclomatic Complexity phản ánh số đường đi độc lập qua luồng điều khiển. Dùng chúng để chọn chỗ cần đọc kỹ.

> Đánh đổi • Thêm test và review tốn thời gian. Ưu tiên các nhánh dễ sai hoặc có hậu quả lớn. Chạy qua mọi dòng vẫn có thể bỏ sót điểm 50 nếu bộ test chỉ thử 49 và 51.

## Nguồn tham khảo

- ISO · [ISO/IEC 25010:2023, mô tả công khai](https://www.iso.org/standard/78176.html)
- Google Engineering Practices · [What to look for in a code review](https://google.github.io/eng-practices/review/reviewer/looking-for.html)

Đối chiếu ngày 20/12/2026. Ví dụ minh họa được viết riêng cho bài đọc.

---

[Mục lục](overview.md) · [Bài tiếp theo · SOLID Principles](solid.md)
