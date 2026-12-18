<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class YearDialog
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
        Dim YearIDLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim PayrollYearLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(YearDialog))
        Me.PayrollYearBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.Cancel_Button = New System.Windows.Forms.Button()
        Me.YearIDTextBox = New System.Windows.Forms.TextBox()
        Me.Save_Button = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.PayrollYearTextBox = New System.Windows.Forms.TextBox()
        Me.PayrollYearTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PayrollYearTableAdapter()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        YearIDLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        PayrollYearLabel = New System.Windows.Forms.Label()
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'YearIDLabel
        '
        YearIDLabel.AutoSize = True
        YearIDLabel.Location = New System.Drawing.Point(6, 73)
        YearIDLabel.Name = "YearIDLabel"
        YearIDLabel.Size = New System.Drawing.Size(46, 13)
        YearIDLabel.TabIndex = 0
        YearIDLabel.Text = "Year ID:"
        YearIDLabel.Visible = False
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(6, 112)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(66, 13)
        LastUpdatedLabel.TabIndex = 4
        LastUpdatedLabel.Text = "Date Stamp:"
        LastUpdatedLabel.Visible = False
        '
        'PayrollYearLabel
        '
        PayrollYearLabel.AutoSize = True
        PayrollYearLabel.Location = New System.Drawing.Point(6, 18)
        PayrollYearLabel.Name = "PayrollYearLabel"
        PayrollYearLabel.Size = New System.Drawing.Size(66, 13)
        PayrollYearLabel.TabIndex = 2
        PayrollYearLabel.Text = "Payroll Year:"
        '
        'PayrollYearBindingSource
        '
        Me.PayrollYearBindingSource.DataMember = "PayrollYear"
        Me.PayrollYearBindingSource.DataSource = Me.MyDataSet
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
        Me.Cancel_Button.Location = New System.Drawing.Point(9, 172)
        Me.Cancel_Button.Name = "Cancel_Button"
        Me.Cancel_Button.Size = New System.Drawing.Size(75, 23)
        Me.Cancel_Button.TabIndex = 1
        Me.Cancel_Button.Text = "Cancel"
        Me.Cancel_Button.UseVisualStyleBackColor = True
        '
        'YearIDTextBox
        '
        Me.YearIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayrollYearBindingSource, "YearID", True))
        Me.YearIDTextBox.Enabled = False
        Me.YearIDTextBox.Location = New System.Drawing.Point(9, 89)
        Me.YearIDTextBox.Name = "YearIDTextBox"
        Me.YearIDTextBox.Size = New System.Drawing.Size(55, 20)
        Me.YearIDTextBox.TabIndex = 1
        Me.YearIDTextBox.Visible = False
        '
        'Save_Button
        '
        Me.Save_Button.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Save_Button.Location = New System.Drawing.Point(9, 12)
        Me.Save_Button.Name = "Save_Button"
        Me.Save_Button.Size = New System.Drawing.Size(75, 23)
        Me.Save_Button.TabIndex = 0
        Me.Save_Button.Text = "Save"
        Me.Save_Button.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.PayrollYearBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Enabled = False
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(9, 128)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(67, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 5
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'PayrollYearTextBox
        '
        Me.PayrollYearTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PayrollYearBindingSource, "PayrollYear", True))
        Me.PayrollYearTextBox.Location = New System.Drawing.Point(78, 15)
        Me.PayrollYearTextBox.Name = "PayrollYearTextBox"
        Me.PayrollYearTextBox.Size = New System.Drawing.Size(266, 20)
        Me.PayrollYearTextBox.TabIndex = 0
        '
        'PayrollYearTableAdapter
        '
        Me.PayrollYearTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer2.Panel1.Controls.Add(PayrollYearLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PayrollYearTextBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(YearIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.Save_Button)
        Me.SplitContainer2.Panel2.Controls.Add(Me.Cancel_Button)
        Me.SplitContainer2.Panel2.Controls.Add(LastUpdatedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.YearIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Size = New System.Drawing.Size(466, 209)
        Me.SplitContainer2.SplitterDistance = 362
        Me.SplitContainer2.TabIndex = 25
        '
        'YearDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(466, 209)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "YearDialog"
        Me.Text = "Year Details"
        CType(Me.PayrollYearBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PayrollYearBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Cancel_Button As System.Windows.Forms.Button
    Friend WithEvents YearIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Save_Button As System.Windows.Forms.Button
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents PayrollYearTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents PayrollYearTableAdapter As MainDataSetTableAdapters.PayrollYearTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
