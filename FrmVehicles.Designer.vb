<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmVehicles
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmVehicles))
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.EditVehiclePanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtEditVehicleYear = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtEditVehicleColor = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtEditVehicleModel = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtEditVehicleMake = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtEditOwnerFullName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtEditVehiclePlateNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEditSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblEditCus = New System.Windows.Forms.Label()
        Me.ViewVehiclesPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtViewVehicleYear = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtViewVehicleColor = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtViewVehicleModel = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtViewVehicleMake = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtViewVehicleOwnerFullName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtViewVehiclePlateNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEditVehicle = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.VehicleSearchList = New System.Windows.Forms.ListBox()
        Me.txtCustomerAndVehicleSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblViewVehicles = New System.Windows.Forms.Label()
        Me.AddVehiclePanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.lblVehicleYear = New System.Windows.Forms.Label()
        Me.txtVehicleYear = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblVehicleColor = New System.Windows.Forms.Label()
        Me.txtVehicleColor = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblVehicleModel = New System.Windows.Forms.Label()
        Me.txtVehicleModel = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblVehicleMake = New System.Windows.Forms.Label()
        Me.txtVehicleMake = New Guna.UI2.WinForms.Guna2TextBox()
        Me.CustomerVehicleSearchList = New System.Windows.Forms.ListBox()
        Me.txtCustomerSearchForVehicle = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblAddCusFullName = New System.Windows.Forms.Label()
        Me.txtAddCusFullName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblVehiclePlateNumber = New System.Windows.Forms.Label()
        Me.txtVehiclePlateNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSaveNewCus = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblAddVehicle = New System.Windows.Forms.Label()
        Me.btnAddNewVehicle = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnViewVehicles = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.TopPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.EditVehiclePanel.SuspendLayout()
        Me.ViewVehiclesPanel.SuspendLayout()
        Me.AddVehiclePanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'TopPanel
        '
        Me.TopPanel.Controls.Add(Me.Label13)
        Me.TopPanel.Controls.Add(Me.btnExit)
        Me.TopPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.TopPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TopPanel.Location = New System.Drawing.Point(0, 0)
        Me.TopPanel.Name = "TopPanel"
        Me.TopPanel.Size = New System.Drawing.Size(819, 24)
        Me.TopPanel.TabIndex = 2
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(3, 6)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(49, 15)
        Me.Label13.TabIndex = 41
        Me.Label13.Text = "Vehicles"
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
        Me.btnExit.Location = New System.Drawing.Point(787, 0)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Size = New System.Drawing.Size(34, 21)
        Me.btnExit.TabIndex = 0
        Me.btnExit.UseTransparentBackground = True
        '
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.EditVehiclePanel)
        Me.MainPanel.Controls.Add(Me.ViewVehiclesPanel)
        Me.MainPanel.Controls.Add(Me.AddVehiclePanel)
        Me.MainPanel.Controls.Add(Me.btnAddNewVehicle)
        Me.MainPanel.Controls.Add(Me.btnViewVehicles)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 24)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(819, 544)
        Me.MainPanel.TabIndex = 3
        '
        'EditVehiclePanel
        '
        Me.EditVehiclePanel.BackColor = System.Drawing.Color.Transparent
        Me.EditVehiclePanel.Controls.Add(Me.Label7)
        Me.EditVehiclePanel.Controls.Add(Me.txtEditVehicleYear)
        Me.EditVehiclePanel.Controls.Add(Me.Label8)
        Me.EditVehiclePanel.Controls.Add(Me.txtEditVehicleColor)
        Me.EditVehiclePanel.Controls.Add(Me.Label9)
        Me.EditVehiclePanel.Controls.Add(Me.txtEditVehicleModel)
        Me.EditVehiclePanel.Controls.Add(Me.Label10)
        Me.EditVehiclePanel.Controls.Add(Me.txtEditVehicleMake)
        Me.EditVehiclePanel.Controls.Add(Me.Label11)
        Me.EditVehiclePanel.Controls.Add(Me.txtEditOwnerFullName)
        Me.EditVehiclePanel.Controls.Add(Me.Label12)
        Me.EditVehiclePanel.Controls.Add(Me.txtEditVehiclePlateNumber)
        Me.EditVehiclePanel.Controls.Add(Me.btnEditSave)
        Me.EditVehiclePanel.Controls.Add(Me.lblEditCus)
        Me.EditVehiclePanel.FillColor = System.Drawing.Color.White
        Me.EditVehiclePanel.Location = New System.Drawing.Point(12, 91)
        Me.EditVehiclePanel.Name = "EditVehiclePanel"
        Me.EditVehiclePanel.Radius = 15
        Me.EditVehiclePanel.ShadowColor = System.Drawing.Color.Black
        Me.EditVehiclePanel.Size = New System.Drawing.Size(793, 431)
        Me.EditVehiclePanel.TabIndex = 26
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(442, 257)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(81, 19)
        Me.Label7.TabIndex = 57
        Me.Label7.Text = "Vehicle Year"
        '
        'txtEditVehicleYear
        '
        Me.txtEditVehicleYear.Animated = True
        Me.txtEditVehicleYear.BackColor = System.Drawing.Color.Transparent
        Me.txtEditVehicleYear.BorderColor = System.Drawing.Color.Silver
        Me.txtEditVehicleYear.BorderRadius = 8
        Me.txtEditVehicleYear.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditVehicleYear.DefaultText = ""
        Me.txtEditVehicleYear.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditVehicleYear.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditVehicleYear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleYear.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleYear.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditVehicleYear.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleYear.Location = New System.Drawing.Point(435, 270)
        Me.txtEditVehicleYear.Name = "txtEditVehicleYear"
        Me.txtEditVehicleYear.PlaceholderText = ""
        Me.txtEditVehicleYear.SelectedText = ""
        Me.txtEditVehicleYear.Size = New System.Drawing.Size(265, 36)
        Me.txtEditVehicleYear.TabIndex = 56
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(99, 257)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(88, 19)
        Me.Label8.TabIndex = 55
        Me.Label8.Text = "Vehicle Color"
        '
        'txtEditVehicleColor
        '
        Me.txtEditVehicleColor.Animated = True
        Me.txtEditVehicleColor.BackColor = System.Drawing.Color.Transparent
        Me.txtEditVehicleColor.BorderColor = System.Drawing.Color.Silver
        Me.txtEditVehicleColor.BorderRadius = 8
        Me.txtEditVehicleColor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditVehicleColor.DefaultText = ""
        Me.txtEditVehicleColor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditVehicleColor.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditVehicleColor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleColor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleColor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleColor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditVehicleColor.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleColor.Location = New System.Drawing.Point(92, 270)
        Me.txtEditVehicleColor.Name = "txtEditVehicleColor"
        Me.txtEditVehicleColor.PlaceholderText = ""
        Me.txtEditVehicleColor.SelectedText = ""
        Me.txtEditVehicleColor.Size = New System.Drawing.Size(265, 36)
        Me.txtEditVehicleColor.TabIndex = 54
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(442, 190)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(94, 19)
        Me.Label9.TabIndex = 53
        Me.Label9.Text = "Vehicle Model"
        '
        'txtEditVehicleModel
        '
        Me.txtEditVehicleModel.Animated = True
        Me.txtEditVehicleModel.BackColor = System.Drawing.Color.Transparent
        Me.txtEditVehicleModel.BorderColor = System.Drawing.Color.Silver
        Me.txtEditVehicleModel.BorderRadius = 8
        Me.txtEditVehicleModel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditVehicleModel.DefaultText = ""
        Me.txtEditVehicleModel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditVehicleModel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditVehicleModel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleModel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleModel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleModel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditVehicleModel.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleModel.Location = New System.Drawing.Point(435, 203)
        Me.txtEditVehicleModel.Name = "txtEditVehicleModel"
        Me.txtEditVehicleModel.PlaceholderText = ""
        Me.txtEditVehicleModel.SelectedText = ""
        Me.txtEditVehicleModel.Size = New System.Drawing.Size(265, 36)
        Me.txtEditVehicleModel.TabIndex = 52
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(442, 125)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(89, 19)
        Me.Label10.TabIndex = 51
        Me.Label10.Text = "Vehicle Make"
        '
        'txtEditVehicleMake
        '
        Me.txtEditVehicleMake.Animated = True
        Me.txtEditVehicleMake.BackColor = System.Drawing.Color.Transparent
        Me.txtEditVehicleMake.BorderColor = System.Drawing.Color.Silver
        Me.txtEditVehicleMake.BorderRadius = 8
        Me.txtEditVehicleMake.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditVehicleMake.DefaultText = ""
        Me.txtEditVehicleMake.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditVehicleMake.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditVehicleMake.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleMake.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehicleMake.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleMake.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditVehicleMake.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehicleMake.Location = New System.Drawing.Point(435, 138)
        Me.txtEditVehicleMake.Name = "txtEditVehicleMake"
        Me.txtEditVehicleMake.PlaceholderText = ""
        Me.txtEditVehicleMake.SelectedText = ""
        Me.txtEditVehicleMake.Size = New System.Drawing.Size(265, 36)
        Me.txtEditVehicleMake.TabIndex = 50
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(99, 125)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(64, 19)
        Me.Label11.TabIndex = 49
        Me.Label11.Text = "Fullname"
        '
        'txtEditOwnerFullName
        '
        Me.txtEditOwnerFullName.Animated = True
        Me.txtEditOwnerFullName.BackColor = System.Drawing.Color.Transparent
        Me.txtEditOwnerFullName.BorderColor = System.Drawing.Color.Silver
        Me.txtEditOwnerFullName.BorderRadius = 8
        Me.txtEditOwnerFullName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditOwnerFullName.DefaultText = ""
        Me.txtEditOwnerFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditOwnerFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditOwnerFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditOwnerFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditOwnerFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditOwnerFullName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditOwnerFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditOwnerFullName.Location = New System.Drawing.Point(92, 138)
        Me.txtEditOwnerFullName.Name = "txtEditOwnerFullName"
        Me.txtEditOwnerFullName.PlaceholderText = ""
        Me.txtEditOwnerFullName.ReadOnly = True
        Me.txtEditOwnerFullName.SelectedText = ""
        Me.txtEditOwnerFullName.Size = New System.Drawing.Size(265, 36)
        Me.txtEditOwnerFullName.TabIndex = 48
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(99, 190)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(93, 19)
        Me.Label12.TabIndex = 47
        Me.Label12.Text = "Plate Number"
        '
        'txtEditVehiclePlateNumber
        '
        Me.txtEditVehiclePlateNumber.Animated = True
        Me.txtEditVehiclePlateNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtEditVehiclePlateNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtEditVehiclePlateNumber.BorderRadius = 8
        Me.txtEditVehiclePlateNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditVehiclePlateNumber.DefaultText = ""
        Me.txtEditVehiclePlateNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditVehiclePlateNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditVehiclePlateNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehiclePlateNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditVehiclePlateNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehiclePlateNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditVehiclePlateNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditVehiclePlateNumber.Location = New System.Drawing.Point(92, 203)
        Me.txtEditVehiclePlateNumber.Name = "txtEditVehiclePlateNumber"
        Me.txtEditVehiclePlateNumber.PlaceholderText = ""
        Me.txtEditVehiclePlateNumber.SelectedText = ""
        Me.txtEditVehiclePlateNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtEditVehiclePlateNumber.TabIndex = 46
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
        Me.btnEditSave.TabIndex = 2
        Me.btnEditSave.Text = "Save Edit"
        '
        'lblEditCus
        '
        Me.lblEditCus.AutoSize = True
        Me.lblEditCus.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblEditCus.Location = New System.Drawing.Point(21, 19)
        Me.lblEditCus.Name = "lblEditCus"
        Me.lblEditCus.Size = New System.Drawing.Size(135, 28)
        Me.lblEditCus.TabIndex = 0
        Me.lblEditCus.Text = "Edit Customer"
        '
        'ViewVehiclesPanel
        '
        Me.ViewVehiclesPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewVehiclesPanel.Controls.Add(Me.Label1)
        Me.ViewVehiclesPanel.Controls.Add(Me.txtViewVehicleYear)
        Me.ViewVehiclesPanel.Controls.Add(Me.Label2)
        Me.ViewVehiclesPanel.Controls.Add(Me.txtViewVehicleColor)
        Me.ViewVehiclesPanel.Controls.Add(Me.Label3)
        Me.ViewVehiclesPanel.Controls.Add(Me.txtViewVehicleModel)
        Me.ViewVehiclesPanel.Controls.Add(Me.Label4)
        Me.ViewVehiclesPanel.Controls.Add(Me.txtViewVehicleMake)
        Me.ViewVehiclesPanel.Controls.Add(Me.Label5)
        Me.ViewVehiclesPanel.Controls.Add(Me.txtViewVehicleOwnerFullName)
        Me.ViewVehiclesPanel.Controls.Add(Me.Label6)
        Me.ViewVehiclesPanel.Controls.Add(Me.txtViewVehiclePlateNumber)
        Me.ViewVehiclesPanel.Controls.Add(Me.btnEditVehicle)
        Me.ViewVehiclesPanel.Controls.Add(Me.VehicleSearchList)
        Me.ViewVehiclesPanel.Controls.Add(Me.txtCustomerAndVehicleSearch)
        Me.ViewVehiclesPanel.Controls.Add(Me.lblViewVehicles)
        Me.ViewVehiclesPanel.FillColor = System.Drawing.Color.White
        Me.ViewVehiclesPanel.Location = New System.Drawing.Point(12, 91)
        Me.ViewVehiclesPanel.Name = "ViewVehiclesPanel"
        Me.ViewVehiclesPanel.Radius = 15
        Me.ViewVehiclesPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewVehiclesPanel.Size = New System.Drawing.Size(793, 431)
        Me.ViewVehiclesPanel.TabIndex = 22
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(442, 257)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 19)
        Me.Label1.TabIndex = 45
        Me.Label1.Text = "Vehicle Year"
        '
        'txtViewVehicleYear
        '
        Me.txtViewVehicleYear.Animated = True
        Me.txtViewVehicleYear.BackColor = System.Drawing.Color.Transparent
        Me.txtViewVehicleYear.BorderColor = System.Drawing.Color.Silver
        Me.txtViewVehicleYear.BorderRadius = 8
        Me.txtViewVehicleYear.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewVehicleYear.DefaultText = ""
        Me.txtViewVehicleYear.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewVehicleYear.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewVehicleYear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleYear.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleYear.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewVehicleYear.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleYear.Location = New System.Drawing.Point(435, 270)
        Me.txtViewVehicleYear.Name = "txtViewVehicleYear"
        Me.txtViewVehicleYear.PlaceholderText = ""
        Me.txtViewVehicleYear.SelectedText = ""
        Me.txtViewVehicleYear.Size = New System.Drawing.Size(265, 36)
        Me.txtViewVehicleYear.TabIndex = 44
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(99, 257)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 19)
        Me.Label2.TabIndex = 43
        Me.Label2.Text = "Vehicle Color"
        '
        'txtViewVehicleColor
        '
        Me.txtViewVehicleColor.Animated = True
        Me.txtViewVehicleColor.BackColor = System.Drawing.Color.Transparent
        Me.txtViewVehicleColor.BorderColor = System.Drawing.Color.Silver
        Me.txtViewVehicleColor.BorderRadius = 8
        Me.txtViewVehicleColor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewVehicleColor.DefaultText = ""
        Me.txtViewVehicleColor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewVehicleColor.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewVehicleColor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleColor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleColor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleColor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewVehicleColor.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleColor.Location = New System.Drawing.Point(92, 270)
        Me.txtViewVehicleColor.Name = "txtViewVehicleColor"
        Me.txtViewVehicleColor.PlaceholderText = ""
        Me.txtViewVehicleColor.SelectedText = ""
        Me.txtViewVehicleColor.Size = New System.Drawing.Size(265, 36)
        Me.txtViewVehicleColor.TabIndex = 42
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(442, 190)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(94, 19)
        Me.Label3.TabIndex = 41
        Me.Label3.Text = "Vehicle Model"
        '
        'txtViewVehicleModel
        '
        Me.txtViewVehicleModel.Animated = True
        Me.txtViewVehicleModel.BackColor = System.Drawing.Color.Transparent
        Me.txtViewVehicleModel.BorderColor = System.Drawing.Color.Silver
        Me.txtViewVehicleModel.BorderRadius = 8
        Me.txtViewVehicleModel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewVehicleModel.DefaultText = ""
        Me.txtViewVehicleModel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewVehicleModel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewVehicleModel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleModel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleModel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleModel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewVehicleModel.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleModel.Location = New System.Drawing.Point(435, 203)
        Me.txtViewVehicleModel.Name = "txtViewVehicleModel"
        Me.txtViewVehicleModel.PlaceholderText = ""
        Me.txtViewVehicleModel.SelectedText = ""
        Me.txtViewVehicleModel.Size = New System.Drawing.Size(265, 36)
        Me.txtViewVehicleModel.TabIndex = 40
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(442, 125)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(89, 19)
        Me.Label4.TabIndex = 39
        Me.Label4.Text = "Vehicle Make"
        '
        'txtViewVehicleMake
        '
        Me.txtViewVehicleMake.Animated = True
        Me.txtViewVehicleMake.BackColor = System.Drawing.Color.Transparent
        Me.txtViewVehicleMake.BorderColor = System.Drawing.Color.Silver
        Me.txtViewVehicleMake.BorderRadius = 8
        Me.txtViewVehicleMake.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewVehicleMake.DefaultText = ""
        Me.txtViewVehicleMake.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewVehicleMake.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewVehicleMake.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleMake.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleMake.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleMake.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewVehicleMake.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleMake.Location = New System.Drawing.Point(435, 138)
        Me.txtViewVehicleMake.Name = "txtViewVehicleMake"
        Me.txtViewVehicleMake.PlaceholderText = ""
        Me.txtViewVehicleMake.SelectedText = ""
        Me.txtViewVehicleMake.Size = New System.Drawing.Size(265, 36)
        Me.txtViewVehicleMake.TabIndex = 38
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(99, 125)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(64, 19)
        Me.Label5.TabIndex = 37
        Me.Label5.Text = "Fullname"
        '
        'txtViewVehicleOwnerFullName
        '
        Me.txtViewVehicleOwnerFullName.Animated = True
        Me.txtViewVehicleOwnerFullName.BackColor = System.Drawing.Color.Transparent
        Me.txtViewVehicleOwnerFullName.BorderColor = System.Drawing.Color.Silver
        Me.txtViewVehicleOwnerFullName.BorderRadius = 8
        Me.txtViewVehicleOwnerFullName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewVehicleOwnerFullName.DefaultText = ""
        Me.txtViewVehicleOwnerFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewVehicleOwnerFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewVehicleOwnerFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleOwnerFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehicleOwnerFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleOwnerFullName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewVehicleOwnerFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehicleOwnerFullName.Location = New System.Drawing.Point(92, 138)
        Me.txtViewVehicleOwnerFullName.Name = "txtViewVehicleOwnerFullName"
        Me.txtViewVehicleOwnerFullName.PlaceholderText = ""
        Me.txtViewVehicleOwnerFullName.ReadOnly = True
        Me.txtViewVehicleOwnerFullName.SelectedText = ""
        Me.txtViewVehicleOwnerFullName.Size = New System.Drawing.Size(265, 36)
        Me.txtViewVehicleOwnerFullName.TabIndex = 36
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(99, 190)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(93, 19)
        Me.Label6.TabIndex = 35
        Me.Label6.Text = "Plate Number"
        '
        'txtViewVehiclePlateNumber
        '
        Me.txtViewVehiclePlateNumber.Animated = True
        Me.txtViewVehiclePlateNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtViewVehiclePlateNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtViewVehiclePlateNumber.BorderRadius = 8
        Me.txtViewVehiclePlateNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewVehiclePlateNumber.DefaultText = ""
        Me.txtViewVehiclePlateNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewVehiclePlateNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewVehiclePlateNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehiclePlateNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewVehiclePlateNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehiclePlateNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewVehiclePlateNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewVehiclePlateNumber.Location = New System.Drawing.Point(92, 203)
        Me.txtViewVehiclePlateNumber.Name = "txtViewVehiclePlateNumber"
        Me.txtViewVehiclePlateNumber.PlaceholderText = ""
        Me.txtViewVehiclePlateNumber.SelectedText = ""
        Me.txtViewVehiclePlateNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtViewVehiclePlateNumber.TabIndex = 34
        '
        'btnEditVehicle
        '
        Me.btnEditVehicle.BackColor = System.Drawing.Color.Transparent
        Me.btnEditVehicle.BorderRadius = 10
        Me.btnEditVehicle.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditVehicle.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditVehicle.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditVehicle.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditVehicle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditVehicle.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditVehicle.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditVehicle.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditVehicle.ForeColor = System.Drawing.Color.White
        Me.btnEditVehicle.Location = New System.Drawing.Point(311, 345)
        Me.btnEditVehicle.Name = "btnEditVehicle"
        Me.btnEditVehicle.Size = New System.Drawing.Size(176, 42)
        Me.btnEditVehicle.TabIndex = 20
        Me.btnEditVehicle.Text = "Edit"
        '
        'VehicleSearchList
        '
        Me.VehicleSearchList.FormattingEnabled = True
        Me.VehicleSearchList.Location = New System.Drawing.Point(187, 55)
        Me.VehicleSearchList.Name = "VehicleSearchList"
        Me.VehicleSearchList.Size = New System.Drawing.Size(421, 43)
        Me.VehicleSearchList.TabIndex = 17
        '
        'txtCustomerAndVehicleSearch
        '
        Me.txtCustomerAndVehicleSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtCustomerAndVehicleSearch.Animated = True
        Me.txtCustomerAndVehicleSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtCustomerAndVehicleSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtCustomerAndVehicleSearch.BorderRadius = 15
        Me.txtCustomerAndVehicleSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCustomerAndVehicleSearch.DefaultText = ""
        Me.txtCustomerAndVehicleSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCustomerAndVehicleSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCustomerAndVehicleSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerAndVehicleSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerAndVehicleSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerAndVehicleSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtCustomerAndVehicleSearch.ForeColor = System.Drawing.Color.Black
        Me.txtCustomerAndVehicleSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerAndVehicleSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtCustomerAndVehicleSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtCustomerAndVehicleSearch.Location = New System.Drawing.Point(173, 19)
        Me.txtCustomerAndVehicleSearch.Name = "txtCustomerAndVehicleSearch"
        Me.txtCustomerAndVehicleSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtCustomerAndVehicleSearch.PlaceholderText = "Search"
        Me.txtCustomerAndVehicleSearch.SelectedText = ""
        Me.txtCustomerAndVehicleSearch.Size = New System.Drawing.Size(448, 34)
        Me.txtCustomerAndVehicleSearch.TabIndex = 1
        '
        'lblViewVehicles
        '
        Me.lblViewVehicles.AutoSize = True
        Me.lblViewVehicles.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblViewVehicles.Location = New System.Drawing.Point(21, 19)
        Me.lblViewVehicles.Name = "lblViewVehicles"
        Me.lblViewVehicles.Size = New System.Drawing.Size(150, 28)
        Me.lblViewVehicles.TabIndex = 0
        Me.lblViewVehicles.Text = "View Customers"
        '
        'AddVehiclePanel
        '
        Me.AddVehiclePanel.BackColor = System.Drawing.Color.Transparent
        Me.AddVehiclePanel.Controls.Add(Me.lblVehicleYear)
        Me.AddVehiclePanel.Controls.Add(Me.txtVehicleYear)
        Me.AddVehiclePanel.Controls.Add(Me.lblVehicleColor)
        Me.AddVehiclePanel.Controls.Add(Me.txtVehicleColor)
        Me.AddVehiclePanel.Controls.Add(Me.lblVehicleModel)
        Me.AddVehiclePanel.Controls.Add(Me.txtVehicleModel)
        Me.AddVehiclePanel.Controls.Add(Me.lblVehicleMake)
        Me.AddVehiclePanel.Controls.Add(Me.txtVehicleMake)
        Me.AddVehiclePanel.Controls.Add(Me.CustomerVehicleSearchList)
        Me.AddVehiclePanel.Controls.Add(Me.txtCustomerSearchForVehicle)
        Me.AddVehiclePanel.Controls.Add(Me.lblAddCusFullName)
        Me.AddVehiclePanel.Controls.Add(Me.txtAddCusFullName)
        Me.AddVehiclePanel.Controls.Add(Me.lblVehiclePlateNumber)
        Me.AddVehiclePanel.Controls.Add(Me.txtVehiclePlateNumber)
        Me.AddVehiclePanel.Controls.Add(Me.btnSaveNewCus)
        Me.AddVehiclePanel.Controls.Add(Me.lblAddVehicle)
        Me.AddVehiclePanel.FillColor = System.Drawing.Color.White
        Me.AddVehiclePanel.Location = New System.Drawing.Point(12, 91)
        Me.AddVehiclePanel.Name = "AddVehiclePanel"
        Me.AddVehiclePanel.Radius = 15
        Me.AddVehiclePanel.ShadowColor = System.Drawing.Color.Black
        Me.AddVehiclePanel.Size = New System.Drawing.Size(793, 431)
        Me.AddVehiclePanel.TabIndex = 25
        '
        'lblVehicleYear
        '
        Me.lblVehicleYear.AutoSize = True
        Me.lblVehicleYear.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleYear.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehicleYear.ForeColor = System.Drawing.Color.Black
        Me.lblVehicleYear.Location = New System.Drawing.Point(438, 249)
        Me.lblVehicleYear.Name = "lblVehicleYear"
        Me.lblVehicleYear.Size = New System.Drawing.Size(81, 19)
        Me.lblVehicleYear.TabIndex = 33
        Me.lblVehicleYear.Text = "Vehicle Year"
        '
        'txtVehicleYear
        '
        Me.txtVehicleYear.Animated = True
        Me.txtVehicleYear.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleYear.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleYear.BorderRadius = 8
        Me.txtVehicleYear.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleYear.DefaultText = ""
        Me.txtVehicleYear.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleYear.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleYear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleYear.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleYear.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleYear.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleYear.Location = New System.Drawing.Point(431, 262)
        Me.txtVehicleYear.Name = "txtVehicleYear"
        Me.txtVehicleYear.PlaceholderText = ""
        Me.txtVehicleYear.SelectedText = ""
        Me.txtVehicleYear.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleYear.TabIndex = 32
        '
        'lblVehicleColor
        '
        Me.lblVehicleColor.AutoSize = True
        Me.lblVehicleColor.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleColor.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehicleColor.ForeColor = System.Drawing.Color.Black
        Me.lblVehicleColor.Location = New System.Drawing.Point(95, 249)
        Me.lblVehicleColor.Name = "lblVehicleColor"
        Me.lblVehicleColor.Size = New System.Drawing.Size(88, 19)
        Me.lblVehicleColor.TabIndex = 31
        Me.lblVehicleColor.Text = "Vehicle Color"
        '
        'txtVehicleColor
        '
        Me.txtVehicleColor.Animated = True
        Me.txtVehicleColor.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleColor.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleColor.BorderRadius = 8
        Me.txtVehicleColor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleColor.DefaultText = ""
        Me.txtVehicleColor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleColor.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleColor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleColor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleColor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleColor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleColor.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleColor.Location = New System.Drawing.Point(88, 262)
        Me.txtVehicleColor.Name = "txtVehicleColor"
        Me.txtVehicleColor.PlaceholderText = ""
        Me.txtVehicleColor.SelectedText = ""
        Me.txtVehicleColor.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleColor.TabIndex = 30
        '
        'lblVehicleModel
        '
        Me.lblVehicleModel.AutoSize = True
        Me.lblVehicleModel.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleModel.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehicleModel.ForeColor = System.Drawing.Color.Black
        Me.lblVehicleModel.Location = New System.Drawing.Point(438, 182)
        Me.lblVehicleModel.Name = "lblVehicleModel"
        Me.lblVehicleModel.Size = New System.Drawing.Size(94, 19)
        Me.lblVehicleModel.TabIndex = 29
        Me.lblVehicleModel.Text = "Vehicle Model"
        '
        'txtVehicleModel
        '
        Me.txtVehicleModel.Animated = True
        Me.txtVehicleModel.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleModel.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleModel.BorderRadius = 8
        Me.txtVehicleModel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleModel.DefaultText = ""
        Me.txtVehicleModel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleModel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleModel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleModel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleModel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleModel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleModel.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleModel.Location = New System.Drawing.Point(431, 195)
        Me.txtVehicleModel.Name = "txtVehicleModel"
        Me.txtVehicleModel.PlaceholderText = ""
        Me.txtVehicleModel.SelectedText = ""
        Me.txtVehicleModel.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleModel.TabIndex = 28
        '
        'lblVehicleMake
        '
        Me.lblVehicleMake.AutoSize = True
        Me.lblVehicleMake.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleMake.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehicleMake.ForeColor = System.Drawing.Color.Black
        Me.lblVehicleMake.Location = New System.Drawing.Point(438, 117)
        Me.lblVehicleMake.Name = "lblVehicleMake"
        Me.lblVehicleMake.Size = New System.Drawing.Size(89, 19)
        Me.lblVehicleMake.TabIndex = 27
        Me.lblVehicleMake.Text = "Vehicle Make"
        '
        'txtVehicleMake
        '
        Me.txtVehicleMake.Animated = True
        Me.txtVehicleMake.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleMake.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleMake.BorderRadius = 8
        Me.txtVehicleMake.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleMake.DefaultText = ""
        Me.txtVehicleMake.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleMake.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleMake.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleMake.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleMake.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleMake.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleMake.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleMake.Location = New System.Drawing.Point(431, 130)
        Me.txtVehicleMake.Name = "txtVehicleMake"
        Me.txtVehicleMake.PlaceholderText = ""
        Me.txtVehicleMake.SelectedText = ""
        Me.txtVehicleMake.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleMake.TabIndex = 26
        '
        'CustomerVehicleSearchList
        '
        Me.CustomerVehicleSearchList.FormattingEnabled = True
        Me.CustomerVehicleSearchList.Location = New System.Drawing.Point(200, 55)
        Me.CustomerVehicleSearchList.Name = "CustomerVehicleSearchList"
        Me.CustomerVehicleSearchList.Size = New System.Drawing.Size(421, 30)
        Me.CustomerVehicleSearchList.TabIndex = 25
        '
        'txtCustomerSearchForVehicle
        '
        Me.txtCustomerSearchForVehicle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtCustomerSearchForVehicle.Animated = True
        Me.txtCustomerSearchForVehicle.BackColor = System.Drawing.Color.Transparent
        Me.txtCustomerSearchForVehicle.BorderColor = System.Drawing.Color.Silver
        Me.txtCustomerSearchForVehicle.BorderRadius = 15
        Me.txtCustomerSearchForVehicle.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCustomerSearchForVehicle.DefaultText = ""
        Me.txtCustomerSearchForVehicle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCustomerSearchForVehicle.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCustomerSearchForVehicle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerSearchForVehicle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerSearchForVehicle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerSearchForVehicle.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtCustomerSearchForVehicle.ForeColor = System.Drawing.Color.Black
        Me.txtCustomerSearchForVehicle.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerSearchForVehicle.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtCustomerSearchForVehicle.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtCustomerSearchForVehicle.Location = New System.Drawing.Point(186, 19)
        Me.txtCustomerSearchForVehicle.Name = "txtCustomerSearchForVehicle"
        Me.txtCustomerSearchForVehicle.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtCustomerSearchForVehicle.PlaceholderText = "Search"
        Me.txtCustomerSearchForVehicle.SelectedText = ""
        Me.txtCustomerSearchForVehicle.Size = New System.Drawing.Size(448, 34)
        Me.txtCustomerSearchForVehicle.TabIndex = 24
        '
        'lblAddCusFullName
        '
        Me.lblAddCusFullName.AutoSize = True
        Me.lblAddCusFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblAddCusFullName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAddCusFullName.ForeColor = System.Drawing.Color.Black
        Me.lblAddCusFullName.Location = New System.Drawing.Point(95, 117)
        Me.lblAddCusFullName.Name = "lblAddCusFullName"
        Me.lblAddCusFullName.Size = New System.Drawing.Size(64, 19)
        Me.lblAddCusFullName.TabIndex = 23
        Me.lblAddCusFullName.Text = "Fullname"
        '
        'txtAddCusFullName
        '
        Me.txtAddCusFullName.Animated = True
        Me.txtAddCusFullName.BackColor = System.Drawing.Color.Transparent
        Me.txtAddCusFullName.BorderColor = System.Drawing.Color.Silver
        Me.txtAddCusFullName.BorderRadius = 8
        Me.txtAddCusFullName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddCusFullName.DefaultText = ""
        Me.txtAddCusFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddCusFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddCusFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddCusFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddCusFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddCusFullName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddCusFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddCusFullName.Location = New System.Drawing.Point(88, 130)
        Me.txtAddCusFullName.Name = "txtAddCusFullName"
        Me.txtAddCusFullName.PlaceholderText = ""
        Me.txtAddCusFullName.ReadOnly = True
        Me.txtAddCusFullName.SelectedText = ""
        Me.txtAddCusFullName.Size = New System.Drawing.Size(265, 36)
        Me.txtAddCusFullName.TabIndex = 22
        '
        'lblVehiclePlateNumber
        '
        Me.lblVehiclePlateNumber.AutoSize = True
        Me.lblVehiclePlateNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblVehiclePlateNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehiclePlateNumber.ForeColor = System.Drawing.Color.Black
        Me.lblVehiclePlateNumber.Location = New System.Drawing.Point(95, 182)
        Me.lblVehiclePlateNumber.Name = "lblVehiclePlateNumber"
        Me.lblVehiclePlateNumber.Size = New System.Drawing.Size(93, 19)
        Me.lblVehiclePlateNumber.TabIndex = 21
        Me.lblVehiclePlateNumber.Text = "Plate Number"
        '
        'txtVehiclePlateNumber
        '
        Me.txtVehiclePlateNumber.Animated = True
        Me.txtVehiclePlateNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtVehiclePlateNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtVehiclePlateNumber.BorderRadius = 8
        Me.txtVehiclePlateNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehiclePlateNumber.DefaultText = ""
        Me.txtVehiclePlateNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehiclePlateNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehiclePlateNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehiclePlateNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehiclePlateNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehiclePlateNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehiclePlateNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehiclePlateNumber.Location = New System.Drawing.Point(88, 195)
        Me.txtVehiclePlateNumber.Name = "txtVehiclePlateNumber"
        Me.txtVehiclePlateNumber.PlaceholderText = ""
        Me.txtVehiclePlateNumber.SelectedText = ""
        Me.txtVehiclePlateNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtVehiclePlateNumber.TabIndex = 20
        '
        'btnSaveNewCus
        '
        Me.btnSaveNewCus.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveNewCus.BorderRadius = 10
        Me.btnSaveNewCus.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewCus.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewCus.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewCus.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewCus.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveNewCus.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveNewCus.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveNewCus.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveNewCus.ForeColor = System.Drawing.Color.White
        Me.btnSaveNewCus.Location = New System.Drawing.Point(310, 345)
        Me.btnSaveNewCus.Name = "btnSaveNewCus"
        Me.btnSaveNewCus.Size = New System.Drawing.Size(176, 42)
        Me.btnSaveNewCus.TabIndex = 19
        Me.btnSaveNewCus.Text = "Save"
        '
        'lblAddVehicle
        '
        Me.lblAddVehicle.AutoSize = True
        Me.lblAddVehicle.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblAddVehicle.Location = New System.Drawing.Point(21, 19)
        Me.lblAddVehicle.Name = "lblAddVehicle"
        Me.lblAddVehicle.Size = New System.Drawing.Size(159, 28)
        Me.lblAddVehicle.TabIndex = 0
        Me.lblAddVehicle.Text = "Add New Vehicle"
        '
        'btnAddNewVehicle
        '
        Me.btnAddNewVehicle.BackColor = System.Drawing.Color.Transparent
        Me.btnAddNewVehicle.BorderRadius = 10
        Me.btnAddNewVehicle.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewVehicle.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewVehicle.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewVehicle.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewVehicle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddNewVehicle.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddNewVehicle.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddNewVehicle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewVehicle.ForeColor = System.Drawing.Color.White
        Me.btnAddNewVehicle.Location = New System.Drawing.Point(401, 17)
        Me.btnAddNewVehicle.Name = "btnAddNewVehicle"
        Me.btnAddNewVehicle.Size = New System.Drawing.Size(224, 51)
        Me.btnAddNewVehicle.TabIndex = 24
        Me.btnAddNewVehicle.Text = "New Vehicle"
        '
        'btnViewVehicles
        '
        Me.btnViewVehicles.BackColor = System.Drawing.Color.Transparent
        Me.btnViewVehicles.BorderRadius = 10
        Me.btnViewVehicles.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewVehicles.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewVehicles.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewVehicles.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewVehicles.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewVehicles.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewVehicles.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewVehicles.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewVehicles.ForeColor = System.Drawing.Color.White
        Me.btnViewVehicles.Location = New System.Drawing.Point(171, 17)
        Me.btnViewVehicles.Name = "btnViewVehicles"
        Me.btnViewVehicles.Size = New System.Drawing.Size(224, 51)
        Me.btnViewVehicles.TabIndex = 23
        Me.btnViewVehicles.Text = "View Vehicles"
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
        'FrmVehicles
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(819, 568)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.TopPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmVehicles"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "7"
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.EditVehiclePanel.ResumeLayout(False)
        Me.EditVehiclePanel.PerformLayout()
        Me.ViewVehiclesPanel.ResumeLayout(False)
        Me.ViewVehiclesPanel.PerformLayout()
        Me.AddVehiclePanel.ResumeLayout(False)
        Me.AddVehiclePanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents EditVehiclePanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblEditCus As Label
    Friend WithEvents AddVehiclePanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblAddCusFullName As Label
    Friend WithEvents txtAddCusFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehiclePlateNumber As Label
    Friend WithEvents txtVehiclePlateNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSaveNewCus As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblAddVehicle As Label
    Friend WithEvents ViewVehiclesPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditVehicle As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents VehicleSearchList As ListBox
    Friend WithEvents txtCustomerAndVehicleSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblViewVehicles As Label
    Friend WithEvents btnAddNewVehicle As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewVehicles As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents CustomerVehicleSearchList As ListBox
    Friend WithEvents txtCustomerSearchForVehicle As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehicleMake As Label
    Friend WithEvents txtVehicleMake As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehicleModel As Label
    Friend WithEvents txtVehicleModel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehicleYear As Label
    Friend WithEvents txtVehicleYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehicleColor As Label
    Friend WithEvents txtVehicleColor As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtViewVehicleYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtViewVehicleColor As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtViewVehicleModel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtViewVehicleMake As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtViewVehicleOwnerFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtViewVehiclePlateNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtEditVehicleYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtEditVehicleColor As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtEditVehicleModel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtEditVehicleMake As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtEditOwnerFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtEditVehiclePlateNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
End Class
