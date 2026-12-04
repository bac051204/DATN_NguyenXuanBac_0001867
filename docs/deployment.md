# Triển khai (Bài 57 – 58)

## 1. Biến môi trường (production)

`appsettings.json` / `appsettings.Production.json` chỉ chứa giá trị không bí mật. Mọi secret đặt bằng biến môi trường (dấu `__` thay cho `:`):

| Biến | Bắt buộc | Ý nghĩa |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | Có | `Production` (tắt Swagger, bật HSTS, không trả stack trace) |
| `ConnectionStrings__DefaultConnection` | Có | Chuỗi kết nối SQL Server |
| `Jwt__Key` | Có | Chuỗi ngẫu nhiên ≥ 32 ký tự để ký JWT |
| `SeedAdmin__Email`, `SeedAdmin__Password` | Lần đầu | Tạo tài khoản Admin đầu tiên (bỏ đi sau khi đã có Admin) |
| `Database__MigrateOnStartup` | Tùy chọn | `true` = tự áp migration khi khởi động (dùng trong Docker) |
| `Anthropic__ApiKey` | Tùy chọn | Bật trợ lý AI; thiếu thì trợ lý trả 503 thân thiện |
| `AllowedHosts` | Nên đặt | Tên miền thật, ví dụ `banhang.example.vn` |
| `Cors__AllowedOrigins__0` | Tùy chọn | Chỉ khi có client chạy trên trình duyệt gọi thẳng API |
| `ApiBaseUrl` (project Web) | Có | URL nội bộ của API, ví dụ `http://api:8080/` |

Kiểm nhanh không cần Docker (đã chạy thử ngày 23/11/2026, kết quả: health 200, đọc được dữ liệu, Swagger không lộ):

```powershell
$env:ASPNETCORE_ENVIRONMENT="Production"; $env:ASPNETCORE_URLS="http://localhost:5300"
$env:ConnectionStrings__DefaultConnection="<chuỗi kết nối>"; $env:Jwt__Key="<chuỗi ngẫu nhiên>"
dotnet run --project src\SalesInventory.API --no-launch-profile
```

## 2. Docker (Bài 57)

| File | Vai trò |
|---|---|
| `src/SalesInventory.API/Dockerfile` | Multi-stage: `sdk:8.0` restore + publish → `aspnet:8.0` chỉ chứa output publish; chạy bằng user không phải root (`$APP_UID`); cổng 8080; thư mục `uploads` và `logs` cấp quyền ghi cho user đó |
| `src/SalesInventory.Web/Dockerfile` | Tương tự cho Blazor |
| `docker-compose.yml` | `sqlserver` (volume `sqldata`, healthcheck bằng `sqlcmd`), `api` (chờ SQL Server healthy, tự migrate), `blazor` (gọi `http://api:8080/`) |
| `.env.example` | Mẫu biến bí mật; copy thành `.env` (đã nằm trong `.gitignore`) |
| `.dockerignore` | Bỏ `bin/`, `obj/`, `.git/`, `*.user`, secret local, tests, docs (giữ tài liệu `Knowledge/*.md`) |

```bash
cp .env.example .env        # điền giá trị thật
docker compose up --build -d
docker compose ps
docker compose logs api
```
Mở Blazor: `http://localhost:8080`; health API: `http://localhost:8081/api/health`.

> Máy phát triển hiện chưa cài Docker nên các file trên mới được kiểm bằng `dotnet publish -c Release` (bước build trong Dockerfile), chưa chạy `docker build` thật.

## 3. VPS Ubuntu + Docker Compose (Bài 58 – cách 1)

1. Cài Docker Engine + Compose plugin theo tài liệu chính thức của Docker cho Ubuntu.
2. Đưa mã nguồn lên server: `git clone <repo>` (khuyên dùng) hoặc `scp -r` thư mục dự án (không kèm `bin/`, `obj/`, `.env`).
3. Tạo `.env` **trên server** (`cp .env.example .env`, `chmod 600 .env`), điền mật khẩu SA, `JWT_KEY`, tài khoản Admin đầu tiên.
4. `docker compose up -d --build`. API tự áp migration (`Database__MigrateOnStartup=true`). Nếu muốn tự chạy tay: tắt biến đó rồi chạy `dotnet ef database update --connection "<chuỗi tới sqlserver>"` từ máy có SDK.
5. Mở cổng: chỉ **80/443** cho Nginx/Caddy làm reverse proxy có HTTPS (Let's Encrypt) trỏ vào cổng 8080 (Blazor). **Không** mở 1433 (SQL Server) và 8081 (API) ra Internet; firewall `ufw allow 80,443/tcp`.
6. Sau lần chạy đầu, xóa `SEED_ADMIN_PASSWORD` khỏi `.env` và đổi mật khẩu Admin.

**Vì sao không commit `.env`:** file chứa mật khẩu SA, khóa ký JWT và API key; đã vào lịch sử Git là lộ vĩnh viễn (ai có repo đều đọc được, kể cả khi xóa ở commit sau).

## 4. Azure App Service + Azure SQL (Bài 58 – cách 2)

1. Tạo **Azure SQL Database** (server + database), bật "Allow Azure services" trong firewall của SQL server.
2. Tạo **App Service (Linux, .NET 8)** cho API và một App Service cho Blazor (hoặc deploy container từ Azure Container Registry).
3. Trong App Service của API → *Configuration*:
   - *Connection strings*: tên `DefaultConnection`, kiểu `SQLAzure`, giá trị là chuỗi kết nối Azure SQL.
   - *Application settings*: `ASPNETCORE_ENVIRONMENT=Production`, `Jwt__Key`, `SeedAdmin__*` (lần đầu), `Anthropic__ApiKey`, `AllowedHosts`.
4. Tạo schema: từ máy phát triển chạy
   `dotnet ef database update --project src\SalesInventory.Infrastructure --startup-project src\SalesInventory.API --connection "<chuỗi Azure SQL>"`
   (thêm IP máy mình vào firewall Azure SQL trước), hoặc đặt `Database__MigrateOnStartup=true` cho lần deploy đầu.
5. Blazor App Service: `ApiBaseUrl=https://<api-app>.azurewebsites.net/`. Bật *HTTPS Only* cho cả hai.
6. Kiểm: `https://<api-app>.azurewebsites.net/api/health` trả `{"status":"ok"}`; đăng nhập qua Blazor thấy dữ liệu từ Azure SQL.

**Nâng cao – Azure Key Vault:** giữ secret ngoài cấu hình App Service, có phân quyền truy cập (Managed Identity), nhật ký truy cập, xoay vòng khóa mà không phải deploy lại; App Service tham chiếu bằng `@Microsoft.KeyVault(SecretUri=...)`.
