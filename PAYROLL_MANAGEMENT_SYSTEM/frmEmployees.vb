Imports MySql.Data.MySqlClient

Public Class frmEmployees

    Private selectedPositionId As Integer = 0
    Private isAddingNew As Boolean = False
    Private selectedEmployeeId As String = "" ' Store actual employee ID

    Private Sub frmEmployees_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With ListView1
            .View = View.Details
            .FullRowSelect = True
            .GridLines = True
            .HideSelection = False
            .Columns.Clear()
            .Columns.Add("Employee ID", 80)
            .Columns.Add("First Name", 100)
            .Columns.Add("Last Name", 100)
            .Columns.Add("Position", 100)
            .Columns.Add("Daily Rate", 80, HorizontalAlignment.Right)
            .Columns.Add("Hourly Rate", 80, HorizontalAlignment.Right)
            .Columns.Add("Date Hired", 80)
            .Columns.Add("Email", 150)
            .Columns.Add("DOB", 100)
            .Columns.Add("Age", 50)
            .Columns.Add("Gender", 80)
        End With

        LockRateFields()
        txtEmployeeID.ReadOnly = True
        txtEmployeeID.BackColor = Color.LightYellow
        cboPosition.DropDownStyle = ComboBoxStyle.DropDownList

        cboGender.DropDownStyle = ComboBoxStyle.DropDownList
        cboGender.Items.Clear()
        cboGender.Items.Add("-- Select Gender --")
        cboGender.Items.Add("Male")
        cboGender.Items.Add("Female")
        cboGender.Items.Add("Other")
        cboGender.SelectedIndex = 0

        dtpDOB.Format = DateTimePickerFormat.Short
        dtpDOB.Value = Date.Now.AddYears(-18)
        AddHandler dtpDOB.ValueChanged, AddressOf dtpDOB_ValueChanged

        LoadPositions()
        LoadEmployees()

        isAddingNew = False
        btnAdd.Text = "Add New"

        ' *** FIX: Auto-generate Employee ID on form load ***
        GenerateID()
    End Sub

    Private Sub LockRateFields()
        txtDailyRate.ReadOnly = True
        txtHourlyRate.ReadOnly = True
        txtDailyRate.BackColor = Color.LightGray
        txtHourlyRate.BackColor = Color.LightGray
    End Sub

    Private Sub GenerateID()
        Dim rand As New Random()
        Dim newID As Integer
        Dim exists As Boolean = True
        While exists
            newID = rand.Next(10000, 20000)
            Try
                Call connection()
                sql = "SELECT COUNT(*) FROM employees WHERE employee_id = @id"
                cmd = New MySqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@id", newID)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If count = 0 Then exists = False
            Catch ex As Exception
                Exit While
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End While
        selectedEmployeeId = newID.ToString()
        txtEmployeeID.Text = newID.ToString()
    End Sub

    Private Sub LoadPositions()
        Try
            Call connection()
            sql = "SELECT position_id, position_name, daily_rate, hourly_rate " &
                  "FROM positions WHERE status='active' ORDER BY position_name"
            cmd = New MySqlCommand(sql, con)
            dr = cmd.ExecuteReader()
            cboPosition.Items.Clear()
            cboPosition.Items.Add("-- Select Position --")
            While dr.Read()
                Dim posData As String = dr("position_id").ToString & "|" &
                                        dr("position_name").ToString & "|" &
                                        dr("daily_rate").ToString & "|" &
                                        dr("hourly_rate").ToString
                cboPosition.Items.Add(posData)
            End While
            dr.Close()
            cboPosition.SelectedIndex = 0
        Catch ex As Exception
            MsgBox("Error loading positions: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub cboPosition_Format(sender As Object, e As ListControlConvertEventArgs) Handles cboPosition.Format
        If e.ListItem IsNot Nothing AndAlso e.ListItem.ToString().Contains("|") Then
            Dim parts() As String = e.ListItem.ToString().Split("|")
            If parts.Length >= 2 Then e.Value = parts(1)
        End If
    End Sub

    Private Sub cboPosition_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPosition.SelectedIndexChanged
        If cboPosition.SelectedIndex > 0 Then
            Dim selectedData As String = cboPosition.Items(cboPosition.SelectedIndex).ToString()
            Dim dataParts() As String = selectedData.Split("|")
            If dataParts.Length = 4 Then
                selectedPositionId = CInt(dataParts(0))
                txtDailyRate.Text = Format(CDec(dataParts(2)), "#,##0.00")
                txtHourlyRate.Text = Format(CDec(dataParts(3)), "#,##0.00")
                LockRateFields()
            End If
        Else
            selectedPositionId = 0
            txtDailyRate.Clear()
            txtHourlyRate.Clear()
            LockRateFields()
        End If
    End Sub

    Private Sub dtpDOB_ValueChanged(sender As Object, e As EventArgs)
        txtAge.Text = CalculateAge(dtpDOB.Value).ToString()
    End Sub

    Private Function CalculateAge(birthDate As Date) As Integer
        Dim today As Date = Date.Today
        Dim age As Integer = today.Year - birthDate.Year
        If (birthDate.Month > today.Month) Or (birthDate.Month = today.Month And birthDate.Day > today.Day) Then
            age -= 1
        End If
        Return age
    End Function

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not isAddingNew Then
            ClearFields()
            MsgBox("Please fill out all fields to add a new employee.", MsgBoxStyle.Information)
            txtFirstName.Focus()
            isAddingNew = True
        Else
            If txtFirstName.Text.Trim() = "" Then MsgBox("First name is required.", MsgBoxStyle.Exclamation) : txtFirstName.Focus() : Exit Sub
            If txtLastName.Text.Trim() = "" Then MsgBox("Last name is required.", MsgBoxStyle.Exclamation) : txtLastName.Focus() : Exit Sub
            If selectedPositionId = 0 Then MsgBox("Please select a position.", MsgBoxStyle.Exclamation) : cboPosition.Focus() : Exit Sub
            If txtEmail.Text.Trim() = "" Then MsgBox("Email is required.", MsgBoxStyle.Exclamation) : txtEmail.Focus() : Exit Sub
            If cboGender.SelectedIndex = 0 Then MsgBox("Please select a gender.", MsgBoxStyle.Exclamation) : cboGender.Focus() : Exit Sub

            If MsgBox("Save this employee?", vbQuestion + vbYesNo, "Confirm Save") = vbYes Then
                Try
                    Call connection()
                    sql = "INSERT INTO employees " &
                          "(employee_id, first_name, last_name, position_id, daily_rate, hourly_rate, date_hired, email, date_of_birth, gender, status) " &
                          "VALUES (@empId, @firstName, @lastName, @positionId, @dailyRate, @hourlyRate, @dateHired, @email, @dob, @gender, 'active')"
                    cmd = New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@empId", selectedEmployeeId)
                    cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim())
                    cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim())
                    cmd.Parameters.AddWithValue("@positionId", selectedPositionId)
                    cmd.Parameters.AddWithValue("@dailyRate", CDec(txtDailyRate.Text.Replace(",", "")))
                    cmd.Parameters.AddWithValue("@hourlyRate", CDec(txtHourlyRate.Text.Replace(",", "")))
                    cmd.Parameters.AddWithValue("@dateHired", dtpDateHired.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@dob", dtpDOB.Value.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@gender", cboGender.SelectedItem.ToString())
                    cmd.ExecuteNonQuery()
                    MsgBox("Employee added successfully!", MsgBoxStyle.Information)
                    isAddingNew = False
                    btnAdd.Text = "Add New"
                    ClearFields()
                    LoadEmployees()
                Catch ex As Exception
                    MsgBox("Error adding employee: " & ex.Message, MsgBoxStyle.Critical)
                Finally
                    If con.State = ConnectionState.Open Then con.Close()
                End Try
            End If
        End If
    End Sub

    Private Sub ListView1_Click(sender As Object, e As EventArgs) Handles ListView1.Click
        If ListView1.SelectedItems.Count > 0 Then
            isAddingNew = False
            btnAdd.Text = "Add New"
            Try
                Dim empId As String = ListView1.SelectedItems(0).Text
                selectedEmployeeId = empId ' Store the actual ID

                Call connection()
                sql = "SELECT e.*, p.position_name FROM employees e " &
                      "LEFT JOIN positions p ON e.position_id = p.position_id " &
                      "WHERE e.employee_id=@empId"
                cmd = New MySqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@empId", empId)
                dr = cmd.ExecuteReader()
                If dr.Read() Then
                    ' Display "ID - FirstName LastName" format
                    txtEmployeeID.Text = dr("employee_id").ToString() & " - " &
                                         dr("first_name").ToString() & " " &
                                         dr("last_name").ToString()

                    txtFirstName.Text = dr("first_name").ToString()
                    txtLastName.Text = dr("last_name").ToString()
                    txtDailyRate.Text = If(IsDBNull(dr("daily_rate")), "", Format(CDec(dr("daily_rate")), "#,##0.00"))
                    txtHourlyRate.Text = If(IsDBNull(dr("hourly_rate")), "", Format(CDec(dr("hourly_rate")), "#,##0.00"))
                    dtpDateHired.Value = If(IsDBNull(dr("date_hired")), Date.Now, CDate(dr("date_hired")))
                    txtEmail.Text = If(IsDBNull(dr("email")), "", dr("email").ToString())
                    dtpDOB.Value = If(IsDBNull(dr("date_of_birth")), Date.Now.AddYears(-18), CDate(dr("date_of_birth")))
                    cboGender.SelectedItem = If(IsDBNull(dr("gender")), "-- Select Gender --", dr("gender").ToString())
                    txtAge.Text = CalculateAge(dtpDOB.Value).ToString()

                    If IsDBNull(dr("position_id")) OrElse dr("position_id").ToString() = "" Then
                        selectedPositionId = 0
                        cboPosition.SelectedIndex = 0
                    Else
                        selectedPositionId = CInt(dr("position_id"))
                        For i As Integer = 1 To cboPosition.Items.Count - 1
                            If cboPosition.Items(i).ToString().StartsWith(selectedPositionId & "|") Then
                                cboPosition.SelectedIndex = i
                                Exit For
                            End If
                        Next
                    End If
                End If
                dr.Close()
                LockRateFields()
            Catch ex As Exception
                MsgBox("Error loading employee: " & ex.Message)
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtEmployeeID.Text = "" Then MsgBox("Select employee first.", MsgBoxStyle.Exclamation) : Exit Sub
        If txtFirstName.Text.Trim() = "" Then MsgBox("First name required.", MsgBoxStyle.Exclamation) : txtFirstName.Focus() : Exit Sub
        If txtLastName.Text.Trim() = "" Then MsgBox("Last name required.", MsgBoxStyle.Exclamation) : txtLastName.Focus() : Exit Sub
        If selectedPositionId = 0 Then MsgBox("Select a position.", MsgBoxStyle.Exclamation) : cboPosition.Focus() : Exit Sub
        If txtEmail.Text.Trim() = "" Then MsgBox("Email required.", MsgBoxStyle.Exclamation) : txtEmail.Focus() : Exit Sub
        If cboGender.SelectedIndex = 0 Then MsgBox("Select gender.", MsgBoxStyle.Exclamation) : cboGender.Focus() : Exit Sub

        If MsgBox("Update this employee?", vbQuestion + vbYesNo, "Confirm Update") = vbYes Then
            Try
                Call connection()
                sql = "UPDATE employees SET first_name=@firstName, last_name=@lastName, " &
                      "position_id=@positionId, daily_rate=@dailyRate, hourly_rate=@hourlyRate, " &
                      "date_hired=@dateHired, email=@email, date_of_birth=@dob, gender=@gender " &
                      "WHERE employee_id=@employeeId"
                cmd = New MySqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim())
                cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim())
                cmd.Parameters.AddWithValue("@positionId", selectedPositionId)
                cmd.Parameters.AddWithValue("@dailyRate", CDec(txtDailyRate.Text.Replace(",", "")))
                cmd.Parameters.AddWithValue("@hourlyRate", CDec(txtHourlyRate.Text.Replace(",", "")))
                cmd.Parameters.AddWithValue("@dateHired", dtpDateHired.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                cmd.Parameters.AddWithValue("@dob", dtpDOB.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@gender", cboGender.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@employeeId", selectedEmployeeId)
                cmd.ExecuteNonQuery()
                MsgBox("Employee updated successfully!", MsgBoxStyle.Information)
                isAddingNew = False
                btnAdd.Text = "Add New"
                ClearFields()
                LoadEmployees()
            Catch ex As Exception
                MsgBox("Error updating employee: " & ex.Message)
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtEmployeeID.Text = "" Then MsgBox("Select employee first.", MsgBoxStyle.Exclamation) : Exit Sub

        If MsgBox("Delete this employee? This cannot be undone.", vbQuestion + vbYesNo) = vbYes Then
            Try
                Call connection()
                sql = "DELETE FROM employees WHERE employee_id=@id"
                cmd = New MySqlCommand(sql, con)
                cmd.Parameters.AddWithValue("@id", selectedEmployeeId)
                cmd.ExecuteNonQuery()
                MsgBox("Employee deleted successfully.", MsgBoxStyle.Information)
                isAddingNew = False
                btnAdd.Text = "Add New"
                ClearFields()
                LoadEmployees()
            Catch ex As Exception
                MsgBox("Error deleting employee: " & ex.Message)
            Finally
                If con.State = ConnectionState.Open Then con.Close()
            End Try
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        isAddingNew = False
        btnAdd.Text = "Add New"
        ClearFields()
    End Sub

    Private Sub ClearFields()
        txtFirstName.Clear()
        txtLastName.Clear()
        txtDailyRate.Clear()
        txtHourlyRate.Clear()
        txtEmail.Clear()
        dtpDateHired.Value = Date.Now
        dtpDOB.Value = Date.Now.AddYears(-18)
        cboPosition.SelectedIndex = 0
        cboGender.SelectedIndex = 0
        txtAge.Clear()
        selectedPositionId = 0
        selectedEmployeeId = ""
        LockRateFields()
        GenerateID() ' Always generates a fresh ID after clearing
        If ListView1.SelectedItems.Count > 0 Then ListView1.SelectedItems(0).Selected = False
    End Sub

    Private Sub LoadEmployees()
        Try
            Call connection()
            sql = "SELECT e.employee_id, e.first_name, e.last_name, p.position_name, " &
                  "e.daily_rate, e.hourly_rate, e.date_hired, e.email, e.date_of_birth, e.gender " &
                  "FROM employees e " &
                  "LEFT JOIN positions p ON e.position_id = p.position_id ORDER BY e.employee_id DESC"
            cmd = New MySqlCommand(sql, con)
            dr = cmd.ExecuteReader()
            ListView1.Items.Clear()
            While dr.Read()
                Dim item As New ListViewItem(dr("employee_id").ToString)
                item.SubItems.Add(dr("first_name").ToString)
                item.SubItems.Add(dr("last_name").ToString)
                item.SubItems.Add(If(IsDBNull(dr("position_name")), "N/A", dr("position_name").ToString))
                item.SubItems.Add(If(IsDBNull(dr("daily_rate")), "", Format(CDec(dr("daily_rate")), "#,##0.00")))
                item.SubItems.Add(If(IsDBNull(dr("hourly_rate")), "", Format(CDec(dr("hourly_rate")), "#,##0.00")))
                item.SubItems.Add(If(IsDBNull(dr("date_hired")), "", CDate(dr("date_hired")).ToString("MM/dd/yyyy")))
                item.SubItems.Add(If(IsDBNull(dr("email")), "", dr("email").ToString()))
                item.SubItems.Add(If(IsDBNull(dr("date_of_birth")), "", CDate(dr("date_of_birth")).ToString("MM/dd/yyyy")))
                item.SubItems.Add(If(IsDBNull(dr("date_of_birth")), "", CalculateAge(CDate(dr("date_of_birth"))).ToString()))
                item.SubItems.Add(If(IsDBNull(dr("gender")), "", dr("gender").ToString()))
                ListView1.Items.Add(item)
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox("Error loading employees: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

End Class