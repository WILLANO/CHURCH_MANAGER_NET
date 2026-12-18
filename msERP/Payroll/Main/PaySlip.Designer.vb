<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PaySlip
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
        Dim GrossIncomeLabel As System.Windows.Forms.Label
        Dim ReliefLabel As System.Windows.Forms.Label
        Dim PAYELabel As System.Windows.Forms.Label
        Dim NetIncomeLabel As System.Windows.Forms.Label
        Dim TaxableIncomeLabel As System.Windows.Forms.Label
        Dim TotalDeductionsLabel As System.Windows.Forms.Label
        Dim EducAllowedLabel As System.Windows.Forms.Label
        Dim LifeAllowedLabel As System.Windows.Forms.Label
        Dim PensionAllowedLabel1 As System.Windows.Forms.Label
        Dim PensionAllowedLabel As System.Windows.Forms.Label
        Dim MedicalPaidLabel As System.Windows.Forms.Label
        Dim HOSPAllowLabel As System.Windows.Forms.Label
        Dim HOSPlanPaidLabel As System.Windows.Forms.Label
        Dim HomeAllowLabel As System.Windows.Forms.Label
        Dim HomeIntPaidLabel As System.Windows.Forms.Label
        Dim EmployerPensionLabel As System.Windows.Forms.Label
        Dim EducInsureLabel As System.Windows.Forms.Label
        Dim LifeInsureLabel As System.Windows.Forms.Label
        Dim HELBLabel As System.Windows.Forms.Label
        Dim NHIFLabel As System.Windows.Forms.Label
        Dim NSSFLabel As System.Windows.Forms.Label
        Dim OtherDeductionLabel As System.Windows.Forms.Label
        Dim SACCOLabel As System.Windows.Forms.Label
        Dim LoanRepayLabel As System.Windows.Forms.Label
        Dim FringeFeesLabel As System.Windows.Forms.Label
        Dim CarValueLabel As System.Windows.Forms.Label
        Dim RentPaidLabel As System.Windows.Forms.Label
        Dim FringFurnitureLabel As System.Windows.Forms.Label
        Dim TelCostLabel As System.Windows.Forms.Label
        Dim SchFeesPaidLabel As System.Windows.Forms.Label
        Dim FringWatchLabel As System.Windows.Forms.Label
        Dim FringeGardenLabel As System.Windows.Forms.Label
        Dim FringMaidLabel As System.Windows.Forms.Label
        Dim FringWaterLabel As System.Windows.Forms.Label
        Dim FringHouseLabel As System.Windows.Forms.Label
        Dim FringElecLabel As System.Windows.Forms.Label
        Dim FringTelLabel As System.Windows.Forms.Label
        Dim FringCarLabel As System.Windows.Forms.Label
        Dim BasicPayLabel As System.Windows.Forms.Label
        Dim PdDaysLabel As System.Windows.Forms.Label
        Dim AdvanceLabel As System.Windows.Forms.Label
        Dim PdRateLabel As System.Windows.Forms.Label
        Dim PerDiemLabel As System.Windows.Forms.Label
        Dim OtherIncomesLabel As System.Windows.Forms.Label
        Dim YearIDLabel As System.Windows.Forms.Label
        Dim MonthIDLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim Label5 As System.Windows.Forms.Label
        Dim Label6 As System.Windows.Forms.Label
        Dim ClosedLabel As System.Windows.Forms.Label
        Dim Label9 As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PaySlip))
        Me.FromLabel = New System.Windows.Forms.Label()
        Me.ToLabel = New System.Windows.Forms.Label()
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.PayslipItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayslipMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayslipYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ConstantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpCarBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpEducInsureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpHousingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpHOSPBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpFeesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpFurnitureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLifeInsureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CarBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLoanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RemindRetireBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AnnDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpSalaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpHELBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpMedicalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpOwnerOccupiedBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpSACCOBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPensionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AllowancesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DeductionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NHIFCatBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpIntRateBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayslipItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayslipItemsTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.ConstantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ConstantTableAdapter()
        Me.EmpCarTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpCarTableAdapter()
        Me.EmpEducInsureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpEducInsureTableAdapter()
        Me.EmpHousingTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHousingTableAdapter()
        Me.EmpHOSPTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHOSPTableAdapter()
        Me.EmpFeesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpFeesTableAdapter()
        Me.EmpFurnitureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpFurnitureTableAdapter()
        Me.EmpLifeInsureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLifeInsureTableAdapter()
        Me.EmpLoanTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLoanTableAdapter()
        Me.RemindRetireTableAdapter = New ChurchManagement.MainDataSetTableAdapters.RemindRetireTableAdapter()
        Me.AnnDetailsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnnDetailsTableAdapter()
        Me.EmpSalaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpSalaryTableAdapter()
        Me.EmpHELBTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHELBTableAdapter()
        Me.EmpMedicalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpMedicalTableAdapter()
        Me.EmpOwnerOccupiedTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpOwnerOccupiedTableAdapter()
        Me.EmpSACCOTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpSACCOTableAdapter()
        Me.EmpPensionTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPensionTableAdapter()
        Me.EmpAllowancesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpAllowancesTableAdapter()
        Me.EmpDeductionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDeductionsTableAdapter()
        Me.NHIFCatTableAdapter = New ChurchManagement.MainDataSetTableAdapters.NHIFCatTableAdapter()
        Me.EmpIntRateTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpIntRateTableAdapter()
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.ComputeButton = New System.Windows.Forms.Button()
        Me.PreviousmonthButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.pdfButton = New System.Windows.Forms.Button()
        Me.ExcelButton = New System.Windows.Forms.Button()
        Me.EmailPDFButton = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.PreviewButton = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.ExistCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.ResetButton = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.AccountGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.NHIFCheckBox = New System.Windows.Forms.CheckBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.msgTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.NetIncomeTextBox = New System.Windows.Forms.TextBox()
        Me.PersReliefTextBox = New System.Windows.Forms.TextBox()
        Me.InsureReliefTextBox = New System.Windows.Forms.TextBox()
        Me.TaxableIncomeTextBox = New System.Windows.Forms.TextBox()
        Me.TotalDeductionsTextBox = New System.Windows.Forms.TextBox()
        Me.GrossIncomeTextBox = New System.Windows.Forms.TextBox()
        Me.PAYETextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.LifeInsureAllowedTextBox = New System.Windows.Forms.TextBox()
        Me.HomeIntPaidTextBox = New System.Windows.Forms.TextBox()
        Me.LifeInsurePaidTextBox = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.HomeAllowTextBox = New System.Windows.Forms.TextBox()
        Me.EducAllowedTextBox = New System.Windows.Forms.TextBox()
        Me.HOSPlanPaidTextBox = New System.Windows.Forms.TextBox()
        Me.OwnProvidendAllowedTextBox = New System.Windows.Forms.TextBox()
        Me.HOSPAllowTextBox = New System.Windows.Forms.TextBox()
        Me.EmployerProvidendAllowedTextBox = New System.Windows.Forms.TextBox()
        Me.MedicalAllowedTextbox = New System.Windows.Forms.TextBox()
        Me.MedicalPaidTextBox = New System.Windows.Forms.TextBox()
        Me.EmployerPensionPaidTextBox = New System.Windows.Forms.TextBox()
        Me.EducInsureTextBox = New System.Windows.Forms.TextBox()
        Me.OwnProvidePaidTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.intBenefitLabel = New System.Windows.Forms.Label()
        Me.HELBTextBox = New System.Windows.Forms.TextBox()
        Me.NHIFTextBox = New System.Windows.Forms.TextBox()
        Me.IntBenefitTextBox = New System.Windows.Forms.TextBox()
        Me.NSSFTextBox = New System.Windows.Forms.TextBox()
        Me.SACCOTextBox = New System.Windows.Forms.TextBox()
        Me.OtherDeductionTextBox = New System.Windows.Forms.TextBox()
        Me.OtherDedButton = New System.Windows.Forms.Button()
        Me.LoanRepayTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.ValueOfQuatersTextBox = New System.Windows.Forms.TextBox()
        Me.FringeFeesTextBox = New System.Windows.Forms.TextBox()
        Me.CarValueTextBox = New System.Windows.Forms.TextBox()
        Me.TelCostTextBox = New System.Windows.Forms.TextBox()
        Me.SchFeesPaidTextBox = New System.Windows.Forms.TextBox()
        Me.FringWatchTextBox = New System.Windows.Forms.TextBox()
        Me.FringMaidTextBox = New System.Windows.Forms.TextBox()
        Me.FringeGardenTextBox = New System.Windows.Forms.TextBox()
        Me.FringWaterTextBox = New System.Windows.Forms.TextBox()
        Me.FringHouseTextBox = New System.Windows.Forms.TextBox()
        Me.FringElecTextBox = New System.Windows.Forms.TextBox()
        Me.FringFurnitureTextBox = New System.Windows.Forms.TextBox()
        Me.FringTelTextBox = New System.Windows.Forms.TextBox()
        Me.FringCarTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.InKindTextBox = New System.Windows.Forms.TextBox()
        Me.PensionLabel = New System.Windows.Forms.Label()
        Me.RetireePensionTextBox = New System.Windows.Forms.TextBox()
        Me.PdTotalTextBox = New System.Windows.Forms.TextBox()
        Me.PdDaysTextBox = New System.Windows.Forms.TextBox()
        Me.AdvanceTextBox = New System.Windows.Forms.TextBox()
        Me.PdRateTextBox = New System.Windows.Forms.TextBox()
        Me.BasicPayTextBox = New System.Windows.Forms.TextBox()
        Me.OtherIncomesTextBox = New System.Windows.Forms.TextBox()
        Me.AllowButton = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ProratedCheckBox = New System.Windows.Forms.CheckBox()
        Me.FromComboBox = New System.Windows.Forms.ComboBox()
        Me.CalendarDayBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToComboBox = New System.Windows.Forms.ComboBox()
        Me.CalendarDayBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.MonthIDComboBox = New System.Windows.Forms.ComboBox()
        Me.YearIDComboBox = New System.Windows.Forms.ComboBox()
        Me.ClosedCheckBox = New System.Windows.Forms.CheckBox()
        Me.NHIFNewCatBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NHIFNewCatTableAdapter = New ChurchManagement.MainDataSetTableAdapters.NHIFNewCatTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.myToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.CalendarDayTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CalendarDayTableAdapter()
        Me.EmployeePayeeGridBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeePayeeGridTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeePayeeGridTableAdapter()
        GrossIncomeLabel = New System.Windows.Forms.Label()
        ReliefLabel = New System.Windows.Forms.Label()
        PAYELabel = New System.Windows.Forms.Label()
        NetIncomeLabel = New System.Windows.Forms.Label()
        TaxableIncomeLabel = New System.Windows.Forms.Label()
        TotalDeductionsLabel = New System.Windows.Forms.Label()
        EducAllowedLabel = New System.Windows.Forms.Label()
        LifeAllowedLabel = New System.Windows.Forms.Label()
        PensionAllowedLabel1 = New System.Windows.Forms.Label()
        PensionAllowedLabel = New System.Windows.Forms.Label()
        MedicalPaidLabel = New System.Windows.Forms.Label()
        HOSPAllowLabel = New System.Windows.Forms.Label()
        HOSPlanPaidLabel = New System.Windows.Forms.Label()
        HomeAllowLabel = New System.Windows.Forms.Label()
        HomeIntPaidLabel = New System.Windows.Forms.Label()
        EmployerPensionLabel = New System.Windows.Forms.Label()
        EducInsureLabel = New System.Windows.Forms.Label()
        LifeInsureLabel = New System.Windows.Forms.Label()
        HELBLabel = New System.Windows.Forms.Label()
        NHIFLabel = New System.Windows.Forms.Label()
        NSSFLabel = New System.Windows.Forms.Label()
        OtherDeductionLabel = New System.Windows.Forms.Label()
        SACCOLabel = New System.Windows.Forms.Label()
        LoanRepayLabel = New System.Windows.Forms.Label()
        FringeFeesLabel = New System.Windows.Forms.Label()
        CarValueLabel = New System.Windows.Forms.Label()
        RentPaidLabel = New System.Windows.Forms.Label()
        FringFurnitureLabel = New System.Windows.Forms.Label()
        TelCostLabel = New System.Windows.Forms.Label()
        SchFeesPaidLabel = New System.Windows.Forms.Label()
        FringWatchLabel = New System.Windows.Forms.Label()
        FringeGardenLabel = New System.Windows.Forms.Label()
        FringMaidLabel = New System.Windows.Forms.Label()
        FringWaterLabel = New System.Windows.Forms.Label()
        FringHouseLabel = New System.Windows.Forms.Label()
        FringElecLabel = New System.Windows.Forms.Label()
        FringTelLabel = New System.Windows.Forms.Label()
        FringCarLabel = New System.Windows.Forms.Label()
        BasicPayLabel = New System.Windows.Forms.Label()
        PdDaysLabel = New System.Windows.Forms.Label()
        AdvanceLabel = New System.Windows.Forms.Label()
        PdRateLabel = New System.Windows.Forms.Label()
        PerDiemLabel = New System.Windows.Forms.Label()
        OtherIncomesLabel = New System.Windows.Forms.Label()
        YearIDLabel = New System.Windows.Forms.Label()
        MonthIDLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        Label6 = New System.Windows.Forms.Label()
        ClosedLabel = New System.Windows.Forms.Label()
        Label9 = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayslipMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayslipYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpCarBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHousingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHOSPBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpFeesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpFurnitureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLifeInsureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CarBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RemindRetireBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHELBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpMedicalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpOwnerOccupiedBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpSACCOBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AllowancesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DeductionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NHIFCatBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpIntRateBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.AccountGroupBox.SuspendLayout()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox7.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.CalendarDayBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CalendarDayBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NHIFNewCatBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmployeePayeeGridBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GrossIncomeLabel
        '
        GrossIncomeLabel.AutoSize = True
        GrossIncomeLabel.Location = New System.Drawing.Point(9, 22)
        GrossIncomeLabel.Name = "GrossIncomeLabel"
        GrossIncomeLabel.Size = New System.Drawing.Size(75, 13)
        GrossIncomeLabel.TabIndex = 29
        GrossIncomeLabel.Text = "Gross Income:"
        '
        'ReliefLabel
        '
        ReliefLabel.AutoSize = True
        ReliefLabel.Location = New System.Drawing.Point(130, 74)
        ReliefLabel.Name = "ReliefLabel"
        ReliefLabel.Size = New System.Drawing.Size(81, 13)
        ReliefLabel.TabIndex = 84
        ReliefLabel.Text = "Personal Relief:"
        '
        'PAYELabel
        '
        PAYELabel.AutoSize = True
        PAYELabel.Location = New System.Drawing.Point(9, 125)
        PAYELabel.Name = "PAYELabel"
        PAYELabel.Size = New System.Drawing.Size(38, 13)
        PAYELabel.TabIndex = 17
        PAYELabel.Text = "PAYE:"
        '
        'NetIncomeLabel
        '
        NetIncomeLabel.AutoSize = True
        NetIncomeLabel.Location = New System.Drawing.Point(9, 177)
        NetIncomeLabel.Name = "NetIncomeLabel"
        NetIncomeLabel.Size = New System.Drawing.Size(65, 13)
        NetIncomeLabel.TabIndex = 35
        NetIncomeLabel.Text = "Net Income:"
        '
        'TaxableIncomeLabel
        '
        TaxableIncomeLabel.AutoSize = True
        TaxableIncomeLabel.Location = New System.Drawing.Point(9, 47)
        TaxableIncomeLabel.Name = "TaxableIncomeLabel"
        TaxableIncomeLabel.Size = New System.Drawing.Size(86, 13)
        TaxableIncomeLabel.TabIndex = 33
        TaxableIncomeLabel.Text = "Taxable Income:"
        '
        'TotalDeductionsLabel
        '
        TotalDeductionsLabel.AutoSize = True
        TotalDeductionsLabel.Location = New System.Drawing.Point(9, 151)
        TotalDeductionsLabel.Name = "TotalDeductionsLabel"
        TotalDeductionsLabel.Size = New System.Drawing.Size(91, 13)
        TotalDeductionsLabel.TabIndex = 31
        TotalDeductionsLabel.Text = "Total Deductions:"
        '
        'EducAllowedLabel
        '
        EducAllowedLabel.AutoSize = True
        EducAllowedLabel.Location = New System.Drawing.Point(209, 74)
        EducAllowedLabel.Name = "EducAllowedLabel"
        EducAllowedLabel.Size = New System.Drawing.Size(47, 13)
        EducAllowedLabel.TabIndex = 105
        EducAllowedLabel.Text = "Allowed:"
        '
        'LifeAllowedLabel
        '
        LifeAllowedLabel.AutoSize = True
        LifeAllowedLabel.Location = New System.Drawing.Point(209, 22)
        LifeAllowedLabel.Name = "LifeAllowedLabel"
        LifeAllowedLabel.Size = New System.Drawing.Size(47, 13)
        LifeAllowedLabel.TabIndex = 104
        LifeAllowedLabel.Text = "Allowed:"
        '
        'PensionAllowedLabel1
        '
        PensionAllowedLabel1.AutoSize = True
        PensionAllowedLabel1.Location = New System.Drawing.Point(209, 47)
        PensionAllowedLabel1.Name = "PensionAllowedLabel1"
        PensionAllowedLabel1.Size = New System.Drawing.Size(47, 13)
        PensionAllowedLabel1.TabIndex = 103
        PensionAllowedLabel1.Text = "Allowed:"
        '
        'PensionAllowedLabel
        '
        PensionAllowedLabel.AutoSize = True
        PensionAllowedLabel.Location = New System.Drawing.Point(209, 100)
        PensionAllowedLabel.Name = "PensionAllowedLabel"
        PensionAllowedLabel.Size = New System.Drawing.Size(47, 13)
        PensionAllowedLabel.TabIndex = 102
        PensionAllowedLabel.Text = "Allowed:"
        '
        'MedicalPaidLabel
        '
        MedicalPaidLabel.AutoSize = True
        MedicalPaidLabel.Location = New System.Drawing.Point(6, 100)
        MedicalPaidLabel.Name = "MedicalPaidLabel"
        MedicalPaidLabel.Size = New System.Drawing.Size(71, 13)
        MedicalPaidLabel.TabIndex = 101
        MedicalPaidLabel.Text = "Medical Paid:"
        '
        'HOSPAllowLabel
        '
        HOSPAllowLabel.AutoSize = True
        HOSPAllowLabel.Location = New System.Drawing.Point(209, 152)
        HOSPAllowLabel.Name = "HOSPAllowLabel"
        HOSPAllowLabel.Size = New System.Drawing.Size(47, 13)
        HOSPAllowLabel.TabIndex = 59
        HOSPAllowLabel.Text = "Allowed:"
        '
        'HOSPlanPaidLabel
        '
        HOSPlanPaidLabel.AutoSize = True
        HOSPlanPaidLabel.Location = New System.Drawing.Point(6, 152)
        HOSPlanPaidLabel.Name = "HOSPlanPaidLabel"
        HOSPlanPaidLabel.Size = New System.Drawing.Size(64, 13)
        HOSPlanPaidLabel.TabIndex = 57
        HOSPlanPaidLabel.Text = "HOSP Paid:"
        '
        'HomeAllowLabel
        '
        HomeAllowLabel.AutoSize = True
        HomeAllowLabel.Location = New System.Drawing.Point(209, 179)
        HomeAllowLabel.Name = "HomeAllowLabel"
        HomeAllowLabel.Size = New System.Drawing.Size(47, 13)
        HomeAllowLabel.TabIndex = 55
        HomeAllowLabel.Text = "Allowed:"
        '
        'HomeIntPaidLabel
        '
        HomeIntPaidLabel.AutoSize = True
        HomeIntPaidLabel.Location = New System.Drawing.Point(6, 178)
        HomeIntPaidLabel.Name = "HomeIntPaidLabel"
        HomeIntPaidLabel.Size = New System.Drawing.Size(114, 13)
        HomeIntPaidLabel.TabIndex = 53
        HomeIntPaidLabel.Text = "Home Owner Int. Paid:"
        '
        'EmployerPensionLabel
        '
        EmployerPensionLabel.AutoSize = True
        EmployerPensionLabel.Location = New System.Drawing.Point(6, 47)
        EmployerPensionLabel.Name = "EmployerPensionLabel"
        EmployerPensionLabel.Size = New System.Drawing.Size(118, 13)
        EmployerPensionLabel.TabIndex = 49
        EmployerPensionLabel.Text = "Employer Paid Pension:"
        '
        'EducInsureLabel
        '
        EducInsureLabel.AutoSize = True
        EducInsureLabel.Location = New System.Drawing.Point(6, 74)
        EducInsureLabel.Name = "EducInsureLabel"
        EducInsureLabel.Size = New System.Drawing.Size(85, 13)
        EducInsureLabel.TabIndex = 43
        EducInsureLabel.Text = "Education  Paid:"
        '
        'LifeInsureLabel
        '
        LifeInsureLabel.AutoSize = True
        LifeInsureLabel.Location = New System.Drawing.Point(6, 22)
        LifeInsureLabel.Name = "LifeInsureLabel"
        LifeInsureLabel.Size = New System.Drawing.Size(97, 13)
        LifeInsureLabel.TabIndex = 41
        LifeInsureLabel.Text = "Own Paid Pension:"
        '
        'HELBLabel
        '
        HELBLabel.AutoSize = True
        HELBLabel.Location = New System.Drawing.Point(6, 74)
        HELBLabel.Name = "HELBLabel"
        HELBLabel.Size = New System.Drawing.Size(38, 13)
        HELBLabel.TabIndex = 23
        HELBLabel.Text = "HELB:"
        '
        'NHIFLabel
        '
        NHIFLabel.AutoSize = True
        NHIFLabel.Location = New System.Drawing.Point(6, 48)
        NHIFLabel.Name = "NHIFLabel"
        NHIFLabel.Size = New System.Drawing.Size(35, 13)
        NHIFLabel.TabIndex = 21
        NHIFLabel.Text = "NHIF:"
        '
        'NSSFLabel
        '
        NSSFLabel.AutoSize = True
        NSSFLabel.Location = New System.Drawing.Point(6, 22)
        NSSFLabel.Name = "NSSFLabel"
        NSSFLabel.Size = New System.Drawing.Size(38, 13)
        NSSFLabel.TabIndex = 19
        NSSFLabel.Text = "NSSF:"
        '
        'OtherDeductionLabel
        '
        OtherDeductionLabel.AutoSize = True
        OtherDeductionLabel.Location = New System.Drawing.Point(6, 126)
        OtherDeductionLabel.Name = "OtherDeductionLabel"
        OtherDeductionLabel.Size = New System.Drawing.Size(93, 13)
        OtherDeductionLabel.TabIndex = 27
        OtherDeductionLabel.Text = "Other Deductions:"
        '
        'SACCOLabel
        '
        SACCOLabel.AutoSize = True
        SACCOLabel.Location = New System.Drawing.Point(6, 100)
        SACCOLabel.Name = "SACCOLabel"
        SACCOLabel.Size = New System.Drawing.Size(46, 13)
        SACCOLabel.TabIndex = 25
        SACCOLabel.Text = "SACCO:"
        '
        'LoanRepayLabel
        '
        LoanRepayLabel.AutoSize = True
        LoanRepayLabel.Location = New System.Drawing.Point(6, 152)
        LoanRepayLabel.Name = "LoanRepayLabel"
        LoanRepayLabel.Size = New System.Drawing.Size(91, 13)
        LoanRepayLabel.TabIndex = 45
        LoanRepayLabel.Text = "Loan Repayment:"
        '
        'FringeFeesLabel
        '
        FringeFeesLabel.AutoSize = True
        FringeFeesLabel.Location = New System.Drawing.Point(170, 100)
        FringeFeesLabel.Name = "FringeFeesLabel"
        FringeFeesLabel.Size = New System.Drawing.Size(65, 13)
        FringeFeesLabel.TabIndex = 102
        FringeFeesLabel.Text = "Fringe Fees:"
        '
        'CarValueLabel
        '
        CarValueLabel.AutoSize = True
        CarValueLabel.Location = New System.Drawing.Point(5, 48)
        CarValueLabel.Name = "CarValueLabel"
        CarValueLabel.Size = New System.Drawing.Size(56, 13)
        CarValueLabel.TabIndex = 101
        CarValueLabel.Text = "Car Value:"
        '
        'RentPaidLabel
        '
        RentPaidLabel.AutoSize = True
        RentPaidLabel.Location = New System.Drawing.Point(6, 74)
        RentPaidLabel.Name = "RentPaidLabel"
        RentPaidLabel.Size = New System.Drawing.Size(83, 13)
        RentPaidLabel.TabIndex = 65
        RentPaidLabel.Text = "Value of House:"
        '
        'FringFurnitureLabel
        '
        FringFurnitureLabel.AutoSize = True
        FringFurnitureLabel.Location = New System.Drawing.Point(5, 126)
        FringFurnitureLabel.Name = "FringFurnitureLabel"
        FringFurnitureLabel.Size = New System.Drawing.Size(83, 13)
        FringFurnitureLabel.TabIndex = 71
        FringFurnitureLabel.Text = "Fringe Furniture:"
        '
        'TelCostLabel
        '
        TelCostLabel.AutoSize = True
        TelCostLabel.Location = New System.Drawing.Point(5, 22)
        TelCostLabel.Name = "TelCostLabel"
        TelCostLabel.Size = New System.Drawing.Size(85, 13)
        TelCostLabel.TabIndex = 69
        TelCostLabel.Text = "Telephone Cost:"
        '
        'SchFeesPaidLabel
        '
        SchFeesPaidLabel.AutoSize = True
        SchFeesPaidLabel.Location = New System.Drawing.Point(5, 100)
        SchFeesPaidLabel.Name = "SchFeesPaidLabel"
        SchFeesPaidLabel.Size = New System.Drawing.Size(79, 13)
        SchFeesPaidLabel.TabIndex = 81
        SchFeesPaidLabel.Text = "Sch Fees Paid:"
        '
        'FringWatchLabel
        '
        FringWatchLabel.AutoSize = True
        FringWatchLabel.Location = New System.Drawing.Point(6, 230)
        FringWatchLabel.Name = "FringWatchLabel"
        FringWatchLabel.Size = New System.Drawing.Size(71, 13)
        FringWatchLabel.TabIndex = 79
        FringWatchLabel.Text = "Fringe Guard:"
        '
        'FringeGardenLabel
        '
        FringeGardenLabel.AutoSize = True
        FringeGardenLabel.Location = New System.Drawing.Point(5, 256)
        FringeGardenLabel.Name = "FringeGardenLabel"
        FringeGardenLabel.Size = New System.Drawing.Size(86, 13)
        FringeGardenLabel.TabIndex = 100
        FringeGardenLabel.Text = "Fringe Gardener:"
        '
        'FringMaidLabel
        '
        FringMaidLabel.AutoSize = True
        FringMaidLabel.Location = New System.Drawing.Point(6, 204)
        FringMaidLabel.Name = "FringMaidLabel"
        FringMaidLabel.Size = New System.Drawing.Size(65, 13)
        FringMaidLabel.TabIndex = 77
        FringMaidLabel.Text = "Fringe Maid:"
        '
        'FringWaterLabel
        '
        FringWaterLabel.AutoSize = True
        FringWaterLabel.Location = New System.Drawing.Point(6, 178)
        FringWaterLabel.Name = "FringWaterLabel"
        FringWaterLabel.Size = New System.Drawing.Size(71, 13)
        FringWaterLabel.TabIndex = 75
        FringWaterLabel.Text = "Fringe Water:"
        '
        'FringHouseLabel
        '
        FringHouseLabel.AutoSize = True
        FringHouseLabel.Location = New System.Drawing.Point(170, 74)
        FringHouseLabel.Name = "FringHouseLabel"
        FringHouseLabel.Size = New System.Drawing.Size(65, 13)
        FringHouseLabel.TabIndex = 63
        FringHouseLabel.Text = "Fringe Rent:"
        '
        'FringElecLabel
        '
        FringElecLabel.AutoSize = True
        FringElecLabel.Location = New System.Drawing.Point(5, 152)
        FringElecLabel.Name = "FringElecLabel"
        FringElecLabel.Size = New System.Drawing.Size(63, 13)
        FringElecLabel.TabIndex = 73
        FringElecLabel.Text = "Fringe Elec:"
        '
        'FringTelLabel
        '
        FringTelLabel.AutoSize = True
        FringTelLabel.Location = New System.Drawing.Point(170, 22)
        FringTelLabel.Name = "FringTelLabel"
        FringTelLabel.Size = New System.Drawing.Size(57, 13)
        FringTelLabel.TabIndex = 67
        FringTelLabel.Text = "Fringe Tel:"
        '
        'FringCarLabel
        '
        FringCarLabel.AutoSize = True
        FringCarLabel.Location = New System.Drawing.Point(170, 49)
        FringCarLabel.Name = "FringCarLabel"
        FringCarLabel.Size = New System.Drawing.Size(58, 13)
        FringCarLabel.TabIndex = 61
        FringCarLabel.Text = "Fringe Car:"
        '
        'BasicPayLabel
        '
        BasicPayLabel.AutoSize = True
        BasicPayLabel.Location = New System.Drawing.Point(9, 21)
        BasicPayLabel.Name = "BasicPayLabel"
        BasicPayLabel.Size = New System.Drawing.Size(57, 13)
        BasicPayLabel.TabIndex = 9
        BasicPayLabel.Text = "Basic Pay:"
        '
        'PdDaysLabel
        '
        PdDaysLabel.AutoSize = True
        PdDaysLabel.Location = New System.Drawing.Point(41, 73)
        PdDaysLabel.Name = "PdDaysLabel"
        PdDaysLabel.Size = New System.Drawing.Size(49, 13)
        PdDaysLabel.TabIndex = 102
        PdDaysLabel.Text = "pd Days:"
        '
        'AdvanceLabel
        '
        AdvanceLabel.AutoSize = True
        AdvanceLabel.Location = New System.Drawing.Point(9, 99)
        AdvanceLabel.Name = "AdvanceLabel"
        AdvanceLabel.Size = New System.Drawing.Size(53, 13)
        AdvanceLabel.TabIndex = 15
        AdvanceLabel.Text = "Advance:"
        '
        'PdRateLabel
        '
        PdRateLabel.AutoSize = True
        PdRateLabel.Location = New System.Drawing.Point(170, 73)
        PdRateLabel.Name = "PdRateLabel"
        PdRateLabel.Size = New System.Drawing.Size(48, 13)
        PdRateLabel.TabIndex = 13
        PdRateLabel.Text = "pd Rate:"
        '
        'PerDiemLabel
        '
        PerDiemLabel.AutoSize = True
        PerDiemLabel.Location = New System.Drawing.Point(8, 47)
        PerDiemLabel.Name = "PerDiemLabel"
        PerDiemLabel.Size = New System.Drawing.Size(53, 13)
        PerDiemLabel.TabIndex = 11
        PerDiemLabel.Text = "Per Diem:"
        '
        'OtherIncomesLabel
        '
        OtherIncomesLabel.AutoSize = True
        OtherIncomesLabel.Location = New System.Drawing.Point(9, 126)
        OtherIncomesLabel.Name = "OtherIncomesLabel"
        OtherIncomesLabel.Size = New System.Drawing.Size(281, 13)
        OtherIncomesLabel.TabIndex = 39
        OtherIncomesLabel.Text = "Other Incomes (Bonus, Allowance, Commissions, OT, etc):"
        '
        'YearIDLabel
        '
        YearIDLabel.AutoSize = True
        YearIDLabel.Location = New System.Drawing.Point(9, 19)
        YearIDLabel.Name = "YearIDLabel"
        YearIDLabel.Size = New System.Drawing.Size(66, 13)
        YearIDLabel.TabIndex = 5
        YearIDLabel.Text = "Payroll Year:"
        '
        'MonthIDLabel
        '
        MonthIDLabel.AutoSize = True
        MonthIDLabel.Location = New System.Drawing.Point(170, 19)
        MonthIDLabel.Name = "MonthIDLabel"
        MonthIDLabel.Size = New System.Drawing.Size(40, 13)
        MonthIDLabel.TabIndex = 7
        MonthIDLabel.Text = "Month:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(9, 47)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 3
        EmployeeIDLabel.Text = "Employee :"
        '
        'Label5
        '
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(130, 99)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(87, 13)
        Label5.TabIndex = 107
        Label5.Text = "Insurance Relief:"
        '
        'Label6
        '
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(209, 126)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(47, 13)
        Label6.TabIndex = 108
        Label6.Text = "Allowed:"
        '
        'ClosedLabel
        '
        ClosedLabel.AutoSize = True
        ClosedLabel.Location = New System.Drawing.Point(84, 488)
        ClosedLabel.Name = "ClosedLabel"
        ClosedLabel.Size = New System.Drawing.Size(42, 13)
        ClosedLabel.TabIndex = 123
        ClosedLabel.Text = "Closed:"
        '
        'Label9
        '
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(9, 75)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(77, 13)
        Label9.TabIndex = 8
        Label9.Text = "Prorated Days:"
        '
        'FromLabel
        '
        Me.FromLabel.AutoSize = True
        Me.FromLabel.Location = New System.Drawing.Point(124, 75)
        Me.FromLabel.Name = "FromLabel"
        Me.FromLabel.Size = New System.Drawing.Size(33, 13)
        Me.FromLabel.TabIndex = 90
        Me.FromLabel.Text = "From:"
        Me.FromLabel.Visible = False
        '
        'ToLabel
        '
        Me.ToLabel.AutoSize = True
        Me.ToLabel.Location = New System.Drawing.Point(224, 74)
        Me.ToLabel.Name = "ToLabel"
        Me.ToLabel.Size = New System.Drawing.Size(23, 13)
        Me.ToLabel.TabIndex = 91
        Me.ToLabel.Text = "To:"
        Me.ToLabel.Visible = False
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PayslipItemsBindingSource
        '
        Me.PayslipItemsBindingSource.DataMember = "PayslipItems"
        Me.PayslipItemsBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'PayslipMonthBindingSource
        '
        Me.PayslipMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayslipMonthBindingSource.DataSource = Me.MyDataSet
        '
        'PayslipYearBindingSource
        '
        Me.PayslipYearBindingSource.DataMember = "PayrollYear"
        Me.PayslipYearBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'ConstantBindingSource
        '
        Me.ConstantBindingSource.DataMember = "Constant"
        Me.ConstantBindingSource.DataSource = Me.MyDataSet
        '
        'EmpCarBindingSource
        '
        Me.EmpCarBindingSource.DataMember = "EmpCar"
        Me.EmpCarBindingSource.DataSource = Me.MyDataSet
        '
        'EmpEducInsureBindingSource
        '
        Me.EmpEducInsureBindingSource.DataMember = "EmpEducInsure"
        Me.EmpEducInsureBindingSource.DataSource = Me.MyDataSet
        '
        'EmpHousingBindingSource
        '
        Me.EmpHousingBindingSource.DataMember = "EmpHousing"
        Me.EmpHousingBindingSource.DataSource = Me.MyDataSet
        '
        'EmpHOSPBindingSource
        '
        Me.EmpHOSPBindingSource.DataMember = "EmpHOSP"
        Me.EmpHOSPBindingSource.DataSource = Me.MyDataSet
        '
        'EmpFeesBindingSource
        '
        Me.EmpFeesBindingSource.DataMember = "EmpFees"
        Me.EmpFeesBindingSource.DataSource = Me.MyDataSet
        '
        'EmpFurnitureBindingSource
        '
        Me.EmpFurnitureBindingSource.DataMember = "EmpFurniture"
        Me.EmpFurnitureBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLifeInsureBindingSource
        '
        Me.EmpLifeInsureBindingSource.DataMember = "EmpLifeInsure"
        Me.EmpLifeInsureBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLoanBindingSource
        '
        Me.EmpLoanBindingSource.DataMember = "EmpLoan"
        Me.EmpLoanBindingSource.DataSource = Me.MyDataSet
        '
        'RemindRetireBindingSource
        '
        Me.RemindRetireBindingSource.DataMember = "RemindRetire"
        Me.RemindRetireBindingSource.DataSource = Me.MyDataSet
        '
        'AnnDetailsBindingSource
        '
        Me.AnnDetailsBindingSource.DataMember = "AnnDetails"
        Me.AnnDetailsBindingSource.DataSource = Me.MyDataSet
        '
        'EmpSalaryBindingSource
        '
        Me.EmpSalaryBindingSource.DataMember = "EmpSalary"
        Me.EmpSalaryBindingSource.DataSource = Me.MyDataSet
        '
        'EmpHELBBindingSource
        '
        Me.EmpHELBBindingSource.DataMember = "EmpHELB"
        Me.EmpHELBBindingSource.DataSource = Me.MyDataSet
        '
        'EmpMedicalBindingSource
        '
        Me.EmpMedicalBindingSource.DataMember = "EmpMedical"
        Me.EmpMedicalBindingSource.DataSource = Me.MyDataSet
        '
        'EmpOwnerOccupiedBindingSource
        '
        Me.EmpOwnerOccupiedBindingSource.DataMember = "EmpOwnerOccupied"
        Me.EmpOwnerOccupiedBindingSource.DataSource = Me.MyDataSet
        '
        'EmpSACCOBindingSource
        '
        Me.EmpSACCOBindingSource.DataMember = "EmpSACCO"
        Me.EmpSACCOBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPensionBindingSource
        '
        Me.EmpPensionBindingSource.DataMember = "EmpPension"
        Me.EmpPensionBindingSource.DataSource = Me.MyDataSet
        '
        'AllowancesBindingSource
        '
        Me.AllowancesBindingSource.DataMember = "EmpAllowances"
        Me.AllowancesBindingSource.DataSource = Me.MyDataSet
        '
        'DeductionsBindingSource
        '
        Me.DeductionsBindingSource.DataMember = "EmpDeductions"
        Me.DeductionsBindingSource.DataSource = Me.MyDataSet
        '
        'NHIFCatBindingSource
        '
        Me.NHIFCatBindingSource.DataMember = "NHIFCat"
        Me.NHIFCatBindingSource.DataSource = Me.MyDataSet
        '
        'EmpIntRateBindingSource
        '
        Me.EmpIntRateBindingSource.DataMember = "EmpIntRate"
        Me.EmpIntRateBindingSource.DataSource = Me.MyDataSet
        '
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource1
        '
        Me.EmployeeBindingSource1.DataMember = "Employee"
        Me.EmployeeBindingSource1.DataSource = Me.MyDataSet
        '
        'PayslipItemsTableAdapter
        '
        Me.PayslipItemsTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'ConstantTableAdapter
        '
        Me.ConstantTableAdapter.ClearBeforeFill = True
        '
        'EmpCarTableAdapter
        '
        Me.EmpCarTableAdapter.ClearBeforeFill = True
        '
        'EmpEducInsureTableAdapter
        '
        Me.EmpEducInsureTableAdapter.ClearBeforeFill = True
        '
        'EmpHousingTableAdapter
        '
        Me.EmpHousingTableAdapter.ClearBeforeFill = True
        '
        'EmpHOSPTableAdapter
        '
        Me.EmpHOSPTableAdapter.ClearBeforeFill = True
        '
        'EmpFeesTableAdapter
        '
        Me.EmpFeesTableAdapter.ClearBeforeFill = True
        '
        'EmpFurnitureTableAdapter
        '
        Me.EmpFurnitureTableAdapter.ClearBeforeFill = True
        '
        'EmpLifeInsureTableAdapter
        '
        Me.EmpLifeInsureTableAdapter.ClearBeforeFill = True
        '
        'EmpLoanTableAdapter
        '
        Me.EmpLoanTableAdapter.ClearBeforeFill = True
        '
        'RemindRetireTableAdapter
        '
        Me.RemindRetireTableAdapter.ClearBeforeFill = True
        '
        'AnnDetailsTableAdapter
        '
        Me.AnnDetailsTableAdapter.ClearBeforeFill = True
        '
        'EmpSalaryTableAdapter
        '
        Me.EmpSalaryTableAdapter.ClearBeforeFill = True
        '
        'EmpHELBTableAdapter
        '
        Me.EmpHELBTableAdapter.ClearBeforeFill = True
        '
        'EmpMedicalTableAdapter
        '
        Me.EmpMedicalTableAdapter.ClearBeforeFill = True
        '
        'EmpOwnerOccupiedTableAdapter
        '
        Me.EmpOwnerOccupiedTableAdapter.ClearBeforeFill = True
        '
        'EmpSACCOTableAdapter
        '
        Me.EmpSACCOTableAdapter.ClearBeforeFill = True
        '
        'EmpPensionTableAdapter
        '
        Me.EmpPensionTableAdapter.ClearBeforeFill = True
        '
        'EmpAllowancesTableAdapter
        '
        Me.EmpAllowancesTableAdapter.ClearBeforeFill = True
        '
        'EmpDeductionsTableAdapter
        '
        Me.EmpDeductionsTableAdapter.ClearBeforeFill = True
        '
        'NHIFCatTableAdapter
        '
        Me.NHIFCatTableAdapter.ClearBeforeFill = True
        '
        'EmpIntRateTableAdapter
        '
        Me.EmpIntRateTableAdapter.ClearBeforeFill = True
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.SplitContainer2)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(106, 682)
        Me.Panel2.TabIndex = 3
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.ComputeButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PreviousmonthButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.pdfButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ExcelButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmailPDFButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PreviewButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.ExistCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Panel2.Controls.Add(Me.ResetButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(102, 678)
        Me.SplitContainer2.SplitterDistance = 577
        Me.SplitContainer2.TabIndex = 128
        '
        'ComputeButton
        '
        Me.ComputeButton.Location = New System.Drawing.Point(6, 185)
        Me.ComputeButton.Name = "ComputeButton"
        Me.ComputeButton.Size = New System.Drawing.Size(86, 23)
        Me.ComputeButton.TabIndex = 0
        Me.ComputeButton.Text = "Compute"
        Me.ComputeButton.UseVisualStyleBackColor = True
        Me.ComputeButton.Visible = False
        '
        'PreviousmonthButton
        '
        Me.PreviousmonthButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.PreviousmonthButton.Location = New System.Drawing.Point(6, 11)
        Me.PreviousmonthButton.Name = "PreviousmonthButton"
        Me.PreviousmonthButton.Size = New System.Drawing.Size(86, 34)
        Me.PreviousmonthButton.TabIndex = 2
        Me.PreviousmonthButton.Text = "Copy previous month"
        Me.PreviousmonthButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(24, 137)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 3
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'pdfButton
        '
        Me.pdfButton.Location = New System.Drawing.Point(6, 214)
        Me.pdfButton.Name = "pdfButton"
        Me.pdfButton.Size = New System.Drawing.Size(86, 23)
        Me.pdfButton.TabIndex = 4
        Me.pdfButton.Text = "Print pdf"
        Me.pdfButton.UseVisualStyleBackColor = True
        '
        'ExcelButton
        '
        Me.ExcelButton.Location = New System.Drawing.Point(6, 326)
        Me.ExcelButton.Name = "ExcelButton"
        Me.ExcelButton.Size = New System.Drawing.Size(86, 23)
        Me.ExcelButton.TabIndex = 5
        Me.ExcelButton.Text = "Export Excel"
        Me.ExcelButton.UseVisualStyleBackColor = True
        '
        'EmailPDFButton
        '
        Me.EmailPDFButton.Location = New System.Drawing.Point(6, 269)
        Me.EmailPDFButton.Name = "EmailPDFButton"
        Me.EmailPDFButton.Size = New System.Drawing.Size(86, 23)
        Me.EmailPDFButton.TabIndex = 8
        Me.EmailPDFButton.Text = "Email pdf"
        Me.EmailPDFButton.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(6, 91)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(86, 23)
        Me.SaveButton.TabIndex = 3
        Me.SaveButton.Text = "Save && Close"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'PreviewButton
        '
        Me.PreviewButton.Location = New System.Drawing.Point(6, 51)
        Me.PreviewButton.Name = "PreviewButton"
        Me.PreviewButton.Size = New System.Drawing.Size(86, 34)
        Me.PreviewButton.TabIndex = 1
        Me.PreviewButton.Text = "Save && Preview"
        Me.PreviewButton.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.PayslipItemsBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(16, 269)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(61, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 127
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'ExistCheckBox
        '
        Me.ExistCheckBox.AutoSize = True
        Me.ExistCheckBox.Location = New System.Drawing.Point(27, 6)
        Me.ExistCheckBox.Name = "ExistCheckBox"
        Me.ExistCheckBox.Size = New System.Drawing.Size(48, 17)
        Me.ExistCheckBox.TabIndex = 86
        Me.ExistCheckBox.Text = "Exist"
        Me.ExistCheckBox.UseVisualStyleBackColor = True
        Me.ExistCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(6, 64)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(86, 23)
        Me.CancelBtn.TabIndex = 11
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'ResetButton
        '
        Me.ResetButton.Location = New System.Drawing.Point(6, 32)
        Me.ResetButton.Name = "ResetButton"
        Me.ResetButton.Size = New System.Drawing.Size(86, 23)
        Me.ResetButton.TabIndex = 10
        Me.ResetButton.Text = "Reset"
        Me.ResetButton.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.AccountGroupBox)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.NHIFCheckBox)
        Me.Panel1.Controls.Add(Me.GroupBox7)
        Me.Panel1.Controls.Add(Me.GroupBox6)
        Me.Panel1.Controls.Add(Me.GroupBox5)
        Me.Panel1.Controls.Add(Me.GroupBox4)
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(ClosedLabel)
        Me.Panel1.Controls.Add(Me.ClosedCheckBox)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(717, 682)
        Me.Panel1.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(141, 655)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(10, 13)
        Me.Label3.TabIndex = 88
        Me.Label3.Text = ")"
        '
        'AccountGroupBox
        '
        Me.AccountGroupBox.Controls.Add(Me.Label8)
        Me.AccountGroupBox.Controls.Add(Me.ComboBox1)
        Me.AccountGroupBox.ForeColor = System.Drawing.Color.Blue
        Me.AccountGroupBox.Location = New System.Drawing.Point(6, 593)
        Me.AccountGroupBox.Name = "AccountGroupBox"
        Me.AccountGroupBox.Size = New System.Drawing.Size(320, 49)
        Me.AccountGroupBox.TabIndex = 123
        Me.AccountGroupBox.TabStop = False
        Me.AccountGroupBox.Text = "Bank Account"
        Me.AccountGroupBox.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(5, 24)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(50, 13)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "Account:"
        '
        'ComboBox1
        '
        Me.ComboBox1.DataSource = Me.AccountsBindingSource
        Me.ComboBox1.DisplayMember = "Account"
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(93, 19)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(216, 21)
        Me.ComboBox1.TabIndex = 0
        Me.ComboBox1.ValueMember = "AccountID"
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(61, 655)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 13)
        Me.Label2.TabIndex = 87
        Me.Label2.Text = "(2010 Rates"
        Me.myToolTip.SetToolTip(Me.Label2, "This will be activated once the new NHIF Rates are implemented")
        '
        'NHIFCheckBox
        '
        Me.NHIFCheckBox.AutoSize = True
        Me.NHIFCheckBox.Enabled = False
        Me.NHIFCheckBox.Location = New System.Drawing.Point(128, 656)
        Me.NHIFCheckBox.Name = "NHIFCheckBox"
        Me.NHIFCheckBox.Size = New System.Drawing.Size(15, 14)
        Me.NHIFCheckBox.TabIndex = 4
        Me.NHIFCheckBox.UseVisualStyleBackColor = True
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.msgTextBox)
        Me.GroupBox7.Location = New System.Drawing.Point(332, 4)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(339, 73)
        Me.GroupBox7.TabIndex = 122
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Pay slip notes"
        '
        'msgTextBox
        '
        Me.msgTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.msgTextBox.Location = New System.Drawing.Point(9, 15)
        Me.msgTextBox.Multiline = True
        Me.msgTextBox.Name = "msgTextBox"
        Me.msgTextBox.ReadOnly = True
        Me.msgTextBox.Size = New System.Drawing.Size(323, 52)
        Me.msgTextBox.TabIndex = 98
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.Label7)
        Me.GroupBox6.Controls.Add(Label5)
        Me.GroupBox6.Controls.Add(GrossIncomeLabel)
        Me.GroupBox6.Controls.Add(ReliefLabel)
        Me.GroupBox6.Controls.Add(Me.NetIncomeTextBox)
        Me.GroupBox6.Controls.Add(PAYELabel)
        Me.GroupBox6.Controls.Add(Me.PersReliefTextBox)
        Me.GroupBox6.Controls.Add(NetIncomeLabel)
        Me.GroupBox6.Controls.Add(Me.InsureReliefTextBox)
        Me.GroupBox6.Controls.Add(Me.TaxableIncomeTextBox)
        Me.GroupBox6.Controls.Add(TaxableIncomeLabel)
        Me.GroupBox6.Controls.Add(TotalDeductionsLabel)
        Me.GroupBox6.Controls.Add(Me.TotalDeductionsTextBox)
        Me.GroupBox6.Controls.Add(Me.GrossIncomeTextBox)
        Me.GroupBox6.Controls.Add(Me.PAYETextBox)
        Me.GroupBox6.Location = New System.Drawing.Point(332, 471)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(339, 202)
        Me.GroupBox6.TabIndex = 5
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Summary"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(56, 74)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(28, 13)
        Me.Label7.TabIndex = 108
        Me.Label7.Text = "less:"
        '
        'NetIncomeTextBox
        '
        Me.NetIncomeTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.NetIncomeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "NetIncome", True))
        Me.NetIncomeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NetIncomeTextBox.Location = New System.Drawing.Point(133, 174)
        Me.NetIncomeTextBox.Name = "NetIncomeTextBox"
        Me.NetIncomeTextBox.ReadOnly = True
        Me.NetIncomeTextBox.Size = New System.Drawing.Size(197, 20)
        Me.NetIncomeTextBox.TabIndex = 5
        Me.NetIncomeTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PersReliefTextBox
        '
        Me.PersReliefTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.PersReliefTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "PersRelief", True))
        Me.PersReliefTextBox.Location = New System.Drawing.Point(262, 71)
        Me.PersReliefTextBox.Name = "PersReliefTextBox"
        Me.PersReliefTextBox.ReadOnly = True
        Me.PersReliefTextBox.Size = New System.Drawing.Size(68, 20)
        Me.PersReliefTextBox.TabIndex = 2
        Me.PersReliefTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'InsureReliefTextBox
        '
        Me.InsureReliefTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.InsureReliefTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "InsureRelief", True))
        Me.InsureReliefTextBox.Location = New System.Drawing.Point(262, 96)
        Me.InsureReliefTextBox.Name = "InsureReliefTextBox"
        Me.InsureReliefTextBox.ReadOnly = True
        Me.InsureReliefTextBox.Size = New System.Drawing.Size(68, 20)
        Me.InsureReliefTextBox.TabIndex = 85
        Me.InsureReliefTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TaxableIncomeTextBox
        '
        Me.TaxableIncomeTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.TaxableIncomeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "TaxableIncome", True))
        Me.TaxableIncomeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TaxableIncomeTextBox.Location = New System.Drawing.Point(133, 45)
        Me.TaxableIncomeTextBox.Name = "TaxableIncomeTextBox"
        Me.TaxableIncomeTextBox.ReadOnly = True
        Me.TaxableIncomeTextBox.Size = New System.Drawing.Size(197, 20)
        Me.TaxableIncomeTextBox.TabIndex = 1
        Me.TaxableIncomeTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TotalDeductionsTextBox
        '
        Me.TotalDeductionsTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.TotalDeductionsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "TotalDeductions", True))
        Me.TotalDeductionsTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TotalDeductionsTextBox.Location = New System.Drawing.Point(133, 148)
        Me.TotalDeductionsTextBox.Name = "TotalDeductionsTextBox"
        Me.TotalDeductionsTextBox.ReadOnly = True
        Me.TotalDeductionsTextBox.Size = New System.Drawing.Size(197, 20)
        Me.TotalDeductionsTextBox.TabIndex = 4
        Me.TotalDeductionsTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GrossIncomeTextBox
        '
        Me.GrossIncomeTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.GrossIncomeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "GrossIncome", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.GrossIncomeTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrossIncomeTextBox.Location = New System.Drawing.Point(133, 19)
        Me.GrossIncomeTextBox.Name = "GrossIncomeTextBox"
        Me.GrossIncomeTextBox.ReadOnly = True
        Me.GrossIncomeTextBox.Size = New System.Drawing.Size(197, 20)
        Me.GrossIncomeTextBox.TabIndex = 0
        Me.GrossIncomeTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PAYETextBox
        '
        Me.PAYETextBox.BackColor = System.Drawing.SystemColors.Info
        Me.PAYETextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "PAYE", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.PAYETextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PAYETextBox.Location = New System.Drawing.Point(133, 122)
        Me.PAYETextBox.Name = "PAYETextBox"
        Me.PAYETextBox.ReadOnly = True
        Me.PAYETextBox.Size = New System.Drawing.Size(197, 20)
        Me.PAYETextBox.TabIndex = 3
        Me.PAYETextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Label6)
        Me.GroupBox5.Controls.Add(Me.LifeInsureAllowedTextBox)
        Me.GroupBox5.Controls.Add(Me.HomeIntPaidTextBox)
        Me.GroupBox5.Controls.Add(HomeIntPaidLabel)
        Me.GroupBox5.Controls.Add(Me.LifeInsurePaidTextBox)
        Me.GroupBox5.Controls.Add(HomeAllowLabel)
        Me.GroupBox5.Controls.Add(Me.Label4)
        Me.GroupBox5.Controls.Add(Me.HomeAllowTextBox)
        Me.GroupBox5.Controls.Add(EducAllowedLabel)
        Me.GroupBox5.Controls.Add(Me.EducAllowedTextBox)
        Me.GroupBox5.Controls.Add(Me.HOSPlanPaidTextBox)
        Me.GroupBox5.Controls.Add(HOSPlanPaidLabel)
        Me.GroupBox5.Controls.Add(LifeAllowedLabel)
        Me.GroupBox5.Controls.Add(HOSPAllowLabel)
        Me.GroupBox5.Controls.Add(Me.OwnProvidendAllowedTextBox)
        Me.GroupBox5.Controls.Add(Me.HOSPAllowTextBox)
        Me.GroupBox5.Controls.Add(PensionAllowedLabel1)
        Me.GroupBox5.Controls.Add(Me.EmployerProvidendAllowedTextBox)
        Me.GroupBox5.Controls.Add(PensionAllowedLabel)
        Me.GroupBox5.Controls.Add(Me.MedicalAllowedTextbox)
        Me.GroupBox5.Controls.Add(MedicalPaidLabel)
        Me.GroupBox5.Controls.Add(Me.MedicalPaidTextBox)
        Me.GroupBox5.Controls.Add(Me.EmployerPensionPaidTextBox)
        Me.GroupBox5.Controls.Add(EmployerPensionLabel)
        Me.GroupBox5.Controls.Add(Me.EducInsureTextBox)
        Me.GroupBox5.Controls.Add(EducInsureLabel)
        Me.GroupBox5.Controls.Add(Me.OwnProvidePaidTextBox)
        Me.GroupBox5.Controls.Add(LifeInsureLabel)
        Me.GroupBox5.Location = New System.Drawing.Point(332, 78)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(339, 210)
        Me.GroupBox5.TabIndex = 3
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Allowable Expenses"
        '
        'LifeInsureAllowedTextBox
        '
        Me.LifeInsureAllowedTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.LifeInsureAllowedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "LifeAllowed", True))
        Me.LifeInsureAllowedTextBox.Location = New System.Drawing.Point(262, 123)
        Me.LifeInsureAllowedTextBox.Name = "LifeInsureAllowedTextBox"
        Me.LifeInsureAllowedTextBox.ReadOnly = True
        Me.LifeInsureAllowedTextBox.Size = New System.Drawing.Size(70, 20)
        Me.LifeInsureAllowedTextBox.TabIndex = 107
        Me.LifeInsureAllowedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'HomeIntPaidTextBox
        '
        Me.HomeIntPaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.HomeIntPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "HomeIntPaid", True))
        Me.HomeIntPaidTextBox.Location = New System.Drawing.Point(133, 175)
        Me.HomeIntPaidTextBox.Name = "HomeIntPaidTextBox"
        Me.HomeIntPaidTextBox.ReadOnly = True
        Me.HomeIntPaidTextBox.Size = New System.Drawing.Size(70, 20)
        Me.HomeIntPaidTextBox.TabIndex = 7
        Me.HomeIntPaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LifeInsurePaidTextBox
        '
        Me.LifeInsurePaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.LifeInsurePaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "MedicalPaid", True))
        Me.LifeInsurePaidTextBox.Location = New System.Drawing.Point(133, 123)
        Me.LifeInsurePaidTextBox.Name = "LifeInsurePaidTextBox"
        Me.LifeInsurePaidTextBox.ReadOnly = True
        Me.LifeInsurePaidTextBox.Size = New System.Drawing.Size(70, 20)
        Me.LifeInsurePaidTextBox.TabIndex = 106
        Me.LifeInsurePaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 126)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(86, 13)
        Me.Label4.TabIndex = 85
        Me.Label4.Text = "Life Insure Prem:"
        '
        'HomeAllowTextBox
        '
        Me.HomeAllowTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.HomeAllowTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "HomeAllow", True))
        Me.HomeAllowTextBox.Location = New System.Drawing.Point(262, 175)
        Me.HomeAllowTextBox.Name = "HomeAllowTextBox"
        Me.HomeAllowTextBox.ReadOnly = True
        Me.HomeAllowTextBox.Size = New System.Drawing.Size(70, 20)
        Me.HomeAllowTextBox.TabIndex = 8
        Me.HomeAllowTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EducAllowedTextBox
        '
        Me.EducAllowedTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.EducAllowedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "EducAllowed", True))
        Me.EducAllowedTextBox.Location = New System.Drawing.Point(262, 71)
        Me.EducAllowedTextBox.Name = "EducAllowedTextBox"
        Me.EducAllowedTextBox.ReadOnly = True
        Me.EducAllowedTextBox.Size = New System.Drawing.Size(70, 20)
        Me.EducAllowedTextBox.TabIndex = 6
        Me.EducAllowedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'HOSPlanPaidTextBox
        '
        Me.HOSPlanPaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.HOSPlanPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "HOSPlanPaid", True))
        Me.HOSPlanPaidTextBox.Location = New System.Drawing.Point(133, 149)
        Me.HOSPlanPaidTextBox.Name = "HOSPlanPaidTextBox"
        Me.HOSPlanPaidTextBox.ReadOnly = True
        Me.HOSPlanPaidTextBox.Size = New System.Drawing.Size(70, 20)
        Me.HOSPlanPaidTextBox.TabIndex = 9
        Me.HOSPlanPaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OwnProvidendAllowedTextBox
        '
        Me.OwnProvidendAllowedTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.OwnProvidendAllowedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "LifeAllowed", True))
        Me.OwnProvidendAllowedTextBox.Location = New System.Drawing.Point(262, 19)
        Me.OwnProvidendAllowedTextBox.Name = "OwnProvidendAllowedTextBox"
        Me.OwnProvidendAllowedTextBox.ReadOnly = True
        Me.OwnProvidendAllowedTextBox.Size = New System.Drawing.Size(70, 20)
        Me.OwnProvidendAllowedTextBox.TabIndex = 1
        Me.OwnProvidendAllowedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'HOSPAllowTextBox
        '
        Me.HOSPAllowTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.HOSPAllowTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "HOSPAllow", True))
        Me.HOSPAllowTextBox.Location = New System.Drawing.Point(262, 149)
        Me.HOSPAllowTextBox.Name = "HOSPAllowTextBox"
        Me.HOSPAllowTextBox.ReadOnly = True
        Me.HOSPAllowTextBox.Size = New System.Drawing.Size(70, 20)
        Me.HOSPAllowTextBox.TabIndex = 10
        Me.HOSPAllowTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EmployerProvidendAllowedTextBox
        '
        Me.EmployerProvidendAllowedTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.EmployerProvidendAllowedTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "PensionAllowed", True))
        Me.EmployerProvidendAllowedTextBox.Location = New System.Drawing.Point(262, 44)
        Me.EmployerProvidendAllowedTextBox.Name = "EmployerProvidendAllowedTextBox"
        Me.EmployerProvidendAllowedTextBox.ReadOnly = True
        Me.EmployerProvidendAllowedTextBox.Size = New System.Drawing.Size(70, 20)
        Me.EmployerProvidendAllowedTextBox.TabIndex = 3
        Me.EmployerProvidendAllowedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'MedicalAllowedTextbox
        '
        Me.MedicalAllowedTextbox.BackColor = System.Drawing.SystemColors.Info
        Me.MedicalAllowedTextbox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "PensionAllowed", True))
        Me.MedicalAllowedTextbox.Location = New System.Drawing.Point(262, 97)
        Me.MedicalAllowedTextbox.Name = "MedicalAllowedTextbox"
        Me.MedicalAllowedTextbox.ReadOnly = True
        Me.MedicalAllowedTextbox.Size = New System.Drawing.Size(70, 20)
        Me.MedicalAllowedTextbox.TabIndex = 12
        Me.MedicalAllowedTextbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'MedicalPaidTextBox
        '
        Me.MedicalPaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.MedicalPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "MedicalPaid", True))
        Me.MedicalPaidTextBox.Location = New System.Drawing.Point(133, 97)
        Me.MedicalPaidTextBox.Name = "MedicalPaidTextBox"
        Me.MedicalPaidTextBox.ReadOnly = True
        Me.MedicalPaidTextBox.Size = New System.Drawing.Size(70, 20)
        Me.MedicalPaidTextBox.TabIndex = 11
        Me.MedicalPaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EmployerPensionPaidTextBox
        '
        Me.EmployerPensionPaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.EmployerPensionPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "EmployerPension", True))
        Me.EmployerPensionPaidTextBox.Location = New System.Drawing.Point(133, 44)
        Me.EmployerPensionPaidTextBox.Name = "EmployerPensionPaidTextBox"
        Me.EmployerPensionPaidTextBox.ReadOnly = True
        Me.EmployerPensionPaidTextBox.Size = New System.Drawing.Size(70, 20)
        Me.EmployerPensionPaidTextBox.TabIndex = 2
        Me.EmployerPensionPaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EducInsureTextBox
        '
        Me.EducInsureTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.EducInsureTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "EducInsure", True))
        Me.EducInsureTextBox.Location = New System.Drawing.Point(133, 71)
        Me.EducInsureTextBox.Name = "EducInsureTextBox"
        Me.EducInsureTextBox.ReadOnly = True
        Me.EducInsureTextBox.Size = New System.Drawing.Size(70, 20)
        Me.EducInsureTextBox.TabIndex = 5
        Me.EducInsureTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OwnProvidePaidTextBox
        '
        Me.OwnProvidePaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.OwnProvidePaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "LifeInsure", True))
        Me.OwnProvidePaidTextBox.Location = New System.Drawing.Point(133, 19)
        Me.OwnProvidePaidTextBox.Name = "OwnProvidePaidTextBox"
        Me.OwnProvidePaidTextBox.ReadOnly = True
        Me.OwnProvidePaidTextBox.Size = New System.Drawing.Size(70, 20)
        Me.OwnProvidePaidTextBox.TabIndex = 0
        Me.OwnProvidePaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.intBenefitLabel)
        Me.GroupBox4.Controls.Add(Me.HELBTextBox)
        Me.GroupBox4.Controls.Add(HELBLabel)
        Me.GroupBox4.Controls.Add(Me.NHIFTextBox)
        Me.GroupBox4.Controls.Add(NHIFLabel)
        Me.GroupBox4.Controls.Add(Me.IntBenefitTextBox)
        Me.GroupBox4.Controls.Add(Me.NSSFTextBox)
        Me.GroupBox4.Controls.Add(NSSFLabel)
        Me.GroupBox4.Controls.Add(Me.SACCOTextBox)
        Me.GroupBox4.Controls.Add(Me.OtherDeductionTextBox)
        Me.GroupBox4.Controls.Add(OtherDeductionLabel)
        Me.GroupBox4.Controls.Add(SACCOLabel)
        Me.GroupBox4.Controls.Add(Me.OtherDedButton)
        Me.GroupBox4.Controls.Add(Me.LoanRepayTextBox)
        Me.GroupBox4.Controls.Add(LoanRepayLabel)
        Me.GroupBox4.Location = New System.Drawing.Point(332, 294)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(339, 178)
        Me.GroupBox4.TabIndex = 4
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Deductions"
        '
        'intBenefitLabel
        '
        Me.intBenefitLabel.AutoSize = True
        Me.intBenefitLabel.Location = New System.Drawing.Point(204, 152)
        Me.intBenefitLabel.Name = "intBenefitLabel"
        Me.intBenefitLabel.Size = New System.Drawing.Size(58, 13)
        Me.intBenefitLabel.TabIndex = 86
        Me.intBenefitLabel.Text = "Int Benefit:"
        '
        'HELBTextBox
        '
        Me.HELBTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "HELB", True))
        Me.HELBTextBox.Location = New System.Drawing.Point(133, 71)
        Me.HELBTextBox.Name = "HELBTextBox"
        Me.HELBTextBox.Size = New System.Drawing.Size(199, 20)
        Me.HELBTextBox.TabIndex = 2
        Me.HELBTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'NHIFTextBox
        '
        Me.NHIFTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.NHIFTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "NHIF", True))
        Me.NHIFTextBox.Location = New System.Drawing.Point(133, 45)
        Me.NHIFTextBox.Name = "NHIFTextBox"
        Me.NHIFTextBox.ReadOnly = True
        Me.NHIFTextBox.Size = New System.Drawing.Size(199, 20)
        Me.NHIFTextBox.TabIndex = 1
        Me.NHIFTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'IntBenefitTextBox
        '
        Me.IntBenefitTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.IntBenefitTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "intBenefit", True))
        Me.IntBenefitTextBox.Location = New System.Drawing.Point(262, 149)
        Me.IntBenefitTextBox.Name = "IntBenefitTextBox"
        Me.IntBenefitTextBox.ReadOnly = True
        Me.IntBenefitTextBox.Size = New System.Drawing.Size(68, 20)
        Me.IntBenefitTextBox.TabIndex = 7
        Me.IntBenefitTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'NSSFTextBox
        '
        Me.NSSFTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "NSSF", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, Nothing, "N2"))
        Me.NSSFTextBox.Location = New System.Drawing.Point(133, 19)
        Me.NSSFTextBox.Name = "NSSFTextBox"
        Me.NSSFTextBox.Size = New System.Drawing.Size(199, 20)
        Me.NSSFTextBox.TabIndex = 0
        Me.NSSFTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SACCOTextBox
        '
        Me.SACCOTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "SACCO", True, System.Windows.Forms.DataSourceUpdateMode.OnValidation, "0.00", "N2"))
        Me.SACCOTextBox.Location = New System.Drawing.Point(133, 97)
        Me.SACCOTextBox.Name = "SACCOTextBox"
        Me.SACCOTextBox.Size = New System.Drawing.Size(199, 20)
        Me.SACCOTextBox.TabIndex = 3
        Me.SACCOTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OtherDeductionTextBox
        '
        Me.OtherDeductionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "OtherDeduction", True))
        Me.OtherDeductionTextBox.Location = New System.Drawing.Point(133, 123)
        Me.OtherDeductionTextBox.Name = "OtherDeductionTextBox"
        Me.OtherDeductionTextBox.Size = New System.Drawing.Size(199, 20)
        Me.OtherDeductionTextBox.TabIndex = 5
        Me.OtherDeductionTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OtherDedButton
        '
        Me.OtherDedButton.Location = New System.Drawing.Point(109, 122)
        Me.OtherDedButton.Name = "OtherDedButton"
        Me.OtherDedButton.Size = New System.Drawing.Size(25, 20)
        Me.OtherDedButton.TabIndex = 4
        Me.OtherDedButton.Text = "..."
        Me.OtherDedButton.UseVisualStyleBackColor = True
        '
        'LoanRepayTextBox
        '
        Me.LoanRepayTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "LoanRepay", True))
        Me.LoanRepayTextBox.Location = New System.Drawing.Point(133, 149)
        Me.LoanRepayTextBox.Name = "LoanRepayTextBox"
        Me.LoanRepayTextBox.Size = New System.Drawing.Size(70, 20)
        Me.LoanRepayTextBox.TabIndex = 6
        Me.LoanRepayTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.ValueOfQuatersTextBox)
        Me.GroupBox3.Controls.Add(FringeFeesLabel)
        Me.GroupBox3.Controls.Add(Me.FringeFeesTextBox)
        Me.GroupBox3.Controls.Add(CarValueLabel)
        Me.GroupBox3.Controls.Add(Me.CarValueTextBox)
        Me.GroupBox3.Controls.Add(RentPaidLabel)
        Me.GroupBox3.Controls.Add(Me.TelCostTextBox)
        Me.GroupBox3.Controls.Add(FringFurnitureLabel)
        Me.GroupBox3.Controls.Add(TelCostLabel)
        Me.GroupBox3.Controls.Add(Me.SchFeesPaidTextBox)
        Me.GroupBox3.Controls.Add(SchFeesPaidLabel)
        Me.GroupBox3.Controls.Add(Me.FringWatchTextBox)
        Me.GroupBox3.Controls.Add(FringWatchLabel)
        Me.GroupBox3.Controls.Add(FringeGardenLabel)
        Me.GroupBox3.Controls.Add(Me.FringMaidTextBox)
        Me.GroupBox3.Controls.Add(Me.FringeGardenTextBox)
        Me.GroupBox3.Controls.Add(FringMaidLabel)
        Me.GroupBox3.Controls.Add(Me.FringWaterTextBox)
        Me.GroupBox3.Controls.Add(Me.FringHouseTextBox)
        Me.GroupBox3.Controls.Add(FringWaterLabel)
        Me.GroupBox3.Controls.Add(FringHouseLabel)
        Me.GroupBox3.Controls.Add(Me.FringElecTextBox)
        Me.GroupBox3.Controls.Add(FringElecLabel)
        Me.GroupBox3.Controls.Add(Me.FringFurnitureTextBox)
        Me.GroupBox3.Controls.Add(Me.FringTelTextBox)
        Me.GroupBox3.Controls.Add(FringTelLabel)
        Me.GroupBox3.Controls.Add(Me.FringCarTextBox)
        Me.GroupBox3.Controls.Add(FringCarLabel)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 288)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(320, 294)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Fringe Benefits"
        '
        'ValueOfQuatersTextBox
        '
        Me.ValueOfQuatersTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.ValueOfQuatersTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "ValueOfQuaters", True))
        Me.ValueOfQuatersTextBox.Location = New System.Drawing.Point(93, 71)
        Me.ValueOfQuatersTextBox.Name = "ValueOfQuatersTextBox"
        Me.ValueOfQuatersTextBox.ReadOnly = True
        Me.ValueOfQuatersTextBox.Size = New System.Drawing.Size(69, 20)
        Me.ValueOfQuatersTextBox.TabIndex = 103
        Me.ValueOfQuatersTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringeFeesTextBox
        '
        Me.FringeFeesTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringeFeesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringeFees", True))
        Me.FringeFeesTextBox.Location = New System.Drawing.Point(238, 97)
        Me.FringeFeesTextBox.Name = "FringeFeesTextBox"
        Me.FringeFeesTextBox.ReadOnly = True
        Me.FringeFeesTextBox.Size = New System.Drawing.Size(70, 20)
        Me.FringeFeesTextBox.TabIndex = 7
        Me.FringeFeesTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CarValueTextBox
        '
        Me.CarValueTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.CarValueTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "CarValue", True))
        Me.CarValueTextBox.Location = New System.Drawing.Point(93, 46)
        Me.CarValueTextBox.Name = "CarValueTextBox"
        Me.CarValueTextBox.ReadOnly = True
        Me.CarValueTextBox.Size = New System.Drawing.Size(70, 20)
        Me.CarValueTextBox.TabIndex = 2
        Me.CarValueTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TelCostTextBox
        '
        Me.TelCostTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "TelCost", True))
        Me.TelCostTextBox.Location = New System.Drawing.Point(93, 19)
        Me.TelCostTextBox.Name = "TelCostTextBox"
        Me.TelCostTextBox.Size = New System.Drawing.Size(70, 20)
        Me.TelCostTextBox.TabIndex = 0
        Me.TelCostTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SchFeesPaidTextBox
        '
        Me.SchFeesPaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.SchFeesPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "SchFeesPaid", True))
        Me.SchFeesPaidTextBox.Location = New System.Drawing.Point(92, 97)
        Me.SchFeesPaidTextBox.Name = "SchFeesPaidTextBox"
        Me.SchFeesPaidTextBox.ReadOnly = True
        Me.SchFeesPaidTextBox.Size = New System.Drawing.Size(70, 20)
        Me.SchFeesPaidTextBox.TabIndex = 6
        Me.SchFeesPaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringWatchTextBox
        '
        Me.FringWatchTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringWatchTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringWatch", True))
        Me.FringWatchTextBox.Location = New System.Drawing.Point(93, 227)
        Me.FringWatchTextBox.Name = "FringWatchTextBox"
        Me.FringWatchTextBox.ReadOnly = True
        Me.FringWatchTextBox.Size = New System.Drawing.Size(216, 20)
        Me.FringWatchTextBox.TabIndex = 12
        Me.FringWatchTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringMaidTextBox
        '
        Me.FringMaidTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringMaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringMaid", True))
        Me.FringMaidTextBox.Location = New System.Drawing.Point(93, 201)
        Me.FringMaidTextBox.Name = "FringMaidTextBox"
        Me.FringMaidTextBox.ReadOnly = True
        Me.FringMaidTextBox.Size = New System.Drawing.Size(216, 20)
        Me.FringMaidTextBox.TabIndex = 11
        Me.FringMaidTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringeGardenTextBox
        '
        Me.FringeGardenTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringeGardenTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringeGarden", True))
        Me.FringeGardenTextBox.Location = New System.Drawing.Point(92, 253)
        Me.FringeGardenTextBox.Name = "FringeGardenTextBox"
        Me.FringeGardenTextBox.ReadOnly = True
        Me.FringeGardenTextBox.Size = New System.Drawing.Size(216, 20)
        Me.FringeGardenTextBox.TabIndex = 13
        Me.FringeGardenTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringWaterTextBox
        '
        Me.FringWaterTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringWaterTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringWater", True))
        Me.FringWaterTextBox.Location = New System.Drawing.Point(93, 175)
        Me.FringWaterTextBox.Name = "FringWaterTextBox"
        Me.FringWaterTextBox.ReadOnly = True
        Me.FringWaterTextBox.Size = New System.Drawing.Size(216, 20)
        Me.FringWaterTextBox.TabIndex = 10
        Me.FringWaterTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringHouseTextBox
        '
        Me.FringHouseTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringHouseTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringHouse", True))
        Me.FringHouseTextBox.Location = New System.Drawing.Point(238, 71)
        Me.FringHouseTextBox.Name = "FringHouseTextBox"
        Me.FringHouseTextBox.ReadOnly = True
        Me.FringHouseTextBox.Size = New System.Drawing.Size(70, 20)
        Me.FringHouseTextBox.TabIndex = 5
        Me.FringHouseTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringElecTextBox
        '
        Me.FringElecTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringElecTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringElec", True))
        Me.FringElecTextBox.Location = New System.Drawing.Point(92, 149)
        Me.FringElecTextBox.Name = "FringElecTextBox"
        Me.FringElecTextBox.ReadOnly = True
        Me.FringElecTextBox.Size = New System.Drawing.Size(216, 20)
        Me.FringElecTextBox.TabIndex = 9
        Me.FringElecTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringFurnitureTextBox
        '
        Me.FringFurnitureTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringFurnitureTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringFurniture", True))
        Me.FringFurnitureTextBox.Location = New System.Drawing.Point(92, 123)
        Me.FringFurnitureTextBox.Name = "FringFurnitureTextBox"
        Me.FringFurnitureTextBox.ReadOnly = True
        Me.FringFurnitureTextBox.Size = New System.Drawing.Size(216, 20)
        Me.FringFurnitureTextBox.TabIndex = 8
        Me.FringFurnitureTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringTelTextBox
        '
        Me.FringTelTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringTelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringTel", True))
        Me.FringTelTextBox.Location = New System.Drawing.Point(238, 19)
        Me.FringTelTextBox.Name = "FringTelTextBox"
        Me.FringTelTextBox.ReadOnly = True
        Me.FringTelTextBox.Size = New System.Drawing.Size(70, 20)
        Me.FringTelTextBox.TabIndex = 1
        Me.FringTelTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FringCarTextBox
        '
        Me.FringCarTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FringCarTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "FringCar", True))
        Me.FringCarTextBox.Location = New System.Drawing.Point(238, 46)
        Me.FringCarTextBox.Name = "FringCarTextBox"
        Me.FringCarTextBox.ReadOnly = True
        Me.FringCarTextBox.Size = New System.Drawing.Size(70, 20)
        Me.FringCarTextBox.TabIndex = 3
        Me.FringCarTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.InKindTextBox)
        Me.GroupBox2.Controls.Add(Me.PensionLabel)
        Me.GroupBox2.Controls.Add(BasicPayLabel)
        Me.GroupBox2.Controls.Add(Me.RetireePensionTextBox)
        Me.GroupBox2.Controls.Add(Me.PdTotalTextBox)
        Me.GroupBox2.Controls.Add(PdDaysLabel)
        Me.GroupBox2.Controls.Add(Me.PdDaysTextBox)
        Me.GroupBox2.Controls.Add(Me.AdvanceTextBox)
        Me.GroupBox2.Controls.Add(AdvanceLabel)
        Me.GroupBox2.Controls.Add(Me.PdRateTextBox)
        Me.GroupBox2.Controls.Add(PdRateLabel)
        Me.GroupBox2.Controls.Add(PerDiemLabel)
        Me.GroupBox2.Controls.Add(Me.BasicPayTextBox)
        Me.GroupBox2.Controls.Add(Me.OtherIncomesTextBox)
        Me.GroupBox2.Controls.Add(OtherIncomesLabel)
        Me.GroupBox2.Controls.Add(Me.AllowButton)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 111)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(320, 177)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "e"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(170, 152)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 13)
        Me.Label1.TabIndex = 104
        Me.Label1.Text = "In-Kind:"
        '
        'InKindTextBox
        '
        Me.InKindTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.InKindTextBox.Location = New System.Drawing.Point(238, 149)
        Me.InKindTextBox.Name = "InKindTextBox"
        Me.InKindTextBox.ReadOnly = True
        Me.InKindTextBox.Size = New System.Drawing.Size(70, 20)
        Me.InKindTextBox.TabIndex = 7
        Me.InKindTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PensionLabel
        '
        Me.PensionLabel.AutoSize = True
        Me.PensionLabel.Location = New System.Drawing.Point(166, 22)
        Me.PensionLabel.Name = "PensionLabel"
        Me.PensionLabel.Size = New System.Drawing.Size(69, 13)
        Me.PensionLabel.TabIndex = 105
        Me.PensionLabel.Text = "Pension Pay:"
        Me.PensionLabel.Visible = False
        '
        'RetireePensionTextBox
        '
        Me.RetireePensionTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.RetireePensionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "RetireePension", True))
        Me.RetireePensionTextBox.Location = New System.Drawing.Point(235, 18)
        Me.RetireePensionTextBox.Name = "RetireePensionTextBox"
        Me.RetireePensionTextBox.ReadOnly = True
        Me.RetireePensionTextBox.Size = New System.Drawing.Size(70, 20)
        Me.RetireePensionTextBox.TabIndex = 1
        Me.RetireePensionTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.RetireePensionTextBox.Visible = False
        '
        'PdTotalTextBox
        '
        Me.PdTotalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "pdTotal", True))
        Me.PdTotalTextBox.Location = New System.Drawing.Point(93, 44)
        Me.PdTotalTextBox.Name = "PdTotalTextBox"
        Me.PdTotalTextBox.ReadOnly = True
        Me.PdTotalTextBox.Size = New System.Drawing.Size(215, 20)
        Me.PdTotalTextBox.TabIndex = 2
        Me.PdTotalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PdDaysTextBox
        '
        Me.PdDaysTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "pdDays", True))
        Me.PdDaysTextBox.Location = New System.Drawing.Point(93, 70)
        Me.PdDaysTextBox.Name = "PdDaysTextBox"
        Me.PdDaysTextBox.Size = New System.Drawing.Size(70, 20)
        Me.PdDaysTextBox.TabIndex = 3
        Me.PdDaysTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'AdvanceTextBox
        '
        Me.AdvanceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "Advance", True))
        Me.AdvanceTextBox.Location = New System.Drawing.Point(93, 96)
        Me.AdvanceTextBox.Name = "AdvanceTextBox"
        Me.AdvanceTextBox.Size = New System.Drawing.Size(216, 20)
        Me.AdvanceTextBox.TabIndex = 5
        Me.AdvanceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PdRateTextBox
        '
        Me.PdRateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "pdRate", True))
        Me.PdRateTextBox.Location = New System.Drawing.Point(238, 70)
        Me.PdRateTextBox.Name = "PdRateTextBox"
        Me.PdRateTextBox.Size = New System.Drawing.Size(70, 20)
        Me.PdRateTextBox.TabIndex = 4
        Me.PdRateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BasicPayTextBox
        '
        Me.BasicPayTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.BasicPayTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "BasicPay", True))
        Me.BasicPayTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BasicPayTextBox.Location = New System.Drawing.Point(93, 18)
        Me.BasicPayTextBox.Name = "BasicPayTextBox"
        Me.BasicPayTextBox.ReadOnly = True
        Me.BasicPayTextBox.Size = New System.Drawing.Size(71, 20)
        Me.BasicPayTextBox.TabIndex = 0
        Me.BasicPayTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OtherIncomesTextBox
        '
        Me.OtherIncomesTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.OtherIncomesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayslipItemsBindingSource, "OtherIncomes", True))
        Me.OtherIncomesTextBox.Location = New System.Drawing.Point(92, 149)
        Me.OtherIncomesTextBox.Name = "OtherIncomesTextBox"
        Me.OtherIncomesTextBox.ReadOnly = True
        Me.OtherIncomesTextBox.Size = New System.Drawing.Size(70, 20)
        Me.OtherIncomesTextBox.TabIndex = 6
        Me.OtherIncomesTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'AllowButton
        '
        Me.AllowButton.Location = New System.Drawing.Point(68, 148)
        Me.AllowButton.Name = "AllowButton"
        Me.AllowButton.Size = New System.Drawing.Size(25, 20)
        Me.AllowButton.TabIndex = 85
        Me.AllowButton.Text = "..."
        Me.AllowButton.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ToLabel)
        Me.GroupBox1.Controls.Add(Me.FromLabel)
        Me.GroupBox1.Controls.Add(Me.ProratedCheckBox)
        Me.GroupBox1.Controls.Add(Label9)
        Me.GroupBox1.Controls.Add(Me.FromComboBox)
        Me.GroupBox1.Controls.Add(Me.ToComboBox)
        Me.GroupBox1.Controls.Add(YearIDLabel)
        Me.GroupBox1.Controls.Add(MonthIDLabel)
        Me.GroupBox1.Controls.Add(EmployeeIDLabel)
        Me.GroupBox1.Controls.Add(Me.EmployeeIDComboBox)
        Me.GroupBox1.Controls.Add(Me.MonthIDComboBox)
        Me.GroupBox1.Controls.Add(Me.YearIDComboBox)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(320, 102)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Identity"
        '
        'ProratedCheckBox
        '
        Me.ProratedCheckBox.AutoSize = True
        Me.ProratedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.PayslipItemsBindingSource, "Prorate", True))
        Me.ProratedCheckBox.Location = New System.Drawing.Point(92, 74)
        Me.ProratedCheckBox.Name = "ProratedCheckBox"
        Me.ProratedCheckBox.Size = New System.Drawing.Size(15, 14)
        Me.ProratedCheckBox.TabIndex = 89
        Me.ProratedCheckBox.UseVisualStyleBackColor = True
        '
        'FromComboBox
        '
        Me.FromComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PayslipItemsBindingSource, "FromID", True))
        Me.FromComboBox.DataSource = Me.CalendarDayBindingSource1
        Me.FromComboBox.DisplayMember = "DayOfMonth"
        Me.FromComboBox.Enabled = False
        Me.FromComboBox.FormattingEnabled = True
        Me.FromComboBox.Location = New System.Drawing.Point(163, 71)
        Me.FromComboBox.Name = "FromComboBox"
        Me.FromComboBox.Size = New System.Drawing.Size(55, 21)
        Me.FromComboBox.TabIndex = 3
        Me.FromComboBox.ValueMember = "DayID"
        Me.FromComboBox.Visible = False
        '
        'CalendarDayBindingSource1
        '
        Me.CalendarDayBindingSource1.DataMember = "CalendarDay"
        Me.CalendarDayBindingSource1.DataSource = Me.MyDataSet
        '
        'ToComboBox
        '
        Me.ToComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PayslipItemsBindingSource, "ToID", True))
        Me.ToComboBox.DataSource = Me.CalendarDayBindingSource
        Me.ToComboBox.DisplayMember = "DayOfMonth"
        Me.ToComboBox.Enabled = False
        Me.ToComboBox.FormattingEnabled = True
        Me.ToComboBox.Location = New System.Drawing.Point(253, 71)
        Me.ToComboBox.Name = "ToComboBox"
        Me.ToComboBox.Size = New System.Drawing.Size(55, 21)
        Me.ToComboBox.TabIndex = 2
        Me.ToComboBox.ValueMember = "DayID"
        Me.ToComboBox.Visible = False
        '
        'CalendarDayBindingSource
        '
        Me.CalendarDayBindingSource.DataMember = "CalendarDay"
        Me.CalendarDayBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PayslipItemsBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(93, 44)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(215, 21)
        Me.EmployeeIDComboBox.TabIndex = 2
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'MonthIDComboBox
        '
        Me.MonthIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PayslipItemsBindingSource, "MonthID", True))
        Me.MonthIDComboBox.DataSource = Me.PayslipMonthBindingSource
        Me.MonthIDComboBox.DisplayMember = "MonthFull"
        Me.MonthIDComboBox.FormattingEnabled = True
        Me.MonthIDComboBox.Location = New System.Drawing.Point(216, 16)
        Me.MonthIDComboBox.Name = "MonthIDComboBox"
        Me.MonthIDComboBox.Size = New System.Drawing.Size(92, 21)
        Me.MonthIDComboBox.TabIndex = 1
        Me.MonthIDComboBox.ValueMember = "MonthID"
        '
        'YearIDComboBox
        '
        Me.YearIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PayslipItemsBindingSource, "YearID", True))
        Me.YearIDComboBox.DataSource = Me.PayslipYearBindingSource
        Me.YearIDComboBox.DisplayMember = "PayrollYear"
        Me.YearIDComboBox.FormattingEnabled = True
        Me.YearIDComboBox.Location = New System.Drawing.Point(93, 16)
        Me.YearIDComboBox.Name = "YearIDComboBox"
        Me.YearIDComboBox.Size = New System.Drawing.Size(76, 21)
        Me.YearIDComboBox.TabIndex = 0
        Me.YearIDComboBox.ValueMember = "YearID"
        '
        'ClosedCheckBox
        '
        Me.ClosedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.PayslipItemsBindingSource, "Closed", True))
        Me.ClosedCheckBox.Enabled = False
        Me.ClosedCheckBox.Location = New System.Drawing.Point(132, 483)
        Me.ClosedCheckBox.Name = "ClosedCheckBox"
        Me.ClosedCheckBox.Size = New System.Drawing.Size(18, 24)
        Me.ClosedCheckBox.TabIndex = 124
        Me.ClosedCheckBox.UseVisualStyleBackColor = True
        '
        'NHIFNewCatBindingSource
        '
        Me.NHIFNewCatBindingSource.DataMember = "NHIFNewCat"
        Me.NHIFNewCatBindingSource.DataSource = Me.MyDataSet
        '
        'NHIFNewCatTableAdapter
        '
        Me.NHIFNewCatTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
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
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Me.AccountsTableAdapter
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AdvancesTableAdapter = Nothing
        Me.TableAdapterManager.AnnDetailsTableAdapter = Me.AnnDetailsTableAdapter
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
        Me.TableAdapterManager.CompanyInfoTableAdapter = Me.CompanyInfoTableAdapter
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
        Me.TableAdapterManager.EmpAllowancesTableAdapter = Me.EmpAllowancesTableAdapter
        Me.TableAdapterManager.EmpAllowTypeTableAdapter = Nothing
        Me.TableAdapterManager.EmpCarTableAdapter = Me.EmpCarTableAdapter
        Me.TableAdapterManager.EmpCategoryTableAdapter = Nothing
        Me.TableAdapterManager.EmpDeductionsTableAdapter = Me.EmpDeductionsTableAdapter
        Me.TableAdapterManager.EmpDependantTableAdapter = Nothing
        Me.TableAdapterManager.EmpEducInsureTableAdapter = Me.EmpEducInsureTableAdapter
        Me.TableAdapterManager.EmpFeesTableAdapter = Me.EmpFeesTableAdapter
        Me.TableAdapterManager.EmpFurnitureTableAdapter = Me.EmpFurnitureTableAdapter
        Me.TableAdapterManager.EmpHELBTableAdapter = Me.EmpHELBTableAdapter
        Me.TableAdapterManager.EmpHOSPTableAdapter = Me.EmpHOSPTableAdapter
        Me.TableAdapterManager.EmpHousingTableAdapter = Me.EmpHousingTableAdapter
        Me.TableAdapterManager.EmpIntRateTableAdapter = Me.EmpIntRateTableAdapter
        Me.TableAdapterManager.EmpLeaveDaysTableAdapter = Nothing
        Me.TableAdapterManager.EmpLeaveTableAdapter = Nothing
        Me.TableAdapterManager.EmpLifeInsureTableAdapter = Me.EmpLifeInsureTableAdapter
        Me.TableAdapterManager.EmpLoanTableAdapter = Me.EmpLoanTableAdapter
        Me.TableAdapterManager.EmployeeBankTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeProjectTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeTableAdapter = Me.EmployeeTableAdapter
        Me.TableAdapterManager.EmpLumpsumDetailTableAdapter = Nothing
        Me.TableAdapterManager.EmpLumpsumTableAdapter = Nothing
        Me.TableAdapterManager.EmpMedicalTableAdapter = Me.EmpMedicalTableAdapter
        Me.TableAdapterManager.EmpOwnerOccupiedTableAdapter = Me.EmpOwnerOccupiedTableAdapter
        Me.TableAdapterManager.EmpPayeeTableAdapter = Nothing
        Me.TableAdapterManager.EmpPensionTableAdapter = Me.EmpPensionTableAdapter
        Me.TableAdapterManager.EmpSACCOTableAdapter = Me.EmpSACCOTableAdapter
        Me.TableAdapterManager.EmpSalaryTableAdapter = Me.EmpSalaryTableAdapter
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
        Me.TableAdapterManager.NHIFCatTableAdapter = Me.NHIFCatTableAdapter
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Me.NHIFNewCatTableAdapter
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemTypeIDTableAdapter = Nothing
        Me.TableAdapterManager.PayrollMonthTableAdapter = Me.PayrollMonthTableAdapter
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Me.PayrollYearTableAdapter
        Me.TableAdapterManager.PayslipItemsTableAdapter = Me.PayslipItemsTableAdapter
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
        Me.TableAdapterManager.RemindRetireTableAdapter = Me.RemindRetireTableAdapter
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager.smsTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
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
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.Panel1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Panel2)
        Me.SplitContainer1.Size = New System.Drawing.Size(827, 682)
        Me.SplitContainer1.SplitterDistance = 717
        Me.SplitContainer1.TabIndex = 4
        '
        'CalendarDayTableAdapter
        '
        Me.CalendarDayTableAdapter.ClearBeforeFill = True
        '
        'EmployeePayeeGridBindingSource
        '
        Me.EmployeePayeeGridBindingSource.DataMember = "EmployeePayeeGrid"
        Me.EmployeePayeeGridBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeePayeeGridTableAdapter
        '
        Me.EmployeePayeeGridTableAdapter.ClearBeforeFill = True
        '
        'PaySlip
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(827, 682)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "PaySlip"
        Me.Text = "Payslip"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayslipMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayslipYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpCarBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHousingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHOSPBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpFeesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpFurnitureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLifeInsureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CarBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RemindRetireBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHELBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpMedicalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpOwnerOccupiedBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpSACCOBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AllowancesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DeductionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NHIFCatBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpIntRateBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.AccountGroupBox.ResumeLayout(False)
        Me.AccountGroupBox.PerformLayout()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.CalendarDayBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CalendarDayBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NHIFNewCatBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmployeePayeeGridBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents PayslipItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayslipMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayslipYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ConstantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpCarBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpEducInsureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpHousingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpHOSPBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpFeesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpFurnitureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLifeInsureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CarBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLoanBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RemindRetireBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AnnDetailsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpSalaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpHELBBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpMedicalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpOwnerOccupiedBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpSACCOBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPensionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AllowancesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DeductionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents NHIFCatBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpIntRateBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents PayslipItemsTableAdapter As MainDataSetTableAdapters.PayslipItemsTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents ConstantTableAdapter As MainDataSetTableAdapters.ConstantTableAdapter
    Friend WithEvents EmpCarTableAdapter As MainDataSetTableAdapters.EmpCarTableAdapter
    Friend WithEvents EmpEducInsureTableAdapter As MainDataSetTableAdapters.EmpEducInsureTableAdapter
    Friend WithEvents EmpHousingTableAdapter As MainDataSetTableAdapters.EmpHousingTableAdapter
    Friend WithEvents EmpHOSPTableAdapter As MainDataSetTableAdapters.EmpHOSPTableAdapter
    Friend WithEvents EmpFeesTableAdapter As MainDataSetTableAdapters.EmpFeesTableAdapter
    Friend WithEvents EmpFurnitureTableAdapter As MainDataSetTableAdapters.EmpFurnitureTableAdapter
    Friend WithEvents EmpLifeInsureTableAdapter As MainDataSetTableAdapters.EmpLifeInsureTableAdapter
    Friend WithEvents EmpLoanTableAdapter As MainDataSetTableAdapters.EmpLoanTableAdapter
    Friend WithEvents RemindRetireTableAdapter As MainDataSetTableAdapters.RemindRetireTableAdapter
    Friend WithEvents AnnDetailsTableAdapter As MainDataSetTableAdapters.AnnDetailsTableAdapter
    Friend WithEvents EmpSalaryTableAdapter As MainDataSetTableAdapters.EmpSalaryTableAdapter
    Friend WithEvents EmpHELBTableAdapter As MainDataSetTableAdapters.EmpHELBTableAdapter
    Friend WithEvents EmpMedicalTableAdapter As MainDataSetTableAdapters.EmpMedicalTableAdapter
    Friend WithEvents EmpOwnerOccupiedTableAdapter As MainDataSetTableAdapters.EmpOwnerOccupiedTableAdapter
    Friend WithEvents EmpSACCOTableAdapter As MainDataSetTableAdapters.EmpSACCOTableAdapter
    Friend WithEvents EmpPensionTableAdapter As MainDataSetTableAdapters.EmpPensionTableAdapter
    Friend WithEvents EmpAllowancesTableAdapter As MainDataSetTableAdapters.EmpAllowancesTableAdapter
    Friend WithEvents EmpDeductionsTableAdapter As MainDataSetTableAdapters.EmpDeductionsTableAdapter
    Friend WithEvents NHIFCatTableAdapter As MainDataSetTableAdapters.NHIFCatTableAdapter
    Friend WithEvents EmpIntRateTableAdapter As MainDataSetTableAdapters.EmpIntRateTableAdapter
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents PreviousmonthButton As System.Windows.Forms.Button
    Friend WithEvents ExistCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents pdfButton As System.Windows.Forms.Button
    Friend WithEvents ExcelButton As System.Windows.Forms.Button
    Friend WithEvents EmailPDFButton As System.Windows.Forms.Button
    Friend WithEvents PreviewButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents ComputeButton As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents msgTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents NetIncomeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PersReliefTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TaxableIncomeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TotalDeductionsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GrossIncomeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PAYETextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents EducAllowedTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OwnProvidendAllowedTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployerProvidendAllowedTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MedicalAllowedTextbox As System.Windows.Forms.TextBox
    Friend WithEvents MedicalPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents HOSPAllowTextBox As System.Windows.Forms.TextBox
    Friend WithEvents HOSPlanPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents HomeAllowTextBox As System.Windows.Forms.TextBox
    Friend WithEvents HomeIntPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployerPensionPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EducInsureTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OwnProvidePaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents intBenefitLabel As System.Windows.Forms.Label
    Friend WithEvents HELBTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NHIFTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IntBenefitTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NSSFTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SACCOTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OtherDeductionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OtherDedButton As System.Windows.Forms.Button
    Friend WithEvents LoanRepayTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents FringeFeesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CarValueTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelCostTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SchFeesPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringWatchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringMaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringeGardenTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringWaterTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringHouseTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringElecTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringFurnitureTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringTelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FringCarTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents InKindTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PensionLabel As System.Windows.Forms.Label
    Friend WithEvents RetireePensionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PdTotalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PdDaysTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AdvanceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PdRateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BasicPayTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OtherIncomesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AllowButton As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MonthIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents YearIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ValueOfQuatersTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NHIFNewCatBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents NHIFNewCatTableAdapter As MainDataSetTableAdapters.NHIFNewCatTableAdapter
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents NHIFCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents InsureReliefTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LifeInsurePaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LifeInsureAllowedTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents AccountGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents myToolTip As System.Windows.Forms.ToolTip
    Friend WithEvents ClosedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ProratedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents FromComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ToComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CalendarDayBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CalendarDayTableAdapter As ChurchManagement.MainDataSetTableAdapters.CalendarDayTableAdapter
    Friend WithEvents CalendarDayBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents FromLabel As System.Windows.Forms.Label
    Friend WithEvents ToLabel As System.Windows.Forms.Label
    Friend WithEvents EmployeePayeeGridBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeePayeeGridTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeePayeeGridTableAdapter
End Class
