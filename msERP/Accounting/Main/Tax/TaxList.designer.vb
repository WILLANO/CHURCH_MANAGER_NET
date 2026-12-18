<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TaxList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TaxList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.TaxCodeDataGridView = New System.Windows.Forms.DataGridView()
        Me.TaxCodeDataGridTaxID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TaxCodeDataGridShortCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TaxCodeDataGridLongName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TaxCodeDataGridRate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TaxCodeDataGridLastEdited = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.TaxCodeDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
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
        Me.SplitContainer1.TabIndex = 25
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.TaxCodeDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(640, 416)
        Me.Panel2.TabIndex = 0
        '
        'TaxCodeDataGridView
        '
        Me.TaxCodeDataGridView.AllowUserToAddRows = False
        Me.TaxCodeDataGridView.AllowUserToDeleteRows = False
        Me.TaxCodeDataGridView.AllowUserToOrderColumns = True
        Me.TaxCodeDataGridView.AutoGenerateColumns = False
        Me.TaxCodeDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.TaxCodeDataGridTaxID, Me.TaxCodeDataGridShortCode, Me.TaxCodeDataGridLongName, Me.TaxCodeDataGridRate, Me.TaxCodeDataGridLastEdited})
        Me.TaxCodeDataGridView.DataSource = Me.TaxCodeBindingSource
        Me.TaxCodeDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TaxCodeDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.TaxCodeDataGridView.Name = "TaxCodeDataGridView"
        Me.TaxCodeDataGridView.ReadOnly = True
        Me.TaxCodeDataGridView.RowHeadersVisible = False
        Me.TaxCodeDataGridView.Size = New System.Drawing.Size(636, 412)
        Me.TaxCodeDataGridView.TabIndex = 0
        '
        'TaxCodeDataGridTaxID
        '
        Me.TaxCodeDataGridTaxID.DataPropertyName = "TaxID"
        Me.TaxCodeDataGridTaxID.HeaderText = "TaxID"
        Me.TaxCodeDataGridTaxID.Name = "TaxCodeDataGridTaxID"
        Me.TaxCodeDataGridTaxID.ReadOnly = True
        Me.TaxCodeDataGridTaxID.Visible = False
        '
        'TaxCodeDataGridShortCode
        '
        Me.TaxCodeDataGridShortCode.DataPropertyName = "ShortCode"
        Me.TaxCodeDataGridShortCode.HeaderText = "Short Code"
        Me.TaxCodeDataGridShortCode.Name = "TaxCodeDataGridShortCode"
        Me.TaxCodeDataGridShortCode.ReadOnly = True
        '
        'TaxCodeDataGridLongName
        '
        Me.TaxCodeDataGridLongName.DataPropertyName = "LongName"
        Me.TaxCodeDataGridLongName.HeaderText = "Long Name"
        Me.TaxCodeDataGridLongName.Name = "TaxCodeDataGridLongName"
        Me.TaxCodeDataGridLongName.ReadOnly = True
        Me.TaxCodeDataGridLongName.Width = 130
        '
        'TaxCodeDataGridRate
        '
        Me.TaxCodeDataGridRate.DataPropertyName = "Rate"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N2"
        DataGridViewCellStyle1.NullValue = "0.00"
        Me.TaxCodeDataGridRate.DefaultCellStyle = DataGridViewCellStyle1
        Me.TaxCodeDataGridRate.HeaderText = "Rate"
        Me.TaxCodeDataGridRate.Name = "TaxCodeDataGridRate"
        Me.TaxCodeDataGridRate.ReadOnly = True
        '
        'TaxCodeDataGridLastEdited
        '
        Me.TaxCodeDataGridLastEdited.DataPropertyName = "LastEdited"
        Me.TaxCodeDataGridLastEdited.HeaderText = "LastEdited"
        Me.TaxCodeDataGridLastEdited.Name = "TaxCodeDataGridLastEdited"
        Me.TaxCodeDataGridLastEdited.ReadOnly = True
        Me.TaxCodeDataGridLastEdited.Visible = False
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'TaxList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 416)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "TaxList"
        Me.Text = " Taxations"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.TaxCodeDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents TaxCodeDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TaxCodeDataGridTaxID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxCodeDataGridShortCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxCodeDataGridLongName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxCodeDataGridRate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TaxCodeDataGridLastEdited As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
