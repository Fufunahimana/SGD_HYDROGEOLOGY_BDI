Public Class DbConnection
    Public Property Name As String
    Public Property Server As String
    Public Property Database As String
    Public Property Port As Integer = 3306
    Public Property IsDefault As Boolean

    Public Overrides Function ToString() As String
        Return Name   ' pour que le ComboBox affiche le nom
    End Function

End Class
