# 03 • Clean Code
Clean Code là cách viết để người đọc hiểu ý định, lần theo quy tắc và sửa đúng chỗ. Với ServicePass, người review cần nhìn vào phép tính và biết ngay từng số tiền biểu thị điều gì.

## Cùng một phép tính, hai cách viết
Trước khi đổi tên, người đọc phải đoán ý nghĩa của hai tham số.

```csharp
static decimal Calc(decimal a, decimal b) => a - b;
```

Sau khi đổi tên, tên hàm mô tả kết quả và tên tham số làm rõ thứ tự phép trừ.

```csharp
static decimal CalculateBalance(decimal totalFee, decimal totalPaid)
    => totalFee - totalPaid;
```

Ví dụ đặt trong class Program. Với đầu vào 3_000_000m và 2_000_000m, kết quả mong đợi là 1_000_000m. Cả hai phiên bản đều giả định dữ liệu đã hợp lệ. Đổi tên chưa giải quyết trường hợp trả vượt.

## Năm câu hỏi khi đọc lại code
| Nguyên tắc | Ví dụ áp dụng | Điểm cần tránh |
| --- | --- | --- |
| Meaningful Names | Dùng paymentDueDate và expirationDate. | Tên chung như date1 và date2. |
| Small Functions | Tách tính số dư khỏi hiển thị tiền. | Tách quá nhỏ khiến người đọc phải nhảy qua nhiều file. |
| DRY | Dùng cùng quy tắc tính số dư ở hai màn hình. | Gộp hai quy tắc khác nghĩa chỉ vì công thức hôm nay giống nhau. |
| KISS | Dùng phép trừ cho một cách tính. | Tạo nhiều class cho một phép tính cố định. |
| YAGNI | Hoãn xử lý đa tiền tệ khi chỉ dùng VND. | Bỏ luôn validation cần cho dữ liệu hiện tại. |

## Lợi ích và giới hạn
Tên rõ và hàm tập trung giúp review nhanh hơn. Refactor cũng có chi phí. Hãy có ví dụ kiểm tra hành vi trước và sau khi sửa. Comment hữu ích khi giải thích vì sao ngày cuối vẫn được tính, thay vì đọc lại phép so sánh.

> Tự kiểm tra • Viết lại tên biến d cho hai tình huống khác nhau là hạn trả tiền và ngày hết quyền học.

## Nguồn tham khảo

Đối chiếu ngày 20/12/2026. Ví dụ và đề xuất cho ServicePass dùng dữ liệu giả lập.

- Google Engineering Practices · [What to look for in a code review](https://google.github.io/eng-practices/review/reviewer/looking-for.html)

*Code minh họa để đọc. Chưa thực thi trên .NET.*

---

[ServicePass](../../README.md) · [Mục lục bài đọc](../01-learning/overview.md) · [Tiếp theo · Code Quality](../01-learning/code-quality.md)
