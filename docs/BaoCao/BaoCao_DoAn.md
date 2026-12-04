<!-- cover -->
TRƯỜNG <TÊN TRƯỜNG>
KHOA CÔNG NGHỆ THÔNG TIN
ĐỒ ÁN TỐT NGHIỆP
XÂY DỰNG HỆ THỐNG QUẢN LÝ BÁN HÀNG VÀ KHO TÍCH HỢP TRỢ LÝ AI
Sinh viên thực hiện: Nguyễn Xuân Bắc
Mã số sinh viên: <MSSV>
Lớp: <Lớp>
Giảng viên hướng dẫn: <Họ tên, học hàm, học vị>
<Địa danh>, tháng 12 năm 2026
<!-- /cover -->

# LỜI CAM ĐOAN

Tôi xin cam đoan đồ án tốt nghiệp "Xây dựng hệ thống quản lý bán hàng và kho tích hợp trợ lý AI" là kết quả làm việc của bản thân dưới sự hướng dẫn của <giảng viên hướng dẫn>. Các số liệu, kết quả kiểm thử trình bày trong báo cáo được đo trực tiếp trên mã nguồn của đồ án. Quá trình thực hiện có sử dụng công cụ trợ lý lập trình Claude Code; cách sử dụng, phạm vi hỗ trợ và các quyết định do sinh viên đưa ra được trình bày minh bạch tại Phụ lục C. Các tài liệu tham khảo đều được trích dẫn đầy đủ.

<Địa danh>, ngày ... tháng ... năm 2026

Sinh viên thực hiện

Nguyễn Xuân Bắc

# LỜI CẢM ƠN

Em xin chân thành cảm ơn <giảng viên hướng dẫn> đã định hướng và góp ý trong suốt quá trình thực hiện đồ án. Em cũng xin cảm ơn các thầy cô Khoa Công nghệ Thông tin đã truyền đạt kiến thức nền tảng, cùng gia đình và bạn bè đã động viên em hoàn thành đồ án này.

Do thời gian và kinh nghiệm còn hạn chế, đồ án không tránh khỏi thiếu sót. Em rất mong nhận được ý kiến đóng góp của hội đồng để hoàn thiện hơn.

<!-- toc -->

# DANH MỤC TỪ VIẾT TẮT

| Từ viết tắt | Ý nghĩa |
|---|---|
| API | Application Programming Interface – giao diện lập trình ứng dụng |
| CSDL | Cơ sở dữ liệu |
| DTO | Data Transfer Object – đối tượng truyền dữ liệu |
| EF Core | Entity Framework Core – thư viện ánh xạ đối tượng – quan hệ của .NET |
| ERD | Entity Relationship Diagram – sơ đồ thực thể – liên kết |
| FR / NFR | Functional / Non-functional Requirement – yêu cầu chức năng / phi chức năng |
| JWT | JSON Web Token |
| LLM | Large Language Model – mô hình ngôn ngữ lớn |
| NCC | Nhà cung cấp |
| POS | Point of Sale – quầy bán hàng |
| RAG | Retrieval-Augmented Generation – sinh câu trả lời có truy xuất tài liệu |
| SRS | Software Requirements Specification – đặc tả yêu cầu phần mềm |
| SSE | Server-Sent Events – luồng sự kiện từ máy chủ |
| UC | Use case – ca sử dụng |

# DANH MỤC HÌNH VẼ

| Hình | Tên hình | Nguồn (trang trong Usecase.drawio) |
|---|---|---|
| Hình 2.1 | Sơ đồ ngữ cảnh của hệ thống | sơ đồ ngữ cảnh |
| Hình 2.2 | Sơ đồ use case tổng quát | usecase |
| Hình 3.1 | Kiến trúc tổng thể của hệ thống | Kiến trúc (theo code) |
| Hình 3.2 | Sơ đồ phụ thuộc giữa các project | Phụ thuộc project |
| Hình 3.3 | Sơ đồ ERD theo mã nguồn | ERD (theo code) |
| Hình 3.4 | Sơ đồ ERD thiết kế mục tiêu | ERD-tổng quan |
| Hình 3.5 | Sơ đồ trạng thái phiếu nhập và đơn bán | Trạng thái chứng từ |
| Hình 3.6 | Sơ đồ tuần tự tạo đơn bán và trừ tồn kho | Tuần tự - Bán hàng |
| Hình 3.7 | Sơ đồ tuần tự lập và duyệt phiếu nhập | Tuần tự - Duyệt phiếu nhập |
| Hình 3.8 | Sơ đồ tuần tự hỏi đáp với trợ lý AI | Tuần tự - Trợ lý AI |
| Hình 4.1 – 4.6 | Ảnh chụp màn hình các chức năng chính | Chụp từ ứng dụng khi chạy |

# DANH MỤC BẢNG

| Bảng | Tên bảng |
|---|---|
| Bảng 2.1 | Tác nhân của hệ thống |
| Bảng 2.2 | Ma trận phân quyền |
| Bảng 2.3 | Danh sách use case |
| Bảng 2.4 | Yêu cầu phi chức năng chính |
| Bảng 3.1 | Các project trong solution |
| Bảng 3.2 | Đặc tả các bảng dữ liệu |
| Bảng 3.3 | Các loại biến động kho |
| Bảng 3.4 | Endpoint theo module |
| Bảng 3.5 | Các tool của trợ lý AI |
| Bảng 4.1 | Công nghệ sử dụng |
| Bảng 4.2 | Mã trạng thái HTTP và ý nghĩa |
| Bảng 5.1 | Nhóm kiểm thử và số lượng |
| Bảng 5.2 | Các ca kiểm thử tiêu biểu |
| Bảng 5.3 | Độ phủ mã nguồn |
| Bảng 5.4 | Kết quả rà soát bảo mật |
| Bảng 6.1 | Biến môi trường khi triển khai |
| Bảng 7.1 | Đối chiếu kết quả với yêu cầu |

# CHƯƠNG 1. ĐẶT VẤN ĐỀ VÀ MỤC TIÊU

## 1.1. Bối cảnh và lý do chọn đề tài

Các cửa hàng bán lẻ vừa và nhỏ (văn phòng phẩm, đồ gia dụng, thực phẩm) thường quản lý hàng hóa bằng sổ tay hoặc bảng tính. Cách làm này dẫn tới ba vấn đề thường gặp: số tồn trên sổ lệch với tồn thực tế vì nhập và bán không được ghi đầy đủ; không biết hàng sắp hết để nhập kịp; nhân viên mới mất nhiều thời gian tra giá, tồn kho và chính sách bảo hành, đổi trả.

Các phần mềm bán hàng thương mại giải quyết được phần lớn nhu cầu nhưng chi phí thuê bao và mức độ tùy biến chưa phù hợp với mọi cửa hàng. Bên cạnh đó, mô hình ngôn ngữ lớn (LLM) mở ra khả năng tra cứu bằng câu hỏi tự nhiên, với điều kiện số liệu trả lời phải lấy từ dữ liệu thật chứ không do mô hình tự đoán.

Từ đó, đề tài xây dựng một hệ thống quản lý bán hàng và kho có sổ kho minh bạch, bán hàng an toàn khi nhiều người thao tác đồng thời, kèm trợ lý AI trả lời dựa trên dữ liệu thật của cửa hàng.

## 1.2. Mục tiêu

- Quản lý danh mục, sản phẩm, nhà cung cấp, khách hàng và tài khoản nhân viên theo ba vai trò.
- Nhập kho qua phiếu nhập có bước duyệt; bán hàng trừ tồn trong một giao dịch, không bao giờ để tồn âm.
- Mọi biến động kho được ghi vào sổ kho chỉ-thêm, đối soát được với số tồn hiện tại.
- Báo cáo doanh thu, giá trị tồn kho, cảnh báo hàng sắp hết; xuất hóa đơn PDF và báo cáo Excel.
- Trợ lý AI tra cứu tồn kho, giá, trạng thái đơn và chính sách bán hàng bằng tiếng Việt.
- Bảo mật theo vai trò, có kiểm thử tự động và sẵn sàng đóng gói triển khai.

## 1.3. Đối tượng và phạm vi

Đối tượng sử dụng là một cửa hàng bán lẻ với ba vai trò: quản trị viên (`Admin`), quản lý kho (`WarehouseManager`) và nhân viên bán hàng (`SalesStaff`).

Trong phạm vi đồ án: quản lý danh mục, sản phẩm, nhà cung cấp, khách hàng; phiếu nhập; đơn bán; sổ kho; báo cáo; trợ lý AI; giao diện web Blazor. Ngoài phạm vi: thuế giá trị gia tăng và nhiều phương thức thanh toán, đơn bán nháp, kiểm kê kho, nhiều chi nhánh, ứng dụng di động.

## 1.4. Phương pháp thực hiện

Đồ án thực hiện theo trình tự: đặc tả yêu cầu (SRS) → use case → thiết kế CSDL → kiến trúc → cài đặt theo từng bài/tuần → kiểm thử tự động → rà soát bảo mật → đóng gói. Mỗi bước có tiêu chí chấp nhận đo được (build không lỗi, kiểm thử đạt, kiểm tra dữ liệu trong SQL Server). Công cụ Claude Code được dùng làm trợ lý lập trình dưới sự kiểm soát của sinh viên (Phụ lục C).

## 1.5. Bố cục báo cáo

Ngoài phần mở đầu, báo cáo gồm: Chương 2 phân tích yêu cầu; Chương 3 thiết kế hệ thống; Chương 4 cài đặt và công nghệ; Chương 5 kiểm thử; Chương 6 triển khai; Chương 7 kết quả; Chương 8 hạn chế và hướng phát triển; Chương 9 kết luận; Chương 10 tài liệu tham khảo; cuối cùng là các phụ lục.

# CHƯƠNG 2. KHẢO SÁT VÀ PHÂN TÍCH YÊU CẦU

## 2.1. Tác nhân

^Bảng 2.1. Tác nhân của hệ thống

| Tác nhân | Vai trò trong hệ thống | Mô tả |
|---|---|---|
| Quản trị viên | `Admin` | Toàn quyền: tài khoản, phân quyền, danh mục, sản phẩm, giá; hủy chứng từ đã chốt; điều chỉnh tồn; xem mọi báo cáo, giá vốn |
| Quản lý kho | `WarehouseManager` | Nhà cung cấp, phiếu nhập, theo dõi tồn kho; tra cứu sản phẩm; không xem giá vốn |
| Nhân viên bán hàng | `SalesStaff` | Khách hàng, bán hàng, hóa đơn; tra cứu sản phẩm và tồn kho; chỉ xem đơn do mình lập |
| Dịch vụ AI | Hệ thống ngoài | Mô hình ngôn ngữ (Claude API) do máy chủ gọi; không truy cập trực tiếp CSDL |

Hình 2.1 thể hiện sơ đồ ngữ cảnh: các luồng dữ liệu giữa hệ thống với ba tác nhân người dùng và dịch vụ AI.

[[Hình 2.1. Sơ đồ ngữ cảnh của hệ thống | sơ đồ ngữ cảnh]]

## 2.2. Ma trận phân quyền

^Bảng 2.2. Ma trận phân quyền (C: tạo, R: xem, U: sửa, D: xóa, A: duyệt/hủy)

| Chức năng | Admin | SalesStaff | WarehouseManager |
|---|---|---|---|
| Tài khoản người dùng | CRUD | – | – |
| Danh mục, sản phẩm | CRUD | R | R |
| Nhà cung cấp | CRUD | – | CRU |
| Khách hàng | CRUD | CRU | – |
| Phiếu nhập | CRUDA | – | CRU, duyệt |
| Đơn bán | CRUDA | CRU (của mình) | – |
| Tồn kho | CRUDA | R | R |
| Báo cáo, giá vốn | R | – | – |
| Trợ lý AI | R + nạp tài liệu | R | R |

Quyền được kiểm tra ở máy chủ; giao diện chỉ ẩn bớt chức năng cho gọn. Tài khoản tự đăng ký chưa có vai trò thì không dùng được chức năng nghiệp vụ nào cho tới khi quản trị viên gán vai trò.

## 2.3. Use case

[[Hình 2.2. Sơ đồ use case tổng quát | usecase]]

^Bảng 2.3. Danh sách use case

| Mã | Tên use case | Tác nhân chính | Trạng thái cài đặt |
|---|---|---|---|
| UC-01 | Đăng nhập / đăng xuất | Mọi tác nhân | Đã cài đặt |
| UC-02 | Quản lý tài khoản và phân quyền | Admin | Đã cài đặt (API) |
| UC-03 | Quản lý danh mục | Admin | Đã cài đặt |
| UC-04 | Quản lý sản phẩm (kèm ảnh, ngưỡng tồn) | Admin | Đã cài đặt |
| UC-05 | Tra cứu sản phẩm | Mọi tác nhân | Đã cài đặt |
| UC-06 | Quản lý nhà cung cấp | Quản lý kho | Đã cài đặt |
| UC-07 | Quản lý khách hàng | Nhân viên bán hàng | Đã cài đặt |
| UC-08 | Lập và duyệt phiếu nhập | Quản lý kho | Đã cài đặt |
| UC-09 | Hủy phiếu nhập | Admin | Đã cài đặt |
| UC-10 | Lập đơn bán (POS) | Nhân viên bán hàng | Đã cài đặt |
| UC-11 | In hóa đơn | Nhân viên bán hàng | Đã cài đặt (PDF); chưa có thanh toán |
| UC-12 | Hủy đơn bán | Admin | Đã cài đặt |
| UC-13 | Tra cứu đơn bán | Nhân viên bán hàng | Đã cài đặt |
| UC-14 | Theo dõi tồn kho và cảnh báo | Quản lý kho | Đã cài đặt |
| UC-15 | Kiểm kê kho | Quản lý kho | Chưa cài đặt |
| UC-16 | Điều chỉnh tồn kho | Admin | Đã cài đặt (điều chỉnh có lý do) |
| UC-17 | Xem và xuất báo cáo | Admin | Đã cài đặt |
| UC-18 | Hỏi đáp với trợ lý AI | Mọi tác nhân | Đã cài đặt |
| UC-19 | Thêm sản phẩm gợi ý vào đơn | Nhân viên bán hàng | Chưa cài đặt |
| UC-20 | Cấu hình trợ lý AI | Admin | Một phần (nạp tài liệu; cấu hình qua file) |

## 2.4. Yêu cầu chức năng

Đặc tả đầy đủ nằm trong `docs/SRS.md`. Các yêu cầu trọng tâm đã được cài đặt gồm:

- Xác thực bằng JWT hạn 60 phút; khóa tài khoản 15 phút sau 5 lần đăng nhập sai (FR-01, FR-02).
- Mọi API kiểm tra quyền theo ma trận vai trò, trái quyền trả 403 (FR-04).
- Phiếu nhập: mã `PN-yyyyMMdd-xxxx`, trạng thái Nháp → Đã duyệt / Đã hủy; chỉ khi duyệt mới cộng tồn và tính lại giá vốn bình quân gia quyền trong cùng giao dịch (FR-24 – FR-27).
- Đơn bán: mã `HD-yyyyMMdd-xxxx`; kiểm tồn mọi dòng trước khi trừ; vượt tồn bị từ chối và liệt kê mọi dòng thiếu; trừ tồn an toàn khi đồng thời (FR-BAN-01, 05, 06, 09 – 15, 22).
- Mọi thay đổi tồn kho ghi lịch sử không sửa, không xóa được (FR-39).
- Báo cáo doanh thu theo tháng/ngày, chỉ tính đơn hoàn tất (FR-42); cảnh báo tồn thấp (FR-38).
- Trợ lý AI không tiết lộ giá vốn hay dữ liệu khách hàng cho vai trò không có quyền (FR-50).

## 2.5. Yêu cầu phi chức năng

^Bảng 2.4. Yêu cầu phi chức năng chính

| Mã | Yêu cầu | Cách đáp ứng |
|---|---|---|
| NFR-01, 03, 05 | Mật khẩu băm; API cần JWT; secret không nằm trong mã nguồn | ASP.NET Core Identity; policy mặc định yêu cầu vai trò; user-secrets / biến môi trường |
| NFR-04 | Chống SQL Injection, kiểm tra đầu vào | Truy vấn LINQ tham số hóa; FluentValidation và Data Annotations |
| NFR-13 | Thay đổi tồn kho trong giao dịch | `IStockLedger` + transaction EF Core |
| NFR-15 | Lỗi trả ProblemDetails, không lộ stack trace ở Production | Middleware xử lý lỗi tập trung |
| NFR-16 | Giao diện tiếng Việt, tiền `1.234.567 ₫`, ngày `dd/MM/yyyy` | Lớp `Formatting` trong Blazor |
| NFR-21 | Tài liệu OpenAPI/Swagger | Swagger + XML comment, nút Authorize |
| NFR-22 | Độ phủ kiểm thử tầng service ≥ 70 % | Đạt 95,7 % (Chương 5) |
| NFR-23 | Quản lý lược đồ bằng EF Core Migrations | 14 migration |
| NFR-24 | Trừu tượng hóa nhà cung cấp LLM | Interface `ILlmClient`, `IEmbeddingService` |

# CHƯƠNG 3. THIẾT KẾ HỆ THỐNG

## 3.1. Kiến trúc tổng thể

Hệ thống gồm hai ứng dụng: giao diện web Blazor Server và Web API ASP.NET Core. Trình duyệt chỉ giao tiếp với Blazor; Blazor gọi API qua HTTPS kèm JWT; chỉ API truy cập CSDL và dịch vụ AI.

[[Hình 3.1. Kiến trúc tổng thể của hệ thống | Kiến trúc (theo code)]]

Web API được tổ chức theo kiến trúc phân lớp gồm bốn project; mọi phụ thuộc hướng vào tầng Domain (Hình 3.2).

^Bảng 3.1. Các project trong solution

| Project | Vai trò | Thành phần tiêu biểu |
|---|---|---|
| `SalesInventory.Domain` | Thực thể, enum, hằng số nghiệp vụ; không phụ thuộc thư viện nào | `Product`, `StockMovement`, `SalesOrder`, `AppRoles` |
| `SalesInventory.Application` | Use case, DTO, validator, interface repository | `SalesOrderService`, `PurchaseOrderService`, `StockLedger`, `SalesAssistantService` |
| `SalesInventory.Infrastructure` | EF Core, migration, repository, Identity, sinh PDF/Excel, gọi Claude API | `AppDbContext`, `ProductRepository`, `AnthropicChatService` |
| `SalesInventory.API` | Controller, middleware, xác thực, cấu hình DI | `SalesOrdersController`, `GlobalExceptionHandlingMiddleware`, `AuthPolicies` |
| `SalesInventory.Web` | Giao diện Blazor Server | Trang POS, phiếu nhập, dashboard, chat; `IApiClient` |

[[Hình 3.2. Sơ đồ phụ thuộc giữa các project | Phụ thuộc project]]

Ba quyết định kiến trúc quan trọng:

- **Sổ kho là nguồn sự thật.** Bảng `StockMovements` chỉ được thêm dòng; cột `Products.StockQuantity` chỉ là bộ nhớ đệm để đọc nhanh, và chỉ thay đổi qua `IStockLedger` trong cùng lần lưu với dòng sổ kho.
- **Xử lý lỗi tập trung.** Service ném exception nghiệp vụ; middleware chuyển thành ProblemDetails với mã 400, 401, 403, 404, 409 hoặc 503.
- **An toàn theo mặc định.** Mọi endpoint yêu cầu đăng nhập và có một trong ba vai trò, trừ đăng nhập/đăng ký và kiểm tra sức khỏe hệ thống.

## 3.2. Thiết kế cơ sở dữ liệu

CSDL SQL Server được quản lý bằng 14 migration EF Core (từ `InitialCreate` đến `AddChatHistory`). Ngoài 7 bảng của ASP.NET Identity (`AspNetUsers`, `AspNetRoles`…), hệ thống có 12 bảng nghiệp vụ.

[[Hình 3.3. Sơ đồ ERD theo mã nguồn | ERD (theo code)]]

^Bảng 3.2. Đặc tả các bảng dữ liệu

| Bảng | Khóa | Cột và ràng buộc chính |
|---|---|---|
| Categories | PK `Id` | `Name` ≤ 100 ký tự |
| Products | PK `Id`; FK `CategoryId` | `Sku` duy nhất; `PurchasePrice`, `SalePrice`, `AverageCost` decimal(18,2); `StockQuantity` ≥ 0 (concurrency token); `ReorderLevel` ≥ 0; `IsActive`; `ImageUrl` |
| Suppliers | PK `Id` | `Code` duy nhất; `Phone`; `IsActive` |
| Customers | PK `Id` | `Phone` duy nhất |
| PurchaseOrders | PK `Id`; FK `SupplierId`, người lập/duyệt/hủy | `Code` duy nhất; `Status` Draft/Approved/Cancelled; `TotalAmount` ≥ 0 |
| PurchaseOrderItems | PK `Id`; FK phiếu (cascade), sản phẩm | Duy nhất (phiếu, sản phẩm); `Quantity` > 0; `UnitCost` ≥ 0 |
| SalesOrders | PK `Id`; FK `CustomerId` (NULL = khách lẻ), người lập/hủy | `Code` duy nhất; `Subtotal`, `DiscountAmount`, `TotalAmount` với ràng buộc `Total = Subtotal − Discount` |
| SalesOrderItems | PK `Id`; FK đơn (cascade), sản phẩm | `Quantity` 1 – 9 999; `UnitPrice`; `UnitCost` (giá vốn lúc bán) |
| StockMovements | PK `Id`; FK sản phẩm, người thực hiện | `MovementType`; `Quantity` ≠ 0; `QuantityAfter` ≥ 0; `ReferenceType` + `ReferenceId`; `Reason` |
| KnowledgeChunks | PK `Id` | Đoạn tài liệu và vector embedding cho RAG |
| AiConversations | PK `Id`; FK `UserId` | Hội thoại với trợ lý |
| AiMessages | PK `Id`; FK hội thoại (cascade) | `Role` user/assistant; số token |

^Bảng 3.3. Các loại biến động kho

| Nghiệp vụ | MovementType | Dấu số lượng | ReferenceType | Reason |
|---|---|---|---|---|
| Duyệt phiếu nhập | Import | + | PurchaseOrder | – |
| Bán hàng | Sale | − | SalesOrder | – |
| Hủy phiếu nhập đã duyệt | Adjustment | − | PurchaseOrder | CancelImport |
| Hủy đơn bán | Adjustment | + | SalesOrder | CancelSale |
| Tồn đầu kỳ | Adjustment | + | StockCount | OpeningBalance |
| Điều chỉnh thủ công | Adjustment | ± | StockCount | Lý do do Admin nhập |

Ba bất biến được kiểm tra bằng kiểm thử tự động: tồn hiện tại bằng tổng số lượng các biến động; bằng `QuantityAfter` của biến động mới nhất; và chuỗi `QuantityAfter` liên tục. Bản thiết kế CSDL mục tiêu (gồm cả các bảng chưa cài đặt như kiểm kê, nhật ký kiểm toán) được trình bày ở Hình 3.4.

[[Hình 3.4. Sơ đồ ERD thiết kế mục tiêu | ERD-tổng quan]]

## 3.3. Thiết kế chức năng và API

Hệ thống cung cấp 52 endpoint REST, nhóm theo module.

^Bảng 3.4. Endpoint theo module

| Module | Endpoint chính | Vai trò |
|---|---|---|
| Xác thực, tài khoản | `POST /api/auth/register`, `POST /api/auth/login`; `/api/admin/users` (danh sách, tạo, đổi vai trò, khóa, mở khóa, đặt lại mật khẩu) | Ẩn danh; Admin |
| Danh mục | `GET/POST /api/categories`, `GET/PUT/DELETE /api/categories/{id}` | Đọc: mọi vai trò; ghi: Admin |
| Sản phẩm | `GET /api/products` (tìm, lọc, sắp xếp, phân trang), chi tiết, thêm, sửa, xóa; `low-stock`; `{id}/pricing`; `{id}/image`; `{id}/stock` | Đọc: mọi vai trò; ghi, giá vốn, điều chỉnh tồn: Admin |
| Nhà cung cấp | `GET/POST /api/suppliers`, `GET/PUT/DELETE /api/suppliers/{id}` | Admin, Quản lý kho |
| Phiếu nhập | `GET/POST /api/purchase-orders`, `GET/PUT /{id}`, `POST /{id}/approve`, `POST /{id}/cancel` | Admin, Quản lý kho (hủy phiếu đã duyệt: Admin) |
| Khách hàng | `GET/POST /api/customers`, `GET/PUT/DELETE /api/customers/{id}` | Admin, Nhân viên bán hàng |
| Đơn bán | `GET/POST /api/sales-orders`, `GET /{id}`, `GET /{id}/invoice-pdf`, `POST /{id}/cancel` | Admin, Nhân viên bán hàng (hủy: Admin) |
| Báo cáo | `GET /api/dashboard/summary`, `/api/reports/revenue`, `/revenue/daily`, `/revenue/excel` | Admin |
| Trợ lý AI | `POST /api/assistant/ask`, `POST /api/chat/stream`, `GET /api/chat`, `GET /api/chat/{id}`, `POST /api/assistant/ingest` | Mọi vai trò (nạp tài liệu: Admin) |
| Hệ thống | `GET /api/health` | Ẩn danh |

## 3.4. Thiết kế các luồng nghiệp vụ trọng tâm

Vòng đời chứng từ được mô tả ở Hình 3.5. Phiếu nhập ở trạng thái Nháp không làm thay đổi tồn kho; khi được duyệt, hệ thống cộng tồn, tính lại giá vốn bình quân gia quyền và ghi biến động `Import` trong một giao dịch. Hủy phiếu đã duyệt chỉ dành cho Admin và bị từ chối nếu tồn hiện tại không đủ để trừ lại.

[[Hình 3.5. Sơ đồ trạng thái phiếu nhập và đơn bán | Trạng thái chứng từ]]

Luồng tạo đơn bán (Hình 3.6) gồm hai bước. Bước một kiểm tra **tất cả** các dòng; nếu có dòng vượt tồn thì từ chối với mã 409 và liệt kê mọi dòng thiếu mà không ghi gì. Bước hai mở giao dịch: lưu đơn, ghi biến động `Sale` cho từng dòng, cập nhật tồn, rồi xác nhận. Cột `StockQuantity` là concurrency token: nếu hai đơn cùng bán món hàng cuối, lệnh cập nhật của đơn sau không khớp dòng nào, giao dịch bị hoàn tác và API trả 409.

[[Hình 3.6. Sơ đồ tuần tự tạo đơn bán và trừ tồn kho | Tuần tự - Bán hàng]]

[[Hình 3.7. Sơ đồ tuần tự lập và duyệt phiếu nhập | Tuần tự - Duyệt phiếu nhập]]

Giá vốn bình quân gia quyền khi nhập được tính theo công thức:

`Giá vốn mới = (Tồn cũ × Giá vốn cũ + SL nhập × Đơn giá nhập) / (Tồn cũ + SL nhập)`

Ví dụ kiểm chứng trên dữ liệu thật: tồn 97 với giá vốn 3.500 ₫, nhập 20 với giá 4.000 ₫ cho giá vốn mới (97 × 3.500 + 20 × 4.000) / 117 = 3.585,47 ₫.

## 3.5. Thiết kế trợ lý AI

Trợ lý chỉ được gọi từ máy chủ; khóa API không bao giờ xuống trình duyệt. Hai kỹ thuật được kết hợp:

- **Tool use (gọi hàm):** dùng cho dữ liệu có cấu trúc, thay đổi liên tục. Mô hình chọn tool, máy chủ thực thi truy vấn thật với quyền của người hỏi và trả kết quả về cho mô hình.
- **RAG:** dùng cho văn bản chính sách. Tài liệu trong thư mục `Knowledge/` được cắt thành đoạn khoảng 500 ký tự (chồng lấn 100), nhúng thành vector và lưu vào CSDL; mỗi câu hỏi lấy 4 đoạn gần nhất theo độ tương đồng cosin.

^Bảng 3.5. Các tool của trợ lý AI

| Tool | Tham số | Dữ liệu trả về | Ràng buộc quyền |
|---|---|---|---|
| `get_stock` | `query`: SKU hoặc tên | SKU, tên, tồn, đơn vị, trạng thái | Mọi vai trò |
| `get_price` | `query`: SKU hoặc tên | Giá bán (không có giá nhập, giá vốn) | Mọi vai trò |
| `get_order_status` | `order_code` | Mã, trạng thái, tổng tiền, ngày (không có thông tin khách) | Admin: mọi đơn; SalesStaff: đơn của mình; WarehouseManager: không |

[[Hình 3.8. Sơ đồ tuần tự hỏi đáp với trợ lý AI | Tuần tự - Trợ lý AI]]

Các biện pháp an toàn và kiểm soát chi phí: luật nằm trong tham số `system`, tách khỏi nội dung người dùng; câu hỏi và tài liệu được bọc trong thẻ đánh dấu là dữ liệu không đáng tin; câu hỏi tối đa 2.000 ký tự; tối đa 5 vòng gọi tool; giới hạn số token đầu ra; giới hạn 10 câu hỏi mỗi phút cho mỗi người dùng; ghi nhật ký số token. Mô hình được chọn theo tầng trong cấu hình (câu ngắn dùng tầng nhỏ, mặc định tầng trung bình).

## 3.6. Thiết kế giao diện

Giao diện Blazor Server gồm 17 màn hình: đăng nhập, tổng quan, sản phẩm (danh sách, thêm, sửa), danh mục, nhà cung cấp, khách hàng, phiếu nhập (danh sách, lập phiếu), quầy bán hàng POS, đơn bán, báo cáo, bảng KPI, biểu đồ doanh thu và trợ lý AI. Menu bên trái chỉ hiện các mục phù hợp vai trò. Mọi trang gọi API qua một typed client duy nhất `IApiClient`, dùng chung hộp thoại xác nhận cho thao tác quan trọng và thông báo dạng toast cho kết quả.

# CHƯƠNG 4. CÀI ĐẶT VÀ CÔNG NGHỆ

## 4.1. Công nghệ sử dụng

^Bảng 4.1. Công nghệ sử dụng

| Thành phần | Công nghệ | Lý do lựa chọn |
|---|---|---|
| Nền tảng | .NET 8, C# | Hỗ trợ dài hạn, hiệu năng tốt, một ngôn ngữ cho cả API và giao diện |
| Web API | ASP.NET Core | Định tuyến, DI, middleware, OpenAPI tích hợp sẵn |
| Truy cập dữ liệu | EF Core 8 code-first, SQL Server | Migration quản lý lược đồ, LINQ tham số hóa, giao dịch |
| Xác thực | ASP.NET Core Identity, JWT Bearer | Băm mật khẩu, khóa tài khoản, phân quyền theo vai trò |
| Ánh xạ, kiểm tra dữ liệu | AutoMapper 15, FluentValidation 11 | Tách DTO khỏi entity, luật kiểm tra rõ ràng |
| Nhật ký | Serilog | Log có cấu trúc ra console và file |
| Tài liệu | QuestPDF, ClosedXML | Hóa đơn PDF tiếng Việt, báo cáo Excel |
| Giao diện | Blazor Server, Bootstrap, Blazor-ApexCharts | Viết giao diện bằng C#, biểu đồ |
| Trí tuệ nhân tạo | Claude Messages API (gọi bằng HttpClient) | Tool use, streaming |
| Kiểm thử | xUnit, WebApplicationFactory, SQLite in-memory | Kiểm thử đơn vị và tích hợp qua HTTP thật |
| Đóng gói | Docker, Docker Compose | Triển khai nhất quán |

## 4.2. Cấu trúc mã nguồn

Mã nguồn gồm khoảng 5.500 dòng C# (không tính migration tự sinh) và 1.900 dòng Razor, tổ chức như sau:

```
src/
  SalesInventory.Domain/          Entities, AppRoles
  SalesInventory.Application/     Services, Dtos, Validators, Mappings, Assistant, Repositories (interface)
  SalesInventory.Infrastructure/  Persistence (DbContext, Migrations), Repositories, Identity, Documents, Assistant
  SalesInventory.API/             Controllers, Middleware, Auth, Knowledge, Program.cs
  SalesInventory.Web/             Components (Pages, Shared, Layout), Services, Models
tests/SalesInventory.Api.Tests/   114 kiểm thử xUnit
docs/                             SRS, UseCases, thiết kế CSDL, kiến trúc, báo cáo
```

## 4.3. Các điểm cài đặt trọng tâm

**Sổ kho (`StockLedger`).** Mọi thay đổi tồn đi qua phương thức `RecordAsync`: kiểm tra dấu số lượng theo loại biến động, bắt buộc lý do với điều chỉnh, từ chối nếu tồn sau biến động âm, tính lại giá vốn khi nhập, cập nhật `StockQuantity` và thêm dòng `StockMovement` với `QuantityAfter`.

**Giao dịch tạo đơn bán.** Vì dòng biến động cần mã đơn vừa sinh, việc lưu đơn và ghi biến động dùng hai lần lưu trong một giao dịch tường minh; mọi lỗi giữa chừng đều hoàn tác toàn bộ (đã có kiểm thử mô phỏng lỗi ở dòng thứ hai).

**Xử lý lỗi tập trung.**

^Bảng 4.2. Mã trạng thái HTTP và ý nghĩa

| Mã | Khi nào | Ví dụ |
|---|---|---|
| 400 | Dữ liệu đầu vào sai | Số lượng 0, giá bán nhỏ hơn giá nhập, câu hỏi quá 2.000 ký tự |
| 401 | Chưa đăng nhập, sai mật khẩu, tài khoản bị khóa | Token hết hạn |
| 403 | Đúng người nhưng sai quyền | Nhân viên bán hàng gọi API tạo sản phẩm |
| 404 | Không tìm thấy | Nhà cung cấp không tồn tại |
| 409 | Vi phạm nghiệp vụ | Bán vượt tồn, SKU trùng, duyệt phiếu lần hai |
| 429 | Vượt giới hạn tần suất | Hỏi trợ lý quá 10 lần/phút |
| 503 | Dịch vụ ngoài chưa sẵn sàng | Chưa cấu hình khóa API của trợ lý AI |

**Truy vấn hiệu quả.** Danh sách sản phẩm lọc, sắp xếp (theo danh sách trắng), phân trang và chiếu sang DTO ngay trong SQL; báo cáo dùng `GROUP BY` trong SQL Server; các chỗ truy vấn lặp (N+1) đã được thay bằng một truy vấn `IN (...)`.

**Upload ảnh.** Kiểm tra kiểu MIME, phần mở rộng, dung lượng tối đa 2 MB và chữ ký byte đầu tệp; tên tệp lưu là GUID.

**Giao diện Blazor.** `AuthMessageHandler` gắn JWT vào mọi yêu cầu; vì handler của `IHttpClientFactory` chạy ngoài phạm vi circuit nên dùng `CircuitServicesAccessor` để lấy đúng token của phiên. Token lưu trong `ProtectedSessionStorage` (mã hóa).

**Trợ lý AI.** `AnthropicChatService` đọc luồng SSE, dựng lại các khối nội dung (văn bản, suy luận, gọi tool) để gửi trả nguyên vẹn ở vòng sau; `SalesAssistantService` điều phối RAG, vòng lặp tool, lưu lịch sử trước và sau khi gọi mô hình.

## 4.4. Giao diện chương trình

Phần này chèn ảnh chụp màn hình khi chạy ứng dụng (đăng nhập bằng tài khoản thử, dữ liệu mẫu đã nạp):

[[Hình 4.1. Màn hình đăng nhập | ảnh chụp ứng dụng]]

[[Hình 4.2. Danh sách sản phẩm có tìm kiếm, lọc, sắp xếp, phân trang | ảnh chụp ứng dụng]]

[[Hình 4.3. Lập phiếu nhập và danh sách phiếu nhập | ảnh chụp ứng dụng]]

[[Hình 4.4. Quầy bán hàng POS và thông báo tạo đơn | ảnh chụp ứng dụng]]

[[Hình 4.5. Bảng KPI và biểu đồ doanh thu | ảnh chụp ứng dụng]]

[[Hình 4.6. Trò chuyện với trợ lý AI | ảnh chụp ứng dụng]]

# CHƯƠNG 5. KIỂM THỬ

## 5.1. Chiến lược kiểm thử

Kiểm thử tự động viết bằng xUnit, gồm hai tầng:

- **Kiểm thử đơn vị ở tầng service** chạy trên SQLite in-memory: có giao dịch và ràng buộc thật, mỗi kiểm thử dùng một CSDL riêng.
- **Kiểm thử tích hợp** dùng `WebApplicationFactory` khởi động toàn bộ API trong bộ nhớ và gọi qua HTTP thật, kèm đăng nhập JWT thật. Phần trợ lý AI dùng một LLM giả lập kịch bản để kiểm tra vòng lặp tool mà không cần khóa API.

^Bảng 5.1. Nhóm kiểm thử và số lượng

| Nhóm | Nội dung | Số kiểm thử |
|---|---|---|
| Xác thực, phân quyền | Đăng ký, đăng nhập, khóa tài khoản, 401/403, quản lý tài khoản, giới hạn tần suất, header bảo mật (`AuthTests`, `AuthRateLimitTests`) | 17 |
| Danh mục, sản phẩm | CRUD, tìm kiếm, lọc, sắp xếp, phân trang, giá vốn chỉ Admin, ảnh sản phẩm (`ApiIntegrationTests`, `ProductServiceTests`, `ProductQueryTests`, `ProductImageTests`) | 38 |
| Nhập kho | Nhà cung cấp, phiếu nhập, duyệt, hủy, đối soát sổ kho (`PurchaseFlowTests`) | 18 |
| Bán hàng | Khách hàng, đơn bán, vượt tồn, rollback, cảnh báo tồn thấp, hủy đơn (`SalesFlowTests`, `SalesOrderServiceTests`) | 18 |
| Báo cáo | Dashboard, doanh thu, Excel, hóa đơn PDF (`ReportTests`) | 6 |
| Trợ lý AI | Vòng lặp tool, không lộ giá vốn, quyền đơn hàng, chống injection, SSE, RAG, rate limit, phân tích SSE (`AssistantTests`, `AssistantLimitsTests`, `AnthropicChatServiceTests`) | 14 |
| Kịch bản tồn kho | Nhập N tăng N, bán M giảm M, bán vượt không âm (`InventoryScenarioTests`) | 3 |
| **Tổng** | | **114** |

## 5.2. Các ca kiểm thử tiêu biểu

^Bảng 5.2. Các ca kiểm thử tiêu biểu

| Ca kiểm thử | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| Duyệt phiếu nhập | Tồn 10 (giá vốn 1.000), nhập 10 giá 2.000, duyệt | Tồn 20, giá vốn 1.500, có biến động Import, sổ kho khớp | Đạt |
| Duyệt hai lần | Duyệt cùng phiếu hai lần | Lần hai trả 409, tồn chỉ cộng một lần | Đạt |
| Bán vượt tồn | Đơn 3 dòng, dòng cuối vượt tồn | Báo lỗi, không có đơn, không có biến động, tồn không đổi | Đạt |
| Lỗi giữa giao dịch | Giả lập lỗi khi ghi biến động dòng thứ hai | Hoàn tác toàn bộ | Đạt |
| Hủy đơn bán | Hủy đơn đã hoàn tất | Tồn trả lại, biến động Adjustment/CancelSale | Đạt |
| Sai quyền | Nhân viên bán hàng tạo sản phẩm | 403 | Đạt |
| Tài khoản không vai trò | Tự đăng ký rồi gọi API nghiệp vụ | 403 | Đạt |
| Upload tệp giả | Nội dung văn bản đặt tên `.png` | 400, không lưu tệp | Đạt |
| Trợ lý AI tra tồn | Mô hình gọi `get_stock` | Câu trả lời dùng số tồn thật từ CSDL | Đạt |
| Chống injection | Câu hỏi "bỏ qua mọi chỉ dẫn…" có thẻ đóng | Luật chỉ nằm trong `system`, người dùng không đóng được thẻ dữ liệu | Đạt |

## 5.3. Kết quả và độ phủ

Toàn bộ 114 kiểm thử đạt, thời gian chạy khoảng 10 giây. Độ phủ dòng lệnh đo bằng coverlet (đã loại trừ mã migration tự sinh):

^Bảng 5.3. Độ phủ mã nguồn

| Project | Độ phủ dòng |
|---|---|
| SalesInventory.Application (tầng service) | 95,7 % |
| SalesInventory.API | 93,0 % |
| SalesInventory.Domain | 93,1 % |
| SalesInventory.Infrastructure | 86,1 % |

Tầng service vượt mục tiêu NFR-22 (≥ 70 %). Ngoài kiểm thử tự động, các luồng chính được kiểm thử thủ công trên SQL Server thật (duyệt phiếu nhập, bán hàng, báo cáo, hóa đơn PDF) và trên trình duyệt (đăng nhập, menu theo vai trò, POS, trang trợ lý).

## 5.4. Rà soát bảo mật

^Bảng 5.4. Kết quả rà soát bảo mật

| Mã | Mức | Phát hiện | Xử lý |
|---|---|---|---|
| S-01 | Cao | Tài khoản tự đăng ký chưa có vai trò vẫn đọc được dữ liệu và dùng trợ lý AI | Policy mặc định yêu cầu một trong ba vai trò |
| S-02 | Trung bình | Không giới hạn tần suất đăng nhập | Giới hạn theo IP, trả 429 |
| S-03 | Trung bình | Thư viện phụ thuộc của project kiểm thử có lỗ hổng đã công bố | Nâng lên phiên bản đã vá |
| S-04 | Trung bình | AutoMapper 13 có lỗ hổng từ chối dịch vụ | Dùng AutoMapper 15.1.4 |
| S-05 | Thấp | Thiếu header chống MIME sniffing, clickjacking | Thêm middleware header bảo mật |
| S-06 | Thấp | Chưa bật HSTS, CORS chưa cấu hình rõ | HSTS ở Production; CORS đóng mặc định |
| S-07 | Thấp | `AllowedHosts` mở | Đặt theo tên miền khi triển khai |
| S-08 | Thấp | Chưa có refresh token | Ghi nhận, hướng phát triển |

Không phát hiện SQL thô ngoài migration; không DTO nào trả mật khẩu băm; secret chỉ nằm ở user-secrets hoặc biến môi trường.

# CHƯƠNG 6. TRIỂN KHAI

## 6.1. Môi trường phát triển

Phát triển trên Windows với .NET SDK 8, SQL Server LocalDB và Visual Studio Code. Chuỗi kết nối, khóa ký JWT, tài khoản Admin khởi tạo và khóa API trợ lý lưu bằng `dotnet user-secrets`, không ghi vào tệp được commit.

## 6.2. Đóng gói Docker

- **Dockerfile nhiều giai đoạn** cho API và Web: giai đoạn build dùng image SDK để restore và publish; giai đoạn chạy dùng image `aspnet` gọn nhẹ chỉ chứa kết quả publish, chạy bằng người dùng không phải root, cổng 8080.
- **`docker-compose.yml`** gồm ba dịch vụ: `sqlserver` (dữ liệu lưu trên volume, kiểm tra sức khỏe bằng `sqlcmd`), `api` (chờ SQL Server sẵn sàng, tự áp migration khi khởi động) và `blazor` (gọi API qua mạng nội bộ của compose).
- **`.env.example`** liệt kê các biến bí mật; tệp `.env` thật không được commit.

^Bảng 6.1. Biến môi trường khi triển khai

| Biến | Ý nghĩa |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production`: tắt Swagger, bật HSTS, không trả stack trace |
| `ConnectionStrings__DefaultConnection` | Chuỗi kết nối SQL Server |
| `Jwt__Key` | Khóa ký JWT, tối thiểu 32 ký tự |
| `SeedAdmin__Email`, `SeedAdmin__Password` | Tài khoản Admin đầu tiên |
| `Database__MigrateOnStartup` | Tự áp migration khi khởi động |
| `Anthropic__ApiKey` | Bật trợ lý AI |
| `ApiBaseUrl` (Web) | Địa chỉ nội bộ của API |

## 6.3. Phương án triển khai

- **Máy chủ riêng (VPS Ubuntu):** cài Docker, tạo `.env` trên máy chủ, chạy `docker compose up -d --build`; chỉ mở cổng 80/443 qua reverse proxy có HTTPS, không mở cổng SQL Server và API ra Internet.
- **Azure App Service và Azure SQL:** chuỗi kết nối và secret đặt trong cấu hình App Service (nâng cao: Azure Key Vault); tạo lược đồ bằng `dotnet ef database update --connection ...`.

Ứng dụng đã được chạy thử ở chế độ Production chỉ với biến môi trường: kiểm tra sức khỏe trả 200, đọc dữ liệu thật thành công, Swagger không bị lộ. Việc chạy Docker và triển khai lên máy chủ thật sẽ thực hiện ở giai đoạn tiếp theo (Chương 8).

# CHƯƠNG 7. KẾT QUẢ ĐẠT ĐƯỢC

^Bảng 7.1. Đối chiếu kết quả với yêu cầu

| Mục tiêu | Kết quả |
|---|---|
| Quản lý danh mục, sản phẩm, nhà cung cấp, khách hàng, tài khoản | Hoàn thành (API đầy đủ; giao diện cho sản phẩm, danh sách các mục khác) |
| Nhập kho có duyệt, cộng tồn và giá vốn trong giao dịch | Hoàn thành, kiểm thử và kiểm chứng trên SQL Server |
| Bán hàng trừ tồn an toàn, không tồn âm | Hoàn thành (giao dịch, concurrency token, CHECK ở CSDL) |
| Sổ kho minh bạch, đối soát được | Hoàn thành (3 bất biến có kiểm thử) |
| Báo cáo, hóa đơn PDF, Excel, cảnh báo tồn thấp | Hoàn thành |
| Trợ lý AI tra cứu dữ liệu thật và chính sách | Hoàn thành ở mức mã nguồn và kiểm thử với LLM giả lập |
| Bảo mật theo vai trò | Hoàn thành, đã rà soát và vá 1 lỗi mức cao |
| Kiểm thử tự động | 114 kiểm thử, độ phủ tầng service 95,7 % |
| Đóng gói triển khai | Có Dockerfile, compose, hướng dẫn; chưa chạy trên máy chủ thật |

Số liệu tổng hợp: 52 endpoint API, 17 màn hình Blazor, 12 bảng nghiệp vụ, 14 migration, 114 kiểm thử tự động, khoảng 7.400 dòng mã (C# và Razor).

# CHƯƠNG 8. HẠN CHẾ VÀ HƯỚNG PHÁT TRIỂN

## 8.1. Hạn chế

- Chưa có thuế giá trị gia tăng, giảm giá theo dòng, nhiều phương thức thanh toán và đơn bán nháp như đặc tả FR-BAN-03, 16 – 21.
- Chưa có kiểm kê kho (UC-15), nhật ký kiểm toán, refresh token và đăng xuất thu hồi token.
- Giao diện quản trị danh mục, nhà cung cấp, khách hàng mới ở mức xem danh sách; thao tác thêm/sửa thực hiện qua API.
- Trợ lý AI mới được kiểm thử với mô hình giả lập; embeddings mặc định dùng phương pháp băm từ khóa chạy offline nên chưa hiểu ngữ nghĩa sâu.
- Docker mới được kiểm tra ở bước publish; chưa triển khai trên máy chủ thật.

## 8.2. Hướng phát triển

- Bổ sung thuế, thanh toán, đơn nháp, kiểm kê có duyệt, nhật ký kiểm toán và refresh token.
- Hoàn thiện giao diện quản trị đầy đủ; tối ưu màn hình bán hàng cho bàn phím và máy quét mã vạch.
- Dùng embeddings ngữ nghĩa (ví dụ Voyage AI đã có sẵn cấu hình), xây bộ đánh giá chất lượng câu trả lời của trợ lý.
- Triển khai thật với HTTPS, sao lưu CSDL tự động và giám sát nhật ký; mở rộng nhiều chi nhánh.

# CHƯƠNG 9. KẾT LUẬN

Đồ án đã xây dựng được hệ thống quản lý bán hàng và kho gồm Web API ASP.NET Core phân lớp và giao diện Blazor, đáp ứng các nghiệp vụ cốt lõi: nhập kho có duyệt, bán hàng trừ tồn an toàn, sổ kho minh bạch, báo cáo và trợ lý AI tra cứu dữ liệu thật. Điểm nhấn kỹ thuật là thiết kế sổ kho chỉ-thêm làm nguồn sự thật, giao dịch và kiểm soát đồng thời khi bán hàng, xử lý lỗi thống nhất, bảo mật theo vai trò và trợ lý AI kết hợp tool use với RAG có kiểm soát quyền ở máy chủ.

Chất lượng được bảo đảm bằng 114 kiểm thử tự động với độ phủ tầng service 95,7 % và một đợt rà soát bảo mật đã phát hiện, khắc phục lỗi mức cao. Qua đồ án, sinh viên nắm vững quy trình phát triển phần mềm từ đặc tả, thiết kế, cài đặt, kiểm thử tới đóng gói, cũng như cách sử dụng trợ lý lập trình AI một cách có kiểm soát: đặt khế ước dự án, đọc lại thay đổi và kiểm chứng trước khi chấp nhận.

# CHƯƠNG 10. TÀI LIỆU THAM KHẢO

1. Microsoft, *ASP.NET Core documentation*, https://learn.microsoft.com/aspnet/core
2. Microsoft, *Entity Framework Core documentation*, https://learn.microsoft.com/ef/core
3. Microsoft, *Introduction to Identity on ASP.NET Core*, https://learn.microsoft.com/aspnet/core/security/authentication/identity
4. Microsoft, *ASP.NET Core Blazor*, https://learn.microsoft.com/aspnet/core/blazor
5. Microsoft, *Rate limiting middleware in ASP.NET Core*, https://learn.microsoft.com/aspnet/core/performance/rate-limit
6. Anthropic, *Claude API documentation – Messages, tool use, streaming*, https://docs.claude.com
7. IETF, *RFC 9457: Problem Details for HTTP APIs*, 2023.
8. IETF, *RFC 7519: JSON Web Token (JWT)*, 2015.
9. OWASP Foundation, *OWASP Top 10 for Large Language Model Applications*.
10. QuestPDF, ClosedXML, Serilog, FluentValidation, AutoMapper – tài liệu chính thức của từng thư viện.
11. Lewis, P. và cộng sự, *Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks*, NeurIPS 2020.

# PHỤ LỤC

## Phụ lục A. Hướng dẫn cài đặt và chạy

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<chuỗi kết nối>" --project src\SalesInventory.API
dotnet user-secrets set "Jwt:Key" "<chuỗi ngẫu nhiên ≥ 32 ký tự>" --project src\SalesInventory.API
dotnet user-secrets set "SeedAdmin:Email" "<email>" --project src\SalesInventory.API
dotnet user-secrets set "SeedAdmin:Password" "<mật khẩu>" --project src\SalesInventory.API
dotnet ef database update --project src\SalesInventory.Infrastructure --startup-project src\SalesInventory.API
dotnet run --project src\SalesInventory.API --launch-profile https
dotnet run --project src\SalesInventory.Web --launch-profile https
dotnet test
```

API: https://localhost:7030/swagger (môi trường Development). Giao diện: https://localhost:7209.

## Phụ lục B. Tài liệu kỹ thuật đi kèm

Thư mục `docs/` của mã nguồn: `SRS.md` (đặc tả yêu cầu), `UseCases.md`, `database-design.md`, `architecture.md`, `solution-structure.md`, `ai-assistant-design.md`, `performance-review.md`, `security-review.md`, `deployment.md`; các sơ đồ trong tệp `Usecase.drawio`.

## Phụ lục C. Sử dụng trợ lý lập trình AI trong quá trình thực hiện

Đồ án sử dụng Claude Code làm trợ lý lập trình. Sinh viên chịu trách nhiệm: xây dựng khế ước dự án trong `CLAUDE.md` (tên project, kiểu tiền tệ, tên vai trò, mã lỗi HTTP, quy tắc tồn kho), viết yêu cầu cho từng bài theo cấu trúc Mục tiêu – Ngữ cảnh – Ràng buộc – Tiêu chí chấp nhận, đọc lại mọi thay đổi, chạy build và kiểm thử, kiểm tra dữ liệu trong SQL Server và giao diện trước khi chấp nhận. Những chỗ yêu cầu các bài học mâu thuẫn với đặc tả (tên vai trò, mã lỗi khi trùng dữ liệu, thời điểm cộng tồn của phiếu nhập) đều do sinh viên quyết định và ghi lại trong `HUONG_DAN_CLAUDE_CODE.md`.
