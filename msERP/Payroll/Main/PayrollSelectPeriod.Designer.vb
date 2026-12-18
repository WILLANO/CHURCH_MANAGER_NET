<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PayrollSelectPeriod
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PayrollSelectPeriod))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MonthLabel = New System.Windows.Forms.Label()
        Me.YearComboBox = New System.Windows.Forms.ComboBox()
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.HRMDataSet = New ChurchManagement.MainDataSet()
        Me.MonthComboBox = New System.Windows.Forms.ComboBox()
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.OK_Button = New System.Windows.Forms.Button()
        Me.EmployeeComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeLabel = New System.Windows.Forms.Label()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HRMDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(2, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(29, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Year"
        '
        'MonthLabel
        '
        Me.MonthLabel.AutoSize = True
        Me.MonthLabel.Location = New System.Drawing.Point(171, 25)
        Me.MonthLabel.Name = "MonthLabel"
        Me.MonthLabel.Size = New System.Drawing.Size(37, 13)
        Me.MonthLabel.TabIndex = 1
        Me.MonthLabel.Text = "Month"
        '
        'YearComboBox
        '
        Me.YearComboBox.DataSource = Me.PayrollYearBindingSource
        Me.YearComboBox.DisplayMember = "PayrollYear"
        Me.YearComboBox.FormattingEnabled = True
        Me.YearComboBox.Location = New System.Drawing.Point(74, 22)
        Me.YearComboBox.Name = "YearComboBox"
        Me.YearComboBox.Size = New System.Drawing.Size(91, 21)
        Me.YearComboBox.TabIndex = 2
        Me.YearComboBox.ValueMember = "YearID"
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.HRMDataSet
        '
        'HRMDataSet
        '
        Me.HRMDataSet.DataSetName = "HRMDataSet"
        Me.HRMDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MonthComboBox
        '
        Me.MonthComboBox.DataSource = Me.PayrollMonthBindingSource
        Me.MonthComboBox.DisplayMember = "MonthShort"
        Me.MonthComboBox.FormattingEnabled = True
        Me.MonthComboBox.Location = New System.Drawing.Point(217, 22)
        Me.MonthComboBox.Name = "MonthComboBox"
        Me.MonthComboBox.Size = New System.Drawing.Size(92, 21)
        Me.MonthComboBox.TabIndex = 3
        Me.MonthComboBox.ValueMember = "MonthID"
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.HRMDataSet
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'Cancel_Button
        '
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.Location = New System.Drawing.Point(234, 80)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 5
        Me.Cancel_Button.Text = "&Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'OK_Button
        '
        Me.OK_Button.Location = New System.Drawing.Point(42, 80)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(75, 23)
        Me.OK_Button.TabIndex = 4
        Me.OK_Button.Text = "&OK"
        Me.OK_Button.UseVisualStyleBackColor = True
        '
        'EmployeeComboBox
        '
        Me.EmployeeComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeComboBox.DisplayMember = "Surname"
        Me.EmployeeComboBox.FormattingEnabled = True
        Me.EmployeeComboBox.Location = New System.Drawing.Point(74, 53)
        Me.EmployeeComboBox.Name = "EmployeeComboBox"
        Me.EmployeeComboBox.Size = New System.Drawing.Size(235, 21)
        Me.EmployeeComboBox.TabIndex = 6
        Me.EmployeeComboBox.ValueMember = "EmployeeID"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.HRMDataSet
        '
        'EmployeeLabel
        '
        Me.EmployeeLabel.AutoSize = True
        Me.EmployeeLabel.Location = New System.Drawing.Point(2, 56)
        Me.EmployeeLabel.Name = "EmployeeLabel"
        Me.EmployeeLabel.Size = New System.Drawing.Size(53, 13)
        Me.EmployeeLabel.TabIndex = 7
        Me.EmployeeLabel.Text = "Employee"
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'PayrollSelectPeriod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(340, 126)
        Me.Controls.Add(Me.EmployeeLabel)
        Me.Controls.Add(Me.EmployeeComboBox)
        Me.Controls.Add(Me.Cancel_Button)
        Me.Controls.Add(Me.OK_Button)
        Me.Controls.Add(Me.MonthComboBox)
        Me.Controls.Add(Me.YearComboBox)
        Me.Controls.Add(Me.MonthLabel)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "PayrollSelectPeriod"
        Me.Text = " Select Period"
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HRMDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents MonthLabel As System.Windows.Forms.Label
    Friend WithEvents YearComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MonthComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents HRMDataSet As MainDataSet
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents OK_Button As System.Windows.Forms.Button
    Friend WithEvents EmployeeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployeeLabel As System.Windows.Forms.Label
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
End Class
