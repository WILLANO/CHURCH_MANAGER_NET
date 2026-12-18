<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ActivityDialog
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
        Dim ActivityIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ActivityDialog))
        Me.DialogCustomerDisplayControlPanel = New System.Windows.Forms.SplitContainer()
        Me.DialogItemsDescTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ChurchRadioButton = New System.Windows.Forms.RadioButton()
        Me.ActivityBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.MinistryRadioButton = New System.Windows.Forms.RadioButton()
        Me.OrganizedByIDComboBox = New System.Windows.Forms.ComboBox()
        Me.ParticipantGroupIDLabel = New System.Windows.Forms.Label()
        Me.BalanceLabel = New System.Windows.Forms.Label()
        Me.BalanceTextBox = New System.Windows.Forms.TextBox()
        Me.ExpensesLabel = New System.Windows.Forms.Label()
        Me.ExpensesTextBox = New System.Windows.Forms.TextBox()
        Me.CollectionsLabel = New System.Windows.Forms.Label()
        Me.CollectionsTextBox = New System.Windows.Forms.TextBox()
        Me.BudgetLabel = New System.Windows.Forms.Label()
        Me.BudgetTextBox = New System.Windows.Forms.TextBox()
        Me.ChargedPerLabel = New System.Windows.Forms.Label()
        Me.ChargedPerComboBox = New System.Windows.Forms.ComboBox()
        Me.FeeLabel = New System.Windows.Forms.Label()
        Me.EndDateLabel = New System.Windows.Forms.Label()
        Me.StartDateLabel = New System.Windows.Forms.Label()
        Me.DescriptionLabel = New System.Windows.Forms.Label()
        Me.LocationLabel = New System.Windows.Forms.Label()
        Me.ActivityLabel = New System.Windows.Forms.Label()
        Me.ActivityTextBox = New System.Windows.Forms.TextBox()
        Me.LocationTextBox = New System.Windows.Forms.TextBox()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.FeeTextBox = New System.Windows.Forms.TextBox()
        Me.ClosedCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.ActivityIDTextBox = New System.Windows.Forms.TextBox()
        Me.ActivityTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        ActivityIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.DialogCustomerDisplayControlPanel.Panel1.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.Panel2.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ActivityIDLabel
        '
        ActivityIDLabel.AutoSize = True
        ActivityIDLabel.Location = New System.Drawing.Point(12, 144)
        ActivityIDLabel.Name = "ActivityIDLabel"
        ActivityIDLabel.Size = New System.Drawing.Size(58, 13)
        ActivityIDLabel.TabIndex = 0
        ActivityIDLabel.Text = "Activity ID:"
        ActivityIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(12, 99)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 16
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'DialogCustomerDisplayControlPanel
        '
        Me.DialogCustomerDisplayControlPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DialogCustomerDisplayControlPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DialogCustomerDisplayControlPanel.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.DialogCustomerDisplayControlPanel.IsSplitterFixed = True
        Me.DialogCustomerDisplayControlPanel.Location = New System.Drawing.Point(0, 0)
        Me.DialogCustomerDisplayControlPanel.Name = "DialogCustomerDisplayControlPanel"
        '
        'DialogCustomerDisplayControlPanel.Panel1
        '
        Me.DialogCustomerDisplayControlPanel.Panel1.AutoScroll = True
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.DialogItemsDescTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.GroupBox1)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.BalanceLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.BalanceTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ExpensesLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ExpensesTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.CollectionsLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.CollectionsTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.BudgetLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.BudgetTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ChargedPerLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ChargedPerComboBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.FeeLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.EndDateLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.StartDateLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.DescriptionLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.LocationLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ActivityLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ActivityTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.LocationTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.DescriptionTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.FeeTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ClosedCheckBox)
        '
        'DialogCustomerDisplayControlPanel.Panel2
        '
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.CancelBtn)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.SaveButton)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(LastUpdatedLabel)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(ActivityIDLabel)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.ActivityIDTextBox)
        Me.DialogCustomerDisplayControlPanel.Size = New System.Drawing.Size(618, 436)
        Me.DialogCustomerDisplayControlPanel.SplitterDistance = 505
        Me.DialogCustomerDisplayControlPanel.TabIndex = 4
        '
        'DialogItemsDescTextBox
        '
        Me.DialogItemsDescTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.DialogItemsDescTextBox.Location = New System.Drawing.Point(172, 369)
        Me.DialogItemsDescTextBox.Multiline = True
        Me.DialogItemsDescTextBox.Name = "DialogItemsDescTextBox"
        Me.DialogItemsDescTextBox.ReadOnly = True
        Me.DialogItemsDescTextBox.Size = New System.Drawing.Size(267, 40)
        Me.DialogItemsDescTextBox.TabIndex = 38
        Me.DialogItemsDescTextBox.Text = "By Clicking this Button, It will nolonger be possible to post any Transaction to " & _
            "this Activity"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChurchRadioButton)
        Me.GroupBox1.Controls.Add(Me.MinistryRadioButton)
        Me.GroupBox1.Controls.Add(Me.OrganizedByIDComboBox)
        Me.GroupBox1.Controls.Add(Me.ParticipantGroupIDLabel)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 37)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(445, 75)
        Me.GroupBox1.TabIndex = 36
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Orgarnized By"
        '
        'ChurchRadioButton
        '
        Me.ChurchRadioButton.AutoSize = True
        Me.ChurchRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.ActivityBindingSource, "Church", True))
        Me.ChurchRadioButton.Location = New System.Drawing.Point(216, 19)
        Me.ChurchRadioButton.Name = "ChurchRadioButton"
        Me.ChurchRadioButton.Size = New System.Drawing.Size(59, 17)
        Me.ChurchRadioButton.TabIndex = 27
        Me.ChurchRadioButton.Text = "Church"
        Me.ChurchRadioButton.UseVisualStyleBackColor = True
        '
        'ActivityBindingSource
        '
        Me.ActivityBindingSource.DataMember = "Activity"
        Me.ActivityBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MinistryRadioButton
        '
        Me.MinistryRadioButton.AutoSize = True
        Me.MinistryRadioButton.Checked = True
        Me.MinistryRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.ActivityBindingSource, "Ministry", True))
        Me.MinistryRadioButton.Location = New System.Drawing.Point(103, 19)
        Me.MinistryRadioButton.Name = "MinistryRadioButton"
        Me.MinistryRadioButton.Size = New System.Drawing.Size(60, 17)
        Me.MinistryRadioButton.TabIndex = 26
        Me.MinistryRadioButton.TabStop = True
        Me.MinistryRadioButton.Text = "Ministry"
        Me.MinistryRadioButton.UseVisualStyleBackColor = True
        '
        'OrganizedByIDComboBox
        '
        Me.OrganizedByIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.ActivityBindingSource, "MinistryID", True))
        Me.OrganizedByIDComboBox.FormattingEnabled = True
        Me.OrganizedByIDComboBox.Location = New System.Drawing.Point(103, 42)
        Me.OrganizedByIDComboBox.Name = "OrganizedByIDComboBox"
        Me.OrganizedByIDComboBox.Size = New System.Drawing.Size(333, 21)
        Me.OrganizedByIDComboBox.TabIndex = 25
        '
        'ParticipantGroupIDLabel
        '
        Me.ParticipantGroupIDLabel.AutoSize = True
        Me.ParticipantGroupIDLabel.Location = New System.Drawing.Point(9, 45)
        Me.ParticipantGroupIDLabel.Name = "ParticipantGroupIDLabel"
        Me.ParticipantGroupIDLabel.Size = New System.Drawing.Size(45, 13)
        Me.ParticipantGroupIDLabel.TabIndex = 24
        Me.ParticipantGroupIDLabel.Text = "Ministry:"
        '
        'BalanceLabel
        '
        Me.BalanceLabel.AutoSize = True
        Me.BalanceLabel.Location = New System.Drawing.Point(225, 229)
        Me.BalanceLabel.Name = "BalanceLabel"
        Me.BalanceLabel.Size = New System.Drawing.Size(49, 13)
        Me.BalanceLabel.TabIndex = 35
        Me.BalanceLabel.Text = "Balance:"
        '
        'BalanceTextBox
        '
        Me.BalanceTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.BalanceTextBox.Location = New System.Drawing.Point(300, 226)
        Me.BalanceTextBox.MaxLength = 200
        Me.BalanceTextBox.Name = "BalanceTextBox"
        Me.BalanceTextBox.ReadOnly = True
        Me.BalanceTextBox.Size = New System.Drawing.Size(139, 20)
        Me.BalanceTextBox.TabIndex = 34
        Me.BalanceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ExpensesLabel
        '
        Me.ExpensesLabel.AutoSize = True
        Me.ExpensesLabel.Location = New System.Drawing.Point(12, 229)
        Me.ExpensesLabel.Name = "ExpensesLabel"
        Me.ExpensesLabel.Size = New System.Drawing.Size(56, 13)
        Me.ExpensesLabel.TabIndex = 33
        Me.ExpensesLabel.Text = "Expenses:"
        '
        'ExpensesTextBox
        '
        Me.ExpensesTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.ExpensesTextBox.Location = New System.Drawing.Point(106, 226)
        Me.ExpensesTextBox.MaxLength = 200
        Me.ExpensesTextBox.Name = "ExpensesTextBox"
        Me.ExpensesTextBox.ReadOnly = True
        Me.ExpensesTextBox.Size = New System.Drawing.Size(109, 20)
        Me.ExpensesTextBox.TabIndex = 32
        Me.ExpensesTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'CollectionsLabel
        '
        Me.CollectionsLabel.AutoSize = True
        Me.CollectionsLabel.Location = New System.Drawing.Point(225, 203)
        Me.CollectionsLabel.Name = "CollectionsLabel"
        Me.CollectionsLabel.Size = New System.Drawing.Size(61, 13)
        Me.CollectionsLabel.TabIndex = 31
        Me.CollectionsLabel.Text = "Collections:"
        '
        'CollectionsTextBox
        '
        Me.CollectionsTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.CollectionsTextBox.Location = New System.Drawing.Point(300, 200)
        Me.CollectionsTextBox.MaxLength = 200
        Me.CollectionsTextBox.Name = "CollectionsTextBox"
        Me.CollectionsTextBox.ReadOnly = True
        Me.CollectionsTextBox.Size = New System.Drawing.Size(139, 20)
        Me.CollectionsTextBox.TabIndex = 30
        Me.CollectionsTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BudgetLabel
        '
        Me.BudgetLabel.AutoSize = True
        Me.BudgetLabel.Location = New System.Drawing.Point(12, 203)
        Me.BudgetLabel.Name = "BudgetLabel"
        Me.BudgetLabel.Size = New System.Drawing.Size(44, 13)
        Me.BudgetLabel.TabIndex = 29
        Me.BudgetLabel.Text = "Budget:"
        '
        'BudgetTextBox
        '
        Me.BudgetTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ActivityBindingSource, "Budget", True))
        Me.BudgetTextBox.Location = New System.Drawing.Point(106, 200)
        Me.BudgetTextBox.MaxLength = 200
        Me.BudgetTextBox.Name = "BudgetTextBox"
        Me.BudgetTextBox.Size = New System.Drawing.Size(109, 20)
        Me.BudgetTextBox.TabIndex = 28
        Me.BudgetTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ChargedPerLabel
        '
        Me.ChargedPerLabel.AutoSize = True
        Me.ChargedPerLabel.Location = New System.Drawing.Point(225, 177)
        Me.ChargedPerLabel.Name = "ChargedPerLabel"
        Me.ChargedPerLabel.Size = New System.Drawing.Size(69, 13)
        Me.ChargedPerLabel.TabIndex = 27
        Me.ChargedPerLabel.Text = "Charged Per:"
        '
        'ChargedPerComboBox
        '
        Me.ChargedPerComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.ActivityBindingSource, "ChargedPerID", True))
        Me.ChargedPerComboBox.FormattingEnabled = True
        Me.ChargedPerComboBox.Location = New System.Drawing.Point(300, 174)
        Me.ChargedPerComboBox.Name = "ChargedPerComboBox"
        Me.ChargedPerComboBox.Size = New System.Drawing.Size(139, 21)
        Me.ChargedPerComboBox.TabIndex = 26
        '
        'FeeLabel
        '
        Me.FeeLabel.AutoSize = True
        Me.FeeLabel.Location = New System.Drawing.Point(12, 177)
        Me.FeeLabel.Name = "FeeLabel"
        Me.FeeLabel.Size = New System.Drawing.Size(89, 13)
        Me.FeeLabel.TabIndex = 23
        Me.FeeLabel.Text = "Participation Fee:"
        '
        'EndDateLabel
        '
        Me.EndDateLabel.AutoSize = True
        Me.EndDateLabel.Location = New System.Drawing.Point(225, 148)
        Me.EndDateLabel.Name = "EndDateLabel"
        Me.EndDateLabel.Size = New System.Drawing.Size(55, 13)
        Me.EndDateLabel.TabIndex = 22
        Me.EndDateLabel.Text = "End Date:"
        '
        'StartDateLabel
        '
        Me.StartDateLabel.AutoSize = True
        Me.StartDateLabel.Location = New System.Drawing.Point(12, 148)
        Me.StartDateLabel.Name = "StartDateLabel"
        Me.StartDateLabel.Size = New System.Drawing.Size(58, 13)
        Me.StartDateLabel.TabIndex = 21
        Me.StartDateLabel.Text = "Start Date:"
        '
        'DescriptionLabel
        '
        Me.DescriptionLabel.AutoSize = True
        Me.DescriptionLabel.Location = New System.Drawing.Point(12, 261)
        Me.DescriptionLabel.Name = "DescriptionLabel"
        Me.DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        Me.DescriptionLabel.TabIndex = 20
        Me.DescriptionLabel.Text = "Description:"
        '
        'LocationLabel
        '
        Me.LocationLabel.AutoSize = True
        Me.LocationLabel.Location = New System.Drawing.Point(12, 122)
        Me.LocationLabel.Name = "LocationLabel"
        Me.LocationLabel.Size = New System.Drawing.Size(51, 13)
        Me.LocationLabel.TabIndex = 19
        Me.LocationLabel.Text = "Location:"
        '
        'ActivityLabel
        '
        Me.ActivityLabel.AutoSize = True
        Me.ActivityLabel.Location = New System.Drawing.Point(12, 16)
        Me.ActivityLabel.Name = "ActivityLabel"
        Me.ActivityLabel.Size = New System.Drawing.Size(44, 13)
        Me.ActivityLabel.TabIndex = 18
        Me.ActivityLabel.Text = "Activity:"
        '
        'ActivityTextBox
        '
        Me.ActivityTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ActivityBindingSource, "Activity", True))
        Me.ActivityTextBox.Location = New System.Drawing.Point(106, 13)
        Me.ActivityTextBox.MaxLength = 200
        Me.ActivityTextBox.Name = "ActivityTextBox"
        Me.ActivityTextBox.Size = New System.Drawing.Size(333, 20)
        Me.ActivityTextBox.TabIndex = 3
        '
        'LocationTextBox
        '
        Me.LocationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ActivityBindingSource, "Location", True))
        Me.LocationTextBox.Location = New System.Drawing.Point(106, 119)
        Me.LocationTextBox.MaxLength = 200
        Me.LocationTextBox.Name = "LocationTextBox"
        Me.LocationTextBox.Size = New System.Drawing.Size(333, 20)
        Me.LocationTextBox.TabIndex = 5
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ActivityBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(106, 258)
        Me.DescriptionTextBox.MaxLength = 250
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(333, 92)
        Me.DescriptionTextBox.TabIndex = 7
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.ActivityBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(106, 145)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(109, 20)
        Me.StartDateDateTimePicker.TabIndex = 9
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.ActivityBindingSource, "EndDate", True))
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(300, 145)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(139, 20)
        Me.EndDateDateTimePicker.TabIndex = 11
        '
        'FeeTextBox
        '
        Me.FeeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ActivityBindingSource, "Fee", True))
        Me.FeeTextBox.Location = New System.Drawing.Point(106, 174)
        Me.FeeTextBox.MaxLength = 200
        Me.FeeTextBox.Name = "FeeTextBox"
        Me.FeeTextBox.Size = New System.Drawing.Size(109, 20)
        Me.FeeTextBox.TabIndex = 13
        Me.FeeTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ClosedCheckBox
        '
        Me.ClosedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.ActivityBindingSource, "Closed", True))
        Me.ClosedCheckBox.Location = New System.Drawing.Point(106, 371)
        Me.ClosedCheckBox.Name = "ClosedCheckBox"
        Me.ClosedCheckBox.Size = New System.Drawing.Size(60, 17)
        Me.ClosedCheckBox.TabIndex = 15
        Me.ClosedCheckBox.Text = "Closed"
        Me.ClosedCheckBox.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(15, 397)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(15, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(15, 79)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 94
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.ActivityBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(15, 115)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(71, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 17
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'ActivityIDTextBox
        '
        Me.ActivityIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ActivityBindingSource, "ActivityID", True))
        Me.ActivityIDTextBox.Location = New System.Drawing.Point(15, 166)
        Me.ActivityIDTextBox.Name = "ActivityIDTextBox"
        Me.ActivityIDTextBox.Size = New System.Drawing.Size(53, 20)
        Me.ActivityIDTextBox.TabIndex = 1
        Me.ActivityIDTextBox.Visible = False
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
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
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
        Me.TableAdapterManager.UsersTableAdapter = Nothing
        Me.TableAdapterManager.VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.VacancyTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'ActivityDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(618, 436)
        Me.Controls.Add(Me.DialogCustomerDisplayControlPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ActivityDialog"
        Me.Text = " Activity Details"
        Me.DialogCustomerDisplayControlPanel.Panel1.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.Panel1.PerformLayout()
        Me.DialogCustomerDisplayControlPanel.Panel2.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.Panel2.PerformLayout()
        Me.DialogCustomerDisplayControlPanel.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DialogCustomerDisplayControlPanel As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents ActivityBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ActivityTableAdapter As ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ActivityIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ActivityTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LocationTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents FeeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ClosedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents FeeLabel As System.Windows.Forms.Label
    Friend WithEvents EndDateLabel As System.Windows.Forms.Label
    Friend WithEvents StartDateLabel As System.Windows.Forms.Label
    Friend WithEvents DescriptionLabel As System.Windows.Forms.Label
    Friend WithEvents LocationLabel As System.Windows.Forms.Label
    Friend WithEvents ActivityLabel As System.Windows.Forms.Label
    Friend WithEvents ParticipantGroupIDLabel As System.Windows.Forms.Label
    Friend WithEvents OrganizedByIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents BalanceLabel As System.Windows.Forms.Label
    Friend WithEvents BalanceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ExpensesLabel As System.Windows.Forms.Label
    Friend WithEvents ExpensesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CollectionsLabel As System.Windows.Forms.Label
    Friend WithEvents CollectionsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BudgetLabel As System.Windows.Forms.Label
    Friend WithEvents BudgetTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ChargedPerLabel As System.Windows.Forms.Label
    Friend WithEvents ChargedPerComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ChurchRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents MinistryRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents DialogItemsDescTextBox As System.Windows.Forms.TextBox
End Class
