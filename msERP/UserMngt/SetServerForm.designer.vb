<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SetServerForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SetServerForm))
        Me.ServerBrowserDialog = New System.Windows.Forms.FolderBrowserDialog()
        Me.SeveralRadioButton = New System.Windows.Forms.RadioButton()
        Me.OneRadioButton = New System.Windows.Forms.RadioButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.NoTextBox = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ServerGroupBox = New System.Windows.Forms.GroupBox()
        Me.NoLabel = New System.Windows.Forms.Label()
        Me.NoRadioButton = New System.Windows.Forms.RadioButton()
        Me.YesRadioButton = New System.Windows.Forms.RadioButton()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.NoteRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pathTextBox = New System.Windows.Forms.TextBox()
        Me.pathButton = New System.Windows.Forms.Button()
        Me.ServerGroupBox.SuspendLayout()
        Me.SuspendLayout()
        '
        'SeveralRadioButton
        '
        Me.SeveralRadioButton.AutoSize = True
        Me.SeveralRadioButton.Location = New System.Drawing.Point(210, 59)
        Me.SeveralRadioButton.Name = "SeveralRadioButton"
        Me.SeveralRadioButton.Size = New System.Drawing.Size(171, 17)
        Me.SeveralRadioButton.TabIndex = 1
        Me.SeveralRadioButton.Text = "Several Computers:      Total of"
        Me.SeveralRadioButton.UseVisualStyleBackColor = True
        '
        'OneRadioButton
        '
        Me.OneRadioButton.AutoSize = True
        Me.OneRadioButton.Location = New System.Drawing.Point(161, 59)
        Me.OneRadioButton.Name = "OneRadioButton"
        Me.OneRadioButton.Size = New System.Drawing.Size(45, 17)
        Me.OneRadioButton.TabIndex = 0
        Me.OneRadioButton.Text = "One"
        Me.OneRadioButton.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(13, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(286, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Will you use msBusiness ERP in one or several computers?"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(13, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(434, 13)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "msBusiness ERP can be used in one or several computers as per your licensing agre" & _
            "ement"
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(344, 389)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 7
        Me.CancelBtn.Text = "&Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(422, 389)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 6
        Me.SaveButton.Text = "&Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'NoTextBox
        '
        Me.NoTextBox.Enabled = False
        Me.NoTextBox.Location = New System.Drawing.Point(380, 58)
        Me.NoTextBox.Name = "NoTextBox"
        Me.NoTextBox.Size = New System.Drawing.Size(29, 20)
        Me.NoTextBox.TabIndex = 15
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(415, 61)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(57, 13)
        Me.Label7.TabIndex = 16
        Me.Label7.Text = "Computers"
        '
        'ServerGroupBox
        '
        Me.ServerGroupBox.Controls.Add(Me.NoLabel)
        Me.ServerGroupBox.Controls.Add(Me.NoRadioButton)
        Me.ServerGroupBox.Controls.Add(Me.YesRadioButton)
        Me.ServerGroupBox.Controls.Add(Me.Label1)
        Me.ServerGroupBox.Enabled = False
        Me.ServerGroupBox.Location = New System.Drawing.Point(12, 82)
        Me.ServerGroupBox.Name = "ServerGroupBox"
        Me.ServerGroupBox.Size = New System.Drawing.Size(485, 65)
        Me.ServerGroupBox.TabIndex = 18
        Me.ServerGroupBox.TabStop = False
        Me.ServerGroupBox.Text = "Server Settings"
        '
        'NoLabel
        '
        Me.NoLabel.AutoSize = True
        Me.NoLabel.Location = New System.Drawing.Point(133, 42)
        Me.NoLabel.Name = "NoLabel"
        Me.NoLabel.Size = New System.Drawing.Size(346, 13)
        Me.NoLabel.TabIndex = 28
        Me.NoLabel.Text = "If No, please install msBusiness ERP and run this setup in the server first"
        Me.NoLabel.Visible = False
        '
        'NoRadioButton
        '
        Me.NoRadioButton.AutoSize = True
        Me.NoRadioButton.Location = New System.Drawing.Point(198, 22)
        Me.NoRadioButton.Name = "NoRadioButton"
        Me.NoRadioButton.Size = New System.Drawing.Size(39, 17)
        Me.NoRadioButton.TabIndex = 20
        Me.NoRadioButton.Text = "No"
        Me.NoRadioButton.UseVisualStyleBackColor = True
        '
        'YesRadioButton
        '
        Me.YesRadioButton.AutoSize = True
        Me.YesRadioButton.Location = New System.Drawing.Point(149, 22)
        Me.YesRadioButton.Name = "YesRadioButton"
        Me.YesRadioButton.Size = New System.Drawing.Size(43, 17)
        Me.YesRadioButton.TabIndex = 19
        Me.YesRadioButton.Text = "&Yes"
        Me.YesRadioButton.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(137, 13)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Is this the server computer?"
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(80, 213)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 38
        Me.EditButton.Text = "Edit Path"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(85, 192)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 13)
        Me.Label8.TabIndex = 37
        Me.Label8.Text = "Current path:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(18, 257)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 36
        Me.Label4.Text = "Note:"
        '
        'NoteRichTextBox
        '
        Me.NoteRichTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.NoteRichTextBox.Location = New System.Drawing.Point(12, 273)
        Me.NoteRichTextBox.Name = "NoteRichTextBox"
        Me.NoteRichTextBox.ReadOnly = True
        Me.NoteRichTextBox.Size = New System.Drawing.Size(485, 107)
        Me.NoteRichTextBox.TabIndex = 35
        Me.NoteRichTextBox.Text = resources.GetString("NoteRichTextBox.Text")
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(201, 247)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(142, 13)
        Me.Label6.TabIndex = 34
        Me.Label6.Text = "Or locate the database path:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(18, 152)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(471, 26)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "If you have the server's database path, or you would like to create a new folder " & _
            "then copy the path" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "and paste or type it in the textbox below (click the 'Edit P" & _
            "ath' button to enable the textbox):"
        '
        'pathTextBox
        '
        Me.pathTextBox.Location = New System.Drawing.Point(161, 192)
        Me.pathTextBox.Multiline = True
        Me.pathTextBox.Name = "pathTextBox"
        Me.pathTextBox.ReadOnly = True
        Me.pathTextBox.Size = New System.Drawing.Size(330, 44)
        Me.pathTextBox.TabIndex = 31
        '
        'pathButton
        '
        Me.pathButton.Location = New System.Drawing.Point(349, 242)
        Me.pathButton.Name = "pathButton"
        Me.pathButton.Size = New System.Drawing.Size(142, 23)
        Me.pathButton.TabIndex = 32
        Me.pathButton.Text = "&Browse database path..."
        Me.pathButton.UseVisualStyleBackColor = True
        '
        'SetServerForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(509, 419)
        Me.Controls.Add(Me.EditButton)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.NoteRichTextBox)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.pathTextBox)
        Me.Controls.Add(Me.pathButton)
        Me.Controls.Add(Me.ServerGroupBox)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.NoTextBox)
        Me.Controls.Add(Me.SaveButton)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.SeveralRadioButton)
        Me.Controls.Add(Me.OneRadioButton)
        Me.Controls.Add(Me.Label3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SetServerForm"
        Me.Text = "Server Configuration"
        Me.ServerGroupBox.ResumeLayout(False)
        Me.ServerGroupBox.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ServerBrowserDialog As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents SeveralRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents OneRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents NoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ServerGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents NoLabel As System.Windows.Forms.Label
    Friend WithEvents NoRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents YesRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents NoteRichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents pathTextBox As System.Windows.Forms.TextBox
    Friend WithEvents pathButton As System.Windows.Forms.Button
End Class
