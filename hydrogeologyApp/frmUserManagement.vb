Imports System.Collections.Specialized.BitVector32
Imports System.Text.RegularExpressions
Imports MySqlConnector

Public Class frmUserManagement

    Private Const UserHost As String = "localhost"

    ' ---------- Chargement ----------
    Private Sub frmUserManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbUserRole.Items.AddRange(New String() {
            "ClimsoftAdmin", "ClimsoftDeveloper", "ClimsoftOperator", "ClimsoftViewer"})
        LoadUsers()
        ClearForm()
    End Sub

    Private Sub LoadUsers()
        Try
            Using conn As New MySqlConnection(Session.ConnectionString)
                conn.Open()
                dgvUsers.AutoGenerateColumns = True
                Using da As New MySqlDataAdapter("SELECT userName, userRole, entry_status FROM userrecords ORDER BY userName", conn)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvUsers.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur de chargement : " & ex.Message)
        End Try
    End Sub

    ' ---------- Etat du formulaire ----------
    Private Sub ClearForm()
        txtUserName.Clear()
        txtPassword.Clear()
        txtConfirmPassword.Clear()
        cmbUserRole.SelectedIndex = -1
        txtUserName.Enabled = True
        btnAddNew.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
        dgvUsers.ClearSelection()
        txtUserName.Select()
    End Sub

    Private Sub dgvUsers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsers.SelectionChanged
        If dgvUsers.CurrentRow Is Nothing OrElse Not dgvUsers.CurrentRow.Selected Then Return
        txtUserName.Text = Convert.ToString(dgvUsers.CurrentRow.Cells("userName").Value)
        cmbUserRole.SelectedItem = Convert.ToString(dgvUsers.CurrentRow.Cells("userRole").Value)
        txtPassword.Clear()
        txtConfirmPassword.Clear()
        txtUserName.Enabled = False      ' on ne renomme pas un compte
        btnAddNew.Enabled = False
        btnUpdate.Enabled = True
        btnDelete.Enabled = True
    End Sub

    ' ---------- Validation et outils ----------
    Private Function IsValidUserName(name As String) As Boolean
        Return Regex.IsMatch(name, "^[A-Za-z0-9_]{3,32}$")
    End Function

    Private Function PrivilegesFor(role As String) As String
        Select Case role
            Case "ClimsoftAdmin", "ClimsoftDeveloper"
                Return "ALL PRIVILEGES"
            Case "ClimsoftOperator"
                Return "SELECT, INSERT, UPDATE"
            Case Else
                Return "SELECT"
        End Select
    End Function

    Private Function DbName() As String
        Dim name As String = Session.CurrentConnection.Database
        If Not Regex.IsMatch(name, "^[A-Za-z0-9_]+$") Then Throw New Exception("Nom de base invalide.")
        Return name
    End Function

    Private Sub Exec(conn As MySqlConnection, sql As String)
        Using cmd As New MySqlCommand(sql, conn)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' ---------- Add New ----------
    Private Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        Dim user = txtUserName.Text.Trim()

        If Not IsValidUserName(user) Then
            MessageBox.Show("Nom d'utilisateur : 3 à 32 caractères (lettres, chiffres, _).")
            Return
        End If
        If cmbUserRole.SelectedIndex < 0 Then
            MessageBox.Show("Choisissez un rôle.")
            Return
        End If
        If txtPassword.Text.Length < 8 Then
            MessageBox.Show("Le mot de passe doit contenir au moins 8 caractères.")
            Return
        End If
        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("Les mots de passe ne correspondent pas.")
            Return
        End If

        Try
            Dim role = cmbUserRole.SelectedItem.ToString()
            Dim pwd = MySqlHelper.EscapeString(txtPassword.Text)

            Using conn As New MySqlConnection(Session.ConnectionString)
                conn.Open()
                Exec(conn, $"CREATE USER '{user}'@'{UserHost}' IDENTIFIED BY '{pwd}'")
                Exec(conn, $"GRANT {PrivilegesFor(role)} ON `{DbName()}`.* TO '{user}'@'{UserHost}'")
                Exec(conn, "FLUSH PRIVILEGES")

                Using cmd As New MySqlCommand("INSERT INTO userrecords (userName, userRole) VALUES (@u, @r)", conn)
                    cmd.Parameters.AddWithValue("@u", user)
                    cmd.Parameters.AddWithValue("@r", role)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Utilisateur créé.")
            LoadUsers()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' ---------- Update ----------
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If cmbUserRole.SelectedIndex < 0 Then
            MessageBox.Show("Choisissez un rôle.")
            Return
        End If

        Dim changePwd As Boolean = txtPassword.Text <> ""
        If changePwd Then
            If txtPassword.Text.Length < 8 Then
                MessageBox.Show("Le mot de passe doit contenir au moins 8 caractères.")
                Return
            End If
            If txtPassword.Text <> txtConfirmPassword.Text Then
                MessageBox.Show("Les mots de passe ne correspondent pas.")
                Return
            End If
        End If

        Try
            Dim user = txtUserName.Text
            Dim role = cmbUserRole.SelectedItem.ToString()

            Using conn As New MySqlConnection(Session.ConnectionString)
                conn.Open()
                If changePwd Then
                    Exec(conn, $"ALTER USER '{user}'@'{UserHost}' IDENTIFIED BY '{MySqlHelper.EscapeString(txtPassword.Text)}'")
                End If
                Exec(conn, $"REVOKE ALL PRIVILEGES, GRANT OPTION FROM '{user}'@'{UserHost}'")
                Exec(conn, $"GRANT {PrivilegesFor(role)} ON `{DbName()}`.* TO '{user}'@'{UserHost}'")
                Exec(conn, "FLUSH PRIVILEGES")

                Using cmd As New MySqlCommand("UPDATE userrecords SET userRole=@r WHERE userName=@u", conn)
                    cmd.Parameters.AddWithValue("@u", user)
                    cmd.Parameters.AddWithValue("@r", role)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Utilisateur mis à jour.")
            LoadUsers()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' ---------- Delete ----------
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim user = txtUserName.Text

        If String.Equals(user, Session.CurrentUser, StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show("Vous ne pouvez pas supprimer votre propre compte.")
            Return
        End If

        If MessageBox.Show($"Supprimer l'utilisateur '{user}' ?", "Confirmation",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return

        Try
            Using conn As New MySqlConnection(Session.ConnectionString)
                conn.Open()
                Exec(conn, $"DROP USER '{user}'@'{UserHost}'")
                Exec(conn, "FLUSH PRIVILEGES")

                Using cmd As New MySqlCommand("DELETE FROM userrecords WHERE userName=@u", conn)
                    cmd.Parameters.AddWithValue("@u", user)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LoadUsers()
            ClearForm()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' ---------- Refresh Privileges ----------
    Private Sub btnRefreshPrivileges_Click(sender As Object, e As EventArgs) Handles btnRefreshPrivileges.Click
        Try
            Using conn As New MySqlConnection(Session.ConnectionString)
                conn.Open()
                Exec(conn, "FLUSH PRIVILEGES")
            End Using
            MessageBox.Show("Privilèges actualisés.")
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    Private Sub dgvUsers_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellContentClick

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If MessageBox.Show("Quitter l'application ?", "Fermer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub
End Class