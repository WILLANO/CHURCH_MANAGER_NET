<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AnnDetailsDialog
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
        Dim AnnDetailIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim AnnDateLabel As System.Windows.Forms.Label
        Dim AppliedLabel As System.Windows.Forms.Label
        Dim YearIDLabel As System.Windows.Forms.Label
        Dim MonthIDLabel As System.Windows.Forms.Label
        Dim AnnIDLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnnDetailsDialog))
        Me.AnnDetailIDTextBox = New System.Windows.Forms.TextBox()
        Me.AnnDetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmpIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.AnnDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AppliedCheckBox = New System.Windows.Forms.CheckBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.YearIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AnnIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AnnDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AnniversaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MonthIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AnnDetailsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnnDetailsTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.AnniversaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnniversaryTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        AnnDetailIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        AnnDateLabel = New System.Windows.Forms.Label()
        AppliedLabel = New System.Windows.Forms.Label()
        YearIDLabel = New System.Windows.Forms.Label()
        MonthIDLabel = New System.Windows.Forms.Label()
        AnnIDLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        CType(Me.AnnDetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'AnnDetailIDLabel
        '
        AnnDetailIDLabel.AutoSize = True
        AnnDetailIDLabel.Location = New System.Drawing.Point(11, 47)
        AnnDetailIDLabel.Name = "AnnDetailIDLabel"
        AnnDetailIDLabel.Size = New System.Drawing.Size(73, 13)
        AnnDetailIDLabel.TabIndex = 0
        AnnDetailIDLabel.Text = "Ann Detail ID:"
        AnnDetailIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(11, 101)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(66, 13)
        LastUpdatedLabel.TabIndex = 16
        LastUpdatedLabel.Text = "Date Stamp:"
        LastUpdatedLabel.Visible = False
        '
        'AnnDateLabel
        '
        AnnDateLabel.AutoSize = True
        AnnDateLabel.Location = New System.Drawing.Point(10, 98)
        AnnDateLabel.Name = "AnnDateLabel"
        AnnDateLabel.Size = New System.Drawing.Size(55, 13)
        AnnDateLabel.TabIndex = 8
        AnnDateLabel.Text = "Ann Date:"
        '
        'AppliedLabel
        '
        AppliedLabel.AutoSize = True
        AppliedLabel.Location = New System.Drawing.Point(10, 125)
        AppliedLabel.Name = "AppliedLabel"
        AppliedLabel.Size = New System.Drawing.Size(45, 13)
        AppliedLabel.TabIndex = 10
        AppliedLabel.Text = "Applied:"
        '
        'YearIDLabel
        '
        YearIDLabel.AutoSize = True
        YearIDLabel.Location = New System.Drawing.Point(10, 153)
        YearIDLabel.Name = "YearIDLabel"
        YearIDLabel.Size = New System.Drawing.Size(35, 13)
        YearIDLabel.TabIndex = 12
        YearIDLabel.Text = "Year :"
        '
        'MonthIDLabel
        '
        MonthIDLabel.AutoSize = True
        MonthIDLabel.Location = New System.Drawing.Point(10, 180)
        MonthIDLabel.Name = "MonthIDLabel"
        MonthIDLabel.Size = New System.Drawing.Size(43, 13)
        MonthIDLabel.TabIndex = 14
        MonthIDLabel.Text = "Month :"
        '
        'AnnIDLabel
        '
        AnnIDLabel.AutoSize = True
        AnnIDLabel.Location = New System.Drawing.Point(10, 17)
        AnnIDLabel.Name = "AnnIDLabel"
        AnnIDLabel.Size = New System.Drawing.Size(65, 13)
        AnnIDLabel.TabIndex = 2
        AnnIDLabel.Text = "Anniversary:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(10, 44)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 4
        EmployeeIDLabel.Text = "Employee :"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(10, 71)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 6
        DescriptionLabel.Text = "Description:"
        '
        'AnnDetailIDTextBox
        '
        Me.AnnDetailIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AnnDetBindingSource, "AnnDetailID", True))
        Me.AnnDetailIDTextBox.Location = New System.Drawing.Point(11, 73)
        Me.AnnDetailIDTextBox.Name = "AnnDetailIDTextBox"
        Me.AnnDetailIDTextBox.Size = New System.Drawing.Size(58, 20)
        Me.AnnDetailIDTextBox.TabIndex = 1
        Me.AnnDetailIDTextBox.Visible = False
        '
        'AnnDetBindingSource
        '
        Me.AnnDetBindingSource.DataMember = "AnnDetails"
        Me.AnnDetBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmpIDComboBox
        '
        Me.EmpIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AnnDetBindingSource, "EmployeeID", True))
        Me.EmpIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmpIDComboBox.DisplayMember = "Surname"
        Me.EmpIDComboBox.FormattingEnabled = True
        Me.EmpIDComboBox.Location = New System.Drawing.Point(81, 41)
        Me.EmpIDComboBox.Name = "EmpIDComboBox"
        Me.EmpIDComboBox.Size = New System.Drawing.Size(315, 21)
        Me.EmpIDComboBox.TabIndex = 1
        Me.EmpIDComboBox.ValueMember = "EmployeeID"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AnnDetBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(81, 68)
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(315, 20)
        Me.DescriptionTextBox.TabIndex = 2
        '
        'AnnDateDateTimePicker
        '
        Me.AnnDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AnnDetBindingSource, "AnnDate", True))
        Me.AnnDateDateTimePicker.Location = New System.Drawing.Point(81, 94)
        Me.AnnDateDateTimePicker.Name = "AnnDateDateTimePicker"
        Me.AnnDateDateTimePicker.Size = New System.Drawing.Size(315, 20)
        Me.AnnDateDateTimePicker.TabIndex = 3
        '
        'AppliedCheckBox
        '
        Me.AppliedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.AnnDetBindingSource, "Applied", True))
        Me.AppliedCheckBox.Location = New System.Drawing.Point(81, 120)
        Me.AppliedCheckBox.Name = "AppliedCheckBox"
        Me.AppliedCheckBox.Size = New System.Drawing.Size(20, 24)
        Me.AppliedCheckBox.TabIndex = 4
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(11, 7)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CloseButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CloseButton.Location = New System.Drawing.Point(11, 241)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 23)
        Me.CloseButton.TabIndex = 1
        Me.CloseButton.Text = "Cancel"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AnnDetBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(11, 125)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(70, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 17
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'YearIDComboBox
        '
        Me.YearIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AnnDetBindingSource, "YearID", True))
        Me.YearIDComboBox.DataSource = Me.PayrollYearBindingSource
        Me.YearIDComboBox.DisplayMember = "PayrollYear"
        Me.YearIDComboBox.FormattingEnabled = True
        Me.YearIDComboBox.Location = New System.Drawing.Point(81, 150)
        Me.YearIDComboBox.Name = "YearIDComboBox"
        Me.YearIDComboBox.Size = New System.Drawing.Size(315, 21)
        Me.YearIDComboBox.TabIndex = 5
        Me.YearIDComboBox.ValueMember = "YearID"
        '
        'AnnIDComboBox
        '
        Me.AnnIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AnnDetailsBindingSource, "AnnID", True))
        Me.AnnIDComboBox.DataSource = Me.AnniversaryBindingSource
        Me.AnnIDComboBox.DisplayMember = "Anniversary"
        Me.AnnIDComboBox.FormattingEnabled = True
        Me.AnnIDComboBox.Location = New System.Drawing.Point(81, 14)
        Me.AnnIDComboBox.Name = "AnnIDComboBox"
        Me.AnnIDComboBox.Size = New System.Drawing.Size(315, 21)
        Me.AnnIDComboBox.TabIndex = 15
        Me.AnnIDComboBox.ValueMember = "AnnID"
        '
        'AnnDetailsBindingSource
        '
        Me.AnnDetailsBindingSource.DataMember = "AnnDetails"
        Me.AnnDetailsBindingSource.DataSource = Me.MyDataSet
        '
        'AnniversaryBindingSource
        '
        Me.AnniversaryBindingSource.DataMember = "Anniversary"
        Me.AnniversaryBindingSource.DataSource = Me.MyDataSet
        '
        'MonthIDComboBox
        '
        Me.MonthIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AnnDetBindingSource, "MonthID", True))
        Me.MonthIDComboBox.DataSource = Me.PayrollMonthBindingSource
        Me.MonthIDComboBox.DisplayMember = "MonthFull"
        Me.MonthIDComboBox.FormattingEnabled = True
        Me.MonthIDComboBox.Location = New System.Drawing.Point(81, 177)
        Me.MonthIDComboBox.Name = "MonthIDComboBox"
        Me.MonthIDComboBox.Size = New System.Drawing.Size(315, 21)
        Me.MonthIDComboBox.TabIndex = 6
        Me.MonthIDComboBox.ValueMember = "MonthID"
        '
        'AnnDetailsTableAdapter
        '
        Me.AnnDetailsTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'AnniversaryTableAdapter
        '
        Me.AnniversaryTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.AnnIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.MonthIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(MonthIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.YearIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(YearIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmpIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AppliedCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(AnnIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(AppliedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AnnDateDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer2.Panel1.Controls.Add(AnnDateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DescriptionTextBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloseButton)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.AnnDetailIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(AnnDetailIDLabel)
        Me.SplitContainer2.Size = New System.Drawing.Size(529, 277)
        Me.SplitContainer2.SplitterDistance = 425
        Me.SplitContainer2.TabIndex = 25
        '
        'AnnDetailsDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(529, 277)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(545, 315)
        Me.MinimumSize = New System.Drawing.Size(545, 315)
        Me.Name = "AnnDetailsDialog"
        Me.Text = "Anniversary Details"
        CType(Me.AnnDetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents AnnDetailIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AnnDetBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AnnDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AppliedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents YearIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MonthIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents AnnDetailsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AnnDetailsTableAdapter As MainDataSetTableAdapters.AnnDetailsTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents AnniversaryTableAdapter As MainDataSetTableAdapters.AnniversaryTableAdapter
    Friend WithEvents AnnIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents AnniversaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
