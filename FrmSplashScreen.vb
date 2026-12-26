Imports System.Data.SqlClient

Public Class FrmSplashScreen
    Private Sub ProgressTimer_Tick(sender As Object, e As EventArgs) Handles ProgressTimer.Tick

        If LoadingProgress.Value < 100 Then

            LoadingProgress.Value += 3

        Else

            ProgressTimer.Stop()

            Con.Open()

            Dim query As String = "SELECT Username FROM Users WHERE RememberMe = 1"
            Dim cmd As New SqlCommand(query, Con)

            Dim result = cmd.ExecuteScalar()

            Con.Close()

            If result IsNot Nothing Then

                LoggedInUsername = result.ToString()

                Dim dashboard As New FrmDashboard()
                dashboard.Show()

            Else

                FrmLogin.Show()

            End If

            Me.Hide()

        End If

    End Sub


    Private Sub FrmSplashScreen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadingProgress.Value = 0
        ProgressTimer.Interval = 100
        ProgressTimer.Start()
    End Sub

End Class