<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CompanyInfoDialog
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
        Dim EmailAddressLabel As System.Windows.Forms.Label
        Dim WebsiteLabel As System.Windows.Forms.Label
        Dim OtherTelLabel As System.Windows.Forms.Label
        Dim Tel2Label As System.Windows.Forms.Label
        Dim Tel1Label As System.Windows.Forms.Label
        Dim RoadLabel As System.Windows.Forms.Label
        Dim BuildingLabel As System.Windows.Forms.Label
        Dim TownLabel As System.Windows.Forms.Label
        Dim POBoxLabel As System.Windows.Forms.Label
        Dim PostalCodeLabel As System.Windows.Forms.Label
        Dim CompanyNameLabel As System.Windows.Forms.Label
        Dim LegalNameLabel As System.Windows.Forms.Label
        Dim ShowRemindersLabel As System.Windows.Forms.Label
        Dim Label2 As System.Windows.Forms.Label
        Dim Label3 As System.Windows.Forms.Label
        Dim CurrencyIDLabel As System.Windows.Forms.Label
        Dim PettyCashMinLabel As System.Windows.Forms.Label
        Dim PettyCashMaxLabel As System.Windows.Forms.Label
        Dim SenderNameLabel As System.Windows.Forms.Label
        Dim SenderEmailLabel As System.Windows.Forms.Label
        Dim SendingHostLabel As System.Windows.Forms.Label
        Dim IncomingSMTPLabel As System.Windows.Forms.Label
        Dim UsernameLabel As System.Windows.Forms.Label
        Dim PasswordLabel As System.Windows.Forms.Label
        Dim SignatureLabel As System.Windows.Forms.Label
        Dim ReplyToNameLabel As System.Windows.Forms.Label
        Dim ReplyToEmailLabel As System.Windows.Forms.Label
        Dim MaxHourLabel As System.Windows.Forms.Label
        Dim StartTimeLabel As System.Windows.Forms.Label
        Dim EndTimeLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CompanyInfoDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.MyTab = New System.Windows.Forms.TabControl()
        Me.CoInfoTab = New System.Windows.Forms.TabPage()
        Me.IdentityGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.RegNoTextBox = New System.Windows.Forms.TextBox()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.MemberNoInitialsTextBox = New System.Windows.Forms.TextBox()
        Me.MemberNoInitialsLabel = New System.Windows.Forms.Label()
        Me.DateComboBox = New System.Windows.Forms.ComboBox()
        Me.CalendarDayBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MonthComboBox = New System.Windows.Forms.ComboBox()
        Me.CalendarMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NHIFNoTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.NSSFNoTextBox = New System.Windows.Forms.TextBox()
        Me.ResetDBaseButton = New System.Windows.Forms.Button()
        Me.CoInitialsTextBox = New System.Windows.Forms.TextBox()
        Me.CoInitialsLabel = New System.Windows.Forms.Label()
        Me.VATRegCheckBox = New System.Windows.Forms.CheckBox()
        Me.IsComRegLabel = New System.Windows.Forms.Label()
        Me.VATNoLabel = New System.Windows.Forms.Label()
        Me.VATNoTextBox = New System.Windows.Forms.TextBox()
        Me.FYDateLabel = New System.Windows.Forms.Label()
        Me.LogoButton = New System.Windows.Forms.Button()
        Me.CompanyLogoPictureBox = New System.Windows.Forms.PictureBox()
        Me.PINNoLabel = New System.Windows.Forms.Label()
        Me.LegalNameTextBox = New System.Windows.Forms.TextBox()
        Me.CompanyNameTextBox = New System.Windows.Forms.TextBox()
        Me.PinNoTextBox = New System.Windows.Forms.TextBox()
        Me.PettyCashGroupBox = New System.Windows.Forms.GroupBox()
        Me.PettyCashMinTextBox = New System.Windows.Forms.TextBox()
        Me.PettyCashMaxTextBox = New System.Windows.Forms.TextBox()
        Me.PhysicalAddressGroupBox = New System.Windows.Forms.GroupBox()
        Me.BuildingTextBox = New System.Windows.Forms.TextBox()
        Me.RoadTextBox = New System.Windows.Forms.TextBox()
        Me.TownTextBox = New System.Windows.Forms.TextBox()
        Me.POBoxTextBox = New System.Windows.Forms.TextBox()
        Me.PostalCodeTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ApproveCheckBox = New System.Windows.Forms.CheckBox()
        Me.CurrencyIDComboBox = New System.Windows.Forms.ComboBox()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GenerateNoCheckBox = New System.Windows.Forms.CheckBox()
        Me.FYEndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.RemindersDefaultsGroupBox = New System.Windows.Forms.GroupBox()
        Me.ShowToAllCheckBox = New System.Windows.Forms.CheckBox()
        Me.Over1YrIDLabelIDComboBox = New System.Windows.Forms.ComboBox()
        Me.Threeto12MonthsIDComboBox = New System.Windows.Forms.ComboBox()
        Me.Oneto3MonthsIDComboBox = New System.Windows.Forms.ComboBox()
        Me.LessThan1WkIDComboBox = New System.Windows.Forms.ComboBox()
        Me.LessThan1WkLabel = New System.Windows.Forms.Label()
        Me.LessThan1MonthIDComboBox = New System.Windows.Forms.ComboBox()
        Me.Over1YrLabel = New System.Windows.Forms.Label()
        Me.Threeto12MonthsLabel = New System.Windows.Forms.Label()
        Me.Oneto3MonthsLabel = New System.Windows.Forms.Label()
        Me.LessThan1MonthLabel = New System.Windows.Forms.Label()
        Me.TelephonesGroupBox = New System.Windows.Forms.GroupBox()
        Me.WebsiteTextBox = New System.Windows.Forms.TextBox()
        Me.Tel1TextBox = New System.Windows.Forms.TextBox()
        Me.Tel3TextBox = New System.Windows.Forms.TextBox()
        Me.EmailAddressTextBox = New System.Windows.Forms.TextBox()
        Me.Tel2TextBox = New System.Windows.Forms.TextBox()
        Me.EmailTab = New System.Windows.Forms.TabPage()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.DelFileButton = New System.Windows.Forms.Button()
        Me.FilePictureBox = New System.Windows.Forms.PictureBox()
        Me.EnlargeButton = New System.Windows.Forms.Button()
        Me.FileListBox = New System.Windows.Forms.ListBox()
        Me.EmailCredentialsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PhotosGroupBox = New System.Windows.Forms.GroupBox()
        Me.PrintFileButton = New System.Windows.Forms.Button()
        Me.EmailFileButton = New System.Windows.Forms.Button()
        Me.BackPlayButton = New System.Windows.Forms.Button()
        Me.StopButton = New System.Windows.Forms.Button()
        Me.MoveButton = New System.Windows.Forms.Button()
        Me.PlayButton = New System.Windows.Forms.Button()
        Me.RenameFileButton = New System.Windows.Forms.Button()
        Me.SenderNameTextBox = New System.Windows.Forms.TextBox()
        Me.AddFileButton = New System.Windows.Forms.Button()
        Me.EndTimeDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.StartTimeDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SenderEmailTextBox = New System.Windows.Forms.TextBox()
        Me.MaxHourTextBox = New System.Windows.Forms.TextBox()
        Me.SendingHostTextBox = New System.Windows.Forms.TextBox()
        Me.ReplyToEmailTextBox = New System.Windows.Forms.TextBox()
        Me.IncomingSMTPTextBox = New System.Windows.Forms.TextBox()
        Me.ReplyToNameTextBox = New System.Windows.Forms.TextBox()
        Me.UsernameTextBox = New System.Windows.Forms.TextBox()
        Me.SignatureTextBox = New System.Windows.Forms.TextBox()
        Me.PasswordTextBox = New System.Windows.Forms.TextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.MyToolTip = New System.Windows.Forms.ToolTip(Me.components)
        Me.CalendarDayTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CalendarDayTableAdapter()
        Me.CalendarMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CalendarMonthTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.EmailCredentialsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmailCredentialsTableAdapter()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.SignsBtn = New System.Windows.Forms.Button()
        EmailAddressLabel = New System.Windows.Forms.Label()
        WebsiteLabel = New System.Windows.Forms.Label()
        OtherTelLabel = New System.Windows.Forms.Label()
        Tel2Label = New System.Windows.Forms.Label()
        Tel1Label = New System.Windows.Forms.Label()
        RoadLabel = New System.Windows.Forms.Label()
        BuildingLabel = New System.Windows.Forms.Label()
        TownLabel = New System.Windows.Forms.Label()
        POBoxLabel = New System.Windows.Forms.Label()
        PostalCodeLabel = New System.Windows.Forms.Label()
        CompanyNameLabel = New System.Windows.Forms.Label()
        LegalNameLabel = New System.Windows.Forms.Label()
        ShowRemindersLabel = New System.Windows.Forms.Label()
        Label2 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        CurrencyIDLabel = New System.Windows.Forms.Label()
        PettyCashMinLabel = New System.Windows.Forms.Label()
        PettyCashMaxLabel = New System.Windows.Forms.Label()
        SenderNameLabel = New System.Windows.Forms.Label()
        SenderEmailLabel = New System.Windows.Forms.Label()
        SendingHostLabel = New System.Windows.Forms.Label()
        IncomingSMTPLabel = New System.Windows.Forms.Label()
        UsernameLabel = New System.Windows.Forms.Label()
        PasswordLabel = New System.Windows.Forms.Label()
        SignatureLabel = New System.Windows.Forms.Label()
        ReplyToNameLabel = New System.Windows.Forms.Label()
        ReplyToEmailLabel = New System.Windows.Forms.Label()
        MaxHourLabel = New System.Windows.Forms.Label()
        StartTimeLabel = New System.Windows.Forms.Label()
        EndTimeLabel = New System.Windows.Forms.Label()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.MyTab.SuspendLayout()
        Me.CoInfoTab.SuspendLayout()
        Me.IdentityGroupBox.SuspendLayout()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CalendarDayBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CalendarMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyLogoPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PettyCashGroupBox.SuspendLayout()
        Me.PhysicalAddressGroupBox.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RemindersDefaultsGroupBox.SuspendLayout()
        Me.TelephonesGroupBox.SuspendLayout()
        Me.EmailTab.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmailCredentialsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PhotosGroupBox.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'EmailAddressLabel
        '
        EmailAddressLabel.AutoSize = True
        EmailAddressLabel.Location = New System.Drawing.Point(6, 22)
        EmailAddressLabel.Name = "EmailAddressLabel"
        EmailAddressLabel.Size = New System.Drawing.Size(76, 13)
        EmailAddressLabel.TabIndex = 18
        EmailAddressLabel.Text = "Email Address:"
        '
        'WebsiteLabel
        '
        WebsiteLabel.AutoSize = True
        WebsiteLabel.Location = New System.Drawing.Point(6, 48)
        WebsiteLabel.Name = "WebsiteLabel"
        WebsiteLabel.Size = New System.Drawing.Size(49, 13)
        WebsiteLabel.TabIndex = 20
        WebsiteLabel.Text = "Website:"
        '
        'OtherTelLabel
        '
        OtherTelLabel.AutoSize = True
        OtherTelLabel.Location = New System.Drawing.Point(6, 126)
        OtherTelLabel.Name = "OtherTelLabel"
        OtherTelLabel.Size = New System.Drawing.Size(54, 13)
        OtherTelLabel.TabIndex = 26
        OtherTelLabel.Text = "Other Tel:"
        '
        'Tel2Label
        '
        Tel2Label.AutoSize = True
        Tel2Label.Location = New System.Drawing.Point(6, 100)
        Tel2Label.Name = "Tel2Label"
        Tel2Label.Size = New System.Drawing.Size(41, 13)
        Tel2Label.TabIndex = 24
        Tel2Label.Text = "Mobile:"
        '
        'Tel1Label
        '
        Tel1Label.AutoSize = True
        Tel1Label.Location = New System.Drawing.Point(6, 74)
        Tel1Label.Name = "Tel1Label"
        Tel1Label.Size = New System.Drawing.Size(61, 13)
        Tel1Label.TabIndex = 22
        Tel1Label.Text = "Telephone:"
        '
        'RoadLabel
        '
        RoadLabel.AutoSize = True
        RoadLabel.Location = New System.Drawing.Point(6, 48)
        RoadLabel.Name = "RoadLabel"
        RoadLabel.Size = New System.Drawing.Size(36, 13)
        RoadLabel.TabIndex = 12
        RoadLabel.Text = "Road:"
        '
        'BuildingLabel
        '
        BuildingLabel.AutoSize = True
        BuildingLabel.Location = New System.Drawing.Point(6, 22)
        BuildingLabel.Name = "BuildingLabel"
        BuildingLabel.Size = New System.Drawing.Size(47, 13)
        BuildingLabel.TabIndex = 10
        BuildingLabel.Text = "Building:"
        '
        'TownLabel
        '
        TownLabel.AutoSize = True
        TownLabel.Location = New System.Drawing.Point(6, 126)
        TownLabel.Name = "TownLabel"
        TownLabel.Size = New System.Drawing.Size(37, 13)
        TownLabel.TabIndex = 14
        TownLabel.Text = "Town:"
        '
        'POBoxLabel
        '
        POBoxLabel.AutoSize = True
        POBoxLabel.Location = New System.Drawing.Point(6, 74)
        POBoxLabel.Name = "POBoxLabel"
        POBoxLabel.Size = New System.Drawing.Size(49, 13)
        POBoxLabel.TabIndex = 8
        POBoxLabel.Text = "P O Box:"
        '
        'PostalCodeLabel
        '
        PostalCodeLabel.AutoSize = True
        PostalCodeLabel.Location = New System.Drawing.Point(6, 100)
        PostalCodeLabel.Name = "PostalCodeLabel"
        PostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        PostalCodeLabel.TabIndex = 16
        PostalCodeLabel.Text = "Postal Code:"
        '
        'CompanyNameLabel
        '
        CompanyNameLabel.AutoSize = True
        CompanyNameLabel.Location = New System.Drawing.Point(6, 16)
        CompanyNameLabel.Name = "CompanyNameLabel"
        CompanyNameLabel.Size = New System.Drawing.Size(78, 13)
        CompanyNameLabel.TabIndex = 2
        CompanyNameLabel.Text = " Church Name:"
        '
        'LegalNameLabel
        '
        LegalNameLabel.AutoSize = True
        LegalNameLabel.Location = New System.Drawing.Point(6, 42)
        LegalNameLabel.Name = "LegalNameLabel"
        LegalNameLabel.Size = New System.Drawing.Size(67, 13)
        LegalNameLabel.TabIndex = 4
        LegalNameLabel.Text = "Legal Name:"
        '
        'ShowRemindersLabel
        '
        ShowRemindersLabel.AutoSize = True
        ShowRemindersLabel.Location = New System.Drawing.Point(11, 160)
        ShowRemindersLabel.Name = "ShowRemindersLabel"
        ShowRemindersLabel.Size = New System.Drawing.Size(145, 13)
        ShowRemindersLabel.TabIndex = 92
        ShowRemindersLabel.Text = "Show reminders to Everyone:"
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(6, 68)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(55, 13)
        Label2.TabIndex = 87
        Label2.Text = "NSSF No:"
        '
        'Label3
        '
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(371, 171)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(60, 13)
        Label3.TabIndex = 27
        Label3.Text = "Delete this:"
        Label3.Visible = False
        '
        'CurrencyIDLabel
        '
        CurrencyIDLabel.AutoSize = True
        CurrencyIDLabel.Location = New System.Drawing.Point(6, 23)
        CurrencyIDLabel.Name = "CurrencyIDLabel"
        CurrencyIDLabel.Size = New System.Drawing.Size(83, 13)
        CurrencyIDLabel.TabIndex = 2
        CurrencyIDLabel.Text = "Home Currency:"
        '
        'PettyCashMinLabel
        '
        PettyCashMinLabel.AutoSize = True
        PettyCashMinLabel.Location = New System.Drawing.Point(6, 47)
        PettyCashMinLabel.Name = "PettyCashMinLabel"
        PettyCashMinLabel.Size = New System.Drawing.Size(81, 13)
        PettyCashMinLabel.TabIndex = 2
        PettyCashMinLabel.Text = "Petty Cash Min:"
        '
        'PettyCashMaxLabel
        '
        PettyCashMaxLabel.AutoSize = True
        PettyCashMaxLabel.Location = New System.Drawing.Point(6, 21)
        PettyCashMaxLabel.Name = "PettyCashMaxLabel"
        PettyCashMaxLabel.Size = New System.Drawing.Size(84, 13)
        PettyCashMaxLabel.TabIndex = 0
        PettyCashMaxLabel.Text = "Petty Cash Max:"
        '
        'SenderNameLabel
        '
        SenderNameLabel.AutoSize = True
        SenderNameLabel.Location = New System.Drawing.Point(20, 22)
        SenderNameLabel.Name = "SenderNameLabel"
        SenderNameLabel.Size = New System.Drawing.Size(75, 13)
        SenderNameLabel.TabIndex = 2
        SenderNameLabel.Text = "Sender Name:"
        '
        'SenderEmailLabel
        '
        SenderEmailLabel.AutoSize = True
        SenderEmailLabel.Location = New System.Drawing.Point(20, 48)
        SenderEmailLabel.Name = "SenderEmailLabel"
        SenderEmailLabel.Size = New System.Drawing.Size(72, 13)
        SenderEmailLabel.TabIndex = 4
        SenderEmailLabel.Text = "Sender Email:"
        '
        'SendingHostLabel
        '
        SendingHostLabel.AutoSize = True
        SendingHostLabel.Location = New System.Drawing.Point(20, 74)
        SendingHostLabel.Name = "SendingHostLabel"
        SendingHostLabel.Size = New System.Drawing.Size(74, 13)
        SendingHostLabel.TabIndex = 6
        SendingHostLabel.Text = "Sending Host:"
        '
        'IncomingSMTPLabel
        '
        IncomingSMTPLabel.AutoSize = True
        IncomingSMTPLabel.Location = New System.Drawing.Point(20, 100)
        IncomingSMTPLabel.Name = "IncomingSMTPLabel"
        IncomingSMTPLabel.Size = New System.Drawing.Size(86, 13)
        IncomingSMTPLabel.TabIndex = 8
        IncomingSMTPLabel.Text = "Incoming SMTP:"
        '
        'UsernameLabel
        '
        UsernameLabel.AutoSize = True
        UsernameLabel.Location = New System.Drawing.Point(20, 126)
        UsernameLabel.Name = "UsernameLabel"
        UsernameLabel.Size = New System.Drawing.Size(58, 13)
        UsernameLabel.TabIndex = 10
        UsernameLabel.Text = "Username:"
        '
        'PasswordLabel
        '
        PasswordLabel.AutoSize = True
        PasswordLabel.Location = New System.Drawing.Point(20, 152)
        PasswordLabel.Name = "PasswordLabel"
        PasswordLabel.Size = New System.Drawing.Size(56, 13)
        PasswordLabel.TabIndex = 12
        PasswordLabel.Text = "Password:"
        '
        'SignatureLabel
        '
        SignatureLabel.AutoSize = True
        SignatureLabel.Location = New System.Drawing.Point(20, 178)
        SignatureLabel.Name = "SignatureLabel"
        SignatureLabel.Size = New System.Drawing.Size(55, 13)
        SignatureLabel.TabIndex = 14
        SignatureLabel.Text = "Signature:"
        SignatureLabel.Visible = False
        '
        'ReplyToNameLabel
        '
        ReplyToNameLabel.AutoSize = True
        ReplyToNameLabel.Location = New System.Drawing.Point(333, 22)
        ReplyToNameLabel.Name = "ReplyToNameLabel"
        ReplyToNameLabel.Size = New System.Drawing.Size(84, 13)
        ReplyToNameLabel.TabIndex = 16
        ReplyToNameLabel.Text = "Reply To Name:"
        '
        'ReplyToEmailLabel
        '
        ReplyToEmailLabel.AutoSize = True
        ReplyToEmailLabel.Location = New System.Drawing.Point(333, 48)
        ReplyToEmailLabel.Name = "ReplyToEmailLabel"
        ReplyToEmailLabel.Size = New System.Drawing.Size(81, 13)
        ReplyToEmailLabel.TabIndex = 18
        ReplyToEmailLabel.Text = "Reply To Email:"
        '
        'MaxHourLabel
        '
        MaxHourLabel.AutoSize = True
        MaxHourLabel.Location = New System.Drawing.Point(333, 74)
        MaxHourLabel.Name = "MaxHourLabel"
        MaxHourLabel.Size = New System.Drawing.Size(56, 13)
        MaxHourLabel.TabIndex = 22
        MaxHourLabel.Text = "Max Hour:"
        MaxHourLabel.Visible = False
        '
        'StartTimeLabel
        '
        StartTimeLabel.AutoSize = True
        StartTimeLabel.Location = New System.Drawing.Point(333, 98)
        StartTimeLabel.Name = "StartTimeLabel"
        StartTimeLabel.Size = New System.Drawing.Size(58, 13)
        StartTimeLabel.TabIndex = 26
        StartTimeLabel.Text = "Start Time:"
        StartTimeLabel.Visible = False
        '
        'EndTimeLabel
        '
        EndTimeLabel.AutoSize = True
        EndTimeLabel.Location = New System.Drawing.Point(333, 124)
        EndTimeLabel.Name = "EndTimeLabel"
        EndTimeLabel.Size = New System.Drawing.Size(55, 13)
        EndTimeLabel.TabIndex = 28
        EndTimeLabel.Text = "End Time:"
        EndTimeLabel.Visible = False
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.Panel1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Panel4)
        Me.SplitContainer1.Size = New System.Drawing.Size(745, 580)
        Me.SplitContainer1.SplitterDistance = 640
        Me.SplitContainer1.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.MyTab)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(636, 576)
        Me.Panel1.TabIndex = 0
        '
        'MyTab
        '
        Me.MyTab.Controls.Add(Me.CoInfoTab)
        Me.MyTab.Controls.Add(Me.EmailTab)
        Me.MyTab.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MyTab.Location = New System.Drawing.Point(0, 0)
        Me.MyTab.Name = "MyTab"
        Me.MyTab.SelectedIndex = 0
        Me.MyTab.Size = New System.Drawing.Size(632, 572)
        Me.MyTab.TabIndex = 32
        '
        'CoInfoTab
        '
        Me.CoInfoTab.Controls.Add(Me.IdentityGroupBox)
        Me.CoInfoTab.Controls.Add(Me.PettyCashGroupBox)
        Me.CoInfoTab.Controls.Add(Me.PhysicalAddressGroupBox)
        Me.CoInfoTab.Controls.Add(Me.GroupBox1)
        Me.CoInfoTab.Controls.Add(Me.FYEndDateDateTimePicker)
        Me.CoInfoTab.Controls.Add(Me.RemindersDefaultsGroupBox)
        Me.CoInfoTab.Controls.Add(Label3)
        Me.CoInfoTab.Controls.Add(Me.TelephonesGroupBox)
        Me.CoInfoTab.Location = New System.Drawing.Point(4, 22)
        Me.CoInfoTab.Name = "CoInfoTab"
        Me.CoInfoTab.Padding = New System.Windows.Forms.Padding(3)
        Me.CoInfoTab.Size = New System.Drawing.Size(624, 546)
        Me.CoInfoTab.TabIndex = 0
        Me.CoInfoTab.Text = " Church Info."
        Me.CoInfoTab.UseVisualStyleBackColor = True
        '
        'IdentityGroupBox
        '
        Me.IdentityGroupBox.Controls.Add(Me.Label4)
        Me.IdentityGroupBox.Controls.Add(Me.RegNoTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.MemberNoInitialsTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.MemberNoInitialsLabel)
        Me.IdentityGroupBox.Controls.Add(Me.DateComboBox)
        Me.IdentityGroupBox.Controls.Add(Me.MonthComboBox)
        Me.IdentityGroupBox.Controls.Add(Me.NHIFNoTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.Label1)
        Me.IdentityGroupBox.Controls.Add(Me.NSSFNoTextBox)
        Me.IdentityGroupBox.Controls.Add(Label2)
        Me.IdentityGroupBox.Controls.Add(Me.ResetDBaseButton)
        Me.IdentityGroupBox.Controls.Add(Me.CoInitialsTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.CoInitialsLabel)
        Me.IdentityGroupBox.Controls.Add(Me.VATRegCheckBox)
        Me.IdentityGroupBox.Controls.Add(Me.IsComRegLabel)
        Me.IdentityGroupBox.Controls.Add(Me.VATNoLabel)
        Me.IdentityGroupBox.Controls.Add(Me.VATNoTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.FYDateLabel)
        Me.IdentityGroupBox.Controls.Add(Me.LogoButton)
        Me.IdentityGroupBox.Controls.Add(Me.CompanyLogoPictureBox)
        Me.IdentityGroupBox.Controls.Add(Me.PINNoLabel)
        Me.IdentityGroupBox.Controls.Add(CompanyNameLabel)
        Me.IdentityGroupBox.Controls.Add(Me.LegalNameTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.CompanyNameTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.PinNoTextBox)
        Me.IdentityGroupBox.Controls.Add(LegalNameLabel)
        Me.IdentityGroupBox.Location = New System.Drawing.Point(8, 3)
        Me.IdentityGroupBox.Name = "IdentityGroupBox"
        Me.IdentityGroupBox.Size = New System.Drawing.Size(586, 180)
        Me.IdentityGroupBox.TabIndex = 0
        Me.IdentityGroupBox.TabStop = False
        Me.IdentityGroupBox.Text = "Identity"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(289, 151)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(47, 13)
        Me.Label4.TabIndex = 92
        Me.Label4.Text = "Reg No:"
        '
        'RegNoTextBox
        '
        Me.RegNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "RegNo", True))
        Me.RegNoTextBox.Location = New System.Drawing.Point(340, 148)
        Me.RegNoTextBox.Name = "RegNoTextBox"
        Me.RegNoTextBox.Size = New System.Drawing.Size(194, 20)
        Me.RegNoTextBox.TabIndex = 91
        '
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MemberNoInitialsTextBox
        '
        Me.MemberNoInitialsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "MemberNoFormat", True))
        Me.MemberNoInitialsTextBox.Location = New System.Drawing.Point(105, 148)
        Me.MemberNoInitialsTextBox.MaxLength = 12
        Me.MemberNoInitialsTextBox.Name = "MemberNoInitialsTextBox"
        Me.MemberNoInitialsTextBox.Size = New System.Drawing.Size(177, 20)
        Me.MemberNoInitialsTextBox.TabIndex = 10
        Me.MyToolTip.SetToolTip(Me.MemberNoInitialsTextBox, "This will also be used to create Transactions Serial Numbers")
        '
        'MemberNoInitialsLabel
        '
        Me.MemberNoInitialsLabel.AutoSize = True
        Me.MemberNoInitialsLabel.Location = New System.Drawing.Point(6, 151)
        Me.MemberNoInitialsLabel.Name = "MemberNoInitialsLabel"
        Me.MemberNoInitialsLabel.Size = New System.Drawing.Size(97, 13)
        Me.MemberNoInitialsLabel.TabIndex = 90
        Me.MemberNoInitialsLabel.Text = "Member No Initials:"
        '
        'DateComboBox
        '
        Me.DateComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CompanyInfoBindingSource, "DateID", True))
        Me.DateComboBox.DataSource = Me.CalendarDayBindingSource
        Me.DateComboBox.DisplayMember = "DayOfMonth"
        Me.DateComboBox.FormattingEnabled = True
        Me.DateComboBox.Location = New System.Drawing.Point(105, 121)
        Me.DateComboBox.Name = "DateComboBox"
        Me.DateComboBox.Size = New System.Drawing.Size(82, 21)
        Me.DateComboBox.TabIndex = 7
        Me.DateComboBox.ValueMember = "DayID"
        '
        'CalendarDayBindingSource
        '
        Me.CalendarDayBindingSource.DataMember = "CalendarDay"
        Me.CalendarDayBindingSource.DataSource = Me.MyDataSet
        '
        'MonthComboBox
        '
        Me.MonthComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CompanyInfoBindingSource, "MonthID", True))
        Me.MonthComboBox.DataSource = Me.CalendarMonthBindingSource
        Me.MonthComboBox.DisplayMember = "FullMonth"
        Me.MonthComboBox.FormattingEnabled = True
        Me.MonthComboBox.Location = New System.Drawing.Point(193, 121)
        Me.MonthComboBox.Name = "MonthComboBox"
        Me.MonthComboBox.Size = New System.Drawing.Size(89, 21)
        Me.MonthComboBox.TabIndex = 8
        Me.MonthComboBox.ValueMember = "MonthID"
        '
        'CalendarMonthBindingSource
        '
        Me.CalendarMonthBindingSource.DataMember = "CalendarMonth"
        Me.CalendarMonthBindingSource.DataSource = Me.MyDataSet
        '
        'NHIFNoTextBox
        '
        Me.NHIFNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "NHIFNo", True))
        Me.NHIFNoTextBox.Location = New System.Drawing.Point(379, 65)
        Me.NHIFNoTextBox.MaxLength = 5
        Me.NHIFNoTextBox.Name = "NHIFNoTextBox"
        Me.NHIFNoTextBox.Size = New System.Drawing.Size(106, 20)
        Me.NHIFNoTextBox.TabIndex = 4
        Me.MyToolTip.SetToolTip(Me.NHIFNoTextBox, "This will also be used to create Transactions Serial Numbers")
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(288, 68)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 88
        Me.Label1.Text = "N/SHIF No:"
        '
        'NSSFNoTextBox
        '
        Me.NSSFNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "NSSFNo", True))
        Me.NSSFNoTextBox.Location = New System.Drawing.Point(105, 65)
        Me.NSSFNoTextBox.Name = "NSSFNoTextBox"
        Me.NSSFNoTextBox.Size = New System.Drawing.Size(177, 20)
        Me.NSSFNoTextBox.TabIndex = 3
        '
        'ResetDBaseButton
        '
        Me.ResetDBaseButton.Location = New System.Drawing.Point(491, 115)
        Me.ResetDBaseButton.Name = "ResetDBaseButton"
        Me.ResetDBaseButton.Size = New System.Drawing.Size(85, 23)
        Me.ResetDBaseButton.TabIndex = 84
        Me.ResetDBaseButton.Text = "Reset DBase"
        Me.ResetDBaseButton.UseVisualStyleBackColor = True
        '
        'CoInitialsTextBox
        '
        Me.CoInitialsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "CompanyInitials", True))
        Me.CoInitialsTextBox.Location = New System.Drawing.Point(379, 39)
        Me.CoInitialsTextBox.MaxLength = 5
        Me.CoInitialsTextBox.Name = "CoInitialsTextBox"
        Me.CoInitialsTextBox.Size = New System.Drawing.Size(106, 20)
        Me.CoInitialsTextBox.TabIndex = 2
        Me.MyToolTip.SetToolTip(Me.CoInitialsTextBox, "This will also be used to create Transactions Serial Numbers")
        '
        'CoInitialsLabel
        '
        Me.CoInitialsLabel.AutoSize = True
        Me.CoInitialsLabel.Location = New System.Drawing.Point(288, 42)
        Me.CoInitialsLabel.Name = "CoInitialsLabel"
        Me.CoInitialsLabel.Size = New System.Drawing.Size(79, 13)
        Me.CoInitialsLabel.TabIndex = 82
        Me.CoInitialsLabel.Text = " Church Initials:"
        '
        'VATRegCheckBox
        '
        Me.VATRegCheckBox.AutoSize = True
        Me.VATRegCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.CompanyInfoBindingSource, "VATReg", True))
        Me.VATRegCheckBox.Location = New System.Drawing.Point(470, 98)
        Me.VATRegCheckBox.Name = "VATRegCheckBox"
        Me.VATRegCheckBox.Size = New System.Drawing.Size(15, 14)
        Me.VATRegCheckBox.TabIndex = 6
        Me.VATRegCheckBox.UseVisualStyleBackColor = True
        '
        'IsComRegLabel
        '
        Me.IsComRegLabel.AutoSize = True
        Me.IsComRegLabel.Location = New System.Drawing.Point(289, 98)
        Me.IsComRegLabel.Name = "IsComRegLabel"
        Me.IsComRegLabel.Size = New System.Drawing.Size(142, 13)
        Me.IsComRegLabel.TabIndex = 33
        Me.IsComRegLabel.Text = "Is church registered for VAT:"
        '
        'VATNoLabel
        '
        Me.VATNoLabel.AutoSize = True
        Me.VATNoLabel.Location = New System.Drawing.Point(289, 122)
        Me.VATNoLabel.Name = "VATNoLabel"
        Me.VATNoLabel.Size = New System.Drawing.Size(48, 13)
        Me.VATNoLabel.TabIndex = 32
        Me.VATNoLabel.Text = "VAT No:"
        '
        'VATNoTextBox
        '
        Me.VATNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "VATNo", True))
        Me.VATNoTextBox.Location = New System.Drawing.Point(340, 119)
        Me.VATNoTextBox.Name = "VATNoTextBox"
        Me.VATNoTextBox.Size = New System.Drawing.Size(145, 20)
        Me.VATNoTextBox.TabIndex = 9
        '
        'FYDateLabel
        '
        Me.FYDateLabel.AutoSize = True
        Me.FYDateLabel.Location = New System.Drawing.Point(6, 122)
        Me.FYDateLabel.Name = "FYDateLabel"
        Me.FYDateLabel.Size = New System.Drawing.Size(91, 13)
        Me.FYDateLabel.TabIndex = 1
        Me.FYDateLabel.Text = "FY Date (dd/mm):"
        '
        'LogoButton
        '
        Me.LogoButton.Location = New System.Drawing.Point(491, 86)
        Me.LogoButton.Name = "LogoButton"
        Me.LogoButton.Size = New System.Drawing.Size(85, 23)
        Me.LogoButton.TabIndex = 7
        Me.LogoButton.Text = "Load Logo..."
        Me.LogoButton.UseVisualStyleBackColor = True
        '
        'CompanyLogoPictureBox
        '
        Me.CompanyLogoPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CompanyLogoPictureBox.DataBindings.Add(New System.Windows.Forms.Binding("Image", Me.CompanyInfoBindingSource, "CompanyLogo", True))
        Me.CompanyLogoPictureBox.Location = New System.Drawing.Point(491, 13)
        Me.CompanyLogoPictureBox.Name = "CompanyLogoPictureBox"
        Me.CompanyLogoPictureBox.Size = New System.Drawing.Size(85, 70)
        Me.CompanyLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.CompanyLogoPictureBox.TabIndex = 29
        Me.CompanyLogoPictureBox.TabStop = False
        '
        'PINNoLabel
        '
        Me.PINNoLabel.AutoSize = True
        Me.PINNoLabel.Location = New System.Drawing.Point(6, 98)
        Me.PINNoLabel.Name = "PINNoLabel"
        Me.PINNoLabel.Size = New System.Drawing.Size(55, 13)
        Me.PINNoLabel.TabIndex = 28
        Me.PINNoLabel.Text = "PayBillNo."
        '
        'LegalNameTextBox
        '
        Me.LegalNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "LegalName", True))
        Me.LegalNameTextBox.Location = New System.Drawing.Point(105, 39)
        Me.LegalNameTextBox.Name = "LegalNameTextBox"
        Me.LegalNameTextBox.Size = New System.Drawing.Size(177, 20)
        Me.LegalNameTextBox.TabIndex = 1
        '
        'CompanyNameTextBox
        '
        Me.CompanyNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "CompanyName", True))
        Me.CompanyNameTextBox.Location = New System.Drawing.Point(105, 13)
        Me.CompanyNameTextBox.Name = "CompanyNameTextBox"
        Me.CompanyNameTextBox.Size = New System.Drawing.Size(380, 20)
        Me.CompanyNameTextBox.TabIndex = 0
        '
        'PinNoTextBox
        '
        Me.PinNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "PinNo", True))
        Me.PinNoTextBox.Location = New System.Drawing.Point(105, 95)
        Me.PinNoTextBox.Name = "PinNoTextBox"
        Me.PinNoTextBox.Size = New System.Drawing.Size(178, 20)
        Me.PinNoTextBox.TabIndex = 5
        '
        'PettyCashGroupBox
        '
        Me.PettyCashGroupBox.Controls.Add(PettyCashMinLabel)
        Me.PettyCashGroupBox.Controls.Add(Me.PettyCashMinTextBox)
        Me.PettyCashGroupBox.Controls.Add(PettyCashMaxLabel)
        Me.PettyCashGroupBox.Controls.Add(Me.PettyCashMaxTextBox)
        Me.PettyCashGroupBox.Location = New System.Drawing.Point(304, 348)
        Me.PettyCashGroupBox.Name = "PettyCashGroupBox"
        Me.PettyCashGroupBox.Size = New System.Drawing.Size(290, 75)
        Me.PettyCashGroupBox.TabIndex = 31
        Me.PettyCashGroupBox.TabStop = False
        Me.PettyCashGroupBox.Text = "Petty Cash Limits"
        '
        'PettyCashMinTextBox
        '
        Me.PettyCashMinTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "PettyCashMin", True))
        Me.PettyCashMinTextBox.Location = New System.Drawing.Point(102, 44)
        Me.PettyCashMinTextBox.Name = "PettyCashMinTextBox"
        Me.PettyCashMinTextBox.Size = New System.Drawing.Size(175, 20)
        Me.PettyCashMinTextBox.TabIndex = 3
        Me.PettyCashMinTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PettyCashMaxTextBox
        '
        Me.PettyCashMaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "PettyCashMax", True))
        Me.PettyCashMaxTextBox.Location = New System.Drawing.Point(102, 18)
        Me.PettyCashMaxTextBox.Name = "PettyCashMaxTextBox"
        Me.PettyCashMaxTextBox.Size = New System.Drawing.Size(175, 20)
        Me.PettyCashMaxTextBox.TabIndex = 1
        Me.PettyCashMaxTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PhysicalAddressGroupBox
        '
        Me.PhysicalAddressGroupBox.Controls.Add(Me.BuildingTextBox)
        Me.PhysicalAddressGroupBox.Controls.Add(RoadLabel)
        Me.PhysicalAddressGroupBox.Controls.Add(BuildingLabel)
        Me.PhysicalAddressGroupBox.Controls.Add(Me.RoadTextBox)
        Me.PhysicalAddressGroupBox.Controls.Add(TownLabel)
        Me.PhysicalAddressGroupBox.Controls.Add(Me.TownTextBox)
        Me.PhysicalAddressGroupBox.Controls.Add(Me.POBoxTextBox)
        Me.PhysicalAddressGroupBox.Controls.Add(POBoxLabel)
        Me.PhysicalAddressGroupBox.Controls.Add(Me.PostalCodeTextBox)
        Me.PhysicalAddressGroupBox.Controls.Add(PostalCodeLabel)
        Me.PhysicalAddressGroupBox.Location = New System.Drawing.Point(8, 189)
        Me.PhysicalAddressGroupBox.Name = "PhysicalAddressGroupBox"
        Me.PhysicalAddressGroupBox.Size = New System.Drawing.Size(291, 153)
        Me.PhysicalAddressGroupBox.TabIndex = 1
        Me.PhysicalAddressGroupBox.TabStop = False
        Me.PhysicalAddressGroupBox.Text = "Physical Address"
        '
        'BuildingTextBox
        '
        Me.BuildingTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Building", True))
        Me.BuildingTextBox.Location = New System.Drawing.Point(106, 19)
        Me.BuildingTextBox.Name = "BuildingTextBox"
        Me.BuildingTextBox.Size = New System.Drawing.Size(178, 20)
        Me.BuildingTextBox.TabIndex = 0
        '
        'RoadTextBox
        '
        Me.RoadTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Road", True))
        Me.RoadTextBox.Location = New System.Drawing.Point(106, 45)
        Me.RoadTextBox.Name = "RoadTextBox"
        Me.RoadTextBox.Size = New System.Drawing.Size(178, 20)
        Me.RoadTextBox.TabIndex = 1
        '
        'TownTextBox
        '
        Me.TownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Town", True))
        Me.TownTextBox.Location = New System.Drawing.Point(106, 123)
        Me.TownTextBox.Name = "TownTextBox"
        Me.TownTextBox.Size = New System.Drawing.Size(178, 20)
        Me.TownTextBox.TabIndex = 4
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(106, 71)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(178, 20)
        Me.POBoxTextBox.TabIndex = 2
        '
        'PostalCodeTextBox
        '
        Me.PostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "PostalCode", True))
        Me.PostalCodeTextBox.Location = New System.Drawing.Point(106, 97)
        Me.PostalCodeTextBox.Name = "PostalCodeTextBox"
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(178, 20)
        Me.PostalCodeTextBox.TabIndex = 3
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.SignsBtn)
        Me.GroupBox1.Controls.Add(Me.ApproveCheckBox)
        Me.GroupBox1.Controls.Add(Me.CurrencyIDComboBox)
        Me.GroupBox1.Controls.Add(CurrencyIDLabel)
        Me.GroupBox1.Controls.Add(Me.GenerateNoCheckBox)
        Me.GroupBox1.Location = New System.Drawing.Point(304, 425)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(290, 105)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Settings"
        '
        'ApproveCheckBox
        '
        Me.ApproveCheckBox.AutoSize = True
        Me.ApproveCheckBox.Checked = True
        Me.ApproveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ApproveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.CompanyInfoBindingSource, "Approve", True))
        Me.ApproveCheckBox.Location = New System.Drawing.Point(102, 47)
        Me.ApproveCheckBox.Name = "ApproveCheckBox"
        Me.ApproveCheckBox.Size = New System.Drawing.Size(125, 17)
        Me.ApproveCheckBox.TabIndex = 1
        Me.ApproveCheckBox.Text = "Approve Transaction"
        Me.ApproveCheckBox.UseVisualStyleBackColor = True
        '
        'CurrencyIDComboBox
        '
        Me.CurrencyIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CompanyInfoBindingSource, "CurrencyID", True))
        Me.CurrencyIDComboBox.DataSource = Me.CurrencyBindingSource
        Me.CurrencyIDComboBox.DisplayMember = "Currency"
        Me.CurrencyIDComboBox.FormattingEnabled = True
        Me.CurrencyIDComboBox.Location = New System.Drawing.Point(102, 20)
        Me.CurrencyIDComboBox.Name = "CurrencyIDComboBox"
        Me.CurrencyIDComboBox.Size = New System.Drawing.Size(175, 21)
        Me.CurrencyIDComboBox.TabIndex = 0
        Me.CurrencyIDComboBox.ValueMember = "CurrencyID"
        '
        'CurrencyBindingSource
        '
        Me.CurrencyBindingSource.DataMember = "Currency"
        Me.CurrencyBindingSource.DataSource = Me.MyDataSet
        '
        'GenerateNoCheckBox
        '
        Me.GenerateNoCheckBox.Checked = True
        Me.GenerateNoCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.GenerateNoCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.CompanyInfoBindingSource, "GenerateNo", True))
        Me.GenerateNoCheckBox.Location = New System.Drawing.Point(102, 70)
        Me.GenerateNoCheckBox.Name = "GenerateNoCheckBox"
        Me.GenerateNoCheckBox.Size = New System.Drawing.Size(136, 24)
        Me.GenerateNoCheckBox.TabIndex = 2
        Me.GenerateNoCheckBox.Text = "Generate Employee No"
        Me.GenerateNoCheckBox.UseVisualStyleBackColor = True
        '
        'FYEndDateDateTimePicker
        '
        Me.FYEndDateDateTimePicker.CustomFormat = "d/MM"
        Me.FYEndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.CompanyInfoBindingSource, "FYEnd", True))
        Me.FYEndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.FYEndDateDateTimePicker.Location = New System.Drawing.Point(437, 161)
        Me.FYEndDateDateTimePicker.Name = "FYEndDateDateTimePicker"
        Me.FYEndDateDateTimePicker.Size = New System.Drawing.Size(66, 20)
        Me.FYEndDateDateTimePicker.TabIndex = 4
        Me.FYEndDateDateTimePicker.Visible = False
        '
        'RemindersDefaultsGroupBox
        '
        Me.RemindersDefaultsGroupBox.Controls.Add(ShowRemindersLabel)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.ShowToAllCheckBox)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.Over1YrIDLabelIDComboBox)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.Threeto12MonthsIDComboBox)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.Oneto3MonthsIDComboBox)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.LessThan1WkIDComboBox)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.LessThan1WkLabel)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.LessThan1MonthIDComboBox)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.Over1YrLabel)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.Threeto12MonthsLabel)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.Oneto3MonthsLabel)
        Me.RemindersDefaultsGroupBox.Controls.Add(Me.LessThan1MonthLabel)
        Me.RemindersDefaultsGroupBox.Location = New System.Drawing.Point(8, 344)
        Me.RemindersDefaultsGroupBox.Name = "RemindersDefaultsGroupBox"
        Me.RemindersDefaultsGroupBox.Size = New System.Drawing.Size(291, 186)
        Me.RemindersDefaultsGroupBox.TabIndex = 3
        Me.RemindersDefaultsGroupBox.TabStop = False
        Me.RemindersDefaultsGroupBox.Text = "Reminders Defaults"
        '
        'ShowToAllCheckBox
        '
        Me.ShowToAllCheckBox.AutoSize = True
        Me.ShowToAllCheckBox.Checked = True
        Me.ShowToAllCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ShowToAllCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.CompanyInfoBindingSource, "ShowToall", True))
        Me.ShowToAllCheckBox.Location = New System.Drawing.Point(165, 160)
        Me.ShowToAllCheckBox.Name = "ShowToAllCheckBox"
        Me.ShowToAllCheckBox.Size = New System.Drawing.Size(15, 14)
        Me.ShowToAllCheckBox.TabIndex = 5
        Me.ShowToAllCheckBox.UseVisualStyleBackColor = True
        '
        'Over1YrIDLabelIDComboBox
        '
        Me.Over1YrIDLabelIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Over1Yr", True))
        Me.Over1YrIDLabelIDComboBox.FormattingEnabled = True
        Me.Over1YrIDLabelIDComboBox.Items.AddRange(New Object() {"1 month", "2 months", "3 months"})
        Me.Over1YrIDLabelIDComboBox.Location = New System.Drawing.Point(106, 134)
        Me.Over1YrIDLabelIDComboBox.Name = "Over1YrIDLabelIDComboBox"
        Me.Over1YrIDLabelIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.Over1YrIDLabelIDComboBox.TabIndex = 4
        Me.Over1YrIDLabelIDComboBox.Text = "- Select Period -"
        '
        'Threeto12MonthsIDComboBox
        '
        Me.Threeto12MonthsIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Threeto12Months", True))
        Me.Threeto12MonthsIDComboBox.FormattingEnabled = True
        Me.Threeto12MonthsIDComboBox.Items.AddRange(New Object() {"1 week", "2 weeks", "1 month", "2 months"})
        Me.Threeto12MonthsIDComboBox.Location = New System.Drawing.Point(106, 107)
        Me.Threeto12MonthsIDComboBox.Name = "Threeto12MonthsIDComboBox"
        Me.Threeto12MonthsIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.Threeto12MonthsIDComboBox.TabIndex = 3
        Me.Threeto12MonthsIDComboBox.Text = "- Select Period -"
        '
        'Oneto3MonthsIDComboBox
        '
        Me.Oneto3MonthsIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Oneto3Months", True))
        Me.Oneto3MonthsIDComboBox.FormattingEnabled = True
        Me.Oneto3MonthsIDComboBox.Items.AddRange(New Object() {"3 workdays", "1 week", "2 weeks"})
        Me.Oneto3MonthsIDComboBox.Location = New System.Drawing.Point(106, 81)
        Me.Oneto3MonthsIDComboBox.Name = "Oneto3MonthsIDComboBox"
        Me.Oneto3MonthsIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.Oneto3MonthsIDComboBox.TabIndex = 2
        Me.Oneto3MonthsIDComboBox.Text = "- Select Period -"
        '
        'LessThan1WkIDComboBox
        '
        Me.LessThan1WkIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "LessThan1Wk", True))
        Me.LessThan1WkIDComboBox.FormattingEnabled = True
        Me.LessThan1WkIDComboBox.Items.AddRange(New Object() {"5 minutes", "15 mintues", "30 minutes", "1 hour", "6 hours", "12 hours", "24 hours", "48 hours"})
        Me.LessThan1WkIDComboBox.Location = New System.Drawing.Point(106, 29)
        Me.LessThan1WkIDComboBox.Name = "LessThan1WkIDComboBox"
        Me.LessThan1WkIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.LessThan1WkIDComboBox.TabIndex = 0
        Me.LessThan1WkIDComboBox.Text = "- Select Period -"
        '
        'LessThan1WkLabel
        '
        Me.LessThan1WkLabel.AutoSize = True
        Me.LessThan1WkLabel.Location = New System.Drawing.Point(13, 32)
        Me.LessThan1WkLabel.Name = "LessThan1WkLabel"
        Me.LessThan1WkLabel.Size = New System.Drawing.Size(94, 13)
        Me.LessThan1WkLabel.TabIndex = 9
        Me.LessThan1WkLabel.Text = "Less than 1 week:"
        '
        'LessThan1MonthIDComboBox
        '
        Me.LessThan1MonthIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "LessThan1Month", True))
        Me.LessThan1MonthIDComboBox.FormattingEnabled = True
        Me.LessThan1MonthIDComboBox.Items.AddRange(New Object() {"1 workday", "2 workdays", "3 workdays", "1 week"})
        Me.LessThan1MonthIDComboBox.Location = New System.Drawing.Point(106, 56)
        Me.LessThan1MonthIDComboBox.Name = "LessThan1MonthIDComboBox"
        Me.LessThan1MonthIDComboBox.Size = New System.Drawing.Size(177, 21)
        Me.LessThan1MonthIDComboBox.TabIndex = 1
        Me.LessThan1MonthIDComboBox.Text = "- Select Period -"
        '
        'Over1YrLabel
        '
        Me.Over1YrLabel.AutoSize = True
        Me.Over1YrLabel.Location = New System.Drawing.Point(12, 136)
        Me.Over1YrLabel.Name = "Over1YrLabel"
        Me.Over1YrLabel.Size = New System.Drawing.Size(81, 13)
        Me.Over1YrLabel.TabIndex = 4
        Me.Over1YrLabel.Text = "Over One Year:"
        '
        'Threeto12MonthsLabel
        '
        Me.Threeto12MonthsLabel.AutoSize = True
        Me.Threeto12MonthsLabel.Location = New System.Drawing.Point(12, 109)
        Me.Threeto12MonthsLabel.Name = "Threeto12MonthsLabel"
        Me.Threeto12MonthsLabel.Size = New System.Drawing.Size(74, 13)
        Me.Threeto12MonthsLabel.TabIndex = 3
        Me.Threeto12MonthsLabel.Text = "3 - 12 months:"
        '
        'Oneto3MonthsLabel
        '
        Me.Oneto3MonthsLabel.AutoSize = True
        Me.Oneto3MonthsLabel.Location = New System.Drawing.Point(12, 83)
        Me.Oneto3MonthsLabel.Name = "Oneto3MonthsLabel"
        Me.Oneto3MonthsLabel.Size = New System.Drawing.Size(69, 13)
        Me.Oneto3MonthsLabel.TabIndex = 2
        Me.Oneto3MonthsLabel.Text = "1 - 3 Months:"
        '
        'LessThan1MonthLabel
        '
        Me.LessThan1MonthLabel.AutoSize = True
        Me.LessThan1MonthLabel.Location = New System.Drawing.Point(12, 58)
        Me.LessThan1MonthLabel.Name = "LessThan1MonthLabel"
        Me.LessThan1MonthLabel.Size = New System.Drawing.Size(97, 13)
        Me.LessThan1MonthLabel.TabIndex = 1
        Me.LessThan1MonthLabel.Text = "Less than 1 month:"
        '
        'TelephonesGroupBox
        '
        Me.TelephonesGroupBox.Controls.Add(Me.WebsiteTextBox)
        Me.TelephonesGroupBox.Controls.Add(Me.Tel1TextBox)
        Me.TelephonesGroupBox.Controls.Add(EmailAddressLabel)
        Me.TelephonesGroupBox.Controls.Add(Me.Tel3TextBox)
        Me.TelephonesGroupBox.Controls.Add(Me.EmailAddressTextBox)
        Me.TelephonesGroupBox.Controls.Add(WebsiteLabel)
        Me.TelephonesGroupBox.Controls.Add(OtherTelLabel)
        Me.TelephonesGroupBox.Controls.Add(Me.Tel2TextBox)
        Me.TelephonesGroupBox.Controls.Add(Tel2Label)
        Me.TelephonesGroupBox.Controls.Add(Tel1Label)
        Me.TelephonesGroupBox.Location = New System.Drawing.Point(304, 189)
        Me.TelephonesGroupBox.Name = "TelephonesGroupBox"
        Me.TelephonesGroupBox.Size = New System.Drawing.Size(290, 153)
        Me.TelephonesGroupBox.TabIndex = 2
        Me.TelephonesGroupBox.TabStop = False
        Me.TelephonesGroupBox.Text = "Telephones:"
        '
        'WebsiteTextBox
        '
        Me.WebsiteTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Website", True))
        Me.WebsiteTextBox.Location = New System.Drawing.Point(102, 45)
        Me.WebsiteTextBox.Name = "WebsiteTextBox"
        Me.WebsiteTextBox.Size = New System.Drawing.Size(175, 20)
        Me.WebsiteTextBox.TabIndex = 1
        '
        'Tel1TextBox
        '
        Me.Tel1TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Tel1", True))
        Me.Tel1TextBox.Location = New System.Drawing.Point(102, 71)
        Me.Tel1TextBox.Name = "Tel1TextBox"
        Me.Tel1TextBox.Size = New System.Drawing.Size(175, 20)
        Me.Tel1TextBox.TabIndex = 2
        '
        'Tel3TextBox
        '
        Me.Tel3TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Tel3", True))
        Me.Tel3TextBox.Location = New System.Drawing.Point(102, 123)
        Me.Tel3TextBox.Name = "Tel3TextBox"
        Me.Tel3TextBox.Size = New System.Drawing.Size(175, 20)
        Me.Tel3TextBox.TabIndex = 4
        '
        'EmailAddressTextBox
        '
        Me.EmailAddressTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "EmailAddress", True))
        Me.EmailAddressTextBox.Location = New System.Drawing.Point(102, 19)
        Me.EmailAddressTextBox.Name = "EmailAddressTextBox"
        Me.EmailAddressTextBox.Size = New System.Drawing.Size(175, 20)
        Me.EmailAddressTextBox.TabIndex = 0
        '
        'Tel2TextBox
        '
        Me.Tel2TextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CompanyInfoBindingSource, "Tel2", True))
        Me.Tel2TextBox.Location = New System.Drawing.Point(102, 97)
        Me.Tel2TextBox.Name = "Tel2TextBox"
        Me.Tel2TextBox.Size = New System.Drawing.Size(175, 20)
        Me.Tel2TextBox.TabIndex = 3
        '
        'EmailTab
        '
        Me.EmailTab.Controls.Add(Me.GroupBox2)
        Me.EmailTab.Location = New System.Drawing.Point(4, 22)
        Me.EmailTab.Name = "EmailTab"
        Me.EmailTab.Padding = New System.Windows.Forms.Padding(3)
        Me.EmailTab.Size = New System.Drawing.Size(624, 546)
        Me.EmailTab.TabIndex = 1
        Me.EmailTab.Text = "Email Credentials."
        Me.EmailTab.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.DelFileButton)
        Me.GroupBox2.Controls.Add(Me.FilePictureBox)
        Me.GroupBox2.Controls.Add(Me.EnlargeButton)
        Me.GroupBox2.Controls.Add(Me.FileListBox)
        Me.GroupBox2.Controls.Add(Me.PhotosGroupBox)
        Me.GroupBox2.Controls.Add(Me.RenameFileButton)
        Me.GroupBox2.Controls.Add(Me.SenderNameTextBox)
        Me.GroupBox2.Controls.Add(Me.AddFileButton)
        Me.GroupBox2.Controls.Add(SenderNameLabel)
        Me.GroupBox2.Controls.Add(Me.EndTimeDateTimePicker)
        Me.GroupBox2.Controls.Add(EndTimeLabel)
        Me.GroupBox2.Controls.Add(SenderEmailLabel)
        Me.GroupBox2.Controls.Add(Me.StartTimeDateTimePicker)
        Me.GroupBox2.Controls.Add(Me.SenderEmailTextBox)
        Me.GroupBox2.Controls.Add(StartTimeLabel)
        Me.GroupBox2.Controls.Add(SendingHostLabel)
        Me.GroupBox2.Controls.Add(Me.MaxHourTextBox)
        Me.GroupBox2.Controls.Add(Me.SendingHostTextBox)
        Me.GroupBox2.Controls.Add(MaxHourLabel)
        Me.GroupBox2.Controls.Add(IncomingSMTPLabel)
        Me.GroupBox2.Controls.Add(Me.ReplyToEmailTextBox)
        Me.GroupBox2.Controls.Add(Me.IncomingSMTPTextBox)
        Me.GroupBox2.Controls.Add(ReplyToEmailLabel)
        Me.GroupBox2.Controls.Add(UsernameLabel)
        Me.GroupBox2.Controls.Add(Me.ReplyToNameTextBox)
        Me.GroupBox2.Controls.Add(Me.UsernameTextBox)
        Me.GroupBox2.Controls.Add(ReplyToNameLabel)
        Me.GroupBox2.Controls.Add(PasswordLabel)
        Me.GroupBox2.Controls.Add(Me.SignatureTextBox)
        Me.GroupBox2.Controls.Add(Me.PasswordTextBox)
        Me.GroupBox2.Controls.Add(SignatureLabel)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox2.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(618, 177)
        Me.GroupBox2.TabIndex = 30
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Email Credentials"
        '
        'DelFileButton
        '
        Me.DelFileButton.Location = New System.Drawing.Point(297, 232)
        Me.DelFileButton.Name = "DelFileButton"
        Me.DelFileButton.Size = New System.Drawing.Size(28, 23)
        Me.DelFileButton.TabIndex = 276
        Me.DelFileButton.UseVisualStyleBackColor = True
        Me.DelFileButton.Visible = False
        '
        'FilePictureBox
        '
        Me.FilePictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FilePictureBox.Enabled = False
        Me.FilePictureBox.Location = New System.Drawing.Point(125, 257)
        Me.FilePictureBox.Name = "FilePictureBox"
        Me.FilePictureBox.Size = New System.Drawing.Size(200, 48)
        Me.FilePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.FilePictureBox.TabIndex = 282
        Me.FilePictureBox.TabStop = False
        Me.FilePictureBox.Visible = False
        '
        'EnlargeButton
        '
        Me.EnlargeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.EnlargeButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnlargeButton.Location = New System.Drawing.Point(233, 232)
        Me.EnlargeButton.Name = "EnlargeButton"
        Me.EnlargeButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeButton.TabIndex = 281
        Me.EnlargeButton.UseVisualStyleBackColor = True
        Me.EnlargeButton.Visible = False
        '
        'FileListBox
        '
        Me.FileListBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.EmailCredentialsBindingSource, "Signature", True))
        Me.FileListBox.FormattingEnabled = True
        Me.FileListBox.Location = New System.Drawing.Point(125, 175)
        Me.FileListBox.Name = "FileListBox"
        Me.FileListBox.Size = New System.Drawing.Size(200, 56)
        Me.FileListBox.TabIndex = 271
        Me.FileListBox.Visible = False
        '
        'EmailCredentialsBindingSource
        '
        Me.EmailCredentialsBindingSource.DataMember = "EmailCredentials"
        Me.EmailCredentialsBindingSource.DataSource = Me.MyDataSet
        '
        'PhotosGroupBox
        '
        Me.PhotosGroupBox.Controls.Add(Me.PrintFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.EmailFileButton)
        Me.PhotosGroupBox.Controls.Add(Me.BackPlayButton)
        Me.PhotosGroupBox.Controls.Add(Me.StopButton)
        Me.PhotosGroupBox.Controls.Add(Me.MoveButton)
        Me.PhotosGroupBox.Controls.Add(Me.PlayButton)
        Me.PhotosGroupBox.Location = New System.Drawing.Point(125, 331)
        Me.PhotosGroupBox.Name = "PhotosGroupBox"
        Me.PhotosGroupBox.Size = New System.Drawing.Size(352, 176)
        Me.PhotosGroupBox.TabIndex = 271
        Me.PhotosGroupBox.TabStop = False
        Me.PhotosGroupBox.Text = "Documents"
        Me.PhotosGroupBox.Visible = False
        '
        'PrintFileButton
        '
        Me.PrintFileButton.Location = New System.Drawing.Point(108, 146)
        Me.PrintFileButton.Name = "PrintFileButton"
        Me.PrintFileButton.Size = New System.Drawing.Size(28, 23)
        Me.PrintFileButton.TabIndex = 275
        Me.PrintFileButton.UseVisualStyleBackColor = True
        Me.PrintFileButton.Visible = False
        '
        'EmailFileButton
        '
        Me.EmailFileButton.Location = New System.Drawing.Point(74, 146)
        Me.EmailFileButton.Name = "EmailFileButton"
        Me.EmailFileButton.Size = New System.Drawing.Size(28, 23)
        Me.EmailFileButton.TabIndex = 274
        Me.EmailFileButton.UseVisualStyleBackColor = True
        Me.EmailFileButton.Visible = False
        '
        'BackPlayButton
        '
        Me.BackPlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackPlayButton.Location = New System.Drawing.Point(209, 146)
        Me.BackPlayButton.Name = "BackPlayButton"
        Me.BackPlayButton.Size = New System.Drawing.Size(34, 23)
        Me.BackPlayButton.TabIndex = 278
        Me.BackPlayButton.UseVisualStyleBackColor = True
        Me.BackPlayButton.Visible = False
        '
        'StopButton
        '
        Me.StopButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.StopButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopButton.Location = New System.Drawing.Point(245, 146)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(25, 23)
        Me.StopButton.TabIndex = 279
        Me.StopButton.UseVisualStyleBackColor = True
        Me.StopButton.Visible = False
        '
        'MoveButton
        '
        Me.MoveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MoveButton.Location = New System.Drawing.Point(175, 146)
        Me.MoveButton.Name = "MoveButton"
        Me.MoveButton.Size = New System.Drawing.Size(25, 23)
        Me.MoveButton.TabIndex = 277
        Me.MoveButton.UseVisualStyleBackColor = True
        Me.MoveButton.Visible = False
        '
        'PlayButton
        '
        Me.PlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlayButton.Location = New System.Drawing.Point(270, 146)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(34, 23)
        Me.PlayButton.TabIndex = 280
        Me.PlayButton.UseVisualStyleBackColor = True
        Me.PlayButton.Visible = False
        '
        'RenameFileButton
        '
        Me.RenameFileButton.Location = New System.Drawing.Point(170, 232)
        Me.RenameFileButton.Name = "RenameFileButton"
        Me.RenameFileButton.Size = New System.Drawing.Size(28, 23)
        Me.RenameFileButton.TabIndex = 273
        Me.RenameFileButton.UseVisualStyleBackColor = True
        Me.RenameFileButton.Visible = False
        '
        'SenderNameTextBox
        '
        Me.SenderNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "SenderName", True))
        Me.SenderNameTextBox.Location = New System.Drawing.Point(125, 19)
        Me.SenderNameTextBox.Name = "SenderNameTextBox"
        Me.SenderNameTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SenderNameTextBox.TabIndex = 3
        '
        'AddFileButton
        '
        Me.AddFileButton.Location = New System.Drawing.Point(125, 232)
        Me.AddFileButton.Name = "AddFileButton"
        Me.AddFileButton.Size = New System.Drawing.Size(28, 23)
        Me.AddFileButton.TabIndex = 272
        Me.AddFileButton.UseVisualStyleBackColor = True
        Me.AddFileButton.Visible = False
        '
        'EndTimeDateTimePicker
        '
        Me.EndTimeDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmailCredentialsBindingSource, "EndTime", True))
        Me.EndTimeDateTimePicker.Location = New System.Drawing.Point(420, 120)
        Me.EndTimeDateTimePicker.Name = "EndTimeDateTimePicker"
        Me.EndTimeDateTimePicker.Size = New System.Drawing.Size(192, 20)
        Me.EndTimeDateTimePicker.TabIndex = 29
        Me.EndTimeDateTimePicker.Visible = False
        '
        'StartTimeDateTimePicker
        '
        Me.StartTimeDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmailCredentialsBindingSource, "StartTime", True))
        Me.StartTimeDateTimePicker.Location = New System.Drawing.Point(420, 94)
        Me.StartTimeDateTimePicker.Name = "StartTimeDateTimePicker"
        Me.StartTimeDateTimePicker.Size = New System.Drawing.Size(192, 20)
        Me.StartTimeDateTimePicker.TabIndex = 27
        Me.StartTimeDateTimePicker.Visible = False
        '
        'SenderEmailTextBox
        '
        Me.SenderEmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "SenderEmail", True))
        Me.SenderEmailTextBox.Location = New System.Drawing.Point(125, 45)
        Me.SenderEmailTextBox.Name = "SenderEmailTextBox"
        Me.SenderEmailTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SenderEmailTextBox.TabIndex = 5
        '
        'MaxHourTextBox
        '
        Me.MaxHourTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "MaxHour", True))
        Me.MaxHourTextBox.Location = New System.Drawing.Point(420, 71)
        Me.MaxHourTextBox.Name = "MaxHourTextBox"
        Me.MaxHourTextBox.Size = New System.Drawing.Size(192, 20)
        Me.MaxHourTextBox.TabIndex = 23
        Me.MaxHourTextBox.Visible = False
        '
        'SendingHostTextBox
        '
        Me.SendingHostTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "SendingHost", True))
        Me.SendingHostTextBox.Location = New System.Drawing.Point(125, 71)
        Me.SendingHostTextBox.Name = "SendingHostTextBox"
        Me.SendingHostTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SendingHostTextBox.TabIndex = 7
        '
        'ReplyToEmailTextBox
        '
        Me.ReplyToEmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "ReplyToEmail", True))
        Me.ReplyToEmailTextBox.Location = New System.Drawing.Point(420, 45)
        Me.ReplyToEmailTextBox.Name = "ReplyToEmailTextBox"
        Me.ReplyToEmailTextBox.Size = New System.Drawing.Size(192, 20)
        Me.ReplyToEmailTextBox.TabIndex = 19
        '
        'IncomingSMTPTextBox
        '
        Me.IncomingSMTPTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "IncomingSMTP", True))
        Me.IncomingSMTPTextBox.Location = New System.Drawing.Point(125, 97)
        Me.IncomingSMTPTextBox.Name = "IncomingSMTPTextBox"
        Me.IncomingSMTPTextBox.Size = New System.Drawing.Size(200, 20)
        Me.IncomingSMTPTextBox.TabIndex = 9
        '
        'ReplyToNameTextBox
        '
        Me.ReplyToNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "ReplyToName", True))
        Me.ReplyToNameTextBox.Location = New System.Drawing.Point(420, 19)
        Me.ReplyToNameTextBox.Name = "ReplyToNameTextBox"
        Me.ReplyToNameTextBox.Size = New System.Drawing.Size(192, 20)
        Me.ReplyToNameTextBox.TabIndex = 17
        '
        'UsernameTextBox
        '
        Me.UsernameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "Username", True))
        Me.UsernameTextBox.Location = New System.Drawing.Point(125, 123)
        Me.UsernameTextBox.Name = "UsernameTextBox"
        Me.UsernameTextBox.Size = New System.Drawing.Size(200, 20)
        Me.UsernameTextBox.TabIndex = 11
        '
        'SignatureTextBox
        '
        Me.SignatureTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "Signature", True))
        Me.SignatureTextBox.Location = New System.Drawing.Point(125, 175)
        Me.SignatureTextBox.Name = "SignatureTextBox"
        Me.SignatureTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SignatureTextBox.TabIndex = 15
        Me.SignatureTextBox.Visible = False
        '
        'PasswordTextBox
        '
        Me.PasswordTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmailCredentialsBindingSource, "Password", True))
        Me.PasswordTextBox.Location = New System.Drawing.Point(125, 149)
        Me.PasswordTextBox.Name = "PasswordTextBox"
        Me.PasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox.Size = New System.Drawing.Size(200, 20)
        Me.PasswordTextBox.TabIndex = 13
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel4.Controls.Add(Me.SplitContainer2)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(97, 576)
        Me.Panel4.TabIndex = 0
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.AutoScroll = True
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(93, 572)
        Me.SplitContainer2.SplitterDistance = 508
        Me.SplitContainer2.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(7, 6)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(7, 35)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 43
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(7, 13)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
        '
        'MyToolTip
        '
        Me.MyToolTip.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        '
        'CalendarDayTableAdapter
        '
        Me.CalendarDayTableAdapter.ClearBeforeFill = True
        '
        'CalendarMonthTableAdapter
        '
        Me.CalendarMonthTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.CalendarDayTableAdapter = Me.CalendarDayTableAdapter
        Me.TableAdapterManager.CalendarMonthTableAdapter = Me.CalendarMonthTableAdapter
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
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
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
        'CurrencyTableAdapter
        '
        Me.CurrencyTableAdapter.ClearBeforeFill = True
        '
        'EmailCredentialsTableAdapter
        '
        Me.EmailCredentialsTableAdapter.ClearBeforeFill = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenImageFileDialog"
        '
        'Timer
        '
        '
        'SignsBtn
        '
        Me.SignsBtn.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.SignsBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.SignsBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.SignsBtn.Location = New System.Drawing.Point(9, 43)
        Me.SignsBtn.Name = "SignsBtn"
        Me.SignsBtn.Size = New System.Drawing.Size(85, 23)
        Me.SignsBtn.TabIndex = 85
        Me.SignsBtn.Text = "Signatories"
        Me.SignsBtn.UseVisualStyleBackColor = False
        '
        'CompanyInfoDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(745, 580)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CompanyInfoDialog"
        Me.Text = " Church Information"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.MyTab.ResumeLayout(False)
        Me.CoInfoTab.ResumeLayout(False)
        Me.CoInfoTab.PerformLayout()
        Me.IdentityGroupBox.ResumeLayout(False)
        Me.IdentityGroupBox.PerformLayout()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CalendarDayBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CalendarMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyLogoPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PettyCashGroupBox.ResumeLayout(False)
        Me.PettyCashGroupBox.PerformLayout()
        Me.PhysicalAddressGroupBox.ResumeLayout(False)
        Me.PhysicalAddressGroupBox.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RemindersDefaultsGroupBox.ResumeLayout(False)
        Me.RemindersDefaultsGroupBox.PerformLayout()
        Me.TelephonesGroupBox.ResumeLayout(False)
        Me.TelephonesGroupBox.PerformLayout()
        Me.EmailTab.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmailCredentialsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PhotosGroupBox.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents WebsiteTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailAddressTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelephonesGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents Tel1TextBox As System.Windows.Forms.TextBox
    Friend WithEvents Tel3TextBox As System.Windows.Forms.TextBox
    Friend WithEvents Tel2TextBox As System.Windows.Forms.TextBox
    Friend WithEvents PhysicalAddressGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents BuildingTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RoadTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TownTextBox As System.Windows.Forms.TextBox
    Friend WithEvents POBoxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PostalCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IdentityGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents PINNoLabel As System.Windows.Forms.Label
    Friend WithEvents LegalNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CompanyNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PinNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents FYDateLabel As System.Windows.Forms.Label
    Friend WithEvents FYEndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CompanyLogoPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents LogoButton As System.Windows.Forms.Button
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents RemindersDefaultsGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents Over1YrIDLabelIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Threeto12MonthsIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Oneto3MonthsIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents LessThan1WkIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents LessThan1WkLabel As System.Windows.Forms.Label
    Friend WithEvents LessThan1MonthIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Over1YrLabel As System.Windows.Forms.Label
    Friend WithEvents Threeto12MonthsLabel As System.Windows.Forms.Label
    Friend WithEvents Oneto3MonthsLabel As System.Windows.Forms.Label
    Friend WithEvents LessThan1MonthLabel As System.Windows.Forms.Label
    Friend WithEvents VATRegCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents IsComRegLabel As System.Windows.Forms.Label
    Friend WithEvents VATNoLabel As System.Windows.Forms.Label
    Friend WithEvents VATNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ShowToAllCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CoInitialsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CoInitialsLabel As System.Windows.Forms.Label
    Friend WithEvents MyToolTip As System.Windows.Forms.ToolTip
    Friend WithEvents ResetDBaseButton As System.Windows.Forms.Button
    Friend WithEvents NHIFNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents NSSFNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MonthComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CalendarDayBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CalendarDayTableAdapter As ChurchManagement.MainDataSetTableAdapters.CalendarDayTableAdapter
    Friend WithEvents CalendarMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CalendarMonthTableAdapter As ChurchManagement.MainDataSetTableAdapters.CalendarMonthTableAdapter
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents CurrencyIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents GenerateNoCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents CurrencyTableAdapter As ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MemberNoInitialsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MemberNoInitialsLabel As System.Windows.Forms.Label
    Friend WithEvents ApproveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents RegNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PettyCashGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents PettyCashMinTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PettyCashMaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyTab As System.Windows.Forms.TabControl
    Friend WithEvents CoInfoTab As System.Windows.Forms.TabPage
    Friend WithEvents EmailTab As System.Windows.Forms.TabPage
    Friend WithEvents EmailCredentialsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmailCredentialsTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmailCredentialsTableAdapter
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents SenderNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EndTimeDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents StartTimeDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SenderEmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MaxHourTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SendingHostTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReplyToEmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IncomingSMTPTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReplyToNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents UsernameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SignatureTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PasswordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FileListBox As System.Windows.Forms.ListBox
    Friend WithEvents PhotosGroupBox As System.Windows.Forms.GroupBox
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
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Timer As System.Windows.Forms.Timer
    Friend WithEvents SignsBtn As System.Windows.Forms.Button
End Class
