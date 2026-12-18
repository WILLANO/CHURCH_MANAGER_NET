<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpDeductionDialog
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
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim PayeeIDLabel As System.Windows.Forms.Label
        Dim ItemsLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim RateLabel As System.Windows.Forms.Label
        Dim QuanLabel As System.Windows.Forms.Label
        Dim AmountLabel As System.Windows.Forms.Label
        Dim ChargedLabel As System.Windows.Forms.Label
        Dim DateChargedLabel As System.Windows.Forms.Label
        Dim DedIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim DeductionsNoLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpDeductionDialog))
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpDeductionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsTextBox = New System.Windows.Forms.TextBox()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.AddPayeeButton = New System.Windows.Forms.Button()
        Me.PayeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RateTextBox = New System.Windows.Forms.TextBox()
        Me.QuanTextBox = New System.Windows.Forms.TextBox()
        Me.AmountTextBox = New System.Windows.Forms.TextBox()
        Me.ChargedCheckBox = New System.Windows.Forms.CheckBox()
        Me.DateChargedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.DedIDTextBox = New System.Windows.Forms.TextBox()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.AnniversaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AnniversaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnniversaryTableAdapter()
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.EmpDeductionsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpDeductionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDeductionsTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.DeductionsNoTextBox = New System.Windows.Forms.TextBox()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        PayeeIDLabel = New System.Windows.Forms.Label()
        ItemsLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        RateLabel = New System.Windows.Forms.Label()
        QuanLabel = New System.Windows.Forms.Label()
        AmountLabel = New System.Windows.Forms.Label()
        ChargedLabel = New System.Windows.Forms.Label()
        DateChargedLabel = New System.Windows.Forms.Label()
        DedIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        DeductionsNoLabel = New System.Windows.Forms.Label()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpDeductionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpDeductionsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(8, 14)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee :"
        '
        'PayeeIDLabel
        '
        PayeeIDLabel.AutoSize = True
        PayeeIDLabel.Location = New System.Drawing.Point(8, 71)
        PayeeIDLabel.Name = "PayeeIDLabel"
        PayeeIDLabel.Size = New System.Drawing.Size(43, 13)
        PayeeIDLabel.TabIndex = 4
        PayeeIDLabel.Text = "Payee :"
        '
        'ItemsLabel
        '
        ItemsLabel.AutoSize = True
        ItemsLabel.Location = New System.Drawing.Point(8, 98)
        ItemsLabel.Name = "ItemsLabel"
        ItemsLabel.Size = New System.Drawing.Size(35, 13)
        ItemsLabel.TabIndex = 6
        ItemsLabel.Text = "Items:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(8, 124)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 8
        DescriptionLabel.Text = "Description:"
        '
        'RateLabel
        '
        RateLabel.AutoSize = True
        RateLabel.Location = New System.Drawing.Point(8, 186)
        RateLabel.Name = "RateLabel"
        RateLabel.Size = New System.Drawing.Size(33, 13)
        RateLabel.TabIndex = 10
        RateLabel.Text = "Rate:"
        '
        'QuanLabel
        '
        QuanLabel.AutoSize = True
        QuanLabel.Location = New System.Drawing.Point(248, 186)
        QuanLabel.Name = "QuanLabel"
        QuanLabel.Size = New System.Drawing.Size(36, 13)
        QuanLabel.TabIndex = 12
        QuanLabel.Text = "Quan:"
        '
        'AmountLabel
        '
        AmountLabel.AutoSize = True
        AmountLabel.Location = New System.Drawing.Point(8, 212)
        AmountLabel.Name = "AmountLabel"
        AmountLabel.Size = New System.Drawing.Size(46, 13)
        AmountLabel.TabIndex = 14
        AmountLabel.Text = "Amount:"
        '
        'ChargedLabel
        '
        ChargedLabel.AutoSize = True
        ChargedLabel.Location = New System.Drawing.Point(8, 240)
        ChargedLabel.Name = "ChargedLabel"
        ChargedLabel.Size = New System.Drawing.Size(50, 13)
        ChargedLabel.TabIndex = 16
        ChargedLabel.Text = "Charged:"
        '
        'DateChargedLabel
        '
        DateChargedLabel.AutoSize = True
        DateChargedLabel.Location = New System.Drawing.Point(8, 269)
        DateChargedLabel.Name = "DateChargedLabel"
        DateChargedLabel.Size = New System.Drawing.Size(76, 13)
        DateChargedLabel.TabIndex = 18
        DateChargedLabel.Text = "Date Charged:"
        '
        'DedIDLabel
        '
        DedIDLabel.AutoSize = True
        DedIDLabel.Location = New System.Drawing.Point(14, 209)
        DedIDLabel.Name = "DedIDLabel"
        DedIDLabel.Size = New System.Drawing.Size(44, 13)
        DedIDLabel.TabIndex = 0
        DedIDLabel.Text = "Ded ID:"
        DedIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(8, 160)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 20
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'DeductionsNoLabel
        '
        DeductionsNoLabel.AutoSize = True
        DeductionsNoLabel.Location = New System.Drawing.Point(8, 41)
        DeductionsNoLabel.Name = "DeductionsNoLabel"
        DeductionsNoLabel.Size = New System.Drawing.Size(81, 13)
        DeductionsNoLabel.TabIndex = 22
        DeductionsNoLabel.Text = "Deductions No:"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpDeductionsBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(90, 11)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(370, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'EmpDeductionsBindingSource
        '
        Me.EmpDeductionsBindingSource.DataMember = "EmpDeductions"
        Me.EmpDeductionsBindingSource.DataSource = Me.MyDataSet
        '
        'ItemsTextBox
        '
        Me.ItemsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDeductionsBindingSource, "Items", True))
        Me.ItemsTextBox.Location = New System.Drawing.Point(90, 95)
        Me.ItemsTextBox.Name = "ItemsTextBox"
        Me.ItemsTextBox.Size = New System.Drawing.Size(370, 20)
        Me.ItemsTextBox.TabIndex = 2
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDeductionsBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(90, 121)
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(370, 56)
        Me.DescriptionTextBox.TabIndex = 3
        '
        'AddPayeeButton
        '
        Me.AddPayeeButton.Location = New System.Drawing.Point(439, 68)
        Me.AddPayeeButton.Name = "AddPayeeButton"
        Me.AddPayeeButton.Size = New System.Drawing.Size(21, 21)
        Me.AddPayeeButton.TabIndex = 22
        Me.AddPayeeButton.Text = "+"
        Me.AddPayeeButton.UseVisualStyleBackColor = True
        '
        'PayeeIDComboBox
        '
        Me.PayeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpDeductionsBindingSource, "PayeeID", True))
        Me.PayeeIDComboBox.DataSource = Me.EmpPayeeBindingSource
        Me.PayeeIDComboBox.DisplayMember = "Surname"
        Me.PayeeIDComboBox.FormattingEnabled = True
        Me.PayeeIDComboBox.Location = New System.Drawing.Point(90, 68)
        Me.PayeeIDComboBox.Name = "PayeeIDComboBox"
        Me.PayeeIDComboBox.Size = New System.Drawing.Size(346, 21)
        Me.PayeeIDComboBox.TabIndex = 1
        Me.PayeeIDComboBox.ValueMember = "EmployeeID"
        '
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "Employee"
        Me.EmpPayeeBindingSource.DataSource = Me.MyDataSet
        '
        'RateTextBox
        '
        Me.RateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDeductionsBindingSource, "Rate", True))
        Me.RateTextBox.Location = New System.Drawing.Point(90, 183)
        Me.RateTextBox.Name = "RateTextBox"
        Me.RateTextBox.Size = New System.Drawing.Size(152, 20)
        Me.RateTextBox.TabIndex = 4
        Me.RateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'QuanTextBox
        '
        Me.QuanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDeductionsBindingSource, "Quan", True))
        Me.QuanTextBox.Location = New System.Drawing.Point(290, 183)
        Me.QuanTextBox.Name = "QuanTextBox"
        Me.QuanTextBox.Size = New System.Drawing.Size(170, 20)
        Me.QuanTextBox.TabIndex = 5
        Me.QuanTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'AmountTextBox
        '
        Me.AmountTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDeductionsBindingSource, "Amount", True))
        Me.AmountTextBox.Location = New System.Drawing.Point(90, 209)
        Me.AmountTextBox.Name = "AmountTextBox"
        Me.AmountTextBox.ReadOnly = True
        Me.AmountTextBox.Size = New System.Drawing.Size(370, 20)
        Me.AmountTextBox.TabIndex = 6
        Me.AmountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ChargedCheckBox
        '
        Me.ChargedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpDeductionsBindingSource, "Charged", True))
        Me.ChargedCheckBox.Location = New System.Drawing.Point(90, 235)
        Me.ChargedCheckBox.Name = "ChargedCheckBox"
        Me.ChargedCheckBox.Size = New System.Drawing.Size(18, 24)
        Me.ChargedCheckBox.TabIndex = 7
        '
        'DateChargedDateTimePicker
        '
        Me.DateChargedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpDeductionsBindingSource, "DateCharged", True))
        Me.DateChargedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateChargedDateTimePicker.Location = New System.Drawing.Point(90, 265)
        Me.DateChargedDateTimePicker.Name = "DateChargedDateTimePicker"
        Me.DateChargedDateTimePicker.Size = New System.Drawing.Size(370, 20)
        Me.DateChargedDateTimePicker.TabIndex = 8
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(11, 9)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(11, 272)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpDeductionsBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(11, 186)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(60, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 21
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(11, 52)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 34
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'DedIDTextBox
        '
        Me.DedIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDeductionsBindingSource, "DedID", True))
        Me.DedIDTextBox.Location = New System.Drawing.Point(17, 236)
        Me.DedIDTextBox.Name = "DedIDTextBox"
        Me.DedIDTextBox.Size = New System.Drawing.Size(47, 20)
        Me.DedIDTextBox.TabIndex = 1
        Me.DedIDTextBox.Visible = False
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'AnniversaryBindingSource
        '
        Me.AnniversaryBindingSource.DataMember = "Anniversary"
        Me.AnniversaryBindingSource.DataSource = Me.MyDataSet
        '
        'AnniversaryTableAdapter
        '
        Me.AnniversaryTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'EmpPayeeTableAdapter
        '
        Me.EmpPayeeTableAdapter.ClearBeforeFill = True
        '
        'EmpDeductionsBindingSource1
        '
        Me.EmpDeductionsBindingSource1.DataMember = "EmpDeductions"
        Me.EmpDeductionsBindingSource1.DataSource = Me.MyDataSet
        '
        'EmpDeductionsTableAdapter
        '
        Me.EmpDeductionsTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(DeductionsNoLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DeductionsNoTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddPayeeButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PayeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DateChargedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(DateChargedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ChargedCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(PayeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(ChargedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(ItemsLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AmountTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ItemsTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(AmountLabel)
        Me.SplitContainer2.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.QuanTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DescriptionTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(QuanLabel)
        Me.SplitContainer2.Panel1.Controls.Add(RateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RateTextBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(DedIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.DedIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(614, 308)
        Me.SplitContainer2.SplitterDistance = 510
        Me.SplitContainer2.TabIndex = 25
        '
        'DeductionsNoTextBox
        '
        Me.DeductionsNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpDeductionsBindingSource, "DeductionsNo", True))
        Me.DeductionsNoTextBox.Location = New System.Drawing.Point(90, 38)
        Me.DeductionsNoTextBox.Name = "DeductionsNoTextBox"
        Me.DeductionsNoTextBox.Size = New System.Drawing.Size(370, 20)
        Me.DeductionsNoTextBox.TabIndex = 23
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
        Me.TableAdapterManager.AnniversaryTableAdapter = Me.AnniversaryTableAdapter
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
        Me.TableAdapterManager.EmpDeductionsTableAdapter = Me.EmpDeductionsTableAdapter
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
        Me.TableAdapterManager.PayrollMonthTableAdapter = Me.PayrollMonthTableAdapter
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
        'EmpDeductionDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(614, 308)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpDeductionDialog"
        Me.Text = "Deduction Details"
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpDeductionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpDeductionsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpDeductionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AddPayeeButton As System.Windows.Forms.Button
    Friend WithEvents PayeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents QuanTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AmountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ChargedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DateChargedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DedIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents AnniversaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AnniversaryTableAdapter As MainDataSetTableAdapters.AnniversaryTableAdapter
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents EmpDeductionsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents EmpDeductionsTableAdapter As MainDataSetTableAdapters.EmpDeductionsTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents DeductionsNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
End Class
