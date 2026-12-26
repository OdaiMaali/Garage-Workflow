<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmReplacementParts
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmReplacementParts))
        Me.TopPanel = New Guna.UI2.WinForms.Guna2Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.btnExit = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.btnViewParts = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddNewParts = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.btnAddPartStock = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.AddPartsStockPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtAddStockPartNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtAddStockPartQuantity = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtAddStockPartName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtAddStockPrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnAddStockSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.txtAddStockSearchList = New System.Windows.Forms.ListBox()
        Me.txtAddStockSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.ViewPartsPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtViewPartsNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtViewPartsQuantity = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtViewPartsName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtViewPartsPrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEditPart = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ViewPartsSearchList = New System.Windows.Forms.ListBox()
        Me.txtViewPartsSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblViewCustomers = New System.Windows.Forms.Label()
        Me.EditPartPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtEditPartsNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtEditPartsQuantity = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtEditPartsName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtEditPartsPrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnEditSave = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblEditService = New System.Windows.Forms.Label()
        Me.AddPartPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtAddNewPartNumber = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtAddNewPartName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtAddNewPartPrice = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSaveNewPart = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.lblAddCus = New System.Windows.Forms.Label()
        Me.Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtAddStockCost = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtViewPartsCost = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtEditPartsCost = New Guna.UI2.WinForms.Guna2TextBox()
        Me.TopPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.AddPartsStockPanel.SuspendLayout()
        Me.ViewPartsPanel.SuspendLayout()
        Me.EditPartPanel.SuspendLayout()
        Me.AddPartPanel.SuspendLayout()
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
        Me.TopPanel.Size = New System.Drawing.Size(1276, 24)
        Me.TopPanel.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(3, 6)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(105, 15)
        Me.Label10.TabIndex = 41
        Me.Label10.Text = "Replacement Parts"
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
        'MainPanel
        '
        Me.MainPanel.Controls.Add(Me.btnViewParts)
        Me.MainPanel.Controls.Add(Me.btnAddNewParts)
        Me.MainPanel.Controls.Add(Me.btnAddPartStock)
        Me.MainPanel.Controls.Add(Me.EditPartPanel)
        Me.MainPanel.Controls.Add(Me.ViewPartsPanel)
        Me.MainPanel.Controls.Add(Me.AddPartsStockPanel)
        Me.MainPanel.Controls.Add(Me.AddPartPanel)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.FillColor = System.Drawing.Color.Teal
        Me.MainPanel.FillColor2 = System.Drawing.Color.Plum
        Me.MainPanel.Location = New System.Drawing.Point(0, 24)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(1276, 547)
        Me.MainPanel.TabIndex = 9
        '
        'btnViewParts
        '
        Me.btnViewParts.BackColor = System.Drawing.Color.Transparent
        Me.btnViewParts.BorderRadius = 10
        Me.btnViewParts.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnViewParts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnViewParts.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewParts.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnViewParts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnViewParts.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnViewParts.FillColor2 = System.Drawing.Color.Violet
        Me.btnViewParts.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewParts.ForeColor = System.Drawing.Color.White
        Me.btnViewParts.Location = New System.Drawing.Point(22, 112)
        Me.btnViewParts.Name = "btnViewParts"
        Me.btnViewParts.Size = New System.Drawing.Size(224, 51)
        Me.btnViewParts.TabIndex = 1
        Me.btnViewParts.Text = "View Parts"
        '
        'btnAddNewParts
        '
        Me.btnAddNewParts.BackColor = System.Drawing.Color.Transparent
        Me.btnAddNewParts.BorderRadius = 10
        Me.btnAddNewParts.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewParts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddNewParts.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewParts.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddNewParts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddNewParts.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddNewParts.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddNewParts.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddNewParts.ForeColor = System.Drawing.Color.White
        Me.btnAddNewParts.Location = New System.Drawing.Point(22, 187)
        Me.btnAddNewParts.Name = "btnAddNewParts"
        Me.btnAddNewParts.Size = New System.Drawing.Size(224, 51)
        Me.btnAddNewParts.TabIndex = 2
        Me.btnAddNewParts.Text = "New Parts"
        '
        'btnAddPartStock
        '
        Me.btnAddPartStock.BackColor = System.Drawing.Color.Transparent
        Me.btnAddPartStock.BorderRadius = 10
        Me.btnAddPartStock.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPartStock.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddPartStock.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddPartStock.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddPartStock.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddPartStock.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddPartStock.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddPartStock.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddPartStock.ForeColor = System.Drawing.Color.White
        Me.btnAddPartStock.Location = New System.Drawing.Point(22, 265)
        Me.btnAddPartStock.Name = "btnAddPartStock"
        Me.btnAddPartStock.Size = New System.Drawing.Size(224, 51)
        Me.btnAddPartStock.TabIndex = 22
        Me.btnAddPartStock.Text = "Add Stock"
        '
        'AddPartsStockPanel
        '
        Me.AddPartsStockPanel.BackColor = System.Drawing.Color.Transparent
        Me.AddPartsStockPanel.Controls.Add(Me.Label3)
        Me.AddPartsStockPanel.Controls.Add(Me.txtAddStockCost)
        Me.AddPartsStockPanel.Controls.Add(Me.Label12)
        Me.AddPartsStockPanel.Controls.Add(Me.Label7)
        Me.AddPartsStockPanel.Controls.Add(Me.txtAddStockPartNumber)
        Me.AddPartsStockPanel.Controls.Add(Me.txtAddStockPartQuantity)
        Me.AddPartsStockPanel.Controls.Add(Me.Label8)
        Me.AddPartsStockPanel.Controls.Add(Me.txtAddStockPartName)
        Me.AddPartsStockPanel.Controls.Add(Me.Label9)
        Me.AddPartsStockPanel.Controls.Add(Me.txtAddStockPrice)
        Me.AddPartsStockPanel.Controls.Add(Me.btnAddStockSave)
        Me.AddPartsStockPanel.Controls.Add(Me.txtAddStockSearchList)
        Me.AddPartsStockPanel.Controls.Add(Me.txtAddStockSearch)
        Me.AddPartsStockPanel.Controls.Add(Me.Label11)
        Me.AddPartsStockPanel.FillColor = System.Drawing.Color.White
        Me.AddPartsStockPanel.Location = New System.Drawing.Point(270, 38)
        Me.AddPartsStockPanel.Name = "AddPartsStockPanel"
        Me.AddPartsStockPanel.Radius = 15
        Me.AddPartsStockPanel.ShadowColor = System.Drawing.Color.Black
        Me.AddPartsStockPanel.Size = New System.Drawing.Size(793, 431)
        Me.AddPartsStockPanel.TabIndex = 32
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(424, 218)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(63, 19)
        Me.Label12.TabIndex = 32
        Me.Label12.Text = "Quantity"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(424, 154)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(88, 19)
        Me.Label7.TabIndex = 33
        Me.Label7.Text = "Part Number"
        '
        'txtAddStockPartNumber
        '
        Me.txtAddStockPartNumber.Animated = True
        Me.txtAddStockPartNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtAddStockPartNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtAddStockPartNumber.BorderRadius = 8
        Me.txtAddStockPartNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddStockPartNumber.DefaultText = ""
        Me.txtAddStockPartNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddStockPartNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddStockPartNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPartNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPartNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPartNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddStockPartNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPartNumber.Location = New System.Drawing.Point(417, 166)
        Me.txtAddStockPartNumber.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddStockPartNumber.Name = "txtAddStockPartNumber"
        Me.txtAddStockPartNumber.PlaceholderText = ""
        Me.txtAddStockPartNumber.SelectedText = ""
        Me.txtAddStockPartNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtAddStockPartNumber.TabIndex = 30
        '
        'txtAddStockPartQuantity
        '
        Me.txtAddStockPartQuantity.Animated = True
        Me.txtAddStockPartQuantity.BackColor = System.Drawing.Color.Transparent
        Me.txtAddStockPartQuantity.BorderColor = System.Drawing.Color.Silver
        Me.txtAddStockPartQuantity.BorderRadius = 8
        Me.txtAddStockPartQuantity.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddStockPartQuantity.DefaultText = ""
        Me.txtAddStockPartQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddStockPartQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddStockPartQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPartQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPartQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPartQuantity.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddStockPartQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPartQuantity.Location = New System.Drawing.Point(417, 230)
        Me.txtAddStockPartQuantity.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddStockPartQuantity.Name = "txtAddStockPartQuantity"
        Me.txtAddStockPartQuantity.PlaceholderText = ""
        Me.txtAddStockPartQuantity.SelectedText = ""
        Me.txtAddStockPartQuantity.Size = New System.Drawing.Size(265, 36)
        Me.txtAddStockPartQuantity.TabIndex = 31
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(116, 154)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(74, 19)
        Me.Label8.TabIndex = 29
        Me.Label8.Text = "Part Name"
        '
        'txtAddStockPartName
        '
        Me.txtAddStockPartName.Animated = True
        Me.txtAddStockPartName.BackColor = System.Drawing.Color.Transparent
        Me.txtAddStockPartName.BorderColor = System.Drawing.Color.Silver
        Me.txtAddStockPartName.BorderRadius = 8
        Me.txtAddStockPartName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddStockPartName.DefaultText = ""
        Me.txtAddStockPartName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddStockPartName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddStockPartName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPartName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPartName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPartName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddStockPartName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPartName.Location = New System.Drawing.Point(109, 166)
        Me.txtAddStockPartName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddStockPartName.Name = "txtAddStockPartName"
        Me.txtAddStockPartName.PlaceholderText = ""
        Me.txtAddStockPartName.SelectedText = ""
        Me.txtAddStockPartName.Size = New System.Drawing.Size(265, 36)
        Me.txtAddStockPartName.TabIndex = 26
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(116, 218)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(38, 19)
        Me.Label9.TabIndex = 28
        Me.Label9.Text = "Price"
        '
        'txtAddStockPrice
        '
        Me.txtAddStockPrice.Animated = True
        Me.txtAddStockPrice.BackColor = System.Drawing.Color.Transparent
        Me.txtAddStockPrice.BorderColor = System.Drawing.Color.Silver
        Me.txtAddStockPrice.BorderRadius = 8
        Me.txtAddStockPrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddStockPrice.DefaultText = ""
        Me.txtAddStockPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddStockPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddStockPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddStockPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockPrice.Location = New System.Drawing.Point(109, 230)
        Me.txtAddStockPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddStockPrice.Name = "txtAddStockPrice"
        Me.txtAddStockPrice.PlaceholderText = ""
        Me.txtAddStockPrice.SelectedText = ""
        Me.txtAddStockPrice.Size = New System.Drawing.Size(265, 36)
        Me.txtAddStockPrice.TabIndex = 27
        '
        'btnAddStockSave
        '
        Me.btnAddStockSave.BackColor = System.Drawing.Color.Transparent
        Me.btnAddStockSave.BorderRadius = 10
        Me.btnAddStockSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddStockSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddStockSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddStockSave.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddStockSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddStockSave.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnAddStockSave.FillColor2 = System.Drawing.Color.Violet
        Me.btnAddStockSave.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddStockSave.ForeColor = System.Drawing.Color.White
        Me.btnAddStockSave.Location = New System.Drawing.Point(310, 371)
        Me.btnAddStockSave.Name = "btnAddStockSave"
        Me.btnAddStockSave.Size = New System.Drawing.Size(176, 42)
        Me.btnAddStockSave.TabIndex = 20
        Me.btnAddStockSave.Text = "Add"
        '
        'txtAddStockSearchList
        '
        Me.txtAddStockSearchList.FormattingEnabled = True
        Me.txtAddStockSearchList.Location = New System.Drawing.Point(187, 55)
        Me.txtAddStockSearchList.Name = "txtAddStockSearchList"
        Me.txtAddStockSearchList.Size = New System.Drawing.Size(421, 56)
        Me.txtAddStockSearchList.TabIndex = 17
        '
        'txtAddStockSearch
        '
        Me.txtAddStockSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtAddStockSearch.Animated = True
        Me.txtAddStockSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtAddStockSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtAddStockSearch.BorderRadius = 15
        Me.txtAddStockSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddStockSearch.DefaultText = ""
        Me.txtAddStockSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddStockSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddStockSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtAddStockSearch.ForeColor = System.Drawing.Color.Black
        Me.txtAddStockSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtAddStockSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtAddStockSearch.Location = New System.Drawing.Point(173, 19)
        Me.txtAddStockSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddStockSearch.Name = "txtAddStockSearch"
        Me.txtAddStockSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtAddStockSearch.PlaceholderText = "Search"
        Me.txtAddStockSearch.SelectedText = ""
        Me.txtAddStockSearch.Size = New System.Drawing.Size(448, 34)
        Me.txtAddStockSearch.TabIndex = 1
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.Label11.Location = New System.Drawing.Point(21, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(102, 28)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "Add Stock"
        '
        'ViewPartsPanel
        '
        Me.ViewPartsPanel.BackColor = System.Drawing.Color.Transparent
        Me.ViewPartsPanel.Controls.Add(Me.Label19)
        Me.ViewPartsPanel.Controls.Add(Me.txtViewPartsCost)
        Me.ViewPartsPanel.Controls.Add(Me.Label4)
        Me.ViewPartsPanel.Controls.Add(Me.txtViewPartsNumber)
        Me.ViewPartsPanel.Controls.Add(Me.Label13)
        Me.ViewPartsPanel.Controls.Add(Me.Label5)
        Me.ViewPartsPanel.Controls.Add(Me.txtViewPartsQuantity)
        Me.ViewPartsPanel.Controls.Add(Me.Label6)
        Me.ViewPartsPanel.Controls.Add(Me.txtViewPartsName)
        Me.ViewPartsPanel.Controls.Add(Me.txtViewPartsPrice)
        Me.ViewPartsPanel.Controls.Add(Me.btnEditPart)
        Me.ViewPartsPanel.Controls.Add(Me.ViewPartsSearchList)
        Me.ViewPartsPanel.Controls.Add(Me.txtViewPartsSearch)
        Me.ViewPartsPanel.Controls.Add(Me.lblViewCustomers)
        Me.ViewPartsPanel.FillColor = System.Drawing.Color.White
        Me.ViewPartsPanel.Location = New System.Drawing.Point(270, 38)
        Me.ViewPartsPanel.Name = "ViewPartsPanel"
        Me.ViewPartsPanel.Radius = 15
        Me.ViewPartsPanel.ShadowColor = System.Drawing.Color.Black
        Me.ViewPartsPanel.Size = New System.Drawing.Size(793, 431)
        Me.ViewPartsPanel.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(425, 159)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 19)
        Me.Label4.TabIndex = 40
        Me.Label4.Text = "Part Number"
        '
        'txtViewPartsNumber
        '
        Me.txtViewPartsNumber.Animated = True
        Me.txtViewPartsNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtViewPartsNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtViewPartsNumber.BorderRadius = 8
        Me.txtViewPartsNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewPartsNumber.DefaultText = ""
        Me.txtViewPartsNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewPartsNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewPartsNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewPartsNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsNumber.Location = New System.Drawing.Point(418, 171)
        Me.txtViewPartsNumber.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtViewPartsNumber.Name = "txtViewPartsNumber"
        Me.txtViewPartsNumber.PlaceholderText = ""
        Me.txtViewPartsNumber.SelectedText = ""
        Me.txtViewPartsNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtViewPartsNumber.TabIndex = 37
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(117, 223)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(38, 19)
        Me.Label13.TabIndex = 41
        Me.Label13.Text = "Price"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(425, 223)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 19)
        Me.Label5.TabIndex = 39
        Me.Label5.Text = "Quantity"
        '
        'txtViewPartsQuantity
        '
        Me.txtViewPartsQuantity.Animated = True
        Me.txtViewPartsQuantity.BackColor = System.Drawing.Color.Transparent
        Me.txtViewPartsQuantity.BorderColor = System.Drawing.Color.Silver
        Me.txtViewPartsQuantity.BorderRadius = 8
        Me.txtViewPartsQuantity.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewPartsQuantity.DefaultText = ""
        Me.txtViewPartsQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewPartsQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewPartsQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsQuantity.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewPartsQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsQuantity.Location = New System.Drawing.Point(418, 235)
        Me.txtViewPartsQuantity.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtViewPartsQuantity.Name = "txtViewPartsQuantity"
        Me.txtViewPartsQuantity.PlaceholderText = ""
        Me.txtViewPartsQuantity.SelectedText = ""
        Me.txtViewPartsQuantity.Size = New System.Drawing.Size(265, 36)
        Me.txtViewPartsQuantity.TabIndex = 38
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(117, 159)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(74, 19)
        Me.Label6.TabIndex = 36
        Me.Label6.Text = "Part Name"
        '
        'txtViewPartsName
        '
        Me.txtViewPartsName.Animated = True
        Me.txtViewPartsName.BackColor = System.Drawing.Color.Transparent
        Me.txtViewPartsName.BorderColor = System.Drawing.Color.Silver
        Me.txtViewPartsName.BorderRadius = 8
        Me.txtViewPartsName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewPartsName.DefaultText = ""
        Me.txtViewPartsName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewPartsName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewPartsName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewPartsName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsName.Location = New System.Drawing.Point(110, 171)
        Me.txtViewPartsName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtViewPartsName.Name = "txtViewPartsName"
        Me.txtViewPartsName.PlaceholderText = ""
        Me.txtViewPartsName.SelectedText = ""
        Me.txtViewPartsName.Size = New System.Drawing.Size(265, 36)
        Me.txtViewPartsName.TabIndex = 34
        '
        'txtViewPartsPrice
        '
        Me.txtViewPartsPrice.Animated = True
        Me.txtViewPartsPrice.BackColor = System.Drawing.Color.Transparent
        Me.txtViewPartsPrice.BorderColor = System.Drawing.Color.Silver
        Me.txtViewPartsPrice.BorderRadius = 8
        Me.txtViewPartsPrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewPartsPrice.DefaultText = ""
        Me.txtViewPartsPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewPartsPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewPartsPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsPrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewPartsPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsPrice.Location = New System.Drawing.Point(110, 235)
        Me.txtViewPartsPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtViewPartsPrice.Name = "txtViewPartsPrice"
        Me.txtViewPartsPrice.PlaceholderText = ""
        Me.txtViewPartsPrice.SelectedText = ""
        Me.txtViewPartsPrice.Size = New System.Drawing.Size(265, 36)
        Me.txtViewPartsPrice.TabIndex = 35
        '
        'btnEditPart
        '
        Me.btnEditPart.BackColor = System.Drawing.Color.Transparent
        Me.btnEditPart.BorderRadius = 10
        Me.btnEditPart.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnEditPart.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnEditPart.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditPart.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnEditPart.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnEditPart.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnEditPart.FillColor2 = System.Drawing.Color.Violet
        Me.btnEditPart.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditPart.ForeColor = System.Drawing.Color.White
        Me.btnEditPart.Location = New System.Drawing.Point(310, 371)
        Me.btnEditPart.Name = "btnEditPart"
        Me.btnEditPart.Size = New System.Drawing.Size(176, 42)
        Me.btnEditPart.TabIndex = 20
        Me.btnEditPart.Text = "Edit"
        '
        'ViewPartsSearchList
        '
        Me.ViewPartsSearchList.FormattingEnabled = True
        Me.ViewPartsSearchList.Location = New System.Drawing.Point(187, 55)
        Me.ViewPartsSearchList.Name = "ViewPartsSearchList"
        Me.ViewPartsSearchList.Size = New System.Drawing.Size(421, 56)
        Me.ViewPartsSearchList.TabIndex = 17
        '
        'txtViewPartsSearch
        '
        Me.txtViewPartsSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtViewPartsSearch.Animated = True
        Me.txtViewPartsSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtViewPartsSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtViewPartsSearch.BorderRadius = 15
        Me.txtViewPartsSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewPartsSearch.DefaultText = ""
        Me.txtViewPartsSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewPartsSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewPartsSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtViewPartsSearch.ForeColor = System.Drawing.Color.Black
        Me.txtViewPartsSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtViewPartsSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtViewPartsSearch.Location = New System.Drawing.Point(173, 19)
        Me.txtViewPartsSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtViewPartsSearch.Name = "txtViewPartsSearch"
        Me.txtViewPartsSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtViewPartsSearch.PlaceholderText = "Search"
        Me.txtViewPartsSearch.SelectedText = ""
        Me.txtViewPartsSearch.Size = New System.Drawing.Size(448, 34)
        Me.txtViewPartsSearch.TabIndex = 1
        '
        'lblViewCustomers
        '
        Me.lblViewCustomers.AutoSize = True
        Me.lblViewCustomers.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblViewCustomers.Location = New System.Drawing.Point(21, 19)
        Me.lblViewCustomers.Name = "lblViewCustomers"
        Me.lblViewCustomers.Size = New System.Drawing.Size(100, 28)
        Me.lblViewCustomers.TabIndex = 0
        Me.lblViewCustomers.Text = "View Parts"
        '
        'EditPartPanel
        '
        Me.EditPartPanel.BackColor = System.Drawing.Color.Transparent
        Me.EditPartPanel.Controls.Add(Me.Label20)
        Me.EditPartPanel.Controls.Add(Me.txtEditPartsCost)
        Me.EditPartPanel.Controls.Add(Me.Label14)
        Me.EditPartPanel.Controls.Add(Me.Label15)
        Me.EditPartPanel.Controls.Add(Me.txtEditPartsNumber)
        Me.EditPartPanel.Controls.Add(Me.Label16)
        Me.EditPartPanel.Controls.Add(Me.txtEditPartsQuantity)
        Me.EditPartPanel.Controls.Add(Me.Label17)
        Me.EditPartPanel.Controls.Add(Me.txtEditPartsName)
        Me.EditPartPanel.Controls.Add(Me.txtEditPartsPrice)
        Me.EditPartPanel.Controls.Add(Me.btnEditSave)
        Me.EditPartPanel.Controls.Add(Me.lblEditService)
        Me.EditPartPanel.FillColor = System.Drawing.Color.White
        Me.EditPartPanel.Location = New System.Drawing.Point(270, 38)
        Me.EditPartPanel.Name = "EditPartPanel"
        Me.EditPartPanel.Radius = 15
        Me.EditPartPanel.ShadowColor = System.Drawing.Color.Black
        Me.EditPartPanel.Size = New System.Drawing.Size(793, 431)
        Me.EditPartPanel.TabIndex = 21
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(116, 206)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(38, 19)
        Me.Label14.TabIndex = 49
        Me.Label14.Text = "Price"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label15.ForeColor = System.Drawing.Color.Black
        Me.Label15.Location = New System.Drawing.Point(424, 142)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(88, 19)
        Me.Label15.TabIndex = 48
        Me.Label15.Text = "Part Number"
        '
        'txtEditPartsNumber
        '
        Me.txtEditPartsNumber.Animated = True
        Me.txtEditPartsNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtEditPartsNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtEditPartsNumber.BorderRadius = 8
        Me.txtEditPartsNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditPartsNumber.DefaultText = ""
        Me.txtEditPartsNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditPartsNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditPartsNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditPartsNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsNumber.Location = New System.Drawing.Point(417, 154)
        Me.txtEditPartsNumber.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditPartsNumber.Name = "txtEditPartsNumber"
        Me.txtEditPartsNumber.PlaceholderText = ""
        Me.txtEditPartsNumber.SelectedText = ""
        Me.txtEditPartsNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtEditPartsNumber.TabIndex = 45
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(424, 206)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(63, 19)
        Me.Label16.TabIndex = 47
        Me.Label16.Text = "Quantity"
        '
        'txtEditPartsQuantity
        '
        Me.txtEditPartsQuantity.Animated = True
        Me.txtEditPartsQuantity.BackColor = System.Drawing.Color.Transparent
        Me.txtEditPartsQuantity.BorderColor = System.Drawing.Color.Silver
        Me.txtEditPartsQuantity.BorderRadius = 8
        Me.txtEditPartsQuantity.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditPartsQuantity.DefaultText = ""
        Me.txtEditPartsQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditPartsQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditPartsQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsQuantity.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditPartsQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsQuantity.Location = New System.Drawing.Point(417, 218)
        Me.txtEditPartsQuantity.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditPartsQuantity.Name = "txtEditPartsQuantity"
        Me.txtEditPartsQuantity.PlaceholderText = ""
        Me.txtEditPartsQuantity.SelectedText = ""
        Me.txtEditPartsQuantity.Size = New System.Drawing.Size(265, 36)
        Me.txtEditPartsQuantity.TabIndex = 46
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label17.ForeColor = System.Drawing.Color.Black
        Me.Label17.Location = New System.Drawing.Point(116, 142)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(74, 19)
        Me.Label17.TabIndex = 44
        Me.Label17.Text = "Part Name"
        '
        'txtEditPartsName
        '
        Me.txtEditPartsName.Animated = True
        Me.txtEditPartsName.BackColor = System.Drawing.Color.Transparent
        Me.txtEditPartsName.BorderColor = System.Drawing.Color.Silver
        Me.txtEditPartsName.BorderRadius = 8
        Me.txtEditPartsName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditPartsName.DefaultText = ""
        Me.txtEditPartsName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditPartsName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditPartsName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditPartsName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsName.Location = New System.Drawing.Point(109, 154)
        Me.txtEditPartsName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditPartsName.Name = "txtEditPartsName"
        Me.txtEditPartsName.PlaceholderText = ""
        Me.txtEditPartsName.SelectedText = ""
        Me.txtEditPartsName.Size = New System.Drawing.Size(265, 36)
        Me.txtEditPartsName.TabIndex = 42
        '
        'txtEditPartsPrice
        '
        Me.txtEditPartsPrice.Animated = True
        Me.txtEditPartsPrice.BackColor = System.Drawing.Color.Transparent
        Me.txtEditPartsPrice.BorderColor = System.Drawing.Color.Silver
        Me.txtEditPartsPrice.BorderRadius = 8
        Me.txtEditPartsPrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditPartsPrice.DefaultText = ""
        Me.txtEditPartsPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditPartsPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditPartsPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsPrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditPartsPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsPrice.Location = New System.Drawing.Point(109, 218)
        Me.txtEditPartsPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditPartsPrice.Name = "txtEditPartsPrice"
        Me.txtEditPartsPrice.PlaceholderText = ""
        Me.txtEditPartsPrice.SelectedText = ""
        Me.txtEditPartsPrice.Size = New System.Drawing.Size(265, 36)
        Me.txtEditPartsPrice.TabIndex = 43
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
        'lblEditService
        '
        Me.lblEditService.AutoSize = True
        Me.lblEditService.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblEditService.Location = New System.Drawing.Point(21, 19)
        Me.lblEditService.Name = "lblEditService"
        Me.lblEditService.Size = New System.Drawing.Size(85, 28)
        Me.lblEditService.TabIndex = 0
        Me.lblEditService.Text = "Edit Part"
        '
        'AddPartPanel
        '
        Me.AddPartPanel.BackColor = System.Drawing.Color.Transparent
        Me.AddPartPanel.Controls.Add(Me.Label1)
        Me.AddPartPanel.Controls.Add(Me.Label2)
        Me.AddPartPanel.Controls.Add(Me.txtAddNewPartNumber)
        Me.AddPartPanel.Controls.Add(Me.Label18)
        Me.AddPartPanel.Controls.Add(Me.txtAddNewPartName)
        Me.AddPartPanel.Controls.Add(Me.txtAddNewPartPrice)
        Me.AddPartPanel.Controls.Add(Me.btnSaveNewPart)
        Me.AddPartPanel.Controls.Add(Me.lblAddCus)
        Me.AddPartPanel.FillColor = System.Drawing.Color.White
        Me.AddPartPanel.Location = New System.Drawing.Point(270, 38)
        Me.AddPartPanel.Name = "AddPartPanel"
        Me.AddPartPanel.Radius = 15
        Me.AddPartPanel.ShadowColor = System.Drawing.Color.Black
        Me.AddPartPanel.Size = New System.Drawing.Size(793, 431)
        Me.AddPartPanel.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(266, 188)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 19)
        Me.Label1.TabIndex = 57
        Me.Label1.Text = "Price"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(425, 132)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 19)
        Me.Label2.TabIndex = 56
        Me.Label2.Text = "Part Number"
        '
        'txtAddNewPartNumber
        '
        Me.txtAddNewPartNumber.Animated = True
        Me.txtAddNewPartNumber.BackColor = System.Drawing.Color.Transparent
        Me.txtAddNewPartNumber.BorderColor = System.Drawing.Color.Silver
        Me.txtAddNewPartNumber.BorderRadius = 8
        Me.txtAddNewPartNumber.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddNewPartNumber.DefaultText = ""
        Me.txtAddNewPartNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddNewPartNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddNewPartNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddNewPartNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddNewPartNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddNewPartNumber.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddNewPartNumber.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddNewPartNumber.Location = New System.Drawing.Point(418, 144)
        Me.txtAddNewPartNumber.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddNewPartNumber.Name = "txtAddNewPartNumber"
        Me.txtAddNewPartNumber.PlaceholderText = ""
        Me.txtAddNewPartNumber.SelectedText = ""
        Me.txtAddNewPartNumber.Size = New System.Drawing.Size(265, 36)
        Me.txtAddNewPartNumber.TabIndex = 53
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label18.ForeColor = System.Drawing.Color.Black
        Me.Label18.Location = New System.Drawing.Point(117, 132)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(74, 19)
        Me.Label18.TabIndex = 52
        Me.Label18.Text = "Part Name"
        '
        'txtAddNewPartName
        '
        Me.txtAddNewPartName.Animated = True
        Me.txtAddNewPartName.BackColor = System.Drawing.Color.Transparent
        Me.txtAddNewPartName.BorderColor = System.Drawing.Color.Silver
        Me.txtAddNewPartName.BorderRadius = 8
        Me.txtAddNewPartName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddNewPartName.DefaultText = ""
        Me.txtAddNewPartName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddNewPartName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddNewPartName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddNewPartName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddNewPartName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddNewPartName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddNewPartName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddNewPartName.Location = New System.Drawing.Point(110, 144)
        Me.txtAddNewPartName.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddNewPartName.Name = "txtAddNewPartName"
        Me.txtAddNewPartName.PlaceholderText = ""
        Me.txtAddNewPartName.SelectedText = ""
        Me.txtAddNewPartName.Size = New System.Drawing.Size(265, 36)
        Me.txtAddNewPartName.TabIndex = 50
        '
        'txtAddNewPartPrice
        '
        Me.txtAddNewPartPrice.Animated = True
        Me.txtAddNewPartPrice.BackColor = System.Drawing.Color.Transparent
        Me.txtAddNewPartPrice.BorderColor = System.Drawing.Color.Silver
        Me.txtAddNewPartPrice.BorderRadius = 8
        Me.txtAddNewPartPrice.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddNewPartPrice.DefaultText = ""
        Me.txtAddNewPartPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddNewPartPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddNewPartPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddNewPartPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddNewPartPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddNewPartPrice.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddNewPartPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddNewPartPrice.Location = New System.Drawing.Point(260, 200)
        Me.txtAddNewPartPrice.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddNewPartPrice.Name = "txtAddNewPartPrice"
        Me.txtAddNewPartPrice.PlaceholderText = ""
        Me.txtAddNewPartPrice.SelectedText = ""
        Me.txtAddNewPartPrice.Size = New System.Drawing.Size(265, 36)
        Me.txtAddNewPartPrice.TabIndex = 51
        '
        'btnSaveNewPart
        '
        Me.btnSaveNewPart.BackColor = System.Drawing.Color.Transparent
        Me.btnSaveNewPart.BorderRadius = 10
        Me.btnSaveNewPart.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewPart.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSaveNewPart.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewPart.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSaveNewPart.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSaveNewPart.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnSaveNewPart.FillColor2 = System.Drawing.Color.Violet
        Me.btnSaveNewPart.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveNewPart.ForeColor = System.Drawing.Color.White
        Me.btnSaveNewPart.Location = New System.Drawing.Point(310, 345)
        Me.btnSaveNewPart.Name = "btnSaveNewPart"
        Me.btnSaveNewPart.Size = New System.Drawing.Size(176, 42)
        Me.btnSaveNewPart.TabIndex = 19
        Me.btnSaveNewPart.Text = "Save"
        '
        'lblAddCus
        '
        Me.lblAddCus.AutoSize = True
        Me.lblAddCus.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblAddCus.Location = New System.Drawing.Point(21, 19)
        Me.lblAddCus.Name = "lblAddCus"
        Me.lblAddCus.Size = New System.Drawing.Size(132, 28)
        Me.lblAddCus.TabIndex = 0
        Me.lblAddCus.Text = "Add New Part"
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
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(267, 267)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(37, 19)
        Me.Label3.TabIndex = 35
        Me.Label3.Text = "Cost"
        '
        'txtAddStockCost
        '
        Me.txtAddStockCost.Animated = True
        Me.txtAddStockCost.BackColor = System.Drawing.Color.Transparent
        Me.txtAddStockCost.BorderColor = System.Drawing.Color.Silver
        Me.txtAddStockCost.BorderRadius = 8
        Me.txtAddStockCost.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAddStockCost.DefaultText = ""
        Me.txtAddStockCost.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAddStockCost.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAddStockCost.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockCost.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAddStockCost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockCost.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAddStockCost.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAddStockCost.Location = New System.Drawing.Point(260, 279)
        Me.txtAddStockCost.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtAddStockCost.Name = "txtAddStockCost"
        Me.txtAddStockCost.PlaceholderText = ""
        Me.txtAddStockCost.SelectedText = ""
        Me.txtAddStockCost.Size = New System.Drawing.Size(265, 36)
        Me.txtAddStockCost.TabIndex = 34
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label19.ForeColor = System.Drawing.Color.Black
        Me.Label19.Location = New System.Drawing.Point(277, 278)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(37, 19)
        Me.Label19.TabIndex = 43
        Me.Label19.Text = "Cost"
        '
        'txtViewPartsCost
        '
        Me.txtViewPartsCost.Animated = True
        Me.txtViewPartsCost.BackColor = System.Drawing.Color.Transparent
        Me.txtViewPartsCost.BorderColor = System.Drawing.Color.Silver
        Me.txtViewPartsCost.BorderRadius = 8
        Me.txtViewPartsCost.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtViewPartsCost.DefaultText = ""
        Me.txtViewPartsCost.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtViewPartsCost.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtViewPartsCost.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsCost.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtViewPartsCost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsCost.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtViewPartsCost.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtViewPartsCost.Location = New System.Drawing.Point(270, 290)
        Me.txtViewPartsCost.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtViewPartsCost.Name = "txtViewPartsCost"
        Me.txtViewPartsCost.PlaceholderText = ""
        Me.txtViewPartsCost.SelectedText = ""
        Me.txtViewPartsCost.Size = New System.Drawing.Size(265, 36)
        Me.txtViewPartsCost.TabIndex = 42
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.BackColor = System.Drawing.Color.Transparent
        Me.Label20.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label20.ForeColor = System.Drawing.Color.Black
        Me.Label20.Location = New System.Drawing.Point(277, 267)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(37, 19)
        Me.Label20.TabIndex = 51
        Me.Label20.Text = "Cost"
        '
        'txtEditPartsCost
        '
        Me.txtEditPartsCost.Animated = True
        Me.txtEditPartsCost.BackColor = System.Drawing.Color.Transparent
        Me.txtEditPartsCost.BorderColor = System.Drawing.Color.Silver
        Me.txtEditPartsCost.BorderRadius = 8
        Me.txtEditPartsCost.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEditPartsCost.DefaultText = ""
        Me.txtEditPartsCost.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEditPartsCost.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEditPartsCost.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsCost.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEditPartsCost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsCost.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEditPartsCost.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEditPartsCost.Location = New System.Drawing.Point(270, 279)
        Me.txtEditPartsCost.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtEditPartsCost.Name = "txtEditPartsCost"
        Me.txtEditPartsCost.PlaceholderText = ""
        Me.txtEditPartsCost.SelectedText = ""
        Me.txtEditPartsCost.Size = New System.Drawing.Size(265, 36)
        Me.txtEditPartsCost.TabIndex = 50
        '
        'FrmReplacementParts
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1276, 571)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.TopPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmReplacementParts"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmReplacementParts"
        Me.TopPanel.ResumeLayout(False)
        Me.TopPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.AddPartsStockPanel.ResumeLayout(False)
        Me.AddPartsStockPanel.PerformLayout()
        Me.ViewPartsPanel.ResumeLayout(False)
        Me.ViewPartsPanel.PerformLayout()
        Me.EditPartPanel.ResumeLayout(False)
        Me.EditPartPanel.PerformLayout()
        Me.AddPartPanel.ResumeLayout(False)
        Me.AddPartPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TopPanel As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnExit As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents Label10 As Label
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents ViewPartsPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditPart As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ViewPartsSearchList As ListBox
    Friend WithEvents txtViewPartsSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblViewCustomers As Label
    Friend WithEvents EditPartPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnEditSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblEditService As Label
    Friend WithEvents AddPartPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents btnSaveNewPart As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblAddCus As Label
    Friend WithEvents btnAddNewParts As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnViewParts As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnAddPartStock As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents AddPartsStockPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents Label8 As Label
    Friend WithEvents txtAddStockPartName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtAddStockPrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnAddStockSave As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents txtAddStockSearchList As ListBox
    Friend WithEvents txtAddStockSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtAddStockPartNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtAddStockPartQuantity As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtViewPartsNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtViewPartsQuantity As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtViewPartsName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtViewPartsPrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtAddNewPartNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtAddNewPartName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtAddNewPartPrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtEditPartsNumber As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtEditPartsQuantity As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtEditPartsName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtEditPartsPrice As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
    Friend WithEvents Label20 As Label
    Friend WithEvents txtEditPartsCost As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtViewPartsCost As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtAddStockCost As Guna.UI2.WinForms.Guna2TextBox
End Class
