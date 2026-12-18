<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RemindersList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RemindersList))
        Me.DismissButton = New System.Windows.Forms.Button()
        Me.SelectAllButton = New System.Windows.Forms.Button()
        Me.ResetBtn = New System.Windows.Forms.Button()
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.RemindersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RemindersTableAdapter1 = New ChurchManagement.MainDataSetTableAdapters.RemindersTableAdapter()
        Me.TableAdapterManager1 = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.UsersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter()
        Me.RemindersDataGridView = New System.Windows.Forms.DataGridView()
        Me.RemindersDataGridReminderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.UsersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ReminderActionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RemindersDataGridDismissApplied = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.RemindersDataGridDismiss = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RemSplitContainer = New System.Windows.Forms.SplitContainer()
        Me.UndismissedRadioButton = New System.Windows.Forms.RadioButton()
        Me.DismissedRadioButton = New System.Windows.Forms.RadioButton()
        Me.AllRadioButton = New System.Windows.Forms.RadioButton()
        Me.UnselectButton = New System.Windows.Forms.Button()
        Me.MyToolTip = New System.Windows.Forms.ToolTip(Me.components)
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RemindersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RemindersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReminderActionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RemSplitContainer.Panel1.SuspendLayout()
        Me.RemSplitContainer.Panel2.SuspendLayout()
        Me.RemSplitContainer.SuspendLayout()
        Me.SuspendLayout()
        '
        'DismissButton
        '
        Me.DismissButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DismissButton.Location = New System.Drawing.Point(608, 4)
        Me.DismissButton.Name = "DismissButton"
        Me.DismissButton.Size = New System.Drawing.Size(75, 23)
        Me.DismissButton.TabIndex = 2
        Me.DismissButton.Text = "&OK"
        Me.MyToolTip.SetToolTip(Me.DismissButton, "This will dismiss all the selected Reminders")
        Me.DismissButton.UseVisualStyleBackColor = True
        '
        'SelectAllButton
        '
        Me.SelectAllButton.Location = New System.Drawing.Point(5, 4)
        Me.SelectAllButton.Name = "SelectAllButton"
        Me.SelectAllButton.Size = New System.Drawing.Size(75, 23)
        Me.SelectAllButton.TabIndex = 3
        Me.SelectAllButton.Text = "&Select All"
        Me.MyToolTip.SetToolTip(Me.SelectAllButton, "This will select (Dismiss) all the reminders in the list")
        Me.SelectAllButton.UseVisualStyleBackColor = True
        '
        'ResetBtn
        '
        Me.ResetBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ResetBtn.Location = New System.Drawing.Point(527, 4)
        Me.ResetBtn.Name = "ResetBtn"
        Me.ResetBtn.Size = New System.Drawing.Size(75, 23)
        Me.ResetBtn.TabIndex = 4
        Me.ResetBtn.Text = "&Reset"
        Me.MyToolTip.SetToolTip(Me.ResetBtn, "This will reset all the reminders to their initial values")
        Me.ResetBtn.UseVisualStyleBackColor = True
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "mainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RemindersBindingSource
        '
        Me.RemindersBindingSource.DataMember = "Reminders"
        Me.RemindersBindingSource.DataSource = Me.MyDataSet
        '
        'RemindersTableAdapter1
        '
        Me.RemindersTableAdapter1.ClearBeforeFill = True
        '
        'TableAdapterManager1
        '
        Me.TableAdapterManager1.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager1.AccountsTableAdapter = Nothing
        Me.TableAdapterManager1.AccountTableAdapter = Nothing
        Me.TableAdapterManager1.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager1.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager1.ActivitySponsorsTableAdapter = Nothing
        Me.TableAdapterManager1.ActivityTableAdapter = Nothing
        Me.TableAdapterManager1.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager1.AdvancesTableAdapter = Nothing
        Me.TableAdapterManager1.AnnDetailsTableAdapter = Nothing
        Me.TableAdapterManager1.AnniversaryTableAdapter = Nothing
        Me.TableAdapterManager1.AssignmentsControlTableAdapter = Nothing
        Me.TableAdapterManager1.AssignmentsTableAdapter = Nothing
        Me.TableAdapterManager1.AssignmentTypesTableAdapter = Nothing
        Me.TableAdapterManager1.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager1.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager1.BankListTableAdapter = Nothing
        Me.TableAdapterManager1.BaptismStatusTableAdapter = Nothing
        Me.TableAdapterManager1.BranchesTableAdapter = Nothing
        Me.TableAdapterManager1.BudgetTableAdapter = Nothing
        Me.TableAdapterManager1.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager1.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager1.CalendarYearTableAdapter = Nothing
        Me.TableAdapterManager1.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager1.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager1.CommissionsStatusTableAdapter = Nothing
        Me.TableAdapterManager1.CommissionsTableAdapter = Nothing
        Me.TableAdapterManager1.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager1.ConstantTableAdapter = Nothing
        Me.TableAdapterManager1.ConversionStatusTableAdapter = Nothing
        Me.TableAdapterManager1.CountryTableAdapter = Nothing
        Me.TableAdapterManager1.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager1.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager1.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager1.CustomerTableAdapter = Nothing
        Me.TableAdapterManager1.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager1.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager1.DesignationsTableAdapter = Nothing
        Me.TableAdapterManager1.DrCrTableAdapter = Nothing
        Me.TableAdapterManager1.EmailTableAdapter = Nothing
        Me.TableAdapterManager1.EmpAllowancesTableAdapter = Nothing
        Me.TableAdapterManager1.EmpAllowTypeTableAdapter = Nothing
        Me.TableAdapterManager1.EmpCarTableAdapter = Nothing
        Me.TableAdapterManager1.EmpCategoryTableAdapter = Nothing
        Me.TableAdapterManager1.EmpDeductionsTableAdapter = Nothing
        Me.TableAdapterManager1.EmpDependantTableAdapter = Nothing
        Me.TableAdapterManager1.EmpEducInsureTableAdapter = Nothing
        Me.TableAdapterManager1.EmpFeesTableAdapter = Nothing
        Me.TableAdapterManager1.EmpFurnitureTableAdapter = Nothing
        Me.TableAdapterManager1.EmpHELBTableAdapter = Nothing
        Me.TableAdapterManager1.EmpHOSPTableAdapter = Nothing
        Me.TableAdapterManager1.EmpHousingTableAdapter = Nothing
        Me.TableAdapterManager1.EmpIntRateTableAdapter = Nothing
        Me.TableAdapterManager1.EmpLeaveDaysTableAdapter = Nothing
        Me.TableAdapterManager1.EmpLeaveTableAdapter = Nothing
        Me.TableAdapterManager1.EmpLifeInsureTableAdapter = Nothing
        Me.TableAdapterManager1.EmpLoanTableAdapter = Nothing
        Me.TableAdapterManager1.EmployeeBankTableAdapter = Nothing
        Me.TableAdapterManager1.EmployeeProjectTableAdapter = Nothing
        Me.TableAdapterManager1.EmployeeTableAdapter = Nothing
        Me.TableAdapterManager1.EmploymentStatusTableAdapter = Nothing
        Me.TableAdapterManager1.EmpLumpsumDetailTableAdapter = Nothing
        Me.TableAdapterManager1.EmpLumpsumTableAdapter = Nothing
        Me.TableAdapterManager1.EmpMedicalTableAdapter = Nothing
        Me.TableAdapterManager1.EmpOwnerOccupiedTableAdapter = Nothing
        Me.TableAdapterManager1.EmpPayeeTableAdapter = Nothing
        Me.TableAdapterManager1.EmpPensionTableAdapter = Nothing
        Me.TableAdapterManager1.EmpRegisterTableAdapter = Nothing
        Me.TableAdapterManager1.EmpSACCOTableAdapter = Nothing
        Me.TableAdapterManager1.EmpSalaryTableAdapter = Nothing
        Me.TableAdapterManager1.EmpScaleTableAdapter = Nothing
        Me.TableAdapterManager1.EmpTerminateTableAdapter = Nothing
        Me.TableAdapterManager1.EmpTimeSheetTableAdapter = Nothing
        Me.TableAdapterManager1.EquipmentsControlTableAdapter = Nothing
        Me.TableAdapterManager1.EquipmentsTableAdapter = Nothing
        Me.TableAdapterManager1.EventsTableAdapter = Nothing
        Me.TableAdapterManager1.FrequencyTableAdapter = Nothing
        Me.TableAdapterManager1.FYEndTableAdapter = Nothing
        Me.TableAdapterManager1.GroupTableAdapter = Nothing
        Me.TableAdapterManager1.h_AssignmentStatusTableAdapter = Nothing
        Me.TableAdapterManager1.h_AssignmentTableAdapter = Nothing
        Me.TableAdapterManager1.h_AssignmentTypeTableAdapter = Nothing
        Me.TableAdapterManager1.h_DisciplineStageTableAdapter = Nothing
        Me.TableAdapterManager1.h_DisciplineTableAdapter = Nothing
        Me.TableAdapterManager1.h_EmpAssignmentTableAdapter = Nothing
        Me.TableAdapterManager1.h_EmployeeItemTableAdapter = Nothing
        Me.TableAdapterManager1.h_InterviewTableAdapter = Nothing
        Me.TableAdapterManager1.h_LeaveApplicationTableAdapter = Nothing
        Me.TableAdapterManager1.h_LeaveStatusTableAdapter = Nothing
        Me.TableAdapterManager1.h_LeaveTypesTableAdapter = Nothing
        Me.TableAdapterManager1.h_TerminateTableAdapter = Nothing
        Me.TableAdapterManager1.h_TerminationTableAdapter = Nothing
        Me.TableAdapterManager1.h_VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager1.h_VacancyTableAdapter = Nothing
        Me.TableAdapterManager1.IntervalsTableAdapter = Nothing
        Me.TableAdapterManager1.ItemGroupTableAdapter = Nothing
        Me.TableAdapterManager1.ItemsTableAdapter = Nothing
        Me.TableAdapterManager1.ItemTypesTableAdapter = Nothing
        Me.TableAdapterManager1.JournalBSTableAdapter = Nothing
        Me.TableAdapterManager1.JournalPLTableAdapter = Nothing
        Me.TableAdapterManager1.JournalTableAdapter = Nothing
        Me.TableAdapterManager1.JTableNameTableAdapter = Nothing
        Me.TableAdapterManager1.LeaseAgreementTableAdapter = Nothing
        Me.TableAdapterManager1.LeaveAppStatusTableAdapter = Nothing
        Me.TableAdapterManager1.LeaveAppTableAdapter = Nothing
        Me.TableAdapterManager1.LeaveTableAdapter = Nothing
        Me.TableAdapterManager1.LeaveTypesTableAdapter = Nothing
        Me.TableAdapterManager1.LetterTableAdapter = Nothing
        Me.TableAdapterManager1.LoginsTableAdapter = Nothing
        Me.TableAdapterManager1.MemberProgressTableAdapter = Nothing
        Me.TableAdapterManager1.MemberTypeTableAdapter = Nothing
        Me.TableAdapterManager1.MinistryTableAdapter = Nothing
        Me.TableAdapterManager1.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager1.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager1.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager1.OperationTableAdapter = Nothing
        Me.TableAdapterManager1.OtherTableAdapter = Nothing
        Me.TableAdapterManager1.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager1.PastoralTableAdapter = Nothing
        Me.TableAdapterManager1.PayGradesTableAdapter = Nothing
        Me.TableAdapterManager1.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager1.PaymentsTableAdapter = Nothing
        Me.TableAdapterManager1.PaymentTableAdapter = Nothing
        Me.TableAdapterManager1.PayrollItemsTableAdapter = Nothing
        Me.TableAdapterManager1.PayrollItemTypeIDTableAdapter = Nothing
        Me.TableAdapterManager1.PayrollMonthTableAdapter = Nothing
        Me.TableAdapterManager1.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager1.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager1.PayslipItemsTableAdapter = Nothing
        Me.TableAdapterManager1.PaySlipTableAdapter = Nothing
        Me.TableAdapterManager1.POItemsRequestTableAdapter = Nothing
        Me.TableAdapterManager1.ProductCommissionTableAdapter = Nothing
        Me.TableAdapterManager1.ProductTableAdapter = Nothing
        Me.TableAdapterManager1.ProjectsTableAdapter = Nothing
        Me.TableAdapterManager1.ProjectTableAdapter = Nothing
        Me.TableAdapterManager1.PromotionsTableAdapter = Nothing
        Me.TableAdapterManager1.ProviderTableAdapter = Nothing
        Me.TableAdapterManager1.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager1.QualificationTableAdapter = Nothing
        Me.TableAdapterManager1.ReconciliationDetailTableAdapter = Nothing
        Me.TableAdapterManager1.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager1.ReconciliationTypeTableAdapter = Nothing
        Me.TableAdapterManager1.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager1.ReminderActionsTableAdapter = Nothing
        Me.TableAdapterManager1.RemindersTableAdapter = Me.RemindersTableAdapter1
        Me.TableAdapterManager1.RemindRetireTableAdapter = Nothing
        Me.TableAdapterManager1.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager1.RoleTableAdapter = Nothing
        Me.TableAdapterManager1.SalesDetailsTableAdapter = Nothing
        Me.TableAdapterManager1.SalesPersonTableAdapter = Nothing
        Me.TableAdapterManager1.SalesRegionsTableAdapter = Nothing
        Me.TableAdapterManager1.SalesStatusTableAdapter = Nothing
        Me.TableAdapterManager1.SalesTableAdapter = Nothing
        Me.TableAdapterManager1.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager1.smsTableAdapter = Nothing
        Me.TableAdapterManager1.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager1.StockTableAdapter = Nothing
        Me.TableAdapterManager1.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager1.TaxCodeTableAdapter = Nothing
        Me.TableAdapterManager1.TerminationTableAdapter = Nothing
        Me.TableAdapterManager1.testTableAdapter = Nothing
        Me.TableAdapterManager1.TitleTableAdapter = Nothing
        Me.TableAdapterManager1.TransTypeTableAdapter = Nothing
        Me.TableAdapterManager1.UpdateOrder = ChurchManagement.MainDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager1.UserAppFunctionsTableAdapter = Nothing
        Me.TableAdapterManager1.UserBankingTableAdapter = Nothing
        Me.TableAdapterManager1.UserCoInfoTableAdapter = Nothing
        Me.TableAdapterManager1.UserFinancialsTableAdapter = Nothing
        Me.TableAdapterManager1.UserModulesTableAdapter = Nothing
        Me.TableAdapterManager1.UserPaymentTableAdapter = Nothing
        Me.TableAdapterManager1.UserRecordsTableAdapter = Nothing
        Me.TableAdapterManager1.UserRegistrationTableAdapter = Nothing
        Me.TableAdapterManager1.UserRoleTableAdapter = Nothing
        Me.TableAdapterManager1.UserSellerTableAdapter = Nothing
        Me.TableAdapterManager1.UsersTableAdapter = Me.UsersTableAdapter
        Me.TableAdapterManager1.VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager1.VacancyTableAdapter = Nothing
        Me.TableAdapterManager1.ValuationMethodTableAdapter = Nothing
        '
        'UsersTableAdapter
        '
        Me.UsersTableAdapter.ClearBeforeFill = True
        '
        'RemindersDataGridView
        '
        Me.RemindersDataGridView.AllowUserToAddRows = False
        Me.RemindersDataGridView.AllowUserToDeleteRows = False
        Me.RemindersDataGridView.AllowUserToOrderColumns = True
        Me.RemindersDataGridView.AutoGenerateColumns = False
        Me.RemindersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.RemindersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RemindersDataGridReminderID, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.RemindersDataGridDismissApplied, Me.RemindersDataGridDismiss, Me.DataGridViewTextBoxColumn19})
        Me.RemindersDataGridView.DataSource = Me.RemindersBindingSource
        Me.RemindersDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RemindersDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.RemindersDataGridView.Name = "RemindersDataGridView"
        Me.RemindersDataGridView.RowHeadersVisible = False
        Me.RemindersDataGridView.Size = New System.Drawing.Size(689, 406)
        Me.RemindersDataGridView.TabIndex = 5
        '
        'RemindersDataGridReminderID
        '
        Me.RemindersDataGridReminderID.DataPropertyName = "ReminderID"
        Me.RemindersDataGridReminderID.HeaderText = "ReminderID"
        Me.RemindersDataGridReminderID.Name = "RemindersDataGridReminderID"
        Me.RemindersDataGridReminderID.Visible = False
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "rItem"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Reminder Name"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Width = 200
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "rForm"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Form"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.Visible = False
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "recID"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Record"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.Visible = False
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "UserNameID"
        Me.DataGridViewTextBoxColumn15.DataSource = Me.UsersBindingSource
        Me.DataGridViewTextBoxColumn15.DisplayMember = "Surname"
        Me.DataGridViewTextBoxColumn15.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DataGridViewTextBoxColumn15.HeaderText = "Person"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        Me.DataGridViewTextBoxColumn15.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn15.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn15.ValueMember = "UsersID"
        Me.DataGridViewTextBoxColumn15.Width = 150
        '
        'UsersBindingSource
        '
        Me.UsersBindingSource.DataMember = "Users"
        Me.UsersBindingSource.DataSource = Me.MyDataSet
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "DueDate"
        Me.DataGridViewTextBoxColumn16.HeaderText = "Due Date"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "rSpan"
        Me.DataGridViewTextBoxColumn17.HeaderText = "Span"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        Me.DataGridViewTextBoxColumn17.Visible = False
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "rAction"
        Me.DataGridViewTextBoxColumn18.DataSource = Me.ReminderActionsBindingSource
        Me.DataGridViewTextBoxColumn18.DisplayMember = "rAction"
        Me.DataGridViewTextBoxColumn18.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DataGridViewTextBoxColumn18.HeaderText = "Action"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        Me.DataGridViewTextBoxColumn18.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn18.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn18.ValueMember = "ReminderActionsID"
        '
        'ReminderActionsBindingSource
        '
        Me.ReminderActionsBindingSource.DataMember = "ReminderActions"
        Me.ReminderActionsBindingSource.DataSource = Me.MyDataSet
        '
        'RemindersDataGridDismissApplied
        '
        Me.RemindersDataGridDismissApplied.HeaderText = "Dismiss"
        Me.RemindersDataGridDismissApplied.Name = "RemindersDataGridDismissApplied"
        Me.RemindersDataGridDismissApplied.ToolTipText = "Click this to select or unselect the reminder for dismissing"
        Me.RemindersDataGridDismissApplied.Width = 50
        '
        'RemindersDataGridDismiss
        '
        Me.RemindersDataGridDismiss.DataPropertyName = "rDismiss"
        Me.RemindersDataGridDismiss.HeaderText = "   Dismiss"
        Me.RemindersDataGridDismiss.Name = "RemindersDataGridDismiss"
        Me.RemindersDataGridDismiss.ReadOnly = True
        Me.RemindersDataGridDismiss.Visible = False
        Me.RemindersDataGridDismiss.Width = 70
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn19.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.Visible = False
        '
        'RemSplitContainer
        '
        Me.RemSplitContainer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.RemSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RemSplitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.RemSplitContainer.IsSplitterFixed = True
        Me.RemSplitContainer.Location = New System.Drawing.Point(0, 0)
        Me.RemSplitContainer.Name = "RemSplitContainer"
        Me.RemSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'RemSplitContainer.Panel1
        '
        Me.RemSplitContainer.Panel1.Controls.Add(Me.RemindersDataGridView)
        '
        'RemSplitContainer.Panel2
        '
        Me.RemSplitContainer.Panel2.Controls.Add(Me.UndismissedRadioButton)
        Me.RemSplitContainer.Panel2.Controls.Add(Me.DismissedRadioButton)
        Me.RemSplitContainer.Panel2.Controls.Add(Me.AllRadioButton)
        Me.RemSplitContainer.Panel2.Controls.Add(Me.UnselectButton)
        Me.RemSplitContainer.Panel2.Controls.Add(Me.SelectAllButton)
        Me.RemSplitContainer.Panel2.Controls.Add(Me.ResetBtn)
        Me.RemSplitContainer.Panel2.Controls.Add(Me.DismissButton)
        Me.RemSplitContainer.Size = New System.Drawing.Size(693, 446)
        Me.RemSplitContainer.SplitterDistance = 410
        Me.RemSplitContainer.TabIndex = 6
        '
        'UndismissedRadioButton
        '
        Me.UndismissedRadioButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.UndismissedRadioButton.AutoSize = True
        Me.UndismissedRadioButton.Location = New System.Drawing.Point(353, 6)
        Me.UndismissedRadioButton.Name = "UndismissedRadioButton"
        Me.UndismissedRadioButton.Size = New System.Drawing.Size(55, 17)
        Me.UndismissedRadioButton.TabIndex = 8
        Me.UndismissedRadioButton.Text = "Active"
        Me.UndismissedRadioButton.UseVisualStyleBackColor = True
        Me.UndismissedRadioButton.Visible = False
        '
        'DismissedRadioButton
        '
        Me.DismissedRadioButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.DismissedRadioButton.AutoSize = True
        Me.DismissedRadioButton.Location = New System.Drawing.Point(274, 6)
        Me.DismissedRadioButton.Name = "DismissedRadioButton"
        Me.DismissedRadioButton.Size = New System.Drawing.Size(72, 17)
        Me.DismissedRadioButton.TabIndex = 7
        Me.DismissedRadioButton.Text = "Dismissed"
        Me.DismissedRadioButton.UseVisualStyleBackColor = True
        Me.DismissedRadioButton.Visible = False
        '
        'AllRadioButton
        '
        Me.AllRadioButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.AllRadioButton.AutoSize = True
        Me.AllRadioButton.Checked = True
        Me.AllRadioButton.Location = New System.Drawing.Point(225, 6)
        Me.AllRadioButton.Name = "AllRadioButton"
        Me.AllRadioButton.Size = New System.Drawing.Size(36, 17)
        Me.AllRadioButton.TabIndex = 6
        Me.AllRadioButton.TabStop = True
        Me.AllRadioButton.Text = "All"
        Me.AllRadioButton.UseVisualStyleBackColor = True
        Me.AllRadioButton.Visible = False
        '
        'UnselectButton
        '
        Me.UnselectButton.Location = New System.Drawing.Point(85, 4)
        Me.UnselectButton.Name = "UnselectButton"
        Me.UnselectButton.Size = New System.Drawing.Size(75, 23)
        Me.UnselectButton.TabIndex = 5
        Me.UnselectButton.Text = "&Unselect All"
        Me.MyToolTip.SetToolTip(Me.UnselectButton, "This will un-select (Dismiss) all the reminders in the list")
        Me.UnselectButton.UseVisualStyleBackColor = True
        '
        'MyToolTip
        '
        Me.MyToolTip.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        '
        'RemindersList
        '
        Me.AcceptButton = Me.DismissButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(693, 446)
        Me.Controls.Add(Me.RemSplitContainer)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "RemindersList"
        Me.Text = " Reminders "
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RemindersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RemindersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReminderActionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RemSplitContainer.Panel1.ResumeLayout(False)
        Me.RemSplitContainer.Panel2.ResumeLayout(False)
        Me.RemSplitContainer.Panel2.PerformLayout()
        Me.RemSplitContainer.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MainDataSet As MainDataSet
    Friend WithEvents RemindersTableAdapter As MainDataSetTableAdapters.RemindersTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DismissButton As System.Windows.Forms.Button
    Friend WithEvents SelectAllButton As System.Windows.Forms.Button
    Friend WithEvents ResetBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents RemindersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RemindersTableAdapter1 As MainDataSetTableAdapters.RemindersTableAdapter
    Friend WithEvents TableAdapterManager1 As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents RemindersDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents UsersTableAdapter As MainDataSetTableAdapters.UsersTableAdapter
    Friend WithEvents UsersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ReminderActionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RemSplitContainer As System.Windows.Forms.SplitContainer
    Friend WithEvents UnselectButton As System.Windows.Forms.Button
    Friend WithEvents MyToolTip As System.Windows.Forms.ToolTip
    Friend WithEvents RemindersDataGridReminderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents RemindersDataGridDismissApplied As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents RemindersDataGridDismiss As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UndismissedRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents DismissedRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents AllRadioButton As System.Windows.Forms.RadioButton

End Class
