# ServicePass so với 6 cách theo dõi dịch vụ và thanh toán

**Desk research · 21/12/2026 · [Issue #5](https://github.com/ngotuna23a/ServicePass/issues/5)**

**Vì sao cần thêm một ứng dụng?** Nếu học viên chỉ theo dõi một khóa và cổng học đã cung cấp đủ thông tin, nhập lại dữ liệu có thể khiến họ mất thêm thời gian. Trường hợp đáng thử trước là học viên trả phí theo đợt tại nhiều trung tâm và phải mở nhiều nơi để đối chiếu.

Phần dưới tổng hợp tài liệu hỗ trợ và mô tả của nhà phát triển. Chưa dùng thử theo cùng kịch bản hoặc phỏng vấn người dùng. Câu hỏi trong cột cuối là điều cần kiểm tra, kể cả khi tài liệu chưa đề cập đến tính năng đó.

## Chọn một sản phẩm để tự thử

Ưu tiên **[Payment Calendar – Bill Planner](https://apps.apple.com/vn/app/payment-calendar-bill-planner/id6779705923)** nếu có iPhone. Theo mô tả App Store đối chiếu ngày 21/12/2026, ứng dụng có lịch trả góp, số đã trả và còn lại, nhắc trước hạn và quản lý subscription. Chưa xác minh trực tiếp khả năng giữ hạn sử dụng riêng sau khi trả đủ.

- **Bobby** phù hợp để xem cách nhập và nhắc subscription. **Sổ Thu Chi MISA** phù hợp để tham khảo lịch sử trả nợ. **Thinkific** minh họa cách tra cứu trong cổng khóa học.
- **Google Sheets và Google Calendar** là cách thay thế phổ thông. Một bên giúp tính số dư, bên kia nhắc ngày. Không cần thử cả hai hay đánh giá như sản phẩm chuyên dụng.
- Nếu không có thiết bị hoặc bị giới hạn tính năng, ghi “chưa kiểm tra” và lý do. Không kết luận ứng dụng thiếu tính năng. Không cần mua gói trả phí.

## Kịch bản dùng chung

Ngày 14/09, học viên xem lại khóa A giá 3.000.000 đồng, đã đóng 800.000 đồng và 1.200.000 đồng. Đợt cuối đến hạn 15/09. Quyền học có hiệu lực đến hết 30/11.

1. Tìm số tiền còn phải trả, hạn trả tiếp theo và ngày cuối được học. Đáp án lần lượt là **1.000.000 đồng, 15/09 và 30/11**.
2. Ghi nhận khoản cuối rồi mở lại hồ sơ. Số dư phải về 0, không còn hạn trả đang chờ, ngày cuối được học vẫn là 30/11.
3. Thêm khóa B của trung tâm khác. Thử tìm khoản tiếp theo cần trả mà không nhầm với ngày kết thúc khóa A.

Đây là dữ liệu giả lập. Ngày trả tiếp theo do học viên nhập. Nếu còn nhiều đợt, tổng số dư có thể lớn hơn số tiền đến hạn của riêng đợt tiếp theo.

## Đối chiếu theo cùng tác vụ

| Phương án | Điều nguồn công khai xác nhận | Câu hỏi khi dùng thử |
| --- | --- | --- |
| [Google Calendar và Tasks](https://support.google.com/tasks/answer/9901136) | Có thể gắn ngày giờ và nhận thông báo cho công việc. | Khi đánh dấu đã đóng tiền, làm sao giữ mốc hết hạn học và đối chiếu được tổng đã trả? |
| [Google Sheets](https://support.google.com/docs/answer/3093669?hl=en) | Hàm SUM cộng các khoản đã nhập. Có thể lập bảng với hai cột ngày và công thức tính số dư. | Khi thêm một khoản, cần sửa bao nhiêu ô? Công thức có tính cả dòng mới không? |
| [Bobby](https://apps.apple.com/us/app/bobby-track-subscriptions/id1059152023) | Tổng hợp subscription, hóa đơn sắp đến hạn và nhắc người dùng khi cần trả. | Hai khoản đóng khác nhau có thể gắn với cùng một khóa học như thế nào? |
| [Sổ Thu Chi MISA](https://api.sothuchi.vn/Help/vi-VN/) | Báo cáo theo dõi vay nợ cho xem lịch sử theo đối tượng và các giao dịch đã trả hết. | Sau khi trả đủ, có thể tra ngày hết quyền học từ lịch sử của khóa A ở đâu? |
| [Payment Calendar](https://apps.apple.com/vn/app/payment-calendar-bill-planner/id6779705923) | Quản lý trả góp, hóa đơn và subscription trên lịch, hiển thị khoản đã trả, còn lại và quá hạn. | Có thể kết thúc lịch trả ngày 15/09 và vẫn giữ mốc hết quyền học 30/11 trên cùng hồ sơ không? |
| Thinkific · [hạn học](https://support.thinkific.com/hc/en-us/articles/1500012584261-Where-can-students-view-their-course-expiry-dates) và [lịch sử thanh toán](https://support.thinkific.com/hc/en-us/articles/1500009166842-Where-can-my-student-see-an-Order-Summary-for-a-purchase-on-my-site) | Trong Order History, học viên có thể xem hạn học và giao dịch của đơn trả theo đợt. Một số trường hợp như ghi danh thủ công không hiển thị hạn tại đây. | Khi có thêm khóa B trên cổng khác, cần mở bao nhiêu nơi để biết sắp phải trả khoản nào? |

## Điểm khác biệt cần kiểm chứng

Payment Calendar đã theo dõi nhiều loại nghĩa vụ thanh toán. Thinkific đã cho phép tra hạn học và từng khoản trả trong chi tiết đơn hàng. Vì vậy, việc hiển thị ngày và tiền cùng nhau chưa đủ để kết luận ServicePass có ưu thế.

**Giả thuyết** — Với nhiều nhà cung cấp, một danh sách cá nhân có thể giảm số lần đổi ứng dụng khi tra cứu. Người dùng vẫn phải ghi từng khoản. Nếu họ bỏ sót một lần nhập, số dư sẽ sai dù công thức đúng.

| Góc nhìn | Cách thu thập bằng chứng | Điều có thể làm thay đổi đề xuất |
| --- | --- | --- |
| User Research | Đối chiếu số liệu tổng hợp câu 6, 7, 10 và 11. Không phỏng vấn trong MVP. | Người học thường quay lại cổng gốc để xác nhận và không muốn nhập lần hai. |
| Market Research | Tìm ví dụ công khai về khóa học có lịch đóng nhiều đợt và ngày kết thúc khác hạn đóng tiền. | Điều khoản chỉ chứng minh hình thức thu phí tồn tại. Chưa thể suy ra quy mô nhu cầu. |
| Competitor Analysis | Tự thử cùng kịch bản trên Payment Calendar nếu có điều kiện. So với wireframe về thông tin nhìn thấy, chưa so tốc độ. | Nếu cách hiện tại cho kết quả đúng với ít công sức hơn, cần thu hẹp hoặc xem xét lại đề tài. |

## Cách ghi kết quả thử

Ghi riêng thời gian thiết lập ban đầu và thời gian cập nhật một khoản. Với mỗi cách làm, ghi số lần đổi màn hình, số trường phải sửa, câu trả lời sai hoặc thiếu và khả năng tra lại sau khi đóng đủ. Ghi phiên bản, ngày thử và giới hạn truy cập. Nếu chưa thao tác được, đánh dấu **chưa kiểm tra**.

**Câu hỏi cho mentor** — Nên ưu tiên giảm số bước nhập một khoản hay giảm số lần chuyển ứng dụng khi tra nhiều khóa học?

[Kế hoạch nghiên cứu](README.md) · [Đề xuất chọn đề tài](topic-selection.md) · [README chính](../../README.md)
