# Dàn ý báo cáo đồ án tốt nghiệp
# Hệ thống Quản lý Bán hàng & Kho tích hợp trợ lý AI

Dàn ý dựa trên mã nguồn thực tế (23/11/2026): 4 project `src/` + `SalesInventory.Web` (Blazor), 12 entity, 52 endpoint, 14 migration, 17 trang Blazor, 114 kiểm thử tự động. Mỗi chương ghi rõ nội dung và hình vẽ cần có.

## Chương 1. Đặt vấn đề và mục tiêu
- Bối cảnh cửa hàng bán lẻ vừa và nhỏ: quản lý tồn kho thủ công, sai lệch giữa sổ sách và kho, khó tra cứu chính sách.
- Mục tiêu: quản lý danh mục, sản phẩm, nhà cung cấp, khách hàng; nhập kho có duyệt; bán hàng trừ tồn an toàn; báo cáo; trợ lý AI tra cứu.
- Phạm vi: một cửa hàng, ba vai trò `Admin`, `WarehouseManager`, `SalesStaff`; chưa có thuế GTGT, thanh toán, đa chi nhánh.
- Hình: sơ đồ bối cảnh (người dùng ↔ hệ thống ↔ dịch vụ AI).

## Chương 2. Khảo sát và phân tích yêu cầu
- Tác nhân và ma trận quyền (từ `docs/SRS.md` mục 3.2).
- Yêu cầu chức năng chính: FR-01…FR-05 (xác thực), FR-13…FR-28 (danh mục, NCC, khách, đơn nhập), FR-BAN-01…22 (bán hàng), FR-37…FR-42 (tồn kho, báo cáo), FR-50 (AI).
- Yêu cầu phi chức năng: bảo mật, hiệu năng, NFR-15 ProblemDetails, NFR-22 độ phủ kiểm thử ≥ 70 %.
- Hình: sơ đồ use case tổng quát (Mermaid trong `Chuong3_ThietKe.md` mục 5); bảng use case từ `docs/UseCases.md`.

## Chương 3. Thiết kế hệ thống
- Kiến trúc phân lớp 4 project + Blazor; quy tắc phụ thuộc; composition root.
- Thiết kế CSDL: 12 bảng nghiệp vụ + 7 bảng Identity; `StockMovements` là nguồn sự thật, `Products.StockQuantity` là cache; bất biến B1–B3.
- Thiết kế chức năng theo module với endpoint thật.
- Hình: sơ đồ kiến trúc, ERD, sơ đồ tuần tự "Tạo đơn bán và trừ tồn kho". Chi tiết: `docs/BaoCao/Chuong3_ThietKe.md`.

## Chương 4. Cài đặt và công nghệ
- .NET 8, ASP.NET Core Web API, EF Core 8 code-first + SQL Server, ASP.NET Core Identity + JWT, AutoMapper 15, FluentValidation 11, Serilog, QuestPDF, ClosedXML, Blazor Server + Blazor-ApexCharts.
- Điểm kỹ thuật đáng trình bày:
  - `IStockLedger` (`Application/Services/StockLedger.cs`): mọi biến động kho ghi `StockMovement` + `QuantityAfter`, giá vốn bình quân gia quyền.
  - Transaction tạo đơn bán (`SalesOrderService.CreateAsync`), concurrency token `StockQuantity`.
  - Xử lý lỗi tập trung (`GlobalExceptionHandlingMiddleware`) → ProblemDetails 400/401/403/404/409/503.
  - Trợ lý AI: tool use + RAG + SSE (`Application/Assistant/SalesAssistantService.cs`, `Infrastructure/Assistant/AnthropicChatService.cs`).
  - Blazor: `IApiClient`, `AuthMessageHandler`, `CircuitServicesAccessor`.
- Hình: ảnh chụp màn hình đăng nhập, danh sách sản phẩm, POS, phiếu nhập, dashboard, biểu đồ doanh thu, chat AI.

## Chương 5. Kiểm thử
- 114 test xUnit: unit (service + SQLite in-memory) và integration (`WebApplicationFactory`, gọi HTTP thật).
- Nhóm kịch bản: CRUD, phân quyền 401/403, nhập → duyệt → tồn tăng, bán → tồn giảm, bán vượt tồn → 409 không ghi gì, rollback giữa chừng, đối soát B1/B2, báo cáo, upload, AI với LLM giả, rate limit.
- Độ phủ dòng: Application 95,7 %, API 93,0 %, Domain 93,1 %, Infrastructure 86,1 % (`tests/coverage.runsettings`).
- Bảng: danh sách test tiêu biểu và kết quả. Hình: ảnh `dotnet test` xanh.

## Chương 6. Triển khai
- Docker multi-stage, `docker-compose.yml` (SQL Server, API, Blazor), biến môi trường, user-secrets khi dev.
- Phương án VPS và Azure App Service + Azure SQL (`docs/deployment.md`).
- Bảo mật: `docs/security-review.md` (8 phát hiện, các mục High/Medium đã sửa).
- Hình: sơ đồ triển khai container.

## Chương 7. Kết quả đạt được
- Bảng chức năng đã hoàn thành ↔ yêu cầu SRS; số liệu: 52 endpoint, 17 màn hình, 114 test, 14 migration.
- Ảnh chụp màn hình các luồng chính.

## Chương 8. Hạn chế và hướng phát triển
- Chưa có: thuế GTGT và thanh toán (FR-BAN-16…21), đơn nháp, refresh token, kiểm kê (FR-40/41), lịch sử giá, audit log, đa chi nhánh.
- Docker mới kiểm bằng `dotnet publish`; chưa triển khai thật.
- Trợ lý AI: embeddings mặc định là băm từ khóa (offline); hướng phát triển dùng embeddings ngữ nghĩa và đánh giá chất lượng câu trả lời bằng bộ eval.

## Chương 9. Kết luận

## Chương 10. Tài liệu tham khảo
- Tài liệu Microsoft về ASP.NET Core, EF Core, Identity, Blazor; tài liệu Anthropic Messages API; tài liệu QuestPDF, ClosedXML, Serilog; RFC 9457 (Problem Details).
