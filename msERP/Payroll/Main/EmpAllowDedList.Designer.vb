<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpAllowDedList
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpAllowDedList))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource4 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.StatusLabel = New System.Windows.Forms.StatusStrip()
        Me.ProgressBar = New System.Windows.Forms.ToolStripProgressBar()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.EmployeeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource2 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpAllowancesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource3 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpDeductionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpAllowancesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpAllowancesTableAdapter()
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.EmpDeductionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpDeductionsTableAdapter()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.AllowanceTab = New System.Windows.Forms.TabPage()
        Me.EmpAllowancesDataGridView = New System.Windows.Forms.DataGridView()
        Me.EmpAllowancesDataGridAllowID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn1 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn2 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DeductionTab = New System.Windows.Forms.TabPage()
        Me.EmpDeductionsDataGridView = New System.Windows.Forms.DataGridView()
        Me.EmpDeductionsDataGridDedID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmployeeIDAllow = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn3 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusLabel.SuspendLayout()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpAllowancesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpDeductionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.AllowanceTab.SuspendLayout()
        CType(Me.EmpAllowancesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DeductionTab.SuspendLayout()
        CType(Me.EmpDeductionsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeBindingSource4
        '
        Me.EmployeeBindingSource4.DataMember = "Employee"
        Me.EmployeeBindingSource4.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'StatusLabel
        '
        Me.StatusLabel.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ProgressBar, Me.ToolStripStatusLabel1})
        Me.StatusLabel.Location = New System.Drawing.Point(0, 379)
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(656, 22)
        Me.StatusLabel.TabIndex = 61
        Me.StatusLabel.Text = "StatusStrip"
        '
        'ProgressBar
        '
        Me.ProgressBar.Name = "ProgressBar"
        Me.ProgressBar.Size = New System.Drawing.Size(100, 16)
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(67, 17)
        Me.ToolStripStatusLabel1.Text = "StatusLabel"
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
        'EmployeeBindingSource2
        '
        Me.EmployeeBindingSource2.DataMember = "Employee"
        Me.EmployeeBindingSource2.DataSource = Me.MyDataSet
        '
        'EmpAllowancesBindingSource
        '
        Me.EmpAllowancesBindingSource.DataMember = "EmpAllowances"
        Me.EmpAllowancesBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeBindingSource3
        '
        Me.EmployeeBindingSource3.DataMember = "Employee"
        Me.EmployeeBindingSource3.DataSource = Me.MyDataSet
        '
        'EmpPayeeBindingSource1
        '
        Me.EmpPayeeBindingSource1.DataMember = "EmpPayee"
        Me.EmpPayeeBindingSource1.DataSource = Me.MyDataSet
        '
        'EmpDeductionsBindingSource
        '
        Me.EmpDeductionsBindingSource.DataMember = "EmpDeductions"
        Me.EmpDeductionsBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "EmpPayee"
        Me.EmpPayeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpAllowancesTableAdapter
        '
        Me.EmpAllowancesTableAdapter.ClearBeforeFill = True
        '
        'EmpPayeeTableAdapter
        '
        Me.EmpPayeeTableAdapter.ClearBeforeFill = True
        '
        'EmpDeductionsTableAdapter
        '
        Me.EmpDeductionsTableAdapter.ClearBeforeFill = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.AllowanceTab)
        Me.TabControl1.Controls.Add(Me.DeductionTab)
        Me.TabControl1.Location = New System.Drawing.Point(0, 2)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(545, 367)
        Me.TabControl1.TabIndex = 62
        '
        'AllowanceTab
        '
        Me.AllowanceTab.Controls.Add(Me.EmpAllowancesDataGridView)
        Me.AllowanceTab.Location = New System.Drawing.Point(4, 22)
        Me.AllowanceTab.Name = "AllowanceTab"
        Me.AllowanceTab.Padding = New System.Windows.Forms.Padding(3)
        Me.AllowanceTab.Size = New System.Drawing.Size(537, 341)
        Me.AllowanceTab.TabIndex = 0
        Me.AllowanceTab.Text = "Allowances"
        Me.AllowanceTab.UseVisualStyleBackColor = True
        '
        'EmpAllowancesDataGridView
        '
        Me.EmpAllowancesDataGridView.AllowUserToAddRows = False
        Me.EmpAllowancesDataGridView.AllowUserToDeleteRows = False
        Me.EmpAllowancesDataGridView.AllowUserToOrderColumns = True
        Me.EmpAllowancesDataGridView.AutoGenerateColumns = False
        Me.EmpAllowancesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EmpAllowancesDataGridAllowID, Me.DataGridViewTextBoxColumn5, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewCheckBoxColumn1, Me.DataGridViewCheckBoxColumn2, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11})
        Me.EmpAllowancesDataGridView.DataSource = Me.EmpAllowancesBindingSource
        Me.EmpAllowancesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmpAllowancesDataGridView.Location = New System.Drawing.Point(3, 3)
        Me.EmpAllowancesDataGridView.Name = "EmpAllowancesDataGridView"
        Me.EmpAllowancesDataGridView.ReadOnly = True
        Me.EmpAllowancesDataGridView.RowHeadersVisible = False
        Me.EmpAllowancesDataGridView.Size = New System.Drawing.Size(531, 335)
        Me.EmpAllowancesDataGridView.TabIndex = 0
        '
        'EmpAllowancesDataGridAllowID
        '
        Me.EmpAllowancesDataGridAllowID.DataPropertyName = "AllowID"
        Me.EmpAllowancesDataGridAllowID.HeaderText = "AllowID"
        Me.EmpAllowancesDataGridAllowID.Name = "EmpAllowancesDataGridAllowID"
        Me.EmpAllowancesDataGridAllowID.ReadOnly = True
        Me.EmpAllowancesDataGridAllowID.Visible = False
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "EmployeeID"
        Me.DataGridViewTextBoxColumn5.DataSource = Me.EmployeeBindingSource3
        Me.DataGridViewTextBoxColumn5.DisplayMember = "Surname"
        Me.DataGridViewTextBoxColumn5.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DataGridViewTextBoxColumn5.HeaderText = "Employee"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.ReadOnly = True
        Me.DataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn5.ValueMember = "EmployeeID"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "DateIssued"
        DataGridViewCellStyle1.Format = "d"
        Me.DataGridViewTextBoxColumn2.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewTextBoxColumn2.HeaderText = "Date Issued"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        Me.DataGridViewTextBoxColumn2.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Items"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Items"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        Me.DataGridViewTextBoxColumn4.Visible = False
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "Rate"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0.00"
        Me.DataGridViewTextBoxColumn7.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn7.HeaderText = "Rate"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "Quan"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N2"
        DataGridViewCellStyle3.NullValue = "0.00"
        Me.DataGridViewTextBoxColumn8.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridViewTextBoxColumn8.HeaderText = "Quantity"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "Amount"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N2"
        DataGridViewCellStyle4.NullValue = "0.00"
        Me.DataGridViewTextBoxColumn9.DefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridViewTextBoxColumn9.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn1
        '
        Me.DataGridViewCheckBoxColumn1.DataPropertyName = "InKind"
        Me.DataGridViewCheckBoxColumn1.HeaderText = "InKind"
        Me.DataGridViewCheckBoxColumn1.Name = "DataGridViewCheckBoxColumn1"
        Me.DataGridViewCheckBoxColumn1.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn2
        '
        Me.DataGridViewCheckBoxColumn2.DataPropertyName = "Charged"
        Me.DataGridViewCheckBoxColumn2.HeaderText = "Charged"
        Me.DataGridViewCheckBoxColumn2.Name = "DataGridViewCheckBoxColumn2"
        Me.DataGridViewCheckBoxColumn2.ReadOnly = True
        Me.DataGridViewCheckBoxColumn2.Visible = False
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "DateCharged"
        DataGridViewCellStyle5.Format = "d"
        Me.DataGridViewTextBoxColumn10.DefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridViewTextBoxColumn10.HeaderText = "Date Charged"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Visible = False
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn11.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Visible = False
        '
        'DeductionTab
        '
        Me.DeductionTab.Controls.Add(Me.EmpDeductionsDataGridView)
        Me.DeductionTab.Location = New System.Drawing.Point(4, 22)
        Me.DeductionTab.Name = "DeductionTab"
        Me.DeductionTab.Padding = New System.Windows.Forms.Padding(3)
        Me.DeductionTab.Size = New System.Drawing.Size(537, 341)
        Me.DeductionTab.TabIndex = 1
        Me.DeductionTab.Text = "Deductions"
        Me.DeductionTab.UseVisualStyleBackColor = True
        '
        'EmpDeductionsDataGridView
        '
        Me.EmpDeductionsDataGridView.AllowUserToAddRows = False
        Me.EmpDeductionsDataGridView.AllowUserToDeleteRows = False
        Me.EmpDeductionsDataGridView.AllowUserToOrderColumns = True
        Me.EmpDeductionsDataGridView.AutoGenerateColumns = False
        Me.EmpDeductionsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.EmpDeductionsDataGridDedID, Me.EmployeeIDAllow, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewCheckBoxColumn3, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21})
        Me.EmpDeductionsDataGridView.DataSource = Me.EmpDeductionsBindingSource
        Me.EmpDeductionsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmpDeductionsDataGridView.Location = New System.Drawing.Point(3, 3)
        Me.EmpDeductionsDataGridView.Name = "EmpDeductionsDataGridView"
        Me.EmpDeductionsDataGridView.ReadOnly = True
        Me.EmpDeductionsDataGridView.RowHeadersVisible = False
        Me.EmpDeductionsDataGridView.Size = New System.Drawing.Size(531, 335)
        Me.EmpDeductionsDataGridView.TabIndex = 0
        '
        'EmpDeductionsDataGridDedID
        '
        Me.EmpDeductionsDataGridDedID.DataPropertyName = "DedID"
        Me.EmpDeductionsDataGridDedID.HeaderText = "DedID"
        Me.EmpDeductionsDataGridDedID.Name = "EmpDeductionsDataGridDedID"
        Me.EmpDeductionsDataGridDedID.ReadOnly = True
        Me.EmpDeductionsDataGridDedID.Visible = False
        '
        'EmployeeIDAllow
        '
        Me.EmployeeIDAllow.DataPropertyName = "EmployeeID"
        Me.EmployeeIDAllow.DataSource = Me.EmployeeBindingSource2
        Me.EmployeeIDAllow.DisplayMember = "Surname"
        Me.EmployeeIDAllow.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.EmployeeIDAllow.HeaderText = "Employee"
        Me.EmployeeIDAllow.Name = "EmployeeIDAllow"
        Me.EmployeeIDAllow.ReadOnly = True
        Me.EmployeeIDAllow.ValueMember = "EmployeeID"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "PayeeID"
        Me.DataGridViewTextBoxColumn14.DataSource = Me.EmpPayeeBindingSource
        Me.DataGridViewTextBoxColumn14.DisplayMember = "EmpPayee"
        Me.DataGridViewTextBoxColumn14.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.DataGridViewTextBoxColumn14.HeaderText = "Payee"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        Me.DataGridViewTextBoxColumn14.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.DataGridViewTextBoxColumn14.ValueMember = "EmpPayeeID"
        Me.DataGridViewTextBoxColumn14.Visible = False
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "Items"
        Me.DataGridViewTextBoxColumn15.HeaderText = "Items"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn16.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        Me.DataGridViewTextBoxColumn16.Visible = False
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "Rate"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N2"
        DataGridViewCellStyle6.NullValue = "0.00"
        Me.DataGridViewTextBoxColumn17.DefaultCellStyle = DataGridViewCellStyle6
        Me.DataGridViewTextBoxColumn17.HeaderText = "Rate"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "Quan"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N2"
        DataGridViewCellStyle7.NullValue = "0.00"
        Me.DataGridViewTextBoxColumn18.DefaultCellStyle = DataGridViewCellStyle7
        Me.DataGridViewTextBoxColumn18.HeaderText = "Quantity"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "Amount"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle8.Format = "N2"
        DataGridViewCellStyle8.NullValue = "0.00"
        Me.DataGridViewTextBoxColumn19.DefaultCellStyle = DataGridViewCellStyle8
        Me.DataGridViewTextBoxColumn19.HeaderText = "Amount"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn3
        '
        Me.DataGridViewCheckBoxColumn3.DataPropertyName = "Charged"
        Me.DataGridViewCheckBoxColumn3.HeaderText = "Charged"
        Me.DataGridViewCheckBoxColumn3.Name = "DataGridViewCheckBoxColumn3"
        Me.DataGridViewCheckBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "DateCharged"
        DataGridViewCellStyle9.Format = "d"
        Me.DataGridViewTextBoxColumn20.DefaultCellStyle = DataGridViewCellStyle9
        Me.DataGridViewTextBoxColumn20.HeaderText = "Date Charged"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn21.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        Me.DataGridViewTextBoxColumn21.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.CloneButton)
        Me.Panel2.Controls.Add(Me.DeleteButton)
        Me.Panel2.Controls.Add(Me.EditButton)
        Me.Panel2.Controls.Add(Me.AddButton)
        Me.Panel2.Location = New System.Drawing.Point(555, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(96, 368)
        Me.Panel2.TabIndex = 63
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(9, 67)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 4
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(9, 327)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 2
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(9, 38)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(9, 9)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EmpAllowDedList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(656, 401)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.StatusLabel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpAllowDedList"
        Me.Text = "Allowances & Deductions List"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusLabel.ResumeLayout(False)
        Me.StatusLabel.PerformLayout()
        CType(Me.EmployeeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpAllowancesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpDeductionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.AllowanceTab.ResumeLayout(False)
        CType(Me.EmpAllowancesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DeductionTab.ResumeLayout(False)
        CType(Me.EmpDeductionsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource4 As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents StatusLabel As System.Windows.Forms.StatusStrip
    Friend WithEvents ProgressBar As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents ToolStripStatusLabel1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents EmployeeBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource2 As System.Windows.Forms.BindingSource
    Friend WithEvents EmpAllowancesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeBindingSource3 As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents EmpDeductionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpAllowancesTableAdapter As MainDataSetTableAdapters.EmpAllowancesTableAdapter
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents EmpDeductionsTableAdapter As MainDataSetTableAdapters.EmpDeductionsTableAdapter
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents AllowanceTab As System.Windows.Forms.TabPage
    Friend WithEvents EmpAllowancesDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents EmpAllowancesDataGridAllowID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn1 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn2 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DeductionTab As System.Windows.Forms.TabPage
    Friend WithEvents EmpDeductionsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents EmpDeductionsDataGridDedID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeeIDAllow As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn3 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
End Class
