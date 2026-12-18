<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RequestForm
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(RequestForm))
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ProgressBar = New System.Windows.Forms.ToolStripProgressBar()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.TotalAmtPanel = New System.Windows.Forms.Panel()
        Me.TotalAmtTextBox = New System.Windows.Forms.TextBox()
        Me.POItemsRequestBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.TotalsLabel = New System.Windows.Forms.Label()
        Me.DiscountedAmtTextBox = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.DeptComboBox = New System.Windows.Forms.ComboBox()
        Me.CountyLabel = New System.Windows.Forms.Label()
        Me.CountyComboBox = New System.Windows.Forms.ComboBox()
        Me.BranchesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.RequiredByDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.RBDLabel = New System.Windows.Forms.Label()
        Me.RTypeLabel = New System.Windows.Forms.Label()
        Me.RequestTypeComboBox = New System.Windows.Forms.ComboBox()
        Me.PORequestTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PONoTextBox = New System.Windows.Forms.TextBox()
        Me.ReDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.RNoLabel = New System.Windows.Forms.Label()
        Me.DORLabel = New System.Windows.Forms.Label()
        Me.ProgrammanagerLabel = New System.Windows.Forms.Label()
        Me.ProgManagerComboBox = New System.Windows.Forms.ComboBox()
        Me.UserIDTextBox = New System.Windows.Forms.TextBox()
        Me.DepartmentIDTextBox = New System.Windows.Forms.TextBox()
        Me.BudgetAllocationGridView = New System.Windows.Forms.DataGridView()
        Me.dgvRequestID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvPIIDB = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvBudgetDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastUpdatedDataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BudgetContextMenuStrip = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.BudgetToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SplitContainer3 = New System.Windows.Forms.SplitContainer()
        Me.TabControl = New System.Windows.Forms.TabControl()
        Me.ItemsTabPage = New System.Windows.Forms.TabPage()
        Me.ItemDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvPOStoreID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvItemID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemsItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgvItemtype = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dgridPurchaseDesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DialogJournalBSDataGridProjectID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridPurchaseCost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRequiredBy = New ChurchManagement.GridCalendarClass.CalendarColumn()
        Me.dgvStockInHand = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvInTransit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DialogJournalBSDataGridNodeLevel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvActID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BSContextMenuStrip = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DeleteRowToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SearchItemToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DocTabPage = New System.Windows.Forms.TabPage()
        Me.SplitContainer4 = New System.Windows.Forms.SplitContainer()
        Me.SplitContainer6 = New System.Windows.Forms.SplitContainer()
        Me.PhotosGroupBox = New System.Windows.Forms.GroupBox()
        Me.FileListBox = New System.Windows.Forms.ListBox()
        Me.FilePictureBox = New System.Windows.Forms.PictureBox()
        Me.DelFileButton = New System.Windows.Forms.Button()
        Me.PrintFileButton = New System.Windows.Forms.Button()
        Me.EmailFileButton = New System.Windows.Forms.Button()
        Me.RenameFileButton = New System.Windows.Forms.Button()
        Me.AddFileButton = New System.Windows.Forms.Button()
        Me.EnlargeButton = New System.Windows.Forms.Button()
        Me.DoctsRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.BackPlayButton = New System.Windows.Forms.Button()
        Me.JustLabel = New System.Windows.Forms.Label()
        Me.StopButton = New System.Windows.Forms.Button()
        Me.MoveButton = New System.Windows.Forms.Button()
        Me.PlayButton = New System.Windows.Forms.Button()
        Me.isPetrolCheckBox = New System.Windows.Forms.CheckBox()
        Me.isPetrolLabel = New System.Windows.Forms.Label()
        Me.TripLabel = New System.Windows.Forms.Label()
        Me.TripGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ServiceDueTextBox = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.OdometerTextBox = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.KmTextBox = New System.Windows.Forms.TextBox()
        Me.DaysTextBox = New System.Windows.Forms.TextBox()
        Me.ContingencyBudgetTextBox = New System.Windows.Forms.TextBox()
        Me.TotalBudgetTextBox = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.FuelOilBudgetTextBox = New System.Windows.Forms.TextBox()
        Me.DSABudgetTextBox = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.isPetrolComboBox = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lperkmTextBox = New System.Windows.Forms.TextBox()
        Me.OilRateTextBox = New System.Windows.Forms.TextBox()
        Me.OilLitresTextBox = New System.Windows.Forms.TextBox()
        Me.FuelRateTextBox = New System.Windows.Forms.TextBox()
        Me.FuelLitresTextBox = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.HOULabel = New System.Windows.Forms.Label()
        Me.OperationsLabel = New System.Windows.Forms.Label()
        Me.OperApprovalComboBox = New System.Windows.Forms.ComboBox()
        Me.OperationsRequestStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FinanceLabel = New System.Windows.Forms.Label()
        Me.FinanceApprovalComboBox = New System.Windows.Forms.ComboBox()
        Me.FinanceRequestStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PILabel = New System.Windows.Forms.Label()
        Me.HoUComboBox = New System.Windows.Forms.ComboBox()
        Me.OperationsComboBox = New System.Windows.Forms.ComboBox()
        Me.HoUApprovalComboBox = New System.Windows.Forms.ComboBox()
        Me.POItemsRequestStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FinanceComboBox = New System.Windows.Forms.ComboBox()
        Me.PrinInvestigatorComboBox = New System.Windows.Forms.ComboBox()
        Me.PrinInvestApprovalComboBox = New System.Windows.Forms.ComboBox()
        Me.PIRequestStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.HOURichTextBox = New System.Windows.Forms.RichTextBox()
        Me.OperationsRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.FinanceRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.PrinInvestRichTextBox = New System.Windows.Forms.RichTextBox()
        Me.HoUDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.OperationsDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.FinaceDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.PIDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.CloseBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BasisBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FromLocationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ToLocationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VProjectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EventsContextMenuStrip = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.EventsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PONamesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.POEventsAllocationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.POBudgetAllocationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsProjectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ServiceItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ServicesProjectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.ProjectsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter()
        Me.ActivityBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ActivityTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter()
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.ItemTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter()
        Me.StockBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StockTableAdapter = New ChurchManagement.MainDataSetTableAdapters.StockTableAdapter()
        Me.POItemsRequestTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POItemsRequestTableAdapter()
        Me.POItemsRequestStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POItemsRequestStatusTableAdapter()
        Me.PORequestTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PORequestTypeTableAdapter()
        Me.DepartmentTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.BranchesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.LoadTimer = New System.Windows.Forms.Timer(Me.components)
        Me.PrintDialog1 = New System.Windows.Forms.PrintDialog()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.BasisTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BasisTableAdapter()
        Me.LocationsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LocationsTableAdapter()
        Me.PONamesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PONamesTableAdapter()
        Me.POBudgetAllocationTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POBudgetAllocationTableAdapter()
        Me.POEventsAllocationTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POEventsAllocationTableAdapter()
        Me.UsersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UsersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.POStoreBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.POStoreTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POStoreTableAdapter()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.TotalAmtPanel.SuspendLayout()
        CType(Me.POItemsRequestBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PORequestTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BudgetAllocationGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BudgetContextMenuStrip.SuspendLayout()
        CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer3.Panel1.SuspendLayout()
        Me.SplitContainer3.Panel2.SuspendLayout()
        Me.SplitContainer3.SuspendLayout()
        Me.TabControl.SuspendLayout()
        Me.ItemsTabPage.SuspendLayout()
        CType(Me.ItemDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.BSContextMenuStrip.SuspendLayout()
        Me.DocTabPage.SuspendLayout()
        CType(Me.SplitContainer4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer4.Panel2.SuspendLayout()
        Me.SplitContainer4.SuspendLayout()
        CType(Me.SplitContainer6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer6.Panel1.SuspendLayout()
        Me.SplitContainer6.SuspendLayout()
        Me.PhotosGroupBox.SuspendLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TripGroupBox.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.OperationsRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FinanceRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PIRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BasisBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FromLocationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ToLocationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VProjectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.EventsContextMenuStrip.SuspendLayout()
        CType(Me.PONamesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POEventsAllocationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POBudgetAllocationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsProjectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ServiceItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ServicesProjectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POStoreBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProgressBar, Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 504)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1163, 22)
        Me.StatusStrip1.TabIndex = 1
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ProgressBar
        '
        Me.ProgressBar.Name = "ProgressBar"
        Me.ProgressBar.Size = New System.Drawing.Size(100, 16)
        '
        'StatusLabel
        '
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(70, 17)
        Me.StatusLabel.Text = "Status Label"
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
        Me.SplitContainer1.Panel2.Controls.Add(Me.CloseBtn)
        Me.SplitContainer1.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer1.Size = New System.Drawing.Size(1163, 504)
        Me.SplitContainer1.SplitterDistance = 1059
        Me.SplitContainer1.TabIndex = 2
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.AutoScroll = True
        Me.SplitContainer2.Panel1.Controls.Add(Me.TotalAmtPanel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DiscountedAmtTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.Label4)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DeptComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CountyLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CountyComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RequiredByDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RBDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RTypeLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RequestTypeComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PONoTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ReDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RNoLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DORLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ProgrammanagerLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ProgManagerComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.UserIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DepartmentIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.BudgetAllocationGridView)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.SplitContainer3)
        Me.SplitContainer2.Panel2.Controls.Add(Me.Button3)
        Me.SplitContainer2.Size = New System.Drawing.Size(1059, 504)
        Me.SplitContainer2.SplitterDistance = 97
        Me.SplitContainer2.TabIndex = 6
        '
        'TotalAmtPanel
        '
        Me.TotalAmtPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TotalAmtPanel.Controls.Add(Me.TotalAmtTextBox)
        Me.TotalAmtPanel.Controls.Add(Me.TotalsLabel)
        Me.TotalAmtPanel.Location = New System.Drawing.Point(3, 64)
        Me.TotalAmtPanel.Name = "TotalAmtPanel"
        Me.TotalAmtPanel.Size = New System.Drawing.Size(319, 26)
        Me.TotalAmtPanel.TabIndex = 300
        '
        'TotalAmtTextBox
        '
        Me.TotalAmtTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.TotalAmtTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "TotalAmount", True))
        Me.TotalAmtTextBox.Location = New System.Drawing.Point(131, 2)
        Me.TotalAmtTextBox.Name = "TotalAmtTextBox"
        Me.TotalAmtTextBox.Size = New System.Drawing.Size(186, 20)
        Me.TotalAmtTextBox.TabIndex = 38
        Me.TotalAmtTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'POItemsRequestBindingSource
        '
        Me.POItemsRequestBindingSource.DataMember = "POItemsRequest"
        Me.POItemsRequestBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TotalsLabel
        '
        Me.TotalsLabel.AutoSize = True
        Me.TotalsLabel.Location = New System.Drawing.Point(3, 6)
        Me.TotalsLabel.Name = "TotalsLabel"
        Me.TotalsLabel.Size = New System.Drawing.Size(103, 13)
        Me.TotalsLabel.TabIndex = 41
        Me.TotalsLabel.Text = "Total Value Amount:"
        '
        'DiscountedAmtTextBox
        '
        Me.DiscountedAmtTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.DiscountedAmtTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "TotalAmt", True))
        Me.DiscountedAmtTextBox.Location = New System.Drawing.Point(459, 36)
        Me.DiscountedAmtTextBox.Name = "DiscountedAmtTextBox"
        Me.DiscountedAmtTextBox.Size = New System.Drawing.Size(138, 20)
        Me.DiscountedAmtTextBox.TabIndex = 44
        Me.DiscountedAmtTextBox.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(376, 71)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 13)
        Me.Label4.TabIndex = 43
        Me.Label4.Text = "Requested By:"
        Me.Label4.Visible = False
        '
        'DeptComboBox
        '
        Me.DeptComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "DepartmentID", True))
        Me.DeptComboBox.FormattingEnabled = True
        Me.DeptComboBox.Location = New System.Drawing.Point(135, 40)
        Me.DeptComboBox.Name = "DeptComboBox"
        Me.DeptComboBox.Size = New System.Drawing.Size(186, 21)
        Me.DeptComboBox.TabIndex = 42
        '
        'CountyLabel
        '
        Me.CountyLabel.AutoSize = True
        Me.CountyLabel.Location = New System.Drawing.Point(446, 7)
        Me.CountyLabel.Name = "CountyLabel"
        Me.CountyLabel.Size = New System.Drawing.Size(77, 13)
        Me.CountyLabel.TabIndex = 39
        Me.CountyLabel.Text = "County of Use:"
        Me.CountyLabel.Visible = False
        '
        'CountyComboBox
        '
        Me.CountyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "EmployeeID", True))
        Me.CountyComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.POItemsRequestBindingSource, "CountyID", True))
        Me.CountyComboBox.DataSource = Me.BranchesBindingSource
        Me.CountyComboBox.DisplayMember = "Branch"
        Me.CountyComboBox.FormattingEnabled = True
        Me.CountyComboBox.Location = New System.Drawing.Point(529, 4)
        Me.CountyComboBox.Name = "CountyComboBox"
        Me.CountyComboBox.Size = New System.Drawing.Size(83, 21)
        Me.CountyComboBox.TabIndex = 40
        Me.CountyComboBox.ValueMember = "BranchID"
        Me.CountyComboBox.Visible = False
        '
        'BranchesBindingSource
        '
        Me.BranchesBindingSource.DataMember = "Branches"
        Me.BranchesBindingSource.DataSource = Me.MyDataSet
        '
        'RequiredByDateTimePicker
        '
        Me.RequiredByDateTimePicker.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RequiredByDateTimePicker.CustomFormat = "dd-MMM-yyyy"
        Me.RequiredByDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "DateRequired", True))
        Me.RequiredByDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.RequiredByDateTimePicker.Location = New System.Drawing.Point(907, 63)
        Me.RequiredByDateTimePicker.Name = "RequiredByDateTimePicker"
        Me.RequiredByDateTimePicker.Size = New System.Drawing.Size(138, 20)
        Me.RequiredByDateTimePicker.TabIndex = 37
        '
        'RBDLabel
        '
        Me.RBDLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RBDLabel.AutoSize = True
        Me.RBDLabel.Location = New System.Drawing.Point(833, 68)
        Me.RBDLabel.Name = "RBDLabel"
        Me.RBDLabel.Size = New System.Drawing.Size(68, 13)
        Me.RBDLabel.TabIndex = 36
        Me.RBDLabel.Text = "Required By:"
        '
        'RTypeLabel
        '
        Me.RTypeLabel.AutoSize = True
        Me.RTypeLabel.Location = New System.Drawing.Point(8, 16)
        Me.RTypeLabel.Name = "RTypeLabel"
        Me.RTypeLabel.Size = New System.Drawing.Size(77, 13)
        Me.RTypeLabel.TabIndex = 34
        Me.RTypeLabel.Text = "Request Type:"
        '
        'RequestTypeComboBox
        '
        Me.RequestTypeComboBox.BackColor = System.Drawing.SystemColors.Info
        Me.RequestTypeComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.POItemsRequestBindingSource, "RequestTypeID", True))
        Me.RequestTypeComboBox.DataSource = Me.PORequestTypeBindingSource
        Me.RequestTypeComboBox.DisplayMember = "RequestType"
        Me.RequestTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.RequestTypeComboBox.Enabled = False
        Me.RequestTypeComboBox.FormattingEnabled = True
        Me.RequestTypeComboBox.Location = New System.Drawing.Point(136, 13)
        Me.RequestTypeComboBox.Name = "RequestTypeComboBox"
        Me.RequestTypeComboBox.Size = New System.Drawing.Size(186, 21)
        Me.RequestTypeComboBox.TabIndex = 35
        Me.RequestTypeComboBox.ValueMember = "TypeID"
        '
        'PORequestTypeBindingSource
        '
        Me.PORequestTypeBindingSource.DataMember = "PORequestType"
        Me.PORequestTypeBindingSource.DataSource = Me.MyDataSet
        '
        'PONoTextBox
        '
        Me.PONoTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PONoTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.PONoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "PONumber", True))
        Me.PONoTextBox.Location = New System.Drawing.Point(907, 11)
        Me.PONoTextBox.Name = "PONoTextBox"
        Me.PONoTextBox.ReadOnly = True
        Me.PONoTextBox.Size = New System.Drawing.Size(138, 20)
        Me.PONoTextBox.TabIndex = 29
        '
        'ReDateTimePicker
        '
        Me.ReDateTimePicker.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ReDateTimePicker.CustomFormat = "dd-MMM-yyyy"
        Me.ReDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "DateRequested", True))
        Me.ReDateTimePicker.Enabled = False
        Me.ReDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.ReDateTimePicker.Location = New System.Drawing.Point(907, 37)
        Me.ReDateTimePicker.Name = "ReDateTimePicker"
        Me.ReDateTimePicker.Size = New System.Drawing.Size(138, 20)
        Me.ReDateTimePicker.TabIndex = 28
        '
        'RNoLabel
        '
        Me.RNoLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RNoLabel.AutoSize = True
        Me.RNoLabel.Location = New System.Drawing.Point(833, 14)
        Me.RNoLabel.Name = "RNoLabel"
        Me.RNoLabel.Size = New System.Drawing.Size(49, 13)
        Me.RNoLabel.TabIndex = 27
        Me.RNoLabel.Text = "Auto No:"
        '
        'DORLabel
        '
        Me.DORLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DORLabel.AutoSize = True
        Me.DORLabel.Location = New System.Drawing.Point(833, 41)
        Me.DORLabel.Name = "DORLabel"
        Me.DORLabel.Size = New System.Drawing.Size(65, 13)
        Me.DORLabel.TabIndex = 27
        Me.DORLabel.Text = "Req. Dated:"
        '
        'ProgrammanagerLabel
        '
        Me.ProgrammanagerLabel.AutoSize = True
        Me.ProgrammanagerLabel.Location = New System.Drawing.Point(8, 43)
        Me.ProgrammanagerLabel.Name = "ProgrammanagerLabel"
        Me.ProgrammanagerLabel.Size = New System.Drawing.Size(90, 13)
        Me.ProgrammanagerLabel.TabIndex = 25
        Me.ProgrammanagerLabel.Text = "Requesting Dept:"
        '
        'ProgManagerComboBox
        '
        Me.ProgManagerComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "EmployeeID", True))
        Me.ProgManagerComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.ProgManagerComboBox.FormattingEnabled = True
        Me.ProgManagerComboBox.Location = New System.Drawing.Point(459, 67)
        Me.ProgManagerComboBox.Name = "ProgManagerComboBox"
        Me.ProgManagerComboBox.Size = New System.Drawing.Size(174, 21)
        Me.ProgManagerComboBox.TabIndex = 26
        Me.ProgManagerComboBox.Text = "-Select Employee-"
        Me.ProgManagerComboBox.Visible = False
        '
        'UserIDTextBox
        '
        Me.UserIDTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.UserIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "UserID", True))
        Me.UserIDTextBox.Location = New System.Drawing.Point(1018, 11)
        Me.UserIDTextBox.Name = "UserIDTextBox"
        Me.UserIDTextBox.ReadOnly = True
        Me.UserIDTextBox.Size = New System.Drawing.Size(27, 20)
        Me.UserIDTextBox.TabIndex = 298
        '
        'DepartmentIDTextBox
        '
        Me.DepartmentIDTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DepartmentIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "DepartmentID", True))
        Me.DepartmentIDTextBox.Location = New System.Drawing.Point(1018, 11)
        Me.DepartmentIDTextBox.Name = "DepartmentIDTextBox"
        Me.DepartmentIDTextBox.ReadOnly = True
        Me.DepartmentIDTextBox.Size = New System.Drawing.Size(27, 20)
        Me.DepartmentIDTextBox.TabIndex = 299
        '
        'BudgetAllocationGridView
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.BudgetAllocationGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.BudgetAllocationGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.BudgetAllocationGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvRequestID, Me.dgvPIIDB, Me.DataGridViewTextBoxColumn1, Me.dgvBudgetDescription, Me.dgvAmount, Me.LastUpdatedDataGridViewTextBoxColumn1})
        Me.BudgetAllocationGridView.ContextMenuStrip = Me.BudgetContextMenuStrip
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.BudgetAllocationGridView.DefaultCellStyle = DataGridViewCellStyle3
        Me.BudgetAllocationGridView.Location = New System.Drawing.Point(266, 20)
        Me.BudgetAllocationGridView.Margin = New System.Windows.Forms.Padding(2)
        Me.BudgetAllocationGridView.Name = "BudgetAllocationGridView"
        Me.BudgetAllocationGridView.RowHeadersVisible = False
        Me.BudgetAllocationGridView.RowTemplate.Height = 28
        Me.BudgetAllocationGridView.Size = New System.Drawing.Size(12, 11)
        Me.BudgetAllocationGridView.TabIndex = 285
        Me.BudgetAllocationGridView.Visible = False
        '
        'dgvRequestID
        '
        Me.dgvRequestID.HeaderText = "BRequestID"
        Me.dgvRequestID.Name = "dgvRequestID"
        Me.dgvRequestID.ReadOnly = True
        Me.dgvRequestID.Visible = False
        '
        'dgvPIIDB
        '
        Me.dgvPIIDB.HeaderText = "PIIDB"
        Me.dgvPIIDB.Name = "dgvPIIDB"
        Me.dgvPIIDB.ReadOnly = True
        Me.dgvPIIDB.Visible = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.HeaderText = "SNo"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        Me.DataGridViewTextBoxColumn1.Visible = False
        Me.DataGridViewTextBoxColumn1.Width = 30
        '
        'dgvBudgetDescription
        '
        Me.dgvBudgetDescription.HeaderText = "Budget Allocation"
        Me.dgvBudgetDescription.Name = "dgvBudgetDescription"
        Me.dgvBudgetDescription.Width = 150
        '
        'dgvAmount
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0.00"
        Me.dgvAmount.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvAmount.HeaderText = "Amount (Ksh)"
        Me.dgvAmount.Name = "dgvAmount"
        Me.dgvAmount.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'LastUpdatedDataGridViewTextBoxColumn1
        '
        Me.LastUpdatedDataGridViewTextBoxColumn1.HeaderText = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn1.Name = "LastUpdatedDataGridViewTextBoxColumn1"
        Me.LastUpdatedDataGridViewTextBoxColumn1.Visible = False
        '
        'BudgetContextMenuStrip
        '
        Me.BudgetContextMenuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BudgetToolStripMenuItem})
        Me.BudgetContextMenuStrip.Name = "BSContextMenuStrip"
        Me.BudgetContextMenuStrip.Size = New System.Drawing.Size(158, 26)
        '
        'BudgetToolStripMenuItem
        '
        Me.BudgetToolStripMenuItem.Name = "BudgetToolStripMenuItem"
        Me.BudgetToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Delete
        Me.BudgetToolStripMenuItem.Size = New System.Drawing.Size(157, 22)
        Me.BudgetToolStripMenuItem.Text = "Delete Row"
        '
        'SplitContainer3
        '
        Me.SplitContainer3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer3.IsSplitterFixed = True
        Me.SplitContainer3.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer3.Name = "SplitContainer3"
        Me.SplitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer3.Panel1
        '
        Me.SplitContainer3.Panel1.Controls.Add(Me.TabControl)
        '
        'SplitContainer3.Panel2
        '
        Me.SplitContainer3.Panel2.Controls.Add(Me.TableLayoutPanel1)
        Me.SplitContainer3.Panel2.Controls.Add(Me.Label1)
        Me.SplitContainer3.Size = New System.Drawing.Size(1059, 403)
        Me.SplitContainer3.SplitterDistance = 247
        Me.SplitContainer3.TabIndex = 0
        '
        'TabControl
        '
        Me.TabControl.Controls.Add(Me.ItemsTabPage)
        Me.TabControl.Controls.Add(Me.DocTabPage)
        Me.TabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl.Location = New System.Drawing.Point(0, 0)
        Me.TabControl.Name = "TabControl"
        Me.TabControl.SelectedIndex = 0
        Me.TabControl.Size = New System.Drawing.Size(1055, 243)
        Me.TabControl.TabIndex = 0
        '
        'ItemsTabPage
        '
        Me.ItemsTabPage.Controls.Add(Me.ItemDataGridView)
        Me.ItemsTabPage.Location = New System.Drawing.Point(4, 22)
        Me.ItemsTabPage.Name = "ItemsTabPage"
        Me.ItemsTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.ItemsTabPage.Size = New System.Drawing.Size(1047, 217)
        Me.ItemsTabPage.TabIndex = 0
        Me.ItemsTabPage.Text = "Items & Services"
        Me.ItemsTabPage.UseVisualStyleBackColor = True
        '
        'ItemDataGridView
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.ItemDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ItemDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvPOStoreID, Me.dgvItemID, Me.dgvItemtype, Me.dgridPurchaseDesc, Me.dgridQuantity, Me.DialogJournalBSDataGridProjectID, Me.dgridPurchaseCost, Me.dgvTotal, Me.dgvRequiredBy, Me.dgvStockInHand, Me.dgvInTransit, Me.DialogJournalBSDataGridNodeLevel, Me.dgvActID})
        Me.ItemDataGridView.ContextMenuStrip = Me.BSContextMenuStrip
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.ItemDataGridView.DefaultCellStyle = DataGridViewCellStyle10
        Me.ItemDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ItemDataGridView.Location = New System.Drawing.Point(3, 3)
        Me.ItemDataGridView.Name = "ItemDataGridView"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.ItemDataGridView.RowHeadersVisible = False
        Me.ItemDataGridView.Size = New System.Drawing.Size(1041, 211)
        Me.ItemDataGridView.TabIndex = 5
        '
        'dgvPOStoreID
        '
        Me.dgvPOStoreID.HeaderText = "POStoreID"
        Me.dgvPOStoreID.Name = "dgvPOStoreID"
        Me.dgvPOStoreID.ReadOnly = True
        Me.dgvPOStoreID.Visible = False
        '
        'dgvItemID
        '
        Me.dgvItemID.DataSource = Me.ItemsItemsBindingSource
        Me.dgvItemID.DisplayMember = "ItemName"
        Me.dgvItemID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.dgvItemID.HeaderText = "Item/ Services"
        Me.dgvItemID.Name = "dgvItemID"
        Me.dgvItemID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvItemID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvItemID.ValueMember = "ItemID"
        Me.dgvItemID.Width = 250
        '
        'ItemsItemsBindingSource
        '
        Me.ItemsItemsBindingSource.DataMember = "Items"
        Me.ItemsItemsBindingSource.DataSource = Me.MyDataSet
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
        Me.dgridPurchaseDesc.HeaderText = "Description"
        Me.dgridPurchaseDesc.Name = "dgridPurchaseDesc"
        Me.dgridPurchaseDesc.Width = 350
        '
        'dgridQuantity
        '
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = "0.00"
        Me.dgridQuantity.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgridQuantity.HeaderText = "Qty"
        Me.dgridQuantity.Name = "dgridQuantity"
        Me.dgridQuantity.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgridQuantity.Width = 80
        '
        'DialogJournalBSDataGridProjectID
        '
        Me.DialogJournalBSDataGridProjectID.HeaderText = "PID"
        Me.DialogJournalBSDataGridProjectID.Name = "DialogJournalBSDataGridProjectID"
        Me.DialogJournalBSDataGridProjectID.ReadOnly = True
        Me.DialogJournalBSDataGridProjectID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DialogJournalBSDataGridProjectID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.DialogJournalBSDataGridProjectID.Visible = False
        Me.DialogJournalBSDataGridProjectID.Width = 25
        '
        'dgridPurchaseCost
        '
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0.00"
        Me.dgridPurchaseCost.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgridPurchaseCost.HeaderText = "Est Cost"
        Me.dgridPurchaseCost.Name = "dgridPurchaseCost"
        Me.dgridPurchaseCost.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgridPurchaseCost.Width = 110
        '
        'dgvTotal
        '
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = "0.00"
        Me.dgvTotal.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgvTotal.HeaderText = "Total"
        Me.dgvTotal.Name = "dgvTotal"
        Me.dgvTotal.ReadOnly = True
        Me.dgvTotal.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvTotal.Width = 120
        '
        'dgvRequiredBy
        '
        Me.dgvRequiredBy.HeaderText = "Required By"
        Me.dgvRequiredBy.Name = "dgvRequiredBy"
        Me.dgvRequiredBy.ReadOnly = True
        Me.dgvRequiredBy.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRequiredBy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvRequiredBy.Visible = False
        '
        'dgvStockInHand
        '
        DataGridViewCellStyle8.Format = "N2"
        DataGridViewCellStyle8.NullValue = "0"
        Me.dgvStockInHand.DefaultCellStyle = DataGridViewCellStyle8
        Me.dgvStockInHand.HeaderText = "In Hand"
        Me.dgvStockInHand.Name = "dgvStockInHand"
        Me.dgvStockInHand.ReadOnly = True
        Me.dgvStockInHand.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvStockInHand.Visible = False
        Me.dgvStockInHand.Width = 80
        '
        'dgvInTransit
        '
        DataGridViewCellStyle9.Format = "N2"
        DataGridViewCellStyle9.NullValue = "0"
        Me.dgvInTransit.DefaultCellStyle = DataGridViewCellStyle9
        Me.dgvInTransit.HeaderText = "In Transit"
        Me.dgvInTransit.Name = "dgvInTransit"
        Me.dgvInTransit.ReadOnly = True
        Me.dgvInTransit.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvInTransit.Visible = False
        Me.dgvInTransit.Width = 80
        '
        'DialogJournalBSDataGridNodeLevel
        '
        Me.DialogJournalBSDataGridNodeLevel.HeaderText = "LevelID"
        Me.DialogJournalBSDataGridNodeLevel.Name = "DialogJournalBSDataGridNodeLevel"
        Me.DialogJournalBSDataGridNodeLevel.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DialogJournalBSDataGridNodeLevel.Visible = False
        '
        'dgvActID
        '
        Me.dgvActID.HeaderText = "ACTID"
        Me.dgvActID.Name = "dgvActID"
        Me.dgvActID.ReadOnly = True
        Me.dgvActID.Visible = False
        Me.dgvActID.Width = 30
        '
        'BSContextMenuStrip
        '
        Me.BSContextMenuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DeleteRowToolStripMenuItem, Me.SearchItemToolStripMenuItem})
        Me.BSContextMenuStrip.Name = "BSContextMenuStrip"
        Me.BSContextMenuStrip.Size = New System.Drawing.Size(156, 48)
        '
        'DeleteRowToolStripMenuItem
        '
        Me.DeleteRowToolStripMenuItem.Name = "DeleteRowToolStripMenuItem"
        Me.DeleteRowToolStripMenuItem.Size = New System.Drawing.Size(155, 22)
        Me.DeleteRowToolStripMenuItem.Text = "Delete Row"
        '
        'SearchItemToolStripMenuItem
        '
        Me.SearchItemToolStripMenuItem.Name = "SearchItemToolStripMenuItem"
        Me.SearchItemToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F3
        Me.SearchItemToolStripMenuItem.Size = New System.Drawing.Size(155, 22)
        Me.SearchItemToolStripMenuItem.Text = "Search Item"
        '
        'DocTabPage
        '
        Me.DocTabPage.Controls.Add(Me.SplitContainer4)
        Me.DocTabPage.Controls.Add(Me.isPetrolCheckBox)
        Me.DocTabPage.Controls.Add(Me.isPetrolLabel)
        Me.DocTabPage.Controls.Add(Me.TripLabel)
        Me.DocTabPage.Controls.Add(Me.TripGroupBox)
        Me.DocTabPage.Controls.Add(Me.Label5)
        Me.DocTabPage.Controls.Add(Me.DateTimePicker1)
        Me.DocTabPage.Controls.Add(Me.Label2)
        Me.DocTabPage.Controls.Add(Me.DateTimePicker2)
        Me.DocTabPage.Controls.Add(Me.Label3)
        Me.DocTabPage.Location = New System.Drawing.Point(4, 22)
        Me.DocTabPage.Name = "DocTabPage"
        Me.DocTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.DocTabPage.Size = New System.Drawing.Size(1047, 217)
        Me.DocTabPage.TabIndex = 3
        Me.DocTabPage.Text = "Justification"
        Me.DocTabPage.UseVisualStyleBackColor = True
        '
        'SplitContainer4
        '
        Me.SplitContainer4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer4.Location = New System.Drawing.Point(3, 3)
        Me.SplitContainer4.Name = "SplitContainer4"
        '
        'SplitContainer4.Panel2
        '
        Me.SplitContainer4.Panel2.Controls.Add(Me.SplitContainer6)
        Me.SplitContainer4.Size = New System.Drawing.Size(1041, 211)
        Me.SplitContainer4.SplitterDistance = 25
        Me.SplitContainer4.TabIndex = 283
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
        Me.SplitContainer6.Panel1.Controls.Add(Me.PhotosGroupBox)
        Me.SplitContainer6.Size = New System.Drawing.Size(1012, 211)
        Me.SplitContainer6.SplitterDistance = 182
        Me.SplitContainer6.TabIndex = 0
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
        Me.PhotosGroupBox.Controls.Add(Me.DoctsRichTextBox)
        Me.PhotosGroupBox.Controls.Add(Me.BackPlayButton)
        Me.PhotosGroupBox.Controls.Add(Me.JustLabel)
        Me.PhotosGroupBox.Controls.Add(Me.StopButton)
        Me.PhotosGroupBox.Controls.Add(Me.MoveButton)
        Me.PhotosGroupBox.Controls.Add(Me.PlayButton)
        Me.PhotosGroupBox.Location = New System.Drawing.Point(0, 0)
        Me.PhotosGroupBox.Name = "PhotosGroupBox"
        Me.PhotosGroupBox.Size = New System.Drawing.Size(493, 182)
        Me.PhotosGroupBox.TabIndex = 272
        Me.PhotosGroupBox.TabStop = False
        Me.PhotosGroupBox.Text = "Documents"
        '
        'FileListBox
        '
        Me.FileListBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "AttachedDocuments", True))
        Me.FileListBox.FormattingEnabled = True
        Me.FileListBox.Location = New System.Drawing.Point(6, 19)
        Me.FileListBox.Name = "FileListBox"
        Me.FileListBox.Size = New System.Drawing.Size(163, 56)
        Me.FileListBox.TabIndex = 271
        '
        'FilePictureBox
        '
        Me.FilePictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FilePictureBox.Location = New System.Drawing.Point(175, 19)
        Me.FilePictureBox.Name = "FilePictureBox"
        Me.FilePictureBox.Size = New System.Drawing.Size(162, 56)
        Me.FilePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.FilePictureBox.TabIndex = 282
        Me.FilePictureBox.TabStop = False
        '
        'DelFileButton
        '
        Me.DelFileButton.Location = New System.Drawing.Point(141, 80)
        Me.DelFileButton.Name = "DelFileButton"
        Me.DelFileButton.Size = New System.Drawing.Size(28, 23)
        Me.DelFileButton.TabIndex = 276
        Me.DelFileButton.UseVisualStyleBackColor = True
        '
        'PrintFileButton
        '
        Me.PrintFileButton.Location = New System.Drawing.Point(108, 79)
        Me.PrintFileButton.Name = "PrintFileButton"
        Me.PrintFileButton.Size = New System.Drawing.Size(28, 23)
        Me.PrintFileButton.TabIndex = 275
        Me.PrintFileButton.UseVisualStyleBackColor = True
        '
        'EmailFileButton
        '
        Me.EmailFileButton.Location = New System.Drawing.Point(74, 79)
        Me.EmailFileButton.Name = "EmailFileButton"
        Me.EmailFileButton.Size = New System.Drawing.Size(28, 23)
        Me.EmailFileButton.TabIndex = 274
        Me.EmailFileButton.UseVisualStyleBackColor = True
        '
        'RenameFileButton
        '
        Me.RenameFileButton.Location = New System.Drawing.Point(40, 79)
        Me.RenameFileButton.Name = "RenameFileButton"
        Me.RenameFileButton.Size = New System.Drawing.Size(28, 23)
        Me.RenameFileButton.TabIndex = 273
        Me.RenameFileButton.UseVisualStyleBackColor = True
        '
        'AddFileButton
        '
        Me.AddFileButton.Location = New System.Drawing.Point(6, 79)
        Me.AddFileButton.Name = "AddFileButton"
        Me.AddFileButton.Size = New System.Drawing.Size(28, 23)
        Me.AddFileButton.TabIndex = 272
        Me.AddFileButton.UseVisualStyleBackColor = True
        '
        'EnlargeButton
        '
        Me.EnlargeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.EnlargeButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnlargeButton.Location = New System.Drawing.Point(312, 79)
        Me.EnlargeButton.Name = "EnlargeButton"
        Me.EnlargeButton.Size = New System.Drawing.Size(25, 23)
        Me.EnlargeButton.TabIndex = 281
        Me.EnlargeButton.UseVisualStyleBackColor = True
        '
        'DoctsRichTextBox
        '
        Me.DoctsRichTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "Memo", True))
        Me.DoctsRichTextBox.Location = New System.Drawing.Point(6, 122)
        Me.DoctsRichTextBox.Name = "DoctsRichTextBox"
        Me.DoctsRichTextBox.Size = New System.Drawing.Size(481, 60)
        Me.DoctsRichTextBox.TabIndex = 6
        Me.DoctsRichTextBox.Text = ""
        '
        'BackPlayButton
        '
        Me.BackPlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackPlayButton.Location = New System.Drawing.Point(209, 79)
        Me.BackPlayButton.Name = "BackPlayButton"
        Me.BackPlayButton.Size = New System.Drawing.Size(34, 23)
        Me.BackPlayButton.TabIndex = 278
        Me.BackPlayButton.UseVisualStyleBackColor = True
        '
        'JustLabel
        '
        Me.JustLabel.AutoSize = True
        Me.JustLabel.Location = New System.Drawing.Point(6, 105)
        Me.JustLabel.Name = "JustLabel"
        Me.JustLabel.Size = New System.Drawing.Size(62, 13)
        Me.JustLabel.TabIndex = 30
        Me.JustLabel.Text = "Justification"
        '
        'StopButton
        '
        Me.StopButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White
        Me.StopButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StopButton.Location = New System.Drawing.Point(245, 79)
        Me.StopButton.Name = "StopButton"
        Me.StopButton.Size = New System.Drawing.Size(25, 23)
        Me.StopButton.TabIndex = 279
        Me.StopButton.UseVisualStyleBackColor = True
        '
        'MoveButton
        '
        Me.MoveButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MoveButton.Location = New System.Drawing.Point(175, 79)
        Me.MoveButton.Name = "MoveButton"
        Me.MoveButton.Size = New System.Drawing.Size(25, 23)
        Me.MoveButton.TabIndex = 277
        Me.MoveButton.UseVisualStyleBackColor = True
        '
        'PlayButton
        '
        Me.PlayButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PlayButton.Location = New System.Drawing.Point(270, 79)
        Me.PlayButton.Name = "PlayButton"
        Me.PlayButton.Size = New System.Drawing.Size(34, 23)
        Me.PlayButton.TabIndex = 280
        Me.PlayButton.UseVisualStyleBackColor = True
        '
        'isPetrolCheckBox
        '
        Me.isPetrolCheckBox.Location = New System.Drawing.Point(112, 167)
        Me.isPetrolCheckBox.Name = "isPetrolCheckBox"
        Me.isPetrolCheckBox.Size = New System.Drawing.Size(20, 20)
        Me.isPetrolCheckBox.TabIndex = 282
        Me.isPetrolCheckBox.Visible = False
        '
        'isPetrolLabel
        '
        Me.isPetrolLabel.AutoSize = True
        Me.isPetrolLabel.Location = New System.Drawing.Point(22, 170)
        Me.isPetrolLabel.Name = "isPetrolLabel"
        Me.isPetrolLabel.Size = New System.Drawing.Size(47, 13)
        Me.isPetrolLabel.TabIndex = 281
        Me.isPetrolLabel.Text = "is Petrol:"
        Me.isPetrolLabel.Visible = False
        '
        'TripLabel
        '
        Me.TripLabel.AutoSize = True
        Me.TripLabel.Location = New System.Drawing.Point(7, 153)
        Me.TripLabel.Name = "TripLabel"
        Me.TripLabel.Size = New System.Drawing.Size(70, 13)
        Me.TripLabel.TabIndex = 280
        Me.TripLabel.Text = "Trip manifest:"
        Me.TripLabel.Visible = False
        '
        'TripGroupBox
        '
        Me.TripGroupBox.Controls.Add(Me.Label6)
        Me.TripGroupBox.Controls.Add(Me.ServiceDueTextBox)
        Me.TripGroupBox.Controls.Add(Me.Label26)
        Me.TripGroupBox.Controls.Add(Me.OdometerTextBox)
        Me.TripGroupBox.Controls.Add(Me.Label25)
        Me.TripGroupBox.Controls.Add(Me.Label33)
        Me.TripGroupBox.Controls.Add(Me.KmTextBox)
        Me.TripGroupBox.Controls.Add(Me.DaysTextBox)
        Me.TripGroupBox.Controls.Add(Me.ContingencyBudgetTextBox)
        Me.TripGroupBox.Controls.Add(Me.TotalBudgetTextBox)
        Me.TripGroupBox.Controls.Add(Me.Label15)
        Me.TripGroupBox.Controls.Add(Me.Label21)
        Me.TripGroupBox.Controls.Add(Me.FuelOilBudgetTextBox)
        Me.TripGroupBox.Controls.Add(Me.DSABudgetTextBox)
        Me.TripGroupBox.Controls.Add(Me.Label23)
        Me.TripGroupBox.Controls.Add(Me.Label24)
        Me.TripGroupBox.Controls.Add(Me.isPetrolComboBox)
        Me.TripGroupBox.Controls.Add(Me.Label20)
        Me.TripGroupBox.Controls.Add(Me.Label19)
        Me.TripGroupBox.Controls.Add(Me.Label11)
        Me.TripGroupBox.Controls.Add(Me.Label22)
        Me.TripGroupBox.Controls.Add(Me.Label30)
        Me.TripGroupBox.Controls.Add(Me.Label32)
        Me.TripGroupBox.Controls.Add(Me.Label13)
        Me.TripGroupBox.Controls.Add(Me.lperkmTextBox)
        Me.TripGroupBox.Controls.Add(Me.OilRateTextBox)
        Me.TripGroupBox.Controls.Add(Me.OilLitresTextBox)
        Me.TripGroupBox.Controls.Add(Me.FuelRateTextBox)
        Me.TripGroupBox.Controls.Add(Me.FuelLitresTextBox)
        Me.TripGroupBox.Location = New System.Drawing.Point(154, 153)
        Me.TripGroupBox.Name = "TripGroupBox"
        Me.TripGroupBox.Size = New System.Drawing.Size(742, 122)
        Me.TripGroupBox.TabIndex = 279
        Me.TripGroupBox.TabStop = False
        Me.TripGroupBox.Text = "Costing"
        Me.TripGroupBox.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(542, 50)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(82, 13)
        Me.Label6.TabIndex = 107
        Me.Label6.Text = "Service Due At:"
        Me.Label6.Visible = False
        '
        'ServiceDueTextBox
        '
        Me.ServiceDueTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.ServiceDueTextBox.Enabled = False
        Me.ServiceDueTextBox.Location = New System.Drawing.Point(630, 47)
        Me.ServiceDueTextBox.Name = "ServiceDueTextBox"
        Me.ServiceDueTextBox.Size = New System.Drawing.Size(72, 20)
        Me.ServiceDueTextBox.TabIndex = 106
        Me.ServiceDueTextBox.Text = "0"
        Me.ServiceDueTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.ServiceDueTextBox.Visible = False
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(542, 22)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(56, 13)
        Me.Label26.TabIndex = 105
        Me.Label26.Text = "Odometer:"
        Me.Label26.Visible = False
        '
        'OdometerTextBox
        '
        Me.OdometerTextBox.Location = New System.Drawing.Point(630, 19)
        Me.OdometerTextBox.Name = "OdometerTextBox"
        Me.OdometerTextBox.Size = New System.Drawing.Size(72, 20)
        Me.OdometerTextBox.TabIndex = 104
        Me.OdometerTextBox.Text = "0"
        Me.OdometerTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.OdometerTextBox.Visible = False
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Location = New System.Drawing.Point(491, 49)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(31, 13)
        Me.Label25.TabIndex = 103
        Me.Label25.Text = "Days"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Location = New System.Drawing.Point(491, 22)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(22, 13)
        Me.Label33.TabIndex = 102
        Me.Label33.Text = "Km"
        '
        'KmTextBox
        '
        Me.KmTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.KmTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "Km", True))
        Me.KmTextBox.Enabled = False
        Me.KmTextBox.Location = New System.Drawing.Point(431, 19)
        Me.KmTextBox.Name = "KmTextBox"
        Me.KmTextBox.Size = New System.Drawing.Size(51, 20)
        Me.KmTextBox.TabIndex = 100
        Me.KmTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DaysTextBox
        '
        Me.DaysTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.DaysTextBox.Enabled = False
        Me.DaysTextBox.Location = New System.Drawing.Point(431, 45)
        Me.DaysTextBox.Name = "DaysTextBox"
        Me.DaysTextBox.Size = New System.Drawing.Size(51, 20)
        Me.DaysTextBox.TabIndex = 101
        Me.DaysTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ContingencyBudgetTextBox
        '
        Me.ContingencyBudgetTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "ContingencyBudget", True))
        Me.ContingencyBudgetTextBox.Location = New System.Drawing.Point(338, 71)
        Me.ContingencyBudgetTextBox.Name = "ContingencyBudgetTextBox"
        Me.ContingencyBudgetTextBox.Size = New System.Drawing.Size(75, 20)
        Me.ContingencyBudgetTextBox.TabIndex = 94
        Me.ContingencyBudgetTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TotalBudgetTextBox
        '
        Me.TotalBudgetTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.TotalBudgetTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "TotalBudget", True))
        Me.TotalBudgetTextBox.Enabled = False
        Me.TotalBudgetTextBox.Location = New System.Drawing.Point(544, 75)
        Me.TotalBudgetTextBox.Name = "TotalBudgetTextBox"
        Me.TotalBudgetTextBox.Size = New System.Drawing.Size(95, 20)
        Me.TotalBudgetTextBox.TabIndex = 95
        Me.TotalBudgetTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(257, 22)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(54, 13)
        Me.Label15.TabIndex = 98
        Me.Label15.Text = "Fuel && Oil:"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(257, 52)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(32, 13)
        Me.Label21.TabIndex = 99
        Me.Label21.Text = "DSA:"
        '
        'FuelOilBudgetTextBox
        '
        Me.FuelOilBudgetTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FuelOilBudgetTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "FuelOilBudget", True))
        Me.FuelOilBudgetTextBox.Enabled = False
        Me.FuelOilBudgetTextBox.Location = New System.Drawing.Point(338, 21)
        Me.FuelOilBudgetTextBox.Name = "FuelOilBudgetTextBox"
        Me.FuelOilBudgetTextBox.Size = New System.Drawing.Size(75, 20)
        Me.FuelOilBudgetTextBox.TabIndex = 93
        Me.FuelOilBudgetTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DSABudgetTextBox
        '
        Me.DSABudgetTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "DSABudget", True))
        Me.DSABudgetTextBox.Location = New System.Drawing.Point(338, 47)
        Me.DSABudgetTextBox.Name = "DSABudgetTextBox"
        Me.DSABudgetTextBox.Size = New System.Drawing.Size(75, 20)
        Me.DSABudgetTextBox.TabIndex = 92
        Me.DSABudgetTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(257, 78)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(69, 13)
        Me.Label23.TabIndex = 97
        Me.Label23.Text = "Contingency:"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.Location = New System.Drawing.Point(438, 78)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(84, 13)
        Me.Label24.TabIndex = 96
        Me.Label24.Text = "Total Budget:"
        '
        'isPetrolComboBox
        '
        Me.isPetrolComboBox.FormattingEnabled = True
        Me.isPetrolComboBox.Items.AddRange(New Object() {"Petrol", "Diesel"})
        Me.isPetrolComboBox.Location = New System.Drawing.Point(45, 19)
        Me.isPetrolComboBox.Name = "isPetrolComboBox"
        Me.isPetrolComboBox.Size = New System.Drawing.Size(72, 21)
        Me.isPetrolComboBox.TabIndex = 85
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(17, 76)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(22, 13)
        Me.Label20.TabIndex = 88
        Me.Label20.Text = "Oil:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(89, 50)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(28, 13)
        Me.Label19.TabIndex = 86
        Me.Label19.Text = "litres"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(89, 75)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(28, 13)
        Me.Label11.TabIndex = 87
        Me.Label11.Text = "litres"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(196, 24)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(28, 13)
        Me.Label22.TabIndex = 90
        Me.Label22.Text = "l/km"
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Location = New System.Drawing.Point(196, 49)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(32, 13)
        Me.Label30.TabIndex = 91
        Me.Label30.Text = "Ksh/l"
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Location = New System.Drawing.Point(196, 75)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(32, 13)
        Me.Label32.TabIndex = 89
        Me.Label32.Text = "Ksh/l"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(9, 22)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(30, 13)
        Me.Label13.TabIndex = 84
        Me.Label13.Text = "Fuel:"
        '
        'lperkmTextBox
        '
        Me.lperkmTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "lperkm", True))
        Me.lperkmTextBox.Location = New System.Drawing.Point(123, 19)
        Me.lperkmTextBox.Name = "lperkmTextBox"
        Me.lperkmTextBox.Size = New System.Drawing.Size(67, 20)
        Me.lperkmTextBox.TabIndex = 80
        Me.lperkmTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OilRateTextBox
        '
        Me.OilRateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "OilRate", True))
        Me.OilRateTextBox.Location = New System.Drawing.Point(123, 71)
        Me.OilRateTextBox.Name = "OilRateTextBox"
        Me.OilRateTextBox.Size = New System.Drawing.Size(67, 20)
        Me.OilRateTextBox.TabIndex = 79
        Me.OilRateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OilLitresTextBox
        '
        Me.OilLitresTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "OilLitres", True))
        Me.OilLitresTextBox.Location = New System.Drawing.Point(45, 72)
        Me.OilLitresTextBox.Name = "OilLitresTextBox"
        Me.OilLitresTextBox.Size = New System.Drawing.Size(40, 20)
        Me.OilLitresTextBox.TabIndex = 81
        Me.OilLitresTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FuelRateTextBox
        '
        Me.FuelRateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "FuelRate", True))
        Me.FuelRateTextBox.Location = New System.Drawing.Point(123, 45)
        Me.FuelRateTextBox.Name = "FuelRateTextBox"
        Me.FuelRateTextBox.Size = New System.Drawing.Size(67, 20)
        Me.FuelRateTextBox.TabIndex = 83
        Me.FuelRateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FuelLitresTextBox
        '
        Me.FuelLitresTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.FuelLitresTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "FuelLitres", True))
        Me.FuelLitresTextBox.Enabled = False
        Me.FuelLitresTextBox.Location = New System.Drawing.Point(45, 46)
        Me.FuelLitresTextBox.Name = "FuelLitresTextBox"
        Me.FuelLitresTextBox.Size = New System.Drawing.Size(40, 20)
        Me.FuelLitresTextBox.TabIndex = 82
        Me.FuelLitresTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(13, 195)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(93, 13)
        Me.Label5.TabIndex = 278
        Me.Label5.Text = "Travel or Meeting:"
        Me.Label5.Visible = False
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DateTimePicker1.CustomFormat = "dd MMMM yyyy"
        Me.DateTimePicker1.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "DateRequired", True))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker1.Location = New System.Drawing.Point(609, 189)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(138, 20)
        Me.DateTimePicker1.TabIndex = 276
        Me.DateTimePicker1.Visible = False
        '
        'Label2
        '
        Me.Label2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(580, 195)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(23, 13)
        Me.Label2.TabIndex = 275
        Me.Label2.Text = "To:"
        Me.Label2.Visible = False
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DateTimePicker2.CustomFormat = "dd MMMM yyyy"
        Me.DateTimePicker2.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "DateRequested", True))
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker2.Location = New System.Drawing.Point(436, 191)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(138, 20)
        Me.DateTimePicker2.TabIndex = 274
        Me.DateTimePicker2.Visible = False
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(397, 195)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(33, 13)
        Me.Label3.TabIndex = 273
        Me.Label3.Text = "From:"
        Me.Label3.Visible = False
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 5
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.HOULabel, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.OperationsLabel, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.OperApprovalComboBox, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.FinanceLabel, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.FinanceApprovalComboBox, 2, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.PILabel, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.HoUComboBox, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.OperationsComboBox, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.HoUApprovalComboBox, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.FinanceComboBox, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.PrinInvestigatorComboBox, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.PrinInvestApprovalComboBox, 2, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.HOURichTextBox, 4, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.OperationsRichTextBox, 4, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.FinanceRichTextBox, 4, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.PrinInvestRichTextBox, 4, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.HoUDateTimePicker, 3, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.OperationsDateTimePicker, 3, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.FinaceDateTimePicker, 3, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.PIDateTimePicker, 3, 3)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 4
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(1055, 148)
        Me.TableLayoutPanel1.TabIndex = 10
        '
        'HOULabel
        '
        Me.HOULabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.HOULabel.AutoSize = True
        Me.HOULabel.Location = New System.Drawing.Point(3, 5)
        Me.HOULabel.Name = "HOULabel"
        Me.HOULabel.Size = New System.Drawing.Size(65, 26)
        Me.HOULabel.TabIndex = 23
        Me.HOULabel.Text = "Department Leader:"
        '
        'OperationsLabel
        '
        Me.OperationsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.OperationsLabel.AutoSize = True
        Me.OperationsLabel.Location = New System.Drawing.Point(3, 49)
        Me.OperationsLabel.Name = "OperationsLabel"
        Me.OperationsLabel.Size = New System.Drawing.Size(83, 13)
        Me.OperationsLabel.TabIndex = 25
        Me.OperationsLabel.Text = "Elder In Charge:"
        '
        'OperApprovalComboBox
        '
        Me.OperApprovalComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OperApprovalComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.POItemsRequestBindingSource, "ApprovedStatusID", True))
        Me.OperApprovalComboBox.DataSource = Me.OperationsRequestStatusBindingSource
        Me.OperApprovalComboBox.DisplayMember = "Status"
        Me.OperApprovalComboBox.FormattingEnabled = True
        Me.OperApprovalComboBox.Location = New System.Drawing.Point(266, 40)
        Me.OperApprovalComboBox.Name = "OperApprovalComboBox"
        Me.OperApprovalComboBox.Size = New System.Drawing.Size(99, 21)
        Me.OperApprovalComboBox.TabIndex = 26
        Me.OperApprovalComboBox.ValueMember = "StatusID"
        '
        'OperationsRequestStatusBindingSource
        '
        Me.OperationsRequestStatusBindingSource.DataMember = "POItemsRequestStatus"
        Me.OperationsRequestStatusBindingSource.DataSource = Me.MyDataSet
        '
        'FinanceLabel
        '
        Me.FinanceLabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.FinanceLabel.AutoSize = True
        Me.FinanceLabel.Location = New System.Drawing.Point(3, 86)
        Me.FinanceLabel.Name = "FinanceLabel"
        Me.FinanceLabel.Size = New System.Drawing.Size(92, 13)
        Me.FinanceLabel.TabIndex = 27
        Me.FinanceLabel.Text = "Church Treasurer:"
        '
        'FinanceApprovalComboBox
        '
        Me.FinanceApprovalComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FinanceApprovalComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.POItemsRequestBindingSource, "AuthorisedStatusID", True))
        Me.FinanceApprovalComboBox.DataSource = Me.FinanceRequestStatusBindingSource
        Me.FinanceApprovalComboBox.DisplayMember = "Status"
        Me.FinanceApprovalComboBox.FormattingEnabled = True
        Me.FinanceApprovalComboBox.Location = New System.Drawing.Point(266, 77)
        Me.FinanceApprovalComboBox.Name = "FinanceApprovalComboBox"
        Me.FinanceApprovalComboBox.Size = New System.Drawing.Size(99, 21)
        Me.FinanceApprovalComboBox.TabIndex = 28
        Me.FinanceApprovalComboBox.TabStop = False
        Me.FinanceApprovalComboBox.ValueMember = "StatusID"
        '
        'FinanceRequestStatusBindingSource
        '
        Me.FinanceRequestStatusBindingSource.DataMember = "POItemsRequestStatus"
        Me.FinanceRequestStatusBindingSource.DataSource = Me.MyDataSet
        '
        'PILabel
        '
        Me.PILabel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.PILabel.AutoSize = True
        Me.PILabel.Location = New System.Drawing.Point(3, 116)
        Me.PILabel.Name = "PILabel"
        Me.PILabel.Size = New System.Drawing.Size(77, 26)
        Me.PILabel.TabIndex = 29
        Me.PILabel.Text = "ElderInCharge (Treasury)"
        '
        'HoUComboBox
        '
        Me.HoUComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HoUComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "CheckedByID", True))
        Me.HoUComboBox.FormattingEnabled = True
        Me.HoUComboBox.Location = New System.Drawing.Point(108, 3)
        Me.HoUComboBox.Name = "HoUComboBox"
        Me.HoUComboBox.Size = New System.Drawing.Size(152, 21)
        Me.HoUComboBox.TabIndex = 24
        Me.HoUComboBox.Text = "Departmental Leader"
        '
        'OperationsComboBox
        '
        Me.OperationsComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OperationsComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "ApprovedByID", True))
        Me.OperationsComboBox.Enabled = False
        Me.OperationsComboBox.FormattingEnabled = True
        Me.OperationsComboBox.Location = New System.Drawing.Point(108, 40)
        Me.OperationsComboBox.Name = "OperationsComboBox"
        Me.OperationsComboBox.Size = New System.Drawing.Size(152, 21)
        Me.OperationsComboBox.TabIndex = 35
        Me.OperationsComboBox.Text = "Elder In Charge"
        '
        'HoUApprovalComboBox
        '
        Me.HoUApprovalComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HoUApprovalComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.POItemsRequestBindingSource, "CheckedStatusID", True))
        Me.HoUApprovalComboBox.DataSource = Me.POItemsRequestStatusBindingSource
        Me.HoUApprovalComboBox.DisplayMember = "Status"
        Me.HoUApprovalComboBox.FormattingEnabled = True
        Me.HoUApprovalComboBox.Location = New System.Drawing.Point(266, 3)
        Me.HoUApprovalComboBox.Name = "HoUApprovalComboBox"
        Me.HoUApprovalComboBox.Size = New System.Drawing.Size(99, 21)
        Me.HoUApprovalComboBox.TabIndex = 34
        Me.HoUApprovalComboBox.ValueMember = "StatusID"
        '
        'POItemsRequestStatusBindingSource
        '
        Me.POItemsRequestStatusBindingSource.DataMember = "POItemsRequestStatus"
        Me.POItemsRequestStatusBindingSource.DataSource = Me.MyDataSet
        '
        'FinanceComboBox
        '
        Me.FinanceComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FinanceComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "AuthorisedByID", True))
        Me.FinanceComboBox.Enabled = False
        Me.FinanceComboBox.FormattingEnabled = True
        Me.FinanceComboBox.Location = New System.Drawing.Point(108, 77)
        Me.FinanceComboBox.Name = "FinanceComboBox"
        Me.FinanceComboBox.Size = New System.Drawing.Size(152, 21)
        Me.FinanceComboBox.TabIndex = 30
        Me.FinanceComboBox.Text = "Church Treasurer"
        '
        'PrinInvestigatorComboBox
        '
        Me.PrinInvestigatorComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PrinInvestigatorComboBox.DataBindings.Add(New System.Windows.Forms.Binding("Tag", Me.POItemsRequestBindingSource, "ClearedByID", True))
        Me.PrinInvestigatorComboBox.FormattingEnabled = True
        Me.PrinInvestigatorComboBox.Location = New System.Drawing.Point(108, 114)
        Me.PrinInvestigatorComboBox.Name = "PrinInvestigatorComboBox"
        Me.PrinInvestigatorComboBox.Size = New System.Drawing.Size(152, 21)
        Me.PrinInvestigatorComboBox.TabIndex = 33
        Me.PrinInvestigatorComboBox.Text = "Treasury"
        '
        'PrinInvestApprovalComboBox
        '
        Me.PrinInvestApprovalComboBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PrinInvestApprovalComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.POItemsRequestBindingSource, "ClearedStatusID", True))
        Me.PrinInvestApprovalComboBox.DataSource = Me.PIRequestStatusBindingSource
        Me.PrinInvestApprovalComboBox.DisplayMember = "Status"
        Me.PrinInvestApprovalComboBox.FormattingEnabled = True
        Me.PrinInvestApprovalComboBox.Location = New System.Drawing.Point(266, 114)
        Me.PrinInvestApprovalComboBox.Name = "PrinInvestApprovalComboBox"
        Me.PrinInvestApprovalComboBox.Size = New System.Drawing.Size(99, 21)
        Me.PrinInvestApprovalComboBox.TabIndex = 36
        Me.PrinInvestApprovalComboBox.ValueMember = "StatusID"
        '
        'PIRequestStatusBindingSource
        '
        Me.PIRequestStatusBindingSource.DataMember = "POItemsRequestStatus"
        Me.PIRequestStatusBindingSource.DataSource = Me.MyDataSet
        '
        'HOURichTextBox
        '
        Me.HOURichTextBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HOURichTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "CheckedNote", True))
        Me.HOURichTextBox.Location = New System.Drawing.Point(529, 3)
        Me.HOURichTextBox.Name = "HOURichTextBox"
        Me.HOURichTextBox.Size = New System.Drawing.Size(523, 31)
        Me.HOURichTextBox.TabIndex = 5
        Me.HOURichTextBox.Text = ""
        '
        'OperationsRichTextBox
        '
        Me.OperationsRichTextBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OperationsRichTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "ApprovedNote", True))
        Me.OperationsRichTextBox.Location = New System.Drawing.Point(529, 40)
        Me.OperationsRichTextBox.Name = "OperationsRichTextBox"
        Me.OperationsRichTextBox.Size = New System.Drawing.Size(523, 31)
        Me.OperationsRichTextBox.TabIndex = 14
        Me.OperationsRichTextBox.Text = ""
        '
        'FinanceRichTextBox
        '
        Me.FinanceRichTextBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FinanceRichTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "AuthorisedNote", True))
        Me.FinanceRichTextBox.Location = New System.Drawing.Point(529, 77)
        Me.FinanceRichTextBox.Name = "FinanceRichTextBox"
        Me.FinanceRichTextBox.Size = New System.Drawing.Size(523, 31)
        Me.FinanceRichTextBox.TabIndex = 18
        Me.FinanceRichTextBox.Text = ""
        '
        'PrinInvestRichTextBox
        '
        Me.PrinInvestRichTextBox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PrinInvestRichTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.POItemsRequestBindingSource, "ClearedNote", True))
        Me.PrinInvestRichTextBox.Location = New System.Drawing.Point(529, 114)
        Me.PrinInvestRichTextBox.Name = "PrinInvestRichTextBox"
        Me.PrinInvestRichTextBox.Size = New System.Drawing.Size(523, 31)
        Me.PrinInvestRichTextBox.TabIndex = 22
        Me.PrinInvestRichTextBox.Text = ""
        '
        'HoUDateTimePicker
        '
        Me.HoUDateTimePicker.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HoUDateTimePicker.CustomFormat = "d-MMM-yyyy"
        Me.HoUDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "CheckedDate", True))
        Me.HoUDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.HoUDateTimePicker.Location = New System.Drawing.Point(371, 3)
        Me.HoUDateTimePicker.Name = "HoUDateTimePicker"
        Me.HoUDateTimePicker.Size = New System.Drawing.Size(152, 20)
        Me.HoUDateTimePicker.TabIndex = 38
        '
        'OperationsDateTimePicker
        '
        Me.OperationsDateTimePicker.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OperationsDateTimePicker.CustomFormat = "d-MMM-yyyy"
        Me.OperationsDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "ApprovedDate", True))
        Me.OperationsDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.OperationsDateTimePicker.Location = New System.Drawing.Point(371, 40)
        Me.OperationsDateTimePicker.Name = "OperationsDateTimePicker"
        Me.OperationsDateTimePicker.Size = New System.Drawing.Size(152, 20)
        Me.OperationsDateTimePicker.TabIndex = 39
        '
        'FinaceDateTimePicker
        '
        Me.FinaceDateTimePicker.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FinaceDateTimePicker.CustomFormat = "d-MMM-yyyy"
        Me.FinaceDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "AuthorisedDate", True))
        Me.FinaceDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.FinaceDateTimePicker.Location = New System.Drawing.Point(371, 77)
        Me.FinaceDateTimePicker.Name = "FinaceDateTimePicker"
        Me.FinaceDateTimePicker.Size = New System.Drawing.Size(152, 20)
        Me.FinaceDateTimePicker.TabIndex = 40
        '
        'PIDateTimePicker
        '
        Me.PIDateTimePicker.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PIDateTimePicker.CustomFormat = "d-MMM-yyyy"
        Me.PIDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.POItemsRequestBindingSource, "ClearedDate", True))
        Me.PIDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.PIDateTimePicker.Location = New System.Drawing.Point(371, 114)
        Me.PIDateTimePicker.Name = "PIDateTimePicker"
        Me.PIDateTimePicker.Size = New System.Drawing.Size(152, 20)
        Me.PIDateTimePicker.TabIndex = 41
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(519, 4)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Notes:"
        Me.Label1.Visible = False
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(22, 446)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(108, 23)
        Me.Button3.TabIndex = 31
        Me.Button3.Text = "&Reset"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'CloseBtn
        '
        Me.CloseBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseBtn.Location = New System.Drawing.Point(5, 474)
        Me.CloseBtn.Name = "CloseBtn"
        Me.CloseBtn.Size = New System.Drawing.Size(74, 23)
        Me.CloseBtn.TabIndex = 31
        Me.CloseBtn.Text = "&Close"
        Me.CloseBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(5, 8)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(74, 23)
        Me.SaveButton.TabIndex = 29
        Me.SaveButton.Text = "&Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(5, 37)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(74, 23)
        Me.CancelBtn.TabIndex = 30
        Me.CancelBtn.Text = "&Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'DepartmentBindingSource
        '
        Me.DepartmentBindingSource.DataMember = "Department"
        Me.DepartmentBindingSource.DataSource = Me.MyDataSet
        '
        'CurrencyBindingSource
        '
        Me.CurrencyBindingSource.DataMember = "Currency"
        Me.CurrencyBindingSource.DataSource = Me.MyDataSet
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
        'BasisBindingSource
        '
        Me.BasisBindingSource.DataMember = "Basis"
        Me.BasisBindingSource.DataSource = Me.MyDataSet
        '
        'FromLocationsBindingSource
        '
        Me.FromLocationsBindingSource.DataMember = "Locations"
        Me.FromLocationsBindingSource.DataSource = Me.MyDataSet
        '
        'ToLocationsBindingSource
        '
        Me.ToLocationsBindingSource.DataMember = "Locations"
        Me.ToLocationsBindingSource.DataSource = Me.MyDataSet
        '
        'VProjectsBindingSource
        '
        Me.VProjectsBindingSource.DataMember = "Projects"
        Me.VProjectsBindingSource.DataSource = Me.MyDataSet
        '
        'EventsContextMenuStrip
        '
        Me.EventsContextMenuStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EventsToolStripMenuItem})
        Me.EventsContextMenuStrip.Name = "BSContextMenuStrip"
        Me.EventsContextMenuStrip.Size = New System.Drawing.Size(158, 26)
        '
        'EventsToolStripMenuItem
        '
        Me.EventsToolStripMenuItem.Name = "EventsToolStripMenuItem"
        Me.EventsToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Delete
        Me.EventsToolStripMenuItem.Size = New System.Drawing.Size(157, 22)
        Me.EventsToolStripMenuItem.Text = "Delete Row"
        '
        'PONamesBindingSource
        '
        Me.PONamesBindingSource.DataMember = "PONames"
        Me.PONamesBindingSource.DataSource = Me.MyDataSet
        '
        'POEventsAllocationBindingSource
        '
        Me.POEventsAllocationBindingSource.DataMember = "POEventsAllocation"
        Me.POEventsAllocationBindingSource.DataSource = Me.MyDataSet
        '
        'POBudgetAllocationBindingSource
        '
        Me.POBudgetAllocationBindingSource.DataMember = "POBudgetAllocation"
        Me.POBudgetAllocationBindingSource.DataSource = Me.MyDataSet
        '
        'ItemsProjectsBindingSource
        '
        Me.ItemsProjectsBindingSource.DataMember = "Projects"
        Me.ItemsProjectsBindingSource.DataSource = Me.MyDataSet
        '
        'ServiceItemsBindingSource
        '
        Me.ServiceItemsBindingSource.DataMember = "Items"
        Me.ServiceItemsBindingSource.DataSource = Me.MyDataSet
        '
        'ServicesProjectsBindingSource
        '
        Me.ServicesProjectsBindingSource.DataMember = "Projects"
        Me.ServicesProjectsBindingSource.DataSource = Me.MyDataSet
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
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'ProjectsTableAdapter
        '
        Me.ProjectsTableAdapter.ClearBeforeFill = True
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
        'CurrencyTableAdapter
        '
        Me.CurrencyTableAdapter.ClearBeforeFill = True
        '
        'ItemTypesTableAdapter
        '
        Me.ItemTypesTableAdapter.ClearBeforeFill = True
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
        'POItemsRequestTableAdapter
        '
        Me.POItemsRequestTableAdapter.ClearBeforeFill = True
        '
        'POItemsRequestStatusTableAdapter
        '
        Me.POItemsRequestStatusTableAdapter.ClearBeforeFill = True
        '
        'PORequestTypeTableAdapter
        '
        Me.PORequestTypeTableAdapter.ClearBeforeFill = True
        '
        'DepartmentTableAdapter
        '
        Me.DepartmentTableAdapter.ClearBeforeFill = True
        '
        'BranchesTableAdapter
        '
        Me.BranchesTableAdapter.ClearBeforeFill = True
        '
        'Timer
        '
        '
        'PrintDialog1
        '
        Me.PrintDialog1.UseEXDialog = True
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'BasisTableAdapter
        '
        Me.BasisTableAdapter.ClearBeforeFill = True
        '
        'LocationsTableAdapter
        '
        Me.LocationsTableAdapter.ClearBeforeFill = True
        '
        'PONamesTableAdapter
        '
        Me.PONamesTableAdapter.ClearBeforeFill = True
        '
        'POBudgetAllocationTableAdapter
        '
        Me.POBudgetAllocationTableAdapter.ClearBeforeFill = True
        '
        'POEventsAllocationTableAdapter
        '
        Me.POEventsAllocationTableAdapter.ClearBeforeFill = True
        '
        'UsersBindingSource
        '
        Me.UsersBindingSource.DataMember = "Users"
        Me.UsersBindingSource.DataSource = Me.MyDataSet
        '
        'UsersTableAdapter
        '
        Me.UsersTableAdapter.ClearBeforeFill = True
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
        'POStoreBindingSource
        '
        Me.POStoreBindingSource.DataMember = "POStore"
        Me.POStoreBindingSource.DataSource = Me.MyDataSet
        '
        'POStoreTableAdapter
        '
        Me.POStoreTableAdapter.ClearBeforeFill = True
        '
        'RequestForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1163, 526)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "RequestForm"
        Me.Text = "Requisition Form"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.TotalAmtPanel.ResumeLayout(False)
        Me.TotalAmtPanel.PerformLayout()
        CType(Me.POItemsRequestBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PORequestTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BudgetAllocationGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BudgetContextMenuStrip.ResumeLayout(False)
        Me.SplitContainer3.Panel1.ResumeLayout(False)
        Me.SplitContainer3.Panel2.ResumeLayout(False)
        Me.SplitContainer3.Panel2.PerformLayout()
        CType(Me.SplitContainer3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer3.ResumeLayout(False)
        Me.TabControl.ResumeLayout(False)
        Me.ItemsTabPage.ResumeLayout(False)
        CType(Me.ItemDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BSContextMenuStrip.ResumeLayout(False)
        Me.DocTabPage.ResumeLayout(False)
        Me.DocTabPage.PerformLayout()
        Me.SplitContainer4.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer4.ResumeLayout(False)
        Me.SplitContainer6.Panel1.ResumeLayout(False)
        CType(Me.SplitContainer6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer6.ResumeLayout(False)
        Me.PhotosGroupBox.ResumeLayout(False)
        Me.PhotosGroupBox.PerformLayout()
        CType(Me.FilePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TripGroupBox.ResumeLayout(False)
        Me.TripGroupBox.PerformLayout()
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        CType(Me.OperationsRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FinanceRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PIRequestStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BasisBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FromLocationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ToLocationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VProjectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.EventsContextMenuStrip.ResumeLayout(False)
        CType(Me.PONamesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POEventsAllocationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POBudgetAllocationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsProjectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ServiceItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ServicesProjectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ActivityBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POStoreBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ProgressBar As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents ProgrammanagerLabel As System.Windows.Forms.Label
    Friend WithEvents ProgManagerComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SplitContainer3 As System.Windows.Forms.SplitContainer
    Friend WithEvents TabControl As System.Windows.Forms.TabControl
    Friend WithEvents ItemsTabPage As System.Windows.Forms.TabPage
    Friend WithEvents ItemDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DocTabPage As System.Windows.Forms.TabPage
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents OperationsRichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents HOURichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents FinanceRichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents PrinInvestRichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents HOULabel As System.Windows.Forms.Label
    Friend WithEvents HoUComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents OperationsLabel As System.Windows.Forms.Label
    Friend WithEvents OperApprovalComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents FinanceLabel As System.Windows.Forms.Label
    Friend WithEvents FinanceApprovalComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PILabel As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents PONoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ReDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents RNoLabel As System.Windows.Forms.Label
    Friend WithEvents DORLabel As System.Windows.Forms.Label
    Friend WithEvents OperationsComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents HoUApprovalComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PrinInvestigatorComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents PrinInvestApprovalComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RTypeLabel As System.Windows.Forms.Label
    Friend WithEvents RequestTypeComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents JustLabel As System.Windows.Forms.Label
    Friend WithEvents DoctsRichTextBox As System.Windows.Forms.RichTextBox
    Friend WithEvents MyDataSet As ChurchManagement.MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TableAdapterManager As ChurchManagement.MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ItemsItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents ServiceItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsProjectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectsTableAdapter As ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter
    Friend WithEvents ServicesProjectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents VProjectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ActivityBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ActivityTableAdapter As ChurchManagement.MainDataSetTableAdapters.ActivityTableAdapter
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents ItemTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemTypesTableAdapter As ChurchManagement.MainDataSetTableAdapters.ItemTypesTableAdapter
    Friend WithEvents StockBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents StockTableAdapter As ChurchManagement.MainDataSetTableAdapters.StockTableAdapter
    Friend WithEvents POItemsRequestBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestTableAdapter As ChurchManagement.MainDataSetTableAdapters.POItemsRequestTableAdapter
    Friend WithEvents POItemsRequestStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestStatusTableAdapter As ChurchManagement.MainDataSetTableAdapters.POItemsRequestStatusTableAdapter
    Friend WithEvents OperationsRequestStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FinanceRequestStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PIRequestStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PORequestTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PORequestTypeTableAdapter As ChurchManagement.MainDataSetTableAdapters.PORequestTypeTableAdapter
    Friend WithEvents RequiredByDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents RBDLabel As System.Windows.Forms.Label
    Friend WithEvents TotalAmtTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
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
    Friend WithEvents TotalsLabel As System.Windows.Forms.Label
    Friend WithEvents CountyLabel As System.Windows.Forms.Label
    Friend WithEvents CountyComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DeptComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentTableAdapter As ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents BranchesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BranchesTableAdapter As ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter
    Friend WithEvents Timer As System.Windows.Forms.Timer
    Friend WithEvents LoadTimer As System.Windows.Forms.Timer
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents FinanceComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents HoUDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents OperationsDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents FinaceDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents PIDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents BasisBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BasisTableAdapter As ChurchManagement.MainDataSetTableAdapters.BasisTableAdapter
    Friend WithEvents DiscountedAmtTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CloseBtn As System.Windows.Forms.Button
    Friend WithEvents FromLocationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LocationsTableAdapter As ChurchManagement.MainDataSetTableAdapters.LocationsTableAdapter
    Friend WithEvents ToLocationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TripLabel As System.Windows.Forms.Label
    Friend WithEvents TripGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents ContingencyBudgetTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TotalBudgetTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents FuelOilBudgetTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DSABudgetTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents isPetrolComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lperkmTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OilRateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents OilLitresTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FuelRateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FuelLitresTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ServiceDueTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents OdometerTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents KmTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DaysTextBox As System.Windows.Forms.TextBox
    Friend WithEvents isPetrolCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents isPetrolLabel As System.Windows.Forms.Label
    Friend WithEvents BudgetAllocationGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer4 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer6 As System.Windows.Forms.SplitContainer
    Friend WithEvents PONamesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PONamesTableAdapter As ChurchManagement.MainDataSetTableAdapters.PONamesTableAdapter
    Friend WithEvents POBudgetAllocationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POBudgetAllocationTableAdapter As ChurchManagement.MainDataSetTableAdapters.POBudgetAllocationTableAdapter
    Friend WithEvents POEventsAllocationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POEventsAllocationTableAdapter As ChurchManagement.MainDataSetTableAdapters.POEventsAllocationTableAdapter
    Friend WithEvents dgvRequestID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvPIIDB As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvBudgetDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastUpdatedDataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BudgetContextMenuStrip As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents BudgetToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EventsContextMenuStrip As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents EventsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents UserIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DepartmentIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents UsersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsersTableAdapter As ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents POStoreBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POStoreTableAdapter As ChurchManagement.MainDataSetTableAdapters.POStoreTableAdapter
    Friend WithEvents TotalAmtPanel As System.Windows.Forms.Panel
    Friend WithEvents BSContextMenuStrip As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents DeleteRowToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SearchItemToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents dgvPOStoreID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvItemID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgvItemtype As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgridPurchaseDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DialogJournalBSDataGridProjectID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridPurchaseCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTotal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend dgvRequiredBy As ChurchManagement.GridCalendarClass.CalendarColumn
    Friend WithEvents dgvStockInHand As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvInTransit As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DialogJournalBSDataGridNodeLevel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvActID As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
