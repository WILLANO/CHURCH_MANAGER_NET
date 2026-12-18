<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AssignmentsControlList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AssignmentsControlList))
        Me.CloneBtn = New System.Windows.Forms.Button()
        Me.EditBtn = New System.Windows.Forms.Button()
        Me.Closebtn = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AddBtn = New System.Windows.Forms.Button()
        Me.DeleteBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AssignmentsControlDataGridView = New System.Windows.Forms.DataGridView()
        Me.AssignmentsControlDataGridViewAssmentControlID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AssignmentsControlDataGridViewEmpID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.AssignmentsControlDataGridViewAssmntID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AssignmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AssignmentsControlBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AssignmentsControlTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentsControlTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.AssignmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentsTableAdapter()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.AssignmentsControlDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentsControlBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'EditBtn
        '
        Me.EditBtn.Location = New System.Drawing.Point(5, 35)
        Me.EditBtn.Name = "EditBtn"
        Me.EditBtn.Size = New System.Drawing.Size(75, 23)
        Me.EditBtn.TabIndex = 2
        Me.EditBtn.Text = "Edit"
        Me.EditBtn.UseVisualStyleBackColor = True
        '
        'Closebtn
        '
        Me.Closebtn.Location = New System.Drawing.Point(5, 36)
        Me.Closebtn.Name = "Closebtn"
        Me.Closebtn.Size = New System.Drawing.Size(75, 23)
        Me.Closebtn.TabIndex = 1
        Me.Closebtn.Text = "Close"
        Me.Closebtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel2.Controls.Add(Me.Closebtn)
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 262)
        Me.SplitContainer2.SplitterDistance = 191
        Me.SplitContainer2.TabIndex = 0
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
        'DeleteBtn
        '
        Me.DeleteBtn.Location = New System.Drawing.Point(5, 7)
        Me.DeleteBtn.Name = "DeleteBtn"
        Me.DeleteBtn.Size = New System.Drawing.Size(75, 23)
        Me.DeleteBtn.TabIndex = 0
        Me.DeleteBtn.Text = "Delete"
        Me.DeleteBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssignmentsControlDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(541, 266)
        Me.SplitContainer1.SplitterDistance = 451
        Me.SplitContainer1.TabIndex = 2
        '
        'AssignmentsControlDataGridView
        '
        Me.AssignmentsControlDataGridView.AllowUserToAddRows = False
        Me.AssignmentsControlDataGridView.AllowUserToDeleteRows = False
        Me.AssignmentsControlDataGridView.AllowUserToOrderColumns = True
        Me.AssignmentsControlDataGridView.AutoGenerateColumns = False
        Me.AssignmentsControlDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.AssignmentsControlDataGridViewAssmentControlID, Me.AssignmentsControlDataGridViewEmpID, Me.AssignmentsControlDataGridViewAssmntID, Me.DataGridViewTextBoxColumn7})
        Me.AssignmentsControlDataGridView.DataSource = Me.AssignmentsControlBindingSource
        Me.AssignmentsControlDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AssignmentsControlDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.AssignmentsControlDataGridView.Name = "AssignmentsControlDataGridView"
        Me.AssignmentsControlDataGridView.ReadOnly = True
        Me.AssignmentsControlDataGridView.RowHeadersVisible = False
        Me.AssignmentsControlDataGridView.Size = New System.Drawing.Size(447, 262)
        Me.AssignmentsControlDataGridView.TabIndex = 0
        '
        'AssignmentsControlDataGridViewAssmentControlID
        '
        Me.AssignmentsControlDataGridViewAssmentControlID.DataPropertyName = "AssmentControlID"
        Me.AssignmentsControlDataGridViewAssmentControlID.HeaderText = "AssmentControlID"
        Me.AssignmentsControlDataGridViewAssmentControlID.Name = "AssignmentsControlDataGridViewAssmentControlID"
        Me.AssignmentsControlDataGridViewAssmentControlID.ReadOnly = True
        Me.AssignmentsControlDataGridViewAssmentControlID.Visible = False
        '
        'AssignmentsControlDataGridViewEmpID
        '
        Me.AssignmentsControlDataGridViewEmpID.DataPropertyName = "EmpID"
        Me.AssignmentsControlDataGridViewEmpID.DataSource = Me.EmployeeBindingSource
        Me.AssignmentsControlDataGridViewEmpID.DisplayMember = "Surname"
        Me.AssignmentsControlDataGridViewEmpID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.AssignmentsControlDataGridViewEmpID.HeaderText = "Employee"
        Me.AssignmentsControlDataGridViewEmpID.Name = "AssignmentsControlDataGridViewEmpID"
        Me.AssignmentsControlDataGridViewEmpID.ReadOnly = True
        Me.AssignmentsControlDataGridViewEmpID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AssignmentsControlDataGridViewEmpID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.AssignmentsControlDataGridViewEmpID.ValueMember = "EmployeeID"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AssignmentsControlDataGridViewAssmntID
        '
        Me.AssignmentsControlDataGridViewAssmntID.DataPropertyName = "AssmntID"
        Me.AssignmentsControlDataGridViewAssmntID.DataSource = Me.AssignmentsBindingSource
        Me.AssignmentsControlDataGridViewAssmntID.DisplayMember = "Assmnt"
        Me.AssignmentsControlDataGridViewAssmntID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.AssignmentsControlDataGridViewAssmntID.HeaderText = "Assignment"
        Me.AssignmentsControlDataGridViewAssmntID.Name = "AssignmentsControlDataGridViewAssmntID"
        Me.AssignmentsControlDataGridViewAssmntID.ReadOnly = True
        Me.AssignmentsControlDataGridViewAssmntID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AssignmentsControlDataGridViewAssmntID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.AssignmentsControlDataGridViewAssmntID.ValueMember = "AssignmentID"
        '
        'AssignmentsBindingSource
        '
        Me.AssignmentsBindingSource.DataMember = "Assignments"
        Me.AssignmentsBindingSource.DataSource = Me.MyDataset
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn7.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        Me.DataGridViewTextBoxColumn7.Visible = False
        '
        'AssignmentsControlBindingSource
        '
        Me.AssignmentsControlBindingSource.DataMember = "AssignmentsControl"
        Me.AssignmentsControlBindingSource.DataSource = Me.MyDataset
        '
        'AssignmentsControlTableAdapter
        '
        Me.AssignmentsControlTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'AssignmentsTableAdapter
        '
        Me.AssignmentsTableAdapter.ClearBeforeFill = True
        '
        'AssignmentsControlList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(541, 266)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AssignmentsControlList"
        Me.Text = "Assignments Control List"
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.AssignmentsControlDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentsControlBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CloneBtn As System.Windows.Forms.Button
    Friend WithEvents EditBtn As System.Windows.Forms.Button
    Friend WithEvents Closebtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents AddBtn As System.Windows.Forms.Button
    Friend WithEvents DeleteBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents DataGridViewTextBoxColumn1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents MyDataset As MainDataset
    Friend WithEvents AssignmentsControlDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AssignmentsControlBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsControlTableAdapter As MainDatasetTableAdapters.AssignmentsControlTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDatasetTableAdapters.EmployeeTableAdapter
    Friend WithEvents AssignmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsTableAdapter As MainDatasetTableAdapters.AssignmentsTableAdapter
    Friend WithEvents AssignmentsControlDataGridViewAssmentControlID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AssignmentsControlDataGridViewEmpID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents AssignmentsControlDataGridViewAssmntID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
