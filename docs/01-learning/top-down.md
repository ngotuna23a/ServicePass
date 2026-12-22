# Top-down · Phân rã đến đâu thì dừng?

[Mục lục học tập](README.md) / [Tiếp theo · SOLID](solid.md)

Top-down là cách đi từ kết quả cần đạt xuống các câu hỏi nhỏ hơn. Mỗi nhánh con giúp trả lời một phần câu hỏi cha. Mind Map là một cách trình bày quá trình đó.

## 1. Bắt đầu bằng kết quả quan sát được

Khách chọn cách nhận hàng và thấy ngay tổng tiền. Với cùng một giỏ 300.000 đ, hãy tính nhẩm 4 kết quả trước khi nhìn sơ đồ.

![4 cách nhận hàng, cùng giỏ hàng nhưng tổng tiền khác nhau](maps/shipping.svg)

Trong bài này, tiền hàng là số tiền trước phí giao. Giao thường miễn phí từ 500.000 đ, dưới mốc ấy thu 20.000 đ. Giao nhanh luôn thu 40.000 đ. Khách tự đến lấy được miễn phí. Giao trong ngày luôn thu 60.000 đ. Giả sử mọi số tiền đều nằm trong phạm vi tính toán của `decimal`.

## 2. Dùng câu hỏi để chia nhỏ

```mermaid
flowchart TD
    A["Khách phải trả bao nhiêu?"] --> B["Đầu vào hợp lệ?"]
    A --> C["Phí giao là bao nhiêu?"]
    A --> D["Cộng và kiểm tra"]
    B --> E["Từ chối số âm"]
    C --> F["Chọn theo cách nhận"]
    F --> G["Giao thường theo ngưỡng"]
    F --> H["Giao nhanh, tự lấy hoặc giao trong ngày"]
    D --> I["Phí không âm"]
    D --> J["Tổng bằng tiền hàng cộng phí"]
```

Đọc từ trên xuống để chia việc. Đọc ngược từ lá lên để tìm lỗ hổng. Ví dụ, nếu chỉ biết phí giao thường là 20.000 đ, ta vẫn chưa trả lời được đơn đúng 500.000 đ tính thế nào.

| Câu hỏi | Ai quyết định? | Dấu hiệu đã phân rã đủ |
| --- | --- | --- |
| Có nhận tiền hàng âm? | Checkout | −1 bị từ chối trước khi tính phí |
| Ai biết khách chọn gì? | Nơi gọi, trong demo là Program | Chọn Express thì cộng đúng 40.000 đ |
| Đạt ngưỡng chưa? | Standard | Có test ngay dưới, đúng và trên ngưỡng |
| Phí âm thì sao? | Checkout | Dừng và báo lỗi thay vì âm thầm giảm tổng |

**Điểm dừng** là khi bạn có thể nêu đầu vào, quy tắc, đầu ra và cách kiểm tra độc lập. Một lá có thể chỉ cần một dòng code. Việc tạo một class cho mỗi lá thường khiến người đọc phải mở quá nhiều file.

## 3. Biến một lá thành test

Viết theo Given / When / Then. Giả sử đơn 500.000 đ, khi chọn giao thường, tổng phải bằng 500.000 đ. Thử thêm hai hàng xóm để tìm lỗi so sánh.

| Tiền hàng | Phí | Tổng kỳ vọng | Lỗi có thể phát hiện |
| ---: | ---: | ---: | --- |
| 499.999 | 20.000 | 519.999 | Miễn phí quá sớm |
| 500.000 | 0 | 500.000 | Dùng `>` thay cho `>=` |
| 500.001 | 0 | 500.001 | Chỉ miễn ở đúng mốc |

Tổng tiền giảm khi tăng tiền hàng thêm 1 đ ở ngưỡng. Điều này phù hợp quy tắc đã cho. Nếu người đặt yêu cầu thấy vô lý, hãy hỏi lại chính sách trước khi đổi công thức.

## 4. Tự vẽ trong XMind

1. Mở [bản mẫu](maps/lesson.xmind) để xem cách tổ chức kiến thức, sau đó tạo bản trống để phân rã nghiệp vụ.
2. Đặt chủ đề trung tâm là “Khách phải trả bao nhiêu?”. Tạo ba nhánh đầu vào, tính phí, tính tổng.
3. Dưới tính phí, bắt đầu với 3 cách nhận (giao thường, giao nhanh, tự lấy). Dưới giao thường, thêm ba giá trị biên kèm tổng mong đợi.
4. Thêm giao trong ngày (SameDay) 60.000 đ. Khoanh vùng nhánh cần đổi. Nếu phải sửa cả kiểm tra đầu vào, hãy giải thích tại sao.
5. Đóng bản mẫu và thử trình bày cây trong 60 giây.

**Giới hạn.** Top-down giúp thấy phạm vi và chỗ thiếu quy tắc. Nếu giả định gốc sai, cây chi tiết vẫn có thể sai. Hãy đi ngược bằng một đơn cụ thể và đối chiếu với hành vi khách thực sự mong muốn.
