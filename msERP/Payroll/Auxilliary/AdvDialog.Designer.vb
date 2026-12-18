<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdvDialog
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
        Dim BalanceLabel As System.Windows.Forms.Label
        Dim DateRecoveredLabel As System.Windows.Forms.Label
        Dim AmtRecoveredLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim AmountLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim DateTakenLabel As System.Windows.Forms.Label
        Dim AdvIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AdvDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.AdvancesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AdvancesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AdvancesTableAdapter()
        Me.BalanceTextBox = New System.Windows.Forms.TextBox()
        Me.DateRecoveredDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AmtRecoveredTextBox = New System.Windows.Forms.TextBox()
        Me.employeeComboBox = New System.Windows.Forms.ComboBox()
        Me.AmountTextBox = New System.Windows.Forms.TextBox()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.DateTakenDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.AdvIDTextBox = New System.Windows.Forms.TextBox()
        Me.Save_Button = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        BalanceLabel = New System.Windows.Forms.Label()
        DateRecoveredLabel = New System.Windows.Forms.Label()
        AmtRecoveredLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        AmountLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        DateTakenLabel = New System.Windows.Forms.Label()
        AdvIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AdvancesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'BalanceLabel
        '
        BalanceLabel.AutoSize = True
        BalanceLabel.Location = New System.Drawing.Point(8, 158)
        BalanceLabel.Name = "BalanceLabel"
        BalanceLabel.Size = New System.Drawing.Size(49, 13)
        BalanceLabel.TabIndex = 19
        BalanceLabel.Text = "Balance:"
        '
        'DateRecoveredLabel
        '
        DateRecoveredLabel.AutoSize = True
        DateRecoveredLabel.Location = New System.Drawing.Point(8, 211)
        DateRecoveredLabel.Name = "DateRecoveredLabel"
        DateRecoveredLabel.Size = New System.Drawing.Size(89, 13)
        DateRecoveredLabel.TabIndex = 18
        DateRecoveredLabel.Text = "Date Recovered:"
        '
        'AmtRecoveredLabel
        '
        AmtRecoveredLabel.AutoSize = True
        AmtRecoveredLabel.Location = New System.Drawing.Point(8, 184)
        AmtRecoveredLabel.Name = "AmtRecoveredLabel"
        AmtRecoveredLabel.Size = New System.Drawing.Size(84, 13)
        AmtRecoveredLabel.TabIndex = 16
        AmtRecoveredLabel.Text = "Amt Recovered:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(8, 14)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(56, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee:"
        '
        'AmountLabel
        '
        AmountLabel.AutoSize = True
        AmountLabel.Location = New System.Drawing.Point(8, 40)
        AmountLabel.Name = "AmountLabel"
        AmountLabel.Size = New System.Drawing.Size(46, 13)
        AmountLabel.TabIndex = 4
        AmountLabel.Text = "Amount:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(8, 66)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 6
        DescriptionLabel.Text = "Description:"
        '
        'DateTakenLabel
        '
        DateTakenLabel.AutoSize = True
        DateTakenLabel.Location = New System.Drawing.Point(8, 133)
        DateTakenLabel.Name = "DateTakenLabel"
        DateTakenLabel.Size = New System.Drawing.Size(67, 13)
        DateTakenLabel.TabIndex = 8
        DateTakenLabel.Text = "Date Taken:"
        '
        'AdvIDLabel
        '
        AdvIDLabel.AutoSize = True
        AdvIDLabel.Location = New System.Drawing.Point(19, 44)
        AdvIDLabel.Name = "AdvIDLabel"
        AdvIDLabel.Size = New System.Drawing.Size(43, 13)
        AdvIDLabel.TabIndex = 0
        AdvIDLabel.Text = "Adv ID:"
        AdvIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(11, 109)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 10
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'AdvancesBindingSource
        '
        Me.AdvancesBindingSource.DataMember = "Advances"
        Me.AdvancesBindingSource.DataSource = Me.MyDataSet
        '
        'AdvancesTableAdapter
        '
        Me.AdvancesTableAdapter.ClearBeforeFill = True
        '
        'BalanceTextBox
        '
        Me.BalanceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AdvancesBindingSource, "Balance", True))
        Me.BalanceTextBox.Enabled = False
        Me.BalanceTextBox.Location = New System.Drawing.Point(103, 155)
        Me.BalanceTextBox.Name = "BalanceTextBox"
        Me.BalanceTextBox.Size = New System.Drawing.Size(200, 20)
        Me.BalanceTextBox.TabIndex = 0
        Me.BalanceTextBox.Text = "0"
        Me.BalanceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DateRecoveredDateTimePicker
        '
        Me.DateRecoveredDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AdvancesBindingSource, "DateRecovered", True))
        Me.DateRecoveredDateTimePicker.Enabled = False
        Me.DateRecoveredDateTimePicker.Location = New System.Drawing.Point(103, 207)
        Me.DateRecoveredDateTimePicker.Name = "DateRecoveredDateTimePicker"
        Me.DateRecoveredDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.DateRecoveredDateTimePicker.TabIndex = 2
        '
        'AmtRecoveredTextBox
        '
        Me.AmtRecoveredTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AdvancesBindingSource, "AmtRecovered", True))
        Me.AmtRecoveredTextBox.Location = New System.Drawing.Point(103, 181)
        Me.AmtRecoveredTextBox.Name = "AmtRecoveredTextBox"
        Me.AmtRecoveredTextBox.Size = New System.Drawing.Size(200, 20)
        Me.AmtRecoveredTextBox.TabIndex = 1
        Me.AmtRecoveredTextBox.Text = "0"
        Me.AmtRecoveredTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'employeeComboBox
        '
        Me.employeeComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AdvancesBindingSource, "EmployeeID", True))
        Me.employeeComboBox.DataSource = Me.EmployeeBindingSource
        Me.employeeComboBox.DisplayMember = "Surname"
        Me.employeeComboBox.Enabled = False
        Me.employeeComboBox.FormattingEnabled = True
        Me.employeeComboBox.Location = New System.Drawing.Point(103, 11)
        Me.employeeComboBox.Name = "employeeComboBox"
        Me.employeeComboBox.Size = New System.Drawing.Size(200, 21)
        Me.employeeComboBox.TabIndex = 0
        Me.employeeComboBox.ValueMember = "EmployeeID"
        '
        'AmountTextBox
        '
        Me.AmountTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AdvancesBindingSource, "Amount", True))
        Me.AmountTextBox.Location = New System.Drawing.Point(103, 37)
        Me.AmountTextBox.Name = "AmountTextBox"
        Me.AmountTextBox.Size = New System.Drawing.Size(200, 20)
        Me.AmountTextBox.TabIndex = 1
        Me.AmountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AdvancesBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(103, 63)
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(200, 60)
        Me.DescriptionTextBox.TabIndex = 2
        '
        'DateTakenDateTimePicker
        '
        Me.DateTakenDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AdvancesBindingSource, "DateTaken", True))
        Me.DateTakenDateTimePicker.Location = New System.Drawing.Point(103, 129)
        Me.DateTakenDateTimePicker.Name = "DateTakenDateTimePicker"
        Me.DateTakenDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.DateTakenDateTimePicker.TabIndex = 3
        '
        'Cancel_Button
        '
        Me.Cancel_Button.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.Location = New System.Drawing.Point(10, 227)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 1
        Me.Cancel_Button.Text = "Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'AdvIDTextBox
        '
        Me.AdvIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AdvancesBindingSource, "AdvID", True))
        Me.AdvIDTextBox.Enabled = False
        Me.AdvIDTextBox.Location = New System.Drawing.Point(22, 60)
        Me.AdvIDTextBox.Name = "AdvIDTextBox"
        Me.AdvIDTextBox.Size = New System.Drawing.Size(37, 20)
        Me.AdvIDTextBox.TabIndex = 1
        Me.AdvIDTextBox.Visible = False
        '
        'Save_Button
        '
        Me.Save_Button.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Save_Button.Location = New System.Drawing.Point(10, 5)
        Me.Save_Button.Name = "Save_Button"
        Me.Save_Button.Size = New System.Drawing.Size(75, 23)
        Me.Save_Button.TabIndex = 0
        Me.Save_Button.Text = "Save"
        Me.Save_Button.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AdvancesBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Enabled = False
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(24, 132)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(53, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 11
        Me.LastUpdatedDateTimePicker.Visible = False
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
        Me.SplitContainer1.Panel1.Controls.Add(BalanceLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.employeeComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BalanceTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(DateRecoveredLabel)
        Me.SplitContainer1.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DateRecoveredDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DateTakenDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(AmtRecoveredLabel)
        Me.SplitContainer1.Panel1.Controls.Add(AmountLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AmtRecoveredTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(DateTakenLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AmountTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DescriptionTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(DescriptionLabel)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Cancel_Button)
        Me.SplitContainer1.Panel2.Controls.Add(Me.Save_Button)
        Me.SplitContainer1.Panel2.Controls.Add(AdvIDLabel)
        Me.SplitContainer1.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer1.Panel2.Controls.Add(Me.AdvIDTextBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer1.Size = New System.Drawing.Size(439, 257)
        Me.SplitContainer1.SplitterDistance = 335
        Me.SplitContainer1.TabIndex = 22
        '
        'AdvDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(439, 257)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(455, 295)
        Me.Name = "AdvDialog"
        Me.Text = "Advances Detail"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AdvancesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents AdvancesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AdvancesTableAdapter As MainDataSetTableAdapters.AdvancesTableAdapter
    Friend WithEvents BalanceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateRecoveredDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AmtRecoveredTextBox As System.Windows.Forms.TextBox
    Friend WithEvents employeeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents AmountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateTakenDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents AdvIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Save_Button As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
End Class
