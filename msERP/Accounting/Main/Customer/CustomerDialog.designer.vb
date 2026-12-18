<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomerDialog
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
        Dim ActiveLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.DialogCustomerDisplayControlPanel = New System.Windows.Forms.SplitContainer()
        Me.MyTabControl = New System.Windows.Forms.TabControl()
        Me.IdentificationTab = New System.Windows.Forms.TabPage()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.PPNoLabel = New System.Windows.Forms.Label()
        Me.PPNoTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDLabel = New System.Windows.Forms.Label()
        Me.IDNoTextBox = New System.Windows.Forms.TextBox()
        Me.IDNoLabel = New System.Windows.Forms.Label()
        Me.LegalNameTextBox = New System.Windows.Forms.TextBox()
        Me.CompanyNameTextBox = New System.Windows.Forms.TextBox()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.MiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.SurnameLabel = New System.Windows.Forms.Label()
        Me.FirstNameLabel = New System.Windows.Forms.Label()
        Me.MiddleNameLabel = New System.Windows.Forms.Label()
        Me.CompanyNameLabel = New System.Windows.Forms.Label()
        Me.LegalNameLabel = New System.Windows.Forms.Label()
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.ActGroupBox = New System.Windows.Forms.GroupBox()
        Me.ExchangeRateLabel = New System.Windows.Forms.Label()
        Me.ExchangeRateTextBox = New System.Windows.Forms.TextBox()
        Me.ARIDComboBox = New System.Windows.Forms.ComboBox()
        Me.AROpeningBalLabel = New System.Windows.Forms.Label()
        Me.ARIDLabel = New System.Windows.Forms.Label()
        Me.AROpeningBalTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.POBoxLabel = New System.Windows.Forms.Label()
        Me.WebsiteTextBox = New System.Windows.Forms.TextBox()
        Me.WebsiteLabel = New System.Windows.Forms.Label()
        Me.EmailTextBox = New System.Windows.Forms.TextBox()
        Me.EmailLabel = New System.Windows.Forms.Label()
        Me.FaxTextBox = New System.Windows.Forms.TextBox()
        Me.FaxLabel = New System.Windows.Forms.Label()
        Me.TelTextBox = New System.Windows.Forms.TextBox()
        Me.TelLabel = New System.Windows.Forms.Label()
        Me.TownTextBox = New System.Windows.Forms.TextBox()
        Me.TownLabel = New System.Windows.Forms.Label()
        Me.RoadTextBox = New System.Windows.Forms.TextBox()
        Me.RoadLabel = New System.Windows.Forms.Label()
        Me.EstateTextBox = New System.Windows.Forms.TextBox()
        Me.EstateLabel = New System.Windows.Forms.Label()
        Me.PostalCodeTextBox = New System.Windows.Forms.TextBox()
        Me.PostalCodeLabel = New System.Windows.Forms.Label()
        Me.POBoxTextBox = New System.Windows.Forms.TextBox()
        Me.OtherInformationTab = New System.Windows.Forms.TabPage()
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
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CustomerIDTextBox = New System.Windows.Forms.TextBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.LoadTimer = New System.Windows.Forms.Timer(Me.components)
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        ActiveLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DialogCustomerDisplayControlPanel.Panel1.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.Panel2.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.SuspendLayout()
        Me.MyTabControl.SuspendLayout()
        Me.IdentificationTab.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.ActGroupBox.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.OtherInformationTab.SuspendLayout()
        Me.PhotosGroupBox.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ActiveLabel
        '
        ActiveLabel.AutoSize = True
        ActiveLabel.Location = New System.Drawing.Point(487, 23)
        ActiveLabel.Name = "ActiveLabel"
        ActiveLabel.Size = New System.Drawing.Size(40, 13)
        ActiveLabel.TabIndex = 128
        ActiveLabel.Text = "Active:"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'CustomerBindingSource
        '
        Me.CustomerBindingSource.DataMember = "Customer"
        Me.CustomerBindingSource.DataSource = Me.MyDataSet
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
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
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.MyTabControl)
        '
        'DialogCustomerDisplayControlPanel.Panel2
        '
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.SplitContainer1)
        Me.DialogCustomerDisplayControlPanel.Size = New System.Drawing.Size(738, 559)
        Me.DialogCustomerDisplayControlPanel.SplitterDistance = 625
        Me.DialogCustomerDisplayControlPanel.TabIndex = 0
        '
        'MyTabControl
        '
        Me.MyTabControl.Controls.Add(Me.IdentificationTab)
        Me.MyTabControl.Controls.Add(Me.OtherInformationTab)
        Me.MyTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MyTabControl.Location = New System.Drawing.Point(0, 0)
        Me.MyTabControl.Name = "MyTabControl"
        Me.MyTabControl.SelectedIndex = 0
        Me.MyTabControl.Size = New System.Drawing.Size(621, 555)
        Me.MyTabControl.TabIndex = 136
        '
        'IdentificationTab
        '
        Me.IdentificationTab.Controls.Add(Me.GroupBox5)
        Me.IdentificationTab.Controls.Add(ActiveLabel)
        Me.IdentificationTab.Controls.Add(Me.ActiveCheckBox)
        Me.IdentificationTab.Controls.Add(Me.ActGroupBox)
        Me.IdentificationTab.Controls.Add(Me.GroupBox6)
        Me.IdentificationTab.Location = New System.Drawing.Point(4, 22)
        Me.IdentificationTab.Name = "IdentificationTab"
        Me.IdentificationTab.Padding = New System.Windows.Forms.Padding(3)
        Me.IdentificationTab.Size = New System.Drawing.Size(613, 529)
        Me.IdentificationTab.TabIndex = 1
        Me.IdentificationTab.Text = "Identification"
        Me.IdentificationTab.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.PPNoLabel)
        Me.GroupBox5.Controls.Add(Me.PPNoTextBox)
        Me.GroupBox5.Controls.Add(Me.TitleIDLabel)
        Me.GroupBox5.Controls.Add(Me.IDNoTextBox)
        Me.GroupBox5.Controls.Add(Me.IDNoLabel)
        Me.GroupBox5.Controls.Add(Me.LegalNameTextBox)
        Me.GroupBox5.Controls.Add(Me.CompanyNameTextBox)
        Me.GroupBox5.Controls.Add(Me.SurnameTextBox)
        Me.GroupBox5.Controls.Add(Me.MiddleNameTextBox)
        Me.GroupBox5.Controls.Add(Me.FirstNameTextBox)
        Me.GroupBox5.Controls.Add(Me.TitleIDComboBox)
        Me.GroupBox5.Controls.Add(Me.SurnameLabel)
        Me.GroupBox5.Controls.Add(Me.FirstNameLabel)
        Me.GroupBox5.Controls.Add(Me.MiddleNameLabel)
        Me.GroupBox5.Controls.Add(Me.CompanyNameLabel)
        Me.GroupBox5.Controls.Add(Me.LegalNameLabel)
        Me.GroupBox5.Location = New System.Drawing.Point(6, 9)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(416, 200)
        Me.GroupBox5.TabIndex = 0
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Identity"
        '
        'PPNoLabel
        '
        Me.PPNoLabel.AutoSize = True
        Me.PPNoLabel.Location = New System.Drawing.Point(8, 174)
        Me.PPNoLabel.Name = "PPNoLabel"
        Me.PPNoLabel.Size = New System.Drawing.Size(69, 13)
        Me.PPNoLabel.TabIndex = 208
        Me.PPNoLabel.Text = "PassPort No:"
        '
        'PPNoTextBox
        '
        Me.PPNoTextBox.Location = New System.Drawing.Point(99, 171)
        Me.PPNoTextBox.Name = "PPNoTextBox"
        Me.PPNoTextBox.Size = New System.Drawing.Size(304, 20)
        Me.PPNoTextBox.TabIndex = 7
        '
        'TitleIDLabel
        '
        Me.TitleIDLabel.AutoSize = True
        Me.TitleIDLabel.Location = New System.Drawing.Point(12, 19)
        Me.TitleIDLabel.Name = "TitleIDLabel"
        Me.TitleIDLabel.Size = New System.Drawing.Size(33, 13)
        Me.TitleIDLabel.TabIndex = 136
        Me.TitleIDLabel.Text = "Title :"
        '
        'IDNoTextBox
        '
        Me.IDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "IDNo", True))
        Me.IDNoTextBox.Location = New System.Drawing.Point(98, 145)
        Me.IDNoTextBox.Name = "IDNoTextBox"
        Me.IDNoTextBox.Size = New System.Drawing.Size(305, 20)
        Me.IDNoTextBox.TabIndex = 6
        '
        'IDNoLabel
        '
        Me.IDNoLabel.AutoSize = True
        Me.IDNoLabel.Location = New System.Drawing.Point(12, 148)
        Me.IDNoLabel.Name = "IDNoLabel"
        Me.IDNoLabel.Size = New System.Drawing.Size(41, 13)
        Me.IDNoLabel.TabIndex = 151
        Me.IDNoLabel.Text = "ID No :"
        '
        'LegalNameTextBox
        '
        Me.LegalNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "LegalName", True))
        Me.LegalNameTextBox.Location = New System.Drawing.Point(98, 119)
        Me.LegalNameTextBox.Name = "LegalNameTextBox"
        Me.LegalNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.LegalNameTextBox.TabIndex = 5
        '
        'CompanyNameTextBox
        '
        Me.CompanyNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "CompanyName", True))
        Me.CompanyNameTextBox.Location = New System.Drawing.Point(98, 93)
        Me.CompanyNameTextBox.Name = "CompanyNameTextBox"
        Me.CompanyNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.CompanyNameTextBox.TabIndex = 4
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(266, 15)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(137, 20)
        Me.SurnameTextBox.TabIndex = 1
        '
        'MiddleNameTextBox
        '
        Me.MiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "MiddleName", True))
        Me.MiddleNameTextBox.Location = New System.Drawing.Point(98, 67)
        Me.MiddleNameTextBox.Name = "MiddleNameTextBox"
        Me.MiddleNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.MiddleNameTextBox.TabIndex = 3
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(98, 41)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.FirstNameTextBox.TabIndex = 2
        '
        'TitleIDComboBox
        '
        Me.TitleIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.TitleIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.TitleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CustomerBindingSource, "TitleID", True))
        Me.TitleIDComboBox.FormattingEnabled = True
        Me.TitleIDComboBox.Location = New System.Drawing.Point(98, 16)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(101, 21)
        Me.TitleIDComboBox.TabIndex = 0
        '
        'SurnameLabel
        '
        Me.SurnameLabel.AutoSize = True
        Me.SurnameLabel.Location = New System.Drawing.Point(205, 19)
        Me.SurnameLabel.Name = "SurnameLabel"
        Me.SurnameLabel.Size = New System.Drawing.Size(55, 13)
        Me.SurnameLabel.TabIndex = 137
        Me.SurnameLabel.Text = "Surname :"
        '
        'FirstNameLabel
        '
        Me.FirstNameLabel.AutoSize = True
        Me.FirstNameLabel.Location = New System.Drawing.Point(12, 44)
        Me.FirstNameLabel.Name = "FirstNameLabel"
        Me.FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        Me.FirstNameLabel.TabIndex = 138
        Me.FirstNameLabel.Text = "First Name:"
        '
        'MiddleNameLabel
        '
        Me.MiddleNameLabel.AutoSize = True
        Me.MiddleNameLabel.Location = New System.Drawing.Point(12, 70)
        Me.MiddleNameLabel.Name = "MiddleNameLabel"
        Me.MiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        Me.MiddleNameLabel.TabIndex = 139
        Me.MiddleNameLabel.Text = "Middle Name:"
        '
        'CompanyNameLabel
        '
        Me.CompanyNameLabel.AutoSize = True
        Me.CompanyNameLabel.Location = New System.Drawing.Point(12, 96)
        Me.CompanyNameLabel.Name = "CompanyNameLabel"
        Me.CompanyNameLabel.Size = New System.Drawing.Size(85, 13)
        Me.CompanyNameLabel.TabIndex = 140
        Me.CompanyNameLabel.Text = "Company Name:"
        '
        'LegalNameLabel
        '
        Me.LegalNameLabel.AutoSize = True
        Me.LegalNameLabel.Location = New System.Drawing.Point(12, 122)
        Me.LegalNameLabel.Name = "LegalNameLabel"
        Me.LegalNameLabel.Size = New System.Drawing.Size(67, 13)
        Me.LegalNameLabel.TabIndex = 141
        Me.LegalNameLabel.Text = "Legal Name:"
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.Checked = True
        Me.ActiveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.CustomerBindingSource, "Active", True))
        Me.ActiveCheckBox.Location = New System.Drawing.Point(539, 22)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.ActiveCheckBox.Size = New System.Drawing.Size(15, 16)
        Me.ActiveCheckBox.TabIndex = 3
        '
        'ActGroupBox
        '
        Me.ActGroupBox.Controls.Add(Me.ExchangeRateLabel)
        Me.ActGroupBox.Controls.Add(Me.ExchangeRateTextBox)
        Me.ActGroupBox.Controls.Add(Me.ARIDComboBox)
        Me.ActGroupBox.Controls.Add(Me.AROpeningBalLabel)
        Me.ActGroupBox.Controls.Add(Me.ARIDLabel)
        Me.ActGroupBox.Controls.Add(Me.AROpeningBalTextBox)
        Me.ActGroupBox.Location = New System.Drawing.Point(6, 441)
        Me.ActGroupBox.Name = "ActGroupBox"
        Me.ActGroupBox.Size = New System.Drawing.Size(416, 74)
        Me.ActGroupBox.TabIndex = 2
        Me.ActGroupBox.TabStop = False
        Me.ActGroupBox.Text = "Account Details"
        '
        'ExchangeRateLabel
        '
        Me.ExchangeRateLabel.AutoSize = True
        Me.ExchangeRateLabel.Location = New System.Drawing.Point(206, 47)
        Me.ExchangeRateLabel.Name = "ExchangeRateLabel"
        Me.ExchangeRateLabel.Size = New System.Drawing.Size(84, 13)
        Me.ExchangeRateLabel.TabIndex = 136
        Me.ExchangeRateLabel.Text = "Exchange Rate:"
        '
        'ExchangeRateTextBox
        '
        Me.ExchangeRateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "ExchangeRate", True))
        Me.ExchangeRateTextBox.Location = New System.Drawing.Point(305, 44)
        Me.ExchangeRateTextBox.Name = "ExchangeRateTextBox"
        Me.ExchangeRateTextBox.Size = New System.Drawing.Size(98, 20)
        Me.ExchangeRateTextBox.TabIndex = 11
        Me.ExchangeRateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ARIDComboBox
        '
        Me.ARIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ARIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ARIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CustomerBindingSource, "ARID", True))
        Me.ARIDComboBox.FormattingEnabled = True
        Me.ARIDComboBox.Location = New System.Drawing.Point(47, 18)
        Me.ARIDComboBox.Name = "ARIDComboBox"
        Me.ARIDComboBox.Size = New System.Drawing.Size(158, 21)
        Me.ARIDComboBox.TabIndex = 0
        '
        'AROpeningBalLabel
        '
        Me.AROpeningBalLabel.AutoSize = True
        Me.AROpeningBalLabel.Location = New System.Drawing.Point(206, 21)
        Me.AROpeningBalLabel.Name = "AROpeningBalLabel"
        Me.AROpeningBalLabel.Size = New System.Drawing.Size(91, 13)
        Me.AROpeningBalLabel.TabIndex = 10
        Me.AROpeningBalLabel.Text = "A/R Opening Bal:"
        '
        'ARIDLabel
        '
        Me.ARIDLabel.AutoSize = True
        Me.ARIDLabel.Location = New System.Drawing.Point(7, 21)
        Me.ARIDLabel.Name = "ARIDLabel"
        Me.ARIDLabel.Size = New System.Drawing.Size(39, 13)
        Me.ARIDLabel.TabIndex = 8
        Me.ARIDLabel.Text = "Act/R:"
        '
        'AROpeningBalTextBox
        '
        Me.AROpeningBalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "AROpeningBal", True))
        Me.AROpeningBalTextBox.Location = New System.Drawing.Point(305, 18)
        Me.AROpeningBalTextBox.Name = "AROpeningBalTextBox"
        Me.AROpeningBalTextBox.Size = New System.Drawing.Size(98, 20)
        Me.AROpeningBalTextBox.TabIndex = 1
        Me.AROpeningBalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.POBoxLabel)
        Me.GroupBox6.Controls.Add(Me.WebsiteTextBox)
        Me.GroupBox6.Controls.Add(Me.WebsiteLabel)
        Me.GroupBox6.Controls.Add(Me.EmailTextBox)
        Me.GroupBox6.Controls.Add(Me.EmailLabel)
        Me.GroupBox6.Controls.Add(Me.FaxTextBox)
        Me.GroupBox6.Controls.Add(Me.FaxLabel)
        Me.GroupBox6.Controls.Add(Me.TelTextBox)
        Me.GroupBox6.Controls.Add(Me.TelLabel)
        Me.GroupBox6.Controls.Add(Me.TownTextBox)
        Me.GroupBox6.Controls.Add(Me.TownLabel)
        Me.GroupBox6.Controls.Add(Me.RoadTextBox)
        Me.GroupBox6.Controls.Add(Me.RoadLabel)
        Me.GroupBox6.Controls.Add(Me.EstateTextBox)
        Me.GroupBox6.Controls.Add(Me.EstateLabel)
        Me.GroupBox6.Controls.Add(Me.PostalCodeTextBox)
        Me.GroupBox6.Controls.Add(Me.PostalCodeLabel)
        Me.GroupBox6.Controls.Add(Me.POBoxTextBox)
        Me.GroupBox6.Location = New System.Drawing.Point(6, 213)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(416, 226)
        Me.GroupBox6.TabIndex = 1
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Address"
        '
        'POBoxLabel
        '
        Me.POBoxLabel.AutoSize = True
        Me.POBoxLabel.Location = New System.Drawing.Point(13, 97)
        Me.POBoxLabel.Name = "POBoxLabel"
        Me.POBoxLabel.Size = New System.Drawing.Size(46, 13)
        Me.POBoxLabel.TabIndex = 142
        Me.POBoxLabel.Text = "PO Box:"
        '
        'WebsiteTextBox
        '
        Me.WebsiteTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Website", True))
        Me.WebsiteTextBox.Location = New System.Drawing.Point(98, 68)
        Me.WebsiteTextBox.Name = "WebsiteTextBox"
        Me.WebsiteTextBox.Size = New System.Drawing.Size(305, 20)
        Me.WebsiteTextBox.TabIndex = 2
        '
        'WebsiteLabel
        '
        Me.WebsiteLabel.AutoSize = True
        Me.WebsiteLabel.Location = New System.Drawing.Point(13, 71)
        Me.WebsiteLabel.Name = "WebsiteLabel"
        Me.WebsiteLabel.Size = New System.Drawing.Size(52, 13)
        Me.WebsiteLabel.TabIndex = 150
        Me.WebsiteLabel.Text = "Website :"
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(98, 42)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(305, 20)
        Me.EmailTextBox.TabIndex = 1
        '
        'EmailLabel
        '
        Me.EmailLabel.AutoSize = True
        Me.EmailLabel.Location = New System.Drawing.Point(13, 45)
        Me.EmailLabel.Name = "EmailLabel"
        Me.EmailLabel.Size = New System.Drawing.Size(38, 13)
        Me.EmailLabel.TabIndex = 149
        Me.EmailLabel.Text = "Email :"
        '
        'FaxTextBox
        '
        Me.FaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Fax", True))
        Me.FaxTextBox.Location = New System.Drawing.Point(98, 196)
        Me.FaxTextBox.Name = "FaxTextBox"
        Me.FaxTextBox.Size = New System.Drawing.Size(305, 20)
        Me.FaxTextBox.TabIndex = 8
        '
        'FaxLabel
        '
        Me.FaxLabel.AutoSize = True
        Me.FaxLabel.Location = New System.Drawing.Point(13, 199)
        Me.FaxLabel.Name = "FaxLabel"
        Me.FaxLabel.Size = New System.Drawing.Size(30, 13)
        Me.FaxLabel.TabIndex = 148
        Me.FaxLabel.Text = "Fax :"
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(98, 16)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(305, 20)
        Me.TelTextBox.TabIndex = 0
        '
        'TelLabel
        '
        Me.TelLabel.AutoSize = True
        Me.TelLabel.Location = New System.Drawing.Point(13, 19)
        Me.TelLabel.Name = "TelLabel"
        Me.TelLabel.Size = New System.Drawing.Size(64, 13)
        Me.TelLabel.TabIndex = 147
        Me.TelLabel.Text = "Telephone :"
        '
        'TownTextBox
        '
        Me.TownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Town", True))
        Me.TownTextBox.Location = New System.Drawing.Point(98, 172)
        Me.TownTextBox.Name = "TownTextBox"
        Me.TownTextBox.Size = New System.Drawing.Size(305, 20)
        Me.TownTextBox.TabIndex = 7
        '
        'TownLabel
        '
        Me.TownLabel.AutoSize = True
        Me.TownLabel.Location = New System.Drawing.Point(13, 175)
        Me.TownLabel.Name = "TownLabel"
        Me.TownLabel.Size = New System.Drawing.Size(40, 13)
        Me.TownLabel.TabIndex = 146
        Me.TownLabel.Text = "Town :"
        '
        'RoadTextBox
        '
        Me.RoadTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Road", True))
        Me.RoadTextBox.Location = New System.Drawing.Point(98, 146)
        Me.RoadTextBox.Name = "RoadTextBox"
        Me.RoadTextBox.Size = New System.Drawing.Size(305, 20)
        Me.RoadTextBox.TabIndex = 6
        '
        'RoadLabel
        '
        Me.RoadLabel.AutoSize = True
        Me.RoadLabel.Location = New System.Drawing.Point(13, 149)
        Me.RoadLabel.Name = "RoadLabel"
        Me.RoadLabel.Size = New System.Drawing.Size(39, 13)
        Me.RoadLabel.TabIndex = 145
        Me.RoadLabel.Text = "Road :"
        '
        'EstateTextBox
        '
        Me.EstateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Estate", True))
        Me.EstateTextBox.Location = New System.Drawing.Point(98, 120)
        Me.EstateTextBox.Name = "EstateTextBox"
        Me.EstateTextBox.Size = New System.Drawing.Size(305, 20)
        Me.EstateTextBox.TabIndex = 5
        '
        'EstateLabel
        '
        Me.EstateLabel.AutoSize = True
        Me.EstateLabel.Location = New System.Drawing.Point(13, 120)
        Me.EstateLabel.Name = "EstateLabel"
        Me.EstateLabel.Size = New System.Drawing.Size(43, 13)
        Me.EstateLabel.TabIndex = 144
        Me.EstateLabel.Text = "Estate :"
        '
        'PostalCodeTextBox
        '
        Me.PostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "PostalCode", True))
        Me.PostalCodeTextBox.Location = New System.Drawing.Point(279, 94)
        Me.PostalCodeTextBox.Name = "PostalCodeTextBox"
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(124, 20)
        Me.PostalCodeTextBox.TabIndex = 4
        '
        'PostalCodeLabel
        '
        Me.PostalCodeLabel.AutoSize = True
        Me.PostalCodeLabel.Location = New System.Drawing.Point(208, 97)
        Me.PostalCodeLabel.Name = "PostalCodeLabel"
        Me.PostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        Me.PostalCodeLabel.TabIndex = 143
        Me.PostalCodeLabel.Text = "Postal Code:"
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(98, 94)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(107, 20)
        Me.POBoxTextBox.TabIndex = 3
        '
        'OtherInformationTab
        '
        Me.OtherInformationTab.Controls.Add(Me.PhotosGroupBox)
        Me.OtherInformationTab.Location = New System.Drawing.Point(4, 22)
        Me.OtherInformationTab.Name = "OtherInformationTab"
        Me.OtherInformationTab.Padding = New System.Windows.Forms.Padding(3)
        Me.OtherInformationTab.Size = New System.Drawing.Size(613, 529)
        Me.OtherInformationTab.TabIndex = 0
        Me.OtherInformationTab.Text = "Other Information"
        Me.OtherInformationTab.UseVisualStyleBackColor = True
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
        Me.PhotosGroupBox.TabIndex = 270
        Me.PhotosGroupBox.TabStop = False
        Me.PhotosGroupBox.Text = "Documents"
        '
        'FileListBox
        '
        Me.FileListBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.CustomerBindingSource, "AttachedDocuments", True))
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
        Me.DelFileButton.Image = Global.ChurchManagement.My.Resources.Resources.delete
        Me.DelFileButton.Location = New System.Drawing.Point(141, 147)
        Me.DelFileButton.Name = "DelFileButton"
        Me.DelFileButton.Size = New System.Drawing.Size(28, 23)
        Me.DelFileButton.TabIndex = 276
        Me.DelFileButton.UseVisualStyleBackColor = True
        '
        'PrintFileButton
        '
        '  Me.PrintFileButton.Image = Global.ChurchManagement.My.Resources.Resources.Print
        Me.PrintFileButton.Location = New System.Drawing.Point(108, 146)
        Me.PrintFileButton.Name = "PrintFileButton"
        Me.PrintFileButton.Size = New System.Drawing.Size(28, 23)
        Me.PrintFileButton.TabIndex = 275
        Me.PrintFileButton.UseVisualStyleBackColor = True
        '
        'EmailFileButton
        '
        '  Me.EmailFileButton.Image = Global.ChurchManagement.My.Resources.Resources.email
        Me.EmailFileButton.Location = New System.Drawing.Point(74, 146)
        Me.EmailFileButton.Name = "EmailFileButton"
        Me.EmailFileButton.Size = New System.Drawing.Size(28, 23)
        Me.EmailFileButton.TabIndex = 274
        Me.EmailFileButton.UseVisualStyleBackColor = True
        '
        'RenameFileButton
        '
        '  Me.RenameFileButton.Image = Global.ChurchManagement.My.Resources.Resources.page_refresh
        Me.RenameFileButton.Location = New System.Drawing.Point(40, 146)
        Me.RenameFileButton.Name = "RenameFileButton"
        Me.RenameFileButton.Size = New System.Drawing.Size(28, 23)
        Me.RenameFileButton.TabIndex = 273
        Me.RenameFileButton.UseVisualStyleBackColor = True
        '
        'AddFileButton
        '
        '   Me.AddFileButton.Image = Global.ChurchManagement.My.Resources.Resources.add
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
        '    Me.EnlargeButton.Image = Global.ChurchManagement.My.Resources.Resources.enlarge
        Me.EnlargeButton.Location = New System.Drawing.Point(312, 146)
        Me.EnlargeButton.Name = "EnlargeButton"
        Me.EnlargeButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeButton.TabIndex = 281
        Me.EnlargeButton.UseVisualStyleBackColor = True
        '
        'BackPlayButton
        '
        Me.BackPlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '   Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.moveprevious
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
        '  Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
        Me.StopButton.Location = New System.Drawing.Point(245, 146)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(25, 23)
        Me.StopButton.TabIndex = 279
        Me.StopButton.UseVisualStyleBackColor = True
        '
        'MoveButton
        '
        Me.MoveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
        '  Me.MoveButton.Location = New System.Drawing.Point(175, 146)
        Me.MoveButton.Name = "MoveButton"
        Me.MoveButton.Size = New System.Drawing.Size(25, 23)
        Me.MoveButton.TabIndex = 277
        Me.MoveButton.UseVisualStyleBackColor = True
        '
        'PlayButton
        '
        Me.PlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        Me.PlayButton.Location = New System.Drawing.Point(270, 146)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(34, 23)
        Me.PlayButton.TabIndex = 280
        Me.PlayButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CustomerIDTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer1.Size = New System.Drawing.Size(105, 555)
        Me.SplitContainer1.SplitterDistance = 467
        Me.SplitContainer1.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(14, 14)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(8, 97)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 94
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CustomerIDTextBox
        '
        Me.CustomerIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "CustomerID", True))
        Me.CustomerIDTextBox.Location = New System.Drawing.Point(33, 17)
        Me.CustomerIDTextBox.Name = "CustomerIDTextBox"
        Me.CustomerIDTextBox.Size = New System.Drawing.Size(37, 20)
        Me.CustomerIDTextBox.TabIndex = 96
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(14, 35)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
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
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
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
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'Timer
        '
        '
        'CustomerDialog
        '
        Me.AcceptButton = Me.SaveButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(738, 559)
        Me.Controls.Add(Me.DialogCustomerDisplayControlPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(500, 400)
        Me.Name = "CustomerDialog"
        Me.Text = " Customer Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DialogCustomerDisplayControlPanel.Panel1.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.Panel2.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.ResumeLayout(False)
        Me.MyTabControl.ResumeLayout(False)
        Me.IdentificationTab.ResumeLayout(False)
        Me.IdentificationTab.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ActGroupBox.ResumeLayout(False)
        Me.ActGroupBox.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.OtherInformationTab.ResumeLayout(False)
        Me.PhotosGroupBox.ResumeLayout(False)
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents DialogCustomerDisplayControlPanel As System.Windows.Forms.SplitContainer
    Friend WithEvents ActGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents ARIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents AROpeningBalLabel As System.Windows.Forms.Label
    Friend WithEvents ARIDLabel As System.Windows.Forms.Label
    Friend WithEvents AROpeningBalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents POBoxLabel As System.Windows.Forms.Label
    Friend WithEvents WebsiteTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WebsiteLabel As System.Windows.Forms.Label
    Friend WithEvents EmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailLabel As System.Windows.Forms.Label
    Friend WithEvents FaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FaxLabel As System.Windows.Forms.Label
    Friend WithEvents TelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelLabel As System.Windows.Forms.Label
    Friend WithEvents TownTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TownLabel As System.Windows.Forms.Label
    Friend WithEvents RoadTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RoadLabel As System.Windows.Forms.Label
    Friend WithEvents EstateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EstateLabel As System.Windows.Forms.Label
    Friend WithEvents PostalCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PostalCodeLabel As System.Windows.Forms.Label
    Friend WithEvents POBoxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents TitleIDLabel As System.Windows.Forms.Label
    Friend WithEvents IDNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IDNoLabel As System.Windows.Forms.Label
    Friend WithEvents LegalNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CompanyNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SurnameLabel As System.Windows.Forms.Label
    Friend WithEvents FirstNameLabel As System.Windows.Forms.Label
    Friend WithEvents MiddleNameLabel As System.Windows.Forms.Label
    Friend WithEvents CompanyNameLabel As System.Windows.Forms.Label
    Friend WithEvents LegalNameLabel As System.Windows.Forms.Label
    Friend WithEvents CustomerIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents PPNoLabel As System.Windows.Forms.Label
    Friend WithEvents PPNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ExchangeRateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents ExchangeRateLabel As System.Windows.Forms.Label
    Friend WithEvents MyTabControl As System.Windows.Forms.TabControl
    Friend WithEvents IdentificationTab As System.Windows.Forms.TabPage
    Friend WithEvents OtherInformationTab As System.Windows.Forms.TabPage
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents Timer As System.Windows.Forms.Timer
    Friend WithEvents LoadTimer As System.Windows.Forms.Timer
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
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
End Class
