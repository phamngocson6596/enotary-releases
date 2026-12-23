<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SoatLoiForm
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
        Me.BaiSoatPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.KetQuaList = New System.Windows.Forms.ListView()
        Me.LoaiColumn = New System.Windows.Forms.ColumnHeader()
        Me.NoiDungColumn = New System.Windows.Forms.ColumnHeader()
        Me.TrangThaiLabel = New System.Windows.Forms.Label()
        Me.SoatLaiButton = New System.Windows.Forms.Button()
        Me.DongButton = New System.Windows.Forms.Button()
        Me.InTiepButton = New System.Windows.Forms.Button()
        Me.DungInButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'BaiSoatPanel
        '
        Me.BaiSoatPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BaiSoatPanel.Location = New System.Drawing.Point(12, 8)
        Me.BaiSoatPanel.Name = "BaiSoatPanel"
        Me.BaiSoatPanel.Size = New System.Drawing.Size(616, 50)
        Me.BaiSoatPanel.TabIndex = 0
        '
        'KetQuaList
        '
        Me.KetQuaList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KetQuaList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.LoaiColumn, Me.NoiDungColumn})
        Me.KetQuaList.FullRowSelect = True
        Me.KetQuaList.HideSelection = False
        Me.KetQuaList.Location = New System.Drawing.Point(12, 62)
        Me.KetQuaList.MultiSelect = False
        Me.KetQuaList.Name = "KetQuaList"
        Me.KetQuaList.Size = New System.Drawing.Size(616, 300)
        Me.KetQuaList.TabIndex = 1
        Me.KetQuaList.UseCompatibleStateImageBehavior = False
        Me.KetQuaList.View = System.Windows.Forms.View.Details
        '
        'LoaiColumn
        '
        Me.LoaiColumn.Text = "Loại"
        Me.LoaiColumn.Width = 110
        '
        'NoiDungColumn
        '
        Me.NoiDungColumn.Text = "Nội dung"
        Me.NoiDungColumn.Width = 480
        '
        'TrangThaiLabel
        '
        Me.TrangThaiLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TrangThaiLabel.Location = New System.Drawing.Point(12, 370)
        Me.TrangThaiLabel.Name = "TrangThaiLabel"
        Me.TrangThaiLabel.Size = New System.Drawing.Size(410, 36)
        Me.TrangThaiLabel.TabIndex = 2
        '
        'SoatLaiButton
        '
        Me.SoatLaiButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SoatLaiButton.Location = New System.Drawing.Point(432, 374)
        Me.SoatLaiButton.Name = "SoatLaiButton"
        Me.SoatLaiButton.Size = New System.Drawing.Size(95, 28)
        Me.SoatLaiButton.TabIndex = 3
        Me.SoatLaiButton.Text = "Soát lại"
        Me.SoatLaiButton.UseVisualStyleBackColor = True
        '
        'DongButton
        '
        Me.DongButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DongButton.Location = New System.Drawing.Point(533, 374)
        Me.DongButton.Name = "DongButton"
        Me.DongButton.Size = New System.Drawing.Size(95, 28)
        Me.DongButton.TabIndex = 4
        Me.DongButton.Text = "Đóng"
        Me.DongButton.UseVisualStyleBackColor = True
        '
        'InTiepButton
        '
        Me.InTiepButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InTiepButton.Location = New System.Drawing.Point(432, 374)
        Me.InTiepButton.Name = "InTiepButton"
        Me.InTiepButton.Size = New System.Drawing.Size(95, 28)
        Me.InTiepButton.TabIndex = 5
        Me.InTiepButton.Text = "In tiếp"
        Me.InTiepButton.UseVisualStyleBackColor = True
        '
        'DungInButton
        '
        Me.DungInButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DungInButton.Location = New System.Drawing.Point(533, 374)
        Me.DungInButton.Name = "DungInButton"
        Me.DungInButton.Size = New System.Drawing.Size(95, 28)
        Me.DungInButton.TabIndex = 6
        Me.DungInButton.Text = "Dừng in để sửa"
        Me.DungInButton.UseVisualStyleBackColor = True
        '
        'SoatLoiForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(640, 414)
        Me.Controls.Add(Me.BaiSoatPanel)
        Me.Controls.Add(Me.KetQuaList)
        Me.Controls.Add(Me.TrangThaiLabel)
        Me.Controls.Add(Me.SoatLaiButton)
        Me.Controls.Add(Me.DongButton)
        Me.Controls.Add(Me.InTiepButton)
        Me.Controls.Add(Me.DungInButton)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(500, 300)
        Me.Name = "SoatLoiForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Soát lỗi văn bản"
        Me.TopMost = True
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BaiSoatPanel As Windows.Forms.FlowLayoutPanel
    Friend WithEvents KetQuaList As Windows.Forms.ListView
    Friend WithEvents LoaiColumn As Windows.Forms.ColumnHeader
    Friend WithEvents NoiDungColumn As Windows.Forms.ColumnHeader
    Friend WithEvents TrangThaiLabel As Windows.Forms.Label
    Friend WithEvents SoatLaiButton As Windows.Forms.Button
    Friend WithEvents DongButton As Windows.Forms.Button
    Friend WithEvents InTiepButton As Windows.Forms.Button
    Friend WithEvents DungInButton As Windows.Forms.Button
End Class
