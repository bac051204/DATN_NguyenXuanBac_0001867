# Rà soát bảo mật (Bài 56)

Phạm vi: toàn bộ solution (Web API, Blazor, EF Core, SQL Server). Ngày rà soát: 23/11/2026. Mức độ: Critical / High / Medium / Low.

## 1. Kết quả

| Mã | Mức | Hạng mục | Phát hiện | Vị trí | Xử lý | Trạng thái |
|---|---|---|---|---|---|---|
| S-01 | **High** | Phân quyền | Ai cũng tự đăng ký được (`POST /api/auth/register`); tài khoản mới không có vai trò nhưng vẫn qua `[Authorize]` (chỉ yêu cầu đăng nhập) → đọc được sản phẩm/danh mục và gọi trợ lý AI (tốn chi phí API). | `API/Auth/AuthPolicies.cs` | `DefaultPolicy` và `FallbackPolicy` yêu cầu có **một trong 3 vai trò**. Test `SelfRegisteredUserWithoutRole_Gets403...`. | Đã sửa |
| S-02 | Medium | Xác thực | Không giới hạn tần suất `login`/`register`: khóa tài khoản sau 5 lần sai chỉ chặn dò một tài khoản, không chặn dò mật khẩu trên nhiều tài khoản. | `AuthController` | Rate limit theo IP (`RateLimiting:AuthPermitLimit`, mặc định 20/phút) → 429. Test `Login_TooManyRequests...`. | Đã sửa |
| S-03 | Medium | Phụ thuộc | Project test kéo theo `SQLitePCLRaw.lib.e_sqlite3 2.1.6`, `System.Net.Http 4.3.0`, `System.Text.RegularExpressions 4.3.0` (lỗ hổng High đã công bố). | `tests/*.csproj` | Ghim `SQLitePCLRaw.bundle_e_sqlite3 2.1.14`, `System.Net.Http 4.3.4`, `System.Text.RegularExpressions 4.3.1`. `dotnet list package --vulnerable` sạch. | Đã sửa |
| S-04 | Medium | Phụ thuộc | AutoMapper 13.0.1 có lỗ hổng DoS (đệ quy không giới hạn). | Application | Dùng AutoMapper 15.1.4 (bản vá). | Đã sửa (Bài 29) |
| S-05 | Low | Header | Thiếu header chống MIME sniffing / clickjacking. | Pipeline | `SecurityHeadersMiddleware`: `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`. | Đã sửa |
| S-06 | Low | Cấu hình | HSTS chưa bật; CORS chưa cấu hình rõ. | `Program.cs` | `UseHsts()` ở môi trường khác Development; CORS đóng mặc định, chỉ mở theo `Cors:AllowedOrigins`, không dùng `AllowAnyOrigin`. | Đã sửa |
| S-07 | Low | Cấu hình | `AllowedHosts: "*"`. | `appsettings.json` | Khi deploy đặt biến môi trường `AllowedHosts=<tên miền thật>`. | Ghi nhận (Bài 58) |
| S-08 | Low | Token | JWT không thu hồi được trước hạn (60 phút) khi đăng xuất; chưa có refresh token (FR-01/06). | Auth | Tài khoản bị khóa đã bị từ chối ngay ở request kế tiếp (`OnTokenValidated`). Refresh token nằm ngoài phạm vi bài. | Ghi nhận |

## 2. Hạng mục đã kiểm và đạt

| Hạng mục | Kết quả kiểm |
|---|---|
| SQL Injection | Không có `FromSqlRaw` / `ExecuteSqlRaw` / nối chuỗi SQL ngoài migration (`grep` toàn `src`). Mọi truy vấn là LINQ, EF tham số hóa. Sắp xếp theo danh sách trắng (`ProductRepository.SearchAsync`). |
| Endpoint ẩn danh | Chỉ `GET /api/health` và `/api/auth/*` có `[AllowAnonymous]`. Swagger chỉ bật ở Development. |
| Endpoint quản trị | `/api/admin/users`, `/api/assistant/ingest`, báo cáo, điều chỉnh tồn, giá vốn: chỉ Admin (có test 401/403). |
| Lộ dữ liệu | Không DTO nào chứa `PasswordHash`; `ProductDto` không có giá nhập/giá vốn (FR-15); tool AI không trả giá vốn hay thông tin khách (có test). |
| Secret | Connection string, `Jwt:Key`, `SeedAdmin:*`, `Anthropic:ApiKey` chỉ ở user-secrets / biến môi trường; không có trong file commit. API key AI chỉ nằm trong header gửi đi, không log, không vào prompt. |
| Xử lý lỗi | `GlobalExceptionHandlingMiddleware`: ProblemDetails thống nhất; stack trace chỉ ở Development; lỗi 5xx trả thông điệp chung. |
| Upload | Kiểm MIME, đuôi file, ≤ 2 MB **và** chữ ký byte đầu file; tên file là GUID; xóa file chỉ trong `wwwroot/uploads`. |
| Logging | Serilog: không log body, mật khẩu, token; request log không có query string; log file trong `logs/` đã bị `.gitignore`. |
| Prompt injection | Luật trong tham số `system`; câu hỏi và tài liệu RAG bọc thẻ "dữ liệu không đáng tin", ký tự `<` `>` của người dùng được thay thế; quyền do server kiểm. |

## 3. Cách kiểm lại

```powershell
dotnet list package --vulnerable --include-transitive
dotnet test
```
Tìm SQL thô: `grep -rnE "FromSqlRaw|ExecuteSqlRaw" src --include=*.cs | grep -v Migrations` (kết quả mong đợi: rỗng).
