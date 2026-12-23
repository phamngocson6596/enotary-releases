Imports System.Configuration
Imports System.Drawing
Imports System.Windows.Forms

Public Class ChuKyForm
    ' Registry Key Constants for Signature Settings
    Private Const RegKeySignatureText As String = "SignatureText"
    Private Const RegKeySignatureFontName As String = "SignatureFontName"
    Private Const RegKeySignatureFontSize As String = "SignatureFontSize"
    Private Const RegKeySignatureFontBold As String = "SignatureFontBold"
    Private Const RegKeySignatureFontItalic As String = "SignatureFontItalic"

    ' Default Font values
    'Private Const DefaultFontName As String = "Times New Roman"
    'Private Const DefaultFontSize As Integer = 12
    'Private Const DefaultFontBold As Boolean = False
    'Private Const DefaultFontItalic As Boolean = False

    Private ReadOnly DefaultFontDrawing As New Font("Times New Roman", 12, FontStyle.Regular)
    Private ReadOnly DefaultName As String = "Tên Thư Ký"

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadFontList()
        'lstFont.SelectedIndex = 0
        LoadSettings()


    End Sub
    Private Sub LoadFontList()
        Using installedFonts As New Text.InstalledFontCollection
            lstFont.Items.Clear()
            For Each fontFamily In installedFonts.Families
                lstFont.Items.Add(fontFamily.Name)
            Next
        End Using
    End Sub
    Private Sub LoadSettings()
        ' Load text
        TenThuKyTextbox.Text = RegistryHelper.GetRegistrySetting(RegKeySignatureText, DefaultName)

        ' Load font properties
        Dim fontName = RegistryHelper.GetRegistrySetting(RegKeySignatureFontName, DefaultFontDrawing.Name)
        Dim fontSize = GetFontSizeFromRegistry()
        Dim fontBold = RegistryHelper.GetRegistrySetting(RegKeySignatureFontBold, DefaultFontDrawing.Bold)
        Dim fontItalic = RegistryHelper.GetRegistrySetting(RegKeySignatureFontItalic, DefaultFontDrawing.Italic)

        ' Apply to UI
        lstFont.SelectedItem = If(lstFont.Items.Contains(fontName), fontName, DefaultFontDrawing.Name)
        txtSize.Text = fontSize.ToString("F1")
        chkBold.Checked = fontBold
        chkItalic.Checked = fontItalic
    End Sub
    Private Function GetFontSizeFromRegistry() As Single
        Dim sizeStr = RegistryHelper.GetRegistrySetting(RegKeySignatureFontSize, DefaultFontDrawing.Size.ToString("F1"))
        Return If(Single.TryParse(sizeStr, Nothing), sizeStr, DefaultFontDrawing.Size)
    End Function

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles _
            TenThuKyTextbox.TextChanged, lstFont.TextChanged, txtSize.TextChanged, chkBold.Click, chkItalic.Click
        txtSample.Text = TenThuKyTextbox.Text
        Call ShowSample()
    End Sub

    Private Sub ShowSample()
        ' Compose the font style.

        Dim font_style As FontStyle = DefaultFontDrawing.Style
        If chkBold.Checked Then font_style = font_style Or
            FontStyle.Bold
        If chkItalic.Checked Then font_style = font_style Or
            FontStyle.Italic
        ' Get the font size.
        Dim font_size As Single = DefaultFontDrawing.Size
        Try
            font_size = Single.Parse(txtSize.Text)
        Catch ex As Exception
        End Try

        ' Get the font family name.
        Dim family_name As String = DefaultFontDrawing.FontFamily.Name
        If Not (lstFont.SelectedItem Is Nothing) Then
            family_name = lstFont.SelectedItem.ToString
        End If
        ' Make the new font.
        Dim new_font As New Font(
            family_name, font_size, font_style)

        ' Set the sample's font.
        txtSample.Font = new_font
        ChoosenFont = new_font
    End Sub
    Dim ChoosenFont As Font
    Private Sub OkButton_Click(sender As Object, e As EventArgs) Handles OkButton.Click
        Try
            SaveSettings()
            MessageBox.Show("Đã lưu cài đặt chữ ký!", "Thành công",
                           MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        Catch ex As Exception
            MessageBox.Show($"Lỗi khi lưu: {ex.Message}", "Lỗi",
                           MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub SaveSettings()
        RegistryHelper.SetRegistrySetting(RegKeySignatureText, TenThuKyTextbox.Text)
        RegistryHelper.SetRegistrySetting(RegKeySignatureFontName, ChoosenFont.Name)
        RegistryHelper.SetRegistrySetting(RegKeySignatureFontSize, ChoosenFont.Size.ToString("F1"))
        RegistryHelper.SetRegistrySetting(RegKeySignatureFontBold, ChoosenFont.Bold)
        RegistryHelper.SetRegistrySetting(RegKeySignatureFontItalic, ChoosenFont.Italic)
    End Sub
    Private Sub CancleButton_Click(sender As Object, e As EventArgs) Handles CancleButton.Click
        Me.Close()
    End Sub

    Private Sub old()
        Try
            Dim Configuration As Configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None)
            Configuration.AppSettings.Settings("TenThuKy").Value = TenThuKyTextbox.Text
            Configuration.AppSettings.Settings("TenThuKy_Font_Name").Value = lstFont.SelectedItem.ToString
            Configuration.AppSettings.Settings("TenThuKy_Font_Size").Value = txtSize.Text
            Configuration.AppSettings.Settings("TenThuKy_Font_Bold").Value = chkBold.Checked.ToString
            Configuration.AppSettings.Settings("TenThuKy_Font_Italic").Value = chkItalic.Checked.ToString

            Configuration.Save(ConfigurationSaveMode.Full, True)
            ConfigurationManager.RefreshSection("appSettings")
            MsgBox("Thành công")
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            Me.Close()
        End Try

    End Sub


    Private Sub txtSample_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSample.KeyDown
        e.SuppressKeyPress = True
    End Sub

    Private Sub lstFont_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstFont.SelectedIndexChanged

    End Sub
End Class