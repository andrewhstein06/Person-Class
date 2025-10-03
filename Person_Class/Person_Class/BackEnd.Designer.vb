<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BackEnd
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
        Me.btnExercise = New System.Windows.Forms.Button()
        Me.btnPromoteMe = New System.Windows.Forms.Button()
        Me.btnPayMe = New System.Windows.Forms.Button()
        Me.btnEat = New System.Windows.Forms.Button()
        Me.lblEat = New System.Windows.Forms.Label()
        Me.lblExercise = New System.Windows.Forms.Label()
        Me.lblPayMe = New System.Windows.Forms.Label()
        Me.lblPromoteMe = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblname = New System.Windows.Forms.Label()
        Me.lblweight = New System.Windows.Forms.Label()
        Me.lblpayrate = New System.Windows.Forms.Label()
        Me.lblpaycheck = New System.Windows.Forms.Label()
        Me.lblMedicalInsurance = New System.Windows.Forms.Label()
        Me.lblDentalInsurance = New System.Windows.Forms.Label()
        Me.lblVisionInsurance = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnExercise
        '
        Me.btnExercise.BackColor = System.Drawing.Color.SandyBrown
        Me.btnExercise.Location = New System.Drawing.Point(12, 127)
        Me.btnExercise.Name = "btnExercise"
        Me.btnExercise.Size = New System.Drawing.Size(74, 35)
        Me.btnExercise.TabIndex = 2
        Me.btnExercise.Text = "Exercise"
        Me.btnExercise.UseVisualStyleBackColor = False
        '
        'btnPromoteMe
        '
        Me.btnPromoteMe.BackColor = System.Drawing.Color.SandyBrown
        Me.btnPromoteMe.Location = New System.Drawing.Point(148, 126)
        Me.btnPromoteMe.Name = "btnPromoteMe"
        Me.btnPromoteMe.Size = New System.Drawing.Size(74, 35)
        Me.btnPromoteMe.TabIndex = 3
        Me.btnPromoteMe.Text = "Promote Me"
        Me.btnPromoteMe.UseVisualStyleBackColor = False
        '
        'btnPayMe
        '
        Me.btnPayMe.BackColor = System.Drawing.Color.SandyBrown
        Me.btnPayMe.Location = New System.Drawing.Point(148, 60)
        Me.btnPayMe.Name = "btnPayMe"
        Me.btnPayMe.Size = New System.Drawing.Size(74, 35)
        Me.btnPayMe.TabIndex = 4
        Me.btnPayMe.Text = "Pay Me"
        Me.btnPayMe.UseVisualStyleBackColor = False
        '
        'btnEat
        '
        Me.btnEat.BackColor = System.Drawing.Color.SandyBrown
        Me.btnEat.Location = New System.Drawing.Point(12, 60)
        Me.btnEat.Name = "btnEat"
        Me.btnEat.Size = New System.Drawing.Size(74, 35)
        Me.btnEat.TabIndex = 5
        Me.btnEat.Text = "Eat"
        Me.btnEat.UseVisualStyleBackColor = False
        '
        'lblEat
        '
        Me.lblEat.AutoSize = True
        Me.lblEat.Location = New System.Drawing.Point(12, 44)
        Me.lblEat.Name = "lblEat"
        Me.lblEat.Size = New System.Drawing.Size(126, 13)
        Me.lblEat.TabIndex = 6
        Me.lblEat.Text = "Current Weight of Person"
        '
        'lblExercise
        '
        Me.lblExercise.AutoSize = True
        Me.lblExercise.Location = New System.Drawing.Point(12, 111)
        Me.lblExercise.Name = "lblExercise"
        Me.lblExercise.Size = New System.Drawing.Size(117, 13)
        Me.lblExercise.TabIndex = 7
        Me.lblExercise.Text = "Weight After Exercising"
        '
        'lblPayMe
        '
        Me.lblPayMe.AutoSize = True
        Me.lblPayMe.Location = New System.Drawing.Point(148, 44)
        Me.lblPayMe.Name = "lblPayMe"
        Me.lblPayMe.Size = New System.Drawing.Size(92, 13)
        Me.lblPayMe.TabIndex = 8
        Me.lblPayMe.Text = "Current Paycheck"
        '
        'lblPromoteMe
        '
        Me.lblPromoteMe.AutoSize = True
        Me.lblPromoteMe.Location = New System.Drawing.Point(148, 110)
        Me.lblPromoteMe.Name = "lblPromoteMe"
        Me.lblPromoteMe.Size = New System.Drawing.Size(80, 13)
        Me.lblPromoteMe.TabIndex = 9
        Me.lblPromoteMe.Text = "Current Payrate"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.SandyBrown
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(423, 24)
        Me.MenuStrip1.TabIndex = 10
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.BackColor = System.Drawing.Color.SandyBrown
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.BackColor = System.Drawing.Color.SandyBrown
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'lblname
        '
        Me.lblname.AutoSize = True
        Me.lblname.Location = New System.Drawing.Point(262, 46)
        Me.lblname.Name = "lblname"
        Me.lblname.Size = New System.Drawing.Size(35, 13)
        Me.lblname.TabIndex = 11
        Me.lblname.Text = "Name"
        '
        'lblweight
        '
        Me.lblweight.AutoSize = True
        Me.lblweight.Location = New System.Drawing.Point(262, 62)
        Me.lblweight.Name = "lblweight"
        Me.lblweight.Size = New System.Drawing.Size(41, 13)
        Me.lblweight.TabIndex = 12
        Me.lblweight.Text = "Weight"
        '
        'lblpayrate
        '
        Me.lblpayrate.AutoSize = True
        Me.lblpayrate.Location = New System.Drawing.Point(262, 79)
        Me.lblpayrate.Name = "lblpayrate"
        Me.lblpayrate.Size = New System.Drawing.Size(48, 13)
        Me.lblpayrate.TabIndex = 13
        Me.lblpayrate.Text = "PayRate"
        '
        'lblpaycheck
        '
        Me.lblpaycheck.AutoSize = True
        Me.lblpaycheck.Location = New System.Drawing.Point(262, 96)
        Me.lblpaycheck.Name = "lblpaycheck"
        Me.lblpaycheck.Size = New System.Drawing.Size(56, 13)
        Me.lblpaycheck.TabIndex = 14
        Me.lblpaycheck.Text = "PayCheck"
        '
        'lblMedicalInsurance
        '
        Me.lblMedicalInsurance.AutoSize = True
        Me.lblMedicalInsurance.Location = New System.Drawing.Point(262, 112)
        Me.lblMedicalInsurance.Name = "lblMedicalInsurance"
        Me.lblMedicalInsurance.Size = New System.Drawing.Size(94, 13)
        Me.lblMedicalInsurance.TabIndex = 15
        Me.lblMedicalInsurance.Text = "Medical Insurance"
        '
        'lblDentalInsurance
        '
        Me.lblDentalInsurance.AutoSize = True
        Me.lblDentalInsurance.Location = New System.Drawing.Point(262, 140)
        Me.lblDentalInsurance.Name = "lblDentalInsurance"
        Me.lblDentalInsurance.Size = New System.Drawing.Size(88, 13)
        Me.lblDentalInsurance.TabIndex = 16
        Me.lblDentalInsurance.Text = "Dental Insurance"
        '
        'lblVisionInsurance
        '
        Me.lblVisionInsurance.AutoSize = True
        Me.lblVisionInsurance.Location = New System.Drawing.Point(262, 126)
        Me.lblVisionInsurance.Name = "lblVisionInsurance"
        Me.lblVisionInsurance.Size = New System.Drawing.Size(85, 13)
        Me.lblVisionInsurance.TabIndex = 17
        Me.lblVisionInsurance.Text = "Vision Insurance"
        '
        'BackEnd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Bisque
        Me.ClientSize = New System.Drawing.Size(423, 177)
        Me.Controls.Add(Me.lblVisionInsurance)
        Me.Controls.Add(Me.lblDentalInsurance)
        Me.Controls.Add(Me.lblMedicalInsurance)
        Me.Controls.Add(Me.lblpaycheck)
        Me.Controls.Add(Me.lblpayrate)
        Me.Controls.Add(Me.lblweight)
        Me.Controls.Add(Me.lblname)
        Me.Controls.Add(Me.lblPromoteMe)
        Me.Controls.Add(Me.lblPayMe)
        Me.Controls.Add(Me.lblExercise)
        Me.Controls.Add(Me.lblEat)
        Me.Controls.Add(Me.btnEat)
        Me.Controls.Add(Me.btnPayMe)
        Me.Controls.Add(Me.btnPromoteMe)
        Me.Controls.Add(Me.btnExercise)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "BackEnd"
        Me.Text = "Back End"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnExercise As Button
    Friend WithEvents btnPromoteMe As Button
    Friend WithEvents btnPayMe As Button
    Friend WithEvents btnEat As Button
    Friend WithEvents lblEat As Label
    Friend WithEvents lblExercise As Label
    Friend WithEvents lblPayMe As Label
    Friend WithEvents lblPromoteMe As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblname As Label
    Friend WithEvents lblweight As Label
    Friend WithEvents lblpayrate As Label
    Friend WithEvents lblpaycheck As Label
    Friend WithEvents lblMedicalInsurance As Label
    Friend WithEvents lblDentalInsurance As Label
    Friend WithEvents lblVisionInsurance As Label
End Class
