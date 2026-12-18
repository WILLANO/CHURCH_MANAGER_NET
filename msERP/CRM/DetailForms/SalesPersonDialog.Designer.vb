<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SalesPersonDialog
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
        Dim SalesPersonIDLabel As System.Windows.Forms.Label
        Dim TitleIDLabel As System.Windows.Forms.Label
        Dim FirstNameLabel As System.Windows.Forms.Label
        Dim MiddleNameLabel As System.Windows.Forms.Label
        Dim SurnameLabel As System.Windows.Forms.Label
        Dim POBoxLabel As System.Windows.Forms.Label
        Dim PostalCodeLabel As System.Windows.Forms.Label
        Dim EstateLabel As System.Windows.Forms.Label
        Dim RoadLabel As System.Windows.Forms.Label
        Dim TownLabel As System.Windows.Forms.Label
        Dim TelLabel As System.Windows.Forms.Label
        Dim FaxLabel As System.Windows.Forms.Label
        Dim EmailLabel As System.Windows.Forms.Label
        Dim DateOfEmployementLabel As System.Windows.Forms.Label
        Dim DateOfExitLabel As System.Windows.Forms.Label
        Dim IDNoLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SalesPersonDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.PictureGroupBox = New System.Windows.Forms.GroupBox()
        Me.FacePhotoPictureBox = New System.Windows.Forms.PictureBox()
        Me.SalesPersonBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.LoadPhotoBtn = New System.Windows.Forms.Button()
        Me.PostalAddressGroupBox = New System.Windows.Forms.GroupBox()
        Me.PostalCodeTextBox = New System.Windows.Forms.TextBox()
        Me.POBoxTextBox = New System.Windows.Forms.TextBox()
        Me.OtherDetailsGroupBox = New System.Windows.Forms.GroupBox()
        Me.IDNoTextBox = New System.Windows.Forms.TextBox()
        Me.DateOfExitDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DateOfEmployementDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmailTextBox = New System.Windows.Forms.TextBox()
        Me.PhysicalAdressGroupBox = New System.Windows.Forms.GroupBox()
        Me.FaxTextBox = New System.Windows.Forms.TextBox()
        Me.TelTextBox = New System.Windows.Forms.TextBox()
        Me.TownTextBox = New System.Windows.Forms.TextBox()
        Me.EstateTextBox = New System.Windows.Forms.TextBox()
        Me.RoadTextBox = New System.Windows.Forms.TextBox()
        Me.PersonalDetailsGroupBox = New System.Windows.Forms.GroupBox()
        Me.TitleEditButton = New System.Windows.Forms.Button()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.SalesPersonIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SalesPersonTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesPersonTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.OpenSalesPersonFileDialog = New System.Windows.Forms.OpenFileDialog()
        SalesPersonIDLabel = New System.Windows.Forms.Label()
        TitleIDLabel = New System.Windows.Forms.Label()
        FirstNameLabel = New System.Windows.Forms.Label()
        MiddleNameLabel = New System.Windows.Forms.Label()
        SurnameLabel = New System.Windows.Forms.Label()
        POBoxLabel = New System.Windows.Forms.Label()
        PostalCodeLabel = New System.Windows.Forms.Label()
        EstateLabel = New System.Windows.Forms.Label()
        RoadLabel = New System.Windows.Forms.Label()
        TownLabel = New System.Windows.Forms.Label()
        TelLabel = New System.Windows.Forms.Label()
        FaxLabel = New System.Windows.Forms.Label()
        EmailLabel = New System.Windows.Forms.Label()
        DateOfEmployementLabel = New System.Windows.Forms.Label()
        DateOfExitLabel = New System.Windows.Forms.Label()
        IDNoLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.PictureGroupBox.SuspendLayout()
        CType(Me.FacePhotoPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PostalAddressGroupBox.SuspendLayout()
        Me.OtherDetailsGroupBox.SuspendLayout()
        Me.PhysicalAdressGroupBox.SuspendLayout()
        Me.PersonalDetailsGroupBox.SuspendLayout()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'SalesPersonIDLabel
        '
        SalesPersonIDLabel.AutoSize = True
        SalesPersonIDLabel.Location = New System.Drawing.Point(14, 59)
        SalesPersonIDLabel.Name = "SalesPersonIDLabel"
        SalesPersonIDLabel.Size = New System.Drawing.Size(86, 13)
        SalesPersonIDLabel.TabIndex = 0
        SalesPersonIDLabel.Text = "Sales Person ID:"
        SalesPersonIDLabel.Visible = False
        '
        'TitleIDLabel
        '
        TitleIDLabel.AutoSize = True
        TitleIDLabel.Location = New System.Drawing.Point(6, 30)
        TitleIDLabel.Name = "TitleIDLabel"
        TitleIDLabel.Size = New System.Drawing.Size(33, 13)
        TitleIDLabel.TabIndex = 2
        TitleIDLabel.Text = "Title :"
        '
        'FirstNameLabel
        '
        FirstNameLabel.AutoSize = True
        FirstNameLabel.Location = New System.Drawing.Point(6, 56)
        FirstNameLabel.Name = "FirstNameLabel"
        FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        FirstNameLabel.TabIndex = 4
        FirstNameLabel.Text = "First Name:"
        '
        'MiddleNameLabel
        '
        MiddleNameLabel.AutoSize = True
        MiddleNameLabel.Location = New System.Drawing.Point(6, 82)
        MiddleNameLabel.Name = "MiddleNameLabel"
        MiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        MiddleNameLabel.TabIndex = 6
        MiddleNameLabel.Text = "Middle Name:"
        '
        'SurnameLabel
        '
        SurnameLabel.AutoSize = True
        SurnameLabel.Location = New System.Drawing.Point(6, 108)
        SurnameLabel.Name = "SurnameLabel"
        SurnameLabel.Size = New System.Drawing.Size(52, 13)
        SurnameLabel.TabIndex = 8
        SurnameLabel.Text = "Surname:"
        '
        'POBoxLabel
        '
        POBoxLabel.AutoSize = True
        POBoxLabel.Location = New System.Drawing.Point(18, 27)
        POBoxLabel.Name = "POBoxLabel"
        POBoxLabel.Size = New System.Drawing.Size(43, 13)
        POBoxLabel.TabIndex = 10
        POBoxLabel.Text = "POBox:"
        '
        'PostalCodeLabel
        '
        PostalCodeLabel.AutoSize = True
        PostalCodeLabel.Location = New System.Drawing.Point(18, 53)
        PostalCodeLabel.Name = "PostalCodeLabel"
        PostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        PostalCodeLabel.TabIndex = 12
        PostalCodeLabel.Text = "Postal Code:"
        '
        'EstateLabel
        '
        EstateLabel.AutoSize = True
        EstateLabel.Location = New System.Drawing.Point(24, 26)
        EstateLabel.Name = "EstateLabel"
        EstateLabel.Size = New System.Drawing.Size(40, 13)
        EstateLabel.TabIndex = 14
        EstateLabel.Text = "Estate:"
        '
        'RoadLabel
        '
        RoadLabel.AutoSize = True
        RoadLabel.Location = New System.Drawing.Point(24, 52)
        RoadLabel.Name = "RoadLabel"
        RoadLabel.Size = New System.Drawing.Size(36, 13)
        RoadLabel.TabIndex = 16
        RoadLabel.Text = "Road:"
        '
        'TownLabel
        '
        TownLabel.AutoSize = True
        TownLabel.Location = New System.Drawing.Point(24, 78)
        TownLabel.Name = "TownLabel"
        TownLabel.Size = New System.Drawing.Size(37, 13)
        TownLabel.TabIndex = 18
        TownLabel.Text = "Town:"
        '
        'TelLabel
        '
        TelLabel.AutoSize = True
        TelLabel.Location = New System.Drawing.Point(24, 107)
        TelLabel.Name = "TelLabel"
        TelLabel.Size = New System.Drawing.Size(25, 13)
        TelLabel.TabIndex = 20
        TelLabel.Text = "Tel:"
        '
        'FaxLabel
        '
        FaxLabel.AutoSize = True
        FaxLabel.Location = New System.Drawing.Point(24, 133)
        FaxLabel.Name = "FaxLabel"
        FaxLabel.Size = New System.Drawing.Size(27, 13)
        FaxLabel.TabIndex = 22
        FaxLabel.Text = "Fax:"
        '
        'EmailLabel
        '
        EmailLabel.AutoSize = True
        EmailLabel.Location = New System.Drawing.Point(6, 29)
        EmailLabel.Name = "EmailLabel"
        EmailLabel.Size = New System.Drawing.Size(35, 13)
        EmailLabel.TabIndex = 24
        EmailLabel.Text = "Email:"
        '
        'DateOfEmployementLabel
        '
        DateOfEmployementLabel.AutoSize = True
        DateOfEmployementLabel.Location = New System.Drawing.Point(6, 56)
        DateOfEmployementLabel.Name = "DateOfEmployementLabel"
        DateOfEmployementLabel.Size = New System.Drawing.Size(113, 13)
        DateOfEmployementLabel.TabIndex = 26
        DateOfEmployementLabel.Text = "Date Of Employement:"
        '
        'DateOfExitLabel
        '
        DateOfExitLabel.AutoSize = True
        DateOfExitLabel.Location = New System.Drawing.Point(6, 82)
        DateOfExitLabel.Name = "DateOfExitLabel"
        DateOfExitLabel.Size = New System.Drawing.Size(67, 13)
        DateOfExitLabel.TabIndex = 28
        DateOfExitLabel.Text = "Date Of Exit:"
        '
        'IDNoLabel
        '
        IDNoLabel.AutoSize = True
        IDNoLabel.Location = New System.Drawing.Point(6, 107)
        IDNoLabel.Name = "IDNoLabel"
        IDNoLabel.Size = New System.Drawing.Size(35, 13)
        IDNoLabel.TabIndex = 30
        IDNoLabel.Text = "IDNo:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(19, 116)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 32
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.PictureGroupBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PostalAddressGroupBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.OtherDetailsGroupBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PhysicalAdressGroupBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.PersonalDetailsGroupBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(911, 615)
        Me.SplitContainer1.SplitterDistance = 799
        Me.SplitContainer1.TabIndex = 5
        '
        'PictureGroupBox
        '
        Me.PictureGroupBox.Controls.Add(Me.FacePhotoPictureBox)
        Me.PictureGroupBox.Controls.Add(Me.LoadPhotoBtn)
        Me.PictureGroupBox.Location = New System.Drawing.Point(392, 284)
        Me.PictureGroupBox.Name = "PictureGroupBox"
        Me.PictureGroupBox.Size = New System.Drawing.Size(399, 71)
        Me.PictureGroupBox.TabIndex = 48
        Me.PictureGroupBox.TabStop = False
        Me.PictureGroupBox.Text = "Picture"
        '
        'FacePhotoPictureBox
        '
        Me.FacePhotoPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("Image", Me.SalesPersonBindingSource, "FacePhoto", True))
        Me.FacePhotoPictureBox.Location = New System.Drawing.Point(271, 12)
        Me.FacePhotoPictureBox.Name = "FacePhotoPictureBox"
        Me.FacePhotoPictureBox.Size = New System.Drawing.Size(87, 53)
        Me.FacePhotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.FacePhotoPictureBox.TabIndex = 38
        Me.FacePhotoPictureBox.TabStop = False
        '
        'SalesPersonBindingSource
        '
        Me.SalesPersonBindingSource.DataMember = "SalesPerson"
        Me.SalesPersonBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LoadPhotoBtn
        '
        Me.LoadPhotoBtn.Location = New System.Drawing.Point(159, 42)
        Me.LoadPhotoBtn.Name = "LoadPhotoBtn"
        Me.LoadPhotoBtn.Size = New System.Drawing.Size(90, 23)
        Me.LoadPhotoBtn.TabIndex = 0
        Me.LoadPhotoBtn.Text = "Load Photo..."
        Me.LoadPhotoBtn.UseVisualStyleBackColor = True
        '
        'PostalAddressGroupBox
        '
        Me.PostalAddressGroupBox.Controls.Add(POBoxLabel)
        Me.PostalAddressGroupBox.Controls.Add(Me.PostalCodeTextBox)
        Me.PostalAddressGroupBox.Controls.Add(PostalCodeLabel)
        Me.PostalAddressGroupBox.Controls.Add(Me.POBoxTextBox)
        Me.PostalAddressGroupBox.Location = New System.Drawing.Point(392, 192)
        Me.PostalAddressGroupBox.Name = "PostalAddressGroupBox"
        Me.PostalAddressGroupBox.Size = New System.Drawing.Size(399, 86)
        Me.PostalAddressGroupBox.TabIndex = 47
        Me.PostalAddressGroupBox.TabStop = False
        Me.PostalAddressGroupBox.Text = "Postal Address"
        '
        'PostalCodeTextBox
        '
        Me.PostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "PostalCode", True))
        Me.PostalCodeTextBox.Location = New System.Drawing.Point(137, 50)
        Me.PostalCodeTextBox.Name = "PostalCodeTextBox"
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(233, 20)
        Me.PostalCodeTextBox.TabIndex = 1
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(137, 24)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(233, 20)
        Me.POBoxTextBox.TabIndex = 0
        '
        'OtherDetailsGroupBox
        '
        Me.OtherDetailsGroupBox.Controls.Add(EmailLabel)
        Me.OtherDetailsGroupBox.Controls.Add(Me.IDNoTextBox)
        Me.OtherDetailsGroupBox.Controls.Add(IDNoLabel)
        Me.OtherDetailsGroupBox.Controls.Add(Me.DateOfExitDateTimePicker)
        Me.OtherDetailsGroupBox.Controls.Add(DateOfExitLabel)
        Me.OtherDetailsGroupBox.Controls.Add(Me.DateOfEmployementDateTimePicker)
        Me.OtherDetailsGroupBox.Controls.Add(DateOfEmployementLabel)
        Me.OtherDetailsGroupBox.Controls.Add(Me.EmailTextBox)
        Me.OtherDetailsGroupBox.Location = New System.Drawing.Point(14, 192)
        Me.OtherDetailsGroupBox.Name = "OtherDetailsGroupBox"
        Me.OtherDetailsGroupBox.Size = New System.Drawing.Size(366, 163)
        Me.OtherDetailsGroupBox.TabIndex = 46
        Me.OtherDetailsGroupBox.TabStop = False
        Me.OtherDetailsGroupBox.Text = "Other Details"
        '
        'IDNoTextBox
        '
        Me.IDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "IDNo", True))
        Me.IDNoTextBox.Location = New System.Drawing.Point(125, 104)
        Me.IDNoTextBox.Name = "IDNoTextBox"
        Me.IDNoTextBox.Size = New System.Drawing.Size(233, 20)
        Me.IDNoTextBox.TabIndex = 3
        '
        'DateOfExitDateTimePicker
        '
        Me.DateOfExitDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SalesPersonBindingSource, "DateOfExit", True))
        Me.DateOfExitDateTimePicker.Location = New System.Drawing.Point(125, 78)
        Me.DateOfExitDateTimePicker.Name = "DateOfExitDateTimePicker"
        Me.DateOfExitDateTimePicker.Size = New System.Drawing.Size(233, 20)
        Me.DateOfExitDateTimePicker.TabIndex = 2
        '
        'DateOfEmployementDateTimePicker
        '
        Me.DateOfEmployementDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SalesPersonBindingSource, "DateOfEmployement", True))
        Me.DateOfEmployementDateTimePicker.Location = New System.Drawing.Point(125, 52)
        Me.DateOfEmployementDateTimePicker.Name = "DateOfEmployementDateTimePicker"
        Me.DateOfEmployementDateTimePicker.Size = New System.Drawing.Size(233, 20)
        Me.DateOfEmployementDateTimePicker.TabIndex = 1
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(125, 26)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(233, 20)
        Me.EmailTextBox.TabIndex = 0
        '
        'PhysicalAdressGroupBox
        '
        Me.PhysicalAdressGroupBox.Controls.Add(EstateLabel)
        Me.PhysicalAdressGroupBox.Controls.Add(Me.FaxTextBox)
        Me.PhysicalAdressGroupBox.Controls.Add(FaxLabel)
        Me.PhysicalAdressGroupBox.Controls.Add(Me.TelTextBox)
        Me.PhysicalAdressGroupBox.Controls.Add(TelLabel)
        Me.PhysicalAdressGroupBox.Controls.Add(Me.TownTextBox)
        Me.PhysicalAdressGroupBox.Controls.Add(TownLabel)
        Me.PhysicalAdressGroupBox.Controls.Add(Me.EstateTextBox)
        Me.PhysicalAdressGroupBox.Controls.Add(Me.RoadTextBox)
        Me.PhysicalAdressGroupBox.Controls.Add(RoadLabel)
        Me.PhysicalAdressGroupBox.Location = New System.Drawing.Point(392, 10)
        Me.PhysicalAdressGroupBox.Name = "PhysicalAdressGroupBox"
        Me.PhysicalAdressGroupBox.Size = New System.Drawing.Size(399, 159)
        Me.PhysicalAdressGroupBox.TabIndex = 0
        Me.PhysicalAdressGroupBox.TabStop = False
        Me.PhysicalAdressGroupBox.Text = "Physical Address"
        '
        'FaxTextBox
        '
        Me.FaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "Fax", True))
        Me.FaxTextBox.Location = New System.Drawing.Point(143, 130)
        Me.FaxTextBox.Name = "FaxTextBox"
        Me.FaxTextBox.Size = New System.Drawing.Size(233, 20)
        Me.FaxTextBox.TabIndex = 4
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(143, 104)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(233, 20)
        Me.TelTextBox.TabIndex = 3
        '
        'TownTextBox
        '
        Me.TownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "Town", True))
        Me.TownTextBox.Location = New System.Drawing.Point(143, 75)
        Me.TownTextBox.Name = "TownTextBox"
        Me.TownTextBox.Size = New System.Drawing.Size(233, 20)
        Me.TownTextBox.TabIndex = 2
        '
        'EstateTextBox
        '
        Me.EstateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "Estate", True))
        Me.EstateTextBox.Location = New System.Drawing.Point(143, 23)
        Me.EstateTextBox.Name = "EstateTextBox"
        Me.EstateTextBox.Size = New System.Drawing.Size(233, 20)
        Me.EstateTextBox.TabIndex = 0
        '
        'RoadTextBox
        '
        Me.RoadTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "Road", True))
        Me.RoadTextBox.Location = New System.Drawing.Point(143, 49)
        Me.RoadTextBox.Name = "RoadTextBox"
        Me.RoadTextBox.Size = New System.Drawing.Size(233, 20)
        Me.RoadTextBox.TabIndex = 1
        '
        'PersonalDetailsGroupBox
        '
        Me.PersonalDetailsGroupBox.Controls.Add(TitleIDLabel)
        Me.PersonalDetailsGroupBox.Controls.Add(Me.TitleEditButton)
        Me.PersonalDetailsGroupBox.Controls.Add(Me.SurnameTextBox)
        Me.PersonalDetailsGroupBox.Controls.Add(Me.TitleIDComboBox)
        Me.PersonalDetailsGroupBox.Controls.Add(SurnameLabel)
        Me.PersonalDetailsGroupBox.Controls.Add(Me.MiddleNameTextBox)
        Me.PersonalDetailsGroupBox.Controls.Add(FirstNameLabel)
        Me.PersonalDetailsGroupBox.Controls.Add(MiddleNameLabel)
        Me.PersonalDetailsGroupBox.Controls.Add(Me.FirstNameTextBox)
        Me.PersonalDetailsGroupBox.Location = New System.Drawing.Point(17, 10)
        Me.PersonalDetailsGroupBox.Name = "PersonalDetailsGroupBox"
        Me.PersonalDetailsGroupBox.Size = New System.Drawing.Size(366, 159)
        Me.PersonalDetailsGroupBox.TabIndex = 44
        Me.PersonalDetailsGroupBox.TabStop = False
        Me.PersonalDetailsGroupBox.Text = "Personal Details"
        '
        'TitleEditButton
        '
        Me.TitleEditButton.Location = New System.Drawing.Point(331, 26)
        Me.TitleEditButton.Name = "TitleEditButton"
        Me.TitleEditButton.Size = New System.Drawing.Size(27, 21)
        Me.TitleEditButton.TabIndex = 43
        Me.TitleEditButton.Text = "---"
        Me.TitleEditButton.UseVisualStyleBackColor = True
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(125, 105)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(233, 20)
        Me.SurnameTextBox.TabIndex = 3
        '
        'TitleIDComboBox
        '
        Me.TitleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.SalesPersonBindingSource, "TitleID", True))
        Me.TitleIDComboBox.DataSource = Me.TitleBindingSource
        Me.TitleIDComboBox.DisplayMember = "Title"
        Me.TitleIDComboBox.FormattingEnabled = True
        Me.TitleIDComboBox.Location = New System.Drawing.Point(125, 26)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.TitleIDComboBox.TabIndex = 0
        Me.TitleIDComboBox.ValueMember = "TitleID"
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataset
        '
        'MiddleNameTextBox
        '
        Me.MiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "MiddleName", True))
        Me.MiddleNameTextBox.Location = New System.Drawing.Point(125, 79)
        Me.MiddleNameTextBox.Name = "MiddleNameTextBox"
        Me.MiddleNameTextBox.Size = New System.Drawing.Size(233, 20)
        Me.MiddleNameTextBox.TabIndex = 2
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(125, 53)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(233, 20)
        Me.FirstNameTextBox.TabIndex = 1
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(SalesPersonIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SalesPersonIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(104, 611)
        Me.SplitContainer2.SplitterDistance = 564
        Me.SplitContainer2.TabIndex = 44
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(9, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(91, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(34, 175)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 42
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'SalesPersonIDTextBox
        '
        Me.SalesPersonIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesPersonBindingSource, "SalesPersonID", True))
        Me.SalesPersonIDTextBox.Location = New System.Drawing.Point(47, 90)
        Me.SalesPersonIDTextBox.Name = "SalesPersonIDTextBox"
        Me.SalesPersonIDTextBox.Size = New System.Drawing.Size(28, 20)
        Me.SalesPersonIDTextBox.TabIndex = 1
        Me.SalesPersonIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SalesPersonBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(34, 149)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(28, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 33
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(9, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(91, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SalesPersonTableAdapter
        '
        Me.SalesPersonTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'OpenSalesPersonFileDialog
        '
        Me.OpenSalesPersonFileDialog.FileName = "OpenFileDialog1"
        '
        'SalesPersonDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ClientSize = New System.Drawing.Size(911, 615)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SalesPersonDialog"
        Me.Text = "Sales Person Details"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.PictureGroupBox.ResumeLayout(False)
        CType(Me.FacePhotoPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PostalAddressGroupBox.ResumeLayout(False)
        Me.PostalAddressGroupBox.PerformLayout()
        Me.OtherDetailsGroupBox.ResumeLayout(False)
        Me.OtherDetailsGroupBox.PerformLayout()
        Me.PhysicalAdressGroupBox.ResumeLayout(False)
        Me.PhysicalAdressGroupBox.PerformLayout()
        Me.PersonalDetailsGroupBox.ResumeLayout(False)
        Me.PersonalDetailsGroupBox.PerformLayout()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents SalesPersonBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesPersonTableAdapter As MainDataSetTableAdapters.SalesPersonTableAdapter
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents POBoxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PostalCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EstateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RoadTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TownTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateOfEmployementDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateOfExitDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents IDNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SalesPersonIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleEditButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents PostalAddressGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents OtherDetailsGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents PhysicalAdressGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents PersonalDetailsGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents PictureGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents FacePhotoPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents LoadPhotoBtn As System.Windows.Forms.Button
    Friend WithEvents OpenSalesPersonFileDialog As System.Windows.Forms.OpenFileDialog
End Class
