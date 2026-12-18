<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StoresItemsPORequestList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(StoresItemsPORequestList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.ItemsDataGridView = New System.Windows.Forms.DataGridView()
        Me.ItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MainDataSet = New ChurchManagement.MainDataSet()
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.POItemsRequestBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MemoGroupBox = New System.Windows.Forms.GroupBox()
        Me.MemoTextBox = New System.Windows.Forms.TextBox()
        Me.MemoLabel = New System.Windows.Forms.Label()
        Me.SupplierGroupBox = New System.Windows.Forms.GroupBox()
        Me.DeliveredCheckBox = New System.Windows.Forms.CheckBox()
        Me.SupplierIDComboBox = New System.Windows.Forms.ComboBox()
        Me.YearLabel = New System.Windows.Forms.Label()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.OKButton = New System.Windows.Forms.Button()
        Me.POItemsRequestTableAdapter = New ChurchManagement.MainDataSetTableAdapters.POItemsRequestTableAdapter()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.dgridPORequestID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridDateRequested = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridItemID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.dgridPurchaseDesc = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgirdQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridPurchaseCost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridTaxID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.dgridTaxAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridApproved = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgridRejected = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgridIssued = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgridPOCreated = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgridReceived = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgridUserID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridMemo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.ItemsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MainDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.POItemsRequestBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MemoGroupBox.SuspendLayout()
        Me.SupplierGroupBox.SuspendLayout()
        Me.SuspendLayout()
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.SplitContainer2)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.CloseButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.OKButton)
        Me.SplitContainer1.Size = New System.Drawing.Size(910, 494)
        Me.SplitContainer1.SplitterDistance = 453
        Me.SplitContainer1.TabIndex = 1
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.ItemsDataGridView)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.MemoGroupBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SupplierGroupBox)
        Me.SplitContainer2.Size = New System.Drawing.Size(910, 453)
        Me.SplitContainer2.SplitterDistance = 347
        Me.SplitContainer2.TabIndex = 1
        '
        'ItemsDataGridView
        '
        Me.ItemsDataGridView.AllowUserToAddRows = False
        Me.ItemsDataGridView.AllowUserToDeleteRows = False
        Me.ItemsDataGridView.AutoGenerateColumns = False
        Me.ItemsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ItemsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgridPORequestID, Me.dgridDateRequested, Me.dgridItemID, Me.dgridPurchaseDesc, Me.dgirdQuantity, Me.dgridPurchaseCost, Me.dgridAmount, Me.dgridTaxID, Me.dgridTaxAmount, Me.dgridApproved, Me.dgridRejected, Me.dgridIssued, Me.dgridPOCreated, Me.dgridReceived, Me.dgridUserID, Me.dgridMemo})
        Me.ItemsDataGridView.DataSource = Me.POItemsRequestBindingSource
        Me.ItemsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ItemsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.ItemsDataGridView.Name = "ItemsDataGridView"
        Me.ItemsDataGridView.RowHeadersVisible = False
        Me.ItemsDataGridView.Size = New System.Drawing.Size(910, 347)
        Me.ItemsDataGridView.TabIndex = 0
        '
        'ItemsBindingSource
        '
        Me.ItemsBindingSource.DataMember = "Items"
        Me.ItemsBindingSource.DataSource = Me.MainDataSet
        '
        'MainDataSet
        '
        Me.MainDataSet.DataSetName = "MainDataSet"
        Me.MainDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MainDataSet
        '
        'POItemsRequestBindingSource
        '
        Me.POItemsRequestBindingSource.DataMember = "POItemsRequest"
        Me.POItemsRequestBindingSource.DataSource = Me.MainDataSet
        '
        'MemoGroupBox
        '
        Me.MemoGroupBox.Controls.Add(Me.MemoTextBox)
        Me.MemoGroupBox.Controls.Add(Me.MemoLabel)
        Me.MemoGroupBox.Location = New System.Drawing.Point(3, 5)
        Me.MemoGroupBox.Name = "MemoGroupBox"
        Me.MemoGroupBox.Size = New System.Drawing.Size(342, 91)
        Me.MemoGroupBox.TabIndex = 33
        Me.MemoGroupBox.TabStop = False
        '
        'MemoTextBox
        '
        Me.MemoTextBox.Location = New System.Drawing.Point(54, 16)
        Me.MemoTextBox.Multiline = True
        Me.MemoTextBox.Name = "MemoTextBox"
        Me.MemoTextBox.Size = New System.Drawing.Size(282, 69)
        Me.MemoTextBox.TabIndex = 1
        '
        'MemoLabel
        '
        Me.MemoLabel.AutoSize = True
        Me.MemoLabel.Location = New System.Drawing.Point(9, 19)
        Me.MemoLabel.Name = "MemoLabel"
        Me.MemoLabel.Size = New System.Drawing.Size(39, 13)
        Me.MemoLabel.TabIndex = 0
        Me.MemoLabel.Text = "Memo:"
        '
        'SupplierGroupBox
        '
        Me.SupplierGroupBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SupplierGroupBox.Controls.Add(Me.DeliveredCheckBox)
        Me.SupplierGroupBox.Controls.Add(Me.SupplierIDComboBox)
        Me.SupplierGroupBox.Controls.Add(Me.YearLabel)
        Me.SupplierGroupBox.Location = New System.Drawing.Point(565, 5)
        Me.SupplierGroupBox.Name = "SupplierGroupBox"
        Me.SupplierGroupBox.Size = New System.Drawing.Size(342, 91)
        Me.SupplierGroupBox.TabIndex = 32
        Me.SupplierGroupBox.TabStop = False
        '
        'DeliveredCheckBox
        '
        Me.DeliveredCheckBox.AutoSize = True
        Me.DeliveredCheckBox.Location = New System.Drawing.Point(69, 43)
        Me.DeliveredCheckBox.Name = "DeliveredCheckBox"
        Me.DeliveredCheckBox.Size = New System.Drawing.Size(71, 17)
        Me.DeliveredCheckBox.TabIndex = 32
        Me.DeliveredCheckBox.Text = "Delivered"
        Me.DeliveredCheckBox.UseVisualStyleBackColor = True
        '
        'SupplierIDComboBox
        '
        Me.SupplierIDComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.SupplierIDComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.SupplierIDComboBox.FormattingEnabled = True
        Me.SupplierIDComboBox.Location = New System.Drawing.Point(69, 16)
        Me.SupplierIDComboBox.Name = "SupplierIDComboBox"
        Me.SupplierIDComboBox.Size = New System.Drawing.Size(257, 21)
        Me.SupplierIDComboBox.TabIndex = 30
        '
        'YearLabel
        '
        Me.YearLabel.AutoSize = True
        Me.YearLabel.Location = New System.Drawing.Point(12, 19)
        Me.YearLabel.Name = "YearLabel"
        Me.YearLabel.Size = New System.Drawing.Size(51, 13)
        Me.YearLabel.TabIndex = 31
        Me.YearLabel.Text = "Supplier :"
        '
        'CloseButton
        '
        Me.CloseButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseButton.Location = New System.Drawing.Point(823, 8)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 23)
        Me.CloseButton.TabIndex = 1
        Me.CloseButton.Text = "&Cancel"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'OKButton
        '
        Me.OKButton.Location = New System.Drawing.Point(12, 8)
        Me.OKButton.Name = "OKButton"
        Me.OKButton.Size = New System.Drawing.Size(75, 23)
        Me.OKButton.TabIndex = 0
        Me.OKButton.Text = "&OK"
        Me.OKButton.UseVisualStyleBackColor = True
        '
        'POItemsRequestTableAdapter
        '
        Me.POItemsRequestTableAdapter.ClearBeforeFill = True
        '
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'dgridPORequestID
        '
        Me.dgridPORequestID.DataPropertyName = "PORequestID"
        Me.dgridPORequestID.HeaderText = "PORequestID"
        Me.dgridPORequestID.Name = "dgridPORequestID"
        Me.dgridPORequestID.ReadOnly = True
        Me.dgridPORequestID.Visible = False
        '
        'dgridDateRequested
        '
        Me.dgridDateRequested.DataPropertyName = "DateRequested"
        DataGridViewCellStyle1.Format = "d"
        Me.dgridDateRequested.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgridDateRequested.HeaderText = "Date"
        Me.dgridDateRequested.Name = "dgridDateRequested"
        Me.dgridDateRequested.ReadOnly = True
        Me.dgridDateRequested.Width = 75
        '
        'dgridItemID
        '
        Me.dgridItemID.DataPropertyName = "ItemID"
        Me.dgridItemID.DataSource = Me.ItemsBindingSource
        Me.dgridItemID.DisplayMember = "ItemName"
        Me.dgridItemID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.dgridItemID.HeaderText = "Item Name"
        Me.dgridItemID.Name = "dgridItemID"
        Me.dgridItemID.ReadOnly = True
        Me.dgridItemID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgridItemID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgridItemID.ValueMember = "ItemID"
        '
        'dgridPurchaseDesc
        '
        Me.dgridPurchaseDesc.DataPropertyName = "Description"
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.dgridPurchaseDesc.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgridPurchaseDesc.HeaderText = "Description"
        Me.dgridPurchaseDesc.Name = "dgridPurchaseDesc"
        Me.dgridPurchaseDesc.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgridPurchaseDesc.Width = 200
        '
        'dgirdQuantity
        '
        Me.dgirdQuantity.DataPropertyName = "Quantity"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = "0"
        Me.dgirdQuantity.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgirdQuantity.HeaderText = "Quantity"
        Me.dgirdQuantity.Name = "dgirdQuantity"
        Me.dgirdQuantity.Width = 65
        '
        'dgridPurchaseCost
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0.00"
        Me.dgridPurchaseCost.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgridPurchaseCost.HeaderText = "Cost"
        Me.dgridPurchaseCost.Name = "dgridPurchaseCost"
        Me.dgridPurchaseCost.ReadOnly = True
        Me.dgridPurchaseCost.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgridPurchaseCost.Visible = False
        '
        'dgridAmount
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N2"
        DataGridViewCellStyle5.NullValue = "0.00"
        Me.dgridAmount.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgridAmount.HeaderText = "Amount"
        Me.dgridAmount.Name = "dgridAmount"
        Me.dgridAmount.ReadOnly = True
        Me.dgridAmount.Visible = False
        '
        'dgridTaxID
        '
        Me.dgridTaxID.DataSource = Me.TaxCodeBindingSource
        Me.dgridTaxID.DisplayMember = "ShortCode"
        Me.dgridTaxID.HeaderText = "Tax"
        Me.dgridTaxID.Name = "dgridTaxID"
        Me.dgridTaxID.ValueMember = "TaxID"
        Me.dgridTaxID.Visible = False
        Me.dgridTaxID.Width = 80
        '
        'dgridTaxAmount
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0.00"
        Me.dgridTaxAmount.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgridTaxAmount.HeaderText = "Tax Amount"
        Me.dgridTaxAmount.Name = "dgridTaxAmount"
        Me.dgridTaxAmount.ReadOnly = True
        Me.dgridTaxAmount.Visible = False
        Me.dgridTaxAmount.Width = 90
        '
        'dgridApproved
        '
        Me.dgridApproved.DataPropertyName = "Approved"
        Me.dgridApproved.HeaderText = "Approved"
        Me.dgridApproved.Name = "dgridApproved"
        Me.dgridApproved.Visible = False
        Me.dgridApproved.Width = 60
        '
        'dgridRejected
        '
        Me.dgridRejected.DataPropertyName = "Cancelled"
        Me.dgridRejected.HeaderText = "Rejected"
        Me.dgridRejected.Name = "dgridRejected"
        Me.dgridRejected.Visible = False
        Me.dgridRejected.Width = 60
        '
        'dgridIssued
        '
        Me.dgridIssued.DataPropertyName = "Issued"
        Me.dgridIssued.HeaderText = "Issued"
        Me.dgridIssued.Name = "dgridIssued"
        Me.dgridIssued.Visible = False
        Me.dgridIssued.Width = 60
        '
        'dgridPOCreated
        '
        Me.dgridPOCreated.DataPropertyName = "POCreated"
        Me.dgridPOCreated.HeaderText = "Ordered"
        Me.dgridPOCreated.Name = "dgridPOCreated"
        Me.dgridPOCreated.Visible = False
        Me.dgridPOCreated.Width = 60
        '
        'dgridReceived
        '
        Me.dgridReceived.DataPropertyName = "Received"
        Me.dgridReceived.HeaderText = "Received"
        Me.dgridReceived.Name = "dgridReceived"
        Me.dgridReceived.Visible = False
        Me.dgridReceived.Width = 60
        '
        'dgridUserID
        '
        Me.dgridUserID.DataPropertyName = "UserID"
        Me.dgridUserID.HeaderText = "UserID"
        Me.dgridUserID.Name = "dgridUserID"
        Me.dgridUserID.ReadOnly = True
        Me.dgridUserID.Visible = False
        '
        'dgridMemo
        '
        Me.dgridMemo.DataPropertyName = "Memo"
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.WhiteSmoke
        Me.dgridMemo.DefaultCellStyle = DataGridViewCellStyle7
        Me.dgridMemo.HeaderText = "Memo"
        Me.dgridMemo.MaxInputLength = 250
        Me.dgridMemo.Name = "dgridMemo"
        Me.dgridMemo.ReadOnly = True
        Me.dgridMemo.Width = 150
        '
        'StoresItemsPORequestList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(910, 494)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "StoresItemsPORequestList"
        Me.Text = "Items/Service Request List"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.ItemsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MainDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.POItemsRequestBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MemoGroupBox.ResumeLayout(False)
        Me.MemoGroupBox.PerformLayout()
        Me.SupplierGroupBox.ResumeLayout(False)
        Me.SupplierGroupBox.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents ItemsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents OKButton As System.Windows.Forms.Button
    Friend WithEvents MainDataSet As ChurchManagement.MainDataSet
    Friend WithEvents POItemsRequestBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POItemsRequestTableAdapter As ChurchManagement.MainDataSetTableAdapters.POItemsRequestTableAdapter
    Friend WithEvents ItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SupplierGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents SupplierIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents YearLabel As System.Windows.Forms.Label
    Friend WithEvents MemoGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents MemoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MemoLabel As System.Windows.Forms.Label
    Friend WithEvents DeliveredCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents dgridPORequestID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridDateRequested As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridItemID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgridPurchaseDesc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgirdQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridPurchaseCost As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridTaxID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgridTaxAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridApproved As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgridRejected As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgridIssued As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgridPOCreated As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgridReceived As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgridUserID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridMemo As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
