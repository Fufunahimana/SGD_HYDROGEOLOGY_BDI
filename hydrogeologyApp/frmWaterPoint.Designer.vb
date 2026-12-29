<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMetaData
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMetaData))
        MenuStrip1 = New MenuStrip()
        CloseToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        StationTabControl = New TabControl()
        StationTb = New TabPage()
        gpWaterpoint = New GroupBox()
        btnUploadDocument = New Button()
        btnSearch = New Button()
        txtIdWp = New TextBox()
        lblStatus = New Label()
        grpMap = New GroupBox()
        wvMap = New Microsoft.Web.WebView2.WinForms.WebView2()
        btnSave = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnView = New Button()
        btnImport = New Button()
        btnViewMap = New Button()
        btnClose = New Button()
        btnAddNew = New Button()
        Label17 = New Label()
        txtContractor = New TextBox()
        Label16 = New Label()
        txtExecutionMethod = New TextBox()
        Label15 = New Label()
        txtOwner = New TextBox()
        Label14 = New Label()
        txtWaterUsage = New TextBox()
        Label13 = New Label()
        Label12 = New Label()
        txtDescription = New TextBox()
        grpDMS = New GroupBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        txtLatSec = New TextBox()
        txtLatMin = New TextBox()
        Label22 = New Label()
        Label19 = New Label()
        txtLonMin = New TextBox()
        Label18 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        txtLatDeg = New TextBox()
        txtLonDeg = New TextBox()
        Label23 = New Label()
        Label24 = New Label()
        Label25 = New Label()
        cboLatNS = New ComboBox()
        cboLonEW = New ComboBox()
        txtLonSec = New TextBox()
        Label26 = New Label()
        Label27 = New Label()
        lblSearchStation = New Label()
        cmbSearchStation = New ComboBox()
        Label11 = New Label()
        txtCommune = New TextBox()
        Label10 = New Label()
        txtColline = New TextBox()
        Label9 = New Label()
        txtSousColline = New TextBox()
        Label8 = New Label()
        cboLatLongMethod = New ComboBox()
        Label7 = New Label()
        cboTypeWp = New ComboBox()
        Label6 = New Label()
        txtProvince = New TextBox()
        Label5 = New Label()
        txtLatitude = New TextBox()
        Label4 = New Label()
        txtLongitude = New TextBox()
        txtAltitude = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        txtNameWp = New TextBox()
        Label1 = New Label()
        ElementTb = New TabPage()
        gpbElement = New GroupBox()
        dgvPreviewElmentToupdate = New DataGridView()
        btnViewElmt = New Button()
        btnDeleteElmt = New Button()
        btnUpdateElmt = New Button()
        btnSaveElmt = New Button()
        btnUploadElmt = New Button()
        btnCloseElmt = New Button()
        btnAddNewElmt = New Button()
        Label37 = New Label()
        txtCode = New TextBox()
        Label30 = New Label()
        TextBox1 = New TextBox()
        txtLowlimit = New TextBox()
        txtUplimit = New TextBox()
        Label36 = New Label()
        txtScale = New TextBox()
        Label35 = New Label()
        txtName = New TextBox()
        Label34 = New Label()
        Label32 = New Label()
        Label33 = New Label()
        Label31 = New Label()
        Label29 = New Label()
        cmbSearchElement = New ComboBox()
        cmbelementId = New ComboBox()
        cmbClassElement = New ComboBox()
        cmbTypeElement = New ComboBox()
        Label28 = New Label()
        MesurementTb = New TabPage()
        PumpingTb = New TabPage()
        LabTab = New TabPage()
        BindingSource1 = New BindingSource(components)
        MenuStrip1.SuspendLayout()
        StationTabControl.SuspendLayout()
        StationTb.SuspendLayout()
        gpWaterpoint.SuspendLayout()
        grpMap.SuspendLayout()
        CType(wvMap, ComponentModel.ISupportInitialize).BeginInit()
        grpDMS.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        ElementTb.SuspendLayout()
        gpbElement.SuspendLayout()
        CType(dgvPreviewElmentToupdate, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {CloseToolStripMenuItem, HelpToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1282, 28)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' CloseToolStripMenuItem
        ' 
        CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        CloseToolStripMenuItem.Size = New Size(59, 24)
        CloseToolStripMenuItem.Text = "Close"
        ' 
        ' HelpToolStripMenuItem
        ' 
        HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        HelpToolStripMenuItem.Size = New Size(55, 24)
        HelpToolStripMenuItem.Text = "Help"
        ' 
        ' StationTabControl
        ' 
        StationTabControl.Controls.Add(StationTb)
        StationTabControl.Controls.Add(ElementTb)
        StationTabControl.Controls.Add(MesurementTb)
        StationTabControl.Controls.Add(PumpingTb)
        StationTabControl.Controls.Add(LabTab)
        StationTabControl.Dock = DockStyle.Fill
        StationTabControl.Font = New Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        StationTabControl.Location = New Point(0, 28)
        StationTabControl.Name = "StationTabControl"
        StationTabControl.SelectedIndex = 0
        StationTabControl.Size = New Size(1282, 925)
        StationTabControl.TabIndex = 1
        ' 
        ' StationTb
        ' 
        StationTb.Controls.Add(gpWaterpoint)
        StationTb.Location = New Point(4, 31)
        StationTb.Name = "StationTb"
        StationTb.Padding = New Padding(3)
        StationTb.Size = New Size(1274, 890)
        StationTb.TabIndex = 0
        StationTb.Text = "Water point"
        StationTb.UseVisualStyleBackColor = True
        ' 
        ' gpWaterpoint
        ' 
        gpWaterpoint.Controls.Add(btnUploadDocument)
        gpWaterpoint.Controls.Add(btnSearch)
        gpWaterpoint.Controls.Add(txtIdWp)
        gpWaterpoint.Controls.Add(lblStatus)
        gpWaterpoint.Controls.Add(grpMap)
        gpWaterpoint.Controls.Add(btnSave)
        gpWaterpoint.Controls.Add(btnUpdate)
        gpWaterpoint.Controls.Add(btnDelete)
        gpWaterpoint.Controls.Add(btnView)
        gpWaterpoint.Controls.Add(btnImport)
        gpWaterpoint.Controls.Add(btnViewMap)
        gpWaterpoint.Controls.Add(btnClose)
        gpWaterpoint.Controls.Add(btnAddNew)
        gpWaterpoint.Controls.Add(Label17)
        gpWaterpoint.Controls.Add(txtContractor)
        gpWaterpoint.Controls.Add(Label16)
        gpWaterpoint.Controls.Add(txtExecutionMethod)
        gpWaterpoint.Controls.Add(Label15)
        gpWaterpoint.Controls.Add(txtOwner)
        gpWaterpoint.Controls.Add(Label14)
        gpWaterpoint.Controls.Add(txtWaterUsage)
        gpWaterpoint.Controls.Add(Label13)
        gpWaterpoint.Controls.Add(Label12)
        gpWaterpoint.Controls.Add(txtDescription)
        gpWaterpoint.Controls.Add(grpDMS)
        gpWaterpoint.Controls.Add(lblSearchStation)
        gpWaterpoint.Controls.Add(cmbSearchStation)
        gpWaterpoint.Controls.Add(Label11)
        gpWaterpoint.Controls.Add(txtCommune)
        gpWaterpoint.Controls.Add(Label10)
        gpWaterpoint.Controls.Add(txtColline)
        gpWaterpoint.Controls.Add(Label9)
        gpWaterpoint.Controls.Add(txtSousColline)
        gpWaterpoint.Controls.Add(Label8)
        gpWaterpoint.Controls.Add(cboLatLongMethod)
        gpWaterpoint.Controls.Add(Label7)
        gpWaterpoint.Controls.Add(cboTypeWp)
        gpWaterpoint.Controls.Add(Label6)
        gpWaterpoint.Controls.Add(txtProvince)
        gpWaterpoint.Controls.Add(Label5)
        gpWaterpoint.Controls.Add(txtLatitude)
        gpWaterpoint.Controls.Add(Label4)
        gpWaterpoint.Controls.Add(txtLongitude)
        gpWaterpoint.Controls.Add(txtAltitude)
        gpWaterpoint.Controls.Add(Label3)
        gpWaterpoint.Controls.Add(Label2)
        gpWaterpoint.Controls.Add(txtNameWp)
        gpWaterpoint.Controls.Add(Label1)
        gpWaterpoint.Dock = DockStyle.Fill
        gpWaterpoint.Location = New Point(3, 3)
        gpWaterpoint.Name = "gpWaterpoint"
        gpWaterpoint.Size = New Size(1268, 884)
        gpWaterpoint.TabIndex = 0
        gpWaterpoint.TabStop = False
        gpWaterpoint.Text = "Water point Details"
        ' 
        ' btnUploadDocument
        ' 
        btnUploadDocument.Location = New Point(188, 657)
        btnUploadDocument.Name = "btnUploadDocument"
        btnUploadDocument.Size = New Size(231, 39)
        btnUploadDocument.TabIndex = 49
        btnUploadDocument.Text = "upload document"
        btnUploadDocument.UseVisualStyleBackColor = True
        ' 
        ' btnSearch
        ' 
        btnSearch.Image = CType(resources.GetObject("btnSearch.Image"), Image)
        btnSearch.Location = New Point(876, 51)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(33, 31)
        btnSearch.TabIndex = 48
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtIdWp
        ' 
        txtIdWp.Location = New Point(657, 52)
        txtIdWp.Name = "txtIdWp"
        txtIdWp.Size = New Size(213, 30)
        txtIdWp.TabIndex = 47
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(910, 17)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(54, 22)
        lblStatus.TabIndex = 46
        lblStatus.Text = "status"
        lblStatus.Visible = False
        ' 
        ' grpMap
        ' 
        grpMap.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        grpMap.Controls.Add(wvMap)
        grpMap.Location = New Point(425, 207)
        grpMap.Name = "grpMap"
        grpMap.Size = New Size(837, 600)
        grpMap.TabIndex = 45
        grpMap.TabStop = False
        grpMap.Text = "Location map"
        ' 
        ' wvMap
        ' 
        wvMap.AllowExternalDrop = True
        wvMap.CreationProperties = Nothing
        wvMap.DefaultBackgroundColor = Color.White
        wvMap.Dock = DockStyle.Fill
        wvMap.Location = New Point(3, 26)
        wvMap.Name = "wvMap"
        wvMap.Size = New Size(831, 571)
        wvMap.TabIndex = 0
        wvMap.ZoomFactor = 1R
        ' 
        ' btnSave
        ' 
        btnSave.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnSave.Location = New Point(531, 826)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(94, 36)
        btnSave.TabIndex = 44
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnUpdate.Location = New Point(631, 826)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(94, 36)
        btnUpdate.TabIndex = 43
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnDelete.ForeColor = Color.Red
        btnDelete.Location = New Point(731, 826)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(94, 36)
        btnDelete.TabIndex = 42
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnView
        ' 
        btnView.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnView.Location = New Point(831, 826)
        btnView.Name = "btnView"
        btnView.Size = New Size(94, 36)
        btnView.TabIndex = 41
        btnView.Text = "View"
        btnView.UseVisualStyleBackColor = True
        ' 
        ' btnImport
        ' 
        btnImport.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnImport.Location = New Point(931, 826)
        btnImport.Name = "btnImport"
        btnImport.Size = New Size(94, 36)
        btnImport.TabIndex = 40
        btnImport.Text = "Import"
        btnImport.UseVisualStyleBackColor = True
        ' 
        ' btnViewMap
        ' 
        btnViewMap.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnViewMap.Location = New Point(1031, 826)
        btnViewMap.Name = "btnViewMap"
        btnViewMap.Size = New Size(113, 36)
        btnViewMap.TabIndex = 39
        btnViewMap.Text = "View Map"
        btnViewMap.UseVisualStyleBackColor = True
        ' 
        ' btnClose
        ' 
        btnClose.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnClose.Location = New Point(1150, 826)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(94, 36)
        btnClose.TabIndex = 38
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' btnAddNew
        ' 
        btnAddNew.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnAddNew.Location = New Point(431, 826)
        btnAddNew.Name = "btnAddNew"
        btnAddNew.Size = New Size(94, 36)
        btnAddNew.TabIndex = 37
        btnAddNew.Text = "AddNew"
        btnAddNew.UseVisualStyleBackColor = True
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(4, 463)
        Label17.Name = "Label17"
        Label17.Size = New Size(169, 22)
        Label17.TabIndex = 36
        Label17.Text = "Contractor company"
        ' 
        ' txtContractor
        ' 
        txtContractor.Location = New Point(188, 455)
        txtContractor.Name = "txtContractor"
        txtContractor.Size = New Size(231, 30)
        txtContractor.TabIndex = 35
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(6, 517)
        Label16.Name = "Label16"
        Label16.Size = New Size(150, 22)
        Label16.TabIndex = 34
        Label16.Text = "Execution method"
        ' 
        ' txtExecutionMethod
        ' 
        txtExecutionMethod.Location = New Point(188, 514)
        txtExecutionMethod.Name = "txtExecutionMethod"
        txtExecutionMethod.Size = New Size(231, 30)
        txtExecutionMethod.TabIndex = 33
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(6, 565)
        Label15.Name = "Label15"
        Label15.Size = New Size(64, 22)
        Label15.TabIndex = 32
        Label15.Text = "Owner"
        ' 
        ' txtOwner
        ' 
        txtOwner.Location = New Point(188, 562)
        txtOwner.Name = "txtOwner"
        txtOwner.Size = New Size(231, 30)
        txtOwner.TabIndex = 31
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(4, 619)
        Label14.Name = "Label14"
        Label14.Size = New Size(105, 22)
        Label14.TabIndex = 30
        Label14.Text = "Water usage"
        ' 
        ' txtWaterUsage
        ' 
        txtWaterUsage.Location = New Point(188, 616)
        txtWaterUsage.Name = "txtWaterUsage"
        txtWaterUsage.Size = New Size(231, 30)
        txtWaterUsage.TabIndex = 29
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(6, 674)
        Label13.Name = "Label13"
        Label13.Size = New Size(89, 22)
        Label13.TabIndex = 28
        Label13.Text = "Document"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(6, 725)
        Label12.Name = "Label12"
        Label12.Size = New Size(103, 22)
        Label12.TabIndex = 26
        Label12.Text = "Description"
        ' 
        ' txtDescription
        ' 
        txtDescription.AcceptsReturn = True
        txtDescription.Location = New Point(188, 722)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.ScrollBars = ScrollBars.Vertical
        txtDescription.Size = New Size(231, 84)
        txtDescription.TabIndex = 25
        ' 
        ' grpDMS
        ' 
        grpDMS.Controls.Add(TableLayoutPanel1)
        grpDMS.Location = New Point(425, 101)
        grpDMS.Name = "grpDMS"
        grpDMS.Size = New Size(834, 100)
        grpDMS.TabIndex = 24
        grpDMS.TabStop = False
        grpDMS.Text = "Latitude and Longitude Decimal Degrees Computation"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 9
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48.1481476F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 51.8518524F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 101F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 78F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 126F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 84F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 76F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 75F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 72F))
        TableLayoutPanel1.Controls.Add(txtLatSec, 6, 0)
        TableLayoutPanel1.Controls.Add(txtLatMin, 4, 0)
        TableLayoutPanel1.Controls.Add(Label22, 3, 0)
        TableLayoutPanel1.Controls.Add(Label19, 0, 1)
        TableLayoutPanel1.Controls.Add(txtLonMin, 4, 1)
        TableLayoutPanel1.Controls.Add(Label18, 0, 0)
        TableLayoutPanel1.Controls.Add(Label20, 1, 0)
        TableLayoutPanel1.Controls.Add(Label21, 1, 1)
        TableLayoutPanel1.Controls.Add(txtLatDeg, 2, 0)
        TableLayoutPanel1.Controls.Add(txtLonDeg, 2, 1)
        TableLayoutPanel1.Controls.Add(Label23, 3, 1)
        TableLayoutPanel1.Controls.Add(Label24, 5, 0)
        TableLayoutPanel1.Controls.Add(Label25, 5, 1)
        TableLayoutPanel1.Controls.Add(cboLatNS, 8, 0)
        TableLayoutPanel1.Controls.Add(cboLonEW, 8, 1)
        TableLayoutPanel1.Controls.Add(txtLonSec, 6, 1)
        TableLayoutPanel1.Controls.Add(Label26, 7, 0)
        TableLayoutPanel1.Controls.Add(Label27, 7, 1)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(3, 26)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 2
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 47.8873253F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 52.1126747F))
        TableLayoutPanel1.Size = New Size(828, 71)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' txtLatSec
        ' 
        txtLatSec.Location = New Point(608, 3)
        txtLatSec.Name = "txtLatSec"
        txtLatSec.Size = New Size(70, 30)
        txtLatSec.TabIndex = 39
        ' 
        ' txtLatMin
        ' 
        txtLatMin.Location = New Point(398, 3)
        txtLatMin.Name = "txtLatMin"
        txtLatMin.Size = New Size(120, 30)
        txtLatMin.TabIndex = 10
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Times New Roman", 11F)
        Label22.Location = New Point(320, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(69, 21)
        Label22.TabIndex = 6
        Label22.Text = "Minutes"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Times New Roman", 11F)
        Label19.Location = New Point(3, 34)
        Label19.Name = "Label19"
        Label19.Size = New Size(85, 21)
        Label19.TabIndex = 1
        Label19.Text = "Longitude"
        ' 
        ' txtLonMin
        ' 
        txtLonMin.Location = New Point(398, 37)
        txtLonMin.Name = "txtLonMin"
        txtLonMin.Size = New Size(120, 30)
        txtLonMin.TabIndex = 11
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Times New Roman", 11F)
        Label18.Location = New Point(3, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(70, 21)
        Label18.TabIndex = 0
        Label18.Text = "Latitude"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Font = New Font("Times New Roman", 11F)
        Label20.Location = New Point(107, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(70, 21)
        Label20.TabIndex = 2
        Label20.Text = "Degrees"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Times New Roman", 11F)
        Label21.Location = New Point(107, 34)
        Label21.Name = "Label21"
        Label21.Size = New Size(70, 21)
        Label21.TabIndex = 3
        Label21.Text = "Degrees"
        ' 
        ' txtLatDeg
        ' 
        txtLatDeg.Location = New Point(219, 3)
        txtLatDeg.Name = "txtLatDeg"
        txtLatDeg.Size = New Size(95, 30)
        txtLatDeg.TabIndex = 4
        ' 
        ' txtLonDeg
        ' 
        txtLonDeg.Location = New Point(219, 37)
        txtLonDeg.Name = "txtLonDeg"
        txtLonDeg.Size = New Size(95, 30)
        txtLonDeg.TabIndex = 5
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Times New Roman", 11F)
        Label23.Location = New Point(320, 34)
        Label23.Name = "Label23"
        Label23.Size = New Size(69, 21)
        Label23.TabIndex = 7
        Label23.Text = "Minutes"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Times New Roman", 11F)
        Label24.Location = New Point(524, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(75, 21)
        Label24.TabIndex = 12
        Label24.Text = "Seconds"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Times New Roman", 11F)
        Label25.Location = New Point(524, 34)
        Label25.Name = "Label25"
        Label25.Size = New Size(75, 21)
        Label25.TabIndex = 13
        Label25.Text = "Seconds"
        ' 
        ' cboLatNS
        ' 
        cboLatNS.FormattingEnabled = True
        cboLatNS.Location = New Point(759, 3)
        cboLatNS.Name = "cboLatNS"
        cboLatNS.Size = New Size(66, 30)
        cboLatNS.TabIndex = 37
        ' 
        ' cboLonEW
        ' 
        cboLonEW.FormattingEnabled = True
        cboLonEW.Location = New Point(759, 37)
        cboLonEW.Name = "cboLonEW"
        cboLonEW.Size = New Size(66, 30)
        cboLonEW.TabIndex = 38
        ' 
        ' txtLonSec
        ' 
        txtLonSec.Location = New Point(608, 37)
        txtLonSec.Name = "txtLonSec"
        txtLonSec.Size = New Size(70, 30)
        txtLonSec.TabIndex = 40
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Times New Roman", 11F)
        Label26.Location = New Point(684, 0)
        Label26.Name = "Label26"
        Label26.Size = New Size(39, 21)
        Label26.TabIndex = 41
        Label26.Text = "N/S"
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Times New Roman", 11F)
        Label27.Location = New Point(684, 34)
        Label27.Name = "Label27"
        Label27.Size = New Size(44, 21)
        Label27.TabIndex = 42
        Label27.Text = "E/W"
        ' 
        ' lblSearchStation
        ' 
        lblSearchStation.AutoSize = True
        lblSearchStation.Location = New Point(1048, 17)
        lblSearchStation.Name = "lblSearchStation"
        lblSearchStation.Size = New Size(211, 22)
        lblSearchStation.TabIndex = 23
        lblSearchStation.Text = "Search Water point Name"
        ' 
        ' cmbSearchStation
        ' 
        cmbSearchStation.FormattingEnabled = True
        cmbSearchStation.Location = New Point(930, 52)
        cmbSearchStation.Name = "cmbSearchStation"
        cmbSearchStation.Size = New Size(329, 30)
        cmbSearchStation.TabIndex = 22
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(5, 310)
        Label11.Name = "Label11"
        Label11.Size = New Size(88, 22)
        Label11.TabIndex = 21
        Label11.Text = "Commune"
        ' 
        ' txtCommune
        ' 
        txtCommune.Location = New Point(188, 302)
        txtCommune.Name = "txtCommune"
        txtCommune.Size = New Size(231, 30)
        txtCommune.TabIndex = 20
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(6, 352)
        Label10.Name = "Label10"
        Label10.Size = New Size(69, 22)
        Label10.TabIndex = 19
        Label10.Text = "Colline"
        ' 
        ' txtColline
        ' 
        txtColline.Location = New Point(188, 352)
        txtColline.Name = "txtColline"
        txtColline.Size = New Size(231, 30)
        txtColline.TabIndex = 18
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(6, 407)
        Label9.Name = "Label9"
        Label9.Size = New Size(110, 22)
        Label9.TabIndex = 17
        Label9.Text = "Sous-colline"
        ' 
        ' txtSousColline
        ' 
        txtSousColline.Location = New Point(188, 404)
        txtSousColline.Name = "txtSousColline"
        txtSousColline.Size = New Size(231, 30)
        txtSousColline.TabIndex = 16
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(6, 260)
        Label8.Name = "Label8"
        Label8.Size = New Size(81, 22)
        Label8.TabIndex = 15
        Label8.Text = "Province"
        ' 
        ' cboLatLongMethod
        ' 
        cboLatLongMethod.FormattingEnabled = True
        cboLatLongMethod.Items.AddRange(New Object() {"GPS", "Carte", "..."})
        cboLatLongMethod.Location = New Point(188, 207)
        cboLatLongMethod.Name = "cboLatLongMethod"
        cboLatLongMethod.Size = New Size(231, 30)
        cboLatLongMethod.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(6, 210)
        Label7.Name = "Label7"
        Label7.Size = New Size(141, 22)
        Label7.TabIndex = 13
        Label7.Text = "lat_long_method"
        ' 
        ' cboTypeWp
        ' 
        cboTypeWp.FormattingEnabled = True
        cboTypeWp.Items.AddRange(New Object() {"FORAGE", "SOURCE", "PUIT", "EAU", "RIVIERE", "PLUIE"})
        cboTypeWp.Location = New Point(188, 101)
        cboTypeWp.Name = "cboTypeWp"
        cboTypeWp.Size = New Size(231, 30)
        cboTypeWp.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(6, 104)
        Label6.Name = "Label6"
        Label6.Size = New Size(146, 22)
        Label6.TabIndex = 11
        Label6.Text = "Type Water Point"
        ' 
        ' txtProvince
        ' 
        txtProvince.Location = New Point(188, 257)
        txtProvince.Name = "txtProvince"
        txtProvince.Size = New Size(231, 30)
        txtProvince.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(98, 23)
        Label5.Name = "Label5"
        Label5.Size = New Size(88, 22)
        Label5.TabIndex = 9
        Label5.Text = "Longitude"
        ' 
        ' txtLatitude
        ' 
        txtLatitude.Location = New Point(270, 52)
        txtLatitude.Name = "txtLatitude"
        txtLatitude.Size = New Size(169, 30)
        txtLatitude.TabIndex = 8
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(511, 24)
        Label4.Name = "Label4"
        Label4.Size = New Size(74, 22)
        Label4.TabIndex = 7
        Label4.Text = "Altitude"
        ' 
        ' txtLongitude
        ' 
        txtLongitude.Location = New Point(52, 51)
        txtLongitude.Name = "txtLongitude"
        txtLongitude.Size = New Size(184, 30)
        txtLongitude.TabIndex = 6
        ' 
        ' txtAltitude
        ' 
        txtAltitude.Location = New Point(478, 52)
        txtAltitude.Name = "txtAltitude"
        txtAltitude.Size = New Size(173, 30)
        txtAltitude.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(319, 23)
        Label3.Name = "Label3"
        Label3.Size = New Size(74, 22)
        Label3.TabIndex = 5
        Label3.Text = "Latitude"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 160)
        Label2.Name = "Label2"
        Label2.Size = New Size(153, 22)
        Label2.TabIndex = 3
        Label2.Text = "Name Water Point"
        ' 
        ' txtNameWp
        ' 
        txtNameWp.Location = New Point(188, 157)
        txtNameWp.Name = "txtNameWp"
        txtNameWp.Size = New Size(231, 30)
        txtNameWp.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(676, 24)
        Label1.Name = "Label1"
        Label1.Size = New Size(122, 22)
        Label1.TabIndex = 0
        Label1.Text = "Water point Id"
        ' 
        ' ElementTb
        ' 
        ElementTb.Controls.Add(gpbElement)
        ElementTb.Location = New Point(4, 31)
        ElementTb.Name = "ElementTb"
        ElementTb.Padding = New Padding(3)
        ElementTb.Size = New Size(1274, 890)
        ElementTb.TabIndex = 1
        ElementTb.Text = "Element"
        ElementTb.UseVisualStyleBackColor = True
        ' 
        ' gpbElement
        ' 
        gpbElement.Controls.Add(dgvPreviewElmentToupdate)
        gpbElement.Controls.Add(btnViewElmt)
        gpbElement.Controls.Add(btnDeleteElmt)
        gpbElement.Controls.Add(btnUpdateElmt)
        gpbElement.Controls.Add(btnSaveElmt)
        gpbElement.Controls.Add(btnUploadElmt)
        gpbElement.Controls.Add(btnCloseElmt)
        gpbElement.Controls.Add(btnAddNewElmt)
        gpbElement.Controls.Add(Label37)
        gpbElement.Controls.Add(txtCode)
        gpbElement.Controls.Add(Label30)
        gpbElement.Controls.Add(TextBox1)
        gpbElement.Controls.Add(txtLowlimit)
        gpbElement.Controls.Add(txtUplimit)
        gpbElement.Controls.Add(Label36)
        gpbElement.Controls.Add(txtScale)
        gpbElement.Controls.Add(Label35)
        gpbElement.Controls.Add(txtName)
        gpbElement.Controls.Add(Label34)
        gpbElement.Controls.Add(Label32)
        gpbElement.Controls.Add(Label33)
        gpbElement.Controls.Add(Label31)
        gpbElement.Controls.Add(Label29)
        gpbElement.Controls.Add(cmbSearchElement)
        gpbElement.Controls.Add(cmbelementId)
        gpbElement.Controls.Add(cmbClassElement)
        gpbElement.Controls.Add(cmbTypeElement)
        gpbElement.Controls.Add(Label28)
        gpbElement.Dock = DockStyle.Fill
        gpbElement.Location = New Point(3, 3)
        gpbElement.Name = "gpbElement"
        gpbElement.Size = New Size(1268, 884)
        gpbElement.TabIndex = 0
        gpbElement.TabStop = False
        gpbElement.Text = "Observetion Elements"
        ' 
        ' dgvPreviewElmentToupdate
        ' 
        dgvPreviewElmentToupdate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPreviewElmentToupdate.Location = New Point(506, 121)
        dgvPreviewElmentToupdate.Name = "dgvPreviewElmentToupdate"
        dgvPreviewElmentToupdate.RowHeadersWidth = 51
        dgvPreviewElmentToupdate.Size = New Size(721, 519)
        dgvPreviewElmentToupdate.TabIndex = 6
        ' 
        ' btnViewElmt
        ' 
        btnViewElmt.Location = New Point(689, 674)
        btnViewElmt.Name = "btnViewElmt"
        btnViewElmt.Size = New Size(94, 39)
        btnViewElmt.TabIndex = 5
        btnViewElmt.Text = "View"
        btnViewElmt.UseVisualStyleBackColor = True
        ' 
        ' btnDeleteElmt
        ' 
        btnDeleteElmt.ForeColor = Color.Red
        btnDeleteElmt.Location = New Point(575, 674)
        btnDeleteElmt.Name = "btnDeleteElmt"
        btnDeleteElmt.Size = New Size(94, 39)
        btnDeleteElmt.TabIndex = 5
        btnDeleteElmt.Text = "Delete"
        btnDeleteElmt.UseVisualStyleBackColor = True
        ' 
        ' btnUpdateElmt
        ' 
        btnUpdateElmt.Location = New Point(450, 674)
        btnUpdateElmt.Name = "btnUpdateElmt"
        btnUpdateElmt.Size = New Size(94, 39)
        btnUpdateElmt.TabIndex = 5
        btnUpdateElmt.Text = "Update"
        btnUpdateElmt.UseVisualStyleBackColor = True
        ' 
        ' btnSaveElmt
        ' 
        btnSaveElmt.Location = New Point(328, 674)
        btnSaveElmt.Name = "btnSaveElmt"
        btnSaveElmt.Size = New Size(94, 39)
        btnSaveElmt.TabIndex = 5
        btnSaveElmt.Text = "Save"
        btnSaveElmt.UseVisualStyleBackColor = True
        ' 
        ' btnUploadElmt
        ' 
        btnUploadElmt.Location = New Point(807, 674)
        btnUploadElmt.Name = "btnUploadElmt"
        btnUploadElmt.Size = New Size(94, 39)
        btnUploadElmt.TabIndex = 5
        btnUploadElmt.Text = "Upload"
        btnUploadElmt.UseVisualStyleBackColor = True
        ' 
        ' btnCloseElmt
        ' 
        btnCloseElmt.Location = New Point(933, 674)
        btnCloseElmt.Name = "btnCloseElmt"
        btnCloseElmt.Size = New Size(94, 39)
        btnCloseElmt.TabIndex = 5
        btnCloseElmt.Text = "Close"
        btnCloseElmt.UseVisualStyleBackColor = True
        ' 
        ' btnAddNewElmt
        ' 
        btnAddNewElmt.Location = New Point(198, 674)
        btnAddNewElmt.Name = "btnAddNewElmt"
        btnAddNewElmt.Size = New Size(94, 39)
        btnAddNewElmt.TabIndex = 5
        btnAddNewElmt.Text = "AddNew"
        btnAddNewElmt.UseVisualStyleBackColor = True
        ' 
        ' Label37
        ' 
        Label37.AutoSize = True
        Label37.Location = New Point(850, 26)
        Label37.Name = "Label37"
        Label37.Size = New Size(208, 22)
        Label37.TabIndex = 4
        Label37.Text = "Search element By Name"
        ' 
        ' txtCode
        ' 
        txtCode.Location = New Point(218, 121)
        txtCode.Name = "txtCode"
        txtCode.Size = New Size(260, 30)
        txtCode.TabIndex = 3
        ' 
        ' Label30
        ' 
        Label30.AutoSize = True
        Label30.Location = New Point(34, 121)
        Label30.Name = "Label30"
        Label30.Size = New Size(105, 22)
        Label30.TabIndex = 2
        Label30.Text = "Abreviation"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(218, 509)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(260, 30)
        TextBox1.TabIndex = 3
        ' 
        ' txtLowlimit
        ' 
        txtLowlimit.Location = New Point(218, 458)
        txtLowlimit.Name = "txtLowlimit"
        txtLowlimit.Size = New Size(150, 30)
        txtLowlimit.TabIndex = 3
        ' 
        ' txtUplimit
        ' 
        txtUplimit.Location = New Point(218, 402)
        txtUplimit.Name = "txtUplimit"
        txtUplimit.Size = New Size(150, 30)
        txtUplimit.TabIndex = 3
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.Location = New Point(34, 517)
        Label36.Name = "Label36"
        Label36.Size = New Size(43, 22)
        Label36.TabIndex = 2
        Label36.Text = "Unit"
        ' 
        ' txtScale
        ' 
        txtScale.Location = New Point(218, 353)
        txtScale.Name = "txtScale"
        txtScale.Size = New Size(150, 30)
        txtScale.TabIndex = 3
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Location = New Point(34, 466)
        Label35.Name = "Label35"
        Label35.Size = New Size(109, 22)
        Label35.TabIndex = 2
        Label35.Text = "Lower Limit"
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(218, 182)
        txtName.Name = "txtName"
        txtName.Size = New Size(260, 30)
        txtName.TabIndex = 3
        ' 
        ' Label34
        ' 
        Label34.AutoSize = True
        Label34.Location = New Point(34, 410)
        Label34.Name = "Label34"
        Label34.Size = New Size(106, 22)
        Label34.TabIndex = 2
        Label34.Text = "Upper Limit"
        ' 
        ' Label32
        ' 
        Label32.AutoSize = True
        Label32.Location = New Point(34, 304)
        Label32.Name = "Label32"
        Label32.Size = New Size(123, 22)
        Label32.TabIndex = 2
        Label32.Text = "Element Class"
        ' 
        ' Label33
        ' 
        Label33.AutoSize = True
        Label33.Location = New Point(34, 361)
        Label33.Name = "Label33"
        Label33.Size = New Size(54, 22)
        Label33.TabIndex = 2
        Label33.Text = "Scale"
        ' 
        ' Label31
        ' 
        Label31.AutoSize = True
        Label31.Location = New Point(34, 246)
        Label31.Name = "Label31"
        Label31.Size = New Size(118, 22)
        Label31.TabIndex = 2
        Label31.Text = "Element Type"
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.Location = New Point(34, 190)
        Label29.Name = "Label29"
        Label29.Size = New Size(56, 22)
        Label29.TabIndex = 2
        Label29.Text = "Name"
        ' 
        ' cmbSearchElement
        ' 
        cmbSearchElement.FormattingEnabled = True
        cmbSearchElement.Location = New Point(850, 61)
        cmbSearchElement.Name = "cmbSearchElement"
        cmbSearchElement.Size = New Size(377, 30)
        cmbSearchElement.TabIndex = 1
        ' 
        ' cmbelementId
        ' 
        cmbelementId.FormattingEnabled = True
        cmbelementId.Location = New Point(218, 61)
        cmbelementId.Name = "cmbelementId"
        cmbelementId.Size = New Size(260, 30)
        cmbelementId.TabIndex = 1
        ' 
        ' cmbClassElement
        ' 
        cmbClassElement.FormattingEnabled = True
        cmbClassElement.Location = New Point(218, 301)
        cmbClassElement.Name = "cmbClassElement"
        cmbClassElement.Size = New Size(260, 30)
        cmbClassElement.TabIndex = 1
        ' 
        ' cmbTypeElement
        ' 
        cmbTypeElement.FormattingEnabled = True
        cmbTypeElement.Location = New Point(218, 243)
        cmbTypeElement.Name = "cmbTypeElement"
        cmbTypeElement.Size = New Size(260, 30)
        cmbTypeElement.TabIndex = 1
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.Location = New Point(34, 66)
        Label28.Name = "Label28"
        Label28.Size = New Size(38, 25)
        Label28.TabIndex = 0
        Label28.Text = "ID"
        ' 
        ' MesurementTb
        ' 
        MesurementTb.Location = New Point(4, 31)
        MesurementTb.Name = "MesurementTb"
        MesurementTb.Padding = New Padding(3)
        MesurementTb.Size = New Size(1274, 890)
        MesurementTb.TabIndex = 2
        MesurementTb.Text = "Mesurement"
        MesurementTb.UseVisualStyleBackColor = True
        ' 
        ' PumpingTb
        ' 
        PumpingTb.Location = New Point(4, 31)
        PumpingTb.Name = "PumpingTb"
        PumpingTb.Padding = New Padding(3)
        PumpingTb.Size = New Size(1274, 890)
        PumpingTb.TabIndex = 3
        PumpingTb.Text = "Pumping Test"
        PumpingTb.UseVisualStyleBackColor = True
        ' 
        ' LabTab
        ' 
        LabTab.Location = New Point(4, 31)
        LabTab.Name = "LabTab"
        LabTab.Padding = New Padding(3)
        LabTab.Size = New Size(1274, 890)
        LabTab.TabIndex = 4
        LabTab.Text = "Laboratory"
        LabTab.UseVisualStyleBackColor = True
        ' 
        ' frmMetaData
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1282, 953)
        Controls.Add(StationTabControl)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "frmMetaData"
        StartPosition = FormStartPosition.CenterParent
        Text = "Meta data Form"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        StationTabControl.ResumeLayout(False)
        StationTb.ResumeLayout(False)
        gpWaterpoint.ResumeLayout(False)
        gpWaterpoint.PerformLayout()
        grpMap.ResumeLayout(False)
        CType(wvMap, ComponentModel.ISupportInitialize).EndInit()
        grpDMS.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ElementTb.ResumeLayout(False)
        gpbElement.ResumeLayout(False)
        gpbElement.PerformLayout()
        CType(dgvPreviewElmentToupdate, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StationTabControl As TabControl
    Friend WithEvents StationTb As TabPage
    Friend WithEvents ElementTb As TabPage
    Friend WithEvents MesurementTb As TabPage
    Friend WithEvents PumpingTb As TabPage
    Friend WithEvents LabTab As TabPage
    Friend WithEvents gpWaterpoint As GroupBox
    Friend WithEvents txtNameWp As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtProvince As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtLatitude As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtAltitude As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cboTypeWp As ComboBox
    Friend WithEvents txtLongitude As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents cboLatLongMethod As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtCommune As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtColline As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtSousColline As TextBox
    Friend WithEvents lblSearchStation As Label
    Friend WithEvents cmbSearchStation As ComboBox
    Friend WithEvents grpDMS As GroupBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtContractor As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtExecutionMethod As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txtOwner As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtWaterUsage As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents txtLatDeg As TextBox
    Friend WithEvents txtLonDeg As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents cboLatNS As ComboBox
    Friend WithEvents txtLatMin As TextBox
    Friend WithEvents txtLonMin As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents cboLonEW As ComboBox
    Friend WithEvents txtLatSec As TextBox
    Friend WithEvents txtLonSec As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnView As Button
    Friend WithEvents btnImport As Button
    Friend WithEvents btnViewMap As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnAddNew As Button
    Friend WithEvents grpMap As GroupBox
    Friend WithEvents wvMap As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents lblStatus As Label
    Friend WithEvents txtIdWp As TextBox
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnUploadDocument As Button
    Friend WithEvents gpbElement As GroupBox
    Friend WithEvents cmbTypeElement As ComboBox
    Friend WithEvents Label28 As Label
    Friend WithEvents txtCode As TextBox
    Friend WithEvents Label30 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents cmbelementId As ComboBox
    Friend WithEvents cmbClassElement As ComboBox
    Friend WithEvents txtLowlimit As TextBox
    Friend WithEvents txtUplimit As TextBox
    Friend WithEvents txtScale As TextBox
    Friend WithEvents Label35 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents Label37 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label36 As Label
    Friend WithEvents cmbSearchElement As ComboBox
    Friend WithEvents btnViewElmt As Button
    Friend WithEvents btnDeleteElmt As Button
    Friend WithEvents btnUpdateElmt As Button
    Friend WithEvents btnSaveElmt As Button
    Friend WithEvents btnAddNewElmt As Button
    Friend WithEvents dgvPreviewElmentToupdate As DataGridView
    Friend WithEvents btnCloseElmt As Button
    Friend WithEvents btnUploadElmt As Button
End Class
