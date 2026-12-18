<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ClientSelect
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ClientSelect))
        Me.OK_Button = New System.Windows.Forms.Button()
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.ClientLabel = New System.Windows.Forms.Label()
        Me.CustomersCategComboBox = New System.Windows.Forms.ComboBox()
        Me.CustomersCategoryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.SuppliersCategComboBox = New System.Windows.Forms.ComboBox()
        Me.SuppliersCategoryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ClientCategoryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ClientCategoryTableAdapter()
        CType(Me.CustomersCategoryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SuppliersCategoryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'OK_Button
        '
        Me.OK_Button.Location = New System.Drawing.Point(12, 61)
        Me.OK_Button.Name = "OK_Button"
        Me.OK_Button.Size = New System.Drawing.Size(75, 23)
        Me.OK_Button.TabIndex = 1
        Me.OK_Button.Text = "&OK"
        Me.OK_Button.UseVisualStyleBackColor = True
        '
        'Cancel_Button
        '
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.Location = New System.Drawing.Point(234, 61)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 2
        Me.Cancel_Button.Text = "&Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'ClientLabel
        '
        Me.ClientLabel.AutoSize = True
        Me.ClientLabel.Location = New System.Drawing.Point(12, 18)
        Me.ClientLabel.Name = "ClientLabel"
        Me.ClientLabel.Size = New System.Drawing.Size(39, 13)
        Me.ClientLabel.TabIndex = 2
        Me.ClientLabel.Text = "Client :"
        '
        'CustomersCategComboBox
        '
        Me.CustomersCategComboBox.DataSource = Me.CustomersCategoryBindingSource
        Me.CustomersCategComboBox.DisplayMember = "ClientCategory"
        Me.CustomersCategComboBox.FormattingEnabled = True
        Me.CustomersCategComboBox.Location = New System.Drawing.Point(57, 15)
        Me.CustomersCategComboBox.Name = "CustomersCategComboBox"
        Me.CustomersCategComboBox.Size = New System.Drawing.Size(252, 21)
        Me.CustomersCategComboBox.TabIndex = 3
        Me.CustomersCategComboBox.ValueMember = "CategoryID"
        '
        'CustomersCategoryBindingSource
        '
        Me.CustomersCategoryBindingSource.DataMember = "ClientCategory"
        Me.CustomersCategoryBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SuppliersCategComboBox
        '
        Me.SuppliersCategComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.SuppliersCategComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.SuppliersCategComboBox.DataSource = Me.SuppliersCategoryBindingSource
        Me.SuppliersCategComboBox.DisplayMember = "ClientCategory"
        Me.SuppliersCategComboBox.FormattingEnabled = True
        Me.SuppliersCategComboBox.Location = New System.Drawing.Point(57, 15)
        Me.SuppliersCategComboBox.Name = "SuppliersCategComboBox"
        Me.SuppliersCategComboBox.Size = New System.Drawing.Size(253, 21)
        Me.SuppliersCategComboBox.TabIndex = 0
        Me.SuppliersCategComboBox.ValueMember = "CategoryID"
        '
        'SuppliersCategoryBindingSource
        '
        Me.SuppliersCategoryBindingSource.DataMember = "ClientCategory"
        Me.SuppliersCategoryBindingSource.DataSource = Me.MyDataSet
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 94)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(322, 22)
        Me.StatusStrip1.TabIndex = 5
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(39, 17)
        Me.StatusLabel.Text = "Status"
        '
        'ClientCategoryTableAdapter
        '
        Me.ClientCategoryTableAdapter.ClearBeforeFill = True
        '
        'ClientSelect
        '
        Me.AcceptButton = Me.OK_Button
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(322, 116)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.SuppliersCategComboBox)
        Me.Controls.Add(Me.CustomersCategComboBox)
        Me.Controls.Add(Me.ClientLabel)
        Me.Controls.Add(Me.Cancel_Button)
        Me.Controls.Add(Me.OK_Button)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ClientSelect"
        Me.Text = "Select Client Category"
        CType(Me.CustomersCategoryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SuppliersCategoryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents OK_Button As System.Windows.Forms.Button
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents ClientLabel As System.Windows.Forms.Label
    Friend WithEvents CustomersCategComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SuppliersCategComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents CustomersCategoryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ClientCategoryTableAdapter As MainDataSetTableAdapters.ClientCategoryTableAdapter
    Friend WithEvents SuppliersCategoryBindingSource As System.Windows.Forms.BindingSource
End Class
