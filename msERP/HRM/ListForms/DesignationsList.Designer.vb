<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DesignationsList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(DesignationsList))
        Me.CloneBtn = New System.Windows.Forms.Button()
        Me.DeleteBtn = New System.Windows.Forms.Button()
        Me.AddBtn = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.EditBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.DesignationsDataGridView = New System.Windows.Forms.DataGridView()
        Me.DesignationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.DesignationsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DesignationsTableAdapter()
        Me.DesignationDataGridViewDesignationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DesignationDataGridViewDesig = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.DesignationsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CloneBtn
        '
        Me.CloneBtn.Location = New System.Drawing.Point(5, 64)
        Me.CloneBtn.Name = "CloneBtn"
        Me.CloneBtn.Size = New System.Drawing.Size(75, 23)
        Me.CloneBtn.TabIndex = 3
        Me.CloneBtn.Text = "Clone"
        Me.CloneBtn.UseVisualStyleBackColor = True
        '
        'DeleteBtn
        '
        Me.DeleteBtn.Location = New System.Drawing.Point(5, 34)
        Me.DeleteBtn.Name = "DeleteBtn"
        Me.DeleteBtn.Size = New System.Drawing.Size(75, 23)
        Me.DeleteBtn.TabIndex = 0
        Me.DeleteBtn.Text = "Delete"
        Me.DeleteBtn.UseVisualStyleBackColor = True
        '
        'AddBtn
        '
        Me.AddBtn.Location = New System.Drawing.Point(5, 6)
        Me.AddBtn.Name = "AddBtn"
        Me.AddBtn.Size = New System.Drawing.Size(75, 23)
        Me.AddBtn.TabIndex = 1
        Me.AddBtn.Text = "Add"
        Me.AddBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddBtn)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 262)
        Me.SplitContainer2.SplitterDistance = 191
        Me.SplitContainer2.TabIndex = 0
        '
        'EditBtn
        '
        Me.EditBtn.Location = New System.Drawing.Point(5, 35)
        Me.EditBtn.Name = "EditBtn"
        Me.EditBtn.Size = New System.Drawing.Size(75, 23)
        Me.EditBtn.TabIndex = 2
        Me.EditBtn.Text = "Edit"
        Me.EditBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.DesignationsDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(440, 266)
        Me.SplitContainer1.SplitterDistance = 350
        Me.SplitContainer1.TabIndex = 3
        '
        'DesignationsDataGridView
        '
        Me.DesignationsDataGridView.AllowUserToAddRows = False
        Me.DesignationsDataGridView.AllowUserToDeleteRows = False
        Me.DesignationsDataGridView.AllowUserToOrderColumns = True
        Me.DesignationsDataGridView.AutoGenerateColumns = False
        Me.DesignationsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DesignationDataGridViewDesignationID, Me.DesignationDataGridViewDesig, Me.DataGridViewTextBoxColumn3})
        Me.DesignationsDataGridView.DataSource = Me.DesignationsBindingSource
        Me.DesignationsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DesignationsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.DesignationsDataGridView.Name = "DesignationsDataGridView"
        Me.DesignationsDataGridView.ReadOnly = True
        Me.DesignationsDataGridView.RowHeadersVisible = False
        Me.DesignationsDataGridView.Size = New System.Drawing.Size(346, 262)
        Me.DesignationsDataGridView.TabIndex = 0
        '
        'DesignationsBindingSource
        '
        Me.DesignationsBindingSource.DataMember = "Designations"
        Me.DesignationsBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DesignationsTableAdapter
        '
        Me.DesignationsTableAdapter.ClearBeforeFill = True
        '
        'DesignationDataGridViewDesignationID
        '
        Me.DesignationDataGridViewDesignationID.DataPropertyName = "DesignationID"
        Me.DesignationDataGridViewDesignationID.HeaderText = "DesignationID"
        Me.DesignationDataGridViewDesignationID.Name = "DesignationDataGridViewDesignationID"
        Me.DesignationDataGridViewDesignationID.ReadOnly = True
        Me.DesignationDataGridViewDesignationID.Visible = False
        '
        'DesignationDataGridViewDesig
        '
        Me.DesignationDataGridViewDesig.DataPropertyName = "Desig"
        Me.DesignationDataGridViewDesig.HeaderText = "Designation"
        Me.DesignationDataGridViewDesig.Name = "DesignationDataGridViewDesig"
        Me.DesignationDataGridViewDesig.ReadOnly = True
        Me.DesignationDataGridViewDesig.Width = 300
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "LastUpdated"
        Me.DataGridViewTextBoxColumn3.HeaderText = "LastUpdated"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        Me.DataGridViewTextBoxColumn3.Visible = False
        '
        'DesignationsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(440, 266)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "DesignationsList"
        Me.Text = "Designations List"
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.DesignationsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CloneBtn As System.Windows.Forms.Button
    Friend WithEvents DeleteBtn As System.Windows.Forms.Button
    Friend WithEvents AddBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents EditBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents DesignationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DesignationsTableAdapter As MainDataSetTableAdapters.DesignationsTableAdapter
    Friend WithEvents DesignationsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents DesignationDataGridViewDesignationID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DesignationDataGridViewDesig As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
