# Strategy | 3/3 · Giảm giá thành viên

[Mục lục học tập](README.md) / [Ví dụ .NET](dotnet.md)

**Đề bài.** Thu ngân nhập số tiền hàng và chọn đúng một hạng thành viên. Trả về số tiền phải thu. Hãy vẽ lại cây phân rã của riêng bạn trước khi mở lời giải.

| Hạng | Mức giảm | Với giỏ 100.000 đ, khách trả |
| --- | ---: | ---: |
| Regular | 0% | 100.000 đ |
| Silver | 5% | 95.000 đ |
| Gold | 10% | 90.000 đ |
| VIP | 20%, tối đa 500.000 đ | 80.000 đ |

## Quy tắc và thứ tự xử lý

1. Chỉ nhận số nguyên đồng không âm, dùng `decimal`. Cho phép giỏ bằng 0.
2. Policy tính khoản **được giảm**. Riêng VIP giới hạn khoản này ở 500.000 đ.
3. Báo lỗi nếu policy trả giá trị âm hoặc lớn hơn tiền hàng. Không tự sửa kết quả sai.
4. Làm tròn khoản giảm đến đồng gần nhất, đúng nửa đồng thì làm tròn lên. Lấy tiền hàng trừ khoản giảm đã làm tròn. Không cộng dồn nhiều hạng.

## Bắt đầu từ test

Hãy thử viết test trước bằng tên method này. Test mẫu đã có trong bộ tham khảo, tránh thêm trùng tên.

```csharp
[Fact]
public void Rounds_half_dong_on_discount() =>
    Assert.Equal(4m, new Pricing(new Gold()).Payable(5m));
```

Vì sao đáp án là 4? Gold giảm 0,5 đ, làm tròn khoản giảm thành 1 đ. Nếu làm tròn số tiền sau khi trừ, bạn có thể thu 5 đ. Test nhỏ này phân biệt hai yêu cầu tưởng giống nhau.

| Trường hợp | Dự đoán cần kiểm tra |
| --- | --- |
| VIP 2.499.995 đ | Giảm 499.999 đ |
| VIP 2.500.000 đ | Vừa chạm trần, trả 2.000.000 đ |
| VIP 2.500.005 đ | Trả 2.000.005 đ |
| VIP 3.000.000 đ | Trả 2.500.000 đ |
| Giỏ −1 đ hoặc 1,5 đ | Từ chối đầu vào |
| Giỏ 100 đ, policy trả 101 đ | Phát hiện sai hợp đồng |

<details>
<summary>Mở lời giải và cách kiểm tra</summary>

[Code C#](lab/Demo/Discounts.cs) · [19 test xUnit](lab/Tests/DiscountTests.cs)

`Pricing` kiểm tra đầu vào, gọi `IDiscount.Amount`, kiểm tra hợp đồng và làm tròn đúng một lần. Mức trần của VIP nằm trong `Vip`, còn Student có ngưỡng và mức trần riêng. Tìm mốc đổi hành vi bằng cách lấy 500.000 chia 0,20.

```powershell
dotnet test docs/01-learning/lab/Tests --filter "FullyQualifiedName~DiscountTests"
```

Các class Silver và Gold chỉ khác tỷ lệ. Nếu quy tắc luôn đơn giản, có thể thay hai class bằng một `PercentageDiscount` nhận tỷ lệ qua constructor. Cân nhắc cách này trước khi tạo thêm nhiều class.

</details>

## Sơ đồ cấu trúc

![UML Class Diagram — Pricing, IDiscount và 5 chính sách giảm giá](maps/strategy-discount-uml.svg)

Pricing giữ nguyên khi bổ sung Student; các class triển khai IDiscount chịu trách nhiệm tính khoản giảm trước làm tròn.

## Phần mở rộng — Student

Student giảm 12% từ 200.000 đ, tối đa 80.000 đ. Giữ nguyên `Pricing`. Chính sách Student nằm trong class riêng, làm tròn tại Context như các hạng khác.

| Tiền hàng | Khoản giảm trước làm tròn | Phải trả |
| ---: | ---: | ---: |
| 199.999 | 0 | 199.999 |
| 200.000 | 24.000 | 176.000 |
| 200.001 | 24.000,12 | 176.001 |
| 666.666 | 79.999,92 | 586.666 |
| 666.667 | 80.000 | 586.667 |
| 666.668 | 80.000 | 586.668 |
| 1.000.000 | 80.000 | 920.000 |

`Student.Amount()` cần kiểm tra trực tiếp tại 666.666, 666.667 và 666.668 đ. Khoản 79.999,92 đ và 80.000 đ đều được làm tròn thành 80.000 đ, nên chỉ test `Pricing.Payable()` có thể bỏ sót lỗi ở chính sách giảm giá.

[Code Student](lab/Demo/Discounts.cs) · [Unit Test Student](lab/Tests/DiscountTests.cs) · [Kết quả thực hành](practice-results.md)
