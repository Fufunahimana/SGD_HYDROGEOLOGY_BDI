Imports System.Drawing
Imports System.IO
Imports System.Net
Imports System.Windows.Forms
Imports Microsoft.Web.WebView2.Core
Imports Microsoft.Web.WebView2.WinForms

' =====================================================================
'  frmDocumentViewer : affiche le document d'un point d'eau
'   - PDF et images : affichés directement (moteur WebView2 / Edge)
'   - TXT et CSV    : affichés en texte
'   - Word, Excel, PowerPoint, TIFF : pas d'aperçu intégré -> bouton
'     "Open with default app" (application installée sur le poste)
'  Formulaire construit entièrement en code : aucun designer à créer.
' =====================================================================
Public Class frmDocumentViewer
    Inherits Form

    Private Shared ReadOnly InlineExt As String() = {".pdf", ".png", ".jpg", ".jpeg", ".gif", ".bmp"}
    Private Shared ReadOnly TextExt As String() = {".txt", ".csv"}

    Private ReadOnly _doc As DocInfo
    Private ReadOnly _wv As New WebView2()
    Private ReadOnly _lblMsg As New Label()
    Private ReadOnly _btnOpen As New Button()
    Private ReadOnly _tempFile As String
    Private ReadOnly _ext As String

    Public Sub New(doc As DocInfo, idWp As String)
        _doc = doc
        _ext = Path.GetExtension(doc.FileName).ToLowerInvariant()
        Text = "Document - " & idWp & " - " & doc.FileName
        Size = New Size(1100, 800)
        MinimumSize = New Size(600, 400)
        StartPosition = FormStartPosition.CenterParent

        ' Fichier temporaire (uniquement pour les formats autorisés)
        If IsAllowedExt(doc.FileName) Then
            _tempFile = Path.Combine(Path.GetTempPath(), "hydro_doc_" & Guid.NewGuid().ToString("N") & _ext)
            File.WriteAllBytes(_tempFile, doc.Content)
        Else
            _tempFile = Nothing
        End If

        Dim top As New Panel With {.Dock = DockStyle.Top, .Height = 46}
        _btnOpen.Text = "Open with default app"
        _btnOpen.SetBounds(8, 7, 200, 32)
        _btnOpen.Enabled = (_tempFile IsNot Nothing)
        Dim btnSave As New Button With {.Text = "Save as...", .Left = 216, .Top = 7, .Width = 130, .Height = 32}
        Dim btnClose As New Button With {.Text = "Close", .Left = 354, .Top = 7, .Width = 110, .Height = 32}
        Dim lblInfo As New Label With {
            .Left = 480, .Top = 14, .AutoSize = True,
            .Text = doc.FileName & "   (" & (doc.Content.Length \ 1024) & " Ko" &
                    If(String.IsNullOrEmpty(doc.UploadedBy), "", ", chargé par " & doc.UploadedBy) &
                    If(doc.UploadedDate = DateTime.MinValue, "", " le " & doc.UploadedDate.ToString("dd/MM/yyyy")) & ")"
        }
        top.Controls.AddRange(New Control() {_btnOpen, btnSave, btnClose, lblInfo})

        _wv.Dock = DockStyle.Fill
        _lblMsg.Dock = DockStyle.Fill
        _lblMsg.TextAlign = ContentAlignment.MiddleCenter
        _lblMsg.Font = New Font(Font.FontFamily, 12.0F)
        _lblMsg.Visible = False

        Controls.Add(_wv)
        Controls.Add(_lblMsg)
        Controls.Add(top)
        _lblMsg.BringToFront()
        _wv.BringToFront()

        AddHandler _btnOpen.Click, Sub(s, ev) OpenDefault()
        AddHandler btnSave.Click, Sub(s, ev) SaveAs()
        AddHandler btnClose.Click, Sub(s, ev) Close()
        CancelButton = btnClose
    End Sub

    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Try
            Dim isInline = (_tempFile IsNot Nothing AndAlso Array.IndexOf(InlineExt, _ext) >= 0)
            Dim isText = (_tempFile IsNot Nothing AndAlso Array.IndexOf(TextExt, _ext) >= 0)
            If isInline OrElse isText Then
                Dim folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "hydrogeologyApp", "WebView2")
                Dim env = Await CoreWebView2Environment.CreateAsync(Nothing, folder)
                Await _wv.EnsureCoreWebView2Async(env)
                If isText Then
                    Dim txt = System.Text.Encoding.UTF8.GetString(_doc.Content).TrimStart(ChrW(&HFEFF))
                    If txt.Length > 1500000 Then txt = txt.Substring(0, 1500000) & vbLf & "[... texte tronqué : utilisez Save as pour le fichier complet ...]"
                    _wv.NavigateToString("<html><body style='font:13px Consolas,monospace;margin:12px'><pre style='white-space:pre-wrap'>" &
                                         WebUtility.HtmlEncode(txt) & "</pre></body></html>")
                Else
                    _wv.CoreWebView2.Navigate(New Uri(_tempFile).AbsoluteUri)
                End If
            Else
                ShowNoPreview()
            End If
        Catch ex As Exception
            ShowNoPreview()
            _lblMsg.Text = "Aperçu impossible : " & ex.Message & vbCrLf & vbCrLf & "Utilisez « Save as... »."
        End Try
    End Sub

    Private Sub ShowNoPreview()
        _wv.Visible = False
        _lblMsg.Visible = True
        _lblMsg.Text = "Aperçu non disponible pour ce format (" & _ext & ")." & vbCrLf & vbCrLf &
                       "Utilisez « Open with default app » ou « Save as... »."
    End Sub

    Private Sub OpenDefault()
        Try
            If _tempFile Is Nothing Then Return
            Process.Start(New ProcessStartInfo(_tempFile) With {.UseShellExecute = True})
        Catch ex As Exception
            MessageBox.Show("Ouverture impossible : " & ex.Message, "Document", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub SaveAs()
        Using sfd As New SaveFileDialog With {.FileName = _doc.FileName, .Title = "Enregistrer le document"}
            If sfd.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                File.WriteAllBytes(sfd.FileName, _doc.Content)
                MessageBox.Show("Document enregistré.", "Document", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Enregistrement : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        MyBase.OnFormClosed(e)
        Try
            _wv.Dispose()
        Catch
        End Try
        Try
            If _tempFile IsNot Nothing AndAlso File.Exists(_tempFile) Then File.Delete(_tempFile)
        Catch
            ' fichier encore verrouillé par une application externe : sans importance
        End Try
    End Sub

End Class
