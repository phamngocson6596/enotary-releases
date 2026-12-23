<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CcvListForm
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
        Me.HuongDanLabel = New System.Windows.Forms.Label()
        Me.NamesTextbox = New System.Windows.Forms.TextBox()
        Me.LuuButton = New System.Windows.Forms.Button()
        Me.HuyButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'HuongDanLabel
        '
        Me.HuongDanLabel.AutoSize = True
        Me.HuongDanLabel.Location = New System.Drawing.Point(12, 9)
        Me.HuongDanLabel.Name = "HuongDanLabel"
        Me.HuongDanLabel.Size = New System.Drawing.Size(290, 26)
        Me.HuongDanLabel.TabIndex = 3
        Me.HuongDanLabel.Text = "Mỗi dòng một tên công chứng viên." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Tên được điền vào lời chứng đúng như bạn gõ ở đây."
        '
        'NamesTextbox
        '
        Me.NamesTextbox.AcceptsReturn = True
        Me.NamesTextbox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NamesTextbox.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NamesTextbox.Location = New System.Drawing.Point(12, 44)
        Me.NamesTextbox.Multiline = True
        Me.NamesTextbox.Name = "NamesTextbox"
        Me.NamesTextbox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.NamesTextbox.Size = New System.Drawing.Size(320, 190)
        Me.NamesTextbox.TabIndex = 0
        Me.NamesTextbox.WordWrap = False
        '
        'LuuButton
        '
        Me.LuuButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LuuButton.Location = New System.Drawing.Point(176, 243)
        Me.LuuButton.Name = "LuuButton"
        Me.LuuButton.Size = New System.Drawing.Size(75, 26)
        Me.LuuButton.TabIndex = 1
        Me.LuuButton.Text = "Lưu"
        Me.LuuButton.UseVisualStyleBackColor = True
        '
        'HuyButton
        '
        Me.HuyButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HuyButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.HuyButton.Location = New System.Drawing.Point(257, 243)
        Me.HuyButton.Name = "HuyButton"
        Me.HuyButton.Size = New System.Drawing.Size(75, 26)
        Me.HuyButton.TabIndex = 2
        Me.HuyButton.Text = "Huỷ"
        Me.HuyButton.UseVisualStyleBackColor = True
        '
        'CcvListForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.HuyButton
        Me.ClientSize = New System.Drawing.Size(344, 281)
        Me.Controls.Add(Me.HuyButton)
        Me.Controls.Add(Me.LuuButton)
        Me.Controls.Add(Me.NamesTextbox)
        Me.Controls.Add(Me.HuongDanLabel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CcvListForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Danh sách công chứng viên"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents HuongDanLabel As Windows.Forms.Label
    Friend WithEvents NamesTextbox As Windows.Forms.TextBox
    Friend WithEvents LuuButton As Windows.Forms.Button
    Friend WithEvents HuyButton As Windows.Forms.Button
End Class
