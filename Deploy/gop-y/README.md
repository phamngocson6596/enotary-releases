# Máy chủ góp ý E-Notary (Telegram)

Nút **Góp ý / Báo lỗi** trong add-in gửi góp ý tới một **Google Apps Script** (miễn phí,
không cần máy chủ). Script này giữ token bot Telegram và chuyển tin tới Telegram của
quản trị viên, gửi thêm email nếu muốn. Add-in không chứa token nào, nên giải nén DLL
cũng không lấy được bot.

Cài một lần, mất khoảng 10 phút.

## 1. Tạo bot Telegram

1. Trong Telegram, mở **@BotFather**, gửi `/newbot`, đặt tên (ví dụ *E-Notary Góp ý*)
   và username kết thúc bằng `bot`.
2. BotFather trả về **token** dạng `123456789:AA...`. Giữ kín token này.
3. Nhắn một tin bất kỳ cho bot vừa tạo. Muốn cả nhóm cùng nhận thì tạo nhóm Telegram,
   thêm bot vào nhóm rồi nhắn một tin trong nhóm.

## 2. Tạo Apps Script

1. Vào https://script.google.com, bấm **New project**, đặt tên *E-Notary góp ý*.
2. Xoá nội dung có sẵn trong `Code.gs`, dán toàn bộ file [`Code.gs`](Code.gs) này vào, bấm Save.
3. Bấm biểu tượng bánh răng **Project Settings / Cài đặt dự án**, kéo xuống
   **Script properties / Thuộc tính tập lệnh**, thêm:
   - `TELEGRAM_TOKEN`: token ở bước 1.
   - `ADMIN_EMAIL` (tuỳ chọn): email nhận thêm một bản. Gmail thường gửi được khoảng 100 email/ngày.
4. Quay lại trình soạn. Ở **ô chọn hàm** trên thanh công cụ (cạnh nút *Debug / Gỡ lỗi*,
   mặc định đang là `doPost`), chọn **`layChatId`**, rồi bấm **Run / Chạy**.
   Ô tìm kiếm (Ctrl+F) chỉ tìm chữ trong code, không chọn hàm để chạy.
   Lần đầu Google hỏi cấp quyền: chọn tài khoản, *Advanced / Nâng cao*, *Go to ... (unsafe)*, *Allow / Cho phép*.
   Xem **Execution log / Nhật ký thực thi**, chép số sau `chat id:` (nhóm thì là số âm).
   - Báo *"Chưa thấy tin nào"*: nhắn lại một tin cho bot rồi chạy lại. Telegram chỉ giữ tin
     chưa đọc của bot khoảng 24 giờ.
   - Báo bot đang có **webhook** (lỗi 409, bot đã gắn với dịch vụ khác): không cần xoá webhook.
     Nhắn **@userinfobot** trên Telegram để biết Id của bạn; đó là chat id khi nhắn riêng với
     bot (nhớ bấm Start với bot). Máy chủ góp ý chỉ gửi tin nên chạy được cả khi bot có webhook.
     Kiểm tra: mở `https://api.telegram.org/bot<TOKEN>/sendMessage?chat_id=<ID>&text=test`.
   - Dùng nhóm mà không thấy: trong nhóm gửi `/start@ten_bot_cua_ban` rồi chạy lại, vì bot
     trong nhóm mặc định chỉ thấy lệnh và tin nhắc tới nó.
5. Thêm Script property `TELEGRAM_CHAT_ID` = số vừa chép.
6. Ở ô chọn hàm chọn **`guiThu`**, bấm Run / Chạy: Telegram nhận được một tin thử là đúng.

## 3. Triển khai thành Web app

1. Bấm **Deploy / Triển khai**, chọn **New deployment** (triển khai mới), bấm bánh răng
   chọn loại **Web app / Ứng dụng web**.
2. *Execute as*: **Me** (chính bạn). *Who has access*: **Anyone / Bất kỳ ai**. Bấm **Deploy**.
3. Chép **Web app URL** (dạng `https://script.google.com/macros/s/.../exec`).
   Mở URL đó bằng trình duyệt: thấy `"ok":true` là đã chạy.

*Anyone* nghĩa là ai có URL cũng gửi được góp ý tới đây. Script chặn quá 30 góp ý mỗi giờ
để tránh spam, và token vẫn nằm kín trong Script properties.

## 4. Gắn URL vào add-in

Trên GitHub: repo, **Settings**, **Secrets and variables**, **Actions**, tab **Variables**,
**New repository variable**:
- Name: `FEEDBACK_URL`
- Value: Web app URL ở bước 3

Rồi build lại: vào tab **Actions**, mở lần build gần nhất, bấm **Re-run all jobs**
(hoặc push code mới). Bản build mới trên Releases sẽ gửi góp ý về Telegram.

Chưa gắn URL thì nút Góp ý vẫn dùng được: góp ý được lưu trên máy
(`%LOCALAPPDATA%\E-Notary\gop-y-chua-gui`) và tự gửi bù khi có bản có URL.

## Sửa script sau này

Sửa `Code.gs`, Save, rồi **Deploy**, **Manage deployments**, bấm bút chì,
*Version*: **New version**, **Deploy**. URL giữ nguyên, không cần build lại add-in.
