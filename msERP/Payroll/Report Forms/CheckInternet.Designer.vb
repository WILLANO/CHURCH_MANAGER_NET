<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CheckInternet
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CheckInternet))
        Me.CheckButton = New System.Windows.Forms.Button()
        Me.CNetHelpProvider = New System.Windows.Forms.HelpProvider()
        Me.SuspendLayout()
        '
        'CheckButton
        '
        Me.CNetHelpProvider.SetHelpKeyword(Me.CheckButton, "AccountingSystem_Form_CheckInternet.htm#CheckInternet_CheckButton")
        Me.CNetHelpProvider.SetHelpNavigator(Me.CheckButton, System.Windows.Forms.HelpNavigator.Topic)
        Me.CheckButton.Location = New System.Drawing.Point(84, 105)
        Me.CheckButton.Name = "CheckButton"
        Me.CNetHelpProvider.SetShowHelp(Me.CheckButton, True)
        Me.CheckButton.Size = New System.Drawing.Size(131, 23)
        Me.CheckButton.TabIndex = 0
        Me.CheckButton.Text = "Check Connection"
        Me.CheckButton.UseVisualStyleBackColor = True
        '
        'CNetHelpProvider
        '
        Me.CNetHelpProvider.HelpNamespace = "AccountingSystem.chm"
        '
        'CheckInternet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(292, 266)
        Me.Controls.Add(Me.CheckButton)
        Me.CNetHelpProvider.SetHelpKeyword(Me, "AccountingSystem_Form_CheckInternet.htm")
        Me.CNetHelpProvider.SetHelpNavigator(Me, System.Windows.Forms.HelpNavigator.Topic)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CheckInternet"
        Me.CNetHelpProvider.SetShowHelp(Me, True)
        Me.Text = " CheckInternet"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CheckButton As System.Windows.Forms.Button
    Friend WithEvents CNetHelpProvider As System.Windows.Forms.HelpProvider
End Class
