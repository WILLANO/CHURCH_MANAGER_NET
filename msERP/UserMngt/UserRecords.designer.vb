<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserRecords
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
        Dim SupplierLabel As System.Windows.Forms.Label
        Dim TenantLabel As System.Windows.Forms.Label
        Dim UnitLabel As System.Windows.Forms.Label
        Dim PropertyLabel As System.Windows.Forms.Label
        Dim LandlordLabel As System.Windows.Forms.Label
        Dim BankingLabel As System.Windows.Forms.Label
        Dim CompanyInfoLabel As System.Windows.Forms.Label
        Me.Activate_Adm = New System.Windows.Forms.CheckBox()
        Me.View_Adm = New System.Windows.Forms.CheckBox()
        Me.Delete_Adm = New System.Windows.Forms.CheckBox()
        Me.Edit_Adm = New System.Windows.Forms.CheckBox()
        Me.ModulesGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.Email_Anon = New System.Windows.Forms.CheckBox()
        Me.Email_Sup = New System.Windows.Forms.CheckBox()
        Me.Email_Adm = New System.Windows.Forms.CheckBox()
        Me.Email_User = New System.Windows.Forms.CheckBox()
        Me.Print_Anon = New System.Windows.Forms.CheckBox()
        Me.Print_Sup = New System.Windows.Forms.CheckBox()
        Me.Print_Adm = New System.Windows.Forms.CheckBox()
        Me.Print_User = New System.Windows.Forms.CheckBox()
        Me.Add_Anon = New System.Windows.Forms.CheckBox()
        Me.Add_User = New System.Windows.Forms.CheckBox()
        Me.Add_Sup = New System.Windows.Forms.CheckBox()
        Me.Add_Adm = New System.Windows.Forms.CheckBox()
        Me.Activate_Anon = New System.Windows.Forms.CheckBox()
        Me.Activate_User = New System.Windows.Forms.CheckBox()
        Me.Activate_Sup = New System.Windows.Forms.CheckBox()
        Me.View_Anon = New System.Windows.Forms.CheckBox()
        Me.View_User = New System.Windows.Forms.CheckBox()
        Me.View_Sup = New System.Windows.Forms.CheckBox()
        Me.Delete_Anon = New System.Windows.Forms.CheckBox()
        Me.Delete_User = New System.Windows.Forms.CheckBox()
        Me.Delete_Sup = New System.Windows.Forms.CheckBox()
        Me.Edit_Sup = New System.Windows.Forms.CheckBox()
        Me.Edit_Anon = New System.Windows.Forms.CheckBox()
        Me.Edit_User = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DefaultsButton = New System.Windows.Forms.Button()
        Me.ResetButton = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.myDataSet = New MainDataSet()
        Me.TableAdapterManager = New MainDataSetTableAdapters.TableAdapterManager()
        Me.UserRecordsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UserRecordsTableAdapter = New MainDataSetTableAdapters.UserRecordsTableAdapter()
        RoleIDLabel = New System.Windows.Forms.Label()
        SupplierLabel = New System.Windows.Forms.Label()
        TenantLabel = New System.Windows.Forms.Label()
        UnitLabel = New System.Windows.Forms.Label()
        PropertyLabel = New System.Windows.Forms.Label()
        LandlordLabel = New System.Windows.Forms.Label()
        BankingLabel = New System.Windows.Forms.Label()
        CompanyInfoLabel = New System.Windows.Forms.Label()
        Me.ModulesGroupBox.SuspendLayout()
        Me.TableLayoutPanel.SuspendLayout()
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserRecordsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'SupplierLabel
        '
        SupplierLabel.AutoSize = True
        SupplierLabel.Location = New System.Drawing.Point(35, 257)
        SupplierLabel.Name = "SupplierLabel"
        SupplierLabel.Size = New System.Drawing.Size(114, 13)
        SupplierLabel.TabIndex = 66
        SupplierLabel.Text = "Email/Online Services:"
        '
        'TenantLabel
        '
        TenantLabel.AutoSize = True
        TenantLabel.Location = New System.Drawing.Point(35, 230)
        TenantLabel.Name = "TenantLabel"
        TenantLabel.Size = New System.Drawing.Size(66, 13)
        TenantLabel.TabIndex = 65
        TenantLabel.Text = "Print/Export:"
        '
        'UnitLabel
        '
        UnitLabel.AutoSize = True
        UnitLabel.Location = New System.Drawing.Point(35, 203)
        UnitLabel.Name = "UnitLabel"
        UnitLabel.Size = New System.Drawing.Size(106, 13)
        UnitLabel.TabIndex = 64
        UnitLabel.Text = "Activate/Deactivate:"
        '
        'PropertyLabel
        '
        PropertyLabel.AutoSize = True
        PropertyLabel.Location = New System.Drawing.Point(35, 176)
        PropertyLabel.Name = "PropertyLabel"
        PropertyLabel.Size = New System.Drawing.Size(41, 13)
        PropertyLabel.TabIndex = 63
        PropertyLabel.Text = "Delete:"
        '
        'LandlordLabel
        '
        LandlordLabel.AutoSize = True
        LandlordLabel.Location = New System.Drawing.Point(35, 149)
        LandlordLabel.Name = "LandlordLabel"
        LandlordLabel.Size = New System.Drawing.Size(78, 13)
        LandlordLabel.TabIndex = 62
        LandlordLabel.Text = "Retrieve/View:"
        '
        'BankingLabel
        '
        BankingLabel.AutoSize = True
        BankingLabel.Location = New System.Drawing.Point(35, 122)
        BankingLabel.Name = "BankingLabel"
        BankingLabel.Size = New System.Drawing.Size(28, 13)
        BankingLabel.TabIndex = 61
        BankingLabel.Text = "Edit:"
        '
        'CompanyInfoLabel
        '
        CompanyInfoLabel.AutoSize = True
        CompanyInfoLabel.Location = New System.Drawing.Point(35, 95)
        CompanyInfoLabel.Name = "CompanyInfoLabel"
        CompanyInfoLabel.Size = New System.Drawing.Size(29, 13)
        CompanyInfoLabel.TabIndex = 60
        CompanyInfoLabel.Text = "Add:"
        '
        'Activate_Adm
        '
        Me.Activate_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Activate_Adm.Location = New System.Drawing.Point(31, 113)
        Me.Activate_Adm.Name = "Activate_Adm"
        Me.Activate_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Activate_Adm.TabIndex = 54
        '
        'View_Adm
        '
        Me.View_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.View_Adm.Location = New System.Drawing.Point(31, 86)
        Me.View_Adm.Name = "View_Adm"
        Me.View_Adm.Size = New System.Drawing.Size(17, 19)
        Me.View_Adm.TabIndex = 53
        '
        'Delete_Adm
        '
        Me.Delete_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Delete_Adm.Location = New System.Drawing.Point(31, 59)
        Me.Delete_Adm.Name = "Delete_Adm"
        Me.Delete_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Delete_Adm.TabIndex = 52
        '
        'Edit_Adm
        '
        Me.Edit_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Edit_Adm.Location = New System.Drawing.Point(31, 32)
        Me.Edit_Adm.Name = "Edit_Adm"
        Me.Edit_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Edit_Adm.TabIndex = 51
        '
        'ModulesGroupBox
        '
        Me.ModulesGroupBox.BackColor = System.Drawing.SystemColors.Info
        Me.ModulesGroupBox.Controls.Add(SupplierLabel)
        Me.ModulesGroupBox.Controls.Add(TenantLabel)
        Me.ModulesGroupBox.Controls.Add(UnitLabel)
        Me.ModulesGroupBox.Controls.Add(PropertyLabel)
        Me.ModulesGroupBox.Controls.Add(LandlordLabel)
        Me.ModulesGroupBox.Controls.Add(BankingLabel)
        Me.ModulesGroupBox.Controls.Add(CompanyInfoLabel)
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
        Me.ModulesGroupBox.Location = New System.Drawing.Point(20, 10)
        Me.ModulesGroupBox.Name = "ModulesGroupBox"
        Me.ModulesGroupBox.Size = New System.Drawing.Size(500, 410)
        Me.ModulesGroupBox.TabIndex = 48
        Me.ModulesGroupBox.TabStop = False
        Me.ModulesGroupBox.Text = "Record Functions"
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
        Me.TableLayoutPanel.Controls.Add(Me.Email_Anon, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.Email_Sup, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.Email_Adm, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.Email_User, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.Print_Anon, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Print_Sup, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Print_Adm, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Print_User, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Add_Anon, 3, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Add_User, 2, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Add_Sup, 1, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Add_Adm, 0, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Activate_Adm, 0, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Activate_Anon, 3, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Activate_User, 2, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Activate_Sup, 1, 4)
        Me.TableLayoutPanel.Controls.Add(Me.View_Adm, 0, 3)
        Me.TableLayoutPanel.Controls.Add(Me.View_Anon, 3, 3)
        Me.TableLayoutPanel.Controls.Add(Me.View_User, 2, 3)
        Me.TableLayoutPanel.Controls.Add(Me.View_Sup, 1, 3)
        Me.TableLayoutPanel.Controls.Add(Me.Delete_Adm, 0, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Delete_Anon, 3, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Delete_User, 2, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Delete_Sup, 1, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Edit_Adm, 0, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Edit_Sup, 1, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Edit_Anon, 3, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Edit_User, 2, 1)
        Me.TableLayoutPanel.Location = New System.Drawing.Point(154, 88)
        Me.TableLayoutPanel.Name = "TableLayoutPanel"
        Me.TableLayoutPanel.RowCount = 7
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.Size = New System.Drawing.Size(312, 191)
        Me.TableLayoutPanel.TabIndex = 59
        '
        'Email_Anon
        '
        Me.Email_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Email_Anon.Location = New System.Drawing.Point(108, 167)
        Me.Email_Anon.Name = "Email_Anon"
        Me.Email_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Email_Anon.TabIndex = 62
        '
        'Email_Sup
        '
        Me.Email_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Email_Sup.Location = New System.Drawing.Point(31, 167)
        Me.Email_Sup.Name = "Email_Sup"
        Me.Email_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Email_Sup.TabIndex = 61
        '
        'Email_Adm
        '
        Me.Email_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Email_Adm.Location = New System.Drawing.Point(268, 167)
        Me.Email_Adm.Name = "Email_Adm"
        Me.Email_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Email_Adm.TabIndex = 59
        '
        'Email_User
        '
        Me.Email_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Email_User.Location = New System.Drawing.Point(185, 167)
        Me.Email_User.Name = "Email_User"
        Me.Email_User.Size = New System.Drawing.Size(17, 19)
        Me.Email_User.TabIndex = 60
        '
        'Print_Anon
        '
        Me.Print_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Print_Anon.Location = New System.Drawing.Point(108, 140)
        Me.Print_Anon.Name = "Print_Anon"
        Me.Print_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Print_Anon.TabIndex = 58
        '
        'Print_Sup
        '
        Me.Print_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Print_Sup.Location = New System.Drawing.Point(31, 140)
        Me.Print_Sup.Name = "Print_Sup"
        Me.Print_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Print_Sup.TabIndex = 57
        '
        'Print_Adm
        '
        Me.Print_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Print_Adm.Location = New System.Drawing.Point(268, 140)
        Me.Print_Adm.Name = "Print_Adm"
        Me.Print_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Print_Adm.TabIndex = 55
        '
        'Print_User
        '
        Me.Print_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Print_User.Location = New System.Drawing.Point(185, 140)
        Me.Print_User.Name = "Print_User"
        Me.Print_User.Size = New System.Drawing.Size(17, 19)
        Me.Print_User.TabIndex = 56
        '
        'Add_Anon
        '
        Me.Add_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Add_Anon.Location = New System.Drawing.Point(268, 7)
        Me.Add_Anon.Name = "Add_Anon"
        Me.Add_Anon.Size = New System.Drawing.Size(17, 15)
        Me.Add_Anon.TabIndex = 6
        '
        'Add_User
        '
        Me.Add_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Add_User.Location = New System.Drawing.Point(185, 7)
        Me.Add_User.Name = "Add_User"
        Me.Add_User.Size = New System.Drawing.Size(17, 15)
        Me.Add_User.TabIndex = 6
        '
        'Add_Sup
        '
        Me.Add_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Add_Sup.Location = New System.Drawing.Point(109, 7)
        Me.Add_Sup.Name = "Add_Sup"
        Me.Add_Sup.Size = New System.Drawing.Size(15, 15)
        Me.Add_Sup.TabIndex = 6
        Me.Add_Sup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Add_Adm
        '
        Me.Add_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Add_Adm.Location = New System.Drawing.Point(32, 7)
        Me.Add_Adm.Name = "Add_Adm"
        Me.Add_Adm.Size = New System.Drawing.Size(14, 15)
        Me.Add_Adm.TabIndex = 50
        '
        'Activate_Anon
        '
        Me.Activate_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Activate_Anon.Location = New System.Drawing.Point(268, 113)
        Me.Activate_Anon.Name = "Activate_Anon"
        Me.Activate_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Activate_Anon.TabIndex = 14
        '
        'Activate_User
        '
        Me.Activate_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Activate_User.Location = New System.Drawing.Point(185, 113)
        Me.Activate_User.Name = "Activate_User"
        Me.Activate_User.Size = New System.Drawing.Size(17, 19)
        Me.Activate_User.TabIndex = 14
        '
        'Activate_Sup
        '
        Me.Activate_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Activate_Sup.Location = New System.Drawing.Point(108, 113)
        Me.Activate_Sup.Name = "Activate_Sup"
        Me.Activate_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Activate_Sup.TabIndex = 14
        '
        'View_Anon
        '
        Me.View_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.View_Anon.Location = New System.Drawing.Point(268, 86)
        Me.View_Anon.Name = "View_Anon"
        Me.View_Anon.Size = New System.Drawing.Size(17, 19)
        Me.View_Anon.TabIndex = 12
        '
        'View_User
        '
        Me.View_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.View_User.Location = New System.Drawing.Point(185, 86)
        Me.View_User.Name = "View_User"
        Me.View_User.Size = New System.Drawing.Size(17, 19)
        Me.View_User.TabIndex = 12
        '
        'View_Sup
        '
        Me.View_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.View_Sup.Location = New System.Drawing.Point(108, 86)
        Me.View_Sup.Name = "View_Sup"
        Me.View_Sup.Size = New System.Drawing.Size(17, 19)
        Me.View_Sup.TabIndex = 12
        '
        'Delete_Anon
        '
        Me.Delete_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Delete_Anon.Location = New System.Drawing.Point(268, 59)
        Me.Delete_Anon.Name = "Delete_Anon"
        Me.Delete_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Delete_Anon.TabIndex = 10
        '
        'Delete_User
        '
        Me.Delete_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Delete_User.Location = New System.Drawing.Point(185, 59)
        Me.Delete_User.Name = "Delete_User"
        Me.Delete_User.Size = New System.Drawing.Size(17, 19)
        Me.Delete_User.TabIndex = 10
        '
        'Delete_Sup
        '
        Me.Delete_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Delete_Sup.Location = New System.Drawing.Point(108, 59)
        Me.Delete_Sup.Name = "Delete_Sup"
        Me.Delete_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Delete_Sup.TabIndex = 10
        '
        'Edit_Sup
        '
        Me.Edit_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Edit_Sup.Location = New System.Drawing.Point(108, 32)
        Me.Edit_Sup.Name = "Edit_Sup"
        Me.Edit_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Edit_Sup.TabIndex = 8
        '
        'Edit_Anon
        '
        Me.Edit_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Edit_Anon.Location = New System.Drawing.Point(268, 32)
        Me.Edit_Anon.Name = "Edit_Anon"
        Me.Edit_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Edit_Anon.TabIndex = 8
        '
        'Edit_User
        '
        Me.Edit_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Edit_User.Location = New System.Drawing.Point(185, 32)
        Me.Edit_User.Name = "Edit_User"
        Me.Edit_User.Size = New System.Drawing.Size(17, 19)
        Me.Edit_User.TabIndex = 8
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
        'TableAdapterManager
        '
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.UserSellerTableAdapter = Nothing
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
        '
        'UserRecordsBindingSource
        '
        Me.UserRecordsBindingSource.DataMember = "UserRecords"
        Me.UserRecordsBindingSource.DataSource = Me.myDataSet
        '
        'UserRecordsTableAdapter
        '
        Me.UserRecordsTableAdapter.ClearBeforeFill = True
        '
        'UserRecords
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ModulesGroupBox)
        Me.Name = "UserRecords"
        Me.Size = New System.Drawing.Size(540, 430)
        Me.ModulesGroupBox.ResumeLayout(False)
        Me.ModulesGroupBox.PerformLayout()
        Me.TableLayoutPanel.ResumeLayout(False)
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserRecordsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents myDataSet As MainDataSet
    Friend WithEvents ModulesGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents Activate_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents View_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Delete_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Edit_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Activate_User As System.Windows.Forms.CheckBox
    Friend WithEvents View_User As System.Windows.Forms.CheckBox
    Friend WithEvents Delete_User As System.Windows.Forms.CheckBox
    Friend WithEvents Edit_User As System.Windows.Forms.CheckBox
    Friend WithEvents Activate_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents View_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Delete_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Edit_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents DefaultsButton As System.Windows.Forms.Button
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents Activate_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents View_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Delete_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Edit_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Add_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Add_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Add_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Add_User As System.Windows.Forms.CheckBox
    Friend WithEvents TableLayoutPanel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Print_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Print_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Print_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Print_User As System.Windows.Forms.CheckBox
    Friend WithEvents Email_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Email_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Email_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Email_User As System.Windows.Forms.CheckBox
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents UserRecordsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UserRecordsTableAdapter As MainDataSetTableAdapters.UserRecordsTableAdapter

End Class
