Imports System.Drawing
Imports System.Windows.Forms

' Bảng kết quả soát lỗi. Chế độ in: chọn "In tiếp" hoặc "Dừng in để sửa".
' Chế độ thường: để mở bên cạnh văn bản, sửa xong bấm "Soát lại".
Public Class SoatLoiForm
    Private ReadOnly vanBan As Word.Document
    Private ketQua As List(Of LoiVanBan)
    Private ReadOnly cheDoIn As Boolean
    Private dangNap As Boolean

    ' True khi người dùng chọn "Dừng in để sửa".
    Public Property DungIn As Boolean

    Public Sub New()
        Me.New(Nothing, New List(Of LoiVanBan), False)
    End Sub

    Public Sub New(doc As Word.Document, ds As List(Of LoiVanBan), cheDoIn As Boolean)
        InitializeComponent()
        vanBan = doc
        ketQua = ds
        Me.cheDoIn = cheDoIn
    End Sub

    Private Sub SoatLoiForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dangNap = True
        For Each nhom As String In CacNhom
            Dim o As New CheckBox With {.Text = nhom, .Tag = nhom, .AutoSize = True, .Checked = DangBat(nhom)}
            AddHandler o.CheckedChanged, AddressOf BaiSoat_CheckedChanged
            BaiSoatPanel.Controls.Add(o)
        Next
        Dim khiIn As New CheckBox With {.Text = "Soát khi bấm In", .AutoSize = True, .Checked = SoatKhiIn}
        AddHandler khiIn.CheckedChanged, Sub() SoatKhiIn = khiIn.Checked
        BaiSoatPanel.SetFlowBreak(BaiSoatPanel.Controls(BaiSoatPanel.Controls.Count - 1), True)
        BaiSoatPanel.Controls.Add(khiIn)

        InTiepButton.Visible = cheDoIn
        DungInButton.Visible = cheDoIn
        SoatLaiButton.Visible = Not cheDoIn
        DongButton.Visible = Not cheDoIn
        If cheDoIn Then
            Text = "Soát lỗi trước khi in"
            CancelButton = DungInButton
        Else
            CancelButton = DongButton
        End If
        HienKetQua()
        dangNap = False
    End Sub

    Private Sub HienKetQua()
        KetQuaList.BeginUpdate()
        KetQuaList.Items.Clear()
        Dim soLoi As Integer = 0, soLuuY As Integer = 0
        For Each loi As LoiVanBan In ketQua
            If Not DangBat(loi.Nhom) Then Continue For
            Dim dong As New ListViewItem(New String() {loi.Nhom, loi.MoTa}) With {.Tag = loi}
            If loi.LaLoi Then
                dong.ForeColor = Color.Firebrick
                soLoi += 1
            Else
                soLuuY += 1
            End If
            KetQuaList.Items.Add(dong)
        Next
        KetQuaList.EndUpdate()
        If soLoi + soLuuY = 0 Then
            TrangThaiLabel.Text = "Không thấy lỗi nào."
        Else
            TrangThaiLabel.Text = $"{soLoi} lỗi (chữ đỏ), {soLuuY} lưu ý." & vbCrLf &
                                  "Bấm đúp một dòng để tới chỗ đó trong văn bản."
        End If
    End Sub

    Private Sub BaiSoat_CheckedChanged(sender As Object, e As EventArgs)
        If dangNap Then Return
        Dim o As CheckBox = CType(sender, CheckBox)
        Try
            DatBat(CStr(o.Tag), o.Checked)
        Catch ex As Exception
        End Try
        ' Bật lại một bài thì soát lại để có kết quả của bài đó; tắt thì chỉ ẩn bớt.
        If o.Checked AndAlso Not cheDoIn Then SoatLai() Else HienKetQua()
    End Sub

    Private Sub SoatLai()
        If vanBan Is Nothing Then Return
        UseWaitCursor = True
        Try
            ketQua = SoatVanBan(vanBan)
        Finally
            UseWaitCursor = False
        End Try
        HienKetQua()
    End Sub

    Private Sub ToiChoLoi()
        If KetQuaList.SelectedItems.Count = 0 Then Return
        Dim loi As LoiVanBan = CType(KetQuaList.SelectedItems(0).Tag, LoiVanBan)
        If loi.Vung Is Nothing Then Return
        Try
            vanBan.Activate()
            loi.Vung.Select()
            vanBan.ActiveWindow.ScrollIntoView(loi.Vung)
        Catch ex As Exception
            TrangThaiLabel.Text = "Không tới được chỗ này (văn bản đã thay đổi). Bấm Soát lại."
        End Try
    End Sub

    Private Sub KetQuaList_DoubleClick(sender As Object, e As EventArgs) Handles KetQuaList.DoubleClick
        ToiChoLoi()
    End Sub

    Private Sub KetQuaList_KeyDown(sender As Object, e As KeyEventArgs) Handles KetQuaList.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ToiChoLoi()
        End If
    End Sub

    Private Sub SoatLaiButton_Click(sender As Object, e As EventArgs) Handles SoatLaiButton.Click
        SoatLai()
    End Sub

    Private Sub DongButton_Click(sender As Object, e As EventArgs) Handles DongButton.Click
        Close()
    End Sub

    Private Sub InTiepButton_Click(sender As Object, e As EventArgs) Handles InTiepButton.Click
        DungIn = False
        Close()
    End Sub

    Private Sub DungInButton_Click(sender As Object, e As EventArgs) Handles DungInButton.Click
        DungIn = True
        Close()
    End Sub
End Class
