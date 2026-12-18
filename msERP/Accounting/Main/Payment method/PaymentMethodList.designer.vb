<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PaymentMethodList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PaymentMethodList))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PymtMethodDataGridView = New System.Windows.Forms.DataGridView()
        Me.PymtMethodDataGridPymtMethodID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PymtMethodDataGridPymtMethod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PymtMethodDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PymtMethodBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.PymtMethodTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PymtMethodTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PymtMethodDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 416)
        Me.Panel1.TabIndex = 0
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(94, 412)
        Me.SplitContainer2.SplitterDistance = 320
        Me.SplitContainer2.TabIndex = 11
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(7, 12)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(7, 41)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(7, 12)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.PymtMethodDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(640, 416)
        Me.Panel2.TabIndex = 0
        '
        'PymtMethodDataGridView
        '
        Me.PymtMethodDataGridView.AllowUserToAddRows = False
        Me.PymtMethodDataGridView.AllowUserToDeleteRows = False
        Me.PymtMethodDataGridView.AllowUserToOrderColumns = True
        Me.PymtMethodDataGridView.AutoGenerateColumns = False
        Me.PymtMethodDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PymtMethodDataGridPymtMethodID, Me.PymtMethodDataGridPymtMethod, Me.PymtMethodDataGridLastUpdated})
        Me.PymtMethodDataGridView.DataSource = Me.PymtMethodBindingSource
        Me.PymtMethodDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PymtMethodDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.PymtMethodDataGridView.Name = "PymtMethodDataGridView"
        Me.PymtMethodDataGridView.ReadOnly = True
        Me.PymtMethodDataGridView.RowHeadersVisible = False
        Me.PymtMethodDataGridView.Size = New System.Drawing.Size(636, 412)
        Me.PymtMethodDataGridView.TabIndex = 0
        '
        'PymtMethodDataGridPymtMethodID
        '
        Me.PymtMethodDataGridPymtMethodID.DataPropertyName = "PymtMethodID"
        Me.PymtMethodDataGridPymtMethodID.HeaderText = "PymtMethodID"
        Me.PymtMethodDataGridPymtMethodID.Name = "PymtMethodDataGridPymtMethodID"
        Me.PymtMethodDataGridPymtMethodID.ReadOnly = True
        Me.PymtMethodDataGridPymtMethodID.Visible = False
        '
        'PymtMethodDataGridPymtMethod
        '
        Me.PymtMethodDataGridPymtMethod.DataPropertyName = "PymtMethod"
        Me.PymtMethodDataGridPymtMethod.HeaderText = "Payment Method"
        Me.PymtMethodDataGridPymtMethod.Name = "PymtMethodDataGridPymtMethod"
        Me.PymtMethodDataGridPymtMethod.ReadOnly = True
        Me.PymtMethodDataGridPymtMethod.Width = 250
        '
        'PymtMethodDataGridLastUpdated
        '
        Me.PymtMethodDataGridLastUpdated.DataPropertyName = "LastUpdated"
        Me.PymtMethodDataGridLastUpdated.HeaderText = "LastUpdated"
        Me.PymtMethodDataGridLastUpdated.Name = "PymtMethodDataGridLastUpdated"
        Me.PymtMethodDataGridLastUpdated.ReadOnly = True
        Me.PymtMethodDataGridLastUpdated.Visible = False
        '
        'PymtMethodBindingSource
        '
        Me.PymtMethodBindingSource.DataMember = "PymtMethod"
        Me.PymtMethodBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PymtMethodTableAdapter
        '
        Me.PymtMethodTableAdapter.ClearBeforeFill = True
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.Panel2)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Panel1)
        Me.SplitContainer1.Size = New System.Drawing.Size(742, 416)
        Me.SplitContainer1.SplitterDistance = 640
        Me.SplitContainer1.TabIndex = 24
        '
        'PaymentMethodList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 416)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "PaymentMethodList"
        Me.Text = " Payment Method List"
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.PymtMethodDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PymtMethodBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents PymtMethodBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PymtMethodTableAdapter As MainDataSetTableAdapters.PymtMethodTableAdapter
    Friend WithEvents PymtMethodDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents PymtMethodDataGridPymtMethodID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PymtMethodDataGridPymtMethod As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PymtMethodDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
End Class
