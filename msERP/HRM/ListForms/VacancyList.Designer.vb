<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VacancyList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VacancyList))
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.DelButton = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.VacancyDataGridView = New System.Windows.Forms.DataGridView()
        Me.VacancyDataGridViewVacancyID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VacancyDataGridDeptID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.VacancyDataGridViewBranchID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.BranchesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VacancyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.DepartmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VacancyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.VacancyTableAdapter()
        Me.DepartmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.BranchesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.VacancyDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VacancyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(8, 6)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 7
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(8, 35)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 8
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(8, 64)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 9
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'DelButton
        '
        Me.DelButton.Location = New System.Drawing.Point(8, 43)
        Me.DelButton.Name = "DelButton"
        Me.DelButton.Size = New System.Drawing.Size(75, 23)
        Me.DelButton.TabIndex = 10
        Me.DelButton.Text = "Delete"
        Me.DelButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.VacancyDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(644, 383)
        Me.SplitContainer1.SplitterDistance = 546
        Me.SplitContainer1.TabIndex = 11
        '
        'VacancyDataGridView
        '
        Me.VacancyDataGridView.AllowUserToAddRows = False
        Me.VacancyDataGridView.AllowUserToDeleteRows = False
        Me.VacancyDataGridView.AllowUserToOrderColumns = True
        Me.VacancyDataGridView.AutoGenerateColumns = False
        Me.VacancyDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.VacancyDataGridViewVacancyID, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn8, Me.VacancyDataGridDeptID, Me.VacancyDataGridViewBranchID, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16})
        Me.VacancyDataGridView.DataSource = Me.VacancyBindingSource
        Me.VacancyDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.VacancyDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.VacancyDataGridView.Name = "VacancyDataGridView"
        Me.VacancyDataGridView.ReadOnly = True
        Me.VacancyDataGridView.RowHeadersVisible = False
        Me.VacancyDataGridView.Size = New System.Drawing.Size(542, 379)
        Me.VacancyDataGridView.TabIndex = 0
        '
        'VacancyDataGridViewVacancyID
        '
        Me.VacancyDataGridViewVacancyID.DataPropertyName = "VacancyID"
        Me.VacancyDataGridViewVacancyID.HeaderText = "VacancyID"
        Me.VacancyDataGridViewVacancyID.Name = "VacancyDataGridViewVacancyID"
        Me.VacancyDataGridViewVacancyID.ReadOnly = True
        Me.VacancyDataGridViewVacancyID.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Position"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Position"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "VacancyNo"
        Me.DataGridViewTextBoxColumn8.HeaderText = "Vacancy No."
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'VacancyDataGridDeptID
        '
        Me.VacancyDataGridDeptID.DataPropertyName = "DeptID"
        Me.VacancyDataGridDeptID.DataSource = Me.DepartmentBindingSource
        Me.VacancyDataGridDeptID.DisplayMember = "Department"
        Me.VacancyDataGridDeptID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.VacancyDataGridDeptID.HeaderText = "Departments"
        Me.VacancyDataGridDeptID.Name = "VacancyDataGridDeptID"
        Me.VacancyDataGridDeptID.ReadOnly = True
        Me.VacancyDataGridDeptID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyDataGridDeptID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VacancyDataGridDeptID.ValueMember = "DepartID"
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
        'VacancyDataGridViewBranchID
        '
        Me.VacancyDataGridViewBranchID.DataPropertyName = "BranchID"
        Me.VacancyDataGridViewBranchID.DataSource = Me.BranchesBindingSource
        Me.VacancyDataGridViewBranchID.DisplayMember = "Branch"
        Me.VacancyDataGridViewBranchID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.VacancyDataGridViewBranchID.HeaderText = "Branch"
        Me.VacancyDataGridViewBranchID.Name = "VacancyDataGridViewBranchID"
        Me.VacancyDataGridViewBranchID.ReadOnly = True
        Me.VacancyDataGridViewBranchID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyDataGridViewBranchID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VacancyDataGridViewBranchID.ValueMember = "BranchID"
        '
        'BranchesBindingSource
        '
        Me.BranchesBindingSource.DataMember = "Branches"
        Me.BranchesBindingSource.DataSource = Me.MyDataset
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "Pax"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Pax"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "AppStartDate"
        Me.DataGridViewTextBoxColumn12.HeaderText = "App Start Date"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "AppEndDate"
        Me.DataGridViewTextBoxColumn13.HeaderText = "App End Date"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "InterviewsDate"
        Me.DataGridViewTextBoxColumn14.HeaderText = "Interviews Date"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn15.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn16.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        Me.DataGridViewTextBoxColumn16.Visible = False
        '
        'VacancyBindingSource
        '
        Me.VacancyBindingSource.DataMember = "Vacancy"
        Me.VacancyBindingSource.DataSource = Me.MyDataset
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DelButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(90, 379)
        Me.SplitContainer2.SplitterDistance = 299
        Me.SplitContainer2.TabIndex = 0
        '
        'DepartmentsBindingSource
        '
        Me.DepartmentsBindingSource.DataMember = "Department"
        Me.DepartmentsBindingSource.DataSource = Me.MyDataset
        '
        'VacancyTableAdapter
        '
        Me.VacancyTableAdapter.ClearBeforeFill = True
        '
        'DepartmentsTableAdapter
        '
        Me.DepartmentsTableAdapter.ClearBeforeFill = True
        '
        'BranchesTableAdapter
        '
        Me.BranchesTableAdapter.ClearBeforeFill = True
        '
        'VacancyList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(644, 383)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "VacancyList"
        Me.Text = " Vacancies"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.VacancyDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VacancyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DelButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VacancyDataGridViewDepartmentID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents VacancyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents VacancyTableAdapter As MainDataSetTableAdapters.VacancyTableAdapter
    Friend WithEvents VacancyDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DepartmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentsTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents BranchesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BranchesTableAdapter As MainDataSetTableAdapters.BranchesTableAdapter
    Friend WithEvents VacancyDataGridViewVacancyID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VacancyDataGridDeptID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents VacancyDataGridViewBranchID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
