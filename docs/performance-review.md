# Rà soát hiệu năng truy vấn (Bài 48)

Phạm vi: tầng repository/service trong `SalesInventory.Application` và `SalesInventory.Infrastructure` (EF Core + SQL Server). Ngày rà soát: 22/11/2026.

## 1. Danh sách vấn đề và cách xử lý

| # | Loại | Vị trí | Mô tả | Ưu tiên | Trạng thái |
|---|---|---|---|---|---|
| P-01 | N+1 | `Application/Services/SalesOrderService.cs` (`CreateAsync`, `CancelAsync`) | Nạp từng sản phẩm bằng `GetByIdAsync` trong vòng lặp: đơn 50 dòng gửi 50 câu SQL. | Cao | Đã sửa: một câu `WHERE Id IN (...)` qua `IRepository.ListAsync`. |
| P-02 | N+1 | `Application/Services/PurchaseOrderService.cs` (`FillAsync`) | Tương tự P-01 khi lập/sửa phiếu nhập. | Cao | Đã sửa như P-01. |
| P-03 | N+1 | `Infrastructure/Identity/UserAdminService.cs` (`GetUsersAsync`) | `GetRolesAsync` gọi riêng cho từng user. | Trung | Đã sửa: một câu join `AspNetUserRoles` + `AspNetRoles`. |
| P-04 | Thiếu index | `Products.Name` | Danh sách sản phẩm sắp theo tên (mặc định). | Trung | Đã thêm `IX_Products_Name`. |
| P-05 | Thiếu index | `Products (CategoryId, IsActive)` | Lọc theo danh mục + đang bán (POS, phiếu nhập). | Trung | Đã thêm, thay index đơn `IX_Products_CategoryId`. |
| P-06 | Thiếu index | `Customers.FullName` | Danh sách khách hàng sắp theo tên. | Thấp | Đã thêm `IX_Customers_FullName`. |
| P-07 | Projection | `Infrastructure/Repositories/ProductRepository.cs` (`SearchAsync`, `GetLowStockAsync`) | Đã dùng `Select` sang DTO, chỉ lấy cột cần hiển thị, tên danh mục qua JOIN. | — | Đạt sẵn. |
| P-08 | AsNoTracking | Mọi truy vấn chỉ đọc (`GetAllAsync`, `SearchAsync`, `GetPageAsync`, báo cáo) | Đã dùng `AsNoTracking()`. `GetByIdAsync` cố ý để tracking vì dùng cho cập nhật. | — | Đạt sẵn. |
| P-09 | Tổng hợp ở DB | `Infrastructure/Repositories/ReportRepository.cs` | `SUM/COUNT/GROUP BY` chạy trong SQL Server, không tải đơn hàng về bộ nhớ. | — | Đạt sẵn. |
| P-10 | Lọc chuỗi | `SearchAsync` (`Contains`) | `LIKE '%từ khóa%'` không dùng được index. Chấp nhận với quy mô đồ án; nếu dữ liệu lớn có thể dùng Full-Text Search. | Thấp | Ghi nhận, chưa đổi. |

Index đã có từ trước: `Products.Sku` (unique), `Customers.Phone` (unique), `SalesOrders (CreatedByUserId, OrderDate)`, `SalesOrders (Status, CompletedAt)` cho báo cáo, `StockMovements (ProductId, Id)`, `(ReferenceType, ReferenceId)`, `(CreatedAtUtc)`, `PurchaseOrders (Status, OrderDate)`.

Migration: `AddPerformanceIndexes`.

## 2. Cách kiểm chứng số câu SQL

1. Bật log câu lệnh EF trong `appsettings.Development.json` (chỉ khi cần đo, vì log rất nhiều):
   ```json
   { "Logging": { "LogLevel": { "Microsoft.EntityFrameworkCore.Database.Command": "Information" } } }
   ```
2. Gọi `POST /api/sales-orders` với 3 dòng hàng, đếm các dòng `Executed DbCommand` có `FROM [Products]` trong console. Trước khi sửa: 3 câu; sau khi sửa: 1 câu.
3. Xem index trong SQL Server:
   ```sql
   SELECT t.name AS TableName, i.name AS IndexName, i.type_desc
   FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id
   WHERE t.name IN ('Products', 'Customers', 'SalesOrders') AND i.name IS NOT NULL
   ORDER BY t.name, i.name;
   ```
