<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpLoanDialog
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
        Dim LoanIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim RepaypmLabel As System.Windows.Forms.Label
        Dim BalLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim EmployerLabel As System.Windows.Forms.Label
        Dim ChequeNameLabel As System.Windows.Forms.Label
        Dim IntRateLabel As System.Windows.Forms.Label
        Dim StartDateLabel As System.Windows.Forms.Label
        Dim EndDateLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpLoanDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmpLoanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLoanTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLoanTableAdapter()
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.LoanIDTextBox = New System.Windows.Forms.TextBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.RepaypmTextBox = New System.Windows.Forms.TextBox()
        Me.BalTextBox = New System.Windows.Forms.TextBox()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployerCheckBox = New System.Windows.Forms.CheckBox()
        Me.ChequeNameTextBox = New System.Windows.Forms.TextBox()
        Me.IntRateTextBox = New System.Windows.Forms.TextBox()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        LoanIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        RepaypmLabel = New System.Windows.Forms.Label()
        BalLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        EmployerLabel = New System.Windows.Forms.Label()
        ChequeNameLabel = New System.Windows.Forms.Label()
        IntRateLabel = New System.Windows.Forms.Label()
        StartDateLabel = New System.Windows.Forms.Label()
        EndDateLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'LoanIDLabel
        '
        LoanIDLabel.AutoSize = True
        LoanIDLabel.Location = New System.Drawing.Point(9, 96)
        LoanIDLabel.Name = "LoanIDLabel"
        LoanIDLabel.Size = New System.Drawing.Size(48, 13)
        LoanIDLabel.TabIndex = 0
        LoanIDLabel.Text = "Loan ID:"
        LoanIDLabel.Visible = False
        AddHandler LoanIDLabel.Click, AddressOf Me.LoanIDLabel_Click
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(9, 135)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 16
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        AddHandler LastUpdatedLabel.Click, AddressOf Me.LastUpdatedLabel_Click
        '
        'RepaypmLabel
        '
        RepaypmLabel.AutoSize = True
        RepaypmLabel.Location = New System.Drawing.Point(9, 151)
        RepaypmLabel.Name = "RepaypmLabel"
        RepaypmLabel.Size = New System.Drawing.Size(83, 13)
        RepaypmLabel.TabIndex = 19
        RepaypmLabel.Text = "Repayment PM:"
        '
        'BalLabel
        '
        BalLabel.AutoSize = True
        BalLabel.Location = New System.Drawing.Point(9, 96)
        BalLabel.Name = "BalLabel"
        BalLabel.Size = New System.Drawing.Size(49, 13)
        BalLabel.TabIndex = 18
        BalLabel.Text = "Balance:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(9, 16)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee :"
        '
        'EmployerLabel
        '
        EmployerLabel.AutoSize = True
        EmployerLabel.Location = New System.Drawing.Point(9, 45)
        EmployerLabel.Name = "EmployerLabel"
        EmployerLabel.Size = New System.Drawing.Size(53, 13)
        EmployerLabel.TabIndex = 4
        EmployerLabel.Text = "Employer:"
        '
        'ChequeNameLabel
        '
        ChequeNameLabel.AutoSize = True
        ChequeNameLabel.Location = New System.Drawing.Point(9, 73)
        ChequeNameLabel.Name = "ChequeNameLabel"
        ChequeNameLabel.Size = New System.Drawing.Size(78, 13)
        ChequeNameLabel.TabIndex = 6
        ChequeNameLabel.Text = "Cheque Name:"
        '
        'IntRateLabel
        '
        IntRateLabel.AutoSize = True
        IntRateLabel.Location = New System.Drawing.Point(9, 125)
        IntRateLabel.Name = "IntRateLabel"
        IntRateLabel.Size = New System.Drawing.Size(48, 13)
        IntRateLabel.TabIndex = 10
        IntRateLabel.Text = "Int Rate:"
        '
        'StartDateLabel
        '
        StartDateLabel.AutoSize = True
        StartDateLabel.Location = New System.Drawing.Point(9, 178)
        StartDateLabel.Name = "StartDateLabel"
        StartDateLabel.Size = New System.Drawing.Size(58, 13)
        StartDateLabel.TabIndex = 12
        StartDateLabel.Text = "Start Date:"
        '
        'EndDateLabel
        '
        EndDateLabel.AutoSize = True
        EndDateLabel.Location = New System.Drawing.Point(9, 204)
        EndDateLabel.Name = "EndDateLabel"
        EndDateLabel.Size = New System.Drawing.Size(55, 13)
        EndDateLabel.TabIndex = 14
        EndDateLabel.Text = "End Date:"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmpLoanBindingSource
        '
        Me.EmpLoanBindingSource.DataMember = "EmpLoan"
        Me.EmpLoanBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLoanTableAdapter
        '
        Me.EmpLoanTableAdapter.ClearBeforeFill = True
        '
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "EmpPayee"
        Me.EmpPayeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPayeeTableAdapter
        '
        Me.EmpPayeeTableAdapter.ClearBeforeFill = True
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
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(6, 63)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(75, 17)
        Me.CloneCheckBox.TabIndex = 3
        Me.CloneCheckBox.Text = "CheckBox"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'LoanIDTextBox
        '
        Me.LoanIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLoanBindingSource, "LoanID", True))
        Me.LoanIDTextBox.Location = New System.Drawing.Point(12, 112)
        Me.LoanIDTextBox.Name = "LoanIDTextBox"
        Me.LoanIDTextBox.Size = New System.Drawing.Size(52, 20)
        Me.LoanIDTextBox.TabIndex = 1
        Me.LoanIDTextBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(12, 227)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(12, 11)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpLoanBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(12, 151)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(72, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 17
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'RepaypmTextBox
        '
        Me.RepaypmTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLoanBindingSource, "Repaypm", True))
        Me.RepaypmTextBox.Location = New System.Drawing.Point(93, 148)
        Me.RepaypmTextBox.Name = "RepaypmTextBox"
        Me.RepaypmTextBox.Size = New System.Drawing.Size(297, 20)
        Me.RepaypmTextBox.TabIndex = 5
        Me.RepaypmTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BalTextBox
        '
        Me.BalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLoanBindingSource, "Bal", True))
        Me.BalTextBox.Location = New System.Drawing.Point(93, 96)
        Me.BalTextBox.Name = "BalTextBox"
        Me.BalTextBox.Size = New System.Drawing.Size(297, 20)
        Me.BalTextBox.TabIndex = 3
        Me.BalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpLoanBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(93, 13)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(297, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'EmployerCheckBox
        '
        Me.EmployerCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpLoanBindingSource, "Employer", True))
        Me.EmployerCheckBox.Location = New System.Drawing.Point(93, 40)
        Me.EmployerCheckBox.Name = "EmployerCheckBox"
        Me.EmployerCheckBox.Size = New System.Drawing.Size(17, 24)
        Me.EmployerCheckBox.TabIndex = 1
        '
        'ChequeNameTextBox
        '
        Me.ChequeNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLoanBindingSource, "ChequeName", True))
        Me.ChequeNameTextBox.Location = New System.Drawing.Point(93, 70)
        Me.ChequeNameTextBox.Name = "ChequeNameTextBox"
        Me.ChequeNameTextBox.Size = New System.Drawing.Size(297, 20)
        Me.ChequeNameTextBox.TabIndex = 2
        '
        'IntRateTextBox
        '
        Me.IntRateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLoanBindingSource, "IntRate", True))
        Me.IntRateTextBox.Location = New System.Drawing.Point(93, 122)
        Me.IntRateTextBox.Name = "IntRateTextBox"
        Me.IntRateTextBox.Size = New System.Drawing.Size(297, 20)
        Me.IntRateTextBox.TabIndex = 4
        Me.IntRateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpLoanBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(93, 174)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(297, 20)
        Me.StartDateDateTimePicker.TabIndex = 6
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpLoanBindingSource, "EndDate", True))
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(93, 200)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(297, 20)
        Me.EndDateDateTimePicker.TabIndex = 7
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
        Me.SplitContainer2.Panel1.Controls.Add(BalLabel)
        Me.SplitContainer2.Panel1.Controls.Add(RepaypmLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RepaypmTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(EndDateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.BalTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(StartDateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.IntRateTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(EmployerLabel)
        Me.SplitContainer2.Panel1.Controls.Add(IntRateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployerCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ChequeNameTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(ChequeNameLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(LoanIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LoanIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(631, 262)
        Me.SplitContainer2.SplitterDistance = 527
        Me.SplitContainer2.TabIndex = 25
        '
        'EmpLoanDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(631, 262)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpLoanDialog"
        Me.Text = "Employee Loan Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpLoanBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLoanTableAdapter As MainDataSetTableAdapters.EmpLoanTableAdapter
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LoanIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents RepaypmTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployerCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ChequeNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IntRateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
