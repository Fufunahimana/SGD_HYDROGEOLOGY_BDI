<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainMenu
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainMenu))
        mnuMain = New MenuStrip()
        InputToolStripMenuItem = New ToolStripMenuItem()
        AccessoriesToolStripMenuItem = New ToolStripMenuItem()
        ProductsToolStripMenuItem = New ToolStripMenuItem()
        QCToolStripMenuItem = New ToolStripMenuItem()
        AdministratioToolStripMenuItem = New ToolStripMenuItem()
        ChangeToolStripMenuItem = New ToolStripMenuItem()
        ToolsToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        lblWelcome = New Label()
        picUsers = New PictureBox()
        picMetadata = New PictureBox()
        picClose = New PictureBox()
        lblClose = New Label()
        lblMetadata = New Label()
        lblUsers = New Label()
        mnuMain.SuspendLayout()
        CType(picUsers, ComponentModel.ISupportInitialize).BeginInit()
        CType(picMetadata, ComponentModel.ISupportInitialize).BeginInit()
        CType(picClose, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' mnuMain
        ' 
        mnuMain.ImageScalingSize = New Size(20, 20)
        mnuMain.Items.AddRange(New ToolStripItem() {InputToolStripMenuItem, AccessoriesToolStripMenuItem, ProductsToolStripMenuItem, QCToolStripMenuItem, AdministratioToolStripMenuItem, ChangeToolStripMenuItem, ToolsToolStripMenuItem, HelpToolStripMenuItem})
        mnuMain.Location = New Point(0, 0)
        mnuMain.Name = "mnuMain"
        mnuMain.Size = New Size(1182, 28)
        mnuMain.TabIndex = 0
        mnuMain.Text = "MenuStrip1"
        ' 
        ' InputToolStripMenuItem
        ' 
        InputToolStripMenuItem.Name = "InputToolStripMenuItem"
        InputToolStripMenuItem.Size = New Size(57, 24)
        InputToolStripMenuItem.Text = "Input"
        ' 
        ' AccessoriesToolStripMenuItem
        ' 
        AccessoriesToolStripMenuItem.Name = "AccessoriesToolStripMenuItem"
        AccessoriesToolStripMenuItem.Size = New Size(99, 24)
        AccessoriesToolStripMenuItem.Text = "Accessories"
        ' 
        ' ProductsToolStripMenuItem
        ' 
        ProductsToolStripMenuItem.Name = "ProductsToolStripMenuItem"
        ProductsToolStripMenuItem.Size = New Size(80, 24)
        ProductsToolStripMenuItem.Text = "Products"
        ' 
        ' QCToolStripMenuItem
        ' 
        QCToolStripMenuItem.Name = "QCToolStripMenuItem"
        QCToolStripMenuItem.Size = New Size(43, 24)
        QCToolStripMenuItem.Text = "QC"
        ' 
        ' AdministratioToolStripMenuItem
        ' 
        AdministratioToolStripMenuItem.Name = "AdministratioToolStripMenuItem"
        AdministratioToolStripMenuItem.Size = New Size(113, 24)
        AdministratioToolStripMenuItem.Text = "Administratio"
        ' 
        ' ChangeToolStripMenuItem
        ' 
        ChangeToolStripMenuItem.Name = "ChangeToolStripMenuItem"
        ChangeToolStripMenuItem.Size = New Size(172, 24)
        ChangeToolStripMenuItem.Text = "Change own password"
        ' 
        ' ToolsToolStripMenuItem
        ' 
        ToolsToolStripMenuItem.Name = "ToolsToolStripMenuItem"
        ToolsToolStripMenuItem.Size = New Size(58, 24)
        ToolsToolStripMenuItem.Text = "Tools"
        ' 
        ' HelpToolStripMenuItem
        ' 
        HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        HelpToolStripMenuItem.Size = New Size(55, 24)
        HelpToolStripMenuItem.Text = "Help"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Times New Roman", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.DeepSkyBlue
        lblWelcome.Location = New Point(473, 63)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(194, 51)
        lblWelcome.TabIndex = 1
        lblWelcome.Text = "Welcome"
        ' 
        ' picUsers
        ' 
        picUsers.Cursor = Cursors.Hand
        picUsers.Image = CType(resources.GetObject("picUsers.Image"), Image)
        picUsers.InitialImage = CType(resources.GetObject("picUsers.InitialImage"), Image)
        picUsers.Location = New Point(117, 122)
        picUsers.Name = "picUsers"
        picUsers.Size = New Size(200, 200)
        picUsers.SizeMode = PictureBoxSizeMode.Zoom
        picUsers.TabIndex = 2
        picUsers.TabStop = False
        ' 
        ' picMetadata
        ' 
        picMetadata.Cursor = Cursors.Hand
        picMetadata.Image = CType(resources.GetObject("picMetadata.Image"), Image)
        picMetadata.InitialImage = CType(resources.GetObject("picMetadata.InitialImage"), Image)
        picMetadata.Location = New Point(892, 137)
        picMetadata.Name = "picMetadata"
        picMetadata.Size = New Size(200, 200)
        picMetadata.SizeMode = PictureBoxSizeMode.Zoom
        picMetadata.TabIndex = 3
        picMetadata.TabStop = False
        ' 
        ' picClose
        ' 
        picClose.Image = CType(resources.GetObject("picClose.Image"), Image)
        picClose.InitialImage = CType(resources.GetObject("picClose.InitialImage"), Image)
        picClose.Location = New Point(577, 394)
        picClose.Name = "picClose"
        picClose.Size = New Size(82, 88)
        picClose.SizeMode = PictureBoxSizeMode.Zoom
        picClose.TabIndex = 4
        picClose.TabStop = False
        ' 
        ' lblClose
        ' 
        lblClose.AutoSize = True
        lblClose.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblClose.Location = New Point(586, 485)
        lblClose.Name = "lblClose"
        lblClose.Size = New Size(64, 26)
        lblClose.TabIndex = 5
        lblClose.Text = "Close"
        ' 
        ' lblMetadata
        ' 
        lblMetadata.AutoSize = True
        lblMetadata.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMetadata.Location = New Point(892, 352)
        lblMetadata.Name = "lblMetadata"
        lblMetadata.Size = New Size(213, 26)
        lblMetadata.TabIndex = 6
        lblMetadata.Text = "Metadata Information"
        ' 
        ' lblUsers
        ' 
        lblUsers.AutoSize = True
        lblUsers.Font = New Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUsers.Location = New Point(117, 334)
        lblUsers.Name = "lblUsers"
        lblUsers.Size = New Size(207, 26)
        lblUsers.TabIndex = 7
        lblUsers.Text = "Users Administration"
        ' 
        ' MainMenu
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Wheat
        ClientSize = New Size(1182, 753)
        Controls.Add(lblUsers)
        Controls.Add(lblMetadata)
        Controls.Add(lblClose)
        Controls.Add(picClose)
        Controls.Add(picMetadata)
        Controls.Add(picUsers)
        Controls.Add(lblWelcome)
        Controls.Add(mnuMain)
        MainMenuStrip = mnuMain
        Name = "MainMenu"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Main Menu"
        mnuMain.ResumeLayout(False)
        mnuMain.PerformLayout()
        CType(picUsers, ComponentModel.ISupportInitialize).EndInit()
        CType(picMetadata, ComponentModel.ISupportInitialize).EndInit()
        CType(picClose, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents mnuMain As MenuStrip
    Friend WithEvents InputToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AccessoriesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProductsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QCToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AdministratioToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChangeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblWelcome As Label
    Friend WithEvents picUsers As PictureBox
    Friend WithEvents picMetadata As PictureBox
    Friend WithEvents picClose As PictureBox
    Friend WithEvents lblClose As Label
    Friend WithEvents lblMetadata As Label
    Friend WithEvents lblUsers As Label
End Class
