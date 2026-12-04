# Chương 3. Thiết kế hệ thống

## 3.1. Kiến trúc tổng thể

Hệ thống gồm hai ứng dụng: **Blazor Server** (`SalesInventory.Web`) cho người dùng và **ASP.NET Core Web API** cho nghiệp vụ. Web API theo kiến trúc phân lớp 4 project; mọi phụ thuộc hướng vào Domain.

| Project | Vai trò | Thành phần tiêu biểu |
|---|---|---|
| `SalesInventory.Domain` | Thực thể, enum, hằng số nghiệp vụ; không phụ thuộc thư viện nào | `Entities/Product.cs`, `Entities/StockMovement.cs`, `AppRoles.cs` |
| `SalesInventory.Application` | Use case, DTO, validator, interface repository | `Services/SalesOrderService.cs`, `Services/StockLedger.cs`, `Assistant/SalesAssistantService.cs` |
| `SalesInventory.Infrastructure` | EF Core, migration, repository, Identity, PDF/Excel, gọi Claude API | `Persistence/AppDbContext.cs`, `Repositories/*`, `Assistant/AnthropicChatService.cs` |
| `SalesInventory.API` | Controller, middleware, xác thực, cấu hình DI | `Controllers/*`, `Middleware/GlobalExceptionHandlingMiddleware.cs`, `Auth/AuthPolicies.cs` |
| `SalesInventory.Web` | Giao diện Blazor Server; gọi API qua `IApiClient` (named HttpClient `"ApiClient"`) | `Components/Pages/*`, `Services/ApiClient.cs` |

```mermaid
flowchart LR
    User["Người dùng<br/>(trình duyệt)"] -->|SignalR| Web["SalesInventory.Web<br/>Blazor Server"]
    Web -->|"HTTPS + JWT<br/>IApiClient"| API["SalesInventory.API<br/>Controllers + Middleware"]
    API --> App["SalesInventory.Application<br/>Services, DTO, Validators"]
    App --> Domain["SalesInventory.Domain<br/>Entities"]
    API --> Infra["SalesInventory.Infrastructure<br/>EF Core, Identity, PDF/Excel"]
    Infra --> App
    Infra --> Domain
    Infra -->|EF Core| DB[("SQL Server")]
    Infra -->|"HTTPS (server-side)"| Claude["Anthropic Messages API"]
```

Quyết định quan trọng:
- **Tồn kho**: `StockMovements` là nguồn sự thật (chỉ thêm, không sửa/xóa); `Products.StockQuantity` là cache, chỉ thay đổi qua `IStockLedger` trong cùng lần lưu với dòng `StockMovement`.
- **Xử lý lỗi tập trung**: exception nghiệp vụ → ProblemDetails (400 input sai, 401, 403, 404, 409 vi phạm nghiệp vụ/vượt tồn, 503 dịch vụ AI).
- **Phân quyền**: mọi endpoint mặc định yêu cầu đăng nhập và có một trong 3 vai trò; quyền chi tiết theo ma trận SRS 3.2 (`API/Auth/AuthPolicies.cs`).

## 3.2. Thiết kế cơ sở dữ liệu

14 migration trong `Infrastructure/Persistence/Migrations` (từ `InitialCreate` đến `AddChatHistory`). Bảng nghiệp vụ (cùng 7 bảng ASP.NET Identity `AspNet*`):

| Bảng | Khóa chính / khóa ngoại | Ghi chú |
|---|---|---|
| `Categories` | PK `Id` | Tên ≤ 100 ký tự |
| `Products` | PK `Id`; FK `CategoryId` → Categories | `Sku` duy nhất; `PurchasePrice`, `SalePrice`, `AverageCost` decimal(18,2); `StockQuantity` (cache, concurrency token); `ReorderLevel`; `IsActive`; `ImageUrl` |
| `Suppliers` | PK `Id` | `Code` duy nhất, `IsActive` |
| `Customers` | PK `Id` | `Phone` duy nhất |
| `PurchaseOrders` | PK `Id`; FK `SupplierId`; FK `CreatedByUserId`/`ApprovedByUserId`/`CancelledByUserId` → AspNetUsers | `Code` `PN-yyyyMMdd-xxxx`; `Status` Draft/Approved/Cancelled |
| `PurchaseOrderItems` | PK `Id`; FK `PurchaseOrderId` (cascade), `ProductId` | Duy nhất (PurchaseOrderId, ProductId); `Quantity` > 0; `UnitCost` |
| `SalesOrders` | PK `Id`; FK `CustomerId` (NULL = khách lẻ); FK người lập/hủy → AspNetUsers | `Code` `HD-yyyyMMdd-xxxx`; `Subtotal`, `DiscountAmount`, `TotalAmount`; `Status` |
| `SalesOrderItems` | PK `Id`; FK `SalesOrderId` (cascade), `ProductId` | `Quantity` 1–9999; `UnitPrice`, `UnitCost` (giá vốn lúc bán) |
| `StockMovements` | PK `Id`; FK `ProductId`; FK `CreatedByUserId` | `MovementType` Import/Sale/Adjustment; `Quantity` (+/−); `QuantityAfter` ≥ 0; `ReferenceType` + `ReferenceId` (không FK, tham chiếu đa hình); `Reason` |
| `KnowledgeChunks` | PK `Id` | Đoạn tài liệu + vector embedding cho RAG |
| `AiConversations` | PK `Id`; FK `UserId` → AspNetUsers | Hội thoại với trợ lý |
| `AiMessages` | PK `Id`; FK `ConversationId` (cascade) | `Role` user/assistant, số token |

```mermaid
erDiagram
    Categories ||--o{ Products : "phân loại"
    Products ||--o{ PurchaseOrderItems : "được nhập"
    Products ||--o{ SalesOrderItems : "được bán"
    Products ||--o{ StockMovements : "biến động"
    Suppliers ||--o{ PurchaseOrders : "cung cấp"
    PurchaseOrders ||--|{ PurchaseOrderItems : "gồm"
    Customers |o--o{ SalesOrders : "mua"
    SalesOrders ||--|{ SalesOrderItems : "gồm"
    AspNetUsers ||--o{ PurchaseOrders : "lập/duyệt"
    AspNetUsers ||--o{ SalesOrders : "lập"
    AspNetUsers ||--o{ AiConversations : "trò chuyện"
    AiConversations ||--o{ AiMessages : "gồm"

    Products {
        int Id PK
        string Sku UK
        string Name
        decimal SalePrice
        decimal AverageCost
        int StockQuantity "cache"
        int ReorderLevel
        int CategoryId FK
    }
    StockMovements {
        int Id PK
        int ProductId FK
        string MovementType
        int Quantity
        int QuantityAfter
        string ReferenceType
        int ReferenceId
        string Reason
    }
    PurchaseOrders {
        int Id PK
        string Code UK
        int SupplierId FK
        string Status
        decimal TotalAmount
    }
    SalesOrders {
        int Id PK
        string Code UK
        int CustomerId FK "NULL = khách lẻ"
        string Status
        decimal TotalAmount
    }
```

## 3.3. Thiết kế chức năng theo module

| Module | Endpoint (lấy từ controller) | Vai trò |
|---|---|---|
| Xác thực, tài khoản | `POST /api/auth/register`, `POST /api/auth/login`; `GET/POST /api/admin/users`, `PUT /api/admin/users/{id}/roles`, `POST /api/admin/users/{id}/lock` · `/unlock` · `/reset-password` | Ẩn danh (auth); Admin (users) |
| Danh mục | `GET/POST /api/categories`, `GET/PUT/DELETE /api/categories/{id}` | Đọc: mọi vai trò; ghi: Admin |
| Sản phẩm | `GET /api/products` (tìm, lọc, sắp xếp, phân trang), `GET /api/products/{id}`, `POST`, `PUT`, `DELETE`, `GET /api/products/low-stock`, `GET /api/products/{id}/pricing`, `POST /api/products/{id}/image`, `POST /api/products/{id}/stock` | Đọc: mọi vai trò; ghi, giá vốn, điều chỉnh tồn: Admin |
| Nhà cung cấp | `GET/POST /api/suppliers`, `GET/PUT/DELETE /api/suppliers/{id}` | Admin, WarehouseManager (xóa: Admin) |
| Nhập kho | `GET/POST /api/purchase-orders`, `GET/PUT /api/purchase-orders/{id}`, `POST .../approve`, `POST .../cancel` | Admin, WarehouseManager (hủy phiếu đã duyệt: Admin) |
| Khách hàng | `GET/POST /api/customers`, `GET/PUT/DELETE /api/customers/{id}` | Admin, SalesStaff (xóa: Admin) |
| Bán hàng | `GET/POST /api/sales-orders`, `GET /api/sales-orders/{id}`, `GET .../invoice-pdf`, `POST .../cancel` | Admin, SalesStaff (SalesStaff chỉ thấy đơn của mình; hủy: Admin) |
| Báo cáo | `GET /api/dashboard/summary`, `GET /api/reports/revenue`, `.../revenue/daily`, `.../revenue/excel` | Admin |
| Trợ lý AI | `POST /api/assistant/ask`, `POST /api/chat/stream` (SSE), `GET /api/chat`, `GET /api/chat/{id}`, `POST /api/assistant/ingest` | Mọi vai trò (ingest: Admin); giới hạn 10 câu/phút/người |
| Hệ thống | `GET /api/health` | Ẩn danh |

### Luồng "Tạo đơn bán và trừ tồn kho"

```mermaid
sequenceDiagram
    actor NV as Nhân viên bán hàng
    participant W as Blazor (POS)
    participant C as SalesOrdersController
    participant S as SalesOrderService
    participant L as StockLedger
    participant DB as SQL Server

    NV->>W: Chọn sản phẩm, bấm "Chốt đơn" và xác nhận
    W->>C: POST /api/sales-orders (JWT)
    C->>S: CreateAsync(dto)
    S->>DB: Đọc sản phẩm của các dòng (1 truy vấn)
    alt Có dòng vượt tồn
        S-->>C: InsufficientStockException (mọi dòng thiếu)
        C-->>W: 409 ProblemDetails + shortages
    else Đủ hàng
        S->>DB: BEGIN TRANSACTION
        S->>DB: INSERT SalesOrders + SalesOrderItems
        loop Mỗi dòng hàng
            S->>L: RecordAsync(Sale, -SL)
            L->>L: Kiểm tồn sau ≥ 0, StockQuantity -= SL
            L->>DB: INSERT StockMovements (QuantityAfter)
        end
        S->>DB: SaveChanges (UPDATE Products ... WHERE StockQuantity = cũ)
        S->>DB: COMMIT
        S-->>C: Đơn + cảnh báo tồn thấp
        C-->>W: 201 Created
        W-->>NV: Toast "Đã tạo đơn #HD-..."
    end
    Note over S,DB: Lỗi ở bất kỳ bước nào → ROLLBACK, tồn kho không đổi
```

### Use case tổng quát

```mermaid
flowchart LR
    Admin(["Admin"])
    Kho(["Quản lý kho<br/>WarehouseManager"])
    Ban(["Nhân viên bán hàng<br/>SalesStaff"])

    subgraph HT["Hệ thống Quản lý Bán hàng & Kho"]
        UC1["Đăng nhập"]
        UC2["Quản lý tài khoản, phân quyền"]
        UC3["Quản lý danh mục, sản phẩm, giá"]
        UC4["Tra cứu sản phẩm, tồn kho"]
        UC5["Quản lý nhà cung cấp"]
        UC6["Lập phiếu nhập"]
        UC7["Duyệt phiếu nhập"]
        UC8["Hủy phiếu nhập/đơn bán đã chốt"]
        UC9["Quản lý khách hàng"]
        UC10["Bán hàng (POS), in hóa đơn"]
        UC11["Xem dashboard, báo cáo doanh thu"]
        UC12["Hỏi trợ lý AI"]
    end

    Admin --- UC2 & UC3 & UC8 & UC11
    Kho --- UC5 & UC6 & UC7
    Ban --- UC9 & UC10
    Admin --- UC1
    Kho --- UC1 & UC4 & UC12
    Ban --- UC1 & UC4 & UC12
```

Admin có toàn quyền nên về phân quyền thực hiện được mọi use case; sơ đồ chỉ nối Admin với các use case chỉ Admin làm được.

## 3.4. Ghi chú cần xác nhận
- Thuế GTGT, phương thức thanh toán, đơn nháp (FR-BAN-03, 16–21) có trong thiết kế CSDL (`docs/database-design.md`) nhưng **chưa cài đặt** trong code; báo cáo nên đưa vào mục Hạn chế.
