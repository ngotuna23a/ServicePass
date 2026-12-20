# Kế hoạch học Software Engineering

[Bản tổng hợp 7 chủ đề và 3 Mind Map](overview.md) · [Đề xuất chọn đề tài](../02-product/topic-selection.md)

Bài đọc phục vụ ôn tập. Chỉ cập nhật ma trận sau khi có phần tự diễn giải, bài làm và bằng chứng theo tiêu chí bên dưới.

[Trở về ServicePass](../../README.md)

Mục tiêu là để người học có thể giải thích một lựa chọn bằng ví dụ tự làm, chỉ ra giới hạn và bảo vệ quyết định trước mentor. Đây là kế hoạch học tập, chưa có kết quả đánh giá.

## Phương pháp và deliverables

1. **Đặt câu hỏi.** Chọn một vấn đề trong tình huống dịch vụ trả nhiều đợt. Vẽ XMind từ mục tiêu đến giả thuyết, dữ liệu cần biết và câu hỏi còn mở.
2. **Nghiên cứu.** Đọc nguồn gốc, ghi rõ phần đã kiểm tra và diễn giải bằng lời của mình theo cấu trúc bài nghiên cứu trong mục lục tài liệu.
3. **Thực hành.** Tạo ví dụ tối thiểu có thể kiểm tra. Với C#, bắt đầu bằng kiểu dữ liệu và method quen thuộc, đối chiếu với Python khi cần. Ghi đầu vào, dự đoán, kết quả quan sát và điểm chưa hiểu.
4. **Đánh giá.** So sánh với cách làm đơn giản hơn, tự quyết định nên dùng, hoãn hay bỏ qua. Nêu điều kiện có thể làm thay đổi quyết định.
5. **Review.** Chọn một bằng chứng cho mỗi nhận định, ghi cách kiểm tra lại và câu hỏi cho mentor. Phân biệt phần tự thực hiện với gợi ý nhận được.

| Chặng dự kiến | Deliverables | Tiêu chí tự kiểm tra |
| --- | --- | --- |
| Chọn đề tài | Mind Map, câu hỏi nghiên cứu và nhật ký quyết định | Mỗi nhánh chính dẫn đến một giả thuyết có thể bác bỏ |
| Luyện kỹ năng | Bài nghiên cứu, ví dụ C# độc lập và kết quả kiểm tra | Có thể tái hiện, giải thích cả trường hợp lỗi và so sánh phương án |
| Đánh giá áp dụng | Nhận xét từng kỹ thuật, bằng chứng sử dụng nếu có | Truy được từ vấn đề đến lựa chọn, chi phí và giới hạn |

Ưu tiên chặng chọn đề tài trong giai đoạn hiện tại. Các bài C# dự kiến là bài tập học tập, không đòi hỏi khởi tạo sản phẩm.

## Cách đánh giá tiến độ

| Cột | Điều kiện ghi nhận |
| --- | --- |
| Research | Có bài nghiên cứu do người học tự diễn giải theo cấu trúc quy định, có nguồn tham khảo và giới hạn áp dụng. |
| Practice | Có bài làm, đầu vào, cách tái hiện và kết quả thực tế. Với chủ đề lập trình, có ví dụ C# và cách kiểm tra. |
| Applied | Có bằng chứng kỹ thuật hoặc phương pháp đã được dùng trong sản phẩm, tài liệu hay quy trình thực tế của ServicePass và đã kiểm tra tác dụng. |
| Evidence | Link đến bài làm, section, diff, test hoặc quyết định cụ thể có thể review được. Ghi rõ link nào hỗ trợ cột nào. |

Giữ dấu **—** khi chưa có bằng chứng. Chỉ đổi sang **✓** khi đáp ứng tiêu chí và có link trong cùng hàng. Khi quyết định không áp dụng, giữ Applied ở **—** và liên kết giải thích trong Evidence nếu đã có. Việc đọc tên chủ đề hay tạo file kế hoạch chưa đủ để đánh dấu Research.

## Lộ trình theo chủ đề

| Topic | Research | Practice | Câu hỏi áp dụng vào ServicePass |
| --- | --- | --- | --- |
| Top-down Approach using XMind | Tìm cách phân rã mục tiêu đến công việc kiểm chứng được | Vẽ XMind từ vấn đề đến luồng, giả thuyết và task | Mỗi nhánh có truy được về nhu cầu cụ thể không? |
| Product Research | So sánh cách thu thập và đánh giá bằng chứng | Ghi nhận một tình huống thực tế đã ẩn danh và tìm phản ví dụ | Bằng chứng nào đủ để ưu tiên một luồng? |
| Clean Code | Tìm tiêu chí đặt tên và chia method | Refactor ví dụ C# tính số tiền còn lại, giữ test trước và sau | Cách viết nào làm rõ quy tắc nghiệp vụ? |
| Code Quality | Phân biệt tính đúng, khả năng đọc và khả năng kiểm thử | Review một thay đổi C# nhỏ, ghi lỗi và kiểm tra sau sửa | Tiêu chí nào phát hiện rủi ro sai tiền hoặc sai ngày? |
| SOLID Principles | Xem từng nguyên tắc SRP, OCP, LSP, ISP, DIP và giới hạn | So sánh hai cách tổ chức ví dụ C#, đánh giá cả năm nguyên tắc | Tách trách nhiệm nào giúp sửa quy tắc mà ít ảnh hưởng nơi khác? |
| Autonomy at Work | Tìm hiểu phạm vi tự quyết và khi cần báo trở ngại | Lập kế hoạch, ghi một quyết định và tự đánh giá cuối ngày | Khi nào cần giảm scope hoặc hỏi mentor? |
| arc42 | Khảo sát mục đích 12 section | Chọn thông tin cần ghi cho một luồng mẫu | Section nào cần chi tiết để người khác hiểu quyết định? |
| C4 Model | So sánh các mức biểu diễn | Phác thảo Context và thử giải thích ranh giới cho người khác | Thêm Container có làm rõ điều gì còn mơ hồ? |

## Mười Design Patterns

Với mỗi pattern, tìm hiểu vấn đề nó giải quyết, thực hành bằng ví dụ C# nhỏ tách khỏi MVP và so sánh với giải pháp đơn giản cùng đầu vào. Các tình huống sau chỉ là bài tập. Không thêm tính năng để có chỗ dùng pattern.

| Nhóm | Pattern | Research | Practice | Câu hỏi áp dụng |
| --- | --- | --- | --- | --- |
| Creational | Singleton | Vòng đời và trạng thái dùng chung | Kiểm tra hai test cùng dùng một cấu hình | Trạng thái chia sẻ có làm test phụ thuộc nhau? |
| Creational | Factory Method | Điểm thay đổi khi tạo đối tượng | Thử tạo hai loại bản ghi mẫu | Cách khởi tạo có thực sự khác nhau? |
| Creational | Builder | Khởi tạo theo bước | Tạo dữ liệu test dịch vụ với các trường tùy chọn | Test có dễ đọc hơn cách khởi tạo trực tiếp? |
| Structural | Adapter | Sự khác biệt giữa hai interface | Chuyển hai định dạng ngày giả lập về cùng đầu vào | Có nguồn dữ liệu nào thực sự cần chuyển đổi? |
| Structural | Facade | Ranh giới và phối hợp nhiều thao tác | So sánh hai cách tập hợp dữ liệu tổng quan | Có giảm logic lặp ở nhiều nơi gọi? |
| Structural | Decorator | Ghép thêm hành vi | Thử đo thời gian cho một phép tính mẫu | Có nhu cầu gắn và tháo hành vi độc lập? |
| Behavioral | Strategy | Các thuật toán thay thế nhau | So sánh hai quy tắc nhắc hạn giả định | Đã xác thực nhiều quy tắc cùng tồn tại chưa? |
| Behavioral | Observer | Quan hệ giữa sự kiện và bên nhận | Mô phỏng thay đổi ngày hết hạn và theo dõi bên nhận | Có nhiều phản ứng độc lập cần quản lý? |
| Behavioral | Command | Biểu diễn một yêu cầu thao tác | So sánh gọi trực tiếp và đóng gói thao tác ghi tiền | Cần quản lý thao tác riêng với nơi gọi không? |
| Behavioral | State | Hành vi theo trạng thái và chuyển tiếp | Kiểm tra các mốc trước, đúng và sau hạn | Hành vi có đủ phức tạp để tách khỏi phép so sánh ngày? |

Nếu thiếu thời gian, dùng chung đầu vào cho các bài so sánh và ghi riêng kết quả từng pattern. Giữ dấu **—** cho phần chưa kiểm chứng.
