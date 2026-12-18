<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VacancyDetail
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
        Dim VacancyIDLabel As System.Windows.Forms.Label
        Dim PositionLabel As System.Windows.Forms.Label
        Dim VacancyNoLabel As System.Windows.Forms.Label
        Dim DeptIDLabel As System.Windows.Forms.Label
        Dim BranchIDLabel As System.Windows.Forms.Label
        Dim PaxLabel As System.Windows.Forms.Label
        Dim AppStartDateLabel As System.Windows.Forms.Label
        Dim AppEndDateLabel As System.Windows.Forms.Label
        Dim InterviewsDateLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VacancyDetail))
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.VacancyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VacancyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.VacancyTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.VacancyIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.BranchEditBtn = New System.Windows.Forms.Button()
        Me.DeptEditBtn = New System.Windows.Forms.Button()
        Me.PositionTextBox = New System.Windows.Forms.TextBox()
        Me.VacancyNoTextBox = New System.Windows.Forms.TextBox()
        Me.DeptIDComboBox = New System.Windows.Forms.ComboBox()
        Me.BranchIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PaxTextBox = New System.Windows.Forms.TextBox()
        Me.AppStartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AppEndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.InterviewsDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.BranchesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BranchesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter()
        Me.DepartmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DepartmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        VacancyIDLabel = New System.Windows.Forms.Label()
        PositionLabel = New System.Windows.Forms.Label()
        VacancyNoLabel = New System.Windows.Forms.Label()
        DeptIDLabel = New System.Windows.Forms.Label()
        BranchIDLabel = New System.Windows.Forms.Label()
        PaxLabel = New System.Windows.Forms.Label()
        AppStartDateLabel = New System.Windows.Forms.Label()
        AppEndDateLabel = New System.Windows.Forms.Label()
        InterviewsDateLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VacancyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'VacancyIDLabel
        '
        VacancyIDLabel.AutoSize = True
        VacancyIDLabel.Location = New System.Drawing.Point(8, 41)
        VacancyIDLabel.Name = "VacancyIDLabel"
        VacancyIDLabel.Size = New System.Drawing.Size(66, 13)
        VacancyIDLabel.TabIndex = 45
        VacancyIDLabel.Text = "Vacancy ID:"
        VacancyIDLabel.Visible = False
        '
        'PositionLabel
        '
        PositionLabel.AutoSize = True
        PositionLabel.Location = New System.Drawing.Point(12, 16)
        PositionLabel.Name = "PositionLabel"
        PositionLabel.Size = New System.Drawing.Size(47, 13)
        PositionLabel.TabIndex = 47
        PositionLabel.Text = "Position:"
        '
        'VacancyNoLabel
        '
        VacancyNoLabel.AutoSize = True
        VacancyNoLabel.Location = New System.Drawing.Point(12, 42)
        VacancyNoLabel.Name = "VacancyNoLabel"
        VacancyNoLabel.Size = New System.Drawing.Size(69, 13)
        VacancyNoLabel.TabIndex = 49
        VacancyNoLabel.Text = "Vacancy No:"
        '
        'DeptIDLabel
        '
        DeptIDLabel.AutoSize = True
        DeptIDLabel.Location = New System.Drawing.Point(12, 68)
        DeptIDLabel.Name = "DeptIDLabel"
        DeptIDLabel.Size = New System.Drawing.Size(65, 13)
        DeptIDLabel.TabIndex = 51
        DeptIDLabel.Text = "Department:"
        '
        'BranchIDLabel
        '
        BranchIDLabel.AutoSize = True
        BranchIDLabel.Location = New System.Drawing.Point(12, 95)
        BranchIDLabel.Name = "BranchIDLabel"
        BranchIDLabel.Size = New System.Drawing.Size(44, 13)
        BranchIDLabel.TabIndex = 53
        BranchIDLabel.Text = "Branch:"
        '
        'PaxLabel
        '
        PaxLabel.AutoSize = True
        PaxLabel.Location = New System.Drawing.Point(12, 122)
        PaxLabel.Name = "PaxLabel"
        PaxLabel.Size = New System.Drawing.Size(28, 13)
        PaxLabel.TabIndex = 55
        PaxLabel.Text = "Pax:"
        '
        'AppStartDateLabel
        '
        AppStartDateLabel.AutoSize = True
        AppStartDateLabel.Location = New System.Drawing.Point(12, 149)
        AppStartDateLabel.Name = "AppStartDateLabel"
        AppStartDateLabel.Size = New System.Drawing.Size(80, 13)
        AppStartDateLabel.TabIndex = 57
        AppStartDateLabel.Text = "App Start Date:"
        '
        'AppEndDateLabel
        '
        AppEndDateLabel.AutoSize = True
        AppEndDateLabel.Location = New System.Drawing.Point(12, 175)
        AppEndDateLabel.Name = "AppEndDateLabel"
        AppEndDateLabel.Size = New System.Drawing.Size(77, 13)
        AppEndDateLabel.TabIndex = 59
        AppEndDateLabel.Text = "App End Date:"
        '
        'InterviewsDateLabel
        '
        InterviewsDateLabel.AutoSize = True
        InterviewsDateLabel.Location = New System.Drawing.Point(12, 201)
        InterviewsDateLabel.Name = "InterviewsDateLabel"
        InterviewsDateLabel.Size = New System.Drawing.Size(84, 13)
        InterviewsDateLabel.TabIndex = 61
        InterviewsDateLabel.Text = "Interviews Date:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(12, 226)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 63
        DescriptionLabel.Text = "Description:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(4, 125)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 65
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'VacancyBindingSource
        '
        Me.VacancyBindingSource.DataMember = "Vacancy"
        Me.VacancyBindingSource.DataSource = Me.MyDataset
        '
        'VacancyTableAdapter
        '
        Me.VacancyTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.AutoScroll = True
        Me.SplitContainer2.Panel1.Controls.Add(VacancyIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.VacancyIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 332)
        Me.SplitContainer2.SplitterDistance = 295
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(11, 149)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 8
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'VacancyIDTextBox
        '
        Me.VacancyIDTextBox.Location = New System.Drawing.Point(24, 67)
        Me.VacancyIDTextBox.Name = "VacancyIDTextBox"
        Me.VacancyIDTextBox.Size = New System.Drawing.Size(29, 20)
        Me.VacancyIDTextBox.TabIndex = 46
        Me.VacancyIDTextBox.Visible = False
        '
        'SaveBtn
        '
        Me.SaveBtn.Location = New System.Drawing.Point(4, 5)
        Me.SaveBtn.Name = "SaveBtn"
        Me.SaveBtn.Size = New System.Drawing.Size(75, 23)
        Me.SaveBtn.TabIndex = 1
        Me.SaveBtn.Text = "Save"
        Me.SaveBtn.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(24, 93)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(29, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 66
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(4, 6)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.BranchEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DeptEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(PositionLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PositionTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(VacancyNoLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.VacancyNoTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(DeptIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DeptIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(BranchIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BranchIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(PaxLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PaxTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(AppStartDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AppStartDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(AppEndDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AppEndDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(InterviewsDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.InterviewsDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DescriptionTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(455, 336)
        Me.SplitContainer1.SplitterDistance = 365
        Me.SplitContainer1.TabIndex = 1
        '
        'BranchEditBtn
        '
        Me.BranchEditBtn.Location = New System.Drawing.Point(320, 91)
        Me.BranchEditBtn.Name = "BranchEditBtn"
        Me.BranchEditBtn.Size = New System.Drawing.Size(23, 21)
        Me.BranchEditBtn.TabIndex = 66
        Me.BranchEditBtn.Text = "..."
        Me.BranchEditBtn.UseVisualStyleBackColor = True
        '
        'DeptEditBtn
        '
        Me.DeptEditBtn.Location = New System.Drawing.Point(320, 64)
        Me.DeptEditBtn.Name = "DeptEditBtn"
        Me.DeptEditBtn.Size = New System.Drawing.Size(23, 21)
        Me.DeptEditBtn.TabIndex = 65
        Me.DeptEditBtn.Text = "..."
        Me.DeptEditBtn.UseVisualStyleBackColor = True
        '
        'PositionTextBox
        '
        Me.PositionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.VacancyBindingSource, "Position", True))
        Me.PositionTextBox.Location = New System.Drawing.Point(102, 13)
        Me.PositionTextBox.MaxLength = 250
        Me.PositionTextBox.Name = "PositionTextBox"
        Me.PositionTextBox.Size = New System.Drawing.Size(241, 20)
        Me.PositionTextBox.TabIndex = 0
        '
        'VacancyNoTextBox
        '
        Me.VacancyNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.VacancyBindingSource, "VacancyNo", True))
        Me.VacancyNoTextBox.Location = New System.Drawing.Point(102, 39)
        Me.VacancyNoTextBox.MaxLength = 250
        Me.VacancyNoTextBox.Name = "VacancyNoTextBox"
        Me.VacancyNoTextBox.Size = New System.Drawing.Size(241, 20)
        Me.VacancyNoTextBox.TabIndex = 1
        '
        'DeptIDComboBox
        '
        Me.DeptIDComboBox.FormattingEnabled = True
        Me.DeptIDComboBox.Location = New System.Drawing.Point(102, 65)
        Me.DeptIDComboBox.Name = "DeptIDComboBox"
        Me.DeptIDComboBox.Size = New System.Drawing.Size(216, 21)
        Me.DeptIDComboBox.TabIndex = 2
        '
        'BranchIDComboBox
        '
        Me.BranchIDComboBox.FormattingEnabled = True
        Me.BranchIDComboBox.Location = New System.Drawing.Point(102, 92)
        Me.BranchIDComboBox.Name = "BranchIDComboBox"
        Me.BranchIDComboBox.Size = New System.Drawing.Size(216, 21)
        Me.BranchIDComboBox.TabIndex = 3
        '
        'PaxTextBox
        '
        Me.PaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.VacancyBindingSource, "Pax", True))
        Me.PaxTextBox.Location = New System.Drawing.Point(102, 119)
        Me.PaxTextBox.MaxLength = 250
        Me.PaxTextBox.Name = "PaxTextBox"
        Me.PaxTextBox.Size = New System.Drawing.Size(241, 20)
        Me.PaxTextBox.TabIndex = 4
        '
        'AppStartDateDateTimePicker
        '
        Me.AppStartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.VacancyBindingSource, "AppStartDate", True))
        Me.AppStartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.AppStartDateDateTimePicker.Location = New System.Drawing.Point(102, 145)
        Me.AppStartDateDateTimePicker.Name = "AppStartDateDateTimePicker"
        Me.AppStartDateDateTimePicker.Size = New System.Drawing.Size(241, 20)
        Me.AppStartDateDateTimePicker.TabIndex = 5
        '
        'AppEndDateDateTimePicker
        '
        Me.AppEndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.VacancyBindingSource, "AppEndDate", True))
        Me.AppEndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.AppEndDateDateTimePicker.Location = New System.Drawing.Point(102, 171)
        Me.AppEndDateDateTimePicker.Name = "AppEndDateDateTimePicker"
        Me.AppEndDateDateTimePicker.Size = New System.Drawing.Size(241, 20)
        Me.AppEndDateDateTimePicker.TabIndex = 6
        '
        'InterviewsDateDateTimePicker
        '
        Me.InterviewsDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.VacancyBindingSource, "InterviewsDate", True))
        Me.InterviewsDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.InterviewsDateDateTimePicker.Location = New System.Drawing.Point(102, 197)
        Me.InterviewsDateDateTimePicker.Name = "InterviewsDateDateTimePicker"
        Me.InterviewsDateDateTimePicker.Size = New System.Drawing.Size(241, 20)
        Me.InterviewsDateDateTimePicker.TabIndex = 7
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.VacancyBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(102, 223)
        Me.DescriptionTextBox.MaxLength = 250
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(241, 63)
        Me.DescriptionTextBox.TabIndex = 8
        '
        'BranchesBindingSource
        '
        Me.BranchesBindingSource.DataMember = "Branches"
        Me.BranchesBindingSource.DataSource = Me.MyDataset
        '
        'BranchesTableAdapter
        '
        Me.BranchesTableAdapter.ClearBeforeFill = True
        '
        'DepartmentsBindingSource
        '
        Me.DepartmentsBindingSource.DataMember = "Department"
        Me.DepartmentsBindingSource.DataSource = Me.MyDataset
        '
        'DepartmentsTableAdapter
        '
        Me.DepartmentsTableAdapter.ClearBeforeFill = True
        '
        'VacancyDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(455, 336)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "VacancyDetail"
        Me.Text = "Vacancy Detail"
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VacancyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents VacancyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents VacancyTableAdapter As MainDataSetTableAdapters.VacancyTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents VacancyIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents PositionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents VacancyNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DeptIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents BranchIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AppStartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AppEndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents InterviewsDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BranchesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BranchesTableAdapter As MainDataSetTableAdapters.BranchesTableAdapter
    Friend WithEvents DepartmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentsTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents BranchEditBtn As System.Windows.Forms.Button
    Friend WithEvents DeptEditBtn As System.Windows.Forms.Button
End Class
