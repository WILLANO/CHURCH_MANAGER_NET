<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PastoralDialog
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
        Dim ActiveLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PastoralDialog))
        Me.DialogCustomerDisplayControlPanel = New System.Windows.Forms.SplitContainer()
        Me.MyTabControl = New System.Windows.Forms.TabControl()
        Me.IdentificationTab = New System.Windows.Forms.TabPage()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.DateOfBirthLabel = New System.Windows.Forms.Label()
        Me.DateOfBirthDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.PastoralBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.PPNoLabel = New System.Windows.Forms.Label()
        Me.PPNoTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDLabel = New System.Windows.Forms.Label()
        Me.IDNoTextBox = New System.Windows.Forms.TextBox()
        Me.IDNoLabel = New System.Windows.Forms.Label()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.MiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.SurnameLabel = New System.Windows.Forms.Label()
        Me.FirstNameLabel = New System.Windows.Forms.Label()
        Me.MiddleNameLabel = New System.Windows.Forms.Label()
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox()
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
        Me.DocumentManagementTab = New System.Windows.Forms.TabPage()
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
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.PastoralTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PastoralTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.LoadTimer = New System.Windows.Forms.Timer(Me.components)
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        ActiveLabel = New System.Windows.Forms.Label()
        Me.DialogCustomerDisplayControlPanel.Panel1.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.Panel2.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.SuspendLayout()
        Me.MyTabControl.SuspendLayout()
        Me.IdentificationTab.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.PastoralBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox6.SuspendLayout()
        Me.DocumentManagementTab.SuspendLayout()
        Me.PhotosGroupBox.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ActiveLabel
        '
        ActiveLabel.AutoSize = True
        ActiveLabel.Location = New System.Drawing.Point(453, 18)
        ActiveLabel.Name = "ActiveLabel"
        ActiveLabel.Size = New System.Drawing.Size(40, 13)
        ActiveLabel.TabIndex = 128
        ActiveLabel.Text = "Active:"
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
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.CancelBtn)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.SaveButton)
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.DialogCustomerDisplayControlPanel.Size = New System.Drawing.Size(724, 493)
        Me.DialogCustomerDisplayControlPanel.SplitterDistance = 611
        Me.DialogCustomerDisplayControlPanel.TabIndex = 2
        '
        'MyTabControl
        '
        Me.MyTabControl.Controls.Add(Me.IdentificationTab)
        Me.MyTabControl.Controls.Add(Me.DocumentManagementTab)
        Me.MyTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MyTabControl.Location = New System.Drawing.Point(0, 0)
        Me.MyTabControl.Name = "MyTabControl"
        Me.MyTabControl.SelectedIndex = 0
        Me.MyTabControl.Size = New System.Drawing.Size(607, 489)
        Me.MyTabControl.TabIndex = 137
        '
        'IdentificationTab
        '
        Me.IdentificationTab.AutoScroll = True
        Me.IdentificationTab.Controls.Add(Me.GroupBox5)
        Me.IdentificationTab.Controls.Add(ActiveLabel)
        Me.IdentificationTab.Controls.Add(Me.ActiveCheckBox)
        Me.IdentificationTab.Controls.Add(Me.GroupBox6)
        Me.IdentificationTab.Location = New System.Drawing.Point(4, 22)
        Me.IdentificationTab.Name = "IdentificationTab"
        Me.IdentificationTab.Padding = New System.Windows.Forms.Padding(3)
        Me.IdentificationTab.Size = New System.Drawing.Size(599, 463)
        Me.IdentificationTab.TabIndex = 1
        Me.IdentificationTab.Text = "Identification"
        Me.IdentificationTab.UseVisualStyleBackColor = True
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.DateOfBirthLabel)
        Me.GroupBox5.Controls.Add(Me.DateOfBirthDateTimePicker)
        Me.GroupBox5.Controls.Add(Me.PPNoLabel)
        Me.GroupBox5.Controls.Add(Me.PPNoTextBox)
        Me.GroupBox5.Controls.Add(Me.TitleIDLabel)
        Me.GroupBox5.Controls.Add(Me.IDNoTextBox)
        Me.GroupBox5.Controls.Add(Me.IDNoLabel)
        Me.GroupBox5.Controls.Add(Me.SurnameTextBox)
        Me.GroupBox5.Controls.Add(Me.MiddleNameTextBox)
        Me.GroupBox5.Controls.Add(Me.FirstNameTextBox)
        Me.GroupBox5.Controls.Add(Me.TitleIDComboBox)
        Me.GroupBox5.Controls.Add(Me.SurnameLabel)
        Me.GroupBox5.Controls.Add(Me.FirstNameLabel)
        Me.GroupBox5.Controls.Add(Me.MiddleNameLabel)
        Me.GroupBox5.Location = New System.Drawing.Point(6, 9)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(423, 184)
        Me.GroupBox5.TabIndex = 0
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Identity"
        '
        'DateOfBirthLabel
        '
        Me.DateOfBirthLabel.AutoSize = True
        Me.DateOfBirthLabel.Location = New System.Drawing.Point(8, 153)
        Me.DateOfBirthLabel.Name = "DateOfBirthLabel"
        Me.DateOfBirthLabel.Size = New System.Drawing.Size(71, 13)
        Me.DateOfBirthLabel.TabIndex = 210
        Me.DateOfBirthLabel.Text = "Date Of Birth:"
        '
        'DateOfBirthDateTimePicker
        '
        Me.DateOfBirthDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.PastoralBindingSource, "DateOfBirth", True))
        Me.DateOfBirthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOfBirthDateTimePicker.Location = New System.Drawing.Point(99, 149)
        Me.DateOfBirthDateTimePicker.Name = "DateOfBirthDateTimePicker"
        Me.DateOfBirthDateTimePicker.Size = New System.Drawing.Size(304, 20)
        Me.DateOfBirthDateTimePicker.TabIndex = 209
        '
        'PastoralBindingSource
        '
        Me.PastoralBindingSource.DataMember = "Pastoral"
        Me.PastoralBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PPNoLabel
        '
        Me.PPNoLabel.AutoSize = True
        Me.PPNoLabel.Location = New System.Drawing.Point(8, 126)
        Me.PPNoLabel.Name = "PPNoLabel"
        Me.PPNoLabel.Size = New System.Drawing.Size(69, 13)
        Me.PPNoLabel.TabIndex = 208
        Me.PPNoLabel.Text = "PassPort No:"
        '
        'PPNoTextBox
        '
        Me.PPNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "PPNo", True))
        Me.PPNoTextBox.Location = New System.Drawing.Point(99, 123)
        Me.PPNoTextBox.Name = "PPNoTextBox"
        Me.PPNoTextBox.Size = New System.Drawing.Size(304, 20)
        Me.PPNoTextBox.TabIndex = 7
        '
        'TitleIDLabel
        '
        Me.TitleIDLabel.AutoSize = True
        Me.TitleIDLabel.Location = New System.Drawing.Point(8, 23)
        Me.TitleIDLabel.Name = "TitleIDLabel"
        Me.TitleIDLabel.Size = New System.Drawing.Size(33, 13)
        Me.TitleIDLabel.TabIndex = 136
        Me.TitleIDLabel.Text = "Title :"
        '
        'IDNoTextBox
        '
        Me.IDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "IDNo", True))
        Me.IDNoTextBox.Location = New System.Drawing.Point(98, 97)
        Me.IDNoTextBox.Name = "IDNoTextBox"
        Me.IDNoTextBox.Size = New System.Drawing.Size(305, 20)
        Me.IDNoTextBox.TabIndex = 6
        '
        'IDNoLabel
        '
        Me.IDNoLabel.AutoSize = True
        Me.IDNoLabel.Location = New System.Drawing.Point(8, 100)
        Me.IDNoLabel.Name = "IDNoLabel"
        Me.IDNoLabel.Size = New System.Drawing.Size(41, 13)
        Me.IDNoLabel.TabIndex = 151
        Me.IDNoLabel.Text = "ID No :"
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(266, 19)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(137, 20)
        Me.SurnameTextBox.TabIndex = 1
        '
        'MiddleNameTextBox
        '
        Me.MiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "MiddleName", True))
        Me.MiddleNameTextBox.Location = New System.Drawing.Point(98, 71)
        Me.MiddleNameTextBox.Name = "MiddleNameTextBox"
        Me.MiddleNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.MiddleNameTextBox.TabIndex = 3
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(98, 45)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.FirstNameTextBox.TabIndex = 2
        '
        'TitleIDComboBox
        '
        Me.TitleIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.TitleIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.TitleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.PastoralBindingSource, "TitleID", True))
        Me.TitleIDComboBox.FormattingEnabled = True
        Me.TitleIDComboBox.Location = New System.Drawing.Point(98, 20)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(101, 21)
        Me.TitleIDComboBox.TabIndex = 0
        '
        'SurnameLabel
        '
        Me.SurnameLabel.AutoSize = True
        Me.SurnameLabel.Location = New System.Drawing.Point(205, 23)
        Me.SurnameLabel.Name = "SurnameLabel"
        Me.SurnameLabel.Size = New System.Drawing.Size(55, 13)
        Me.SurnameLabel.TabIndex = 137
        Me.SurnameLabel.Text = "Surname :"
        '
        'FirstNameLabel
        '
        Me.FirstNameLabel.AutoSize = True
        Me.FirstNameLabel.Location = New System.Drawing.Point(8, 48)
        Me.FirstNameLabel.Name = "FirstNameLabel"
        Me.FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        Me.FirstNameLabel.TabIndex = 138
        Me.FirstNameLabel.Text = "First Name:"
        '
        'MiddleNameLabel
        '
        Me.MiddleNameLabel.AutoSize = True
        Me.MiddleNameLabel.Location = New System.Drawing.Point(8, 74)
        Me.MiddleNameLabel.Name = "MiddleNameLabel"
        Me.MiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        Me.MiddleNameLabel.TabIndex = 139
        Me.MiddleNameLabel.Text = "Middle Name:"
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.Checked = True
        Me.ActiveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.PastoralBindingSource, "Active", True))
        Me.ActiveCheckBox.Location = New System.Drawing.Point(505, 17)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.ActiveCheckBox.Size = New System.Drawing.Size(15, 16)
        Me.ActiveCheckBox.TabIndex = 3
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
        Me.GroupBox6.Location = New System.Drawing.Point(6, 199)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(423, 238)
        Me.GroupBox6.TabIndex = 1
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Address"
        '
        'POBoxLabel
        '
        Me.POBoxLabel.AutoSize = True
        Me.POBoxLabel.Location = New System.Drawing.Point(8, 102)
        Me.POBoxLabel.Name = "POBoxLabel"
        Me.POBoxLabel.Size = New System.Drawing.Size(46, 13)
        Me.POBoxLabel.TabIndex = 142
        Me.POBoxLabel.Text = "PO Box:"
        '
        'WebsiteTextBox
        '
        Me.WebsiteTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Website", True))
        Me.WebsiteTextBox.Location = New System.Drawing.Point(98, 73)
        Me.WebsiteTextBox.Name = "WebsiteTextBox"
        Me.WebsiteTextBox.Size = New System.Drawing.Size(305, 20)
        Me.WebsiteTextBox.TabIndex = 2
        '
        'WebsiteLabel
        '
        Me.WebsiteLabel.AutoSize = True
        Me.WebsiteLabel.Location = New System.Drawing.Point(8, 76)
        Me.WebsiteLabel.Name = "WebsiteLabel"
        Me.WebsiteLabel.Size = New System.Drawing.Size(52, 13)
        Me.WebsiteLabel.TabIndex = 150
        Me.WebsiteLabel.Text = "Website :"
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(98, 47)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(305, 20)
        Me.EmailTextBox.TabIndex = 1
        '
        'EmailLabel
        '
        Me.EmailLabel.AutoSize = True
        Me.EmailLabel.Location = New System.Drawing.Point(8, 50)
        Me.EmailLabel.Name = "EmailLabel"
        Me.EmailLabel.Size = New System.Drawing.Size(38, 13)
        Me.EmailLabel.TabIndex = 149
        Me.EmailLabel.Text = "Email :"
        '
        'FaxTextBox
        '
        Me.FaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Fax", True))
        Me.FaxTextBox.Location = New System.Drawing.Point(98, 201)
        Me.FaxTextBox.Name = "FaxTextBox"
        Me.FaxTextBox.Size = New System.Drawing.Size(305, 20)
        Me.FaxTextBox.TabIndex = 8
        '
        'FaxLabel
        '
        Me.FaxLabel.AutoSize = True
        Me.FaxLabel.Location = New System.Drawing.Point(8, 204)
        Me.FaxLabel.Name = "FaxLabel"
        Me.FaxLabel.Size = New System.Drawing.Size(30, 13)
        Me.FaxLabel.TabIndex = 148
        Me.FaxLabel.Text = "Fax :"
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(98, 21)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(305, 20)
        Me.TelTextBox.TabIndex = 0
        '
        'TelLabel
        '
        Me.TelLabel.AutoSize = True
        Me.TelLabel.Location = New System.Drawing.Point(8, 24)
        Me.TelLabel.Name = "TelLabel"
        Me.TelLabel.Size = New System.Drawing.Size(64, 13)
        Me.TelLabel.TabIndex = 147
        Me.TelLabel.Text = "Telephone :"
        '
        'TownTextBox
        '
        Me.TownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Town", True))
        Me.TownTextBox.Location = New System.Drawing.Point(98, 177)
        Me.TownTextBox.Name = "TownTextBox"
        Me.TownTextBox.Size = New System.Drawing.Size(305, 20)
        Me.TownTextBox.TabIndex = 7
        '
        'TownLabel
        '
        Me.TownLabel.AutoSize = True
        Me.TownLabel.Location = New System.Drawing.Point(8, 180)
        Me.TownLabel.Name = "TownLabel"
        Me.TownLabel.Size = New System.Drawing.Size(40, 13)
        Me.TownLabel.TabIndex = 146
        Me.TownLabel.Text = "Town :"
        '
        'RoadTextBox
        '
        Me.RoadTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Road", True))
        Me.RoadTextBox.Location = New System.Drawing.Point(98, 151)
        Me.RoadTextBox.Name = "RoadTextBox"
        Me.RoadTextBox.Size = New System.Drawing.Size(305, 20)
        Me.RoadTextBox.TabIndex = 6
        '
        'RoadLabel
        '
        Me.RoadLabel.AutoSize = True
        Me.RoadLabel.Location = New System.Drawing.Point(8, 154)
        Me.RoadLabel.Name = "RoadLabel"
        Me.RoadLabel.Size = New System.Drawing.Size(39, 13)
        Me.RoadLabel.TabIndex = 145
        Me.RoadLabel.Text = "Road :"
        '
        'EstateTextBox
        '
        Me.EstateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "Estate", True))
        Me.EstateTextBox.Location = New System.Drawing.Point(98, 125)
        Me.EstateTextBox.Name = "EstateTextBox"
        Me.EstateTextBox.Size = New System.Drawing.Size(305, 20)
        Me.EstateTextBox.TabIndex = 5
        '
        'EstateLabel
        '
        Me.EstateLabel.AutoSize = True
        Me.EstateLabel.Location = New System.Drawing.Point(8, 125)
        Me.EstateLabel.Name = "EstateLabel"
        Me.EstateLabel.Size = New System.Drawing.Size(43, 13)
        Me.EstateLabel.TabIndex = 144
        Me.EstateLabel.Text = "Estate :"
        '
        'PostalCodeTextBox
        '
        Me.PostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "PostalCode", True))
        Me.PostalCodeTextBox.Location = New System.Drawing.Point(279, 99)
        Me.PostalCodeTextBox.Name = "PostalCodeTextBox"
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(124, 20)
        Me.PostalCodeTextBox.TabIndex = 4
        '
        'PostalCodeLabel
        '
        Me.PostalCodeLabel.AutoSize = True
        Me.PostalCodeLabel.Location = New System.Drawing.Point(208, 102)
        Me.PostalCodeLabel.Name = "PostalCodeLabel"
        Me.PostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        Me.PostalCodeLabel.TabIndex = 143
        Me.PostalCodeLabel.Text = "Postal Code:"
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PastoralBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(98, 99)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(107, 20)
        Me.POBoxTextBox.TabIndex = 3
        '
        'DocumentManagementTab
        '
        Me.DocumentManagementTab.Controls.Add(Me.PhotosGroupBox)
        Me.DocumentManagementTab.Location = New System.Drawing.Point(4, 22)
        Me.DocumentManagementTab.Name = "DocumentManagementTab"
        Me.DocumentManagementTab.Padding = New System.Windows.Forms.Padding(3)
        Me.DocumentManagementTab.Size = New System.Drawing.Size(599, 463)
        Me.DocumentManagementTab.TabIndex = 0
        Me.DocumentManagementTab.Text = "Document Management"
        Me.DocumentManagementTab.UseVisualStyleBackColor = True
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
        Me.FileListBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.PastoralBindingSource, "AttachedDocuments", True))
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
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(15, 454)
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
        'PastoralTableAdapter
        '
        Me.PastoralTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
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
        Me.TableAdapterManager.PastoralTableAdapter = Me.PastoralTableAdapter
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
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'Timer
        '
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
        '
        'PastoralDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(724, 493)
        Me.Controls.Add(Me.DialogCustomerDisplayControlPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "PastoralDialog"
        Me.Text = " Pastoral Details"
        Me.DialogCustomerDisplayControlPanel.Panel1.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.Panel2.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.Panel2.PerformLayout()
        Me.DialogCustomerDisplayControlPanel.ResumeLayout(False)
        Me.MyTabControl.ResumeLayout(False)
        Me.IdentificationTab.ResumeLayout(False)
        Me.IdentificationTab.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.PastoralBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.DocumentManagementTab.ResumeLayout(False)
        Me.PhotosGroupBox.ResumeLayout(False)
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DialogCustomerDisplayControlPanel As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents MyTabControl As System.Windows.Forms.TabControl
    Friend WithEvents IdentificationTab As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents PPNoLabel As System.Windows.Forms.Label
    Friend WithEvents PPNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TitleIDLabel As System.Windows.Forms.Label
    Friend WithEvents IDNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IDNoLabel As System.Windows.Forms.Label
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SurnameLabel As System.Windows.Forms.Label
    Friend WithEvents FirstNameLabel As System.Windows.Forms.Label
    Friend WithEvents MiddleNameLabel As System.Windows.Forms.Label
    Friend WithEvents ActiveCheckBox As System.Windows.Forms.CheckBox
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
    Friend WithEvents DocumentManagementTab As System.Windows.Forms.TabPage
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
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents PastoralBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PastoralTableAdapter As ChurchManagement.MainDataSetTableAdapters.PastoralTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents DateOfBirthLabel As System.Windows.Forms.Label
    Friend WithEvents DateOfBirthDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents Timer As System.Windows.Forms.Timer
    Friend WithEvents LoadTimer As System.Windows.Forms.Timer
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
End Class
