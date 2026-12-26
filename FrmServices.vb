Imports System.Data.SqlClient

Public Class FrmServices
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private SelectedServiceID As Integer = 0

    Private Sub FrmServices_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ViewServicesPanel.Hide()
        AddServicePanel.Hide()
        EditServicePanel.Hide()

        ServiceSearchList.Visible = False

    End Sub

    Private Sub btnViewServices_Click(sender As Object, e As EventArgs) Handles btnViewServices.Click

        If ViewServicesPanel.Visible = False Then
            ViewServicesPanel.Show()
            AddServicePanel.Hide()
            EditServicePanel.Hide()
        Else
            ViewServicesPanel.Hide()
        End If

    End Sub

    Private Sub btnAddNewService_Click(sender As Object, e As EventArgs) Handles btnAddNewService.Click

        If AddServicePanel.Visible = False Then
            AddServicePanel.Show()
            ViewServicesPanel.Hide()
            EditServicePanel.Hide()
        Else
            AddServicePanel.Hide()
        End If

    End Sub

    Private Sub txtServiceSearch_TextChanged(sender As Object, e As EventArgs) Handles txtServiceSearch.TextChanged

        ServiceSearchList.Items.Clear()
        SelectedServiceID = 0

        If txtServiceSearch.Text.Trim() = "" Then
            ServiceSearchList.Visible = False
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT ServiceName FROM Services WHERE ServiceName LIKE @Search ORDER BY ServiceName"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", txtServiceSearch.Text.Trim() & "%")

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                ServiceSearchList.Items.Add(reader("ServiceName").ToString())
            End While

            reader.Close()
            Con.Close()

            ServiceSearchList.Visible = ServiceSearchList.Items.Count > 0

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub LoadSelectedService()

        If ServiceSearchList.SelectedIndex = -1 Then
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT TOP 1 ServiceID, ServiceName, Description, Price FROM Services WHERE ServiceName = @ServiceName ORDER BY ServiceID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@ServiceName", ServiceSearchList.SelectedItem.ToString())

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                SelectedServiceID = Convert.ToInt32(reader("ServiceID"))

                txtViewServiceName.Text = reader("ServiceName").ToString()
                txtViewServicePrice.Text = Convert.ToDecimal(reader("Price")).ToString("0.00")

                If IsDBNull(reader("Description")) Then
                    rtbViewServiceDesc.Clear()
                Else
                    rtbViewServiceDesc.Text = reader("Description").ToString()
                End If

            Else
                MessageBox.Show("Service not found.")
            End If

            reader.Close()
            Con.Close()

            ServiceSearchList.Visible = False

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub txtServiceSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtServiceSearch.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True

            If ServiceSearchList.Items.Count > 0 Then
                ServiceSearchList.SelectedIndex = 0
                LoadSelectedService()
            End If

        End If

    End Sub

    Private Sub ServiceSearchList_DoubleClick(sender As Object, e As EventArgs) Handles ServiceSearchList.DoubleClick

        LoadSelectedService()

    End Sub

    Private Sub btnEditService_Click(sender As Object, e As EventArgs) Handles btnEditService.Click

        If SelectedServiceID = 0 Then
            MessageBox.Show("Please search for a service first.")
            Return
        End If

        txtEditServiceName.Text = txtViewServiceName.Text
        txtEditServicePrice.Text = txtViewServicePrice.Text
        rtbEditServiceDesc.Text = rtbViewServiceDesc.Text

        ViewServicesPanel.Hide()
        AddServicePanel.Hide()
        EditServicePanel.Show()

    End Sub

    Private Sub btnEditSave_Click(sender As Object, e As EventArgs) Handles btnEditSave.Click

        If txtEditServiceName.Text.Trim() = "" Or txtEditServicePrice.Text.Trim() = "" Then
            MessageBox.Show("Please enter the service name and price.")
            Return
        End If

        Dim servicePrice As Decimal

        If Not Decimal.TryParse(txtEditServicePrice.Text, servicePrice) Then
            MessageBox.Show("Please enter a valid service price.")
            Return
        End If

        If servicePrice < 0 Or servicePrice > 99999999.99D Then
            MessageBox.Show("Please enter a valid service price.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "UPDATE Services SET ServiceName = @ServiceName, Description = @Description, Price = @Price WHERE ServiceID = @ServiceID"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@ServiceName", txtEditServiceName.Text.Trim())
            cmd.Parameters.AddWithValue("@Description", rtbEditServiceDesc.Text)
            cmd.Parameters.AddWithValue("@Price", servicePrice)
            cmd.Parameters.AddWithValue("@ServiceID", SelectedServiceID)

            cmd.ExecuteNonQuery()

            Con.Close()

            txtViewServiceName.Text = txtEditServiceName.Text.Trim()
            txtViewServicePrice.Text = servicePrice.ToString("0.00")
            rtbViewServiceDesc.Text = rtbEditServiceDesc.Text

            MessageBox.Show("Service updated successfully!")

            EditServicePanel.Hide()
            ViewServicesPanel.Show()

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnSaveNewService_Click(sender As Object, e As EventArgs) Handles btnSaveNewService.Click

        If txtNewServiceName.Text.Trim() = "" Or txtNewServicePrice.Text.Trim() = "" Then
            MessageBox.Show("Please enter the service name and price.")
            Return
        End If

        Dim servicePrice As Decimal

        If Not Decimal.TryParse(txtNewServicePrice.Text, servicePrice) Then
            MessageBox.Show("Please enter a valid service price.")
            Return
        End If

        If servicePrice < 0 Or servicePrice > 99999999.99D Then
            MessageBox.Show("Please enter a valid service price.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "INSERT INTO Services (ServiceName, Description, Price) VALUES (@ServiceName, @Description, @Price)"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@ServiceName", txtNewServiceName.Text.Trim())
            cmd.Parameters.AddWithValue("@Description", rtbNewServiceDesc.Text)
            cmd.Parameters.AddWithValue("@Price", servicePrice)

            cmd.ExecuteNonQuery()

            Con.Close()

            MessageBox.Show("Service added successfully!")

            txtNewServiceName.Clear()
            txtNewServicePrice.Clear()
            rtbNewServiceDesc.Clear()

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

End Class