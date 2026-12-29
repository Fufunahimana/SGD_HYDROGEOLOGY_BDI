Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports Microsoft.VisualBasic.FileIO
Imports MySqlConnector

' =====================================================================================
' frmMetaData - onglet "Element"  (table element_details)
' Fichier PARTIEL : il complète frmMetaData (onglet Water point) sans toucher à son code.
' Contrôles utilisés (déjà dans votre formulaire) :
'   cmbelementId (ID)       txtCode (Abreviation)     txtName
'   cmbTypeElement          cmbClassElement           txtScale
'   txtUplimit              txtLowlimit               TextBox1 (= Unit)
'   cmbSearchElement        dgvPreviewElmentToupdate
'   btnAddNewElmt, btnSaveElmt, btnUpdateElmt, btnDeleteElmt, btnViewElmt, btnUpLoadElmt
' =====================================================================================
Partial Public Class frmMetaData

    Private Enum ElmMode
        Browse
        Adding
        Editing
    End Enum

    Private _elmMode As ElmMode = ElmMode.Browse
    Private _elmOrig As ElementRec = Nothing
    Private _elmBusy As Boolean = False

    ' ------------------------------------------------------------------ INIT
    Private Sub frmMetaData_ElementLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            InitElementTab()
        Catch ex As Exception
            MessageBox.Show("Initialisation (éléments) : " & ex.Message, "Element", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InitElementTab()
        cmbelementId.DropDownStyle = ComboBoxStyle.DropDown
        cmbSearchElement.DropDownStyle = ComboBoxStyle.DropDown
        cmbSearchElement.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbSearchElement.AutoCompleteSource = AutoCompleteSource.ListItems

        cmbTypeElement.DropDownStyle = ComboBoxStyle.DropDown      ' liste + saisie d'une nouvelle valeur
        cmbClassElement.DropDownStyle = ComboBoxStyle.DropDown
        cmbTypeElement.MaxLength = 50
        cmbClassElement.MaxLength = 50

        For Each tb As TextBox In New TextBox() {txtCode, txtName, txtUplimit, TextBox1}
            tb.MaxLength = 50
        Next

        With dgvPreviewElmentToupdate
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        End With

        ReloadElmLists()
        SetElmMode(ElmMode.Browse)
        ApplyElmLayout()
    End Sub

    ''' <summary>Fenêtre agrandie : l'onglet, le groupe et la grille occupent tout l'écran.</summary>
    Private Sub ApplyElmLayout()
        Dim gb As Control = dgvPreviewElmentToupdate.Parent            ' GroupBox "Observetion Elements"
        If gb Is Nothing Then Return

        Dim tc As TabControl = Nothing
        If gb.Parent IsNot Nothing Then tc = TryCast(gb.Parent.Parent, TabControl)
        If tc IsNot Nothing Then
            tc.Dock = DockStyle.Fill
            tc.BringToFront()                                          ' le menu reste en haut
        End If
        gb.Dock = DockStyle.Fill

        dgvPreviewElmentToupdate.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        cmbSearchElement.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        For Each l As Label In gb.Controls.OfType(Of Label)()
            If l.Text.StartsWith("Search element", StringComparison.OrdinalIgnoreCase) Then
                l.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            End If
        Next
        For Each b As Button In New Button() {btnAddNewElmt, btnSaveElmt, btnUpdateElmt, btnDeleteElmt, btnViewElmt, btnUploadElmt}
            b.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Next
    End Sub

    Private Sub ReloadElmLists()
        _elmBusy = True
        Try
            Dim items As List(Of ElementItem) = ElementRepo.GetItems()

            ' deux listes distinctes (sinon les deux combos se synchronisent)
            cmbelementId.DataSource = Nothing
            cmbelementId.DisplayMember = "IdText"
            cmbelementId.ValueMember = "Id"
            cmbelementId.DataSource = New List(Of ElementItem)(items)
            cmbelementId.SelectedIndex = -1

            cmbSearchElement.DataSource = Nothing
            cmbSearchElement.DisplayMember = "Name"
            cmbSearchElement.ValueMember = "Id"
            cmbSearchElement.DataSource = New List(Of ElementItem)(items)
            cmbSearchElement.SelectedIndex = -1

            Dim t As String = cmbTypeElement.Text
            cmbTypeElement.Items.Clear()
            cmbTypeElement.Items.AddRange(ElementRepo.DistinctValues("type_element").ToArray())
            cmbTypeElement.Text = t

            Dim k As String = cmbClassElement.Text
            cmbClassElement.Items.Clear()
            cmbClassElement.Items.AddRange(ElementRepo.DistinctValues("classe_element").ToArray())
            cmbClassElement.Text = k
        Finally
            _elmBusy = False
        End Try
    End Sub

    Private Sub SetElmMode(m As ElmMode)
        _elmMode = m
        btnSaveElmt.Enabled = (m = ElmMode.Adding)
        btnUpdateElmt.Enabled = (m = ElmMode.Editing)
        btnDeleteElmt.Enabled = (m = ElmMode.Editing)
        Dim editable As Boolean = (m <> ElmMode.Browse)
        For Each c As Control In New Control() {txtCode, txtName, cmbTypeElement, cmbClassElement,
                                                txtScale, txtUplimit, txtLowlimit, TextBox1}
            c.Enabled = editable
        Next
    End Sub

    Private Sub ClearElm()
        _elmBusy = True
        For Each c As Control In New Control() {txtCode, txtName, txtScale, txtUplimit, txtLowlimit, TextBox1}
            c.Text = ""
        Next
        cmbelementId.SelectedIndex = -1
        cmbelementId.Text = ""
        cmbTypeElement.SelectedIndex = -1
        cmbTypeElement.Text = ""
        cmbClassElement.SelectedIndex = -1
        cmbClassElement.Text = ""
        _elmOrig = Nothing
        _elmBusy = False
    End Sub

    ' ------------------------------------------------------------------ CHARGER UN ELEMENT
    Private Sub LoadElement(id As Integer)
        Dim rec As ElementRec = ElementRepo.GetById(id)
        If rec Is Nothing Then
            MessageBox.Show("Élément introuvable.", "Element")
            Return
        End If
        ClearElm()
        _elmBusy = True
        cmbelementId.Text = rec.Id.ToString(CultureInfo.InvariantCulture)
        txtCode.Text = rec.Code
        txtName.Text = rec.Name
        cmbTypeElement.Text = rec.TypeElement
        cmbClassElement.Text = rec.ClasseElement
        txtScale.Text = If(rec.Scale.HasValue, rec.Scale.Value.ToString("0.##", CultureInfo.InvariantCulture), "")
        txtLowlimit.Text = If(rec.LowerLimit.HasValue, rec.LowerLimit.Value.ToString("0.##", CultureInfo.InvariantCulture), "")
        txtUplimit.Text = rec.UpperLimit
        TextBox1.Text = rec.Unit
        _elmBusy = False
        _elmOrig = rec
        SetElmMode(ElmMode.Editing)
    End Sub

    Private Sub cmbelementId_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cmbelementId.SelectionChangeCommitted
        Dim it As ElementItem = TryCast(cmbelementId.SelectedItem, ElementItem)
        If it Is Nothing Then Return
        Try
            LoadElement(it.Id)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbelementId_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbelementId.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True
        If _elmMode = ElmMode.Adding Then Return
        Dim id As Integer
        If Not Integer.TryParse(cmbelementId.Text.Trim(), id) Then
            MessageBox.Show("Saisissez un ID numérique.", "Recherche")
            Return
        End If
        Try
            LoadElement(id)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbSearchElement_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cmbSearchElement.SelectionChangeCommitted
        Dim it As ElementItem = TryCast(cmbSearchElement.SelectedItem, ElementItem)
        If it Is Nothing Then Return
        Try
            LoadElement(it.Id)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbSearchElement_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbSearchElement.KeyDown
        If e.KeyCode <> Keys.Enter Then Return
        e.SuppressKeyPress = True
        Try
            Dim txt As String = cmbSearchElement.Text.Trim()
            If txt = "" Then Return
            Dim found = ElementRepo.GetItems().
                Where(Function(i) i.Name.IndexOf(txt, StringComparison.OrdinalIgnoreCase) >= 0).ToList()
            If found.Count = 0 Then
                MessageBox.Show("Aucun élément trouvé pour : " & txt, "Recherche")
            ElseIf found.Count = 1 Then
                LoadElement(found(0).Id)
            Else
                cmbSearchElement.DataSource = found
                cmbSearchElement.DisplayMember = "Name"
                cmbSearchElement.ValueMember = "Id"
                cmbSearchElement.SelectedIndex = -1
                cmbSearchElement.Text = txt
                cmbSearchElement.DroppedDown = True
                cmbSearchElement.SelectionStart = cmbSearchElement.Text.Length
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------------ LECTURE / VALIDATION
    Private Function ReadElement() As ElementRec
        If txtName.Text.Trim() = "" Then
            MessageBox.Show("Le nom de l'élément est obligatoire.", "Validation")
            txtName.Focus()
            Return Nothing
        End If

        Dim sc As Decimal? = Nothing
        If txtScale.Text.Trim() <> "" Then
            Dim d As Decimal
            If Not ElementRepo.TryDec(txtScale.Text, d) Then
                MessageBox.Show("Scale invalide (nombre attendu).", "Validation")
                txtScale.Focus()
                Return Nothing
            End If
            sc = d
        End If

        Dim lo As Decimal? = Nothing
        If txtLowlimit.Text.Trim() <> "" Then
            Dim d As Decimal
            If Not ElementRepo.TryDec(txtLowlimit.Text, d) Then
                MessageBox.Show("Lower limit invalide (nombre attendu).", "Validation")
                txtLowlimit.Focus()
                Return Nothing
            End If
            lo = d
        End If

        Dim rec As New ElementRec With {
            .Name = txtName.Text.Trim(),
            .Code = txtCode.Text.Trim(),
            .TypeElement = cmbTypeElement.Text.Trim(),
            .ClasseElement = cmbClassElement.Text.Trim(),
            .Scale = sc,
            .LowerLimit = lo,
            .UpperLimit = txtUplimit.Text.Trim(),
            .Unit = TextBox1.Text.Trim()
        }
        If _elmOrig IsNot Nothing Then
            rec.Id = _elmOrig.Id
            rec.ValueType = _elmOrig.ValueType
            rec.Description = _elmOrig.Description
        End If
        Return rec
    End Function

    ' ------------------------------------------------------------------ BOUTONS
    Private Sub btnAddNewElmt_Click(sender As Object, e As EventArgs) Handles btnAddNewElmt.Click
        Try
            ClearElm()
            cmbSearchElement.SelectedIndex = -1
            cmbSearchElement.Text = ""
            SetElmMode(ElmMode.Adding)
            cmbelementId.Text = ElementRepo.NextIdPreview().ToString(CultureInfo.InvariantCulture)   ' indicatif
            txtCode.Focus()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSaveElmt_Click(sender As Object, e As EventArgs) Handles btnSaveElmt.Click
        Try
            If _elmMode <> ElmMode.Adding Then Return
            Dim rec As ElementRec = ReadElement()
            If rec Is Nothing Then Return

            Dim dup As Integer = ElementRepo.FindDuplicate(rec.Name, rec.Code, 0)
            If dup > 0 Then
                MessageBox.Show("Un élément avec ce nom ou cette abréviation existe déjà (ID " & dup & ").", "Doublon",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Cursor = Cursors.WaitCursor
            ElementRepo.Insert(rec)                       ' l'ID est calculé à l'insertion
            MessageBox.Show("Élément enregistré (ID " & rec.Id & ").", "Enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadElmLists()
            LoadElement(rec.Id)
        Catch ex As Exception
            MessageBox.Show("Enregistrement : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnUpdateElmt_Click(sender As Object, e As EventArgs) Handles btnUpdateElmt.Click
        Try
            If _elmMode <> ElmMode.Editing OrElse _elmOrig Is Nothing Then Return
            Dim rec As ElementRec = ReadElement()
            If rec Is Nothing Then Return

            Dim dup As Integer = ElementRepo.FindDuplicate(rec.Name, rec.Code, rec.Id)
            If dup > 0 Then
                MessageBox.Show("Un autre élément porte déjà ce nom ou cette abréviation (ID " & dup & ").", "Doublon",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If MessageBox.Show("Mettre à jour l'élément " & rec.Id & " ?", "Modification",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

            Cursor = Cursors.WaitCursor
            ElementRepo.Update(rec)
            MessageBox.Show("Élément mis à jour.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadElmLists()
            LoadElement(rec.Id)
        Catch ex As Exception
            MessageBox.Show("Mise à jour : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnDeleteElmt_Click(sender As Object, e As EventArgs) Handles btnDeleteElmt.Click
        Try
            If _elmMode <> ElmMode.Editing OrElse _elmOrig Is Nothing Then Return
            If MessageBox.Show("Supprimer définitivement l'élément " & _elmOrig.Id & " - " & _elmOrig.Name & " ?",
                               "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            ElementRepo.Delete(_elmOrig.Id)
            MessageBox.Show("Élément supprimé.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearElm()
            SetElmMode(ElmMode.Browse)
            ReloadElmLists()
        Catch ex As MySqlException When ex.Number = 1451
            MessageBox.Show("Suppression impossible : cet élément est utilisé par d'autres données (mesures, laboratoire...). " &
                            "Supprimez-les d'abord.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Suppression : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnViewElmt_Click(sender As Object, e As EventArgs) Handles btnViewElmt.Click
        Try
            Using frm As New frmElementDetails()
                If frm.ShowDialog(Me) = DialogResult.OK AndAlso frm.SelectedId > 0 Then
                    LoadElement(frm.SelectedId)
                End If
            End Using
            ReloadElmLists()
        Catch ex As Exception
            MessageBox.Show("Liste : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------------ IMPORT CSV (aperçu puis confirmation)
    ' 1ère ligne = en-têtes ; séparateur ; ou , détecté automatiquement. Colonnes reconnues :
    '   name_element (obligatoire); code_element; type_element; classe_element; scale; unit;
    '   value_type; lower_limit; upper_limit; description
    ' L'ID est généré automatiquement.
    Private Sub btnupLoad_Click(sender As Object, e As EventArgs) Handles btnUploadElmt.Click
        Using ofd As New OpenFileDialog With {
            .Title = "Importer des éléments",
            .Filter = "Fichiers CSV (*.csv;*.txt)|*.csv;*.txt"}
            If ofd.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                ImportElementsCsv(ofd.FileName)
            Catch ex As Exception
                MessageBox.Show("Import : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                Cursor = Cursors.Default
            End Try
        End Using
    End Sub

    Private Sub ImportElementsCsv(csvFile As String)
        Dim delim As String
        Using sr As New StreamReader(csvFile, System.Text.Encoding.UTF8, True)
            Dim h As String = sr.ReadLine()
            If h Is Nothing Then Return
            delim = If(h.Split(";"c).Length >= h.Split(","c).Length, ";", ",")
        End Using

        Cursor = Cursors.WaitCursor

        Dim names As New HashSet(Of String)
        Dim codes As New HashSet(Of String)
        ElementRepo.LoadKeys(names, codes)

        Dim dt As New DataTable()
        For Each cn As String In New String() {"Ligne", "Statut", "name_element", "code_element", "type_element",
                                              "classe_element", "scale", "unit", "lower_limit", "upper_limit",
                                              "value_type", "description"}
            dt.Columns.Add(cn)
        Next

        Dim valid As New List(Of ElementRec)
        Dim rejets As New List(Of String)
        Dim total As Integer = 0

        Using parser As New TextFieldParser(csvFile, System.Text.Encoding.UTF8)
            parser.TextFieldType = FieldType.Delimited
            parser.SetDelimiters(delim)
            parser.HasFieldsEnclosedInQuotes = True

            Dim head As String() = parser.ReadFields()
            Dim idx As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            For i As Integer = 0 To head.Length - 1
                idx(head(i).Trim().TrimStart(ChrW(&HFEFF))) = i
            Next
            If Not idx.ContainsKey("name_element") Then
                Cursor = Cursors.Default
                MessageBox.Show("Colonne obligatoire absente dans le CSV : name_element", "Import",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim col As Func(Of String(), String, String) =
                Function(fl, n)
                    If Not idx.ContainsKey(n) OrElse idx(n) >= fl.Length Then Return ""
                    Return fl(idx(n)).Trim()
                End Function

            While Not parser.EndOfData
                total += 1
                Dim lineNo As Integer = total + 1
                Dim f As String() = Nothing
                Try
                    f = parser.ReadFields()
                Catch ex As MalformedLineException
                    dt.Rows.Add(lineNo, "Rejeté : ligne mal formée")
                    rejets.Add(lineNo & ";Ligne mal formée;")
                    Continue While
                End Try

                Dim nm As String = col(f, "name_element")
                Dim cd As String = col(f, "code_element")
                Dim sScale As String = col(f, "scale")
                Dim sLow As String = col(f, "lower_limit")
                Dim status As String = "OK"
                Dim sc As Decimal? = Nothing
                Dim lo As Decimal? = Nothing
                Dim d As Decimal

                If nm = "" Then
                    status = "Rejeté : nom manquant"
                ElseIf nm.Length > 50 OrElse cd.Length > 50 Then
                    status = "Rejeté : texte > 50 caractères"
                ElseIf sScale <> "" AndAlso Not ElementRepo.TryDec(sScale, d) Then
                    status = "Rejeté : scale invalide"
                ElseIf sLow <> "" AndAlso Not ElementRepo.TryDec(sLow, d) Then
                    status = "Rejeté : lower_limit invalide"
                ElseIf names.Contains(nm.ToLowerInvariant()) OrElse (cd <> "" AndAlso codes.Contains(cd.ToLowerInvariant())) Then
                    status = "Existe déjà (ou doublon dans le fichier)"
                End If

                If status = "OK" Then
                    If sScale <> "" Then ElementRepo.TryDec(sScale, d) : sc = d
                    If sLow <> "" Then ElementRepo.TryDec(sLow, d) : lo = d
                    valid.Add(New ElementRec With {
                        .Name = nm, .Code = cd,
                        .TypeElement = col(f, "type_element"),
                        .ClasseElement = col(f, "classe_element"),
                        .Scale = sc, .Unit = col(f, "unit"),
                        .ValueType = col(f, "value_type"),
                        .LowerLimit = lo,
                        .UpperLimit = col(f, "upper_limit"),
                        .Description = col(f, "description")})
                    names.Add(nm.ToLowerInvariant())
                    If cd <> "" Then codes.Add(cd.ToLowerInvariant())
                Else
                    rejets.Add(lineNo & ";" & status.Replace(";", ",") & ";" & String.Join("|", f).Replace(";", ","))
                End If

                dt.Rows.Add(lineNo, status, nm, cd, col(f, "type_element"), col(f, "classe_element"),
                            sScale, col(f, "unit"), sLow, col(f, "upper_limit"),
                            col(f, "value_type"), col(f, "description"))
            End While
        End Using

        ' ---- APERCU dans la grille
        dgvPreviewElmentToupdate.DataSource = dt
        For Each row As DataGridViewRow In dgvPreviewElmentToupdate.Rows
            Dim st As String = Convert.ToString(row.Cells("Statut").Value)
            row.DefaultCellStyle.BackColor = If(st = "OK", Color.Honeydew, Color.MistyRose)
        Next
        Cursor = Cursors.Default

        If valid.Count = 0 Then
            MessageBox.Show("Aucune ligne valide à importer (lignes lues : " & total & ").", "Import",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' ---- CONFIRMATION puis import
        Dim q As String = "Aperçu : " & valid.Count & " ligne(s) valide(s) sur " & total &
                          ", " & rejets.Count & " rejetée(s)." & vbCrLf & vbCrLf & "Importer les lignes valides ?"
        If MessageBox.Show(q, "Import", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            MessageBox.Show("Import annulé. Rien n'a été enregistré.", "Import")
            Return
        End If

        Cursor = Cursors.WaitCursor
        ElementRepo.InsertMany(valid)

        Dim msg As String = "Import terminé." & vbCrLf & "Lignes lues : " & total & vbCrLf &
                            "Importées : " & valid.Count & vbCrLf & "Rejetées : " & rejets.Count
        If rejets.Count > 0 Then
            Dim rejFile As String = Path.Combine(Path.GetDirectoryName(csvFile),
                                    Path.GetFileNameWithoutExtension(csvFile) & "_rejets.csv")
            Dim outLines As New List(Of String)
            outLines.Add("ligne;motif;donnees")
            outLines.AddRange(rejets)
            File.WriteAllLines(rejFile, outLines, System.Text.Encoding.UTF8)
            msg &= vbCrLf & vbCrLf & "Détail des rejets : " & rejFile
        End If
        MessageBox.Show(msg, "Import", MessageBoxButtons.OK, If(rejets.Count = 0, MessageBoxIcon.Information, MessageBoxIcon.Warning))
        ReloadElmLists()
    End Sub

End Class
