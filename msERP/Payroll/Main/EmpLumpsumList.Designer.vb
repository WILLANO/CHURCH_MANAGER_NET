<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpLumpsumList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpLumpsumList))
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.EmpLumpsumDataGridView = New System.Windows.Forms.DataGridView()
        Me.LumpsumIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.GratuityDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LeaveDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LeaveDaysDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NoticeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CompensationDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BalanceDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TotalDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BasicPayDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DaysPMDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RatePDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PAYEDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PAYEPaidDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AdvancePaidDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ClosedContractDataGridViewCheckBoxColumn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ClosedDataGridViewCheckBoxColumn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.GratuityMonthsDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StartDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EndDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LumpsumDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastUpdatedDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmpLumpsumBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmpLumpsumTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLumpsumTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.EmpLumpsumDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLumpsumBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(8, 13)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(8, 7)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(8, 65)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(93, 420)
        Me.SplitContainer2.SplitterDistance = 357
        Me.SplitContainer2.TabIndex = 0
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(8, 36)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Details"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'EmpLumpsumDataGridView
        '
        Me.EmpLumpsumDataGridView.AllowUserToAddRows = False
        Me.EmpLumpsumDataGridView.AllowUserToDeleteRows = False
        Me.EmpLumpsumDataGridView.AllowUserToOrderColumns = True
        Me.EmpLumpsumDataGridView.AutoGenerateColumns = False
        Me.EmpLumpsumDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LumpsumIDDataGridViewTextBoxColumn, Me.EmployeeIDDataGridViewTextBoxColumn, Me.GratuityDataGridViewTextBoxColumn, Me.LeaveDataGridViewTextBoxColumn, Me.LeaveDaysDataGridViewTextBoxColumn, Me.NoticeDataGridViewTextBoxColumn, Me.CompensationDataGridViewTextBoxColumn, Me.BalanceDataGridViewTextBoxColumn, Me.TotalDataGridViewTextBoxColumn, Me.BasicPayDataGridViewTextBoxColumn, Me.DaysPMDataGridViewTextBoxColumn, Me.RatePDDataGridViewTextBoxColumn, Me.PAYEDataGridViewTextBoxColumn, Me.PAYEPaidDataGridViewTextBoxColumn, Me.AdvancePaidDataGridViewTextBoxColumn, Me.ClosedContractDataGridViewCheckBoxColumn, Me.ClosedDataGridViewCheckBoxColumn, Me.GratuityMonthsDataGridViewTextBoxColumn, Me.StartDateDataGridViewTextBoxColumn, Me.EndDateDataGridViewTextBoxColumn, Me.LumpsumDateDataGridViewTextBoxColumn, Me.LastUpdatedDataGridViewTextBoxColumn})
        Me.EmpLumpsumDataGridView.DataSource = Me.EmpLumpsumBindingSource
        Me.EmpLumpsumDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmpLumpsumDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.EmpLumpsumDataGridView.Name = "EmpLumpsumDataGridView"
        Me.EmpLumpsumDataGridView.ReadOnly = True
        Me.EmpLumpsumDataGridView.RowHeadersVisible = False
        Me.EmpLumpsumDataGridView.Size = New System.Drawing.Size(615, 420)
        Me.EmpLumpsumDataGridView.TabIndex = 0
        '
        'LumpsumIDDataGridViewTextBoxColumn
        '
        Me.LumpsumIDDataGridViewTextBoxColumn.DataPropertyName = "LumpsumID"
        Me.LumpsumIDDataGridViewTextBoxColumn.HeaderText = "LumpsumID"
        Me.LumpsumIDDataGridViewTextBoxColumn.Name = "LumpsumIDDataGridViewTextBoxColumn"
        Me.LumpsumIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.LumpsumIDDataGridViewTextBoxColumn.Visible = False
        '
        'EmployeeIDDataGridViewTextBoxColumn
        '
        Me.EmployeeIDDataGridViewTextBoxColumn.DataPropertyName = "EmployeeID"
        Me.EmployeeIDDataGridViewTextBoxColumn.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDDataGridViewTextBoxColumn.DisplayMember = "Surname"
        Me.EmployeeIDDataGridViewTextBoxColumn.HeaderText = "EmployeeID"
        Me.EmployeeIDDataGridViewTextBoxColumn.Name = "EmployeeIDDataGridViewTextBoxColumn"
        Me.EmployeeIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.EmployeeIDDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.EmployeeIDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.EmployeeIDDataGridViewTextBoxColumn.ValueMember = "EmployeeID"
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GratuityDataGridViewTextBoxColumn
        '
        Me.GratuityDataGridViewTextBoxColumn.DataPropertyName = "Gratuity"
        Me.GratuityDataGridViewTextBoxColumn.HeaderText = "Gratuity"
        Me.GratuityDataGridViewTextBoxColumn.Name = "GratuityDataGridViewTextBoxColumn"
        Me.GratuityDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LeaveDataGridViewTextBoxColumn
        '
        Me.LeaveDataGridViewTextBoxColumn.DataPropertyName = "Leave"
        Me.LeaveDataGridViewTextBoxColumn.HeaderText = "Leave"
        Me.LeaveDataGridViewTextBoxColumn.Name = "LeaveDataGridViewTextBoxColumn"
        Me.LeaveDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LeaveDaysDataGridViewTextBoxColumn
        '
        Me.LeaveDaysDataGridViewTextBoxColumn.DataPropertyName = "LeaveDays"
        Me.LeaveDaysDataGridViewTextBoxColumn.HeaderText = "LeaveDays"
        Me.LeaveDaysDataGridViewTextBoxColumn.Name = "LeaveDaysDataGridViewTextBoxColumn"
        Me.LeaveDaysDataGridViewTextBoxColumn.ReadOnly = True
        '
        'NoticeDataGridViewTextBoxColumn
        '
        Me.NoticeDataGridViewTextBoxColumn.DataPropertyName = "Notice"
        Me.NoticeDataGridViewTextBoxColumn.HeaderText = "Notice"
        Me.NoticeDataGridViewTextBoxColumn.Name = "NoticeDataGridViewTextBoxColumn"
        Me.NoticeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'CompensationDataGridViewTextBoxColumn
        '
        Me.CompensationDataGridViewTextBoxColumn.DataPropertyName = "Compensation"
        Me.CompensationDataGridViewTextBoxColumn.HeaderText = "Compensation"
        Me.CompensationDataGridViewTextBoxColumn.Name = "CompensationDataGridViewTextBoxColumn"
        Me.CompensationDataGridViewTextBoxColumn.ReadOnly = True
        '
        'BalanceDataGridViewTextBoxColumn
        '
        Me.BalanceDataGridViewTextBoxColumn.DataPropertyName = "Balance"
        Me.BalanceDataGridViewTextBoxColumn.HeaderText = "Balance"
        Me.BalanceDataGridViewTextBoxColumn.Name = "BalanceDataGridViewTextBoxColumn"
        Me.BalanceDataGridViewTextBoxColumn.ReadOnly = True
        '
        'TotalDataGridViewTextBoxColumn
        '
        Me.TotalDataGridViewTextBoxColumn.DataPropertyName = "Total"
        Me.TotalDataGridViewTextBoxColumn.HeaderText = "Total"
        Me.TotalDataGridViewTextBoxColumn.Name = "TotalDataGridViewTextBoxColumn"
        Me.TotalDataGridViewTextBoxColumn.ReadOnly = True
        '
        'BasicPayDataGridViewTextBoxColumn
        '
        Me.BasicPayDataGridViewTextBoxColumn.DataPropertyName = "BasicPay"
        Me.BasicPayDataGridViewTextBoxColumn.HeaderText = "BasicPay"
        Me.BasicPayDataGridViewTextBoxColumn.Name = "BasicPayDataGridViewTextBoxColumn"
        Me.BasicPayDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DaysPMDataGridViewTextBoxColumn
        '
        Me.DaysPMDataGridViewTextBoxColumn.DataPropertyName = "DaysPM"
        Me.DaysPMDataGridViewTextBoxColumn.HeaderText = "DaysPM"
        Me.DaysPMDataGridViewTextBoxColumn.Name = "DaysPMDataGridViewTextBoxColumn"
        Me.DaysPMDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RatePDDataGridViewTextBoxColumn
        '
        Me.RatePDDataGridViewTextBoxColumn.DataPropertyName = "RatePD"
        Me.RatePDDataGridViewTextBoxColumn.HeaderText = "RatePD"
        Me.RatePDDataGridViewTextBoxColumn.Name = "RatePDDataGridViewTextBoxColumn"
        Me.RatePDDataGridViewTextBoxColumn.ReadOnly = True
        '
        'PAYEDataGridViewTextBoxColumn
        '
        Me.PAYEDataGridViewTextBoxColumn.DataPropertyName = "PAYE"
        Me.PAYEDataGridViewTextBoxColumn.HeaderText = "PAYE"
        Me.PAYEDataGridViewTextBoxColumn.Name = "PAYEDataGridViewTextBoxColumn"
        Me.PAYEDataGridViewTextBoxColumn.ReadOnly = True
        '
        'PAYEPaidDataGridViewTextBoxColumn
        '
        Me.PAYEPaidDataGridViewTextBoxColumn.DataPropertyName = "PAYEPaid"
        Me.PAYEPaidDataGridViewTextBoxColumn.HeaderText = "PAYEPaid"
        Me.PAYEPaidDataGridViewTextBoxColumn.Name = "PAYEPaidDataGridViewTextBoxColumn"
        Me.PAYEPaidDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AdvancePaidDataGridViewTextBoxColumn
        '
        Me.AdvancePaidDataGridViewTextBoxColumn.DataPropertyName = "AdvancePaid"
        Me.AdvancePaidDataGridViewTextBoxColumn.HeaderText = "AdvancePaid"
        Me.AdvancePaidDataGridViewTextBoxColumn.Name = "AdvancePaidDataGridViewTextBoxColumn"
        Me.AdvancePaidDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ClosedContractDataGridViewCheckBoxColumn
        '
        Me.ClosedContractDataGridViewCheckBoxColumn.DataPropertyName = "ClosedContract"
        Me.ClosedContractDataGridViewCheckBoxColumn.HeaderText = "ClosedContract"
        Me.ClosedContractDataGridViewCheckBoxColumn.Name = "ClosedContractDataGridViewCheckBoxColumn"
        Me.ClosedContractDataGridViewCheckBoxColumn.ReadOnly = True
        '
        'ClosedDataGridViewCheckBoxColumn
        '
        Me.ClosedDataGridViewCheckBoxColumn.DataPropertyName = "Closed"
        Me.ClosedDataGridViewCheckBoxColumn.HeaderText = "Closed"
        Me.ClosedDataGridViewCheckBoxColumn.Name = "ClosedDataGridViewCheckBoxColumn"
        Me.ClosedDataGridViewCheckBoxColumn.ReadOnly = True
        '
        'GratuityMonthsDataGridViewTextBoxColumn
        '
        Me.GratuityMonthsDataGridViewTextBoxColumn.DataPropertyName = "GratuityMonths"
        Me.GratuityMonthsDataGridViewTextBoxColumn.HeaderText = "Gratuity Months"
        Me.GratuityMonthsDataGridViewTextBoxColumn.Name = "GratuityMonthsDataGridViewTextBoxColumn"
        Me.GratuityMonthsDataGridViewTextBoxColumn.ReadOnly = True
        '
        'StartDateDataGridViewTextBoxColumn
        '
        Me.StartDateDataGridViewTextBoxColumn.DataPropertyName = "StartDate"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "D"
        Me.StartDateDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle1
        Me.StartDateDataGridViewTextBoxColumn.HeaderText = "Start Date"
        Me.StartDateDataGridViewTextBoxColumn.Name = "StartDateDataGridViewTextBoxColumn"
        Me.StartDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EndDateDataGridViewTextBoxColumn
        '
        Me.EndDateDataGridViewTextBoxColumn.DataPropertyName = "EndDate"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "D"
        Me.EndDateDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.EndDateDataGridViewTextBoxColumn.HeaderText = "End Date"
        Me.EndDateDataGridViewTextBoxColumn.Name = "EndDateDataGridViewTextBoxColumn"
        Me.EndDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LumpsumDateDataGridViewTextBoxColumn
        '
        Me.LumpsumDateDataGridViewTextBoxColumn.DataPropertyName = "LumpsumDate"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "D"
        Me.LumpsumDateDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle3
        Me.LumpsumDateDataGridViewTextBoxColumn.HeaderText = "Lumpsum Date"
        Me.LumpsumDateDataGridViewTextBoxColumn.Name = "LumpsumDateDataGridViewTextBoxColumn"
        Me.LumpsumDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LastUpdatedDataGridViewTextBoxColumn
        '
        Me.LastUpdatedDataGridViewTextBoxColumn.DataPropertyName = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.HeaderText = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.Name = "LastUpdatedDataGridViewTextBoxColumn"
        Me.LastUpdatedDataGridViewTextBoxColumn.ReadOnly = True
        Me.LastUpdatedDataGridViewTextBoxColumn.Visible = False
        '
        'EmpLumpsumBindingSource
        '
        Me.EmpLumpsumBindingSource.DataMember = "EmpLumpsum"
        Me.EmpLumpsumBindingSource.DataSource = Me.MyDataSet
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpLumpsumDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(720, 424)
        Me.SplitContainer1.SplitterDistance = 619
        Me.SplitContainer1.TabIndex = 1
        '
        'EmpLumpsumTableAdapter
        '
        Me.EmpLumpsumTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'EmpLumpsumList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(720, 424)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpLumpsumList"
        Me.Text = "Employee Lumpsum List"
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.EmpLumpsumDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLumpsumBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents EmpLumpsumDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataSet As Global.ChurchManagement.MainDataSet
    Friend WithEvents EmpLumpsumBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLumpsumTableAdapter As Global.ChurchManagement.MainDataSetTableAdapters.EmpLumpsumTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As Global.ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents LumpsumIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents GratuityDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LeaveDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LeaveDaysDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NoticeDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CompensationDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BalanceDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TotalDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BasicPayDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DaysPMDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RatePDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PAYEDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PAYEPaidDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AdvancePaidDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ClosedContractDataGridViewCheckBoxColumn As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents ClosedDataGridViewCheckBoxColumn As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents GratuityMonthsDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents StartDateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EndDateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LumpsumDateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastUpdatedDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
