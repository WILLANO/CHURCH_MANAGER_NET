<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReminderSetting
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
        Dim RItemLabel As System.Windows.Forms.Label
        Dim DueDateLabel As System.Windows.Forms.Label
        Dim FrequencyLabel As System.Windows.Forms.Label
        Dim RecurringLabel As System.Windows.Forms.Label
        Dim PostNoRemindLabel As System.Windows.Forms.Label
        Dim PostRemindLabel As System.Windows.Forms.Label
        Dim RemindB4Label As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ReminderSetting))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.RemindB4RadioButton = New System.Windows.Forms.RadioButton()
        Me.RemindersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.PostRemindRadioButton = New System.Windows.Forms.RadioButton()
        Me.PostNoRemindRadioButton = New System.Windows.Forms.RadioButton()
        Me.FrequencyComboBox = New System.Windows.Forms.ComboBox()
        Me.IntervalsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RItemTextBox = New System.Windows.Forms.TextBox()
        Me.DueDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.RecurringCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.RemindersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.RemindersTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        RItemLabel = New System.Windows.Forms.Label()
        DueDateLabel = New System.Windows.Forms.Label()
        FrequencyLabel = New System.Windows.Forms.Label()
        RecurringLabel = New System.Windows.Forms.Label()
        PostNoRemindLabel = New System.Windows.Forms.Label()
        PostRemindLabel = New System.Windows.Forms.Label()
        RemindB4Label = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.RemindersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.IntervalsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RItemLabel
        '
        RItemLabel.AutoSize = True
        RItemLabel.Location = New System.Drawing.Point(8, 16)
        RItemLabel.Name = "RItemLabel"
        RItemLabel.Size = New System.Drawing.Size(86, 13)
        RItemLabel.TabIndex = 2
        RItemLabel.Text = "Reminder Name:"
        '
        'DueDateLabel
        '
        DueDateLabel.AutoSize = True
        DueDateLabel.Location = New System.Drawing.Point(8, 43)
        DueDateLabel.Name = "DueDateLabel"
        DueDateLabel.Size = New System.Drawing.Size(83, 13)
        DueDateLabel.TabIndex = 10
        DueDateLabel.Text = "First Rem. Date:"
        '
        'FrequencyLabel
        '
        FrequencyLabel.AutoSize = True
        FrequencyLabel.Location = New System.Drawing.Point(131, 68)
        FrequencyLabel.Name = "FrequencyLabel"
        FrequencyLabel.Size = New System.Drawing.Size(60, 13)
        FrequencyLabel.TabIndex = 12
        FrequencyLabel.Text = "Frequency:"
        '
        'RecurringLabel
        '
        RecurringLabel.AutoSize = True
        RecurringLabel.Location = New System.Drawing.Point(8, 68)
        RecurringLabel.Name = "RecurringLabel"
        RecurringLabel.Size = New System.Drawing.Size(56, 13)
        RecurringLabel.TabIndex = 14
        RecurringLabel.Text = "Recurring:"
        '
        'PostNoRemindLabel
        '
        PostNoRemindLabel.AutoSize = True
        PostNoRemindLabel.Location = New System.Drawing.Point(10, 183)
        PostNoRemindLabel.Name = "PostNoRemindLabel"
        PostNoRemindLabel.Size = New System.Drawing.Size(111, 13)
        PostNoRemindLabel.TabIndex = 44
        PostNoRemindLabel.Text = "Post, don't remind me:"
        '
        'PostRemindLabel
        '
        PostRemindLabel.AutoSize = True
        PostRemindLabel.Location = New System.Drawing.Point(10, 153)
        PostRemindLabel.Name = "PostRemindLabel"
        PostRemindLabel.Size = New System.Drawing.Size(103, 13)
        PostRemindLabel.TabIndex = 43
        PostRemindLabel.Text = "Post and remind me:"
        '
        'RemindB4Label
        '
        RemindB4Label.AutoSize = True
        RemindB4Label.Location = New System.Drawing.Point(10, 123)
        RemindB4Label.Name = "RemindB4Label"
        RemindB4Label.Size = New System.Drawing.Size(133, 13)
        RemindB4Label.TabIndex = 42
        RemindB4Label.Text = "Remind me before posting:"
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.RemindB4RadioButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PostRemindRadioButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PostNoRemindRadioButton)
        Me.SplitContainer1.Panel1.Controls.Add(PostNoRemindLabel)
        Me.SplitContainer1.Panel1.Controls.Add(PostRemindLabel)
        Me.SplitContainer1.Panel1.Controls.Add(RemindB4Label)
        Me.SplitContainer1.Panel1.Controls.Add(Me.FrequencyComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(RItemLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.RItemTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(DueDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DueDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(FrequencyLabel)
        Me.SplitContainer1.Panel1.Controls.Add(RecurringLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.RecurringCheckBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer1.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer1.Size = New System.Drawing.Size(392, 262)
        Me.SplitContainer1.SplitterDistance = 217
        Me.SplitContainer1.TabIndex = 2
        '
        'RemindB4RadioButton
        '
        Me.RemindB4RadioButton.AutoSize = True
        Me.RemindB4RadioButton.Checked = True
        Me.RemindB4RadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.RemindersBindingSource, "RemindB4", True))
        Me.RemindB4RadioButton.Location = New System.Drawing.Point(149, 123)
        Me.RemindB4RadioButton.Name = "RemindB4RadioButton"
        Me.RemindB4RadioButton.Size = New System.Drawing.Size(14, 13)
        Me.RemindB4RadioButton.TabIndex = 39
        Me.RemindB4RadioButton.TabStop = True
        Me.RemindB4RadioButton.UseVisualStyleBackColor = True
        '
        'RemindersBindingSource
        '
        Me.RemindersBindingSource.DataMember = "Reminders"
        Me.RemindersBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "mainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PostRemindRadioButton
        '
        Me.PostRemindRadioButton.AutoSize = True
        Me.PostRemindRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.RemindersBindingSource, "PostRemind", True))
        Me.PostRemindRadioButton.Location = New System.Drawing.Point(149, 153)
        Me.PostRemindRadioButton.Name = "PostRemindRadioButton"
        Me.PostRemindRadioButton.Size = New System.Drawing.Size(14, 13)
        Me.PostRemindRadioButton.TabIndex = 40
        Me.PostRemindRadioButton.UseVisualStyleBackColor = True
        '
        'PostNoRemindRadioButton
        '
        Me.PostNoRemindRadioButton.AutoSize = True
        Me.PostNoRemindRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.RemindersBindingSource, "PostNoRemind", True))
        Me.PostNoRemindRadioButton.Location = New System.Drawing.Point(149, 183)
        Me.PostNoRemindRadioButton.Name = "PostNoRemindRadioButton"
        Me.PostNoRemindRadioButton.Size = New System.Drawing.Size(14, 13)
        Me.PostNoRemindRadioButton.TabIndex = 41
        Me.PostNoRemindRadioButton.UseVisualStyleBackColor = True
        '
        'FrequencyComboBox
        '
        Me.FrequencyComboBox.DataSource = Me.IntervalsBindingSource
        Me.FrequencyComboBox.DisplayMember = "IntervalName"
        Me.FrequencyComboBox.FormattingEnabled = True
        Me.FrequencyComboBox.Location = New System.Drawing.Point(197, 65)
        Me.FrequencyComboBox.Name = "FrequencyComboBox"
        Me.FrequencyComboBox.Size = New System.Drawing.Size(166, 21)
        Me.FrequencyComboBox.TabIndex = 38
        Me.FrequencyComboBox.ValueMember = "IntervalID"
        '
        'IntervalsBindingSource
        '
        Me.IntervalsBindingSource.DataMember = "Intervals"
        Me.IntervalsBindingSource.DataSource = Me.MyDataSet
        '
        'RItemTextBox
        '
        Me.RItemTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.RemindersBindingSource, "rItem", True))
        Me.RItemTextBox.Location = New System.Drawing.Point(101, 13)
        Me.RItemTextBox.Name = "RItemTextBox"
        Me.RItemTextBox.Size = New System.Drawing.Size(262, 20)
        Me.RItemTextBox.TabIndex = 3
        '
        'DueDateDateTimePicker
        '
        Me.DueDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.RemindersBindingSource, "DueDate", True))
        Me.DueDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DueDateDateTimePicker.Location = New System.Drawing.Point(101, 39)
        Me.DueDateDateTimePicker.Name = "DueDateDateTimePicker"
        Me.DueDateDateTimePicker.Size = New System.Drawing.Size(262, 20)
        Me.DueDateDateTimePicker.TabIndex = 11
        '
        'RecurringCheckBox
        '
        Me.RecurringCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.RemindersBindingSource, "Recurring", True))
        Me.RecurringCheckBox.Location = New System.Drawing.Point(101, 66)
        Me.RecurringCheckBox.Name = "RecurringCheckBox"
        Me.RecurringCheckBox.Size = New System.Drawing.Size(16, 21)
        Me.RecurringCheckBox.TabIndex = 15
        Me.RecurringCheckBox.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(300, 10)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(10, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'RemindersTableAdapter
        '
        Me.RemindersTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.RemindersTableAdapter = Me.RemindersTableAdapter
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
        'ReminderSetting
        '
        Me.AcceptButton = Me.SaveButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.CancelBtn
        Me.ClientSize = New System.Drawing.Size(392, 262)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(408, 300)
        Me.MinimumSize = New System.Drawing.Size(408, 186)
        Me.Name = "ReminderSetting"
        Me.Text = " Reminder Setting"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.RemindersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.IntervalsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents RemindersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RemindersTableAdapter As MainDataSetTableAdapters.RemindersTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents FrequencyComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RItemTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DueDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents RecurringCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents IntervalsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RemindB4RadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PostRemindRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PostNoRemindRadioButton As System.Windows.Forms.RadioButton

End Class
