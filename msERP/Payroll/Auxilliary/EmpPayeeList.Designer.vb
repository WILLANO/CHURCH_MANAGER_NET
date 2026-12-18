<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpPayeeList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpPayeeList))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmpPayeeDataGridView = New System.Windows.Forms.DataGridView()
        Me.EmpPayeeDataGridEmpPayeeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridEmpPayee = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridPOBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridPostalCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridBuilding = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridStreet = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridTel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpPayeeDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmpPayeeDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "Employee"
        Me.EmpPayeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPayeeTableAdapter
        '
        Me.EmpPayeeTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpPayeeDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(715, 475)
        Me.SplitContainer1.SplitterDistance = 625
        Me.SplitContainer1.TabIndex = 21
        '
        'EmpPayeeDataGridView
        '
        Me.EmpPayeeDataGridView.AllowUserToAddRows = False
        Me.EmpPayeeDataGridView.AllowUserToDeleteRows = False
        Me.EmpPayeeDataGridView.AllowUserToOrderColumns = True
        Me.EmpPayeeDataGridView.AutoGenerateColumns = False
        Me.EmpPayeeDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EmpPayeeDataGridEmpPayeeID, Me.EmpPayeeDataGridEmpPayee, Me.EmpPayeeDataGridPOBox, Me.EmpPayeeDataGridPostalCode, Me.EmpPayeeDataGridBuilding, Me.EmpPayeeDataGridStreet, Me.EmpPayeeDataGridTel, Me.EmpPayeeDataGridEmail, Me.EmpPayeeDataGridLastUpdated})
        Me.EmpPayeeDataGridView.DataSource = Me.EmpPayeeBindingSource
        Me.EmpPayeeDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmpPayeeDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.EmpPayeeDataGridView.Name = "EmpPayeeDataGridView"
        Me.EmpPayeeDataGridView.ReadOnly = True
        Me.EmpPayeeDataGridView.RowHeadersVisible = False
        Me.EmpPayeeDataGridView.Size = New System.Drawing.Size(621, 471)
        Me.EmpPayeeDataGridView.TabIndex = 0
        '
        'EmpPayeeDataGridEmpPayeeID
        '
        Me.EmpPayeeDataGridEmpPayeeID.DataPropertyName = "EmployeeID"
        Me.EmpPayeeDataGridEmpPayeeID.HeaderText = "EmpPayeeID"
        Me.EmpPayeeDataGridEmpPayeeID.Name = "EmpPayeeDataGridEmpPayeeID"
        Me.EmpPayeeDataGridEmpPayeeID.ReadOnly = True
        Me.EmpPayeeDataGridEmpPayeeID.Visible = False
        '
        'EmpPayeeDataGridEmpPayee
        '
        Me.EmpPayeeDataGridEmpPayee.DataPropertyName = "Surname"
        Me.EmpPayeeDataGridEmpPayee.HeaderText = "Payee"
        Me.EmpPayeeDataGridEmpPayee.Name = "EmpPayeeDataGridEmpPayee"
        Me.EmpPayeeDataGridEmpPayee.ReadOnly = True
        '
        'EmpPayeeDataGridPOBox
        '
        Me.EmpPayeeDataGridPOBox.DataPropertyName = "POBox"
        Me.EmpPayeeDataGridPOBox.HeaderText = "PO Box"
        Me.EmpPayeeDataGridPOBox.Name = "EmpPayeeDataGridPOBox"
        Me.EmpPayeeDataGridPOBox.ReadOnly = True
        '
        'EmpPayeeDataGridPostalCode
        '
        Me.EmpPayeeDataGridPostalCode.DataPropertyName = "PostalCode"
        Me.EmpPayeeDataGridPostalCode.HeaderText = "Postal Code"
        Me.EmpPayeeDataGridPostalCode.Name = "EmpPayeeDataGridPostalCode"
        Me.EmpPayeeDataGridPostalCode.ReadOnly = True
        '
        'EmpPayeeDataGridBuilding
        '
        Me.EmpPayeeDataGridBuilding.DataPropertyName = "Building"
        Me.EmpPayeeDataGridBuilding.HeaderText = "Building"
        Me.EmpPayeeDataGridBuilding.Name = "EmpPayeeDataGridBuilding"
        Me.EmpPayeeDataGridBuilding.ReadOnly = True
        '
        'EmpPayeeDataGridStreet
        '
        Me.EmpPayeeDataGridStreet.DataPropertyName = "Street"
        Me.EmpPayeeDataGridStreet.HeaderText = "Street"
        Me.EmpPayeeDataGridStreet.Name = "EmpPayeeDataGridStreet"
        Me.EmpPayeeDataGridStreet.ReadOnly = True
        '
        'EmpPayeeDataGridTel
        '
        Me.EmpPayeeDataGridTel.DataPropertyName = "Tel"
        Me.EmpPayeeDataGridTel.HeaderText = "Tel"
        Me.EmpPayeeDataGridTel.Name = "EmpPayeeDataGridTel"
        Me.EmpPayeeDataGridTel.ReadOnly = True
        '
        'EmpPayeeDataGridEmail
        '
        Me.EmpPayeeDataGridEmail.DataPropertyName = "Email"
        Me.EmpPayeeDataGridEmail.HeaderText = "Email"
        Me.EmpPayeeDataGridEmail.Name = "EmpPayeeDataGridEmail"
        Me.EmpPayeeDataGridEmail.ReadOnly = True
        '
        'EmpPayeeDataGridLastUpdated
        '
        Me.EmpPayeeDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.EmpPayeeDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.EmpPayeeDataGridLastUpdated.Name = "EmpPayeeDataGridLastUpdated"
        Me.EmpPayeeDataGridLastUpdated.ReadOnly = True
        Me.EmpPayeeDataGridLastUpdated.Visible = False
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 471)
        Me.SplitContainer2.SplitterDistance = 402
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(4, 64)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 4
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(4, 6)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 1
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(4, 35)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 2
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(4, 11)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 3
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'EmpPayeeList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(715, 475)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpPayeeList"
        Me.Text = " Payee List"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmpPayeeDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents EmpPayeeDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpPayeeDataGridEmpPayeeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridEmpPayee As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridPOBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridPostalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridBuilding As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridStreet As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridTel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmpPayeeDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
