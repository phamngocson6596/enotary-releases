Imports System.Windows.Forms
Imports Microsoft.Office.Interop
Imports Microsoft.Office.Tools.Ribbon
Imports System.Text.RegularExpressions
Imports Microsoft.Office.Interop.Word

Public Class MyRibbon
    Dim WordApp As Word.Application

    Dim WithEvents timer As New Timer()

    Private Sub MyRibbon_Load(ByVal sender As System.Object, ByVal e As RibbonUIEventArgs) Handles MyBase.Load

        WordApp = Globals.ThisAddIn.Application
        LoadCcvItems()

    End Sub

    ' Nạp danh sách công chứng viên (lưu trong registry) vào gallery "Công chứng viên".
    Private Sub LoadCcvItems()
        CcvGroup.Items.Clear()
        For Each tenCcv As String In LoadCcvNames()
            Dim item As RibbonDropDownItem = Me.Factory.CreateRibbonDropDownItem()
            item.Label = tenCcv
            CcvGroup.Items.Add(item)
        Next
    End Sub

    Private Sub ShowCcvListForm()
        Using iForm As New CcvListForm
            If iForm.ShowDialog() = DialogResult.OK Then LoadCcvItems()
        End Using
    End Sub

    Private Sub PageNumButton_Click(sender As Object, e As RibbonControlEventArgs) Handles PageNumButton.Click
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Đánh số trang")

        Dim DefaultNumbering As Integer = 1
        Dim Activedocument = WordApp.ActiveDocument
        WordApp.ScreenUpdating = False

        With Activedocument.Sections.First.Footers(Word.WdHeaderFooterIndex.wdHeaderFooterPrimary).PageNumbers
            .NumberStyle = Word.WdPageNumberStyle.wdPageNumberStyleArabic
            .IncludeChapterNumber = False
            .RestartNumberingAtSection = True
            .StartingNumber = DefaultNumbering
            .Add(PageNumberAlignment:=Word.WdPageNumberAlignment.wdAlignPageNumberRight, FirstPage:=True)
        End With

        With Activedocument.Sections.Last.Footers(Word.WdHeaderFooterIndex.wdHeaderFooterPrimary).PageNumbers
            .Add(PageNumberAlignment:=Word.WdPageNumberAlignment.wdAlignPageNumberRight, FirstPage:=True)
        End With

        With WordApp.Selection.PageSetup
            .HeaderDistance = WordApp.CentimetersToPoints(0.8)
            .FooterDistance = WordApp.CentimetersToPoints(0.8)
        End With

        WordApp.ScreenUpdating = True
        objUndo.EndCustomRecord()

    End Sub

    Private Sub DayMonthButton2_Click(sender As Object, e As RibbonControlEventArgs) Handles DayMonthButton2.Click, DayMonthButton.Click
        On Error Resume Next
        WordApp.ScreenUpdating = False

        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Ngày tháng tự động")

        Dim iselection = WordApp.Selection
        iselection.TypeText(Text:="ngày ")
        iselection.Fields.Add(iselection.Range, Word.WdFieldType.wdFieldEmpty, "DATE  \@ ""dd"" ", True)
        iselection.TypeText(Text:=" tháng ")
        iselection.Fields.Add(iselection.Range, Word.WdFieldType.wdFieldEmpty, "DATE  \@ ""MM"" ", True)
        iselection.TypeText(Text:=" năm ")
        iselection.Fields.Add(iselection.Range, Word.WdFieldType.wdFieldEmpty, "DATE  \@ ""yyyy"" ", True)

        objUndo.EndCustomRecord()

        WordApp.ScreenUpdating = True

    End Sub

    Private Sub DayMonthButton1_Click(sender As Object, e As RibbonControlEventArgs) Handles DayMonthButton1.Click
        On Error Resume Next

        WordApp.ScreenUpdating = False
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Ngày tháng tự động")

        Dim iselection = WordApp.Selection
        iselection.Fields.Add(iselection.Range, Word.WdFieldType.wdFieldEmpty, "DATE  \@ ""dd/MM/yyyy"" ", True)

        objUndo.EndCustomRecord()
        WordApp.ScreenUpdating = True

    End Sub
    Private Sub MoneyButton_Click(sender As Object, e As RibbonControlEventArgs) Handles MoneyButton.Click
        Dim iRange = WordApp.Selection.Range
        Dim iText = iRange.Text
        If iText = "" Then
            Dim messageNow = MsgBox("Chưa chọn cái gì mà đã bấm lung tung!")
            Exit Sub
        End If
        Dim onlyNum As String = Regex.Replace(iText, "\D+", "")
        If onlyNum = "" Then
            Dim messageMore = MsgBox("Chọn chỗ nào có phần số ấy!")
            Exit Sub
        End If
        Dim MoneyText As String = NumtoStr(onlyNum) & " đồng"
        MoneyText = Replace(MoneyText, Left(MoneyText, 1), UCase(Left(MoneyText, 1)), Count:=1)

        My.Computer.Clipboard.SetText(MoneyText)

    End Sub
    ' dateToReplace: câu "Hôm nay, ..." ở đầu lời chứng.
    ' ngayKy: nếu có, điền thêm chỗ "vào ngày ... (ngày ... tháng ... năm ...)" ở phía dưới lời chứng.
    Private Sub dienNgay(dateToReplace As String, Optional ngayKy As String = Nothing)
        Dim iDoc = WordApp.ActiveDocument
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Ngày lời chứng")

        Dim list As New List(Of Regex)
        list.Add(New Regex("^Hôm nay.*\(ngày.*?tháng.*?năm.*?\)"))

        Dim soluongdem = SearchDocRegexs(list)
        If soluongdem = 1 Then
            Dim iRange As Word.Range = WordApp.Selection.Range
            iRange.Find.Execute(FindText:="Hôm nay*\)", ReplaceWith:=dateToReplace, Forward:=False, MatchWildcards:=True)
            If ngayKy IsNot Nothing Then DienNgayKy(iRange.End, ngayKy)
        Else
            Dim imessage = MsgBox("Không định vị được chính xác vị trí, ngày tháng đã được lưu vào bộ nhớ tạm, bấm Ctrl+V để dán.")
            My.Computer.Clipboard.SetText(dateToReplace)
        End If

        objUndo.EndCustomRecord()

    End Sub
    ' Chỗ ngày thứ hai của lời chứng, ví dụ "... trước sự chứng kiến của tôi vào ngày ..........
    ' (ngày .......... tháng .......... năm ..........)". Đã điền rồi thì vẫn khớp, để bấm lại được.
    Private Shared ReadOnly NgayKyRegex As New Regex("vào ngày[^()\r]*\(ngày[^()\r]*tháng[^()\r]*năm[^()\r]*\)")

    ' Tìm trong khoảng 30 đoạn ngay sau câu "Hôm nay" (tức là trong lời chứng, không lan
    ' xuống các ngày khác của hợp đồng) và điền ngày vào chỗ đầu tiên khớp, nếu có.
    Private Sub DienNgayKy(tuViTri As Integer, ngayKy As String)
        Try
            Dim iDoc As Word.Document = WordApp.ActiveDocument
            Dim vungTim As Word.Range = iDoc.Range(tuViTri, iDoc.Content.End)
            Dim soDoan As Integer = 0
            For Each para As Word.Paragraph In vungTim.Paragraphs
                soDoan += 1
                If soDoan > 30 Then Exit For
                If Not NgayKyRegex.IsMatch(para.Range.Text) Then Continue For

                Dim iRange As Word.Range = para.Range
                iRange.Find.ClearFormatting()
                iRange.Find.Replacement.ClearFormatting()
                iRange.Find.Execute(FindText:="vào ngày*\)", MatchWildcards:=True, ReplaceWith:=ngayKy,
                                    Replace:=Word.WdReplace.wdReplaceOne, Forward:=True,
                                    Wrap:=Word.WdFindWrap.wdFindStop, Format:=False)
                Exit For
            Next
        Catch ex As Exception
            ' Không điền được chỗ thứ hai thì thôi, câu "Hôm nay" đã điền xong.
        End Try
    End Sub

    Private Sub NgayloichungButton_Click(sender As Object, e As RibbonControlEventArgs) Handles NgayloichungButton.Click
        ' Kiểu "ngày 21 tháng 12 năm 2026" hay "ngày 21/12/2026" theo Tùy chỉnh điền nhanh.
        Dim phanNgay As String = TaoPhanNgayLoiChung(Date.Today, NgayKieuGach)

        Call dienNgay("Hôm nay, " & phanNgay, "vào " & phanNgay)

    End Sub
    ' Bấm vào một tên công chứng viên trong gallery.
    Private Sub CcvGroup_Click(sender As Object, e As RibbonControlEventArgs) Handles CcvGroup.Click
        If CcvGroup.SelectedItem Is Nothing Then Exit Sub
        DienCongChungVien(CcvGroup.SelectedItem.Label)
    End Sub

    ' Các nút cố định ở cuối gallery: "Chừa trống" và "Sửa danh sách".
    Private Sub CcvGroup_ButtonClick(sender As Object, e As RibbonControlEventArgs) Handles CcvGroup.ButtonClick
        If sender Is CcvEditButton Then
            ShowCcvListForm()
        ElseIf sender Is CcvBlandButton Then
            DienCongChungVien(StrDup(35, " "))
        End If
    End Sub

    Private Sub CcvListButton_Click(sender As Object, e As RibbonControlEventArgs) Handles CcvListButton.Click
        ShowCcvListForm()
    End Sub

    Private Sub DienCongChungVien(tencongchungvien As String)
        WordApp.ScreenUpdating = False
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Điền CCV")
        On Error GoTo ketthuc

        Dim iDoc = WordApp.ActiveDocument

        Dim list As New List(Of Regex) From {
            New Regex("^Tôi.*?chứng viên.*?trách nhiệm của mình")
        }

        Dim soluongdem = SearchDocRegexs(list)
        If soluongdem = 1 Then
            Dim iRange As Word.Range = WordApp.Selection.Range
            Dim iRange2 As Word.Range = iDoc.Range(iRange.Start, iRange.End)
            Dim iKetqua As String = iRange.Text

            Dim congchungvien As String = $"Tôi, {tencongchungvien}, công chứng viên"
            iRange.Find.Execute(FindText:="Tôi*chứng viên", ReplaceWith:=congchungvien, Forward:=False, MatchWildcards:=True)
            iRange2.Find.Replacement.Font.Bold = True
            iRange2.Find.Execute(FindText:=tencongchungvien, ReplaceWith:=tencongchungvien, Forward:=False, MatchWildcards:=True)
        End If

        Dim list2 As New List(Of Regex)
        list2.Add(New Regex("CÔNG CHỨNG VIÊN", RegexOptions.IgnoreCase = False))
        list2.Add(New Regex("^(?!.*\bLỜI\b).*$", RegexOptions.IgnoreCase = True))
        Dim soluongdem2 = SearchDocRegexs(list2)
        If soluongdem2 <> 1 Then GoTo ketthuc

        On Error Resume Next
        WordApp.Selection.Tables(1).Delete()
        On Error GoTo ketthuc

        ' Load signature settings from registry
        Dim signatureText = GetRegistrySetting("SignatureText", "TK")
        Dim fontName = GetRegistrySetting("SignatureFontName", "Times New Roman")
        Dim fontSize = Single.Parse(GetRegistrySetting("SignatureFontSize", "12"))
        Dim fontBold = GetRegistrySetting("SignatureFontBold", False)
        Dim fontItalic = GetRegistrySetting("SignatureFontItalic", False)


        Dim iRange3 As Word.Range = WordApp.Selection.Range
        Dim iTable As Word.Table = iDoc.Tables.Add(iRange3, 1, 2)
        With iTable.Cell(1, 1).Range
            .Text = signatureText

            Dim iFont As New Word.Font With {
            .Name = fontName,
            .Size = fontSize,
            .Bold = fontBold,
            .Italic = fontItalic
        }

            .Font = iFont
            .ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft
            .ParagraphFormat.SpaceBefore = 0
            .ParagraphFormat.Space1()
            .ParagraphFormat.LeftIndent = WordApp.CentimetersToPoints(1.25)
        End With
        With iTable.Cell(1, 2).Range
            .ParagraphFormat.SpaceBefore = 0
            .ParagraphFormat.Space1()
            .ParagraphFormat.LineSpacing = WordApp.LinesToPoints(7)
            .ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
            .Font.Bold = True
            .Font.Italic = False
            .Font.Name = "Times New Roman"
            .Font.Size = "13"
            .Text = $"CÔNG CHỨNG VIÊN{vbCr}{UCase(tencongchungvien)}"
            .Find.Replacement.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceSingle
            .Find.Execute(FindText:=tencongchungvien, ReplaceWith:=tencongchungvien, Forward:=False, MatchCase:=False)
        End With

        'MsgBox(soluongdem2)
ketthuc:
        objUndo.EndCustomRecord()
        WordApp.ScreenUpdating = True

    End Sub

    Private Sub LeMiniButton_Click(sender As Object, e As RibbonControlEventArgs) Handles LeSmallButton.Click, LeBigButton.Click, LeMiniButton.Click
        Dim idoc As Word.Document = WordApp.ActiveDocument
        Dim leftMargin As Single = 3
        Dim topMargin As Single = 2

        If sender Is LeSmallButton Then
            leftMargin = 2.5
            topMargin = leftMargin * 2 / 3
        ElseIf sender Is LeMiniButton Then
            leftMargin = 2
            topMargin = leftMargin * 2 / 3
        End If

        WordApp.ScreenUpdating = False
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Căn lề")

        With idoc.PageSetup
            .TopMargin = WordApp.CentimetersToPoints(topMargin)
            .BottomMargin = WordApp.CentimetersToPoints(topMargin)
            .LeftMargin = WordApp.CentimetersToPoints(leftMargin)
            .RightMargin = WordApp.CentimetersToPoints(topMargin)
            .Gutter = WordApp.CentimetersToPoints(0)
            .HeaderDistance = WordApp.CentimetersToPoints(0.5)
            .FooterDistance = WordApp.CentimetersToPoints(0.8)
            .PageWidth = WordApp.CentimetersToPoints(21)
            .PageHeight = WordApp.CentimetersToPoints(29.7)
        End With

        objUndo.EndCustomRecord()
        WordApp.ScreenUpdating = True

    End Sub

    Private Sub BlackNWhiteButton_Click(sender As Object, e As RibbonControlEventArgs) Handles BlackNWhiteButton.Click
        WordApp.ScreenUpdating = False
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Trắng Đen")

        Dim iRange As Word.Range = WordApp.ActiveDocument.Range
        With iRange
            .Font.Color = Word.WdColor.wdColorAutomatic
            .Font.Hidden = False
            .HighlightColorIndex = Word.WdColorIndex.wdAuto
        End With
        WordApp.ActiveDocument.Sections.First.Footers(Word.WdHeaderFooterIndex.wdHeaderFooterPrimary).Range.Font.Color = Word.WdColor.wdColorAutomatic
        WordApp.ActiveDocument.Sections.First.Footers(Word.WdHeaderFooterIndex.wdHeaderFooterPrimary).Range.Font.Name = "Times New Roman"
        WordApp.ActiveDocument.Sections.Last.Footers(Word.WdHeaderFooterIndex.wdHeaderFooterPrimary).Range.Font.Color = Word.WdColor.wdColorAutomatic
        WordApp.ActiveDocument.Sections.Last.Footers(Word.WdHeaderFooterIndex.wdHeaderFooterPrimary).Range.Font.Name = "Times New Roman"

        objUndo.EndCustomRecord()
        WordApp.ScreenUpdating = True

    End Sub

    Private Sub OngBaButton_Click(sender As Object, e As RibbonControlEventArgs) Handles OngBaButton.Click
        WordApp.ScreenUpdating = False
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Ông/Bà")

        ' Nội dung và vị trí tab theo Tùy chỉnh điền nhanh (mặc định: khung Ông và Bà như cũ).
        Dim tuyChon As TuyChonOngBa = DocTuyChonOngBa()
        Dim iText As String = TaoKhungOngBa(tuyChon)

        Dim iRange As Word.Range = WordApp.Selection.Range

        Try
            For Each iTable As Word.Table In iRange.Tables
                iTable.Delete()
            Next
        Catch ex As Exception
        End Try

        iRange.ParagraphFormat.TabStops.ClearAll()
        If tuyChon.DungTab Then
            iRange.ParagraphFormat.TabStops.Add(Position:=WordApp.CentimetersToPoints(tuyChon.ViTriTabCm), Alignment:=Word.WdAlignmentTabAlignment.wdLeft, Leader:=Word.WdTabLeader.wdTabLeaderSpaces)
        End If

        Try
            If Regex.IsMatch(iRange.Text, "\s$") Then iRange.MoveEnd(Word.WdUnits.wdCharacter, -1)
        Catch ex As Exception
        End Try

        If Trim(iRange.Text) = "" Then
            iRange.InsertParagraphAfter()
            iRange.MoveEnd(Word.WdUnits.wdParagraph, -1)
        End If

        iRange.Text = iText

        With iRange.ParagraphFormat
            .FirstLineIndent = WordApp.CentimetersToPoints(0)
            .RightIndent = WordApp.CentimetersToPoints(0)
        End With

        With iRange.Font
            .Bold = False
            .Italic = False
            .Name = "Times New Roman"
        End With

        objUndo.EndCustomRecord()
        WordApp.ScreenUpdating = True

    End Sub

    Private Sub DienNhanhButtons_Click(sender As Object, e As RibbonControlEventArgs) Handles NgayTuyChinhButton.Click, OngBaTuyChinhButton.Click, DienNhanhButton.Click
        Using iForm As New CaiDatDienNhanhForm
            iForm.ShowDialog()
        End Using
    End Sub

    ' Nút "Bản mới ..." chỉ hiện khi CapNhat tìm thấy bản mới hơn.
    Friend Sub HienNutBanMoi(phienBan As String)
        CapNhatButton.Label = "Bản mới " & phienBan
        CapNhatButton.Visible = True
    End Sub

    Friend Sub AnNutBanMoi()
        CapNhatButton.Visible = False
    End Sub

    Private Sub CapNhatButton_Click(sender As Object, e As RibbonControlEventArgs) Handles CapNhatButton.Click
        If BanMoiNhat Is Nothing Then Return
        Dim thongBao As New CapNhatForm(BanMoiNhat, khongLayFocus:=False)
        thongBao.Show()
    End Sub

    Private Sub KiemTraCapNhatButton_Click(sender As Object, e As RibbonControlEventArgs) Handles KiemTraCapNhatButton.Click
        KiemTraNgay()
    End Sub

    Private Sub SoatLoiButton_Click(sender As Object, e As RibbonControlEventArgs) Handles SoatLoiButton.Click
        Dim doc As Word.Document = WordApp.ActiveDocument
        Dim bang As New SoatLoiForm(doc, SoatVanBan(doc), cheDoIn:=False)
        bang.Show()
    End Sub

    Private Sub GopYButton_Click(sender As Object, e As RibbonControlEventArgs) Handles GopYButton.Click
        ' Chụp cửa sổ Word trước khi mở form, để form không lọt vào ảnh.
        Dim anh As System.Drawing.Bitmap = ChupCuaSoWord()
        Try
            Using iForm As New GopYForm(anh)
                iForm.ShowDialog()
            End Using
        Finally
            If anh IsNot Nothing Then anh.Dispose()
        End Try
    End Sub

    Private Sub ScoutNameButton_Click(sender As Object, e As RibbonControlEventArgs) Handles ScoutNameButton.Click
        Dim iForm As New ChuKyForm
        iForm.ShowDialog()
    End Sub

    Private Sub SotoSotrangButton_Click(sender As Object, e As RibbonControlEventArgs) Handles SotoSotrangButton.Click
        Dim a As New SotoSotrang
        a.ShowDialog()
    End Sub

    Private Sub LsCheck_Click(sender As Object, e As RibbonControlEventArgs) Handles AboutButton.Click
        Dim str As String = $"- E-Notary: phần mềm hỗ trợ soạn thảo công chứng phát triển bởi Tamayama. {vbCr}- Phiên bản hiện tại: {PhienBanAddin()}."
        MsgBox(str, Title:="Thông tin")
    End Sub

    Private Sub AuthorityButton_Click(sender As Object, e As RibbonControlEventArgs) Handles AuthorityButton.Click
        WordApp.ScreenUpdating = False
        Dim objUndo As Word.UndoRecord = WordApp.UndoRecord
        objUndo.StartCustomRecord("Ký tên")
        On Error GoTo ketthuc

        Dim iDoc = WordApp.ActiveDocument

        Dim list2 As New List(Of Regex) From {
        New Regex("\bCÔNG CHỨNG VIÊN\b(?!.{20,})", RegexOptions.IgnoreCase = False),
        New Regex("^(?!.*\bLỜI\b).*$", RegexOptions.IgnoreCase = True)
    }
        Dim soluongdem2 = SearchDocRegexs(list2)
        If soluongdem2 <> 1 Then GoTo ketthuc

        On Error Resume Next
        WordApp.Selection.Tables(1).Delete()
        On Error GoTo ketthuc

        ' Load signature settings from registry
        Dim signatureText = GetRegistrySetting("SignatureText", "TK")
        Dim fontName = GetRegistrySetting("SignatureFontName", "Times New Roman")
        Dim fontSize = Single.Parse(GetRegistrySetting("SignatureFontSize", "12"))
        Dim fontBold = GetRegistrySetting("SignatureFontBold", False)
        Dim fontItalic = GetRegistrySetting("SignatureFontItalic", False)

        Dim iRange3 As Word.Range = WordApp.Selection.Range
        Dim iTable As Word.Table = iDoc.Tables.Add(iRange3, 1, 2)

        ' Configure signature cell
        With iTable.Cell(1, 1).Range
            .Text = signatureText

            Dim iFont As New Word.Font With {
            .Name = fontName,
            .Size = fontSize,
            .Bold = fontBold,
            .Italic = fontItalic
        }

            .Font = iFont
            .ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft
            .ParagraphFormat.SpaceBefore = 0
            .ParagraphFormat.Space1()
            .ParagraphFormat.LeftIndent = WordApp.CentimetersToPoints(1.25)
        End With

        ' Configure title cell
        With iTable.Cell(1, 2).Range
            .ParagraphFormat.SpaceBefore = 0
            .ParagraphFormat.Space1()
            .ParagraphFormat.LineSpacing = WordApp.LinesToPoints(1)
            .ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
            .Font.Bold = True
            .Font.Italic = False
            .Font.Name = "Times New Roman"
            .Font.Size = "13"
            .Text = "CÔNG CHỨNG VIÊN"
        End With

ketthuc:
        objUndo.EndCustomRecord()
        WordApp.ScreenUpdating = True
    End Sub

    Private Sub DayWithTimeButton_Click(sender As Object, e As RibbonControlEventArgs) Handles DayWithTimeButton.Click
        Dim now As DateTime = DateTime.Now
        Dim formattedTime As String = now.ToString("HH:mm")

        Dim ngay = NumtoStr(DateAndTime.Day(DateAndTime.Today))
        Dim thang As String = NumtoStr(Month(DateAndTime.Today))
        Dim nam As String = NumtoStr(Year(DateAndTime.Today))
        Dim phanNgay As String = $"ngày {DateAndTime.Today.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)} (ngày {Trim(ngay)} tháng {Trim(thang)}, năm {Trim(nam)})"
        Dim ngaythanghomnay As String = $"Hôm nay, vào lúc {formattedTime.Split(":")(0)} giờ {formattedTime.Split(":")(1)} phút, " & phanNgay

        Call dienNgay(ngaythanghomnay, "vào " & phanNgay)

    End Sub

    Private Sub ChuaNgayButton_Click(sender As Object, e As RibbonControlEventArgs) Handles ChuaNgayButton.Click
        Dim thang As String = NumtoStr(Month(Today))
        Dim nam As String = NumtoStr(Year(Today))
        Dim ngay As String = StrDup(20, ".")
        Dim phanNgay As String = $"ngày {StrDup(20, ".")} (ngày {Trim(ngay)}, tháng {Trim(thang)}, năm {Trim(nam)})"

        Call dienNgay("Hôm nay, " & phanNgay, "vào " & phanNgay)
    End Sub

End Class
