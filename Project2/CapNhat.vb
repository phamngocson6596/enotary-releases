Imports System.Diagnostics
Imports System.IO
Imports System.Net
Imports System.Threading
Imports System.Web.Script.Serialization
Imports System.Windows.Forms

' Bản phát hành mới nhất, đọc từ latest.json trong kho phát hành công khai.
Public Class ThongTinBanMoi
    Public Property PhienBan As Version
    Public Property Ngay As String = ""
    Public Property TaiVe As String = ""
    Public Property TaiDayDu As String = ""
    Public Property Trang As String = ""
    Public Property GhiChu As String = ""
End Class

' Kiểm tra bản mới: mỗi ngày một lần, 30 giây sau khi mở Word, chạy nền để Word không bị chậm.
' Có bản mới thì hiện nút trên ribbon và một thông báo nhỏ ở góc màn hình (không giành focus).
Module CapNhat
    ' CI thay chuỗi này bằng biến RELEASES_REPO (dạng chu-so-huu/ten-kho).
    ' Ghi đè được bằng registry "UpdateRepo".
    Private Const KhoLucBuild As String = "__RELEASES_REPO__"

    Private cauNoi As Control           ' chuyển kết quả từ luồng nền về luồng giao diện của Word
    Private henGio As System.Windows.Forms.Timer
    Public BanMoiNhat As ThongTinBanMoi ' bản mới tìm được gần nhất, nếu có

    Private Function KhoPhatHanh() As String
        Dim kho As String = GetRegistrySetting("UpdateRepo", "")
        If String.IsNullOrEmpty(kho) AndAlso Not KhoLucBuild.StartsWith("__") Then kho = KhoLucBuild
        If String.IsNullOrEmpty(kho) Then Return ""
        kho = kho.Trim().Trim("/"c)
        If kho.Split("/"c).Length <> 2 Then Return ""
        Return kho
    End Function

    Public Function DuongDanThongTin() As String
        Dim kho As String = KhoPhatHanh()
        If kho = "" Then Return ""
        Return $"https://github.com/{kho}/releases/latest/download/latest.json"
    End Function

    Public Function PhienBanHienTai() As Version
        Return GetType(CapNhat).Assembly.GetName().Version
    End Function

    ' Gọi trong ThisAddIn_Startup (luồng giao diện).
    Public Sub HenKiemTraKhiKhoiDong()
        Try
            If DuongDanThongTin() = "" Then Return
            If GetRegistrySetting("UpdateLastCheck", "") = Date.Today.ToString("yyyy-MM-dd") Then Return
            TaoCauNoi()
            henGio = New System.Windows.Forms.Timer() With {.Interval = 30000}
            AddHandler henGio.Tick, AddressOf HenGio_Tick
            henGio.Start()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub HenGio_Tick(sender As Object, e As EventArgs)
        henGio.Stop()
        henGio.Dispose()
        henGio = Nothing
        BatDauKiemTra(tuDong:=True)
    End Sub

    ' Nút "Kiểm tra cập nhật" (luồng giao diện).
    Public Sub KiemTraNgay()
        If DuongDanThongTin() = "" Then
            MessageBox.Show("Bản này chưa cấu hình nơi phát hành nên không kiểm tra được bản mới.",
                            "Cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        TaoCauNoi()
        BatDauKiemTra(tuDong:=False)
    End Sub

    Private Sub TaoCauNoi()
        If cauNoi Is Nothing Then
            cauNoi = New Control()
            Dim h As IntPtr = cauNoi.Handle ' tạo handle ngay trên luồng giao diện
        End If
    End Sub

    Private Sub BatDauKiemTra(tuDong As Boolean)
        Dim url As String = DuongDanThongTin()
        Dim luong As New Thread(
            Sub()
                Dim loi As String = ""
                Dim t As ThongTinBanMoi = TaiThongTin(url, loi)
                Try
                    cauNoi.BeginInvoke(New System.Action(Sub() XuLyKetQua(t, loi, tuDong)))
                Catch ex As Exception
                End Try
            End Sub)
        luong.IsBackground = True
        luong.Start()
    End Sub

    Private Function TaiThongTin(url As String, ByRef loi As String) As ThongTinBanMoi
        Try
            BatTls12()
            Dim req As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            req.Method = "GET"
            req.Timeout = 20000
            req.UserAgent = "E-Notary/" & PhienBanHienTai().ToString()
            Dim noiDung As String
            Using resp As WebResponse = req.GetResponse(), sr As New StreamReader(resp.GetResponseStream(), System.Text.Encoding.UTF8)
                noiDung = sr.ReadToEnd()
            End Using
            Return DocThongTin(noiDung, loi)
        Catch ex As WebException When TypeOf ex.Response Is HttpWebResponse AndAlso
                                    CType(ex.Response, HttpWebResponse).StatusCode = HttpStatusCode.NotFound
            loi = "chưa có bản phát hành nào"
            Return Nothing
        Catch ex As Exception
            loi = ex.Message
            Return Nothing
        End Try
    End Function

    ' Tách riêng để dễ kiểm tra: đọc nội dung latest.json.
    Public Function DocThongTin(noiDung As String, ByRef loi As String) As ThongTinBanMoi
        Try
            Dim d = New JavaScriptSerializer().Deserialize(Of Dictionary(Of String, Object))(noiDung)
            Dim ver As Version = Nothing
            If d Is Nothing OrElse Not d.ContainsKey("phienBan") OrElse Not Version.TryParse(CStr(d("phienBan")), ver) Then
                loi = "thông tin phiên bản không hợp lệ"
                Return Nothing
            End If
            Return New ThongTinBanMoi With {
                .PhienBan = ver,
                .Ngay = LayChuoi(d, "ngay"),
                .TaiVe = LayChuoi(d, "taiVe"),
                .TaiDayDu = LayChuoi(d, "taiDayDu"),
                .Trang = LayChuoi(d, "trang"),
                .GhiChu = LayChuoi(d, "ghiChu")}
        Catch ex As Exception
            loi = "thông tin phiên bản không đọc được"
            Return Nothing
        End Try
    End Function

    Private Function LayChuoi(d As Dictionary(Of String, Object), khoa As String) As String
        If d.ContainsKey(khoa) AndAlso d(khoa) IsNot Nothing Then Return CStr(d(khoa))
        Return ""
    End Function

    Private Sub XuLyKetQua(t As ThongTinBanMoi, loi As String, tuDong As Boolean)
        If t Is Nothing Then
            If Not tuDong Then
                MessageBox.Show($"Không kiểm tra được bản mới: {loi}", "Cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            Return
        End If

        Try
            SetRegistrySetting("UpdateLastCheck", Date.Today.ToString("yyyy-MM-dd"))
        Catch ex As Exception
        End Try

        If t.PhienBan <= PhienBanHienTai() Then
            If Not tuDong Then
                MessageBox.Show($"Bạn đang dùng bản mới nhất ({PhienBanHienTai()}).", "Cập nhật",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            Return
        End If

        BanMoiNhat = t
        Dim daBoQua As Boolean = (GetRegistrySetting("UpdateSkipVersion", "") = t.PhienBan.ToString())
        If tuDong AndAlso daBoQua Then Return

        Try
            Globals.Ribbons.MyRibbon.HienNutBanMoi(t.PhienBan.ToString())
        Catch ex As Exception
        End Try
        Dim thongBao As New CapNhatForm(t, khongLayFocus:=tuDong)
        thongBao.Show()
    End Sub

    Public Sub BoQuaBanNay(t As ThongTinBanMoi)
        Try
            SetRegistrySetting("UpdateSkipVersion", t.PhienBan.ToString())
        Catch ex As Exception
        End Try
        Try
            Globals.Ribbons.MyRibbon.AnNutBanMoi()
        Catch ex As Exception
        End Try
    End Sub

    ' Chỉ mở liên kết tới đúng kho phát hành, phòng trường hợp latest.json bị sửa
    ' để mở một chương trình hay trang lạ trên máy người dùng.
    Public Function LienKetHopLe(url As String) As Boolean
        Dim kho As String = KhoPhatHanh()
        If kho = "" OrElse String.IsNullOrEmpty(url) Then Return False
        Return url.StartsWith($"https://github.com/{kho}/releases/", StringComparison.OrdinalIgnoreCase) AndAlso
               url.IndexOfAny(New Char() {""""c, " "c, ControlChars.Cr, ControlChars.Lf}) < 0
    End Function

    Public Sub MoLienKet(url As String)
        If Not LienKetHopLe(url) Then
            MessageBox.Show("Liên kết tải không hợp lệ.", "Cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Process.Start(url)
        Catch ex As Exception
            Clipboard.SetText(url)
            MessageBox.Show($"Không mở được trình duyệt. Đã chép liên kết, dán vào trình duyệt để tải:{vbCrLf}{url}",
                            "Cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub
End Module
