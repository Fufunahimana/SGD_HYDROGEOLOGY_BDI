Imports System.ComponentModel
Imports System.Globalization
Imports System.IO
Imports System.Text.Json
Imports System.Threading.Tasks
Imports Microsoft.VisualBasic.FileIO
Imports Microsoft.Web.WebView2.Core
Imports MySqlConnector

Public Class frmMetaData

    ' ===================== NOMS DES CONTROLES ATTENDUS (designer) =====================
    ' txtLongitude,txtLatitude,txtAltitude, txtIdWp, btnSearch (loupe), cmbSearchStation
    ' cboTypeWp, txtNameWp, cboLatLongMethod, txtProvince, txtCommune, txtColline, txtSousColline
    ' txtContractor, txtExecutionMethod, txtOwner, txtWaterUsage, btnUploadDocument, txtDescription
    ' txtLatDeg, txtLatMin, txtLatSec, cboLatNS, txtLonDeg, txtLonMin, txtLonSec, cboLonEW
    ' wvMap (WebView2, Dock = Fill, dans le GroupBox "Location map")
    ' Boutons : btnAddNew, btnSave, btnUpdate, btnDelete, btnView, btnImport, btnViewMap, btnClose
    ' ===================================================================================

    Private Enum FormMode
        Browse
        Adding
        Editing
    End Enum

    Private _mode As FormMode = FormMode.Browse
    Private _map As MapHost
    Private _orig As WaterPointRec = Nothing     ' point chargé (mode Editing)
    Private _dupKey As String = ""               ' coordonnées déjà validées malgré doublon
    Private _busy As Boolean = False
    Private _docPath As String = ""              ' document choisi, pas encore enregistré en base
    Private _mapRefreshVersion As Integer = 0

    ' ------------------------------------------------------------------ LOAD
    Private Async Sub frmWaterPoint_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            InitControls()
            ApplyResponsiveLayout()
            SetMode(FormMode.Browse)
            BindSearch(SearchItems())
            _map = New MapHost(wvMap)
            Await _map.InitAsync()
        Catch ex As Exception
            MessageBox.Show("Initialisation : " & ex.Message, "Water point", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ApplyResponsiveLayout()
        StationTabControl.Dock = DockStyle.Fill
        gpWaterpoint.Dock = DockStyle.Fill
        grpMap.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        wvMap.Dock = DockStyle.Fill
        gpbElement.Dock = DockStyle.Fill
        dgvPreviewElmentToupdate.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
    End Sub

    Private Sub frmMetaData_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If wvMap IsNot Nothing AndAlso wvMap.CoreWebView2 IsNot Nothing Then
            wvMap.CoreWebView2.ExecuteScriptAsync("if(window.map){map.invalidateSize();}")
        End If
    End Sub

    Private Sub InitControls()
        cboTypeWp.DropDownStyle = ComboBoxStyle.DropDownList
        cboTypeWp.Items.Clear()
        cboTypeWp.Items.AddRange(TypesPoint)

        cboLatLongMethod.Items.Clear()
        cboLatLongMethod.Items.AddRange(New Object() {"GPS", "Carte topographique", "Google Earth", "Estimé", "Autre"})

        cboLatNS.DropDownStyle = ComboBoxStyle.DropDownList
        cboLatNS.Items.Clear() : cboLatNS.Items.AddRange(New Object() {"N", "S"})
        cboLonEW.DropDownStyle = ComboBoxStyle.DropDownList
        cboLonEW.Items.Clear() : cboLonEW.Items.AddRange(New Object() {"E", "W"})
        cboLatNS.Enabled = False
        cboLonEW.Enabled = False

        For Each c As Control In New Control() {txtIdWp, txtProvince, txtCommune, txtColline, txtSousColline,
                                                txtLatDeg, txtLatMin, txtLatSec, txtLonDeg, txtLonMin, txtLonSec}
            DirectCast(c, TextBoxBase).ReadOnly = True
        Next

        For Each c As Control In New Control() {txtNameWp, txtContractor, txtExecutionMethod, txtOwner,
                                                txtWaterUsage}
            DirectCast(c, TextBox).MaxLength = 50
        Next
        txtDescription.MaxLength = 0
        txtDescription.Multiline = True
        txtDescription.AcceptsReturn = True
        txtDescription.ScrollBars = ScrollBars.Vertical
        txtDescription.WordWrap = True
        cboLatLongMethod.MaxLength = 50

        cmbSearchStation.DropDownStyle = ComboBoxStyle.DropDown
        cmbSearchStation.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbSearchStation.AutoCompleteSource = AutoCompleteSource.ListItems
    End Sub

    Private Sub SetMode(m As FormMode)
        _mode = m
        btnSave.Enabled = (m = FormMode.Adding)
        btnUpdate.Enabled = (m = FormMode.Editing)
        btnDelete.Enabled = (m = FormMode.Editing)
        cboTypeWp.Enabled = (m = FormMode.Adding)
        Dim editable = (m <> FormMode.Browse)
        For Each c As Control In New Control() {txtNameWp, cboLatLongMethod, txtAltitude, txtContractor,
                                                txtExecutionMethod, txtOwner, txtWaterUsage, btnUploadDocument, txtDescription}
            c.Enabled = editable
        Next
    End Sub

    Private Sub ClearForm()
        _busy = True
        For Each c As Control In New Control() {txtLongitude, txtLatitude, txtAltitude, txtIdWp, txtNameWp,
                                                txtProvince, txtCommune, txtColline, txtSousColline,
                                                txtContractor, txtExecutionMethod, txtOwner, txtWaterUsage,
                                                txtDescription,
                                                txtLatDeg, txtLatMin, txtLatSec, txtLonDeg, txtLonMin, txtLonSec}
            c.Text = ""
        Next
        cboTypeWp.SelectedIndex = -1
        cboLatLongMethod.SelectedIndex = -1
        cboLatLongMethod.Text = ""
        cboLatNS.SelectedIndex = -1
        cboLonEW.SelectedIndex = -1
        _docPath = ""
        btnUploadDocument.Text = "upload document"
        _orig = Nothing
        _dupKey = ""
        _busy = False
        If _map IsNot Nothing Then _map.Clear()
    End Sub

    ' ------------------------------------------------------------------ COORDONNEES
    Private Function TryParseD(s As String, ByRef v As Double) As Boolean
        Return Double.TryParse(s.Trim().Replace(","c, "."c), NumberStyles.Float, Inv, v)
    End Function

    Private Function TryGetCoords(ByRef lat As Double, ByRef lon As Double, showMsg As Boolean) As Boolean
        If Not TryParseD(txtLatitude.Text, lat) OrElse Not TryParseD(txtLongitude.Text, lon) Then
            If showMsg Then MessageBox.Show("Saisissez une latitude et une longitude valides (degrés décimaux, ex. -3.380000 / 29.360000).",
                                            "Coordonnées", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If lat < -90 OrElse lat > 90 OrElse lon < -180 OrElse lon > 180 Then
            If showMsg Then MessageBox.Show("Coordonnées hors limites.", "Coordonnées", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub ToDms(v As Double, ByRef deg As Integer, ByRef mn As Integer, ByRef sec As Double)
        Dim total As Double = Math.Round(v * 3600.0, 2)
        deg = CInt(Math.Floor(total / 3600.0))
        total -= deg * 3600.0
        mn = CInt(Math.Floor(total / 60.0))
        sec = Math.Round(total - mn * 60.0, 2)
    End Sub

    Private Sub FillDms(lat As Double, lon As Double)
        Dim d As Integer, m As Integer, s As Double
        ToDms(Math.Abs(lat), d, m, s)
        txtLatDeg.Text = d.ToString(Inv) : txtLatMin.Text = m.ToString(Inv) : txtLatSec.Text = s.ToString("F2", Inv)
        cboLatNS.Text = If(lat >= 0, "N", "S")
        ToDms(Math.Abs(lon), d, m, s)
        txtLonDeg.Text = d.ToString(Inv) : txtLonMin.Text = m.ToString(Inv) : txtLonSec.Text = s.ToString("F2", Inv)
        cboLonEW.Text = If(lon >= 0, "E", "W")
    End Sub

    Private Sub SetCoordinateFields(lat As Double, lon As Double)
        txtLatitude.Text = lat.ToString("F6", Inv)
        txtLongitude.Text = lon.ToString("F6", Inv)
        FillDms(lat, lon)
    End Sub

    Private Sub ShowLocation(loc As LocationInfo)
        txtProvince.Text = loc.Province
        txtCommune.Text = loc.Commune
        txtColline.Text = loc.Colline
        txtSousColline.Text = loc.SousColline
    End Sub

    Private Sub ShowOnMap(lat As Double, lon As Double)
        If _map Is Nothing Then Return
        Dim label = (txtIdWp.Text & " " & txtNameWp.Text).Trim()
        If label = "" Then label = "Nouveau point"
        _map.ShowPoint(lat, lon, label)
        RefreshMapLayersAsync(lat, lon)
    End Sub

    Private Async Sub RefreshMapLayersAsync(lat As Double, lon As Double)
        If _map Is Nothing Then Return

        Dim version = _mapRefreshVersion + 1
        _mapRefreshVersion = version
        Try
            Dim boundariesTask = Task.Run(Function() GetBoundariesGeoJson(lat, lon))
            Dim pointsTask = Task.Run(Function() GetAllPointsJson())
            Dim layers = Await Task.WhenAll(boundariesTask, pointsTask)
            If version <> _mapRefreshVersion OrElse _map Is Nothing Then Return
            _map.ShowBoundary(layers(0))
            _map.ShowAll(layers(1))
        Catch
            ' La carte reste utilisable si une couche ne peut pas être chargée.
        End Try
    End Sub

    ' ------------------------------------------------------------------ BOUTON LOUPE (btnSearch)
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If txtLongitude.Text.Trim() = "" AndAlso txtLatitude.Text.Trim() = "" Then
                If txtIdWp.Text.Trim() <> "" Then
                    SearchText(txtIdWp.Text.Trim())
                Else
                    MessageBox.Show("Saisissez les coordonnées (latitude / longitude) puis cliquez sur la loupe.", "Recherche")
                End If
                Return
            End If

            Dim lat As Double, lon As Double
            If Not TryGetCoords(lat, lon, True) Then Return

            Cursor = Cursors.WaitCursor
            If _mode = FormMode.Browse Then
                _orig = Nothing
                SetMode(FormMode.Adding)
            End If

            Dim loc = Locate(lat, lon)
            ShowLocation(loc)
            FillDms(lat, lon)
            ShowOnMap(lat, lon)

            If Not loc.IdColline.HasValue Then
                MessageBox.Show("Ce point n'est situé dans aucune colline connue (niveau trouvé : " & loc.Niveau & "). " &
                                "Il ne pourra pas être enregistré.", "Localisation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

            If _mode = FormMode.Adding Then CheckDuplicatesAndId()
        Catch ex As Exception
            MessageBox.Show("Recherche : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ' ------------------------------------------------------------------ TYPE -> doublons 5 m + ID auto
    Private Sub cboTypeWp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboTypeWp.SelectedIndexChanged
        If _busy OrElse _mode <> FormMode.Adding Then Return
        Try
            CheckDuplicatesAndId()
        Catch ex As Exception
            MessageBox.Show("Contrôle des doublons : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ResetType()
        _busy = True
        cboTypeWp.SelectedIndex = -1
        txtIdWp.Text = ""
        _busy = False
    End Sub

    Private Sub CheckDuplicatesAndId()
        If _mode <> FormMode.Adding OrElse cboTypeWp.SelectedIndex < 0 Then Return
        Dim lat As Double, lon As Double
        If Not TryGetCoords(lat, lon, False) Then
            MessageBox.Show("Saisissez d'abord les coordonnées puis cliquez sur la loupe.", "Coordonnées")
            ResetType()
            Return
        End If
        If Not ConfirmDuplicates(lat, lon, Nothing, 0) Then
            If _mode = FormMode.Adding Then ResetType()
            Return
        End If
        txtIdWp.Text = PreviewNextId(cboTypeWp.Text)
        ShowOnMap(lat, lon)
    End Sub

    ''' <summary>Retourne True si on peut continuer (aucun doublon, ou l'utilisateur a choisi d'ajouter quand même).</summary>
    Private Function ConfirmDuplicates(lat As Double, lon As Double, excludeId As String, excludeColline As Integer) As Boolean
        Dim key = lat.ToString("F6", Inv) & "|" & lon.ToString("F6", Inv)
        Dim near = FindNearby(lat, lon, excludeId, excludeColline)
        If near.Count = 0 Then
            _dupKey = ""
            Return True
        End If
        If key = _dupKey Then Return True

        Using dlg As New DuplicateDialog(near)
            dlg.ShowDialog(Me)
            Select Case dlg.Choice
                Case DupChoice.AddAnyway
                    _dupKey = key
                    Return True
                Case DupChoice.OpenExisting
                    If dlg.Selected IsNot Nothing Then LoadWaterPoint(dlg.Selected.Id, dlg.Selected.IdColline)
                    Return False
                Case Else
                    Return False
            End Select
        End Using
        Return False
    End Function

    ' ------------------------------------------------------------------ LECTURE / VALIDATION
    Private Function ReadRecord() As WaterPointRec
        Dim lat As Double, lon As Double
        If Not TryGetCoords(lat, lon, True) Then Return Nothing

        If cboTypeWp.SelectedIndex < 0 Then
            MessageBox.Show("Choisissez le type de point d'eau.", "Validation")
            Return Nothing
        End If
        If txtNameWp.Text.Trim() = "" Then
            MessageBox.Show("Le nom du point d'eau est obligatoire.", "Validation")
            txtNameWp.Focus()
            Return Nothing
        End If

        Dim alt As Decimal? = Nothing
        If txtAltitude.Text.Trim() <> "" Then
            Dim a As Decimal
            If Not Decimal.TryParse(txtAltitude.Text.Trim().Replace(","c, "."c), NumberStyles.Float, Inv, a) Then
                MessageBox.Show("Altitude invalide.", "Validation")
                Return Nothing
            End If
            alt = a
        End If

        Dim loc = Locate(lat, lon)
        If Not loc.IdColline.HasValue Then
            MessageBox.Show("Ce point ne tombe dans aucune colline connue : enregistrement impossible.", "Localisation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        ShowLocation(loc)

        Return New WaterPointRec With {
            .Id = txtIdWp.Text.Trim(),
            .IdColline = loc.IdColline.Value,
            .IdSousColline = loc.IdSousColline,
            .TypePoint = cboTypeWp.Text,
            .Name = txtNameWp.Text.Trim(),
            .Latitude = Math.Round(lat, 6),
            .Longitude = Math.Round(lon, 6),
            .Altitude = alt,
            .LatLongMethod = cboLatLongMethod.Text.Trim(),
            .Contractor = txtContractor.Text.Trim(),
            .ExecutionMethod = txtExecutionMethod.Text.Trim(),
            .Document = DocumentName(),
            .Owner = txtOwner.Text.Trim(),
            .WaterUsage = txtWaterUsage.Text.Trim(),
            .Description = txtDescription.Text.Trim()
        }
    End Function

    ' ------------------------------------------------------------------ DOCUMENT (btnUploadDocument)
    Private Sub btnUploadDocument_Click(sender As Object, e As EventArgs) Handles btnUploadDocument.Click
        Using ofd As New OpenFileDialog With {
            .Title = "Choisir le document du point d'eau",
            .Filter = "Documents|*.pdf;*.doc;*.docx;*.xls;*.xlsx;*.ppt;*.pptx;*.txt;*.csv;*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tif;*.tiff"}
            If ofd.ShowDialog(Me) <> DialogResult.OK Then Return
            If Not IsAllowedExt(ofd.FileName) Then
                MessageBox.Show("Format non autorisé.", "Document", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If New FileInfo(ofd.FileName).Length > MaxDocBytes Then
                MessageBox.Show("Document trop volumineux (maximum " & (MaxDocBytes \ 1048576) & " Mo).", "Document",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            _docPath = ofd.FileName
            ShowDocButton(System.IO.Path.GetFileName(_docPath), True)
        End Using
    End Sub

    Private Function Fit50(name As String) As String
        If name.Length <= 50 Then Return name
        Dim ext = System.IO.Path.GetExtension(name)
        Dim stem = System.IO.Path.GetFileNameWithoutExtension(name)
        Return stem.Substring(0, Math.Max(1, 50 - ext.Length)) & ext
    End Function

    Private Function DocumentName() As String
        If _docPath <> "" Then Return Fit50(System.IO.Path.GetFileName(_docPath))
        If _orig IsNot Nothing Then Return _orig.Document
        Return ""
    End Function

    Private Sub ShowDocButton(fileName As String, pending As Boolean)
        If String.IsNullOrEmpty(fileName) Then
            btnUploadDocument.Text = "upload document"
        Else
            Dim t = If(fileName.Length > 26, fileName.Substring(0, 23) & "...", fileName)
            btnUploadDocument.Text = t & If(pending, " *", "")      ' * = pas encore enregistré
        End If
    End Sub

    Private Sub SaveDocIfAny(rec As WaterPointRec)
        If _docPath = "" Then Return
        Try
            SaveDocument(rec.Id, rec.IdColline, _docPath, Session.CurrentUser)
        Catch ex As Exception
            MessageBox.Show("Le point d'eau est enregistré, mais le document n'a pas pu l'être : " & ex.Message &
                            vbCrLf & "Rechoisissez le document puis cliquez sur Update.",
                            "Document", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
        _docPath = ""
    End Sub

    ' ------------------------------------------------------------------ CHARGER UN POINT EXISTANT
    Private Sub LoadWaterPoint(id As String, idColline As Integer)
        Dim rec = GetWp(id, idColline)
        If rec Is Nothing Then
            MessageBox.Show("Point d'eau introuvable.", "Water point")
            Return
        End If
        ClearForm()
        _busy = True
        txtIdWp.Text = rec.Id
        SetCoordinateFields(rec.Longitude, rec.Latitude)
        txtAltitude.Text = If(rec.Altitude.HasValue, rec.Altitude.Value.ToString("0.##", Inv), "")
        txtNameWp.Text = rec.Name
        If cboTypeWp.FindStringExact(rec.TypePoint) < 0 AndAlso rec.TypePoint <> "" Then cboTypeWp.Items.Add(rec.TypePoint)
        cboTypeWp.SelectedIndex = cboTypeWp.FindStringExact(rec.TypePoint)
        cboLatLongMethod.Text = rec.LatLongMethod
        txtContractor.Text = rec.Contractor
        txtExecutionMethod.Text = rec.ExecutionMethod
        txtOwner.Text = rec.Owner
        txtWaterUsage.Text = rec.WaterUsage
        ShowDocButton(rec.Document, False)
        txtDescription.Text = rec.Description
        _busy = False

        _orig = rec
        ShowLocation(NamesForColline(rec.IdColline, rec.IdSousColline))
        SetMode(FormMode.Editing)
        ShowOnMap(rec.Longitude, rec.Latitude)
    End Sub

    ' ------------------------------------------------------------------ RECHERCHE PAR ID OU NOM
    Private Sub BindSearch(items As List(Of WpItem))
        cmbSearchStation.DataSource = Nothing
        cmbSearchStation.DataSource = items
        cmbSearchStation.SelectedIndex = -1
    End Sub

    Private Sub cmbSearchStation_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cmbSearchStation.SelectionChangeCommitted
        Dim it = TryCast(cmbSearchStation.SelectedItem, WpItem)
        If it Is Nothing Then Return
        Try
            LoadWaterPoint(it.Id, it.IdColline)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbSearchStation_KeyDown(sender As Object, e As KeyEventArgs) Handles cmbSearchStation.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Try
                SearchText(cmbSearchStation.Text.Trim())
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub SearchText(txt As String)
        If txt = "" Then
            BindSearch(SearchItems())
            Return
        End If
        Dim items = SearchItems(txt)
        If items.Count = 0 Then
            MessageBox.Show("Aucun point d'eau trouvé pour : " & txt, "Recherche")
        ElseIf items.Count = 1 Then
            LoadWaterPoint(items(0).Id, items(0).IdColline)
        Else
            BindSearch(items)
            cmbSearchStation.Text = txt
            cmbSearchStation.DroppedDown = True
            cmbSearchStation.SelectionStart = cmbSearchStation.Text.Length
        End If
    End Sub

    ' ------------------------------------------------------------------ BOUTONS
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If MessageBox.Show("Voulez-vous fermer la fenêtre ?", "Fermer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        ClearForm()
        cmbSearchStation.SelectedIndex = -1
        SetMode(FormMode.Adding)
        txtLatitude.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If _mode <> FormMode.Adding Then Return
            If String.IsNullOrWhiteSpace(Session.CurrentUser) Then
                MessageBox.Show("Aucun utilisateur connecté.", "Enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim rec = ReadRecord()
            If rec Is Nothing Then Return
            If Not ConfirmDuplicates(rec.Latitude, rec.Longitude, Nothing, 0) Then Return

            Cursor = Cursors.WaitCursor
            InsertNew(rec, Session.CurrentUser)         ' l'ID est recalculé au moment de l'insertion
            SaveDocIfAny(rec)                           ' enregistre le document choisi (s'il y en a un)
            MessageBox.Show("Point d'eau enregistré : " & rec.Id, "Enregistrement", MessageBoxButtons.OK, MessageBoxIcon.Information)
            BindSearch(SearchItems())
            LoadWaterPoint(rec.Id, rec.IdColline)
        Catch ex As Exception
            MessageBox.Show("Enregistrement : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If _mode <> FormMode.Editing OrElse _orig Is Nothing Then Return
            Dim rec = ReadRecord()
            If rec Is Nothing Then Return
            rec.Id = _orig.Id
            rec.TypePoint = _orig.TypePoint

            Dim moved = (Math.Abs(rec.Latitude - _orig.Latitude) > 0.0000005 OrElse Math.Abs(rec.Longitude - _orig.Longitude) > 0.0000005)
            If moved AndAlso Not ConfirmDuplicates(rec.Latitude, rec.Longitude, _orig.Id, _orig.IdColline) Then Return

            If MessageBox.Show("Mettre à jour " & _orig.Id & " ?", "Modification", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

            Cursor = Cursors.WaitCursor
            UpdateWp(rec, _orig.Id, _orig.IdColline)
            SaveDocIfAny(rec)                           ' enregistre / remplace le document (s'il y en a un)
            MessageBox.Show("Point d'eau mis à jour.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information)
            BindSearch(SearchItems())
            LoadWaterPoint(rec.Id, rec.IdColline)
        Catch ex As Exception
            MessageBox.Show("Mise à jour : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If _mode <> FormMode.Editing OrElse _orig Is Nothing Then Return
            If MessageBox.Show("Supprimer définitivement le point " & _orig.Id & " - " & _orig.Name & " ?",
                               "Suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            DeleteWp(_orig.Id, _orig.IdColline)
            MessageBox.Show("Point d'eau supprimé.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearForm()
            SetMode(FormMode.Browse)
            BindSearch(SearchItems())
        Catch ex As MySqlException When ex.Number = 1451
            MessageBox.Show("Suppression impossible : ce point possède des données liées (éléments, mesures, tests de pompage, laboratoire). " &
                            "Supprimez-les d'abord.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Suppression : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        Try
            Using frm As New frmListWaterPoint()
                ' le bouton Update de la liste renvoie le point choisi : on le charge ici
                If frm.ShowDialog(Me) = DialogResult.OK AndAlso Not String.IsNullOrEmpty(frm.SelectedId) Then
                    LoadWaterPoint(frm.SelectedId, frm.SelectedColline)
                End If
            End Using
            BindSearch(SearchItems())
        Catch ex As Exception
            MessageBox.Show("Tableau : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnViewMap_Click(sender As Object, e As EventArgs) Handles btnViewMap.Click
        Dim lat As Double, lon As Double
        If Not TryGetCoords(lat, lon, True) Then Return
        Dim label = (txtIdWp.Text & " " & txtNameWp.Text).Trim()
        If label = "" Then label = "Point"
        Using f As New frmGlobalMap(lat, lon, label)
            f.ShowDialog(Me)
        End Using
    End Sub

    ' ------------------------------------------------------------------ IMPORT CSV
    ' Colonnes reconnues (1ère ligne = en-têtes, séparateur ; ou , détecté automatiquement) :
    ' type_point; name_wp; longitude; latitude;  altitude; lat_long_method; contractor_company;
    ' execution_method; document; owner; water_usage; description
    ' (la colonne "document" de l'import ne renseigne que le nom : le fichier se charge avec btnUploadDocument)
    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        Using ofd As New OpenFileDialog With {.Title = "Importer des points d'eau", .Filter = "Fichiers CSV (*.csv;*.txt)|*.csv;*.txt"}
            If ofd.ShowDialog(Me) <> DialogResult.OK Then Return
            ImportCsv(ofd.FileName)
        End Using
    End Sub

    Private Function Rej(lineNo As Integer, msg As String, f As String()) As String
        Dim data = If(f Is Nothing, "", String.Join("|", f))
        Return lineNo.ToString(Inv) & ";" & msg.Replace(";", ",") & ";" & data.Replace(";", ",")
    End Function

    Private Sub ImportCsv(csvFile As String)
        If String.IsNullOrWhiteSpace(Session.CurrentUser) Then
            MessageBox.Show("Aucun utilisateur connecté.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim delim As String
        Using sr As New StreamReader(csvFile, System.Text.Encoding.UTF8, True)
            Dim h = sr.ReadLine()
            If h Is Nothing Then Return
            delim = If(h.Split(";"c).Length >= h.Split(","c).Length, ";", ",")
        End Using

        Dim ok As Integer = 0
        Dim total As Integer = 0
        Dim rejets As New List(Of String)

        Cursor = Cursors.WaitCursor
        Try
            Using parser As New TextFieldParser(csvFile, System.Text.Encoding.UTF8)
                parser.TextFieldType = FieldType.Delimited
                parser.SetDelimiters(delim)
                parser.HasFieldsEnclosedInQuotes = True

                Dim head = parser.ReadFields()
                Dim idx As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
                For i As Integer = 0 To head.Length - 1
                    idx(head(i).Trim().TrimStart(ChrW(&HFEFF))) = i
                Next
                For Each req In New String() {"type_point", "latitude", "longitude"}
                    If Not idx.ContainsKey(req) Then
                        MessageBox.Show("Colonne obligatoire absente dans le CSV : " & req, "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                Next

                Dim col As Func(Of String(), String, String) =
                    Function(fl, n)
                        If Not idx.ContainsKey(n) OrElse idx(n) >= fl.Length Then Return ""
                        Return fl(idx(n)).Trim()
                    End Function

                While Not parser.EndOfData
                    Dim lineNo As Integer = CInt(parser.LineNumber)
                    Dim f As String() = Nothing
                    total += 1
                    Try
                        f = parser.ReadFields()
                    Catch ex As MalformedLineException
                        rejets.Add(Rej(lineNo, "Ligne mal formée", Nothing))
                        Continue While
                    End Try

                    Try
                        Dim typ = NormalizeType(col(f, "type_point"))
                        If typ Is Nothing Then
                            rejets.Add(Rej(lineNo, "Type inconnu : " & col(f, "type_point"), f))
                            Continue While
                        End If

                        Dim lat As Double, lon As Double
                        If Not TryParseD(col(f, "latitude"), lat) OrElse Not TryParseD(col(f, "longitude"), lon) _
                           OrElse lat < -90 OrElse lat > 90 OrElse lon < -180 OrElse lon > 180 Then
                            rejets.Add(Rej(lineNo, "Coordonnées invalides", f))
                            Continue While
                        End If

                        Dim alt As Decimal? = Nothing
                        Dim sAlt = col(f, "altitude")
                        If sAlt <> "" Then
                            Dim a As Decimal
                            If Not Decimal.TryParse(sAlt.Replace(","c, "."c), NumberStyles.Float, Inv, a) Then
                                rejets.Add(Rej(lineNo, "Altitude invalide", f))
                                Continue While
                            End If
                            alt = a
                        End If

                        Dim loc = Locate(lat, lon)
                        If Not loc.IdColline.HasValue Then
                            rejets.Add(Rej(lineNo, "Point hors colline connue (" & loc.Niveau & ")", f))
                            Continue While
                        End If

                        Dim near = FindNearby(lat, lon)
                        If near.Count > 0 Then
                            rejets.Add(Rej(lineNo, "Doublon (<= 5 m) de " & near(0).Id & " " & near(0).Name, f))
                            Continue While
                        End If

                        Dim nm = col(f, "name_wp")
                        If nm = "" Then nm = typ & " " & lat.ToString("F5", Inv) & " " & lon.ToString("F5", Inv)
                        If nm.Length > 50 Then nm = nm.Substring(0, 50)

                        Dim rec As New WaterPointRec With {
                            .IdColline = loc.IdColline.Value,
                            .IdSousColline = loc.IdSousColline,
                            .TypePoint = typ,
                            .Name = nm,
                            .Longitude = Math.Round(lon, 6),
                            .Latitude = Math.Round(lat, 6),
                            .Altitude = alt,
                            .LatLongMethod = col(f, "lat_long_method"),
                            .Contractor = col(f, "contractor_company"),
                            .ExecutionMethod = col(f, "execution_method"),
                            .Document = col(f, "document"),
                            .Owner = col(f, "owner"),
                            .WaterUsage = col(f, "water_usage"),
                            .Description = col(f, "description")
                        }
                        InsertNew(rec, Session.CurrentUser)
                        ok += 1
                    Catch ex As Exception
                        rejets.Add(Rej(lineNo, "Erreur : " & ex.Message, f))
                    End Try
                End While
            End Using
        Finally
            Cursor = Cursors.Default
        End Try

        Dim msg = $"Import terminé.{vbCrLf}Lignes lues : {total}{vbCrLf}Importées : {ok}{vbCrLf}Rejetées : {rejets.Count}"
        If rejets.Count > 0 Then
            Dim rejFile = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(csvFile),
                          System.IO.Path.GetFileNameWithoutExtension(csvFile) & "_rejets.csv")
            Dim outLines As New List(Of String)
            outLines.Add("ligne;motif;donnees")
            outLines.AddRange(rejets)
            File.WriteAllLines(rejFile, outLines, System.Text.Encoding.UTF8)
            msg &= vbCrLf & vbCrLf & "Détail des rejets : " & rejFile
        End If
        MessageBox.Show(msg, "Import", MessageBoxButtons.OK, If(rejets.Count = 0, MessageBoxIcon.Information, MessageBoxIcon.Warning))
        BindSearch(SearchItems())
    End Sub
End Class