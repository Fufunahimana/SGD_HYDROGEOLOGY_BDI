Imports System.ComponentModel
Imports MySqlConnector

' =====================================================================================
' frmElementDetails : liste des éléments (table element_details)
'   txtSearchById / txtSearchByName : filtres en direct
'   dgvListElement                  : liste
'   Button1 = Update  (renvoie l'élément choisi à frmMetaData)
'   Button2 = Delete
'   Button3 = Close
' (vous pouvez renommer Button1/2/3 en btnUpdate/btnDelete/btnClose dans le designer :
'  Visual Studio met à jour les "Handles" automatiquement)
' =====================================================================================
Public Class frmElementDetails

    ''' <summary>ID de l'élément choisi avec Update (0 = aucun). Lu par frmMetaData.</summary>
    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SelectedId As Integer = 0

    Private Sub frmElementDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ApplyLayout()
            ConfigGrid()
            RefreshGrid()
        Catch ex As Exception
            MessageBox.Show("Initialisation : " & ex.Message, "Element", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>Fenêtre maximisée : la grille occupe tout l'espace, les boutons restent en bas.</summary>
    Private Sub ApplyLayout()
        dgvListElement.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        For Each b As Button In New Button() {btnUpdate, btnDelete, btnClose}
            b.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        Next
    End Sub

    Private Sub ConfigGrid()
        With dgvListElement
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With
    End Sub

    Private Sub RefreshGrid()
        dgvListElement.DataSource = ElementRepo.GetTable(txtSearchById.Text, txtSearchByName.Text)
    End Sub

    Private Function CurrentId() As Integer
        If dgvListElement.CurrentRow Is Nothing Then Return 0
        Dim v As Object = dgvListElement.CurrentRow.Cells("ID").Value
        If v Is Nothing OrElse v Is DBNull.Value Then Return 0
        Return Convert.ToInt32(v)
    End Function

    ' ------------------------------------------------------------------ FILTRES
    Private Sub txtSearchById_TextChanged(sender As Object, e As EventArgs) Handles txtSearchById.TextChanged
        Try
            RefreshGrid()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Recherche", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtSearchByName_TextChanged(sender As Object, e As EventArgs) Handles txtSearchByName.TextChanged
        Try
            RefreshGrid()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Recherche", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ------------------------------------------------------------------ BOUTONS
    ''' <summary>Update : renvoie l'élément sélectionné au formulaire principal.</summary>
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim id As Integer = CurrentId()
        If id = 0 Then
            MessageBox.Show("Sélectionnez d'abord un élément dans la liste.", "Update")
            Return
        End If
        SelectedId = id
        Me.DialogResult = DialogResult.OK
    End Sub

    ' double-clic sur une ligne = Update
    Private Sub dgvListElement_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvListElement.CellDoubleClick
        If e.RowIndex >= 0 Then Button1_Click(sender, EventArgs.Empty)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim id As Integer = CurrentId()
            If id = 0 Then
                MessageBox.Show("Sélectionnez d'abord un élément dans la liste.", "Delete")
                Return
            End If
            Dim nm As String = Convert.ToString(dgvListElement.CurrentRow.Cells("Name").Value)
            If MessageBox.Show("Supprimer définitivement l'élément " & id & " - " & nm & " ?", "Suppression",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            ElementRepo.Delete(id)
            RefreshGrid()
        Catch ex As MySqlException When ex.Number = 1451
            MessageBox.Show("Suppression impossible : cet élément est utilisé par d'autres données (mesures, laboratoire...). " &
                            "Supprimez-les d'abord.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Suppression : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

End Class