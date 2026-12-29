Imports System.Windows.Forms
Imports MySqlConnector

Public Class frmDuplicates
    Inherits Form

    Public Sub New(nearby As DataTable, radiusMeters As Double)
        Me.Text = "Points d'eau proches détectés"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterParent
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ClientSize = New Size(620, 300)

        Dim lbl As New Label With {
            .Text = $"{nearby.Rows.Count} point(s) d'eau existant(s) dans un rayon de {radiusMeters:0} m." &
                    vbCrLf & "Est-ce le même point, ou un autre point à ajouter ?",
            .Left = 12, .Top = 10, .Width = 596, .Height = 40,
            .ForeColor = Color.DarkRed
        }

        Dim dgv As New DataGridView With {
            .Left = 12, .Top = 55, .Width = 596, .Height = 180,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .BackgroundColor = Color.DarkGray,
            .DataSource = nearby
        }

        Dim btnAdd As New Button With {
            .Text = "Autre point : ajouter quand même",
            .Left = 12, .Top = 250, .Width = 250, .Height = 32,
            .DialogResult = DialogResult.Yes
        }
        Dim btnSame As New Button With {
            .Text = "Déjà existant : annuler",
            .Left = 340, .Top = 250, .Width = 268, .Height = 32,
            .DialogResult = DialogResult.No
        }

        Me.Controls.AddRange(New Control() {lbl, dgv, btnAdd, btnSame})
        Me.CancelButton = btnSame   ' Échap = ne pas ajouter (choix le plus sûr)
    End Sub
    Private Const DuplicateRadiusMeters As Double = 5

    ' Renvoie les points d'eau situés à moins de radiusMeters mètres
    Private Function FindNearby(lat As Double, lon As Double, radiusMeters As Double) As DataTable
        ' Pré-filtre rapide (rectangle) : 1° de latitude ≈ 111 320 m
        Dim dLat As Double = (radiusMeters * 2) / 111320.0
        Dim dLon As Double = dLat / Math.Max(Math.Cos(lat * Math.PI / 180.0), 0.01)

        Dim sql As String =
            "SELECT id_wp, name_wp, type_point, latitude, longitude, distance_m FROM (" &
            "  SELECT id_wp, name_wp, type_point, latitude, longitude," &
            "    ROUND(6371000 * 2 * ASIN(SQRT(" &
            "      POW(SIN(RADIANS(latitude - @lat) / 2), 2) + " &
            "      COS(RADIANS(@lat)) * COS(RADIANS(latitude)) * " &
            "      POW(SIN(RADIANS(longitude - @lon) / 2), 2))), 1) AS distance_m " &
            "  FROM water_point " &
            "  WHERE latitude IS NOT NULL AND longitude IS NOT NULL " &
            "    AND latitude  BETWEEN @lat - @dlat AND @lat + @dlat " &
            "    AND longitude BETWEEN @lon - @dlon AND @lon + @dlon" &
            ") t WHERE distance_m <= @radius ORDER BY distance_m"

        Dim dt As New DataTable()
        Using conn As New MySqlConnection(Session.ConnectionString)
            conn.Open()
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@lat", lat)
                cmd.Parameters.AddWithValue("@lon", lon)
                cmd.Parameters.AddWithValue("@dlat", dLat)
                cmd.Parameters.AddWithValue("@dlon", dLon)
                cmd.Parameters.AddWithValue("@radius", radiusMeters)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ' True = on peut enregistrer, False = l'utilisateur annule
    Private Function ConfirmNoDuplicate(lat As Double, lon As Double) As Boolean
        Dim nearby As DataTable
        Try
            nearby = FindNearby(lat, lon, DuplicateRadiusMeters)
        Catch ex As Exception
            MessageBox.Show("Impossible de vérifier les doublons : " & ex.Message)
            Return False   ' dans le doute, on n'enregistre pas
        End Try

        If nearby.Rows.Count = 0 Then Return True

        Using frm As New frmDuplicates(nearby, DuplicateRadiusMeters)
            Return frm.ShowDialog(Me) = DialogResult.Yes
        End Using
    End Function
End Class
