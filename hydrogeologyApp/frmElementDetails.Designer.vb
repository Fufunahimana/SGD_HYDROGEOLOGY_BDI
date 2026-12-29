<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmElementDetails
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtSearchById = New TextBox()
        txtSearchByName = New TextBox()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        dgvListElement = New DataGridView()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnClose = New Button()
        CType(dgvListElement, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(43, 60)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(64, 22)
        Label1.TabIndex = 0
        Label1.Text = "Search"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(311, 18)
        Label2.Name = "Label2"
        Label2.Size = New Size(53, 22)
        Label2.TabIndex = 1
        Label2.Text = "By Id"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(716, 18)
        Label3.Name = "Label3"
        Label3.Size = New Size(83, 22)
        Label3.TabIndex = 1
        Label3.Text = "By Name"
        ' 
        ' txtSearchById
        ' 
        txtSearchById.Location = New Point(254, 57)
        txtSearchById.Name = "txtSearchById"
        txtSearchById.Size = New Size(269, 30)
        txtSearchById.TabIndex = 2
        ' 
        ' txtSearchByName
        ' 
        txtSearchByName.Location = New Point(647, 57)
        txtSearchByName.Name = "txtSearchByName"
        txtSearchByName.Size = New Size(269, 30)
        txtSearchByName.TabIndex = 2
        ' 
        ' dgvListElement
        ' 
        dgvListElement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvListElement.Location = New Point(43, 116)
        dgvListElement.Name = "dgvListElement"
        dgvListElement.RowHeadersWidth = 51
        dgvListElement.Size = New Size(1025, 639)
        dgvListElement.TabIndex = 3
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(43, 787)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(94, 38)
        btnUpdate.TabIndex = 4
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(184, 787)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(94, 38)
        btnDelete.TabIndex = 4
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(311, 787)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(94, 38)
        btnClose.TabIndex = 4
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' frmElementDetails
        ' 
        AutoScaleDimensions = New SizeF(11F, 22F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1694, 856)
        Controls.Add(btnClose)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(dgvListElement)
        Controls.Add(txtSearchByName)
        Controls.Add(txtSearchById)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4, 3, 4, 3)
        Name = "frmElementDetails"
        Text = "Element Details"
        CType(dgvListElement, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtSearchById As TextBox
    Friend WithEvents txtSearchByName As TextBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents dgvListElement As DataGridView
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClose As Button
End Class
