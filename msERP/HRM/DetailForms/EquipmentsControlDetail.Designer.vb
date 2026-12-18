<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EquipmentsControlDetail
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
        Dim EquipmentsControlIDLabel As System.Windows.Forms.Label
        Dim EquipmentIDLabel As System.Windows.Forms.Label
        Dim EmpIDLabel As System.Windows.Forms.Label
        Dim DatedLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EquipmentsControlDetail))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.EquipmentIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmpIDComboBox = New System.Windows.Forms.ComboBox()
        Me.DatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EquipmentsControlBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.EquipmentsControlIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.EquipmentsControlTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EquipmentsControlTableAdapter()
        Me.EquipmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EquipmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EquipmentsTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        EquipmentsControlIDLabel = New System.Windows.Forms.Label()
        EquipmentIDLabel = New System.Windows.Forms.Label()
        EmpIDLabel = New System.Windows.Forms.Label()
        DatedLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EquipmentsControlBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'EquipmentsControlIDLabel
        '
        EquipmentsControlIDLabel.AutoSize = True
        EquipmentsControlIDLabel.Location = New System.Drawing.Point(-43, 80)
        EquipmentsControlIDLabel.Name = "EquipmentsControlIDLabel"
        EquipmentsControlIDLabel.Size = New System.Drawing.Size(115, 13)
        EquipmentsControlIDLabel.TabIndex = 0
        EquipmentsControlIDLabel.Text = "Equipments Control ID:"
        EquipmentsControlIDLabel.Visible = False
        '
        'EquipmentIDLabel
        '
        EquipmentIDLabel.AutoSize = True
        EquipmentIDLabel.Location = New System.Drawing.Point(10, 16)
        EquipmentIDLabel.Name = "EquipmentIDLabel"
        EquipmentIDLabel.Size = New System.Drawing.Size(60, 13)
        EquipmentIDLabel.TabIndex = 2
        EquipmentIDLabel.Text = "Equipment:"
        '
        'EmpIDLabel
        '
        EmpIDLabel.AutoSize = True
        EmpIDLabel.Location = New System.Drawing.Point(10, 42)
        EmpIDLabel.Name = "EmpIDLabel"
        EmpIDLabel.Size = New System.Drawing.Size(56, 13)
        EmpIDLabel.TabIndex = 4
        EmpIDLabel.Text = "Employee:"
        '
        'DatedLabel
        '
        DatedLabel.AutoSize = True
        DatedLabel.Location = New System.Drawing.Point(10, 69)
        DatedLabel.Name = "DatedLabel"
        DatedLabel.Size = New System.Drawing.Size(39, 13)
        DatedLabel.TabIndex = 6
        DatedLabel.Text = "Dated:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(0, 135)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 8
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.EquipmentIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmpIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(EquipmentIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(EmpIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(DatedLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DatedDateTimePicker)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(443, 231)
        Me.SplitContainer1.SplitterDistance = 353
        Me.SplitContainer1.TabIndex = 2
        '
        'EquipmentIDComboBox
        '
        Me.EquipmentIDComboBox.FormattingEnabled = True
        Me.EquipmentIDComboBox.Location = New System.Drawing.Point(76, 13)
        Me.EquipmentIDComboBox.Name = "EquipmentIDComboBox"
        Me.EquipmentIDComboBox.Size = New System.Drawing.Size(255, 21)
        Me.EquipmentIDComboBox.TabIndex = 0
        '
        'EmpIDComboBox
        '
        Me.EmpIDComboBox.FormattingEnabled = True
        Me.EmpIDComboBox.Location = New System.Drawing.Point(76, 39)
        Me.EmpIDComboBox.Name = "EmpIDComboBox"
        Me.EmpIDComboBox.Size = New System.Drawing.Size(255, 21)
        Me.EmpIDComboBox.TabIndex = 1
        '
        'DatedDateTimePicker
        '
        Me.DatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EquipmentsControlBindingSource, "Dated", True))
        Me.DatedDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DatedDateTimePicker.Location = New System.Drawing.Point(76, 65)
        Me.DatedDateTimePicker.Name = "DatedDateTimePicker"
        Me.DatedDateTimePicker.Size = New System.Drawing.Size(255, 20)
        Me.DatedDateTimePicker.TabIndex = 2
        '
        'EquipmentsControlBindingSource
        '
        Me.EquipmentsControlBindingSource.DataMember = "EquipmentsControl"
        Me.EquipmentsControlBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        Me.SplitContainer2.Panel1.Controls.Add(EquipmentsControlIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EquipmentsControlIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 227)
        Me.SplitContainer2.SplitterDistance = 190
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(3, 160)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 8
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'EquipmentsControlIDTextBox
        '
        Me.EquipmentsControlIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EquipmentsControlBindingSource, "EquipmentsControlID", True))
        Me.EquipmentsControlIDTextBox.Location = New System.Drawing.Point(19, 45)
        Me.EquipmentsControlIDTextBox.Name = "EquipmentsControlIDTextBox"
        Me.EquipmentsControlIDTextBox.Size = New System.Drawing.Size(27, 20)
        Me.EquipmentsControlIDTextBox.TabIndex = 1
        Me.EquipmentsControlIDTextBox.Visible = False
        '
        'SaveBtn
        '
        Me.SaveBtn.Location = New System.Drawing.Point(5, 6)
        Me.SaveBtn.Name = "SaveBtn"
        Me.SaveBtn.Size = New System.Drawing.Size(75, 23)
        Me.SaveBtn.TabIndex = 1
        Me.SaveBtn.Text = "Save"
        Me.SaveBtn.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EquipmentsControlBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(18, 102)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(54, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 9
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(5, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'EquipmentsControlTableAdapter
        '
        Me.EquipmentsControlTableAdapter.ClearBeforeFill = True
        '
        'EquipmentsBindingSource
        '
        Me.EquipmentsBindingSource.DataMember = "Equipments"
        Me.EquipmentsBindingSource.DataSource = Me.MyDataset
        '
        'EquipmentsTableAdapter
        '
        Me.EquipmentsTableAdapter.ClearBeforeFill = True
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataset
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'EquipmentsControlDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(443, 231)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EquipmentsControlDetail"
        Me.Text = "Equipments Control Detail"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EquipmentsControlBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataset
    Friend WithEvents EquipmentsControlBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EquipmentsControlTableAdapter As MainDatasetTableAdapters.EquipmentsControlTableAdapter
    Friend WithEvents EquipmentsControlIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EquipmentIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmpIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EquipmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EquipmentsTableAdapter As MainDatasetTableAdapters.EquipmentsTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDatasetTableAdapters.EmployeeTableAdapter
End Class
