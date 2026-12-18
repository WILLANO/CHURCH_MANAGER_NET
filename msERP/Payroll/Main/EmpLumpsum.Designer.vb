<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpLumpsum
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
        Dim ClosedLabel As System.Windows.Forms.Label
        Dim LumpsumIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim PAYELabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim TotalLabel As System.Windows.Forms.Label
        Dim PAYEPaidLabel As System.Windows.Forms.Label
        Dim BalanceLabel As System.Windows.Forms.Label
        Dim AdvancePaidLabel As System.Windows.Forms.Label
        Dim CompensationLabel As System.Windows.Forms.Label
        Dim NoticeLabel As System.Windows.Forms.Label
        Dim GratuityMonthsLabel As System.Windows.Forms.Label
        Dim GratuityLabel As System.Windows.Forms.Label
        Dim LeaveDaysLabel As System.Windows.Forms.Label
        Dim LeaveLabel As System.Windows.Forms.Label
        Dim RatePDLabel As System.Windows.Forms.Label
        Dim ClosedContractLabel As System.Windows.Forms.Label
        Dim StartDateLabel As System.Windows.Forms.Label
        Dim EndDateLabel As System.Windows.Forms.Label
        Dim BasicPayLabel As System.Windows.Forms.Label
        Dim DaysPMLabel As System.Windows.Forms.Label
        Dim LumpsumDateLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpLumpsum))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.LumpsumBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLumpsumDetailBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayslipItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpSalaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ConstantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.AdvancesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AdvancesTableAdapter()
        Me.EmpLumpsumTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLumpsumTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.EmpLumpsumDetailTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLumpsumDetailTableAdapter()
        Me.PayslipItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayslipItemsTableAdapter()
        Me.EmpLeaveTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLeaveTableAdapter()
        Me.EmpSalaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpSalaryTableAdapter()
        Me.ConstantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ConstantTableAdapter()
        Me.EmpLumpsumDetailDataGridView = New System.Windows.Forms.DataGridView()
        Me.nEmpLumpsumDetailID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nEmpLumpsumID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nTaxYear = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.nTaxableIncome = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nPAYESubmitted = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nLumpsumIncome = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nNewTaxable = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nNewPAYE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nPersonalRelief = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NetPAYE = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PreviewButton = New System.Windows.Forms.Button()
        Me.ComputeButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.ClosedCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.LumpsumIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PAYETextBox = New System.Windows.Forms.TextBox()
        Me.TotalTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.PAYEPaidTextBox = New System.Windows.Forms.TextBox()
        Me.BalanceTextBox = New System.Windows.Forms.TextBox()
        Me.AdvancePaidTextBox = New System.Windows.Forms.TextBox()
        Me.NoticeTextBox = New System.Windows.Forms.TextBox()
        Me.CompensationTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GratuityTextBox = New System.Windows.Forms.TextBox()
        Me.GratuityMonthsTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.LeaveTextBox = New System.Windows.Forms.TextBox()
        Me.LeaveDaysTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ClosedContractCheckBox = New System.Windows.Forms.CheckBox()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.RatePDTextBox = New System.Windows.Forms.TextBox()
        Me.BasicPayTextBox = New System.Windows.Forms.TextBox()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DaysPMTextBox = New System.Windows.Forms.TextBox()
        Me.LumpsumDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        ClosedLabel = New System.Windows.Forms.Label()
        LumpsumIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        PAYELabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        TotalLabel = New System.Windows.Forms.Label()
        PAYEPaidLabel = New System.Windows.Forms.Label()
        BalanceLabel = New System.Windows.Forms.Label()
        AdvancePaidLabel = New System.Windows.Forms.Label()
        CompensationLabel = New System.Windows.Forms.Label()
        NoticeLabel = New System.Windows.Forms.Label()
        GratuityMonthsLabel = New System.Windows.Forms.Label()
        GratuityLabel = New System.Windows.Forms.Label()
        LeaveDaysLabel = New System.Windows.Forms.Label()
        LeaveLabel = New System.Windows.Forms.Label()
        RatePDLabel = New System.Windows.Forms.Label()
        ClosedContractLabel = New System.Windows.Forms.Label()
        StartDateLabel = New System.Windows.Forms.Label()
        EndDateLabel = New System.Windows.Forms.Label()
        BasicPayLabel = New System.Windows.Forms.Label()
        DaysPMLabel = New System.Windows.Forms.Label()
        LumpsumDateLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LumpsumBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLumpsumDetailBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LeaveBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLumpsumDetailDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ClosedLabel
        '
        ClosedLabel.AutoSize = True
        ClosedLabel.Location = New System.Drawing.Point(12, 261)
        ClosedLabel.Name = "ClosedLabel"
        ClosedLabel.Size = New System.Drawing.Size(42, 13)
        ClosedLabel.TabIndex = 40
        ClosedLabel.Text = "Closed:"
        ClosedLabel.Visible = False
        '
        'LumpsumIDLabel
        '
        LumpsumIDLabel.AutoSize = True
        LumpsumIDLabel.Location = New System.Drawing.Point(29, 108)
        LumpsumIDLabel.Name = "LumpsumIDLabel"
        LumpsumIDLabel.Size = New System.Drawing.Size(69, 13)
        LumpsumIDLabel.TabIndex = 26
        LumpsumIDLabel.Text = "Lumpsum ID:"
        LumpsumIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(12, 244)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 54
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'PAYELabel
        '
        PAYELabel.AutoSize = True
        PAYELabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        PAYELabel.Location = New System.Drawing.Point(6, 49)
        PAYELabel.Name = "PAYELabel"
        PAYELabel.Size = New System.Drawing.Size(70, 13)
        PAYELabel.TabIndex = 39
        PAYELabel.Text = "PAYE Due:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(6, 22)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(56, 13)
        EmployeeIDLabel.TabIndex = 28
        EmployeeIDLabel.Text = "Employee:"
        '
        'TotalLabel
        '
        TotalLabel.AutoSize = True
        TotalLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        TotalLabel.Location = New System.Drawing.Point(6, 77)
        TotalLabel.Name = "TotalLabel"
        TotalLabel.Size = New System.Drawing.Size(96, 13)
        TotalLabel.TabIndex = 40
        TotalLabel.Text = "Total Lumpsum:"
        '
        'PAYEPaidLabel
        '
        PAYEPaidLabel.AutoSize = True
        PAYEPaidLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        PAYEPaidLabel.Location = New System.Drawing.Point(6, 126)
        PAYEPaidLabel.Name = "PAYEPaidLabel"
        PAYEPaidLabel.Size = New System.Drawing.Size(72, 13)
        PAYEPaidLabel.TabIndex = 41
        PAYEPaidLabel.Text = "PAYE Paid:"
        '
        'BalanceLabel
        '
        BalanceLabel.AutoSize = True
        BalanceLabel.Location = New System.Drawing.Point(6, 100)
        BalanceLabel.Name = "BalanceLabel"
        BalanceLabel.Size = New System.Drawing.Size(108, 13)
        BalanceLabel.TabIndex = 38
        BalanceLabel.Text = "Ex-Gratia (Other pay):"
        '
        'AdvancePaidLabel
        '
        AdvancePaidLabel.AutoSize = True
        AdvancePaidLabel.Location = New System.Drawing.Point(6, 74)
        AdvancePaidLabel.Name = "AdvancePaidLabel"
        AdvancePaidLabel.Size = New System.Drawing.Size(77, 13)
        AdvancePaidLabel.TabIndex = 40
        AdvancePaidLabel.Text = "Advance Paid:"
        '
        'CompensationLabel
        '
        CompensationLabel.AutoSize = True
        CompensationLabel.Location = New System.Drawing.Point(6, 48)
        CompensationLabel.Name = "CompensationLabel"
        CompensationLabel.Size = New System.Drawing.Size(83, 13)
        CompensationLabel.TabIndex = 36
        CompensationLabel.Text = "Severance Pay:"
        '
        'NoticeLabel
        '
        NoticeLabel.AutoSize = True
        NoticeLabel.Location = New System.Drawing.Point(6, 22)
        NoticeLabel.Name = "NoticeLabel"
        NoticeLabel.Size = New System.Drawing.Size(62, 13)
        NoticeLabel.TabIndex = 34
        NoticeLabel.Text = "Notice Pay:"
        '
        'GratuityMonthsLabel
        '
        GratuityMonthsLabel.AutoSize = True
        GratuityMonthsLabel.Location = New System.Drawing.Point(6, 22)
        GratuityMonthsLabel.Name = "GratuityMonthsLabel"
        GratuityMonthsLabel.Size = New System.Drawing.Size(84, 13)
        GratuityMonthsLabel.TabIndex = 31
        GratuityMonthsLabel.Text = "Gratuity Months:"
        '
        'GratuityLabel
        '
        GratuityLabel.AutoSize = True
        GratuityLabel.Location = New System.Drawing.Point(5, 48)
        GratuityLabel.Name = "GratuityLabel"
        GratuityLabel.Size = New System.Drawing.Size(85, 13)
        GratuityLabel.TabIndex = 30
        GratuityLabel.Text = "Gratuity Amount:"
        '
        'LeaveDaysLabel
        '
        LeaveDaysLabel.AutoSize = True
        LeaveDaysLabel.Location = New System.Drawing.Point(6, 22)
        LeaveDaysLabel.Name = "LeaveDaysLabel"
        LeaveDaysLabel.Size = New System.Drawing.Size(67, 13)
        LeaveDaysLabel.TabIndex = 33
        LeaveDaysLabel.Text = "Leave Days:"
        '
        'LeaveLabel
        '
        LeaveLabel.AutoSize = True
        LeaveLabel.Location = New System.Drawing.Point(6, 50)
        LeaveLabel.Name = "LeaveLabel"
        LeaveLabel.Size = New System.Drawing.Size(79, 13)
        LeaveLabel.TabIndex = 32
        LeaveLabel.Text = "Leave Amount:"
        '
        'RatePDLabel
        '
        RatePDLabel.AutoSize = True
        RatePDLabel.Location = New System.Drawing.Point(8, 78)
        RatePDLabel.Name = "RatePDLabel"
        RatePDLabel.Size = New System.Drawing.Size(48, 13)
        RatePDLabel.TabIndex = 40
        RatePDLabel.Text = "Rate pd:"
        '
        'ClosedContractLabel
        '
        ClosedContractLabel.AutoSize = True
        ClosedContractLabel.Location = New System.Drawing.Point(6, 131)
        ClosedContractLabel.Name = "ClosedContractLabel"
        ClosedContractLabel.Size = New System.Drawing.Size(85, 13)
        ClosedContractLabel.TabIndex = 53
        ClosedContractLabel.Text = "Closed Contract:"
        '
        'StartDateLabel
        '
        StartDateLabel.AutoSize = True
        StartDateLabel.Location = New System.Drawing.Point(6, 106)
        StartDateLabel.Name = "StartDateLabel"
        StartDateLabel.Size = New System.Drawing.Size(58, 13)
        StartDateLabel.TabIndex = 48
        StartDateLabel.Text = "Start Date:"
        '
        'EndDateLabel
        '
        EndDateLabel.AutoSize = True
        EndDateLabel.Location = New System.Drawing.Point(6, 157)
        EndDateLabel.Name = "EndDateLabel"
        EndDateLabel.Size = New System.Drawing.Size(55, 13)
        EndDateLabel.TabIndex = 50
        EndDateLabel.Text = "End Date:"
        '
        'BasicPayLabel
        '
        BasicPayLabel.AutoSize = True
        BasicPayLabel.Location = New System.Drawing.Point(6, 26)
        BasicPayLabel.Name = "BasicPayLabel"
        BasicPayLabel.Size = New System.Drawing.Size(57, 13)
        BasicPayLabel.TabIndex = 42
        BasicPayLabel.Text = "Basic Pay:"
        '
        'DaysPMLabel
        '
        DaysPMLabel.AutoSize = True
        DaysPMLabel.Location = New System.Drawing.Point(6, 52)
        DaysPMLabel.Name = "DaysPMLabel"
        DaysPMLabel.Size = New System.Drawing.Size(49, 13)
        DaysPMLabel.TabIndex = 44
        DaysPMLabel.Text = "days pm:"
        '
        'LumpsumDateLabel
        '
        LumpsumDateLabel.AutoSize = True
        LumpsumDateLabel.Location = New System.Drawing.Point(6, 184)
        LumpsumDateLabel.Name = "LumpsumDateLabel"
        LumpsumDateLabel.Size = New System.Drawing.Size(81, 13)
        LumpsumDateLabel.TabIndex = 52
        LumpsumDateLabel.Text = "Lumpsum Date:"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LumpsumBindingSource
        '
        Me.LumpsumBindingSource.DataMember = "EmpLumpsum"
        Me.LumpsumBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearBindingSource1
        '
        Me.PayrollYearBindingSource1.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource1.DataSource = Me.MyDataSet
        '
        'EmpLumpsumDetailBindingSource
        '
        Me.EmpLumpsumDetailBindingSource.DataMember = "EmpLumpsumDetail"
        Me.EmpLumpsumDetailBindingSource.DataSource = Me.MyDataSet
        '
        'PayslipItemsBindingSource
        '
        Me.PayslipItemsBindingSource.DataMember = "PayslipItems"
        Me.PayslipItemsBindingSource.DataSource = Me.MyDataSet
        '
        'LeaveBindingSource
        '
        Me.LeaveBindingSource.DataMember = "EmpLeave"
        Me.LeaveBindingSource.DataSource = Me.MyDataSet
        '
        'EmpSalaryBindingSource
        '
        Me.EmpSalaryBindingSource.DataMember = "EmpSalary"
        Me.EmpSalaryBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'ConstantBindingSource
        '
        Me.ConstantBindingSource.DataMember = "Constant"
        Me.ConstantBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearBindingSource2
        '
        Me.PayrollYearBindingSource2.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource2.DataSource = Me.MyDataSet
        '
        'AdvancesTableAdapter
        '
        Me.AdvancesTableAdapter.ClearBeforeFill = True
        '
        'EmpLumpsumTableAdapter
        '
        Me.EmpLumpsumTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'EmpLumpsumDetailTableAdapter
        '
        Me.EmpLumpsumDetailTableAdapter.ClearBeforeFill = True
        '
        'PayslipItemsTableAdapter
        '
        Me.PayslipItemsTableAdapter.ClearBeforeFill = True
        '
        'EmpLeaveTableAdapter
        '
        Me.EmpLeaveTableAdapter.ClearBeforeFill = True
        '
        'EmpSalaryTableAdapter
        '
        Me.EmpSalaryTableAdapter.ClearBeforeFill = True
        '
        'ConstantTableAdapter
        '
        Me.ConstantTableAdapter.ClearBeforeFill = True
        '
        'EmpLumpsumDetailDataGridView
        '
        Me.EmpLumpsumDetailDataGridView.AllowUserToAddRows = False
        Me.EmpLumpsumDetailDataGridView.AllowUserToDeleteRows = False
        Me.EmpLumpsumDetailDataGridView.AllowUserToOrderColumns = True
        Me.EmpLumpsumDetailDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.nEmpLumpsumDetailID, Me.nEmpLumpsumID, Me.nTaxYear, Me.nTaxableIncome, Me.nPAYESubmitted, Me.nLumpsumIncome, Me.nNewTaxable, Me.nNewPAYE, Me.nPersonalRelief, Me.NetPAYE, Me.LastUpdated})
        Me.EmpLumpsumDetailDataGridView.Location = New System.Drawing.Point(12, 357)
        Me.EmpLumpsumDetailDataGridView.Name = "EmpLumpsumDetailDataGridView"
        Me.EmpLumpsumDetailDataGridView.ReadOnly = True
        Me.EmpLumpsumDetailDataGridView.RowHeadersVisible = False
        Me.EmpLumpsumDetailDataGridView.Size = New System.Drawing.Size(716, 257)
        Me.EmpLumpsumDetailDataGridView.TabIndex = 62
        '
        'nEmpLumpsumDetailID
        '
        Me.nEmpLumpsumDetailID.HeaderText = "EmpLumpsumDetailID"
        Me.nEmpLumpsumDetailID.Name = "nEmpLumpsumDetailID"
        Me.nEmpLumpsumDetailID.ReadOnly = True
        Me.nEmpLumpsumDetailID.Visible = False
        '
        'nEmpLumpsumID
        '
        Me.nEmpLumpsumID.HeaderText = "nEmpLumpsumID"
        Me.nEmpLumpsumID.Name = "nEmpLumpsumID"
        Me.nEmpLumpsumID.ReadOnly = True
        Me.nEmpLumpsumID.Visible = False
        '
        'nTaxYear
        '
        Me.nTaxYear.DataSource = Me.PayrollYearBindingSource2
        Me.nTaxYear.DisplayMember = "PayrollYear"
        Me.nTaxYear.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.nTaxYear.HeaderText = "Tax Year"
        Me.nTaxYear.Name = "nTaxYear"
        Me.nTaxYear.ReadOnly = True
        Me.nTaxYear.ValueMember = "YearID"
        Me.nTaxYear.Width = 60
        '
        'nTaxableIncome
        '
        DataGridViewCellStyle1.Format = "N2"
        DataGridViewCellStyle1.NullValue = "0"
        Me.nTaxableIncome.DefaultCellStyle = DataGridViewCellStyle1
        Me.nTaxableIncome.HeaderText = "Taxable Income"
        Me.nTaxableIncome.Name = "nTaxableIncome"
        Me.nTaxableIncome.ReadOnly = True
        Me.nTaxableIncome.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.nTaxableIncome.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.nTaxableIncome.Width = 90
        '
        'nPAYESubmitted
        '
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0"
        Me.nPAYESubmitted.DefaultCellStyle = DataGridViewCellStyle2
        Me.nPAYESubmitted.HeaderText = "PAYE Submitted"
        Me.nPAYESubmitted.Name = "nPAYESubmitted"
        Me.nPAYESubmitted.ReadOnly = True
        Me.nPAYESubmitted.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.nPAYESubmitted.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.nPAYESubmitted.Width = 95
        '
        'nLumpsumIncome
        '
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = "0"
        Me.nLumpsumIncome.DefaultCellStyle = DataGridViewCellStyle3
        Me.nLumpsumIncome.HeaderText = "Lumpsum Income"
        Me.nLumpsumIncome.Name = "nLumpsumIncome"
        Me.nLumpsumIncome.ReadOnly = True
        Me.nLumpsumIncome.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.nLumpsumIncome.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'nNewTaxable
        '
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0"
        Me.nNewTaxable.DefaultCellStyle = DataGridViewCellStyle4
        Me.nNewTaxable.HeaderText = "New Taxable Income"
        Me.nNewTaxable.Name = "nNewTaxable"
        Me.nNewTaxable.ReadOnly = True
        Me.nNewTaxable.Width = 115
        '
        'nNewPAYE
        '
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = "0"
        Me.nNewPAYE.DefaultCellStyle = DataGridViewCellStyle5
        Me.nNewPAYE.HeaderText = "New PAYE"
        Me.nNewPAYE.Name = "nNewPAYE"
        Me.nNewPAYE.ReadOnly = True
        Me.nNewPAYE.Width = 75
        '
        'nPersonalRelief
        '
        Me.nPersonalRelief.DataPropertyName = "PersRelief"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0"
        Me.nPersonalRelief.DefaultCellStyle = DataGridViewCellStyle6
        Me.nPersonalRelief.HeaderText = "Pers Relief"
        Me.nPersonalRelief.Name = "nPersonalRelief"
        Me.nPersonalRelief.ReadOnly = True
        Me.nPersonalRelief.Width = 75
        '
        'NetPAYE
        '
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = "0"
        Me.NetPAYE.DefaultCellStyle = DataGridViewCellStyle7
        Me.NetPAYE.HeaderText = "Net PAYE"
        Me.NetPAYE.Name = "NetPAYE"
        Me.NetPAYE.ReadOnly = True
        Me.NetPAYE.Width = 75
        '
        'LastUpdated
        '
        DataGridViewCellStyle8.Format = "d"
        DataGridViewCellStyle8.NullValue = Nothing
        Me.LastUpdated.DefaultCellStyle = DataGridViewCellStyle8
        Me.LastUpdated.HeaderText = "Last Updated"
        Me.LastUpdated.Name = "LastUpdated"
        Me.LastUpdated.ReadOnly = True
        Me.LastUpdated.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.PreviewButton)
        Me.Panel2.Controls.Add(Me.ComputeButton)
        Me.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.Panel2.Controls.Add(ClosedLabel)
        Me.Panel2.Controls.Add(Me.SaveButton)
        Me.Panel2.Controls.Add(Me.ClosedCheckBox)
        Me.Panel2.Controls.Add(Me.CancelBtn)
        Me.Panel2.Controls.Add(Me.LumpsumIDTextBox)
        Me.Panel2.Controls.Add(LumpsumIDLabel)
        Me.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.Panel2.Controls.Add(LastUpdatedLabel)
        Me.Panel2.Location = New System.Drawing.Point(620, 12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(108, 337)
        Me.Panel2.TabIndex = 61
        '
        'PreviewButton
        '
        Me.PreviewButton.Location = New System.Drawing.Point(15, 162)
        Me.PreviewButton.Name = "PreviewButton"
        Me.PreviewButton.Size = New System.Drawing.Size(75, 23)
        Me.PreviewButton.TabIndex = 2
        Me.PreviewButton.Text = "Preview"
        Me.PreviewButton.UseVisualStyleBackColor = True
        '
        'ComputeButton
        '
        Me.ComputeButton.Location = New System.Drawing.Point(15, 7)
        Me.ComputeButton.Name = "ComputeButton"
        Me.ComputeButton.Size = New System.Drawing.Size(75, 23)
        Me.ComputeButton.TabIndex = 0
        Me.ComputeButton.Text = "Compute"
        Me.ComputeButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(28, 78)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 57
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(15, 36)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 1
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'ClosedCheckBox
        '
        Me.ClosedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.LumpsumBindingSource, "Closed", True))
        Me.ClosedCheckBox.Location = New System.Drawing.Point(28, 277)
        Me.ClosedCheckBox.Name = "ClosedCheckBox"
        Me.ClosedCheckBox.Size = New System.Drawing.Size(26, 24)
        Me.ClosedCheckBox.TabIndex = 41
        Me.ClosedCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(15, 300)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 3
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'LumpsumIDTextBox
        '
        Me.LumpsumIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "LumpsumID", True))
        Me.LumpsumIDTextBox.Location = New System.Drawing.Point(47, 130)
        Me.LumpsumIDTextBox.Name = "LumpsumIDTextBox"
        Me.LumpsumIDTextBox.Size = New System.Drawing.Size(35, 20)
        Me.LumpsumIDTextBox.TabIndex = 27
        Me.LumpsumIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LumpsumBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(16, 221)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(65, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 55
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.GroupBox5)
        Me.Panel1.Controls.Add(Me.GroupBox4)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(608, 369)
        Me.Panel1.TabIndex = 60
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.EmployeeIDComboBox)
        Me.GroupBox5.Controls.Add(PAYELabel)
        Me.GroupBox5.Controls.Add(Me.PAYETextBox)
        Me.GroupBox5.Controls.Add(EmployeeIDLabel)
        Me.GroupBox5.Controls.Add(TotalLabel)
        Me.GroupBox5.Controls.Add(Me.TotalTextBox)
        Me.GroupBox5.Location = New System.Drawing.Point(9, 7)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(282, 103)
        Me.GroupBox5.TabIndex = 0
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Summary"
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.LumpsumBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(108, 19)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(164, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'PAYETextBox
        '
        Me.PAYETextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "PAYE", True))
        Me.PAYETextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAYETextBox.Location = New System.Drawing.Point(108, 46)
        Me.PAYETextBox.Name = "PAYETextBox"
        Me.PAYETextBox.ReadOnly = True
        Me.PAYETextBox.Size = New System.Drawing.Size(164, 20)
        Me.PAYETextBox.TabIndex = 1
        Me.PAYETextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TotalTextBox
        '
        Me.TotalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "Total", True))
        Me.TotalTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TotalTextBox.Location = New System.Drawing.Point(108, 74)
        Me.TotalTextBox.Name = "TotalTextBox"
        Me.TotalTextBox.ReadOnly = True
        Me.TotalTextBox.Size = New System.Drawing.Size(164, 20)
        Me.TotalTextBox.TabIndex = 2
        Me.TotalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(PAYEPaidLabel)
        Me.GroupBox4.Controls.Add(Me.PAYEPaidTextBox)
        Me.GroupBox4.Controls.Add(Me.BalanceTextBox)
        Me.GroupBox4.Controls.Add(BalanceLabel)
        Me.GroupBox4.Controls.Add(AdvancePaidLabel)
        Me.GroupBox4.Controls.Add(Me.AdvancePaidTextBox)
        Me.GroupBox4.Controls.Add(Me.NoticeTextBox)
        Me.GroupBox4.Controls.Add(Me.CompensationTextBox)
        Me.GroupBox4.Controls.Add(CompensationLabel)
        Me.GroupBox4.Controls.Add(NoticeLabel)
        Me.GroupBox4.Location = New System.Drawing.Point(302, 173)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(282, 150)
        Me.GroupBox4.TabIndex = 4
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Other Payments"
        '
        'PAYEPaidTextBox
        '
        Me.PAYEPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "PAYEPaid", True))
        Me.PAYEPaidTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAYEPaidTextBox.Location = New System.Drawing.Point(111, 123)
        Me.PAYEPaidTextBox.Name = "PAYEPaidTextBox"
        Me.PAYEPaidTextBox.Size = New System.Drawing.Size(164, 20)
        Me.PAYEPaidTextBox.TabIndex = 4
        Me.PAYEPaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BalanceTextBox
        '
        Me.BalanceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "Balance", True))
        Me.BalanceTextBox.Location = New System.Drawing.Point(111, 97)
        Me.BalanceTextBox.Name = "BalanceTextBox"
        Me.BalanceTextBox.Size = New System.Drawing.Size(165, 20)
        Me.BalanceTextBox.TabIndex = 3
        Me.BalanceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'AdvancePaidTextBox
        '
        Me.AdvancePaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "AdvancePaid", True))
        Me.AdvancePaidTextBox.Location = New System.Drawing.Point(111, 70)
        Me.AdvancePaidTextBox.Name = "AdvancePaidTextBox"
        Me.AdvancePaidTextBox.Size = New System.Drawing.Size(165, 20)
        Me.AdvancePaidTextBox.TabIndex = 2
        Me.AdvancePaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'NoticeTextBox
        '
        Me.NoticeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "Notice", True))
        Me.NoticeTextBox.Location = New System.Drawing.Point(111, 18)
        Me.NoticeTextBox.Name = "NoticeTextBox"
        Me.NoticeTextBox.Size = New System.Drawing.Size(165, 20)
        Me.NoticeTextBox.TabIndex = 0
        Me.NoticeTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CompensationTextBox
        '
        Me.CompensationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "Compensation", True))
        Me.CompensationTextBox.Location = New System.Drawing.Point(111, 44)
        Me.CompensationTextBox.Name = "CompensationTextBox"
        Me.CompensationTextBox.Size = New System.Drawing.Size(165, 20)
        Me.CompensationTextBox.TabIndex = 1
        Me.CompensationTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(GratuityMonthsLabel)
        Me.GroupBox2.Controls.Add(Me.GratuityTextBox)
        Me.GroupBox2.Controls.Add(GratuityLabel)
        Me.GroupBox2.Controls.Add(Me.GratuityMonthsTextBox)
        Me.GroupBox2.Location = New System.Drawing.Point(302, 91)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(282, 75)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Service Gratuity"
        '
        'GratuityTextBox
        '
        Me.GratuityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "Gratuity", True))
        Me.GratuityTextBox.Location = New System.Drawing.Point(111, 45)
        Me.GratuityTextBox.Name = "GratuityTextBox"
        Me.GratuityTextBox.ReadOnly = True
        Me.GratuityTextBox.Size = New System.Drawing.Size(165, 20)
        Me.GratuityTextBox.TabIndex = 1
        Me.GratuityTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GratuityMonthsTextBox
        '
        Me.GratuityMonthsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "GratuityMonths", True))
        Me.GratuityMonthsTextBox.Location = New System.Drawing.Point(111, 19)
        Me.GratuityMonthsTextBox.Name = "GratuityMonthsTextBox"
        Me.GratuityMonthsTextBox.Size = New System.Drawing.Size(165, 20)
        Me.GratuityMonthsTextBox.TabIndex = 0
        Me.GratuityMonthsTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(LeaveDaysLabel)
        Me.GroupBox3.Controls.Add(Me.LeaveTextBox)
        Me.GroupBox3.Controls.Add(LeaveLabel)
        Me.GroupBox3.Controls.Add(Me.LeaveDaysTextBox)
        Me.GroupBox3.Location = New System.Drawing.Point(302, 7)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(282, 78)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Payment in lieu of Leave"
        '
        'LeaveTextBox
        '
        Me.LeaveTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "Leave", True))
        Me.LeaveTextBox.Location = New System.Drawing.Point(111, 46)
        Me.LeaveTextBox.Name = "LeaveTextBox"
        Me.LeaveTextBox.ReadOnly = True
        Me.LeaveTextBox.Size = New System.Drawing.Size(164, 20)
        Me.LeaveTextBox.TabIndex = 1
        Me.LeaveTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LeaveDaysTextBox
        '
        Me.LeaveDaysTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "LeaveDays", True))
        Me.LeaveDaysTextBox.Location = New System.Drawing.Point(111, 19)
        Me.LeaveDaysTextBox.Name = "LeaveDaysTextBox"
        Me.LeaveDaysTextBox.Size = New System.Drawing.Size(164, 20)
        Me.LeaveDaysTextBox.TabIndex = 0
        Me.LeaveDaysTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(RatePDLabel)
        Me.GroupBox1.Controls.Add(ClosedContractLabel)
        Me.GroupBox1.Controls.Add(Me.ClosedContractCheckBox)
        Me.GroupBox1.Controls.Add(Me.StartDateDateTimePicker)
        Me.GroupBox1.Controls.Add(StartDateLabel)
        Me.GroupBox1.Controls.Add(Me.RatePDTextBox)
        Me.GroupBox1.Controls.Add(EndDateLabel)
        Me.GroupBox1.Controls.Add(Me.BasicPayTextBox)
        Me.GroupBox1.Controls.Add(BasicPayLabel)
        Me.GroupBox1.Controls.Add(Me.EndDateDateTimePicker)
        Me.GroupBox1.Controls.Add(Me.DaysPMTextBox)
        Me.GroupBox1.Controls.Add(Me.LumpsumDateDateTimePicker)
        Me.GroupBox1.Controls.Add(DaysPMLabel)
        Me.GroupBox1.Controls.Add(LumpsumDateLabel)
        Me.GroupBox1.Location = New System.Drawing.Point(9, 116)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(282, 207)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Contract Details"
        '
        'ClosedContractCheckBox
        '
        Me.ClosedContractCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.LumpsumBindingSource, "ClosedContract", True))
        Me.ClosedContractCheckBox.Location = New System.Drawing.Point(108, 126)
        Me.ClosedContractCheckBox.Name = "ClosedContractCheckBox"
        Me.ClosedContractCheckBox.Size = New System.Drawing.Size(16, 24)
        Me.ClosedContractCheckBox.TabIndex = 4
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LumpsumBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Enabled = False
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(108, 102)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(164, 20)
        Me.StartDateDateTimePicker.TabIndex = 3
        '
        'RatePDTextBox
        '
        Me.RatePDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "RatePD", True))
        Me.RatePDTextBox.Location = New System.Drawing.Point(108, 75)
        Me.RatePDTextBox.Name = "RatePDTextBox"
        Me.RatePDTextBox.ReadOnly = True
        Me.RatePDTextBox.Size = New System.Drawing.Size(164, 20)
        Me.RatePDTextBox.TabIndex = 2
        Me.RatePDTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BasicPayTextBox
        '
        Me.BasicPayTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "BasicPay", True))
        Me.BasicPayTextBox.Location = New System.Drawing.Point(108, 23)
        Me.BasicPayTextBox.Name = "BasicPayTextBox"
        Me.BasicPayTextBox.Size = New System.Drawing.Size(164, 20)
        Me.BasicPayTextBox.TabIndex = 0
        Me.BasicPayTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LumpsumBindingSource, "EndDate", True))
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(108, 153)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(164, 20)
        Me.EndDateDateTimePicker.TabIndex = 5
        '
        'DaysPMTextBox
        '
        Me.DaysPMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.LumpsumBindingSource, "DaysPM", True))
        Me.DaysPMTextBox.Location = New System.Drawing.Point(108, 49)
        Me.DaysPMTextBox.Name = "DaysPMTextBox"
        Me.DaysPMTextBox.Size = New System.Drawing.Size(164, 20)
        Me.DaysPMTextBox.TabIndex = 1
        Me.DaysPMTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LumpsumDateDateTimePicker
        '
        Me.LumpsumDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.LumpsumBindingSource, "LumpsumDate", True))
        Me.LumpsumDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.LumpsumDateDateTimePicker.Location = New System.Drawing.Point(108, 180)
        Me.LumpsumDateDateTimePicker.Name = "LumpsumDateDateTimePicker"
        Me.LumpsumDateDateTimePicker.Size = New System.Drawing.Size(164, 20)
        Me.LumpsumDateDateTimePicker.TabIndex = 6
        '
        'EmpLumpsum
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(756, 630)
        Me.Controls.Add(Me.EmpLumpsumDetailDataGridView)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpLumpsum"
        Me.Text = " Employee Lumpsum"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LumpsumBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLumpsumDetailBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LeaveBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLumpsumDetailDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents LumpsumBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLumpsumDetailBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayslipItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpSalaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ConstantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents AdvancesTableAdapter As MainDataSetTableAdapters.AdvancesTableAdapter
    Friend WithEvents EmpLumpsumTableAdapter As MainDataSetTableAdapters.EmpLumpsumTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents EmpLumpsumDetailTableAdapter As MainDataSetTableAdapters.EmpLumpsumDetailTableAdapter
    Friend WithEvents PayslipItemsTableAdapter As MainDataSetTableAdapters.PayslipItemsTableAdapter
    Friend WithEvents EmpLeaveTableAdapter As MainDataSetTableAdapters.EmpLeaveTableAdapter
    Friend WithEvents EmpSalaryTableAdapter As MainDataSetTableAdapters.EmpSalaryTableAdapter
    Friend WithEvents ConstantTableAdapter As MainDataSetTableAdapters.ConstantTableAdapter
    Friend WithEvents EmpLumpsumDetailDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents nEmpLumpsumDetailID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nEmpLumpsumID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nTaxYear As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents nTaxableIncome As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nPAYESubmitted As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nLumpsumIncome As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nNewTaxable As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nNewPAYE As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents nPersonalRelief As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NetPAYE As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents PreviewButton As System.Windows.Forms.Button
    Friend WithEvents ComputeButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents ClosedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents LumpsumIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PAYETextBox As System.Windows.Forms.TextBox
    Friend WithEvents TotalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents PAYEPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BalanceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AdvancePaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NoticeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CompensationTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GratuityTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GratuityMonthsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents LeaveTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LeaveDaysTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ClosedContractCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents RatePDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BasicPayTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DaysPMTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LumpsumDateDateTimePicker As System.Windows.Forms.DateTimePicker
End Class
