Imports MySql.Data.MySqlClient

Public Class UserManagement

    Private Sub UserManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadRoles()
        LoadStatusOptions()
        LoadUsers()
        btnClear.PerformClick()
    End Sub

    Private Function GenerateEmployeeID() As String
        Dim newID As Integer
        Dim exists As Boolean = True
        Dim rand As New Random()

        While exists
            newID = rand.Next(1000, 10000)

            connection()
            Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM users WHERE employee_id = @id", con)
                checkCmd.Parameters.AddWithValue("@id", newID)
                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If count = 0 Then exists = False
            End Using
            con.Close()
        End While

        Return newID.ToString()
    End Function

    Private Sub LoadRoles()
        cboRole.Items.Clear()
        cboRole.Items.AddRange(New Object() {"admin", "hr", "accounting"})
        cboRole.SelectedIndex = -1
    End Sub

    Private Sub LoadStatusOptions()
        cboStatus.Items.Clear()
        cboStatus.Items.AddRange(New Object() {"active", "inactive", "suspended"})
        cboStatus.SelectedIndex = -1
    End Sub

    Private Sub LoadUsers()
        Try
            ListView1.Items.Clear()
            connection()

            sql = "SELECT employee_id, username, password_hash, role, account_status FROM users ORDER BY user_id DESC"
            cmd = New MySqlCommand(sql, con)
            dr = cmd.ExecuteReader()

            While dr.Read()
                Dim item As New ListViewItem(dr("employee_id").ToString())
                item.SubItems.Add(dr("username").ToString())
                item.SubItems.Add(dr("password_hash").ToString())
                item.SubItems.Add(dr("role").ToString())
                item.SubItems.Add(dr("account_status").ToString())
                ListView1.Items.Add(item)
            End While

            dr.Close()
            con.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message)
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    '========================
    ' CLEAR FIELDS
    '========================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtEmployeeNumber.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        cboRole.SelectedIndex = -1
        cboStatus.SelectedIndex = -1
        txtUsername.Focus()
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtUsername.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Or cboRole.SelectedIndex = -1 Then
            MessageBox.Show("Please fill up Username, Password, and Role.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim generatedID As String = GenerateEmployeeID()

            connection()
            Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username = @user", con)
                checkCmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim())
                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("Username already exists!", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    con.Close()
                    Exit Sub
                End If
            End Using

            sql = "INSERT INTO users (employee_id, username, password_hash, role, account_status) " &
                  "VALUES (@employee_id, @username, @password_hash, @role, 'active')"

            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@employee_id", generatedID)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
            cmd.Parameters.AddWithValue("@password_hash", txtPassword.Text.Trim())
            cmd.Parameters.AddWithValue("@role", cboRole.SelectedItem.ToString())

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("User added successfully! Employee ID: " & generatedID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers()
            btnClear.PerformClick()
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub


    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtEmployeeNumber.Text.Trim() = "" Then
            MessageBox.Show("Select a user from the list first.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If cboStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please select an account status.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            connection()
            sql = "UPDATE users SET username=@username, password_hash=@password_hash, " &
                  "role=@role, account_status=@account_status WHERE employee_id=@employee_id"

            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@employee_id", txtEmployeeNumber.Text.Trim())
            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
            cmd.Parameters.AddWithValue("@password_hash", txtPassword.Text.Trim())
            cmd.Parameters.AddWithValue("@role", cboRole.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@account_status", cboStatus.SelectedItem.ToString())

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("User updated successfully!", "Update Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers()
        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If txtEmployeeNumber.Text.Trim() = "" Then
            MessageBox.Show("Please select a user first.")
            Exit Sub
        End If


        Dim currentStatus As String = cboStatus.Text.ToLower().Trim()


        If currentStatus = "active" Or currentStatus = "suspended" Then
            MessageBox.Show("Cannot delete an employee with '" & currentStatus & "' status." & vbCrLf &
                            "Please set the status to 'Inactive' first.",
                            "Deletion Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Exit Sub
        End If

        Dim result = MessageBox.Show("Are you sure you want to remove this employee?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.No Then Exit Sub

        Try
            connection()
            sql = "DELETE FROM users WHERE employee_id=@employee_id"
            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@employee_id", txtEmployeeNumber.Text.Trim())

            cmd.ExecuteNonQuery()
            con.Close()

            MessageBox.Show("User deleted successfully!")
            LoadUsers()
            btnClear.PerformClick()

        Catch ex As Exception
            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error deleting user: " & ex.Message)
        End Try

    End Sub



    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        If ListView1.SelectedItems.Count = 0 Then Exit Sub

        Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)
        txtEmployeeNumber.Text = selectedItem.SubItems(0).Text
        txtUsername.Text = selectedItem.SubItems(1).Text
        txtPassword.Text = selectedItem.SubItems(2).Text
        cboRole.Text = selectedItem.SubItems(3).Text
        cboStatus.Text = selectedItem.SubItems(4).Text
    End Sub

End Class