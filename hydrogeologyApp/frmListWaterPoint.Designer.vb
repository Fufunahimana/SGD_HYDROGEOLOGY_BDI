<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmListWaterPoint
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
        textSearchByName = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtSearchByID = New TextBox()
        Label8 = New Label()
        cmbSearchByProvince = New ComboBox()
        cmbSearchByCommune = New ComboBox()
        cmbSearchByColline = New ComboBox()
        cmbSearchBySousColline = New ComboBox()
        dtPickerSearchByDate = New DateTimePicker()
        dgvWaterPoint = New DataGridView()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnClose = New Button()
        btnshowDocument = New Button()
        CType(dgvWaterPoint, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(4, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(129, 26)
        Label1.TabIndex = 0
        Label1.Text = "Rechercher :"
        ' 
        ' textSearchByName
        ' 
        textSearchByName.Font = New Font("Times New Roman", 12.0F)
        textSearchByName.Location = New Point(296, 31)
        textSearchByName.Margin = New Padding(2, 3, 2, 3)
        textSearchByName.Name = "textSearchByName"
        textSearchByName.Size = New Size(160, 30)
        textSearchByName.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 12.0F)
        Label2.Location = New Point(303, 8)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 22)
        Label2.TabIndex = 2
        Label2.Text = "By Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 12.0F)
        Label3.Location = New Point(496, 4)
        Label3.Name = "Label3"
        Label3.Size = New Size(108, 22)
        Label3.TabIndex = 2
        Label3.Text = "By Province"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 12.0F)
        Label4.Location = New Point(639, 4)
        Label4.Name = "Label4"
        Label4.Size = New Size(115, 22)
        Label4.TabIndex = 2
        Label4.Text = "By Commune"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Times New Roman", 12.0F)
        Label5.Location = New Point(838, 4)
        Label5.Name = "Label5"
        Label5.Size = New Size(96, 22)
        Label5.TabIndex = 2
        Label5.Text = "By Colline"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Times New Roman", 12.0F)
        Label6.Location = New Point(956, 4)
        Label6.Name = "Label6"
        Label6.Size = New Size(140, 22)
        Label6.TabIndex = 2
        Label6.Text = "By Sous_colline"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Times New Roman", 12.0F)
        Label7.Location = New Point(1133, 4)
        Label7.Name = "Label7"
        Label7.Size = New Size(147, 22)
        Label7.TabIndex = 2
        Label7.Text = "By Creation Date"
        ' 
        ' txtSearchByID
        ' 
        txtSearchByID.Font = New Font("Times New Roman", 12.0F)
        txtSearchByID.Location = New Point(132, 31)
        txtSearchByID.Margin = New Padding(2, 3, 2, 3)
        txtSearchByID.Name = "txtSearchByID"
        txtSearchByID.Size = New Size(160, 30)
        txtSearchByID.TabIndex = 1
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Times New Roman", 12.0F)
        Label8.Location = New Point(148, 8)
        Label8.Name = "Label8"
        Label8.Size = New Size(57, 22)
        Label8.TabIndex = 2
        Label8.Text = "By ID"
        ' 
        ' cmbSearchByProvince
        ' 
        cmbSearchByProvince.Font = New Font("Times New Roman", 12.0F)
        cmbSearchByProvince.FormattingEnabled = True
        cmbSearchByProvince.Location = New Point(464, 31)
        cmbSearchByProvince.Margin = New Padding(2, 3, 2, 3)
        cmbSearchByProvince.Name = "cmbSearchByProvince"
        cmbSearchByProvince.Size = New Size(160, 30)
        cmbSearchByProvince.TabIndex = 3
        ' 
        ' cmbSearchByCommune
        ' 
        cmbSearchByCommune.Font = New Font("Times New Roman", 12.0F)
        cmbSearchByCommune.FormattingEnabled = True
        cmbSearchByCommune.Location = New Point(628, 31)
        cmbSearchByCommune.Margin = New Padding(2, 3, 2, 3)
        cmbSearchByCommune.Name = "cmbSearchByCommune"
        cmbSearchByCommune.Size = New Size(160, 30)
        cmbSearchByCommune.TabIndex = 3
        ' 
        ' cmbSearchByColline
        ' 
        cmbSearchByColline.Font = New Font("Times New Roman", 12.0F)
        cmbSearchByColline.FormattingEnabled = True
        cmbSearchByColline.Location = New Point(792, 31)
        cmbSearchByColline.Margin = New Padding(2, 3, 2, 3)
        cmbSearchByColline.Name = "cmbSearchByColline"
        cmbSearchByColline.Size = New Size(160, 30)
        cmbSearchByColline.TabIndex = 3
        ' 
        ' cmbSearchBySousColline
        ' 
        cmbSearchBySousColline.Font = New Font("Times New Roman", 12.0F)
        cmbSearchBySousColline.FormattingEnabled = True
        cmbSearchBySousColline.Location = New Point(956, 31)
        cmbSearchBySousColline.Margin = New Padding(2, 3, 2, 3)
        cmbSearchBySousColline.Name = "cmbSearchBySousColline"
        cmbSearchBySousColline.Size = New Size(160, 30)
        cmbSearchBySousColline.TabIndex = 3
        ' 
        ' dtPickerSearchByDate
        ' 
        dtPickerSearchByDate.Font = New Font("Times New Roman", 12.0F)
        dtPickerSearchByDate.Location = New Point(1121, 31)
        dtPickerSearchByDate.Margin = New Padding(2, 3, 2, 3)
        dtPickerSearchByDate.Name = "dtPickerSearchByDate"
        dtPickerSearchByDate.Size = New Size(200, 30)
        dtPickerSearchByDate.TabIndex = 4
        ' 
        ' dgvWaterPoint
        ' 
        dgvWaterPoint.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvWaterPoint.Location = New Point(12, 82)
        dgvWaterPoint.Name = "dgvWaterPoint"
        dgvWaterPoint.RowHeadersWidth = 51
        dgvWaterPoint.Size = New Size(1309, 659)
        dgvWaterPoint.TabIndex = 5
        ' 
        ' btnDelete
        ' 
        btnDelete.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDelete.ForeColor = Color.Red
        btnDelete.Location = New Point(132, 772)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(94, 29)
        btnDelete.TabIndex = 6
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnUpdate.ForeColor = SystemColors.ActiveCaptionText
        btnUpdate.Location = New Point(12, 772)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(94, 29)
        btnUpdate.TabIndex = 6
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnClose
        ' 
        btnClose.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClose.ForeColor = SystemColors.ActiveCaptionText
        btnClose.Location = New Point(269, 772)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(94, 29)
        btnClose.TabIndex = 6
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' btnshowDocument
        ' 
        btnshowDocument.Font = New Font("Times New Roman", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnshowDocument.ForeColor = SystemColors.ActiveCaptionText
        btnshowDocument.Location = New Point(378, 772)
        btnshowDocument.Name = "btnshowDocument"
        btnshowDocument.Size = New Size(94, 29)
        btnshowDocument.TabIndex = 6
        btnshowDocument.Text = "ReadDoc"
        btnshowDocument.UseVisualStyleBackColor = True
        ' 
        ' frmListWaterPoint
        ' 
        AutoScaleDimensions = New SizeF(9.0F, 19.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1332, 813)
        Controls.Add(btnshowDocument)
        Controls.Add(btnClose)
        Controls.Add(btnUpdate)
        Controls.Add(btnDelete)
        Controls.Add(dgvWaterPoint)
        Controls.Add(dtPickerSearchByDate)
        Controls.Add(cmbSearchBySousColline)
        Controls.Add(cmbSearchByColline)
        Controls.Add(cmbSearchByCommune)
        Controls.Add(cmbSearchByProvince)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label8)
        Controls.Add(txtSearchByID)
        Controls.Add(Label2)
        Controls.Add(textSearchByName)
        Controls.Add(Label1)
        Font = New Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Name = "frmListWaterPoint"
        StartPosition = FormStartPosition.CenterParent
        Text = "Water pont List"
        CType(dgvWaterPoint, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents textSearchByName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtSearchByID As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents cmbSearchByProvince As ComboBox
    Friend WithEvents cmbSearchByCommune As ComboBox
    Friend WithEvents cmbSearchByColline As ComboBox
    Friend WithEvents cmbSearchBySousColline As ComboBox
    Friend WithEvents dtPickerSearchByDate As DateTimePicker
    Friend WithEvents dgvWaterPoint As DataGridView
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnshowDocument As Button
End Class
