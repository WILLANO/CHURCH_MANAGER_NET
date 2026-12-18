<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SupplierDialog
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
        Dim DialogProviderActiveLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SupplierDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.DialogProviderAPBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.SplitContainer16 = New System.Windows.Forms.SplitContainer()
        Me.MyTabControl = New System.Windows.Forms.TabControl()
        Me.IdentificationTab = New System.Windows.Forms.TabPage()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogProviderIDNoLabel = New System.Windows.Forms.Label()
        Me.DialogProviderIDNoTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderLegalNameTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderCompanyNameTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderSurnameTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderMiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderFirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderTitleIDLabel = New System.Windows.Forms.Label()
        Me.DialogProviderSurnameLabel = New System.Windows.Forms.Label()
        Me.DialogProviderFirstNameLabel = New System.Windows.Forms.Label()
        Me.DialogProviderLegalNameLabel = New System.Windows.Forms.Label()
        Me.DialogProviderMiddleNameLabel = New System.Windows.Forms.Label()
        Me.DialogProviderCompanyNameLabel = New System.Windows.Forms.Label()
        Me.ActGroupBox = New System.Windows.Forms.GroupBox()
        Me.ExchangeRateLabel = New System.Windows.Forms.Label()
        Me.ExchangeRateTextBox = New System.Windows.Forms.TextBox()
        Me.APIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogProviderAPOpeningBalLabel = New System.Windows.Forms.Label()
        Me.DialogProviderAPIDLabel = New System.Windows.Forms.Label()
        Me.DialogProviderAPOpeningBalTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.DialogProviderPOBoxTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderWebsiteTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderWebsiteLabel = New System.Windows.Forms.Label()
        Me.DialogProviderEmailTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderEmailLabel = New System.Windows.Forms.Label()
        Me.DialogProviderFaxTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderFaxLabel = New System.Windows.Forms.Label()
        Me.DialogProviderTelTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderTelLabel = New System.Windows.Forms.Label()
        Me.DialogProviderTownTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderTownLabel = New System.Windows.Forms.Label()
        Me.EstateTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderLocationLabel = New System.Windows.Forms.Label()
        Me.DialogProviderPostalCodeTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderPostalCodeLabel = New System.Windows.Forms.Label()
        Me.DialogProviderPOBoxLabel = New System.Windows.Forms.Label()
        Me.DialogProviderActiveCheckBox = New System.Windows.Forms.CheckBox()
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
        Me.SplitContainer30 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.DialogProviderProviderIDTextBox = New System.Windows.Forms.TextBox()
        Me.DialogProviderCancelButton = New System.Windows.Forms.Button()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.LoadTimer = New System.Windows.Forms.Timer(Me.components)
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        DialogProviderActiveLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogProviderAPBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer16.Panel1.SuspendLayout()
        Me.SplitContainer16.Panel2.SuspendLayout()
        Me.SplitContainer16.SuspendLayout()
        Me.MyTabControl.SuspendLayout()
        Me.IdentificationTab.SuspendLayout()
        Me.GroupBox7.SuspendLayout()
        Me.ActGroupBox.SuspendLayout()
        Me.GroupBox8.SuspendLayout()
        Me.OtherInformationTab.SuspendLayout()
        Me.PhotosGroupBox.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer30.Panel1.SuspendLayout()
        Me.SplitContainer30.Panel2.SuspendLayout()
        Me.SplitContainer30.SuspendLayout()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DialogProviderActiveLabel
        '
        DialogProviderActiveLabel.AutoSize = True
        DialogProviderActiveLabel.Location = New System.Drawing.Point(449, 20)
        DialogProviderActiveLabel.Name = "DialogProviderActiveLabel"
        DialogProviderActiveLabel.Size = New System.Drawing.Size(40, 13)
        DialogProviderActiveLabel.TabIndex = 3
        DialogProviderActiveLabel.Text = "Active:"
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
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
        '
        'DialogProviderAPBindingSource
        '
        Me.DialogProviderAPBindingSource.DataMember = "Accounts"
        Me.DialogProviderAPBindingSource.DataSource = Me.MyDataSet
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'SplitContainer16
        '
        Me.SplitContainer16.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer16.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer16.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer16.IsSplitterFixed = True
        Me.SplitContainer16.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer16.Name = "SplitContainer16"
        '
        'SplitContainer16.Panel1
        '
        Me.SplitContainer16.Panel1.AutoScroll = True
        Me.SplitContainer16.Panel1.Controls.Add(Me.MyTabControl)
        '
        'SplitContainer16.Panel2
        '
        Me.SplitContainer16.Panel2.Controls.Add(Me.SplitContainer30)
        Me.SplitContainer16.Size = New System.Drawing.Size(804, 562)
        Me.SplitContainer16.SplitterDistance = 689
        Me.SplitContainer16.TabIndex = 0
        '
        'MyTabControl
        '
        Me.MyTabControl.Controls.Add(Me.IdentificationTab)
        Me.MyTabControl.Controls.Add(Me.OtherInformationTab)
        Me.MyTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MyTabControl.Location = New System.Drawing.Point(0, 0)
        Me.MyTabControl.Name = "MyTabControl"
        Me.MyTabControl.SelectedIndex = 0
        Me.MyTabControl.Size = New System.Drawing.Size(685, 558)
        Me.MyTabControl.TabIndex = 212
        '
        'IdentificationTab
        '
        Me.IdentificationTab.Controls.Add(Me.GroupBox7)
        Me.IdentificationTab.Controls.Add(Me.ActGroupBox)
        Me.IdentificationTab.Controls.Add(Me.GroupBox8)
        Me.IdentificationTab.Controls.Add(DialogProviderActiveLabel)
        Me.IdentificationTab.Controls.Add(Me.DialogProviderActiveCheckBox)
        Me.IdentificationTab.Location = New System.Drawing.Point(4, 22)
        Me.IdentificationTab.Name = "IdentificationTab"
        Me.IdentificationTab.Padding = New System.Windows.Forms.Padding(3)
        Me.IdentificationTab.Size = New System.Drawing.Size(677, 532)
        Me.IdentificationTab.TabIndex = 1
        Me.IdentificationTab.Text = "Identification"
        Me.IdentificationTab.UseVisualStyleBackColor = True
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.TitleIDComboBox)
        Me.GroupBox7.Controls.Add(Me.DialogProviderIDNoLabel)
        Me.GroupBox7.Controls.Add(Me.DialogProviderIDNoTextBox)
        Me.GroupBox7.Controls.Add(Me.DialogProviderLegalNameTextBox)
        Me.GroupBox7.Controls.Add(Me.DialogProviderCompanyNameTextBox)
        Me.GroupBox7.Controls.Add(Me.DialogProviderSurnameTextBox)
        Me.GroupBox7.Controls.Add(Me.DialogProviderMiddleNameTextBox)
        Me.GroupBox7.Controls.Add(Me.DialogProviderFirstNameTextBox)
        Me.GroupBox7.Controls.Add(Me.DialogProviderTitleIDLabel)
        Me.GroupBox7.Controls.Add(Me.DialogProviderSurnameLabel)
        Me.GroupBox7.Controls.Add(Me.DialogProviderFirstNameLabel)
        Me.GroupBox7.Controls.Add(Me.DialogProviderLegalNameLabel)
        Me.GroupBox7.Controls.Add(Me.DialogProviderMiddleNameLabel)
        Me.GroupBox7.Controls.Add(Me.DialogProviderCompanyNameLabel)
        Me.GroupBox7.Location = New System.Drawing.Point(6, 6)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(416, 172)
        Me.GroupBox7.TabIndex = 0
        Me.GroupBox7.TabStop = False
        Me.GroupBox7.Text = "Identity"
        '
        'TitleIDComboBox
        '
        Me.TitleIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.TitleIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.TitleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmployeeBindingSource, "TitleID", True))
        Me.TitleIDComboBox.FormattingEnabled = True
        Me.TitleIDComboBox.Location = New System.Drawing.Point(99, 14)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(110, 21)
        Me.TitleIDComboBox.TabIndex = 0
        '
        'DialogProviderIDNoLabel
        '
        Me.DialogProviderIDNoLabel.AutoSize = True
        Me.DialogProviderIDNoLabel.Location = New System.Drawing.Point(9, 147)
        Me.DialogProviderIDNoLabel.Name = "DialogProviderIDNoLabel"
        Me.DialogProviderIDNoLabel.Size = New System.Drawing.Size(38, 13)
        Me.DialogProviderIDNoLabel.TabIndex = 205
        Me.DialogProviderIDNoLabel.Text = "ID No:"
        '
        'DialogProviderIDNoTextBox
        '
        Me.DialogProviderIDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "IDNo", True))
        Me.DialogProviderIDNoTextBox.Location = New System.Drawing.Point(99, 144)
        Me.DialogProviderIDNoTextBox.Name = "DialogProviderIDNoTextBox"
        Me.DialogProviderIDNoTextBox.Size = New System.Drawing.Size(304, 20)
        Me.DialogProviderIDNoTextBox.TabIndex = 6
        '
        'DialogProviderLegalNameTextBox
        '
        Me.DialogProviderLegalNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "LegalName", True))
        Me.DialogProviderLegalNameTextBox.Location = New System.Drawing.Point(99, 118)
        Me.DialogProviderLegalNameTextBox.Name = "DialogProviderLegalNameTextBox"
        Me.DialogProviderLegalNameTextBox.Size = New System.Drawing.Size(304, 20)
        Me.DialogProviderLegalNameTextBox.TabIndex = 5
        '
        'DialogProviderCompanyNameTextBox
        '
        Me.DialogProviderCompanyNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "CompanyName", True))
        Me.DialogProviderCompanyNameTextBox.Location = New System.Drawing.Point(99, 92)
        Me.DialogProviderCompanyNameTextBox.Name = "DialogProviderCompanyNameTextBox"
        Me.DialogProviderCompanyNameTextBox.Size = New System.Drawing.Size(304, 20)
        Me.DialogProviderCompanyNameTextBox.TabIndex = 4
        '
        'DialogProviderSurnameTextBox
        '
        Me.DialogProviderSurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Surname", True))
        Me.DialogProviderSurnameTextBox.Location = New System.Drawing.Point(278, 15)
        Me.DialogProviderSurnameTextBox.Name = "DialogProviderSurnameTextBox"
        Me.DialogProviderSurnameTextBox.Size = New System.Drawing.Size(125, 20)
        Me.DialogProviderSurnameTextBox.TabIndex = 1
        '
        'DialogProviderMiddleNameTextBox
        '
        Me.DialogProviderMiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "MiddleName", True))
        Me.DialogProviderMiddleNameTextBox.Location = New System.Drawing.Point(99, 65)
        Me.DialogProviderMiddleNameTextBox.Name = "DialogProviderMiddleNameTextBox"
        Me.DialogProviderMiddleNameTextBox.Size = New System.Drawing.Size(304, 20)
        Me.DialogProviderMiddleNameTextBox.TabIndex = 3
        '
        'DialogProviderFirstNameTextBox
        '
        Me.DialogProviderFirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "FirstName", True))
        Me.DialogProviderFirstNameTextBox.Location = New System.Drawing.Point(99, 41)
        Me.DialogProviderFirstNameTextBox.Name = "DialogProviderFirstNameTextBox"
        Me.DialogProviderFirstNameTextBox.Size = New System.Drawing.Size(304, 20)
        Me.DialogProviderFirstNameTextBox.TabIndex = 2
        '
        'DialogProviderTitleIDLabel
        '
        Me.DialogProviderTitleIDLabel.AutoSize = True
        Me.DialogProviderTitleIDLabel.Location = New System.Drawing.Point(8, 18)
        Me.DialogProviderTitleIDLabel.Name = "DialogProviderTitleIDLabel"
        Me.DialogProviderTitleIDLabel.Size = New System.Drawing.Size(33, 13)
        Me.DialogProviderTitleIDLabel.TabIndex = 191
        Me.DialogProviderTitleIDLabel.Text = "Title :"
        '
        'DialogProviderSurnameLabel
        '
        Me.DialogProviderSurnameLabel.AutoSize = True
        Me.DialogProviderSurnameLabel.Location = New System.Drawing.Point(220, 18)
        Me.DialogProviderSurnameLabel.Name = "DialogProviderSurnameLabel"
        Me.DialogProviderSurnameLabel.Size = New System.Drawing.Size(52, 13)
        Me.DialogProviderSurnameLabel.TabIndex = 192
        Me.DialogProviderSurnameLabel.Text = "Surname:"
        '
        'DialogProviderFirstNameLabel
        '
        Me.DialogProviderFirstNameLabel.AutoSize = True
        Me.DialogProviderFirstNameLabel.Location = New System.Drawing.Point(8, 44)
        Me.DialogProviderFirstNameLabel.Name = "DialogProviderFirstNameLabel"
        Me.DialogProviderFirstNameLabel.Size = New System.Drawing.Size(60, 13)
        Me.DialogProviderFirstNameLabel.TabIndex = 193
        Me.DialogProviderFirstNameLabel.Text = "First Name:"
        '
        'DialogProviderLegalNameLabel
        '
        Me.DialogProviderLegalNameLabel.AutoSize = True
        Me.DialogProviderLegalNameLabel.Location = New System.Drawing.Point(8, 121)
        Me.DialogProviderLegalNameLabel.Name = "DialogProviderLegalNameLabel"
        Me.DialogProviderLegalNameLabel.Size = New System.Drawing.Size(67, 13)
        Me.DialogProviderLegalNameLabel.TabIndex = 196
        Me.DialogProviderLegalNameLabel.Text = "Legal Name:"
        '
        'DialogProviderMiddleNameLabel
        '
        Me.DialogProviderMiddleNameLabel.AutoSize = True
        Me.DialogProviderMiddleNameLabel.Location = New System.Drawing.Point(8, 68)
        Me.DialogProviderMiddleNameLabel.Name = "DialogProviderMiddleNameLabel"
        Me.DialogProviderMiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        Me.DialogProviderMiddleNameLabel.TabIndex = 194
        Me.DialogProviderMiddleNameLabel.Text = "Middle Name:"
        '
        'DialogProviderCompanyNameLabel
        '
        Me.DialogProviderCompanyNameLabel.AutoSize = True
        Me.DialogProviderCompanyNameLabel.Location = New System.Drawing.Point(9, 95)
        Me.DialogProviderCompanyNameLabel.Name = "DialogProviderCompanyNameLabel"
        Me.DialogProviderCompanyNameLabel.Size = New System.Drawing.Size(85, 13)
        Me.DialogProviderCompanyNameLabel.TabIndex = 195
        Me.DialogProviderCompanyNameLabel.Text = "Company Name:"
        '
        'ActGroupBox
        '
        Me.ActGroupBox.Controls.Add(Me.ExchangeRateLabel)
        Me.ActGroupBox.Controls.Add(Me.ExchangeRateTextBox)
        Me.ActGroupBox.Controls.Add(Me.APIDComboBox)
        Me.ActGroupBox.Controls.Add(Me.DialogProviderAPOpeningBalLabel)
        Me.ActGroupBox.Controls.Add(Me.DialogProviderAPIDLabel)
        Me.ActGroupBox.Controls.Add(Me.DialogProviderAPOpeningBalTextBox)
        Me.ActGroupBox.Location = New System.Drawing.Point(6, 386)
        Me.ActGroupBox.Name = "ActGroupBox"
        Me.ActGroupBox.Size = New System.Drawing.Size(416, 77)
        Me.ActGroupBox.TabIndex = 2
        Me.ActGroupBox.TabStop = False
        Me.ActGroupBox.Text = "Account Details"
        '
        'ExchangeRateLabel
        '
        Me.ExchangeRateLabel.AutoSize = True
        Me.ExchangeRateLabel.Location = New System.Drawing.Point(208, 47)
        Me.ExchangeRateLabel.Name = "ExchangeRateLabel"
        Me.ExchangeRateLabel.Size = New System.Drawing.Size(84, 13)
        Me.ExchangeRateLabel.TabIndex = 137
        Me.ExchangeRateLabel.Text = "Exchange Rate:"
        '
        'ExchangeRateTextBox
        '
        Me.ExchangeRateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "ExchangeRate", True))
        Me.ExchangeRateTextBox.Location = New System.Drawing.Point(303, 44)
        Me.ExchangeRateTextBox.Name = "ExchangeRateTextBox"
        Me.ExchangeRateTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ExchangeRateTextBox.TabIndex = 12
        Me.ExchangeRateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'APIDComboBox
        '
        Me.APIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.APIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.APIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmployeeBindingSource, "APID", True))
        Me.APIDComboBox.FormattingEnabled = True
        Me.APIDComboBox.Location = New System.Drawing.Point(56, 18)
        Me.APIDComboBox.Name = "APIDComboBox"
        Me.APIDComboBox.Size = New System.Drawing.Size(146, 21)
        Me.APIDComboBox.TabIndex = 0
        '
        'DialogProviderAPOpeningBalLabel
        '
        Me.DialogProviderAPOpeningBalLabel.AutoSize = True
        Me.DialogProviderAPOpeningBalLabel.Location = New System.Drawing.Point(208, 21)
        Me.DialogProviderAPOpeningBalLabel.Name = "DialogProviderAPOpeningBalLabel"
        Me.DialogProviderAPOpeningBalLabel.Size = New System.Drawing.Size(90, 13)
        Me.DialogProviderAPOpeningBalLabel.TabIndex = 11
        Me.DialogProviderAPOpeningBalLabel.Text = "A/P Opening Bal:"
        '
        'DialogProviderAPIDLabel
        '
        Me.DialogProviderAPIDLabel.AutoSize = True
        Me.DialogProviderAPIDLabel.Location = New System.Drawing.Point(12, 21)
        Me.DialogProviderAPIDLabel.Name = "DialogProviderAPIDLabel"
        Me.DialogProviderAPIDLabel.Size = New System.Drawing.Size(38, 13)
        Me.DialogProviderAPIDLabel.TabIndex = 9
        Me.DialogProviderAPIDLabel.Text = "Act/P:"
        '
        'DialogProviderAPOpeningBalTextBox
        '
        Me.DialogProviderAPOpeningBalTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "APOpeningBal", True))
        Me.DialogProviderAPOpeningBalTextBox.Location = New System.Drawing.Point(303, 18)
        Me.DialogProviderAPOpeningBalTextBox.Name = "DialogProviderAPOpeningBalTextBox"
        Me.DialogProviderAPOpeningBalTextBox.Size = New System.Drawing.Size(100, 20)
        Me.DialogProviderAPOpeningBalTextBox.TabIndex = 1
        Me.DialogProviderAPOpeningBalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.DialogProviderPOBoxTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderWebsiteTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderWebsiteLabel)
        Me.GroupBox8.Controls.Add(Me.DialogProviderEmailTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderEmailLabel)
        Me.GroupBox8.Controls.Add(Me.DialogProviderFaxTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderFaxLabel)
        Me.GroupBox8.Controls.Add(Me.DialogProviderTelTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderTelLabel)
        Me.GroupBox8.Controls.Add(Me.DialogProviderTownTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderTownLabel)
        Me.GroupBox8.Controls.Add(Me.EstateTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderLocationLabel)
        Me.GroupBox8.Controls.Add(Me.DialogProviderPostalCodeTextBox)
        Me.GroupBox8.Controls.Add(Me.DialogProviderPostalCodeLabel)
        Me.GroupBox8.Controls.Add(Me.DialogProviderPOBoxLabel)
        Me.GroupBox8.Location = New System.Drawing.Point(6, 179)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(416, 206)
        Me.GroupBox8.TabIndex = 1
        Me.GroupBox8.TabStop = False
        Me.GroupBox8.Text = "Address"
        '
        'DialogProviderPOBoxTextBox
        '
        Me.DialogProviderPOBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "POBox", True))
        Me.DialogProviderPOBoxTextBox.Location = New System.Drawing.Point(103, 17)
        Me.DialogProviderPOBoxTextBox.Name = "DialogProviderPOBoxTextBox"
        Me.DialogProviderPOBoxTextBox.Size = New System.Drawing.Size(106, 20)
        Me.DialogProviderPOBoxTextBox.TabIndex = 0
        '
        'DialogProviderWebsiteTextBox
        '
        Me.DialogProviderWebsiteTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Website", True))
        Me.DialogProviderWebsiteTextBox.Location = New System.Drawing.Point(102, 69)
        Me.DialogProviderWebsiteTextBox.Name = "DialogProviderWebsiteTextBox"
        Me.DialogProviderWebsiteTextBox.Size = New System.Drawing.Size(301, 20)
        Me.DialogProviderWebsiteTextBox.TabIndex = 3
        '
        'DialogProviderWebsiteLabel
        '
        Me.DialogProviderWebsiteLabel.AutoSize = True
        Me.DialogProviderWebsiteLabel.Location = New System.Drawing.Point(12, 72)
        Me.DialogProviderWebsiteLabel.Name = "DialogProviderWebsiteLabel"
        Me.DialogProviderWebsiteLabel.Size = New System.Drawing.Size(49, 13)
        Me.DialogProviderWebsiteLabel.TabIndex = 204
        Me.DialogProviderWebsiteLabel.Text = "Website:"
        '
        'DialogProviderEmailTextBox
        '
        Me.DialogProviderEmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Email", True))
        Me.DialogProviderEmailTextBox.Location = New System.Drawing.Point(102, 43)
        Me.DialogProviderEmailTextBox.Name = "DialogProviderEmailTextBox"
        Me.DialogProviderEmailTextBox.Size = New System.Drawing.Size(301, 20)
        Me.DialogProviderEmailTextBox.TabIndex = 2
        '
        'DialogProviderEmailLabel
        '
        Me.DialogProviderEmailLabel.AutoSize = True
        Me.DialogProviderEmailLabel.Location = New System.Drawing.Point(12, 46)
        Me.DialogProviderEmailLabel.Name = "DialogProviderEmailLabel"
        Me.DialogProviderEmailLabel.Size = New System.Drawing.Size(35, 13)
        Me.DialogProviderEmailLabel.TabIndex = 203
        Me.DialogProviderEmailLabel.Text = "Email:"
        '
        'DialogProviderFaxTextBox
        '
        Me.DialogProviderFaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Fax", True))
        Me.DialogProviderFaxTextBox.Location = New System.Drawing.Point(102, 176)
        Me.DialogProviderFaxTextBox.Name = "DialogProviderFaxTextBox"
        Me.DialogProviderFaxTextBox.Size = New System.Drawing.Size(301, 20)
        Me.DialogProviderFaxTextBox.TabIndex = 7
        '
        'DialogProviderFaxLabel
        '
        Me.DialogProviderFaxLabel.AutoSize = True
        Me.DialogProviderFaxLabel.Location = New System.Drawing.Point(12, 179)
        Me.DialogProviderFaxLabel.Name = "DialogProviderFaxLabel"
        Me.DialogProviderFaxLabel.Size = New System.Drawing.Size(27, 13)
        Me.DialogProviderFaxLabel.TabIndex = 202
        Me.DialogProviderFaxLabel.Text = "Fax:"
        '
        'DialogProviderTelTextBox
        '
        Me.DialogProviderTelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Tel", True))
        Me.DialogProviderTelTextBox.Location = New System.Drawing.Point(102, 150)
        Me.DialogProviderTelTextBox.Name = "DialogProviderTelTextBox"
        Me.DialogProviderTelTextBox.Size = New System.Drawing.Size(301, 20)
        Me.DialogProviderTelTextBox.TabIndex = 6
        '
        'DialogProviderTelLabel
        '
        Me.DialogProviderTelLabel.AutoSize = True
        Me.DialogProviderTelLabel.Location = New System.Drawing.Point(12, 153)
        Me.DialogProviderTelLabel.Name = "DialogProviderTelLabel"
        Me.DialogProviderTelLabel.Size = New System.Drawing.Size(61, 13)
        Me.DialogProviderTelLabel.TabIndex = 201
        Me.DialogProviderTelLabel.Text = "Telephone:"
        '
        'DialogProviderTownTextBox
        '
        Me.DialogProviderTownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Town", True))
        Me.DialogProviderTownTextBox.Location = New System.Drawing.Point(102, 124)
        Me.DialogProviderTownTextBox.Name = "DialogProviderTownTextBox"
        Me.DialogProviderTownTextBox.Size = New System.Drawing.Size(301, 20)
        Me.DialogProviderTownTextBox.TabIndex = 5
        '
        'DialogProviderTownLabel
        '
        Me.DialogProviderTownLabel.AutoSize = True
        Me.DialogProviderTownLabel.Location = New System.Drawing.Point(11, 127)
        Me.DialogProviderTownLabel.Name = "DialogProviderTownLabel"
        Me.DialogProviderTownLabel.Size = New System.Drawing.Size(37, 13)
        Me.DialogProviderTownLabel.TabIndex = 200
        Me.DialogProviderTownLabel.Text = "Town:"
        '
        'EstateTextBox
        '
        Me.EstateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "Estate", True))
        Me.EstateTextBox.Location = New System.Drawing.Point(102, 98)
        Me.EstateTextBox.Name = "EstateTextBox"
        Me.EstateTextBox.Size = New System.Drawing.Size(301, 20)
        Me.EstateTextBox.TabIndex = 4
        '
        'DialogProviderLocationLabel
        '
        Me.DialogProviderLocationLabel.AutoSize = True
        Me.DialogProviderLocationLabel.Location = New System.Drawing.Point(11, 101)
        Me.DialogProviderLocationLabel.Name = "DialogProviderLocationLabel"
        Me.DialogProviderLocationLabel.Size = New System.Drawing.Size(40, 13)
        Me.DialogProviderLocationLabel.TabIndex = 199
        Me.DialogProviderLocationLabel.Text = "Estate:"
        '
        'DialogProviderPostalCodeTextBox
        '
        Me.DialogProviderPostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "PostalCode", True))
        Me.DialogProviderPostalCodeTextBox.Location = New System.Drawing.Point(292, 17)
        Me.DialogProviderPostalCodeTextBox.Name = "DialogProviderPostalCodeTextBox"
        Me.DialogProviderPostalCodeTextBox.Size = New System.Drawing.Size(112, 20)
        Me.DialogProviderPostalCodeTextBox.TabIndex = 1
        '
        'DialogProviderPostalCodeLabel
        '
        Me.DialogProviderPostalCodeLabel.AutoSize = True
        Me.DialogProviderPostalCodeLabel.Location = New System.Drawing.Point(217, 20)
        Me.DialogProviderPostalCodeLabel.Name = "DialogProviderPostalCodeLabel"
        Me.DialogProviderPostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        Me.DialogProviderPostalCodeLabel.TabIndex = 198
        Me.DialogProviderPostalCodeLabel.Text = "Postal Code:"
        '
        'DialogProviderPOBoxLabel
        '
        Me.DialogProviderPOBoxLabel.AutoSize = True
        Me.DialogProviderPOBoxLabel.Location = New System.Drawing.Point(12, 20)
        Me.DialogProviderPOBoxLabel.Name = "DialogProviderPOBoxLabel"
        Me.DialogProviderPOBoxLabel.Size = New System.Drawing.Size(46, 13)
        Me.DialogProviderPOBoxLabel.TabIndex = 197
        Me.DialogProviderPOBoxLabel.Text = "PO Box:"
        '
        'DialogProviderActiveCheckBox
        '
        Me.DialogProviderActiveCheckBox.Checked = True
        Me.DialogProviderActiveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.DialogProviderActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmployeeBindingSource, "Active", True))
        Me.DialogProviderActiveCheckBox.Location = New System.Drawing.Point(495, 16)
        Me.DialogProviderActiveCheckBox.Name = "DialogProviderActiveCheckBox"
        Me.DialogProviderActiveCheckBox.Size = New System.Drawing.Size(17, 24)
        Me.DialogProviderActiveCheckBox.TabIndex = 4
        '
        'OtherInformationTab
        '
        Me.OtherInformationTab.Controls.Add(Me.PhotosGroupBox)
        Me.OtherInformationTab.Location = New System.Drawing.Point(4, 22)
        Me.OtherInformationTab.Name = "OtherInformationTab"
        Me.OtherInformationTab.Padding = New System.Windows.Forms.Padding(3)
        Me.OtherInformationTab.Size = New System.Drawing.Size(677, 532)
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
        Me.DelFileButton.Image = Global.ChurchManagement.My.Resources.Resources.delete
        Me.DelFileButton.Location = New System.Drawing.Point(141, 147)
        Me.DelFileButton.Name = "DelFileButton"
        Me.DelFileButton.Size = New System.Drawing.Size(28, 23)
        Me.DelFileButton.TabIndex = 276
        Me.DelFileButton.UseVisualStyleBackColor = True
        '
        'PrintFileButton
        '
        Me.PrintFileButton.Image = Global.ChurchManagement.My.Resources.Resources.Print
        Me.PrintFileButton.Location = New System.Drawing.Point(108, 146)
        Me.PrintFileButton.Name = "PrintFileButton"
        Me.PrintFileButton.Size = New System.Drawing.Size(28, 23)
        Me.PrintFileButton.TabIndex = 275
        Me.PrintFileButton.UseVisualStyleBackColor = True
        '
        'EmailFileButton
        '
        Me.EmailFileButton.Image = Global.ChurchManagement.My.Resources.Resources.email
        Me.EmailFileButton.Location = New System.Drawing.Point(74, 146)
        Me.EmailFileButton.Name = "EmailFileButton"
        Me.EmailFileButton.Size = New System.Drawing.Size(28, 23)
        Me.EmailFileButton.TabIndex = 274
        Me.EmailFileButton.UseVisualStyleBackColor = True
        '
        'RenameFileButton
        '
        Me.RenameFileButton.Image = Global.ChurchManagement.My.Resources.Resources.page_refresh
        Me.RenameFileButton.Location = New System.Drawing.Point(40, 146)
        Me.RenameFileButton.Name = "RenameFileButton"
        Me.RenameFileButton.Size = New System.Drawing.Size(28, 23)
        Me.RenameFileButton.TabIndex = 273
        Me.RenameFileButton.UseVisualStyleBackColor = True
        '
        'AddFileButton
        '
        Me.AddFileButton.Image = Global.ChurchManagement.My.Resources.Resources.add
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
        Me.EnlargeButton.Image = Global.ChurchManagement.My.Resources.Resources.enlarge
        Me.EnlargeButton.Location = New System.Drawing.Point(312, 146)
        Me.EnlargeButton.Name = "EnlargeButton"
        Me.EnlargeButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeButton.TabIndex = 281
        Me.EnlargeButton.UseVisualStyleBackColor = True
        '
        'BackPlayButton
        '
        Me.BackPlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.moveprevious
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
        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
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
        Me.MoveButton.Location = New System.Drawing.Point(175, 146)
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
        'SplitContainer30
        '
        Me.SplitContainer30.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer30.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer30.IsSplitterFixed = True
        Me.SplitContainer30.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer30.Name = "SplitContainer30"
        Me.SplitContainer30.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer30.Panel1
        '
        Me.SplitContainer30.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer30.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer30.Panel1.Controls.Add(Me.DialogProviderProviderIDTextBox)
        '
        'SplitContainer30.Panel2
        '
        Me.SplitContainer30.Panel2.Controls.Add(Me.DialogProviderCancelButton)
        Me.SplitContainer30.Size = New System.Drawing.Size(107, 558)
        Me.SplitContainer30.SplitterDistance = 470
        Me.SplitContainer30.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(15, 16)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(27, 75)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 45
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'DialogProviderProviderIDTextBox
        '
        Me.DialogProviderProviderIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmployeeBindingSource, "EmployeeID", True))
        Me.DialogProviderProviderIDTextBox.Location = New System.Drawing.Point(27, 18)
        Me.DialogProviderProviderIDTextBox.Name = "DialogProviderProviderIDTextBox"
        Me.DialogProviderProviderIDTextBox.Size = New System.Drawing.Size(24, 20)
        Me.DialogProviderProviderIDTextBox.TabIndex = 211
        '
        'DialogProviderCancelButton
        '
        Me.DialogProviderCancelButton.Location = New System.Drawing.Point(15, 26)
        Me.DialogProviderCancelButton.Name = "DialogProviderCancelButton"
        Me.DialogProviderCancelButton.Size = New System.Drawing.Size(75, 23)
        Me.DialogProviderCancelButton.TabIndex = 0
        Me.DialogProviderCancelButton.Text = "Cancel"
        Me.DialogProviderCancelButton.UseVisualStyleBackColor = True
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
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Me.AccountsTableAdapter
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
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
        Me.TableAdapterManager.BranchesTableAdapter = Nothing
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager.CalendarYearTableAdapter = Nothing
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
        Me.TableAdapterManager.EmployeeTableAdapter = Me.EmployeeTableAdapter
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
        Me.TableAdapterManager.JournalBSTableAdapter = Nothing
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
        Me.TableAdapterManager.MemberTypeTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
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
        Me.TableAdapterManager.ProviderTableAdapter = Me.ProviderTableAdapter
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
        Me.TableAdapterManager.UsersTableAdapter = Nothing
        Me.TableAdapterManager.VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.VacancyTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'Timer
        '
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'SupplierDialog
        '
        Me.AcceptButton = Me.SaveButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(804, 562)
        Me.Controls.Add(Me.SplitContainer16)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SupplierDialog"
        Me.Text = " Supplier Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogProviderAPBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer16.Panel1.ResumeLayout(False)
        Me.SplitContainer16.Panel2.ResumeLayout(False)
        Me.SplitContainer16.ResumeLayout(False)
        Me.MyTabControl.ResumeLayout(False)
        Me.IdentificationTab.ResumeLayout(False)
        Me.IdentificationTab.PerformLayout()
        Me.GroupBox7.ResumeLayout(False)
        Me.GroupBox7.PerformLayout()
        Me.ActGroupBox.ResumeLayout(False)
        Me.ActGroupBox.PerformLayout()
        Me.GroupBox8.ResumeLayout(False)
        Me.GroupBox8.PerformLayout()
        Me.OtherInformationTab.ResumeLayout(False)
        Me.PhotosGroupBox.ResumeLayout(False)
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer30.Panel1.ResumeLayout(False)
        Me.SplitContainer30.Panel1.PerformLayout()
        Me.SplitContainer30.Panel2.ResumeLayout(False)
        Me.SplitContainer30.ResumeLayout(False)
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents DialogProviderAPBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents SplitContainer16 As System.Windows.Forms.SplitContainer
    Friend WithEvents ActGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents APIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogProviderAPOpeningBalLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderAPIDLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderAPOpeningBalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox8 As System.Windows.Forms.GroupBox
    Friend WithEvents DialogProviderPOBoxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderWebsiteTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderWebsiteLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderEmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderEmailLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderFaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderFaxLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderTelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderTelLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderTownTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderTownLabel As System.Windows.Forms.Label
    Friend WithEvents EstateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderLocationLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderPostalCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderPostalCodeLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderPOBoxLabel As System.Windows.Forms.Label
    Friend WithEvents GroupBox7 As System.Windows.Forms.GroupBox
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogProviderIDNoLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderIDNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderLegalNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderCompanyNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderSurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderMiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderFirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogProviderTitleIDLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderSurnameLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderFirstNameLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderLegalNameLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderMiddleNameLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderCompanyNameLabel As System.Windows.Forms.Label
    Friend WithEvents DialogProviderActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogProviderProviderIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SplitContainer30 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogProviderCancelButton As System.Windows.Forms.Button
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents ExchangeRateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ExchangeRateLabel As System.Windows.Forms.Label
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents MyTabControl As System.Windows.Forms.TabControl
    Friend WithEvents IdentificationTab As System.Windows.Forms.TabPage
    Friend WithEvents OtherInformationTab As System.Windows.Forms.TabPage
    Friend WithEvents Timer As System.Windows.Forms.Timer
    Friend WithEvents LoadTimer As System.Windows.Forms.Timer
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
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
