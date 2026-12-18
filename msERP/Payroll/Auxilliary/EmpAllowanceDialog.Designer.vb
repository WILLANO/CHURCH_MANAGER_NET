<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpAllowanceDialog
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
        Dim DateIssuedLabel As System.Windows.Forms.Label
        Dim ItemsLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim RateLabel As System.Windows.Forms.Label
        Dim QuanLabel As System.Windows.Forms.Label
        Dim AmountLabel As System.Windows.Forms.Label
        Dim InKindLabel As System.Windows.Forms.Label
        Dim ChargedLabel As System.Windows.Forms.Label
        Dim DateChargedLabel As System.Windows.Forms.Label
        Dim AllowIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpAllowanceDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmpAllowancesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpAllowancesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpAllowancesTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DateIssuedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.ItemsTextBox = New System.Windows.Forms.TextBox()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.RateTextBox = New System.Windows.Forms.TextBox()
        Me.QuanTextBox = New System.Windows.Forms.TextBox()
        Me.AmountTextBox = New System.Windows.Forms.TextBox()
        Me.InKindCheckBox = New System.Windows.Forms.CheckBox()
        Me.ChargedCheckBox = New System.Windows.Forms.CheckBox()
        Me.DateChargedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.AllowIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        DateIssuedLabel = New System.Windows.Forms.Label()
        ItemsLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        RateLabel = New System.Windows.Forms.Label()
        QuanLabel = New System.Windows.Forms.Label()
        AmountLabel = New System.Windows.Forms.Label()
        InKindLabel = New System.Windows.Forms.Label()
        ChargedLabel = New System.Windows.Forms.Label()
        DateChargedLabel = New System.Windows.Forms.Label()
        AllowIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpAllowancesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'DateIssuedLabel
        '
        DateIssuedLabel.AutoSize = True
        DateIssuedLabel.Location = New System.Drawing.Point(6, 45)
        DateIssuedLabel.Name = "DateIssuedLabel"
        DateIssuedLabel.Size = New System.Drawing.Size(67, 13)
        DateIssuedLabel.TabIndex = 2
        DateIssuedLabel.Text = "Date Issued:"
        '
        'ItemsLabel
        '
        ItemsLabel.AutoSize = True
        ItemsLabel.Location = New System.Drawing.Point(6, 70)
        ItemsLabel.Name = "ItemsLabel"
        ItemsLabel.Size = New System.Drawing.Size(35, 13)
        ItemsLabel.TabIndex = 4
        ItemsLabel.Text = "Items:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(6, 96)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 6
        DescriptionLabel.Text = "Description:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(6, 15)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 8
        EmployeeIDLabel.Text = "Employee :"
        '
        'RateLabel
        '
        RateLabel.AutoSize = True
        RateLabel.Location = New System.Drawing.Point(6, 144)
        RateLabel.Name = "RateLabel"
        RateLabel.Size = New System.Drawing.Size(33, 13)
        RateLabel.TabIndex = 12
        RateLabel.Text = "Rate:"
        '
        'QuanLabel
        '
        QuanLabel.AutoSize = True
        QuanLabel.Location = New System.Drawing.Point(209, 144)
        QuanLabel.Name = "QuanLabel"
        QuanLabel.Size = New System.Drawing.Size(49, 13)
        QuanLabel.TabIndex = 14
        QuanLabel.Text = "Quantity:"
        '
        'AmountLabel
        '
        AmountLabel.AutoSize = True
        AmountLabel.Location = New System.Drawing.Point(6, 170)
        AmountLabel.Name = "AmountLabel"
        AmountLabel.Size = New System.Drawing.Size(46, 13)
        AmountLabel.TabIndex = 16
        AmountLabel.Text = "Amount:"
        '
        'InKindLabel
        '
        InKindLabel.AutoSize = True
        InKindLabel.Location = New System.Drawing.Point(6, 198)
        InKindLabel.Name = "InKindLabel"
        InKindLabel.Size = New System.Drawing.Size(43, 13)
        InKindLabel.TabIndex = 18
        InKindLabel.Text = "In Kind:"
        '
        'ChargedLabel
        '
        ChargedLabel.AutoSize = True
        ChargedLabel.Location = New System.Drawing.Point(6, 228)
        ChargedLabel.Name = "ChargedLabel"
        ChargedLabel.Size = New System.Drawing.Size(50, 13)
        ChargedLabel.TabIndex = 20
        ChargedLabel.Text = "Charged:"
        '
        'DateChargedLabel
        '
        DateChargedLabel.AutoSize = True
        DateChargedLabel.Location = New System.Drawing.Point(113, 228)
        DateChargedLabel.Name = "DateChargedLabel"
        DateChargedLabel.Size = New System.Drawing.Size(76, 13)
        DateChargedLabel.TabIndex = 22
        DateChargedLabel.Text = "Date Charged:"
        '
        'AllowIDLabel
        '
        AllowIDLabel.AutoSize = True
        AllowIDLabel.Location = New System.Drawing.Point(25, 88)
        AllowIDLabel.Name = "AllowIDLabel"
        AllowIDLabel.Size = New System.Drawing.Size(49, 13)
        AllowIDLabel.TabIndex = 0
        AllowIDLabel.Text = "Allow ID:"
        AllowIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(6, 141)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 24
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmpAllowancesBindingSource
        '
        Me.EmpAllowancesBindingSource.DataMember = "EmpAllowances"
        Me.EmpAllowancesBindingSource.DataSource = Me.MyDataSet
        '
        'EmpAllowancesTableAdapter
        '
        Me.EmpAllowancesTableAdapter.ClearBeforeFill = True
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
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "EmpPayee"
        Me.EmpPayeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmpPayeeTableAdapter
        '
        Me.EmpPayeeTableAdapter.ClearBeforeFill = True
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpAllowancesBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(88, 12)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(325, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'DateIssuedDateTimePicker
        '
        Me.DateIssuedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpAllowancesBindingSource, "DateIssued", True))
        Me.DateIssuedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateIssuedDateTimePicker.Location = New System.Drawing.Point(88, 41)
        Me.DateIssuedDateTimePicker.Name = "DateIssuedDateTimePicker"
        Me.DateIssuedDateTimePicker.Size = New System.Drawing.Size(325, 20)
        Me.DateIssuedDateTimePicker.TabIndex = 1
        '
        'ItemsTextBox
        '
        Me.ItemsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpAllowancesBindingSource, "Items", True))
        Me.ItemsTextBox.Location = New System.Drawing.Point(88, 67)
        Me.ItemsTextBox.Name = "ItemsTextBox"
        Me.ItemsTextBox.Size = New System.Drawing.Size(325, 20)
        Me.ItemsTextBox.TabIndex = 2
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpAllowancesBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(88, 93)
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(325, 38)
        Me.DescriptionTextBox.TabIndex = 3
        '
        'RateTextBox
        '
        Me.RateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpAllowancesBindingSource, "Rate", True))
        Me.RateTextBox.Location = New System.Drawing.Point(88, 141)
        Me.RateTextBox.Name = "RateTextBox"
        Me.RateTextBox.Size = New System.Drawing.Size(115, 20)
        Me.RateTextBox.TabIndex = 4
        Me.RateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'QuanTextBox
        '
        Me.QuanTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpAllowancesBindingSource, "Quan", True))
        Me.QuanTextBox.Location = New System.Drawing.Point(264, 141)
        Me.QuanTextBox.Name = "QuanTextBox"
        Me.QuanTextBox.Size = New System.Drawing.Size(149, 20)
        Me.QuanTextBox.TabIndex = 5
        Me.QuanTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'AmountTextBox
        '
        Me.AmountTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpAllowancesBindingSource, "Amount", True))
        Me.AmountTextBox.Location = New System.Drawing.Point(88, 167)
        Me.AmountTextBox.Name = "AmountTextBox"
        Me.AmountTextBox.ReadOnly = True
        Me.AmountTextBox.Size = New System.Drawing.Size(325, 20)
        Me.AmountTextBox.TabIndex = 6
        Me.AmountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'InKindCheckBox
        '
        Me.InKindCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpAllowancesBindingSource, "InKind", True))
        Me.InKindCheckBox.Location = New System.Drawing.Point(88, 193)
        Me.InKindCheckBox.Name = "InKindCheckBox"
        Me.InKindCheckBox.Size = New System.Drawing.Size(19, 24)
        Me.InKindCheckBox.TabIndex = 7
        '
        'ChargedCheckBox
        '
        Me.ChargedCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpAllowancesBindingSource, "Charged", True))
        Me.ChargedCheckBox.Location = New System.Drawing.Point(88, 223)
        Me.ChargedCheckBox.Name = "ChargedCheckBox"
        Me.ChargedCheckBox.Size = New System.Drawing.Size(19, 24)
        Me.ChargedCheckBox.TabIndex = 8
        '
        'DateChargedDateTimePicker
        '
        Me.DateChargedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpAllowancesBindingSource, "DateCharged", True))
        Me.DateChargedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateChargedDateTimePicker.Location = New System.Drawing.Point(195, 224)
        Me.DateChargedDateTimePicker.Name = "DateChargedDateTimePicker"
        Me.DateChargedDateTimePicker.Size = New System.Drawing.Size(218, 20)
        Me.DateChargedDateTimePicker.TabIndex = 9
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(11, 53)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 34
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'AllowIDTextBox
        '
        Me.AllowIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpAllowancesBindingSource, "AllowID", True))
        Me.AllowIDTextBox.Location = New System.Drawing.Point(28, 111)
        Me.AllowIDTextBox.Name = "AllowIDTextBox"
        Me.AllowIDTextBox.Size = New System.Drawing.Size(52, 20)
        Me.AllowIDTextBox.TabIndex = 1
        Me.AllowIDTextBox.Visible = False
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(11, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(9, 240)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpAllowancesBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(32, 163)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(48, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 25
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmployeeIDComboBox)
        Me.SplitContainer2.Panel1.Controls.Add(DateIssuedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DateChargedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DateIssuedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(DateChargedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(ItemsLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ChargedCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ItemsTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(ChargedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.InKindCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DescriptionTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(InKindLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AmountTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(RateLabel)
        Me.SplitContainer2.Panel1.Controls.Add(AmountLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.RateTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.QuanTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(QuanLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(AllowIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.AllowIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(576, 277)
        Me.SplitContainer2.SplitterDistance = 472
        Me.SplitContainer2.TabIndex = 25
        '
        'EmpAllowanceDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(576, 277)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpAllowanceDialog"
        Me.Text = " Allowance  Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpAllowancesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpAllowancesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpAllowancesTableAdapter As MainDataSetTableAdapters.EmpAllowancesTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DateIssuedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents ItemsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents QuanTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AmountTextBox As System.Windows.Forms.TextBox
    Friend WithEvents InKindCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents ChargedCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DateChargedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents AllowIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
