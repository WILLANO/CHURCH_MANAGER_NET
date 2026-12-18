<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OtherDialog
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
        Dim OtherIDLabel As System.Windows.Forms.Label
        Dim FirstNameLabel As System.Windows.Forms.Label
        Dim MiddleNameLabel As System.Windows.Forms.Label
        Dim SurnameLabel As System.Windows.Forms.Label
        Dim TitleIDLabel As System.Windows.Forms.Label
        Dim CompanyNameLabel As System.Windows.Forms.Label
        Dim LegalNameLabel As System.Windows.Forms.Label
        Dim POBoxLabel As System.Windows.Forms.Label
        Dim PostalCodeLabel As System.Windows.Forms.Label
        Dim EstateLabel As System.Windows.Forms.Label
        Dim RoadLabel As System.Windows.Forms.Label
        Dim TownLabel As System.Windows.Forms.Label
        Dim TelLabel As System.Windows.Forms.Label
        Dim FaxLabel As System.Windows.Forms.Label
        Dim EmailLabel As System.Windows.Forms.Label
        Dim WebsiteLabel As System.Windows.Forms.Label
        Dim IDNoLabel As System.Windows.Forms.Label
        Dim ActiveLabel As System.Windows.Forms.Label
        Dim FacePhotoLabel As System.Windows.Forms.Label
        Dim LastEditedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OtherDialog))
        Me.DialogCustomerDisplayControlPanel = New System.Windows.Forms.SplitContainer()
        Me.ConvertButton = New System.Windows.Forms.Button()
        Me.cmdLoadPhoto = New System.Windows.Forms.Button()
        Me.OtherIDTextBox = New System.Windows.Forms.TextBox()
        Me.OtherBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.FacePhotoPictureBox = New System.Windows.Forms.PictureBox()
        Me.LastEditedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.TelTextBox = New System.Windows.Forms.TextBox()
        Me.FaxTextBox = New System.Windows.Forms.TextBox()
        Me.EstateTextBox = New System.Windows.Forms.TextBox()
        Me.EmailTextBox = New System.Windows.Forms.TextBox()
        Me.RoadTextBox = New System.Windows.Forms.TextBox()
        Me.POBoxTextBox = New System.Windows.Forms.TextBox()
        Me.TownTextBox = New System.Windows.Forms.TextBox()
        Me.WebsiteTextBox = New System.Windows.Forms.TextBox()
        Me.PostalCodeTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.PPNoLabel = New System.Windows.Forms.Label()
        Me.PPNoTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyNameTextBox = New System.Windows.Forms.TextBox()
        Me.LegalNameTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.MiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.IDNoTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.OtherTableAdapter = New ChurchManagement.MainDataSetTableAdapters.OtherTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.ProviderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        OtherIDLabel = New System.Windows.Forms.Label()
        FirstNameLabel = New System.Windows.Forms.Label()
        MiddleNameLabel = New System.Windows.Forms.Label()
        SurnameLabel = New System.Windows.Forms.Label()
        TitleIDLabel = New System.Windows.Forms.Label()
        CompanyNameLabel = New System.Windows.Forms.Label()
        LegalNameLabel = New System.Windows.Forms.Label()
        POBoxLabel = New System.Windows.Forms.Label()
        PostalCodeLabel = New System.Windows.Forms.Label()
        EstateLabel = New System.Windows.Forms.Label()
        RoadLabel = New System.Windows.Forms.Label()
        TownLabel = New System.Windows.Forms.Label()
        TelLabel = New System.Windows.Forms.Label()
        FaxLabel = New System.Windows.Forms.Label()
        EmailLabel = New System.Windows.Forms.Label()
        WebsiteLabel = New System.Windows.Forms.Label()
        IDNoLabel = New System.Windows.Forms.Label()
        ActiveLabel = New System.Windows.Forms.Label()
        FacePhotoLabel = New System.Windows.Forms.Label()
        LastEditedLabel = New System.Windows.Forms.Label()
        Me.DialogCustomerDisplayControlPanel.Panel1.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.Panel2.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.SuspendLayout()
        CType(Me.OtherBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FacePhotoPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'OtherIDLabel
        '
        OtherIDLabel.AutoSize = True
        OtherIDLabel.Location = New System.Drawing.Point(436, 351)
        OtherIDLabel.Name = "OtherIDLabel"
        OtherIDLabel.Size = New System.Drawing.Size(50, 13)
        OtherIDLabel.TabIndex = 2
        OtherIDLabel.Text = "Other ID:"
        OtherIDLabel.Visible = False
        '
        'FirstNameLabel
        '
        FirstNameLabel.AutoSize = True
        FirstNameLabel.Location = New System.Drawing.Point(11, 52)
        FirstNameLabel.Name = "FirstNameLabel"
        FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        FirstNameLabel.TabIndex = 4
        FirstNameLabel.Text = "First Name:"
        '
        'MiddleNameLabel
        '
        MiddleNameLabel.AutoSize = True
        MiddleNameLabel.Location = New System.Drawing.Point(11, 78)
        MiddleNameLabel.Name = "MiddleNameLabel"
        MiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        MiddleNameLabel.TabIndex = 6
        MiddleNameLabel.Text = "Middle Name:"
        '
        'SurnameLabel
        '
        SurnameLabel.AutoSize = True
        SurnameLabel.Location = New System.Drawing.Point(208, 25)
        SurnameLabel.Name = "SurnameLabel"
        SurnameLabel.Size = New System.Drawing.Size(52, 13)
        SurnameLabel.TabIndex = 8
        SurnameLabel.Text = "Surname:"
        '
        'TitleIDLabel
        '
        TitleIDLabel.AutoSize = True
        TitleIDLabel.Location = New System.Drawing.Point(11, 25)
        TitleIDLabel.Name = "TitleIDLabel"
        TitleIDLabel.Size = New System.Drawing.Size(33, 13)
        TitleIDLabel.TabIndex = 10
        TitleIDLabel.Text = "Title :"
        '
        'CompanyNameLabel
        '
        CompanyNameLabel.AutoSize = True
        CompanyNameLabel.Location = New System.Drawing.Point(11, 104)
        CompanyNameLabel.Name = "CompanyNameLabel"
        CompanyNameLabel.Size = New System.Drawing.Size(85, 13)
        CompanyNameLabel.TabIndex = 12
        CompanyNameLabel.Text = "Company Name:"
        '
        'LegalNameLabel
        '
        LegalNameLabel.AutoSize = True
        LegalNameLabel.Location = New System.Drawing.Point(11, 130)
        LegalNameLabel.Name = "LegalNameLabel"
        LegalNameLabel.Size = New System.Drawing.Size(67, 13)
        LegalNameLabel.TabIndex = 14
        LegalNameLabel.Text = "Legal Name:"
        '
        'POBoxLabel
        '
        POBoxLabel.AutoSize = True
        POBoxLabel.Location = New System.Drawing.Point(11, 100)
        POBoxLabel.Name = "POBoxLabel"
        POBoxLabel.Size = New System.Drawing.Size(46, 13)
        POBoxLabel.TabIndex = 16
        POBoxLabel.Text = "PO Box:"
        '
        'PostalCodeLabel
        '
        PostalCodeLabel.AutoSize = True
        PostalCodeLabel.Location = New System.Drawing.Point(206, 100)
        PostalCodeLabel.Name = "PostalCodeLabel"
        PostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        PostalCodeLabel.TabIndex = 18
        PostalCodeLabel.Text = "Postal Code:"
        '
        'EstateLabel
        '
        EstateLabel.AutoSize = True
        EstateLabel.Location = New System.Drawing.Point(11, 126)
        EstateLabel.Name = "EstateLabel"
        EstateLabel.Size = New System.Drawing.Size(40, 13)
        EstateLabel.TabIndex = 20
        EstateLabel.Text = "Estate:"
        '
        'RoadLabel
        '
        RoadLabel.AutoSize = True
        RoadLabel.Location = New System.Drawing.Point(11, 152)
        RoadLabel.Name = "RoadLabel"
        RoadLabel.Size = New System.Drawing.Size(36, 13)
        RoadLabel.TabIndex = 22
        RoadLabel.Text = "Road:"
        '
        'TownLabel
        '
        TownLabel.AutoSize = True
        TownLabel.Location = New System.Drawing.Point(11, 178)
        TownLabel.Name = "TownLabel"
        TownLabel.Size = New System.Drawing.Size(37, 13)
        TownLabel.TabIndex = 24
        TownLabel.Text = "Town:"
        '
        'TelLabel
        '
        TelLabel.AutoSize = True
        TelLabel.Location = New System.Drawing.Point(11, 22)
        TelLabel.Name = "TelLabel"
        TelLabel.Size = New System.Drawing.Size(25, 13)
        TelLabel.TabIndex = 26
        TelLabel.Text = "Tel:"
        '
        'FaxLabel
        '
        FaxLabel.AutoSize = True
        FaxLabel.Location = New System.Drawing.Point(11, 204)
        FaxLabel.Name = "FaxLabel"
        FaxLabel.Size = New System.Drawing.Size(27, 13)
        FaxLabel.TabIndex = 28
        FaxLabel.Text = "Fax:"
        '
        'EmailLabel
        '
        EmailLabel.AutoSize = True
        EmailLabel.Location = New System.Drawing.Point(11, 48)
        EmailLabel.Name = "EmailLabel"
        EmailLabel.Size = New System.Drawing.Size(35, 13)
        EmailLabel.TabIndex = 30
        EmailLabel.Text = "Email:"
        '
        'WebsiteLabel
        '
        WebsiteLabel.AutoSize = True
        WebsiteLabel.Location = New System.Drawing.Point(11, 74)
        WebsiteLabel.Name = "WebsiteLabel"
        WebsiteLabel.Size = New System.Drawing.Size(49, 13)
        WebsiteLabel.TabIndex = 32
        WebsiteLabel.Text = "Website:"
        '
        'IDNoLabel
        '
        IDNoLabel.AutoSize = True
        IDNoLabel.Location = New System.Drawing.Point(11, 156)
        IDNoLabel.Name = "IDNoLabel"
        IDNoLabel.Size = New System.Drawing.Size(35, 13)
        IDNoLabel.TabIndex = 34
        IDNoLabel.Text = "IDNo:"
        '
        'ActiveLabel
        '
        ActiveLabel.AutoSize = True
        ActiveLabel.Location = New System.Drawing.Point(453, 46)
        ActiveLabel.Name = "ActiveLabel"
        ActiveLabel.Size = New System.Drawing.Size(40, 13)
        ActiveLabel.TabIndex = 36
        ActiveLabel.Text = "Active:"
        '
        'FacePhotoLabel
        '
        FacePhotoLabel.AutoSize = True
        FacePhotoLabel.Location = New System.Drawing.Point(453, 73)
        FacePhotoLabel.Name = "FacePhotoLabel"
        FacePhotoLabel.Size = New System.Drawing.Size(65, 13)
        FacePhotoLabel.TabIndex = 38
        FacePhotoLabel.Text = "Face Photo:"
        '
        'LastEditedLabel
        '
        LastEditedLabel.AutoSize = True
        LastEditedLabel.Location = New System.Drawing.Point(436, 377)
        LastEditedLabel.Name = "LastEditedLabel"
        LastEditedLabel.Size = New System.Drawing.Size(63, 13)
        LastEditedLabel.TabIndex = 40
        LastEditedLabel.Text = "Last Edited:"
        LastEditedLabel.Visible = False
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
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ConvertButton)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.cmdLoadPhoto)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(OtherIDLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.OtherIDTextBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(ActiveLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.ActiveCheckBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(FacePhotoLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.FacePhotoPictureBox)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(LastEditedLabel)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.LastEditedDateTimePicker)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.GroupBox6)
        Me.DialogCustomerDisplayControlPanel.Panel1.Controls.Add(Me.GroupBox5)
        '
        'DialogCustomerDisplayControlPanel.Panel2
        '
        Me.DialogCustomerDisplayControlPanel.Panel2.Controls.Add(Me.SplitContainer1)
        Me.DialogCustomerDisplayControlPanel.Size = New System.Drawing.Size(726, 468)
        Me.DialogCustomerDisplayControlPanel.SplitterDistance = 613
        Me.DialogCustomerDisplayControlPanel.TabIndex = 0
        '
        'ConvertButton
        '
        Me.ConvertButton.Location = New System.Drawing.Point(456, 8)
        Me.ConvertButton.Name = "ConvertButton"
        Me.ConvertButton.Size = New System.Drawing.Size(130, 23)
        Me.ConvertButton.TabIndex = 4
        Me.ConvertButton.Text = "Convert..."
        Me.ConvertButton.UseVisualStyleBackColor = True
        '
        'cmdLoadPhoto
        '
        Me.cmdLoadPhoto.Location = New System.Drawing.Point(456, 207)
        Me.cmdLoadPhoto.Name = "cmdLoadPhoto"
        Me.cmdLoadPhoto.Size = New System.Drawing.Size(131, 25)
        Me.cmdLoadPhoto.TabIndex = 3
        Me.cmdLoadPhoto.Text = "Load Photo..."
        Me.cmdLoadPhoto.UseVisualStyleBackColor = True
        '
        'OtherIDTextBox
        '
        Me.OtherIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "OtherID", True))
        Me.OtherIDTextBox.Location = New System.Drawing.Point(527, 348)
        Me.OtherIDTextBox.Name = "OtherIDTextBox"
        Me.OtherIDTextBox.Size = New System.Drawing.Size(60, 20)
        Me.OtherIDTextBox.TabIndex = 3
        Me.OtherIDTextBox.Visible = False
        '
        'OtherBindingSource
        '
        Me.OtherBindingSource.DataMember = "Other"
        Me.OtherBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.Checked = True
        Me.ActiveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.OtherBindingSource, "Active", True))
        Me.ActiveCheckBox.Location = New System.Drawing.Point(499, 41)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.ActiveCheckBox.Size = New System.Drawing.Size(19, 24)
        Me.ActiveCheckBox.TabIndex = 2
        '
        'FacePhotoPictureBox
        '
        Me.FacePhotoPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("Image", Me.OtherBindingSource, "FacePhoto", True))
        Me.FacePhotoPictureBox.Location = New System.Drawing.Point(456, 91)
        Me.FacePhotoPictureBox.Name = "FacePhotoPictureBox"
        Me.FacePhotoPictureBox.Size = New System.Drawing.Size(130, 110)
        Me.FacePhotoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.FacePhotoPictureBox.TabIndex = 39
        Me.FacePhotoPictureBox.TabStop = False
        '
        'LastEditedDateTimePicker
        '
        Me.LastEditedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.OtherBindingSource, "LastEdited", True))
        Me.LastEditedDateTimePicker.Location = New System.Drawing.Point(527, 373)
        Me.LastEditedDateTimePicker.Name = "LastEditedDateTimePicker"
        Me.LastEditedDateTimePicker.Size = New System.Drawing.Size(60, 20)
        Me.LastEditedDateTimePicker.TabIndex = 41
        Me.LastEditedDateTimePicker.Visible = False
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.TelTextBox)
        Me.GroupBox6.Controls.Add(TelLabel)
        Me.GroupBox6.Controls.Add(FaxLabel)
        Me.GroupBox6.Controls.Add(EstateLabel)
        Me.GroupBox6.Controls.Add(Me.FaxTextBox)
        Me.GroupBox6.Controls.Add(POBoxLabel)
        Me.GroupBox6.Controls.Add(Me.EstateTextBox)
        Me.GroupBox6.Controls.Add(RoadLabel)
        Me.GroupBox6.Controls.Add(Me.EmailTextBox)
        Me.GroupBox6.Controls.Add(Me.RoadTextBox)
        Me.GroupBox6.Controls.Add(Me.POBoxTextBox)
        Me.GroupBox6.Controls.Add(TownLabel)
        Me.GroupBox6.Controls.Add(PostalCodeLabel)
        Me.GroupBox6.Controls.Add(Me.TownTextBox)
        Me.GroupBox6.Controls.Add(Me.WebsiteTextBox)
        Me.GroupBox6.Controls.Add(Me.PostalCodeTextBox)
        Me.GroupBox6.Controls.Add(WebsiteLabel)
        Me.GroupBox6.Controls.Add(EmailLabel)
        Me.GroupBox6.Location = New System.Drawing.Point(10, 217)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(416, 233)
        Me.GroupBox6.TabIndex = 1
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Address"
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(102, 19)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(301, 20)
        Me.TelTextBox.TabIndex = 0
        '
        'FaxTextBox
        '
        Me.FaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Fax", True))
        Me.FaxTextBox.Location = New System.Drawing.Point(102, 201)
        Me.FaxTextBox.Name = "FaxTextBox"
        Me.FaxTextBox.Size = New System.Drawing.Size(301, 20)
        Me.FaxTextBox.TabIndex = 8
        '
        'EstateTextBox
        '
        Me.EstateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Estate", True))
        Me.EstateTextBox.Location = New System.Drawing.Point(102, 123)
        Me.EstateTextBox.Name = "EstateTextBox"
        Me.EstateTextBox.Size = New System.Drawing.Size(301, 20)
        Me.EstateTextBox.TabIndex = 5
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(102, 45)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(301, 20)
        Me.EmailTextBox.TabIndex = 1
        '
        'RoadTextBox
        '
        Me.RoadTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Road", True))
        Me.RoadTextBox.Location = New System.Drawing.Point(102, 149)
        Me.RoadTextBox.Name = "RoadTextBox"
        Me.RoadTextBox.Size = New System.Drawing.Size(301, 20)
        Me.RoadTextBox.TabIndex = 6
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(102, 97)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(100, 20)
        Me.POBoxTextBox.TabIndex = 3
        '
        'TownTextBox
        '
        Me.TownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Town", True))
        Me.TownTextBox.Location = New System.Drawing.Point(102, 175)
        Me.TownTextBox.Name = "TownTextBox"
        Me.TownTextBox.Size = New System.Drawing.Size(301, 20)
        Me.TownTextBox.TabIndex = 7
        '
        'WebsiteTextBox
        '
        Me.WebsiteTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Website", True))
        Me.WebsiteTextBox.Location = New System.Drawing.Point(102, 71)
        Me.WebsiteTextBox.Name = "WebsiteTextBox"
        Me.WebsiteTextBox.Size = New System.Drawing.Size(301, 20)
        Me.WebsiteTextBox.TabIndex = 2
        '
        'PostalCodeTextBox
        '
        Me.PostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "PostalCode", True))
        Me.PostalCodeTextBox.Location = New System.Drawing.Point(297, 97)
        Me.PostalCodeTextBox.Name = "PostalCodeTextBox"
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(106, 20)
        Me.PostalCodeTextBox.TabIndex = 4
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.PPNoLabel)
        Me.GroupBox5.Controls.Add(Me.PPNoTextBox)
        Me.GroupBox5.Controls.Add(Me.TitleIDComboBox)
        Me.GroupBox5.Controls.Add(TitleIDLabel)
        Me.GroupBox5.Controls.Add(CompanyNameLabel)
        Me.GroupBox5.Controls.Add(FirstNameLabel)
        Me.GroupBox5.Controls.Add(Me.CompanyNameTextBox)
        Me.GroupBox5.Controls.Add(LegalNameLabel)
        Me.GroupBox5.Controls.Add(SurnameLabel)
        Me.GroupBox5.Controls.Add(Me.LegalNameTextBox)
        Me.GroupBox5.Controls.Add(Me.FirstNameTextBox)
        Me.GroupBox5.Controls.Add(MiddleNameLabel)
        Me.GroupBox5.Controls.Add(Me.SurnameTextBox)
        Me.GroupBox5.Controls.Add(Me.MiddleNameTextBox)
        Me.GroupBox5.Controls.Add(Me.IDNoTextBox)
        Me.GroupBox5.Controls.Add(IDNoLabel)
        Me.GroupBox5.Location = New System.Drawing.Point(10, 7)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(416, 205)
        Me.GroupBox5.TabIndex = 0
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Identity"
        '
        'PPNoLabel
        '
        Me.PPNoLabel.AutoSize = True
        Me.PPNoLabel.Location = New System.Drawing.Point(11, 182)
        Me.PPNoLabel.Name = "PPNoLabel"
        Me.PPNoLabel.Size = New System.Drawing.Size(69, 13)
        Me.PPNoLabel.TabIndex = 208
        Me.PPNoLabel.Text = "PassPort No:"
        '
        'PPNoTextBox
        '
        Me.PPNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "PPNo", True))
        Me.PPNoTextBox.Location = New System.Drawing.Point(102, 179)
        Me.PPNoTextBox.Name = "PPNoTextBox"
        Me.PPNoTextBox.Size = New System.Drawing.Size(301, 20)
        Me.PPNoTextBox.TabIndex = 7
        '
        'TitleIDComboBox
        '
        Me.TitleIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.TitleIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.TitleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.OtherBindingSource, "TitleID", True))
        Me.TitleIDComboBox.DataSource = Me.TitleBindingSource
        Me.TitleIDComboBox.DisplayMember = "Title"
        Me.TitleIDComboBox.FormattingEnabled = True
        Me.TitleIDComboBox.Location = New System.Drawing.Point(102, 22)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(100, 21)
        Me.TitleIDComboBox.TabIndex = 0
        Me.TitleIDComboBox.ValueMember = "TitleID"
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'CompanyNameTextBox
        '
        Me.CompanyNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "CompanyName", True))
        Me.CompanyNameTextBox.Location = New System.Drawing.Point(102, 101)
        Me.CompanyNameTextBox.Name = "CompanyNameTextBox"
        Me.CompanyNameTextBox.Size = New System.Drawing.Size(301, 20)
        Me.CompanyNameTextBox.TabIndex = 4
        '
        'LegalNameTextBox
        '
        Me.LegalNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "LegalName", True))
        Me.LegalNameTextBox.Location = New System.Drawing.Point(102, 127)
        Me.LegalNameTextBox.Name = "LegalNameTextBox"
        Me.LegalNameTextBox.Size = New System.Drawing.Size(301, 20)
        Me.LegalNameTextBox.TabIndex = 5
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(102, 49)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(301, 20)
        Me.FirstNameTextBox.TabIndex = 2
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(266, 22)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(137, 20)
        Me.SurnameTextBox.TabIndex = 1
        '
        'MiddleNameTextBox
        '
        Me.MiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "MiddleName", True))
        Me.MiddleNameTextBox.Location = New System.Drawing.Point(102, 75)
        Me.MiddleNameTextBox.Name = "MiddleNameTextBox"
        Me.MiddleNameTextBox.Size = New System.Drawing.Size(301, 20)
        Me.MiddleNameTextBox.TabIndex = 3
        '
        'IDNoTextBox
        '
        Me.IDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.OtherBindingSource, "IDNo", True))
        Me.IDNoTextBox.Location = New System.Drawing.Point(102, 153)
        Me.IDNoTextBox.Name = "IDNoTextBox"
        Me.IDNoTextBox.Size = New System.Drawing.Size(301, 20)
        Me.IDNoTextBox.TabIndex = 6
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
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer1.Size = New System.Drawing.Size(105, 464)
        Me.SplitContainer1.SplitterDistance = 376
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
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(14, 35)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'OtherTableAdapter
        '
        Me.OtherTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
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
        'ProviderBindingSource
        '
        Me.ProviderBindingSource.DataMember = "Provider"
        Me.ProviderBindingSource.DataSource = Me.MyDataSet
        '
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AdvancesTableAdapter = Nothing
        Me.TableAdapterManager.AnnDetailsTableAdapter = Nothing
        Me.TableAdapterManager.AnniversaryTableAdapter = Nothing
        Me.TableAdapterManager.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BankListTableAdapter = Nothing
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager.CalendarYearTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.ConstantTableAdapter = Nothing
        Me.TableAdapterManager.CountryTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Me.CustomerTableAdapter
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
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
        Me.TableAdapterManager.EmpLumpsumDetailTableAdapter = Nothing
        Me.TableAdapterManager.EmpLumpsumTableAdapter = Nothing
        Me.TableAdapterManager.EmpMedicalTableAdapter = Nothing
        Me.TableAdapterManager.EmpOwnerOccupiedTableAdapter = Nothing
        Me.TableAdapterManager.EmpPayeeTableAdapter = Nothing
        Me.TableAdapterManager.EmpPensionTableAdapter = Nothing
        Me.TableAdapterManager.EmpSACCOTableAdapter = Nothing
        Me.TableAdapterManager.EmpSalaryTableAdapter = Nothing
        Me.TableAdapterManager.EmpScaleTableAdapter = Nothing
        Me.TableAdapterManager.EmpTerminateTableAdapter = Nothing
        Me.TableAdapterManager.EmpTimeSheetTableAdapter = Nothing
        Me.TableAdapterManager.FrequencyTableAdapter = Nothing
        Me.TableAdapterManager.FYEndTableAdapter = Nothing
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
        Me.TableAdapterManager.LetterTableAdapter = Nothing
        Me.TableAdapterManager.LoginsTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Me.OtherTableAdapter
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemTypeIDTableAdapter = Nothing
        Me.TableAdapterManager.PayrollMonthTableAdapter = Nothing
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager.PayslipItemsTableAdapter = Nothing
        Me.TableAdapterManager.PaySlipTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Me.ProviderTableAdapter
        Me.TableAdapterManager.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager.QualificationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager.ReminderActionsTableAdapter = Nothing
        Me.TableAdapterManager.RemindersTableAdapter = Nothing
        Me.TableAdapterManager.RemindRetireTableAdapter = Nothing
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager.smsTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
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
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'OtherDialog
        '
        Me.AcceptButton = Me.SaveButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(726, 468)
        Me.Controls.Add(Me.DialogCustomerDisplayControlPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "OtherDialog"
        Me.Text = " Other Client's Details"
        Me.DialogCustomerDisplayControlPanel.Panel1.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.Panel1.PerformLayout()
        Me.DialogCustomerDisplayControlPanel.Panel2.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.ResumeLayout(False)
        CType(Me.OtherBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FacePhotoPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DialogCustomerDisplayControlPanel As System.Windows.Forms.SplitContainer
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents OtherBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OtherTableAdapter As MainDataSetTableAdapters.OtherTableAdapter
    Friend WithEvents OtherIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CompanyNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LegalNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents POBoxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PostalCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EstateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RoadTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TownTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents WebsiteTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IDNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents FacePhotoPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents LastEditedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents cmdLoadPhoto As System.Windows.Forms.Button
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents ConvertButton As System.Windows.Forms.Button
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents ProviderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents PPNoLabel As System.Windows.Forms.Label
    Friend WithEvents PPNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
End Class
