/**
 * E-Notary: máy chủ trung gian nhận góp ý / báo lỗi từ add-in Word và chuyển tới
 * Telegram của quản trị viên (và email nếu có). Token Telegram chỉ nằm ở đây, trong
 * Script properties, không nằm trong add-in.
 *
 * Script properties (Project Settings > Script properties):
 *   TELEGRAM_TOKEN    token bot lấy từ @BotFather
 *   TELEGRAM_CHAT_ID  chat id nhận tin (chạy hàm layChatId để xem)
 *   ADMIN_EMAIL       (tuỳ chọn) email nhận thêm một bản
 *
 * Hướng dẫn đầy đủ: Deploy/gop-y/README.md
 */

var GIOI_HAN_MOI_GIO = 30;           // tối đa số góp ý nhận trong một giờ (chống spam)
var DO_DAI_NOI_DUNG_TOI_DA = 3000;   // Telegram giới hạn 4096 ký tự mỗi tin
var KICH_THUOC_GOI_TOI_DA = 4000000; // ~4 MB, đủ cho ảnh chụp JPEG

function doPost(e) {
  try {
    if (!e) {
      // Bấm Chạy khi ô chọn hàm đang là doPost: hàm này để add-in gọi, không chạy tay.
      Logger.log('doPost là hàm add-in gọi tới, không chạy tay. Muốn lấy chat id: ở ô chọn hàm ' +
                 '(cạnh nút Gỡ lỗi) chọn layChatId rồi bấm Chạy. Muốn gửi thử: chọn guiThu.');
      return traVe_({ ok: false, loi: 'không có dữ liệu' });
    }
    if (!e.postData || !e.postData.contents) return traVe_({ ok: false, loi: 'không có dữ liệu' });
    if (e.postData.contents.length > KICH_THUOC_GOI_TOI_DA) return traVe_({ ok: false, loi: 'gói tin quá lớn' });

    var d = JSON.parse(e.postData.contents);
    if (!d || !d.noiDung || !String(d.noiDung).trim()) return traVe_({ ok: false, loi: 'thiếu nội dung' });
    if (!conTrongGioiHan_()) return traVe_({ ok: false, loi: 'máy chủ đang nhận quá nhiều góp ý, thử lại sau' });

    var props = PropertiesService.getScriptProperties();
    var token = props.getProperty('TELEGRAM_TOKEN');
    var chatId = props.getProperty('TELEGRAM_CHAT_ID');
    var email = props.getProperty('ADMIN_EMAIL');
    if (!(token && chatId) && !email) return traVe_({ ok: false, loi: 'máy chủ góp ý chưa cấu hình Telegram/email' });

    var tin = soanTin_(d);
    var anh = d.anhJpegBase64
      ? Utilities.newBlob(Utilities.base64Decode(d.anhJpegBase64), 'image/jpeg', (d.maPhieu || 'anh') + '.jpg')
      : null;

    if (token && chatId) {
      guiTelegram_(token, 'sendMessage', { chat_id: chatId, text: tin });
      if (anh) guiTelegram_(token, 'sendPhoto', { chat_id: chatId, caption: 'Ảnh chụp kèm phiếu ' + (d.maPhieu || ''), photo: anh });
    }
    if (email) {
      MailApp.sendEmail({
        to: email,
        subject: '[E-Notary] ' + (d.loai || 'Góp ý') + ' ' + (d.maPhieu || ''),
        body: tin,
        attachments: anh ? [anh] : []
      });
    }
    return traVe_({ ok: true, maPhieu: d.maPhieu || '' });
  } catch (err) {
    return traVe_({ ok: false, loi: String(err && err.message || err) });
  }
}

// Mở URL web app bằng trình duyệt để kiểm tra đã triển khai đúng.
function doGet() {
  return traVe_({ ok: true, ghiChu: 'Máy chủ góp ý E-Notary đang chạy. Add-in gửi bằng POST.' });
}

function soanTin_(d) {
  var noiDung = String(d.noiDung || '');
  if (noiDung.length > DO_DAI_NOI_DUNG_TOI_DA) noiDung = noiDung.substring(0, DO_DAI_NOI_DUNG_TOI_DA) + '… (đã cắt bớt)';
  return [
    '📩 ' + (d.loai || 'Góp ý') + ' · ' + (d.maPhieu || ''),
    '',
    noiDung,
    '',
    '👤 Liên hệ: ' + (d.lienHe || '(không để lại)'),
    '🧩 E-Notary ' + (d.phienBan || '?') + ' · ' + (d.word || '?'),
    '💻 ' + (d.windows || '?') + ' · .NET ' + (d.dotnet || '?'),
    '🕒 ' + (d.thoiGian || '')
  ].join('\n');
}

function guiTelegram_(token, phuongThuc, thamSo) {
  var res = UrlFetchApp.fetch('https://api.telegram.org/bot' + token + '/' + phuongThuc, {
    method: 'post',
    payload: thamSo,
    muteHttpExceptions: true
  });
  if (res.getResponseCode() !== 200) {
    throw new Error('Telegram ' + phuongThuc + ' lỗi ' + res.getResponseCode() + ': ' + res.getContentText());
  }
}

function conTrongGioiHan_() {
  var lock = LockService.getScriptLock();
  lock.waitLock(5000);
  try {
    var cache = CacheService.getScriptCache();
    var khoa = 'dem_' + Utilities.formatDate(new Date(), 'GMT', 'yyyyMMddHH');
    var soLan = Number(cache.get(khoa) || 0) + 1;
    cache.put(khoa, String(soLan), 3600);
    return soLan <= GIOI_HAN_MOI_GIO;
  } finally {
    lock.releaseLock();
  }
}

function traVe_(obj) {
  return ContentService.createTextOutput(JSON.stringify(obj)).setMimeType(ContentService.MimeType.JSON);
}

// ---------------- Chạy tay trong trình soạn Apps Script ----------------

// Nhắn một tin bất kỳ cho bot (hoặc thêm bot vào nhóm rồi nhắn trong nhóm), sau đó chạy hàm này
// và xem Execution log để lấy chat id.
function layChatId() {
  var token = PropertiesService.getScriptProperties().getProperty('TELEGRAM_TOKEN');
  if (!token) { Logger.log('Chưa đặt TELEGRAM_TOKEN trong Script properties.'); return; }
  var res = UrlFetchApp.fetch('https://api.telegram.org/bot' + token + '/getUpdates', { muteHttpExceptions: true });
  var tl = JSON.parse(res.getContentText());
  if (tl.error_code === 409) {
    Logger.log('Bot đang có webhook nên không đọc được tin. Cách lấy chat id không đụng tới webhook: ' +
               'nhắn @userinfobot trên Telegram để biết Id của bạn (đó là chat id khi nhắn riêng với bot; ' +
               'nhớ bấm Start với bot của mình). Nếu webhook không còn dùng thì mở ' +
               'https://api.telegram.org/bot<TOKEN>/deleteWebhook rồi chạy lại hàm này.');
    return;
  }
  if (!tl.ok) { Logger.log('Telegram báo lỗi: ' + res.getContentText()); return; }
  var ketQua = tl.result || [];
  if (!ketQua.length) { Logger.log('Chưa thấy tin nào. Nhắn một tin cho bot rồi chạy lại.'); return; }
  ketQua.forEach(function (u) {
    var m = u.message || u.channel_post || u.my_chat_member;
    if (m && m.chat) Logger.log('chat id: ' + m.chat.id + '   (' + (m.chat.title || m.chat.first_name || m.chat.type) + ')');
  });
}

// Gửi thử một góp ý mẫu, như add-in gửi.
function guiThu() {
  var ketQua = doPost({ postData: { contents: JSON.stringify({
    maPhieu: 'GY-THU', loai: 'Góp ý khác', noiDung: 'Tin thử từ Apps Script.',
    lienHe: 'Quản trị viên', phienBan: 'thử', word: '-', windows: '-', dotnet: '-',
    thoiGian: Utilities.formatDate(new Date(), 'Asia/Ho_Chi_Minh', 'dd/MM/yyyy HH:mm')
  }) } });
  Logger.log(ketQua.getContent());
}
