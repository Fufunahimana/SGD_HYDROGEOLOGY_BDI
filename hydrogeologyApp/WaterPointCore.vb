Imports System.Globalization
Imports System.IO
Imports System.Text.Json
Imports Microsoft.Web.WebView2.Core
Imports Microsoft.Web.WebView2.WinForms
Imports MySqlConnector


'  1) MODELES
' =====================================================================
Public Class WaterPointRec
    Public Property Id As String
    Public Property IdColline As Integer
    Public Property IdSousColline As Integer?
    Public Property TypePoint As String
    Public Property Name As String
    Public Property Latitude As Double
    Public Property Longitude As Double
    Public Property Altitude As Decimal?
    Public Property LatLongMethod As String
    Public Property Contractor As String
    Public Property ExecutionMethod As String
    Public Property Document As String
    Public Property Owner As String
    Public Property WaterUsage As String
    Public Property Description As String
End Class

Public Class LocationInfo
    Public Property Niveau As String = "aucun"
    Public Property IdProvince As Integer?
    Public Property IdCommune As Integer?
    Public Property IdColline As Integer?
    Public Property IdSousColline As Integer?
    Public Property Province As String = ""
    Public Property Commune As String = ""
    Public Property Colline As String = ""
    Public Property SousColline As String = ""
End Class

Public Class NearbyPoint
    Public Property Id As String
    Public Property IdColline As Integer
    Public Property Name As String
    Public Property TypePoint As String
    Public Property Latitude As Double
    Public Property Longitude As Double
    Public Property DistanceM As Double
End Class

Public Class WpItem
    Public Property Id As String
    Public Property IdColline As Integer
    Public Property Display As String
    Public Overrides Function ToString() As String
        Return Display
    End Function
End Class

' =====================================================================
'  3) ACCES BASE DE DONNEES (MariaDB)
' =====================================================================
Public Module WpData

    Public Const TBL As String = "water_point"      ' <-- nom réel de votre table
    Public Const RayonDoublonM As Double = 5.0
    Public ReadOnly Inv As CultureInfo = CultureInfo.InvariantCulture
    Public ReadOnly TypesPoint As String() = {"Forage", "Source", "Puit", "Rivière", "Pluie", "Eau"}

    Public Function GetAllPointsJson() As String
        Dim list As New List(Of Dictionary(Of String, Object))
        Using conn = OpenConn()
            Using cmd As New MySqlCommand($"SELECT id_wp, name_wp, type_point, latitude, longitude FROM {TBL} WHERE latitude IS NOT NULL AND longitude IS NOT NULL", conn)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        list.Add(New Dictionary(Of String, Object) From {
                        {"id", GetStr(r, 0)}, {"name", GetStr(r, 1)}, {"type", GetStr(r, 2)},
                        {"lat", Convert.ToDouble(r.GetValue(3))}, {"lon", Convert.ToDouble(r.GetValue(4))}})
                    End While
                End Using
            End Using
        End Using
        Return JsonSerializer.Serialize(list)
    End Function

    Public Function GetBoundariesGeoJson(lat As Double, lon As Double) As String
        Dim wkt As String = "POINT(" & lon.ToString("R", Inv) & " " & lat.ToString("R", Inv) & ")"
        Dim niveaux As String()() = {
        New String() {"commune", "nom_commune", "Commune"},
        New String() {"colline", "nom_colline", "Colline"},
        New String() {"sous_colline", "nom_sous_colline", "Sous-colline"}
    }
        Dim feats As New List(Of String)
        Using conn = OpenConn()
            For Each n As String() In niveaux
                Dim sql As String = "SELECT ST_AsGeoJSON(geom), " & n(1) & " FROM " & n(0) &
                                " WHERE ST_Contains(geom, ST_GeomFromText(@p, 4326)) LIMIT 1"
                Try
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@p", wkt)
                        Using r = cmd.ExecuteReader()
                            If r.Read() AndAlso Not r.IsDBNull(0) Then
                                Dim props As New Dictionary(Of String, String) From {
                                {"name", GetStr(r, 1)}, {"label", n(2)}, {"level", n(0)}}
                                feats.Add("{""type"":""Feature"",""properties"":" & JsonSerializer.Serialize(props) &
                                      ",""geometry"":" & Convert.ToString(r.GetValue(0)) & "}")
                            End If
                        End Using
                    End Using
                Catch ex As MySqlException
                    ' ce niveau est ignoré s'il pose problème
                End Try
            Next
        End Using
        If feats.Count = 0 Then Return ""
        Return "{""type"":""FeatureCollection"",""features"":[" & String.Join(",", feats) & "]}"
    End Function

    ' ---------- utilitaires ----------
    Public Function Nz(s As String) As Object
        If String.IsNullOrWhiteSpace(s) Then Return DBNull.Value
        Return s.Trim()
    End Function

    Private Function ToDb(v As Integer?) As Object
        If v.HasValue Then Return v.Value
        Return DBNull.Value
    End Function

    Private Function GetNullInt(r As MySqlDataReader, i As Integer) As Integer?
        If r.IsDBNull(i) Then Return Nothing
        Return Convert.ToInt32(r.GetValue(i))
    End Function

    Private Function GetStr(r As MySqlDataReader, i As Integer) As String
        If r.IsDBNull(i) Then Return ""
        Return Convert.ToString(r.GetValue(i))
    End Function

    Public Function DistanceM(lat1 As Double, lon1 As Double, lat2 As Double, lon2 As Double) As Double
        Const R As Double = 6371000.0
        Dim dLat = (lat2 - lat1) * Math.PI / 180.0
        Dim dLon = (lon2 - lon1) * Math.PI / 180.0
        Dim a = Math.Sin(dLat / 2) ^ 2 + Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) * Math.Sin(dLon / 2) ^ 2
        Return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a))
    End Function

    Public Function NormalizeType(s As String) As String
        If s Is Nothing Then Return Nothing
        For Each t In TypesPoint
            If String.Compare(t, s.Trim(), CultureInfo.InvariantCulture, CompareOptions.IgnoreCase Or CompareOptions.IgnoreNonSpace) = 0 Then Return t
        Next
        Return Nothing
    End Function

    Public Function PrefixFor(typeWp As String) As String
        Select Case NormalizeType(typeWp)
            Case "Forage" : Return "FO"
            Case "Source" : Return "SR"
            Case "Puit" : Return "PU"
            Case "Rivière" : Return "RIVIERE"
            Case "Pluie" : Return "Pluie"
            Case "Eau" : Return "Eau"
            Case Else : Return Nothing
        End Select
    End Function

    ' ---------- localisation (procédure sp_localiser_point_ids) ----------
    Public Function Locate(lat As Double, lon As Double) As LocationInfo
        Dim info As New LocationInfo()
        Dim wkt As String = "POINT(" & lon.ToString("R", Inv) & " " & lat.ToString("R", Inv) & ")"

        Dim sqls As String() = {
        "SELECT 'sous_colline', p.id_province, co.id_commune, c.id_colline, sc.id_sous_colline " &
        "FROM sous_colline sc JOIN colline c ON sc.id_colline = c.id_colline " &
        "JOIN commune co ON c.id_commune = co.id_commune JOIN province p ON co.id_province = p.id_province " &
        "WHERE ST_Contains(sc.geom, ST_GeomFromText(@p, 4326)) LIMIT 1",
        "SELECT 'colline', p.id_province, co.id_commune, c.id_colline, NULL " &
        "FROM colline c JOIN commune co ON c.id_commune = co.id_commune JOIN province p ON co.id_province = p.id_province " &
        "WHERE ST_Contains(c.geom, ST_GeomFromText(@p, 4326)) LIMIT 1",
        "SELECT 'commune', p.id_province, co.id_commune, NULL, NULL " &
        "FROM commune co JOIN province p ON co.id_province = p.id_province " &
        "WHERE ST_Contains(co.geom, ST_GeomFromText(@p, 4326)) LIMIT 1",
        "SELECT 'province', p.id_province, NULL, NULL, NULL " &
        "FROM province p WHERE ST_Contains(p.geom, ST_GeomFromText(@p, 4326)) LIMIT 1"
    }

        Using conn = OpenConn()
            For Each sql In sqls
                Dim trouve As Boolean = False
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@p", wkt)
                    Using r = cmd.ExecuteReader()
                        If r.Read() Then
                            info.Niveau = GetStr(r, 0)
                            info.IdProvince = GetNullInt(r, 1)
                            info.IdCommune = GetNullInt(r, 2)
                            info.IdColline = GetNullInt(r, 3)
                            info.IdSousColline = GetNullInt(r, 4)
                            trouve = True
                        End If
                    End Using
                End Using
                If trouve Then Exit For
            Next

            If info.IdProvince.HasValue Then
                Dim sqlNames = "SELECT p.nom_province, co.nom_commune, c.nom_colline, sc.nom_sous_colline " &
                           "FROM province p " &
                           "LEFT JOIN commune co ON co.id_commune = @co " &
                           "LEFT JOIN colline c ON c.id_colline = @c " &
                           "LEFT JOIN sous_colline sc ON sc.id_sous_colline = @sc " &
                           "WHERE p.id_province = @pr"
                Using cmd As New MySqlCommand(sqlNames, conn)
                    cmd.Parameters.AddWithValue("@pr", info.IdProvince.Value)
                    cmd.Parameters.AddWithValue("@co", ToDb(info.IdCommune))
                    cmd.Parameters.AddWithValue("@c", ToDb(info.IdColline))
                    cmd.Parameters.AddWithValue("@sc", ToDb(info.IdSousColline))
                    Using r = cmd.ExecuteReader()
                        If r.Read() Then
                            info.Province = GetStr(r, 0)
                            info.Commune = GetStr(r, 1)
                            info.Colline = GetStr(r, 2)
                            info.SousColline = GetStr(r, 3)
                        End If
                    End Using
                End Using
            End If
        End Using
        Return info
    End Function
    Public Function NamesForColline(idColline As Integer, idSous As Integer?) As LocationInfo
        Dim info As New LocationInfo() With {.IdColline = idColline, .IdSousColline = idSous}
        Dim sql = "SELECT p.nom_province, co.nom_commune, c.nom_colline, sc.nom_sous_colline " &
                  "FROM colline c " &
                  "JOIN commune co ON co.id_commune = c.id_commune " &
                  "JOIN province p ON p.id_province = co.id_province " &
                  "LEFT JOIN sous_colline sc ON sc.id_sous_colline = @sc " &
                  "WHERE c.id_colline = @c"
        Using conn = OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@c", idColline)
                cmd.Parameters.AddWithValue("@sc", ToDb(idSous))
                Using r = cmd.ExecuteReader()
                    If r.Read() Then
                        info.Province = GetStr(r, 0)
                        info.Commune = GetStr(r, 1)
                        info.Colline = GetStr(r, 2)
                        info.SousColline = GetStr(r, 3)
                    End If
                End Using
            End Using
        End Using
        Return info
    End Function

    ' ---------- doublons dans un rayon de 5 m (tous types, tous noms) ----------
    Public Function FindNearby(lat As Double, lon As Double,
                               Optional excludeId As String = Nothing,
                               Optional excludeColline As Integer = 0) As List(Of NearbyPoint)
        Dim res As New List(Of NearbyPoint)
        Const delta As Double = 0.0003          ' pré-filtre ~33 m, puis Haversine exact
        Dim sql = $"SELECT id_wp, id_colline, name_wp, type_point, latitude, longitude FROM {TBL} " &
                  "WHERE latitude BETWEEN @a AND @b AND longitude BETWEEN @c AND @d"
        Using conn = OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@a", lat - delta)
                cmd.Parameters.AddWithValue("@b", lat + delta)
                cmd.Parameters.AddWithValue("@c", lon - delta)
                cmd.Parameters.AddWithValue("@d", lon + delta)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        Dim p As New NearbyPoint With {
                            .Id = GetStr(r, 0),
                            .IdColline = Convert.ToInt32(r.GetValue(1)),
                            .Name = GetStr(r, 2),
                            .TypePoint = GetStr(r, 3),
                            .Latitude = Convert.ToDouble(r.GetValue(4)),
                            .Longitude = Convert.ToDouble(r.GetValue(5))
                        }
                        If excludeId IsNot Nothing AndAlso p.Id = excludeId AndAlso p.IdColline = excludeColline Then Continue While
                        p.DistanceM = DistanceM(lat, lon, p.Latitude, p.Longitude)
                        If p.DistanceM <= RayonDoublonM Then res.Add(p)
                    End While
                End Using
            End Using
        End Using
        res.Sort(Function(x, y) x.DistanceM.CompareTo(y.DistanceM))
        Return res
    End Function

    ' ---------- génération de l'identifiant : PREFIXE-0000n+1 ----------
    Private Function NextId(conn As MySqlConnection, prefix As String) As String
        Dim sql = $"SELECT COALESCE(MAX(CAST(SUBSTRING(id_wp, @start) AS UNSIGNED)), 0) FROM {TBL} WHERE id_wp LIKE @like"
        Using cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@start", prefix.Length + 2)
            cmd.Parameters.AddWithValue("@like", prefix & "-%")
            Dim n As Long = Convert.ToInt64(cmd.ExecuteScalar())
            Return prefix & "-" & (n + 1).ToString("D5", Inv)
        End Using
    End Function

    Public Function PreviewNextId(typeWp As String) As String
        Dim pfx = PrefixFor(typeWp)
        If pfx Is Nothing Then Return ""
        Using conn = OpenConn()
            Return NextId(conn, pfx)
        End Using
    End Function

    ' ---------- CRUD ----------
    Private Sub AddWpParams(cmd As MySqlCommand, rec As WaterPointRec)
        cmd.Parameters.AddWithValue("@id_colline", rec.IdColline)
        cmd.Parameters.AddWithValue("@id_sous", ToDb(rec.IdSousColline))
        cmd.Parameters.AddWithValue("@type", Nz(rec.TypePoint))
        cmd.Parameters.AddWithValue("@name", Nz(rec.Name))
        cmd.Parameters.AddWithValue("@lat", Math.Round(rec.Latitude, 6))
        cmd.Parameters.AddWithValue("@lon", Math.Round(rec.Longitude, 6))
        cmd.Parameters.AddWithValue("@alt", If(rec.Altitude.HasValue, CObj(rec.Altitude.Value), DBNull.Value))
        cmd.Parameters.AddWithValue("@method", Nz(rec.LatLongMethod))
        cmd.Parameters.AddWithValue("@contractor", Nz(rec.Contractor))
        cmd.Parameters.AddWithValue("@exec", Nz(rec.ExecutionMethod))
        cmd.Parameters.AddWithValue("@doc", Nz(rec.Document))
        cmd.Parameters.AddWithValue("@owner", Nz(rec.Owner))
        cmd.Parameters.AddWithValue("@usage", Nz(rec.WaterUsage))
        cmd.Parameters.AddWithValue("@descr", Nz(rec.Description))
    End Sub

    Public Sub InsertNew(rec As WaterPointRec, createdBy As String)
        Dim pfx = PrefixFor(rec.TypePoint)
        If pfx Is Nothing Then Throw New ArgumentException("Type de point d'eau inconnu : " & rec.TypePoint)
        Dim sql = $"INSERT INTO {TBL} (id_wp, id_colline, id_sous_colline, type_point, name_wp, latitude, longitude, altitude, " &
                  "lat_long_method, contractor_company, execution_method, `document`, `owner`, water_usage, description, " &
                  "created_dated, updated_date, created_by) VALUES " &
                  "(@id, @id_colline, @id_sous, @type, @name, @lat, @lon, @alt, @method, @contractor, @exec, @doc, @owner, @usage, @descr, " &
                  "CURDATE(), CURDATE(), @by)"
        Dim attempt As Integer = 0
        Do
            attempt += 1
            Try
                Using conn = OpenConn()
                    rec.Id = NextId(conn, pfx)
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", rec.Id)
                        AddWpParams(cmd, rec)
                        cmd.Parameters.AddWithValue("@by", createdBy)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                Return
            Catch ex As MySqlException When ex.Number = 1062 AndAlso attempt < 5
                ' identifiant pris entre-temps par un autre poste : on recalcule
            End Try
        Loop
    End Sub

    Public Sub UpdateWp(rec As WaterPointRec, origId As String, origColline As Integer)
        Dim sql = $"UPDATE {TBL} SET id_colline=@id_colline, id_sous_colline=@id_sous, type_point=@type, name_wp=@name, " &
                  "latitude=@lat, longitude=@lon, altitude=@alt, lat_long_method=@method, contractor_company=@contractor, " &
                  "execution_method=@exec, `document`=@doc, `owner`=@owner, water_usage=@usage, description=@descr, " &
                  "updated_date=CURDATE() WHERE id_wp=@oid AND id_colline=@ocol"
        Using conn = OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                AddWpParams(cmd, rec)
                cmd.Parameters.AddWithValue("@oid", origId)
                cmd.Parameters.AddWithValue("@ocol", origColline)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Function DeleteWp(id As String, idColline As Integer) As Integer
        Using conn = OpenConn()
            Using cmd As New MySqlCommand($"DELETE FROM {TBL} WHERE id_wp=@id AND id_colline=@c", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.Parameters.AddWithValue("@c", idColline)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function GetWp(id As String, idColline As Integer) As WaterPointRec
        Dim sql = "SELECT id_wp, id_colline, id_sous_colline, type_point, name_wp, latitude, longitude, altitude, " &
                  "lat_long_method, contractor_company, execution_method, `document`, `owner`, water_usage, description " &
                  $"FROM {TBL} WHERE id_wp=@id AND id_colline=@c"
        Using conn = OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.Parameters.AddWithValue("@c", idColline)
                Using r = cmd.ExecuteReader()
                    If Not r.Read() Then Return Nothing
                    Dim rec As New WaterPointRec With {
                        .Id = GetStr(r, 0),
                        .IdColline = Convert.ToInt32(r.GetValue(1)),
                        .IdSousColline = GetNullInt(r, 2),
                        .TypePoint = GetStr(r, 3),
                        .Name = GetStr(r, 4),
                        .Latitude = If(r.IsDBNull(5), 0.0, Convert.ToDouble(r.GetValue(5))),
                        .Longitude = If(r.IsDBNull(6), 0.0, Convert.ToDouble(r.GetValue(6))),
                        .LatLongMethod = GetStr(r, 8),
                        .Contractor = GetStr(r, 9),
                        .ExecutionMethod = GetStr(r, 10),
                        .Document = GetStr(r, 11),
                        .Owner = GetStr(r, 12),
                        .WaterUsage = GetStr(r, 13),
                        .Description = GetStr(r, 14)
                    }
                    If Not r.IsDBNull(7) Then rec.Altitude = Convert.ToDecimal(r.GetValue(7))
                    Return rec
                End Using
            End Using
        End Using
    End Function

    ' ---------- liste pour la ComboBox de recherche (par id OU nom) ----------
    Public Function SearchItems(Optional filter As String = "") As List(Of WpItem)
        Dim items As New List(Of WpItem)
        Dim sql = $"SELECT id_wp, id_colline, name_wp FROM {TBL} "
        If Not String.IsNullOrWhiteSpace(filter) Then sql &= "WHERE id_wp LIKE @t OR name_wp LIKE @t "
        sql &= "ORDER BY name_wp, id_wp LIMIT 500"
        Using conn = OpenConn()
            Using cmd As New MySqlCommand(sql, conn)
                If Not String.IsNullOrWhiteSpace(filter) Then cmd.Parameters.AddWithValue("@t", "%" & filter.Trim() & "%")
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        Dim id = GetStr(r, 0)
                        Dim nm = GetStr(r, 2)
                        items.Add(New WpItem With {.Id = id, .IdColline = Convert.ToInt32(r.GetValue(1)), .Display = nm & "  [" & id & "]"})
                    End While
                End Using
            End Using
        End Using
        Return items
    End Function

End Module

' =====================================================================
'  4) CARTE (Leaflet dans WebView2) - utilisée par frmWaterPoint et frmGlobalMap
' =====================================================================
Public Class MapHost
    Private Shared _env As CoreWebView2Environment
    Private ReadOnly _wv As WebView2
    Private _ready As Boolean = False
    Private _pending As String = Nothing

    Public Sub ShowBoundary(geoJson As String)
        If String.IsNullOrEmpty(geoJson) Then Return
        Run("setBoundary(" & geoJson & ");")
    End Sub
    Public Sub ShowAll(json As String)
        If String.IsNullOrEmpty(json) Then Return
        Run("setAll(" & json & ");")
    End Sub

    Private Sub Run(script As String)
        If _ready Then
            _wv.ExecuteScriptAsync(script)
        Else
            _pending = If(_pending, "") & script     ' on cumule les scripts en attente
        End If
    End Sub

    Public Sub New(wv As WebView2)
        _wv = wv
    End Sub

    Public Async Function InitAsync() As Task
        If _env Is Nothing Then
            Dim folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "hydrogeologyApp", "WebView2")
            _env = Await CoreWebView2Environment.CreateAsync(Nothing, folder)
        End If
        Await _wv.EnsureCoreWebView2Async(_env)
        AddHandler _wv.NavigationCompleted, AddressOf OnNavCompleted
        _wv.NavigateToString(BuildHtml())
    End Function

    Private Sub OnNavCompleted(sender As Object, e As CoreWebView2NavigationCompletedEventArgs)
        _ready = True
        If _pending IsNot Nothing Then
            _wv.ExecuteScriptAsync(_pending)
            _pending = Nothing
        End If
    End Sub
    Public Sub ShowPoint(lat As Double, lon As Double, label As String)
        Run($"setPoint({lat.ToString("F6", Inv)},{lon.ToString("F6", Inv)},{JsonSerializer.Serialize(If(label, ""))});")
    End Sub

    Public Sub Clear()
        Run("clearPoint();")
    End Sub
    Private Shared Function BuildHtml() As String
        Dim lines As String() = {
        "<!DOCTYPE html><html><head><meta charset='utf-8'>",
        "<link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css'/>",
        "<script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>",
        "<style>html,body,#map{height:100%;margin:0}",
        ".lbl{background:rgba(255,255,255,.85);border:1px solid #888;border-radius:3px;font:bold 11px Arial;padding:1px 4px}",
        ".lbl-commune{color:#1c7ed6}.lbl-colline{color:#d9480f}.lbl-sous_colline{color:#2b8a3e}",
        ".legend{background:#fff;padding:6px 10px;border-radius:4px;font:12px Arial;box-shadow:0 0 4px #888}",
        ".dot{display:inline-block;width:12px;height:12px;border-radius:50%;margin-right:6px;vertical-align:middle;border:1px solid #fff}</style></head>",
        "<body><div id='map'></div><script>",
        "var map=L.map('map',{preferCanvas:true}).setView([-3.38,29.9],8);",
        "var plan=L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/{z}/{y}/{x}',{maxZoom:19,maxNativeZoom:16,attribution:'Tiles &copy; Esri'});",
        "var sat=L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}',{maxZoom:19,maxNativeZoom:17,attribution:'Tiles &copy; Esri'});",
        "plan.addTo(map); L.control.layers({'Plan':plan,'Satellite':sat}).addTo(map);",
        "var lg=L.control({position:'bottomleft'}); lg.onAdd=function(){var d=L.DomUtil.create('div','legend');",
        "  d.innerHTML=""<span class='dot' style='background:#e03131'></span>Point en cours<br><span class='dot' style='background:#1971c2'></span>Points existants""; return d;}; lg.addTo(map);",
        "var cur=null, bnd=null, all=null, curLL=null;",
        "function setPoint(lat,lon,label){ map.invalidateSize(); if(cur){map.removeLayer(cur);} curLL=[lat,lon];",
        "  var d=document.createElement('div'); d.textContent=label;",
        "  cur=L.circleMarker([lat,lon],{radius:11,color:'#fff',weight:3,fillColor:'#e03131',fillOpacity:1}).addTo(map).bindPopup(d);",
        "  map.setView([lat,lon],15); cur.openPopup(); }",
        "function setAll(arr){ if(all){map.removeLayer(all);} all=L.layerGroup();",
        "  arr.forEach(function(p){ if(curLL && Math.abs(p.lat-curLL[0])<1e-6 && Math.abs(p.lon-curLL[1])<1e-6){return;}",
        "    var c=L.circleMarker([p.lat,p.lon],{radius:6,color:'#fff',weight:1.5,fillColor:'#1971c2',fillOpacity:0.9});",
        "    var s=document.createElement('span'); s.textContent=p.id+' - '+p.name+' ('+p.type+')'; c.bindTooltip(s); all.addLayer(c); });",
        "  all.addTo(map); if(cur){cur.bringToFront();} }",
        "function setBoundary(gj){ if(bnd){map.removeLayer(bnd);} var last=null;",
        "  var col={commune:'#1c7ed6',colline:'#d9480f',sous_colline:'#2b8a3e'}; var off={commune:-22,colline:0,sous_colline:22};",
        "  bnd=L.geoJSON(gj,{style:function(f){return {color:col[f.properties.level]||'#d9480f',weight:2,fillOpacity:0.06,interactive:false};},",
        "    onEachFeature:function(f,l){ last=l; var s=document.createElement('span'); s.textContent=f.properties.label+' : '+f.properties.name;",
        "      l.bindTooltip(s,{permanent:true,direction:'center',offset:[0,off[f.properties.level]||0],className:'lbl lbl-'+f.properties.level}); }}).addTo(map);",
        "  setTimeout(function(){ map.invalidateSize(); if(last){ map.fitBounds(last.getBounds().pad(0.5)); } if(cur){cur.bringToFront();} },300); }",
        "function clearPoint(){ if(cur){map.removeLayer(cur); cur=null;} if(bnd){map.removeLayer(bnd); bnd=null;} if(all){map.removeLayer(all); all=null;} }",
        "window.addEventListener('resize',function(){map.invalidateSize();});",
        "if(window.ResizeObserver){ new ResizeObserver(function(){map.invalidateSize();}).observe(document.getElementById('map')); }",
        "</script></body></html>"
    }
        Return String.Join(vbLf, lines)
    End Function
End Class
Public Class AdminItem
    Public ReadOnly Property Id As Integer
    Public ReadOnly Property Name As String
    Public Sub New(id As Integer, name As String)
        Me.Id = id
        Me.Name = name
    End Sub
    Public Overrides Function ToString() As String
        Return Name
    End Function
End Class
