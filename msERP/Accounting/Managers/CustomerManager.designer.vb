<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomerManager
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
        Dim CustomerDetailsLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerManager))
        Me.CustomerSplitContainer = New System.Windows.Forms.SplitContainer()
        Me.CustomerDetailsTextBox = New System.Windows.Forms.TextBox()
        Me.CustMangCustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.AccountIDTextBox = New System.Windows.Forms.TextBox()
        Me.CustIDTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerTabControl = New System.Windows.Forms.TabControl()
        Me.QuotationsTabPage = New System.Windows.Forms.TabPage()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.QuotationsJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.QuotationsJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridPONo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.QuotationsJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridCustMsg = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridClassID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ClassOfTransBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.QuotationsJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.QuotationsJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuotationsJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer8 = New System.Windows.Forms.SplitContainer()
        Me.NewQuotationButton = New System.Windows.Forms.Button()
        Me.CloneQuotationButton = New System.Windows.Forms.Button()
        Me.EditQuotationButton = New System.Windows.Forms.Button()
        Me.DeleteQuotationButton = New System.Windows.Forms.Button()
        Me.InvoicesTabPage = New System.Windows.Forms.TabPage()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.InvoicesJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.InvoicesJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridPONo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource5 = New System.Windows.Forms.BindingSource(Me.components)
        Me.InvoicesJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridCustMsg = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridClassID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ClassOfTransBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.InvoicesJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalDataGridPaid = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.InvoicesJournalDataGridVoid = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.InvoicesJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.InvoicesJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InvoicesJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer7 = New System.Windows.Forms.SplitContainer()
        Me.NewInvoiceButton = New System.Windows.Forms.Button()
        Me.CloneInvoiceButton = New System.Windows.Forms.Button()
        Me.EditInvoiceButton = New System.Windows.Forms.Button()
        Me.DeleteInvoiceButton = New System.Windows.Forms.Button()
        Me.PaymentsTabPage = New System.Windows.Forms.TabPage()
        Me.SplitContainer3 = New System.Windows.Forms.SplitContainer()
        Me.PaymentsJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.PaymentsJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridChequeNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource3 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PaymentsJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource4 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PaymentsJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.PymtMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PaymentsJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridClassID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.PaymentsJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PaymentsJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer6 = New System.Windows.Forms.SplitContainer()
        Me.NewPymtButton = New System.Windows.Forms.Button()
        Me.ClonePymtButton = New System.Windows.Forms.Button()
        Me.EditPymtButton = New System.Windows.Forms.Button()
        Me.DeletePymtButton = New System.Windows.Forms.Button()
        Me.CrNoteTabPage = New System.Windows.Forms.TabPage()
        Me.SplitContainer4 = New System.Windows.Forms.SplitContainer()
        Me.CrNotesJournalDataGridView = New System.Windows.Forms.DataGridView()
        Me.CrNotesJournalDataGridJournalID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridDated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridJournalNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridPONo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridAccountID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.CrNotesJournalDataGridTotalAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridDrCrID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridNameID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridTableID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridCustMsg = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridClassID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ClassOfTransBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.CrNotesJournalDataGridActDepositedTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridProviderID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalDataGridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.CrNotesJournalDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CrNotesJournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer5 = New System.Windows.Forms.SplitContainer()
        Me.NewCrNoteButton = New System.Windows.Forms.Button()
        Me.CloneCrNoteButton = New System.Windows.Forms.Button()
        Me.EditCrNoteButton = New System.Windows.Forms.Button()
        Me.DeleteCrNoteButton = New System.Windows.Forms.Button()
        Me.AccountsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ClassOfTransBindingSource3 = New System.Windows.Forms.BindingSource(Me.components)
        Me.PymtMethodBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.JournalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.ClassOfTransTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ClassOfTransTableAdapter()
        Me.PymtMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PymtMethodTableAdapter()
        Me.JournalBSTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalBSTableAdapter()
        Me.JournalPLTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalPLTableAdapter()
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.AccountTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountTypeTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.ItemGroupTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemGroupTableAdapter()
        Me.ValuationMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ValuationMethodTableAdapter()
        Me.ItemTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter()
        CustomerDetailsLabel = New System.Windows.Forms.Label()
        Me.CustomerSplitContainer.Panel1.SuspendLayout()
        Me.CustomerSplitContainer.Panel2.SuspendLayout()
        Me.CustomerSplitContainer.SuspendLayout()
        CType(Me.CustMangCustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CustomerTabControl.SuspendLayout()
        Me.QuotationsTabPage.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.QuotationsJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.QuotationsJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer8.Panel1.SuspendLayout()
        Me.SplitContainer8.Panel2.SuspendLayout()
        Me.SplitContainer8.SuspendLayout()
        Me.InvoicesTabPage.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.InvoicesJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.InvoicesJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer7.Panel1.SuspendLayout()
        Me.SplitContainer7.Panel2.SuspendLayout()
        Me.SplitContainer7.SuspendLayout()
        Me.PaymentsTabPage.SuspendLayout()
        Me.SplitContainer3.Panel1.SuspendLayout()
        Me.SplitContainer3.Panel2.SuspendLayout()
        Me.SplitContainer3.SuspendLayout()
        CType(Me.PaymentsJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PaymentsJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer6.Panel1.SuspendLayout()
        Me.SplitContainer6.Panel2.SuspendLayout()
        Me.SplitContainer6.SuspendLayout()
        Me.CrNoteTabPage.SuspendLayout()
        Me.SplitContainer4.Panel1.SuspendLayout()
        Me.SplitContainer4.Panel2.SuspendLayout()
        Me.SplitContainer4.SuspendLayout()
        CType(Me.CrNotesJournalDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CrNotesJournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer5.Panel1.SuspendLayout()
        Me.SplitContainer5.Panel2.SuspendLayout()
        Me.SplitContainer5.SuspendLayout()
        CType(Me.AccountsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PymtMethodBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CustomerDetailsLabel
        '
        CustomerDetailsLabel.AutoSize = True
        CustomerDetailsLabel.Location = New System.Drawing.Point(14, 6)
        CustomerDetailsLabel.Name = "CustomerDetailsLabel"
        CustomerDetailsLabel.Size = New System.Drawing.Size(57, 13)
        CustomerDetailsLabel.TabIndex = 0
        CustomerDetailsLabel.Text = "Customer :"
        '
        'CustomerSplitContainer
        '
        Me.CustomerSplitContainer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.CustomerSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CustomerSplitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.CustomerSplitContainer.IsSplitterFixed = True
        Me.CustomerSplitContainer.Location = New System.Drawing.Point(0, 0)
        Me.CustomerSplitContainer.Name = "CustomerSplitContainer"
        Me.CustomerSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'CustomerSplitContainer.Panel1
        '
        Me.CustomerSplitContainer.Panel1.AutoScroll = True
        Me.CustomerSplitContainer.Panel1.Controls.Add(CustomerDetailsLabel)
        Me.CustomerSplitContainer.Panel1.Controls.Add(Me.CustomerDetailsTextBox)
        Me.CustomerSplitContainer.Panel1.Controls.Add(Me.AccountIDTextBox)
        Me.CustomerSplitContainer.Panel1.Controls.Add(Me.CustIDTextBox)
        '
        'CustomerSplitContainer.Panel2
        '
        Me.CustomerSplitContainer.Panel2.Controls.Add(Me.CustomerTabControl)
        Me.CustomerSplitContainer.Size = New System.Drawing.Size(742, 416)
        Me.CustomerSplitContainer.SplitterDistance = 27
        Me.CustomerSplitContainer.SplitterWidth = 1
        Me.CustomerSplitContainer.TabIndex = 0
        '
        'CustomerDetailsTextBox
        '
        Me.CustomerDetailsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.CustomerDetailsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CustMangCustomerBindingSource, "CustomerDetails", True))
        Me.CustomerDetailsTextBox.Location = New System.Drawing.Point(77, 6)
        Me.CustomerDetailsTextBox.Name = "CustomerDetailsTextBox"
        Me.CustomerDetailsTextBox.ReadOnly = True
        Me.CustomerDetailsTextBox.Size = New System.Drawing.Size(384, 13)
        Me.CustomerDetailsTextBox.TabIndex = 1
        '
        'CustMangCustomerBindingSource
        '
        Me.CustMangCustomerBindingSource.DataMember = "Customer"
        Me.CustMangCustomerBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AccountIDTextBox
        '
        Me.AccountIDTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.AccountIDTextBox.Location = New System.Drawing.Point(153, 6)
        Me.AccountIDTextBox.Name = "AccountIDTextBox"
        Me.AccountIDTextBox.ReadOnly = True
        Me.AccountIDTextBox.Size = New System.Drawing.Size(37, 13)
        Me.AccountIDTextBox.TabIndex = 2
        '
        'CustIDTextBox
        '
        Me.CustIDTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.CustIDTextBox.Location = New System.Drawing.Point(220, 6)
        Me.CustIDTextBox.Name = "CustIDTextBox"
        Me.CustIDTextBox.ReadOnly = True
        Me.CustIDTextBox.Size = New System.Drawing.Size(37, 13)
        Me.CustIDTextBox.TabIndex = 3
        '
        'CustomerTabControl
        '
        Me.CustomerTabControl.Controls.Add(Me.QuotationsTabPage)
        Me.CustomerTabControl.Controls.Add(Me.InvoicesTabPage)
        Me.CustomerTabControl.Controls.Add(Me.PaymentsTabPage)
        Me.CustomerTabControl.Controls.Add(Me.CrNoteTabPage)
        Me.CustomerTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CustomerTabControl.Location = New System.Drawing.Point(0, 0)
        Me.CustomerTabControl.Name = "CustomerTabControl"
        Me.CustomerTabControl.SelectedIndex = 0
        Me.CustomerTabControl.Size = New System.Drawing.Size(738, 384)
        Me.CustomerTabControl.TabIndex = 0
        '
        'QuotationsTabPage
        '
        Me.QuotationsTabPage.Controls.Add(Me.SplitContainer1)
        Me.QuotationsTabPage.Location = New System.Drawing.Point(4, 22)
        Me.QuotationsTabPage.Name = "QuotationsTabPage"
        Me.QuotationsTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.QuotationsTabPage.Size = New System.Drawing.Size(730, 358)
        Me.QuotationsTabPage.TabIndex = 0
        Me.QuotationsTabPage.Text = "Quotations"
        Me.QuotationsTabPage.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.QuotationsJournalDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer8)
        Me.SplitContainer1.Size = New System.Drawing.Size(724, 352)
        Me.SplitContainer1.SplitterDistance = 630
        Me.SplitContainer1.TabIndex = 1
        '
        'QuotationsJournalDataGridView
        '
        Me.QuotationsJournalDataGridView.AllowUserToAddRows = False
        Me.QuotationsJournalDataGridView.AllowUserToDeleteRows = False
        Me.QuotationsJournalDataGridView.AllowUserToOrderColumns = True
        Me.QuotationsJournalDataGridView.AutoGenerateColumns = False
        Me.QuotationsJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.QuotationsJournalDataGridJournalID, Me.QuotationsJournalDataGridDated, Me.QuotationsJournalDataGridJournalNo, Me.QuotationsJournalDataGridPONo, Me.QuotationsJournalDataGridTransTypeID, Me.QuotationsJournalDataGridAccountID, Me.QuotationsJournalDataGridTotalAmt, Me.QuotationsJournalDataGridDrCrID, Me.QuotationsJournalDataGridNameID, Me.QuotationsJournalDataGridAddress, Me.QuotationsJournalDataGridTableID, Me.QuotationsJournalDataGridCustMsg, Me.QuotationsJournalDataGridMemo, Me.QuotationsJournalDataGridClassID, Me.QuotationsJournalDataGridProviderID, Me.QuotationsJournalDataGridCustomerID, Me.QuotationsJournalDataGridActDepositedTo, Me.QuotationsJournalDataGridPymtMethodID, Me.QuotationsJournalDataGridReconciled, Me.QuotationsJournalDataGridLastUpdated})
        Me.QuotationsJournalDataGridView.DataSource = Me.QuotationsJournalBindingSource
        Me.QuotationsJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.QuotationsJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.QuotationsJournalDataGridView.Name = "QuotationsJournalDataGridView"
        Me.QuotationsJournalDataGridView.ReadOnly = True
        Me.QuotationsJournalDataGridView.RowHeadersVisible = False
        Me.QuotationsJournalDataGridView.Size = New System.Drawing.Size(626, 348)
        Me.QuotationsJournalDataGridView.TabIndex = 0
        '
        'QuotationsJournalDataGridJournalID
        '
        Me.QuotationsJournalDataGridJournalID.DataPropertyName = "JournalID"
        Me.QuotationsJournalDataGridJournalID.HeaderText = "JournalID"
        Me.QuotationsJournalDataGridJournalID.Name = "QuotationsJournalDataGridJournalID"
        Me.QuotationsJournalDataGridJournalID.ReadOnly = True
        Me.QuotationsJournalDataGridJournalID.Visible = False
        '
        'QuotationsJournalDataGridDated
        '
        Me.QuotationsJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle1.Format = "d"
        Me.QuotationsJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle1
        Me.QuotationsJournalDataGridDated.HeaderText = "Date"
        Me.QuotationsJournalDataGridDated.Name = "QuotationsJournalDataGridDated"
        Me.QuotationsJournalDataGridDated.ReadOnly = True
        '
        'QuotationsJournalDataGridJournalNo
        '
        Me.QuotationsJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.QuotationsJournalDataGridJournalNo.HeaderText = "Number"
        Me.QuotationsJournalDataGridJournalNo.Name = "QuotationsJournalDataGridJournalNo"
        Me.QuotationsJournalDataGridJournalNo.ReadOnly = True
        '
        'QuotationsJournalDataGridPONo
        '
        Me.QuotationsJournalDataGridPONo.DataPropertyName = "PONo"
        Me.QuotationsJournalDataGridPONo.HeaderText = "PO No"
        Me.QuotationsJournalDataGridPONo.Name = "QuotationsJournalDataGridPONo"
        Me.QuotationsJournalDataGridPONo.ReadOnly = True
        '
        'QuotationsJournalDataGridTransTypeID
        '
        Me.QuotationsJournalDataGridTransTypeID.DataPropertyName = "TransTypeID"
        Me.QuotationsJournalDataGridTransTypeID.HeaderText = "TransTypeID"
        Me.QuotationsJournalDataGridTransTypeID.Name = "QuotationsJournalDataGridTransTypeID"
        Me.QuotationsJournalDataGridTransTypeID.ReadOnly = True
        Me.QuotationsJournalDataGridTransTypeID.Visible = False
        '
        'QuotationsJournalDataGridAccountID
        '
        Me.QuotationsJournalDataGridAccountID.DataPropertyName = "AccountID"
        Me.QuotationsJournalDataGridAccountID.DataSource = Me.AccountsBindingSource
        Me.QuotationsJournalDataGridAccountID.DisplayMember = "Account"
        Me.QuotationsJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.QuotationsJournalDataGridAccountID.HeaderText = "Account"
        Me.QuotationsJournalDataGridAccountID.Name = "QuotationsJournalDataGridAccountID"
        Me.QuotationsJournalDataGridAccountID.ReadOnly = True
        Me.QuotationsJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.QuotationsJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.QuotationsJournalDataGridAccountID.ValueMember = "AccountID"
        Me.QuotationsJournalDataGridAccountID.Visible = False
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'QuotationsJournalDataGridTotalAmt
        '
        Me.QuotationsJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0.00"
        Me.QuotationsJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle2
        Me.QuotationsJournalDataGridTotalAmt.HeaderText = "Total Amt"
        Me.QuotationsJournalDataGridTotalAmt.Name = "QuotationsJournalDataGridTotalAmt"
        Me.QuotationsJournalDataGridTotalAmt.ReadOnly = True
        '
        'QuotationsJournalDataGridDrCrID
        '
        Me.QuotationsJournalDataGridDrCrID.DataPropertyName = "DrCrID"
        Me.QuotationsJournalDataGridDrCrID.HeaderText = "DrCrID"
        Me.QuotationsJournalDataGridDrCrID.Name = "QuotationsJournalDataGridDrCrID"
        Me.QuotationsJournalDataGridDrCrID.ReadOnly = True
        Me.QuotationsJournalDataGridDrCrID.Visible = False
        '
        'QuotationsJournalDataGridNameID
        '
        Me.QuotationsJournalDataGridNameID.DataPropertyName = "NameID"
        Me.QuotationsJournalDataGridNameID.HeaderText = "NameID"
        Me.QuotationsJournalDataGridNameID.Name = "QuotationsJournalDataGridNameID"
        Me.QuotationsJournalDataGridNameID.ReadOnly = True
        Me.QuotationsJournalDataGridNameID.Visible = False
        '
        'QuotationsJournalDataGridAddress
        '
        Me.QuotationsJournalDataGridAddress.DataPropertyName = "Address"
        Me.QuotationsJournalDataGridAddress.HeaderText = "Address"
        Me.QuotationsJournalDataGridAddress.Name = "QuotationsJournalDataGridAddress"
        Me.QuotationsJournalDataGridAddress.ReadOnly = True
        '
        'QuotationsJournalDataGridTableID
        '
        Me.QuotationsJournalDataGridTableID.DataPropertyName = "TableID"
        Me.QuotationsJournalDataGridTableID.HeaderText = "TableID"
        Me.QuotationsJournalDataGridTableID.Name = "QuotationsJournalDataGridTableID"
        Me.QuotationsJournalDataGridTableID.ReadOnly = True
        Me.QuotationsJournalDataGridTableID.Visible = False
        '
        'QuotationsJournalDataGridCustMsg
        '
        Me.QuotationsJournalDataGridCustMsg.DataPropertyName = "CustMsg"
        Me.QuotationsJournalDataGridCustMsg.HeaderText = "Customer Msg"
        Me.QuotationsJournalDataGridCustMsg.Name = "QuotationsJournalDataGridCustMsg"
        Me.QuotationsJournalDataGridCustMsg.ReadOnly = True
        Me.QuotationsJournalDataGridCustMsg.Width = 150
        '
        'QuotationsJournalDataGridMemo
        '
        Me.QuotationsJournalDataGridMemo.DataPropertyName = "Memo"
        Me.QuotationsJournalDataGridMemo.HeaderText = "Memo"
        Me.QuotationsJournalDataGridMemo.Name = "QuotationsJournalDataGridMemo"
        Me.QuotationsJournalDataGridMemo.ReadOnly = True
        Me.QuotationsJournalDataGridMemo.Width = 150
        '
        'QuotationsJournalDataGridClassID
        '
        Me.QuotationsJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.QuotationsJournalDataGridClassID.DataSource = Me.ClassOfTransBindingSource
        Me.QuotationsJournalDataGridClassID.DisplayMember = "ClassOfTrans"
        Me.QuotationsJournalDataGridClassID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.QuotationsJournalDataGridClassID.HeaderText = "Class"
        Me.QuotationsJournalDataGridClassID.Name = "QuotationsJournalDataGridClassID"
        Me.QuotationsJournalDataGridClassID.ReadOnly = True
        Me.QuotationsJournalDataGridClassID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.QuotationsJournalDataGridClassID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.QuotationsJournalDataGridClassID.ValueMember = "ClassID"
        '
        'ClassOfTransBindingSource
        '
        Me.ClassOfTransBindingSource.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource.DataSource = Me.MyDataSet
        '
        'QuotationsJournalDataGridProviderID
        '
        Me.QuotationsJournalDataGridProviderID.DataPropertyName = "ProviderID"
        Me.QuotationsJournalDataGridProviderID.HeaderText = "ProviderID"
        Me.QuotationsJournalDataGridProviderID.Name = "QuotationsJournalDataGridProviderID"
        Me.QuotationsJournalDataGridProviderID.ReadOnly = True
        Me.QuotationsJournalDataGridProviderID.Visible = False
        '
        'QuotationsJournalDataGridCustomerID
        '
        Me.QuotationsJournalDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.QuotationsJournalDataGridCustomerID.HeaderText = "CustomerID"
        Me.QuotationsJournalDataGridCustomerID.Name = "QuotationsJournalDataGridCustomerID"
        Me.QuotationsJournalDataGridCustomerID.ReadOnly = True
        Me.QuotationsJournalDataGridCustomerID.Visible = False
        '
        'QuotationsJournalDataGridActDepositedTo
        '
        Me.QuotationsJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.QuotationsJournalDataGridActDepositedTo.HeaderText = "ActDepositedTo"
        Me.QuotationsJournalDataGridActDepositedTo.Name = "QuotationsJournalDataGridActDepositedTo"
        Me.QuotationsJournalDataGridActDepositedTo.ReadOnly = True
        Me.QuotationsJournalDataGridActDepositedTo.Visible = False
        '
        'QuotationsJournalDataGridPymtMethodID
        '
        Me.QuotationsJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.QuotationsJournalDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.QuotationsJournalDataGridPymtMethodID.Name = "QuotationsJournalDataGridPymtMethodID"
        Me.QuotationsJournalDataGridPymtMethodID.ReadOnly = True
        Me.QuotationsJournalDataGridPymtMethodID.Visible = False
        '
        'QuotationsJournalDataGridReconciled
        '
        Me.QuotationsJournalDataGridReconciled.DataPropertyName = "Reconciled"
        Me.QuotationsJournalDataGridReconciled.HeaderText = "Reconciled"
        Me.QuotationsJournalDataGridReconciled.Name = "QuotationsJournalDataGridReconciled"
        Me.QuotationsJournalDataGridReconciled.ReadOnly = True
        Me.QuotationsJournalDataGridReconciled.Visible = False
        '
        'QuotationsJournalDataGridLastUpdated
        '
        Me.QuotationsJournalDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.QuotationsJournalDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.QuotationsJournalDataGridLastUpdated.Name = "QuotationsJournalDataGridLastUpdated"
        Me.QuotationsJournalDataGridLastUpdated.ReadOnly = True
        Me.QuotationsJournalDataGridLastUpdated.Visible = False
        '
        'QuotationsJournalBindingSource
        '
        Me.QuotationsJournalBindingSource.DataMember = "Journal"
        Me.QuotationsJournalBindingSource.DataSource = Me.MyDataSet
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
        Me.SplitContainer8.Panel1.Controls.Add(Me.NewQuotationButton)
        Me.SplitContainer8.Panel1.Controls.Add(Me.CloneQuotationButton)
        Me.SplitContainer8.Panel1.Controls.Add(Me.EditQuotationButton)
        '
        'SplitContainer8.Panel2
        '
        Me.SplitContainer8.Panel2.Controls.Add(Me.DeleteQuotationButton)
        Me.SplitContainer8.Size = New System.Drawing.Size(86, 348)
        Me.SplitContainer8.SplitterDistance = 274
        Me.SplitContainer8.TabIndex = 18
        '
        'NewQuotationButton
        '
        Me.NewQuotationButton.Location = New System.Drawing.Point(7, 12)
        Me.NewQuotationButton.Name = "NewQuotationButton"
        Me.NewQuotationButton.Size = New System.Drawing.Size(75, 23)
        Me.NewQuotationButton.TabIndex = 6
        Me.NewQuotationButton.Text = "Add New"
        Me.NewQuotationButton.UseVisualStyleBackColor = True
        '
        'CloneQuotationButton
        '
        Me.CloneQuotationButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneQuotationButton.Name = "CloneQuotationButton"
        Me.CloneQuotationButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneQuotationButton.TabIndex = 8
        Me.CloneQuotationButton.Text = "Clone"
        Me.CloneQuotationButton.UseVisualStyleBackColor = True
        '
        'EditQuotationButton
        '
        Me.EditQuotationButton.Location = New System.Drawing.Point(7, 41)
        Me.EditQuotationButton.Name = "EditQuotationButton"
        Me.EditQuotationButton.Size = New System.Drawing.Size(75, 23)
        Me.EditQuotationButton.TabIndex = 7
        Me.EditQuotationButton.Text = "Details"
        Me.EditQuotationButton.UseVisualStyleBackColor = True
        '
        'DeleteQuotationButton
        '
        Me.DeleteQuotationButton.Location = New System.Drawing.Point(7, 12)
        Me.DeleteQuotationButton.Name = "DeleteQuotationButton"
        Me.DeleteQuotationButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteQuotationButton.TabIndex = 10
        Me.DeleteQuotationButton.Text = "Delete"
        Me.DeleteQuotationButton.UseVisualStyleBackColor = True
        '
        'InvoicesTabPage
        '
        Me.InvoicesTabPage.Controls.Add(Me.SplitContainer2)
        Me.InvoicesTabPage.Location = New System.Drawing.Point(4, 22)
        Me.InvoicesTabPage.Name = "InvoicesTabPage"
        Me.InvoicesTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.InvoicesTabPage.Size = New System.Drawing.Size(730, 358)
        Me.InvoicesTabPage.TabIndex = 1
        Me.InvoicesTabPage.Text = "Invoices"
        Me.InvoicesTabPage.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.InvoicesJournalDataGridView)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.SplitContainer7)
        Me.SplitContainer2.Size = New System.Drawing.Size(724, 352)
        Me.SplitContainer2.SplitterDistance = 630
        Me.SplitContainer2.TabIndex = 0
        '
        'InvoicesJournalDataGridView
        '
        Me.InvoicesJournalDataGridView.AllowUserToAddRows = False
        Me.InvoicesJournalDataGridView.AllowUserToDeleteRows = False
        Me.InvoicesJournalDataGridView.AllowUserToOrderColumns = True
        Me.InvoicesJournalDataGridView.AutoGenerateColumns = False
        Me.InvoicesJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.InvoicesJournalDataGridJournalID, Me.InvoicesJournalDataGridDated, Me.InvoicesJournalDataGridJournalNo, Me.InvoicesJournalDataGridPONo, Me.InvoicesJournalDataGridTransTypeID, Me.InvoicesJournalDataGridAccountID, Me.InvoicesJournalDataGridTotalAmt, Me.InvoicesJournalDataGridDrCrID, Me.InvoicesJournalDataGridNameID, Me.InvoicesJournalDataGridAddress, Me.InvoicesJournalDataGridTableID, Me.InvoicesJournalDataGridCustMsg, Me.InvoicesJournalDataGridMemo, Me.InvoicesJournalDataGridClassID, Me.InvoicesJournalDataGridActDepositedTo, Me.InvoicesJournalDataGridProviderID, Me.InvoicesJournalDataGridCustomerID, Me.InvoicesJournalDataGridPymtMethodID, Me.InvoicesJournalDataGridPaid, Me.InvoicesJournalDataGridVoid, Me.InvoicesJournalDataGridReconciled, Me.InvoicesJournalDataGridLastUpdated})
        Me.InvoicesJournalDataGridView.DataSource = Me.InvoicesJournalBindingSource
        Me.InvoicesJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.InvoicesJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.InvoicesJournalDataGridView.Name = "InvoicesJournalDataGridView"
        Me.InvoicesJournalDataGridView.ReadOnly = True
        Me.InvoicesJournalDataGridView.RowHeadersVisible = False
        Me.InvoicesJournalDataGridView.Size = New System.Drawing.Size(626, 348)
        Me.InvoicesJournalDataGridView.TabIndex = 0
        '
        'InvoicesJournalDataGridJournalID
        '
        Me.InvoicesJournalDataGridJournalID.DataPropertyName = "JournalID"
        Me.InvoicesJournalDataGridJournalID.HeaderText = "JournalID"
        Me.InvoicesJournalDataGridJournalID.Name = "InvoicesJournalDataGridJournalID"
        Me.InvoicesJournalDataGridJournalID.ReadOnly = True
        Me.InvoicesJournalDataGridJournalID.Visible = False
        '
        'InvoicesJournalDataGridDated
        '
        Me.InvoicesJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle3.Format = "d"
        Me.InvoicesJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle3
        Me.InvoicesJournalDataGridDated.HeaderText = "Date"
        Me.InvoicesJournalDataGridDated.Name = "InvoicesJournalDataGridDated"
        Me.InvoicesJournalDataGridDated.ReadOnly = True
        '
        'InvoicesJournalDataGridJournalNo
        '
        Me.InvoicesJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.InvoicesJournalDataGridJournalNo.HeaderText = "Invoice No"
        Me.InvoicesJournalDataGridJournalNo.Name = "InvoicesJournalDataGridJournalNo"
        Me.InvoicesJournalDataGridJournalNo.ReadOnly = True
        '
        'InvoicesJournalDataGridPONo
        '
        Me.InvoicesJournalDataGridPONo.DataPropertyName = "PONo"
        Me.InvoicesJournalDataGridPONo.HeaderText = "PO No"
        Me.InvoicesJournalDataGridPONo.Name = "InvoicesJournalDataGridPONo"
        Me.InvoicesJournalDataGridPONo.ReadOnly = True
        '
        'InvoicesJournalDataGridTransTypeID
        '
        Me.InvoicesJournalDataGridTransTypeID.DataPropertyName = "TransTypeID"
        Me.InvoicesJournalDataGridTransTypeID.HeaderText = "TransTypeID"
        Me.InvoicesJournalDataGridTransTypeID.Name = "InvoicesJournalDataGridTransTypeID"
        Me.InvoicesJournalDataGridTransTypeID.ReadOnly = True
        Me.InvoicesJournalDataGridTransTypeID.Visible = False
        '
        'InvoicesJournalDataGridAccountID
        '
        Me.InvoicesJournalDataGridAccountID.DataPropertyName = "AccountID"
        Me.InvoicesJournalDataGridAccountID.DataSource = Me.AccountsBindingSource5
        Me.InvoicesJournalDataGridAccountID.DisplayMember = "Account"
        Me.InvoicesJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.InvoicesJournalDataGridAccountID.HeaderText = "Account"
        Me.InvoicesJournalDataGridAccountID.Name = "InvoicesJournalDataGridAccountID"
        Me.InvoicesJournalDataGridAccountID.ReadOnly = True
        Me.InvoicesJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.InvoicesJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.InvoicesJournalDataGridAccountID.ValueMember = "AccountID"
        Me.InvoicesJournalDataGridAccountID.Width = 130
        '
        'AccountsBindingSource5
        '
        Me.AccountsBindingSource5.DataMember = "Accounts"
        Me.AccountsBindingSource5.DataSource = Me.MyDataSet
        '
        'InvoicesJournalDataGridTotalAmt
        '
        Me.InvoicesJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0.00"
        Me.InvoicesJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle4
        Me.InvoicesJournalDataGridTotalAmt.HeaderText = "Total Amt"
        Me.InvoicesJournalDataGridTotalAmt.Name = "InvoicesJournalDataGridTotalAmt"
        Me.InvoicesJournalDataGridTotalAmt.ReadOnly = True
        '
        'InvoicesJournalDataGridDrCrID
        '
        Me.InvoicesJournalDataGridDrCrID.DataPropertyName = "DrCrID"
        Me.InvoicesJournalDataGridDrCrID.HeaderText = "DrCrID"
        Me.InvoicesJournalDataGridDrCrID.Name = "InvoicesJournalDataGridDrCrID"
        Me.InvoicesJournalDataGridDrCrID.ReadOnly = True
        Me.InvoicesJournalDataGridDrCrID.Visible = False
        '
        'InvoicesJournalDataGridNameID
        '
        Me.InvoicesJournalDataGridNameID.DataPropertyName = "NameID"
        Me.InvoicesJournalDataGridNameID.HeaderText = "NameID"
        Me.InvoicesJournalDataGridNameID.Name = "InvoicesJournalDataGridNameID"
        Me.InvoicesJournalDataGridNameID.ReadOnly = True
        Me.InvoicesJournalDataGridNameID.Visible = False
        '
        'InvoicesJournalDataGridAddress
        '
        Me.InvoicesJournalDataGridAddress.DataPropertyName = "Address"
        Me.InvoicesJournalDataGridAddress.HeaderText = "Address"
        Me.InvoicesJournalDataGridAddress.Name = "InvoicesJournalDataGridAddress"
        Me.InvoicesJournalDataGridAddress.ReadOnly = True
        Me.InvoicesJournalDataGridAddress.Width = 130
        '
        'InvoicesJournalDataGridTableID
        '
        Me.InvoicesJournalDataGridTableID.DataPropertyName = "TableID"
        Me.InvoicesJournalDataGridTableID.HeaderText = "TableID"
        Me.InvoicesJournalDataGridTableID.Name = "InvoicesJournalDataGridTableID"
        Me.InvoicesJournalDataGridTableID.ReadOnly = True
        Me.InvoicesJournalDataGridTableID.Visible = False
        '
        'InvoicesJournalDataGridCustMsg
        '
        Me.InvoicesJournalDataGridCustMsg.DataPropertyName = "CustMsg"
        Me.InvoicesJournalDataGridCustMsg.HeaderText = "Customer Msg"
        Me.InvoicesJournalDataGridCustMsg.Name = "InvoicesJournalDataGridCustMsg"
        Me.InvoicesJournalDataGridCustMsg.ReadOnly = True
        Me.InvoicesJournalDataGridCustMsg.Width = 150
        '
        'InvoicesJournalDataGridMemo
        '
        Me.InvoicesJournalDataGridMemo.DataPropertyName = "Memo"
        Me.InvoicesJournalDataGridMemo.HeaderText = "Memo"
        Me.InvoicesJournalDataGridMemo.Name = "InvoicesJournalDataGridMemo"
        Me.InvoicesJournalDataGridMemo.ReadOnly = True
        Me.InvoicesJournalDataGridMemo.Width = 150
        '
        'InvoicesJournalDataGridClassID
        '
        Me.InvoicesJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.InvoicesJournalDataGridClassID.DataSource = Me.ClassOfTransBindingSource1
        Me.InvoicesJournalDataGridClassID.DisplayMember = "ClassOfTrans"
        Me.InvoicesJournalDataGridClassID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.InvoicesJournalDataGridClassID.HeaderText = "Class"
        Me.InvoicesJournalDataGridClassID.Name = "InvoicesJournalDataGridClassID"
        Me.InvoicesJournalDataGridClassID.ReadOnly = True
        Me.InvoicesJournalDataGridClassID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.InvoicesJournalDataGridClassID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.InvoicesJournalDataGridClassID.ValueMember = "ClassID"
        '
        'ClassOfTransBindingSource1
        '
        Me.ClassOfTransBindingSource1.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource1.DataSource = Me.MyDataSet
        '
        'InvoicesJournalDataGridActDepositedTo
        '
        Me.InvoicesJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.InvoicesJournalDataGridActDepositedTo.HeaderText = "ActDepositedTo"
        Me.InvoicesJournalDataGridActDepositedTo.Name = "InvoicesJournalDataGridActDepositedTo"
        Me.InvoicesJournalDataGridActDepositedTo.ReadOnly = True
        Me.InvoicesJournalDataGridActDepositedTo.Visible = False
        '
        'InvoicesJournalDataGridProviderID
        '
        Me.InvoicesJournalDataGridProviderID.DataPropertyName = "ProviderID"
        Me.InvoicesJournalDataGridProviderID.HeaderText = "ProviderID"
        Me.InvoicesJournalDataGridProviderID.Name = "InvoicesJournalDataGridProviderID"
        Me.InvoicesJournalDataGridProviderID.ReadOnly = True
        Me.InvoicesJournalDataGridProviderID.Visible = False
        '
        'InvoicesJournalDataGridCustomerID
        '
        Me.InvoicesJournalDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.InvoicesJournalDataGridCustomerID.HeaderText = "CustomerID"
        Me.InvoicesJournalDataGridCustomerID.Name = "InvoicesJournalDataGridCustomerID"
        Me.InvoicesJournalDataGridCustomerID.ReadOnly = True
        Me.InvoicesJournalDataGridCustomerID.Visible = False
        '
        'InvoicesJournalDataGridPymtMethodID
        '
        Me.InvoicesJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.InvoicesJournalDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.InvoicesJournalDataGridPymtMethodID.Name = "InvoicesJournalDataGridPymtMethodID"
        Me.InvoicesJournalDataGridPymtMethodID.ReadOnly = True
        Me.InvoicesJournalDataGridPymtMethodID.Visible = False
        '
        'InvoicesJournalDataGridPaid
        '
        Me.InvoicesJournalDataGridPaid.DataPropertyName = "Paid"
        Me.InvoicesJournalDataGridPaid.HeaderText = "Paid"
        Me.InvoicesJournalDataGridPaid.Name = "InvoicesJournalDataGridPaid"
        Me.InvoicesJournalDataGridPaid.ReadOnly = True
        Me.InvoicesJournalDataGridPaid.Visible = False
        '
        'InvoicesJournalDataGridVoid
        '
        Me.InvoicesJournalDataGridVoid.DataPropertyName = "Void"
        Me.InvoicesJournalDataGridVoid.HeaderText = "Void"
        Me.InvoicesJournalDataGridVoid.Name = "InvoicesJournalDataGridVoid"
        Me.InvoicesJournalDataGridVoid.ReadOnly = True
        Me.InvoicesJournalDataGridVoid.Visible = False
        '
        'InvoicesJournalDataGridReconciled
        '
        Me.InvoicesJournalDataGridReconciled.DataPropertyName = "Reconciled"
        Me.InvoicesJournalDataGridReconciled.HeaderText = "Reconciled"
        Me.InvoicesJournalDataGridReconciled.Name = "InvoicesJournalDataGridReconciled"
        Me.InvoicesJournalDataGridReconciled.ReadOnly = True
        Me.InvoicesJournalDataGridReconciled.Visible = False
        '
        'InvoicesJournalDataGridLastUpdated
        '
        Me.InvoicesJournalDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.InvoicesJournalDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.InvoicesJournalDataGridLastUpdated.Name = "InvoicesJournalDataGridLastUpdated"
        Me.InvoicesJournalDataGridLastUpdated.ReadOnly = True
        Me.InvoicesJournalDataGridLastUpdated.Visible = False
        '
        'InvoicesJournalBindingSource
        '
        Me.InvoicesJournalBindingSource.DataMember = "Journal"
        Me.InvoicesJournalBindingSource.DataSource = Me.MyDataSet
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
        Me.SplitContainer7.Panel1.Controls.Add(Me.NewInvoiceButton)
        Me.SplitContainer7.Panel1.Controls.Add(Me.CloneInvoiceButton)
        Me.SplitContainer7.Panel1.Controls.Add(Me.EditInvoiceButton)
        '
        'SplitContainer7.Panel2
        '
        Me.SplitContainer7.Panel2.Controls.Add(Me.DeleteInvoiceButton)
        Me.SplitContainer7.Size = New System.Drawing.Size(86, 348)
        Me.SplitContainer7.SplitterDistance = 274
        Me.SplitContainer7.TabIndex = 18
        '
        'NewInvoiceButton
        '
        Me.NewInvoiceButton.Location = New System.Drawing.Point(7, 12)
        Me.NewInvoiceButton.Name = "NewInvoiceButton"
        Me.NewInvoiceButton.Size = New System.Drawing.Size(75, 23)
        Me.NewInvoiceButton.TabIndex = 12
        Me.NewInvoiceButton.Text = "Add New"
        Me.NewInvoiceButton.UseVisualStyleBackColor = True
        '
        'CloneInvoiceButton
        '
        Me.CloneInvoiceButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneInvoiceButton.Name = "CloneInvoiceButton"
        Me.CloneInvoiceButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneInvoiceButton.TabIndex = 14
        Me.CloneInvoiceButton.Text = "Clone"
        Me.CloneInvoiceButton.UseVisualStyleBackColor = True
        '
        'EditInvoiceButton
        '
        Me.EditInvoiceButton.Location = New System.Drawing.Point(7, 41)
        Me.EditInvoiceButton.Name = "EditInvoiceButton"
        Me.EditInvoiceButton.Size = New System.Drawing.Size(75, 23)
        Me.EditInvoiceButton.TabIndex = 13
        Me.EditInvoiceButton.Text = "Details"
        Me.EditInvoiceButton.UseVisualStyleBackColor = True
        '
        'DeleteInvoiceButton
        '
        Me.DeleteInvoiceButton.Location = New System.Drawing.Point(7, 12)
        Me.DeleteInvoiceButton.Name = "DeleteInvoiceButton"
        Me.DeleteInvoiceButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteInvoiceButton.TabIndex = 15
        Me.DeleteInvoiceButton.Text = "Delete"
        Me.DeleteInvoiceButton.UseVisualStyleBackColor = True
        '
        'PaymentsTabPage
        '
        Me.PaymentsTabPage.Controls.Add(Me.SplitContainer3)
        Me.PaymentsTabPage.Location = New System.Drawing.Point(4, 22)
        Me.PaymentsTabPage.Name = "PaymentsTabPage"
        Me.PaymentsTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.PaymentsTabPage.Size = New System.Drawing.Size(730, 358)
        Me.PaymentsTabPage.TabIndex = 2
        Me.PaymentsTabPage.Text = "Payments Recieved"
        Me.PaymentsTabPage.UseVisualStyleBackColor = True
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
        Me.SplitContainer3.Panel2.Controls.Add(Me.SplitContainer6)
        Me.SplitContainer3.Size = New System.Drawing.Size(724, 352)
        Me.SplitContainer3.SplitterDistance = 630
        Me.SplitContainer3.TabIndex = 0
        '
        'PaymentsJournalDataGridView
        '
        Me.PaymentsJournalDataGridView.AllowUserToAddRows = False
        Me.PaymentsJournalDataGridView.AllowUserToDeleteRows = False
        Me.PaymentsJournalDataGridView.AllowUserToOrderColumns = True
        Me.PaymentsJournalDataGridView.AutoGenerateColumns = False
        Me.PaymentsJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PaymentsJournalDataGridJournalID, Me.PaymentsJournalDataGridDated, Me.PaymentsJournalDataGridJournalNo, Me.PaymentsJournalDataGridChequeNo, Me.PaymentsJournalDataGridTransTypeID, Me.PaymentsJournalDataGridAccountID, Me.PaymentsJournalDataGridActDepositedTo, Me.PaymentsJournalDataGridTotalAmt, Me.PaymentsJournalDataGridPymtMethodID, Me.PaymentsJournalDataGridDrCrID, Me.PaymentsJournalDataGridNameID, Me.PaymentsJournalDataGridMemo, Me.PaymentsJournalDataGridTableID, Me.PaymentsJournalDataGridProviderID, Me.PaymentsJournalDataGridCustomerID, Me.PaymentsJournalDataGridClassID, Me.PaymentsJournalDataGridReconciled, Me.PaymentsJournalDataGridLastUpdated})
        Me.PaymentsJournalDataGridView.DataSource = Me.PaymentsJournalBindingSource
        Me.PaymentsJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PaymentsJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.PaymentsJournalDataGridView.Name = "PaymentsJournalDataGridView"
        Me.PaymentsJournalDataGridView.ReadOnly = True
        Me.PaymentsJournalDataGridView.RowHeadersVisible = False
        Me.PaymentsJournalDataGridView.Size = New System.Drawing.Size(626, 348)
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
        'PaymentsJournalDataGridDated
        '
        Me.PaymentsJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle5.Format = "d"
        Me.PaymentsJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle5
        Me.PaymentsJournalDataGridDated.HeaderText = "Date"
        Me.PaymentsJournalDataGridDated.Name = "PaymentsJournalDataGridDated"
        Me.PaymentsJournalDataGridDated.ReadOnly = True
        '
        'PaymentsJournalDataGridJournalNo
        '
        Me.PaymentsJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.PaymentsJournalDataGridJournalNo.HeaderText = "Number"
        Me.PaymentsJournalDataGridJournalNo.Name = "PaymentsJournalDataGridJournalNo"
        Me.PaymentsJournalDataGridJournalNo.ReadOnly = True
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
        Me.PaymentsJournalDataGridAccountID.DataSource = Me.AccountsBindingSource3
        Me.PaymentsJournalDataGridAccountID.DisplayMember = "Account"
        Me.PaymentsJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.PaymentsJournalDataGridAccountID.HeaderText = "Account"
        Me.PaymentsJournalDataGridAccountID.Name = "PaymentsJournalDataGridAccountID"
        Me.PaymentsJournalDataGridAccountID.ReadOnly = True
        Me.PaymentsJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PaymentsJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.PaymentsJournalDataGridAccountID.ValueMember = "AccountID"
        '
        'AccountsBindingSource3
        '
        Me.AccountsBindingSource3.DataMember = "Accounts"
        Me.AccountsBindingSource3.DataSource = Me.MyDataSet
        '
        'PaymentsJournalDataGridActDepositedTo
        '
        Me.PaymentsJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.PaymentsJournalDataGridActDepositedTo.DataSource = Me.AccountsBindingSource4
        Me.PaymentsJournalDataGridActDepositedTo.DisplayMember = "Account"
        Me.PaymentsJournalDataGridActDepositedTo.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.PaymentsJournalDataGridActDepositedTo.HeaderText = "Deposited To"
        Me.PaymentsJournalDataGridActDepositedTo.Name = "PaymentsJournalDataGridActDepositedTo"
        Me.PaymentsJournalDataGridActDepositedTo.ReadOnly = True
        Me.PaymentsJournalDataGridActDepositedTo.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PaymentsJournalDataGridActDepositedTo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.PaymentsJournalDataGridActDepositedTo.ValueMember = "AccountID"
        '
        'AccountsBindingSource4
        '
        Me.AccountsBindingSource4.DataMember = "Accounts"
        Me.AccountsBindingSource4.DataSource = Me.MyDataSet
        '
        'PaymentsJournalDataGridTotalAmt
        '
        Me.PaymentsJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0.00"
        Me.PaymentsJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle6
        Me.PaymentsJournalDataGridTotalAmt.HeaderText = "Total Amt"
        Me.PaymentsJournalDataGridTotalAmt.Name = "PaymentsJournalDataGridTotalAmt"
        Me.PaymentsJournalDataGridTotalAmt.ReadOnly = True
        '
        'PaymentsJournalDataGridPymtMethodID
        '
        Me.PaymentsJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.PaymentsJournalDataGridPymtMethodID.DataSource = Me.PymtMethodBindingSource
        Me.PaymentsJournalDataGridPymtMethodID.DisplayMember = "PymtMethod"
        Me.PaymentsJournalDataGridPymtMethodID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.PaymentsJournalDataGridPymtMethodID.HeaderText = "Payment Method"
        Me.PaymentsJournalDataGridPymtMethodID.Name = "PaymentsJournalDataGridPymtMethodID"
        Me.PaymentsJournalDataGridPymtMethodID.ReadOnly = True
        Me.PaymentsJournalDataGridPymtMethodID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.PaymentsJournalDataGridPymtMethodID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.PaymentsJournalDataGridPymtMethodID.ValueMember = "PymtMethodID"
        '
        'PymtMethodBindingSource
        '
        Me.PymtMethodBindingSource.DataMember = "PymtMethod"
        Me.PymtMethodBindingSource.DataSource = Me.MyDataSet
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
        'PaymentsJournalDataGridMemo
        '
        Me.PaymentsJournalDataGridMemo.DataPropertyName = "Memo"
        Me.PaymentsJournalDataGridMemo.HeaderText = "Memo"
        Me.PaymentsJournalDataGridMemo.Name = "PaymentsJournalDataGridMemo"
        Me.PaymentsJournalDataGridMemo.ReadOnly = True
        Me.PaymentsJournalDataGridMemo.Width = 180
        '
        'PaymentsJournalDataGridTableID
        '
        Me.PaymentsJournalDataGridTableID.DataPropertyName = "TableID"
        Me.PaymentsJournalDataGridTableID.HeaderText = "TableID"
        Me.PaymentsJournalDataGridTableID.Name = "PaymentsJournalDataGridTableID"
        Me.PaymentsJournalDataGridTableID.ReadOnly = True
        Me.PaymentsJournalDataGridTableID.Visible = False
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
        'PaymentsJournalDataGridClassID
        '
        Me.PaymentsJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.PaymentsJournalDataGridClassID.HeaderText = "ClassID"
        Me.PaymentsJournalDataGridClassID.Name = "PaymentsJournalDataGridClassID"
        Me.PaymentsJournalDataGridClassID.ReadOnly = True
        Me.PaymentsJournalDataGridClassID.Visible = False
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
        Me.SplitContainer6.Panel1.Controls.Add(Me.NewPymtButton)
        Me.SplitContainer6.Panel1.Controls.Add(Me.ClonePymtButton)
        Me.SplitContainer6.Panel1.Controls.Add(Me.EditPymtButton)
        '
        'SplitContainer6.Panel2
        '
        Me.SplitContainer6.Panel2.Controls.Add(Me.DeletePymtButton)
        Me.SplitContainer6.Size = New System.Drawing.Size(86, 348)
        Me.SplitContainer6.SplitterDistance = 274
        Me.SplitContainer6.TabIndex = 18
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
        'CrNoteTabPage
        '
        Me.CrNoteTabPage.Controls.Add(Me.SplitContainer4)
        Me.CrNoteTabPage.Location = New System.Drawing.Point(4, 22)
        Me.CrNoteTabPage.Name = "CrNoteTabPage"
        Me.CrNoteTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.CrNoteTabPage.Size = New System.Drawing.Size(730, 358)
        Me.CrNoteTabPage.TabIndex = 3
        Me.CrNoteTabPage.Text = "Credit Notes"
        Me.CrNoteTabPage.UseVisualStyleBackColor = True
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
        Me.SplitContainer4.Panel1.Controls.Add(Me.CrNotesJournalDataGridView)
        '
        'SplitContainer4.Panel2
        '
        Me.SplitContainer4.Panel2.Controls.Add(Me.SplitContainer5)
        Me.SplitContainer4.Size = New System.Drawing.Size(724, 352)
        Me.SplitContainer4.SplitterDistance = 630
        Me.SplitContainer4.TabIndex = 0
        '
        'CrNotesJournalDataGridView
        '
        Me.CrNotesJournalDataGridView.AllowUserToAddRows = False
        Me.CrNotesJournalDataGridView.AllowUserToDeleteRows = False
        Me.CrNotesJournalDataGridView.AllowUserToOrderColumns = True
        Me.CrNotesJournalDataGridView.AutoGenerateColumns = False
        Me.CrNotesJournalDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CrNotesJournalDataGridJournalID, Me.CrNotesJournalDataGridDated, Me.CrNotesJournalDataGridJournalNo, Me.CrNotesJournalDataGridPONo, Me.CrNotesJournalDataGridTransTypeID, Me.CrNotesJournalDataGridAccountID, Me.CrNotesJournalDataGridTotalAmt, Me.CrNotesJournalDataGridDrCrID, Me.CrNotesJournalDataGridNameID, Me.CrNotesJournalDataGridAddress, Me.CrNotesJournalDataGridTableID, Me.CrNotesJournalDataGridCustMsg, Me.CrNotesJournalDataGridMemo, Me.CrNotesJournalDataGridClassID, Me.CrNotesJournalDataGridActDepositedTo, Me.CrNotesJournalDataGridProviderID, Me.CrNotesJournalDataGridCustomerID, Me.CrNotesJournalDataGridPymtMethodID, Me.CrNotesJournalDataGridReconciled, Me.CrNotesJournalDataGridLastUpdated})
        Me.CrNotesJournalDataGridView.DataSource = Me.CrNotesJournalBindingSource
        Me.CrNotesJournalDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CrNotesJournalDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.CrNotesJournalDataGridView.Name = "CrNotesJournalDataGridView"
        Me.CrNotesJournalDataGridView.ReadOnly = True
        Me.CrNotesJournalDataGridView.RowHeadersVisible = False
        Me.CrNotesJournalDataGridView.Size = New System.Drawing.Size(626, 348)
        Me.CrNotesJournalDataGridView.TabIndex = 0
        '
        'CrNotesJournalDataGridJournalID
        '
        Me.CrNotesJournalDataGridJournalID.DataPropertyName = "JournalID"
        Me.CrNotesJournalDataGridJournalID.HeaderText = "JournalID"
        Me.CrNotesJournalDataGridJournalID.Name = "CrNotesJournalDataGridJournalID"
        Me.CrNotesJournalDataGridJournalID.ReadOnly = True
        Me.CrNotesJournalDataGridJournalID.Visible = False
        '
        'CrNotesJournalDataGridDated
        '
        Me.CrNotesJournalDataGridDated.DataPropertyName = "Dated"
        DataGridViewCellStyle7.Format = "d"
        Me.CrNotesJournalDataGridDated.DefaultCellStyle = DataGridViewCellStyle7
        Me.CrNotesJournalDataGridDated.HeaderText = "Date"
        Me.CrNotesJournalDataGridDated.Name = "CrNotesJournalDataGridDated"
        Me.CrNotesJournalDataGridDated.ReadOnly = True
        '
        'CrNotesJournalDataGridJournalNo
        '
        Me.CrNotesJournalDataGridJournalNo.DataPropertyName = "JournalNo"
        Me.CrNotesJournalDataGridJournalNo.HeaderText = "Credit No"
        Me.CrNotesJournalDataGridJournalNo.Name = "CrNotesJournalDataGridJournalNo"
        Me.CrNotesJournalDataGridJournalNo.ReadOnly = True
        '
        'CrNotesJournalDataGridPONo
        '
        Me.CrNotesJournalDataGridPONo.DataPropertyName = "PONo"
        Me.CrNotesJournalDataGridPONo.HeaderText = "PO No"
        Me.CrNotesJournalDataGridPONo.Name = "CrNotesJournalDataGridPONo"
        Me.CrNotesJournalDataGridPONo.ReadOnly = True
        '
        'CrNotesJournalDataGridTransTypeID
        '
        Me.CrNotesJournalDataGridTransTypeID.DataPropertyName = "TransTypeID"
        Me.CrNotesJournalDataGridTransTypeID.HeaderText = "TransTypeID"
        Me.CrNotesJournalDataGridTransTypeID.Name = "CrNotesJournalDataGridTransTypeID"
        Me.CrNotesJournalDataGridTransTypeID.ReadOnly = True
        Me.CrNotesJournalDataGridTransTypeID.Visible = False
        '
        'CrNotesJournalDataGridAccountID
        '
        Me.CrNotesJournalDataGridAccountID.DataPropertyName = "AccountID"
        Me.CrNotesJournalDataGridAccountID.DataSource = Me.AccountsBindingSource2
        Me.CrNotesJournalDataGridAccountID.DisplayMember = "Account"
        Me.CrNotesJournalDataGridAccountID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.CrNotesJournalDataGridAccountID.HeaderText = "Account"
        Me.CrNotesJournalDataGridAccountID.Name = "CrNotesJournalDataGridAccountID"
        Me.CrNotesJournalDataGridAccountID.ReadOnly = True
        Me.CrNotesJournalDataGridAccountID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CrNotesJournalDataGridAccountID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.CrNotesJournalDataGridAccountID.ValueMember = "AccountID"
        Me.CrNotesJournalDataGridAccountID.Width = 130
        '
        'AccountsBindingSource2
        '
        Me.AccountsBindingSource2.DataMember = "Accounts"
        Me.AccountsBindingSource2.DataSource = Me.MyDataSet
        '
        'CrNotesJournalDataGridTotalAmt
        '
        Me.CrNotesJournalDataGridTotalAmt.DataPropertyName = "TotalAmt"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle8.Format = "N2"
        DataGridViewCellStyle8.NullValue = "0.00"
        Me.CrNotesJournalDataGridTotalAmt.DefaultCellStyle = DataGridViewCellStyle8
        Me.CrNotesJournalDataGridTotalAmt.HeaderText = "Total Amt"
        Me.CrNotesJournalDataGridTotalAmt.Name = "CrNotesJournalDataGridTotalAmt"
        Me.CrNotesJournalDataGridTotalAmt.ReadOnly = True
        '
        'CrNotesJournalDataGridDrCrID
        '
        Me.CrNotesJournalDataGridDrCrID.DataPropertyName = "DrCrID"
        Me.CrNotesJournalDataGridDrCrID.HeaderText = "DrCrID"
        Me.CrNotesJournalDataGridDrCrID.Name = "CrNotesJournalDataGridDrCrID"
        Me.CrNotesJournalDataGridDrCrID.ReadOnly = True
        Me.CrNotesJournalDataGridDrCrID.Visible = False
        '
        'CrNotesJournalDataGridNameID
        '
        Me.CrNotesJournalDataGridNameID.DataPropertyName = "NameID"
        Me.CrNotesJournalDataGridNameID.HeaderText = "NameID"
        Me.CrNotesJournalDataGridNameID.Name = "CrNotesJournalDataGridNameID"
        Me.CrNotesJournalDataGridNameID.ReadOnly = True
        Me.CrNotesJournalDataGridNameID.Visible = False
        '
        'CrNotesJournalDataGridAddress
        '
        Me.CrNotesJournalDataGridAddress.DataPropertyName = "Address"
        Me.CrNotesJournalDataGridAddress.HeaderText = "Address"
        Me.CrNotesJournalDataGridAddress.Name = "CrNotesJournalDataGridAddress"
        Me.CrNotesJournalDataGridAddress.ReadOnly = True
        Me.CrNotesJournalDataGridAddress.Width = 130
        '
        'CrNotesJournalDataGridTableID
        '
        Me.CrNotesJournalDataGridTableID.DataPropertyName = "TableID"
        Me.CrNotesJournalDataGridTableID.HeaderText = "TableID"
        Me.CrNotesJournalDataGridTableID.Name = "CrNotesJournalDataGridTableID"
        Me.CrNotesJournalDataGridTableID.ReadOnly = True
        Me.CrNotesJournalDataGridTableID.Visible = False
        '
        'CrNotesJournalDataGridCustMsg
        '
        Me.CrNotesJournalDataGridCustMsg.DataPropertyName = "CustMsg"
        Me.CrNotesJournalDataGridCustMsg.HeaderText = "Customer Msg"
        Me.CrNotesJournalDataGridCustMsg.Name = "CrNotesJournalDataGridCustMsg"
        Me.CrNotesJournalDataGridCustMsg.ReadOnly = True
        Me.CrNotesJournalDataGridCustMsg.Width = 150
        '
        'CrNotesJournalDataGridMemo
        '
        Me.CrNotesJournalDataGridMemo.DataPropertyName = "Memo"
        Me.CrNotesJournalDataGridMemo.HeaderText = "Memo"
        Me.CrNotesJournalDataGridMemo.Name = "CrNotesJournalDataGridMemo"
        Me.CrNotesJournalDataGridMemo.ReadOnly = True
        Me.CrNotesJournalDataGridMemo.Width = 150
        '
        'CrNotesJournalDataGridClassID
        '
        Me.CrNotesJournalDataGridClassID.DataPropertyName = "ClassID"
        Me.CrNotesJournalDataGridClassID.DataSource = Me.ClassOfTransBindingSource2
        Me.CrNotesJournalDataGridClassID.DisplayMember = "ClassOfTrans"
        Me.CrNotesJournalDataGridClassID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.CrNotesJournalDataGridClassID.HeaderText = "Class"
        Me.CrNotesJournalDataGridClassID.Name = "CrNotesJournalDataGridClassID"
        Me.CrNotesJournalDataGridClassID.ReadOnly = True
        Me.CrNotesJournalDataGridClassID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CrNotesJournalDataGridClassID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.CrNotesJournalDataGridClassID.ValueMember = "ClassID"
        '
        'ClassOfTransBindingSource2
        '
        Me.ClassOfTransBindingSource2.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource2.DataSource = Me.MyDataSet
        '
        'CrNotesJournalDataGridActDepositedTo
        '
        Me.CrNotesJournalDataGridActDepositedTo.DataPropertyName = "ActDepositedTo"
        Me.CrNotesJournalDataGridActDepositedTo.HeaderText = "ActDepositedTo"
        Me.CrNotesJournalDataGridActDepositedTo.Name = "CrNotesJournalDataGridActDepositedTo"
        Me.CrNotesJournalDataGridActDepositedTo.ReadOnly = True
        Me.CrNotesJournalDataGridActDepositedTo.Visible = False
        '
        'CrNotesJournalDataGridProviderID
        '
        Me.CrNotesJournalDataGridProviderID.DataPropertyName = "ProviderID"
        Me.CrNotesJournalDataGridProviderID.HeaderText = "ProviderID"
        Me.CrNotesJournalDataGridProviderID.Name = "CrNotesJournalDataGridProviderID"
        Me.CrNotesJournalDataGridProviderID.ReadOnly = True
        Me.CrNotesJournalDataGridProviderID.Visible = False
        '
        'CrNotesJournalDataGridCustomerID
        '
        Me.CrNotesJournalDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.CrNotesJournalDataGridCustomerID.HeaderText = "CustomerID"
        Me.CrNotesJournalDataGridCustomerID.Name = "CrNotesJournalDataGridCustomerID"
        Me.CrNotesJournalDataGridCustomerID.ReadOnly = True
        Me.CrNotesJournalDataGridCustomerID.Visible = False
        '
        'CrNotesJournalDataGridPymtMethodID
        '
        Me.CrNotesJournalDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.CrNotesJournalDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.CrNotesJournalDataGridPymtMethodID.Name = "CrNotesJournalDataGridPymtMethodID"
        Me.CrNotesJournalDataGridPymtMethodID.ReadOnly = True
        Me.CrNotesJournalDataGridPymtMethodID.Visible = False
        '
        'CrNotesJournalDataGridReconciled
        '
        Me.CrNotesJournalDataGridReconciled.DataPropertyName = "Reconciled"
        Me.CrNotesJournalDataGridReconciled.HeaderText = "Reconciled"
        Me.CrNotesJournalDataGridReconciled.Name = "CrNotesJournalDataGridReconciled"
        Me.CrNotesJournalDataGridReconciled.ReadOnly = True
        Me.CrNotesJournalDataGridReconciled.Visible = False
        '
        'CrNotesJournalDataGridLastUpdated
        '
        Me.CrNotesJournalDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.CrNotesJournalDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.CrNotesJournalDataGridLastUpdated.Name = "CrNotesJournalDataGridLastUpdated"
        Me.CrNotesJournalDataGridLastUpdated.ReadOnly = True
        Me.CrNotesJournalDataGridLastUpdated.Visible = False
        '
        'CrNotesJournalBindingSource
        '
        Me.CrNotesJournalBindingSource.DataMember = "Journal"
        Me.CrNotesJournalBindingSource.DataSource = Me.MyDataSet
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
        Me.SplitContainer5.Panel1.Controls.Add(Me.NewCrNoteButton)
        Me.SplitContainer5.Panel1.Controls.Add(Me.CloneCrNoteButton)
        Me.SplitContainer5.Panel1.Controls.Add(Me.EditCrNoteButton)
        '
        'SplitContainer5.Panel2
        '
        Me.SplitContainer5.Panel2.Controls.Add(Me.DeleteCrNoteButton)
        Me.SplitContainer5.Size = New System.Drawing.Size(86, 348)
        Me.SplitContainer5.SplitterDistance = 274
        Me.SplitContainer5.TabIndex = 17
        '
        'NewCrNoteButton
        '
        Me.NewCrNoteButton.Location = New System.Drawing.Point(7, 12)
        Me.NewCrNoteButton.Name = "NewCrNoteButton"
        Me.NewCrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.NewCrNoteButton.TabIndex = 12
        Me.NewCrNoteButton.Text = "Add New"
        Me.NewCrNoteButton.UseVisualStyleBackColor = True
        '
        'CloneCrNoteButton
        '
        Me.CloneCrNoteButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneCrNoteButton.Name = "CloneCrNoteButton"
        Me.CloneCrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneCrNoteButton.TabIndex = 14
        Me.CloneCrNoteButton.Text = "Clone"
        Me.CloneCrNoteButton.UseVisualStyleBackColor = True
        '
        'EditCrNoteButton
        '
        Me.EditCrNoteButton.Location = New System.Drawing.Point(7, 41)
        Me.EditCrNoteButton.Name = "EditCrNoteButton"
        Me.EditCrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.EditCrNoteButton.TabIndex = 13
        Me.EditCrNoteButton.Text = "Details"
        Me.EditCrNoteButton.UseVisualStyleBackColor = True
        '
        'DeleteCrNoteButton
        '
        Me.DeleteCrNoteButton.Location = New System.Drawing.Point(7, 12)
        Me.DeleteCrNoteButton.Name = "DeleteCrNoteButton"
        Me.DeleteCrNoteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteCrNoteButton.TabIndex = 15
        Me.DeleteCrNoteButton.Text = "Delete"
        Me.DeleteCrNoteButton.UseVisualStyleBackColor = True
        '
        'AccountsBindingSource1
        '
        Me.AccountsBindingSource1.DataMember = "Accounts"
        Me.AccountsBindingSource1.DataSource = Me.MyDataSet
        '
        'TitleBindingSource1
        '
        Me.TitleBindingSource1.DataMember = "Title"
        Me.TitleBindingSource1.DataSource = Me.MyDataSet
        '
        'TaxCodeBindingSource2
        '
        Me.TaxCodeBindingSource2.DataMember = "TaxCode"
        Me.TaxCodeBindingSource2.DataSource = Me.MyDataSet
        '
        'ItemsBindingSource1
        '
        Me.ItemsBindingSource1.DataMember = "Items"
        Me.ItemsBindingSource1.DataSource = Me.MyDataSet
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'ClassOfTransBindingSource3
        '
        Me.ClassOfTransBindingSource3.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource3.DataSource = Me.MyDataSet
        '
        'PymtMethodBindingSource1
        '
        Me.PymtMethodBindingSource1.DataMember = "PymtMethod"
        Me.PymtMethodBindingSource1.DataSource = Me.MyDataSet
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'ItemsBindingSource
        '
        Me.ItemsBindingSource.DataMember = "Items"
        Me.ItemsBindingSource.DataSource = Me.MyDataSet
        '
        'TaxCodeBindingSource1
        '
        Me.TaxCodeBindingSource1.DataMember = "TaxCode"
        Me.TaxCodeBindingSource1.DataSource = Me.MyDataSet
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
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
        'JournalBSTableAdapter
        '
        Me.JournalBSTableAdapter.ClearBeforeFill = True
        '
        'JournalPLTableAdapter
        '
        Me.JournalPLTableAdapter.ClearBeforeFill = True
        '
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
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
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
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
        'CustomerManager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 416)
        Me.Controls.Add(Me.CustomerSplitContainer)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(500, 400)
        Me.Name = "CustomerManager"
        Me.Text = " Customer Management"
        Me.CustomerSplitContainer.Panel1.ResumeLayout(False)
        Me.CustomerSplitContainer.Panel1.PerformLayout()
        Me.CustomerSplitContainer.Panel2.ResumeLayout(False)
        Me.CustomerSplitContainer.ResumeLayout(False)
        CType(Me.CustMangCustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CustomerTabControl.ResumeLayout(False)
        Me.QuotationsTabPage.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.QuotationsJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.QuotationsJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer8.Panel1.ResumeLayout(False)
        Me.SplitContainer8.Panel2.ResumeLayout(False)
        Me.SplitContainer8.ResumeLayout(False)
        Me.InvoicesTabPage.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.InvoicesJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.InvoicesJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer7.Panel1.ResumeLayout(False)
        Me.SplitContainer7.Panel2.ResumeLayout(False)
        Me.SplitContainer7.ResumeLayout(False)
        Me.PaymentsTabPage.ResumeLayout(False)
        Me.SplitContainer3.Panel1.ResumeLayout(False)
        Me.SplitContainer3.Panel2.ResumeLayout(False)
        Me.SplitContainer3.ResumeLayout(False)
        CType(Me.PaymentsJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PaymentsJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer6.Panel1.ResumeLayout(False)
        Me.SplitContainer6.Panel2.ResumeLayout(False)
        Me.SplitContainer6.ResumeLayout(False)
        Me.CrNoteTabPage.ResumeLayout(False)
        Me.SplitContainer4.Panel1.ResumeLayout(False)
        Me.SplitContainer4.Panel2.ResumeLayout(False)
        Me.SplitContainer4.ResumeLayout(False)
        CType(Me.CrNotesJournalDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CrNotesJournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer5.Panel1.ResumeLayout(False)
        Me.SplitContainer5.Panel2.ResumeLayout(False)
        Me.SplitContainer5.ResumeLayout(False)
        CType(Me.AccountsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PymtMethodBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CustomerSplitContainer As System.Windows.Forms.SplitContainer
    Friend WithEvents CustomerTabControl As System.Windows.Forms.TabControl
    Friend WithEvents QuotationsTabPage As System.Windows.Forms.TabPage
    Friend WithEvents InvoicesTabPage As System.Windows.Forms.TabPage
    Friend WithEvents PaymentsTabPage As System.Windows.Forms.TabPage
    Friend WithEvents CrNoteTabPage As System.Windows.Forms.TabPage
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents CustMangCustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents CustomerDetailsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents QuotationsJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalTableAdapter As MainDataSetTableAdapters.JournalTableAdapter
    Friend WithEvents QuotationsJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents InvoicesJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PaymentsJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CrNotesJournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents ClassOfTransBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ClassOfTransTableAdapter As MainDataSetTableAdapters.ClassOfTransTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneQuotationButton As System.Windows.Forms.Button
    Friend WithEvents NewQuotationButton As System.Windows.Forms.Button
    Friend WithEvents EditQuotationButton As System.Windows.Forms.Button
    Friend WithEvents DeleteQuotationButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneInvoiceButton As System.Windows.Forms.Button
    Friend WithEvents NewInvoiceButton As System.Windows.Forms.Button
    Friend WithEvents EditInvoiceButton As System.Windows.Forms.Button
    Friend WithEvents DeleteInvoiceButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer3 As System.Windows.Forms.SplitContainer
    Friend WithEvents ClonePymtButton As System.Windows.Forms.Button
    Friend WithEvents NewPymtButton As System.Windows.Forms.Button
    Friend WithEvents EditPymtButton As System.Windows.Forms.Button
    Friend WithEvents DeletePymtButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer4 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneCrNoteButton As System.Windows.Forms.Button
    Friend WithEvents NewCrNoteButton As System.Windows.Forms.Button
    Friend WithEvents EditCrNoteButton As System.Windows.Forms.Button
    Friend WithEvents DeleteCrNoteButton As System.Windows.Forms.Button
    Friend WithEvents InvoicesJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AccountsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents ClassOfTransBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents PaymentsJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents CrNotesJournalDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AccountsBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents ClassOfTransBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsBindingSource3 As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsBindingSource4 As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodTableAdapter As MainDataSetTableAdapters.PymtMethodTableAdapter
    Friend WithEvents JournalBSTableAdapter As MainDataSetTableAdapters.JournalBSTableAdapter
    Friend WithEvents JournalPLTableAdapter As MainDataSetTableAdapters.JournalPLTableAdapter
    Friend WithEvents ClassOfTransBindingSource3 As System.Windows.Forms.BindingSource
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents ItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents TaxCodeBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents AccountTypeTableAdapter As MainDataSetTableAdapters.AccountTypeTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents ItemGroupTableAdapter As MainDataSetTableAdapters.ItemGroupTableAdapter
    Friend WithEvents ValuationMethodTableAdapter As MainDataSetTableAdapters.ValuationMethodTableAdapter
    Friend WithEvents ItemTypesTableAdapter As MainDataSetTableAdapters.ItemTypesTableAdapter
    Friend WithEvents TaxCodeBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents TitleBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents SplitContainer8 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer7 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer6 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer5 As System.Windows.Forms.SplitContainer
    Friend WithEvents AccountIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CustIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents QuotationsJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridPONo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents QuotationsJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridCustMsg As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridClassID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents QuotationsJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuotationsJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents QuotationsJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridChequeNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PaymentsJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PaymentsJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PaymentsJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridClassID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PaymentsJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents PaymentsJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridPONo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents CrNotesJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridCustMsg As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridClassID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents CrNotesJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CrNotesJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents CrNotesJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridJournalID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridDated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridJournalNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridPONo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridAccountID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents AccountsBindingSource5 As System.Windows.Forms.BindingSource
    Friend WithEvents InvoicesJournalDataGridTotalAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridDrCrID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridNameID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridAddress As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridTableID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridCustMsg As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridClassID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents InvoicesJournalDataGridActDepositedTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridProviderID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InvoicesJournalDataGridPaid As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents InvoicesJournalDataGridVoid As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents InvoicesJournalDataGridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents InvoicesJournalDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
