<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpEducInsureDialog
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
        Dim RegisteredLabel As System.Windows.Forms.Label
        Dim InsurerLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim StartDateLabel As System.Windows.Forms.Label
        Dim EndDateLabel As System.Windows.Forms.Label
        Dim PremiumpmLabel As System.Windows.Forms.Label
        Dim EmpEducInsureIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim EducInsNoLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpEducInsureDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.EmpEducInsureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpEducInsureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpEducInsureTableAdapter()
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.AddPayeeButton = New System.Windows.Forms.Button()
        Me.PayeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.RegisteredCheckBox = New System.Windows.Forms.CheckBox()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.PremiumpmTextBox = New System.Windows.Forms.TextBox()
        Me.EmpEducInsureIDTextBox = New System.Windows.Forms.TextBox()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.EducInsNoTextBox = New System.Windows.Forms.TextBox()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        RegisteredLabel = New System.Windows.Forms.Label()
        InsurerLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        StartDateLabel = New System.Windows.Forms.Label()
        EndDateLabel = New System.Windows.Forms.Label()
        PremiumpmLabel = New System.Windows.Forms.Label()
        EmpEducInsureIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        EducInsNoLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'RegisteredLabel
        '
        RegisteredLabel.AutoSize = True
        RegisteredLabel.Location = New System.Drawing.Point(10, 97)
        RegisteredLabel.Name = "RegisteredLabel"
        RegisteredLabel.Size = New System.Drawing.Size(56, 13)
        RegisteredLabel.TabIndex = 15
        RegisteredLabel.Text = "registered:"
        '
        'InsurerLabel
        '
        InsurerLabel.AutoSize = True
        InsurerLabel.Location = New System.Drawing.Point(10, 67)
        InsurerLabel.Name = "InsurerLabel"
        InsurerLabel.Size = New System.Drawing.Size(42, 13)
        InsurerLabel.TabIndex = 14
        InsurerLabel.Text = "Insurer:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(10, 13)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee :"
        '
        'StartDateLabel
        '
        StartDateLabel.AutoSize = True
        StartDateLabel.Location = New System.Drawing.Point(10, 152)
        StartDateLabel.Name = "StartDateLabel"
        StartDateLabel.Size = New System.Drawing.Size(58, 13)
        StartDateLabel.TabIndex = 6
        StartDateLabel.Text = "Start Date:"
        '
        'EndDateLabel
        '
        EndDateLabel.AutoSize = True
        EndDateLabel.Location = New System.Drawing.Point(10, 178)
        EndDateLabel.Name = "EndDateLabel"
        EndDateLabel.Size = New System.Drawing.Size(55, 13)
        EndDateLabel.TabIndex = 8
        EndDateLabel.Text = "End Date:"
        '
        'PremiumpmLabel
        '
        PremiumpmLabel.AutoSize = True
        PremiumpmLabel.Location = New System.Drawing.Point(10, 125)
        PremiumpmLabel.Name = "PremiumpmLabel"
        PremiumpmLabel.Size = New System.Drawing.Size(64, 13)
        PremiumpmLabel.TabIndex = 10
        PremiumpmLabel.Text = "Premiumpm:"
        '
        'EmpEducInsureIDLabel
        '
        EmpEducInsureIDLabel.AutoSize = True
        EmpEducInsureIDLabel.Location = New System.Drawing.Point(16, 57)
        EmpEducInsureIDLabel.Name = "EmpEducInsureIDLabel"
        EmpEducInsureIDLabel.Size = New System.Drawing.Size(70, 13)
        EmpEducInsureIDLabel.TabIndex = 0
        EmpEducInsureIDLabel.Text = "Emp EducID:"
        EmpEducInsureIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(10, 133)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 12
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'EducInsNoLabel
        '
        EducInsNoLabel.AutoSize = True
        EducInsNoLabel.Location = New System.Drawing.Point(10, 40)
        EducInsNoLabel.Name = "EducInsNoLabel"
        EducInsNoLabel.Size = New System.Drawing.Size(74, 13)
        EducInsNoLabel.TabIndex = 23
        EducInsNoLabel.Text = "Insurance No:"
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
        'EmpEducInsureBindingSource
        '
        Me.EmpEducInsureBindingSource.DataMember = "EmpEducInsure"
        Me.EmpEducInsureBindingSource.DataSource = Me.MyDataSet
        '
        'EmpEducInsureTableAdapter
        '
        Me.EmpEducInsureTableAdapter.ClearBeforeFill = True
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
        'AddPayeeButton
        '
        Me.AddPayeeButton.Location = New System.Drawing.Point(359, 63)
        Me.AddPayeeButton.Name = "AddPayeeButton"
        Me.AddPayeeButton.Size = New System.Drawing.Size(21, 21)
        Me.AddPayeeButton.TabIndex = 23
        Me.AddPayeeButton.Text = "+"
        Me.AddPayeeButton.UseVisualStyleBackColor = True
        '
        'PayeeIDComboBox
        '
        Me.PayeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpEducInsureBindingSource, "PayeeID", True))
        Me.PayeeIDComboBox.DataSource = Me.EmpPayeeBindingSource
        Me.PayeeIDComboBox.DisplayMember = "Surname"
        Me.PayeeIDComboBox.FormattingEnabled = True
        Me.PayeeIDComboBox.Location = New System.Drawing.Point(90, 63)
        Me.PayeeIDComboBox.Name = "PayeeIDComboBox"
        Me.PayeeIDComboBox.Size = New System.Drawing.Size(266, 21)
        Me.PayeeIDComboBox.TabIndex = 1
        Me.PayeeIDComboBox.ValueMember = "EmployeeID"
        '
        'RegisteredCheckBox
        '
        Me.RegisteredCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpEducInsureBindingSource, "registered", True))
        Me.RegisteredCheckBox.Location = New System.Drawing.Point(90, 92)
        Me.RegisteredCheckBox.Name = "RegisteredCheckBox"
        Me.RegisteredCheckBox.Size = New System.Drawing.Size(15, 24)
        Me.RegisteredCheckBox.TabIndex = 2
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpEducInsureBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(90, 10)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(290, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpEducInsureBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(90, 148)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(290, 20)
        Me.StartDateDateTimePicker.TabIndex = 4
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpEducInsureBindingSource, "EndDate", True))
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(90, 174)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(290, 20)
        Me.EndDateDateTimePicker.TabIndex = 5
        '
        'PremiumpmTextBox
        '
        Me.PremiumpmTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpEducInsureBindingSource, "Premiumpm", True))
        Me.PremiumpmTextBox.Location = New System.Drawing.Point(90, 122)
        Me.PremiumpmTextBox.Name = "PremiumpmTextBox"
        Me.PremiumpmTextBox.Size = New System.Drawing.Size(290, 20)
        Me.PremiumpmTextBox.TabIndex = 3
        Me.PremiumpmTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EmpEducInsureIDTextBox
        '
        Me.EmpEducInsureIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpEducInsureBindingSource, "EmpEducInsureID", True))
        Me.EmpEducInsureIDTextBox.Location = New System.Drawing.Point(11, 73)
        Me.EmpEducInsureIDTextBox.Name = "EmpEducInsureIDTextBox"
        Me.EmpEducInsureIDTextBox.Size = New System.Drawing.Size(53, 20)
        Me.EmpEducInsureIDTextBox.TabIndex = 1
        Me.EmpEducInsureIDTextBox.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(11, 99)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 2
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(11, 271)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(11, 8)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpEducInsureBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(7, 149)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(83, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 13
        Me.LastUpdatedDateTimePicker.Visible = False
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
        Me.SplitContainer2.Panel1.Controls.Add(EducInsNoLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EducInsNoTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddPayeeButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PayeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PremiumpmTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(RegisteredLabel)
        Me.SplitContainer2.Panel1.Controls.Add(PremiumpmLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RegisteredCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(InsurerLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EndDateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(StartDateLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(EmpEducInsureIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.EmpEducInsureIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(509, 306)
        Me.SplitContainer2.SplitterDistance = 405
        Me.SplitContainer2.TabIndex = 25
        '
        'EducInsNoTextBox
        '
        Me.EducInsNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpEducInsureBindingSource, "EducInsNo", True))
        Me.EducInsNoTextBox.Location = New System.Drawing.Point(90, 37)
        Me.EducInsNoTextBox.Name = "EducInsNoTextBox"
        Me.EducInsNoTextBox.Size = New System.Drawing.Size(290, 20)
        Me.EducInsNoTextBox.TabIndex = 24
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
        Me.TableAdapterManager.EmpEducInsureTableAdapter = Me.EmpEducInsureTableAdapter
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
        'EmpEducInsureDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(509, 306)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpEducInsureDialog"
        Me.Text = " Employee Education Insurance Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpEducInsureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpEducInsureTableAdapter As MainDataSetTableAdapters.EmpEducInsureTableAdapter
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents AddPayeeButton As System.Windows.Forms.Button
    Friend WithEvents PayeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RegisteredCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents PremiumpmTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmpEducInsureIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents EducInsNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
End Class
