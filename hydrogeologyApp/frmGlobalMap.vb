Imports Microsoft.Web.WebView2.WinForms

Public Class frmGlobalMap

    Private _map As MapHost
    Private ReadOnly _lat As Double
    Private ReadOnly _lon As Double
    Private ReadOnly _label As String

    Public Sub New(lat As Double, lon As Double, label As String)
        InitializeComponent()
        _lat = lat
        _lon = lon
        _label = label
        Me.Text = "Carte - " & label
        Me.WindowState = FormWindowState.Maximized
    End Sub
    Private Async Sub frmGlobalMap_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Try
            _map = New MapHost(webViewGlobal)
            Await _map.InitAsync()
            _map.ShowPoint(_lat, _lon, _label)
            _map.ShowAll(GetAllPointsJson())
        Catch ex As Exception
            MessageBox.Show("Carte : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        ' Les limites administratives sont un bonus : si elles échouent, le point reste affiché
        Try
            _map.ShowBoundary(GetBoundariesGeoJson(_lat, _lon))
        Catch
        End Try
    End Sub

    Private Sub frmGlobalMap_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class