<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReportForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ReportForm))
        Me.ReturnsRptYesRadioButton = New System.Windows.Forms.RadioButton()
        Me.ReturnsRptNoRadioButton = New System.Windows.Forms.RadioButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.NoteTextBox = New System.Windows.Forms.TextBox()
        Me.ReturnsRptOKButton = New System.Windows.Forms.Button()
        Me.ReturnsRptSelectComboBox = New System.Windows.Forms.ComboBox()
        Me.PayrollMonthBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ReturnsRptPDFRadioButton = New System.Windows.Forms.RadioButton()
        Me.QuickRptEmailRadioButton = New System.Windows.Forms.RadioButton()
        Me.PayrollYearBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ReturnsRptPrinterRadioButton = New System.Windows.Forms.RadioButton()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.MonthComboBox = New System.Windows.Forms.ComboBox()
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label17 = New System.Windows.Forms.Label()
        Me.YearComboBox = New System.Windows.Forms.ComboBox()
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label18 = New System.Windows.Forms.Label()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ReportComboBox = New System.Windows.Forms.ComboBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.FormatComboBox = New System.Windows.Forms.ComboBox()
        Me.PrintRptButton = New System.Windows.Forms.Button()
        Me.ViewButton = New System.Windows.Forms.Button()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.ExportButton = New System.Windows.Forms.Button()
        Me.EmployeeComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label19 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.QuickRptOKButton = New System.Windows.Forms.Button()
        Me.QuickRptPDFRadioButton = New System.Windows.Forms.RadioButton()
        Me.QuickRptPrintRadioButton = New System.Windows.Forms.RadioButton()
        Me.UsersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RemindRetireBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProviderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayslipItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollReturnsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NHIFNewCatBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NHIFCatBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NextOfKinBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FYEndBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FrequencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.PayrollReturnsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollReturnsTableAdapter()
        Me.PayslipItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayslipItemsTableAdapter()
        Me.AnnDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AnnDetailsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnnDetailsTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.AnniversaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnniversaryTableAdapter()
        Me.ConstantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ConstantTableAdapter()
        Me.CountryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CountryTableAdapter()
        Me.DepartmentTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.EmpAllowancesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpAllowancesTableAdapter()
        Me.EmpAllowTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpAllowTypeTableAdapter()
        Me.EmpCarTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpCarTableAdapter()
        Me.EmpCategoryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpCategoryTableAdapter()
        Me.EmpDeductionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDeductionsTableAdapter()
        Me.EmpDependantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDependantTableAdapter()
        Me.EmpEducInsureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpEducInsureTableAdapter()
        Me.EmpFeesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpFeesTableAdapter()
        Me.EmpFurnitureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpFurnitureTableAdapter()
        Me.EmpHELBTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHELBTableAdapter()
        Me.EmpHOSPTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHOSPTableAdapter()
        Me.EmpHousingTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHousingTableAdapter()
        Me.EmpIntRateTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpIntRateTableAdapter()
        Me.EmpLeaveDaysTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLeaveDaysTableAdapter()
        Me.EmpLeaveTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLeaveTableAdapter()
        Me.EmpLifeInsureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLifeInsureTableAdapter()
        Me.EmpLoanTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLoanTableAdapter()
        Me.EmpLumpsumDetailTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLumpsumDetailTableAdapter()
        Me.EmpLumpsumTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLumpsumTableAdapter()
        Me.EmpMedicalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpMedicalTableAdapter()
        Me.EmpOwnerOccupiedTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpOwnerOccupiedTableAdapter()
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.EmpPensionTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPensionTableAdapter()
        Me.EmpSACCOTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpSACCOTableAdapter()
        Me.EmpSalaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpSalaryTableAdapter()
        Me.EmpScaleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpScaleTableAdapter()
        Me.EmpTimeSheetTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpTimeSheetTableAdapter()
        Me.FrequencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.FrequencyTableAdapter()
        Me.FYEndTableAdapter = New ChurchManagement.MainDataSetTableAdapters.FYEndTableAdapter()
        Me.NextOfKinTableAdapter = New ChurchManagement.MainDataSetTableAdapters.NextOfKinTableAdapter()
        Me.NHIFCatTableAdapter = New ChurchManagement.MainDataSetTableAdapters.NHIFCatTableAdapter()
        Me.NHIFNewCatTableAdapter = New ChurchManagement.MainDataSetTableAdapters.NHIFNewCatTableAdapter()
        Me.ProjectTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProjectTableAdapter()
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.RemindRetireTableAdapter = New ChurchManagement.MainDataSetTableAdapters.RemindRetireTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.UsersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter()
        Me.AnniversaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ConstantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CountryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpAllowancesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpAllowTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpCarBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpCategoryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpDeductionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpDependantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpEducInsureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpFeesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpFurnitureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpHELBBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpHOSPBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpHousingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpIntRateBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLeaveBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLeaveDaysBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLifeInsureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLoanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLumpsumBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLumpsumDetailBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpMedicalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpOwnerOccupiedBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPensionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpSACCOBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpSalaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpScaleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpTimeSheetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GroupBox4.SuspendLayout()
        CType(Me.PayrollMonthBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox6.SuspendLayout()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RemindRetireBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollReturnsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NHIFNewCatBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NHIFCatBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NextOfKinBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FYEndBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FrequencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CountryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpAllowancesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpAllowTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpCarBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpCategoryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpDeductionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpFeesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpFurnitureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHELBBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHOSPBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHousingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpIntRateBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLeaveBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLeaveDaysBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLifeInsureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLumpsumBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLumpsumDetailBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpMedicalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpOwnerOccupiedBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpSACCOBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpScaleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpTimeSheetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ReturnsRptYesRadioButton
        '
        Me.ReturnsRptYesRadioButton.AutoSize = True
        Me.ReturnsRptYesRadioButton.Checked = True
        Me.ReturnsRptYesRadioButton.Location = New System.Drawing.Point(9, 12)
        Me.ReturnsRptYesRadioButton.Name = "ReturnsRptYesRadioButton"
        Me.ReturnsRptYesRadioButton.Size = New System.Drawing.Size(43, 17)
        Me.ReturnsRptYesRadioButton.TabIndex = 0
        Me.ReturnsRptYesRadioButton.TabStop = True
        Me.ReturnsRptYesRadioButton.Text = "Yes"
        Me.ReturnsRptYesRadioButton.UseVisualStyleBackColor = True
        '
        'ReturnsRptNoRadioButton
        '
        Me.ReturnsRptNoRadioButton.AutoSize = True
        Me.ReturnsRptNoRadioButton.Location = New System.Drawing.Point(76, 12)
        Me.ReturnsRptNoRadioButton.Name = "ReturnsRptNoRadioButton"
        Me.ReturnsRptNoRadioButton.Size = New System.Drawing.Size(39, 17)
        Me.ReturnsRptNoRadioButton.TabIndex = 1
        Me.ReturnsRptNoRadioButton.Text = "No"
        Me.ReturnsRptNoRadioButton.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.ReturnsRptNoRadioButton)
        Me.GroupBox4.Controls.Add(Me.ReturnsRptYesRadioButton)
        Me.GroupBox4.Location = New System.Drawing.Point(96, 47)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(145, 32)
        Me.GroupBox4.TabIndex = 1
        Me.GroupBox4.TabStop = False
        '
        'NoteTextBox
        '
        Me.NoteTextBox.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.NoteTextBox.Location = New System.Drawing.Point(13, 121)
        Me.NoteTextBox.Multiline = True
        Me.NoteTextBox.Name = "NoteTextBox"
        Me.NoteTextBox.ReadOnly = True
        Me.NoteTextBox.Size = New System.Drawing.Size(392, 35)
        Me.NoteTextBox.TabIndex = 59
        Me.NoteTextBox.Text = "NB: This procedure will also lock the selected months payslips. Locked payslips a" & _
            "re not available for editing"
        '
        'ReturnsRptOKButton
        '
        Me.ReturnsRptOKButton.Location = New System.Drawing.Point(344, 92)
        Me.ReturnsRptOKButton.Name = "ReturnsRptOKButton"
        Me.ReturnsRptOKButton.Size = New System.Drawing.Size(61, 23)
        Me.ReturnsRptOKButton.TabIndex = 3
        Me.ReturnsRptOKButton.Text = "OK"
        Me.ReturnsRptOKButton.UseVisualStyleBackColor = True
        '
        'ReturnsRptSelectComboBox
        '
        Me.ReturnsRptSelectComboBox.FormattingEnabled = True
        Me.ReturnsRptSelectComboBox.Items.AddRange(New Object() {"- Select Returns -", "Quartely Returns", "Monthly Returns", "Annual Returns"})
        Me.ReturnsRptSelectComboBox.Location = New System.Drawing.Point(13, 19)
        Me.ReturnsRptSelectComboBox.Name = "ReturnsRptSelectComboBox"
        Me.ReturnsRptSelectComboBox.Size = New System.Drawing.Size(228, 21)
        Me.ReturnsRptSelectComboBox.TabIndex = 0
        '
        'PayrollMonthBindingSource1
        '
        Me.PayrollMonthBindingSource1.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource1.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ReturnsRptPDFRadioButton
        '
        Me.ReturnsRptPDFRadioButton.AutoSize = True
        Me.ReturnsRptPDFRadioButton.Checked = True
        Me.ReturnsRptPDFRadioButton.Location = New System.Drawing.Point(9, 12)
        Me.ReturnsRptPDFRadioButton.Name = "ReturnsRptPDFRadioButton"
        Me.ReturnsRptPDFRadioButton.Size = New System.Drawing.Size(40, 17)
        Me.ReturnsRptPDFRadioButton.TabIndex = 0
        Me.ReturnsRptPDFRadioButton.TabStop = True
        Me.ReturnsRptPDFRadioButton.Text = "pdf"
        Me.ReturnsRptPDFRadioButton.UseVisualStyleBackColor = True
        '
        'QuickRptEmailRadioButton
        '
        Me.QuickRptEmailRadioButton.AutoSize = True
        Me.QuickRptEmailRadioButton.Location = New System.Drawing.Point(191, 18)
        Me.QuickRptEmailRadioButton.Name = "QuickRptEmailRadioButton"
        Me.QuickRptEmailRadioButton.Size = New System.Drawing.Size(50, 17)
        Me.QuickRptEmailRadioButton.TabIndex = 1
        Me.QuickRptEmailRadioButton.Text = "Email"
        Me.QuickRptEmailRadioButton.UseVisualStyleBackColor = True
        '
        'PayrollYearBindingSource1
        '
        Me.PayrollYearBindingSource1.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource1.DataSource = Me.MyDataSet
        '
        'ReturnsRptPrinterRadioButton
        '
        Me.ReturnsRptPrinterRadioButton.AutoSize = True
        Me.ReturnsRptPrinterRadioButton.Location = New System.Drawing.Point(76, 12)
        Me.ReturnsRptPrinterRadioButton.Name = "ReturnsRptPrinterRadioButton"
        Me.ReturnsRptPrinterRadioButton.Size = New System.Drawing.Size(55, 17)
        Me.ReturnsRptPrinterRadioButton.TabIndex = 1
        Me.ReturnsRptPrinterRadioButton.Text = "Printer"
        Me.ReturnsRptPrinterRadioButton.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.ReturnsRptPDFRadioButton)
        Me.GroupBox5.Controls.Add(Me.ReturnsRptPrinterRadioButton)
        Me.GroupBox5.Location = New System.Drawing.Point(96, 79)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(145, 33)
        Me.GroupBox5.TabIndex = 2
        Me.GroupBox5.TabStop = False
        '
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'GroupBox6
        '
        Me.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox6.Controls.Add(Me.MonthComboBox)
        Me.GroupBox6.Controls.Add(Me.Label17)
        Me.GroupBox6.Controls.Add(Me.YearComboBox)
        Me.GroupBox6.Controls.Add(Me.Label18)
        Me.GroupBox6.Location = New System.Drawing.Point(182, 5)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(425, 44)
        Me.GroupBox6.TabIndex = 0
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Period"
        '
        'MonthComboBox
        '
        Me.MonthComboBox.DataSource = Me.PayrollMonthBindingSource
        Me.MonthComboBox.DisplayMember = "MonthFull"
        Me.MonthComboBox.FormattingEnabled = True
        Me.MonthComboBox.Location = New System.Drawing.Point(239, 17)
        Me.MonthComboBox.Name = "MonthComboBox"
        Me.MonthComboBox.Size = New System.Drawing.Size(166, 21)
        Me.MonthComboBox.TabIndex = 1
        Me.MonthComboBox.ValueMember = "MonthID"
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(10, 20)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(32, 13)
        Me.Label17.TabIndex = 40
        Me.Label17.Text = "Year:"
        '
        'YearComboBox
        '
        Me.YearComboBox.DataSource = Me.PayrollYearBindingSource
        Me.YearComboBox.DisplayMember = "PayrollYear"
        Me.YearComboBox.FormattingEnabled = True
        Me.YearComboBox.Location = New System.Drawing.Point(58, 17)
        Me.YearComboBox.Name = "YearComboBox"
        Me.YearComboBox.Size = New System.Drawing.Size(112, 21)
        Me.YearComboBox.TabIndex = 0
        Me.YearComboBox.ValueMember = "YearID"
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(188, 20)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(37, 13)
        Me.Label18.TabIndex = 41
        Me.Label18.Text = "Month"
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.GroupBox6)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GroupBox1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GroupBox3)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GroupBox2)
        Me.SplitContainer1.Panel2Collapsed = True
        Me.SplitContainer1.Size = New System.Drawing.Size(768, 462)
        Me.SplitContainer1.SplitterDistance = 105
        Me.SplitContainer1.TabIndex = 5
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox1.Controls.Add(Me.ReportComboBox)
        Me.GroupBox1.Controls.Add(Me.Label21)
        Me.GroupBox1.Controls.Add(Me.FormatComboBox)
        Me.GroupBox1.Controls.Add(Me.PrintRptButton)
        Me.GroupBox1.Controls.Add(Me.ViewButton)
        Me.GroupBox1.Controls.Add(Me.Label20)
        Me.GroupBox1.Controls.Add(Me.ExportButton)
        Me.GroupBox1.Controls.Add(Me.EmployeeComboBox)
        Me.GroupBox1.Controls.Add(Me.Label19)
        Me.GroupBox1.Location = New System.Drawing.Point(182, 53)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(425, 182)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Select Report Type"
        '
        'ReportComboBox
        '
        Me.ReportComboBox.FormattingEnabled = True
        Me.ReportComboBox.Items.AddRange(New Object() {"- Select Report -", "Payslip", "Monthly Statutory", "Annual Statutory", "Monthly Tax (P11)", "P9A1A", "P9A2A", "P9AHOSP", "P9B", "P10", "P10A", "P10B", "P10C", "Education Insurance", "Fees Paid", "Furniture", "HELB", "Home Owner Occupier", "HOSPlan", "Life Insurance", "Medical Insurance", "NHIF", "NSSF", "PAYE", "Pension Paid", "Rent Paid", "SACCO"})
        Me.ReportComboBox.Location = New System.Drawing.Point(123, 17)
        Me.ReportComboBox.Name = "ReportComboBox"
        Me.ReportComboBox.Size = New System.Drawing.Size(282, 21)
        Me.ReportComboBox.TabIndex = 0
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(9, 129)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(105, 13)
        Me.Label21.TabIndex = 48
        Me.Label21.Text = "Select Export format:"
        '
        'FormatComboBox
        '
        Me.FormatComboBox.FormattingEnabled = True
        Me.FormatComboBox.Items.AddRange(New Object() {"- Select format - ", "Ms Excel", "Adobe pdf", "Ms Word", "HTML"})
        Me.FormatComboBox.Location = New System.Drawing.Point(123, 126)
        Me.FormatComboBox.Name = "FormatComboBox"
        Me.FormatComboBox.Size = New System.Drawing.Size(282, 21)
        Me.FormatComboBox.TabIndex = 4
        '
        'PrintRptButton
        '
        Me.PrintRptButton.Location = New System.Drawing.Point(315, 98)
        Me.PrintRptButton.Name = "PrintRptButton"
        Me.PrintRptButton.Size = New System.Drawing.Size(90, 23)
        Me.PrintRptButton.TabIndex = 3
        Me.PrintRptButton.Text = "Print"
        Me.PrintRptButton.UseVisualStyleBackColor = True
        '
        'ViewButton
        '
        Me.ViewButton.Location = New System.Drawing.Point(315, 72)
        Me.ViewButton.Name = "ViewButton"
        Me.ViewButton.Size = New System.Drawing.Size(90, 23)
        Me.ViewButton.TabIndex = 2
        Me.ViewButton.Text = "Preview"
        Me.ViewButton.UseVisualStyleBackColor = True
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(6, 20)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(75, 13)
        Me.Label20.TabIndex = 44
        Me.Label20.Text = "Select Report:"
        '
        'ExportButton
        '
        Me.ExportButton.Location = New System.Drawing.Point(315, 150)
        Me.ExportButton.Name = "ExportButton"
        Me.ExportButton.Size = New System.Drawing.Size(90, 23)
        Me.ExportButton.TabIndex = 5
        Me.ExportButton.Text = "OK"
        Me.ExportButton.UseVisualStyleBackColor = True
        '
        'EmployeeComboBox
        '
        Me.EmployeeComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeComboBox.DisplayMember = "Surname"
        Me.EmployeeComboBox.FormattingEnabled = True
        Me.EmployeeComboBox.Location = New System.Drawing.Point(123, 44)
        Me.EmployeeComboBox.Name = "EmployeeComboBox"
        Me.EmployeeComboBox.Size = New System.Drawing.Size(282, 21)
        Me.EmployeeComboBox.TabIndex = 1
        Me.EmployeeComboBox.ValueMember = "EmployeeID"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(10, 47)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(56, 13)
        Me.Label19.TabIndex = 42
        Me.Label19.Text = "Employee:"
        '
        'GroupBox3
        '
        Me.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox3.Controls.Add(Me.GroupBox5)
        Me.GroupBox3.Controls.Add(Me.GroupBox4)
        Me.GroupBox3.Controls.Add(Me.NoteTextBox)
        Me.GroupBox3.Controls.Add(Me.ReturnsRptOKButton)
        Me.GroupBox3.Controls.Add(Me.ReturnsRptSelectComboBox)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Location = New System.Drawing.Point(182, 287)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(425, 165)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Returns"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(10, 60)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(72, 13)
        Me.Label7.TabIndex = 58
        Me.Label7.Text = "Lock Payslips"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupBox2.Controls.Add(Me.QuickRptOKButton)
        Me.GroupBox2.Controls.Add(Me.QuickRptPDFRadioButton)
        Me.GroupBox2.Controls.Add(Me.QuickRptPrintRadioButton)
        Me.GroupBox2.Controls.Add(Me.QuickRptEmailRadioButton)
        Me.GroupBox2.Location = New System.Drawing.Point(182, 237)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(425, 47)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Quick Payslips:"
        '
        'QuickRptOKButton
        '
        Me.QuickRptOKButton.Location = New System.Drawing.Point(344, 15)
        Me.QuickRptOKButton.Name = "QuickRptOKButton"
        Me.QuickRptOKButton.Size = New System.Drawing.Size(61, 23)
        Me.QuickRptOKButton.TabIndex = 3
        Me.QuickRptOKButton.Text = "OK"
        Me.QuickRptOKButton.UseVisualStyleBackColor = True
        '
        'QuickRptPDFRadioButton
        '
        Me.QuickRptPDFRadioButton.AutoSize = True
        Me.QuickRptPDFRadioButton.Checked = True
        Me.QuickRptPDFRadioButton.Location = New System.Drawing.Point(97, 18)
        Me.QuickRptPDFRadioButton.Name = "QuickRptPDFRadioButton"
        Me.QuickRptPDFRadioButton.Size = New System.Drawing.Size(73, 17)
        Me.QuickRptPDFRadioButton.TabIndex = 0
        Me.QuickRptPDFRadioButton.TabStop = True
        Me.QuickRptPDFRadioButton.Text = "Export pdf"
        Me.QuickRptPDFRadioButton.UseVisualStyleBackColor = True
        '
        'QuickRptPrintRadioButton
        '
        Me.QuickRptPrintRadioButton.AutoSize = True
        Me.QuickRptPrintRadioButton.Location = New System.Drawing.Point(264, 18)
        Me.QuickRptPrintRadioButton.Name = "QuickRptPrintRadioButton"
        Me.QuickRptPrintRadioButton.Size = New System.Drawing.Size(46, 17)
        Me.QuickRptPrintRadioButton.TabIndex = 2
        Me.QuickRptPrintRadioButton.Text = "Print"
        Me.QuickRptPrintRadioButton.UseVisualStyleBackColor = True
        '
        'UsersBindingSource
        '
        Me.UsersBindingSource.DataMember = "Users"
        Me.UsersBindingSource.DataSource = Me.MyDataSet
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'RemindRetireBindingSource
        '
        Me.RemindRetireBindingSource.DataMember = "RemindRetire"
        Me.RemindRetireBindingSource.DataSource = Me.MyDataSet
        '
        'ProviderBindingSource
        '
        Me.ProviderBindingSource.DataMember = "Provider"
        Me.ProviderBindingSource.DataSource = Me.MyDataSet
        '
        'ProjectBindingSource
        '
        Me.ProjectBindingSource.DataMember = "Project"
        Me.ProjectBindingSource.DataSource = Me.MyDataSet
        '
        'PayslipItemsBindingSource
        '
        Me.PayslipItemsBindingSource.DataMember = "PayslipItems"
        Me.PayslipItemsBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollReturnsBindingSource
        '
        Me.PayrollReturnsBindingSource.DataMember = "PayrollReturns"
        Me.PayrollReturnsBindingSource.DataSource = Me.MyDataSet
        '
        'NHIFNewCatBindingSource
        '
        Me.NHIFNewCatBindingSource.DataMember = "NHIFNewCat"
        Me.NHIFNewCatBindingSource.DataSource = Me.MyDataSet
        '
        'NHIFCatBindingSource
        '
        Me.NHIFCatBindingSource.DataMember = "NHIFCat"
        Me.NHIFCatBindingSource.DataSource = Me.MyDataSet
        '
        'NextOfKinBindingSource
        '
        Me.NextOfKinBindingSource.DataMember = "NextOfKin"
        Me.NextOfKinBindingSource.DataSource = Me.MyDataSet
        '
        'FYEndBindingSource
        '
        Me.FYEndBindingSource.DataMember = "FYEnd"
        Me.FYEndBindingSource.DataSource = Me.MyDataSet
        '
        'FrequencyBindingSource
        '
        Me.FrequencyBindingSource.DataMember = "Frequency"
        Me.FrequencyBindingSource.DataSource = Me.MyDataSet
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'PayrollReturnsTableAdapter
        '
        Me.PayrollReturnsTableAdapter.ClearBeforeFill = True
        '
        'PayslipItemsTableAdapter
        '
        Me.PayslipItemsTableAdapter.ClearBeforeFill = True
        '
        'AnnDetailsBindingSource
        '
        Me.AnnDetailsBindingSource.DataMember = "AnnDetails"
        Me.AnnDetailsBindingSource.DataSource = Me.MyDataSet
        '
        'AnnDetailsTableAdapter
        '
        Me.AnnDetailsTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.AnnDetailsTableAdapter = Me.AnnDetailsTableAdapter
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
        Me.TableAdapterManager.CompanyInfoTableAdapter = Me.CompanyInfoTableAdapter
        Me.TableAdapterManager.ConstantTableAdapter = Me.ConstantTableAdapter
        Me.TableAdapterManager.CountryTableAdapter = Me.CountryTableAdapter
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Me.DepartmentTableAdapter
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailTableAdapter = Nothing
        Me.TableAdapterManager.EmpAllowancesTableAdapter = Me.EmpAllowancesTableAdapter
        Me.TableAdapterManager.EmpAllowTypeTableAdapter = Me.EmpAllowTypeTableAdapter
        Me.TableAdapterManager.EmpCarTableAdapter = Me.EmpCarTableAdapter
        Me.TableAdapterManager.EmpCategoryTableAdapter = Me.EmpCategoryTableAdapter
        Me.TableAdapterManager.EmpDeductionsTableAdapter = Me.EmpDeductionsTableAdapter
        Me.TableAdapterManager.EmpDependantTableAdapter = Me.EmpDependantTableAdapter
        Me.TableAdapterManager.EmpEducInsureTableAdapter = Me.EmpEducInsureTableAdapter
        Me.TableAdapterManager.EmpFeesTableAdapter = Me.EmpFeesTableAdapter
        Me.TableAdapterManager.EmpFurnitureTableAdapter = Me.EmpFurnitureTableAdapter
        Me.TableAdapterManager.EmpHELBTableAdapter = Me.EmpHELBTableAdapter
        Me.TableAdapterManager.EmpHOSPTableAdapter = Me.EmpHOSPTableAdapter
        Me.TableAdapterManager.EmpHousingTableAdapter = Me.EmpHousingTableAdapter
        Me.TableAdapterManager.EmpIntRateTableAdapter = Me.EmpIntRateTableAdapter
        Me.TableAdapterManager.EmpLeaveDaysTableAdapter = Me.EmpLeaveDaysTableAdapter
        Me.TableAdapterManager.EmpLeaveTableAdapter = Me.EmpLeaveTableAdapter
        Me.TableAdapterManager.EmpLifeInsureTableAdapter = Me.EmpLifeInsureTableAdapter
        Me.TableAdapterManager.EmpLoanTableAdapter = Me.EmpLoanTableAdapter
        Me.TableAdapterManager.EmployeeBankTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeProjectTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeTableAdapter = Me.EmployeeTableAdapter
        Me.TableAdapterManager.EmpLumpsumDetailTableAdapter = Me.EmpLumpsumDetailTableAdapter
        Me.TableAdapterManager.EmpLumpsumTableAdapter = Me.EmpLumpsumTableAdapter
        Me.TableAdapterManager.EmpMedicalTableAdapter = Me.EmpMedicalTableAdapter
        Me.TableAdapterManager.EmpOwnerOccupiedTableAdapter = Me.EmpOwnerOccupiedTableAdapter
        Me.TableAdapterManager.EmpPayeeTableAdapter = Me.EmpPayeeTableAdapter
        Me.TableAdapterManager.EmpPensionTableAdapter = Me.EmpPensionTableAdapter
        Me.TableAdapterManager.EmpSACCOTableAdapter = Me.EmpSACCOTableAdapter
        Me.TableAdapterManager.EmpSalaryTableAdapter = Me.EmpSalaryTableAdapter
        Me.TableAdapterManager.EmpScaleTableAdapter = Me.EmpScaleTableAdapter
        Me.TableAdapterManager.EmpTerminateTableAdapter = Nothing
        Me.TableAdapterManager.EmpTimeSheetTableAdapter = Me.EmpTimeSheetTableAdapter
        Me.TableAdapterManager.FrequencyTableAdapter = Me.FrequencyTableAdapter
        Me.TableAdapterManager.FYEndTableAdapter = Me.FYEndTableAdapter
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
        Me.TableAdapterManager.NextOfKinTableAdapter = Me.NextOfKinTableAdapter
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
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Me.PayrollReturnsTableAdapter
        Me.TableAdapterManager.PayrollYearTableAdapter = Me.PayrollYearTableAdapter
        Me.TableAdapterManager.PayslipItemsTableAdapter = Me.PayslipItemsTableAdapter
        Me.TableAdapterManager.PaySlipTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Me.ProjectTableAdapter
        Me.TableAdapterManager.ProviderTableAdapter = Me.ProviderTableAdapter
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
        Me.TableAdapterManager.UsersTableAdapter = Me.UsersTableAdapter
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'AnniversaryTableAdapter
        '
        Me.AnniversaryTableAdapter.ClearBeforeFill = True
        '
        'ConstantTableAdapter
        '
        Me.ConstantTableAdapter.ClearBeforeFill = True
        '
        'CountryTableAdapter
        '
        Me.CountryTableAdapter.ClearBeforeFill = True
        '
        'DepartmentTableAdapter
        '
        Me.DepartmentTableAdapter.ClearBeforeFill = True
        '
        'EmpAllowancesTableAdapter
        '
        Me.EmpAllowancesTableAdapter.ClearBeforeFill = True
        '
        'EmpAllowTypeTableAdapter
        '
        Me.EmpAllowTypeTableAdapter.ClearBeforeFill = True
        '
        'EmpCarTableAdapter
        '
        Me.EmpCarTableAdapter.ClearBeforeFill = True
        '
        'EmpCategoryTableAdapter
        '
        Me.EmpCategoryTableAdapter.ClearBeforeFill = True
        '
        'EmpDeductionsTableAdapter
        '
        Me.EmpDeductionsTableAdapter.ClearBeforeFill = True
        '
        'EmpDependantTableAdapter
        '
        Me.EmpDependantTableAdapter.ClearBeforeFill = True
        '
        'EmpEducInsureTableAdapter
        '
        Me.EmpEducInsureTableAdapter.ClearBeforeFill = True
        '
        'EmpFeesTableAdapter
        '
        Me.EmpFeesTableAdapter.ClearBeforeFill = True
        '
        'EmpFurnitureTableAdapter
        '
        Me.EmpFurnitureTableAdapter.ClearBeforeFill = True
        '
        'EmpHELBTableAdapter
        '
        Me.EmpHELBTableAdapter.ClearBeforeFill = True
        '
        'EmpHOSPTableAdapter
        '
        Me.EmpHOSPTableAdapter.ClearBeforeFill = True
        '
        'EmpHousingTableAdapter
        '
        Me.EmpHousingTableAdapter.ClearBeforeFill = True
        '
        'EmpIntRateTableAdapter
        '
        Me.EmpIntRateTableAdapter.ClearBeforeFill = True
        '
        'EmpLeaveDaysTableAdapter
        '
        Me.EmpLeaveDaysTableAdapter.ClearBeforeFill = True
        '
        'EmpLeaveTableAdapter
        '
        Me.EmpLeaveTableAdapter.ClearBeforeFill = True
        '
        'EmpLifeInsureTableAdapter
        '
        Me.EmpLifeInsureTableAdapter.ClearBeforeFill = True
        '
        'EmpLoanTableAdapter
        '
        Me.EmpLoanTableAdapter.ClearBeforeFill = True
        '
        'EmpLumpsumDetailTableAdapter
        '
        Me.EmpLumpsumDetailTableAdapter.ClearBeforeFill = True
        '
        'EmpLumpsumTableAdapter
        '
        Me.EmpLumpsumTableAdapter.ClearBeforeFill = True
        '
        'EmpMedicalTableAdapter
        '
        Me.EmpMedicalTableAdapter.ClearBeforeFill = True
        '
        'EmpOwnerOccupiedTableAdapter
        '
        Me.EmpOwnerOccupiedTableAdapter.ClearBeforeFill = True
        '
        'EmpPayeeTableAdapter
        '
        Me.EmpPayeeTableAdapter.ClearBeforeFill = True
        '
        'EmpPensionTableAdapter
        '
        Me.EmpPensionTableAdapter.ClearBeforeFill = True
        '
        'EmpSACCOTableAdapter
        '
        Me.EmpSACCOTableAdapter.ClearBeforeFill = True
        '
        'EmpSalaryTableAdapter
        '
        Me.EmpSalaryTableAdapter.ClearBeforeFill = True
        '
        'EmpScaleTableAdapter
        '
        Me.EmpScaleTableAdapter.ClearBeforeFill = True
        '
        'EmpTimeSheetTableAdapter
        '
        Me.EmpTimeSheetTableAdapter.ClearBeforeFill = True
        '
        'FrequencyTableAdapter
        '
        Me.FrequencyTableAdapter.ClearBeforeFill = True
        '
        'FYEndTableAdapter
        '
        Me.FYEndTableAdapter.ClearBeforeFill = True
        '
        'NextOfKinTableAdapter
        '
        Me.NextOfKinTableAdapter.ClearBeforeFill = True
        '
        'NHIFCatTableAdapter
        '
        Me.NHIFCatTableAdapter.ClearBeforeFill = True
        '
        'NHIFNewCatTableAdapter
        '
        Me.NHIFNewCatTableAdapter.ClearBeforeFill = True
        '
        'ProjectTableAdapter
        '
        Me.ProjectTableAdapter.ClearBeforeFill = True
        '
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
        '
        'RemindRetireTableAdapter
        '
        Me.RemindRetireTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'UsersTableAdapter
        '
        Me.UsersTableAdapter.ClearBeforeFill = True
        '
        'AnniversaryBindingSource
        '
        Me.AnniversaryBindingSource.DataMember = "Anniversary"
        Me.AnniversaryBindingSource.DataSource = Me.MyDataSet
        '
        'ConstantBindingSource
        '
        Me.ConstantBindingSource.DataMember = "Constant"
        Me.ConstantBindingSource.DataSource = Me.MyDataSet
        '
        'CountryBindingSource
        '
        Me.CountryBindingSource.DataMember = "Country"
        Me.CountryBindingSource.DataSource = Me.MyDataSet
        '
        'DepartmentBindingSource
        '
        Me.DepartmentBindingSource.DataMember = "Department"
        Me.DepartmentBindingSource.DataSource = Me.MyDataSet
        '
        'EmpAllowancesBindingSource
        '
        Me.EmpAllowancesBindingSource.DataMember = "EmpAllowances"
        Me.EmpAllowancesBindingSource.DataSource = Me.MyDataSet
        '
        'EmpAllowTypeBindingSource
        '
        Me.EmpAllowTypeBindingSource.DataMember = "EmpAllowType"
        Me.EmpAllowTypeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpCarBindingSource
        '
        Me.EmpCarBindingSource.DataMember = "EmpCar"
        Me.EmpCarBindingSource.DataSource = Me.MyDataSet
        '
        'EmpCategoryBindingSource
        '
        Me.EmpCategoryBindingSource.DataMember = "EmpCategory"
        Me.EmpCategoryBindingSource.DataSource = Me.MyDataSet
        '
        'EmpDeductionsBindingSource
        '
        Me.EmpDeductionsBindingSource.DataMember = "EmpDeductions"
        Me.EmpDeductionsBindingSource.DataSource = Me.MyDataSet
        '
        'EmpDependantBindingSource
        '
        Me.EmpDependantBindingSource.DataMember = "EmpDependant"
        Me.EmpDependantBindingSource.DataSource = Me.MyDataSet
        '
        'EmpEducInsureBindingSource
        '
        Me.EmpEducInsureBindingSource.DataMember = "EmpEducInsure"
        Me.EmpEducInsureBindingSource.DataSource = Me.MyDataSet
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
        'EmpHELBBindingSource
        '
        Me.EmpHELBBindingSource.DataMember = "EmpHELB"
        Me.EmpHELBBindingSource.DataSource = Me.MyDataSet
        '
        'EmpHOSPBindingSource
        '
        Me.EmpHOSPBindingSource.DataMember = "EmpHOSP"
        Me.EmpHOSPBindingSource.DataSource = Me.MyDataSet
        '
        'EmpHousingBindingSource
        '
        Me.EmpHousingBindingSource.DataMember = "EmpHousing"
        Me.EmpHousingBindingSource.DataSource = Me.MyDataSet
        '
        'EmpIntRateBindingSource
        '
        Me.EmpIntRateBindingSource.DataMember = "EmpIntRate"
        Me.EmpIntRateBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLeaveBindingSource
        '
        Me.EmpLeaveBindingSource.DataMember = "EmpLeave"
        Me.EmpLeaveBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLeaveDaysBindingSource
        '
        Me.EmpLeaveDaysBindingSource.DataMember = "EmpLeaveDays"
        Me.EmpLeaveDaysBindingSource.DataSource = Me.MyDataSet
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
        'EmpLumpsumBindingSource
        '
        Me.EmpLumpsumBindingSource.DataMember = "EmpLumpsum"
        Me.EmpLumpsumBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLumpsumDetailBindingSource
        '
        Me.EmpLumpsumDetailBindingSource.DataMember = "EmpLumpsumDetail"
        Me.EmpLumpsumDetailBindingSource.DataSource = Me.MyDataSet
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
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "EmpPayee"
        Me.EmpPayeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPensionBindingSource
        '
        Me.EmpPensionBindingSource.DataMember = "EmpPension"
        Me.EmpPensionBindingSource.DataSource = Me.MyDataSet
        '
        'EmpSACCOBindingSource
        '
        Me.EmpSACCOBindingSource.DataMember = "EmpSACCO"
        Me.EmpSACCOBindingSource.DataSource = Me.MyDataSet
        '
        'EmpSalaryBindingSource
        '
        Me.EmpSalaryBindingSource.DataMember = "EmpSalary"
        Me.EmpSalaryBindingSource.DataSource = Me.MyDataSet
        '
        'EmpScaleBindingSource
        '
        Me.EmpScaleBindingSource.DataMember = "EmpScale"
        Me.EmpScaleBindingSource.DataSource = Me.MyDataSet
        '
        'EmpTimeSheetBindingSource
        '
        Me.EmpTimeSheetBindingSource.DataMember = "EmpTimeSheet"
        Me.EmpTimeSheetBindingSource.DataSource = Me.MyDataSet
        '
        'ReportForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(768, 462)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ReportForm"
        Me.Text = "ReportForm"
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.PayrollMonthBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RemindRetireBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollReturnsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NHIFNewCatBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NHIFCatBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NextOfKinBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FYEndBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FrequencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ConstantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CountryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpAllowancesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpAllowTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpCarBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpCategoryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpDeductionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpFeesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpFurnitureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHELBBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHOSPBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHousingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpIntRateBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLeaveBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLeaveDaysBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLifeInsureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLumpsumBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLumpsumDetailBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpMedicalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpOwnerOccupiedBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpSACCOBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpSalaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpScaleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpTimeSheetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ReturnsRptYesRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ReturnsRptNoRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents NoteTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReturnsRptOKButton As System.Windows.Forms.Button
    Friend WithEvents ReturnsRptSelectComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PayrollMonthBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents ReturnsRptPDFRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents QuickRptEmailRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PayrollYearBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents ReturnsRptPrinterRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents MonthComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents YearComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ReportComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents FormatComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PrintRptButton As System.Windows.Forms.Button
    Friend WithEvents ViewButton As System.Windows.Forms.Button
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents ExportButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents QuickRptOKButton As System.Windows.Forms.Button
    Friend WithEvents QuickRptPDFRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents QuickRptPrintRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PayrollReturnsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PayslipItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents PayrollReturnsTableAdapter As MainDataSetTableAdapters.PayrollReturnsTableAdapter
    Friend WithEvents PayslipItemsTableAdapter As MainDataSetTableAdapters.PayslipItemsTableAdapter
    Friend WithEvents AnnDetailsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AnnDetailsTableAdapter As MainDataSetTableAdapters.AnnDetailsTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents AnniversaryTableAdapter As MainDataSetTableAdapters.AnniversaryTableAdapter
    Friend WithEvents AnniversaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ConstantTableAdapter As MainDataSetTableAdapters.ConstantTableAdapter
    Friend WithEvents ConstantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CountryTableAdapter As MainDataSetTableAdapters.CountryTableAdapter
    Friend WithEvents CountryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpAllowancesTableAdapter As MainDataSetTableAdapters.EmpAllowancesTableAdapter
    Friend WithEvents EmpAllowancesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpAllowTypeTableAdapter As MainDataSetTableAdapters.EmpAllowTypeTableAdapter
    Friend WithEvents EmpAllowTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpCarTableAdapter As MainDataSetTableAdapters.EmpCarTableAdapter
    Friend WithEvents EmpCarBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpCategoryTableAdapter As MainDataSetTableAdapters.EmpCategoryTableAdapter
    Friend WithEvents EmpCategoryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpDeductionsTableAdapter As MainDataSetTableAdapters.EmpDeductionsTableAdapter
    Friend WithEvents EmpDeductionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpDependantTableAdapter As MainDataSetTableAdapters.EmpDependantTableAdapter
    Friend WithEvents EmpDependantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpEducInsureTableAdapter As MainDataSetTableAdapters.EmpEducInsureTableAdapter
    Friend WithEvents EmpEducInsureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpFeesTableAdapter As MainDataSetTableAdapters.EmpFeesTableAdapter
    Friend WithEvents EmpFeesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpFurnitureTableAdapter As MainDataSetTableAdapters.EmpFurnitureTableAdapter
    Friend WithEvents EmpFurnitureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpHELBTableAdapter As MainDataSetTableAdapters.EmpHELBTableAdapter
    Friend WithEvents EmpHELBBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpHOSPTableAdapter As MainDataSetTableAdapters.EmpHOSPTableAdapter
    Friend WithEvents EmpHOSPBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpHousingTableAdapter As MainDataSetTableAdapters.EmpHousingTableAdapter
    Friend WithEvents EmpHousingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpIntRateTableAdapter As MainDataSetTableAdapters.EmpIntRateTableAdapter
    Friend WithEvents EmpIntRateBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLeaveTableAdapter As MainDataSetTableAdapters.EmpLeaveTableAdapter
    Friend WithEvents EmpLeaveBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLeaveDaysTableAdapter As MainDataSetTableAdapters.EmpLeaveDaysTableAdapter
    Friend WithEvents EmpLeaveDaysBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLifeInsureTableAdapter As MainDataSetTableAdapters.EmpLifeInsureTableAdapter
    Friend WithEvents EmpLifeInsureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLoanTableAdapter As MainDataSetTableAdapters.EmpLoanTableAdapter
    Friend WithEvents EmpLoanBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLumpsumTableAdapter As MainDataSetTableAdapters.EmpLumpsumTableAdapter
    Friend WithEvents EmpLumpsumBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLumpsumDetailTableAdapter As MainDataSetTableAdapters.EmpLumpsumDetailTableAdapter
    Friend WithEvents EmpLumpsumDetailBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpMedicalTableAdapter As MainDataSetTableAdapters.EmpMedicalTableAdapter
    Friend WithEvents EmpMedicalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpOwnerOccupiedTableAdapter As MainDataSetTableAdapters.EmpOwnerOccupiedTableAdapter
    Friend WithEvents EmpOwnerOccupiedBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPensionTableAdapter As MainDataSetTableAdapters.EmpPensionTableAdapter
    Friend WithEvents EmpPensionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpSACCOTableAdapter As MainDataSetTableAdapters.EmpSACCOTableAdapter
    Friend WithEvents EmpSACCOBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpSalaryTableAdapter As MainDataSetTableAdapters.EmpSalaryTableAdapter
    Friend WithEvents EmpSalaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpScaleTableAdapter As MainDataSetTableAdapters.EmpScaleTableAdapter
    Friend WithEvents EmpScaleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpTimeSheetTableAdapter As MainDataSetTableAdapters.EmpTimeSheetTableAdapter
    Friend WithEvents EmpTimeSheetBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FrequencyTableAdapter As MainDataSetTableAdapters.FrequencyTableAdapter
    Friend WithEvents FrequencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FYEndTableAdapter As MainDataSetTableAdapters.FYEndTableAdapter
    Friend WithEvents FYEndBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents NextOfKinTableAdapter As MainDataSetTableAdapters.NextOfKinTableAdapter
    Friend WithEvents NextOfKinBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents NHIFCatTableAdapter As MainDataSetTableAdapters.NHIFCatTableAdapter
    Friend WithEvents NHIFCatBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents NHIFNewCatTableAdapter As MainDataSetTableAdapters.NHIFNewCatTableAdapter
    Friend WithEvents NHIFNewCatBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectTableAdapter As MainDataSetTableAdapters.ProjectTableAdapter
    Friend WithEvents ProjectBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents ProviderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RemindRetireTableAdapter As MainDataSetTableAdapters.RemindRetireTableAdapter
    Friend WithEvents RemindRetireBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsersTableAdapter As MainDataSetTableAdapters.UsersTableAdapter
    Friend WithEvents UsersBindingSource As System.Windows.Forms.BindingSource
End Class
