<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDashboard))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.QuickActionsPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnNewSale = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnNewRO = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddNewVehicle = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddPartsStock = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddSpareParts = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnBookAppointment = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAssignMechanic = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddCustomer = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblQuickActions = New System.Windows.Forms.Label()
        Me.lblDateTime = New System.Windows.Forms.Label()
        Me.CarsinBayPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.lblNoVehiclesInBay = New System.Windows.Forms.Label()
        Me.lblVehiclesinbay = New System.Windows.Forms.Label()
        Me.TodaysAppointmentsPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.lblNoTdyAppt = New System.Windows.Forms.Label()
        Me.lblTodaysAppointments = New System.Windows.Forms.Label()
        Me.btnOpenAccount = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.SideNavPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnSales = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnFinancial = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnMechanics = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnReplacementParts = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnRepairOrders = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnServices = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.picLogo = New Guna.UI2.WinForms.Guna2PictureBox()
        Me.lblVersion = New System.Windows.Forms.Label()
        Me.btnUsers = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnSettings = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAppointments = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnVehicles = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnCustomers = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnMinimize = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.btnMaximize = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.tmr = New System.Windows.Forms.Timer(Me.components)
        Me.MainPanel.SuspendLayout()
        Me.QuickActionsPanel.SuspendLayout()
        Me.CarsinBayPanel.SuspendLayout()
        Me.TodaysAppointmentsPanel.SuspendLayout()
        Me.SideNavPanel.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TopPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.lblDate)
        Me.MainPanel.Controls.Add(Me.QuickActionsPanel)
        Me.MainPanel.Controls.Add(Me.lblDateTime)
        Me.MainPanel.Controls.Add(Me.CarsinBayPanel)
        Me.MainPanel.Controls.Add(Me.TodaysAppointmentsPanel)
        Me.MainPanel.Controls.Add(Me.btnOpenAccount)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.White
        Me.MainPanel.FillColor2 = System.Drawing.Color.White
        Me.MainPanel.Location = New System.Drawing.Point(0, 0)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1625, 890)
        Me.MainPanel.TabIndex = 0
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.BackColor = System.Drawing.Color.Transparent
        Me.lblDate.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.lblDate.ForeColor = System.Drawing.Color.White
        Me.lblDate.Location = New System.Drawing.Point(1294, 838)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(80, 41)
        Me.lblDate.TabIndex = 13
        Me.lblDate.Text = "Date"
        '
        'QuickActionsPanel
        '
        Me.QuickActionsPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.QuickActionsPanel.BackColor = System.Drawing.Color.Transparent
        Me.QuickActionsPanel.Controls.Add(Me.btnNewSale)
        Me.QuickActionsPanel.Controls.Add(Me.btnNewRO)
        Me.QuickActionsPanel.Controls.Add(Me.btnAddNewVehicle)
        Me.QuickActionsPanel.Controls.Add(Me.btnAddPartsStock)
        Me.QuickActionsPanel.Controls.Add(Me.btnAddSpareParts)
        Me.QuickActionsPanel.Controls.Add(Me.btnBookAppointment)
        Me.QuickActionsPanel.Controls.Add(Me.btnAssignMechanic)
        Me.QuickActionsPanel.Controls.Add(Me.btnAddCustomer)
        Me.QuickActionsPanel.Controls.Add(Me.lblQuickActions)
        Me.QuickActionsPanel.FillColor = System.Drawing.Color.Teal
        Me.QuickActionsPanel.Location = New System.Drawing.Point(257, 92)
        Me.QuickActionsPanel.Name = "QuickActionsPanel"
        Me.QuickActionsPanel.Radius = 15
        Me.QuickActionsPanel.ShadowColor = System.Drawing.Color.Black
        Me.QuickActionsPanel.ShadowShift = 15
        Me.QuickActionsPanel.Size = New System.Drawing.Size(1251, 445)
        Me.QuickActionsPanel.TabIndex = 4
        '
        'btnNewSale
        '
        Me.btnNewSale.BorderColor = System.Drawing.Color.Silver
        Me.btnNewSale.BorderRadius = 25
        Me.btnNewSale.BorderThickness = 2
        Me.btnNewSale.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNewSale.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnNewSale.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnNewSale.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewSale.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewSale.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnNewSale.FillColor = System.Drawing.Color.CadetBlue
        Me.btnNewSale.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnNewSale.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnNewSale.ForeColor = System.Drawing.Color.White
        Me.btnNewSale.Image = Global.VbFinalProject.My.Resources.Resources.sales
        Me.btnNewSale.ImageOffset = New System.Drawing.Point(-2, -7)
        Me.btnNewSale.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnNewSale.Location = New System.Drawing.Point(914, 257)
        Me.btnNewSale.Name = "btnNewSale"
        Me.btnNewSale.Size = New System.Drawing.Size(218, 132)
        Me.btnNewSale.TabIndex = 15
        Me.btnNewSale.Text = "Fresh Sale"
        Me.btnNewSale.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnNewSale.TextOffset = New System.Drawing.Point(-24, 45)
        '
        'btnNewRO
        '
        Me.btnNewRO.BorderColor = System.Drawing.Color.Silver
        Me.btnNewRO.BorderRadius = 25
        Me.btnNewRO.BorderThickness = 2
        Me.btnNewRO.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNewRO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnNewRO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewRO.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnNewRO.FillColor = System.Drawing.Color.CadetBlue
        Me.btnNewRO.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnNewRO.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnNewRO.ForeColor = System.Drawing.Color.White
        Me.btnNewRO.Image = Global.VbFinalProject.My.Resources.Resources.repair_orders
        Me.btnNewRO.ImageOffset = New System.Drawing.Point(8, -7)
        Me.btnNewRO.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnNewRO.Location = New System.Drawing.Point(652, 257)
        Me.btnNewRO.Name = "btnNewRO"
        Me.btnNewRO.Size = New System.Drawing.Size(218, 132)
        Me.btnNewRO.TabIndex = 14
        Me.btnNewRO.Text = "New Repair Order"
        Me.btnNewRO.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnNewRO.TextOffset = New System.Drawing.Point(-7, 45)
        '
        'btnAddNewVehicle
        '
        Me.btnAddNewVehicle.BorderColor = System.Drawing.Color.Silver
        Me.btnAddNewVehicle.BorderRadius = 25
        Me.btnAddNewVehicle.BorderThickness = 2
        Me.btnAddNewVehicle.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddNewVehicle.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewVehicle.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewVehicle.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewVehicle.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewVehicle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddNewVehicle.FillColor = System.Drawing.Color.CadetBlue
        Me.btnAddNewVehicle.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnAddNewVehicle.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnAddNewVehicle.ForeColor = System.Drawing.Color.White
        Me.btnAddNewVehicle.Image = Global.VbFinalProject.My.Resources.Resources.electric_car
        Me.btnAddNewVehicle.ImageOffset = New System.Drawing.Point(1, -7)
        Me.btnAddNewVehicle.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnAddNewVehicle.Location = New System.Drawing.Point(391, 257)
        Me.btnAddNewVehicle.Name = "btnAddNewVehicle"
        Me.btnAddNewVehicle.Size = New System.Drawing.Size(218, 132)
        Me.btnAddNewVehicle.TabIndex = 13
        Me.btnAddNewVehicle.Text = "Add New Vehicle"
        Me.btnAddNewVehicle.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnAddNewVehicle.TextOffset = New System.Drawing.Point(-9, 45)
        '
        'btnAddPartsStock
        '
        Me.btnAddPartsStock.BorderColor = System.Drawing.Color.Silver
        Me.btnAddPartsStock.BorderRadius = 25
        Me.btnAddPartsStock.BorderThickness = 2
        Me.btnAddPartsStock.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddPartsStock.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPartsStock.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPartsStock.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddPartsStock.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddPartsStock.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddPartsStock.FillColor = System.Drawing.Color.CadetBlue
        Me.btnAddPartsStock.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnAddPartsStock.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnAddPartsStock.ForeColor = System.Drawing.Color.White
        Me.btnAddPartsStock.Image = Global.VbFinalProject.My.Resources.Resources.parts_stock
        Me.btnAddPartsStock.ImageOffset = New System.Drawing.Point(1, -7)
        Me.btnAddPartsStock.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnAddPartsStock.Location = New System.Drawing.Point(129, 257)
        Me.btnAddPartsStock.Name = "btnAddPartsStock"
        Me.btnAddPartsStock.Size = New System.Drawing.Size(218, 132)
        Me.btnAddPartsStock.TabIndex = 12
        Me.btnAddPartsStock.Text = "Add Parts Stock"
        Me.btnAddPartsStock.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnAddPartsStock.TextOffset = New System.Drawing.Point(-13, 45)
        '
        'btnAddSpareParts
        '
        Me.btnAddSpareParts.BorderColor = System.Drawing.Color.Silver
        Me.btnAddSpareParts.BorderRadius = 25
        Me.btnAddSpareParts.BorderThickness = 2
        Me.btnAddSpareParts.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddSpareParts.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddSpareParts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddSpareParts.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddSpareParts.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddSpareParts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddSpareParts.FillColor = System.Drawing.Color.CadetBlue
        Me.btnAddSpareParts.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnAddSpareParts.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnAddSpareParts.ForeColor = System.Drawing.Color.White
        Me.btnAddSpareParts.Image = Global.VbFinalProject.My.Resources.Resources.spareparts2
        Me.btnAddSpareParts.ImageOffset = New System.Drawing.Point(1, -7)
        Me.btnAddSpareParts.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnAddSpareParts.Location = New System.Drawing.Point(914, 101)
        Me.btnAddSpareParts.Name = "btnAddSpareParts"
        Me.btnAddSpareParts.Size = New System.Drawing.Size(218, 132)
        Me.btnAddSpareParts.TabIndex = 11
        Me.btnAddSpareParts.Text = "Add Spare Parts"
        Me.btnAddSpareParts.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnAddSpareParts.TextOffset = New System.Drawing.Point(-13, 45)
        '
        'btnBookAppointment
        '
        Me.btnBookAppointment.BorderColor = System.Drawing.Color.Silver
        Me.btnBookAppointment.BorderRadius = 25
        Me.btnBookAppointment.BorderThickness = 2
        Me.btnBookAppointment.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBookAppointment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnBookAppointment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnBookAppointment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnBookAppointment.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnBookAppointment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnBookAppointment.FillColor = System.Drawing.Color.CadetBlue
        Me.btnBookAppointment.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnBookAppointment.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnBookAppointment.ForeColor = System.Drawing.Color.White
        Me.btnBookAppointment.Image = Global.VbFinalProject.My.Resources.Resources.schedule
        Me.btnBookAppointment.ImageOffset = New System.Drawing.Point(1, -7)
        Me.btnBookAppointment.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnBookAppointment.Location = New System.Drawing.Point(649, 101)
        Me.btnBookAppointment.Name = "btnBookAppointment"
        Me.btnBookAppointment.Size = New System.Drawing.Size(218, 132)
        Me.btnBookAppointment.TabIndex = 10
        Me.btnBookAppointment.Text = "Book Appointment"
        Me.btnBookAppointment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnBookAppointment.TextOffset = New System.Drawing.Point(-6, 45)
        '
        'btnAssignMechanic
        '
        Me.btnAssignMechanic.BorderColor = System.Drawing.Color.Silver
        Me.btnAssignMechanic.BorderRadius = 25
        Me.btnAssignMechanic.BorderThickness = 2
        Me.btnAssignMechanic.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAssignMechanic.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAssignMechanic.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAssignMechanic.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAssignMechanic.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAssignMechanic.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAssignMechanic.FillColor = System.Drawing.Color.CadetBlue
        Me.btnAssignMechanic.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnAssignMechanic.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnAssignMechanic.ForeColor = System.Drawing.Color.White
        Me.btnAssignMechanic.Image = Global.VbFinalProject.My.Resources.Resources.mechanics
        Me.btnAssignMechanic.ImageOffset = New System.Drawing.Point(1, -7)
        Me.btnAssignMechanic.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnAssignMechanic.Location = New System.Drawing.Point(387, 101)
        Me.btnAssignMechanic.Name = "btnAssignMechanic"
        Me.btnAssignMechanic.Size = New System.Drawing.Size(218, 132)
        Me.btnAssignMechanic.TabIndex = 9
        Me.btnAssignMechanic.Text = "Assign Mechanic"
        Me.btnAssignMechanic.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnAssignMechanic.TextOffset = New System.Drawing.Point(-9, 45)
        '
        'btnAddCustomer
        '
        Me.btnAddCustomer.BorderColor = System.Drawing.Color.Silver
        Me.btnAddCustomer.BorderRadius = 25
        Me.btnAddCustomer.BorderThickness = 2
        Me.btnAddCustomer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAddCustomer.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddCustomer.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddCustomer.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddCustomer.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddCustomer.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddCustomer.FillColor = System.Drawing.Color.CadetBlue
        Me.btnAddCustomer.FillColor2 = System.Drawing.Color.MediumPurple
        Me.btnAddCustomer.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.btnAddCustomer.ForeColor = System.Drawing.Color.White
        Me.btnAddCustomer.Image = Global.VbFinalProject.My.Resources.Resources.userimg
        Me.btnAddCustomer.ImageOffset = New System.Drawing.Point(1, -7)
        Me.btnAddCustomer.ImageSize = New System.Drawing.Size(80, 80)
        Me.btnAddCustomer.Location = New System.Drawing.Point(129, 101)
        Me.btnAddCustomer.Name = "btnAddCustomer"
        Me.btnAddCustomer.Size = New System.Drawing.Size(218, 132)
        Me.btnAddCustomer.TabIndex = 1
        Me.btnAddCustomer.Text = "Add New Customer"
        Me.btnAddCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnAddCustomer.TextOffset = New System.Drawing.Point(-3, 45)
        '
        'lblQuickActions
        '
        Me.lblQuickActions.AutoSize = True
        Me.lblQuickActions.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.lblQuickActions.ForeColor = System.Drawing.Color.White
        Me.lblQuickActions.Location = New System.Drawing.Point(36, 46)
        Me.lblQuickActions.Name = "lblQuickActions"
        Me.lblQuickActions.Size = New System.Drawing.Size(200, 41)
        Me.lblQuickActions.TabIndex = 0
        Me.lblQuickActions.Text = "Quick Actions"
        '
        'lblDateTime
        '
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.BackColor = System.Drawing.Color.Transparent
        Me.lblDateTime.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.lblDateTime.ForeColor = System.Drawing.Color.White
        Me.lblDateTime.Location = New System.Drawing.Point(1443, 838)
        Me.lblDateTime.Name = "lblDateTime"
        Me.lblDateTime.Size = New System.Drawing.Size(83, 41)
        Me.lblDateTime.TabIndex = 12
        Me.lblDateTime.Text = "Time"
        '
        'CarsinBayPanel
        '
        Me.CarsinBayPanel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CarsinBayPanel.BackColor = System.Drawing.Color.Transparent
        Me.CarsinBayPanel.Controls.Add(Me.lblNoVehiclesInBay)
        Me.CarsinBayPanel.Controls.Add(Me.lblVehiclesinbay)
        Me.CarsinBayPanel.FillColor = System.Drawing.Color.Teal
        Me.CarsinBayPanel.Location = New System.Drawing.Point(906, 544)
        Me.CarsinBayPanel.Name = "CarsinBayPanel"
        Me.CarsinBayPanel.Radius = 15
        Me.CarsinBayPanel.ShadowColor = System.Drawing.Color.Black
        Me.CarsinBayPanel.ShadowShift = 15
        Me.CarsinBayPanel.Size = New System.Drawing.Size(532, 256)
        Me.CarsinBayPanel.TabIndex = 3
        '
        'lblNoVehiclesInBay
        '
        Me.lblNoVehiclesInBay.AutoSize = True
        Me.lblNoVehiclesInBay.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.lblNoVehiclesInBay.ForeColor = System.Drawing.Color.White
        Me.lblNoVehiclesInBay.Location = New System.Drawing.Point(36, 104)
        Me.lblNoVehiclesInBay.Name = "lblNoVehiclesInBay"
        Me.lblNoVehiclesInBay.Size = New System.Drawing.Size(124, 41)
        Me.lblNoVehiclesInBay.TabIndex = 1
        Me.lblNoVehiclesInBay.Text = "# in bay"
        '
        'lblVehiclesinbay
        '
        Me.lblVehiclesinbay.AutoSize = True
        Me.lblVehiclesinbay.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.lblVehiclesinbay.ForeColor = System.Drawing.Color.White
        Me.lblVehiclesinbay.Location = New System.Drawing.Point(36, 34)
        Me.lblVehiclesinbay.Name = "lblVehiclesinbay"
        Me.lblVehiclesinbay.Size = New System.Drawing.Size(240, 41)
        Me.lblVehiclesinbay.TabIndex = 0
        Me.lblVehiclesinbay.Text = "Vehicles In Bay :-"
        '
        'TodaysAppointmentsPanel
        '
        Me.TodaysAppointmentsPanel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TodaysAppointmentsPanel.BackColor = System.Drawing.Color.Transparent
        Me.TodaysAppointmentsPanel.Controls.Add(Me.lblNoTdyAppt)
        Me.TodaysAppointmentsPanel.Controls.Add(Me.lblTodaysAppointments)
        Me.TodaysAppointmentsPanel.FillColor = System.Drawing.Color.Teal
        Me.TodaysAppointmentsPanel.Location = New System.Drawing.Point(300, 544)
        Me.TodaysAppointmentsPanel.Name = "TodaysAppointmentsPanel"
        Me.TodaysAppointmentsPanel.Radius = 15
        Me.TodaysAppointmentsPanel.ShadowColor = System.Drawing.Color.Black
        Me.TodaysAppointmentsPanel.ShadowShift = 15
        Me.TodaysAppointmentsPanel.Size = New System.Drawing.Size(513, 256)
        Me.TodaysAppointmentsPanel.TabIndex = 2
        '
        'lblNoTdyAppt
        '
        Me.lblNoTdyAppt.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNoTdyAppt.AutoSize = True
        Me.lblNoTdyAppt.Font = New System.Drawing.Font("Segoe UI", 18.5!)
        Me.lblNoTdyAppt.ForeColor = System.Drawing.Color.White
        Me.lblNoTdyAppt.Location = New System.Drawing.Point(29, 79)
        Me.lblNoTdyAppt.Name = "lblNoTdyAppt"
        Me.lblNoTdyAppt.Size = New System.Drawing.Size(88, 35)
        Me.lblNoTdyAppt.TabIndex = 1
        Me.lblNoTdyAppt.Text = "# appt"
        '
        'lblTodaysAppointments
        '
        Me.lblTodaysAppointments.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTodaysAppointments.AutoSize = True
        Me.lblTodaysAppointments.Font = New System.Drawing.Font("Segoe UI", 20.0!)
        Me.lblTodaysAppointments.ForeColor = System.Drawing.Color.White
        Me.lblTodaysAppointments.Location = New System.Drawing.Point(28, 34)
        Me.lblTodaysAppointments.Name = "lblTodaysAppointments"
        Me.lblTodaysAppointments.Size = New System.Drawing.Size(273, 37)
        Me.lblTodaysAppointments.TabIndex = 0
        Me.lblTodaysAppointments.Text = "Todays Appointments"
        '
        'btnOpenAccount
        '
        Me.btnOpenAccount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnOpenAccount.Animated = True
        Me.btnOpenAccount.BackColor = System.Drawing.Color.Transparent
        Me.btnOpenAccount.BorderRadius = 15
        Me.btnOpenAccount.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnOpenAccount.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnOpenAccount.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnOpenAccount.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnOpenAccount.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnOpenAccount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnOpenAccount.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.btnOpenAccount.ForeColor = System.Drawing.Color.White
        Me.btnOpenAccount.Image = Global.VbFinalProject.My.Resources.Resources.userimg
        Me.btnOpenAccount.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnOpenAccount.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnOpenAccount.Location = New System.Drawing.Point(1480, 36)
        Me.btnOpenAccount.Name = "btnOpenAccount"
        Me.btnOpenAccount.Size = New System.Drawing.Size(117, 37)
        Me.btnOpenAccount.TabIndex = 1
        Me.btnOpenAccount.Text = "Account"
        Me.btnOpenAccount.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnOpenAccount.UseTransparentBackground = True
        '
        'SideNavPanel
        '
        Me.SideNavPanel.BorderColor = System.Drawing.Color.Silver
        Me.SideNavPanel.BorderThickness = 2
        Me.SideNavPanel.Controls.Add(Me.btnSales)
        Me.SideNavPanel.Controls.Add(Me.btnFinancial)
        Me.SideNavPanel.Controls.Add(Me.btnMechanics)
        Me.SideNavPanel.Controls.Add(Me.btnReplacementParts)
        Me.SideNavPanel.Controls.Add(Me.btnRepairOrders)
        Me.SideNavPanel.Controls.Add(Me.btnServices)
        Me.SideNavPanel.Controls.Add(Me.picLogo)
        Me.SideNavPanel.Controls.Add(Me.lblVersion)
        Me.SideNavPanel.Controls.Add(Me.btnUsers)
        Me.SideNavPanel.Controls.Add(Me.btnSettings)
        Me.SideNavPanel.Controls.Add(Me.btnAppointments)
        Me.SideNavPanel.Controls.Add(Me.btnVehicles)
        Me.SideNavPanel.Controls.Add(Me.btnCustomers)
        Me.SideNavPanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.SideNavPanel.FillColor = System.Drawing.Color.LightSkyBlue
        Me.SideNavPanel.FillColor2 = System.Drawing.Color.DodgerBlue
        Me.SideNavPanel.Location = New System.Drawing.Point(0, 0)
        Me.SideNavPanel.Name = "SideNavPanel"
        Me.SideNavPanel.Size = New System.Drawing.Size(200, 890)
        Me.SideNavPanel.TabIndex = 0
        '
        'btnSales
        '
        Me.btnSales.Animated = True
        Me.btnSales.BackColor = System.Drawing.Color.Transparent
        Me.btnSales.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnSales.BorderRadius = 15
        Me.btnSales.BorderThickness = 2
        Me.btnSales.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSales.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSales.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSales.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSales.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSales.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSales.FillColor2 = System.Drawing.Color.Teal
        Me.btnSales.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSales.ForeColor = System.Drawing.Color.White
        Me.btnSales.Image = Global.VbFinalProject.My.Resources.Resources.sales
        Me.btnSales.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSales.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnSales.Location = New System.Drawing.Point(12, 488)
        Me.btnSales.Name = "btnSales"
        Me.btnSales.Size = New System.Drawing.Size(180, 45)
        Me.btnSales.TabIndex = 14
        Me.btnSales.Text = "Sales"
        Me.btnSales.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSales.UseTransparentBackground = True
        '
        'btnFinancial
        '
        Me.btnFinancial.Animated = True
        Me.btnFinancial.BackColor = System.Drawing.Color.Transparent
        Me.btnFinancial.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnFinancial.BorderRadius = 15
        Me.btnFinancial.BorderThickness = 2
        Me.btnFinancial.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFinancial.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnFinancial.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnFinancial.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnFinancial.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnFinancial.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnFinancial.FillColor2 = System.Drawing.Color.Teal
        Me.btnFinancial.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFinancial.ForeColor = System.Drawing.Color.White
        Me.btnFinancial.Image = Global.VbFinalProject.My.Resources.Resources.financial
        Me.btnFinancial.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnFinancial.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnFinancial.Location = New System.Drawing.Point(12, 704)
        Me.btnFinancial.Name = "btnFinancial"
        Me.btnFinancial.Size = New System.Drawing.Size(180, 45)
        Me.btnFinancial.TabIndex = 13
        Me.btnFinancial.Text = "Financial"
        Me.btnFinancial.UseTransparentBackground = True
        '
        'btnMechanics
        '
        Me.btnMechanics.Animated = True
        Me.btnMechanics.BackColor = System.Drawing.Color.Transparent
        Me.btnMechanics.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnMechanics.BorderRadius = 15
        Me.btnMechanics.BorderThickness = 2
        Me.btnMechanics.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMechanics.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnMechanics.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnMechanics.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnMechanics.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnMechanics.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnMechanics.FillColor2 = System.Drawing.Color.Teal
        Me.btnMechanics.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMechanics.ForeColor = System.Drawing.Color.White
        Me.btnMechanics.Image = Global.VbFinalProject.My.Resources.Resources.mechanics
        Me.btnMechanics.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnMechanics.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnMechanics.Location = New System.Drawing.Point(12, 436)
        Me.btnMechanics.Name = "btnMechanics"
        Me.btnMechanics.Size = New System.Drawing.Size(180, 45)
        Me.btnMechanics.TabIndex = 12
        Me.btnMechanics.Text = "Mechanics"
        Me.btnMechanics.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnMechanics.UseTransparentBackground = True
        '
        'btnReplacementParts
        '
        Me.btnReplacementParts.Animated = True
        Me.btnReplacementParts.BackColor = System.Drawing.Color.Transparent
        Me.btnReplacementParts.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnReplacementParts.BorderRadius = 15
        Me.btnReplacementParts.BorderThickness = 2
        Me.btnReplacementParts.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReplacementParts.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnReplacementParts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnReplacementParts.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnReplacementParts.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnReplacementParts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnReplacementParts.FillColor2 = System.Drawing.Color.Teal
        Me.btnReplacementParts.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReplacementParts.ForeColor = System.Drawing.Color.White
        Me.btnReplacementParts.Image = Global.VbFinalProject.My.Resources.Resources.spareparts
        Me.btnReplacementParts.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnReplacementParts.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnReplacementParts.Location = New System.Drawing.Point(12, 385)
        Me.btnReplacementParts.Name = "btnReplacementParts"
        Me.btnReplacementParts.Size = New System.Drawing.Size(180, 45)
        Me.btnReplacementParts.TabIndex = 11
        Me.btnReplacementParts.Text = "Replacement Parts"
        Me.btnReplacementParts.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnReplacementParts.UseTransparentBackground = True
        '
        'btnRepairOrders
        '
        Me.btnRepairOrders.Animated = True
        Me.btnRepairOrders.BackColor = System.Drawing.Color.Transparent
        Me.btnRepairOrders.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnRepairOrders.BorderRadius = 15
        Me.btnRepairOrders.BorderThickness = 2
        Me.btnRepairOrders.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRepairOrders.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnRepairOrders.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnRepairOrders.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRepairOrders.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnRepairOrders.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnRepairOrders.FillColor2 = System.Drawing.Color.Teal
        Me.btnRepairOrders.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRepairOrders.ForeColor = System.Drawing.Color.White
        Me.btnRepairOrders.Image = Global.VbFinalProject.My.Resources.Resources.repair_orders
        Me.btnRepairOrders.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnRepairOrders.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnRepairOrders.Location = New System.Drawing.Point(12, 334)
        Me.btnRepairOrders.Name = "btnRepairOrders"
        Me.btnRepairOrders.Size = New System.Drawing.Size(180, 45)
        Me.btnRepairOrders.TabIndex = 10
        Me.btnRepairOrders.Text = "Repair Orders"
        Me.btnRepairOrders.UseTransparentBackground = True
        '
        'btnServices
        '
        Me.btnServices.Animated = True
        Me.btnServices.BackColor = System.Drawing.Color.Transparent
        Me.btnServices.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnServices.BorderRadius = 15
        Me.btnServices.BorderThickness = 2
        Me.btnServices.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnServices.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnServices.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnServices.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnServices.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnServices.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnServices.FillColor2 = System.Drawing.Color.Teal
        Me.btnServices.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnServices.ForeColor = System.Drawing.Color.White
        Me.btnServices.Image = Global.VbFinalProject.My.Resources.Resources.services
        Me.btnServices.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnServices.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnServices.Location = New System.Drawing.Point(12, 283)
        Me.btnServices.Name = "btnServices"
        Me.btnServices.Size = New System.Drawing.Size(180, 45)
        Me.btnServices.TabIndex = 9
        Me.btnServices.Text = "Services"
        Me.btnServices.UseTransparentBackground = True
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.picLogo.Image = Global.VbFinalProject.My.Resources.Resources.GarageFlowLogo1
        Me.picLogo.ImageRotate = 0!
        Me.picLogo.Location = New System.Drawing.Point(-9, 11)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Size = New System.Drawing.Size(227, 130)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 8
        Me.picLogo.TabStop = False
        Me.picLogo.UseTransparentBackground = True
        '
        'lblVersion
        '
        Me.lblVersion.AutoSize = True
        Me.lblVersion.BackColor = System.Drawing.Color.Transparent
        Me.lblVersion.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVersion.ForeColor = System.Drawing.Color.White
        Me.lblVersion.Location = New System.Drawing.Point(57, 863)
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New System.Drawing.Size(83, 16)
        Me.lblVersion.TabIndex = 7
        Me.lblVersion.Text = "Version 0.0.1"
        '
        'btnUsers
        '
        Me.btnUsers.Animated = True
        Me.btnUsers.BackColor = System.Drawing.Color.Transparent
        Me.btnUsers.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnUsers.BorderRadius = 15
        Me.btnUsers.BorderThickness = 2
        Me.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUsers.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnUsers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnUsers.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUsers.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUsers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnUsers.FillColor2 = System.Drawing.Color.Teal
        Me.btnUsers.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUsers.ForeColor = System.Drawing.Color.White
        Me.btnUsers.Image = Global.VbFinalProject.My.Resources.Resources.user
        Me.btnUsers.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnUsers.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnUsers.Location = New System.Drawing.Point(12, 755)
        Me.btnUsers.Name = "btnUsers"
        Me.btnUsers.Size = New System.Drawing.Size(180, 45)
        Me.btnUsers.TabIndex = 5
        Me.btnUsers.Text = "Users"
        Me.btnUsers.UseTransparentBackground = True
        '
        'btnSettings
        '
        Me.btnSettings.Animated = True
        Me.btnSettings.BackColor = System.Drawing.Color.Transparent
        Me.btnSettings.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnSettings.BorderRadius = 15
        Me.btnSettings.BorderThickness = 2
        Me.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSettings.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSettings.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSettings.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSettings.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSettings.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSettings.FillColor2 = System.Drawing.Color.Teal
        Me.btnSettings.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSettings.ForeColor = System.Drawing.Color.White
        Me.btnSettings.Image = Global.VbFinalProject.My.Resources.Resources.setting
        Me.btnSettings.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSettings.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnSettings.Location = New System.Drawing.Point(12, 806)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(180, 45)
        Me.btnSettings.TabIndex = 6
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.UseTransparentBackground = True
        '
        'btnAppointments
        '
        Me.btnAppointments.Animated = True
        Me.btnAppointments.BackColor = System.Drawing.Color.Transparent
        Me.btnAppointments.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnAppointments.BorderRadius = 15
        Me.btnAppointments.BorderThickness = 2
        Me.btnAppointments.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAppointments.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAppointments.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAppointments.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAppointments.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAppointments.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAppointments.FillColor2 = System.Drawing.Color.Teal
        Me.btnAppointments.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAppointments.ForeColor = System.Drawing.Color.White
        Me.btnAppointments.Image = Global.VbFinalProject.My.Resources.Resources.schedule
        Me.btnAppointments.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnAppointments.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnAppointments.Location = New System.Drawing.Point(12, 232)
        Me.btnAppointments.Name = "btnAppointments"
        Me.btnAppointments.Size = New System.Drawing.Size(180, 45)
        Me.btnAppointments.TabIndex = 4
        Me.btnAppointments.Text = "Appointments"
        Me.btnAppointments.UseTransparentBackground = True
        '
        'btnVehicles
        '
        Me.btnVehicles.Animated = True
        Me.btnVehicles.BackColor = System.Drawing.Color.Transparent
        Me.btnVehicles.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnVehicles.BorderRadius = 15
        Me.btnVehicles.BorderThickness = 2
        Me.btnVehicles.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnVehicles.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnVehicles.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnVehicles.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnVehicles.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnVehicles.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnVehicles.FillColor2 = System.Drawing.Color.Teal
        Me.btnVehicles.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnVehicles.ForeColor = System.Drawing.Color.White
        Me.btnVehicles.Image = Global.VbFinalProject.My.Resources.Resources.electric_car
        Me.btnVehicles.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnVehicles.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnVehicles.Location = New System.Drawing.Point(12, 181)
        Me.btnVehicles.Name = "btnVehicles"
        Me.btnVehicles.Size = New System.Drawing.Size(180, 45)
        Me.btnVehicles.TabIndex = 3
        Me.btnVehicles.Text = "Vehicles"
        Me.btnVehicles.UseTransparentBackground = True
        '
        'btnCustomers
        '
        Me.btnCustomers.Animated = True
        Me.btnCustomers.BackColor = System.Drawing.Color.Transparent
        Me.btnCustomers.BorderColor = System.Drawing.Color.Gainsboro
        Me.btnCustomers.BorderRadius = 15
        Me.btnCustomers.BorderThickness = 2
        Me.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCustomers.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCustomers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCustomers.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCustomers.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCustomers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCustomers.FillColor2 = System.Drawing.Color.Teal
        Me.btnCustomers.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnCustomers.ForeColor = System.Drawing.Color.White
        Me.btnCustomers.Image = Global.VbFinalProject.My.Resources.Resources.group
        Me.btnCustomers.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnCustomers.ImageSize = New System.Drawing.Size(25, 24)
        Me.btnCustomers.Location = New System.Drawing.Point(12, 130)
        Me.btnCustomers.Name = "btnCustomers"
        Me.btnCustomers.Size = New System.Drawing.Size(180, 45)
        Me.btnCustomers.TabIndex = 2
        Me.btnCustomers.Text = "Customers"
        Me.btnCustomers.UseTransparentBackground = True
        '
        'TopPanel
        '
        Me.TopPanel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TopPanel.Controls.Add(Me.btnMinimize)
        Me.TopPanel.Controls.Add(Me.btnExit)
        Me.TopPanel.Controls.Add(Me.btnMaximize)
        Me.TopPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.TopPanel.Location = New System.Drawing.Point(0, 0)
        Me.TopPanel.Name = "TopPanel"
        Me.TopPanel.Size = New System.Drawing.Size(1625, 24)
        Me.TopPanel.TabIndex = 0
        '
        'btnMinimize
        '
        Me.btnMinimize.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMinimize.BackColor = System.Drawing.Color.Transparent
        Me.btnMinimize.CheckedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMinimize.HoverState.ImageSize = New System.Drawing.Size(15, 15)
        Me.btnMinimize.Image = Global.VbFinalProject.My.Resources.Resources.orangecircle
        Me.btnMinimize.ImageOffset = New System.Drawing.Point(0, 0)
        Me.btnMinimize.ImageRotate = 0!
        Me.btnMinimize.ImageSize = New System.Drawing.Size(15, 15)
        Me.btnMinimize.Location = New System.Drawing.Point(1533, 0)
        Me.btnMinimize.Name = "btnMinimize"
        Me.btnMinimize.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnMinimize.Size = New System.Drawing.Size(34, 21)
        Me.btnMinimize.TabIndex = 1
        Me.btnMinimize.UseTransparentBackground = True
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
        Me.btnExit.Location = New System.Drawing.Point(1593, 0)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Size = New System.Drawing.Size(34, 21)
        Me.btnExit.TabIndex = 0
        Me.btnExit.UseTransparentBackground = True
        '
        'btnMaximize
        '
        Me.btnMaximize.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnMaximize.BackColor = System.Drawing.Color.Transparent
        Me.btnMaximize.CheckedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnMaximize.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMaximize.HoverState.ImageSize = New System.Drawing.Size(17, 17)
        Me.btnMaximize.Image = Global.VbFinalProject.My.Resources.Resources.greencircle
        Me.btnMaximize.ImageOffset = New System.Drawing.Point(0, 0)
        Me.btnMaximize.ImageRotate = 0!
        Me.btnMaximize.ImageSize = New System.Drawing.Size(17, 17)
        Me.btnMaximize.Location = New System.Drawing.Point(1563, 0)
        Me.btnMaximize.Name = "btnMaximize"
        Me.btnMaximize.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnMaximize.Size = New System.Drawing.Size(34, 21)
        Me.btnMaximize.TabIndex = 2
        Me.btnMaximize.UseTransparentBackground = True
        '
        'Guna2DragControl1
        '
        Me.Guna2DragControl1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2DragControl1.TargetControl = Me.TopPanel
        Me.Guna2DragControl1.TransparentWhileDrag = False
        '
        'Guna2BorderlessForm1
        '
        Me.Guna2BorderlessForm1.ContainerControl = Me
        Me.Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Me.Guna2BorderlessForm1.TransparentWhileDrag = True
        '
        'tmr
        '
        Me.tmr.Enabled = True
        Me.tmr.Interval = 1000
        '
        'FrmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1625, 890)
        Me.Controls.Add(Me.TopPanel)
        Me.Controls.Add(Me.SideNavPanel)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(900, 600)
        Me.Name = "FrmDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmDashboard"
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.QuickActionsPanel.ResumeLayout(False)
        Me.QuickActionsPanel.PerformLayout()
        Me.CarsinBayPanel.ResumeLayout(False)
        Me.CarsinBayPanel.PerformLayout()
        Me.TodaysAppointmentsPanel.ResumeLayout(False)
        Me.TodaysAppointmentsPanel.PerformLayout()
        Me.SideNavPanel.ResumeLayout(False)
        Me.SideNavPanel.PerformLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TopPanel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents SideNavPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents btnCustomers As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnVehicles As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAppointments As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnUsers As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnSettings As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblVersion As Label
    Friend WithEvents picLogo As Guna.UI2.WinForms.Guna2PictureBox
    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents btnMaximize As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents btnMinimize As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents btnServices As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnRepairOrders As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnReplacementParts As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnMechanics As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnFinancial As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnOpenAccount As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents TodaysAppointmentsPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents QuickActionsPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblQuickActions As Label
    Friend WithEvents CarsinBayPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblVehiclesinbay As Label
    Friend WithEvents lblTodaysAppointments As Label
    Friend WithEvents lblNoVehiclesInBay As Label
    Friend WithEvents lblNoTdyAppt As Label
    Friend WithEvents btnAssignMechanic As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAddCustomer As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnBookAppointment As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAddSpareParts As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblDateTime As Label
    Friend WithEvents tmr As Timer
    Friend WithEvents lblDate As Label
    Friend WithEvents btnNewRO As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAddNewVehicle As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAddPartsStock As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnSales As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnNewSale As Guna.UI2.WinForms.Guna2GradientButton
End Class
