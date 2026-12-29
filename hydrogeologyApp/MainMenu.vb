Public Class MainMenu

    Private Sub picClose_Click(sender As Object, e As EventArgs) Handles picClose.Click
        If MessageBox.Show("Voulez-vous fermer la fenêtre ?", "Fermer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    Private Sub picUsers_Click(sender As Object, e As EventArgs) Handles picUsers.Click
        Using frm As New frmUserManagement()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub MainMenu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ' Efface la session
        Session.CurrentUser = Nothing
        Session.CurrentPassword = Nothing
        Session.ConnectionString = Nothing

        ' Réaffiche le login (il était seulement caché avec Me.Hide())
        For Each f As Form In Application.OpenForms
            If TypeOf f Is LoginPage Then
                Dim login = DirectCast(f, LoginPage)
                login.ResetForm()
                login.Show()
                Return
            End If
        Next

        ' Sécurité : si le login n'existe plus, on en crée un nouveau
        Dim newLogin As New LoginPage()
        newLogin.Show()
    End Sub

    Private Sub picMetadata_Click(sender As Object, e As EventArgs) Handles picMetadata.Click
        Using frm As New frmMetaData()
            frm.ShowDialog(Me)
        End Using
    End Sub
End Class