<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpPayeeDialog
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
        Dim PayeeLabel As System.Windows.Forms.Label
        Dim POBoxLabel As System.Windows.Forms.Label
        Dim PostalCodeLabel As System.Windows.Forms.Label
        Dim BuildingLabel As System.Windows.Forms.Label
        Dim StreetLabel As System.Windows.Forms.Label
        Dim TelLabel As System.Windows.Forms.Label
        Dim EmailLabel As System.Windows.Forms.Label
        Dim PayeeIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpPayeeDialog))
        Me.PayeeTextBox = New System.Windows.Forms.TextBox()
        Me.EmpPayeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.POBoxTextBox = New System.Windows.Forms.TextBox()
        Me.PostalCodeTextBox = New System.Windows.Forms.TextBox()
        Me.BuildingTextBox = New System.Windows.Forms.TextBox()
        Me.StreetTextBox = New System.Windows.Forms.TextBox()
        Me.TelTextBox = New System.Windows.Forms.TextBox()
        Me.EmailTextBox = New System.Windows.Forms.TextBox()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.PayeeIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmpPayeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpPayeeTableAdapter()
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        PayeeLabel = New System.Windows.Forms.Label()
        POBoxLabel = New System.Windows.Forms.Label()
        PostalCodeLabel = New System.Windows.Forms.Label()
        BuildingLabel = New System.Windows.Forms.Label()
        StreetLabel = New System.Windows.Forms.Label()
        TelLabel = New System.Windows.Forms.Label()
        EmailLabel = New System.Windows.Forms.Label()
        PayeeIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PayeeLabel
        '
        PayeeLabel.AutoSize = True
        PayeeLabel.Location = New System.Drawing.Point(9, 16)
        PayeeLabel.Name = "PayeeLabel"
        PayeeLabel.Size = New System.Drawing.Size(40, 13)
        PayeeLabel.TabIndex = 2
        PayeeLabel.Text = "Payee:"
        '
        'POBoxLabel
        '
        POBoxLabel.AutoSize = True
        POBoxLabel.Location = New System.Drawing.Point(9, 42)
        POBoxLabel.Name = "POBoxLabel"
        POBoxLabel.Size = New System.Drawing.Size(43, 13)
        POBoxLabel.TabIndex = 4
        POBoxLabel.Text = "POBox:"
        '
        'PostalCodeLabel
        '
        PostalCodeLabel.AutoSize = True
        PostalCodeLabel.Location = New System.Drawing.Point(9, 68)
        PostalCodeLabel.Name = "PostalCodeLabel"
        PostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        PostalCodeLabel.TabIndex = 6
        PostalCodeLabel.Text = "Postal Code:"
        '
        'BuildingLabel
        '
        BuildingLabel.AutoSize = True
        BuildingLabel.Location = New System.Drawing.Point(9, 94)
        BuildingLabel.Name = "BuildingLabel"
        BuildingLabel.Size = New System.Drawing.Size(47, 13)
        BuildingLabel.TabIndex = 8
        BuildingLabel.Text = "Building:"
        '
        'StreetLabel
        '
        StreetLabel.AutoSize = True
        StreetLabel.Location = New System.Drawing.Point(9, 120)
        StreetLabel.Name = "StreetLabel"
        StreetLabel.Size = New System.Drawing.Size(38, 13)
        StreetLabel.TabIndex = 10
        StreetLabel.Text = "Street:"
        '
        'TelLabel
        '
        TelLabel.AutoSize = True
        TelLabel.Location = New System.Drawing.Point(9, 146)
        TelLabel.Name = "TelLabel"
        TelLabel.Size = New System.Drawing.Size(25, 13)
        TelLabel.TabIndex = 12
        TelLabel.Text = "Tel:"
        '
        'EmailLabel
        '
        EmailLabel.AutoSize = True
        EmailLabel.Location = New System.Drawing.Point(9, 172)
        EmailLabel.Name = "EmailLabel"
        EmailLabel.Size = New System.Drawing.Size(35, 13)
        EmailLabel.TabIndex = 14
        EmailLabel.Text = "Email:"
        '
        'PayeeIDLabel
        '
        PayeeIDLabel.AutoSize = True
        PayeeIDLabel.Location = New System.Drawing.Point(18, 85)
        PayeeIDLabel.Name = "PayeeIDLabel"
        PayeeIDLabel.Size = New System.Drawing.Size(54, 13)
        PayeeIDLabel.TabIndex = 0
        PayeeIDLabel.Text = "Payee ID:"
        PayeeIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(7, 124)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 16
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'PayeeTextBox
        '
        Me.PayeeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "Surname", True))
        Me.PayeeTextBox.Location = New System.Drawing.Point(90, 13)
        Me.PayeeTextBox.Name = "PayeeTextBox"
        Me.PayeeTextBox.Size = New System.Drawing.Size(255, 20)
        Me.PayeeTextBox.TabIndex = 0
        '
        'EmpPayeeBindingSource
        '
        Me.EmpPayeeBindingSource.DataMember = "Employee"
        Me.EmpPayeeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(90, 39)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(255, 20)
        Me.POBoxTextBox.TabIndex = 1
        '
        'PostalCodeTextBox
        '
        Me.PostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "PostalCode", True))
        Me.PostalCodeTextBox.Location = New System.Drawing.Point(90, 65)
        Me.PostalCodeTextBox.Name = "PostalCodeTextBox"
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(255, 20)
        Me.PostalCodeTextBox.TabIndex = 2
        '
        'BuildingTextBox
        '
        Me.BuildingTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "Building", True))
        Me.BuildingTextBox.Location = New System.Drawing.Point(90, 91)
        Me.BuildingTextBox.Name = "BuildingTextBox"
        Me.BuildingTextBox.Size = New System.Drawing.Size(255, 20)
        Me.BuildingTextBox.TabIndex = 3
        '
        'StreetTextBox
        '
        Me.StreetTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "Street", True))
        Me.StreetTextBox.Location = New System.Drawing.Point(90, 117)
        Me.StreetTextBox.Name = "StreetTextBox"
        Me.StreetTextBox.Size = New System.Drawing.Size(255, 20)
        Me.StreetTextBox.TabIndex = 4
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(90, 143)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(255, 20)
        Me.TelTextBox.TabIndex = 5
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(90, 169)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(255, 20)
        Me.EmailTextBox.TabIndex = 6
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(10, 53)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 34
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'PayeeIDTextBox
        '
        Me.PayeeIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpPayeeBindingSource, "EmployeeID", True))
        Me.PayeeIDTextBox.Location = New System.Drawing.Point(21, 101)
        Me.PayeeIDTextBox.Name = "PayeeIDTextBox"
        Me.PayeeIDTextBox.Size = New System.Drawing.Size(42, 20)
        Me.PayeeIDTextBox.TabIndex = 1
        Me.PayeeIDTextBox.Visible = False
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(10, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(10, 201)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpPayeeBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(10, 146)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(69, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 17
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'EmpPayeeTableAdapter
        '
        Me.EmpPayeeTableAdapter.ClearBeforeFill = True
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(PayeeLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PayeeTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmailTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(POBoxLabel)
        Me.SplitContainer2.Panel1.Controls.Add(EmailLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.POBoxTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.TelTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(PostalCodeLabel)
        Me.SplitContainer2.Panel1.Controls.Add(TelLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PostalCodeTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.StreetTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(BuildingLabel)
        Me.SplitContainer2.Panel1.Controls.Add(StreetLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.BuildingTextBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(PayeeIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.PayeeIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(469, 237)
        Me.SplitContainer2.SplitterDistance = 365
        Me.SplitContainer2.TabIndex = 25
        '
        'EmpPayeeDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(469, 237)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(485, 275)
        Me.MinimumSize = New System.Drawing.Size(485, 275)
        Me.Name = "EmpPayeeDialog"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Payee Details"
        CType(Me.EmpPayeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PayeeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmpPayeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents POBoxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PostalCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BuildingTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StreetTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PayeeIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpPayeeTableAdapter As MainDataSetTableAdapters.EmpPayeeTableAdapter
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
