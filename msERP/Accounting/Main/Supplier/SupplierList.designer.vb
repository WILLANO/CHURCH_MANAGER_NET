<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SupplierList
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SupplierList))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.ProviderDataGridView = New System.Windows.Forms.DataGridView()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProviderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.ManageButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.ProviderDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridTitleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProviderDataGridCompanyName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridMiddleName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridLegalName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridPOBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridPostalCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridEstate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridTown = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridTel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridIDNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridAcPayableID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProviderDataGridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ProviderDataGridAPID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProviderDataGridAPOpeningBal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2.SuspendLayout()
        CType(Me.ProviderDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.AutoScroll = True
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.ProviderDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(640, 416)
        Me.Panel2.TabIndex = 0
        '
        'ProviderDataGridView
        '
        Me.ProviderDataGridView.AllowUserToAddRows = False
        Me.ProviderDataGridView.AllowUserToDeleteRows = False
        Me.ProviderDataGridView.AllowUserToOrderColumns = True
        Me.ProviderDataGridView.AutoGenerateColumns = False
        Me.ProviderDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProviderDataGridProviderID, Me.ProviderDataGridTitleID, Me.ProviderDataGridCompanyName, Me.ProviderDataGridSurname, Me.ProviderDataGridFirstName, Me.ProviderDataGridMiddleName, Me.ProviderDataGridLegalName, Me.ProviderDataGridPOBox, Me.ProviderDataGridPostalCode, Me.ProviderDataGridEstate, Me.ProviderDataGridTown, Me.ProviderDataGridTel, Me.ProviderDataGridEmail, Me.ProviderDataGridIDNo, Me.ProviderDataGridAcPayableID, Me.ProviderDataGridActive, Me.ProviderDataGridAPID, Me.ProviderDataGridAPOpeningBal})
        Me.ProviderDataGridView.DataSource = Me.EmployeeBindingSource
        Me.ProviderDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ProviderDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.ProviderDataGridView.Name = "ProviderDataGridView"
        Me.ProviderDataGridView.ReadOnly = True
        Me.ProviderDataGridView.RowHeadersVisible = False
        Me.ProviderDataGridView.Size = New System.Drawing.Size(636, 412)
        Me.ProviderDataGridView.TabIndex = 0
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'ProviderBindingSource
        '
        Me.ProviderBindingSource.DataMember = "Provider"
        Me.ProviderBindingSource.DataSource = Me.MyDataSet
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 416)
        Me.Panel1.TabIndex = 29
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.ManageButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(94, 412)
        Me.SplitContainer2.SplitterDistance = 320
        Me.SplitContainer2.TabIndex = 0
        '
        'ManageButton
        '
        Me.ManageButton.Location = New System.Drawing.Point(7, 120)
        Me.ManageButton.Name = "ManageButton"
        Me.ManageButton.Size = New System.Drawing.Size(75, 23)
        Me.ManageButton.TabIndex = 3
        Me.ManageButton.Text = "Manage..."
        Me.ManageButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(7, 12)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(7, 41)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(7, 55)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.Panel2)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Panel1)
        Me.SplitContainer1.Size = New System.Drawing.Size(742, 416)
        Me.SplitContainer1.SplitterDistance = 640
        Me.SplitContainer1.TabIndex = 31
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Me.AccountsTableAdapter
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActivityDisbursementTableAdapter = Nothing
        Me.TableAdapterManager.ActivitySponsorsTableAdapter = Nothing
        Me.TableAdapterManager.ActivityTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AdvancesTableAdapter = Nothing
        Me.TableAdapterManager.AnnDetailsTableAdapter = Nothing
        Me.TableAdapterManager.AnniversaryTableAdapter = Nothing
        Me.TableAdapterManager.AssignmentsControlTableAdapter = Nothing
        Me.TableAdapterManager.AssignmentsTableAdapter = Nothing
        Me.TableAdapterManager.AssignmentTypesTableAdapter = Nothing
        Me.TableAdapterManager.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BankListTableAdapter = Nothing
        Me.TableAdapterManager.BaptismStatusTableAdapter = Nothing
        Me.TableAdapterManager.BasisTableAdapter = Nothing
        Me.TableAdapterManager.BranchesTableAdapter = Nothing
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager.CalendarYearTableAdapter = Nothing
        Me.TableAdapterManager.ChargePerTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CommissionsStatusTableAdapter = Nothing
        Me.TableAdapterManager.CommissionsTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.ConstantTableAdapter = Nothing
        Me.TableAdapterManager.ConversionStatusTableAdapter = Nothing
        Me.TableAdapterManager.CountryTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DeliveryModeTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DesignationsTableAdapter = Nothing
        Me.TableAdapterManager.DocumentsTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailCredentialsTableAdapter = Nothing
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
        Me.TableAdapterManager.EmployeeUsersTableAdapter = Nothing
        Me.TableAdapterManager.EmploymentStatusTableAdapter = Nothing
        Me.TableAdapterManager.EmpLumpsumDetailTableAdapter = Nothing
        Me.TableAdapterManager.EmpLumpsumTableAdapter = Nothing
        Me.TableAdapterManager.EmpMedicalTableAdapter = Nothing
        Me.TableAdapterManager.EmpOwnerOccupiedTableAdapter = Nothing
        Me.TableAdapterManager.EmpPayeeTableAdapter = Nothing
        Me.TableAdapterManager.EmpPensionTableAdapter = Nothing
        Me.TableAdapterManager.EmpRegisterTableAdapter = Nothing
        Me.TableAdapterManager.EmpSACCOTableAdapter = Nothing
        Me.TableAdapterManager.EmpSalaryTableAdapter = Nothing
        Me.TableAdapterManager.EmpScaleTableAdapter = Nothing
        Me.TableAdapterManager.EmpTerminateTableAdapter = Nothing
        Me.TableAdapterManager.EmpTimeSheetTableAdapter = Nothing
        Me.TableAdapterManager.EquipmentsControlTableAdapter = Nothing
        Me.TableAdapterManager.EquipmentsTableAdapter = Nothing
        Me.TableAdapterManager.EventsTableAdapter = Nothing
        Me.TableAdapterManager.FrequencyTableAdapter = Nothing
        Me.TableAdapterManager.FYEndTableAdapter = Nothing
        Me.TableAdapterManager.GroupTableAdapter = Nothing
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
        Me.TableAdapterManager.ItemDepreciationTableAdapter = Nothing
        Me.TableAdapterManager.ItemGroupTableAdapter = Nothing
        Me.TableAdapterManager.ItemsTableAdapter = Nothing
        Me.TableAdapterManager.ItemTypesTableAdapter = Nothing
        Me.TableAdapterManager.JournalApprovalStatusTableAdapter = Nothing
        Me.TableAdapterManager.JournalBSPettyCashTableAdapter = Nothing
        Me.TableAdapterManager.JournalBSTableAdapter = Nothing
        Me.TableAdapterManager.JournalPLPettyCashTableAdapter = Nothing
        Me.TableAdapterManager.JournalPLTableAdapter = Nothing
        Me.TableAdapterManager.JournalTableAdapter = Nothing
        Me.TableAdapterManager.JTableNameTableAdapter = Nothing
        Me.TableAdapterManager.LeaseAgreementTableAdapter = Nothing
        Me.TableAdapterManager.LeaveAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.LeaveAppTableAdapter = Nothing
        Me.TableAdapterManager.LeaveTableAdapter = Nothing
        Me.TableAdapterManager.LeaveTypesTableAdapter = Nothing
        Me.TableAdapterManager.LetterTableAdapter = Nothing
        Me.TableAdapterManager.LocationsTableAdapter = Nothing
        Me.TableAdapterManager.LoginsTableAdapter = Nothing
        Me.TableAdapterManager.LogsTableAdapter = Nothing
        Me.TableAdapterManager.MaritalStatusTableAdapter = Nothing
        Me.TableAdapterManager.MemberProgressTableAdapter = Nothing
        Me.TableAdapterManager.MemberTypeTableAdapter = Nothing
        Me.TableAdapterManager.MinistryTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherFamilyMembersJournalTableAdapter = Nothing
        Me.TableAdapterManager.OtherFamilyMembersTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PastoralTableAdapter = Nothing
        Me.TableAdapterManager.PayGradesTableAdapter = Nothing
        Me.TableAdapterManager.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemTypeIDTableAdapter = Nothing
        Me.TableAdapterManager.PayrollMonthTableAdapter = Nothing
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager.PayslipItemsTableAdapter = Nothing
        Me.TableAdapterManager.PaySlipTableAdapter = Nothing
        Me.TableAdapterManager.POBudgetAllocationTableAdapter = Nothing
        Me.TableAdapterManager.POEventsAllocationTableAdapter = Nothing
        Me.TableAdapterManager.POItemsRequestStatusTableAdapter = Nothing
        Me.TableAdapterManager.POItemsRequestTableAdapter = Nothing
        Me.TableAdapterManager.PONamesTableAdapter = Nothing
        Me.TableAdapterManager.POPurchaseRequisitionTableAdapter = Nothing
        Me.TableAdapterManager.PORequestTypeTableAdapter = Nothing
        Me.TableAdapterManager.POStoreTableAdapter = Nothing
        Me.TableAdapterManager.POVehicleRequestTableAdapter = Nothing
        Me.TableAdapterManager.ProductCommissionTableAdapter = Nothing
        Me.TableAdapterManager.ProductTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.PromotionsTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Me.ProviderTableAdapter
        Me.TableAdapterManager.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager.QualificationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationDetailTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTypeTableAdapter = Nothing
        Me.TableAdapterManager.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager.ReminderActionsTableAdapter = Nothing
        Me.TableAdapterManager.RemindersTableAdapter = Nothing
        Me.TableAdapterManager.RemindRetireTableAdapter = Nothing
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SalesDetailsTableAdapter = Nothing
        Me.TableAdapterManager.SalesPersonTableAdapter = Nothing
        Me.TableAdapterManager.SalesRegionsTableAdapter = Nothing
        Me.TableAdapterManager.SalesStatusTableAdapter = Nothing
        Me.TableAdapterManager.SalesTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager.SMS_SentTableAdapter = Nothing
        Me.TableAdapterManager.SMSEmailCategoryTableAdapter = Nothing
        Me.TableAdapterManager.SMSemailScheduleTableAdapter = Nothing
        Me.TableAdapterManager.SMSEmailSettingTableAdapter = Nothing
        Me.TableAdapterManager.SMSEmailTemplateTableAdapter = Nothing
        Me.TableAdapterManager.smsTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
        Me.TableAdapterManager.TerminationTableAdapter = Nothing
        Me.TableAdapterManager.testTableAdapter = Nothing
        Me.TableAdapterManager.TitleTableAdapter = Me.TitleTableAdapter
        Me.TableAdapterManager.TransOwnerTableAdapter = Nothing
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
        Me.TableAdapterManager.VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.VacancyTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'ProviderDataGridProviderID
        '
        Me.ProviderDataGridProviderID.DataPropertyName = "EmployeeID"
        Me.ProviderDataGridProviderID.HeaderText = "EmployeeID"
        Me.ProviderDataGridProviderID.Name = "ProviderDataGridProviderID"
        Me.ProviderDataGridProviderID.ReadOnly = True
        Me.ProviderDataGridProviderID.Visible = False
        '
        'ProviderDataGridTitleID
        '
        Me.ProviderDataGridTitleID.DataPropertyName = "TitleID"
        Me.ProviderDataGridTitleID.DataSource = Me.TitleBindingSource
        DataGridViewCellStyle1.NullValue = "0"
        Me.ProviderDataGridTitleID.DefaultCellStyle = DataGridViewCellStyle1
        Me.ProviderDataGridTitleID.DisplayMember = "Title"
        Me.ProviderDataGridTitleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ProviderDataGridTitleID.HeaderText = "Title"
        Me.ProviderDataGridTitleID.Name = "ProviderDataGridTitleID"
        Me.ProviderDataGridTitleID.ReadOnly = True
        Me.ProviderDataGridTitleID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProviderDataGridTitleID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ProviderDataGridTitleID.ValueMember = "TitleID"
        Me.ProviderDataGridTitleID.Visible = False
        Me.ProviderDataGridTitleID.Width = 50
        '
        'ProviderDataGridCompanyName
        '
        Me.ProviderDataGridCompanyName.DataPropertyName = "CompanyName"
        Me.ProviderDataGridCompanyName.HeaderText = "Department Name"
        Me.ProviderDataGridCompanyName.Name = "ProviderDataGridCompanyName"
        Me.ProviderDataGridCompanyName.ReadOnly = True
        Me.ProviderDataGridCompanyName.Width = 200
        '
        'ProviderDataGridSurname
        '
        Me.ProviderDataGridSurname.DataPropertyName = "Surname"
        Me.ProviderDataGridSurname.HeaderText = "Surname"
        Me.ProviderDataGridSurname.Name = "ProviderDataGridSurname"
        Me.ProviderDataGridSurname.ReadOnly = True
        '
        'ProviderDataGridFirstName
        '
        Me.ProviderDataGridFirstName.DataPropertyName = "FirstName"
        Me.ProviderDataGridFirstName.HeaderText = "First Name"
        Me.ProviderDataGridFirstName.Name = "ProviderDataGridFirstName"
        Me.ProviderDataGridFirstName.ReadOnly = True
        '
        'ProviderDataGridMiddleName
        '
        Me.ProviderDataGridMiddleName.DataPropertyName = "MiddleName"
        Me.ProviderDataGridMiddleName.HeaderText = "Middle Name"
        Me.ProviderDataGridMiddleName.Name = "ProviderDataGridMiddleName"
        Me.ProviderDataGridMiddleName.ReadOnly = True
        '
        'ProviderDataGridLegalName
        '
        Me.ProviderDataGridLegalName.DataPropertyName = "LegalName"
        Me.ProviderDataGridLegalName.HeaderText = "Elder In Charge"
        Me.ProviderDataGridLegalName.Name = "ProviderDataGridLegalName"
        Me.ProviderDataGridLegalName.ReadOnly = True
        '
        'ProviderDataGridPOBox
        '
        Me.ProviderDataGridPOBox.DataPropertyName = "POBox"
        Me.ProviderDataGridPOBox.HeaderText = "PO Box"
        Me.ProviderDataGridPOBox.Name = "ProviderDataGridPOBox"
        Me.ProviderDataGridPOBox.ReadOnly = True
        '
        'ProviderDataGridPostalCode
        '
        Me.ProviderDataGridPostalCode.DataPropertyName = "PostalCode"
        Me.ProviderDataGridPostalCode.HeaderText = "Postal Code"
        Me.ProviderDataGridPostalCode.Name = "ProviderDataGridPostalCode"
        Me.ProviderDataGridPostalCode.ReadOnly = True
        '
        'ProviderDataGridEstate
        '
        Me.ProviderDataGridEstate.DataPropertyName = "Estate"
        Me.ProviderDataGridEstate.HeaderText = "Estate"
        Me.ProviderDataGridEstate.Name = "ProviderDataGridEstate"
        Me.ProviderDataGridEstate.ReadOnly = True
        '
        'ProviderDataGridTown
        '
        Me.ProviderDataGridTown.DataPropertyName = "Town"
        Me.ProviderDataGridTown.HeaderText = "Town"
        Me.ProviderDataGridTown.Name = "ProviderDataGridTown"
        Me.ProviderDataGridTown.ReadOnly = True
        '
        'ProviderDataGridTel
        '
        Me.ProviderDataGridTel.DataPropertyName = "Tel"
        Me.ProviderDataGridTel.HeaderText = "Tel"
        Me.ProviderDataGridTel.Name = "ProviderDataGridTel"
        Me.ProviderDataGridTel.ReadOnly = True
        '
        'ProviderDataGridEmail
        '
        Me.ProviderDataGridEmail.DataPropertyName = "Email"
        Me.ProviderDataGridEmail.HeaderText = "Email"
        Me.ProviderDataGridEmail.Name = "ProviderDataGridEmail"
        Me.ProviderDataGridEmail.ReadOnly = True
        Me.ProviderDataGridEmail.Width = 150
        '
        'ProviderDataGridIDNo
        '
        Me.ProviderDataGridIDNo.DataPropertyName = "IDNo"
        Me.ProviderDataGridIDNo.HeaderText = "ID No"
        Me.ProviderDataGridIDNo.Name = "ProviderDataGridIDNo"
        Me.ProviderDataGridIDNo.ReadOnly = True
        '
        'ProviderDataGridAcPayableID
        '
        Me.ProviderDataGridAcPayableID.DataPropertyName = "APID"
        Me.ProviderDataGridAcPayableID.DataSource = Me.AccountsBindingSource
        DataGridViewCellStyle2.NullValue = "0"
        Me.ProviderDataGridAcPayableID.DefaultCellStyle = DataGridViewCellStyle2
        Me.ProviderDataGridAcPayableID.DisplayMember = "Account"
        Me.ProviderDataGridAcPayableID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ProviderDataGridAcPayableID.HeaderText = "Ac Payable"
        Me.ProviderDataGridAcPayableID.Name = "ProviderDataGridAcPayableID"
        Me.ProviderDataGridAcPayableID.ReadOnly = True
        Me.ProviderDataGridAcPayableID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ProviderDataGridAcPayableID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ProviderDataGridAcPayableID.ValueMember = "AccountID"
        Me.ProviderDataGridAcPayableID.Visible = False
        Me.ProviderDataGridAcPayableID.Width = 130
        '
        'ProviderDataGridActive
        '
        Me.ProviderDataGridActive.DataPropertyName = "Active"
        Me.ProviderDataGridActive.HeaderText = "Active"
        Me.ProviderDataGridActive.Name = "ProviderDataGridActive"
        Me.ProviderDataGridActive.ReadOnly = True
        '
        'ProviderDataGridAPID
        '
        Me.ProviderDataGridAPID.DataPropertyName = "APID"
        DataGridViewCellStyle3.NullValue = "0"
        Me.ProviderDataGridAPID.DefaultCellStyle = DataGridViewCellStyle3
        Me.ProviderDataGridAPID.HeaderText = "APID"
        Me.ProviderDataGridAPID.Name = "ProviderDataGridAPID"
        Me.ProviderDataGridAPID.ReadOnly = True
        Me.ProviderDataGridAPID.Visible = False
        '
        'ProviderDataGridAPOpeningBal
        '
        Me.ProviderDataGridAPOpeningBal.DataPropertyName = "APOpeningBal"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0.00"
        Me.ProviderDataGridAPOpeningBal.DefaultCellStyle = DataGridViewCellStyle4
        Me.ProviderDataGridAPOpeningBal.HeaderText = "AP Opening Bal"
        Me.ProviderDataGridAPOpeningBal.Name = "ProviderDataGridAPOpeningBal"
        Me.ProviderDataGridAPOpeningBal.ReadOnly = True
        Me.ProviderDataGridAPOpeningBal.Visible = False
        '
        'SupplierList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 416)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SupplierList"
        Me.Text = "Departments/Suppliers Expenses List"
        Me.Panel2.ResumeLayout(False)
        CType(Me.ProviderDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents ProviderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents ProviderDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents ManageButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ProviderDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridTitleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ProviderDataGridCompanyName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridMiddleName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridLegalName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridPOBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridPostalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridEstate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridTown As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridTel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridIDNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridAcPayableID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ProviderDataGridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ProviderDataGridAPID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProviderDataGridAPOpeningBal As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
