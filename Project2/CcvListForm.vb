Imports System.Windows.Forms

' Nhập danh sách công chứng viên hiện trong nút "Công chứng viên" trên ribbon.
Public Class CcvListForm
    Private Sub CcvListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        NamesTextbox.Text = String.Join(vbCrLf, LoadCcvNames())
        NamesTextbox.SelectionStart = NamesTextbox.TextLength
    End Sub

    Private Sub LuuButton_Click(sender As Object, e As EventArgs) Handles LuuButton.Click
        Try
            SaveCcvNames(NamesTextbox.Lines)
        Catch ex As Exception
            MessageBox.Show($"Không lưu được danh sách: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class
