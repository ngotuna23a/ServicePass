# Business Rules cho dịch vụ trả phí theo đợt

**Đề xuất để mentor review** · [Issue #5](https://github.com/ngotuna23a/ServicePass/issues/5) · Chưa triển khai hoặc chạy kiểm thử.

Một học viên có thể đã trả đủ nhưng vẫn còn ba tháng học. Ngược lại, khóa học có thể đã kết thúc mà học viên vẫn còn nợ. Vì vậy, hồ sơ cần trả lời riêng hai câu hỏi **còn được học đến ngày nào** và **còn phải trả bao nhiêu**.

## 11 quy tắc đề xuất

Ví dụ dùng VND và ngày theo lịch địa phương. Mỗi hồ sơ lưu tối đa một hạn trả tiếp theo do người dùng nhập. Ứng dụng ghi nhận khoản đã trả, không chuyển tiền hoặc tự chia kỳ.

| ID | Quy tắc | Kết quả cần quan sát |
| --- | --- | --- |
| BR-01 | Ngày bắt đầu phải bằng hoặc trước ngày kết thúc. Đề xuất tính cả ngày cuối. | Khóa một ngày hợp lệ. Với ngày cuối 30/11, từ 01/12 mới hiện hết hạn. |
| BR-02 | Tổng phí phải lớn hơn 0. | Từ chối lưu tổng phí bằng 0 hoặc âm. |
| BR-03 | Mỗi khoản thanh toán phải lớn hơn 0. | Khoản bằng 0 hoặc âm không tạo dòng lịch sử và không đổi số dư. |
| BR-04 | Khoản mới không được vượt số dư trước khi ghi. | Cho phép trả vừa đủ. Từ chối toàn bộ khoản vượt và giữ nguyên dữ liệu trước đó. |
| BR-05 | Số dư bằng tổng phí trừ tổng các khoản thanh toán hợp lệ đã lưu. | Có thể trả nhiều đợt với số tiền khác nhau. Khi mở lại, số dư phải khớp lịch sử. |
| BR-06 | Ghi nhận khoản trả không làm thay đổi thời hạn sử dụng. | Trả đủ ngày 15/09 vẫn giữ ngày cuối được học là 30/11. |
| BR-07 | Hết hạn sử dụng không xóa số dư hoặc lịch sử thanh toán. | Sau ngày cuối vẫn xem được khoản còn thiếu và có thể ghi nhận thanh toán. |
| BR-08 | Khi số dư bằng 0, không còn hạn trả đang chờ. Nếu còn nợ nhưng chưa biết hạn tiếp theo, cho phép để trống. | Khi trả đủ, giữ lịch sử và xóa hạn trả đang chờ. Khi chưa biết hạn, hiện “Chưa xác định” và không suy ra hạn từ ngày kết thúc khóa học. |
| BR-09 | Khi sửa tổng phí, kiểm tra tổng mới dương và ít nhất bằng tổng đã trả. | Nếu hợp lệ, tính lại số dư. Nếu sai, giữ nguyên phí, lịch sử và hạn trả. |
| BR-10 | Đề xuất cho phép sửa số tiền ghi nhầm sau khi xác nhận. Tổng mới bằng tổng đã trả trừ khoản cũ cộng khoản thay thế. | Khoản thay thế phải dương, tổng đã trả mới không vượt tổng phí. Sửa đúng dòng, giữ ngày trả và số dòng. Hủy hoặc lỗi thì giữ nguyên hồ sơ. |
| BR-11 | Sau khi ghi hoặc sửa, áp dụng BR-08 trên số dư mới. Nếu còn thiếu, cho người dùng giữ, đổi hoặc bỏ hạn hiện có. | Khi số dư từ 0 chuyển thành dương, hạn mặc định là “Chưa xác định”. Không khôi phục hạn cũ hoặc tự dời sang tháng sau. |

## Cách đọc trạng thái

| Thông tin | Cách xác định |
| --- | --- |
| Quyền sử dụng | Chưa bắt đầu nếu hôm nay trước ngày bắt đầu. Còn hiệu lực từ ngày bắt đầu đến hết ngày cuối. Hết hạn từ ngày kế tiếp. |
| Thanh toán | Chưa trả khi tổng đã trả bằng 0. Đã trả một phần khi tổng đã trả lớn hơn 0 và nhỏ hơn tổng phí. Đã trả đủ khi số dư bằng 0. |
| Cảnh báo | P0 hiện chỉ đề xuất đánh dấu dịch vụ sắp hết hạn trong ứng dụng. Cảnh báo quá hạn thanh toán là đề xuất riêng, có thể đi kèm trạng thái chưa trả hoặc đã trả một phần. |

**Phân biệt số dư với khoản đến hạn.** Nếu còn nợ 2 triệu đồng chia hai đợt, hồ sơ hiện chỉ biết tổng số dư và ngày trả kế tiếp. Không được hiển thị toàn bộ 2 triệu là số phải trả vào ngày đó nếu chưa có dữ liệu về số tiền từng kỳ.

## Acceptance Criteria

Mỗi dòng là một tình huống giả lập độc lập. Dữ liệu mặc định là khóa học từ 01/09 đến 30/11, tổng phí 3.000.000 đồng, đã đóng 800.000 và 1.200.000 đồng, hạn trả tiếp theo 15/09.

| ID | Given · Đầu vào | When · Thao tác | Then · Kết quả mong đợi | Quy tắc |
| --- | --- | --- | --- | --- |
| AC-01 | Tạo khóa mới, bắt đầu 01/09 | Thử ngày cuối 31/08 rồi 01/09 | Lần đầu bị từ chối, lần sau hợp lệ nếu các trường khác đúng | BR-01 |
| AC-02 | Tạo khóa mới | Lần lượt nhập tổng phí 0 và −1 đồng | Cả hai lần đều không tạo hồ sơ | BR-02 |
| AC-03 | Còn thiếu 1.000.000 đồng | Thử ghi 0, −1 và 1.000.001 đồng | Cả ba lần đều bị từ chối. Lịch sử vẫn có 2 khoản, số dư không đổi | BR-03, BR-04 |
| AC-04 | Ngày 14/09, còn thiếu 1.000.000 đồng | Ghi thêm 300.000 đồng, giữ hạn 15/09 và mở lại | Đã trả một phần, còn 700.000 đồng, lịch sử có 3 khoản, hạn học vẫn là 30/11 | BR-04, BR-05, BR-06 |
| AC-05 | Ngày 15/09, còn thiếu 1.000.000 đồng | Ghi đúng 1.000.000 đồng và mở lại | Đã trả đủ, số dư 0, lịch sử có 3 khoản, không còn hạn trả đang chờ, vẫn được học đến hết 30/11 | BR-04, BR-05, BR-06, BR-08 |
| AC-06 | Ngày 30/11, còn thiếu 1.000.000 đồng | Tra lại ngày 01/12 rồi ghi nốt 1.000.000 đồng | Trước khi trả, khóa đã hết hạn và vẫn còn nợ. Sau khi trả, số dư về 0 và khóa vẫn hết hạn | BR-01, BR-06, BR-07, BR-08 |
| AC-07 | Còn nợ, chưa có lịch thu đợt sau | Lưu khi để trống hạn trả và mở lại | Vẫn hiển thị số dư, hạn trả chưa xác định, không dùng 30/11 làm hạn trả | BR-05, BR-08 |
| AC-08 | Đã trả 2.000.000 đồng | Hạ phí xuống 1.900.000 rồi thử lại với 2.000.000 | Lần đầu bị từ chối, lần sau số dư về 0, bỏ hạn trả, giữ 2 khoản và hạn học | BR-09, BR-08 |
| AC-09 | Đã trả 800.000 và 1.200.000 đồng | Sửa khoản thứ hai thành 2.300.000 rồi thử 900.000 và xác nhận | Lần đầu bị từ chối. Lần sau đã trả 1.700.000, còn 1.300.000, vẫn 2 dòng. Chọn giữ hạn 15/09 và kiểm tra lại khi mở hồ sơ | BR-10, BR-11 |
| AC-10 | Đã trả đủ bằng 800.000, 1.200.000 và 1.000.000 đồng | Sửa khoản cuối thành 700.000 và xác nhận | Còn thiếu 300.000, hạn trả chưa xác định, hạn học 30/11, vẫn 3 dòng | BR-05, BR-10, BR-11 |
| AC-11 | Còn thiếu 1.000.000 đồng | Sửa khoản thứ hai rồi hủy xác nhận | Mở lại thấy đúng hai khoản ban đầu, hạn 15/09 và số dư cũ | BR-10 |
| AC-12 | Còn thiếu 1.000.000 đồng | Ghi 300.000 và đổi hạn sang 20/09, sau đó bỏ hạn | Còn 700.000, lần lượt thấy 20/09 rồi “Chưa xác định”. Hạn học không đổi | BR-06, BR-08, BR-11 |

## Ngày biên và cảnh báo

Đề xuất thử ngưỡng 7 ngày theo ngày địa phương tại Việt Nam. Với khóa đang hiệu lực đến 30/11, ngày 22/11 chưa cảnh báo, 23/11 bắt đầu cảnh báo, 30/11 hiện “Hết hạn hôm nay”, 01/12 hiện “Đã hết hạn”. Không đánh dấu sắp hết hạn cho khóa chưa bắt đầu. Thử các mốc với cùng hồ sơ và thay đổi ngày quan sát.

Ngày cuối là mốc đã nhập theo thỏa thuận. Nếu nơi cung cấp ngừng hoạt động sớm, ứng dụng không tự biết hoặc tự xóa khoản còn thiếu. Nếu sau này hỗ trợ bảo lưu, cần phân biệt cộng 30 ngày vào 15/10/2027 (14/11/2027) với cộng một tháng lịch (15/11/2027).

## Điểm cần chốt

- Ngưỡng 7 ngày có phù hợp để demo không?
- Có đưa sửa khoản ghi nhầm vào P0? BR-10 chỉ xử lý sai số tiền. Ghi trùng nguyên khoản, hoàn tiền và lưu lịch sử chỉnh sửa cần quyết định riêng.
- Khi còn nợ, có cần biết số tiền của riêng đợt kế tiếp ngay trong MVP không?
- Nếu bổ sung cảnh báo quá hạn thanh toán, có thống nhất chỉ cảnh báo từ ngày sau hạn trả khi vẫn còn nợ và đã biết hạn không?

[Đề xuất đề tài](topic-selection.md) · [Đối chiếu 6 phương án](desk-research.md) · [Phạm vi MVP](../../README.md#5-proposed-mvp-scope)
