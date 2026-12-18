<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SchedulerDialog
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
        Dim SchIDLabel As System.Windows.Forms.Label
        Dim StartsLabel As System.Windows.Forms.Label
        Dim EndsLabel As System.Windows.Forms.Label
        Dim FrequencyLabel As System.Windows.Forms.Label
        Dim TimesLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim RemindB4Label As System.Windows.Forms.Label
        Dim PostRemindLabel As System.Windows.Forms.Label
        Dim PostNoRemindLabel As System.Windows.Forms.Label
        Dim NameLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SchedulerDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.SchedulerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SchedulerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SchedulerTableAdapter()
        Me.SchIDTextBox = New System.Windows.Forms.TextBox()
        Me.JournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StartsDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndsDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.TimesTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.JournalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalTableAdapter()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.NameTextBox = New System.Windows.Forms.TextBox()
        Me.PostNoRemindRadioButton = New System.Windows.Forms.RadioButton()
        Me.PostRemindRadioButton = New System.Windows.Forms.RadioButton()
        Me.RemindB4RadioButton = New System.Windows.Forms.RadioButton()
        Me.JournalIDTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.FreqIDComboBox = New System.Windows.Forms.ComboBox()
        Me.FrequencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FrequencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.FrequencyTableAdapter()
        Me.JournalNoTextBox = New System.Windows.Forms.TextBox()
        Me.TransTypeIDTextBox = New System.Windows.Forms.TextBox()
        SchIDLabel = New System.Windows.Forms.Label()
        StartsLabel = New System.Windows.Forms.Label()
        EndsLabel = New System.Windows.Forms.Label()
        FrequencyLabel = New System.Windows.Forms.Label()
        TimesLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        RemindB4Label = New System.Windows.Forms.Label()
        PostRemindLabel = New System.Windows.Forms.Label()
        PostNoRemindLabel = New System.Windows.Forms.Label()
        NameLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SchedulerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FrequencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SchIDLabel
        '
        SchIDLabel.AutoSize = True
        SchIDLabel.Location = New System.Drawing.Point(23, 152)
        SchIDLabel.Name = "SchIDLabel"
        SchIDLabel.Size = New System.Drawing.Size(43, 13)
        SchIDLabel.TabIndex = 1
        SchIDLabel.Text = "Sch ID:"
        SchIDLabel.Visible = False
        '
        'StartsLabel
        '
        StartsLabel.AutoSize = True
        StartsLabel.Location = New System.Drawing.Point(210, 42)
        StartsLabel.Name = "StartsLabel"
        StartsLabel.Size = New System.Drawing.Size(37, 13)
        StartsLabel.TabIndex = 7
        StartsLabel.Text = "Starts:"
        '
        'EndsLabel
        '
        EndsLabel.AutoSize = True
        EndsLabel.Location = New System.Drawing.Point(210, 68)
        EndsLabel.Name = "EndsLabel"
        EndsLabel.Size = New System.Drawing.Size(34, 13)
        EndsLabel.TabIndex = 9
        EndsLabel.Text = "Ends:"
        '
        'FrequencyLabel
        '
        FrequencyLabel.AutoSize = True
        FrequencyLabel.Location = New System.Drawing.Point(210, 93)
        FrequencyLabel.Name = "FrequencyLabel"
        FrequencyLabel.Size = New System.Drawing.Size(60, 13)
        FrequencyLabel.TabIndex = 11
        FrequencyLabel.Text = "Frequency:"
        '
        'TimesLabel
        '
        TimesLabel.AutoSize = True
        TimesLabel.Location = New System.Drawing.Point(210, 119)
        TimesLabel.Name = "TimesLabel"
        TimesLabel.Size = New System.Drawing.Size(38, 13)
        TimesLabel.TabIndex = 13
        TimesLabel.Text = "Times:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(210, 155)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 15
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'RemindB4Label
        '
        RemindB4Label.AutoSize = True
        RemindB4Label.Location = New System.Drawing.Point(22, 51)
        RemindB4Label.Name = "RemindB4Label"
        RemindB4Label.Size = New System.Drawing.Size(133, 13)
        RemindB4Label.TabIndex = 20
        RemindB4Label.Text = "Remind me before posting:"
        '
        'PostRemindLabel
        '
        PostRemindLabel.AutoSize = True
        PostRemindLabel.Location = New System.Drawing.Point(22, 81)
        PostRemindLabel.Name = "PostRemindLabel"
        PostRemindLabel.Size = New System.Drawing.Size(103, 13)
        PostRemindLabel.TabIndex = 21
        PostRemindLabel.Text = "Post and remind me:"
        '
        'PostNoRemindLabel
        '
        PostNoRemindLabel.AutoSize = True
        PostNoRemindLabel.Location = New System.Drawing.Point(22, 111)
        PostNoRemindLabel.Name = "PostNoRemindLabel"
        PostNoRemindLabel.Size = New System.Drawing.Size(111, 13)
        PostNoRemindLabel.TabIndex = 22
        PostNoRemindLabel.Text = "Post, don't remind me:"
        '
        'NameLabel
        '
        NameLabel.AutoSize = True
        NameLabel.Location = New System.Drawing.Point(210, 15)
        NameLabel.Name = "NameLabel"
        NameLabel.Size = New System.Drawing.Size(38, 13)
        NameLabel.TabIndex = 23
        NameLabel.Text = "Name:"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SchedulerBindingSource
        '
        Me.SchedulerBindingSource.DataMember = "Scheduler"
        Me.SchedulerBindingSource.DataSource = Me.MyDataSet
        '
        'SchedulerTableAdapter
        '
        Me.SchedulerTableAdapter.ClearBeforeFill = True
        '
        'SchIDTextBox
        '
        Me.SchIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SchedulerBindingSource, "SchID", True))
        Me.SchIDTextBox.Location = New System.Drawing.Point(72, 149)
        Me.SchIDTextBox.Name = "SchIDTextBox"
        Me.SchIDTextBox.Size = New System.Drawing.Size(44, 20)
        Me.SchIDTextBox.TabIndex = 2
        Me.SchIDTextBox.Visible = False
        '
        'JournalBindingSource
        '
        Me.JournalBindingSource.DataMember = "Journal"
        Me.JournalBindingSource.DataSource = Me.MyDataSet
        '
        'StartsDateTimePicker
        '
        Me.StartsDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SchedulerBindingSource, "Starts", True))
        Me.StartsDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartsDateTimePicker.Location = New System.Drawing.Point(293, 38)
        Me.StartsDateTimePicker.Name = "StartsDateTimePicker"
        Me.StartsDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.StartsDateTimePicker.TabIndex = 4
        '
        'EndsDateTimePicker
        '
        Me.EndsDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SchedulerBindingSource, "Ends", True))
        Me.EndsDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndsDateTimePicker.Location = New System.Drawing.Point(293, 64)
        Me.EndsDateTimePicker.Name = "EndsDateTimePicker"
        Me.EndsDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.EndsDateTimePicker.TabIndex = 5
        '
        'TimesTextBox
        '
        Me.TimesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SchedulerBindingSource, "Times", True))
        Me.TimesTextBox.Location = New System.Drawing.Point(293, 116)
        Me.TimesTextBox.MaxLength = 2
        Me.TimesTextBox.Name = "TimesTextBox"
        Me.TimesTextBox.Size = New System.Drawing.Size(200, 20)
        Me.TimesTextBox.TabIndex = 7
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SchedulerBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(293, 151)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(70, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 16
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'JournalTableAdapter
        '
        Me.JournalTableAdapter.ClearBeforeFill = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(122, 151)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 17
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'SaveBtn
        '
        Me.SaveBtn.Location = New System.Drawing.Point(522, 12)
        Me.SaveBtn.Name = "SaveBtn"
        Me.SaveBtn.Size = New System.Drawing.Size(75, 23)
        Me.SaveBtn.TabIndex = 8
        Me.SaveBtn.Text = "Save"
        Me.SaveBtn.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(522, 154)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 10
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'NameTextBox
        '
        Me.NameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SchedulerBindingSource, "sName", True))
        Me.NameTextBox.Location = New System.Drawing.Point(293, 12)
        Me.NameTextBox.Name = "NameTextBox"
        Me.NameTextBox.Size = New System.Drawing.Size(200, 20)
        Me.NameTextBox.TabIndex = 3
        '
        'PostNoRemindRadioButton
        '
        Me.PostNoRemindRadioButton.AutoSize = True
        Me.PostNoRemindRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.SchedulerBindingSource, "PostNoRemind", True))
        Me.PostNoRemindRadioButton.Location = New System.Drawing.Point(161, 111)
        Me.PostNoRemindRadioButton.Name = "PostNoRemindRadioButton"
        Me.PostNoRemindRadioButton.Size = New System.Drawing.Size(14, 13)
        Me.PostNoRemindRadioButton.TabIndex = 2
        Me.PostNoRemindRadioButton.UseVisualStyleBackColor = True
        '
        'PostRemindRadioButton
        '
        Me.PostRemindRadioButton.AutoSize = True
        Me.PostRemindRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.SchedulerBindingSource, "PostRemind", True))
        Me.PostRemindRadioButton.Location = New System.Drawing.Point(161, 81)
        Me.PostRemindRadioButton.Name = "PostRemindRadioButton"
        Me.PostRemindRadioButton.Size = New System.Drawing.Size(14, 13)
        Me.PostRemindRadioButton.TabIndex = 1
        Me.PostRemindRadioButton.UseVisualStyleBackColor = True
        '
        'RemindB4RadioButton
        '
        Me.RemindB4RadioButton.AutoSize = True
        Me.RemindB4RadioButton.Checked = True
        Me.RemindB4RadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.SchedulerBindingSource, "RemindB4", True))
        Me.RemindB4RadioButton.Location = New System.Drawing.Point(161, 51)
        Me.RemindB4RadioButton.Name = "RemindB4RadioButton"
        Me.RemindB4RadioButton.Size = New System.Drawing.Size(14, 13)
        Me.RemindB4RadioButton.TabIndex = 0
        Me.RemindB4RadioButton.TabStop = True
        Me.RemindB4RadioButton.UseVisualStyleBackColor = True
        '
        'JournalIDTextBox
        '
        Me.JournalIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SchedulerBindingSource, "JournalID", True))
        Me.JournalIDTextBox.Enabled = False
        Me.JournalIDTextBox.Location = New System.Drawing.Point(522, 42)
        Me.JournalIDTextBox.Name = "JournalIDTextBox"
        Me.JournalIDTextBox.ReadOnly = True
        Me.JournalIDTextBox.Size = New System.Drawing.Size(75, 20)
        Me.JournalIDTextBox.TabIndex = 28
        Me.JournalIDTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.JournalIDTextBox.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(22, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 13)
        Me.Label1.TabIndex = 29
        Me.Label1.Text = "Journal No:"
        '
        'FreqIDComboBox
        '
        Me.FreqIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.FreqIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.FreqIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.SchedulerBindingSource, "FreqID", True))
        Me.FreqIDComboBox.DataSource = Me.FrequencyBindingSource
        Me.FreqIDComboBox.DisplayMember = "Frequency"
        Me.FreqIDComboBox.FormattingEnabled = True
        Me.FreqIDComboBox.Location = New System.Drawing.Point(293, 90)
        Me.FreqIDComboBox.Name = "FreqIDComboBox"
        Me.FreqIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.FreqIDComboBox.TabIndex = 6
        Me.FreqIDComboBox.ValueMember = "FreqID"
        '
        'FrequencyBindingSource
        '
        Me.FrequencyBindingSource.DataMember = "Frequency"
        Me.FrequencyBindingSource.DataSource = Me.MyDataSet
        '
        'FrequencyTableAdapter
        '
        Me.FrequencyTableAdapter.ClearBeforeFill = True
        '
        'JournalNoTextBox
        '
        Me.JournalNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SchedulerBindingSource, "JournalNo", True))
        Me.JournalNoTextBox.Location = New System.Drawing.Point(89, 12)
        Me.JournalNoTextBox.Name = "JournalNoTextBox"
        Me.JournalNoTextBox.ReadOnly = True
        Me.JournalNoTextBox.Size = New System.Drawing.Size(86, 20)
        Me.JournalNoTextBox.TabIndex = 31
        '
        'TransTypeIDTextBox
        '
        Me.TransTypeIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SchedulerBindingSource, "TransTypeID", True))
        Me.TransTypeIDTextBox.Location = New System.Drawing.Point(534, 154)
        Me.TransTypeIDTextBox.Name = "TransTypeIDTextBox"
        Me.TransTypeIDTextBox.Size = New System.Drawing.Size(45, 20)
        Me.TransTypeIDTextBox.TabIndex = 32
        '
        'SchedulerDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(615, 196)
        Me.Controls.Add(Me.JournalNoTextBox)
        Me.Controls.Add(Me.FreqIDComboBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.JournalIDTextBox)
        Me.Controls.Add(Me.RemindB4RadioButton)
        Me.Controls.Add(Me.PostRemindRadioButton)
        Me.Controls.Add(Me.PostNoRemindRadioButton)
        Me.Controls.Add(NameLabel)
        Me.Controls.Add(Me.NameTextBox)
        Me.Controls.Add(PostNoRemindLabel)
        Me.Controls.Add(PostRemindLabel)
        Me.Controls.Add(RemindB4Label)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.SaveBtn)
        Me.Controls.Add(Me.CloneCheckBox)
        Me.Controls.Add(SchIDLabel)
        Me.Controls.Add(Me.SchIDTextBox)
        Me.Controls.Add(StartsLabel)
        Me.Controls.Add(Me.StartsDateTimePicker)
        Me.Controls.Add(EndsLabel)
        Me.Controls.Add(Me.EndsDateTimePicker)
        Me.Controls.Add(FrequencyLabel)
        Me.Controls.Add(TimesLabel)
        Me.Controls.Add(Me.TimesTextBox)
        Me.Controls.Add(LastUpdatedLabel)
        Me.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.Controls.Add(Me.TransTypeIDTextBox)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SchedulerDialog"
        Me.Text = " Schedule Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SchedulerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FrequencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents SchedulerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SchIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StartsDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndsDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents TimesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents JournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalTableAdapter As MainDataSetTableAdapters.JournalTableAdapter
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SchedulerTableAdapter As MainDataSetTableAdapters.SchedulerTableAdapter
    Friend WithEvents NameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PostNoRemindRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PostRemindRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents RemindB4RadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents JournalIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents FreqIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents FrequencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FrequencyTableAdapter As MainDataSetTableAdapters.FrequencyTableAdapter
    Friend WithEvents JournalNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TransTypeIDTextBox As System.Windows.Forms.TextBox
End Class
