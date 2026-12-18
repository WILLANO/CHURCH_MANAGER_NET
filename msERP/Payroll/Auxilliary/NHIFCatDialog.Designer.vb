<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NHIFCatDialog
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
        Dim NHIFCatLabel As System.Windows.Forms.Label
        Dim NHIFCatAmtLabel As System.Windows.Forms.Label
        Dim NHIFCatIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NHIFCatDialog))
        Me.NHIFCatTextBox = New System.Windows.Forms.TextBox()
        Me.NHIFCatBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.NHIFCatAmtTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.NHIFCatIDTextBox = New System.Windows.Forms.TextBox()
        Me.NHIFCatBindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.NHIFCatTableAdapter = New ChurchManagement.MainDataSetTableAdapters.NHIFCatTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        NHIFCatLabel = New System.Windows.Forms.Label()
        NHIFCatAmtLabel = New System.Windows.Forms.Label()
        NHIFCatIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CType(Me.NHIFCatBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NHIFCatBindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'NHIFCatLabel
        '
        NHIFCatLabel.AutoSize = True
        NHIFCatLabel.Location = New System.Drawing.Point(9, 12)
        NHIFCatLabel.Name = "NHIFCatLabel"
        NHIFCatLabel.Size = New System.Drawing.Size(54, 13)
        NHIFCatLabel.TabIndex = 2
        NHIFCatLabel.Text = "NHIF Cat:"
        '
        'NHIFCatAmtLabel
        '
        NHIFCatAmtLabel.AutoSize = True
        NHIFCatAmtLabel.Location = New System.Drawing.Point(9, 38)
        NHIFCatAmtLabel.Name = "NHIFCatAmtLabel"
        NHIFCatAmtLabel.Size = New System.Drawing.Size(75, 13)
        NHIFCatAmtLabel.TabIndex = 4
        NHIFCatAmtLabel.Text = "NHIF Cat Amt:"
        '
        'NHIFCatIDLabel
        '
        NHIFCatIDLabel.AutoSize = True
        NHIFCatIDLabel.Location = New System.Drawing.Point(9, 175)
        NHIFCatIDLabel.Name = "NHIFCatIDLabel"
        NHIFCatIDLabel.Size = New System.Drawing.Size(65, 13)
        NHIFCatIDLabel.TabIndex = 0
        NHIFCatIDLabel.Text = "NHIFCat ID:"
        NHIFCatIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(9, 150)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 6
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'NHIFCatTextBox
        '
        Me.NHIFCatTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NHIFCatBindingSource, "NHIFCat", True))
        Me.NHIFCatTextBox.Location = New System.Drawing.Point(89, 9)
        Me.NHIFCatTextBox.Name = "NHIFCatTextBox"
        Me.NHIFCatTextBox.Size = New System.Drawing.Size(244, 20)
        Me.NHIFCatTextBox.TabIndex = 0
        '
        'NHIFCatBindingSource
        '
        Me.NHIFCatBindingSource.DataMember = "NHIFCat"
        Me.NHIFCatBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'NHIFCatAmtTextBox
        '
        Me.NHIFCatAmtTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NHIFCatBindingSource, "NHIFCatAmt", True))
        Me.NHIFCatAmtTextBox.Location = New System.Drawing.Point(89, 35)
        Me.NHIFCatAmtTextBox.Name = "NHIFCatAmtTextBox"
        Me.NHIFCatAmtTextBox.Size = New System.Drawing.Size(244, 20)
        Me.NHIFCatAmtTextBox.TabIndex = 1
        Me.NHIFCatAmtTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.NHIFCatBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(89, 146)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(94, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 7
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(10, 101)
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
        Me.CancelBtn.Location = New System.Drawing.Point(10, 203)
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
        'NHIFCatIDTextBox
        '
        Me.NHIFCatIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NHIFCatBindingSource, "NHIFCatID", True))
        Me.NHIFCatIDTextBox.Location = New System.Drawing.Point(89, 172)
        Me.NHIFCatIDTextBox.Name = "NHIFCatIDTextBox"
        Me.NHIFCatIDTextBox.Size = New System.Drawing.Size(94, 20)
        Me.NHIFCatIDTextBox.TabIndex = 1
        Me.NHIFCatIDTextBox.Visible = False
        '
        'NHIFCatBindingSource1
        '
        Me.NHIFCatBindingSource1.DataMember = "NHIFCat"
        Me.NHIFCatBindingSource1.DataSource = Me.MyDataSet
        '
        'NHIFCatTableAdapter
        '
        Me.NHIFCatTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(NHIFCatIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.NHIFCatTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.NHIFCatIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(NHIFCatLabel)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.NHIFCatAmtTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(NHIFCatAmtLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(466, 241)
        Me.SplitContainer2.SplitterDistance = 362
        Me.SplitContainer2.TabIndex = 25
        '
        'NHIFCatDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(466, 241)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "NHIFCatDialog"
        Me.Text = "NHIF Category Details"
        CType(Me.NHIFCatBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NHIFCatBindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents NHIFCatTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NHIFCatBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents NHIFCatAmtTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents NHIFCatIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents NHIFCatBindingSource1 As System.Windows.Forms.BindingSource
    Friend WithEvents NHIFCatTableAdapter As MainDataSetTableAdapters.NHIFCatTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
