<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmployeeList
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmployeeList))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.PayslipItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayslipItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayslipItemsTableAdapter()
        Me.DepartmentTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmployeeDataGridView = New System.Windows.Forms.DataGridView()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.TotalTextBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ActivateButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.EnterPayslipButton = New System.Windows.Forms.Button()
        Me.PayslipListButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.EmployeeDataGridEmployeeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSerial = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeDataGridPayslipCalculated = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.EmployeeDataGridEmpNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeDataGridTitleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmployeeDataGridSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeDataGridFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeDataGridDeptID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmployeeDataGridExtension = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeDataGridEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeDataGridMobile = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeDataGridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmployeeDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'PayslipItemsBindingSource
        '
        Me.PayslipItemsBindingSource.DataMember = "PayslipItems"
        Me.PayslipItemsBindingSource.DataSource = Me.MyDataSet
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(61, 4)
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'DepartmentBindingSource
        '
        Me.DepartmentBindingSource.DataMember = "Department"
        Me.DepartmentBindingSource.DataSource = Me.MyDataSet
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'PayslipItemsTableAdapter
        '
        Me.PayslipItemsTableAdapter.ClearBeforeFill = True
        '
        'DepartmentTableAdapter
        '
        Me.DepartmentTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmployeeDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(1133, 447)
        Me.SplitContainer1.SplitterDistance = 1023
        Me.SplitContainer1.TabIndex = 21
        '
        'EmployeeDataGridView
        '
        Me.EmployeeDataGridView.AllowUserToAddRows = False
        Me.EmployeeDataGridView.AllowUserToDeleteRows = False
        Me.EmployeeDataGridView.AllowUserToOrderColumns = True
        Me.EmployeeDataGridView.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.EmployeeDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.EmployeeDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EmployeeDataGridEmployeeID, Me.dgvSerial, Me.EmployeeDataGridPayslipCalculated, Me.EmployeeDataGridEmpNo, Me.EmployeeDataGridTitleID, Me.EmployeeDataGridSurname, Me.EmployeeDataGridFirstName, Me.EmployeeDataGridDeptID, Me.EmployeeDataGridExtension, Me.EmployeeDataGridEmail, Me.EmployeeDataGridMobile, Me.EmployeeDataGridActive})
        Me.EmployeeDataGridView.DataSource = Me.EmployeeBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.EmployeeDataGridView.DefaultCellStyle = DataGridViewCellStyle2
        Me.EmployeeDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmployeeDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.EmployeeDataGridView.Name = "EmployeeDataGridView"
        Me.EmployeeDataGridView.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.EmployeeDataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.EmployeeDataGridView.RowHeadersVisible = False
        Me.EmployeeDataGridView.Size = New System.Drawing.Size(1019, 443)
        Me.EmployeeDataGridView.TabIndex = 0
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.TotalTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.Label2)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ActivateButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EnterPayslipButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PayslipListButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(102, 443)
        Me.SplitContainer2.SplitterDistance = 378
        Me.SplitContainer2.TabIndex = 0
        '
        'TotalTextBox
        '
        Me.TotalTextBox.BackColor = System.Drawing.SystemColors.Info
        Me.TotalTextBox.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TotalTextBox.Location = New System.Drawing.Point(7, 297)
        Me.TotalTextBox.Name = "TotalTextBox"
        Me.TotalTextBox.ReadOnly = True
        Me.TotalTextBox.Size = New System.Drawing.Size(69, 20)
        Me.TotalTextBox.TabIndex = 36
        Me.TotalTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(4, 281)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 13)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Total Employees:"
        '
        'ActivateButton
        '
        Me.ActivateButton.Location = New System.Drawing.Point(4, 232)
        Me.ActivateButton.Name = "ActivateButton"
        Me.ActivateButton.Size = New System.Drawing.Size(95, 23)
        Me.ActivateButton.TabIndex = 12
        Me.ActivateButton.Text = "Activate"
        Me.ActivateButton.UseVisualStyleBackColor = True
        Me.ActivateButton.Visible = False
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(4, 9)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(95, 23)
        Me.AddButton.TabIndex = 7
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(4, 38)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(95, 23)
        Me.EditButton.TabIndex = 6
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'EnterPayslipButton
        '
        Me.EnterPayslipButton.Location = New System.Drawing.Point(4, 116)
        Me.EnterPayslipButton.Name = "EnterPayslipButton"
        Me.EnterPayslipButton.Size = New System.Drawing.Size(95, 23)
        Me.EnterPayslipButton.TabIndex = 4
        Me.EnterPayslipButton.Text = "Create Payslip"
        Me.EnterPayslipButton.UseVisualStyleBackColor = True
        Me.EnterPayslipButton.Visible = False
        '
        'PayslipListButton
        '
        Me.PayslipListButton.Location = New System.Drawing.Point(4, 145)
        Me.PayslipListButton.Name = "PayslipListButton"
        Me.PayslipListButton.Size = New System.Drawing.Size(95, 23)
        Me.PayslipListButton.TabIndex = 8
        Me.PayslipListButton.Text = "Payslip List"
        Me.PayslipListButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(4, 67)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(95, 23)
        Me.CloneButton.TabIndex = 11
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(4, 28)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(95, 23)
        Me.DeleteButton.TabIndex = 12
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'EmployeeDataGridEmployeeID
        '
        Me.EmployeeDataGridEmployeeID.DataPropertyName = "EmployeeID"
        Me.EmployeeDataGridEmployeeID.HeaderText = "EmployeeID"
        Me.EmployeeDataGridEmployeeID.Name = "EmployeeDataGridEmployeeID"
        Me.EmployeeDataGridEmployeeID.ReadOnly = True
        Me.EmployeeDataGridEmployeeID.Visible = False
        '
        'dgvSerial
        '
        Me.dgvSerial.HeaderText = "S/No."
        Me.dgvSerial.Name = "dgvSerial"
        Me.dgvSerial.ReadOnly = True
        Me.dgvSerial.Width = 45
        '
        'EmployeeDataGridPayslipCalculated
        '
        Me.EmployeeDataGridPayslipCalculated.HeaderText = "Payslip Calculated?"
        Me.EmployeeDataGridPayslipCalculated.Name = "EmployeeDataGridPayslipCalculated"
        Me.EmployeeDataGridPayslipCalculated.ReadOnly = True
        Me.EmployeeDataGridPayslipCalculated.Visible = False
        Me.EmployeeDataGridPayslipCalculated.Width = 120
        '
        'EmployeeDataGridEmpNo
        '
        Me.EmployeeDataGridEmpNo.DataPropertyName = "EmpNo"
        Me.EmployeeDataGridEmpNo.HeaderText = "Employee No"
        Me.EmployeeDataGridEmpNo.Name = "EmployeeDataGridEmpNo"
        Me.EmployeeDataGridEmpNo.ReadOnly = True
        Me.EmployeeDataGridEmpNo.Visible = False
        '
        'EmployeeDataGridTitleID
        '
        Me.EmployeeDataGridTitleID.DataPropertyName = "TitleID"
        Me.EmployeeDataGridTitleID.DataSource = Me.TitleBindingSource
        Me.EmployeeDataGridTitleID.DisplayMember = "Title"
        Me.EmployeeDataGridTitleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.EmployeeDataGridTitleID.HeaderText = "Title"
        Me.EmployeeDataGridTitleID.Name = "EmployeeDataGridTitleID"
        Me.EmployeeDataGridTitleID.ReadOnly = True
        Me.EmployeeDataGridTitleID.ValueMember = "TitleID"
        Me.EmployeeDataGridTitleID.Width = 40
        '
        'EmployeeDataGridSurname
        '
        Me.EmployeeDataGridSurname.DataPropertyName = "Surname"
        Me.EmployeeDataGridSurname.HeaderText = "Surname"
        Me.EmployeeDataGridSurname.Name = "EmployeeDataGridSurname"
        Me.EmployeeDataGridSurname.ReadOnly = True
        '
        'EmployeeDataGridFirstName
        '
        Me.EmployeeDataGridFirstName.DataPropertyName = "FirstName"
        Me.EmployeeDataGridFirstName.HeaderText = "First Name"
        Me.EmployeeDataGridFirstName.Name = "EmployeeDataGridFirstName"
        Me.EmployeeDataGridFirstName.ReadOnly = True
        '
        'EmployeeDataGridDeptID
        '
        Me.EmployeeDataGridDeptID.DataPropertyName = "DeptID"
        Me.EmployeeDataGridDeptID.DataSource = Me.DepartmentBindingSource
        Me.EmployeeDataGridDeptID.DisplayMember = "Department"
        Me.EmployeeDataGridDeptID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.EmployeeDataGridDeptID.HeaderText = "Department"
        Me.EmployeeDataGridDeptID.Name = "EmployeeDataGridDeptID"
        Me.EmployeeDataGridDeptID.ReadOnly = True
        Me.EmployeeDataGridDeptID.ValueMember = "DepartID"
        '
        'EmployeeDataGridExtension
        '
        Me.EmployeeDataGridExtension.DataPropertyName = "Extension"
        Me.EmployeeDataGridExtension.HeaderText = "Extension"
        Me.EmployeeDataGridExtension.Name = "EmployeeDataGridExtension"
        Me.EmployeeDataGridExtension.ReadOnly = True
        '
        'EmployeeDataGridEmail
        '
        Me.EmployeeDataGridEmail.DataPropertyName = "Email"
        Me.EmployeeDataGridEmail.HeaderText = "Email"
        Me.EmployeeDataGridEmail.Name = "EmployeeDataGridEmail"
        Me.EmployeeDataGridEmail.ReadOnly = True
        '
        'EmployeeDataGridMobile
        '
        Me.EmployeeDataGridMobile.DataPropertyName = "Mobile"
        Me.EmployeeDataGridMobile.HeaderText = "Mobile"
        Me.EmployeeDataGridMobile.Name = "EmployeeDataGridMobile"
        Me.EmployeeDataGridMobile.ReadOnly = True
        Me.EmployeeDataGridMobile.Width = 70
        '
        'EmployeeDataGridActive
        '
        Me.EmployeeDataGridActive.DataPropertyName = "Active"
        Me.EmployeeDataGridActive.HeaderText = "Active"
        Me.EmployeeDataGridActive.Name = "EmployeeDataGridActive"
        Me.EmployeeDataGridActive.ReadOnly = True
        '
        'EmployeeList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1133, 447)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmployeeList"
        Me.Text = "Pastoral leaders"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmployeeDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents PayslipItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayslipItemsTableAdapter As MainDataSetTableAdapters.PayslipItemsTableAdapter
    Friend WithEvents DepartmentTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents EmployeeDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents ActivateButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents EnterPayslipButton As System.Windows.Forms.Button
    Friend WithEvents PayslipListButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeDataGridDesignation As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents EmployeeDataGridEmployeeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSerial As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeDataGridPayslipCalculated As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents EmployeeDataGridEmpNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeDataGridTitleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents EmployeeDataGridSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeDataGridFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeDataGridDeptID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents EmployeeDataGridExtension As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeDataGridEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeDataGridMobile As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeDataGridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
