<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EquipmentsControlList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EquipmentsControlList))
        Me.CloneBtn = New System.Windows.Forms.Button()
        Me.DeleteBtn = New System.Windows.Forms.Button()
        Me.AddBtn = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.EditBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EquipmentsControlDataGridView = New System.Windows.Forms.DataGridView()
        Me.EquipmentsControlDataGridViewEquipmentsControlID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EquipmentsControlDataGridViewEquipmentID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EquipmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.EquipmentsControlDataGridViewEmpID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EquipmentsControlBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EquipmentsControlTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EquipmentsControlTableAdapter()
        Me.EquipmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EquipmentsTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EquipmentsControlDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EquipmentsControlBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloneBtn
        '
        Me.CloneBtn.Location = New System.Drawing.Point(5, 64)
        Me.CloneBtn.Name = "CloneBtn"
        Me.CloneBtn.Size = New System.Drawing.Size(75, 23)
        Me.CloneBtn.TabIndex = 3
        Me.CloneBtn.Text = "Clone"
        Me.CloneBtn.UseVisualStyleBackColor = True
        '
        'DeleteBtn
        '
        Me.DeleteBtn.Location = New System.Drawing.Point(5, 34)
        Me.DeleteBtn.Name = "DeleteBtn"
        Me.DeleteBtn.Size = New System.Drawing.Size(75, 23)
        Me.DeleteBtn.TabIndex = 0
        Me.DeleteBtn.Text = "Delete"
        Me.DeleteBtn.UseVisualStyleBackColor = True
        '
        'AddBtn
        '
        Me.AddBtn.Location = New System.Drawing.Point(5, 6)
        Me.AddBtn.Name = "AddBtn"
        Me.AddBtn.Size = New System.Drawing.Size(75, 23)
        Me.AddBtn.TabIndex = 1
        Me.AddBtn.Text = "Add"
        Me.AddBtn.UseVisualStyleBackColor = True
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddBtn)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 357)
        Me.SplitContainer2.SplitterDistance = 286
        Me.SplitContainer2.TabIndex = 0
        '
        'EditBtn
        '
        Me.EditBtn.Location = New System.Drawing.Point(5, 35)
        Me.EditBtn.Name = "EditBtn"
        Me.EditBtn.Size = New System.Drawing.Size(75, 23)
        Me.EditBtn.TabIndex = 2
        Me.EditBtn.Text = "Edit"
        Me.EditBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EquipmentsControlDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(557, 361)
        Me.SplitContainer1.SplitterDistance = 467
        Me.SplitContainer1.TabIndex = 3
        '
        'EquipmentsControlDataGridView
        '
        Me.EquipmentsControlDataGridView.AllowUserToAddRows = False
        Me.EquipmentsControlDataGridView.AllowUserToDeleteRows = False
        Me.EquipmentsControlDataGridView.AllowUserToOrderColumns = True
        Me.EquipmentsControlDataGridView.AutoGenerateColumns = False
        Me.EquipmentsControlDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EquipmentsControlDataGridViewEquipmentsControlID, Me.EquipmentsControlDataGridViewEquipmentID, Me.EquipmentsControlDataGridViewEmpID, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn5})
        Me.EquipmentsControlDataGridView.DataSource = Me.EquipmentsControlBindingSource
        Me.EquipmentsControlDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EquipmentsControlDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.EquipmentsControlDataGridView.Name = "EquipmentsControlDataGridView"
        Me.EquipmentsControlDataGridView.ReadOnly = True
        Me.EquipmentsControlDataGridView.RowHeadersVisible = False
        Me.EquipmentsControlDataGridView.Size = New System.Drawing.Size(463, 357)
        Me.EquipmentsControlDataGridView.TabIndex = 0
        '
        'EquipmentsControlDataGridViewEquipmentsControlID
        '
        Me.EquipmentsControlDataGridViewEquipmentsControlID.DataPropertyName = "EquipmentsControlID"
        Me.EquipmentsControlDataGridViewEquipmentsControlID.HeaderText = "EquipmentsControlID"
        Me.EquipmentsControlDataGridViewEquipmentsControlID.Name = "EquipmentsControlDataGridViewEquipmentsControlID"
        Me.EquipmentsControlDataGridViewEquipmentsControlID.ReadOnly = True
        Me.EquipmentsControlDataGridViewEquipmentsControlID.Visible = False
        '
        'EquipmentsControlDataGridViewEquipmentID
        '
        Me.EquipmentsControlDataGridViewEquipmentID.DataPropertyName = "EquipmentID"
        Me.EquipmentsControlDataGridViewEquipmentID.DataSource = Me.EquipmentsBindingSource
        Me.EquipmentsControlDataGridViewEquipmentID.DisplayMember = "Equipment"
        Me.EquipmentsControlDataGridViewEquipmentID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.EquipmentsControlDataGridViewEquipmentID.HeaderText = "Equipment"
        Me.EquipmentsControlDataGridViewEquipmentID.Name = "EquipmentsControlDataGridViewEquipmentID"
        Me.EquipmentsControlDataGridViewEquipmentID.ReadOnly = True
        Me.EquipmentsControlDataGridViewEquipmentID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.EquipmentsControlDataGridViewEquipmentID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.EquipmentsControlDataGridViewEquipmentID.ValueMember = "EquipmentID"
        '
        'EquipmentsBindingSource
        '
        Me.EquipmentsBindingSource.DataMember = "Equipments"
        Me.EquipmentsBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EquipmentsControlDataGridViewEmpID
        '
        Me.EquipmentsControlDataGridViewEmpID.DataPropertyName = "EmpID"
        Me.EquipmentsControlDataGridViewEmpID.DataSource = Me.EmployeeBindingSource
        Me.EquipmentsControlDataGridViewEmpID.DisplayMember = "Surname"
        Me.EquipmentsControlDataGridViewEmpID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.EquipmentsControlDataGridViewEmpID.HeaderText = "Employee"
        Me.EquipmentsControlDataGridViewEmpID.Name = "EquipmentsControlDataGridViewEmpID"
        Me.EquipmentsControlDataGridViewEmpID.ReadOnly = True
        Me.EquipmentsControlDataGridViewEmpID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.EquipmentsControlDataGridViewEmpID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.EquipmentsControlDataGridViewEmpID.ValueMember = "EmployeeID"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataset
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Dated"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Dated"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn5.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Visible = False
        '
        'EquipmentsControlBindingSource
        '
        Me.EquipmentsControlBindingSource.DataMember = "EquipmentsControl"
        Me.EquipmentsControlBindingSource.DataSource = Me.MyDataset
        '
        'EquipmentsControlTableAdapter
        '
        Me.EquipmentsControlTableAdapter.ClearBeforeFill = True
        '
        'EquipmentsTableAdapter
        '
        Me.EquipmentsTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'EquipmentsControlList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(557, 361)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EquipmentsControlList"
        Me.Text = "Equipments Control List"
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EquipmentsControlDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EquipmentsControlBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CloneBtn As System.Windows.Forms.Button
    Friend WithEvents DeleteBtn As System.Windows.Forms.Button
    Friend WithEvents AddBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents EditBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents EquipmentsControlBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EquipmentsControlTableAdapter As MainDataSetTableAdapters.EquipmentsControlTableAdapter
    Friend WithEvents EquipmentsControlDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents EquipmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EquipmentsTableAdapter As MainDataSetTableAdapters.EquipmentsTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EquipmentsControlDataGridViewEquipmentsControlID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EquipmentsControlDataGridViewEquipmentID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents EquipmentsControlDataGridViewEmpID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
