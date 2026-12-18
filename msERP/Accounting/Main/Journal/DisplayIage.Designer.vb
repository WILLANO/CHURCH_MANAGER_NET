<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DisplayIage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DisplayIage))
        Me.EnlargeFileButton = New System.Windows.Forms.Button()
        Me.CloseBtn = New System.Windows.Forms.Button()
        Me.FileSplitContainer = New System.Windows.Forms.SplitContainer()
        Me.FileListBox = New System.Windows.Forms.ListBox()
        Me.FilePictureBox = New System.Windows.Forms.PictureBox()
        Me.EditAttachButton = New System.Windows.Forms.Button()
        Me.ViewFileBtn = New System.Windows.Forms.Button()
        Me.SaveBtnButton = New System.Windows.Forms.Button()
        CType(Me.FileSplitContainer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.FileSplitContainer.Panel1.SuspendLayout()
        Me.FileSplitContainer.Panel2.SuspendLayout()
        Me.FileSplitContainer.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EnlargeFileButton
        '
        Me.EnlargeFileButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.EnlargeFileButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnlargeFileButton.Image = CType(resources.GetObject("EnlargeFileButton.Image"), System.Drawing.Image)
        Me.EnlargeFileButton.Location = New System.Drawing.Point(11, 370)
        Me.EnlargeFileButton.Name = "EnlargeFileButton"
        Me.EnlargeFileButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeFileButton.TabIndex = 63
        Me.EnlargeFileButton.UseVisualStyleBackColor = True
        '
        'CloseBtn
        '
        Me.CloseBtn.Location = New System.Drawing.Point(325, 370)
        Me.CloseBtn.Name = "CloseBtn"
        Me.CloseBtn.Size = New System.Drawing.Size(75, 23)
        Me.CloseBtn.TabIndex = 64
        Me.CloseBtn.Text = "Close"
        Me.CloseBtn.UseVisualStyleBackColor = True
        '
        'FileSplitContainer
        '
        Me.FileSplitContainer.Location = New System.Drawing.Point(8, 12)
        Me.FileSplitContainer.Name = "FileSplitContainer"
        Me.FileSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'FileSplitContainer.Panel1
        '
        Me.FileSplitContainer.Panel1.Controls.Add(Me.FileListBox)
        '
        'FileSplitContainer.Panel2
        '
        Me.FileSplitContainer.Panel2.Controls.Add(Me.FilePictureBox)
        Me.FileSplitContainer.Size = New System.Drawing.Size(396, 352)
        Me.FileSplitContainer.SplitterDistance = 150
        Me.FileSplitContainer.TabIndex = 181
        '
        'FileListBox
        '
        Me.FileListBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FileListBox.FormattingEnabled = True
        Me.FileListBox.Location = New System.Drawing.Point(0, 0)
        Me.FileListBox.Name = "FileListBox"
        Me.FileListBox.Size = New System.Drawing.Size(396, 150)
        Me.FileListBox.TabIndex = 182
        '
        'FilePictureBox
        '
        Me.FilePictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FilePictureBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FilePictureBox.Location = New System.Drawing.Point(0, 0)
        Me.FilePictureBox.Name = "FilePictureBox"
        Me.FilePictureBox.Size = New System.Drawing.Size(396, 198)
        Me.FilePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.FilePictureBox.TabIndex = 37
        Me.FilePictureBox.TabStop = False
        '
        'EditAttachButton
        '
        Me.EditAttachButton.Location = New System.Drawing.Point(227, 370)
        Me.EditAttachButton.Name = "EditAttachButton"
        Me.EditAttachButton.Size = New System.Drawing.Size(92, 24)
        Me.EditAttachButton.TabIndex = 183
        Me.EditAttachButton.Text = "Remove Attach"
        Me.EditAttachButton.UseVisualStyleBackColor = True
        '
        'ViewFileBtn
        '
        Me.ViewFileBtn.Location = New System.Drawing.Point(44, 370)
        Me.ViewFileBtn.Name = "ViewFileBtn"
        Me.ViewFileBtn.Size = New System.Drawing.Size(78, 24)
        Me.ViewFileBtn.TabIndex = 182
        Me.ViewFileBtn.Text = "AddNew"
        Me.ViewFileBtn.UseVisualStyleBackColor = True
        '
        'SaveBtnButton
        '
        Me.SaveBtnButton.Location = New System.Drawing.Point(128, 370)
        Me.SaveBtnButton.Name = "SaveBtnButton"
        Me.SaveBtnButton.Size = New System.Drawing.Size(92, 24)
        Me.SaveBtnButton.TabIndex = 184
        Me.SaveBtnButton.Text = "Save Attach"
        Me.SaveBtnButton.UseVisualStyleBackColor = True
        '
        'DisplayIage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(412, 400)
        Me.Controls.Add(Me.SaveBtnButton)
        Me.Controls.Add(Me.EditAttachButton)
        Me.Controls.Add(Me.FileSplitContainer)
        Me.Controls.Add(Me.ViewFileBtn)
        Me.Controls.Add(Me.CloseBtn)
        Me.Controls.Add(Me.EnlargeFileButton)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(428, 439)
        Me.MinimumSize = New System.Drawing.Size(428, 439)
        Me.Name = "DisplayIage"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Display Attachments"
        Me.FileSplitContainer.Panel1.ResumeLayout(False)
        Me.FileSplitContainer.Panel2.ResumeLayout(False)
        CType(Me.FileSplitContainer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.FileSplitContainer.ResumeLayout(False)
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents EnlargeFileButton As Button
    Friend WithEvents CloseBtn As Button
    Friend WithEvents FileSplitContainer As SplitContainer
    Friend WithEvents FileListBox As ListBox
    Friend WithEvents FilePictureBox As PictureBox
    Friend WithEvents EditAttachButton As Button
    Friend WithEvents ViewFileBtn As Button
    Friend WithEvents SaveBtnButton As Button
End Class
