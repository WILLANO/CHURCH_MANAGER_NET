<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AssignmentTypesDetail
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
        Dim AssmntTypeIDLabel As System.Windows.Forms.Label
        Dim AssmntTypeLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AssignmentTypesDetail))
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveBtn = New System.Windows.Forms.Button()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AssmntTypeTextBox = New System.Windows.Forms.TextBox()
        Me.AssignmentTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.AssmntTypeIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AssignmentTypesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AssignmentTypesTableAdapter()
        AssmntTypeIDLabel = New System.Windows.Forms.Label()
        AssmntTypeLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'AssmntTypeIDLabel
        '
        AssmntTypeIDLabel.AutoSize = True
        AssmntTypeIDLabel.Location = New System.Drawing.Point(-3, 32)
        AssmntTypeIDLabel.Name = "AssmntTypeIDLabel"
        AssmntTypeIDLabel.Size = New System.Drawing.Size(85, 13)
        AssmntTypeIDLabel.TabIndex = 0
        AssmntTypeIDLabel.Text = "Assmnt Type ID:"
        AssmntTypeIDLabel.Visible = False
        '
        'AssmntTypeLabel
        '
        AssmntTypeLabel.AutoSize = True
        AssmntTypeLabel.Location = New System.Drawing.Point(5, 9)
        AssmntTypeLabel.Name = "AssmntTypeLabel"
        AssmntTypeLabel.Size = New System.Drawing.Size(91, 13)
        AssmntTypeLabel.TabIndex = 2
        AssmntTypeLabel.Text = "Assignment Type:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(2, 65)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 4
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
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
        'SaveBtn
        '
        Me.SaveBtn.Location = New System.Drawing.Point(5, 6)
        Me.SaveBtn.Name = "SaveBtn"
        Me.SaveBtn.Size = New System.Drawing.Size(75, 23)
        Me.SaveBtn.TabIndex = 1
        Me.SaveBtn.Text = "Save"
        Me.SaveBtn.UseVisualStyleBackColor = True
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
        Me.SplitContainer1.Panel1.Controls.Add(AssmntTypeLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AssmntTypeTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(446, 170)
        Me.SplitContainer1.SplitterDistance = 356
        Me.SplitContainer1.TabIndex = 1
        '
        'AssmntTypeTextBox
        '
        Me.AssmntTypeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AssignmentTypesBindingSource, "AssmntType", True))
        Me.AssmntTypeTextBox.Location = New System.Drawing.Point(102, 6)
        Me.AssmntTypeTextBox.Name = "AssmntTypeTextBox"
        Me.AssmntTypeTextBox.Size = New System.Drawing.Size(200, 20)
        Me.AssmntTypeTextBox.TabIndex = 3
        '
        'AssignmentTypesBindingSource
        '
        Me.AssignmentTypesBindingSource.DataMember = "AssignmentTypes"
        Me.AssignmentTypesBindingSource.DataSource = Me.MyDataset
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
        Me.SplitContainer2.Panel1.Controls.Add(AssmntTypeIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AssmntTypeIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveBtn)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(82, 166)
        Me.SplitContainer2.SplitterDistance = 129
        Me.SplitContainer2.TabIndex = 0
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(19, 146)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 20
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'AssmntTypeIDTextBox
        '
        Me.AssmntTypeIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AssignmentTypesBindingSource, "AssmntTypeID", True))
        Me.AssmntTypeIDTextBox.Location = New System.Drawing.Point(19, 42)
        Me.AssmntTypeIDTextBox.Name = "AssmntTypeIDTextBox"
        Me.AssmntTypeIDTextBox.Size = New System.Drawing.Size(29, 20)
        Me.AssmntTypeIDTextBox.TabIndex = 1
        Me.AssmntTypeIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AssignmentTypesBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(19, 96)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(29, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 5
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'AssignmentTypesTableAdapter
        '
        Me.AssignmentTypesTableAdapter.ClearBeforeFill = True
        '
        'AssignmentTypesDetail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(446, 170)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AssignmentTypesDetail"
        Me.Text = "AssignmentTypes"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveBtn As System.Windows.Forms.Button
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents MyDataset As MainDataset
    Friend WithEvents AssignmentTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentTypesTableAdapter As MainDatasetTableAdapters.AssignmentTypesTableAdapter
    Friend WithEvents AssmntTypeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents AssmntTypeIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
End Class
