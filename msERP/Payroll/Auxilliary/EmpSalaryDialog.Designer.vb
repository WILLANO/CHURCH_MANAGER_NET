<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpSalaryDialog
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
        Dim EmpSalIDLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim CategoryIDLabel As System.Windows.Forms.Label
        Dim ScaleIDLabel As System.Windows.Forms.Label
        Dim BasicSalaryLabel As System.Windows.Forms.Label
        Dim PayInLieuOfNoticeLabel As System.Windows.Forms.Label
        Dim SeverancePayLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpSalaryDialog))
        Me.ScaleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpSalaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmpScaleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CategoryIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpCategoryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmpSalIDTextBox = New System.Windows.Forms.TextBox()
        Me.BasicSalaryTextBox = New System.Windows.Forms.TextBox()
        Me.PayInLieuOfNoticeTextBox = New System.Windows.Forms.TextBox()
        Me.SeverancePayTextBox = New System.Windows.Forms.TextBox()
        Me.EmpHOSPBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpHOSPTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHOSPTableAdapter()
        Me.EmpScaleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpScaleTableAdapter()
        Me.EmpCategoryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpCategoryTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.EmpSalaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpSalaryTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        EmpSalIDLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        CategoryIDLabel = New System.Windows.Forms.Label()
        ScaleIDLabel = New System.Windows.Forms.Label()
        BasicSalaryLabel = New System.Windows.Forms.Label()
        PayInLieuOfNoticeLabel = New System.Windows.Forms.Label()
        SeverancePayLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpScaleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpCategoryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHOSPBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'EmpSalIDLabel
        '
        EmpSalIDLabel.AutoSize = True
        EmpSalIDLabel.Location = New System.Drawing.Point(11, 279)
        EmpSalIDLabel.Name = "EmpSalIDLabel"
        EmpSalIDLabel.Size = New System.Drawing.Size(63, 13)
        EmpSalIDLabel.TabIndex = 0
        EmpSalIDLabel.Text = "Emp Sal ID:"
        EmpSalIDLabel.Visible = False
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(11, 15)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee :"
        '
        'CategoryIDLabel
        '
        CategoryIDLabel.AutoSize = True
        CategoryIDLabel.Location = New System.Drawing.Point(11, 42)
        CategoryIDLabel.Name = "CategoryIDLabel"
        CategoryIDLabel.Size = New System.Drawing.Size(55, 13)
        CategoryIDLabel.TabIndex = 4
        CategoryIDLabel.Text = "Category :"
        '
        'ScaleIDLabel
        '
        ScaleIDLabel.AutoSize = True
        ScaleIDLabel.Location = New System.Drawing.Point(11, 69)
        ScaleIDLabel.Name = "ScaleIDLabel"
        ScaleIDLabel.Size = New System.Drawing.Size(40, 13)
        ScaleIDLabel.TabIndex = 6
        ScaleIDLabel.Text = "Scale :"
        '
        'BasicSalaryLabel
        '
        BasicSalaryLabel.AutoSize = True
        BasicSalaryLabel.Location = New System.Drawing.Point(11, 96)
        BasicSalaryLabel.Name = "BasicSalaryLabel"
        BasicSalaryLabel.Size = New System.Drawing.Size(68, 13)
        BasicSalaryLabel.TabIndex = 8
        BasicSalaryLabel.Text = "Basic Salary:"
        '
        'PayInLieuOfNoticeLabel
        '
        PayInLieuOfNoticeLabel.AutoSize = True
        PayInLieuOfNoticeLabel.Location = New System.Drawing.Point(11, 122)
        PayInLieuOfNoticeLabel.Name = "PayInLieuOfNoticeLabel"
        PayInLieuOfNoticeLabel.Size = New System.Drawing.Size(111, 13)
        PayInLieuOfNoticeLabel.TabIndex = 10
        PayInLieuOfNoticeLabel.Text = "Pay In Lieu Of Notice:"
        '
        'SeverancePayLabel
        '
        SeverancePayLabel.AutoSize = True
        SeverancePayLabel.Location = New System.Drawing.Point(11, 148)
        SeverancePayLabel.Name = "SeverancePayLabel"
        SeverancePayLabel.Size = New System.Drawing.Size(83, 13)
        SeverancePayLabel.TabIndex = 12
        SeverancePayLabel.Text = "Severance Pay:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(11, 254)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 14
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'ScaleIDComboBox
        '
        Me.ScaleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpSalaryBindingSource, "ScaleID", True))
        Me.ScaleIDComboBox.DataSource = Me.EmpScaleBindingSource
        Me.ScaleIDComboBox.DisplayMember = "Scale"
        Me.ScaleIDComboBox.FormattingEnabled = True
        Me.ScaleIDComboBox.Location = New System.Drawing.Point(129, 66)
        Me.ScaleIDComboBox.Name = "ScaleIDComboBox"
        Me.ScaleIDComboBox.Size = New System.Drawing.Size(250, 21)
        Me.ScaleIDComboBox.TabIndex = 2
        Me.ScaleIDComboBox.ValueMember = "EmpScaleID"
        '
        'EmpSalaryBindingSource
        '
        Me.EmpSalaryBindingSource.DataMember = "EmpSalary"
        Me.EmpSalaryBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmpScaleBindingSource
        '
        Me.EmpScaleBindingSource.DataMember = "EmpScale"
        Me.EmpScaleBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(11, 102)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 43
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(11, 282)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(11, 12)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CategoryIDComboBox
        '
        Me.CategoryIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpSalaryBindingSource, "CategoryID", True))
        Me.CategoryIDComboBox.DataSource = Me.EmpCategoryBindingSource
        Me.CategoryIDComboBox.DisplayMember = "Category"
        Me.CategoryIDComboBox.FormattingEnabled = True
        Me.CategoryIDComboBox.Location = New System.Drawing.Point(128, 39)
        Me.CategoryIDComboBox.Name = "CategoryIDComboBox"
        Me.CategoryIDComboBox.Size = New System.Drawing.Size(250, 21)
        Me.CategoryIDComboBox.TabIndex = 1
        Me.CategoryIDComboBox.ValueMember = "EmpCatID"
        '
        'EmpCategoryBindingSource
        '
        Me.EmpCategoryBindingSource.DataMember = "EmpCategory"
        Me.EmpCategoryBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpSalaryBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(128, 12)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(250, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpSalaryBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(128, 250)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(72, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 15
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'EmpSalIDTextBox
        '
        Me.EmpSalIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpSalaryBindingSource, "EmpSalID", True))
        Me.EmpSalIDTextBox.Location = New System.Drawing.Point(128, 276)
        Me.EmpSalIDTextBox.Name = "EmpSalIDTextBox"
        Me.EmpSalIDTextBox.Size = New System.Drawing.Size(72, 20)
        Me.EmpSalIDTextBox.TabIndex = 1
        Me.EmpSalIDTextBox.Visible = False
        '
        'BasicSalaryTextBox
        '
        Me.BasicSalaryTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpSalaryBindingSource, "BasicSalary", True))
        Me.BasicSalaryTextBox.Location = New System.Drawing.Point(128, 93)
        Me.BasicSalaryTextBox.Name = "BasicSalaryTextBox"
        Me.BasicSalaryTextBox.Size = New System.Drawing.Size(250, 20)
        Me.BasicSalaryTextBox.TabIndex = 3
        Me.BasicSalaryTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PayInLieuOfNoticeTextBox
        '
        Me.PayInLieuOfNoticeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpSalaryBindingSource, "PayInLieuOfNotice", True))
        Me.PayInLieuOfNoticeTextBox.Location = New System.Drawing.Point(128, 119)
        Me.PayInLieuOfNoticeTextBox.Name = "PayInLieuOfNoticeTextBox"
        Me.PayInLieuOfNoticeTextBox.Size = New System.Drawing.Size(250, 20)
        Me.PayInLieuOfNoticeTextBox.TabIndex = 4
        Me.PayInLieuOfNoticeTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SeverancePayTextBox
        '
        Me.SeverancePayTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpSalaryBindingSource, "SeverancePay", True))
        Me.SeverancePayTextBox.Location = New System.Drawing.Point(128, 145)
        Me.SeverancePayTextBox.Name = "SeverancePayTextBox"
        Me.SeverancePayTextBox.Size = New System.Drawing.Size(250, 20)
        Me.SeverancePayTextBox.TabIndex = 5
        Me.SeverancePayTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EmpHOSPBindingSource
        '
        Me.EmpHOSPBindingSource.DataMember = "EmpHOSP"
        Me.EmpHOSPBindingSource.DataSource = Me.MyDataSet
        '
        'EmpHOSPTableAdapter
        '
        Me.EmpHOSPTableAdapter.ClearBeforeFill = True
        '
        'EmpScaleTableAdapter
        '
        Me.EmpScaleTableAdapter.ClearBeforeFill = True
        '
        'EmpCategoryTableAdapter
        '
        Me.EmpCategoryTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'EmpSalaryTableAdapter
        '
        Me.EmpSalaryTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.ScaleIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CategoryIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmpSalIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SeverancePayTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmpSalIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(SeverancePayLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PayInLieuOfNoticeTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(CategoryIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(PayInLieuOfNoticeLabel)
        Me.SplitContainer2.Panel1.Controls.Add(ScaleIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.BasicSalaryTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(BasicSalaryLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(544, 319)
        Me.SplitContainer2.SplitterDistance = 440
        Me.SplitContainer2.TabIndex = 25
        '
        'EmpSalaryDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(544, 319)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpSalaryDialog"
        Me.Text = "Employee Salary Details"
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpScaleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpCategoryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHOSPBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ScaleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpSalaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpScaleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CategoryIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpCategoryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EmpSalIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BasicSalaryTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PayInLieuOfNoticeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SeverancePayTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpHOSPBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpHOSPTableAdapter As MainDataSetTableAdapters.EmpHOSPTableAdapter
    Friend WithEvents EmpScaleTableAdapter As MainDataSetTableAdapters.EmpScaleTableAdapter
    Friend WithEvents EmpCategoryTableAdapter As MainDataSetTableAdapters.EmpCategoryTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpSalaryTableAdapter As MainDataSetTableAdapters.EmpSalaryTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
