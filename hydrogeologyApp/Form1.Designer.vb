<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginPage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LoginPage))
        username = New Label()
        Password = New Label()
        chkRemember = New CheckBox()
        lnkChangeLanguage = New Label()
        Database = New Label()
        cmbDatabase = New ComboBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        lnkManageDB = New LinkLabel()
        LinkLabel1 = New LinkLabel()
        TextBox1 = New TextBox()
        btnOK = New Button()
        btnCancel = New Button()
        loginpicture = New PictureBox()
        FileSystemWatcher1 = New IO.FileSystemWatcher()
        CType(loginpicture, ComponentModel.ISupportInitialize).BeginInit()
        CType(FileSystemWatcher1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' username
        ' 
        username.AutoSize = True
        username.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        username.Location = New Point(395, 18)
        username.Name = "username"
        username.Size = New Size(114, 25)
        username.TabIndex = 0
        username.Text = "Username"
        ' 
        ' Password
        ' 
        Password.AutoSize = True
        Password.Font = New Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Password.Location = New Point(399, 102)
        Password.Name = "Password"
        Password.Size = New Size(129, 32)
        Password.TabIndex = 1
        Password.Text = "Password"
        ' 
        ' chkRemember
        ' 
        chkRemember.AutoSize = True
        chkRemember.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkRemember.Location = New Point(399, 185)
        chkRemember.Name = "chkRemember"
        chkRemember.Size = New Size(18, 17)
        chkRemember.TabIndex = 2
        chkRemember.UseVisualStyleBackColor = True
        ' 
        ' lnkChangeLanguage
        ' 
        lnkChangeLanguage.AutoSize = True
        lnkChangeLanguage.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lnkChangeLanguage.Location = New Point(423, 171)
        lnkChangeLanguage.Name = "lnkChangeLanguage"
        lnkChangeLanguage.Size = New Size(231, 31)
        lnkChangeLanguage.TabIndex = 3
        lnkChangeLanguage.Text = "Remember username"
        ' 
        ' Database
        ' 
        Database.AutoSize = True
        Database.Font = New Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Database.Location = New Point(395, 220)
        Database.Name = "Database"
        Database.Size = New Size(110, 31)
        Database.TabIndex = 4
        Database.Text = "Database"
        ' 
        ' cmbDatabase
        ' 
        cmbDatabase.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbDatabase.FormattingEnabled = True
        cmbDatabase.Location = New Point(399, 254)
        cmbDatabase.Name = "cmbDatabase"
        cmbDatabase.Size = New Size(400, 36)
        cmbDatabase.TabIndex = 5
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.Location = New Point(399, 56)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(400, 30)
        txtUsername.TabIndex = 6
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(399, 137)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(400, 30)
        txtPassword.TabIndex = 7
        ' 
        ' lnkManageDB
        ' 
        lnkManageDB.AutoSize = True
        lnkManageDB.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lnkManageDB.LinkBehavior = LinkBehavior.NeverUnderline
        lnkManageDB.Location = New Point(399, 312)
        lnkManageDB.Name = "lnkManageDB"
        lnkManageDB.Size = New Size(244, 22)
        lnkManageDB.TabIndex = 8
        lnkManageDB.TabStop = True
        lnkManageDB.Text = "Manage database connections"
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LinkLabel1.LinkBehavior = LinkBehavior.NeverUnderline
        LinkLabel1.Location = New Point(399, 357)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(153, 22)
        LinkLabel1.TabIndex = 9
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Change language :"
        ' 
        ' TextBox1
        ' 
        TextBox1.BorderStyle = BorderStyle.None
        TextBox1.Font = New Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(604, 349)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(195, 23)
        TextBox1.TabIndex = 10
        ' 
        ' btnOK
        ' 
        btnOK.FlatAppearance.BorderColor = Color.Blue
        btnOK.FlatAppearance.BorderSize = 2
        btnOK.FlatStyle = FlatStyle.Flat
        btnOK.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnOK.Location = New Point(413, 397)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(80, 38)
        btnOK.TabIndex = 11
        btnOK.Text = "OK"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCancel.Location = New Point(604, 395)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 40)
        btnCancel.TabIndex = 12
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' loginpicture
        ' 
        loginpicture.Image = CType(resources.GetObject("loginpicture.Image"), Image)
        loginpicture.InitialImage = CType(resources.GetObject("loginpicture.InitialImage"), Image)
        loginpicture.Location = New Point(12, 18)
        loginpicture.Name = "loginpicture"
        loginpicture.Size = New Size(366, 366)
        loginpicture.SizeMode = PictureBoxSizeMode.StretchImage
        loginpicture.TabIndex = 13
        loginpicture.TabStop = False
        ' 
        ' FileSystemWatcher1
        ' 
        FileSystemWatcher1.EnableRaisingEvents = True
        FileSystemWatcher1.SynchronizingObject = Me
        ' 
        ' LoginPage
        ' 
        AcceptButton = btnOK
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnCancel
        ClientSize = New Size(882, 453)
        Controls.Add(loginpicture)
        Controls.Add(btnCancel)
        Controls.Add(btnOK)
        Controls.Add(TextBox1)
        Controls.Add(LinkLabel1)
        Controls.Add(lnkManageDB)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(cmbDatabase)
        Controls.Add(Database)
        Controls.Add(lnkChangeLanguage)
        Controls.Add(chkRemember)
        Controls.Add(Password)
        Controls.Add(username)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "LoginPage"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LoginPage"
        CType(loginpicture, ComponentModel.ISupportInitialize).EndInit()
        CType(FileSystemWatcher1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents username As Label
    Friend WithEvents Password As Label
    Friend WithEvents chkRemember As CheckBox
    Friend WithEvents lnkChangeLanguage As Label
    Friend WithEvents Database As Label
    Friend WithEvents cmbDatabase As ComboBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lnkManageDB As LinkLabel
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents loginpicture As PictureBox
    Friend WithEvents FileSystemWatcher1 As IO.FileSystemWatcher

End Class
