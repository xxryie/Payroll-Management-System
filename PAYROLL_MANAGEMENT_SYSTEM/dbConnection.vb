Imports Mysql.Data.MysqlClient
Module dbConnection
    Public con As New MySqlConnection
    Public cmd As MySqlCommand
    Public dr As MySqlDataReader
    Public sql As String

    Public Sub connection()
        con.Close()
        con.ConnectionString = "server=localhost;user=root;password=;database=payroll_systemdb"
        con.Open()
        'MsgBox("Connection Success!", MsgBoxStyle.Information)
    End Sub


End Module
