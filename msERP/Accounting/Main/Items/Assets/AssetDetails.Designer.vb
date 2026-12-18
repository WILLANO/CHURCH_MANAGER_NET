<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AssetDetails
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
        Dim DialogItemsTotalValueLabel As System.Windows.Forms.Label
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.txtDepartment = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtTotalValue = New System.Windows.Forms.TextBox()
        Me.txtItemID = New System.Windows.Forms.TextBox()
        Me.txtSerialNo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DepartmentIDLabel = New System.Windows.Forms.Label()
        Me.cmbCategoryID = New System.Windows.Forms.ComboBox()
        Me.PhotosGroupBox = New System.Windows.Forms.GroupBox()
        Me.EnlargeButton = New System.Windows.Forms.Button()
        Me.FileListBox = New System.Windows.Forms.ListBox()
        Me.picItemPhoto = New System.Windows.Forms.PictureBox()
        Me.DelFileButton = New System.Windows.Forms.Button()
        Me.RenameFileButton = New System.Windows.Forms.Button()
        Me.AddFileButton = New System.Windows.Forms.Button()
        Me.MoveButton = New System.Windows.Forms.Button()
        Me.BackPlayButton = New System.Windows.Forms.Button()
        Me.PlayButton = New System.Windows.Forms.Button()
        Me.StopButton = New System.Windows.Forms.Button()
        Me.dtpDateOfPurchase = New System.Windows.Forms.DateTimePicker()
        Me.txtLocation = New System.Windows.Forms.TextBox()
        Me.txtAssignedTo = New System.Windows.Forms.TextBox()
        Me.txtConditions = New System.Windows.Forms.TextBox()
        Me.txtRemarks = New System.Windows.Forms.TextBox()
        Me.txtSupplier = New System.Windows.Forms.TextBox()
        Me.txtDonorCode = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.DialogItemsSaveButton = New System.Windows.Forms.Button()
        Me.txtItemName = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        DialogItemsTotalValueLabel = New System.Windows.Forms.Label()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.PhotosGroupBox.SuspendLayout()
        CType(Me.picItemPhoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DialogItemsTotalValueLabel
        '
        DialogItemsTotalValueLabel.AutoSize = True
        DialogItemsTotalValueLabel.Location = New System.Drawing.Point(46, 389)
        DialogItemsTotalValueLabel.Name = "DialogItemsTotalValueLabel"
        DialogItemsTotalValueLabel.Size = New System.Drawing.Size(74, 13)
        DialogItemsTotalValueLabel.TabIndex = 280
        DialogItemsTotalValueLabel.Text = "Current Value:"
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtItemName)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label3)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtDepartment)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label2)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtTotalValue)
        Me.SplitContainer1.Panel1.Controls.Add(DialogItemsTotalValueLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtItemID)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtSerialNo)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DepartmentIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.cmbCategoryID)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PhotosGroupBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.dtpDateOfPurchase)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtLocation)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtAssignedTo)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtConditions)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtRemarks)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtSupplier)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txtDonorCode)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label16)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label15)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label14)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label13)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label12)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label11)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label8)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer1.Panel2.Controls.Add(Me.DialogItemsSaveButton)
        Me.SplitContainer1.Size = New System.Drawing.Size(889, 415)
        Me.SplitContainer1.SplitterDistance = 771
        Me.SplitContainer1.TabIndex = 0
        '
        'txtDepartment
        '
        Me.txtDepartment.Location = New System.Drawing.Point(139, 142)
        Me.txtDepartment.Name = "txtDepartment"
        Me.txtDepartment.Size = New System.Drawing.Size(226, 20)
        Me.txtDepartment.TabIndex = 282
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 145)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 13)
        Me.Label2.TabIndex = 281
        Me.Label2.Text = "Department:"
        '
        'txtTotalValue
        '
        Me.txtTotalValue.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtTotalValue.Location = New System.Drawing.Point(139, 386)
        Me.txtTotalValue.Name = "txtTotalValue"
        Me.txtTotalValue.Size = New System.Drawing.Size(226, 20)
        Me.txtTotalValue.TabIndex = 279
        Me.txtTotalValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtItemID
        '
        Me.txtItemID.Enabled = False
        Me.txtItemID.Location = New System.Drawing.Point(383, 218)
        Me.txtItemID.Name = "txtItemID"
        Me.txtItemID.ReadOnly = True
        Me.txtItemID.Size = New System.Drawing.Size(39, 20)
        Me.txtItemID.TabIndex = 278
        '
        'txtSerialNo
        '
        Me.txtSerialNo.Location = New System.Drawing.Point(139, 360)
        Me.txtSerialNo.Name = "txtSerialNo"
        Me.txtSerialNo.Size = New System.Drawing.Size(226, 20)
        Me.txtSerialNo.TabIndex = 277
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 363)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 13)
        Me.Label1.TabIndex = 276
        Me.Label1.Text = "Serial/ID Number:"
        '
        'DepartmentIDLabel
        '
        Me.DepartmentIDLabel.AutoSize = True
        Me.DepartmentIDLabel.Location = New System.Drawing.Point(72, 336)
        Me.DepartmentIDLabel.Name = "DepartmentIDLabel"
        Me.DepartmentIDLabel.Size = New System.Drawing.Size(52, 13)
        Me.DepartmentIDLabel.TabIndex = 275
        Me.DepartmentIDLabel.Text = "Category:"
        '
        'cmbCategoryID
        '
        Me.cmbCategoryID.DisplayMember = "MedicineType"
        Me.cmbCategoryID.FormattingEnabled = True
        Me.cmbCategoryID.Location = New System.Drawing.Point(139, 333)
        Me.cmbCategoryID.Name = "cmbCategoryID"
        Me.cmbCategoryID.Size = New System.Drawing.Size(226, 21)
        Me.cmbCategoryID.TabIndex = 274
        Me.cmbCategoryID.ValueMember = "MedicineTypeID"
        '
        'PhotosGroupBox
        '
        Me.PhotosGroupBox.Controls.Add(Me.EnlargeButton)
        Me.PhotosGroupBox.Controls.Add(Me.FileListBox)
        Me.PhotosGroupBox.Controls.Add(Me.picItemPhoto)
        Me.PhotosGroupBox.Controls.Add(Me.DelFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.RenameFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.AddFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.MoveButton)
        Me.PhotosGroupBox.Controls.Add(Me.BackPlayButton)
        Me.PhotosGroupBox.Controls.Add(Me.PlayButton)
        Me.PhotosGroupBox.Controls.Add(Me.StopButton)
        Me.PhotosGroupBox.Location = New System.Drawing.Point(383, 37)
        Me.PhotosGroupBox.Name = "PhotosGroupBox"
        Me.PhotosGroupBox.Size = New System.Drawing.Size(355, 175)
        Me.PhotosGroupBox.TabIndex = 273
        Me.PhotosGroupBox.TabStop = False
        Me.PhotosGroupBox.Text = "Attachments"
        '
        'EnlargeButton
        '
        Me.EnlargeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.EnlargeButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnlargeButton.Location = New System.Drawing.Point(317, 144)
        Me.EnlargeButton.Name = "EnlargeButton"
        Me.EnlargeButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeButton.TabIndex = 7
        Me.EnlargeButton.UseVisualStyleBackColor = True
        '
        'FileListBox
        '
        Me.FileListBox.FormattingEnabled = True
        Me.FileListBox.Location = New System.Drawing.Point(11, 17)
        Me.FileListBox.Name = "FileListBox"
        Me.FileListBox.Size = New System.Drawing.Size(163, 121)
        Me.FileListBox.TabIndex = 166
        '
        'picItemPhoto
        '
        Me.picItemPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picItemPhoto.Location = New System.Drawing.Point(184, 17)
        Me.picItemPhoto.Name = "picItemPhoto"
        Me.picItemPhoto.Size = New System.Drawing.Size(162, 121)
        Me.picItemPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picItemPhoto.TabIndex = 167
        Me.picItemPhoto.TabStop = False
        '
        'DelFileButton
        '
        Me.DelFileButton.Location = New System.Drawing.Point(127, 144)
        Me.DelFileButton.Name = "DelFileButton"
        Me.DelFileButton.Size = New System.Drawing.Size(47, 23)
        Me.DelFileButton.TabIndex = 2
        Me.DelFileButton.Text = "Delete"
        Me.DelFileButton.UseVisualStyleBackColor = True
        '
        'RenameFileButton
        '
        Me.RenameFileButton.Location = New System.Drawing.Point(64, 144)
        Me.RenameFileButton.Name = "RenameFileButton"
        Me.RenameFileButton.Size = New System.Drawing.Size(57, 23)
        Me.RenameFileButton.TabIndex = 1
        Me.RenameFileButton.Text = "Rename"
        Me.RenameFileButton.UseVisualStyleBackColor = True
        '
        'AddFileButton
        '
        Me.AddFileButton.Location = New System.Drawing.Point(11, 144)
        Me.AddFileButton.Name = "AddFileButton"
        Me.AddFileButton.Size = New System.Drawing.Size(47, 23)
        Me.AddFileButton.TabIndex = 0
        Me.AddFileButton.Text = "Add"
        Me.AddFileButton.UseVisualStyleBackColor = True
        '
        'MoveButton
        '
        Me.MoveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MoveButton.Location = New System.Drawing.Point(180, 144)
        Me.MoveButton.Name = "MoveButton"
        Me.MoveButton.Size = New System.Drawing.Size(25, 23)
        Me.MoveButton.TabIndex = 3
        Me.MoveButton.UseVisualStyleBackColor = True
        '
        'BackPlayButton
        '
        Me.BackPlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackPlayButton.Location = New System.Drawing.Point(211, 144)
        Me.BackPlayButton.Name = "BackPlayButton"
        Me.BackPlayButton.Size = New System.Drawing.Size(39, 23)
        Me.BackPlayButton.TabIndex = 4
        Me.BackPlayButton.UseVisualStyleBackColor = True
        '
        'PlayButton
        '
        Me.PlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlayButton.Location = New System.Drawing.Point(277, 144)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(34, 23)
        Me.PlayButton.TabIndex = 6
        Me.PlayButton.UseVisualStyleBackColor = True
        '
        'StopButton
        '
        Me.StopButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.StopButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopButton.Location = New System.Drawing.Point(251, 144)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(25, 23)
        Me.StopButton.TabIndex = 5
        Me.StopButton.UseVisualStyleBackColor = True
        '
        'dtpDateOfPurchase
        '
        Me.dtpDateOfPurchase.CustomFormat = "dd - MMM - yyyy"
        Me.dtpDateOfPurchase.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDateOfPurchase.Location = New System.Drawing.Point(139, 37)
        Me.dtpDateOfPurchase.Name = "dtpDateOfPurchase"
        Me.dtpDateOfPurchase.Size = New System.Drawing.Size(226, 20)
        Me.dtpDateOfPurchase.TabIndex = 63
        '
        'txtLocation
        '
        Me.txtLocation.Location = New System.Drawing.Point(139, 90)
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New System.Drawing.Size(226, 20)
        Me.txtLocation.TabIndex = 62
        '
        'txtAssignedTo
        '
        Me.txtAssignedTo.Location = New System.Drawing.Point(139, 63)
        Me.txtAssignedTo.Name = "txtAssignedTo"
        Me.txtAssignedTo.Size = New System.Drawing.Size(226, 20)
        Me.txtAssignedTo.TabIndex = 61
        '
        'txtConditions
        '
        Me.txtConditions.Location = New System.Drawing.Point(139, 116)
        Me.txtConditions.Name = "txtConditions"
        Me.txtConditions.Size = New System.Drawing.Size(226, 20)
        Me.txtConditions.TabIndex = 60
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(139, 211)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(226, 90)
        Me.txtRemarks.TabIndex = 59
        '
        'txtSupplier
        '
        Me.txtSupplier.Location = New System.Drawing.Point(139, 307)
        Me.txtSupplier.Name = "txtSupplier"
        Me.txtSupplier.Size = New System.Drawing.Size(226, 20)
        Me.txtSupplier.TabIndex = 58
        '
        'txtDonorCode
        '
        Me.txtDonorCode.BackColor = System.Drawing.SystemColors.Info
        Me.txtDonorCode.Location = New System.Drawing.Point(139, 175)
        Me.txtDonorCode.Name = "txtDonorCode"
        Me.txtDonorCode.Size = New System.Drawing.Size(226, 20)
        Me.txtDonorCode.TabIndex = 57
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(76, 310)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(48, 13)
        Me.Label16.TabIndex = 56
        Me.Label16.Text = "Supplier:"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(12, 119)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(54, 13)
        Me.Label15.TabIndex = 55
        Me.Label15.Text = "Condition:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(12, 214)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(85, 13)
        Me.Label14.TabIndex = 54
        Me.Label14.Text = "Remarks/Notes:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(12, 178)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(67, 13)
        Me.Label13.TabIndex = 53
        Me.Label13.Text = "Donor Code:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(12, 93)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(51, 13)
        Me.Label12.TabIndex = 52
        Me.Label12.Text = "Location:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(12, 66)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(74, 13)
        Me.Label11.TabIndex = 51
        Me.Label11.Text = "Responsibility:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(12, 43)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(101, 13)
        Me.Label8.TabIndex = 50
        Me.Label8.Text = "Date Of Acquisition:"
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(17, 41)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 2
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'DialogItemsSaveButton
        '
        Me.DialogItemsSaveButton.Location = New System.Drawing.Point(17, 8)
        Me.DialogItemsSaveButton.Name = "DialogItemsSaveButton"
        Me.DialogItemsSaveButton.Size = New System.Drawing.Size(75, 23)
        Me.DialogItemsSaveButton.TabIndex = 1
        Me.DialogItemsSaveButton.Text = "Save"
        Me.DialogItemsSaveButton.UseVisualStyleBackColor = True
        '
        'txtItemName
        '
        Me.txtItemName.BackColor = System.Drawing.SystemColors.Info
        Me.txtItemName.Location = New System.Drawing.Point(139, 12)
        Me.txtItemName.Name = "txtItemName"
        Me.txtItemName.Size = New System.Drawing.Size(226, 20)
        Me.txtItemName.TabIndex = 284
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(54, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 13)
        Me.Label3.TabIndex = 283
        Me.Label3.Text = "Asset Name:"
        '
        'AssetDetails
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(889, 415)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "AssetDetails"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "AssetDetails"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.PhotosGroupBox.ResumeLayout(False)
        CType(Me.picItemPhoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents dtpDateOfPurchase As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtLocation As System.Windows.Forms.TextBox
    Friend WithEvents txtAssignedTo As System.Windows.Forms.TextBox
    Friend WithEvents txtConditions As System.Windows.Forms.TextBox
    Friend WithEvents txtRemarks As System.Windows.Forms.TextBox
    Friend WithEvents txtSupplier As System.Windows.Forms.TextBox
    Friend WithEvents txtDonorCode As System.Windows.Forms.TextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents DepartmentIDLabel As System.Windows.Forms.Label
    Friend WithEvents cmbCategoryID As System.Windows.Forms.ComboBox
    Friend WithEvents PhotosGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents EnlargeButton As System.Windows.Forms.Button
    Friend WithEvents FileListBox As System.Windows.Forms.ListBox
    Friend WithEvents picItemPhoto As System.Windows.Forms.PictureBox
    Friend WithEvents DelFileButton As System.Windows.Forms.Button
    Friend WithEvents RenameFileButton As System.Windows.Forms.Button
    Friend WithEvents AddFileButton As System.Windows.Forms.Button
    Friend WithEvents MoveButton As System.Windows.Forms.Button
    Friend WithEvents BackPlayButton As System.Windows.Forms.Button
    Friend WithEvents PlayButton As System.Windows.Forms.Button
    Friend WithEvents StopButton As System.Windows.Forms.Button
    Friend WithEvents DialogItemsSaveButton As System.Windows.Forms.Button
    Friend WithEvents txtSerialNo As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtItemID As System.Windows.Forms.TextBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents txtTotalValue As System.Windows.Forms.TextBox
    Friend WithEvents txtDepartment As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtItemName As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
End Class
