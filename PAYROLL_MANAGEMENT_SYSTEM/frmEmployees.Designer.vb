<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEmployees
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
        txtEmployeeID = New TextBox()
        txtLastName = New TextBox()
        txtFirstName = New TextBox()
        Panel1 = New Panel()
        dtpDOB = New DateTimePicker()
        cboGender = New ComboBox()
        Label12 = New Label()
        Label11 = New Label()
        txtContactNumber = New TextBox()
        Label10 = New Label()
        txtAge = New TextBox()
        Label9 = New Label()
        Label8 = New Label()
        txtEmail = New TextBox()
        cboPosition = New ComboBox()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        lblFirstName = New Label()
        dtpDateHired = New DateTimePicker()
        txtHourlyRate = New TextBox()
        txtDailyRate = New TextBox()
        ListView1 = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        ColumnHeader6 = New ColumnHeader()
        ColumnHeader7 = New ColumnHeader()
        btnAdd = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        Panel2 = New Panel()
        Label20 = New Label()
        Panel3 = New Panel()
        Label7 = New Label()
        btnUpdate = New Button()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.Font = New Font("Century Gothic", 9F)
        txtEmployeeID.Location = New Point(192, 82)
        txtEmployeeID.Margin = New Padding(4, 5, 4, 5)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.Size = New Size(264, 30)
        txtEmployeeID.TabIndex = 0
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Century Gothic", 9F)
        txtLastName.Location = New Point(192, 183)
        txtLastName.Margin = New Padding(4, 5, 4, 5)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(264, 30)
        txtLastName.TabIndex = 1
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Font = New Font("Century Gothic", 9F)
        txtFirstName.Location = New Point(192, 135)
        txtFirstName.Margin = New Padding(4, 5, 4, 5)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(264, 30)
        txtFirstName.TabIndex = 2
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        Panel1.Controls.Add(btnUpdate)
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(Panel3)
        Panel1.Controls.Add(Label20)
        Panel1.Controls.Add(btnDelete)
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(btnAdd)
        Panel1.Location = New Point(-20, -12)
        Panel1.Margin = New Padding(4, 5, 4, 5)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1454, 568)
        Panel1.TabIndex = 3
        ' 
        ' dtpDOB
        ' 
        dtpDOB.Font = New Font("Century Gothic", 9F)
        dtpDOB.Location = New Point(663, 86)
        dtpDOB.Margin = New Padding(4, 5, 4, 5)
        dtpDOB.Name = "dtpDOB"
        dtpDOB.Size = New Size(265, 30)
        dtpDOB.TabIndex = 26
        ' 
        ' cboGender
        ' 
        cboGender.Font = New Font("Century Gothic", 9F)
        cboGender.FormattingEnabled = True
        cboGender.Location = New Point(663, 132)
        cboGender.Margin = New Padding(4, 5, 4, 5)
        cboGender.Name = "cboGender"
        cboGender.Size = New Size(265, 29)
        cboGender.TabIndex = 25
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label12.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label12.Location = New Point(516, 136)
        Label12.Margin = New Padding(4, 0, 4, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(90, 23)
        Label12.TabIndex = 24
        Label12.Text = "Gender:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label11.Location = New Point(41, 331)
        Label11.Margin = New Padding(4, 0, 4, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(167, 21)
        Label11.TabIndex = 23
        Label11.Text = "Contact Number:"
        ' 
        ' txtContactNumber
        ' 
        txtContactNumber.Font = New Font("Century Gothic", 9F)
        txtContactNumber.Location = New Point(213, 326)
        txtContactNumber.Margin = New Padding(4, 5, 4, 5)
        txtContactNumber.Name = "txtContactNumber"
        txtContactNumber.Size = New Size(244, 30)
        txtContactNumber.TabIndex = 22
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Century Gothic", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label10.Location = New Point(968, 84)
        Label10.Margin = New Padding(4, 0, 4, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(52, 21)
        Label10.TabIndex = 21
        Label10.Text = "Age:"
        ' 
        ' txtAge
        ' 
        txtAge.Font = New Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAge.Location = New Point(1041, 84)
        txtAge.Margin = New Padding(4, 5, 4, 5)
        txtAge.Name = "txtAge"
        txtAge.Size = New Size(87, 30)
        txtAge.TabIndex = 20
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label9.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label9.Location = New Point(517, 88)
        Label9.Margin = New Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(138, 23)
        Label9.TabIndex = 19
        Label9.Text = "Date of Birth:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label8.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label8.Location = New Point(50, 234)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(66, 23)
        Label8.TabIndex = 17
        Label8.Text = "Email:"
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Century Gothic", 9F)
        txtEmail.Location = New Point(191, 231)
        txtEmail.Margin = New Padding(4, 5, 4, 5)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(265, 30)
        txtEmail.TabIndex = 16
        ' 
        ' cboPosition
        ' 
        cboPosition.Font = New Font("Century Gothic", 9F)
        cboPosition.FormattingEnabled = True
        cboPosition.Location = New Point(191, 279)
        cboPosition.Margin = New Padding(4, 5, 4, 5)
        cboPosition.Name = "cboPosition"
        cboPosition.Size = New Size(265, 29)
        cboPosition.TabIndex = 14
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label6.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label6.Location = New Point(47, 84)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(137, 23)
        Label6.TabIndex = 13
        Label6.Text = "Employee ID:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label5.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label5.Location = New Point(517, 282)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(122, 23)
        Label5.TabIndex = 12
        Label5.Text = "Date Hired:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label4.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label4.Location = New Point(516, 235)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(127, 23)
        Label4.TabIndex = 11
        Label4.Text = "Hourly Rate:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label3.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label3.Location = New Point(516, 187)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(111, 23)
        Label3.TabIndex = 10
        Label3.Text = "Daily Rate"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label2.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label2.Location = New Point(46, 285)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(89, 23)
        Label2.TabIndex = 9
        Label2.Text = "Position:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        Label1.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label1.Location = New Point(47, 185)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(120, 23)
        Label1.TabIndex = 8
        Label1.Text = "Last Name:"
        ' 
        ' lblFirstName
        ' 
        lblFirstName.AutoSize = True
        lblFirstName.Font = New Font("Century Gothic", 10F, FontStyle.Italic)
        lblFirstName.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        lblFirstName.Location = New Point(45, 138)
        lblFirstName.Margin = New Padding(4, 0, 4, 0)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(117, 23)
        lblFirstName.TabIndex = 7
        lblFirstName.Text = "First Name:"
        ' 
        ' dtpDateHired
        ' 
        dtpDateHired.Font = New Font("Century Gothic", 9F)
        dtpDateHired.Location = New Point(663, 275)
        dtpDateHired.Margin = New Padding(4, 5, 4, 5)
        dtpDateHired.Name = "dtpDateHired"
        dtpDateHired.Size = New Size(265, 30)
        dtpDateHired.TabIndex = 6
        ' 
        ' txtHourlyRate
        ' 
        txtHourlyRate.Font = New Font("Century Gothic", 9F)
        txtHourlyRate.Location = New Point(663, 228)
        txtHourlyRate.Margin = New Padding(4, 5, 4, 5)
        txtHourlyRate.Name = "txtHourlyRate"
        txtHourlyRate.Size = New Size(265, 30)
        txtHourlyRate.TabIndex = 5
        ' 
        ' txtDailyRate
        ' 
        txtDailyRate.Font = New Font("Century Gothic", 9F)
        txtDailyRate.Location = New Point(663, 180)
        txtDailyRate.Margin = New Padding(4, 5, 4, 5)
        txtDailyRate.Name = "txtDailyRate"
        txtDailyRate.Size = New Size(265, 30)
        txtDailyRate.TabIndex = 4
        ' 
        ' ListView1
        ' 
        ListView1.BackColor = Color.FromArgb(CByte(219), CByte(233), CByte(250))
        ListView1.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5, ColumnHeader6, ColumnHeader7})
        ListView1.Font = New Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ListView1.FullRowSelect = True
        ListView1.GridLines = True
        ListView1.Location = New Point(10, 566)
        ListView1.Margin = New Padding(4, 5, 4, 5)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(1408, 467)
        ListView1.TabIndex = 4
        ListView1.UseCompatibleStateImageBehavior = False
        ListView1.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "Employee ID"
        ColumnHeader1.Width = 100
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "First Name"
        ColumnHeader2.Width = 120
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Last Name"
        ColumnHeader3.Width = 120
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "Position"
        ColumnHeader4.Width = 100
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "Daily Rate"
        ColumnHeader5.Width = 100
        ' 
        ' ColumnHeader6
        ' 
        ColumnHeader6.Text = "Hourly Rate"
        ColumnHeader6.Width = 100
        ' 
        ' ColumnHeader7
        ' 
        ColumnHeader7.Text = "Date Hired"
        ColumnHeader7.Width = 120
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        btnAdd.Font = New Font("Century Gothic", 12F, FontStyle.Bold)
        btnAdd.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        btnAdd.Location = New Point(260, 501)
        btnAdd.Margin = New Padding(4, 5, 4, 5)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(238, 48)
        btnAdd.TabIndex = 5
        btnAdd.Text = "Add Employee"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        btnDelete.Font = New Font("Century Gothic", 12F, FontStyle.Bold)
        btnDelete.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        btnDelete.Location = New Point(523, 501)
        btnDelete.Margin = New Padding(4, 5, 4, 5)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(257, 48)
        btnDelete.TabIndex = 7
        btnDelete.Text = "Remove Employee"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        btnClear.Font = New Font("Century Gothic", 12F, FontStyle.Bold)
        btnClear.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        btnClear.Location = New Point(1011, 501)
        btnClear.Margin = New Padding(4, 5, 4, 5)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(183, 48)
        btnClear.TabIndex = 8
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(219), CByte(233), CByte(250))
        Panel2.Location = New Point(18, 5)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1420, 19)
        Panel2.TabIndex = 46
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Century Gothic", 10F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label20.ForeColor = SystemColors.ButtonHighlight
        Label20.Location = New Point(56, 37)
        Label20.Name = "Label20"
        Label20.Size = New Size(254, 23)
        Label20.TabIndex = 47
        Label20.Text = "EMPLOYEE MANAGEMENT"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(txtEmployeeID)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(cboGender)
        Panel3.Controls.Add(dtpDateHired)
        Panel3.Controls.Add(Label4)
        Panel3.Controls.Add(Label12)
        Panel3.Controls.Add(Label3)
        Panel3.Controls.Add(txtHourlyRate)
        Panel3.Controls.Add(dtpDOB)
        Panel3.Controls.Add(Label2)
        Panel3.Controls.Add(txtDailyRate)
        Panel3.Controls.Add(Label11)
        Panel3.Controls.Add(txtFirstName)
        Panel3.Controls.Add(txtLastName)
        Panel3.Controls.Add(cboPosition)
        Panel3.Controls.Add(txtContactNumber)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(Label10)
        Panel3.Controls.Add(lblFirstName)
        Panel3.Controls.Add(txtEmail)
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(txtAge)
        Panel3.Controls.Add(Label1)
        Panel3.Location = New Point(134, 80)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1186, 396)
        Panel3.TabIndex = 9
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Gothic", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        Label7.Location = New Point(476, 18)
        Label7.Name = "Label7"
        Label7.Size = New Size(252, 23)
        Label7.TabIndex = 27
        Label7.Text = "EMPLOYEE INFORMATION"
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        btnUpdate.Font = New Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUpdate.ForeColor = Color.FromArgb(CByte(245), CByte(247), CByte(251))
        btnUpdate.Location = New Point(806, 501)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(179, 48)
        btnUpdate.TabIndex = 48
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' frmEmployees
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        ClientSize = New Size(1417, 1047)
        Controls.Add(ListView1)
        Controls.Add(Panel1)
        Margin = New Padding(4, 5, 4, 5)
        Name = "frmEmployees"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmEmployees"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblFirstName As Label
    Friend WithEvents dtpDateHired As DateTimePicker
    Friend WithEvents txtHourlyRate As TextBox
    Friend WithEvents txtDailyRate As TextBox
    Friend WithEvents ListView1 As ListView
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents cboPosition As ComboBox
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents ColumnHeader7 As ColumnHeader
    Friend WithEvents Label10 As Label
    Friend WithEvents txtAge As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtContactNumber As TextBox
    Friend WithEvents cboGender As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label20 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents btnUpdate As Button
End Class
