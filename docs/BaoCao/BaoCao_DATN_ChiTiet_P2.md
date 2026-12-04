# CHƯƠNG II: PHÂN TÍCH HỆ THỐNG

## 1. Biểu đồ Use Case

### 1.1. Use Case tổng quát

Hệ thống quản lý bán hàng và kho bao gồm 3 tác nhân người dùng và 1 tác nhân hệ thống như sau:

- Quản trị viên (Admin): người dùng có quyền cao nhất, quản lý tài khoản, danh mục, sản phẩm, giá bán; hủy chứng từ đã chốt; điều chỉnh tồn kho; xem báo cáo và giá vốn.
- Quản lý kho (WarehouseManager): quản lý nhà cung cấp, lập và duyệt phiếu nhập, theo dõi tồn kho.
- Nhân viên bán hàng (SalesStaff): quản lý khách hàng, bán hàng tại quầy, in hóa đơn, tra cứu đơn của mình.
- Dịch vụ AI (Claude API): hệ thống bên ngoài, chỉ được máy chủ gọi để sinh câu trả lời cho trợ lý.

[[Hình: Use case tổng quan hệ thống | usecase]]

Sơ đồ ngữ cảnh thể hiện các luồng dữ liệu chính giữa hệ thống và các tác nhân:

[[Hình: Sơ đồ ngữ cảnh hệ thống | sơ đồ ngữ cảnh]]

### 1.2. Đặc tả Use Case

#### 1.2.1. Use Case đăng nhập

| Name | Đăng nhập |
|---|---|
| Actor | Admin, WarehouseManager, SalesStaff |
| Description | Use case cho phép người dùng đăng nhập vào hệ thống để sử dụng các chức năng theo vai trò |
| Preconditions | Người dùng đã có tài khoản do Admin tạo hoặc tự đăng ký và đã được gán vai trò |
| Basic Flows | 1. Hệ thống hiển thị giao diện đăng nhập.<br>2. Người dùng nhập email và mật khẩu.<br>3. Hệ thống kiểm tra tài khoản tồn tại, không bị khóa và mật khẩu đúng.<br>4. Hệ thống đặt lại bộ đếm đăng nhập sai, phát JWT hạn 60 phút kèm vai trò.<br>5. Giao diện lưu token và chuyển tới trang người dùng cần vào, menu hiển thị theo vai trò. |
| Postconditions | Người dùng có phiên làm việc hợp lệ trong 60 phút |
| Alternative Flows | 3a. Email không tồn tại hoặc sai mật khẩu: hệ thống báo "Sai tên đăng nhập hoặc mật khẩu" (không nói rõ sai phần nào).<br>3b. Sai mật khẩu lần thứ 5 liên tiếp: tài khoản bị khóa 15 phút, hệ thống báo thời điểm mở khóa.<br>3c. Tài khoản đang bị khóa hoặc bị vô hiệu hóa: hệ thống từ chối đăng nhập. |
| Exception Flows | E1. Vượt giới hạn 20 lần đăng nhập/phút từ một máy: hệ thống trả 429 và yêu cầu thử lại sau. |
<!-- table:noheader -->
^Bảng: Use Case đăng nhập

#### 1.2.2. Use Case quản lý tài khoản nhân viên

| Name | Quản lý tài khoản nhân viên |
|---|---|
| Actor | Admin |
| Description | Use case cho phép Admin tạo tài khoản, gán vai trò, khóa/mở khóa và đặt lại mật khẩu cho nhân viên |
| Preconditions | Admin đã đăng nhập |
| Basic Flows | 1. Admin mở danh sách tài khoản (email, họ tên, vai trò, trạng thái khóa).<br>2. Admin tạo tài khoản mới với email, họ tên, mật khẩu tạm và đúng một vai trò.<br>3. Hệ thống kiểm tra vai trò hợp lệ, độ mạnh mật khẩu, email chưa tồn tại và lưu tài khoản.<br>4. Admin có thể đổi vai trò, khóa, mở khóa hoặc đặt lại mật khẩu cho tài khoản. |
| Postconditions | Tài khoản được lưu với vai trò đã gán; tài khoản bị khóa không dùng được token cũ |
| Alternative Flows | 3a. Email đã tồn tại: trả 409.<br>3b. Vai trò không thuộc Admin/WarehouseManager/SalesStaff hoặc mật khẩu yếu: trả 400.<br>4a. Admin tự khóa mình hoặc tự gỡ vai trò Admin: hệ thống từ chối (409). |
| Exception Flows | E1. Người gọi không phải Admin: trả 403. |
<!-- table:noheader -->
^Bảng: Use Case quản lý tài khoản nhân viên

#### 1.2.3. Use Case quản lý sản phẩm

| Name | Quản lý sản phẩm |
|---|---|
| Actor | Admin (thêm, sửa, xóa); mọi vai trò (xem, tìm kiếm) |
| Description | Use case cho phép quản lý thông tin sản phẩm và tra cứu danh sách sản phẩm |
| Preconditions | Người dùng đã đăng nhập |
| Basic Flows | 1. Người dùng mở danh sách sản phẩm, tìm theo từ khóa, lọc theo danh mục, khoảng giá, sắp xếp và phân trang.<br>2. Admin chọn thêm sản phẩm, nhập SKU, tên, danh mục, giá nhập, giá bán, đơn vị, ngưỡng tồn, tồn đầu kỳ.<br>3. Hệ thống kiểm tra dữ liệu, SKU chưa tồn tại, danh mục tồn tại.<br>4. Hệ thống lưu sản phẩm; nếu có tồn đầu kỳ thì ghi một biến động tồn đầu kỳ vào sổ kho.<br>5. Admin có thể sửa thông tin (không sửa SKU, không sửa trực tiếp tồn kho), tải ảnh, ngừng kinh doanh. |
| Postconditions | Sản phẩm được lưu; tồn kho khớp sổ kho |
| Alternative Flows | 3a. Giá bán nhỏ hơn giá nhập hoặc SKU sai định dạng: trả 400 kèm lỗi theo từng trường.<br>3b. SKU đã tồn tại: trả 409 "Mã SKU đã tồn tại".<br>5a. Xóa sản phẩm đã có giao dịch hoặc lịch sử kho: hệ thống từ chối (409), đề nghị chuyển sang ngừng kinh doanh.<br>5b. Ảnh không phải JPG/PNG/WEBP thật hoặc lớn hơn 2 MB: trả 400. |
| Exception Flows | E1. Người không phải Admin thêm/sửa/xóa: trả 403. |
<!-- table:noheader -->
^Bảng: Use Case quản lý sản phẩm

#### 1.2.4. Use Case lập phiếu nhập

| Name | Lập phiếu nhập |
|---|---|
| Actor | WarehouseManager, Admin |
| Description | Use case cho phép lập phiếu nhập hàng từ nhà cung cấp ở trạng thái Nháp |
| Preconditions | Người dùng đã đăng nhập với vai trò WarehouseManager hoặc Admin; nhà cung cấp và sản phẩm đã tồn tại |
| Basic Flows | 1. Người dùng chọn nhà cung cấp và nhập ghi chú.<br>2. Người dùng thêm các dòng: sản phẩm, số lượng, giá nhập; giao diện tính thành tiền và tổng phiếu.<br>3. Người dùng bấm lưu phiếu.<br>4. Hệ thống kiểm tra nhà cung cấp đang hợp tác, sản phẩm đang kinh doanh, số lượng lớn hơn 0, giá nhập không âm; gộp các dòng trùng sản phẩm.<br>5. Hệ thống sinh mã PN-yyyyMMdd-xxxx, tính tổng tiền ở máy chủ và lưu phiếu trạng thái Nháp. |
| Postconditions | Phiếu nhập Nháp được lưu; tồn kho chưa thay đổi |
| Alternative Flows | 4a. Nhà cung cấp hoặc sản phẩm không tồn tại: trả 404.<br>4b. Nhà cung cấp đã ngừng hợp tác hoặc sản phẩm ngừng kinh doanh: trả 409.<br>4c. Phiếu không có dòng nào, số lượng nhỏ hơn hoặc bằng 0: trả 400. |
| Exception Flows | E1. Nhân viên bán hàng gọi chức năng: trả 403. |
<!-- table:noheader -->
^Bảng: Use Case lập phiếu nhập

#### 1.2.5. Use Case duyệt phiếu nhập

| Name | Duyệt phiếu nhập |
|---|---|
| Actor | WarehouseManager, Admin |
| Description | Use case cho phép duyệt phiếu nhập, cộng tồn kho và cập nhật giá vốn |
| Preconditions | Phiếu nhập tồn tại ở trạng thái Nháp |
| Basic Flows | 1. Người dùng chọn phiếu Nháp và bấm Duyệt, xác nhận trên hộp thoại.<br>2. Hệ thống mở giao dịch.<br>3. Với mỗi dòng: cộng số lượng vào tồn, tính lại giá vốn bình quân gia quyền, ghi một biến động loại Import tham chiếu tới phiếu.<br>4. Hệ thống chuyển phiếu sang Đã duyệt, lưu người duyệt và thời điểm duyệt, xác nhận giao dịch. |
| Postconditions | Tồn kho tăng đúng số lượng nhập; sổ kho có đủ các dòng Import; giá vốn được cập nhật |
| Alternative Flows | 1a. Phiếu không ở trạng thái Nháp (đã duyệt, đã hủy): trả 409, tồn không đổi. |
| Exception Flows | E1. Lỗi bất kỳ trong giao dịch hoặc xung đột cập nhật tồn đồng thời: hoàn tác toàn bộ, phiếu vẫn ở trạng thái Nháp. |
<!-- table:noheader -->
^Bảng: Use Case duyệt phiếu nhập

#### 1.2.6. Use Case hủy phiếu nhập

| Name | Hủy phiếu nhập |
|---|---|
| Actor | WarehouseManager (phiếu Nháp), Admin (mọi phiếu) |
| Description | Use case cho phép hủy phiếu nhập; phiếu đã duyệt được hủy bằng bút toán đảo chiều |
| Preconditions | Phiếu nhập tồn tại và chưa bị hủy |
| Basic Flows | 1. Người dùng chọn phiếu và bấm Hủy, xác nhận.<br>2. Nếu phiếu ở trạng thái Nháp: hệ thống chuyển sang Đã hủy, không đổi tồn.<br>3. Nếu phiếu đã duyệt (chỉ Admin): hệ thống ghi một biến động Adjustment âm với lý do CancelImport cho từng dòng, trừ lại tồn kho, chuyển phiếu sang Đã hủy trong một giao dịch. |
| Postconditions | Phiếu ở trạng thái Đã hủy; các dòng biến động cũ được giữ nguyên |
| Alternative Flows | 3a. WarehouseManager hủy phiếu đã duyệt: trả 403.<br>3b. Tồn hiện tại nhỏ hơn số lượng cần trừ (hàng đã bán): trả 409, không thay đổi gì. |
| Exception Flows | E1. Phiếu đã bị hủy trước đó: trả 409. |
<!-- table:noheader -->
^Bảng: Use Case hủy phiếu nhập

#### 1.2.7. Use Case lập đơn bán (POS)

| Name | Lập đơn bán |
|---|---|
| Actor | SalesStaff, Admin |
| Description | Use case cho phép bán hàng tại quầy, trừ tồn kho và tạo đơn bán hoàn tất |
| Preconditions | Người dùng đã đăng nhập với vai trò SalesStaff hoặc Admin |
| Basic Flows | 1. Nhân viên tìm và chọn sản phẩm; sản phẩm đã có trong giỏ thì tăng số lượng.<br>2. Nhân viên chọn khách hàng (hoặc khách lẻ), nhập giảm giá, bấm Chốt đơn và xác nhận.<br>3. Hệ thống gộp dòng trùng, kiểm tra sản phẩm tồn tại và đang kinh doanh.<br>4. Hệ thống kiểm tra tồn kho của tất cả các dòng.<br>5. Hệ thống tính tiền hàng, giảm giá, tổng thanh toán ở máy chủ; sinh mã HD-yyyyMMdd-xxxx.<br>6. Trong một giao dịch: lưu đơn và các dòng (chốt đơn giá và giá vốn), ghi biến động Sale cho từng dòng, trừ tồn.<br>7. Hệ thống trả về đơn kèm cảnh báo các sản phẩm chạm ngưỡng tồn tối thiểu. |
| Postconditions | Đơn ở trạng thái Hoàn tất; tồn kho giảm đúng; sổ kho có các dòng Sale |
| Alternative Flows | 1a. Số lượng trên giỏ vượt tồn hiển thị: giao diện đánh dấu đỏ và khóa nút Chốt đơn.<br>4a. Có dòng vượt tồn: trả 409 liệt kê mọi dòng thiếu (số yêu cầu, số còn), không ghi gì.<br>5a. Giảm giá lớn hơn tiền hàng hoặc số lượng ngoài khoảng 1 – 9.999: trả 400. |
| Exception Flows | E1. Hai đơn cùng bán món hàng cuối cùng: đơn lưu sau gặp xung đột đồng thời, giao dịch bị hoàn tác và trả 409.<br>E2. Lỗi khi ghi sổ kho ở bất kỳ dòng nào: hoàn tác toàn bộ đơn. |
<!-- table:noheader -->
^Bảng: Use Case lập đơn bán

#### 1.2.8. Use Case hủy đơn bán

| Name | Hủy đơn bán |
|---|---|
| Actor | Admin |
| Description | Use case cho phép hủy đơn bán đã hoàn tất và hoàn trả tồn kho |
| Preconditions | Đơn bán tồn tại ở trạng thái Hoàn tất |
| Basic Flows | 1. Admin chọn đơn bán và nhập lý do hủy (tối thiểu 5 ký tự).<br>2. Hệ thống mở giao dịch, đọc các dòng hàng.<br>3. Với mỗi dòng: ghi biến động Adjustment dương với lý do CancelSale, cộng lại tồn kho.<br>4. Hệ thống chuyển đơn sang Đã hủy, lưu người hủy, thời điểm và lý do; xác nhận giao dịch. |
| Postconditions | Tồn kho được hoàn trả; đơn bị loại khỏi báo cáo doanh thu |
| Alternative Flows | 1a. Lý do ngắn hơn 5 ký tự: trả 400.<br>2a. Đơn không ở trạng thái Hoàn tất (đã hủy): trả 409. |
| Exception Flows | E1. Nhân viên bán hàng gọi chức năng: trả 403. |
<!-- table:noheader -->
^Bảng: Use Case hủy đơn bán

#### 1.2.9. Use Case điều chỉnh tồn kho

| Name | Điều chỉnh tồn kho |
|---|---|
| Actor | Admin |
| Description | Use case cho phép Admin điều chỉnh tồn kho thủ công khi có chênh lệch (hỏng, mất, thừa) |
| Preconditions | Sản phẩm tồn tại |
| Basic Flows | 1. Admin nhập số lượng điều chỉnh (dương là tăng, âm là giảm) và lý do.<br>2. Hệ thống ghi biến động Adjustment với lý do đã nhập và cập nhật tồn trong cùng một lần lưu. |
| Postconditions | Tồn kho thay đổi đúng số lượng; sổ kho lưu lý do điều chỉnh |
| Alternative Flows | 1a. Số lượng bằng 0 hoặc thiếu lý do: trả 400.<br>2a. Tồn sau điều chỉnh âm: trả 409, không thay đổi. |
| Exception Flows | E1. Người không phải Admin: trả 403. |
<!-- table:noheader -->
^Bảng: Use Case điều chỉnh tồn kho

#### 1.2.10. Use Case xem báo cáo

| Name | Xem báo cáo |
|---|---|
| Actor | Admin |
| Description | Use case cho phép xem bảng chỉ số, báo cáo doanh thu và xuất Excel |
| Preconditions | Admin đã đăng nhập |
| Basic Flows | 1. Admin chọn khoảng thời gian (mặc định 30 ngày cho bảng chỉ số, 12 tháng cho báo cáo doanh thu).<br>2. Hệ thống tổng hợp trong cơ sở dữ liệu: doanh thu và số đơn hoàn tất, giá trị tồn kho theo giá vốn, danh sách hàng dưới ngưỡng.<br>3. Giao diện hiển thị thẻ chỉ số, biểu đồ đường doanh thu theo tháng và bảng số liệu.<br>4. Admin có thể xuất báo cáo doanh thu theo ngày ra Excel. |
| Postconditions | Số liệu hiển thị khớp dữ liệu trong cơ sở dữ liệu |
| Alternative Flows | 1a. Ngày bắt đầu sau ngày kết thúc hoặc khoảng vượt 5 năm: trả 400. |
| Exception Flows | E1. Người không phải Admin: trả 403. |
<!-- table:noheader -->
^Bảng: Use Case xem báo cáo

#### 1.2.11. Use Case hỏi đáp với trợ lý AI

| Name | Hỏi đáp với trợ lý AI |
|---|---|
| Actor | Admin, WarehouseManager, SalesStaff; Dịch vụ AI (tác nhân phụ) |
| Description | Use case cho phép người dùng đặt câu hỏi tự nhiên và nhận câu trả lời dựa trên dữ liệu thật và tài liệu chính sách |
| Preconditions | Người dùng đã đăng nhập; khóa API của dịch vụ AI đã được cấu hình |
| Basic Flows | 1. Người dùng nhập câu hỏi trong khung chat.<br>2. Hệ thống kiểm tra giới hạn tần suất và độ dài câu hỏi, lưu câu hỏi vào lịch sử.<br>3. Hệ thống tìm các đoạn tài liệu liên quan (RAG) và gửi yêu cầu tới dịch vụ AI kèm danh sách tool.<br>4. Khi mô hình yêu cầu, hệ thống thực thi tool truy vấn tồn kho, giá bán, trạng thái đơn theo quyền của người hỏi và gửi kết quả lại.<br>5. Câu trả lời được stream dần về giao diện, kèm nguồn tài liệu.<br>6. Hệ thống lưu câu trả lời và số token đã dùng. |
| Postconditions | Hội thoại được lưu và xem lại được sau khi tải lại trang |
| Alternative Flows | 2a. Quá 10 câu/phút: trả 429.<br>2b. Câu hỏi rỗng hoặc dài hơn 2.000 ký tự: trả 400.<br>4a. Nhân viên hỏi đơn của người khác hoặc quản lý kho hỏi đơn bán: tool trả "không tìm thấy trong phạm vi được xem".<br>5a. Câu hỏi yêu cầu bỏ qua luật, tiết lộ cấu hình hoặc khóa: trợ lý từ chối. |
| Exception Flows | E1. Chưa cấu hình khóa API hoặc dịch vụ AI lỗi: trả 503 với thông báo thân thiện. |
<!-- table:noheader -->
^Bảng: Use Case hỏi đáp với trợ lý AI

## 2. Biểu đồ tuần tự chức năng

### 2.1. Biểu đồ tuần tự chức năng đăng nhập

Giao diện gửi email và mật khẩu tới API; dịch vụ xác thực dùng UserManager kiểm tra tài khoản, trạng thái khóa và mật khẩu, sau đó phát JWT kèm vai trò. Token được lưu mã hóa ở phiên trình duyệt.

[[Hình: Biểu đồ tuần tự chức năng đăng nhập | Tuần tự - Đăng nhập]]

### 2.2. Biểu đồ tuần tự chức năng lập đơn bán và trừ tồn kho

Dịch vụ bán hàng đọc toàn bộ sản phẩm của đơn bằng một truy vấn, kiểm tra tồn mọi dòng trước khi mở giao dịch; trong giao dịch, mỗi dòng được ghi qua sổ kho (StockLedger) rồi xác nhận một lần.

[[Hình: Biểu đồ tuần tự chức năng lập đơn bán | Tuần tự - Bán hàng]]

### 2.3. Biểu đồ tuần tự chức năng lập và duyệt phiếu nhập

[[Hình: Biểu đồ tuần tự chức năng lập và duyệt phiếu nhập | Tuần tự - Duyệt phiếu nhập]]

### 2.4. Biểu đồ tuần tự chức năng hủy đơn bán

[[Hình: Biểu đồ tuần tự chức năng hủy đơn bán | Tuần tự - Hủy đơn bán]]

### 2.5. Biểu đồ tuần tự chức năng hỏi đáp với trợ lý AI

Dịch vụ trợ lý lưu câu hỏi trước khi gọi mô hình, truy xuất tài liệu, gọi Claude API dạng stream; khi mô hình trả về yêu cầu gọi tool, máy chủ thực thi truy vấn và gửi kết quả về cho tới khi có câu trả lời cuối cùng.

[[Hình: Biểu đồ tuần tự chức năng hỏi đáp với trợ lý AI | Tuần tự - Trợ lý AI]]

## 3. Biểu đồ hoạt động chức năng

### 3.1. Biểu đồ hoạt động chức năng đăng nhập

[[Hình: Biểu đồ hoạt động chức năng đăng nhập | Hoạt động - Đăng nhập]]

### 3.2. Biểu đồ hoạt động chức năng nhập kho

[[Hình: Biểu đồ hoạt động chức năng nhập kho | Hoạt động - Nhập kho]]

### 3.3. Biểu đồ hoạt động chức năng bán hàng

[[Hình: Biểu đồ hoạt động chức năng bán hàng | Hoạt động - Bán hàng]]

### 3.4. Biểu đồ hoạt động chức năng hủy đơn bán

[[Hình: Biểu đồ hoạt động chức năng hủy đơn bán | Hoạt động - Hủy đơn bán]]

### 3.5. Biểu đồ hoạt động chức năng hỏi đáp với trợ lý AI

[[Hình: Biểu đồ hoạt động chức năng hỏi đáp với trợ lý AI | Hoạt động - Trợ lý AI]]

### 3.6. Biểu đồ trạng thái chứng từ

Phiếu nhập có ba trạng thái Nháp, Đã duyệt, Đã hủy; đơn bán có hai trạng thái Hoàn tất, Đã hủy. Mọi chuyển trạng thái làm thay đổi tồn kho đều ghi sổ kho.

[[Hình: Biểu đồ trạng thái phiếu nhập và đơn bán | Trạng thái chứng từ]]

## 4. Biểu đồ lớp

### 4.1. Biểu đồ lớp thực thể

[[Hình: Biểu đồ lớp thực thể (Domain) | Lớp - Thực thể]]

### 4.2. Biểu đồ lớp nghiệp vụ kho và bán hàng

[[Hình: Biểu đồ lớp nghiệp vụ kho và bán hàng | Lớp - Nghiệp vụ kho và bán hàng]]

### 4.3. Biểu đồ lớp trợ lý AI

[[Hình: Biểu đồ lớp trợ lý AI | Lớp - Trợ lý AI]]

<!-- include: BaoCao_DATN_ChiTiet_P3.md -->
