# Đánh giá và chọn đề tài
> Phương án đề nghị • ServicePass cho học viên đóng học phí trực tiếp cho trung tâm theo đợt. Mỗi hồ sơ có một thời hạn học, lịch sử các lần trả và tối đa một hạn trả tiếp theo do người dùng nhập.

![Mind Map • Đánh giá đề tài](maps/servicepass.svg)

[Bản XMind](maps/servicepass.xmind) · [Dàn ý Markdown](maps/servicepass.md)

## Vì sao ưu tiên trường hợp này?
| Phương án | Giá trị để kiểm tra | Quyết định sơ bộ |
| --- | --- | --- |
| Gym trả trước một lần | Thấy rõ thời hạn, ít dữ liệu về các lần trả. | Giữ làm phản ví dụ. Không suy ra số buổi từ số ngày. |
| Khóa học trả nhiều đợt | Kiểm tra được cả số dư, hạn trả và hạn học bằng một hồ sơ. | Chọn làm kịch bản đầu tiên. |
| Subscription tự gia hạn | Cần làm rõ chu kỳ, gia hạn và hủy. | Hoãn để giới hạn phạm vi trong 14 ngày. |

## Ai thu tiền?

Chỉ tính số dư với trung tâm. Nếu một bên cho vay đã thanh toán đủ cho trung tâm, học phí còn thiếu tại trung tâm bằng 0 dù người học có thể còn khoản vay. Gộp hai khoản sẽ làm sai số dư. MVP đề xuất loại trừ lịch trả ngân hàng, lãi và đối soát bên thứ ba.

Ưu tiên kiểm tra người học phải tra cứu ở nhiều nơi. Dùng trường hợp một cổng học đã hiển thị đủ thông tin để tìm phản ví dụ. Cả hai đều là giả thuyết tuyển người tham gia.

## Kịch bản để mentor duyệt
Ngày 14/09 còn nợ 1 triệu, hạn trả 15/09, học đến hết 30/11. Khi ghi nhận nốt 1 triệu và mở lại hồ sơ, số dư phải là 0, không còn khoản chờ trả và ngày hết quyền học vẫn là 30/11.

Chỉ cảnh báo hạn học trong app. Hạn thanh toán được hiển thị riêng. Đề xuất không xử lý thanh toán thật, không chia lịch trả tự động và không đếm buổi.

> Điều kiện xem xét lại • Nếu người học tra được mọi thứ thuận tiện trong cổng hiện có hoặc không muốn nhập lại, cần thu hẹp hoặc đổi hướng. Chưa có dữ liệu để kết luận nhu cầu thị trường.

[Đối chiếu công cụ và cách kiểm chứng](desk-research.md) · [Kế hoạch xác thực](README.md)

---

[ServicePass](../../README.md) · [Mục lục bài đọc](../01-learning/overview.md)
