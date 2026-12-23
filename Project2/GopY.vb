Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Net
Imports System.Runtime.InteropServices
Imports System.Web.Script.Serialization
Imports Microsoft.Win32

' Góp ý / báo lỗi: gửi về máy chủ trung gian (Google Apps Script, xem Deploy\gop-y),
' máy chủ đó giữ token Telegram và chuyển tin tới quản trị viên. Add-in không giữ token nào.
Module GopY
    ' CI thay chuỗi này bằng biến FEEDBACK_URL của repo. Có thể ghi đè bằng registry "FeedbackUrl".
    Private Const UrlLucBuild As String = "__FEEDBACK_URL__"

    Public ReadOnly LoaiGopY As String() = {"Báo lỗi", "Yêu cầu tính năng", "Góp ý khác"}

    Public Function LayUrlGopY() As String
        Dim u As String = GetRegistrySetting("FeedbackUrl", "")
        If Not String.IsNullOrEmpty(u) AndAlso u.StartsWith("https://") Then Return u.Trim()
        If UrlLucBuild.StartsWith("https://") Then Return UrlLucBuild
        Return ""
    End Function

    Public Function ThuMucChoGui() As String
        Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "E-Notary\gop-y-chua-gui")
    End Function

    Public Function TaoMaPhieu() As String
        Const kyTu As String = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"
        Dim r As New Random()
        Dim duoi As String = ""
        For i As Integer = 1 To 4
            duoi &= kyTu(r.Next(kyTu.Length))
        Next
        Return $"GY-{Date.Now:yyMMdd}-{duoi}"
    End Function

    Public Function PhienBanAddin() As String
        Return GetType(GopY).Assembly.GetName().Version.ToString()
    End Function

    ' ---------------- Thông tin máy ----------------

    Public Function ThongTinWindows() As String
        Try
            Using k As RegistryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\Windows NT\CurrentVersion")
                Dim ten As String = CStr(k.GetValue("ProductName", "Windows"))
                Dim build As String = CStr(k.GetValue("CurrentBuild", ""))
                Dim ban As String = CStr(k.GetValue("DisplayVersion", k.GetValue("ReleaseId", "")))
                Dim soBuild As Integer
                If Integer.TryParse(build, soBuild) AndAlso soBuild >= 22000 Then ten = ten.Replace("Windows 10", "Windows 11")
                Return $"{ten} {ban} (build {build}, {If(Environment.Is64BitOperatingSystem, "64-bit", "32-bit")})".Replace("  ", " ")
            End Using
        Catch ex As Exception
            Return Environment.OSVersion.VersionString
        End Try
    End Function

    Public Function ThongTinWord() As String
        Try
            Dim app = Globals.ThisAddIn.Application
            Return $"Word {app.Version} build {app.Build} ({If(Environment.Is64BitProcess, "64-bit", "32-bit")})"
        Catch ex As Exception
            Return "Word ?"
        End Try
    End Function

    Public Function ThongTinDotNet() As String
        Dim release As Integer = 0
        Try
            Using k As RegistryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full")
                If k IsNot Nothing Then release = CInt(k.GetValue("Release", 0))
            End Using
        Catch ex As Exception
        End Try
        Dim ten As String
        Select Case release
            Case Is >= 533320 : ten = "4.8.1"
            Case Is >= 528040 : ten = "4.8"
            Case Is >= 461808 : ten = "4.7.2"
            Case Is >= 461308 : ten = "4.7.1"
            Case Is >= 460798 : ten = "4.7"
            Case Is >= 394802 : ten = "4.6.2"
            Case Is >= 394254 : ten = "4.6.1"
            Case Is >= 393295 : ten = "4.6"
            Case Is >= 379893 : ten = "4.5.2"
            Case Is >= 378675 : ten = "4.5.1"
            Case Is >= 378389 : ten = "4.5"
            Case Else : ten = "4.0"
        End Select
        Return If(release > 0, $"{ten} ({release})", ten)
    End Function

    ' ---------------- Ảnh chụp cửa sổ Word ----------------

    <StructLayout(LayoutKind.Sequential)>
    Private Structure RECT
        Public Left As Integer
        Public Top As Integer
        Public Right As Integer
        Public Bottom As Integer
    End Structure

    <DllImport("user32.dll")>
    Private Function GetForegroundWindow() As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Function GetWindowRect(hWnd As IntPtr, ByRef r As RECT) As Boolean
    End Function

    ' Chụp cửa sổ đang ở trên cùng (là Word, vì người dùng vừa bấm nút trên ribbon).
    ' Gọi trước khi mở form để form không lọt vào ảnh.
    Public Function ChupCuaSoWord() As Bitmap
        Try
            Dim r As RECT
            If Not GetWindowRect(GetForegroundWindow(), r) Then Return Nothing
            Dim rong As Integer = r.Right - r.Left, cao As Integer = r.Bottom - r.Top
            If rong < 50 OrElse cao < 50 Then Return Nothing
            Dim bmp As New Bitmap(rong, cao)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.CopyFromScreen(r.Left, r.Top, 0, 0, New Size(rong, cao))
            End Using
            Return bmp
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    ' JPEG, rộng tối đa 1600px, để gói tin nhỏ.
    Public Function AnhSangBase64(bmp As Bitmap) As String
        Dim tiLe As Double = Math.Min(1.0, 1600.0 / bmp.Width)
        Using nho As New Bitmap(bmp, New Size(CInt(bmp.Width * tiLe), CInt(bmp.Height * tiLe)))
            Using ms As New MemoryStream()
                Dim jpeg As ImageCodecInfo = ImageCodecInfo.GetImageEncoders().First(Function(c) c.MimeType = "image/jpeg")
                Using thamSo As New EncoderParameters(1)
                    thamSo.Param(0) = New EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 80L)
                    nho.Save(ms, jpeg, thamSo)
                End Using
                Return Convert.ToBase64String(ms.ToArray())
            End Using
        End Using
    End Function

    ' ---------------- Gửi ----------------

    Public Function TaoGoiTin(maPhieu As String, loai As String, noiDung As String, lienHe As String, anhBase64 As String) As String
        Dim d As New Dictionary(Of String, Object) From {
            {"maPhieu", maPhieu},
            {"loai", loai},
            {"noiDung", noiDung},
            {"lienHe", lienHe},
            {"phienBan", PhienBanAddin()},
            {"word", ThongTinWord()},
            {"windows", ThongTinWindows()},
            {"dotnet", ThongTinDotNet()},
            {"thoiGian", Date.Now.ToString("dd/MM/yyyy HH:mm")}
        }
        If Not String.IsNullOrEmpty(anhBase64) Then d("anhJpegBase64") = anhBase64
        Return New JavaScriptSerializer() With {.MaxJsonLength = Integer.MaxValue}.Serialize(d)
    End Function

    Public Sub BatTls12()
        Try
            ' Add-in nhắm .NET 4.0 nên không có hằng Tls12; 3072 = TLS 1.2 (chạy được khi máy có .NET 4.5 trở lên).
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or CType(3072, SecurityProtocolType)
        Catch ex As NotSupportedException
        End Try
        ServicePointManager.Expect100Continue = False
    End Sub

    ' Gửi một gói tin; trả về "" nếu thành công, ngược lại là mô tả lỗi.
    Public Function GuiGoiTin(url As String, json As String) As String
        Try
            BatTls12()
            Dim req As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            req.Method = "POST"
            req.ContentType = "application/json; charset=utf-8"
            req.Timeout = 30000
            req.AllowAutoRedirect = True
            Dim body As Byte() = System.Text.Encoding.UTF8.GetBytes(json)
            req.ContentLength = body.Length
            Using s As Stream = req.GetRequestStream()
                s.Write(body, 0, body.Length)
            End Using
            Dim traLoi As String
            Using resp As WebResponse = req.GetResponse(), sr As New StreamReader(resp.GetResponseStream(), System.Text.Encoding.UTF8)
                traLoi = sr.ReadToEnd()
            End Using
            If traLoi.TrimStart().StartsWith("<") Then Return "máy chủ góp ý trả về trang web thay vì kết quả (kiểm tra lại cách triển khai Apps Script)"
            Dim kq = New JavaScriptSerializer().Deserialize(Of Dictionary(Of String, Object))(traLoi)
            If kq IsNot Nothing AndAlso kq.ContainsKey("ok") AndAlso CBool(kq("ok")) Then Return ""
            Return If(kq IsNot Nothing AndAlso kq.ContainsKey("loi"), CStr(kq("loi")), "máy chủ trả lời không hợp lệ")
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Public Sub LuuChoGui(maPhieu As String, json As String)
        Directory.CreateDirectory(ThuMucChoGui())
        File.WriteAllText(Path.Combine(ThuMucChoGui(), maPhieu & ".json"), json, System.Text.Encoding.UTF8)
    End Sub

    Public Function SoGopYChoGui() As Integer
        Dim thuMuc As String = ThuMucChoGui()
        If Not Directory.Exists(thuMuc) Then Return 0
        Return Directory.GetFiles(thuMuc, "*.json").Length
    End Function

    ' Gửi bù các góp ý trước đó chưa gửi được; trả về số góp ý đã gửi bù.
    Public Function GuiBu(url As String) As Integer
        Dim thuMuc As String = ThuMucChoGui()
        If Not Directory.Exists(thuMuc) Then Return 0
        Dim daGui As Integer = 0
        For Each f As String In Directory.GetFiles(thuMuc, "*.json")
            Try
                If GuiGoiTin(url, File.ReadAllText(f, System.Text.Encoding.UTF8)) = "" Then
                    File.Delete(f)
                    daGui += 1
                End If
            Catch ex As Exception
            End Try
        Next
        Return daGui
    End Function
End Module
