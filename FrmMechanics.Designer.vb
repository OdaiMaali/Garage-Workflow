<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMechanics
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMechanics))
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.EditMechanicPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnEditSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtEditFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtEditPhoneNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblEdit = New System.Windows.Forms.Label()
        Me.AddMechanicPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.lblAddFullName = New System.Windows.Forms.Label()
        Me.txtAddFullName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblAddPhoneNumber = New System.Windows.Forms.Label()
        Me.txtAddPhoneNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSaveNew = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblAdd = New System.Windows.Forms.Label()
        Me.ViewMechanicPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.btnEditMechanic = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.MechanicSearchList = New System.Windows.Forms.ListBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtFullname = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPhoneNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtMechanicSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblView = New System.Windows.Forms.Label()
        Me.btnAddNewMechanic = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnViewMechanics = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnDeleteMechanic = New Guna.UI2.WinForms.Guna2Button()
        Me.TopPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.EditMechanicPanel.SuspendLayout()
        Me.AddMechanicPanel.SuspendLayout()
        Me.ViewMechanicPanel.SuspendLayout()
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
        Me.TopPanel.Size = New System.Drawing.Size(900, 24)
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
        Me.Label10.Size = New System.Drawing.Size(64, 15)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Mechanics"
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
        Me.btnExit.Location = New System.Drawing.Point(868, 0)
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
        Me.MainPanel.Controls.Add(Me.ViewMechanicPanel)
        Me.MainPanel.Controls.Add(Me.EditMechanicPanel)
        Me.MainPanel.Controls.Add(Me.AddMechanicPanel)
        Me.MainPanel.Controls.Add(Me.btnAddNewMechanic)
        Me.MainPanel.Controls.Add(Me.btnViewMechanics)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 24)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(900, 508)
        Me.MainPanel.TabIndex = 22
        '
        'EditMechanicPanel
        '
        Me.EditMechanicPanel.BackColor = System.Drawing.Color.Transparent
        Me.EditMechanicPanel.Controls.Add(Me.btnEditSave)
        Me.EditMechanicPanel.Controls.Add(Me.Label1)
        Me.EditMechanicPanel.Controls.Add(Me.txtEditFullname)
        Me.EditMechanicPanel.Controls.Add(Me.Label2)
        Me.EditMechanicPanel.Controls.Add(Me.txtEditPhoneNumber)
        Me.EditMechanicPanel.Controls.Add(Me.lblEdit)
        Me.EditMechanicPanel.FillColor = System.Drawing.Color.White
        Me.EditMechanicPanel.Location = New System.Drawing.Point(52, 65)
        Me.EditMechanicPanel.Name = "EditMechanicPanel"
        Me.EditMechanicPanel.Radius = 15
        Me.EditMechanicPanel.ShadowColor = System.Drawing.Color.Black
        Me.EditMechanicPanel.Size = New System.Drawing.Size(793, 431)
        Me.EditMechanicPanel.TabIndex = 21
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
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(272, 131)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 19)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Fullname"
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
        Me.txtEditFullname.Location = New System.Drawing.Point(265, 152)
        Me.txtEditFullname.Name = "txtEditFullname"
        Me.txtEditFullname.PlaceholderText = ""
        Me.txtEditFullname.SelectedText = ""
        Me.txtEditFullname.Size = New System.Drawing.Size(265, 36)
        Me.txtEditFullname.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(272, 196)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(102, 19)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Phone Number"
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
        Me.txtEditPhoneNumber.Location = New System.Drawing.Point(265, 218)
        Me.txtEditPhoneNumber.Name = "txtEditPhoneNumber"
        Me.txtEditPhoneNumber.PlaceholderText = ""
        Me.txtEditPhoneNumber.SelectedText = ""
        Me.txtEditPhoneNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtEditPhoneNumber.TabIndex = 1
        '
        'lblEdit
        '
        Me.lblEdit.AutoSize = True
        Me.lblEdit.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblEdit.Location = New System.Drawing.Point(21, 19)
        Me.lblEdit.Name = "lblEdit"
        Me.lblEdit.Size = New System.Drawing.Size(134, 28)
        Me.lblEdit.TabIndex = 0
        Me.lblEdit.Text = "Edit Mechanic"
        '
        'AddMechanicPanel
        '
        Me.AddMechanicPanel.BackColor = System.Drawing.Color.Transparent
        Me.AddMechanicPanel.Controls.Add(Me.lblAddFullName)
        Me.AddMechanicPanel.Controls.Add(Me.txtAddFullName)
        Me.AddMechanicPanel.Controls.Add(Me.lblAddPhoneNumber)
        Me.AddMechanicPanel.Controls.Add(Me.txtAddPhoneNumber)
        Me.AddMechanicPanel.Controls.Add(Me.btnSaveNew)
        Me.AddMechanicPanel.Controls.Add(Me.lblAdd)
        Me.AddMechanicPanel.FillColor = System.Drawing.Color.White
        Me.AddMechanicPanel.Location = New System.Drawing.Point(52, 65)
        Me.AddMechanicPanel.Name = "AddMechanicPanel"
        Me.AddMechanicPanel.Radius = 15
        Me.AddMechanicPanel.ShadowColor = System.Drawing.Color.Black
        Me.AddMechanicPanel.Size = New System.Drawing.Size(793, 431)
        Me.AddMechanicPanel.TabIndex = 3
        '
        'lblAddFullName
        '
        Me.lblAddFullName.AutoSize = True
        Me.lblAddFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblAddFullName.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAddFullName.ForeColor = System.Drawing.Color.Black
        Me.lblAddFullName.Location = New System.Drawing.Point(267, 139)
        Me.lblAddFullName.Name = "lblAddFullName"
        Me.lblAddFullName.Size = New System.Drawing.Size(64, 19)
        Me.lblAddFullName.TabIndex = 23
        Me.lblAddFullName.Text = "Fullname"
        '
        'txtAddFullName
        '
        Me.txtAddFullName.Animated = True
        Me.txtAddFullName.BackColor = System.Drawing.Color.Transparent
        Me.txtAddFullName.BorderColor = System.Drawing.Color.Silver
        Me.txtAddFullName.BorderRadius = 8
        Me.txtAddFullName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddFullName.DefaultText = ""
        Me.txtAddFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddFullName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddFullName.Location = New System.Drawing.Point(260, 152)
        Me.txtAddFullName.Name = "txtAddFullName"
        Me.txtAddFullName.PlaceholderText = ""
        Me.txtAddFullName.SelectedText = ""
        Me.txtAddFullName.Size = New System.Drawing.Size(265, 36)
        Me.txtAddFullName.TabIndex = 22
        '
        'lblAddPhoneNumber
        '
        Me.lblAddPhoneNumber.AutoSize = True
        Me.lblAddPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblAddPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAddPhoneNumber.ForeColor = System.Drawing.Color.Black
        Me.lblAddPhoneNumber.Location = New System.Drawing.Point(267, 204)
        Me.lblAddPhoneNumber.Name = "lblAddPhoneNumber"
        Me.lblAddPhoneNumber.Size = New System.Drawing.Size(102, 19)
        Me.lblAddPhoneNumber.TabIndex = 21
        Me.lblAddPhoneNumber.Text = "Phone Number"
        '
        'txtAddPhoneNumber
        '
        Me.txtAddPhoneNumber.Animated = True
        Me.txtAddPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtAddPhoneNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtAddPhoneNumber.BorderRadius = 8
        Me.txtAddPhoneNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddPhoneNumber.DefaultText = ""
        Me.txtAddPhoneNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddPhoneNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddPhoneNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddPhoneNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddPhoneNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddPhoneNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddPhoneNumber.Location = New System.Drawing.Point(260, 217)
        Me.txtAddPhoneNumber.Name = "txtAddPhoneNumber"
        Me.txtAddPhoneNumber.PlaceholderText = ""
        Me.txtAddPhoneNumber.SelectedText = ""
        Me.txtAddPhoneNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtAddPhoneNumber.TabIndex = 20
        '
        'btnSaveNew
        '
        Me.btnSaveNew.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveNew.BorderRadius = 10
        Me.btnSaveNew.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNew.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNew.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNew.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNew.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveNew.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveNew.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveNew.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveNew.ForeColor = System.Drawing.Color.White
        Me.btnSaveNew.Location = New System.Drawing.Point(310, 297)
        Me.btnSaveNew.Name = "btnSaveNew"
        Me.btnSaveNew.Size = New System.Drawing.Size(176, 42)
        Me.btnSaveNew.TabIndex = 19
        Me.btnSaveNew.Text = "Save"
        '
        'lblAdd
        '
        Me.lblAdd.AutoSize = True
        Me.lblAdd.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblAdd.Location = New System.Drawing.Point(21, 19)
        Me.lblAdd.Name = "lblAdd"
        Me.lblAdd.Size = New System.Drawing.Size(181, 28)
        Me.lblAdd.TabIndex = 0
        Me.lblAdd.Text = "Add New Mechanic"
        '
        'ViewMechanicPanel
        '
        Me.ViewMechanicPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewMechanicPanel.Controls.Add(Me.btnDeleteMechanic)
        Me.ViewMechanicPanel.Controls.Add(Me.btnEditMechanic)
        Me.ViewMechanicPanel.Controls.Add(Me.MechanicSearchList)
        Me.ViewMechanicPanel.Controls.Add(Me.Label3)
        Me.ViewMechanicPanel.Controls.Add(Me.txtFullname)
        Me.ViewMechanicPanel.Controls.Add(Me.Label4)
        Me.ViewMechanicPanel.Controls.Add(Me.txtPhoneNumber)
        Me.ViewMechanicPanel.Controls.Add(Me.txtMechanicSearch)
        Me.ViewMechanicPanel.Controls.Add(Me.lblView)
        Me.ViewMechanicPanel.FillColor = System.Drawing.Color.White
        Me.ViewMechanicPanel.Location = New System.Drawing.Point(52, 65)
        Me.ViewMechanicPanel.Name = "ViewMechanicPanel"
        Me.ViewMechanicPanel.Radius = 15
        Me.ViewMechanicPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewMechanicPanel.Size = New System.Drawing.Size(793, 431)
        Me.ViewMechanicPanel.TabIndex = 0
        '
        'btnEditMechanic
        '
        Me.btnEditMechanic.BackColor = System.Drawing.Color.Transparent
        Me.btnEditMechanic.BorderRadius = 10
        Me.btnEditMechanic.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditMechanic.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditMechanic.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditMechanic.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditMechanic.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditMechanic.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditMechanic.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditMechanic.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditMechanic.ForeColor = System.Drawing.Color.White
        Me.btnEditMechanic.Location = New System.Drawing.Point(311, 345)
        Me.btnEditMechanic.Name = "btnEditMechanic"
        Me.btnEditMechanic.Size = New System.Drawing.Size(176, 42)
        Me.btnEditMechanic.TabIndex = 20
        Me.btnEditMechanic.Text = "Edit"
        '
        'MechanicSearchList
        '
        Me.MechanicSearchList.FormattingEnabled = True
        Me.MechanicSearchList.Location = New System.Drawing.Point(187, 55)
        Me.MechanicSearchList.Name = "MechanicSearchList"
        Me.MechanicSearchList.Size = New System.Drawing.Size(421, 69)
        Me.MechanicSearchList.TabIndex = 17
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(267, 164)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(64, 19)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Fullname"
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
        Me.txtFullname.Location = New System.Drawing.Point(260, 177)
        Me.txtFullname.Name = "txtFullname"
        Me.txtFullname.PlaceholderText = ""
        Me.txtFullname.ReadOnly = True
        Me.txtFullname.SelectedText = ""
        Me.txtFullname.Size = New System.Drawing.Size(265, 36)
        Me.txtFullname.TabIndex = 12
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(267, 229)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(102, 19)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Phone Number"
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
        Me.txtPhoneNumber.Location = New System.Drawing.Point(260, 242)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.PlaceholderText = ""
        Me.txtPhoneNumber.ReadOnly = True
        Me.txtPhoneNumber.SelectedText = ""
        Me.txtPhoneNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtPhoneNumber.TabIndex = 10
        '
        'txtMechanicSearch
        '
        Me.txtMechanicSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtMechanicSearch.Animated = True
        Me.txtMechanicSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtMechanicSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtMechanicSearch.BorderRadius = 15
        Me.txtMechanicSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtMechanicSearch.DefaultText = ""
        Me.txtMechanicSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtMechanicSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtMechanicSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtMechanicSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtMechanicSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtMechanicSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtMechanicSearch.ForeColor = System.Drawing.Color.Black
        Me.txtMechanicSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtMechanicSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtMechanicSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtMechanicSearch.Location = New System.Drawing.Point(173, 19)
        Me.txtMechanicSearch.Name = "txtMechanicSearch"
        Me.txtMechanicSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtMechanicSearch.PlaceholderText = "Search"
        Me.txtMechanicSearch.SelectedText = ""
        Me.txtMechanicSearch.Size = New System.Drawing.Size(448, 34)
        Me.txtMechanicSearch.TabIndex = 1
        '
        'lblView
        '
        Me.lblView.AutoSize = True
        Me.lblView.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblView.Location = New System.Drawing.Point(21, 19)
        Me.lblView.Name = "lblView"
        Me.lblView.Size = New System.Drawing.Size(149, 28)
        Me.lblView.TabIndex = 0
        Me.lblView.Text = "View Mechanics"
        '
        'btnAddNewMechanic
        '
        Me.btnAddNewMechanic.BackColor = System.Drawing.Color.Transparent
        Me.btnAddNewMechanic.BorderRadius = 10
        Me.btnAddNewMechanic.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewMechanic.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewMechanic.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewMechanic.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewMechanic.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddNewMechanic.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddNewMechanic.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddNewMechanic.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewMechanic.ForeColor = System.Drawing.Color.White
        Me.btnAddNewMechanic.Location = New System.Drawing.Point(441, 8)
        Me.btnAddNewMechanic.Name = "btnAddNewMechanic"
        Me.btnAddNewMechanic.Size = New System.Drawing.Size(224, 51)
        Me.btnAddNewMechanic.TabIndex = 2
        Me.btnAddNewMechanic.Text = "New Mechanic"
        '
        'btnViewMechanics
        '
        Me.btnViewMechanics.BackColor = System.Drawing.Color.Transparent
        Me.btnViewMechanics.BorderRadius = 10
        Me.btnViewMechanics.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewMechanics.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewMechanics.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewMechanics.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewMechanics.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewMechanics.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewMechanics.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewMechanics.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewMechanics.ForeColor = System.Drawing.Color.White
        Me.btnViewMechanics.Location = New System.Drawing.Point(211, 8)
        Me.btnViewMechanics.Name = "btnViewMechanics"
        Me.btnViewMechanics.Size = New System.Drawing.Size(224, 51)
        Me.btnViewMechanics.TabIndex = 1
        Me.btnViewMechanics.Text = "View Mechanics"
        '
        'btnDeleteMechanic
        '
        Me.btnDeleteMechanic.Animated = True
        Me.btnDeleteMechanic.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteMechanic.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteMechanic.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDeleteMechanic.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDeleteMechanic.FillColor = System.Drawing.Color.Transparent
        Me.btnDeleteMechanic.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnDeleteMechanic.ForeColor = System.Drawing.Color.White
        Me.btnDeleteMechanic.Image = Global.VbFinalProject.My.Resources.Resources.bin
        Me.btnDeleteMechanic.Location = New System.Drawing.Point(745, 22)
        Me.btnDeleteMechanic.Name = "btnDeleteMechanic"
        Me.btnDeleteMechanic.Size = New System.Drawing.Size(26, 31)
        Me.btnDeleteMechanic.TabIndex = 22
        Me.btnDeleteMechanic.UseTransparentBackground = True
        '
        'FrmMechanics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 532)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.TopPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmMechanics"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmMechanics"
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.EditMechanicPanel.ResumeLayout(False)
        Me.EditMechanicPanel.PerformLayout()
        Me.AddMechanicPanel.ResumeLayout(False)
        Me.AddMechanicPanel.PerformLayout()
        Me.ViewMechanicPanel.ResumeLayout(False)
        Me.ViewMechanicPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents Label10 As Label
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents EditMechanicPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Label1 As Label
    Friend WithEvents txtEditFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEditPhoneNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblEdit As Label
    Friend WithEvents AddMechanicPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblAddFullName As Label
    Friend WithEvents txtAddFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblAddPhoneNumber As Label
    Friend WithEvents txtAddPhoneNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSaveNew As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblAdd As Label
    Friend WithEvents ViewMechanicPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditMechanic As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents MechanicSearchList As ListBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtFullname As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPhoneNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtMechanicSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblView As Label
    Friend WithEvents btnAddNewMechanic As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewMechanics As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnDeleteMechanic As Guna.UI2.WinForms.Guna2Button
End Class
