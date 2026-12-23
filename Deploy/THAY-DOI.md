# Thay đổi của E-Notary

Mục `##` đầu tiên là **bản sắp phát hành**:
- Số ở tiêu đề (ví dụ `## 1.3.0`) là số phiên bản của các bản build (thêm số lần build ở cuối,
  ví dụ 1.3.0.25).
- Nội dung bên dưới tiêu đề hiện trong thông báo "Có bản mới" trên Word, nên viết ngắn gọn,
  cho người dùng đọc.

Cách phát hành: xem mục *Phát hành bản mới cho mọi người* trong `Deploy/README.md`.

## 1.4.1

- Gọn hơn: bỏ các hình ảnh không còn dùng trong add-in.
- Mã nguồn công khai (giấy phép GPL-3.0).

## 1.4.0

- Nút **Soát lỗi** mới: một bảng liệt kê mọi lỗi, bấm đúp để tới đúng chỗ trong văn bản.
- Soát thêm: ô nhập chưa điền, dòng chấm, chữ đỏ của mẫu còn sót; số tiền ghi bằng số và bằng
  chữ không khớp nhau.
- Khi bấm In: các lỗi hiện chung một bảng, chọn "In tiếp" hoặc "Dừng in để sửa"; bật/tắt
  từng bài soát ngay trên bảng.

## 1.3.1

- Khung ông/bà thêm tùy chọn trình bày: mỗi mục một dòng, tên và ngày sinh cùng dòng, hoặc
  tất cả trên một dòng.
- Khung ông/bà có thể bỏ tab, ghi liền "Ông: …".

## 1.3.0

- Đổi tên thành E-Notary.
- Nút ngày lời chứng điền luôn chỗ "vào ngày … (ngày … tháng … năm …)" ở phần dưới lời chứng.
- Tùy chỉnh kiểu ngày (ngày 21 tháng 12 năm 2026 hoặc ngày 21/12/2026) và khung ông/bà
  (số người, dòng ngày sinh, tên giấy tờ, ngày cấp, dòng địa chỉ, vị trí dấu hai chấm).
- Tự nhập danh sách công chứng viên.
- Soát trước khi in: so từng số giấy tờ trong lời chứng với phần đầu văn bản; cảnh báo ngày
  lời chứng chỉ hiện một lần.
- Nút Góp ý / Báo lỗi gửi thẳng tới quản trị viên.
- Tự báo khi có bản mới.
- Sửa lỗi form số tờ số trang; bỏ nút Đánh số quyển.
- Bộ cài mới chạy offline, cài được cả trên máy Windows ghost; chỉ cần .NET Framework 4.
