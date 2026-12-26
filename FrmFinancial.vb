Imports System.ComponentModel.Design
Imports TheArtOfDevHtmlRenderer.Adapters.Entities

Public Class FrmFinancial

    Private SelectedReceiptSaleID As Integer = 0
    Private IsSelectingSale As Boolean = False

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnMinimize_Click(sender As Object, e As EventArgs)
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub btnMaximize_Click(sender As Object, e As EventArgs)
        If Me.WindowState = FormWindowState.Maximized = False Then
            Me.WindowState = FormWindowState.Maximized
        Else
            Me.WindowState = FormWindowState.Normal
        End If
    End Sub

    Private Sub btnViewReport_Click(sender As Object, e As EventArgs)
        ReportPanel.Visible = Not ReportPanel.Visible
        If ReportPanel.Visible Then
            ReportPanel.BringToFront()
        End If
    End Sub

    Private Sub btnExportReport_Click(sender As Object, e As EventArgs) Handles btnExportReports.Click
        If dgvReportViewer.Rows.Count = 0 Then
            MessageBox.Show("There is no data to export. Please browse a report first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Do You Want To Export The Report To Excel Format ?", "Export Report", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result <> DialogResult.Yes Then Return

        Using sfd As New SaveFileDialog()
            sfd.Title = "Save Excel Report"
            sfd.InitialDirectory = "C:\"
            sfd.Filter = "CSV File (*.csv)|*.csv"
            sfd.FileName = "Report_" & dtpSelectedFrom.Value.ToString("yyyyMMdd") & "_to_" & dtpSelectedTo.Value.ToString("yyyyMMdd") & ".csv"

            If sfd.ShowDialog() = DialogResult.OK Then
                Using sw As New System.IO.StreamWriter(sfd.FileName)
                    sw.WriteLine("From Date," & dtpSelectedFrom.Value.ToShortDateString())
                    sw.WriteLine("To Date," & dtpSelectedTo.Value.ToShortDateString())
                    sw.WriteLine()

                    Dim headers = dgvReportViewer.Columns.Cast(Of DataGridViewColumn)().Select(Function(column) column.HeaderText)
                    sw.WriteLine(String.Join(",", headers))

                    For Each row As DataGridViewRow In dgvReportViewer.Rows
                        If Not row.IsNewRow Then
                            Dim cells = row.Cells.Cast(Of DataGridViewCell)().Select(Function(column) """" & column.Value?.ToString().Replace("""", """""") & """")
                            sw.WriteLine(String.Join(",", cells))
                        End If
                    Next
                End Using

                MessageBox.Show("Report exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub FrmFinancial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReportPanel.Hide()
        SelectedReportPanel.Hide()
        SaleSearchList.Visible = False
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        SelectedReportPanel.Visible = Not SelectedReportPanel.Visible

        If SelectedReportPanel.Visible Then
            SelectedReportPanel.BringToFront()

            If chkAllItems.Checked Then
                chkRepairOrders.Checked = True
                chkStockIndex.Checked = True
                chkAppointments.Checked = True
                chkCustomers.Checked = True
                chkVehicles.Checked = True
                chkServices.Checked = True
                chkSales.Checked = True
            End If

            Dim today As Date = Date.Today
            Dim fromDate As Date = dtpFrom.Value.Date
            Dim toDate As Date = dtpTo.Value.Date

            If rbtnDaily.Checked Then
                fromDate = today
                toDate = today
            ElseIf rbtnWeekly.Checked Then
                fromDate = today.AddDays(-6)
                toDate = today
            ElseIf rbtnMonthly.Checked Then
                fromDate = New Date(today.Year, today.Month, 1)
                toDate = today
            ElseIf rbtnQuarterly.Checked Then
                fromDate = today.AddMonths(-3)
                toDate = today
            ElseIf rbtnAnnualy.Checked Then
                fromDate = New Date(today.Year, 1, 1)
                toDate = today
            ElseIf rbtnCustom.Checked Then
                If fromDate > toDate Then
                    MessageBox.Show("'From' date cannot be later than 'To' date.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    SelectedReportPanel.Visible = False
                    Return
                End If
            End If

            dtpSelectedFrom.Value = fromDate
            dtpSelectedTo.Value = toDate

            Dim queries As New List(Of String)()

            If chkAllItems.Checked OrElse chkRepairOrders.Checked Then
                queries.Add("SELECT 'Repair Orders' AS ReportType, RepairOrderID AS ID, ProblemDescription AS Description, DateOpened AS RecordDate, CAST(0 AS decimal(18,2)) AS Amount FROM RepairOrders WHERE DateOpened BETWEEN @From AND @To")
            End If

            If chkAllItems.Checked OrElse chkStockIndex.Checked Then
                queries.Add("SELECT 'Stock Index' AS ReportType, PartID AS ID, PartName AS Description, CAST(NULL AS datetime2) AS RecordDate, CAST(UnitPrice AS decimal(18,2)) AS Amount FROM SpareParts")
            End If

            If chkAllItems.Checked OrElse chkAppointments.Checked Then
                queries.Add("SELECT 'Appointments' AS ReportType, AppointmentID AS ID, Reason AS Description, AppointmentDate AS RecordDate, CAST(0 AS decimal(18,2)) AS Amount FROM Appointments WHERE AppointmentDate BETWEEN @From AND @To")
            End If

            If chkAllItems.Checked OrElse chkCustomers.Checked Then
                queries.Add("SELECT 'Customers' AS ReportType, CustomerID AS ID, FullName AS Description, CAST(NULL AS datetime2) AS RecordDate, CAST(0 AS decimal(18,2)) AS Amount FROM Customers")
            End If

            If chkAllItems.Checked OrElse chkVehicles.Checked Then
                queries.Add("SELECT 'Vehicles' AS ReportType, VehicleID AS ID, Make + ' ' + Model + ' (' + PlateNumber + ')' AS Description, CAST(NULL AS datetime2) AS RecordDate, CAST(0 AS decimal(18,2)) AS Amount FROM Vehicles")
            End If

            If chkAllItems.Checked OrElse chkServices.Checked Then
                queries.Add("SELECT 'Services' AS ReportType, ServiceID AS ID, ServiceName AS Description, CAST(NULL AS datetime2) AS RecordDate, CAST(Price AS decimal(18,2)) AS Amount FROM Services")
            End If

            If chkAllItems.Checked OrElse chkSales.Checked Then
                queries.Add("SELECT 'Sales' AS ReportType, SaleID AS ID, SaleType + ' - Sale #' + CAST(SaleID AS nvarchar(20)) + ' (' + Status + ')' AS Description, SaleDate AS RecordDate, CAST(Total AS decimal(18,2)) AS Amount FROM Sales WHERE SaleDate BETWEEN @From AND @To")
            End If

            If queries.Count = 0 Then
                MessageBox.Show("Please select at least one report from the list.", "No Report Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
                SelectedReportPanel.Visible = False
                Return
            End If

            Dim finalQuery As String = String.Join(" UNION ALL ", queries)

            Using conn As New SqlClient.SqlConnection(ConStr)
                Using cmd As New SqlClient.SqlCommand(finalQuery, conn)
                    cmd.Parameters.AddWithValue("@From", fromDate)
                    cmd.Parameters.AddWithValue("@To", toDate.AddDays(1).AddTicks(-1))
                    Dim adapter As New SqlClient.SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvReportViewer.DataSource = dt
                End Using
            End Using
        End If
    End Sub

    Private Sub btnReturn_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        If SelectedReportPanel.Visible Then
            SelectedReportPanel.Hide()
            ReportPanel.Show()
        End If
    End Sub

    Private Sub chkAllItems_Click(sender As Object, e As EventArgs) Handles chkAllItems.Click
        If chkAllItems.Checked Then
            chkRepairOrders.Checked = True
            chkStockIndex.Checked = True
            chkAppointments.Checked = True
            chkCustomers.Checked = True
            chkVehicles.Checked = True
            chkServices.Checked = True
            chkSales.Checked = True
        Else
            chkRepairOrders.Checked = False
            chkStockIndex.Checked = False
            chkAppointments.Checked = False
            chkCustomers.Checked = False
            chkVehicles.Checked = False
            chkServices.Checked = False
            chkSales.Checked = False
        End If
    End Sub

    Private Sub btnReportsViewer_Click(sender As Object, e As EventArgs) Handles btnReportsViewer.Click
        If ReportPanel.Visible = False Then
            ReportPanel.Visible = True
            SelectedReportPanel.Visible = False
            ReceiptPanel.Visible = False
        Else
            ReportPanel.Visible = False
        End If
    End Sub

    Private Sub btnReceipts_Click(sender As Object, e As EventArgs) Handles btnReceipts.Click
        If ReceiptPanel.Visible = False Then
            ReceiptPanel.Visible = True
            ReportPanel.Visible = False
            SelectedReportPanel.Visible = False
        Else
            ReceiptPanel.Visible = False
        End If
    End Sub

    Private Sub txtSaleSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSaleSearch.TextChanged
        If IsSelectingSale Then Return

        SaleSearchList.DataSource = Nothing
        SelectedReceiptSaleID = 0

        If txtSaleSearch.Text.Trim() = "" Then
            SaleSearchList.Visible = False
            Return
        End If

        Dim query As String =
            "SELECT s.SaleID, " &
            "'Sale #' + CAST(s.SaleID AS varchar(20)) + ' - ' + ISNULL(c.FullName, 'Unknown') + ' (' + CONVERT(varchar(10), s.SaleDate, 103) + ') - ' + CAST(s.Total AS varchar(20)) + ' JOD' AS DisplayText " &
            "FROM Sales s " &
            "LEFT JOIN Customers c ON s.CustomerID = c.CustomerID " &
            "WHERE CAST(s.SaleID AS varchar(20)) LIKE @Search " &
            "OR c.FullName LIKE @Search " &
            "OR c.Phone LIKE @Search " &
            "ORDER BY s.SaleDate DESC"

        Using conn As New SqlClient.SqlConnection(ConStr)
            Using cmd As New SqlClient.SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@Search", "%" & txtSaleSearch.Text.Trim() & "%")

                Dim adapter As New SqlClient.SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                SaleSearchList.DisplayMember = "DisplayText"
                SaleSearchList.ValueMember = "SaleID"
                SaleSearchList.DataSource = dt
                SaleSearchList.Visible = dt.Rows.Count > 0
            End Using
        End Using
    End Sub

    Private Sub txtSaleSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSaleSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If SaleSearchList.Items.Count > 0 Then
                SaleSearchList.SelectedIndex = 0
                SelectSaleFromList()
            End If
        End If
    End Sub

    Private Sub SaleSearchList_DoubleClick(sender As Object, e As EventArgs) Handles SaleSearchList.DoubleClick
        SelectSaleFromList()
    End Sub

    Private Sub SelectSaleFromList()
        If SaleSearchList.SelectedIndex = -1 Then Return

        IsSelectingSale = True
        SelectedReceiptSaleID = Convert.ToInt32(SaleSearchList.SelectedValue)
        txtSaleSearch.Text = SaleSearchList.Text
        SaleSearchList.Visible = False
        IsSelectingSale = False
    End Sub

    Private Sub btnGenReceipt_Click(sender As Object, e As EventArgs) Handles btnGenReceipt.Click
        If SelectedReceiptSaleID = 0 Then
            If SaleSearchList.SelectedIndex <> -1 Then
                SelectedReceiptSaleID = Convert.ToInt32(SaleSearchList.SelectedValue)
            Else
                MessageBox.Show("Please search and select a sale first.", "No Sale Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        Using salesForm As New FrmSales()
            salesForm.PrintReceiptBySaleID(SelectedReceiptSaleID)
        End Using
    End Sub

End Class