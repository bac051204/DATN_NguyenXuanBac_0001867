# Dựng báo cáo Word từ Markdown

Báo cáo đồ án chi tiết được viết bằng Markdown (`../BaoCao_DATN_ChiTiet.md` và các phần `_P2`, `_P3`, `_P4` được nhúng bằng `<!-- include: ... -->`), rồi dựng thành Word theo form mẫu (bìa có khung, header "Họ tên, MSSV, Lớp", phần đầu không đánh số trang, phần chính đánh số từ 1, hình/bảng đánh số bằng trường SEQ để Word tạo mục lục hình và mục lục bảng).

```
cd docs/BaoCao/tools
npm install docx@9
node thesis2docx.js ../BaoCao_DATN_ChiTiet.md ../DATN_NguyenXuanBac_QuanLyBanHangVaKho.docx "Nguyễn Xuân Bắc, <MSSV>, <Lớp>"
```

Mở file trong Word → chọn "Yes" khi được hỏi cập nhật trường (hoặc Ctrl+A rồi F9) để điền số trang cho mục lục, mục lục hình, mục lục bảng.

Cú pháp riêng trong Markdown:

| Cú pháp | Ý nghĩa |
|---|---|
| `[[Hình: Tên hình \| tên trang draw.io]]` | Ô chèn hình + chú thích "Hình N: …" |
| `^Bảng: Tên bảng` (ngay dưới bảng) | Chú thích "Bảng N: …" |
| `<!-- table:noheader -->` / `<!-- table:plain -->` (ngay dưới bảng) | Bảng đặc tả không dòng tiêu đề / bảng không viền |
| `!cb`, `!c`, `!r`, `!rb`, `!p` + nội dung | Dòng căn giữa đậm, căn giữa, căn phải, căn phải đậm, căn trái |
| `<!-- pagebreak -->`, `<!-- toc -->`, `<!-- lof -->`, `<!-- lot -->`, `<!-- mainmatter -->` | Ngắt trang, mục lục, mục lục hình, mục lục bảng, bắt đầu phần đánh số trang |
