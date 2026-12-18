<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpPensionDialog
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
        Dim EmpPensionIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim PayeeIDLabel As System.Windows.Forms.Label
        Dim EndDateLabel As System.Windows.Forms.Label
        Dim StartDateLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim RegisteredLabel As System.Windows.Forms.Label
        Dim PremiumPMLabel As System.Windows.Forms.Label
        Dim EmployerPaidLabel As System.Windows.Forms.Label
        Dim PensionNoLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpPensionDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.EmpPensionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPensionTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPensionTableAdapter()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.EmpPensionIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.RegisteredCheckBox = New System.Windows.Forms.CheckBox()
        Me.EmployerPaidCheckBox = New System.Windows.Forms.CheckBox()
        Me.AddPayeeButton = New System.Windows.Forms.Button()
        Me.PayeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PremiumPMTextBox = New System.Windows.Forms.TextBox()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.PensionNoTextBox = New System.Windows.Forms.TextBox()
        EmpPensionIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        PayeeIDLabel = New System.Windows.Forms.Label()
        EndDateLabel = New System.Windows.Forms.Label()
        StartDateLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        RegisteredLabel = New System.Windows.Forms.Label()
        PremiumPMLabel = New System.Windows.Forms.Label()
        EmployerPaidLabel = New System.Windows.Forms.Label()
        PensionNoLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'EmpPensionIDLabel
        '
        EmpPensionIDLabel.AutoSize = True
        EmpPensionIDLabel.Location = New System.Drawing.Point(9, 61)
        EmpPensionIDLabel.Name = "EmpPensionIDLabel"
        EmpPensionIDLabel.Size = New System.Drawing.Size(62, 13)
        EmpPensionIDLabel.TabIndex = 0
        EmpPensionIDLabel.Text = "Pension ID:"
        EmpPensionIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(9, 152)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 10
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'PayeeIDLabel
        '
        PayeeIDLabel.AutoSize = True
        PayeeIDLabel.Location = New System.Drawing.Point(8, 69)
        PayeeIDLabel.Name = "PayeeIDLabel"
        PayeeIDLabel.Size = New System.Drawing.Size(43, 13)
        PayeeIDLabel.TabIndex = 30
        PayeeIDLabel.Text = "Payee :"
        '
        'EndDateLabel
        '
        EndDateLabel.AutoSize = True
        EndDateLabel.Location = New System.Drawing.Point(8, 174)
        EndDateLabel.Name = "EndDateLabel"
        EndDateLabel.Size = New System.Drawing.Size(55, 13)
        EndDateLabel.TabIndex = 13
        EndDateLabel.Text = "End Date:"
        '
        'StartDateLabel
        '
        StartDateLabel.AutoSize = True
        StartDateLabel.Location = New System.Drawing.Point(8, 148)
        StartDateLabel.Name = "StartDateLabel"
        StartDateLabel.Size = New System.Drawing.Size(58, 13)
        StartDateLabel.TabIndex = 12
        StartDateLabel.Text = "Start Date:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(8, 15)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(56, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee:"
        '
        'RegisteredLabel
        '
        RegisteredLabel.AutoSize = True
        RegisteredLabel.Location = New System.Drawing.Point(8, 95)
        RegisteredLabel.Name = "RegisteredLabel"
        RegisteredLabel.Size = New System.Drawing.Size(61, 13)
        RegisteredLabel.TabIndex = 4
        RegisteredLabel.Text = "Registered:"
        '
        'PremiumPMLabel
        '
        PremiumPMLabel.AutoSize = True
        PremiumPMLabel.Location = New System.Drawing.Point(8, 121)
        PremiumPMLabel.Name = "PremiumPMLabel"
        PremiumPMLabel.Size = New System.Drawing.Size(69, 13)
        PremiumPMLabel.TabIndex = 6
        PremiumPMLabel.Text = "Premium PM:"
        '
        'EmployerPaidLabel
        '
        EmployerPaidLabel.AutoSize = True
        EmployerPaidLabel.Location = New System.Drawing.Point(8, 198)
        EmployerPaidLabel.Name = "EmployerPaidLabel"
        EmployerPaidLabel.Size = New System.Drawing.Size(77, 13)
        EmployerPaidLabel.TabIndex = 32
        EmployerPaidLabel.Text = "Employer Paid:"
        '
        'PensionNoLabel
        '
        PensionNoLabel.AutoSize = True
        PensionNoLabel.Location = New System.Drawing.Point(8, 42)
        PensionNoLabel.Name = "PensionNoLabel"
        PensionNoLabel.Size = New System.Drawing.Size(65, 13)
        PensionNoLabel.TabIndex = 34
        PensionNoLabel.Text = "Pension No:"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "Employee"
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
        'EmpPensionBindingSource
        '
        Me.EmpPensionBindingSource.DataMember = "EmpPension"
        Me.EmpPensionBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPensionTableAdapter
        '
        Me.EmpPensionTableAdapter.ClearBeforeFill = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(12, 117)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 34
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'EmpPensionIDTextBox
        '
        Me.EmpPensionIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPensionBindingSource, "EmpPensionID", True))
        Me.EmpPensionIDTextBox.Location = New System.Drawing.Point(12, 77)
        Me.EmpPensionIDTextBox.Name = "EmpPensionIDTextBox"
        Me.EmpPensionIDTextBox.Size = New System.Drawing.Size(43, 20)
        Me.EmpPensionIDTextBox.TabIndex = 1
        Me.EmpPensionIDTextBox.Visible = False
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(12, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(12, 293)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpPensionBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(12, 168)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(71, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 11
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'RegisteredCheckBox
        '
        Me.RegisteredCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpPensionBindingSource, "Registered", True))
        Me.RegisteredCheckBox.Location = New System.Drawing.Point(88, 90)
        Me.RegisteredCheckBox.Name = "RegisteredCheckBox"
        Me.RegisteredCheckBox.Size = New System.Drawing.Size(15, 24)
        Me.RegisteredCheckBox.TabIndex = 34
        Me.RegisteredCheckBox.UseVisualStyleBackColor = True
        '
        'EmployerPaidCheckBox
        '
        Me.EmployerPaidCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpPensionBindingSource, "EmployerPaid", True))
        Me.EmployerPaidCheckBox.Location = New System.Drawing.Point(92, 193)
        Me.EmployerPaidCheckBox.Name = "EmployerPaidCheckBox"
        Me.EmployerPaidCheckBox.Size = New System.Drawing.Size(20, 24)
        Me.EmployerPaidCheckBox.TabIndex = 33
        '
        'AddPayeeButton
        '
        Me.AddPayeeButton.Location = New System.Drawing.Point(347, 65)
        Me.AddPayeeButton.Name = "AddPayeeButton"
        Me.AddPayeeButton.Size = New System.Drawing.Size(21, 21)
        Me.AddPayeeButton.TabIndex = 32
        Me.AddPayeeButton.Text = "+"
        Me.AddPayeeButton.UseVisualStyleBackColor = True
        '
        'PayeeIDComboBox
        '
        Me.PayeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpPensionBindingSource, "PayeeID", True))
        Me.PayeeIDComboBox.DataSource = Me.EmpPayeeBindingSource
        Me.PayeeIDComboBox.DisplayMember = "Surname"
        Me.PayeeIDComboBox.FormattingEnabled = True
        Me.PayeeIDComboBox.Location = New System.Drawing.Point(88, 65)
        Me.PayeeIDComboBox.Name = "PayeeIDComboBox"
        Me.PayeeIDComboBox.Size = New System.Drawing.Size(257, 21)
        Me.PayeeIDComboBox.TabIndex = 1
        Me.PayeeIDComboBox.ValueMember = "EmployeeID"
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpPensionBindingSource, "EndDate", True))
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(88, 170)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(280, 20)
        Me.EndDateDateTimePicker.TabIndex = 5
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpPensionBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(88, 144)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(280, 20)
        Me.StartDateDateTimePicker.TabIndex = 4
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpPensionBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(88, 12)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(280, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'PremiumPMTextBox
        '
        Me.PremiumPMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPensionBindingSource, "PremiumPM", True))
        Me.PremiumPMTextBox.Location = New System.Drawing.Point(88, 118)
        Me.PremiumPMTextBox.Name = "PremiumPMTextBox"
        Me.PremiumPMTextBox.Size = New System.Drawing.Size(280, 20)
        Me.PremiumPMTextBox.TabIndex = 3
        Me.PremiumPMTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AdvancesTableAdapter = Nothing
        Me.TableAdapterManager.AnnDetailsTableAdapter = Nothing
        Me.TableAdapterManager.AnniversaryTableAdapter = Nothing
        Me.TableAdapterManager.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BankListTableAdapter = Nothing
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager.CalendarYearTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.ConstantTableAdapter = Nothing
        Me.TableAdapterManager.CountryTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailTableAdapter = Nothing
        Me.TableAdapterManager.EmpAllowancesTableAdapter = Nothing
        Me.TableAdapterManager.EmpAllowTypeTableAdapter = Nothing
        Me.TableAdapterManager.EmpCarTableAdapter = Nothing
        Me.TableAdapterManager.EmpCategoryTableAdapter = Nothing
        Me.TableAdapterManager.EmpDeductionsTableAdapter = Nothing
        Me.TableAdapterManager.EmpDependantTableAdapter = Nothing
        Me.TableAdapterManager.EmpEducInsureTableAdapter = Nothing
        Me.TableAdapterManager.EmpFeesTableAdapter = Nothing
        Me.TableAdapterManager.EmpFurnitureTableAdapter = Nothing
        Me.TableAdapterManager.EmpHELBTableAdapter = Nothing
        Me.TableAdapterManager.EmpHOSPTableAdapter = Nothing
        Me.TableAdapterManager.EmpHousingTableAdapter = Nothing
        Me.TableAdapterManager.EmpIntRateTableAdapter = Nothing
        Me.TableAdapterManager.EmpLeaveDaysTableAdapter = Nothing
        Me.TableAdapterManager.EmpLeaveTableAdapter = Nothing
        Me.TableAdapterManager.EmpLifeInsureTableAdapter = Nothing
        Me.TableAdapterManager.EmpLoanTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeBankTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeProjectTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeTableAdapter = Me.EmployeeTableAdapter
        Me.TableAdapterManager.EmpLumpsumDetailTableAdapter = Nothing
        Me.TableAdapterManager.EmpLumpsumTableAdapter = Nothing
        Me.TableAdapterManager.EmpMedicalTableAdapter = Nothing
        Me.TableAdapterManager.EmpOwnerOccupiedTableAdapter = Nothing
        Me.TableAdapterManager.EmpPayeeTableAdapter = Me.EmpPayeeTableAdapter
        Me.TableAdapterManager.EmpPensionTableAdapter = Me.EmpPensionTableAdapter
        Me.TableAdapterManager.EmpSACCOTableAdapter = Nothing
        Me.TableAdapterManager.EmpSalaryTableAdapter = Nothing
        Me.TableAdapterManager.EmpScaleTableAdapter = Nothing
        Me.TableAdapterManager.EmpTerminateTableAdapter = Nothing
        Me.TableAdapterManager.EmpTimeSheetTableAdapter = Nothing
        Me.TableAdapterManager.FrequencyTableAdapter = Nothing
        Me.TableAdapterManager.FYEndTableAdapter = Nothing
        Me.TableAdapterManager.h_AssignmentStatusTableAdapter = Nothing
        Me.TableAdapterManager.h_AssignmentTableAdapter = Nothing
        Me.TableAdapterManager.h_AssignmentTypeTableAdapter = Nothing
        Me.TableAdapterManager.h_DisciplineStageTableAdapter = Nothing
        Me.TableAdapterManager.h_DisciplineTableAdapter = Nothing
        Me.TableAdapterManager.h_EmpAssignmentTableAdapter = Nothing
        Me.TableAdapterManager.h_EmployeeItemTableAdapter = Nothing
        Me.TableAdapterManager.h_InterviewTableAdapter = Nothing
        Me.TableAdapterManager.h_LeaveApplicationTableAdapter = Nothing
        Me.TableAdapterManager.h_LeaveStatusTableAdapter = Nothing
        Me.TableAdapterManager.h_LeaveTypesTableAdapter = Nothing
        Me.TableAdapterManager.h_TerminateTableAdapter = Nothing
        Me.TableAdapterManager.h_TerminationTableAdapter = Nothing
        Me.TableAdapterManager.h_VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.h_VacancyTableAdapter = Nothing
        Me.TableAdapterManager.IntervalsTableAdapter = Nothing
        Me.TableAdapterManager.ItemGroupTableAdapter = Nothing
        Me.TableAdapterManager.ItemsTableAdapter = Nothing
        Me.TableAdapterManager.ItemTypesTableAdapter = Nothing
        Me.TableAdapterManager.JournalBSTableAdapter = Nothing
        Me.TableAdapterManager.JournalPLTableAdapter = Nothing
        Me.TableAdapterManager.JournalTableAdapter = Nothing
        Me.TableAdapterManager.JTableNameTableAdapter = Nothing
        Me.TableAdapterManager.LeaseAgreementTableAdapter = Nothing
        Me.TableAdapterManager.LetterTableAdapter = Nothing
        Me.TableAdapterManager.LoginsTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemTypeIDTableAdapter = Nothing
        Me.TableAdapterManager.PayrollMonthTableAdapter = Nothing
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager.PayslipItemsTableAdapter = Nothing
        Me.TableAdapterManager.PaySlipTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Nothing
        Me.TableAdapterManager.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager.QualificationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager.ReminderActionsTableAdapter = Nothing
        Me.TableAdapterManager.RemindersTableAdapter = Nothing
        Me.TableAdapterManager.RemindRetireTableAdapter = Nothing
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager.smsTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
        Me.TableAdapterManager.testTableAdapter = Nothing
        Me.TableAdapterManager.TitleTableAdapter = Nothing
        Me.TableAdapterManager.TransTypeTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = ChurchManagement.MainDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserAppFunctionsTableAdapter = Nothing
        Me.TableAdapterManager.UserBankingTableAdapter = Nothing
        Me.TableAdapterManager.UserCoInfoTableAdapter = Nothing
        Me.TableAdapterManager.UserFinancialsTableAdapter = Nothing
        Me.TableAdapterManager.UserModulesTableAdapter = Nothing
        Me.TableAdapterManager.UserPaymentTableAdapter = Nothing
        Me.TableAdapterManager.UserRecordsTableAdapter = Nothing
        Me.TableAdapterManager.UserRegistrationTableAdapter = Nothing
        Me.TableAdapterManager.UserRoleTableAdapter = Nothing
        Me.TableAdapterManager.UserSellerTableAdapter = Nothing
        Me.TableAdapterManager.UsersTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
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
        Me.SplitContainer2.Panel1.Controls.Add(PensionNoLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PensionNoTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RegisteredCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(EmployerPaidLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PremiumPMTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployerPaidCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(PremiumPMLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddPayeeButton)
        Me.SplitContainer2.Panel1.Controls.Add(RegisteredLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PayeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(PayeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(EndDateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(StartDateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(EmpPensionIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.EmpPensionIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(606, 327)
        Me.SplitContainer2.SplitterDistance = 502
        Me.SplitContainer2.TabIndex = 25
        '
        'PensionNoTextBox
        '
        Me.PensionNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPensionBindingSource, "PensionNo", True))
        Me.PensionNoTextBox.Location = New System.Drawing.Point(88, 39)
        Me.PensionNoTextBox.Name = "PensionNoTextBox"
        Me.PensionNoTextBox.Size = New System.Drawing.Size(280, 20)
        Me.PensionNoTextBox.TabIndex = 35
        '
        'EmpPensionDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(606, 327)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpPensionDialog"
        Me.Text = " Employee Pension Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpPensionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPensionTableAdapter As MainDataSetTableAdapters.EmpPensionTableAdapter
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents EmpPensionIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AddPayeeButton As System.Windows.Forms.Button
    Friend WithEvents PayeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PremiumPMTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployerPaidCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents RegisteredCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents PensionNoTextBox As System.Windows.Forms.TextBox
End Class
