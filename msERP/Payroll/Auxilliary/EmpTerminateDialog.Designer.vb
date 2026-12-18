<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpTerminateDialog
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
        Dim EmpTerminateIDLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim EmailLabel As System.Windows.Forms.Label
        Dim LetterLabel As System.Windows.Forms.Label
        Dim LumpsumLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpTerminateDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.PayslipItemsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayslipItemsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayslipItemsTableAdapter()
        Me.EmpTerminateBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpTerminateTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpTerminateTableAdapter()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpTerminateIDTextBox = New System.Windows.Forms.TextBox()
        Me.EmailCheckBox = New System.Windows.Forms.CheckBox()
        Me.LetterCheckBox = New System.Windows.Forms.CheckBox()
        Me.LumpsumCheckBox = New System.Windows.Forms.CheckBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        EmpTerminateIDLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        EmailLabel = New System.Windows.Forms.Label()
        LetterLabel = New System.Windows.Forms.Label()
        LumpsumLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpTerminateBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'EmpTerminateIDLabel
        '
        EmpTerminateIDLabel.AutoSize = True
        EmpTerminateIDLabel.Location = New System.Drawing.Point(28, 251)
        EmpTerminateIDLabel.Name = "EmpTerminateIDLabel"
        EmpTerminateIDLabel.Size = New System.Drawing.Size(95, 13)
        EmpTerminateIDLabel.TabIndex = 0
        EmpTerminateIDLabel.Text = "Emp Terminate ID:"
        EmpTerminateIDLabel.Visible = False
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(10, 18)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee :"
        '
        'EmailLabel
        '
        EmailLabel.AutoSize = True
        EmailLabel.Location = New System.Drawing.Point(10, 108)
        EmailLabel.Name = "EmailLabel"
        EmailLabel.Size = New System.Drawing.Size(35, 13)
        EmailLabel.TabIndex = 4
        EmailLabel.Text = "Email:"
        EmailLabel.Visible = False
        '
        'LetterLabel
        '
        LetterLabel.AutoSize = True
        LetterLabel.Location = New System.Drawing.Point(10, 47)
        LetterLabel.Name = "LetterLabel"
        LetterLabel.Size = New System.Drawing.Size(37, 13)
        LetterLabel.TabIndex = 6
        LetterLabel.Text = "Letter:"
        '
        'LumpsumLabel
        '
        LumpsumLabel.AutoSize = True
        LumpsumLabel.Location = New System.Drawing.Point(10, 77)
        LumpsumLabel.Name = "LumpsumLabel"
        LumpsumLabel.Size = New System.Drawing.Size(55, 13)
        LumpsumLabel.TabIndex = 8
        LumpsumLabel.Text = "Lumpsum:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(28, 226)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 10
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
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
        'PayslipItemsBindingSource
        '
        Me.PayslipItemsBindingSource.DataMember = "PayslipItems"
        Me.PayslipItemsBindingSource.DataSource = Me.MyDataSet
        '
        'PayslipItemsTableAdapter
        '
        Me.PayslipItemsTableAdapter.ClearBeforeFill = True
        '
        'EmpTerminateBindingSource
        '
        Me.EmpTerminateBindingSource.DataMember = "EmpTerminate"
        Me.EmpTerminateBindingSource.DataSource = Me.MyDataSet
        '
        'EmpTerminateTableAdapter
        '
        Me.EmpTerminateTableAdapter.ClearBeforeFill = True
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpTerminateBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(86, 15)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(270, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'EmpTerminateIDTextBox
        '
        Me.EmpTerminateIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpTerminateBindingSource, "EmpTerminateID", True))
        Me.EmpTerminateIDTextBox.Location = New System.Drawing.Point(129, 248)
        Me.EmpTerminateIDTextBox.Name = "EmpTerminateIDTextBox"
        Me.EmpTerminateIDTextBox.Size = New System.Drawing.Size(48, 20)
        Me.EmpTerminateIDTextBox.TabIndex = 1
        Me.EmpTerminateIDTextBox.Visible = False
        '
        'EmailCheckBox
        '
        Me.EmailCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpTerminateBindingSource, "Email", True))
        Me.EmailCheckBox.Location = New System.Drawing.Point(86, 103)
        Me.EmailCheckBox.Name = "EmailCheckBox"
        Me.EmailCheckBox.Size = New System.Drawing.Size(18, 24)
        Me.EmailCheckBox.TabIndex = 3
        Me.EmailCheckBox.Visible = False
        '
        'LetterCheckBox
        '
        Me.LetterCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpTerminateBindingSource, "Letter", True))
        Me.LetterCheckBox.Location = New System.Drawing.Point(86, 42)
        Me.LetterCheckBox.Name = "LetterCheckBox"
        Me.LetterCheckBox.Size = New System.Drawing.Size(18, 24)
        Me.LetterCheckBox.TabIndex = 1
        '
        'LumpsumCheckBox
        '
        Me.LumpsumCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.EmpTerminateBindingSource, "Lumpsum", True))
        Me.LumpsumCheckBox.Location = New System.Drawing.Point(86, 72)
        Me.LumpsumCheckBox.Name = "LumpsumCheckBox"
        Me.LumpsumCheckBox.Size = New System.Drawing.Size(18, 24)
        Me.LumpsumCheckBox.TabIndex = 2
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpTerminateBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(129, 222)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(48, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 11
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(22, 99)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 43
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(10, 280)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(10, 11)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer2.Panel1.Controls.Add(EmpTerminateIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmpTerminateIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmployeeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LumpsumCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(EmailLabel)
        Me.SplitContainer2.Panel1.Controls.Add(LumpsumLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmailCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LetterCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(LetterLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(511, 318)
        Me.SplitContainer2.SplitterDistance = 407
        Me.SplitContainer2.TabIndex = 25
        '
        'EmpTerminateDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(511, 318)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpTerminateDialog"
        Me.Text = " Employee Termination Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayslipItemsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpTerminateBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents PayslipItemsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayslipItemsTableAdapter As MainDataSetTableAdapters.PayslipItemsTableAdapter
    Friend WithEvents EmpTerminateBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpTerminateTableAdapter As MainDataSetTableAdapters.EmpTerminateTableAdapter
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpTerminateIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LetterCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LumpsumCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
