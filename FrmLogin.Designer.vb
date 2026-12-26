<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLogin))
        Me.PBackground = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.Guna2PictureBox2 = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.btnExit = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.PLogin = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.picShowPassword = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtUsername = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnLogin = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.chkRememberMe = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.PBackground.SuspendLayout()
        CType(Me.Guna2PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnExit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PLogin.SuspendLayout()
        CType(Me.picShowPassword, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PBackground
        '
        Me.PBackground.BorderThickness = 1
        Me.PBackground.Controls.Add(Me.Guna2PictureBox2)
        Me.PBackground.Controls.Add(Me.btnExit)
        Me.PBackground.Controls.Add(Me.PLogin)
        Me.PBackground.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PBackground.FillColor = System.Drawing.Color.Teal
        Me.PBackground.FillColor4 = System.Drawing.Color.DarkViolet
        Me.PBackground.Location = New System.Drawing.Point(0, 0)
        Me.PBackground.Name = "PBackground"
        Me.PBackground.Size = New System.Drawing.Size(1028, 580)
        Me.PBackground.TabIndex = 0
        '
        'Guna2PictureBox2
        '
        Me.Guna2PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2PictureBox2.Image = Global.VbFinalProject.My.Resources.Resources.GarageFlowLogo
        Me.Guna2PictureBox2.ImageRotate = 0!
        Me.Guna2PictureBox2.Location = New System.Drawing.Point(21, 116)
        Me.Guna2PictureBox2.Name = "Guna2PictureBox2"
        Me.Guna2PictureBox2.Size = New System.Drawing.Size(491, 337)
        Me.Guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Guna2PictureBox2.TabIndex = 10
        Me.Guna2PictureBox2.TabStop = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.Transparent
        Me.btnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExit.Image = Global.VbFinalProject.My.Resources.Resources.redcircle
        Me.btnExit.ImageRotate = 0!
        Me.btnExit.Location = New System.Drawing.Point(1003, 3)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(22, 20)
        Me.btnExit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btnExit.TabIndex = 9
        Me.btnExit.TabStop = False
        '
        'PLogin
        '
        Me.PLogin.BackColor = System.Drawing.Color.Transparent
        Me.PLogin.BorderRadius = 25
        Me.PLogin.Controls.Add(Me.picShowPassword)
        Me.PLogin.Controls.Add(Me.Guna2HtmlLabel3)
        Me.PLogin.Controls.Add(Me.Guna2HtmlLabel2)
        Me.PLogin.Controls.Add(Me.Guna2HtmlLabel1)
        Me.PLogin.Controls.Add(Me.txtUsername)
        Me.PLogin.Controls.Add(Me.txtPassword)
        Me.PLogin.Controls.Add(Me.btnLogin)
        Me.PLogin.Controls.Add(Me.chkRememberMe)
        Me.PLogin.FillColor = System.Drawing.Color.Transparent
        Me.PLogin.FillColor2 = System.Drawing.Color.Transparent
        Me.PLogin.Location = New System.Drawing.Point(535, 116)
        Me.PLogin.Name = "PLogin"
        Me.PLogin.ShadowDecoration.BorderRadius = 25
        Me.PLogin.ShadowDecoration.Color = System.Drawing.Color.Transparent
        Me.PLogin.ShadowDecoration.Enabled = True
        Me.PLogin.Size = New System.Drawing.Size(399, 351)
        Me.PLogin.TabIndex = 5
        Me.PLogin.UseTransparentBackground = True
        '
        'picShowPassword
        '
        Me.picShowPassword.BackColor = System.Drawing.Color.White
        Me.picShowPassword.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picShowPassword.Image = Global.VbFinalProject.My.Resources.Resources.eyeclosed
        Me.picShowPassword.ImageRotate = 0!
        Me.picShowPassword.Location = New System.Drawing.Point(297, 193)
        Me.picShowPassword.Name = "picShowPassword"
        Me.picShowPassword.Size = New System.Drawing.Size(34, 27)
        Me.picShowPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picShowPassword.TabIndex = 8
        Me.picShowPassword.TabStop = False
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(64, 166)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(53, 17)
        Me.Guna2HtmlLabel3.TabIndex = 7
        Me.Guna2HtmlLabel3.Text = "Password"
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(64, 102)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(56, 17)
        Me.Guna2HtmlLabel2.TabIndex = 6
        Me.Guna2HtmlLabel2.Text = "Username"
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI", 27.75!)
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(77, 38)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(241, 52)
        Me.Guna2HtmlLabel1.TabIndex = 5
        Me.Guna2HtmlLabel1.Text = "Welcome Back"
        '
        'txtUsername
        '
        Me.txtUsername.BorderColor = System.Drawing.Color.Teal
        Me.txtUsername.BorderRadius = 10
        Me.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtUsername.DefaultText = ""
        Me.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtUsername.ForeColor = System.Drawing.Color.Black
        Me.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtUsername.IconLeft = Global.VbFinalProject.My.Resources.Resources.userimg
        Me.txtUsername.Location = New System.Drawing.Point(64, 121)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PlaceholderText = "Username"
        Me.txtUsername.SelectedText = ""
        Me.txtUsername.ShadowDecoration.BorderRadius = 15
        Me.txtUsername.Size = New System.Drawing.Size(271, 43)
        Me.txtUsername.TabIndex = 0
        '
        'txtPassword
        '
        Me.txtPassword.BorderColor = System.Drawing.Color.Teal
        Me.txtPassword.BorderRadius = 10
        Me.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPassword.DefaultText = ""
        Me.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPassword.ForeColor = System.Drawing.Color.Black
        Me.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPassword.IconLeft = Global.VbFinalProject.My.Resources.Resources.padlock
        Me.txtPassword.Location = New System.Drawing.Point(64, 185)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PlaceholderText = "Password"
        Me.txtPassword.SelectedText = ""
        Me.txtPassword.Size = New System.Drawing.Size(271, 43)
        Me.txtPassword.TabIndex = 1
        '
        'btnLogin
        '
        Me.btnLogin.Animated = True
        Me.btnLogin.BackColor = System.Drawing.Color.Transparent
        Me.btnLogin.BorderRadius = 5
        Me.btnLogin.BorderStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnLogin.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnLogin.FillColor = System.Drawing.Color.Teal
        Me.btnLogin.FillColor2 = System.Drawing.Color.Indigo
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.Location = New System.Drawing.Point(64, 260)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New System.Drawing.Size(267, 45)
        Me.btnLogin.TabIndex = 3
        Me.btnLogin.Text = "Login"
        '
        'chkRememberMe
        '
        Me.chkRememberMe.AutoSize = True
        Me.chkRememberMe.BackColor = System.Drawing.Color.Transparent
        Me.chkRememberMe.CheckedState.BorderColor = System.Drawing.Color.Teal
        Me.chkRememberMe.CheckedState.BorderRadius = 0
        Me.chkRememberMe.CheckedState.BorderThickness = 0
        Me.chkRememberMe.CheckedState.FillColor = System.Drawing.Color.Teal
        Me.chkRememberMe.CheckMarkColor = System.Drawing.Color.GhostWhite
        Me.chkRememberMe.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!)
        Me.chkRememberMe.Location = New System.Drawing.Point(64, 234)
        Me.chkRememberMe.Name = "chkRememberMe"
        Me.chkRememberMe.Size = New System.Drawing.Size(116, 20)
        Me.chkRememberMe.TabIndex = 2
        Me.chkRememberMe.Text = "Remember Me"
        Me.chkRememberMe.UncheckedState.BorderColor = System.Drawing.Color.White
        Me.chkRememberMe.UncheckedState.BorderRadius = 0
        Me.chkRememberMe.UncheckedState.BorderThickness = 0
        Me.chkRememberMe.UncheckedState.FillColor = System.Drawing.Color.White
        Me.chkRememberMe.UseVisualStyleBackColor = False
        '
        'FrmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1028, 580)
        Me.Controls.Add(Me.PBackground)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login"
        Me.PBackground.ResumeLayout(False)
        CType(Me.Guna2PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnExit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PLogin.ResumeLayout(False)
        Me.PLogin.PerformLayout()
        CType(Me.picShowPassword, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PBackground As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents txtPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents chkRememberMe As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents txtUsername As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnLogin As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents PLogin As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents picShowPassword As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents Guna2PictureBox2 As Guna.UI2.WinForms.Guna2PictureBox
End Class
