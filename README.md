# E-Notary Add-in cho Word

Add-in miễn phí, mã nguồn mở cho Microsoft Word, hỗ trợ soạn thảo văn bản công chứng.
Trang tải: https://enotary.io.vn/phan-mem

**[Tải bản mới nhất](https://github.com/phamngocson6596/enotary-releases/releases/latest)**
(mục *Assets* ở cuối trang).

## Tính năng

- **Ngày lời chứng**: điền câu "Hôm nay, ngày …" và chỗ "vào ngày … (ngày … tháng … năm …)"
  phía dưới; có kiểu kèm giờ và kiểu chừa trống ngày.
- **Công chứng viên**: điền tên vào lời chứng và khung chữ ký; danh sách công chứng viên tự nhập.
- **Khung ông/bà**: tùy chỉnh số người, dòng ngày sinh, tên giấy tờ, ngày cấp, dòng địa chỉ.
- Tiền số thành chữ, số tờ số trang, đánh số trang, căn lề, xóa màu.
- **Soát lỗi**: ngày lời chứng, số giấy tờ của đương sự, số tiền bằng số và bằng chữ, chỗ trống
  chưa điền; chạy cả khi bấm In.
- **Góp ý / Báo lỗi** gửi thẳng cho quản trị viên; tự báo khi có bản mới.

## Yêu cầu

- Windows 7 trở lên, Microsoft Word (Office 2010 trở lên).
- .NET Framework 4 và VSTO Runtime: đa số máy đã có sẵn; nếu thiếu, dùng bản cài đầy đủ.

## Cài đặt

1. Mở [bản mới nhất](https://github.com/phamngocson6596/enotary-releases/releases/latest),
   tải `E-Notary-<phiên bản>.zip` (khoảng 1 MB).
2. Giải nén ra một thư mục, bấm đúp **`CaiDat.cmd`**.
   Windows hỏi có chạy tệp tải từ Internet không thì chọn **Run / Chạy**.
3. Mở Word: tab **E-Notary** hiện trên ribbon.

Nếu `CaiDat.cmd` báo máy thiếu .NET Framework 4 hoặc VSTO Runtime: tải
`E-Notary-<phiên bản>-kem-NET-VSTO.zip` (khoảng 90 MB, chạy được không cần mạng), giải nén,
bấm chuột phải `CaiDat.cmd`, chọn **Run as administrator**.

## Cập nhật

E-Notary tự báo khi có bản mới (mỗi ngày kiểm tra một lần, hoặc vào **Cài đặt, Kiểm tra cập
nhật**). Tải bản mới, tắt Word, giải nén, chạy `CaiDat.cmd`. Không cần gỡ bản cũ.

## Gỡ cài đặt

Chạy `GoCaiDat.cmd` trong thư mục bộ cài.

## Gặp lỗi

- **Word không nạp add-in sau khi cài**: bấm chuột phải file zip, **Properties**, tick
  **Unblock**, OK, giải nén lại rồi chạy lại `CaiDat.cmd`.
- **Không thấy tab E-Notary**: trong Word vào **File, Options, Add-ins**, mục *Manage* chọn
  **COM Add-ins**, bấm **Go**, đánh dấu E-Notary. Nếu nằm trong *Disabled Items* thì bật lại ở đó.
- Lỗi khác hoặc muốn thêm tính năng: trong Word, tab E-Notary, bấm **Góp ý / Báo lỗi**.

## Mã nguồn

VB.NET, VSTO, .NET Framework 4.0. Project nằm ở `Project2/`; cách build, đóng gói và phát hành
xem [Deploy/README.md](Deploy/README.md). Máy chủ nhận góp ý (Google Apps Script chuyển tin
sang Telegram): [Deploy/gop-y/README.md](Deploy/gop-y/README.md).

Mọi đóng góp đều hoan nghênh qua *Issues* và *Pull requests*.

## Giấy phép

[GNU GPL v3.0](LICENSE): được dùng, sửa và phát hành lại; bản phát hành lại (kể cả bản đã
sửa) phải công khai mã nguồn và giữ giấy phép GPL-3.0. Tên "E-Notary" dùng để chỉ bản do
dự án này phát hành: bản sửa đổi phát hành riêng vui lòng đặt tên khác.
