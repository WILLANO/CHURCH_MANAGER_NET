<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CurrencyDialog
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
        Dim CurrencyIDLabel As System.Windows.Forms.Label
        Dim CurrencyLabel As System.Windows.Forms.Label
        Dim SymbolLabel As System.Windows.Forms.Label
        Dim RateLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CurrencyDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.CurrencyIDTextBox = New System.Windows.Forms.TextBox()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.CurrencyTextBox = New System.Windows.Forms.TextBox()
        Me.SymbolTextBox = New System.Windows.Forms.TextBox()
        Me.RateTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        CurrencyIDLabel = New System.Windows.Forms.Label()
        CurrencyLabel = New System.Windows.Forms.Label()
        SymbolLabel = New System.Windows.Forms.Label()
        RateLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'CurrencyIDLabel
        '
        CurrencyIDLabel.AutoSize = True
        CurrencyIDLabel.Location = New System.Drawing.Point(13, 125)
        CurrencyIDLabel.Name = "CurrencyIDLabel"
        CurrencyIDLabel.Size = New System.Drawing.Size(66, 13)
        CurrencyIDLabel.TabIndex = 0
        CurrencyIDLabel.Text = "Currency ID:"
        CurrencyIDLabel.Visible = False
        '
        'CurrencyLabel
        '
        CurrencyLabel.AutoSize = True
        CurrencyLabel.Location = New System.Drawing.Point(13, 15)
        CurrencyLabel.Name = "CurrencyLabel"
        CurrencyLabel.Size = New System.Drawing.Size(52, 13)
        CurrencyLabel.TabIndex = 2
        CurrencyLabel.Text = "Currency:"
        '
        'SymbolLabel
        '
        SymbolLabel.AutoSize = True
        SymbolLabel.Location = New System.Drawing.Point(13, 41)
        SymbolLabel.Name = "SymbolLabel"
        SymbolLabel.Size = New System.Drawing.Size(44, 13)
        SymbolLabel.TabIndex = 4
        SymbolLabel.Text = "Symbol:"
        '
        'RateLabel
        '
        RateLabel.AutoSize = True
        RateLabel.Location = New System.Drawing.Point(13, 67)
        RateLabel.Name = "RateLabel"
        RateLabel.Size = New System.Drawing.Size(33, 13)
        RateLabel.TabIndex = 6
        RateLabel.Text = "Rate:"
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
        Me.SplitContainer1.Panel1.Controls.Add(CurrencyIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CurrencyIDTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(CurrencyLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CurrencyTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(SymbolLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.SymbolTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(RateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.RateTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(458, 170)
        Me.SplitContainer1.SplitterDistance = 352
        Me.SplitContainer1.TabIndex = 1
        '
        'CurrencyIDTextBox
        '
        Me.CurrencyIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CurrencyBindingSource, "CurrencyID", True))
        Me.CurrencyIDTextBox.Location = New System.Drawing.Point(85, 122)
        Me.CurrencyIDTextBox.Name = "CurrencyIDTextBox"
        Me.CurrencyIDTextBox.Size = New System.Drawing.Size(27, 20)
        Me.CurrencyIDTextBox.TabIndex = 1
        Me.CurrencyIDTextBox.Visible = False
        '
        'CurrencyBindingSource
        '
        Me.CurrencyBindingSource.DataMember = "Currency"
        Me.CurrencyBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CurrencyTextBox
        '
        Me.CurrencyTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CurrencyBindingSource, "Currency", True))
        Me.CurrencyTextBox.Location = New System.Drawing.Point(71, 12)
        Me.CurrencyTextBox.Name = "CurrencyTextBox"
        Me.CurrencyTextBox.Size = New System.Drawing.Size(243, 20)
        Me.CurrencyTextBox.TabIndex = 3
        '
        'SymbolTextBox
        '
        Me.SymbolTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CurrencyBindingSource, "Symbol", True))
        Me.SymbolTextBox.Location = New System.Drawing.Point(71, 38)
        Me.SymbolTextBox.Name = "SymbolTextBox"
        Me.SymbolTextBox.Size = New System.Drawing.Size(243, 20)
        Me.SymbolTextBox.TabIndex = 5
        '
        'RateTextBox
        '
        Me.RateTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.CurrencyBindingSource, "Rate", True))
        Me.RateTextBox.Location = New System.Drawing.Point(71, 64)
        Me.RateTextBox.Name = "RateTextBox"
        Me.RateTextBox.Size = New System.Drawing.Size(243, 20)
        Me.RateTextBox.TabIndex = 7
        Me.RateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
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
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(98, 166)
        Me.SplitContainer2.SplitterDistance = 112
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
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(11, 14)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'CurrencyTableAdapter
        '
        Me.CurrencyTableAdapter.ClearBeforeFill = True
        '
        'CurrencyDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(458, 170)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CurrencyDialog"
        Me.Text = "Currency Details"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents CurrencyIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CurrencyTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SymbolTextBox As System.Windows.Forms.TextBox
    Friend WithEvents RateTextBox As System.Windows.Forms.TextBox
End Class
