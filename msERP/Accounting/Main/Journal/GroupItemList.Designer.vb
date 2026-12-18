<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GroupItemList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(GroupItemList))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ItemGroupBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemGroupTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemGroupTableAdapter()
        Me.ItemGroupDataGridView = New System.Windows.Forms.DataGridView()
        Me.ItemGroupDataGridItemGroupID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemGroupDataGridGroupID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemGroupDataGridItemInGroupID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemGroupDataGridDescription = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ItemsBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemGroupDataGridQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemGroupDataGridPrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemGroupDataGridAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemGroupDataGridTax = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemGroupDataGridTotalTaxAmt = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemGroupDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemGroupBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemGroupDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'ItemGroupDataGridView
        '
        Me.ItemGroupDataGridView.AllowUserToAddRows = False
        Me.ItemGroupDataGridView.AllowUserToDeleteRows = False
        Me.ItemGroupDataGridView.AllowUserToOrderColumns = True
        Me.ItemGroupDataGridView.AutoGenerateColumns = False
        Me.ItemGroupDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ItemGroupDataGridItemGroupID, Me.ItemGroupDataGridGroupID, Me.ItemGroupDataGridItemInGroupID, Me.ItemGroupDataGridDescription, Me.ItemGroupDataGridQuantity, Me.ItemGroupDataGridPrice, Me.ItemGroupDataGridAmount, Me.ItemGroupDataGridTax, Me.ItemGroupDataGridTotalTaxAmt, Me.ItemGroupDataGridLastUpdated})
        Me.ItemGroupDataGridView.DataSource = Me.ItemGroupBindingSource
        Me.ItemGroupDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ItemGroupDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.ItemGroupDataGridView.Name = "ItemGroupDataGridView"
        Me.ItemGroupDataGridView.ReadOnly = True
        Me.ItemGroupDataGridView.RowHeadersVisible = False
        Me.ItemGroupDataGridView.Size = New System.Drawing.Size(775, 227)
        Me.ItemGroupDataGridView.TabIndex = 0
        '
        'ItemGroupDataGridItemGroupID
        '
        Me.ItemGroupDataGridItemGroupID.DataPropertyName = "ItemGroupID"
        Me.ItemGroupDataGridItemGroupID.HeaderText = "ItemGroupID"
        Me.ItemGroupDataGridItemGroupID.Name = "ItemGroupDataGridItemGroupID"
        Me.ItemGroupDataGridItemGroupID.ReadOnly = True
        Me.ItemGroupDataGridItemGroupID.Visible = False
        '
        'ItemGroupDataGridGroupID
        '
        Me.ItemGroupDataGridGroupID.DataPropertyName = "GroupID"
        Me.ItemGroupDataGridGroupID.HeaderText = "GroupID"
        Me.ItemGroupDataGridGroupID.Name = "ItemGroupDataGridGroupID"
        Me.ItemGroupDataGridGroupID.ReadOnly = True
        Me.ItemGroupDataGridGroupID.Visible = False
        '
        'ItemGroupDataGridItemInGroupID
        '
        Me.ItemGroupDataGridItemInGroupID.DataPropertyName = "itemInGroupID"
        Me.ItemGroupDataGridItemInGroupID.DataSource = Me.ItemsBindingSource
        Me.ItemGroupDataGridItemInGroupID.DisplayMember = "ItemName"
        Me.ItemGroupDataGridItemInGroupID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ItemGroupDataGridItemInGroupID.HeaderText = "Item"
        Me.ItemGroupDataGridItemInGroupID.Name = "ItemGroupDataGridItemInGroupID"
        Me.ItemGroupDataGridItemInGroupID.ReadOnly = True
        Me.ItemGroupDataGridItemInGroupID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemGroupDataGridItemInGroupID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ItemGroupDataGridItemInGroupID.ValueMember = "ItemID"
        Me.ItemGroupDataGridItemInGroupID.Width = 135
        '
        'ItemsBindingSource
        '
        Me.ItemsBindingSource.DataMember = "Items"
        Me.ItemsBindingSource.DataSource = Me.MyDataSet
        '
        'ItemGroupDataGridDescription
        '
        Me.ItemGroupDataGridDescription.DataPropertyName = "Description"
        Me.ItemGroupDataGridDescription.DataSource = Me.ItemsBindingSource1
        Me.ItemGroupDataGridDescription.DisplayMember = "SalesDesc"
        Me.ItemGroupDataGridDescription.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ItemGroupDataGridDescription.HeaderText = "Description"
        Me.ItemGroupDataGridDescription.Name = "ItemGroupDataGridDescription"
        Me.ItemGroupDataGridDescription.ReadOnly = True
        Me.ItemGroupDataGridDescription.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemGroupDataGridDescription.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ItemGroupDataGridDescription.ValueMember = "ItemID"
        Me.ItemGroupDataGridDescription.Width = 200
        '
        'ItemsBindingSource1
        '
        Me.ItemsBindingSource1.DataMember = "Items"
        Me.ItemsBindingSource1.DataSource = Me.MyDataSet
        '
        'ItemGroupDataGridQuantity
        '
        Me.ItemGroupDataGridQuantity.DataPropertyName = "Quantity"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.ItemGroupDataGridQuantity.DefaultCellStyle = DataGridViewCellStyle1
        Me.ItemGroupDataGridQuantity.HeaderText = "Quantity"
        Me.ItemGroupDataGridQuantity.Name = "ItemGroupDataGridQuantity"
        Me.ItemGroupDataGridQuantity.ReadOnly = True
        Me.ItemGroupDataGridQuantity.Width = 95
        '
        'ItemGroupDataGridPrice
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0.00"
        Me.ItemGroupDataGridPrice.DefaultCellStyle = DataGridViewCellStyle2
        Me.ItemGroupDataGridPrice.HeaderText = "Price"
        Me.ItemGroupDataGridPrice.Name = "ItemGroupDataGridPrice"
        Me.ItemGroupDataGridPrice.ReadOnly = True
        Me.ItemGroupDataGridPrice.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemGroupDataGridPrice.Width = 95
        '
        'ItemGroupDataGridAmount
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = "0.00"
        Me.ItemGroupDataGridAmount.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemGroupDataGridAmount.HeaderText = "Amount"
        Me.ItemGroupDataGridAmount.Name = "ItemGroupDataGridAmount"
        Me.ItemGroupDataGridAmount.ReadOnly = True
        Me.ItemGroupDataGridAmount.Width = 95
        '
        'ItemGroupDataGridTax
        '
        Me.ItemGroupDataGridTax.DataPropertyName = "Tax"
        Me.ItemGroupDataGridTax.DataSource = Me.TaxCodeBindingSource
        Me.ItemGroupDataGridTax.DisplayMember = "ShortCode"
        Me.ItemGroupDataGridTax.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ItemGroupDataGridTax.HeaderText = "Tax"
        Me.ItemGroupDataGridTax.Name = "ItemGroupDataGridTax"
        Me.ItemGroupDataGridTax.ReadOnly = True
        Me.ItemGroupDataGridTax.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemGroupDataGridTax.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ItemGroupDataGridTax.ValueMember = "TaxID"
        Me.ItemGroupDataGridTax.Width = 65
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'ItemGroupDataGridTotalTaxAmt
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0.00"
        Me.ItemGroupDataGridTotalTaxAmt.DefaultCellStyle = DataGridViewCellStyle4
        Me.ItemGroupDataGridTotalTaxAmt.HeaderText = "Tax Amt"
        Me.ItemGroupDataGridTotalTaxAmt.Name = "ItemGroupDataGridTotalTaxAmt"
        Me.ItemGroupDataGridTotalTaxAmt.ReadOnly = True
        Me.ItemGroupDataGridTotalTaxAmt.Width = 95
        '
        'ItemGroupDataGridLastUpdated
        '
        Me.ItemGroupDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.ItemGroupDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.ItemGroupDataGridLastUpdated.Name = "ItemGroupDataGridLastUpdated"
        Me.ItemGroupDataGridLastUpdated.ReadOnly = True
        Me.ItemGroupDataGridLastUpdated.Visible = False
        '
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'GroupItemList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(775, 227)
        Me.Controls.Add(Me.ItemGroupDataGridView)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(791, 265)
        Me.MinimumSize = New System.Drawing.Size(791, 265)
        Me.Name = "GroupItemList"
        Me.Text = " Group Items"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemGroupBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemGroupDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents ItemGroupBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemGroupTableAdapter As MainDataSetTableAdapters.ItemGroupTableAdapter
    Friend WithEvents ItemGroupDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents ItemsBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents ItemGroupDataGridItemGroupID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemGroupDataGridGroupID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemGroupDataGridItemInGroupID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ItemGroupDataGridDescription As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ItemGroupDataGridQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemGroupDataGridPrice As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemGroupDataGridAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemGroupDataGridTax As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ItemGroupDataGridTotalTaxAmt As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemGroupDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
