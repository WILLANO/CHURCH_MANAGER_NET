<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PastoralList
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PastoralList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.PastoralBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PastoralTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PastoralTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.PastoralDataGridView = New System.Windows.Forms.DataGridView()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.dgridPastoralID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridTitleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.dgridFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridMiddleName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridDateOfBirth = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridIDNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridPPNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridPOBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridPostalCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridEstate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridRoad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridTown = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridTel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridFax = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridWebsite = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PastoralBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PastoralDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.SplitContainer1.Size = New System.Drawing.Size(813, 560)
        Me.SplitContainer1.SplitterDistance = 711
        Me.SplitContainer1.TabIndex = 33
        '
        'Panel2
        '
        Me.Panel2.AutoScroll = True
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.PastoralDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(711, 560)
        Me.Panel2.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.DeleteButton)
        Me.Panel1.Controls.Add(Me.AddButton)
        Me.Panel1.Controls.Add(Me.EditButton)
        Me.Panel1.Controls.Add(Me.CloneButton)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 560)
        Me.Panel1.TabIndex = 29
        '
        'DeleteButton
        '
        Me.DeleteButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DeleteButton.Location = New System.Drawing.Point(9, 523)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(9, 10)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(9, 39)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(9, 68)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PastoralBindingSource
        '
        Me.PastoralBindingSource.DataMember = "Pastoral"
        Me.PastoralBindingSource.DataSource = Me.MyDataSet
        '
        'PastoralTableAdapter
        '
        Me.PastoralTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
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
        Me.TableAdapterManager.BranchesTableAdapter = Nothing
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager.CalendarYearTableAdapter = Nothing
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
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DesignationsTableAdapter = Nothing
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
        Me.TableAdapterManager.EmployeeTableAdapter = Nothing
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
        Me.TableAdapterManager.ItemGroupTableAdapter = Nothing
        Me.TableAdapterManager.ItemsTableAdapter = Nothing
        Me.TableAdapterManager.ItemTypesTableAdapter = Nothing
        Me.TableAdapterManager.JournalBSTableAdapter = Nothing
        Me.TableAdapterManager.JournalPLTableAdapter = Nothing
        Me.TableAdapterManager.JournalTableAdapter = Nothing
        Me.TableAdapterManager.JTableNameTableAdapter = Nothing
        Me.TableAdapterManager.LeaseAgreementTableAdapter = Nothing
        Me.TableAdapterManager.LeaveAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.LeaveAppTableAdapter = Nothing
        Me.TableAdapterManager.LeaveTableAdapter = Nothing
        Me.TableAdapterManager.LeaveTypesTableAdapter = Nothing
        Me.TableAdapterManager.LetterTableAdapter = Nothing
        Me.TableAdapterManager.LoginsTableAdapter = Nothing
        Me.TableAdapterManager.MemberProgressTableAdapter = Nothing
        Me.TableAdapterManager.MemberTypeTableAdapter = Nothing
        Me.TableAdapterManager.MinistryTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PastoralTableAdapter = Me.PastoralTableAdapter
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
        Me.TableAdapterManager.POItemsRequestTableAdapter = Nothing
        Me.TableAdapterManager.ProductCommissionTableAdapter = Nothing
        Me.TableAdapterManager.ProductTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.PromotionsTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Nothing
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
        Me.TableAdapterManager.smsTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
        Me.TableAdapterManager.TerminationTableAdapter = Nothing
        Me.TableAdapterManager.testTableAdapter = Nothing
        Me.TableAdapterManager.TitleTableAdapter = Me.TitleTableAdapter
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
        'PastoralDataGridView
        '
        Me.PastoralDataGridView.AllowUserToAddRows = False
        Me.PastoralDataGridView.AllowUserToDeleteRows = False
        Me.PastoralDataGridView.AllowUserToOrderColumns = True
        Me.PastoralDataGridView.AutoGenerateColumns = False
        Me.PastoralDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PastoralDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgridPastoralID, Me.dgridTitleID, Me.dgridFirstName, Me.dgridMiddleName, Me.dgridSurname, Me.dgridDateOfBirth, Me.dgridIDNo, Me.dgridPPNo, Me.dgridPOBox, Me.dgridPostalCode, Me.dgridEstate, Me.dgridRoad, Me.dgridTown, Me.dgridTel, Me.dgridFax, Me.dgridEmail, Me.dgridWebsite, Me.dgridActive, Me.dgridLastUpdated})
        Me.PastoralDataGridView.DataSource = Me.PastoralBindingSource
        Me.PastoralDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PastoralDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.PastoralDataGridView.Name = "PastoralDataGridView"
        Me.PastoralDataGridView.ReadOnly = True
        Me.PastoralDataGridView.RowHeadersVisible = False
        Me.PastoralDataGridView.Size = New System.Drawing.Size(707, 556)
        Me.PastoralDataGridView.TabIndex = 0
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'dgridPastoralID
        '
        Me.dgridPastoralID.DataPropertyName = "PastoralID"
        Me.dgridPastoralID.HeaderText = "PastoralID"
        Me.dgridPastoralID.Name = "dgridPastoralID"
        Me.dgridPastoralID.ReadOnly = True
        Me.dgridPastoralID.Visible = False
        '
        'dgridTitleID
        '
        Me.dgridTitleID.DataPropertyName = "TitleID"
        Me.dgridTitleID.DataSource = Me.TitleBindingSource
        Me.dgridTitleID.DisplayMember = "Title"
        Me.dgridTitleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgridTitleID.HeaderText = "Title"
        Me.dgridTitleID.Name = "dgridTitleID"
        Me.dgridTitleID.ReadOnly = True
        Me.dgridTitleID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgridTitleID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgridTitleID.ValueMember = "TitleID"
        '
        'dgridFirstName
        '
        Me.dgridFirstName.DataPropertyName = "FirstName"
        Me.dgridFirstName.HeaderText = "FirstName"
        Me.dgridFirstName.Name = "dgridFirstName"
        Me.dgridFirstName.ReadOnly = True
        '
        'dgridMiddleName
        '
        Me.dgridMiddleName.DataPropertyName = "MiddleName"
        Me.dgridMiddleName.HeaderText = "MiddleName"
        Me.dgridMiddleName.Name = "dgridMiddleName"
        Me.dgridMiddleName.ReadOnly = True
        '
        'dgridSurname
        '
        Me.dgridSurname.DataPropertyName = "Surname"
        Me.dgridSurname.HeaderText = "Surname"
        Me.dgridSurname.Name = "dgridSurname"
        Me.dgridSurname.ReadOnly = True
        '
        'dgridDateOfBirth
        '
        Me.dgridDateOfBirth.DataPropertyName = "DateOfBirth"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "d"
        Me.dgridDateOfBirth.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgridDateOfBirth.HeaderText = "Date of Birth"
        Me.dgridDateOfBirth.Name = "dgridDateOfBirth"
        Me.dgridDateOfBirth.ReadOnly = True
        '
        'dgridIDNo
        '
        Me.dgridIDNo.DataPropertyName = "IDNo"
        Me.dgridIDNo.HeaderText = "IDNo"
        Me.dgridIDNo.Name = "dgridIDNo"
        Me.dgridIDNo.ReadOnly = True
        '
        'dgridPPNo
        '
        Me.dgridPPNo.DataPropertyName = "PPNo"
        Me.dgridPPNo.HeaderText = "PPNo"
        Me.dgridPPNo.Name = "dgridPPNo"
        Me.dgridPPNo.ReadOnly = True
        '
        'dgridPOBox
        '
        Me.dgridPOBox.DataPropertyName = "POBox"
        Me.dgridPOBox.HeaderText = "PO Box"
        Me.dgridPOBox.Name = "dgridPOBox"
        Me.dgridPOBox.ReadOnly = True
        '
        'dgridPostalCode
        '
        Me.dgridPostalCode.DataPropertyName = "PostalCode"
        Me.dgridPostalCode.HeaderText = "Postal Code"
        Me.dgridPostalCode.Name = "dgridPostalCode"
        Me.dgridPostalCode.ReadOnly = True
        '
        'dgridEstate
        '
        Me.dgridEstate.DataPropertyName = "Estate"
        Me.dgridEstate.HeaderText = "Estate"
        Me.dgridEstate.Name = "dgridEstate"
        Me.dgridEstate.ReadOnly = True
        '
        'dgridRoad
        '
        Me.dgridRoad.DataPropertyName = "Road"
        Me.dgridRoad.HeaderText = "Road"
        Me.dgridRoad.Name = "dgridRoad"
        Me.dgridRoad.ReadOnly = True
        '
        'dgridTown
        '
        Me.dgridTown.DataPropertyName = "Town"
        Me.dgridTown.HeaderText = "Town"
        Me.dgridTown.Name = "dgridTown"
        Me.dgridTown.ReadOnly = True
        '
        'dgridTel
        '
        Me.dgridTel.DataPropertyName = "Tel"
        Me.dgridTel.HeaderText = "Tel"
        Me.dgridTel.Name = "dgridTel"
        Me.dgridTel.ReadOnly = True
        '
        'dgridFax
        '
        Me.dgridFax.DataPropertyName = "Fax"
        Me.dgridFax.HeaderText = "Fax"
        Me.dgridFax.Name = "dgridFax"
        Me.dgridFax.ReadOnly = True
        '
        'dgridEmail
        '
        Me.dgridEmail.DataPropertyName = "Email"
        Me.dgridEmail.HeaderText = "Email"
        Me.dgridEmail.Name = "dgridEmail"
        Me.dgridEmail.ReadOnly = True
        '
        'dgridWebsite
        '
        Me.dgridWebsite.DataPropertyName = "Website"
        Me.dgridWebsite.HeaderText = "Website"
        Me.dgridWebsite.Name = "dgridWebsite"
        Me.dgridWebsite.ReadOnly = True
        '
        'dgridActive
        '
        Me.dgridActive.DataPropertyName = "Active"
        Me.dgridActive.HeaderText = "Active"
        Me.dgridActive.Name = "dgridActive"
        Me.dgridActive.ReadOnly = True
        Me.dgridActive.Visible = False
        '
        'dgridLastUpdated
        '
        Me.dgridLastUpdated.DataPropertyName = "LastUpdated"
        Me.dgridLastUpdated.HeaderText = "LastUpdated"
        Me.dgridLastUpdated.Name = "dgridLastUpdated"
        Me.dgridLastUpdated.ReadOnly = True
        Me.dgridLastUpdated.Visible = False
        '
        'PastoralList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(813, 560)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "PastoralList"
        Me.Text = " Pastoral List"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PastoralBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PastoralDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents PastoralBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PastoralTableAdapter As ChurchManagement.MainDataSetTableAdapters.PastoralTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents PastoralDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TitleTableAdapter As ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents dgridPastoralID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridTitleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgridFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridMiddleName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridDateOfBirth As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridIDNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridPPNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridPOBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridPostalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridEstate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridRoad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridTown As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridTel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridFax As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridWebsite As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
