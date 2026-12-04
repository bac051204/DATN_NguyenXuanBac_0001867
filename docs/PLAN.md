# Kế hoạch thực hiện
# Hệ thống Quản lý Bán hàng & Kho tích hợp AI

Tài liệu này chia [BACKLOG.md](BACKLOG.md) (77 mục, 206 story point) thành **8 tuần thực hiện** (Tuần 3 → Tuần 10 của khóa). Tuần 1–2 dành cho phân tích và tài liệu (SRS, UseCases, database-design, architecture, BACKLOG). Tuần cuối chỉ dùng để kiểm thử, triển khai và chuẩn bị bảo vệ, không nhận tính năng mới.

---

## 1. Nguyên tắc lập kế hoạch

| Nguyên tắc | Nội dung |
|---|---|
| Thứ tự ưu tiên | Làm hết **Must** của một module trước khi sang **Should**. **Could** chỉ làm khi tuần đó còn dư sức. |
| CRUD lõi trước, AI sau | Danh mục, sản phẩm, nhập, bán, tồn kho là Must. Trợ lý AI là Should/Could (BACKLOG mục 4), xếp ở Tuần 9. |
| Năng lực mỗi tuần | Khoảng 25–35 SP/tuần (một người, kèm học công nghệ mới). Tuần nào vượt thì đẩy mục Should/Could sang tuần sau. |
| Định nghĩa "xong" | `dotnet build` 0 lỗi, `dotnet test` xanh, gọi thử trong Swagger đúng mã 400/404/409 theo khế ước, có migration nếu đổi lược đồ. |
| Toàn vẹn tồn kho | Mọi biến động kho đi qua `IStockLedger` (ghi `StockMovement` và cập nhật `StockQuantity` trong cùng một transaction). |

---

## 2. Kế hoạch theo tuần

| Tuần | Chủ đề | Mục backlog chính | SP dự kiến | Sản phẩm bàn giao |
|---|---|---|---|---|
| 1–2 | Phân tích & thiết kế | (tài liệu) | 0 | `SRS.md`, `UseCases.md`, `database-design.md`, `architecture.md`, `BACKLOG.md`, `PLAN.md` |
| 3 | Nền tảng dữ liệu | PLT-13, CAT-01..04, PRD-01..06 | 7 + 17 + 3 = 27 | Solution 4 project, EF Core code-first, migration + seed, CRUD danh mục/sản phẩm, `GET /api/health` |
| 4 | Xác thực & phân quyền | PLT-01..12, PLT-14, PLT-16 | 33 | Identity + JWT, 3 role `Admin`/`WarehouseManager`/`SalesStaff`, policy theo ma trận SRS 3.2, `/api/admin/users`, ProblemDetails, Swagger có JWT |
| 5 | Nhập kho & nhà cung cấp | SUP-01..04, PUR-01..05 | 8 + 16 = 24 | Phiếu nhập Draft → Approved (chỉ cộng tồn khi duyệt), giá vốn bình quân, `StockMovement`, hủy phiếu = dòng `Adjustment` đảo chiều |
| 6 | Bán hàng & tồn kho | CUS-01..04, SAL-01..18, INV-01..05 | 9 + 53 + 14 = 76 | Đơn bán trừ tồn trong transaction, vượt tồn → 409, cảnh báo `ReorderLevel`, hủy đơn (`CancelSale`), lịch sử kho |
| 7 | Giao diện Blazor | (giao diện cho các mục Tuần 3–6), PLT-16 | — | `SalesInventory.Web`, named client `"ApiClient"` + `IApiClient`, màn hình bán hàng, đăng nhập |
| 8 | Nâng cao & báo cáo | RPT-01..06 | 17 | Ảnh sản phẩm, lọc/sắp xếp/phân trang, dashboard, báo cáo doanh thu + biểu đồ, xuất PDF/Excel, index hiệu năng |
| 9 | Trợ lý AI | AI-01..09 | 29 | Gọi Claude qua `HttpClient`, tool use tra cứu tồn/giá, RAG, SSE + lịch sử hội thoại, rate limit, chống prompt injection |
| 10 | Kiểm thử, triển khai, bảo vệ | (không nhận tính năng mới) | — | Bộ test tích hợp, `security-review.md`, `performance-review.md`, Docker, `deployment.md`, báo cáo, slide, kịch bản demo |

Tổng SP phân bổ: 27 + 33 + 24 + 76 + 17 + 29 = **206 SP** (khớp BACKLOG mục 3). Tuần 6 nặng nhất (76 SP), nên các mục Should/Could của đơn bán (SAL-03, SAL-04, SAL-17, SAL-18) và kiểm kê (INV-04, INV-05) là ứng viên đầu tiên bị dời khi thiếu thời gian. Tuần 7 bù lại vì chủ yếu làm giao diện cho các API đã có.

---

## 3. Mốc kiểm tra

| Mốc | Cuối tuần | Tiêu chí đạt |
|---|---|---|
| M1 – Dữ liệu chạy được | 3 | `dotnet ef database update` tạo được CSDL mới từ đầu; CRUD sản phẩm đúng 400/404/409 |
| M2 – Bảo mật | 4 | Mọi endpoint (trừ `/api/health`, `/api/auth/*`) yêu cầu đăng nhập và đúng role; test phân quyền xanh |
| M3 – Nghiệp vụ kho | 6 | Tổng `StockMovement.Quantity` của mỗi sản phẩm bằng `Products.StockQuantity`; bán vượt tồn trả 409 và tồn không đổi |
| M4 – Có giao diện | 7 | Thực hiện được luồng nhập → bán → xem tồn trên Blazor |
| M5 – Bản nộp | 10 | Build/test xanh, chạy được bằng Docker hoặc hướng dẫn triển khai, báo cáo và slide hoàn chỉnh |

---

## 4. Rủi ro và cách xử lý

| Rủi ro | Ảnh hưởng | Cách xử lý |
|---|---|---|
| Tuần 6 quá tải (76 SP) | Trễ giao diện Tuần 7 | Làm Must trước; dời SAL-03/04, INV-04/05 sang sau hoặc ghi vào hướng phát triển |
| Không có API key LLM | Không demo được trợ lý AI với Claude thật | Test dùng LLM giả (`ScriptedLlm`); demo cần đặt `Anthropic:ApiKey` qua user-secrets |
| Hai request tạo đơn cùng lúc | Trùng mã đơn hoặc sai tồn | `StockQuantity` là concurrency token → 409; trùng mã đơn (unique index) → 409 "vui lòng thử lại" |
| Máy chưa cài Docker / chưa có máy chủ | Không kiểm chứng được triển khai | `dotnet publish -c Release` + chạy thử môi trường Production bằng biến môi trường; hướng dẫn ở `deployment.md` |

---

## 5. Tiến độ thực tế (cập nhật 26/11/2026)

| Tuần | Trạng thái | Ghi chú |
|---|---|---|
| 1–2 | ✅ | Đủ 6 tài liệu thiết kế |
| 3 | ✅ | 4 project, migration + seed, health check |
| 4 | ✅ | Identity + JWT, 3 role, FallbackPolicy, khóa tài khoản sau 5 lần sai, rate limit đăng nhập |
| 5 | ✅ | Phiếu nhập, giá vốn bình quân, `StockMovement`, dòng tồn đầu kỳ |
| 6 | ✅ | Đơn bán, trừ tồn trong transaction, 409 khi vượt tồn, hủy đơn |
| 7 | ✅ | Blazor `SalesInventory.Web` |
| 8 | ✅ | Ảnh, lọc/sắp xếp, dashboard, báo cáo, PDF/Excel, index |
| 9 | ✅ | Trợ lý AI (tool use, RAG, SSE, lịch sử, rate limit); thử với Claude thật cần API key |
| 10 | 🔶 | 115 test xanh, security/performance review, Dockerfile + compose, báo cáo, slide. **Chưa chạy `docker compose` (máy chưa có Docker), chưa deploy thật** |

### 5.1. Mục backlog chưa làm (đưa vào "Hướng phát triển" của báo cáo)

| Mục | Nội dung | Lý do |
|---|---|---|
| PLT-06 | Tự đổi mật khẩu | Should; chưa có endpoint, Admin đặt lại mật khẩu thay |
| PLT-07 | Đăng xuất + thu hồi refresh token | Should; chưa có refresh token, JWT sống 60 phút (security-review S-08) |
| PLT-10 | Nhật ký kiểm toán | Should; hiện chỉ có log ứng dụng có cấu trúc (Serilog) và `StockMovement` |
| PLT-15 | Sao lưu CSDL tự động | Could; giao cho hạ tầng (SQL Agent / dịch vụ cloud) |
| SAL-03, SAL-04 | Nhiều đơn nháp song song, tự hủy đơn nháp quá 24 giờ | Could; đơn bán hiện tạo thẳng ở trạng thái Hoàn tất |
| INV-04, INV-05 | Phiếu kiểm kê có duyệt | Should; hiện điều chỉnh tồn trực tiếp từng sản phẩm, bắt buộc có lý do |
