<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRepairOrders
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRepairOrders))
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnNewRO = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnViewRO = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddFromAppointment = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ViewROPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.chkViewOldRO = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.vbViewRoMechanic = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ViewROcbAppointmentTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.ViewROViewAppointmentDateTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ViewROcbViewAppointmentStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.ViewROServiceSearchList = New System.Windows.Forms.ListBox()
        Me.txtViewROSearchForService = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.ReasonForVisitViewRO = New System.Windows.Forms.RichTextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtVehicleYearViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtVehicleModelViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtVehicleMakeViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.btnEditRepairOrderViewRO = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtFullnameViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtVehiclePlateNumberViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.RepairOrderSearchListViewRO = New System.Windows.Forms.ListBox()
        Me.txtPhoneNumberViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtRepairOrderSearchViewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.FromAppointmentsPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.cbFromAppointmentMechanic = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnSaveEdits = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cbAppointmentTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.ViewAppointmentDateTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.cbViewAppointmentStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.FromAppointmentServiceSearchList = New System.Windows.Forms.ListBox()
        Me.txtFromAppointmentSearchForService = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ReasonForVisitFA = New System.Windows.Forms.RichTextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtVehicleYear = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtVehicleModel = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtVehicleMake = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.btnCancel = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtVehiclePlateNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.RepairOrderSearchList = New System.Windows.Forms.ListBox()
        Me.txtPhoneNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtRepairOrderSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblView = New System.Windows.Forms.Label()
        Me.NewROPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.cbNewRoMechanic = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.NewROcbAppointmentTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.NewROViewAppointmentDateTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.NewROcbViewAppointmentStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.NewROServiceSearchList = New System.Windows.Forms.ListBox()
        Me.NewROSearchForService = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.ReasonForVisitNewRO = New System.Windows.Forms.RichTextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtVehicleYearNewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.txtVehicleModelNewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.txtVehicleMakeNewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.btnSaveNewRO = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtFullnameNewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtVehiclePlateNumberNewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.RepairOrderSearchListNewRO = New System.Windows.Forms.ListBox()
        Me.txtPhoneNumberNewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtRepairOrderSearchNewRO = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.TopPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.ViewROPanel.SuspendLayout()
        Me.FromAppointmentsPanel.SuspendLayout()
        Me.NewROPanel.SuspendLayout()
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
        Me.TopPanel.Size = New System.Drawing.Size(1171, 24)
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
        Me.Label10.Size = New System.Drawing.Size(78, 15)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Repair Orders"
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
        Me.btnExit.Location = New System.Drawing.Point(1139, 0)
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
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.btnNewRO)
        Me.MainPanel.Controls.Add(Me.btnViewRO)
        Me.MainPanel.Controls.Add(Me.btnAddFromAppointment)
        Me.MainPanel.Controls.Add(Me.ViewROPanel)
        Me.MainPanel.Controls.Add(Me.FromAppointmentsPanel)
        Me.MainPanel.Controls.Add(Me.NewROPanel)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 24)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1171, 696)
        Me.MainPanel.TabIndex = 23
        '
        'btnNewRO
        '
        Me.btnNewRO.BackColor = System.Drawing.Color.Transparent
        Me.btnNewRO.BorderRadius = 10
        Me.btnNewRO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnNewRO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewRO.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnNewRO.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnNewRO.FillColor2 = System.Drawing.Color.Violet
        Me.btnNewRO.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewRO.ForeColor = System.Drawing.Color.White
        Me.btnNewRO.Location = New System.Drawing.Point(811, 19)
        Me.btnNewRO.Name = "btnNewRO"
        Me.btnNewRO.Size = New System.Drawing.Size(287, 51)
        Me.btnNewRO.TabIndex = 22
        Me.btnNewRO.Text = "New Repair Order"
        '
        'btnViewRO
        '
        Me.btnViewRO.BackColor = System.Drawing.Color.Transparent
        Me.btnViewRO.BorderRadius = 10
        Me.btnViewRO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewRO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewRO.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewRO.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewRO.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewRO.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewRO.ForeColor = System.Drawing.Color.White
        Me.btnViewRO.Location = New System.Drawing.Point(433, 19)
        Me.btnViewRO.Name = "btnViewRO"
        Me.btnViewRO.Size = New System.Drawing.Size(287, 51)
        Me.btnViewRO.TabIndex = 1
        Me.btnViewRO.Text = "View Repair Order"
        '
        'btnAddFromAppointment
        '
        Me.btnAddFromAppointment.BackColor = System.Drawing.Color.Transparent
        Me.btnAddFromAppointment.BorderRadius = 10
        Me.btnAddFromAppointment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddFromAppointment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddFromAppointment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddFromAppointment.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddFromAppointment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddFromAppointment.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddFromAppointment.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddFromAppointment.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddFromAppointment.ForeColor = System.Drawing.Color.White
        Me.btnAddFromAppointment.Location = New System.Drawing.Point(64, 19)
        Me.btnAddFromAppointment.Name = "btnAddFromAppointment"
        Me.btnAddFromAppointment.Size = New System.Drawing.Size(287, 51)
        Me.btnAddFromAppointment.TabIndex = 2
        Me.btnAddFromAppointment.Text = "From Appointments"
        '
        'ViewROPanel
        '
        Me.ViewROPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewROPanel.Controls.Add(Me.chkViewOldRO)
        Me.ViewROPanel.Controls.Add(Me.Label32)
        Me.ViewROPanel.Controls.Add(Me.vbViewRoMechanic)
        Me.ViewROPanel.Controls.Add(Me.Label2)
        Me.ViewROPanel.Controls.Add(Me.ViewROcbAppointmentTime)
        Me.ViewROPanel.Controls.Add(Me.ViewROViewAppointmentDateTime)
        Me.ViewROPanel.Controls.Add(Me.Label11)
        Me.ViewROPanel.Controls.Add(Me.ViewROcbViewAppointmentStatus)
        Me.ViewROPanel.Controls.Add(Me.ViewROServiceSearchList)
        Me.ViewROPanel.Controls.Add(Me.txtViewROSearchForService)
        Me.ViewROPanel.Controls.Add(Me.Label13)
        Me.ViewROPanel.Controls.Add(Me.ReasonForVisitViewRO)
        Me.ViewROPanel.Controls.Add(Me.Label14)
        Me.ViewROPanel.Controls.Add(Me.Label15)
        Me.ViewROPanel.Controls.Add(Me.Label16)
        Me.ViewROPanel.Controls.Add(Me.txtVehicleYearViewRO)
        Me.ViewROPanel.Controls.Add(Me.Label17)
        Me.ViewROPanel.Controls.Add(Me.txtVehicleModelViewRO)
        Me.ViewROPanel.Controls.Add(Me.Label18)
        Me.ViewROPanel.Controls.Add(Me.txtVehicleMakeViewRO)
        Me.ViewROPanel.Controls.Add(Me.Label19)
        Me.ViewROPanel.Controls.Add(Me.btnEditRepairOrderViewRO)
        Me.ViewROPanel.Controls.Add(Me.txtFullnameViewRO)
        Me.ViewROPanel.Controls.Add(Me.txtVehiclePlateNumberViewRO)
        Me.ViewROPanel.Controls.Add(Me.RepairOrderSearchListViewRO)
        Me.ViewROPanel.Controls.Add(Me.txtPhoneNumberViewRO)
        Me.ViewROPanel.Controls.Add(Me.txtRepairOrderSearchViewRO)
        Me.ViewROPanel.Controls.Add(Me.Label20)
        Me.ViewROPanel.FillColor = System.Drawing.Color.White
        Me.ViewROPanel.Location = New System.Drawing.Point(38, 76)
        Me.ViewROPanel.Name = "ViewROPanel"
        Me.ViewROPanel.Radius = 15
        Me.ViewROPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewROPanel.Size = New System.Drawing.Size(1098, 598)
        Me.ViewROPanel.TabIndex = 23
        '
        'chkViewOldRO
        '
        Me.chkViewOldRO.Animated = True
        Me.chkViewOldRO.AutoSize = True
        Me.chkViewOldRO.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkViewOldRO.CheckedState.BorderRadius = 5
        Me.chkViewOldRO.CheckedState.BorderThickness = 0
        Me.chkViewOldRO.CheckedState.FillColor = System.Drawing.Color.Lime
        Me.chkViewOldRO.Cursor = System.Windows.Forms.Cursors.Hand
        Me.chkViewOldRO.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.chkViewOldRO.Location = New System.Drawing.Point(973, 19)
        Me.chkViewOldRO.Name = "chkViewOldRO"
        Me.chkViewOldRO.Size = New System.Drawing.Size(106, 23)
        Me.chkViewOldRO.TabIndex = 77
        Me.chkViewOldRO.Text = "View Old RO"
        Me.chkViewOldRO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.chkViewOldRO.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkViewOldRO.UncheckedState.BorderRadius = 5
        Me.chkViewOldRO.UncheckedState.BorderThickness = 0
        Me.chkViewOldRO.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.BackColor = System.Drawing.Color.Transparent
        Me.Label32.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label32.ForeColor = System.Drawing.Color.Black
        Me.Label32.Location = New System.Drawing.Point(728, 352)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(67, 19)
        Me.Label32.TabIndex = 76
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
        Me.vbViewRoMechanic.Location = New System.Drawing.Point(719, 365)
        Me.vbViewRoMechanic.Name = "vbViewRoMechanic"
        Me.vbViewRoMechanic.Size = New System.Drawing.Size(264, 36)
        Me.vbViewRoMechanic.TabIndex = 75
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(729, 218)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 19)
        Me.Label2.TabIndex = 72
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
        Me.ViewROcbAppointmentTime.Location = New System.Drawing.Point(720, 226)
        Me.ViewROcbAppointmentTime.Margin = New System.Windows.Forms.Padding(2)
        Me.ViewROcbAppointmentTime.Name = "ViewROcbAppointmentTime"
        Me.ViewROcbAppointmentTime.Size = New System.Drawing.Size(264, 36)
        Me.ViewROcbAppointmentTime.TabIndex = 71
        '
        'ViewROViewAppointmentDateTime
        '
        Me.ViewROViewAppointmentDateTime.Animated = True
        Me.ViewROViewAppointmentDateTime.BorderRadius = 8
        Me.ViewROViewAppointmentDateTime.Checked = True
        Me.ViewROViewAppointmentDateTime.FillColor = System.Drawing.Color.White
        Me.ViewROViewAppointmentDateTime.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.ViewROViewAppointmentDateTime.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.ViewROViewAppointmentDateTime.Location = New System.Drawing.Point(719, 161)
        Me.ViewROViewAppointmentDateTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.ViewROViewAppointmentDateTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.ViewROViewAppointmentDateTime.Name = "ViewROViewAppointmentDateTime"
        Me.ViewROViewAppointmentDateTime.Size = New System.Drawing.Size(265, 36)
        Me.ViewROViewAppointmentDateTime.TabIndex = 70
        Me.ViewROViewAppointmentDateTime.UseTransparentBackground = True
        Me.ViewROViewAppointmentDateTime.Value = New Date(2026, 12, 5, 16, 10, 15, 314)
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(729, 280)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(47, 19)
        Me.Label11.TabIndex = 69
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
        Me.ViewROcbViewAppointmentStatus.Location = New System.Drawing.Point(720, 293)
        Me.ViewROcbViewAppointmentStatus.Name = "ViewROcbViewAppointmentStatus"
        Me.ViewROcbViewAppointmentStatus.Size = New System.Drawing.Size(264, 36)
        Me.ViewROcbViewAppointmentStatus.TabIndex = 68
        '
        'ViewROServiceSearchList
        '
        Me.ViewROServiceSearchList.FormattingEnabled = True
        Me.ViewROServiceSearchList.Location = New System.Drawing.Point(411, 374)
        Me.ViewROServiceSearchList.Name = "ViewROServiceSearchList"
        Me.ViewROServiceSearchList.Size = New System.Drawing.Size(248, 43)
        Me.ViewROServiceSearchList.TabIndex = 67
        '
        'txtViewROSearchForService
        '
        Me.txtViewROSearchForService.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtViewROSearchForService.Animated = True
        Me.txtViewROSearchForService.BackColor = System.Drawing.Color.Transparent
        Me.txtViewROSearchForService.BorderColor = System.Drawing.Color.Silver
        Me.txtViewROSearchForService.BorderRadius = 15
        Me.txtViewROSearchForService.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewROSearchForService.DefaultText = ""
        Me.txtViewROSearchForService.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewROSearchForService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewROSearchForService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewROSearchForService.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewROSearchForService.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewROSearchForService.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtViewROSearchForService.ForeColor = System.Drawing.Color.Black
        Me.txtViewROSearchForService.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewROSearchForService.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtViewROSearchForService.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtViewROSearchForService.Location = New System.Drawing.Point(391, 339)
        Me.txtViewROSearchForService.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtViewROSearchForService.Name = "txtViewROSearchForService"
        Me.txtViewROSearchForService.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtViewROSearchForService.PlaceholderText = "Search"
        Me.txtViewROSearchForService.SelectedText = ""
        Me.txtViewROSearchForService.Size = New System.Drawing.Size(285, 34)
        Me.txtViewROSearchForService.TabIndex = 66
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(466, 420)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(107, 19)
        Me.Label13.TabIndex = 65
        Me.Label13.Text = "Reason For Visit"
        '
        'ReasonForVisitViewRO
        '
        Me.ReasonForVisitViewRO.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ReasonForVisitViewRO.Location = New System.Drawing.Point(340, 434)
        Me.ReasonForVisitViewRO.Name = "ReasonForVisitViewRO"
        Me.ReasonForVisitViewRO.Size = New System.Drawing.Size(378, 96)
        Me.ReasonForVisitViewRO.TabIndex = 64
        Me.ReasonForVisitViewRO.Text = ""
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(116, 148)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(64, 19)
        Me.Label14.TabIndex = 13
        Me.Label14.Text = "Fullname"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(116, 218)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(102, 19)
        Me.Label15.TabIndex = 11
        Me.Label15.Text = "Phone Number"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(408, 280)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(81, 19)
        Me.Label16.TabIndex = 63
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
        Me.txtVehicleYearViewRO.Location = New System.Drawing.Point(401, 293)
        Me.txtVehicleYearViewRO.Name = "txtVehicleYearViewRO"
        Me.txtVehicleYearViewRO.PlaceholderText = ""
        Me.txtVehicleYearViewRO.SelectedText = ""
        Me.txtVehicleYearViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleYearViewRO.TabIndex = 62
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(408, 213)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(94, 19)
        Me.Label17.TabIndex = 61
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
        Me.txtVehicleModelViewRO.Location = New System.Drawing.Point(401, 226)
        Me.txtVehicleModelViewRO.Name = "txtVehicleModelViewRO"
        Me.txtVehicleModelViewRO.PlaceholderText = ""
        Me.txtVehicleModelViewRO.SelectedText = ""
        Me.txtVehicleModelViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleModelViewRO.TabIndex = 60
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label18.ForeColor = System.Drawing.Color.Black
        Me.Label18.Location = New System.Drawing.Point(408, 148)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(89, 19)
        Me.Label18.TabIndex = 59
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
        Me.txtVehicleMakeViewRO.Location = New System.Drawing.Point(401, 161)
        Me.txtVehicleMakeViewRO.Name = "txtVehicleMakeViewRO"
        Me.txtVehicleMakeViewRO.PlaceholderText = ""
        Me.txtVehicleMakeViewRO.SelectedText = ""
        Me.txtVehicleMakeViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleMakeViewRO.TabIndex = 58
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(116, 281)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(93, 19)
        Me.Label19.TabIndex = 49
        Me.Label19.Text = "Plate Number"
        '
        'btnEditRepairOrderViewRO
        '
        Me.btnEditRepairOrderViewRO.BackColor = System.Drawing.Color.Transparent
        Me.btnEditRepairOrderViewRO.BorderRadius = 10
        Me.btnEditRepairOrderViewRO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditRepairOrderViewRO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditRepairOrderViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditRepairOrderViewRO.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditRepairOrderViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditRepairOrderViewRO.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditRepairOrderViewRO.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditRepairOrderViewRO.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditRepairOrderViewRO.ForeColor = System.Drawing.Color.White
        Me.btnEditRepairOrderViewRO.Location = New System.Drawing.Point(446, 537)
        Me.btnEditRepairOrderViewRO.Name = "btnEditRepairOrderViewRO"
        Me.btnEditRepairOrderViewRO.Size = New System.Drawing.Size(176, 42)
        Me.btnEditRepairOrderViewRO.TabIndex = 20
        Me.btnEditRepairOrderViewRO.Text = "Edit"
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
        Me.txtFullnameViewRO.Location = New System.Drawing.Point(109, 161)
        Me.txtFullnameViewRO.Name = "txtFullnameViewRO"
        Me.txtFullnameViewRO.PlaceholderText = ""
        Me.txtFullnameViewRO.ReadOnly = True
        Me.txtFullnameViewRO.SelectedText = ""
        Me.txtFullnameViewRO.Size = New System.Drawing.Size(265, 37)
        Me.txtFullnameViewRO.TabIndex = 12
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
        Me.txtVehiclePlateNumberViewRO.Location = New System.Drawing.Point(109, 293)
        Me.txtVehiclePlateNumberViewRO.Name = "txtVehiclePlateNumberViewRO"
        Me.txtVehiclePlateNumberViewRO.PlaceholderText = ""
        Me.txtVehiclePlateNumberViewRO.SelectedText = ""
        Me.txtVehiclePlateNumberViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehiclePlateNumberViewRO.TabIndex = 48
        '
        'RepairOrderSearchListViewRO
        '
        Me.RepairOrderSearchListViewRO.FormattingEnabled = True
        Me.RepairOrderSearchListViewRO.Location = New System.Drawing.Point(340, 73)
        Me.RepairOrderSearchListViewRO.Name = "RepairOrderSearchListViewRO"
        Me.RepairOrderSearchListViewRO.Size = New System.Drawing.Size(421, 69)
        Me.RepairOrderSearchListViewRO.TabIndex = 17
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
        Me.txtPhoneNumberViewRO.Location = New System.Drawing.Point(109, 226)
        Me.txtPhoneNumberViewRO.Name = "txtPhoneNumberViewRO"
        Me.txtPhoneNumberViewRO.PlaceholderText = ""
        Me.txtPhoneNumberViewRO.ReadOnly = True
        Me.txtPhoneNumberViewRO.SelectedText = ""
        Me.txtPhoneNumberViewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtPhoneNumberViewRO.TabIndex = 10
        '
        'txtRepairOrderSearchViewRO
        '
        Me.txtRepairOrderSearchViewRO.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtRepairOrderSearchViewRO.Animated = True
        Me.txtRepairOrderSearchViewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtRepairOrderSearchViewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtRepairOrderSearchViewRO.BorderRadius = 15
        Me.txtRepairOrderSearchViewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRepairOrderSearchViewRO.DefaultText = ""
        Me.txtRepairOrderSearchViewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRepairOrderSearchViewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRepairOrderSearchViewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRepairOrderSearchViewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRepairOrderSearchViewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRepairOrderSearchViewRO.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtRepairOrderSearchViewRO.ForeColor = System.Drawing.Color.Black
        Me.txtRepairOrderSearchViewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRepairOrderSearchViewRO.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtRepairOrderSearchViewRO.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtRepairOrderSearchViewRO.Location = New System.Drawing.Point(325, 36)
        Me.txtRepairOrderSearchViewRO.Name = "txtRepairOrderSearchViewRO"
        Me.txtRepairOrderSearchViewRO.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtRepairOrderSearchViewRO.PlaceholderText = "Search"
        Me.txtRepairOrderSearchViewRO.SelectedText = ""
        Me.txtRepairOrderSearchViewRO.Size = New System.Drawing.Size(448, 34)
        Me.txtRepairOrderSearchViewRO.TabIndex = 1
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.Label20.Location = New System.Drawing.Point(456, 5)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(169, 28)
        Me.Label20.TabIndex = 0
        Me.Label20.Text = "View Repair Order"
        '
        'FromAppointmentsPanel
        '
        Me.FromAppointmentsPanel.BackColor = System.Drawing.Color.Transparent
        Me.FromAppointmentsPanel.Controls.Add(Me.Label33)
        Me.FromAppointmentsPanel.Controls.Add(Me.cbFromAppointmentMechanic)
        Me.FromAppointmentsPanel.Controls.Add(Me.btnSaveEdits)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label1)
        Me.FromAppointmentsPanel.Controls.Add(Me.cbAppointmentTime)
        Me.FromAppointmentsPanel.Controls.Add(Me.ViewAppointmentDateTime)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label8)
        Me.FromAppointmentsPanel.Controls.Add(Me.cbViewAppointmentStatus)
        Me.FromAppointmentsPanel.Controls.Add(Me.FromAppointmentServiceSearchList)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtFromAppointmentSearchForService)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label6)
        Me.FromAppointmentsPanel.Controls.Add(Me.ReasonForVisitFA)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label3)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label4)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label7)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtVehicleYear)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label9)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtVehicleModel)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label5)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtVehicleMake)
        Me.FromAppointmentsPanel.Controls.Add(Me.Label12)
        Me.FromAppointmentsPanel.Controls.Add(Me.btnCancel)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtFullname)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtVehiclePlateNumber)
        Me.FromAppointmentsPanel.Controls.Add(Me.RepairOrderSearchList)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtPhoneNumber)
        Me.FromAppointmentsPanel.Controls.Add(Me.txtRepairOrderSearch)
        Me.FromAppointmentsPanel.Controls.Add(Me.lblView)
        Me.FromAppointmentsPanel.FillColor = System.Drawing.Color.White
        Me.FromAppointmentsPanel.Location = New System.Drawing.Point(38, 76)
        Me.FromAppointmentsPanel.Name = "FromAppointmentsPanel"
        Me.FromAppointmentsPanel.Radius = 15
        Me.FromAppointmentsPanel.ShadowColor = System.Drawing.Color.Black
        Me.FromAppointmentsPanel.Size = New System.Drawing.Size(1098, 598)
        Me.FromAppointmentsPanel.TabIndex = 0
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.BackColor = System.Drawing.Color.Transparent
        Me.Label33.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label33.ForeColor = System.Drawing.Color.Black
        Me.Label33.Location = New System.Drawing.Point(729, 352)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(67, 19)
        Me.Label33.TabIndex = 76
        Me.Label33.Text = "Mechanic"
        '
        'cbFromAppointmentMechanic
        '
        Me.cbFromAppointmentMechanic.BackColor = System.Drawing.Color.Transparent
        Me.cbFromAppointmentMechanic.BorderRadius = 8
        Me.cbFromAppointmentMechanic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbFromAppointmentMechanic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbFromAppointmentMechanic.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbFromAppointmentMechanic.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbFromAppointmentMechanic.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cbFromAppointmentMechanic.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cbFromAppointmentMechanic.ItemHeight = 30
        Me.cbFromAppointmentMechanic.Location = New System.Drawing.Point(720, 365)
        Me.cbFromAppointmentMechanic.Name = "cbFromAppointmentMechanic"
        Me.cbFromAppointmentMechanic.Size = New System.Drawing.Size(264, 36)
        Me.cbFromAppointmentMechanic.TabIndex = 75
        '
        'btnSaveEdits
        '
        Me.btnSaveEdits.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveEdits.BorderRadius = 10
        Me.btnSaveEdits.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveEdits.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveEdits.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveEdits.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveEdits.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveEdits.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveEdits.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveEdits.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveEdits.ForeColor = System.Drawing.Color.White
        Me.btnSaveEdits.Location = New System.Drawing.Point(340, 536)
        Me.btnSaveEdits.Name = "btnSaveEdits"
        Me.btnSaveEdits.Size = New System.Drawing.Size(176, 42)
        Me.btnSaveEdits.TabIndex = 73
        Me.btnSaveEdits.Text = "Save"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(729, 218)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 19)
        Me.Label1.TabIndex = 72
        Me.Label1.Text = "Time"
        '
        'cbAppointmentTime
        '
        Me.cbAppointmentTime.BackColor = System.Drawing.Color.Transparent
        Me.cbAppointmentTime.BorderRadius = 8
        Me.cbAppointmentTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbAppointmentTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbAppointmentTime.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbAppointmentTime.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbAppointmentTime.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cbAppointmentTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cbAppointmentTime.ItemHeight = 30
        Me.cbAppointmentTime.Location = New System.Drawing.Point(720, 226)
        Me.cbAppointmentTime.Margin = New System.Windows.Forms.Padding(2)
        Me.cbAppointmentTime.Name = "cbAppointmentTime"
        Me.cbAppointmentTime.Size = New System.Drawing.Size(264, 36)
        Me.cbAppointmentTime.TabIndex = 71
        '
        'ViewAppointmentDateTime
        '
        Me.ViewAppointmentDateTime.Animated = True
        Me.ViewAppointmentDateTime.BorderRadius = 8
        Me.ViewAppointmentDateTime.Checked = True
        Me.ViewAppointmentDateTime.FillColor = System.Drawing.Color.White
        Me.ViewAppointmentDateTime.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.ViewAppointmentDateTime.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.ViewAppointmentDateTime.Location = New System.Drawing.Point(719, 161)
        Me.ViewAppointmentDateTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.ViewAppointmentDateTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.ViewAppointmentDateTime.Name = "ViewAppointmentDateTime"
        Me.ViewAppointmentDateTime.Size = New System.Drawing.Size(265, 36)
        Me.ViewAppointmentDateTime.TabIndex = 70
        Me.ViewAppointmentDateTime.UseTransparentBackground = True
        Me.ViewAppointmentDateTime.Value = New Date(2026, 12, 5, 16, 10, 15, 314)
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(729, 280)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(47, 19)
        Me.Label8.TabIndex = 69
        Me.Label8.Text = "Status"
        '
        'cbViewAppointmentStatus
        '
        Me.cbViewAppointmentStatus.BackColor = System.Drawing.Color.Transparent
        Me.cbViewAppointmentStatus.BorderRadius = 8
        Me.cbViewAppointmentStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbViewAppointmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbViewAppointmentStatus.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbViewAppointmentStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbViewAppointmentStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cbViewAppointmentStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cbViewAppointmentStatus.ItemHeight = 30
        Me.cbViewAppointmentStatus.Location = New System.Drawing.Point(720, 293)
        Me.cbViewAppointmentStatus.Name = "cbViewAppointmentStatus"
        Me.cbViewAppointmentStatus.Size = New System.Drawing.Size(264, 36)
        Me.cbViewAppointmentStatus.TabIndex = 68
        '
        'FromAppointmentServiceSearchList
        '
        Me.FromAppointmentServiceSearchList.FormattingEnabled = True
        Me.FromAppointmentServiceSearchList.Location = New System.Drawing.Point(411, 374)
        Me.FromAppointmentServiceSearchList.Name = "FromAppointmentServiceSearchList"
        Me.FromAppointmentServiceSearchList.Size = New System.Drawing.Size(248, 43)
        Me.FromAppointmentServiceSearchList.TabIndex = 67
        '
        'txtFromAppointmentSearchForService
        '
        Me.txtFromAppointmentSearchForService.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtFromAppointmentSearchForService.Animated = True
        Me.txtFromAppointmentSearchForService.BackColor = System.Drawing.Color.Transparent
        Me.txtFromAppointmentSearchForService.BorderColor = System.Drawing.Color.Silver
        Me.txtFromAppointmentSearchForService.BorderRadius = 15
        Me.txtFromAppointmentSearchForService.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFromAppointmentSearchForService.DefaultText = ""
        Me.txtFromAppointmentSearchForService.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFromAppointmentSearchForService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFromAppointmentSearchForService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFromAppointmentSearchForService.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFromAppointmentSearchForService.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFromAppointmentSearchForService.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtFromAppointmentSearchForService.ForeColor = System.Drawing.Color.Black
        Me.txtFromAppointmentSearchForService.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFromAppointmentSearchForService.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtFromAppointmentSearchForService.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtFromAppointmentSearchForService.Location = New System.Drawing.Point(391, 339)
        Me.txtFromAppointmentSearchForService.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtFromAppointmentSearchForService.Name = "txtFromAppointmentSearchForService"
        Me.txtFromAppointmentSearchForService.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtFromAppointmentSearchForService.PlaceholderText = "Search"
        Me.txtFromAppointmentSearchForService.SelectedText = ""
        Me.txtFromAppointmentSearchForService.Size = New System.Drawing.Size(285, 34)
        Me.txtFromAppointmentSearchForService.TabIndex = 66
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(466, 420)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(107, 19)
        Me.Label6.TabIndex = 65
        Me.Label6.Text = "Reason For Visit"
        '
        'ReasonForVisitFA
        '
        Me.ReasonForVisitFA.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ReasonForVisitFA.Location = New System.Drawing.Point(340, 434)
        Me.ReasonForVisitFA.Name = "ReasonForVisitFA"
        Me.ReasonForVisitFA.Size = New System.Drawing.Size(378, 96)
        Me.ReasonForVisitFA.TabIndex = 64
        Me.ReasonForVisitFA.Text = ""
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(116, 148)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 19)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Fullname"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(116, 218)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(102, 19)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Phone Number"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(408, 280)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(81, 19)
        Me.Label7.TabIndex = 63
        Me.Label7.Text = "Vehicle Year"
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
        Me.txtVehicleYear.Location = New System.Drawing.Point(401, 293)
        Me.txtVehicleYear.Name = "txtVehicleYear"
        Me.txtVehicleYear.PlaceholderText = ""
        Me.txtVehicleYear.SelectedText = ""
        Me.txtVehicleYear.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleYear.TabIndex = 62
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(408, 213)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(94, 19)
        Me.Label9.TabIndex = 61
        Me.Label9.Text = "Vehicle Model"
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
        Me.txtVehicleModel.Location = New System.Drawing.Point(401, 226)
        Me.txtVehicleModel.Name = "txtVehicleModel"
        Me.txtVehicleModel.PlaceholderText = ""
        Me.txtVehicleModel.SelectedText = ""
        Me.txtVehicleModel.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleModel.TabIndex = 60
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(408, 148)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 19)
        Me.Label5.TabIndex = 59
        Me.Label5.Text = "Vehicle Make"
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
        Me.txtVehicleMake.Location = New System.Drawing.Point(401, 161)
        Me.txtVehicleMake.Name = "txtVehicleMake"
        Me.txtVehicleMake.PlaceholderText = ""
        Me.txtVehicleMake.SelectedText = ""
        Me.txtVehicleMake.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleMake.TabIndex = 58
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(116, 281)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(93, 19)
        Me.Label12.TabIndex = 49
        Me.Label12.Text = "Plate Number"
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.Color.Transparent
        Me.btnCancel.BorderRadius = 10
        Me.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCancel.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCancel.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnCancel.FillColor2 = System.Drawing.Color.Violet
        Me.btnCancel.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Location = New System.Drawing.Point(542, 536)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(176, 42)
        Me.btnCancel.TabIndex = 20
        Me.btnCancel.Text = "Cancel"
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
        Me.txtFullname.Location = New System.Drawing.Point(109, 161)
        Me.txtFullname.Name = "txtFullname"
        Me.txtFullname.PlaceholderText = ""
        Me.txtFullname.ReadOnly = True
        Me.txtFullname.SelectedText = ""
        Me.txtFullname.Size = New System.Drawing.Size(265, 37)
        Me.txtFullname.TabIndex = 12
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
        Me.txtVehiclePlateNumber.Location = New System.Drawing.Point(109, 293)
        Me.txtVehiclePlateNumber.Name = "txtVehiclePlateNumber"
        Me.txtVehiclePlateNumber.PlaceholderText = ""
        Me.txtVehiclePlateNumber.SelectedText = ""
        Me.txtVehiclePlateNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtVehiclePlateNumber.TabIndex = 48
        '
        'RepairOrderSearchList
        '
        Me.RepairOrderSearchList.FormattingEnabled = True
        Me.RepairOrderSearchList.Location = New System.Drawing.Point(340, 73)
        Me.RepairOrderSearchList.Name = "RepairOrderSearchList"
        Me.RepairOrderSearchList.Size = New System.Drawing.Size(421, 69)
        Me.RepairOrderSearchList.TabIndex = 17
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
        Me.txtPhoneNumber.Location = New System.Drawing.Point(109, 226)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.PlaceholderText = ""
        Me.txtPhoneNumber.ReadOnly = True
        Me.txtPhoneNumber.SelectedText = ""
        Me.txtPhoneNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtPhoneNumber.TabIndex = 10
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
        Me.txtRepairOrderSearch.Location = New System.Drawing.Point(325, 36)
        Me.txtRepairOrderSearch.Name = "txtRepairOrderSearch"
        Me.txtRepairOrderSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtRepairOrderSearch.PlaceholderText = "Search"
        Me.txtRepairOrderSearch.SelectedText = ""
        Me.txtRepairOrderSearch.Size = New System.Drawing.Size(448, 34)
        Me.txtRepairOrderSearch.TabIndex = 1
        '
        'lblView
        '
        Me.lblView.AutoSize = True
        Me.lblView.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblView.Location = New System.Drawing.Point(390, 5)
        Me.lblView.Name = "lblView"
        Me.lblView.Size = New System.Drawing.Size(304, 28)
        Me.lblView.TabIndex = 0
        Me.lblView.Text = "Repair Order From Appointments"
        '
        'NewROPanel
        '
        Me.NewROPanel.BackColor = System.Drawing.Color.Transparent
        Me.NewROPanel.Controls.Add(Me.Label31)
        Me.NewROPanel.Controls.Add(Me.cbNewRoMechanic)
        Me.NewROPanel.Controls.Add(Me.Label21)
        Me.NewROPanel.Controls.Add(Me.NewROcbAppointmentTime)
        Me.NewROPanel.Controls.Add(Me.NewROViewAppointmentDateTime)
        Me.NewROPanel.Controls.Add(Me.Label22)
        Me.NewROPanel.Controls.Add(Me.NewROcbViewAppointmentStatus)
        Me.NewROPanel.Controls.Add(Me.NewROServiceSearchList)
        Me.NewROPanel.Controls.Add(Me.NewROSearchForService)
        Me.NewROPanel.Controls.Add(Me.Label23)
        Me.NewROPanel.Controls.Add(Me.ReasonForVisitNewRO)
        Me.NewROPanel.Controls.Add(Me.Label24)
        Me.NewROPanel.Controls.Add(Me.Label25)
        Me.NewROPanel.Controls.Add(Me.Label26)
        Me.NewROPanel.Controls.Add(Me.txtVehicleYearNewRO)
        Me.NewROPanel.Controls.Add(Me.Label27)
        Me.NewROPanel.Controls.Add(Me.txtVehicleModelNewRO)
        Me.NewROPanel.Controls.Add(Me.Label28)
        Me.NewROPanel.Controls.Add(Me.txtVehicleMakeNewRO)
        Me.NewROPanel.Controls.Add(Me.Label29)
        Me.NewROPanel.Controls.Add(Me.btnSaveNewRO)
        Me.NewROPanel.Controls.Add(Me.txtFullnameNewRO)
        Me.NewROPanel.Controls.Add(Me.txtVehiclePlateNumberNewRO)
        Me.NewROPanel.Controls.Add(Me.RepairOrderSearchListNewRO)
        Me.NewROPanel.Controls.Add(Me.txtPhoneNumberNewRO)
        Me.NewROPanel.Controls.Add(Me.txtRepairOrderSearchNewRO)
        Me.NewROPanel.Controls.Add(Me.Label30)
        Me.NewROPanel.FillColor = System.Drawing.Color.White
        Me.NewROPanel.Location = New System.Drawing.Point(38, 76)
        Me.NewROPanel.Name = "NewROPanel"
        Me.NewROPanel.Radius = 15
        Me.NewROPanel.ShadowColor = System.Drawing.Color.Black
        Me.NewROPanel.Size = New System.Drawing.Size(1098, 598)
        Me.NewROPanel.TabIndex = 24
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.BackColor = System.Drawing.Color.Transparent
        Me.Label31.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label31.ForeColor = System.Drawing.Color.Black
        Me.Label31.Location = New System.Drawing.Point(728, 352)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(67, 19)
        Me.Label31.TabIndex = 74
        Me.Label31.Text = "Mechanic"
        '
        'cbNewRoMechanic
        '
        Me.cbNewRoMechanic.BackColor = System.Drawing.Color.Transparent
        Me.cbNewRoMechanic.BorderRadius = 8
        Me.cbNewRoMechanic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbNewRoMechanic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbNewRoMechanic.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbNewRoMechanic.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbNewRoMechanic.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cbNewRoMechanic.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cbNewRoMechanic.ItemHeight = 30
        Me.cbNewRoMechanic.Location = New System.Drawing.Point(719, 365)
        Me.cbNewRoMechanic.Name = "cbNewRoMechanic"
        Me.cbNewRoMechanic.Size = New System.Drawing.Size(264, 36)
        Me.cbNewRoMechanic.TabIndex = 73
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.BackColor = System.Drawing.Color.Transparent
        Me.Label21.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label21.ForeColor = System.Drawing.Color.Black
        Me.Label21.Location = New System.Drawing.Point(729, 218)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(38, 19)
        Me.Label21.TabIndex = 72
        Me.Label21.Text = "Time"
        '
        'NewROcbAppointmentTime
        '
        Me.NewROcbAppointmentTime.BackColor = System.Drawing.Color.Transparent
        Me.NewROcbAppointmentTime.BorderRadius = 8
        Me.NewROcbAppointmentTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.NewROcbAppointmentTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NewROcbAppointmentTime.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NewROcbAppointmentTime.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NewROcbAppointmentTime.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.NewROcbAppointmentTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.NewROcbAppointmentTime.ItemHeight = 30
        Me.NewROcbAppointmentTime.Location = New System.Drawing.Point(720, 226)
        Me.NewROcbAppointmentTime.Margin = New System.Windows.Forms.Padding(2)
        Me.NewROcbAppointmentTime.Name = "NewROcbAppointmentTime"
        Me.NewROcbAppointmentTime.Size = New System.Drawing.Size(264, 36)
        Me.NewROcbAppointmentTime.TabIndex = 71
        '
        'NewROViewAppointmentDateTime
        '
        Me.NewROViewAppointmentDateTime.Animated = True
        Me.NewROViewAppointmentDateTime.BorderRadius = 8
        Me.NewROViewAppointmentDateTime.Checked = True
        Me.NewROViewAppointmentDateTime.FillColor = System.Drawing.Color.White
        Me.NewROViewAppointmentDateTime.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.NewROViewAppointmentDateTime.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.NewROViewAppointmentDateTime.Location = New System.Drawing.Point(719, 161)
        Me.NewROViewAppointmentDateTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.NewROViewAppointmentDateTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.NewROViewAppointmentDateTime.Name = "NewROViewAppointmentDateTime"
        Me.NewROViewAppointmentDateTime.Size = New System.Drawing.Size(265, 36)
        Me.NewROViewAppointmentDateTime.TabIndex = 70
        Me.NewROViewAppointmentDateTime.UseTransparentBackground = True
        Me.NewROViewAppointmentDateTime.Value = New Date(2026, 12, 5, 16, 10, 15, 314)
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.BackColor = System.Drawing.Color.Transparent
        Me.Label22.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label22.ForeColor = System.Drawing.Color.Black
        Me.Label22.Location = New System.Drawing.Point(729, 280)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(47, 19)
        Me.Label22.TabIndex = 69
        Me.Label22.Text = "Status"
        '
        'NewROcbViewAppointmentStatus
        '
        Me.NewROcbViewAppointmentStatus.BackColor = System.Drawing.Color.Transparent
        Me.NewROcbViewAppointmentStatus.BorderRadius = 8
        Me.NewROcbViewAppointmentStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.NewROcbViewAppointmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.NewROcbViewAppointmentStatus.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NewROcbViewAppointmentStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NewROcbViewAppointmentStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.NewROcbViewAppointmentStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.NewROcbViewAppointmentStatus.ItemHeight = 30
        Me.NewROcbViewAppointmentStatus.Location = New System.Drawing.Point(720, 293)
        Me.NewROcbViewAppointmentStatus.Name = "NewROcbViewAppointmentStatus"
        Me.NewROcbViewAppointmentStatus.Size = New System.Drawing.Size(264, 36)
        Me.NewROcbViewAppointmentStatus.TabIndex = 68
        '
        'NewROServiceSearchList
        '
        Me.NewROServiceSearchList.FormattingEnabled = True
        Me.NewROServiceSearchList.Location = New System.Drawing.Point(411, 374)
        Me.NewROServiceSearchList.Name = "NewROServiceSearchList"
        Me.NewROServiceSearchList.Size = New System.Drawing.Size(248, 43)
        Me.NewROServiceSearchList.TabIndex = 67
        '
        'NewROSearchForService
        '
        Me.NewROSearchForService.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.NewROSearchForService.Animated = True
        Me.NewROSearchForService.BackColor = System.Drawing.Color.Transparent
        Me.NewROSearchForService.BorderColor = System.Drawing.Color.Silver
        Me.NewROSearchForService.BorderRadius = 15
        Me.NewROSearchForService.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.NewROSearchForService.DefaultText = ""
        Me.NewROSearchForService.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.NewROSearchForService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.NewROSearchForService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.NewROSearchForService.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.NewROSearchForService.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NewROSearchForService.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.NewROSearchForService.ForeColor = System.Drawing.Color.Black
        Me.NewROSearchForService.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NewROSearchForService.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.NewROSearchForService.IconRightSize = New System.Drawing.Size(16, 16)
        Me.NewROSearchForService.Location = New System.Drawing.Point(391, 339)
        Me.NewROSearchForService.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.NewROSearchForService.Name = "NewROSearchForService"
        Me.NewROSearchForService.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.NewROSearchForService.PlaceholderText = "Search"
        Me.NewROSearchForService.SelectedText = ""
        Me.NewROSearchForService.Size = New System.Drawing.Size(285, 34)
        Me.NewROSearchForService.TabIndex = 66
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.BackColor = System.Drawing.Color.Transparent
        Me.Label23.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label23.ForeColor = System.Drawing.Color.Black
        Me.Label23.Location = New System.Drawing.Point(466, 420)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(107, 19)
        Me.Label23.TabIndex = 65
        Me.Label23.Text = "Reason For Visit"
        '
        'ReasonForVisitNewRO
        '
        Me.ReasonForVisitNewRO.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.ReasonForVisitNewRO.Location = New System.Drawing.Point(340, 434)
        Me.ReasonForVisitNewRO.Name = "ReasonForVisitNewRO"
        Me.ReasonForVisitNewRO.Size = New System.Drawing.Size(378, 96)
        Me.ReasonForVisitNewRO.TabIndex = 64
        Me.ReasonForVisitNewRO.Text = ""
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.BackColor = System.Drawing.Color.Transparent
        Me.Label24.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label24.ForeColor = System.Drawing.Color.Black
        Me.Label24.Location = New System.Drawing.Point(116, 148)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(64, 19)
        Me.Label24.TabIndex = 13
        Me.Label24.Text = "Fullname"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.BackColor = System.Drawing.Color.Transparent
        Me.Label25.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label25.ForeColor = System.Drawing.Color.Black
        Me.Label25.Location = New System.Drawing.Point(116, 218)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(102, 19)
        Me.Label25.TabIndex = 11
        Me.Label25.Text = "Phone Number"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.BackColor = System.Drawing.Color.Transparent
        Me.Label26.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label26.ForeColor = System.Drawing.Color.Black
        Me.Label26.Location = New System.Drawing.Point(408, 280)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(81, 19)
        Me.Label26.TabIndex = 63
        Me.Label26.Text = "Vehicle Year"
        '
        'txtVehicleYearNewRO
        '
        Me.txtVehicleYearNewRO.Animated = True
        Me.txtVehicleYearNewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleYearNewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleYearNewRO.BorderRadius = 8
        Me.txtVehicleYearNewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleYearNewRO.DefaultText = ""
        Me.txtVehicleYearNewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleYearNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleYearNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleYearNewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleYearNewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleYearNewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleYearNewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleYearNewRO.Location = New System.Drawing.Point(401, 293)
        Me.txtVehicleYearNewRO.Name = "txtVehicleYearNewRO"
        Me.txtVehicleYearNewRO.PlaceholderText = ""
        Me.txtVehicleYearNewRO.SelectedText = ""
        Me.txtVehicleYearNewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleYearNewRO.TabIndex = 62
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.BackColor = System.Drawing.Color.Transparent
        Me.Label27.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label27.ForeColor = System.Drawing.Color.Black
        Me.Label27.Location = New System.Drawing.Point(408, 213)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(94, 19)
        Me.Label27.TabIndex = 61
        Me.Label27.Text = "Vehicle Model"
        '
        'txtVehicleModelNewRO
        '
        Me.txtVehicleModelNewRO.Animated = True
        Me.txtVehicleModelNewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleModelNewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleModelNewRO.BorderRadius = 8
        Me.txtVehicleModelNewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleModelNewRO.DefaultText = ""
        Me.txtVehicleModelNewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleModelNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleModelNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleModelNewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleModelNewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleModelNewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleModelNewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleModelNewRO.Location = New System.Drawing.Point(401, 226)
        Me.txtVehicleModelNewRO.Name = "txtVehicleModelNewRO"
        Me.txtVehicleModelNewRO.PlaceholderText = ""
        Me.txtVehicleModelNewRO.SelectedText = ""
        Me.txtVehicleModelNewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleModelNewRO.TabIndex = 60
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.BackColor = System.Drawing.Color.Transparent
        Me.Label28.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label28.ForeColor = System.Drawing.Color.Black
        Me.Label28.Location = New System.Drawing.Point(408, 148)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(89, 19)
        Me.Label28.TabIndex = 59
        Me.Label28.Text = "Vehicle Make"
        '
        'txtVehicleMakeNewRO
        '
        Me.txtVehicleMakeNewRO.Animated = True
        Me.txtVehicleMakeNewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehicleMakeNewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehicleMakeNewRO.BorderRadius = 8
        Me.txtVehicleMakeNewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehicleMakeNewRO.DefaultText = ""
        Me.txtVehicleMakeNewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehicleMakeNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehicleMakeNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleMakeNewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehicleMakeNewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleMakeNewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehicleMakeNewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehicleMakeNewRO.Location = New System.Drawing.Point(401, 161)
        Me.txtVehicleMakeNewRO.Name = "txtVehicleMakeNewRO"
        Me.txtVehicleMakeNewRO.PlaceholderText = ""
        Me.txtVehicleMakeNewRO.SelectedText = ""
        Me.txtVehicleMakeNewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehicleMakeNewRO.TabIndex = 58
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.BackColor = System.Drawing.Color.Transparent
        Me.Label29.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label29.ForeColor = System.Drawing.Color.Black
        Me.Label29.Location = New System.Drawing.Point(116, 281)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(93, 19)
        Me.Label29.TabIndex = 49
        Me.Label29.Text = "Plate Number"
        '
        'btnSaveNewRO
        '
        Me.btnSaveNewRO.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveNewRO.BorderRadius = 10
        Me.btnSaveNewRO.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewRO.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewRO.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveNewRO.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveNewRO.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveNewRO.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveNewRO.ForeColor = System.Drawing.Color.White
        Me.btnSaveNewRO.Location = New System.Drawing.Point(446, 537)
        Me.btnSaveNewRO.Name = "btnSaveNewRO"
        Me.btnSaveNewRO.Size = New System.Drawing.Size(176, 42)
        Me.btnSaveNewRO.TabIndex = 20
        Me.btnSaveNewRO.Text = "Save"
        '
        'txtFullnameNewRO
        '
        Me.txtFullnameNewRO.Animated = True
        Me.txtFullnameNewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtFullnameNewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtFullnameNewRO.BorderRadius = 8
        Me.txtFullnameNewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFullnameNewRO.DefaultText = ""
        Me.txtFullnameNewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFullnameNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFullnameNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullnameNewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullnameNewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullnameNewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFullnameNewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullnameNewRO.Location = New System.Drawing.Point(109, 161)
        Me.txtFullnameNewRO.Name = "txtFullnameNewRO"
        Me.txtFullnameNewRO.PlaceholderText = ""
        Me.txtFullnameNewRO.ReadOnly = True
        Me.txtFullnameNewRO.SelectedText = ""
        Me.txtFullnameNewRO.Size = New System.Drawing.Size(265, 37)
        Me.txtFullnameNewRO.TabIndex = 12
        '
        'txtVehiclePlateNumberNewRO
        '
        Me.txtVehiclePlateNumberNewRO.Animated = True
        Me.txtVehiclePlateNumberNewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtVehiclePlateNumberNewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtVehiclePlateNumberNewRO.BorderRadius = 8
        Me.txtVehiclePlateNumberNewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtVehiclePlateNumberNewRO.DefaultText = ""
        Me.txtVehiclePlateNumberNewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtVehiclePlateNumberNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtVehiclePlateNumberNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehiclePlateNumberNewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtVehiclePlateNumberNewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehiclePlateNumberNewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtVehiclePlateNumberNewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtVehiclePlateNumberNewRO.Location = New System.Drawing.Point(109, 293)
        Me.txtVehiclePlateNumberNewRO.Name = "txtVehiclePlateNumberNewRO"
        Me.txtVehiclePlateNumberNewRO.PlaceholderText = ""
        Me.txtVehiclePlateNumberNewRO.SelectedText = ""
        Me.txtVehiclePlateNumberNewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtVehiclePlateNumberNewRO.TabIndex = 48
        '
        'RepairOrderSearchListNewRO
        '
        Me.RepairOrderSearchListNewRO.FormattingEnabled = True
        Me.RepairOrderSearchListNewRO.Location = New System.Drawing.Point(340, 73)
        Me.RepairOrderSearchListNewRO.Name = "RepairOrderSearchListNewRO"
        Me.RepairOrderSearchListNewRO.Size = New System.Drawing.Size(421, 69)
        Me.RepairOrderSearchListNewRO.TabIndex = 17
        '
        'txtPhoneNumberNewRO
        '
        Me.txtPhoneNumberNewRO.Animated = True
        Me.txtPhoneNumberNewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtPhoneNumberNewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtPhoneNumberNewRO.BorderRadius = 8
        Me.txtPhoneNumberNewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtPhoneNumberNewRO.DefaultText = ""
        Me.txtPhoneNumberNewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtPhoneNumberNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtPhoneNumberNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumberNewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtPhoneNumberNewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumberNewRO.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtPhoneNumberNewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtPhoneNumberNewRO.Location = New System.Drawing.Point(109, 226)
        Me.txtPhoneNumberNewRO.Name = "txtPhoneNumberNewRO"
        Me.txtPhoneNumberNewRO.PlaceholderText = ""
        Me.txtPhoneNumberNewRO.ReadOnly = True
        Me.txtPhoneNumberNewRO.SelectedText = ""
        Me.txtPhoneNumberNewRO.Size = New System.Drawing.Size(265, 36)
        Me.txtPhoneNumberNewRO.TabIndex = 10
        '
        'txtRepairOrderSearchNewRO
        '
        Me.txtRepairOrderSearchNewRO.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtRepairOrderSearchNewRO.Animated = True
        Me.txtRepairOrderSearchNewRO.BackColor = System.Drawing.Color.Transparent
        Me.txtRepairOrderSearchNewRO.BorderColor = System.Drawing.Color.Silver
        Me.txtRepairOrderSearchNewRO.BorderRadius = 15
        Me.txtRepairOrderSearchNewRO.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtRepairOrderSearchNewRO.DefaultText = ""
        Me.txtRepairOrderSearchNewRO.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtRepairOrderSearchNewRO.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtRepairOrderSearchNewRO.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRepairOrderSearchNewRO.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtRepairOrderSearchNewRO.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRepairOrderSearchNewRO.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtRepairOrderSearchNewRO.ForeColor = System.Drawing.Color.Black
        Me.txtRepairOrderSearchNewRO.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtRepairOrderSearchNewRO.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtRepairOrderSearchNewRO.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtRepairOrderSearchNewRO.Location = New System.Drawing.Point(325, 36)
        Me.txtRepairOrderSearchNewRO.Name = "txtRepairOrderSearchNewRO"
        Me.txtRepairOrderSearchNewRO.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtRepairOrderSearchNewRO.PlaceholderText = "Search"
        Me.txtRepairOrderSearchNewRO.SelectedText = ""
        Me.txtRepairOrderSearchNewRO.Size = New System.Drawing.Size(448, 34)
        Me.txtRepairOrderSearchNewRO.TabIndex = 1
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.Label30.Location = New System.Drawing.Point(456, 5)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(167, 28)
        Me.Label30.TabIndex = 0
        Me.Label30.Text = "New Repair Order"
        '
        'FrmRepairOrders
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1171, 720)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.TopPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmRepairOrders"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmRepairOrders"
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.ViewROPanel.ResumeLayout(False)
        Me.ViewROPanel.PerformLayout()
        Me.FromAppointmentsPanel.ResumeLayout(False)
        Me.FromAppointmentsPanel.PerformLayout()
        Me.NewROPanel.ResumeLayout(False)
        Me.NewROPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents Label10 As Label
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents FromAppointmentsPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnCancel As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents RepairOrderSearchList As ListBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPhoneNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtRepairOrderSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblView As Label
    Friend WithEvents btnAddFromAppointment As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewRO As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnNewRO As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label12 As Label
    Friend WithEvents txtVehiclePlateNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtVehicleYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtVehicleModel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtVehicleMake As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents FromAppointmentServiceSearchList As ListBox
    Friend WithEvents txtFromAppointmentSearchForService As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents ReasonForVisitFA As RichTextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents cbViewAppointmentStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cbAppointmentTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents ViewAppointmentDateTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSaveEdits As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ViewROPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents Label2 As Label
    Friend WithEvents ViewROcbAppointmentTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents ViewROViewAppointmentDateTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label11 As Label
    Friend WithEvents ViewROcbViewAppointmentStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents ViewROServiceSearchList As ListBox
    Friend WithEvents txtViewROSearchForService As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents ReasonForVisitViewRO As RichTextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents txtVehicleYearViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtVehicleModelViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtVehicleMakeViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents btnEditRepairOrderViewRO As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtFullnameViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtVehiclePlateNumberViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents RepairOrderSearchListViewRO As ListBox
    Friend WithEvents txtPhoneNumberViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtRepairOrderSearchViewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents NewROPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents Label21 As Label
    Friend WithEvents NewROcbAppointmentTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents NewROViewAppointmentDateTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label22 As Label
    Friend WithEvents NewROcbViewAppointmentStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents NewROServiceSearchList As ListBox
    Friend WithEvents NewROSearchForService As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents ReasonForVisitNewRO As RichTextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents txtVehicleYearNewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents txtVehicleModelNewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label28 As Label
    Friend WithEvents txtVehicleMakeNewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents btnSaveNewRO As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtFullnameNewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtVehiclePlateNumberNewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents RepairOrderSearchListNewRO As ListBox
    Friend WithEvents txtPhoneNumberNewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtRepairOrderSearchNewRO As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label30 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents cbFromAppointmentMechanic As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Label32 As Label
    Friend WithEvents vbViewRoMechanic As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Label31 As Label
    Friend WithEvents cbNewRoMechanic As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents chkViewOldRO As Guna.UI2.WinForms.Guna2CheckBox
End Class
