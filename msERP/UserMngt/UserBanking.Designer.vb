<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserBanking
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PropertyLabel = New System.Windows.Forms.Label()
        Me.LandlordLabel = New System.Windows.Forms.Label()
        Me.BankingLabel = New System.Windows.Forms.Label()
        Me.CompanyInfoLabel = New System.Windows.Forms.Label()
        Me.BankReconciliation_Adm = New System.Windows.Forms.CheckBox()
        Me.BankStatement_Adm = New System.Windows.Forms.CheckBox()
        Me.BankTransfer_Adm = New System.Windows.Forms.CheckBox()
        Me.ModulesGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.WriteCheque_Anon = New System.Windows.Forms.CheckBox()
        Me.WriteCheque_User = New System.Windows.Forms.CheckBox()
        Me.WriteCheque_Sup = New System.Windows.Forms.CheckBox()
        Me.WriteCheque_Adm = New System.Windows.Forms.CheckBox()
        Me.BankReconciliation_Anon = New System.Windows.Forms.CheckBox()
        Me.BankReconciliation_User = New System.Windows.Forms.CheckBox()
        Me.BankReconciliation_Sup = New System.Windows.Forms.CheckBox()
        Me.BankStatement_Anon = New System.Windows.Forms.CheckBox()
        Me.BankStatement_User = New System.Windows.Forms.CheckBox()
        Me.BankStatement_Sup = New System.Windows.Forms.CheckBox()
        Me.BankTransfer_Sup = New System.Windows.Forms.CheckBox()
        Me.BankTransfer_Anon = New System.Windows.Forms.CheckBox()
        Me.BankTransfer_User = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DefaultsButton = New System.Windows.Forms.Button()
        Me.ResetButton = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.myDataSet = New MainDataSet()
        Me.TableAdapterManager = New MainDataSetTableAdapters.TableAdapterManager()
        Me.UserBankingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UserBankingTableAdapter = New MainDataSetTableAdapters.UserBankingTableAdapter()
        Me.ModulesGroupBox.SuspendLayout()
        Me.TableLayoutPanel.SuspendLayout()
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserBankingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(36, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 13)
        Me.Label1.TabIndex = 60
        Me.Label1.Text = "Functions:"
        '
        'PropertyLabel
        '
        Me.PropertyLabel.AutoSize = True
        Me.PropertyLabel.Location = New System.Drawing.Point(36, 176)
        Me.PropertyLabel.Name = "PropertyLabel"
        Me.PropertyLabel.Size = New System.Drawing.Size(86, 13)
        Me.PropertyLabel.TabIndex = 64
        Me.PropertyLabel.Text = "Bank Statement:"
        '
        'LandlordLabel
        '
        Me.LandlordLabel.AutoSize = True
        Me.LandlordLabel.Location = New System.Drawing.Point(36, 149)
        Me.LandlordLabel.Name = "LandlordLabel"
        Me.LandlordLabel.Size = New System.Drawing.Size(105, 13)
        Me.LandlordLabel.TabIndex = 63
        Me.LandlordLabel.Text = "Bank Reconciliation:"
        '
        'BankingLabel
        '
        Me.BankingLabel.AutoSize = True
        Me.BankingLabel.Location = New System.Drawing.Point(36, 122)
        Me.BankingLabel.Name = "BankingLabel"
        Me.BankingLabel.Size = New System.Drawing.Size(77, 13)
        Me.BankingLabel.TabIndex = 62
        Me.BankingLabel.Text = "Bank Transfer:"
        '
        'CompanyInfoLabel
        '
        Me.CompanyInfoLabel.AutoSize = True
        Me.CompanyInfoLabel.Location = New System.Drawing.Point(36, 95)
        Me.CompanyInfoLabel.Name = "CompanyInfoLabel"
        Me.CompanyInfoLabel.Size = New System.Drawing.Size(75, 13)
        Me.CompanyInfoLabel.TabIndex = 61
        Me.CompanyInfoLabel.Text = "Write Cheque:"
        '
        'BankReconciliation_Adm
        '
        Me.BankReconciliation_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankReconciliation_Adm.Location = New System.Drawing.Point(31, 86)
        Me.BankReconciliation_Adm.Name = "BankReconciliation_Adm"
        Me.BankReconciliation_Adm.Size = New System.Drawing.Size(17, 19)
        Me.BankReconciliation_Adm.TabIndex = 53
        '
        'BankStatement_Adm
        '
        Me.BankStatement_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankStatement_Adm.Location = New System.Drawing.Point(31, 59)
        Me.BankStatement_Adm.Name = "BankStatement_Adm"
        Me.BankStatement_Adm.Size = New System.Drawing.Size(17, 19)
        Me.BankStatement_Adm.TabIndex = 52
        '
        'BankTransfer_Adm
        '
        Me.BankTransfer_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankTransfer_Adm.Location = New System.Drawing.Point(31, 32)
        Me.BankTransfer_Adm.Name = "BankTransfer_Adm"
        Me.BankTransfer_Adm.Size = New System.Drawing.Size(17, 19)
        Me.BankTransfer_Adm.TabIndex = 51
        '
        'ModulesGroupBox
        '
        Me.ModulesGroupBox.BackColor = System.Drawing.SystemColors.Info
        Me.ModulesGroupBox.Controls.Add(Me.Label1)
        Me.ModulesGroupBox.Controls.Add(Me.PropertyLabel)
        Me.ModulesGroupBox.Controls.Add(Me.LandlordLabel)
        Me.ModulesGroupBox.Controls.Add(Me.BankingLabel)
        Me.ModulesGroupBox.Controls.Add(Me.CompanyInfoLabel)
        Me.ModulesGroupBox.Controls.Add(Me.Label9)
        Me.ModulesGroupBox.Controls.Add(Me.Label8)
        Me.ModulesGroupBox.Controls.Add(Me.TableLayoutPanel)
        Me.ModulesGroupBox.Controls.Add(Me.Label7)
        Me.ModulesGroupBox.Controls.Add(Me.DefaultsButton)
        Me.ModulesGroupBox.Controls.Add(Me.ResetButton)
        Me.ModulesGroupBox.Controls.Add(Me.TextBox1)
        Me.ModulesGroupBox.Controls.Add(Me.Label5)
        Me.ModulesGroupBox.Controls.Add(Me.Label6)
        Me.ModulesGroupBox.Location = New System.Drawing.Point(20, 10)
        Me.ModulesGroupBox.Name = "ModulesGroupBox"
        Me.ModulesGroupBox.Size = New System.Drawing.Size(500, 410)
        Me.ModulesGroupBox.TabIndex = 48
        Me.ModulesGroupBox.TabStop = False
        Me.ModulesGroupBox.Text = "Banking Operations"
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
        Me.TableLayoutPanel.Controls.Add(Me.WriteCheque_Anon, 3, 0)
        Me.TableLayoutPanel.Controls.Add(Me.WriteCheque_User, 2, 0)
        Me.TableLayoutPanel.Controls.Add(Me.WriteCheque_Sup, 1, 0)
        Me.TableLayoutPanel.Controls.Add(Me.WriteCheque_Adm, 0, 0)
        Me.TableLayoutPanel.Controls.Add(Me.BankReconciliation_Adm, 0, 3)
        Me.TableLayoutPanel.Controls.Add(Me.BankReconciliation_Anon, 3, 3)
        Me.TableLayoutPanel.Controls.Add(Me.BankReconciliation_User, 2, 3)
        Me.TableLayoutPanel.Controls.Add(Me.BankReconciliation_Sup, 1, 3)
        Me.TableLayoutPanel.Controls.Add(Me.BankStatement_Adm, 0, 2)
        Me.TableLayoutPanel.Controls.Add(Me.BankStatement_Anon, 3, 2)
        Me.TableLayoutPanel.Controls.Add(Me.BankStatement_User, 2, 2)
        Me.TableLayoutPanel.Controls.Add(Me.BankStatement_Sup, 1, 2)
        Me.TableLayoutPanel.Controls.Add(Me.BankTransfer_Adm, 0, 1)
        Me.TableLayoutPanel.Controls.Add(Me.BankTransfer_Sup, 1, 1)
        Me.TableLayoutPanel.Controls.Add(Me.BankTransfer_Anon, 3, 1)
        Me.TableLayoutPanel.Controls.Add(Me.BankTransfer_User, 2, 1)
        Me.TableLayoutPanel.Location = New System.Drawing.Point(154, 88)
        Me.TableLayoutPanel.Name = "TableLayoutPanel"
        Me.TableLayoutPanel.RowCount = 4
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.Size = New System.Drawing.Size(312, 110)
        Me.TableLayoutPanel.TabIndex = 59
        '
        'WriteCheque_Anon
        '
        Me.WriteCheque_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.WriteCheque_Anon.Location = New System.Drawing.Point(268, 7)
        Me.WriteCheque_Anon.Name = "WriteCheque_Anon"
        Me.WriteCheque_Anon.Size = New System.Drawing.Size(17, 15)
        Me.WriteCheque_Anon.TabIndex = 6
        '
        'WriteCheque_User
        '
        Me.WriteCheque_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.WriteCheque_User.Location = New System.Drawing.Point(185, 7)
        Me.WriteCheque_User.Name = "WriteCheque_User"
        Me.WriteCheque_User.Size = New System.Drawing.Size(17, 15)
        Me.WriteCheque_User.TabIndex = 6
        '
        'WriteCheque_Sup
        '
        Me.WriteCheque_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.WriteCheque_Sup.Location = New System.Drawing.Point(109, 7)
        Me.WriteCheque_Sup.Name = "WriteCheque_Sup"
        Me.WriteCheque_Sup.Size = New System.Drawing.Size(15, 15)
        Me.WriteCheque_Sup.TabIndex = 6
        Me.WriteCheque_Sup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'WriteCheque_Adm
        '
        Me.WriteCheque_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.WriteCheque_Adm.Location = New System.Drawing.Point(32, 7)
        Me.WriteCheque_Adm.Name = "WriteCheque_Adm"
        Me.WriteCheque_Adm.Size = New System.Drawing.Size(14, 15)
        Me.WriteCheque_Adm.TabIndex = 50
        '
        'BankReconciliation_Anon
        '
        Me.BankReconciliation_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankReconciliation_Anon.Location = New System.Drawing.Point(268, 86)
        Me.BankReconciliation_Anon.Name = "BankReconciliation_Anon"
        Me.BankReconciliation_Anon.Size = New System.Drawing.Size(17, 19)
        Me.BankReconciliation_Anon.TabIndex = 12
        '
        'BankReconciliation_User
        '
        Me.BankReconciliation_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankReconciliation_User.Location = New System.Drawing.Point(185, 86)
        Me.BankReconciliation_User.Name = "BankReconciliation_User"
        Me.BankReconciliation_User.Size = New System.Drawing.Size(17, 19)
        Me.BankReconciliation_User.TabIndex = 12
        '
        'BankReconciliation_Sup
        '
        Me.BankReconciliation_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankReconciliation_Sup.Location = New System.Drawing.Point(108, 86)
        Me.BankReconciliation_Sup.Name = "BankReconciliation_Sup"
        Me.BankReconciliation_Sup.Size = New System.Drawing.Size(17, 19)
        Me.BankReconciliation_Sup.TabIndex = 12
        '
        'BankStatement_Anon
        '
        Me.BankStatement_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankStatement_Anon.Location = New System.Drawing.Point(268, 59)
        Me.BankStatement_Anon.Name = "BankStatement_Anon"
        Me.BankStatement_Anon.Size = New System.Drawing.Size(17, 19)
        Me.BankStatement_Anon.TabIndex = 10
        '
        'BankStatement_User
        '
        Me.BankStatement_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankStatement_User.Location = New System.Drawing.Point(185, 59)
        Me.BankStatement_User.Name = "BankStatement_User"
        Me.BankStatement_User.Size = New System.Drawing.Size(17, 19)
        Me.BankStatement_User.TabIndex = 10
        '
        'BankStatement_Sup
        '
        Me.BankStatement_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankStatement_Sup.Location = New System.Drawing.Point(108, 59)
        Me.BankStatement_Sup.Name = "BankStatement_Sup"
        Me.BankStatement_Sup.Size = New System.Drawing.Size(17, 19)
        Me.BankStatement_Sup.TabIndex = 10
        '
        'BankTransfer_Sup
        '
        Me.BankTransfer_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankTransfer_Sup.Location = New System.Drawing.Point(108, 32)
        Me.BankTransfer_Sup.Name = "BankTransfer_Sup"
        Me.BankTransfer_Sup.Size = New System.Drawing.Size(17, 19)
        Me.BankTransfer_Sup.TabIndex = 8
        '
        'BankTransfer_Anon
        '
        Me.BankTransfer_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankTransfer_Anon.Location = New System.Drawing.Point(268, 32)
        Me.BankTransfer_Anon.Name = "BankTransfer_Anon"
        Me.BankTransfer_Anon.Size = New System.Drawing.Size(17, 19)
        Me.BankTransfer_Anon.TabIndex = 8
        '
        'BankTransfer_User
        '
        Me.BankTransfer_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.BankTransfer_User.Location = New System.Drawing.Point(185, 32)
        Me.BankTransfer_User.Name = "BankTransfer_User"
        Me.BankTransfer_User.Size = New System.Drawing.Size(17, 19)
        Me.BankTransfer_User.TabIndex = 8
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
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailTableAdapter = Nothing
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
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Nothing
        Me.TableAdapterManager.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager.QualificationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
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
        'UserBankingBindingSource
        '
        Me.UserBankingBindingSource.DataMember = "UserBanking"
        Me.UserBankingBindingSource.DataSource = Me.myDataSet
        '
        'UserBankingTableAdapter
        '
        Me.UserBankingTableAdapter.ClearBeforeFill = True
        '
        'UserBanking
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ModulesGroupBox)
        Me.Name = "UserBanking"
        Me.Size = New System.Drawing.Size(540, 430)
        Me.ModulesGroupBox.ResumeLayout(False)
        Me.ModulesGroupBox.PerformLayout()
        Me.TableLayoutPanel.ResumeLayout(False)
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserBankingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents myDataSet As MainDataSet
    Friend WithEvents ModulesGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents BankReconciliation_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents BankStatement_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents BankTransfer_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents BankReconciliation_User As System.Windows.Forms.CheckBox
    Friend WithEvents BankStatement_User As System.Windows.Forms.CheckBox
    Friend WithEvents BankTransfer_User As System.Windows.Forms.CheckBox
    Friend WithEvents BankReconciliation_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents BankStatement_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents BankTransfer_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents DefaultsButton As System.Windows.Forms.Button
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents BankReconciliation_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents BankStatement_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents BankTransfer_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents WriteCheque_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents WriteCheque_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents WriteCheque_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents WriteCheque_User As System.Windows.Forms.CheckBox
    Friend WithEvents TableLayoutPanel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents UserBankingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UserBankingTableAdapter As MainDataSetTableAdapters.UserBankingTableAdapter
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PropertyLabel As System.Windows.Forms.Label
    Friend WithEvents LandlordLabel As System.Windows.Forms.Label
    Friend WithEvents BankingLabel As System.Windows.Forms.Label
    Friend WithEvents CompanyInfoLabel As System.Windows.Forms.Label

End Class
