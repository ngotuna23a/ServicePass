# 10 Design Patterns
Design Pattern là cách tổ chức các đối tượng để giải quyết một vấn đề thiết kế lặp lại. Trước khi chọn mẫu, hãy mô tả điều gì cần thay đổi và điều gì phải giữ ổn định.

![10 Design Patterns theo 3 nhóm](maps/patterns.svg)

[Tải bản XMind](maps/patterns.xmind) · [Đọc dàn ý](maps/patterns.md)

## Tra cứu theo mẫu

| Mẫu | Nhóm | Ý chính |
| --- | --- | --- |
| [01. Singleton](#01-singleton) | Creational | Một đối tượng dùng chung |
| [02. Factory Method](#02-factory-method) | Creational | Lớp con chọn sản phẩm |
| [03. Builder](#03-builder) | Creational | Lắp ráp theo từng bước |
| [04. Adapter](#04-adapter) | Structural | Đổi giao diện gọi |
| [05. Facade](#05-facade) | Structural | Một lối vào cho nhiều bước |
| [06. Decorator](#06-decorator) | Structural | Bổ sung hành vi qua lớp bọc |
| [07. Strategy](#07-strategy) | Behavioral | Thay cách thực hiện một việc |
| [08. Observer](#08-observer) | Behavioral | Một sự kiện, nhiều bên nhận |
| [09. Command](#09-command) | Behavioral | Đóng gói yêu cầu thành đối tượng |
| [10. State](#10-state) | Behavioral | Cùng thao tác, kết quả tùy trạng thái |

## Ba nhóm theo mục đích

| Nhóm | Câu hỏi chọn mẫu | Các mẫu trong bài |
| --- | --- | --- |
| Creational | Ai tạo đối tượng và tạo như thế nào? | Singleton, Factory Method, Builder |
| Structural | Các đối tượng phối hợp qua interface nào? | Adapter, Facade, Decorator |
| Behavioral | Ai xử lý yêu cầu, thông báo hoặc thay đổi hành vi? | Strategy, Observer, Command, State |

## Ba cặp dễ nhầm

- Factory Method chọn loại sản phẩm thông qua lớp con. Builder lắp ráp sản phẩm qua nhiều bước.
- Adapter đổi cách gọi. Decorator giữ cách gọi và thêm hành vi.
- Strategy chọn cách làm. State thay đổi cách phản ứng khi trạng thái bên trong thay đổi.

> Cách đọc sơ đồ • Theo mũi tên và nhãn hành động từ bên gọi đến đối tượng nhận việc. Đây là sơ đồ minh họa cơ chế, không dùng đầy đủ ký pháp UML. Ví dụ C# tập trung vào cơ chế chính và lược bớt các lớp phụ.

## Nguồn tham khảo

- Refactoring.Guru · [The Catalog of Design Patterns](https://refactoring.guru/design-patterns/catalog)

Đối chiếu ngày 20/12/2026. Ví dụ minh họa được viết riêng cho bài đọc.

---

## 01. Singleton

Creational • Một đối tượng dùng chung

Đảm bảo một lớp chỉ tạo một instance trong phạm vi đã định và cung cấp điểm truy cập chung.

### Tình huống

Hai cửa sổ cùng cần đọc một bảng cấu hình bất biến. Nếu mỗi cửa sổ tự đọc file, ứng dụng có thể giữ hai bản cấu hình khác nhau.

![Singleton · Một đối tượng dùng chung](diagrams/p1.svg)

### Cách hoạt động

Khóa constructor bằng private. Tạo instance ở thuộc tính static chỉ đọc. Hai nơi truy cập Instance cùng nhận một đối tượng.

```csharp
public sealed class Settings
{
    private Settings() { }
    public static Settings Instance { get; } = new();
    public string Language => "vi";
}
```

### Ưu điểm

Có một nguồn cấu hình nhất quán và không cần khởi tạo nhiều lần.

### Nhược điểm

Trạng thái dùng chung dễ làm test ảnh hưởng lẫn nhau. Singleton không tự khiến dữ liệu mutable an toàn khi nhiều luồng ghi.

### Khi nào nên dùng?

Dùng khi một instance thực sự là ràng buộc. Nếu chỉ muốn tái sử dụng, có thể tạo đối tượng một lần rồi truyền vào.

> Tự kiểm tra • Nếu cùng mở hai tài liệu với hai bộ tùy chọn khác nhau thì cấu hình nào cần tách riêng?

[Đọc thêm · Singleton](https://refactoring.guru/design-patterns/singleton) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 02. Factory Method

Creational • Lớp con chọn sản phẩm

Định nghĩa phương thức tạo đối tượng ở lớp cha. Lớp con quyết định kiểu sản phẩm cụ thể mà phương thức đó trả về.

### Tình huống

Một cửa sổ cần hiển thị nút theo giao diện hệ điều hành. Quy trình hiển thị giống nhau, chỉ khác loại nút.

![Factory Method · Lớp con chọn sản phẩm](diagrams/p2.svg)

### Cách hoạt động

Dialog gọi CreateButton rồi gọi Draw trên IButton. WindowsDialog trả về WindowsButton. Một lớp con khác có thể trả về loại nút khác.

```csharp
interface IButton { void Draw(); }
abstract class Dialog
{
    protected abstract IButton CreateButton();
    public void Show() => CreateButton().Draw();
}
class WindowsDialog : Dialog
{
    protected override IButton CreateButton() => new WindowsButton();
}
```

### Ưu điểm

Giữ luồng hiển thị ở lớp cha khi bổ sung sản phẩm mới.

### Nhược điểm

Phải quản lý thêm lớp con. Một hàm static chọn kiểu bằng switch chưa thể hiện cơ chế đa hình của ví dụ này.

### Khi nào nên dùng?

Dùng khi nhiều lớp con cùng giữ một quy trình nhưng tạo sản phẩm khác nhau. Với một loại nút, có thể khởi tạo trực tiếp.

> Tự kiểm tra • Điểm nào quyết định loại nút, và điểm nào chỉ biết gọi Draw?

[Đọc thêm · Factory Method](https://refactoring.guru/design-patterns/factory-method) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 03. Builder

Creational • Lắp ráp theo từng bước

Tách các bước tạo ra một đối tượng phức tạp khỏi cách sử dụng kết quả hoàn chỉnh.

### Tình huống

Một báo cáo có tiêu đề, danh sách mục và biểu đồ tùy chọn. Constructor với quá nhiều tham số khiến người gọi dễ nhầm thứ tự.

![Builder · Lắp ráp theo từng bước](diagrams/p3.svg)

### Cách hoạt động

Builder lưu các lựa chọn qua từng bước. Build kiểm tra dữ liệu bắt buộc và tạo báo cáo. Một Director có thể điều phối chuỗi bước hay dùng.

```csharp
var report = new ReportBuilder()
    .WithTitle("Weekly")
    .AddSection("Highlights")
    .IncludeChart()
    .Build();
```

### Ưu điểm

Lời gọi dễ đọc và có thể dùng lại các bước để tạo nhiều biến thể.

### Nhược điểm

Tăng số class và cần quản lý trạng thái tạm. Dùng lại builder bất cẩn có thể đưa dữ liệu cũ vào báo cáo mới.

### Khi nào nên dùng?

Dùng khi có nhiều bước, tùy chọn hoặc quy tắc hợp lệ. Với hai trường độc lập, object initializer thường đủ.

> Tự kiểm tra • Nếu chưa có tiêu đề thì nên báo lỗi ở bước nào?

[Đọc thêm · Builder](https://refactoring.guru/design-patterns/builder) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 04. Adapter

Structural • Đổi giao diện gọi

Bọc một đối tượng có sẵn và chuyển yêu cầu sang giao diện mà bên gọi mong đợi.

### Tình huống

Ứng dụng cần độ C nhưng thiết bị cũ trả về độ F. Sửa mọi màn hình để tự đổi đơn vị dễ tạo sai lệch.

![Adapter · Đổi giao diện gọi](diagrams/p4.svg)

### Cách hoạt động

Bên gọi dùng ICelsius.Read. Adapter gọi ReadF của cảm biến cũ, đổi đơn vị và trả về đúng hợp đồng. Ví dụ 68 độ F cho 20 độ C.

```csharp
interface ICelsius { double Read(); }

class SensorAdapter(OldSensor sensor) : ICelsius
{
    public double Read() => (sensor.ReadF() - 32) * 5.0 / 9.0;
}
```

### Ưu điểm

Giữ phần chuyển đổi ở một nơi và tái sử dụng thiết bị cũ.

### Nhược điểm

Adapter có thể che mất khác biệt về độ chính xác hoặc cách báo lỗi. Cần kiểm tra cả hai hợp đồng.

### Khi nào nên dùng?

Dùng khi hai interface không tương thích. Nếu kiểm soát được cả hai và thay đổi dễ dàng, cân nhắc thống nhất interface.

> Tự kiểm tra • Khi thiết bị trả về lỗi, Adapter cần chuyển lỗi ra sao?

[Đọc thêm · Adapter](https://refactoring.guru/design-patterns/adapter) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 05. Facade

Structural • Một lối vào cho nhiều bước

Cung cấp giao diện gọn cho một nhóm thao tác nằm ở nhiều thành phần khác nhau.

### Tình huống

Để xem phim, người dùng phải hạ đèn, bật máy chiếu rồi phát video. Giao diện người dùng không cần biết thứ tự chi tiết này.

![Facade · Một lối vào cho nhiều bước](diagrams/p5.svg)

### Cách hoạt động

Nút xem phim gọi Watch. HomeCinema điều phối ba thiết bị theo đúng thứ tự. Từng thiết bị vẫn có thể được điều khiển riêng.

```csharp
class HomeCinema(Lights lights, Projector screen, Player player)
{
    public void Watch()
    {
        lights.Dim();
        screen.TurnOn();
        player.Play();
    }
}
```

### Ưu điểm

Giảm số phụ thuộc và logic lặp ở các bên gọi.

### Nhược điểm

Facade có thể trở nên quá lớn. Cần quyết định cách xử lý nếu một bước thất bại sau khi bước trước đã chạy.

### Khi nào nên dùng?

Dùng khi nhiều bên lặp lại một quy trình phức tạp. Nếu chỉ có một lời gọi đơn giản, thêm một lớp thường không đáng.

> Tự kiểm tra • Nếu máy chiếu không bật được, có nên đưa ánh sáng về mức cũ không?

[Đọc thêm · Facade](https://refactoring.guru/design-patterns/facade) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 06. Decorator

Structural • Bổ sung hành vi qua lớp bọc

Bọc một đối tượng bằng đối tượng khác cùng interface để thêm hành vi mà vẫn giữ cách gọi quen thuộc.

### Tình huống

Cửa hàng bán cà phê đen và nhiều topping. Nếu tạo class riêng cho mỗi tổ hợp, số lớp sẽ tăng rất nhanh.

![Decorator · Bổ sung hành vi qua lớp bọc](diagrams/p6.svg)

### Cách hoạt động

Coffee và Milk cùng có Price. Milk giữ một IDrink bên trong và cộng giá sữa vào giá gốc. Có thể bọc thêm lớp khác.

```csharp
interface IDrink { decimal Price(); }
class Coffee : IDrink
{
    public decimal Price() => 20000m;
}
class Milk(IDrink inner) : IDrink
{
    public decimal Price() => inner.Price() + 5000m;
}
// new Milk(new Coffee()).Price() => 25000
```

### Ưu điểm

Kết hợp các tùy chọn khi chạy mà không phải sửa lớp gốc.

### Nhược điểm

Nhiều lớp bọc khiến việc theo dõi luồng khó hơn. Thứ tự bọc có thể ảnh hưởng kết quả khi có giảm giá.

### Khi nào nên dùng?

Dùng khi các hành vi có thể ghép độc lập. Nếu chỉ có một phụ phí cố định, phép cộng trực tiếp dễ hiểu hơn.

> Tự kiểm tra • Bọc giảm giá trước và sau khi thêm sữa có cho cùng tổng tiền không?

[Đọc thêm · Decorator](https://refactoring.guru/design-patterns/decorator) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 07. Strategy

Behavioral • Thay cách thực hiện một việc

Đóng gói các thuật toán có cùng mục tiêu và cho phép thay thế chúng qua một hợp đồng chung.

### Tình huống

Ứng dụng bản đồ có thể chọn đường đi bộ hoặc đường ô tô giữa cùng hai địa điểm.

![Strategy · Thay cách thực hiện một việc](diagrams/p7.svg)

### Cách hoạt động

Người dùng chọn chế độ. Navigator nhận một IRoute, rồi gọi Find với cùng điểm đi và đến. Thuật toán cụ thể quyết định tuyến đường.

```csharp
interface IRoute
{
    string Find(string from, string to);
}
class Navigator(IRoute route)
{
    public string Plan(string a, string b) => route.Find(a, b);
}
// new Navigator(new WalkingRoute()).Plan("A", "B")
```

### Ưu điểm

Có thể kiểm thử từng cách tính độc lập và đổi thuật toán mà không sửa Navigator.

### Nhược điểm

Bên chọn phải biết cần dùng chiến lược nào. Với phép tính ngắn, một delegate có thể gọn hơn nhiều lớp.

### Khi nào nên dùng?

Dùng khi cách tính thay đổi độc lập. Nếu chỉ khác một hằng số, ưu tiên tham số.

> Tự kiểm tra • Nếu người dùng chọn đi bộ thì thành phần nào cần biết đường cấm người đi bộ?

[Đọc thêm · Strategy](https://refactoring.guru/design-patterns/strategy) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 08. Observer

Behavioral • Một sự kiện, nhiều bên nhận

Cho phép nhiều đối tượng đăng ký nhận thông báo khi một đối tượng phát sự kiện.

### Tình huống

Khi nhiệt độ thay đổi, màn hình cần hiển thị số mới và bộ ghi cần lưu lại giá trị. Hai thành phần có vòng đời khác nhau.

![Observer · Một sự kiện, nhiều bên nhận](diagrams/p8.svg)

### Cách hoạt động

Mỗi bên đăng ký một handler. Khi nhận mẫu mới, Sensor phát sự kiện. Bên không còn quan tâm phải hủy đăng ký.

```csharp
class Sensor
{
    public event System.Action<int>? Changed;
    public void Publish(int value) => Changed?.Invoke(value);
}
// sensor.Changed += screen.Show;
// sensor.Changed += log.Write;
// sensor.Changed -= screen.Show;
```

### Ưu điểm

Có thể bổ sung bên nhận mà không sửa logic phát sự kiện.

### Nhược điểm

Quên hủy đăng ký có thể giữ đối tượng trong bộ nhớ. Với event đồng bộ, handler chạy chậm hoặc ném lỗi có thể ảnh hưởng bên phát.

### Khi nào nên dùng?

Dùng khi số bên nhận thay đổi. Nếu chỉ cần gọi đúng một hàm theo thứ tự bắt buộc, lời gọi trực tiếp rõ hơn.

> Tự kiểm tra • Sau khi màn hình đóng, thành phần nào vẫn cần nhận nhiệt độ?

[Đọc thêm · Observer](https://refactoring.guru/design-patterns/observer) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 09. Command

Behavioral • Đóng gói yêu cầu thành đối tượng

Đưa thông tin và hành động của một yêu cầu vào một object để có thể truyền, lưu hoặc thực thi sau.

### Tình huống

Nút bấm và phím tắt đều có thể lưu tài liệu. Nếu mỗi nơi tự xử lý, việc thêm hàng đợi hoặc lịch sử thao tác dễ bị lặp.

![Command · Đóng gói yêu cầu thành đối tượng](diagrams/p9.svg)

### Cách hoạt động

Gắn SaveCommand cho nút và phím tắt. Bên gọi chỉ cần Execute. Command giữ tham chiếu tới Editor và yêu cầu Editor lưu.

```csharp
interface ICommand { void Execute(); }
class SaveCommand(Editor editor) : ICommand
{
    public void Execute() => editor.Save();
}
// ICommand action = new SaveCommand(editor);
// action.Execute();
```

### Ưu điểm

Tách nơi phát yêu cầu khỏi nơi thực hiện. Có thể xếp hàng và theo dõi từng yêu cầu.

### Nhược điểm

Tăng số đối tượng. Undo cần lưu trạng thái hoặc thao tác đảo ngược, không tự xuất hiện khi dùng Command.

### Khi nào nên dùng?

Dùng khi yêu cầu cần đi qua hàng đợi hoặc có nhiều nguồn kích hoạt. Với nút đơn giản, một callback có thể đủ.

> Tự kiểm tra • Nếu xếp lệnh lưu vào hàng đợi, cần lưu bản chụp lúc bấm hay nội dung tại lúc chạy?

[Đọc thêm · Command](https://refactoring.guru/design-patterns/command) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

## 10. State

Behavioral • Cùng thao tác, kết quả tùy trạng thái

Tách hành vi theo trạng thái hiện tại. Đối tượng giữ một trạng thái và chuyển lời gọi tới trạng thái đó.

### Tình huống

Nút duy nhất trên máy nghe nhạc phát nhạc khi đang dừng và tạm dừng khi đang phát.

![State · Cùng thao tác, kết quả tùy trạng thái](diagrams/p10.svg)

### Cách hoạt động

Player gọi Toggle trên trạng thái hiện tại. Paused gọi Play rồi chuyển sang Playing. Playing thực hiện chiều ngược lại.

```csharp
interface IState { void Toggle(Player player); }
class Paused : IState
{
    public void Toggle(Player player)
    {
        player.Play();
        player.State = new Playing();
    }
}
```

### Ưu điểm

Tập trung hành vi và luật chuyển trạng thái, tránh nhiều nhánh điều kiện rải rác.

### Nhược điểm

Thêm lớp và phải kiểm tra mọi chuyển tiếp hợp lệ. Một cờ bật hoặc tắt đơn giản thường chỉ cần if.

### Khi nào nên dùng?

Dùng khi nhiều hành động phụ thuộc trạng thái hoặc có nhiều luật chuyển. Nếu chỉ cần hiển thị nhãn, enum thường đủ.

> Tự kiểm tra • Vì sao một bước chuyển do trạng thái hiện tại quyết định khác với người dùng chọn Strategy?

[Đọc thêm · State](https://refactoring.guru/design-patterns/state) · [Về bảng tra cứu](#tra-cứu-theo-mẫu)

---

[Mục lục](overview.md) · [Bài tiếp theo · Autonomy at Work](autonomy.md)
