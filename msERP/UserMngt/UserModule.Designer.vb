<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserModules
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim RoleIDLabel As System.Windows.Forms.Label
        Dim CompanyInfoLabel As System.Windows.Forms.Label
        Dim BankingLabel As System.Windows.Forms.Label
        Dim LandlordLabel As System.Windows.Forms.Label
        Dim PropertyLabel As System.Windows.Forms.Label
        Dim UnitLabel As System.Windows.Forms.Label
        Me.Supplier_Adm = New System.Windows.Forms.CheckBox()
        Me.Unit_Adm = New System.Windows.Forms.CheckBox()
        Me.Tenant_Adm = New System.Windows.Forms.CheckBox()
        Me.Property_Adm = New System.Windows.Forms.CheckBox()
        Me.ModulesGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.Landlord_Anon = New System.Windows.Forms.CheckBox()
        Me.Landlord_User = New System.Windows.Forms.CheckBox()
        Me.Landlord_Sup = New System.Windows.Forms.CheckBox()
        Me.Landlord_Adm = New System.Windows.Forms.CheckBox()
        Me.Supplier_Anon = New System.Windows.Forms.CheckBox()
        Me.Supplier_User = New System.Windows.Forms.CheckBox()
        Me.Supplier_Sup = New System.Windows.Forms.CheckBox()
        Me.Unit_Anon = New System.Windows.Forms.CheckBox()
        Me.Unit_User = New System.Windows.Forms.CheckBox()
        Me.Unit_Sup = New System.Windows.Forms.CheckBox()
        Me.Tenant_Anon = New System.Windows.Forms.CheckBox()
        Me.Tenant_User = New System.Windows.Forms.CheckBox()
        Me.Tenant_Sup = New System.Windows.Forms.CheckBox()
        Me.Property_Sup = New System.Windows.Forms.CheckBox()
        Me.Property_Anon = New System.Windows.Forms.CheckBox()
        Me.Property_User = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DefaultsButton = New System.Windows.Forms.Button()
        Me.ResetButton = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.UserModulesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.myDataSet = New MainDataSet()
        Me.TableAdapterManager = New MainDataSetTableAdapters.TableAdapterManager()
        Me.UserModulesTableAdapter = New MainDataSetTableAdapters.UserModulesTableAdapter()
        RoleIDLabel = New System.Windows.Forms.Label()
        CompanyInfoLabel = New System.Windows.Forms.Label()
        BankingLabel = New System.Windows.Forms.Label()
        LandlordLabel = New System.Windows.Forms.Label()
        PropertyLabel = New System.Windows.Forms.Label()
        UnitLabel = New System.Windows.Forms.Label()
        Me.ModulesGroupBox.SuspendLayout()
        Me.TableLayoutPanel.SuspendLayout()
        CType(Me.UserModulesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RoleIDLabel
        '
        RoleIDLabel.AutoSize = True
        RoleIDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        RoleIDLabel.Location = New System.Drawing.Point(35, 68)
        RoleIDLabel.Name = "RoleIDLabel"
        RoleIDLabel.Size = New System.Drawing.Size(58, 13)
        RoleIDLabel.TabIndex = 3
        RoleIDLabel.Text = "Modules:"
        '
        'CompanyInfoLabel
        '
        CompanyInfoLabel.AutoSize = True
        CompanyInfoLabel.Location = New System.Drawing.Point(35, 94)
        CompanyInfoLabel.Name = "CompanyInfoLabel"
        CompanyInfoLabel.Size = New System.Drawing.Size(51, 13)
        CompanyInfoLabel.TabIndex = 5
        CompanyInfoLabel.Text = "Landlord:"
        '
        'BankingLabel
        '
        BankingLabel.AutoSize = True
        BankingLabel.Location = New System.Drawing.Point(35, 121)
        BankingLabel.Name = "BankingLabel"
        BankingLabel.Size = New System.Drawing.Size(49, 13)
        BankingLabel.TabIndex = 7
        BankingLabel.Text = "Property:"
        '
        'LandlordLabel
        '
        LandlordLabel.AutoSize = True
        LandlordLabel.Location = New System.Drawing.Point(35, 148)
        LandlordLabel.Name = "LandlordLabel"
        LandlordLabel.Size = New System.Drawing.Size(29, 13)
        LandlordLabel.TabIndex = 9
        LandlordLabel.Text = "Unit:"
        '
        'PropertyLabel
        '
        PropertyLabel.AutoSize = True
        PropertyLabel.Location = New System.Drawing.Point(35, 175)
        PropertyLabel.Name = "PropertyLabel"
        PropertyLabel.Size = New System.Drawing.Size(44, 13)
        PropertyLabel.TabIndex = 11
        PropertyLabel.Text = "Tenant:"
        '
        'UnitLabel
        '
        UnitLabel.AutoSize = True
        UnitLabel.Location = New System.Drawing.Point(35, 202)
        UnitLabel.Name = "UnitLabel"
        UnitLabel.Size = New System.Drawing.Size(48, 13)
        UnitLabel.TabIndex = 13
        UnitLabel.Text = "Supplier:"
        '
        'Supplier_Adm
        '
        Me.Supplier_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Supplier_Adm.Location = New System.Drawing.Point(31, 113)
        Me.Supplier_Adm.Name = "Supplier_Adm"
        Me.Supplier_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Supplier_Adm.TabIndex = 54
        '
        'Unit_Adm
        '
        Me.Unit_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Unit_Adm.Location = New System.Drawing.Point(31, 86)
        Me.Unit_Adm.Name = "Unit_Adm"
        Me.Unit_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Unit_Adm.TabIndex = 53
        '
        'Tenant_Adm
        '
        Me.Tenant_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Tenant_Adm.Location = New System.Drawing.Point(31, 59)
        Me.Tenant_Adm.Name = "Tenant_Adm"
        Me.Tenant_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Tenant_Adm.TabIndex = 52
        '
        'Property_Adm
        '
        Me.Property_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Property_Adm.Location = New System.Drawing.Point(31, 32)
        Me.Property_Adm.Name = "Property_Adm"
        Me.Property_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Property_Adm.TabIndex = 51
        '
        'ModulesGroupBox
        '
        Me.ModulesGroupBox.BackColor = System.Drawing.SystemColors.Info
        Me.ModulesGroupBox.Controls.Add(Me.Label9)
        Me.ModulesGroupBox.Controls.Add(Me.Label8)
        Me.ModulesGroupBox.Controls.Add(Me.TableLayoutPanel)
        Me.ModulesGroupBox.Controls.Add(Me.Label7)
        Me.ModulesGroupBox.Controls.Add(Me.DefaultsButton)
        Me.ModulesGroupBox.Controls.Add(Me.ResetButton)
        Me.ModulesGroupBox.Controls.Add(Me.TextBox1)
        Me.ModulesGroupBox.Controls.Add(Me.Label5)
        Me.ModulesGroupBox.Controls.Add(Me.Label6)
        Me.ModulesGroupBox.Controls.Add(RoleIDLabel)
        Me.ModulesGroupBox.Controls.Add(UnitLabel)
        Me.ModulesGroupBox.Controls.Add(PropertyLabel)
        Me.ModulesGroupBox.Controls.Add(LandlordLabel)
        Me.ModulesGroupBox.Controls.Add(BankingLabel)
        Me.ModulesGroupBox.Controls.Add(CompanyInfoLabel)
        Me.ModulesGroupBox.Location = New System.Drawing.Point(20, 10)
        Me.ModulesGroupBox.Name = "ModulesGroupBox"
        Me.ModulesGroupBox.Size = New System.Drawing.Size(500, 410)
        Me.ModulesGroupBox.TabIndex = 48
        Me.ModulesGroupBox.TabStop = False
        Me.ModulesGroupBox.Text = "Application Modules"
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(394, 68)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(62, 13)
        Me.Label9.TabIndex = 52
        Me.Label9.Text = "Anonymous"
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(332, 68)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(29, 13)
        Me.Label8.TabIndex = 51
        Me.Label8.Text = "User"
        '
        'TableLayoutPanel
        '
        Me.TableLayoutPanel.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Inset
        Me.TableLayoutPanel.ColumnCount = 4
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 87.0!))
        Me.TableLayoutPanel.Controls.Add(Me.Landlord_Anon, 3, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Landlord_User, 2, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Landlord_Sup, 1, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Landlord_Adm, 0, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Supplier_Adm, 0, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Supplier_Anon, 3, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Supplier_User, 2, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Supplier_Sup, 1, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Unit_Adm, 0, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Unit_Anon, 3, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Unit_User, 2, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Unit_Sup, 1, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Tenant_Adm, 0, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Tenant_Anon, 3, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Tenant_User, 2, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Tenant_Sup, 1, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Property_Adm, 0, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Property_Sup, 1, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Property_Anon, 3, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Property_User, 2, 1)
        Me.TableLayoutPanel.Location = New System.Drawing.Point(154, 88)
        Me.TableLayoutPanel.Name = "TableLayoutPanel"
        Me.TableLayoutPanel.RowCount = 5
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.Size = New System.Drawing.Size(312, 135)
        Me.TableLayoutPanel.TabIndex = 59
        '
        'Landlord_Anon
        '
        Me.Landlord_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Landlord_Anon.Location = New System.Drawing.Point(268, 7)
        Me.Landlord_Anon.Name = "Landlord_Anon"
        Me.Landlord_Anon.Size = New System.Drawing.Size(17, 15)
        Me.Landlord_Anon.TabIndex = 6
        '
        'Landlord_User
        '
        Me.Landlord_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Landlord_User.Location = New System.Drawing.Point(185, 7)
        Me.Landlord_User.Name = "Landlord_User"
        Me.Landlord_User.Size = New System.Drawing.Size(17, 15)
        Me.Landlord_User.TabIndex = 6
        '
        'Landlord_Sup
        '
        Me.Landlord_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Landlord_Sup.Location = New System.Drawing.Point(109, 7)
        Me.Landlord_Sup.Name = "Landlord_Sup"
        Me.Landlord_Sup.Size = New System.Drawing.Size(15, 15)
        Me.Landlord_Sup.TabIndex = 6
        Me.Landlord_Sup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Landlord_Adm
        '
        Me.Landlord_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Landlord_Adm.Location = New System.Drawing.Point(32, 7)
        Me.Landlord_Adm.Name = "Landlord_Adm"
        Me.Landlord_Adm.Size = New System.Drawing.Size(14, 15)
        Me.Landlord_Adm.TabIndex = 50
        '
        'Supplier_Anon
        '
        Me.Supplier_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Supplier_Anon.Location = New System.Drawing.Point(268, 113)
        Me.Supplier_Anon.Name = "Supplier_Anon"
        Me.Supplier_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Supplier_Anon.TabIndex = 14
        '
        'Supplier_User
        '
        Me.Supplier_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Supplier_User.Location = New System.Drawing.Point(185, 113)
        Me.Supplier_User.Name = "Supplier_User"
        Me.Supplier_User.Size = New System.Drawing.Size(17, 19)
        Me.Supplier_User.TabIndex = 14
        '
        'Supplier_Sup
        '
        Me.Supplier_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Supplier_Sup.Location = New System.Drawing.Point(108, 113)
        Me.Supplier_Sup.Name = "Supplier_Sup"
        Me.Supplier_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Supplier_Sup.TabIndex = 14
        '
        'Unit_Anon
        '
        Me.Unit_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Unit_Anon.Location = New System.Drawing.Point(268, 86)
        Me.Unit_Anon.Name = "Unit_Anon"
        Me.Unit_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Unit_Anon.TabIndex = 12
        '
        'Unit_User
        '
        Me.Unit_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Unit_User.Location = New System.Drawing.Point(185, 86)
        Me.Unit_User.Name = "Unit_User"
        Me.Unit_User.Size = New System.Drawing.Size(17, 19)
        Me.Unit_User.TabIndex = 12
        '
        'Unit_Sup
        '
        Me.Unit_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Unit_Sup.Location = New System.Drawing.Point(108, 86)
        Me.Unit_Sup.Name = "Unit_Sup"
        Me.Unit_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Unit_Sup.TabIndex = 12
        '
        'Tenant_Anon
        '
        Me.Tenant_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Tenant_Anon.Location = New System.Drawing.Point(268, 59)
        Me.Tenant_Anon.Name = "Tenant_Anon"
        Me.Tenant_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Tenant_Anon.TabIndex = 10
        '
        'Tenant_User
        '
        Me.Tenant_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Tenant_User.Location = New System.Drawing.Point(185, 59)
        Me.Tenant_User.Name = "Tenant_User"
        Me.Tenant_User.Size = New System.Drawing.Size(17, 19)
        Me.Tenant_User.TabIndex = 10
        '
        'Tenant_Sup
        '
        Me.Tenant_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Tenant_Sup.Location = New System.Drawing.Point(108, 59)
        Me.Tenant_Sup.Name = "Tenant_Sup"
        Me.Tenant_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Tenant_Sup.TabIndex = 10
        '
        'Property_Sup
        '
        Me.Property_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Property_Sup.Location = New System.Drawing.Point(108, 32)
        Me.Property_Sup.Name = "Property_Sup"
        Me.Property_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Property_Sup.TabIndex = 8
        '
        'Property_Anon
        '
        Me.Property_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Property_Anon.Location = New System.Drawing.Point(268, 32)
        Me.Property_Anon.Name = "Property_Anon"
        Me.Property_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Property_Anon.TabIndex = 8
        '
        'Property_User
        '
        Me.Property_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Property_User.Location = New System.Drawing.Point(185, 32)
        Me.Property_User.Name = "Property_User"
        Me.Property_User.Size = New System.Drawing.Size(17, 19)
        Me.Property_User.TabIndex = 8
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(240, 68)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(60, 13)
        Me.Label7.TabIndex = 50
        Me.Label7.Text = "Super User"
        '
        'DefaultsButton
        '
        Me.DefaultsButton.Location = New System.Drawing.Point(322, 339)
        Me.DefaultsButton.Name = "DefaultsButton"
        Me.DefaultsButton.Size = New System.Drawing.Size(69, 23)
        Me.DefaultsButton.TabIndex = 53
        Me.DefaultsButton.Text = "&Defaults"
        Me.DefaultsButton.UseVisualStyleBackColor = True
        '
        'ResetButton
        '
        Me.ResetButton.Location = New System.Drawing.Point(397, 339)
        Me.ResetButton.Name = "ResetButton"
        Me.ResetButton.Size = New System.Drawing.Size(69, 23)
        Me.ResetButton.TabIndex = 52
        Me.ResetButton.Text = "&Reset"
        Me.ResetButton.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(154, 17)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(312, 37)
        Me.TextBox1.TabIndex = 51
        Me.TextBox1.Text = "Tick if the user group can access this module. Note that the functions after acce" & _
            "ss are set separately"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(-3, 167)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(0, 13)
        Me.Label5.TabIndex = 50
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(160, 68)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 13)
        Me.Label6.TabIndex = 58
        Me.Label6.Text = "Administrator"
        '
        'UserModulesBindingSource
        '
        Me.UserModulesBindingSource.DataMember = "UserModules"
        Me.UserModulesBindingSource.DataSource = Me.myDataSet
        '
        'myDataSet
        '
        Me.myDataSet.DataSetName = "mainDataSet"
        Me.myDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AdvancesTableAdapter = Nothing
        Me.TableAdapterManager.AnnDetailsTableAdapter = Nothing
        Me.TableAdapterManager.AnniversaryTableAdapter = Nothing
        Me.TableAdapterManager.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.ConstantTableAdapter = Nothing
        Me.TableAdapterManager.CountryTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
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
        Me.TableAdapterManager.PayrollMonthTableAdapter = Nothing
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager.PayslipItemsTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Nothing
        Me.TableAdapterManager.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager.QualificationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager.RemindersTableAdapter = Nothing
        Me.TableAdapterManager.RemindRetireTableAdapter = Nothing
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
        Me.TableAdapterManager.testTableAdapter = Nothing
        Me.TableAdapterManager.TitleTableAdapter = Nothing
        Me.TableAdapterManager.TransTypeTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MainDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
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
        'UserModulesTableAdapter
        '
        Me.UserModulesTableAdapter.ClearBeforeFill = True
        '
        'UserModules
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ModulesGroupBox)
        Me.Name = "UserModules"
        Me.Size = New System.Drawing.Size(540, 430)
        Me.ModulesGroupBox.ResumeLayout(False)
        Me.ModulesGroupBox.PerformLayout()
        Me.TableLayoutPanel.ResumeLayout(False)
        CType(Me.UserModulesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents myDataSet As MainDataSet
    Friend WithEvents ModulesGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents Supplier_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Unit_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Tenant_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Property_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Supplier_User As System.Windows.Forms.CheckBox
    Friend WithEvents Unit_User As System.Windows.Forms.CheckBox
    Friend WithEvents Tenant_User As System.Windows.Forms.CheckBox
    Friend WithEvents Property_User As System.Windows.Forms.CheckBox
    Friend WithEvents Supplier_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Unit_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Tenant_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Property_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents DefaultsButton As System.Windows.Forms.Button
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents Supplier_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Unit_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Tenant_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Property_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Landlord_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Landlord_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Landlord_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Landlord_User As System.Windows.Forms.CheckBox
    Friend WithEvents TableLayoutPanel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents UserModulesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UserModulesTableAdapter As MainDataSetTableAdapters.UserModulesTableAdapter

End Class
