# Mã Mermaid cho các sơ đồ trong báo cáo

Mỗi sơ đồ ứng với một trang trong `Usecase.drawio`. Tên trang ở cột "Trang draw.io" đúng bằng tên mà `thesis2docx.js` in trong ô chèn hình của báo cáo.

**Cách đưa vào draw.io:** thêm trang (nút **+**) → *Sắp xếp → Chèn → Mermaid...* → dán mã (chọn chế độ "Biểu đồ" để ra hình sửa được) → *Chèn* → nhấp đúp tên trang để đổi tên cho đúng cột "Trang draw.io".

Mọi sơ đồ bám theo mã nguồn hiện tại (tên lớp, phương thức, endpoint, mã lỗi), không vẽ chức năng chưa có.

## Bảng tra nguồn của 20 sơ đồ

| # | Trang draw.io | Mã Mermaid ở |
|---|---|---|
| 1 | usecase | `docs/UseCases.md` (sơ đồ đầu file) |
| 2 | sơ đồ ngữ cảnh | `docs/SRS.md` (mục sơ đồ ngữ cảnh) |
| 3 | Kiến trúc (theo code) | `docs/architecture.md` |
| 4 | Phụ thuộc project | `docs/solution-structure.md` |
| 5 | ERD (theo code) | `docs/BaoCao/Chuong3_ThietKe.md` mục 3.2 |
| 6 | ERD-tổng quan | `docs/database-design.md` |
| 7 | Tuần tự - Bán hàng | `docs/BaoCao/Chuong3_ThietKe.md` mục 3.3 |
| 8 | Tuần tự - Đăng nhập | [mục 1](#1-tuần-tự---đăng-nhập) |
| 9 | Tuần tự - Duyệt phiếu nhập | [mục 2](#2-tuần-tự---duyệt-phiếu-nhập) |
| 10 | Tuần tự - Hủy đơn bán | [mục 3](#3-tuần-tự---hủy-đơn-bán) |
| 11 | Tuần tự - Trợ lý AI | [mục 4](#4-tuần-tự---trợ-lý-ai) |
| 12 | Hoạt động - Đăng nhập | [mục 5](#5-hoạt-động---đăng-nhập) |
| 13 | Hoạt động - Nhập kho | [mục 6](#6-hoạt-động---nhập-kho) |
| 14 | Hoạt động - Bán hàng | [mục 7](#7-hoạt-động---bán-hàng) |
| 15 | Hoạt động - Hủy đơn bán | [mục 8](#8-hoạt-động---hủy-đơn-bán) |
| 16 | Hoạt động - Trợ lý AI | [mục 9](#9-hoạt-động---trợ-lý-ai) |
| 17 | Trạng thái chứng từ | [mục 10](#10-trạng-thái-chứng-từ) |
| 18 | Lớp - Thực thể | [mục 11](#11-lớp---thực-thể) |
| 19 | Lớp - Nghiệp vụ kho và bán hàng | [mục 12](#12-lớp---nghiệp-vụ-kho-và-bán-hàng) |
| 20 | Lớp - Trợ lý AI | [mục 13](#13-lớp---trợ-lý-ai) |

---

## 1. Tuần tự - Đăng nhập

```mermaid
sequenceDiagram
    autonumber
    actor U as Người dùng
    participant W as Blazor (Login.razor)
    participant API as AuthController
    participant S as AuthService
    participant UM as UserManager (Identity)
    participant T as TokenService
    participant TS as TokenStore

    U->>W: Nhập email, mật khẩu
    W->>API: POST /api/auth/login
    API->>S: LoginAsync(dto)
    S->>UM: FindByEmailAsync(email)
    alt Không có tài khoản
        S-->>API: UnauthorizedException
        API-->>W: 401 "Email hoặc mật khẩu không đúng"
    else Có tài khoản
        S->>UM: IsLockedOutAsync(user)
        alt Đang bị khóa
            API-->>W: 401 "Tài khoản tạm khóa đến ..."
        else Chưa khóa
            S->>UM: CheckPasswordAsync(user, password)
            alt Sai mật khẩu
                S->>UM: AccessFailedAsync(user) (sai 5 lần thì khóa 15 phút)
                API-->>W: 401
            else Đúng mật khẩu
                S->>UM: ResetAccessFailedCountAsync, GetRolesAsync
                S->>T: CreateToken(userId, email, roles)
                T-->>S: JWT (60 phút)
                S-->>API: LoginResultDto
                API-->>W: 200 { token, expiresAt }
                W->>TS: SetAsync(token) (ProtectedSessionStorage)
                W-->>U: Vào trang tổng quan, menu theo vai trò trong JWT
            end
        end
    end
```

## 2. Tuần tự - Duyệt phiếu nhập

```mermaid
sequenceDiagram
    autonumber
    actor K as Quản lý kho / Admin
    participant W as Blazor
    participant API as PurchaseOrdersController
    participant S as PurchaseOrderService
    participant L as StockLedger
    participant DB as SQL Server

    K->>W: Lập phiếu (nhà cung cấp, sản phẩm, SL, giá nhập)
    W->>API: POST /api/purchase-orders
    API->>S: CreateAsync(dto)
    S->>DB: Lưu phiếu Draft, mã PN-yyyyMMdd-xxxx
    API-->>W: 201 (chưa cộng tồn)

    K->>W: Bấm "Duyệt"
    W->>API: POST /api/purchase-orders/{id}/approve
    API->>S: ApproveAsync(id)
    S->>DB: BEGIN TRANSACTION
    S->>DB: Đọc phiếu + dòng + sản phẩm
    alt Phiếu không ở trạng thái Draft
        S->>DB: ROLLBACK
        API-->>W: 409 Conflict
    else Draft
        loop Mỗi dòng phiếu
            S->>L: RecordAsync(Import, +SL, unitCost)
            L->>L: Tính lại AverageCost, StockQuantity += SL
            L->>DB: Thêm StockMovement (QuantityAfter)
        end
        S->>S: Status = Approved, ApprovedAt, ApprovedBy
        S->>DB: SaveChanges + COMMIT
        API-->>W: 200 PurchaseOrderDto
    end
```

## 3. Tuần tự - Hủy đơn bán

```mermaid
sequenceDiagram
    autonumber
    actor A as Admin
    participant W as Blazor
    participant API as SalesOrdersController
    participant S as SalesOrderService
    participant L as StockLedger
    participant DB as SQL Server

    A->>W: Chọn đơn, nhập lý do hủy
    W->>API: POST /api/sales-orders/{id}/cancel { reason }
    Note over API: [Authorize(Roles = Admin)], vai trò khác nhận 403
    API->>S: CancelAsync(id, dto)
    S->>DB: BEGIN TRANSACTION
    S->>DB: Đọc đơn + dòng
    alt Không tìm thấy
        API-->>W: 404
    else Đơn không ở trạng thái Completed
        S->>DB: ROLLBACK
        API-->>W: 409 Conflict
    else Completed
        S->>DB: Đọc các sản phẩm của đơn (1 truy vấn)
        loop Mỗi dòng đơn
            S->>L: RecordAsync(Adjustment, +SL, Reason = CancelSale)
            L->>DB: StockQuantity += SL, thêm StockMovement
        end
        S->>S: Status = Cancelled, CancelledAt, CancelReason
        S->>DB: SaveChanges + COMMIT
        API-->>W: 200 SalesOrderDto
    end
```

## 4. Tuần tự - Trợ lý AI

```mermaid
sequenceDiagram
    autonumber
    actor U as Nhân viên
    participant W as ChatBox.razor
    participant API as AssistantController
    participant S as SalesAssistantService
    participant R as RagRetriever
    participant LLM as AnthropicChatService (Claude API)
    participant T as AssistantToolExecutor
    participant DB as SQL Server

    U->>W: Nhập câu hỏi
    W->>API: POST /api/chat/stream (rate limit)
    API->>S: StreamAsync(caller, conversationId, message)
    S->>S: Validate (độ dài, rỗng)
    S->>DB: Tải/tạo hội thoại, lấy lịch sử
    S->>DB: Lưu tin nhắn người dùng (trước khi gọi LLM)
    API-->>W: SSE event "start"
    S->>R: SearchAsync(question, topK)
    R->>DB: Đọc KnowledgeChunks, so độ tương đồng
    R-->>S: Đoạn tài liệu liên quan
    loop Tối đa MaxToolRounds vòng
        S->>LLM: StreamAsync(system prompt + tài liệu + câu hỏi, danh sách tool)
        LLM-->>S: Text delta
        S-->>API: AssistantDelta
        API-->>W: SSE "delta" (hiện dần)
        alt stop_reason = tool_use
            S->>T: ExecuteAsync(get_stock / get_price / get_order_status, caller)
            T->>DB: Truy vấn (kiểm quyền, không trả giá vốn)
            T-->>S: tool_result
        else end_turn / refusal / max_tokens
            S->>S: Kết thúc vòng lặp
        end
    end
    S->>DB: Lưu câu trả lời + số token
    API-->>W: SSE "done" { conversationId, sources }
    W-->>U: Câu trả lời kèm nguồn tài liệu
```

## 5. Hoạt động - Đăng nhập

```mermaid
flowchart TD
    Start([Bắt đầu]) --> A[Nhập email và mật khẩu]
    A --> B{Dữ liệu hợp lệ?}
    B -- Không --> E400[Báo lỗi 400 cạnh trường nhập] --> A
    B -- Có --> C{Tìm thấy tài khoản?}
    C -- Không --> E401[Báo 'Email hoặc mật khẩu không đúng'] --> A
    C -- Có --> D{Tài khoản đang bị khóa?}
    D -- Có --> L[Báo thời điểm mở khóa hoặc đã bị vô hiệu hóa] --> End([Kết thúc])
    D -- Không --> F{Mật khẩu đúng?}
    F -- Không --> G[Tăng số lần sai]
    G --> H{Sai đủ 5 lần?}
    H -- Có --> K[Khóa tài khoản 15 phút] --> L
    H -- Không --> E401
    F -- Có --> I[Đặt lại số lần sai, lấy vai trò]
    I --> J[Phát JWT 60 phút, lưu token vào phiên]
    J --> M[Hiển thị trang tổng quan và menu theo vai trò] --> End
```

## 6. Hoạt động - Nhập kho

```mermaid
flowchart TD
    Start([Bắt đầu]) --> A[Quản lý kho chọn nhà cung cấp, thêm dòng sản phẩm, SL, giá nhập]
    A --> B{Dữ liệu hợp lệ?}
    B -- Không --> E400[Báo lỗi 400] --> A
    B -- Có --> C[Lưu phiếu trạng thái Nháp, sinh mã PN-yyyyMMdd-xxxx]
    C --> D{Thao tác tiếp theo}
    D -- Sửa --> A
    D -- Hủy phiếu nháp --> X[Trạng thái Đã hủy, không đổi tồn] --> End([Kết thúc])
    D -- Duyệt --> F[Mở transaction]
    F --> G{Phiếu còn ở trạng thái Nháp?}
    G -- Không --> E409[Rollback, báo 409] --> End
    G -- Có --> H[Với mỗi dòng: cộng tồn, tính lại giá vốn bình quân, ghi StockMovement Import]
    H --> I[Trạng thái Đã duyệt, ghi người và thời điểm duyệt]
    I --> J[Commit transaction] --> End
```

## 7. Hoạt động - Bán hàng

```mermaid
flowchart TD
    Start([Bắt đầu]) --> A[Nhân viên chọn khách hàng hoặc Khách lẻ]
    A --> B[Thêm sản phẩm và số lượng vào giỏ]
    B --> C[Nhập giảm giá, bấm Thanh toán]
    C --> D[Gộp các dòng trùng sản phẩm]
    D --> E{Sản phẩm tồn tại và đang kinh doanh?}
    E -- Không --> E404[Báo 404 / 409] --> B
    E -- Có --> F{Đủ tồn cho MỌI dòng?}
    F -- Không --> E409[Báo 409 kèm danh sách dòng thiếu hàng] --> B
    F -- Có --> G[Tính tiền ở máy chủ: Subtotal, giảm giá, Total]
    G --> H{Giảm giá lớn hơn tiền hàng?}
    H -- Có --> E400[Báo 400] --> C
    H -- Không --> I[Mở transaction, lưu đơn mã HD-yyyyMMdd-xxxx]
    I --> J[Với mỗi dòng: trừ tồn, ghi StockMovement Sale]
    J --> K{Lưu thành công?}
    K -- Xung đột đồng thời / trùng mã --> R[Rollback, báo 409 'vui lòng thử lại'] --> C
    K -- Có --> L[Commit]
    L --> M{Tồn sau bán không lớn hơn ReorderLevel?}
    M -- Có --> N[Kèm cảnh báo tồn thấp]
    M -- Không --> O[Hiển thị đơn vừa tạo, in hóa đơn PDF]
    N --> O --> End([Kết thúc])
```

## 8. Hoạt động - Hủy đơn bán

```mermaid
flowchart TD
    Start([Bắt đầu]) --> A{Người dùng là Admin?}
    A -- Không --> E403[Báo 403] --> End([Kết thúc])
    A -- Có --> B[Chọn đơn bán, nhập lý do hủy]
    B --> C{Lý do hợp lệ?}
    C -- Không --> E400[Báo 400] --> B
    C -- Có --> D[Mở transaction, đọc đơn]
    D --> E{Tìm thấy đơn?}
    E -- Không --> E404[Báo 404] --> End
    E -- Có --> F{Đơn đang Hoàn tất?}
    F -- Không --> E409[Rollback, báo 409] --> End
    F -- Có --> G[Với mỗi dòng: cộng lại tồn, ghi StockMovement Adjustment, lý do CancelSale]
    G --> H[Trạng thái Đã hủy, lưu người hủy, thời điểm, lý do]
    H --> I[Commit] --> End
```

## 9. Hoạt động - Trợ lý AI

```mermaid
flowchart TD
    Start([Bắt đầu]) --> A[Nhân viên nhập câu hỏi]
    A --> B{Vượt giới hạn tần suất?}
    B -- Có --> E429[Báo 429] --> End([Kết thúc])
    B -- Không --> C{Câu hỏi hợp lệ về độ dài?}
    C -- Không --> E400[Báo 400] --> A
    C -- Có --> D[Tải hoặc tạo hội thoại, lưu câu hỏi]
    D --> E[Tìm đoạn tài liệu liên quan bằng RAG]
    E --> F[Gửi system prompt, tài liệu, câu hỏi và danh sách tool tới Claude]
    F --> G[Hiển thị dần phần trả lời qua SSE]
    G --> H{Mô hình yêu cầu gọi tool?}
    H -- Có --> I[Máy chủ chạy tool get_stock / get_price / get_order_status theo quyền]
    I --> J{Còn trong số vòng tối đa?}
    J -- Có --> F
    J -- Không --> K[Thêm ghi chú 'cần quá nhiều bước tra cứu']
    H -- Không --> L[Kết thúc câu trả lời, hoặc từ chối / cắt ngắn]
    K --> M[Lưu câu trả lời và số token]
    L --> M
    M --> N[Gửi sự kiện done kèm nguồn tài liệu] --> End
```

## 10. Trạng thái chứng từ

```mermaid
stateDiagram-v2
    state "Phiếu nhập" as PN {
        [*] --> Draft : Lập phiếu (POST /purchase-orders)
        Draft --> Draft : Sửa phiếu
        Draft --> Approved : Duyệt / cộng tồn, ghi Import
        Draft --> Cancelled : Hủy / không đổi tồn
        Approved --> Cancelled : Admin hủy / Adjustment CancelImport
        Cancelled --> [*]
    }
    state "Đơn bán" as DB {
        [*] --> Completed : Thanh toán / trừ tồn, ghi Sale
        Completed --> CancelledSale : Admin hủy / Adjustment CancelSale
        CancelledSale --> [*]
    }
```

Ghi chú: trên hình, đổi nhãn trạng thái `CancelledSale` thành `Cancelled`. Mermaid không cho hai trạng thái trùng tên trong cùng sơ đồ nên tạm đặt tên khác.

## 11. Lớp - Thực thể

```mermaid
classDiagram
    class Category {
        +int Id
        +string Name
        +string? Description
    }
    class Product {
        +int Id
        +string Sku
        +string Name
        +string Unit
        +bool IsActive
        +string? ImageUrl
        +decimal PurchasePrice
        +decimal SalePrice
        +decimal AverageCost
        +int StockQuantity
        +int ReorderLevel
        +int CategoryId
    }
    class Supplier {
        +int Id
        +string Code
        +string Name
        +string Phone
        +bool IsActive
    }
    class Customer {
        +int Id
        +string FullName
        +string Phone
        +string? Email
    }
    class PurchaseOrder {
        +int Id
        +string Code
        +PurchaseOrderStatus Status
        +decimal TotalAmount
        +DateTime? ApprovedAt
        +DateTime? CancelledAt
    }
    class PurchaseOrderItem {
        +int Id
        +int Quantity
        +decimal UnitCost
        +decimal LineTotal
    }
    class SalesOrder {
        +int Id
        +string Code
        +SalesOrderStatus Status
        +decimal Subtotal
        +decimal DiscountAmount
        +decimal TotalAmount
        +string? CancelReason
    }
    class SalesOrderItem {
        +int Id
        +string ProductName
        +int Quantity
        +decimal UnitPrice
        +decimal LineTotal
        +decimal? UnitCost
    }
    class StockMovement {
        +int Id
        +StockMovementType MovementType
        +int Quantity
        +int QuantityAfter
        +string ReferenceType
        +int? ReferenceId
        +string? Reason
        +DateTime CreatedAtUtc
    }
    class StockMovementType {
        <<enumeration>>
        Import
        Sale
        Adjustment
    }
    Category "1" --> "0..*" Product
    Supplier "1" --> "0..*" PurchaseOrder
    PurchaseOrder "1" *-- "1..*" PurchaseOrderItem
    PurchaseOrderItem "0..*" --> "1" Product
    Customer "0..1" --> "0..*" SalesOrder
    SalesOrder "1" *-- "1..*" SalesOrderItem
    SalesOrderItem "0..*" --> "1" Product
    Product "1" --> "0..*" StockMovement
    StockMovement ..> StockMovementType
```

## 12. Lớp - Nghiệp vụ kho và bán hàng

```mermaid
classDiagram
    class PurchaseOrdersController {
        +Create(dto)
        +Update(id, dto)
        +Approve(id)
        +Cancel(id)
    }
    class SalesOrdersController {
        +Create(dto)
        +GetById(id)
        +InvoicePdf(id)
        +Cancel(id, dto)
    }
    class PurchaseOrderService {
        +CreateAsync(dto)
        +UpdateAsync(id, dto)
        +ApproveAsync(id)
        +CancelAsync(id, isAdmin)
    }
    class SalesOrderService {
        +CreateAsync(dto) CreateSalesOrderResultDto
        +GetByIdAsync(id, isAdmin)
        +CancelAsync(id, dto)
        -NextCodeAsync(now) string
    }
    class IStockLedger {
        <<interface>>
        +RecordAsync(product, type, quantity, referenceType, referenceId, reason, unitCost) StockMovement
    }
    class StockLedger {
        +RecordAsync(...) StockMovement
    }
    class IUnitOfWork {
        <<interface>>
        +SaveChangesAsync()
        +BeginTransactionAsync() ITransaction
    }
    class IRepository~T~ {
        <<interface>>
        +GetByIdAsync(id)
        +ListAsync(predicate)
        +AddAsync(entity)
    }
    class BusinessRuleException
    class InsufficientStockException {
        +Shortages
    }
    PurchaseOrdersController --> PurchaseOrderService
    SalesOrdersController --> SalesOrderService
    PurchaseOrderService --> IStockLedger
    SalesOrderService --> IStockLedger
    PurchaseOrderService --> IUnitOfWork
    SalesOrderService --> IUnitOfWork
    SalesOrderService --> IRepository~T~
    StockLedger ..|> IStockLedger
    StockLedger --> IRepository~T~
    InsufficientStockException --|> BusinessRuleException
    SalesOrderService ..> InsufficientStockException : ném khi thiếu hàng (409)
    StockLedger ..> BusinessRuleException : ném khi tồn âm (409)
```

## 13. Lớp - Trợ lý AI

```mermaid
classDiagram
    class AssistantController {
        +Ask(request)
        +Stream(request)
        +History(conversationId)
        +Ingest()
    }
    class IChatService {
        <<interface>>
        +StreamAsync(caller, conversationId, message) IAsyncEnumerable~AssistantEvent~
        +AskAsync(caller, request) AskResponseDto
        +GetHistoryAsync(userId, conversationId)
    }
    class SalesAssistantService {
        +SystemPrompt
        -RunToolsAsync(content, caller)
        -LoadOrCreateConversationAsync(...)
    }
    class ILlmClient {
        <<interface>>
        +StreamAsync(request, useRefusalFallback) IAsyncEnumerable~LlmEvent~
    }
    class AnthropicChatService
    class AssistantToolExecutor {
        +ExecuteAsync(name, input, caller)
        -ProductLookup(query, includeStock)
        -OrderStatus(code, caller)
    }
    class RagRetriever {
        +SearchAsync(query, topK)
    }
    class DocumentIngestionService {
        +IngestFolderAsync(folder)
    }
    class IEmbeddingService {
        <<interface>>
        +EmbedAsync(text) float[]
    }
    class LocalHashEmbeddingService
    class VoyageEmbeddingService
    class ChatConversation {
        +int Id
        +string UserId
        +string Title
    }
    class ChatMessage {
        +string Role
        +string Content
        +int? InputTokens
        +int? OutputTokens
    }
    class KnowledgeChunk {
        +string SourceTitle
        +string Content
        +byte[] Embedding
    }
    AssistantController --> IChatService
    SalesAssistantService ..|> IChatService
    SalesAssistantService --> ILlmClient
    SalesAssistantService --> AssistantToolExecutor
    SalesAssistantService --> RagRetriever
    AnthropicChatService ..|> ILlmClient
    RagRetriever --> IEmbeddingService
    DocumentIngestionService --> IEmbeddingService
    LocalHashEmbeddingService ..|> IEmbeddingService
    VoyageEmbeddingService ..|> IEmbeddingService
    ChatConversation "1" *-- "0..*" ChatMessage
    RagRetriever ..> KnowledgeChunk
    DocumentIngestionService ..> KnowledgeChunk
```
