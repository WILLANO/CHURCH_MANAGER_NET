<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrequencyDialog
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
        Dim FreqIDLabel As System.Windows.Forms.Label
        Dim FrequencyLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrequencyDialog))
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.FreqIDTextBox = New System.Windows.Forms.TextBox()
        Me.FrequencyTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.FrequencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FrequencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.FrequencyTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        FreqIDLabel = New System.Windows.Forms.Label()
        FrequencyLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FrequencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'FreqIDLabel
        '
        FreqIDLabel.AutoSize = True
        FreqIDLabel.Location = New System.Drawing.Point(11, 181)
        FreqIDLabel.Name = "FreqIDLabel"
        FreqIDLabel.Size = New System.Drawing.Size(45, 13)
        FreqIDLabel.TabIndex = 0
        FreqIDLabel.Text = "Freq ID:"
        FreqIDLabel.Visible = False
        '
        'FrequencyLabel
        '
        FrequencyLabel.AutoSize = True
        FrequencyLabel.Location = New System.Drawing.Point(11, 17)
        FrequencyLabel.Name = "FrequencyLabel"
        FrequencyLabel.Size = New System.Drawing.Size(60, 13)
        FrequencyLabel.TabIndex = 2
        FrequencyLabel.Text = "Frequency:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(11, 156)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 4
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(10, 100)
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
        Me.CancelBtn.Location = New System.Drawing.Point(10, 226)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.Location = New System.Drawing.Point(10, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'FreqIDTextBox
        '
        Me.FreqIDTextBox.Location = New System.Drawing.Point(91, 178)
        Me.FreqIDTextBox.Name = "FreqIDTextBox"
        Me.FreqIDTextBox.Size = New System.Drawing.Size(84, 20)
        Me.FreqIDTextBox.TabIndex = 1
        Me.FreqIDTextBox.Visible = False
        '
        'FrequencyTextBox
        '
        Me.FrequencyTextBox.Location = New System.Drawing.Point(77, 14)
        Me.FrequencyTextBox.Name = "FrequencyTextBox"
        Me.FrequencyTextBox.Size = New System.Drawing.Size(297, 20)
        Me.FrequencyTextBox.TabIndex = 0
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(91, 152)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(84, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 5
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FrequencyBindingSource
        '
        Me.FrequencyBindingSource.DataMember = "Frequency"
        Me.FrequencyBindingSource.DataSource = Me.MyDataSet
        '
        'FrequencyTableAdapter
        '
        Me.FrequencyTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(FreqIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.FrequencyTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.FreqIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(FrequencyLabel)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(577, 262)
        Me.SplitContainer2.SplitterDistance = 473
        Me.SplitContainer2.TabIndex = 25
        '
        'FrequencyDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(577, 262)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrequencyDialog"
        Me.Text = "Frequency Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FrequencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents FreqIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FrequencyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents FrequencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FrequencyTableAdapter As MainDataSetTableAdapters.FrequencyTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
