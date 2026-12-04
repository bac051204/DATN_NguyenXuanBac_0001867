<!-- cover -->
TRƯỜNG <TÊN TRƯỜNG ĐẠI HỌC>
KHOA CÔNG NGHỆ THÔNG TIN
ĐỒ ÁN
TỐT NGHIỆP ĐẠI HỌC
NGÀNH CÔNG NGHỆ THÔNG TIN
Xây dựng hệ thống quản lý bán hàng và kho tích hợp trợ lý AI
Mã đồ án: <Mã đồ án>
Sinh viên thực hiện: Nguyễn Xuân Bắc
Mã sinh viên: <MSSV>
Lớp: <Lớp>
Giảng viên hướng dẫn: <Học hàm, học vị, họ tên>
<Địa danh>, <tháng>/2026
<!-- /cover -->

!cb PHIẾU GIAO NHIỆM VỤ ĐỒ ÁN TỐT NGHIỆP

**1. Thông tin về sinh viên**

!p Họ và tên sinh viên: Nguyễn Xuân Bắc

!p Điện thoại liên lạc: <số điện thoại>          Email: <email>

!p Lớp: <Lớp>          Hệ đào tạo: <Đại học chính quy>          Năm tốt nghiệp: <năm>

!p Đồ án tốt nghiệp được thực hiện tại: <đơn vị thực hiện>

!p Thời gian làm ĐATN: Từ ngày <…> đến <…>

**2. Mục đích nội dung của ĐATN**

Xây dựng hệ thống quản lý bán hàng và kho cho cửa hàng bán lẻ vừa và nhỏ, bảo đảm tồn kho chính xác qua sổ kho minh bạch, bán hàng an toàn khi nhiều nhân viên thao tác đồng thời, cung cấp báo cáo kinh doanh và trợ lý AI giúp nhân viên tra cứu sản phẩm, tồn kho, đơn hàng, chính sách bán hàng bằng ngôn ngữ tự nhiên dựa trên dữ liệu thật của cửa hàng.

**3. Các nhiệm vụ cụ thể của ĐATN**

- Khảo sát và đặc tả yêu cầu (SRS, use case).
- Phân tích nghiệp vụ nhập kho, bán hàng, tồn kho, báo cáo và trợ lý AI.
- Thiết kế cơ sở dữ liệu, kiến trúc và giao diện; xây dựng Web API và giao diện web.
- Kiểm thử, rà soát bảo mật, đóng gói và chuẩn bị triển khai hệ thống.

**4. Lời cam đoan của sinh viên**

Tôi, Nguyễn Xuân Bắc, cam kết đồ án tốt nghiệp là công trình nghiên cứu của bản thân tôi dưới sự hướng dẫn của <giảng viên hướng dẫn>. Các kết quả nêu trong đồ án tốt nghiệp là trung thực, không phải là sao chép toàn văn của bất kỳ công trình nào khác. Việc sử dụng công cụ trợ lý lập trình AI trong quá trình thực hiện được trình bày minh bạch tại mục 1.5 Chương IV.

!r <Địa danh>, ngày … tháng … năm 2026

!rb Sinh viên

!r (Ký, ghi rõ họ tên)

!r Nguyễn Xuân Bắc

**5. Xác nhận của giảng viên hướng dẫn về mức độ hoàn thành ĐATN và cho phép bảo vệ:**

!p ………………………………………………………………………………………………………

!p ………………………………………………………………………………………………………

!p ………………………………………………………………………………………………………

!r <Địa danh>, ngày … tháng … năm 2026

!rb Giảng viên hướng dẫn

!r (Ký, ghi rõ họ tên)

<!-- pagebreak -->

!r Mẫu ĐATN-01

| TRƯỜNG <TÊN TRƯỜNG><br>KHOA CÔNG NGHỆ THÔNG TIN | CỘNG HOÀ XÃ HỘI CHỦ NGHĨA VIỆT NAM<br>Độc lập - Tự do - Hạnh phúc |
|---|---|
<!-- table:plain -->

!cb NHIỆM VỤ ĐỒ ÁN TỐT NGHIỆP

| Họ và tên sinh viên: | Nguyễn Xuân Bắc | Mã SV: | <MSSV> |
|---|---|---|---|
| Lớp: | <Lớp> | Khóa: | <Khóa> |
| Ngành/Chuyên ngành: | <Ngành/chuyên ngành> | Hệ đào tạo: | <Hệ đào tạo> |
| Tên đề tài ĐATN: | Xây dựng hệ thống quản lý bán hàng và kho tích hợp trợ lý AI | | |
| Khoa/Nhóm chuyên môn: | Khoa Công nghệ Thông tin | Nhóm chuyên môn: | <…> |
| GV hướng dẫn chính: | <Họ tên> | Email/ĐT: | <…> |
| GV hướng dẫn phụ (nếu có): | <…> | Email/ĐT: | <…> |
| Địa điểm thực hiện: | <…> | Thời gian thực hiện: | <từ … đến …> |
| Đợt ĐATN: | <…> | | |
<!-- table:noheader -->

**1. Mục tiêu và yêu cầu của ĐATN:**

- Xây dựng hệ thống quản lý bán hàng và kho cho cửa hàng bán lẻ với ba vai trò: quản trị viên, quản lý kho và nhân viên bán hàng.
- Giải quyết bài toán tồn kho chính xác: mọi biến động kho được ghi sổ, nhập kho có bước duyệt, bán hàng không bao giờ làm tồn kho âm kể cả khi nhiều người thao tác cùng lúc.
- Tích hợp trợ lý AI trả lời câu hỏi về tồn kho, giá bán, đơn hàng và chính sách bán hàng dựa trên dữ liệu thật, có kiểm soát quyền và chi phí.

**2. Phạm vi, nội dung công việc và sản phẩm cần nộp:**

- Khảo sát và phân tích: nghiên cứu quy trình nhập – bán – tồn kho của cửa hàng bán lẻ, đặc tả yêu cầu chức năng và phi chức năng, xây dựng use case.
- Thiết kế hệ thống: thiết kế kiến trúc phân lớp, thiết kế cơ sở dữ liệu, thiết kế API REST và giao diện.
- Phát triển phần mềm: lập trình Web API bằng ASP.NET Core, giao diện bằng Blazor, tích hợp xác thực JWT, báo cáo PDF/Excel và trợ lý AI (Claude API).
- Kiểm thử và triển khai: kiểm thử đơn vị và tích hợp tự động, rà soát bảo mật, đóng gói bằng Docker.
- Sản phẩm cần nộp: báo cáo thuyết minh đồ án tốt nghiệp (Word/PDF), mã nguồn chương trình, video demo các chức năng chính.

**3. Dữ liệu đầu vào, giả thiết, tiêu chuẩn/quy chuẩn, phần mềm/công cụ sử dụng:**

- Ngôn ngữ và framework: C#, .NET 8, ASP.NET Core Web API, Blazor Server.
- Dữ liệu: Microsoft SQL Server, Entity Framework Core 8 (code-first, migrations).
- Bảo mật: ASP.NET Core Identity, JSON Web Token (JWT).
- Thư viện: AutoMapper, FluentValidation, Serilog, QuestPDF, ClosedXML, Blazor-ApexCharts.
- Trí tuệ nhân tạo: Claude Messages API (tool use, streaming), kỹ thuật RAG.
- Kiểm thử và vận hành: xUnit, Docker, Docker Compose.
- Công cụ thiết kế: Draw.io (vẽ sơ đồ), Swagger (thử API), Git, Claude Code (trợ lý lập trình).

**4. Kế hoạch/mốc tiến độ dự kiến:**

| STT | Kế hoạch | Thời gian (mốc) | Ghi chú |
|---|---|---|---|
| 1 | Khảo sát, đặc tả yêu cầu, thiết kế CSDL và kiến trúc | Tuần 1 – 2 | |
| 2 | Nền tảng dữ liệu: EF Core, SQL Server, CRUD | Tuần 3 | |
| 3 | Xác thực và phân quyền | Tuần 4 | |
| 4 | Nghiệp vụ nhập kho, nhà cung cấp, sổ kho | Tuần 5 | |
| 5 | Nghiệp vụ bán hàng và tồn kho | Tuần 6 | |
| 6 | Giao diện Blazor | Tuần 7 | |
| 7 | Tính năng nâng cao và báo cáo | Tuần 8 | |
| 8 | Trợ lý AI | Tuần 9 | |
| 9 | Kiểm thử, bảo mật, triển khai và viết báo cáo | Tuần 10 | |

| Sinh viên<br>(Ký, ghi rõ họ tên) | GV hướng dẫn<br>(Ký, ghi rõ họ tên) |
|---|---|
<!-- table:plain -->

<!-- pagebreak -->

!r Mẫu ĐATN-02

| TRƯỜNG <TÊN TRƯỜNG><br>KHOA CÔNG NGHỆ THÔNG TIN | CỘNG HOÀ XÃ HỘI CHỦ NGHĨA VIỆT NAM<br>Độc lập - Tự do - Hạnh phúc |
|---|---|
<!-- table:plain -->

!cb NHẬT KÝ THỰC HIỆN ĐATN

!p Họ và tên SV: Nguyễn Xuân Bắc          Mã SV: <MSSV>

!p Tên đề tài: Xây dựng hệ thống quản lý bán hàng và kho tích hợp trợ lý AI          Đợt: <…>

!p GVHD: <Họ tên>          Đơn vị: <…>

| Loại công việc | Thời gian làm việc | Nhiệm vụ được giao | Kết quả thực hiện | Kiến thức/kỹ năng áp dụng | Vấn đề cần bổ sung, chỉnh sửa | Tự đánh giá & rút kinh nghiệm | Chữ ký người hướng dẫn |
|---|---|---|---|---|---|---|---|
| Tuần 1 – 2: <ngày> | <…> giờ | Khảo sát, đặc tả yêu cầu, use case, thiết kế CSDL, kiến trúc | Bộ tài liệu SRS, use case, thiết kế CSDL, kiến trúc, backlog | Phân tích yêu cầu, UML, thiết kế CSDL | | | |
| Tuần 3: <ngày> | <…> giờ | Nền tảng dữ liệu với EF Core và SQL Server | Kiến trúc 4 project, migration, seed dữ liệu, repository/service, CRUD danh mục và sản phẩm | EF Core code-first, kiến trúc phân lớp | | | |
| Tuần 4: <ngày> | <…> giờ | Xác thực và phân quyền | Đăng ký, đăng nhập JWT, khóa tài khoản, phân quyền 3 vai trò, quản lý tài khoản | ASP.NET Core Identity, JWT, policy | | | |
| Tuần 5: <ngày> | <…> giờ | Nghiệp vụ nhập kho | Nhà cung cấp, phiếu nhập có duyệt, sổ kho, giá vốn bình quân, xử lý lỗi tập trung | Transaction, FluentValidation, ProblemDetails | | | |
| Tuần 6: <ngày> | <…> giờ | Nghiệp vụ bán hàng và tồn kho | Khách hàng, đơn bán trừ tồn trong giao dịch, chặn vượt tồn, cảnh báo tồn thấp | Kiểm soát đồng thời, rollback | | | |
| Tuần 7: <ngày> | <…> giờ | Giao diện Blazor | Đăng nhập, sản phẩm, phiếu nhập, POS, thông báo, hộp xác nhận | Blazor Server, HttpClient, JWT phía client | | | |
| Tuần 8: <ngày> | <…> giờ | Tính năng nâng cao và báo cáo | Ảnh sản phẩm, tìm kiếm/lọc/phân trang, dashboard, báo cáo doanh thu, PDF, Excel, tối ưu truy vấn | QuestPDF, ClosedXML, LINQ, index | | | |
| Tuần 9: <ngày> | <…> giờ | Trợ lý AI | Tool use, RAG, giao diện chat streaming, giới hạn tần suất, chống prompt injection | LLM API, SSE, RAG | | | |
| Tuần 10: <ngày> | <…> giờ | Kiểm thử, bảo mật, triển khai, viết báo cáo | 114 kiểm thử tự động, rà soát bảo mật, Docker, hướng dẫn triển khai, báo cáo | xUnit, Docker, OWASP | | | |

<!-- pagebreak -->

!cb TÓM TẮT

!cb NỘI DUNG ĐỒ ÁN TỐT NGHIỆP

Nội dung đồ án tốt nghiệp tập trung vào việc nghiên cứu, phân tích, thiết kế và xây dựng hệ thống quản lý bán hàng và kho cho cửa hàng bán lẻ vừa và nhỏ, nhằm giải quyết các vấn đề thường gặp khi quản lý thủ công: số tồn trên sổ lệch với thực tế, không biết hàng sắp hết để nhập kịp, nhân viên mất nhiều thời gian tra cứu giá, tồn kho và chính sách bán hàng. Hệ thống hỗ trợ đầy đủ quy trình nhập kho có duyệt, bán hàng tại quầy, theo dõi tồn kho, báo cáo doanh thu và tích hợp trợ lý AI trả lời câu hỏi dựa trên dữ liệu thật của cửa hàng.

Về mặt kỹ thuật, đồ án áp dụng kiến trúc phân lớp (Clean Architecture) trên nền tảng .NET 8. Các công nghệ chủ chốt bao gồm:

- Back-end: ASP.NET Core Web API, Entity Framework Core với SQL Server; sổ kho chỉ-thêm làm nguồn sự thật cho tồn kho, giao dịch và kiểm soát đồng thời khi bán hàng.
- Bảo mật: ASP.NET Core Identity, JWT, phân quyền theo vai trò ở phía máy chủ, giới hạn tần suất truy cập, xử lý lỗi thống nhất theo chuẩn ProblemDetails.
- Front-end: Blazor Server viết hoàn toàn bằng C#, biểu đồ bằng Blazor-ApexCharts.
- Trí tuệ nhân tạo: Claude Messages API với kỹ thuật gọi hàm (tool use) để lấy số liệu thật từ cơ sở dữ liệu và RAG để trả lời theo tài liệu chính sách, phản hồi dạng streaming.
- Chất lượng và vận hành: 114 kiểm thử tự động (độ phủ tầng nghiệp vụ 95,7 %), nhật ký có cấu trúc với Serilog, đóng gói Docker.

Hệ thống không chỉ đáp ứng các yêu cầu nghiệp vụ thực tế mà còn bảo đảm tính toàn vẹn dữ liệu, an toàn thông tin và khả năng mở rộng trong tương lai.

<!-- toc -->

<!-- lof -->

<!-- lot -->

# LỜI MỞ ĐẦU

Đầu tiên em xin gửi lời cảm ơn đến các thầy cô Khoa Công nghệ Thông tin nói riêng và các thầy cô trong trường nói chung đã tận tình giảng dạy, truyền đạt cho em nhiều kiến thức quý báu trong suốt những năm học vừa qua.

Em xin gửi lời cảm ơn đến <giảng viên hướng dẫn> đã tận tình hướng dẫn em thực hiện và hoàn thành đồ án. Trong thời gian thực hiện đồ án, em đã học hỏi thêm nhiều kiến thức và kinh nghiệm về quy trình phát triển một sản phẩm phần mềm hoàn chỉnh, từ đặc tả yêu cầu, thiết kế, lập trình, kiểm thử tới đóng gói triển khai.

Sau cùng, em xin cảm ơn gia đình và các bạn đã luôn động viên, giúp đỡ em trong quá trình học tập và hoàn thiện đồ án tốt nghiệp này. Do thời gian và kinh nghiệm còn hạn chế, đồ án không tránh khỏi thiếu sót, em rất mong nhận được ý kiến đóng góp của thầy cô và hội đồng.

!r <Địa danh>, ngày … tháng … năm 2026

!rb Sinh viên thực hiện đồ án

!r Nguyễn Xuân Bắc

<!-- mainmatter -->

# Chương I. GIỚI THIỆU ĐỀ TÀI

## 1. Cơ sở thực tiễn

Bán lẻ là lĩnh vực có số lượng cơ sở kinh doanh rất lớn, phần lớn là các cửa hàng vừa và nhỏ như cửa hàng văn phòng phẩm, đồ gia dụng, thực phẩm. Ở quy mô này, việc quản lý hàng hóa thường được thực hiện bằng sổ tay hoặc bảng tính. Cách làm thủ công dẫn tới nhiều vấn đề trong vận hành hằng ngày:

- Số tồn trên sổ lệch với tồn thực tế, vì các lần nhập hàng, bán hàng, trả hàng không được ghi đầy đủ hoặc ghi sai.
- Không có cảnh báo khi hàng sắp hết nên cửa hàng hết hàng mới nhập, làm mất doanh thu.
- Khi đông khách, hai nhân viên có thể cùng bán món hàng cuối cùng, dẫn tới bán vượt số lượng thực có.
- Giá vốn và lợi nhuận khó tính chính xác khi mỗi lần nhập có giá khác nhau.
- Nhân viên mới mất nhiều thời gian tra cứu giá bán, tồn kho, trạng thái đơn hàng và các chính sách bảo hành, đổi trả.

Các phần mềm bán hàng thương mại giải quyết được phần lớn nhu cầu trên nhưng chi phí thuê bao và mức độ tùy biến chưa phù hợp với mọi cửa hàng. Bên cạnh đó, sự phát triển của các mô hình ngôn ngữ lớn (LLM) mở ra khả năng tra cứu thông tin bằng câu hỏi tự nhiên. Tuy nhiên, nếu để mô hình tự trả lời, số liệu có thể bị "bịa"; vì vậy cần một cách tích hợp bảo đảm câu trả lời luôn dựa trên dữ liệu thật của cửa hàng và tuân thủ phân quyền. Từ thực tế đó, đề tài "Xây dựng hệ thống quản lý bán hàng và kho tích hợp trợ lý AI" được lựa chọn.

## 2. Mục tiêu đồ án

Đồ án nhằm xây dựng một hệ thống quản lý bán hàng và kho để:

- Quản lý tập trung danh mục, sản phẩm, nhà cung cấp, khách hàng và tài khoản nhân viên theo vai trò.
- Bảo đảm tồn kho chính xác: mọi biến động kho đều được ghi vào sổ kho không sửa, không xóa; số tồn hiện tại luôn đối soát được với lịch sử.
- Nhập kho qua phiếu nhập có bước duyệt, tự tính giá vốn bình quân gia quyền.
- Bán hàng nhanh tại quầy, không bao giờ để tồn kho âm kể cả khi nhiều nhân viên bán đồng thời.
- Cung cấp báo cáo doanh thu, giá trị tồn kho, cảnh báo hàng sắp hết; xuất hóa đơn PDF và báo cáo Excel.
- Tích hợp trợ lý AI giúp nhân viên tra cứu bằng tiếng Việt, câu trả lời dựa trên dữ liệu thật và tuân thủ phân quyền.
- Hệ thống có kiểm thử tự động, an toàn, dễ bảo trì, dễ mở rộng và sẵn sàng đóng gói triển khai.

## 3. Đề xuất giải pháp

Thực trạng trên đặt ra yêu cầu xây dựng một hệ thống web gồm hai thành phần: Web API xử lý toàn bộ nghiệp vụ và dữ liệu, giao diện web dành cho nhân viên cửa hàng. Điểm cốt lõi của giải pháp là thiết kế sổ kho (bảng `StockMovements`) làm nguồn sự thật cho tồn kho: mọi thao tác nhập, bán, hủy, điều chỉnh đều đi qua một thành phần duy nhất, vừa cập nhật số tồn vừa ghi một dòng lịch sử trong cùng một giao dịch. Trợ lý AI được tích hợp ở phía máy chủ, chỉ lấy số liệu qua các hàm truy vấn có kiểm soát quyền.

### 3.1. Yêu cầu chức năng

#### 3.1.1. Quản lý người dùng và phân quyền

- Đăng nhập/đăng xuất: người dùng đăng nhập bằng email và mật khẩu, nhận JWT có hiệu lực 60 phút. Đăng nhập sai 5 lần liên tiếp, tài khoản bị khóa 15 phút.
- Quản lý tài khoản (Admin): tạo tài khoản nhân viên với mật khẩu tạm, gán vai trò, khóa/mở khóa, đặt lại mật khẩu. Tài khoản bị khóa bị từ chối ngay ở yêu cầu kế tiếp dù token còn hạn.
- Phân quyền theo ba vai trò:
  - Quản trị viên (Admin): toàn quyền, quản lý danh mục, sản phẩm, giá; hủy chứng từ đã chốt; điều chỉnh tồn; xem báo cáo và giá vốn.
  - Quản lý kho (WarehouseManager): quản lý nhà cung cấp, lập và duyệt phiếu nhập, theo dõi tồn kho.
  - Nhân viên bán hàng (SalesStaff): quản lý khách hàng, bán hàng, in hóa đơn, chỉ xem đơn do mình lập.

#### 3.1.2. Quản lý danh mục và sản phẩm

- Quản lý danh mục sản phẩm (thêm, sửa, xóa khi không còn sản phẩm).
- Quản lý sản phẩm: mã SKU duy nhất, tên, mô tả, đơn vị tính, giá nhập, giá bán (không nhỏ hơn giá nhập), ngưỡng tồn tối thiểu, trạng thái kinh doanh, ảnh sản phẩm.
- Tra cứu sản phẩm: tìm theo từ khóa (tên, SKU, mô tả), lọc theo danh mục và khoảng giá, sắp xếp theo tên/giá/tồn, phân trang.
- Giá nhập và giá vốn chỉ hiển thị cho Admin.

#### 3.1.3. Quản lý nhà cung cấp và nhập kho

- Quản lý nhà cung cấp: mã duy nhất, tên, người liên hệ, điện thoại, email, địa chỉ, trạng thái hợp tác; không xóa được nhà cung cấp đã có phiếu nhập.
- Lập phiếu nhập: chọn nhà cung cấp, thêm các dòng sản phẩm với số lượng và giá nhập; hệ thống tự sinh mã `PN-yyyyMMdd-xxxx` và tính tổng tiền. Phiếu ở trạng thái Nháp chưa làm thay đổi tồn kho.
- Duyệt phiếu nhập: cộng tồn kho, tính lại giá vốn bình quân gia quyền, ghi sổ kho trong một giao dịch.
- Hủy phiếu nhập: phiếu Nháp hủy không ảnh hưởng tồn; phiếu đã duyệt chỉ Admin được hủy và hệ thống trừ lại tồn kho.

#### 3.1.4. Quản lý khách hàng và bán hàng

- Quản lý khách hàng: họ tên, số điện thoại duy nhất, email, địa chỉ; tìm theo tên hoặc số điện thoại.
- Bán hàng tại quầy (POS): chọn sản phẩm, điều chỉnh số lượng, chọn khách hàng hoặc khách lẻ, nhập giảm giá; mã đơn `HD-yyyyMMdd-xxxx`.
- Kiểm tra tồn kho mọi dòng trước khi chốt đơn; nếu thiếu hàng thì từ chối và liệt kê đầy đủ các dòng thiếu.
- Trừ tồn và ghi sổ kho trong một giao dịch; cảnh báo khi tồn sau bán chạm ngưỡng tối thiểu.
- Hủy đơn bán (Admin) với lý do tối thiểu 5 ký tự; hệ thống cộng lại tồn kho.
- In hóa đơn PDF; tra cứu danh sách đơn bán có phân trang.

#### 3.1.5. Quản lý tồn kho

- Theo dõi tồn kho hiện tại và danh sách sản phẩm dưới ngưỡng tối thiểu, sắp theo mức thiếu hụt.
- Lịch sử biến động kho đầy đủ: nhập, bán, hủy nhập, hủy bán, tồn đầu kỳ, điều chỉnh.
- Điều chỉnh tồn thủ công (Admin) bắt buộc có lý do.

#### 3.1.6. Báo cáo và thống kê

- Bảng chỉ số tổng quan: doanh thu, số đơn hoàn tất, giá trị tồn kho theo giá vốn, số sản phẩm sắp hết.
- Báo cáo doanh thu theo tháng (biểu đồ đường) và theo ngày; xuất Excel.

#### 3.1.7. Trợ lý AI

- Hỏi đáp bằng tiếng Việt về tồn kho, giá bán, trạng thái đơn hàng (dữ liệu thật qua tool) và chính sách bán hàng (RAG, có ghi nguồn).
- Câu trả lời hiển thị dần theo thời gian thực (streaming); lưu và xem lại lịch sử hội thoại.
- Admin nạp tài liệu chính sách vào cơ sở tri thức.

### 3.2. Yêu cầu phi chức năng

- Bảo mật: mật khẩu được băm; mọi API nghiệp vụ yêu cầu JWT hợp lệ và vai trò phù hợp, quyền kiểm tra ở máy chủ; khóa API, chuỗi kết nối, khóa ký JWT không nằm trong mã nguồn; chống SQL Injection và kiểm tra dữ liệu đầu vào.
- Toàn vẹn dữ liệu: mọi thao tác thay đổi tồn kho thực hiện trong giao dịch, không có trạng thái dữ liệu nửa vời khi lỗi; tồn kho không bao giờ âm.
- Xử lý lỗi thống nhất: lỗi trả về theo chuẩn ProblemDetails, không lộ chi tiết kỹ thuật ở môi trường Production.
- Hiệu năng: tìm kiếm, lọc, phân trang và tổng hợp báo cáo thực hiện trong cơ sở dữ liệu, có chỉ mục phù hợp, tránh truy vấn lặp.
- Giao diện: toàn bộ bằng tiếng Việt, tiền tệ định dạng `1.234.567 ₫`, ngày `dd/MM/yyyy`; lỗi nhập liệu hiển thị ngay cạnh trường nhập.
- Khả năng kiểm thử và bảo trì: tầng nghiệp vụ có kiểm thử với độ phủ tối thiểu 70 %; lược đồ quản lý bằng migration; nhà cung cấp LLM được trừu tượng hóa qua interface.
- Kiểm soát chi phí AI: giới hạn độ dài câu hỏi, số token, số vòng gọi tool và tần suất hỏi của mỗi người dùng.

## 4. Công nghệ sử dụng trong dự án

### 4.1. Kiến trúc phân lớp (Clean Architecture)

#### 4.1.1. Khái niệm

Kiến trúc phân lớp tổ chức ứng dụng thành các tầng có trách nhiệm riêng, trong đó các tầng ngoài (giao diện, hạ tầng) phụ thuộc vào tầng trong (nghiệp vụ, miền), còn tầng miền không phụ thuộc vào bất kỳ thư viện hay công nghệ nào. Nguyên lý đảo ngược phụ thuộc cho phép tầng nghiệp vụ khai báo interface, tầng hạ tầng cài đặt.

Ưu điểm:

- Nghiệp vụ độc lập với công nghệ lưu trữ, dễ kiểm thử.
- Dễ thay thế thành phần hạ tầng (cơ sở dữ liệu, dịch vụ AI) mà không sửa nghiệp vụ.
- Mã nguồn rõ ràng, phân công và bảo trì thuận lợi.

Nhược điểm:

- Nhiều project và lớp trung gian hơn so với kiến trúc một khối đơn giản.
- Cần kỷ luật để không vi phạm chiều phụ thuộc.

#### 4.1.2. Ứng dụng vào dự án

- Solution gồm 4 project: `Domain` (thực thể), `Application` (nghiệp vụ, DTO, interface), `Infrastructure` (EF Core, Identity, dịch vụ ngoài), `API` (controller, middleware). Giao diện `Web` là ứng dụng riêng, chỉ giao tiếp với API qua HTTP.
- Tầng nghiệp vụ chỉ làm việc qua interface như `IRepository<T>`, `IUnitOfWork`, `IStockLedger`, `ILlmClient`.

### 4.2. ASP.NET Core Web API

#### 4.2.1. Khái niệm

ASP.NET Core là framework mã nguồn mở, đa nền tảng của Microsoft để xây dựng ứng dụng web và API hiệu năng cao. Framework tích hợp sẵn cơ chế tiêm phụ thuộc (Dependency Injection), pipeline middleware, định tuyến, xác thực, phân quyền và sinh tài liệu OpenAPI.

#### 4.2.2. Ứng dụng vào dự án

- Xây dựng 52 endpoint REST cho các module danh mục, sản phẩm, nhà cung cấp, phiếu nhập, khách hàng, đơn bán, báo cáo, tài khoản và trợ lý AI.
- Middleware xử lý lỗi tập trung chuyển exception nghiệp vụ thành phản hồi ProblemDetails với mã HTTP phù hợp.
- Middleware giới hạn tần suất (Rate Limiting) cho đăng nhập và trợ lý AI; Swagger kèm nút Authorize để thử API.

### 4.3. Entity Framework Core và SQL Server

#### 4.3.1. Khái niệm

Entity Framework Core (EF Core) là thư viện ánh xạ đối tượng – quan hệ (ORM) của .NET, cho phép làm việc với cơ sở dữ liệu thông qua các lớp C# và truy vấn LINQ. Cách tiếp cận code-first sinh lược đồ cơ sở dữ liệu từ mã nguồn và quản lý thay đổi qua migration. SQL Server là hệ quản trị cơ sở dữ liệu quan hệ của Microsoft.

#### 4.3.2. Ứng dụng vào dự án

- 14 migration quản lý toàn bộ lược đồ, kể cả bước chuyển dữ liệu khi tái cấu trúc bảng đơn hàng.
- Ràng buộc CHECK (tồn kho không âm, số lượng hợp lệ, tổng tiền khớp), chỉ mục duy nhất và chỉ mục hiệu năng được khai báo bằng Fluent API.
- Giao dịch tường minh cho nghiệp vụ nhập, bán, hủy; cột `StockQuantity` là concurrency token chống ghi đè khi bán đồng thời.

### 4.4. ASP.NET Core Identity và JWT

#### 4.4.1. Khái niệm

ASP.NET Core Identity là hệ thống quản lý người dùng, mật khẩu (băm có salt), vai trò và khóa tài khoản. JSON Web Token (JWT) là chuẩn token ký số dùng để xác thực không trạng thái giữa client và API.

#### 4.4.2. Ứng dụng vào dự án

- Đăng nhập trả JWT chứa mã người dùng, email và vai trò, hạn 60 phút; khóa ký đọc từ cấu hình bí mật.
- Chính sách mặc định yêu cầu đăng nhập và có một trong ba vai trò; các policy riêng `CanManageInventory`, `CanSell`, `AdminOnly` theo ma trận quyền.
- Mỗi yêu cầu kiểm tra lại tài khoản có bị khóa hay không để vô hiệu hóa token ngay lập tức.

### 4.5. Blazor Server

#### 4.5.1. Khái niệm

Blazor là framework xây dựng giao diện web tương tác bằng C# thay cho JavaScript. Ở chế độ Blazor Server, giao diện chạy trên máy chủ và đồng bộ với trình duyệt qua kết nối SignalR thời gian thực.

#### 4.5.2. Ứng dụng vào dự án

- Xây dựng 17 màn hình: đăng nhập, sản phẩm, danh mục, nhà cung cấp, khách hàng, phiếu nhập, quầy bán hàng, đơn bán, báo cáo, bảng chỉ số, trợ lý AI.
- Một named HttpClient `ApiClient` và typed client `IApiClient` dùng chung; `AuthMessageHandler` tự gắn JWT; token lưu trong `ProtectedSessionStorage` (mã hóa).
- Biểu đồ doanh thu bằng thư viện Blazor-ApexCharts.

### 4.6. AutoMapper và FluentValidation

#### 4.6.1. Khái niệm

AutoMapper tự động ánh xạ dữ liệu giữa thực thể và DTO theo quy ước. FluentValidation là thư viện khai báo luật kiểm tra dữ liệu bằng cú pháp rõ ràng, tích hợp với pipeline ASP.NET Core.

#### 4.6.2. Ứng dụng vào dự án

- API không bao giờ trả thực thể trực tiếp; mọi dữ liệu vào/ra qua DTO, tránh lộ trường nội bộ (giá vốn, mật khẩu băm).
- Luật kiểm tra: SKU theo mẫu, giá bán không nhỏ hơn giá nhập, số điện thoại Việt Nam, số lượng 1 – 9.999, lý do hủy tối thiểu 5 ký tự; vi phạm trả mã 400 kèm danh sách lỗi theo từng trường.

### 4.7. Claude API, Tool use và RAG

#### 4.7.1. Khái niệm

Claude là mô hình ngôn ngữ lớn của Anthropic, được gọi qua Messages API. Kỹ thuật tool use (gọi hàm) cho phép mô hình yêu cầu ứng dụng thực thi các hàm do lập trình viên định nghĩa và nhận lại kết quả trước khi trả lời. RAG (Retrieval-Augmented Generation) là kỹ thuật truy xuất các đoạn tài liệu liên quan và đưa vào ngữ cảnh để mô hình trả lời dựa trên tài liệu đó.

#### 4.7.2. Ứng dụng vào dự án

- Ba tool `get_stock`, `get_price`, `get_order_status` truy vấn dữ liệu thật qua EF Core theo quyền của người hỏi; không bao giờ trả giá vốn hay thông tin khách hàng.
- Tài liệu chính sách (bảo hành, đổi trả, hướng dẫn sử dụng) được cắt đoạn, nhúng vector và truy xuất theo độ tương đồng cosin.
- Phản hồi dạng streaming qua Server-Sent Events; mô hình chọn theo tầng trong cấu hình; giới hạn token, độ dài câu hỏi, số vòng tool và tần suất.

### 4.8. QuestPDF và ClosedXML

#### 4.8.1. Khái niệm

QuestPDF là thư viện sinh tài liệu PDF bằng mã C# theo cách mô tả bố cục. ClosedXML là thư viện đọc/ghi tệp Excel (.xlsx) không cần cài Microsoft Office.

#### 4.8.2. Ứng dụng vào dự án

- Sinh hóa đơn bán hàng PDF hiển thị đúng tiếng Việt có dấu.
- Xuất báo cáo doanh thu theo ngày ra Excel với dòng tổng cộng dùng công thức.

### 4.9. Serilog

#### 4.9.1. Khái niệm

Serilog là thư viện ghi nhật ký có cấu trúc cho .NET, cho phép ghi log dạng sự kiện có thuộc tính ra nhiều đích (console, tệp, hệ thống tập trung).

#### 4.9.2. Ứng dụng vào dự án

- Ghi một dòng log cho mỗi yêu cầu (phương thức, đường dẫn, mã trạng thái, thời gian, người dùng) và ghi tệp xoay vòng theo ngày.
- Không ghi mật khẩu, token, khóa bí mật hay nội dung yêu cầu.

### 4.10. xUnit

#### 4.10.1. Khái niệm

xUnit là framework kiểm thử phổ biến cho .NET. Kết hợp với `WebApplicationFactory`, có thể khởi động toàn bộ Web API trong bộ nhớ và gọi qua HTTP thật.

#### 4.10.2. Ứng dụng vào dự án

- 114 kiểm thử đơn vị và tích hợp, chạy trên SQLite in-memory để có giao dịch và ràng buộc thật.
- Trợ lý AI được kiểm thử bằng mô hình giả lập kịch bản, không cần khóa API.

### 4.11. Docker

#### 4.11.1. Khái niệm

Docker là nền tảng đóng gói ứng dụng cùng môi trường chạy vào container. Docker Compose mô tả và khởi chạy nhiều container liên quan bằng một tệp cấu hình.

#### 4.11.2. Ứng dụng vào dự án

- Dockerfile nhiều giai đoạn cho API và giao diện, chạy bằng người dùng không phải root.
- Tệp `docker-compose.yml` gồm SQL Server, API và Blazor; secret truyền qua biến môi trường.

<!-- include: BaoCao_DATN_ChiTiet_P2.md -->
