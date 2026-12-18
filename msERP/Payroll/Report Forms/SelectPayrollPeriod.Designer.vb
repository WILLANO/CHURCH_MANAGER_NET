<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SelectPayrollPeriod
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SelectPayrollPeriod))
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.OK_Button = New System.Windows.Forms.Button()
        Me.MonthComboBox = New System.Windows.Forms.ComboBox()
        Me.YearComboBox = New System.Windows.Forms.ComboBox()
        Me.MonthLabel = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MyDataSet = New MainDataSet()
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearTableAdapter = New MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollMonthTableAdapter = New MainDataSetTableAdapters.PayrollMonthTableAdapter()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Cancel_Button
        '
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.Location = New System.Drawing.Point(205, 45)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 13
        Me.Cancel_Button.Text = "&Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'OK_Button
        '
        Me.OK_Button.Location = New System.Drawing.Point(13, 45)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(75, 23)
        Me.OK_Button.TabIndex = 12
        Me.OK_Button.Text = "&OK"
        Me.OK_Button.UseVisualStyleBackColor = True
        '
        'MonthComboBox
        '
        Me.MonthComboBox.DisplayMember = "MonthShort"
        Me.MonthComboBox.FormattingEnabled = True
        Me.MonthComboBox.Location = New System.Drawing.Point(191, 10)
        Me.MonthComboBox.Name = "MonthComboBox"
        Me.MonthComboBox.Size = New System.Drawing.Size(92, 21)
        Me.MonthComboBox.TabIndex = 11
        Me.MonthComboBox.ValueMember = "MonthID"
        '
        'YearComboBox
        '
        Me.YearComboBox.FormattingEnabled = True
        Me.YearComboBox.Location = New System.Drawing.Point(48, 10)
        Me.YearComboBox.Name = "YearComboBox"
        Me.YearComboBox.Size = New System.Drawing.Size(91, 21)
        Me.YearComboBox.TabIndex = 10
        '
        'MonthLabel
        '
        Me.MonthLabel.AutoSize = True
        Me.MonthLabel.Location = New System.Drawing.Point(145, 13)
        Me.MonthLabel.Name = "MonthLabel"
        Me.MonthLabel.Size = New System.Drawing.Size(37, 13)
        Me.MonthLabel.TabIndex = 9
        Me.MonthLabel.Text = "Month"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(15, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(29, 13)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Year"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'SelectPayrollPeriod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(289, 82)
        Me.Controls.Add(Me.Cancel_Button)
        Me.Controls.Add(Me.OK_Button)
        Me.Controls.Add(Me.MonthComboBox)
        Me.Controls.Add(Me.YearComboBox)
        Me.Controls.Add(Me.MonthLabel)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(305, 120)
        Me.MinimumSize = New System.Drawing.Size(305, 120)
        Me.Name = "SelectPayrollPeriod"
        Me.Text = " Select Payroll Period"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents OK_Button As System.Windows.Forms.Button
    Friend WithEvents MonthComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents YearComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MonthLabel As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
End Class
