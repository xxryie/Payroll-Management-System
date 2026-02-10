<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Label1 = New Label()
        btnPayroll = New Button()
        btnEmployees = New Button()
        panelMenu = New Panel()
        lblUser = New Label()
        btnLogout = New Button()
        Button1 = New Button()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(7, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(251, 22)
        Label1.TabIndex = 0
        Label1.Text = "PAYROLL MANAGEMENT "
        ' 
        ' btnPayroll
        ' 
        btnPayroll.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPayroll.Location = New Point(12, 114)
        btnPayroll.Name = "btnPayroll"
        btnPayroll.Size = New Size(246, 47)
        btnPayroll.TabIndex = 1
        btnPayroll.Text = "Payroll"
        btnPayroll.UseVisualStyleBackColor = True
        ' 
        ' btnEmployees
        ' 
        btnEmployees.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnEmployees.Location = New Point(12, 209)
        btnEmployees.Name = "btnEmployees"
        btnEmployees.Size = New Size(246, 45)
        btnEmployees.TabIndex = 3
        btnEmployees.Text = "Employees"
        btnEmployees.UseVisualStyleBackColor = True
        ' 
        ' panelMenu
        ' 
        panelMenu.BackColor = SystemColors.ActiveCaptionText
        panelMenu.Dock = DockStyle.Right
        panelMenu.Location = New Point(264, 0)
        panelMenu.Name = "panelMenu"
        panelMenu.Size = New Size(1008, 547)
        panelMenu.TabIndex = 4
        ' 
        ' lblUser
        ' 
        lblUser.AutoSize = True
        lblUser.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUser.Location = New Point(12, 521)
        lblUser.Name = "lblUser"
        lblUser.Size = New Size(13, 17)
        lblUser.TabIndex = 6
        lblUser.Text = "-"
        ' 
        ' btnLogout
        ' 
        btnLogout.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogout.Location = New Point(70, 409)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(133, 39)
        btnLogout.TabIndex = 7
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(12, 294)
        Button1.Name = "Button1"
        Button1.Size = New Size(246, 51)
        Button1.TabIndex = 8
        Button1.Text = "User Management"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(80, 54)
        Label2.Name = "Label2"
        Label2.Size = New Size(89, 22)
        Label2.TabIndex = 9
        Label2.Text = "SYSTEM"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1272, 547)
        Controls.Add(Label2)
        Controls.Add(Button1)
        Controls.Add(btnLogout)
        Controls.Add(lblUser)
        Controls.Add(panelMenu)
        Controls.Add(btnEmployees)
        Controls.Add(btnPayroll)
        Controls.Add(Label1)
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmMain"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnPayroll As Button
    Friend WithEvents btnEmployees As Button
    Friend WithEvents panelMenu As Panel
    Friend WithEvents lblUser As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
End Class
