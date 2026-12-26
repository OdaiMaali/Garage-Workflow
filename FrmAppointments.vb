Imports System.Data.SqlClient
Imports Guna.UI2.WinForms

Public Class FrmAppointments

    Private SelectedVehicleID As Integer = 0
    Private SelectedAppointmentID As Integer = 0
    Public StartPanel As String = ""

    Private Sub PopulateTimeComboBox(cb As Guna2ComboBox, selectedDate As DateTime)
        Dim previousSelection As String = If(cb.SelectedItem IsNot Nothing, cb.SelectedItem.ToString(), "")
        cb.Items.Clear()

        Dim dayBase As DateTime = selectedDate.Date
        Dim startTime As DateTime = dayBase.AddHours(8)
        Dim endTime As DateTime = dayBase.AddHours(24)

        While startTime <= endTime
            If selectedDate.Date > DateTime.Today OrElse startTime > DateTime.Now Then
                cb.Items.Add(startTime.ToString("hh:mm tt"))
            End If
            startTime = startTime.AddMinutes(30)
        End While

        cb.DropDownStyle = ComboBoxStyle.DropDownList

        If cb.Items.Contains(previousSelection) Then
            cb.SelectedItem = previousSelection
        ElseIf cb.Items.Count > 0 Then
            cb.SelectedIndex = 0
        End If
    End Sub

    Private Function CombineDateAndTime(datePart As DateTime, timeString As String) As DateTime
        Dim parsedTime As DateTime = DateTime.ParseExact(timeString, "hh:mm tt", Globalization.CultureInfo.InvariantCulture)
        Return New DateTime(datePart.Year, datePart.Month, datePart.Day, parsedTime.Hour, parsedTime.Minute, 0)
    End Function

    Private Sub dtpNewAppointmentDateTime_ValueChanged(sender As Object, e As EventArgs) Handles dtpNewAppointmentDateTime.ValueChanged
        PopulateTimeComboBox(cbNewAppointmentTime, dtpNewAppointmentDateTime.Value)
    End Sub

    Private Sub ViewAppointmentDateTime_ValueChanged(sender As Object, e As EventArgs) Handles ViewAppointmentDateTime.ValueChanged
        PopulateTimeComboBox(cbAppointmentTime, ViewAppointmentDateTime.Value)
    End Sub

    Private Sub FrmAppointments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CustomerVehicleSearchList.Visible = False
        ServiceSearchList.Visible = False
        ViewAppointmentCustomerVehicleSearchList.Visible = False
        ViewAppointmentServiceSearchList.Visible = False

        AddAppointmentPanel.Hide()
        ViewAppointmentsPanel.Hide()

        cbViewAppointmentStatus.Items.Clear()
        cbViewAppointmentStatus.Items.Add("Scheduled")
        cbViewAppointmentStatus.Items.Add("Completed")
        cbViewAppointmentStatus.Items.Add("Cancelled")
        cbViewAppointmentStatus.DropDownStyle = ComboBoxStyle.DropDownList

        txtAddCusFullName.ReadOnly = True
        txtVehiclePlateNumber.ReadOnly = True
        txtVehicleMake.ReadOnly = True
        txtVehicleModel.ReadOnly = True
        txtVehicleYear.ReadOnly = True

        dtpNewAppointmentDateTime.Format = DateTimePickerFormat.Short
        dtpNewAppointmentDateTime.MinDate = DateTime.Today
        dtpNewAppointmentDateTime.Value = DateTime.Today

        ViewAppointmentDateTime.Format = DateTimePickerFormat.Short
        ViewAppointmentDateTime.MinDate = DateTime.Today

        PopulateTimeComboBox(cbNewAppointmentTime, dtpNewAppointmentDateTime.Value)
        PopulateTimeComboBox(cbAppointmentTime, ViewAppointmentDateTime.Value)

        AddAppointmentPanel.Visible = (StartPanel = "AddAppointment")
    End Sub

    Private Sub LoadServicesList(searchBox As Guna2TextBox, resultList As ListBox)
        resultList.Items.Clear()
        Dim searchText As String = searchBox.Text.Trim()

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String = "SELECT ServiceName FROM Services WHERE ServiceName LIKE @Search ORDER BY ServiceName"
            Dim cmd As New SqlCommand(query, Con)

            If searchText = "" OrElse searchText = "_" Then
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = "%"
            Else
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = "%" & searchText.Replace("_", "[_]") & "%"
            End If

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    resultList.Items.Add(reader("ServiceName").ToString())
                End While
            End Using

            resultList.Visible = resultList.Items.Count > 0
            If resultList.Visible Then
                resultList.BringToFront()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try
    End Sub

    Private Sub txtViewAppointmentSearchForService_TextChanged(sender As Object, e As EventArgs) Handles txtViewAppointmentSearchForService.TextChanged
        LoadServicesList(txtViewAppointmentSearchForService, ViewAppointmentServiceSearchList)
    End Sub

    Private Sub AddSelectedAppointmentService()
        If ViewAppointmentServiceSearchList.SelectedIndex = -1 Then
            Return
        End If

        Dim serviceName As String = ViewAppointmentServiceSearchList.SelectedItem.ToString()

        If RichTextBox1.Text <> "" Then
            RichTextBox1.AppendText(Environment.NewLine)
        End If

        RichTextBox1.AppendText(serviceName)

        txtViewAppointmentSearchForService.Clear()
        ViewAppointmentServiceSearchList.Visible = False
    End Sub

    Private Sub txtViewAppointmentSearchForService_KeyDown(sender As Object, e As KeyEventArgs) Handles txtViewAppointmentSearchForService.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If ViewAppointmentServiceSearchList.Items.Count > 0 Then
                ViewAppointmentServiceSearchList.SelectedIndex = 0
                AddSelectedAppointmentService()
            End If
        End If
    End Sub

    Private Sub ViewAppointmentServiceSearchList_DoubleClick(sender As Object, e As EventArgs) Handles ViewAppointmentServiceSearchList.DoubleClick
        AddSelectedAppointmentService()
    End Sub

    Private Sub btnSaveEditToAppointment_Click(sender As Object, e As EventArgs) Handles btnSaveEditToAppointment.Click
        If SelectedAppointmentID = 0 Then
            MessageBox.Show("Please select an appointment first.")
            Return
        End If

        If cbAppointmentTime.SelectedIndex = -1 Then
            MessageBox.Show("Please choose an appointment time.")
            Return
        End If

        If cbViewAppointmentStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please choose a status.")
            Return
        End If

        If String.IsNullOrWhiteSpace(RichTextBox1.Text) Then
            MessageBox.Show("Please enter a reason for the appointment.")
            Return
        End If

        Dim updatedDateTime As DateTime = CombineDateAndTime(ViewAppointmentDateTime.Value, cbAppointmentTime.Text)

        If updatedDateTime <= DateTime.Now Then
            MessageBox.Show("Please choose a future appointment date and time.")
            Return
        End If

        If RichTextBox1.Text.Length > 255 Then
            MessageBox.Show("The reason exceeds the maximum of 255 characters.")
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "UPDATE Appointments " &
                "SET AppointmentDate = @AppointmentDate, Reason = @Reason, Status = @Status " &
                "WHERE AppointmentID = @AppointmentID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.Add("@AppointmentDate", SqlDbType.DateTime).Value = updatedDateTime
            cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 255).Value = RichTextBox1.Text.Trim()
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = cbViewAppointmentStatus.Text
            cmd.Parameters.Add("@AppointmentID", SqlDbType.Int).Value = SelectedAppointmentID

            cmd.ExecuteNonQuery()

            MessageBox.Show("Appointment updated successfully!")

            txtViewAppointmentSearchForService.Clear()
            ViewAppointmentServiceSearchList.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try
    End Sub

    Private Sub btnCancelNoEdits_Click(sender As Object, e As EventArgs) Handles btnCancelNoEdits.Click
        Me.Close()
    End Sub

    Private Sub txtViewAppointmentCustomerSearchForVehicle_TextChanged(sender As Object, e As EventArgs) Handles txtViewAppointmentCustomerSearchForVehicle.TextChanged
        ViewAppointmentCustomerVehicleSearchList.Items.Clear()
        SelectedAppointmentID = 0

        Dim rawText As String = txtViewAppointmentCustomerSearchForVehicle.Text.Trim()
        If String.IsNullOrWhiteSpace(rawText) Then
            ViewAppointmentCustomerVehicleSearchList.Visible = False
            Return
        End If

        Dim customerSearch As String = rawText
        Dim vehicleSearch As String = ""
        Dim dateSearch As String = ""

        If rawText = "_" Then
            customerSearch = ""
            vehicleSearch = ""
            dateSearch = ""
        ElseIf rawText.Contains("+") Then
            Dim parts() As String = rawText.Split("+"c)
            customerSearch = parts(0).Trim()

            If parts.Length > 1 Then
                vehicleSearch = parts(1).Trim()
            End If

            If parts.Length > 2 Then
                dateSearch = parts(2).Trim()
            End If
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT c.FullName + ' + ' + v.Make + ' ' + v.Model + ' + ' + CONVERT(VARCHAR(10), a.AppointmentDate, 103) AS SearchResult " &
                "FROM Appointments a " &
                "INNER JOIN Vehicles v ON a.VehicleID = v.VehicleID " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE c.FullName LIKE @CustomerSearch " &
                "  AND (v.Make + ' ' + v.Model) LIKE @VehicleSearch " &
                "  AND CONVERT(VARCHAR(10), a.AppointmentDate, 103) LIKE @DateSearch " &
                "ORDER BY a.AppointmentDate"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.Add("@CustomerSearch", SqlDbType.NVarChar, 100).Value = customerSearch.Replace("_", "[_]") & "%"
            cmd.Parameters.Add("@VehicleSearch", SqlDbType.NVarChar, 100).Value = "%" & vehicleSearch.Replace("_", "[_]") & "%"
            cmd.Parameters.Add("@DateSearch", SqlDbType.VarChar, 20).Value = "%" & dateSearch.Replace("_", "[_]") & "%"

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    ViewAppointmentCustomerVehicleSearchList.Items.Add(reader("SearchResult").ToString())
                End While
            End Using

            ViewAppointmentCustomerVehicleSearchList.Visible = ViewAppointmentCustomerVehicleSearchList.Items.Count > 0
            If ViewAppointmentCustomerVehicleSearchList.Visible Then
                ViewAppointmentCustomerVehicleSearchList.BringToFront()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try
    End Sub

    Private Sub LoadSelectedAppointment()
        If ViewAppointmentCustomerVehicleSearchList.SelectedIndex = -1 Then
            Return
        End If

        Dim selectedResult As String = ViewAppointmentCustomerVehicleSearchList.SelectedItem.ToString()

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT TOP 1 a.AppointmentID, c.FullName, v.PlateNumber, v.Make, v.Model, v.Year, " &
                "       a.AppointmentDate, a.Reason, ISNULL(NULLIF(a.Status, ''), 'Scheduled') AS Status " &
                "FROM Appointments a " &
                "INNER JOIN Vehicles v ON a.VehicleID = v.VehicleID " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE c.FullName + ' + ' + v.Make + ' ' + v.Model + ' + ' + CONVERT(VARCHAR(10), a.AppointmentDate, 103) = @SearchResult " &
                "ORDER BY a.AppointmentID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.Add("@SearchResult", SqlDbType.NVarChar, 250).Value = selectedResult

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    SelectedAppointmentID = Convert.ToInt32(reader("AppointmentID"))

                    txtViewAppointmentFullName.Text = reader("FullName").ToString()
                    txtViewAppointmentPlateNumber.Text = reader("PlateNumber").ToString()
                    txtViewAppointmentMake.Text = reader("Make").ToString()
                    txtViewAppointmentModel.Text = reader("Model").ToString()
                    txtViewAppointmentYear.Text = reader("Year").ToString()

                    Dim apptDateTime As DateTime = Convert.ToDateTime(reader("AppointmentDate"))
                    Dim safeDate As DateTime = If(apptDateTime.Date < DateTime.Today, DateTime.Today, apptDateTime.Date)
                    ViewAppointmentDateTime.Value = safeDate
                    PopulateTimeComboBox(cbAppointmentTime, safeDate)

                    Dim formattedTime As String = apptDateTime.ToString("hh:mm tt")
                    If Not cbAppointmentTime.Items.Contains(formattedTime) Then
                        cbAppointmentTime.Items.Insert(0, formattedTime)
                    End If
                    cbAppointmentTime.SelectedItem = formattedTime

                    RichTextBox1.Text = reader("Reason").ToString()
                    cbViewAppointmentStatus.SelectedItem = reader("Status").ToString()
                Else
                    MessageBox.Show("Appointment not found.")
                End If
            End Using

            ViewAppointmentCustomerVehicleSearchList.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try
    End Sub

    Private Sub txtViewAppointmentCustomerSearchForVehicle_KeyDown(sender As Object, e As KeyEventArgs) Handles txtViewAppointmentCustomerSearchForVehicle.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If ViewAppointmentCustomerVehicleSearchList.Items.Count > 0 Then
                ViewAppointmentCustomerVehicleSearchList.SelectedIndex = 0
                LoadSelectedAppointment()
            End If
        End If
    End Sub

    Private Sub ViewAppointmentCustomerVehicleSearchList_DoubleClick(sender As Object, e As EventArgs) Handles ViewAppointmentCustomerVehicleSearchList.DoubleClick
        LoadSelectedAppointment()
    End Sub

    Private Sub txtCustomerSearchForVehicle_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerSearchForVehicle.TextChanged
        CustomerVehicleSearchList.Items.Clear()
        SelectedVehicleID = 0

        txtAddCusFullName.Clear()
        txtVehiclePlateNumber.Clear()
        txtVehicleMake.Clear()
        txtVehicleModel.Clear()
        txtVehicleYear.Clear()

        Dim rawText As String = txtCustomerSearchForVehicle.Text.Trim()
        If String.IsNullOrWhiteSpace(rawText) Then
            CustomerVehicleSearchList.Visible = False
            Return
        End If

        Dim customerSearch As String = rawText
        Dim vehicleSearch As String = ""

        If rawText = "_" Then
            customerSearch = ""
            vehicleSearch = ""
        ElseIf rawText.Contains("+") Then
            Dim parts() As String = rawText.Split("+"c)
            customerSearch = parts(0).Trim()

            If parts.Length > 1 Then
                vehicleSearch = parts(1).Trim()
            End If
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT c.FullName + ' + ' + v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS NVARCHAR(4)) AS SearchResult " &
                "FROM Vehicles v " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE c.FullName LIKE @CustomerSearch " &
                "  AND (v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS NVARCHAR(4))) LIKE @VehicleSearch " &
                "ORDER BY c.FullName, v.Make, v.Model"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.Add("@CustomerSearch", SqlDbType.NVarChar, 100).Value = customerSearch.Replace("_", "[_]") & "%"
            cmd.Parameters.Add("@VehicleSearch", SqlDbType.NVarChar, 100).Value = "%" & vehicleSearch.Replace("_", "[_]") & "%"

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    CustomerVehicleSearchList.Items.Add(reader("SearchResult").ToString())
                End While
            End Using

            CustomerVehicleSearchList.Visible = CustomerVehicleSearchList.Items.Count > 0
            If CustomerVehicleSearchList.Visible Then
                CustomerVehicleSearchList.BringToFront()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try
    End Sub

    Private Sub LoadSelectedVehicle()
        If CustomerVehicleSearchList.SelectedIndex = -1 Then
            Return
        End If

        Dim selectedResult As String = CustomerVehicleSearchList.SelectedItem.ToString()

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "SELECT TOP 1 v.VehicleID, c.FullName, v.PlateNumber, v.Make, v.Model, v.Year " &
                "FROM Vehicles v " &
                "INNER JOIN Customers c ON v.CustomerID = c.CustomerID " &
                "WHERE c.FullName + ' + ' + v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS NVARCHAR(4)) = @SearchResult " &
                "ORDER BY v.VehicleID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.Add("@SearchResult", SqlDbType.NVarChar, 250).Value = selectedResult

            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    SelectedVehicleID = Convert.ToInt32(reader("VehicleID"))
                    txtAddCusFullName.Text = reader("FullName").ToString()
                    txtVehiclePlateNumber.Text = reader("PlateNumber").ToString()
                    txtVehicleMake.Text = reader("Make").ToString()
                    txtVehicleModel.Text = reader("Model").ToString()
                    txtVehicleYear.Text = reader("Year").ToString()
                End If
            End Using

            CustomerVehicleSearchList.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try
    End Sub

    Private Sub txtCustomerSearchForVehicle_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerSearchForVehicle.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If CustomerVehicleSearchList.Items.Count > 0 Then
                CustomerVehicleSearchList.SelectedIndex = 0
                LoadSelectedVehicle()
            End If
        End If
    End Sub

    Private Sub CustomerVehicleSearchList_DoubleClick(sender As Object, e As EventArgs) Handles CustomerVehicleSearchList.DoubleClick
        LoadSelectedVehicle()
    End Sub

    Private Sub txtSearchForService_TextChanged(sender As Object, e As EventArgs) Handles txtSearchForService.TextChanged
        LoadServicesList(txtSearchForService, ServiceSearchList)
    End Sub

    Private Sub AddSelectedService()
        If ServiceSearchList.SelectedIndex = -1 Then
            Return
        End If

        Dim serviceName As String = ServiceSearchList.SelectedItem.ToString()

        If rtbReasonForService.Text <> "" Then
            rtbReasonForService.AppendText(Environment.NewLine)
        End If

        rtbReasonForService.AppendText(serviceName)

        txtSearchForService.Clear()
        ServiceSearchList.Visible = False
    End Sub

    Private Sub txtSearchForService_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearchForService.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            If ServiceSearchList.Items.Count > 0 Then
                ServiceSearchList.SelectedIndex = 0
                AddSelectedService()
            End If
        End If
    End Sub

    Private Sub ServiceSearchList_DoubleClick(sender As Object, e As EventArgs) Handles ServiceSearchList.DoubleClick
        AddSelectedService()
    End Sub

    Private Sub btnSaveNewCus_Click(sender As Object, e As EventArgs) Handles btnSaveNewCus.Click
        If SelectedVehicleID = 0 Then
            MessageBox.Show("Please select a vehicle.")
            Return
        End If

        If cbNewAppointmentTime.SelectedIndex = -1 Then
            MessageBox.Show("No remaining appointment times are available for today. Please select tomorrow or a later date.")
            Return
        End If

        If String.IsNullOrWhiteSpace(rtbReasonForService.Text) Then
            MessageBox.Show("Please add at least one service.")
            Return
        End If

        Dim finalDateTime As DateTime = CombineDateAndTime(dtpNewAppointmentDateTime.Value, cbNewAppointmentTime.Text)

        If finalDateTime <= DateTime.Now Then
            MessageBox.Show("Please choose a future appointment date and time.")
            Return
        End If

        If rtbReasonForService.Text.Length > 255 Then
            MessageBox.Show("The selected services exceed the allowed length of 255 characters.")
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "INSERT INTO Appointments (VehicleID, AppointmentDate, Reason, Status) " &
                "VALUES (@VehicleID, @AppointmentDate, @Reason, @Status)"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.Add("@VehicleID", SqlDbType.Int).Value = SelectedVehicleID
            cmd.Parameters.Add("@AppointmentDate", SqlDbType.DateTime).Value = finalDateTime
            cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 255).Value = rtbReasonForService.Text.Trim()
            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = "Scheduled"

            cmd.ExecuteNonQuery()

            MessageBox.Show("Appointment booked successfully!")

            txtCustomerSearchForVehicle.Clear()
            txtAddCusFullName.Clear()
            txtVehiclePlateNumber.Clear()
            txtVehicleMake.Clear()
            txtVehicleModel.Clear()
            txtVehicleYear.Clear()

            txtSearchForService.Clear()
            rtbReasonForService.Clear()

            SelectedVehicleID = 0

            CustomerVehicleSearchList.Visible = False
            ServiceSearchList.Visible = False
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnAddAppointment_Click(sender As Object, e As EventArgs) Handles btnAddAppointment.Click
        AddAppointmentPanel.Visible = Not AddAppointmentPanel.Visible

        If ViewAppointmentsPanel.Visible Then
            ViewAppointmentsPanel.Hide()
        End If
    End Sub

    Private Sub btnViewAppointments_Click(sender As Object, e As EventArgs) Handles btnViewAppointments.Click
        ViewAppointmentsPanel.Visible = Not ViewAppointmentsPanel.Visible

        If AddAppointmentPanel.Visible Then
            AddAppointmentPanel.Hide()
        End If
    End Sub

    Private Sub cbAppointmentTime_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbAppointmentTime.SelectedIndexChanged

    End Sub
End Class