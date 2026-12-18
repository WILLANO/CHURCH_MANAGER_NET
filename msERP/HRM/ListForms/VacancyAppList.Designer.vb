<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VacancyAppList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VacancyAppList))
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.ActivateButton = New System.Windows.Forms.Button()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.BranchesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter()
        Me.DesignationsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DesignationsTableAdapter()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.PayGradesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayGradesTableAdapter()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.EnterPayslipButton = New System.Windows.Forms.Button()
        Me.PayslipListButton = New System.Windows.Forms.Button()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.StatusGroupBox = New System.Windows.Forms.GroupBox()
        Me.BothRadioButton = New System.Windows.Forms.RadioButton()
        Me.RejectedRadioButton = New System.Windows.Forms.RadioButton()
        Me.ShortListedRadioButton = New System.Windows.Forms.RadioButton()
        Me.PendingRadioButton = New System.Windows.Forms.RadioButton()
        Me.ShortListButton = New System.Windows.Forms.Button()
        Me.DesignationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayGradesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EmployeeDataGridView = New System.Windows.Forms.DataGridView()
        Me.VacancyAppDataGridViewEmployeeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VacancyAppDataGridViewTitleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewImageColumn1 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VacancyAppDataGridViewDesigID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.VacancyAppDataGridViewPayGrdID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.VacancyAppDataGridViewActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn2 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn3 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn4 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn5 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VacancyAppDataGridBranchID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.BranchesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.VacancyAppDataGridViewDeptID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DepartmentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DataGridViewCheckBoxColumn6 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn7 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn17 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn22 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn23 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn24 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn9 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn10 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn11 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn12 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn13 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn14 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn15 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn16 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn25 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn26 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn27 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn28 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewCheckBoxColumn17 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn18 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn19 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn20 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn21 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn22 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn23 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn24 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn25 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn26 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewCheckBoxColumn27 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.VacancyAppStatusDataGridViewVacancyAppStatusID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn29 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DepartmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.DepartmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.StatusGroupBox.SuspendLayout()
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayGradesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EmployeeDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(17, 15)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(80, 23)
        Me.DeleteButton.TabIndex = 12
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'ActivateButton
        '
        Me.ActivateButton.Location = New System.Drawing.Point(17, 174)
        Me.ActivateButton.Name = "ActivateButton"
        Me.ActivateButton.Size = New System.Drawing.Size(80, 23)
        Me.ActivateButton.TabIndex = 12
        Me.ActivateButton.Text = "Activate"
        Me.ActivateButton.UseVisualStyleBackColor = True
        Me.ActivateButton.Visible = False
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'BranchesTableAdapter
        '
        Me.BranchesTableAdapter.ClearBeforeFill = True
        '
        'DesignationsTableAdapter
        '
        Me.DesignationsTableAdapter.ClearBeforeFill = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(17, 10)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(80, 23)
        Me.AddButton.TabIndex = 7
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'PayGradesTableAdapter
        '
        Me.PayGradesTableAdapter.ClearBeforeFill = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(17, 39)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(80, 23)
        Me.EditButton.TabIndex = 6
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'EnterPayslipButton
        '
        Me.EnterPayslipButton.Location = New System.Drawing.Point(17, 117)
        Me.EnterPayslipButton.Name = "EnterPayslipButton"
        Me.EnterPayslipButton.Size = New System.Drawing.Size(80, 23)
        Me.EnterPayslipButton.TabIndex = 4
        Me.EnterPayslipButton.Text = "Enter Payslip"
        Me.EnterPayslipButton.UseVisualStyleBackColor = True
        Me.EnterPayslipButton.Visible = False
        '
        'PayslipListButton
        '
        Me.PayslipListButton.Location = New System.Drawing.Point(17, 146)
        Me.PayslipListButton.Name = "PayslipListButton"
        Me.PayslipListButton.Size = New System.Drawing.Size(80, 23)
        Me.PayslipListButton.TabIndex = 8
        Me.PayslipListButton.Text = "Payslip List"
        Me.PayslipListButton.UseVisualStyleBackColor = True
        Me.PayslipListButton.Visible = False
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataset
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(17, 68)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(80, 23)
        Me.CloneButton.TabIndex = 11
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel1.AutoScroll = True
        Me.SplitContainer2.Panel1.Controls.Add(Me.StatusGroupBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ShortListButton)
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
        Me.SplitContainer2.Size = New System.Drawing.Size(117, 450)
        Me.SplitContainer2.SplitterDistance = 385
        Me.SplitContainer2.TabIndex = 0
        '
        'StatusGroupBox
        '
        Me.StatusGroupBox.Controls.Add(Me.BothRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.RejectedRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.ShortListedRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.PendingRadioButton)
        Me.StatusGroupBox.Location = New System.Drawing.Point(3, 214)
        Me.StatusGroupBox.Name = "StatusGroupBox"
        Me.StatusGroupBox.Size = New System.Drawing.Size(111, 103)
        Me.StatusGroupBox.TabIndex = 14
        Me.StatusGroupBox.TabStop = False
        Me.StatusGroupBox.Text = "Status"
        '
        'BothRadioButton
        '
        Me.BothRadioButton.AutoSize = True
        Me.BothRadioButton.Location = New System.Drawing.Point(6, 85)
        Me.BothRadioButton.Name = "BothRadioButton"
        Me.BothRadioButton.Size = New System.Drawing.Size(47, 17)
        Me.BothRadioButton.TabIndex = 3
        Me.BothRadioButton.Text = "Both"
        Me.BothRadioButton.UseVisualStyleBackColor = True
        '
        'RejectedRadioButton
        '
        Me.RejectedRadioButton.AutoSize = True
        Me.RejectedRadioButton.Location = New System.Drawing.Point(6, 62)
        Me.RejectedRadioButton.Name = "RejectedRadioButton"
        Me.RejectedRadioButton.Size = New System.Drawing.Size(68, 17)
        Me.RejectedRadioButton.TabIndex = 2
        Me.RejectedRadioButton.Text = "Rejected"
        Me.RejectedRadioButton.UseVisualStyleBackColor = True
        '
        'ShortListedRadioButton
        '
        Me.ShortListedRadioButton.AutoSize = True
        Me.ShortListedRadioButton.Location = New System.Drawing.Point(6, 39)
        Me.ShortListedRadioButton.Name = "ShortListedRadioButton"
        Me.ShortListedRadioButton.Size = New System.Drawing.Size(77, 17)
        Me.ShortListedRadioButton.TabIndex = 1
        Me.ShortListedRadioButton.Text = "Short-listed"
        Me.ShortListedRadioButton.UseVisualStyleBackColor = True
        '
        'PendingRadioButton
        '
        Me.PendingRadioButton.AutoSize = True
        Me.PendingRadioButton.Checked = True
        Me.PendingRadioButton.Location = New System.Drawing.Point(6, 16)
        Me.PendingRadioButton.Name = "PendingRadioButton"
        Me.PendingRadioButton.Size = New System.Drawing.Size(64, 17)
        Me.PendingRadioButton.TabIndex = 0
        Me.PendingRadioButton.TabStop = True
        Me.PendingRadioButton.Text = "Pending"
        Me.PendingRadioButton.UseVisualStyleBackColor = True
        '
        'ShortListButton
        '
        Me.ShortListButton.Location = New System.Drawing.Point(17, 340)
        Me.ShortListButton.Name = "ShortListButton"
        Me.ShortListButton.Size = New System.Drawing.Size(80, 23)
        Me.ShortListButton.TabIndex = 13
        Me.ShortListButton.Text = "Short-List"
        Me.ShortListButton.UseVisualStyleBackColor = True
        '
        'DesignationsBindingSource
        '
        Me.DesignationsBindingSource.DataMember = "Designations"
        Me.DesignationsBindingSource.DataSource = Me.MyDataset
        '
        'PayGradesBindingSource
        '
        Me.PayGradesBindingSource.DataMember = "PayGrades"
        Me.PayGradesBindingSource.DataSource = Me.MyDataset
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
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
        Me.SplitContainer1.Size = New System.Drawing.Size(802, 454)
        Me.SplitContainer1.SplitterDistance = 677
        Me.SplitContainer1.TabIndex = 22
        '
        'EmployeeDataGridView
        '
        Me.EmployeeDataGridView.AllowUserToAddRows = False
        Me.EmployeeDataGridView.AllowUserToDeleteRows = False
        Me.EmployeeDataGridView.AllowUserToOrderColumns = True
        Me.EmployeeDataGridView.AutoGenerateColumns = False
        Me.EmployeeDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.VacancyAppDataGridViewEmployeeID, Me.VacancyAppDataGridViewTitleID, Me.DataGridViewTextBoxColumn4, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3, Me.DataGridViewImageColumn1, Me.DataGridViewTextBoxColumn6, Me.VacancyAppDataGridViewDesigID, Me.VacancyAppDataGridViewPayGrdID, Me.VacancyAppDataGridViewActive, Me.DataGridViewCheckBoxColumn2, Me.DataGridViewCheckBoxColumn3, Me.DataGridViewCheckBoxColumn4, Me.DataGridViewCheckBoxColumn5, Me.DataGridViewTextBoxColumn9, Me.VacancyAppDataGridBranchID, Me.VacancyAppDataGridViewDeptID, Me.DataGridViewCheckBoxColumn6, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.DataGridViewTextBoxColumn14, Me.DataGridViewTextBoxColumn15, Me.DataGridViewCheckBoxColumn7, Me.DataGridViewTextBoxColumn16, Me.DataGridViewTextBoxColumn17, Me.DataGridViewTextBoxColumn18, Me.DataGridViewTextBoxColumn19, Me.DataGridViewTextBoxColumn20, Me.DataGridViewTextBoxColumn21, Me.DataGridViewTextBoxColumn22, Me.DataGridViewTextBoxColumn23, Me.DataGridViewTextBoxColumn24, Me.DataGridViewCheckBoxColumn9, Me.DataGridViewCheckBoxColumn10, Me.DataGridViewCheckBoxColumn11, Me.DataGridViewCheckBoxColumn12, Me.DataGridViewCheckBoxColumn13, Me.DataGridViewCheckBoxColumn14, Me.DataGridViewCheckBoxColumn15, Me.DataGridViewCheckBoxColumn16, Me.DataGridViewTextBoxColumn25, Me.DataGridViewTextBoxColumn26, Me.DataGridViewTextBoxColumn27, Me.DataGridViewTextBoxColumn28, Me.DataGridViewCheckBoxColumn17, Me.DataGridViewCheckBoxColumn18, Me.DataGridViewCheckBoxColumn19, Me.DataGridViewCheckBoxColumn20, Me.DataGridViewCheckBoxColumn21, Me.DataGridViewCheckBoxColumn22, Me.DataGridViewCheckBoxColumn23, Me.DataGridViewCheckBoxColumn24, Me.DataGridViewCheckBoxColumn25, Me.DataGridViewCheckBoxColumn26, Me.DataGridViewCheckBoxColumn27, Me.VacancyAppStatusDataGridViewVacancyAppStatusID, Me.DataGridViewTextBoxColumn29})
        Me.EmployeeDataGridView.DataSource = Me.EmployeeBindingSource
        Me.EmployeeDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.EmployeeDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.EmployeeDataGridView.Name = "EmployeeDataGridView"
        Me.EmployeeDataGridView.ReadOnly = True
        Me.EmployeeDataGridView.RowHeadersVisible = False
        Me.EmployeeDataGridView.Size = New System.Drawing.Size(673, 450)
        Me.EmployeeDataGridView.TabIndex = 0
        '
        'VacancyAppDataGridViewEmployeeID
        '
        Me.VacancyAppDataGridViewEmployeeID.DataPropertyName = "EmployeeID"
        Me.VacancyAppDataGridViewEmployeeID.HeaderText = "EmployeeID"
        Me.VacancyAppDataGridViewEmployeeID.Name = "VacancyAppDataGridViewEmployeeID"
        Me.VacancyAppDataGridViewEmployeeID.ReadOnly = True
        Me.VacancyAppDataGridViewEmployeeID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyAppDataGridViewEmployeeID.Visible = False
        '
        'VacancyAppDataGridViewTitleID
        '
        Me.VacancyAppDataGridViewTitleID.DataPropertyName = "TitleID"
        Me.VacancyAppDataGridViewTitleID.DataSource = Me.TitleBindingSource
        Me.VacancyAppDataGridViewTitleID.DisplayMember = "Title"
        Me.VacancyAppDataGridViewTitleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.VacancyAppDataGridViewTitleID.HeaderText = "Title"
        Me.VacancyAppDataGridViewTitleID.Name = "VacancyAppDataGridViewTitleID"
        Me.VacancyAppDataGridViewTitleID.ReadOnly = True
        Me.VacancyAppDataGridViewTitleID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyAppDataGridViewTitleID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VacancyAppDataGridViewTitleID.ValueMember = "TitleID"
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataset
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "Surname"
        Me.DataGridViewTextBoxColumn4.HeaderText = "Surname"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        Me.DataGridViewTextBoxColumn4.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "FirstName"
        Me.DataGridViewTextBoxColumn2.HeaderText = "FirstName"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "MiddleName"
        Me.DataGridViewTextBoxColumn3.HeaderText = "MiddleName"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewImageColumn1
        '
        Me.DataGridViewImageColumn1.DataPropertyName = "Photo"
        Me.DataGridViewImageColumn1.HeaderText = "Photo"
        Me.DataGridViewImageColumn1.Name = "DataGridViewImageColumn1"
        Me.DataGridViewImageColumn1.ReadOnly = True
        Me.DataGridViewImageColumn1.Visible = False
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "IDNo"
        Me.DataGridViewTextBoxColumn6.HeaderText = "IDNo"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'VacancyAppDataGridViewDesigID
        '
        Me.VacancyAppDataGridViewDesigID.DataPropertyName = "DesigID"
        Me.VacancyAppDataGridViewDesigID.DataSource = Me.DesignationsBindingSource
        Me.VacancyAppDataGridViewDesigID.DisplayMember = "Desig"
        Me.VacancyAppDataGridViewDesigID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.VacancyAppDataGridViewDesigID.HeaderText = "Designations"
        Me.VacancyAppDataGridViewDesigID.Name = "VacancyAppDataGridViewDesigID"
        Me.VacancyAppDataGridViewDesigID.ReadOnly = True
        Me.VacancyAppDataGridViewDesigID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyAppDataGridViewDesigID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VacancyAppDataGridViewDesigID.ValueMember = "DesignationID"
        '
        'VacancyAppDataGridViewPayGrdID
        '
        Me.VacancyAppDataGridViewPayGrdID.DataPropertyName = "PayGrdID"
        Me.VacancyAppDataGridViewPayGrdID.DataSource = Me.PayGradesBindingSource
        Me.VacancyAppDataGridViewPayGrdID.DisplayMember = "PayGrd"
        Me.VacancyAppDataGridViewPayGrdID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.VacancyAppDataGridViewPayGrdID.HeaderText = "PayGrade"
        Me.VacancyAppDataGridViewPayGrdID.Name = "VacancyAppDataGridViewPayGrdID"
        Me.VacancyAppDataGridViewPayGrdID.ReadOnly = True
        Me.VacancyAppDataGridViewPayGrdID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyAppDataGridViewPayGrdID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VacancyAppDataGridViewPayGrdID.ValueMember = "PayGradeID"
        '
        'VacancyAppDataGridViewActive
        '
        Me.VacancyAppDataGridViewActive.DataPropertyName = "Active"
        Me.VacancyAppDataGridViewActive.HeaderText = "Active"
        Me.VacancyAppDataGridViewActive.Name = "VacancyAppDataGridViewActive"
        Me.VacancyAppDataGridViewActive.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn2
        '
        Me.DataGridViewCheckBoxColumn2.DataPropertyName = "FullTimeDirector"
        Me.DataGridViewCheckBoxColumn2.HeaderText = "FullTimeDirector"
        Me.DataGridViewCheckBoxColumn2.Name = "DataGridViewCheckBoxColumn2"
        Me.DataGridViewCheckBoxColumn2.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn3
        '
        Me.DataGridViewCheckBoxColumn3.DataPropertyName = "OtherDirector"
        Me.DataGridViewCheckBoxColumn3.HeaderText = "OtherDirector"
        Me.DataGridViewCheckBoxColumn3.Name = "DataGridViewCheckBoxColumn3"
        Me.DataGridViewCheckBoxColumn3.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn4
        '
        Me.DataGridViewCheckBoxColumn4.DataPropertyName = "Retired"
        Me.DataGridViewCheckBoxColumn4.HeaderText = "Retired"
        Me.DataGridViewCheckBoxColumn4.Name = "DataGridViewCheckBoxColumn4"
        Me.DataGridViewCheckBoxColumn4.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn5
        '
        Me.DataGridViewCheckBoxColumn5.DataPropertyName = "OtherEmployment"
        Me.DataGridViewCheckBoxColumn5.HeaderText = "OtherEmployment"
        Me.DataGridViewCheckBoxColumn5.Name = "DataGridViewCheckBoxColumn5"
        Me.DataGridViewCheckBoxColumn5.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "EmpNo"
        Me.DataGridViewTextBoxColumn9.HeaderText = "EmpNo"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'VacancyAppDataGridBranchID
        '
        Me.VacancyAppDataGridBranchID.DataPropertyName = "BranchID"
        Me.VacancyAppDataGridBranchID.DataSource = Me.BranchesBindingSource
        Me.VacancyAppDataGridBranchID.DisplayMember = "Branch"
        Me.VacancyAppDataGridBranchID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.VacancyAppDataGridBranchID.HeaderText = "Branch"
        Me.VacancyAppDataGridBranchID.Name = "VacancyAppDataGridBranchID"
        Me.VacancyAppDataGridBranchID.ReadOnly = True
        Me.VacancyAppDataGridBranchID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyAppDataGridBranchID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VacancyAppDataGridBranchID.ValueMember = "BranchID"
        '
        'BranchesBindingSource
        '
        Me.BranchesBindingSource.DataMember = "Branches"
        Me.BranchesBindingSource.DataSource = Me.MyDataset
        '
        'VacancyAppDataGridViewDeptID
        '
        Me.VacancyAppDataGridViewDeptID.DataPropertyName = "DeptID"
        Me.VacancyAppDataGridViewDeptID.DataSource = Me.DepartmentBindingSource
        Me.VacancyAppDataGridViewDeptID.DisplayMember = "Department"
        Me.VacancyAppDataGridViewDeptID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.VacancyAppDataGridViewDeptID.HeaderText = "Departments"
        Me.VacancyAppDataGridViewDeptID.Name = "VacancyAppDataGridViewDeptID"
        Me.VacancyAppDataGridViewDeptID.ReadOnly = True
        Me.VacancyAppDataGridViewDeptID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.VacancyAppDataGridViewDeptID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.VacancyAppDataGridViewDeptID.ValueMember = "DepartID"
        '
        'DepartmentBindingSource
        '
        Me.DepartmentBindingSource.DataMember = "Department"
        Me.DepartmentBindingSource.DataSource = Me.MyDataset
        '
        'DataGridViewCheckBoxColumn6
        '
        Me.DataGridViewCheckBoxColumn6.DataPropertyName = "Agricultural"
        Me.DataGridViewCheckBoxColumn6.HeaderText = "Agricultural"
        Me.DataGridViewCheckBoxColumn6.Name = "DataGridViewCheckBoxColumn6"
        Me.DataGridViewCheckBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "Email"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Email"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "Mobile"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Mobile"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "DateOfBirth"
        Me.DataGridViewTextBoxColumn14.HeaderText = "DateOfBirth"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        Me.DataGridViewTextBoxColumn14.ReadOnly = True
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "DateEmployed"
        Me.DataGridViewTextBoxColumn15.HeaderText = "DateEmployed"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn7
        '
        Me.DataGridViewCheckBoxColumn7.DataPropertyName = "ClosedContract"
        Me.DataGridViewCheckBoxColumn7.HeaderText = "ClosedContract"
        Me.DataGridViewCheckBoxColumn7.Name = "DataGridViewCheckBoxColumn7"
        Me.DataGridViewCheckBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn16
        '
        Me.DataGridViewTextBoxColumn16.DataPropertyName = "DateEnding"
        Me.DataGridViewTextBoxColumn16.HeaderText = "DateEnding"
        Me.DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16"
        Me.DataGridViewTextBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn17
        '
        Me.DataGridViewTextBoxColumn17.DataPropertyName = "DateExited"
        Me.DataGridViewTextBoxColumn17.HeaderText = "DateExited"
        Me.DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17"
        Me.DataGridViewTextBoxColumn17.ReadOnly = True
        '
        'DataGridViewTextBoxColumn18
        '
        Me.DataGridViewTextBoxColumn18.DataPropertyName = "Tel"
        Me.DataGridViewTextBoxColumn18.HeaderText = "Tel"
        Me.DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18"
        Me.DataGridViewTextBoxColumn18.ReadOnly = True
        '
        'DataGridViewTextBoxColumn19
        '
        Me.DataGridViewTextBoxColumn19.DataPropertyName = "Extension"
        Me.DataGridViewTextBoxColumn19.HeaderText = "Extension"
        Me.DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19"
        Me.DataGridViewTextBoxColumn19.ReadOnly = True
        '
        'DataGridViewTextBoxColumn20
        '
        Me.DataGridViewTextBoxColumn20.DataPropertyName = "PINNo"
        Me.DataGridViewTextBoxColumn20.HeaderText = "PINNo"
        Me.DataGridViewTextBoxColumn20.Name = "DataGridViewTextBoxColumn20"
        Me.DataGridViewTextBoxColumn20.ReadOnly = True
        '
        'DataGridViewTextBoxColumn21
        '
        Me.DataGridViewTextBoxColumn21.DataPropertyName = "NSSFNo"
        Me.DataGridViewTextBoxColumn21.HeaderText = "NSSFNo"
        Me.DataGridViewTextBoxColumn21.Name = "DataGridViewTextBoxColumn21"
        Me.DataGridViewTextBoxColumn21.ReadOnly = True
        '
        'DataGridViewTextBoxColumn22
        '
        Me.DataGridViewTextBoxColumn22.DataPropertyName = "NHIFNo"
        Me.DataGridViewTextBoxColumn22.HeaderText = "NHIFNo"
        Me.DataGridViewTextBoxColumn22.Name = "DataGridViewTextBoxColumn22"
        Me.DataGridViewTextBoxColumn22.ReadOnly = True
        '
        'DataGridViewTextBoxColumn23
        '
        Me.DataGridViewTextBoxColumn23.DataPropertyName = "BankAcNo"
        Me.DataGridViewTextBoxColumn23.HeaderText = "BankAcNo"
        Me.DataGridViewTextBoxColumn23.Name = "DataGridViewTextBoxColumn23"
        Me.DataGridViewTextBoxColumn23.ReadOnly = True
        '
        'DataGridViewTextBoxColumn24
        '
        Me.DataGridViewTextBoxColumn24.DataPropertyName = "Bank"
        Me.DataGridViewTextBoxColumn24.HeaderText = "Bank"
        Me.DataGridViewTextBoxColumn24.Name = "DataGridViewTextBoxColumn24"
        Me.DataGridViewTextBoxColumn24.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn9
        '
        Me.DataGridViewCheckBoxColumn9.DataPropertyName = "Loan"
        Me.DataGridViewCheckBoxColumn9.HeaderText = "Loan"
        Me.DataGridViewCheckBoxColumn9.Name = "DataGridViewCheckBoxColumn9"
        Me.DataGridViewCheckBoxColumn9.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn10
        '
        Me.DataGridViewCheckBoxColumn10.DataPropertyName = "Car"
        Me.DataGridViewCheckBoxColumn10.HeaderText = "Car"
        Me.DataGridViewCheckBoxColumn10.Name = "DataGridViewCheckBoxColumn10"
        Me.DataGridViewCheckBoxColumn10.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn11
        '
        Me.DataGridViewCheckBoxColumn11.DataPropertyName = "HELBBeneficiary"
        Me.DataGridViewCheckBoxColumn11.HeaderText = "HELBBeneficiary"
        Me.DataGridViewCheckBoxColumn11.Name = "DataGridViewCheckBoxColumn11"
        Me.DataGridViewCheckBoxColumn11.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn12
        '
        Me.DataGridViewCheckBoxColumn12.DataPropertyName = "HospContr"
        Me.DataGridViewCheckBoxColumn12.HeaderText = "HospContr"
        Me.DataGridViewCheckBoxColumn12.Name = "DataGridViewCheckBoxColumn12"
        Me.DataGridViewCheckBoxColumn12.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn13
        '
        Me.DataGridViewCheckBoxColumn13.DataPropertyName = "LifeInsure"
        Me.DataGridViewCheckBoxColumn13.HeaderText = "LifeInsure"
        Me.DataGridViewCheckBoxColumn13.Name = "DataGridViewCheckBoxColumn13"
        Me.DataGridViewCheckBoxColumn13.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn14
        '
        Me.DataGridViewCheckBoxColumn14.DataPropertyName = "EducInsure"
        Me.DataGridViewCheckBoxColumn14.HeaderText = "EducInsure"
        Me.DataGridViewCheckBoxColumn14.Name = "DataGridViewCheckBoxColumn14"
        Me.DataGridViewCheckBoxColumn14.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn15
        '
        Me.DataGridViewCheckBoxColumn15.DataPropertyName = "HomeOwner"
        Me.DataGridViewCheckBoxColumn15.HeaderText = "HomeOwner"
        Me.DataGridViewCheckBoxColumn15.Name = "DataGridViewCheckBoxColumn15"
        Me.DataGridViewCheckBoxColumn15.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn16
        '
        Me.DataGridViewCheckBoxColumn16.DataPropertyName = "HOSPlan"
        Me.DataGridViewCheckBoxColumn16.HeaderText = "HOSPlan"
        Me.DataGridViewCheckBoxColumn16.Name = "DataGridViewCheckBoxColumn16"
        Me.DataGridViewCheckBoxColumn16.ReadOnly = True
        '
        'DataGridViewTextBoxColumn25
        '
        Me.DataGridViewTextBoxColumn25.DataPropertyName = "NextofKin"
        Me.DataGridViewTextBoxColumn25.HeaderText = "NextofKin"
        Me.DataGridViewTextBoxColumn25.Name = "DataGridViewTextBoxColumn25"
        Me.DataGridViewTextBoxColumn25.ReadOnly = True
        '
        'DataGridViewTextBoxColumn26
        '
        Me.DataGridViewTextBoxColumn26.DataPropertyName = "NextPhone"
        Me.DataGridViewTextBoxColumn26.HeaderText = "NextPhone"
        Me.DataGridViewTextBoxColumn26.Name = "DataGridViewTextBoxColumn26"
        Me.DataGridViewTextBoxColumn26.ReadOnly = True
        '
        'DataGridViewTextBoxColumn27
        '
        Me.DataGridViewTextBoxColumn27.DataPropertyName = "NextEmail"
        Me.DataGridViewTextBoxColumn27.HeaderText = "NextEmail"
        Me.DataGridViewTextBoxColumn27.Name = "DataGridViewTextBoxColumn27"
        Me.DataGridViewTextBoxColumn27.ReadOnly = True
        '
        'DataGridViewTextBoxColumn28
        '
        Me.DataGridViewTextBoxColumn28.DataPropertyName = "Residence"
        Me.DataGridViewTextBoxColumn28.HeaderText = "Residence"
        Me.DataGridViewTextBoxColumn28.Name = "DataGridViewTextBoxColumn28"
        Me.DataGridViewTextBoxColumn28.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn17
        '
        Me.DataGridViewCheckBoxColumn17.DataPropertyName = "Watchman"
        Me.DataGridViewCheckBoxColumn17.HeaderText = "Watchman"
        Me.DataGridViewCheckBoxColumn17.Name = "DataGridViewCheckBoxColumn17"
        Me.DataGridViewCheckBoxColumn17.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn18
        '
        Me.DataGridViewCheckBoxColumn18.DataPropertyName = "Gardener"
        Me.DataGridViewCheckBoxColumn18.HeaderText = "Gardener"
        Me.DataGridViewCheckBoxColumn18.Name = "DataGridViewCheckBoxColumn18"
        Me.DataGridViewCheckBoxColumn18.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn19
        '
        Me.DataGridViewCheckBoxColumn19.DataPropertyName = "Househelp"
        Me.DataGridViewCheckBoxColumn19.HeaderText = "Househelp"
        Me.DataGridViewCheckBoxColumn19.Name = "DataGridViewCheckBoxColumn19"
        Me.DataGridViewCheckBoxColumn19.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn20
        '
        Me.DataGridViewCheckBoxColumn20.DataPropertyName = "Telephone"
        Me.DataGridViewCheckBoxColumn20.HeaderText = "Telephone"
        Me.DataGridViewCheckBoxColumn20.Name = "DataGridViewCheckBoxColumn20"
        Me.DataGridViewCheckBoxColumn20.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn21
        '
        Me.DataGridViewCheckBoxColumn21.DataPropertyName = "Housing"
        Me.DataGridViewCheckBoxColumn21.HeaderText = "Housing"
        Me.DataGridViewCheckBoxColumn21.Name = "DataGridViewCheckBoxColumn21"
        Me.DataGridViewCheckBoxColumn21.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn22
        '
        Me.DataGridViewCheckBoxColumn22.DataPropertyName = "Electricity"
        Me.DataGridViewCheckBoxColumn22.HeaderText = "Electricity"
        Me.DataGridViewCheckBoxColumn22.Name = "DataGridViewCheckBoxColumn22"
        Me.DataGridViewCheckBoxColumn22.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn23
        '
        Me.DataGridViewCheckBoxColumn23.DataPropertyName = "Water"
        Me.DataGridViewCheckBoxColumn23.HeaderText = "Water"
        Me.DataGridViewCheckBoxColumn23.Name = "DataGridViewCheckBoxColumn23"
        Me.DataGridViewCheckBoxColumn23.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn24
        '
        Me.DataGridViewCheckBoxColumn24.DataPropertyName = "Furniture"
        Me.DataGridViewCheckBoxColumn24.HeaderText = "Furniture"
        Me.DataGridViewCheckBoxColumn24.Name = "DataGridViewCheckBoxColumn24"
        Me.DataGridViewCheckBoxColumn24.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn25
        '
        Me.DataGridViewCheckBoxColumn25.DataPropertyName = "SchoolFees"
        Me.DataGridViewCheckBoxColumn25.HeaderText = "SchoolFees"
        Me.DataGridViewCheckBoxColumn25.Name = "DataGridViewCheckBoxColumn25"
        Me.DataGridViewCheckBoxColumn25.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn26
        '
        Me.DataGridViewCheckBoxColumn26.DataPropertyName = "Medical"
        Me.DataGridViewCheckBoxColumn26.HeaderText = "Medical"
        Me.DataGridViewCheckBoxColumn26.Name = "DataGridViewCheckBoxColumn26"
        Me.DataGridViewCheckBoxColumn26.ReadOnly = True
        '
        'DataGridViewCheckBoxColumn27
        '
        Me.DataGridViewCheckBoxColumn27.DataPropertyName = "Pension"
        Me.DataGridViewCheckBoxColumn27.HeaderText = "Pension"
        Me.DataGridViewCheckBoxColumn27.Name = "DataGridViewCheckBoxColumn27"
        Me.DataGridViewCheckBoxColumn27.ReadOnly = True
        '
        'VacancyAppStatusDataGridViewVacancyAppStatusID
        '
        Me.VacancyAppStatusDataGridViewVacancyAppStatusID.DataPropertyName = "VacancyAppStatusID"
        Me.VacancyAppStatusDataGridViewVacancyAppStatusID.HeaderText = "Vacancy App Status"
        Me.VacancyAppStatusDataGridViewVacancyAppStatusID.Name = "VacancyAppStatusDataGridViewVacancyAppStatusID"
        Me.VacancyAppStatusDataGridViewVacancyAppStatusID.ReadOnly = True
        Me.VacancyAppStatusDataGridViewVacancyAppStatusID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'DataGridViewTextBoxColumn29
        '
        Me.DataGridViewTextBoxColumn29.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn29.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn29.Name = "DataGridViewTextBoxColumn29"
        Me.DataGridViewTextBoxColumn29.ReadOnly = True
        Me.DataGridViewTextBoxColumn29.Visible = False
        '
        'DepartmentsBindingSource
        '
        Me.DepartmentsBindingSource.DataMember = "Department"
        Me.DepartmentsBindingSource.DataSource = Me.MyDataset
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(61, 4)
        '
        'DepartmentsTableAdapter
        '
        Me.DepartmentsTableAdapter.ClearBeforeFill = True
        '
        'VacancyAppList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(802, 454)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "VacancyAppList"
        Me.Text = "Vacancy Application List"
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.StatusGroupBox.ResumeLayout(False)
        Me.StatusGroupBox.PerformLayout()
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayGradesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EmployeeDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents ActivateButton As System.Windows.Forms.Button
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents BranchesTableAdapter As MainDataSetTableAdapters.BranchesTableAdapter
    Friend WithEvents DesignationsTableAdapter As MainDataSetTableAdapters.DesignationsTableAdapter
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents PayGradesTableAdapter As MainDataSetTableAdapters.PayGradesTableAdapter
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents EnterPayslipButton As System.Windows.Forms.Button
    Friend WithEvents PayslipListButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents DesignationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayGradesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents EmployeeDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BranchesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents DepartmentsTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents ShortListButton As System.Windows.Forms.Button
    Friend WithEvents StatusGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents RejectedRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ShortListedRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PendingRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents BothRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents DataGridViewCheckBoxColumn8 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents VacancyAppDataGridViewEmployeeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VacancyAppDataGridViewTitleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewImageColumn1 As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VacancyAppDataGridViewDesigID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents VacancyAppDataGridViewPayGrdID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents VacancyAppDataGridViewActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn2 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn3 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn4 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn5 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VacancyAppDataGridBranchID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents VacancyAppDataGridViewDeptID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DepartmentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DataGridViewCheckBoxColumn6 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn7 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn17 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn20 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn24 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn9 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn10 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn11 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn12 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn13 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn14 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn15 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn16 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn25 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn17 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn18 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn19 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn20 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn21 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn22 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn23 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn24 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn25 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn26 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn27 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents VacancyAppStatusDataGridViewVacancyAppStatusID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn29 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
