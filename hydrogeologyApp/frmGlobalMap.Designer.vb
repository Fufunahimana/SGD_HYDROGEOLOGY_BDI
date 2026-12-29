<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGlobalMap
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
        webViewGlobal = New Microsoft.Web.WebView2.WinForms.WebView2()
        CType(webViewGlobal, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' webViewGlobal
        ' 
        webViewGlobal.AllowExternalDrop = True
        webViewGlobal.CreationProperties = Nothing
        webViewGlobal.DefaultBackgroundColor = Color.White
        webViewGlobal.Dock = DockStyle.Fill
        webViewGlobal.Location = New Point(0, 0)
        webViewGlobal.Name = "webViewGlobal"
        webViewGlobal.Size = New Size(1182, 853)
        webViewGlobal.TabIndex = 0
        webViewGlobal.ZoomFactor = 1R
        ' 
        ' frmGlobalMap
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1182, 853)
        Controls.Add(webViewGlobal)
        Name = "frmGlobalMap"
        Text = "frmGlobalMap"
        CType(webViewGlobal, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents webViewGlobal As Microsoft.Web.WebView2.WinForms.WebView2
End Class
