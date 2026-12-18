<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TaxDialog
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
        Dim TaxIDLabel As System.Windows.Forms.Label
        Dim ShortCodeLabel As System.Windows.Forms.Label
        Dim LongNameLabel As System.Windows.Forms.Label
        Dim RateLabel As System.Windows.Forms.Label
        Dim LastEditedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TaxDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.TaxIDTextBox = New System.Windows.Forms.TextBox()
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.ShortCodeTextBox = New System.Windows.Forms.TextBox()
        Me.LongNameTextBox = New System.Windows.Forms.TextBox()
        Me.RateTextBox = New System.Windows.Forms.TextBox()
        Me.LastEditedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        TaxIDLabel = New System.Windows.Forms.Label()
        ShortCodeLabel = New System.Windows.Forms.Label()
        LongNameLabel = New System.Windows.Forms.Label()
        RateLabel = New System.Windows.Forms.Label()
        LastEditedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'TaxIDLabel
        '
        TaxIDLabel.AutoSize = True
        TaxIDLabel.Location = New System.Drawing.Point(11, 141)
        TaxIDLabel.Name = "TaxIDLabel"
        TaxIDLabel.Size = New System.Drawing.Size(42, 13)
        TaxIDLabel.TabIndex = 0
        TaxIDLabel.Text = "Tax ID:"
        TaxIDLabel.Visible = False
        '
        'ShortCodeLabel
        '
        ShortCodeLabel.AutoSize = True
        ShortCodeLabel.Location = New System.Drawing.Point(11, 16)
        ShortCodeLabel.Name = "ShortCodeLabel"
        ShortCodeLabel.Size = New System.Drawing.Size(63, 13)
        ShortCodeLabel.TabIndex = 2
        ShortCodeLabel.Text = "Short Code:"
        '
        'LongNameLabel
        '
        LongNameLabel.AutoSize = True
        LongNameLabel.Location = New System.Drawing.Point(11, 42)
        LongNameLabel.Name = "LongNameLabel"
        LongNameLabel.Size = New System.Drawing.Size(65, 13)
        LongNameLabel.TabIndex = 4
        LongNameLabel.Text = "Long Name:"
        '
        'RateLabel
        '
        RateLabel.AutoSize = True
        RateLabel.Location = New System.Drawing.Point(11, 68)
        RateLabel.Name = "RateLabel"
        RateLabel.Size = New System.Drawing.Size(33, 13)
        RateLabel.TabIndex = 6
        RateLabel.Text = "Rate:"
        '
        'LastEditedLabel
        '
        LastEditedLabel.AutoSize = True
        LastEditedLabel.Location = New System.Drawing.Point(11, 116)
        LastEditedLabel.Name = "LastEditedLabel"
        LastEditedLabel.Size = New System.Drawing.Size(63, 13)
        LastEditedLabel.TabIndex = 8
        LastEditedLabel.Text = "Last Edited:"
        LastEditedLabel.Visible = False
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
        Me.SplitContainer1.Panel1.Controls.Add(TaxIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TaxIDTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(ShortCodeLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ShortCodeTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(LongNameLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LongNameTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(RateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.RateTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(LastEditedLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LastEditedDateTimePicker)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(450, 246)
        Me.SplitContainer1.SplitterDistance = 344
        Me.SplitContainer1.TabIndex = 0
        '
        'TaxIDTextBox
        '
        Me.TaxIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TaxCodeBindingSource, "TaxID", True))
        Me.TaxIDTextBox.Location = New System.Drawing.Point(82, 138)
        Me.TaxIDTextBox.Name = "TaxIDTextBox"
        Me.TaxIDTextBox.Size = New System.Drawing.Size(71, 20)
        Me.TaxIDTextBox.TabIndex = 1
        Me.TaxIDTextBox.Visible = False
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ShortCodeTextBox
        '
        Me.ShortCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TaxCodeBindingSource, "ShortCode", True))
        Me.ShortCodeTextBox.Location = New System.Drawing.Point(82, 13)
        Me.ShortCodeTextBox.Name = "ShortCodeTextBox"
        Me.ShortCodeTextBox.Size = New System.Drawing.Size(230, 20)
        Me.ShortCodeTextBox.TabIndex = 0
        '
        'LongNameTextBox
        '
        Me.LongNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TaxCodeBindingSource, "LongName", True))
        Me.LongNameTextBox.Location = New System.Drawing.Point(82, 39)
        Me.LongNameTextBox.Name = "LongNameTextBox"
        Me.LongNameTextBox.Size = New System.Drawing.Size(230, 20)
        Me.LongNameTextBox.TabIndex = 1
        '
        'RateTextBox
        '
        Me.RateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.TaxCodeBindingSource, "Rate", True))
        Me.RateTextBox.Location = New System.Drawing.Point(82, 65)
        Me.RateTextBox.Name = "RateTextBox"
        Me.RateTextBox.Size = New System.Drawing.Size(230, 20)
        Me.RateTextBox.TabIndex = 2
        Me.RateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LastEditedDateTimePicker
        '
        Me.LastEditedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.TaxCodeBindingSource, "LastEdited", True))
        Me.LastEditedDateTimePicker.Location = New System.Drawing.Point(82, 112)
        Me.LastEditedDateTimePicker.Name = "LastEditedDateTimePicker"
        Me.LastEditedDateTimePicker.Size = New System.Drawing.Size(71, 20)
        Me.LastEditedDateTimePicker.TabIndex = 9
        Me.LastEditedDateTimePicker.Visible = False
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(98, 242)
        Me.SplitContainer2.SplitterDistance = 154
        Me.SplitContainer2.TabIndex = 0
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(11, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(20, 95)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 94
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(11, 35)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'TaxDialog
        '
        Me.AcceptButton = Me.SaveButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(450, 246)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "TaxDialog"
        Me.Text = " Taxation Details"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents TaxIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ShortCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LongNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RateTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastEditedDateTimePicker As System.Windows.Forms.DateTimePicker
End Class
