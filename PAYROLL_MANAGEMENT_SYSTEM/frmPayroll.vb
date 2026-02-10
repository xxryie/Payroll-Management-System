Imports MySql.Data.MySqlClient

Public Class frmPayroll

    Private selectedEmployeeId As Integer = 0
    Private dailyRate As Decimal = 0
    Private hourlyRate As Decimal = 0

    Private Sub frmPayroll_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEmployees()
        SetupListView()
        LoadAllPayrollRecords()

        ' Set default values
        txtHoursWorked.Text = "0"
        txtOTHours.Text = "0"

        ' Make calculated fields READ ONLY (including Tax!)
        txtTax.ReadOnly = True
        txtRegularPay.ReadOnly = True
        txtOTPay.ReadOnly = True
        txtGrossPay.ReadOnly = True
        txtTotalDeductions.ReadOnly = True
        txtNetPay.ReadOnly = True
        txtSSS.ReadOnly = True
        txtPhilhealth.ReadOnly = True
        txtPagibig.ReadOnly = True

        ' Set background colors for read-only fields
        txtTax.BackColor = Color.LightGray
        txtRegularPay.BackColor = Color.LightGray
        txtOTPay.BackColor = Color.LightGray
        txtGrossPay.BackColor = Color.LightGray
        txtTotalDeductions.BackColor = Color.LightGray
        txtNetPay.BackColor = Color.LightGray
        txtSSS.BackColor = Color.LightGray
        txtPhilhealth.BackColor = Color.LightGray
        txtPagibig.BackColor = Color.LightGray

        txtEmployeeName.ReadOnly = True
        txtEmployeeName.BackColor = Color.LightGray

        ' Set DateTimePickers to today's date initially
        dtpPeriodStart.Value = DateTime.Now
        dtpPeriodEnd.Value = DateTime.Now
    End Sub

    ' =========================
    ' SETUP LISTVIEW
    ' =========================
    Private Sub SetupListView()
        lvPayrollHistory.View = View.Details
        lvPayrollHistory.FullRowSelect = True
        lvPayrollHistory.GridLines = True

        lvPayrollHistory.Columns.Clear()
        lvPayrollHistory.Columns.Add("ID", 60)
        lvPayrollHistory.Columns.Add("Name", 100)
        lvPayrollHistory.Columns.Add("Period Start", 90)
        lvPayrollHistory.Columns.Add("Period End", 90)
        lvPayrollHistory.Columns.Add("Worked Hours", 90)
        lvPayrollHistory.Columns.Add("Regular Pay", 90)
        lvPayrollHistory.Columns.Add("OT Hours", 70)
        lvPayrollHistory.Columns.Add("OT Pay", 80)
        lvPayrollHistory.Columns.Add("Gross Pay", 100)
        lvPayrollHistory.Columns.Add("Total Deductions", 100)
        lvPayrollHistory.Columns.Add("Net Pay", 100)
    End Sub

    ' =========================
    ' LOAD EMPLOYEES
    ' *** FIX: Store as "ID|FirstName LastName|dailyRate|hourlyRate"
    '          so the Format event can cleanly display "ID - Full Name"
    ' =========================
    Private Sub LoadEmployees()
        Try
            Call connection()
            sql = "SELECT employee_id, first_name, last_name, daily_rate, hourly_rate " &
                  "FROM employees WHERE status='active' ORDER BY first_name"
            cmd = New MySqlCommand(sql, con)
            dr = cmd.ExecuteReader()

            cboEmployee.Items.Clear()
            cboEmployee.Items.Add("-- Select Employee --")

            While dr.Read()
                ' FIX: Use consistent pipe-only separator
                ' Format: "employee_id|FullName|daily_rate|hourly_rate"
                Dim itemData As String = dr("employee_id").ToString & "|" &
                                         dr("first_name").ToString & " " & dr("last_name").ToString & "|" &
                                         dr("daily_rate").ToString & "|" &
                                         dr("hourly_rate").ToString
                cboEmployee.Items.Add(itemData)
            End While

            dr.Close()
            cboEmployee.SelectedIndex = 0
        Catch ex As Exception
            MsgBox("Error loading employees: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' =========================
    ' *** FIX: FORMAT EVENT — displays "ID - Full Name" cleanly in dropdown
    ' =========================
    Private Sub cboEmployee_Format(sender As Object, e As ListControlConvertEventArgs) Handles cboEmployee.Format
        If e.ListItem IsNot Nothing AndAlso e.ListItem.ToString().Contains("|") Then
            Dim parts() As String = e.ListItem.ToString().Split("|"c)
            If parts.Length >= 2 Then
                e.Value = parts(0) & " - " & parts(1) ' Shows: "14698 - Calyx Weard"
            End If
        End If
    End Sub

    ' =========================
    ' EMPLOYEE SELECT
    ' *** FIX: Parse using pipe-only format now
    ' =========================
    Private Sub cboEmployee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboEmployee.SelectedIndexChanged
        If cboEmployee.SelectedIndex > 0 Then
            Try
                Dim selectedText As String = cboEmployee.SelectedItem.ToString()
                Dim parts() As String = selectedText.Split("|"c)

                ' parts(0) = employee_id
                ' parts(1) = Full Name
                ' parts(2) = daily_rate
                ' parts(3) = hourly_rate
                selectedEmployeeId = CInt(parts(0).Trim())
                Dim fullName As String = parts(1).Trim()
                dailyRate = CDec(parts(2))
                hourlyRate = CDec(parts(3))

                ' Auto-fill Employee Name
                txtEmployeeName.Text = fullName

                ' Load payroll history for THIS employee only
                LoadPayrollHistory()
            Catch ex As Exception
                MsgBox("Error selecting employee: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        Else
            selectedEmployeeId = 0
            dailyRate = 0
            hourlyRate = 0
            txtEmployeeName.Clear()

            ' Load ALL records when no employee selected
            LoadAllPayrollRecords()
        End If
    End Sub

    ' =========================
    ' LOAD ALL PAYROLL RECORDS
    ' =========================
    Private Sub LoadAllPayrollRecords()
        Try
            Call connection()

            sql = "SELECT p.employee_id, e.first_name, e.last_name, e.hourly_rate, " &
                  "p.pay_period_start, p.pay_period_end, " &
                  "p.basic_pay, p.overtime_hours, p.overtime_pay, p.gross_pay, " &
                  "p.total_deductions, p.net_pay " &
                  "FROM payroll p " &
                  "INNER JOIN employees e ON p.employee_id = e.employee_id " &
                  "ORDER BY p.created_at DESC"

            cmd = New MySqlCommand(sql, con)
            dr = cmd.ExecuteReader()

            lvPayrollHistory.Items.Clear()

            While dr.Read()
                Dim totalHours As Decimal = 0
                If CDec(dr("hourly_rate")) > 0 Then
                    totalHours = CDec(dr("basic_pay")) / CDec(dr("hourly_rate"))
                End If

                Dim item As New ListViewItem(dr("employee_id").ToString())
                item.SubItems.Add(dr("first_name").ToString() & " " & dr("last_name").ToString())
                item.SubItems.Add(Format(CDate(dr("pay_period_start")), "MM/dd/yyyy"))
                item.SubItems.Add(Format(CDate(dr("pay_period_end")), "MM/dd/yyyy"))
                item.SubItems.Add(Format(totalHours, "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("basic_pay")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("overtime_hours")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("overtime_pay")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("gross_pay")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("total_deductions")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("net_pay")), "#,##0.00"))

                lvPayrollHistory.Items.Add(item)
            End While

            dr.Close()

        Catch ex As Exception
            MsgBox("Error loading all payroll records: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' =========================
    ' LOAD PAYROLL HISTORY (FOR SPECIFIC EMPLOYEE)
    ' =========================
    Private Sub LoadPayrollHistory()
        Try
            Call connection()

            sql = "SELECT p.employee_id, e.first_name, e.last_name, e.hourly_rate, " &
                  "p.pay_period_start, p.pay_period_end, " &
                  "p.basic_pay, p.overtime_hours, p.overtime_pay, p.gross_pay, " &
                  "p.total_deductions, p.net_pay " &
                  "FROM payroll p " &
                  "INNER JOIN employees e ON p.employee_id = e.employee_id " &
                  "WHERE p.employee_id = @empId " &
                  "ORDER BY p.created_at DESC"

            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@empId", selectedEmployeeId)
            dr = cmd.ExecuteReader()

            lvPayrollHistory.Items.Clear()

            While dr.Read()
                Dim totalHours As Decimal = 0
                If CDec(dr("hourly_rate")) > 0 Then
                    totalHours = CDec(dr("basic_pay")) / CDec(dr("hourly_rate"))
                End If

                Dim item As New ListViewItem(dr("employee_id").ToString())
                item.SubItems.Add(dr("first_name").ToString() & " " & dr("last_name").ToString())
                item.SubItems.Add(Format(CDate(dr("pay_period_start")), "MM/dd/yyyy"))
                item.SubItems.Add(Format(CDate(dr("pay_period_end")), "MM/dd/yyyy"))
                item.SubItems.Add(Format(totalHours, "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("basic_pay")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("overtime_hours")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("overtime_pay")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("gross_pay")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("total_deductions")), "#,##0.00"))
                item.SubItems.Add(Format(CDec(dr("net_pay")), "#,##0.00"))

                lvPayrollHistory.Items.Add(item)
            End While

            dr.Close()

        Catch ex As Exception
            MsgBox("Error loading payroll history: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' =========================
    ' CHECK IF PAYROLL EXISTS FOR PERIOD
    ' =========================
    Private Function CheckPayrollExists(empId As Integer, periodStart As Date, periodEnd As Date) As Boolean
        Try
            Call connection()

            sql = "SELECT COUNT(*) FROM payroll " &
                  "WHERE employee_id = @empId " &
                  "AND pay_period_start = @periodStart " &
                  "AND pay_period_end = @periodEnd"

            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@empId", empId)
            cmd.Parameters.AddWithValue("@periodStart", periodStart)
            cmd.Parameters.AddWithValue("@periodEnd", periodEnd)

            Dim count As Integer = CInt(cmd.ExecuteScalar())
            Return count > 0

        Catch ex As Exception
            MsgBox("Error checking payroll: " & ex.Message, MsgBoxStyle.Critical)
            Return False
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Function

    ' =========================
    ' GOVERNMENT COMPUTATIONS
    ' =========================

    ' SSS - 5% employee share, capped MSC = 20,000
    Private Function ComputeSSS(monthlySalary As Decimal) As Decimal
        Dim msc As Decimal = Math.Min(monthlySalary, 20000D)
        Return msc * 0.05D
    End Function

    ' PhilHealth - 2.5% employee share, floor 10k, ceiling 100k
    Private Function ComputePhilHealth(monthlySalary As Decimal) As Decimal
        Dim baseSalary As Decimal = monthlySalary
        If baseSalary < 10000D Then baseSalary = 10000D
        If baseSalary > 100000D Then baseSalary = 100000D
        Return baseSalary * 0.025D
    End Function

    ' Pag-IBIG - 2% employee share, capped at 10k (max 200)
    Private Function ComputePagibig(monthlySalary As Decimal) As Decimal
        Dim baseSalary As Decimal = Math.Min(monthlySalary, 10000D)
        Return baseSalary * 0.02D
    End Function

    ' =========================
    ' WITHHOLDING TAX COMPUTATION (BIR)
    ' =========================
    Private Function ComputeWithholdingTax(grossPay As Decimal, sss As Decimal, philhealth As Decimal, pagibig As Decimal) As Decimal
        Dim taxableIncome As Decimal = grossPay - sss - philhealth - pagibig
        Dim tax As Decimal = 0

        If taxableIncome <= 20833D Then
            tax = 0
        ElseIf taxableIncome <= 33333D Then
            tax = (taxableIncome - 20833D) * 0.15D
        ElseIf taxableIncome <= 66666D Then
            tax = 1875D + ((taxableIncome - 33333D) * 0.2D)
        ElseIf taxableIncome <= 166666D Then
            tax = 8541.8D + ((taxableIncome - 66666D) * 0.25D)
        ElseIf taxableIncome <= 666666D Then
            tax = 33541.8D + ((taxableIncome - 166666D) * 0.3D)
        Else
            tax = 183541.8D + ((taxableIncome - 666666D) * 0.35D)
        End If

        Return Math.Round(tax, 2)
    End Function

    ' =========================
    ' CALCULATE PAYROLL
    ' =========================
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If selectedEmployeeId = 0 Then
            MsgBox("Please select an employee first!", MsgBoxStyle.Exclamation)
            cboEmployee.Focus()
            Exit Sub
        End If

        If dtpPeriodStart.Value.Date >= dtpPeriodEnd.Value.Date Then
            MsgBox("Period End must be after Period Start!", MsgBoxStyle.Exclamation)
            dtpPeriodEnd.Focus()
            Exit Sub
        End If

        If CheckPayrollExists(selectedEmployeeId, dtpPeriodStart.Value.Date, dtpPeriodEnd.Value.Date) Then
            MsgBox("This employee already has a payroll record for the selected period!" & vbCrLf & vbCrLf &
                   "Period: " & Format(dtpPeriodStart.Value, "MM/dd/yyyy") & " to " & Format(dtpPeriodEnd.Value, "MM/dd/yyyy") & vbCrLf & vbCrLf &
                   "Please select a different pay period.", MsgBoxStyle.Exclamation, "Duplicate Payroll Detected")
            dtpPeriodStart.Focus()
            Exit Sub
        End If

        Dim hoursWorked As Decimal
        Dim otHours As Decimal

        Decimal.TryParse(txtHoursWorked.Text, hoursWorked)
        Decimal.TryParse(txtOTHours.Text, otHours)

        Dim regularPay As Decimal = hoursWorked * hourlyRate
        Dim otPay As Decimal = otHours * (hourlyRate * 1.25D)
        Dim grossPay As Decimal = regularPay + otPay

        Dim sss As Decimal = ComputeSSS(grossPay)
        Dim philhealth As Decimal = ComputePhilHealth(grossPay)
        Dim pagibig As Decimal = ComputePagibig(grossPay)
        Dim tax As Decimal = ComputeWithholdingTax(grossPay, sss, philhealth, pagibig)

        Dim totalDeductions As Decimal = tax + sss + philhealth + pagibig
        Dim netPay As Decimal = grossPay - totalDeductions

        txtRegularPay.Text = Format(regularPay, "#,##0.00")
        txtOTPay.Text = Format(otPay, "#,##0.00")
        txtGrossPay.Text = Format(grossPay, "#,##0.00")
        txtTotalDeductions.Text = Format(totalDeductions, "#,##0.00")
        txtNetPay.Text = Format(netPay, "#,##0.00")
        txtSSS.Text = Format(sss, "#,##0.00")
        txtPhilhealth.Text = Format(philhealth, "#,##0.00")
        txtPagibig.Text = Format(pagibig, "#,##0.00")
        txtTax.Text = Format(tax, "#,##0.00")
    End Sub

    ' =========================
    ' SAVE PAYROLL
    ' =========================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If selectedEmployeeId = 0 Then
            MsgBox("Select an employee first!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If txtGrossPay.Text = "" Or CDec(txtGrossPay.Text.Replace(",", "")) = 0 Then
            MsgBox("Calculate payroll first before saving!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Dim periodStart As Date = dtpPeriodStart.Value.Date
        Dim periodEnd As Date = dtpPeriodEnd.Value.Date

        If CheckPayrollExists(selectedEmployeeId, periodStart, periodEnd) Then
            MsgBox("Cannot save! This employee already has a payroll record for this period." & vbCrLf & vbCrLf &
                   "Period: " & Format(periodStart, "MM/dd/yyyy") & " to " & Format(periodEnd, "MM/dd/yyyy"),
                   MsgBoxStyle.Critical, "Duplicate Payroll Error")
            Exit Sub
        End If

        Try
            Call connection()

            Dim hoursWorked As Decimal = CDec(txtHoursWorked.Text)
            Dim otHours As Decimal = CDec(txtOTHours.Text)
            Dim regularPay As Decimal = CDec(txtRegularPay.Text.Replace(",", ""))
            Dim otPay As Decimal = CDec(txtOTPay.Text.Replace(",", ""))
            Dim grossPay As Decimal = CDec(txtGrossPay.Text.Replace(",", ""))
            Dim totalDeductions As Decimal = CDec(txtTotalDeductions.Text.Replace(",", ""))
            Dim netPay As Decimal = CDec(txtNetPay.Text.Replace(",", ""))
            Dim sss As Decimal = CDec(txtSSS.Text.Replace(",", ""))
            Dim philhealth As Decimal = CDec(txtPhilhealth.Text.Replace(",", ""))
            Dim pagibig As Decimal = CDec(txtPagibig.Text.Replace(",", ""))
            Dim tax As Decimal = CDec(txtTax.Text.Replace(",", ""))

            sql = "INSERT INTO payroll (employee_id, pay_period_start, pay_period_end, " &
                  "basic_pay, overtime_hours, overtime_pay, gross_pay, total_deductions, " &
                  "net_pay, payment_status) " &
                  "VALUES (@empId, @periodStart, @periodEnd, @basicPay, @otHours, @otPay, " &
                  "@grossPay, @totalDed, @netPay, 'pending')"

            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@empId", selectedEmployeeId)
            cmd.Parameters.AddWithValue("@periodStart", periodStart)
            cmd.Parameters.AddWithValue("@periodEnd", periodEnd)
            cmd.Parameters.AddWithValue("@basicPay", regularPay)
            cmd.Parameters.AddWithValue("@otHours", otHours)
            cmd.Parameters.AddWithValue("@otPay", otPay)
            cmd.Parameters.AddWithValue("@grossPay", grossPay)
            cmd.Parameters.AddWithValue("@totalDed", totalDeductions)
            cmd.Parameters.AddWithValue("@netPay", netPay)

            cmd.ExecuteNonQuery()

            Dim payrollId As Integer = CInt(cmd.LastInsertedId)

            sql = "INSERT INTO deductions (payroll_id, sss_contribution, philhealth_contribution, " &
                  "pagibig_contribution, withholding_tax) " &
                  "VALUES (@payrollId, @sss, @philhealth, @pagibig, @tax)"

            cmd = New MySqlCommand(sql, con)
            cmd.Parameters.AddWithValue("@payrollId", payrollId)
            cmd.Parameters.AddWithValue("@sss", sss)
            cmd.Parameters.AddWithValue("@philhealth", philhealth)
            cmd.Parameters.AddWithValue("@pagibig", pagibig)
            cmd.Parameters.AddWithValue("@tax", tax)

            cmd.ExecuteNonQuery()

            MsgBox("Payroll saved successfully!", MsgBoxStyle.Information)
            LoadAllPayrollRecords()
            btnClear_Click(Nothing, Nothing)

        Catch ex As Exception
            MsgBox("Error saving payroll: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            If con.State = ConnectionState.Open Then con.Close()
        End Try
    End Sub

    ' =========================
    ' CLEAR
    ' =========================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        cboEmployee.SelectedIndex = 0
        txtHoursWorked.Text = "0"
        txtOTHours.Text = "0"

        txtRegularPay.Clear()
        txtOTPay.Clear()
        txtGrossPay.Clear()
        txtTotalDeductions.Clear()
        txtNetPay.Clear()

        txtTax.Text = "0.00"
        txtSSS.Text = "0.00"
        txtPhilhealth.Text = "0.00"
        txtPagibig.Text = "0.00"

        txtEmployeeName.Clear()

        dtpPeriodStart.Value = DateTime.Now
        dtpPeriodEnd.Value = DateTime.Now

        selectedEmployeeId = 0
        dailyRate = 0
        hourlyRate = 0
    End Sub

    Private Sub Label19_Click(sender As Object, e As EventArgs) Handles Label19.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtOTHours.TextChanged

    End Sub

    Private Sub Label20_Click(sender As Object, e As EventArgs) Handles Label20.Click

    End Sub

End Class