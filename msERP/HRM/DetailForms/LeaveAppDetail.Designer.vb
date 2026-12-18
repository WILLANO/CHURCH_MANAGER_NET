<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LeaveAppDetail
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
        Dim LeaveAppIDLabel As System.Windows.Forms.Label
        Dim AppNoLabel As System.Windows.Forms.Label
        Dim EmpIDLabel As System.Windows.Forms.Label
        Dim LTypeIDLabel As System.Windows.Forms.Label
        Dim StartDateLabel As System.Windows.Forms.Label
        Dim EndDateLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LeaveAppDetail))
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AenddateLabel = New System.Windows.Forms.Label()
        Me.AstartdateLabel = New System.Windows.Forms.Label()
        Me.AEndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.LeaveAppBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.AStartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.LTypeEditBtn = New System.Windows.Forms.Button()
        Me.EmpEditBtn = New System.Windows.Forms.Button()
        Me.LTypeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AppNoTextBox = New System.Windows.Forms.TextBox()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.LeaveAppIDTextBox = New System.Windows.Forms.TextBox()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.LeaveTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveAppTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LeaveAppTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.LeaveTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LeaveTypesTableAdapter()
        LeaveAppIDLabel = New System.Windows.Forms.Label()
        AppNoLabel = New System.Windows.Forms.Label()
        EmpIDLabel = New System.Windows.Forms.Label()
        LTypeIDLabel = New System.Windows.Forms.Label()
        StartDateLabel = New System.Windows.Forms.Label()
        EndDateLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.LeaveAppBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.LeaveTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LeaveAppIDLabel
        '
        LeaveAppIDLabel.AutoSize = True
        LeaveAppIDLabel.Location = New System.Drawing.Point(4, 32)
        LeaveAppIDLabel.Name = "LeaveAppIDLabel"
        LeaveAppIDLabel.Size = New System.Drawing.Size(76, 13)
        LeaveAppIDLabel.TabIndex = 0
        LeaveAppIDLabel.Text = "Leave App ID:"
        LeaveAppIDLabel.Visible = False
        '
        'AppNoLabel
        '
        AppNoLabel.AutoSize = True
        AppNoLabel.Location = New System.Drawing.Point(12, 68)
        AppNoLabel.Name = "AppNoLabel"
        AppNoLabel.Size = New System.Drawing.Size(79, 13)
        AppNoLabel.TabIndex = 2
        AppNoLabel.Text = "Application No:"
        '
        'EmpIDLabel
        '
        EmpIDLabel.AutoSize = True
        EmpIDLabel.Location = New System.Drawing.Point(10, 15)
        EmpIDLabel.Name = "EmpIDLabel"
        EmpIDLabel.Size = New System.Drawing.Size(56, 13)
        EmpIDLabel.TabIndex = 4
        EmpIDLabel.Text = "Employee:"
        '
        'LTypeIDLabel
        '
        LTypeIDLabel.AutoSize = True
        LTypeIDLabel.Location = New System.Drawing.Point(10, 42)
        LTypeIDLabel.Name = "LTypeIDLabel"
        LTypeIDLabel.Size = New System.Drawing.Size(67, 13)
        LTypeIDLabel.TabIndex = 6
        LTypeIDLabel.Text = "Leave Type:"
        '
        'StartDateLabel
        '
        StartDateLabel.AutoSize = True
        StartDateLabel.Location = New System.Drawing.Point(10, 95)
        StartDateLabel.Name = "StartDateLabel"
        StartDateLabel.Size = New System.Drawing.Size(58, 13)
        StartDateLabel.TabIndex = 8
        StartDateLabel.Text = "Start Date:"
        '
        'EndDateLabel
        '
        EndDateLabel.AutoSize = True
        EndDateLabel.Location = New System.Drawing.Point(10, 121)
        EndDateLabel.Name = "EndDateLabel"
        EndDateLabel.Size = New System.Drawing.Size(55, 13)
        EndDateLabel.TabIndex = 10
        EndDateLabel.Text = "End Date:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(10, 146)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 12
        DescriptionLabel.Text = "Description:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(2, 165)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 14
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(5, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveBtn
        '
        Me.SaveBtn.Location = New System.Drawing.Point(5, 6)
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.AenddateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AstartdateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AEndDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AStartDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LTypeEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LTypeIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(AppNoLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AppNoTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(EmpIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(LTypeIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(StartDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(EndDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DescriptionTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(579, 345)
        Me.SplitContainer1.SplitterDistance = 489
        Me.SplitContainer1.TabIndex = 1
        '
        'AenddateLabel
        '
        Me.AenddateLabel.AutoSize = True
        Me.AenddateLabel.Location = New System.Drawing.Point(12, 206)
        Me.AenddateLabel.Name = "AenddateLabel"
        Me.AenddateLabel.Size = New System.Drawing.Size(97, 13)
        Me.AenddateLabel.TabIndex = 21
        Me.AenddateLabel.Text = "Awarded End Date"
        '
        'AstartdateLabel
        '
        Me.AstartdateLabel.AutoSize = True
        Me.AstartdateLabel.Location = New System.Drawing.Point(11, 177)
        Me.AstartdateLabel.Name = "AstartdateLabel"
        Me.AstartdateLabel.Size = New System.Drawing.Size(100, 13)
        Me.AstartdateLabel.TabIndex = 20
        Me.AstartdateLabel.Text = "Awarded Start Date"
        '
        'AEndDateDateTimePicker
        '
        Me.AEndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LeaveAppBindingSource, "AEndDate", True))
        Me.AEndDateDateTimePicker.Location = New System.Drawing.Point(126, 200)
        Me.AEndDateDateTimePicker.Name = "AEndDateDateTimePicker"
        Me.AEndDateDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.AEndDateDateTimePicker.TabIndex = 7
        '
        'LeaveAppBindingSource
        '
        Me.LeaveAppBindingSource.DataMember = "LeaveApp"
        Me.LeaveAppBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AStartDateDateTimePicker
        '
        Me.AStartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LeaveAppBindingSource, "AStartDate", True))
        Me.AStartDateDateTimePicker.Location = New System.Drawing.Point(124, 171)
        Me.AStartDateDateTimePicker.Name = "AStartDateDateTimePicker"
        Me.AStartDateDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.AStartDateDateTimePicker.TabIndex = 6
        '
        'LTypeEditBtn
        '
        Me.LTypeEditBtn.Location = New System.Drawing.Point(301, 37)
        Me.LTypeEditBtn.Name = "LTypeEditBtn"
        Me.LTypeEditBtn.Size = New System.Drawing.Size(23, 23)
        Me.LTypeEditBtn.TabIndex = 17
        Me.LTypeEditBtn.Text = "..."
        Me.LTypeEditBtn.UseVisualStyleBackColor = True
        '
        'EmpEditBtn
        '
        Me.EmpEditBtn.Location = New System.Drawing.Point(301, 10)
        Me.EmpEditBtn.Name = "EmpEditBtn"
        Me.EmpEditBtn.Size = New System.Drawing.Size(23, 23)
        Me.EmpEditBtn.TabIndex = 16
        Me.EmpEditBtn.Text = "..."
        Me.EmpEditBtn.UseVisualStyleBackColor = True
        '
        'LTypeIDComboBox
        '
        Me.LTypeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.LeaveAppBindingSource, "LTypeID", True))
        Me.LTypeIDComboBox.FormattingEnabled = True
        Me.LTypeIDComboBox.Location = New System.Drawing.Point(124, 39)
        Me.LTypeIDComboBox.Name = "LTypeIDComboBox"
        Me.LTypeIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.LTypeIDComboBox.TabIndex = 1
        '
        'EmpIDComboBox
        '
        Me.EmpIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.LeaveAppBindingSource, "EmpID", True))
        Me.EmpIDComboBox.FormattingEnabled = True
        Me.EmpIDComboBox.Location = New System.Drawing.Point(124, 12)
        Me.EmpIDComboBox.Name = "EmpIDComboBox"
        Me.EmpIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.EmpIDComboBox.TabIndex = 0
        '
        'AppNoTextBox
        '
        Me.AppNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LeaveAppBindingSource, "AppNo", True))
        Me.AppNoTextBox.Location = New System.Drawing.Point(124, 65)
        Me.AppNoTextBox.Name = "AppNoTextBox"
        Me.AppNoTextBox.Size = New System.Drawing.Size(200, 20)
        Me.AppNoTextBox.TabIndex = 2
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LeaveAppBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(124, 91)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.StartDateDateTimePicker.TabIndex = 3
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LeaveAppBindingSource, "EndDate", True))
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(124, 117)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.EndDateDateTimePicker.TabIndex = 4
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LeaveAppBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(124, 143)
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DescriptionTextBox.TabIndex = 5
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.LeaveAppIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(LeaveAppIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 341)
        Me.SplitContainer2.SplitterDistance = 304
        Me.SplitContainer2.TabIndex = 0
        '
        'LeaveAppIDTextBox
        '
        Me.LeaveAppIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LeaveAppBindingSource, "LeaveAppID", True))
        Me.LeaveAppIDTextBox.Location = New System.Drawing.Point(30, 80)
        Me.LeaveAppIDTextBox.Name = "LeaveAppIDTextBox"
        Me.LeaveAppIDTextBox.Size = New System.Drawing.Size(26, 20)
        Me.LeaveAppIDTextBox.TabIndex = 1
        Me.LeaveAppIDTextBox.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(19, 57)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 20
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LeaveAppBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(30, 106)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(26, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 15
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'LeaveTypesBindingSource
        '
        Me.LeaveTypesBindingSource.DataMember = "LeaveTypes"
        Me.LeaveTypesBindingSource.DataSource = Me.MyDataset
        '
        'EmployeesBindingSource
        '
        Me.EmployeesBindingSource.DataMember = "Employee"
        Me.EmployeesBindingSource.DataSource = Me.MyDataset
        '
        'LeaveAppTableAdapter
        '
        Me.LeaveAppTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'LeaveTypesTableAdapter
        '
        Me.LeaveTypesTableAdapter.ClearBeforeFill = True
        '
        'LeaveAppDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(579, 345)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "LeaveAppDetail"
        Me.Text = "Leave Application Detail"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.LeaveAppBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.LeaveTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents MyDataset As MainDataset
    Friend WithEvents LeaveAppBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveAppTableAdapter As MainDatasetTableAdapters.LeaveAppTableAdapter
    Friend WithEvents AppNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LeaveAppIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents LTypeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployeesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDatasetTableAdapters.EmployeeTableAdapter
    Friend WithEvents LeaveTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveTypesTableAdapter As MainDatasetTableAdapters.LeaveTypesTableAdapter
    Friend WithEvents LTypeEditBtn As System.Windows.Forms.Button
    Friend WithEvents EmpEditBtn As System.Windows.Forms.Button
    Friend WithEvents AEndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AStartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AenddateLabel As System.Windows.Forms.Label
    Friend WithEvents AstartdateLabel As System.Windows.Forms.Label
End Class
