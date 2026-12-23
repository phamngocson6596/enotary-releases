<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CaiDatDienNhanhForm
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
        Me.NgayGroup = New System.Windows.Forms.GroupBox()
        Me.NgayChuRadio = New System.Windows.Forms.RadioButton()
        Me.NgayGachRadio = New System.Windows.Forms.RadioButton()
        Me.OngBaGroup = New System.Windows.Forms.GroupBox()
        Me.NguoiLabel = New System.Windows.Forms.Label()
        Me.NguoiCombo = New System.Windows.Forms.ComboBox()
        Me.SinhLabel = New System.Windows.Forms.Label()
        Me.SinhCombo = New System.Windows.Forms.ComboBox()
        Me.GiayToLabel = New System.Windows.Forms.Label()
        Me.GiayToCombo = New System.Windows.Forms.ComboBox()
        Me.NgayCapCheck = New System.Windows.Forms.CheckBox()
        Me.DiaChiLabel = New System.Windows.Forms.Label()
        Me.DiaChiCombo = New System.Windows.Forms.ComboBox()
        Me.TrinhBayLabel = New System.Windows.Forms.Label()
        Me.TrinhBayCombo = New System.Windows.Forms.ComboBox()
        Me.TabCheck = New System.Windows.Forms.CheckBox()
        Me.TabNumeric = New System.Windows.Forms.NumericUpDown()
        Me.XemTruocLabel = New System.Windows.Forms.Label()
        Me.XemTruocTextbox = New System.Windows.Forms.TextBox()
        Me.MacDinhButton = New System.Windows.Forms.Button()
        Me.LuuButton = New System.Windows.Forms.Button()
        Me.HuyButton = New System.Windows.Forms.Button()
        Me.NgayGroup.SuspendLayout()
        Me.OngBaGroup.SuspendLayout()
        CType(Me.TabNumeric, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'NgayGroup
        '
        Me.NgayGroup.Controls.Add(Me.NgayChuRadio)
        Me.NgayGroup.Controls.Add(Me.NgayGachRadio)
        Me.NgayGroup.Location = New System.Drawing.Point(12, 12)
        Me.NgayGroup.Name = "NgayGroup"
        Me.NgayGroup.Size = New System.Drawing.Size(416, 76)
        Me.NgayGroup.TabIndex = 0
        Me.NgayGroup.TabStop = False
        Me.NgayGroup.Text = "Kiểu ngày của nút Ngày lời chứng"
        '
        'NgayChuRadio
        '
        Me.NgayChuRadio.AutoSize = True
        Me.NgayChuRadio.Location = New System.Drawing.Point(14, 22)
        Me.NgayChuRadio.Name = "NgayChuRadio"
        Me.NgayChuRadio.Size = New System.Drawing.Size(200, 17)
        Me.NgayChuRadio.TabIndex = 0
        Me.NgayChuRadio.TabStop = True
        Me.NgayChuRadio.UseVisualStyleBackColor = True
        '
        'NgayGachRadio
        '
        Me.NgayGachRadio.AutoSize = True
        Me.NgayGachRadio.Location = New System.Drawing.Point(14, 46)
        Me.NgayGachRadio.Name = "NgayGachRadio"
        Me.NgayGachRadio.Size = New System.Drawing.Size(200, 17)
        Me.NgayGachRadio.TabIndex = 1
        Me.NgayGachRadio.TabStop = True
        Me.NgayGachRadio.UseVisualStyleBackColor = True
        '
        'OngBaGroup
        '
        Me.OngBaGroup.Controls.Add(Me.NguoiLabel)
        Me.OngBaGroup.Controls.Add(Me.NguoiCombo)
        Me.OngBaGroup.Controls.Add(Me.SinhLabel)
        Me.OngBaGroup.Controls.Add(Me.SinhCombo)
        Me.OngBaGroup.Controls.Add(Me.GiayToLabel)
        Me.OngBaGroup.Controls.Add(Me.GiayToCombo)
        Me.OngBaGroup.Controls.Add(Me.NgayCapCheck)
        Me.OngBaGroup.Controls.Add(Me.DiaChiLabel)
        Me.OngBaGroup.Controls.Add(Me.DiaChiCombo)
        Me.OngBaGroup.Controls.Add(Me.TrinhBayLabel)
        Me.OngBaGroup.Controls.Add(Me.TrinhBayCombo)
        Me.OngBaGroup.Controls.Add(Me.TabCheck)
        Me.OngBaGroup.Controls.Add(Me.TabNumeric)
        Me.OngBaGroup.Controls.Add(Me.XemTruocLabel)
        Me.OngBaGroup.Controls.Add(Me.XemTruocTextbox)
        Me.OngBaGroup.Location = New System.Drawing.Point(12, 96)
        Me.OngBaGroup.Name = "OngBaGroup"
        Me.OngBaGroup.Size = New System.Drawing.Size(416, 382)
        Me.OngBaGroup.TabIndex = 1
        Me.OngBaGroup.TabStop = False
        Me.OngBaGroup.Text = "Khung ông/bà"
        '
        'NguoiLabel
        '
        Me.NguoiLabel.AutoSize = True
        Me.NguoiLabel.Location = New System.Drawing.Point(12, 29)
        Me.NguoiLabel.Name = "NguoiLabel"
        Me.NguoiLabel.Size = New System.Drawing.Size(37, 13)
        Me.NguoiLabel.TabIndex = 0
        Me.NguoiLabel.Text = "Người"
        '
        'NguoiCombo
        '
        Me.NguoiCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NguoiCombo.Location = New System.Drawing.Point(130, 26)
        Me.NguoiCombo.Name = "NguoiCombo"
        Me.NguoiCombo.Size = New System.Drawing.Size(270, 21)
        Me.NguoiCombo.TabIndex = 1
        '
        'SinhLabel
        '
        Me.SinhLabel.AutoSize = True
        Me.SinhLabel.Location = New System.Drawing.Point(12, 59)
        Me.SinhLabel.Name = "SinhLabel"
        Me.SinhLabel.Size = New System.Drawing.Size(80, 13)
        Me.SinhLabel.TabIndex = 2
        Me.SinhLabel.Text = "Dòng ngày sinh"
        '
        'SinhCombo
        '
        Me.SinhCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.SinhCombo.Location = New System.Drawing.Point(130, 56)
        Me.SinhCombo.Name = "SinhCombo"
        Me.SinhCombo.Size = New System.Drawing.Size(270, 21)
        Me.SinhCombo.TabIndex = 3
        '
        'GiayToLabel
        '
        Me.GiayToLabel.AutoSize = True
        Me.GiayToLabel.Location = New System.Drawing.Point(12, 89)
        Me.GiayToLabel.Name = "GiayToLabel"
        Me.GiayToLabel.Size = New System.Drawing.Size(44, 13)
        Me.GiayToLabel.TabIndex = 4
        Me.GiayToLabel.Text = "Giấy tờ"
        '
        'GiayToCombo
        '
        Me.GiayToCombo.Location = New System.Drawing.Point(130, 86)
        Me.GiayToCombo.Name = "GiayToCombo"
        Me.GiayToCombo.Size = New System.Drawing.Size(270, 21)
        Me.GiayToCombo.TabIndex = 5
        '
        'NgayCapCheck
        '
        Me.NgayCapCheck.AutoSize = True
        Me.NgayCapCheck.Location = New System.Drawing.Point(130, 114)
        Me.NgayCapCheck.Name = "NgayCapCheck"
        Me.NgayCapCheck.Size = New System.Drawing.Size(200, 17)
        Me.NgayCapCheck.TabIndex = 6
        Me.NgayCapCheck.Text = "Thêm ""ngày cấp"" sau số giấy tờ"
        Me.NgayCapCheck.UseVisualStyleBackColor = True
        '
        'DiaChiLabel
        '
        Me.DiaChiLabel.AutoSize = True
        Me.DiaChiLabel.Location = New System.Drawing.Point(12, 145)
        Me.DiaChiLabel.Name = "DiaChiLabel"
        Me.DiaChiLabel.Size = New System.Drawing.Size(71, 13)
        Me.DiaChiLabel.TabIndex = 7
        Me.DiaChiLabel.Text = "Dòng địa chỉ"
        '
        'DiaChiCombo
        '
        Me.DiaChiCombo.Location = New System.Drawing.Point(130, 142)
        Me.DiaChiCombo.Name = "DiaChiCombo"
        Me.DiaChiCombo.Size = New System.Drawing.Size(270, 21)
        Me.DiaChiCombo.TabIndex = 8
        '
        'TrinhBayLabel
        '
        Me.TrinhBayLabel.AutoSize = True
        Me.TrinhBayLabel.Location = New System.Drawing.Point(12, 175)
        Me.TrinhBayLabel.Name = "TrinhBayLabel"
        Me.TrinhBayLabel.Size = New System.Drawing.Size(52, 13)
        Me.TrinhBayLabel.TabIndex = 13
        Me.TrinhBayLabel.Text = "Trình bày"
        '
        'TrinhBayCombo
        '
        Me.TrinhBayCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TrinhBayCombo.Location = New System.Drawing.Point(130, 172)
        Me.TrinhBayCombo.Name = "TrinhBayCombo"
        Me.TrinhBayCombo.Size = New System.Drawing.Size(270, 21)
        Me.TrinhBayCombo.TabIndex = 9
        '
        'TabCheck
        '
        Me.TabCheck.AutoSize = True
        Me.TabCheck.Location = New System.Drawing.Point(12, 205)
        Me.TabCheck.Name = "TabCheck"
        Me.TabCheck.Size = New System.Drawing.Size(210, 17)
        Me.TabCheck.TabIndex = 10
        Me.TabCheck.Text = "Căn dấu hai chấm bằng tab, tại (cm)"
        Me.TabCheck.UseVisualStyleBackColor = True
        '
        'TabNumeric
        '
        Me.TabNumeric.DecimalPlaces = 2
        Me.TabNumeric.Increment = New Decimal(New Integer() {25, 0, 0, 131072})
        Me.TabNumeric.Location = New System.Drawing.Point(240, 203)
        Me.TabNumeric.Maximum = New Decimal(New Integer() {15, 0, 0, 0})
        Me.TabNumeric.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.TabNumeric.Name = "TabNumeric"
        Me.TabNumeric.Size = New System.Drawing.Size(70, 20)
        Me.TabNumeric.TabIndex = 11
        Me.TabNumeric.Value = New Decimal(New Integer() {525, 0, 0, 131072})
        '
        'XemTruocLabel
        '
        Me.XemTruocLabel.AutoSize = True
        Me.XemTruocLabel.Location = New System.Drawing.Point(12, 236)
        Me.XemTruocLabel.Name = "XemTruocLabel"
        Me.XemTruocLabel.Size = New System.Drawing.Size(58, 13)
        Me.XemTruocLabel.TabIndex = 14
        Me.XemTruocLabel.Text = "Xem trước:"
        '
        'XemTruocTextbox
        '
        Me.XemTruocTextbox.Font = New System.Drawing.Font("Times New Roman", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XemTruocTextbox.Location = New System.Drawing.Point(12, 254)
        Me.XemTruocTextbox.Multiline = True
        Me.XemTruocTextbox.Name = "XemTruocTextbox"
        Me.XemTruocTextbox.ReadOnly = True
        Me.XemTruocTextbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.XemTruocTextbox.Size = New System.Drawing.Size(388, 116)
        Me.XemTruocTextbox.TabIndex = 12
        Me.XemTruocTextbox.TabStop = False
        Me.XemTruocTextbox.WordWrap = False
        '
        'MacDinhButton
        '
        Me.MacDinhButton.Location = New System.Drawing.Point(12, 490)
        Me.MacDinhButton.Name = "MacDinhButton"
        Me.MacDinhButton.Size = New System.Drawing.Size(90, 26)
        Me.MacDinhButton.TabIndex = 2
        Me.MacDinhButton.Text = "Về mặc định"
        Me.MacDinhButton.UseVisualStyleBackColor = True
        '
        'LuuButton
        '
        Me.LuuButton.Location = New System.Drawing.Point(272, 490)
        Me.LuuButton.Name = "LuuButton"
        Me.LuuButton.Size = New System.Drawing.Size(75, 26)
        Me.LuuButton.TabIndex = 3
        Me.LuuButton.Text = "Lưu"
        Me.LuuButton.UseVisualStyleBackColor = True
        '
        'HuyButton
        '
        Me.HuyButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.HuyButton.Location = New System.Drawing.Point(353, 490)
        Me.HuyButton.Name = "HuyButton"
        Me.HuyButton.Size = New System.Drawing.Size(75, 26)
        Me.HuyButton.TabIndex = 4
        Me.HuyButton.Text = "Huỷ"
        Me.HuyButton.UseVisualStyleBackColor = True
        '
        'CaiDatDienNhanhForm
        '
        Me.AcceptButton = Me.LuuButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.HuyButton
        Me.ClientSize = New System.Drawing.Size(440, 528)
        Me.Controls.Add(Me.NgayGroup)
        Me.Controls.Add(Me.OngBaGroup)
        Me.Controls.Add(Me.MacDinhButton)
        Me.Controls.Add(Me.LuuButton)
        Me.Controls.Add(Me.HuyButton)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CaiDatDienNhanhForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tùy chỉnh điền nhanh"
        Me.NgayGroup.ResumeLayout(False)
        Me.NgayGroup.PerformLayout()
        Me.OngBaGroup.ResumeLayout(False)
        Me.OngBaGroup.PerformLayout()
        CType(Me.TabNumeric, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents NgayGroup As Windows.Forms.GroupBox
    Friend WithEvents NgayChuRadio As Windows.Forms.RadioButton
    Friend WithEvents NgayGachRadio As Windows.Forms.RadioButton
    Friend WithEvents OngBaGroup As Windows.Forms.GroupBox
    Friend WithEvents NguoiLabel As Windows.Forms.Label
    Friend WithEvents NguoiCombo As Windows.Forms.ComboBox
    Friend WithEvents SinhLabel As Windows.Forms.Label
    Friend WithEvents SinhCombo As Windows.Forms.ComboBox
    Friend WithEvents GiayToLabel As Windows.Forms.Label
    Friend WithEvents GiayToCombo As Windows.Forms.ComboBox
    Friend WithEvents NgayCapCheck As Windows.Forms.CheckBox
    Friend WithEvents DiaChiLabel As Windows.Forms.Label
    Friend WithEvents DiaChiCombo As Windows.Forms.ComboBox
    Friend WithEvents TrinhBayLabel As Windows.Forms.Label
    Friend WithEvents TrinhBayCombo As Windows.Forms.ComboBox
    Friend WithEvents TabCheck As Windows.Forms.CheckBox
    Friend WithEvents TabNumeric As Windows.Forms.NumericUpDown
    Friend WithEvents XemTruocLabel As Windows.Forms.Label
    Friend WithEvents XemTruocTextbox As Windows.Forms.TextBox
    Friend WithEvents MacDinhButton As Windows.Forms.Button
    Friend WithEvents LuuButton As Windows.Forms.Button
    Friend WithEvents HuyButton As Windows.Forms.Button
End Class
