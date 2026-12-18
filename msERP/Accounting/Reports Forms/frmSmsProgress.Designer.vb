<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSmsProgress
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSmsProgress))
        Me.lblRecipient = New System.Windows.Forms.Label()
        Me.lblCounter = New System.Windows.Forms.Label()
        Me.progressBarSms = New System.Windows.Forms.ProgressBar()
        Me.SuspendLayout()
        '
        'lblRecipient
        '
        Me.lblRecipient.AutoSize = True
        Me.lblRecipient.Location = New System.Drawing.Point(12, 45)
        Me.lblRecipient.Name = "lblRecipient"
        Me.lblRecipient.Size = New System.Drawing.Size(39, 13)
        Me.lblRecipient.TabIndex = 0
        Me.lblRecipient.Text = "Label1"
        '
        'lblCounter
        '
        Me.lblCounter.AutoSize = True
        Me.lblCounter.Location = New System.Drawing.Point(12, 90)
        Me.lblCounter.Name = "lblCounter"
        Me.lblCounter.Size = New System.Drawing.Size(39, 13)
        Me.lblCounter.TabIndex = 1
        Me.lblCounter.Text = "Label2"
        '
        'progressBarSms
        '
        Me.progressBarSms.Location = New System.Drawing.Point(3, 123)
        Me.progressBarSms.Name = "progressBarSms"
        Me.progressBarSms.Size = New System.Drawing.Size(321, 23)
        Me.progressBarSms.TabIndex = 2
        '
        'frmSmsProgress
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(337, 149)
        Me.Controls.Add(Me.progressBarSms)
        Me.Controls.Add(Me.lblCounter)
        Me.Controls.Add(Me.lblRecipient)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmSmsProgress"
        Me.Text = "frmSmsProgress"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblRecipient As System.Windows.Forms.Label
    Friend WithEvents lblCounter As System.Windows.Forms.Label
    Friend WithEvents progressBarSms As System.Windows.Forms.ProgressBar
End Class
