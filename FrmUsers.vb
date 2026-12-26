Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles

Public Class FrmUsers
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

    Private Sub FrmUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ViewUsersPanel.Hide()
        AddUserPanel.Hide()
        EditUserPanel.Hide()

        txtPassword.PasswordChar = "*"

        ChooseRoleDropDown.Items.Add("Admin")
        ChooseRoleDropDown.Items.Add("Manager")
        ChooseRoleDropDown.Items.Add("Reception")
        ChooseRoleDropDown.Items.Add("Mechanic")

        RoleEdit.Items.Add("Admin")
        RoleEdit.Items.Add("Manager")
        RoleEdit.Items.Add("Reception")
        RoleEdit.Items.Add("Mechanic")

        ChooseRoleDropDown.Text = "Employee Role"
    End Sub

    Private Sub UserSearchListBox_DoubleClick(sender As Object, e As EventArgs) Handles UserSearchListBox.DoubleClick

        If UserSearchListBox.SelectedIndex = -1 Then
            Return
        End If

        txtUserSearch.Text = UserSearchListBox.SelectedItem.ToString()

        Con.Open()

        Dim query As String = "SELECT * FROM Users WHERE Username = @Username"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@Username", txtUserSearch.Text)

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        If reader.Read() Then
            txtUsername.Text = reader("Username").ToString()
            txtFullname.Text = reader("FullName").ToString()
            txtPassword.Text = reader("Password").ToString()
        End If

        reader.Close()
        Con.Close()

        UserSearchListBox.Visible = False

    End Sub

    Private Sub txtUserSearch_TextChanged(sender As Object, e As EventArgs) Handles txtUserSearch.TextChanged
        UserSearchListBox.Items.Clear()

        If txtUserSearch.Text = "" Then
            UserSearchListBox.Visible = False
            Return
        End If

        Con.Open()

        Dim query As String = "SELECT Username FROM Users WHERE Username LIKE @Search ORDER BY Username"

        Dim cmd As New SqlCommand(query, Con)
        cmd.Parameters.AddWithValue("@Search", txtUserSearch.Text & "%")

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            UserSearchListBox.Items.Add(reader("Username").ToString())
        End While

        reader.Close()
        Con.Close()

        UserSearchListBox.Visible = UserSearchListBox.Items.Count > 0
    End Sub

    Private Sub txtUserSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUserSearch.KeyDown
        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True

            Con.Open()

            Dim query As String = "SELECT * FROM Users WHERE Username = @Username"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Username", txtUserSearch.Text)

            Dim reader As SqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                txtUsername.Text = reader("Username").ToString()
                txtFullname.Text = reader("FullName").ToString()
                txtPassword.Text = reader("Password").ToString()
            End If

            reader.Close()
            Con.Close()

            UserSearchListBox.Visible = False

        End If
    End Sub

    Private Sub btnViewUsers_Click(sender As Object, e As EventArgs) Handles btnViewUsers.Click

        If ViewUsersPanel.Visible = False Then
            ViewUsersPanel.Show()
        Else
            ViewUsersPanel.Hide()
        End If

        If AddUserPanel.Visible = True Then
            AddUserPanel.Hide()
        End If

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

    Private Sub btnSaveNewUser_Click(sender As Object, e As EventArgs) Handles btnSaveNewUser.Click
        If txtNewUsername.Text = "" Or txtNewFullname.Text = "" Or txtNewPassword.Text = "" Or txtNewConfirmPassword.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        If ChooseRoleDropDown.SelectedIndex = -1 Then
            MessageBox.Show("Please choose a role.")
            Return
        End If

        If txtNewPassword.Text <> txtNewConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match.")
            Return
        End If

        Try
            Con.Open()

            Dim query As String = "INSERT INTO Users (Username, FullName, Password, Role) VALUES (@Username, @FullName, @Password, @Role)"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@Username", txtNewUsername.Text)
            cmd.Parameters.AddWithValue("@FullName", txtNewFullname.Text)
            cmd.Parameters.AddWithValue("@Password", txtNewPassword.Text)
            cmd.Parameters.AddWithValue("@Role", ChooseRoleDropDown.SelectedItem.ToString())

            cmd.ExecuteNonQuery()

            Con.Close()

            txtNewUsername.Clear()
            txtNewFullname.Clear()
            txtNewPassword.Clear()
            txtNewConfirmPassword.Clear()
            ChooseRoleDropDown.SelectedIndex = -1

        Catch ex As Exception
            Con.Close()
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnAddNewUser_Click(sender As Object, e As EventArgs) Handles btnAddNewUser.Click

        If AddUserPanel.Visible = False Then
            AddUserPanel.Show()
        Else
            AddUserPanel.Hide()
        End If

        If ViewUsersPanel.Visible = True Then
            ViewUsersPanel.Hide()
        End If

    End Sub

    Private Sub btnEditUser_Click(sender As Object, e As EventArgs) Handles btnEditUser.Click
        If txtUsername.Text = "" Then
            MessageBox.Show("Please select a user first.")
            Return
        End If

        Con.Open()

        Dim query As String = "SELECT * FROM Users WHERE Username = @Username"
        Dim cmd As New SqlCommand(query, Con)

        cmd.Parameters.AddWithValue("@Username", txtUsername.Text)

        Dim reader As SqlDataReader = cmd.ExecuteReader()

        If reader.Read() Then
            txtEditUsername.Text = reader("Username").ToString()
            txtEditFullname.Text = reader("FullName").ToString()
            txtEditPassword.Text = reader("Password").ToString()
            txtEditConfirmPassword.Text = reader("Password").ToString()
            RoleEdit.Text = reader("Role").ToString()
        End If

        reader.Close()
        Con.Close()

        ViewUsersPanel.Visible = False
        AddUserPanel.Visible = False
        EditUserPanel.Visible = True
    End Sub

    Private Sub btnEditSave_Click(sender As Object, e As EventArgs) Handles btnEditSave.Click
        If txtEditUsername.Text = "" Or txtEditFullname.Text = "" Or txtEditPassword.Text = "" Or txtEditConfirmPassword.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        If txtEditPassword.Text <> txtEditConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match.")
            Return
        End If

        If RoleEdit.SelectedIndex = -1 Then
            MessageBox.Show("Please choose a role.")
            Return
        End If

        Try

            Con.Open()

            Dim query As String = "UPDATE Users SET Username = @Username, FullName = @FullName, Password = @Password, Role = @Role WHERE Username = @OldUsername"

            Dim cmd As New SqlCommand(query, Con)

            cmd.Parameters.AddWithValue("@Username", txtEditUsername.Text)
            cmd.Parameters.AddWithValue("@FullName", txtEditFullname.Text)
            cmd.Parameters.AddWithValue("@Password", txtEditPassword.Text)
            cmd.Parameters.AddWithValue("@Role", RoleEdit.Text)
            cmd.Parameters.AddWithValue("@OldUsername", txtUsername.Text)

            cmd.ExecuteNonQuery()

            Con.Close()

            ' Update the View Users information
            txtUsername.Text = txtEditUsername.Text
            txtFullname.Text = txtEditFullname.Text
            txtPassword.Text = txtEditPassword.Text

            MessageBox.Show("User updated successfully!")

            EditUserPanel.Visible = False
            ViewUsersPanel.Visible = True

        Catch ex As Exception

            Con.Close()
            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub btnDeleteUser_Click(sender As Object, e As EventArgs) Handles btnDeleteUser.Click

        If txtUsername.Text.Trim() = "" Then
            MessageBox.Show("Please select a user first.")
            Return
        End If

        If txtUsername.Text.Trim().ToLower() = LoggedInUsername.ToLower() Then
            MessageBox.Show("You cannot delete your own account.")
            Return
        End If

        Dim answer As DialogResult = MessageBox.Show(
        "Are you sure you want to permanently delete this user?",
        "Delete User",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning)

        If answer = DialogResult.No Then
            Return
        End If

        Try
            If Con.State = ConnectionState.Open Then Con.Close()
            Con.Open()

            Dim query As String = "DELETE FROM Users WHERE Username = @Username"

            Dim cmd As New SqlCommand(query, Con)
            cmd.Parameters.AddWithValue("@Username", txtUsername.Text)

            Dim result As Integer = cmd.ExecuteNonQuery()

            If result > 0 Then

                MessageBox.Show("User deleted successfully!")

                txtUsername.Clear()
                txtFullname.Clear()
                txtPassword.Clear()

                txtUserSearch.Clear()
                UserSearchListBox.DataSource = Nothing
                UserSearchListBox.Items.Clear()
                UserSearchListBox.Visible = False

            Else
                MessageBox.Show("User not found.")
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message)

        Finally
            If Con.State = ConnectionState.Open Then Con.Close()
        End Try

    End Sub


End Class