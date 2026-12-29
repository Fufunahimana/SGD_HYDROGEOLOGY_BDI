Imports System.IO
Imports MySqlConnector

' =====================================================================
'  Documents des points d'eau : stockés dans la base (table water_point_document)
'  Un document par point d'eau. Le nom du fichier est aussi recopié dans
'  water_point.document (varchar 50), comme avant.
' =====================================================================
Public Class DocInfo
    Public Property FileName As String
    Public Property MimeType As String
    Public Property Content As Byte()
    Public Property UploadedBy As String
    Public Property UploadedDate As DateTime
End Class

Public Module DocData

    Public Const DocTable As String = "water_point_document"
    Public Const MaxDocBytes As Integer = 10 * 1024 * 1024     ' 10 Mo (le défaut MariaDB max_allowed_packet est 16 Mo)

    ' Seuls ces formats sont acceptés (pas d'exécutables ni de scripts)
    Public ReadOnly AllowedExt As String() = {".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
                                              ".txt", ".csv", ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tif", ".tiff"}

    Public Function IsAllowedExt(fileName As String) As Boolean
        Dim ext = Path.GetExtension(fileName).ToLowerInvariant()
        Return Array.IndexOf(AllowedExt, ext) >= 0
    End Function

    Public Function MimeFor(fileName As String) As String
        Select Case Path.GetExtension(fileName).ToLowerInvariant()
            Case ".pdf" : Return "application/pdf"
            Case ".doc" : Return "application/msword"
            Case ".docx" : Return "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            Case ".xls" : Return "application/vnd.ms-excel"
            Case ".xlsx" : Return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            Case ".ppt" : Return "application/vnd.ms-powerpoint"
            Case ".pptx" : Return "application/vnd.openxmlformats-officedocument.presentationml.presentation"
            Case ".txt" : Return "text/plain"
            Case ".csv" : Return "text/csv"
            Case ".jpg", ".jpeg" : Return "image/jpeg"
            Case ".png" : Return "image/png"
            Case ".gif" : Return "image/gif"
            Case ".bmp" : Return "image/bmp"
            Case ".tif", ".tiff" : Return "image/tiff"
            Case Else : Return "application/octet-stream"
        End Select
    End Function

    ''' <summary>Enregistre (ou remplace) le document d'un point d'eau.</summary>
    Public Sub SaveDocument(idWp As String, idColline As Integer, filePath As String, uploadedBy As String)
        If Not File.Exists(filePath) Then Throw New FileNotFoundException("Fichier introuvable : " & filePath)
        If Not IsAllowedExt(filePath) Then Throw New InvalidOperationException("Format de fichier non autorisé : " & Path.GetExtension(filePath))
        Dim size = New FileInfo(filePath).Length
        If size > MaxDocBytes Then Throw New InvalidOperationException("Document trop volumineux (maximum " & (MaxDocBytes \ 1048576) & " Mo).")

        Dim bytes = File.ReadAllBytes(filePath)
        Dim fn = Path.GetFileName(filePath)
        If fn.Length > 255 Then fn = fn.Substring(fn.Length - 255)

        Dim sql = $"INSERT INTO {DocTable} (id_wp, id_colline, file_name, mime_type, file_size, content, uploaded_by, uploaded_date) " &
                  "VALUES (@id, @c, @fn, @mime, @sz, @content, @by, NOW()) " &
                  "ON DUPLICATE KEY UPDATE file_name = VALUES(file_name), mime_type = VALUES(mime_type), " &
                  "file_size = VALUES(file_size), content = VALUES(content), uploaded_by = VALUES(uploaded_by), uploaded_date = NOW()"
        Using conn = OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idWp)
                cmd.Parameters.AddWithValue("@c", idColline)
                cmd.Parameters.AddWithValue("@fn", fn)
                cmd.Parameters.AddWithValue("@mime", MimeFor(fn))
                cmd.Parameters.AddWithValue("@sz", CInt(size))
                cmd.Parameters.Add("@content", MySqlDbType.LongBlob).Value = bytes
                cmd.Parameters.AddWithValue("@by", If(String.IsNullOrWhiteSpace(uploadedBy), CObj(DBNull.Value), uploadedBy))
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ''' <summary>Lit le document d'un point d'eau (Nothing s'il n'y en a pas).</summary>
    Public Function GetDocument(idWp As String, idColline As Integer) As DocInfo
        Dim sql = $"SELECT file_name, mime_type, content, uploaded_by, uploaded_date FROM {DocTable} WHERE id_wp = @id AND id_colline = @c"
        Using conn = OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", idWp)
                cmd.Parameters.AddWithValue("@c", idColline)
                Using r = cmd.ExecuteReader()
                    If Not r.Read() Then Return Nothing
                    Return New DocInfo With {
                        .FileName = Convert.ToString(r.GetValue(0)),
                        .MimeType = If(r.IsDBNull(1), "", Convert.ToString(r.GetValue(1))),
                        .Content = r.GetFieldValue(Of Byte())(2),
                        .UploadedBy = If(r.IsDBNull(3), "", Convert.ToString(r.GetValue(3))),
                        .UploadedDate = If(r.IsDBNull(4), DateTime.MinValue, r.GetDateTime(4))
                    }
                End Using
            End Using
        End Using
    End Function

End Module
