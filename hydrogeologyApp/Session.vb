Imports MySqlConnector

Public Module Session
    Public CurrentConnection As DbConnection
    Public CurrentUser As String
    Public CurrentPassword As String
    Public ConnectionString As String

    ' Fonction unique et centralisée pour toute l'application
    Public Function OpenConn() As MySqlConnection
        Dim activeCs As String = If(Not String.IsNullOrEmpty(ConnectionString),
                                    ConnectionString,
                                    "Server=localhost;Port=3306;Database=climsoft_hydrogeology;User ID=root;Password=;CharSet=utf8mb4;")
        Dim cn As New MySqlConnection(activeCs)
        cn.Open()
        Return cn
    End Function
End Module
