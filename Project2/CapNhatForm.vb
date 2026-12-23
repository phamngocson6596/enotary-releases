Imports System.Drawing
Imports System.Windows.Forms

' Thông báo có bản mới, hiện ở góc dưới bên phải màn hình.
Public Class CapNhatForm
    Private ReadOnly banMoi As ThongTinBanMoi
    Private ReadOnly khongLayFocus As Boolean

    Public Sub New()
        Me.New(New ThongTinBanMoi With {.PhienBan = New Version(0, 0)}, False)
    End Sub

    ' khongLayFocus: True khi tự hiện lúc đang làm việc, để không cướp chỗ gõ phím của Word.
    Public Sub New(t As ThongTinBanMoi, khongLayFocus As Boolean)
        InitializeComponent()
        banMoi = t
        Me.khongLayFocus = khongLayFocus
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return khongLayFocus
        End Get
    End Property

    Private Sub CapNhatForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TieuDeLabel.Text = $"Có bản E-Notary mới: {banMoi.PhienBan}"
        HienTaiLabel.Text = $"Bạn đang dùng: {PhienBanHienTai()}" &
                            If(String.IsNullOrEmpty(banMoi.Ngay), "", $"   ·   phát hành {banMoi.Ngay}")
        GhiChuTextbox.Text = If(String.IsNullOrEmpty(banMoi.GhiChu), "(không có ghi chú)",
                                banMoi.GhiChu.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf))
        ChiTietLink.Visible = LienKetHopLe(banMoi.Trang)
        Dim vung As Rectangle = Screen.FromPoint(Cursor.Position).WorkingArea
        Location = New Point(vung.Right - Width - 12, vung.Bottom - Height - 12)
    End Sub

    Private Sub TaiButton_Click(sender As Object, e As EventArgs) Handles TaiButton.Click
        MoLienKet(banMoi.TaiVe)
        Close()
    End Sub

    Private Sub ChiTietLink_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles ChiTietLink.LinkClicked
        MoLienKet(banMoi.Trang)
    End Sub

    Private Sub DeSauButton_Click(sender As Object, e As EventArgs) Handles DeSauButton.Click
        Close()
    End Sub

    Private Sub BoQuaButton_Click(sender As Object, e As EventArgs) Handles BoQuaButton.Click
        BoQuaBanNay(banMoi)
        Close()
    End Sub
End Class
