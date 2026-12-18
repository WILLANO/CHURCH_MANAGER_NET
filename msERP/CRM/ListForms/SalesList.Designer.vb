<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SalesList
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SalesList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SalesDataGridView = New System.Windows.Forms.DataGridView()
        Me.SalesDataGridSalesID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesDataGridSalesPersonID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.SalesPersonBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.SalesDataGridCustomerID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesDataGridRegionID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.SalesRegionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DateOfSaleDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesStatusIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.SalesStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PercentageDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CommentsDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastUpdatedDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.StatusGroupBox = New System.Windows.Forms.GroupBox()
        Me.BothRadioButton = New System.Windows.Forms.RadioButton()
        Me.ConfirmedRadioButton = New System.Windows.Forms.RadioButton()
        Me.ProspectsRadioButton = New System.Windows.Forms.RadioButton()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DelButton = New System.Windows.Forms.Button()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.SalesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesTableAdapter()
        Me.SalesPersonTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesPersonTableAdapter()
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.SalesRegionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesRegionsTableAdapter()
        Me.SalesStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesStatusTableAdapter()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SalesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.StatusGroupBox.SuspendLayout()
        Me.SuspendLayout()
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
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.SalesDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 724
        Me.SplitContainer1.TabIndex = 14
        '
        'SalesDataGridView
        '
        Me.SalesDataGridView.AllowUserToAddRows = False
        Me.SalesDataGridView.AllowUserToDeleteRows = False
        Me.SalesDataGridView.AllowUserToOrderColumns = True
        Me.SalesDataGridView.AutoGenerateColumns = False
        Me.SalesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SalesDataGridSalesID, Me.SalesNoDataGridViewTextBoxColumn, Me.SalesDataGridSalesPersonID, Me.SalesDataGridCustomerID, Me.SalesDataGridRegionID, Me.DateOfSaleDataGridViewTextBoxColumn, Me.SalesStatusIDDataGridViewTextBoxColumn, Me.PercentageDataGridViewTextBoxColumn, Me.CommentsDataGridViewTextBoxColumn, Me.LastUpdatedDataGridViewTextBoxColumn})
        Me.SalesDataGridView.DataSource = Me.SalesBindingSource
        Me.SalesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SalesDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.SalesDataGridView.Name = "SalesDataGridView"
        Me.SalesDataGridView.ReadOnly = True
        Me.SalesDataGridView.RowHeadersVisible = False
        Me.SalesDataGridView.Size = New System.Drawing.Size(720, 583)
        Me.SalesDataGridView.TabIndex = 0
        '
        'SalesDataGridSalesID
        '
        Me.SalesDataGridSalesID.DataPropertyName = "SalesID"
        Me.SalesDataGridSalesID.HeaderText = "SalesID"
        Me.SalesDataGridSalesID.Name = "SalesDataGridSalesID"
        Me.SalesDataGridSalesID.ReadOnly = True
        Me.SalesDataGridSalesID.Visible = False
        '
        'SalesNoDataGridViewTextBoxColumn
        '
        Me.SalesNoDataGridViewTextBoxColumn.DataPropertyName = "SalesNo"
        Me.SalesNoDataGridViewTextBoxColumn.HeaderText = "SalesNo"
        Me.SalesNoDataGridViewTextBoxColumn.Name = "SalesNoDataGridViewTextBoxColumn"
        Me.SalesNoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'SalesDataGridSalesPersonID
        '
        Me.SalesDataGridSalesPersonID.DataPropertyName = "SalesPersonID"
        Me.SalesDataGridSalesPersonID.DataSource = Me.SalesPersonBindingSource
        Me.SalesDataGridSalesPersonID.DisplayMember = "Surname"
        Me.SalesDataGridSalesPersonID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.SalesDataGridSalesPersonID.HeaderText = "Sales Person"
        Me.SalesDataGridSalesPersonID.Name = "SalesDataGridSalesPersonID"
        Me.SalesDataGridSalesPersonID.ReadOnly = True
        Me.SalesDataGridSalesPersonID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SalesDataGridSalesPersonID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SalesDataGridSalesPersonID.ValueMember = "SalesPersonID"
        '
        'SalesPersonBindingSource
        '
        Me.SalesPersonBindingSource.DataMember = "SalesPerson"
        Me.SalesPersonBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SalesDataGridCustomerID
        '
        Me.SalesDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.SalesDataGridCustomerID.DataSource = Me.CustomerBindingSource
        Me.SalesDataGridCustomerID.DisplayMember = "Surname"
        Me.SalesDataGridCustomerID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.SalesDataGridCustomerID.HeaderText = "Customer"
        Me.SalesDataGridCustomerID.Name = "SalesDataGridCustomerID"
        Me.SalesDataGridCustomerID.ReadOnly = True
        Me.SalesDataGridCustomerID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SalesDataGridCustomerID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SalesDataGridCustomerID.ValueMember = "CustomerID"
        '
        'CustomerBindingSource
        '
        Me.CustomerBindingSource.DataMember = "Customer"
        Me.CustomerBindingSource.DataSource = Me.MyDataset
        '
        'SalesDataGridRegionID
        '
        Me.SalesDataGridRegionID.DataPropertyName = "RegionID"
        Me.SalesDataGridRegionID.DataSource = Me.SalesRegionsBindingSource
        Me.SalesDataGridRegionID.DisplayMember = "RegionName"
        Me.SalesDataGridRegionID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.SalesDataGridRegionID.HeaderText = "Region"
        Me.SalesDataGridRegionID.Name = "SalesDataGridRegionID"
        Me.SalesDataGridRegionID.ReadOnly = True
        Me.SalesDataGridRegionID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SalesDataGridRegionID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SalesDataGridRegionID.ValueMember = "RegionsID"
        '
        'SalesRegionsBindingSource
        '
        Me.SalesRegionsBindingSource.DataMember = "SalesRegions"
        Me.SalesRegionsBindingSource.DataSource = Me.MyDataset
        '
        'DateOfSaleDataGridViewTextBoxColumn
        '
        Me.DateOfSaleDataGridViewTextBoxColumn.DataPropertyName = "DateOfSale"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "D"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.DateOfSaleDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle3
        Me.DateOfSaleDataGridViewTextBoxColumn.HeaderText = "Date Of Sale"
        Me.DateOfSaleDataGridViewTextBoxColumn.Name = "DateOfSaleDataGridViewTextBoxColumn"
        Me.DateOfSaleDataGridViewTextBoxColumn.ReadOnly = True
        Me.DateOfSaleDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'SalesStatusIDDataGridViewTextBoxColumn
        '
        Me.SalesStatusIDDataGridViewTextBoxColumn.DataPropertyName = "SalesStatusID"
        Me.SalesStatusIDDataGridViewTextBoxColumn.DataSource = Me.SalesStatusBindingSource
        Me.SalesStatusIDDataGridViewTextBoxColumn.DisplayMember = "Status"
        Me.SalesStatusIDDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.SalesStatusIDDataGridViewTextBoxColumn.HeaderText = "Sales Status"
        Me.SalesStatusIDDataGridViewTextBoxColumn.Name = "SalesStatusIDDataGridViewTextBoxColumn"
        Me.SalesStatusIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.SalesStatusIDDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SalesStatusIDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SalesStatusIDDataGridViewTextBoxColumn.ValueMember = "SalesStatusID"
        '
        'SalesStatusBindingSource
        '
        Me.SalesStatusBindingSource.DataMember = "SalesStatus"
        Me.SalesStatusBindingSource.DataSource = Me.MyDataset
        '
        'PercentageDataGridViewTextBoxColumn
        '
        Me.PercentageDataGridViewTextBoxColumn.DataPropertyName = "Percentage"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0.00"
        Me.PercentageDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle4
        Me.PercentageDataGridViewTextBoxColumn.HeaderText = "Percentage"
        Me.PercentageDataGridViewTextBoxColumn.Name = "PercentageDataGridViewTextBoxColumn"
        Me.PercentageDataGridViewTextBoxColumn.ReadOnly = True
        '
        'CommentsDataGridViewTextBoxColumn
        '
        Me.CommentsDataGridViewTextBoxColumn.DataPropertyName = "Comments"
        Me.CommentsDataGridViewTextBoxColumn.HeaderText = "Comments"
        Me.CommentsDataGridViewTextBoxColumn.Name = "CommentsDataGridViewTextBoxColumn"
        Me.CommentsDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LastUpdatedDataGridViewTextBoxColumn
        '
        Me.LastUpdatedDataGridViewTextBoxColumn.DataPropertyName = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.HeaderText = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.Name = "LastUpdatedDataGridViewTextBoxColumn"
        Me.LastUpdatedDataGridViewTextBoxColumn.ReadOnly = True
        Me.LastUpdatedDataGridViewTextBoxColumn.Visible = False
        '
        'SalesBindingSource
        '
        Me.SalesBindingSource.DataMember = "Sales"
        Me.SalesBindingSource.DataSource = Me.MyDataset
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.StatusGroupBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DelButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloseButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(101, 583)
        Me.SplitContainer2.SplitterDistance = 520
        Me.SplitContainer2.TabIndex = 5
        '
        'StatusGroupBox
        '
        Me.StatusGroupBox.Controls.Add(Me.BothRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.ConfirmedRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.ProspectsRadioButton)
        Me.StatusGroupBox.Location = New System.Drawing.Point(9, 185)
        Me.StatusGroupBox.Name = "StatusGroupBox"
        Me.StatusGroupBox.Size = New System.Drawing.Size(89, 95)
        Me.StatusGroupBox.TabIndex = 15
        Me.StatusGroupBox.TabStop = False
        Me.StatusGroupBox.Text = "Status"
        '
        'BothRadioButton
        '
        Me.BothRadioButton.AutoSize = True
        Me.BothRadioButton.Location = New System.Drawing.Point(6, 66)
        Me.BothRadioButton.Name = "BothRadioButton"
        Me.BothRadioButton.Size = New System.Drawing.Size(47, 17)
        Me.BothRadioButton.TabIndex = 3
        Me.BothRadioButton.Text = "Both"
        Me.BothRadioButton.UseVisualStyleBackColor = True
        '
        'ConfirmedRadioButton
        '
        Me.ConfirmedRadioButton.AutoSize = True
        Me.ConfirmedRadioButton.Location = New System.Drawing.Point(6, 39)
        Me.ConfirmedRadioButton.Name = "ConfirmedRadioButton"
        Me.ConfirmedRadioButton.Size = New System.Drawing.Size(72, 17)
        Me.ConfirmedRadioButton.TabIndex = 1
        Me.ConfirmedRadioButton.Text = "Confirmed"
        Me.ConfirmedRadioButton.UseVisualStyleBackColor = True
        '
        'ProspectsRadioButton
        '
        Me.ProspectsRadioButton.AutoSize = True
        Me.ProspectsRadioButton.Checked = True
        Me.ProspectsRadioButton.Location = New System.Drawing.Point(6, 16)
        Me.ProspectsRadioButton.Name = "ProspectsRadioButton"
        Me.ProspectsRadioButton.Size = New System.Drawing.Size(72, 17)
        Me.ProspectsRadioButton.TabIndex = 0
        Me.ProspectsRadioButton.TabStop = True
        Me.ProspectsRadioButton.Text = "Prospects"
        Me.ProspectsRadioButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(17, 7)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 24)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(17, 66)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 24)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(17, 36)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 24)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DelButton
        '
        Me.DelButton.Location = New System.Drawing.Point(17, 3)
        Me.DelButton.Name = "DelButton"
        Me.DelButton.Size = New System.Drawing.Size(75, 24)
        Me.DelButton.TabIndex = 3
        Me.DelButton.Text = "Delete"
        Me.DelButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(17, 32)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 24)
        Me.CloseButton.TabIndex = 4
        Me.CloseButton.Text = "Close"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'SalesTableAdapter
        '
        Me.SalesTableAdapter.ClearBeforeFill = True
        '
        'SalesPersonTableAdapter
        '
        Me.SalesPersonTableAdapter.ClearBeforeFill = True
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'SalesRegionsTableAdapter
        '
        Me.SalesRegionsTableAdapter.ClearBeforeFill = True
        '
        'SalesStatusTableAdapter
        '
        Me.SalesStatusTableAdapter.ClearBeforeFill = True
        '
        'SalesList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SalesList"
        Me.Text = "Sales List"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.SalesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.StatusGroupBox.ResumeLayout(False)
        Me.StatusGroupBox.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SalesDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DelButton As System.Windows.Forms.Button
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents SalesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesTableAdapter As MainDataSetTableAdapters.SalesTableAdapter
    Friend WithEvents SalesPersonBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesPersonTableAdapter As MainDataSetTableAdapters.SalesPersonTableAdapter
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents SalesRegionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesRegionsTableAdapter As MainDataSetTableAdapters.SalesRegionsTableAdapter
    Friend WithEvents SalesStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesStatusTableAdapter As MainDataSetTableAdapters.SalesStatusTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SalesDataGridSalesStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents StatusGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents BothRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ConfirmedRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ProspectsRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents SalesDataGridSalesID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesNoDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesDataGridSalesPersonID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents SalesDataGridCustomerID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents SalesDataGridRegionID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DateOfSaleDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SalesStatusIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents PercentageDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CommentsDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastUpdatedDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
