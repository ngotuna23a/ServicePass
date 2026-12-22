# Kết quả học tập và thực hành

Ngày xác minh: 22/12/2026. Phạm vi là lab C# độc lập, chưa vận dụng các bài tập vào ứng dụng ServicePass.

## Top-down và SOLID

- Top-down: phân rã Knowledge & Skills thành SOLID và 10 Design Patterns (3 Creational, 3 Structural, 4 Behavioral). [Sơ đồ tự vẽ](maps/knowledge-and-skills.xmind).
- SRP: nhóm thêm, sửa, xóa sản phẩm; tách tính giảm giá, xuất Excel và gửi thông báo.
- OCP: bổ sung cách tính qua implementation mới, giữ nguyên logic ổn định.
- LSP: mọi implementation phải giữ hợp đồng đầu vào và đầu ra.
- ISP: tách khả năng in, scan và fax để client chỉ phụ thuộc vào phần cần dùng.
- DIP và DI: Context nhận abstraction qua constructor, nơi khởi tạo lựa chọn implementation.

## Strategy — 3 output

| Output | Phần mở rộng | Bằng chứng | Kiểm tra |
| --- | --- | --- | --- |
| 1. Tình huống thực tế | SameDay, phí cố định 60.000 đ | [Code](lab/Demo/Shipping.cs), [Tests](lab/Tests/ShippingTests.cs), [commit](https://github.com/ngotuna23a/ServicePass/commit/241fdaa5aad990d8074714aeb7f74c4cd58d75f6) | 13/13 |
| 2. Trong .NET | EvenFirst, chẵn trước lẻ, tăng dần trong mỗi nhóm | [Code](lab/Demo/Ordering.cs), [Tests](lab/Tests/OrderingTests.cs), [commit](https://github.com/ngotuna23a/ServicePass/commit/cc1a524c945dc4464894f6aa1f6e79b19952e331) | 7/7 |
| 3. Bài nâng cao | Student, giảm 12% từ 200.000 đ, trần 80.000 đ | [Code](lab/Demo/Discounts.cs), [Tests](lab/Tests/DiscountTests.cs), [commit](https://github.com/ngotuna23a/ServicePass/commit/e5bc71a1cf21335adb3340e162ccda95007a3275) | 19/19 |

## Kiểm chứng Unit Test

- Baseline: 22/22.
- Sau khi bổ sung 3 Strategy: 29/29.
- Sau review và bổ sung edge case: 39/39.
- Thử thay phí SameDay thành 70.000 đ: test thất bại với Expected 360.000, Actual 370.000. Khôi phục phí 60.000 đ thì test đạt.
- Student: kiểm tra trực tiếp khoản giảm trước làm tròn ở 666.666, 666.667 và 666.668 đ để xác minh chính xác mức trần.
- EvenFirst: kiểm tra chỉ một phần tử, danh sách rỗng, số âm, số 0, phần tử trùng và cực trị kiểu int.

Các commit ghi nhận bài thực hành và bước review bổ sung test. Kết quả chưa chứng minh tất cả bài tập được thực hiện độc lập hoặc theo Test-First.

## Câu hỏi cho mentor review

1. Việc chọn interface nhỏ cho từng quy tắc và đưa lựa chọn Strategy về Program có hợp lý với phạm vi lab không?
2. Các trường hợp biên đã đủ để kiểm chứng ngưỡng, mức trần và quy tắc làm tròn chưa?
3. Khi quy tắc chỉ khác một tham số, nên dùng Strategy dạng class hay một implementation cấu hình được?

[Mục lục học tập](README.md)
