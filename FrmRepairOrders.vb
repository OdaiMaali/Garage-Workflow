Imports System.Data
Imports System.Data.SqlClient
Imports Guna.UI2.WinForms

Public Class FrmRepairOrders
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Public StartPanel As String = ""

    Private SelectedAppointmentID As Integer = 0
    Private SelectedAppointmentVehicleID As Integer = 0

    Private SelectedNewVehicleID As Integer = 0

    Private SelectedRepairOrderID As Integer = 0
    Private OriginalMechanicID As Integer = 0
    Private RepairOrderEditMode As Boolean = False

    Private Sub FrmRepairOrders_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        NewROPanel.Visible = (StartPanel = "NewRepairOrder")

        FromAppointmentsPanel.Hide()
        ViewROPanel.Hide()
        NewROPanel.Hide()

        RepairOrderSearchList.Visible = False
        RepairOrderSearchListNewRO.Visible = False
        RepairOrderSearchListViewRO.Visible = False
        btnEditRepairOrderViewRO.Visible = Not chkViewOldRO.Checked

        FromAppointmentServiceSearchList.Visible = False
        NewROServiceSearchList.Visible = False
        ViewROServiceSearchList.Visible = False

        FillTimeOptions(cbAppointmentTime)
        FillTimeOptions(NewROcbAppointmentTime)
        FillTimeOptions(ViewROcbAppointmentTime)

        SetTimeSelection(cbAppointmentTime, DateTime.Now)
        SetTimeSelection(NewROcbAppointmentTime, DateTime.Now)
        SetTimeSelection(ViewROcbAppointmentTime, DateTime.Now)

        FillRepairOrderStatuses(cbViewAppointmentStatus)
        FillRepairOrderStatuses(NewROcbViewAppointmentStatus)
        FillRepairOrderStatuses(ViewROcbViewAppointmentStatus)

        cbViewAppointmentStatus.SelectedItem = "In Progress"
        NewROcbViewAppointmentStatus.SelectedItem = "In Progress"

        LoadAvailableMechanics(cbFromAppointmentMechanic, 0)
        LoadAvailableMechanics(cbNewRoMechanic, 0)

        txtFullname.ReadOnly = True
        txtPhoneNumber.ReadOnly = True
        txtVehicleMake.ReadOnly = True
        txtVehicleModel.ReadOnly = True
        txtVehicleYear.ReadOnly = True
        txtVehiclePlateNumber.ReadOnly = True

        txtFullnameNewRO.ReadOnly = True
        txtPhoneNumberNewRO.ReadOnly = True
        txtVehicleMakeNewRO.ReadOnly = True
        txtVehicleModelNewRO.ReadOnly = True
        txtVehicleYearNewRO.ReadOnly = True
        txtVehiclePlateNumberNewRO.ReadOnly = True

        SetRepairOrderEditMode(False)

    End Sub

    ' FILL THE TIME DROPDOWNS
    Private Sub FillTimeOptions(combo As ComboBox)

        combo.Items.Clear()
        combo.DropDownStyle = ComboBoxStyle.DropDownList

        For hour As Integer = 0 To 23
            For minute As Integer = 0 To 59 Step 30
                Dim timeValue As DateTime = DateTime.Today.AddHours(hour).AddMinutes(minute)
                combo.Items.Add(timeValue.ToString("hh:mm tt"))
            Next
        Next

        combo.SelectedIndex = 0

    End Sub

    ' SELECT A TIME, ADDING IT IF IT IS NOT ONE OF THE DEFAULT TIME OPTIONS
    Private Sub SetTimeSelection(combo As ComboBox, selectedTime As DateTime)

        Dim timeText As String = selectedTime.ToString("hh:mm tt")

        If Not combo.Items.Contains(timeText) Then
            combo.Items.Add(timeText)
        End If

        combo.SelectedItem = timeText

    End Sub

    ' FILL REPAIR ORDER STATUSES
    Private Sub FillRepairOrderStatuses(combo As ComboBox)

        combo.Items.Clear()
        combo.DropDownStyle = ComboBoxStyle.DropDownList

        combo.Items.Add("Pending")
        combo.Items.Add("In Progress")
        combo.Items.Add("Waiting for Parts")
        combo.Items.Add("Completed")
        combo.Items.Add("Cancelled")

    End Sub

    ' CHECK IF A REPAIR ORDER IS STILL ACTIVE
    Private Function IsActiveRepairOrder(status As String) As Boolean

        Return status <> "Completed" AndAlso status <> "Cancelled"

    End Function

    ' GET DATE AND TIME FROM A DATE PICKER AND TIME DROPDOWN
    Private Function GetSelectedDateTime(datePicker As Guna2DateTimePicker, timeCombo As ComboBox) As DateTime

        Dim selectedDateTime As DateTime

        If DateTime.TryParse(datePicker.Value.ToShortDateString() & " " & timeCombo.Text, selectedDateTime) Then
            Return selectedDateTime
        End If

        Return datePicker.Value

    End Function

    ' LOAD MECHANICS WHO ARE AVAILABLE
    ' THE CURRENT MECHANIC IS ALSO INCLUDED WHEN VIEWING AN EXISTING ORDER
    Private Sub LoadAvailableMechanics(combo As ComboBox, currentMechanicID As Integer)

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT MechanicID, FullName FROM Mechanics " &
                "WHERE (IsActive = 0 AND NOT EXISTS " &
                "(SELECT 1 FROM RepairOrders WHERE RepairOrders.MechanicID = Mechanics.MechanicID " &
                "AND RepairOrders.Status NOT IN ('Completed', 'Cancelled'))) " &
                "OR MechanicID = @CurrentMechanicID ORDER BY FullName"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@CurrentMechanicID", currentMechanicID)

            Dim dt As New DataTable()

            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

            combo.DataSource = Nothing
            combo.Items.Clear()
            combo.DisplayMember = "FullName"
            combo.ValueMember = "MechanicID"
            combo.DataSource = dt
            combo.DropDownStyle = ComboBoxStyle.DropDownList

            If currentMechanicID > 0 Then
                combo.SelectedValue = currentMechanicID
            Else
                combo.SelectedIndex = -1
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' GET THE SELECTED MECHANIC ID
    Private Function GetSelectedMechanicID(combo As ComboBox) As Integer

        If combo.SelectedIndex = -1 OrElse combo.SelectedValue Is Nothing Then
            Return 0
        End If

        If Not IsNumeric(combo.SelectedValue) Then
            Return 0
        End If

        Return Convert.ToInt32(combo.SelectedValue)

    End Function

    ' ADD TEXT TO THE REASON BOX WITHOUT EXCEEDING THE DATABASE LIMIT
    Private Sub AddTextToReason(reasonBox As RichTextBox, textToAdd As String)

        Dim newText As String = reasonBox.Text.Trim()

        If newText <> "" Then
            newText &= Environment.NewLine
        End If

        newText &= textToAdd

        If newText.Length > 500 Then
            MessageBox.Show("The repair description cannot exceed 500 characters.")
            Return
        End If

        reasonBox.Text = newText

    End Sub

    ' SEARCH BOTH SERVICES AND SPARE PARTS USING THE EXISTING SEARCH CONTROLS
    Private Sub SearchServices(searchBox As Guna2TextBox, resultList As ListBox)

        resultList.DataSource = Nothing
        resultList.Items.Clear()

        If searchBox.Text.Trim() = "" Then
            resultList.Visible = False
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT 'Service: ' + ServiceName AS DisplayText, 'Service: ' + ServiceName AS ItemText " &
                "FROM Services WHERE ServiceName LIKE @Search " &
                "UNION ALL " &
                "SELECT 'Part: ' + PartName + ' (' + PartNumber + ') - Stock: ' + CAST(QuantityInStock AS varchar(10)) AS DisplayText, " &
                "'Part: ' + PartName + ' (' + PartNumber + ') x1' AS ItemText " &
                "FROM SpareParts WHERE (PartName LIKE @Search OR PartNumber LIKE @Search) AND QuantityInStock > 0 " &
                "ORDER BY DisplayText"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", "%" & searchBox.Text.Trim() & "%")

            Dim dt As New DataTable()

            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

            resultList.DisplayMember = "DisplayText"
            resultList.ValueMember = "ItemText"
            resultList.DataSource = dt
            resultList.Visible = resultList.Items.Count > 0

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' ADD THE SELECTED SERVICE OR PART TO THE REPAIR DESCRIPTION
    Private Sub AddSelectedService(resultList As ListBox, searchBox As Guna2TextBox, reasonBox As RichTextBox)

        If resultList.SelectedIndex = -1 OrElse resultList.SelectedValue Is Nothing Then
            Return
        End If

        AddTextToReason(reasonBox, resultList.SelectedValue.ToString())

        searchBox.Clear()
        resultList.DataSource = Nothing
        resultList.Items.Clear()
        resultList.Visible = False

    End Sub

    ' SHOW THE FROM APPOINTMENTS PANEL
    Private Sub btnAddFromAppointment_Click(sender As Object, e As EventArgs) Handles btnAddFromAppointment.Click

        FromAppointmentsPanel.Show()
        ViewROPanel.Hide()
        NewROPanel.Hide()

        LoadAvailableMechanics(cbFromAppointmentMechanic, 0)

    End Sub

    ' SHOW THE VIEW REPAIR ORDERS PANEL
    Private Sub btnViewRO_Click(sender As Object, e As EventArgs) Handles btnViewRO.Click

        ViewROPanel.Show()
        FromAppointmentsPanel.Hide()
        NewROPanel.Hide()

        SetRepairOrderEditMode(False)
        txtRepairOrderSearchViewRO.Clear()
        RepairOrderSearchListViewRO.DataSource = Nothing
        RepairOrderSearchListViewRO.Visible = False

    End Sub

    ' SHOW THE NEW REPAIR ORDER PANEL
    Private Sub btnNewRO_Click(sender As Object, e As EventArgs) Handles btnNewRO.Click

        NewROPanel.Show()
        FromAppointmentsPanel.Hide()
        ViewROPanel.Hide()

        LoadAvailableMechanics(cbNewRoMechanic, 0)

    End Sub

    ' SEARCH SCHEDULED APPOINTMENTS
    Private Sub txtRepairOrderSearch_TextChanged(sender As Object, e As EventArgs) Handles txtRepairOrderSearch.TextChanged

        RepairOrderSearchList.DataSource = Nothing
        RepairOrderSearchList.Items.Clear()
        SelectedAppointmentID = 0
        SelectedAppointmentVehicleID = 0

        If txtRepairOrderSearch.Text.Trim() = "" Then
            RepairOrderSearchList.Visible = False
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT a.AppointmentID, " &
                "c.FullName + ' + ' + v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS varchar(4)) + " &
                "' - ' + v.PlateNumber + ' - ' + CONVERT(varchar(10), a.AppointmentDate, 101) AS DisplayText " &
                "FROM Appointments a " &
                "INNER JOIN Vehicles v ON a.VehicleID = v.VehicleID " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE a.Status = 'Scheduled' AND " &
                "(c.FullName LIKE @Search OR v.Make LIKE @Search OR v.Model LIKE @Search " &
                "OR v.PlateNumber LIKE @Search OR CAST(v.Year AS varchar(4)) LIKE @Search) " &
                "ORDER BY a.AppointmentDate"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", "%" & txtRepairOrderSearch.Text.Trim() & "%")

            Dim dt As New DataTable()

            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

            RepairOrderSearchList.DisplayMember = "DisplayText"
            RepairOrderSearchList.ValueMember = "AppointmentID"
            RepairOrderSearchList.DataSource = dt
            RepairOrderSearchList.Visible = RepairOrderSearchList.Items.Count > 0

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' LOAD THE SELECTED APPOINTMENT
    Private Sub LoadSelectedAppointment()

        If RepairOrderSearchList.SelectedIndex = -1 OrElse RepairOrderSearchList.SelectedValue Is Nothing Then
            Return
        End If

        SelectedAppointmentID = Convert.ToInt32(RepairOrderSearchList.SelectedValue)

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT a.AppointmentID, a.VehicleID, a.AppointmentDate, a.Reason, " &
                "c.FullName, c.Phone, v.Make, v.Model, v.Year, v.PlateNumber " &
                "FROM Appointments a " &
                "INNER JOIN Vehicles v ON a.VehicleID = v.VehicleID " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE a.AppointmentID = @AppointmentID AND a.Status = 'Scheduled'"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@AppointmentID", SelectedAppointmentID)

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                SelectedAppointmentVehicleID = Convert.ToInt32(reader("VehicleID"))

                txtFullname.Text = reader("FullName").ToString()
                txtPhoneNumber.Text = reader("Phone").ToString()
                txtVehicleMake.Text = reader("Make").ToString()
                txtVehicleModel.Text = reader("Model").ToString()
                txtVehicleYear.Text = reader("Year").ToString()
                txtVehiclePlateNumber.Text = reader("PlateNumber").ToString()

                Dim appointmentDate As DateTime = Convert.ToDateTime(reader("AppointmentDate"))
                ViewAppointmentDateTime.Value = appointmentDate
                SetTimeSelection(cbAppointmentTime, appointmentDate)

                If reader("Reason") Is DBNull.Value Then
                    ReasonForVisitFA.Clear()
                Else
                    ReasonForVisitFA.Text = reader("Reason").ToString()
                End If

                cbViewAppointmentStatus.SelectedItem = "In Progress"

            Else
                MessageBox.Show("This appointment was not found or is no longer scheduled.")
                SelectedAppointmentID = 0
            End If

            reader.Close()
            RepairOrderSearchList.Visible = False

            LoadAvailableMechanics(cbFromAppointmentMechanic, 0)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' ENTER TO SELECT AN APPOINTMENT
    Private Sub txtRepairOrderSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRepairOrderSearch.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If RepairOrderSearchList.Items.Count > 0 Then
                RepairOrderSearchList.SelectedIndex = 0
                LoadSelectedAppointment()
            End If
        End If

    End Sub

    ' DOUBLE-CLICK TO SELECT AN APPOINTMENT
    Private Sub RepairOrderSearchList_DoubleClick(sender As Object, e As EventArgs) Handles RepairOrderSearchList.DoubleClick

        LoadSelectedAppointment()

    End Sub

    ' SEARCH SERVICES IN FROM APPOINTMENTS
    Private Sub txtFromAppointmentSearchForService_TextChanged(sender As Object, e As EventArgs) Handles txtFromAppointmentSearchForService.TextChanged

        SearchServices(txtFromAppointmentSearchForService, FromAppointmentServiceSearchList)

    End Sub

    Private Sub txtFromAppointmentSearchForService_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFromAppointmentSearchForService.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If FromAppointmentServiceSearchList.Items.Count > 0 Then
                FromAppointmentServiceSearchList.SelectedIndex = 0
                AddSelectedService(FromAppointmentServiceSearchList, txtFromAppointmentSearchForService, ReasonForVisitFA)
            End If
        End If

    End Sub

    Private Sub FromAppointmentServiceSearchList_DoubleClick(sender As Object, e As EventArgs) Handles FromAppointmentServiceSearchList.DoubleClick

        AddSelectedService(FromAppointmentServiceSearchList, txtFromAppointmentSearchForService, ReasonForVisitFA)

    End Sub

    ' CREATE A REPAIR ORDER FROM AN APPOINTMENT
    Private Sub btnSaveEdits_Click(sender As Object, e As EventArgs) Handles btnSaveEdits.Click

        If SelectedAppointmentID = 0 OrElse SelectedAppointmentVehicleID = 0 Then
            MessageBox.Show("Please search for a scheduled appointment first.")
            Return
        End If

        Dim mechanicID As Integer = GetSelectedMechanicID(cbFromAppointmentMechanic)

        If mechanicID = 0 Then
            MessageBox.Show("Please choose an available mechanic.")
            Return
        End If

        If cbViewAppointmentStatus.Text <> "In Progress" AndAlso cbViewAppointmentStatus.Text <> "Pending" Then
            MessageBox.Show("A repair order created from an appointment must be Pending or In Progress.")
            Return
        End If

        If ReasonForVisitFA.Text.Trim() = "" Then
            MessageBox.Show("Please enter the reason for the repair.")
            Return
        End If

        If ReasonForVisitFA.Text.Length > 500 Then
            MessageBox.Show("The repair description cannot exceed 500 characters.")
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim checkQuery As String = "SELECT COUNT(*) FROM Appointments WHERE AppointmentID = @AppointmentID AND Status = 'Scheduled'"
            Dim checkCmd As New SqlCommand(checkQuery, Con)
            checkCmd.Parameters.AddWithValue("@AppointmentID", SelectedAppointmentID)

            If Convert.ToInt32(checkCmd.ExecuteScalar()) = 0 Then
                MessageBox.Show("This appointment has already been converted or changed.")
                Return
            End If

            Dim query As String =
                "INSERT INTO RepairOrders (VehicleID, MechanicID, AppointmentID, DateOpened, ProblemDescription, Status) " &
                "VALUES (@VehicleID, @MechanicID, @AppointmentID, @DateOpened, @ProblemDescription, @Status)"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@VehicleID", SelectedAppointmentVehicleID)
            cmd.Parameters.AddWithValue("@MechanicID", mechanicID)
            cmd.Parameters.AddWithValue("@AppointmentID", SelectedAppointmentID)
            cmd.Parameters.AddWithValue("@DateOpened", GetSelectedDateTime(ViewAppointmentDateTime, cbAppointmentTime))
            cmd.Parameters.AddWithValue("@ProblemDescription", ReasonForVisitFA.Text.Trim())
            cmd.Parameters.AddWithValue("@Status", cbViewAppointmentStatus.Text)

            cmd.ExecuteNonQuery()

            Dim mechanicCmd As New SqlCommand("UPDATE Mechanics SET IsActive = 1 WHERE MechanicID = @MechanicID", Con)
            mechanicCmd.Parameters.AddWithValue("@MechanicID", mechanicID)
            mechanicCmd.ExecuteNonQuery()

            Dim appointmentStatus As String = "Converted"

            If cbViewAppointmentStatus.Text = "Completed" Then
                appointmentStatus = "Completed"
            ElseIf cbViewAppointmentStatus.Text = "Cancelled" Then
                appointmentStatus = "Cancelled"
            End If

            Dim appointmentCmd As New SqlCommand("UPDATE Appointments SET Status = @Status WHERE AppointmentID = @AppointmentID", Con)
            appointmentCmd.Parameters.AddWithValue("@Status", appointmentStatus)
            appointmentCmd.Parameters.AddWithValue("@AppointmentID", SelectedAppointmentID)
            appointmentCmd.ExecuteNonQuery()

            MessageBox.Show("Repair order created successfully!")

            ClearFromAppointmentPanel()
            txtRepairOrderSearch.Clear()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' CANCEL THE FROM APPOINTMENTS PANEL
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        ClearFromAppointmentPanel()
        FromAppointmentsPanel.Hide()

    End Sub

    Private Sub ClearFromAppointmentPanel()

        SelectedAppointmentID = 0
        SelectedAppointmentVehicleID = 0

        txtFullname.Clear()
        txtPhoneNumber.Clear()
        txtVehicleMake.Clear()
        txtVehicleModel.Clear()
        txtVehicleYear.Clear()
        txtVehiclePlateNumber.Clear()

        ReasonForVisitFA.Clear()
        txtRepairOrderSearch.Clear()
        txtFromAppointmentSearchForService.Clear()

        RepairOrderSearchList.DataSource = Nothing
        FromAppointmentServiceSearchList.DataSource = Nothing

        RepairOrderSearchList.Visible = False
        FromAppointmentServiceSearchList.Visible = False

        cbFromAppointmentMechanic.SelectedIndex = -1
        cbViewAppointmentStatus.SelectedItem = "In Progress"

    End Sub

    ' SEARCH CUSTOMER VEHICLES FOR A NEW WALK-IN REPAIR ORDER
    Private Sub txtRepairOrderSearchNewRO_TextChanged(sender As Object, e As EventArgs) Handles txtRepairOrderSearchNewRO.TextChanged

        RepairOrderSearchListNewRO.DataSource = Nothing
        RepairOrderSearchListNewRO.Items.Clear()
        SelectedNewVehicleID = 0

        If txtRepairOrderSearchNewRO.Text.Trim() = "" Then
            RepairOrderSearchListNewRO.Visible = False
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT v.VehicleID, " &
                "c.FullName + ' + ' + v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS varchar(4)) + " &
                "' - ' + v.PlateNumber AS DisplayText " &
                "FROM Vehicles v INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE c.FullName LIKE @Search OR v.Make LIKE @Search OR v.Model LIKE @Search " &
                "OR v.PlateNumber LIKE @Search OR CAST(v.Year AS varchar(4)) LIKE @Search " &
                "ORDER BY c.FullName, v.Make, v.Model"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", "%" & txtRepairOrderSearchNewRO.Text.Trim() & "%")

            Dim dt As New DataTable()

            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

            RepairOrderSearchListNewRO.DisplayMember = "DisplayText"
            RepairOrderSearchListNewRO.ValueMember = "VehicleID"
            RepairOrderSearchListNewRO.DataSource = dt
            RepairOrderSearchListNewRO.Visible = RepairOrderSearchListNewRO.Items.Count > 0

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' LOAD SELECTED CUSTOMER AND VEHICLE FOR NEW REPAIR ORDER
    Private Sub LoadSelectedNewROVehicle()

        If RepairOrderSearchListNewRO.SelectedIndex = -1 OrElse RepairOrderSearchListNewRO.SelectedValue Is Nothing Then
            Return
        End If

        SelectedNewVehicleID = Convert.ToInt32(RepairOrderSearchListNewRO.SelectedValue)

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT c.FullName, c.Phone, v.Make, v.Model, v.Year, v.PlateNumber " &
                "FROM Vehicles v INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE v.VehicleID = @VehicleID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@VehicleID", SelectedNewVehicleID)

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                txtFullnameNewRO.Text = reader("FullName").ToString()
                txtPhoneNumberNewRO.Text = reader("Phone").ToString()
                txtVehicleMakeNewRO.Text = reader("Make").ToString()
                txtVehicleModelNewRO.Text = reader("Model").ToString()
                txtVehicleYearNewRO.Text = reader("Year").ToString()
                txtVehiclePlateNumberNewRO.Text = reader("PlateNumber").ToString()

            Else
                MessageBox.Show("Vehicle not found.")
                SelectedNewVehicleID = 0
            End If

            reader.Close()
            RepairOrderSearchListNewRO.Visible = False

            LoadAvailableMechanics(cbNewRoMechanic, 0)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' ENTER TO SELECT A WALK-IN VEHICLE
    Private Sub txtRepairOrderSearchNewRO_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRepairOrderSearchNewRO.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If RepairOrderSearchListNewRO.Items.Count > 0 Then
                RepairOrderSearchListNewRO.SelectedIndex = 0
                LoadSelectedNewROVehicle()
            End If
        End If

    End Sub

    ' DOUBLE-CLICK TO SELECT A WALK-IN VEHICLE
    Private Sub RepairOrderSearchListNewRO_DoubleClick(sender As Object, e As EventArgs) Handles RepairOrderSearchListNewRO.DoubleClick

        LoadSelectedNewROVehicle()

    End Sub

    ' SEARCH SERVICES IN NEW REPAIR ORDER
    Private Sub NewROSearchForService_TextChanged(sender As Object, e As EventArgs) Handles NewROSearchForService.TextChanged

        SearchServices(NewROSearchForService, NewROServiceSearchList)

    End Sub

    Private Sub NewROSearchForService_KeyDown(sender As Object, e As KeyEventArgs) Handles NewROSearchForService.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If NewROServiceSearchList.Items.Count > 0 Then
                NewROServiceSearchList.SelectedIndex = 0
                AddSelectedService(NewROServiceSearchList, NewROSearchForService, ReasonForVisitNewRO)
            End If
        End If

    End Sub

    Private Sub NewROServiceSearchList_DoubleClick(sender As Object, e As EventArgs) Handles NewROServiceSearchList.DoubleClick

        AddSelectedService(NewROServiceSearchList, NewROSearchForService, ReasonForVisitNewRO)

    End Sub

    ' CREATE A NEW WALK-IN REPAIR ORDER
    Private Sub btnSaveNewRO_Click(sender As Object, e As EventArgs) Handles btnSaveNewRO.Click

        If SelectedNewVehicleID = 0 Then
            MessageBox.Show("Please search for and select a customer vehicle first.")
            Return
        End If

        Dim mechanicID As Integer = GetSelectedMechanicID(cbNewRoMechanic)

        If mechanicID = 0 Then
            MessageBox.Show("Please choose an available mechanic.")
            Return
        End If

        If NewROcbViewAppointmentStatus.Text <> "Pending" AndAlso NewROcbViewAppointmentStatus.Text <> "In Progress" Then
            MessageBox.Show("A new repair order must be Pending or In Progress.")
            Return
        End If

        If ReasonForVisitNewRO.Text.Trim() = "" Then
            MessageBox.Show("Please enter the reason for the repair.")
            Return
        End If

        If ReasonForVisitNewRO.Text.Length > 500 Then
            MessageBox.Show("The repair description cannot exceed 500 characters.")
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "INSERT INTO RepairOrders (VehicleID, MechanicID, DateOpened, ProblemDescription, Status) " &
                "VALUES (@VehicleID, @MechanicID, @DateOpened, @ProblemDescription, @Status)"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@VehicleID", SelectedNewVehicleID)
            cmd.Parameters.AddWithValue("@MechanicID", mechanicID)
            cmd.Parameters.AddWithValue("@DateOpened", GetSelectedDateTime(NewROViewAppointmentDateTime, NewROcbAppointmentTime))
            cmd.Parameters.AddWithValue("@ProblemDescription", ReasonForVisitNewRO.Text.Trim())
            cmd.Parameters.AddWithValue("@Status", NewROcbViewAppointmentStatus.Text)

            cmd.ExecuteNonQuery()

            Dim mechanicCmd As New SqlCommand("UPDATE Mechanics SET IsActive = 1 WHERE MechanicID = @MechanicID", Con)
            mechanicCmd.Parameters.AddWithValue("@MechanicID", mechanicID)
            mechanicCmd.ExecuteNonQuery()

            MessageBox.Show("Repair order created successfully!")

            ClearNewROPanel()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    Private Sub ClearNewROPanel()

        SelectedNewVehicleID = 0

        txtRepairOrderSearchNewRO.Clear()
        txtFullnameNewRO.Clear()
        txtPhoneNumberNewRO.Clear()
        txtVehicleMakeNewRO.Clear()
        txtVehicleModelNewRO.Clear()
        txtVehicleYearNewRO.Clear()
        txtVehiclePlateNumberNewRO.Clear()

        NewROSearchForService.Clear()
        ReasonForVisitNewRO.Clear()

        RepairOrderSearchListNewRO.DataSource = Nothing
        NewROServiceSearchList.DataSource = Nothing

        RepairOrderSearchListNewRO.Visible = False
        NewROServiceSearchList.Visible = False

        cbNewRoMechanic.SelectedIndex = -1
        NewROcbViewAppointmentStatus.SelectedItem = "In Progress"

    End Sub

    ' SEARCH ACTIVE OR OLD REPAIR ORDERS
    Private Sub txtRepairOrderSearchViewRO_TextChanged(sender As Object, e As EventArgs) Handles txtRepairOrderSearchViewRO.TextChanged

        RepairOrderSearchListViewRO.DataSource = Nothing
        RepairOrderSearchListViewRO.Items.Clear()
        SelectedRepairOrderID = 0
        btnEditRepairOrderViewRO.Visible = Not chkViewOldRO.Checked

        If txtRepairOrderSearchViewRO.Text.Trim() = "" Then
            RepairOrderSearchListViewRO.Visible = False
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim statusFilter As String

            If chkViewOldRO.Checked Then
                statusFilter = "ro.Status IN ('Completed', 'Cancelled')"
            Else
                statusFilter = "ro.Status NOT IN ('Completed', 'Cancelled')"
            End If

            Dim query As String =
                "SELECT ro.RepairOrderID, " &
                "'RO #' + CAST(ro.RepairOrderID AS varchar(10)) + ' + ' + c.FullName + ' + ' + " &
                "v.Make + ' ' + v.Model + ' - ' + v.PlateNumber + ' - ' + ro.Status AS DisplayText " &
                "FROM RepairOrders ro " &
                "INNER JOIN Vehicles v ON ro.VehicleID = v.VehicleID " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE " & statusFilter & " AND " &
                "(c.FullName LIKE @Search OR v.Make LIKE @Search OR v.Model LIKE @Search " &
                "OR v.PlateNumber LIKE @Search OR CAST(ro.RepairOrderID AS varchar(10)) LIKE @Search) " &
                "ORDER BY ro.DateOpened DESC"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", "%" & txtRepairOrderSearchViewRO.Text.Trim() & "%")

            Dim dt As New DataTable()

            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

            RepairOrderSearchListViewRO.DisplayMember = "DisplayText"
            RepairOrderSearchListViewRO.ValueMember = "RepairOrderID"
            RepairOrderSearchListViewRO.DataSource = dt
            RepairOrderSearchListViewRO.Visible = RepairOrderSearchListViewRO.Items.Count > 0

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' SWITCH BETWEEN ACTIVE AND OLD REPAIR ORDERS
    Private Sub chkViewOldRO_CheckedChanged(sender As Object, e As EventArgs) Handles chkViewOldRO.CheckedChanged

        Dim currentSearch As String = txtRepairOrderSearchViewRO.Text

        ClearViewRepairOrder()
        btnEditRepairOrderViewRO.Visible = Not chkViewOldRO.Checked

        txtRepairOrderSearchViewRO.Text = currentSearch

    End Sub

    ' LOAD THE SELECTED ACTIVE REPAIR ORDER
    Private Sub LoadSelectedRepairOrder()

        If RepairOrderSearchListViewRO.SelectedIndex = -1 OrElse RepairOrderSearchListViewRO.SelectedValue Is Nothing Then
            Return
        End If

        SelectedRepairOrderID = Convert.ToInt32(RepairOrderSearchListViewRO.SelectedValue)

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT ro.RepairOrderID, ro.MechanicID, ro.DateOpened, ro.ProblemDescription, ro.Status, " &
                "c.FullName, c.Phone, v.Make, v.Model, v.Year, v.PlateNumber " &
                "FROM RepairOrders ro " &
                "INNER JOIN Vehicles v ON ro.VehicleID = v.VehicleID " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE ro.RepairOrderID = @RepairOrderID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@RepairOrderID", SelectedRepairOrderID)

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                OriginalMechanicID = Convert.ToInt32(reader("MechanicID"))

                txtFullnameViewRO.Text = reader("FullName").ToString()
                txtPhoneNumberViewRO.Text = reader("Phone").ToString()
                txtVehicleMakeViewRO.Text = reader("Make").ToString()
                txtVehicleModelViewRO.Text = reader("Model").ToString()
                txtVehicleYearViewRO.Text = reader("Year").ToString()
                txtVehiclePlateNumberViewRO.Text = reader("PlateNumber").ToString()

                Dim openedDate As DateTime = Convert.ToDateTime(reader("DateOpened"))
                ViewROViewAppointmentDateTime.Value = openedDate
                SetTimeSelection(ViewROcbAppointmentTime, openedDate)

                ReasonForVisitViewRO.Text = reader("ProblemDescription").ToString()
                ViewROcbViewAppointmentStatus.SelectedItem = reader("Status").ToString()

            Else
                MessageBox.Show("Repair order not found.")
                SelectedRepairOrderID = 0
            End If

            reader.Close()

            If SelectedRepairOrderID > 0 Then
                LoadAvailableMechanics(vbViewRoMechanic, OriginalMechanicID)
            End If

            RepairOrderSearchListViewRO.Visible = False
            SetRepairOrderEditMode(False)
            btnEditRepairOrderViewRO.Visible = Not chkViewOldRO.Checked

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    ' ENTER TO SELECT A REPAIR ORDER
    Private Sub txtRepairOrderSearchViewRO_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRepairOrderSearchViewRO.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If RepairOrderSearchListViewRO.Items.Count > 0 Then
                RepairOrderSearchListViewRO.SelectedIndex = 0
                LoadSelectedRepairOrder()
            End If
        End If

    End Sub

    ' DOUBLE-CLICK TO SELECT A REPAIR ORDER
    Private Sub RepairOrderSearchListViewRO_DoubleClick(sender As Object, e As EventArgs) Handles RepairOrderSearchListViewRO.DoubleClick

        LoadSelectedRepairOrder()

    End Sub

    ' SEARCH SERVICES IN VIEW REPAIR ORDER
    Private Sub txtViewROSearchForService_TextChanged(sender As Object, e As EventArgs) Handles txtViewROSearchForService.TextChanged

        SearchServices(txtViewROSearchForService, ViewROServiceSearchList)

    End Sub

    Private Sub txtViewROSearchForService_KeyDown(sender As Object, e As KeyEventArgs) Handles txtViewROSearchForService.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If ViewROServiceSearchList.Items.Count > 0 Then
                ViewROServiceSearchList.SelectedIndex = 0
                AddSelectedService(ViewROServiceSearchList, txtViewROSearchForService, ReasonForVisitViewRO)
            End If
        End If

    End Sub

    Private Sub ViewROServiceSearchList_DoubleClick(sender As Object, e As EventArgs) Handles ViewROServiceSearchList.DoubleClick

        AddSelectedService(ViewROServiceSearchList, txtViewROSearchForService, ReasonForVisitViewRO)

    End Sub

    ' TURN EDIT MODE ON OR OFF
    Private Sub SetRepairOrderEditMode(editing As Boolean)

        RepairOrderEditMode = editing

        ReasonForVisitViewRO.ReadOnly = Not editing
        ViewROViewAppointmentDateTime.Enabled = editing
        ViewROcbAppointmentTime.Enabled = editing
        ViewROcbViewAppointmentStatus.Enabled = editing
        vbViewRoMechanic.Enabled = editing
        txtViewROSearchForService.Enabled = editing

        If editing Then
            btnEditRepairOrderViewRO.Text = "Save"
        Else
            btnEditRepairOrderViewRO.Text = "Edit"
        End If

    End Sub

    ' EDIT / SAVE THE SELECTED REPAIR ORDER
    Private Sub btnEditRepairOrderViewRO_Click(sender As Object, e As EventArgs) Handles btnEditRepairOrderViewRO.Click

        If SelectedRepairOrderID = 0 Then
            MessageBox.Show("Please search for a repair order first.")
            Return
        End If

        If chkViewOldRO.Checked Then
            MessageBox.Show("Old repair orders are view-only.")
            Return
        End If

        If RepairOrderEditMode = False Then
            SetRepairOrderEditMode(True)
            Return
        End If

        SaveRepairOrderChanges()

    End Sub

    Private Sub SaveRepairOrderChanges()

        Dim mechanicID As Integer = GetSelectedMechanicID(vbViewRoMechanic)

        If mechanicID = 0 Then
            MessageBox.Show("Please choose an available mechanic.")
            Return
        End If

        If ViewROcbViewAppointmentStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please choose a repair order status.")
            Return
        End If

        If ReasonForVisitViewRO.Text.Trim() = "" Then
            MessageBox.Show("Please enter the repair description.")
            Return
        End If

        If ReasonForVisitViewRO.Text.Length > 500 Then
            MessageBox.Show("The repair description cannot exceed 500 characters.")
            Return
        End If

        Dim newStatus As String = ViewROcbViewAppointmentStatus.Text
        Dim mechanicShouldBeActive As Boolean = IsActiveRepairOrder(newStatus)

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            If mechanicID <> OriginalMechanicID Then

                Dim checkQuery As String =
                    "SELECT COUNT(*) FROM RepairOrders WHERE MechanicID = @MechanicID " &
                    "AND RepairOrderID <> @RepairOrderID AND Status NOT IN ('Completed', 'Cancelled')"

                Dim checkCmd As New SqlCommand(checkQuery, Con)
                checkCmd.Parameters.AddWithValue("@MechanicID", mechanicID)
                checkCmd.Parameters.AddWithValue("@RepairOrderID", SelectedRepairOrderID)

                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("That mechanic is already assigned to another active repair order.")
                    Return
                End If

            End If

            Dim query As String =
                "UPDATE RepairOrders SET MechanicID = @MechanicID, DateOpened = @DateOpened, " &
                "ProblemDescription = @ProblemDescription, Status = @Status " &
                "WHERE RepairOrderID = @RepairOrderID"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@MechanicID", mechanicID)
            cmd.Parameters.AddWithValue("@DateOpened", GetSelectedDateTime(ViewROViewAppointmentDateTime, ViewROcbAppointmentTime))
            cmd.Parameters.AddWithValue("@ProblemDescription", ReasonForVisitViewRO.Text.Trim())
            cmd.Parameters.AddWithValue("@Status", newStatus)
            cmd.Parameters.AddWithValue("@RepairOrderID", SelectedRepairOrderID)

            cmd.ExecuteNonQuery()

            ' FREE THE PREVIOUS MECHANIC IF THE ASSIGNMENT CHANGED OR THE ORDER CLOSED
            If OriginalMechanicID <> mechanicID OrElse mechanicShouldBeActive = False Then

                Dim freeOldMechanicQuery As String =
                    "UPDATE Mechanics SET IsActive = 0 WHERE MechanicID = @MechanicID " &
                    "AND NOT EXISTS (SELECT 1 FROM RepairOrders WHERE RepairOrders.MechanicID = @MechanicID " &
                    "AND RepairOrders.Status NOT IN ('Completed', 'Cancelled'))"

                Dim freeCmd As New SqlCommand(freeOldMechanicQuery, Con)
                freeCmd.Parameters.AddWithValue("@MechanicID", OriginalMechanicID)
                freeCmd.ExecuteNonQuery()

            End If

            ' MARK THE CURRENT MECHANIC BUSY ONLY WHILE THE ORDER IS ACTIVE
            Dim activeValue As Integer = If(mechanicShouldBeActive, 1, 0)

            Dim mechanicCmd As New SqlCommand("UPDATE Mechanics SET IsActive = @IsActive WHERE MechanicID = @MechanicID", Con)
            mechanicCmd.Parameters.AddWithValue("@IsActive", activeValue)
            mechanicCmd.Parameters.AddWithValue("@MechanicID", mechanicID)
            mechanicCmd.ExecuteNonQuery()

            ' UPDATE THE ORIGINAL APPOINTMENT WHEN THE REPAIR ORDER IS CLOSED
            Dim appointmentStatus As String = ""

            If newStatus = "Completed" Then
                appointmentStatus = "Completed"
            ElseIf newStatus = "Cancelled" Then
                appointmentStatus = "Cancelled"
            End If

            If appointmentStatus <> "" Then

                Dim appointmentQuery As String =
                    "UPDATE Appointments SET Status = @Status " &
                    "WHERE AppointmentID = (SELECT AppointmentID FROM RepairOrders WHERE RepairOrderID = @RepairOrderID) " &
                    "AND AppointmentID IS NOT NULL"

                Dim appointmentCmd As New SqlCommand(appointmentQuery, Con)
                appointmentCmd.Parameters.AddWithValue("@Status", appointmentStatus)
                appointmentCmd.Parameters.AddWithValue("@RepairOrderID", SelectedRepairOrderID)
                appointmentCmd.ExecuteNonQuery()

            End If

            MessageBox.Show("Repair order updated successfully!")

            If mechanicShouldBeActive = False Then
                ClearViewRepairOrder()
                txtRepairOrderSearchViewRO.Clear()
            Else
                OriginalMechanicID = mechanicID
                LoadAvailableMechanics(vbViewRoMechanic, OriginalMechanicID)
                SetRepairOrderEditMode(False)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    Private Sub ClearViewRepairOrder()

        SelectedRepairOrderID = 0
        OriginalMechanicID = 0

        txtFullnameViewRO.Clear()
        txtPhoneNumberViewRO.Clear()
        txtVehicleMakeViewRO.Clear()
        txtVehicleModelViewRO.Clear()
        txtVehicleYearViewRO.Clear()
        txtVehiclePlateNumberViewRO.Clear()

        ReasonForVisitViewRO.Clear()
        txtRepairOrderSearchViewRO.Clear()
        txtViewROSearchForService.Clear()

        RepairOrderSearchListViewRO.DataSource = Nothing
        ViewROServiceSearchList.DataSource = Nothing

        RepairOrderSearchListViewRO.Visible = False
        ViewROServiceSearchList.Visible = False

        SetRepairOrderEditMode(False)
        btnEditRepairOrderViewRO.Visible = Not chkViewOldRO.Checked

    End Sub

End Class