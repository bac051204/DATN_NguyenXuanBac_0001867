# CHƯƠNG III: THIẾT KẾ HỆ THỐNG

## 1. Thiết kế cơ sở dữ liệu

### 1.1. Sơ đồ thực thể tổng quát

Cơ sở dữ liệu SQL Server gồm 12 bảng nghiệp vụ và 7 bảng của ASP.NET Core Identity, được tạo và cập nhật bằng 14 migration của Entity Framework Core. Tiền tệ luôn dùng kiểu `decimal(18,2)`; thời gian lưu theo giờ UTC; trạng thái và loại lưu dạng chuỗi có ràng buộc CHECK.

[[Hình: Sơ đồ thực thể tổng quát (theo mã nguồn) | ERD (theo code)]]

Bản thiết kế cơ sở dữ liệu mục tiêu (bao gồm cả các bảng sẽ bổ sung như kiểm kê, nhật ký kiểm toán, lịch sử giá) được trình bày ở hình sau:

[[Hình: Sơ đồ thực thể thiết kế mục tiêu | ERD-tổng quan]]

### 1.2. Thiết kế các bảng

#### 1.2.1. Bảng AspNetUsers

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | nvarchar(450) | Primary Key | Mã định danh người dùng |
| UserName | nvarchar(256) | Allow Null | Tên đăng nhập (trùng email) |
| NormalizedUserName | nvarchar(256) | Unique | Tên đăng nhập chuẩn hóa để tìm kiếm |
| Email | nvarchar(256) | Allow Null | Email |
| NormalizedEmail | nvarchar(256) | Allow Null | Email chuẩn hóa |
| FullName | nvarchar(100) | Not Null | Họ và tên |
| PasswordHash | nvarchar(max) | Allow Null | Mật khẩu đã băm (không bao giờ trả ra API) |
| SecurityStamp | nvarchar(max) | Allow Null | Dấu bảo mật, đổi khi thay đổi vai trò/mật khẩu |
| ConcurrencyStamp | nvarchar(max) | Concurrency token | Chống ghi đè đồng thời |
| AccessFailedCount | int | Not Null | Số lần đăng nhập sai liên tiếp |
| LockoutEnabled | bit | Not Null | Cho phép khóa tài khoản |
| LockoutEnd | datetimeoffset | Allow Null | Thời điểm hết khóa |
| EmailConfirmed, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled | bit / nvarchar(max) | Not Null / Allow Null | Các trường chuẩn của Identity |
^Bảng: Bảng AspNetUsers

Vai trò lưu ở bảng `AspNetRoles` (đúng 3 giá trị: Admin, WarehouseManager, SalesStaff), quan hệ người dùng – vai trò lưu ở bảng `AspNetUserRoles`.

#### 1.2.2. Bảng Categories

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh danh mục |
| Name | nvarchar(100) | Not Null | Tên danh mục |
| Description | nvarchar(500) | Allow Null | Mô tả |
^Bảng: Bảng Categories

#### 1.2.3. Bảng Products

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh sản phẩm |
| Sku | nvarchar(50) | Not Null, Unique | Mã hàng, không sửa sau khi tạo |
| Name | nvarchar(200) | Not Null | Tên sản phẩm |
| Description | nvarchar(2000) | Allow Null | Mô tả |
| Unit | nvarchar(20) | Not Null | Đơn vị tính |
| CategoryId | int | Foreign Key (Categories, Restrict) | Danh mục |
| PurchasePrice | decimal(18,2) | Not Null, Check ≥ 0 | Giá nhập tham khảo |
| SalePrice | decimal(18,2) | Not Null, Check ≥ 0 | Giá bán |
| AverageCost | decimal(18,2) | Not Null | Giá vốn bình quân gia quyền |
| StockQuantity | int | Not Null, Check ≥ 0, Concurrency token | Tồn hiện tại (bộ nhớ đệm của sổ kho) |
| ReorderLevel | int | Not Null, Default 0, Check ≥ 0 | Ngưỡng tồn tối thiểu |
| IsActive | bit | Not Null | Đang kinh doanh |
| ImageUrl | nvarchar(500) | Allow Null | Đường dẫn ảnh sản phẩm |
^Bảng: Bảng Products

#### 1.2.4. Bảng Suppliers

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh nhà cung cấp |
| Code | varchar(20) | Not Null, Unique | Mã nhà cung cấp |
| Name | nvarchar(200) | Not Null | Tên nhà cung cấp |
| ContactPerson | nvarchar(100) | Allow Null | Người liên hệ |
| Phone | varchar(15) | Not Null | Số điện thoại |
| Email | nvarchar(254) | Allow Null | Email |
| Address | nvarchar(500) | Allow Null | Địa chỉ |
| IsActive | bit | Not Null | Đang hợp tác |
| CreatedAt | datetime2 | Not Null | Ngày tạo (UTC) |
^Bảng: Bảng Suppliers

#### 1.2.5. Bảng Customers

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh khách hàng |
| FullName | nvarchar(100) | Not Null | Họ và tên |
| Phone | varchar(15) | Not Null, Unique | Số điện thoại |
| Email | nvarchar(254) | Allow Null | Email |
| Address | nvarchar(500) | Allow Null | Địa chỉ |
| CreatedAt | datetime2 | Not Null | Ngày tạo (UTC) |
^Bảng: Bảng Customers

#### 1.2.6. Bảng PurchaseOrders

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh phiếu nhập |
| Code | varchar(20) | Not Null, Unique | Mã phiếu PN-yyyyMMdd-xxxx |
| SupplierId | int | Foreign Key (Suppliers, Restrict) | Nhà cung cấp |
| OrderDate | date | Not Null | Ngày nhập |
| Status | varchar(20) | Not Null | Draft / Approved / Cancelled |
| Note | nvarchar(500) | Allow Null | Ghi chú |
| TotalAmount | decimal(18,2) | Not Null, Check ≥ 0 | Tổng tiền (tính ở máy chủ) |
| CreatedByUserId | nvarchar(450) | Foreign Key (AspNetUsers) | Người lập |
| CreatedAt | datetime2 | Not Null | Thời điểm lập |
| ApprovedByUserId | nvarchar(450) | Foreign Key, Allow Null | Người duyệt |
| ApprovedAt | datetime2 | Allow Null | Thời điểm duyệt |
| CancelledByUserId | nvarchar(450) | Foreign Key, Allow Null | Người hủy |
| CancelledAt | datetime2 | Allow Null | Thời điểm hủy |
^Bảng: Bảng PurchaseOrders

#### 1.2.7. Bảng PurchaseOrderItems

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh dòng phiếu |
| PurchaseOrderId | int | Foreign Key (PurchaseOrders, Cascade) | Phiếu nhập |
| ProductId | int | Foreign Key (Products, Restrict) | Sản phẩm; duy nhất trong một phiếu |
| Quantity | int | Not Null, Check > 0 | Số lượng nhập |
| UnitCost | decimal(18,2) | Not Null, Check ≥ 0 | Đơn giá nhập |
| LineTotal | decimal(18,2) | Not Null | Thành tiền = Quantity × UnitCost |
^Bảng: Bảng PurchaseOrderItems

#### 1.2.8. Bảng SalesOrders

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh đơn bán |
| Code | varchar(20) | Not Null, Unique | Mã đơn HD-yyyyMMdd-xxxx |
| CustomerId | int | Foreign Key (Customers), Allow Null | Khách hàng; NULL là khách lẻ |
| OrderDate | datetime2 | Not Null | Thời điểm bán (UTC) |
| Status | varchar(20) | Not Null | Completed / Cancelled |
| Note | nvarchar(500) | Allow Null | Ghi chú |
| Subtotal | decimal(18,2) | Not Null, Check ≥ 0 | Tiền hàng |
| DiscountAmount | decimal(18,2) | Not Null, Check 0 ≤ giảm giá ≤ tiền hàng | Giảm giá |
| TotalAmount | decimal(18,2) | Not Null, Check = Subtotal − DiscountAmount | Tổng thanh toán |
| CreatedByUserId | nvarchar(450) | Foreign Key (AspNetUsers) | Nhân viên lập đơn |
| CompletedAt | datetime2 | Allow Null | Thời điểm hoàn tất |
| CancelledByUserId | nvarchar(450) | Foreign Key, Allow Null | Người hủy |
| CancelledAt | datetime2 | Allow Null | Thời điểm hủy |
| CancelReason | nvarchar(500) | Allow Null | Lý do hủy |
^Bảng: Bảng SalesOrders

#### 1.2.9. Bảng SalesOrderItems

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh dòng đơn |
| SalesOrderId | int | Foreign Key (SalesOrders, Cascade) | Đơn bán |
| ProductId | int | Foreign Key (Products, Restrict) | Sản phẩm; duy nhất trong một đơn |
| ProductName | nvarchar(200) | Not Null | Tên sản phẩm tại thời điểm bán |
| Quantity | int | Not Null, Check 1 – 9999 | Số lượng |
| UnitPrice | decimal(18,2) | Not Null | Đơn giá bán chốt khi bán |
| LineTotal | decimal(18,2) | Not Null | Thành tiền |
| UnitCost | decimal(18,2) | Allow Null | Giá vốn tại thời điểm bán |
^Bảng: Bảng SalesOrderItems

#### 1.2.10. Bảng StockMovements

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh biến động |
| ProductId | int | Foreign Key (Products, Restrict) | Sản phẩm |
| MovementType | varchar(20) | Not Null, Check Import/Sale/Adjustment | Loại biến động |
| Quantity | int | Not Null, Check ≠ 0, dấu theo loại | Số lượng (+ nhập, − xuất) |
| QuantityAfter | int | Not Null, Check ≥ 0 | Tồn ngay sau biến động |
| ReferenceType | varchar(30) | Not Null, Check PurchaseOrder/SalesOrder/StockCount | Loại chứng từ gốc |
| ReferenceId | int | Allow Null | Mã chứng từ gốc |
| Reason | nvarchar(500) | Allow Null | Lý do (CancelImport, CancelSale, OpeningBalance hoặc lý do điều chỉnh) |
| UnitCost | decimal(18,2) | Allow Null | Đơn giá nhập (với biến động Import) |
| CreatedByUserId | nvarchar(450) | Foreign Key, Allow Null | Người thực hiện |
| CreatedAtUtc | datetime2(0) | Not Null | Thời điểm (UTC) |
^Bảng: Bảng StockMovements

Bảng `StockMovements` chỉ được thêm dòng, không sửa, không xóa. Ba bất biến được kiểm thử tự động: tồn hiện tại bằng tổng `Quantity` các biến động của sản phẩm; bằng `QuantityAfter` của biến động mới nhất; và chuỗi `QuantityAfter` liên tục.

#### 1.2.11. Bảng KnowledgeChunks

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh đoạn tài liệu |
| SourceTitle | nvarchar(200) | Not Null | Tên tài liệu nguồn |
| Content | nvarchar(max) | Not Null | Nội dung đoạn (khoảng 500 ký tự) |
| Embedding | varbinary(max) | Not Null | Vector nhúng (float32) |
| EmbeddingProvider | varchar(100) | Not Null | Nhà cung cấp/mô hình nhúng |
| CreatedAt | datetime2 | Not Null | Thời điểm nạp |
^Bảng: Bảng KnowledgeChunks

#### 1.2.12. Bảng AiConversations

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh hội thoại |
| UserId | nvarchar(450) | Foreign Key (AspNetUsers, Cascade) | Chủ hội thoại |
| Title | nvarchar(200) | Not Null | Tiêu đề (câu hỏi đầu tiên) |
| CreatedAt | datetime2 | Not Null | Thời điểm tạo |
| UpdatedAt | datetime2 | Not Null | Thời điểm cập nhật gần nhất |
^Bảng: Bảng AiConversations

#### 1.2.13. Bảng AiMessages

| Field Name | Data Type | Constraint | Description |
|---|---|---|---|
| Id | int | Primary Key, Identity | Mã định danh tin nhắn |
| ConversationId | int | Foreign Key (AiConversations, Cascade) | Hội thoại |
| Role | varchar(20) | Not Null, Check user/assistant | Người gửi |
| Content | nvarchar(max) | Not Null | Nội dung |
| InputTokens | int | Allow Null | Số token đầu vào đã dùng |
| OutputTokens | int | Allow Null | Số token đầu ra đã dùng |
| CreatedAt | datetime2 | Not Null | Thời điểm gửi |
^Bảng: Bảng AiMessages

## 2. Kiến trúc hệ thống

### 2.1. Kiến trúc tổng quát hệ thống

Hệ thống gồm hai ứng dụng: giao diện Blazor Server và Web API ASP.NET Core. Trình duyệt chỉ kết nối tới Blazor; Blazor gọi API qua HTTPS kèm JWT; chỉ API truy cập SQL Server và dịch vụ AI.

[[Hình: Kiến trúc tổng quát hệ thống | Kiến trúc (theo code)]]

### 2.2. Kiến trúc phân lớp và phụ thuộc giữa các project

| Project | Vai trò | Thành phần tiêu biểu |
|---|---|---|
| SalesInventory.Domain | Thực thể, enum, hằng số nghiệp vụ; không phụ thuộc thư viện nào | Product, StockMovement, SalesOrder, AppRoles |
| SalesInventory.Application | Nghiệp vụ, DTO, validator, interface repository | SalesOrderService, PurchaseOrderService, StockLedger, SalesAssistantService |
| SalesInventory.Infrastructure | EF Core, migration, repository, Identity, PDF/Excel, gọi Claude API | AppDbContext, ProductRepository, AnthropicChatService |
| SalesInventory.API | Controller, middleware, xác thực, cấu hình | SalesOrdersController, GlobalExceptionHandlingMiddleware, AuthPolicies |
| SalesInventory.Web | Giao diện Blazor Server | Trang POS, phiếu nhập, dashboard, chat; IApiClient |
^Bảng: Các project trong solution

[[Hình: Sơ đồ phụ thuộc giữa các project | Phụ thuộc project]]

### 2.3. Xác thực và phân quyền

- Đăng nhập bằng ASP.NET Core Identity, phát JWT ký HMAC-SHA256, hạn 60 phút; khóa ký tối thiểu 32 byte đọc từ cấu hình bí mật.
- Chính sách mặc định: mọi endpoint yêu cầu đăng nhập và có một trong ba vai trò, trừ `/api/auth/*` và `/api/health`. Tài khoản tự đăng ký chưa được gán vai trò không truy cập được nghiệp vụ.
- Policy theo nghiệp vụ: `CanManageInventory` (Admin, WarehouseManager), `CanSell` (Admin, SalesStaff), `AdminOnly`; một số thao tác gắn trực tiếp vai trò Admin (sửa sản phẩm, điều chỉnh tồn, hủy chứng từ đã chốt, báo cáo).
- Mỗi yêu cầu kiểm tra tài khoản còn tồn tại và không bị khóa, nên khóa tài khoản có hiệu lực ngay.

| Mã | Khi nào | Ví dụ |
|---|---|---|
| 400 | Dữ liệu đầu vào sai | Số lượng 0, giá bán nhỏ hơn giá nhập |
| 401 | Chưa đăng nhập, sai mật khẩu, tài khoản bị khóa | Token hết hạn |
| 403 | Đúng người nhưng sai quyền | Nhân viên bán hàng tạo sản phẩm |
| 404 | Không tìm thấy | Nhà cung cấp không tồn tại |
| 409 | Vi phạm nghiệp vụ | Bán vượt tồn, SKU trùng, duyệt phiếu hai lần |
| 429 | Vượt giới hạn tần suất | Hỏi trợ lý quá 10 lần/phút |
| 503 | Dịch vụ ngoài chưa sẵn sàng | Chưa cấu hình khóa API trợ lý AI |
^Bảng: Mã trạng thái HTTP và ý nghĩa

### 2.4. Sổ kho và giao dịch

Thành phần `StockLedger` là nơi duy nhất được thay đổi tồn kho. Phương thức `RecordAsync` kiểm tra dấu số lượng theo loại biến động, bắt buộc lý do với điều chỉnh, từ chối nếu tồn sau biến động âm, tính lại giá vốn khi nhập theo công thức:

`Giá vốn mới = (Tồn cũ × Giá vốn cũ + SL nhập × Đơn giá nhập) / (Tồn cũ + SL nhập)`

sau đó cập nhật `StockQuantity` và thêm dòng `StockMovement` với `QuantityAfter`. Các nghiệp vụ nhập, bán, hủy đều mở giao dịch tường minh, ghi toàn bộ rồi xác nhận một lần; lỗi ở bất kỳ bước nào làm hoàn tác tất cả.

| Nghiệp vụ | MovementType | Dấu | ReferenceType | Reason |
|---|---|---|---|---|
| Duyệt phiếu nhập | Import | + | PurchaseOrder | – |
| Bán hàng | Sale | − | SalesOrder | – |
| Hủy phiếu nhập đã duyệt | Adjustment | − | PurchaseOrder | CancelImport |
| Hủy đơn bán | Adjustment | + | SalesOrder | CancelSale |
| Tồn đầu kỳ | Adjustment | + | StockCount | OpeningBalance |
| Điều chỉnh thủ công | Adjustment | ± | StockCount | Lý do Admin nhập |
^Bảng: Các loại biến động kho

### 2.5. Trợ lý AI

| Tool | Tham số | Dữ liệu trả về | Ràng buộc quyền |
|---|---|---|---|
| get_stock | query: SKU hoặc tên | SKU, tên, tồn, đơn vị, trạng thái | Mọi vai trò |
| get_price | query: SKU hoặc tên | Giá bán (không có giá nhập, giá vốn) | Mọi vai trò |
| get_order_status | order_code | Mã, trạng thái, tổng tiền, ngày (không có thông tin khách) | Admin: mọi đơn; SalesStaff: đơn của mình; WarehouseManager: không |
^Bảng: Các tool của trợ lý AI

- Luật của trợ lý nằm trong tham số `system`, tách khỏi nội dung người dùng; câu hỏi và tài liệu được bọc trong thẻ đánh dấu là dữ liệu không đáng tin, ký tự `<`, `>` của người dùng bị thay thế để không đóng được thẻ.
- Mô hình chọn theo tầng trong cấu hình (câu ngắn dùng tầng nhỏ, mặc định tầng trung bình); bảng tầng → mã mô hình chỉ khai báo ở một chỗ.
- Kiểm soát chi phí: câu hỏi tối đa 2.000 ký tự, giới hạn token đầu ra, tối đa 5 vòng tool, gửi kèm tối đa 10 tin lịch sử, 10 câu/phút mỗi người, ghi nhật ký token.

### 2.6. Nhật ký và giám sát

- Serilog ghi một dòng có cấu trúc cho mỗi yêu cầu (phương thức, đường dẫn, mã trạng thái, thời gian xử lý, mã người dùng) ra console và tệp JSON xoay vòng theo ngày, giữ 14 ngày.
- Lỗi nghiệp vụ (4xx) ghi mức Warning; lỗi hệ thống (5xx) ghi mức Error kèm traceId để đối chiếu với phản hồi gửi người dùng.

## 3. Thiết kế Apis

Địa chỉ gốc khi chạy cục bộ: `https://localhost:7030`. Mọi API (trừ xác thực và kiểm tra sức khỏe) yêu cầu header `Authorization: Bearer <JWT>`.

### 3.1. Xác thực và tài khoản

- POST /api/auth/register: Đăng ký tài khoản (chưa có vai trò cho tới khi Admin gán).
- POST /api/auth/login: Đăng nhập bằng email và mật khẩu, trả về JWT và thời điểm hết hạn.
- GET /api/admin/users: Lấy danh sách tài khoản kèm vai trò và trạng thái khóa (Admin).
- POST /api/admin/users: Tạo tài khoản nhân viên với mật khẩu tạm và vai trò (Admin).
- PUT /api/admin/users/{id}/roles: Đặt lại vai trò cho tài khoản (Admin).
- POST /api/admin/users/{id}/lock: Khóa tài khoản (Admin).
- POST /api/admin/users/{id}/unlock: Mở khóa tài khoản (Admin).
- POST /api/admin/users/{id}/reset-password: Đặt lại mật khẩu (Admin).
- GET /api/health: Kiểm tra hệ thống đang hoạt động (không cần đăng nhập).

### 3.2. Danh mục và sản phẩm

- GET /api/categories: Lấy danh sách danh mục.
- GET /api/categories/{id}: Lấy chi tiết danh mục.
- POST /api/categories, PUT /api/categories/{id}, DELETE /api/categories/{id}: Thêm, sửa, xóa danh mục (Admin; không xóa được danh mục còn sản phẩm).
- GET /api/products: Tìm kiếm sản phẩm theo từ khóa, danh mục, khoảng giá, sắp xếp theo tên/giá/tồn, phân trang.
- GET /api/products/{id}: Lấy chi tiết sản phẩm.
- POST /api/products, PUT /api/products/{id}, DELETE /api/products/{id}: Thêm, sửa, xóa sản phẩm (Admin).
- GET /api/products/{id}/pricing: Lấy giá nhập và giá vốn (Admin).
- GET /api/products/low-stock: Danh sách sản phẩm dưới ngưỡng tồn, sắp theo mức thiếu.
- POST /api/products/{id}/image: Tải ảnh sản phẩm (Admin; JPG/PNG/WEBP, tối đa 2 MB).
- POST /api/products/{id}/stock: Điều chỉnh tồn kho có lý do (Admin).

### 3.3. Nhà cung cấp và phiếu nhập

- GET /api/suppliers, GET /api/suppliers/{id}: Danh sách và chi tiết nhà cung cấp.
- POST /api/suppliers, PUT /api/suppliers/{id}: Thêm, sửa nhà cung cấp (Admin, WarehouseManager).
- DELETE /api/suppliers/{id}: Xóa nhà cung cấp chưa có phiếu nhập (Admin).
- GET /api/purchase-orders, GET /api/purchase-orders/{id}: Danh sách và chi tiết phiếu nhập.
- POST /api/purchase-orders: Lập phiếu nhập Nháp.
- PUT /api/purchase-orders/{id}: Sửa phiếu Nháp.
- POST /api/purchase-orders/{id}/approve: Duyệt phiếu, cộng tồn, cập nhật giá vốn.
- POST /api/purchase-orders/{id}/cancel: Hủy phiếu (phiếu đã duyệt chỉ Admin).

### 3.4. Khách hàng và đơn bán

- GET /api/customers: Danh sách khách hàng có tìm kiếm theo tên/số điện thoại và phân trang.
- GET /api/customers/{id}: Chi tiết khách hàng.
- POST /api/customers, PUT /api/customers/{id}: Thêm, sửa khách hàng (Admin, SalesStaff).
- DELETE /api/customers/{id}: Xóa khách hàng chưa có đơn bán (Admin).
- GET /api/sales-orders: Danh sách đơn bán (SalesStaff chỉ thấy đơn của mình).
- GET /api/sales-orders/{id}: Chi tiết đơn bán.
- POST /api/sales-orders: Tạo đơn bán, trừ tồn, trả về cảnh báo tồn thấp.
- GET /api/sales-orders/{id}/invoice-pdf: Tải hóa đơn PDF.
- POST /api/sales-orders/{id}/cancel: Hủy đơn bán có lý do (Admin).

### 3.5. Báo cáo

- GET /api/dashboard/summary: Doanh thu, số đơn, giá trị tồn kho, số sản phẩm sắp hết trong khoảng thời gian.
- GET /api/reports/revenue: Doanh thu theo tháng.
- GET /api/reports/revenue/daily: Doanh thu theo ngày.
- GET /api/reports/revenue/excel: Xuất báo cáo doanh thu theo ngày ra Excel.

### 3.6. Trợ lý AI

- POST /api/assistant/ask: Hỏi và nhận câu trả lời đầy đủ.
- POST /api/chat/stream: Hỏi và nhận câu trả lời dạng Server-Sent Events (sự kiện start, delta, done, error).
- GET /api/chat: Danh sách hội thoại của người dùng.
- GET /api/chat/{conversationId}: Lịch sử tin nhắn của một hội thoại.
- POST /api/assistant/ingest: Nạp lại tài liệu chính sách vào cơ sở tri thức (Admin).

## 4. Thiết kế giao diện

### 4.1. Giao diện chung

Giao diện gồm thanh menu bên trái hiển thị theo vai trò, thanh tiêu đề hiển thị người dùng đang đăng nhập và nút đăng xuất. Thông báo kết quả thao tác hiển thị dạng toast ở góc phải; các thao tác quan trọng (xóa, chốt đơn, duyệt, hủy) đều có hộp thoại xác nhận.

[[Hình: Giao diện chức năng đăng nhập | ảnh chụp ứng dụng]]

[[Hình: Giao diện trang tổng quan và menu theo vai trò | ảnh chụp ứng dụng]]

### 4.2. Giao diện quản lý sản phẩm và kho

[[Hình: Giao diện danh sách sản phẩm (tìm kiếm, lọc, sắp xếp, phân trang) | ảnh chụp ứng dụng]]

[[Hình: Giao diện thêm và sửa sản phẩm | ảnh chụp ứng dụng]]

[[Hình: Giao diện lập phiếu nhập | ảnh chụp ứng dụng]]

[[Hình: Giao diện danh sách phiếu nhập, duyệt và hủy phiếu | ảnh chụp ứng dụng]]

[[Hình: Giao diện danh sách nhà cung cấp | ảnh chụp ứng dụng]]

### 4.3. Giao diện bán hàng

[[Hình: Giao diện quầy bán hàng (POS) | ảnh chụp ứng dụng]]

[[Hình: Giao diện xác nhận chốt đơn và thông báo tạo đơn | ảnh chụp ứng dụng]]

[[Hình: Giao diện danh sách đơn bán | ảnh chụp ứng dụng]]

[[Hình: Giao diện danh sách khách hàng | ảnh chụp ứng dụng]]

[[Hình: Hóa đơn bán hàng PDF | ảnh chụp ứng dụng]]

### 4.4. Giao diện báo cáo và trợ lý AI

[[Hình: Giao diện bảng chỉ số KPI | ảnh chụp ứng dụng]]

[[Hình: Giao diện biểu đồ doanh thu theo tháng | ảnh chụp ứng dụng]]

[[Hình: Giao diện trợ lý AI | ảnh chụp ứng dụng]]

[[Hình: Giao diện tài liệu API Swagger | ảnh chụp ứng dụng]]

<!-- include: BaoCao_DATN_ChiTiet_P4.md -->
