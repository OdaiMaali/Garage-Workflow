Imports System.Data.SqlClient

Public Class FrmLogin

    Private FailedAttempts As Integer = 0

    Private Sub picShowPassword_Click(sender As Object, e As EventArgs) Handles picShowPassword.Click
        If txtPassword.PasswordChar = "*" Then
            txtPassword.PasswordChar = ""
            picShowPassword.Image = My.Resources.eyeopen
        Else
            txtPassword.PasswordChar = "*"
            picShowPassword.Image = My.Resources.eyeclosed
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        If txtUsername.Text.Trim() = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Enter username and password.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "SELECT FullName FROM Users WHERE Username = @Username AND Password = @Password"

            Using cmd As New SqlCommand(query, Con)

                cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text)

                Dim result = cmd.ExecuteScalar()

                If result IsNot Nothing Then

                    Dim updateQuery As String = "UPDATE Users SET RememberMe = @RememberMe"
                    Dim updateCmd As New SqlCommand(updateQuery, Con)

                    updateCmd.Parameters.AddWithValue("@RememberMe", False)

                    updateCmd.ExecuteNonQuery()

                    Dim rememberQuery As String = "UPDATE Users SET RememberMe = @RememberMe WHERE Username = @Username"
                    Dim rememberCmd As New SqlCommand(rememberQuery, Con)

                    rememberCmd.Parameters.AddWithValue("@RememberMe", chkRememberMe.Checked)
                    rememberCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim())

                    rememberCmd.ExecuteNonQuery()

                    FailedAttempts = 0

                    LoggedInUsername = txtUsername.Text.Trim()

                    Dim dashboard As New FrmDashboard()
                    dashboard.Show()
                    Me.Hide()

                Else

                    FailedAttempts += 1

                    If FailedAttempts = 3 Then
                        MessageBox.Show("3 failed attempts. Closing application.")
                        Application.Exit()
                    Else
                        MessageBox.Show("Incorrect login. Attempts left: " & (3 - FailedAttempts))
                    End If

                End If

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            Con.Close()
        End Try

    End Sub

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "*"
        Me.AcceptButton = btnLogin
    End Sub
End Class
