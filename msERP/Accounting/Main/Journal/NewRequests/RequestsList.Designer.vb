<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RequestsList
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RequestsList))
        Me.POItemsRequestDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvPOrequestID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRequestTypeID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PORequestTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvPONumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRequestEmployeeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvEmployeeName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRequestDepartID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvDepartmentName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTotalAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvUsersID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRequested = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRequired = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvIssued = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgvPOCreated = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn3 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn4 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn5 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn6 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn7 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvCStatusID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.POItemsRequestStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvApStatusID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.POItemsRequestStatusBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvAuStatusID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.POItemsRequestStatusBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvClStatusID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.POItemsRequestStatusBindingSource3 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvAudStatusID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.POItemsRequestStatusBindingSource4 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn30 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POItemsRequestBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyTabControl = New System.Windows.Forms.TabControl()
        Me.ItemTabPage = New System.Windows.Forms.TabPage()
        Me.ItemDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvPOStoreID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IdgvSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.IdgvIssued = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgvEmpID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvInqID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvItemID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalBSDataGridProject = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvActivity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvItemtype = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgridPurchaseDesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvQuanRequested = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvQuantsIssued = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvReceive = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridPurchaseCost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvCurrencyID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgvExchangeRate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvStockInHand = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DialogJournalBSDataGridProjectID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProjectsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalBSDataGridNodeLevel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvDesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvActID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SplitContainer3 = New System.Windows.Forms.SplitContainer()
        Me.MPESACheckBox = New System.Windows.Forms.CheckBox()
        Me.RefreshButton = New System.Windows.Forms.Button()
        Me.SearchButton = New System.Windows.Forms.Button()
        Me.SupplierComboBox = New System.Windows.Forms.ComboBox()
        Me.SupplierLabel = New System.Windows.Forms.Label()
        Me.InquiryBtn = New System.Windows.Forms.Button()
        Me.TotalAmtTextBox = New System.Windows.Forms.TextBox()
        Me.PreviewReportBtn = New System.Windows.Forms.Button()
        Me.DateDueDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DelButton = New System.Windows.Forms.Button()
        Me.TestRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.AllRadioButton = New System.Windows.Forms.RadioButton()
        Me.VehRadioButton = New System.Windows.Forms.RadioButton()
        Me.StoresRadioButton = New System.Windows.Forms.RadioButton()
        Me.PurchasesRadioButton = New System.Windows.Forms.RadioButton()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.PONumberTextBox = New System.Windows.Forms.TextBox()
        Me.AttachTextBox = New System.Windows.Forms.TextBox()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.FromLocationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LocationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.InquiryEmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.POItemsRequestTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POItemsRequestTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.ProjectsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter()
        Me.POItemsRequestBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.POItemsRequestStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POItemsRequestStatusTableAdapter()
        Me.ActivityBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ActivityTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.ItemTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter()
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.StockBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StockTableAdapter = New ChurchManagement.MainDataSetTableAdapters.StockTableAdapter()
        Me.PORequestTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PORequestTypeTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.LocationsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LocationsTableAdapter()
        CType(Me.POItemsRequestDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PORequestTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestStatusBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestStatusBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestStatusBindingSource3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestStatusBindingSource4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MyTabControl.SuspendLayout()
        Me.ItemTabPage.SuspendLayout()
        CType(Me.ItemDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer3.Panel1.SuspendLayout()
        Me.SplitContainer3.Panel2.SuspendLayout()
        Me.SplitContainer3.SuspendLayout()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FromLocationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LocationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.InquiryEmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'POItemsRequestDataGridView
        '
        Me.POItemsRequestDataGridView.AllowUserToAddRows = False
        Me.POItemsRequestDataGridView.AllowUserToDeleteRows = False
        Me.POItemsRequestDataGridView.AutoGenerateColumns = False
        Me.POItemsRequestDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.POItemsRequestDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvPOrequestID, Me.dgvRequestTypeID, Me.DataGridViewTextBoxColumn2, Me.dgvPONumber, Me.dgvRequestEmployeeID, Me.dgvEmployeeName, Me.dgvRequestDepartID, Me.dgvDepartmentName, Me.dgvTotalAmount, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5, Me.dgvUsersID, Me.dgvRequested, Me.dgvRequired, Me.dgvIssued, Me.dgvPOCreated, Me.DataGridViewCheckBoxColumn3, Me.DataGridViewCheckBoxColumn4, Me.DataGridViewCheckBoxColumn5, Me.DataGridViewCheckBoxColumn6, Me.DataGridViewCheckBoxColumn7, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn12, Me.dgvCStatusID, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.dgvApStatusID, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.dgvAuStatusID, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.dgvClStatusID, Me.DataGridViewTextBoxColumn24, Me.DataGridViewTextBoxColumn25, Me.dgvAudStatusID, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.DataGridViewTextBoxColumn30})
        Me.POItemsRequestDataGridView.DataSource = Me.POItemsRequestBindingSource
        Me.POItemsRequestDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.POItemsRequestDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.POItemsRequestDataGridView.Name = "POItemsRequestDataGridView"
        Me.POItemsRequestDataGridView.RowHeadersVisible = False
        Me.POItemsRequestDataGridView.Size = New System.Drawing.Size(1133, 156)
        Me.POItemsRequestDataGridView.TabIndex = 0
        '
        'dgvPOrequestID
        '
        Me.dgvPOrequestID.DataPropertyName = "PORequestID"
        Me.dgvPOrequestID.HeaderText = "PORequestID"
        Me.dgvPOrequestID.Name = "dgvPOrequestID"
        Me.dgvPOrequestID.ReadOnly = True
        Me.dgvPOrequestID.Visible = False
        '
        'dgvRequestTypeID
        '
        Me.dgvRequestTypeID.DataPropertyName = "RequestTypeID"
        Me.dgvRequestTypeID.DataSource = Me.PORequestTypeBindingSource
        Me.dgvRequestTypeID.DisplayMember = "RequestType"
        Me.dgvRequestTypeID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvRequestTypeID.HeaderText = "Request Type"
        Me.dgvRequestTypeID.Name = "dgvRequestTypeID"
        Me.dgvRequestTypeID.ReadOnly = True
        Me.dgvRequestTypeID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRequestTypeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvRequestTypeID.ValueMember = "TypeID"
        Me.dgvRequestTypeID.Width = 120
        '
        'PORequestTypeBindingSource
        '
        Me.PORequestTypeBindingSource.DataMember = "PORequestType"
        Me.PORequestTypeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "MyGUID"
        Me.DataGridViewTextBoxColumn2.HeaderText = "MyGUID"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.Visible = False
        '
        'dgvPONumber
        '
        Me.dgvPONumber.DataPropertyName = "PONumber"
        Me.dgvPONumber.HeaderText = "Request No.:"
        Me.dgvPONumber.Name = "dgvPONumber"
        Me.dgvPONumber.ReadOnly = True
        Me.dgvPONumber.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvPONumber.Width = 150
        '
        'dgvRequestEmployeeID
        '
        Me.dgvRequestEmployeeID.DataPropertyName = "EmployeeID"
        Me.dgvRequestEmployeeID.HeaderText = "Requested By: Employee"
        Me.dgvRequestEmployeeID.Name = "dgvRequestEmployeeID"
        Me.dgvRequestEmployeeID.ReadOnly = True
        Me.dgvRequestEmployeeID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRequestEmployeeID.Visible = False
        Me.dgvRequestEmployeeID.Width = 160
        '
        'dgvEmployeeName
        '
        Me.dgvEmployeeName.HeaderText = "Requested By: Name"
        Me.dgvEmployeeName.Name = "dgvEmployeeName"
        Me.dgvEmployeeName.ReadOnly = True
        Me.dgvEmployeeName.Width = 170
        '
        'dgvRequestDepartID
        '
        Me.dgvRequestDepartID.DataPropertyName = "DepartmentID"
        Me.dgvRequestDepartID.HeaderText = "Requisition By: Department"
        Me.dgvRequestDepartID.Name = "dgvRequestDepartID"
        Me.dgvRequestDepartID.ReadOnly = True
        Me.dgvRequestDepartID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRequestDepartID.Visible = False
        Me.dgvRequestDepartID.Width = 160
        '
        'dgvDepartmentName
        '
        Me.dgvDepartmentName.HeaderText = "Requisition By: Department"
        Me.dgvDepartmentName.Name = "dgvDepartmentName"
        Me.dgvDepartmentName.ReadOnly = True
        Me.dgvDepartmentName.Width = 170
        '
        'dgvTotalAmount
        '
        Me.dgvTotalAmount.DataPropertyName = "TotalAmount"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N2"
        DataGridViewCellStyle1.NullValue = "0.00"
        Me.dgvTotalAmount.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvTotalAmount.HeaderText = "TotalAmount"
        Me.dgvTotalAmount.Name = "dgvTotalAmount"
        Me.dgvTotalAmount.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "CurrencyID"
        Me.DataGridViewTextBoxColumn4.HeaderText = "CurrencyID"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.Visible = False
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn5.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Visible = False
        '
        'dgvUsersID
        '
        Me.dgvUsersID.DataPropertyName = "UserID"
        Me.dgvUsersID.HeaderText = "UserID"
        Me.dgvUsersID.Name = "dgvUsersID"
        Me.dgvUsersID.Visible = False
        '
        'dgvRequested
        '
        Me.dgvRequested.DataPropertyName = "DateRequested"
        DataGridViewCellStyle2.Format = "d-MMM-yyyy"
        Me.dgvRequested.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvRequested.HeaderText = "DateRequested"
        Me.dgvRequested.Name = "dgvRequested"
        Me.dgvRequested.ReadOnly = True
        Me.dgvRequested.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'dgvRequired
        '
        Me.dgvRequired.DataPropertyName = "DateRequired"
        DataGridViewCellStyle3.Format = "d-MMM-yyyy"
        Me.dgvRequired.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvRequired.HeaderText = "DateRequired"
        Me.dgvRequired.Name = "dgvRequired"
        Me.dgvRequired.ReadOnly = True
        Me.dgvRequired.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'dgvIssued
        '
        Me.dgvIssued.DataPropertyName = "Issued"
        Me.dgvIssued.HeaderText = "Issued"
        Me.dgvIssued.Name = "dgvIssued"
        Me.dgvIssued.Visible = False
        '
        'dgvPOCreated
        '
        Me.dgvPOCreated.DataPropertyName = "POCreated"
        Me.dgvPOCreated.HeaderText = "POCreated"
        Me.dgvPOCreated.Name = "dgvPOCreated"
        Me.dgvPOCreated.Visible = False
        '
        'DataGridViewCheckBoxColumn3
        '
        Me.DataGridViewCheckBoxColumn3.DataPropertyName = "Cancelled"
        Me.DataGridViewCheckBoxColumn3.HeaderText = "Cancelled"
        Me.DataGridViewCheckBoxColumn3.Name = "DataGridViewCheckBoxColumn3"
        Me.DataGridViewCheckBoxColumn3.Visible = False
        '
        'DataGridViewCheckBoxColumn4
        '
        Me.DataGridViewCheckBoxColumn4.DataPropertyName = "Approved"
        Me.DataGridViewCheckBoxColumn4.HeaderText = "Approved"
        Me.DataGridViewCheckBoxColumn4.Name = "DataGridViewCheckBoxColumn4"
        Me.DataGridViewCheckBoxColumn4.Visible = False
        '
        'DataGridViewCheckBoxColumn5
        '
        Me.DataGridViewCheckBoxColumn5.DataPropertyName = "Received"
        Me.DataGridViewCheckBoxColumn5.HeaderText = "Received"
        Me.DataGridViewCheckBoxColumn5.Name = "DataGridViewCheckBoxColumn5"
        Me.DataGridViewCheckBoxColumn5.Visible = False
        '
        'DataGridViewCheckBoxColumn6
        '
        Me.DataGridViewCheckBoxColumn6.DataPropertyName = "Ordered"
        Me.DataGridViewCheckBoxColumn6.HeaderText = "Ordered"
        Me.DataGridViewCheckBoxColumn6.Name = "DataGridViewCheckBoxColumn6"
        Me.DataGridViewCheckBoxColumn6.Visible = False
        '
        'DataGridViewCheckBoxColumn7
        '
        Me.DataGridViewCheckBoxColumn7.DataPropertyName = "Pending"
        Me.DataGridViewCheckBoxColumn7.HeaderText = "Pending"
        Me.DataGridViewCheckBoxColumn7.Name = "DataGridViewCheckBoxColumn7"
        Me.DataGridViewCheckBoxColumn7.Visible = False
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "Memo"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Memo"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.Visible = False
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "Level"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Level"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.Visible = False
        '
        'dgvCStatusID
        '
        Me.dgvCStatusID.DataPropertyName = "CheckedStatusID"
        Me.dgvCStatusID.DataSource = Me.POItemsRequestStatusBindingSource
        Me.dgvCStatusID.DisplayMember = "Status"
        Me.dgvCStatusID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvCStatusID.HeaderText = "DepartmentalLeader"
        Me.dgvCStatusID.Name = "dgvCStatusID"
        Me.dgvCStatusID.ReadOnly = True
        Me.dgvCStatusID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCStatusID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvCStatusID.ValueMember = "StatusID"
        Me.dgvCStatusID.Width = 110
        '
        'POItemsRequestStatusBindingSource
        '
        Me.POItemsRequestStatusBindingSource.DataMember = "POItemsRequestStatus"
        Me.POItemsRequestStatusBindingSource.DataSource = Me.MyDataSet
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "CheckedByID"
        Me.DataGridViewTextBoxColumn15.HeaderText = "CheckedByID"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.Visible = False
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "CheckedNote"
        Me.DataGridViewTextBoxColumn16.HeaderText = "CheckedNote"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.Visible = False
        '
        'dgvApStatusID
        '
        Me.dgvApStatusID.DataPropertyName = "ApprovedStatusID"
        Me.dgvApStatusID.DataSource = Me.POItemsRequestStatusBindingSource1
        Me.dgvApStatusID.DisplayMember = "Status"
        Me.dgvApStatusID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvApStatusID.HeaderText = "ElderInCharge"
        Me.dgvApStatusID.Name = "dgvApStatusID"
        Me.dgvApStatusID.ReadOnly = True
        Me.dgvApStatusID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvApStatusID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvApStatusID.ValueMember = "StatusID"
        Me.dgvApStatusID.Width = 120
        '
        'POItemsRequestStatusBindingSource1
        '
        Me.POItemsRequestStatusBindingSource1.DataMember = "POItemsRequestStatus"
        Me.POItemsRequestStatusBindingSource1.DataSource = Me.MyDataSet
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "ApprovedByID"
        Me.DataGridViewTextBoxColumn18.HeaderText = "ApprovedByID"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.Visible = False
        Me.DataGridViewTextBoxColumn18.Width = 110
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "ApprovedNote"
        Me.DataGridViewTextBoxColumn19.HeaderText = "ApprovedNote"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.Visible = False
        '
        'dgvAuStatusID
        '
        Me.dgvAuStatusID.DataPropertyName = "AuthorisedStatusID"
        Me.dgvAuStatusID.DataSource = Me.POItemsRequestStatusBindingSource2
        Me.dgvAuStatusID.DisplayMember = "Status"
        Me.dgvAuStatusID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvAuStatusID.HeaderText = "ChurchTreasurer"
        Me.dgvAuStatusID.Name = "dgvAuStatusID"
        Me.dgvAuStatusID.ReadOnly = True
        Me.dgvAuStatusID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvAuStatusID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvAuStatusID.ValueMember = "StatusID"
        Me.dgvAuStatusID.Width = 120
        '
        'POItemsRequestStatusBindingSource2
        '
        Me.POItemsRequestStatusBindingSource2.DataMember = "POItemsRequestStatus"
        Me.POItemsRequestStatusBindingSource2.DataSource = Me.MyDataSet
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "AuthorisedByID"
        Me.DataGridViewTextBoxColumn21.HeaderText = "AuthorisedByID"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.Visible = False
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "AuthorisedNote"
        Me.DataGridViewTextBoxColumn22.HeaderText = "AuthorisedNote"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.Visible = False
        '
        'dgvClStatusID
        '
        Me.dgvClStatusID.DataPropertyName = "ClearedStatusID"
        Me.dgvClStatusID.DataSource = Me.POItemsRequestStatusBindingSource3
        Me.dgvClStatusID.DisplayMember = "Status"
        Me.dgvClStatusID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvClStatusID.HeaderText = "ElderInCharge(Treasurer)"
        Me.dgvClStatusID.Name = "dgvClStatusID"
        Me.dgvClStatusID.ReadOnly = True
        Me.dgvClStatusID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvClStatusID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvClStatusID.ValueMember = "StatusID"
        Me.dgvClStatusID.Width = 150
        '
        'POItemsRequestStatusBindingSource3
        '
        Me.POItemsRequestStatusBindingSource3.DataMember = "POItemsRequestStatus"
        Me.POItemsRequestStatusBindingSource3.DataSource = Me.MyDataSet
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "ClearedByID"
        Me.DataGridViewTextBoxColumn24.HeaderText = "ClearedByID"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.Visible = False
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "ClearedNote"
        Me.DataGridViewTextBoxColumn25.HeaderText = "ClearedNote"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.Visible = False
        '
        'dgvAudStatusID
        '
        Me.dgvAudStatusID.DataPropertyName = "AuditedStatusID"
        Me.dgvAudStatusID.DataSource = Me.POItemsRequestStatusBindingSource4
        Me.dgvAudStatusID.DisplayMember = "Status"
        Me.dgvAudStatusID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvAudStatusID.HeaderText = "External"
        Me.dgvAudStatusID.Name = "dgvAudStatusID"
        Me.dgvAudStatusID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvAudStatusID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvAudStatusID.ValueMember = "StatusID"
        Me.dgvAudStatusID.Visible = False
        Me.dgvAudStatusID.Width = 110
        '
        'POItemsRequestStatusBindingSource4
        '
        Me.POItemsRequestStatusBindingSource4.DataMember = "POItemsRequestStatus"
        Me.POItemsRequestStatusBindingSource4.DataSource = Me.MyDataSet
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "AuditedByID"
        Me.DataGridViewTextBoxColumn27.HeaderText = "AuditedByID"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.Visible = False
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "AuditedNote"
        Me.DataGridViewTextBoxColumn28.HeaderText = "AuditedNote"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.Visible = False
        '
        'DataGridViewTextBoxColumn30
        '
        Me.DataGridViewTextBoxColumn30.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn30.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn30.Name = "DataGridViewTextBoxColumn30"
        Me.DataGridViewTextBoxColumn30.Visible = False
        '
        'POItemsRequestBindingSource
        '
        Me.POItemsRequestBindingSource.DataMember = "POItemsRequest"
        Me.POItemsRequestBindingSource.DataSource = Me.MyDataSet
        '
        'MyTabControl
        '
        Me.MyTabControl.Controls.Add(Me.ItemTabPage)
        Me.MyTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MyTabControl.Location = New System.Drawing.Point(0, 0)
        Me.MyTabControl.Name = "MyTabControl"
        Me.MyTabControl.SelectedIndex = 0
        Me.MyTabControl.Size = New System.Drawing.Size(1133, 227)
        Me.MyTabControl.TabIndex = 7
        '
        'ItemTabPage
        '
        Me.ItemTabPage.Controls.Add(Me.ItemDataGridView)
        Me.ItemTabPage.Location = New System.Drawing.Point(4, 22)
        Me.ItemTabPage.Name = "ItemTabPage"
        Me.ItemTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.ItemTabPage.Size = New System.Drawing.Size(1125, 201)
        Me.ItemTabPage.TabIndex = 0
        Me.ItemTabPage.Text = "Items && Services"
        Me.ItemTabPage.UseVisualStyleBackColor = True
        '
        'ItemDataGridView
        '
        Me.ItemDataGridView.AllowUserToAddRows = False
        Me.ItemDataGridView.AllowUserToDeleteRows = False
        Me.ItemDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ItemDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvPOStoreID, Me.IdgvSelect, Me.IdgvIssued, Me.dgvEmpID, Me.dgvInqID, Me.dgvItemID, Me.DialogJournalBSDataGridProject, Me.dgvActivity, Me.dgvItemtype, Me.dgridPurchaseDesc, Me.dgridQuantity, Me.dgvQuanRequested, Me.dgvQuantsIssued, Me.dgvReceive, Me.dgridPurchaseCost, Me.dgvTotal, Me.dgvCurrencyID, Me.dgvExchangeRate, Me.dgvStockInHand, Me.DialogJournalBSDataGridProjectID, Me.DialogJournalBSDataGridNodeLevel, Me.dgvDesc, Me.dgvActID})
        Me.ItemDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ItemDataGridView.Location = New System.Drawing.Point(3, 3)
        Me.ItemDataGridView.Name = "ItemDataGridView"
        Me.ItemDataGridView.RowHeadersVisible = False
        Me.ItemDataGridView.Size = New System.Drawing.Size(1119, 195)
        Me.ItemDataGridView.TabIndex = 6
        '
        'dgvPOStoreID
        '
        Me.dgvPOStoreID.HeaderText = "POStoreID"
        Me.dgvPOStoreID.Name = "dgvPOStoreID"
        Me.dgvPOStoreID.ReadOnly = True
        Me.dgvPOStoreID.Visible = False
        '
        'IdgvSelect
        '
        Me.IdgvSelect.HeaderText = "Select"
        Me.IdgvSelect.Name = "IdgvSelect"
        Me.IdgvSelect.Width = 50
        '
        'IdgvIssued
        '
        Me.IdgvIssued.HeaderText = "Issued"
        Me.IdgvIssued.Name = "IdgvIssued"
        Me.IdgvIssued.ReadOnly = True
        Me.IdgvIssued.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.IdgvIssued.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.IdgvIssued.Visible = False
        '
        'dgvEmpID
        '
        Me.dgvEmpID.HeaderText = "EmpID"
        Me.dgvEmpID.Name = "dgvEmpID"
        Me.dgvEmpID.ReadOnly = True
        Me.dgvEmpID.Visible = False
        '
        'dgvInqID
        '
        Me.dgvInqID.HeaderText = "InqID"
        Me.dgvInqID.Name = "dgvInqID"
        Me.dgvInqID.ReadOnly = True
        Me.dgvInqID.Visible = False
        '
        'dgvItemID
        '
        Me.dgvItemID.DataSource = Me.ItemsBindingSource
        Me.dgvItemID.DisplayMember = "ItemName"
        Me.dgvItemID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvItemID.HeaderText = "Item Name"
        Me.dgvItemID.Name = "dgvItemID"
        Me.dgvItemID.ReadOnly = True
        Me.dgvItemID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvItemID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvItemID.ValueMember = "ItemID"
        Me.dgvItemID.Visible = False
        Me.dgvItemID.Width = 150
        '
        'ItemsBindingSource
        '
        Me.ItemsBindingSource.DataMember = "Items"
        Me.ItemsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogJournalBSDataGridProject
        '
        Me.DialogJournalBSDataGridProject.HeaderText = "Programme"
        Me.DialogJournalBSDataGridProject.Name = "DialogJournalBSDataGridProject"
        Me.DialogJournalBSDataGridProject.ReadOnly = True
        Me.DialogJournalBSDataGridProject.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DialogJournalBSDataGridProject.Visible = False
        Me.DialogJournalBSDataGridProject.Width = 200
        '
        'dgvActivity
        '
        Me.dgvActivity.HeaderText = "Activity"
        Me.dgvActivity.Name = "dgvActivity"
        Me.dgvActivity.ReadOnly = True
        Me.dgvActivity.Visible = False
        Me.dgvActivity.Width = 200
        '
        'dgvItemtype
        '
        Me.dgvItemtype.DataSource = Me.ItemTypesBindingSource
        Me.dgvItemtype.DisplayMember = "ItemType"
        Me.dgvItemtype.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvItemtype.HeaderText = "Class"
        Me.dgvItemtype.Name = "dgvItemtype"
        Me.dgvItemtype.ReadOnly = True
        Me.dgvItemtype.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvItemtype.ValueMember = "ItemTypeID"
        Me.dgvItemtype.Visible = False
        '
        'ItemTypesBindingSource
        '
        Me.ItemTypesBindingSource.DataMember = "ItemTypes"
        Me.ItemTypesBindingSource.DataSource = Me.MyDataSet
        '
        'dgridPurchaseDesc
        '
        Me.dgridPurchaseDesc.HeaderText = "Item Request"
        Me.dgridPurchaseDesc.Name = "dgridPurchaseDesc"
        Me.dgridPurchaseDesc.ReadOnly = True
        Me.dgridPurchaseDesc.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgridPurchaseDesc.Width = 300
        '
        'dgridQuantity
        '
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0.00"
        Me.dgridQuantity.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgridQuantity.HeaderText = "Qty."
        Me.dgridQuantity.Name = "dgridQuantity"
        Me.dgridQuantity.ReadOnly = True
        Me.dgridQuantity.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgridQuantity.Width = 50
        '
        'dgvQuanRequested
        '
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = "0.00"
        Me.dgvQuanRequested.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvQuanRequested.HeaderText = "Qty Requstd."
        Me.dgvQuanRequested.Name = "dgvQuanRequested"
        Me.dgvQuanRequested.ReadOnly = True
        Me.dgvQuanRequested.Visible = False
        Me.dgvQuanRequested.Width = 120
        '
        'dgvQuantsIssued
        '
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0.00"
        Me.dgvQuantsIssued.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgvQuantsIssued.HeaderText = "Total Issued"
        Me.dgvQuantsIssued.Name = "dgvQuantsIssued"
        Me.dgvQuantsIssued.ReadOnly = True
        Me.dgvQuantsIssued.Visible = False
        '
        'dgvReceive
        '
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = "0.00"
        Me.dgvReceive.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgvReceive.HeaderText = "Issue"
        Me.dgvReceive.Name = "dgvReceive"
        Me.dgvReceive.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvReceive.Visible = False
        Me.dgvReceive.Width = 60
        '
        'dgridPurchaseCost
        '
        DataGridViewCellStyle8.Format = "N2"
        DataGridViewCellStyle8.NullValue = "0.00"
        Me.dgridPurchaseCost.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgridPurchaseCost.HeaderText = "Est Cost"
        Me.dgridPurchaseCost.Name = "dgridPurchaseCost"
        Me.dgridPurchaseCost.ReadOnly = True
        Me.dgridPurchaseCost.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'dgvTotal
        '
        DataGridViewCellStyle9.Format = "N2"
        DataGridViewCellStyle9.NullValue = "0.00"
        Me.dgvTotal.DefaultCellStyle = DataGridViewCellStyle9
        Me.dgvTotal.HeaderText = "Total Amount"
        Me.dgvTotal.Name = "dgvTotal"
        Me.dgvTotal.ReadOnly = True
        Me.dgvTotal.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvTotal.Width = 110
        '
        'dgvCurrencyID
        '
        Me.dgvCurrencyID.DataSource = Me.CurrencyBindingSource
        Me.dgvCurrencyID.DisplayMember = "Symbol"
        Me.dgvCurrencyID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgvCurrencyID.HeaderText = "Curr"
        Me.dgvCurrencyID.Name = "dgvCurrencyID"
        Me.dgvCurrencyID.ReadOnly = True
        Me.dgvCurrencyID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCurrencyID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvCurrencyID.ValueMember = "CurrencyID"
        Me.dgvCurrencyID.Visible = False
        Me.dgvCurrencyID.Width = 50
        '
        'CurrencyBindingSource
        '
        Me.CurrencyBindingSource.DataMember = "Currency"
        Me.CurrencyBindingSource.DataSource = Me.MyDataSet
        '
        'dgvExchangeRate
        '
        DataGridViewCellStyle10.Format = "N4"
        DataGridViewCellStyle10.NullValue = "0.0000"
        Me.dgvExchangeRate.DefaultCellStyle = DataGridViewCellStyle10
        Me.dgvExchangeRate.HeaderText = "ExchRate"
        Me.dgvExchangeRate.Name = "dgvExchangeRate"
        Me.dgvExchangeRate.ReadOnly = True
        Me.dgvExchangeRate.Visible = False
        '
        'dgvStockInHand
        '
        DataGridViewCellStyle11.Format = "N2"
        DataGridViewCellStyle11.NullValue = "0.00"
        Me.dgvStockInHand.DefaultCellStyle = DataGridViewCellStyle11
        Me.dgvStockInHand.HeaderText = "In-Hand"
        Me.dgvStockInHand.Name = "dgvStockInHand"
        Me.dgvStockInHand.ReadOnly = True
        Me.dgvStockInHand.Visible = False
        Me.dgvStockInHand.Width = 80
        '
        'DialogJournalBSDataGridProjectID
        '
        Me.DialogJournalBSDataGridProjectID.DataSource = Me.ProjectsBindingSource1
        Me.DialogJournalBSDataGridProjectID.HeaderText = "ProjectID"
        Me.DialogJournalBSDataGridProjectID.Name = "DialogJournalBSDataGridProjectID"
        Me.DialogJournalBSDataGridProjectID.ValueMember = "ProjectID"
        Me.DialogJournalBSDataGridProjectID.Visible = False
        '
        'ProjectsBindingSource1
        '
        Me.ProjectsBindingSource1.DataMember = "Projects"
        Me.ProjectsBindingSource1.DataSource = Me.MyDataSet
        '
        'DialogJournalBSDataGridNodeLevel
        '
        Me.DialogJournalBSDataGridNodeLevel.HeaderText = "LevelID"
        Me.DialogJournalBSDataGridNodeLevel.Name = "DialogJournalBSDataGridNodeLevel"
        Me.DialogJournalBSDataGridNodeLevel.ReadOnly = True
        Me.DialogJournalBSDataGridNodeLevel.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DialogJournalBSDataGridNodeLevel.Visible = False
        '
        'dgvDesc
        '
        Me.dgvDesc.HeaderText = "Desc"
        Me.dgvDesc.Name = "dgvDesc"
        Me.dgvDesc.ReadOnly = True
        Me.dgvDesc.Visible = False
        '
        'dgvActID
        '
        Me.dgvActID.HeaderText = "ACTID"
        Me.dgvActID.Name = "dgvActID"
        Me.dgvActID.ReadOnly = True
        Me.dgvActID.Visible = False
        '
        'EditButton
        '
        Me.EditButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.EditButton.Location = New System.Drawing.Point(8, 10)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(80, 52)
        Me.EditButton.TabIndex = 0
        Me.EditButton.Text = "Edit/View" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Approve" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.EditButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.SplitContainer2)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.PreviewReportBtn)
        Me.SplitContainer1.Panel2.Controls.Add(Me.DateDueDateTimePicker)
        Me.SplitContainer1.Panel2.Controls.Add(Me.DatedDateTimePicker)
        Me.SplitContainer1.Panel2.Controls.Add(Me.DelButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.TestRichTextBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.AllRadioButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.VehRadioButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.StoresRadioButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.PurchasesRadioButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer1.Panel2.Controls.Add(Me.EditButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.TextBox1)
        Me.SplitContainer1.Panel2.Controls.Add(Me.PONumberTextBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.AttachTextBox)
        Me.SplitContainer1.Size = New System.Drawing.Size(1236, 435)
        Me.SplitContainer1.SplitterDistance = 1137
        Me.SplitContainer1.TabIndex = 8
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.POItemsRequestDataGridView)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.SplitContainer3)
        Me.SplitContainer2.Size = New System.Drawing.Size(1133, 431)
        Me.SplitContainer2.SplitterDistance = 156
        Me.SplitContainer2.TabIndex = 0
        '
        'SplitContainer3
        '
        Me.SplitContainer3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer3.IsSplitterFixed = True
        Me.SplitContainer3.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer3.Name = "SplitContainer3"
        Me.SplitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer3.Panel1
        '
        Me.SplitContainer3.Panel1.Controls.Add(Me.MyTabControl)
        '
        'SplitContainer3.Panel2
        '
        Me.SplitContainer3.Panel2.Controls.Add(Me.MPESACheckBox)
        Me.SplitContainer3.Panel2.Controls.Add(Me.RefreshButton)
        Me.SplitContainer3.Panel2.Controls.Add(Me.SearchButton)
        Me.SplitContainer3.Panel2.Controls.Add(Me.SupplierComboBox)
        Me.SplitContainer3.Panel2.Controls.Add(Me.SupplierLabel)
        Me.SplitContainer3.Panel2.Controls.Add(Me.InquiryBtn)
        Me.SplitContainer3.Panel2.Controls.Add(Me.TotalAmtTextBox)
        Me.SplitContainer3.Size = New System.Drawing.Size(1133, 271)
        Me.SplitContainer3.SplitterDistance = 227
        Me.SplitContainer3.TabIndex = 8
        '
        'MPESACheckBox
        '
        Me.MPESACheckBox.AutoSize = True
        Me.MPESACheckBox.Location = New System.Drawing.Point(438, 14)
        Me.MPESACheckBox.Name = "MPESACheckBox"
        Me.MPESACheckBox.Size = New System.Drawing.Size(106, 17)
        Me.MPESACheckBox.TabIndex = 227
        Me.MPESACheckBox.Text = "MPESA Request"
        Me.MPESACheckBox.UseVisualStyleBackColor = True
        Me.MPESACheckBox.Visible = False
        '
        'RefreshButton
        '
        Me.RefreshButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RefreshButton.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.RefreshButton.Location = New System.Drawing.Point(851, 6)
        Me.RefreshButton.Name = "RefreshButton"
        Me.RefreshButton.Size = New System.Drawing.Size(136, 30)
        Me.RefreshButton.TabIndex = 226
        Me.RefreshButton.Text = "Refresh List"
        Me.RefreshButton.UseVisualStyleBackColor = False
        '
        'SearchButton
        '
        Me.SearchButton.Location = New System.Drawing.Point(349, 12)
        Me.SearchButton.Name = "SearchButton"
        Me.SearchButton.Size = New System.Drawing.Size(24, 22)
        Me.SearchButton.TabIndex = 224
        Me.SearchButton.UseVisualStyleBackColor = True
        Me.SearchButton.Visible = False
        '
        'SupplierComboBox
        '
        Me.SupplierComboBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.SupplierComboBox.FormattingEnabled = True
        Me.SupplierComboBox.Location = New System.Drawing.Point(101, 13)
        Me.SupplierComboBox.Name = "SupplierComboBox"
        Me.SupplierComboBox.Size = New System.Drawing.Size(248, 21)
        Me.SupplierComboBox.TabIndex = 11
        '
        'SupplierLabel
        '
        Me.SupplierLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.SupplierLabel.AutoSize = True
        Me.SupplierLabel.Location = New System.Drawing.Point(4, 16)
        Me.SupplierLabel.Name = "SupplierLabel"
        Me.SupplierLabel.Size = New System.Drawing.Size(98, 13)
        Me.SupplierLabel.TabIndex = 10
        Me.SupplierLabel.Text = "Select Department:"
        '
        'InquiryBtn
        '
        Me.InquiryBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.InquiryBtn.Location = New System.Drawing.Point(993, 6)
        Me.InquiryBtn.Name = "InquiryBtn"
        Me.InquiryBtn.Size = New System.Drawing.Size(136, 30)
        Me.InquiryBtn.TabIndex = 11
        Me.InquiryBtn.Text = "Issue PettyCash"
        Me.InquiryBtn.UseVisualStyleBackColor = True
        '
        'TotalAmtTextBox
        '
        Me.TotalAmtTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TotalAmtTextBox.Location = New System.Drawing.Point(1060, 12)
        Me.TotalAmtTextBox.Name = "TotalAmtTextBox"
        Me.TotalAmtTextBox.Size = New System.Drawing.Size(66, 20)
        Me.TotalAmtTextBox.TabIndex = 10
        Me.TotalAmtTextBox.Visible = False
        '
        'PreviewReportBtn
        '
        Me.PreviewReportBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PreviewReportBtn.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.PreviewReportBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.PreviewReportBtn.Location = New System.Drawing.Point(8, 91)
        Me.PreviewReportBtn.Name = "PreviewReportBtn"
        Me.PreviewReportBtn.Size = New System.Drawing.Size(80, 52)
        Me.PreviewReportBtn.TabIndex = 21
        Me.PreviewReportBtn.Text = "Preview" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Report"
        Me.PreviewReportBtn.UseVisualStyleBackColor = False
        '
        'DateDueDateTimePicker
        '
        Me.DateDueDateTimePicker.CustomFormat = "d-MMM-yyyy"
        Me.DateDueDateTimePicker.Enabled = False
        Me.DateDueDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateDueDateTimePicker.Location = New System.Drawing.Point(3, 131)
        Me.DateDueDateTimePicker.Name = "DateDueDateTimePicker"
        Me.DateDueDateTimePicker.Size = New System.Drawing.Size(80, 20)
        Me.DateDueDateTimePicker.TabIndex = 20
        Me.DateDueDateTimePicker.Visible = False
        '
        'DatedDateTimePicker
        '
        Me.DatedDateTimePicker.CustomFormat = "d-MMM-yyyy"
        Me.DatedDateTimePicker.Enabled = False
        Me.DatedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DatedDateTimePicker.Location = New System.Drawing.Point(3, 131)
        Me.DatedDateTimePicker.Name = "DatedDateTimePicker"
        Me.DatedDateTimePicker.Size = New System.Drawing.Size(80, 20)
        Me.DatedDateTimePicker.TabIndex = 19
        Me.DatedDateTimePicker.Visible = False
        '
        'DelButton
        '
        Me.DelButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DelButton.Location = New System.Drawing.Point(8, 398)
        Me.DelButton.Name = "DelButton"
        Me.DelButton.Size = New System.Drawing.Size(80, 23)
        Me.DelButton.TabIndex = 17
        Me.DelButton.Text = "Delete"
        Me.DelButton.UseVisualStyleBackColor = True
        '
        'TestRichTextBox
        '
        Me.TestRichTextBox.Location = New System.Drawing.Point(63, 405)
        Me.TestRichTextBox.Name = "TestRichTextBox"
        Me.TestRichTextBox.ReadOnly = True
        Me.TestRichTextBox.Size = New System.Drawing.Size(10, 10)
        Me.TestRichTextBox.TabIndex = 12
        Me.TestRichTextBox.Text = ""
        Me.TestRichTextBox.Visible = False
        '
        'AllRadioButton
        '
        Me.AllRadioButton.AutoSize = True
        Me.AllRadioButton.Checked = True
        Me.AllRadioButton.Location = New System.Drawing.Point(8, 68)
        Me.AllRadioButton.Name = "AllRadioButton"
        Me.AllRadioButton.Size = New System.Drawing.Size(36, 17)
        Me.AllRadioButton.TabIndex = 15
        Me.AllRadioButton.TabStop = True
        Me.AllRadioButton.Text = "All"
        Me.AllRadioButton.UseVisualStyleBackColor = True
        '
        'VehRadioButton
        '
        Me.VehRadioButton.AutoSize = True
        Me.VehRadioButton.Location = New System.Drawing.Point(8, 217)
        Me.VehRadioButton.Name = "VehRadioButton"
        Me.VehRadioButton.Size = New System.Drawing.Size(65, 17)
        Me.VehRadioButton.TabIndex = 14
        Me.VehRadioButton.Text = "Vehicles"
        Me.VehRadioButton.UseVisualStyleBackColor = True
        Me.VehRadioButton.Visible = False
        '
        'StoresRadioButton
        '
        Me.StoresRadioButton.AutoSize = True
        Me.StoresRadioButton.Location = New System.Drawing.Point(6, 194)
        Me.StoresRadioButton.Name = "StoresRadioButton"
        Me.StoresRadioButton.Size = New System.Drawing.Size(55, 17)
        Me.StoresRadioButton.TabIndex = 13
        Me.StoresRadioButton.Text = "Stores"
        Me.StoresRadioButton.UseVisualStyleBackColor = True
        Me.StoresRadioButton.Visible = False
        '
        'PurchasesRadioButton
        '
        Me.PurchasesRadioButton.AutoSize = True
        Me.PurchasesRadioButton.Location = New System.Drawing.Point(6, 171)
        Me.PurchasesRadioButton.Name = "PurchasesRadioButton"
        Me.PurchasesRadioButton.Size = New System.Drawing.Size(82, 17)
        Me.PurchasesRadioButton.TabIndex = 7
        Me.PurchasesRadioButton.Text = "Requisitions"
        Me.PurchasesRadioButton.UseVisualStyleBackColor = True
        Me.PurchasesRadioButton.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(8, 369)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(80, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Close"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(45, 400)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(34, 20)
        Me.TextBox1.TabIndex = 12
        Me.TextBox1.Visible = False
        '
        'PONumberTextBox
        '
        Me.PONumberTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PONumberTextBox.Enabled = False
        Me.PONumberTextBox.Location = New System.Drawing.Point(20, 400)
        Me.PONumberTextBox.Name = "PONumberTextBox"
        Me.PONumberTextBox.ReadOnly = True
        Me.PONumberTextBox.Size = New System.Drawing.Size(68, 20)
        Me.PONumberTextBox.TabIndex = 18
        '
        'AttachTextBox
        '
        Me.AttachTextBox.Location = New System.Drawing.Point(69, 371)
        Me.AttachTextBox.Name = "AttachTextBox"
        Me.AttachTextBox.ReadOnly = True
        Me.AttachTextBox.Size = New System.Drawing.Size(10, 20)
        Me.AttachTextBox.TabIndex = 16
        Me.AttachTextBox.Visible = False
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource1
        '
        Me.EmployeeBindingSource1.DataMember = "Employee"
        Me.EmployeeBindingSource1.DataSource = Me.MyDataSet
        '
        'FromLocationsBindingSource
        '
        Me.FromLocationsBindingSource.DataMember = "Locations"
        Me.FromLocationsBindingSource.DataSource = Me.MyDataSet
        '
        'LocationsBindingSource
        '
        Me.LocationsBindingSource.DataMember = "Locations"
        Me.LocationsBindingSource.DataSource = Me.MyDataSet
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'ItemsBindingSource1
        '
        Me.ItemsBindingSource1.DataMember = "Items"
        Me.ItemsBindingSource1.DataSource = Me.MyDataSet
        '
        'InquiryEmployeeBindingSource
        '
        Me.InquiryEmployeeBindingSource.DataMember = "Employee"
        Me.InquiryEmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'ProjectsBindingSource
        '
        Me.ProjectsBindingSource.DataMember = "Projects"
        Me.ProjectsBindingSource.DataSource = Me.MyDataSet
        '
        'POItemsRequestTableAdapter
        '
        Me.POItemsRequestTableAdapter.ClearBeforeFill = True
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
        Me.TableAdapterManager.EmployeeTableAdapter = Me.EmployeeTableAdapter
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
        Me.TableAdapterManager.POItemsRequestTableAdapter = Me.POItemsRequestTableAdapter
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
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'ProjectsTableAdapter
        '
        Me.ProjectsTableAdapter.ClearBeforeFill = True
        '
        'POItemsRequestBindingSource1
        '
        Me.POItemsRequestBindingSource1.DataMember = "POItemsRequest"
        Me.POItemsRequestBindingSource1.DataSource = Me.MyDataSet
        '
        'POItemsRequestStatusTableAdapter
        '
        Me.POItemsRequestStatusTableAdapter.ClearBeforeFill = True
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
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'ItemTypesTableAdapter
        '
        Me.ItemTypesTableAdapter.ClearBeforeFill = True
        '
        'CurrencyTableAdapter
        '
        Me.CurrencyTableAdapter.ClearBeforeFill = True
        '
        'StockBindingSource
        '
        Me.StockBindingSource.DataMember = "Stock"
        Me.StockBindingSource.DataSource = Me.MyDataSet
        '
        'StockTableAdapter
        '
        Me.StockTableAdapter.ClearBeforeFill = True
        '
        'PORequestTypeTableAdapter
        '
        Me.PORequestTypeTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'LocationsTableAdapter
        '
        Me.LocationsTableAdapter.ClearBeforeFill = True
        '
        'RequestsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1236, 435)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "RequestsList"
        Me.Text = "List of Requisitions"
        CType(Me.POItemsRequestDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PORequestTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestStatusBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestStatusBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestStatusBindingSource3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestStatusBindingSource4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MyTabControl.ResumeLayout(False)
        Me.ItemTabPage.ResumeLayout(False)
        CType(Me.ItemDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer3.Panel1.ResumeLayout(False)
        Me.SplitContainer3.Panel2.ResumeLayout(False)
        Me.SplitContainer3.Panel2.PerformLayout()
        CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer3.ResumeLayout(False)
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FromLocationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LocationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.InquiryEmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents POItemsRequestBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestTableAdapter As ChurchManagement.MainDataSetTableAdapters.POItemsRequestTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents POItemsRequestDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents EmployeeTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectsTableAdapter As ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter
    Friend WithEvents InquiryEmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestStatusTableAdapter As ChurchManagement.MainDataSetTableAdapters.POItemsRequestStatusTableAdapter
    Friend WithEvents POItemsRequestStatusBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestStatusBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestStatusBindingSource3 As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestStatusBindingSource4 As System.Windows.Forms.BindingSource
    Friend WithEvents ItemDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ActivityBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ActivityTableAdapter As ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter
    Friend WithEvents ItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents ItemTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemTypesTableAdapter As ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents ProjectsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents StockBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents StockTableAdapter As ChurchManagement.MainDataSetTableAdapters.StockTableAdapter
    Friend WithEvents MyTabControl As System.Windows.Forms.TabControl
    Friend WithEvents ItemTabPage As System.Windows.Forms.TabPage
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents TotalAmtTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents SplitContainer3 As System.Windows.Forms.SplitContainer
    Friend WithEvents VehRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents StoresRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PurchasesRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents SupplierLabel As System.Windows.Forms.Label
    Friend WithEvents SupplierComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PORequestTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PORequestTypeTableAdapter As ChurchManagement.MainDataSetTableAdapters.PORequestTypeTableAdapter
    Friend WithEvents AllRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ItemsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents TestRichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents AttachTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents DelButton As System.Windows.Forms.Button
    Friend WithEvents FromLocationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LocationsTableAdapter As ChurchManagement.MainDataSetTableAdapters.LocationsTableAdapter
    Friend WithEvents LocationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SearchButton As System.Windows.Forms.Button
    Friend WithEvents PONumberTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateDueDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents RefreshButton As System.Windows.Forms.Button
    Friend WithEvents dgvTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InquiryBtn As System.Windows.Forms.Button
    Friend WithEvents MPESACheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents EmployeeBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents dgvPOrequestID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRequestTypeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvPONumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRequestEmployeeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvEmployeeName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRequestDepartID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvDepartmentName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTotalAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvUsersID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRequested As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRequired As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvIssued As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgvPOCreated As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn3 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn4 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn5 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn6 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn7 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvCStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvApStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvAuStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvClStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvAudStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn30 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvPOStoreID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IdgvSelect As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents IdgvIssued As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgvEmpID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvInqID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvItemID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DialogJournalBSDataGridProject As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvActivity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvItemtype As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgridPurchaseDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvQuanRequested As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvQuantsIssued As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvReceive As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridPurchaseCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTotal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvCurrencyID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgvExchangeRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvStockInHand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DialogJournalBSDataGridProjectID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DialogJournalBSDataGridNodeLevel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvActID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PreviewReportBtn As System.Windows.Forms.Button
End Class
