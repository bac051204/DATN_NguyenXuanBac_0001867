# Cẩm nang "vibe coding" với Claude Code (dùng cho dự án mới)

## 1. Thứ tự dựng sản phẩm từ số 0
- [ ] Viết `CLAUDE.md`: quy tắc làm việc, khế ước tên/kiểu dữ liệu, kiến trúc, lệnh build/test (mẫu: `docs/CLAUDE.md.template`).
- [ ] Tài liệu trước code: mô tả yêu cầu → use case → thiết kế CSDL → kiến trúc → backlog.
- [ ] Scaffold solution theo lớp, build xanh, endpoint health.
- [ ] Tầng dữ liệu: entity, DbContext, migration đầu tiên, seed.
- [ ] API: repository/service, DTO, validation, xử lý lỗi tập trung.
- [ ] Xác thực + phân quyền (secure by default).
- [ ] Nghiệp vụ lõi, có transaction, có test cho từng quy tắc.
- [ ] Giao diện gọi API qua một client duy nhất.
- [ ] Tính năng nâng cao (báo cáo, xuất file, AI).
- [ ] Rà soát bảo mật + logging → test + độ phủ → Docker → deploy → báo cáo.

## 2. Mẫu prompt 4 phần
```text
Mục tiêu: <điền vào: muốn có gì, một câu>
Ngữ cảnh: <điền vào: đang có gì, file/class liên quan, bài trước đã làm gì>
Ràng buộc:
- <điền vào: tên, kiểu dữ liệu, kiến trúc, thư viện được/không được dùng>
- Comment code tiếng Anh; không thêm tính năng ngoài yêu cầu.
- Trình bày kế hoạch trước nếu đụng hơn 1 file.
Tiêu chí chấp nhận:
- <điền vào: build/test pass, endpoint X trả Y, dữ liệu Z trong DB>
```

## 3. Ràng buộc an toàn mặc định (dán vào mọi prompt liên quan)
- Secret (chuỗi kết nối, khóa JWT, API key) chỉ ở user-secrets/biến môi trường; không commit `.env`; không in secret ra log hay chat.
- LLM chỉ gọi từ server; API key không bao giờ xuống client.
- Không hard-code model ID rải rác: một chỗ cấu hình duy nhất, tra tên hiện hành ở tài liệu chính thức.
- Giới hạn `max_tokens`, độ dài input, số vòng tool; rate limit theo người dùng.
- Chống prompt injection: luật trong `system`, nội dung người dùng/tài liệu là dữ liệu không đáng tin; quyền kiểm ở server, không giao cho model.
- Truy vấn qua ORM tham số hóa; không nối chuỗi SQL; sắp xếp theo danh sách trắng.
- Mặc định mọi endpoint cần đăng nhập và đúng vai trò; trả lỗi theo chuẩn (400/401/403/404/409).

## 4. Đọc diff và kiểm chứng trước khi chấp nhận
- [ ] Đọc diff từng file: có tạo trùng lớp/DTO? có đổi tên lệch khế ước? có secret?
- [ ] `build` 0 lỗi, 0 cảnh báo mới; `test` xanh; có test mới cho quy tắc mới.
- [ ] Migration: đọc file sinh ra trước khi `update`; kiểm dữ liệu cũ có được giữ.
- [ ] Chạy thật: gọi endpoint (Swagger/curl), soi DB bằng câu SELECT, mở giao diện.
- [ ] Kiểm package lỗ hổng (`dotnet list package --vulnerable`).
- [ ] Ghi quyết định và bẫy đã gặp vào tài liệu dự án.

## 5. Cạm bẫy thường gặp
| Cạm bẫy | Cách tránh |
|---|---|
| Prompt các bài mâu thuẫn nhau (tên role, mã lỗi, tên cột) | Chốt khế ước một lần trong `CLAUDE.md`; lệch thì theo khế ước và ghi lại |
| AI dựng lại thứ đã có (service, DTO trùng) | Yêu cầu đọc code hiện có trước, "mở rộng, không dựng lại" |
| Test xanh nhưng chạy thật lỗi | Luôn chạy app thật một lần; test với DB thật hoặc gần thật (SQLite) thay vì mock hết |
| Provider test khác production (SQLite vs SQL Server) | Biết giới hạn (decimal, transaction); kiểm phần khác biệt trên DB thật |
| Gói thư viện có lỗ hổng | Quét lỗ hổng sau mỗi lần thêm package; chọn bản đã vá |
| Phiên làm việc bị ngắt giữa chừng | Ghi tiến độ vào một file trong repo, commit theo từng bài |
