# Dàn ý slide bảo vệ (15 phút, 14 slide)

| # | Tiêu đề | Ý chính (≤ 12 từ/ý) | Hình | Ghi chú trình bày |
|---|---|---|---|---|
| 1 | Hệ thống Quản lý Bán hàng & Kho tích hợp AI | Tên đề tài · Sinh viên · GVHD · Ngày | Logo | Chào hội đồng, giới thiệu bản thân và tên đề tài (20 giây). |
| 2 | Đặt vấn đề & mục tiêu | Tồn kho ghi tay dễ lệch · Tra cứu chính sách chậm · Mục tiêu: nhập–bán–tồn chính xác | Ảnh cửa hàng | Nêu nỗi đau thực tế, rồi 3 mục tiêu đo được. |
| 3 | Phạm vi & yêu cầu | 3 vai trò: Admin, Kho, Bán hàng · Ma trận quyền SRS 3.2 · Chưa làm: thuế, thanh toán | Bảng ma trận quyền | Nói rõ phạm vi để hội đồng không hỏi tính năng ngoài phạm vi. |
| 4 | Công nghệ | .NET 8 Web API · EF Core + SQL Server · Identity + JWT · Blazor Server · Claude API | Logo công nghệ | Mỗi công nghệ một câu "vì sao chọn". |
| 5 | Kiến trúc | 4 lớp: Domain ← Application ← Infrastructure, API · Blazor gọi API qua JWT | Sơ đồ kiến trúc (Chương 3) | Nhấn mạnh phụ thuộc hướng vào Domain, controller chỉ gọi service. |
| 6 | Thiết kế CSDL | 12 bảng nghiệp vụ + Identity · StockMovement là nguồn sự thật · Tồn kho chỉ là cache | ERD | Giải thích vì sao tách sổ kho và cache; nêu bất biến B1–B3. |
| 7 | Nghiệp vụ trọng tâm | Phiếu nhập chỉ cộng tồn khi duyệt · Bán: một transaction · Vượt tồn → 409 | Sequence "tạo đơn bán" | Đi qua sơ đồ tuần tự, nhấn rollback và concurrency token. |
| 8 | Trợ lý AI bán hàng | Tool use: tồn, giá, đơn · RAG: chính sách · Stream SSE | Sơ đồ AI + ảnh chat | Số liệu luôn lấy từ DB qua tool, không để AI bịa. |
| 9 | Bảo mật & kiểm thử | Policy theo role · Rate limit · Chống prompt injection · 114 test, phủ 95,7 % | Bảng `security-review` | Kể lỗ hổng S-01 tự phát hiện và đã vá. |
| 10 | Triển khai | Docker multi-stage · Compose 3 dịch vụ · Secret qua biến môi trường | Sơ đồ container | Nói thật: compose mới kiểm bằng publish, chưa deploy thật. |
| 11 | Kết quả đạt được | 52 endpoint · 17 màn hình · 14 migration · 114 test xanh | Ảnh màn hình POS, dashboard | Đọc số liệu, chỉ ảnh. |
| 12 | Hạn chế & hướng phát triển | Chưa thuế/thanh toán · Chưa refresh token, kiểm kê · Embeddings ngữ nghĩa | — | Chủ động nêu hạn chế trước khi bị hỏi. |
| 13 | Demo | Nhập hàng → bán → tồn giảm → báo cáo → hỏi AI | QR/URL | Chuyển sang demo theo `DEMO_SCRIPT.md` (5 phút). |
| 14 | Cảm ơn & Q&A | Cảm ơn hội đồng · Sẵn sàng trả lời câu hỏi | — | Mời câu hỏi; mở sẵn `QA_PHAN_BIEN.md` để tra nhanh. |
