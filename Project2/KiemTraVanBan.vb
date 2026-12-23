Imports System.Text.RegularExpressions

' Một chỗ ghi tiền mà phần chữ không khớp phần số.
Public Class SaiTien
    Public Property SoGoc As String        ' ví dụ "1.500.000.000"
    Public Property ChuTrongVanBan As String
    Public Property ChuDung As String      ' ví dụ "Một tỷ năm trăm triệu đồng"
End Class

' Các phép kiểm tra chỉ làm việc với chữ (không gọi Word), để kiểm thử được riêng.
Module KiemTraVanBan
    Public Const LoiChungHeading As String = "LỜI CHỨNG CỦA CÔNG CHỨNG VIÊN"

    ' ---------- Ngày lời chứng ----------
    ' Ưu tiên ngày trong câu "Hôm nay, ...", kể cả dạng "Hôm nay, vào lúc 09 giờ 30 phút,
    ' ngày 05/03/2026". Không có câu "Hôm nay" thì lấy ngày "ngày ... tháng ... năm ..." đầu
    ' tiên, bỏ qua ngày cấp giấy tờ và ngày sinh.
    Private ReadOnly HomNayDateRegex As New Regex(
        "Hôm nay[^\r(]*?ngày\s+(\d{1,2})(?:\s+tháng\s+|\s*/\s*)(\d{1,2})(?:\s+năm\s+|\s*/\s*)(\d{4})",
        RegexOptions.IgnoreCase)
    Private ReadOnly AnyDateRegex As New Regex(
        "(?<!(?:cấp|sinh)\s*)ngày\s+(\d{1,2})\s+tháng\s+(\d{1,2})\s+năm\s+(\d{4})",
        RegexOptions.IgnoreCase)

    ' Ngày ghi trong lời chứng; Nothing nếu không có (hoặc chừa trống ngày).
    Public Function NgayTrongLoiChung(loiChung As String) As Date?
        Dim m As Match = HomNayDateRegex.Match(loiChung)
        If Not m.Success Then
            If loiChung.IndexOf("Hôm nay", StringComparison.OrdinalIgnoreCase) >= 0 Then Return Nothing
            m = AnyDateRegex.Match(loiChung)
        End If
        If Not m.Success Then Return Nothing
        Try
            Return New Date(Integer.Parse(m.Groups(3).Value), Integer.Parse(m.Groups(2).Value), Integer.Parse(m.Groups(1).Value))
        Catch ex As ArgumentOutOfRangeException
            Return Nothing ' ngày không hợp lệ, ví dụ 31/02
        End Try
    End Function

    ' ---------- Số giấy tờ của đương sự ----------
    ' Số CCCD/CMND/hộ chiếu/định danh đứng sau nhãn giấy tờ, ví dụ
    ' "Căn cước công dân số: 001 234 567 890" hay "Hộ chiếu số C1234567".
    Private ReadOnly IdNumberRegex As New Regex(
        "(?i:căn cước công dân|căn cước|chứng minh nhân dân|cmnd|cccd|hộ chiếu|định danh cá nhân)\s*(?i:số)?\s*:?\s*(?<id>[A-Z]?\d[\d .]{5,}\d)")

    ' Số giấy tờ đã chuẩn hoá (bỏ khoảng trắng, dấu chấm) -> cách viết đầu tiên gặp trong văn bản.
    Public Function TrichSoGiayTo(text As String) As Dictionary(Of String, String)
        Dim kq As New Dictionary(Of String, String)
        For Each m As Match In IdNumberRegex.Matches(text)
            Dim goc As String = m.Groups("id").Value
            Dim chuan As String = Regex.Replace(goc, "[ .]", "").ToUpperInvariant()
            If Not kq.ContainsKey(chuan) Then kq(chuan) = goc
        Next
        Return kq
    End Function

    ' Các số giấy tờ (cách viết trong lời chứng) không có ở phần đầu văn bản.
    Public Function SoGiayToKhongKhop(phanDau As String, loiChung As String) As List(Of String)
        Dim dau As Dictionary(Of String, String) = TrichSoGiayTo(phanDau)
        Return TrichSoGiayTo(loiChung).Where(Function(p) Not dau.ContainsKey(p.Key)).Select(Function(p) p.Value).ToList()
    End Function

    ' ---------- Tiền số và tiền chữ ----------
    ' "1.500.000.000 đồng (Một tỷ năm trăm triệu đồng)", "2.000.000.000 VNĐ (Bằng chữ: Hai tỷ đồng chẵn)".
    ' Phần trong ngoặc phải có chữ "đồng", để không lẫn với ngày tháng hay số tờ số trang.
    Private ReadOnly TienRegex As New Regex(
        "(?<so>\d{1,3}(?:[.,]\d{3})+|\d{4,})\s*(?:đồng|VNĐ|VND|đ)?\s*\(\s*(?<chu>[^()]*?đồng[^()]*?)\)",
        RegexOptions.IgnoreCase)

    Public Function KiemTraTien(text As String) As List(Of SaiTien)
        Dim kq As New List(Of SaiTien)
        For Each m As Match In TienRegex.Matches(text.Normalize(System.Text.NormalizationForm.FormC))
            Dim chuSo As String = Regex.Replace(m.Groups("so").Value, "\D", "")
            If chuSo.Length > 15 OrElse chuSo.TrimStart("0"c) = "" Then Continue For
            Dim chuDung As String = Trim(NumtoStr(chuSo))
            Dim chuVanBan As String = m.Groups("chu").Value.Trim()
            If ChuanHoaSoChu(chuDung) <> ChuanHoaSoChu(chuVanBan) Then
                kq.Add(New SaiTien With {
                    .SoGoc = m.Groups("so").Value,
                    .ChuTrongVanBan = chuVanBan,
                    .ChuDung = Char.ToUpper(chuDung(0)) & chuDung.Substring(1) & " đồng"})
            End If
        Next
        Return kq
    End Function

    ' Đưa cách đọc số về một dạng để so sánh: bỏ "bằng chữ", "đồng", "chẵn", dấu câu;
    ' coi "lăm/năm", "mốt/một", "tư/bốn", "linh/lẻ", "ngàn/nghìn", "tỉ/tỷ" là một;
    ' bỏ "không trăm" và "lẻ" vì nhiều người viết tắt "một tỷ năm mươi triệu".
    Public Function ChuanHoaSoChu(s As String) As String
        s = s.Normalize(System.Text.NormalizationForm.FormC).ToLowerInvariant()
        s = s.Replace("bằng chữ", " ")
        s = Regex.Replace(s, "[^\p{L}\s]", " ")
        Dim doi As New Dictionary(Of String, String) From {
            {"lăm", "năm"}, {"nhăm", "năm"}, {"mốt", "một"}, {"tư", "bốn"}, {"linh", "lẻ"},
            {"ngàn", "nghìn"}, {"tỉ", "tỷ"}}
        Dim bo As New HashSet(Of String) From {"đồng", "chẵn", "chẳn", "việt", "nam", "vnđ", "vnd", "đ"}
        Dim tu As New List(Of String)
        For Each w As String In s.Split(New Char() {" "c, ControlChars.Tab, ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)
            If bo.Contains(w) Then Continue For
            tu.Add(If(doi.ContainsKey(w), doi(w), w))
        Next
        Dim kq As String = " " & String.Join(" ", tu.ToArray()) & " "
        kq = kq.Replace(" không trăm ", " ").Replace(" lẻ ", " ")
        Return Regex.Replace(kq, "\s+", " ").Trim()
    End Function
End Module
