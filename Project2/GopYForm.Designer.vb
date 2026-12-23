<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class GopYForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LoaiLabel = New System.Windows.Forms.Label()
        Me.LoaiCombo = New System.Windows.Forms.ComboBox()
        Me.NoiDungLabel = New System.Windows.Forms.Label()
        Me.NoiDungTextbox = New System.Windows.Forms.TextBox()
        Me.LienHeLabel = New System.Windows.Forms.Label()
        Me.LienHeTextbox = New System.Windows.Forms.TextBox()
        Me.AnhCheck = New System.Windows.Forms.CheckBox()
        Me.AnhCanhBaoLabel = New System.Windows.Forms.Label()
        Me.AnhPicture = New System.Windows.Forms.PictureBox()
        Me.KemTheoLabel = New System.Windows.Forms.Label()
        Me.TrangThaiLabel = New System.Windows.Forms.Label()
        Me.GuiButton = New System.Windows.Forms.Button()
        Me.HuyButton = New System.Windows.Forms.Button()
        CType(Me.AnhPicture, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LoaiLabel
        '
        Me.LoaiLabel.AutoSize = True
        Me.LoaiLabel.Location = New System.Drawing.Point(12, 15)
        Me.LoaiLabel.Name = "LoaiLabel"
        Me.LoaiLabel.Size = New System.Drawing.Size(27, 13)
        Me.LoaiLabel.TabIndex = 0
        Me.LoaiLabel.Text = "Loại"
        '
        'LoaiCombo
        '
        Me.LoaiCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.LoaiCombo.Location = New System.Drawing.Point(110, 12)
        Me.LoaiCombo.Name = "LoaiCombo"
        Me.LoaiCombo.Size = New System.Drawing.Size(200, 21)
        Me.LoaiCombo.TabIndex = 1
        '
        'NoiDungLabel
        '
        Me.NoiDungLabel.AutoSize = True
        Me.NoiDungLabel.Location = New System.Drawing.Point(12, 45)
        Me.NoiDungLabel.Name = "NoiDungLabel"
        Me.NoiDungLabel.Size = New System.Drawing.Size(300, 13)
        Me.NoiDungLabel.TabIndex = 2
        Me.NoiDungLabel.Text = "Nội dung (lỗi gặp phải, các bước để gặp lại lỗi, hoặc tính năng mong muốn)"
        '
        'NoiDungTextbox
        '
        Me.NoiDungTextbox.AcceptsReturn = True
        Me.NoiDungTextbox.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NoiDungTextbox.Location = New System.Drawing.Point(12, 63)
        Me.NoiDungTextbox.Multiline = True
        Me.NoiDungTextbox.Name = "NoiDungTextbox"
        Me.NoiDungTextbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.NoiDungTextbox.Size = New System.Drawing.Size(436, 150)
        Me.NoiDungTextbox.TabIndex = 3
        '
        'LienHeLabel
        '
        Me.LienHeLabel.AutoSize = True
        Me.LienHeLabel.Location = New System.Drawing.Point(12, 225)
        Me.LienHeLabel.Name = "LienHeLabel"
        Me.LienHeLabel.Size = New System.Drawing.Size(140, 13)
        Me.LienHeLabel.TabIndex = 4
        Me.LienHeLabel.Text = "Liên hệ (tên, SĐT/Zalo)"
        '
        'LienHeTextbox
        '
        Me.LienHeTextbox.Location = New System.Drawing.Point(160, 222)
        Me.LienHeTextbox.Name = "LienHeTextbox"
        Me.LienHeTextbox.Size = New System.Drawing.Size(288, 20)
        Me.LienHeTextbox.TabIndex = 5
        '
        'AnhCheck
        '
        Me.AnhCheck.AutoSize = True
        Me.AnhCheck.Location = New System.Drawing.Point(12, 254)
        Me.AnhCheck.Name = "AnhCheck"
        Me.AnhCheck.Size = New System.Drawing.Size(200, 17)
        Me.AnhCheck.TabIndex = 6
        Me.AnhCheck.Text = "Gửi kèm ảnh chụp cửa sổ Word"
        Me.AnhCheck.UseVisualStyleBackColor = True
        '
        'AnhCanhBaoLabel
        '
        Me.AnhCanhBaoLabel.AutoSize = True
        Me.AnhCanhBaoLabel.ForeColor = System.Drawing.Color.Firebrick
        Me.AnhCanhBaoLabel.Location = New System.Drawing.Point(28, 274)
        Me.AnhCanhBaoLabel.Name = "AnhCanhBaoLabel"
        Me.AnhCanhBaoLabel.Size = New System.Drawing.Size(300, 13)
        Me.AnhCanhBaoLabel.TabIndex = 7
        Me.AnhCanhBaoLabel.Text = "Ảnh có thể chứa thông tin khách hàng trong văn bản đang mở."
        '
        'AnhPicture
        '
        Me.AnhPicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.AnhPicture.Location = New System.Drawing.Point(12, 296)
        Me.AnhPicture.Name = "AnhPicture"
        Me.AnhPicture.Size = New System.Drawing.Size(200, 112)
        Me.AnhPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.AnhPicture.TabIndex = 8
        Me.AnhPicture.TabStop = False
        Me.AnhPicture.Visible = False
        '
        'KemTheoLabel
        '
        Me.KemTheoLabel.ForeColor = System.Drawing.SystemColors.GrayText
        Me.KemTheoLabel.Location = New System.Drawing.Point(222, 296)
        Me.KemTheoLabel.Name = "KemTheoLabel"
        Me.KemTheoLabel.Size = New System.Drawing.Size(226, 44)
        Me.KemTheoLabel.TabIndex = 9
        Me.KemTheoLabel.Text = "Tự gửi kèm: phiên bản E-Notary, Windows, Word, .NET. Không gửi nội dung văn bản."
        '
        'TrangThaiLabel
        '
        Me.TrangThaiLabel.Location = New System.Drawing.Point(12, 418)
        Me.TrangThaiLabel.Name = "TrangThaiLabel"
        Me.TrangThaiLabel.Size = New System.Drawing.Size(270, 40)
        Me.TrangThaiLabel.TabIndex = 10
        '
        'GuiButton
        '
        Me.GuiButton.Location = New System.Drawing.Point(292, 426)
        Me.GuiButton.Name = "GuiButton"
        Me.GuiButton.Size = New System.Drawing.Size(75, 28)
        Me.GuiButton.TabIndex = 11
        Me.GuiButton.Text = "Gửi"
        Me.GuiButton.UseVisualStyleBackColor = True
        '
        'HuyButton
        '
        Me.HuyButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.HuyButton.Location = New System.Drawing.Point(373, 426)
        Me.HuyButton.Name = "HuyButton"
        Me.HuyButton.Size = New System.Drawing.Size(75, 28)
        Me.HuyButton.TabIndex = 12
        Me.HuyButton.Text = "Huỷ"
        Me.HuyButton.UseVisualStyleBackColor = True
        '
        'GopYForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.HuyButton
        Me.ClientSize = New System.Drawing.Size(460, 466)
        Me.Controls.Add(Me.LoaiLabel)
        Me.Controls.Add(Me.LoaiCombo)
        Me.Controls.Add(Me.NoiDungLabel)
        Me.Controls.Add(Me.NoiDungTextbox)
        Me.Controls.Add(Me.LienHeLabel)
        Me.Controls.Add(Me.LienHeTextbox)
        Me.Controls.Add(Me.AnhCheck)
        Me.Controls.Add(Me.AnhCanhBaoLabel)
        Me.Controls.Add(Me.AnhPicture)
        Me.Controls.Add(Me.KemTheoLabel)
        Me.Controls.Add(Me.TrangThaiLabel)
        Me.Controls.Add(Me.GuiButton)
        Me.Controls.Add(Me.HuyButton)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "GopYForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Góp ý / Báo lỗi E-Notary"
        CType(Me.AnhPicture, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LoaiLabel As Windows.Forms.Label
    Friend WithEvents LoaiCombo As Windows.Forms.ComboBox
    Friend WithEvents NoiDungLabel As Windows.Forms.Label
    Friend WithEvents NoiDungTextbox As Windows.Forms.TextBox
    Friend WithEvents LienHeLabel As Windows.Forms.Label
    Friend WithEvents LienHeTextbox As Windows.Forms.TextBox
    Friend WithEvents AnhCheck As Windows.Forms.CheckBox
    Friend WithEvents AnhCanhBaoLabel As Windows.Forms.Label
    Friend WithEvents AnhPicture As Windows.Forms.PictureBox
    Friend WithEvents KemTheoLabel As Windows.Forms.Label
    Friend WithEvents TrangThaiLabel As Windows.Forms.Label
    Friend WithEvents GuiButton As Windows.Forms.Button
    Friend WithEvents HuyButton As Windows.Forms.Button
End Class
