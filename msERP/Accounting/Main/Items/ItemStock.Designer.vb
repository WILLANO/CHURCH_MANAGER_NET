<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ItemStock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ItemStock))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ItemsTableAdapter()
        Me.ItemsDataGridView = New System.Windows.Forms.DataGridView()
        Me.ItemsDataGridItemID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridItemTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGriditemName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridValuationID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ValuationMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ItemsDataGridStock = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridStockInTransIn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemsDataGridStockInTransOut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ValuationMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ValuationMethodTableAdapter()
        Me.StockBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StockTableAdapter = New ChurchManagement.MainDataSetTableAdapters.StockTableAdapter()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StockBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ItemsBindingSource
        '
        Me.ItemsBindingSource.DataMember = "Items"
        Me.ItemsBindingSource.DataSource = Me.MyDataSet
        '
        'ItemsTableAdapter
        '
        Me.ItemsTableAdapter.ClearBeforeFill = True
        '
        'ItemsDataGridView
        '
        Me.ItemsDataGridView.AllowUserToAddRows = False
        Me.ItemsDataGridView.AllowUserToDeleteRows = False
        Me.ItemsDataGridView.AllowUserToOrderColumns = True
        Me.ItemsDataGridView.AutoGenerateColumns = False
        Me.ItemsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ItemsDataGridItemID, Me.ItemsDataGridItemTypeID, Me.ItemsDataGriditemName, Me.ItemsDataGridValuationID, Me.ItemsDataGridStock, Me.ItemsDataGridStockInTransIn, Me.ItemsDataGridStockInTransOut})
        Me.ItemsDataGridView.DataSource = Me.ItemsBindingSource
        Me.ItemsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ItemsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.ItemsDataGridView.Name = "ItemsDataGridView"
        Me.ItemsDataGridView.ReadOnly = True
        Me.ItemsDataGridView.RowHeadersVisible = False
        Me.ItemsDataGridView.Size = New System.Drawing.Size(711, 285)
        Me.ItemsDataGridView.TabIndex = 1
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
        Me.ItemsDataGridItemTypeID.HeaderText = "ItemTypeID"
        Me.ItemsDataGridItemTypeID.Name = "ItemsDataGridItemTypeID"
        Me.ItemsDataGridItemTypeID.ReadOnly = True
        Me.ItemsDataGridItemTypeID.Visible = False
        '
        'ItemsDataGriditemName
        '
        Me.ItemsDataGriditemName.DataPropertyName = "ItemName"
        Me.ItemsDataGriditemName.HeaderText = "Item Name"
        Me.ItemsDataGriditemName.Name = "ItemsDataGriditemName"
        Me.ItemsDataGriditemName.ReadOnly = True
        Me.ItemsDataGriditemName.Width = 220
        '
        'ItemsDataGridValuationID
        '
        Me.ItemsDataGridValuationID.DataPropertyName = "ValuationID"
        Me.ItemsDataGridValuationID.DataSource = Me.ValuationMethodBindingSource
        Me.ItemsDataGridValuationID.DisplayMember = "Valuation"
        Me.ItemsDataGridValuationID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.ItemsDataGridValuationID.HeaderText = "Valuation"
        Me.ItemsDataGridValuationID.Name = "ItemsDataGridValuationID"
        Me.ItemsDataGridValuationID.ReadOnly = True
        Me.ItemsDataGridValuationID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ItemsDataGridValuationID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.ItemsDataGridValuationID.ValueMember = "ValuationID"
        Me.ItemsDataGridValuationID.Width = 150
        '
        'ValuationMethodBindingSource
        '
        Me.ValuationMethodBindingSource.DataMember = "ValuationMethod"
        Me.ValuationMethodBindingSource.DataSource = Me.MyDataSet
        '
        'ItemsDataGridStock
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.NullValue = "0"
        Me.ItemsDataGridStock.DefaultCellStyle = DataGridViewCellStyle1
        Me.ItemsDataGridStock.HeaderText = "Stock in Hand"
        Me.ItemsDataGridStock.Name = "ItemsDataGridStock"
        Me.ItemsDataGridStock.ReadOnly = True
        Me.ItemsDataGridStock.Width = 110
        '
        'ItemsDataGridStockInTransIn
        '
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.NullValue = "0"
        Me.ItemsDataGridStockInTransIn.DefaultCellStyle = DataGridViewCellStyle2
        Me.ItemsDataGridStockInTransIn.HeaderText = "Stock in Transit (In)"
        Me.ItemsDataGridStockInTransIn.Name = "ItemsDataGridStockInTransIn"
        Me.ItemsDataGridStockInTransIn.ReadOnly = True
        Me.ItemsDataGridStockInTransIn.Width = 110
        '
        'ItemsDataGridStockInTransOut
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.NullValue = "0"
        Me.ItemsDataGridStockInTransOut.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemsDataGridStockInTransOut.HeaderText = "Stock in Transit (Out)"
        Me.ItemsDataGridStockInTransOut.Name = "ItemsDataGridStockInTransOut"
        Me.ItemsDataGridStockInTransOut.ReadOnly = True
        Me.ItemsDataGridStockInTransOut.Width = 115
        '
        'ValuationMethodTableAdapter
        '
        Me.ValuationMethodTableAdapter.ClearBeforeFill = True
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
        'ItemStock
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 285)
        Me.Controls.Add(Me.ItemsDataGridView)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ItemStock"
        Me.Text = "Stock Items"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ValuationMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StockBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents ItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ItemsTableAdapter As MainDataSetTableAdapters.ItemsTableAdapter
    Friend WithEvents ItemsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents ValuationMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ValuationMethodTableAdapter As MainDataSetTableAdapters.ValuationMethodTableAdapter
    Friend WithEvents StockBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents StockTableAdapter As MainDataSetTableAdapters.StockTableAdapter
    Friend WithEvents ItemsDataGridItemID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridItemTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGriditemName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridValuationID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents ItemsDataGridStock As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridStockInTransIn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemsDataGridStockInTransOut As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
