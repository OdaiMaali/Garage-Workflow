<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmptyForFixing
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
        Me.ReportPanel = New Guna.UI2.WinForms.Guna2ShadowPanel()
        Me.lblReportPanel = New System.Windows.Forms.Label()
        Me.SaleSearchList = New System.Windows.Forms.ListBox()
        Me.txtSaleSearch = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnGenReceipt = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ReportPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'ReportPanel
        '
        Me.ReportPanel.BackColor = System.Drawing.Color.Transparent
        Me.ReportPanel.Controls.Add(Me.btnGenReceipt)
        Me.ReportPanel.Controls.Add(Me.SaleSearchList)
        Me.ReportPanel.Controls.Add(Me.txtSaleSearch)
        Me.ReportPanel.Controls.Add(Me.lblReportPanel)
        Me.ReportPanel.FillColor = System.Drawing.Color.White
        Me.ReportPanel.Location = New System.Drawing.Point(135, 72)
        Me.ReportPanel.Name = "ReportPanel"
        Me.ReportPanel.Radius = 15
        Me.ReportPanel.ShadowColor = System.Drawing.Color.Black
        Me.ReportPanel.Size = New System.Drawing.Size(793, 431)
        Me.ReportPanel.TabIndex = 8
        Me.ReportPanel.Visible = False
        '
        'lblReportPanel
        '
        Me.lblReportPanel.AutoSize = True
        Me.lblReportPanel.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.lblReportPanel.Location = New System.Drawing.Point(345, 10)
        Me.lblReportPanel.Name = "lblReportPanel"
        Me.lblReportPanel.Size = New System.Drawing.Size(76, 28)
        Me.lblReportPanel.TabIndex = 0
        Me.lblReportPanel.Text = "Receipt"
        '
        'SaleSearchList
        '
        Me.SaleSearchList.FormattingEnabled = True
        Me.SaleSearchList.Location = New System.Drawing.Point(135, 78)
        Me.SaleSearchList.Name = "SaleSearchList"
        Me.SaleSearchList.Size = New System.Drawing.Size(527, 69)
        Me.SaleSearchList.TabIndex = 21
        '
        'txtSaleSearch
        '
        Me.txtSaleSearch.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txtSaleSearch.Animated = True
        Me.txtSaleSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtSaleSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtSaleSearch.BorderRadius = 15
        Me.txtSaleSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSaleSearch.DefaultText = ""
        Me.txtSaleSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtSaleSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtSaleSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSaleSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtSaleSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSaleSearch.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.txtSaleSearch.ForeColor = System.Drawing.Color.Black
        Me.txtSaleSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSaleSearch.IconRight = Global.VbFinalProject.My.Resources.Resources.search
        Me.txtSaleSearch.IconRightSize = New System.Drawing.Size(16, 16)
        Me.txtSaleSearch.Location = New System.Drawing.Point(121, 42)
        Me.txtSaleSearch.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtSaleSearch.Name = "txtSaleSearch"
        Me.txtSaleSearch.PlaceholderForeColor = System.Drawing.SystemColors.GrayText
        Me.txtSaleSearch.PlaceholderText = "Search"
        Me.txtSaleSearch.SelectedText = ""
        Me.txtSaleSearch.Size = New System.Drawing.Size(554, 34)
        Me.txtSaleSearch.TabIndex = 20
        '
        'btnGenReceipt
        '
        Me.btnGenReceipt.Animated = True
        Me.btnGenReceipt.BackColor = System.Drawing.Color.Transparent
        Me.btnGenReceipt.BorderRadius = 10
        Me.btnGenReceipt.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnGenReceipt.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnGenReceipt.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnGenReceipt.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnGenReceipt.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnGenReceipt.FillColor = System.Drawing.Color.PaleTurquoise
        Me.btnGenReceipt.FillColor2 = System.Drawing.Color.Violet
        Me.btnGenReceipt.Font = New System.Drawing.Font("Segoe UI", 15.75!)
        Me.btnGenReceipt.ForeColor = System.Drawing.Color.White
        Me.btnGenReceipt.Location = New System.Drawing.Point(287, 222)
        Me.btnGenReceipt.Name = "btnGenReceipt"
        Me.btnGenReceipt.Size = New System.Drawing.Size(205, 42)
        Me.btnGenReceipt.TabIndex = 80
        Me.btnGenReceipt.Text = "Generate Receipt"
        '
        'EmptyForFixing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1046, 643)
        Me.Controls.Add(Me.ReportPanel)
        Me.Name = "EmptyForFixing"
        Me.Text = "EmptyForFixing"
        Me.ReportPanel.ResumeLayout(False)
        Me.ReportPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ReportPanel As Guna.UI2.WinForms.Guna2ShadowPanel
    Friend WithEvents lblReportPanel As Label
    Friend WithEvents SaleSearchList As ListBox
    Friend WithEvents txtSaleSearch As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnGenReceipt As Guna.UI2.WinForms.Guna2GradientButton
End Class
