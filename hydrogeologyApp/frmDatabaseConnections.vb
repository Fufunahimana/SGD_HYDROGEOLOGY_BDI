Public Class frmDatabaseConnections

    Private connections As List(Of DbConnection)
    Private Sub frmDatabaseConnections_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connections = ConnectionManager.Load()
        RefreshGrid()
    End Sub
    Private Sub RefreshGrid()
        dgvConnections.Rows.Clear()
        For Each c In connections
            Dim idx = dgvConnections.Rows.Add(c.Name, c.Server, c.Database, c.Port)
            dgvConnections.Rows(idx).Tag = c
            If c.IsDefault Then dgvConnections.Rows(idx).DefaultCellStyle.Font = New Font(dgvConnections.Font, FontStyle.Bold)
        Next
    End Sub
    Private Sub dgvConnections_SelectionChanged(sender As Object, e As EventArgs) Handles dgvConnections.SelectionChanged
        Dim hasSelection As Boolean = dgvConnections.CurrentRow IsNot Nothing AndAlso Not dgvConnections.CurrentRow.IsNewRow
        btnTestConnection.Enabled = hasSelection
        btnMakeDefault.Enabled = hasSelection
        btnRemoveConnection.Enabled = hasSelection
    End Sub
    Private Sub btnMakeDefault_Click(sender As Object, e As EventArgs) Handles btnMakeDefault.Click
        If dgvConnections.CurrentRow Is Nothing OrElse dgvConnections.CurrentRow.IsNewRow Then Return
        Dim selected = TryCast(dgvConnections.CurrentRow.Tag, DbConnection)
        If selected Is Nothing Then Return
        For Each c In connections
            c.IsDefault = (c Is selected)
        Next
        RefreshGrid()
    End Sub

    Private Sub btnRemoveConnection_Click(sender As Object, e As EventArgs) Handles btnRemoveConnection.Click
        If dgvConnections.CurrentRow Is Nothing OrElse dgvConnections.CurrentRow.IsNewRow Then Return
        Dim selected = TryCast(dgvConnections.CurrentRow.Tag, DbConnection)
        If selected IsNot Nothing Then connections.Remove(selected)
        RefreshGrid()
    End Sub
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        dgvConnections.EndEdit()

        Dim result As New List(Of DbConnection)

        For Each row As DataGridViewRow In dgvConnections.Rows
            If row.IsNewRow Then Continue For
            Dim name = Convert.ToString(row.Cells(0).Value)
            If String.IsNullOrWhiteSpace(name) Then Continue For

            Dim port As Integer = 3306
            Integer.TryParse(Convert.ToString(row.Cells(3).Value), port)

            Dim old = TryCast(row.Tag, DbConnection)
            result.Add(New DbConnection With {
            .Name = name.Trim(),
            .Server = Convert.ToString(row.Cells(1).Value),
            .Database = Convert.ToString(row.Cells(2).Value),
            .Port = port,
            .IsDefault = (old IsNot Nothing AndAlso old.IsDefault)
        })
        Next

        If result.Count = 0 Then
            MessageBox.Show("Ajoutez au moins une connexion.")
            Return
        End If

        If Not result.Any(Function(c) c.IsDefault) Then result(0).IsDefault = True

        Try
            ConnectionManager.Save(result)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Erreur de sauvegarde : " & ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class