<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CommisionsDialog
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
        Dim CommissionIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim SalesAmountLabel As System.Windows.Forms.Label
        Dim CommissionAmountLabel As System.Windows.Forms.Label
        Dim SalesIDLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CommisionsDialog))
        Me.CommissionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.CommissionsStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SalesIDComboBox = New System.Windows.Forms.ComboBox()
        Me.CommissionAmountTextBox = New System.Windows.Forms.TextBox()
        Me.SalesAmountTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CommissionIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.CommissionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CommissionsTableAdapter()
        Me.CommissionsStatusTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CommissionsStatusTableAdapter()
        Me.SalesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesTableAdapter()
        Me.SalesPersonBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesPersonTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesPersonTableAdapter()
        CommissionIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        SalesAmountLabel = New System.Windows.Forms.Label()
        CommissionAmountLabel = New System.Windows.Forms.Label()
        SalesIDLabel = New System.Windows.Forms.Label()
        CType(Me.CommissionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CommissionsStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CommissionIDLabel
        '
        CommissionIDLabel.AutoSize = True
        CommissionIDLabel.Location = New System.Drawing.Point(19, 60)
        CommissionIDLabel.Name = "CommissionIDLabel"
        CommissionIDLabel.Size = New System.Drawing.Size(79, 13)
        CommissionIDLabel.TabIndex = 0
        CommissionIDLabel.Text = "Commission ID:"
        CommissionIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(19, 156)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 8
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'SalesAmountLabel
        '
        SalesAmountLabel.AutoSize = True
        SalesAmountLabel.Location = New System.Drawing.Point(21, 71)
        SalesAmountLabel.Name = "SalesAmountLabel"
        SalesAmountLabel.Size = New System.Drawing.Size(75, 13)
        SalesAmountLabel.TabIndex = 39
        SalesAmountLabel.Text = "Sales Amount:"
        '
        'CommissionAmountLabel
        '
        CommissionAmountLabel.AutoSize = True
        CommissionAmountLabel.Location = New System.Drawing.Point(21, 105)
        CommissionAmountLabel.Name = "CommissionAmountLabel"
        CommissionAmountLabel.Size = New System.Drawing.Size(104, 13)
        CommissionAmountLabel.TabIndex = 40
        CommissionAmountLabel.Text = "Commission Amount:"
        '
        'SalesIDLabel
        '
        SalesIDLabel.AutoSize = True
        SalesIDLabel.Location = New System.Drawing.Point(21, 41)
        SalesIDLabel.Name = "SalesIDLabel"
        SalesIDLabel.Size = New System.Drawing.Size(55, 13)
        SalesIDLabel.TabIndex = 41
        SalesIDLabel.Text = "Sales NO:"
        '
        'CommissionsBindingSource
        '
        Me.CommissionsBindingSource.DataMember = "Commissions"
        Me.CommissionsBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CommissionsStatusBindingSource
        '
        Me.CommissionsStatusBindingSource.DataMember = "CommissionsStatus"
        Me.CommissionsStatusBindingSource.DataSource = Me.MyDataset
        '
        'SalesBindingSource
        '
        Me.SalesBindingSource.DataMember = "Sales"
        Me.SalesBindingSource.DataSource = Me.MyDataset
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer1.Panel1.Controls.Add(Me.SalesIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(SalesIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(CommissionAmountLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CommissionAmountTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(SalesAmountLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.SalesAmountTextBox)
        Me.SplitContainer1.Panel1.ForeColor = System.Drawing.SystemColors.ControlText
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 724
        Me.SplitContainer1.TabIndex = 0
        '
        'SalesIDComboBox
        '
        Me.SalesIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.CommissionsBindingSource, "SalesID", True))
        Me.SalesIDComboBox.Enabled = False
        Me.SalesIDComboBox.FormattingEnabled = True
        Me.SalesIDComboBox.Location = New System.Drawing.Point(145, 32)
        Me.SalesIDComboBox.Name = "SalesIDComboBox"
        Me.SalesIDComboBox.Size = New System.Drawing.Size(231, 21)
        Me.SalesIDComboBox.TabIndex = 0
        '
        'CommissionAmountTextBox
        '
        Me.CommissionAmountTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CommissionsBindingSource, "CommissionAmount", True))
        Me.CommissionAmountTextBox.Location = New System.Drawing.Point(145, 98)
        Me.CommissionAmountTextBox.Name = "CommissionAmountTextBox"
        Me.CommissionAmountTextBox.ReadOnly = True
        Me.CommissionAmountTextBox.Size = New System.Drawing.Size(231, 20)
        Me.CommissionAmountTextBox.TabIndex = 2
        '
        'SalesAmountTextBox
        '
        Me.SalesAmountTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CommissionsBindingSource, "SalesAmount", True))
        Me.SalesAmountTextBox.Location = New System.Drawing.Point(145, 68)
        Me.SalesAmountTextBox.Name = "SalesAmountTextBox"
        Me.SalesAmountTextBox.ReadOnly = True
        Me.SalesAmountTextBox.Size = New System.Drawing.Size(231, 20)
        Me.SalesAmountTextBox.TabIndex = 1
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(CommissionIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CommissionIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(101, 583)
        Me.SplitContainer2.SplitterDistance = 539
        Me.SplitContainer2.TabIndex = 11
        '
        'SaveButton
        '
        Me.SaveButton.Enabled = False
        Me.SaveButton.Location = New System.Drawing.Point(7, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(91, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(22, 246)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 10
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CommissionIDTextBox
        '
        Me.CommissionIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CommissionsBindingSource, "CommissionID", True))
        Me.CommissionIDTextBox.Location = New System.Drawing.Point(22, 82)
        Me.CommissionIDTextBox.Name = "CommissionIDTextBox"
        Me.CommissionIDTextBox.Size = New System.Drawing.Size(59, 20)
        Me.CommissionIDTextBox.TabIndex = 1
        Me.CommissionIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.CommissionsBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(22, 188)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(59, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 9
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(7, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(91, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'CommissionsTableAdapter
        '
        Me.CommissionsTableAdapter.ClearBeforeFill = True
        '
        'CommissionsStatusTableAdapter
        '
        Me.CommissionsStatusTableAdapter.ClearBeforeFill = True
        '
        'SalesTableAdapter
        '
        Me.SalesTableAdapter.ClearBeforeFill = True
        '
        'SalesPersonBindingSource
        '
        Me.SalesPersonBindingSource.DataMember = "SalesPerson"
        Me.SalesPersonBindingSource.DataSource = Me.MyDataset
        '
        'SalesPersonTableAdapter
        '
        Me.SalesPersonTableAdapter.ClearBeforeFill = True
        '
        'CommisionsDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CommisionsDialog"
        Me.Text = "Commissions"
        CType(Me.CommissionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CommissionsStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents CommissionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CommissionsStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CommissionIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CommissionsTableAdapter As MainDataSetTableAdapters.CommissionsTableAdapter
    Friend WithEvents CommissionsStatusTableAdapter As MainDataSetTableAdapters.CommissionsStatusTableAdapter
    Friend WithEvents SalesTableAdapter As MainDataSetTableAdapters.SalesTableAdapter
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SalesAmountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CommissionAmountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SalesPersonBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesPersonTableAdapter As MainDataSetTableAdapters.SalesPersonTableAdapter
    Friend WithEvents SalesIDComboBox As System.Windows.Forms.ComboBox
End Class
