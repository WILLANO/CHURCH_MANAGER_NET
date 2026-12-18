<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AnnDialog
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
        Dim AnnIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim AnniversaryLabel As System.Windows.Forms.Label
        Dim DescriptionLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnnDialog))
        Me.DescriptionTextBox = New System.Windows.Forms.TextBox()
        Me.AnniversaryBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.AnnIDTextBox = New System.Windows.Forms.TextBox()
        Me.Save_Button = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.AnniversaryTextBox = New System.Windows.Forms.TextBox()
        Me.AnnDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AnnDetailsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnnDetailsTableAdapter()
        Me.AnniversaryTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AnniversaryTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        AnnIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        AnniversaryLabel = New System.Windows.Forms.Label()
        DescriptionLabel = New System.Windows.Forms.Label()
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'AnnIDLabel
        '
        AnnIDLabel.AutoSize = True
        AnnIDLabel.Location = New System.Drawing.Point(7, 63)
        AnnIDLabel.Name = "AnnIDLabel"
        AnnIDLabel.Size = New System.Drawing.Size(43, 13)
        AnnIDLabel.TabIndex = 0
        AnnIDLabel.Text = "Ann ID:"
        AnnIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(19, 94)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(66, 13)
        LastUpdatedLabel.TabIndex = 6
        LastUpdatedLabel.Text = "Date Stamp:"
        LastUpdatedLabel.Visible = False
        '
        'AnniversaryLabel
        '
        AnniversaryLabel.AutoSize = True
        AnniversaryLabel.Location = New System.Drawing.Point(7, 15)
        AnniversaryLabel.Name = "AnniversaryLabel"
        AnniversaryLabel.Size = New System.Drawing.Size(65, 13)
        AnniversaryLabel.TabIndex = 2
        AnniversaryLabel.Text = "Anniversary:"
        '
        'DescriptionLabel
        '
        DescriptionLabel.AutoSize = True
        DescriptionLabel.Location = New System.Drawing.Point(7, 41)
        DescriptionLabel.Name = "DescriptionLabel"
        DescriptionLabel.Size = New System.Drawing.Size(63, 13)
        DescriptionLabel.TabIndex = 4
        DescriptionLabel.Text = "Description:"
        '
        'DescriptionTextBox
        '
        Me.DescriptionTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AnniversaryBindingSource, "Description", True))
        Me.DescriptionTextBox.Location = New System.Drawing.Point(79, 38)
        Me.DescriptionTextBox.Multiline = True
        Me.DescriptionTextBox.Name = "DescriptionTextBox"
        Me.DescriptionTextBox.Size = New System.Drawing.Size(300, 79)
        Me.DescriptionTextBox.TabIndex = 1
        '
        'AnniversaryBindingSource
        '
        Me.AnniversaryBindingSource.DataMember = "Anniversary"
        Me.AnniversaryBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Cancel_Button
        '
        Me.Cancel_Button.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel_Button.Location = New System.Drawing.Point(10, 185)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 1
        Me.Cancel_Button.Text = "Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'AnnIDTextBox
        '
        Me.AnnIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AnniversaryBindingSource, "AnnID", True))
        Me.AnnIDTextBox.Enabled = False
        Me.AnnIDTextBox.Location = New System.Drawing.Point(61, 60)
        Me.AnnIDTextBox.Name = "AnnIDTextBox"
        Me.AnnIDTextBox.Size = New System.Drawing.Size(24, 20)
        Me.AnnIDTextBox.TabIndex = 1
        Me.AnnIDTextBox.Visible = False
        '
        'Save_Button
        '
        Me.Save_Button.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Save_Button.Location = New System.Drawing.Point(10, 10)
        Me.Save_Button.Name = "Save_Button"
        Me.Save_Button.Size = New System.Drawing.Size(75, 23)
        Me.Save_Button.TabIndex = 0
        Me.Save_Button.Text = "Save"
        Me.Save_Button.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.AnniversaryBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Enabled = False
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(22, 120)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(63, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 7
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'AnniversaryTextBox
        '
        Me.AnniversaryTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AnniversaryBindingSource, "Anniversary", True))
        Me.AnniversaryTextBox.Location = New System.Drawing.Point(79, 12)
        Me.AnniversaryTextBox.Name = "AnniversaryTextBox"
        Me.AnniversaryTextBox.Size = New System.Drawing.Size(300, 20)
        Me.AnniversaryTextBox.TabIndex = 0
        '
        'AnnDetailsBindingSource
        '
        Me.AnnDetailsBindingSource.DataMember = "AnnDetails"
        Me.AnnDetailsBindingSource.DataSource = Me.MyDataSet
        '
        'AnnDetailsTableAdapter
        '
        Me.AnnDetailsTableAdapter.ClearBeforeFill = True
        '
        'AnniversaryTableAdapter
        '
        Me.AnniversaryTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(AnniversaryLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AnniversaryTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.DescriptionTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(DescriptionLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(AnnIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.Save_Button)
        Me.SplitContainer2.Panel2.Controls.Add(Me.Cancel_Button)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.AnnIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Size = New System.Drawing.Size(503, 222)
        Me.SplitContainer2.SplitterDistance = 399
        Me.SplitContainer2.TabIndex = 25
        '
        'AnnDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(503, 222)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AnnDialog"
        Me.Text = "Anniversary"
        CType(Me.AnniversaryBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AnnDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents AnniversaryBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DescriptionTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents AnnIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Save_Button As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents AnniversaryTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents AnnDetailsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AnnDetailsTableAdapter As MainDataSetTableAdapters.AnnDetailsTableAdapter
    Friend WithEvents AnniversaryTableAdapter As MainDataSetTableAdapters.AnniversaryTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
