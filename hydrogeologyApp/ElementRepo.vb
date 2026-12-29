Imports System.Globalization
Imports MySqlConnector

' =====================================================================================
' Accès à la table climsoft_hydrogeology.element_details
' (utilisé par frmMetaData [onglet Element] et par frmElementDetails)
' =====================================================================================

Public Class ElementRec
    Public Property Id As Integer
    Public Property Name As String = ""
    Public Property Code As String = ""
    Public Property TypeElement As String = ""
    Public Property ClasseElement As String = ""
    Public Property Scale As Decimal?
    Public Property Unit As String = ""
    Public Property ValueType As String = ""
    Public Property LowerLimit As Decimal?
    Public Property UpperLimit As String = ""        ' varchar(50) dans la table
    Public Property Description As String = ""
End Class

Public Class ElementItem
    Public Property Id As Integer
    Public Property Name As String = ""
    Public ReadOnly Property IdText As String
        Get
            Return Id.ToString(CultureInfo.InvariantCulture)
        End Get
    End Property
    Public Overrides Function ToString() As String
        Return Id & " - " & Name
    End Function
End Class

Public Module ElementRepo

    ' ------------------------------------------------------------ outils
    Private Function DbVal(s As String) As Object
        If String.IsNullOrWhiteSpace(s) Then Return DBNull.Value
        Return s.Trim()
    End Function

    Private Function DbDec(d As Decimal?) As Object
        If d.HasValue Then Return d.Value
        Return DBNull.Value
    End Function

    Public Function TryDec(s As String, ByRef v As Decimal) As Boolean
        Return Decimal.TryParse(s.Trim().Replace(","c, "."c), NumberStyles.Float, CultureInfo.InvariantCulture, v)
    End Function

    Private Function RdStr(r As MySqlDataReader, name As String) As String
        Dim i As Integer = r.GetOrdinal(name)
        If r.IsDBNull(i) Then Return ""
        Return Convert.ToString(r.GetValue(i), CultureInfo.InvariantCulture)
    End Function

    Private Function RdDec(r As MySqlDataReader, name As String) As Decimal?
        Dim i As Integer = r.GetOrdinal(name)
        If r.IsDBNull(i) Then Return Nothing
        Return r.GetDecimal(i)
    End Function

    ' ------------------------------------------------------------ lecture
    Public Function GetItems() As List(Of ElementItem)
        Dim l As New List(Of ElementItem)
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand("SELECT id_element, IFNULL(name_element,'') FROM element_details ORDER BY name_element", cn)
                Using r As MySqlDataReader = cmd.ExecuteReader()
                    While r.Read()
                        l.Add(New ElementItem With {.Id = r.GetInt32(0), .Name = r.GetString(1)})
                    End While
                End Using
            End Using
        End Using
        Return l
    End Function

    Public Function GetById(id As Integer) As ElementRec
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand("SELECT * FROM element_details WHERE id_element=@id", cn)
                cmd.Parameters.AddWithValue("@id", id)
                Using r As MySqlDataReader = cmd.ExecuteReader()
                    If Not r.Read() Then Return Nothing
                    Return New ElementRec With {
                        .Id = r.GetInt32(r.GetOrdinal("id_element")),
                        .Name = RdStr(r, "name_element"),
                        .Code = RdStr(r, "code_element"),
                        .TypeElement = RdStr(r, "type_element"),
                        .ClasseElement = RdStr(r, "classe_element"),
                        .Scale = RdDec(r, "scale"),
                        .Unit = RdStr(r, "unit"),
                        .ValueType = RdStr(r, "value_type"),
                        .LowerLimit = RdDec(r, "lower_limit"),
                        .UpperLimit = RdStr(r, "upper_limit"),
                        .Description = RdStr(r, "description")
                    }
                End Using
            End Using
        End Using
    End Function

    ''' <summary>Valeurs distinctes d'une colonne (type_element ou classe_element) pour remplir les listes.</summary>
    Public Function DistinctValues(column As String) As List(Of String)
        If column <> "type_element" AndAlso column <> "classe_element" Then Throw New ArgumentException("Colonne non autorisée")
        Dim l As New List(Of String)
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand("SELECT DISTINCT " & column & " FROM element_details WHERE " & column &
                                          " IS NOT NULL AND " & column & " <> '' ORDER BY 1", cn)
                Using r As MySqlDataReader = cmd.ExecuteReader()
                    While r.Read()
                        l.Add(r.GetString(0))
                    End While
                End Using
            End Using
        End Using
        Return l
    End Function

    ''' <summary>Tableau pour la liste (frmElementDetails), filtré par ID et/ou nom.</summary>
    Public Function GetTable(idFilter As String, nameFilter As String) As DataTable
        Dim dt As New DataTable()
        Dim sql As String =
            "SELECT id_element AS `ID`, code_element AS `Abbreviation`, name_element AS `Name`, type_element AS `Type`, " &
            "classe_element AS `Element Class`, `scale` AS `Scale`, unit AS `Unit`, lower_limit AS `Lower limit`, " &
            "upper_limit AS `Upper limit`, value_type AS `Value type`, description AS `Description` " &
            "FROM element_details " &
            "WHERE CAST(id_element AS CHAR) LIKE @id AND IFNULL(name_element,'') LIKE @nm ORDER BY id_element"
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", "%" & idFilter.Trim() & "%")
                cmd.Parameters.AddWithValue("@nm", "%" & nameFilter.Trim() & "%")
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>Retourne l'id d'un élément existant ayant le même nom (ou la même abréviation), sinon 0.</summary>
    Public Function FindDuplicate(name As String, code As String, excludeId As Integer) As Integer
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand(
                "SELECT id_element FROM element_details " &
                "WHERE id_element <> @ex AND (LOWER(name_element) = LOWER(@n) OR (@c <> '' AND LOWER(code_element) = LOWER(@c))) LIMIT 1", cn)
                cmd.Parameters.AddWithValue("@ex", excludeId)
                cmd.Parameters.AddWithValue("@n", name.Trim())
                cmd.Parameters.AddWithValue("@c", code.Trim())
                Dim o As Object = cmd.ExecuteScalar()
                If o Is Nothing OrElse o Is DBNull.Value Then Return 0
                Return Convert.ToInt32(o)
            End Using
        End Using
    End Function

    ''' <summary>Charge tous les noms et abréviations existants (contrôle de doublons à l'import).</summary>
    Public Sub LoadKeys(names As HashSet(Of String), codes As HashSet(Of String))
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand("SELECT IFNULL(name_element,''), IFNULL(code_element,'') FROM element_details", cn)
                Using r As MySqlDataReader = cmd.ExecuteReader()
                    While r.Read()
                        If r.GetString(0) <> "" Then names.Add(r.GetString(0).Trim().ToLowerInvariant())
                        If r.GetString(1) <> "" Then codes.Add(r.GetString(1).Trim().ToLowerInvariant())
                    End While
                End Using
            End Using
        End Using
    End Sub

    Public Function NextIdPreview() As Integer
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand("SELECT IFNULL(MAX(id_element),0)+1 FROM element_details", cn)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    ' ------------------------------------------------------------ écriture
    ''' <summary>Insère un ou plusieurs éléments dans UNE transaction. L'id (non auto-incrémenté) est calculé ici.</summary>
    Public Sub InsertMany(recs As IEnumerable(Of ElementRec))
        Const sql As String =
            "INSERT INTO element_details (id_element, name_element, code_element, type_element, classe_element, " &
            "`scale`, `unit`, value_type, lower_limit, upper_limit, description) " &
            "VALUES (@id, @n, @c, @t, @k, @s, @u, @v, @lo, @up, @d)"
        Using cn As MySqlConnection = OpenConn()
            Using tx As MySqlTransaction = cn.BeginTransaction()
                Dim nextId As Integer
                Using c0 As New MySqlCommand("SELECT IFNULL(MAX(id_element),0)+1 FROM element_details FOR UPDATE", cn, tx)
                    nextId = Convert.ToInt32(c0.ExecuteScalar())
                End Using
                For Each r As ElementRec In recs
                    Using cmd As New MySqlCommand(sql, cn, tx)
                        r.Id = nextId
                        cmd.Parameters.AddWithValue("@id", r.Id)
                        cmd.Parameters.AddWithValue("@n", DbVal(r.Name))
                        cmd.Parameters.AddWithValue("@c", DbVal(r.Code))
                        cmd.Parameters.AddWithValue("@t", DbVal(r.TypeElement))
                        cmd.Parameters.AddWithValue("@k", DbVal(r.ClasseElement))
                        cmd.Parameters.AddWithValue("@s", DbDec(r.Scale))
                        cmd.Parameters.AddWithValue("@u", DbVal(r.Unit))
                        cmd.Parameters.AddWithValue("@v", DbVal(r.ValueType))
                        cmd.Parameters.AddWithValue("@lo", DbDec(r.LowerLimit))
                        cmd.Parameters.AddWithValue("@up", DbVal(r.UpperLimit))
                        cmd.Parameters.AddWithValue("@d", DbVal(r.Description))
                        cmd.ExecuteNonQuery()
                    End Using
                    nextId += 1
                Next
                tx.Commit()
            End Using
        End Using
    End Sub

    Public Sub Insert(rec As ElementRec)
        InsertMany(New ElementRec() {rec})
    End Sub

    ''' <summary>Met à jour les champs saisis dans le formulaire.</summary>
    Public Sub Update(rec As ElementRec)
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand(
                "UPDATE element_details SET name_element=@n, code_element=@c, type_element=@t, classe_element=@k, " &
                "`scale`=@s, `unit`=@u, lower_limit=@lo, upper_limit=@up WHERE id_element=@id", cn)
                cmd.Parameters.AddWithValue("@id", rec.Id)
                cmd.Parameters.AddWithValue("@n", DbVal(rec.Name))
                cmd.Parameters.AddWithValue("@c", DbVal(rec.Code))
                cmd.Parameters.AddWithValue("@t", DbVal(rec.TypeElement))
                cmd.Parameters.AddWithValue("@k", DbVal(rec.ClasseElement))
                cmd.Parameters.AddWithValue("@s", DbDec(rec.Scale))
                cmd.Parameters.AddWithValue("@u", DbVal(rec.Unit))
                cmd.Parameters.AddWithValue("@lo", DbDec(rec.LowerLimit))
                cmd.Parameters.AddWithValue("@up", DbVal(rec.UpperLimit))
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub Delete(id As Integer)
        Using cn As MySqlConnection = OpenConn()
            Using cmd As New MySqlCommand("DELETE FROM element_details WHERE id_element=@id", cn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Module