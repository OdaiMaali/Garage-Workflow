<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAppointments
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAppointments))
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.ViewAppointmentsPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.cbAppointmentTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btnCancelNoEdits = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.cbViewAppointmentStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.ViewAppointmentServiceSearchList = New System.Windows.Forms.ListBox()
        Me.txtViewAppointmentSearchForService = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox()
        Me.ViewAppointmentDateTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtViewAppointmentYear = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtViewAppointmentModel = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtViewAppointmentMake = New Guna.UI2.WinForms.Guna2TextBox()
        Me.ViewAppointmentCustomerVehicleSearchList = New System.Windows.Forms.ListBox()
        Me.txtViewAppointmentCustomerSearchForVehicle = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtViewAppointmentFullName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtViewAppointmentPlateNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSaveEditToAppointment = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblFindAppointment = New System.Windows.Forms.Label()
        Me.AddAppointmentPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.cbNewAppointmentTime = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.ServiceSearchList = New System.Windows.Forms.ListBox()
        Me.txtSearchForService = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.rtbReasonForService = New System.Windows.Forms.RichTextBox()
        Me.dtpNewAppointmentDateTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.lblVehicleYear = New System.Windows.Forms.Label()
        Me.txtVehicleYear = New Guna.UI2.WinForms.Guna2TextBox()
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
        Me.lblAddAPpointment = New System.Windows.Forms.Label()
        Me.btnViewAppointments = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddAppointment = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.TopPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.ViewAppointmentsPanel.SuspendLayout()
        Me.AddAppointmentPanel.SuspendLayout()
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
        Me.TopPanel.Size = New System.Drawing.Size(1744, 30)
        Me.TopPanel.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(5, 5)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(103, 20)
        Me.Label10.TabIndex = 40
        Me.Label10.Text = "Appointments"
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
        Me.btnExit.Location = New System.Drawing.Point(1701, 0)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.btnExit.Size = New System.Drawing.Size(45, 26)
        Me.btnExit.TabIndex = 0
        Me.btnExit.UseTransparentBackground = True
        '
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.ViewAppointmentsPanel)
        Me.MainPanel.Controls.Add(Me.AddAppointmentPanel)
        Me.MainPanel.Controls.Add(Me.btnViewAppointments)
        Me.MainPanel.Controls.Add(Me.btnAddAppointment)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 30)
        Me.MainPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1744, 769)
        Me.MainPanel.TabIndex = 3
        '
        'ViewAppointmentsPanel
        '
        Me.ViewAppointmentsPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewAppointmentsPanel.Controls.Add(Me.cbAppointmentTime)
        Me.ViewAppointmentsPanel.Controls.Add(Me.Label9)
        Me.ViewAppointmentsPanel.Controls.Add(Me.btnCancelNoEdits)
        Me.ViewAppointmentsPanel.Controls.Add(Me.cbViewAppointmentStatus)
        Me.ViewAppointmentsPanel.Controls.Add(Me.ViewAppointmentServiceSearchList)
        Me.ViewAppointmentsPanel.Controls.Add(Me.txtViewAppointmentSearchForService)
        Me.ViewAppointmentsPanel.Controls.Add(Me.Label2)
        Me.ViewAppointmentsPanel.Controls.Add(Me.RichTextBox1)
        Me.ViewAppointmentsPanel.Controls.Add(Me.ViewAppointmentDateTime)
        Me.ViewAppointmentsPanel.Controls.Add(Me.Label3)
        Me.ViewAppointmentsPanel.Controls.Add(Me.txtViewAppointmentYear)
        Me.ViewAppointmentsPanel.Controls.Add(Me.Label4)
        Me.ViewAppointmentsPanel.Controls.Add(Me.txtViewAppointmentModel)
        Me.ViewAppointmentsPanel.Controls.Add(Me.Label5)
        Me.ViewAppointmentsPanel.Controls.Add(Me.txtViewAppointmentMake)
        Me.ViewAppointmentsPanel.Controls.Add(Me.ViewAppointmentCustomerVehicleSearchList)
        Me.ViewAppointmentsPanel.Controls.Add(Me.txtViewAppointmentCustomerSearchForVehicle)
        Me.ViewAppointmentsPanel.Controls.Add(Me.Label6)
        Me.ViewAppointmentsPanel.Controls.Add(Me.txtViewAppointmentFullName)
        Me.ViewAppointmentsPanel.Controls.Add(Me.Label7)
        Me.ViewAppointmentsPanel.Controls.Add(Me.txtViewAppointmentPlateNumber)
        Me.ViewAppointmentsPanel.Controls.Add(Me.btnSaveEditToAppointment)
        Me.ViewAppointmentsPanel.Controls.Add(Me.lblFindAppointment)
        Me.ViewAppointmentsPanel.FillColor = System.Drawing.Color.White
        Me.ViewAppointmentsPanel.Location = New System.Drawing.Point(274, 50)
        Me.ViewAppointmentsPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.ViewAppointmentsPanel.Name = "ViewAppointmentsPanel"
        Me.ViewAppointmentsPanel.Radius = 15
        Me.ViewAppointmentsPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewAppointmentsPanel.Size = New System.Drawing.Size(1248, 705)
        Me.ViewAppointmentsPanel.TabIndex = 39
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
        Me.cbAppointmentTime.Location = New System.Drawing.Point(803, 316)
        Me.cbAppointmentTime.Name = "cbAppointmentTime"
        Me.cbAppointmentTime.Size = New System.Drawing.Size(140, 36)
        Me.cbAppointmentTime.TabIndex = 47
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(860, 208)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 23)
        Me.Label9.TabIndex = 41
        Me.Label9.Text = "Status"
        '
        'btnCancelNoEdits
        '
        Me.btnCancelNoEdits.BackColor = System.Drawing.Color.Transparent
        Me.btnCancelNoEdits.BorderRadius = 10
        Me.btnCancelNoEdits.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCancelNoEdits.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCancelNoEdits.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCancelNoEdits.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCancelNoEdits.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCancelNoEdits.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnCancelNoEdits.FillColor2 = System.Drawing.Color.Violet
        Me.btnCancelNoEdits.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancelNoEdits.ForeColor = System.Drawing.Color.White
        Me.btnCancelNoEdits.Location = New System.Drawing.Point(632, 635)
        Me.btnCancelNoEdits.Margin = New System.Windows.Forms.Padding(4)
        Me.btnCancelNoEdits.Name = "btnCancelNoEdits"
        Me.btnCancelNoEdits.Size = New System.Drawing.Size(235, 52)
        Me.btnCancelNoEdits.TabIndex = 40
        Me.btnCancelNoEdits.Text = "Cancel"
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
        Me.cbViewAppointmentStatus.Location = New System.Drawing.Point(848, 224)
        Me.cbViewAppointmentStatus.Margin = New System.Windows.Forms.Padding(4)
        Me.cbViewAppointmentStatus.Name = "cbViewAppointmentStatus"
        Me.cbViewAppointmentStatus.Size = New System.Drawing.Size(351, 36)
        Me.cbViewAppointmentStatus.TabIndex = 39
        '
        'ViewAppointmentServiceSearchList
        '
        Me.ViewAppointmentServiceSearchList.FormattingEnabled = True
        Me.ViewAppointmentServiceSearchList.ItemHeight = 16
        Me.ViewAppointmentServiceSearchList.Location = New System.Drawing.Point(448, 428)
        Me.ViewAppointmentServiceSearchList.Margin = New System.Windows.Forms.Padding(4)
        Me.ViewAppointmentServiceSearchList.Name = "ViewAppointmentServiceSearchList"
        Me.ViewAppointmentServiceSearchList.Size = New System.Drawing.Size(329, 52)
        Me.ViewAppointmentServiceSearchList.TabIndex = 38
        '
        'txtViewAppointmentSearchForService
        '
        Me.txtViewAppointmentSearchForService.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtViewAppointmentSearchForService.Animated = True
        Me.txtViewAppointmentSearchForService.BackColor = System.Drawing.Color.Transparent
        Me.txtViewAppointmentSearchForService.BorderColor = System.Drawing.Color.Silver
        Me.txtViewAppointmentSearchForService.BorderRadius = 15
        Me.txtViewAppointmentSearchForService.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewAppointmentSearchForService.DefaultText = ""
        Me.txtViewAppointmentSearchForService.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewAppointmentSearchForService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewAppointmentSearchForService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentSearchForService.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentSearchForService.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentSearchForService.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtViewAppointmentSearchForService.ForeColor = System.Drawing.Color.Black
        Me.txtViewAppointmentSearchForService.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentSearchForService.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtViewAppointmentSearchForService.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtViewAppointmentSearchForService.Location = New System.Drawing.Point(423, 383)
        Me.txtViewAppointmentSearchForService.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtViewAppointmentSearchForService.Name = "txtViewAppointmentSearchForService"
        Me.txtViewAppointmentSearchForService.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtViewAppointmentSearchForService.PlaceholderText = "Search"
        Me.txtViewAppointmentSearchForService.SelectedText = ""
        Me.txtViewAppointmentSearchForService.Size = New System.Drawing.Size(380, 42)
        Me.txtViewAppointmentSearchForService.TabIndex = 37
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(539, 485)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(131, 23)
        Me.Label2.TabIndex = 36
        Me.Label2.Text = "Reason For Visit"
        '
        'RichTextBox1
        '
        Me.RichTextBox1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.RichTextBox1.Location = New System.Drawing.Point(363, 500)
        Me.RichTextBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.Size = New System.Drawing.Size(503, 117)
        Me.RichTextBox1.TabIndex = 35
        Me.RichTextBox1.Text = ""
        '
        'ViewAppointmentDateTime
        '
        Me.ViewAppointmentDateTime.Animated = True
        Me.ViewAppointmentDateTime.BorderRadius = 8
        Me.ViewAppointmentDateTime.Checked = True
        Me.ViewAppointmentDateTime.FillColor = System.Drawing.Color.White
        Me.ViewAppointmentDateTime.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.ViewAppointmentDateTime.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.ViewAppointmentDateTime.Location = New System.Drawing.Point(443, 313)
        Me.ViewAppointmentDateTime.Margin = New System.Windows.Forms.Padding(4)
        Me.ViewAppointmentDateTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.ViewAppointmentDateTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.ViewAppointmentDateTime.Name = "ViewAppointmentDateTime"
        Me.ViewAppointmentDateTime.Size = New System.Drawing.Size(353, 44)
        Me.ViewAppointmentDateTime.TabIndex = 34
        Me.ViewAppointmentDateTime.UseTransparentBackground = True
        Me.ViewAppointmentDateTime.Value = New Date(2026, 12, 5, 16, 10, 15, 314)
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(64, 297)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(101, 23)
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "Vehicle Year"
        '
        'txtViewAppointmentYear
        '
        Me.txtViewAppointmentYear.Animated = True
        Me.txtViewAppointmentYear.BackColor = System.Drawing.Color.Transparent
        Me.txtViewAppointmentYear.BorderColor = System.Drawing.Color.Silver
        Me.txtViewAppointmentYear.BorderRadius = 8
        Me.txtViewAppointmentYear.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewAppointmentYear.DefaultText = ""
        Me.txtViewAppointmentYear.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewAppointmentYear.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewAppointmentYear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentYear.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentYear.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentYear.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewAppointmentYear.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentYear.Location = New System.Drawing.Point(55, 313)
        Me.txtViewAppointmentYear.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtViewAppointmentYear.Name = "txtViewAppointmentYear"
        Me.txtViewAppointmentYear.PlaceholderText = ""
        Me.txtViewAppointmentYear.ReadOnly = True
        Me.txtViewAppointmentYear.SelectedText = ""
        Me.txtViewAppointmentYear.Size = New System.Drawing.Size(353, 44)
        Me.txtViewAppointmentYear.TabIndex = 32
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(452, 208)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(117, 23)
        Me.Label4.TabIndex = 29
        Me.Label4.Text = "Vehicle Model"
        '
        'txtViewAppointmentModel
        '
        Me.txtViewAppointmentModel.Animated = True
        Me.txtViewAppointmentModel.BackColor = System.Drawing.Color.Transparent
        Me.txtViewAppointmentModel.BorderColor = System.Drawing.Color.Silver
        Me.txtViewAppointmentModel.BorderRadius = 8
        Me.txtViewAppointmentModel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewAppointmentModel.DefaultText = ""
        Me.txtViewAppointmentModel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewAppointmentModel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewAppointmentModel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentModel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentModel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentModel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewAppointmentModel.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentModel.Location = New System.Drawing.Point(443, 224)
        Me.txtViewAppointmentModel.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtViewAppointmentModel.Name = "txtViewAppointmentModel"
        Me.txtViewAppointmentModel.PlaceholderText = ""
        Me.txtViewAppointmentModel.ReadOnly = True
        Me.txtViewAppointmentModel.SelectedText = ""
        Me.txtViewAppointmentModel.Size = New System.Drawing.Size(353, 44)
        Me.txtViewAppointmentModel.TabIndex = 28
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(452, 129)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(110, 23)
        Me.Label5.TabIndex = 27
        Me.Label5.Text = "Vehicle Make"
        '
        'txtViewAppointmentMake
        '
        Me.txtViewAppointmentMake.Animated = True
        Me.txtViewAppointmentMake.BackColor = System.Drawing.Color.Transparent
        Me.txtViewAppointmentMake.BorderColor = System.Drawing.Color.Silver
        Me.txtViewAppointmentMake.BorderRadius = 8
        Me.txtViewAppointmentMake.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewAppointmentMake.DefaultText = ""
        Me.txtViewAppointmentMake.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewAppointmentMake.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewAppointmentMake.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentMake.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentMake.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentMake.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewAppointmentMake.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentMake.Location = New System.Drawing.Point(443, 144)
        Me.txtViewAppointmentMake.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtViewAppointmentMake.Name = "txtViewAppointmentMake"
        Me.txtViewAppointmentMake.PlaceholderText = ""
        Me.txtViewAppointmentMake.ReadOnly = True
        Me.txtViewAppointmentMake.SelectedText = ""
        Me.txtViewAppointmentMake.Size = New System.Drawing.Size(353, 44)
        Me.txtViewAppointmentMake.TabIndex = 26
        '
        'ViewAppointmentCustomerVehicleSearchList
        '
        Me.ViewAppointmentCustomerVehicleSearchList.FormattingEnabled = True
        Me.ViewAppointmentCustomerVehicleSearchList.ItemHeight = 16
        Me.ViewAppointmentCustomerVehicleSearchList.Location = New System.Drawing.Point(363, 68)
        Me.ViewAppointmentCustomerVehicleSearchList.Margin = New System.Windows.Forms.Padding(4)
        Me.ViewAppointmentCustomerVehicleSearchList.Name = "ViewAppointmentCustomerVehicleSearchList"
        Me.ViewAppointmentCustomerVehicleSearchList.Size = New System.Drawing.Size(560, 52)
        Me.ViewAppointmentCustomerVehicleSearchList.TabIndex = 25
        '
        'txtViewAppointmentCustomerSearchForVehicle
        '
        Me.txtViewAppointmentCustomerSearchForVehicle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtViewAppointmentCustomerSearchForVehicle.Animated = True
        Me.txtViewAppointmentCustomerSearchForVehicle.BackColor = System.Drawing.Color.Transparent
        Me.txtViewAppointmentCustomerSearchForVehicle.BorderColor = System.Drawing.Color.Silver
        Me.txtViewAppointmentCustomerSearchForVehicle.BorderRadius = 15
        Me.txtViewAppointmentCustomerSearchForVehicle.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewAppointmentCustomerSearchForVehicle.DefaultText = ""
        Me.txtViewAppointmentCustomerSearchForVehicle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewAppointmentCustomerSearchForVehicle.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewAppointmentCustomerSearchForVehicle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentCustomerSearchForVehicle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentCustomerSearchForVehicle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentCustomerSearchForVehicle.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtViewAppointmentCustomerSearchForVehicle.ForeColor = System.Drawing.Color.Black
        Me.txtViewAppointmentCustomerSearchForVehicle.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentCustomerSearchForVehicle.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtViewAppointmentCustomerSearchForVehicle.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtViewAppointmentCustomerSearchForVehicle.Location = New System.Drawing.Point(344, 23)
        Me.txtViewAppointmentCustomerSearchForVehicle.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtViewAppointmentCustomerSearchForVehicle.Name = "txtViewAppointmentCustomerSearchForVehicle"
        Me.txtViewAppointmentCustomerSearchForVehicle.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtViewAppointmentCustomerSearchForVehicle.PlaceholderText = "Search"
        Me.txtViewAppointmentCustomerSearchForVehicle.SelectedText = ""
        Me.txtViewAppointmentCustomerSearchForVehicle.Size = New System.Drawing.Size(597, 42)
        Me.txtViewAppointmentCustomerSearchForVehicle.TabIndex = 24
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(64, 128)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(79, 23)
        Me.Label6.TabIndex = 23
        Me.Label6.Text = "Fullname"
        '
        'txtViewAppointmentFullName
        '
        Me.txtViewAppointmentFullName.Animated = True
        Me.txtViewAppointmentFullName.BackColor = System.Drawing.Color.Transparent
        Me.txtViewAppointmentFullName.BorderColor = System.Drawing.Color.Silver
        Me.txtViewAppointmentFullName.BorderRadius = 8
        Me.txtViewAppointmentFullName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewAppointmentFullName.DefaultText = ""
        Me.txtViewAppointmentFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewAppointmentFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewAppointmentFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentFullName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewAppointmentFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentFullName.Location = New System.Drawing.Point(55, 144)
        Me.txtViewAppointmentFullName.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtViewAppointmentFullName.Name = "txtViewAppointmentFullName"
        Me.txtViewAppointmentFullName.PlaceholderText = ""
        Me.txtViewAppointmentFullName.ReadOnly = True
        Me.txtViewAppointmentFullName.SelectedText = ""
        Me.txtViewAppointmentFullName.Size = New System.Drawing.Size(353, 44)
        Me.txtViewAppointmentFullName.TabIndex = 22
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(64, 208)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(116, 23)
        Me.Label7.TabIndex = 21
        Me.Label7.Text = "Plate Number"
        '
        'txtViewAppointmentPlateNumber
        '
        Me.txtViewAppointmentPlateNumber.Animated = True
        Me.txtViewAppointmentPlateNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtViewAppointmentPlateNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtViewAppointmentPlateNumber.BorderRadius = 8
        Me.txtViewAppointmentPlateNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewAppointmentPlateNumber.DefaultText = ""
        Me.txtViewAppointmentPlateNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewAppointmentPlateNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewAppointmentPlateNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentPlateNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewAppointmentPlateNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentPlateNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewAppointmentPlateNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewAppointmentPlateNumber.Location = New System.Drawing.Point(55, 224)
        Me.txtViewAppointmentPlateNumber.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtViewAppointmentPlateNumber.Name = "txtViewAppointmentPlateNumber"
        Me.txtViewAppointmentPlateNumber.PlaceholderText = ""
        Me.txtViewAppointmentPlateNumber.ReadOnly = True
        Me.txtViewAppointmentPlateNumber.SelectedText = ""
        Me.txtViewAppointmentPlateNumber.Size = New System.Drawing.Size(353, 44)
        Me.txtViewAppointmentPlateNumber.TabIndex = 20
        '
        'btnSaveEditToAppointment
        '
        Me.btnSaveEditToAppointment.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveEditToAppointment.BorderRadius = 10
        Me.btnSaveEditToAppointment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveEditToAppointment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveEditToAppointment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveEditToAppointment.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveEditToAppointment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveEditToAppointment.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveEditToAppointment.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveEditToAppointment.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveEditToAppointment.ForeColor = System.Drawing.Color.White
        Me.btnSaveEditToAppointment.Location = New System.Drawing.Point(363, 635)
        Me.btnSaveEditToAppointment.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSaveEditToAppointment.Name = "btnSaveEditToAppointment"
        Me.btnSaveEditToAppointment.Size = New System.Drawing.Size(235, 52)
        Me.btnSaveEditToAppointment.TabIndex = 19
        Me.btnSaveEditToAppointment.Text = "Save"
        '
        'lblFindAppointment
        '
        Me.lblFindAppointment.AutoSize = True
        Me.lblFindAppointment.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblFindAppointment.Location = New System.Drawing.Point(28, 23)
        Me.lblFindAppointment.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblFindAppointment.Name = "lblFindAppointment"
        Me.lblFindAppointment.Size = New System.Drawing.Size(252, 35)
        Me.lblFindAppointment.TabIndex = 0
        Me.lblFindAppointment.Text = "Find An Appointment"
        '
        'AddAppointmentPanel
        '
        Me.AddAppointmentPanel.BackColor = System.Drawing.Color.Transparent
        Me.AddAppointmentPanel.Controls.Add(Me.cbNewAppointmentTime)
        Me.AddAppointmentPanel.Controls.Add(Me.ServiceSearchList)
        Me.AddAppointmentPanel.Controls.Add(Me.txtSearchForService)
        Me.AddAppointmentPanel.Controls.Add(Me.Label1)
        Me.AddAppointmentPanel.Controls.Add(Me.rtbReasonForService)
        Me.AddAppointmentPanel.Controls.Add(Me.dtpNewAppointmentDateTime)
        Me.AddAppointmentPanel.Controls.Add(Me.lblVehicleYear)
        Me.AddAppointmentPanel.Controls.Add(Me.txtVehicleYear)
        Me.AddAppointmentPanel.Controls.Add(Me.lblVehicleModel)
        Me.AddAppointmentPanel.Controls.Add(Me.txtVehicleModel)
        Me.AddAppointmentPanel.Controls.Add(Me.lblVehicleMake)
        Me.AddAppointmentPanel.Controls.Add(Me.txtVehicleMake)
        Me.AddAppointmentPanel.Controls.Add(Me.CustomerVehicleSearchList)
        Me.AddAppointmentPanel.Controls.Add(Me.txtCustomerSearchForVehicle)
        Me.AddAppointmentPanel.Controls.Add(Me.lblAddCusFullName)
        Me.AddAppointmentPanel.Controls.Add(Me.txtAddCusFullName)
        Me.AddAppointmentPanel.Controls.Add(Me.lblVehiclePlateNumber)
        Me.AddAppointmentPanel.Controls.Add(Me.txtVehiclePlateNumber)
        Me.AddAppointmentPanel.Controls.Add(Me.btnSaveNewCus)
        Me.AddAppointmentPanel.Controls.Add(Me.lblAddAPpointment)
        Me.AddAppointmentPanel.FillColor = System.Drawing.Color.White
        Me.AddAppointmentPanel.Location = New System.Drawing.Point(270, 50)
        Me.AddAppointmentPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.AddAppointmentPanel.Name = "AddAppointmentPanel"
        Me.AddAppointmentPanel.Radius = 15
        Me.AddAppointmentPanel.ShadowColor = System.Drawing.Color.Black
        Me.AddAppointmentPanel.Size = New System.Drawing.Size(1248, 705)
        Me.AddAppointmentPanel.TabIndex = 26
        '
        'cbNewAppointmentTime
        '
        Me.cbNewAppointmentTime.BackColor = System.Drawing.Color.Transparent
        Me.cbNewAppointmentTime.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cbNewAppointmentTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbNewAppointmentTime.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbNewAppointmentTime.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cbNewAppointmentTime.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cbNewAppointmentTime.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cbNewAppointmentTime.ItemHeight = 30
        Me.cbNewAppointmentTime.Location = New System.Drawing.Point(1028, 313)
        Me.cbNewAppointmentTime.Name = "cbNewAppointmentTime"
        Me.cbNewAppointmentTime.Size = New System.Drawing.Size(140, 36)
        Me.cbNewAppointmentTime.TabIndex = 48
        '
        'ServiceSearchList
        '
        Me.ServiceSearchList.FormattingEnabled = True
        Me.ServiceSearchList.ItemHeight = 16
        Me.ServiceSearchList.Location = New System.Drawing.Point(444, 428)
        Me.ServiceSearchList.Margin = New System.Windows.Forms.Padding(4)
        Me.ServiceSearchList.Name = "ServiceSearchList"
        Me.ServiceSearchList.Size = New System.Drawing.Size(329, 52)
        Me.ServiceSearchList.TabIndex = 38
        '
        'txtSearchForService
        '
        Me.txtSearchForService.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtSearchForService.Animated = True
        Me.txtSearchForService.BackColor = System.Drawing.Color.Transparent
        Me.txtSearchForService.BorderColor = System.Drawing.Color.Silver
        Me.txtSearchForService.BorderRadius = 15
        Me.txtSearchForService.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSearchForService.DefaultText = ""
        Me.txtSearchForService.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSearchForService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSearchForService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearchForService.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSearchForService.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearchForService.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtSearchForService.ForeColor = System.Drawing.Color.Black
        Me.txtSearchForService.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearchForService.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtSearchForService.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtSearchForService.Location = New System.Drawing.Point(423, 383)
        Me.txtSearchForService.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtSearchForService.Name = "txtSearchForService"
        Me.txtSearchForService.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtSearchForService.PlaceholderText = "Search"
        Me.txtSearchForService.SelectedText = ""
        Me.txtSearchForService.Size = New System.Drawing.Size(380, 42)
        Me.txtSearchForService.TabIndex = 37
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(539, 485)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(131, 23)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "Reason For Visit"
        '
        'rtbReasonForService
        '
        Me.rtbReasonForService.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rtbReasonForService.Location = New System.Drawing.Point(363, 500)
        Me.rtbReasonForService.Margin = New System.Windows.Forms.Padding(4)
        Me.rtbReasonForService.Name = "rtbReasonForService"
        Me.rtbReasonForService.Size = New System.Drawing.Size(503, 117)
        Me.rtbReasonForService.TabIndex = 35
        Me.rtbReasonForService.Text = ""
        '
        'dtpNewAppointmentDateTime
        '
        Me.dtpNewAppointmentDateTime.Animated = True
        Me.dtpNewAppointmentDateTime.BorderRadius = 8
        Me.dtpNewAppointmentDateTime.Checked = True
        Me.dtpNewAppointmentDateTime.FillColor = System.Drawing.Color.White
        Me.dtpNewAppointmentDateTime.Font = New System.Drawing.Font("Segoe UI", 11.25!)
        Me.dtpNewAppointmentDateTime.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.dtpNewAppointmentDateTime.Location = New System.Drawing.Point(668, 313)
        Me.dtpNewAppointmentDateTime.Margin = New System.Windows.Forms.Padding(4)
        Me.dtpNewAppointmentDateTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpNewAppointmentDateTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpNewAppointmentDateTime.Name = "dtpNewAppointmentDateTime"
        Me.dtpNewAppointmentDateTime.Size = New System.Drawing.Size(353, 44)
        Me.dtpNewAppointmentDateTime.TabIndex = 34
        Me.dtpNewAppointmentDateTime.UseTransparentBackground = True
        Me.dtpNewAppointmentDateTime.Value = New Date(2026, 12, 5, 16, 10, 15, 314)
        '
        'lblVehicleYear
        '
        Me.lblVehicleYear.AutoSize = True
        Me.lblVehicleYear.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleYear.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehicleYear.ForeColor = System.Drawing.Color.Black
        Me.lblVehicleYear.Location = New System.Drawing.Point(220, 297)
        Me.lblVehicleYear.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblVehicleYear.Name = "lblVehicleYear"
        Me.lblVehicleYear.Size = New System.Drawing.Size(101, 23)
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
        Me.txtVehicleYear.Location = New System.Drawing.Point(211, 313)
        Me.txtVehicleYear.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtVehicleYear.Name = "txtVehicleYear"
        Me.txtVehicleYear.PlaceholderText = ""
        Me.txtVehicleYear.ReadOnly = True
        Me.txtVehicleYear.SelectedText = ""
        Me.txtVehicleYear.Size = New System.Drawing.Size(353, 44)
        Me.txtVehicleYear.TabIndex = 32
        '
        'lblVehicleModel
        '
        Me.lblVehicleModel.AutoSize = True
        Me.lblVehicleModel.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleModel.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehicleModel.ForeColor = System.Drawing.Color.Black
        Me.lblVehicleModel.Location = New System.Drawing.Point(677, 208)
        Me.lblVehicleModel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblVehicleModel.Name = "lblVehicleModel"
        Me.lblVehicleModel.Size = New System.Drawing.Size(117, 23)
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
        Me.txtVehicleModel.Location = New System.Drawing.Point(668, 224)
        Me.txtVehicleModel.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtVehicleModel.Name = "txtVehicleModel"
        Me.txtVehicleModel.PlaceholderText = ""
        Me.txtVehicleModel.ReadOnly = True
        Me.txtVehicleModel.SelectedText = ""
        Me.txtVehicleModel.Size = New System.Drawing.Size(353, 44)
        Me.txtVehicleModel.TabIndex = 28
        '
        'lblVehicleMake
        '
        Me.lblVehicleMake.AutoSize = True
        Me.lblVehicleMake.BackColor = System.Drawing.Color.Transparent
        Me.lblVehicleMake.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehicleMake.ForeColor = System.Drawing.Color.Black
        Me.lblVehicleMake.Location = New System.Drawing.Point(677, 129)
        Me.lblVehicleMake.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblVehicleMake.Name = "lblVehicleMake"
        Me.lblVehicleMake.Size = New System.Drawing.Size(110, 23)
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
        Me.txtVehicleMake.Location = New System.Drawing.Point(668, 144)
        Me.txtVehicleMake.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtVehicleMake.Name = "txtVehicleMake"
        Me.txtVehicleMake.PlaceholderText = ""
        Me.txtVehicleMake.ReadOnly = True
        Me.txtVehicleMake.SelectedText = ""
        Me.txtVehicleMake.Size = New System.Drawing.Size(353, 44)
        Me.txtVehicleMake.TabIndex = 26
        '
        'CustomerVehicleSearchList
        '
        Me.CustomerVehicleSearchList.FormattingEnabled = True
        Me.CustomerVehicleSearchList.ItemHeight = 16
        Me.CustomerVehicleSearchList.Location = New System.Drawing.Point(363, 69)
        Me.CustomerVehicleSearchList.Margin = New System.Windows.Forms.Padding(4)
        Me.CustomerVehicleSearchList.Name = "CustomerVehicleSearchList"
        Me.CustomerVehicleSearchList.Size = New System.Drawing.Size(560, 36)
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
        Me.txtCustomerSearchForVehicle.Location = New System.Drawing.Point(344, 23)
        Me.txtCustomerSearchForVehicle.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtCustomerSearchForVehicle.Name = "txtCustomerSearchForVehicle"
        Me.txtCustomerSearchForVehicle.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtCustomerSearchForVehicle.PlaceholderText = "Search"
        Me.txtCustomerSearchForVehicle.SelectedText = ""
        Me.txtCustomerSearchForVehicle.Size = New System.Drawing.Size(597, 42)
        Me.txtCustomerSearchForVehicle.TabIndex = 24
        '
        'lblAddCusFullName
        '
        Me.lblAddCusFullName.AutoSize = True
        Me.lblAddCusFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblAddCusFullName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAddCusFullName.ForeColor = System.Drawing.Color.Black
        Me.lblAddCusFullName.Location = New System.Drawing.Point(220, 128)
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
        Me.txtAddCusFullName.Location = New System.Drawing.Point(211, 144)
        Me.txtAddCusFullName.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtAddCusFullName.Name = "txtAddCusFullName"
        Me.txtAddCusFullName.PlaceholderText = ""
        Me.txtAddCusFullName.ReadOnly = True
        Me.txtAddCusFullName.SelectedText = ""
        Me.txtAddCusFullName.Size = New System.Drawing.Size(353, 44)
        Me.txtAddCusFullName.TabIndex = 22
        '
        'lblVehiclePlateNumber
        '
        Me.lblVehiclePlateNumber.AutoSize = True
        Me.lblVehiclePlateNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblVehiclePlateNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblVehiclePlateNumber.ForeColor = System.Drawing.Color.Black
        Me.lblVehiclePlateNumber.Location = New System.Drawing.Point(220, 208)
        Me.lblVehiclePlateNumber.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblVehiclePlateNumber.Name = "lblVehiclePlateNumber"
        Me.lblVehiclePlateNumber.Size = New System.Drawing.Size(116, 23)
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
        Me.txtVehiclePlateNumber.Location = New System.Drawing.Point(211, 224)
        Me.txtVehiclePlateNumber.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtVehiclePlateNumber.Name = "txtVehiclePlateNumber"
        Me.txtVehiclePlateNumber.PlaceholderText = ""
        Me.txtVehiclePlateNumber.ReadOnly = True
        Me.txtVehiclePlateNumber.SelectedText = ""
        Me.txtVehiclePlateNumber.Size = New System.Drawing.Size(353, 44)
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
        Me.btnSaveNewCus.Location = New System.Drawing.Point(499, 635)
        Me.btnSaveNewCus.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSaveNewCus.Name = "btnSaveNewCus"
        Me.btnSaveNewCus.Size = New System.Drawing.Size(235, 52)
        Me.btnSaveNewCus.TabIndex = 19
        Me.btnSaveNewCus.Text = "Save"
        '
        'lblAddAPpointment
        '
        Me.lblAddAPpointment.AutoSize = True
        Me.lblAddAPpointment.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblAddAPpointment.Location = New System.Drawing.Point(28, 23)
        Me.lblAddAPpointment.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblAddAPpointment.Name = "lblAddAPpointment"
        Me.lblAddAPpointment.Size = New System.Drawing.Size(271, 35)
        Me.lblAddAPpointment.TabIndex = 0
        Me.lblAddAPpointment.Text = "Add New Appointment"
        '
        'btnViewAppointments
        '
        Me.btnViewAppointments.BackColor = System.Drawing.Color.Transparent
        Me.btnViewAppointments.BorderRadius = 10
        Me.btnViewAppointments.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewAppointments.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewAppointments.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewAppointments.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewAppointments.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewAppointments.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewAppointments.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewAppointments.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewAppointments.ForeColor = System.Drawing.Color.White
        Me.btnViewAppointments.Location = New System.Drawing.Point(28, 127)
        Me.btnViewAppointments.Margin = New System.Windows.Forms.Padding(4)
        Me.btnViewAppointments.Name = "btnViewAppointments"
        Me.btnViewAppointments.Size = New System.Drawing.Size(180, 52)
        Me.btnViewAppointments.TabIndex = 28
        Me.btnViewAppointments.Text = "Find"
        '
        'btnAddAppointment
        '
        Me.btnAddAppointment.BackColor = System.Drawing.Color.Transparent
        Me.btnAddAppointment.BorderRadius = 10
        Me.btnAddAppointment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddAppointment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddAppointment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddAppointment.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddAppointment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddAppointment.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddAppointment.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddAppointment.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddAppointment.ForeColor = System.Drawing.Color.White
        Me.btnAddAppointment.Location = New System.Drawing.Point(28, 50)
        Me.btnAddAppointment.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAddAppointment.Name = "btnAddAppointment"
        Me.btnAddAppointment.Size = New System.Drawing.Size(180, 52)
        Me.btnAddAppointment.TabIndex = 27
        Me.btnAddAppointment.Text = "New"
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
        'FrmAppointments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1744, 799)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.TopPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FrmAppointments"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmAppointments"
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.ViewAppointmentsPanel.ResumeLayout(False)
        Me.ViewAppointmentsPanel.PerformLayout()
        Me.AddAppointmentPanel.ResumeLayout(False)
        Me.AddAppointmentPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents AddAppointmentPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblVehicleYear As Label
    Friend WithEvents txtVehicleYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehicleModel As Label
    Friend WithEvents txtVehicleModel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehicleMake As Label
    Friend WithEvents txtVehicleMake As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents CustomerVehicleSearchList As ListBox
    Friend WithEvents txtCustomerSearchForVehicle As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblAddCusFullName As Label
    Friend WithEvents txtAddCusFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblVehiclePlateNumber As Label
    Friend WithEvents txtVehiclePlateNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSaveNewCus As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblAddAPpointment As Label
    Friend WithEvents dtpNewAppointmentDateTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents rtbReasonForService As RichTextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents ServiceSearchList As ListBox
    Friend WithEvents txtSearchForService As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnAddAppointment As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewAppointments As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ViewAppointmentsPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents cbViewAppointmentStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents ViewAppointmentServiceSearchList As ListBox
    Friend WithEvents txtViewAppointmentSearchForService As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents RichTextBox1 As RichTextBox
    Friend WithEvents ViewAppointmentDateTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents txtViewAppointmentYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtViewAppointmentModel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtViewAppointmentMake As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents ViewAppointmentCustomerVehicleSearchList As ListBox
    Friend WithEvents txtViewAppointmentCustomerSearchForVehicle As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtViewAppointmentFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtViewAppointmentPlateNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSaveEditToAppointment As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblFindAppointment As Label
    Friend WithEvents btnCancelNoEdits As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents cbAppointmentTime As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents cbNewAppointmentTime As Guna.UI2.WinForms.Guna2ComboBox
End Class
