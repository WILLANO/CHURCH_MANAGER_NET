<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EmpScaleDialog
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
        Dim EmpScaleIDLabel As System.Windows.Forms.Label
        Dim ScaleLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(EmpScaleDialog))
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.EmpScaleIDTextBox = New System.Windows.Forms.TextBox()
        Me.EmpScaleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ScaleTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EmpScaleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmpScaleTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        EmpScaleIDLabel = New System.Windows.Forms.Label()
        ScaleLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.EmpScaleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'EmpScaleIDLabel
        '
        EmpScaleIDLabel.AutoSize = True
        EmpScaleIDLabel.Location = New System.Drawing.Point(82, 146)
        EmpScaleIDLabel.Name = "EmpScaleIDLabel"
        EmpScaleIDLabel.Size = New System.Drawing.Size(75, 13)
        EmpScaleIDLabel.TabIndex = 0
        EmpScaleIDLabel.Text = "Emp Scale ID:"
        EmpScaleIDLabel.Visible = False
        '
        'ScaleLabel
        '
        ScaleLabel.AutoSize = True
        ScaleLabel.Location = New System.Drawing.Point(5, 13)
        ScaleLabel.Name = "ScaleLabel"
        ScaleLabel.Size = New System.Drawing.Size(37, 13)
        ScaleLabel.TabIndex = 2
        ScaleLabel.Text = "Scale:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(82, 121)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 4
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(9, 97)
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
        Me.CancelBtn.Location = New System.Drawing.Point(9, 172)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(9, 7)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'EmpScaleIDTextBox
        '
        Me.EmpScaleIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpScaleBindingSource, "EmpScaleID", True))
        Me.EmpScaleIDTextBox.Location = New System.Drawing.Point(163, 143)
        Me.EmpScaleIDTextBox.Name = "EmpScaleIDTextBox"
        Me.EmpScaleIDTextBox.Size = New System.Drawing.Size(80, 20)
        Me.EmpScaleIDTextBox.TabIndex = 1
        Me.EmpScaleIDTextBox.Visible = False
        '
        'EmpScaleBindingSource
        '
        Me.EmpScaleBindingSource.DataMember = "EmpScale"
        Me.EmpScaleBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ScaleTextBox
        '
        Me.ScaleTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.EmpScaleBindingSource, "Scale", True))
        Me.ScaleTextBox.Location = New System.Drawing.Point(48, 10)
        Me.ScaleTextBox.Name = "ScaleTextBox"
        Me.ScaleTextBox.Size = New System.Drawing.Size(285, 20)
        Me.ScaleTextBox.TabIndex = 0
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.EmpScaleBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(163, 117)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(80, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 5
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'EmpScaleTableAdapter
        '
        Me.EmpScaleTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(EmpScaleIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ScaleTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EmpScaleIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(ScaleLabel)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(476, 206)
        Me.SplitContainer2.SplitterDistance = 372
        Me.SplitContainer2.TabIndex = 25
        '
        'EmpScaleDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(476, 206)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "EmpScaleDialog"
        Me.Text = "Employee Scale Details"
        CType(Me.EmpScaleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents EmpScaleIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmpScaleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ScaleTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmpScaleTableAdapter As MainDataSetTableAdapters.EmpScaleTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
