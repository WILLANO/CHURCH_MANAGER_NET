<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EquipmentList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EquipmentList))
        Me.CloneBtn = New System.Windows.Forms.Button()
        Me.DeleteBtn = New System.Windows.Forms.Button()
        Me.AddBtn = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.EditBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EquipmentsDataGridView = New System.Windows.Forms.DataGridView()
        Me.EquipmentsDataGridViewEquipmentID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EquipmentDataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EquipmentsDataGridViewDeptID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EquipmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DepartmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EquipmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EquipmentsTableAdapter()
        Me.DepartmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.AllocateButton = New System.Windows.Forms.Button()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EquipmentsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.AllocateButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddBtn)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 262)
        Me.SplitContainer2.SplitterDistance = 191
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EquipmentsDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(733, 266)
        Me.SplitContainer1.SplitterDistance = 643
        Me.SplitContainer1.TabIndex = 3
        '
        'EquipmentsDataGridView
        '
        Me.EquipmentsDataGridView.AllowUserToAddRows = False
        Me.EquipmentsDataGridView.AllowUserToDeleteRows = False
        Me.EquipmentsDataGridView.AllowUserToOrderColumns = True
        Me.EquipmentsDataGridView.AutoGenerateColumns = False
        Me.EquipmentsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EquipmentsDataGridViewEquipmentID, Me.EquipmentDataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.EquipmentsDataGridViewDeptID, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8})
        Me.EquipmentsDataGridView.DataSource = Me.EquipmentsBindingSource
        Me.EquipmentsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EquipmentsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.EquipmentsDataGridView.Name = "EquipmentsDataGridView"
        Me.EquipmentsDataGridView.ReadOnly = True
        Me.EquipmentsDataGridView.RowHeadersVisible = False
        Me.EquipmentsDataGridView.Size = New System.Drawing.Size(639, 262)
        Me.EquipmentsDataGridView.TabIndex = 0
        '
        'EquipmentsDataGridViewEquipmentID
        '
        Me.EquipmentsDataGridViewEquipmentID.DataPropertyName = "EquipmentID"
        Me.EquipmentsDataGridViewEquipmentID.HeaderText = "EquipmentID"
        Me.EquipmentsDataGridViewEquipmentID.Name = "EquipmentsDataGridViewEquipmentID"
        Me.EquipmentsDataGridViewEquipmentID.ReadOnly = True
        Me.EquipmentsDataGridViewEquipmentID.Visible = False
        '
        'EquipmentDataGridViewTextBoxColumn2
        '
        Me.EquipmentDataGridViewTextBoxColumn2.DataPropertyName = "Equipment"
        Me.EquipmentDataGridViewTextBoxColumn2.HeaderText = "Equipment"
        Me.EquipmentDataGridViewTextBoxColumn2.Name = "EquipmentDataGridViewTextBoxColumn2"
        Me.EquipmentDataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Model"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Model"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "SerialNo"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Serial No"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'EquipmentsDataGridViewDeptID
        '
        Me.EquipmentsDataGridViewDeptID.DataPropertyName = "DeptID"
        Me.EquipmentsDataGridViewDeptID.DataSource = Me.DepartmentBindingSource
        Me.EquipmentsDataGridViewDeptID.DisplayMember = "Department"
        Me.EquipmentsDataGridViewDeptID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.EquipmentsDataGridViewDeptID.HeaderText = "Department"
        Me.EquipmentsDataGridViewDeptID.Name = "EquipmentsDataGridViewDeptID"
        Me.EquipmentsDataGridViewDeptID.ReadOnly = True
        Me.EquipmentsDataGridViewDeptID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.EquipmentsDataGridViewDeptID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.EquipmentsDataGridViewDeptID.ValueMember = "DepartID"
        '
        'DepartmentBindingSource
        '
        Me.DepartmentBindingSource.DataMember = "Department"
        Me.DepartmentBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "DateAquired"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Date Aquired"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn7.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn8.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        Me.DataGridViewTextBoxColumn8.Visible = False
        '
        'EquipmentsBindingSource
        '
        Me.EquipmentsBindingSource.DataMember = "Equipments"
        Me.EquipmentsBindingSource.DataSource = Me.MyDataset
        '
        'DepartmentsBindingSource
        '
        Me.DepartmentsBindingSource.DataMember = "Department"
        Me.DepartmentsBindingSource.DataSource = Me.MyDataset
        '
        'EquipmentsTableAdapter
        '
        Me.EquipmentsTableAdapter.ClearBeforeFill = True
        '
        'DepartmentsTableAdapter
        '
        Me.DepartmentsTableAdapter.ClearBeforeFill = True
        '
        'AllocateButton
        '
        Me.AllocateButton.Location = New System.Drawing.Point(5, 141)
        Me.AllocateButton.Name = "AllocateButton"
        Me.AllocateButton.Size = New System.Drawing.Size(75, 23)
        Me.AllocateButton.TabIndex = 4
        Me.AllocateButton.Text = "Allocate"
        Me.AllocateButton.UseVisualStyleBackColor = True
        '
        'EquipmentList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(733, 266)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EquipmentList"
        Me.Text = "Equipments List"
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EquipmentsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CloneBtn As System.Windows.Forms.Button
    Friend WithEvents DeleteBtn As System.Windows.Forms.Button
    Friend WithEvents AddBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents EditBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents EquipmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EquipmentsTableAdapter As MainDataSetTableAdapters.EquipmentsTableAdapter
    Friend WithEvents EquipmentsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DepartmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentsTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents EquipmentsDataGridViewEquipmentID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EquipmentDataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EquipmentsDataGridViewDeptID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AllocateButton As System.Windows.Forms.Button
End Class
