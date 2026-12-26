<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmServices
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmServices))
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.ViewServicesPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.rtbViewServiceDesc = New System.Windows.Forms.RichTextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtViewServiceName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtViewServicePrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEditService = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ServiceSearchList = New System.Windows.Forms.ListBox()
        Me.txtServiceSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblViewCustomers = New System.Windows.Forms.Label()
        Me.EditServicePanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.lblEditDesc = New System.Windows.Forms.Label()
        Me.rtbEditServiceDesc = New System.Windows.Forms.RichTextBox()
        Me.btnEditSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lbleditFullname = New System.Windows.Forms.Label()
        Me.txtEditServiceName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEditPhoneNumber = New System.Windows.Forms.Label()
        Me.txtEditServicePrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEditService = New System.Windows.Forms.Label()
        Me.AddServicePanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.rtbNewServiceDesc = New System.Windows.Forms.RichTextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtNewServiceName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtNewServicePrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSaveNewService = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblAddCus = New System.Windows.Forms.Label()
        Me.btnAddNewService = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnViewServices = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.TopPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.ViewServicesPanel.SuspendLayout()
        Me.EditServicePanel.SuspendLayout()
        Me.AddServicePanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'TopPanel
        '
        Me.TopPanel.Controls.Add(Me.Label10)
        Me.TopPanel.Controls.Add(Me.btnExit)
        Me.TopPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.TopPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TopPanel.Location = New System.Drawing.Point(0, 0)
        Me.TopPanel.Name = "TopPanel"
        Me.TopPanel.Size = New System.Drawing.Size(1000, 24)
        Me.TopPanel.TabIndex = 2
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(3, 6)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(49, 15)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Services"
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
        Me.btnExit.Location = New System.Drawing.Point(968, 0)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Size = New System.Drawing.Size(34, 21)
        Me.btnExit.TabIndex = 0
        Me.btnExit.UseTransparentBackground = True
        '
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.ViewServicesPanel)
        Me.MainPanel.Controls.Add(Me.EditServicePanel)
        Me.MainPanel.Controls.Add(Me.AddServicePanel)
        Me.MainPanel.Controls.Add(Me.btnAddNewService)
        Me.MainPanel.Controls.Add(Me.btnViewServices)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 24)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1000, 586)
        Me.MainPanel.TabIndex = 8
        '
        'ViewServicesPanel
        '
        Me.ViewServicesPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewServicesPanel.Controls.Add(Me.Label4)
        Me.ViewServicesPanel.Controls.Add(Me.rtbViewServiceDesc)
        Me.ViewServicesPanel.Controls.Add(Me.Label5)
        Me.ViewServicesPanel.Controls.Add(Me.txtViewServiceName)
        Me.ViewServicesPanel.Controls.Add(Me.Label6)
        Me.ViewServicesPanel.Controls.Add(Me.txtViewServicePrice)
        Me.ViewServicesPanel.Controls.Add(Me.btnEditService)
        Me.ViewServicesPanel.Controls.Add(Me.ServiceSearchList)
        Me.ViewServicesPanel.Controls.Add(Me.txtServiceSearch)
        Me.ViewServicesPanel.Controls.Add(Me.lblViewCustomers)
        Me.ViewServicesPanel.FillColor = System.Drawing.Color.White
        Me.ViewServicesPanel.Location = New System.Drawing.Point(95, 95)
        Me.ViewServicesPanel.Name = "ViewServicesPanel"
        Me.ViewServicesPanel.Radius = 15
        Me.ViewServicesPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewServicesPanel.Size = New System.Drawing.Size(793, 431)
        Me.ViewServicesPanel.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(267, 228)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(78, 19)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Description"
        '
        'rtbViewServiceDesc
        '
        Me.rtbViewServiceDesc.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rtbViewServiceDesc.Location = New System.Drawing.Point(260, 243)
        Me.rtbViewServiceDesc.Name = "rtbViewServiceDesc"
        Me.rtbViewServiceDesc.Size = New System.Drawing.Size(265, 96)
        Me.rtbViewServiceDesc.TabIndex = 30
        Me.rtbViewServiceDesc.Text = ""
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(267, 112)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(91, 19)
        Me.Label5.TabIndex = 29
        Me.Label5.Text = "Service Name"
        '
        'txtViewServiceName
        '
        Me.txtViewServiceName.Animated = True
        Me.txtViewServiceName.BackColor = System.Drawing.Color.Transparent
        Me.txtViewServiceName.BorderColor = System.Drawing.Color.Silver
        Me.txtViewServiceName.BorderRadius = 8
        Me.txtViewServiceName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewServiceName.DefaultText = ""
        Me.txtViewServiceName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewServiceName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewServiceName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewServiceName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewServiceName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewServiceName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewServiceName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewServiceName.Location = New System.Drawing.Point(260, 124)
        Me.txtViewServiceName.Name = "txtViewServiceName"
        Me.txtViewServiceName.PlaceholderText = ""
        Me.txtViewServiceName.SelectedText = ""
        Me.txtViewServiceName.Size = New System.Drawing.Size(265, 36)
        Me.txtViewServiceName.TabIndex = 26
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(267, 176)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(38, 19)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = "Price"
        '
        'txtViewServicePrice
        '
        Me.txtViewServicePrice.Animated = True
        Me.txtViewServicePrice.BackColor = System.Drawing.Color.Transparent
        Me.txtViewServicePrice.BorderColor = System.Drawing.Color.Silver
        Me.txtViewServicePrice.BorderRadius = 8
        Me.txtViewServicePrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewServicePrice.DefaultText = ""
        Me.txtViewServicePrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewServicePrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewServicePrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewServicePrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewServicePrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewServicePrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewServicePrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewServicePrice.Location = New System.Drawing.Point(260, 188)
        Me.txtViewServicePrice.Name = "txtViewServicePrice"
        Me.txtViewServicePrice.PlaceholderText = ""
        Me.txtViewServicePrice.SelectedText = ""
        Me.txtViewServicePrice.Size = New System.Drawing.Size(265, 36)
        Me.txtViewServicePrice.TabIndex = 27
        '
        'btnEditService
        '
        Me.btnEditService.BackColor = System.Drawing.Color.Transparent
        Me.btnEditService.BorderRadius = 10
        Me.btnEditService.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditService.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditService.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditService.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditService.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditService.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditService.ForeColor = System.Drawing.Color.White
        Me.btnEditService.Location = New System.Drawing.Point(310, 371)
        Me.btnEditService.Name = "btnEditService"
        Me.btnEditService.Size = New System.Drawing.Size(176, 42)
        Me.btnEditService.TabIndex = 20
        Me.btnEditService.Text = "Edit"
        '
        'ServiceSearchList
        '
        Me.ServiceSearchList.FormattingEnabled = True
        Me.ServiceSearchList.Location = New System.Drawing.Point(187, 55)
        Me.ServiceSearchList.Name = "ServiceSearchList"
        Me.ServiceSearchList.Size = New System.Drawing.Size(421, 56)
        Me.ServiceSearchList.TabIndex = 17
        '
        'txtServiceSearch
        '
        Me.txtServiceSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtServiceSearch.Animated = True
        Me.txtServiceSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtServiceSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtServiceSearch.BorderRadius = 15
        Me.txtServiceSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtServiceSearch.DefaultText = ""
        Me.txtServiceSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtServiceSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtServiceSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtServiceSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtServiceSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtServiceSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtServiceSearch.ForeColor = System.Drawing.Color.Black
        Me.txtServiceSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtServiceSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtServiceSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtServiceSearch.Location = New System.Drawing.Point(173, 19)
        Me.txtServiceSearch.Name = "txtServiceSearch"
        Me.txtServiceSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtServiceSearch.PlaceholderText = "Search"
        Me.txtServiceSearch.SelectedText = ""
        Me.txtServiceSearch.Size = New System.Drawing.Size(448, 34)
        Me.txtServiceSearch.TabIndex = 1
        '
        'lblViewCustomers
        '
        Me.lblViewCustomers.AutoSize = True
        Me.lblViewCustomers.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblViewCustomers.Location = New System.Drawing.Point(21, 19)
        Me.lblViewCustomers.Name = "lblViewCustomers"
        Me.lblViewCustomers.Size = New System.Drawing.Size(128, 28)
        Me.lblViewCustomers.TabIndex = 0
        Me.lblViewCustomers.Text = "View Services"
        '
        'EditServicePanel
        '
        Me.EditServicePanel.BackColor = System.Drawing.Color.Transparent
        Me.EditServicePanel.Controls.Add(Me.lblEditDesc)
        Me.EditServicePanel.Controls.Add(Me.rtbEditServiceDesc)
        Me.EditServicePanel.Controls.Add(Me.btnEditSave)
        Me.EditServicePanel.Controls.Add(Me.lbleditFullname)
        Me.EditServicePanel.Controls.Add(Me.txtEditServiceName)
        Me.EditServicePanel.Controls.Add(Me.lblEditPhoneNumber)
        Me.EditServicePanel.Controls.Add(Me.txtEditServicePrice)
        Me.EditServicePanel.Controls.Add(Me.lblEditService)
        Me.EditServicePanel.FillColor = System.Drawing.Color.White
        Me.EditServicePanel.Location = New System.Drawing.Point(95, 95)
        Me.EditServicePanel.Name = "EditServicePanel"
        Me.EditServicePanel.Radius = 15
        Me.EditServicePanel.ShadowColor = System.Drawing.Color.Black
        Me.EditServicePanel.Size = New System.Drawing.Size(793, 431)
        Me.EditServicePanel.TabIndex = 21
        '
        'lblEditDesc
        '
        Me.lblEditDesc.AutoSize = True
        Me.lblEditDesc.BackColor = System.Drawing.Color.Transparent
        Me.lblEditDesc.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblEditDesc.ForeColor = System.Drawing.Color.Black
        Me.lblEditDesc.Location = New System.Drawing.Point(267, 204)
        Me.lblEditDesc.Name = "lblEditDesc"
        Me.lblEditDesc.Size = New System.Drawing.Size(78, 19)
        Me.lblEditDesc.TabIndex = 15
        Me.lblEditDesc.Text = "Description"
        '
        'rtbEditServiceDesc
        '
        Me.rtbEditServiceDesc.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rtbEditServiceDesc.Location = New System.Drawing.Point(260, 219)
        Me.rtbEditServiceDesc.Name = "rtbEditServiceDesc"
        Me.rtbEditServiceDesc.Size = New System.Drawing.Size(265, 96)
        Me.rtbEditServiceDesc.TabIndex = 14
        Me.rtbEditServiceDesc.Text = ""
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
        'lbleditFullname
        '
        Me.lbleditFullname.AutoSize = True
        Me.lbleditFullname.BackColor = System.Drawing.Color.Transparent
        Me.lbleditFullname.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lbleditFullname.ForeColor = System.Drawing.Color.Black
        Me.lbleditFullname.Location = New System.Drawing.Point(267, 88)
        Me.lbleditFullname.Name = "lbleditFullname"
        Me.lbleditFullname.Size = New System.Drawing.Size(91, 19)
        Me.lbleditFullname.TabIndex = 13
        Me.lbleditFullname.Text = "Service Name"
        '
        'txtEditServiceName
        '
        Me.txtEditServiceName.Animated = True
        Me.txtEditServiceName.BackColor = System.Drawing.Color.Transparent
        Me.txtEditServiceName.BorderColor = System.Drawing.Color.Silver
        Me.txtEditServiceName.BorderRadius = 8
        Me.txtEditServiceName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditServiceName.DefaultText = ""
        Me.txtEditServiceName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditServiceName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditServiceName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditServiceName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditServiceName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditServiceName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditServiceName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditServiceName.Location = New System.Drawing.Point(260, 100)
        Me.txtEditServiceName.Name = "txtEditServiceName"
        Me.txtEditServiceName.PlaceholderText = ""
        Me.txtEditServiceName.SelectedText = ""
        Me.txtEditServiceName.Size = New System.Drawing.Size(265, 36)
        Me.txtEditServiceName.TabIndex = 0
        '
        'lblEditPhoneNumber
        '
        Me.lblEditPhoneNumber.AutoSize = True
        Me.lblEditPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblEditPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblEditPhoneNumber.ForeColor = System.Drawing.Color.Black
        Me.lblEditPhoneNumber.Location = New System.Drawing.Point(267, 152)
        Me.lblEditPhoneNumber.Name = "lblEditPhoneNumber"
        Me.lblEditPhoneNumber.Size = New System.Drawing.Size(38, 19)
        Me.lblEditPhoneNumber.TabIndex = 11
        Me.lblEditPhoneNumber.Text = "Price"
        '
        'txtEditServicePrice
        '
        Me.txtEditServicePrice.Animated = True
        Me.txtEditServicePrice.BackColor = System.Drawing.Color.Transparent
        Me.txtEditServicePrice.BorderColor = System.Drawing.Color.Silver
        Me.txtEditServicePrice.BorderRadius = 8
        Me.txtEditServicePrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditServicePrice.DefaultText = ""
        Me.txtEditServicePrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditServicePrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditServicePrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditServicePrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditServicePrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditServicePrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditServicePrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditServicePrice.Location = New System.Drawing.Point(260, 164)
        Me.txtEditServicePrice.Name = "txtEditServicePrice"
        Me.txtEditServicePrice.PlaceholderText = ""
        Me.txtEditServicePrice.SelectedText = ""
        Me.txtEditServicePrice.Size = New System.Drawing.Size(265, 36)
        Me.txtEditServicePrice.TabIndex = 1
        '
        'lblEditService
        '
        Me.lblEditService.AutoSize = True
        Me.lblEditService.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblEditService.Location = New System.Drawing.Point(21, 19)
        Me.lblEditService.Name = "lblEditService"
        Me.lblEditService.Size = New System.Drawing.Size(113, 28)
        Me.lblEditService.TabIndex = 0
        Me.lblEditService.Text = "Edit Service"
        '
        'AddServicePanel
        '
        Me.AddServicePanel.BackColor = System.Drawing.Color.Transparent
        Me.AddServicePanel.Controls.Add(Me.Label1)
        Me.AddServicePanel.Controls.Add(Me.rtbNewServiceDesc)
        Me.AddServicePanel.Controls.Add(Me.Label2)
        Me.AddServicePanel.Controls.Add(Me.txtNewServiceName)
        Me.AddServicePanel.Controls.Add(Me.Label3)
        Me.AddServicePanel.Controls.Add(Me.txtNewServicePrice)
        Me.AddServicePanel.Controls.Add(Me.btnSaveNewService)
        Me.AddServicePanel.Controls.Add(Me.lblAddCus)
        Me.AddServicePanel.FillColor = System.Drawing.Color.White
        Me.AddServicePanel.Location = New System.Drawing.Point(95, 95)
        Me.AddServicePanel.Name = "AddServicePanel"
        Me.AddServicePanel.Radius = 15
        Me.AddServicePanel.ShadowColor = System.Drawing.Color.Black
        Me.AddServicePanel.Size = New System.Drawing.Size(793, 431)
        Me.AddServicePanel.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(267, 185)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 19)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = "Description"
        '
        'rtbNewServiceDesc
        '
        Me.rtbNewServiceDesc.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rtbNewServiceDesc.Location = New System.Drawing.Point(260, 200)
        Me.rtbNewServiceDesc.Name = "rtbNewServiceDesc"
        Me.rtbNewServiceDesc.Size = New System.Drawing.Size(265, 96)
        Me.rtbNewServiceDesc.TabIndex = 24
        Me.rtbNewServiceDesc.Text = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(267, 69)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(91, 19)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "Service Name"
        '
        'txtNewServiceName
        '
        Me.txtNewServiceName.Animated = True
        Me.txtNewServiceName.BackColor = System.Drawing.Color.Transparent
        Me.txtNewServiceName.BorderColor = System.Drawing.Color.Silver
        Me.txtNewServiceName.BorderRadius = 8
        Me.txtNewServiceName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewServiceName.DefaultText = ""
        Me.txtNewServiceName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewServiceName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewServiceName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewServiceName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewServiceName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewServiceName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtNewServiceName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewServiceName.Location = New System.Drawing.Point(260, 81)
        Me.txtNewServiceName.Name = "txtNewServiceName"
        Me.txtNewServiceName.PlaceholderText = ""
        Me.txtNewServiceName.SelectedText = ""
        Me.txtNewServiceName.Size = New System.Drawing.Size(265, 36)
        Me.txtNewServiceName.TabIndex = 20
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(267, 133)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 19)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "Price"
        '
        'txtNewServicePrice
        '
        Me.txtNewServicePrice.Animated = True
        Me.txtNewServicePrice.BackColor = System.Drawing.Color.Transparent
        Me.txtNewServicePrice.BorderColor = System.Drawing.Color.Silver
        Me.txtNewServicePrice.BorderRadius = 8
        Me.txtNewServicePrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewServicePrice.DefaultText = ""
        Me.txtNewServicePrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewServicePrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewServicePrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewServicePrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewServicePrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewServicePrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtNewServicePrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewServicePrice.Location = New System.Drawing.Point(260, 145)
        Me.txtNewServicePrice.Name = "txtNewServicePrice"
        Me.txtNewServicePrice.PlaceholderText = ""
        Me.txtNewServicePrice.SelectedText = ""
        Me.txtNewServicePrice.Size = New System.Drawing.Size(265, 36)
        Me.txtNewServicePrice.TabIndex = 21
        '
        'btnSaveNewService
        '
        Me.btnSaveNewService.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveNewService.BorderRadius = 10
        Me.btnSaveNewService.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewService.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewService.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveNewService.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveNewService.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveNewService.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveNewService.ForeColor = System.Drawing.Color.White
        Me.btnSaveNewService.Location = New System.Drawing.Point(310, 345)
        Me.btnSaveNewService.Name = "btnSaveNewService"
        Me.btnSaveNewService.Size = New System.Drawing.Size(176, 42)
        Me.btnSaveNewService.TabIndex = 19
        Me.btnSaveNewService.Text = "Save"
        '
        'lblAddCus
        '
        Me.lblAddCus.AutoSize = True
        Me.lblAddCus.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblAddCus.Location = New System.Drawing.Point(21, 19)
        Me.lblAddCus.Name = "lblAddCus"
        Me.lblAddCus.Size = New System.Drawing.Size(160, 28)
        Me.lblAddCus.TabIndex = 0
        Me.lblAddCus.Text = "Add New Service"
        '
        'btnAddNewService
        '
        Me.btnAddNewService.BackColor = System.Drawing.Color.Transparent
        Me.btnAddNewService.BorderRadius = 10
        Me.btnAddNewService.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewService.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewService.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddNewService.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddNewService.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddNewService.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewService.ForeColor = System.Drawing.Color.White
        Me.btnAddNewService.Location = New System.Drawing.Point(484, 38)
        Me.btnAddNewService.Name = "btnAddNewService"
        Me.btnAddNewService.Size = New System.Drawing.Size(224, 51)
        Me.btnAddNewService.TabIndex = 2
        Me.btnAddNewService.Text = "New Service"
        '
        'btnViewServices
        '
        Me.btnViewServices.BackColor = System.Drawing.Color.Transparent
        Me.btnViewServices.BorderRadius = 10
        Me.btnViewServices.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewServices.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewServices.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewServices.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewServices.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewServices.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewServices.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewServices.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewServices.ForeColor = System.Drawing.Color.White
        Me.btnViewServices.Location = New System.Drawing.Point(254, 38)
        Me.btnViewServices.Name = "btnViewServices"
        Me.btnViewServices.Size = New System.Drawing.Size(224, 51)
        Me.btnViewServices.TabIndex = 1
        Me.btnViewServices.Text = "View Services"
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
        'FrmServices
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 610)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.TopPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmServices"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmServices"
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.ViewServicesPanel.ResumeLayout(False)
        Me.ViewServicesPanel.PerformLayout()
        Me.EditServicePanel.ResumeLayout(False)
        Me.EditServicePanel.PerformLayout()
        Me.AddServicePanel.ResumeLayout(False)
        Me.AddServicePanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents Label10 As Label
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents EditServicePanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lbleditFullname As Label
    Friend WithEvents txtEditServiceName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblEditPhoneNumber As Label
    Friend WithEvents txtEditServicePrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblEditService As Label
    Friend WithEvents AddServicePanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnSaveNewService As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblAddCus As Label
    Friend WithEvents ViewServicesPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditService As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ServiceSearchList As ListBox
    Friend WithEvents txtServiceSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblViewCustomers As Label
    Friend WithEvents btnAddNewService As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewServices As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents rtbEditServiceDesc As RichTextBox
    Friend WithEvents lblEditDesc As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents rtbNewServiceDesc As RichTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNewServiceName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNewServicePrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents rtbViewServiceDesc As RichTextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtViewServiceName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtViewServicePrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
End Class
