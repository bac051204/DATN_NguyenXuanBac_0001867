# Kiến trúc phần mềm
# Hệ thống Quản lý Bán hàng & Kho

| Thông tin | Giá trị |
|---|---|
| Phiên bản | 1.1 (cập nhật theo mã nguồn 04/12/2026) |
| Ngày lập | 28/10/2026 |
| Tài liệu gốc | [SRS.md](SRS.md) v1.1, [UseCases.md](UseCases.md) v1.0, [database-design.md](database-design.md) v1.0 |
| Nền tảng | .NET 8, ASP.NET Core Web API, Blazor, EF Core, SQL Server |
| Kiểu kiến trúc | Phân lớp theo hướng Clean Architecture, giản lược cho quy mô đồ án |

Tài liệu mô tả cấu trúc solution, trách nhiệm từng project và quy tắc phụ thuộc giữa chúng. Tên project/lớp dùng tiếng Anh theo quy ước .NET; mô tả bằng tiếng Việt.

---

## 1. Nguyên tắc chọn kiến trúc

- **Domain ở trung tâm, không phụ thuộc gì.** Thực thể, enum và hằng số nghiệp vụ không biết đến CSDL, HTTP hay LLM; Domain không tham chiếu project hay gói NuGet nào.
- **Application khai báo giao diện, Infrastructure cài đặt.** Application làm việc với CSDL qua `IRepository<T>` + `IUnitOfWork`, với LLM qua `ILlmClient`/`IEmbeddingService`; Application **không** tham chiếu EF Core.
- **Một cửa duy nhất cho tồn kho.** Mọi thay đổi `Products.StockQuantity` đi qua `IStockLedger`, luôn kèm một dòng `StockMovement` trong cùng transaction.
- **Trình biên dịch ép quy tắc phụ thuộc.** Mỗi lớp là một project riêng, chỉ khai báo `<ProjectReference>` theo đúng chiều ở mục 3; viết sai chiều sẽ không build được.

---

## 2. Cấu trúc solution

```text
SalesInventory.sln
├── src/
│   ├── SalesInventory.Domain/          Thực thể, enum, hằng số nghiệp vụ; không tham chiếu gì
│   ├── SalesInventory.Application/     Service (use case), DTO, validator, giao diện repository/LLM
│   ├── SalesInventory.Infrastructure/  EF Core + SQL Server, repository, Identity, PDF/Excel, client LLM
│   ├── SalesInventory.API/             Controller, middleware, phân quyền, Swagger (composition root)
│   └── SalesInventory.Web/             Giao diện Blazor Server, gọi API qua HTTP
└── tests/
    └── SalesInventory.Api.Tests/       Unit test service + integration test HTTP (SQLite in-memory, LLM giả)
```

Kiến trúc lõi có đúng **4 project**: Domain, Application, Infrastructure, API. `Web` không phải là "lớp" trong kiến trúc lõi: đó là ứng dụng khách đứng ngoài, chỉ giao tiếp với API qua HTTP (named `HttpClient` `"ApiClient"` + typed client `IApiClient`). DTO request/response nằm ở **Application**; Web tự khai báo model của mình (`Web/Models`). Không có project `Contracts`.

### 2.1. Trách nhiệm từng lớp

| Lớp | Trách nhiệm | Thành phần chính trong mã nguồn |
|---|---|---|
| **Domain** (Miền nghiệp vụ) | Thực thể, enum, hằng số nghiệp vụ. Không tham chiếu project nào, không dùng gói NuGet nào (kể cả EF Core), không có thuộc tính hạ tầng (`[JsonIgnore]`, `[ConcurrencyCheck]`…). | `Product`, `Category`, `Supplier`, `Customer`, `PurchaseOrder`/`PurchaseOrderItem`, `SalesOrder`/`SalesOrderItem`, `StockMovement`, `KnowledgeChunk`, `ChatConversation`/`ChatMessage`; enum `StockMovementType`, `PurchaseOrderStatus`, `SalesOrderStatus`; hằng số `AppRoles`, `StockReferenceTypes`, `StockMovementReasons` |
| **Application** (Ứng dụng / ca sử dụng) | Điều phối từng ca sử dụng: nạp dữ liệu, kiểm tra quy tắc nghiệp vụ, lưu thay đổi trong một transaction; kiểm tra dữ liệu vào; khai báo giao diện cho mọi thứ bên ngoài mà nó cần. | `SalesOrderService`, `PurchaseOrderService`, `ProductService`, `ReportService`…; `StockLedger : IStockLedger`; `SalesAssistantService` (tool use + RAG); giao diện `IRepository<T>`, `IProductRepository`, `ISalesOrderRepository`, `IReportRepository`, `IUnitOfWork`, `ICurrentUser`, `ILlmClient`, `IEmbeddingService`; ngoại lệ `NotFoundException`, `BusinessRuleException`, `InsufficientStockException`…; DTO (`Dtos/`), validator FluentValidation (`Validators/`), AutoMapper profile |
| **Infrastructure** (Hạ tầng) | Cài đặt các giao diện do Application khai báo bằng công nghệ cụ thể. | `Persistence/AppDbContext` (Fluent API, `StockQuantity` là concurrency token), `Persistence/Migrations`, `UnitOfWork`; `Repositories/*`; Identity (`ApplicationUser`, `AuthService`, `UserAdminService`, `IdentitySeeder`); `AnthropicChatService : ILlmClient`, `VoyageEmbeddingService`; `InvoicePdfGenerator`, `RevenueExcelExporter`; `DependencyInjection.AddInfrastructure()` |
| **API** (Trình bày) | Nhận HTTP, gọi service Application, trả DTO; xác thực JWT và phân quyền; chuyển ngoại lệ thành `ProblemDetails`; là nơi duy nhất ghép các lớp lại (composition root). | 11 controller (`ProductsController`, `PurchaseOrdersController`, `SalesOrdersController`, `ReportsController`, `AssistantController`, `HealthController`…); `GlobalExceptionHandlingMiddleware` (400/401/403/404/409/500); `AuthPolicies`, `JwtTokenService`, `HttpCurrentUser : ICurrentUser`, `RateLimitPolicies`; `Program.cs` |
| *Web* (Giao diện Blazor) | Màn hình người dùng; gọi API qua `IApiClient`; không biết đến Domain hay CSDL. | Trang Sản phẩm, Phiếu nhập, Bán hàng (POS), Khách hàng, Nhà cung cấp, Báo cáo, Trợ lý AI; `AuthMessageHandler` gắn token Bearer |

---

## 3. Chiều phụ thuộc

### 3.1. Sơ đồ

Mũi tên `A --> B` nghĩa là **A tham chiếu (phụ thuộc vào) B**. Domain không có mũi tên nào đi ra.

```mermaid
graph TD
    Web["SalesInventory.Web (Giao diện Blazor)"]
    Api["SalesInventory.API (Tầng trình bày)"]
    Infra["SalesInventory.Infrastructure (Tầng hạ tầng)"]
    App["SalesInventory.Application (Tầng ứng dụng, chứa DTO)"]
    Domain["SalesInventory.Domain (Tầng miền nghiệp vụ)"]

    Web -.->|"HTTP (gọi API, không tham chiếu project)"| Api
    Api -->|"tham chiếu (gọi service, dùng DTO)"| App
    Api -->|"tham chiếu (chỉ để đăng ký DI)"| Infra
    Infra -->|"tham chiếu (cài đặt IRepository, IUnitOfWork, ILlmClient)"| App
    Infra -->|"tham chiếu (ánh xạ thực thể)"| Domain
    App -->|"tham chiếu (dùng thực thể)"| Domain

    style Domain fill:#d4edda,stroke:#28a745,stroke-width:3px
```

### 3.2. Bảng tham chiếu project

| Project | Được phép tham chiếu | Không được tham chiếu |
|---|---|---|
| Domain | *(không có)* | Mọi project khác; mọi gói NuGet |
| Application | Domain | Infrastructure, API, Web; gói EF Core |
| Infrastructure | Application (kéo theo Domain), Domain | API, Web |
| API | Application, Infrastructure | Web |
| Web | *(không có; gọi API qua HTTP)* | Domain, Application, Infrastructure, API |

### 3.3. Quy tắc phụ thuộc

1. **Phụ thuộc chỉ hướng vào trong**: API/Infrastructure → Application → Domain. Lớp trong không biết lớp ngoài tồn tại.
2. **Đảo phụ thuộc ở ranh giới hạ tầng**: Application *khai báo* giao diện (`IRepository<T>`, `IUnitOfWork`, `ILlmClient`, `ICurrentUser`), Infrastructure/API *cài đặt*. Nhờ vậy mũi tên phụ thuộc trỏ từ Infrastructure vào Application, không phải ngược lại.
3. **API chỉ chạm Infrastructure ở `Program.cs`** để đăng ký DI. Controller chỉ inject service của Application, không inject `AppDbContext`.
4. **Thực thể không đi ra khỏi server**: controller luôn trả DTO (khai báo ở Application); Web không bao giờ thấy thực thể Domain.
5. **Domain sạch thuộc tính hạ tầng**: không dùng `[JsonIgnore]`, `[Table]`, `[Column]`… trên thực thể; ràng buộc CSDL cấu hình bằng Fluent API trong Infrastructure, định dạng JSON do DTO quyết định.

---

## 4. EF Core DbContext và Repository nằm ở đâu, vì sao

### 4.1. `AppDbContext` nằm ở Infrastructure

`AppDbContext` gắn chặt với công nghệ: kế thừa `IdentityDbContext`, dùng nhà cung cấp SQL Server, chứa cấu hình Fluent API và Migrations. Đó là "chi tiết hạ tầng", nên thuộc lớp ngoài cùng. Application không tham chiếu Infrastructure lẫn gói EF Core.

### 4.2. Repository + Unit of Work

Application truy cập dữ liệu qua các giao diện trong `Application/Repositories` và `Application/Common`:

| Giao diện | Cài đặt (Infrastructure) | Vai trò |
|---|---|---|
| `IRepository<T>` | `Repository<T>` | CRUD chung: `GetByIdAsync`, `ListAsync(predicate)` (một truy vấn, tránh N+1), `AnyAsync`, `CountAsync`, `AddAsync`, `Delete` |
| `IProductRepository`, `ICustomerRepository`, `IPurchaseOrderRepository`, `ISalesOrderRepository` | lớp cùng tên | Truy vấn chuyên biệt: tìm kiếm/lọc/phân trang, nạp kèm dòng chi tiết (`Include`), chiếu sang DTO với `AsNoTracking` |
| `IReportRepository` | `ReportRepository` | Báo cáo tổng hợp: `SUM`/`GROUP BY` chạy trong SQL Server, theo ngày giờ Việt Nam (UTC+7) |
| `IUnitOfWork` | `UnitOfWork` | `SaveChangesAsync` và `BeginTransactionAsync` (bao giao dịch nhiều bước như tạo đơn bán: lưu đơn → trừ tồn → ghi `StockMovement`) |

Lý do chọn Repository thay vì để Application dùng thẳng `DbContext` (điều chỉnh so với ADR 0001 ban đầu):
- Application không cần tham chiếu EF Core, nên ranh giới lớp được trình biên dịch kiểm tra.
- Truy vấn phức tạp (phân trang, `Include`, báo cáo) nằm gọn trong repository chuyên biệt, service chỉ còn nghiệp vụ.
- Kiểm thử vẫn chạy trên `AppDbContext` thật với SQLite in-memory (`TestDb`, `TestApi`), không mock repository.

### 4.3. Tồn kho qua `IStockLedger`

`StockLedger` là nơi duy nhất được đổi `Products.StockQuantity`. Mỗi lần gọi `RecordAsync` sẽ: kiểm tra dấu số lượng theo loại biến động, chặn tồn âm (409), tính lại giá vốn bình quân khi nhập (và tính ngược khi hủy phiếu nhập), cập nhật `StockQuantity` và thêm một dòng `StockMovement` có `QuantityAfter`. Service gọi `SaveChangesAsync` một lần cho cả hai thay đổi, nên chúng luôn cùng một transaction. `StockQuantity` là concurrency token: hai yêu cầu đồng thời trừ cùng một sản phẩm thì yêu cầu sau nhận 409.

---

## 5. Lịch sử tách project

Mã ban đầu nằm hết trong project API, đã được tách xong theo kiến trúc trên:

| Vị trí ban đầu (trong API) | Hiện ở | Ghi chú |
|---|---|---|
| `Models/*.cs` | Domain/Entities | Bỏ `[JsonIgnore]`, `[ConcurrencyCheck]`; ràng buộc cấu hình bằng Fluent API |
| `Data/AppDbContext.cs`, `Data/Migrations/` | Infrastructure/Persistence | Migration tạo lại từ `InitialCreate`; đăng ký qua `AddInfrastructure()` |
| `Services/OrderService.cs`, `ProductService.cs` | Application/Services | `Order`/`OrderItem` được thay bằng `SalesOrder`/`SalesOrderItem` (Bài 32); kiểm tra tồn kho nằm trong `StockLedger` |
| `Services/Exceptions.cs` | Application/Common/Exceptions.cs | Middleware `GlobalExceptionHandlingMiddleware` ở API ánh xạ ngoại lệ sang mã HTTP |
| `Dtos/*.cs` | Application/Dtos | Controller chỉ trả DTO |
| `Controllers/*.cs`, `Program.cs` | API | `Program.cs` gọi `AddInfrastructure()` và đăng ký service Application |
