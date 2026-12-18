<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MemberDialog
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MemberDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.DialogCustomerDisplayControlPanel = New System.Windows.Forms.SplitContainer()
        Me.MyTabControl = New System.Windows.Forms.TabControl()
        Me.IdentificationTab = New System.Windows.Forms.TabPage()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.FamilyIDComboBox = New System.Windows.Forms.ComboBox()
        Me.LoadExcelSheetButton = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.ImportButton = New System.Windows.Forms.Button()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.RefNoTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.isFamilyCheckBox = New System.Windows.Forms.CheckBox()
        Me.PPNoRadioButton = New System.Windows.Forms.RadioButton()
        Me.IDNoRadioButton = New System.Windows.Forms.RadioButton()
        Me.DateOfBirthDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SpecialConditionTextBox = New System.Windows.Forms.TextBox()
        Me.SpecialConditionLabel = New System.Windows.Forms.Label()
        Me.MaritalDescTextBox = New System.Windows.Forms.TextBox()
        Me.DateOfBirthLabel = New System.Windows.Forms.Label()
        Me.MaritalDescLabel = New System.Windows.Forms.Label()
        Me.MaritalStatusIDComboBox = New System.Windows.Forms.ComboBox()
        Me.MaritalStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MaritalStatusIDLabel = New System.Windows.Forms.Label()
        Me.PPNoTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDLabel = New System.Windows.Forms.Label()
        Me.IDNoTextBox = New System.Windows.Forms.TextBox()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.MiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.SurnameLabel = New System.Windows.Forms.Label()
        Me.FirstNameLabel = New System.Windows.Forms.Label()
        Me.MiddleNameLabel = New System.Windows.Forms.Label()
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
        Me.CompanyNameLabel = New System.Windows.Forms.Label()
        Me.CompanyNameTextBox = New System.Windows.Forms.TextBox()
        Me.MembershipDetailsTab = New System.Windows.Forms.TabPage()
        Me.MembershipGroupBox = New System.Windows.Forms.GroupBox()
        Me.EmployerAddressTextBox = New System.Windows.Forms.TextBox()
        Me.EmployerAddressLabel = New System.Windows.Forms.Label()
        Me.ConvertedCheckBox = New System.Windows.Forms.CheckBox()
        Me.BaptistCheckBox = New System.Windows.Forms.CheckBox()
        Me.HobbiesTextBox = New System.Windows.Forms.TextBox()
        Me.HobbiesLabel = New System.Windows.Forms.Label()
        Me.InterestsTextBox = New System.Windows.Forms.TextBox()
        Me.InterestsLabel = New System.Windows.Forms.Label()
        Me.GiftsTextBox = New System.Windows.Forms.TextBox()
        Me.GiftsLabel = New System.Windows.Forms.Label()
        Me.LocalChurchParticipationTextBox = New System.Windows.Forms.TextBox()
        Me.ParticipationLabel = New System.Windows.Forms.Label()
        Me.LocalChurchTextBox = New System.Windows.Forms.TextBox()
        Me.LocalChurchLabel = New System.Windows.Forms.Label()
        Me.PlaceOfBaptismTextBox = New System.Windows.Forms.TextBox()
        Me.DateOfConversionDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DateOfBaptismDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.ConversionTestmonyLabel = New System.Windows.Forms.Label()
        Me.PlaceOfBaptismLabel = New System.Windows.Forms.Label()
        Me.ConversionTestmonyTextBox = New System.Windows.Forms.TextBox()
        Me.MemberTypeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.MinistryofInterestTextBox = New System.Windows.Forms.TextBox()
        Me.PreviousChurchTextBox = New System.Windows.Forms.TextBox()
        Me.DateJoinedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmployerTextBox = New System.Windows.Forms.TextBox()
        Me.OccupationTextBox = New System.Windows.Forms.TextBox()
        Me.DateOfConversionLabel = New System.Windows.Forms.Label()
        Me.DateOfBaptismLabel = New System.Windows.Forms.Label()
        Me.MemberTypeLabel = New System.Windows.Forms.Label()
        Me.MinistryOfInterestLabel = New System.Windows.Forms.Label()
        Me.PreviousChurchLabel = New System.Windows.Forms.Label()
        Me.DateJoinedLabel = New System.Windows.Forms.Label()
        Me.EmployerLabel = New System.Windows.Forms.Label()
        Me.OccupationLabel = New System.Windows.Forms.Label()
        Me.OtherFamilyMembersTab = New System.Windows.Forms.TabPage()
        Me.OtherFamilyMembersDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvMemberID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvOtherMemberID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.OtherMemberBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgvMemberName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRelationship = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherFamilyMembersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DocumentManagementTab = New System.Windows.Forms.TabPage()
        Me.ExportToPDFButton = New System.Windows.Forms.Button()
        Me.LastTextBox = New System.Windows.Forms.TextBox()
        Me.FirstTextBox = New System.Windows.Forms.TextBox()
        Me.wTotalTextBox = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.WorkSheetsComboBox = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.OpenFileButton = New System.Windows.Forms.Button()
        Me.FileNameTextBox = New System.Windows.Forms.TextBox()
        Me.exportBtn = New System.Windows.Forms.Button()
        Me.ImportsDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTelPB = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTelERP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvCustomerName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTransNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvDesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.NotesTab = New System.Windows.Forms.TabPage()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.ProgressNotesRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.ExportButton = New System.Windows.Forms.Button()
        Me.PrintButton = New System.Windows.Forms.Button()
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
        Me.MaritalStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.MaritalStatusTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.OtherFamilyMembersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.OtherFamilyMembersTableAdapter()
        Me.dgvContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        ActiveLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogCustomerDisplayControlPanel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DialogCustomerDisplayControlPanel.Panel1.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.Panel2.SuspendLayout()
        Me.DialogCustomerDisplayControlPanel.SuspendLayout()
        Me.MyTabControl.SuspendLayout()
        Me.IdentificationTab.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        CType(Me.MaritalStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ActGroupBox.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.MembershipDetailsTab.SuspendLayout()
        Me.MembershipGroupBox.SuspendLayout()
        Me.OtherFamilyMembersTab.SuspendLayout()
        CType(Me.OtherFamilyMembersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OtherMemberBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OtherFamilyMembersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DocumentManagementTab.SuspendLayout()
        CType(Me.ImportsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PhotosGroupBox.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.NotesTab.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dgvContextMenu.SuspendLayout()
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
        Me.DialogCustomerDisplayControlPanel.Size = New System.Drawing.Size(1370, 661)
        Me.DialogCustomerDisplayControlPanel.SplitterDistance = 1257
        Me.DialogCustomerDisplayControlPanel.TabIndex = 0
        '
        'MyTabControl
        '
        Me.MyTabControl.Controls.Add(Me.IdentificationTab)
        Me.MyTabControl.Controls.Add(Me.MembershipDetailsTab)
        Me.MyTabControl.Controls.Add(Me.OtherFamilyMembersTab)
        Me.MyTabControl.Controls.Add(Me.DocumentManagementTab)
        Me.MyTabControl.Controls.Add(Me.NotesTab)
        Me.MyTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MyTabControl.Location = New System.Drawing.Point(0, 0)
        Me.MyTabControl.Name = "MyTabControl"
        Me.MyTabControl.SelectedIndex = 0
        Me.MyTabControl.Size = New System.Drawing.Size(1253, 657)
        Me.MyTabControl.TabIndex = 136
        '
        'IdentificationTab
        '
        Me.IdentificationTab.Controls.Add(Me.Button1)
        Me.IdentificationTab.Controls.Add(Me.FamilyIDComboBox)
        Me.IdentificationTab.Controls.Add(Me.LoadExcelSheetButton)
        Me.IdentificationTab.Controls.Add(Me.ComboBox1)
        Me.IdentificationTab.Controls.Add(Me.DataGridView1)
        Me.IdentificationTab.Controls.Add(Me.ImportButton)
        Me.IdentificationTab.Controls.Add(Me.GroupBox5)
        Me.IdentificationTab.Controls.Add(ActiveLabel)
        Me.IdentificationTab.Controls.Add(Me.ActiveCheckBox)
        Me.IdentificationTab.Controls.Add(Me.ActGroupBox)
        Me.IdentificationTab.Controls.Add(Me.GroupBox6)
        Me.IdentificationTab.Controls.Add(Me.CompanyNameLabel)
        Me.IdentificationTab.Controls.Add(Me.CompanyNameTextBox)
        Me.IdentificationTab.Location = New System.Drawing.Point(4, 22)
        Me.IdentificationTab.Name = "IdentificationTab"
        Me.IdentificationTab.Padding = New System.Windows.Forms.Padding(3)
        Me.IdentificationTab.Size = New System.Drawing.Size(1245, 631)
        Me.IdentificationTab.TabIndex = 1
        Me.IdentificationTab.Text = "Identification"
        Me.IdentificationTab.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1034, 103)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(123, 23)
        Me.Button1.TabIndex = 145
        Me.Button1.Text = "Post Journals"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'FamilyIDComboBox
        '
        Me.FamilyIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.FamilyIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.FamilyIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CustomerBindingSource, "TitleID", True))
        Me.FamilyIDComboBox.Enabled = False
        Me.FamilyIDComboBox.FormattingEnabled = True
        Me.FamilyIDComboBox.Location = New System.Drawing.Point(539, 83)
        Me.FamilyIDComboBox.Name = "FamilyIDComboBox"
        Me.FamilyIDComboBox.Size = New System.Drawing.Size(65, 21)
        Me.FamilyIDComboBox.TabIndex = 217
        Me.FamilyIDComboBox.Visible = False
        '
        'LoadExcelSheetButton
        '
        Me.LoadExcelSheetButton.Location = New System.Drawing.Point(1034, 42)
        Me.LoadExcelSheetButton.Name = "LoadExcelSheetButton"
        Me.LoadExcelSheetButton.Size = New System.Drawing.Size(123, 23)
        Me.LoadExcelSheetButton.TabIndex = 144
        Me.LoadExcelSheetButton.Text = "LoadExcelSheet"
        Me.LoadExcelSheetButton.UseVisualStyleBackColor = True
        Me.LoadExcelSheetButton.Visible = False
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(1034, 71)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox1.TabIndex = 143
        Me.ComboBox1.Visible = False
        '
        'DataGridView1
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.Location = New System.Drawing.Point(727, 66)
        Me.DataGridView1.Name = "DataGridView1"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.Size = New System.Drawing.Size(136, 52)
        Me.DataGridView1.TabIndex = 142
        Me.DataGridView1.Visible = False
        '
        'ImportButton
        '
        Me.ImportButton.Location = New System.Drawing.Point(1034, 129)
        Me.ImportButton.Name = "ImportButton"
        Me.ImportButton.Size = New System.Drawing.Size(123, 23)
        Me.ImportButton.TabIndex = 141
        Me.ImportButton.Text = "Import Financials"
        Me.ImportButton.UseVisualStyleBackColor = True
        Me.ImportButton.Visible = False
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.RefNoTextBox)
        Me.GroupBox5.Controls.Add(Me.Label1)
        Me.GroupBox5.Controls.Add(Me.isFamilyCheckBox)
        Me.GroupBox5.Controls.Add(Me.PPNoRadioButton)
        Me.GroupBox5.Controls.Add(Me.IDNoRadioButton)
        Me.GroupBox5.Controls.Add(Me.DateOfBirthDateTimePicker)
        Me.GroupBox5.Controls.Add(Me.SpecialConditionTextBox)
        Me.GroupBox5.Controls.Add(Me.SpecialConditionLabel)
        Me.GroupBox5.Controls.Add(Me.MaritalDescTextBox)
        Me.GroupBox5.Controls.Add(Me.DateOfBirthLabel)
        Me.GroupBox5.Controls.Add(Me.MaritalDescLabel)
        Me.GroupBox5.Controls.Add(Me.MaritalStatusIDComboBox)
        Me.GroupBox5.Controls.Add(Me.MaritalStatusIDLabel)
        Me.GroupBox5.Controls.Add(Me.PPNoTextBox)
        Me.GroupBox5.Controls.Add(Me.TitleIDLabel)
        Me.GroupBox5.Controls.Add(Me.IDNoTextBox)
        Me.GroupBox5.Controls.Add(Me.SurnameTextBox)
        Me.GroupBox5.Controls.Add(Me.MiddleNameTextBox)
        Me.GroupBox5.Controls.Add(Me.FirstNameTextBox)
        Me.GroupBox5.Controls.Add(Me.TitleIDComboBox)
        Me.GroupBox5.Controls.Add(Me.SurnameLabel)
        Me.GroupBox5.Controls.Add(Me.FirstNameLabel)
        Me.GroupBox5.Controls.Add(Me.MiddleNameLabel)
        Me.GroupBox5.Location = New System.Drawing.Point(6, 9)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(451, 358)
        Me.GroupBox5.TabIndex = 0
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Identity"
        '
        'RefNoTextBox
        '
        Me.RefNoTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.RefNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "RefNo", True))
        Me.RefNoTextBox.Location = New System.Drawing.Point(270, 20)
        Me.RefNoTextBox.Name = "RefNoTextBox"
        Me.RefNoTextBox.Size = New System.Drawing.Size(137, 20)
        Me.RefNoTextBox.TabIndex = 219
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(196, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 13)
        Me.Label1.TabIndex = 218
        Me.Label1.Text = "Member No,:"
        '
        'isFamilyCheckBox
        '
        Me.isFamilyCheckBox.AutoSize = True
        Me.isFamilyCheckBox.Checked = True
        Me.isFamilyCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.isFamilyCheckBox.Location = New System.Drawing.Point(12, 19)
        Me.isFamilyCheckBox.Name = "isFamilyCheckBox"
        Me.isFamilyCheckBox.Size = New System.Drawing.Size(81, 17)
        Me.isFamilyCheckBox.TabIndex = 216
        Me.isFamilyCheckBox.Text = "is Individual"
        Me.isFamilyCheckBox.UseVisualStyleBackColor = True
        '
        'PPNoRadioButton
        '
        Me.PPNoRadioButton.AutoSize = True
        Me.PPNoRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.CustomerBindingSource, "isPPNo", True))
        Me.PPNoRadioButton.Location = New System.Drawing.Point(12, 160)
        Me.PPNoRadioButton.Name = "PPNoRadioButton"
        Me.PPNoRadioButton.Size = New System.Drawing.Size(56, 17)
        Me.PPNoRadioButton.TabIndex = 215
        Me.PPNoRadioButton.Text = "PP No"
        Me.PPNoRadioButton.UseVisualStyleBackColor = True
        '
        'IDNoRadioButton
        '
        Me.IDNoRadioButton.AutoSize = True
        Me.IDNoRadioButton.Checked = True
        Me.IDNoRadioButton.DataBindings.Add(New System.Windows.Forms.Binding("Checked", Me.CustomerBindingSource, "isIDNo", True))
        Me.IDNoRadioButton.Location = New System.Drawing.Point(11, 134)
        Me.IDNoRadioButton.Name = "IDNoRadioButton"
        Me.IDNoRadioButton.Size = New System.Drawing.Size(53, 17)
        Me.IDNoRadioButton.TabIndex = 214
        Me.IDNoRadioButton.TabStop = True
        Me.IDNoRadioButton.Text = "ID No"
        Me.IDNoRadioButton.UseVisualStyleBackColor = True
        '
        'DateOfBirthDateTimePicker
        '
        Me.DateOfBirthDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.CustomerBindingSource, "DateOfBirth", True))
        Me.DateOfBirthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOfBirthDateTimePicker.Location = New System.Drawing.Point(102, 183)
        Me.DateOfBirthDateTimePicker.Name = "DateOfBirthDateTimePicker"
        Me.DateOfBirthDateTimePicker.Size = New System.Drawing.Size(305, 20)
        Me.DateOfBirthDateTimePicker.TabIndex = 6
        '
        'SpecialConditionTextBox
        '
        Me.SpecialConditionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "SpecialCondition", True))
        Me.SpecialConditionTextBox.Location = New System.Drawing.Point(103, 293)
        Me.SpecialConditionTextBox.Multiline = True
        Me.SpecialConditionTextBox.Name = "SpecialConditionTextBox"
        Me.SpecialConditionTextBox.Size = New System.Drawing.Size(304, 45)
        Me.SpecialConditionTextBox.TabIndex = 9
        '
        'SpecialConditionLabel
        '
        Me.SpecialConditionLabel.AutoSize = True
        Me.SpecialConditionLabel.Location = New System.Drawing.Point(8, 296)
        Me.SpecialConditionLabel.Name = "SpecialConditionLabel"
        Me.SpecialConditionLabel.Size = New System.Drawing.Size(92, 13)
        Me.SpecialConditionLabel.TabIndex = 213
        Me.SpecialConditionLabel.Text = "Special Condition:"
        '
        'MaritalDescTextBox
        '
        Me.MaritalDescTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "MaritalDesc", True))
        Me.MaritalDescTextBox.Location = New System.Drawing.Point(103, 242)
        Me.MaritalDescTextBox.Multiline = True
        Me.MaritalDescTextBox.Name = "MaritalDescTextBox"
        Me.MaritalDescTextBox.Size = New System.Drawing.Size(304, 45)
        Me.MaritalDescTextBox.TabIndex = 8
        '
        'DateOfBirthLabel
        '
        Me.DateOfBirthLabel.AutoSize = True
        Me.DateOfBirthLabel.Location = New System.Drawing.Point(8, 188)
        Me.DateOfBirthLabel.Name = "DateOfBirthLabel"
        Me.DateOfBirthLabel.Size = New System.Drawing.Size(71, 13)
        Me.DateOfBirthLabel.TabIndex = 9
        Me.DateOfBirthLabel.Text = "Date Of Birth:"
        '
        'MaritalDescLabel
        '
        Me.MaritalDescLabel.AutoSize = True
        Me.MaritalDescLabel.Location = New System.Drawing.Point(8, 245)
        Me.MaritalDescLabel.Name = "MaritalDescLabel"
        Me.MaritalDescLabel.Size = New System.Drawing.Size(63, 13)
        Me.MaritalDescLabel.TabIndex = 211
        Me.MaritalDescLabel.Text = "Description:"
        '
        'MaritalStatusIDComboBox
        '
        Me.MaritalStatusIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CustomerBindingSource, "MaritalStatusID", True))
        Me.MaritalStatusIDComboBox.DataSource = Me.MaritalStatusBindingSource
        Me.MaritalStatusIDComboBox.DisplayMember = "MaritalStatus"
        Me.MaritalStatusIDComboBox.FormattingEnabled = True
        Me.MaritalStatusIDComboBox.Location = New System.Drawing.Point(103, 215)
        Me.MaritalStatusIDComboBox.Name = "MaritalStatusIDComboBox"
        Me.MaritalStatusIDComboBox.Size = New System.Drawing.Size(304, 21)
        Me.MaritalStatusIDComboBox.TabIndex = 7
        Me.MaritalStatusIDComboBox.ValueMember = "ID"
        '
        'MaritalStatusBindingSource
        '
        Me.MaritalStatusBindingSource.DataMember = "MaritalStatus"
        Me.MaritalStatusBindingSource.DataSource = Me.MyDataSet
        '
        'MaritalStatusIDLabel
        '
        Me.MaritalStatusIDLabel.AutoSize = True
        Me.MaritalStatusIDLabel.Location = New System.Drawing.Point(8, 218)
        Me.MaritalStatusIDLabel.Name = "MaritalStatusIDLabel"
        Me.MaritalStatusIDLabel.Size = New System.Drawing.Size(74, 13)
        Me.MaritalStatusIDLabel.TabIndex = 209
        Me.MaritalStatusIDLabel.Text = "Marital Status:"
        '
        'PPNoTextBox
        '
        Me.PPNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "PPNo", True))
        Me.PPNoTextBox.Location = New System.Drawing.Point(103, 157)
        Me.PPNoTextBox.Name = "PPNoTextBox"
        Me.PPNoTextBox.Size = New System.Drawing.Size(304, 20)
        Me.PPNoTextBox.TabIndex = 5
        '
        'TitleIDLabel
        '
        Me.TitleIDLabel.AutoSize = True
        Me.TitleIDLabel.Location = New System.Drawing.Point(8, 57)
        Me.TitleIDLabel.Name = "TitleIDLabel"
        Me.TitleIDLabel.Size = New System.Drawing.Size(33, 13)
        Me.TitleIDLabel.TabIndex = 136
        Me.TitleIDLabel.Text = "Title :"
        '
        'IDNoTextBox
        '
        Me.IDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "IDNo", True))
        Me.IDNoTextBox.Location = New System.Drawing.Point(102, 131)
        Me.IDNoTextBox.Name = "IDNoTextBox"
        Me.IDNoTextBox.Size = New System.Drawing.Size(305, 20)
        Me.IDNoTextBox.TabIndex = 4
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(270, 53)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(137, 20)
        Me.SurnameTextBox.TabIndex = 1
        '
        'MiddleNameTextBox
        '
        Me.MiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "MiddleName", True))
        Me.MiddleNameTextBox.Location = New System.Drawing.Point(102, 105)
        Me.MiddleNameTextBox.Name = "MiddleNameTextBox"
        Me.MiddleNameTextBox.Size = New System.Drawing.Size(305, 20)
        Me.MiddleNameTextBox.TabIndex = 3
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(102, 79)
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
        Me.TitleIDComboBox.Location = New System.Drawing.Point(102, 54)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(101, 21)
        Me.TitleIDComboBox.TabIndex = 0
        '
        'SurnameLabel
        '
        Me.SurnameLabel.AutoSize = True
        Me.SurnameLabel.Location = New System.Drawing.Point(209, 57)
        Me.SurnameLabel.Name = "SurnameLabel"
        Me.SurnameLabel.Size = New System.Drawing.Size(55, 13)
        Me.SurnameLabel.TabIndex = 137
        Me.SurnameLabel.Text = "Surname :"
        '
        'FirstNameLabel
        '
        Me.FirstNameLabel.AutoSize = True
        Me.FirstNameLabel.Location = New System.Drawing.Point(8, 82)
        Me.FirstNameLabel.Name = "FirstNameLabel"
        Me.FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        Me.FirstNameLabel.TabIndex = 138
        Me.FirstNameLabel.Text = "First Name:"
        '
        'MiddleNameLabel
        '
        Me.MiddleNameLabel.AutoSize = True
        Me.MiddleNameLabel.Location = New System.Drawing.Point(8, 108)
        Me.MiddleNameLabel.Name = "MiddleNameLabel"
        Me.MiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        Me.MiddleNameLabel.TabIndex = 139
        Me.MiddleNameLabel.Text = "Middle Name:"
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
        Me.ActGroupBox.Location = New System.Drawing.Point(6, 545)
        Me.ActGroupBox.Name = "ActGroupBox"
        Me.ActGroupBox.Size = New System.Drawing.Size(415, 74)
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
        Me.ExchangeRateLabel.TabIndex = 136
        Me.ExchangeRateLabel.Text = "Exchange Rate:"
        '
        'ExchangeRateTextBox
        '
        Me.ExchangeRateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "ExchangeRate", True))
        Me.ExchangeRateTextBox.Location = New System.Drawing.Point(307, 44)
        Me.ExchangeRateTextBox.Name = "ExchangeRateTextBox"
        Me.ExchangeRateTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ExchangeRateTextBox.TabIndex = 2
        Me.ExchangeRateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ARIDComboBox
        '
        Me.ARIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ARIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ARIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CustomerBindingSource, "ARID", True))
        Me.ARIDComboBox.FormattingEnabled = True
        Me.ARIDComboBox.Location = New System.Drawing.Point(49, 18)
        Me.ARIDComboBox.Name = "ARIDComboBox"
        Me.ARIDComboBox.Size = New System.Drawing.Size(158, 21)
        Me.ARIDComboBox.TabIndex = 0
        '
        'AROpeningBalLabel
        '
        Me.AROpeningBalLabel.AutoSize = True
        Me.AROpeningBalLabel.Location = New System.Drawing.Point(208, 21)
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
        Me.AROpeningBalTextBox.Location = New System.Drawing.Point(307, 18)
        Me.AROpeningBalTextBox.Name = "AROpeningBalTextBox"
        Me.AROpeningBalTextBox.Size = New System.Drawing.Size(100, 20)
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
        Me.GroupBox6.Location = New System.Drawing.Point(6, 363)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(415, 177)
        Me.GroupBox6.TabIndex = 1
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Address"
        '
        'POBoxLabel
        '
        Me.POBoxLabel.AutoSize = True
        Me.POBoxLabel.Location = New System.Drawing.Point(8, 97)
        Me.POBoxLabel.Name = "POBoxLabel"
        Me.POBoxLabel.Size = New System.Drawing.Size(46, 13)
        Me.POBoxLabel.TabIndex = 142
        Me.POBoxLabel.Text = "PO Box:"
        '
        'WebsiteTextBox
        '
        Me.WebsiteTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Website", True))
        Me.WebsiteTextBox.Location = New System.Drawing.Point(103, 68)
        Me.WebsiteTextBox.Name = "WebsiteTextBox"
        Me.WebsiteTextBox.Size = New System.Drawing.Size(304, 20)
        Me.WebsiteTextBox.TabIndex = 3
        '
        'WebsiteLabel
        '
        Me.WebsiteLabel.AutoSize = True
        Me.WebsiteLabel.Location = New System.Drawing.Point(8, 71)
        Me.WebsiteLabel.Name = "WebsiteLabel"
        Me.WebsiteLabel.Size = New System.Drawing.Size(52, 13)
        Me.WebsiteLabel.TabIndex = 150
        Me.WebsiteLabel.Text = "Website :"
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(103, 42)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(304, 20)
        Me.EmailTextBox.TabIndex = 2
        '
        'EmailLabel
        '
        Me.EmailLabel.AutoSize = True
        Me.EmailLabel.Location = New System.Drawing.Point(8, 45)
        Me.EmailLabel.Name = "EmailLabel"
        Me.EmailLabel.Size = New System.Drawing.Size(38, 13)
        Me.EmailLabel.TabIndex = 149
        Me.EmailLabel.Text = "Email :"
        '
        'FaxTextBox
        '
        Me.FaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Fax", True))
        Me.FaxTextBox.Location = New System.Drawing.Point(279, 16)
        Me.FaxTextBox.Name = "FaxTextBox"
        Me.FaxTextBox.Size = New System.Drawing.Size(128, 20)
        Me.FaxTextBox.TabIndex = 1
        '
        'FaxLabel
        '
        Me.FaxLabel.AutoSize = True
        Me.FaxLabel.Location = New System.Drawing.Point(243, 19)
        Me.FaxLabel.Name = "FaxLabel"
        Me.FaxLabel.Size = New System.Drawing.Size(30, 13)
        Me.FaxLabel.TabIndex = 148
        Me.FaxLabel.Text = "Fax :"
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(103, 16)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(134, 20)
        Me.TelTextBox.TabIndex = 0
        '
        'TelLabel
        '
        Me.TelLabel.AutoSize = True
        Me.TelLabel.Location = New System.Drawing.Point(8, 19)
        Me.TelLabel.Name = "TelLabel"
        Me.TelLabel.Size = New System.Drawing.Size(64, 13)
        Me.TelLabel.TabIndex = 147
        Me.TelLabel.Text = "Telephone :"
        '
        'TownTextBox
        '
        Me.TownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Town", True))
        Me.TownTextBox.Location = New System.Drawing.Point(103, 146)
        Me.TownTextBox.Name = "TownTextBox"
        Me.TownTextBox.Size = New System.Drawing.Size(304, 20)
        Me.TownTextBox.TabIndex = 8
        '
        'TownLabel
        '
        Me.TownLabel.AutoSize = True
        Me.TownLabel.Location = New System.Drawing.Point(9, 149)
        Me.TownLabel.Name = "TownLabel"
        Me.TownLabel.Size = New System.Drawing.Size(40, 13)
        Me.TownLabel.TabIndex = 146
        Me.TownLabel.Text = "Town :"
        '
        'RoadTextBox
        '
        Me.RoadTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Road", True))
        Me.RoadTextBox.Location = New System.Drawing.Point(279, 120)
        Me.RoadTextBox.Name = "RoadTextBox"
        Me.RoadTextBox.Size = New System.Drawing.Size(128, 20)
        Me.RoadTextBox.TabIndex = 7
        '
        'RoadLabel
        '
        Me.RoadLabel.AutoSize = True
        Me.RoadLabel.Location = New System.Drawing.Point(238, 124)
        Me.RoadLabel.Name = "RoadLabel"
        Me.RoadLabel.Size = New System.Drawing.Size(39, 13)
        Me.RoadLabel.TabIndex = 145
        Me.RoadLabel.Text = "Road :"
        '
        'EstateTextBox
        '
        Me.EstateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Estate", True))
        Me.EstateTextBox.Location = New System.Drawing.Point(102, 120)
        Me.EstateTextBox.Name = "EstateTextBox"
        Me.EstateTextBox.Size = New System.Drawing.Size(135, 20)
        Me.EstateTextBox.TabIndex = 6
        '
        'EstateLabel
        '
        Me.EstateLabel.AutoSize = True
        Me.EstateLabel.Location = New System.Drawing.Point(8, 120)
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
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(128, 20)
        Me.PostalCodeTextBox.TabIndex = 5
        '
        'PostalCodeLabel
        '
        Me.PostalCodeLabel.AutoSize = True
        Me.PostalCodeLabel.Location = New System.Drawing.Point(238, 97)
        Me.PostalCodeLabel.Name = "PostalCodeLabel"
        Me.PostalCodeLabel.Size = New System.Drawing.Size(35, 13)
        Me.PostalCodeLabel.TabIndex = 143
        Me.PostalCodeLabel.Text = "Code:"
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(103, 94)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(134, 20)
        Me.POBoxTextBox.TabIndex = 4
        '
        'CompanyNameLabel
        '
        Me.CompanyNameLabel.AutoSize = True
        Me.CompanyNameLabel.Location = New System.Drawing.Point(158, 246)
        Me.CompanyNameLabel.Name = "CompanyNameLabel"
        Me.CompanyNameLabel.Size = New System.Drawing.Size(85, 13)
        Me.CompanyNameLabel.TabIndex = 140
        Me.CompanyNameLabel.Text = "Company Name:"
        Me.CompanyNameLabel.Visible = False
        '
        'CompanyNameTextBox
        '
        Me.CompanyNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "CompanyName", True))
        Me.CompanyNameTextBox.Location = New System.Drawing.Point(252, 243)
        Me.CompanyNameTextBox.Name = "CompanyNameTextBox"
        Me.CompanyNameTextBox.Size = New System.Drawing.Size(19, 20)
        Me.CompanyNameTextBox.TabIndex = 4
        Me.CompanyNameTextBox.Visible = False
        '
        'MembershipDetailsTab
        '
        Me.MembershipDetailsTab.Controls.Add(Me.MembershipGroupBox)
        Me.MembershipDetailsTab.Location = New System.Drawing.Point(4, 22)
        Me.MembershipDetailsTab.Name = "MembershipDetailsTab"
        Me.MembershipDetailsTab.Padding = New System.Windows.Forms.Padding(3)
        Me.MembershipDetailsTab.Size = New System.Drawing.Size(1262, 631)
        Me.MembershipDetailsTab.TabIndex = 2
        Me.MembershipDetailsTab.Text = "Membership Details"
        Me.MembershipDetailsTab.UseVisualStyleBackColor = True
        '
        'MembershipGroupBox
        '
        Me.MembershipGroupBox.Controls.Add(Me.EmployerAddressTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.EmployerAddressLabel)
        Me.MembershipGroupBox.Controls.Add(Me.ConvertedCheckBox)
        Me.MembershipGroupBox.Controls.Add(Me.BaptistCheckBox)
        Me.MembershipGroupBox.Controls.Add(Me.HobbiesTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.HobbiesLabel)
        Me.MembershipGroupBox.Controls.Add(Me.InterestsTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.InterestsLabel)
        Me.MembershipGroupBox.Controls.Add(Me.GiftsTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.GiftsLabel)
        Me.MembershipGroupBox.Controls.Add(Me.LocalChurchParticipationTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.ParticipationLabel)
        Me.MembershipGroupBox.Controls.Add(Me.LocalChurchTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.LocalChurchLabel)
        Me.MembershipGroupBox.Controls.Add(Me.PlaceOfBaptismTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.DateOfConversionDateTimePicker)
        Me.MembershipGroupBox.Controls.Add(Me.DateOfBaptismDateTimePicker)
        Me.MembershipGroupBox.Controls.Add(Me.ConversionTestmonyLabel)
        Me.MembershipGroupBox.Controls.Add(Me.PlaceOfBaptismLabel)
        Me.MembershipGroupBox.Controls.Add(Me.ConversionTestmonyTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.MemberTypeIDComboBox)
        Me.MembershipGroupBox.Controls.Add(Me.MinistryofInterestTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.PreviousChurchTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.DateJoinedDateTimePicker)
        Me.MembershipGroupBox.Controls.Add(Me.EmployerTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.OccupationTextBox)
        Me.MembershipGroupBox.Controls.Add(Me.DateOfConversionLabel)
        Me.MembershipGroupBox.Controls.Add(Me.DateOfBaptismLabel)
        Me.MembershipGroupBox.Controls.Add(Me.MemberTypeLabel)
        Me.MembershipGroupBox.Controls.Add(Me.MinistryOfInterestLabel)
        Me.MembershipGroupBox.Controls.Add(Me.PreviousChurchLabel)
        Me.MembershipGroupBox.Controls.Add(Me.DateJoinedLabel)
        Me.MembershipGroupBox.Controls.Add(Me.EmployerLabel)
        Me.MembershipGroupBox.Controls.Add(Me.OccupationLabel)
        Me.MembershipGroupBox.Location = New System.Drawing.Point(6, 9)
        Me.MembershipGroupBox.Name = "MembershipGroupBox"
        Me.MembershipGroupBox.Size = New System.Drawing.Size(443, 546)
        Me.MembershipGroupBox.TabIndex = 0
        Me.MembershipGroupBox.TabStop = False
        '
        'EmployerAddressTextBox
        '
        Me.EmployerAddressTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "EmployerAddress", True))
        Me.EmployerAddressTextBox.Location = New System.Drawing.Point(145, 71)
        Me.EmployerAddressTextBox.Multiline = True
        Me.EmployerAddressTextBox.Name = "EmployerAddressTextBox"
        Me.EmployerAddressTextBox.Size = New System.Drawing.Size(278, 45)
        Me.EmployerAddressTextBox.TabIndex = 2
        '
        'EmployerAddressLabel
        '
        Me.EmployerAddressLabel.AutoSize = True
        Me.EmployerAddressLabel.Location = New System.Drawing.Point(4, 75)
        Me.EmployerAddressLabel.Name = "EmployerAddressLabel"
        Me.EmployerAddressLabel.Size = New System.Drawing.Size(48, 13)
        Me.EmployerAddressLabel.TabIndex = 41
        Me.EmployerAddressLabel.Text = "Address:"
        '
        'ConvertedCheckBox
        '
        Me.ConvertedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.CustomerBindingSource, "Converted", True))
        Me.ConvertedCheckBox.Location = New System.Drawing.Point(130, 285)
        Me.ConvertedCheckBox.Name = "ConvertedCheckBox"
        Me.ConvertedCheckBox.Size = New System.Drawing.Size(14, 15)
        Me.ConvertedCheckBox.TabIndex = 10
        Me.ConvertedCheckBox.UseVisualStyleBackColor = True
        '
        'BaptistCheckBox
        '
        Me.BaptistCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.CustomerBindingSource, "Baptist", True))
        Me.BaptistCheckBox.Location = New System.Drawing.Point(130, 233)
        Me.BaptistCheckBox.Name = "BaptistCheckBox"
        Me.BaptistCheckBox.Size = New System.Drawing.Size(14, 15)
        Me.BaptistCheckBox.TabIndex = 7
        Me.BaptistCheckBox.UseVisualStyleBackColor = True
        '
        'HobbiesTextBox
        '
        Me.HobbiesTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Hobby", True))
        Me.HobbiesTextBox.Location = New System.Drawing.Point(145, 513)
        Me.HobbiesTextBox.Name = "HobbiesTextBox"
        Me.HobbiesTextBox.Size = New System.Drawing.Size(278, 20)
        Me.HobbiesTextBox.TabIndex = 17
        '
        'HobbiesLabel
        '
        Me.HobbiesLabel.AutoSize = True
        Me.HobbiesLabel.Location = New System.Drawing.Point(4, 517)
        Me.HobbiesLabel.Name = "HobbiesLabel"
        Me.HobbiesLabel.Size = New System.Drawing.Size(49, 13)
        Me.HobbiesLabel.TabIndex = 37
        Me.HobbiesLabel.Text = "Hobbies:"
        '
        'InterestsTextBox
        '
        Me.InterestsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Interests", True))
        Me.InterestsTextBox.Location = New System.Drawing.Point(145, 487)
        Me.InterestsTextBox.Name = "InterestsTextBox"
        Me.InterestsTextBox.Size = New System.Drawing.Size(278, 20)
        Me.InterestsTextBox.TabIndex = 16
        '
        'InterestsLabel
        '
        Me.InterestsLabel.AutoSize = True
        Me.InterestsLabel.Location = New System.Drawing.Point(4, 491)
        Me.InterestsLabel.Name = "InterestsLabel"
        Me.InterestsLabel.Size = New System.Drawing.Size(50, 13)
        Me.InterestsLabel.TabIndex = 35
        Me.InterestsLabel.Text = "Interests:"
        '
        'GiftsTextBox
        '
        Me.GiftsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Gifts", True))
        Me.GiftsTextBox.Location = New System.Drawing.Point(145, 436)
        Me.GiftsTextBox.Multiline = True
        Me.GiftsTextBox.Name = "GiftsTextBox"
        Me.GiftsTextBox.Size = New System.Drawing.Size(278, 45)
        Me.GiftsTextBox.TabIndex = 15
        '
        'GiftsLabel
        '
        Me.GiftsLabel.AutoSize = True
        Me.GiftsLabel.Location = New System.Drawing.Point(4, 443)
        Me.GiftsLabel.Name = "GiftsLabel"
        Me.GiftsLabel.Size = New System.Drawing.Size(31, 13)
        Me.GiftsLabel.TabIndex = 33
        Me.GiftsLabel.Text = "Gifts:"
        '
        'LocalChurchParticipationTextBox
        '
        Me.LocalChurchParticipationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "LocalChurchParticipation", True))
        Me.LocalChurchParticipationTextBox.Location = New System.Drawing.Point(145, 385)
        Me.LocalChurchParticipationTextBox.Multiline = True
        Me.LocalChurchParticipationTextBox.Name = "LocalChurchParticipationTextBox"
        Me.LocalChurchParticipationTextBox.Size = New System.Drawing.Size(278, 45)
        Me.LocalChurchParticipationTextBox.TabIndex = 14
        '
        'ParticipationLabel
        '
        Me.ParticipationLabel.AutoSize = True
        Me.ParticipationLabel.Location = New System.Drawing.Point(4, 389)
        Me.ParticipationLabel.Name = "ParticipationLabel"
        Me.ParticipationLabel.Size = New System.Drawing.Size(140, 13)
        Me.ParticipationLabel.TabIndex = 31
        Me.ParticipationLabel.Text = "Participation (Local Church):"
        '
        'LocalChurchTextBox
        '
        Me.LocalChurchTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "LocalChurch", True))
        Me.LocalChurchTextBox.Location = New System.Drawing.Point(145, 359)
        Me.LocalChurchTextBox.Name = "LocalChurchTextBox"
        Me.LocalChurchTextBox.Size = New System.Drawing.Size(278, 20)
        Me.LocalChurchTextBox.TabIndex = 13
        '
        'LocalChurchLabel
        '
        Me.LocalChurchLabel.AutoSize = True
        Me.LocalChurchLabel.Location = New System.Drawing.Point(4, 363)
        Me.LocalChurchLabel.Name = "LocalChurchLabel"
        Me.LocalChurchLabel.Size = New System.Drawing.Size(135, 13)
        Me.LocalChurchLabel.TabIndex = 29
        Me.LocalChurchLabel.Text = "Local Church (Up-Country):"
        '
        'PlaceOfBaptismTextBox
        '
        Me.PlaceOfBaptismTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "BaptismPlace", True))
        Me.PlaceOfBaptismTextBox.Location = New System.Drawing.Point(145, 256)
        Me.PlaceOfBaptismTextBox.Name = "PlaceOfBaptismTextBox"
        Me.PlaceOfBaptismTextBox.Size = New System.Drawing.Size(278, 20)
        Me.PlaceOfBaptismTextBox.TabIndex = 9
        '
        'DateOfConversionDateTimePicker
        '
        Me.DateOfConversionDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.CustomerBindingSource, "ConversionDate", True))
        Me.DateOfConversionDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOfConversionDateTimePicker.Location = New System.Drawing.Point(145, 282)
        Me.DateOfConversionDateTimePicker.Name = "DateOfConversionDateTimePicker"
        Me.DateOfConversionDateTimePicker.Size = New System.Drawing.Size(278, 20)
        Me.DateOfConversionDateTimePicker.TabIndex = 11
        '
        'DateOfBaptismDateTimePicker
        '
        Me.DateOfBaptismDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.CustomerBindingSource, "BaptismDate", True))
        Me.DateOfBaptismDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOfBaptismDateTimePicker.Location = New System.Drawing.Point(145, 230)
        Me.DateOfBaptismDateTimePicker.Name = "DateOfBaptismDateTimePicker"
        Me.DateOfBaptismDateTimePicker.Size = New System.Drawing.Size(278, 20)
        Me.DateOfBaptismDateTimePicker.TabIndex = 8
        '
        'ConversionTestmonyLabel
        '
        Me.ConversionTestmonyLabel.AutoSize = True
        Me.ConversionTestmonyLabel.Location = New System.Drawing.Point(4, 311)
        Me.ConversionTestmonyLabel.Name = "ConversionTestmonyLabel"
        Me.ConversionTestmonyLabel.Size = New System.Drawing.Size(112, 13)
        Me.ConversionTestmonyLabel.TabIndex = 25
        Me.ConversionTestmonyLabel.Text = "Conversion Testmony:"
        '
        'PlaceOfBaptismLabel
        '
        Me.PlaceOfBaptismLabel.AutoSize = True
        Me.PlaceOfBaptismLabel.Location = New System.Drawing.Point(4, 260)
        Me.PlaceOfBaptismLabel.Name = "PlaceOfBaptismLabel"
        Me.PlaceOfBaptismLabel.Size = New System.Drawing.Size(89, 13)
        Me.PlaceOfBaptismLabel.TabIndex = 24
        Me.PlaceOfBaptismLabel.Text = "Place of Baptism:"
        '
        'ConversionTestmonyTextBox
        '
        Me.ConversionTestmonyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "ConversionCircumstances", True))
        Me.ConversionTestmonyTextBox.Location = New System.Drawing.Point(145, 308)
        Me.ConversionTestmonyTextBox.MaxLength = 500
        Me.ConversionTestmonyTextBox.Multiline = True
        Me.ConversionTestmonyTextBox.Name = "ConversionTestmonyTextBox"
        Me.ConversionTestmonyTextBox.Size = New System.Drawing.Size(278, 45)
        Me.ConversionTestmonyTextBox.TabIndex = 12
        '
        'MemberTypeIDComboBox
        '
        Me.MemberTypeIDComboBox.BackColor = System.Drawing.SystemColors.Info
        Me.MemberTypeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.CustomerBindingSource, "MemberType", True))
        Me.MemberTypeIDComboBox.FormattingEnabled = True
        Me.MemberTypeIDComboBox.Location = New System.Drawing.Point(145, 203)
        Me.MemberTypeIDComboBox.Name = "MemberTypeIDComboBox"
        Me.MemberTypeIDComboBox.Size = New System.Drawing.Size(278, 21)
        Me.MemberTypeIDComboBox.TabIndex = 6
        '
        'MinistryofInterestTextBox
        '
        Me.MinistryofInterestTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "MinistryOfInterest", True))
        Me.MinistryofInterestTextBox.Location = New System.Drawing.Point(145, 177)
        Me.MinistryofInterestTextBox.Name = "MinistryofInterestTextBox"
        Me.MinistryofInterestTextBox.Size = New System.Drawing.Size(278, 20)
        Me.MinistryofInterestTextBox.TabIndex = 5
        '
        'PreviousChurchTextBox
        '
        Me.PreviousChurchTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "PreviousChurch", True))
        Me.PreviousChurchTextBox.Location = New System.Drawing.Point(145, 151)
        Me.PreviousChurchTextBox.Name = "PreviousChurchTextBox"
        Me.PreviousChurchTextBox.Size = New System.Drawing.Size(278, 20)
        Me.PreviousChurchTextBox.TabIndex = 4
        '
        'DateJoinedDateTimePicker
        '
        Me.DateJoinedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.CustomerBindingSource, "DateJoined", True))
        Me.DateJoinedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateJoinedDateTimePicker.Location = New System.Drawing.Point(145, 125)
        Me.DateJoinedDateTimePicker.Name = "DateJoinedDateTimePicker"
        Me.DateJoinedDateTimePicker.Size = New System.Drawing.Size(278, 20)
        Me.DateJoinedDateTimePicker.TabIndex = 3
        '
        'EmployerTextBox
        '
        Me.EmployerTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Employer", True))
        Me.EmployerTextBox.Location = New System.Drawing.Point(145, 45)
        Me.EmployerTextBox.Name = "EmployerTextBox"
        Me.EmployerTextBox.Size = New System.Drawing.Size(278, 20)
        Me.EmployerTextBox.TabIndex = 1
        '
        'OccupationTextBox
        '
        Me.OccupationTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "Occupation", True))
        Me.OccupationTextBox.Location = New System.Drawing.Point(145, 19)
        Me.OccupationTextBox.Name = "OccupationTextBox"
        Me.OccupationTextBox.Size = New System.Drawing.Size(278, 20)
        Me.OccupationTextBox.TabIndex = 0
        '
        'DateOfConversionLabel
        '
        Me.DateOfConversionLabel.AutoSize = True
        Me.DateOfConversionLabel.Location = New System.Drawing.Point(4, 284)
        Me.DateOfConversionLabel.Name = "DateOfConversionLabel"
        Me.DateOfConversionLabel.Size = New System.Drawing.Size(59, 13)
        Me.DateOfConversionLabel.TabIndex = 7
        Me.DateOfConversionLabel.Text = "Converted:"
        '
        'DateOfBaptismLabel
        '
        Me.DateOfBaptismLabel.AutoSize = True
        Me.DateOfBaptismLabel.Location = New System.Drawing.Point(4, 235)
        Me.DateOfBaptismLabel.Name = "DateOfBaptismLabel"
        Me.DateOfBaptismLabel.Size = New System.Drawing.Size(42, 13)
        Me.DateOfBaptismLabel.TabIndex = 6
        Me.DateOfBaptismLabel.Text = "Baptist:"
        '
        'MemberTypeLabel
        '
        Me.MemberTypeLabel.AutoSize = True
        Me.MemberTypeLabel.Location = New System.Drawing.Point(4, 206)
        Me.MemberTypeLabel.Name = "MemberTypeLabel"
        Me.MemberTypeLabel.Size = New System.Drawing.Size(75, 13)
        Me.MemberTypeLabel.TabIndex = 5
        Me.MemberTypeLabel.Text = "Member Type:"
        '
        'MinistryOfInterestLabel
        '
        Me.MinistryOfInterestLabel.AutoSize = True
        Me.MinistryOfInterestLabel.Location = New System.Drawing.Point(4, 180)
        Me.MinistryOfInterestLabel.Name = "MinistryOfInterestLabel"
        Me.MinistryOfInterestLabel.Size = New System.Drawing.Size(95, 13)
        Me.MinistryOfInterestLabel.TabIndex = 4
        Me.MinistryOfInterestLabel.Text = "Ministry of Interest:"
        '
        'PreviousChurchLabel
        '
        Me.PreviousChurchLabel.AutoSize = True
        Me.PreviousChurchLabel.Location = New System.Drawing.Point(4, 154)
        Me.PreviousChurchLabel.Name = "PreviousChurchLabel"
        Me.PreviousChurchLabel.Size = New System.Drawing.Size(88, 13)
        Me.PreviousChurchLabel.TabIndex = 3
        Me.PreviousChurchLabel.Text = "Previous Church:"
        '
        'DateJoinedLabel
        '
        Me.DateJoinedLabel.AutoSize = True
        Me.DateJoinedLabel.Location = New System.Drawing.Point(4, 131)
        Me.DateJoinedLabel.Name = "DateJoinedLabel"
        Me.DateJoinedLabel.Size = New System.Drawing.Size(67, 13)
        Me.DateJoinedLabel.TabIndex = 2
        Me.DateJoinedLabel.Text = "Date Joined:"
        '
        'EmployerLabel
        '
        Me.EmployerLabel.AutoSize = True
        Me.EmployerLabel.Location = New System.Drawing.Point(4, 48)
        Me.EmployerLabel.Name = "EmployerLabel"
        Me.EmployerLabel.Size = New System.Drawing.Size(53, 13)
        Me.EmployerLabel.TabIndex = 1
        Me.EmployerLabel.Text = "Employer:"
        '
        'OccupationLabel
        '
        Me.OccupationLabel.AutoSize = True
        Me.OccupationLabel.Location = New System.Drawing.Point(4, 22)
        Me.OccupationLabel.Name = "OccupationLabel"
        Me.OccupationLabel.Size = New System.Drawing.Size(65, 13)
        Me.OccupationLabel.TabIndex = 0
        Me.OccupationLabel.Text = "Occupation:"
        '
        'OtherFamilyMembersTab
        '
        Me.OtherFamilyMembersTab.Controls.Add(Me.OtherFamilyMembersDataGridView)
        Me.OtherFamilyMembersTab.Location = New System.Drawing.Point(4, 22)
        Me.OtherFamilyMembersTab.Name = "OtherFamilyMembersTab"
        Me.OtherFamilyMembersTab.Padding = New System.Windows.Forms.Padding(3)
        Me.OtherFamilyMembersTab.Size = New System.Drawing.Size(1262, 631)
        Me.OtherFamilyMembersTab.TabIndex = 4
        Me.OtherFamilyMembersTab.Text = "Other Family Members"
        Me.OtherFamilyMembersTab.UseVisualStyleBackColor = True
        '
        'OtherFamilyMembersDataGridView
        '
        Me.OtherFamilyMembersDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OtherFamilyMembersDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.OtherFamilyMembersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.OtherFamilyMembersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvID, Me.dgvMemberID, Me.dgvOtherMemberID, Me.dgvMemberName, Me.dgvRelationship, Me.dgvLastUpdated})
        Me.OtherFamilyMembersDataGridView.DataSource = Me.OtherFamilyMembersBindingSource
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.OtherFamilyMembersDataGridView.DefaultCellStyle = DataGridViewCellStyle6
        Me.OtherFamilyMembersDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OtherFamilyMembersDataGridView.Location = New System.Drawing.Point(3, 3)
        Me.OtherFamilyMembersDataGridView.Name = "OtherFamilyMembersDataGridView"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OtherFamilyMembersDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.OtherFamilyMembersDataGridView.RowHeadersVisible = False
        Me.OtherFamilyMembersDataGridView.Size = New System.Drawing.Size(1256, 625)
        Me.OtherFamilyMembersDataGridView.TabIndex = 0
        '
        'dgvID
        '
        Me.dgvID.DataPropertyName = "ID"
        Me.dgvID.HeaderText = "ID"
        Me.dgvID.Name = "dgvID"
        Me.dgvID.ReadOnly = True
        Me.dgvID.Visible = False
        '
        'dgvMemberID
        '
        Me.dgvMemberID.DataPropertyName = "MemberID"
        Me.dgvMemberID.HeaderText = "MemberID"
        Me.dgvMemberID.Name = "dgvMemberID"
        Me.dgvMemberID.ReadOnly = True
        Me.dgvMemberID.Visible = False
        '
        'dgvOtherMemberID
        '
        Me.dgvOtherMemberID.DataPropertyName = "OtherMemberID"
        Me.dgvOtherMemberID.DataSource = Me.OtherMemberBindingSource
        Me.dgvOtherMemberID.DisplayMember = "CustomerDetails"
        Me.dgvOtherMemberID.HeaderText = "Member"
        Me.dgvOtherMemberID.Name = "dgvOtherMemberID"
        Me.dgvOtherMemberID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvOtherMemberID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvOtherMemberID.ValueMember = "CustomerID"
        Me.dgvOtherMemberID.Width = 400
        '
        'OtherMemberBindingSource
        '
        Me.OtherMemberBindingSource.DataMember = "Customer"
        Me.OtherMemberBindingSource.DataSource = Me.MyDataSet
        '
        'dgvMemberName
        '
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        Me.dgvMemberName.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvMemberName.HeaderText = "Member Name"
        Me.dgvMemberName.Name = "dgvMemberName"
        Me.dgvMemberName.ReadOnly = True
        Me.dgvMemberName.Width = 220
        '
        'dgvRelationship
        '
        Me.dgvRelationship.DataPropertyName = "Relationship"
        Me.dgvRelationship.HeaderText = "Relationship"
        Me.dgvRelationship.Name = "dgvRelationship"
        Me.dgvRelationship.Width = 200
        '
        'dgvLastUpdated
        '
        Me.dgvLastUpdated.DataPropertyName = "LastUpdated"
        Me.dgvLastUpdated.HeaderText = "LastUpdated"
        Me.dgvLastUpdated.Name = "dgvLastUpdated"
        Me.dgvLastUpdated.ReadOnly = True
        Me.dgvLastUpdated.Visible = False
        '
        'OtherFamilyMembersBindingSource
        '
        Me.OtherFamilyMembersBindingSource.DataMember = "OtherFamilyMembers"
        Me.OtherFamilyMembersBindingSource.DataSource = Me.MyDataSet
        '
        'DocumentManagementTab
        '
        Me.DocumentManagementTab.Controls.Add(Me.ExportToPDFButton)
        Me.DocumentManagementTab.Controls.Add(Me.LastTextBox)
        Me.DocumentManagementTab.Controls.Add(Me.FirstTextBox)
        Me.DocumentManagementTab.Controls.Add(Me.wTotalTextBox)
        Me.DocumentManagementTab.Controls.Add(Me.Label18)
        Me.DocumentManagementTab.Controls.Add(Me.Label19)
        Me.DocumentManagementTab.Controls.Add(Me.WorkSheetsComboBox)
        Me.DocumentManagementTab.Controls.Add(Me.Label20)
        Me.DocumentManagementTab.Controls.Add(Me.Label21)
        Me.DocumentManagementTab.Controls.Add(Me.OpenFileButton)
        Me.DocumentManagementTab.Controls.Add(Me.FileNameTextBox)
        Me.DocumentManagementTab.Controls.Add(Me.exportBtn)
        Me.DocumentManagementTab.Controls.Add(Me.ImportsDataGridView)
        Me.DocumentManagementTab.Controls.Add(Me.PhotosGroupBox)
        Me.DocumentManagementTab.Location = New System.Drawing.Point(4, 22)
        Me.DocumentManagementTab.Name = "DocumentManagementTab"
        Me.DocumentManagementTab.Padding = New System.Windows.Forms.Padding(3)
        Me.DocumentManagementTab.Size = New System.Drawing.Size(1245, 631)
        Me.DocumentManagementTab.TabIndex = 0
        Me.DocumentManagementTab.Text = "Document Management"
        Me.DocumentManagementTab.UseVisualStyleBackColor = True
        '
        'ExportToPDFButton
        '
        Me.ExportToPDFButton.BackColor = System.Drawing.Color.DarkOrange
        Me.ExportToPDFButton.Enabled = False
        Me.ExportToPDFButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ExportToPDFButton.Location = New System.Drawing.Point(372, 131)
        Me.ExportToPDFButton.Name = "ExportToPDFButton"
        Me.ExportToPDFButton.Size = New System.Drawing.Size(123, 23)
        Me.ExportToPDFButton.TabIndex = 286
        Me.ExportToPDFButton.Text = "ExportData"
        Me.ExportToPDFButton.UseVisualStyleBackColor = False
        '
        'LastTextBox
        '
        Me.LastTextBox.Location = New System.Drawing.Point(735, 62)
        Me.LastTextBox.Multiline = True
        Me.LastTextBox.Name = "LastTextBox"
        Me.LastTextBox.Size = New System.Drawing.Size(50, 21)
        Me.LastTextBox.TabIndex = 284
        Me.LastTextBox.Text = "F10"
        Me.LastTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FirstTextBox
        '
        Me.FirstTextBox.Enabled = False
        Me.FirstTextBox.Location = New System.Drawing.Point(660, 62)
        Me.FirstTextBox.Multiline = True
        Me.FirstTextBox.Name = "FirstTextBox"
        Me.FirstTextBox.ReadOnly = True
        Me.FirstTextBox.Size = New System.Drawing.Size(40, 21)
        Me.FirstTextBox.TabIndex = 285
        Me.FirstTextBox.Text = "A5"
        Me.FirstTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'wTotalTextBox
        '
        Me.wTotalTextBox.Enabled = False
        Me.wTotalTextBox.Location = New System.Drawing.Point(451, 61)
        Me.wTotalTextBox.Name = "wTotalTextBox"
        Me.wTotalTextBox.Size = New System.Drawing.Size(20, 20)
        Me.wTotalTextBox.TabIndex = 280
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(369, 64)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(67, 13)
        Me.Label18.TabIndex = 283
        Me.Label18.Text = "Worksheets:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(709, 65)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(23, 13)
        Me.Label19.TabIndex = 281
        Me.Label19.Text = "To:"
        '
        'WorkSheetsComboBox
        '
        Me.WorkSheetsComboBox.FormattingEnabled = True
        Me.WorkSheetsComboBox.Location = New System.Drawing.Point(477, 61)
        Me.WorkSheetsComboBox.Name = "WorkSheetsComboBox"
        Me.WorkSheetsComboBox.Size = New System.Drawing.Size(137, 21)
        Me.WorkSheetsComboBox.TabIndex = 279
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(621, 65)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(33, 13)
        Me.Label20.TabIndex = 282
        Me.Label20.Text = "From:"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(369, 22)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(75, 13)
        Me.Label21.TabIndex = 278
        Me.Label21.Text = "Read file from:"
        '
        'OpenFileButton
        '
        Me.OpenFileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.OpenFileButton.Location = New System.Drawing.Point(793, 17)
        Me.OpenFileButton.Name = "OpenFileButton"
        Me.OpenFileButton.Size = New System.Drawing.Size(43, 37)
        Me.OpenFileButton.TabIndex = 277
        Me.OpenFileButton.Text = "Load"
        Me.OpenFileButton.UseVisualStyleBackColor = True
        '
        'FileNameTextBox
        '
        Me.FileNameTextBox.Enabled = False
        Me.FileNameTextBox.Location = New System.Drawing.Point(451, 19)
        Me.FileNameTextBox.Multiline = True
        Me.FileNameTextBox.Name = "FileNameTextBox"
        Me.FileNameTextBox.Size = New System.Drawing.Size(334, 35)
        Me.FileNameTextBox.TabIndex = 276
        '
        'exportBtn
        '
        Me.exportBtn.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.exportBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.exportBtn.Location = New System.Drawing.Point(372, 102)
        Me.exportBtn.Name = "exportBtn"
        Me.exportBtn.Size = New System.Drawing.Size(123, 23)
        Me.exportBtn.TabIndex = 274
        Me.exportBtn.Text = "LoadExcelSheet"
        Me.exportBtn.UseVisualStyleBackColor = False
        '
        'ImportsDataGridView
        '
        Me.ImportsDataGridView.AllowUserToAddRows = False
        Me.ImportsDataGridView.AllowUserToDeleteRows = False
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ImportsDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.ImportsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ImportsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvCustomerID, Me.dgvTelPB, Me.dgvTelERP, Me.dgvCustomerName, Me.dgvDated, Me.dgvTransNo, Me.dgvDescription, Me.dgvDesc, Me.dgvAmount})
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ImportsDataGridView.DefaultCellStyle = DataGridViewCellStyle10
        Me.ImportsDataGridView.Location = New System.Drawing.Point(12, 191)
        Me.ImportsDataGridView.Name = "ImportsDataGridView"
        Me.ImportsDataGridView.ReadOnly = True
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ImportsDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.ImportsDataGridView.RowHeadersVisible = False
        Me.ImportsDataGridView.Size = New System.Drawing.Size(1244, 581)
        Me.ImportsDataGridView.TabIndex = 271
        '
        'dgvCustomerID
        '
        Me.dgvCustomerID.HeaderText = "CustomerID"
        Me.dgvCustomerID.Name = "dgvCustomerID"
        Me.dgvCustomerID.ReadOnly = True
        Me.dgvCustomerID.Visible = False
        Me.dgvCustomerID.Width = 40
        '
        'dgvTelPB
        '
        Me.dgvTelPB.HeaderText = "MobileNoPB"
        Me.dgvTelPB.Name = "dgvTelPB"
        Me.dgvTelPB.ReadOnly = True
        '
        'dgvTelERP
        '
        Me.dgvTelERP.HeaderText = "MobileNoERP"
        Me.dgvTelERP.Name = "dgvTelERP"
        Me.dgvTelERP.ReadOnly = True
        '
        'dgvCustomerName
        '
        Me.dgvCustomerName.HeaderText = "MemberName"
        Me.dgvCustomerName.Name = "dgvCustomerName"
        Me.dgvCustomerName.ReadOnly = True
        Me.dgvCustomerName.Width = 180
        '
        'dgvDated
        '
        Me.dgvDated.HeaderText = "Dated"
        Me.dgvDated.Name = "dgvDated"
        Me.dgvDated.ReadOnly = True
        Me.dgvDated.Width = 120
        '
        'dgvTransNo
        '
        Me.dgvTransNo.HeaderText = "TransNo"
        Me.dgvTransNo.Name = "dgvTransNo"
        Me.dgvTransNo.ReadOnly = True
        '
        'dgvDescription
        '
        Me.dgvDescription.HeaderText = "Description"
        Me.dgvDescription.Name = "dgvDescription"
        Me.dgvDescription.ReadOnly = True
        Me.dgvDescription.Width = 250
        '
        'dgvDesc
        '
        Me.dgvDesc.HeaderText = "Fund Items"
        Me.dgvDesc.Name = "dgvDesc"
        Me.dgvDesc.ReadOnly = True
        Me.dgvDesc.Width = 180
        '
        'dgvAmount
        '
        DataGridViewCellStyle9.Format = "n2"
        DataGridViewCellStyle9.NullValue = "0.00"
        Me.dgvAmount.DefaultCellStyle = DataGridViewCellStyle9
        Me.dgvAmount.HeaderText = "Amount"
        Me.dgvAmount.Name = "dgvAmount"
        Me.dgvAmount.ReadOnly = True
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
        Me.PhotosGroupBox.Location = New System.Drawing.Point(6, 9)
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
        Me.FilePictureBox.Location = New System.Drawing.Point(175, 19)
        Me.FilePictureBox.Name = "FilePictureBox"
        Me.FilePictureBox.Size = New System.Drawing.Size(162, 121)
        Me.FilePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.FilePictureBox.TabIndex = 282
        Me.FilePictureBox.TabStop = False
        '
        'DelFileButton
        '
        Me.DelFileButton.Location = New System.Drawing.Point(141, 147)
        Me.DelFileButton.Name = "DelFileButton"
        Me.DelFileButton.Size = New System.Drawing.Size(28, 23)
        Me.DelFileButton.TabIndex = 276
        Me.DelFileButton.Text = "D"
        Me.DelFileButton.UseVisualStyleBackColor = True
        '
        'PrintFileButton
        '
        Me.PrintFileButton.Location = New System.Drawing.Point(108, 146)
        Me.PrintFileButton.Name = "PrintFileButton"
        Me.PrintFileButton.Size = New System.Drawing.Size(28, 23)
        Me.PrintFileButton.TabIndex = 275
        Me.PrintFileButton.Text = "P"
        Me.PrintFileButton.UseVisualStyleBackColor = True
        '
        'EmailFileButton
        '
        Me.EmailFileButton.Location = New System.Drawing.Point(74, 146)
        Me.EmailFileButton.Name = "EmailFileButton"
        Me.EmailFileButton.Size = New System.Drawing.Size(28, 23)
        Me.EmailFileButton.TabIndex = 274
        Me.EmailFileButton.Text = "E"
        Me.EmailFileButton.UseVisualStyleBackColor = True
        '
        'RenameFileButton
        '
        Me.RenameFileButton.Location = New System.Drawing.Point(40, 146)
        Me.RenameFileButton.Name = "RenameFileButton"
        Me.RenameFileButton.Size = New System.Drawing.Size(28, 23)
        Me.RenameFileButton.TabIndex = 273
        Me.RenameFileButton.Text = "R"
        Me.RenameFileButton.UseVisualStyleBackColor = True
        '
        'AddFileButton
        '
        Me.AddFileButton.Location = New System.Drawing.Point(6, 146)
        Me.AddFileButton.Name = "AddFileButton"
        Me.AddFileButton.Size = New System.Drawing.Size(28, 23)
        Me.AddFileButton.TabIndex = 272
        Me.AddFileButton.Text = "A"
        Me.AddFileButton.UseVisualStyleBackColor = True
        '
        'EnlargeButton
        '
        Me.EnlargeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.EnlargeButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnlargeButton.Location = New System.Drawing.Point(312, 146)
        Me.EnlargeButton.Name = "EnlargeButton"
        Me.EnlargeButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeButton.TabIndex = 281
        Me.EnlargeButton.Text = "E"
        Me.EnlargeButton.UseVisualStyleBackColor = True
        '
        'BackPlayButton
        '
        Me.BackPlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackPlayButton.Location = New System.Drawing.Point(209, 146)
        Me.BackPlayButton.Name = "BackPlayButton"
        Me.BackPlayButton.Size = New System.Drawing.Size(34, 23)
        Me.BackPlayButton.TabIndex = 278
        Me.BackPlayButton.Text = "B"
        Me.BackPlayButton.UseVisualStyleBackColor = True
        '
        'StopButton
        '
        Me.StopButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.StopButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopButton.Location = New System.Drawing.Point(245, 146)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(25, 23)
        Me.StopButton.TabIndex = 279
        Me.StopButton.Text = "S"
        Me.StopButton.UseVisualStyleBackColor = True
        '
        'MoveButton
        '
        Me.MoveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MoveButton.Location = New System.Drawing.Point(175, 146)
        Me.MoveButton.Name = "MoveButton"
        Me.MoveButton.Size = New System.Drawing.Size(25, 23)
        Me.MoveButton.TabIndex = 277
        Me.MoveButton.Text = "M"
        Me.MoveButton.UseVisualStyleBackColor = True
        '
        'PlayButton
        '
        Me.PlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlayButton.Location = New System.Drawing.Point(270, 146)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(34, 23)
        Me.PlayButton.TabIndex = 280
        Me.PlayButton.Text = "P"
        Me.PlayButton.UseVisualStyleBackColor = True
        '
        'NotesTab
        '
        Me.NotesTab.Controls.Add(Me.SplitContainer2)
        Me.NotesTab.Location = New System.Drawing.Point(4, 22)
        Me.NotesTab.Name = "NotesTab"
        Me.NotesTab.Padding = New System.Windows.Forms.Padding(3)
        Me.NotesTab.Size = New System.Drawing.Size(1262, 631)
        Me.NotesTab.TabIndex = 3
        Me.NotesTab.Text = "Notes"
        Me.NotesTab.UseVisualStyleBackColor = True
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(3, 3)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.ProgressNotesRichTextBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.ExportButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.PrintButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(1256, 625)
        Me.SplitContainer2.SplitterDistance = 591
        Me.SplitContainer2.TabIndex = 1
        '
        'ProgressNotesRichTextBox
        '
        Me.ProgressNotesRichTextBox.AcceptsTab = True
        Me.ProgressNotesRichTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.ProgressNotesRichTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustomerBindingSource, "ProgressNotes", True))
        Me.ProgressNotesRichTextBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ProgressNotesRichTextBox.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProgressNotesRichTextBox.Location = New System.Drawing.Point(0, 0)
        Me.ProgressNotesRichTextBox.Name = "ProgressNotesRichTextBox"
        Me.ProgressNotesRichTextBox.Size = New System.Drawing.Size(1256, 591)
        Me.ProgressNotesRichTextBox.TabIndex = 0
        Me.ProgressNotesRichTextBox.Text = ""
        '
        'ExportButton
        '
        Me.ExportButton.Location = New System.Drawing.Point(94, 3)
        Me.ExportButton.Name = "ExportButton"
        Me.ExportButton.Size = New System.Drawing.Size(86, 23)
        Me.ExportButton.TabIndex = 6
        Me.ExportButton.Text = "Export..."
        Me.ExportButton.UseVisualStyleBackColor = True
        '
        'PrintButton
        '
        Me.PrintButton.Location = New System.Drawing.Point(3, 3)
        Me.PrintButton.Name = "PrintButton"
        Me.PrintButton.Size = New System.Drawing.Size(85, 23)
        Me.PrintButton.TabIndex = 7
        Me.PrintButton.Text = "Print"
        Me.PrintButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Size = New System.Drawing.Size(105, 657)
        Me.SplitContainer1.SplitterDistance = 569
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
        Me.CloneCheckBox.Location = New System.Drawing.Point(14, 79)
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
        Me.CustomerIDTextBox.TabIndex = 0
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
        'MaritalStatusTableAdapter
        '
        Me.MaritalStatusTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Me.AccountsTableAdapter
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
        Me.TableAdapterManager.CustomerTableAdapter = Me.CustomerTableAdapter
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
        Me.TableAdapterManager.MaritalStatusTableAdapter = Me.MaritalStatusTableAdapter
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
        Me.TableAdapterManager.TitleTableAdapter = Me.TitleTableAdapter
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
        'OtherFamilyMembersTableAdapter
        '
        Me.OtherFamilyMembersTableAdapter.ClearBeforeFill = True
        '
        'dgvContextMenu
        '
        Me.dgvContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteToolStripMenuItem})
        Me.dgvContextMenu.Name = "dgvContextMenu"
        Me.dgvContextMenu.Size = New System.Drawing.Size(108, 26)
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(107, 22)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'MemberDialog
        '
        Me.AcceptButton = Me.SaveButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1370, 661)
        Me.Controls.Add(Me.DialogCustomerDisplayControlPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(500, 400)
        Me.Name = "MemberDialog"
        Me.Text = " Member Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DialogCustomerDisplayControlPanel.Panel1.ResumeLayout(False)
        Me.DialogCustomerDisplayControlPanel.Panel2.ResumeLayout(False)
        CType(Me.DialogCustomerDisplayControlPanel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DialogCustomerDisplayControlPanel.ResumeLayout(False)
        Me.MyTabControl.ResumeLayout(False)
        Me.IdentificationTab.ResumeLayout(False)
        Me.IdentificationTab.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.MaritalStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ActGroupBox.ResumeLayout(False)
        Me.ActGroupBox.PerformLayout()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.MembershipDetailsTab.ResumeLayout(False)
        Me.MembershipGroupBox.ResumeLayout(False)
        Me.MembershipGroupBox.PerformLayout()
        Me.OtherFamilyMembersTab.ResumeLayout(False)
        CType(Me.OtherFamilyMembersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OtherMemberBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OtherFamilyMembersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DocumentManagementTab.ResumeLayout(False)
        Me.DocumentManagementTab.PerformLayout()
        CType(Me.ImportsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PhotosGroupBox.ResumeLayout(False)
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.NotesTab.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dgvContextMenu.ResumeLayout(False)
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
    Friend WithEvents CompanyNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SurnameLabel As System.Windows.Forms.Label
    Friend WithEvents FirstNameLabel As System.Windows.Forms.Label
    Friend WithEvents MiddleNameLabel As System.Windows.Forms.Label
    Friend WithEvents CompanyNameLabel As System.Windows.Forms.Label
    Friend WithEvents CustomerIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents PPNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ExchangeRateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents ExchangeRateLabel As System.Windows.Forms.Label
    Friend WithEvents MyTabControl As System.Windows.Forms.TabControl
    Friend WithEvents IdentificationTab As System.Windows.Forms.TabPage
    Friend WithEvents DocumentManagementTab As System.Windows.Forms.TabPage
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
    Friend WithEvents MembershipDetailsTab As System.Windows.Forms.TabPage
    Friend WithEvents MembershipGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents DateOfBirthLabel As System.Windows.Forms.Label
    Friend WithEvents DateOfConversionLabel As System.Windows.Forms.Label
    Friend WithEvents DateOfBaptismLabel As System.Windows.Forms.Label
    Friend WithEvents MemberTypeLabel As System.Windows.Forms.Label
    Friend WithEvents MinistryOfInterestLabel As System.Windows.Forms.Label
    Friend WithEvents PreviousChurchLabel As System.Windows.Forms.Label
    Friend WithEvents DateJoinedLabel As System.Windows.Forms.Label
    Friend WithEvents EmployerLabel As System.Windows.Forms.Label
    Friend WithEvents OccupationLabel As System.Windows.Forms.Label
    Friend WithEvents DateOfBirthDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents ConversionTestmonyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MemberTypeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MinistryofInterestTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PreviousChurchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateJoinedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EmployerTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OccupationTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NotesTab As System.Windows.Forms.TabPage
    Friend WithEvents ProgressNotesRichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents MaritalStatusIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MaritalStatusIDLabel As System.Windows.Forms.Label
    Friend WithEvents MaritalStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MaritalStatusTableAdapter As ChurchManagement.MainDataSetTableAdapters.MaritalStatusTableAdapter
    Friend WithEvents SpecialConditionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SpecialConditionLabel As System.Windows.Forms.Label
    Friend WithEvents MaritalDescTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MaritalDescLabel As System.Windows.Forms.Label
    Friend WithEvents ConversionTestmonyLabel As System.Windows.Forms.Label
    Friend WithEvents PlaceOfBaptismLabel As System.Windows.Forms.Label
    Friend WithEvents PlaceOfBaptismTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateOfConversionDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateOfBaptismDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents LocalChurchParticipationTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ParticipationLabel As System.Windows.Forms.Label
    Friend WithEvents LocalChurchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LocalChurchLabel As System.Windows.Forms.Label
    Friend WithEvents GiftsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GiftsLabel As System.Windows.Forms.Label
    Friend WithEvents HobbiesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents HobbiesLabel As System.Windows.Forms.Label
    Friend WithEvents InterestsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents InterestsLabel As System.Windows.Forms.Label
    Friend WithEvents ConvertedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents BaptistCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents EmployerAddressTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployerAddressLabel As System.Windows.Forms.Label
    Friend WithEvents OtherFamilyMembersTab As System.Windows.Forms.TabPage
    Friend WithEvents OtherFamilyMembersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OtherFamilyMembersTableAdapter As ChurchManagement.MainDataSetTableAdapters.OtherFamilyMembersTableAdapter
    Friend WithEvents OtherFamilyMembersDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents OtherMemberBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents dgvContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents DeleteToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents ExportButton As System.Windows.Forms.Button
    Friend WithEvents PrintButton As System.Windows.Forms.Button
    Friend WithEvents PPNoRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents IDNoRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ImportButton As System.Windows.Forms.Button
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents LoadExcelSheetButton As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents FamilyIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents isFamilyCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents dgvID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvMemberID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvOtherMemberID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgvMemberName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRelationship As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RefNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents exportBtn As System.Windows.Forms.Button
    Friend WithEvents ImportsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents LastTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FirstTextBox As System.Windows.Forms.TextBox
    Friend WithEvents wTotalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents WorkSheetsComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents OpenFileButton As System.Windows.Forms.Button
    Friend WithEvents FileNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ExportToPDFButton As System.Windows.Forms.Button
    Friend WithEvents dgvCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTelPB As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTelERP As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvCustomerName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTransNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvAmount As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
