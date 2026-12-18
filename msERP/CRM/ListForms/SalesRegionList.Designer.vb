<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SalesRegionList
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
        Me.components = New System.ComponentModel.Container
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer
        Me.SalesRegionDataGridView = New System.Windows.Forms.DataGridView
        Me.SalesPersonBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New MainDataset
        Me.SalesRegionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer
        Me.CloneButton = New System.Windows.Forms.Button
        Me.AddButton = New System.Windows.Forms.Button
        Me.EditButton = New System.Windows.Forms.Button
        Me.DelButton = New System.Windows.Forms.Button
        Me.CloseButton = New System.Windows.Forms.Button
        Me.SalesRegionsTableAdapter = New MainDatasetTableAdapters.SalesRegionsTableAdapter
        Me.SalesPersonTableAdapter = New MainDatasetTableAdapters.SalesPersonTableAdapter
        Me.RegionsIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.RegionNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ResponsibleDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LastUpdatedDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SalesRegionDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.SalesRegionDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 723
        Me.SplitContainer1.TabIndex = 16
        '
        'SalesRegionDataGridView
        '
        Me.SalesRegionDataGridView.AllowUserToAddRows = False
        Me.SalesRegionDataGridView.AllowUserToDeleteRows = False
        Me.SalesRegionDataGridView.AllowUserToOrderColumns = True
        Me.SalesRegionDataGridView.AutoGenerateColumns = False
        Me.SalesRegionDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.RegionsIDDataGridViewTextBoxColumn, Me.RegionNameDataGridViewTextBoxColumn, Me.ResponsibleDataGridViewTextBoxColumn, Me.LastUpdatedDataGridViewTextBoxColumn})
        Me.SalesRegionDataGridView.DataSource = Me.SalesRegionsBindingSource
        Me.SalesRegionDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SalesRegionDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.SalesRegionDataGridView.Name = "SalesRegionDataGridView"
        Me.SalesRegionDataGridView.ReadOnly = True
        Me.SalesRegionDataGridView.RowHeadersVisible = False
        Me.SalesRegionDataGridView.Size = New System.Drawing.Size(719, 583)
        Me.SalesRegionDataGridView.TabIndex = 0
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
        'SalesRegionsBindingSource
        '
        Me.SalesRegionsBindingSource.DataMember = "SalesRegions"
        Me.SalesRegionsBindingSource.DataSource = Me.MyDataset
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DelButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloseButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(102, 583)
        Me.SplitContainer2.SplitterDistance = 512
        Me.SplitContainer2.TabIndex = 5
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(9, 69)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(83, 24)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(9, 10)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(83, 24)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(9, 39)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(83, 24)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DelButton
        '
        Me.DelButton.Location = New System.Drawing.Point(9, 3)
        Me.DelButton.Name = "DelButton"
        Me.DelButton.Size = New System.Drawing.Size(83, 24)
        Me.DelButton.TabIndex = 3
        Me.DelButton.Text = "Delete"
        Me.DelButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(9, 34)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(83, 24)
        Me.CloseButton.TabIndex = 4
        Me.CloseButton.Text = "Close"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'SalesRegionsTableAdapter
        '
        Me.SalesRegionsTableAdapter.ClearBeforeFill = True
        '
        'SalesPersonTableAdapter
        '
        Me.SalesPersonTableAdapter.ClearBeforeFill = True
        '
        'RegionsIDDataGridViewTextBoxColumn
        '
        Me.RegionsIDDataGridViewTextBoxColumn.DataPropertyName = "RegionsID"
        Me.RegionsIDDataGridViewTextBoxColumn.HeaderText = "RegionsID"
        Me.RegionsIDDataGridViewTextBoxColumn.Name = "RegionsIDDataGridViewTextBoxColumn"
        Me.RegionsIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.RegionsIDDataGridViewTextBoxColumn.Visible = False
        '
        'RegionNameDataGridViewTextBoxColumn
        '
        Me.RegionNameDataGridViewTextBoxColumn.DataPropertyName = "RegionName"
        Me.RegionNameDataGridViewTextBoxColumn.HeaderText = "Region Name"
        Me.RegionNameDataGridViewTextBoxColumn.Name = "RegionNameDataGridViewTextBoxColumn"
        Me.RegionNameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ResponsibleDataGridViewTextBoxColumn
        '
        Me.ResponsibleDataGridViewTextBoxColumn.DataPropertyName = "Responsible"
        Me.ResponsibleDataGridViewTextBoxColumn.HeaderText = "Responsible"
        Me.ResponsibleDataGridViewTextBoxColumn.Name = "ResponsibleDataGridViewTextBoxColumn"
        Me.ResponsibleDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LastUpdatedDataGridViewTextBoxColumn
        '
        Me.LastUpdatedDataGridViewTextBoxColumn.DataPropertyName = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.HeaderText = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.Name = "LastUpdatedDataGridViewTextBoxColumn"
        Me.LastUpdatedDataGridViewTextBoxColumn.ReadOnly = True
        Me.LastUpdatedDataGridViewTextBoxColumn.Visible = False
        '
        'SalesRegionList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "SalesRegionList"
        Me.Text = "Sales Region List"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.SalesRegionDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SalesRegionDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DelButton As System.Windows.Forms.Button
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents SalesRegionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesRegionsTableAdapter As MainDataSetTableAdapters.SalesRegionsTableAdapter
    Friend WithEvents SalesPersonBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesPersonTableAdapter As MainDataSetTableAdapters.SalesPersonTableAdapter
    Friend WithEvents SalesPersonIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents RegionsIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RegionNameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ResponsibleDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastUpdatedDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
