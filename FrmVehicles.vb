Imports System.Data.SqlClient

Public Class FrmVehicles

    Private SelectedCustomerID As Integer = 0
    Private SelectedVehicleID As Integer = 0
    Public StartPanel As String = ""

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

    Private Sub FrmVehicles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddVehiclePanel.Hide()
        ViewVehiclesPanel.Hide()
        EditVehiclePanel.Hide()

        CustomerVehicleSearchList.Visible = False

        AddVehiclePanel.Visible = (StartPanel = "AddVehicle")
    End Sub

    Private Sub txtCustomerSearchForVehicle_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerSearchForVehicle.TextChanged

        CustomerVehicleSearchList.Items.Clear()
        SelectedCustomerID = 0
        txtAddCusFullName.Clear()

        If txtCustomerSearchForVehicle.Text = "" Then
            CustomerVehicleSearchList.Visible = False
            Return
        End If

        Con.Open()

        Dim query As String = "SELECT FullName FROM Customers WHERE FullName LIKE @Search ORDER BY FullName"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@Search", txtCustomerSearchForVehicle.Text & "%")

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            CustomerVehicleSearchList.Items.Add(reader("FullName").ToString())
        End While

        reader.Close()
        Con.Close()

        CustomerVehicleSearchList.Visible = CustomerVehicleSearchList.Items.Count > 0

    End Sub

    Private Sub LoadSelectedCustomer()

        Con.Open()

        Dim query As String = "SELECT TOP 1 CustomerID, FullName FROM Customers WHERE FullName = @FullName ORDER BY CustomerID"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@FullName", txtCustomerSearchForVehicle.Text)

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        If reader.Read() Then
            SelectedCustomerID = Convert.ToInt32(reader("CustomerID"))
            txtAddCusFullName.Text = reader("FullName").ToString()
        Else
            MessageBox.Show("Customer not found.")
        End If

        reader.Close()
        Con.Close()

        CustomerVehicleSearchList.Visible = False

    End Sub

    Private Sub txtCustomerSearchForVehicle_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerSearchForVehicle.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            LoadSelectedCustomer()
        End If

    End Sub

    Private Sub CustomerVehicleSearchList_DoubleClick(sender As Object, e As EventArgs) Handles CustomerVehicleSearchList.DoubleClick

        If CustomerVehicleSearchList.SelectedIndex = -1 Then
            Return
        End If

        txtCustomerSearchForVehicle.Text = CustomerVehicleSearchList.SelectedItem.ToString()

        LoadSelectedCustomer()

    End Sub

    Private Sub btnSaveNewCus_Click(sender As Object, e As EventArgs) Handles btnSaveNewCus.Click

        If SelectedCustomerID = 0 Then
            MessageBox.Show("Please select a customer first.")
            Return
        End If

        If txtVehiclePlateNumber.Text = "" Or txtVehicleMake.Text = "" Or txtVehicleModel.Text = "" Or txtVehicleYear.Text = "" Then
            MessageBox.Show("Please fill in all required vehicle fields.")
            Return
        End If

        Dim vehicleYear As Integer

        If Not Integer.TryParse(txtVehicleYear.Text, vehicleYear) Then
            MessageBox.Show("Please enter a valid vehicle year.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "INSERT INTO Vehicles (CustomerID, PlateNumber, Make, Model, Year, Color) VALUES (@CustomerID, @PlateNumber, @Make, @Model, @Year, @Color)"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@CustomerID", SelectedCustomerID)
            cmd.Parameters.AddWithValue("@PlateNumber", txtVehiclePlateNumber.Text)
            cmd.Parameters.AddWithValue("@Make", txtVehicleMake.Text)
            cmd.Parameters.AddWithValue("@Model", txtVehicleModel.Text)
            cmd.Parameters.AddWithValue("@Year", vehicleYear)
            cmd.Parameters.AddWithValue("@Color", txtVehicleColor.Text)

            cmd.ExecuteNonQuery()

            Con.Close()

            MessageBox.Show("Vehicle added successfully!")

            txtCustomerSearchForVehicle.Clear()
            txtAddCusFullName.Clear()
            txtVehiclePlateNumber.Clear()
            txtVehicleMake.Clear()
            txtVehicleModel.Clear()
            txtVehicleYear.Clear()
            txtVehicleColor.Clear()

            SelectedCustomerID = 0
            CustomerVehicleSearchList.Items.Clear()
            CustomerVehicleSearchList.Visible = False

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnAddNewVehicle_Click(sender As Object, e As EventArgs) Handles btnAddNewVehicle.Click
        If AddVehiclePanel.Visible = False Then
            AddVehiclePanel.Show()
        Else
            AddVehiclePanel.Hide()
        End If

        If ViewVehiclesPanel.Visible = True Then
            ViewVehiclesPanel.Hide()
        End If
    End Sub

    Private Sub btnViewVehicles_Click(sender As Object, e As EventArgs) Handles btnViewVehicles.Click
        If ViewVehiclesPanel.Visible = False Then
            ViewVehiclesPanel.Show()
        Else
            ViewVehiclesPanel.Hide()
        End If

        If AddVehiclePanel.Visible = True Then
            AddVehiclePanel.Hide()
        End If
    End Sub

    Private Sub txtCustomerAndVehicleSearch_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerAndVehicleSearch.TextChanged

        VehicleSearchList.Items.Clear()
        SelectedVehicleID = 0

        If txtCustomerAndVehicleSearch.Text = "" Then
            VehicleSearchList.Visible = False
            Return
        End If

        Dim customerSearch As String = txtCustomerAndVehicleSearch.Text
        Dim vehicleSearch As String = ""

        If txtCustomerAndVehicleSearch.Text.Contains("+") Then
            Dim parts() As String = txtCustomerAndVehicleSearch.Text.Split("+"c)

            customerSearch = parts(0).Trim()

            If parts.Length > 1 Then
                vehicleSearch = parts(1).Trim()
            End If
        End If

        Con.Open()

        Dim query As String = "SELECT v.VehicleID, c.FullName + ' + ' + v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS NVARCHAR(4)) AS SearchResult FROM Vehicles v INNER JOIN Customers c ON v.CustomerID = c.CustomerID WHERE c.FullName LIKE @CustomerSearch AND (v.Make + ' ' + v.Model LIKE @VehicleSearch) ORDER BY c.FullName, v.Make, v.Model"

        Dim cmd As New SqlCommand(query, Con)

        cmd.Parameters.AddWithValue("@CustomerSearch", customerSearch & "%")
        cmd.Parameters.AddWithValue("@VehicleSearch", "%" & vehicleSearch & "%")

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            VehicleSearchList.Items.Add(reader("SearchResult").ToString())
        End While

        reader.Close()
        Con.Close()

        VehicleSearchList.Visible = VehicleSearchList.Items.Count > 0

    End Sub

    Private Sub LoadSelectedVehicle()

        If VehicleSearchList.SelectedIndex = -1 Then
            Return
        End If

        Dim selectedResult As String = VehicleSearchList.SelectedItem.ToString()

        Con.Open()

        Dim query As String = "SELECT TOP 1 v.VehicleID, c.FullName, v.PlateNumber, v.Make, v.Model, v.Year, v.Color FROM Vehicles v INNER JOIN Customers c ON v.CustomerID = c.CustomerID WHERE c.FullName + ' + ' + v.Make + ' ' + v.Model + ' ' + CAST(v.Year AS NVARCHAR(4)) = @SearchResult ORDER BY v.VehicleID"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@SearchResult", selectedResult)

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        If reader.Read() Then

            SelectedVehicleID = Convert.ToInt32(reader("VehicleID"))

            txtViewVehicleOwnerFullName.Text = reader("FullName").ToString()
            txtViewVehiclePlateNumber.Text = reader("PlateNumber").ToString()
            txtViewVehicleMake.Text = reader("Make").ToString()
            txtViewVehicleModel.Text = reader("Model").ToString()
            txtViewVehicleYear.Text = reader("Year").ToString()
            txtViewVehicleColor.Text = reader("Color").ToString()

        End If

        reader.Close()
        Con.Close()

        VehicleSearchList.Visible = False

    End Sub

    Private Sub txtCustomerAndVehicleSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerAndVehicleSearch.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True

            If VehicleSearchList.Items.Count > 0 Then
                VehicleSearchList.SelectedIndex = 0
                LoadSelectedVehicle()
            End If

        End If

    End Sub

    Private Sub VehicleSearchList_DoubleClick(sender As Object, e As EventArgs) Handles VehicleSearchList.DoubleClick

        LoadSelectedVehicle()

    End Sub

    Private Sub btnEditVehicle_Click(sender As Object, e As EventArgs) Handles btnEditVehicle.Click

        If SelectedVehicleID = 0 Then
            MessageBox.Show("Please select a vehicle first.")
            Return
        End If

        txtEditOwnerFullName.Text = txtViewVehicleOwnerFullName.Text
        txtEditVehiclePlateNumber.Text = txtViewVehiclePlateNumber.Text
        txtEditVehicleMake.Text = txtViewVehicleMake.Text
        txtEditVehicleModel.Text = txtViewVehicleModel.Text
        txtEditVehicleYear.Text = txtViewVehicleYear.Text
        txtEditVehicleColor.Text = txtViewVehicleColor.Text

        ViewVehiclesPanel.Visible = False
        EditVehiclePanel.Visible = True

    End Sub

    Private Sub btnEditSave_Click(sender As Object, e As EventArgs) Handles btnEditSave.Click

        If txtEditVehiclePlateNumber.Text = "" Or txtEditVehicleMake.Text = "" Or txtEditVehicleModel.Text = "" Or txtEditVehicleYear.Text = "" Then
            MessageBox.Show("Please fill in all required fields.")
            Return
        End If

        Dim vehicleYear As Integer

        If Not Integer.TryParse(txtEditVehicleYear.Text, vehicleYear) Then
            MessageBox.Show("Please enter a valid vehicle year.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "UPDATE Vehicles SET PlateNumber = @PlateNumber, Make = @Make, Model = @Model, Year = @Year, Color = @Color WHERE VehicleID = @VehicleID"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@PlateNumber", txtEditVehiclePlateNumber.Text)
            cmd.Parameters.AddWithValue("@Make", txtEditVehicleMake.Text)
            cmd.Parameters.AddWithValue("@Model", txtEditVehicleModel.Text)
            cmd.Parameters.AddWithValue("@Year", vehicleYear)
            cmd.Parameters.AddWithValue("@Color", txtEditVehicleColor.Text)
            cmd.Parameters.AddWithValue("@VehicleID", SelectedVehicleID)

            cmd.ExecuteNonQuery()

            Con.Close()

            txtViewVehiclePlateNumber.Text = txtEditVehiclePlateNumber.Text
            txtViewVehicleMake.Text = txtEditVehicleMake.Text
            txtViewVehicleModel.Text = txtEditVehicleModel.Text
            txtViewVehicleYear.Text = txtEditVehicleYear.Text
            txtViewVehicleColor.Text = txtEditVehicleColor.Text

            MessageBox.Show("Vehicle updated successfully!")

            EditVehiclePanel.Visible = False
            ViewVehiclesPanel.Visible = True

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

End Class