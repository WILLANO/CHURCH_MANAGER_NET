<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MemberList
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MemberList))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.SplitContainer3 = New System.Windows.Forms.SplitContainer()
        Me.TotalTextBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.OtherTextBox = New System.Windows.Forms.TextBox()
        Me.SearchCriteriaComboBox = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CodeLabel = New System.Windows.Forms.Label()
        Me.NameTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSerialNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRefNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridTitleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.dgvCustomerDetails = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvMiddleName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridTel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridIDNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvMemberType = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.MemberTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgvDateJoined = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridCompanyName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLegalName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridPOBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridPostalCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridEstate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridRoad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridTown = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridFax = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridWebsite = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLeaseStart = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLeaseEnd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridRatesDue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridAcRecievableID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomerDataGridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.CustomerDataGridARID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridAROpeningBal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLastEdited = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.TithesButton = New System.Windows.Forms.Button()
        Me.StatusGroupBox = New System.Windows.Forms.GroupBox()
        Me.InactiveRadioButton = New System.Windows.Forms.RadioButton()
        Me.ActiveRadioButton = New System.Windows.Forms.RadioButton()
        Me.SendSMSButton = New System.Windows.Forms.Button()
        Me.NewContributionsButton = New System.Windows.Forms.Button()
        Me.PreviousContributionButton = New System.Windows.Forms.Button()
        Me.SendButton = New System.Windows.Forms.Button()
        Me.ManageButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.ActPostingTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ActPostingTableAdapter()
        Me.JournalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalTableAdapter()
        Me.TransTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TransTypeTableAdapter()
        Me.ActPostingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.JournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TransTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MemberTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.MemberTypeTableAdapter()
        Me.UpdateMobileButton = New System.Windows.Forms.Button()
        Me.Panel2.SuspendLayout()
        CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer3.Panel1.SuspendLayout()
        Me.SplitContainer3.Panel2.SuspendLayout()
        Me.SplitContainer3.SuspendLayout()
        CType(Me.CustomerDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MemberTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.StatusGroupBox.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.SplitContainer3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(992, 543)
        Me.Panel2.TabIndex = 0
        '
        'SplitContainer3
        '
        Me.SplitContainer3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer3.IsSplitterFixed = True
        Me.SplitContainer3.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer3.Name = "SplitContainer3"
        Me.SplitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer3.Panel1
        '
        Me.SplitContainer3.Panel1.Controls.Add(Me.UpdateMobileButton)
        Me.SplitContainer3.Panel1.Controls.Add(Me.TotalTextBox)
        Me.SplitContainer3.Panel1.Controls.Add(Me.Label2)
        Me.SplitContainer3.Panel1.Controls.Add(Me.OtherTextBox)
        Me.SplitContainer3.Panel1.Controls.Add(Me.SearchCriteriaComboBox)
        Me.SplitContainer3.Panel1.Controls.Add(Me.Label1)
        Me.SplitContainer3.Panel1.Controls.Add(Me.CodeLabel)
        Me.SplitContainer3.Panel1.Controls.Add(Me.NameTextBox)
        '
        'SplitContainer3.Panel2
        '
        Me.SplitContainer3.Panel2.Controls.Add(Me.CustomerDataGridView)
        Me.SplitContainer3.Size = New System.Drawing.Size(988, 539)
        Me.SplitContainer3.SplitterDistance = 39
        Me.SplitContainer3.TabIndex = 1
        '
        'TotalTextBox
        '
        Me.TotalTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.TotalTextBox.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TotalTextBox.Location = New System.Drawing.Point(569, 10)
        Me.TotalTextBox.Name = "TotalTextBox"
        Me.TotalTextBox.ReadOnly = True
        Me.TotalTextBox.Size = New System.Drawing.Size(69, 20)
        Me.TotalTextBox.TabIndex = 37
        Me.TotalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(487, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(80, 13)
        Me.Label2.TabIndex = 38
        Me.Label2.Text = "Total Members:"
        '
        'OtherTextBox
        '
        Me.OtherTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OtherTextBox.ForeColor = System.Drawing.Color.DimGray
        Me.OtherTextBox.Location = New System.Drawing.Point(317, 9)
        Me.OtherTextBox.Name = "OtherTextBox"
        Me.OtherTextBox.Size = New System.Drawing.Size(157, 20)
        Me.OtherTextBox.TabIndex = 36
        '
        'SearchCriteriaComboBox
        '
        Me.SearchCriteriaComboBox.FormattingEnabled = True
        Me.SearchCriteriaComboBox.Items.AddRange(New Object() {"MemberName", "MemberNo", "FirstName", "Surname", "MobileNo"})
        Me.SearchCriteriaComboBox.Location = New System.Drawing.Point(86, 10)
        Me.SearchCriteriaComboBox.Name = "SearchCriteriaComboBox"
        Me.SearchCriteriaComboBox.Size = New System.Drawing.Size(139, 21)
        Me.SearchCriteriaComboBox.TabIndex = 34
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(4, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 13)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "Search Criteria"
        '
        'CodeLabel
        '
        Me.CodeLabel.AutoSize = True
        Me.CodeLabel.Location = New System.Drawing.Point(235, 13)
        Me.CodeLabel.Name = "CodeLabel"
        Me.CodeLabel.Size = New System.Drawing.Size(74, 13)
        Me.CodeLabel.TabIndex = 33
        Me.CodeLabel.Text = "Search Value:"
        '
        'NameTextBox
        '
        Me.NameTextBox.Location = New System.Drawing.Point(317, 10)
        Me.NameTextBox.Name = "NameTextBox"
        Me.NameTextBox.Size = New System.Drawing.Size(157, 20)
        Me.NameTextBox.TabIndex = 39
        '
        'CustomerDataGridView
        '
        Me.CustomerDataGridView.AllowUserToAddRows = False
        Me.CustomerDataGridView.AllowUserToDeleteRows = False
        Me.CustomerDataGridView.AllowUserToOrderColumns = True
        Me.CustomerDataGridView.AutoGenerateColumns = False
        Me.CustomerDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvCustomerID, Me.dgvSerialNo, Me.dgvRefNo, Me.CustomerDataGridTitleID, Me.dgvCustomerDetails, Me.dgvFirstName, Me.dgvSurname, Me.dgvMiddleName, Me.CustomerDataGridTel, Me.CustomerDataGridIDNo, Me.dgvMemberType, Me.dgvDateJoined, Me.CustomerDataGridCompanyName, Me.CustomerDataGridLegalName, Me.CustomerDataGridPOBox, Me.CustomerDataGridPostalCode, Me.CustomerDataGridEstate, Me.CustomerDataGridRoad, Me.CustomerDataGridTown, Me.CustomerDataGridFax, Me.dgvEmail, Me.CustomerDataGridWebsite, Me.CustomerDataGridLeaseStart, Me.CustomerDataGridLeaseEnd, Me.CustomerDataGridRatesDue, Me.CustomerDataGridAcRecievableID, Me.CustomerDataGridActive, Me.CustomerDataGridARID, Me.CustomerDataGridAROpeningBal, Me.CustomerDataGridLastEdited})
        Me.CustomerDataGridView.DataSource = Me.CustomerBindingSource
        Me.CustomerDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CustomerDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.CustomerDataGridView.Name = "CustomerDataGridView"
        Me.CustomerDataGridView.ReadOnly = True
        Me.CustomerDataGridView.RowHeadersVisible = False
        Me.CustomerDataGridView.Size = New System.Drawing.Size(988, 496)
        Me.CustomerDataGridView.TabIndex = 0
        '
        'dgvCustomerID
        '
        Me.dgvCustomerID.DataPropertyName = "CustomerID"
        Me.dgvCustomerID.HeaderText = "CustomerID"
        Me.dgvCustomerID.Name = "dgvCustomerID"
        Me.dgvCustomerID.ReadOnly = True
        Me.dgvCustomerID.Visible = False
        '
        'dgvSerialNo
        '
        Me.dgvSerialNo.HeaderText = "SNo."
        Me.dgvSerialNo.Name = "dgvSerialNo"
        Me.dgvSerialNo.ReadOnly = True
        Me.dgvSerialNo.Width = 45
        '
        'dgvRefNo
        '
        Me.dgvRefNo.DataPropertyName = "RefNo"
        Me.dgvRefNo.HeaderText = "Member No"
        Me.dgvRefNo.Name = "dgvRefNo"
        Me.dgvRefNo.ReadOnly = True
        Me.dgvRefNo.Width = 120
        '
        'CustomerDataGridTitleID
        '
        Me.CustomerDataGridTitleID.DataPropertyName = "TitleID"
        Me.CustomerDataGridTitleID.DataSource = Me.TitleBindingSource
        DataGridViewCellStyle1.NullValue = "0"
        Me.CustomerDataGridTitleID.DefaultCellStyle = DataGridViewCellStyle1
        Me.CustomerDataGridTitleID.DisplayMember = "Title"
        Me.CustomerDataGridTitleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.CustomerDataGridTitleID.HeaderText = "Title"
        Me.CustomerDataGridTitleID.Name = "CustomerDataGridTitleID"
        Me.CustomerDataGridTitleID.ReadOnly = True
        Me.CustomerDataGridTitleID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CustomerDataGridTitleID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.CustomerDataGridTitleID.ValueMember = "TitleID"
        Me.CustomerDataGridTitleID.Visible = False
        Me.CustomerDataGridTitleID.Width = 50
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'dgvCustomerDetails
        '
        Me.dgvCustomerDetails.DataPropertyName = "CustomerDetails"
        Me.dgvCustomerDetails.HeaderText = "Member Name"
        Me.dgvCustomerDetails.Name = "dgvCustomerDetails"
        Me.dgvCustomerDetails.ReadOnly = True
        Me.dgvCustomerDetails.Width = 200
        '
        'dgvFirstName
        '
        Me.dgvFirstName.DataPropertyName = "FirstName"
        Me.dgvFirstName.HeaderText = "FirstName"
        Me.dgvFirstName.Name = "dgvFirstName"
        Me.dgvFirstName.ReadOnly = True
        '
        'dgvSurname
        '
        Me.dgvSurname.DataPropertyName = "Surname"
        Me.dgvSurname.HeaderText = "Surname"
        Me.dgvSurname.Name = "dgvSurname"
        Me.dgvSurname.ReadOnly = True
        '
        'dgvMiddleName
        '
        Me.dgvMiddleName.DataPropertyName = "MiddleName"
        Me.dgvMiddleName.HeaderText = "MiddleName"
        Me.dgvMiddleName.Name = "dgvMiddleName"
        Me.dgvMiddleName.ReadOnly = True
        Me.dgvMiddleName.Visible = False
        '
        'CustomerDataGridTel
        '
        Me.CustomerDataGridTel.DataPropertyName = "Tel"
        Me.CustomerDataGridTel.HeaderText = "Mobile No."
        Me.CustomerDataGridTel.Name = "CustomerDataGridTel"
        Me.CustomerDataGridTel.ReadOnly = True
        '
        'CustomerDataGridIDNo
        '
        Me.CustomerDataGridIDNo.DataPropertyName = "IDNo"
        Me.CustomerDataGridIDNo.HeaderText = "ID No"
        Me.CustomerDataGridIDNo.Name = "CustomerDataGridIDNo"
        Me.CustomerDataGridIDNo.ReadOnly = True
        '
        'dgvMemberType
        '
        Me.dgvMemberType.DataPropertyName = "MemberType"
        Me.dgvMemberType.DataSource = Me.MemberTypeBindingSource
        Me.dgvMemberType.DisplayMember = "MemberType"
        Me.dgvMemberType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvMemberType.HeaderText = "MemberType"
        Me.dgvMemberType.Name = "dgvMemberType"
        Me.dgvMemberType.ReadOnly = True
        Me.dgvMemberType.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvMemberType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvMemberType.ValueMember = "MemberTypeID"
        Me.dgvMemberType.Visible = False
        Me.dgvMemberType.Width = 120
        '
        'MemberTypeBindingSource
        '
        Me.MemberTypeBindingSource.DataMember = "MemberType"
        Me.MemberTypeBindingSource.DataSource = Me.MyDataSet
        '
        'dgvDateJoined
        '
        Me.dgvDateJoined.DataPropertyName = "DateJoined"
        DataGridViewCellStyle2.Format = "dd MMM yyyy"
        DataGridViewCellStyle2.NullValue = "01 Jan 2024"
        Me.dgvDateJoined.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvDateJoined.HeaderText = "DateJoined"
        Me.dgvDateJoined.Name = "dgvDateJoined"
        Me.dgvDateJoined.ReadOnly = True
        Me.dgvDateJoined.Width = 90
        '
        'CustomerDataGridCompanyName
        '
        Me.CustomerDataGridCompanyName.DataPropertyName = "CompanyName"
        Me.CustomerDataGridCompanyName.HeaderText = "Company Name"
        Me.CustomerDataGridCompanyName.Name = "CustomerDataGridCompanyName"
        Me.CustomerDataGridCompanyName.ReadOnly = True
        Me.CustomerDataGridCompanyName.Visible = False
        '
        'CustomerDataGridLegalName
        '
        Me.CustomerDataGridLegalName.DataPropertyName = "LegalName"
        Me.CustomerDataGridLegalName.HeaderText = "Legal Name"
        Me.CustomerDataGridLegalName.Name = "CustomerDataGridLegalName"
        Me.CustomerDataGridLegalName.ReadOnly = True
        Me.CustomerDataGridLegalName.Visible = False
        '
        'CustomerDataGridPOBox
        '
        Me.CustomerDataGridPOBox.DataPropertyName = "POBox"
        Me.CustomerDataGridPOBox.HeaderText = "PO Box"
        Me.CustomerDataGridPOBox.Name = "CustomerDataGridPOBox"
        Me.CustomerDataGridPOBox.ReadOnly = True
        Me.CustomerDataGridPOBox.Width = 90
        '
        'CustomerDataGridPostalCode
        '
        Me.CustomerDataGridPostalCode.DataPropertyName = "PostalCode"
        Me.CustomerDataGridPostalCode.HeaderText = "Postal Code"
        Me.CustomerDataGridPostalCode.Name = "CustomerDataGridPostalCode"
        Me.CustomerDataGridPostalCode.ReadOnly = True
        Me.CustomerDataGridPostalCode.Visible = False
        Me.CustomerDataGridPostalCode.Width = 80
        '
        'CustomerDataGridEstate
        '
        Me.CustomerDataGridEstate.DataPropertyName = "Estate"
        Me.CustomerDataGridEstate.HeaderText = "Estate"
        Me.CustomerDataGridEstate.Name = "CustomerDataGridEstate"
        Me.CustomerDataGridEstate.ReadOnly = True
        '
        'CustomerDataGridRoad
        '
        Me.CustomerDataGridRoad.DataPropertyName = "Road"
        Me.CustomerDataGridRoad.HeaderText = "Road"
        Me.CustomerDataGridRoad.Name = "CustomerDataGridRoad"
        Me.CustomerDataGridRoad.ReadOnly = True
        '
        'CustomerDataGridTown
        '
        Me.CustomerDataGridTown.DataPropertyName = "Town"
        Me.CustomerDataGridTown.HeaderText = "Town"
        Me.CustomerDataGridTown.Name = "CustomerDataGridTown"
        Me.CustomerDataGridTown.ReadOnly = True
        '
        'CustomerDataGridFax
        '
        Me.CustomerDataGridFax.DataPropertyName = "Fax"
        Me.CustomerDataGridFax.HeaderText = "Fax"
        Me.CustomerDataGridFax.Name = "CustomerDataGridFax"
        Me.CustomerDataGridFax.ReadOnly = True
        Me.CustomerDataGridFax.Visible = False
        '
        'dgvEmail
        '
        Me.dgvEmail.DataPropertyName = "Email"
        Me.dgvEmail.HeaderText = "Email Address"
        Me.dgvEmail.Name = "dgvEmail"
        Me.dgvEmail.ReadOnly = True
        Me.dgvEmail.Width = 150
        '
        'CustomerDataGridWebsite
        '
        Me.CustomerDataGridWebsite.DataPropertyName = "Website"
        Me.CustomerDataGridWebsite.HeaderText = "Website"
        Me.CustomerDataGridWebsite.Name = "CustomerDataGridWebsite"
        Me.CustomerDataGridWebsite.ReadOnly = True
        Me.CustomerDataGridWebsite.Visible = False
        Me.CustomerDataGridWebsite.Width = 150
        '
        'CustomerDataGridLeaseStart
        '
        Me.CustomerDataGridLeaseStart.DataPropertyName = "LeaseStart"
        DataGridViewCellStyle3.Format = "d"
        Me.CustomerDataGridLeaseStart.DefaultCellStyle = DataGridViewCellStyle3
        Me.CustomerDataGridLeaseStart.HeaderText = "Lease Start"
        Me.CustomerDataGridLeaseStart.Name = "CustomerDataGridLeaseStart"
        Me.CustomerDataGridLeaseStart.ReadOnly = True
        Me.CustomerDataGridLeaseStart.Visible = False
        '
        'CustomerDataGridLeaseEnd
        '
        Me.CustomerDataGridLeaseEnd.DataPropertyName = "LeaseEnd"
        DataGridViewCellStyle4.Format = "d"
        Me.CustomerDataGridLeaseEnd.DefaultCellStyle = DataGridViewCellStyle4
        Me.CustomerDataGridLeaseEnd.HeaderText = "Lease End"
        Me.CustomerDataGridLeaseEnd.Name = "CustomerDataGridLeaseEnd"
        Me.CustomerDataGridLeaseEnd.ReadOnly = True
        Me.CustomerDataGridLeaseEnd.Visible = False
        '
        'CustomerDataGridRatesDue
        '
        Me.CustomerDataGridRatesDue.DataPropertyName = "RatesDue"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "d"
        Me.CustomerDataGridRatesDue.DefaultCellStyle = DataGridViewCellStyle5
        Me.CustomerDataGridRatesDue.HeaderText = "Rates Due"
        Me.CustomerDataGridRatesDue.Name = "CustomerDataGridRatesDue"
        Me.CustomerDataGridRatesDue.ReadOnly = True
        Me.CustomerDataGridRatesDue.Visible = False
        '
        'CustomerDataGridAcRecievableID
        '
        Me.CustomerDataGridAcRecievableID.DataPropertyName = "ARID"
        Me.CustomerDataGridAcRecievableID.DataSource = Me.AccountsBindingSource
        DataGridViewCellStyle6.NullValue = "0"
        Me.CustomerDataGridAcRecievableID.DefaultCellStyle = DataGridViewCellStyle6
        Me.CustomerDataGridAcRecievableID.DisplayMember = "Account"
        Me.CustomerDataGridAcRecievableID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.CustomerDataGridAcRecievableID.HeaderText = "Ac Recievable"
        Me.CustomerDataGridAcRecievableID.Name = "CustomerDataGridAcRecievableID"
        Me.CustomerDataGridAcRecievableID.ReadOnly = True
        Me.CustomerDataGridAcRecievableID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CustomerDataGridAcRecievableID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.CustomerDataGridAcRecievableID.ValueMember = "AccountID"
        Me.CustomerDataGridAcRecievableID.Visible = False
        Me.CustomerDataGridAcRecievableID.Width = 150
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'CustomerDataGridActive
        '
        Me.CustomerDataGridActive.DataPropertyName = "Active"
        Me.CustomerDataGridActive.HeaderText = "Active"
        Me.CustomerDataGridActive.Name = "CustomerDataGridActive"
        Me.CustomerDataGridActive.ReadOnly = True
        Me.CustomerDataGridActive.Visible = False
        '
        'CustomerDataGridARID
        '
        Me.CustomerDataGridARID.DataPropertyName = "ARID"
        DataGridViewCellStyle7.NullValue = "0"
        Me.CustomerDataGridARID.DefaultCellStyle = DataGridViewCellStyle7
        Me.CustomerDataGridARID.HeaderText = "ARID"
        Me.CustomerDataGridARID.Name = "CustomerDataGridARID"
        Me.CustomerDataGridARID.ReadOnly = True
        Me.CustomerDataGridARID.Visible = False
        '
        'CustomerDataGridAROpeningBal
        '
        Me.CustomerDataGridAROpeningBal.DataPropertyName = "AROpeningBal"
        Me.CustomerDataGridAROpeningBal.HeaderText = "AROpeningBal"
        Me.CustomerDataGridAROpeningBal.Name = "CustomerDataGridAROpeningBal"
        Me.CustomerDataGridAROpeningBal.ReadOnly = True
        Me.CustomerDataGridAROpeningBal.Visible = False
        '
        'CustomerDataGridLastEdited
        '
        Me.CustomerDataGridLastEdited.DataPropertyName = "LastEdited"
        Me.CustomerDataGridLastEdited.HeaderText = "LastEdited"
        Me.CustomerDataGridLastEdited.Name = "CustomerDataGridLastEdited"
        Me.CustomerDataGridLastEdited.ReadOnly = True
        Me.CustomerDataGridLastEdited.Visible = False
        '
        'CustomerBindingSource
        '
        Me.CustomerBindingSource.DataMember = "Customer"
        Me.CustomerBindingSource.DataSource = Me.MyDataSet
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 543)
        Me.Panel1.TabIndex = 0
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.TithesButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.StatusGroupBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SendSMSButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.NewContributionsButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PreviousContributionButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SendButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ManageButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(94, 539)
        Me.SplitContainer2.SplitterDistance = 447
        Me.SplitContainer2.TabIndex = 11
        '
        'TithesButton
        '
        Me.TithesButton.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.TithesButton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.TithesButton.Location = New System.Drawing.Point(1, 407)
        Me.TithesButton.Name = "TithesButton"
        Me.TithesButton.Size = New System.Drawing.Size(93, 37)
        Me.TithesButton.TabIndex = 16
        Me.TithesButton.Text = "Membership"
        Me.TithesButton.UseVisualStyleBackColor = False
        '
        'StatusGroupBox
        '
        Me.StatusGroupBox.Controls.Add(Me.InactiveRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.ActiveRadioButton)
        Me.StatusGroupBox.Location = New System.Drawing.Point(7, 99)
        Me.StatusGroupBox.Name = "StatusGroupBox"
        Me.StatusGroupBox.Size = New System.Drawing.Size(77, 67)
        Me.StatusGroupBox.TabIndex = 15
        Me.StatusGroupBox.TabStop = False
        Me.StatusGroupBox.Text = "Status"
        '
        'InactiveRadioButton
        '
        Me.InactiveRadioButton.AutoSize = True
        Me.InactiveRadioButton.Location = New System.Drawing.Point(7, 38)
        Me.InactiveRadioButton.Name = "InactiveRadioButton"
        Me.InactiveRadioButton.Size = New System.Drawing.Size(63, 17)
        Me.InactiveRadioButton.TabIndex = 1
        Me.InactiveRadioButton.Text = "Inactive"
        Me.InactiveRadioButton.UseVisualStyleBackColor = True
        '
        'ActiveRadioButton
        '
        Me.ActiveRadioButton.AutoSize = True
        Me.ActiveRadioButton.Checked = True
        Me.ActiveRadioButton.Location = New System.Drawing.Point(7, 15)
        Me.ActiveRadioButton.Name = "ActiveRadioButton"
        Me.ActiveRadioButton.Size = New System.Drawing.Size(55, 17)
        Me.ActiveRadioButton.TabIndex = 0
        Me.ActiveRadioButton.TabStop = True
        Me.ActiveRadioButton.Text = "Active"
        Me.ActiveRadioButton.UseVisualStyleBackColor = True
        '
        'SendSMSButton
        '
        Me.SendSMSButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SendSMSButton.Location = New System.Drawing.Point(6, 260)
        Me.SendSMSButton.Name = "SendSMSButton"
        Me.SendSMSButton.Size = New System.Drawing.Size(75, 37)
        Me.SendSMSButton.TabIndex = 14
        Me.SendSMSButton.Text = "    Send SMS"
        Me.SendSMSButton.UseVisualStyleBackColor = True
        '
        'NewContributionsButton
        '
        Me.NewContributionsButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.NewContributionsButton.Location = New System.Drawing.Point(6, 217)
        Me.NewContributionsButton.Name = "NewContributionsButton"
        Me.NewContributionsButton.Size = New System.Drawing.Size(75, 37)
        Me.NewContributionsButton.TabIndex = 13
        Me.NewContributionsButton.Text = "    New Contrn"
        Me.NewContributionsButton.UseVisualStyleBackColor = True
        '
        'PreviousContributionButton
        '
        Me.PreviousContributionButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PreviousContributionButton.Location = New System.Drawing.Point(7, 175)
        Me.PreviousContributionButton.Name = "PreviousContributionButton"
        Me.PreviousContributionButton.Size = New System.Drawing.Size(75, 37)
        Me.PreviousContributionButton.TabIndex = 12
        Me.PreviousContributionButton.Text = "    Prev Contrn"
        Me.PreviousContributionButton.UseVisualStyleBackColor = True
        '
        'SendButton
        '
        Me.SendButton.Location = New System.Drawing.Point(6, 312)
        Me.SendButton.Name = "SendButton"
        Me.SendButton.Size = New System.Drawing.Size(75, 37)
        Me.SendButton.TabIndex = 4
        Me.SendButton.Text = "Send Statement"
        Me.SendButton.UseVisualStyleBackColor = True
        '
        'ManageButton
        '
        Me.ManageButton.Location = New System.Drawing.Point(9, 370)
        Me.ManageButton.Name = "ManageButton"
        Me.ManageButton.Size = New System.Drawing.Size(75, 23)
        Me.ManageButton.TabIndex = 3
        Me.ManageButton.Text = "Manage..."
        Me.ManageButton.UseVisualStyleBackColor = True
        Me.ManageButton.Visible = False
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(7, 12)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(7, 41)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(7, 55)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.Panel2)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Panel1)
        Me.SplitContainer1.Size = New System.Drawing.Size(1094, 543)
        Me.SplitContainer1.SplitterDistance = 992
        Me.SplitContainer1.TabIndex = 22
        '
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.ActPostingTableAdapter = Me.ActPostingTableAdapter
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
        Me.TableAdapterManager.JournalTableAdapter = Me.JournalTableAdapter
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
        Me.TableAdapterManager.TitleTableAdapter = Me.TitleTableAdapter
        Me.TableAdapterManager.TransOwnerTableAdapter = Nothing
        Me.TableAdapterManager.TransTypeTableAdapter = Me.TransTypeTableAdapter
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
        'ActPostingTableAdapter
        '
        Me.ActPostingTableAdapter.ClearBeforeFill = True
        '
        'JournalTableAdapter
        '
        Me.JournalTableAdapter.ClearBeforeFill = True
        '
        'TransTypeTableAdapter
        '
        Me.TransTypeTableAdapter.ClearBeforeFill = True
        '
        'ActPostingBindingSource
        '
        Me.ActPostingBindingSource.DataMember = "ActPosting"
        Me.ActPostingBindingSource.DataSource = Me.MyDataSet
        '
        'JournalBindingSource
        '
        Me.JournalBindingSource.DataMember = "Journal"
        Me.JournalBindingSource.DataSource = Me.MyDataSet
        '
        'TransTypeBindingSource
        '
        Me.TransTypeBindingSource.DataMember = "TransType"
        Me.TransTypeBindingSource.DataSource = Me.MyDataSet
        '
        'MemberTypeTableAdapter
        '
        Me.MemberTypeTableAdapter.ClearBeforeFill = True
        '
        'UpdateMobileButton
        '
        Me.UpdateMobileButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.UpdateMobileButton.Location = New System.Drawing.Point(683, 8)
        Me.UpdateMobileButton.Name = "UpdateMobileButton"
        Me.UpdateMobileButton.Size = New System.Drawing.Size(138, 23)
        Me.UpdateMobileButton.TabIndex = 41
        Me.UpdateMobileButton.Text = "&UpdateMobileNo"
        Me.UpdateMobileButton.UseVisualStyleBackColor = True
        '
        'MemberList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1094, 543)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "MemberList"
        Me.Text = " Member List"
        Me.Panel2.ResumeLayout(False)
        Me.SplitContainer3.Panel1.ResumeLayout(False)
        Me.SplitContainer3.Panel1.PerformLayout()
        Me.SplitContainer3.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer3.ResumeLayout(False)
        CType(Me.CustomerDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MemberTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.StatusGroupBox.ResumeLayout(False)
        Me.StatusGroupBox.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents CustomerDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents ManageButton As System.Windows.Forms.Button
    Friend WithEvents SendButton As System.Windows.Forms.Button
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ActPostingTableAdapter As ChurchManagement.MainDataSetTableAdapters.ActPostingTableAdapter
    Friend WithEvents ActPostingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalTableAdapter As ChurchManagement.MainDataSetTableAdapters.JournalTableAdapter
    Friend WithEvents JournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TransTypeTableAdapter As ChurchManagement.MainDataSetTableAdapters.TransTypeTableAdapter
    Friend WithEvents TransTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SendSMSButton As System.Windows.Forms.Button
    Friend WithEvents NewContributionsButton As System.Windows.Forms.Button
    Friend WithEvents PreviousContributionButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer3 As System.Windows.Forms.SplitContainer
    Friend WithEvents TotalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents OtherTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SearchCriteriaComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CodeLabel As System.Windows.Forms.Label
    Friend WithEvents NameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StatusGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents InactiveRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ActiveRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents MemberTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MemberTypeTableAdapter As ChurchManagement.MainDataSetTableAdapters.MemberTypeTableAdapter
    Friend WithEvents TithesButton As System.Windows.Forms.Button
    Friend WithEvents dgvCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSerialNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRefNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridTitleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgvCustomerDetails As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvMiddleName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridTel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridIDNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvMemberType As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgvDateJoined As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridCompanyName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLegalName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridPOBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridPostalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridEstate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridRoad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridTown As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridFax As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridWebsite As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLeaseStart As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLeaseEnd As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridRatesDue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridAcRecievableID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents CustomerDataGridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents CustomerDataGridARID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridAROpeningBal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLastEdited As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UpdateMobileButton As System.Windows.Forms.Button
End Class
