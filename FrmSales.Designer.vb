<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSales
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSales))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnROSale = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNewSale = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.NewSalePanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnNewSaleSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.NewSaleServiceAndPartsSearchList = New System.Windows.Forms.ListBox()
        Me.txtNewSaleServiceAndPartsSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.RtbNewSaleServiceAndParts = New System.Windows.Forms.RichTextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtFullnameNewSale = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtPhoneNumberNewSale = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.NewSaleCustomerSearchList = New System.Windows.Forms.ListBox()
        Me.txtNewSaleCustomerSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.RepairOrderSalePanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnFinishROSale = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.vbViewRoMechanic = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ViewROcbAppointmentTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.ViewROViewAppointmentDateTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ViewROcbViewAppointmentStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.RoSaleServiceAndPartsSearchList = New System.Windows.Forms.ListBox()
        Me.txtRoSaleServiceAndPartsSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.RtbROServiceAndParts = New System.Windows.Forms.RichTextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtVehicleYearViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtVehicleModelViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtVehicleMakeViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtFullnameViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtVehiclePlateNumberViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtPhoneNumberViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEdit = New System.Windows.Forms.Label()
        Me.RepairOrderSearchList = New System.Windows.Forms.ListBox()
        Me.txtRepairOrderSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.ReceiptPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.btnPrintReceipt = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDontPrintReceipt = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.MainPanel.SuspendLayout()
        Me.NewSalePanel.SuspendLayout()
        Me.RepairOrderSalePanel.SuspendLayout()
        Me.TopPanel.SuspendLayout()
        Me.ReceiptPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.ReceiptPanel)
        Me.MainPanel.Controls.Add(Me.btnROSale)
        Me.MainPanel.Controls.Add(Me.btnNewSale)
        Me.MainPanel.Controls.Add(Me.NewSalePanel)
        Me.MainPanel.Controls.Add(Me.RepairOrderSalePanel)
        Me.MainPanel.Controls.Add(Me.TopPanel)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 0)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1004, 694)
        Me.MainPanel.TabIndex = 7
        '
        'btnROSale
        '
        Me.btnROSale.Animated = True
        Me.btnROSale.BackColor = System.Drawing.Color.Transparent
        Me.btnROSale.BorderRadius = 17
        Me.btnROSale.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnROSale.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnROSale.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnROSale.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnROSale.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnROSale.FillColor = System.Drawing.Color.DeepSkyBlue
        Me.btnROSale.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnROSale.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnROSale.ForeColor = System.Drawing.Color.White
        Me.btnROSale.Location = New System.Drawing.Point(186, 30)
        Me.btnROSale.Name = "btnROSale"
        Me.btnROSale.Size = New System.Drawing.Size(152, 39)
        Me.btnROSale.TabIndex = 0
        Me.btnROSale.Text = "Repair Order"
        Me.btnROSale.UseTransparentBackground = True
        '
        'btnNewSale
        '
        Me.btnNewSale.Animated = True
        Me.btnNewSale.BackColor = System.Drawing.Color.Transparent
        Me.btnNewSale.BorderRadius = 17
        Me.btnNewSale.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnNewSale.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnNewSale.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewSale.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewSale.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnNewSale.FillColor = System.Drawing.Color.DeepSkyBlue
        Me.btnNewSale.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNewSale.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnNewSale.ForeColor = System.Drawing.Color.White
        Me.btnNewSale.Location = New System.Drawing.Point(20, 30)
        Me.btnNewSale.Name = "btnNewSale"
        Me.btnNewSale.Size = New System.Drawing.Size(152, 39)
        Me.btnNewSale.TabIndex = 0
        Me.btnNewSale.Text = "New Sale"
        Me.btnNewSale.UseTransparentBackground = True
        '
        'NewSalePanel
        '
        Me.NewSalePanel.BackColor = System.Drawing.Color.Transparent
        Me.NewSalePanel.Controls.Add(Me.btnNewSaleSave)
        Me.NewSalePanel.Controls.Add(Me.NewSaleServiceAndPartsSearchList)
        Me.NewSalePanel.Controls.Add(Me.txtNewSaleServiceAndPartsSearch)
        Me.NewSalePanel.Controls.Add(Me.Label1)
        Me.NewSalePanel.Controls.Add(Me.RtbNewSaleServiceAndParts)
        Me.NewSalePanel.Controls.Add(Me.Label3)
        Me.NewSalePanel.Controls.Add(Me.Label4)
        Me.NewSalePanel.Controls.Add(Me.txtFullnameNewSale)
        Me.NewSalePanel.Controls.Add(Me.txtPhoneNumberNewSale)
        Me.NewSalePanel.Controls.Add(Me.Label5)
        Me.NewSalePanel.Controls.Add(Me.NewSaleCustomerSearchList)
        Me.NewSalePanel.Controls.Add(Me.txtNewSaleCustomerSearch)
        Me.NewSalePanel.FillColor = System.Drawing.Color.White
        Me.NewSalePanel.Location = New System.Drawing.Point(12, 75)
        Me.NewSalePanel.Name = "NewSalePanel"
        Me.NewSalePanel.Radius = 15
        Me.NewSalePanel.ShadowColor = System.Drawing.Color.Black
        Me.NewSalePanel.Size = New System.Drawing.Size(979, 609)
        Me.NewSalePanel.TabIndex = 10
        Me.NewSalePanel.Visible = False
        '
        'btnNewSaleSave
        '
        Me.btnNewSaleSave.BorderRadius = 17
        Me.btnNewSaleSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnNewSaleSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnNewSaleSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewSaleSave.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewSaleSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnNewSaleSave.FillColor = System.Drawing.Color.DeepSkyBlue
        Me.btnNewSaleSave.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNewSaleSave.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnNewSaleSave.ForeColor = System.Drawing.Color.White
        Me.btnNewSaleSave.Location = New System.Drawing.Point(405, 559)
        Me.btnNewSaleSave.Name = "btnNewSaleSave"
        Me.btnNewSaleSave.Size = New System.Drawing.Size(152, 37)
        Me.btnNewSaleSave.TabIndex = 100
        Me.btnNewSaleSave.Text = "Finish Sale"
        '
        'NewSaleServiceAndPartsSearchList
        '
        Me.NewSaleServiceAndPartsSearchList.FormattingEnabled = True
        Me.NewSaleServiceAndPartsSearchList.Location = New System.Drawing.Point(364, 337)
        Me.NewSaleServiceAndPartsSearchList.Name = "NewSaleServiceAndPartsSearchList"
        Me.NewSaleServiceAndPartsSearchList.Size = New System.Drawing.Size(248, 43)
        Me.NewSaleServiceAndPartsSearchList.TabIndex = 92
        '
        'txtNewSaleServiceAndPartsSearch
        '
        Me.txtNewSaleServiceAndPartsSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtNewSaleServiceAndPartsSearch.Animated = True
        Me.txtNewSaleServiceAndPartsSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtNewSaleServiceAndPartsSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtNewSaleServiceAndPartsSearch.BorderRadius = 15
        Me.txtNewSaleServiceAndPartsSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewSaleServiceAndPartsSearch.DefaultText = ""
        Me.txtNewSaleServiceAndPartsSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewSaleServiceAndPartsSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewSaleServiceAndPartsSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewSaleServiceAndPartsSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewSaleServiceAndPartsSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewSaleServiceAndPartsSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtNewSaleServiceAndPartsSearch.ForeColor = System.Drawing.Color.Black
        Me.txtNewSaleServiceAndPartsSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewSaleServiceAndPartsSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtNewSaleServiceAndPartsSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtNewSaleServiceAndPartsSearch.Location = New System.Drawing.Point(344, 302)
        Me.txtNewSaleServiceAndPartsSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtNewSaleServiceAndPartsSearch.Name = "txtNewSaleServiceAndPartsSearch"
        Me.txtNewSaleServiceAndPartsSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtNewSaleServiceAndPartsSearch.PlaceholderText = "Search"
        Me.txtNewSaleServiceAndPartsSearch.SelectedText = ""
        Me.txtNewSaleServiceAndPartsSearch.Size = New System.Drawing.Size(285, 34)
        Me.txtNewSaleServiceAndPartsSearch.TabIndex = 91
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(426, 392)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(107, 19)
        Me.Label1.TabIndex = 90
        Me.Label1.Text = "Reason For Visit"
        '
        'RtbNewSaleServiceAndParts
        '
        Me.RtbNewSaleServiceAndParts.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.RtbNewSaleServiceAndParts.Location = New System.Drawing.Point(298, 405)
        Me.RtbNewSaleServiceAndParts.Name = "RtbNewSaleServiceAndParts"
        Me.RtbNewSaleServiceAndParts.Size = New System.Drawing.Size(378, 96)
        Me.RtbNewSaleServiceAndParts.TabIndex = 89
        Me.RtbNewSaleServiceAndParts.Text = ""
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(360, 147)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 19)
        Me.Label3.TabIndex = 80
        Me.Label3.Text = "Fullname"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(360, 217)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(102, 19)
        Me.Label4.TabIndex = 78
        Me.Label4.Text = "Phone Number"
        '
        'txtFullnameNewSale
        '
        Me.txtFullnameNewSale.Animated = True
        Me.txtFullnameNewSale.BackColor = System.Drawing.Color.Transparent
        Me.txtFullnameNewSale.BorderColor = System.Drawing.Color.Silver
        Me.txtFullnameNewSale.BorderRadius = 8
        Me.txtFullnameNewSale.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFullnameNewSale.DefaultText = ""
        Me.txtFullnameNewSale.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFullnameNewSale.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFullnameNewSale.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullnameNewSale.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullnameNewSale.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullnameNewSale.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFullnameNewSale.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullnameNewSale.Location = New System.Drawing.Point(353, 160)
        Me.txtFullnameNewSale.Name = "txtFullnameNewSale"
        Me.txtFullnameNewSale.PlaceholderText = ""
        Me.txtFullnameNewSale.ReadOnly = True
        Me.txtFullnameNewSale.SelectedText = ""
        Me.txtFullnameNewSale.Size = New System.Drawing.Size(265, 37)
        Me.txtFullnameNewSale.TabIndex = 79
        '
        'txtPhoneNumberNewSale
        '
        Me.txtPhoneNumberNewSale.Animated = True
        Me.txtPhoneNumberNewSale.BackColor = System.Drawing.Color.Transparent
        Me.txtPhoneNumberNewSale.BorderColor = System.Drawing.Color.Silver
        Me.txtPhoneNumberNewSale.BorderRadius = 8
        Me.txtPhoneNumberNewSale.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPhoneNumberNewSale.DefaultText = ""
        Me.txtPhoneNumberNewSale.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPhoneNumberNewSale.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPhoneNumberNewSale.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumberNewSale.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumberNewSale.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumberNewSale.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPhoneNumberNewSale.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumberNewSale.Location = New System.Drawing.Point(353, 225)
        Me.txtPhoneNumberNewSale.Name = "txtPhoneNumberNewSale"
        Me.txtPhoneNumberNewSale.PlaceholderText = ""
        Me.txtPhoneNumberNewSale.ReadOnly = True
        Me.txtPhoneNumberNewSale.SelectedText = ""
        Me.txtPhoneNumberNewSale.Size = New System.Drawing.Size(265, 36)
        Me.txtPhoneNumberNewSale.TabIndex = 77
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.Label5.Location = New System.Drawing.Point(416, 2)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(143, 28)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Fresh New Sale"
        '
        'NewSaleCustomerSearchList
        '
        Me.NewSaleCustomerSearchList.FormattingEnabled = True
        Me.NewSaleCustomerSearchList.Location = New System.Drawing.Point(244, 70)
        Me.NewSaleCustomerSearchList.Name = "NewSaleCustomerSearchList"
        Me.NewSaleCustomerSearchList.Size = New System.Drawing.Size(527, 69)
        Me.NewSaleCustomerSearchList.TabIndex = 19
        '
        'txtNewSaleCustomerSearch
        '
        Me.txtNewSaleCustomerSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtNewSaleCustomerSearch.Animated = True
        Me.txtNewSaleCustomerSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtNewSaleCustomerSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtNewSaleCustomerSearch.BorderRadius = 15
        Me.txtNewSaleCustomerSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtNewSaleCustomerSearch.DefaultText = ""
        Me.txtNewSaleCustomerSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtNewSaleCustomerSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtNewSaleCustomerSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewSaleCustomerSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtNewSaleCustomerSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewSaleCustomerSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtNewSaleCustomerSearch.ForeColor = System.Drawing.Color.Black
        Me.txtNewSaleCustomerSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtNewSaleCustomerSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtNewSaleCustomerSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtNewSaleCustomerSearch.Location = New System.Drawing.Point(230, 34)
        Me.txtNewSaleCustomerSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtNewSaleCustomerSearch.Name = "txtNewSaleCustomerSearch"
        Me.txtNewSaleCustomerSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtNewSaleCustomerSearch.PlaceholderText = "Search"
        Me.txtNewSaleCustomerSearch.SelectedText = ""
        Me.txtNewSaleCustomerSearch.Size = New System.Drawing.Size(554, 34)
        Me.txtNewSaleCustomerSearch.TabIndex = 18
        '
        'RepairOrderSalePanel
        '
        Me.RepairOrderSalePanel.BackColor = System.Drawing.Color.Transparent
        Me.RepairOrderSalePanel.Controls.Add(Me.btnFinishROSale)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label32)
        Me.RepairOrderSalePanel.Controls.Add(Me.vbViewRoMechanic)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label2)
        Me.RepairOrderSalePanel.Controls.Add(Me.ViewROcbAppointmentTime)
        Me.RepairOrderSalePanel.Controls.Add(Me.ViewROViewAppointmentDateTime)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label11)
        Me.RepairOrderSalePanel.Controls.Add(Me.ViewROcbViewAppointmentStatus)
        Me.RepairOrderSalePanel.Controls.Add(Me.RoSaleServiceAndPartsSearchList)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtRoSaleServiceAndPartsSearch)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label13)
        Me.RepairOrderSalePanel.Controls.Add(Me.RtbROServiceAndParts)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label14)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label15)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label16)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtVehicleYearViewRO)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label17)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtVehicleModelViewRO)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label18)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtVehicleMakeViewRO)
        Me.RepairOrderSalePanel.Controls.Add(Me.Label19)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtFullnameViewRO)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtVehiclePlateNumberViewRO)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtPhoneNumberViewRO)
        Me.RepairOrderSalePanel.Controls.Add(Me.lblEdit)
        Me.RepairOrderSalePanel.Controls.Add(Me.RepairOrderSearchList)
        Me.RepairOrderSalePanel.Controls.Add(Me.txtRepairOrderSearch)
        Me.RepairOrderSalePanel.FillColor = System.Drawing.Color.White
        Me.RepairOrderSalePanel.Location = New System.Drawing.Point(12, 75)
        Me.RepairOrderSalePanel.Name = "RepairOrderSalePanel"
        Me.RepairOrderSalePanel.Radius = 15
        Me.RepairOrderSalePanel.ShadowColor = System.Drawing.Color.Black
        Me.RepairOrderSalePanel.Size = New System.Drawing.Size(979, 609)
        Me.RepairOrderSalePanel.TabIndex = 8
        Me.RepairOrderSalePanel.Visible = False
        '
        'btnFinishROSale
        '
        Me.btnFinishROSale.BorderRadius = 17
        Me.btnFinishROSale.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnFinishROSale.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnFinishROSale.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnFinishROSale.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnFinishROSale.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnFinishROSale.FillColor = System.Drawing.Color.DeepSkyBlue
        Me.btnFinishROSale.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnFinishROSale.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnFinishROSale.ForeColor = System.Drawing.Color.White
        Me.btnFinishROSale.Location = New System.Drawing.Point(405, 559)
        Me.btnFinishROSale.Name = "btnFinishROSale"
        Me.btnFinishROSale.Size = New System.Drawing.Size(152, 37)
        Me.btnFinishROSale.TabIndex = 100
        Me.btnFinishROSale.Text = "Finish Sale"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.BackColor = System.Drawing.Color.Transparent
        Me.Label32.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label32.ForeColor = System.Drawing.Color.Black
        Me.Label32.Location = New System.Drawing.Point(679, 366)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(67, 19)
        Me.Label32.TabIndex = 99
        Me.Label32.Text = "Mechanic"
        '
        'vbViewRoMechanic
        '
        Me.vbViewRoMechanic.BackColor = System.Drawing.Color.Transparent
        Me.vbViewRoMechanic.BorderRadius = 8
        Me.vbViewRoMechanic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.vbViewRoMechanic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.vbViewRoMechanic.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.vbViewRoMechanic.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.vbViewRoMechanic.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.vbViewRoMechanic.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.vbViewRoMechanic.ItemHeight = 30
        Me.vbViewRoMechanic.Location = New System.Drawing.Point(670, 379)
        Me.vbViewRoMechanic.Name = "vbViewRoMechanic"
        Me.vbViewRoMechanic.Size = New System.Drawing.Size(264, 36)
        Me.vbViewRoMechanic.TabIndex = 98
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(680, 232)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 19)
        Me.Label2.TabIndex = 97
        Me.Label2.Text = "Time"
        '
        'ViewROcbAppointmentTime
        '
        Me.ViewROcbAppointmentTime.BackColor = System.Drawing.Color.Transparent
        Me.ViewROcbAppointmentTime.BorderRadius = 8
        Me.ViewROcbAppointmentTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ViewROcbAppointmentTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ViewROcbAppointmentTime.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ViewROcbAppointmentTime.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ViewROcbAppointmentTime.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ViewROcbAppointmentTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.ViewROcbAppointmentTime.ItemHeight = 30
        Me.ViewROcbAppointmentTime.Location = New System.Drawing.Point(671, 240)
        Me.ViewROcbAppointmentTime.Margin = New System.Windows.Forms.Padding(2)
        Me.ViewROcbAppointmentTime.Name = "ViewROcbAppointmentTime"
        Me.ViewROcbAppointmentTime.Size = New System.Drawing.Size(264, 36)
        Me.ViewROcbAppointmentTime.TabIndex = 96
        '
        'ViewROViewAppointmentDateTime
        '
        Me.ViewROViewAppointmentDateTime.Animated = True
        Me.ViewROViewAppointmentDateTime.BorderRadius = 8
        Me.ViewROViewAppointmentDateTime.Checked = True
        Me.ViewROViewAppointmentDateTime.FillColor = System.Drawing.Color.White
        Me.ViewROViewAppointmentDateTime.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.ViewROViewAppointmentDateTime.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.ViewROViewAppointmentDateTime.Location = New System.Drawing.Point(670, 175)
        Me.ViewROViewAppointmentDateTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.ViewROViewAppointmentDateTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.ViewROViewAppointmentDateTime.Name = "ViewROViewAppointmentDateTime"
        Me.ViewROViewAppointmentDateTime.Size = New System.Drawing.Size(265, 36)
        Me.ViewROViewAppointmentDateTime.TabIndex = 95
        Me.ViewROViewAppointmentDateTime.UseTransparentBackground = True
        Me.ViewROViewAppointmentDateTime.Value = New Date(2026, 12, 5, 16, 10, 15, 314)
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(680, 294)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(47, 19)
        Me.Label11.TabIndex = 94
        Me.Label11.Text = "Status"
        '
        'ViewROcbViewAppointmentStatus
        '
        Me.ViewROcbViewAppointmentStatus.BackColor = System.Drawing.Color.Transparent
        Me.ViewROcbViewAppointmentStatus.BorderRadius = 8
        Me.ViewROcbViewAppointmentStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ViewROcbViewAppointmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ViewROcbViewAppointmentStatus.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ViewROcbViewAppointmentStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ViewROcbViewAppointmentStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ViewROcbViewAppointmentStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.ViewROcbViewAppointmentStatus.ItemHeight = 30
        Me.ViewROcbViewAppointmentStatus.Location = New System.Drawing.Point(671, 307)
        Me.ViewROcbViewAppointmentStatus.Name = "ViewROcbViewAppointmentStatus"
        Me.ViewROcbViewAppointmentStatus.Size = New System.Drawing.Size(264, 36)
        Me.ViewROcbViewAppointmentStatus.TabIndex = 93
        '
        'RoSaleServiceAndPartsSearchList
        '
        Me.RoSaleServiceAndPartsSearchList.FormattingEnabled = True
        Me.RoSaleServiceAndPartsSearchList.Location = New System.Drawing.Point(362, 388)
        Me.RoSaleServiceAndPartsSearchList.Name = "RoSaleServiceAndPartsSearchList"
        Me.RoSaleServiceAndPartsSearchList.Size = New System.Drawing.Size(248, 43)
        Me.RoSaleServiceAndPartsSearchList.TabIndex = 92
        '
        'txtRoSaleServiceAndPartsSearch
        '
        Me.txtRoSaleServiceAndPartsSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtRoSaleServiceAndPartsSearch.Animated = True
        Me.txtRoSaleServiceAndPartsSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtRoSaleServiceAndPartsSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtRoSaleServiceAndPartsSearch.BorderRadius = 15
        Me.txtRoSaleServiceAndPartsSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRoSaleServiceAndPartsSearch.DefaultText = ""
        Me.txtRoSaleServiceAndPartsSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRoSaleServiceAndPartsSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRoSaleServiceAndPartsSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRoSaleServiceAndPartsSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRoSaleServiceAndPartsSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRoSaleServiceAndPartsSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtRoSaleServiceAndPartsSearch.ForeColor = System.Drawing.Color.Black
        Me.txtRoSaleServiceAndPartsSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRoSaleServiceAndPartsSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtRoSaleServiceAndPartsSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtRoSaleServiceAndPartsSearch.Location = New System.Drawing.Point(342, 353)
        Me.txtRoSaleServiceAndPartsSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRoSaleServiceAndPartsSearch.Name = "txtRoSaleServiceAndPartsSearch"
        Me.txtRoSaleServiceAndPartsSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtRoSaleServiceAndPartsSearch.PlaceholderText = "Search"
        Me.txtRoSaleServiceAndPartsSearch.SelectedText = ""
        Me.txtRoSaleServiceAndPartsSearch.Size = New System.Drawing.Size(285, 34)
        Me.txtRoSaleServiceAndPartsSearch.TabIndex = 91
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(417, 434)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(107, 19)
        Me.Label13.TabIndex = 90
        Me.Label13.Text = "Reason For Visit"
        '
        'RtbROServiceAndParts
        '
        Me.RtbROServiceAndParts.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.RtbROServiceAndParts.Location = New System.Drawing.Point(261, 456)
        Me.RtbROServiceAndParts.Name = "RtbROServiceAndParts"
        Me.RtbROServiceAndParts.Size = New System.Drawing.Size(378, 96)
        Me.RtbROServiceAndParts.TabIndex = 89
        Me.RtbROServiceAndParts.Text = ""
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(67, 162)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(64, 19)
        Me.Label14.TabIndex = 80
        Me.Label14.Text = "Fullname"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(67, 232)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(102, 19)
        Me.Label15.TabIndex = 78
        Me.Label15.Text = "Phone Number"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(359, 294)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(81, 19)
        Me.Label16.TabIndex = 88
        Me.Label16.Text = "Vehicle Year"
        '
        'txtVehicleYearViewRO
        '
        Me.txtVehicleYearViewRO.Animated = True
        Me.txtVehicleYearViewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleYearViewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleYearViewRO.BorderRadius = 8
        Me.txtVehicleYearViewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleYearViewRO.DefaultText = ""
        Me.txtVehicleYearViewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleYearViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleYearViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleYearViewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleYearViewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleYearViewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleYearViewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleYearViewRO.Location = New System.Drawing.Point(352, 307)
        Me.txtVehicleYearViewRO.Name = "txtVehicleYearViewRO"
        Me.txtVehicleYearViewRO.PlaceholderText = ""
        Me.txtVehicleYearViewRO.SelectedText = ""
        Me.txtVehicleYearViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleYearViewRO.TabIndex = 87
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(359, 227)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(94, 19)
        Me.Label17.TabIndex = 86
        Me.Label17.Text = "Vehicle Model"
        '
        'txtVehicleModelViewRO
        '
        Me.txtVehicleModelViewRO.Animated = True
        Me.txtVehicleModelViewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleModelViewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleModelViewRO.BorderRadius = 8
        Me.txtVehicleModelViewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleModelViewRO.DefaultText = ""
        Me.txtVehicleModelViewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleModelViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleModelViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleModelViewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleModelViewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleModelViewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleModelViewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleModelViewRO.Location = New System.Drawing.Point(352, 240)
        Me.txtVehicleModelViewRO.Name = "txtVehicleModelViewRO"
        Me.txtVehicleModelViewRO.PlaceholderText = ""
        Me.txtVehicleModelViewRO.SelectedText = ""
        Me.txtVehicleModelViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleModelViewRO.TabIndex = 85
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label18.ForeColor = System.Drawing.Color.Black
        Me.Label18.Location = New System.Drawing.Point(359, 162)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(89, 19)
        Me.Label18.TabIndex = 84
        Me.Label18.Text = "Vehicle Make"
        '
        'txtVehicleMakeViewRO
        '
        Me.txtVehicleMakeViewRO.Animated = True
        Me.txtVehicleMakeViewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleMakeViewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleMakeViewRO.BorderRadius = 8
        Me.txtVehicleMakeViewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleMakeViewRO.DefaultText = ""
        Me.txtVehicleMakeViewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleMakeViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleMakeViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleMakeViewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleMakeViewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleMakeViewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleMakeViewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleMakeViewRO.Location = New System.Drawing.Point(352, 175)
        Me.txtVehicleMakeViewRO.Name = "txtVehicleMakeViewRO"
        Me.txtVehicleMakeViewRO.PlaceholderText = ""
        Me.txtVehicleMakeViewRO.SelectedText = ""
        Me.txtVehicleMakeViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleMakeViewRO.TabIndex = 83
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(67, 295)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(93, 19)
        Me.Label19.TabIndex = 82
        Me.Label19.Text = "Plate Number"
        '
        'txtFullnameViewRO
        '
        Me.txtFullnameViewRO.Animated = True
        Me.txtFullnameViewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtFullnameViewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtFullnameViewRO.BorderRadius = 8
        Me.txtFullnameViewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFullnameViewRO.DefaultText = ""
        Me.txtFullnameViewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFullnameViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFullnameViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullnameViewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullnameViewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullnameViewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFullnameViewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullnameViewRO.Location = New System.Drawing.Point(60, 175)
        Me.txtFullnameViewRO.Name = "txtFullnameViewRO"
        Me.txtFullnameViewRO.PlaceholderText = ""
        Me.txtFullnameViewRO.ReadOnly = True
        Me.txtFullnameViewRO.SelectedText = ""
        Me.txtFullnameViewRO.Size = New System.Drawing.Size(265, 37)
        Me.txtFullnameViewRO.TabIndex = 79
        '
        'txtVehiclePlateNumberViewRO
        '
        Me.txtVehiclePlateNumberViewRO.Animated = True
        Me.txtVehiclePlateNumberViewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehiclePlateNumberViewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehiclePlateNumberViewRO.BorderRadius = 8
        Me.txtVehiclePlateNumberViewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehiclePlateNumberViewRO.DefaultText = ""
        Me.txtVehiclePlateNumberViewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehiclePlateNumberViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehiclePlateNumberViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehiclePlateNumberViewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehiclePlateNumberViewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehiclePlateNumberViewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehiclePlateNumberViewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehiclePlateNumberViewRO.Location = New System.Drawing.Point(60, 307)
        Me.txtVehiclePlateNumberViewRO.Name = "txtVehiclePlateNumberViewRO"
        Me.txtVehiclePlateNumberViewRO.PlaceholderText = ""
        Me.txtVehiclePlateNumberViewRO.SelectedText = ""
        Me.txtVehiclePlateNumberViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehiclePlateNumberViewRO.TabIndex = 81
        '
        'txtPhoneNumberViewRO
        '
        Me.txtPhoneNumberViewRO.Animated = True
        Me.txtPhoneNumberViewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtPhoneNumberViewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtPhoneNumberViewRO.BorderRadius = 8
        Me.txtPhoneNumberViewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPhoneNumberViewRO.DefaultText = ""
        Me.txtPhoneNumberViewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPhoneNumberViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPhoneNumberViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumberViewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumberViewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumberViewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPhoneNumberViewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumberViewRO.Location = New System.Drawing.Point(60, 240)
        Me.txtPhoneNumberViewRO.Name = "txtPhoneNumberViewRO"
        Me.txtPhoneNumberViewRO.PlaceholderText = ""
        Me.txtPhoneNumberViewRO.ReadOnly = True
        Me.txtPhoneNumberViewRO.SelectedText = ""
        Me.txtPhoneNumberViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtPhoneNumberViewRO.TabIndex = 77
        '
        'lblEdit
        '
        Me.lblEdit.AutoSize = True
        Me.lblEdit.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblEdit.Location = New System.Drawing.Point(373, 2)
        Me.lblEdit.Name = "lblEdit"
        Me.lblEdit.Size = New System.Drawing.Size(220, 28)
        Me.lblEdit.TabIndex = 9
        Me.lblEdit.Text = "Search For Repair Order"
        '
        'RepairOrderSearchList
        '
        Me.RepairOrderSearchList.FormattingEnabled = True
        Me.RepairOrderSearchList.Location = New System.Drawing.Point(244, 70)
        Me.RepairOrderSearchList.Name = "RepairOrderSearchList"
        Me.RepairOrderSearchList.Size = New System.Drawing.Size(527, 69)
        Me.RepairOrderSearchList.TabIndex = 19
        '
        'txtRepairOrderSearch
        '
        Me.txtRepairOrderSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtRepairOrderSearch.Animated = True
        Me.txtRepairOrderSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtRepairOrderSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtRepairOrderSearch.BorderRadius = 15
        Me.txtRepairOrderSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRepairOrderSearch.DefaultText = ""
        Me.txtRepairOrderSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRepairOrderSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRepairOrderSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRepairOrderSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRepairOrderSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRepairOrderSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtRepairOrderSearch.ForeColor = System.Drawing.Color.Black
        Me.txtRepairOrderSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRepairOrderSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtRepairOrderSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtRepairOrderSearch.Location = New System.Drawing.Point(230, 34)
        Me.txtRepairOrderSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtRepairOrderSearch.Name = "txtRepairOrderSearch"
        Me.txtRepairOrderSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtRepairOrderSearch.PlaceholderText = "Search"
        Me.txtRepairOrderSearch.SelectedText = ""
        Me.txtRepairOrderSearch.Size = New System.Drawing.Size(554, 34)
        Me.txtRepairOrderSearch.TabIndex = 18
        '
        'TopPanel
        '
        Me.TopPanel.Controls.Add(Me.Label10)
        Me.TopPanel.Controls.Add(Me.btnExit)
        Me.TopPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.TopPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TopPanel.Location = New System.Drawing.Point(0, 0)
        Me.TopPanel.Name = "TopPanel"
        Me.TopPanel.Size = New System.Drawing.Size(1004, 24)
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
        Me.Label10.Size = New System.Drawing.Size(33, 15)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Sales"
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
        Me.btnExit.Location = New System.Drawing.Point(972, 0)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Size = New System.Drawing.Size(34, 21)
        Me.btnExit.TabIndex = 0
        Me.btnExit.UseTransparentBackground = True
        '
        'ReceiptPanel
        '
        Me.ReceiptPanel.BackColor = System.Drawing.Color.White
        Me.ReceiptPanel.Controls.Add(Me.btnDontPrintReceipt)
        Me.ReceiptPanel.Controls.Add(Me.btnPrintReceipt)
        Me.ReceiptPanel.Controls.Add(Me.Label6)
        Me.ReceiptPanel.Location = New System.Drawing.Point(376, 342)
        Me.ReceiptPanel.Name = "ReceiptPanel"
        Me.ReceiptPanel.Size = New System.Drawing.Size(248, 90)
        Me.ReceiptPanel.TabIndex = 101
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.Label6.Location = New System.Drawing.Point(66, 2)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(122, 28)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Print Receipt"
        '
        'btnPrintReceipt
        '
        Me.btnPrintReceipt.Animated = True
        Me.btnPrintReceipt.BackColor = System.Drawing.Color.Transparent
        Me.btnPrintReceipt.BorderRadius = 17
        Me.btnPrintReceipt.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnPrintReceipt.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnPrintReceipt.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnPrintReceipt.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnPrintReceipt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnPrintReceipt.FillColor = System.Drawing.Color.DeepSkyBlue
        Me.btnPrintReceipt.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnPrintReceipt.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnPrintReceipt.ForeColor = System.Drawing.Color.White
        Me.btnPrintReceipt.Location = New System.Drawing.Point(23, 40)
        Me.btnPrintReceipt.Name = "btnPrintReceipt"
        Me.btnPrintReceipt.Size = New System.Drawing.Size(100, 39)
        Me.btnPrintReceipt.TabIndex = 11
        Me.btnPrintReceipt.Text = "Yes"
        Me.btnPrintReceipt.UseTransparentBackground = True
        '
        'btnDontPrintReceipt
        '
        Me.btnDontPrintReceipt.Animated = True
        Me.btnDontPrintReceipt.BackColor = System.Drawing.Color.Transparent
        Me.btnDontPrintReceipt.BorderRadius = 17
        Me.btnDontPrintReceipt.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDontPrintReceipt.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDontPrintReceipt.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDontPrintReceipt.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDontPrintReceipt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDontPrintReceipt.FillColor = System.Drawing.Color.DeepSkyBlue
        Me.btnDontPrintReceipt.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnDontPrintReceipt.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnDontPrintReceipt.ForeColor = System.Drawing.Color.White
        Me.btnDontPrintReceipt.Location = New System.Drawing.Point(129, 40)
        Me.btnDontPrintReceipt.Name = "btnDontPrintReceipt"
        Me.btnDontPrintReceipt.Size = New System.Drawing.Size(100, 39)
        Me.btnDontPrintReceipt.TabIndex = 12
        Me.btnDontPrintReceipt.Text = "No"
        Me.btnDontPrintReceipt.UseTransparentBackground = True
        '
        'FrmSales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1004, 694)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmSales"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmSales"
        Me.MainPanel.ResumeLayout(False)
        Me.NewSalePanel.ResumeLayout(False)
        Me.NewSalePanel.PerformLayout()
        Me.RepairOrderSalePanel.ResumeLayout(False)
        Me.RepairOrderSalePanel.PerformLayout()
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.ReceiptPanel.ResumeLayout(False)
        Me.ReceiptPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents RepairOrderSalePanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents RepairOrderSearchList As ListBox
    Friend WithEvents txtRepairOrderSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnROSale As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblEdit As Label
    Friend WithEvents btnNewSale As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnFinishROSale As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label32 As Label
    Friend WithEvents vbViewRoMechanic As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ViewROcbAppointmentTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents ViewROViewAppointmentDateTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label11 As Label
    Friend WithEvents ViewROcbViewAppointmentStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents RoSaleServiceAndPartsSearchList As ListBox
    Friend WithEvents txtRoSaleServiceAndPartsSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents RtbROServiceAndParts As RichTextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents txtVehicleYearViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtVehicleModelViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtVehicleMakeViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtFullnameViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtVehiclePlateNumberViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPhoneNumberViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents NewSalePanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnNewSaleSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents NewSaleServiceAndPartsSearchList As ListBox
    Friend WithEvents txtNewSaleServiceAndPartsSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents RtbNewSaleServiceAndParts As RichTextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtFullnameNewSale As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtPhoneNumberNewSale As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents NewSaleCustomerSearchList As ListBox
    Friend WithEvents txtNewSaleCustomerSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents ReceiptPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents btnDontPrintReceipt As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnPrintReceipt As Guna.UI2.WinForms.Guna2GradientButton
End Class
