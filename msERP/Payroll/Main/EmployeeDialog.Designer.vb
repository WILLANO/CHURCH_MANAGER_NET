<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmployeeDialog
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
        Dim ResidenceLabel As System.Windows.Forms.Label
        Dim DateOfBirthLabel As System.Windows.Forms.Label
        Dim NextEmailLabel As System.Windows.Forms.Label
        Dim NextPhoneLabel As System.Windows.Forms.Label
        Dim NextofKinLabel As System.Windows.Forms.Label
        Dim DeptIDLabel As System.Windows.Forms.Label
        Dim DateEndingLabel As System.Windows.Forms.Label
        Dim DateEmployedLabel As System.Windows.Forms.Label
        Dim BankLabel As System.Windows.Forms.Label
        Dim IDNoLabel As System.Windows.Forms.Label
        Dim MiddleNameLabel As System.Windows.Forms.Label
        Dim FirstNameLabel As System.Windows.Forms.Label
        Dim BankAcNoLabel As System.Windows.Forms.Label
        Dim SurnameLabel As System.Windows.Forms.Label
        Dim TitleIDLabel As System.Windows.Forms.Label
        Dim PINNoLabel As System.Windows.Forms.Label
        Dim TelLabel As System.Windows.Forms.Label
        Dim EmailLabel As System.Windows.Forms.Label
        Dim MobileLabel As System.Windows.Forms.Label
        Dim ExtensionLabel As System.Windows.Forms.Label
        Dim AgriculturalLabel As System.Windows.Forms.Label
        Dim OtherEmploymentLabel As System.Windows.Forms.Label
        Dim OtherDirectorLabel As System.Windows.Forms.Label
        Dim FullTimeDirectorLabel As System.Windows.Forms.Label
        Dim SACCOLabel As System.Windows.Forms.Label
        Dim LoanLabel As System.Windows.Forms.Label
        Dim EducInsureLabel As System.Windows.Forms.Label
        Dim LifeInsureLabel As System.Windows.Forms.Label
        Dim WaterLabel As System.Windows.Forms.Label
        Dim ElectricityLabel As System.Windows.Forms.Label
        Dim TelephoneLabel As System.Windows.Forms.Label
        Dim GardenerLabel As System.Windows.Forms.Label
        Dim PensionLabel As System.Windows.Forms.Label
        Dim MedicalLabel As System.Windows.Forms.Label
        Dim SchoolFeesLabel As System.Windows.Forms.Label
        Dim FurnitureLabel As System.Windows.Forms.Label
        Dim HousingLabel As System.Windows.Forms.Label
        Dim HousehelpLabel As System.Windows.Forms.Label
        Dim WatchmanLabel As System.Windows.Forms.Label
        Dim CarLabel As System.Windows.Forms.Label
        Dim HELBBeneficiaryLabel As System.Windows.Forms.Label
        Dim NHIFNoLabel As System.Windows.Forms.Label
        Dim NSSFNoLabel As System.Windows.Forms.Label
        Dim OwnerOccupierLabel As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim EmpNoLabel As System.Windows.Forms.Label
        Dim EmpStatusIDLabel As System.Windows.Forms.Label
        Dim PayGrdIDLabel As System.Windows.Forms.Label
        Dim BranchIDLabel As System.Windows.Forms.Label
        Dim EmpCodeLabel As System.Windows.Forms.Label
        Dim DesigIDLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmployeeDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DependantLoadBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.EmpHousingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpCarBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpFeesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpFurnitureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpSACCOBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLifeInsureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpEducInsureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLoanBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPensionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpDependantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.DepartmentTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.EmpDependantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDependantTableAdapter()
        Me.ProjectTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProjectTableAdapter()
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.EmpHousingTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpHousingTableAdapter()
        Me.EmpCarTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpCarTableAdapter()
        Me.EmpFeesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpFeesTableAdapter()
        Me.EmpFurnitureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpFurnitureTableAdapter()
        Me.EmpSACCOTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpSACCOTableAdapter()
        Me.EmpLifeInsureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLifeInsureTableAdapter()
        Me.EmpEducInsureTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpEducInsureTableAdapter()
        Me.EmpLoanTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLoanTableAdapter()
        Me.EmpPensionTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPensionTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.EmployeeTabControl = New System.Windows.Forms.TabControl()
        Me.EmployeeDetailTab = New System.Windows.Forms.TabPage()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.ResidenceTextBox = New System.Windows.Forms.TextBox()
        Me.DateOfBirthDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.NextEmailTextBox = New System.Windows.Forms.TextBox()
        Me.NextPhoneTextBox = New System.Windows.Forms.TextBox()
        Me.NextofKinTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.DesigEditBtn = New System.Windows.Forms.Button()
        Me.DesigIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpStatusIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DateEndingCheckBox = New System.Windows.Forms.CheckBox()
        Me.EmpStatusEditBtn = New System.Windows.Forms.Button()
        Me.DeptButton = New System.Windows.Forms.Button()
        Me.PayGrdEditBtn = New System.Windows.Forms.Button()
        Me.RetiredCheckBox = New System.Windows.Forms.CheckBox()
        Me.BranchEditBtn = New System.Windows.Forms.Button()
        Me.DeptIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PayGrdIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DateEndingDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.BranchIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DateEmployedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.IDNoTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDButton = New System.Windows.Forms.Button()
        Me.BankTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.MiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.BankAcNoTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.PINNoTextBox = New System.Windows.Forms.TextBox()
        Me.PayrollInfoTab = New System.Windows.Forms.TabPage()
        Me.GroupBox12 = New System.Windows.Forms.GroupBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.CheckBox2 = New System.Windows.Forms.CheckBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.EmpCodeTextBox = New System.Windows.Forms.TextBox()
        Me.EmpNoTextBox = New System.Windows.Forms.TextBox()
        Me.TelTextBox = New System.Windows.Forms.TextBox()
        Me.EmailTextBox = New System.Windows.Forms.TextBox()
        Me.MobileTextBox = New System.Windows.Forms.TextBox()
        Me.ExtensionTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.AgriculturalCheckBox = New System.Windows.Forms.CheckBox()
        Me.OtherEmploymentCheckBox = New System.Windows.Forms.CheckBox()
        Me.OtherDirectorCheckBox = New System.Windows.Forms.CheckBox()
        Me.FullTimeDirectorCheckBox = New System.Windows.Forms.CheckBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EducInsureButton = New System.Windows.Forms.Button()
        Me.HomeOwnerCheckBox = New System.Windows.Forms.CheckBox()
        Me.SaccoButton = New System.Windows.Forms.Button()
        Me.LoanButton = New System.Windows.Forms.Button()
        Me.SaccoCheckBox = New System.Windows.Forms.CheckBox()
        Me.LoanCheckBox = New System.Windows.Forms.CheckBox()
        Me.LifeInsureButton = New System.Windows.Forms.Button()
        Me.EducInsureCheckBox = New System.Windows.Forms.CheckBox()
        Me.LifeInsureCheckBox = New System.Windows.Forms.CheckBox()
        Me.WaterCheckBox = New System.Windows.Forms.CheckBox()
        Me.ElectricityCheckBox = New System.Windows.Forms.CheckBox()
        Me.MedicalButton = New System.Windows.Forms.Button()
        Me.OccupierButton = New System.Windows.Forms.Button()
        Me.GardenerCheckBox = New System.Windows.Forms.CheckBox()
        Me.TelephoneCheckBox = New System.Windows.Forms.CheckBox()
        Me.HOSPButton = New System.Windows.Forms.Button()
        Me.PensionButton = New System.Windows.Forms.Button()
        Me.CarButton = New System.Windows.Forms.Button()
        Me.FeesButton = New System.Windows.Forms.Button()
        Me.FurnitureButton = New System.Windows.Forms.Button()
        Me.HousingButton = New System.Windows.Forms.Button()
        Me.HELBButton = New System.Windows.Forms.Button()
        Me.PensionCheckBox = New System.Windows.Forms.CheckBox()
        Me.MedicalCheckBox = New System.Windows.Forms.CheckBox()
        Me.SchoolFeesCheckBox = New System.Windows.Forms.CheckBox()
        Me.FurnitureCheckBox = New System.Windows.Forms.CheckBox()
        Me.HousingCheckBox = New System.Windows.Forms.CheckBox()
        Me.HousehelpCheckBox = New System.Windows.Forms.CheckBox()
        Me.WatchmanCheckBox = New System.Windows.Forms.CheckBox()
        Me.HOSPlanLabel = New System.Windows.Forms.Label()
        Me.HOSPlanCheckBox = New System.Windows.Forms.CheckBox()
        Me.CarCheckBox = New System.Windows.Forms.CheckBox()
        Me.HELBBeneficiaryCheckBox = New System.Windows.Forms.CheckBox()
        Me.NHIFNoTextBox = New System.Windows.Forms.TextBox()
        Me.NSSFNoTextBox = New System.Windows.Forms.TextBox()
        Me.FamilyTab = New System.Windows.Forms.TabPage()
        Me.DependantButton = New System.Windows.Forms.Button()
        Me.GroupBox11 = New System.Windows.Forms.GroupBox()
        Me.Dependant4DateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Dependant4FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Dependant4PictureBox = New System.Windows.Forms.PictureBox()
        Me.GroupBox10 = New System.Windows.Forms.GroupBox()
        Me.Dependant3DateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Dependant3FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Dependant3PictureBox = New System.Windows.Forms.PictureBox()
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.Dependant2DateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Dependant2FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Dependant2PictureBox = New System.Windows.Forms.PictureBox()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.Dependant1DateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Dependant1FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Dependant1PictureBox = New System.Windows.Forms.PictureBox()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.SpouseDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.SpouseFirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.SpousePictureBox = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.DocumentsTab = New System.Windows.Forms.TabPage()
        Me.PhotosGroupBox = New System.Windows.Forms.GroupBox()
        Me.FileListBox = New System.Windows.Forms.ListBox()
        Me.FilePictureBox = New System.Windows.Forms.PictureBox()
        Me.DelFileButton = New System.Windows.Forms.Button()
        Me.PrintFileButton = New System.Windows.Forms.Button()
        Me.EmailFileButton = New System.Windows.Forms.Button()
        Me.RenameFileButton = New System.Windows.Forms.Button()
        Me.AddFileButton = New System.Windows.Forms.Button()
        Me.EnlargeButton = New System.Windows.Forms.Button()
        Me.BackPlayButton = New System.Windows.Forms.Button()
        Me.StopButton = New System.Windows.Forms.Button()
        Me.MoveButton = New System.Windows.Forms.Button()
        Me.PlayButton = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.DesignationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.MyToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.DesignationsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DesignationsTableAdapter()
        Me.PayGradesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayGradesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayGradesTableAdapter()
        Me.BranchesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BranchesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter()
        Me.EmploymentStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmploymentStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmploymentStatusTableAdapter()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.LoadTimer = New System.Windows.Forms.Timer(Me.components)
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        ResidenceLabel = New System.Windows.Forms.Label()
        DateOfBirthLabel = New System.Windows.Forms.Label()
        NextEmailLabel = New System.Windows.Forms.Label()
        NextPhoneLabel = New System.Windows.Forms.Label()
        NextofKinLabel = New System.Windows.Forms.Label()
        DeptIDLabel = New System.Windows.Forms.Label()
        DateEndingLabel = New System.Windows.Forms.Label()
        DateEmployedLabel = New System.Windows.Forms.Label()
        BankLabel = New System.Windows.Forms.Label()
        IDNoLabel = New System.Windows.Forms.Label()
        MiddleNameLabel = New System.Windows.Forms.Label()
        FirstNameLabel = New System.Windows.Forms.Label()
        BankAcNoLabel = New System.Windows.Forms.Label()
        SurnameLabel = New System.Windows.Forms.Label()
        TitleIDLabel = New System.Windows.Forms.Label()
        PINNoLabel = New System.Windows.Forms.Label()
        TelLabel = New System.Windows.Forms.Label()
        EmailLabel = New System.Windows.Forms.Label()
        MobileLabel = New System.Windows.Forms.Label()
        ExtensionLabel = New System.Windows.Forms.Label()
        AgriculturalLabel = New System.Windows.Forms.Label()
        OtherEmploymentLabel = New System.Windows.Forms.Label()
        OtherDirectorLabel = New System.Windows.Forms.Label()
        FullTimeDirectorLabel = New System.Windows.Forms.Label()
        SACCOLabel = New System.Windows.Forms.Label()
        LoanLabel = New System.Windows.Forms.Label()
        EducInsureLabel = New System.Windows.Forms.Label()
        LifeInsureLabel = New System.Windows.Forms.Label()
        WaterLabel = New System.Windows.Forms.Label()
        ElectricityLabel = New System.Windows.Forms.Label()
        TelephoneLabel = New System.Windows.Forms.Label()
        GardenerLabel = New System.Windows.Forms.Label()
        PensionLabel = New System.Windows.Forms.Label()
        MedicalLabel = New System.Windows.Forms.Label()
        SchoolFeesLabel = New System.Windows.Forms.Label()
        FurnitureLabel = New System.Windows.Forms.Label()
        HousingLabel = New System.Windows.Forms.Label()
        HousehelpLabel = New System.Windows.Forms.Label()
        WatchmanLabel = New System.Windows.Forms.Label()
        CarLabel = New System.Windows.Forms.Label()
        HELBBeneficiaryLabel = New System.Windows.Forms.Label()
        NHIFNoLabel = New System.Windows.Forms.Label()
        NSSFNoLabel = New System.Windows.Forms.Label()
        OwnerOccupierLabel = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        EmpNoLabel = New System.Windows.Forms.Label()
        EmpStatusIDLabel = New System.Windows.Forms.Label()
        PayGrdIDLabel = New System.Windows.Forms.Label()
        BranchIDLabel = New System.Windows.Forms.Label()
        EmpCodeLabel = New System.Windows.Forms.Label()
        DesigIDLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DependantLoadBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpHousingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpCarBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpFeesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpFurnitureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpSACCOBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLifeInsureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.EmployeeTabControl.SuspendLayout()
        Me.EmployeeDetailTab.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.PayrollInfoTab.SuspendLayout()
        Me.GroupBox12.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.FamilyTab.SuspendLayout()
        Me.GroupBox11.SuspendLayout()
        CType(Me.Dependant4PictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox10.SuspendLayout()
        CType(Me.Dependant3PictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox9.SuspendLayout()
        CType(Me.Dependant2PictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox8.SuspendLayout()
        CType(Me.Dependant1PictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox7.SuspendLayout()
        CType(Me.SpousePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DocumentsTab.SuspendLayout()
        Me.PhotosGroupBox.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayGradesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmploymentStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ResidenceLabel
        '
        ResidenceLabel.AutoSize = True
        ResidenceLabel.Location = New System.Drawing.Point(12, 100)
        ResidenceLabel.Name = "ResidenceLabel"
        ResidenceLabel.Size = New System.Drawing.Size(61, 13)
        ResidenceLabel.TabIndex = 105
        ResidenceLabel.Text = "Residence:"
        '
        'DateOfBirthLabel
        '
        DateOfBirthLabel.AutoSize = True
        DateOfBirthLabel.Location = New System.Drawing.Point(13, 23)
        DateOfBirthLabel.Name = "DateOfBirthLabel"
        DateOfBirthLabel.Size = New System.Drawing.Size(71, 13)
        DateOfBirthLabel.TabIndex = 102
        DateOfBirthLabel.Text = "Date Of Birth:"
        '
        'NextEmailLabel
        '
        NextEmailLabel.AutoSize = True
        NextEmailLabel.Location = New System.Drawing.Point(252, 74)
        NextEmailLabel.Name = "NextEmailLabel"
        NextEmailLabel.Size = New System.Drawing.Size(59, 13)
        NextEmailLabel.TabIndex = 3
        NextEmailLabel.Text = "Kin's email:"
        '
        'NextPhoneLabel
        '
        NextPhoneLabel.AutoSize = True
        NextPhoneLabel.Location = New System.Drawing.Point(12, 74)
        NextPhoneLabel.Name = "NextPhoneLabel"
        NextPhoneLabel.Size = New System.Drawing.Size(72, 13)
        NextPhoneLabel.TabIndex = 77
        NextPhoneLabel.Text = "Kin's tel no(s):"
        '
        'NextofKinLabel
        '
        NextofKinLabel.AutoSize = True
        NextofKinLabel.Location = New System.Drawing.Point(12, 48)
        NextofKinLabel.Name = "NextofKinLabel"
        NextofKinLabel.Size = New System.Drawing.Size(73, 13)
        NextofKinLabel.TabIndex = 76
        NextofKinLabel.Text = "Next of Kin(s):"
        '
        'DeptIDLabel
        '
        DeptIDLabel.AutoSize = True
        DeptIDLabel.Location = New System.Drawing.Point(260, 31)
        DeptIDLabel.Name = "DeptIDLabel"
        DeptIDLabel.Size = New System.Drawing.Size(65, 13)
        DeptIDLabel.TabIndex = 47
        DeptIDLabel.Text = "Department:"
        '
        'DateEndingLabel
        '
        DateEndingLabel.AutoSize = True
        DateEndingLabel.Location = New System.Drawing.Point(13, 62)
        DateEndingLabel.Name = "DateEndingLabel"
        DateEndingLabel.Size = New System.Drawing.Size(69, 13)
        DateEndingLabel.TabIndex = 49
        DateEndingLabel.Text = "Date Ending:"
        '
        'DateEmployedLabel
        '
        DateEmployedLabel.AutoSize = True
        DateEmployedLabel.Location = New System.Drawing.Point(13, 31)
        DateEmployedLabel.Name = "DateEmployedLabel"
        DateEmployedLabel.Size = New System.Drawing.Size(82, 13)
        DateEmployedLabel.TabIndex = 0
        DateEmployedLabel.Text = "Date Employed:"
        '
        'BankLabel
        '
        BankLabel.AutoSize = True
        BankLabel.Location = New System.Drawing.Point(13, 100)
        BankLabel.Name = "BankLabel"
        BankLabel.Size = New System.Drawing.Size(75, 13)
        BankLabel.TabIndex = 51
        BankLabel.Text = "Bank, Branch:"
        '
        'IDNoLabel
        '
        IDNoLabel.AutoSize = True
        IDNoLabel.Location = New System.Drawing.Point(13, 74)
        IDNoLabel.Name = "IDNoLabel"
        IDNoLabel.Size = New System.Drawing.Size(38, 13)
        IDNoLabel.TabIndex = 51
        IDNoLabel.Text = "ID No:"
        '
        'MiddleNameLabel
        '
        MiddleNameLabel.AutoSize = True
        MiddleNameLabel.Location = New System.Drawing.Point(253, 48)
        MiddleNameLabel.Name = "MiddleNameLabel"
        MiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        MiddleNameLabel.TabIndex = 50
        MiddleNameLabel.Text = "Other Names:"
        '
        'FirstNameLabel
        '
        FirstNameLabel.AutoSize = True
        FirstNameLabel.Location = New System.Drawing.Point(13, 48)
        FirstNameLabel.Name = "FirstNameLabel"
        FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        FirstNameLabel.TabIndex = 46
        FirstNameLabel.Text = "First Name:"
        '
        'BankAcNoLabel
        '
        BankAcNoLabel.AutoSize = True
        BankAcNoLabel.Location = New System.Drawing.Point(253, 100)
        BankAcNoLabel.Name = "BankAcNoLabel"
        BankAcNoLabel.Size = New System.Drawing.Size(68, 13)
        BankAcNoLabel.TabIndex = 50
        BankAcNoLabel.Text = "Bank Ac No:"
        '
        'SurnameLabel
        '
        SurnameLabel.AutoSize = True
        SurnameLabel.Location = New System.Drawing.Point(13, 22)
        SurnameLabel.Name = "SurnameLabel"
        SurnameLabel.Size = New System.Drawing.Size(52, 13)
        SurnameLabel.TabIndex = 48
        SurnameLabel.Text = "Surname:"
        '
        'TitleIDLabel
        '
        TitleIDLabel.AutoSize = True
        TitleIDLabel.Location = New System.Drawing.Point(253, 22)
        TitleIDLabel.Name = "TitleIDLabel"
        TitleIDLabel.Size = New System.Drawing.Size(33, 13)
        TitleIDLabel.TabIndex = 49
        TitleIDLabel.Text = "Title :"
        '
        'PINNoLabel
        '
        PINNoLabel.AutoSize = True
        PINNoLabel.Location = New System.Drawing.Point(253, 74)
        PINNoLabel.Name = "PINNoLabel"
        PINNoLabel.Size = New System.Drawing.Size(45, 13)
        PINNoLabel.TabIndex = 46
        PINNoLabel.Text = "PIN No:"
        '
        'TelLabel
        '
        TelLabel.AutoSize = True
        TelLabel.Location = New System.Drawing.Point(260, 22)
        TelLabel.Name = "TelLabel"
        TelLabel.Size = New System.Drawing.Size(25, 13)
        TelLabel.TabIndex = 47
        TelLabel.Text = "Tel:"
        '
        'EmailLabel
        '
        EmailLabel.AutoSize = True
        EmailLabel.Location = New System.Drawing.Point(13, 24)
        EmailLabel.Name = "EmailLabel"
        EmailLabel.Size = New System.Drawing.Size(35, 13)
        EmailLabel.TabIndex = 52
        EmailLabel.Text = "Email:"
        '
        'MobileLabel
        '
        MobileLabel.AutoSize = True
        MobileLabel.Location = New System.Drawing.Point(261, 49)
        MobileLabel.Name = "MobileLabel"
        MobileLabel.Size = New System.Drawing.Size(41, 13)
        MobileLabel.TabIndex = 49
        MobileLabel.Text = "Mobile:"
        '
        'ExtensionLabel
        '
        ExtensionLabel.AutoSize = True
        ExtensionLabel.Location = New System.Drawing.Point(410, 22)
        ExtensionLabel.Name = "ExtensionLabel"
        ExtensionLabel.Size = New System.Drawing.Size(25, 13)
        ExtensionLabel.TabIndex = 50
        ExtensionLabel.Text = "Ext:"
        '
        'AgriculturalLabel
        '
        AgriculturalLabel.AutoSize = True
        AgriculturalLabel.Location = New System.Drawing.Point(7, 16)
        AgriculturalLabel.Name = "AgriculturalLabel"
        AgriculturalLabel.Size = New System.Drawing.Size(62, 13)
        AgriculturalLabel.TabIndex = 98
        AgriculturalLabel.Text = "Agricultural:"
        '
        'OtherEmploymentLabel
        '
        OtherEmploymentLabel.AutoSize = True
        OtherEmploymentLabel.Location = New System.Drawing.Point(270, 16)
        OtherEmploymentLabel.Name = "OtherEmploymentLabel"
        OtherEmploymentLabel.Size = New System.Drawing.Size(96, 13)
        OtherEmploymentLabel.TabIndex = 60
        OtherEmploymentLabel.Text = "Other Employment:"
        '
        'OtherDirectorLabel
        '
        OtherDirectorLabel.AutoSize = True
        OtherDirectorLabel.Location = New System.Drawing.Point(270, 40)
        OtherDirectorLabel.Name = "OtherDirectorLabel"
        OtherDirectorLabel.Size = New System.Drawing.Size(76, 13)
        OtherDirectorLabel.TabIndex = 70
        OtherDirectorLabel.Text = "Other Director:"
        '
        'FullTimeDirectorLabel
        '
        FullTimeDirectorLabel.AutoSize = True
        FullTimeDirectorLabel.Location = New System.Drawing.Point(6, 40)
        FullTimeDirectorLabel.Name = "FullTimeDirectorLabel"
        FullTimeDirectorLabel.Size = New System.Drawing.Size(92, 13)
        FullTimeDirectorLabel.TabIndex = 68
        FullTimeDirectorLabel.Text = "Full Time Director:"
        '
        'SACCOLabel
        '
        SACCOLabel.AutoSize = True
        SACCOLabel.Location = New System.Drawing.Point(7, 232)
        SACCOLabel.Name = "SACCOLabel"
        SACCOLabel.Size = New System.Drawing.Size(46, 13)
        SACCOLabel.TabIndex = 61
        SACCOLabel.Text = "SACCO:"
        '
        'LoanLabel
        '
        LoanLabel.AutoSize = True
        LoanLabel.Location = New System.Drawing.Point(192, 232)
        LoanLabel.Name = "LoanLabel"
        LoanLabel.Size = New System.Drawing.Size(34, 13)
        LoanLabel.TabIndex = 62
        LoanLabel.Text = "Loan:"
        '
        'EducInsureLabel
        '
        EducInsureLabel.AutoSize = True
        EducInsureLabel.Location = New System.Drawing.Point(401, 24)
        EducInsureLabel.Name = "EducInsureLabel"
        EducInsureLabel.Size = New System.Drawing.Size(35, 13)
        EducInsureLabel.TabIndex = 132
        EducInsureLabel.Text = "Educ:"
        '
        'LifeInsureLabel
        '
        LifeInsureLabel.AutoSize = True
        LifeInsureLabel.Location = New System.Drawing.Point(328, 24)
        LifeInsureLabel.Name = "LifeInsureLabel"
        LifeInsureLabel.Size = New System.Drawing.Size(27, 13)
        LifeInsureLabel.TabIndex = 131
        LifeInsureLabel.Text = "Life:"
        '
        'WaterLabel
        '
        WaterLabel.AutoSize = True
        WaterLabel.Location = New System.Drawing.Point(7, 202)
        WaterLabel.Name = "WaterLabel"
        WaterLabel.Size = New System.Drawing.Size(39, 13)
        WaterLabel.TabIndex = 130
        WaterLabel.Text = "Water:"
        '
        'ElectricityLabel
        '
        ElectricityLabel.AutoSize = True
        ElectricityLabel.Location = New System.Drawing.Point(7, 172)
        ElectricityLabel.Name = "ElectricityLabel"
        ElectricityLabel.Size = New System.Drawing.Size(55, 13)
        ElectricityLabel.TabIndex = 107
        ElectricityLabel.Text = "Electricity:"
        '
        'TelephoneLabel
        '
        TelephoneLabel.AutoSize = True
        TelephoneLabel.Location = New System.Drawing.Point(192, 172)
        TelephoneLabel.Name = "TelephoneLabel"
        TelephoneLabel.Size = New System.Drawing.Size(61, 13)
        TelephoneLabel.TabIndex = 118
        TelephoneLabel.Text = "Telephone:"
        '
        'GardenerLabel
        '
        GardenerLabel.AutoSize = True
        GardenerLabel.Location = New System.Drawing.Point(339, 202)
        GardenerLabel.Name = "GardenerLabel"
        GardenerLabel.Size = New System.Drawing.Size(54, 13)
        GardenerLabel.TabIndex = 101
        GardenerLabel.Text = "Gardener:"
        '
        'PensionLabel
        '
        PensionLabel.AutoSize = True
        PensionLabel.Location = New System.Drawing.Point(7, 112)
        PensionLabel.Name = "PensionLabel"
        PensionLabel.Size = New System.Drawing.Size(102, 13)
        PensionLabel.TabIndex = 115
        PensionLabel.Text = "Registered Pension:"
        '
        'MedicalLabel
        '
        MedicalLabel.AutoSize = True
        MedicalLabel.Location = New System.Drawing.Point(192, 142)
        MedicalLabel.Name = "MedicalLabel"
        MedicalLabel.Size = New System.Drawing.Size(47, 13)
        MedicalLabel.TabIndex = 113
        MedicalLabel.Text = "Medical:"
        '
        'SchoolFeesLabel
        '
        SchoolFeesLabel.AutoSize = True
        SchoolFeesLabel.Location = New System.Drawing.Point(339, 142)
        SchoolFeesLabel.Name = "SchoolFeesLabel"
        SchoolFeesLabel.Size = New System.Drawing.Size(69, 13)
        SchoolFeesLabel.TabIndex = 111
        SchoolFeesLabel.Text = "School Fees:"
        '
        'FurnitureLabel
        '
        FurnitureLabel.AutoSize = True
        FurnitureLabel.Location = New System.Drawing.Point(339, 112)
        FurnitureLabel.Name = "FurnitureLabel"
        FurnitureLabel.Size = New System.Drawing.Size(51, 13)
        FurnitureLabel.TabIndex = 109
        FurnitureLabel.Text = "Furniture:"
        '
        'HousingLabel
        '
        HousingLabel.AutoSize = True
        HousingLabel.Location = New System.Drawing.Point(192, 112)
        HousingLabel.Name = "HousingLabel"
        HousingLabel.Size = New System.Drawing.Size(49, 13)
        HousingLabel.TabIndex = 105
        HousingLabel.Text = "Housing:"
        '
        'HousehelpLabel
        '
        HousehelpLabel.AutoSize = True
        HousehelpLabel.Location = New System.Drawing.Point(339, 172)
        HousehelpLabel.Name = "HousehelpLabel"
        HousehelpLabel.Size = New System.Drawing.Size(61, 13)
        HousehelpLabel.TabIndex = 103
        HousehelpLabel.Text = "Househelp:"
        '
        'WatchmanLabel
        '
        WatchmanLabel.AutoSize = True
        WatchmanLabel.Location = New System.Drawing.Point(192, 202)
        WatchmanLabel.Name = "WatchmanLabel"
        WatchmanLabel.Size = New System.Drawing.Size(62, 13)
        WatchmanLabel.TabIndex = 100
        WatchmanLabel.Text = "Watchman:"
        '
        'CarLabel
        '
        CarLabel.AutoSize = True
        CarLabel.Location = New System.Drawing.Point(7, 142)
        CarLabel.Name = "CarLabel"
        CarLabel.Size = New System.Drawing.Size(73, 13)
        CarLabel.TabIndex = 38
        CarLabel.Text = "Company Car:"
        '
        'HELBBeneficiaryLabel
        '
        HELBBeneficiaryLabel.AutoSize = True
        HELBBeneficiaryLabel.Location = New System.Drawing.Point(6, 24)
        HELBBeneficiaryLabel.Name = "HELBBeneficiaryLabel"
        HELBBeneficiaryLabel.Size = New System.Drawing.Size(93, 13)
        HELBBeneficiaryLabel.TabIndex = 35
        HELBBeneficiaryLabel.Text = "HELB Beneficiary:"
        '
        'NHIFNoLabel
        '
        NHIFNoLabel.AutoSize = True
        NHIFNoLabel.Location = New System.Drawing.Point(270, 82)
        NHIFNoLabel.Name = "NHIFNoLabel"
        NHIFNoLabel.Size = New System.Drawing.Size(52, 13)
        NHIFNoLabel.TabIndex = 48
        NHIFNoLabel.Text = "NHIF No:"
        '
        'NSSFNoLabel
        '
        NSSFNoLabel.AutoSize = True
        NSSFNoLabel.Location = New System.Drawing.Point(270, 54)
        NSSFNoLabel.Name = "NSSFNoLabel"
        NSSFNoLabel.Size = New System.Drawing.Size(55, 13)
        NSSFNoLabel.TabIndex = 47
        NSSFNoLabel.Text = "NSSF No:"
        '
        'OwnerOccupierLabel
        '
        OwnerOccupierLabel.AutoSize = True
        OwnerOccupierLabel.Location = New System.Drawing.Point(6, 54)
        OwnerOccupierLabel.Name = "OwnerOccupierLabel"
        OwnerOccupierLabel.Size = New System.Drawing.Size(118, 13)
        OwnerOccupierLabel.TabIndex = 38
        OwnerOccupierLabel.Text = "Home Owner Occupier:"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(7, 20)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(54, 13)
        Label2.TabIndex = 137
        Label2.Text = "Project(s):"
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(270, 20)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(89, 13)
        Label3.TabIndex = 140
        Label3.Text = "Bank Account(s):"
        '
        'EmpNoLabel
        '
        EmpNoLabel.AutoSize = True
        EmpNoLabel.Location = New System.Drawing.Point(13, 50)
        EmpNoLabel.Name = "EmpNoLabel"
        EmpNoLabel.Size = New System.Drawing.Size(48, 13)
        EmpNoLabel.TabIndex = 52
        EmpNoLabel.Text = "Emp No:"
        '
        'EmpStatusIDLabel
        '
        EmpStatusIDLabel.AutoSize = True
        EmpStatusIDLabel.Location = New System.Drawing.Point(13, 120)
        EmpStatusIDLabel.Name = "EmpStatusIDLabel"
        EmpStatusIDLabel.Size = New System.Drawing.Size(100, 13)
        EmpStatusIDLabel.TabIndex = 56
        EmpStatusIDLabel.Text = "Employment Status:"
        EmpStatusIDLabel.Visible = False
        '
        'PayGrdIDLabel
        '
        PayGrdIDLabel.AutoSize = True
        PayGrdIDLabel.Location = New System.Drawing.Point(265, 86)
        PayGrdIDLabel.Name = "PayGrdIDLabel"
        PayGrdIDLabel.Size = New System.Drawing.Size(60, 13)
        PayGrdIDLabel.TabIndex = 55
        PayGrdIDLabel.Text = "Pay Grade:"
        '
        'BranchIDLabel
        '
        BranchIDLabel.AutoSize = True
        BranchIDLabel.Location = New System.Drawing.Point(281, 57)
        BranchIDLabel.Name = "BranchIDLabel"
        BranchIDLabel.Size = New System.Drawing.Size(44, 13)
        BranchIDLabel.TabIndex = 53
        BranchIDLabel.Text = "Branch:"
        '
        'EmpCodeLabel
        '
        EmpCodeLabel.AutoSize = True
        EmpCodeLabel.Location = New System.Drawing.Point(260, 74)
        EmpCodeLabel.Name = "EmpCodeLabel"
        EmpCodeLabel.Size = New System.Drawing.Size(59, 13)
        EmpCodeLabel.TabIndex = 53
        EmpCodeLabel.Text = "Emp Code:"
        '
        'DesigIDLabel
        '
        DesigIDLabel.AutoSize = True
        DesigIDLabel.Location = New System.Drawing.Point(254, 113)
        DesigIDLabel.Name = "DesigIDLabel"
        DesigIDLabel.Size = New System.Drawing.Size(71, 13)
        DesigIDLabel.TabIndex = 64
        DesigIDLabel.Text = "Designations:"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'DepartmentBindingSource
        '
        Me.DepartmentBindingSource.DataMember = "Department"
        Me.DepartmentBindingSource.DataSource = Me.MyDataSet
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'DependantLoadBindingSource
        '
        Me.DependantLoadBindingSource.DataMember = "EmpDependant"
        Me.DependantLoadBindingSource.DataSource = Me.MyDataSet
        '
        'ProjectBindingSource
        '
        Me.ProjectBindingSource.DataMember = "Project"
        Me.ProjectBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
        '
        'EmpHousingBindingSource
        '
        Me.EmpHousingBindingSource.DataMember = "EmpHousing"
        Me.EmpHousingBindingSource.DataSource = Me.MyDataSet
        '
        'EmpCarBindingSource
        '
        Me.EmpCarBindingSource.DataMember = "EmpCar"
        Me.EmpCarBindingSource.DataSource = Me.MyDataSet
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
        'EmpSACCOBindingSource
        '
        Me.EmpSACCOBindingSource.DataMember = "EmpSACCO"
        Me.EmpSACCOBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLifeInsureBindingSource
        '
        Me.EmpLifeInsureBindingSource.DataMember = "EmpLifeInsure"
        Me.EmpLifeInsureBindingSource.DataSource = Me.MyDataSet
        '
        'EmpEducInsureBindingSource
        '
        Me.EmpEducInsureBindingSource.DataMember = "EmpEducInsure"
        Me.EmpEducInsureBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLoanBindingSource
        '
        Me.EmpLoanBindingSource.DataMember = "EmpLoan"
        Me.EmpLoanBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPensionBindingSource
        '
        Me.EmpPensionBindingSource.DataMember = "EmpPension"
        Me.EmpPensionBindingSource.DataSource = Me.MyDataSet
        '
        'EmpDependantBindingSource
        '
        Me.EmpDependantBindingSource.DataMember = "EmpDependant"
        Me.EmpDependantBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'DepartmentTableAdapter
        '
        Me.DepartmentTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'EmpDependantTableAdapter
        '
        Me.EmpDependantTableAdapter.ClearBeforeFill = True
        '
        'ProjectTableAdapter
        '
        Me.ProjectTableAdapter.ClearBeforeFill = True
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'EmpHousingTableAdapter
        '
        Me.EmpHousingTableAdapter.ClearBeforeFill = True
        '
        'EmpCarTableAdapter
        '
        Me.EmpCarTableAdapter.ClearBeforeFill = True
        '
        'EmpFeesTableAdapter
        '
        Me.EmpFeesTableAdapter.ClearBeforeFill = True
        '
        'EmpFurnitureTableAdapter
        '
        Me.EmpFurnitureTableAdapter.ClearBeforeFill = True
        '
        'EmpSACCOTableAdapter
        '
        Me.EmpSACCOTableAdapter.ClearBeforeFill = True
        '
        'EmpLifeInsureTableAdapter
        '
        Me.EmpLifeInsureTableAdapter.ClearBeforeFill = True
        '
        'EmpEducInsureTableAdapter
        '
        Me.EmpEducInsureTableAdapter.ClearBeforeFill = True
        '
        'EmpLoanTableAdapter
        '
        Me.EmpLoanTableAdapter.ClearBeforeFill = True
        '
        'EmpPensionTableAdapter
        '
        Me.EmpPensionTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Size = New System.Drawing.Size(704, 641)
        Me.SplitContainer1.SplitterDistance = 588
        Me.SplitContainer1.TabIndex = 63
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.EmployeeTabControl)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(588, 641)
        Me.Panel2.TabIndex = 61
        '
        'EmployeeTabControl
        '
        Me.EmployeeTabControl.Controls.Add(Me.EmployeeDetailTab)
        Me.EmployeeTabControl.Controls.Add(Me.PayrollInfoTab)
        Me.EmployeeTabControl.Controls.Add(Me.FamilyTab)
        Me.EmployeeTabControl.Controls.Add(Me.DocumentsTab)
        Me.EmployeeTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmployeeTabControl.Location = New System.Drawing.Point(0, 0)
        Me.EmployeeTabControl.Name = "EmployeeTabControl"
        Me.EmployeeTabControl.SelectedIndex = 0
        Me.EmployeeTabControl.Size = New System.Drawing.Size(584, 637)
        Me.EmployeeTabControl.TabIndex = 0
        '
        'EmployeeDetailTab
        '
        Me.EmployeeDetailTab.AutoScroll = True
        Me.EmployeeDetailTab.Controls.Add(Me.GroupBox5)
        Me.EmployeeDetailTab.Controls.Add(Me.GroupBox3)
        Me.EmployeeDetailTab.Controls.Add(Me.GroupBox1)
        Me.EmployeeDetailTab.Location = New System.Drawing.Point(4, 22)
        Me.EmployeeDetailTab.Name = "EmployeeDetailTab"
        Me.EmployeeDetailTab.Padding = New System.Windows.Forms.Padding(3)
        Me.EmployeeDetailTab.Size = New System.Drawing.Size(576, 611)
        Me.EmployeeDetailTab.TabIndex = 0
        Me.EmployeeDetailTab.Text = "Employee Details"
        Me.EmployeeDetailTab.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(ResidenceLabel)
        Me.GroupBox5.Controls.Add(Me.ResidenceTextBox)
        Me.GroupBox5.Controls.Add(DateOfBirthLabel)
        Me.GroupBox5.Controls.Add(Me.DateOfBirthDateTimePicker)
        Me.GroupBox5.Controls.Add(NextEmailLabel)
        Me.GroupBox5.Controls.Add(Me.NextEmailTextBox)
        Me.GroupBox5.Controls.Add(NextPhoneLabel)
        Me.GroupBox5.Controls.Add(Me.NextPhoneTextBox)
        Me.GroupBox5.Controls.Add(NextofKinLabel)
        Me.GroupBox5.Controls.Add(Me.NextofKinTextBox)
        Me.GroupBox5.Location = New System.Drawing.Point(8, 299)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(485, 200)
        Me.GroupBox5.TabIndex = 2
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Other Info"
        Me.GroupBox5.Visible = False
        '
        'ResidenceTextBox
        '
        Me.ResidenceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Residence", True))
        Me.ResidenceTextBox.Location = New System.Drawing.Point(100, 97)
        Me.ResidenceTextBox.Multiline = True
        Me.ResidenceTextBox.Name = "ResidenceTextBox"
        Me.ResidenceTextBox.Size = New System.Drawing.Size(369, 91)
        Me.ResidenceTextBox.TabIndex = 3
        '
        'DateOfBirthDateTimePicker
        '
        Me.DateOfBirthDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmployeeBindingSource, "DateOfBirth", True))
        Me.DateOfBirthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOfBirthDateTimePicker.Location = New System.Drawing.Point(101, 19)
        Me.DateOfBirthDateTimePicker.Name = "DateOfBirthDateTimePicker"
        Me.DateOfBirthDateTimePicker.Size = New System.Drawing.Size(121, 20)
        Me.DateOfBirthDateTimePicker.TabIndex = 0
        '
        'NextEmailTextBox
        '
        Me.NextEmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "NextEmail", True))
        Me.NextEmailTextBox.Location = New System.Drawing.Point(330, 71)
        Me.NextEmailTextBox.Name = "NextEmailTextBox"
        Me.NextEmailTextBox.Size = New System.Drawing.Size(139, 20)
        Me.NextEmailTextBox.TabIndex = 4
        '
        'NextPhoneTextBox
        '
        Me.NextPhoneTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "NextPhone", True))
        Me.NextPhoneTextBox.Location = New System.Drawing.Point(100, 71)
        Me.NextPhoneTextBox.Name = "NextPhoneTextBox"
        Me.NextPhoneTextBox.Size = New System.Drawing.Size(121, 20)
        Me.NextPhoneTextBox.TabIndex = 2
        '
        'NextofKinTextBox
        '
        Me.NextofKinTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "NextofKin", True))
        Me.NextofKinTextBox.Location = New System.Drawing.Point(100, 45)
        Me.NextofKinTextBox.Name = "NextofKinTextBox"
        Me.NextofKinTextBox.Size = New System.Drawing.Size(369, 20)
        Me.NextofKinTextBox.TabIndex = 1
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.DesigEditBtn)
        Me.GroupBox3.Controls.Add(Me.DesigIDComboBox)
        Me.GroupBox3.Controls.Add(DesigIDLabel)
        Me.GroupBox3.Controls.Add(Me.EmpStatusIDComboBox)
        Me.GroupBox3.Controls.Add(Me.DateEndingCheckBox)
        Me.GroupBox3.Controls.Add(Me.EmpStatusEditBtn)
        Me.GroupBox3.Controls.Add(Me.DeptButton)
        Me.GroupBox3.Controls.Add(Me.PayGrdEditBtn)
        Me.GroupBox3.Controls.Add(Me.RetiredCheckBox)
        Me.GroupBox3.Controls.Add(Me.BranchEditBtn)
        Me.GroupBox3.Controls.Add(DeptIDLabel)
        Me.GroupBox3.Controls.Add(EmpStatusIDLabel)
        Me.GroupBox3.Controls.Add(Me.DeptIDComboBox)
        Me.GroupBox3.Controls.Add(Me.PayGrdIDComboBox)
        Me.GroupBox3.Controls.Add(DateEndingLabel)
        Me.GroupBox3.Controls.Add(PayGrdIDLabel)
        Me.GroupBox3.Controls.Add(Me.DateEndingDateTimePicker)
        Me.GroupBox3.Controls.Add(Me.BranchIDComboBox)
        Me.GroupBox3.Controls.Add(BranchIDLabel)
        Me.GroupBox3.Controls.Add(DateEmployedLabel)
        Me.GroupBox3.Controls.Add(Me.DateEmployedDateTimePicker)
        Me.GroupBox3.Location = New System.Drawing.Point(8, 139)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(485, 154)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "HRM Details"
        Me.GroupBox3.Visible = False
        '
        'DesigEditBtn
        '
        Me.DesigEditBtn.Location = New System.Drawing.Point(447, 109)
        Me.DesigEditBtn.Name = "DesigEditBtn"
        Me.DesigEditBtn.Size = New System.Drawing.Size(24, 23)
        Me.DesigEditBtn.TabIndex = 12
        Me.DesigEditBtn.Text = "..."
        Me.DesigEditBtn.UseVisualStyleBackColor = True
        '
        'DesigIDComboBox
        '
        Me.DesigIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBindingSource, "DesigID", True))
        Me.DesigIDComboBox.FormattingEnabled = True
        Me.DesigIDComboBox.Location = New System.Drawing.Point(330, 110)
        Me.DesigIDComboBox.Name = "DesigIDComboBox"
        Me.DesigIDComboBox.Size = New System.Drawing.Size(118, 21)
        Me.DesigIDComboBox.TabIndex = 7
        '
        'EmpStatusIDComboBox
        '
        Me.EmpStatusIDComboBox.FormattingEnabled = True
        Me.EmpStatusIDComboBox.Location = New System.Drawing.Point(114, 117)
        Me.EmpStatusIDComboBox.Name = "EmpStatusIDComboBox"
        Me.EmpStatusIDComboBox.Size = New System.Drawing.Size(110, 21)
        Me.EmpStatusIDComboBox.TabIndex = 3
        Me.EmpStatusIDComboBox.Visible = False
        '
        'DateEndingCheckBox
        '
        Me.DateEndingCheckBox.AutoSize = True
        Me.DateEndingCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "EndDateChecked", True))
        Me.DateEndingCheckBox.Location = New System.Drawing.Point(85, 62)
        Me.DateEndingCheckBox.Name = "DateEndingCheckBox"
        Me.DateEndingCheckBox.Size = New System.Drawing.Size(15, 14)
        Me.DateEndingCheckBox.TabIndex = 5
        Me.DateEndingCheckBox.UseVisualStyleBackColor = True
        '
        'EmpStatusEditBtn
        '
        Me.EmpStatusEditBtn.Location = New System.Drawing.Point(225, 116)
        Me.EmpStatusEditBtn.Name = "EmpStatusEditBtn"
        Me.EmpStatusEditBtn.Size = New System.Drawing.Size(24, 23)
        Me.EmpStatusEditBtn.TabIndex = 61
        Me.EmpStatusEditBtn.Text = "..."
        Me.EmpStatusEditBtn.UseVisualStyleBackColor = True
        Me.EmpStatusEditBtn.Visible = False
        '
        'DeptButton
        '
        Me.DeptButton.Location = New System.Drawing.Point(447, 27)
        Me.DeptButton.Name = "DeptButton"
        Me.DeptButton.Size = New System.Drawing.Size(24, 23)
        Me.DeptButton.TabIndex = 3
        Me.DeptButton.Text = "..."
        Me.DeptButton.UseVisualStyleBackColor = True
        '
        'PayGrdEditBtn
        '
        Me.PayGrdEditBtn.Location = New System.Drawing.Point(447, 82)
        Me.PayGrdEditBtn.Name = "PayGrdEditBtn"
        Me.PayGrdEditBtn.Size = New System.Drawing.Size(24, 23)
        Me.PayGrdEditBtn.TabIndex = 10
        Me.PayGrdEditBtn.Text = "..."
        Me.PayGrdEditBtn.UseVisualStyleBackColor = True
        '
        'RetiredCheckBox
        '
        Me.RetiredCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Retired", True))
        Me.RetiredCheckBox.Location = New System.Drawing.Point(85, 87)
        Me.RetiredCheckBox.Name = "RetiredCheckBox"
        Me.RetiredCheckBox.Size = New System.Drawing.Size(60, 24)
        Me.RetiredCheckBox.TabIndex = 2
        Me.RetiredCheckBox.Text = "Retiree"
        Me.RetiredCheckBox.Visible = False
        '
        'BranchEditBtn
        '
        Me.BranchEditBtn.Location = New System.Drawing.Point(447, 53)
        Me.BranchEditBtn.Name = "BranchEditBtn"
        Me.BranchEditBtn.Size = New System.Drawing.Size(24, 23)
        Me.BranchEditBtn.TabIndex = 8
        Me.BranchEditBtn.Text = "..."
        Me.BranchEditBtn.UseVisualStyleBackColor = True
        '
        'DeptIDComboBox
        '
        Me.DeptIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBindingSource, "DeptID", True))
        Me.DeptIDComboBox.FormattingEnabled = True
        Me.DeptIDComboBox.Location = New System.Drawing.Point(330, 28)
        Me.DeptIDComboBox.Name = "DeptIDComboBox"
        Me.DeptIDComboBox.Size = New System.Drawing.Size(118, 21)
        Me.DeptIDComboBox.TabIndex = 4
        '
        'PayGrdIDComboBox
        '
        Me.PayGrdIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBindingSource, "PayGrdID", True))
        Me.PayGrdIDComboBox.FormattingEnabled = True
        Me.PayGrdIDComboBox.Location = New System.Drawing.Point(330, 83)
        Me.PayGrdIDComboBox.Name = "PayGrdIDComboBox"
        Me.PayGrdIDComboBox.Size = New System.Drawing.Size(118, 21)
        Me.PayGrdIDComboBox.TabIndex = 6
        '
        'DateEndingDateTimePicker
        '
        Me.DateEndingDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmployeeBindingSource, "DateEnding", True))
        Me.DateEndingDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateEndingDateTimePicker.Location = New System.Drawing.Point(105, 59)
        Me.DateEndingDateTimePicker.Name = "DateEndingDateTimePicker"
        Me.DateEndingDateTimePicker.Size = New System.Drawing.Size(121, 20)
        Me.DateEndingDateTimePicker.TabIndex = 1
        '
        'BranchIDComboBox
        '
        Me.BranchIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBindingSource, "BranchID", True))
        Me.BranchIDComboBox.FormattingEnabled = True
        Me.BranchIDComboBox.Location = New System.Drawing.Point(330, 54)
        Me.BranchIDComboBox.Name = "BranchIDComboBox"
        Me.BranchIDComboBox.Size = New System.Drawing.Size(118, 21)
        Me.BranchIDComboBox.TabIndex = 5
        '
        'DateEmployedDateTimePicker
        '
        Me.DateEmployedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmployeeBindingSource, "DateEmployed", True))
        Me.DateEmployedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateEmployedDateTimePicker.Location = New System.Drawing.Point(105, 27)
        Me.DateEmployedDateTimePicker.Name = "DateEmployedDateTimePicker"
        Me.DateEmployedDateTimePicker.Size = New System.Drawing.Size(121, 20)
        Me.DateEmployedDateTimePicker.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(BankLabel)
        Me.GroupBox1.Controls.Add(IDNoLabel)
        Me.GroupBox1.Controls.Add(Me.IDNoTextBox)
        Me.GroupBox1.Controls.Add(Me.TitleIDButton)
        Me.GroupBox1.Controls.Add(Me.BankTextBox)
        Me.GroupBox1.Controls.Add(Me.TitleIDComboBox)
        Me.GroupBox1.Controls.Add(MiddleNameLabel)
        Me.GroupBox1.Controls.Add(Me.MiddleNameTextBox)
        Me.GroupBox1.Controls.Add(FirstNameLabel)
        Me.GroupBox1.Controls.Add(Me.BankAcNoTextBox)
        Me.GroupBox1.Controls.Add(BankAcNoLabel)
        Me.GroupBox1.Controls.Add(Me.FirstNameTextBox)
        Me.GroupBox1.Controls.Add(SurnameLabel)
        Me.GroupBox1.Controls.Add(Me.SurnameTextBox)
        Me.GroupBox1.Controls.Add(TitleIDLabel)
        Me.GroupBox1.Controls.Add(Me.PINNoTextBox)
        Me.GroupBox1.Controls.Add(PINNoLabel)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(485, 127)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Personal Details"
        '
        'IDNoTextBox
        '
        Me.IDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "IDNo", True))
        Me.IDNoTextBox.Location = New System.Drawing.Point(101, 71)
        Me.IDNoTextBox.Name = "IDNoTextBox"
        Me.IDNoTextBox.Size = New System.Drawing.Size(121, 20)
        Me.IDNoTextBox.TabIndex = 4
        '
        'TitleIDButton
        '
        Me.TitleIDButton.Location = New System.Drawing.Point(447, 17)
        Me.TitleIDButton.Name = "TitleIDButton"
        Me.TitleIDButton.Size = New System.Drawing.Size(24, 23)
        Me.TitleIDButton.TabIndex = 51
        Me.TitleIDButton.Text = "..."
        Me.TitleIDButton.UseVisualStyleBackColor = True
        '
        'BankTextBox
        '
        Me.BankTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Bank", True))
        Me.BankTextBox.Location = New System.Drawing.Point(101, 97)
        Me.BankTextBox.Name = "BankTextBox"
        Me.BankTextBox.Size = New System.Drawing.Size(121, 20)
        Me.BankTextBox.TabIndex = 6
        '
        'TitleIDComboBox
        '
        Me.TitleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBindingSource, "TitleID", True))
        Me.TitleIDComboBox.FormattingEnabled = True
        Me.TitleIDComboBox.Location = New System.Drawing.Point(332, 18)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(116, 21)
        Me.TitleIDComboBox.TabIndex = 1
        '
        'MiddleNameTextBox
        '
        Me.MiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "MiddleName", True))
        Me.MiddleNameTextBox.Location = New System.Drawing.Point(332, 45)
        Me.MiddleNameTextBox.Name = "MiddleNameTextBox"
        Me.MiddleNameTextBox.Size = New System.Drawing.Size(138, 20)
        Me.MiddleNameTextBox.TabIndex = 3
        '
        'BankAcNoTextBox
        '
        Me.BankAcNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "BankAcNo", True))
        Me.BankAcNoTextBox.Location = New System.Drawing.Point(331, 97)
        Me.BankAcNoTextBox.Name = "BankAcNoTextBox"
        Me.BankAcNoTextBox.Size = New System.Drawing.Size(138, 20)
        Me.BankAcNoTextBox.TabIndex = 7
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(101, 45)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(121, 20)
        Me.FirstNameTextBox.TabIndex = 2
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(101, 19)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(121, 20)
        Me.SurnameTextBox.TabIndex = 0
        '
        'PINNoTextBox
        '
        Me.PINNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "PINNo", True))
        Me.PINNoTextBox.Location = New System.Drawing.Point(332, 71)
        Me.PINNoTextBox.Name = "PINNoTextBox"
        Me.PINNoTextBox.Size = New System.Drawing.Size(137, 20)
        Me.PINNoTextBox.TabIndex = 5
        '
        'PayrollInfoTab
        '
        Me.PayrollInfoTab.AutoScroll = True
        Me.PayrollInfoTab.Controls.Add(Me.GroupBox12)
        Me.PayrollInfoTab.Controls.Add(Me.GroupBox2)
        Me.PayrollInfoTab.Controls.Add(Me.GroupBox6)
        Me.PayrollInfoTab.Controls.Add(Me.GroupBox4)
        Me.PayrollInfoTab.Location = New System.Drawing.Point(4, 22)
        Me.PayrollInfoTab.Name = "PayrollInfoTab"
        Me.PayrollInfoTab.Padding = New System.Windows.Forms.Padding(3)
        Me.PayrollInfoTab.Size = New System.Drawing.Size(576, 612)
        Me.PayrollInfoTab.TabIndex = 1
        Me.PayrollInfoTab.Text = "Payroll Info"
        Me.PayrollInfoTab.UseVisualStyleBackColor = True
        '
        'GroupBox12
        '
        Me.GroupBox12.Controls.Add(Me.Button2)
        Me.GroupBox12.Controls.Add(Me.CheckBox2)
        Me.GroupBox12.Controls.Add(Label3)
        Me.GroupBox12.Controls.Add(Me.Button1)
        Me.GroupBox12.Controls.Add(Label2)
        Me.GroupBox12.Controls.Add(Me.CheckBox1)
        Me.GroupBox12.Location = New System.Drawing.Point(6, 457)
        Me.GroupBox12.Name = "GroupBox12"
        Me.GroupBox12.Size = New System.Drawing.Size(491, 45)
        Me.GroupBox12.TabIndex = 101
        Me.GroupBox12.TabStop = False
        Me.GroupBox12.Text = "GroupBox12"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(423, 18)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(16, 16)
        Me.Button2.TabIndex = 142
        Me.Button2.Text = "..."
        Me.Button2.UseVisualStyleBackColor = True
        '
        'CheckBox2
        '
        Me.CheckBox2.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "SACCO", True))
        Me.CheckBox2.Location = New System.Drawing.Point(405, 15)
        Me.CheckBox2.Name = "CheckBox2"
        Me.CheckBox2.Size = New System.Drawing.Size(16, 24)
        Me.CheckBox2.TabIndex = 141
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(160, 18)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(16, 16)
        Me.Button1.TabIndex = 139
        Me.Button1.Text = "..."
        Me.Button1.UseVisualStyleBackColor = True
        '
        'CheckBox1
        '
        Me.CheckBox1.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "SACCO", True))
        Me.CheckBox1.Location = New System.Drawing.Point(142, 15)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(16, 24)
        Me.CheckBox1.TabIndex = 138
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(EmpCodeLabel)
        Me.GroupBox2.Controls.Add(Me.EmpCodeTextBox)
        Me.GroupBox2.Controls.Add(EmpNoLabel)
        Me.GroupBox2.Controls.Add(Me.EmpNoTextBox)
        Me.GroupBox2.Controls.Add(TelLabel)
        Me.GroupBox2.Controls.Add(Me.TelTextBox)
        Me.GroupBox2.Controls.Add(EmailLabel)
        Me.GroupBox2.Controls.Add(Me.EmailTextBox)
        Me.GroupBox2.Controls.Add(MobileLabel)
        Me.GroupBox2.Controls.Add(Me.MobileTextBox)
        Me.GroupBox2.Controls.Add(ExtensionLabel)
        Me.GroupBox2.Controls.Add(Me.ExtensionTextBox)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 7)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(491, 100)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Employment Details"
        '
        'EmpCodeTextBox
        '
        Me.EmpCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "EmpCode", True))
        Me.EmpCodeTextBox.Location = New System.Drawing.Point(337, 71)
        Me.EmpCodeTextBox.Name = "EmpCodeTextBox"
        Me.EmpCodeTextBox.Size = New System.Drawing.Size(139, 20)
        Me.EmpCodeTextBox.TabIndex = 4
        '
        'EmpNoTextBox
        '
        Me.EmpNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "EmpNo", True))
        Me.EmpNoTextBox.Location = New System.Drawing.Point(101, 47)
        Me.EmpNoTextBox.Name = "EmpNoTextBox"
        Me.EmpNoTextBox.ReadOnly = True
        Me.EmpNoTextBox.Size = New System.Drawing.Size(138, 20)
        Me.EmpNoTextBox.TabIndex = 53
        Me.MyToolTip.SetToolTip(Me.EmpNoTextBox, "This field is automatically generated")
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(337, 19)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(71, 20)
        Me.TelTextBox.TabIndex = 1
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(101, 21)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(138, 20)
        Me.EmailTextBox.TabIndex = 0
        '
        'MobileTextBox
        '
        Me.MobileTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Mobile", True))
        Me.MobileTextBox.Location = New System.Drawing.Point(337, 46)
        Me.MobileTextBox.Name = "MobileTextBox"
        Me.MobileTextBox.Size = New System.Drawing.Size(139, 20)
        Me.MobileTextBox.TabIndex = 3
        '
        'ExtensionTextBox
        '
        Me.ExtensionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Extension", True))
        Me.ExtensionTextBox.Location = New System.Drawing.Point(437, 19)
        Me.ExtensionTextBox.Name = "ExtensionTextBox"
        Me.ExtensionTextBox.Size = New System.Drawing.Size(39, 20)
        Me.ExtensionTextBox.TabIndex = 2
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(AgriculturalLabel)
        Me.GroupBox6.Controls.Add(Me.AgriculturalCheckBox)
        Me.GroupBox6.Controls.Add(OtherEmploymentLabel)
        Me.GroupBox6.Controls.Add(Me.OtherEmploymentCheckBox)
        Me.GroupBox6.Controls.Add(OtherDirectorLabel)
        Me.GroupBox6.Controls.Add(Me.OtherDirectorCheckBox)
        Me.GroupBox6.Controls.Add(FullTimeDirectorLabel)
        Me.GroupBox6.Controls.Add(Me.FullTimeDirectorCheckBox)
        Me.GroupBox6.Location = New System.Drawing.Point(6, 113)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(491, 65)
        Me.GroupBox6.TabIndex = 1
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Employment Status"
        '
        'AgriculturalCheckBox
        '
        Me.AgriculturalCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Agricultural", True))
        Me.AgriculturalCheckBox.Location = New System.Drawing.Point(142, 11)
        Me.AgriculturalCheckBox.Name = "AgriculturalCheckBox"
        Me.AgriculturalCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.AgriculturalCheckBox.TabIndex = 99
        '
        'OtherEmploymentCheckBox
        '
        Me.OtherEmploymentCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "OtherEmployment", True))
        Me.OtherEmploymentCheckBox.Location = New System.Drawing.Point(438, 11)
        Me.OtherEmploymentCheckBox.Name = "OtherEmploymentCheckBox"
        Me.OtherEmploymentCheckBox.Size = New System.Drawing.Size(16, 24)
        Me.OtherEmploymentCheckBox.TabIndex = 62
        '
        'OtherDirectorCheckBox
        '
        Me.OtherDirectorCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "OtherDirector", True))
        Me.OtherDirectorCheckBox.Location = New System.Drawing.Point(438, 35)
        Me.OtherDirectorCheckBox.Name = "OtherDirectorCheckBox"
        Me.OtherDirectorCheckBox.Size = New System.Drawing.Size(16, 24)
        Me.OtherDirectorCheckBox.TabIndex = 72
        '
        'FullTimeDirectorCheckBox
        '
        Me.FullTimeDirectorCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "FullTimeDirector", True))
        Me.FullTimeDirectorCheckBox.Location = New System.Drawing.Point(142, 35)
        Me.FullTimeDirectorCheckBox.Name = "FullTimeDirectorCheckBox"
        Me.FullTimeDirectorCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.FullTimeDirectorCheckBox.TabIndex = 71
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.Label1)
        Me.GroupBox4.Controls.Add(Me.EducInsureButton)
        Me.GroupBox4.Controls.Add(Me.HomeOwnerCheckBox)
        Me.GroupBox4.Controls.Add(Me.SaccoButton)
        Me.GroupBox4.Controls.Add(Me.LoanButton)
        Me.GroupBox4.Controls.Add(Me.SaccoCheckBox)
        Me.GroupBox4.Controls.Add(SACCOLabel)
        Me.GroupBox4.Controls.Add(LoanLabel)
        Me.GroupBox4.Controls.Add(Me.LoanCheckBox)
        Me.GroupBox4.Controls.Add(Me.LifeInsureButton)
        Me.GroupBox4.Controls.Add(EducInsureLabel)
        Me.GroupBox4.Controls.Add(Me.EducInsureCheckBox)
        Me.GroupBox4.Controls.Add(LifeInsureLabel)
        Me.GroupBox4.Controls.Add(Me.LifeInsureCheckBox)
        Me.GroupBox4.Controls.Add(WaterLabel)
        Me.GroupBox4.Controls.Add(Me.WaterCheckBox)
        Me.GroupBox4.Controls.Add(Me.ElectricityCheckBox)
        Me.GroupBox4.Controls.Add(ElectricityLabel)
        Me.GroupBox4.Controls.Add(Me.MedicalButton)
        Me.GroupBox4.Controls.Add(Me.OccupierButton)
        Me.GroupBox4.Controls.Add(TelephoneLabel)
        Me.GroupBox4.Controls.Add(Me.GardenerCheckBox)
        Me.GroupBox4.Controls.Add(Me.TelephoneCheckBox)
        Me.GroupBox4.Controls.Add(Me.HOSPButton)
        Me.GroupBox4.Controls.Add(GardenerLabel)
        Me.GroupBox4.Controls.Add(Me.PensionButton)
        Me.GroupBox4.Controls.Add(Me.CarButton)
        Me.GroupBox4.Controls.Add(Me.FeesButton)
        Me.GroupBox4.Controls.Add(Me.FurnitureButton)
        Me.GroupBox4.Controls.Add(Me.HousingButton)
        Me.GroupBox4.Controls.Add(Me.HELBButton)
        Me.GroupBox4.Controls.Add(PensionLabel)
        Me.GroupBox4.Controls.Add(Me.PensionCheckBox)
        Me.GroupBox4.Controls.Add(MedicalLabel)
        Me.GroupBox4.Controls.Add(Me.MedicalCheckBox)
        Me.GroupBox4.Controls.Add(SchoolFeesLabel)
        Me.GroupBox4.Controls.Add(Me.SchoolFeesCheckBox)
        Me.GroupBox4.Controls.Add(FurnitureLabel)
        Me.GroupBox4.Controls.Add(Me.FurnitureCheckBox)
        Me.GroupBox4.Controls.Add(HousingLabel)
        Me.GroupBox4.Controls.Add(Me.HousingCheckBox)
        Me.GroupBox4.Controls.Add(HousehelpLabel)
        Me.GroupBox4.Controls.Add(Me.HousehelpCheckBox)
        Me.GroupBox4.Controls.Add(WatchmanLabel)
        Me.GroupBox4.Controls.Add(Me.WatchmanCheckBox)
        Me.GroupBox4.Controls.Add(Me.HOSPlanLabel)
        Me.GroupBox4.Controls.Add(Me.HOSPlanCheckBox)
        Me.GroupBox4.Controls.Add(CarLabel)
        Me.GroupBox4.Controls.Add(Me.CarCheckBox)
        Me.GroupBox4.Controls.Add(HELBBeneficiaryLabel)
        Me.GroupBox4.Controls.Add(Me.HELBBeneficiaryCheckBox)
        Me.GroupBox4.Controls.Add(NHIFNoLabel)
        Me.GroupBox4.Controls.Add(Me.NHIFNoTextBox)
        Me.GroupBox4.Controls.Add(NSSFNoLabel)
        Me.GroupBox4.Controls.Add(Me.NSSFNoTextBox)
        Me.GroupBox4.Controls.Add(OwnerOccupierLabel)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 184)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(491, 267)
        Me.GroupBox4.TabIndex = 2
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Payroll Options"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(270, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(57, 13)
        Me.Label1.TabIndex = 101
        Me.Label1.Text = "Insurance:"
        '
        'EducInsureButton
        '
        Me.EducInsureButton.Location = New System.Drawing.Point(454, 23)
        Me.EducInsureButton.Name = "EducInsureButton"
        Me.EducInsureButton.Size = New System.Drawing.Size(16, 16)
        Me.EducInsureButton.TabIndex = 138
        Me.EducInsureButton.Text = "..."
        Me.EducInsureButton.UseVisualStyleBackColor = True
        '
        'HomeOwnerCheckBox
        '
        Me.HomeOwnerCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "HomeOwner", True))
        Me.HomeOwnerCheckBox.Location = New System.Drawing.Point(142, 49)
        Me.HomeOwnerCheckBox.Name = "HomeOwnerCheckBox"
        Me.HomeOwnerCheckBox.Size = New System.Drawing.Size(16, 24)
        Me.HomeOwnerCheckBox.TabIndex = 137
        '
        'SaccoButton
        '
        Me.SaccoButton.Location = New System.Drawing.Point(160, 230)
        Me.SaccoButton.Name = "SaccoButton"
        Me.SaccoButton.Size = New System.Drawing.Size(16, 16)
        Me.SaccoButton.TabIndex = 136
        Me.SaccoButton.Text = "..."
        Me.SaccoButton.UseVisualStyleBackColor = True
        '
        'LoanButton
        '
        Me.LoanButton.Location = New System.Drawing.Point(291, 230)
        Me.LoanButton.Name = "LoanButton"
        Me.LoanButton.Size = New System.Drawing.Size(16, 16)
        Me.LoanButton.TabIndex = 135
        Me.LoanButton.Text = "..."
        Me.LoanButton.UseVisualStyleBackColor = True
        '
        'SaccoCheckBox
        '
        Me.SaccoCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "SACCO", True))
        Me.SaccoCheckBox.Location = New System.Drawing.Point(142, 227)
        Me.SaccoCheckBox.Name = "SaccoCheckBox"
        Me.SaccoCheckBox.Size = New System.Drawing.Size(16, 24)
        Me.SaccoCheckBox.TabIndex = 62
        '
        'LoanCheckBox
        '
        Me.LoanCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Loan", True))
        Me.LoanCheckBox.Location = New System.Drawing.Point(273, 227)
        Me.LoanCheckBox.Name = "LoanCheckBox"
        Me.LoanCheckBox.Size = New System.Drawing.Size(17, 24)
        Me.LoanCheckBox.TabIndex = 63
        '
        'LifeInsureButton
        '
        Me.LifeInsureButton.Location = New System.Drawing.Point(373, 23)
        Me.LifeInsureButton.Name = "LifeInsureButton"
        Me.LifeInsureButton.Size = New System.Drawing.Size(16, 16)
        Me.LifeInsureButton.TabIndex = 134
        Me.LifeInsureButton.Text = "..."
        Me.LifeInsureButton.UseVisualStyleBackColor = True
        '
        'EducInsureCheckBox
        '
        Me.EducInsureCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "EducInsure", True))
        Me.EducInsureCheckBox.Location = New System.Drawing.Point(438, 19)
        Me.EducInsureCheckBox.Name = "EducInsureCheckBox"
        Me.EducInsureCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.EducInsureCheckBox.TabIndex = 133
        '
        'LifeInsureCheckBox
        '
        Me.LifeInsureCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "LifeInsure", True))
        Me.LifeInsureCheckBox.Location = New System.Drawing.Point(357, 19)
        Me.LifeInsureCheckBox.Name = "LifeInsureCheckBox"
        Me.LifeInsureCheckBox.Size = New System.Drawing.Size(15, 24)
        Me.LifeInsureCheckBox.TabIndex = 132
        '
        'WaterCheckBox
        '
        Me.WaterCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Water", True))
        Me.WaterCheckBox.Location = New System.Drawing.Point(142, 197)
        Me.WaterCheckBox.Name = "WaterCheckBox"
        Me.WaterCheckBox.Size = New System.Drawing.Size(17, 24)
        Me.WaterCheckBox.TabIndex = 131
        '
        'ElectricityCheckBox
        '
        Me.ElectricityCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Electricity", True))
        Me.ElectricityCheckBox.Location = New System.Drawing.Point(142, 167)
        Me.ElectricityCheckBox.Name = "ElectricityCheckBox"
        Me.ElectricityCheckBox.Size = New System.Drawing.Size(15, 24)
        Me.ElectricityCheckBox.TabIndex = 110
        '
        'MedicalButton
        '
        Me.MedicalButton.Location = New System.Drawing.Point(291, 141)
        Me.MedicalButton.Name = "MedicalButton"
        Me.MedicalButton.Size = New System.Drawing.Size(16, 16)
        Me.MedicalButton.TabIndex = 130
        Me.MedicalButton.Text = "..."
        Me.MedicalButton.UseVisualStyleBackColor = True
        '
        'OccupierButton
        '
        Me.OccupierButton.Location = New System.Drawing.Point(160, 53)
        Me.OccupierButton.Name = "OccupierButton"
        Me.OccupierButton.Size = New System.Drawing.Size(16, 16)
        Me.OccupierButton.TabIndex = 128
        Me.OccupierButton.Text = "..."
        Me.OccupierButton.UseVisualStyleBackColor = True
        '
        'GardenerCheckBox
        '
        Me.GardenerCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Gardener", True))
        Me.GardenerCheckBox.Location = New System.Drawing.Point(437, 197)
        Me.GardenerCheckBox.Name = "GardenerCheckBox"
        Me.GardenerCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.GardenerCheckBox.TabIndex = 104
        '
        'TelephoneCheckBox
        '
        Me.TelephoneCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Telephone", True))
        Me.TelephoneCheckBox.Location = New System.Drawing.Point(273, 167)
        Me.TelephoneCheckBox.Name = "TelephoneCheckBox"
        Me.TelephoneCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.TelephoneCheckBox.TabIndex = 119
        '
        'HOSPButton
        '
        Me.HOSPButton.Location = New System.Drawing.Point(160, 81)
        Me.HOSPButton.Name = "HOSPButton"
        Me.HOSPButton.Size = New System.Drawing.Size(16, 16)
        Me.HOSPButton.TabIndex = 127
        Me.HOSPButton.Text = "..."
        Me.HOSPButton.UseVisualStyleBackColor = True
        '
        'PensionButton
        '
        Me.PensionButton.Location = New System.Drawing.Point(160, 111)
        Me.PensionButton.Name = "PensionButton"
        Me.PensionButton.Size = New System.Drawing.Size(16, 16)
        Me.PensionButton.TabIndex = 126
        Me.PensionButton.Text = "..."
        Me.PensionButton.UseVisualStyleBackColor = True
        '
        'CarButton
        '
        Me.CarButton.Location = New System.Drawing.Point(160, 141)
        Me.CarButton.Name = "CarButton"
        Me.CarButton.Size = New System.Drawing.Size(16, 16)
        Me.CarButton.TabIndex = 125
        Me.CarButton.Text = "..."
        Me.CarButton.UseVisualStyleBackColor = True
        '
        'FeesButton
        '
        Me.FeesButton.Location = New System.Drawing.Point(455, 141)
        Me.FeesButton.Name = "FeesButton"
        Me.FeesButton.Size = New System.Drawing.Size(16, 16)
        Me.FeesButton.TabIndex = 124
        Me.FeesButton.Text = "..."
        Me.FeesButton.UseVisualStyleBackColor = True
        '
        'FurnitureButton
        '
        Me.FurnitureButton.Location = New System.Drawing.Point(454, 111)
        Me.FurnitureButton.Name = "FurnitureButton"
        Me.FurnitureButton.Size = New System.Drawing.Size(16, 16)
        Me.FurnitureButton.TabIndex = 121
        Me.FurnitureButton.Text = "..."
        Me.FurnitureButton.UseVisualStyleBackColor = True
        '
        'HousingButton
        '
        Me.HousingButton.Location = New System.Drawing.Point(291, 111)
        Me.HousingButton.Name = "HousingButton"
        Me.HousingButton.Size = New System.Drawing.Size(16, 16)
        Me.HousingButton.TabIndex = 120
        Me.HousingButton.Text = "..."
        Me.HousingButton.UseVisualStyleBackColor = True
        '
        'HELBButton
        '
        Me.HELBButton.Location = New System.Drawing.Point(160, 23)
        Me.HELBButton.Name = "HELBButton"
        Me.HELBButton.Size = New System.Drawing.Size(16, 16)
        Me.HELBButton.TabIndex = 62
        Me.HELBButton.Text = "..."
        Me.HELBButton.UseVisualStyleBackColor = True
        '
        'PensionCheckBox
        '
        Me.PensionCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Pension", True))
        Me.PensionCheckBox.Location = New System.Drawing.Point(142, 107)
        Me.PensionCheckBox.Name = "PensionCheckBox"
        Me.PensionCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.PensionCheckBox.TabIndex = 117
        '
        'MedicalCheckBox
        '
        Me.MedicalCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Medical", True))
        Me.MedicalCheckBox.Location = New System.Drawing.Point(273, 137)
        Me.MedicalCheckBox.Name = "MedicalCheckBox"
        Me.MedicalCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.MedicalCheckBox.TabIndex = 116
        '
        'SchoolFeesCheckBox
        '
        Me.SchoolFeesCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "SchoolFees", True))
        Me.SchoolFeesCheckBox.Location = New System.Drawing.Point(437, 137)
        Me.SchoolFeesCheckBox.Name = "SchoolFeesCheckBox"
        Me.SchoolFeesCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.SchoolFeesCheckBox.TabIndex = 114
        '
        'FurnitureCheckBox
        '
        Me.FurnitureCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Furniture", True))
        Me.FurnitureCheckBox.Location = New System.Drawing.Point(437, 107)
        Me.FurnitureCheckBox.Name = "FurnitureCheckBox"
        Me.FurnitureCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.FurnitureCheckBox.TabIndex = 112
        '
        'HousingCheckBox
        '
        Me.HousingCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Housing", True))
        Me.HousingCheckBox.Location = New System.Drawing.Point(273, 107)
        Me.HousingCheckBox.Name = "HousingCheckBox"
        Me.HousingCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.HousingCheckBox.TabIndex = 108
        '
        'HousehelpCheckBox
        '
        Me.HousehelpCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Househelp", True))
        Me.HousehelpCheckBox.Location = New System.Drawing.Point(437, 167)
        Me.HousehelpCheckBox.Name = "HousehelpCheckBox"
        Me.HousehelpCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.HousehelpCheckBox.TabIndex = 106
        '
        'WatchmanCheckBox
        '
        Me.WatchmanCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Watchman", True))
        Me.WatchmanCheckBox.Location = New System.Drawing.Point(273, 197)
        Me.WatchmanCheckBox.Name = "WatchmanCheckBox"
        Me.WatchmanCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.WatchmanCheckBox.TabIndex = 102
        '
        'HOSPlanLabel
        '
        Me.HOSPlanLabel.AutoSize = True
        Me.HOSPlanLabel.Location = New System.Drawing.Point(6, 82)
        Me.HOSPlanLabel.Name = "HOSPlanLabel"
        Me.HOSPlanLabel.Size = New System.Drawing.Size(130, 13)
        Me.HOSPlanLabel.TabIndex = 39
        Me.HOSPlanLabel.Text = "Home Saving Plan (HOS):"
        '
        'HOSPlanCheckBox
        '
        Me.HOSPlanCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "HOSPlan", True))
        Me.HOSPlanCheckBox.Location = New System.Drawing.Point(142, 77)
        Me.HOSPlanCheckBox.Name = "HOSPlanCheckBox"
        Me.HOSPlanCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.HOSPlanCheckBox.TabIndex = 40
        '
        'CarCheckBox
        '
        Me.CarCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Car", True))
        Me.CarCheckBox.Location = New System.Drawing.Point(142, 137)
        Me.CarCheckBox.Name = "CarCheckBox"
        Me.CarCheckBox.Size = New System.Drawing.Size(15, 24)
        Me.CarCheckBox.TabIndex = 39
        '
        'HELBBeneficiaryCheckBox
        '
        Me.HELBBeneficiaryCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "HELBBeneficiary", True))
        Me.HELBBeneficiaryCheckBox.Location = New System.Drawing.Point(142, 19)
        Me.HELBBeneficiaryCheckBox.Name = "HELBBeneficiaryCheckBox"
        Me.HELBBeneficiaryCheckBox.Size = New System.Drawing.Size(14, 24)
        Me.HELBBeneficiaryCheckBox.TabIndex = 31
        '
        'NHIFNoTextBox
        '
        Me.NHIFNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "NHIFNo", True))
        Me.NHIFNoTextBox.Location = New System.Drawing.Point(332, 79)
        Me.NHIFNoTextBox.Name = "NHIFNoTextBox"
        Me.NHIFNoTextBox.Size = New System.Drawing.Size(138, 20)
        Me.NHIFNoTextBox.TabIndex = 49
        '
        'NSSFNoTextBox
        '
        Me.NSSFNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "NSSFNo", True))
        Me.NSSFNoTextBox.Location = New System.Drawing.Point(331, 51)
        Me.NSSFNoTextBox.Name = "NSSFNoTextBox"
        Me.NSSFNoTextBox.Size = New System.Drawing.Size(139, 20)
        Me.NSSFNoTextBox.TabIndex = 48
        '
        'FamilyTab
        '
        Me.FamilyTab.Controls.Add(Me.DependantButton)
        Me.FamilyTab.Controls.Add(Me.GroupBox11)
        Me.FamilyTab.Controls.Add(Me.GroupBox10)
        Me.FamilyTab.Controls.Add(Me.GroupBox9)
        Me.FamilyTab.Controls.Add(Me.GroupBox8)
        Me.FamilyTab.Controls.Add(Me.GroupBox7)
        Me.FamilyTab.Controls.Add(Me.PictureBox1)
        Me.FamilyTab.Location = New System.Drawing.Point(4, 22)
        Me.FamilyTab.Name = "FamilyTab"
        Me.FamilyTab.Padding = New System.Windows.Forms.Padding(3)
        Me.FamilyTab.Size = New System.Drawing.Size(576, 612)
        Me.FamilyTab.TabIndex = 2
        Me.FamilyTab.Text = "Dependants"
        Me.FamilyTab.UseVisualStyleBackColor = True
        '
        'DependantButton
        '
        Me.DependantButton.Location = New System.Drawing.Point(133, 461)
        Me.DependantButton.Name = "DependantButton"
        Me.DependantButton.Size = New System.Drawing.Size(138, 23)
        Me.DependantButton.TabIndex = 2
        Me.DependantButton.Text = "Add / View Dependants"
        Me.DependantButton.UseVisualStyleBackColor = True
        '
        'GroupBox11
        '
        Me.GroupBox11.Controls.Add(Me.Dependant4DateTimePicker)
        Me.GroupBox11.Controls.Add(Me.Label11)
        Me.GroupBox11.Controls.Add(Me.Dependant4FirstNameTextBox)
        Me.GroupBox11.Controls.Add(Me.Label12)
        Me.GroupBox11.Controls.Add(Me.Dependant4PictureBox)
        Me.GroupBox11.Location = New System.Drawing.Point(6, 370)
        Me.GroupBox11.Name = "GroupBox11"
        Me.GroupBox11.Size = New System.Drawing.Size(485, 85)
        Me.GroupBox11.TabIndex = 1
        Me.GroupBox11.TabStop = False
        Me.GroupBox11.Text = "4th Dependant"
        '
        'Dependant4DateTimePicker
        '
        Me.Dependant4DateTimePicker.Enabled = False
        Me.Dependant4DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.Dependant4DateTimePicker.Location = New System.Drawing.Point(96, 48)
        Me.Dependant4DateTimePicker.Name = "Dependant4DateTimePicker"
        Me.Dependant4DateTimePicker.Size = New System.Drawing.Size(197, 20)
        Me.Dependant4DateTimePicker.TabIndex = 11
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(18, 52)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(69, 13)
        Me.Label11.TabIndex = 10
        Me.Label11.Text = "Date of Birth:"
        '
        'Dependant4FirstNameTextBox
        '
        Me.Dependant4FirstNameTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.Dependant4FirstNameTextBox.Location = New System.Drawing.Point(96, 22)
        Me.Dependant4FirstNameTextBox.Name = "Dependant4FirstNameTextBox"
        Me.Dependant4FirstNameTextBox.ReadOnly = True
        Me.Dependant4FirstNameTextBox.Size = New System.Drawing.Size(197, 20)
        Me.Dependant4FirstNameTextBox.TabIndex = 9
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(18, 25)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(60, 13)
        Me.Label12.TabIndex = 8
        Me.Label12.Text = "First Name:"
        '
        'Dependant4PictureBox
        '
        Me.Dependant4PictureBox.Location = New System.Drawing.Point(414, 14)
        Me.Dependant4PictureBox.Name = "Dependant4PictureBox"
        Me.Dependant4PictureBox.Size = New System.Drawing.Size(65, 65)
        Me.Dependant4PictureBox.TabIndex = 2
        Me.Dependant4PictureBox.TabStop = False
        '
        'GroupBox10
        '
        Me.GroupBox10.Controls.Add(Me.Dependant3DateTimePicker)
        Me.GroupBox10.Controls.Add(Me.Label9)
        Me.GroupBox10.Controls.Add(Me.Dependant3FirstNameTextBox)
        Me.GroupBox10.Controls.Add(Me.Label10)
        Me.GroupBox10.Controls.Add(Me.Dependant3PictureBox)
        Me.GroupBox10.Location = New System.Drawing.Point(6, 279)
        Me.GroupBox10.Name = "GroupBox10"
        Me.GroupBox10.Size = New System.Drawing.Size(485, 85)
        Me.GroupBox10.TabIndex = 1
        Me.GroupBox10.TabStop = False
        Me.GroupBox10.Text = "3rd Dependant"
        '
        'Dependant3DateTimePicker
        '
        Me.Dependant3DateTimePicker.Enabled = False
        Me.Dependant3DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.Dependant3DateTimePicker.Location = New System.Drawing.Point(96, 47)
        Me.Dependant3DateTimePicker.Name = "Dependant3DateTimePicker"
        Me.Dependant3DateTimePicker.Size = New System.Drawing.Size(197, 20)
        Me.Dependant3DateTimePicker.TabIndex = 11
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(18, 51)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(69, 13)
        Me.Label9.TabIndex = 10
        Me.Label9.Text = "Date of Birth:"
        '
        'Dependant3FirstNameTextBox
        '
        Me.Dependant3FirstNameTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.Dependant3FirstNameTextBox.Location = New System.Drawing.Point(96, 21)
        Me.Dependant3FirstNameTextBox.Name = "Dependant3FirstNameTextBox"
        Me.Dependant3FirstNameTextBox.ReadOnly = True
        Me.Dependant3FirstNameTextBox.Size = New System.Drawing.Size(197, 20)
        Me.Dependant3FirstNameTextBox.TabIndex = 9
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(18, 24)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(60, 13)
        Me.Label10.TabIndex = 8
        Me.Label10.Text = "First Name:"
        '
        'Dependant3PictureBox
        '
        Me.Dependant3PictureBox.Location = New System.Drawing.Point(414, 14)
        Me.Dependant3PictureBox.Name = "Dependant3PictureBox"
        Me.Dependant3PictureBox.Size = New System.Drawing.Size(65, 65)
        Me.Dependant3PictureBox.TabIndex = 1
        Me.Dependant3PictureBox.TabStop = False
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.Dependant2DateTimePicker)
        Me.GroupBox9.Controls.Add(Me.Label7)
        Me.GroupBox9.Controls.Add(Me.Dependant2FirstNameTextBox)
        Me.GroupBox9.Controls.Add(Me.Label8)
        Me.GroupBox9.Controls.Add(Me.Dependant2PictureBox)
        Me.GroupBox9.Location = New System.Drawing.Point(8, 188)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(485, 85)
        Me.GroupBox9.TabIndex = 1
        Me.GroupBox9.TabStop = False
        Me.GroupBox9.Text = "2nd Dependant"
        '
        'Dependant2DateTimePicker
        '
        Me.Dependant2DateTimePicker.Enabled = False
        Me.Dependant2DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.Dependant2DateTimePicker.Location = New System.Drawing.Point(94, 49)
        Me.Dependant2DateTimePicker.Name = "Dependant2DateTimePicker"
        Me.Dependant2DateTimePicker.Size = New System.Drawing.Size(197, 20)
        Me.Dependant2DateTimePicker.TabIndex = 11
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(16, 53)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 13)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "Date of Birth:"
        '
        'Dependant2FirstNameTextBox
        '
        Me.Dependant2FirstNameTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.Dependant2FirstNameTextBox.Location = New System.Drawing.Point(94, 23)
        Me.Dependant2FirstNameTextBox.Name = "Dependant2FirstNameTextBox"
        Me.Dependant2FirstNameTextBox.ReadOnly = True
        Me.Dependant2FirstNameTextBox.Size = New System.Drawing.Size(197, 20)
        Me.Dependant2FirstNameTextBox.TabIndex = 9
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(16, 26)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(60, 13)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "First Name:"
        '
        'Dependant2PictureBox
        '
        Me.Dependant2PictureBox.Location = New System.Drawing.Point(414, 14)
        Me.Dependant2PictureBox.Name = "Dependant2PictureBox"
        Me.Dependant2PictureBox.Size = New System.Drawing.Size(65, 65)
        Me.Dependant2PictureBox.TabIndex = 2
        Me.Dependant2PictureBox.TabStop = False
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.Dependant1DateTimePicker)
        Me.GroupBox8.Controls.Add(Me.Label6)
        Me.GroupBox8.Controls.Add(Me.Dependant1FirstNameTextBox)
        Me.GroupBox8.Controls.Add(Me.Label5)
        Me.GroupBox8.Controls.Add(Me.Dependant1PictureBox)
        Me.GroupBox8.Location = New System.Drawing.Point(8, 97)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(485, 85)
        Me.GroupBox8.TabIndex = 1
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "1st Dependant"
        '
        'Dependant1DateTimePicker
        '
        Me.Dependant1DateTimePicker.Enabled = False
        Me.Dependant1DateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.Dependant1DateTimePicker.Location = New System.Drawing.Point(94, 50)
        Me.Dependant1DateTimePicker.Name = "Dependant1DateTimePicker"
        Me.Dependant1DateTimePicker.Size = New System.Drawing.Size(197, 20)
        Me.Dependant1DateTimePicker.TabIndex = 7
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(16, 54)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 13)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Date of Birth:"
        '
        'Dependant1FirstNameTextBox
        '
        Me.Dependant1FirstNameTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.Dependant1FirstNameTextBox.Location = New System.Drawing.Point(94, 24)
        Me.Dependant1FirstNameTextBox.Name = "Dependant1FirstNameTextBox"
        Me.Dependant1FirstNameTextBox.ReadOnly = True
        Me.Dependant1FirstNameTextBox.Size = New System.Drawing.Size(197, 20)
        Me.Dependant1FirstNameTextBox.TabIndex = 5
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(16, 27)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(60, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "First Name:"
        '
        'Dependant1PictureBox
        '
        Me.Dependant1PictureBox.Location = New System.Drawing.Point(414, 14)
        Me.Dependant1PictureBox.Name = "Dependant1PictureBox"
        Me.Dependant1PictureBox.Size = New System.Drawing.Size(65, 65)
        Me.Dependant1PictureBox.TabIndex = 3
        Me.Dependant1PictureBox.TabStop = False
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.SpouseDateTimePicker)
        Me.GroupBox7.Controls.Add(Me.Label13)
        Me.GroupBox7.Controls.Add(Me.SpouseFirstNameTextBox)
        Me.GroupBox7.Controls.Add(Me.Label14)
        Me.GroupBox7.Controls.Add(Me.SpousePictureBox)
        Me.GroupBox7.Location = New System.Drawing.Point(8, 6)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(485, 85)
        Me.GroupBox7.TabIndex = 0
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Spouse"
        '
        'SpouseDateTimePicker
        '
        Me.SpouseDateTimePicker.Enabled = False
        Me.SpouseDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.SpouseDateTimePicker.Location = New System.Drawing.Point(94, 45)
        Me.SpouseDateTimePicker.Name = "SpouseDateTimePicker"
        Me.SpouseDateTimePicker.Size = New System.Drawing.Size(197, 20)
        Me.SpouseDateTimePicker.TabIndex = 11
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(16, 49)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(69, 13)
        Me.Label13.TabIndex = 10
        Me.Label13.Text = "Date of Birth:"
        '
        'SpouseFirstNameTextBox
        '
        Me.SpouseFirstNameTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.SpouseFirstNameTextBox.Location = New System.Drawing.Point(94, 19)
        Me.SpouseFirstNameTextBox.Name = "SpouseFirstNameTextBox"
        Me.SpouseFirstNameTextBox.ReadOnly = True
        Me.SpouseFirstNameTextBox.Size = New System.Drawing.Size(197, 20)
        Me.SpouseFirstNameTextBox.TabIndex = 9
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(16, 22)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(60, 13)
        Me.Label14.TabIndex = 8
        Me.Label14.Text = "First Name:"
        '
        'SpousePictureBox
        '
        Me.SpousePictureBox.Location = New System.Drawing.Point(414, 14)
        Me.SpousePictureBox.Name = "SpousePictureBox"
        Me.SpousePictureBox.Size = New System.Drawing.Size(65, 65)
        Me.SpousePictureBox.TabIndex = 0
        Me.SpousePictureBox.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.DataBindings.Add(New System.Windows.Forms.Binding("Image", Me.DependantLoadBindingSource, "Photo", True))
        Me.PictureBox1.Location = New System.Drawing.Point(325, 111)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(65, 65)
        Me.PictureBox1.TabIndex = 8
        Me.PictureBox1.TabStop = False
        '
        'DocumentsTab
        '
        Me.DocumentsTab.Controls.Add(Me.PhotosGroupBox)
        Me.DocumentsTab.Location = New System.Drawing.Point(4, 22)
        Me.DocumentsTab.Name = "DocumentsTab"
        Me.DocumentsTab.Padding = New System.Windows.Forms.Padding(3)
        Me.DocumentsTab.Size = New System.Drawing.Size(576, 612)
        Me.DocumentsTab.TabIndex = 3
        Me.DocumentsTab.Text = "Documents"
        Me.DocumentsTab.UseVisualStyleBackColor = True
        '
        'PhotosGroupBox
        '
        Me.PhotosGroupBox.Controls.Add(Me.FileListBox)
        Me.PhotosGroupBox.Controls.Add(Me.FilePictureBox)
        Me.PhotosGroupBox.Controls.Add(Me.DelFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.PrintFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.EmailFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.RenameFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.AddFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.EnlargeButton)
        Me.PhotosGroupBox.Controls.Add(Me.BackPlayButton)
        Me.PhotosGroupBox.Controls.Add(Me.StopButton)
        Me.PhotosGroupBox.Controls.Add(Me.MoveButton)
        Me.PhotosGroupBox.Controls.Add(Me.PlayButton)
        Me.PhotosGroupBox.Location = New System.Drawing.Point(6, 6)
        Me.PhotosGroupBox.Name = "PhotosGroupBox"
        Me.PhotosGroupBox.Size = New System.Drawing.Size(352, 176)
        Me.PhotosGroupBox.TabIndex = 271
        Me.PhotosGroupBox.TabStop = False
        Me.PhotosGroupBox.Text = "Documents"
        '
        'FileListBox
        '
        Me.FileListBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmployeeBindingSource, "AttachedDocuments", True))
        Me.FileListBox.FormattingEnabled = True
        Me.FileListBox.Location = New System.Drawing.Point(6, 19)
        Me.FileListBox.Name = "FileListBox"
        Me.FileListBox.Size = New System.Drawing.Size(163, 121)
        Me.FileListBox.TabIndex = 271
        '
        'FilePictureBox
        '
        Me.FilePictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FilePictureBox.Location = New System.Drawing.Point(175, 19)
        Me.FilePictureBox.Name = "FilePictureBox"
        Me.FilePictureBox.Size = New System.Drawing.Size(162, 121)
        Me.FilePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.FilePictureBox.TabIndex = 282
        Me.FilePictureBox.TabStop = False
        '
        'DelFileButton
        '
        Me.DelFileButton.Location = New System.Drawing.Point(141, 147)
        Me.DelFileButton.Name = "DelFileButton"
        Me.DelFileButton.Size = New System.Drawing.Size(28, 23)
        Me.DelFileButton.TabIndex = 276
        Me.DelFileButton.UseVisualStyleBackColor = True
        '
        'PrintFileButton
        '
        Me.PrintFileButton.Location = New System.Drawing.Point(108, 146)
        Me.PrintFileButton.Name = "PrintFileButton"
        Me.PrintFileButton.Size = New System.Drawing.Size(28, 23)
        Me.PrintFileButton.TabIndex = 275
        Me.PrintFileButton.UseVisualStyleBackColor = True
        '
        'EmailFileButton
        '
        Me.EmailFileButton.Location = New System.Drawing.Point(74, 146)
        Me.EmailFileButton.Name = "EmailFileButton"
        Me.EmailFileButton.Size = New System.Drawing.Size(28, 23)
        Me.EmailFileButton.TabIndex = 274
        Me.EmailFileButton.UseVisualStyleBackColor = True
        '
        'RenameFileButton
        '
        Me.RenameFileButton.Location = New System.Drawing.Point(40, 146)
        Me.RenameFileButton.Name = "RenameFileButton"
        Me.RenameFileButton.Size = New System.Drawing.Size(28, 23)
        Me.RenameFileButton.TabIndex = 273
        Me.RenameFileButton.UseVisualStyleBackColor = True
        '
        'AddFileButton
        '
        Me.AddFileButton.Location = New System.Drawing.Point(6, 146)
        Me.AddFileButton.Name = "AddFileButton"
        Me.AddFileButton.Size = New System.Drawing.Size(28, 23)
        Me.AddFileButton.TabIndex = 272
        Me.AddFileButton.UseVisualStyleBackColor = True
        '
        'EnlargeButton
        '
        Me.EnlargeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.EnlargeButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnlargeButton.Location = New System.Drawing.Point(312, 146)
        Me.EnlargeButton.Name = "EnlargeButton"
        Me.EnlargeButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeButton.TabIndex = 281
        Me.EnlargeButton.UseVisualStyleBackColor = True
        '
        'BackPlayButton
        '
        Me.BackPlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackPlayButton.Location = New System.Drawing.Point(209, 146)
        Me.BackPlayButton.Name = "BackPlayButton"
        Me.BackPlayButton.Size = New System.Drawing.Size(34, 23)
        Me.BackPlayButton.TabIndex = 278
        Me.BackPlayButton.UseVisualStyleBackColor = True
        '
        'StopButton
        '
        Me.StopButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.StopButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopButton.Location = New System.Drawing.Point(245, 146)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(25, 23)
        Me.StopButton.TabIndex = 279
        Me.StopButton.UseVisualStyleBackColor = True
        '
        'MoveButton
        '
        Me.MoveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MoveButton.Location = New System.Drawing.Point(175, 146)
        Me.MoveButton.Name = "MoveButton"
        Me.MoveButton.Size = New System.Drawing.Size(25, 23)
        Me.MoveButton.TabIndex = 277
        Me.MoveButton.UseVisualStyleBackColor = True
        '
        'PlayButton
        '
        Me.PlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlayButton.Location = New System.Drawing.Point(270, 146)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(34, 23)
        Me.PlayButton.TabIndex = 280
        Me.PlayButton.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(112, 641)
        Me.Panel1.TabIndex = 60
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
        Me.SplitContainer2.Panel1.AutoScroll = True
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(108, 637)
        Me.SplitContainer2.SplitterDistance = 561
        Me.SplitContainer2.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(17, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(67, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(23, 155)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 54
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(17, 39)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(67, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        '
        'DesignationsBindingSource
        '
        Me.DesignationsBindingSource.DataMember = "Designations"
        Me.DesignationsBindingSource.DataSource = Me.MyDataSet
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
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
        Me.TableAdapterManager.DepartmentTableAdapter = Me.DepartmentTableAdapter
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DesignationsTableAdapter = Nothing
        Me.TableAdapterManager.DocumentsTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailCredentialsTableAdapter = Nothing
        Me.TableAdapterManager.EmailTableAdapter = Nothing
        Me.TableAdapterManager.EmpAllowancesTableAdapter = Nothing
        Me.TableAdapterManager.EmpAllowTypeTableAdapter = Nothing
        Me.TableAdapterManager.EmpCarTableAdapter = Me.EmpCarTableAdapter
        Me.TableAdapterManager.EmpCategoryTableAdapter = Nothing
        Me.TableAdapterManager.EmpDeductionsTableAdapter = Nothing
        Me.TableAdapterManager.EmpDependantTableAdapter = Me.EmpDependantTableAdapter
        Me.TableAdapterManager.EmpEducInsureTableAdapter = Me.EmpEducInsureTableAdapter
        Me.TableAdapterManager.EmpFeesTableAdapter = Me.EmpFeesTableAdapter
        Me.TableAdapterManager.EmpFurnitureTableAdapter = Me.EmpFurnitureTableAdapter
        Me.TableAdapterManager.EmpHELBTableAdapter = Nothing
        Me.TableAdapterManager.EmpHOSPTableAdapter = Nothing
        Me.TableAdapterManager.EmpHousingTableAdapter = Me.EmpHousingTableAdapter
        Me.TableAdapterManager.EmpIntRateTableAdapter = Nothing
        Me.TableAdapterManager.EmpLeaveDaysTableAdapter = Nothing
        Me.TableAdapterManager.EmpLeaveTableAdapter = Nothing
        Me.TableAdapterManager.EmpLifeInsureTableAdapter = Me.EmpLifeInsureTableAdapter
        Me.TableAdapterManager.EmpLoanTableAdapter = Me.EmpLoanTableAdapter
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
        Me.TableAdapterManager.EmpPensionTableAdapter = Me.EmpPensionTableAdapter
        Me.TableAdapterManager.EmpRegisterTableAdapter = Nothing
        Me.TableAdapterManager.EmpSACCOTableAdapter = Me.EmpSACCOTableAdapter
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
        Me.TableAdapterManager.PayrollMonthTableAdapter = Me.PayrollMonthTableAdapter
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Me.PayrollYearTableAdapter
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
        Me.TableAdapterManager.ProjectTableAdapter = Me.ProjectTableAdapter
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
        'MyToolTip
        '
        Me.MyToolTip.ForeColor = System.Drawing.Color.Red
        '
        'DesignationsTableAdapter
        '
        Me.DesignationsTableAdapter.ClearBeforeFill = True
        '
        'PayGradesBindingSource
        '
        Me.PayGradesBindingSource.DataMember = "PayGrades"
        Me.PayGradesBindingSource.DataSource = Me.MyDataSet
        '
        'PayGradesTableAdapter
        '
        Me.PayGradesTableAdapter.ClearBeforeFill = True
        '
        'BranchesBindingSource
        '
        Me.BranchesBindingSource.DataMember = "Branches"
        Me.BranchesBindingSource.DataSource = Me.MyDataSet
        '
        'BranchesTableAdapter
        '
        Me.BranchesTableAdapter.ClearBeforeFill = True
        '
        'EmploymentStatusBindingSource
        '
        Me.EmploymentStatusBindingSource.DataMember = "EmploymentStatus"
        Me.EmploymentStatusBindingSource.DataSource = Me.MyDataSet
        '
        'EmploymentStatusTableAdapter
        '
        Me.EmploymentStatusTableAdapter.ClearBeforeFill = True
        '
        'Timer
        '
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'EmployeeDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(704, 641)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(720, 680)
        Me.MinimumSize = New System.Drawing.Size(720, 680)
        Me.Name = "EmployeeDialog"
        Me.Text = "Pastoral/Church Leaders Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DependantLoadBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpHousingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpCarBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpFeesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpFurnitureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpSACCOBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLifeInsureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpEducInsureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLoanBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPensionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.EmployeeTabControl.ResumeLayout(False)
        Me.EmployeeDetailTab.ResumeLayout(False)
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.PayrollInfoTab.ResumeLayout(False)
        Me.GroupBox12.ResumeLayout(False)
        Me.GroupBox12.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.FamilyTab.ResumeLayout(False)
        Me.GroupBox11.ResumeLayout(False)
        Me.GroupBox11.PerformLayout()
        CType(Me.Dependant4PictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox10.ResumeLayout(False)
        Me.GroupBox10.PerformLayout()
        CType(Me.Dependant3PictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox9.ResumeLayout(False)
        Me.GroupBox9.PerformLayout()
        CType(Me.Dependant2PictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        CType(Me.Dependant1PictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        CType(Me.SpousePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DocumentsTab.ResumeLayout(False)
        Me.PhotosGroupBox.ResumeLayout(False)
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayGradesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmploymentStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DependantLoadBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents EmpHousingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpCarBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpFeesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpFurnitureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpSACCOBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLifeInsureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpEducInsureBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLoanBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPensionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpDependantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents DepartmentTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents EmpDependantTableAdapter As MainDataSetTableAdapters.EmpDependantTableAdapter
    Friend WithEvents ProjectTableAdapter As MainDataSetTableAdapters.ProjectTableAdapter
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents EmpHousingTableAdapter As MainDataSetTableAdapters.EmpHousingTableAdapter
    Friend WithEvents EmpCarTableAdapter As MainDataSetTableAdapters.EmpCarTableAdapter
    Friend WithEvents EmpFeesTableAdapter As MainDataSetTableAdapters.EmpFeesTableAdapter
    Friend WithEvents EmpFurnitureTableAdapter As MainDataSetTableAdapters.EmpFurnitureTableAdapter
    Friend WithEvents EmpSACCOTableAdapter As MainDataSetTableAdapters.EmpSACCOTableAdapter
    Friend WithEvents EmpLifeInsureTableAdapter As MainDataSetTableAdapters.EmpLifeInsureTableAdapter
    Friend WithEvents EmpEducInsureTableAdapter As MainDataSetTableAdapters.EmpEducInsureTableAdapter
    Friend WithEvents EmpLoanTableAdapter As MainDataSetTableAdapters.EmpLoanTableAdapter
    Friend WithEvents EmpPensionTableAdapter As MainDataSetTableAdapters.EmpPensionTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents EmployeeTabControl As System.Windows.Forms.TabControl
    Friend WithEvents EmployeeDetailTab As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents ResidenceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateOfBirthDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents NextEmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NextPhoneTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NextofKinTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents DeptButton As System.Windows.Forms.Button
    Friend WithEvents RetiredCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DeptIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DateEndingDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateEmployedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents IDNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TitleIDButton As System.Windows.Forms.Button
    Friend WithEvents BankTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BankAcNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PINNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PayrollInfoTab As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents TelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MobileTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ExtensionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents AgriculturalCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents OtherEmploymentCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents OtherDirectorCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents FullTimeDirectorCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EducInsureButton As System.Windows.Forms.Button
    Friend WithEvents HomeOwnerCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SaccoButton As System.Windows.Forms.Button
    Friend WithEvents LoanButton As System.Windows.Forms.Button
    Friend WithEvents SaccoCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LoanCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LifeInsureButton As System.Windows.Forms.Button
    Friend WithEvents EducInsureCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LifeInsureCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents WaterCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ElectricityCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents MedicalButton As System.Windows.Forms.Button
    Friend WithEvents OccupierButton As System.Windows.Forms.Button
    Friend WithEvents GardenerCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TelephoneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents HOSPButton As System.Windows.Forms.Button
    Friend WithEvents PensionButton As System.Windows.Forms.Button
    Friend WithEvents CarButton As System.Windows.Forms.Button
    Friend WithEvents FeesButton As System.Windows.Forms.Button
    Friend WithEvents FurnitureButton As System.Windows.Forms.Button
    Friend WithEvents HousingButton As System.Windows.Forms.Button
    Friend WithEvents HELBButton As System.Windows.Forms.Button
    Friend WithEvents PensionCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents MedicalCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SchoolFeesCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents FurnitureCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents HousingCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents HousehelpCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents WatchmanCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents HOSPlanLabel As System.Windows.Forms.Label
    Friend WithEvents HOSPlanCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CarCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents HELBBeneficiaryCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents NHIFNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NSSFNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FamilyTab As System.Windows.Forms.TabPage
    Friend WithEvents DependantButton As System.Windows.Forms.Button
    Friend WithEvents GroupBox11 As System.Windows.Forms.GroupBox
    Friend WithEvents Dependant4DateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Dependant4FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Dependant4PictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox10 As System.Windows.Forms.GroupBox
    Friend WithEvents Dependant3DateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Dependant3FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Dependant3PictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox9 As System.Windows.Forms.GroupBox
    Friend WithEvents Dependant2DateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Dependant2FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Dependant2PictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents Dependant1DateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Dependant1FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Dependant1PictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents SpouseDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents SpouseFirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents SpousePictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents DateEndingCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox12 As System.Windows.Forms.GroupBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents CheckBox2 As System.Windows.Forms.CheckBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
    Friend WithEvents EmpNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyToolTip As System.Windows.Forms.ToolTip
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents EmpStatusIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpStatusEditBtn As System.Windows.Forms.Button
    Friend WithEvents PayGrdEditBtn As System.Windows.Forms.Button
    Friend WithEvents BranchEditBtn As System.Windows.Forms.Button
    Friend WithEvents PayGrdIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents BranchIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DesignationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DesignationsTableAdapter As ChurchManagement.MainDataSetTableAdapters.DesignationsTableAdapter
    Friend WithEvents PayGradesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayGradesTableAdapter As ChurchManagement.MainDataSetTableAdapters.PayGradesTableAdapter
    Friend WithEvents BranchesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BranchesTableAdapter As ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter
    Friend WithEvents DocumentsTab As System.Windows.Forms.TabPage
    Friend WithEvents EmploymentStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmploymentStatusTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmploymentStatusTableAdapter
    Friend WithEvents PhotosGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents FileListBox As System.Windows.Forms.ListBox
    Friend WithEvents FilePictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents DelFileButton As System.Windows.Forms.Button
    Friend WithEvents PrintFileButton As System.Windows.Forms.Button
    Friend WithEvents EmailFileButton As System.Windows.Forms.Button
    Friend WithEvents RenameFileButton As System.Windows.Forms.Button
    Friend WithEvents AddFileButton As System.Windows.Forms.Button
    Friend WithEvents EnlargeButton As System.Windows.Forms.Button
    Friend WithEvents BackPlayButton As System.Windows.Forms.Button
    Friend WithEvents StopButton As System.Windows.Forms.Button
    Friend WithEvents MoveButton As System.Windows.Forms.Button
    Friend WithEvents PlayButton As System.Windows.Forms.Button
    Friend WithEvents Timer As System.Windows.Forms.Timer
    Friend WithEvents LoadTimer As System.Windows.Forms.Timer
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents DesigEditBtn As System.Windows.Forms.Button
    Friend WithEvents DesigIDComboBox As System.Windows.Forms.ComboBox
End Class
