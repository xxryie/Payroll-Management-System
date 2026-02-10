<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPayroll
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtHoursWorked = New TextBox()
        txtTax = New TextBox()
        txtTotalDeductions = New TextBox()
        txtNetPay = New TextBox()
        btnClear = New Button()
        Label3 = New Label()
        Label5 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        btnCalculate = New Button()
        Label2 = New Label()
        txtPhilhealth = New TextBox()
        Label12 = New Label()
        txtSSS = New TextBox()
        Label13 = New Label()
        txtPagibig = New TextBox()
        btnSave = New Button()
        lvPayrollHistory = New ListView()
        Label16 = New Label()
        Label17 = New Label()
        dtpPeriodEnd = New DateTimePicker()
        dtpPeriodStart = New DateTimePicker()
        Label6 = New Label()
        Label1 = New Label()
        txtEmployeeName = New TextBox()
        cboEmployee = New ComboBox()
        Panel2 = New Panel()
        Label9 = New Label()
        Label14 = New Label()
        txtOTHours = New TextBox()
        Label4 = New Label()
        Label15 = New Label()
        txtRegularPay = New TextBox()
        txtOTPay = New TextBox()
        Label18 = New Label()
        txtGrossPay = New TextBox()
        Panel4 = New Panel()
        Label8 = New Label()
        Panel5 = New Panel()
        Label19 = New Label()
        Panel3 = New Panel()
        Label7 = New Label()
        Panel1 = New Panel()
        Label20 = New Label()
        Panel2.SuspendLayout()
        Panel4.SuspendLayout()
        Panel5.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtHoursWorked
        ' 
        txtHoursWorked.Font = New Font("Century Gothic", 9F)
        txtHoursWorked.Location = New Point(246, 63)
        txtHoursWorked.Margin = New Padding(4, 5, 4, 5)
        txtHoursWorked.Name = "txtHoursWorked"
        txtHoursWorked.Size = New Size(237, 30)
        txtHoursWorked.TabIndex = 1
        ' 
        ' txtTax
        ' 
        txtTax.Font = New Font("Century Gothic", 9F)
        txtTax.Location = New Point(88, 61)
        txtTax.Margin = New Padding(4, 5, 4, 5)
        txtTax.Name = "txtTax"
        txtTax.Size = New Size(154, 30)
        txtTax.TabIndex = 3
        ' 
        ' txtTotalDeductions
        ' 
        txtTotalDeductions.Font = New Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtTotalDeductions.Location = New Point(167, 230)
        txtTotalDeductions.Margin = New Padding(4, 5, 4, 5)
        txtTotalDeductions.Name = "txtTotalDeductions"
        txtTotalDeductions.Size = New Size(237, 30)
        txtTotalDeductions.TabIndex = 8
        ' 
        ' txtNetPay
        ' 
        txtNetPay.Font = New Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNetPay.Location = New Point(494, 562)
        txtNetPay.Margin = New Padding(4, 5, 4, 5)
        txtNetPay.Name = "txtNetPay"
        txtNetPay.Size = New Size(284, 30)
        txtNetPay.TabIndex = 11
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        btnClear.Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = SystemColors.ButtonHighlight
        btnClear.Location = New Point(1216, 372)
        btnClear.Margin = New Padding(4, 5, 4, 5)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(135, 66)
        btnClear.TabIndex = 13
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label3.Location = New Point(20, 68)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(47, 23)
        Label3.TabIndex = 16
        Label3.Text = "Tax:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label5.Location = New Point(20, 67)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(201, 23)
        Label5.TabIndex = 18
        Label5.Text = "Total Worked Hours:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Gothic", 11F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.FromArgb(CByte(219), CByte(233), CByte(250))
        Label10.Location = New Point(383, 566)
        Label10.Margin = New Padding(4, 0, 4, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(102, 27)
        Label10.TabIndex = 24
        Label10.Text = "NET PAY:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label11.Location = New Point(194, 198)
        Label11.Margin = New Padding(4, 0, 4, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(179, 23)
        Label11.TabIndex = 25
        Label11.Text = "Total Deductions:"
        Label11.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        btnCalculate.Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCalculate.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        btnCalculate.Location = New Point(1204, 262)
        btnCalculate.Margin = New Padding(4, 5, 4, 5)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(154, 72)
        btnCalculate.TabIndex = 26
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label2.Location = New Point(264, 69)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(110, 23)
        Label2.TabIndex = 28
        Label2.Text = "Philhealth:"
        ' 
        ' txtPhilhealth
        ' 
        txtPhilhealth.Font = New Font("Century Gothic", 9F)
        txtPhilhealth.Location = New Point(394, 61)
        txtPhilhealth.Margin = New Padding(4, 5, 4, 5)
        txtPhilhealth.Name = "txtPhilhealth"
        txtPhilhealth.Size = New Size(154, 30)
        txtPhilhealth.TabIndex = 27
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label12.Location = New Point(20, 120)
        Label12.Margin = New Padding(4, 0, 4, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(45, 23)
        Label12.TabIndex = 30
        Label12.Text = "SSS:"
        ' 
        ' txtSSS
        ' 
        txtSSS.Font = New Font("Century Gothic", 9F)
        txtSSS.Location = New Point(88, 116)
        txtSSS.Margin = New Padding(4, 5, 4, 5)
        txtSSS.Name = "txtSSS"
        txtSSS.Size = New Size(154, 30)
        txtSSS.TabIndex = 29
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label13.Location = New Point(264, 124)
        Label13.Margin = New Padding(4, 0, 4, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(96, 23)
        Label13.TabIndex = 32
        Label13.Text = "Pag-ibig:"
        ' 
        ' txtPagibig
        ' 
        txtPagibig.Font = New Font("Century Gothic", 9F)
        txtPagibig.Location = New Point(394, 116)
        txtPagibig.Margin = New Padding(4, 5, 4, 5)
        txtPagibig.Name = "txtPagibig"
        txtPagibig.Size = New Size(154, 30)
        txtPagibig.TabIndex = 31
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        btnSave.Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSave.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        btnSave.Location = New Point(1204, 155)
        btnSave.Margin = New Padding(4, 5, 4, 5)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(154, 72)
        btnSave.TabIndex = 33
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' lvPayrollHistory
        ' 
        lvPayrollHistory.BackColor = Color.FromArgb(CByte(219), CByte(233), CByte(250))
        lvPayrollHistory.Font = New Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lvPayrollHistory.Location = New Point(17, 605)
        lvPayrollHistory.Margin = New Padding(4, 5, 4, 5)
        lvPayrollHistory.Name = "lvPayrollHistory"
        lvPayrollHistory.Size = New Size(1363, 410)
        lvPayrollHistory.TabIndex = 34
        lvPayrollHistory.UseCompatibleStateImageBehavior = False
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label16.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label16.Location = New Point(324, 198)
        Label16.Margin = New Padding(4, 0, 4, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(120, 23)
        Label16.TabIndex = 50
        Label16.Text = "Period End:"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label17.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label17.Location = New Point(114, 198)
        Label17.Margin = New Padding(4, 0, 4, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(129, 23)
        Label17.TabIndex = 49
        Label17.Text = "Period Start:"
        ' 
        ' dtpPeriodEnd
        ' 
        dtpPeriodEnd.CalendarFont = New Font("Arial Rounded MT Bold", 9F)
        dtpPeriodEnd.Font = New Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dtpPeriodEnd.Location = New Point(306, 230)
        dtpPeriodEnd.Margin = New Padding(4, 5, 4, 5)
        dtpPeriodEnd.Name = "dtpPeriodEnd"
        dtpPeriodEnd.Size = New Size(164, 30)
        dtpPeriodEnd.TabIndex = 48
        ' 
        ' dtpPeriodStart
        ' 
        dtpPeriodStart.CalendarFont = New Font("Arial Rounded MT Bold", 9F)
        dtpPeriodStart.Font = New Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        dtpPeriodStart.Location = New Point(96, 230)
        dtpPeriodStart.Margin = New Padding(4, 5, 4, 5)
        dtpPeriodStart.Name = "dtpPeriodStart"
        dtpPeriodStart.Size = New Size(164, 30)
        dtpPeriodStart.TabIndex = 47
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label6.Location = New Point(34, 123)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(178, 23)
        Label6.TabIndex = 46
        Label6.Text = "Employee Name:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label1.Location = New Point(34, 68)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(195, 23)
        Label1.TabIndex = 45
        Label1.Text = "Employee Number:"
        ' 
        ' txtEmployeeName
        ' 
        txtEmployeeName.Font = New Font("Century Gothic", 8F)
        txtEmployeeName.Location = New Point(245, 117)
        txtEmployeeName.Margin = New Padding(4, 5, 4, 5)
        txtEmployeeName.Name = "txtEmployeeName"
        txtEmployeeName.Size = New Size(237, 27)
        txtEmployeeName.TabIndex = 44
        ' 
        ' cboEmployee
        ' 
        cboEmployee.Font = New Font("Century Gothic", 8F)
        cboEmployee.FormattingEnabled = True
        cboEmployee.Location = New Point(246, 65)
        cboEmployee.Margin = New Padding(4, 5, 4, 5)
        cboEmployee.Name = "cboEmployee"
        cboEmployee.Size = New Size(237, 29)
        cboEmployee.TabIndex = 43
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Panel2.Controls.Add(Label9)
        Panel2.Controls.Add(Label14)
        Panel2.Controls.Add(txtOTHours)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(txtHoursWorked)
        Panel2.Location = New Point(31, 368)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(562, 176)
        Panel2.TabIndex = 40
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label9.Location = New Point(204, 12)
        Label9.Margin = New Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(126, 23)
        Label9.TabIndex = 52
        Label9.Text = "PAY DETAILS"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label14.Location = New Point(20, 119)
        Label14.Margin = New Padding(4, 0, 4, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(151, 23)
        Label14.TabIndex = 20
        Label14.Text = "Total OT Hours:"
        ' 
        ' txtOTHours
        ' 
        txtOTHours.Font = New Font("Century Gothic", 9F)
        txtOTHours.Location = New Point(246, 111)
        txtOTHours.Margin = New Padding(4, 5, 4, 5)
        txtOTHours.Name = "txtOTHours"
        txtOTHours.Size = New Size(237, 30)
        txtOTHours.TabIndex = 19
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label4.Location = New Point(20, 64)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(131, 23)
        Label4.TabIndex = 27
        Label4.Text = "Regular Pay:"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label15.Location = New Point(202, 64)
        Label15.Margin = New Padding(4, 0, 4, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(83, 23)
        Label15.TabIndex = 26
        Label15.Text = "OT Pay:"
        ' 
        ' txtRegularPay
        ' 
        txtRegularPay.Font = New Font("Century Gothic", 9F)
        txtRegularPay.Location = New Point(20, 101)
        txtRegularPay.Margin = New Padding(4, 5, 4, 5)
        txtRegularPay.Name = "txtRegularPay"
        txtRegularPay.Size = New Size(166, 30)
        txtRegularPay.TabIndex = 25
        ' 
        ' txtOTPay
        ' 
        txtOTPay.Font = New Font("Century Gothic", 9F)
        txtOTPay.Location = New Point(202, 101)
        txtOTPay.Margin = New Padding(4, 5, 4, 5)
        txtOTPay.Name = "txtOTPay"
        txtOTPay.Size = New Size(165, 30)
        txtOTPay.TabIndex = 24
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Century Gothic", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label18.Location = New Point(383, 64)
        Label18.Margin = New Padding(4, 0, 4, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(110, 23)
        Label18.TabIndex = 29
        Label18.Text = "Gross Pay:"
        ' 
        ' txtGrossPay
        ' 
        txtGrossPay.Font = New Font("Century Gothic", 9F)
        txtGrossPay.Location = New Point(383, 101)
        txtGrossPay.Margin = New Padding(4, 5, 4, 5)
        txtGrossPay.Name = "txtGrossPay"
        txtGrossPay.Size = New Size(165, 30)
        txtGrossPay.TabIndex = 28
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Panel4.Controls.Add(Label8)
        Panel4.Controls.Add(Label3)
        Panel4.Controls.Add(txtTax)
        Panel4.Controls.Add(Label12)
        Panel4.Controls.Add(txtSSS)
        Panel4.Controls.Add(Label2)
        Panel4.Controls.Add(Label13)
        Panel4.Controls.Add(Label11)
        Panel4.Controls.Add(txtPagibig)
        Panel4.Controls.Add(txtPhilhealth)
        Panel4.Controls.Add(txtTotalDeductions)
        Panel4.Location = New Point(608, 65)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(565, 297)
        Panel4.TabIndex = 42
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label8.Location = New Point(223, 14)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(141, 23)
        Label8.TabIndex = 52
        Label8.Text = "WORK HOURS"
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Panel5.Controls.Add(Label19)
        Panel5.Controls.Add(txtGrossPay)
        Panel5.Controls.Add(Label18)
        Panel5.Controls.Add(txtRegularPay)
        Panel5.Controls.Add(Label4)
        Panel5.Controls.Add(Label15)
        Panel5.Controls.Add(txtOTPay)
        Panel5.Location = New Point(608, 368)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(565, 176)
        Panel5.TabIndex = 43
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label19.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label19.Location = New Point(215, 12)
        Label19.Margin = New Padding(4, 0, 4, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(133, 23)
        Label19.TabIndex = 52
        Label19.Text = "DEDUCTIONS"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(Label16)
        Panel3.Controls.Add(Label1)
        Panel3.Controls.Add(Label17)
        Panel3.Controls.Add(cboEmployee)
        Panel3.Controls.Add(dtpPeriodEnd)
        Panel3.Controls.Add(txtEmployeeName)
        Panel3.Controls.Add(dtpPeriodStart)
        Panel3.Controls.Add(Label6)
        Panel3.Location = New Point(31, 65)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(562, 297)
        Panel3.TabIndex = 44
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label7.Location = New Point(152, 14)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(252, 23)
        Label7.TabIndex = 51
        Label7.Text = "EMPLOYEE INFORMATION"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(219), CByte(233), CByte(250))
        Panel1.Location = New Point(-1, -6)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1420, 19)
        Panel1.TabIndex = 45
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Century Gothic", 10F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label20.ForeColor = SystemColors.ButtonHighlight
        Label20.Location = New Point(43, 28)
        Label20.Name = "Label20"
        Label20.Size = New Size(231, 23)
        Label20.TabIndex = 0
        Label20.Text = "PAYROLL CALCULATOR"
        ' 
        ' frmPayroll
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        ClientSize = New Size(1417, 1020)
        Controls.Add(Label20)
        Controls.Add(Panel1)
        Controls.Add(Panel3)
        Controls.Add(Panel5)
        Controls.Add(Panel4)
        Controls.Add(Panel2)
        Controls.Add(lvPayrollHistory)
        Controls.Add(btnSave)
        Controls.Add(btnCalculate)
        Controls.Add(Label10)
        Controls.Add(btnClear)
        Controls.Add(txtNetPay)
        Margin = New Padding(4, 5, 4, 5)
        Name = "frmPayroll"
        Text = "frmPayroll"
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtHoursWorked As TextBox
    Friend WithEvents txtTax As TextBox
    Friend WithEvents txtTotalDeductions As TextBox
    Friend WithEvents txtNetPay As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPhilhealth As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtSSS As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtPagibig As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents lvPayrollHistory As ListView
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents dtpPeriodEnd As DateTimePicker
    Friend WithEvents dtpPeriodStart As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtEmployeeName As TextBox
    Friend WithEvents cboEmployee As ComboBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label14 As Label
    Friend WithEvents txtOTHours As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtGrossPay As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtRegularPay As TextBox
    Friend WithEvents txtOTPay As TextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label20 As Label
End Class
