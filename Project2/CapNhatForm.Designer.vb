<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CapNhatForm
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
        Me.TieuDeLabel = New System.Windows.Forms.Label()
        Me.HienTaiLabel = New System.Windows.Forms.Label()
        Me.GhiChuTextbox = New System.Windows.Forms.TextBox()
        Me.HuongDanLabel = New System.Windows.Forms.Label()
        Me.ChiTietLink = New System.Windows.Forms.LinkLabel()
        Me.TaiButton = New System.Windows.Forms.Button()
        Me.DeSauButton = New System.Windows.Forms.Button()
        Me.BoQuaButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'TieuDeLabel
        '
        Me.TieuDeLabel.AutoSize = True
        Me.TieuDeLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TieuDeLabel.Location = New System.Drawing.Point(12, 10)
        Me.TieuDeLabel.Name = "TieuDeLabel"
        Me.TieuDeLabel.Size = New System.Drawing.Size(200, 16)
        Me.TieuDeLabel.TabIndex = 0
        '
        'HienTaiLabel
        '
        Me.HienTaiLabel.AutoSize = True
        Me.HienTaiLabel.ForeColor = System.Drawing.SystemColors.GrayText
        Me.HienTaiLabel.Location = New System.Drawing.Point(12, 32)
        Me.HienTaiLabel.Name = "HienTaiLabel"
        Me.HienTaiLabel.Size = New System.Drawing.Size(150, 13)
        Me.HienTaiLabel.TabIndex = 1
        '
        'GhiChuTextbox
        '
        Me.GhiChuTextbox.BackColor = System.Drawing.SystemColors.Window
        Me.GhiChuTextbox.Location = New System.Drawing.Point(12, 52)
        Me.GhiChuTextbox.Multiline = True
        Me.GhiChuTextbox.Name = "GhiChuTextbox"
        Me.GhiChuTextbox.ReadOnly = True
        Me.GhiChuTextbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.GhiChuTextbox.Size = New System.Drawing.Size(356, 96)
        Me.GhiChuTextbox.TabIndex = 2
        Me.GhiChuTextbox.TabStop = False
        '
        'HuongDanLabel
        '
        Me.HuongDanLabel.Location = New System.Drawing.Point(12, 154)
        Me.HuongDanLabel.Name = "HuongDanLabel"
        Me.HuongDanLabel.Size = New System.Drawing.Size(270, 30)
        Me.HuongDanLabel.TabIndex = 3
        Me.HuongDanLabel.Text = "Tải xong: tắt Word, giải nén file zip, chạy CaiDat.cmd. Không cần gỡ bản cũ."
        '
        'ChiTietLink
        '
        Me.ChiTietLink.AutoSize = True
        Me.ChiTietLink.Location = New System.Drawing.Point(296, 154)
        Me.ChiTietLink.Name = "ChiTietLink"
        Me.ChiTietLink.Size = New System.Drawing.Size(70, 13)
        Me.ChiTietLink.TabIndex = 4
        Me.ChiTietLink.TabStop = True
        Me.ChiTietLink.Text = "Xem chi tiết"
        '
        'TaiButton
        '
        Me.TaiButton.Location = New System.Drawing.Point(12, 192)
        Me.TaiButton.Name = "TaiButton"
        Me.TaiButton.Size = New System.Drawing.Size(110, 28)
        Me.TaiButton.TabIndex = 5
        Me.TaiButton.Text = "Tải bản mới"
        Me.TaiButton.UseVisualStyleBackColor = True
        '
        'DeSauButton
        '
        Me.DeSauButton.Location = New System.Drawing.Point(150, 192)
        Me.DeSauButton.Name = "DeSauButton"
        Me.DeSauButton.Size = New System.Drawing.Size(90, 28)
        Me.DeSauButton.TabIndex = 6
        Me.DeSauButton.Text = "Để sau"
        Me.DeSauButton.UseVisualStyleBackColor = True
        '
        'BoQuaButton
        '
        Me.BoQuaButton.Location = New System.Drawing.Point(246, 192)
        Me.BoQuaButton.Name = "BoQuaButton"
        Me.BoQuaButton.Size = New System.Drawing.Size(122, 28)
        Me.BoQuaButton.TabIndex = 7
        Me.BoQuaButton.Text = "Bỏ qua bản này"
        Me.BoQuaButton.UseVisualStyleBackColor = True
        '
        'CapNhatForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.DeSauButton
        Me.ClientSize = New System.Drawing.Size(380, 232)
        Me.Controls.Add(Me.TieuDeLabel)
        Me.Controls.Add(Me.HienTaiLabel)
        Me.Controls.Add(Me.GhiChuTextbox)
        Me.Controls.Add(Me.HuongDanLabel)
        Me.Controls.Add(Me.ChiTietLink)
        Me.Controls.Add(Me.TaiButton)
        Me.Controls.Add(Me.DeSauButton)
        Me.Controls.Add(Me.BoQuaButton)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "CapNhatForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Cập nhật E-Notary"
        Me.TopMost = True
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TieuDeLabel As Windows.Forms.Label
    Friend WithEvents HienTaiLabel As Windows.Forms.Label
    Friend WithEvents GhiChuTextbox As Windows.Forms.TextBox
    Friend WithEvents HuongDanLabel As Windows.Forms.Label
    Friend WithEvents ChiTietLink As Windows.Forms.LinkLabel
    Friend WithEvents TaiButton As Windows.Forms.Button
    Friend WithEvents DeSauButton As Windows.Forms.Button
    Friend WithEvents BoQuaButton As Windows.Forms.Button
End Class
