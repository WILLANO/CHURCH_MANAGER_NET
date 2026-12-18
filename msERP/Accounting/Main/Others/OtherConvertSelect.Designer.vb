<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OtherConvertSelect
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OtherConvertSelect))
        Me.ClientCategComboBox = New System.Windows.Forms.ComboBox()
        Me.ClientCategoryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MainDataSet = New ChurchManagement.MainDataSet()
        Me.ClientLabel = New System.Windows.Forms.Label()
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.OK_Button = New System.Windows.Forms.Button()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ClientCategoryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ClientCategoryTableAdapter()
        CType(Me.ClientCategoryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MainDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ClientCategComboBox
        '
        Me.ClientCategComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.ClientCategComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.ClientCategComboBox.DataSource = Me.ClientCategoryBindingSource
        Me.ClientCategComboBox.DisplayMember = "ClientCategory"
        Me.ClientCategComboBox.FormattingEnabled = True
        Me.ClientCategComboBox.Location = New System.Drawing.Point(57, 12)
        Me.ClientCategComboBox.Name = "ClientCategComboBox"
        Me.ClientCategComboBox.Size = New System.Drawing.Size(252, 21)
        Me.ClientCategComboBox.TabIndex = 8
        Me.ClientCategComboBox.ValueMember = "CategoryID"
        '
        'ClientCategoryBindingSource
        '
        Me.ClientCategoryBindingSource.DataMember = "ClientCategory"
        Me.ClientCategoryBindingSource.DataSource = Me.MainDataSet
        '
        'MainDataSet
        '
        Me.MainDataSet.DataSetName = "MainDataSet"
        Me.MainDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ClientLabel
        '
        Me.ClientLabel.AutoSize = True
        Me.ClientLabel.Location = New System.Drawing.Point(12, 15)
        Me.ClientLabel.Name = "ClientLabel"
        Me.ClientLabel.Size = New System.Drawing.Size(39, 13)
        Me.ClientLabel.TabIndex = 7
        Me.ClientLabel.Text = "Client :"
        '
        'Cancel_Button
        '
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.Location = New System.Drawing.Point(234, 58)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 6
        Me.Cancel_Button.Text = "&Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'OK_Button
        '
        Me.OK_Button.Location = New System.Drawing.Point(12, 58)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(75, 23)
        Me.OK_Button.TabIndex = 5
        Me.OK_Button.Text = "&OK"
        Me.OK_Button.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 94)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(322, 22)
        Me.StatusStrip1.TabIndex = 9
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(39, 17)
        Me.StatusLabel.Text = "Ready"
        '
        'ClientCategoryTableAdapter
        '
        Me.ClientCategoryTableAdapter.ClearBeforeFill = True
        '
        'OtherConvertSelect
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(322, 116)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.ClientCategComboBox)
        Me.Controls.Add(Me.ClientLabel)
        Me.Controls.Add(Me.Cancel_Button)
        Me.Controls.Add(Me.OK_Button)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "OtherConvertSelect"
        Me.Text = "Select Client to convert 'Other' to"
        CType(Me.ClientCategoryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MainDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ClientCategComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents ClientLabel As System.Windows.Forms.Label
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents OK_Button As System.Windows.Forms.Button
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents MainDataSet As MainDataSet
    Friend WithEvents ClientCategoryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ClientCategoryTableAdapter As MainDataSetTableAdapters.ClientCategoryTableAdapter
End Class
