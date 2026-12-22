# Tài liệu ServicePass

[Bài đọc và Mind Map](01-learning/README.md) · [Strategy](01-learning/strategy.md) · [Observer](01-learning/observer.md) · [Đánh giá đề tài](02-product/topic-selection.md)

[Trở về trang chủ](../README.md)

README gốc trình bày đề tài và tiến độ để mentor review. Thư mục này dành cho kế hoạch chi tiết, bài nghiên cứu và bằng chứng thực hành khi có.

## Điều hướng

| Cần tìm | Tài liệu | Nội dung cần xem |
| --- | --- | --- |
| Cách người học chứng minh kiến thức | [Learning and Research](01-learning/README.md) | Phương pháp tự học, bài tập, deliverables và tiêu chí cho từng cột tiến độ |
| Cách đánh giá đề tài | [Product Research](02-product/README.md) | Kế hoạch khảo sát, đối chiếu giải pháp, kiểm tra giả thuyết và lựa chọn đề tài |
| Người dùng ưu tiên gì? | [Khảo sát](02-product/survey-2026-12-21.md) | Biểu đồ, giới hạn mẫu và giả thuyết |
| Dự kiến làm gì trước? | [User Stories](02-product/user-stories.md) | Liên kết P0 với tiêu chí kiểm tra |
| Người dùng thao tác ra sao? | [User Flow và Wireframe](02-product/user-flow.md) | 4 màn hình và cách thử |
| Cách thử luồng học phí | [Phiếu dùng thử](02-product/walkthrough.md) | Hai trạng thái hồ sơ, hướng dẫn quan sát và phiếu ghi |
| Cách kiểm tra yêu cầu | [Business Rules](02-product/business-rules.md) | Tình huống hợp lệ, lỗi và ngày biên |
| Kiến trúc dự kiến | [arc42](03-architecture/overview.md) | Mục tiêu chất lượng, ràng buộc, quyết định còn mở |
| Quyết định kiến trúc | [ADR](03-architecture/decisions.md) và [cấu trúc Solution](03-architecture/project-structure.md) | Phương án, hệ quả và lựa chọn mở |
| Dữ liệu và chất lượng | [Quyền và rủi ro](03-architecture/security-and-risks.md) và [kế hoạch test](05-testing/strategy.md) | Phân tách tài khoản, tính tiền và kiểm thử |
| Thiết kế hệ thống | [C4 và ERD](03-architecture/system-design.md) | Tài khoản, quyền sở hữu và dữ liệu theo kỳ |
| Cách phối hợp với agent | [Quy ước dự án](../AGENTS.md) | Ranh giới hỗ trợ, Git workflow và chuẩn bị review |

## Quản lý bằng chứng

- Giữ mỗi nội dung chi tiết ở một nơi. Khi có bài làm, thêm link trực tiếp đến phần liên quan từ Learning Progress Matrix hoặc mục Product Research ở trang chủ.
- Đặt Mind Map, ví dụ và tài liệu kỹ thuật cạnh bài nghiên cứu tương ứng khi có nội dung để review. Nếu cần công cụ chuyên dụng, cung cấp bản xem được trên GitHub và mô tả ngắn.
- Ghi điều kiện tái hiện cho ví dụ thực hành. Với nghiên cứu người dùng, chỉ lưu tóm tắt ẩn danh và tách phát biểu gốc khỏi diễn giải.
- Với nguồn bên ngoài, ghi tác giả hoặc tổ chức, tên tài liệu, link trực tiếp, ngày kiểm tra và nhận định được hỗ trợ. Phân biệt nguồn dự định đọc với nguồn thực sự sử dụng.

## Chuẩn viết tài liệu

- Viết Markdown tương thích GitHub, dùng tiếng Việt rõ ràng và giữ thuật ngữ kỹ thuật tiếng Anh. Đặt tên file và folder bằng tiếng Anh.
- Dùng relative link đúng chữ hoa, chữ thường đến nội dung đã tồn tại. Chỉ bổ sung tài liệu vào index khi có nội dung để review.
- Phân biệt giả thuyết, quan sát, quyết định và kết quả kiểm tra. Nêu nguồn và giới hạn bằng chứng. Chỉ dùng Mermaid nếu sơ đồ giúp hiểu quan hệ hoặc trình tự tốt hơn văn bản.
- Dùng dữ liệu giả lập cho ví dụ công khai.

## Gợi ý cho bài nghiên cứu độc lập

| Section | Câu hỏi để người học tự trả lời |
| --- | --- |
| Overview | Chủ đề là gì và phạm vi nghiên cứu đến đâu? |
| Why | Vấn đề nào khiến chủ đề này đáng nghiên cứu? |
| How | Cơ chế hoặc các bước thực hiện là gì? |
| Advantages and Disadvantages | Lợi ích, chi phí và giới hạn là gì? |
| When to Use | Điều kiện nào phù hợp và khi nào nên tránh? |
| Practical Example | Có thể tái hiện bài thực hành và kiểm tra kết quả thế nào? |
| Alternatives | Có cách đơn giản hơn không? Khi nào nên chọn cách đó? |
| Key Takeaways | Người học tự rút ra điều gì và còn điểm nào chưa rõ? |
| References | Đã sử dụng nguồn nào cho nhận định nào? |

Chủ đề lập trình cần có ví dụ C#. Khi so sánh cách viết hoặc refactor, bổ sung **Before/After Code** cùng cách kiểm tra hành vi. Ghi rõ phần đã chạy và phần chỉ mang tính minh họa.
