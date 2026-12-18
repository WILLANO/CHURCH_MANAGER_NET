<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpProjectDialog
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
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim ProjectIDLabel As System.Windows.Forms.Label
        Dim PercentageLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpProjectDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmployeeEditButton = New System.Windows.Forms.Button()
        Me.ProjectEditButton = New System.Windows.Forms.Button()
        Me.ProjectIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeProjectBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PercentageTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.EmployeeProjectTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeProjectTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.ProjectsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter()
        Me.ProjectTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProjectTableAdapter()
        Me.ProjectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        ProjectIDLabel = New System.Windows.Forms.Label()
        PercentageLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmployeeProjectBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.ProjectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(6, 13)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(56, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee:"
        '
        'ProjectIDLabel
        '
        ProjectIDLabel.AutoSize = True
        ProjectIDLabel.Location = New System.Drawing.Point(6, 39)
        ProjectIDLabel.Name = "ProjectIDLabel"
        ProjectIDLabel.Size = New System.Drawing.Size(43, 13)
        ProjectIDLabel.TabIndex = 4
        ProjectIDLabel.Text = "Project:"
        '
        'PercentageLabel
        '
        PercentageLabel.AutoSize = True
        PercentageLabel.Location = New System.Drawing.Point(6, 67)
        PercentageLabel.Name = "PercentageLabel"
        PercentageLabel.Size = New System.Drawing.Size(65, 13)
        PercentageLabel.TabIndex = 6
        PercentageLabel.Text = "Percentage:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(5, 72)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 8
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmployeeEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ProjectEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ProjectIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(ProjectIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(PercentageLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PercentageTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(536, 295)
        Me.SplitContainer1.SplitterDistance = 442
        Me.SplitContainer1.TabIndex = 0
        '
        'EmployeeEditButton
        '
        Me.EmployeeEditButton.Image = Global.ChurchManagement.My.Resources.Resources.pencilSmall
        Me.EmployeeEditButton.Location = New System.Drawing.Point(293, 9)
        Me.EmployeeEditButton.Name = "EmployeeEditButton"
        Me.EmployeeEditButton.Size = New System.Drawing.Size(25, 21)
        Me.EmployeeEditButton.TabIndex = 10
        Me.EmployeeEditButton.UseVisualStyleBackColor = True
        '
        'ProjectEditButton
        '
        Me.ProjectEditButton.Image = Global.ChurchManagement.My.Resources.Resources.pencilSmall
        Me.ProjectEditButton.Location = New System.Drawing.Point(293, 36)
        Me.ProjectEditButton.Name = "ProjectEditButton"
        Me.ProjectEditButton.Size = New System.Drawing.Size(25, 21)
        Me.ProjectEditButton.TabIndex = 11
        Me.ProjectEditButton.UseVisualStyleBackColor = True
        '
        'ProjectIDComboBox
        '
        Me.ProjectIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeProjectBindingSource, "ProjectID", True))
        Me.ProjectIDComboBox.FormattingEnabled = True
        Me.ProjectIDComboBox.Location = New System.Drawing.Point(118, 37)
        Me.ProjectIDComboBox.Name = "ProjectIDComboBox"
        Me.ProjectIDComboBox.Size = New System.Drawing.Size(174, 21)
        Me.ProjectIDComboBox.TabIndex = 9
        '
        'EmployeeProjectBindingSource
        '
        Me.EmployeeProjectBindingSource.DataMember = "EmployeeProject"
        Me.EmployeeProjectBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeProjectBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(118, 10)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(174, 21)
        Me.EmployeeIDComboBox.TabIndex = 8
        '
        'PercentageTextBox
        '
        Me.PercentageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeProjectBindingSource, "Percentage", True))
        Me.PercentageTextBox.Location = New System.Drawing.Point(118, 64)
        Me.PercentageTextBox.Name = "PercentageTextBox"
        Me.PercentageTextBox.Size = New System.Drawing.Size(200, 20)
        Me.PercentageTextBox.TabIndex = 7
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(86, 291)
        Me.SplitContainer2.SplitterDistance = 247
        Me.SplitContainer2.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(4, 3)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 4
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(4, 32)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 6
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmployeeProjectBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(8, 95)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(60, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 9
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(4, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 5
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'EmployeeProjectTableAdapter
        '
        Me.EmployeeProjectTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.EmployeeProjectTableAdapter = Me.EmployeeProjectTableAdapter
        Me.TableAdapterManager.EmployeeTableAdapter = Nothing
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
        Me.TableAdapterManager.ProjectsTableAdapter = Me.ProjectsTableAdapter
        Me.TableAdapterManager.ProjectTableAdapter = Me.ProjectTableAdapter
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
        'ProjectsTableAdapter
        '
        Me.ProjectsTableAdapter.ClearBeforeFill = True
        '
        'ProjectTableAdapter
        '
        Me.ProjectTableAdapter.ClearBeforeFill = True
        '
        'ProjectsBindingSource
        '
        Me.ProjectsBindingSource.DataMember = "Projects"
        Me.ProjectsBindingSource.DataSource = Me.MyDataSet
        '
        'ProjectBindingSource
        '
        Me.ProjectBindingSource.DataMember = "Project"
        Me.ProjectBindingSource.DataSource = Me.MyDataSet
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
        'EmpProjectDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(536, 295)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpProjectDialog"
        Me.Text = "Employee Project Detail"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmployeeProjectBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.ProjectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents EmployeeProjectBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeProjectTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeeProjectTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ProjectIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PercentageTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EmployeeEditButton As System.Windows.Forms.Button
    Friend WithEvents ProjectEditButton As System.Windows.Forms.Button
    Friend WithEvents ProjectsTableAdapter As ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter
    Friend WithEvents ProjectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectTableAdapter As ChurchManagement.MainDataSetTableAdapters.ProjectTableAdapter
    Friend WithEvents ProjectBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter
End Class
