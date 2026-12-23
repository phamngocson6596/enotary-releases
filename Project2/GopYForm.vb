Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

' Gửi góp ý / báo lỗi cho quản trị viên (qua máy chủ trung gian tới Telegram).
Public Class GopYForm
    Private ReadOnly anhChup As Bitmap
    Private url As String
    Private maPhieu As String
    Private dangGui As Boolean
    Private WithEvents nenGui As BackgroundWorker

    Public Sub New()
        Me.New(Nothing)
    End Sub

    ' anh: ảnh chụp cửa sổ Word lúc bấm nút (có thể Nothing).
    Public Sub New(anh As Bitmap)
        InitializeComponent()
        anhChup = anh
    End Sub

    Private Sub GopYForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoaiCombo.Items.AddRange(LoaiGopY)
        LoaiCombo.SelectedIndex = 0
        LienHeTextbox.Text = GetRegistrySetting("GopYLienHe", "")
        AnhCheck.Enabled = anhChup IsNot Nothing
        AnhPicture.Image = anhChup
        url = LayUrlGopY()
        If url = "" Then
            TrangThaiLabel.Text = "Chưa cấu hình máy chủ góp ý: góp ý sẽ được lưu trên máy, gửi sau."
        ElseIf SoGopYChoGui() > 0 Then
            TrangThaiLabel.Text = $"Còn {SoGopYChoGui()} góp ý trước chưa gửi được, sẽ gửi bù lần này."
        End If
    End Sub

    Private Sub AnhCheck_CheckedChanged(sender As Object, e As EventArgs) Handles AnhCheck.CheckedChanged
        AnhPicture.Visible = AnhCheck.Checked
    End Sub

    Private Sub GuiButton_Click(sender As Object, e As EventArgs) Handles GuiButton.Click
        Dim noiDung As String = NoiDungTextbox.Text.Trim()
        If noiDung = "" Then
            MessageBox.Show("Nhập nội dung góp ý trước đã.", "Góp ý", MessageBoxButtons.OK, MessageBoxIcon.Information)
            NoiDungTextbox.Focus()
            Return
        End If

        Dim lienHe As String = LienHeTextbox.Text.Trim()
        Try
            SetRegistrySetting("GopYLienHe", lienHe)
        Catch ex As Exception
        End Try

        maPhieu = TaoMaPhieu()
        Dim anh As String = Nothing
        If AnhCheck.Checked AndAlso anhChup IsNot Nothing Then anh = AnhSangBase64(anhChup)
        Dim json As String = TaoGoiTin(maPhieu, CStr(LoaiCombo.SelectedItem), noiDung, lienHe, anh)

        If url = "" Then
            Try
                LuuChoGui(maPhieu, json)
                MessageBox.Show($"Chưa cấu hình máy chủ góp ý nên chưa gửi được.{vbCrLf}Góp ý đã được lưu (mã {maPhieu}) và sẽ tự gửi khi có máy chủ.",
                                "Góp ý", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show($"Không lưu được góp ý: {ex.Message}", "Góp ý", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
            Me.DialogResult = DialogResult.OK
            Me.Close()
            Return
        End If

        dangGui = True
        GuiButton.Enabled = False
        HuyButton.Enabled = False
        UseWaitCursor = True
        TrangThaiLabel.Text = "Đang gửi..."
        nenGui = New BackgroundWorker()
        nenGui.RunWorkerAsync(json)
    End Sub

    Private Sub nenGui_DoWork(sender As Object, e As DoWorkEventArgs) Handles nenGui.DoWork
        Dim json As String = CStr(e.Argument)
        Dim loi As String = GuiGoiTin(url, json)
        Dim soGuiBu As Integer = 0
        If loi = "" Then
            soGuiBu = GuiBu(url)
        Else
            Try
                LuuChoGui(maPhieu, json)
            Catch ex As Exception
                loi &= " (và không lưu lại được: " & ex.Message & ")"
            End Try
        End If
        e.Result = New Object() {loi, soGuiBu}
    End Sub

    Private Sub nenGui_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles nenGui.RunWorkerCompleted
        dangGui = False
        UseWaitCursor = False
        Dim loi As String
        Dim soGuiBu As Integer = 0
        If e.Error IsNot Nothing Then
            loi = e.Error.Message
        Else
            Dim kq As Object() = CType(e.Result, Object())
            loi = CStr(kq(0))
            soGuiBu = CInt(kq(1))
        End If

        If loi = "" Then
            MessageBox.Show($"Đã gửi, cảm ơn bạn. Mã phiếu: {maPhieu}" &
                            If(soGuiBu > 0, $"{vbCrLf}Đã gửi bù thêm {soGuiBu} góp ý trước đó.", ""),
                            "Góp ý", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show($"Chưa gửi được: {loi}{vbCrLf}{vbCrLf}Góp ý đã được lưu (mã {maPhieu}) và sẽ tự gửi lại ở lần góp ý sau.",
                            "Góp ý", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub GopYForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' Đang gửi thì chờ gửi xong mới đóng.
        If dangGui Then e.Cancel = True
    End Sub
End Class
