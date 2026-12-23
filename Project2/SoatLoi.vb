Imports System.Text.RegularExpressions
Imports Microsoft.Office.Interop.Word

' Một kết quả soát lỗi.
Public Class LoiVanBan
    Public Property Nhom As String
    Public Property LaLoi As Boolean      ' True: lỗi cần sửa; False: lưu ý, có thể cố ý để vậy
    Public Property MoTa As String
    Public Property Vung As Range         ' chỗ trong văn bản để nhảy tới (có thể Nothing)
End Class

' Soát lỗi văn bản: chạy khi bấm In (nếu bật) hoặc bằng nút "Soát lỗi" trên ribbon.
Module SoatLoi
    Public Const NhomNgay As String = "Ngày lời chứng"
    Public Const NhomDuongSu As String = "Đương sự"
    Public Const NhomMauCu As String = "Mẫu lời chứng"
    Public Const NhomChoTrong As String = "Chỗ trống"
    Public Const NhomTien As String = "Số tiền"
    Public ReadOnly CacNhom As String() = {NhomNgay, NhomDuongSu, NhomMauCu, NhomChoTrong, NhomTien}

    Private Const ToiDaMoiNhom As Integer = 50

    Private Function KhoaRegistry(nhom As String) As String
        Select Case nhom
            Case NhomNgay : Return "SoatLoi_Ngay"
            Case NhomDuongSu : Return "SoatLoi_DuongSu"
            Case NhomMauCu : Return "SoatLoi_MauCu"
            Case NhomChoTrong : Return "SoatLoi_ChoTrong"
            Case Else : Return "SoatLoi_Tien"
        End Select
    End Function

    Public Function DangBat(nhom As String) As Boolean
        Return GetRegistrySetting(KhoaRegistry(nhom), True)
    End Function

    Public Sub DatBat(nhom As String, bat As Boolean)
        SetRegistrySetting(KhoaRegistry(nhom), bat)
    End Sub

    Public Property SoatKhiIn As Boolean
        Get
            Return GetRegistrySetting("SoatLoi_KhiIn", True)
        End Get
        Set(value As Boolean)
            SetRegistrySetting("SoatLoi_KhiIn", value)
        End Set
    End Property

    ' ---------------- Chạy tất cả các bài đang bật ----------------

    Public Function SoatVanBan(doc As Document) As List(Of LoiVanBan)
        Dim ds As New List(Of LoiVanBan)
        Dim phanDau As String = Nothing, loiChung As String = Nothing
        Dim vungLoiChung As Range = Nothing
        Try
            ' Chuẩn hoá Unicode dựng sẵn để văn bản gõ kiểu tổ hợp vẫn khớp được.
            Dim toanVan As String = doc.Content.Text.Normalize(System.Text.NormalizationForm.FormC)
            Dim i As Integer = toanVan.IndexOf(LoiChungHeading, StringComparison.Ordinal)
            If i >= 0 Then
                phanDau = toanVan.Substring(0, i)
                loiChung = toanVan.Substring(i + LoiChungHeading.Length)
                vungLoiChung = TimVungLoiChung(doc)
            End If
        Catch ex As Exception
        End Try

        If loiChung IsNot Nothing Then
            If DangBat(NhomNgay) Then ChayAnToan(Sub() SoatNgay(loiChung, vungLoiChung, ds))
            If DangBat(NhomDuongSu) Then ChayAnToan(Sub() SoatDuongSu(phanDau, loiChung, vungLoiChung, ds))
            If DangBat(NhomMauCu) Then ChayAnToan(Sub() SoatMauCu(loiChung, vungLoiChung, ds))
        End If
        If DangBat(NhomChoTrong) Then ChayAnToan(Sub() SoatChoTrong(doc, ds))
        If DangBat(NhomTien) Then ChayAnToan(Sub() SoatTien(doc, ds))
        Return ds
    End Function

    ' Một bài soát lỗi gặp sự cố thì bỏ qua bài đó, các bài khác vẫn chạy.
    Private Sub ChayAnToan(viec As System.Action)
        Try
            viec()
        Catch ex As Exception
        End Try
    End Sub

    ' ---------------- Các bài soát ----------------

    Private Sub SoatNgay(loiChung As String, vung As Range, ds As List(Of LoiVanBan))
        Dim ngay As Date? = NgayTrongLoiChung(loiChung)
        If ngay.HasValue AndAlso ngay.Value.Date <> Date.Today Then
            ds.Add(New LoiVanBan With {
                .Nhom = NhomNgay, .LaLoi = True,
                .MoTa = $"Ngày lời chứng là {ngay.Value:dd/MM/yyyy}, khác ngày hôm nay ({Date.Today:dd/MM/yyyy}).",
                .Vung = TimTrong(vung, "Hôm nay")})
        End If
    End Sub

    Private Sub SoatDuongSu(phanDau As String, loiChung As String, vung As Range, ds As List(Of LoiVanBan))
        For Each so As String In SoGiayToKhongKhop(phanDau, loiChung)
            ds.Add(New LoiVanBan With {
                .Nhom = NhomDuongSu, .LaLoi = True,
                .MoTa = $"Số giấy tờ {so} trong lời chứng không có ở phần đầu văn bản.",
                .Vung = TimTrong(vung, so)})
        Next
    End Sub

    Private Sub SoatMauCu(loiChung As String, vung As Range, ds As List(Of LoiVanBan))
        If loiChung.Contains("bản chính") Then
            ds.Add(New LoiVanBan With {
                .Nhom = NhomMauCu, .LaLoi = False,
                .MoTa = "Lời chứng còn chữ ""bản chính"": có thể đang dùng mẫu cũ.",
                .Vung = TimTrong(vung, "bản chính")})
        End If
    End Sub

    Private Sub SoatChoTrong(doc As Document, ds As List(Of LoiVanBan))
        Dim dem As Integer = 0

        ' Ô nhập (content control) còn hiện chữ gợi ý, ví dụ "Click here to enter text."
        For Each cc As ContentControl In doc.ContentControls
            If dem >= ToiDaMoiNhom Then Exit For
            Try
                If cc.ShowingPlaceholderText Then
                    ds.Add(New LoiVanBan With {.Nhom = NhomChoTrong, .LaLoi = False,
                        .MoTa = $"Ô nhập chưa điền: ""{TomTat(cc.Range.Text)}""", .Vung = cc.Range})
                    dem += 1
                End If
            Catch ex As Exception
            End Try
        Next

        ' Dòng chấm "....." hoặc "……", mỗi đoạn văn báo một lần.
        Dim daBao As New HashSet(Of Integer)
        Dim choCham As New List(Of Range)
        choCham.AddRange(TimTatCa(doc, "[.]{5,}"))
        choCham.AddRange(TimTatCa(doc, "[…]{2,}"))
        For Each r As Range In choCham.OrderBy(Function(x) x.Start)
            If dem >= ToiDaMoiNhom Then Exit For
            Dim doan As Range = r.Paragraphs(1).Range
            If daBao.Add(doan.Start) Then
                ds.Add(New LoiVanBan With {.Nhom = NhomChoTrong, .LaLoi = False,
                    .MoTa = $"Còn dòng chấm: ""{TomTat(doan.Text)}""", .Vung = r})
                dem += 1
            End If
        Next

        ' Chữ đỏ của mẫu còn sót (đỏ tươi và đỏ sẫm), mỗi đoạn văn báo một lần.
        daBao.Clear()
        Dim choDo As New List(Of Range)
        choDo.AddRange(TimMauChu(doc, WdColor.wdColorRed))
        choDo.AddRange(TimMauChu(doc, CType(192, WdColor))) ' RGB(192, 0, 0)
        For Each r As Range In choDo.OrderBy(Function(x) x.Start)
            If dem >= ToiDaMoiNhom * 2 Then Exit For
            If Trim(TomTat(r.Text)) = "" Then Continue For
            Dim doan As Range = r.Paragraphs(1).Range
            If daBao.Add(doan.Start) Then
                ds.Add(New LoiVanBan With {.Nhom = NhomChoTrong, .LaLoi = False,
                    .MoTa = $"Còn chữ đỏ của mẫu: ""{TomTat(r.Text)}""", .Vung = r})
                dem += 1
            End If
        Next
    End Sub

    Private Sub SoatTien(doc As Document, ds As List(Of LoiVanBan))
        Dim dem As Integer = 0
        For Each doan As Paragraph In doc.Paragraphs
            If dem >= ToiDaMoiNhom Then Exit For
            Dim text As String = doan.Range.Text
            If text.IndexOf("đồng", StringComparison.OrdinalIgnoreCase) < 0 Then Continue For
            For Each sai As SaiTien In KiemTraTien(text)
                ds.Add(New LoiVanBan With {.Nhom = NhomTien, .LaLoi = True,
                    .MoTa = $"{sai.SoGoc}: phần chữ ghi ""{TomTat(sai.ChuTrongVanBan, 80)}"", đúng ra là ""{sai.ChuDung}"".",
                    .Vung = TimTrong(doan.Range, sai.SoGoc)})
                dem += 1
            Next
        Next
    End Sub

    ' ---------------- Tìm trong Word ----------------

    Private Function TimVungLoiChung(doc As Document) As Range
        Dim r As Range = doc.Content.Duplicate
        r.Find.ClearFormatting()
        If r.Find.Execute(FindText:=LoiChungHeading, MatchCase:=True, MatchWildcards:=False,
                          Forward:=True, Wrap:=WdFindWrap.wdFindStop) Then
            Return doc.Range(r.Start, doc.Content.End)
        End If
        Return Nothing
    End Function

    ' Chỗ đầu tiên có chữ cần tìm trong vùng; không thấy thì trả lại đầu vùng.
    Private Function TimTrong(vung As Range, chu As String) As Range
        If vung Is Nothing Then Return Nothing
        Try
            Dim r As Range = vung.Duplicate
            r.Find.ClearFormatting()
            If r.Find.Execute(FindText:=chu, MatchCase:=False, MatchWildcards:=False,
                              Forward:=True, Wrap:=WdFindWrap.wdFindStop) Then Return r
        Catch ex As Exception
        End Try
        Dim dau As Range = vung.Duplicate
        dau.Collapse(WdCollapseDirection.wdCollapseStart)
        Return dau
    End Function

    Private Function TimTatCa(doc As Document, mau As String) As List(Of Range)
        Dim kq As New List(Of Range)
        Dim r As Range = doc.Content.Duplicate
        r.Find.ClearFormatting()
        r.Find.Text = mau
        r.Find.MatchWildcards = True
        r.Find.Forward = True
        r.Find.Wrap = WdFindWrap.wdFindStop
        Dim viTriTruoc As Integer = -1
        Do While kq.Count < 200 AndAlso r.Find.Execute()
            If r.Start <= viTriTruoc Then Exit Do
            viTriTruoc = r.Start
            kq.Add(r.Duplicate)
            r.Collapse(WdCollapseDirection.wdCollapseEnd)
        Loop
        r.Find.MatchWildcards = False
        Return kq
    End Function

    Private Function TimMauChu(doc As Document, mau As WdColor) As List(Of Range)
        Dim kq As New List(Of Range)
        Dim r As Range = doc.Content.Duplicate
        Try
            r.Find.ClearFormatting()
            r.Find.Text = ""
            r.Find.Format = True
            r.Find.Font.Color = mau
            r.Find.Forward = True
            r.Find.Wrap = WdFindWrap.wdFindStop
            Dim viTriTruoc As Integer = -1
            Do While kq.Count < 200 AndAlso r.Find.Execute()
                If r.Start <= viTriTruoc OrElse r.End <= r.Start Then Exit Do
                viTriTruoc = r.Start
                kq.Add(r.Duplicate)
                r.Collapse(WdCollapseDirection.wdCollapseEnd)
            Loop
        Finally
            ' Trả lại cài đặt tìm kiếm của Word như cũ.
            r.Find.ClearFormatting()
            r.Find.Format = False
        End Try
        Return kq
    End Function

    ' Rút gọn một đoạn chữ của Word để hiện trong danh sách.
    Public Function TomTat(s As String, Optional toiDa As Integer = 60) As String
        If s Is Nothing Then Return ""
        s = Regex.Replace(s, "[\r\n\a\v\t\x07\x0B]+", " ").Trim()
        If s.Length > toiDa Then s = s.Substring(0, toiDa).TrimEnd() & "…"
        Return s
    End Function

    ' ---------------- Khi bấm In ----------------

    Public Sub SoatKhiInVanBan(doc As Document, ByRef huyIn As Boolean)
        Try
            If Not SoatKhiIn Then Return
            Dim ds As List(Of LoiVanBan) = SoatVanBan(doc)
            If ds.Count = 0 Then Return
            Dim dungIn As Boolean
            Using bang As New SoatLoiForm(doc, ds, cheDoIn:=True)
                bang.ShowDialog()
                dungIn = bang.DungIn
            End Using
            If dungIn Then
                huyIn = True
                Dim bangSua As New SoatLoiForm(doc, ds, cheDoIn:=False)
                bangSua.Show()
            End If
        Catch ex As Exception
            ' Soát lỗi chỉ để nhắc, có lỗi gì cũng không được chặn việc in.
        End Try
    End Sub
End Module
