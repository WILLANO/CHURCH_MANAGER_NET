<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UsersList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UsersList))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UsersDataGridView = New System.Windows.Forms.DataGridView()
        Me.GroupBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.RoleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UsersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProjectsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UsersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter()
        Me.RoleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.RoleTableAdapter()
        Me.GroupTableAdapter = New ChurchManagement.MainDataSetTableAdapters.GroupTableAdapter()
        Me.DepartmentTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.ProjectsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter()
        Me.UsersDataGridUsersID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UsersDataGridUsrname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UsersDataGridPassword = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvLoginPoint = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UsersDataGridFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UsersDataGridSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.UsersDataGridRoleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DepartmentID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.dgvEmployeeID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.UsersDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2.SuspendLayout()
        CType(Me.UsersDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RoleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProjectsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.UsersDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(873, 416)
        Me.Panel2.TabIndex = 0
        '
        'UsersDataGridView
        '
        Me.UsersDataGridView.AllowUserToAddRows = False
        Me.UsersDataGridView.AllowUserToDeleteRows = False
        Me.UsersDataGridView.AllowUserToOrderColumns = True
        Me.UsersDataGridView.AutoGenerateColumns = False
        Me.UsersDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UsersDataGridUsersID, Me.UsersDataGridUsrname, Me.UsersDataGridPassword, Me.dgvLoginPoint, Me.UsersDataGridFirstName, Me.UsersDataGridSurname, Me.GroupID, Me.UsersDataGridRoleID, Me.DepartmentID, Me.dgvEmployeeID, Me.UsersDataGridLastUpdated})
        Me.UsersDataGridView.DataSource = Me.UsersBindingSource
        Me.UsersDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UsersDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.UsersDataGridView.Name = "UsersDataGridView"
        Me.UsersDataGridView.ReadOnly = True
        Me.UsersDataGridView.RowHeadersVisible = False
        Me.UsersDataGridView.Size = New System.Drawing.Size(869, 412)
        Me.UsersDataGridView.TabIndex = 0
        '
        'GroupBindingSource
        '
        Me.GroupBindingSource.DataMember = "Group"
        Me.GroupBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RoleBindingSource
        '
        Me.RoleBindingSource.DataMember = "Role"
        Me.RoleBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource1
        '
        Me.EmployeeBindingSource1.DataMember = "Employee"
        Me.EmployeeBindingSource1.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'UsersBindingSource
        '
        Me.UsersBindingSource.DataMember = "Users"
        Me.UsersBindingSource.DataSource = Me.MyDataSet
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 416)
        Me.Panel1.TabIndex = 0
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer1.Size = New System.Drawing.Size(94, 412)
        Me.SplitContainer1.SplitterDistance = 320
        Me.SplitContainer1.TabIndex = 0
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(7, 12)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(7, 41)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(7, 55)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.Panel2)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.Panel1)
        Me.SplitContainer2.Size = New System.Drawing.Size(975, 416)
        Me.SplitContainer2.SplitterDistance = 873
        Me.SplitContainer2.TabIndex = 28
        '
        'DepartmentBindingSource
        '
        Me.DepartmentBindingSource.DataMember = "Department"
        Me.DepartmentBindingSource.DataSource = Me.MyDataSet
        '
        'ProjectsBindingSource
        '
        Me.ProjectsBindingSource.DataMember = "Projects"
        Me.ProjectsBindingSource.DataSource = Me.MyDataSet
        '
        'UsersTableAdapter
        '
        Me.UsersTableAdapter.ClearBeforeFill = True
        '
        'RoleTableAdapter
        '
        Me.RoleTableAdapter.ClearBeforeFill = True
        '
        'GroupTableAdapter
        '
        Me.GroupTableAdapter.ClearBeforeFill = True
        '
        'DepartmentTableAdapter
        '
        Me.DepartmentTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'ProjectsTableAdapter
        '
        Me.ProjectsTableAdapter.ClearBeforeFill = True
        '
        'UsersDataGridUsersID
        '
        Me.UsersDataGridUsersID.DataPropertyName = "UsersID"
        Me.UsersDataGridUsersID.HeaderText = "UsersID"
        Me.UsersDataGridUsersID.Name = "UsersDataGridUsersID"
        Me.UsersDataGridUsersID.ReadOnly = True
        Me.UsersDataGridUsersID.Visible = False
        '
        'UsersDataGridUsrname
        '
        Me.UsersDataGridUsrname.DataPropertyName = "Username"
        Me.UsersDataGridUsrname.HeaderText = "Username"
        Me.UsersDataGridUsrname.Name = "UsersDataGridUsrname"
        Me.UsersDataGridUsrname.ReadOnly = True
        Me.UsersDataGridUsrname.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'UsersDataGridPassword
        '
        Me.UsersDataGridPassword.DataPropertyName = "Password"
        Me.UsersDataGridPassword.HeaderText = "Password"
        Me.UsersDataGridPassword.Name = "UsersDataGridPassword"
        Me.UsersDataGridPassword.ReadOnly = True
        Me.UsersDataGridPassword.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.UsersDataGridPassword.Visible = False
        Me.UsersDataGridPassword.Width = 150
        '
        'dgvLoginPoint
        '
        Me.dgvLoginPoint.DataPropertyName = "LoginPoint"
        Me.dgvLoginPoint.HeaderText = "MobileNo."
        Me.dgvLoginPoint.Name = "dgvLoginPoint"
        Me.dgvLoginPoint.ReadOnly = True
        '
        'UsersDataGridFirstName
        '
        Me.UsersDataGridFirstName.DataPropertyName = "FirstName"
        Me.UsersDataGridFirstName.HeaderText = "FirstName"
        Me.UsersDataGridFirstName.Name = "UsersDataGridFirstName"
        Me.UsersDataGridFirstName.ReadOnly = True
        Me.UsersDataGridFirstName.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'UsersDataGridSurname
        '
        Me.UsersDataGridSurname.DataPropertyName = "Surname"
        Me.UsersDataGridSurname.HeaderText = "Surname"
        Me.UsersDataGridSurname.Name = "UsersDataGridSurname"
        Me.UsersDataGridSurname.ReadOnly = True
        Me.UsersDataGridSurname.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'GroupID
        '
        Me.GroupID.DataPropertyName = "GroupID"
        Me.GroupID.DataSource = Me.GroupBindingSource
        Me.GroupID.DisplayMember = "Group"
        Me.GroupID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.GroupID.HeaderText = "Group"
        Me.GroupID.Name = "GroupID"
        Me.GroupID.ReadOnly = True
        Me.GroupID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.GroupID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.GroupID.ValueMember = "GroupID"
        Me.GroupID.Width = 150
        '
        'UsersDataGridRoleID
        '
        Me.UsersDataGridRoleID.DataPropertyName = "RoleID"
        Me.UsersDataGridRoleID.DataSource = Me.RoleBindingSource
        Me.UsersDataGridRoleID.DisplayMember = "Role"
        Me.UsersDataGridRoleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.UsersDataGridRoleID.HeaderText = "Role"
        Me.UsersDataGridRoleID.Name = "UsersDataGridRoleID"
        Me.UsersDataGridRoleID.ReadOnly = True
        Me.UsersDataGridRoleID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.UsersDataGridRoleID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.UsersDataGridRoleID.ValueMember = "RoleID"
        Me.UsersDataGridRoleID.Visible = False
        Me.UsersDataGridRoleID.Width = 130
        '
        'DepartmentID
        '
        Me.DepartmentID.DataPropertyName = "DepartmentID"
        Me.DepartmentID.DataSource = Me.EmployeeBindingSource1
        Me.DepartmentID.DisplayMember = "CompanyName"
        Me.DepartmentID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DepartmentID.HeaderText = "Department"
        Me.DepartmentID.Name = "DepartmentID"
        Me.DepartmentID.ReadOnly = True
        Me.DepartmentID.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DepartmentID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DepartmentID.ValueMember = "EmployeeID"
        Me.DepartmentID.Width = 250
        '
        'dgvEmployeeID
        '
        Me.dgvEmployeeID.DataPropertyName = "EmployeeID"
        Me.dgvEmployeeID.DataSource = Me.EmployeeBindingSource
        Me.dgvEmployeeID.DisplayMember = "Surname"
        Me.dgvEmployeeID.HeaderText = "EmployeeID"
        Me.dgvEmployeeID.Name = "dgvEmployeeID"
        Me.dgvEmployeeID.ReadOnly = True
        Me.dgvEmployeeID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvEmployeeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgvEmployeeID.ValueMember = "EmployeeID"
        Me.dgvEmployeeID.Visible = False
        '
        'UsersDataGridLastUpdated
        '
        Me.UsersDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.UsersDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.UsersDataGridLastUpdated.Name = "UsersDataGridLastUpdated"
        Me.UsersDataGridLastUpdated.ReadOnly = True
        Me.UsersDataGridLastUpdated.Visible = False
        '
        'UsersList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(975, 416)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "UsersList"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " Users List"
        Me.Panel2.ResumeLayout(False)
        CType(Me.UsersDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RoleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProjectsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents UsersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsersTableAdapter As MainDataSetTableAdapters.UsersTableAdapter
    Friend WithEvents UsersDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents RoleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents RoleTableAdapter As MainDataSetTableAdapters.RoleTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents UsersDataGridUserID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UsersDataGridUserName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UsersDataGridEmployeeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents GroupBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents GroupTableAdapter As ChurchManagement.MainDataSetTableAdapters.GroupTableAdapter
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentTableAdapter As ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents ProjectsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProjectsTableAdapter As ChurchManagement.MainDataSetTableAdapters.ProjectsTableAdapter
    Friend WithEvents EmployeeBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents UsersDataGridUsersID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UsersDataGridUsrname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UsersDataGridPassword As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvLoginPoint As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UsersDataGridFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents UsersDataGridSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents GroupID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents UsersDataGridRoleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DepartmentID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgvEmployeeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents UsersDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
