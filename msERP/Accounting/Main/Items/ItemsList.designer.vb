<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ItemsList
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
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ItemsList))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.ItemsDataGridView = New System.Windows.Forms.DataGridView()
        Me.ItemsDataGridItemID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridItemTypeID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ItemsDataGridItemName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridPurchaseDesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvItemCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridSalesDesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridSubItem = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ItemsDataGridParentItemID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridCost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridCOGSAcID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridPurchaseTaxID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridPrefSellerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridSalePrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridIncAcID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsDataGridSaleTaxID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridAssetAcID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsDataGridIncVAT = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ItemsDataGridOnHand = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridOnOrder = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridTotalValue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridValuationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridMin = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridMax = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridDepositedTo = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ItemsDataGridBankAcID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridSubContracted = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ItemsDataGridInactive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ItemsDataGridItemGroup = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ItemsDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AssetDetailsButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.ItemTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.ItemGroupBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemGroupTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemGroupTableAdapter()
        Me.AssetRegisterBtn = New System.Windows.Forms.Button()
        Me.Panel2.SuspendLayout()
        CType(Me.ItemsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.ItemGroupBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.ItemsDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(824, 416)
        Me.Panel2.TabIndex = 0
        '
        'ItemsDataGridView
        '
        Me.ItemsDataGridView.AllowUserToAddRows = False
        Me.ItemsDataGridView.AllowUserToDeleteRows = False
        Me.ItemsDataGridView.AllowUserToOrderColumns = True
        Me.ItemsDataGridView.AutoGenerateColumns = False
        Me.ItemsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ItemsDataGridItemID, Me.ItemsDataGridItemTypeID, Me.ItemsDataGridItemName, Me.ItemsDataGridPurchaseDesc, Me.dgvItemCode, Me.ItemsDataGridSalesDesc, Me.ItemsDataGridSubItem, Me.ItemsDataGridParentItemID, Me.ItemsDataGridCost, Me.ItemsDataGridCOGSAcID, Me.ItemsDataGridPurchaseTaxID, Me.ItemsDataGridPrefSellerID, Me.ItemsDataGridSalePrice, Me.ItemsDataGridIncAcID, Me.ItemsDataGridSaleTaxID, Me.ItemsDataGridAssetAcID, Me.ItemsDataGridIncVAT, Me.ItemsDataGridOnHand, Me.ItemsDataGridOnOrder, Me.ItemsDataGridTotalValue, Me.ItemsDataGridValuationID, Me.ItemsDataGridMin, Me.ItemsDataGridMax, Me.ItemsDataGridPymtMethodID, Me.ItemsDataGridDepositedTo, Me.ItemsDataGridBankAcID, Me.ItemsDataGridSubContracted, Me.ItemsDataGridInactive, Me.ItemsDataGridItemGroup, Me.ItemsDataGridLastUpdated})
        Me.ItemsDataGridView.DataSource = Me.ItemsBindingSource
        Me.ItemsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ItemsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.ItemsDataGridView.Name = "ItemsDataGridView"
        Me.ItemsDataGridView.ReadOnly = True
        Me.ItemsDataGridView.RowHeadersVisible = False
        Me.ItemsDataGridView.Size = New System.Drawing.Size(820, 412)
        Me.ItemsDataGridView.TabIndex = 0
        '
        'ItemsDataGridItemID
        '
        Me.ItemsDataGridItemID.DataPropertyName = "ItemID"
        Me.ItemsDataGridItemID.HeaderText = "ItemID"
        Me.ItemsDataGridItemID.Name = "ItemsDataGridItemID"
        Me.ItemsDataGridItemID.ReadOnly = True
        Me.ItemsDataGridItemID.Visible = False
        '
        'ItemsDataGridItemTypeID
        '
        Me.ItemsDataGridItemTypeID.DataPropertyName = "ItemTypeID"
        Me.ItemsDataGridItemTypeID.DataSource = Me.ItemTypesBindingSource
        Me.ItemsDataGridItemTypeID.DisplayMember = "ItemType"
        Me.ItemsDataGridItemTypeID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ItemsDataGridItemTypeID.HeaderText = "Item-Type"
        Me.ItemsDataGridItemTypeID.Name = "ItemsDataGridItemTypeID"
        Me.ItemsDataGridItemTypeID.ReadOnly = True
        Me.ItemsDataGridItemTypeID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemsDataGridItemTypeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ItemsDataGridItemTypeID.ValueMember = "ItemTypeID"
        Me.ItemsDataGridItemTypeID.Visible = False
        '
        'ItemTypesBindingSource
        '
        Me.ItemTypesBindingSource.DataMember = "ItemTypes"
        Me.ItemTypesBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ItemsDataGridItemName
        '
        Me.ItemsDataGridItemName.DataPropertyName = "ItemName"
        Me.ItemsDataGridItemName.HeaderText = "Collections / Items/ Asset Name"
        Me.ItemsDataGridItemName.Name = "ItemsDataGridItemName"
        Me.ItemsDataGridItemName.ReadOnly = True
        Me.ItemsDataGridItemName.Width = 250
        '
        'ItemsDataGridPurchaseDesc
        '
        Me.ItemsDataGridPurchaseDesc.DataPropertyName = "PurchaseDesc"
        Me.ItemsDataGridPurchaseDesc.HeaderText = "Purchase Desc"
        Me.ItemsDataGridPurchaseDesc.Name = "ItemsDataGridPurchaseDesc"
        Me.ItemsDataGridPurchaseDesc.ReadOnly = True
        Me.ItemsDataGridPurchaseDesc.Visible = False
        '
        'dgvItemCode
        '
        Me.dgvItemCode.DataPropertyName = "ItemCode"
        Me.dgvItemCode.HeaderText = "ShortCode"
        Me.dgvItemCode.Name = "dgvItemCode"
        Me.dgvItemCode.ReadOnly = True
        Me.dgvItemCode.Width = 150
        '
        'ItemsDataGridSalesDesc
        '
        Me.ItemsDataGridSalesDesc.DataPropertyName = "SalesDesc"
        Me.ItemsDataGridSalesDesc.HeaderText = "Description"
        Me.ItemsDataGridSalesDesc.Name = "ItemsDataGridSalesDesc"
        Me.ItemsDataGridSalesDesc.ReadOnly = True
        Me.ItemsDataGridSalesDesc.Width = 200
        '
        'ItemsDataGridSubItem
        '
        Me.ItemsDataGridSubItem.DataPropertyName = "SubItem"
        Me.ItemsDataGridSubItem.HeaderText = "Sub-Item"
        Me.ItemsDataGridSubItem.Name = "ItemsDataGridSubItem"
        Me.ItemsDataGridSubItem.ReadOnly = True
        Me.ItemsDataGridSubItem.Visible = False
        '
        'ItemsDataGridParentItemID
        '
        Me.ItemsDataGridParentItemID.DataPropertyName = "ParentItemID"
        DataGridViewCellStyle1.NullValue = "0"
        Me.ItemsDataGridParentItemID.DefaultCellStyle = DataGridViewCellStyle1
        Me.ItemsDataGridParentItemID.HeaderText = "ParentItemID"
        Me.ItemsDataGridParentItemID.Name = "ItemsDataGridParentItemID"
        Me.ItemsDataGridParentItemID.ReadOnly = True
        Me.ItemsDataGridParentItemID.Visible = False
        '
        'ItemsDataGridCost
        '
        Me.ItemsDataGridCost.DataPropertyName = "Cost"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0.00"
        Me.ItemsDataGridCost.DefaultCellStyle = DataGridViewCellStyle2
        Me.ItemsDataGridCost.HeaderText = "Cost Amount"
        Me.ItemsDataGridCost.Name = "ItemsDataGridCost"
        Me.ItemsDataGridCost.ReadOnly = True
        '
        'ItemsDataGridCOGSAcID
        '
        Me.ItemsDataGridCOGSAcID.DataPropertyName = "COGSAcID"
        DataGridViewCellStyle3.NullValue = "0"
        Me.ItemsDataGridCOGSAcID.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemsDataGridCOGSAcID.HeaderText = "COGSAcID"
        Me.ItemsDataGridCOGSAcID.Name = "ItemsDataGridCOGSAcID"
        Me.ItemsDataGridCOGSAcID.ReadOnly = True
        Me.ItemsDataGridCOGSAcID.Visible = False
        '
        'ItemsDataGridPurchaseTaxID
        '
        Me.ItemsDataGridPurchaseTaxID.DataPropertyName = "PurchaseTaxID"
        DataGridViewCellStyle4.NullValue = "0"
        Me.ItemsDataGridPurchaseTaxID.DefaultCellStyle = DataGridViewCellStyle4
        Me.ItemsDataGridPurchaseTaxID.HeaderText = "PurchaseTaxID"
        Me.ItemsDataGridPurchaseTaxID.Name = "ItemsDataGridPurchaseTaxID"
        Me.ItemsDataGridPurchaseTaxID.ReadOnly = True
        Me.ItemsDataGridPurchaseTaxID.Visible = False
        '
        'ItemsDataGridPrefSellerID
        '
        Me.ItemsDataGridPrefSellerID.DataPropertyName = "PrefSellerID"
        DataGridViewCellStyle5.NullValue = "0"
        Me.ItemsDataGridPrefSellerID.DefaultCellStyle = DataGridViewCellStyle5
        Me.ItemsDataGridPrefSellerID.HeaderText = "PrefSellerID"
        Me.ItemsDataGridPrefSellerID.Name = "ItemsDataGridPrefSellerID"
        Me.ItemsDataGridPrefSellerID.ReadOnly = True
        Me.ItemsDataGridPrefSellerID.Visible = False
        '
        'ItemsDataGridSalePrice
        '
        Me.ItemsDataGridSalePrice.DataPropertyName = "SalePrice"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0.00"
        Me.ItemsDataGridSalePrice.DefaultCellStyle = DataGridViewCellStyle6
        Me.ItemsDataGridSalePrice.HeaderText = "Amount"
        Me.ItemsDataGridSalePrice.Name = "ItemsDataGridSalePrice"
        Me.ItemsDataGridSalePrice.ReadOnly = True
        '
        'ItemsDataGridIncAcID
        '
        Me.ItemsDataGridIncAcID.DataPropertyName = "IncAcID"
        Me.ItemsDataGridIncAcID.DataSource = Me.AccountsBindingSource
        DataGridViewCellStyle7.NullValue = "0"
        Me.ItemsDataGridIncAcID.DefaultCellStyle = DataGridViewCellStyle7
        Me.ItemsDataGridIncAcID.DisplayMember = "Account"
        Me.ItemsDataGridIncAcID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ItemsDataGridIncAcID.HeaderText = "Collections Ac"
        Me.ItemsDataGridIncAcID.Name = "ItemsDataGridIncAcID"
        Me.ItemsDataGridIncAcID.ReadOnly = True
        Me.ItemsDataGridIncAcID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemsDataGridIncAcID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ItemsDataGridIncAcID.ValueMember = "AccountID"
        Me.ItemsDataGridIncAcID.Visible = False
        Me.ItemsDataGridIncAcID.Width = 120
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'ItemsDataGridSaleTaxID
        '
        Me.ItemsDataGridSaleTaxID.DataPropertyName = "SaleTaxID"
        DataGridViewCellStyle8.NullValue = "0"
        Me.ItemsDataGridSaleTaxID.DefaultCellStyle = DataGridViewCellStyle8
        Me.ItemsDataGridSaleTaxID.HeaderText = "SaleTaxID"
        Me.ItemsDataGridSaleTaxID.Name = "ItemsDataGridSaleTaxID"
        Me.ItemsDataGridSaleTaxID.ReadOnly = True
        Me.ItemsDataGridSaleTaxID.Visible = False
        '
        'ItemsDataGridAssetAcID
        '
        Me.ItemsDataGridAssetAcID.DataPropertyName = "AssetAcID"
        Me.ItemsDataGridAssetAcID.DataSource = Me.AccountsBindingSource1
        DataGridViewCellStyle9.NullValue = "0"
        Me.ItemsDataGridAssetAcID.DefaultCellStyle = DataGridViewCellStyle9
        Me.ItemsDataGridAssetAcID.DisplayMember = "Account"
        Me.ItemsDataGridAssetAcID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ItemsDataGridAssetAcID.HeaderText = "Asset Ac"
        Me.ItemsDataGridAssetAcID.Name = "ItemsDataGridAssetAcID"
        Me.ItemsDataGridAssetAcID.ReadOnly = True
        Me.ItemsDataGridAssetAcID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemsDataGridAssetAcID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ItemsDataGridAssetAcID.ValueMember = "AccountID"
        Me.ItemsDataGridAssetAcID.Visible = False
        '
        'AccountsBindingSource1
        '
        Me.AccountsBindingSource1.DataMember = "Accounts"
        Me.AccountsBindingSource1.DataSource = Me.MyDataSet
        '
        'ItemsDataGridIncVAT
        '
        Me.ItemsDataGridIncVAT.DataPropertyName = "InclVAT"
        Me.ItemsDataGridIncVAT.HeaderText = "InclVAT"
        Me.ItemsDataGridIncVAT.Name = "ItemsDataGridIncVAT"
        Me.ItemsDataGridIncVAT.ReadOnly = True
        Me.ItemsDataGridIncVAT.Visible = False
        '
        'ItemsDataGridOnHand
        '
        Me.ItemsDataGridOnHand.DataPropertyName = "OnHand"
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.Format = "N2"
        DataGridViewCellStyle10.NullValue = "0.00"
        Me.ItemsDataGridOnHand.DefaultCellStyle = DataGridViewCellStyle10
        Me.ItemsDataGridOnHand.HeaderText = "OnHand"
        Me.ItemsDataGridOnHand.Name = "ItemsDataGridOnHand"
        Me.ItemsDataGridOnHand.ReadOnly = True
        Me.ItemsDataGridOnHand.Visible = False
        '
        'ItemsDataGridOnOrder
        '
        Me.ItemsDataGridOnOrder.DataPropertyName = "OnOrder"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle11.Format = "N2"
        DataGridViewCellStyle11.NullValue = "0.00"
        Me.ItemsDataGridOnOrder.DefaultCellStyle = DataGridViewCellStyle11
        Me.ItemsDataGridOnOrder.HeaderText = "OnOrder"
        Me.ItemsDataGridOnOrder.Name = "ItemsDataGridOnOrder"
        Me.ItemsDataGridOnOrder.ReadOnly = True
        Me.ItemsDataGridOnOrder.Visible = False
        '
        'ItemsDataGridTotalValue
        '
        Me.ItemsDataGridTotalValue.DataPropertyName = "TotalValue"
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle12.Format = "N2"
        DataGridViewCellStyle12.NullValue = "0.00"
        Me.ItemsDataGridTotalValue.DefaultCellStyle = DataGridViewCellStyle12
        Me.ItemsDataGridTotalValue.HeaderText = "TotalValue"
        Me.ItemsDataGridTotalValue.Name = "ItemsDataGridTotalValue"
        Me.ItemsDataGridTotalValue.ReadOnly = True
        Me.ItemsDataGridTotalValue.Visible = False
        '
        'ItemsDataGridValuationID
        '
        Me.ItemsDataGridValuationID.DataPropertyName = "ValuationID"
        DataGridViewCellStyle13.NullValue = "0"
        Me.ItemsDataGridValuationID.DefaultCellStyle = DataGridViewCellStyle13
        Me.ItemsDataGridValuationID.HeaderText = "ValuationID"
        Me.ItemsDataGridValuationID.Name = "ItemsDataGridValuationID"
        Me.ItemsDataGridValuationID.ReadOnly = True
        Me.ItemsDataGridValuationID.Visible = False
        '
        'ItemsDataGridMin
        '
        Me.ItemsDataGridMin.DataPropertyName = "Min"
        Me.ItemsDataGridMin.HeaderText = "Min"
        Me.ItemsDataGridMin.Name = "ItemsDataGridMin"
        Me.ItemsDataGridMin.ReadOnly = True
        Me.ItemsDataGridMin.Visible = False
        '
        'ItemsDataGridMax
        '
        Me.ItemsDataGridMax.DataPropertyName = "Max"
        Me.ItemsDataGridMax.HeaderText = "Max"
        Me.ItemsDataGridMax.Name = "ItemsDataGridMax"
        Me.ItemsDataGridMax.ReadOnly = True
        Me.ItemsDataGridMax.Visible = False
        '
        'ItemsDataGridPymtMethodID
        '
        Me.ItemsDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        DataGridViewCellStyle14.NullValue = "0"
        Me.ItemsDataGridPymtMethodID.DefaultCellStyle = DataGridViewCellStyle14
        Me.ItemsDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.ItemsDataGridPymtMethodID.Name = "ItemsDataGridPymtMethodID"
        Me.ItemsDataGridPymtMethodID.ReadOnly = True
        Me.ItemsDataGridPymtMethodID.Visible = False
        '
        'ItemsDataGridDepositedTo
        '
        Me.ItemsDataGridDepositedTo.DataPropertyName = "DepositedTo"
        Me.ItemsDataGridDepositedTo.HeaderText = "DepositedTo"
        Me.ItemsDataGridDepositedTo.Name = "ItemsDataGridDepositedTo"
        Me.ItemsDataGridDepositedTo.ReadOnly = True
        Me.ItemsDataGridDepositedTo.Visible = False
        '
        'ItemsDataGridBankAcID
        '
        Me.ItemsDataGridBankAcID.DataPropertyName = "BankAcID"
        DataGridViewCellStyle15.NullValue = "0"
        Me.ItemsDataGridBankAcID.DefaultCellStyle = DataGridViewCellStyle15
        Me.ItemsDataGridBankAcID.HeaderText = "BankAcID"
        Me.ItemsDataGridBankAcID.Name = "ItemsDataGridBankAcID"
        Me.ItemsDataGridBankAcID.ReadOnly = True
        Me.ItemsDataGridBankAcID.Visible = False
        '
        'ItemsDataGridSubContracted
        '
        Me.ItemsDataGridSubContracted.DataPropertyName = "SubContracted"
        Me.ItemsDataGridSubContracted.HeaderText = "Sub-Contracted"
        Me.ItemsDataGridSubContracted.Name = "ItemsDataGridSubContracted"
        Me.ItemsDataGridSubContracted.ReadOnly = True
        Me.ItemsDataGridSubContracted.Visible = False
        '
        'ItemsDataGridInactive
        '
        Me.ItemsDataGridInactive.DataPropertyName = "InActive"
        Me.ItemsDataGridInactive.HeaderText = "InActive"
        Me.ItemsDataGridInactive.Name = "ItemsDataGridInactive"
        Me.ItemsDataGridInactive.ReadOnly = True
        Me.ItemsDataGridInactive.Visible = False
        '
        'ItemsDataGridItemGroup
        '
        Me.ItemsDataGridItemGroup.DataPropertyName = "ItemGroup"
        Me.ItemsDataGridItemGroup.HeaderText = "ItemGroup"
        Me.ItemsDataGridItemGroup.Name = "ItemsDataGridItemGroup"
        Me.ItemsDataGridItemGroup.ReadOnly = True
        Me.ItemsDataGridItemGroup.Visible = False
        '
        'ItemsDataGridLastUpdated
        '
        Me.ItemsDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.ItemsDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.ItemsDataGridLastUpdated.Name = "ItemsDataGridLastUpdated"
        Me.ItemsDataGridLastUpdated.ReadOnly = True
        Me.ItemsDataGridLastUpdated.Visible = False
        '
        'ItemsBindingSource
        '
        Me.ItemsBindingSource.DataMember = "Items"
        Me.ItemsBindingSource.DataSource = Me.MyDataSet
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 416)
        Me.Panel1.TabIndex = 20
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.AssetRegisterBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AssetDetailsButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(94, 412)
        Me.SplitContainer2.SplitterDistance = 320
        Me.SplitContainer2.TabIndex = 0
        '
        'AssetDetailsButton
        '
        Me.AssetDetailsButton.BackColor = System.Drawing.Color.LightSeaGreen
        Me.AssetDetailsButton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.AssetDetailsButton.Location = New System.Drawing.Point(7, 99)
        Me.AssetDetailsButton.Name = "AssetDetailsButton"
        Me.AssetDetailsButton.Size = New System.Drawing.Size(75, 37)
        Me.AssetDetailsButton.TabIndex = 23
        Me.AssetDetailsButton.Text = "Asset" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Details"
        Me.AssetDetailsButton.UseVisualStyleBackColor = False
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
        Me.DeleteButton.Location = New System.Drawing.Point(7, 57)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'ItemTypesTableAdapter
        '
        Me.ItemTypesTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Size = New System.Drawing.Size(926, 416)
        Me.SplitContainer1.SplitterDistance = 824
        Me.SplitContainer1.TabIndex = 22
        '
        'ItemGroupBindingSource
        '
        Me.ItemGroupBindingSource.DataMember = "ItemGroup"
        Me.ItemGroupBindingSource.DataSource = Me.MyDataSet
        '
        'ItemGroupTableAdapter
        '
        Me.ItemGroupTableAdapter.ClearBeforeFill = True
        '
        'AssetRegisterBtn
        '
        Me.AssetRegisterBtn.BackColor = System.Drawing.Color.DodgerBlue
        Me.AssetRegisterBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.AssetRegisterBtn.Location = New System.Drawing.Point(7, 142)
        Me.AssetRegisterBtn.Name = "AssetRegisterBtn"
        Me.AssetRegisterBtn.Size = New System.Drawing.Size(75, 37)
        Me.AssetRegisterBtn.TabIndex = 24
        Me.AssetRegisterBtn.Text = "Assets Register"
        Me.AssetRegisterBtn.UseVisualStyleBackColor = False
        '
        'ItemsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(926, 416)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ItemsList"
        Me.Text = "Collection Items/ Items/ Assets List"
        Me.Panel2.ResumeLayout(False)
        CType(Me.ItemsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.ItemGroupBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents ItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents ItemsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ItemTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemTypesTableAdapter As MainDataSetTableAdapters.ItemTypesTableAdapter
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents AccountsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents ItemGroupBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemGroupTableAdapter As MainDataSetTableAdapters.ItemGroupTableAdapter
    Friend WithEvents AssetDetailsButton As System.Windows.Forms.Button
    Friend WithEvents ItemsDataGridItemID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridItemTypeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ItemsDataGridItemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridPurchaseDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvItemCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridSalesDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridSubItem As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ItemsDataGridParentItemID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridCOGSAcID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridPurchaseTaxID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridPrefSellerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridSalePrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridIncAcID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ItemsDataGridSaleTaxID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridAssetAcID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ItemsDataGridIncVAT As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ItemsDataGridOnHand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridOnOrder As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridTotalValue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridValuationID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridMin As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridMax As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridDepositedTo As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ItemsDataGridBankAcID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridSubContracted As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ItemsDataGridInactive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ItemsDataGridItemGroup As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ItemsDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AssetRegisterBtn As System.Windows.Forms.Button
End Class
