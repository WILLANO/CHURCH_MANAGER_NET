<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BranchesDetail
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
        Dim BranchIDLabel As System.Windows.Forms.Label
        Dim BranchLabel As System.Windows.Forms.Label
        Dim ManagerLabel As System.Windows.Forms.Label
        Dim TelLabel As System.Windows.Forms.Label
        Dim EmailLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(BranchesDetail))
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.BranchTextBox = New System.Windows.Forms.TextBox()
        Me.BranchesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.ManagerTextBox = New System.Windows.Forms.TextBox()
        Me.TelTextBox = New System.Windows.Forms.TextBox()
        Me.EmailTextBox = New System.Windows.Forms.TextBox()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DesignationsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PayGradesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DepartmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.BranchIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.DesignationsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DesignationsTableAdapter()
        Me.PayGradesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayGradesTableAdapter()
        Me.DepartmentsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DepartmentTableAdapter()
        Me.BranchesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BranchesTableAdapter()
        BranchIDLabel = New System.Windows.Forms.Label()
        BranchLabel = New System.Windows.Forms.Label()
        ManagerLabel = New System.Windows.Forms.Label()
        TelLabel = New System.Windows.Forms.Label()
        EmailLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PayGradesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'BranchIDLabel
        '
        BranchIDLabel.AutoSize = True
        BranchIDLabel.Location = New System.Drawing.Point(31, 94)
        BranchIDLabel.Name = "BranchIDLabel"
        BranchIDLabel.Size = New System.Drawing.Size(58, 13)
        BranchIDLabel.TabIndex = 0
        BranchIDLabel.Text = "Branch ID:"
        BranchIDLabel.Visible = False
        '
        'BranchLabel
        '
        BranchLabel.AutoSize = True
        BranchLabel.Location = New System.Drawing.Point(7, 13)
        BranchLabel.Name = "BranchLabel"
        BranchLabel.Size = New System.Drawing.Size(44, 13)
        BranchLabel.TabIndex = 2
        BranchLabel.Text = "Branch:"
        '
        'ManagerLabel
        '
        ManagerLabel.AutoSize = True
        ManagerLabel.Location = New System.Drawing.Point(7, 39)
        ManagerLabel.Name = "ManagerLabel"
        ManagerLabel.Size = New System.Drawing.Size(52, 13)
        ManagerLabel.TabIndex = 4
        ManagerLabel.Text = "Manager:"
        '
        'TelLabel
        '
        TelLabel.AutoSize = True
        TelLabel.Location = New System.Drawing.Point(7, 65)
        TelLabel.Name = "TelLabel"
        TelLabel.Size = New System.Drawing.Size(61, 13)
        TelLabel.TabIndex = 6
        TelLabel.Text = "Telephone:"
        '
        'EmailLabel
        '
        EmailLabel.AutoSize = True
        EmailLabel.Location = New System.Drawing.Point(7, 91)
        EmailLabel.Name = "EmailLabel"
        EmailLabel.Size = New System.Drawing.Size(35, 13)
        EmailLabel.TabIndex = 8
        EmailLabel.Text = "Email:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(15, 39)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 10
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(27, 124)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 6
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.CancelBtn.Location = New System.Drawing.Point(14, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(14, 3)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(BranchLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BranchTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EmailTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(EmailLabel)
        Me.SplitContainer1.Panel1.Controls.Add(ManagerLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TelTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(TelLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ManagerTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(599, 355)
        Me.SplitContainer1.SplitterDistance = 492
        Me.SplitContainer1.TabIndex = 24
        '
        'BranchTextBox
        '
        Me.BranchTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BranchesBindingSource, "Branch", True))
        Me.BranchTextBox.Location = New System.Drawing.Point(87, 10)
        Me.BranchTextBox.Name = "BranchTextBox"
        Me.BranchTextBox.Size = New System.Drawing.Size(200, 20)
        Me.BranchTextBox.TabIndex = 0
        '
        'BranchesBindingSource
        '
        Me.BranchesBindingSource.DataMember = "Branches"
        Me.BranchesBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ManagerTextBox
        '
        Me.ManagerTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BranchesBindingSource, "Manager", True))
        Me.ManagerTextBox.Location = New System.Drawing.Point(87, 36)
        Me.ManagerTextBox.Name = "ManagerTextBox"
        Me.ManagerTextBox.Size = New System.Drawing.Size(200, 20)
        Me.ManagerTextBox.TabIndex = 1
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BranchesBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(87, 62)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(200, 20)
        Me.TelTextBox.TabIndex = 2
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BranchesBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(87, 88)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(200, 20)
        Me.EmailTextBox.TabIndex = 3
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataset
        '
        'DesignationsBindingSource
        '
        Me.DesignationsBindingSource.DataMember = "Designations"
        Me.DesignationsBindingSource.DataSource = Me.MyDataset
        '
        'PayGradesBindingSource
        '
        Me.PayGradesBindingSource.DataMember = "PayGrades"
        Me.PayGradesBindingSource.DataSource = Me.MyDataset
        '
        'DepartmentsBindingSource
        '
        Me.DepartmentsBindingSource.DataMember = "Department"
        Me.DepartmentsBindingSource.DataSource = Me.MyDataset
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataset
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
        Me.SplitContainer2.Panel1.Controls.Add(BranchIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.BranchIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(99, 351)
        Me.SplitContainer2.SplitterDistance = 308
        Me.SplitContainer2.TabIndex = 0
        '
        'BranchIDTextBox
        '
        Me.BranchIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.BranchesBindingSource, "BranchID", True))
        Me.BranchIDTextBox.Location = New System.Drawing.Point(42, 147)
        Me.BranchIDTextBox.Name = "BranchIDTextBox"
        Me.BranchIDTextBox.Size = New System.Drawing.Size(29, 20)
        Me.BranchIDTextBox.TabIndex = 1
        Me.BranchIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.BranchesBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(58, 61)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(22, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 11
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'DesignationsTableAdapter
        '
        Me.DesignationsTableAdapter.ClearBeforeFill = True
        '
        'PayGradesTableAdapter
        '
        Me.PayGradesTableAdapter.ClearBeforeFill = True
        '
        'DepartmentsTableAdapter
        '
        Me.DepartmentsTableAdapter.ClearBeforeFill = True
        '
        'BranchesTableAdapter
        '
        Me.BranchesTableAdapter.ClearBeforeFill = True
        '
        'BranchesDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(599, 355)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "BranchesDetail"
        Me.Text = "Branch Detail"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.BranchesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DesignationsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PayGradesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents DataGridViewTextBoxColumn8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents DataGridViewTextBoxColumn9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmployeesDataGridViewEmpStatusID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn22 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn23 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn26 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn27 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn28 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewImageColumn1 As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents DataGridViewImageColumn3 As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents DataGridViewImageColumn2 As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents DesignationsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DesignationsTableAdapter As MainDataSetTableAdapters.DesignationsTableAdapter
    Friend WithEvents PayGradesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PayGradesTableAdapter As MainDataSetTableAdapters.PayGradesTableAdapter
    Friend WithEvents DepartmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DepartmentsTableAdapter As MainDataSetTableAdapters.DepartmentTableAdapter
    Friend WithEvents BranchesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BranchesTableAdapter As MainDataSetTableAdapters.BranchesTableAdapter
    Friend WithEvents BranchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ManagerTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BranchIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DataGridViewCheckBoxColumn8 As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
