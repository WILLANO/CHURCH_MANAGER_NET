<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpBankDialog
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
        Dim BankIDLabel As System.Windows.Forms.Label
        Dim AccountNoLabel As System.Windows.Forms.Label
        Dim CurrencyIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpBankDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.CurrencyEditButton = New System.Windows.Forms.Button()
        Me.EmployeeEditButton = New System.Windows.Forms.Button()
        Me.BankEditButton = New System.Windows.Forms.Button()
        Me.CurrencyIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeBankBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.BankIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AccountNoTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.EmployeeBankTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeBankTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.BankListTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BankListTableAdapter()
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BankListBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        EmployeeIDLabel = New System.Windows.Forms.Label()
        BankIDLabel = New System.Windows.Forms.Label()
        AccountNoLabel = New System.Windows.Forms.Label()
        CurrencyIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmployeeBankBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BankListBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'BankIDLabel
        '
        BankIDLabel.AutoSize = True
        BankIDLabel.Location = New System.Drawing.Point(6, 39)
        BankIDLabel.Name = "BankIDLabel"
        BankIDLabel.Size = New System.Drawing.Size(35, 13)
        BankIDLabel.TabIndex = 4
        BankIDLabel.Text = "Bank:"
        '
        'AccountNoLabel
        '
        AccountNoLabel.AutoSize = True
        AccountNoLabel.Location = New System.Drawing.Point(5, 93)
        AccountNoLabel.Name = "AccountNoLabel"
        AccountNoLabel.Size = New System.Drawing.Size(67, 13)
        AccountNoLabel.TabIndex = 6
        AccountNoLabel.Text = "Account No:"
        '
        'CurrencyIDLabel
        '
        CurrencyIDLabel.AutoSize = True
        CurrencyIDLabel.Location = New System.Drawing.Point(6, 69)
        CurrencyIDLabel.Name = "CurrencyIDLabel"
        CurrencyIDLabel.Size = New System.Drawing.Size(52, 13)
        CurrencyIDLabel.TabIndex = 8
        CurrencyIDLabel.Text = "Currency:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(6, 69)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 10
        LastUpdatedLabel.Text = "Last Updated:"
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
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.CurrencyEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmployeeEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BankEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CurrencyIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BankIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(BankIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(AccountNoLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AccountNoTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(CurrencyIDLabel)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(522, 298)
        Me.SplitContainer1.SplitterDistance = 421
        Me.SplitContainer1.TabIndex = 0
        '
        'CurrencyEditButton
        '
        Me.CurrencyEditButton.Image = Global.ChurchManagement.My.Resources.Resources.pencilSmall
        Me.CurrencyEditButton.Location = New System.Drawing.Point(317, 62)
        Me.CurrencyEditButton.Name = "CurrencyEditButton"
        Me.CurrencyEditButton.Size = New System.Drawing.Size(25, 21)
        Me.CurrencyEditButton.TabIndex = 14
        Me.CurrencyEditButton.UseVisualStyleBackColor = True
        '
        'EmployeeEditButton
        '
        Me.EmployeeEditButton.Image = Global.ChurchManagement.My.Resources.Resources.pencilSmall
        Me.EmployeeEditButton.Location = New System.Drawing.Point(317, 9)
        Me.EmployeeEditButton.Name = "EmployeeEditButton"
        Me.EmployeeEditButton.Size = New System.Drawing.Size(25, 21)
        Me.EmployeeEditButton.TabIndex = 12
        Me.EmployeeEditButton.UseVisualStyleBackColor = True
        '
        'BankEditButton
        '
        Me.BankEditButton.Image = Global.ChurchManagement.My.Resources.Resources.pencilSmall
        Me.BankEditButton.Location = New System.Drawing.Point(317, 35)
        Me.BankEditButton.Name = "BankEditButton"
        Me.BankEditButton.Size = New System.Drawing.Size(25, 21)
        Me.BankEditButton.TabIndex = 13
        Me.BankEditButton.UseVisualStyleBackColor = True
        '
        'CurrencyIDComboBox
        '
        Me.CurrencyIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBankBindingSource, "CurrencyID", True))
        Me.CurrencyIDComboBox.FormattingEnabled = True
        Me.CurrencyIDComboBox.Location = New System.Drawing.Point(82, 63)
        Me.CurrencyIDComboBox.Name = "CurrencyIDComboBox"
        Me.CurrencyIDComboBox.Size = New System.Drawing.Size(237, 21)
        Me.CurrencyIDComboBox.TabIndex = 11
        '
        'EmployeeBankBindingSource
        '
        Me.EmployeeBankBindingSource.DataMember = "EmployeeBank"
        Me.EmployeeBankBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'BankIDComboBox
        '
        Me.BankIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBankBindingSource, "BankID", True))
        Me.BankIDComboBox.FormattingEnabled = True
        Me.BankIDComboBox.Location = New System.Drawing.Point(82, 36)
        Me.BankIDComboBox.Name = "BankIDComboBox"
        Me.BankIDComboBox.Size = New System.Drawing.Size(237, 21)
        Me.BankIDComboBox.TabIndex = 10
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBankBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(82, 10)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(237, 21)
        Me.EmployeeIDComboBox.TabIndex = 9
        '
        'AccountNoTextBox
        '
        Me.AccountNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBankBindingSource, "AccountNo", True))
        Me.AccountNoTextBox.Location = New System.Drawing.Point(82, 90)
        Me.AccountNoTextBox.Name = "AccountNoTextBox"
        Me.AccountNoTextBox.Size = New System.Drawing.Size(260, 20)
        Me.AccountNoTextBox.TabIndex = 7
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
        Me.SplitContainer2.Size = New System.Drawing.Size(93, 294)
        Me.SplitContainer2.SplitterDistance = 248
        Me.SplitContainer2.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(9, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 7
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(9, 39)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 9
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmployeeBankBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(9, 91)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(59, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 11
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(9, 9)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 8
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'EmployeeBankTableAdapter
        '
        Me.EmployeeBankTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.BankListTableAdapter = Me.BankListTableAdapter
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager.CalendarYearTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.ConstantTableAdapter = Nothing
        Me.TableAdapterManager.CountryTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Me.CurrencyTableAdapter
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
        Me.TableAdapterManager.EmployeeBankTableAdapter = Me.EmployeeBankTableAdapter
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
        'BankListTableAdapter
        '
        Me.BankListTableAdapter.ClearBeforeFill = True
        '
        'CurrencyTableAdapter
        '
        Me.CurrencyTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'CurrencyBindingSource
        '
        Me.CurrencyBindingSource.DataMember = "Currency"
        Me.CurrencyBindingSource.DataSource = Me.MyDataSet
        '
        'BankListBindingSource
        '
        Me.BankListBindingSource.DataMember = "BankList"
        Me.BankListBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpBankDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(522, 298)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpBankDialog"
        Me.Text = "Emp Bank Details"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmployeeBankBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BankListBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents EmployeeBankBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBankTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeeBankTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents CurrencyIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents BankIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents AccountNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CurrencyTableAdapter As ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BankListTableAdapter As ChurchManagement.MainDataSetTableAdapters.BankListTableAdapter
    Friend WithEvents BankListBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyEditButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeEditButton As System.Windows.Forms.Button
    Friend WithEvents BankEditButton As System.Windows.Forms.Button
End Class
