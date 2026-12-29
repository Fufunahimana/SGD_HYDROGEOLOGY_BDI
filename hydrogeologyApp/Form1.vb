Imports MySqlConnector
Public Class LoginPage
    Public Sub ResetForm()
        txtPassword.Clear()
        LoadDatabases()

        If My.Settings.RememberUsername Then
            txtUsername.Text = My.Settings.SavedUsername
            txtPassword.Select()
        Else
            txtUsername.Clear()
            txtUsername.Select()
        End If
    End Sub
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Dim selected = TryCast(cmbDatabase.SelectedItem, DbConnection)
        If selected Is Nothing Then
            MessageBox.Show("Choisissez une base de données.")
            Return
        End If

        Dim cs = ConnectionManager.BuildConnectionString(selected, txtUsername.Text, txtPassword.Text)

        Try
            Using conn As New MySqlConnection(cs)
                conn.Open()
            End Using
            Session.CurrentConnection = selected
            Session.CurrentUser = txtUsername.Text.Trim()
            Session.ConnectionString = cs
            Dim menu As New MainMenu()
            menu.Show()
            Me.Hide()
            ' Ici : ouvrir ton formulaire principal
        Catch ex As Exception
            MessageBox.Show("Échec de connexion : " & ex.Message)
        End Try
        If chkRemember.Checked Then
            My.Settings.RememberUsername = True
            My.Settings.SavedUsername = txtUsername.Text.Trim()
        Else
            My.Settings.RememberUsername = False
            My.Settings.SavedUsername = ""
        End If
        My.Settings.Save()
    End Sub
    Private Sub LoginPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDatabases()
        chkRemember.Checked = My.Settings.RememberUsername
        If My.Settings.RememberUsername Then
            txtUsername.Text = My.Settings.SavedUsername
            txtPassword.Select()   ' met le curseur directement sur le mot de passe
        End If
    End Sub

    Private Sub LoadDatabases()
        Dim list As List(Of DbConnection) = ConnectionManager.Load()

        cmbDatabase.DataSource = Nothing
        cmbDatabase.DataSource = list   ' affiche le Name grâce au ToString de DbConnection

        Dim def As DbConnection = list.FirstOrDefault(Function(c) c.IsDefault)
        If def IsNot Nothing Then
            cmbDatabase.SelectedItem = def
        ElseIf list.Count > 0 Then
            cmbDatabase.SelectedIndex = 0
        End If
    End Sub

    Private Sub lnkManageDB_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkManageDB.LinkClicked
        Using frm As New frmDatabaseConnections()
            If frm.ShowDialog(Me) = DialogResult.OK Then
                LoadDatabases()
            End If
        End Using
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If MessageBox.Show("Quitter l'application ?", "Fermer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
