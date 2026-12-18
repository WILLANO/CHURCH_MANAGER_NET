<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SupplierManager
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
        Dim ProviderDetailsLabel As System.Windows.Forms.Label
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SupplierManager))
        Me.SupplierSplitContainer = New System.Windows.Forms.SplitContainer()
        Me.ProviderDetailsTextBox = New System.Windows.Forms.TextBox()
        Me.SupplierMangProviderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.CustIDTextBox = New System.Windows.Forms.TextBox()
        Me.AccountIDTextBox = New System.Windows.Forms.TextBox()
        Me.SupplierTabControl = New System.Windows.Forms.TabControl()
        Me.POTab = New System.Windows.Forms.TabPage()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.POJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.POJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridDateDue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.POJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridClassID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ClassOfTransBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.POJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalDataGridDelivered = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.POJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.POJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer5 = New System.Windows.Forms.SplitContainer()
        Me.NewPOButton = New System.Windows.Forms.Button()
        Me.ClonePOButton = New System.Windows.Forms.Button()
        Me.EditPOButton = New System.Windows.Forms.Button()
        Me.DeletePOButton = New System.Windows.Forms.Button()
        Me.BillTab = New System.Windows.Forms.TabPage()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.BillsJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.BillsJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridDateDue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.BillsJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridClassID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ClassOfTransBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.BillsJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalDataGridPaid = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.BillsJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.BillsJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BillsJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer6 = New System.Windows.Forms.SplitContainer()
        Me.NewBillButton = New System.Windows.Forms.Button()
        Me.CloneBillButton = New System.Windows.Forms.Button()
        Me.EditBillButton = New System.Windows.Forms.Button()
        Me.DeleteBillButton = New System.Windows.Forms.Button()
        Me.PaymentsTab = New System.Windows.Forms.TabPage()
        Me.SplitContainer3 = New System.Windows.Forms.SplitContainer()
        Me.PaymentsJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.PaymentsJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridChequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PaymentsJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource3 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PaymentsJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PymtMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PaymentsJournalDataGridClassID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.PaymentsJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer7 = New System.Windows.Forms.SplitContainer()
        Me.NewPymtButton = New System.Windows.Forms.Button()
        Me.ClonePymtButton = New System.Windows.Forms.Button()
        Me.EditPymtButton = New System.Windows.Forms.Button()
        Me.DeletePymtButton = New System.Windows.Forms.Button()
        Me.DrNoteTab = New System.Windows.Forms.TabPage()
        Me.SplitContainer4 = New System.Windows.Forms.SplitContainer()
        Me.DrNotesJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.DrNotesJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridChequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource4 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DrNotesJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridClassID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ClassOfTransBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DrNotesJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DrNotesJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DrNotesJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer8 = New System.Windows.Forms.SplitContainer()
        Me.NewDrNoteButton = New System.Windows.Forms.Button()
        Me.CloneDrNoteButton = New System.Windows.Forms.Button()
        Me.EditDrNoteButton = New System.Windows.Forms.Button()
        Me.DeleteDrNoteButton = New System.Windows.Forms.Button()
        Me.DialogClassOfTransBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogProviderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogProviderAPBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogTaxBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsItemInGroupBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsItemGroupBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsValuationMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsBankAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsParentItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsAssetAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsPymtMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsSalesTaxBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsIncomeAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsSupplierBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsPurchaseTaxBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsCOGAcBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogItemsDialogItemTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogAccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogAccountsTaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogAccountsMainAccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogAccountsAccountTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalProviderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalCustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalJAccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalDepositedToBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PymtMethodBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalPLAccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalPLBindingsource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalBSItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogJournalBSBindingsource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogRecvPymtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogPayBillBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.JournalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.ClassOfTransTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ClassOfTransTableAdapter()
        Me.PymtMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PymtMethodTableAdapter()
        Me.JournalPLTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalPLTableAdapter()
        Me.JournalBSTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalBSTableAdapter()
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.AccountTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountTypeTableAdapter()
        Me.ItemGroupTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemGroupTableAdapter()
        Me.ValuationMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ValuationMethodTableAdapter()
        Me.ItemTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        ProviderDetailsLabel = New System.Windows.Forms.Label()
        Me.SupplierSplitContainer.Panel1.SuspendLayout()
        Me.SupplierSplitContainer.Panel2.SuspendLayout()
        Me.SupplierSplitContainer.SuspendLayout()
        CType(Me.SupplierMangProviderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SupplierTabControl.SuspendLayout()
        Me.POTab.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.POJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer5.Panel1.SuspendLayout()
        Me.SplitContainer5.Panel2.SuspendLayout()
        Me.SplitContainer5.SuspendLayout()
        Me.BillTab.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.BillsJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BillsJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer6.Panel1.SuspendLayout()
        Me.SplitContainer6.Panel2.SuspendLayout()
        Me.SplitContainer6.SuspendLayout()
        Me.PaymentsTab.SuspendLayout()
        Me.SplitContainer3.Panel1.SuspendLayout()
        Me.SplitContainer3.Panel2.SuspendLayout()
        Me.SplitContainer3.SuspendLayout()
        CType(Me.PaymentsJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PaymentsJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer7.Panel1.SuspendLayout()
        Me.SplitContainer7.Panel2.SuspendLayout()
        Me.SplitContainer7.SuspendLayout()
        Me.DrNoteTab.SuspendLayout()
        Me.SplitContainer4.Panel1.SuspendLayout()
        Me.SplitContainer4.Panel2.SuspendLayout()
        Me.SplitContainer4.SuspendLayout()
        CType(Me.DrNotesJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DrNotesJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer8.Panel1.SuspendLayout()
        Me.SplitContainer8.Panel2.SuspendLayout()
        Me.SplitContainer8.SuspendLayout()
        CType(Me.DialogClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogProviderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogProviderAPBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogTaxBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsItemInGroupBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsItemGroupBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsBankAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsParentItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsAssetAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsPymtMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsSalesTaxBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsIncomeAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsSupplierBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsPurchaseTaxBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsCOGAcBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogItemsDialogItemTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogAccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogAccountsTaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogAccountsMainAccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogAccountsAccountTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalProviderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalCustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalJAccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalDepositedToBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PymtMethodBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalPLAccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalPLBindingsource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalBSItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogJournalBSBindingsource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogRecvPymtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DialogPayBillBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ProviderDetailsLabel
        '
        ProviderDetailsLabel.AutoSize = True
        ProviderDetailsLabel.Location = New System.Drawing.Point(4, 6)
        ProviderDetailsLabel.Name = "ProviderDetailsLabel"
        ProviderDetailsLabel.Size = New System.Drawing.Size(51, 13)
        ProviderDetailsLabel.TabIndex = 0
        ProviderDetailsLabel.Text = "Supplier :"
        '
        'SupplierSplitContainer
        '
        Me.SupplierSplitContainer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SupplierSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SupplierSplitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SupplierSplitContainer.IsSplitterFixed = True
        Me.SupplierSplitContainer.Location = New System.Drawing.Point(0, 0)
        Me.SupplierSplitContainer.Name = "SupplierSplitContainer"
        Me.SupplierSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SupplierSplitContainer.Panel1
        '
        Me.SupplierSplitContainer.Panel1.AutoScroll = True
        Me.SupplierSplitContainer.Panel1.Controls.Add(ProviderDetailsLabel)
        Me.SupplierSplitContainer.Panel1.Controls.Add(Me.ProviderDetailsTextBox)
        Me.SupplierSplitContainer.Panel1.Controls.Add(Me.CustIDTextBox)
        Me.SupplierSplitContainer.Panel1.Controls.Add(Me.AccountIDTextBox)
        '
        'SupplierSplitContainer.Panel2
        '
        Me.SupplierSplitContainer.Panel2.AutoScroll = True
        Me.SupplierSplitContainer.Panel2.Controls.Add(Me.SupplierTabControl)
        Me.SupplierSplitContainer.Size = New System.Drawing.Size(742, 416)
        Me.SupplierSplitContainer.SplitterDistance = 27
        Me.SupplierSplitContainer.TabIndex = 0
        '
        'ProviderDetailsTextBox
        '
        Me.ProviderDetailsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.ProviderDetailsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SupplierMangProviderBindingSource, "ProviderDetails", True))
        Me.ProviderDetailsTextBox.Location = New System.Drawing.Point(61, 6)
        Me.ProviderDetailsTextBox.Name = "ProviderDetailsTextBox"
        Me.ProviderDetailsTextBox.ReadOnly = True
        Me.ProviderDetailsTextBox.Size = New System.Drawing.Size(298, 13)
        Me.ProviderDetailsTextBox.TabIndex = 1
        '
        'SupplierMangProviderBindingSource
        '
        Me.SupplierMangProviderBindingSource.DataMember = "Employee"
        Me.SupplierMangProviderBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CustIDTextBox
        '
        Me.CustIDTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.CustIDTextBox.Location = New System.Drawing.Point(214, 6)
        Me.CustIDTextBox.Name = "CustIDTextBox"
        Me.CustIDTextBox.ReadOnly = True
        Me.CustIDTextBox.Size = New System.Drawing.Size(37, 13)
        Me.CustIDTextBox.TabIndex = 5
        '
        'AccountIDTextBox
        '
        Me.AccountIDTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.AccountIDTextBox.Location = New System.Drawing.Point(171, 6)
        Me.AccountIDTextBox.Name = "AccountIDTextBox"
        Me.AccountIDTextBox.ReadOnly = True
        Me.AccountIDTextBox.Size = New System.Drawing.Size(37, 13)
        Me.AccountIDTextBox.TabIndex = 4
        '
        'SupplierTabControl
        '
        Me.SupplierTabControl.Controls.Add(Me.POTab)
        Me.SupplierTabControl.Controls.Add(Me.BillTab)
        Me.SupplierTabControl.Controls.Add(Me.PaymentsTab)
        Me.SupplierTabControl.Controls.Add(Me.DrNoteTab)
        Me.SupplierTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SupplierTabControl.Location = New System.Drawing.Point(0, 0)
        Me.SupplierTabControl.Name = "SupplierTabControl"
        Me.SupplierTabControl.SelectedIndex = 0
        Me.SupplierTabControl.Size = New System.Drawing.Size(738, 381)
        Me.SupplierTabControl.TabIndex = 2
        '
        'POTab
        '
        Me.POTab.Controls.Add(Me.SplitContainer1)
        Me.POTab.Location = New System.Drawing.Point(4, 22)
        Me.POTab.Name = "POTab"
        Me.POTab.Padding = New System.Windows.Forms.Padding(3)
        Me.POTab.Size = New System.Drawing.Size(730, 355)
        Me.POTab.TabIndex = 0
        Me.POTab.Text = "Purchase Orders"
        Me.POTab.UseVisualStyleBackColor = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(3, 3)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.POJournalDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer5)
        Me.SplitContainer1.Size = New System.Drawing.Size(724, 349)
        Me.SplitContainer1.SplitterDistance = 630
        Me.SplitContainer1.TabIndex = 1
        '
        'POJournalDataGridView
        '
        Me.POJournalDataGridView.AllowUserToAddRows = False
        Me.POJournalDataGridView.AllowUserToDeleteRows = False
        Me.POJournalDataGridView.AllowUserToOrderColumns = True
        Me.POJournalDataGridView.AutoGenerateColumns = False
        Me.POJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.POJournalDataGridJournalID, Me.POJournalDataGridJournalNo, Me.POJournalDataGridDated, Me.POJournalDataGridDateDue, Me.POJournalDataGridAccountID, Me.POJournalDataGridTotalAmt, Me.POJournalDataGridTransTypeID, Me.POJournalDataGridDrCrID, Me.POJournalDataGridNameID, Me.POJournalDataGridAddress, Me.POJournalDataGridMemo, Me.POJournalDataGridTableID, Me.POJournalDataGridClassID, Me.POJournalDataGridActDepositedTo, Me.POJournalDataGridProviderID, Me.POJournalDataGridCustomerID, Me.POJournalDataGridPymtMethodID, Me.POJournalDataGridDelivered, Me.POJournalDataGridReconciled, Me.POJournalDataGridLastUpdated})
        Me.POJournalDataGridView.DataSource = Me.POJournalBindingSource
        Me.POJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.POJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.POJournalDataGridView.Name = "POJournalDataGridView"
        Me.POJournalDataGridView.ReadOnly = True
        Me.POJournalDataGridView.RowHeadersVisible = False
        Me.POJournalDataGridView.Size = New System.Drawing.Size(626, 345)
        Me.POJournalDataGridView.TabIndex = 0
        '
        'POJournalDataGridJournalID
        '
        Me.POJournalDataGridJournalID.DataPropertyName = "JournalID"
        Me.POJournalDataGridJournalID.HeaderText = "JournalID"
        Me.POJournalDataGridJournalID.Name = "POJournalDataGridJournalID"
        Me.POJournalDataGridJournalID.ReadOnly = True
        Me.POJournalDataGridJournalID.Visible = False
        '
        'POJournalDataGridJournalNo
        '
        Me.POJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.POJournalDataGridJournalNo.HeaderText = "PO No"
        Me.POJournalDataGridJournalNo.Name = "POJournalDataGridJournalNo"
        Me.POJournalDataGridJournalNo.ReadOnly = True
        '
        'POJournalDataGridDated
        '
        Me.POJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle1.Format = "d"
        Me.POJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle1
        Me.POJournalDataGridDated.HeaderText = "Date"
        Me.POJournalDataGridDated.Name = "POJournalDataGridDated"
        Me.POJournalDataGridDated.ReadOnly = True
        '
        'POJournalDataGridDateDue
        '
        Me.POJournalDataGridDateDue.DataPropertyName = "DateDue"
        DataGridViewCellStyle2.Format = "d"
        Me.POJournalDataGridDateDue.DefaultCellStyle = DataGridViewCellStyle2
        Me.POJournalDataGridDateDue.HeaderText = "Expected Date"
        Me.POJournalDataGridDateDue.Name = "POJournalDataGridDateDue"
        Me.POJournalDataGridDateDue.ReadOnly = True
        '
        'POJournalDataGridAccountID
        '
        Me.POJournalDataGridAccountID.DataPropertyName = "AccountID"
        Me.POJournalDataGridAccountID.DataSource = Me.AccountsBindingSource
        Me.POJournalDataGridAccountID.DisplayMember = "Account"
        Me.POJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.POJournalDataGridAccountID.HeaderText = "Account"
        Me.POJournalDataGridAccountID.Name = "POJournalDataGridAccountID"
        Me.POJournalDataGridAccountID.ReadOnly = True
        Me.POJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.POJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.POJournalDataGridAccountID.ValueMember = "AccountID"
        Me.POJournalDataGridAccountID.Width = 130
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'POJournalDataGridTotalAmt
        '
        Me.POJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = "0.00"
        Me.POJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle3
        Me.POJournalDataGridTotalAmt.HeaderText = "Total"
        Me.POJournalDataGridTotalAmt.Name = "POJournalDataGridTotalAmt"
        Me.POJournalDataGridTotalAmt.ReadOnly = True
        '
        'POJournalDataGridTransTypeID
        '
        Me.POJournalDataGridTransTypeID.DataPropertyName = "TransTypeID"
        Me.POJournalDataGridTransTypeID.HeaderText = "TransTypeID"
        Me.POJournalDataGridTransTypeID.Name = "POJournalDataGridTransTypeID"
        Me.POJournalDataGridTransTypeID.ReadOnly = True
        Me.POJournalDataGridTransTypeID.Visible = False
        '
        'POJournalDataGridDrCrID
        '
        Me.POJournalDataGridDrCrID.DataPropertyName = "DrCrID"
        Me.POJournalDataGridDrCrID.HeaderText = "DrCrID"
        Me.POJournalDataGridDrCrID.Name = "POJournalDataGridDrCrID"
        Me.POJournalDataGridDrCrID.ReadOnly = True
        Me.POJournalDataGridDrCrID.Visible = False
        '
        'POJournalDataGridNameID
        '
        Me.POJournalDataGridNameID.DataPropertyName = "NameID"
        Me.POJournalDataGridNameID.HeaderText = "NameID"
        Me.POJournalDataGridNameID.Name = "POJournalDataGridNameID"
        Me.POJournalDataGridNameID.ReadOnly = True
        Me.POJournalDataGridNameID.Visible = False
        '
        'POJournalDataGridAddress
        '
        Me.POJournalDataGridAddress.DataPropertyName = "Address"
        Me.POJournalDataGridAddress.HeaderText = "Address"
        Me.POJournalDataGridAddress.Name = "POJournalDataGridAddress"
        Me.POJournalDataGridAddress.ReadOnly = True
        Me.POJournalDataGridAddress.Width = 130
        '
        'POJournalDataGridMemo
        '
        Me.POJournalDataGridMemo.DataPropertyName = "Memo"
        Me.POJournalDataGridMemo.HeaderText = "Memo"
        Me.POJournalDataGridMemo.Name = "POJournalDataGridMemo"
        Me.POJournalDataGridMemo.ReadOnly = True
        Me.POJournalDataGridMemo.Width = 180
        '
        'POJournalDataGridTableID
        '
        Me.POJournalDataGridTableID.DataPropertyName = "TableID"
        Me.POJournalDataGridTableID.HeaderText = "TableID"
        Me.POJournalDataGridTableID.Name = "POJournalDataGridTableID"
        Me.POJournalDataGridTableID.ReadOnly = True
        Me.POJournalDataGridTableID.Visible = False
        '
        'POJournalDataGridClassID
        '
        Me.POJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.POJournalDataGridClassID.DataSource = Me.ClassOfTransBindingSource
        Me.POJournalDataGridClassID.DisplayMember = "ClassOfTrans"
        Me.POJournalDataGridClassID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.POJournalDataGridClassID.HeaderText = "Class"
        Me.POJournalDataGridClassID.Name = "POJournalDataGridClassID"
        Me.POJournalDataGridClassID.ReadOnly = True
        Me.POJournalDataGridClassID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.POJournalDataGridClassID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.POJournalDataGridClassID.ValueMember = "ClassID"
        '
        'ClassOfTransBindingSource
        '
        Me.ClassOfTransBindingSource.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource.DataSource = Me.MyDataSet
        '
        'POJournalDataGridActDepositedTo
        '
        Me.POJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.POJournalDataGridActDepositedTo.HeaderText = "ActDepositedTo"
        Me.POJournalDataGridActDepositedTo.Name = "POJournalDataGridActDepositedTo"
        Me.POJournalDataGridActDepositedTo.ReadOnly = True
        Me.POJournalDataGridActDepositedTo.Visible = False
        '
        'POJournalDataGridProviderID
        '
        Me.POJournalDataGridProviderID.DataPropertyName = "ProviderID"
        Me.POJournalDataGridProviderID.HeaderText = "ProviderID"
        Me.POJournalDataGridProviderID.Name = "POJournalDataGridProviderID"
        Me.POJournalDataGridProviderID.ReadOnly = True
        Me.POJournalDataGridProviderID.Visible = False
        '
        'POJournalDataGridCustomerID
        '
        Me.POJournalDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.POJournalDataGridCustomerID.HeaderText = "CustomerID"
        Me.POJournalDataGridCustomerID.Name = "POJournalDataGridCustomerID"
        Me.POJournalDataGridCustomerID.ReadOnly = True
        Me.POJournalDataGridCustomerID.Visible = False
        '
        'POJournalDataGridPymtMethodID
        '
        Me.POJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.POJournalDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.POJournalDataGridPymtMethodID.Name = "POJournalDataGridPymtMethodID"
        Me.POJournalDataGridPymtMethodID.ReadOnly = True
        Me.POJournalDataGridPymtMethodID.Visible = False
        '
        'POJournalDataGridDelivered
        '
        Me.POJournalDataGridDelivered.DataPropertyName = "Delivered"
        Me.POJournalDataGridDelivered.HeaderText = "Delivered"
        Me.POJournalDataGridDelivered.Name = "POJournalDataGridDelivered"
        Me.POJournalDataGridDelivered.ReadOnly = True
        Me.POJournalDataGridDelivered.Visible = False
        '
        'POJournalDataGridReconciled
        '
        Me.POJournalDataGridReconciled.DataPropertyName = "Reconciled"
        Me.POJournalDataGridReconciled.HeaderText = "Reconciled"
        Me.POJournalDataGridReconciled.Name = "POJournalDataGridReconciled"
        Me.POJournalDataGridReconciled.ReadOnly = True
        Me.POJournalDataGridReconciled.Visible = False
        '
        'POJournalDataGridLastUpdated
        '
        Me.POJournalDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.POJournalDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.POJournalDataGridLastUpdated.Name = "POJournalDataGridLastUpdated"
        Me.POJournalDataGridLastUpdated.ReadOnly = True
        Me.POJournalDataGridLastUpdated.Visible = False
        '
        'POJournalBindingSource
        '
        Me.POJournalBindingSource.DataMember = "Journal"
        Me.POJournalBindingSource.DataSource = Me.MyDataSet
        '
        'SplitContainer5
        '
        Me.SplitContainer5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer5.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer5.IsSplitterFixed = True
        Me.SplitContainer5.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer5.Name = "SplitContainer5"
        Me.SplitContainer5.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer5.Panel1
        '
        Me.SplitContainer5.Panel1.Controls.Add(Me.NewPOButton)
        Me.SplitContainer5.Panel1.Controls.Add(Me.ClonePOButton)
        Me.SplitContainer5.Panel1.Controls.Add(Me.EditPOButton)
        '
        'SplitContainer5.Panel2
        '
        Me.SplitContainer5.Panel2.Controls.Add(Me.DeletePOButton)
        Me.SplitContainer5.Size = New System.Drawing.Size(86, 345)
        Me.SplitContainer5.SplitterDistance = 270
        Me.SplitContainer5.TabIndex = 12
        '
        'NewPOButton
        '
        Me.NewPOButton.Location = New System.Drawing.Point(7, 12)
        Me.NewPOButton.Name = "NewPOButton"
        Me.NewPOButton.Size = New System.Drawing.Size(75, 23)
        Me.NewPOButton.TabIndex = 6
        Me.NewPOButton.Text = "Add New"
        Me.NewPOButton.UseVisualStyleBackColor = True
        '
        'ClonePOButton
        '
        Me.ClonePOButton.Location = New System.Drawing.Point(7, 70)
        Me.ClonePOButton.Name = "ClonePOButton"
        Me.ClonePOButton.Size = New System.Drawing.Size(75, 23)
        Me.ClonePOButton.TabIndex = 8
        Me.ClonePOButton.Text = "Clone"
        Me.ClonePOButton.UseVisualStyleBackColor = True
        '
        'EditPOButton
        '
        Me.EditPOButton.Location = New System.Drawing.Point(7, 41)
        Me.EditPOButton.Name = "EditPOButton"
        Me.EditPOButton.Size = New System.Drawing.Size(75, 23)
        Me.EditPOButton.TabIndex = 7
        Me.EditPOButton.Text = "Details"
        Me.EditPOButton.UseVisualStyleBackColor = True
        '
        'DeletePOButton
        '
        Me.DeletePOButton.Location = New System.Drawing.Point(7, 12)
        Me.DeletePOButton.Name = "DeletePOButton"
        Me.DeletePOButton.Size = New System.Drawing.Size(75, 23)
        Me.DeletePOButton.TabIndex = 10
        Me.DeletePOButton.Text = "Delete"
        Me.DeletePOButton.UseVisualStyleBackColor = True
        '
        'BillTab
        '
        Me.BillTab.Controls.Add(Me.SplitContainer2)
        Me.BillTab.Location = New System.Drawing.Point(4, 22)
        Me.BillTab.Name = "BillTab"
        Me.BillTab.Padding = New System.Windows.Forms.Padding(3)
        Me.BillTab.Size = New System.Drawing.Size(730, 355)
        Me.BillTab.TabIndex = 1
        Me.BillTab.Text = "Bills Recieved"
        Me.BillTab.UseVisualStyleBackColor = True
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(3, 3)
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.BillsJournalDataGridView)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.SplitContainer6)
        Me.SplitContainer2.Size = New System.Drawing.Size(724, 349)
        Me.SplitContainer2.SplitterDistance = 630
        Me.SplitContainer2.TabIndex = 0
        '
        'BillsJournalDataGridView
        '
        Me.BillsJournalDataGridView.AllowUserToAddRows = False
        Me.BillsJournalDataGridView.AllowUserToDeleteRows = False
        Me.BillsJournalDataGridView.AllowUserToOrderColumns = True
        Me.BillsJournalDataGridView.AutoGenerateColumns = False
        Me.BillsJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.BillsJournalDataGridJournalID, Me.BillsJournalDataGridJournalNo, Me.BillsJournalDataGridDated, Me.BillsJournalDataGridDateDue, Me.BillsJournalDataGridTransTypeID, Me.BillsJournalDataGridAccountID, Me.BillsJournalDataGridDrCrID, Me.BillsJournalDataGridTotalAmt, Me.BillsJournalDataGridNameID, Me.BillsJournalDataGridAddress, Me.BillsJournalDataGridMemo, Me.BillsJournalDataGridTableID, Me.BillsJournalDataGridClassID, Me.BillsJournalDataGridActDepositedTo, Me.BillsJournalDataGridProviderID, Me.BillsJournalDataGridCustomerID, Me.BillsJournalDataGridPymtMethodID, Me.BillsJournalDataGridPaid, Me.BillsJournalDataGridReconciled, Me.BillsJournalDataGridLastUpdated})
        Me.BillsJournalDataGridView.DataSource = Me.BillsJournalBindingSource
        Me.BillsJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.BillsJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.BillsJournalDataGridView.Name = "BillsJournalDataGridView"
        Me.BillsJournalDataGridView.ReadOnly = True
        Me.BillsJournalDataGridView.RowHeadersVisible = False
        Me.BillsJournalDataGridView.Size = New System.Drawing.Size(626, 345)
        Me.BillsJournalDataGridView.TabIndex = 0
        '
        'BillsJournalDataGridJournalID
        '
        Me.BillsJournalDataGridJournalID.DataPropertyName = "JournalID"
        Me.BillsJournalDataGridJournalID.HeaderText = "JournalID"
        Me.BillsJournalDataGridJournalID.Name = "BillsJournalDataGridJournalID"
        Me.BillsJournalDataGridJournalID.ReadOnly = True
        Me.BillsJournalDataGridJournalID.Visible = False
        '
        'BillsJournalDataGridJournalNo
        '
        Me.BillsJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.BillsJournalDataGridJournalNo.HeaderText = "Ref No"
        Me.BillsJournalDataGridJournalNo.Name = "BillsJournalDataGridJournalNo"
        Me.BillsJournalDataGridJournalNo.ReadOnly = True
        '
        'BillsJournalDataGridDated
        '
        Me.BillsJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle4.Format = "d"
        Me.BillsJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle4
        Me.BillsJournalDataGridDated.HeaderText = "Date"
        Me.BillsJournalDataGridDated.Name = "BillsJournalDataGridDated"
        Me.BillsJournalDataGridDated.ReadOnly = True
        '
        'BillsJournalDataGridDateDue
        '
        Me.BillsJournalDataGridDateDue.DataPropertyName = "DateDue"
        DataGridViewCellStyle5.Format = "d"
        Me.BillsJournalDataGridDateDue.DefaultCellStyle = DataGridViewCellStyle5
        Me.BillsJournalDataGridDateDue.HeaderText = "Bill Due"
        Me.BillsJournalDataGridDateDue.Name = "BillsJournalDataGridDateDue"
        Me.BillsJournalDataGridDateDue.ReadOnly = True
        '
        'BillsJournalDataGridTransTypeID
        '
        Me.BillsJournalDataGridTransTypeID.DataPropertyName = "TransTypeID"
        Me.BillsJournalDataGridTransTypeID.HeaderText = "TransTypeID"
        Me.BillsJournalDataGridTransTypeID.Name = "BillsJournalDataGridTransTypeID"
        Me.BillsJournalDataGridTransTypeID.ReadOnly = True
        Me.BillsJournalDataGridTransTypeID.Visible = False
        '
        'BillsJournalDataGridAccountID
        '
        Me.BillsJournalDataGridAccountID.DataPropertyName = "AccountID"
        Me.BillsJournalDataGridAccountID.DataSource = Me.AccountsBindingSource1
        Me.BillsJournalDataGridAccountID.DisplayMember = "Account"
        Me.BillsJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.BillsJournalDataGridAccountID.HeaderText = "Account"
        Me.BillsJournalDataGridAccountID.Name = "BillsJournalDataGridAccountID"
        Me.BillsJournalDataGridAccountID.ReadOnly = True
        Me.BillsJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.BillsJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.BillsJournalDataGridAccountID.ValueMember = "AccountID"
        Me.BillsJournalDataGridAccountID.Width = 130
        '
        'AccountsBindingSource1
        '
        Me.AccountsBindingSource1.DataMember = "Accounts"
        Me.AccountsBindingSource1.DataSource = Me.MyDataSet
        '
        'BillsJournalDataGridDrCrID
        '
        Me.BillsJournalDataGridDrCrID.DataPropertyName = "DrCrID"
        Me.BillsJournalDataGridDrCrID.HeaderText = "DrCrID"
        Me.BillsJournalDataGridDrCrID.Name = "BillsJournalDataGridDrCrID"
        Me.BillsJournalDataGridDrCrID.ReadOnly = True
        Me.BillsJournalDataGridDrCrID.Visible = False
        '
        'BillsJournalDataGridTotalAmt
        '
        Me.BillsJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0.00"
        Me.BillsJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle6
        Me.BillsJournalDataGridTotalAmt.HeaderText = "Total"
        Me.BillsJournalDataGridTotalAmt.Name = "BillsJournalDataGridTotalAmt"
        Me.BillsJournalDataGridTotalAmt.ReadOnly = True
        '
        'BillsJournalDataGridNameID
        '
        Me.BillsJournalDataGridNameID.DataPropertyName = "NameID"
        Me.BillsJournalDataGridNameID.HeaderText = "NameID"
        Me.BillsJournalDataGridNameID.Name = "BillsJournalDataGridNameID"
        Me.BillsJournalDataGridNameID.ReadOnly = True
        Me.BillsJournalDataGridNameID.Visible = False
        '
        'BillsJournalDataGridAddress
        '
        Me.BillsJournalDataGridAddress.DataPropertyName = "Address"
        Me.BillsJournalDataGridAddress.HeaderText = "Address"
        Me.BillsJournalDataGridAddress.Name = "BillsJournalDataGridAddress"
        Me.BillsJournalDataGridAddress.ReadOnly = True
        Me.BillsJournalDataGridAddress.Width = 130
        '
        'BillsJournalDataGridMemo
        '
        Me.BillsJournalDataGridMemo.DataPropertyName = "Memo"
        Me.BillsJournalDataGridMemo.HeaderText = "Memo"
        Me.BillsJournalDataGridMemo.Name = "BillsJournalDataGridMemo"
        Me.BillsJournalDataGridMemo.ReadOnly = True
        Me.BillsJournalDataGridMemo.Width = 180
        '
        'BillsJournalDataGridTableID
        '
        Me.BillsJournalDataGridTableID.DataPropertyName = "TableID"
        Me.BillsJournalDataGridTableID.HeaderText = "TableID"
        Me.BillsJournalDataGridTableID.Name = "BillsJournalDataGridTableID"
        Me.BillsJournalDataGridTableID.ReadOnly = True
        Me.BillsJournalDataGridTableID.Visible = False
        '
        'BillsJournalDataGridClassID
        '
        Me.BillsJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.BillsJournalDataGridClassID.DataSource = Me.ClassOfTransBindingSource1
        Me.BillsJournalDataGridClassID.DisplayMember = "ClassOfTrans"
        Me.BillsJournalDataGridClassID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.BillsJournalDataGridClassID.HeaderText = "Class"
        Me.BillsJournalDataGridClassID.Name = "BillsJournalDataGridClassID"
        Me.BillsJournalDataGridClassID.ReadOnly = True
        Me.BillsJournalDataGridClassID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.BillsJournalDataGridClassID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.BillsJournalDataGridClassID.ValueMember = "ClassID"
        '
        'ClassOfTransBindingSource1
        '
        Me.ClassOfTransBindingSource1.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource1.DataSource = Me.MyDataSet
        '
        'BillsJournalDataGridActDepositedTo
        '
        Me.BillsJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.BillsJournalDataGridActDepositedTo.HeaderText = "ActDepositedTo"
        Me.BillsJournalDataGridActDepositedTo.Name = "BillsJournalDataGridActDepositedTo"
        Me.BillsJournalDataGridActDepositedTo.ReadOnly = True
        Me.BillsJournalDataGridActDepositedTo.Visible = False
        '
        'BillsJournalDataGridProviderID
        '
        Me.BillsJournalDataGridProviderID.DataPropertyName = "ProviderID"
        Me.BillsJournalDataGridProviderID.HeaderText = "ProviderID"
        Me.BillsJournalDataGridProviderID.Name = "BillsJournalDataGridProviderID"
        Me.BillsJournalDataGridProviderID.ReadOnly = True
        Me.BillsJournalDataGridProviderID.Visible = False
        '
        'BillsJournalDataGridCustomerID
        '
        Me.BillsJournalDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.BillsJournalDataGridCustomerID.HeaderText = "CustomerID"
        Me.BillsJournalDataGridCustomerID.Name = "BillsJournalDataGridCustomerID"
        Me.BillsJournalDataGridCustomerID.ReadOnly = True
        Me.BillsJournalDataGridCustomerID.Visible = False
        '
        'BillsJournalDataGridPymtMethodID
        '
        Me.BillsJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.BillsJournalDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.BillsJournalDataGridPymtMethodID.Name = "BillsJournalDataGridPymtMethodID"
        Me.BillsJournalDataGridPymtMethodID.ReadOnly = True
        Me.BillsJournalDataGridPymtMethodID.Visible = False
        '
        'BillsJournalDataGridPaid
        '
        Me.BillsJournalDataGridPaid.DataPropertyName = "Paid"
        Me.BillsJournalDataGridPaid.HeaderText = "Paid"
        Me.BillsJournalDataGridPaid.Name = "BillsJournalDataGridPaid"
        Me.BillsJournalDataGridPaid.ReadOnly = True
        Me.BillsJournalDataGridPaid.Visible = False
        '
        'BillsJournalDataGridReconciled
        '
        Me.BillsJournalDataGridReconciled.DataPropertyName = "Reconciled"
        Me.BillsJournalDataGridReconciled.HeaderText = "Reconciled"
        Me.BillsJournalDataGridReconciled.Name = "BillsJournalDataGridReconciled"
        Me.BillsJournalDataGridReconciled.ReadOnly = True
        Me.BillsJournalDataGridReconciled.Visible = False
        '
        'BillsJournalDataGridLastUpdated
        '
        Me.BillsJournalDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.BillsJournalDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.BillsJournalDataGridLastUpdated.Name = "BillsJournalDataGridLastUpdated"
        Me.BillsJournalDataGridLastUpdated.ReadOnly = True
        Me.BillsJournalDataGridLastUpdated.Visible = False
        '
        'BillsJournalBindingSource
        '
        Me.BillsJournalBindingSource.DataMember = "Journal"
        Me.BillsJournalBindingSource.DataSource = Me.MyDataSet
        '
        'SplitContainer6
        '
        Me.SplitContainer6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer6.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer6.IsSplitterFixed = True
        Me.SplitContainer6.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer6.Name = "SplitContainer6"
        Me.SplitContainer6.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer6.Panel1
        '
        Me.SplitContainer6.Panel1.Controls.Add(Me.NewBillButton)
        Me.SplitContainer6.Panel1.Controls.Add(Me.CloneBillButton)
        Me.SplitContainer6.Panel1.Controls.Add(Me.EditBillButton)
        '
        'SplitContainer6.Panel2
        '
        Me.SplitContainer6.Panel2.Controls.Add(Me.DeleteBillButton)
        Me.SplitContainer6.Size = New System.Drawing.Size(86, 345)
        Me.SplitContainer6.SplitterDistance = 270
        Me.SplitContainer6.TabIndex = 17
        '
        'NewBillButton
        '
        Me.NewBillButton.Location = New System.Drawing.Point(7, 12)
        Me.NewBillButton.Name = "NewBillButton"
        Me.NewBillButton.Size = New System.Drawing.Size(75, 23)
        Me.NewBillButton.TabIndex = 12
        Me.NewBillButton.Text = "Add New"
        Me.NewBillButton.UseVisualStyleBackColor = True
        '
        'CloneBillButton
        '
        Me.CloneBillButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneBillButton.Name = "CloneBillButton"
        Me.CloneBillButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneBillButton.TabIndex = 14
        Me.CloneBillButton.Text = "Clone"
        Me.CloneBillButton.UseVisualStyleBackColor = True
        '
        'EditBillButton
        '
        Me.EditBillButton.Location = New System.Drawing.Point(7, 41)
        Me.EditBillButton.Name = "EditBillButton"
        Me.EditBillButton.Size = New System.Drawing.Size(75, 23)
        Me.EditBillButton.TabIndex = 13
        Me.EditBillButton.Text = "Details"
        Me.EditBillButton.UseVisualStyleBackColor = True
        '
        'DeleteBillButton
        '
        Me.DeleteBillButton.Location = New System.Drawing.Point(7, 12)
        Me.DeleteBillButton.Name = "DeleteBillButton"
        Me.DeleteBillButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteBillButton.TabIndex = 15
        Me.DeleteBillButton.Text = "Delete"
        Me.DeleteBillButton.UseVisualStyleBackColor = True
        '
        'PaymentsTab
        '
        Me.PaymentsTab.Controls.Add(Me.SplitContainer3)
        Me.PaymentsTab.Location = New System.Drawing.Point(4, 22)
        Me.PaymentsTab.Name = "PaymentsTab"
        Me.PaymentsTab.Padding = New System.Windows.Forms.Padding(3)
        Me.PaymentsTab.Size = New System.Drawing.Size(730, 355)
        Me.PaymentsTab.TabIndex = 2
        Me.PaymentsTab.Text = "Bills Payment"
        Me.PaymentsTab.UseVisualStyleBackColor = True
        '
        'SplitContainer3
        '
        Me.SplitContainer3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer3.IsSplitterFixed = True
        Me.SplitContainer3.Location = New System.Drawing.Point(3, 3)
        Me.SplitContainer3.Name = "SplitContainer3"
        '
        'SplitContainer3.Panel1
        '
        Me.SplitContainer3.Panel1.Controls.Add(Me.PaymentsJournalDataGridView)
        '
        'SplitContainer3.Panel2
        '
        Me.SplitContainer3.Panel2.Controls.Add(Me.SplitContainer7)
        Me.SplitContainer3.Size = New System.Drawing.Size(724, 349)
        Me.SplitContainer3.SplitterDistance = 630
        Me.SplitContainer3.TabIndex = 0
        '
        'PaymentsJournalDataGridView
        '
        Me.PaymentsJournalDataGridView.AllowUserToAddRows = False
        Me.PaymentsJournalDataGridView.AllowUserToDeleteRows = False
        Me.PaymentsJournalDataGridView.AllowUserToOrderColumns = True
        Me.PaymentsJournalDataGridView.AutoGenerateColumns = False
        Me.PaymentsJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PaymentsJournalDataGridJournalID, Me.PaymentsJournalDataGridJournalNo, Me.PaymentsJournalDataGridDated, Me.PaymentsJournalDataGridChequeNo, Me.PaymentsJournalDataGridTransTypeID, Me.PaymentsJournalDataGridAccountID, Me.PaymentsJournalDataGridActDepositedTo, Me.PaymentsJournalDataGridTotalAmt, Me.PaymentsJournalDataGridDrCrID, Me.PaymentsJournalDataGridNameID, Me.PaymentsJournalDataGridTableID, Me.PaymentsJournalDataGridPymtMethodID, Me.PaymentsJournalDataGridClassID, Me.PaymentsJournalDataGridProviderID, Me.PaymentsJournalDataGridCustomerID, Me.PaymentsJournalDataGridReconciled, Me.PaymentsJournalDataGridLastUpdated})
        Me.PaymentsJournalDataGridView.DataSource = Me.PaymentsJournalBindingSource
        Me.PaymentsJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PaymentsJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.PaymentsJournalDataGridView.Name = "PaymentsJournalDataGridView"
        Me.PaymentsJournalDataGridView.ReadOnly = True
        Me.PaymentsJournalDataGridView.RowHeadersVisible = False
        Me.PaymentsJournalDataGridView.Size = New System.Drawing.Size(626, 345)
        Me.PaymentsJournalDataGridView.TabIndex = 0
        '
        'PaymentsJournalDataGridJournalID
        '
        Me.PaymentsJournalDataGridJournalID.DataPropertyName = "JournalID"
        Me.PaymentsJournalDataGridJournalID.HeaderText = "JournalID"
        Me.PaymentsJournalDataGridJournalID.Name = "PaymentsJournalDataGridJournalID"
        Me.PaymentsJournalDataGridJournalID.ReadOnly = True
        Me.PaymentsJournalDataGridJournalID.Visible = False
        '
        'PaymentsJournalDataGridJournalNo
        '
        Me.PaymentsJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.PaymentsJournalDataGridJournalNo.HeaderText = "Number"
        Me.PaymentsJournalDataGridJournalNo.Name = "PaymentsJournalDataGridJournalNo"
        Me.PaymentsJournalDataGridJournalNo.ReadOnly = True
        '
        'PaymentsJournalDataGridDated
        '
        Me.PaymentsJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle7.Format = "d"
        Me.PaymentsJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle7
        Me.PaymentsJournalDataGridDated.HeaderText = "Date"
        Me.PaymentsJournalDataGridDated.Name = "PaymentsJournalDataGridDated"
        Me.PaymentsJournalDataGridDated.ReadOnly = True
        '
        'PaymentsJournalDataGridChequeNo
        '
        Me.PaymentsJournalDataGridChequeNo.DataPropertyName = "ChequeNo"
        Me.PaymentsJournalDataGridChequeNo.HeaderText = "Cheque No"
        Me.PaymentsJournalDataGridChequeNo.Name = "PaymentsJournalDataGridChequeNo"
        Me.PaymentsJournalDataGridChequeNo.ReadOnly = True
        '
        'PaymentsJournalDataGridTransTypeID
        '
        Me.PaymentsJournalDataGridTransTypeID.DataPropertyName = "TransTypeID"
        Me.PaymentsJournalDataGridTransTypeID.HeaderText = "TransTypeID"
        Me.PaymentsJournalDataGridTransTypeID.Name = "PaymentsJournalDataGridTransTypeID"
        Me.PaymentsJournalDataGridTransTypeID.ReadOnly = True
        Me.PaymentsJournalDataGridTransTypeID.Visible = False
        '
        'PaymentsJournalDataGridAccountID
        '
        Me.PaymentsJournalDataGridAccountID.DataPropertyName = "AccountID"
        Me.PaymentsJournalDataGridAccountID.DataSource = Me.AccountsBindingSource2
        Me.PaymentsJournalDataGridAccountID.DisplayMember = "Account"
        Me.PaymentsJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.PaymentsJournalDataGridAccountID.HeaderText = "Account"
        Me.PaymentsJournalDataGridAccountID.Name = "PaymentsJournalDataGridAccountID"
        Me.PaymentsJournalDataGridAccountID.ReadOnly = True
        Me.PaymentsJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PaymentsJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.PaymentsJournalDataGridAccountID.ValueMember = "AccountID"
        Me.PaymentsJournalDataGridAccountID.Width = 150
        '
        'AccountsBindingSource2
        '
        Me.AccountsBindingSource2.DataMember = "Accounts"
        Me.AccountsBindingSource2.DataSource = Me.MyDataSet
        '
        'PaymentsJournalDataGridActDepositedTo
        '
        Me.PaymentsJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.PaymentsJournalDataGridActDepositedTo.DataSource = Me.AccountsBindingSource3
        Me.PaymentsJournalDataGridActDepositedTo.DisplayMember = "Account"
        Me.PaymentsJournalDataGridActDepositedTo.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.PaymentsJournalDataGridActDepositedTo.HeaderText = "Deposited-To"
        Me.PaymentsJournalDataGridActDepositedTo.Name = "PaymentsJournalDataGridActDepositedTo"
        Me.PaymentsJournalDataGridActDepositedTo.ReadOnly = True
        Me.PaymentsJournalDataGridActDepositedTo.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PaymentsJournalDataGridActDepositedTo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.PaymentsJournalDataGridActDepositedTo.ValueMember = "AccountID"
        Me.PaymentsJournalDataGridActDepositedTo.Width = 150
        '
        'AccountsBindingSource3
        '
        Me.AccountsBindingSource3.DataMember = "Accounts"
        Me.AccountsBindingSource3.DataSource = Me.MyDataSet
        '
        'PaymentsJournalDataGridTotalAmt
        '
        Me.PaymentsJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle8.Format = "N2"
        DataGridViewCellStyle8.NullValue = "0.00"
        Me.PaymentsJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle8
        Me.PaymentsJournalDataGridTotalAmt.HeaderText = "Total"
        Me.PaymentsJournalDataGridTotalAmt.Name = "PaymentsJournalDataGridTotalAmt"
        Me.PaymentsJournalDataGridTotalAmt.ReadOnly = True
        '
        'PaymentsJournalDataGridDrCrID
        '
        Me.PaymentsJournalDataGridDrCrID.DataPropertyName = "DrCrID"
        Me.PaymentsJournalDataGridDrCrID.HeaderText = "DrCrID"
        Me.PaymentsJournalDataGridDrCrID.Name = "PaymentsJournalDataGridDrCrID"
        Me.PaymentsJournalDataGridDrCrID.ReadOnly = True
        Me.PaymentsJournalDataGridDrCrID.Visible = False
        '
        'PaymentsJournalDataGridNameID
        '
        Me.PaymentsJournalDataGridNameID.DataPropertyName = "NameID"
        Me.PaymentsJournalDataGridNameID.HeaderText = "NameID"
        Me.PaymentsJournalDataGridNameID.Name = "PaymentsJournalDataGridNameID"
        Me.PaymentsJournalDataGridNameID.ReadOnly = True
        Me.PaymentsJournalDataGridNameID.Visible = False
        '
        'PaymentsJournalDataGridTableID
        '
        Me.PaymentsJournalDataGridTableID.DataPropertyName = "TableID"
        Me.PaymentsJournalDataGridTableID.HeaderText = "TableID"
        Me.PaymentsJournalDataGridTableID.Name = "PaymentsJournalDataGridTableID"
        Me.PaymentsJournalDataGridTableID.ReadOnly = True
        Me.PaymentsJournalDataGridTableID.Visible = False
        '
        'PaymentsJournalDataGridPymtMethodID
        '
        Me.PaymentsJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.PaymentsJournalDataGridPymtMethodID.DataSource = Me.PymtMethodBindingSource
        Me.PaymentsJournalDataGridPymtMethodID.DisplayMember = "PymtMethod"
        Me.PaymentsJournalDataGridPymtMethodID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.PaymentsJournalDataGridPymtMethodID.HeaderText = "Pymt Method"
        Me.PaymentsJournalDataGridPymtMethodID.Name = "PaymentsJournalDataGridPymtMethodID"
        Me.PaymentsJournalDataGridPymtMethodID.ReadOnly = True
        Me.PaymentsJournalDataGridPymtMethodID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PaymentsJournalDataGridPymtMethodID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.PaymentsJournalDataGridPymtMethodID.ValueMember = "PymtMethodID"
        Me.PaymentsJournalDataGridPymtMethodID.Width = 130
        '
        'PymtMethodBindingSource
        '
        Me.PymtMethodBindingSource.DataMember = "PymtMethod"
        Me.PymtMethodBindingSource.DataSource = Me.MyDataSet
        '
        'PaymentsJournalDataGridClassID
        '
        Me.PaymentsJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.PaymentsJournalDataGridClassID.HeaderText = "ClassID"
        Me.PaymentsJournalDataGridClassID.Name = "PaymentsJournalDataGridClassID"
        Me.PaymentsJournalDataGridClassID.ReadOnly = True
        Me.PaymentsJournalDataGridClassID.Visible = False
        '
        'PaymentsJournalDataGridProviderID
        '
        Me.PaymentsJournalDataGridProviderID.DataPropertyName = "ProviderID"
        Me.PaymentsJournalDataGridProviderID.HeaderText = "ProviderID"
        Me.PaymentsJournalDataGridProviderID.Name = "PaymentsJournalDataGridProviderID"
        Me.PaymentsJournalDataGridProviderID.ReadOnly = True
        Me.PaymentsJournalDataGridProviderID.Visible = False
        '
        'PaymentsJournalDataGridCustomerID
        '
        Me.PaymentsJournalDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.PaymentsJournalDataGridCustomerID.HeaderText = "CustomerID"
        Me.PaymentsJournalDataGridCustomerID.Name = "PaymentsJournalDataGridCustomerID"
        Me.PaymentsJournalDataGridCustomerID.ReadOnly = True
        Me.PaymentsJournalDataGridCustomerID.Visible = False
        '
        'PaymentsJournalDataGridReconciled
        '
        Me.PaymentsJournalDataGridReconciled.DataPropertyName = "Reconciled"
        Me.PaymentsJournalDataGridReconciled.HeaderText = "Reconciled"
        Me.PaymentsJournalDataGridReconciled.Name = "PaymentsJournalDataGridReconciled"
        Me.PaymentsJournalDataGridReconciled.ReadOnly = True
        Me.PaymentsJournalDataGridReconciled.Visible = False
        '
        'PaymentsJournalDataGridLastUpdated
        '
        Me.PaymentsJournalDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.PaymentsJournalDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.PaymentsJournalDataGridLastUpdated.Name = "PaymentsJournalDataGridLastUpdated"
        Me.PaymentsJournalDataGridLastUpdated.ReadOnly = True
        Me.PaymentsJournalDataGridLastUpdated.Visible = False
        '
        'PaymentsJournalBindingSource
        '
        Me.PaymentsJournalBindingSource.DataMember = "Journal"
        Me.PaymentsJournalBindingSource.DataSource = Me.MyDataSet
        '
        'SplitContainer7
        '
        Me.SplitContainer7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer7.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer7.IsSplitterFixed = True
        Me.SplitContainer7.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer7.Name = "SplitContainer7"
        Me.SplitContainer7.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer7.Panel1
        '
        Me.SplitContainer7.Panel1.Controls.Add(Me.NewPymtButton)
        Me.SplitContainer7.Panel1.Controls.Add(Me.ClonePymtButton)
        Me.SplitContainer7.Panel1.Controls.Add(Me.EditPymtButton)
        '
        'SplitContainer7.Panel2
        '
        Me.SplitContainer7.Panel2.Controls.Add(Me.DeletePymtButton)
        Me.SplitContainer7.Size = New System.Drawing.Size(86, 345)
        Me.SplitContainer7.SplitterDistance = 270
        Me.SplitContainer7.TabIndex = 17
        '
        'NewPymtButton
        '
        Me.NewPymtButton.Location = New System.Drawing.Point(7, 12)
        Me.NewPymtButton.Name = "NewPymtButton"
        Me.NewPymtButton.Size = New System.Drawing.Size(75, 23)
        Me.NewPymtButton.TabIndex = 12
        Me.NewPymtButton.Text = "Add New"
        Me.NewPymtButton.UseVisualStyleBackColor = True
        '
        'ClonePymtButton
        '
        Me.ClonePymtButton.Location = New System.Drawing.Point(7, 70)
        Me.ClonePymtButton.Name = "ClonePymtButton"
        Me.ClonePymtButton.Size = New System.Drawing.Size(75, 23)
        Me.ClonePymtButton.TabIndex = 14
        Me.ClonePymtButton.Text = "Clone"
        Me.ClonePymtButton.UseVisualStyleBackColor = True
        '
        'EditPymtButton
        '
        Me.EditPymtButton.Location = New System.Drawing.Point(7, 41)
        Me.EditPymtButton.Name = "EditPymtButton"
        Me.EditPymtButton.Size = New System.Drawing.Size(75, 23)
        Me.EditPymtButton.TabIndex = 13
        Me.EditPymtButton.Text = "Details"
        Me.EditPymtButton.UseVisualStyleBackColor = True
        '
        'DeletePymtButton
        '
        Me.DeletePymtButton.Location = New System.Drawing.Point(7, 12)
        Me.DeletePymtButton.Name = "DeletePymtButton"
        Me.DeletePymtButton.Size = New System.Drawing.Size(75, 23)
        Me.DeletePymtButton.TabIndex = 15
        Me.DeletePymtButton.Text = "Delete"
        Me.DeletePymtButton.UseVisualStyleBackColor = True
        '
        'DrNoteTab
        '
        Me.DrNoteTab.Controls.Add(Me.SplitContainer4)
        Me.DrNoteTab.Location = New System.Drawing.Point(4, 22)
        Me.DrNoteTab.Name = "DrNoteTab"
        Me.DrNoteTab.Padding = New System.Windows.Forms.Padding(3)
        Me.DrNoteTab.Size = New System.Drawing.Size(730, 355)
        Me.DrNoteTab.TabIndex = 3
        Me.DrNoteTab.Text = "Debit Notes"
        Me.DrNoteTab.UseVisualStyleBackColor = True
        '
        'SplitContainer4
        '
        Me.SplitContainer4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer4.IsSplitterFixed = True
        Me.SplitContainer4.Location = New System.Drawing.Point(3, 3)
        Me.SplitContainer4.Name = "SplitContainer4"
        '
        'SplitContainer4.Panel1
        '
        Me.SplitContainer4.Panel1.Controls.Add(Me.DrNotesJournalDataGridView)
        '
        'SplitContainer4.Panel2
        '
        Me.SplitContainer4.Panel2.Controls.Add(Me.SplitContainer8)
        Me.SplitContainer4.Size = New System.Drawing.Size(724, 349)
        Me.SplitContainer4.SplitterDistance = 630
        Me.SplitContainer4.TabIndex = 0
        '
        'DrNotesJournalDataGridView
        '
        Me.DrNotesJournalDataGridView.AllowUserToAddRows = False
        Me.DrNotesJournalDataGridView.AllowUserToDeleteRows = False
        Me.DrNotesJournalDataGridView.AllowUserToOrderColumns = True
        Me.DrNotesJournalDataGridView.AutoGenerateColumns = False
        Me.DrNotesJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DrNotesJournalDataGridJournalID, Me.DrNotesJournalDataGridDated, Me.DrNotesJournalDataGridJournalNo, Me.DrNotesJournalDataGridChequeNo, Me.DrNotesJournalDataGridTransTypeID, Me.DrNotesJournalDataGridAccountID, Me.DrNotesJournalDataGridDrCrID, Me.DrNotesJournalDataGridTotalAmt, Me.DrNotesJournalDataGridNameID, Me.DrNotesJournalDataGridAddress, Me.DrNotesJournalDataGridMemo, Me.DrNotesJournalDataGridTableID, Me.DrNotesJournalDataGridClassID, Me.DrNotesJournalDataGridActDepositedTo, Me.DrNotesJournalDataGridProviderID, Me.DrNotesJournalDataGridCustomerID, Me.DrNotesJournalDataGridPymtMethodID, Me.DrNotesJournalDataGridReconciled, Me.DrNotesJournalDataGridLastUpdated})
        Me.DrNotesJournalDataGridView.DataSource = Me.DrNotesJournalBindingSource
        Me.DrNotesJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DrNotesJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.DrNotesJournalDataGridView.Name = "DrNotesJournalDataGridView"
        Me.DrNotesJournalDataGridView.ReadOnly = True
        Me.DrNotesJournalDataGridView.RowHeadersVisible = False
        Me.DrNotesJournalDataGridView.Size = New System.Drawing.Size(626, 345)
        Me.DrNotesJournalDataGridView.TabIndex = 0
        '
        'DrNotesJournalDataGridJournalID
        '
        Me.DrNotesJournalDataGridJournalID.DataPropertyName = "JournalID"
        Me.DrNotesJournalDataGridJournalID.HeaderText = "JournalID"
        Me.DrNotesJournalDataGridJournalID.Name = "DrNotesJournalDataGridJournalID"
        Me.DrNotesJournalDataGridJournalID.ReadOnly = True
        Me.DrNotesJournalDataGridJournalID.Visible = False
        '
        'DrNotesJournalDataGridDated
        '
        Me.DrNotesJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle9.Format = "d"
        Me.DrNotesJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle9
        Me.DrNotesJournalDataGridDated.HeaderText = "Date"
        Me.DrNotesJournalDataGridDated.Name = "DrNotesJournalDataGridDated"
        Me.DrNotesJournalDataGridDated.ReadOnly = True
        '
        'DrNotesJournalDataGridJournalNo
        '
        Me.DrNotesJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.DrNotesJournalDataGridJournalNo.HeaderText = "Debit No"
        Me.DrNotesJournalDataGridJournalNo.Name = "DrNotesJournalDataGridJournalNo"
        Me.DrNotesJournalDataGridJournalNo.ReadOnly = True
        '
        'DrNotesJournalDataGridChequeNo
        '
        Me.DrNotesJournalDataGridChequeNo.DataPropertyName = "ChequeNo"
        Me.DrNotesJournalDataGridChequeNo.HeaderText = "Cheque No"
        Me.DrNotesJournalDataGridChequeNo.Name = "DrNotesJournalDataGridChequeNo"
        Me.DrNotesJournalDataGridChequeNo.ReadOnly = True
        '
        'DrNotesJournalDataGridTransTypeID
        '
        Me.DrNotesJournalDataGridTransTypeID.DataPropertyName = "TransTypeID"
        Me.DrNotesJournalDataGridTransTypeID.HeaderText = "TransTypeID"
        Me.DrNotesJournalDataGridTransTypeID.Name = "DrNotesJournalDataGridTransTypeID"
        Me.DrNotesJournalDataGridTransTypeID.ReadOnly = True
        Me.DrNotesJournalDataGridTransTypeID.Visible = False
        '
        'DrNotesJournalDataGridAccountID
        '
        Me.DrNotesJournalDataGridAccountID.DataPropertyName = "AccountID"
        Me.DrNotesJournalDataGridAccountID.DataSource = Me.AccountsBindingSource4
        Me.DrNotesJournalDataGridAccountID.DisplayMember = "Account"
        Me.DrNotesJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DrNotesJournalDataGridAccountID.HeaderText = "Account"
        Me.DrNotesJournalDataGridAccountID.Name = "DrNotesJournalDataGridAccountID"
        Me.DrNotesJournalDataGridAccountID.ReadOnly = True
        Me.DrNotesJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DrNotesJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DrNotesJournalDataGridAccountID.ValueMember = "AccountID"
        Me.DrNotesJournalDataGridAccountID.Width = 130
        '
        'AccountsBindingSource4
        '
        Me.AccountsBindingSource4.DataMember = "Accounts"
        Me.AccountsBindingSource4.DataSource = Me.MyDataSet
        '
        'DrNotesJournalDataGridDrCrID
        '
        Me.DrNotesJournalDataGridDrCrID.DataPropertyName = "DrCrID"
        Me.DrNotesJournalDataGridDrCrID.HeaderText = "DrCrID"
        Me.DrNotesJournalDataGridDrCrID.Name = "DrNotesJournalDataGridDrCrID"
        Me.DrNotesJournalDataGridDrCrID.ReadOnly = True
        Me.DrNotesJournalDataGridDrCrID.Visible = False
        '
        'DrNotesJournalDataGridTotalAmt
        '
        Me.DrNotesJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.Format = "N2"
        DataGridViewCellStyle10.NullValue = "0.00"
        Me.DrNotesJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle10
        Me.DrNotesJournalDataGridTotalAmt.HeaderText = "Total"
        Me.DrNotesJournalDataGridTotalAmt.Name = "DrNotesJournalDataGridTotalAmt"
        Me.DrNotesJournalDataGridTotalAmt.ReadOnly = True
        '
        'DrNotesJournalDataGridNameID
        '
        Me.DrNotesJournalDataGridNameID.DataPropertyName = "NameID"
        Me.DrNotesJournalDataGridNameID.HeaderText = "NameID"
        Me.DrNotesJournalDataGridNameID.Name = "DrNotesJournalDataGridNameID"
        Me.DrNotesJournalDataGridNameID.ReadOnly = True
        Me.DrNotesJournalDataGridNameID.Visible = False
        '
        'DrNotesJournalDataGridAddress
        '
        Me.DrNotesJournalDataGridAddress.DataPropertyName = "Address"
        Me.DrNotesJournalDataGridAddress.HeaderText = "Address"
        Me.DrNotesJournalDataGridAddress.Name = "DrNotesJournalDataGridAddress"
        Me.DrNotesJournalDataGridAddress.ReadOnly = True
        Me.DrNotesJournalDataGridAddress.Width = 130
        '
        'DrNotesJournalDataGridMemo
        '
        Me.DrNotesJournalDataGridMemo.DataPropertyName = "Memo"
        Me.DrNotesJournalDataGridMemo.HeaderText = "Memo"
        Me.DrNotesJournalDataGridMemo.Name = "DrNotesJournalDataGridMemo"
        Me.DrNotesJournalDataGridMemo.ReadOnly = True
        Me.DrNotesJournalDataGridMemo.Width = 180
        '
        'DrNotesJournalDataGridTableID
        '
        Me.DrNotesJournalDataGridTableID.DataPropertyName = "TableID"
        Me.DrNotesJournalDataGridTableID.HeaderText = "TableID"
        Me.DrNotesJournalDataGridTableID.Name = "DrNotesJournalDataGridTableID"
        Me.DrNotesJournalDataGridTableID.ReadOnly = True
        Me.DrNotesJournalDataGridTableID.Visible = False
        '
        'DrNotesJournalDataGridClassID
        '
        Me.DrNotesJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.DrNotesJournalDataGridClassID.DataSource = Me.ClassOfTransBindingSource2
        Me.DrNotesJournalDataGridClassID.DisplayMember = "ClassOfTrans"
        Me.DrNotesJournalDataGridClassID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DrNotesJournalDataGridClassID.HeaderText = "Class"
        Me.DrNotesJournalDataGridClassID.Name = "DrNotesJournalDataGridClassID"
        Me.DrNotesJournalDataGridClassID.ReadOnly = True
        Me.DrNotesJournalDataGridClassID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DrNotesJournalDataGridClassID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DrNotesJournalDataGridClassID.ValueMember = "ClassID"
        '
        'ClassOfTransBindingSource2
        '
        Me.ClassOfTransBindingSource2.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource2.DataSource = Me.MyDataSet
        '
        'DrNotesJournalDataGridActDepositedTo
        '
        Me.DrNotesJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.DrNotesJournalDataGridActDepositedTo.HeaderText = "ActDepositedTo"
        Me.DrNotesJournalDataGridActDepositedTo.Name = "DrNotesJournalDataGridActDepositedTo"
        Me.DrNotesJournalDataGridActDepositedTo.ReadOnly = True
        Me.DrNotesJournalDataGridActDepositedTo.Visible = False
        '
        'DrNotesJournalDataGridProviderID
        '
        Me.DrNotesJournalDataGridProviderID.DataPropertyName = "ProviderID"
        Me.DrNotesJournalDataGridProviderID.HeaderText = "ProviderID"
        Me.DrNotesJournalDataGridProviderID.Name = "DrNotesJournalDataGridProviderID"
        Me.DrNotesJournalDataGridProviderID.ReadOnly = True
        Me.DrNotesJournalDataGridProviderID.Visible = False
        '
        'DrNotesJournalDataGridCustomerID
        '
        Me.DrNotesJournalDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.DrNotesJournalDataGridCustomerID.HeaderText = "CustomerID"
        Me.DrNotesJournalDataGridCustomerID.Name = "DrNotesJournalDataGridCustomerID"
        Me.DrNotesJournalDataGridCustomerID.ReadOnly = True
        Me.DrNotesJournalDataGridCustomerID.Visible = False
        '
        'DrNotesJournalDataGridPymtMethodID
        '
        Me.DrNotesJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.DrNotesJournalDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.DrNotesJournalDataGridPymtMethodID.Name = "DrNotesJournalDataGridPymtMethodID"
        Me.DrNotesJournalDataGridPymtMethodID.ReadOnly = True
        Me.DrNotesJournalDataGridPymtMethodID.Visible = False
        '
        'DrNotesJournalDataGridReconciled
        '
        Me.DrNotesJournalDataGridReconciled.DataPropertyName = "Reconciled"
        Me.DrNotesJournalDataGridReconciled.HeaderText = "Reconciled"
        Me.DrNotesJournalDataGridReconciled.Name = "DrNotesJournalDataGridReconciled"
        Me.DrNotesJournalDataGridReconciled.ReadOnly = True
        Me.DrNotesJournalDataGridReconciled.Visible = False
        '
        'DrNotesJournalDataGridLastUpdated
        '
        Me.DrNotesJournalDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.DrNotesJournalDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.DrNotesJournalDataGridLastUpdated.Name = "DrNotesJournalDataGridLastUpdated"
        Me.DrNotesJournalDataGridLastUpdated.ReadOnly = True
        Me.DrNotesJournalDataGridLastUpdated.Visible = False
        '
        'DrNotesJournalBindingSource
        '
        Me.DrNotesJournalBindingSource.DataMember = "Journal"
        Me.DrNotesJournalBindingSource.DataSource = Me.MyDataSet
        '
        'SplitContainer8
        '
        Me.SplitContainer8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer8.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer8.IsSplitterFixed = True
        Me.SplitContainer8.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer8.Name = "SplitContainer8"
        Me.SplitContainer8.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer8.Panel1
        '
        Me.SplitContainer8.Panel1.Controls.Add(Me.NewDrNoteButton)
        Me.SplitContainer8.Panel1.Controls.Add(Me.CloneDrNoteButton)
        Me.SplitContainer8.Panel1.Controls.Add(Me.EditDrNoteButton)
        '
        'SplitContainer8.Panel2
        '
        Me.SplitContainer8.Panel2.Controls.Add(Me.DeleteDrNoteButton)
        Me.SplitContainer8.Size = New System.Drawing.Size(86, 345)
        Me.SplitContainer8.SplitterDistance = 270
        Me.SplitContainer8.TabIndex = 17
        '
        'NewDrNoteButton
        '
        Me.NewDrNoteButton.Location = New System.Drawing.Point(7, 12)
        Me.NewDrNoteButton.Name = "NewDrNoteButton"
        Me.NewDrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.NewDrNoteButton.TabIndex = 12
        Me.NewDrNoteButton.Text = "Add New"
        Me.NewDrNoteButton.UseVisualStyleBackColor = True
        '
        'CloneDrNoteButton
        '
        Me.CloneDrNoteButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneDrNoteButton.Name = "CloneDrNoteButton"
        Me.CloneDrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneDrNoteButton.TabIndex = 14
        Me.CloneDrNoteButton.Text = "Clone"
        Me.CloneDrNoteButton.UseVisualStyleBackColor = True
        '
        'EditDrNoteButton
        '
        Me.EditDrNoteButton.Location = New System.Drawing.Point(7, 41)
        Me.EditDrNoteButton.Name = "EditDrNoteButton"
        Me.EditDrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.EditDrNoteButton.TabIndex = 13
        Me.EditDrNoteButton.Text = "Details"
        Me.EditDrNoteButton.UseVisualStyleBackColor = True
        '
        'DeleteDrNoteButton
        '
        Me.DeleteDrNoteButton.Location = New System.Drawing.Point(7, 12)
        Me.DeleteDrNoteButton.Name = "DeleteDrNoteButton"
        Me.DeleteDrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteDrNoteButton.TabIndex = 15
        Me.DeleteDrNoteButton.Text = "Delete"
        Me.DeleteDrNoteButton.UseVisualStyleBackColor = True
        '
        'DialogClassOfTransBindingSource
        '
        Me.DialogClassOfTransBindingSource.DataMember = "ClassOfTrans"
        Me.DialogClassOfTransBindingSource.DataSource = Me.MyDataSet
        '
        'DialogProviderBindingSource
        '
        Me.DialogProviderBindingSource.DataMember = "Provider"
        Me.DialogProviderBindingSource.DataSource = Me.MyDataSet
        '
        'DialogProviderAPBindingSource
        '
        Me.DialogProviderAPBindingSource.DataMember = "Accounts"
        Me.DialogProviderAPBindingSource.DataSource = Me.MyDataSet
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'DialogTaxBindingSource
        '
        Me.DialogTaxBindingSource.DataMember = "TaxCode"
        Me.DialogTaxBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsItemInGroupBindingSource
        '
        Me.DialogItemsItemInGroupBindingSource.DataMember = "Items"
        Me.DialogItemsItemInGroupBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsItemGroupBindingSource
        '
        Me.DialogItemsItemGroupBindingSource.DataMember = "ItemGroup"
        Me.DialogItemsItemGroupBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsBindingSource
        '
        Me.DialogItemsBindingSource.DataMember = "Items"
        Me.DialogItemsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsValuationMethodBindingSource
        '
        Me.DialogItemsValuationMethodBindingSource.DataMember = "ValuationMethod"
        Me.DialogItemsValuationMethodBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsBankAcBindingSource
        '
        Me.DialogItemsBankAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsBankAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsParentItemsBindingSource
        '
        Me.DialogItemsParentItemsBindingSource.DataMember = "Items"
        Me.DialogItemsParentItemsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsAssetAcBindingSource
        '
        Me.DialogItemsAssetAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsAssetAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsPymtMethodBindingSource
        '
        Me.DialogItemsPymtMethodBindingSource.DataMember = "PymtMethod"
        Me.DialogItemsPymtMethodBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsSalesTaxBindingSource
        '
        Me.DialogItemsSalesTaxBindingSource.DataMember = "TaxCode"
        Me.DialogItemsSalesTaxBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsIncomeAcBindingSource
        '
        Me.DialogItemsIncomeAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsIncomeAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsSupplierBindingSource
        '
        Me.DialogItemsSupplierBindingSource.DataMember = "Provider"
        Me.DialogItemsSupplierBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsPurchaseTaxBindingSource
        '
        Me.DialogItemsPurchaseTaxBindingSource.DataMember = "TaxCode"
        Me.DialogItemsPurchaseTaxBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsCOGAcBindingSource
        '
        Me.DialogItemsCOGAcBindingSource.DataMember = "Accounts"
        Me.DialogItemsCOGAcBindingSource.DataSource = Me.MyDataSet
        '
        'DialogItemsDialogItemTypesBindingSource
        '
        Me.DialogItemsDialogItemTypesBindingSource.DataMember = "ItemTypes"
        Me.DialogItemsDialogItemTypesBindingSource.DataSource = Me.MyDataSet
        '
        'DialogAccountsBindingSource
        '
        Me.DialogAccountsBindingSource.DataMember = "Accounts"
        Me.DialogAccountsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogAccountsTaxCodeBindingSource
        '
        Me.DialogAccountsTaxCodeBindingSource.DataMember = "TaxCode"
        Me.DialogAccountsTaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'DialogAccountsMainAccountsBindingSource
        '
        Me.DialogAccountsMainAccountsBindingSource.DataMember = "Accounts"
        Me.DialogAccountsMainAccountsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogAccountsAccountTypeBindingSource
        '
        Me.DialogAccountsAccountTypeBindingSource.DataMember = "AccountType"
        Me.DialogAccountsAccountTypeBindingSource.DataSource = Me.MyDataSet
        '
        'DialogJournalBindingSource
        '
        Me.DialogJournalBindingSource.DataMember = "Journal"
        Me.DialogJournalBindingSource.DataSource = Me.MyDataSet
        '
        'DialogJournalProviderBindingSource
        '
        Me.DialogJournalProviderBindingSource.DataMember = "Provider"
        Me.DialogJournalProviderBindingSource.DataSource = Me.MyDataSet
        '
        'DialogJournalCustomerBindingSource
        '
        Me.DialogJournalCustomerBindingSource.DataMember = "Customer"
        Me.DialogJournalCustomerBindingSource.DataSource = Me.MyDataSet
        '
        'DialogJournalJAccountsBindingSource
        '
        Me.DialogJournalJAccountsBindingSource.DataMember = "Accounts"
        Me.DialogJournalJAccountsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogJournalDepositedToBindingSource
        '
        Me.DialogJournalDepositedToBindingSource.DataMember = "Accounts"
        Me.DialogJournalDepositedToBindingSource.DataSource = Me.MyDataSet
        '
        'PymtMethodBindingSource1
        '
        Me.PymtMethodBindingSource1.DataMember = "PymtMethod"
        Me.PymtMethodBindingSource1.DataSource = Me.MyDataSet
        '
        'DialogJournalPLAccountsBindingSource
        '
        Me.DialogJournalPLAccountsBindingSource.DataMember = "Accounts"
        Me.DialogJournalPLAccountsBindingSource.DataSource = Me.MyDataSet
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'DialogJournalPLBindingsource
        '
        Me.DialogJournalPLBindingsource.DataMember = "JournalPL"
        Me.DialogJournalPLBindingsource.DataSource = Me.MyDataSet
        '
        'DialogJournalBSItemsBindingSource
        '
        Me.DialogJournalBSItemsBindingSource.DataMember = "Items"
        Me.DialogJournalBSItemsBindingSource.DataSource = Me.MyDataSet
        '
        'TaxCodeBindingSource1
        '
        Me.TaxCodeBindingSource1.DataMember = "TaxCode"
        Me.TaxCodeBindingSource1.DataSource = Me.MyDataSet
        '
        'DialogJournalBSBindingsource
        '
        Me.DialogJournalBSBindingsource.DataMember = "JournalBS"
        Me.DialogJournalBSBindingsource.DataSource = Me.MyDataSet
        '
        'DialogRecvPymtBindingSource
        '
        Me.DialogRecvPymtBindingSource.DataMember = "Journal"
        Me.DialogRecvPymtBindingSource.DataSource = Me.MyDataSet
        '
        'DialogPayBillBindingSource
        '
        Me.DialogPayBillBindingSource.DataMember = "Journal"
        Me.DialogPayBillBindingSource.DataSource = Me.MyDataSet
        '
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
        '
        'JournalTableAdapter
        '
        Me.JournalTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'ClassOfTransTableAdapter
        '
        Me.ClassOfTransTableAdapter.ClearBeforeFill = True
        '
        'PymtMethodTableAdapter
        '
        Me.PymtMethodTableAdapter.ClearBeforeFill = True
        '
        'JournalPLTableAdapter
        '
        Me.JournalPLTableAdapter.ClearBeforeFill = True
        '
        'JournalBSTableAdapter
        '
        Me.JournalBSTableAdapter.ClearBeforeFill = True
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'AccountTypeTableAdapter
        '
        Me.AccountTypeTableAdapter.ClearBeforeFill = True
        '
        'ItemGroupTableAdapter
        '
        Me.ItemGroupTableAdapter.ClearBeforeFill = True
        '
        'ValuationMethodTableAdapter
        '
        Me.ValuationMethodTableAdapter.ClearBeforeFill = True
        '
        'ItemTypesTableAdapter
        '
        Me.ItemTypesTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'SupplierManager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 416)
        Me.Controls.Add(Me.SupplierSplitContainer)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(500, 400)
        Me.Name = "SupplierManager"
        Me.Text = " Supplier Management"
        Me.SupplierSplitContainer.Panel1.ResumeLayout(False)
        Me.SupplierSplitContainer.Panel1.PerformLayout()
        Me.SupplierSplitContainer.Panel2.ResumeLayout(False)
        Me.SupplierSplitContainer.ResumeLayout(False)
        CType(Me.SupplierMangProviderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SupplierTabControl.ResumeLayout(False)
        Me.POTab.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.POJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer5.Panel1.ResumeLayout(False)
        Me.SplitContainer5.Panel2.ResumeLayout(False)
        Me.SplitContainer5.ResumeLayout(False)
        Me.BillTab.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.BillsJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BillsJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer6.Panel1.ResumeLayout(False)
        Me.SplitContainer6.Panel2.ResumeLayout(False)
        Me.SplitContainer6.ResumeLayout(False)
        Me.PaymentsTab.ResumeLayout(False)
        Me.SplitContainer3.Panel1.ResumeLayout(False)
        Me.SplitContainer3.Panel2.ResumeLayout(False)
        Me.SplitContainer3.ResumeLayout(False)
        CType(Me.PaymentsJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PaymentsJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer7.Panel1.ResumeLayout(False)
        Me.SplitContainer7.Panel2.ResumeLayout(False)
        Me.SplitContainer7.ResumeLayout(False)
        Me.DrNoteTab.ResumeLayout(False)
        Me.SplitContainer4.Panel1.ResumeLayout(False)
        Me.SplitContainer4.Panel2.ResumeLayout(False)
        Me.SplitContainer4.ResumeLayout(False)
        CType(Me.DrNotesJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DrNotesJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer8.Panel1.ResumeLayout(False)
        Me.SplitContainer8.Panel2.ResumeLayout(False)
        Me.SplitContainer8.ResumeLayout(False)
        CType(Me.DialogClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogProviderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogProviderAPBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogTaxBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsItemInGroupBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsItemGroupBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsBankAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsParentItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsAssetAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsPymtMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsSalesTaxBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsIncomeAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsSupplierBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsPurchaseTaxBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsCOGAcBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogItemsDialogItemTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogAccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogAccountsTaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogAccountsMainAccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogAccountsAccountTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalProviderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalCustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalJAccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalDepositedToBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PymtMethodBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalPLAccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalPLBindingsource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalBSItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogJournalBSBindingsource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogRecvPymtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DialogPayBillBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SupplierSplitContainer As System.Windows.Forms.SplitContainer
    Friend WithEvents SupplierTabControl As System.Windows.Forms.TabControl
    Friend WithEvents POTab As System.Windows.Forms.TabPage
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents ClonePOButton As System.Windows.Forms.Button
    Friend WithEvents NewPOButton As System.Windows.Forms.Button
    Friend WithEvents EditPOButton As System.Windows.Forms.Button
    Friend WithEvents DeletePOButton As System.Windows.Forms.Button
    Friend WithEvents BillTab As System.Windows.Forms.TabPage
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneBillButton As System.Windows.Forms.Button
    Friend WithEvents NewBillButton As System.Windows.Forms.Button
    Friend WithEvents EditBillButton As System.Windows.Forms.Button
    Friend WithEvents DeleteBillButton As System.Windows.Forms.Button
    Friend WithEvents PaymentsTab As System.Windows.Forms.TabPage
    Friend WithEvents SplitContainer3 As System.Windows.Forms.SplitContainer
    Friend WithEvents ClonePymtButton As System.Windows.Forms.Button
    Friend WithEvents NewPymtButton As System.Windows.Forms.Button
    Friend WithEvents EditPymtButton As System.Windows.Forms.Button
    Friend WithEvents DeletePymtButton As System.Windows.Forms.Button
    Friend WithEvents DrNoteTab As System.Windows.Forms.TabPage
    Friend WithEvents SplitContainer4 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneDrNoteButton As System.Windows.Forms.Button
    Friend WithEvents NewDrNoteButton As System.Windows.Forms.Button
    Friend WithEvents EditDrNoteButton As System.Windows.Forms.Button
    Friend WithEvents DeleteDrNoteButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents SupplierMangProviderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents ProviderDetailsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents POJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalTableAdapter As MainDataSetTableAdapters.JournalTableAdapter
    Friend WithEvents POJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents BillsJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents BillsJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PaymentsJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents PaymentsJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DrNotesJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DrNotesJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents ClassOfTransBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ClassOfTransTableAdapter As MainDataSetTableAdapters.ClassOfTransTableAdapter
    Friend WithEvents AccountsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents ClassOfTransBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsBindingSource3 As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodTableAdapter As MainDataSetTableAdapters.PymtMethodTableAdapter
    Friend WithEvents AccountsBindingSource4 As System.Windows.Forms.BindingSource
    Friend WithEvents ClassOfTransBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents DialogPayBillBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogJournalPLAccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogRecvPymtBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogJournalPLBindingsource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogJournalBSBindingsource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogJournalDepositedToBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogJournalJAccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalPLTableAdapter As MainDataSetTableAdapters.JournalPLTableAdapter
    Friend WithEvents JournalBSTableAdapter As MainDataSetTableAdapters.JournalBSTableAdapter
    Friend WithEvents DialogJournalCustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogJournalProviderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents DialogJournalBSItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents TaxCodeBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents DialogAccountsTaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogAccountsAccountTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogAccountsMainAccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogAccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountTypeTableAdapter As MainDataSetTableAdapters.AccountTypeTableAdapter
    Friend WithEvents DialogItemsItemGroupBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsBankAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsSalesTaxBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsValuationMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsAssetAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsPurchaseTaxBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsItemInGroupBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsIncomeAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsCOGAcBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsPymtMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsParentItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsDialogItemTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogItemsSupplierBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogProviderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemGroupTableAdapter As MainDataSetTableAdapters.ItemGroupTableAdapter
    Friend WithEvents ValuationMethodTableAdapter As MainDataSetTableAdapters.ValuationMethodTableAdapter
    Friend WithEvents ItemTypesTableAdapter As MainDataSetTableAdapters.ItemTypesTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents DialogTaxBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents DialogClassOfTransBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogProviderAPBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SplitContainer5 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer6 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer7 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer8 As System.Windows.Forms.SplitContainer
    Friend WithEvents CustIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AccountIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents POJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridDateDue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents POJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridClassID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents POJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POJournalDataGridDelivered As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents POJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents POJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridDateDue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents BillsJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridClassID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents BillsJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BillsJournalDataGridPaid As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents BillsJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents BillsJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridChequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PaymentsJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PaymentsJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PaymentsJournalDataGridClassID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents PaymentsJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridChequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DrNotesJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridClassID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DrNotesJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DrNotesJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DrNotesJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
End Class
