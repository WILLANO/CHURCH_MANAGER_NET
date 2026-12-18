<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AccountsDialog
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
        Dim OtherListsAccountsActiveLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AccountsDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MainAccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.AccountTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountTypeTableAdapter()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.Panel = New System.Windows.Forms.Panel()
        Me.OtherListsDisplayControlPanel = New System.Windows.Forms.SplitContainer()
        Me.FunsTrustPanel = New System.Windows.Forms.Panel()
        Me.FundTrustIDComboBox = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.BankPanel = New System.Windows.Forms.Panel()
        Me.BankIDComboBox = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.FundTypePanel = New System.Windows.Forms.Panel()
        Me.PymtMethodIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsPymtMethodLabel = New System.Windows.Forms.Label()
        Me.DialogItemsAddPymtButton = New System.Windows.Forms.Button()
        Me.EditRequestNoButton = New System.Windows.Forms.Button()
        Me.ItemIDComboBox = New System.Windows.Forms.ComboBox()
        Me.RequestLabel = New System.Windows.Forms.Label()
        Me.isToRemitCheckBox = New System.Windows.Forms.CheckBox()
        Me.EditCurrButton = New System.Windows.Forms.Button()
        Me.CurrencyIDComboBox = New System.Windows.Forms.ComboBox()
        Me.CurrencyIDLabel = New System.Windows.Forms.Label()
        Me.ForeignCheckBox = New System.Windows.Forms.CheckBox()
        Me.BalDateLabel = New System.Windows.Forms.Label()
        Me.OpeningBalLabel = New System.Windows.Forms.Label()
        Me.SubAccountLabel = New System.Windows.Forms.Label()
        Me.AccountNoLabel = New System.Windows.Forms.Label()
        Me.TaxIDLabel = New System.Windows.Forms.Label()
        Me.NotesLabel = New System.Windows.Forms.Label()
        Me.BankLabel = New System.Windows.Forms.Label()
        Me.BankAcNoLabel = New System.Windows.Forms.Label()
        Me.DescriptionLabel = New System.Windows.Forms.Label()
        Me.AccountLabel = New System.Windows.Forms.Label()
        Me.AccountTypeIDLabel = New System.Windows.Forms.Label()
        Me.TaxIDComboBox = New System.Windows.Forms.ComboBox()
        Me.MainAccountComboBox = New System.Windows.Forms.ComboBox()
        Me.AccountTypeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AccountNoTextBox = New System.Windows.Forms.TextBox()
        Me.AccountTextBox = New System.Windows.Forms.TextBox()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.SubAccountCheckBox = New System.Windows.Forms.CheckBox()
        Me.OtherListsAccountsActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.BankAcNoTextBox = New System.Windows.Forms.TextBox()
        Me.BankTextBox = New System.Windows.Forms.TextBox()
        Me.OpeningBalTextBox = New System.Windows.Forms.TextBox()
        Me.BalDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.NotesTextBox = New System.Windows.Forms.TextBox()
        Me.AccountIDTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.ReservedAcCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.LetterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LetterTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LetterTableAdapter()
        Me.Lbel8 = New System.Windows.Forms.Label()
        OtherListsAccountsActiveLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MainAccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel.SuspendLayout()
        CType(Me.OtherListsDisplayControlPanel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.OtherListsDisplayControlPanel.Panel1.SuspendLayout()
        Me.OtherListsDisplayControlPanel.Panel2.SuspendLayout()
        Me.OtherListsDisplayControlPanel.SuspendLayout()
        Me.FunsTrustPanel.SuspendLayout()
        Me.BankPanel.SuspendLayout()
        Me.FundTypePanel.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LetterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'OtherListsAccountsActiveLabel
        '
        OtherListsAccountsActiveLabel.AutoSize = True
        OtherListsAccountsActiveLabel.Location = New System.Drawing.Point(469, 22)
        OtherListsAccountsActiveLabel.Name = "OtherListsAccountsActiveLabel"
        OtherListsAccountsActiveLabel.Size = New System.Drawing.Size(40, 13)
        OtherListsAccountsActiveLabel.TabIndex = 52
        OtherListsAccountsActiveLabel.Text = "Active:"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'AccountTypeBindingSource
        '
        Me.AccountTypeBindingSource.DataMember = "AccountType"
        Me.AccountTypeBindingSource.DataSource = Me.MyDataSet
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'MainAccountsBindingSource
        '
        Me.MainAccountsBindingSource.DataMember = "Accounts"
        Me.MainAccountsBindingSource.DataSource = Me.MyDataSet
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'AccountTypeTableAdapter
        '
        Me.AccountTypeTableAdapter.ClearBeforeFill = True
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'Panel
        '
        Me.Panel.Controls.Add(Me.OtherListsDisplayControlPanel)
        Me.Panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel.Location = New System.Drawing.Point(0, 0)
        Me.Panel.Name = "Panel"
        Me.Panel.Size = New System.Drawing.Size(860, 540)
        Me.Panel.TabIndex = 27
        '
        'OtherListsDisplayControlPanel
        '
        Me.OtherListsDisplayControlPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.OtherListsDisplayControlPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OtherListsDisplayControlPanel.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.OtherListsDisplayControlPanel.IsSplitterFixed = True
        Me.OtherListsDisplayControlPanel.Location = New System.Drawing.Point(0, 0)
        Me.OtherListsDisplayControlPanel.Name = "OtherListsDisplayControlPanel"
        '
        'OtherListsDisplayControlPanel.Panel1
        '
        Me.OtherListsDisplayControlPanel.Panel1.AutoScroll = True
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.FunsTrustPanel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.BankPanel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.FundTypePanel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.EditRequestNoButton)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.ItemIDComboBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.RequestLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.isToRemitCheckBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.EditCurrButton)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.CurrencyIDComboBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.CurrencyIDLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.ForeignCheckBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.BalDateLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.OpeningBalLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.SubAccountLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.AccountNoLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.TaxIDLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.NotesLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.BankLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.BankAcNoLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.DescriptionLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.AccountLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.AccountTypeIDLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.TaxIDComboBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.MainAccountComboBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.AccountTypeIDComboBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.AccountNoTextBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.AccountTextBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.DescriptionTextBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.SubAccountCheckBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(OtherListsAccountsActiveLabel)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.OtherListsAccountsActiveCheckBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.BankAcNoTextBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.BankTextBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.OpeningBalTextBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.BalDateDateTimePicker)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.NotesTextBox)
        Me.OtherListsDisplayControlPanel.Panel1.Controls.Add(Me.AccountIDTextBox)
        '
        'OtherListsDisplayControlPanel.Panel2
        '
        Me.OtherListsDisplayControlPanel.Panel2.Controls.Add(Me.SplitContainer1)
        Me.OtherListsDisplayControlPanel.Size = New System.Drawing.Size(860, 540)
        Me.OtherListsDisplayControlPanel.SplitterDistance = 749
        Me.OtherListsDisplayControlPanel.TabIndex = 0
        '
        'FunsTrustPanel
        '
        Me.FunsTrustPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FunsTrustPanel.Controls.Add(Me.Lbel8)
        Me.FunsTrustPanel.Controls.Add(Me.FundTrustIDComboBox)
        Me.FunsTrustPanel.Controls.Add(Me.Label2)
        Me.FunsTrustPanel.Controls.Add(Me.Button2)
        Me.FunsTrustPanel.Location = New System.Drawing.Point(105, 450)
        Me.FunsTrustPanel.Name = "FunsTrustPanel"
        Me.FunsTrustPanel.Size = New System.Drawing.Size(560, 27)
        Me.FunsTrustPanel.TabIndex = 166
        '
        'FundTrustIDComboBox
        '
        Me.FundTrustIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.FundTrustIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.FundTrustIDComboBox.FormattingEnabled = True
        Me.FundTrustIDComboBox.Location = New System.Drawing.Point(103, 3)
        Me.FundTrustIDComboBox.Name = "FundTrustIDComboBox"
        Me.FundTrustIDComboBox.Size = New System.Drawing.Size(196, 21)
        Me.FundTrustIDComboBox.TabIndex = 161
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 13)
        Me.Label2.TabIndex = 163
        Me.Label2.Text = "FundTrustAcc."
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(301, 3)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(24, 21)
        Me.Button2.TabIndex = 162
        Me.Button2.Text = "..."
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'BankPanel
        '
        Me.BankPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.BankPanel.Controls.Add(Me.BankIDComboBox)
        Me.BankPanel.Controls.Add(Me.Label1)
        Me.BankPanel.Controls.Add(Me.Button1)
        Me.BankPanel.Location = New System.Drawing.Point(105, 417)
        Me.BankPanel.Name = "BankPanel"
        Me.BankPanel.Size = New System.Drawing.Size(336, 27)
        Me.BankPanel.TabIndex = 165
        '
        'BankIDComboBox
        '
        Me.BankIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.BankIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.BankIDComboBox.FormattingEnabled = True
        Me.BankIDComboBox.Location = New System.Drawing.Point(103, 3)
        Me.BankIDComboBox.Name = "BankIDComboBox"
        Me.BankIDComboBox.Size = New System.Drawing.Size(196, 21)
        Me.BankIDComboBox.TabIndex = 161
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 13)
        Me.Label1.TabIndex = 163
        Me.Label1.Text = "Bank:"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(301, 3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(24, 21)
        Me.Button1.TabIndex = 162
        Me.Button1.Text = "..."
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'FundTypePanel
        '
        Me.FundTypePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FundTypePanel.Controls.Add(Me.PymtMethodIDComboBox)
        Me.FundTypePanel.Controls.Add(Me.DialogItemsPymtMethodLabel)
        Me.FundTypePanel.Controls.Add(Me.DialogItemsAddPymtButton)
        Me.FundTypePanel.Location = New System.Drawing.Point(105, 384)
        Me.FundTypePanel.Name = "FundTypePanel"
        Me.FundTypePanel.Size = New System.Drawing.Size(336, 27)
        Me.FundTypePanel.TabIndex = 164
        '
        'PymtMethodIDComboBox
        '
        Me.PymtMethodIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.PymtMethodIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.PymtMethodIDComboBox.FormattingEnabled = True
        Me.PymtMethodIDComboBox.Location = New System.Drawing.Point(103, 3)
        Me.PymtMethodIDComboBox.Name = "PymtMethodIDComboBox"
        Me.PymtMethodIDComboBox.Size = New System.Drawing.Size(196, 21)
        Me.PymtMethodIDComboBox.TabIndex = 161
        '
        'DialogItemsPymtMethodLabel
        '
        Me.DialogItemsPymtMethodLabel.AutoSize = True
        Me.DialogItemsPymtMethodLabel.Location = New System.Drawing.Point(7, 7)
        Me.DialogItemsPymtMethodLabel.Name = "DialogItemsPymtMethodLabel"
        Me.DialogItemsPymtMethodLabel.Size = New System.Drawing.Size(58, 13)
        Me.DialogItemsPymtMethodLabel.TabIndex = 163
        Me.DialogItemsPymtMethodLabel.Text = "FundType:"
        '
        'DialogItemsAddPymtButton
        '
        Me.DialogItemsAddPymtButton.Location = New System.Drawing.Point(301, 3)
        Me.DialogItemsAddPymtButton.Name = "DialogItemsAddPymtButton"
        Me.DialogItemsAddPymtButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddPymtButton.TabIndex = 162
        Me.DialogItemsAddPymtButton.Text = "..."
        Me.DialogItemsAddPymtButton.UseVisualStyleBackColor = True
        Me.DialogItemsAddPymtButton.Visible = False
        '
        'EditRequestNoButton
        '
        Me.EditRequestNoButton.Location = New System.Drawing.Point(321, 208)
        Me.EditRequestNoButton.Name = "EditRequestNoButton"
        Me.EditRequestNoButton.Size = New System.Drawing.Size(24, 22)
        Me.EditRequestNoButton.TabIndex = 159
        Me.EditRequestNoButton.Text = "..."
        Me.EditRequestNoButton.UseVisualStyleBackColor = True
        Me.EditRequestNoButton.Visible = False
        '
        'ItemIDComboBox
        '
        Me.ItemIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ItemIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ItemIDComboBox.FormattingEnabled = True
        Me.ItemIDComboBox.Location = New System.Drawing.Point(105, 208)
        Me.ItemIDComboBox.Name = "ItemIDComboBox"
        Me.ItemIDComboBox.Size = New System.Drawing.Size(216, 21)
        Me.ItemIDComboBox.TabIndex = 158
        Me.ItemIDComboBox.Visible = False
        '
        'RequestLabel
        '
        Me.RequestLabel.AutoSize = True
        Me.RequestLabel.Location = New System.Drawing.Point(1, 211)
        Me.RequestLabel.Name = "RequestLabel"
        Me.RequestLabel.Size = New System.Drawing.Size(98, 13)
        Me.RequestLabel.TabIndex = 160
        Me.RequestLabel.Text = "LinkedAccount To:"
        Me.RequestLabel.Visible = False
        '
        'isToRemitCheckBox
        '
        Me.isToRemitCheckBox.AutoSize = True
        Me.isToRemitCheckBox.Location = New System.Drawing.Point(105, 361)
        Me.isToRemitCheckBox.Name = "isToRemitCheckBox"
        Me.isToRemitCheckBox.Size = New System.Drawing.Size(87, 17)
        Me.isToRemitCheckBox.TabIndex = 150
        Me.isToRemitCheckBox.Text = "is To Remmit"
        Me.isToRemitCheckBox.UseVisualStyleBackColor = True
        '
        'EditCurrButton
        '
        Me.EditCurrButton.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.EditCurrButton.Location = New System.Drawing.Point(301, 182)
        Me.EditCurrButton.Name = "EditCurrButton"
        Me.EditCurrButton.Size = New System.Drawing.Size(24, 22)
        Me.EditCurrButton.TabIndex = 149
        Me.EditCurrButton.Text = "..."
        Me.EditCurrButton.UseVisualStyleBackColor = True
        '
        'CurrencyIDComboBox
        '
        Me.CurrencyIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AccountsBindingSource, "CurrencyID", True))
        Me.CurrencyIDComboBox.FormattingEnabled = True
        Me.CurrencyIDComboBox.Location = New System.Drawing.Point(188, 182)
        Me.CurrencyIDComboBox.Name = "CurrencyIDComboBox"
        Me.CurrencyIDComboBox.Size = New System.Drawing.Size(111, 21)
        Me.CurrencyIDComboBox.TabIndex = 75
        '
        'CurrencyIDLabel
        '
        Me.CurrencyIDLabel.AutoSize = True
        Me.CurrencyIDLabel.Location = New System.Drawing.Point(120, 185)
        Me.CurrencyIDLabel.Name = "CurrencyIDLabel"
        Me.CurrencyIDLabel.Size = New System.Drawing.Size(67, 13)
        Me.CurrencyIDLabel.TabIndex = 74
        Me.CurrencyIDLabel.Text = "Foreign Curr:"
        '
        'ForeignCheckBox
        '
        Me.ForeignCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.AccountsBindingSource, "Foreign", True))
        Me.ForeignCheckBox.Location = New System.Drawing.Point(105, 180)
        Me.ForeignCheckBox.Name = "ForeignCheckBox"
        Me.ForeignCheckBox.Size = New System.Drawing.Size(16, 24)
        Me.ForeignCheckBox.TabIndex = 72
        '
        'BalDateLabel
        '
        Me.BalDateLabel.AutoSize = True
        Me.BalDateLabel.Location = New System.Drawing.Point(266, 238)
        Me.BalDateLabel.Name = "BalDateLabel"
        Me.BalDateLabel.Size = New System.Drawing.Size(33, 13)
        Me.BalDateLabel.TabIndex = 71
        Me.BalDateLabel.Text = "as of:"
        '
        'OpeningBalLabel
        '
        Me.OpeningBalLabel.AutoSize = True
        Me.OpeningBalLabel.Location = New System.Drawing.Point(24, 238)
        Me.OpeningBalLabel.Name = "OpeningBalLabel"
        Me.OpeningBalLabel.Size = New System.Drawing.Size(68, 13)
        Me.OpeningBalLabel.TabIndex = 70
        Me.OpeningBalLabel.Text = "Opening Bal:"
        '
        'SubAccountLabel
        '
        Me.SubAccountLabel.AutoSize = True
        Me.SubAccountLabel.Location = New System.Drawing.Point(124, 80)
        Me.SubAccountLabel.Name = "SubAccountLabel"
        Me.SubAccountLabel.Size = New System.Drawing.Size(87, 13)
        Me.SubAccountLabel.TabIndex = 3
        Me.SubAccountLabel.Text = "Sub Account of :"
        '
        'AccountNoLabel
        '
        Me.AccountNoLabel.AutoSize = True
        Me.AccountNoLabel.Location = New System.Drawing.Point(258, 25)
        Me.AccountNoLabel.Name = "AccountNoLabel"
        Me.AccountNoLabel.Size = New System.Drawing.Size(67, 13)
        Me.AccountNoLabel.TabIndex = 68
        Me.AccountNoLabel.Text = "Account No:"
        '
        'TaxIDLabel
        '
        Me.TaxIDLabel.AutoSize = True
        Me.TaxIDLabel.Location = New System.Drawing.Point(61, 337)
        Me.TaxIDLabel.Name = "TaxIDLabel"
        Me.TaxIDLabel.Size = New System.Drawing.Size(31, 13)
        Me.TaxIDLabel.TabIndex = 67
        Me.TaxIDLabel.Text = "Tax :"
        '
        'NotesLabel
        '
        Me.NotesLabel.AutoSize = True
        Me.NotesLabel.Location = New System.Drawing.Point(51, 290)
        Me.NotesLabel.Name = "NotesLabel"
        Me.NotesLabel.Size = New System.Drawing.Size(41, 13)
        Me.NotesLabel.TabIndex = 66
        Me.NotesLabel.Text = "Notes :"
        '
        'BankLabel
        '
        Me.BankLabel.AutoSize = True
        Me.BankLabel.Location = New System.Drawing.Point(54, 264)
        Me.BankLabel.Name = "BankLabel"
        Me.BankLabel.Size = New System.Drawing.Size(38, 13)
        Me.BankLabel.TabIndex = 65
        Me.BankLabel.Text = "Bank :"
        '
        'BankAcNoLabel
        '
        Me.BankAcNoLabel.AutoSize = True
        Me.BankAcNoLabel.Location = New System.Drawing.Point(24, 155)
        Me.BankAcNoLabel.Name = "BankAcNoLabel"
        Me.BankAcNoLabel.Size = New System.Drawing.Size(68, 13)
        Me.BankAcNoLabel.TabIndex = 64
        Me.BankAcNoLabel.Text = "Bank Ac No:"
        '
        'DescriptionLabel
        '
        Me.DescriptionLabel.AutoSize = True
        Me.DescriptionLabel.Location = New System.Drawing.Point(29, 108)
        Me.DescriptionLabel.Name = "DescriptionLabel"
        Me.DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        Me.DescriptionLabel.TabIndex = 63
        Me.DescriptionLabel.Text = "Description:"
        '
        'AccountLabel
        '
        Me.AccountLabel.AutoSize = True
        Me.AccountLabel.Location = New System.Drawing.Point(42, 52)
        Me.AccountLabel.Name = "AccountLabel"
        Me.AccountLabel.Size = New System.Drawing.Size(50, 13)
        Me.AccountLabel.TabIndex = 62
        Me.AccountLabel.Text = "Account:"
        '
        'AccountTypeIDLabel
        '
        Me.AccountTypeIDLabel.AutoSize = True
        Me.AccountTypeIDLabel.Location = New System.Drawing.Point(12, 25)
        Me.AccountTypeIDLabel.Name = "AccountTypeIDLabel"
        Me.AccountTypeIDLabel.Size = New System.Drawing.Size(80, 13)
        Me.AccountTypeIDLabel.TabIndex = 61
        Me.AccountTypeIDLabel.Text = "Account Type :"
        '
        'TaxIDComboBox
        '
        Me.TaxIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.TaxIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.TaxIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.AccountsBindingSource, "TaxID", True))
        Me.TaxIDComboBox.FormattingEnabled = True
        Me.TaxIDComboBox.Location = New System.Drawing.Point(105, 334)
        Me.TaxIDComboBox.Name = "TaxIDComboBox"
        Me.TaxIDComboBox.Size = New System.Drawing.Size(336, 21)
        Me.TaxIDComboBox.TabIndex = 11
        '
        'MainAccountComboBox
        '
        Me.MainAccountComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.MainAccountComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.MainAccountComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AccountsBindingSource, "MainAccount", True))
        Me.MainAccountComboBox.DataSource = Me.MainAccountsBindingSource
        Me.MainAccountComboBox.DisplayMember = "Account"
        Me.MainAccountComboBox.FormattingEnabled = True
        Me.MainAccountComboBox.Location = New System.Drawing.Point(214, 77)
        Me.MainAccountComboBox.Name = "MainAccountComboBox"
        Me.MainAccountComboBox.Size = New System.Drawing.Size(227, 21)
        Me.MainAccountComboBox.TabIndex = 4
        Me.MainAccountComboBox.ValueMember = "AccountID"
        '
        'AccountTypeIDComboBox
        '
        Me.AccountTypeIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.AccountTypeIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.AccountTypeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AccountsBindingSource, "AccountTypeID", True))
        Me.AccountTypeIDComboBox.DataSource = Me.AccountTypeBindingSource
        Me.AccountTypeIDComboBox.DisplayMember = "AccountType"
        Me.AccountTypeIDComboBox.FormattingEnabled = True
        Me.AccountTypeIDComboBox.Location = New System.Drawing.Point(105, 22)
        Me.AccountTypeIDComboBox.Name = "AccountTypeIDComboBox"
        Me.AccountTypeIDComboBox.Size = New System.Drawing.Size(149, 21)
        Me.AccountTypeIDComboBox.TabIndex = 0
        Me.AccountTypeIDComboBox.ValueMember = "AccountTypeID"
        '
        'AccountNoTextBox
        '
        Me.AccountNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "AccountNo", True))
        Me.AccountNoTextBox.Location = New System.Drawing.Point(331, 22)
        Me.AccountNoTextBox.Name = "AccountNoTextBox"
        Me.AccountNoTextBox.Size = New System.Drawing.Size(110, 20)
        Me.AccountNoTextBox.TabIndex = 1
        '
        'AccountTextBox
        '
        Me.AccountTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "Account", True))
        Me.AccountTextBox.Location = New System.Drawing.Point(105, 49)
        Me.AccountTextBox.Name = "AccountTextBox"
        Me.AccountTextBox.Size = New System.Drawing.Size(336, 20)
        Me.AccountTextBox.TabIndex = 2
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(105, 105)
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(336, 41)
        Me.DescriptionTextBox.TabIndex = 5
        '
        'SubAccountCheckBox
        '
        Me.SubAccountCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.AccountsBindingSource, "SubAccount", True))
        Me.SubAccountCheckBox.Location = New System.Drawing.Point(105, 75)
        Me.SubAccountCheckBox.Name = "SubAccountCheckBox"
        Me.SubAccountCheckBox.Size = New System.Drawing.Size(16, 24)
        Me.SubAccountCheckBox.TabIndex = 3
        '
        'OtherListsAccountsActiveCheckBox
        '
        Me.OtherListsAccountsActiveCheckBox.Checked = True
        Me.OtherListsAccountsActiveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.OtherListsAccountsActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.AccountsBindingSource, "Active", True))
        Me.OtherListsAccountsActiveCheckBox.Location = New System.Drawing.Point(515, 17)
        Me.OtherListsAccountsActiveCheckBox.Name = "OtherListsAccountsActiveCheckBox"
        Me.OtherListsAccountsActiveCheckBox.Size = New System.Drawing.Size(15, 24)
        Me.OtherListsAccountsActiveCheckBox.TabIndex = 12
        '
        'BankAcNoTextBox
        '
        Me.BankAcNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "BankAcNo", True))
        Me.BankAcNoTextBox.Location = New System.Drawing.Point(105, 152)
        Me.BankAcNoTextBox.Name = "BankAcNoTextBox"
        Me.BankAcNoTextBox.Size = New System.Drawing.Size(336, 20)
        Me.BankAcNoTextBox.TabIndex = 6
        '
        'BankTextBox
        '
        Me.BankTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "Bank", True))
        Me.BankTextBox.Location = New System.Drawing.Point(105, 261)
        Me.BankTextBox.Name = "BankTextBox"
        Me.BankTextBox.Size = New System.Drawing.Size(336, 20)
        Me.BankTextBox.TabIndex = 9
        '
        'OpeningBalTextBox
        '
        Me.OpeningBalTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.OpeningBalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "OpeningBal", True))
        Me.OpeningBalTextBox.Location = New System.Drawing.Point(105, 235)
        Me.OpeningBalTextBox.Name = "OpeningBalTextBox"
        Me.OpeningBalTextBox.Size = New System.Drawing.Size(150, 20)
        Me.OpeningBalTextBox.TabIndex = 7
        Me.OpeningBalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BalDateDateTimePicker
        '
        Me.BalDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AccountsBindingSource, "BalDate", True))
        Me.BalDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.BalDateDateTimePicker.Location = New System.Drawing.Point(315, 235)
        Me.BalDateDateTimePicker.Name = "BalDateDateTimePicker"
        Me.BalDateDateTimePicker.Size = New System.Drawing.Size(126, 20)
        Me.BalDateDateTimePicker.TabIndex = 8
        '
        'NotesTextBox
        '
        Me.NotesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "Notes", True))
        Me.NotesTextBox.Location = New System.Drawing.Point(105, 287)
        Me.NotesTextBox.Multiline = True
        Me.NotesTextBox.Name = "NotesTextBox"
        Me.NotesTextBox.Size = New System.Drawing.Size(336, 41)
        Me.NotesTextBox.TabIndex = 10
        '
        'AccountIDTextBox
        '
        Me.AccountIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AccountsBindingSource, "AccountID", True))
        Me.AccountIDTextBox.Location = New System.Drawing.Point(425, 300)
        Me.AccountIDTextBox.Name = "AccountIDTextBox"
        Me.AccountIDTextBox.Size = New System.Drawing.Size(16, 20)
        Me.AccountIDTextBox.TabIndex = 35
        '
        'SplitContainer1
        '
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ReservedAcCheckBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer1.Size = New System.Drawing.Size(103, 536)
        Me.SplitContainer1.SplitterDistance = 469
        Me.SplitContainer1.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(16, 11)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(16, 276)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 32
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'ReservedAcCheckBox
        '
        Me.ReservedAcCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.AccountsBindingSource, "ReservedAc", True))
        Me.ReservedAcCheckBox.Location = New System.Drawing.Point(44, 14)
        Me.ReservedAcCheckBox.Name = "ReservedAcCheckBox"
        Me.ReservedAcCheckBox.Size = New System.Drawing.Size(15, 18)
        Me.ReservedAcCheckBox.TabIndex = 33
        Me.ReservedAcCheckBox.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(16, 16)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'CurrencyBindingSource
        '
        Me.CurrencyBindingSource.DataMember = "Currency"
        Me.CurrencyBindingSource.DataSource = Me.MyDataSet
        '
        'CurrencyTableAdapter
        '
        Me.CurrencyTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Me.AccountsTableAdapter
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Me.AccountTypeTableAdapter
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
        Me.TableAdapterManager.CurrencyTableAdapter = Me.CurrencyTableAdapter
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DeliveryModeTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DesignationsTableAdapter = Nothing
        Me.TableAdapterManager.DocumentsTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailCredentialsTableAdapter = Nothing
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
        Me.TableAdapterManager.EmployeeUsersTableAdapter = Nothing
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
        Me.TableAdapterManager.PayrollMonthTableAdapter = Nothing
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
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
        Me.TableAdapterManager.TaxCodeTableAdapter = Me.TaxCodeTableAdapter
        Me.TableAdapterManager.TerminationTableAdapter = Nothing
        Me.TableAdapterManager.testTableAdapter = Nothing
        Me.TableAdapterManager.TitleTableAdapter = Nothing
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
        'LetterBindingSource
        '
        Me.LetterBindingSource.DataMember = "Letter"
        Me.LetterBindingSource.DataSource = Me.MyDataSet
        '
        'LetterTableAdapter
        '
        Me.LetterTableAdapter.ClearBeforeFill = True
        '
        'Lbel8
        '
        Me.Lbel8.AutoSize = True
        Me.Lbel8.Location = New System.Drawing.Point(331, 7)
        Me.Lbel8.Name = "Lbel8"
        Me.Lbel8.Size = New System.Drawing.Size(201, 13)
        Me.Lbel8.TabIndex = 164
        Me.Lbel8.Text = "Selected when Posting Opening Balance"
        '
        'AccountsDialog
        '
        Me.AcceptButton = Me.SaveButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(860, 540)
        Me.Controls.Add(Me.Panel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(500, 400)
        Me.Name = "AccountsDialog"
        Me.Text = " Account Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MainAccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel.ResumeLayout(False)
        Me.OtherListsDisplayControlPanel.Panel1.ResumeLayout(False)
        Me.OtherListsDisplayControlPanel.Panel1.PerformLayout()
        Me.OtherListsDisplayControlPanel.Panel2.ResumeLayout(False)
        CType(Me.OtherListsDisplayControlPanel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.OtherListsDisplayControlPanel.ResumeLayout(False)
        Me.FunsTrustPanel.ResumeLayout(False)
        Me.FunsTrustPanel.PerformLayout()
        Me.BankPanel.ResumeLayout(False)
        Me.BankPanel.PerformLayout()
        Me.FundTypePanel.ResumeLayout(False)
        Me.FundTypePanel.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LetterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MainAccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents AccountTypeTableAdapter As ChurchManagement.MainDataSetTableAdapters.AccountTypeTableAdapter
    Friend WithEvents TaxCodeTableAdapter As ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents Panel As System.Windows.Forms.Panel
    Friend WithEvents OtherListsDisplayControlPanel As System.Windows.Forms.SplitContainer
    Friend WithEvents BalDateLabel As System.Windows.Forms.Label
    Friend WithEvents OpeningBalLabel As System.Windows.Forms.Label
    Friend WithEvents SubAccountLabel As System.Windows.Forms.Label
    Friend WithEvents AccountNoLabel As System.Windows.Forms.Label
    Friend WithEvents TaxIDLabel As System.Windows.Forms.Label
    Friend WithEvents NotesLabel As System.Windows.Forms.Label
    Friend WithEvents BankLabel As System.Windows.Forms.Label
    Friend WithEvents BankAcNoLabel As System.Windows.Forms.Label
    Friend WithEvents DescriptionLabel As System.Windows.Forms.Label
    Friend WithEvents AccountLabel As System.Windows.Forms.Label
    Friend WithEvents AccountTypeIDLabel As System.Windows.Forms.Label
    Friend WithEvents TaxIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MainAccountComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents AccountTypeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents AccountNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AccountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SubAccountCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents OtherListsAccountsActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents BankAcNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BankTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OpeningBalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BalDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents NotesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents AccountIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents CurrencyIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CurrencyIDLabel As System.Windows.Forms.Label
    Friend WithEvents ForeignCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents EditCurrButton As System.Windows.Forms.Button
    Friend WithEvents ReservedAcCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents isToRemitCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents EditRequestNoButton As System.Windows.Forms.Button
    Friend WithEvents ItemIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RequestLabel As System.Windows.Forms.Label
    Friend WithEvents FundTypePanel As System.Windows.Forms.Panel
    Friend WithEvents PymtMethodIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsPymtMethodLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsAddPymtButton As System.Windows.Forms.Button
    Friend WithEvents LetterBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LetterTableAdapter As ChurchManagement.MainDataSetTableAdapters.LetterTableAdapter
    Friend WithEvents BankPanel As System.Windows.Forms.Panel
    Friend WithEvents BankIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents FunsTrustPanel As System.Windows.Forms.Panel
    Friend WithEvents FundTrustIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Lbel8 As System.Windows.Forms.Label
End Class
