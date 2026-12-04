# Hệ thống Quản lý Bán hàng & Kho tích hợp AI

Đồ án tốt nghiệp: hệ thống quản lý bán hàng và kho cho cửa hàng bán lẻ. Hệ thống quản lý danh mục, sản phẩm, nhà cung cấp, khách hàng, phiếu nhập, đơn bán, tồn kho và báo cáo, kèm một **trợ lý AI** hỗ trợ nhân viên bán hàng tra cứu tồn kho, giá và chính sách cửa hàng.

**Công nghệ:** ASP.NET Core Web API (.NET 8) · SQL Server · EF Core 8 (code-first) · ASP.NET Core Identity + JWT · Blazor · Claude API (tool use, RAG, SSE) · xUnit · Docker.

---

## Chức năng chính

| Module | Nội dung |
|---|---|
| Xác thực & phân quyền | Đăng nhập JWT, 3 vai trò `Admin`, `WarehouseManager`, `SalesStaff`, khóa tài khoản sau 5 lần sai, quản lý người dùng |
| Danh mục & sản phẩm | CRUD, ảnh sản phẩm, lọc / sắp xếp / phân trang, ngưỡng tồn thấp `ReorderLevel` |
| Nhập kho | Phiếu nhập Draft → Approved (chỉ cộng tồn khi duyệt), giá vốn bình quân gia quyền, hủy phiếu |
| Bán hàng | Đơn bán trừ tồn trong một transaction, báo đủ các dòng thiếu hàng (409), cảnh báo tồn thấp, hủy đơn, hóa đơn PDF |
| Tồn kho | Nhật ký `StockMovement` là nguồn sự thật, `Products.StockQuantity` là cache cập nhật cùng transaction |
| Báo cáo | Dashboard, doanh thu theo kỳ / theo ngày, biểu đồ, xuất Excel |
| Trợ lý AI | Chat streaming (SSE), tool use đọc dữ liệu thật, RAG trên tài liệu cửa hàng, lịch sử hội thoại, giới hạn tần suất |

## Kiến trúc

```
API ──► Application ──► Domain ◄── Infrastructure
 └────────────────────► Infrastructure ──► Application
Web (Blazor) ──HTTP──► API
```

| Project | Vai trò |
|---|---|
| `src/SalesInventory.Domain` | Entity, enum, quy tắc lõi. Không phụ thuộc gì |
| `src/SalesInventory.Application` | Interface, DTO, service nghiệp vụ, validation, `IStockLedger` |
| `src/SalesInventory.Infrastructure` | `AppDbContext`, migration, repository, Identity, PDF/Excel, client gọi LLM |
| `src/SalesInventory.API` | Controller, middleware ProblemDetails, phân quyền, Swagger |
| `src/SalesInventory.Web` | Giao diện Blazor, gọi API qua `IApiClient` |
| `tests/SalesInventory.Api.Tests` | Test đơn vị và tích hợp (SQLite in-memory, LLM giả) |

Chi tiết: [docs/architecture.md](docs/architecture.md), [docs/solution-structure.md](docs/solution-structure.md).

## Quy ước mã lỗi

| Tình huống | HTTP |
|---|---|
| Dữ liệu đầu vào sai | 400 (ProblemDetails kèm `errors`) |
| Chưa đăng nhập / sai quyền | 401 / 403 |
| Không tìm thấy | 404 |
| Vi phạm nghiệp vụ, vượt tồn, xung đột đồng thời | 409 |

---

## Chạy trên máy phát triển

### Yêu cầu
- .NET SDK 8.0.404 (ghim trong `global.json`)
- SQL Server hoặc SQL Server Express LocalDB

### 1. Cấu hình bí mật (user-secrets, không ghi vào file)

```
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<chuỗi kết nối>" --project src\SalesInventory.API
dotnet user-secrets set "Jwt:Key" "<chuỗi ngẫu nhiên ≥ 32 ký tự>" --project src\SalesInventory.API
dotnet user-secrets set "SeedAdmin:Email" "<email admin>" --project src\SalesInventory.API
dotnet user-secrets set "SeedAdmin:Password" "<mật khẩu ≥8, có hoa/thường/số>" --project src\SalesInventory.API
```

Ví dụ chuỗi kết nối LocalDB: `Server=(localdb)\MSSQLLocalDB;Database=SalesInventory;Trusted_Connection=True;TrustServerCertificate=True`.
Tài khoản Admin đầu tiên được tạo lúc API khởi động từ `SeedAdmin:*`. Admin tạo tiếp tài khoản nhân viên ở trang Quản lý người dùng.

Tùy chọn, để bật trợ lý AI với Claude thật: `dotnet user-secrets set "Anthropic:ApiKey" "<khóa API>" --project src\SalesInventory.API`.

### 2. Tạo cơ sở dữ liệu

```
dotnet ef database update --project src\SalesInventory.Infrastructure --startup-project src\SalesInventory.API
```

Migration tạo đủ bảng và dữ liệu mẫu (3 danh mục, 5 sản phẩm kèm dòng tồn đầu kỳ, nhà cung cấp, khách hàng).

### 3. Chạy

```
dotnet run --project src\SalesInventory.API --launch-profile https
dotnet run --project src\SalesInventory.Web --launch-profile https
```

| Thành phần | Địa chỉ |
|---|---|
| Swagger (chỉ ở Development) | https://localhost:7030/swagger |
| Health check (không cần đăng nhập) | https://localhost:7030/api/health |
| Giao diện Blazor | https://localhost:7209 |

### 4. Kiểm thử

```
dotnet build
dotnet test
```

Bộ test dùng SQLite in-memory và LLM giả, không cần SQL Server hay API key.

---

## Chạy bằng Docker

```
cp .env.example .env      # điền MSSQL_SA_PASSWORD, JWT_KEY, SEED_ADMIN_*, (tùy chọn) ANTHROPIC_API_KEY
docker compose up --build
```

Giao diện: http://localhost:8080 · API: http://localhost:8081. Không commit file `.env`. Biến môi trường production và cách triển khai lên VPS / Azure: [docs/deployment.md](docs/deployment.md).

---

## Tài liệu

| Tài liệu | Nội dung |
|---|---|
| [docs/SRS.md](docs/SRS.md) | Đặc tả yêu cầu phần mềm |
| [docs/UseCases.md](docs/UseCases.md) | Đặc tả use case |
| [docs/database-design.md](docs/database-design.md) | Thiết kế cơ sở dữ liệu, quy tắc tồn kho |
| [docs/architecture.md](docs/architecture.md) | Kiến trúc hệ thống |
| [docs/BACKLOG.md](docs/BACKLOG.md) | Backlog MoSCoW + story point |
| [docs/PLAN.md](docs/PLAN.md) | Kế hoạch theo tuần và tiến độ thực tế |
| [docs/ai-assistant-design.md](docs/ai-assistant-design.md) | Thiết kế trợ lý AI |
| [docs/security-review.md](docs/security-review.md) · [docs/performance-review.md](docs/performance-review.md) | Rà soát bảo mật, hiệu năng |
| [docs/deployment.md](docs/deployment.md) | Triển khai |
| [docs/DEMO_SCRIPT.md](docs/DEMO_SCRIPT.md) · [docs/SLIDE_OUTLINE.md](docs/SLIDE_OUTLINE.md) · [docs/QA_PHAN_BIEN.md](docs/QA_PHAN_BIEN.md) | Chuẩn bị bảo vệ |
| [docs/BaoCao/](docs/BaoCao/) | Báo cáo đồ án |
