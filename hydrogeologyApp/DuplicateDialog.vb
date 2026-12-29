Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel

Public Enum DupChoice
    Cancel
    AddAnyway
    OpenExisting
End Enum

Public Class DuplicateDialog
    Inherits Form

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Choice As DupChoice = DupChoice.Cancel

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Selected As NearbyPoint

    Private ReadOnly _points As List(Of NearbyPoint)
    Private ReadOnly _dgv As New DataGridView()

    Public Sub New(points As List(Of NearbyPoint))
        _points = points
        Text = "Point(s) d'eau déjà existant(s) dans un rayon de 5 m"
        Size = New Size(860, 400)
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False

        Dim lbl As New Label With {
            .Dock = DockStyle.Top, .Height = 55, .Padding = New Padding(10, 10, 10, 0),
            .Text = "Un ou plusieurs points d'eau existent déjà à moins de 5 m de ces coordonnées (quel que soit leur nom). " &
                    "S'agit-il du même point ?"
        }

        Dim dt As New DataTable()
        dt.Columns.Add("ID")
        dt.Columns.Add("Nom")
        dt.Columns.Add("Type")
        dt.Columns.Add("X (longitude)")
        dt.Columns.Add("Y (latitude)")
        dt.Columns.Add("Distance (m)")
        For Each p In points
            dt.Rows.Add(p.Id, p.Name, p.TypePoint, p.Longitude.ToString("F6", Inv), p.Latitude.ToString("F6", Inv), p.DistanceM.ToString("F2", Inv))
        Next

        _dgv.Dock = DockStyle.Fill
        _dgv.DataSource = dt
        _dgv.ReadOnly = True
        _dgv.AllowUserToAddRows = False
        _dgv.AllowUserToDeleteRows = False
        _dgv.MultiSelect = False
        _dgv.RowHeadersVisible = False
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        For Each c As DataGridViewColumn In _dgv.Columns
            c.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        Dim pnl As New Panel With {.Dock = DockStyle.Bottom, .Height = 55}
        Dim btnAdd As New Button With {.Text = "Ajouter quand même", .Left = 10, .Top = 10, .Width = 200, .Height = 34}
        Dim btnOpen As New Button With {.Text = "Ouvrir le point sélectionné", .Left = 220, .Top = 10, .Width = 220, .Height = 34}
        Dim btnNo As New Button With {.Text = "Déjà existant - annuler", .Left = 450, .Top = 10, .Width = 220, .Height = 34}
        pnl.Controls.AddRange(New Control() {btnAdd, btnOpen, btnNo})

        AddHandler btnAdd.Click, Sub(s, ev)
                                     Choice = DupChoice.AddAnyway
                                     DialogResult = DialogResult.OK
                                 End Sub
        AddHandler btnOpen.Click, Sub(s, ev)
                                      If _dgv.CurrentRow IsNot Nothing Then
                                          Selected = _points(_dgv.CurrentRow.Index)
                                          Choice = DupChoice.OpenExisting
                                          DialogResult = DialogResult.OK
                                      End If
                                  End Sub
        AddHandler btnNo.Click, Sub(s, ev)
                                    Choice = DupChoice.Cancel
                                    DialogResult = DialogResult.Cancel
                                End Sub
        CancelButton = btnNo

        Controls.Add(_dgv)
        Controls.Add(pnl)
        Controls.Add(lbl)
        _dgv.BringToFront()
    End Sub
End Class
