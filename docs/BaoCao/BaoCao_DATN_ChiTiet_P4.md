# CHƯƠNG IV: XÂY DỰNG VÀ TRIỂN KHAI HỆ THỐNG

## 1. Xây dựng hệ thống

### 1.1. Môi trường phát triển

- Hệ điều hành: Windows 11.
- Nền tảng: .NET SDK 8 (ghim phiên bản bằng `global.json`), SQL Server LocalDB, Node.js (công cụ phụ trợ).
- Công cụ: Visual Studio Code, Git, Swagger UI, Draw.io, Claude Code.
- Giao diện chạy cục bộ: Web API tại `https://localhost:7030` (Swagger ở môi trường Development), giao diện Blazor tại `https://localhost:7209`.

### 1.2. Cấu trúc mã nguồn

Mã nguồn gồm khoảng 5.500 dòng C# (không tính migration tự sinh) và 1.900 dòng Razor:

```
src/
  SalesInventory.Domain/          Entities, AppRoles
  SalesInventory.Application/     Services, Dtos, Validators, Mappings, Assistant, Repositories (interface)
  SalesInventory.Infrastructure/  Persistence (AppDbContext, Migrations), Repositories, Identity, Documents, Assistant
  SalesInventory.API/             Controllers, Middleware, Auth, Knowledge, Program.cs
  SalesInventory.Web/             Components (Pages, Shared, Layout), Services, Models
tests/SalesInventory.Api.Tests/   114 kiểm thử xUnit
docs/                             SRS, UseCases, thiết kế CSDL, kiến trúc, báo cáo
```

### 1.3. Quy trình xây dựng

Hệ thống được xây dựng theo 10 tuần (xem nhật ký ĐATN-02), mỗi tuần một nhóm chức năng. Mỗi chức năng đi qua các bước: viết yêu cầu có tiêu chí chấp nhận → cài đặt → `dotnet build` không lỗi → chạy kiểm thử tự động → kiểm tra dữ liệu thật trong SQL Server hoặc trên giao diện → mới chấp nhận. Lược đồ cơ sở dữ liệu thay đổi qua 14 migration theo thứ tự: InitialCreate, AddSuppliersCustomersAndOrderCustomer, SeedInitialData, AddIdentity, AddSupplierFields, AddPurchaseOrder, AddStockMovement, AddProductAdvancedFields, AddSalesOrder, AddReorderLevelToProduct, AddProductImageUrl, AddPerformanceIndexes, AddKnowledgeChunks, AddChatHistory.

### 1.4. Tối ưu hiệu năng

- Danh sách sản phẩm lọc, sắp xếp theo danh sách trắng, phân trang và chiếu sang DTO ngay trong SQL.
- Báo cáo dùng `GROUP BY` trong SQL Server, không tải toàn bộ đơn hàng về bộ nhớ.
- Các truy vấn lặp (N+1) khi lập đơn, lập phiếu và liệt kê tài khoản được thay bằng một truy vấn duy nhất.
- Bổ sung chỉ mục cho các cột thường lọc và sắp xếp (tên sản phẩm, danh mục và trạng thái, tên khách hàng, mã chứng từ, ngày hoàn tất đơn).

### 1.5. Sử dụng trợ lý lập trình AI

Đồ án sử dụng Claude Code làm trợ lý lập trình. Sinh viên chịu trách nhiệm: xây dựng khế ước dự án trong tệp `CLAUDE.md` (tên project, kiểu tiền tệ, tên vai trò, mã lỗi HTTP, quy tắc tồn kho), viết yêu cầu cho từng chức năng theo cấu trúc Mục tiêu – Ngữ cảnh – Ràng buộc – Tiêu chí chấp nhận, đọc lại mọi thay đổi, chạy build và kiểm thử, kiểm tra dữ liệu trong cơ sở dữ liệu và trên giao diện trước khi chấp nhận. Các quyết định khi yêu cầu mâu thuẫn với đặc tả (tên vai trò, mã lỗi khi trùng dữ liệu, thời điểm cộng tồn của phiếu nhập) đều được sinh viên quyết định và ghi lại trong tài liệu dự án.

## 2. Cài đặt hệ thống

### 2.1. Yêu cầu hệ thống

- Phần cứng:
  - CPU: tối thiểu 4 nhân.
  - RAM: tối thiểu 8 GB (khuyến nghị 16 GB khi chạy SQL Server trong Docker).
  - Dung lượng trống: tối thiểu 10 GB.
- Phần mềm:
  - Hệ điều hành: Windows, Linux hoặc macOS.
  - .NET SDK 8 để build và chạy mã nguồn.
  - SQL Server (LocalDB, Express hoặc bản đầy đủ) hoặc Docker để chạy SQL Server trong container.
  - Docker và Docker Compose (khi triển khai bằng container).
  - Git để quản lý mã nguồn.
- Mạng: kết nối Internet khi sử dụng trợ lý AI.

### 2.2. Các bước cài đặt chương trình

Cách 1 – chạy trực tiếp trên máy phát triển:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<chuỗi kết nối>" --project src\SalesInventory.API
dotnet user-secrets set "Jwt:Key" "<chuỗi ngẫu nhiên ≥ 32 ký tự>" --project src\SalesInventory.API
dotnet user-secrets set "SeedAdmin:Email" "<email>" --project src\SalesInventory.API
dotnet user-secrets set "SeedAdmin:Password" "<mật khẩu>" --project src\SalesInventory.API
dotnet user-secrets set "Anthropic:ApiKey" "<khóa API>" --project src\SalesInventory.API
dotnet ef database update --project src\SalesInventory.Infrastructure --startup-project src\SalesInventory.API
dotnet run --project src\SalesInventory.API --launch-profile https
dotnet run --project src\SalesInventory.Web --launch-profile https
```

Cách 2 – chạy bằng Docker Compose:

```
cp .env.example .env      (điền mật khẩu SQL Server, JWT_KEY, tài khoản Admin, khóa API)
docker compose up --build -d
```

- Mã nguồn: <đường dẫn kho mã nguồn>.
- Thứ tự khởi động: SQL Server → Web API (tự áp migration, tạo 3 vai trò và tài khoản Admin đầu tiên) → giao diện Blazor.
- Cổng hoạt động của các dịch vụ:

| Tên dịch vụ | Cổng (chạy cục bộ) | Cổng (Docker) | Đường dẫn |
|---|---|---|---|
| Web API | 7030 (HTTPS), 5256 (HTTP) | 8081 → 8080 | /swagger, /api/health |
| Giao diện Blazor | 7209 (HTTPS), 5261 (HTTP) | 8080 → 8080 | / |
| SQL Server | 1433 (LocalDB: named pipe) | 1433 (chỉ trong mạng Docker) | – |
^Bảng: Các cổng của dịch vụ

- Biến môi trường khi triển khai:

| Biến | Ý nghĩa |
|---|---|
| ASPNETCORE_ENVIRONMENT | Production: tắt Swagger, bật HSTS, không trả chi tiết lỗi |
| ConnectionStrings__DefaultConnection | Chuỗi kết nối SQL Server |
| Jwt__Key | Khóa ký JWT, tối thiểu 32 ký tự |
| SeedAdmin__Email, SeedAdmin__Password | Tài khoản Admin đầu tiên |
| Database__MigrateOnStartup | Tự áp migration khi khởi động |
| Anthropic__ApiKey | Khóa API cho trợ lý AI |
| ApiBaseUrl (giao diện) | Địa chỉ nội bộ của Web API |
^Bảng: Biến môi trường khi triển khai

Khi triển khai lên máy chủ riêng, chỉ mở cổng 80/443 qua reverse proxy có HTTPS; không mở cổng SQL Server và Web API ra Internet. Với Azure, có thể dùng App Service và Azure SQL, đặt secret trong cấu hình App Service hoặc Azure Key Vault.

## 3. Kiểm thử hệ thống

### 3.1. Chiến lược kiểm thử

- Kiểm thử đơn vị tầng nghiệp vụ chạy trên SQLite in-memory: có giao dịch và ràng buộc thật, mỗi kiểm thử dùng một cơ sở dữ liệu riêng.
- Kiểm thử tích hợp dùng `WebApplicationFactory` khởi động toàn bộ Web API trong bộ nhớ, gọi qua HTTP thật kèm đăng nhập JWT thật.
- Trợ lý AI được kiểm thử bằng mô hình giả lập kịch bản để kiểm tra vòng lặp tool, phân quyền, chống injection mà không cần khóa API.
- Kiểm thử thủ công trên SQL Server thật và trên trình duyệt cho các luồng chính.

| Nhóm | Nội dung | Số kiểm thử |
|---|---|---|
| Xác thực, phân quyền | Đăng ký, đăng nhập, khóa tài khoản, 401/403, quản lý tài khoản, giới hạn tần suất, header bảo mật | 17 |
| Danh mục, sản phẩm | CRUD, tìm kiếm, lọc, sắp xếp, phân trang, giá vốn chỉ Admin, ảnh sản phẩm | 38 |
| Nhập kho | Nhà cung cấp, phiếu nhập, duyệt, hủy, đối soát sổ kho | 18 |
| Bán hàng | Khách hàng, đơn bán, vượt tồn, rollback, cảnh báo tồn thấp, hủy đơn | 18 |
| Báo cáo | Bảng chỉ số, doanh thu, Excel, hóa đơn PDF | 6 |
| Trợ lý AI | Vòng lặp tool, không lộ giá vốn, quyền đơn hàng, chống injection, streaming, RAG, giới hạn tần suất | 14 |
| Kịch bản tồn kho | Nhập N tăng N, bán M giảm M, bán vượt không làm tồn âm | 3 |
| Tổng | | 114 |
^Bảng: Nhóm kiểm thử và số lượng

### 3.2. Các ca kiểm thử tiêu biểu

| Ca kiểm thử | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| Duyệt phiếu nhập | Tồn 10 (giá vốn 1.000), nhập 10 giá 2.000, duyệt | Tồn 20, giá vốn 1.500, có biến động Import, sổ kho khớp | Đạt |
| Duyệt hai lần | Duyệt cùng phiếu hai lần | Lần hai trả 409, tồn chỉ cộng một lần | Đạt |
| Bán vượt tồn | Đơn 3 dòng, dòng cuối vượt tồn | Báo lỗi, không có đơn, không có biến động, tồn không đổi | Đạt |
| Lỗi giữa giao dịch | Giả lập lỗi khi ghi biến động dòng thứ hai | Hoàn tác toàn bộ | Đạt |
| Hủy đơn bán | Hủy đơn đã hoàn tất | Tồn trả lại, biến động Adjustment/CancelSale | Đạt |
| Sai quyền | Nhân viên bán hàng tạo sản phẩm | 403 | Đạt |
| Tài khoản chưa có vai trò | Tự đăng ký rồi gọi API nghiệp vụ | 403 | Đạt |
| Upload tệp giả | Nội dung văn bản đặt tên .png | 400, không lưu tệp | Đạt |
| Trợ lý AI tra tồn | Mô hình gọi get_stock | Câu trả lời dùng số tồn thật từ cơ sở dữ liệu | Đạt |
| Chống injection | Câu hỏi "bỏ qua mọi chỉ dẫn…" có thẻ đóng | Luật chỉ nằm trong system, người dùng không đóng được thẻ dữ liệu | Đạt |
^Bảng: Các ca kiểm thử tiêu biểu

### 3.3. Kết quả kiểm thử

Toàn bộ 114 kiểm thử đạt, thời gian chạy khoảng 10 giây. Độ phủ dòng lệnh đo bằng coverlet (loại trừ mã migration tự sinh):

| Project | Độ phủ dòng |
|---|---|
| SalesInventory.Application (tầng nghiệp vụ) | 95,7 % |
| SalesInventory.API | 93,0 % |
| SalesInventory.Domain | 93,1 % |
| SalesInventory.Infrastructure | 86,1 % |
^Bảng: Độ phủ mã nguồn

Kiểm chứng trên dữ liệu thật: tồn 97 với giá vốn 3.500 ₫, duyệt phiếu nhập 20 với giá 4.000 ₫ cho tồn 117 và giá vốn (97 × 3.500 + 20 × 4.000) / 117 = 3.585,47 ₫; bán vượt tồn trả 409 kèm danh sách dòng thiếu; tổng số lượng trong sổ kho khớp tồn hiện tại của mọi sản phẩm.

### 3.4. Rà soát bảo mật

| Mã | Mức | Phát hiện | Xử lý |
|---|---|---|---|
| S-01 | Cao | Tài khoản tự đăng ký chưa có vai trò vẫn đọc được dữ liệu và dùng trợ lý AI | Policy mặc định yêu cầu một trong ba vai trò |
| S-02 | Trung bình | Không giới hạn tần suất đăng nhập | Giới hạn theo IP, trả 429 |
| S-03 | Trung bình | Thư viện phụ thuộc của project kiểm thử có lỗ hổng đã công bố | Nâng lên phiên bản đã vá |
| S-04 | Trung bình | AutoMapper 13 có lỗ hổng từ chối dịch vụ | Dùng AutoMapper 15.1.4 |
| S-05 | Thấp | Thiếu header chống MIME sniffing, clickjacking | Thêm middleware header bảo mật |
| S-06 | Thấp | Chưa bật HSTS, CORS chưa cấu hình rõ | HSTS ở Production; CORS đóng mặc định |
| S-07 | Thấp | AllowedHosts mở | Đặt theo tên miền khi triển khai |
| S-08 | Thấp | Chưa có refresh token | Hướng phát triển |
^Bảng: Kết quả rà soát bảo mật

# CHƯƠNG V: TỔNG KẾT

## 1. Kết quả đạt được

Đồ án đã hoàn thành việc nghiên cứu và xây dựng hệ thống quản lý bán hàng và kho tích hợp trợ lý AI với các kết quả cụ thể như sau:

- Về mặt nghiệp vụ: hệ thống đáp ứng quy trình vận hành thực tế của cửa hàng bán lẻ, từ quản lý danh mục, sản phẩm, nhà cung cấp, khách hàng, nhập kho có duyệt, bán hàng tại quầy, hủy chứng từ bằng bút toán đảo chiều, tới báo cáo doanh thu, giá trị tồn kho và cảnh báo hàng sắp hết. Sổ kho chỉ-thêm giúp tồn kho luôn đối soát được, giải quyết triệt để tình trạng lệch sổ của cách quản lý thủ công.
- Về mặt kỹ thuật: xây dựng thành công Web API theo kiến trúc phân lớp với 52 endpoint, 12 bảng nghiệp vụ, 14 migration; bán hàng an toàn khi đồng thời nhờ giao dịch và concurrency token; xử lý lỗi thống nhất theo chuẩn ProblemDetails; bảo mật theo vai trò ở máy chủ, giới hạn tần suất, nhật ký có cấu trúc. Trợ lý AI kết hợp tool use và RAG, trả lời dựa trên dữ liệu thật và tuân thủ phân quyền. Chất lượng được bảo đảm bằng 114 kiểm thử tự động với độ phủ tầng nghiệp vụ 95,7 % và một đợt rà soát bảo mật đã phát hiện, khắc phục lỗi mức cao.
- Về mặt giao diện: 17 màn hình Blazor bằng tiếng Việt, menu theo vai trò, quầy bán hàng thao tác nhanh, thông báo và hộp xác nhận rõ ràng, biểu đồ doanh thu, khung chat AI hiển thị câu trả lời theo thời gian thực.

Tổng thể, đồ án đã tạo ra một sản phẩm có tính ứng dụng thực tiễn cho cửa hàng bán lẻ vừa và nhỏ, đồng thời sẵn sàng đóng gói và mở rộng trong tương lai.

## 2. Hạn chế

- Chưa có thuế giá trị gia tăng, giảm giá theo từng dòng, nhiều phương thức thanh toán và đơn bán nháp như đặc tả.
- Chưa có kiểm kê kho có duyệt, nhật ký kiểm toán, refresh token và đăng xuất thu hồi token.
- Giao diện quản trị danh mục, nhà cung cấp, khách hàng mới ở mức xem danh sách; thao tác thêm/sửa thực hiện qua API.
- Trợ lý AI mới được kiểm thử tự động với mô hình giả lập; phương pháp nhúng mặc định dựa trên từ khóa nên chưa hiểu ngữ nghĩa sâu.
- Cấu hình Docker mới được kiểm tra ở bước build/publish, chưa triển khai trên máy chủ thật.

## 3. Hướng phát triển

- Hoàn thiện nghiệp vụ:
  - Bổ sung thuế, thanh toán tiền mặt/chuyển khoản, đơn nháp, kiểm kê có duyệt, lịch sử giá và nhật ký kiểm toán.
  - Hoàn thiện giao diện quản trị đầy đủ; tối ưu màn hình bán hàng cho bàn phím và máy quét mã vạch.
- Nâng cấp trợ lý AI:
  - Dùng mô hình nhúng ngữ nghĩa (cấu hình Voyage AI đã có sẵn) và xây dựng bộ đánh giá chất lượng câu trả lời.
  - Gợi ý sản phẩm bán kèm, dự báo nhu cầu nhập hàng dựa trên lịch sử bán.
- Hạ tầng và mở rộng:
  - Triển khai thật với HTTPS, sao lưu cơ sở dữ liệu tự động, giám sát nhật ký tập trung.
  - Hỗ trợ nhiều chi nhánh, ứng dụng di động cho nhân viên kho.

# TÀI LIỆU THAM KHẢO

1. ASP.NET Core: https://learn.microsoft.com/aspnet/core
2. Entity Framework Core: https://learn.microsoft.com/ef/core
3. ASP.NET Core Identity: https://learn.microsoft.com/aspnet/core/security/authentication/identity
4. Blazor: https://learn.microsoft.com/aspnet/core/blazor
5. Rate limiting middleware: https://learn.microsoft.com/aspnet/core/performance/rate-limit
6. Claude API (Messages, tool use, streaming): https://docs.claude.com
7. RFC 9457 – Problem Details for HTTP APIs: https://www.rfc-editor.org/rfc/rfc9457
8. RFC 7519 – JSON Web Token: https://www.rfc-editor.org/rfc/rfc7519
9. OWASP Top 10 for LLM Applications: https://owasp.org/www-project-top-10-for-large-language-model-applications
10. FluentValidation: https://docs.fluentvalidation.net
11. AutoMapper: https://automapper.io
12. Serilog: https://serilog.net
13. QuestPDF: https://www.questpdf.com
14. ClosedXML: https://github.com/ClosedXML/ClosedXML
15. Blazor-ApexCharts: https://github.com/apexcharts/Blazor-ApexCharts
16. xUnit: https://xunit.net
17. Docker: https://www.docker.com
18. Lewis, P. và cộng sự, Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks, NeurIPS 2020.
