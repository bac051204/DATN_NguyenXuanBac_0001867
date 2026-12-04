# Câu hỏi phản biện dự kiến (15 câu)

Mỗi câu kèm gợi ý trả lời ngắn và chỗ code để chỉ cho hội đồng. Chỉ nói những gì code đang có.

## A. Kiến trúc & thiết kế

**1. Vì sao chia 4 project? Controller có gọi DbContext không?**
Domain không phụ thuộc gì; Application chứa use case và interface; Infrastructure cài đặt EF Core, Identity; API chỉ là lớp HTTP. Controller chỉ gọi service, không chạm DbContext. Minh chứng: `src/SalesInventory.API/Controllers/ProductsController.cs`, `docs/solution-structure.md`.

**2. Vì sao vừa có `StockQuantity` vừa có bảng `StockMovements`?**
`StockMovements` là nguồn sự thật, chỉ thêm, đủ lịch sử; `StockQuantity` là cache để đọc nhanh. Cả hai chỉ đổi qua `IStockLedger` trong cùng một lần lưu, nên luôn khớp (bất biến B1–B3, có test). Minh chứng: `Application/Services/StockLedger.cs`, `docs/database-design.md` mục 4, `PurchaseFlowTests.AssertLedgerMatchesCache`.

**3. Hai nhân viên cùng bán món hàng cuối cùng thì sao?**
`StockQuantity` là concurrency token: lệnh UPDATE có điều kiện `WHERE StockQuantity = <giá trị đã đọc>`. Người lưu sau gặp `DbUpdateConcurrencyException`, transaction hoàn tác, API trả 409. CHECK `StockQuantity >= 0` là lớp bảo vệ cuối. Minh chứng: `Infrastructure/Persistence/AppDbContext.cs` (`IsConcurrencyToken`), `GlobalExceptionHandlingMiddleware.cs`.

**4. Vì sao hủy đơn không xóa dòng biến động cũ?**
Sổ kho chỉ thêm để kiểm toán được; hủy ghi một dòng `Adjustment` đảo chiều với lý do `CancelSale`/`CancelImport`. Minh chứng: `SalesOrderService.CancelAsync`, `Domain/Entities/StockMovement.cs` (`StockMovementReasons`).

## B. Cơ sở dữ liệu

**5. Tiền dùng kiểu gì, vì sao?**
`decimal` trong C#, `decimal(18,2)` trong SQL; `double`/`float` gây sai số nhị phân. Minh chứng: `AppDbContext.cs` (`HasPrecision(18, 2)`).

**6. Migration quản lý thế nào? Dữ liệu cũ khi đổi `Order` sang `SalesOrder`?**
14 migration EF Core; migration `AddSalesOrder` chép dữ liệu cũ sang bảng mới, giữ nguyên Id, rồi mới xóa bảng cũ; migration `AddStockMovement` sinh dòng tồn đầu kỳ. Minh chứng: `Infrastructure/Persistence/Migrations/*_AddSalesOrder.cs`, `*_AddStockMovement.cs`.

**7. Truy vấn có bị N+1 không?**
Đã rà soát và sửa: nạp sản phẩm của đơn bằng một câu `IN (...)`, role của user bằng một câu join; danh sách dùng `AsNoTracking` + projection; thêm index. Minh chứng: `docs/performance-review.md`.

## C. Bảo mật

**8. Mật khẩu, chuỗi kết nối, API key để ở đâu?**
Mật khẩu do Identity băm; secret ở user-secrets khi dev, biến môi trường khi deploy; `appsettings.json` không có secret; API key AI chỉ nằm trong header gửi đi từ server. Minh chứng: `Infrastructure/DependencyInjection.cs`, `docs/deployment.md`.

**9. Làm sao biết người dùng không gọi được API ngoài quyền?**
Policy mặc định: phải đăng nhập và có một trong 3 vai trò; từng endpoint gắn role/policy theo SRS 3.2; có test cho 401/403. Chính em phát hiện lỗ hổng tài khoản tự đăng ký không có vai trò vẫn đọc được dữ liệu, và đã vá (S-01). Minh chứng: `API/Auth/AuthPolicies.cs`, `AuthTests.cs`, `docs/security-review.md`.

**10. SQL Injection?**
Không có SQL thô ngoài migration; LINQ được EF tham số hóa; cột sắp xếp lấy theo danh sách trắng. Minh chứng: `ProductRepository.SearchAsync`.

**11. Người dùng có thể "dụ" trợ lý AI tiết lộ giá vốn hay API key không?**
Trợ lý không có các dữ liệu đó để lộ: tool không trả giá vốn hay thông tin khách, quyền kiểm ở server; luật nằm trong tham số `system`, câu hỏi được bọc như dữ liệu không đáng tin; có rate limit và giới hạn độ dài. Minh chứng: `Application/Assistant/AssistantTools.cs`, `SalesAssistantService.SystemPrompt`, `AssistantTests`.

## D. Kiểm thử & triển khai

**12. Kiểm thử những gì, độ phủ bao nhiêu?**
114 test xUnit: unit (SQLite in-memory, transaction thật) và integration qua HTTP (`WebApplicationFactory`); độ phủ dòng Application 95,7 %. Minh chứng: `tests/SalesInventory.Api.Tests`, `tests/coverage.runsettings`.

**13. Làm sao chứng minh rollback đúng khi lỗi giữa chừng?**
Test thay `IStockLedger` bằng bản cố ý ném lỗi ở dòng thứ 2: sau đó không có đơn, không có biến động, tồn không đổi. Minh chứng: `SalesOrderServiceTests.Create_FailureWhileWritingMovements_RollsBackOrderAndStock`.

**14. Đã chạy trên Docker hay server thật chưa?**
Trả lời trung thực: đã viết Dockerfile multi-stage và compose, kiểm bằng `dotnet publish` và chạy Production bằng biến môi trường; chưa chạy `docker build` vì máy chưa cài Docker, chưa deploy thật. Minh chứng: `docker-compose.yml`, `docs/deployment.md`.

## E. Vai trò của AI trong quá trình làm

**15. Em dùng Claude Code thế nào, phần nào là của em?**
Em đặt khế ước dự án (`CLAUDE.md`), viết prompt theo bài, đọc diff, chạy build/test và kiểm bằng SQL/Swagger/trình duyệt trước khi chấp nhận. Những chỗ prompt mâu thuẫn với SRS/khế ước, em quyết định và ghi lại (`HUONG_DAN_CLAUDE_CODE.md` mục 5, 10). Em giải thích được từng quyết định ở các câu trên.
