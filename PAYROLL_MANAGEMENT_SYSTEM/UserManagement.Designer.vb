<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UserManagement
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        txtEmployeeNumber = New TextBox()
        Label2 = New Label()
        Label9 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        cboRole = New ComboBox()
        btnAdd = New Button()
        ListView1 = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        ColumnHeader5 = New ColumnHeader()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        cboStatus = New ComboBox()
        Panel1 = New Panel()
        Panel2 = New Panel()
        SuspendLayout()
        ' 
        ' txtEmployeeNumber
        ' 
        txtEmployeeNumber.Location = New Point(702, 105)
        txtEmployeeNumber.Name = "txtEmployeeNumber"
        txtEmployeeNumber.ReadOnly = True
        txtEmployeeNumber.Size = New Size(236, 23)
        txtEmployeeNumber.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 20.25F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(351, 25)
        Label2.Name = "Label2"
        Label2.Size = New Size(297, 31)
        Label2.TabIndex = 2
        Label2.Text = "USER MANAGEMENT"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Label9.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(702, 157)
        Label9.Name = "Label9"
        Label9.Size = New Size(110, 15)
        Label9.TabIndex = 39
        Label9.Text = "Account Status:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Label6.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(702, 234)
        Label6.Name = "Label6"
        Label6.Size = New Size(78, 15)
        Label6.TabIndex = 36
        Label6.Text = "Username:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Label5.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(702, 310)
        Label5.Name = "Label5"
        Label5.Size = New Size(75, 15)
        Label5.TabIndex = 35
        Label5.Text = "Password:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Label4.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(702, 374)
        Label4.Name = "Label4"
        Label4.Size = New Size(40, 15)
        Label4.TabIndex = 34
        Label4.Text = "Role:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Label3.Font = New Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(702, 87)
        Label3.Name = "Label3"
        Label3.Size = New Size(130, 15)
        Label3.TabIndex = 33
        Label3.Text = "Employee Number:"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(702, 252)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(236, 23)
        txtUsername.TabIndex = 32
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(702, 328)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(236, 23)
        txtPassword.TabIndex = 26
        ' 
        ' cboRole
        ' 
        cboRole.Font = New Font("Times New Roman", 9F, FontStyle.Bold)
        cboRole.FormattingEnabled = True
        cboRole.Items.AddRange(New Object() {"""hr"", ""accounting"", ""admin"""})
        cboRole.Location = New Point(702, 392)
        cboRole.Name = "cboRole"
        cboRole.Size = New Size(236, 23)
        cboRole.TabIndex = 41
        ' 
        ' btnAdd
        ' 
        btnAdd.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        btnAdd.Location = New Point(679, 463)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(128, 29)
        btnAdd.TabIndex = 42
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' ListView1
        ' 
        ListView1.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4, ColumnHeader5})
        ListView1.Font = New Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ListView1.FullRowSelect = True
        ListView1.GridLines = True
        ListView1.Location = New Point(28, 96)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(564, 442)
        ListView1.TabIndex = 43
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
        ColumnHeader2.Text = "username"
        ColumnHeader2.Width = 120
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "password_hash"
        ColumnHeader3.Width = 100
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "role"
        ColumnHeader4.Width = 100
        ' 
        ' ColumnHeader5
        ' 
        ColumnHeader5.Text = "account_status"
        ColumnHeader5.Width = 100
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        btnUpdate.Location = New Point(679, 509)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(128, 29)
        btnUpdate.TabIndex = 44
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        btnDelete.Location = New Point(827, 509)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(128, 29)
        btnDelete.TabIndex = 45
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        btnClear.Location = New Point(827, 463)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(128, 29)
        btnClear.TabIndex = 46
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' cboStatus
        ' 
        cboStatus.Font = New Font("Times New Roman", 9F, FontStyle.Bold)
        cboStatus.FormattingEnabled = True
        cboStatus.Items.AddRange(New Object() {"""active"", ""inactive"", ""suspended"""})
        cboStatus.Location = New Point(702, 185)
        cboStatus.Name = "cboStatus"
        cboStatus.Size = New Size(236, 23)
        cboStatus.TabIndex = 47
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Panel1.Location = New Point(689, 82)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(262, 363)
        Panel1.TabIndex = 48
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(33), CByte(109), CByte(161))
        Panel2.Location = New Point(12, 82)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(598, 487)
        Panel2.TabIndex = 49
        ' 
        ' UserManagement
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(30), CByte(58), CByte(138))
        ClientSize = New Size(992, 612)
        Controls.Add(cboStatus)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(ListView1)
        Controls.Add(btnAdd)
        Controls.Add(cboRole)
        Controls.Add(Label9)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(txtUsername)
        Controls.Add(txtPassword)
        Controls.Add(Label2)
        Controls.Add(txtEmployeeNumber)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Name = "UserManagement"
        Text = "UserManagement"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtEmployeeNumber As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents ListView1 As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
End Class
