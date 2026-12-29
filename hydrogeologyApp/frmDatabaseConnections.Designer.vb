<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDatabaseConnections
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
        dgvConnections = New DataGridView()
        colName = New DataGridViewTextBoxColumn()
        colServer = New DataGridViewTextBoxColumn()
        colDatabase = New DataGridViewTextBoxColumn()
        colPort = New DataGridViewTextBoxColumn()
        grpExamples = New GroupBox()
        Label4 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        portNumber = New Label()
        databaseName = New Label()
        Label3 = New Label()
        datBaseExemple = New Label()
        IpExemple = New Label()
        ServerAddress = New Label()
        grpSelection = New GroupBox()
        btnRemoveConnection = New Button()
        btnTestConnection = New Button()
        btnMakeDefault = New Button()
        Label10 = New Label()
        Label13 = New Label()
        btnOK = New Button()
        btnCancel = New Button()
        CType(dgvConnections, ComponentModel.ISupportInitialize).BeginInit()
        grpExamples.SuspendLayout()
        grpSelection.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvConnections
        ' 
        dgvConnections.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvConnections.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvConnections.Columns.AddRange(New DataGridViewColumn() {colName, colServer, colDatabase, colPort})
        dgvConnections.Location = New Point(12, 12)
        dgvConnections.Name = "dgvConnections"
        dgvConnections.RowHeadersWidth = 51
        dgvConnections.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvConnections.Size = New Size(822, 185)
        dgvConnections.TabIndex = 0
        ' 
        ' colName
        ' 
        colName.HeaderText = "Connection name"
        colName.MinimumWidth = 6
        colName.Name = "colName"
        ' 
        ' colServer
        ' 
        colServer.HeaderText = "Server address"
        colServer.MinimumWidth = 6
        colServer.Name = "colServer"
        ' 
        ' colDatabase
        ' 
        colDatabase.HeaderText = "Database name"
        colDatabase.MinimumWidth = 6
        colDatabase.Name = "colDatabase"
        ' 
        ' colPort
        ' 
        colPort.HeaderText = "Port number"
        colPort.MinimumWidth = 6
        colPort.Name = "colPort"
        ' 
        ' grpExamples
        ' 
        grpExamples.Controls.Add(Label4)
        grpExamples.Controls.Add(Label2)
        grpExamples.Controls.Add(Label1)
        grpExamples.Controls.Add(portNumber)
        grpExamples.Controls.Add(databaseName)
        grpExamples.Controls.Add(Label3)
        grpExamples.Controls.Add(datBaseExemple)
        grpExamples.Controls.Add(IpExemple)
        grpExamples.Controls.Add(ServerAddress)
        grpExamples.Location = New Point(12, 223)
        grpExamples.Name = "grpExamples"
        grpExamples.Size = New Size(463, 215)
        grpExamples.TabIndex = 1
        grpExamples.TabStop = False
        grpExamples.Text = "Example connections"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(300, 113)
        Label4.Name = "Label4"
        Label4.Size = New Size(130, 22)
        Label4.TabIndex = 8
        Label4.Text = "MySQL default"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(300, 143)
        Label2.Name = "Label2"
        Label2.Size = New Size(144, 22)
        Label2.TabIndex = 7
        Label2.Text = "MariaDB default"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(207, 142)
        Label1.Name = "Label1"
        Label1.Size = New Size(50, 23)
        Label1.TabIndex = 6
        Label1.Text = "3308"
        ' 
        ' portNumber
        ' 
        portNumber.AutoSize = True
        portNumber.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        portNumber.Location = New Point(25, 115)
        portNumber.Name = "portNumber"
        portNumber.Size = New Size(106, 22)
        portNumber.TabIndex = 5
        portNumber.Text = "Port number"
        ' 
        ' databaseName
        ' 
        databaseName.AutoSize = True
        databaseName.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        databaseName.Location = New Point(25, 79)
        databaseName.Name = "databaseName"
        databaseName.Size = New Size(129, 22)
        databaseName.TabIndex = 4
        databaseName.Text = "Database name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(207, 112)
        Label3.Name = "Label3"
        Label3.Size = New Size(50, 23)
        Label3.TabIndex = 3
        Label3.Text = "3306"
        ' 
        ' datBaseExemple
        ' 
        datBaseExemple.AutoSize = True
        datBaseExemple.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        datBaseExemple.Location = New Point(207, 79)
        datBaseExemple.Name = "datBaseExemple"
        datBaseExemple.Size = New Size(199, 23)
        datBaseExemple.TabIndex = 2
        datBaseExemple.Text = "climsoft_hydrogeology"
        ' 
        ' IpExemple
        ' 
        IpExemple.AutoSize = True
        IpExemple.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        IpExemple.Location = New Point(207, 36)
        IpExemple.Name = "IpExemple"
        IpExemple.Size = New Size(85, 23)
        IpExemple.TabIndex = 1
        IpExemple.Text = "127.0.0.1"
        ' 
        ' ServerAddress
        ' 
        ServerAddress.AutoSize = True
        ServerAddress.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        ServerAddress.Location = New Point(25, 36)
        ServerAddress.Name = "ServerAddress"
        ServerAddress.Size = New Size(129, 22)
        ServerAddress.TabIndex = 0
        ServerAddress.Text = "Server address"
        ' 
        ' grpSelection
        ' 
        grpSelection.Controls.Add(btnRemoveConnection)
        grpSelection.Controls.Add(btnTestConnection)
        grpSelection.Controls.Add(btnMakeDefault)
        grpSelection.Controls.Add(Label10)
        grpSelection.Controls.Add(Label13)
        grpSelection.Location = New Point(492, 223)
        grpSelection.Name = "grpSelection"
        grpSelection.Size = New Size(332, 177)
        grpSelection.TabIndex = 9
        grpSelection.TabStop = False
        grpSelection.Text = "Current selection"
        ' 
        ' btnRemoveConnection
        ' 
        btnRemoveConnection.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRemoveConnection.Location = New Point(22, 124)
        btnRemoveConnection.Name = "btnRemoveConnection"
        btnRemoveConnection.Size = New Size(262, 41)
        btnRemoveConnection.TabIndex = 8
        btnRemoveConnection.Text = "Remove connection"
        btnRemoveConnection.UseVisualStyleBackColor = True
        ' 
        ' btnTestConnection
        ' 
        btnTestConnection.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnTestConnection.Location = New Point(22, 77)
        btnTestConnection.Name = "btnTestConnection"
        btnTestConnection.Size = New Size(262, 41)
        btnTestConnection.TabIndex = 7
        btnTestConnection.Text = "Test connection"
        btnTestConnection.UseVisualStyleBackColor = True
        ' 
        ' btnMakeDefault
        ' 
        btnMakeDefault.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnMakeDefault.Location = New Point(22, 30)
        btnMakeDefault.Name = "btnMakeDefault"
        btnMakeDefault.Size = New Size(262, 41)
        btnMakeDefault.TabIndex = 6
        btnMakeDefault.Text = "Make default"
        btnMakeDefault.UseVisualStyleBackColor = True
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(207, 112)
        Label10.Name = "Label10"
        Label10.Size = New Size(0, 23)
        Label10.TabIndex = 3
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(184, 23)
        Label13.Name = "Label13"
        Label13.Size = New Size(0, 22)
        Label13.TabIndex = 0
        ' 
        ' btnOK
        ' 
        btnOK.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnOK.Location = New Point(492, 406)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(94, 44)
        btnOK.TabIndex = 10
        btnOK.Text = "OK"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.Location = New Point(605, 409)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 41)
        btnCancel.TabIndex = 11
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' frmDatabaseConnections
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(836, 450)
        Controls.Add(btnCancel)
        Controls.Add(btnOK)
        Controls.Add(grpSelection)
        Controls.Add(grpExamples)
        Controls.Add(dgvConnections)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "frmDatabaseConnections"
        StartPosition = FormStartPosition.CenterParent
        Text = "Database Connections"
        CType(dgvConnections, ComponentModel.ISupportInitialize).EndInit()
        grpExamples.ResumeLayout(False)
        grpExamples.PerformLayout()
        grpSelection.ResumeLayout(False)
        grpSelection.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvConnections As DataGridView
    Friend WithEvents colName As DataGridViewTextBoxColumn
    Friend WithEvents colServer As DataGridViewTextBoxColumn
    Friend WithEvents colDatabase As DataGridViewTextBoxColumn
    Friend WithEvents colPort As DataGridViewTextBoxColumn
    Friend WithEvents grpExamples As GroupBox
    Friend WithEvents portNumber As Label
    Friend WithEvents databaseName As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents datBaseExemple As Label
    Friend WithEvents IpExemple As Label
    Friend WithEvents ServerAddress As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents grpSelection As GroupBox
    Friend WithEvents btnMakeDefault As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents btnRemoveConnection As Button
    Friend WithEvents btnTestConnection As Button
    Friend WithEvents btnOK As Button
    Friend WithEvents btnCancel As Button
End Class
