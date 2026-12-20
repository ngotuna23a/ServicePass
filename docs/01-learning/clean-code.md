# 03 • Clean Code
Clean Code giúp người đọc hiểu ý định, tìm được chỗ cần sửa và dự đoán tác động của thay đổi. Tên tốt thường cho biết cả đơn vị đo lẫn ý nghĩa nghiệp vụ.

## Ví dụ • Đổi phút sang giây

Trước khi đổi tên, người đọc phải đoán ý nghĩa của n và con số 60.

```csharp
static long ConvertValue(int n) => n * 60L;
```

Sau khi đổi tên, người gọi nhìn thấy cả đơn vị đầu vào và đầu ra.

```csharp
static long MinutesToSeconds(int minutes)
{
    const int SecondsPerMinute = 60;
    return (long)minutes * SecondsPerMinute;
}
```

Với 2 phút, hai cách đều dự kiến cho 120 giây. Kiểu long giúp phép nhân đủ chỗ cho kết quả của mọi đầu vào int. Cả hai vẫn nhận số âm. Việc có cho phép thời lượng âm hay không cần một yêu cầu riêng.

## Năm thói quen khi viết và sửa code

| Nguyên tắc | Nên làm | Lưu ý |
| --- | --- | --- |
| Meaningful Names | Dùng tên mô tả ý nghĩa, đơn vị và hành động. | Tên dài vẫn mơ hồ nếu thiếu ngữ cảnh. |
| Small Functions | Giữ một ý định chính cho mỗi hàm. | Chia quá nhỏ làm người đọc phải nhảy qua nhiều file. |
| DRY | Giữ một nơi định nghĩa mỗi quy tắc. | Hai phép tính giống nhau có thể có lý do thay đổi khác nhau. |
| KISS | Chọn giải pháp đơn giản đáp ứng yêu cầu. | Đừng bỏ qua lỗi đầu vào để giảm số dòng. |
| YAGNI | Hoãn phần chỉ có thể cần trong tương lai. | Tiếp tục xử lý đầy đủ các yêu cầu đã xác nhận. |

## Khi nào nên refactor?

Khi tên gây hiểu nhầm, logic lặp hoặc sửa một nơi thường làm hỏng nơi khác, hãy ghi lại hành vi hiện tại rồi thay đổi từng bước. Comment nên giải thích một quyết định khó thấy từ code. Viết lại code đang rõ chỉ để đồng nhất sở thích cá nhân có thể gây nhiễu khi review.

## Nguồn tham khảo

- Google Engineering Practices · [What to look for in a code review](https://google.github.io/eng-practices/review/reviewer/looking-for.html)

Đối chiếu ngày 20/12/2026. Ví dụ minh họa được viết riêng cho bài đọc.

---

[Mục lục](overview.md) · [Bài tiếp theo · Code Quality](code-quality.md)
