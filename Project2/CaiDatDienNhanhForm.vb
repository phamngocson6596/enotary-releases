Imports System.Globalization
Imports System.Windows.Forms

' Tùy chỉnh mặc định cho nút "Ngày lời chứng" và nút "Khung ông/bà".
Public Class CaiDatDienNhanhForm
    Private dangNap As Boolean

    Private Sub CaiDatDienNhanhForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dangNap = True
        Dim homNay As Date = Date.Today
        NgayChuRadio.Text = $"ngày {homNay:dd} tháng {homNay:MM} năm {homNay.Year}   (như cũ)"
        NgayGachRadio.Text = "ngày " & homNay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
        If NgayKieuGach Then NgayGachRadio.Checked = True Else NgayChuRadio.Checked = True

        NguoiCombo.Items.AddRange(NguoiLuaChon)
        SinhCombo.Items.AddRange(SinhLuaChon)
        GiayToCombo.Items.AddRange(GiayToGoiY)
        DiaChiCombo.Items.AddRange(DiaChiGoiY)
        TrinhBayCombo.Items.AddRange(TrinhBayLuaChon)
        HienTuyChon(DocTuyChonOngBa())
        dangNap = False
        CapNhatXemTruoc()
    End Sub

    Private Sub HienTuyChon(t As TuyChonOngBa)
        NguoiCombo.SelectedItem = If(NguoiLuaChon.Contains(t.Nguoi), t.Nguoi, NguoiLuaChon(0))
        SinhCombo.SelectedItem = If(SinhLuaChon.Contains(t.DongSinh), t.DongSinh, SinhLuaChon(0))
        GiayToCombo.Text = t.GiayTo
        NgayCapCheck.Checked = t.NgayCap
        DiaChiCombo.Text = t.DiaChi
        TabNumeric.Value = Math.Max(TabNumeric.Minimum, Math.Min(TabNumeric.Maximum, CDec(t.ViTriTabCm)))
        TrinhBayCombo.SelectedItem = If(TrinhBayLuaChon.Contains(t.TrinhBay), t.TrinhBay, TrinhBayLuaChon(0))
        TabCheck.Checked = t.DungTab
        TabNumeric.Enabled = t.DungTab
    End Sub

    Private Function LayTuyChon() As TuyChonOngBa
        Dim macDinh As New TuyChonOngBa
        Dim t As New TuyChonOngBa
        t.Nguoi = If(NguoiCombo.SelectedItem Is Nothing, macDinh.Nguoi, CStr(NguoiCombo.SelectedItem))
        t.DongSinh = If(SinhCombo.SelectedItem Is Nothing, macDinh.DongSinh, CStr(SinhCombo.SelectedItem))
        t.GiayTo = If(GiayToCombo.Text.Trim() = "", macDinh.GiayTo, GiayToCombo.Text.Trim())
        t.NgayCap = NgayCapCheck.Checked
        t.DiaChi = If(DiaChiCombo.Text.Trim() = "", macDinh.DiaChi, DiaChiCombo.Text.Trim())
        t.ViTriTabCm = CSng(TabNumeric.Value)
        t.TrinhBay = If(TrinhBayCombo.SelectedItem Is Nothing, macDinh.TrinhBay, CStr(TrinhBayCombo.SelectedItem))
        t.DungTab = TabCheck.Checked
        Return t
    End Function

    Private Sub CapNhatXemTruoc() Handles NguoiCombo.SelectedIndexChanged, SinhCombo.SelectedIndexChanged,
            GiayToCombo.TextChanged, NgayCapCheck.CheckedChanged, DiaChiCombo.TextChanged,
            TrinhBayCombo.SelectedIndexChanged, TabCheck.CheckedChanged
        TabNumeric.Enabled = TabCheck.Checked
        If dangNap Then Return
        XemTruocTextbox.Text = TaoKhungOngBa(LayTuyChon()).Replace(vbCr, vbCrLf)
    End Sub

    Private Sub MacDinhButton_Click(sender As Object, e As EventArgs) Handles MacDinhButton.Click
        NgayChuRadio.Checked = True
        dangNap = True
        HienTuyChon(New TuyChonOngBa)
        dangNap = False
        CapNhatXemTruoc()
    End Sub

    Private Sub LuuButton_Click(sender As Object, e As EventArgs) Handles LuuButton.Click
        Try
            NgayKieuGach = NgayGachRadio.Checked
            LuuTuyChonOngBa(LayTuyChon())
        Catch ex As Exception
            MessageBox.Show($"Không lưu được cài đặt: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class
