<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AssignmentsControlDetail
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
        Dim AssmentControlIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim EmpIDLabel As System.Windows.Forms.Label
        Dim AssmntIDLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AssignmentsControlDetail))
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AssmntIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AssmentEditBtn = New System.Windows.Forms.Button()
        Me.EmpEditBtn = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.AssmentControlIDTextBox = New System.Windows.Forms.TextBox()
        Me.AssignmentsControlBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AssignmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AssignmentsControlTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentsControlTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.AssignmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentsTableAdapter()
        AssmentControlIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        EmpIDLabel = New System.Windows.Forms.Label()
        AssmntIDLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.AssignmentsControlBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AssmentControlIDLabel
        '
        AssmentControlIDLabel.AutoSize = True
        AssmentControlIDLabel.Location = New System.Drawing.Point(-21, 84)
        AssmentControlIDLabel.Name = "AssmentControlIDLabel"
        AssmentControlIDLabel.Size = New System.Drawing.Size(100, 13)
        AssmentControlIDLabel.TabIndex = 0
        AssmentControlIDLabel.Text = "Assment Control ID:"
        AssmentControlIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(-2, 110)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 6
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'EmpIDLabel
        '
        EmpIDLabel.AutoSize = True
        EmpIDLabel.Location = New System.Drawing.Point(12, 14)
        EmpIDLabel.Name = "EmpIDLabel"
        EmpIDLabel.Size = New System.Drawing.Size(56, 13)
        EmpIDLabel.TabIndex = 28
        EmpIDLabel.Text = "Employee:"
        '
        'AssmntIDLabel
        '
        AssmntIDLabel.AutoSize = True
        AssmntIDLabel.Location = New System.Drawing.Point(12, 40)
        AssmntIDLabel.Name = "AssmntIDLabel"
        AssmntIDLabel.Size = New System.Drawing.Size(64, 13)
        AssmntIDLabel.TabIndex = 29
        AssmntIDLabel.Text = "Assignment:"
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(4, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveBtn
        '
        Me.SaveBtn.Location = New System.Drawing.Point(4, 6)
        Me.SaveBtn.Name = "SaveBtn"
        Me.SaveBtn.Size = New System.Drawing.Size(75, 23)
        Me.SaveBtn.TabIndex = 1
        Me.SaveBtn.Text = "Save"
        Me.SaveBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssmntIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssmentEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(EmpIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(AssmntIDLabel)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(427, 181)
        Me.SplitContainer1.SplitterDistance = 337
        Me.SplitContainer1.TabIndex = 1
        '
        'AssmntIDComboBox
        '
        Me.AssmntIDComboBox.FormattingEnabled = True
        Me.AssmntIDComboBox.Location = New System.Drawing.Point(98, 37)
        Me.AssmntIDComboBox.Name = "AssmntIDComboBox"
        Me.AssmntIDComboBox.Size = New System.Drawing.Size(181, 21)
        Me.AssmntIDComboBox.TabIndex = 35
        '
        'EmpIDComboBox
        '
        Me.EmpIDComboBox.FormattingEnabled = True
        Me.EmpIDComboBox.Location = New System.Drawing.Point(98, 11)
        Me.EmpIDComboBox.Name = "EmpIDComboBox"
        Me.EmpIDComboBox.Size = New System.Drawing.Size(181, 21)
        Me.EmpIDComboBox.TabIndex = 34
        '
        'AssmentEditBtn
        '
        Me.AssmentEditBtn.Location = New System.Drawing.Point(279, 36)
        Me.AssmentEditBtn.Name = "AssmentEditBtn"
        Me.AssmentEditBtn.Size = New System.Drawing.Size(23, 23)
        Me.AssmentEditBtn.TabIndex = 33
        Me.AssmentEditBtn.Text = "..."
        Me.AssmentEditBtn.UseVisualStyleBackColor = True
        '
        'EmpEditBtn
        '
        Me.EmpEditBtn.Location = New System.Drawing.Point(279, 10)
        Me.EmpEditBtn.Name = "EmpEditBtn"
        Me.EmpEditBtn.Size = New System.Drawing.Size(23, 23)
        Me.EmpEditBtn.TabIndex = 32
        Me.EmpEditBtn.Text = "..."
        Me.EmpEditBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(AssmentControlIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AssmentControlIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 177)
        Me.SplitContainer2.SplitterDistance = 140
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(3, 160)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 8
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'AssmentControlIDTextBox
        '
        Me.AssmentControlIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AssignmentsControlBindingSource, "AssmentControlID", True))
        Me.AssmentControlIDTextBox.Location = New System.Drawing.Point(30, 35)
        Me.AssmentControlIDTextBox.Name = "AssmentControlIDTextBox"
        Me.AssmentControlIDTextBox.Size = New System.Drawing.Size(29, 20)
        Me.AssmentControlIDTextBox.TabIndex = 1
        Me.AssmentControlIDTextBox.Visible = False
        '
        'AssignmentsControlBindingSource
        '
        Me.AssignmentsControlBindingSource.DataMember = "AssignmentsControl"
        Me.AssignmentsControlBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AssignmentsControlBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(30, 61)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(29, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 7
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'AssignmentsBindingSource
        '
        Me.AssignmentsBindingSource.DataMember = "Assignments"
        Me.AssignmentsBindingSource.DataSource = Me.MyDataset
        '
        'EmployeesBindingSource
        '
        Me.EmployeesBindingSource.DataMember = "Employee"
        Me.EmployeesBindingSource.DataSource = Me.MyDataset
        '
        'AssignmentsControlTableAdapter
        '
        Me.AssignmentsControlTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'AssignmentsTableAdapter
        '
        Me.AssignmentsTableAdapter.ClearBeforeFill = True
        '
        'AssignmentsControlDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(427, 181)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AssignmentsControlDetail"
        Me.Text = "Assignments Control Detail"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.AssignmentsControlBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents AssignmentsControlBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsControlTableAdapter As MainDataSetTableAdapters.AssignmentsControlTableAdapter
    Friend WithEvents AssmentControlIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents EmployeesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents AssignmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsTableAdapter As MainDataSetTableAdapters.AssignmentsTableAdapter
    Friend WithEvents AssmentEditBtn As System.Windows.Forms.Button
    Friend WithEvents EmpEditBtn As System.Windows.Forms.Button
    Friend WithEvents AssmntIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpIDComboBox As System.Windows.Forms.ComboBox
End Class
