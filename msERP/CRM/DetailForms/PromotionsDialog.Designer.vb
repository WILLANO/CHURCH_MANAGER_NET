<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PromotionsDialog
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
        Dim PromotionIDLabel As System.Windows.Forms.Label
        Dim TypeLabel As System.Windows.Forms.Label
        Dim RegionsIDLabel As System.Windows.Forms.Label
        Dim ProductIDLabel As System.Windows.Forms.Label
        Dim StartDateLabel As System.Windows.Forms.Label
        Dim EndDateLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim CommentsLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PromotionsDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.DurationTextBox = New System.Windows.Forms.TextBox()
        Me.DurationLabel = New System.Windows.Forms.Label()
        Me.RegionEditButton = New System.Windows.Forms.Button()
        Me.ProductEditButton = New System.Windows.Forms.Button()
        Me.ProductIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PromotionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.RegionsIDComboBox = New System.Windows.Forms.ComboBox()
        Me.TypeTextBox = New System.Windows.Forms.TextBox()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CommentsTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.PromotionIDTextBox = New System.Windows.Forms.TextBox()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.ProductBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesRegionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.PromotionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PromotionsTableAdapter()
        Me.SalesRegionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesRegionsTableAdapter()
        Me.ProductTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProductTableAdapter()
        PromotionIDLabel = New System.Windows.Forms.Label()
        TypeLabel = New System.Windows.Forms.Label()
        RegionsIDLabel = New System.Windows.Forms.Label()
        ProductIDLabel = New System.Windows.Forms.Label()
        StartDateLabel = New System.Windows.Forms.Label()
        EndDateLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        CommentsLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.PromotionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PromotionIDLabel
        '
        PromotionIDLabel.AutoSize = True
        PromotionIDLabel.Location = New System.Drawing.Point(29, 45)
        PromotionIDLabel.Name = "PromotionIDLabel"
        PromotionIDLabel.Size = New System.Drawing.Size(71, 13)
        PromotionIDLabel.TabIndex = 0
        PromotionIDLabel.Text = "Promotion ID:"
        PromotionIDLabel.Visible = False
        '
        'TypeLabel
        '
        TypeLabel.AutoSize = True
        TypeLabel.Location = New System.Drawing.Point(19, 36)
        TypeLabel.Name = "TypeLabel"
        TypeLabel.Size = New System.Drawing.Size(34, 13)
        TypeLabel.TabIndex = 2
        TypeLabel.Text = "Type:"
        '
        'RegionsIDLabel
        '
        RegionsIDLabel.AutoSize = True
        RegionsIDLabel.Location = New System.Drawing.Point(19, 62)
        RegionsIDLabel.Name = "RegionsIDLabel"
        RegionsIDLabel.Size = New System.Drawing.Size(52, 13)
        RegionsIDLabel.TabIndex = 4
        RegionsIDLabel.Text = "Regions :"
        '
        'ProductIDLabel
        '
        ProductIDLabel.AutoSize = True
        ProductIDLabel.Location = New System.Drawing.Point(19, 88)
        ProductIDLabel.Name = "ProductIDLabel"
        ProductIDLabel.Size = New System.Drawing.Size(50, 13)
        ProductIDLabel.TabIndex = 6
        ProductIDLabel.Text = "Product :"
        '
        'StartDateLabel
        '
        StartDateLabel.AutoSize = True
        StartDateLabel.Location = New System.Drawing.Point(19, 115)
        StartDateLabel.Name = "StartDateLabel"
        StartDateLabel.Size = New System.Drawing.Size(58, 13)
        StartDateLabel.TabIndex = 8
        StartDateLabel.Text = "Start Date:"
        '
        'EndDateLabel
        '
        EndDateLabel.AutoSize = True
        EndDateLabel.Location = New System.Drawing.Point(19, 141)
        EndDateLabel.Name = "EndDateLabel"
        EndDateLabel.Size = New System.Drawing.Size(55, 13)
        EndDateLabel.TabIndex = 10
        EndDateLabel.Text = "End Date:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(16, 116)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 12
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'CommentsLabel
        '
        CommentsLabel.AutoSize = True
        CommentsLabel.Location = New System.Drawing.Point(18, 170)
        CommentsLabel.Name = "CommentsLabel"
        CommentsLabel.Size = New System.Drawing.Size(59, 13)
        CommentsLabel.TabIndex = 14
        CommentsLabel.Text = "Comments:"
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.DurationTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.DurationLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.RegionEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ProductEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.ProductIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.RegionsIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(TypeLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TypeTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(RegionsIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(ProductIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(StartDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(EndDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(CommentsLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CommentsTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 724
        Me.SplitContainer1.TabIndex = 2
        '
        'DurationTextBox
        '
        Me.DurationTextBox.Location = New System.Drawing.Point(99, 199)
        Me.DurationTextBox.Name = "DurationTextBox"
        Me.DurationTextBox.Size = New System.Drawing.Size(232, 20)
        Me.DurationTextBox.TabIndex = 6
        '
        'DurationLabel
        '
        Me.DurationLabel.AutoSize = True
        Me.DurationLabel.Location = New System.Drawing.Point(22, 199)
        Me.DurationLabel.Name = "DurationLabel"
        Me.DurationLabel.Size = New System.Drawing.Size(47, 13)
        Me.DurationLabel.TabIndex = 40
        Me.DurationLabel.Text = "Duration"
        '
        'RegionEditButton
        '
        Me.RegionEditButton.Location = New System.Drawing.Point(304, 59)
        Me.RegionEditButton.Name = "RegionEditButton"
        Me.RegionEditButton.Size = New System.Drawing.Size(27, 21)
        Me.RegionEditButton.TabIndex = 39
        Me.RegionEditButton.Text = "---"
        Me.RegionEditButton.UseVisualStyleBackColor = True
        '
        'ProductEditButton
        '
        Me.ProductEditButton.Location = New System.Drawing.Point(304, 86)
        Me.ProductEditButton.Name = "ProductEditButton"
        Me.ProductEditButton.Size = New System.Drawing.Size(27, 21)
        Me.ProductEditButton.TabIndex = 38
        Me.ProductEditButton.Text = "---"
        Me.ProductEditButton.UseVisualStyleBackColor = True
        '
        'ProductIDComboBox
        '
        Me.ProductIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PromotionsBindingSource, "ProductID", True))
        Me.ProductIDComboBox.FormattingEnabled = True
        Me.ProductIDComboBox.Location = New System.Drawing.Point(99, 85)
        Me.ProductIDComboBox.Name = "ProductIDComboBox"
        Me.ProductIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.ProductIDComboBox.TabIndex = 2
        '
        'PromotionsBindingSource
        '
        Me.PromotionsBindingSource.DataMember = "Promotions"
        Me.PromotionsBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RegionsIDComboBox
        '
        Me.RegionsIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PromotionsBindingSource, "RegionsID", True))
        Me.RegionsIDComboBox.FormattingEnabled = True
        Me.RegionsIDComboBox.Location = New System.Drawing.Point(98, 59)
        Me.RegionsIDComboBox.Name = "RegionsIDComboBox"
        Me.RegionsIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.RegionsIDComboBox.TabIndex = 1
        '
        'TypeTextBox
        '
        Me.TypeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PromotionsBindingSource, "Type", True))
        Me.TypeTextBox.Location = New System.Drawing.Point(99, 33)
        Me.TypeTextBox.Name = "TypeTextBox"
        Me.TypeTextBox.Size = New System.Drawing.Size(232, 20)
        Me.TypeTextBox.TabIndex = 0
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.PromotionsBindingSource, "StartDate", True))
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(99, 111)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(232, 20)
        Me.StartDateDateTimePicker.TabIndex = 3
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.PromotionsBindingSource, "EndDate", True))
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(99, 137)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(232, 20)
        Me.EndDateDateTimePicker.TabIndex = 4
        '
        'CommentsTextBox
        '
        Me.CommentsTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PromotionsBindingSource, "Comments", True))
        Me.CommentsTextBox.Location = New System.Drawing.Point(98, 167)
        Me.CommentsTextBox.Name = "CommentsTextBox"
        Me.CommentsTextBox.Size = New System.Drawing.Size(233, 20)
        Me.CommentsTextBox.TabIndex = 5
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(PromotionIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PromotionIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(101, 583)
        Me.SplitContainer2.SplitterDistance = 547
        Me.SplitContainer2.TabIndex = 42
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(7, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(91, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(32, 158)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 41
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'PromotionIDTextBox
        '
        Me.PromotionIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PromotionsBindingSource, "PromotionID", True))
        Me.PromotionIDTextBox.Location = New System.Drawing.Point(40, 67)
        Me.PromotionIDTextBox.Name = "PromotionIDTextBox"
        Me.PromotionIDTextBox.Size = New System.Drawing.Size(20, 20)
        Me.PromotionIDTextBox.TabIndex = 1
        Me.PromotionIDTextBox.Visible = False
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.PromotionsBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(40, 93)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(20, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 13
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(7, 3)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(91, 23)
        Me.CancelBtn.TabIndex = 0
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'ProductBindingSource
        '
        Me.ProductBindingSource.DataMember = "Product"
        Me.ProductBindingSource.DataSource = Me.MyDataset
        '
        'SalesRegionsBindingSource
        '
        Me.SalesRegionsBindingSource.DataMember = "SalesRegions"
        Me.SalesRegionsBindingSource.DataSource = Me.MyDataset
        '
        'PromotionsTableAdapter
        '
        Me.PromotionsTableAdapter.ClearBeforeFill = True
        '
        'SalesRegionsTableAdapter
        '
        Me.SalesRegionsTableAdapter.ClearBeforeFill = True
        '
        'ProductTableAdapter
        '
        Me.ProductTableAdapter.ClearBeforeFill = True
        '
        'PromotionsDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "PromotionsDialog"
        Me.Text = "Promotions Details"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.PromotionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents PromotionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PromotionsTableAdapter As MainDatasetTableAdapters.PromotionsTableAdapter
    Friend WithEvents ProductIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents RegionsIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents TypeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CommentsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PromotionIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SalesRegionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesRegionsTableAdapter As MainDatasetTableAdapters.SalesRegionsTableAdapter
    Friend WithEvents ProductBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductTableAdapter As MainDatasetTableAdapters.ProductTableAdapter
    Friend WithEvents RegionEditButton As System.Windows.Forms.Button
    Friend WithEvents ProductEditButton As System.Windows.Forms.Button
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents DurationTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DurationLabel As System.Windows.Forms.Label
End Class
