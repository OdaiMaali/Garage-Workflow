Imports System.Data.SqlClient

Public Class FrmMechanics
    Private SelectedMechanicID As Integer = 0

    Private Sub FrmMechanics_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ViewMechanicPanel.Hide()
        AddMechanicPanel.Hide()
        EditMechanicPanel.Hide()

        MechanicSearchList.Visible = False

    End Sub

    Private Sub btnViewMechanics_Click(sender As Object, e As EventArgs) Handles btnViewMechanics.Click

        If ViewMechanicPanel.Visible = False Then
            ViewMechanicPanel.Show()
            AddMechanicPanel.Hide()
            EditMechanicPanel.Hide()
        Else
            ViewMechanicPanel.Hide()
        End If

    End Sub

    Private Sub btnAddNewMechanic_Click(sender As Object, e As EventArgs) Handles btnAddNewMechanic.Click

        If AddMechanicPanel.Visible = False Then
            AddMechanicPanel.Show()
            ViewMechanicPanel.Hide()
            EditMechanicPanel.Hide()
        Else
            AddMechanicPanel.Hide()
        End If

    End Sub

    Private Sub txtMechanicSearch_TextChanged(sender As Object, e As EventArgs) Handles txtMechanicSearch.TextChanged

        MechanicSearchList.Items.Clear()
        SelectedMechanicID = 0

        If txtMechanicSearch.Text.Trim() = "" Then
            MechanicSearchList.Visible = False
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT FullName + ' + ' + Phone AS SearchResult FROM Mechanics WHERE FullName LIKE @Search OR Phone LIKE @Search ORDER BY FullName"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Search", "%" & txtMechanicSearch.Text.Trim() & "%")

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            While reader.Read()
                MechanicSearchList.Items.Add(reader("SearchResult").ToString())
            End While

            reader.Close()
            Con.Close()

            MechanicSearchList.Visible = MechanicSearchList.Items.Count > 0

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub LoadSelectedMechanic()

        If MechanicSearchList.SelectedIndex = -1 Then
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT TOP 1 MechanicID, FullName, Phone FROM Mechanics WHERE FullName + ' + ' + Phone = @SearchResult ORDER BY MechanicID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@SearchResult", MechanicSearchList.SelectedItem.ToString())

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                SelectedMechanicID = Convert.ToInt32(reader("MechanicID"))

                txtFullname.Text = reader("FullName").ToString()
                txtPhoneNumber.Text = reader("Phone").ToString()

            Else
                MessageBox.Show("Mechanic not found.")
            End If

            reader.Close()
            Con.Close()

            MechanicSearchList.Visible = False

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub txtMechanicSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMechanicSearch.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True

            If MechanicSearchList.Items.Count > 0 Then
                MechanicSearchList.SelectedIndex = 0
                LoadSelectedMechanic()
            End If

        End If

    End Sub

    Private Sub MechanicSearchList_DoubleClick(sender As Object, e As EventArgs) Handles MechanicSearchList.DoubleClick

        LoadSelectedMechanic()

    End Sub

    Private Sub btnEditMechanic_Click(sender As Object, e As EventArgs) Handles btnEditMechanic.Click

        If SelectedMechanicID = 0 Then
            MessageBox.Show("Please search for a mechanic first.")
            Return
        End If

        txtEditFullname.Text = txtFullname.Text
        txtEditPhoneNumber.Text = txtPhoneNumber.Text

        ViewMechanicPanel.Hide()
        AddMechanicPanel.Hide()
        EditMechanicPanel.Show()

    End Sub

    Private Sub btnEditSave_Click(sender As Object, e As EventArgs) Handles btnEditSave.Click

        If SelectedMechanicID = 0 Then
            MessageBox.Show("Please select a mechanic first.")
            Return
        End If

        If txtEditFullname.Text.Trim() = "" Or txtEditPhoneNumber.Text.Trim() = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "UPDATE Mechanics SET FullName = @FullName, Phone = @Phone WHERE MechanicID = @MechanicID"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@FullName", txtEditFullname.Text.Trim())
            cmd.Parameters.AddWithValue("@Phone", txtEditPhoneNumber.Text.Trim())
            cmd.Parameters.AddWithValue("@MechanicID", SelectedMechanicID)

            cmd.ExecuteNonQuery()

            Con.Close()

            txtFullname.Text = txtEditFullname.Text.Trim()
            txtPhoneNumber.Text = txtEditPhoneNumber.Text.Trim()

            MessageBox.Show("Mechanic updated successfully!")

            EditMechanicPanel.Hide()
            ViewMechanicPanel.Show()

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnSaveNew_Click(sender As Object, e As EventArgs) Handles btnSaveNew.Click

        If txtAddFullName.Text.Trim() = "" Or txtAddPhoneNumber.Text.Trim() = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "INSERT INTO Mechanics (FullName, Phone, IsActive) VALUES (@FullName, @Phone, 0)"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@FullName", txtAddFullName.Text.Trim())
            cmd.Parameters.AddWithValue("@Phone", txtAddPhoneNumber.Text.Trim())

            cmd.ExecuteNonQuery()

            Con.Close()

            MessageBox.Show("Mechanic added successfully!")

            txtAddFullName.Clear()
            txtAddPhoneNumber.Clear()

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnDeleteMechanic_Click(sender As Object, e As EventArgs) Handles btnDeleteMechanic.Click

        If txtFullname.Text.Trim() = "" Then
            MessageBox.Show("Please select a mechanic first.")
            Return
        End If

        Dim answer As DialogResult = MessageBox.Show(
        "Are you sure you want to deactivate this mechanic?",
        "Deactivate Mechanic",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning)

        If answer = DialogResult.No Then
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
            "UPDATE Mechanics SET IsActive = 0 WHERE MechanicID = @MechanicID"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@MechanicID", SelectedMechanicID)

            Dim result As Integer = cmd.ExecuteNonQuery()

            If result > 0 Then
                MessageBox.Show("Mechanic deactivated successfully!")

                txtFullname.Clear()
                txtPhoneNumber.Clear()

                SelectedMechanicID = 0
            Else
                MessageBox.Show("Mechanic not found.")
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub
End Class