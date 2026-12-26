<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCustomers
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCustomers))
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.EditCustomerPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnEditSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lbleditFullname = New System.Windows.Forms.Label()
        Me.txtEditFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEditPhoneNumber = New System.Windows.Forms.Label()
        Me.txtEditPhoneNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEditCus = New System.Windows.Forms.Label()
        Me.AddCustomerPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.lblAddCusFullName = New System.Windows.Forms.Label()
        Me.txtAddCusFullName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblAddCusPhoneNumber = New System.Windows.Forms.Label()
        Me.txtAddCusPhoneNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSaveNewCus = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblAddCus = New System.Windows.Forms.Label()
        Me.ViewCustomersPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnEditCustomer = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.CustomerSearchList = New System.Windows.Forms.ListBox()
        Me.lblFullname = New System.Windows.Forms.Label()
        Me.txtFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblPhoneNumber = New System.Windows.Forms.Label()
        Me.txtPhoneNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtCustomerSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblViewCustomers = New System.Windows.Forms.Label()
        Me.btnAddNewCustomer = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnViewCustomers = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TopPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.EditCustomerPanel.SuspendLayout()
        Me.AddCustomerPanel.SuspendLayout()
        Me.ViewCustomersPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'TopPanel
        '
        Me.TopPanel.Controls.Add(Me.Label10)
        Me.TopPanel.Controls.Add(Me.btnExit)
        Me.TopPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.TopPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TopPanel.Location = New System.Drawing.Point(0, 0)
        Me.TopPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.TopPanel.Name = "TopPanel"
        Me.TopPanel.Size = New System.Drawing.Size(1333, 30)
        Me.TopPanel.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(4, 7)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(78, 20)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Customers"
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
        Me.btnExit.Location = New System.Drawing.Point(1291, 0)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Size = New System.Drawing.Size(45, 26)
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
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.EditCustomerPanel)
        Me.MainPanel.Controls.Add(Me.AddCustomerPanel)
        Me.MainPanel.Controls.Add(Me.ViewCustomersPanel)
        Me.MainPanel.Controls.Add(Me.btnAddNewCustomer)
        Me.MainPanel.Controls.Add(Me.btnViewCustomers)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 30)
        Me.MainPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1333, 673)
        Me.MainPanel.TabIndex = 9
        '
        'EditCustomerPanel
        '
        Me.EditCustomerPanel.BackColor = System.Drawing.Color.Transparent
        Me.EditCustomerPanel.Controls.Add(Me.btnEditSave)
        Me.EditCustomerPanel.Controls.Add(Me.lbleditFullname)
        Me.EditCustomerPanel.Controls.Add(Me.txtEditFullname)
        Me.EditCustomerPanel.Controls.Add(Me.lblEditPhoneNumber)
        Me.EditCustomerPanel.Controls.Add(Me.txtEditPhoneNumber)
        Me.EditCustomerPanel.Controls.Add(Me.lblEditCus)
        Me.EditCustomerPanel.FillColor = System.Drawing.Color.White
        Me.EditCustomerPanel.Location = New System.Drawing.Point(119, 87)
        Me.EditCustomerPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.EditCustomerPanel.Name = "EditCustomerPanel"
        Me.EditCustomerPanel.Radius = 15
        Me.EditCustomerPanel.ShadowColor = System.Drawing.Color.Black
        Me.EditCustomerPanel.Size = New System.Drawing.Size(1057, 530)
        Me.EditCustomerPanel.TabIndex = 21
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
        Me.btnEditSave.Location = New System.Drawing.Point(413, 425)
        Me.btnEditSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEditSave.Name = "btnEditSave"
        Me.btnEditSave.Size = New System.Drawing.Size(235, 52)
        Me.btnEditSave.TabIndex = 2
        Me.btnEditSave.Text = "Save Edit"
        '
        'lbleditFullname
        '
        Me.lbleditFullname.AutoSize = True
        Me.lbleditFullname.BackColor = System.Drawing.Color.Transparent
        Me.lbleditFullname.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lbleditFullname.ForeColor = System.Drawing.Color.Black
        Me.lbleditFullname.Location = New System.Drawing.Point(363, 161)
        Me.lbleditFullname.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbleditFullname.Name = "lbleditFullname"
        Me.lbleditFullname.Size = New System.Drawing.Size(79, 23)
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
        Me.txtEditFullname.Location = New System.Drawing.Point(353, 187)
        Me.txtEditFullname.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtEditFullname.Name = "txtEditFullname"
        Me.txtEditFullname.PlaceholderText = ""
        Me.txtEditFullname.SelectedText = ""
        Me.txtEditFullname.Size = New System.Drawing.Size(353, 44)
        Me.txtEditFullname.TabIndex = 0
        '
        'lblEditPhoneNumber
        '
        Me.lblEditPhoneNumber.AutoSize = True
        Me.lblEditPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblEditPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblEditPhoneNumber.ForeColor = System.Drawing.Color.Black
        Me.lblEditPhoneNumber.Location = New System.Drawing.Point(363, 241)
        Me.lblEditPhoneNumber.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblEditPhoneNumber.Name = "lblEditPhoneNumber"
        Me.lblEditPhoneNumber.Size = New System.Drawing.Size(127, 23)
        Me.lblEditPhoneNumber.TabIndex = 11
        Me.lblEditPhoneNumber.Text = "Phone Number"
        '
        'txtEditPhoneNumber
        '
        Me.txtEditPhoneNumber.Animated = True
        Me.txtEditPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtEditPhoneNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtEditPhoneNumber.BorderRadius = 8
        Me.txtEditPhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditPhoneNumber.DefaultText = ""
        Me.txtEditPhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditPhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditPhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPhoneNumber.Location = New System.Drawing.Point(353, 268)
        Me.txtEditPhoneNumber.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtEditPhoneNumber.Name = "txtEditPhoneNumber"
        Me.txtEditPhoneNumber.PlaceholderText = ""
        Me.txtEditPhoneNumber.SelectedText = ""
        Me.txtEditPhoneNumber.Size = New System.Drawing.Size(353, 44)
        Me.txtEditPhoneNumber.TabIndex = 1
        '
        'lblEditCus
        '
        Me.lblEditCus.AutoSize = True
        Me.lblEditCus.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblEditCus.Location = New System.Drawing.Point(28, 23)
        Me.lblEditCus.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblEditCus.Name = "lblEditCus"
        Me.lblEditCus.Size = New System.Drawing.Size(171, 35)
        Me.lblEditCus.TabIndex = 0
        Me.lblEditCus.Text = "Edit Customer"
        '
        'AddCustomerPanel
        '
        Me.AddCustomerPanel.BackColor = System.Drawing.Color.Transparent
        Me.AddCustomerPanel.Controls.Add(Me.lblAddCusFullName)
        Me.AddCustomerPanel.Controls.Add(Me.txtAddCusFullName)
        Me.AddCustomerPanel.Controls.Add(Me.lblAddCusPhoneNumber)
        Me.AddCustomerPanel.Controls.Add(Me.txtAddCusPhoneNumber)
        Me.AddCustomerPanel.Controls.Add(Me.btnSaveNewCus)
        Me.AddCustomerPanel.Controls.Add(Me.lblAddCus)
        Me.AddCustomerPanel.FillColor = System.Drawing.Color.White
        Me.AddCustomerPanel.Location = New System.Drawing.Point(119, 87)
        Me.AddCustomerPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.AddCustomerPanel.Name = "AddCustomerPanel"
        Me.AddCustomerPanel.Radius = 15
        Me.AddCustomerPanel.ShadowColor = System.Drawing.Color.Black
        Me.AddCustomerPanel.Size = New System.Drawing.Size(1057, 530)
        Me.AddCustomerPanel.TabIndex = 3
        '
        'lblAddCusFullName
        '
        Me.lblAddCusFullName.AutoSize = True
        Me.lblAddCusFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblAddCusFullName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAddCusFullName.ForeColor = System.Drawing.Color.Black
        Me.lblAddCusFullName.Location = New System.Drawing.Point(356, 171)
        Me.lblAddCusFullName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAddCusFullName.Name = "lblAddCusFullName"
        Me.lblAddCusFullName.Size = New System.Drawing.Size(79, 23)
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
        Me.txtAddCusFullName.Location = New System.Drawing.Point(347, 187)
        Me.txtAddCusFullName.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtAddCusFullName.Name = "txtAddCusFullName"
        Me.txtAddCusFullName.PlaceholderText = ""
        Me.txtAddCusFullName.SelectedText = ""
        Me.txtAddCusFullName.Size = New System.Drawing.Size(353, 44)
        Me.txtAddCusFullName.TabIndex = 22
        '
        'lblAddCusPhoneNumber
        '
        Me.lblAddCusPhoneNumber.AutoSize = True
        Me.lblAddCusPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblAddCusPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAddCusPhoneNumber.ForeColor = System.Drawing.Color.Black
        Me.lblAddCusPhoneNumber.Location = New System.Drawing.Point(356, 251)
        Me.lblAddCusPhoneNumber.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAddCusPhoneNumber.Name = "lblAddCusPhoneNumber"
        Me.lblAddCusPhoneNumber.Size = New System.Drawing.Size(127, 23)
        Me.lblAddCusPhoneNumber.TabIndex = 21
        Me.lblAddCusPhoneNumber.Text = "Phone Number"
        '
        'txtAddCusPhoneNumber
        '
        Me.txtAddCusPhoneNumber.Animated = True
        Me.txtAddCusPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtAddCusPhoneNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtAddCusPhoneNumber.BorderRadius = 8
        Me.txtAddCusPhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddCusPhoneNumber.DefaultText = ""
        Me.txtAddCusPhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddCusPhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddCusPhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddCusPhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddCusPhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddCusPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddCusPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddCusPhoneNumber.Location = New System.Drawing.Point(347, 267)
        Me.txtAddCusPhoneNumber.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtAddCusPhoneNumber.Name = "txtAddCusPhoneNumber"
        Me.txtAddCusPhoneNumber.PlaceholderText = ""
        Me.txtAddCusPhoneNumber.SelectedText = ""
        Me.txtAddCusPhoneNumber.Size = New System.Drawing.Size(353, 44)
        Me.txtAddCusPhoneNumber.TabIndex = 20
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
        Me.btnSaveNewCus.Location = New System.Drawing.Point(413, 366)
        Me.btnSaveNewCus.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSaveNewCus.Name = "btnSaveNewCus"
        Me.btnSaveNewCus.Size = New System.Drawing.Size(235, 52)
        Me.btnSaveNewCus.TabIndex = 19
        Me.btnSaveNewCus.Text = "Save"
        '
        'lblAddCus
        '
        Me.lblAddCus.AutoSize = True
        Me.lblAddCus.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblAddCus.Location = New System.Drawing.Point(28, 23)
        Me.lblAddCus.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAddCus.Name = "lblAddCus"
        Me.lblAddCus.Size = New System.Drawing.Size(232, 35)
        Me.lblAddCus.TabIndex = 0
        Me.lblAddCus.Text = "Add New Customer"
        '
        'ViewCustomersPanel
        '
        Me.ViewCustomersPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewCustomersPanel.Controls.Add(Me.btnEditCustomer)
        Me.ViewCustomersPanel.Controls.Add(Me.CustomerSearchList)
        Me.ViewCustomersPanel.Controls.Add(Me.lblFullname)
        Me.ViewCustomersPanel.Controls.Add(Me.txtFullname)
        Me.ViewCustomersPanel.Controls.Add(Me.lblPhoneNumber)
        Me.ViewCustomersPanel.Controls.Add(Me.txtPhoneNumber)
        Me.ViewCustomersPanel.Controls.Add(Me.txtCustomerSearch)
        Me.ViewCustomersPanel.Controls.Add(Me.lblViewCustomers)
        Me.ViewCustomersPanel.FillColor = System.Drawing.Color.White
        Me.ViewCustomersPanel.Location = New System.Drawing.Point(119, 87)
        Me.ViewCustomersPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.ViewCustomersPanel.Name = "ViewCustomersPanel"
        Me.ViewCustomersPanel.Radius = 15
        Me.ViewCustomersPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewCustomersPanel.Size = New System.Drawing.Size(1057, 530)
        Me.ViewCustomersPanel.TabIndex = 0
        '
        'btnEditCustomer
        '
        Me.btnEditCustomer.BackColor = System.Drawing.Color.Transparent
        Me.btnEditCustomer.BorderRadius = 10
        Me.btnEditCustomer.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditCustomer.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditCustomer.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditCustomer.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditCustomer.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditCustomer.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditCustomer.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditCustomer.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditCustomer.ForeColor = System.Drawing.Color.White
        Me.btnEditCustomer.Location = New System.Drawing.Point(415, 425)
        Me.btnEditCustomer.Margin = New System.Windows.Forms.Padding(4)
        Me.btnEditCustomer.Name = "btnEditCustomer"
        Me.btnEditCustomer.Size = New System.Drawing.Size(235, 52)
        Me.btnEditCustomer.TabIndex = 20
        Me.btnEditCustomer.Text = "Edit"
        '
        'CustomerSearchList
        '
        Me.CustomerSearchList.FormattingEnabled = True
        Me.CustomerSearchList.ItemHeight = 16
        Me.CustomerSearchList.Location = New System.Drawing.Point(249, 68)
        Me.CustomerSearchList.Margin = New System.Windows.Forms.Padding(4)
        Me.CustomerSearchList.Name = "CustomerSearchList"
        Me.CustomerSearchList.Size = New System.Drawing.Size(560, 84)
        Me.CustomerSearchList.TabIndex = 17
        '
        'lblFullname
        '
        Me.lblFullname.AutoSize = True
        Me.lblFullname.BackColor = System.Drawing.Color.Transparent
        Me.lblFullname.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblFullname.ForeColor = System.Drawing.Color.Black
        Me.lblFullname.Location = New System.Drawing.Point(356, 202)
        Me.lblFullname.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblFullname.Name = "lblFullname"
        Me.lblFullname.Size = New System.Drawing.Size(79, 23)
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
        Me.txtFullname.Location = New System.Drawing.Point(347, 218)
        Me.txtFullname.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtFullname.Name = "txtFullname"
        Me.txtFullname.PlaceholderText = ""
        Me.txtFullname.ReadOnly = True
        Me.txtFullname.SelectedText = ""
        Me.txtFullname.Size = New System.Drawing.Size(353, 44)
        Me.txtFullname.TabIndex = 12
        '
        'lblPhoneNumber
        '
        Me.lblPhoneNumber.AutoSize = True
        Me.lblPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPhoneNumber.ForeColor = System.Drawing.Color.Black
        Me.lblPhoneNumber.Location = New System.Drawing.Point(356, 282)
        Me.lblPhoneNumber.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPhoneNumber.Name = "lblPhoneNumber"
        Me.lblPhoneNumber.Size = New System.Drawing.Size(127, 23)
        Me.lblPhoneNumber.TabIndex = 11
        Me.lblPhoneNumber.Text = "Phone Number"
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.Animated = True
        Me.txtPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtPhoneNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtPhoneNumber.BorderRadius = 8
        Me.txtPhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPhoneNumber.DefaultText = ""
        Me.txtPhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumber.Location = New System.Drawing.Point(347, 298)
        Me.txtPhoneNumber.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.PlaceholderText = ""
        Me.txtPhoneNumber.ReadOnly = True
        Me.txtPhoneNumber.SelectedText = ""
        Me.txtPhoneNumber.Size = New System.Drawing.Size(353, 44)
        Me.txtPhoneNumber.TabIndex = 10
        '
        'txtCustomerSearch
        '
        Me.txtCustomerSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtCustomerSearch.Animated = True
        Me.txtCustomerSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtCustomerSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtCustomerSearch.BorderRadius = 15
        Me.txtCustomerSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCustomerSearch.DefaultText = ""
        Me.txtCustomerSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCustomerSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCustomerSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCustomerSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtCustomerSearch.ForeColor = System.Drawing.Color.Black
        Me.txtCustomerSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCustomerSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtCustomerSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtCustomerSearch.Location = New System.Drawing.Point(231, 23)
        Me.txtCustomerSearch.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtCustomerSearch.Name = "txtCustomerSearch"
        Me.txtCustomerSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtCustomerSearch.PlaceholderText = "Search"
        Me.txtCustomerSearch.SelectedText = ""
        Me.txtCustomerSearch.Size = New System.Drawing.Size(597, 42)
        Me.txtCustomerSearch.TabIndex = 1
        '
        'lblViewCustomers
        '
        Me.lblViewCustomers.AutoSize = True
        Me.lblViewCustomers.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblViewCustomers.Location = New System.Drawing.Point(28, 23)
        Me.lblViewCustomers.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblViewCustomers.Name = "lblViewCustomers"
        Me.lblViewCustomers.Size = New System.Drawing.Size(193, 35)
        Me.lblViewCustomers.TabIndex = 0
        Me.lblViewCustomers.Text = "View Customers"
        '
        'btnAddNewCustomer
        '
        Me.btnAddNewCustomer.BackColor = System.Drawing.Color.Transparent
        Me.btnAddNewCustomer.BorderRadius = 10
        Me.btnAddNewCustomer.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewCustomer.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewCustomer.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewCustomer.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewCustomer.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddNewCustomer.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddNewCustomer.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddNewCustomer.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewCustomer.ForeColor = System.Drawing.Color.White
        Me.btnAddNewCustomer.Location = New System.Drawing.Point(637, 17)
        Me.btnAddNewCustomer.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAddNewCustomer.Name = "btnAddNewCustomer"
        Me.btnAddNewCustomer.Size = New System.Drawing.Size(299, 63)
        Me.btnAddNewCustomer.TabIndex = 2
        Me.btnAddNewCustomer.Text = "New Customer"
        '
        'btnViewCustomers
        '
        Me.btnViewCustomers.BackColor = System.Drawing.Color.Transparent
        Me.btnViewCustomers.BorderRadius = 10
        Me.btnViewCustomers.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewCustomers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewCustomers.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewCustomers.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewCustomers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewCustomers.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewCustomers.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewCustomers.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewCustomers.ForeColor = System.Drawing.Color.White
        Me.btnViewCustomers.Location = New System.Drawing.Point(331, 17)
        Me.btnViewCustomers.Margin = New System.Windows.Forms.Padding(4)
        Me.btnViewCustomers.Name = "btnViewCustomers"
        Me.btnViewCustomers.Size = New System.Drawing.Size(299, 63)
        Me.btnViewCustomers.TabIndex = 1
        Me.btnViewCustomers.Text = "View Customers"
        '
        'FrmCustomers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1333, 703)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.TopPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FrmCustomers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmCustomers"
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.EditCustomerPanel.ResumeLayout(False)
        Me.EditCustomerPanel.PerformLayout()
        Me.AddCustomerPanel.ResumeLayout(False)
        Me.AddCustomerPanel.PerformLayout()
        Me.ViewCustomersPanel.ResumeLayout(False)
        Me.ViewCustomersPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents Label10 As Label
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents EditCustomerPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lbleditFullname As Label
    Friend WithEvents txtEditFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblEditPhoneNumber As Label
    Friend WithEvents txtEditPhoneNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblEditCus As Label
    Friend WithEvents AddCustomerPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblAddCusFullName As Label
    Friend WithEvents txtAddCusFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblAddCusPhoneNumber As Label
    Friend WithEvents txtAddCusPhoneNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSaveNewCus As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblAddCus As Label
    Friend WithEvents ViewCustomersPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditCustomer As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents CustomerSearchList As ListBox
    Friend WithEvents lblFullname As Label
    Friend WithEvents txtFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblPhoneNumber As Label
    Friend WithEvents txtPhoneNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtCustomerSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblViewCustomers As Label
    Friend WithEvents btnAddNewCustomer As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewCustomers As Guna.UI2.WinForms.Guna2GradientButton
End Class
