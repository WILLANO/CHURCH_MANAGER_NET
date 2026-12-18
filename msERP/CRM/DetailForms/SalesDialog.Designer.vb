<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SalesDialog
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
        Dim SalesIDLabel As System.Windows.Forms.Label
        Dim SalesNoLabel As System.Windows.Forms.Label
        Dim SalesPersonIDLabel As System.Windows.Forms.Label
        Dim CustomerIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim RegionIDLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SalesDialog))
        Me.RegionsIDComboBox = New System.Windows.Forms.ComboBox()
        Me.TotalAmountTextBox = New System.Windows.Forms.TextBox()
        Me.TotalAmountLabel = New System.Windows.Forms.Label()
        Me.SalesPersonIDComboBox = New System.Windows.Forms.ComboBox()
        Me.RegionEditButton = New System.Windows.Forms.Button()
        Me.DateOfSaleDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SalesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.SalesPersonEditButton = New System.Windows.Forms.Button()
        Me.CustomerEditButton = New System.Windows.Forms.Button()
        Me.SalesNoTextBox = New System.Windows.Forms.TextBox()
        Me.CustomerIDComboBox = New System.Windows.Forms.ComboBox()
        Me.SalesDetailsDataGridView = New System.Windows.Forms.DataGridView()
        Me.SalesDetailsDataGridDetailsID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDetailsDataGridSalesID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDetailsDataGridProductID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ProductBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesDetailsDataGridQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDetailsDataGridUnitPrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDetailsDataGridTotalAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDetailsDataGridCommission = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDetailsDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.SalesIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SalesRegionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesPersonBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesPersonTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesPersonTableAdapter()
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.SalesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesTableAdapter()
        Me.SalesRegionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesRegionsTableAdapter()
        Me.SalesDetailsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesDetailsTableAdapter()
        Me.ProductTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProductTableAdapter()
        Me.SalesStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesStatusTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.MainSplitContainer = New System.Windows.Forms.SplitContainer()
        Me.DateOfSaleLabel = New System.Windows.Forms.Label()
        Me.PercentageLabel = New System.Windows.Forms.Label()
        Me.CommentsLabel = New System.Windows.Forms.Label()
        Me.CommentsTextBox = New System.Windows.Forms.TextBox()
        Me.PercentageTextBox = New System.Windows.Forms.TextBox()
        Me.SalesStatusIDComboBox = New System.Windows.Forms.ComboBox()
        Me.SalesStatusIDLabel = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CommissionTextBox = New System.Windows.Forms.TextBox()
        Me.TabControl = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.ProductCommissionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductCommissionTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProductCommissionTableAdapter()
        Me.CommissionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CommissionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CommissionsTableAdapter()
        SalesIDLabel = New System.Windows.Forms.Label()
        SalesNoLabel = New System.Windows.Forms.Label()
        SalesPersonIDLabel = New System.Windows.Forms.Label()
        CustomerIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        RegionIDLabel = New System.Windows.Forms.Label()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesDetailsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.MainSplitContainer.Panel1.SuspendLayout()
        Me.MainSplitContainer.Panel2.SuspendLayout()
        Me.MainSplitContainer.SuspendLayout()
        Me.TabControl.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.ProductCommissionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CommissionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SalesIDLabel
        '
        SalesIDLabel.AutoSize = True
        SalesIDLabel.Location = New System.Drawing.Point(30, 49)
        SalesIDLabel.Name = "SalesIDLabel"
        SalesIDLabel.Size = New System.Drawing.Size(50, 13)
        SalesIDLabel.TabIndex = 0
        SalesIDLabel.Text = "Sales ID:"
        SalesIDLabel.Visible = False
        '
        'SalesNoLabel
        '
        SalesNoLabel.AutoSize = True
        SalesNoLabel.Location = New System.Drawing.Point(14, 15)
        SalesNoLabel.Name = "SalesNoLabel"
        SalesNoLabel.Size = New System.Drawing.Size(53, 13)
        SalesNoLabel.TabIndex = 2
        SalesNoLabel.Text = "Sales No:"
        '
        'SalesPersonIDLabel
        '
        SalesPersonIDLabel.AutoSize = True
        SalesPersonIDLabel.Location = New System.Drawing.Point(14, 42)
        SalesPersonIDLabel.Name = "SalesPersonIDLabel"
        SalesPersonIDLabel.Size = New System.Drawing.Size(72, 13)
        SalesPersonIDLabel.TabIndex = 4
        SalesPersonIDLabel.Text = "Sales Person:"
        '
        'CustomerIDLabel
        '
        CustomerIDLabel.AutoSize = True
        CustomerIDLabel.Location = New System.Drawing.Point(14, 68)
        CustomerIDLabel.Name = "CustomerIDLabel"
        CustomerIDLabel.Size = New System.Drawing.Size(54, 13)
        CustomerIDLabel.TabIndex = 6
        CustomerIDLabel.Text = "Customer:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(18, 108)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 12
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'RegionIDLabel
        '
        RegionIDLabel.AutoSize = True
        RegionIDLabel.Location = New System.Drawing.Point(14, 95)
        RegionIDLabel.Name = "RegionIDLabel"
        RegionIDLabel.Size = New System.Drawing.Size(44, 13)
        RegionIDLabel.TabIndex = 42
        RegionIDLabel.Text = "Region:"
        '
        'RegionsIDComboBox
        '
        Me.RegionsIDComboBox.FormattingEnabled = True
        Me.RegionsIDComboBox.Location = New System.Drawing.Point(115, 92)
        Me.RegionsIDComboBox.Name = "RegionsIDComboBox"
        Me.RegionsIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.RegionsIDComboBox.TabIndex = 3
        '
        'TotalAmountTextBox
        '
        Me.TotalAmountTextBox.Location = New System.Drawing.Point(115, 157)
        Me.TotalAmountTextBox.Name = "TotalAmountTextBox"
        Me.TotalAmountTextBox.Size = New System.Drawing.Size(233, 20)
        Me.TotalAmountTextBox.TabIndex = 5
        '
        'TotalAmountLabel
        '
        Me.TotalAmountLabel.AutoSize = True
        Me.TotalAmountLabel.Location = New System.Drawing.Point(14, 157)
        Me.TotalAmountLabel.Name = "TotalAmountLabel"
        Me.TotalAmountLabel.Size = New System.Drawing.Size(73, 13)
        Me.TotalAmountLabel.TabIndex = 47
        Me.TotalAmountLabel.Text = "Total Amount:"
        '
        'SalesPersonIDComboBox
        '
        Me.SalesPersonIDComboBox.FormattingEnabled = True
        Me.SalesPersonIDComboBox.Location = New System.Drawing.Point(115, 37)
        Me.SalesPersonIDComboBox.Name = "SalesPersonIDComboBox"
        Me.SalesPersonIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.SalesPersonIDComboBox.TabIndex = 1
        '
        'RegionEditButton
        '
        Me.RegionEditButton.Location = New System.Drawing.Point(321, 91)
        Me.RegionEditButton.Name = "RegionEditButton"
        Me.RegionEditButton.Size = New System.Drawing.Size(27, 21)
        Me.RegionEditButton.TabIndex = 44
        Me.RegionEditButton.Text = "..."
        Me.RegionEditButton.UseVisualStyleBackColor = True
        '
        'DateOfSaleDateTimePicker
        '
        Me.DateOfSaleDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SalesBindingSource, "DateOfSale", True))
        Me.DateOfSaleDateTimePicker.Location = New System.Drawing.Point(115, 123)
        Me.DateOfSaleDateTimePicker.Name = "DateOfSaleDateTimePicker"
        Me.DateOfSaleDateTimePicker.Size = New System.Drawing.Size(233, 20)
        Me.DateOfSaleDateTimePicker.TabIndex = 4
        '
        'SalesBindingSource
        '
        Me.SalesBindingSource.DataMember = "Sales"
        Me.SalesBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SalesPersonEditButton
        '
        Me.SalesPersonEditButton.Location = New System.Drawing.Point(321, 38)
        Me.SalesPersonEditButton.Name = "SalesPersonEditButton"
        Me.SalesPersonEditButton.Size = New System.Drawing.Size(27, 21)
        Me.SalesPersonEditButton.TabIndex = 42
        Me.SalesPersonEditButton.Text = "..."
        Me.SalesPersonEditButton.UseVisualStyleBackColor = True
        '
        'CustomerEditButton
        '
        Me.CustomerEditButton.Location = New System.Drawing.Point(321, 65)
        Me.CustomerEditButton.Name = "CustomerEditButton"
        Me.CustomerEditButton.Size = New System.Drawing.Size(27, 21)
        Me.CustomerEditButton.TabIndex = 41
        Me.CustomerEditButton.Text = "..."
        Me.CustomerEditButton.UseVisualStyleBackColor = True
        '
        'SalesNoTextBox
        '
        Me.SalesNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesBindingSource, "SalesNo", True))
        Me.SalesNoTextBox.Location = New System.Drawing.Point(115, 12)
        Me.SalesNoTextBox.Name = "SalesNoTextBox"
        Me.SalesNoTextBox.Size = New System.Drawing.Size(233, 20)
        Me.SalesNoTextBox.TabIndex = 0
        '
        'CustomerIDComboBox
        '
        Me.CustomerIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.SalesBindingSource, "CustomerID", True))
        Me.CustomerIDComboBox.FormattingEnabled = True
        Me.CustomerIDComboBox.Location = New System.Drawing.Point(115, 64)
        Me.CustomerIDComboBox.Name = "CustomerIDComboBox"
        Me.CustomerIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.CustomerIDComboBox.TabIndex = 2
        '
        'SalesDetailsDataGridView
        '
        Me.SalesDetailsDataGridView.AutoGenerateColumns = False
        Me.SalesDetailsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SalesDetailsDataGridDetailsID, Me.SalesDetailsDataGridSalesID, Me.SalesDetailsDataGridProductID, Me.SalesDetailsDataGridQuantity, Me.SalesDetailsDataGridUnitPrice, Me.SalesDetailsDataGridTotalAmount, Me.SalesDetailsDataGridCommission, Me.SalesDetailsDataGridLastUpdated})
        Me.SalesDetailsDataGridView.DataSource = Me.SalesDetailsBindingSource
        Me.SalesDetailsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SalesDetailsDataGridView.Location = New System.Drawing.Point(3, 3)
        Me.SalesDetailsDataGridView.Name = "SalesDetailsDataGridView"
        Me.SalesDetailsDataGridView.RowHeadersVisible = False
        Me.SalesDetailsDataGridView.Size = New System.Drawing.Size(699, 232)
        Me.SalesDetailsDataGridView.TabIndex = 0
        '
        'SalesDetailsDataGridDetailsID
        '
        Me.SalesDetailsDataGridDetailsID.DataPropertyName = "DetailsID"
        Me.SalesDetailsDataGridDetailsID.HeaderText = "DetailsID"
        Me.SalesDetailsDataGridDetailsID.Name = "SalesDetailsDataGridDetailsID"
        Me.SalesDetailsDataGridDetailsID.Visible = False
        '
        'SalesDetailsDataGridSalesID
        '
        Me.SalesDetailsDataGridSalesID.DataPropertyName = "SalesID"
        Me.SalesDetailsDataGridSalesID.HeaderText = "SalesID"
        Me.SalesDetailsDataGridSalesID.Name = "SalesDetailsDataGridSalesID"
        Me.SalesDetailsDataGridSalesID.Visible = False
        '
        'SalesDetailsDataGridProductID
        '
        Me.SalesDetailsDataGridProductID.DataPropertyName = "ProductID"
        Me.SalesDetailsDataGridProductID.DataSource = Me.ProductBindingSource
        Me.SalesDetailsDataGridProductID.DisplayMember = "ProductName"
        Me.SalesDetailsDataGridProductID.HeaderText = "Product"
        Me.SalesDetailsDataGridProductID.Name = "SalesDetailsDataGridProductID"
        Me.SalesDetailsDataGridProductID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SalesDetailsDataGridProductID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SalesDetailsDataGridProductID.ValueMember = "ProductID"
        '
        'ProductBindingSource
        '
        Me.ProductBindingSource.DataMember = "Product"
        Me.ProductBindingSource.DataSource = Me.MyDataset
        '
        'SalesDetailsDataGridQuantity
        '
        Me.SalesDetailsDataGridQuantity.DataPropertyName = "Quantity"
        Me.SalesDetailsDataGridQuantity.HeaderText = "Quantity"
        Me.SalesDetailsDataGridQuantity.Name = "SalesDetailsDataGridQuantity"
        '
        'SalesDetailsDataGridUnitPrice
        '
        Me.SalesDetailsDataGridUnitPrice.DataPropertyName = "UnitPrice"
        Me.SalesDetailsDataGridUnitPrice.HeaderText = "UnitPrice"
        Me.SalesDetailsDataGridUnitPrice.Name = "SalesDetailsDataGridUnitPrice"
        '
        'SalesDetailsDataGridTotalAmount
        '
        Me.SalesDetailsDataGridTotalAmount.DataPropertyName = "TotalAmount"
        Me.SalesDetailsDataGridTotalAmount.HeaderText = "TotalAmount"
        Me.SalesDetailsDataGridTotalAmount.Name = "SalesDetailsDataGridTotalAmount"
        '
        'SalesDetailsDataGridCommission
        '
        Me.SalesDetailsDataGridCommission.DataPropertyName = "Commission"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N2"
        DataGridViewCellStyle1.NullValue = "0.00"
        Me.SalesDetailsDataGridCommission.DefaultCellStyle = DataGridViewCellStyle1
        Me.SalesDetailsDataGridCommission.HeaderText = "Commission"
        Me.SalesDetailsDataGridCommission.Name = "SalesDetailsDataGridCommission"
        '
        'SalesDetailsDataGridLastUpdated
        '
        Me.SalesDetailsDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.SalesDetailsDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.SalesDetailsDataGridLastUpdated.Name = "SalesDetailsDataGridLastUpdated"
        Me.SalesDetailsDataGridLastUpdated.Visible = False
        '
        'SalesDetailsBindingSource
        '
        Me.SalesDetailsBindingSource.DataMember = "SalesDetails"
        Me.SalesDetailsBindingSource.DataSource = Me.MyDataset
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(13, 12)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(91, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(27, 174)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 42
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'SalesIDTextBox
        '
        Me.SalesIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesBindingSource, "SalesID", True))
        Me.SalesIDTextBox.Location = New System.Drawing.Point(33, 78)
        Me.SalesIDTextBox.Name = "SalesIDTextBox"
        Me.SalesIDTextBox.Size = New System.Drawing.Size(67, 20)
        Me.SalesIDTextBox.TabIndex = 1
        Me.SalesIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.SalesBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(21, 139)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(63, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 13
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(13, 3)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(91, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SalesRegionsBindingSource
        '
        Me.SalesRegionsBindingSource.DataMember = "SalesRegions"
        Me.SalesRegionsBindingSource.DataSource = Me.MyDataset
        '
        'SalesPersonBindingSource
        '
        Me.SalesPersonBindingSource.DataMember = "SalesPerson"
        Me.SalesPersonBindingSource.DataSource = Me.MyDataset
        '
        'CustomerBindingSource
        '
        Me.CustomerBindingSource.DataMember = "Customer"
        Me.CustomerBindingSource.DataSource = Me.MyDataset
        '
        'SalesPersonTableAdapter
        '
        Me.SalesPersonTableAdapter.ClearBeforeFill = True
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'SalesTableAdapter
        '
        Me.SalesTableAdapter.ClearBeforeFill = True
        '
        'SalesRegionsTableAdapter
        '
        Me.SalesRegionsTableAdapter.ClearBeforeFill = True
        '
        'SalesDetailsTableAdapter
        '
        Me.SalesDetailsTableAdapter.ClearBeforeFill = True
        '
        'ProductTableAdapter
        '
        Me.ProductTableAdapter.ClearBeforeFill = True
        '
        'SalesStatusBindingSource
        '
        Me.SalesStatusBindingSource.DataMember = "SalesStatus"
        Me.SalesStatusBindingSource.DataSource = Me.MyDataset
        '
        'SalesStatusTableAdapter
        '
        Me.SalesStatusTableAdapter.ClearBeforeFill = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.MainSplitContainer)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 719
        Me.SplitContainer1.TabIndex = 52
        '
        'MainSplitContainer
        '
        Me.MainSplitContainer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.MainSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainSplitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.MainSplitContainer.IsSplitterFixed = True
        Me.MainSplitContainer.Location = New System.Drawing.Point(0, 0)
        Me.MainSplitContainer.Name = "MainSplitContainer"
        Me.MainSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'MainSplitContainer.Panel1
        '
        Me.MainSplitContainer.Panel1.AutoScroll = True
        Me.MainSplitContainer.Panel1.Controls.Add(Me.DateOfSaleLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.PercentageLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.CommentsLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.CommentsTextBox)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.PercentageTextBox)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.SalesStatusIDComboBox)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.SalesStatusIDLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.Label1)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.CommissionTextBox)
        Me.MainSplitContainer.Panel1.Controls.Add(SalesNoLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.TotalAmountLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(SalesPersonIDLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.SalesNoTextBox)
        Me.MainSplitContainer.Panel1.Controls.Add(RegionIDLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.RegionEditButton)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.RegionsIDComboBox)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.TotalAmountTextBox)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.CustomerEditButton)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.SalesPersonIDComboBox)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.SalesPersonEditButton)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.CustomerIDComboBox)
        Me.MainSplitContainer.Panel1.Controls.Add(CustomerIDLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.DateOfSaleDateTimePicker)
        '
        'MainSplitContainer.Panel2
        '
        Me.MainSplitContainer.Panel2.Controls.Add(Me.TabControl)
        Me.MainSplitContainer.Size = New System.Drawing.Size(717, 585)
        Me.MainSplitContainer.SplitterDistance = 313
        Me.MainSplitContainer.TabIndex = 50
        '
        'DateOfSaleLabel
        '
        Me.DateOfSaleLabel.AutoSize = True
        Me.DateOfSaleLabel.Location = New System.Drawing.Point(17, 123)
        Me.DateOfSaleLabel.Name = "DateOfSaleLabel"
        Me.DateOfSaleLabel.Size = New System.Drawing.Size(71, 13)
        Me.DateOfSaleLabel.TabIndex = 59
        Me.DateOfSaleLabel.Text = "Date Of Sale:"
        '
        'PercentageLabel
        '
        Me.PercentageLabel.AutoSize = True
        Me.PercentageLabel.Location = New System.Drawing.Point(14, 214)
        Me.PercentageLabel.Name = "PercentageLabel"
        Me.PercentageLabel.Size = New System.Drawing.Size(65, 13)
        Me.PercentageLabel.TabIndex = 58
        Me.PercentageLabel.Text = "Percentage:"
        '
        'CommentsLabel
        '
        Me.CommentsLabel.AutoSize = True
        Me.CommentsLabel.Location = New System.Drawing.Point(14, 242)
        Me.CommentsLabel.Name = "CommentsLabel"
        Me.CommentsLabel.Size = New System.Drawing.Size(59, 13)
        Me.CommentsLabel.TabIndex = 57
        Me.CommentsLabel.Text = "Comments:"
        '
        'CommentsTextBox
        '
        Me.CommentsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesBindingSource, "Comments", True))
        Me.CommentsTextBox.Location = New System.Drawing.Point(115, 242)
        Me.CommentsTextBox.Name = "CommentsTextBox"
        Me.CommentsTextBox.Size = New System.Drawing.Size(233, 20)
        Me.CommentsTextBox.TabIndex = 8
        '
        'PercentageTextBox
        '
        Me.PercentageTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.SalesBindingSource, "Percentage", True))
        Me.PercentageTextBox.Location = New System.Drawing.Point(115, 211)
        Me.PercentageTextBox.Name = "PercentageTextBox"
        Me.PercentageTextBox.Size = New System.Drawing.Size(233, 20)
        Me.PercentageTextBox.TabIndex = 7
        '
        'SalesStatusIDComboBox
        '
        Me.SalesStatusIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.SalesBindingSource, "SalesStatusID", True))
        Me.SalesStatusIDComboBox.DataSource = Me.SalesStatusBindingSource
        Me.SalesStatusIDComboBox.DisplayMember = "Status"
        Me.SalesStatusIDComboBox.FormattingEnabled = True
        Me.SalesStatusIDComboBox.Location = New System.Drawing.Point(115, 268)
        Me.SalesStatusIDComboBox.Name = "SalesStatusIDComboBox"
        Me.SalesStatusIDComboBox.Size = New System.Drawing.Size(233, 21)
        Me.SalesStatusIDComboBox.TabIndex = 9
        Me.SalesStatusIDComboBox.ValueMember = "SalesStatusID"
        '
        'SalesStatusIDLabel
        '
        Me.SalesStatusIDLabel.AutoSize = True
        Me.SalesStatusIDLabel.Location = New System.Drawing.Point(14, 271)
        Me.SalesStatusIDLabel.Name = "SalesStatusIDLabel"
        Me.SalesStatusIDLabel.Size = New System.Drawing.Size(72, 13)
        Me.SalesStatusIDLabel.TabIndex = 53
        Me.SalesStatusIDLabel.Text = "Sales Status :"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(14, 184)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 13)
        Me.Label1.TabIndex = 51
        Me.Label1.Text = "Total Commission:"
        '
        'CommissionTextBox
        '
        Me.CommissionTextBox.Location = New System.Drawing.Point(115, 184)
        Me.CommissionTextBox.Name = "CommissionTextBox"
        Me.CommissionTextBox.Size = New System.Drawing.Size(233, 20)
        Me.CommissionTextBox.TabIndex = 6
        '
        'TabControl
        '
        Me.TabControl.Controls.Add(Me.TabPage1)
        Me.TabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl.Location = New System.Drawing.Point(0, 0)
        Me.TabControl.Name = "TabControl"
        Me.TabControl.SelectedIndex = 0
        Me.TabControl.Size = New System.Drawing.Size(713, 264)
        Me.TabControl.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.SalesDetailsDataGridView)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(705, 238)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Sales Details"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SalesIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(SalesIDLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(108, 585)
        Me.SplitContainer2.SplitterDistance = 537
        Me.SplitContainer2.TabIndex = 0
        '
        'ProductCommissionBindingSource
        '
        Me.ProductCommissionBindingSource.DataMember = "ProductCommission"
        Me.ProductCommissionBindingSource.DataSource = Me.MyDataset
        '
        'ProductCommissionTableAdapter
        '
        Me.ProductCommissionTableAdapter.ClearBeforeFill = True
        '
        'CommissionsBindingSource
        '
        Me.CommissionsBindingSource.DataMember = "Commissions"
        Me.CommissionsBindingSource.DataSource = Me.MyDataset
        '
        'CommissionsTableAdapter
        '
        Me.CommissionsTableAdapter.ClearBeforeFill = True
        '
        'SalesDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SalesDialog"
        Me.Text = "Sales"
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesDetailsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.MainSplitContainer.Panel1.ResumeLayout(False)
        Me.MainSplitContainer.Panel1.PerformLayout()
        Me.MainSplitContainer.Panel2.ResumeLayout(False)
        Me.MainSplitContainer.ResumeLayout(False)
        Me.TabControl.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.ProductCommissionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CommissionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents SalesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SalesNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateOfSaleDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CustomerIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SalesPersonBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesPersonEditButton As System.Windows.Forms.Button
    Friend WithEvents CustomerEditButton As System.Windows.Forms.Button
    Friend WithEvents SalesPersonTableAdapter As MainDatasetTableAdapters.SalesPersonTableAdapter
    Friend WithEvents CustomerTableAdapter As MainDatasetTableAdapters.CustomerTableAdapter
    Friend WithEvents SalesTableAdapter As MainDataSetTableAdapters.SalesTableAdapter
    Friend WithEvents SalesRegionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesRegionsTableAdapter As MainDatasetTableAdapters.SalesRegionsTableAdapter
    Friend WithEvents RegionEditButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SalesDetailsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesDetailsTableAdapter As MainDataSetTableAdapters.SalesDetailsTableAdapter
    Friend WithEvents ProductBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductTableAdapter As MainDatasetTableAdapters.ProductTableAdapter
    Friend WithEvents SalesDetailsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SalesStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesStatusTableAdapter As MainDatasetTableAdapters.SalesStatusTableAdapter
    Friend WithEvents SalesPersonIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents TotalAmountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TotalAmountLabel As System.Windows.Forms.Label
    Friend WithEvents RegionsIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents MainSplitContainer As System.Windows.Forms.SplitContainer
    Friend WithEvents TabControl As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CommissionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SalesDetailsDataGridDetailsID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDetailsDataGridSalesID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDetailsDataGridProductID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents SalesDetailsDataGridQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDetailsDataGridUnitPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDetailsDataGridTotalAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDetailsDataGridCommission As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDetailsDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductCommissionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductCommissionTableAdapter As MainDatasetTableAdapters.ProductCommissionTableAdapter
    Friend WithEvents CommissionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CommissionsTableAdapter As MainDatasetTableAdapters.CommissionsTableAdapter
    Friend WithEvents CommentsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PercentageTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SalesStatusIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SalesStatusIDLabel As System.Windows.Forms.Label
    Friend WithEvents PercentageLabel As System.Windows.Forms.Label
    Friend WithEvents CommentsLabel As System.Windows.Forms.Label
    Friend WithEvents DateOfSaleLabel As System.Windows.Forms.Label
End Class
