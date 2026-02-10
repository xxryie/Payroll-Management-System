Public Class frmMain

    Private currentChild As Form = Nothing
    Private LoggedInUsername As String
    Private LoggedInRole As String

    Public Sub New(username As String, role As String)
        InitializeComponent()
        LoggedInUsername = username
        LoggedInRole = role
    End Sub

    Private Sub OpenChildForm(child As Form)
        If currentChild IsNot Nothing Then
            currentChild.Close()
        End If

        currentChild = child
        child.TopLevel = False
        child.FormBorderStyle = FormBorderStyle.None
        child.Dock = DockStyle.Fill

        panelMenu.Controls.Clear()
        panelMenu.Controls.Add(child)
        child.Show()
    End Sub

    Private Sub btnPayroll_Click(sender As Object, e As EventArgs) Handles btnPayroll.Click
        If btnPayroll.Enabled Then OpenChildForm(New frmPayroll)
    End Sub

    Private Sub btnEmployees_Click(sender As Object, e As EventArgs) Handles btnEmployees.Click
        If btnEmployees.Enabled Then OpenChildForm(New frmEmployees)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Button1.Enabled Then OpenChildForm(New UserManagement)
    End Sub

    Private Sub ApplyRolePermissions()
        DisableButton(btnEmployees)
        DisableButton(btnPayroll)
        DisableButton(Button1)

        Select Case LoggedInRole.ToLower()
            Case "admin"
                EnableButton(btnEmployees)
                EnableButton(btnPayroll)
                EnableButton(Button1)
            Case "accounting"
                EnableButton(btnPayroll)
            Case "hr"
                EnableButton(btnEmployees)
        End Select
    End Sub

    Private Sub DisableButton(btn As Button)
        btn.Enabled = False
        btn.BackColor = Color.DimGray ' 
        btn.ForeColor = Color.DarkGray
    End Sub

    Private Sub EnableButton(btn As Button)
        btn.Enabled = True
        btn.BackColor = Color.FromArgb(0, 120, 215)
        btn.ForeColor = Color.White
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblUser.Text = "Logged in as: " & LoggedInUsername
        ApplyRolePermissions()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MsgBox("Are you sure you want to logout?", vbYesNo) = vbYes Then
            Me.Close()
            frmLogin.Show()
        End If
    End Sub

    Private Sub panelMenu_Paint(sender As Object, e As PaintEventArgs) Handles panelMenu.Paint

    End Sub
End Class