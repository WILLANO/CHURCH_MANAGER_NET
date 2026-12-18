<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpLeaveDialog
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
        Dim Label2 As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim DaysBFLabel As System.Windows.Forms.Label
        Dim DaysDueLabel As System.Windows.Forms.Label
        Dim DaysTakenLabel As System.Windows.Forms.Label
        Dim DaysPALabel As System.Windows.Forms.Label
        Dim EmpLeaveIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpLeaveDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.EmpLeaveBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmpLeaveTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpLeaveTableAdapter()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.DaysAvailableTextBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DaysPMTextBox = New System.Windows.Forms.TextBox()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DaysBFTextBox = New System.Windows.Forms.TextBox()
        Me.DaysTakenTextBox = New System.Windows.Forms.TextBox()
        Me.DaysPATextBox = New System.Windows.Forms.TextBox()
        Me.DaysDueTextBox = New System.Windows.Forms.TextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.EmpLeaveIDTextBox = New System.Windows.Forms.TextBox()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Label2 = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        DaysBFLabel = New System.Windows.Forms.Label()
        DaysDueLabel = New System.Windows.Forms.Label()
        DaysTakenLabel = New System.Windows.Forms.Label()
        DaysPALabel = New System.Windows.Forms.Label()
        EmpLeaveIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmpLeaveBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(3, 168)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(121, 13)
        Label2.TabIndex = 31
        Label2.Text = "Days available this year:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(3, 12)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(56, 13)
        EmployeeIDLabel.TabIndex = 3
        EmployeeIDLabel.Text = "Employee:"
        '
        'DaysBFLabel
        '
        DaysBFLabel.AutoSize = True
        DaysBFLabel.Location = New System.Drawing.Point(3, 116)
        DaysBFLabel.Name = "DaysBFLabel"
        DaysBFLabel.Size = New System.Drawing.Size(124, 13)
        DaysBFLabel.TabIndex = 7
        DaysBFLabel.Text = "Days not taken last year:"
        '
        'DaysDueLabel
        '
        DaysDueLabel.AutoSize = True
        DaysDueLabel.Location = New System.Drawing.Point(3, 90)
        DaysDueLabel.Name = "DaysDueLabel"
        DaysDueLabel.Size = New System.Drawing.Size(112, 13)
        DaysDueLabel.TabIndex = 9
        DaysDueLabel.Text = "Days earned this year:"
        '
        'DaysTakenLabel
        '
        DaysTakenLabel.AutoSize = True
        DaysTakenLabel.Location = New System.Drawing.Point(3, 142)
        DaysTakenLabel.Name = "DaysTakenLabel"
        DaysTakenLabel.Size = New System.Drawing.Size(106, 13)
        DaysTakenLabel.TabIndex = 11
        DaysTakenLabel.Text = "Days taken this year:"
        '
        'DaysPALabel
        '
        DaysPALabel.AutoSize = True
        DaysPALabel.Location = New System.Drawing.Point(3, 38)
        DaysPALabel.Name = "DaysPALabel"
        DaysPALabel.Size = New System.Drawing.Size(94, 13)
        DaysPALabel.TabIndex = 5
        DaysPALabel.Text = "Days available pa:"
        '
        'EmpLeaveIDLabel
        '
        EmpLeaveIDLabel.AutoSize = True
        EmpLeaveIDLabel.Location = New System.Drawing.Point(3, 42)
        EmpLeaveIDLabel.Name = "EmpLeaveIDLabel"
        EmpLeaveIDLabel.Size = New System.Drawing.Size(78, 13)
        EmpLeaveIDLabel.TabIndex = 1
        EmpLeaveIDLabel.Text = "Emp Leave ID:"
        EmpLeaveIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(13, 123)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 13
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
        'EmpLeaveBindingSource
        '
        Me.EmpLeaveBindingSource.DataMember = "EmpLeave"
        Me.EmpLeaveBindingSource.DataSource = Me.MyDataSet
        '
        'EmpLeaveTableAdapter
        '
        Me.EmpLeaveTableAdapter.ClearBeforeFill = True
        '
        'Panel3
        '
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel3.Controls.Add(Label2)
        Me.Panel3.Controls.Add(Me.DaysAvailableTextBox)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Controls.Add(EmployeeIDLabel)
        Me.Panel3.Controls.Add(Me.DaysPMTextBox)
        Me.Panel3.Controls.Add(DaysBFLabel)
        Me.Panel3.Controls.Add(Me.EmployeeIDComboBox)
        Me.Panel3.Controls.Add(Me.DaysBFTextBox)
        Me.Panel3.Controls.Add(Me.DaysTakenTextBox)
        Me.Panel3.Controls.Add(Me.DaysPATextBox)
        Me.Panel3.Controls.Add(DaysDueLabel)
        Me.Panel3.Controls.Add(DaysTakenLabel)
        Me.Panel3.Controls.Add(DaysPALabel)
        Me.Panel3.Controls.Add(Me.DaysDueTextBox)
        Me.Panel3.Location = New System.Drawing.Point(12, 12)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(313, 268)
        Me.Panel3.TabIndex = 2
        '
        'DaysAvailableTextBox
        '
        Me.DaysAvailableTextBox.Location = New System.Drawing.Point(133, 165)
        Me.DaysAvailableTextBox.Name = "DaysAvailableTextBox"
        Me.DaysAvailableTextBox.ReadOnly = True
        Me.DaysAvailableTextBox.Size = New System.Drawing.Size(161, 20)
        Me.DaysAvailableTextBox.TabIndex = 6
        Me.DaysAvailableTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 65)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(84, 13)
        Me.Label1.TabIndex = 15
        Me.Label1.Text = "Days per month:"
        '
        'DaysPMTextBox
        '
        Me.DaysPMTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLeaveBindingSource, "DaysEarned", True))
        Me.DaysPMTextBox.Location = New System.Drawing.Point(133, 61)
        Me.DaysPMTextBox.Name = "DaysPMTextBox"
        Me.DaysPMTextBox.Size = New System.Drawing.Size(160, 20)
        Me.DaysPMTextBox.TabIndex = 2
        Me.DaysPMTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.EmpLeaveBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(133, 9)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(160, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'DaysBFTextBox
        '
        Me.DaysBFTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLeaveBindingSource, "DaysBF", True))
        Me.DaysBFTextBox.Location = New System.Drawing.Point(133, 113)
        Me.DaysBFTextBox.Name = "DaysBFTextBox"
        Me.DaysBFTextBox.Size = New System.Drawing.Size(161, 20)
        Me.DaysBFTextBox.TabIndex = 4
        Me.DaysBFTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DaysTakenTextBox
        '
        Me.DaysTakenTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLeaveBindingSource, "DaysTaken", True))
        Me.DaysTakenTextBox.Location = New System.Drawing.Point(133, 139)
        Me.DaysTakenTextBox.Name = "DaysTakenTextBox"
        Me.DaysTakenTextBox.Size = New System.Drawing.Size(161, 20)
        Me.DaysTakenTextBox.TabIndex = 5
        Me.DaysTakenTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DaysPATextBox
        '
        Me.DaysPATextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLeaveBindingSource, "DaysPA", True))
        Me.DaysPATextBox.Location = New System.Drawing.Point(133, 35)
        Me.DaysPATextBox.Name = "DaysPATextBox"
        Me.DaysPATextBox.Size = New System.Drawing.Size(161, 20)
        Me.DaysPATextBox.TabIndex = 1
        Me.DaysPATextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'DaysDueTextBox
        '
        Me.DaysDueTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLeaveBindingSource, "DaysDue", True))
        Me.DaysDueTextBox.Location = New System.Drawing.Point(133, 87)
        Me.DaysDueTextBox.Name = "DaysDueTextBox"
        Me.DaysDueTextBox.Size = New System.Drawing.Size(161, 20)
        Me.DaysDueTextBox.TabIndex = 3
        Me.DaysDueTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel4.Controls.Add(Me.EmpLeaveIDTextBox)
        Me.Panel4.Controls.Add(Me.CloneCheckBox)
        Me.Panel4.Controls.Add(EmpLeaveIDLabel)
        Me.Panel4.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.Panel4.Controls.Add(Me.CancelBtn)
        Me.Panel4.Controls.Add(LastUpdatedLabel)
        Me.Panel4.Controls.Add(Me.SaveButton)
        Me.Panel4.Location = New System.Drawing.Point(338, 12)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(111, 268)
        Me.Panel4.TabIndex = 3
        '
        'EmpLeaveIDTextBox
        '
        Me.EmpLeaveIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpLeaveBindingSource, "EmpLeaveID", True))
        Me.EmpLeaveIDTextBox.Location = New System.Drawing.Point(24, 58)
        Me.EmpLeaveIDTextBox.Name = "EmpLeaveIDTextBox"
        Me.EmpLeaveIDTextBox.Size = New System.Drawing.Size(52, 20)
        Me.EmpLeaveIDTextBox.TabIndex = 2
        Me.EmpLeaveIDTextBox.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(16, 173)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(75, 17)
        Me.CloneCheckBox.TabIndex = 43
        Me.CloneCheckBox.Text = "CheckBox"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpLeaveBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(16, 139)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(75, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 14
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(16, 228)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(16, 12)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'EmpLeaveDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(474, 312)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpLeaveDialog"
        Me.Text = "Leave Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmpLeaveBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents EmpLeaveBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmpLeaveTableAdapter As MainDataSetTableAdapters.EmpLeaveTableAdapter
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents DaysAvailableTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DaysPMTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DaysBFTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DaysTakenTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DaysPATextBox As System.Windows.Forms.TextBox
    Friend WithEvents DaysDueTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents EmpLeaveIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
End Class
