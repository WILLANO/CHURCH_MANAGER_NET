<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AssignmentsDetail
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
        Dim AssignmentIDLabel As System.Windows.Forms.Label
        Dim AssmntLabel As System.Windows.Forms.Label
        Dim AssmntTypeIDLabel As System.Windows.Forms.Label
        Dim StartDateLabel As System.Windows.Forms.Label
        Dim CompletionDateLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AssignmentsDetail))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AssmntTypeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AssmentTypeEditBtn = New System.Windows.Forms.Button()
        Me.AssmntTextBox = New System.Windows.Forms.TextBox()
        Me.AssignmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CompletionDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.AssignmentIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.AssignmentTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AssignmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentsTableAdapter()
        Me.AssignmentTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentTypesTableAdapter()
        AssignmentIDLabel = New System.Windows.Forms.Label()
        AssmntLabel = New System.Windows.Forms.Label()
        AssmntTypeIDLabel = New System.Windows.Forms.Label()
        StartDateLabel = New System.Windows.Forms.Label()
        CompletionDateLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AssignmentIDLabel
        '
        AssignmentIDLabel.AutoSize = True
        AssignmentIDLabel.Location = New System.Drawing.Point(5, 37)
        AssignmentIDLabel.Name = "AssignmentIDLabel"
        AssignmentIDLabel.Size = New System.Drawing.Size(78, 13)
        AssignmentIDLabel.TabIndex = 0
        AssignmentIDLabel.Text = "Assignment ID:"
        AssignmentIDLabel.Visible = False
        '
        'AssmntLabel
        '
        AssmntLabel.AutoSize = True
        AssmntLabel.Location = New System.Drawing.Point(15, 16)
        AssmntLabel.Name = "AssmntLabel"
        AssmntLabel.Size = New System.Drawing.Size(64, 13)
        AssmntLabel.TabIndex = 2
        AssmntLabel.Text = "Assignment:"
        '
        'AssmntTypeIDLabel
        '
        AssmntTypeIDLabel.AutoSize = True
        AssmntTypeIDLabel.Location = New System.Drawing.Point(15, 42)
        AssmntTypeIDLabel.Name = "AssmntTypeIDLabel"
        AssmntTypeIDLabel.Size = New System.Drawing.Size(91, 13)
        AssmntTypeIDLabel.TabIndex = 4
        AssmntTypeIDLabel.Text = "Assignment Type:"
        '
        'StartDateLabel
        '
        StartDateLabel.AutoSize = True
        StartDateLabel.Location = New System.Drawing.Point(15, 70)
        StartDateLabel.Name = "StartDateLabel"
        StartDateLabel.Size = New System.Drawing.Size(58, 13)
        StartDateLabel.TabIndex = 6
        StartDateLabel.Text = "Start Date:"
        '
        'CompletionDateLabel
        '
        CompletionDateLabel.AutoSize = True
        CompletionDateLabel.Location = New System.Drawing.Point(15, 96)
        CompletionDateLabel.Name = "CompletionDateLabel"
        CompletionDateLabel.Size = New System.Drawing.Size(88, 13)
        CompletionDateLabel.TabIndex = 8
        CompletionDateLabel.Text = "Completion Date:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(15, 121)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 10
        DescriptionLabel.Text = "Description:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(5, 90)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 12
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssmntTypeIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssmentTypeEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(AssmntLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssmntTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(AssmntTypeIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(StartDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(CompletionDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CompletionDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DescriptionTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(533, 227)
        Me.SplitContainer1.SplitterDistance = 435
        Me.SplitContainer1.TabIndex = 0
        '
        'AssmntTypeIDComboBox
        '
        Me.AssmntTypeIDComboBox.FormattingEnabled = True
        Me.AssmntTypeIDComboBox.Location = New System.Drawing.Point(112, 39)
        Me.AssmntTypeIDComboBox.Name = "AssmntTypeIDComboBox"
        Me.AssmntTypeIDComboBox.Size = New System.Drawing.Size(256, 21)
        Me.AssmntTypeIDComboBox.TabIndex = 1
        '
        'AssmentTypeEditBtn
        '
        Me.AssmentTypeEditBtn.Location = New System.Drawing.Point(369, 38)
        Me.AssmentTypeEditBtn.Name = "AssmentTypeEditBtn"
        Me.AssmentTypeEditBtn.Size = New System.Drawing.Size(23, 23)
        Me.AssmentTypeEditBtn.TabIndex = 12
        Me.AssmentTypeEditBtn.Text = "..."
        Me.AssmentTypeEditBtn.UseVisualStyleBackColor = True
        '
        'AssmntTextBox
        '
        Me.AssmntTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AssignmentsBindingSource, "Assmnt", True))
        Me.AssmntTextBox.Location = New System.Drawing.Point(112, 13)
        Me.AssmntTextBox.Name = "AssmntTextBox"
        Me.AssmntTextBox.Size = New System.Drawing.Size(280, 20)
        Me.AssmntTextBox.TabIndex = 0
        '
        'AssignmentsBindingSource
        '
        Me.AssignmentsBindingSource.DataMember = "Assignments"
        Me.AssignmentsBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AssignmentsBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(112, 66)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(280, 20)
        Me.StartDateDateTimePicker.TabIndex = 2
        '
        'CompletionDateDateTimePicker
        '
        Me.CompletionDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AssignmentsBindingSource, "CompletionDate", True))
        Me.CompletionDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.CompletionDateDateTimePicker.Location = New System.Drawing.Point(112, 92)
        Me.CompletionDateDateTimePicker.Name = "CompletionDateDateTimePicker"
        Me.CompletionDateDateTimePicker.Size = New System.Drawing.Size(280, 20)
        Me.CompletionDateDateTimePicker.TabIndex = 3
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AssignmentsBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(112, 118)
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(280, 59)
        Me.DescriptionTextBox.TabIndex = 4
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(AssignmentIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AssignmentIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(92, 225)
        Me.SplitContainer2.SplitterDistance = 186
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(26, 199)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 19
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'AssignmentIDTextBox
        '
        Me.AssignmentIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AssignmentsBindingSource, "AssignmentID", True))
        Me.AssignmentIDTextBox.Location = New System.Drawing.Point(30, 59)
        Me.AssignmentIDTextBox.Name = "AssignmentIDTextBox"
        Me.AssignmentIDTextBox.Size = New System.Drawing.Size(30, 20)
        Me.AssignmentIDTextBox.TabIndex = 1
        Me.AssignmentIDTextBox.Visible = False
        '
        'SaveBtn
        '
        Me.SaveBtn.Location = New System.Drawing.Point(8, 11)
        Me.SaveBtn.Name = "SaveBtn"
        Me.SaveBtn.Size = New System.Drawing.Size(75, 23)
        Me.SaveBtn.TabIndex = 18
        Me.SaveBtn.Text = "Save"
        Me.SaveBtn.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AssignmentsBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(30, 111)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(30, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 13
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(8, 6)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'AssignmentTypesBindingSource
        '
        Me.AssignmentTypesBindingSource.DataMember = "AssignmentTypes"
        Me.AssignmentTypesBindingSource.DataSource = Me.MyDataset
        '
        'AssignmentsTableAdapter
        '
        Me.AssignmentsTableAdapter.ClearBeforeFill = True
        '
        'AssignmentTypesTableAdapter
        '
        Me.AssignmentTypesTableAdapter.ClearBeforeFill = True
        '
        'AssignmentsDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(533, 227)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AssignmentsDetail"
        Me.Text = "Assignments Detail"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents MyDataset As MainDataset
    Friend WithEvents AssignmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsTableAdapter As MainDatasetTableAdapters.AssignmentsTableAdapter
    Friend WithEvents AssmntTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CompletionDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AssignmentIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AssignmentTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentTypesTableAdapter As MainDatasetTableAdapters.AssignmentTypesTableAdapter
    Friend WithEvents AssmentTypeEditBtn As System.Windows.Forms.Button
    Friend WithEvents AssmntTypeIDComboBox As System.Windows.Forms.ComboBox
End Class
