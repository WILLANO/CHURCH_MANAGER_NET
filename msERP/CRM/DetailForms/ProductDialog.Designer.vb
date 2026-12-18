<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ProductDialog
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
        Dim ProductIDLabel As System.Windows.Forms.Label
        Dim ProductNameLabel As System.Windows.Forms.Label
        Dim CodeLabel As System.Windows.Forms.Label
        Dim PriceLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ProductDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.MainSplitContainer = New System.Windows.Forms.SplitContainer()
        Me.PriceTextBox = New System.Windows.Forms.TextBox()
        Me.ProductBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.ProductNameTextBox = New System.Windows.Forms.TextBox()
        Me.CodeTextBox = New System.Windows.Forms.TextBox()
        Me.TabControl = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.ProductCommissionDataGridView = New System.Windows.Forms.DataGridView()
        Me.ProductCommissionDataGridProductCommissionID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCommissionDataGridProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCommissionDataGridSalesQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCommissionDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductCommissionBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.ProductIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.ProductTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProductTableAdapter()
        Me.ProductCommissionTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProductCommissionTableAdapter()
        ProductIDLabel = New System.Windows.Forms.Label()
        ProductNameLabel = New System.Windows.Forms.Label()
        CodeLabel = New System.Windows.Forms.Label()
        PriceLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.MainSplitContainer.Panel1.SuspendLayout()
        Me.MainSplitContainer.Panel2.SuspendLayout()
        Me.MainSplitContainer.SuspendLayout()
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.ProductCommissionDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductCommissionBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'ProductIDLabel
        '
        ProductIDLabel.AutoSize = True
        ProductIDLabel.Location = New System.Drawing.Point(25, 58)
        ProductIDLabel.Name = "ProductIDLabel"
        ProductIDLabel.Size = New System.Drawing.Size(61, 13)
        ProductIDLabel.TabIndex = 0
        ProductIDLabel.Text = "Product ID:"
        ProductIDLabel.Visible = False
        '
        'ProductNameLabel
        '
        ProductNameLabel.AutoSize = True
        ProductNameLabel.Location = New System.Drawing.Point(3, 20)
        ProductNameLabel.Name = "ProductNameLabel"
        ProductNameLabel.Size = New System.Drawing.Size(78, 13)
        ProductNameLabel.TabIndex = 2
        ProductNameLabel.Text = "Product Name:"
        '
        'CodeLabel
        '
        CodeLabel.AutoSize = True
        CodeLabel.Location = New System.Drawing.Point(3, 46)
        CodeLabel.Name = "CodeLabel"
        CodeLabel.Size = New System.Drawing.Size(35, 13)
        CodeLabel.TabIndex = 4
        CodeLabel.Text = "Code:"
        '
        'PriceLabel
        '
        PriceLabel.AutoSize = True
        PriceLabel.Location = New System.Drawing.Point(3, 72)
        PriceLabel.Name = "PriceLabel"
        PriceLabel.Size = New System.Drawing.Size(34, 13)
        PriceLabel.TabIndex = 6
        PriceLabel.Text = "Price:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(18, 113)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 10
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BackColor = System.Drawing.SystemColors.Control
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.MainSplitContainer)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 711
        Me.SplitContainer1.TabIndex = 1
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
        Me.MainSplitContainer.Panel1.Controls.Add(ProductNameLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.PriceTextBox)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.ProductNameTextBox)
        Me.MainSplitContainer.Panel1.Controls.Add(PriceLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(CodeLabel)
        Me.MainSplitContainer.Panel1.Controls.Add(Me.CodeTextBox)
        '
        'MainSplitContainer.Panel2
        '
        Me.MainSplitContainer.Panel2.Controls.Add(Me.TabControl)
        Me.MainSplitContainer.Size = New System.Drawing.Size(711, 587)
        Me.MainSplitContainer.SplitterDistance = 134
        Me.MainSplitContainer.TabIndex = 7
        '
        'PriceTextBox
        '
        Me.PriceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductBindingSource, "Price", True))
        Me.PriceTextBox.Location = New System.Drawing.Point(109, 72)
        Me.PriceTextBox.Name = "PriceTextBox"
        Me.PriceTextBox.Size = New System.Drawing.Size(265, 20)
        Me.PriceTextBox.TabIndex = 2
        '
        'ProductBindingSource
        '
        Me.ProductBindingSource.DataMember = "Product"
        Me.ProductBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ProductNameTextBox
        '
        Me.ProductNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductBindingSource, "ProductName", True))
        Me.ProductNameTextBox.Location = New System.Drawing.Point(109, 20)
        Me.ProductNameTextBox.Name = "ProductNameTextBox"
        Me.ProductNameTextBox.Size = New System.Drawing.Size(265, 20)
        Me.ProductNameTextBox.TabIndex = 0
        '
        'CodeTextBox
        '
        Me.CodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.ProductBindingSource, "Code", True))
        Me.CodeTextBox.Location = New System.Drawing.Point(109, 46)
        Me.CodeTextBox.Name = "CodeTextBox"
        Me.CodeTextBox.Size = New System.Drawing.Size(265, 20)
        Me.CodeTextBox.TabIndex = 1
        '
        'TabControl
        '
        Me.TabControl.Controls.Add(Me.TabPage1)
        Me.TabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl.Location = New System.Drawing.Point(0, 0)
        Me.TabControl.Name = "TabControl"
        Me.TabControl.SelectedIndex = 0
        Me.TabControl.Size = New System.Drawing.Size(707, 445)
        Me.TabControl.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.ProductCommissionDataGridView)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(699, 419)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Commission"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'ProductCommissionDataGridView
        '
        Me.ProductCommissionDataGridView.AutoGenerateColumns = False
        Me.ProductCommissionDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductCommissionDataGridProductCommissionID, Me.ProductCommissionDataGridProductID, Me.ProductCommissionDataGridSalesQuantity, Me.DataGridViewTextBoxColumn4, Me.ProductCommissionDataGridLastUpdated})
        Me.ProductCommissionDataGridView.DataSource = Me.ProductCommissionBindingSource
        Me.ProductCommissionDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ProductCommissionDataGridView.Location = New System.Drawing.Point(3, 3)
        Me.ProductCommissionDataGridView.Name = "ProductCommissionDataGridView"
        Me.ProductCommissionDataGridView.RowHeadersVisible = False
        Me.ProductCommissionDataGridView.Size = New System.Drawing.Size(693, 413)
        Me.ProductCommissionDataGridView.TabIndex = 0
        '
        'ProductCommissionDataGridProductCommissionID
        '
        Me.ProductCommissionDataGridProductCommissionID.DataPropertyName = "ProductCommissionID"
        Me.ProductCommissionDataGridProductCommissionID.HeaderText = "ProductCommissionID"
        Me.ProductCommissionDataGridProductCommissionID.Name = "ProductCommissionDataGridProductCommissionID"
        Me.ProductCommissionDataGridProductCommissionID.Visible = False
        '
        'ProductCommissionDataGridProductID
        '
        Me.ProductCommissionDataGridProductID.DataPropertyName = "ProductID"
        Me.ProductCommissionDataGridProductID.HeaderText = "ProductID"
        Me.ProductCommissionDataGridProductID.Name = "ProductCommissionDataGridProductID"
        Me.ProductCommissionDataGridProductID.Visible = False
        '
        'ProductCommissionDataGridSalesQuantity
        '
        Me.ProductCommissionDataGridSalesQuantity.DataPropertyName = "SalesQuantity"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N2"
        DataGridViewCellStyle1.NullValue = "0.00"
        Me.ProductCommissionDataGridSalesQuantity.DefaultCellStyle = DataGridViewCellStyle1
        Me.ProductCommissionDataGridSalesQuantity.HeaderText = "Sales Quantity"
        Me.ProductCommissionDataGridSalesQuantity.Name = "ProductCommissionDataGridSalesQuantity"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "SalesCommission"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0.00"
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn4.HeaderText = "Sales Commission"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'ProductCommissionDataGridLastUpdated
        '
        Me.ProductCommissionDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.ProductCommissionDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.ProductCommissionDataGridLastUpdated.Name = "ProductCommissionDataGridLastUpdated"
        Me.ProductCommissionDataGridLastUpdated.Visible = False
        '
        'ProductCommissionBindingSource
        '
        Me.ProductCommissionBindingSource.DataMember = "ProductCommission"
        Me.ProductCommissionBindingSource.DataSource = Me.MyDataset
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(ProductIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ProductIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(114, 583)
        Me.SplitContainer2.SplitterDistance = 547
        Me.SplitContainer2.TabIndex = 41
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(13, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(91, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(33, 187)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 40
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'ProductIDTextBox
        '
        Me.ProductIDTextBox.Location = New System.Drawing.Point(28, 77)
        Me.ProductIDTextBox.Name = "ProductIDTextBox"
        Me.ProductIDTextBox.Size = New System.Drawing.Size(59, 20)
        Me.ProductIDTextBox.TabIndex = 1
        Me.ProductIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(28, 143)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(59, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 11
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(13, 5)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(91, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'ProductTableAdapter
        '
        Me.ProductTableAdapter.ClearBeforeFill = True
        '
        'ProductCommissionTableAdapter
        '
        Me.ProductCommissionTableAdapter.ClearBeforeFill = True
        '
        'ProductDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ProductDialog"
        Me.Text = "Product Details"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.MainSplitContainer.Panel1.ResumeLayout(False)
        Me.MainSplitContainer.Panel1.PerformLayout()
        Me.MainSplitContainer.Panel2.ResumeLayout(False)
        Me.MainSplitContainer.ResumeLayout(False)
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        CType(Me.ProductCommissionDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductCommissionBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents ProductNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PriceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents ProductTableAdapter As MainDatasetTableAdapters.ProductTableAdapter
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents ProductBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents MainSplitContainer As System.Windows.Forms.SplitContainer
    Friend WithEvents ProductCommissionBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductCommissionTableAdapter As MainDatasetTableAdapters.ProductCommissionTableAdapter
    Friend WithEvents ProductCommissionDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TabControl As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents ProductCommissionDataGridProductCommissionID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductCommissionDataGridProductID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductCommissionDataGridSalesQuantity As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ProductCommissionDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
