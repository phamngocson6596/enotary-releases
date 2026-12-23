Imports System.Text.RegularExpressions
Imports System.Windows.Forms

Public Class SotoSotrang
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles SotoTextbox.TextChanged
        If iTrangEnter = 1 Then Exit Sub
        SotrangTextbox.Text = SotoTextbox.Text
    End Sub
    Private iTrangEnter As Byte
    Private Sub SotoTextbox_Enter(sender As Object, e As EventArgs) Handles SotrangTextbox.Enter, TextBox1.Enter
        iTrangEnter = 1
    End Sub

    Private Sub SotoTextbox_Leave(sender As Object, e As EventArgs) Handles SotoTextbox.Leave, SotrangTextbox.Leave, TextBox1.Leave
        If Len(sender.Text) = 1 Then sender.Text = "0" & sender.Text
    End Sub

    Private Sub SotrangTextbox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles SotrangTextbox.KeyPress, SotoTextbox.KeyPress, TextBox1.KeyPress
        If Not Char.IsNumber(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub OKButton_Click(sender As Object, e As EventArgs) Handles OKButton.Click
        Call Run()
    End Sub

    Private Sub SotoTextbox_KeyDown(sender As Object, e As KeyEventArgs) Handles SotoTextbox.KeyDown, SotrangTextbox.KeyDown, CheckBox1.KeyDown, NumericUpDown1.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                e.SuppressKeyPress = True
                Call Run()
        End Select
    End Sub
    Private Sub Run()
        If Not Regex.IsMatch(SotoTextbox.Text, "^\d{1,4}$") OrElse Not Regex.IsMatch(SotrangTextbox.Text, "^\d{1,4}$") Then
            MsgBox("Nhập số tờ và số trang trước đã.", Title:="SỐ TỜ SỐ TRANG")
            Exit Sub
        End If

        Dim iSoto As String = Trim(NumtoStr(SotoTextbox.Text))
        Dim iSotrang As String = Trim(NumtoStr(SotrangTextbox.Text))
        If Len(SotoTextbox.Text) = 1 Then SotoTextbox.Text = "0" & SotoTextbox.Text
        If Len(SotrangTextbox.Text) = 1 Then SotrangTextbox.Text = "0" & SotrangTextbox.Text
        Dim iSotoSotrang As String = SotoTextbox.Text & " (" & iSoto & ") tờ, " & SotrangTextbox.Text & " (" & iSotrang & ") trang"

        Dim list As New List(Of Regex)
        list.Add(New Regex("Văn bản.*lập.thành.*\(.*\).*\(.*\).*\(.*\).*lưu"))

        Dim iDem As Integer = SearchDocRegexs(list)

        If iDem <> 1 Then
            MsgBox("Không tìm thấy đúng một câu ""Văn bản ... lập thành ... lưu"" để điền số tờ, số trang.", Title:="SỐ TỜ SỐ TRANG")
            Exit Sub
        End If

        Dim iRange As Word.Range = Globals.ThisAddIn.Application.Selection.Range
        iRange.MoveEnd(Word.WdUnits.wdCharacter, -1)
        If iDem <> 0 Then iRange.Text = Regex.Replace(iRange.Text, "(?<=gồm )\d.*?trang", iSotoSotrang)

        If CheckBox1.Checked Then
            Dim ActiveDocument As Word.Document = Globals.ThisAddIn.Application.ActiveDocument
            With ActiveDocument.Sections(1).Footers(Word.WdHeaderFooterIndex.wdHeaderFooterPrimary).PageNumbers
                .NumberStyle = Word.WdPageNumberStyle.wdPageNumberStyleArabic
                .IncludeChapterNumber = False
                .RestartNumberingAtSection = True
                .StartingNumber = SoTrangBatDau()
                .Add(PageNumberAlignment:=Word.WdPageNumberAlignment.wdAlignPageNumberRight, FirstPage:=True)
            End With
        End If

        Me.Close()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            Me.Height = 210
        Else
            Me.Height = 170
        End If
    End Sub

    Private Sub SotrangTextbox_TextChanged(sender As Object, e As EventArgs) Handles SotrangTextbox.TextChanged
        ' Ô trống hoặc đang gõ dở thì bỏ qua, không để lỗi.
        Dim soTrang As Integer
        If Not Integer.TryParse(SotrangTextbox.Text, soTrang) Then Exit Sub
        NumericUpDown1.Value = Math.Max(NumericUpDown1.Minimum, Math.Min(NumericUpDown1.Maximum, soTrang))
    End Sub

    ' Số trang bắt đầu: lấy số gõ tay trong ô, nếu không có thì lấy theo nút tăng giảm.
    Private Function SoTrangBatDau() As Integer
        Dim batDau As Integer
        If Integer.TryParse(TextBox1.Text, batDau) AndAlso batDau > 0 Then Return batDau
        Return CInt(NumericUpDown1.Value)
    End Function

    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged
        TextBox1.Text = NumericUpDown1.Value
    End Sub

    Private Sub SotoSotrang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Mặc định NumericUpDown chỉ tới 100, văn bản dài hơn sẽ lỗi.
        NumericUpDown1.Maximum = 9999
    End Sub

    Private Sub CancleButton_Click(sender As Object, e As EventArgs) Handles CancleButton.Click
        Me.Dispose()
    End Sub
End Class