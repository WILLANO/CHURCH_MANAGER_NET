<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TerminationDetail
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
        Dim TerminationIDLabel As System.Windows.Forms.Label
        Dim EmpIDLabel As System.Windows.Forms.Label
        Dim TDateLabel As System.Windows.Forms.Label
        Dim ReasonLabel As System.Windows.Forms.Label
        Dim DetailsLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TerminationDetail))
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmpEditBtn = New System.Windows.Forms.Button()
        Me.EmpIDComboBox = New System.Windows.Forms.ComboBox()
        Me.TDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.TerminationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.ReasonTextBox = New System.Windows.Forms.TextBox()
        Me.DetailsTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.TerminationIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmployeesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TerminationTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TerminationTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        TerminationIDLabel = New System.Windows.Forms.Label()
        EmpIDLabel = New System.Windows.Forms.Label()
        TDateLabel = New System.Windows.Forms.Label()
        ReasonLabel = New System.Windows.Forms.Label()
        DetailsLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.TerminationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.EmployeesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TerminationIDLabel
        '
        TerminationIDLabel.AutoSize = True
        TerminationIDLabel.Location = New System.Drawing.Point(16, 51)
        TerminationIDLabel.Name = "TerminationIDLabel"
        TerminationIDLabel.Size = New System.Drawing.Size(79, 13)
        TerminationIDLabel.TabIndex = 0
        TerminationIDLabel.Text = "Termination ID:"
        TerminationIDLabel.Visible = False
        '
        'EmpIDLabel
        '
        EmpIDLabel.AutoSize = True
        EmpIDLabel.Location = New System.Drawing.Point(10, 16)
        EmpIDLabel.Name = "EmpIDLabel"
        EmpIDLabel.Size = New System.Drawing.Size(56, 13)
        EmpIDLabel.TabIndex = 2
        EmpIDLabel.Text = "Employee:"
        '
        'TDateLabel
        '
        TDateLabel.AutoSize = True
        TDateLabel.Location = New System.Drawing.Point(10, 44)
        TDateLabel.Name = "TDateLabel"
        TDateLabel.Size = New System.Drawing.Size(91, 13)
        TDateLabel.TabIndex = 4
        TDateLabel.Text = "Termination Date:"
        '
        'ReasonLabel
        '
        ReasonLabel.AutoSize = True
        ReasonLabel.Location = New System.Drawing.Point(10, 69)
        ReasonLabel.Name = "ReasonLabel"
        ReasonLabel.Size = New System.Drawing.Size(47, 13)
        ReasonLabel.TabIndex = 6
        ReasonLabel.Text = "Reason:"
        '
        'DetailsLabel
        '
        DetailsLabel.AutoSize = True
        DetailsLabel.Location = New System.Drawing.Point(10, 95)
        DetailsLabel.Name = "DetailsLabel"
        DetailsLabel.Size = New System.Drawing.Size(42, 13)
        DetailsLabel.TabIndex = 8
        DetailsLabel.Text = "Details:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(16, 90)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 10
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(19, 132)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 10
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.CancelBtn.Location = New System.Drawing.Point(11, 3)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 2
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(11, 11)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(EmpIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(TDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(ReasonLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ReasonTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(DetailsLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DetailsTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(434, 221)
        Me.SplitContainer1.SplitterDistance = 329
        Me.SplitContainer1.TabIndex = 11
        '
        'EmpEditBtn
        '
        Me.EmpEditBtn.Location = New System.Drawing.Point(278, 12)
        Me.EmpEditBtn.Name = "EmpEditBtn"
        Me.EmpEditBtn.Size = New System.Drawing.Size(23, 23)
        Me.EmpEditBtn.TabIndex = 11
        Me.EmpEditBtn.Text = "..."
        Me.EmpEditBtn.UseVisualStyleBackColor = True
        '
        'EmpIDComboBox
        '
        Me.EmpIDComboBox.FormattingEnabled = True
        Me.EmpIDComboBox.Location = New System.Drawing.Point(101, 13)
        Me.EmpIDComboBox.Name = "EmpIDComboBox"
        Me.EmpIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.EmpIDComboBox.TabIndex = 0
        '
        'TDateDateTimePicker
        '
        Me.TDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TerminationBindingSource, "TDate", True))
        Me.TDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.TDateDateTimePicker.Location = New System.Drawing.Point(101, 40)
        Me.TDateDateTimePicker.Name = "TDateDateTimePicker"
        Me.TDateDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.TDateDateTimePicker.TabIndex = 1
        '
        'TerminationBindingSource
        '
        Me.TerminationBindingSource.DataMember = "Termination"
        Me.TerminationBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ReasonTextBox
        '
        Me.ReasonTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TerminationBindingSource, "Reason", True))
        Me.ReasonTextBox.Location = New System.Drawing.Point(101, 66)
        Me.ReasonTextBox.Name = "ReasonTextBox"
        Me.ReasonTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ReasonTextBox.TabIndex = 2
        '
        'DetailsTextBox
        '
        Me.DetailsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TerminationBindingSource, "Details", True))
        Me.DetailsTextBox.Location = New System.Drawing.Point(101, 92)
        Me.DetailsTextBox.Name = "DetailsTextBox"
        Me.DetailsTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DetailsTextBox.TabIndex = 3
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
        Me.SplitContainer2.Panel1.Controls.Add(TerminationIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.TerminationIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(97, 217)
        Me.SplitContainer2.SplitterDistance = 182
        Me.SplitContainer2.TabIndex = 0
        '
        'TerminationIDTextBox
        '
        Me.TerminationIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TerminationBindingSource, "TerminationID", True))
        Me.TerminationIDTextBox.Location = New System.Drawing.Point(19, 67)
        Me.TerminationIDTextBox.Name = "TerminationIDTextBox"
        Me.TerminationIDTextBox.Size = New System.Drawing.Size(35, 20)
        Me.TerminationIDTextBox.TabIndex = 1
        Me.TerminationIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TerminationBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(19, 106)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(35, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 11
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'EmployeesBindingSource
        '
        Me.EmployeesBindingSource.DataMember = "Employee"
        Me.EmployeesBindingSource.DataSource = Me.MyDataset
        '
        'TerminationTableAdapter
        '
        Me.TerminationTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'TerminationDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(434, 221)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "TerminationDetail"
        Me.Text = " Termination Detail"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.TerminationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.EmployeesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents TerminationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TerminationTableAdapter As MainDataSetTableAdapters.TerminationTableAdapter
    Friend WithEvents TDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents ReasonTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DetailsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TerminationIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EmployeesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpEditBtn As System.Windows.Forms.Button
End Class
