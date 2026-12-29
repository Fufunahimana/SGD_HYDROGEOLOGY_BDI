Imports System.ComponentModel
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Data
Imports MySqlConnector

' Élément de liste (id + nom) pour les ComboBox province/commune/colline/sous-colline
' =====================================================================
'  frmListWaterPoint : tableau des points d'eau avec filtres combinables
'  Contrôles attendus (designer) :
'    txtSearchByID, textSearchByName, cmbSearchByProvince, cmbSearchByCommune,
'    cmbSearchByColline, cmbSearchBySousColline, dtPickerSearchByDate,
'    dgvWaterPoint (le DataGridView), btnUpdate, btnDelete, btnClose
' =====================================================================
Public Class frmListWaterPoint

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedId As String = Nothing

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedColline As Integer = 0

    Private Const AllText As String = "(Tous)"
    Private _table As DataTable
    Private _view As DataView
    Private ReadOnly _dups As New HashSet(Of String)
    Private _busy As Boolean = False

    ' ------------------------------------------------------------------ LOAD
    Private Sub frmListWaterPoint_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            MinimumSize = New Size(900, 450)
            BuildLayout()
            InitGrid()
            InitFilters()
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Chargement : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------------ MISE EN PAGE ADAPTATIVE
    ' Les contrôles existants sont placés dans des TableLayoutPanel : ils occupent
    ' toute la fenêtre et suivent son redimensionnement (maximisation comprise).
    Private Sub BuildLayout()
        SuspendLayout()

        Dim filt As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 8, .RowCount = 2, .Margin = New Padding(0)}
        filt.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 95))
        For Each w As Single In New Single() {11, 19, 14, 14, 14, 14, 14}
            filt.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, w))
        Next
        filt.RowStyles.Add(New RowStyle(SizeType.Absolute, 24))
        filt.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))

        Dim lblRech = Controls.OfType(Of Label)().FirstOrDefault(Function(l) l.Text.Trim().StartsWith("Rechercher", StringComparison.OrdinalIgnoreCase))
        PutFilter(filt, txtSearchByID, "By ID", 1)
        PutFilter(filt, textSearchByName, "By Name", 2)
        PutFilter(filt, cmbSearchByProvince, "By Province", 3)
        PutFilter(filt, cmbSearchByCommune, "By Commune", 4)
        PutFilter(filt, cmbSearchByColline, "By Colline", 5)
        PutFilter(filt, cmbSearchBySousColline, "By Sous_colline", 6)
        PutFilter(filt, dtPickerSearchByDate, "By Creation Date", 7)
        If lblRech IsNot Nothing Then
            lblRech.AutoSize = False
            lblRech.Dock = DockStyle.Fill
            lblRech.TextAlign = ContentAlignment.MiddleLeft
            filt.Controls.Add(lblRech, 0, 1)
        End If

        Dim bar As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight, .Margin = New Padding(0)}
        For Each b As Button In New Button() {btnUpdate, btnDelete, btnshowDocument, btnClose}
            b.Margin = New Padding(4, 6, 12, 6)
            bar.Controls.Add(b)
        Next

        dgvWaterPoint.Dock = DockStyle.Fill
        dgvWaterPoint.Margin = New Padding(0)

        Dim main As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(8)}
        main.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        main.RowStyles.Add(New RowStyle(SizeType.Absolute, 62))
        main.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        main.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
        main.Controls.Add(filt, 0, 0)
        main.Controls.Add(dgvWaterPoint, 0, 1)
        main.Controls.Add(bar, 0, 2)

        Controls.Add(main)
        ResumeLayout(True)
    End Sub

    Private Sub PutFilter(tlp As TableLayoutPanel, ctrl As Control, caption As String, col As Integer)
        Dim lbl = Controls.OfType(Of Label)().FirstOrDefault(Function(l) l.Text.Trim().StartsWith(caption, StringComparison.OrdinalIgnoreCase))
        If lbl IsNot Nothing Then
            lbl.AutoSize = False
            lbl.Dock = DockStyle.Fill
            lbl.TextAlign = ContentAlignment.BottomLeft
            lbl.Margin = New Padding(3, 0, 3, 0)
            tlp.Controls.Add(lbl, col, 0)
        End If
        ctrl.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        ctrl.Margin = New Padding(3, 0, 3, 0)
        tlp.Controls.Add(ctrl, col, 1)
    End Sub

    Private Sub InitGrid()
        With dgvWaterPoint
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .MultiSelect = False
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        End With
    End Sub

    Private Sub InitFilters()
        For Each c As ComboBox In New ComboBox() {cmbSearchByProvince, cmbSearchByCommune, cmbSearchByColline, cmbSearchBySousColline}
            c.DropDownStyle = ComboBoxStyle.DropDownList
        Next
        dtPickerSearchByDate.Format = DateTimePickerFormat.Short
        dtPickerSearchByDate.ShowCheckBox = True      ' case décochée = pas de filtre par date
        dtPickerSearchByDate.Checked = False
    End Sub

    ' ------------------------------------------------------------------ DONNEES
    Private Sub LoadData()
        Dim sql = "SELECT w.id_wp, w.id_colline, w.id_sous_colline, p.id_province, co.id_commune, w.type_point, w.name_wp, w.latitude, w.longitude, w.altitude, " &
                  "p.nom_province AS province, co.nom_commune AS commune, c.nom_colline AS colline, " &
                  "sc.nom_sous_colline AS sous_colline, w.created_by, w.created_dated, w.updated_date " &
                  $"FROM {TBL} w " &
                  "JOIN colline c ON c.id_colline = w.id_colline " &
                  "JOIN commune co ON co.id_commune = c.id_commune " &
                  "JOIN province p ON p.id_province = co.id_province " &
                  "LEFT JOIN sous_colline sc ON sc.id_sous_colline = w.id_sous_colline " &
                  "ORDER BY w.id_wp"
        _table = New DataTable()
        Using conn = Session.OpenConn()
            Using da As New MySqlDataAdapter(sql, conn)
                da.Fill(_table)
            End Using
        End Using

        DetectDuplicates()
        _view = New DataView(_table)

        _busy = True
        LoadProvinces()
        LoadCommunes()
        LoadCollines()
        LoadSousCollines()
        _busy = False

        dgvWaterPoint.DataSource = _view
        ApplyFilter()
    End Sub

    ' ------------------------------------------------------------------ DOUBLONS (<= 5 m, ou même nom dans la même colline)
    Private Function RowKey(row As DataRow) As String
        Return Convert.ToString(row("id_wp")) & "|" & Convert.ToString(row("id_colline"))
    End Function

    Private Sub DetectDuplicates()
        _dups.Clear()

        Dim pts = _table.Rows.Cast(Of DataRow)().
                  Where(Function(r) Not IsDBNull(r("latitude")) AndAlso Not IsDBNull(r("longitude"))).
                  OrderBy(Function(r) Convert.ToDouble(r("latitude"))).ToList()
        For i As Integer = 0 To pts.Count - 1
            Dim lat1 = Convert.ToDouble(pts(i)("latitude"))
            Dim lon1 = Convert.ToDouble(pts(i)("longitude"))
            For j As Integer = i + 1 To pts.Count - 1
                Dim lat2 = Convert.ToDouble(pts(j)("latitude"))
                If (lat2 - lat1) * 111320.0 > RayonDoublonM Then Exit For
                Dim lon2 = Convert.ToDouble(pts(j)("longitude"))
                If DistanceM(lat1, lon1, lat2, lon2) <= RayonDoublonM Then
                    _dups.Add(RowKey(pts(i)))
                    _dups.Add(RowKey(pts(j)))
                End If
            Next
        Next

        Dim groups = _table.Rows.Cast(Of DataRow)().
                     Where(Function(r) Not IsDBNull(r("name_wp")) AndAlso Convert.ToString(r("name_wp")).Trim() <> "").
                     GroupBy(Function(r) Convert.ToString(r("id_colline")) & "|" & Convert.ToString(r("name_wp")).Trim().ToLowerInvariant())
        For Each g In groups
            If g.Count() > 1 Then
                For Each r In g
                    _dups.Add(RowKey(r))
                Next
            End If
        Next
    End Sub

    ' ------------------------------------------------------------------ COMBOS EN CASCADE
    ' Les listes sont lues directement dans les tables de la base :
    ' province -> commune (id_province) -> colline (id_commune) -> sous_colline (id_colline)
    Private Function SelId(c As ComboBox) As Integer
        Dim it = TryCast(c.SelectedItem, AdminItem)
        If it Is Nothing Then Return 0
        Return it.Id
    End Function

    Private Function LoadAdmin(sql As String, Optional paramValue As Integer = 0) As List(Of AdminItem)
        Dim lst As New List(Of AdminItem) From {New AdminItem(0, AllText)}
        Using conn = Session.OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                If sql.Contains("@p") Then cmd.Parameters.AddWithValue("@p", paramValue)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        If Not r.IsDBNull(1) Then lst.Add(New AdminItem(Convert.ToInt32(r.GetValue(0)), Convert.ToString(r.GetValue(1))))
                    End While
                End Using
            End Using
        End Using
        Return lst
    End Function

    Private Sub BindItems(c As ComboBox, items As List(Of AdminItem))
        c.DataSource = Nothing
        c.DataSource = items
        c.SelectedIndex = 0
    End Sub

    Private Sub LoadProvinces()
        BindItems(cmbSearchByProvince, LoadAdmin("SELECT id_province, nom_province FROM province ORDER BY nom_province"))
    End Sub

    Private Sub LoadCommunes()
        Dim p As Integer = SelId(cmbSearchByProvince)
        If p > 0 Then
            BindItems(cmbSearchByCommune, LoadAdmin("SELECT id_commune, nom_commune FROM commune WHERE id_province = @p ORDER BY nom_commune", p))
        Else
            BindItems(cmbSearchByCommune, LoadAdmin("SELECT id_commune, nom_commune FROM commune ORDER BY nom_commune"))
        End If
    End Sub

    Private Sub LoadCollines()
        Dim p As Integer = SelId(cmbSearchByProvince)
        Dim c As Integer = SelId(cmbSearchByCommune)
        If c > 0 Then
            BindItems(cmbSearchByColline, LoadAdmin("SELECT id_colline, nom_colline FROM colline WHERE id_commune = @p ORDER BY nom_colline", c))
        ElseIf p > 0 Then
            BindItems(cmbSearchByColline, LoadAdmin("SELECT c.id_colline, CONCAT(c.nom_colline, ' (', co.nom_commune, ')') " &
                      "FROM colline c JOIN commune co ON co.id_commune = c.id_commune " &
                      "WHERE co.id_province = @p ORDER BY c.nom_colline", p))
        Else
            BindItems(cmbSearchByColline, LoadAdmin("SELECT c.id_colline, CONCAT(c.nom_colline, ' (', co.nom_commune, ')') " &
                      "FROM colline c JOIN commune co ON co.id_commune = c.id_commune ORDER BY c.nom_colline"))
        End If
    End Sub

    Private Sub LoadSousCollines()
        Dim p As Integer = SelId(cmbSearchByProvince)
        Dim c As Integer = SelId(cmbSearchByCommune)
        Dim h As Integer = SelId(cmbSearchByColline)
        If h > 0 Then
            BindItems(cmbSearchBySousColline, LoadAdmin("SELECT id_sous_colline, nom_sous_colline FROM sous_colline WHERE id_colline = @p ORDER BY nom_sous_colline", h))
        ElseIf c > 0 Then
            BindItems(cmbSearchBySousColline, LoadAdmin("SELECT sc.id_sous_colline, CONCAT(sc.nom_sous_colline, ' (', c.nom_colline, ')') " &
                      "FROM sous_colline sc JOIN colline c ON c.id_colline = sc.id_colline " &
                      "WHERE c.id_commune = @p ORDER BY sc.nom_sous_colline", c))
        ElseIf p > 0 Then
            BindItems(cmbSearchBySousColline, LoadAdmin("SELECT sc.id_sous_colline, CONCAT(sc.nom_sous_colline, ' (', c.nom_colline, ')') " &
                      "FROM sous_colline sc JOIN colline c ON c.id_colline = sc.id_colline " &
                      "JOIN commune co ON co.id_commune = c.id_commune " &
                      "WHERE co.id_province = @p ORDER BY sc.nom_sous_colline", p))
        Else
            BindItems(cmbSearchBySousColline, LoadAdmin("SELECT sc.id_sous_colline, CONCAT(sc.nom_sous_colline, ' (', c.nom_colline, ')') " &
                      "FROM sous_colline sc JOIN colline c ON c.id_colline = sc.id_colline ORDER BY sc.nom_sous_colline"))
        End If
    End Sub

    Private Sub cmbSearchByProvince_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSearchByProvince.SelectedIndexChanged
        If _busy OrElse _table Is Nothing Then Return
        _busy = True
        LoadCommunes()
        LoadCollines()
        LoadSousCollines()
        _busy = False
        ApplyFilter()
    End Sub

    Private Sub cmbSearchByCommune_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSearchByCommune.SelectedIndexChanged
        If _busy OrElse _table Is Nothing Then Return
        _busy = True
        LoadCollines()
        LoadSousCollines()
        _busy = False
        ApplyFilter()
    End Sub

    Private Sub cmbSearchByColline_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSearchByColline.SelectedIndexChanged
        If _busy OrElse _table Is Nothing Then Return
        _busy = True
        LoadSousCollines()
        _busy = False
        ApplyFilter()
    End Sub

    Private Sub cmbSearchBySousColline_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSearchBySousColline.SelectedIndexChanged
        If _busy Then Return
        ApplyFilter()
    End Sub

    Private Sub txtSearchByID_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByID.TextChanged
        ApplyFilter()
    End Sub

    Private Sub textSearchByName_TextChanged(sender As Object, e As EventArgs) Handles textSearchByName.TextChanged
        ApplyFilter()
    End Sub

    Private Sub dtPickerSearchByDate_ValueChanged(sender As Object, e As EventArgs) Handles dtPickerSearchByDate.ValueChanged
        ApplyFilter()
    End Sub

    ' ------------------------------------------------------------------ FILTRE COMBINE (tous les critères renseignés s'additionnent)
    Private Function Clean(s As String) As String
        Return s.Trim().Replace("'", "''").Replace("[", "").Replace("]", "").Replace("*", "").Replace("%", "")
    End Function

    Private Sub ApplyFilter()
        If _view Is Nothing Then Return
        Dim f As New List(Of String)

        Dim t = Clean(txtSearchByID.Text)
        If t <> "" Then f.Add("id_wp LIKE '%" & t & "%'")

        t = Clean(textSearchByName.Text)
        If t <> "" Then f.Add("name_wp LIKE '%" & t & "%'")

        Dim id As Integer = SelId(cmbSearchByProvince)
        If id > 0 Then f.Add("id_province = " & id.ToString(Inv))
        id = SelId(cmbSearchByCommune)
        If id > 0 Then f.Add("id_commune = " & id.ToString(Inv))
        id = SelId(cmbSearchByColline)
        If id > 0 Then f.Add("id_colline = " & id.ToString(Inv))
        id = SelId(cmbSearchBySousColline)
        If id > 0 Then f.Add("id_sous_colline = " & id.ToString(Inv))

        If dtPickerSearchByDate.Checked Then
            Dim d1 = dtPickerSearchByDate.Value.Date
            Dim d2 = d1.AddDays(1)
            f.Add("created_dated >= #" & d1.ToString("MM/dd/yyyy", Inv) & "# AND created_dated < #" & d2.ToString("MM/dd/yyyy", Inv) & "#")
        End If

        _view.RowFilter = String.Join(" AND ", f)
        UpdateTitle()
    End Sub

    Private Sub UpdateTitle()
        Text = $"Water point List - {_view.Count} / {_table.Rows.Count} point(s) - {_dups.Count} doublon(s) en rouge"
    End Sub

    ' ------------------------------------------------------------------ AFFICHAGE DE LA GRILLE
    Private Sub dgvWaterPoint_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgvWaterPoint.DataBindingComplete
        With dgvWaterPoint
            If .Columns.Count = 0 Then Return
            For Each hid In New String() {"id_colline", "id_sous_colline", "id_province", "id_commune"}
                If .Columns.Contains(hid) Then .Columns(hid).Visible = False
            Next
            SetHeader("id_wp", "ID")
            SetHeader("type_point", "Type")
            SetHeader("name_wp", "Name")
            SetHeader("latitude", "Latitude (y)")
            SetHeader("longitude", "Longitude (x)")
            SetHeader("altitude", "Altitude")
            SetHeader("province", "Province")
            SetHeader("commune", "Commune")
            SetHeader("colline", "Colline")
            SetHeader("sous_colline", "Sous-colline")
            SetHeader("created_by", "Created by")
            SetHeader("created_dated", "Creation date")
            SetHeader("updated_date", "Update date")
            If .Columns.Contains("created_dated") Then .Columns("created_dated").DefaultCellStyle.Format = "dd/MM/yyyy"
            If .Columns.Contains("updated_date") Then .Columns("updated_date").DefaultCellStyle.Format = "dd/MM/yyyy"
            Dim lastVisible = .Columns.Cast(Of DataGridViewColumn)().LastOrDefault(Function(c) c.Visible)
            If lastVisible IsNot Nothing Then lastVisible.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End With
        ColorRows()
    End Sub

    Private Sub SetHeader(col As String, text As String)
        If dgvWaterPoint.Columns.Contains(col) Then dgvWaterPoint.Columns(col).HeaderText = text
    End Sub

    Private Sub ColorRows()
        For Each row As DataGridViewRow In dgvWaterPoint.Rows
            Dim k = Convert.ToString(row.Cells("id_wp").Value) & "|" & Convert.ToString(row.Cells("id_colline").Value)
            If _dups.Contains(k) Then
                row.DefaultCellStyle.ForeColor = Color.Red
                row.DefaultCellStyle.BackColor = Color.MistyRose
            Else
                row.DefaultCellStyle.ForeColor = Color.Black
                row.DefaultCellStyle.BackColor = Color.White
            End If
        Next
    End Sub

    ' ------------------------------------------------------------------ BOUTONS
    Private Function CurrentKey(ByRef id As String, ByRef idColline As Integer) As Boolean
        If dgvWaterPoint.CurrentRow Is Nothing Then
            MessageBox.Show("Sélectionnez d'abord une ligne.", "Liste")
            Return False
        End If
        id = Convert.ToString(dgvWaterPoint.CurrentRow.Cells("id_wp").Value)
        idColline = Convert.ToInt32(dgvWaterPoint.CurrentRow.Cells("id_colline").Value)
        Return True
    End Function

    Private Sub EditSelected()
        Dim id As String = Nothing, c As Integer
        If Not CurrentKey(id, c) Then Return
        SelectedId = id
        SelectedColline = c
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        EditSelected()
    End Sub

    Private Sub dgvWaterPoint_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvWaterPoint.CellDoubleClick
        If e.RowIndex >= 0 Then EditSelected()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim id As String = Nothing, c As Integer
        If Not CurrentKey(id, c) Then Return
        If MessageBox.Show("Supprimer définitivement le point " & id & " ?", "Suppression",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
        Try
            Dim drv = TryCast(dgvWaterPoint.CurrentRow.DataBoundItem, DataRowView)
            DeleteWp(id, c)
            If drv IsNot Nothing Then _table.Rows.Remove(drv.Row)
            DetectDuplicates()
            ApplyFilter()
            ColorRows()
        Catch ex As MySqlException When ex.Number = 1451
            MessageBox.Show("Suppression impossible : ce point possède des données liées (éléments, mesures, pompage, laboratoire).",
                            "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Suppression : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If MessageBox.Show("Voulez-vous fermer la fenêtre ?", "Fermer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            DialogResult = DialogResult.Cancel
            Close()
        End If
    End Sub
    Private Sub btnshowDocument_Click(sender As Object, e As EventArgs) Handles btnshowDocument.Click
        Dim id As String = Nothing, c As Integer
        If Not CurrentKey(id, c) Then Return
        Try
            Cursor = Cursors.WaitCursor
            Dim doc = GetDocument(id, c)
            If doc Is Nothing Then
                MessageBox.Show("Aucun document n'a été chargé pour le point " & id & ".",
                            "Document", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Using f As New frmDocumentViewer(doc, id)
                f.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show("Document : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub
End Class
