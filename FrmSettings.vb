Imports System.Data.SqlClient

Public Class FrmSettings

    Private Sub FrmSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStoreSettings()
    End Sub

    Private Sub LoadStoreSettings()

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String = "SELECT TOP 1 StoreName, PhoneNumber FROM Store"

            Dim cmd As New SqlCommand(query, Con)
            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                txtStoreName.Text = If(IsDBNull(reader("StoreName")), "", reader("StoreName").ToString())
                txtStorePhoneNumber.Text = If(IsDBNull(reader("PhoneNumber")), "", reader("PhoneNumber").ToString())
            End If

            reader.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    Private Sub btnSaveStoreSettings_Click(sender As Object, e As EventArgs) Handles btnSaveStoreSettings.Click

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String =
                "IF EXISTS (SELECT 1 FROM Store) " &
                "UPDATE Store SET StoreName = @StoreName, PhoneNumber = @PhoneNumber " &
                "ELSE " &
                "INSERT INTO Store (StoreName, PhoneNumber) VALUES (@StoreName, @PhoneNumber)"

            Dim cmd As New SqlCommand(query, Con)

            If txtStoreName.Text.Trim() = "" Then
                cmd.Parameters.AddWithValue("@StoreName", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@StoreName", txtStoreName.Text.Trim())
            End If

            If txtStorePhoneNumber.Text.Trim() = "" Then
                cmd.Parameters.AddWithValue("@PhoneNumber", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@PhoneNumber", txtStorePhoneNumber.Text.Trim())
            End If

            cmd.ExecuteNonQuery()

            MessageBox.Show("Store settings saved successfully!")

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

End Class