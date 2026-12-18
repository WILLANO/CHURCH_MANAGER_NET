<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpDependantDialog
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
        Me.components = New System.ComponentModel.Container()
        Dim SpouseLabel As System.Windows.Forms.Label
        Dim EmpDependantIDLabel As System.Windows.Forms.Label
        Dim FirstNameLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim SurnameLabel As System.Windows.Forms.Label
        Dim OtherNamesLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim DateOfBirthLabel As System.Windows.Forms.Label
        Dim ActiveLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpDependantDialog))
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpDependantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpDependantIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.OtherNamesTextBox = New System.Windows.Forms.TextBox()
        Me.DateOfBirthDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SpouseCheckBox = New System.Windows.Forms.CheckBox()
        Me.PhotoButton = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DependantPictureBox = New System.Windows.Forms.PictureBox()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.EmpDependantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDependantTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        SpouseLabel = New System.Windows.Forms.Label()
        EmpDependantIDLabel = New System.Windows.Forms.Label()
        FirstNameLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        SurnameLabel = New System.Windows.Forms.Label()
        OtherNamesLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        DateOfBirthLabel = New System.Windows.Forms.Label()
        ActiveLabel = New System.Windows.Forms.Label()
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DependantPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'SpouseLabel
        '
        SpouseLabel.AutoSize = True
        SpouseLabel.Location = New System.Drawing.Point(7, 150)
        SpouseLabel.Name = "SpouseLabel"
        SpouseLabel.Size = New System.Drawing.Size(46, 13)
        SpouseLabel.TabIndex = 19
        SpouseLabel.Text = "Spouse:"
        '
        'EmpDependantIDLabel
        '
        EmpDependantIDLabel.AutoSize = True
        EmpDependantIDLabel.Location = New System.Drawing.Point(24, 399)
        EmpDependantIDLabel.Name = "EmpDependantIDLabel"
        EmpDependantIDLabel.Size = New System.Drawing.Size(101, 13)
        EmpDependantIDLabel.TabIndex = 0
        EmpDependantIDLabel.Text = "Emp Dependant ID:"
        EmpDependantIDLabel.Visible = False
        '
        'FirstNameLabel
        '
        FirstNameLabel.AutoSize = True
        FirstNameLabel.Location = New System.Drawing.Point(7, 38)
        FirstNameLabel.Name = "FirstNameLabel"
        FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        FirstNameLabel.TabIndex = 2
        FirstNameLabel.Text = "First Name:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(24, 374)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 14
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'SurnameLabel
        '
        SurnameLabel.AutoSize = True
        SurnameLabel.Location = New System.Drawing.Point(7, 64)
        SurnameLabel.Name = "SurnameLabel"
        SurnameLabel.Size = New System.Drawing.Size(52, 13)
        SurnameLabel.TabIndex = 4
        SurnameLabel.Text = "Surname:"
        '
        'OtherNamesLabel
        '
        OtherNamesLabel.AutoSize = True
        OtherNamesLabel.Location = New System.Drawing.Point(7, 90)
        OtherNamesLabel.Name = "OtherNamesLabel"
        OtherNamesLabel.Size = New System.Drawing.Size(72, 13)
        OtherNamesLabel.TabIndex = 6
        OtherNamesLabel.Text = "Other Names:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(7, 11)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 8
        EmployeeIDLabel.Text = "Employee :"
        '
        'DateOfBirthLabel
        '
        DateOfBirthLabel.AutoSize = True
        DateOfBirthLabel.Location = New System.Drawing.Point(7, 117)
        DateOfBirthLabel.Name = "DateOfBirthLabel"
        DateOfBirthLabel.Size = New System.Drawing.Size(71, 13)
        DateOfBirthLabel.TabIndex = 10
        DateOfBirthLabel.Text = "Date Of Birth:"
        '
        'ActiveLabel
        '
        ActiveLabel.AutoSize = True
        ActiveLabel.Location = New System.Drawing.Point(430, 14)
        ActiveLabel.Name = "ActiveLabel"
        ActiveLabel.Size = New System.Drawing.Size(40, 13)
        ActiveLabel.TabIndex = 12
        ActiveLabel.Text = "Active:"
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpDependantBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(83, 8)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(305, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'EmpDependantBindingSource
        '
        Me.EmpDependantBindingSource.DataMember = "EmpDependant"
        Me.EmpDependantBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpDependantIDTextBox
        '
        Me.EmpDependantIDTextBox.Location = New System.Drawing.Point(131, 396)
        Me.EmpDependantIDTextBox.Name = "EmpDependantIDTextBox"
        Me.EmpDependantIDTextBox.Size = New System.Drawing.Size(59, 20)
        Me.EmpDependantIDTextBox.TabIndex = 1
        Me.EmpDependantIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(131, 370)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(59, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 15
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'OtherNamesTextBox
        '
        Me.OtherNamesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDependantBindingSource, "OtherNames", True))
        Me.OtherNamesTextBox.Location = New System.Drawing.Point(83, 87)
        Me.OtherNamesTextBox.Name = "OtherNamesTextBox"
        Me.OtherNamesTextBox.Size = New System.Drawing.Size(305, 20)
        Me.OtherNamesTextBox.TabIndex = 3
        '
        'DateOfBirthDateTimePicker
        '
        Me.DateOfBirthDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpDependantBindingSource, "DateOfBirth", True))
        Me.DateOfBirthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOfBirthDateTimePicker.Location = New System.Drawing.Point(83, 113)
        Me.DateOfBirthDateTimePicker.Name = "DateOfBirthDateTimePicker"
        Me.DateOfBirthDateTimePicker.Size = New System.Drawing.Size(305, 20)
        Me.DateOfBirthDateTimePicker.TabIndex = 4
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDependantBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(83, 61)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.SurnameTextBox.TabIndex = 2
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDependantBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(83, 35)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.FirstNameTextBox.TabIndex = 1
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(12, 9)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 1
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(16, 93)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 43
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.Checked = True
        Me.ActiveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpDependantBindingSource, "Active", True))
        Me.ActiveCheckBox.Location = New System.Drawing.Point(476, 9)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.ActiveCheckBox.Size = New System.Drawing.Size(17, 24)
        Me.ActiveCheckBox.TabIndex = 7
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(12, 393)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 2
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SpouseCheckBox
        '
        Me.SpouseCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpDependantBindingSource, "Spouse", True))
        Me.SpouseCheckBox.Location = New System.Drawing.Point(83, 145)
        Me.SpouseCheckBox.Name = "SpouseCheckBox"
        Me.SpouseCheckBox.Size = New System.Drawing.Size(18, 24)
        Me.SpouseCheckBox.TabIndex = 5
        '
        'PhotoButton
        '
        Me.PhotoButton.Location = New System.Drawing.Point(83, 313)
        Me.PhotoButton.Name = "PhotoButton"
        Me.PhotoButton.Size = New System.Drawing.Size(146, 23)
        Me.PhotoButton.TabIndex = 6
        Me.PhotoButton.Text = "Load Photo..."
        Me.PhotoButton.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 184)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 13)
        Me.Label1.TabIndex = 18
        Me.Label1.Text = "Photo :"
        '
        'DependantPictureBox
        '
        Me.DependantPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("Image", Me.EmpDependantBindingSource, "Photo", True))
        Me.DependantPictureBox.Location = New System.Drawing.Point(83, 184)
        Me.DependantPictureBox.Name = "DependantPictureBox"
        Me.DependantPictureBox.Size = New System.Drawing.Size(146, 123)
        Me.DependantPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.DependantPictureBox.TabIndex = 17
        Me.DependantPictureBox.TabStop = False
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'EmpDependantTableAdapter
        '
        Me.EmpDependantTableAdapter.ClearBeforeFill = True
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.PhotoButton)
        Me.SplitContainer2.Panel1.Controls.Add(SpouseLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.Label1)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DependantPictureBox)
        Me.SplitContainer2.Panel1.Controls.Add(EmpDependantIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SpouseCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmpDependantIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DateOfBirthDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(DateOfBirthLabel)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.OtherNamesTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(ActiveLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ActiveCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(OtherNamesLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SurnameTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(SurnameLabel)
        Me.SplitContainer2.Panel1.Controls.Add(FirstNameLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.FirstNameTextBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(616, 428)
        Me.SplitContainer2.SplitterDistance = 512
        Me.SplitContainer2.TabIndex = 25
        '
        'EmpDependantDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(616, 428)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpDependantDialog"
        Me.Text = "Dependant Details"
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DependantPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpDependantIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents OtherNamesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateOfBirthDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SpouseCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PhotoButton As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DependantPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpDependantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpDependantTableAdapter As MainDataSetTableAdapters.EmpDependantTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
