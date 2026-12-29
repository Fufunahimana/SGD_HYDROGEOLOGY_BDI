Imports System.Text.Json
Imports MySqlConnector

Module MapBuilder

    Private Const Template As String =
"<!DOCTYPE html><html><head><meta charset='utf-8'/>
<link rel='stylesheet' href='leaflet/leaflet.css'/>
<script src='leaflet/leaflet.js'></script>
<style>html,body,#map{height:100%;margin:0;background:#dfe9f3}</style></head>
<body><div id='map'></div>
<script>
var D = __DATA__;
var map = L.map('map', {zoomSnap:0.25});

function lay(fc, style) {
  return L.geoJSON(fc, {style: style, onEachFeature: function(f, l) {
    var d = document.createElement('div'); d.textContent = f.properties.name;
    l.bindTooltip(d, {sticky:true});
  }});
}
var pays      = lay(D.pays,      {color:'#555', weight:2, fillColor:'#f7f5ee', fillOpacity:1}).addTo(map);
var province  = lay(D.province,  {color:'#7b7b7b', weight:1.5, fillOpacity:0}).addTo(map);
var commune   = lay(D.commune,   {color:'#9e9e9e', weight:1, dashArray:'4', fillOpacity:0}).addTo(map);
var collines  = lay(D.collines,  {color:'#6a9955', weight:1, fillColor:'#dcedc8', fillOpacity:0.35}).addTo(map);
var sous      = lay(D.sous,      {color:'#ef6c00', weight:1, fillColor:'#ffe0b2', fillOpacity:0.25}).addTo(map);
var courante  = lay(D.courante,  {color:'#d32f2f', weight:3, fillOpacity:0}).addTo(map);

var colors = {Source:'#1e88e5', Forage:'#e53935', Pluie:'#43a047',
              Reservoir:'#8e24aa', Riviere:'#00acc1', Eau:'#fb8c00'};
var points = L.layerGroup();
D.points.forEach(function(p) {
  var m = L.circleMarker([p.lat, p.lon], {radius:6, color:'#222', weight:1,
          fillColor: colors[p.type] || '#757575', fillOpacity:0.9});
  var d = document.createElement('div');
  d.textContent = p.id + ' - ' + p.name + ' (' + p.type + ')';
  m.bindPopup(d); m.addTo(points);
});
points.addTo(map);

var cur = L.circleMarker([D.cur.lat, D.cur.lon],
  {radius:9, color:'#fff', weight:2, fillColor:'#d32f2f', fillOpacity:1}).addTo(map);
var dc = document.createElement('div');
dc.textContent = D.cur.label + ' (' + D.cur.lat.toFixed(6) + ', ' + D.cur.lon.toFixed(6) + ')';
cur.bindPopup(dc);
if (D.openPopup) cur.openPopup();

// Fond OpenStreetMap optionnel (nécessite Internet)
var osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {maxZoom:19});
L.control.layers(null, {
  'Provinces': province, 'Communes': commune, 'Collines': collines,
  'Sous-collines': sous, 'Points d''eau': points, 'Fond OpenStreetMap (Internet)': osm
}).addTo(map);

map.setView([D.cur.lat, D.cur.lon], D.zoom);
</script></body></html>"

    ' Lit une couche : la requête doit renvoyer (nom, geojson)
    Private Function Layer(conn As MySqlConnection, sql As String,
                           Optional lat As Double = 0, Optional lon As Double = 0) As String
        Dim sb As New Text.StringBuilder("{""type"":""FeatureCollection"",""features"":[")
        Dim first As Boolean = True
        Using cmd As New MySqlCommand(sql, conn)
            cmd.CommandTimeout = 120
            cmd.Parameters.AddWithValue("@lat", lat)
            cmd.Parameters.AddWithValue("@lon", lon)
            Using r = cmd.ExecuteReader()
                While r.Read()
                    If r.IsDBNull(1) Then Continue While
                    If Not first Then sb.Append(","c)
                    first = False
                    sb.Append("{""type"":""Feature"",""properties"":{""name"":")
                    sb.Append(JsonSerializer.Serialize(If(r.IsDBNull(0), "", r.GetString(0))))
                    sb.Append("},""geometry"":").Append(r.GetString(1)).Append("}"c)
                End While
            End Using
        End Using
        sb.Append("]}")
        Return sb.ToString()
    End Function

    Public Function BuildMapHtml(lat As Double, lon As Double, label As String,
                                 includeAllPoints As Boolean, zoom As Double) As String

        Const PT As String = "ST_GeomFromText(CONCAT('POINT(', @lon, ' ', @lat, ')'))"
        Dim pays, province, commune, collines, sous, courante As String
        Dim pts As New List(Of Dictionary(Of String, Object))

        Using conn As New MySqlConnection(Session.ConnectionString)
            conn.Open()

            pays = Layer(conn, "SELECT nom_pays, ST_AsGeoJSON(geom, 4) FROM pays")
            province = Layer(conn, "SELECT nom_province, ST_AsGeoJSON(geom, 4) FROM province")
            commune = Layer(conn, "SELECT nom_commune, ST_AsGeoJSON(geom, 4) FROM commune")

            ' Collines de la commune du point
            collines = Layer(conn,
                "SELECT nom_colline, ST_AsGeoJSON(geom, 5) FROM colline WHERE id_commune = " &
                "(SELECT id_commune FROM colline WHERE ST_Contains(geom, " & PT & ") LIMIT 1)", lat, lon)

            ' Sous-collines de la colline du point
            sous = Layer(conn,
                "SELECT nom_sous_colline, ST_AsGeoJSON(geom, 5) FROM sous_colline WHERE id_colline = " &
                "(SELECT id_colline FROM colline WHERE ST_Contains(geom, " & PT & ") LIMIT 1)", lat, lon)

            ' Colline contenant le point (contour rouge)
            courante = Layer(conn,
                "SELECT nom_colline, ST_AsGeoJSON(geom, 5) FROM colline " &
                "WHERE ST_Contains(geom, " & PT & ") LIMIT 1", lat, lon)

            If includeAllPoints Then
                Using cmd As New MySqlCommand(
                    "SELECT id_wp, name_wp, type_point, latitude, longitude FROM water_point " &
                    "WHERE latitude IS NOT NULL AND longitude IS NOT NULL", conn)
                    Using r = cmd.ExecuteReader()
                        While r.Read()
                            pts.Add(New Dictionary(Of String, Object) From {
                                {"id", r.GetString("id_wp")},
                                {"name", If(r.IsDBNull(r.GetOrdinal("name_wp")), "", r.GetString("name_wp"))},
                                {"type", If(r.IsDBNull(r.GetOrdinal("type_point")), "", r.GetString("type_point"))},
                                {"lat", r.GetDouble("latitude")},
                                {"lon", r.GetDouble("longitude")}
                            })
                        End While
                    End Using
                End Using
            End If
        End Using

        Dim cur = JsonSerializer.Serialize(New Dictionary(Of String, Object) From {
            {"lat", lat}, {"lon", lon}, {"label", label}})
        Dim ptsJson = JsonSerializer.Serialize(pts)

        Dim data As String =
            "{""pays"":" & pays & ",""province"":" & province & ",""commune"":" & commune &
            ",""collines"":" & collines & ",""sous"":" & sous & ",""courante"":" & courante &
            ",""points"":" & ptsJson & ",""cur"":" & cur &
            ",""zoom"":" & zoom.ToString(Globalization.CultureInfo.InvariantCulture) &
            ",""openPopup"":" & If(includeAllPoints, "true", "false") & "}"

        ' "</" neutralisé pour ne jamais refermer la balise <script>
        Return Template.Replace("__DATA__", data.Replace("</", "<\/"))
    End Function

End Module
