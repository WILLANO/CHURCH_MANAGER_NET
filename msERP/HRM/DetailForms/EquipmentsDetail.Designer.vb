<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EquipmentsDetail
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
        Dim EquipmentIDLabel As System.Windows.Forms.Label
        Dim EquipmentLabel As System.Windows.Forms.Label
        Dim ModelLabel As System.Windows.Forms.Label
        Dim SerialNoLabel As System.Windows.Forms.Label
        Dim DeptIDLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EquipmentsDetail))
        Me.DepartmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DeptEditBtn = New System.Windows.Forms.Button()
        Me.DeptIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EquipmentTextBox = New System.Windows.Forms.TextBox()
        Me.EquipmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ModelTextBox = New System.Windows.Forms.TextBox()
        Me.SerialNoTextBox = New System.Windows.Forms.TextBox()
        Me.DateAquiredDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.EquipmentIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.EquipmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EquipmentsTableAdapter()
        Me.DepartmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        EquipmentIDLabel = New System.Windows.Forms.Label()
        EquipmentLabel = New System.Windows.Forms.Label()
        ModelLabel = New System.Windows.Forms.Label()
        SerialNoLabel = New System.Windows.Forms.Label()
        DeptIDLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'EquipmentIDLabel
        '
        EquipmentIDLabel.AutoSize = True
        EquipmentIDLabel.Location = New System.Drawing.Point(2, 71)
        EquipmentIDLabel.Name = "EquipmentIDLabel"
        EquipmentIDLabel.Size = New System.Drawing.Size(74, 13)
        EquipmentIDLabel.TabIndex = 0
        EquipmentIDLabel.Text = "Equipment ID:"
        EquipmentIDLabel.Visible = False
        '
        'EquipmentLabel
        '
        EquipmentLabel.AutoSize = True
        EquipmentLabel.Location = New System.Drawing.Point(10, 16)
        EquipmentLabel.Name = "EquipmentLabel"
        EquipmentLabel.Size = New System.Drawing.Size(60, 13)
        EquipmentLabel.TabIndex = 2
        EquipmentLabel.Text = "Equipment:"
        '
        'ModelLabel
        '
        ModelLabel.AutoSize = True
        ModelLabel.Location = New System.Drawing.Point(10, 42)
        ModelLabel.Name = "ModelLabel"
        ModelLabel.Size = New System.Drawing.Size(39, 13)
        ModelLabel.TabIndex = 4
        ModelLabel.Text = "Model:"
        '
        'SerialNoLabel
        '
        SerialNoLabel.AutoSize = True
        SerialNoLabel.Location = New System.Drawing.Point(10, 68)
        SerialNoLabel.Name = "SerialNoLabel"
        SerialNoLabel.Size = New System.Drawing.Size(53, 13)
        SerialNoLabel.TabIndex = 6
        SerialNoLabel.Text = "Serial No:"
        '
        'DeptIDLabel
        '
        DeptIDLabel.AutoSize = True
        DeptIDLabel.Location = New System.Drawing.Point(10, 94)
        DeptIDLabel.Name = "DeptIDLabel"
        DeptIDLabel.Size = New System.Drawing.Size(65, 13)
        DeptIDLabel.TabIndex = 8
        DeptIDLabel.Text = "Department:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(10, 146)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 12
        DescriptionLabel.Text = "Description:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(5, 123)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 14
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'DepartmentsBindingSource
        '
        Me.DepartmentsBindingSource.DataMember = "Department"
        Me.DepartmentsBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DeptEditBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DeptIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(EquipmentLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EquipmentTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(ModelLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ModelTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(SerialNoLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.SerialNoTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(DeptIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DateAquiredDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(DescriptionLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DescriptionTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(542, 397)
        Me.SplitContainer1.SplitterDistance = 452
        Me.SplitContainer1.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(10, 121)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 13)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Date Aquired:"
        '
        'DeptEditBtn
        '
        Me.DeptEditBtn.Location = New System.Drawing.Point(269, 90)
        Me.DeptEditBtn.Name = "DeptEditBtn"
        Me.DeptEditBtn.Size = New System.Drawing.Size(23, 23)
        Me.DeptEditBtn.TabIndex = 15
        Me.DeptEditBtn.Text = "..."
        Me.DeptEditBtn.UseVisualStyleBackColor = True
        '
        'DeptIDComboBox
        '
        Me.DeptIDComboBox.FormattingEnabled = True
        Me.DeptIDComboBox.Location = New System.Drawing.Point(90, 91)
        Me.DeptIDComboBox.Name = "DeptIDComboBox"
        Me.DeptIDComboBox.Size = New System.Drawing.Size(182, 21)
        Me.DeptIDComboBox.TabIndex = 3
        '
        'EquipmentTextBox
        '
        Me.EquipmentTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EquipmentsBindingSource, "Equipment", True))
        Me.EquipmentTextBox.Location = New System.Drawing.Point(90, 13)
        Me.EquipmentTextBox.Name = "EquipmentTextBox"
        Me.EquipmentTextBox.Size = New System.Drawing.Size(200, 20)
        Me.EquipmentTextBox.TabIndex = 0
        '
        'EquipmentsBindingSource
        '
        Me.EquipmentsBindingSource.DataMember = "Equipments"
        Me.EquipmentsBindingSource.DataSource = Me.MyDataset
        '
        'ModelTextBox
        '
        Me.ModelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EquipmentsBindingSource, "Model", True))
        Me.ModelTextBox.Location = New System.Drawing.Point(90, 39)
        Me.ModelTextBox.Name = "ModelTextBox"
        Me.ModelTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ModelTextBox.TabIndex = 1
        '
        'SerialNoTextBox
        '
        Me.SerialNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EquipmentsBindingSource, "SerialNo", True))
        Me.SerialNoTextBox.Location = New System.Drawing.Point(90, 65)
        Me.SerialNoTextBox.Name = "SerialNoTextBox"
        Me.SerialNoTextBox.Size = New System.Drawing.Size(200, 20)
        Me.SerialNoTextBox.TabIndex = 2
        '
        'DateAquiredDateTimePicker
        '
        Me.DateAquiredDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EquipmentsBindingSource, "DateAquired", True))
        Me.DateAquiredDateTimePicker.Location = New System.Drawing.Point(90, 117)
        Me.DateAquiredDateTimePicker.Name = "DateAquiredDateTimePicker"
        Me.DateAquiredDateTimePicker.Size = New System.Drawing.Size(200, 20)
        Me.DateAquiredDateTimePicker.TabIndex = 4
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EquipmentsBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(90, 143)
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(200, 20)
        Me.DescriptionTextBox.TabIndex = 5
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
        Me.SplitContainer2.Panel1.Controls.Add(EquipmentIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EquipmentIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveBtn)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 393)
        Me.SplitContainer2.SplitterDistance = 356
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(14, 160)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 8
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'EquipmentIDTextBox
        '
        Me.EquipmentIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EquipmentsBindingSource, "EquipmentID", True))
        Me.EquipmentIDTextBox.Location = New System.Drawing.Point(14, 48)
        Me.EquipmentIDTextBox.Name = "EquipmentIDTextBox"
        Me.EquipmentIDTextBox.Size = New System.Drawing.Size(30, 20)
        Me.EquipmentIDTextBox.TabIndex = 1
        Me.EquipmentIDTextBox.Visible = False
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
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EquipmentsBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(14, 87)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(39, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 15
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
        'EquipmentsTableAdapter
        '
        Me.EquipmentsTableAdapter.ClearBeforeFill = True
        '
        'DepartmentsTableAdapter
        '
        Me.DepartmentsTableAdapter.ClearBeforeFill = True
        '
        'EquipmentsDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(542, 397)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EquipmentsDetail"
        Me.Text = "Equipments Detail"
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.EquipmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataset
    Friend WithEvents EquipmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EquipmentsTableAdapter As MainDatasetTableAdapters.EquipmentsTableAdapter
    Friend WithEvents EquipmentIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EquipmentTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ModelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SerialNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DateAquiredDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DeptIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents DeptEditBtn As System.Windows.Forms.Button
    Friend WithEvents DepartmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentsTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
