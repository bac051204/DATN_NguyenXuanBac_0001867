# Kịch bản demo (5 phút)

Chuẩn bị trước: chạy API (`dotnet run --project src\SalesInventory.API --launch-profile https`) và Web (`dotnet run --project src\SalesInventory.Web --launch-profile https`); dữ liệu mẫu đã seed (5 sản phẩm `DEMO-001` … `DEMO-005`, NCC `NCC001`, khách "Nguyễn Văn An"). Mở sẵn 2 tab: tài khoản Admin và tài khoản SalesStaff. Đặt `ReorderLevel` của `DEMO-003` (Chảo chống dính) = 30 để thấy cảnh báo (tồn hiện 19 → nhập 10 = 29 → bán 3 = 26 ≤ 30).

| Thời gian | Màn hình / URL | Thao tác | Lời nói |
|---|---|---|---|
| 0:00–0:30 | `/login` | Đăng nhập Admin; chỉ menu đầy đủ | "Menu hiện theo vai trò; quyền thật sự được API kiểm, không chỉ ẩn nút." |
| 0:30–1:30 | `/purchases/create` → `/purchases` | Lập phiếu nhập NCC001: `DEMO-003` × 10, giá 150.000 → Lưu (Nháp) → mở `/products` thấy tồn chưa đổi → quay lại bấm **Duyệt** | "Phiếu nháp không cộng tồn. Duyệt mới cộng tồn và ghi sổ kho trong một transaction." |
| 1:30–2:00 | `/products` | Lọc danh mục "Đồ gia dụng", thấy tồn `DEMO-003` tăng 10 | "Tồn là cache, nguồn sự thật là bảng StockMovements." |
| 2:00–3:00 | Tab SalesStaff → `/pos` | Thêm `DEMO-003` × 3 và `DEMO-001` × 2, chọn khách "Nguyễn Văn An" → **Chốt đơn** → xác nhận → toast "Đã tạo đơn #HD-…" và cảnh báo "Sắp hết" | "Server tính lại giá, kiểm tồn mọi dòng, trừ tồn trong một transaction; tồn thấp chỉ cảnh báo, không chặn." |
| 3:00–3:20 | `/pos` | Tăng số lượng vượt tồn → dòng đỏ, nút Chốt đơn bị khóa | "Bán vượt tồn bị chặn cả ở giao diện lẫn API (409)." |
| 3:20–4:10 | Tab Admin → `/dashboard`, `/reports/revenue` | Xem 4 thẻ KPI, biểu đồ doanh thu, bấm **Xuất Excel** | "Số liệu tổng hợp bằng GROUP BY trong SQL, chỉ tính đơn Hoàn tất." |
| 4:10–5:00 | `/assistant` | Hỏi "Còn bao nhiêu DEMO-003?" rồi "Chảo chống dính bảo hành bao lâu?" | "Câu 1 AI gọi tool đọc DB; câu 2 trả lời từ tài liệu chính sách, có ghi nguồn." |

## Phương án dự phòng

| Sự cố | Cách xử lý |
|---|---|
| Trợ lý AI lỗi / mất mạng / hết hạn mức | Giao diện hiện thông báo thân thiện (503). Chiếu ảnh chụp sẵn câu trả lời và chạy `dotnet test --filter AssistantTests` (14 test với LLM giả). |
| Blazor không kết nối được API | Demo bằng Swagger (`https://localhost:7030/swagger`): login → Authorize → `POST /api/sales-orders`. |
| SQL Server LocalDB chưa chạy | `sqllocaldb start MSSQLLocalDB`, rồi chạy lại API. |
| Thiếu thời gian | Bỏ bước 3:00–3:20 và phần Excel. |
| Trình chiếu hỏng | Video quay sẵn toàn bộ luồng (quay trước buổi bảo vệ). |
