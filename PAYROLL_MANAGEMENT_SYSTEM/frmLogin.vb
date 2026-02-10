Imports MySql.Data.MySqlClient

Public Class frmLogin
    Private passwordVisible As Boolean = False

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Login()
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            Login()
        End If
    End Sub

    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown
        If e.KeyCode = Keys.Enter Then
            CheckUsernameAndFocus()
        End If
    End Sub

    Private Sub txtUsername_Leave(sender As Object, e As EventArgs) Handles txtUsername.Leave
        CheckUsernameAndFocus()
    End Sub

    Private Sub CheckUsernameAndFocus()
        If txtUsername.Text.Trim() = "" Then Exit Sub
        Try
            Call connection()
            sql = "SELECT role FROM users WHERE username = @username AND account_status = 'active'"
            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
            Dim result = cmd.ExecuteScalar()

            If result IsNot Nothing Then
                ' *** Show role preview on the login form label ***
                txtRole.Text = result.ToString()  ' ADD a Label named lblRolePreview in frmLogin
                txtPassword.Focus() ' Auto-move to password field
            Else
                txtRole.Text = ""
            End If
        Catch ex As Exception
            ' Silently ignore - will be caught properly on Login()
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Public Sub Login()
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MsgBox("Please enter username and password.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Call connection()
        sql = "SELECT username, role FROM users 
               WHERE username = @username 
               AND password_hash = @password 
               AND account_status = 'active'"
        cmd = New MySqlCommand(sql, con)
        cmd.Parameters.AddWithValue("@username", txtUsername.Text)
        cmd.Parameters.AddWithValue("@password", txtPassword.Text)
        dr = cmd.ExecuteReader()

        If dr.Read() Then
            MsgBox("Login Success!", MsgBoxStyle.Information)
            Dim username As String = dr("username").ToString()
            Dim role As String = dr("role").ToString()
            Dim mainForm As New frmMain(username, role)
            mainForm.Show()
            Me.Hide()
            Clear()
        Else
            MsgBox("Invalid username or password.", MsgBoxStyle.Critical)
            Clear()
        End If

        dr.Close()
    End Sub

    Public Sub Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
        passwordVisible = False
        txtPassword.PasswordChar = "●"
        btnTogglePassword.Text = "👁"
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "●"
        btnTogglePassword.Text = "👁"
        btnTogglePassword.FlatStyle = FlatStyle.Flat
        btnTogglePassword.FlatAppearance.BorderSize = 0
        btnTogglePassword.Cursor = Cursors.Hand
    End Sub

    Private Sub btnTogglePassword_Click(sender As Object, e As EventArgs) Handles btnTogglePassword.Click
        If passwordVisible Then
            txtPassword.PasswordChar = "●"
            btnTogglePassword.Text = "👁"
            passwordVisible = False
        Else
            txtPassword.PasswordChar = ""
            btnTogglePassword.Text = "🙈"
            passwordVisible = True
        End If
    End Sub

End Class