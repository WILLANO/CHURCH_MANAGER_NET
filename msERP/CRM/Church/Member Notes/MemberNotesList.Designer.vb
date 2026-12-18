<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MemberNotesList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MemberNotesList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.CustomerNoteDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgridNoteID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridMemberName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridNote = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerNoteBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.CustomerNoteTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerNoteTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.CustomerNoteDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerNoteBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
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
        Me.SplitContainer1.Size = New System.Drawing.Size(682, 372)
        Me.SplitContainer1.SplitterDistance = 580
        Me.SplitContainer1.TabIndex = 23
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.CustomerNoteDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(580, 372)
        Me.Panel2.TabIndex = 0
        '
        'CustomerNoteDataGridView
        '
        Me.CustomerNoteDataGridView.AllowUserToAddRows = False
        Me.CustomerNoteDataGridView.AllowUserToDeleteRows = False
        Me.CustomerNoteDataGridView.AllowUserToOrderColumns = True
        Me.CustomerNoteDataGridView.AutoGenerateColumns = False
        Me.CustomerNoteDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.CustomerNoteDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgridNoteID, Me.dgridCustomerID, Me.dgridMemberName, Me.dgridDated, Me.dgridNote, Me.dgridLastUpdated})
        Me.CustomerNoteDataGridView.DataSource = Me.CustomerNoteBindingSource
        Me.CustomerNoteDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CustomerNoteDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.CustomerNoteDataGridView.Name = "CustomerNoteDataGridView"
        Me.CustomerNoteDataGridView.ReadOnly = True
        Me.CustomerNoteDataGridView.RowHeadersVisible = False
        Me.CustomerNoteDataGridView.Size = New System.Drawing.Size(576, 368)
        Me.CustomerNoteDataGridView.TabIndex = 0
        '
        'dgridNoteID
        '
        Me.dgridNoteID.DataPropertyName = "NoteID"
        Me.dgridNoteID.HeaderText = "NoteID"
        Me.dgridNoteID.Name = "dgridNoteID"
        Me.dgridNoteID.ReadOnly = True
        Me.dgridNoteID.Visible = False
        '
        'dgridCustomerID
        '
        Me.dgridCustomerID.DataPropertyName = "CustomerID"
        Me.dgridCustomerID.HeaderText = "MemberID"
        Me.dgridCustomerID.Name = "dgridCustomerID"
        Me.dgridCustomerID.ReadOnly = True
        Me.dgridCustomerID.Visible = False
        '
        'dgridMemberName
        '
        Me.dgridMemberName.HeaderText = "Member"
        Me.dgridMemberName.Name = "dgridMemberName"
        Me.dgridMemberName.ReadOnly = True
        Me.dgridMemberName.Width = 180
        '
        'dgridDated
        '
        Me.dgridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "d"
        Me.dgridDated.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgridDated.HeaderText = "Date"
        Me.dgridDated.Name = "dgridDated"
        Me.dgridDated.ReadOnly = True
        '
        'dgridNote
        '
        Me.dgridNote.DataPropertyName = "Note"
        Me.dgridNote.HeaderText = "Note"
        Me.dgridNote.Name = "dgridNote"
        Me.dgridNote.ReadOnly = True
        Me.dgridNote.Width = 280
        '
        'dgridLastUpdated
        '
        Me.dgridLastUpdated.DataPropertyName = "LastUpdated"
        Me.dgridLastUpdated.HeaderText = "LastUpdated"
        Me.dgridLastUpdated.Name = "dgridLastUpdated"
        Me.dgridLastUpdated.ReadOnly = True
        Me.dgridLastUpdated.Visible = False
        '
        'CustomerNoteBindingSource
        '
        Me.CustomerNoteBindingSource.DataMember = "CustomerNote"
        Me.CustomerNoteBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.DeleteButton)
        Me.Panel1.Controls.Add(Me.AddButton)
        Me.Panel1.Controls.Add(Me.CloneButton)
        Me.Panel1.Controls.Add(Me.EditButton)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 372)
        Me.Panel1.TabIndex = 0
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
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(9, 68)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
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
        'DeleteButton
        '
        Me.DeleteButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DeleteButton.Location = New System.Drawing.Point(9, 335)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'CustomerNoteTableAdapter
        '
        Me.CustomerNoteTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.CustomerNoteTableAdapter = Me.CustomerNoteTableAdapter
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
        Me.TableAdapterManager.VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.VacancyTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'MemberNotesList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(682, 372)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "MemberNotesList"
        Me.Text = " Member Notes List"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.CustomerNoteDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerNoteBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents CustomerNoteBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerNoteTableAdapter As ChurchManagement.MainDataSetTableAdapters.CustomerNoteTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents CustomerNoteDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents dgridNoteID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridMemberName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridNote As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
End Class
