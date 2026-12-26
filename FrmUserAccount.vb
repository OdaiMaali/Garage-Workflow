Imports System.Data.SqlClient

Public Class FrmUserAccount
    Private Sub FrmUserAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "*"

        txtUsername.SelectionLength = 0

        Con.Open()

        Dim query As String = "SELECT Username, FullName, Password FROM Users WHERE Username = @Username"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@Username", LoggedInUsername)

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        If reader.Read() Then
            txtUsername.Text = reader("Username").ToString()
            txtFullname.Text = reader("FullName").ToString()
            txtPassword.Text = reader("Password").ToString()
        End If

        reader.Close()
        Con.Close()
    End Sub

    Private Sub picShowPassword_Click(sender As Object, e As EventArgs) Handles picShowPassword.Click
        If txtPassword.PasswordChar = "*" Then
            txtPassword.PasswordChar = ""
            picShowPassword.Image = My.Resources.eyeopen
        Else
            txtPassword.PasswordChar = "*"
            picShowPassword.Image = My.Resources.eyeclosed
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        Con.Open()

        Dim query As String = "UPDATE Users SET RememberMe = 0 WHERE Username = @Username"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@Username", LoggedInUsername)

        cmd.ExecuteNonQuery()

        Con.Close()

        Dim login As New FrmLogin()
        login.Show()

        Application.OpenForms("FrmDashboard").Close()

        Me.Close()

    End Sub
End Class