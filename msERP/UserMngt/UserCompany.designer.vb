<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserCompany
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
        Dim Label10 As System.Windows.Forms.Label
        Dim Label11 As System.Windows.Forms.Label
        Dim Label12 As System.Windows.Forms.Label
        Dim Label13 As System.Windows.Forms.Label
        Me.Rates_Adm = New System.Windows.Forms.CheckBox()
        Me.Items_Adm = New System.Windows.Forms.CheckBox()
        Me.Employees_Adm = New System.Windows.Forms.CheckBox()
        Me.Accounts_Adm = New System.Windows.Forms.CheckBox()
        Me.ModulesGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.CoReports_Adm = New System.Windows.Forms.CheckBox()
        Me.CoReports_Sup = New System.Windows.Forms.CheckBox()
        Me.CoReports_Anon = New System.Windows.Forms.CheckBox()
        Me.CoReports_User = New System.Windows.Forms.CheckBox()
        Me.Import_User = New System.Windows.Forms.CheckBox()
        Me.Import_Adm = New System.Windows.Forms.CheckBox()
        Me.Import_Sup = New System.Windows.Forms.CheckBox()
        Me.Import_Anon = New System.Windows.Forms.CheckBox()
        Me.BackUp_Anon = New System.Windows.Forms.CheckBox()
        Me.BackUp_Sup = New System.Windows.Forms.CheckBox()
        Me.BackUp_Adm = New System.Windows.Forms.CheckBox()
        Me.BackUp_User = New System.Windows.Forms.CheckBox()
        Me.Update_Anon = New System.Windows.Forms.CheckBox()
        Me.Update_Sup = New System.Windows.Forms.CheckBox()
        Me.Update_Adm = New System.Windows.Forms.CheckBox()
        Me.Update_User = New System.Windows.Forms.CheckBox()
        Me.Address_Anon = New System.Windows.Forms.CheckBox()
        Me.Address_User = New System.Windows.Forms.CheckBox()
        Me.Address_Sup = New System.Windows.Forms.CheckBox()
        Me.Address_Adm = New System.Windows.Forms.CheckBox()
        Me.Rates_Anon = New System.Windows.Forms.CheckBox()
        Me.Rates_User = New System.Windows.Forms.CheckBox()
        Me.Rates_Sup = New System.Windows.Forms.CheckBox()
        Me.Items_Anon = New System.Windows.Forms.CheckBox()
        Me.Items_User = New System.Windows.Forms.CheckBox()
        Me.Items_Sup = New System.Windows.Forms.CheckBox()
        Me.Employees_Anon = New System.Windows.Forms.CheckBox()
        Me.Employees_User = New System.Windows.Forms.CheckBox()
        Me.Employees_Sup = New System.Windows.Forms.CheckBox()
        Me.Accounts_Sup = New System.Windows.Forms.CheckBox()
        Me.Accounts_Anon = New System.Windows.Forms.CheckBox()
        Me.Accounts_User = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DefaultsButton = New System.Windows.Forms.Button()
        Me.ResetButton = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.myDataSet = New MainDataSet()
        Me.UserCoInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UserCoInfoTableAdapter = New MainDataSetTableAdapters.UserCoInfoTableAdapter()
        Me.TableAdapterManager = New MainDataSetTableAdapters.TableAdapterManager()
        RoleIDLabel = New System.Windows.Forms.Label()
        CompanyInfoLabel = New System.Windows.Forms.Label()
        BankingLabel = New System.Windows.Forms.Label()
        LandlordLabel = New System.Windows.Forms.Label()
        PropertyLabel = New System.Windows.Forms.Label()
        UnitLabel = New System.Windows.Forms.Label()
        Label10 = New System.Windows.Forms.Label()
        Label11 = New System.Windows.Forms.Label()
        Label12 = New System.Windows.Forms.Label()
        Label13 = New System.Windows.Forms.Label()
        Me.ModulesGroupBox.SuspendLayout()
        Me.TableLayoutPanel.SuspendLayout()
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserCoInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RoleIDLabel
        '
        RoleIDLabel.AutoSize = True
        RoleIDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        RoleIDLabel.Location = New System.Drawing.Point(35, 68)
        RoleIDLabel.Name = "RoleIDLabel"
        RoleIDLabel.Size = New System.Drawing.Size(84, 13)
        RoleIDLabel.TabIndex = 3
        RoleIDLabel.Text = "Company Info"
        '
        'CompanyInfoLabel
        '
        CompanyInfoLabel.AutoSize = True
        CompanyInfoLabel.Location = New System.Drawing.Point(35, 94)
        CompanyInfoLabel.Name = "CompanyInfoLabel"
        CompanyInfoLabel.Size = New System.Drawing.Size(95, 13)
        CompanyInfoLabel.TabIndex = 5
        CompanyInfoLabel.Text = "Company Address:"
        '
        'BankingLabel
        '
        BankingLabel.AutoSize = True
        BankingLabel.Location = New System.Drawing.Point(35, 121)
        BankingLabel.Name = "BankingLabel"
        BankingLabel.Size = New System.Drawing.Size(95, 13)
        BankingLabel.TabIndex = 7
        BankingLabel.Text = "Chart of Accounts:"
        '
        'LandlordLabel
        '
        LandlordLabel.AutoSize = True
        LandlordLabel.Location = New System.Drawing.Point(35, 148)
        LandlordLabel.Name = "LandlordLabel"
        LandlordLabel.Size = New System.Drawing.Size(61, 13)
        LandlordLabel.TabIndex = 9
        LandlordLabel.Text = "Employees:"
        '
        'PropertyLabel
        '
        PropertyLabel.AutoSize = True
        PropertyLabel.Location = New System.Drawing.Point(35, 175)
        PropertyLabel.Name = "PropertyLabel"
        PropertyLabel.Size = New System.Drawing.Size(66, 13)
        PropertyLabel.TabIndex = 11
        PropertyLabel.Text = "Trade Items:"
        '
        'UnitLabel
        '
        UnitLabel.AutoSize = True
        UnitLabel.Location = New System.Drawing.Point(35, 202)
        UnitLabel.Name = "UnitLabel"
        UnitLabel.Size = New System.Drawing.Size(85, 13)
        UnitLabel.TabIndex = 13
        UnitLabel.Text = "Company Rates:"
        '
        'Label10
        '
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(35, 230)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(90, 13)
        Label10.TabIndex = 60
        Label10.Text = "Update Software:"
        '
        'Label11
        '
        Label11.AutoSize = True
        Label11.Location = New System.Drawing.Point(35, 257)
        Label11.Name = "Label11"
        Label11.Size = New System.Drawing.Size(52, 13)
        Label11.TabIndex = 61
        Label11.Text = "Back Up:"
        '
        'Label12
        '
        Label12.AutoSize = True
        Label12.Location = New System.Drawing.Point(35, 284)
        Label12.Name = "Label12"
        Label12.Size = New System.Drawing.Size(124, 13)
        Label12.TabIndex = 62
        Label12.Text = "Import/Restore Back up:"
        '
        'Label13
        '
        Label13.AutoSize = True
        Label13.Location = New System.Drawing.Point(35, 311)
        Label13.Name = "Label13"
        Label13.Size = New System.Drawing.Size(94, 13)
        Label13.TabIndex = 63
        Label13.Text = "Company Reports:"
        '
        'Rates_Adm
        '
        Me.Rates_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Rates_Adm.Location = New System.Drawing.Point(31, 113)
        Me.Rates_Adm.Name = "Rates_Adm"
        Me.Rates_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Rates_Adm.TabIndex = 54
        '
        'Items_Adm
        '
        Me.Items_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Items_Adm.Location = New System.Drawing.Point(31, 86)
        Me.Items_Adm.Name = "Items_Adm"
        Me.Items_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Items_Adm.TabIndex = 53
        '
        'Employees_Adm
        '
        Me.Employees_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Employees_Adm.Location = New System.Drawing.Point(31, 59)
        Me.Employees_Adm.Name = "Employees_Adm"
        Me.Employees_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Employees_Adm.TabIndex = 52
        '
        'Accounts_Adm
        '
        Me.Accounts_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Accounts_Adm.Location = New System.Drawing.Point(31, 32)
        Me.Accounts_Adm.Name = "Accounts_Adm"
        Me.Accounts_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Accounts_Adm.TabIndex = 51
        '
        'ModulesGroupBox
        '
        Me.ModulesGroupBox.BackColor = System.Drawing.SystemColors.Info
        Me.ModulesGroupBox.Controls.Add(Label13)
        Me.ModulesGroupBox.Controls.Add(Label12)
        Me.ModulesGroupBox.Controls.Add(Label11)
        Me.ModulesGroupBox.Controls.Add(Label10)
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
        Me.ModulesGroupBox.Text = "Company Information"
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
        Me.TableLayoutPanel.Controls.Add(Me.CoReports_Adm, 0, 8)
        Me.TableLayoutPanel.Controls.Add(Me.CoReports_Sup, 0, 8)
        Me.TableLayoutPanel.Controls.Add(Me.CoReports_Anon, 0, 8)
        Me.TableLayoutPanel.Controls.Add(Me.CoReports_User, 0, 8)
        Me.TableLayoutPanel.Controls.Add(Me.Import_User, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.Import_Adm, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.Import_Sup, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.Import_Anon, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.BackUp_Anon, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.BackUp_Sup, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.BackUp_Adm, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.BackUp_User, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.Update_Anon, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Update_Sup, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Update_Adm, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Update_User, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Address_Anon, 3, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Address_User, 2, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Address_Sup, 1, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Address_Adm, 0, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Rates_Adm, 0, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Rates_Anon, 3, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Rates_User, 2, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Rates_Sup, 1, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Items_Adm, 0, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Items_Anon, 3, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Items_User, 2, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Items_Sup, 1, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Employees_Adm, 0, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Employees_Anon, 3, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Employees_User, 2, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Employees_Sup, 1, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Accounts_Adm, 0, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Accounts_Sup, 1, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Accounts_Anon, 3, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Accounts_User, 2, 1)
        Me.TableLayoutPanel.Location = New System.Drawing.Point(154, 88)
        Me.TableLayoutPanel.Name = "TableLayoutPanel"
        Me.TableLayoutPanel.RowCount = 9
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.Size = New System.Drawing.Size(312, 245)
        Me.TableLayoutPanel.TabIndex = 59
        '
        'CoReports_Adm
        '
        Me.CoReports_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CoReports_Adm.Location = New System.Drawing.Point(31, 221)
        Me.CoReports_Adm.Name = "CoReports_Adm"
        Me.CoReports_Adm.Size = New System.Drawing.Size(17, 19)
        Me.CoReports_Adm.TabIndex = 70
        '
        'CoReports_Sup
        '
        Me.CoReports_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CoReports_Sup.Location = New System.Drawing.Point(108, 221)
        Me.CoReports_Sup.Name = "CoReports_Sup"
        Me.CoReports_Sup.Size = New System.Drawing.Size(17, 19)
        Me.CoReports_Sup.TabIndex = 69
        '
        'CoReports_Anon
        '
        Me.CoReports_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CoReports_Anon.Location = New System.Drawing.Point(268, 221)
        Me.CoReports_Anon.Name = "CoReports_Anon"
        Me.CoReports_Anon.Size = New System.Drawing.Size(17, 19)
        Me.CoReports_Anon.TabIndex = 67
        '
        'CoReports_User
        '
        Me.CoReports_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CoReports_User.Location = New System.Drawing.Point(185, 221)
        Me.CoReports_User.Name = "CoReports_User"
        Me.CoReports_User.Size = New System.Drawing.Size(17, 19)
        Me.CoReports_User.TabIndex = 68
        '
        'Import_User
        '
        Me.Import_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Import_User.Location = New System.Drawing.Point(185, 194)
        Me.Import_User.Name = "Import_User"
        Me.Import_User.Size = New System.Drawing.Size(17, 19)
        Me.Import_User.TabIndex = 66
        '
        'Import_Adm
        '
        Me.Import_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Import_Adm.Location = New System.Drawing.Point(31, 194)
        Me.Import_Adm.Name = "Import_Adm"
        Me.Import_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Import_Adm.TabIndex = 65
        '
        'Import_Sup
        '
        Me.Import_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Import_Sup.Location = New System.Drawing.Point(108, 194)
        Me.Import_Sup.Name = "Import_Sup"
        Me.Import_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Import_Sup.TabIndex = 63
        '
        'Import_Anon
        '
        Me.Import_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Import_Anon.Location = New System.Drawing.Point(268, 194)
        Me.Import_Anon.Name = "Import_Anon"
        Me.Import_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Import_Anon.TabIndex = 64
        '
        'BackUp_Anon
        '
        Me.BackUp_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BackUp_Anon.Location = New System.Drawing.Point(268, 167)
        Me.BackUp_Anon.Name = "BackUp_Anon"
        Me.BackUp_Anon.Size = New System.Drawing.Size(17, 19)
        Me.BackUp_Anon.TabIndex = 62
        '
        'BackUp_Sup
        '
        Me.BackUp_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BackUp_Sup.Location = New System.Drawing.Point(108, 167)
        Me.BackUp_Sup.Name = "BackUp_Sup"
        Me.BackUp_Sup.Size = New System.Drawing.Size(17, 19)
        Me.BackUp_Sup.TabIndex = 61
        '
        'BackUp_Adm
        '
        Me.BackUp_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BackUp_Adm.Location = New System.Drawing.Point(31, 167)
        Me.BackUp_Adm.Name = "BackUp_Adm"
        Me.BackUp_Adm.Size = New System.Drawing.Size(17, 19)
        Me.BackUp_Adm.TabIndex = 59
        '
        'BackUp_User
        '
        Me.BackUp_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BackUp_User.Location = New System.Drawing.Point(185, 167)
        Me.BackUp_User.Name = "BackUp_User"
        Me.BackUp_User.Size = New System.Drawing.Size(17, 19)
        Me.BackUp_User.TabIndex = 60
        '
        'Update_Anon
        '
        Me.Update_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Update_Anon.Location = New System.Drawing.Point(268, 140)
        Me.Update_Anon.Name = "Update_Anon"
        Me.Update_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Update_Anon.TabIndex = 58
        '
        'Update_Sup
        '
        Me.Update_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Update_Sup.Location = New System.Drawing.Point(108, 140)
        Me.Update_Sup.Name = "Update_Sup"
        Me.Update_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Update_Sup.TabIndex = 57
        '
        'Update_Adm
        '
        Me.Update_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Update_Adm.Location = New System.Drawing.Point(31, 140)
        Me.Update_Adm.Name = "Update_Adm"
        Me.Update_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Update_Adm.TabIndex = 55
        '
        'Update_User
        '
        Me.Update_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Update_User.Location = New System.Drawing.Point(185, 140)
        Me.Update_User.Name = "Update_User"
        Me.Update_User.Size = New System.Drawing.Size(17, 19)
        Me.Update_User.TabIndex = 56
        '
        'Address_Anon
        '
        Me.Address_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Address_Anon.Location = New System.Drawing.Point(268, 7)
        Me.Address_Anon.Name = "Address_Anon"
        Me.Address_Anon.Size = New System.Drawing.Size(17, 15)
        Me.Address_Anon.TabIndex = 6
        '
        'Address_User
        '
        Me.Address_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Address_User.Location = New System.Drawing.Point(185, 7)
        Me.Address_User.Name = "Address_User"
        Me.Address_User.Size = New System.Drawing.Size(17, 15)
        Me.Address_User.TabIndex = 6
        '
        'Address_Sup
        '
        Me.Address_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Address_Sup.Location = New System.Drawing.Point(109, 7)
        Me.Address_Sup.Name = "Address_Sup"
        Me.Address_Sup.Size = New System.Drawing.Size(15, 15)
        Me.Address_Sup.TabIndex = 6
        Me.Address_Sup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Address_Adm
        '
        Me.Address_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Address_Adm.Location = New System.Drawing.Point(32, 7)
        Me.Address_Adm.Name = "Address_Adm"
        Me.Address_Adm.Size = New System.Drawing.Size(14, 15)
        Me.Address_Adm.TabIndex = 50
        '
        'Rates_Anon
        '
        Me.Rates_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Rates_Anon.Location = New System.Drawing.Point(268, 113)
        Me.Rates_Anon.Name = "Rates_Anon"
        Me.Rates_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Rates_Anon.TabIndex = 14
        '
        'Rates_User
        '
        Me.Rates_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Rates_User.Location = New System.Drawing.Point(185, 113)
        Me.Rates_User.Name = "Rates_User"
        Me.Rates_User.Size = New System.Drawing.Size(17, 19)
        Me.Rates_User.TabIndex = 14
        '
        'Rates_Sup
        '
        Me.Rates_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Rates_Sup.Location = New System.Drawing.Point(108, 113)
        Me.Rates_Sup.Name = "Rates_Sup"
        Me.Rates_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Rates_Sup.TabIndex = 14
        '
        'Items_Anon
        '
        Me.Items_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Items_Anon.Location = New System.Drawing.Point(268, 86)
        Me.Items_Anon.Name = "Items_Anon"
        Me.Items_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Items_Anon.TabIndex = 12
        '
        'Items_User
        '
        Me.Items_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Items_User.Location = New System.Drawing.Point(185, 86)
        Me.Items_User.Name = "Items_User"
        Me.Items_User.Size = New System.Drawing.Size(17, 19)
        Me.Items_User.TabIndex = 12
        '
        'Items_Sup
        '
        Me.Items_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Items_Sup.Location = New System.Drawing.Point(108, 86)
        Me.Items_Sup.Name = "Items_Sup"
        Me.Items_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Items_Sup.TabIndex = 12
        '
        'Employees_Anon
        '
        Me.Employees_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Employees_Anon.Location = New System.Drawing.Point(268, 59)
        Me.Employees_Anon.Name = "Employees_Anon"
        Me.Employees_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Employees_Anon.TabIndex = 10
        '
        'Employees_User
        '
        Me.Employees_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Employees_User.Location = New System.Drawing.Point(185, 59)
        Me.Employees_User.Name = "Employees_User"
        Me.Employees_User.Size = New System.Drawing.Size(17, 19)
        Me.Employees_User.TabIndex = 10
        '
        'Employees_Sup
        '
        Me.Employees_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Employees_Sup.Location = New System.Drawing.Point(108, 59)
        Me.Employees_Sup.Name = "Employees_Sup"
        Me.Employees_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Employees_Sup.TabIndex = 10
        '
        'Accounts_Sup
        '
        Me.Accounts_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Accounts_Sup.Location = New System.Drawing.Point(108, 32)
        Me.Accounts_Sup.Name = "Accounts_Sup"
        Me.Accounts_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Accounts_Sup.TabIndex = 8
        '
        'Accounts_Anon
        '
        Me.Accounts_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Accounts_Anon.Location = New System.Drawing.Point(268, 32)
        Me.Accounts_Anon.Name = "Accounts_Anon"
        Me.Accounts_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Accounts_Anon.TabIndex = 8
        '
        'Accounts_User
        '
        Me.Accounts_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Accounts_User.Location = New System.Drawing.Point(185, 32)
        Me.Accounts_User.Name = "Accounts_User"
        Me.Accounts_User.Size = New System.Drawing.Size(17, 19)
        Me.Accounts_User.TabIndex = 8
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
        'myDataSet
        '
        Me.myDataSet.DataSetName = "mainDataSet"
        Me.myDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'UserCoInfoBindingSource
        '
        Me.UserCoInfoBindingSource.DataMember = "UserCoInfo"
        Me.UserCoInfoBindingSource.DataSource = Me.myDataSet
        '
        'UserCoInfoTableAdapter
        '
        Me.UserCoInfoTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.UserSellerTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MainDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserAppFunctionsTableAdapter = Nothing
        Me.TableAdapterManager.UserBankingTableAdapter = Nothing
        Me.TableAdapterManager.UserCoInfoTableAdapter = Me.UserCoInfoTableAdapter
        Me.TableAdapterManager.UserRecordsTableAdapter = Nothing
        Me.TableAdapterManager.UserModulesTableAdapter = Nothing
        Me.TableAdapterManager.UserPaymentTableAdapter = Nothing
        Me.TableAdapterManager.UserRegistrationTableAdapter = Nothing
        Me.TableAdapterManager.UserRoleTableAdapter = Nothing
        Me.TableAdapterManager.UserSellerTableAdapter = Nothing
        Me.TableAdapterManager.UsersTableAdapter = Nothing
        '
        'Company
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ModulesGroupBox)
        Me.Name = "Company"
        Me.Size = New System.Drawing.Size(540, 430)
        Me.ModulesGroupBox.ResumeLayout(False)
        Me.ModulesGroupBox.PerformLayout()
        Me.TableLayoutPanel.ResumeLayout(False)
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserCoInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents myDataSet As MainDataSet
    Friend WithEvents ModulesGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents Rates_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Items_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Employees_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Accounts_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Rates_User As System.Windows.Forms.CheckBox
    Friend WithEvents Items_User As System.Windows.Forms.CheckBox
    Friend WithEvents Employees_User As System.Windows.Forms.CheckBox
    Friend WithEvents Accounts_User As System.Windows.Forms.CheckBox
    Friend WithEvents Rates_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Items_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Employees_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Accounts_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents DefaultsButton As System.Windows.Forms.Button
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents Rates_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Items_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Employees_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Accounts_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Address_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Address_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Address_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Address_User As System.Windows.Forms.CheckBox
    Friend WithEvents TableLayoutPanel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Update_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Update_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Update_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Update_User As System.Windows.Forms.CheckBox
    Friend WithEvents Import_User As System.Windows.Forms.CheckBox
    Friend WithEvents Import_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Import_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Import_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents BackUp_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents BackUp_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents BackUp_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents BackUp_User As System.Windows.Forms.CheckBox
    Friend WithEvents CoReports_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents CoReports_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents CoReports_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents CoReports_User As System.Windows.Forms.CheckBox
    Friend WithEvents UserCoInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UserCoInfoTableAdapter As MainDataSetTableAdapters.UserCoInfoTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager

End Class
