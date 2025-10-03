<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrontEnd
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lstnamelist = New System.Windows.Forms.ListBox()
        Me.txtpersonsname = New System.Windows.Forms.TextBox()
        Me.txtpersonsweight = New System.Windows.Forms.TextBox()
        Me.txtpersonspayrate = New System.Windows.Forms.TextBox()
        Me.txtpersonssavings = New System.Windows.Forms.TextBox()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.lblpersonname = New System.Windows.Forms.Label()
        Me.lblpersonspayrate = New System.Windows.Forms.Label()
        Me.lblpersonsweight = New System.Windows.Forms.Label()
        Me.lblpersonssavings = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.cbxcheckall = New System.Windows.Forms.CheckBox()
        Me.cbxmedical = New System.Windows.Forms.CheckBox()
        Me.cbxvision = New System.Windows.Forms.CheckBox()
        Me.cbxdental = New System.Windows.Forms.CheckBox()
        Me.grbInsurance = New System.Windows.Forms.GroupBox()
        Me.MenuStrip1.SuspendLayout()
        Me.grbInsurance.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstnamelist
        '
        Me.lstnamelist.BackColor = System.Drawing.Color.LightSalmon
        Me.lstnamelist.FormattingEnabled = True
        Me.lstnamelist.Location = New System.Drawing.Point(236, 35)
        Me.lstnamelist.Name = "lstnamelist"
        Me.lstnamelist.Size = New System.Drawing.Size(120, 225)
        Me.lstnamelist.TabIndex = 0
        '
        'txtpersonsname
        '
        Me.txtpersonsname.BackColor = System.Drawing.Color.LightSalmon
        Me.txtpersonsname.Location = New System.Drawing.Point(11, 63)
        Me.txtpersonsname.Multiline = True
        Me.txtpersonsname.Name = "txtpersonsname"
        Me.txtpersonsname.Size = New System.Drawing.Size(106, 30)
        Me.txtpersonsname.TabIndex = 1
        '
        'txtpersonsweight
        '
        Me.txtpersonsweight.BackColor = System.Drawing.Color.LightSalmon
        Me.txtpersonsweight.Location = New System.Drawing.Point(122, 63)
        Me.txtpersonsweight.Multiline = True
        Me.txtpersonsweight.Name = "txtpersonsweight"
        Me.txtpersonsweight.Size = New System.Drawing.Size(106, 30)
        Me.txtpersonsweight.TabIndex = 2
        '
        'txtpersonspayrate
        '
        Me.txtpersonspayrate.BackColor = System.Drawing.Color.LightSalmon
        Me.txtpersonspayrate.Location = New System.Drawing.Point(11, 133)
        Me.txtpersonspayrate.Multiline = True
        Me.txtpersonspayrate.Name = "txtpersonspayrate"
        Me.txtpersonspayrate.Size = New System.Drawing.Size(106, 30)
        Me.txtpersonspayrate.TabIndex = 3
        '
        'txtpersonssavings
        '
        Me.txtpersonssavings.BackColor = System.Drawing.Color.LightSalmon
        Me.txtpersonssavings.Location = New System.Drawing.Point(122, 133)
        Me.txtpersonssavings.Multiline = True
        Me.txtpersonssavings.Name = "txtpersonssavings"
        Me.txtpersonssavings.Size = New System.Drawing.Size(106, 30)
        Me.txtpersonssavings.TabIndex = 4
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.SandyBrown
        Me.btnDelete.Location = New System.Drawing.Point(147, 223)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(81, 37)
        Me.btnDelete.TabIndex = 5
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.SandyBrown
        Me.btnAdd.Location = New System.Drawing.Point(147, 172)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(81, 37)
        Me.btnAdd.TabIndex = 6
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'lblpersonname
        '
        Me.lblpersonname.AutoSize = True
        Me.lblpersonname.Location = New System.Drawing.Point(14, 33)
        Me.lblpersonname.Name = "lblpersonname"
        Me.lblpersonname.Size = New System.Drawing.Size(87, 26)
        Me.lblpersonname.TabIndex = 7
        Me.lblpersonname.Text = "Please enter the " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "persons name"
        '
        'lblpersonspayrate
        '
        Me.lblpersonspayrate.AutoSize = True
        Me.lblpersonspayrate.Location = New System.Drawing.Point(11, 104)
        Me.lblpersonspayrate.Name = "lblpersonspayrate"
        Me.lblpersonspayrate.Size = New System.Drawing.Size(87, 26)
        Me.lblpersonspayrate.TabIndex = 8
        Me.lblpersonspayrate.Text = "Please enter the " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "persons payrate"
        '
        'lblpersonsweight
        '
        Me.lblpersonsweight.AutoSize = True
        Me.lblpersonsweight.Location = New System.Drawing.Point(119, 33)
        Me.lblpersonsweight.Name = "lblpersonsweight"
        Me.lblpersonsweight.Size = New System.Drawing.Size(87, 26)
        Me.lblpersonsweight.TabIndex = 9
        Me.lblpersonsweight.Text = "Please enter the " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "persons weight"
        '
        'lblpersonssavings
        '
        Me.lblpersonssavings.AutoSize = True
        Me.lblpersonssavings.Location = New System.Drawing.Point(119, 104)
        Me.lblpersonssavings.Name = "lblpersonssavings"
        Me.lblpersonssavings.Size = New System.Drawing.Size(87, 26)
        Me.lblpersonssavings.TabIndex = 10
        Me.lblpersonssavings.Text = "Please enter the " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "persons savings"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.SandyBrown
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(379, 24)
        Me.MenuStrip1.TabIndex = 11
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.BackColor = System.Drawing.Color.SandyBrown
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.BackColor = System.Drawing.Color.SandyBrown
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'cbxcheckall
        '
        Me.cbxcheckall.AutoSize = True
        Me.cbxcheckall.Location = New System.Drawing.Point(6, 19)
        Me.cbxcheckall.Name = "cbxcheckall"
        Me.cbxcheckall.Size = New System.Drawing.Size(115, 17)
        Me.cbxcheckall.TabIndex = 17
        Me.cbxcheckall.Text = "Check All (11.43%)"
        Me.cbxcheckall.UseVisualStyleBackColor = True
        '
        'cbxmedical
        '
        Me.cbxmedical.AutoSize = True
        Me.cbxmedical.Location = New System.Drawing.Point(6, 35)
        Me.cbxmedical.Name = "cbxmedical"
        Me.cbxmedical.Size = New System.Drawing.Size(92, 17)
        Me.cbxmedical.TabIndex = 18
        Me.cbxmedical.Text = "Medical (11%)"
        Me.cbxmedical.UseVisualStyleBackColor = True
        '
        'cbxvision
        '
        Me.cbxvision.AutoSize = True
        Me.cbxvision.Location = New System.Drawing.Point(6, 52)
        Me.cbxvision.Name = "cbxvision"
        Me.cbxvision.Size = New System.Drawing.Size(86, 17)
        Me.cbxvision.TabIndex = 19
        Me.cbxvision.Text = "Vision (.10%)"
        Me.cbxvision.UseVisualStyleBackColor = True
        '
        'cbxdental
        '
        Me.cbxdental.AutoSize = True
        Me.cbxdental.Location = New System.Drawing.Point(6, 69)
        Me.cbxdental.Name = "cbxdental"
        Me.cbxdental.Size = New System.Drawing.Size(89, 17)
        Me.cbxdental.TabIndex = 20
        Me.cbxdental.Text = "Dental (.33%)"
        Me.cbxdental.UseVisualStyleBackColor = True
        '
        'grbInsurance
        '
        Me.grbInsurance.BackColor = System.Drawing.Color.Tan
        Me.grbInsurance.Controls.Add(Me.cbxcheckall)
        Me.grbInsurance.Controls.Add(Me.cbxmedical)
        Me.grbInsurance.Controls.Add(Me.cbxdental)
        Me.grbInsurance.Controls.Add(Me.cbxvision)
        Me.grbInsurance.Location = New System.Drawing.Point(12, 170)
        Me.grbInsurance.Name = "grbInsurance"
        Me.grbInsurance.Size = New System.Drawing.Size(129, 89)
        Me.grbInsurance.TabIndex = 21
        Me.grbInsurance.TabStop = False
        Me.grbInsurance.Text = "Insurance Selection"
        '
        'FrontEnd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(379, 285)
        Me.Controls.Add(Me.grbInsurance)
        Me.Controls.Add(Me.lblpersonssavings)
        Me.Controls.Add(Me.lblpersonsweight)
        Me.Controls.Add(Me.lblpersonspayrate)
        Me.Controls.Add(Me.lblpersonname)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.txtpersonssavings)
        Me.Controls.Add(Me.txtpersonspayrate)
        Me.Controls.Add(Me.txtpersonsweight)
        Me.Controls.Add(Me.txtpersonsname)
        Me.Controls.Add(Me.lstnamelist)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "FrontEnd"
        Me.Text = "Front End"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.grbInsurance.ResumeLayout(False)
        Me.grbInsurance.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstnamelist As ListBox
    Friend WithEvents txtpersonsname As TextBox
    Friend WithEvents txtpersonsweight As TextBox
    Friend WithEvents txtpersonspayrate As TextBox
    Friend WithEvents txtpersonssavings As TextBox
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents lblpersonname As Label
    Friend WithEvents lblpersonspayrate As Label
    Friend WithEvents lblpersonsweight As Label
    Friend WithEvents lblpersonssavings As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents cbxcheckall As CheckBox
    Friend WithEvents cbxmedical As CheckBox
    Friend WithEvents cbxvision As CheckBox
    Friend WithEvents cbxdental As CheckBox
    Friend WithEvents grbInsurance As GroupBox
End Class
