Imports System.Data.SqlClient

Public Class FrmCustomers

    Private SelectedCustomerID As Integer = 0
    Public StartPanel As String = ""

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub FrmCustomers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AddCustomerPanel.Hide()
        ViewCustomersPanel.Hide()
        EditCustomerPanel.Hide()

        CustomerSearchList.Visible = False

        AddCustomerPanel.Visible = (StartPanel = "AddCustomer")
    End Sub
    Private Sub btnSaveNewCus_Click(sender As Object, e As EventArgs) Handles btnSaveNewCus.Click

        If txtAddCusFullName.Text = "" Or txtAddCusPhoneNumber.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "INSERT INTO Customers (FullName, Phone) VALUES (@FullName, @Phone)"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@FullName", txtAddCusFullName.Text)
            cmd.Parameters.AddWithValue("@Phone", txtAddCusPhoneNumber.Text)

            cmd.ExecuteNonQuery()

            Con.Close()

            MessageBox.Show("Customer added successfully!")

            txtAddCusFullName.Clear()
            txtAddCusPhoneNumber.Clear()

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub
    Private Sub CustomerSearchList_DoubleClick(sender As Object, e As EventArgs) Handles CustomerSearchList.DoubleClick

        If CustomerSearchList.SelectedIndex = -1 Then
            Return
        End If

        txtCustomerSearch.Text = CustomerSearchList.SelectedItem.ToString()

        Con.Open()

        Dim query As String = "SELECT TOP 1 CustomerID, FullName, Phone FROM Customers WHERE FullName = @FullName ORDER BY CustomerID"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@FullName", txtCustomerSearch.Text)

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        If reader.Read() Then
            SelectedCustomerID = Convert.ToInt32(reader("CustomerID"))
            txtFullname.Text = reader("FullName").ToString()
            txtPhoneNumber.Text = reader("Phone").ToString()
        End If

        reader.Close()
        Con.Close()

        CustomerSearchList.Visible = False

    End Sub
    Private Sub txtCustomerSearch_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerSearch.TextChanged

        CustomerSearchList.Items.Clear()
        SelectedCustomerID = 0

        If txtCustomerSearch.Text = "" Then
            CustomerSearchList.Visible = False
            Return
        End If

        Con.Open()

        Dim query As String = "SELECT FullName FROM Customers WHERE FullName LIKE @Search ORDER BY FullName"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@Search", txtCustomerSearch.Text & "%")

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            CustomerSearchList.Items.Add(reader("FullName").ToString())
        End While

        reader.Close()
        Con.Close()

        CustomerSearchList.Visible = CustomerSearchList.Items.Count > 0

    End Sub

    Private Sub txtCustomerSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCustomerSearch.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True

            Con.Open()

            Dim query As String = "SELECT TOP 1 CustomerID, FullName, Phone FROM Customers WHERE FullName = @FullName ORDER BY CustomerID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@FullName", txtCustomerSearch.Text)

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                SelectedCustomerID = Convert.ToInt32(reader("CustomerID"))
                txtFullname.Text = reader("FullName").ToString()
                txtPhoneNumber.Text = reader("Phone").ToString()
            Else
                MessageBox.Show("Customer not found.")
            End If

            reader.Close()
            Con.Close()

            CustomerSearchList.Visible = False

        End If

    End Sub

    Private Sub btnEditCustomer_Click(sender As Object, e As EventArgs) Handles btnEditCustomer.Click

        If SelectedCustomerID = -1 Then
            MessageBox.Show("Please search for a customer first.")
            Return
        End If

        txtEditFullname.Text = txtFullname.Text
        txtEditPhoneNumber.Text = txtPhoneNumber.Text

        ViewCustomersPanel.Visible = False
        EditCustomerPanel.Visible = True

    End Sub

    Private Sub btnEditSave_Click(sender As Object, e As EventArgs) Handles btnEditSave.Click

        If txtEditFullname.Text = "" Or txtEditPhoneNumber.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "UPDATE Customers SET FullName = @FullName, Phone = @Phone WHERE CustomerID = @CustomerID"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@FullName", txtEditFullname.Text)
            cmd.Parameters.AddWithValue("@Phone", txtEditPhoneNumber.Text)
            cmd.Parameters.AddWithValue("@CustomerID", SelectedCustomerID)

            cmd.ExecuteNonQuery()

            Con.Close()

            txtFullname.Text = txtEditFullname.Text
            txtPhoneNumber.Text = txtEditPhoneNumber.Text

            MessageBox.Show("Customer updated successfully!")

            EditCustomerPanel.Visible = False
            ViewCustomersPanel.Visible = True

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnViewCustomers_Click_1(sender As Object, e As EventArgs) Handles btnViewCustomers.Click
        If ViewCustomersPanel.Visible = False Then
            ViewCustomersPanel.Show()
        Else
            ViewCustomersPanel.Hide()
        End If

        If AddCustomerPanel.Visible = True Then
            AddCustomerPanel.Hide()
        End If
    End Sub

    Private Sub btnAddNewCustomer_Click_1(sender As Object, e As EventArgs) Handles btnAddNewCustomer.Click
        If AddCustomerPanel.Visible = False Then
            AddCustomerPanel.Show()
        Else
            AddCustomerPanel.Hide()
        End If

        If ViewCustomersPanel.Visible = True Then
            ViewCustomersPanel.Hide()
        End If
    End Sub
End Class