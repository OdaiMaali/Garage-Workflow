Imports System.Data.SqlClient

Public Class FrmDashboard
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub btnMinimize_Click(sender As Object, e As EventArgs) Handles btnMinimize.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub btnMaximize_Click(sender As Object, e As EventArgs) Handles btnMaximize.Click
        If Me.WindowState <> FormWindowState.Maximized Then
            Me.WindowState = FormWindowState.Maximized
        Else
            Me.WindowState = FormWindowState.Normal
        End If
    End Sub

    Private Sub LoadDashboardStats()
        Try
            If Con.State = ConnectionState.Closed Then
                Con.Open()
            End If

            Dim countQuery As String =
                "SELECT COUNT(*) FROM Appointments " &
                "WHERE AppointmentDate >= GETDATE() " &
                "  AND AppointmentDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE)) " &
                "  AND ISNULL(Status, 'Scheduled') IN ('Scheduled', 'Upcoming')"

            Dim remainingCount As Integer = 0
            Using cmdCount As New SqlCommand(countQuery, Con)
                remainingCount = Convert.ToInt32(cmdCount.ExecuteScalar())
            End Using

            Dim nextApptQuery As String =
                "SELECT TOP 1 " &
                "    FORMAT(a.AppointmentDate, 'h:mm tt') AS [ApptTime], " &
                "    c.FullName, " &
                "    ISNULL(NULLIF(c.Phone, ''), 'No Phone') AS [Phone] " &
                "FROM Appointments a " &
                "INNER JOIN Vehicles v ON a.VehicleID = v.VehicleID " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE a.AppointmentDate >= GETDATE() " &
                "  AND a.AppointmentDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE)) " &
                "  AND ISNULL(a.Status, 'Scheduled') IN ('Scheduled', 'Upcoming') " &
                "ORDER BY a.AppointmentDate ASC"

            Dim nextApptLine As String = "None"
            Using cmdNext As New SqlCommand(nextApptQuery, Con)
                Using reader As SqlDataReader = cmdNext.ExecuteReader()
                    If reader.Read() Then
                        nextApptLine = reader("ApptTime").ToString() & "  " & reader("FullName").ToString() & " (" & reader("Phone").ToString() & ")"
                    End If
                End Using
            End Using

            Dim inBayQuery As String =
                "SELECT COUNT(DISTINCT VehicleID) FROM RepairOrders " &
                "WHERE LOWER(LTRIM(RTRIM(ISNULL(Status, '')))) = 'in progress'"

            Dim vehiclesInBayCount As Integer = 0
            Using cmdInBay As New SqlCommand(inBayQuery, Con)
                vehiclesInBayCount = Convert.ToInt32(cmdInBay.ExecuteScalar())
            End Using

            lblTodaysAppointments.Text = "Today's Appointments :- " & remainingCount.ToString()
            lblNoTdyAppt.Text = "Upcoming Appointment :-" & Environment.NewLine & nextApptLine
            lblNoVehiclesInBay.Text = vehiclesInBayCount.ToString() & " in bay"

        Catch ex As Exception
            MessageBox.Show("Error loading dashboard stats: " & ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then
                Con.Close()
            End If
        End Try
    End Sub

    Private Sub btnCustomers_Click(sender As Object, e As EventArgs) Handles btnCustomers.Click
        Dim objFrmCustomers As New FrmCustomers
        objFrmCustomers.ShowDialog()
    End Sub

    Private Sub btnVehicles_Click(sender As Object, e As EventArgs) Handles btnVehicles.Click
        Dim objFrmVehicleBay As New FrmVehicles
        objFrmVehicleBay.ShowDialog()
    End Sub

    Private Sub btnAppointments_Click(sender As Object, e As EventArgs) Handles btnAppointments.Click
        Dim objFrmAppointments As New FrmAppointments
        objFrmAppointments.ShowDialog()
        LoadDashboardStats()
    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        Dim objFrmServices As New FrmServices
        objFrmServices.ShowDialog()
    End Sub

    Private Sub btnRepairOrders_Click(sender As Object, e As EventArgs) Handles btnRepairOrders.Click
        Dim objFrmRepairOrders As New FrmRepairOrders
        objFrmRepairOrders.ShowDialog()
        LoadDashboardStats()
    End Sub

    Private Sub btnReplacementParts_Click(sender As Object, e As EventArgs) Handles btnReplacementParts.Click
        Dim objFrmReplacementParts As New FrmReplacementParts
        objFrmReplacementParts.ShowDialog()
    End Sub

    Private Sub btnMechanics_Click(sender As Object, e As EventArgs) Handles btnMechanics.Click
        Dim objFrmMechanics As New FrmMechanics
        objFrmMechanics.ShowDialog()
    End Sub

    Private Sub btnFinancial_Click(sender As Object, e As EventArgs) Handles btnFinancial.Click
        Dim objFrmFinancial As New FrmFinancial
        objFrmFinancial.ShowDialog()
    End Sub

    Private Sub btnUsers_Click(sender As Object, e As EventArgs) Handles btnUsers.Click
        Dim objFrmUsers As New FrmUsers
        objFrmUsers.ShowDialog()
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        Dim objFrmSettings As New FrmSettings
        objFrmSettings.ShowDialog()
    End Sub

    Private Sub btnOpenAccount_Click(sender As Object, e As EventArgs) Handles btnOpenAccount.Click
        Dim objFrmUserAccount As New FrmUserAccount
        objFrmUserAccount.ShowDialog()
    End Sub

    Private Sub FrmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim role As String = ""

        If Not String.IsNullOrWhiteSpace(LoggedInUsername) Then
            Try
                If Con.State = ConnectionState.Closed Then
                    Con.Open()
                End If

                Dim query As String = "SELECT Role FROM Users WHERE Username = @Username"
                Dim cmd As New SqlCommand(query, Con)
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = LoggedInUsername

                role = Convert.ToString(cmd.ExecuteScalar())
            Catch ex As Exception
                MessageBox.Show("Error loading user role: " & ex.Message)
            Finally
                If Con.State = ConnectionState.Open Then
                    Con.Close()
                End If
            End Try
        End If

        btnUsers.Visible = (role = "Admin" OrElse role = "Manager")
        btnFinancial.Visible = (role = "Admin" OrElse role = "Manager")

        lblDateTime.Text = Now.ToLongTimeString
        lblDate.Text = Now.ToShortDateString

        LoadDashboardStats()
    End Sub

    Private Sub btnAddCustomer_Click(sender As Object, e As EventArgs) Handles btnAddCustomer.Click
        Dim objFrmCustomers As New FrmCustomers
        objFrmCustomers.StartPanel = "AddCustomer"
        objFrmCustomers.ShowDialog()
    End Sub

    Private Sub tmr_Tick(sender As Object, e As EventArgs) Handles tmr.Tick
        lblDateTime.Text = Now.ToLongTimeString
        lblDate.Text = Now.ToShortDateString

        If Now.Second = 0 Then
            LoadDashboardStats()
        End If
    End Sub

    Private Sub btnAddPartsStock_Click(sender As Object, e As EventArgs) Handles btnAddPartsStock.Click
        Dim objAddStock As New FrmReplacementParts
        objAddStock.StartPanel = "AddStock"
        objAddStock.ShowDialog()
    End Sub

    Private Sub btnAddNewVehicle_Click(sender As Object, e As EventArgs) Handles btnAddNewVehicle.Click
        Dim objAddVehicle As New FrmVehicles
        objAddVehicle.StartPanel = "AddVehicle"
        objAddVehicle.ShowDialog()
    End Sub

    Private Sub btnBookAppointment_Click(sender As Object, e As EventArgs) Handles btnBookAppointment.Click
        Dim objBookAppointment As New FrmAppointments
        objBookAppointment.StartPanel = "AddAppointment"
        objBookAppointment.ShowDialog()
        LoadDashboardStats()
    End Sub

    Private Sub btnAddSpareParts_Click(sender As Object, e As EventArgs) Handles btnAddSpareParts.Click
        Dim objaddNewPart As New FrmReplacementParts
        objaddNewPart.StartPanel = "AddNewPart"
        objaddNewPart.ShowDialog()
    End Sub



    Private Sub btnNewRO_Click(sender As Object, e As EventArgs) Handles btnNewRO.Click
        Dim objaddnewRepairOrder As New FrmRepairOrders
        objaddnewRepairOrder.StartPanel = "NewRepairOrder"
        objaddnewRepairOrder.ShowDialog()
    End Sub

    Private Sub btnAssignMechanic_Click(sender As Object, e As EventArgs) Handles btnAssignMechanic.Click
        Dim objAssignMechanic As New FrmRepairOrders
        objAssignMechanic.StartPanel = "AssignMechanic"
        objAssignMechanic.ShowDialog()
    End Sub

    Private Sub btnNewSale_Click(sender As Object, e As EventArgs) Handles btnNewSale.Click
        Dim objFreshSale As New FrmSales
        objFreshSale.StartPanel = "FreshSale"
        objFreshSale.ShowDialog()
    End Sub

    Private Sub btnSales_Click(sender As Object, e As EventArgs) Handles btnSales.Click
        Dim objSales As New FrmSales
        objSales.ShowDialog()
    End Sub
End Class