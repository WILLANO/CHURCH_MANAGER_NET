<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AnnDetailsList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnnDetailsList))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.AnnDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AnnDetailsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnnDetailsTableAdapter()
        Me.PayrollMonthBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollMonthTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollMonthTableAdapter()
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.AnniversaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AnniversaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnniversaryTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AnnDetailsDataGridView = New System.Windows.Forms.DataGridView()
        Me.AnnDetailIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AnnIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AnnID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.YearID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.MonthID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.EmployeeIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DescriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AnnDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AppliedDataGridViewCheckBoxColumn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.YearIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MonthIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LastUpdatedDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DelButton = New System.Windows.Forms.Button()
        Me.DismissAllButton = New System.Windows.Forms.Button()
        Me.DismissButton = New System.Windows.Forms.Button()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.AnnDetailsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'AnnDetailsBindingSource
        '
        Me.AnnDetailsBindingSource.DataMember = "AnnDetails"
        Me.AnnDetailsBindingSource.DataSource = Me.MyDataSet
        '
        'AnnDetailsTableAdapter
        '
        Me.AnnDetailsTableAdapter.ClearBeforeFill = True
        '
        'PayrollMonthBindingSource
        '
        Me.PayrollMonthBindingSource.DataMember = "PayrollMonth"
        Me.PayrollMonthBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollMonthTableAdapter
        '
        Me.PayrollMonthTableAdapter.ClearBeforeFill = True
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
        '
        'AnniversaryBindingSource
        '
        Me.AnniversaryBindingSource.DataMember = "Anniversary"
        Me.AnniversaryBindingSource.DataSource = Me.MyDataSet
        '
        'AnniversaryTableAdapter
        '
        Me.AnniversaryTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.AnnDetailsDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(715, 391)
        Me.SplitContainer1.SplitterDistance = 625
        Me.SplitContainer1.TabIndex = 21
        '
        'AnnDetailsDataGridView
        '
        Me.AnnDetailsDataGridView.AllowUserToAddRows = False
        Me.AnnDetailsDataGridView.AllowUserToDeleteRows = False
        Me.AnnDetailsDataGridView.AllowUserToOrderColumns = True
        Me.AnnDetailsDataGridView.AutoGenerateColumns = False
        Me.AnnDetailsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.AnnDetailIDDataGridViewTextBoxColumn, Me.AnnIDDataGridViewTextBoxColumn, Me.AnnID, Me.YearID, Me.MonthID, Me.EmployeeIDDataGridViewTextBoxColumn, Me.DescriptionDataGridViewTextBoxColumn, Me.AnnDateDataGridViewTextBoxColumn, Me.AppliedDataGridViewCheckBoxColumn, Me.YearIDDataGridViewTextBoxColumn, Me.MonthIDDataGridViewTextBoxColumn, Me.LastUpdatedDataGridViewTextBoxColumn})
        Me.AnnDetailsDataGridView.DataSource = Me.AnnDetailsBindingSource
        Me.AnnDetailsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AnnDetailsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.AnnDetailsDataGridView.Name = "AnnDetailsDataGridView"
        Me.AnnDetailsDataGridView.ReadOnly = True
        Me.AnnDetailsDataGridView.RowHeadersVisible = False
        Me.AnnDetailsDataGridView.Size = New System.Drawing.Size(621, 387)
        Me.AnnDetailsDataGridView.TabIndex = 0
        '
        'AnnDetailIDDataGridViewTextBoxColumn
        '
        Me.AnnDetailIDDataGridViewTextBoxColumn.DataPropertyName = "AnnDetailID"
        Me.AnnDetailIDDataGridViewTextBoxColumn.HeaderText = "AnnDetailID"
        Me.AnnDetailIDDataGridViewTextBoxColumn.Name = "AnnDetailIDDataGridViewTextBoxColumn"
        Me.AnnDetailIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.AnnDetailIDDataGridViewTextBoxColumn.Visible = False
        '
        'AnnIDDataGridViewTextBoxColumn
        '
        Me.AnnIDDataGridViewTextBoxColumn.DataPropertyName = "AnnID"
        Me.AnnIDDataGridViewTextBoxColumn.HeaderText = "AnnID"
        Me.AnnIDDataGridViewTextBoxColumn.Name = "AnnIDDataGridViewTextBoxColumn"
        Me.AnnIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.AnnIDDataGridViewTextBoxColumn.Visible = False
        '
        'AnnID
        '
        Me.AnnID.DataPropertyName = "AnnID"
        Me.AnnID.DataSource = Me.AnniversaryBindingSource
        Me.AnnID.DisplayMember = "Anniversary"
        Me.AnnID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.AnnID.HeaderText = "Anniversary"
        Me.AnnID.Name = "AnnID"
        Me.AnnID.ReadOnly = True
        Me.AnnID.ValueMember = "AnnID"
        '
        'YearID
        '
        Me.YearID.DataPropertyName = "YearID"
        Me.YearID.DataSource = Me.PayrollYearBindingSource
        Me.YearID.DisplayMember = "PayrollYear"
        Me.YearID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.YearID.HeaderText = "Year"
        Me.YearID.Name = "YearID"
        Me.YearID.ReadOnly = True
        Me.YearID.ValueMember = "YearID"
        Me.YearID.Width = 50
        '
        'MonthID
        '
        Me.MonthID.DataPropertyName = "MonthID"
        Me.MonthID.DataSource = Me.PayrollMonthBindingSource
        Me.MonthID.DisplayMember = "MonthShort"
        Me.MonthID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.MonthID.HeaderText = "Month"
        Me.MonthID.Name = "MonthID"
        Me.MonthID.ReadOnly = True
        Me.MonthID.ValueMember = "MonthID"
        Me.MonthID.Width = 50
        '
        'EmployeeIDDataGridViewTextBoxColumn
        '
        Me.EmployeeIDDataGridViewTextBoxColumn.DataPropertyName = "EmployeeID"
        Me.EmployeeIDDataGridViewTextBoxColumn.HeaderText = "EmployeeID"
        Me.EmployeeIDDataGridViewTextBoxColumn.Name = "EmployeeIDDataGridViewTextBoxColumn"
        Me.EmployeeIDDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DescriptionDataGridViewTextBoxColumn
        '
        Me.DescriptionDataGridViewTextBoxColumn.DataPropertyName = "Description"
        Me.DescriptionDataGridViewTextBoxColumn.HeaderText = "Description"
        Me.DescriptionDataGridViewTextBoxColumn.Name = "DescriptionDataGridViewTextBoxColumn"
        Me.DescriptionDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AnnDateDataGridViewTextBoxColumn
        '
        Me.AnnDateDataGridViewTextBoxColumn.DataPropertyName = "AnnDate"
        Me.AnnDateDataGridViewTextBoxColumn.HeaderText = "AnnDate"
        Me.AnnDateDataGridViewTextBoxColumn.Name = "AnnDateDataGridViewTextBoxColumn"
        Me.AnnDateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'AppliedDataGridViewCheckBoxColumn
        '
        Me.AppliedDataGridViewCheckBoxColumn.DataPropertyName = "Applied"
        Me.AppliedDataGridViewCheckBoxColumn.HeaderText = "Applied"
        Me.AppliedDataGridViewCheckBoxColumn.Name = "AppliedDataGridViewCheckBoxColumn"
        Me.AppliedDataGridViewCheckBoxColumn.ReadOnly = True
        '
        'YearIDDataGridViewTextBoxColumn
        '
        Me.YearIDDataGridViewTextBoxColumn.DataPropertyName = "YearID"
        Me.YearIDDataGridViewTextBoxColumn.HeaderText = "YearID"
        Me.YearIDDataGridViewTextBoxColumn.Name = "YearIDDataGridViewTextBoxColumn"
        Me.YearIDDataGridViewTextBoxColumn.ReadOnly = True
        '
        'MonthIDDataGridViewTextBoxColumn
        '
        Me.MonthIDDataGridViewTextBoxColumn.DataPropertyName = "MonthID"
        Me.MonthIDDataGridViewTextBoxColumn.HeaderText = "MonthID"
        Me.MonthIDDataGridViewTextBoxColumn.Name = "MonthIDDataGridViewTextBoxColumn"
        Me.MonthIDDataGridViewTextBoxColumn.ReadOnly = True
        '
        'LastUpdatedDataGridViewTextBoxColumn
        '
        Me.LastUpdatedDataGridViewTextBoxColumn.DataPropertyName = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.HeaderText = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.Name = "LastUpdatedDataGridViewTextBoxColumn"
        Me.LastUpdatedDataGridViewTextBoxColumn.ReadOnly = True
        Me.LastUpdatedDataGridViewTextBoxColumn.Visible = False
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.DelButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DismissAllButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.DismissButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 387)
        Me.SplitContainer2.SplitterDistance = 318
        Me.SplitContainer2.TabIndex = 0
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(4, 7)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 9
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(4, 36)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 8
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DelButton
        '
        Me.DelButton.Location = New System.Drawing.Point(4, 65)
        Me.DelButton.Name = "DelButton"
        Me.DelButton.Size = New System.Drawing.Size(75, 23)
        Me.DelButton.TabIndex = 5
        Me.DelButton.Text = "Delete"
        Me.DelButton.UseVisualStyleBackColor = True
        '
        'DismissAllButton
        '
        Me.DismissAllButton.Location = New System.Drawing.Point(4, 34)
        Me.DismissAllButton.Name = "DismissAllButton"
        Me.DismissAllButton.Size = New System.Drawing.Size(75, 23)
        Me.DismissAllButton.TabIndex = 19
        Me.DismissAllButton.Text = "Dismiss All"
        Me.DismissAllButton.UseVisualStyleBackColor = True
        '
        'DismissButton
        '
        Me.DismissButton.Location = New System.Drawing.Point(4, 5)
        Me.DismissButton.Name = "DismissButton"
        Me.DismissButton.Size = New System.Drawing.Size(75, 23)
        Me.DismissButton.TabIndex = 1
        Me.DismissButton.Text = "Dismiss"
        Me.DismissButton.UseVisualStyleBackColor = True
        '
        'AnnDetailsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(715, 391)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AnnDetailsList"
        Me.Text = "Anniversary Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollMonthBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.AnnDetailsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents AnnDetailsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AnnDetailsTableAdapter As MainDataSetTableAdapters.AnnDetailsTableAdapter
    Friend WithEvents PayrollMonthBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollMonthTableAdapter As MainDataSetTableAdapters.PayrollMonthTableAdapter
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents AnniversaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AnniversaryTableAdapter As MainDataSetTableAdapters.AnniversaryTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents AnnDetailsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents DelButton As System.Windows.Forms.Button
    Friend WithEvents DismissAllButton As System.Windows.Forms.Button
    Friend WithEvents DismissButton As System.Windows.Forms.Button
    Friend WithEvents AnnDetailIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AnnIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AnnID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents YearID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents MonthID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents EmployeeIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DescriptionDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AnnDateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AppliedDataGridViewCheckBoxColumn As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents YearIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MonthIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LastUpdatedDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
