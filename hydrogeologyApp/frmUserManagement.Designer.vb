<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUserManagement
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
        txtUserName = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        txtConfirmPassword = New TextBox()
        txtPassword = New TextBox()
        Label6 = New Label()
        Label7 = New Label()
        cmbUserRole = New ComboBox()
        btnAddNew = New Button()
        btnHelp = New Button()
        btnClose = New Button()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnRefreshPrivileges = New Button()
        chkMultipleRoles = New CheckBox()
        dgvUsers = New DataGridView()
        CType(dgvUsers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Red
        Label1.Location = New Point(116, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(785, 25)
        Label1.TabIndex = 0
        Label1.Text = "To delete or update user account, first select the username on the grid display"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(12, 70)
        Label2.Name = "Label2"
        Label2.Size = New Size(114, 25)
        Label2.TabIndex = 1
        Label2.Text = "Username"
        ' 
        ' txtUserName
        ' 
        txtUserName.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUserName.Location = New Point(206, 70)
        txtUserName.Name = "txtUserName"
        txtUserName.Size = New Size(307, 30)
        txtUserName.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(1, 239)
        Label3.Name = "Label3"
        Label3.Size = New Size(199, 25)
        Label3.TabIndex = 3
        Label3.Text = "Confirm Password"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(236, 348)
        Label4.Name = "Label4"
        Label4.Size = New Size(208, 25)
        Label4.TabIndex = 5
        Label4.Text = "Multiple User Roles"
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtConfirmPassword.Location = New Point(206, 234)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.PasswordChar = "*"c
        txtConfirmPassword.Size = New Size(307, 30)
        txtConfirmPassword.TabIndex = 8
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(206, 184)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(307, 30)
        txtPassword.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(12, 189)
        Label6.Name = "Label6"
        Label6.Size = New Size(109, 25)
        Label6.TabIndex = 9
        Label6.Text = "Password"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(12, 131)
        Label7.Name = "Label7"
        Label7.Size = New Size(114, 25)
        Label7.TabIndex = 11
        Label7.Text = "Username"
        ' 
        ' cmbUserRole
        ' 
        cmbUserRole.FormattingEnabled = True
        cmbUserRole.Items.AddRange(New Object() {"ClimsoftAdmi", "ClimsoftDeveloper", "ClimsoftMetadata", "ClimsoftOperator", "ClimsoftOperatorSupervisor", "ClimsoftProducts", "ClimsoftQC", "ClimsoftRainfall", "ClimsoftTranslator", "ClimsoftInventory"})
        cmbUserRole.Location = New Point(206, 118)
        cmbUserRole.Name = "cmbUserRole"
        cmbUserRole.Size = New Size(307, 28)
        cmbUserRole.TabIndex = 13
        ' 
        ' btnAddNew
        ' 
        btnAddNew.Location = New Point(114, 286)
        btnAddNew.Name = "btnAddNew"
        btnAddNew.Size = New Size(79, 29)
        btnAddNew.TabIndex = 14
        btnAddNew.Text = "Add New"
        btnAddNew.UseVisualStyleBackColor = True
        ' 
        ' btnHelp
        ' 
        btnHelp.Location = New Point(464, 286)
        btnHelp.Name = "btnHelp"
        btnHelp.Size = New Size(79, 29)
        btnHelp.TabIndex = 15
        btnHelp.Text = "Help"
        btnHelp.UseVisualStyleBackColor = True
        ' 
        ' btnClose
        ' 
        btnClose.DialogResult = DialogResult.Cancel
        btnClose.Location = New Point(379, 286)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(79, 29)
        btnClose.TabIndex = 16
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.ForeColor = Color.Red
        btnDelete.Location = New Point(294, 286)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(79, 29)
        btnDelete.TabIndex = 17
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(209, 286)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(79, 29)
        btnUpdate.TabIndex = 18
        btnUpdate.Text = "BUpdate"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnRefreshPrivileges
        ' 
        btnRefreshPrivileges.Location = New Point(677, 330)
        btnRefreshPrivileges.Name = "btnRefreshPrivileges"
        btnRefreshPrivileges.Size = New Size(205, 38)
        btnRefreshPrivileges.TabIndex = 19
        btnRefreshPrivileges.Text = "Refresh Privileges"
        btnRefreshPrivileges.UseVisualStyleBackColor = True
        ' 
        ' chkMultipleRoles
        ' 
        chkMultipleRoles.AutoSize = True
        chkMultipleRoles.Location = New Point(162, 356)
        chkMultipleRoles.Name = "chkMultipleRoles"
        chkMultipleRoles.Size = New Size(18, 17)
        chkMultipleRoles.TabIndex = 20
        chkMultipleRoles.UseVisualStyleBackColor = True
        ' 
        ' dgvUsers
        ' 
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvUsers.Location = New Point(549, 70)
        dgvUsers.Name = "dgvUsers"
        dgvUsers.RowHeadersWidth = 51
        dgvUsers.Size = New Size(426, 245)
        dgvUsers.TabIndex = 21
        ' 
        ' frmUserManagement
        ' 
        AcceptButton = btnAddNew
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnClose
        ClientSize = New Size(982, 403)
        Controls.Add(dgvUsers)
        Controls.Add(chkMultipleRoles)
        Controls.Add(btnRefreshPrivileges)
        Controls.Add(btnUpdate)
        Controls.Add(btnDelete)
        Controls.Add(btnClose)
        Controls.Add(btnHelp)
        Controls.Add(btnAddNew)
        Controls.Add(cmbUserRole)
        Controls.Add(Label7)
        Controls.Add(txtPassword)
        Controls.Add(Label6)
        Controls.Add(txtConfirmPassword)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(txtUserName)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MinimizeBox = False
        Name = "frmUserManagement"
        StartPosition = FormStartPosition.CenterParent
        Text = "User Management"
        CType(dgvUsers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUserName As TextBox
    Private WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents cmbUserRole As ComboBox
    Friend WithEvents btnAddNew As Button
    Friend WithEvents btnHelp As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnRefreshPrivileges As Button
    Friend WithEvents chkMultipleRoles As CheckBox
    Friend WithEvents dgvUsers As DataGridView
End Class
