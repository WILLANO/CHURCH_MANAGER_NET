<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpDependantList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpDependantList))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmpDependantBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpDependantTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDependantTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmpDependantDataGridView = New System.Windows.Forms.DataGridView()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DelButton = New System.Windows.Forms.Button()
        Me.EmpDependantDataGridEmpDependantID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpDependantDataGridFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpDependantDataGridSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpDependantDataGridOtherNames = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpDependantDataGridDateOfBirth = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpDependantDataGridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.EmpDependantDataGridEmployeeID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmpDependantDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmpDependantDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmpDependantBindingSource
        '
        Me.EmpDependantBindingSource.DataMember = "EmpDependant"
        Me.EmpDependantBindingSource.DataSource = Me.MyDataSet
        '
        'EmpDependantTableAdapter
        '
        Me.EmpDependantTableAdapter.ClearBeforeFill = True
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpDependantDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(827, 627)
        Me.SplitContainer1.SplitterDistance = 737
        Me.SplitContainer1.TabIndex = 21
        '
        'EmpDependantDataGridView
        '
        Me.EmpDependantDataGridView.AllowUserToAddRows = False
        Me.EmpDependantDataGridView.AllowUserToDeleteRows = False
        Me.EmpDependantDataGridView.AllowUserToOrderColumns = True
        Me.EmpDependantDataGridView.AutoGenerateColumns = False
        Me.EmpDependantDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EmpDependantDataGridEmpDependantID, Me.EmpDependantDataGridFirstName, Me.EmpDependantDataGridSurname, Me.EmpDependantDataGridOtherNames, Me.EmpDependantDataGridDateOfBirth, Me.EmpDependantDataGridActive, Me.EmpDependantDataGridEmployeeID, Me.EmpDependantDataGridLastUpdated})
        Me.EmpDependantDataGridView.DataSource = Me.EmpDependantBindingSource
        Me.EmpDependantDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmpDependantDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.EmpDependantDataGridView.Name = "EmpDependantDataGridView"
        Me.EmpDependantDataGridView.ReadOnly = True
        Me.EmpDependantDataGridView.RowHeadersVisible = False
        Me.EmpDependantDataGridView.Size = New System.Drawing.Size(733, 623)
        Me.EmpDependantDataGridView.TabIndex = 0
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
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DelButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 623)
        Me.SplitContainer2.SplitterDistance = 554
        Me.SplitContainer2.TabIndex = 0
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(4, 6)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 9
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(4, 35)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 8
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DelButton
        '
        Me.DelButton.Location = New System.Drawing.Point(4, 8)
        Me.DelButton.Name = "DelButton"
        Me.DelButton.Size = New System.Drawing.Size(75, 23)
        Me.DelButton.TabIndex = 5
        Me.DelButton.Text = "Delete"
        Me.DelButton.UseVisualStyleBackColor = True
        '
        'EmpDependantDataGridEmpDependantID
        '
        Me.EmpDependantDataGridEmpDependantID.DataPropertyName = "EmpDependantID"
        Me.EmpDependantDataGridEmpDependantID.HeaderText = "EmpDependantID"
        Me.EmpDependantDataGridEmpDependantID.Name = "EmpDependantDataGridEmpDependantID"
        Me.EmpDependantDataGridEmpDependantID.ReadOnly = True
        Me.EmpDependantDataGridEmpDependantID.Visible = False
        '
        'EmpDependantDataGridFirstName
        '
        Me.EmpDependantDataGridFirstName.DataPropertyName = "FirstName"
        Me.EmpDependantDataGridFirstName.HeaderText = "First Name"
        Me.EmpDependantDataGridFirstName.Name = "EmpDependantDataGridFirstName"
        Me.EmpDependantDataGridFirstName.ReadOnly = True
        '
        'EmpDependantDataGridSurname
        '
        Me.EmpDependantDataGridSurname.DataPropertyName = "Surname"
        Me.EmpDependantDataGridSurname.HeaderText = "Surname"
        Me.EmpDependantDataGridSurname.Name = "EmpDependantDataGridSurname"
        Me.EmpDependantDataGridSurname.ReadOnly = True
        '
        'EmpDependantDataGridOtherNames
        '
        Me.EmpDependantDataGridOtherNames.DataPropertyName = "OtherNames"
        Me.EmpDependantDataGridOtherNames.HeaderText = "Other Names"
        Me.EmpDependantDataGridOtherNames.Name = "EmpDependantDataGridOtherNames"
        Me.EmpDependantDataGridOtherNames.ReadOnly = True
        '
        'EmpDependantDataGridDateOfBirth
        '
        Me.EmpDependantDataGridDateOfBirth.DataPropertyName = "DateOfBirth"
        DataGridViewCellStyle1.Format = "d"
        Me.EmpDependantDataGridDateOfBirth.DefaultCellStyle = DataGridViewCellStyle1
        Me.EmpDependantDataGridDateOfBirth.HeaderText = "Date of Birth"
        Me.EmpDependantDataGridDateOfBirth.Name = "EmpDependantDataGridDateOfBirth"
        Me.EmpDependantDataGridDateOfBirth.ReadOnly = True
        '
        'EmpDependantDataGridActive
        '
        Me.EmpDependantDataGridActive.DataPropertyName = "Active"
        Me.EmpDependantDataGridActive.HeaderText = "Active"
        Me.EmpDependantDataGridActive.Name = "EmpDependantDataGridActive"
        Me.EmpDependantDataGridActive.ReadOnly = True
        '
        'EmpDependantDataGridEmployeeID
        '
        Me.EmpDependantDataGridEmployeeID.DataPropertyName = "EmployeeID"
        Me.EmpDependantDataGridEmployeeID.DataSource = Me.EmployeeBindingSource
        Me.EmpDependantDataGridEmployeeID.DisplayMember = "Surname"
        Me.EmpDependantDataGridEmployeeID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.EmpDependantDataGridEmployeeID.HeaderText = "Employee"
        Me.EmpDependantDataGridEmployeeID.Name = "EmpDependantDataGridEmployeeID"
        Me.EmpDependantDataGridEmployeeID.ReadOnly = True
        Me.EmpDependantDataGridEmployeeID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.EmpDependantDataGridEmployeeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.EmpDependantDataGridEmployeeID.ValueMember = "EmployeeID"
        '
        'EmpDependantDataGridLastUpdated
        '
        Me.EmpDependantDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.EmpDependantDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.EmpDependantDataGridLastUpdated.Name = "EmpDependantDataGridLastUpdated"
        Me.EmpDependantDataGridLastUpdated.ReadOnly = True
        Me.EmpDependantDataGridLastUpdated.Visible = False
        '
        'EmpDependantList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(827, 627)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpDependantList"
        Me.Text = "Dependant List"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpDependantBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmpDependantDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpDependantBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpDependantTableAdapter As MainDataSetTableAdapters.EmpDependantTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents EmpDependantDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents DelButton As System.Windows.Forms.Button
    Friend WithEvents EmpDependantDataGridEmpDependantID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpDependantDataGridFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpDependantDataGridSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpDependantDataGridOtherNames As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpDependantDataGridDateOfBirth As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpDependantDataGridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents EmpDependantDataGridEmployeeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents EmpDependantDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
