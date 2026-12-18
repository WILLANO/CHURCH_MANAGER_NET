<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LeaveAppList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(LeaveAppList))
        Me.CloneBtn = New System.Windows.Forms.Button()
        Me.EditBtn = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.LeaveTypesButton = New System.Windows.Forms.Button()
        Me.AwardLeaveBtn = New System.Windows.Forms.Button()
        Me.StatusGroupBox = New System.Windows.Forms.GroupBox()
        Me.AllRadioButton = New System.Windows.Forms.RadioButton()
        Me.RejectedRadioButton = New System.Windows.Forms.RadioButton()
        Me.AwardedRadioButton = New System.Windows.Forms.RadioButton()
        Me.PendingRadioButton = New System.Windows.Forms.RadioButton()
        Me.AddBtn = New System.Windows.Forms.Button()
        Me.DeleteBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.LeaveAppDataGridView = New System.Windows.Forms.DataGridView()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.LeaveTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveAppStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveAppBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveAppTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LeaveAppTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.LeaveTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LeaveTypesTableAdapter()
        Me.LeaveAppStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.LeaveAppStatusTableAdapter()
        Me.LeaveAppDataGridViewLeaveAppID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LeaveAppDataGridViewEmpID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.LeaveAppDataGridViewLTypeID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LeaveAppDataGridViewLeaveAppStatusID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.StatusGroupBox.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.LeaveAppDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LeaveTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LeaveAppStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LeaveAppBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloneBtn
        '
        Me.CloneBtn.Location = New System.Drawing.Point(18, 64)
        Me.CloneBtn.Name = "CloneBtn"
        Me.CloneBtn.Size = New System.Drawing.Size(75, 23)
        Me.CloneBtn.TabIndex = 3
        Me.CloneBtn.Text = "Clone"
        Me.CloneBtn.UseVisualStyleBackColor = True
        '
        'EditBtn
        '
        Me.EditBtn.Location = New System.Drawing.Point(18, 35)
        Me.EditBtn.Name = "EditBtn"
        Me.EditBtn.Size = New System.Drawing.Size(75, 23)
        Me.EditBtn.TabIndex = 2
        Me.EditBtn.Text = "Edit"
        Me.EditBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.LeaveTypesButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AwardLeaveBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.StatusGroupBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddBtn)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(113, 452)
        Me.SplitContainer2.SplitterDistance = 381
        Me.SplitContainer2.TabIndex = 0
        '
        'LeaveTypesButton
        '
        Me.LeaveTypesButton.Location = New System.Drawing.Point(18, 244)
        Me.LeaveTypesButton.Name = "LeaveTypesButton"
        Me.LeaveTypesButton.Size = New System.Drawing.Size(78, 23)
        Me.LeaveTypesButton.TabIndex = 18
        Me.LeaveTypesButton.Text = "Leave Types"
        Me.LeaveTypesButton.UseVisualStyleBackColor = True
        '
        'AwardLeaveBtn
        '
        Me.AwardLeaveBtn.Location = New System.Drawing.Point(18, 215)
        Me.AwardLeaveBtn.Name = "AwardLeaveBtn"
        Me.AwardLeaveBtn.Size = New System.Drawing.Size(78, 23)
        Me.AwardLeaveBtn.TabIndex = 17
        Me.AwardLeaveBtn.Text = "Award"
        Me.AwardLeaveBtn.UseVisualStyleBackColor = True
        '
        'StatusGroupBox
        '
        Me.StatusGroupBox.Controls.Add(Me.AllRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.RejectedRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.AwardedRadioButton)
        Me.StatusGroupBox.Controls.Add(Me.PendingRadioButton)
        Me.StatusGroupBox.Location = New System.Drawing.Point(10, 104)
        Me.StatusGroupBox.Name = "StatusGroupBox"
        Me.StatusGroupBox.Size = New System.Drawing.Size(86, 103)
        Me.StatusGroupBox.TabIndex = 16
        Me.StatusGroupBox.TabStop = False
        Me.StatusGroupBox.Text = "Status"
        '
        'AllRadioButton
        '
        Me.AllRadioButton.AutoSize = True
        Me.AllRadioButton.Location = New System.Drawing.Point(6, 85)
        Me.AllRadioButton.Name = "AllRadioButton"
        Me.AllRadioButton.Size = New System.Drawing.Size(36, 17)
        Me.AllRadioButton.TabIndex = 3
        Me.AllRadioButton.Text = "All"
        Me.AllRadioButton.UseVisualStyleBackColor = True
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
        'AwardedRadioButton
        '
        Me.AwardedRadioButton.AutoSize = True
        Me.AwardedRadioButton.Location = New System.Drawing.Point(6, 39)
        Me.AwardedRadioButton.Name = "AwardedRadioButton"
        Me.AwardedRadioButton.Size = New System.Drawing.Size(67, 17)
        Me.AwardedRadioButton.TabIndex = 1
        Me.AwardedRadioButton.Text = "Awarded"
        Me.AwardedRadioButton.UseVisualStyleBackColor = True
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
        'AddBtn
        '
        Me.AddBtn.Location = New System.Drawing.Point(18, 6)
        Me.AddBtn.Name = "AddBtn"
        Me.AddBtn.Size = New System.Drawing.Size(75, 23)
        Me.AddBtn.TabIndex = 1
        Me.AddBtn.Text = "Add"
        Me.AddBtn.UseVisualStyleBackColor = True
        '
        'DeleteBtn
        '
        Me.DeleteBtn.Location = New System.Drawing.Point(18, 34)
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
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.LeaveAppDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(798, 456)
        Me.SplitContainer1.SplitterDistance = 677
        Me.SplitContainer1.TabIndex = 2
        '
        'LeaveAppDataGridView
        '
        Me.LeaveAppDataGridView.AllowUserToAddRows = False
        Me.LeaveAppDataGridView.AllowUserToDeleteRows = False
        Me.LeaveAppDataGridView.AllowUserToOrderColumns = True
        Me.LeaveAppDataGridView.AutoGenerateColumns = False
        Me.LeaveAppDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.LeaveAppDataGridViewLeaveAppID, Me.LeaveAppDataGridViewEmpID, Me.LeaveAppDataGridViewLTypeID, Me.DataGridViewTextBoxColumn6, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10, Me.DataGridViewTextBoxColumn11, Me.DataGridViewTextBoxColumn12, Me.DataGridViewTextBoxColumn13, Me.LeaveAppDataGridViewLeaveAppStatusID, Me.DataGridViewTextBoxColumn15})
        Me.LeaveAppDataGridView.DataSource = Me.LeaveAppBindingSource
        Me.LeaveAppDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LeaveAppDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.LeaveAppDataGridView.Name = "LeaveAppDataGridView"
        Me.LeaveAppDataGridView.ReadOnly = True
        Me.LeaveAppDataGridView.RowHeadersVisible = False
        Me.LeaveAppDataGridView.Size = New System.Drawing.Size(673, 452)
        Me.LeaveAppDataGridView.TabIndex = 0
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
        'LeaveTypesBindingSource
        '
        Me.LeaveTypesBindingSource.DataMember = "LeaveTypes"
        Me.LeaveTypesBindingSource.DataSource = Me.MyDataset
        '
        'LeaveAppStatusBindingSource
        '
        Me.LeaveAppStatusBindingSource.DataMember = "LeaveAppStatus"
        Me.LeaveAppStatusBindingSource.DataSource = Me.MyDataset
        '
        'LeaveAppBindingSource
        '
        Me.LeaveAppBindingSource.DataMember = "LeaveApp"
        Me.LeaveAppBindingSource.DataSource = Me.MyDataset
        '
        'LeaveAppTableAdapter
        '
        Me.LeaveAppTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'LeaveTypesTableAdapter
        '
        Me.LeaveTypesTableAdapter.ClearBeforeFill = True
        '
        'LeaveAppStatusTableAdapter
        '
        Me.LeaveAppStatusTableAdapter.ClearBeforeFill = True
        '
        'LeaveAppDataGridViewLeaveAppID
        '
        Me.LeaveAppDataGridViewLeaveAppID.DataPropertyName = "LeaveAppID"
        Me.LeaveAppDataGridViewLeaveAppID.HeaderText = "LeaveAppID"
        Me.LeaveAppDataGridViewLeaveAppID.Name = "LeaveAppDataGridViewLeaveAppID"
        Me.LeaveAppDataGridViewLeaveAppID.ReadOnly = True
        Me.LeaveAppDataGridViewLeaveAppID.Visible = False
        '
        'LeaveAppDataGridViewEmpID
        '
        Me.LeaveAppDataGridViewEmpID.DataPropertyName = "EmpID"
        Me.LeaveAppDataGridViewEmpID.DataSource = Me.EmployeeBindingSource
        Me.LeaveAppDataGridViewEmpID.DisplayMember = "Surname"
        Me.LeaveAppDataGridViewEmpID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.LeaveAppDataGridViewEmpID.HeaderText = "Employee"
        Me.LeaveAppDataGridViewEmpID.Name = "LeaveAppDataGridViewEmpID"
        Me.LeaveAppDataGridViewEmpID.ReadOnly = True
        Me.LeaveAppDataGridViewEmpID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.LeaveAppDataGridViewEmpID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.LeaveAppDataGridViewEmpID.ValueMember = "EmployeeID"
        Me.LeaveAppDataGridViewEmpID.Width = 130
        '
        'LeaveAppDataGridViewLTypeID
        '
        Me.LeaveAppDataGridViewLTypeID.DataPropertyName = "LTypeID"
        Me.LeaveAppDataGridViewLTypeID.DataSource = Me.LeaveTypesBindingSource
        Me.LeaveAppDataGridViewLTypeID.DisplayMember = "LType"
        Me.LeaveAppDataGridViewLTypeID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.LeaveAppDataGridViewLTypeID.HeaderText = "Leave Type"
        Me.LeaveAppDataGridViewLTypeID.Name = "LeaveAppDataGridViewLTypeID"
        Me.LeaveAppDataGridViewLTypeID.ReadOnly = True
        Me.LeaveAppDataGridViewLTypeID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.LeaveAppDataGridViewLTypeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.LeaveAppDataGridViewLTypeID.ValueMember = "LeaveTypeID"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "AppNo"
        Me.DataGridViewTextBoxColumn6.HeaderText = "Application No"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        Me.DataGridViewTextBoxColumn6.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "StartDate"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Start Date"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "EndDate"
        Me.DataGridViewTextBoxColumn10.HeaderText = "End Date"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "AStartDate"
        Me.DataGridViewTextBoxColumn11.HeaderText = "Awarded Start Date"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        Me.DataGridViewTextBoxColumn11.ReadOnly = True
        Me.DataGridViewTextBoxColumn11.Width = 130
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "AEndDate"
        Me.DataGridViewTextBoxColumn12.HeaderText = "Awarded End Date"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        Me.DataGridViewTextBoxColumn12.ReadOnly = True
        Me.DataGridViewTextBoxColumn12.Width = 130
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn13.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        Me.DataGridViewTextBoxColumn13.ReadOnly = True
        Me.DataGridViewTextBoxColumn13.Width = 150
        '
        'LeaveAppDataGridViewLeaveAppStatusID
        '
        Me.LeaveAppDataGridViewLeaveAppStatusID.DataPropertyName = "LeaveAppStatusID"
        Me.LeaveAppDataGridViewLeaveAppStatusID.DataSource = Me.LeaveAppStatusBindingSource
        Me.LeaveAppDataGridViewLeaveAppStatusID.DisplayMember = "Status"
        Me.LeaveAppDataGridViewLeaveAppStatusID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.LeaveAppDataGridViewLeaveAppStatusID.HeaderText = "Leave App Status"
        Me.LeaveAppDataGridViewLeaveAppStatusID.Name = "LeaveAppDataGridViewLeaveAppStatusID"
        Me.LeaveAppDataGridViewLeaveAppStatusID.ReadOnly = True
        Me.LeaveAppDataGridViewLeaveAppStatusID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.LeaveAppDataGridViewLeaveAppStatusID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.LeaveAppDataGridViewLeaveAppStatusID.ValueMember = "LeaveAppStatusID"
        Me.LeaveAppDataGridViewLeaveAppStatusID.Width = 120
        '
        'DataGridViewTextBoxColumn15
        '
        Me.DataGridViewTextBoxColumn15.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn15.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15"
        Me.DataGridViewTextBoxColumn15.ReadOnly = True
        Me.DataGridViewTextBoxColumn15.Visible = False
        '
        'LeaveAppList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(798, 456)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "LeaveAppList"
        Me.Text = "Leave Application List"
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.StatusGroupBox.ResumeLayout(False)
        Me.StatusGroupBox.PerformLayout()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.LeaveAppDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LeaveTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LeaveAppStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LeaveAppBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CloneBtn As System.Windows.Forms.Button
    Friend WithEvents EditBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents AddBtn As System.Windows.Forms.Button
    Friend WithEvents DeleteBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents StatusGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents AllRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents RejectedRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents AwardedRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PendingRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents AwardLeaveBtn As System.Windows.Forms.Button
    Friend WithEvents LeaveAppDataGridViewStatusID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LeaveAppBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveAppTableAdapter As MainDataSetTableAdapters.LeaveAppTableAdapter
    Friend WithEvents LeaveAppDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents LeaveTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveTypesTableAdapter As MainDataSetTableAdapters.LeaveTypesTableAdapter
    Friend WithEvents LeaveAppStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveAppStatusTableAdapter As MainDataSetTableAdapters.LeaveAppStatusTableAdapter
    Friend WithEvents LeaveTypesButton As System.Windows.Forms.Button
    Friend WithEvents LeaveAppDataGridViewLeaveAppID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LeaveAppDataGridViewEmpID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents LeaveAppDataGridViewLTypeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LeaveAppDataGridViewLeaveAppStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
