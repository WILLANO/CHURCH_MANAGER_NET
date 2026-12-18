<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpHELBDialog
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
        Dim RepaymentpmLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim UniversityLabel As System.Windows.Forms.Label
        Dim StartYearLabel As System.Windows.Forms.Label
        Dim EndYearLabel As System.Windows.Forms.Label
        Dim LoanBalLabel As System.Windows.Forms.Label
        Dim AmtPaidLabel As System.Windows.Forms.Label
        Dim HELBIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim HELBNoLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpHELBDialog))
        Me.EndYearDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmpHELBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.StartYearDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RepaymentpmTextBox = New System.Windows.Forms.TextBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.UniversityTextBox = New System.Windows.Forms.TextBox()
        Me.LoanBalTextBox = New System.Windows.Forms.TextBox()
        Me.AmtPaidTextBox = New System.Windows.Forms.TextBox()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.ConstantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.HELBIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedTextBox = New System.Windows.Forms.TextBox()
        Me.EmpHELBTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHELBTableAdapter()
        Me.ConstantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ConstantTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.HELBNoTextBox = New System.Windows.Forms.TextBox()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        RepaymentpmLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        UniversityLabel = New System.Windows.Forms.Label()
        StartYearLabel = New System.Windows.Forms.Label()
        EndYearLabel = New System.Windows.Forms.Label()
        LoanBalLabel = New System.Windows.Forms.Label()
        AmtPaidLabel = New System.Windows.Forms.Label()
        HELBIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        HELBNoLabel = New System.Windows.Forms.Label()
        CType(Me.EmpHELBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'RepaymentpmLabel
        '
        RepaymentpmLabel.AutoSize = True
        RepaymentpmLabel.Location = New System.Drawing.Point(8, 172)
        RepaymentpmLabel.Name = "RepaymentpmLabel"
        RepaymentpmLabel.Size = New System.Drawing.Size(83, 13)
        RepaymentpmLabel.TabIndex = 36
        RepaymentpmLabel.Text = "Repayment PM:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(8, 15)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(56, 13)
        EmployeeIDLabel.TabIndex = 23
        EmployeeIDLabel.Text = "Employee:"
        '
        'UniversityLabel
        '
        UniversityLabel.AutoSize = True
        UniversityLabel.Location = New System.Drawing.Point(8, 68)
        UniversityLabel.Name = "UniversityLabel"
        UniversityLabel.Size = New System.Drawing.Size(56, 13)
        UniversityLabel.TabIndex = 24
        UniversityLabel.Text = "University:"
        '
        'StartYearLabel
        '
        StartYearLabel.AutoSize = True
        StartYearLabel.Location = New System.Drawing.Point(8, 94)
        StartYearLabel.Name = "StartYearLabel"
        StartYearLabel.Size = New System.Drawing.Size(57, 13)
        StartYearLabel.TabIndex = 26
        StartYearLabel.Text = "Start Year:"
        '
        'EndYearLabel
        '
        EndYearLabel.AutoSize = True
        EndYearLabel.Location = New System.Drawing.Point(8, 120)
        EndYearLabel.Name = "EndYearLabel"
        EndYearLabel.Size = New System.Drawing.Size(54, 13)
        EndYearLabel.TabIndex = 27
        EndYearLabel.Text = "End Year:"
        '
        'LoanBalLabel
        '
        LoanBalLabel.AutoSize = True
        LoanBalLabel.Location = New System.Drawing.Point(8, 146)
        LoanBalLabel.Name = "LoanBalLabel"
        LoanBalLabel.Size = New System.Drawing.Size(115, 13)
        LoanBalLabel.TabIndex = 28
        LoanBalLabel.Text = "Starting Loan Balance:"
        '
        'AmtPaidLabel
        '
        AmtPaidLabel.AutoSize = True
        AmtPaidLabel.Location = New System.Drawing.Point(8, 198)
        AmtPaidLabel.Name = "AmtPaidLabel"
        AmtPaidLabel.Size = New System.Drawing.Size(85, 13)
        AmtPaidLabel.TabIndex = 30
        AmtPaidLabel.Text = "Amt Paid todate:"
        '
        'HELBIDLabel
        '
        HELBIDLabel.AutoSize = True
        HELBIDLabel.Location = New System.Drawing.Point(20, 46)
        HELBIDLabel.Name = "HELBIDLabel"
        HELBIDLabel.Size = New System.Drawing.Size(49, 13)
        HELBIDLabel.TabIndex = 21
        HELBIDLabel.Text = "HELBID:"
        HELBIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(7, 138)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 32
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'HELBNoLabel
        '
        HELBNoLabel.AutoSize = True
        HELBNoLabel.Location = New System.Drawing.Point(8, 46)
        HELBNoLabel.Name = "HELBNoLabel"
        HELBNoLabel.Size = New System.Drawing.Size(55, 13)
        HELBNoLabel.TabIndex = 36
        HELBNoLabel.Text = "HELB No:"
        '
        'EndYearDateTimePicker
        '
        Me.EndYearDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpHELBBindingSource, "EndYear", True))
        Me.EndYearDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndYearDateTimePicker.Location = New System.Drawing.Point(129, 116)
        Me.EndYearDateTimePicker.Name = "EndYearDateTimePicker"
        Me.EndYearDateTimePicker.Size = New System.Drawing.Size(301, 20)
        Me.EndYearDateTimePicker.TabIndex = 3
        '
        'EmpHELBBindingSource
        '
        Me.EmpHELBBindingSource.DataMember = "EmpHELB"
        Me.EmpHELBBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'StartYearDateTimePicker
        '
        Me.StartYearDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpHELBBindingSource, "StartYear", True))
        Me.StartYearDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartYearDateTimePicker.Location = New System.Drawing.Point(129, 90)
        Me.StartYearDateTimePicker.Name = "StartYearDateTimePicker"
        Me.StartYearDateTimePicker.Size = New System.Drawing.Size(301, 20)
        Me.StartYearDateTimePicker.TabIndex = 2
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpHELBBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(129, 12)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(301, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'RepaymentpmTextBox
        '
        Me.RepaymentpmTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpHELBBindingSource, "Repaymentpm", True))
        Me.RepaymentpmTextBox.Location = New System.Drawing.Point(129, 169)
        Me.RepaymentpmTextBox.Name = "RepaymentpmTextBox"
        Me.RepaymentpmTextBox.Size = New System.Drawing.Size(301, 20)
        Me.RepaymentpmTextBox.TabIndex = 5
        Me.RepaymentpmTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(10, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(10, 213)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'UniversityTextBox
        '
        Me.UniversityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpHELBBindingSource, "University", True))
        Me.UniversityTextBox.Location = New System.Drawing.Point(129, 65)
        Me.UniversityTextBox.Name = "UniversityTextBox"
        Me.UniversityTextBox.Size = New System.Drawing.Size(301, 20)
        Me.UniversityTextBox.TabIndex = 1
        '
        'LoanBalTextBox
        '
        Me.LoanBalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpHELBBindingSource, "LoanBal", True))
        Me.LoanBalTextBox.Location = New System.Drawing.Point(129, 143)
        Me.LoanBalTextBox.Name = "LoanBalTextBox"
        Me.LoanBalTextBox.Size = New System.Drawing.Size(301, 20)
        Me.LoanBalTextBox.TabIndex = 4
        Me.LoanBalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'AmtPaidTextBox
        '
        Me.AmtPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpHELBBindingSource, "AmtPaid", True))
        Me.AmtPaidTextBox.Location = New System.Drawing.Point(129, 195)
        Me.AmtPaidTextBox.Name = "AmtPaidTextBox"
        Me.AmtPaidTextBox.ReadOnly = True
        Me.AmtPaidTextBox.Size = New System.Drawing.Size(301, 20)
        Me.AmtPaidTextBox.TabIndex = 6
        Me.AmtPaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(16, 104)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 34
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'ConstantBindingSource
        '
        Me.ConstantBindingSource.DataMember = "Constant"
        Me.ConstantBindingSource.DataSource = Me.MyDataSet
        '
        'HELBIDTextBox
        '
        Me.HELBIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpHELBBindingSource, "HELBID", True))
        Me.HELBIDTextBox.Location = New System.Drawing.Point(23, 64)
        Me.HELBIDTextBox.Name = "HELBIDTextBox"
        Me.HELBIDTextBox.Size = New System.Drawing.Size(46, 20)
        Me.HELBIDTextBox.TabIndex = 22
        Me.HELBIDTextBox.Visible = False
        '
        'LastUpdatedTextBox
        '
        Me.LastUpdatedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpHELBBindingSource, "LastUpdated", True))
        Me.LastUpdatedTextBox.Location = New System.Drawing.Point(10, 154)
        Me.LastUpdatedTextBox.Name = "LastUpdatedTextBox"
        Me.LastUpdatedTextBox.Size = New System.Drawing.Size(75, 20)
        Me.LastUpdatedTextBox.TabIndex = 33
        Me.LastUpdatedTextBox.Visible = False
        '
        'EmpHELBTableAdapter
        '
        Me.EmpHELBTableAdapter.ClearBeforeFill = True
        '
        'ConstantTableAdapter
        '
        Me.ConstantTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(HELBNoLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.HELBNoTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(RepaymentpmLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RepaymentpmTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AmtPaidTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EndYearDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(AmtPaidLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.StartYearDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LoanBalTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(LoanBalLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EndYearLabel)
        Me.SplitContainer2.Panel1.Controls.Add(UniversityLabel)
        Me.SplitContainer2.Panel1.Controls.Add(StartYearLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.UniversityTextBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(HELBIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.HELBIDTextBox)
        Me.SplitContainer2.Size = New System.Drawing.Size(609, 251)
        Me.SplitContainer2.SplitterDistance = 505
        Me.SplitContainer2.TabIndex = 25
        '
        'HELBNoTextBox
        '
        Me.HELBNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpHELBBindingSource, "HELBNo", True))
        Me.HELBNoTextBox.Location = New System.Drawing.Point(129, 39)
        Me.HELBNoTextBox.Name = "HELBNoTextBox"
        Me.HELBNoTextBox.Size = New System.Drawing.Size(301, 20)
        Me.HELBNoTextBox.TabIndex = 37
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
        Me.TableAdapterManager.ConstantTableAdapter = Me.ConstantTableAdapter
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
        Me.TableAdapterManager.EmpHELBTableAdapter = Me.EmpHELBTableAdapter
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
        Me.TableAdapterManager.EmpPayeeTableAdapter = Nothing
        Me.TableAdapterManager.EmpPensionTableAdapter = Nothing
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
        'EmpHELBDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(609, 251)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpHELBDialog"
        Me.Text = "HELB Details"
        CType(Me.EmpHELBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents EndYearDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents StartYearDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpHELBBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RepaymentpmTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents UniversityTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LoanBalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AmtPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ConstantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents HELBIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpHELBTableAdapter As MainDataSetTableAdapters.EmpHELBTableAdapter
    Friend WithEvents ConstantTableAdapter As MainDataSetTableAdapters.ConstantTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents HELBNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
End Class
