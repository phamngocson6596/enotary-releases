# Bộ cài E-Notary

Bộ cài chạy **offline**, không tải gì từ mạng, để cài được cả trên máy Windows bản ghost
đã tắt Windows Update hoặc lược bớt tính năng.

Add-in chỉ cần **.NET Framework 4.0 trở lên** và **VSTO Runtime**:

| Windows | .NET có sẵn | Phải cài thêm .NET? |
|---|---|---|
| Windows 10 / 11 (mọi bản, kể cả LTSB/LTSC) | 4.6 trở lên | Không |
| Windows 8 / 8.1 | 4.5 / 4.5.1 | Không |
| Windows 7 | 3.5 (bản ghost thường đã kèm 4.x) | Chỉ khi máy chưa có 4.x |

## Tải bản build sẵn

Bản phát hành: mục **Releases** của repo (bản *Latest*), có 2 file zip:
- `E-Notary-<phiên bản>.zip` (khoảng 1 MB): dùng cho hầu hết các máy.
- `E-Notary-<phiên bản>-kem-NET-VSTO.zip` (khoảng 90 MB): kèm bộ cài .NET 4.0 (49 MB) và
  VSTO Runtime (40 MB), cho máy mà bản nhẹ báo thiếu một trong hai thứ này.

Bản build thử của mỗi lần push: tab **Actions**, mở lần chạy, mục *Artifacts* (giữ 7 ngày).

## Cài đặt

1. Giải nén file zip ra một thư mục (không chạy thẳng trong file zip).
2. Bấm đúp **`CaiDat.cmd`**.
   - Chỉ khi máy thiếu .NET hoặc VSTO Runtime, script mới cần quyền Administrator:
     bấm chuột phải vào `CaiDat.cmd`, chọn **Run as administrator**.
3. Mở Word: tab **E-Notary** hiện trên ribbon.

Script tự làm:
- Kiểm tra .NET Framework 4. Thiếu thì cài từ `prereq\`: thử .NET 4.8 / 4.6.2 nếu có file,
  không được thì lùi về .NET 4.0 (cài được cả Win7 chưa SP1). Nếu dịch vụ Windows Update /
  Windows Modules Installer đang bị tắt (hay gặp ở bản ghost, làm bộ cài .NET báo lỗi
  `0x80070422`), tạm bật lại trong lúc cài rồi tắt lại như cũ.
- Kiểm tra VSTO Runtime (cài riêng hoặc đi kèm Office), thiếu thì cài `prereq\vstor_redist.exe`.
- Chép add-in vào `%LOCALAPPDATA%\E-Notary`, đăng ký với Word trong registry của người dùng
  và đưa vào danh sách tin cậy của VSTO, nên Word nạp add-in mà không hỏi lại.
  Không dùng `VSTOInstaller.exe` (trên nhiều máy nó lỗi
  *"Could not load file or assembly Microsoft.Office.BusinessApplications.Fba"*).
- Mỗi tài khoản Windows cần chạy `CaiDat.cmd` một lần. Cài bản mới: chạy lại `CaiDat.cmd`
  của bản mới, không cần gỡ bản trước.

## Gỡ cài đặt

Chạy `GoCaiDat.cmd`.

## Lỗi thường gặp

- **Báo "May dang co ban cai theo kieu cu"**: bản cũ cài bằng `setup.exe`.
  Gỡ trong Control Panel, mục Programs and Features, chọn TamaNotary, rồi chạy lại `CaiDat.cmd`.
- **Cài .NET xong vẫn báo thiếu**: khởi động lại máy rồi chạy lại `CaiDat.cmd`.
- **Word không nạp add-in sau khi cài** (thường gặp khi giải nén bằng Windows Explorer trên máy
  không có PowerShell 3): bấm chuột phải file zip, **Properties**, tick **Unblock**, bấm OK,
  giải nén lại rồi chạy lại `CaiDat.cmd`.
- **Không thấy tab E-Notary**: trong Word vào File, Options, Add-ins, mục Manage chọn
  COM Add-ins, bấm Go, đánh dấu E-Notary. Nếu nằm trong Disabled Items thì bật lại ở đó.

## Đóng gói thủ công (không qua GitHub)

1. Build project ở cấu hình Release bằng Visual Studio (cần workload *Office/SharePoint
   development*). Nếu VS hỏi đổi target framework, chọn **không đổi**: project tự lấy reference
   assemblies .NET 4.0 từ NuGet. Repo không kèm chứng chỉ ký: lần đầu build, vào **Project
   Properties**, **Signing**, bấm **Create Test Certificate**.
2. Tạo thư mục `Deploy\addin\`, chép từ `Project2\bin\Release\` các file:
   `TamaCOMAddin.vsto`, `TamaCOMAddin.dll.manifest`, `TamaCOMAddin.dll`,
   `TamaCOMAddin.dll.config`, `Microsoft.Office.Tools.Common.v4.0.Utilities.dll`.
   Không có `publickey.txt` thì lần đầu mở Word sẽ hỏi có tin add-in không, bấm Install.
3. Chép bộ cài phụ vào `Deploy\prereq\` nếu cần (xem `prereq\README.txt`).
4. Nén cả thư mục `Deploy` thành file zip.

## Phát hành bản mới cho mọi người

GitHub Actions build, tạo bản phát hành trong mục **Releases** kèm file `latest.json`. Add-in
đọc `latest.json` của bản *Latest* mỗi ngày một lần để báo có bản mới. Kho phát hành mặc định là
`phamngocson6596/enotary-releases` (đổi bằng biến `RELEASES_REPO` ở **Settings**, **Secrets and
variables**, **Actions**, tab *Variables*). Workflow chạy ngay trong kho đó thì không cần token;
chạy từ kho khác thì cần secret `RELEASES_TOKEN` (fine-grained token, *Contents: Read and write*
trên kho phát hành).

Biến `FEEDBACK_URL` (tab *Variables*) là địa chỉ máy chủ nhận góp ý, xem `gop-y/README.md`.
Không có biến này thì nút Góp ý lưu góp ý trên máy.

### Mỗi lần phát hành

1. Sửa `Deploy/THAY-DOI.md`: mục `##` đầu tiên là bản sắp phát hành (số phiên bản và vài dòng
   ghi chú cho người dùng).
2. Tab **Actions**, chọn **Build bo cai** ở cột trái, bấm **Run workflow**, chọn nhánh `main`,
   tick **Phat hanh cho moi nguoi**, bấm **Run workflow** màu xanh. Số phiên bản lấy từ tiêu đề
   đầu tiên của `THAY-DOI.md`. (Hoặc đẩy tag `v<số phiên bản>`, ví dụ `v1.4.1`.)
3. GitHub build và tạo bản `v1.4.1.<số lần build>`. Trong vòng một ngày, các máy đang mở Word
   sẽ thấy thông báo "Có bản E-Notary mới".
4. Sau khi phát hành, thêm mục mới lên đầu `THAY-DOI.md` cho lần sau.
