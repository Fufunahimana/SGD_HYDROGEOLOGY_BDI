Imports System.IO
Imports System.Text.Json

Public Class ConnectionManager

    ' Fichier dans AppData de l'utilisateur (toujours accessible en écriture)
    Private Shared ReadOnly FilePath As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "hydrogeologyApp", "connections.json")

    Public Shared Function Load() As List(Of DbConnection)
        Try
            If File.Exists(FilePath) Then
                Dim json As String = File.ReadAllText(FilePath)
                Dim list = JsonSerializer.Deserialize(Of List(Of DbConnection))(json)
                If list IsNot Nothing Then Return list
            End If
        Catch ex As Exception
            MessageBox.Show("Erreur de lecture : " & ex.Message)
        End Try

        ' Première utilisation : connexion par défaut
        Dim defaults As New List(Of DbConnection)
        defaults.Add(New DbConnection With {
            .Name = "hydrogeology",
            .Server = "localhost",
            .Database = "climsoft_hydrogeology",
            .Port = 3306,
            .IsDefault = True
        })
        Return defaults
    End Function

    Public Shared Sub Save(connections As List(Of DbConnection))
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath))
        Dim options As New JsonSerializerOptions With {.WriteIndented = True}
        File.WriteAllText(FilePath, JsonSerializer.Serialize(connections, options))
    End Sub

    Public Shared Function BuildConnectionString(c As DbConnection, user As String, password As String) As String
        Return $"Server={c.Server};Port={c.Port};Database={c.Database};Uid={user};Pwd={password};"
    End Function

End Class
