<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AssignmentsList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AssignmentsList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AssignmentsDataGridView = New System.Windows.Forms.DataGridView()
        Me.AssignmentTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.AssignmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneBtn = New System.Windows.Forms.Button()
        Me.EditBtn = New System.Windows.Forms.Button()
        Me.AddBtn = New System.Windows.Forms.Button()
        Me.DeleteBtn = New System.Windows.Forms.Button()
        Me.AssignmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentsTableAdapter()
        Me.AssignmentTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentTypesTableAdapter()
        Me.AssignmentDataGridViewAssignmentID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AssignmentDataGridViewAssmntTypeID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.AssignmentsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssignmentsDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(571, 315)
        Me.SplitContainer1.SplitterDistance = 474
        Me.SplitContainer1.TabIndex = 0
        '
        'AssignmentsDataGridView
        '
        Me.AssignmentsDataGridView.AllowUserToAddRows = False
        Me.AssignmentsDataGridView.AllowUserToDeleteRows = False
        Me.AssignmentsDataGridView.AllowUserToOrderColumns = True
        Me.AssignmentsDataGridView.AutoGenerateColumns = False
        Me.AssignmentsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.AssignmentDataGridViewAssignmentID, Me.DataGridViewTextBoxColumn3, Me.AssignmentDataGridViewAssmntTypeID, Me.DataGridViewTextBoxColumn7, Me.DataGridViewTextBoxColumn8, Me.DataGridViewTextBoxColumn9, Me.DataGridViewTextBoxColumn10})
        Me.AssignmentsDataGridView.DataSource = Me.AssignmentsBindingSource
        Me.AssignmentsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AssignmentsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.AssignmentsDataGridView.Name = "AssignmentsDataGridView"
        Me.AssignmentsDataGridView.ReadOnly = True
        Me.AssignmentsDataGridView.RowHeadersVisible = False
        Me.AssignmentsDataGridView.Size = New System.Drawing.Size(472, 313)
        Me.AssignmentsDataGridView.TabIndex = 0
        '
        'AssignmentTypesBindingSource
        '
        Me.AssignmentTypesBindingSource.DataMember = "AssignmentTypes"
        Me.AssignmentTypesBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AssignmentsBindingSource
        '
        Me.AssignmentsBindingSource.DataMember = "Assignments"
        Me.AssignmentsBindingSource.DataSource = Me.MyDataset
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddBtn)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(91, 313)
        Me.SplitContainer2.SplitterDistance = 266
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneBtn
        '
        Me.CloneBtn.Location = New System.Drawing.Point(5, 69)
        Me.CloneBtn.Name = "CloneBtn"
        Me.CloneBtn.Size = New System.Drawing.Size(75, 23)
        Me.CloneBtn.TabIndex = 2
        Me.CloneBtn.Text = "Clone"
        Me.CloneBtn.UseVisualStyleBackColor = True
        '
        'EditBtn
        '
        Me.EditBtn.Location = New System.Drawing.Point(5, 40)
        Me.EditBtn.Name = "EditBtn"
        Me.EditBtn.Size = New System.Drawing.Size(75, 23)
        Me.EditBtn.TabIndex = 1
        Me.EditBtn.Text = "Edit"
        Me.EditBtn.UseVisualStyleBackColor = True
        '
        'AddBtn
        '
        Me.AddBtn.Location = New System.Drawing.Point(5, 11)
        Me.AddBtn.Name = "AddBtn"
        Me.AddBtn.Size = New System.Drawing.Size(75, 23)
        Me.AddBtn.TabIndex = 0
        Me.AddBtn.Text = "Add"
        Me.AddBtn.UseVisualStyleBackColor = True
        '
        'DeleteBtn
        '
        Me.DeleteBtn.Location = New System.Drawing.Point(5, 9)
        Me.DeleteBtn.Name = "DeleteBtn"
        Me.DeleteBtn.Size = New System.Drawing.Size(75, 23)
        Me.DeleteBtn.TabIndex = 0
        Me.DeleteBtn.Text = "Delete"
        Me.DeleteBtn.UseVisualStyleBackColor = True
        '
        'AssignmentsTableAdapter
        '
        Me.AssignmentsTableAdapter.ClearBeforeFill = True
        '
        'AssignmentTypesTableAdapter
        '
        Me.AssignmentTypesTableAdapter.ClearBeforeFill = True
        '
        'AssignmentDataGridViewAssignmentID
        '
        Me.AssignmentDataGridViewAssignmentID.DataPropertyName = "AssignmentID"
        Me.AssignmentDataGridViewAssignmentID.HeaderText = "AssignmentID"
        Me.AssignmentDataGridViewAssignmentID.Name = "AssignmentDataGridViewAssignmentID"
        Me.AssignmentDataGridViewAssignmentID.ReadOnly = True
        Me.AssignmentDataGridViewAssignmentID.Visible = False
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "Assmnt"
        Me.DataGridViewTextBoxColumn3.HeaderText = "Assignment"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn3.Width = 120
        '
        'AssignmentDataGridViewAssmntTypeID
        '
        Me.AssignmentDataGridViewAssmntTypeID.DataPropertyName = "AssmntTypeID"
        Me.AssignmentDataGridViewAssmntTypeID.DataSource = Me.AssignmentTypesBindingSource
        Me.AssignmentDataGridViewAssmntTypeID.DisplayMember = "AssmntType"
        Me.AssignmentDataGridViewAssmntTypeID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.AssignmentDataGridViewAssmntTypeID.HeaderText = "Assignment Type"
        Me.AssignmentDataGridViewAssmntTypeID.Name = "AssignmentDataGridViewAssmntTypeID"
        Me.AssignmentDataGridViewAssmntTypeID.ReadOnly = True
        Me.AssignmentDataGridViewAssmntTypeID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AssignmentDataGridViewAssmntTypeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.AssignmentDataGridViewAssmntTypeID.ValueMember = "AssmntTypeID"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "StartDate"
        DataGridViewCellStyle1.Format = "d"
        Me.DataGridViewTextBoxColumn7.DefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewTextBoxColumn7.HeaderText = "Start Date"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.ReadOnly = True
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "CompletionDate"
        DataGridViewCellStyle2.Format = "d"
        Me.DataGridViewTextBoxColumn8.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn8.HeaderText = "Completion Date"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        Me.DataGridViewTextBoxColumn8.ReadOnly = True
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "Description"
        Me.DataGridViewTextBoxColumn9.HeaderText = "Description"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        Me.DataGridViewTextBoxColumn9.ReadOnly = True
        Me.DataGridViewTextBoxColumn9.Width = 200
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn10.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        Me.DataGridViewTextBoxColumn10.ReadOnly = True
        Me.DataGridViewTextBoxColumn10.Visible = False
        '
        'AssignmentsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(571, 315)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AssignmentsList"
        Me.Text = "Assignment List"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.AssignmentsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents DataGridViewTextBoxColumn2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewCheckBoxColumn1 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CloneBtn As System.Windows.Forms.Button
    Friend WithEvents EditBtn As System.Windows.Forms.Button
    Friend WithEvents AddBtn As System.Windows.Forms.Button
    Friend WithEvents DeleteBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataset
    Friend WithEvents AssignmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsTableAdapter As MainDatasetTableAdapters.AssignmentsTableAdapter
    Friend WithEvents AssignmentsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AssignmentTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentTypesTableAdapter As MainDatasetTableAdapters.AssignmentTypesTableAdapter
    Friend WithEvents AssignmentDataGridViewAssignmentID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AssignmentDataGridViewAssmntTypeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
