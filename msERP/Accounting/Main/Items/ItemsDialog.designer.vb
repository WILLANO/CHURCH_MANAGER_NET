<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ItemsDialog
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
        Dim DialogItemsValuationIDLabel As System.Windows.Forms.Label
        Dim DialogItemsOnOrderLabel As System.Windows.Forms.Label
        Dim DialogItemsAssetAcIDLabel As System.Windows.Forms.Label
        Dim DialogItemsOnHandLabel As System.Windows.Forms.Label
        Dim DialogItemsTotalValueLabel As System.Windows.Forms.Label
        Dim DialogItemsMinLabel As System.Windows.Forms.Label
        Dim DialogItemsMaxLabel As System.Windows.Forms.Label
        Dim DialogSalesDescLabel As System.Windows.Forms.Label
        Dim DialogItemsLastUpdatedLabel As System.Windows.Forms.Label
        Dim DialogItemsInActiveLabel As System.Windows.Forms.Label
        Dim DialogItemsItemIDLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ItemsDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.DialogItemsSalesTaxBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsBankAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsValuationMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsAssetAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsPurchaseTaxBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsItemInGroupBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsIncomeAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsCOGAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsPymtMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsParentItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsSupplierBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsItemGroupBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.ValuationMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ValuationMethodTableAdapter()
        Me.PymtMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PymtMethodTableAdapter()
        Me.ItemTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter()
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.ItemGroupTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemGroupTableAdapter()
        Me.OtherListsDialogItemsDisplayControlPanel = New System.Windows.Forms.SplitContainer()
        Me.OtherListsDialogItemsDisplayPanel = New System.Windows.Forms.Panel()
        Me.ItemCodeLabel = New System.Windows.Forms.Label()
        Me.ItemCodeTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsSubItemLabel = New System.Windows.Forms.Label()
        Me.DialogItemsItemNameLabel = New System.Windows.Forms.Label()
        Me.DialogItemsSubContractedLabel = New System.Windows.Forms.Label()
        Me.DialogItemsStockGroupBox = New System.Windows.Forms.GroupBox()
        Me.DialogItemsDepositedToLabel = New System.Windows.Forms.Label()
        Me.DialogItemsOnHandTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsMaxTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsMinTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsTotalValueTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsGrpItemGroupBox = New System.Windows.Forms.GroupBox()
        Me.DialogItemsItemGroupDataGridView = New System.Windows.Forms.DataGridView()
        Me.DialogItemsItemGroupDataGridItemGroupID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DialogItemsItemGroupDataGridGroupID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DialogItemsItemGroupDataGridItemInGroupID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DialogItemsItemGroupDataGridTax = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsItemGroupDataGridDescription = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsItemGroupDataGridQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DialogItemsItemGroupDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DialogItemsDepToLabel = New System.Windows.Forms.Label()
        Me.DialogItemsAddBankAcButton = New System.Windows.Forms.Button()
        Me.ValuationIDComboBox = New System.Windows.Forms.ComboBox()
        Me.ValuationMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BankAcIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsDepositedToCheckBox = New System.Windows.Forms.CheckBox()
        Me.DialogItemsOnOrderTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsAddAssetAcButton = New System.Windows.Forms.Button()
        Me.AssetActComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsDescButton = New System.Windows.Forms.Button()
        Me.DialogItemsSalesGroupBox = New System.Windows.Forms.GroupBox()
        Me.DialogItemsSalePriceTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsSaleTaxIDLabel = New System.Windows.Forms.Label()
        Me.DialogItemsIncAcIDLabel = New System.Windows.Forms.Label()
        Me.DialogItemsSalePriceLabel = New System.Windows.Forms.Label()
        Me.DialogItemsPymtMethodLabel = New System.Windows.Forms.Label()
        Me.PymtMethodIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsAddPymtButton = New System.Windows.Forms.Button()
        Me.DialogItemsAddSalesTaxButton = New System.Windows.Forms.Button()
        Me.SalesTaxComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsAddInAcButton = New System.Windows.Forms.Button()
        Me.IncActComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsSalesDescTextBox = New System.Windows.Forms.TextBox()
        Me.PercentTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsPurchaseGroupBox = New System.Windows.Forms.GroupBox()
        Me.CoAssetLabel = New System.Windows.Forms.Label()
        Me.CoAssetButton = New System.Windows.Forms.Button()
        Me.CoAssetComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsCostTextBox = New System.Windows.Forms.TextBox()
        Me.DialogItemsCOGSAcIDLabel = New System.Windows.Forms.Label()
        Me.DialogItemsPurchaseTaxIDLabel = New System.Windows.Forms.Label()
        Me.DialogItemscostlabel = New System.Windows.Forms.Label()
        Me.DialogItemsPrefSellerIDLabel = New System.Windows.Forms.Label()
        Me.DialogItemsPurchaseDescLabel = New System.Windows.Forms.Label()
        Me.DialogItemsAddPrefSellerButton = New System.Windows.Forms.Button()
        Me.PrefSellerIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsAddPurchaseTaxButton = New System.Windows.Forms.Button()
        Me.PurchaseTaxIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsAddCOGSButton = New System.Windows.Forms.Button()
        Me.COGSActComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsPurchaseDescTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DialogItemsItemTypeIDLabel = New System.Windows.Forms.Label()
        Me.ItemTypeComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsDescTextBox = New System.Windows.Forms.TextBox()
        Me.ParentItemIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DialogItemsSubContractedCheckBox = New System.Windows.Forms.CheckBox()
        Me.DialogItemsSubItemCheckBox = New System.Windows.Forms.CheckBox()
        Me.DialogItemsItemNameTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.DialogItemsSaveButton = New System.Windows.Forms.Button()
        Me.DialogItemsInclVATLabel = New System.Windows.Forms.Label()
        Me.DialogItemsInclVATCheckBox = New System.Windows.Forms.CheckBox()
        Me.DialogItemsItemIDTextBox = New System.Windows.Forms.TextBox()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.DialogItemsLastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DialogItemsInActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.DialogItemsCancelButton = New System.Windows.Forms.Button()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.LetterBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LetterTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LetterTableAdapter()
        Me.AssetDetailsButton = New System.Windows.Forms.Button()
        DialogItemsValuationIDLabel = New System.Windows.Forms.Label()
        DialogItemsOnOrderLabel = New System.Windows.Forms.Label()
        DialogItemsAssetAcIDLabel = New System.Windows.Forms.Label()
        DialogItemsOnHandLabel = New System.Windows.Forms.Label()
        DialogItemsTotalValueLabel = New System.Windows.Forms.Label()
        DialogItemsMinLabel = New System.Windows.Forms.Label()
        DialogItemsMaxLabel = New System.Windows.Forms.Label()
        DialogSalesDescLabel = New System.Windows.Forms.Label()
        DialogItemsLastUpdatedLabel = New System.Windows.Forms.Label()
        DialogItemsInActiveLabel = New System.Windows.Forms.Label()
        DialogItemsItemIDLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsSalesTaxBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsBankAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsAssetAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsPurchaseTaxBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsItemInGroupBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsIncomeAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsCOGAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsPymtMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsParentItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsSupplierBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsItemGroupBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OtherListsDialogItemsDisplayControlPanel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.OtherListsDialogItemsDisplayControlPanel.Panel1.SuspendLayout()
        Me.OtherListsDialogItemsDisplayControlPanel.Panel2.SuspendLayout()
        Me.OtherListsDialogItemsDisplayControlPanel.SuspendLayout()
        Me.OtherListsDialogItemsDisplayPanel.SuspendLayout()
        Me.DialogItemsStockGroupBox.SuspendLayout()
        Me.DialogItemsGrpItemGroupBox.SuspendLayout()
        CType(Me.DialogItemsItemGroupDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DialogItemsSalesGroupBox.SuspendLayout()
        Me.DialogItemsPurchaseGroupBox.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LetterBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DialogItemsValuationIDLabel
        '
        DialogItemsValuationIDLabel.AutoSize = True
        DialogItemsValuationIDLabel.Location = New System.Drawing.Point(6, 75)
        DialogItemsValuationIDLabel.Name = "DialogItemsValuationIDLabel"
        DialogItemsValuationIDLabel.Size = New System.Drawing.Size(93, 13)
        DialogItemsValuationIDLabel.TabIndex = 53
        DialogItemsValuationIDLabel.Text = "Valuation Method:"
        '
        'DialogItemsOnOrderLabel
        '
        DialogItemsOnOrderLabel.AutoSize = True
        DialogItemsOnOrderLabel.Location = New System.Drawing.Point(503, 19)
        DialogItemsOnOrderLabel.Name = "DialogItemsOnOrderLabel"
        DialogItemsOnOrderLabel.Size = New System.Drawing.Size(53, 13)
        DialogItemsOnOrderLabel.TabIndex = 52
        DialogItemsOnOrderLabel.Text = "On Order:"
        '
        'DialogItemsAssetAcIDLabel
        '
        DialogItemsAssetAcIDLabel.AutoSize = True
        DialogItemsAssetAcIDLabel.Location = New System.Drawing.Point(7, 18)
        DialogItemsAssetAcIDLabel.Name = "DialogItemsAssetAcIDLabel"
        DialogItemsAssetAcIDLabel.Size = New System.Drawing.Size(79, 13)
        DialogItemsAssetAcIDLabel.TabIndex = 26
        DialogItemsAssetAcIDLabel.Text = "Asset Account:"
        '
        'DialogItemsOnHandLabel
        '
        DialogItemsOnHandLabel.AutoSize = True
        DialogItemsOnHandLabel.Location = New System.Drawing.Point(346, 19)
        DialogItemsOnHandLabel.Name = "DialogItemsOnHandLabel"
        DialogItemsOnHandLabel.Size = New System.Drawing.Size(53, 13)
        DialogItemsOnHandLabel.TabIndex = 28
        DialogItemsOnHandLabel.Text = "On Hand:"
        '
        'DialogItemsTotalValueLabel
        '
        DialogItemsTotalValueLabel.AutoSize = True
        DialogItemsTotalValueLabel.Location = New System.Drawing.Point(6, 47)
        DialogItemsTotalValueLabel.Name = "DialogItemsTotalValueLabel"
        DialogItemsTotalValueLabel.Size = New System.Drawing.Size(64, 13)
        DialogItemsTotalValueLabel.TabIndex = 30
        DialogItemsTotalValueLabel.Text = "Total Value:"
        '
        'DialogItemsMinLabel
        '
        DialogItemsMinLabel.AutoSize = True
        DialogItemsMinLabel.Location = New System.Drawing.Point(346, 48)
        DialogItemsMinLabel.Name = "DialogItemsMinLabel"
        DialogItemsMinLabel.Size = New System.Drawing.Size(27, 13)
        DialogItemsMinLabel.TabIndex = 32
        DialogItemsMinLabel.Text = "Min:"
        '
        'DialogItemsMaxLabel
        '
        DialogItemsMaxLabel.AutoSize = True
        DialogItemsMaxLabel.Location = New System.Drawing.Point(511, 48)
        DialogItemsMaxLabel.Name = "DialogItemsMaxLabel"
        DialogItemsMaxLabel.Size = New System.Drawing.Size(30, 13)
        DialogItemsMaxLabel.TabIndex = 34
        DialogItemsMaxLabel.Text = "Max:"
        '
        'DialogSalesDescLabel
        '
        DialogSalesDescLabel.AutoSize = True
        DialogSalesDescLabel.Location = New System.Drawing.Point(7, 19)
        DialogSalesDescLabel.Name = "DialogSalesDescLabel"
        DialogSalesDescLabel.Size = New System.Drawing.Size(162, 13)
        DialogSalesDescLabel.TabIndex = 8
        DialogSalesDescLabel.Text = "Description on Sales documents:"
        '
        'DialogItemsLastUpdatedLabel
        '
        DialogItemsLastUpdatedLabel.AutoSize = True
        DialogItemsLastUpdatedLabel.Location = New System.Drawing.Point(2, 125)
        DialogItemsLastUpdatedLabel.Name = "DialogItemsLastUpdatedLabel"
        DialogItemsLastUpdatedLabel.Size = New System.Drawing.Size(65, 13)
        DialogItemsLastUpdatedLabel.TabIndex = 19
        DialogItemsLastUpdatedLabel.Text = "Last editted:"
        DialogItemsLastUpdatedLabel.Visible = False
        '
        'DialogItemsInActiveLabel
        '
        DialogItemsInActiveLabel.AutoSize = True
        DialogItemsInActiveLabel.Location = New System.Drawing.Point(9, 172)
        DialogItemsInActiveLabel.Name = "DialogItemsInActiveLabel"
        DialogItemsInActiveLabel.Size = New System.Drawing.Size(52, 13)
        DialogItemsInActiveLabel.TabIndex = 17
        DialogItemsInActiveLabel.Text = "In Active:"
        '
        'DialogItemsItemIDLabel
        '
        DialogItemsItemIDLabel.AutoSize = True
        DialogItemsItemIDLabel.Location = New System.Drawing.Point(17, 98)
        DialogItemsItemIDLabel.Name = "DialogItemsItemIDLabel"
        DialogItemsItemIDLabel.Size = New System.Drawing.Size(44, 13)
        DialogItemsItemIDLabel.TabIndex = 11
        DialogItemsItemIDLabel.Text = "Item ID:"
        DialogItemsItemIDLabel.Visible = False
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'DialogItemsSalesTaxBindingSource
        '
        Me.DialogItemsSalesTaxBindingSource.DataMember = "TaxCode"
        Me.DialogItemsSalesTaxBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsBankAcBindingSource
        '
        Me.DialogItemsBankAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsBankAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsValuationMethodBindingSource
        '
        Me.DialogItemsValuationMethodBindingSource.DataMember = "ValuationMethod"
        Me.DialogItemsValuationMethodBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsAssetAcBindingSource
        '
        Me.DialogItemsAssetAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsAssetAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsPurchaseTaxBindingSource
        '
        Me.DialogItemsPurchaseTaxBindingSource.DataMember = "TaxCode"
        Me.DialogItemsPurchaseTaxBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsBindingSource
        '
        Me.DialogItemsBindingSource.DataMember = "Items"
        Me.DialogItemsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsItemInGroupBindingSource
        '
        Me.DialogItemsItemInGroupBindingSource.DataMember = "Items"
        Me.DialogItemsItemInGroupBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsIncomeAcBindingSource
        '
        Me.DialogItemsIncomeAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsIncomeAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsCOGAcBindingSource
        '
        Me.DialogItemsCOGAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsCOGAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsPymtMethodBindingSource
        '
        Me.DialogItemsPymtMethodBindingSource.DataMember = "PymtMethod"
        Me.DialogItemsPymtMethodBindingSource.DataSource = Me.MyDataSet
        '
        'ItemTypesBindingSource
        '
        Me.ItemTypesBindingSource.DataMember = "ItemTypes"
        Me.ItemTypesBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsParentItemsBindingSource
        '
        Me.DialogItemsParentItemsBindingSource.DataMember = "Items"
        Me.DialogItemsParentItemsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsSupplierBindingSource
        '
        Me.DialogItemsSupplierBindingSource.DataMember = "Provider"
        Me.DialogItemsSupplierBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsItemGroupBindingSource
        '
        Me.DialogItemsItemGroupBindingSource.DataMember = "ItemGroup"
        Me.DialogItemsItemGroupBindingSource.DataSource = Me.MyDataSet
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'ValuationMethodTableAdapter
        '
        Me.ValuationMethodTableAdapter.ClearBeforeFill = True
        '
        'PymtMethodTableAdapter
        '
        Me.PymtMethodTableAdapter.ClearBeforeFill = True
        '
        'ItemTypesTableAdapter
        '
        Me.ItemTypesTableAdapter.ClearBeforeFill = True
        '
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
        '
        'ItemGroupTableAdapter
        '
        Me.ItemGroupTableAdapter.ClearBeforeFill = True
        '
        'OtherListsDialogItemsDisplayControlPanel
        '
        Me.OtherListsDialogItemsDisplayControlPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.OtherListsDialogItemsDisplayControlPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OtherListsDialogItemsDisplayControlPanel.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.OtherListsDialogItemsDisplayControlPanel.IsSplitterFixed = True
        Me.OtherListsDialogItemsDisplayControlPanel.Location = New System.Drawing.Point(0, 0)
        Me.OtherListsDialogItemsDisplayControlPanel.Name = "OtherListsDialogItemsDisplayControlPanel"
        '
        'OtherListsDialogItemsDisplayControlPanel.Panel1
        '
        Me.OtherListsDialogItemsDisplayControlPanel.Panel1.Controls.Add(Me.OtherListsDialogItemsDisplayPanel)
        '
        'OtherListsDialogItemsDisplayControlPanel.Panel2
        '
        Me.OtherListsDialogItemsDisplayControlPanel.Panel2.Controls.Add(Me.SplitContainer1)
        Me.OtherListsDialogItemsDisplayControlPanel.Size = New System.Drawing.Size(805, 633)
        Me.OtherListsDialogItemsDisplayControlPanel.SplitterDistance = 692
        Me.OtherListsDialogItemsDisplayControlPanel.TabIndex = 0
        '
        'OtherListsDialogItemsDisplayPanel
        '
        Me.OtherListsDialogItemsDisplayPanel.AutoScroll = True
        Me.OtherListsDialogItemsDisplayPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.ItemCodeLabel)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.ItemCodeTextBox)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsSubItemLabel)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsItemNameLabel)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsSubContractedLabel)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsStockGroupBox)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsDescButton)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsSalesGroupBox)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsPurchaseGroupBox)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.GroupBox1)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.ParentItemIDComboBox)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsSubContractedCheckBox)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsSubItemCheckBox)
        Me.OtherListsDialogItemsDisplayPanel.Controls.Add(Me.DialogItemsItemNameTextBox)
        Me.OtherListsDialogItemsDisplayPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OtherListsDialogItemsDisplayPanel.Location = New System.Drawing.Point(0, 0)
        Me.OtherListsDialogItemsDisplayPanel.Name = "OtherListsDialogItemsDisplayPanel"
        Me.OtherListsDialogItemsDisplayPanel.Size = New System.Drawing.Size(688, 629)
        Me.OtherListsDialogItemsDisplayPanel.TabIndex = 0
        '
        'ItemCodeLabel
        '
        Me.ItemCodeLabel.AutoSize = True
        Me.ItemCodeLabel.Location = New System.Drawing.Point(10, 95)
        Me.ItemCodeLabel.Name = "ItemCodeLabel"
        Me.ItemCodeLabel.Size = New System.Drawing.Size(58, 13)
        Me.ItemCodeLabel.TabIndex = 72
        Me.ItemCodeLabel.Text = "Item Code:"
        '
        'ItemCodeTextBox
        '
        Me.ItemCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "ItemCode", True))
        Me.ItemCodeTextBox.Location = New System.Drawing.Point(80, 92)
        Me.ItemCodeTextBox.MaxLength = 255
        Me.ItemCodeTextBox.Name = "ItemCodeTextBox"
        Me.ItemCodeTextBox.Size = New System.Drawing.Size(234, 20)
        Me.ItemCodeTextBox.TabIndex = 71
        '
        'DialogItemsSubItemLabel
        '
        Me.DialogItemsSubItemLabel.AutoSize = True
        Me.DialogItemsSubItemLabel.Location = New System.Drawing.Point(344, 70)
        Me.DialogItemsSubItemLabel.Name = "DialogItemsSubItemLabel"
        Me.DialogItemsSubItemLabel.Size = New System.Drawing.Size(64, 13)
        Me.DialogItemsSubItemLabel.TabIndex = 68
        Me.DialogItemsSubItemLabel.Text = "Sub Item of:"
        '
        'DialogItemsItemNameLabel
        '
        Me.DialogItemsItemNameLabel.AutoSize = True
        Me.DialogItemsItemNameLabel.Location = New System.Drawing.Point(10, 70)
        Me.DialogItemsItemNameLabel.Name = "DialogItemsItemNameLabel"
        Me.DialogItemsItemNameLabel.Size = New System.Drawing.Size(64, 13)
        Me.DialogItemsItemNameLabel.TabIndex = 67
        Me.DialogItemsItemNameLabel.Text = "Item Name :"
        '
        'DialogItemsSubContractedLabel
        '
        Me.DialogItemsSubContractedLabel.AutoSize = True
        Me.DialogItemsSubContractedLabel.Location = New System.Drawing.Point(341, 93)
        Me.DialogItemsSubContractedLabel.Name = "DialogItemsSubContractedLabel"
        Me.DialogItemsSubContractedLabel.Size = New System.Drawing.Size(301, 13)
        Me.DialogItemsSubContractedLabel.TabIndex = 66
        Me.DialogItemsSubContractedLabel.Text = "This service is performed by a sub-contractor, owner or partner"
        '
        'DialogItemsStockGroupBox
        '
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsDepositedToLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsOnHandTextBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsMaxTextBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsMinTextBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsTotalValueTextBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsGrpItemGroupBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsDepToLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsAddBankAcButton)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.ValuationIDComboBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.BankAcIDComboBox)
        Me.DialogItemsStockGroupBox.Controls.Add(DialogItemsValuationIDLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(DialogItemsOnOrderLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsDepositedToCheckBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsOnOrderTextBox)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.DialogItemsAddAssetAcButton)
        Me.DialogItemsStockGroupBox.Controls.Add(DialogItemsAssetAcIDLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(DialogItemsOnHandLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(DialogItemsTotalValueLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(DialogItemsMinLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(DialogItemsMaxLabel)
        Me.DialogItemsStockGroupBox.Controls.Add(Me.AssetActComboBox)
        Me.DialogItemsStockGroupBox.Location = New System.Drawing.Point(6, 315)
        Me.DialogItemsStockGroupBox.Name = "DialogItemsStockGroupBox"
        Me.DialogItemsStockGroupBox.Size = New System.Drawing.Size(668, 132)
        Me.DialogItemsStockGroupBox.TabIndex = 8
        Me.DialogItemsStockGroupBox.TabStop = False
        Me.DialogItemsStockGroupBox.Text = "Stock Information"
        '
        'DialogItemsDepositedToLabel
        '
        Me.DialogItemsDepositedToLabel.AutoSize = True
        Me.DialogItemsDepositedToLabel.Location = New System.Drawing.Point(348, 76)
        Me.DialogItemsDepositedToLabel.Name = "DialogItemsDepositedToLabel"
        Me.DialogItemsDepositedToLabel.Size = New System.Drawing.Size(74, 13)
        Me.DialogItemsDepositedToLabel.TabIndex = 58
        Me.DialogItemsDepositedToLabel.Text = "Deposited To:"
        Me.DialogItemsDepositedToLabel.Visible = False
        '
        'DialogItemsOnHandTextBox
        '
        Me.DialogItemsOnHandTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "OnHand", True))
        Me.DialogItemsOnHandTextBox.Location = New System.Drawing.Point(401, 16)
        Me.DialogItemsOnHandTextBox.Name = "DialogItemsOnHandTextBox"
        Me.DialogItemsOnHandTextBox.Size = New System.Drawing.Size(99, 20)
        Me.DialogItemsOnHandTextBox.TabIndex = 4
        Me.DialogItemsOnHandTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DialogItemsMaxTextBox
        '
        Me.DialogItemsMaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "Max", True))
        Me.DialogItemsMaxTextBox.Location = New System.Drawing.Point(561, 43)
        Me.DialogItemsMaxTextBox.Name = "DialogItemsMaxTextBox"
        Me.DialogItemsMaxTextBox.Size = New System.Drawing.Size(98, 20)
        Me.DialogItemsMaxTextBox.TabIndex = 7
        Me.DialogItemsMaxTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DialogItemsMinTextBox
        '
        Me.DialogItemsMinTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "Min", True))
        Me.DialogItemsMinTextBox.Location = New System.Drawing.Point(401, 43)
        Me.DialogItemsMinTextBox.Name = "DialogItemsMinTextBox"
        Me.DialogItemsMinTextBox.Size = New System.Drawing.Size(99, 20)
        Me.DialogItemsMinTextBox.TabIndex = 6
        Me.DialogItemsMinTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DialogItemsTotalValueTextBox
        '
        Me.DialogItemsTotalValueTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "TotalValue", True))
        Me.DialogItemsTotalValueTextBox.Location = New System.Drawing.Point(99, 44)
        Me.DialogItemsTotalValueTextBox.Name = "DialogItemsTotalValueTextBox"
        Me.DialogItemsTotalValueTextBox.Size = New System.Drawing.Size(219, 20)
        Me.DialogItemsTotalValueTextBox.TabIndex = 2
        Me.DialogItemsTotalValueTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DialogItemsGrpItemGroupBox
        '
        Me.DialogItemsGrpItemGroupBox.Controls.Add(Me.DialogItemsItemGroupDataGridView)
        Me.DialogItemsGrpItemGroupBox.Location = New System.Drawing.Point(0, 2)
        Me.DialogItemsGrpItemGroupBox.Name = "DialogItemsGrpItemGroupBox"
        Me.DialogItemsGrpItemGroupBox.Size = New System.Drawing.Size(669, 158)
        Me.DialogItemsGrpItemGroupBox.TabIndex = 9
        Me.DialogItemsGrpItemGroupBox.TabStop = False
        Me.DialogItemsGrpItemGroupBox.Text = "Group Items"
        '
        'DialogItemsItemGroupDataGridView
        '
        Me.DialogItemsItemGroupDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DialogItemsItemGroupDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DialogItemsItemGroupDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DialogItemsItemGroupDataGridItemGroupID, Me.DialogItemsItemGroupDataGridGroupID, Me.DialogItemsItemGroupDataGridItemInGroupID, Me.DialogItemsItemGroupDataGridTax, Me.DialogItemsItemGroupDataGridDescription, Me.DialogItemsItemGroupDataGridQuantity, Me.DialogItemsItemGroupDataGridLastUpdated})
        Me.DialogItemsItemGroupDataGridView.DataSource = Me.DialogItemsItemGroupBindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DialogItemsItemGroupDataGridView.DefaultCellStyle = DataGridViewCellStyle4
        Me.DialogItemsItemGroupDataGridView.Location = New System.Drawing.Point(6, 16)
        Me.DialogItemsItemGroupDataGridView.Name = "DialogItemsItemGroupDataGridView"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DialogItemsItemGroupDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.DialogItemsItemGroupDataGridView.RowHeadersVisible = False
        Me.DialogItemsItemGroupDataGridView.Size = New System.Drawing.Size(655, 136)
        Me.DialogItemsItemGroupDataGridView.TabIndex = 0
        '
        'DialogItemsItemGroupDataGridItemGroupID
        '
        Me.DialogItemsItemGroupDataGridItemGroupID.DataPropertyName = "ItemGroupID"
        Me.DialogItemsItemGroupDataGridItemGroupID.HeaderText = "ItemGroupID"
        Me.DialogItemsItemGroupDataGridItemGroupID.Name = "DialogItemsItemGroupDataGridItemGroupID"
        Me.DialogItemsItemGroupDataGridItemGroupID.ReadOnly = True
        Me.DialogItemsItemGroupDataGridItemGroupID.Visible = False
        '
        'DialogItemsItemGroupDataGridGroupID
        '
        Me.DialogItemsItemGroupDataGridGroupID.DataPropertyName = "GroupID"
        Me.DialogItemsItemGroupDataGridGroupID.HeaderText = "GroupID"
        Me.DialogItemsItemGroupDataGridGroupID.Name = "DialogItemsItemGroupDataGridGroupID"
        Me.DialogItemsItemGroupDataGridGroupID.Visible = False
        '
        'DialogItemsItemGroupDataGridItemInGroupID
        '
        Me.DialogItemsItemGroupDataGridItemInGroupID.DataPropertyName = "itemInGroupID"
        Me.DialogItemsItemGroupDataGridItemInGroupID.DataSource = Me.DialogItemsItemInGroupBindingSource
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.DialogItemsItemGroupDataGridItemInGroupID.DefaultCellStyle = DataGridViewCellStyle2
        Me.DialogItemsItemGroupDataGridItemInGroupID.DisplayMember = "ItemName"
        Me.DialogItemsItemGroupDataGridItemInGroupID.HeaderText = "Item"
        Me.DialogItemsItemGroupDataGridItemInGroupID.Name = "DialogItemsItemGroupDataGridItemInGroupID"
        Me.DialogItemsItemGroupDataGridItemInGroupID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DialogItemsItemGroupDataGridItemInGroupID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DialogItemsItemGroupDataGridItemInGroupID.ValueMember = "ItemID"
        Me.DialogItemsItemGroupDataGridItemInGroupID.Width = 153
        '
        'DialogItemsItemGroupDataGridTax
        '
        Me.DialogItemsItemGroupDataGridTax.DataPropertyName = "Tax"
        Me.DialogItemsItemGroupDataGridTax.DataSource = Me.TaxCodeBindingSource
        Me.DialogItemsItemGroupDataGridTax.DisplayMember = "ShortCode"
        Me.DialogItemsItemGroupDataGridTax.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DialogItemsItemGroupDataGridTax.HeaderText = "Tax"
        Me.DialogItemsItemGroupDataGridTax.Name = "DialogItemsItemGroupDataGridTax"
        Me.DialogItemsItemGroupDataGridTax.ReadOnly = True
        Me.DialogItemsItemGroupDataGridTax.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DialogItemsItemGroupDataGridTax.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DialogItemsItemGroupDataGridTax.ValueMember = "TaxID"
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsItemGroupDataGridDescription
        '
        Me.DialogItemsItemGroupDataGridDescription.DataPropertyName = "Description"
        Me.DialogItemsItemGroupDataGridDescription.DataSource = Me.ItemsBindingSource
        Me.DialogItemsItemGroupDataGridDescription.DisplayMember = "PurchaseDesc"
        Me.DialogItemsItemGroupDataGridDescription.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DialogItemsItemGroupDataGridDescription.HeaderText = "Description"
        Me.DialogItemsItemGroupDataGridDescription.Name = "DialogItemsItemGroupDataGridDescription"
        Me.DialogItemsItemGroupDataGridDescription.ReadOnly = True
        Me.DialogItemsItemGroupDataGridDescription.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DialogItemsItemGroupDataGridDescription.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DialogItemsItemGroupDataGridDescription.ValueMember = "ItemID"
        Me.DialogItemsItemGroupDataGridDescription.Width = 270
        '
        'ItemsBindingSource
        '
        Me.ItemsBindingSource.DataMember = "Items"
        Me.ItemsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsItemGroupDataGridQuantity
        '
        Me.DialogItemsItemGroupDataGridQuantity.DataPropertyName = "Quantity"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.WhiteSmoke
        DataGridViewCellStyle3.NullValue = "0.00"
        Me.DialogItemsItemGroupDataGridQuantity.DefaultCellStyle = DataGridViewCellStyle3
        Me.DialogItemsItemGroupDataGridQuantity.HeaderText = "Quantity"
        Me.DialogItemsItemGroupDataGridQuantity.Name = "DialogItemsItemGroupDataGridQuantity"
        Me.DialogItemsItemGroupDataGridQuantity.Width = 50
        '
        'DialogItemsItemGroupDataGridLastUpdated
        '
        Me.DialogItemsItemGroupDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.DialogItemsItemGroupDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.DialogItemsItemGroupDataGridLastUpdated.Name = "DialogItemsItemGroupDataGridLastUpdated"
        Me.DialogItemsItemGroupDataGridLastUpdated.Visible = False
        '
        'DialogItemsDepToLabel
        '
        Me.DialogItemsDepToLabel.AutoSize = True
        Me.DialogItemsDepToLabel.Location = New System.Drawing.Point(346, 99)
        Me.DialogItemsDepToLabel.Name = "DialogItemsDepToLabel"
        Me.DialogItemsDepToLabel.Size = New System.Drawing.Size(67, 13)
        Me.DialogItemsDepToLabel.TabIndex = 10
        Me.DialogItemsDepToLabel.Text = "Undeposited"
        Me.DialogItemsDepToLabel.Visible = False
        '
        'DialogItemsAddBankAcButton
        '
        Me.DialogItemsAddBankAcButton.Location = New System.Drawing.Point(640, 72)
        Me.DialogItemsAddBankAcButton.Name = "DialogItemsAddBankAcButton"
        Me.DialogItemsAddBankAcButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddBankAcButton.TabIndex = 9
        Me.DialogItemsAddBankAcButton.Text = "..."
        Me.DialogItemsAddBankAcButton.UseVisualStyleBackColor = True
        Me.DialogItemsAddBankAcButton.Visible = False
        '
        'ValuationIDComboBox
        '
        Me.ValuationIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ValuationIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ValuationIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "ValuationID", True))
        Me.ValuationIDComboBox.DataSource = Me.ValuationMethodBindingSource
        Me.ValuationIDComboBox.DisplayMember = "Valuation"
        Me.ValuationIDComboBox.FormattingEnabled = True
        Me.ValuationIDComboBox.Location = New System.Drawing.Point(99, 72)
        Me.ValuationIDComboBox.Name = "ValuationIDComboBox"
        Me.ValuationIDComboBox.Size = New System.Drawing.Size(219, 21)
        Me.ValuationIDComboBox.TabIndex = 3
        Me.ValuationIDComboBox.ValueMember = "ValuationID"
        '
        'ValuationMethodBindingSource
        '
        Me.ValuationMethodBindingSource.DataMember = "ValuationMethod"
        Me.ValuationMethodBindingSource.DataSource = Me.MyDataSet
        '
        'BankAcIDComboBox
        '
        Me.BankAcIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.BankAcIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.BankAcIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "BankAcID", True))
        Me.BankAcIDComboBox.FormattingEnabled = True
        Me.BankAcIDComboBox.Location = New System.Drawing.Point(423, 72)
        Me.BankAcIDComboBox.Name = "BankAcIDComboBox"
        Me.BankAcIDComboBox.Size = New System.Drawing.Size(211, 21)
        Me.BankAcIDComboBox.TabIndex = 8
        Me.BankAcIDComboBox.Visible = False
        '
        'DialogItemsDepositedToCheckBox
        '
        Me.DialogItemsDepositedToCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.DialogItemsParentItemsBindingSource, "DepositedTo", True))
        Me.DialogItemsDepositedToCheckBox.Location = New System.Drawing.Point(424, 100)
        Me.DialogItemsDepositedToCheckBox.Name = "DialogItemsDepositedToCheckBox"
        Me.DialogItemsDepositedToCheckBox.Size = New System.Drawing.Size(13, 13)
        Me.DialogItemsDepositedToCheckBox.TabIndex = 10
        Me.DialogItemsDepositedToCheckBox.Visible = False
        '
        'DialogItemsOnOrderTextBox
        '
        Me.DialogItemsOnOrderTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "OnOrder", True))
        Me.DialogItemsOnOrderTextBox.Location = New System.Drawing.Point(561, 16)
        Me.DialogItemsOnOrderTextBox.Name = "DialogItemsOnOrderTextBox"
        Me.DialogItemsOnOrderTextBox.Size = New System.Drawing.Size(98, 20)
        Me.DialogItemsOnOrderTextBox.TabIndex = 5
        Me.DialogItemsOnOrderTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DialogItemsAddAssetAcButton
        '
        Me.DialogItemsAddAssetAcButton.Location = New System.Drawing.Point(297, 15)
        Me.DialogItemsAddAssetAcButton.Name = "DialogItemsAddAssetAcButton"
        Me.DialogItemsAddAssetAcButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddAssetAcButton.TabIndex = 1
        Me.DialogItemsAddAssetAcButton.Text = "..."
        Me.DialogItemsAddAssetAcButton.UseVisualStyleBackColor = True
        '
        'AssetActComboBox
        '
        Me.AssetActComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.AssetActComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.AssetActComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "AssetAcID", True))
        Me.AssetActComboBox.FormattingEnabled = True
        Me.AssetActComboBox.Location = New System.Drawing.Point(99, 15)
        Me.AssetActComboBox.Name = "AssetActComboBox"
        Me.AssetActComboBox.Size = New System.Drawing.Size(197, 21)
        Me.AssetActComboBox.TabIndex = 0
        '
        'DialogItemsDescButton
        '
        Me.DialogItemsDescButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.DialogItemsDescButton.Location = New System.Drawing.Point(329, 152)
        Me.DialogItemsDescButton.Name = "DialogItemsDescButton"
        Me.DialogItemsDescButton.Size = New System.Drawing.Size(16, 37)
        Me.DialogItemsDescButton.TabIndex = 6
        Me.DialogItemsDescButton.Text = "="
        Me.DialogItemsDescButton.UseVisualStyleBackColor = True
        '
        'DialogItemsSalesGroupBox
        '
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsSalePriceTextBox)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsSaleTaxIDLabel)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsIncAcIDLabel)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsSalePriceLabel)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsPymtMethodLabel)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.PymtMethodIDComboBox)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsAddPymtButton)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsAddSalesTaxButton)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.SalesTaxComboBox)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsAddInAcButton)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.IncActComboBox)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.DialogItemsSalesDescTextBox)
        Me.DialogItemsSalesGroupBox.Controls.Add(DialogSalesDescLabel)
        Me.DialogItemsSalesGroupBox.Controls.Add(Me.PercentTextBox)
        Me.DialogItemsSalesGroupBox.Location = New System.Drawing.Point(345, 116)
        Me.DialogItemsSalesGroupBox.Name = "DialogItemsSalesGroupBox"
        Me.DialogItemsSalesGroupBox.Size = New System.Drawing.Size(329, 195)
        Me.DialogItemsSalesGroupBox.TabIndex = 7
        Me.DialogItemsSalesGroupBox.TabStop = False
        Me.DialogItemsSalesGroupBox.Text = "Sales Information"
        '
        'DialogItemsSalePriceTextBox
        '
        Me.DialogItemsSalePriceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "SalePrice", True))
        Me.DialogItemsSalePriceTextBox.Location = New System.Drawing.Point(104, 84)
        Me.DialogItemsSalePriceTextBox.Name = "DialogItemsSalePriceTextBox"
        Me.DialogItemsSalePriceTextBox.Size = New System.Drawing.Size(219, 20)
        Me.DialogItemsSalePriceTextBox.TabIndex = 1
        Me.DialogItemsSalePriceTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DialogItemsSaleTaxIDLabel
        '
        Me.DialogItemsSaleTaxIDLabel.AutoSize = True
        Me.DialogItemsSaleTaxIDLabel.Location = New System.Drawing.Point(9, 142)
        Me.DialogItemsSaleTaxIDLabel.Name = "DialogItemsSaleTaxIDLabel"
        Me.DialogItemsSaleTaxIDLabel.Size = New System.Drawing.Size(74, 13)
        Me.DialogItemsSaleTaxIDLabel.TabIndex = 60
        Me.DialogItemsSaleTaxIDLabel.Text = "CollectionTax:"
        '
        'DialogItemsIncAcIDLabel
        '
        Me.DialogItemsIncAcIDLabel.AutoSize = True
        Me.DialogItemsIncAcIDLabel.Location = New System.Drawing.Point(9, 117)
        Me.DialogItemsIncAcIDLabel.Name = "DialogItemsIncAcIDLabel"
        Me.DialogItemsIncAcIDLabel.Size = New System.Drawing.Size(99, 13)
        Me.DialogItemsIncAcIDLabel.TabIndex = 59
        Me.DialogItemsIncAcIDLabel.Text = "Collection Account:"
        '
        'DialogItemsSalePriceLabel
        '
        Me.DialogItemsSalePriceLabel.AutoSize = True
        Me.DialogItemsSalePriceLabel.Location = New System.Drawing.Point(9, 87)
        Me.DialogItemsSalePriceLabel.Name = "DialogItemsSalePriceLabel"
        Me.DialogItemsSalePriceLabel.Size = New System.Drawing.Size(58, 13)
        Me.DialogItemsSalePriceLabel.TabIndex = 58
        Me.DialogItemsSalePriceLabel.Text = "Sale Price:"
        '
        'DialogItemsPymtMethodLabel
        '
        Me.DialogItemsPymtMethodLabel.AutoSize = True
        Me.DialogItemsPymtMethodLabel.Location = New System.Drawing.Point(8, 171)
        Me.DialogItemsPymtMethodLabel.Name = "DialogItemsPymtMethodLabel"
        Me.DialogItemsPymtMethodLabel.Size = New System.Drawing.Size(80, 13)
        Me.DialogItemsPymtMethodLabel.TabIndex = 57
        Me.DialogItemsPymtMethodLabel.Text = "CollectionType:"
        '
        'PymtMethodIDComboBox
        '
        Me.PymtMethodIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.PymtMethodIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.PymtMethodIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "PymtMethodID", True))
        Me.PymtMethodIDComboBox.FormattingEnabled = True
        Me.PymtMethodIDComboBox.Location = New System.Drawing.Point(104, 167)
        Me.PymtMethodIDComboBox.Name = "PymtMethodIDComboBox"
        Me.PymtMethodIDComboBox.Size = New System.Drawing.Size(196, 21)
        Me.PymtMethodIDComboBox.TabIndex = 6
        '
        'DialogItemsAddPymtButton
        '
        Me.DialogItemsAddPymtButton.Location = New System.Drawing.Point(302, 167)
        Me.DialogItemsAddPymtButton.Name = "DialogItemsAddPymtButton"
        Me.DialogItemsAddPymtButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddPymtButton.TabIndex = 7
        Me.DialogItemsAddPymtButton.Text = "..."
        Me.DialogItemsAddPymtButton.UseVisualStyleBackColor = True
        Me.DialogItemsAddPymtButton.Visible = False
        '
        'DialogItemsAddSalesTaxButton
        '
        Me.DialogItemsAddSalesTaxButton.Location = New System.Drawing.Point(302, 139)
        Me.DialogItemsAddSalesTaxButton.Name = "DialogItemsAddSalesTaxButton"
        Me.DialogItemsAddSalesTaxButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddSalesTaxButton.TabIndex = 5
        Me.DialogItemsAddSalesTaxButton.Text = "..."
        Me.DialogItemsAddSalesTaxButton.UseVisualStyleBackColor = True
        '
        'SalesTaxComboBox
        '
        Me.SalesTaxComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.SalesTaxComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.SalesTaxComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "SaleTaxID", True))
        Me.SalesTaxComboBox.FormattingEnabled = True
        Me.SalesTaxComboBox.Location = New System.Drawing.Point(104, 139)
        Me.SalesTaxComboBox.Name = "SalesTaxComboBox"
        Me.SalesTaxComboBox.Size = New System.Drawing.Size(196, 21)
        Me.SalesTaxComboBox.TabIndex = 4
        '
        'DialogItemsAddInAcButton
        '
        Me.DialogItemsAddInAcButton.Location = New System.Drawing.Point(302, 113)
        Me.DialogItemsAddInAcButton.Name = "DialogItemsAddInAcButton"
        Me.DialogItemsAddInAcButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddInAcButton.TabIndex = 3
        Me.DialogItemsAddInAcButton.Text = "..."
        Me.DialogItemsAddInAcButton.UseVisualStyleBackColor = True
        '
        'IncActComboBox
        '
        Me.IncActComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.IncActComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.IncActComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "IncAcID", True))
        Me.IncActComboBox.FormattingEnabled = True
        Me.IncActComboBox.Location = New System.Drawing.Point(104, 113)
        Me.IncActComboBox.Name = "IncActComboBox"
        Me.IncActComboBox.Size = New System.Drawing.Size(196, 21)
        Me.IncActComboBox.TabIndex = 2
        '
        'DialogItemsSalesDescTextBox
        '
        Me.DialogItemsSalesDescTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "SalesDesc", True))
        Me.DialogItemsSalesDescTextBox.Location = New System.Drawing.Point(11, 35)
        Me.DialogItemsSalesDescTextBox.Multiline = True
        Me.DialogItemsSalesDescTextBox.Name = "DialogItemsSalesDescTextBox"
        Me.DialogItemsSalesDescTextBox.Size = New System.Drawing.Size(313, 37)
        Me.DialogItemsSalesDescTextBox.TabIndex = 0
        '
        'PercentTextBox
        '
        Me.PercentTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.PercentTextBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PercentTextBox.Location = New System.Drawing.Point(300, 84)
        Me.PercentTextBox.Name = "PercentTextBox"
        Me.PercentTextBox.ReadOnly = True
        Me.PercentTextBox.Size = New System.Drawing.Size(23, 20)
        Me.PercentTextBox.TabIndex = 61
        Me.PercentTextBox.Text = "%"
        Me.PercentTextBox.Visible = False
        '
        'DialogItemsPurchaseGroupBox
        '
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.CoAssetLabel)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.CoAssetButton)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.CoAssetComboBox)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsCostTextBox)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsCOGSAcIDLabel)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsPurchaseTaxIDLabel)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemscostlabel)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsPrefSellerIDLabel)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsPurchaseDescLabel)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsAddPrefSellerButton)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.PrefSellerIDComboBox)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsAddPurchaseTaxButton)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.PurchaseTaxIDComboBox)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsAddCOGSButton)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.COGSActComboBox)
        Me.DialogItemsPurchaseGroupBox.Controls.Add(Me.DialogItemsPurchaseDescTextBox)
        Me.DialogItemsPurchaseGroupBox.Location = New System.Drawing.Point(6, 116)
        Me.DialogItemsPurchaseGroupBox.Name = "DialogItemsPurchaseGroupBox"
        Me.DialogItemsPurchaseGroupBox.Size = New System.Drawing.Size(323, 193)
        Me.DialogItemsPurchaseGroupBox.TabIndex = 5
        Me.DialogItemsPurchaseGroupBox.TabStop = False
        Me.DialogItemsPurchaseGroupBox.Text = "Purchase Information:"
        '
        'CoAssetLabel
        '
        Me.CoAssetLabel.AutoSize = True
        Me.CoAssetLabel.Location = New System.Drawing.Point(11, 197)
        Me.CoAssetLabel.Name = "CoAssetLabel"
        Me.CoAssetLabel.Size = New System.Drawing.Size(79, 13)
        Me.CoAssetLabel.TabIndex = 63
        Me.CoAssetLabel.Text = "Asset Account:"
        '
        'CoAssetButton
        '
        Me.CoAssetButton.Location = New System.Drawing.Point(297, 193)
        Me.CoAssetButton.Name = "CoAssetButton"
        Me.CoAssetButton.Size = New System.Drawing.Size(24, 21)
        Me.CoAssetButton.TabIndex = 62
        Me.CoAssetButton.Text = "..."
        Me.CoAssetButton.UseVisualStyleBackColor = True
        '
        'CoAssetComboBox
        '
        Me.CoAssetComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.CoAssetComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.CoAssetComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "AssetAcID", True))
        Me.CoAssetComboBox.FormattingEnabled = True
        Me.CoAssetComboBox.Location = New System.Drawing.Point(99, 193)
        Me.CoAssetComboBox.Name = "CoAssetComboBox"
        Me.CoAssetComboBox.Size = New System.Drawing.Size(197, 21)
        Me.CoAssetComboBox.TabIndex = 61
        '
        'DialogItemsCostTextBox
        '
        Me.DialogItemsCostTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "Cost", True))
        Me.DialogItemsCostTextBox.Location = New System.Drawing.Point(99, 87)
        Me.DialogItemsCostTextBox.Name = "DialogItemsCostTextBox"
        Me.DialogItemsCostTextBox.Size = New System.Drawing.Size(219, 20)
        Me.DialogItemsCostTextBox.TabIndex = 1
        Me.DialogItemsCostTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DialogItemsCOGSAcIDLabel
        '
        Me.DialogItemsCOGSAcIDLabel.AutoSize = True
        Me.DialogItemsCOGSAcIDLabel.Location = New System.Drawing.Point(7, 142)
        Me.DialogItemsCOGSAcIDLabel.Name = "DialogItemsCOGSAcIDLabel"
        Me.DialogItemsCOGSAcIDLabel.Size = New System.Drawing.Size(83, 13)
        Me.DialogItemsCOGSAcIDLabel.TabIndex = 60
        Me.DialogItemsCOGSAcIDLabel.Text = "COGS Account:"
        '
        'DialogItemsPurchaseTaxIDLabel
        '
        Me.DialogItemsPurchaseTaxIDLabel.AutoSize = True
        Me.DialogItemsPurchaseTaxIDLabel.Location = New System.Drawing.Point(7, 116)
        Me.DialogItemsPurchaseTaxIDLabel.Name = "DialogItemsPurchaseTaxIDLabel"
        Me.DialogItemsPurchaseTaxIDLabel.Size = New System.Drawing.Size(76, 13)
        Me.DialogItemsPurchaseTaxIDLabel.TabIndex = 59
        Me.DialogItemsPurchaseTaxIDLabel.Text = "Purchase Tax:"
        '
        'DialogItemscostlabel
        '
        Me.DialogItemscostlabel.AutoSize = True
        Me.DialogItemscostlabel.Location = New System.Drawing.Point(7, 90)
        Me.DialogItemscostlabel.Name = "DialogItemscostlabel"
        Me.DialogItemscostlabel.Size = New System.Drawing.Size(79, 13)
        Me.DialogItemscostlabel.TabIndex = 58
        Me.DialogItemscostlabel.Text = "Purchase Cost:"
        '
        'DialogItemsPrefSellerIDLabel
        '
        Me.DialogItemsPrefSellerIDLabel.AutoSize = True
        Me.DialogItemsPrefSellerIDLabel.Location = New System.Drawing.Point(7, 171)
        Me.DialogItemsPrefSellerIDLabel.Name = "DialogItemsPrefSellerIDLabel"
        Me.DialogItemsPrefSellerIDLabel.Size = New System.Drawing.Size(82, 13)
        Me.DialogItemsPrefSellerIDLabel.TabIndex = 57
        Me.DialogItemsPrefSellerIDLabel.Text = "Preffered Seller:"
        '
        'DialogItemsPurchaseDescLabel
        '
        Me.DialogItemsPurchaseDescLabel.AutoSize = True
        Me.DialogItemsPurchaseDescLabel.Location = New System.Drawing.Point(6, 19)
        Me.DialogItemsPurchaseDescLabel.Name = "DialogItemsPurchaseDescLabel"
        Me.DialogItemsPurchaseDescLabel.Size = New System.Drawing.Size(181, 13)
        Me.DialogItemsPurchaseDescLabel.TabIndex = 56
        Me.DialogItemsPurchaseDescLabel.Text = "Description on Purchase documents:"
        '
        'DialogItemsAddPrefSellerButton
        '
        Me.DialogItemsAddPrefSellerButton.Location = New System.Drawing.Point(297, 166)
        Me.DialogItemsAddPrefSellerButton.Name = "DialogItemsAddPrefSellerButton"
        Me.DialogItemsAddPrefSellerButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddPrefSellerButton.TabIndex = 7
        Me.DialogItemsAddPrefSellerButton.Text = "..."
        Me.DialogItemsAddPrefSellerButton.UseVisualStyleBackColor = True
        '
        'PrefSellerIDComboBox
        '
        Me.PrefSellerIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.PrefSellerIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.PrefSellerIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "PrefSellerID", True))
        Me.PrefSellerIDComboBox.FormattingEnabled = True
        Me.PrefSellerIDComboBox.Location = New System.Drawing.Point(99, 166)
        Me.PrefSellerIDComboBox.Name = "PrefSellerIDComboBox"
        Me.PrefSellerIDComboBox.Size = New System.Drawing.Size(197, 21)
        Me.PrefSellerIDComboBox.TabIndex = 6
        '
        'DialogItemsAddPurchaseTaxButton
        '
        Me.DialogItemsAddPurchaseTaxButton.Location = New System.Drawing.Point(297, 113)
        Me.DialogItemsAddPurchaseTaxButton.Name = "DialogItemsAddPurchaseTaxButton"
        Me.DialogItemsAddPurchaseTaxButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddPurchaseTaxButton.TabIndex = 3
        Me.DialogItemsAddPurchaseTaxButton.Text = "..."
        Me.DialogItemsAddPurchaseTaxButton.UseVisualStyleBackColor = True
        '
        'PurchaseTaxIDComboBox
        '
        Me.PurchaseTaxIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.PurchaseTaxIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.PurchaseTaxIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "PurchaseTaxID", True))
        Me.PurchaseTaxIDComboBox.FormattingEnabled = True
        Me.PurchaseTaxIDComboBox.Location = New System.Drawing.Point(99, 113)
        Me.PurchaseTaxIDComboBox.Name = "PurchaseTaxIDComboBox"
        Me.PurchaseTaxIDComboBox.Size = New System.Drawing.Size(197, 21)
        Me.PurchaseTaxIDComboBox.TabIndex = 2
        '
        'DialogItemsAddCOGSButton
        '
        Me.DialogItemsAddCOGSButton.Location = New System.Drawing.Point(297, 139)
        Me.DialogItemsAddCOGSButton.Name = "DialogItemsAddCOGSButton"
        Me.DialogItemsAddCOGSButton.Size = New System.Drawing.Size(24, 21)
        Me.DialogItemsAddCOGSButton.TabIndex = 5
        Me.DialogItemsAddCOGSButton.Text = "..."
        Me.DialogItemsAddCOGSButton.UseVisualStyleBackColor = True
        '
        'COGSActComboBox
        '
        Me.COGSActComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.COGSActComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.COGSActComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "COGSAcID", True))
        Me.COGSActComboBox.FormattingEnabled = True
        Me.COGSActComboBox.Location = New System.Drawing.Point(99, 139)
        Me.COGSActComboBox.Name = "COGSActComboBox"
        Me.COGSActComboBox.Size = New System.Drawing.Size(197, 21)
        Me.COGSActComboBox.TabIndex = 4
        '
        'DialogItemsPurchaseDescTextBox
        '
        Me.DialogItemsPurchaseDescTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "PurchaseDesc", True))
        Me.DialogItemsPurchaseDescTextBox.Location = New System.Drawing.Point(10, 35)
        Me.DialogItemsPurchaseDescTextBox.Multiline = True
        Me.DialogItemsPurchaseDescTextBox.Name = "DialogItemsPurchaseDescTextBox"
        Me.DialogItemsPurchaseDescTextBox.Size = New System.Drawing.Size(308, 37)
        Me.DialogItemsPurchaseDescTextBox.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DialogItemsItemTypeIDLabel)
        Me.GroupBox1.Controls.Add(Me.ItemTypeComboBox)
        Me.GroupBox1.Controls.Add(Me.DialogItemsDescTextBox)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(668, 56)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Type"
        '
        'DialogItemsItemTypeIDLabel
        '
        Me.DialogItemsItemTypeIDLabel.AutoSize = True
        Me.DialogItemsItemTypeIDLabel.Location = New System.Drawing.Point(7, 15)
        Me.DialogItemsItemTypeIDLabel.Name = "DialogItemsItemTypeIDLabel"
        Me.DialogItemsItemTypeIDLabel.Size = New System.Drawing.Size(60, 13)
        Me.DialogItemsItemTypeIDLabel.TabIndex = 4
        Me.DialogItemsItemTypeIDLabel.Text = "Item Type :"
        '
        'ItemTypeComboBox
        '
        Me.ItemTypeComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ItemTypeComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ItemTypeComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "ItemTypeID", True))
        Me.ItemTypeComboBox.DataSource = Me.ItemTypesBindingSource
        Me.ItemTypeComboBox.DisplayMember = "ItemType"
        Me.ItemTypeComboBox.FormattingEnabled = True
        Me.ItemTypeComboBox.Location = New System.Drawing.Point(74, 12)
        Me.ItemTypeComboBox.Name = "ItemTypeComboBox"
        Me.ItemTypeComboBox.Size = New System.Drawing.Size(200, 21)
        Me.ItemTypeComboBox.TabIndex = 0
        Me.ItemTypeComboBox.ValueMember = "ItemTypeID"
        '
        'DialogItemsDescTextBox
        '
        Me.DialogItemsDescTextBox.Location = New System.Drawing.Point(280, 12)
        Me.DialogItemsDescTextBox.Multiline = True
        Me.DialogItemsDescTextBox.Name = "DialogItemsDescTextBox"
        Me.DialogItemsDescTextBox.ReadOnly = True
        Me.DialogItemsDescTextBox.Size = New System.Drawing.Size(382, 40)
        Me.DialogItemsDescTextBox.TabIndex = 1
        '
        'ParentItemIDComboBox
        '
        Me.ParentItemIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ParentItemIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ParentItemIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.DialogItemsBindingSource, "ParentItemID", True))
        Me.ParentItemIDComboBox.DataSource = Me.DialogItemsParentItemsBindingSource
        Me.ParentItemIDComboBox.DisplayMember = "ItemName"
        Me.ParentItemIDComboBox.FormattingEnabled = True
        Me.ParentItemIDComboBox.Location = New System.Drawing.Point(414, 66)
        Me.ParentItemIDComboBox.Name = "ParentItemIDComboBox"
        Me.ParentItemIDComboBox.Size = New System.Drawing.Size(254, 21)
        Me.ParentItemIDComboBox.TabIndex = 3
        Me.ParentItemIDComboBox.ValueMember = "ItemID"
        '
        'DialogItemsSubContractedCheckBox
        '
        Me.DialogItemsSubContractedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.DialogItemsBindingSource, "SubContracted", True))
        Me.DialogItemsSubContractedCheckBox.Location = New System.Drawing.Point(324, 92)
        Me.DialogItemsSubContractedCheckBox.Name = "DialogItemsSubContractedCheckBox"
        Me.DialogItemsSubContractedCheckBox.Size = New System.Drawing.Size(14, 16)
        Me.DialogItemsSubContractedCheckBox.TabIndex = 4
        '
        'DialogItemsSubItemCheckBox
        '
        Me.DialogItemsSubItemCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.DialogItemsBindingSource, "SubItem", True))
        Me.DialogItemsSubItemCheckBox.Location = New System.Drawing.Point(324, 71)
        Me.DialogItemsSubItemCheckBox.Name = "DialogItemsSubItemCheckBox"
        Me.DialogItemsSubItemCheckBox.Size = New System.Drawing.Size(14, 15)
        Me.DialogItemsSubItemCheckBox.TabIndex = 2
        '
        'DialogItemsItemNameTextBox
        '
        Me.DialogItemsItemNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "ItemName", True))
        Me.DialogItemsItemNameTextBox.Location = New System.Drawing.Point(80, 67)
        Me.DialogItemsItemNameTextBox.Name = "DialogItemsItemNameTextBox"
        Me.DialogItemsItemNameTextBox.Size = New System.Drawing.Size(234, 20)
        Me.DialogItemsItemNameTextBox.TabIndex = 1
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssetDetailsButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DialogItemsSaveButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DialogItemsInclVATLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DialogItemsInclVATCheckBox)
        Me.SplitContainer1.Panel1.Controls.Add(DialogItemsLastUpdatedLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DialogItemsItemIDTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer1.Panel1.Controls.Add(DialogItemsItemIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DialogItemsLastUpdatedDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DialogItemsInActiveCheckBox)
        Me.SplitContainer1.Panel1.Controls.Add(DialogItemsInActiveLabel)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.DialogItemsCancelButton)
        Me.SplitContainer1.Size = New System.Drawing.Size(105, 629)
        Me.SplitContainer1.SplitterDistance = 562
        Me.SplitContainer1.TabIndex = 0
        '
        'DialogItemsSaveButton
        '
        Me.DialogItemsSaveButton.Location = New System.Drawing.Point(10, 16)
        Me.DialogItemsSaveButton.Name = "DialogItemsSaveButton"
        Me.DialogItemsSaveButton.Size = New System.Drawing.Size(75, 23)
        Me.DialogItemsSaveButton.TabIndex = 0
        Me.DialogItemsSaveButton.Text = "Save"
        Me.DialogItemsSaveButton.UseVisualStyleBackColor = True
        '
        'DialogItemsInclVATLabel
        '
        Me.DialogItemsInclVATLabel.AutoSize = True
        Me.DialogItemsInclVATLabel.Location = New System.Drawing.Point(10, 192)
        Me.DialogItemsInclVATLabel.Name = "DialogItemsInclVATLabel"
        Me.DialogItemsInclVATLabel.Size = New System.Drawing.Size(51, 13)
        Me.DialogItemsInclVATLabel.TabIndex = 21
        Me.DialogItemsInclVATLabel.Text = "Incl VAT:"
        '
        'DialogItemsInclVATCheckBox
        '
        Me.DialogItemsInclVATCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.DialogItemsBindingSource, "InclVAT", True))
        Me.DialogItemsInclVATCheckBox.Location = New System.Drawing.Point(67, 192)
        Me.DialogItemsInclVATCheckBox.Name = "DialogItemsInclVATCheckBox"
        Me.DialogItemsInclVATCheckBox.Size = New System.Drawing.Size(15, 15)
        Me.DialogItemsInclVATCheckBox.TabIndex = 4
        '
        'DialogItemsItemIDTextBox
        '
        Me.DialogItemsItemIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.DialogItemsBindingSource, "ItemID", True))
        Me.DialogItemsItemIDTextBox.Location = New System.Drawing.Point(67, 95)
        Me.DialogItemsItemIDTextBox.Name = "DialogItemsItemIDTextBox"
        Me.DialogItemsItemIDTextBox.Size = New System.Drawing.Size(20, 20)
        Me.DialogItemsItemIDTextBox.TabIndex = 1
        Me.DialogItemsItemIDTextBox.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(25, 67)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 15
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'DialogItemsLastUpdatedDateTimePicker
        '
        Me.DialogItemsLastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.DialogItemsBindingSource, "LastUpdated", True))
        Me.DialogItemsLastUpdatedDateTimePicker.Location = New System.Drawing.Point(70, 121)
        Me.DialogItemsLastUpdatedDateTimePicker.Name = "DialogItemsLastUpdatedDateTimePicker"
        Me.DialogItemsLastUpdatedDateTimePicker.Size = New System.Drawing.Size(23, 20)
        Me.DialogItemsLastUpdatedDateTimePicker.TabIndex = 2
        Me.DialogItemsLastUpdatedDateTimePicker.Visible = False
        '
        'DialogItemsInActiveCheckBox
        '
        Me.DialogItemsInActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.DialogItemsBindingSource, "InActive", True))
        Me.DialogItemsInActiveCheckBox.Location = New System.Drawing.Point(67, 172)
        Me.DialogItemsInActiveCheckBox.Name = "DialogItemsInActiveCheckBox"
        Me.DialogItemsInActiveCheckBox.Size = New System.Drawing.Size(13, 14)
        Me.DialogItemsInActiveCheckBox.TabIndex = 3
        '
        'DialogItemsCancelButton
        '
        Me.DialogItemsCancelButton.Location = New System.Drawing.Point(10, 12)
        Me.DialogItemsCancelButton.Name = "DialogItemsCancelButton"
        Me.DialogItemsCancelButton.Size = New System.Drawing.Size(75, 23)
        Me.DialogItemsCancelButton.TabIndex = 0
        Me.DialogItemsCancelButton.Text = "Cancel"
        Me.DialogItemsCancelButton.UseVisualStyleBackColor = True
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
        Me.TableAdapterManager.ItemGroupTableAdapter = Me.ItemGroupTableAdapter
        Me.TableAdapterManager.ItemsTableAdapter = Me.ItemsTableAdapter
        Me.TableAdapterManager.ItemTypesTableAdapter = Me.ItemTypesTableAdapter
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
        Me.TableAdapterManager.ProviderTableAdapter = Me.ProviderTableAdapter
        Me.TableAdapterManager.PymtMethodTableAdapter = Me.PymtMethodTableAdapter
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
        Me.TableAdapterManager.TaxCodeTableAdapter = Me.TaxCodeTableAdapter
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
        Me.TableAdapterManager.ValuationMethodTableAdapter = Me.ValuationMethodTableAdapter
        '
        'LetterBindingSource
        '
        Me.LetterBindingSource.DataMember = "Letter"
        Me.LetterBindingSource.DataSource = Me.MyDataSet
        '
        'LetterTableAdapter
        '
        Me.LetterTableAdapter.ClearBeforeFill = True
        '
        'AssetDetailsButton
        '
        Me.AssetDetailsButton.BackColor = System.Drawing.Color.LightSeaGreen
        Me.AssetDetailsButton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.AssetDetailsButton.Location = New System.Drawing.Point(10, 250)
        Me.AssetDetailsButton.Name = "AssetDetailsButton"
        Me.AssetDetailsButton.Size = New System.Drawing.Size(75, 37)
        Me.AssetDetailsButton.TabIndex = 22
        Me.AssetDetailsButton.Text = "Asset" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Details"
        Me.AssetDetailsButton.UseVisualStyleBackColor = False
        '
        'ItemsDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(805, 633)
        Me.Controls.Add(Me.OtherListsDialogItemsDisplayControlPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ItemsDialog"
        Me.Text = " Items Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsSalesTaxBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsBankAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsAssetAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsPurchaseTaxBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsItemInGroupBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsIncomeAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsCOGAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsPymtMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsParentItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsSupplierBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsItemGroupBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.OtherListsDialogItemsDisplayControlPanel.Panel1.ResumeLayout(False)
        Me.OtherListsDialogItemsDisplayControlPanel.Panel2.ResumeLayout(False)
        CType(Me.OtherListsDialogItemsDisplayControlPanel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.OtherListsDialogItemsDisplayControlPanel.ResumeLayout(False)
        Me.OtherListsDialogItemsDisplayPanel.ResumeLayout(False)
        Me.OtherListsDialogItemsDisplayPanel.PerformLayout()
        Me.DialogItemsStockGroupBox.ResumeLayout(False)
        Me.DialogItemsStockGroupBox.PerformLayout()
        Me.DialogItemsGrpItemGroupBox.ResumeLayout(False)
        CType(Me.DialogItemsItemGroupDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DialogItemsSalesGroupBox.ResumeLayout(False)
        Me.DialogItemsSalesGroupBox.PerformLayout()
        Me.DialogItemsPurchaseGroupBox.ResumeLayout(False)
        Me.DialogItemsPurchaseGroupBox.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LetterBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents ItemsTableAdapter As MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents DialogItemsSalesTaxBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsBankAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsValuationMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsAssetAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsPurchaseTaxBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsItemInGroupBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsIncomeAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsCOGAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsPymtMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsParentItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsSupplierBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsItemGroupBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents ValuationMethodTableAdapter As MainDataSetTableAdapters.ValuationMethodTableAdapter
    Friend WithEvents PymtMethodTableAdapter As MainDataSetTableAdapters.PymtMethodTableAdapter
    Friend WithEvents ItemTypesTableAdapter As MainDataSetTableAdapters.ItemTypesTableAdapter
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents ItemGroupTableAdapter As MainDataSetTableAdapters.ItemGroupTableAdapter
    Friend WithEvents OtherListsDialogItemsDisplayControlPanel As System.Windows.Forms.SplitContainer
    Friend WithEvents OtherListsDialogItemsDisplayPanel As System.Windows.Forms.Panel
    Friend WithEvents DialogItemsItemNameLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsSubContractedLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsGrpItemGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents DialogItemsItemGroupDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DialogItemsStockGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents DialogItemsOnHandTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsMaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsMinTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsTotalValueTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsDepToLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsAddBankAcButton As System.Windows.Forms.Button
    Friend WithEvents ValuationIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents BankAcIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsDepositedToCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogItemsOnOrderTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsAddAssetAcButton As System.Windows.Forms.Button
    Friend WithEvents AssetActComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsDescButton As System.Windows.Forms.Button
    Friend WithEvents DialogItemsSalesGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents DialogItemsSalePriceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsSaleTaxIDLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsIncAcIDLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsSalePriceLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsPymtMethodLabel As System.Windows.Forms.Label
    Friend WithEvents PymtMethodIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsAddPymtButton As System.Windows.Forms.Button
    Friend WithEvents DialogItemsAddSalesTaxButton As System.Windows.Forms.Button
    Friend WithEvents SalesTaxComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsAddInAcButton As System.Windows.Forms.Button
    Friend WithEvents IncActComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsSalesDescTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsPurchaseGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents DialogItemsCostTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsCOGSAcIDLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsPurchaseTaxIDLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemscostlabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsPrefSellerIDLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsPurchaseDescLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsAddPrefSellerButton As System.Windows.Forms.Button
    Friend WithEvents PrefSellerIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsAddPurchaseTaxButton As System.Windows.Forms.Button
    Friend WithEvents PurchaseTaxIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsAddCOGSButton As System.Windows.Forms.Button
    Friend WithEvents COGSActComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsPurchaseDescTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents DialogItemsItemTypeIDLabel As System.Windows.Forms.Label
    Friend WithEvents ItemTypeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsDescTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ParentItemIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DialogItemsSubContractedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogItemsSubItemCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogItemsItemNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents DialogItemsSaveButton As System.Windows.Forms.Button
    Friend WithEvents DialogItemsInclVATLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsInclVATCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogItemsItemIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogItemsLastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DialogItemsInActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DialogItemsCancelButton As System.Windows.Forms.Button
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsDepositedToLabel As System.Windows.Forms.Label
    Friend WithEvents DialogItemsSubItemLabel As System.Windows.Forms.Label
    Friend WithEvents PercentTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogItemsItemGroupDataGridItemGroupID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DialogItemsItemGroupDataGridGroupID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DialogItemsItemGroupDataGridItemInGroupID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DialogItemsItemGroupDataGridTax As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DialogItemsItemGroupDataGridDescription As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DialogItemsItemGroupDataGridQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DialogItemsItemGroupDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ValuationMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CoAssetButton As System.Windows.Forms.Button
    Friend WithEvents CoAssetComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CoAssetLabel As System.Windows.Forms.Label
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ItemCodeLabel As System.Windows.Forms.Label
    Friend WithEvents ItemCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LetterBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LetterTableAdapter As ChurchManagement.MainDataSetTableAdapters.LetterTableAdapter
    Friend WithEvents AssetDetailsButton As System.Windows.Forms.Button
End Class
