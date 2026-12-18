<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ActivityFundsDisbursement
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ActivityFundsDisbursement))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.DialogJournalChequeNoTextBox = New System.Windows.Forms.TextBox()
        Me.DialogJournalChequeNoLabel = New System.Windows.Forms.Label()
        Me.MethodLabel = New System.Windows.Forms.Label()
        Me.PymtMethodIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PymtMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.PayeeComboBox = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.AccountLabel = New System.Windows.Forms.Label()
        Me.AmountLabel = New System.Windows.Forms.Label()
        Me.AccountsComboBox = New System.Windows.Forms.ComboBox()
        Me.AmountTextBox = New System.Windows.Forms.TextBox()
        Me.BalanceTextBox = New System.Windows.Forms.TextBox()
        Me.BalanceLabel = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.BalanceAvailableTextBox = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.AvailableTextBox = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.LimitLabel = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.DisbursedLabel = New System.Windows.Forms.Label()
        Me.CurrentDisbursementTextBox = New System.Windows.Forms.TextBox()
        Me.DisbursedTextBox = New System.Windows.Forms.TextBox()
        Me.PayButton = New System.Windows.Forms.Button()
        Me.DeficitTextBox = New System.Windows.Forms.TextBox()
        Me.ChurchPledgeTextBox = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MemberContributionTextBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ActiviyBudgetTextBox = New System.Windows.Forms.TextBox()
        Me.BudgetLabel = New System.Windows.Forms.Label()
        Me.ActivityComboBox = New System.Windows.Forms.ComboBox()
        Me.ActivityLabel = New System.Windows.Forms.Label()
        Me.ChurchRadioButton = New System.Windows.Forms.RadioButton()
        Me.MinistryRadioButton = New System.Windows.Forms.RadioButton()
        Me.MinistryComboBox = New System.Windows.Forms.ComboBox()
        Me.MinistryLabel = New System.Windows.Forms.Label()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.OKButton = New System.Windows.Forms.Button()
        Me.ActivityBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ActivityTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.UsersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UsersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PymtMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PymtMethodTableAdapter()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.GroupBox2)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GroupBox1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.CloseButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.OKButton)
        Me.SplitContainer1.Size = New System.Drawing.Size(602, 648)
        Me.SplitContainer1.SplitterDistance = 606
        Me.SplitContainer1.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.DialogJournalChequeNoTextBox)
        Me.GroupBox2.Controls.Add(Me.DialogJournalChequeNoLabel)
        Me.GroupBox2.Controls.Add(Me.MethodLabel)
        Me.GroupBox2.Controls.Add(Me.PymtMethodIDComboBox)
        Me.GroupBox2.Controls.Add(Me.PayeeComboBox)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.AccountLabel)
        Me.GroupBox2.Controls.Add(Me.AmountLabel)
        Me.GroupBox2.Controls.Add(Me.AccountsComboBox)
        Me.GroupBox2.Controls.Add(Me.AmountTextBox)
        Me.GroupBox2.Controls.Add(Me.BalanceTextBox)
        Me.GroupBox2.Controls.Add(Me.BalanceLabel)
        Me.GroupBox2.Enabled = False
        Me.GroupBox2.Location = New System.Drawing.Point(8, 371)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(491, 173)
        Me.GroupBox2.TabIndex = 36
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Church Contribution"
        '
        'DialogJournalChequeNoTextBox
        '
        Me.DialogJournalChequeNoTextBox.Location = New System.Drawing.Point(345, 72)
        Me.DialogJournalChequeNoTextBox.Name = "DialogJournalChequeNoTextBox"
        Me.DialogJournalChequeNoTextBox.Size = New System.Drawing.Size(137, 20)
        Me.DialogJournalChequeNoTextBox.TabIndex = 36
        Me.DialogJournalChequeNoTextBox.Visible = False
        '
        'DialogJournalChequeNoLabel
        '
        Me.DialogJournalChequeNoLabel.AutoSize = True
        Me.DialogJournalChequeNoLabel.Location = New System.Drawing.Point(279, 75)
        Me.DialogJournalChequeNoLabel.Name = "DialogJournalChequeNoLabel"
        Me.DialogJournalChequeNoLabel.Size = New System.Drawing.Size(44, 13)
        Me.DialogJournalChequeNoLabel.TabIndex = 38
        Me.DialogJournalChequeNoLabel.Text = "Ref No:"
        Me.DialogJournalChequeNoLabel.Visible = False
        '
        'MethodLabel
        '
        Me.MethodLabel.AutoSize = True
        Me.MethodLabel.Location = New System.Drawing.Point(21, 75)
        Me.MethodLabel.Name = "MethodLabel"
        Me.MethodLabel.Size = New System.Drawing.Size(90, 13)
        Me.MethodLabel.TabIndex = 38
        Me.MethodLabel.Text = "Payment Method:"
        '
        'PymtMethodIDComboBox
        '
        Me.PymtMethodIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PymtMethodBindingSource, "PymtMethodID", True))
        Me.PymtMethodIDComboBox.FormattingEnabled = True
        Me.PymtMethodIDComboBox.Location = New System.Drawing.Point(121, 72)
        Me.PymtMethodIDComboBox.Name = "PymtMethodIDComboBox"
        Me.PymtMethodIDComboBox.Size = New System.Drawing.Size(133, 21)
        Me.PymtMethodIDComboBox.TabIndex = 39
        '
        'PymtMethodBindingSource
        '
        Me.PymtMethodBindingSource.DataMember = "PymtMethod"
        Me.PymtMethodBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PayeeComboBox
        '
        Me.PayeeComboBox.FormattingEnabled = True
        Me.PayeeComboBox.Location = New System.Drawing.Point(121, 126)
        Me.PayeeComboBox.Name = "PayeeComboBox"
        Me.PayeeComboBox.Size = New System.Drawing.Size(361, 21)
        Me.PayeeComboBox.TabIndex = 37
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(23, 129)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 13)
        Me.Label4.TabIndex = 36
        Me.Label4.Text = "Payee:"
        '
        'AccountLabel
        '
        Me.AccountLabel.AutoSize = True
        Me.AccountLabel.Location = New System.Drawing.Point(21, 22)
        Me.AccountLabel.Name = "AccountLabel"
        Me.AccountLabel.Size = New System.Drawing.Size(94, 13)
        Me.AccountLabel.TabIndex = 2
        Me.AccountLabel.Text = "Pay from Account:"
        '
        'AmountLabel
        '
        Me.AmountLabel.AutoSize = True
        Me.AmountLabel.Location = New System.Drawing.Point(23, 101)
        Me.AmountLabel.Name = "AmountLabel"
        Me.AmountLabel.Size = New System.Drawing.Size(46, 13)
        Me.AmountLabel.TabIndex = 3
        Me.AmountLabel.Text = "Amount:"
        '
        'AccountsComboBox
        '
        Me.AccountsComboBox.FormattingEnabled = True
        Me.AccountsComboBox.Location = New System.Drawing.Point(121, 19)
        Me.AccountsComboBox.Name = "AccountsComboBox"
        Me.AccountsComboBox.Size = New System.Drawing.Size(361, 21)
        Me.AccountsComboBox.TabIndex = 5
        '
        'AmountTextBox
        '
        Me.AmountTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.AmountTextBox.Location = New System.Drawing.Point(121, 98)
        Me.AmountTextBox.Name = "AmountTextBox"
        Me.AmountTextBox.ReadOnly = True
        Me.AmountTextBox.Size = New System.Drawing.Size(361, 20)
        Me.AmountTextBox.TabIndex = 6
        Me.AmountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BalanceTextBox
        '
        Me.BalanceTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.BalanceTextBox.Location = New System.Drawing.Point(121, 46)
        Me.BalanceTextBox.Name = "BalanceTextBox"
        Me.BalanceTextBox.ReadOnly = True
        Me.BalanceTextBox.Size = New System.Drawing.Size(361, 20)
        Me.BalanceTextBox.TabIndex = 8
        Me.BalanceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BalanceLabel
        '
        Me.BalanceLabel.AutoSize = True
        Me.BalanceLabel.Location = New System.Drawing.Point(23, 49)
        Me.BalanceLabel.Name = "BalanceLabel"
        Me.BalanceLabel.Size = New System.Drawing.Size(92, 13)
        Me.BalanceLabel.TabIndex = 7
        Me.BalanceLabel.Text = "Account Balance:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.BalanceAvailableTextBox)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.AvailableTextBox)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.LimitLabel)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.DisbursedLabel)
        Me.GroupBox1.Controls.Add(Me.CurrentDisbursementTextBox)
        Me.GroupBox1.Controls.Add(Me.DisbursedTextBox)
        Me.GroupBox1.Controls.Add(Me.PayButton)
        Me.GroupBox1.Controls.Add(Me.DeficitTextBox)
        Me.GroupBox1.Controls.Add(Me.ChurchPledgeTextBox)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.MemberContributionTextBox)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.ActiviyBudgetTextBox)
        Me.GroupBox1.Controls.Add(Me.BudgetLabel)
        Me.GroupBox1.Controls.Add(Me.ActivityComboBox)
        Me.GroupBox1.Controls.Add(Me.ActivityLabel)
        Me.GroupBox1.Controls.Add(Me.ChurchRadioButton)
        Me.GroupBox1.Controls.Add(Me.MinistryRadioButton)
        Me.GroupBox1.Controls.Add(Me.MinistryComboBox)
        Me.GroupBox1.Controls.Add(Me.MinistryLabel)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(491, 360)
        Me.GroupBox1.TabIndex = 9
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Activity Summary"
        '
        'BalanceAvailableTextBox
        '
        Me.BalanceAvailableTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.BalanceAvailableTextBox.Enabled = False
        Me.BalanceAvailableTextBox.Location = New System.Drawing.Point(330, 223)
        Me.BalanceAvailableTextBox.Name = "BalanceAvailableTextBox"
        Me.BalanceAvailableTextBox.Size = New System.Drawing.Size(151, 20)
        Me.BalanceAvailableTextBox.TabIndex = 200
        Me.BalanceAvailableTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(169, 226)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(151, 13)
        Me.Label7.TabIndex = 199
        Me.Label7.Text = "Balance Available to Disburse:"
        '
        'AvailableTextBox
        '
        Me.AvailableTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.AvailableTextBox.Enabled = False
        Me.AvailableTextBox.Location = New System.Drawing.Point(331, 171)
        Me.AvailableTextBox.Name = "AvailableTextBox"
        Me.AvailableTextBox.Size = New System.Drawing.Size(151, 20)
        Me.AvailableTextBox.TabIndex = 198
        Me.AvailableTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(170, 174)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(136, 13)
        Me.Label6.TabIndex = 197
        Me.Label6.Text = "Total Available to Disburse:"
        '
        'LimitLabel
        '
        Me.LimitLabel.AutoSize = True
        Me.LimitLabel.Location = New System.Drawing.Point(116, 320)
        Me.LimitLabel.Name = "LimitLabel"
        Me.LimitLabel.Size = New System.Drawing.Size(211, 13)
        Me.LimitLabel.TabIndex = 196
        Me.LimitLabel.Text = "(Amount cannot exceed Balance Available)"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(118, 298)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(202, 13)
        Me.Label5.TabIndex = 196
        Me.Label5.Text = "Enter an amount to disburse to the group:"
        '
        'DisbursedLabel
        '
        Me.DisbursedLabel.AutoSize = True
        Me.DisbursedLabel.Location = New System.Drawing.Point(170, 200)
        Me.DisbursedLabel.Name = "DisbursedLabel"
        Me.DisbursedLabel.Size = New System.Drawing.Size(123, 13)
        Me.DisbursedLabel.TabIndex = 195
        Me.DisbursedLabel.Text = "Previous Disbursements:"
        '
        'CurrentDisbursementTextBox
        '
        Me.CurrentDisbursementTextBox.Enabled = False
        Me.CurrentDisbursementTextBox.Location = New System.Drawing.Point(331, 295)
        Me.CurrentDisbursementTextBox.Name = "CurrentDisbursementTextBox"
        Me.CurrentDisbursementTextBox.Size = New System.Drawing.Size(149, 20)
        Me.CurrentDisbursementTextBox.TabIndex = 193
        Me.CurrentDisbursementTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DisbursedTextBox
        '
        Me.DisbursedTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.DisbursedTextBox.Location = New System.Drawing.Point(331, 197)
        Me.DisbursedTextBox.Name = "DisbursedTextBox"
        Me.DisbursedTextBox.ReadOnly = True
        Me.DisbursedTextBox.Size = New System.Drawing.Size(151, 20)
        Me.DisbursedTextBox.TabIndex = 192
        Me.DisbursedTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PayButton
        '
        Me.PayButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PayButton.Location = New System.Drawing.Point(345, 321)
        Me.PayButton.Name = "PayButton"
        Me.PayButton.Size = New System.Drawing.Size(135, 23)
        Me.PayButton.TabIndex = 191
        Me.PayButton.Text = "&Disburse Now..."
        Me.PayButton.UseVisualStyleBackColor = True
        '
        'DeficitTextBox
        '
        Me.DeficitTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.DeficitTextBox.Location = New System.Drawing.Point(330, 249)
        Me.DeficitTextBox.Name = "DeficitTextBox"
        Me.DeficitTextBox.ReadOnly = True
        Me.DeficitTextBox.Size = New System.Drawing.Size(150, 20)
        Me.DeficitTextBox.TabIndex = 35
        Me.DeficitTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ChurchPledgeTextBox
        '
        Me.ChurchPledgeTextBox.Location = New System.Drawing.Point(331, 145)
        Me.ChurchPledgeTextBox.Name = "ChurchPledgeTextBox"
        Me.ChurchPledgeTextBox.Size = New System.Drawing.Size(151, 20)
        Me.ChurchPledgeTextBox.TabIndex = 11
        Me.ChurchPledgeTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(169, 252)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(121, 13)
        Me.Label3.TabIndex = 34
        Me.Label3.Text = "Budget Surplus (Deficit):"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(170, 148)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(145, 13)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Church Pledged Contribution:"
        '
        'MemberContributionTextBox
        '
        Me.MemberContributionTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.MemberContributionTextBox.Location = New System.Drawing.Point(330, 119)
        Me.MemberContributionTextBox.Name = "MemberContributionTextBox"
        Me.MemberContributionTextBox.ReadOnly = True
        Me.MemberContributionTextBox.Size = New System.Drawing.Size(152, 20)
        Me.MemberContributionTextBox.TabIndex = 13
        Me.MemberContributionTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(170, 122)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(112, 13)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Members Contribution:"
        '
        'ActiviyBudgetTextBox
        '
        Me.ActiviyBudgetTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.ActiviyBudgetTextBox.Location = New System.Drawing.Point(121, 93)
        Me.ActiviyBudgetTextBox.Name = "ActiviyBudgetTextBox"
        Me.ActiviyBudgetTextBox.ReadOnly = True
        Me.ActiviyBudgetTextBox.Size = New System.Drawing.Size(361, 20)
        Me.ActiviyBudgetTextBox.TabIndex = 33
        Me.ActiviyBudgetTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BudgetLabel
        '
        Me.BudgetLabel.AutoSize = True
        Me.BudgetLabel.Location = New System.Drawing.Point(31, 96)
        Me.BudgetLabel.Name = "BudgetLabel"
        Me.BudgetLabel.Size = New System.Drawing.Size(44, 13)
        Me.BudgetLabel.TabIndex = 32
        Me.BudgetLabel.Text = "Budget:"
        '
        'ActivityComboBox
        '
        Me.ActivityComboBox.FormattingEnabled = True
        Me.ActivityComboBox.Location = New System.Drawing.Point(121, 66)
        Me.ActivityComboBox.Name = "ActivityComboBox"
        Me.ActivityComboBox.Size = New System.Drawing.Size(361, 21)
        Me.ActivityComboBox.TabIndex = 31
        '
        'ActivityLabel
        '
        Me.ActivityLabel.AutoSize = True
        Me.ActivityLabel.Location = New System.Drawing.Point(31, 69)
        Me.ActivityLabel.Name = "ActivityLabel"
        Me.ActivityLabel.Size = New System.Drawing.Size(44, 13)
        Me.ActivityLabel.TabIndex = 30
        Me.ActivityLabel.Text = "Activity:"
        '
        'ChurchRadioButton
        '
        Me.ChurchRadioButton.AutoSize = True
        Me.ChurchRadioButton.Location = New System.Drawing.Point(234, 16)
        Me.ChurchRadioButton.Name = "ChurchRadioButton"
        Me.ChurchRadioButton.Size = New System.Drawing.Size(59, 17)
        Me.ChurchRadioButton.TabIndex = 29
        Me.ChurchRadioButton.Text = "Church"
        Me.ChurchRadioButton.UseVisualStyleBackColor = True
        '
        'MinistryRadioButton
        '
        Me.MinistryRadioButton.AutoSize = True
        Me.MinistryRadioButton.Checked = True
        Me.MinistryRadioButton.Location = New System.Drawing.Point(121, 16)
        Me.MinistryRadioButton.Name = "MinistryRadioButton"
        Me.MinistryRadioButton.Size = New System.Drawing.Size(94, 17)
        Me.MinistryRadioButton.TabIndex = 28
        Me.MinistryRadioButton.TabStop = True
        Me.MinistryRadioButton.Text = "Ministry/Group"
        Me.MinistryRadioButton.UseVisualStyleBackColor = True
        '
        'MinistryComboBox
        '
        Me.MinistryComboBox.FormattingEnabled = True
        Me.MinistryComboBox.Location = New System.Drawing.Point(121, 39)
        Me.MinistryComboBox.Name = "MinistryComboBox"
        Me.MinistryComboBox.Size = New System.Drawing.Size(361, 21)
        Me.MinistryComboBox.TabIndex = 4
        '
        'MinistryLabel
        '
        Me.MinistryLabel.AutoSize = True
        Me.MinistryLabel.Location = New System.Drawing.Point(31, 46)
        Me.MinistryLabel.Name = "MinistryLabel"
        Me.MinistryLabel.Size = New System.Drawing.Size(45, 13)
        Me.MinistryLabel.TabIndex = 1
        Me.MinistryLabel.Text = "Ministry:"
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(12, 7)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 23)
        Me.CloseButton.TabIndex = 190
        Me.CloseButton.Text = "&Cancel"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'OKButton
        '
        Me.OKButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OKButton.Location = New System.Drawing.Point(502, 7)
        Me.OKButton.Name = "OKButton"
        Me.OKButton.Size = New System.Drawing.Size(88, 23)
        Me.OKButton.TabIndex = 189
        Me.OKButton.Text = "&Save"
        Me.OKButton.UseVisualStyleBackColor = True
        '
        'ActivityBindingSource
        '
        Me.ActivityBindingSource.DataMember = "Activity"
        Me.ActivityBindingSource.DataSource = Me.MyDataSet
        '
        'ActivityTableAdapter
        '
        Me.ActivityTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.ActivityTableAdapter = Me.ActivityTableAdapter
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
        Me.TableAdapterManager.CompanyInfoTableAdapter = Me.CompanyInfoTableAdapter
        Me.TableAdapterManager.ConstantTableAdapter = Nothing
        Me.TableAdapterManager.ConversionStatusTableAdapter = Nothing
        Me.TableAdapterManager.CountryTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DeliveryModeTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DesignationsTableAdapter = Nothing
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
        Me.TableAdapterManager.LoginsTableAdapter = Nothing
        Me.TableAdapterManager.MaritalStatusTableAdapter = Nothing
        Me.TableAdapterManager.MemberProgressTableAdapter = Nothing
        Me.TableAdapterManager.MemberTypeTableAdapter = Nothing
        Me.TableAdapterManager.MinistryTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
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
        Me.TableAdapterManager.UsersTableAdapter = Me.UsersTableAdapter
        Me.TableAdapterManager.VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.VacancyTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
        '
        'UsersTableAdapter
        '
        Me.UsersTableAdapter.ClearBeforeFill = True
        '
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'UsersBindingSource
        '
        Me.UsersBindingSource.DataMember = "Users"
        Me.UsersBindingSource.DataSource = Me.MyDataSet
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'PymtMethodTableAdapter
        '
        Me.PymtMethodTableAdapter.ClearBeforeFill = True
        '
        'CustomerBindingSource
        '
        Me.CustomerBindingSource.DataMember = "Customer"
        Me.CustomerBindingSource.DataSource = Me.MyDataSet
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'ActivityFundsDisbursement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(602, 648)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ActivityFundsDisbursement"
        Me.Text = "Activity Funds Disbursement"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents OKButton As System.Windows.Forms.Button
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents AmountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AccountsComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MinistryComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents AmountLabel As System.Windows.Forms.Label
    Friend WithEvents AccountLabel As System.Windows.Forms.Label
    Friend WithEvents MinistryLabel As System.Windows.Forms.Label
    Friend WithEvents BalanceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BalanceLabel As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ActivityComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ActivityLabel As System.Windows.Forms.Label
    Friend WithEvents ChurchRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents MinistryRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents MemberContributionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ChurchPledgeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents ActivityBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ActivityTableAdapter As ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents CompanyInfoTableAdapter As ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsersTableAdapter As ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter
    Friend WithEvents UsersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents PayeeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents DeficitTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ActiviyBudgetTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BudgetLabel As System.Windows.Forms.Label
    Friend WithEvents DialogJournalChequeNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogJournalChequeNoLabel As System.Windows.Forms.Label
    Friend WithEvents MethodLabel As System.Windows.Forms.Label
    Friend WithEvents PymtMethodIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PayButton As System.Windows.Forms.Button
    Friend WithEvents PymtMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodTableAdapter As ChurchManagement.MainDataSetTableAdapters.PymtMethodTableAdapter
    Friend WithEvents CurrentDisbursementTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DisbursedTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents DisbursedLabel As System.Windows.Forms.Label
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents BalanceAvailableTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents AvailableTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents LimitLabel As System.Windows.Forms.Label
End Class
