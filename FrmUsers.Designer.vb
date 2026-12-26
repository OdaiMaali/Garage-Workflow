<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUsers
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUsers))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.ViewUsersPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnDeleteUser = New Guna.UI2.WinForms.Guna2Button()
        Me.btnEditUser = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.UserSearchListBox = New System.Windows.Forms.ListBox()
        Me.picShowPassword = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblFullname = New System.Windows.Forms.Label()
        Me.txtFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtUserSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblViewUsers = New System.Windows.Forms.Label()
        Me.AddUserPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.ChooseRoleDropDown = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnSaveNewUser = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblConfirmPassword = New System.Windows.Forms.Label()
        Me.txtNewConfirmPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblNewPassword = New System.Windows.Forms.Label()
        Me.txtNewPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblNewFUllName = New System.Windows.Forms.Label()
        Me.txtNewFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblNewUsername = New System.Windows.Forms.Label()
        Me.txtNewUsername = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblAddUser = New System.Windows.Forms.Label()
        Me.EditUserPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.RoleEdit = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnEditSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lbleditconfirmpassword = New System.Windows.Forms.Label()
        Me.txtEditConfirmPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lbleditPassword = New System.Windows.Forms.Label()
        Me.txtEditPassword = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lbleditFullname = New System.Windows.Forms.Label()
        Me.txtEditFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lbleditusername = New System.Windows.Forms.Label()
        Me.txtEditUsername = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEditUser = New System.Windows.Forms.Label()
        Me.btnAddNewUser = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnViewUsers = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.MainPanel.SuspendLayout()
        Me.ViewUsersPanel.SuspendLayout()
        CType(Me.picShowPassword, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.AddUserPanel.SuspendLayout()
        Me.EditUserPanel.SuspendLayout()
        Me.TopPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.AddUserPanel)
        Me.MainPanel.Controls.Add(Me.ViewUsersPanel)
        Me.MainPanel.Controls.Add(Me.EditUserPanel)
        Me.MainPanel.Controls.Add(Me.btnAddNewUser)
        Me.MainPanel.Controls.Add(Me.btnViewUsers)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 0)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1276, 571)
        Me.MainPanel.TabIndex = 6
        '
        'ViewUsersPanel
        '
        Me.ViewUsersPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewUsersPanel.Controls.Add(Me.btnDeleteUser)
        Me.ViewUsersPanel.Controls.Add(Me.btnEditUser)
        Me.ViewUsersPanel.Controls.Add(Me.UserSearchListBox)
        Me.ViewUsersPanel.Controls.Add(Me.picShowPassword)
        Me.ViewUsersPanel.Controls.Add(Me.lblPassword)
        Me.ViewUsersPanel.Controls.Add(Me.txtPassword)
        Me.ViewUsersPanel.Controls.Add(Me.lblFullname)
        Me.ViewUsersPanel.Controls.Add(Me.txtFullname)
        Me.ViewUsersPanel.Controls.Add(Me.lblUsername)
        Me.ViewUsersPanel.Controls.Add(Me.txtUsername)
        Me.ViewUsersPanel.Controls.Add(Me.txtUserSearch)
        Me.ViewUsersPanel.Controls.Add(Me.lblViewUsers)
        Me.ViewUsersPanel.FillColor = System.Drawing.Color.White
        Me.ViewUsersPanel.Location = New System.Drawing.Point(392, 70)
        Me.ViewUsersPanel.Name = "ViewUsersPanel"
        Me.ViewUsersPanel.Radius = 15
        Me.ViewUsersPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewUsersPanel.Size = New System.Drawing.Size(793, 431)
        Me.ViewUsersPanel.TabIndex = 0
        Me.ViewUsersPanel.Visible = False
        '
        'btnDeleteUser
        '
        Me.btnDeleteUser.Animated = True
        Me.btnDeleteUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDeleteUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDeleteUser.FillColor = System.Drawing.Color.Transparent
        Me.btnDeleteUser.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnDeleteUser.ForeColor = System.Drawing.Color.White
        Me.btnDeleteUser.Image = Global.VbFinalProject.My.Resources.Resources.bin
        Me.btnDeleteUser.Location = New System.Drawing.Point(749, 16)
        Me.btnDeleteUser.Name = "btnDeleteUser"
        Me.btnDeleteUser.Size = New System.Drawing.Size(26, 31)
        Me.btnDeleteUser.TabIndex = 21
        Me.btnDeleteUser.UseTransparentBackground = True
        '
        'btnEditUser
        '
        Me.btnEditUser.BackColor = System.Drawing.Color.Transparent
        Me.btnEditUser.BorderRadius = 10
        Me.btnEditUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditUser.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditUser.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditUser.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditUser.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditUser.ForeColor = System.Drawing.Color.White
        Me.btnEditUser.Location = New System.Drawing.Point(325, 353)
        Me.btnEditUser.Name = "btnEditUser"
        Me.btnEditUser.Size = New System.Drawing.Size(176, 42)
        Me.btnEditUser.TabIndex = 20
        Me.btnEditUser.Text = "Edit"
        '
        'UserSearchListBox
        '
        Me.UserSearchListBox.FormattingEnabled = True
        Me.UserSearchListBox.Location = New System.Drawing.Point(202, 55)
        Me.UserSearchListBox.Name = "UserSearchListBox"
        Me.UserSearchListBox.Size = New System.Drawing.Size(421, 69)
        Me.UserSearchListBox.TabIndex = 17
        '
        'picShowPassword
        '
        Me.picShowPassword.BackColor = System.Drawing.Color.White
        Me.picShowPassword.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picShowPassword.Image = Global.VbFinalProject.My.Resources.Resources.eyeclosed
        Me.picShowPassword.ImageRotate = 0!
        Me.picShowPassword.Location = New System.Drawing.Point(496, 282)
        Me.picShowPassword.Name = "picShowPassword"
        Me.picShowPassword.Size = New System.Drawing.Size(34, 27)
        Me.picShowPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picShowPassword.TabIndex = 16
        Me.picShowPassword.TabStop = False
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.BackColor = System.Drawing.Color.Transparent
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPassword.ForeColor = System.Drawing.Color.Black
        Me.lblPassword.Location = New System.Drawing.Point(276, 264)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(67, 19)
        Me.lblPassword.TabIndex = 15
        Me.lblPassword.Text = "Password"
        '
        'txtPassword
        '
        Me.txtPassword.Animated = True
        Me.txtPassword.BackColor = System.Drawing.Color.Transparent
        Me.txtPassword.BorderColor = System.Drawing.Color.Silver
        Me.txtPassword.BorderRadius = 8
        Me.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPassword.DefaultText = ""
        Me.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPassword.Location = New System.Drawing.Point(269, 277)
        Me.txtPassword.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PlaceholderText = ""
        Me.txtPassword.ReadOnly = True
        Me.txtPassword.SelectedText = ""
        Me.txtPassword.Size = New System.Drawing.Size(265, 36)
        Me.txtPassword.TabIndex = 14
        '
        'lblFullname
        '
        Me.lblFullname.AutoSize = True
        Me.lblFullname.BackColor = System.Drawing.Color.Transparent
        Me.lblFullname.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblFullname.ForeColor = System.Drawing.Color.Black
        Me.lblFullname.Location = New System.Drawing.Point(276, 203)
        Me.lblFullname.Name = "lblFullname"
        Me.lblFullname.Size = New System.Drawing.Size(64, 19)
        Me.lblFullname.TabIndex = 13
        Me.lblFullname.Text = "Fullname"
        '
        'txtFullname
        '
        Me.txtFullname.Animated = True
        Me.txtFullname.BackColor = System.Drawing.Color.Transparent
        Me.txtFullname.BorderColor = System.Drawing.Color.Silver
        Me.txtFullname.BorderRadius = 8
        Me.txtFullname.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFullname.DefaultText = ""
        Me.txtFullname.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFullname.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFullname.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullname.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullname.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullname.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFullname.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullname.Location = New System.Drawing.Point(269, 215)
        Me.txtFullname.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtFullname.Name = "txtFullname"
        Me.txtFullname.PlaceholderText = ""
        Me.txtFullname.ReadOnly = True
        Me.txtFullname.SelectedText = ""
        Me.txtFullname.Size = New System.Drawing.Size(265, 36)
        Me.txtFullname.TabIndex = 12
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.BackColor = System.Drawing.Color.Transparent
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblUsername.ForeColor = System.Drawing.Color.Black
        Me.lblUsername.Location = New System.Drawing.Point(276, 140)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(71, 19)
        Me.lblUsername.TabIndex = 11
        Me.lblUsername.Text = "Username"
        '
        'txtUsername
        '
        Me.txtUsername.Animated = True
        Me.txtUsername.BackColor = System.Drawing.Color.Transparent
        Me.txtUsername.BorderColor = System.Drawing.Color.Silver
        Me.txtUsername.BorderRadius = 8
        Me.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtUsername.DefaultText = ""
        Me.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtUsername.Location = New System.Drawing.Point(269, 152)
        Me.txtUsername.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.PlaceholderText = ""
        Me.txtUsername.ReadOnly = True
        Me.txtUsername.SelectedText = ""
        Me.txtUsername.Size = New System.Drawing.Size(265, 36)
        Me.txtUsername.TabIndex = 10
        '
        'txtUserSearch
        '
        Me.txtUserSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtUserSearch.Animated = True
        Me.txtUserSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtUserSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtUserSearch.BorderRadius = 15
        Me.txtUserSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtUserSearch.DefaultText = ""
        Me.txtUserSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtUserSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtUserSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUserSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtUserSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtUserSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtUserSearch.ForeColor = System.Drawing.Color.Black
        Me.txtUserSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtUserSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtUserSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtUserSearch.Location = New System.Drawing.Point(188, 19)
        Me.txtUserSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtUserSearch.Name = "txtUserSearch"
        Me.txtUserSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtUserSearch.PlaceholderText = "Search"
        Me.txtUserSearch.SelectedText = ""
        Me.txtUserSearch.Size = New System.Drawing.Size(448, 34)
        Me.txtUserSearch.TabIndex = 1
        '
        'lblViewUsers
        '
        Me.lblViewUsers.AutoSize = True
        Me.lblViewUsers.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblViewUsers.Location = New System.Drawing.Point(21, 19)
        Me.lblViewUsers.Name = "lblViewUsers"
        Me.lblViewUsers.Size = New System.Drawing.Size(105, 28)
        Me.lblViewUsers.TabIndex = 0
        Me.lblViewUsers.Text = "View Users"
        '
        'AddUserPanel
        '
        Me.AddUserPanel.BackColor = System.Drawing.Color.Transparent
        Me.AddUserPanel.Controls.Add(Me.ChooseRoleDropDown)
        Me.AddUserPanel.Controls.Add(Me.btnSaveNewUser)
        Me.AddUserPanel.Controls.Add(Me.lblConfirmPassword)
        Me.AddUserPanel.Controls.Add(Me.txtNewConfirmPassword)
        Me.AddUserPanel.Controls.Add(Me.lblNewPassword)
        Me.AddUserPanel.Controls.Add(Me.txtNewPassword)
        Me.AddUserPanel.Controls.Add(Me.lblNewFUllName)
        Me.AddUserPanel.Controls.Add(Me.txtNewFullname)
        Me.AddUserPanel.Controls.Add(Me.lblNewUsername)
        Me.AddUserPanel.Controls.Add(Me.txtNewUsername)
        Me.AddUserPanel.Controls.Add(Me.lblAddUser)
        Me.AddUserPanel.FillColor = System.Drawing.Color.White
        Me.AddUserPanel.Location = New System.Drawing.Point(392, 70)
        Me.AddUserPanel.Name = "AddUserPanel"
        Me.AddUserPanel.Radius = 15
        Me.AddUserPanel.ShadowColor = System.Drawing.Color.Black
        Me.AddUserPanel.Size = New System.Drawing.Size(793, 431)
        Me.AddUserPanel.TabIndex = 3
        '
        'ChooseRoleDropDown
        '
        Me.ChooseRoleDropDown.BackColor = System.Drawing.Color.Transparent
        Me.ChooseRoleDropDown.BorderRadius = 10
        Me.ChooseRoleDropDown.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ChooseRoleDropDown.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ChooseRoleDropDown.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ChooseRoleDropDown.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ChooseRoleDropDown.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ChooseRoleDropDown.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.ChooseRoleDropDown.ItemHeight = 30
        Me.ChooseRoleDropDown.Location = New System.Drawing.Point(269, 260)
        Me.ChooseRoleDropDown.Name = "ChooseRoleDropDown"
        Me.ChooseRoleDropDown.Size = New System.Drawing.Size(261, 36)
        Me.ChooseRoleDropDown.TabIndex = 20
        '
        'btnSaveNewUser
        '
        Me.btnSaveNewUser.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveNewUser.BorderRadius = 10
        Me.btnSaveNewUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewUser.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveNewUser.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveNewUser.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveNewUser.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveNewUser.ForeColor = System.Drawing.Color.White
        Me.btnSaveNewUser.Location = New System.Drawing.Point(310, 345)
        Me.btnSaveNewUser.Name = "btnSaveNewUser"
        Me.btnSaveNewUser.Size = New System.Drawing.Size(176, 42)
        Me.btnSaveNewUser.TabIndex = 19
        Me.btnSaveNewUser.Text = "Save"
        '
        'lblConfirmPassword
        '
        Me.lblConfirmPassword.AutoSize = True
        Me.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent
        Me.lblConfirmPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblConfirmPassword.ForeColor = System.Drawing.Color.Black
        Me.lblConfirmPassword.Location = New System.Drawing.Point(434, 187)
        Me.lblConfirmPassword.Name = "lblConfirmPassword"
        Me.lblConfirmPassword.Size = New System.Drawing.Size(120, 19)
        Me.lblConfirmPassword.TabIndex = 18
        Me.lblConfirmPassword.Text = "Confirm Password"
        '
        'txtNewConfirmPassword
        '
        Me.txtNewConfirmPassword.Animated = True
        Me.txtNewConfirmPassword.BackColor = System.Drawing.Color.Transparent
        Me.txtNewConfirmPassword.BorderColor = System.Drawing.Color.Silver
        Me.txtNewConfirmPassword.BorderRadius = 8
        Me.txtNewConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewConfirmPassword.DefaultText = ""
        Me.txtNewConfirmPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewConfirmPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewConfirmPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewConfirmPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewConfirmPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewConfirmPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtNewConfirmPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewConfirmPassword.Location = New System.Drawing.Point(427, 199)
        Me.txtNewConfirmPassword.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtNewConfirmPassword.Name = "txtNewConfirmPassword"
        Me.txtNewConfirmPassword.PlaceholderText = ""
        Me.txtNewConfirmPassword.SelectedText = ""
        Me.txtNewConfirmPassword.Size = New System.Drawing.Size(265, 36)
        Me.txtNewConfirmPassword.TabIndex = 17
        '
        'lblNewPassword
        '
        Me.lblNewPassword.AutoSize = True
        Me.lblNewPassword.BackColor = System.Drawing.Color.Transparent
        Me.lblNewPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNewPassword.ForeColor = System.Drawing.Color.Black
        Me.lblNewPassword.Location = New System.Drawing.Point(434, 121)
        Me.lblNewPassword.Name = "lblNewPassword"
        Me.lblNewPassword.Size = New System.Drawing.Size(67, 19)
        Me.lblNewPassword.TabIndex = 15
        Me.lblNewPassword.Text = "Password"
        '
        'txtNewPassword
        '
        Me.txtNewPassword.Animated = True
        Me.txtNewPassword.BackColor = System.Drawing.Color.Transparent
        Me.txtNewPassword.BorderColor = System.Drawing.Color.Silver
        Me.txtNewPassword.BorderRadius = 8
        Me.txtNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewPassword.DefaultText = ""
        Me.txtNewPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtNewPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewPassword.Location = New System.Drawing.Point(427, 133)
        Me.txtNewPassword.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtNewPassword.Name = "txtNewPassword"
        Me.txtNewPassword.PlaceholderText = ""
        Me.txtNewPassword.SelectedText = ""
        Me.txtNewPassword.Size = New System.Drawing.Size(265, 36)
        Me.txtNewPassword.TabIndex = 14
        '
        'lblNewFUllName
        '
        Me.lblNewFUllName.AutoSize = True
        Me.lblNewFUllName.BackColor = System.Drawing.Color.Transparent
        Me.lblNewFUllName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNewFUllName.ForeColor = System.Drawing.Color.Black
        Me.lblNewFUllName.Location = New System.Drawing.Point(106, 183)
        Me.lblNewFUllName.Name = "lblNewFUllName"
        Me.lblNewFUllName.Size = New System.Drawing.Size(64, 19)
        Me.lblNewFUllName.TabIndex = 13
        Me.lblNewFUllName.Text = "Fullname"
        '
        'txtNewFullname
        '
        Me.txtNewFullname.Animated = True
        Me.txtNewFullname.BackColor = System.Drawing.Color.Transparent
        Me.txtNewFullname.BorderColor = System.Drawing.Color.Silver
        Me.txtNewFullname.BorderRadius = 8
        Me.txtNewFullname.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewFullname.DefaultText = ""
        Me.txtNewFullname.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewFullname.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewFullname.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewFullname.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewFullname.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewFullname.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtNewFullname.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewFullname.Location = New System.Drawing.Point(99, 196)
        Me.txtNewFullname.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtNewFullname.Name = "txtNewFullname"
        Me.txtNewFullname.PlaceholderText = ""
        Me.txtNewFullname.SelectedText = ""
        Me.txtNewFullname.Size = New System.Drawing.Size(265, 36)
        Me.txtNewFullname.TabIndex = 12
        '
        'lblNewUsername
        '
        Me.lblNewUsername.AutoSize = True
        Me.lblNewUsername.BackColor = System.Drawing.Color.Transparent
        Me.lblNewUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNewUsername.ForeColor = System.Drawing.Color.Black
        Me.lblNewUsername.Location = New System.Drawing.Point(106, 119)
        Me.lblNewUsername.Name = "lblNewUsername"
        Me.lblNewUsername.Size = New System.Drawing.Size(71, 19)
        Me.lblNewUsername.TabIndex = 11
        Me.lblNewUsername.Text = "Username"
        '
        'txtNewUsername
        '
        Me.txtNewUsername.Animated = True
        Me.txtNewUsername.BackColor = System.Drawing.Color.Transparent
        Me.txtNewUsername.BorderColor = System.Drawing.Color.Silver
        Me.txtNewUsername.BorderRadius = 8
        Me.txtNewUsername.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewUsername.DefaultText = ""
        Me.txtNewUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtNewUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewUsername.Location = New System.Drawing.Point(99, 133)
        Me.txtNewUsername.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtNewUsername.Name = "txtNewUsername"
        Me.txtNewUsername.PlaceholderText = ""
        Me.txtNewUsername.SelectedText = ""
        Me.txtNewUsername.Size = New System.Drawing.Size(265, 36)
        Me.txtNewUsername.TabIndex = 10
        '
        'lblAddUser
        '
        Me.lblAddUser.AutoSize = True
        Me.lblAddUser.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblAddUser.Location = New System.Drawing.Point(21, 19)
        Me.lblAddUser.Name = "lblAddUser"
        Me.lblAddUser.Size = New System.Drawing.Size(137, 28)
        Me.lblAddUser.TabIndex = 0
        Me.lblAddUser.Text = "Add New User"
        '
        'EditUserPanel
        '
        Me.EditUserPanel.BackColor = System.Drawing.Color.Transparent
        Me.EditUserPanel.Controls.Add(Me.RoleEdit)
        Me.EditUserPanel.Controls.Add(Me.btnEditSave)
        Me.EditUserPanel.Controls.Add(Me.lbleditconfirmpassword)
        Me.EditUserPanel.Controls.Add(Me.txtEditConfirmPassword)
        Me.EditUserPanel.Controls.Add(Me.lbleditPassword)
        Me.EditUserPanel.Controls.Add(Me.txtEditPassword)
        Me.EditUserPanel.Controls.Add(Me.lbleditFullname)
        Me.EditUserPanel.Controls.Add(Me.txtEditFullname)
        Me.EditUserPanel.Controls.Add(Me.lbleditusername)
        Me.EditUserPanel.Controls.Add(Me.txtEditUsername)
        Me.EditUserPanel.Controls.Add(Me.lblEditUser)
        Me.EditUserPanel.FillColor = System.Drawing.Color.White
        Me.EditUserPanel.Location = New System.Drawing.Point(392, 70)
        Me.EditUserPanel.Name = "EditUserPanel"
        Me.EditUserPanel.Radius = 15
        Me.EditUserPanel.ShadowColor = System.Drawing.Color.Black
        Me.EditUserPanel.Size = New System.Drawing.Size(793, 431)
        Me.EditUserPanel.TabIndex = 21
        '
        'RoleEdit
        '
        Me.RoleEdit.BackColor = System.Drawing.Color.Transparent
        Me.RoleEdit.BorderRadius = 10
        Me.RoleEdit.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.RoleEdit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.RoleEdit.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RoleEdit.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.RoleEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.RoleEdit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.RoleEdit.ItemHeight = 30
        Me.RoleEdit.Location = New System.Drawing.Point(269, 260)
        Me.RoleEdit.Name = "RoleEdit"
        Me.RoleEdit.Size = New System.Drawing.Size(261, 36)
        Me.RoleEdit.TabIndex = 20
        '
        'btnEditSave
        '
        Me.btnEditSave.BackColor = System.Drawing.Color.Transparent
        Me.btnEditSave.BorderRadius = 10
        Me.btnEditSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditSave.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditSave.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditSave.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditSave.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditSave.ForeColor = System.Drawing.Color.White
        Me.btnEditSave.Location = New System.Drawing.Point(310, 345)
        Me.btnEditSave.Name = "btnEditSave"
        Me.btnEditSave.Size = New System.Drawing.Size(176, 42)
        Me.btnEditSave.TabIndex = 19
        Me.btnEditSave.Text = "Save Edit"
        '
        'lbleditconfirmpassword
        '
        Me.lbleditconfirmpassword.AutoSize = True
        Me.lbleditconfirmpassword.BackColor = System.Drawing.Color.Transparent
        Me.lbleditconfirmpassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lbleditconfirmpassword.ForeColor = System.Drawing.Color.Black
        Me.lbleditconfirmpassword.Location = New System.Drawing.Point(434, 186)
        Me.lbleditconfirmpassword.Name = "lbleditconfirmpassword"
        Me.lbleditconfirmpassword.Size = New System.Drawing.Size(120, 19)
        Me.lbleditconfirmpassword.TabIndex = 18
        Me.lbleditconfirmpassword.Text = "Confirm Password"
        '
        'txtEditConfirmPassword
        '
        Me.txtEditConfirmPassword.Animated = True
        Me.txtEditConfirmPassword.BackColor = System.Drawing.Color.Transparent
        Me.txtEditConfirmPassword.BorderColor = System.Drawing.Color.Silver
        Me.txtEditConfirmPassword.BorderRadius = 8
        Me.txtEditConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditConfirmPassword.DefaultText = ""
        Me.txtEditConfirmPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditConfirmPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditConfirmPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditConfirmPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditConfirmPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditConfirmPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditConfirmPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditConfirmPassword.Location = New System.Drawing.Point(427, 199)
        Me.txtEditConfirmPassword.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditConfirmPassword.Name = "txtEditConfirmPassword"
        Me.txtEditConfirmPassword.PlaceholderText = ""
        Me.txtEditConfirmPassword.SelectedText = ""
        Me.txtEditConfirmPassword.Size = New System.Drawing.Size(265, 36)
        Me.txtEditConfirmPassword.TabIndex = 17
        '
        'lbleditPassword
        '
        Me.lbleditPassword.AutoSize = True
        Me.lbleditPassword.BackColor = System.Drawing.Color.Transparent
        Me.lbleditPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lbleditPassword.ForeColor = System.Drawing.Color.Black
        Me.lbleditPassword.Location = New System.Drawing.Point(434, 120)
        Me.lbleditPassword.Name = "lbleditPassword"
        Me.lbleditPassword.Size = New System.Drawing.Size(67, 19)
        Me.lbleditPassword.TabIndex = 15
        Me.lbleditPassword.Text = "Password"
        '
        'txtEditPassword
        '
        Me.txtEditPassword.Animated = True
        Me.txtEditPassword.BackColor = System.Drawing.Color.Transparent
        Me.txtEditPassword.BorderColor = System.Drawing.Color.Silver
        Me.txtEditPassword.BorderRadius = 8
        Me.txtEditPassword.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditPassword.DefaultText = ""
        Me.txtEditPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPassword.Location = New System.Drawing.Point(427, 133)
        Me.txtEditPassword.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditPassword.Name = "txtEditPassword"
        Me.txtEditPassword.PlaceholderText = ""
        Me.txtEditPassword.SelectedText = ""
        Me.txtEditPassword.Size = New System.Drawing.Size(265, 36)
        Me.txtEditPassword.TabIndex = 14
        '
        'lbleditFullname
        '
        Me.lbleditFullname.AutoSize = True
        Me.lbleditFullname.BackColor = System.Drawing.Color.Transparent
        Me.lbleditFullname.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lbleditFullname.ForeColor = System.Drawing.Color.Black
        Me.lbleditFullname.Location = New System.Drawing.Point(106, 183)
        Me.lbleditFullname.Name = "lbleditFullname"
        Me.lbleditFullname.Size = New System.Drawing.Size(64, 19)
        Me.lbleditFullname.TabIndex = 13
        Me.lbleditFullname.Text = "Fullname"
        '
        'txtEditFullname
        '
        Me.txtEditFullname.Animated = True
        Me.txtEditFullname.BackColor = System.Drawing.Color.Transparent
        Me.txtEditFullname.BorderColor = System.Drawing.Color.Silver
        Me.txtEditFullname.BorderRadius = 8
        Me.txtEditFullname.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditFullname.DefaultText = ""
        Me.txtEditFullname.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditFullname.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditFullname.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditFullname.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditFullname.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditFullname.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditFullname.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditFullname.Location = New System.Drawing.Point(99, 196)
        Me.txtEditFullname.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditFullname.Name = "txtEditFullname"
        Me.txtEditFullname.PlaceholderText = ""
        Me.txtEditFullname.SelectedText = ""
        Me.txtEditFullname.Size = New System.Drawing.Size(265, 36)
        Me.txtEditFullname.TabIndex = 12
        '
        'lbleditusername
        '
        Me.lbleditusername.AutoSize = True
        Me.lbleditusername.BackColor = System.Drawing.Color.Transparent
        Me.lbleditusername.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lbleditusername.ForeColor = System.Drawing.Color.Black
        Me.lbleditusername.Location = New System.Drawing.Point(106, 120)
        Me.lbleditusername.Name = "lbleditusername"
        Me.lbleditusername.Size = New System.Drawing.Size(71, 19)
        Me.lbleditusername.TabIndex = 11
        Me.lbleditusername.Text = "Username"
        '
        'txtEditUsername
        '
        Me.txtEditUsername.Animated = True
        Me.txtEditUsername.BackColor = System.Drawing.Color.Transparent
        Me.txtEditUsername.BorderColor = System.Drawing.Color.Silver
        Me.txtEditUsername.BorderRadius = 8
        Me.txtEditUsername.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditUsername.DefaultText = ""
        Me.txtEditUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditUsername.Location = New System.Drawing.Point(99, 133)
        Me.txtEditUsername.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditUsername.Name = "txtEditUsername"
        Me.txtEditUsername.PlaceholderText = ""
        Me.txtEditUsername.SelectedText = ""
        Me.txtEditUsername.Size = New System.Drawing.Size(265, 36)
        Me.txtEditUsername.TabIndex = 10
        '
        'lblEditUser
        '
        Me.lblEditUser.AutoSize = True
        Me.lblEditUser.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblEditUser.Location = New System.Drawing.Point(21, 19)
        Me.lblEditUser.Name = "lblEditUser"
        Me.lblEditUser.Size = New System.Drawing.Size(90, 28)
        Me.lblEditUser.TabIndex = 0
        Me.lblEditUser.Text = "Edit User"
        '
        'btnAddNewUser
        '
        Me.btnAddNewUser.BackColor = System.Drawing.Color.Transparent
        Me.btnAddNewUser.BorderRadius = 10
        Me.btnAddNewUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewUser.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddNewUser.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddNewUser.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddNewUser.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewUser.ForeColor = System.Drawing.Color.White
        Me.btnAddNewUser.Location = New System.Drawing.Point(91, 284)
        Me.btnAddNewUser.Name = "btnAddNewUser"
        Me.btnAddNewUser.Size = New System.Drawing.Size(224, 94)
        Me.btnAddNewUser.TabIndex = 2
        Me.btnAddNewUser.Text = "New User"
        '
        'btnViewUsers
        '
        Me.btnViewUsers.BackColor = System.Drawing.Color.Transparent
        Me.btnViewUsers.BorderRadius = 10
        Me.btnViewUsers.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewUsers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewUsers.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewUsers.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewUsers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewUsers.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewUsers.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewUsers.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewUsers.ForeColor = System.Drawing.Color.White
        Me.btnViewUsers.Location = New System.Drawing.Point(91, 166)
        Me.btnViewUsers.Name = "btnViewUsers"
        Me.btnViewUsers.Size = New System.Drawing.Size(224, 94)
        Me.btnViewUsers.TabIndex = 1
        Me.btnViewUsers.Text = "View Users"
        '
        'TopPanel
        '
        Me.TopPanel.Controls.Add(Me.Label10)
        Me.TopPanel.Controls.Add(Me.btnExit)
        Me.TopPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.TopPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TopPanel.Location = New System.Drawing.Point(0, 0)
        Me.TopPanel.Name = "TopPanel"
        Me.TopPanel.Size = New System.Drawing.Size(1276, 24)
        Me.TopPanel.TabIndex = 4
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(3, 6)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(35, 15)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Users"
        '
        'btnExit
        '
        Me.btnExit.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExit.BackColor = System.Drawing.Color.Transparent
        Me.btnExit.CheckedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExit.HoverState.ImageSize = New System.Drawing.Size(15, 15)
        Me.btnExit.Image = Global.VbFinalProject.My.Resources.Resources.redcircle
        Me.btnExit.ImageOffset = New System.Drawing.Point(0, 0)
        Me.btnExit.ImageRotate = 0!
        Me.btnExit.ImageSize = New System.Drawing.Size(15, 15)
        Me.btnExit.Location = New System.Drawing.Point(1244, 0)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Size = New System.Drawing.Size(34, 21)
        Me.btnExit.TabIndex = 0
        Me.btnExit.UseTransparentBackground = True
        '
        'Guna2BorderlessForm1
        '
        Me.Guna2BorderlessForm1.ContainerControl = Me
        Me.Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2BorderlessForm1.TransparentWhileDrag = True
        '
        'Guna2DragControl1
        '
        Me.Guna2DragControl1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2DragControl1.TargetControl = Me.TopPanel
        Me.Guna2DragControl1.TransparentWhileDrag = False
        '
        'FrmUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1276, 571)
        Me.Controls.Add(Me.TopPanel)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmUsers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmUsers"
        Me.MainPanel.ResumeLayout(False)
        Me.ViewUsersPanel.ResumeLayout(False)
        Me.ViewUsersPanel.PerformLayout()
        CType(Me.picShowPassword, System.ComponentModel.ISupportInitialize).EndInit()
        Me.AddUserPanel.ResumeLayout(False)
        Me.AddUserPanel.PerformLayout()
        Me.EditUserPanel.ResumeLayout(False)
        Me.EditUserPanel.PerformLayout()
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents btnAddNewUser As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewUsers As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ViewUsersPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblViewUsers As Label
    Friend WithEvents txtUserSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents picShowPassword As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblFullname As Label
    Friend WithEvents txtFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents UserSearchListBox As ListBox
    Friend WithEvents btnEditUser As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents EditUserPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents RoleEdit As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnEditSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lbleditconfirmpassword As Label
    Friend WithEvents txtEditConfirmPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lbleditPassword As Label
    Friend WithEvents txtEditPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lbleditFullname As Label
    Friend WithEvents txtEditFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lbleditusername As Label
    Friend WithEvents txtEditUsername As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblEditUser As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents AddUserPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents ChooseRoleDropDown As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnSaveNewUser As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblConfirmPassword As Label
    Friend WithEvents txtNewConfirmPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblNewPassword As Label
    Friend WithEvents txtNewPassword As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblNewFUllName As Label
    Friend WithEvents txtNewFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblNewUsername As Label
    Friend WithEvents txtNewUsername As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblAddUser As Label
    Friend WithEvents btnDeleteUser As Guna.UI2.WinForms.Guna2Button
End Class
