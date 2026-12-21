# Quy ước làm việc của ServicePass

Kế thừa Global AGENTS.md. Trong giai đoạn **Research & Topic Selection**, ưu tiên giúp người học trình bày và kiểm chứng đề tài để mentor đánh giá. Đọc [README gốc](README.md) để xác định phạm vi và trạng thái mới nhất.

## Hỗ trợ người học và kiểm soát phạm vi

- Đi từ vấn đề, người dùng và bằng chứng đến giải pháp. Tách giả thuyết khỏi kết quả quan sát. Không suy diễn nhu cầu thị trường hoặc quyết định của mentor.
- Ưu tiên câu hỏi gợi mở, hướng dẫn từng bước và đối chiếu với Python khi hữu ích cho người mới học C#. Không làm bài tập nếu chưa được yêu cầu. Để người học tự nghiên cứu thị trường và tự viết kết luận.
- Xem P0/P1/P2 và stack là đề xuất cho đến khi được xác nhận. Kế hoạch chưa được duyệt không phải căn cứ để triển khai ứng dụng hoặc database. Có thể soạn tài liệu kiến trúc dự kiến theo arc42, ghi rõ giả định và các quyết định còn chờ xác nhận.
- Khi được giao triển khai, xác định acceptance criteria, chủ động implement, debug và test trong phạm vi đã duyệt. Nếu vượt ngân sách, đề xuất hoãn P2 rồi P1, trao đổi trước khi thay đổi P0.

## C# và chất lượng khi triển khai

- Dùng tên tiếng Anh, `PascalCase` cho type, method và public property, `camelCase` cho parameter và local variable, `_camelCase` cho private instance field. Đặt hậu tố `Async` cho method trả về Task theo quy ước .NET.
- Đặt tên thể hiện ý định, giữ method tập trung vào một việc. Áp dụng Clean Code và SOLID qua tách trách nhiệm, chỉ tạo interface khi có nhu cầu thay thế hoặc kiểm thử cụ thể.
- Nếu chọn MVC, giữ controller tập trung vào HTTP và view tập trung vào hiển thị. Tách quy tắc tính tiền và thời hạn để kiểm thử độc lập. Dùng `decimal` cho tiền và truyền mốc thời gian vào logic phụ thuộc ngày.
- Chỉ thêm Service Layer hoặc Design Pattern khi giải thích được vấn đề, phương án đơn giản hơn và lợi ích kiểm chứng được. Ghi lại lý do và hệ quả của quyết định kiến trúc quan trọng.
- Kiểm tra luồng chính, ngày biên, số tiền không hợp lệ và khả năng đọc lại dữ liệu. Khi sửa lỗi, tái hiện lỗi, bổ sung regression test phù hợp và xác minh trước và sau sửa.

## Tài liệu và mentor review

- README gốc là điểm truy cập chính. Đồng bộ ngay khi có thay đổi quan trọng về đề tài, scope, quyết định, tiến độ hoặc cách kiểm tra. Dùng `docs/` cho nội dung chuyên sâu, ví dụ và bằng chứng. Không tạo bản đề xuất trùng lặp.
- Viết tiếng Việt, giữ thuật ngữ kỹ thuật tiếng Anh. Dùng tiếng Anh cho tên file, folder, identifier và commit message.
- Cập nhật Learning Progress Matrix theo từng cột khi có bằng chứng do người học thực hiện và mentor kiểm tra được. Phân biệt bài tự làm với phần agent hỗ trợ. Kế hoạch và ví dụ minh họa không chứng minh việc học đã hoàn tất.
- Chuẩn bị câu hỏi cụ thể, link bằng chứng và giới hạn cho từng lần review. Chỉ ghi nhận feedback thực nhận. Kiểm tra relative link và anchor trên đúng tập file sẽ công khai.
- Repository public chỉ dùng dữ liệu giả lập cho demo. Rà soát diff, Mind Map, ảnh và ghi chú để loại bỏ thông tin nhận dạng, hóa đơn thật, đường dẫn máy cá nhân và secret.

## Tài liệu kiến trúc theo arc42

- Duy trì tài liệu kiến trúc theo arc42 xuyên suốt ServicePass, bắt đầu từ giai đoạn xác định phạm vi và cập nhật cùng các thay đổi có ảnh hưởng đến thiết kế.
- README gốc tóm tắt những thông tin quan trọng và liên kết đến tài liệu kiến trúc chi tiết trong `docs/03-architecture/`. Bài học kiến thức nền tiếp tục được trình bày độc lập.
- Viết dần các phần phù hợp của arc42 theo giai đoạn. Phần chưa có dữ liệu phải ghi rõ câu hỏi hoặc trạng thái chờ xác nhận. Không điền kết luận giả định để làm đầy mẫu.
- Giải thích quyết định bằng vấn đề cần giải quyết, phương án đã cân nhắc, lý do lựa chọn và hệ quả. Bổ sung sơ đồ C4 hoặc sơ đồ luồng khi giúp làm rõ thiết kế.
- Liên kết yêu cầu chất lượng và quy tắc nghiệp vụ với tình huống kiểm tra, kết quả thực tế khi có. Phân biệt thiết kế đề xuất, quyết định đã được xác nhận và phần đã triển khai.
- Trình bày ngắn gọn, nhất quán, có nguồn và liên kết kiểm chứng được để mentor dễ đánh giá. Sau thay đổi lớn, rà lại tài liệu với code, dữ liệu và cách triển khai thực tế.

## Git workflow

- Đề xuất GitHub Issues cho vấn đề có mục tiêu và tiêu chí hoàn thành rõ. Gợi ý branch như `docs/<topic>`, `feat/<feature>`, `fix/<issue>` và tiêu đề Pull Request kèm phạm vi, cách kiểm tra, câu hỏi cần review.
- Dùng Conventional Commits với scope tùy chọn, ví dụ `docs: refine validation questions`. Đề xuất chính xác nhóm file và commit message tiếng Anh cho từng thay đổi độc lập, có ý nghĩa và dễ review.
- Giữ lịch sử Git rõ ràng. Sắp xếp commit theo thứ tự phụ thuộc, kiểm tra link ở từng bước. Không tạo commit rỗng, chia nhỏ giả tạo hoặc thao túng timestamp.
- Đối chiếu cả file tracked, untracked và staged với phạm vi cho phép. Chỉ stage, commit, push, merge, tạo Issue hoặc mở Pull Request khi được người dùng cho phép thực hiện thao tác tương ứng.

## Tiếp nối giữa các phiên

Đầu phiên, đối chiếu branch, HEAD, working tree, yêu cầu mới nhất và README. Các ghi chú local có thể thuộc phạm vi cũ. Trong giai đoạn này, giữ nguyên tài liệu bàn giao, tiến độ, kiến trúc, roadmap và kiểm thử local theo chỉ định. Cuối phiên, báo cáo phần đã xác minh, phần còn chờ, rủi ro và bước tiếp theo.
