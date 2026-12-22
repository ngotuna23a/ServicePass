# Strategy | 2/3 · Một ví dụ có sẵn trong .NET

[Mục lục học tập](README.md) / [Tính phí giao hàng](strategy.md) / [Tiếp theo · Bài nâng cao](exercise.md)

Bạn muốn xem các mức phí từ thấp đến cao rồi đảo ngược. Có cần viết hai hàm sắp xếp?

```csharp
var prices = new List<int> { 40, 0, 20 };
prices.Sort(Comparer<int>.Default);                     // 0, 20, 40
var descending = Comparer<int>.Create((a, b) => b.CompareTo(a));
prices.Sort(descending);                                // 40, 20, 0
```

`List<T>.Sort` sắp xếp trực tiếp trên danh sách hiện có. `IComparer<T>` cung cấp **quy tắc so sánh hai phần tử**. Đây là phần ta thay thế. Thuật toán sắp xếp do .NET quản lý.

| Bài giao hàng | Trong .NET |
| --- | --- |
| Checkout.Total | List&lt;int&gt;.Sort |
| IShippingFee.Calculate | IComparer&lt;int&gt;.Compare |
| Standard và Express | Comparer mặc định và comparer giảm dần |
| Chọn khi tạo Checkout | Chọn khi gọi Sort |

## Sơ đồ cấu trúc

![Strategy trong .NET — List.Sort, IComparer và Ordering](maps/strategy-ordering-uml.svg)

Ascending, Descending và EvenFirst là các property trả về đối tượng IComparer<int>, không phải ba class tự định nghĩa. Ví dụ dùng cùng tập dữ liệu để so sánh ba chính sách.

## Tự chạy bằng tay

`Compare(a, b)` trả số âm nếu a đứng trước b, 0 nếu ngang nhau theo tiêu chí, số dương nếu a đứng sau. Chỉ dấu của kết quả quan trọng.

Với a = 40 và b = 20, thứ tự tăng dùng `40.CompareTo(20)` cho số dương, nên 40 đứng sau. Thứ tự giảm dùng `20.CompareTo(40)` cho số âm, nên 40 đứng trước. Với hai giá trị 20, cả hai cách đều trả 0.

**Lỗi dễ mắc.** Dùng `b - a` có thể tràn số khi hai giá trị ở hai đầu miền `int`. Dùng `CompareTo` tránh phép trừ đó. Quy tắc cũng phải nhất quán, ví dụ nếu A đứng trước B và B trước C thì A phải trước C.

Xem [Ordering.cs](lab/Demo/Ordering.cs) và [OrderingTests.cs](lab/Tests/OrderingTests.cs). Một test kiểm tra cả danh sách có phần tử trùng, test khác kiểm tra hai cực trị.

```powershell
dotnet test docs/01-learning/lab/Tests --filter "FullyQualifiedName~OrderingTests"
```

Tự thử với danh sách rỗng và danh sách chỉ có một phần tử. Dự đoán kết quả trước khi chạy. Giải thích vì sao không cần sửa `List<T>` khi muốn xếp theo tiêu chí mới.

Tài liệu Microsoft · [List&lt;T&gt;.Sort](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.list-1.sort?view=net-10.0) · [IComparer&lt;T&gt;.Compare](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.icomparer-1.compare?view=net-10.0)

## Phần mở rộng — EvenFirst

Số chẵn đứng trước số lẻ, mỗi nhóm sắp xếp tăng dần. So sánh nhóm bằng `(a % 2 != 0).CompareTo(b % 2 != 0)`, trong đó false đứng trước true. Khi hai số cùng nhóm, dùng `a.CompareTo(b)`. Kiểm tra số lẻ bằng khác 0 để xử lý cả số âm.

Danh sách 5, 2, 8, 3, 4, 7 cho kết quả 2, 4, 8, 3, 5, 7. Các test kiểm tra cả số âm, 0, phần tử trùng, int.MinValue, int.MaxValue, danh sách rỗng và danh sách một phần tử.

[Implementation và các comparer](lab/Demo/Ordering.cs) · [7 test](lab/Tests/OrderingTests.cs)
