Imports System.Globalization

' Tùy chọn cho nút "Khung ông/bà". Giá trị mặc định là khung như trước khi có tùy chỉnh.
Public Class TuyChonOngBa
    Public Property Nguoi As String = "Ông và Bà"
    Public Property DongSinh As String = "Sinh năm"
    Public Property GiayTo As String = "Căn cước công dân số"
    Public Property NgayCap As Boolean = False
    Public Property DiaChi As String = "Thường trú"
    Public Property ViTriTabCm As Single = 5.25!
    Public Property TrinhBay As String = "Mỗi mục một dòng"
    Public Property DungTab As Boolean = True
End Class

' Cài đặt mặc định của các nút điền nhanh, lưu trong registry của người dùng,
' và hàm tạo nội dung điền (dùng chung cho nút trên ribbon và phần xem trước).
Module CaiDatDienNhanh
    Private Const KeyNgayKieuGach As String = "NgayLoiChungKieuGach"
    Private Const KeyOngBaNguoi As String = "OngBaNguoi"
    Private Const KeyOngBaSinh As String = "OngBaDongSinh"
    Private Const KeyOngBaGiayTo As String = "OngBaGiayTo"
    Private Const KeyOngBaNgayCap As String = "OngBaNgayCap"
    Private Const KeyOngBaDiaChi As String = "OngBaDiaChi"
    Private Const KeyOngBaTab As String = "OngBaViTriTab"
    Private Const KeyOngBaTrinhBay As String = "OngBaTrinhBay"
    Private Const KeyOngBaDungTab As String = "OngBaDungTab"

    Public ReadOnly NguoiLuaChon As String() = {"Ông và Bà", "Ông", "Bà", "Ông/Bà"}
    Public ReadOnly SinhLuaChon As String() = {"Sinh năm", "Sinh ngày"}
    Public ReadOnly GiayToGoiY As String() = {"Căn cước công dân số", "Căn cước số", "Thẻ căn cước số", "Số định danh cá nhân", "Hộ chiếu số"}
    Public ReadOnly DiaChiGoiY As String() = {"Thường trú", "Nơi cư trú", "Cư trú", "Địa chỉ"}
    Public ReadOnly TrinhBayLuaChon As String() = {"Mỗi mục một dòng", "Tên và ngày sinh cùng dòng", "Tất cả trên một dòng"}

    ' True: "ngày 21/12/2026"; False (mặc định): "ngày 21 tháng 12 năm 2026".
    Public Property NgayKieuGach As Boolean
        Get
            Return GetRegistrySetting(KeyNgayKieuGach, False)
        End Get
        Set(value As Boolean)
            SetRegistrySetting(KeyNgayKieuGach, value)
        End Set
    End Property

    ' Phần ngày của câu lời chứng, ví dụ
    ' "ngày 21 tháng 12 năm 2026 (ngày hai mươi mốt, tháng mười hai, năm hai nghìn không trăm hai mươi sáu)".
    Public Function TaoPhanNgayLoiChung(d As Date, kieuGach As Boolean) As String
        Dim ngay As String = Trim(NumtoStr(d.Day.ToString()))
        Dim thang As String = Trim(NumtoStr(d.Month.ToString()))
        Dim nam As String = Trim(NumtoStr(d.Year.ToString()))
        Dim so As String = If(kieuGach,
                              d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                              $"{d:dd} tháng {d:MM} năm {d.Year}")
        Return $"ngày {so} (ngày {ngay}, tháng {thang}, năm {nam})"
    End Function

    Public Function DocTuyChonOngBa() As TuyChonOngBa
        Dim t As New TuyChonOngBa
        t.Nguoi = DocChuoi(KeyOngBaNguoi, t.Nguoi)
        t.DongSinh = DocChuoi(KeyOngBaSinh, t.DongSinh)
        t.GiayTo = DocChuoi(KeyOngBaGiayTo, t.GiayTo)
        t.NgayCap = GetRegistrySetting(KeyOngBaNgayCap, t.NgayCap)
        t.DiaChi = DocChuoi(KeyOngBaDiaChi, t.DiaChi)
        t.TrinhBay = DocChuoi(KeyOngBaTrinhBay, t.TrinhBay)
        t.DungTab = GetRegistrySetting(KeyOngBaDungTab, t.DungTab)
        Dim tab As Single
        If Single.TryParse(GetRegistrySetting(KeyOngBaTab, ""), NumberStyles.Float, CultureInfo.InvariantCulture, tab) _
           AndAlso tab >= 1 AndAlso tab <= 15 Then
            t.ViTriTabCm = tab
        End If
        Return t
    End Function

    Public Sub LuuTuyChonOngBa(t As TuyChonOngBa)
        SetRegistrySetting(KeyOngBaNguoi, t.Nguoi)
        SetRegistrySetting(KeyOngBaSinh, t.DongSinh)
        SetRegistrySetting(KeyOngBaGiayTo, t.GiayTo)
        SetRegistrySetting(KeyOngBaNgayCap, t.NgayCap)
        SetRegistrySetting(KeyOngBaDiaChi, t.DiaChi)
        SetRegistrySetting(KeyOngBaTab, t.ViTriTabCm.ToString(CultureInfo.InvariantCulture))
        SetRegistrySetting(KeyOngBaTrinhBay, t.TrinhBay)
        SetRegistrySetting(KeyOngBaDungTab, t.DungTab)
    End Sub

    Private Function DocChuoi(key As String, macDinh As String) As String
        Dim v As String = GetRegistrySetting(key, macDinh)
        If v Is Nothing OrElse v.Trim() = "" Then Return macDinh
        Return v.Trim()
    End Function

    ' Nội dung khung ông/bà. Mục đầu mỗi dòng: "Nhãn<Tab>: " (hoặc "Nhãn: " khi không dùng tab);
    ' các mục cùng dòng nối bằng "; ". Các dòng nối bằng vbCr (đoạn mới trong Word).
    Public Function TaoKhungOngBa(t As TuyChonOngBa) As String
        Dim nguoi As String()
        Select Case t.Nguoi
            Case "Ông" : nguoi = {"Ông"}
            Case "Bà" : nguoi = {"Bà"}
            Case "Ông/Bà" : nguoi = {"Ông/Bà"}
            Case Else : nguoi = {"Ông", "Bà"}
        End Select

        ' Nhóm các mục (0 tên, 1 ngày sinh, 2 giấy tờ, 3 địa chỉ) theo dòng.
        Dim nhomDong As Integer()()
        Select Case t.TrinhBay
            Case "Tên và ngày sinh cùng dòng" : nhomDong = {New Integer() {0, 1}, New Integer() {2}, New Integer() {3}}
            Case "Tất cả trên một dòng" : nhomDong = {New Integer() {0, 1, 2, 3}}
            Case Else : nhomDong = {New Integer() {0}, New Integer() {1}, New Integer() {2}, New Integer() {3}}
        End Select

        Dim tab As String = If(t.DungTab, vbTab, "")
        Dim dong As New List(Of String)
        For Each n As String In nguoi
            Dim nhan As String() = {n, t.DongSinh, t.GiayTo, t.DiaChi}
            Dim duoi As String() = {"", "", If(t.NgayCap, "; ngày cấp: ", ""), ""}
            For Each nhom As Integer() In nhomDong
                Dim s As String = ""
                For i As Integer = 0 To nhom.Length - 1
                    Dim m As Integer = nhom(i)
                    s &= If(i = 0, $"{nhan(m)}{tab}: ", $"; {nhan(m)}: ") & duoi(m)
                Next
                dong.Add(s)
            Next
        Next
        Return String.Join(vbCr, dong.ToArray())
    End Function
End Module
