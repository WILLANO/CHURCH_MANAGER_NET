<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class msPrintMessageBox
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(msPrintMessageBox))
        Me.DontPrintButton = New System.Windows.Forms.Button()
        Me.ScreenButton = New System.Windows.Forms.Button()
        Me.PrinterButton = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EmailButton = New System.Windows.Forms.Button()
        Me.SMSButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'DontPrintButton
        '
        Me.DontPrintButton.DialogResult = System.Windows.Forms.DialogResult.Ignore
        Me.DontPrintButton.Location = New System.Drawing.Point(5, 62)
        Me.DontPrintButton.Name = "DontPrintButton"
        Me.DontPrintButton.Size = New System.Drawing.Size(78, 23)
        Me.DontPrintButton.TabIndex = 0
        Me.DontPrintButton.Text = "&Dont Print"
        Me.DontPrintButton.UseVisualStyleBackColor = True
        '
        'ScreenButton
        '
        Me.ScreenButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.ScreenButton.Location = New System.Drawing.Point(89, 62)
        Me.ScreenButton.Name = "ScreenButton"
        Me.ScreenButton.Size = New System.Drawing.Size(111, 23)
        Me.ScreenButton.TabIndex = 1
        Me.ScreenButton.Text = "&Screen Preview"
        Me.ScreenButton.UseVisualStyleBackColor = True
        '
        'PrinterButton
        '
        Me.PrinterButton.DialogResult = System.Windows.Forms.DialogResult.Yes
        Me.PrinterButton.Location = New System.Drawing.Point(204, 62)
        Me.PrinterButton.Name = "PrinterButton"
        Me.PrinterButton.Size = New System.Drawing.Size(102, 23)
        Me.PrinterButton.TabIndex = 2
        Me.PrinterButton.Text = "Send to &Printer"
        Me.PrinterButton.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(277, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "How would you like to print the results of this transaction?"
        '
        'EmailButton
        '
        Me.EmailButton.DialogResult = System.Windows.Forms.DialogResult.Yes
        Me.EmailButton.Location = New System.Drawing.Point(162, 92)
        Me.EmailButton.Name = "EmailButton"
        Me.EmailButton.Size = New System.Drawing.Size(102, 23)
        Me.EmailButton.TabIndex = 5
        Me.EmailButton.Text = "Send &Email"
        Me.EmailButton.UseVisualStyleBackColor = True
        '
        'SMSButton
        '
        Me.SMSButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SMSButton.Location = New System.Drawing.Point(47, 92)
        Me.SMSButton.Name = "SMSButton"
        Me.SMSButton.Size = New System.Drawing.Size(111, 23)
        Me.SMSButton.TabIndex = 4
        Me.SMSButton.Text = "Send Text &Message"
        Me.SMSButton.UseVisualStyleBackColor = True
        '
        'msPrintMessageBox
        '
        Me.AcceptButton = Me.DontPrintButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(314, 127)
        Me.Controls.Add(Me.EmailButton)
        Me.Controls.Add(Me.SMSButton)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PrinterButton)
        Me.Controls.Add(Me.ScreenButton)
        Me.Controls.Add(Me.DontPrintButton)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(330, 165)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(330, 165)
        Me.Name = "msPrintMessageBox"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Print Option"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DontPrintButton As System.Windows.Forms.Button
    Friend WithEvents ScreenButton As System.Windows.Forms.Button
    Friend WithEvents PrinterButton As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EmailButton As System.Windows.Forms.Button
    Friend WithEvents SMSButton As System.Windows.Forms.Button
End Class
