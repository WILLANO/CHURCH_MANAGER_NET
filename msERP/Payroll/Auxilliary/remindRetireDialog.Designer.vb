<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class remindRetireDialog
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
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim RemindLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim DateRemindLabel As System.Windows.Forms.Label
        Dim RetireIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(remindRetireDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.RemindRetireBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RemindRetireTableAdapter = New ChurchManagement.MainDataSetTableAdapters.RemindRetireTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.RemindCheckBox = New System.Windows.Forms.CheckBox()
        Me.DateRemindDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.RetireIDTextBox = New System.Windows.Forms.TextBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        DescriptionLabel = New System.Windows.Forms.Label()
        RemindLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        DateRemindLabel = New System.Windows.Forms.Label()
        RetireIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RemindRetireBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(12, 42)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 6
        DescriptionLabel.Text = "Description:"
        '
        'RemindLabel
        '
        RemindLabel.AutoSize = True
        RemindLabel.Location = New System.Drawing.Point(12, 122)
        RemindLabel.Name = "RemindLabel"
        RemindLabel.Size = New System.Drawing.Size(63, 13)
        RemindLabel.TabIndex = 2
        RemindLabel.Text = "Remind me:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(12, 16)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 4
        EmployeeIDLabel.Text = "Employee :"
        '
        'DateRemindLabel
        '
        DateRemindLabel.AutoSize = True
        DateRemindLabel.Location = New System.Drawing.Point(12, 151)
        DateRemindLabel.Name = "DateRemindLabel"
        DateRemindLabel.Size = New System.Drawing.Size(81, 13)
        DateRemindLabel.TabIndex = 6
        DateRemindLabel.Text = "Reminder Date:"
        '
        'RetireIDLabel
        '
        RetireIDLabel.AutoSize = True
        RetireIDLabel.Location = New System.Drawing.Point(11, 61)
        RetireIDLabel.Name = "RetireIDLabel"
        RetireIDLabel.Size = New System.Drawing.Size(52, 13)
        RetireIDLabel.TabIndex = 0
        RetireIDLabel.Text = "Retire ID:"
        RetireIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(6, 148)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 8
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RemindRetireBindingSource
        '
        Me.RemindRetireBindingSource.DataMember = "RemindRetire"
        Me.RemindRetireBindingSource.DataSource = Me.MyDataSet
        '
        'RemindRetireTableAdapter
        '
        Me.RemindRetireTableAdapter.ClearBeforeFill = True
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RemindRetireBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(102, 39)
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(317, 72)
        Me.DescriptionTextBox.TabIndex = 7
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.RemindRetireBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(102, 12)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(317, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'RemindCheckBox
        '
        Me.RemindCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.RemindRetireBindingSource, "Remind", True))
        Me.RemindCheckBox.Location = New System.Drawing.Point(102, 117)
        Me.RemindCheckBox.Name = "RemindCheckBox"
        Me.RemindCheckBox.Size = New System.Drawing.Size(17, 24)
        Me.RemindCheckBox.TabIndex = 1
        '
        'DateRemindDateTimePicker
        '
        Me.DateRemindDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.RemindRetireBindingSource, "DateRemind", True))
        Me.DateRemindDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateRemindDateTimePicker.Location = New System.Drawing.Point(102, 147)
        Me.DateRemindDateTimePicker.Name = "DateRemindDateTimePicker"
        Me.DateRemindDateTimePicker.Size = New System.Drawing.Size(317, 20)
        Me.DateRemindDateTimePicker.TabIndex = 2
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(10, 40)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 30
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'RetireIDTextBox
        '
        Me.RetireIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RemindRetireBindingSource, "RetireID", True))
        Me.RetireIDTextBox.Location = New System.Drawing.Point(10, 77)
        Me.RetireIDTextBox.Name = "RetireIDTextBox"
        Me.RetireIDTextBox.Size = New System.Drawing.Size(53, 20)
        Me.RetireIDTextBox.TabIndex = 1
        Me.RetireIDTextBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(10, 318)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(10, 11)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.RemindRetireBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(7, 164)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(84, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 9
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(12, 12)
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DescriptionTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DateRemindDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(DateRemindLabel)
        Me.SplitContainer2.Panel1.Controls.Add(RemindLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RemindCheckBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(RetireIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.RetireIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(563, 357)
        Me.SplitContainer2.SplitterDistance = 459
        Me.SplitContainer2.TabIndex = 25
        '
        'remindRetireDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(587, 395)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "remindRetireDialog"
        Me.Text = " Reminder Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RemindRetireBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents RemindRetireBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RemindRetireTableAdapter As MainDataSetTableAdapters.RemindRetireTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RemindCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DateRemindDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents RetireIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
