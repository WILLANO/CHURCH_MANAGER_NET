<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PaymentDialog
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
        Dim PaymentIDLabel As System.Windows.Forms.Label
        Dim CommisionsIDLabel As System.Windows.Forms.Label
        Dim AmountPaidLabel As System.Windows.Forms.Label
        Dim BalanceLabel As System.Windows.Forms.Label
        Dim LastUpdatedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PaymentDialog))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.CommEditButton = New System.Windows.Forms.Button()
        Me.CommissionIDComboBox = New System.Windows.Forms.ComboBox()
        Me.PaymentBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.CommissionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AmountPaidTextBox = New System.Windows.Forms.TextBox()
        Me.BalanceTextBox = New System.Windows.Forms.TextBox()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.PaymentIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.LastUpdatedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.PaymentTableAdapter = New ChurchManagement.MainDataSetTableAdapters.PaymentTableAdapter()
        Me.CommissionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CommissionsTableAdapter()
        PaymentIDLabel = New System.Windows.Forms.Label()
        CommisionsIDLabel = New System.Windows.Forms.Label()
        AmountPaidLabel = New System.Windows.Forms.Label()
        BalanceLabel = New System.Windows.Forms.Label()
        LastUpdatedLabel = New System.Windows.Forms.Label()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.PaymentBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CommissionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PaymentIDLabel
        '
        PaymentIDLabel.AutoSize = True
        PaymentIDLabel.Location = New System.Drawing.Point(15, 83)
        PaymentIDLabel.Name = "PaymentIDLabel"
        PaymentIDLabel.Size = New System.Drawing.Size(65, 13)
        PaymentIDLabel.TabIndex = 0
        PaymentIDLabel.Text = "Payment ID:"
        PaymentIDLabel.Visible = False
        '
        'CommisionsIDLabel
        '
        CommisionsIDLabel.AutoSize = True
        CommisionsIDLabel.Location = New System.Drawing.Point(26, 30)
        CommisionsIDLabel.Name = "CommisionsIDLabel"
        CommisionsIDLabel.Size = New System.Drawing.Size(109, 13)
        CommisionsIDLabel.TabIndex = 2
        CommisionsIDLabel.Text = "Commissions Amount:"
        '
        'AmountPaidLabel
        '
        AmountPaidLabel.AutoSize = True
        AmountPaidLabel.Location = New System.Drawing.Point(26, 60)
        AmountPaidLabel.Name = "AmountPaidLabel"
        AmountPaidLabel.Size = New System.Drawing.Size(70, 13)
        AmountPaidLabel.TabIndex = 4
        AmountPaidLabel.Text = "Amount Paid:"
        '
        'BalanceLabel
        '
        BalanceLabel.AutoSize = True
        BalanceLabel.Location = New System.Drawing.Point(26, 86)
        BalanceLabel.Name = "BalanceLabel"
        BalanceLabel.Size = New System.Drawing.Size(49, 13)
        BalanceLabel.TabIndex = 6
        BalanceLabel.Text = "Balance:"
        '
        'LastUpdatedLabel
        '
        LastUpdatedLabel.AutoSize = True
        LastUpdatedLabel.Location = New System.Drawing.Point(16, 129)
        LastUpdatedLabel.Name = "LastUpdatedLabel"
        LastUpdatedLabel.Size = New System.Drawing.Size(74, 13)
        LastUpdatedLabel.TabIndex = 8
        LastUpdatedLabel.Text = "Last Updated:"
        LastUpdatedLabel.Visible = False
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer1.Panel1.Controls.Add(Me.CommEditButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CommissionIDComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(CommisionsIDLabel)
        Me.SplitContainer1.Panel1.Controls.Add(AmountPaidLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AmountPaidTextBox)
        Me.SplitContainer1.Panel1.Controls.Add(BalanceLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BalanceTextBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 723
        Me.SplitContainer1.TabIndex = 2
        '
        'CommEditButton
        '
        Me.CommEditButton.Location = New System.Drawing.Point(352, 27)
        Me.CommEditButton.Name = "CommEditButton"
        Me.CommEditButton.Size = New System.Drawing.Size(26, 21)
        Me.CommEditButton.TabIndex = 40
        Me.CommEditButton.Text = "---"
        Me.CommEditButton.UseVisualStyleBackColor = True
        '
        'CommissionIDComboBox
        '
        Me.CommissionIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.PaymentBindingSource, "CommisionsID", True))
        Me.CommissionIDComboBox.DataSource = Me.CommissionsBindingSource
        Me.CommissionIDComboBox.DisplayMember = "Amount"
        Me.CommissionIDComboBox.FormattingEnabled = True
        Me.CommissionIDComboBox.Location = New System.Drawing.Point(146, 27)
        Me.CommissionIDComboBox.Name = "CommissionIDComboBox"
        Me.CommissionIDComboBox.Size = New System.Drawing.Size(200, 21)
        Me.CommissionIDComboBox.TabIndex = 8
        '
        'PaymentBindingSource
        '
        Me.PaymentBindingSource.DataMember = "Payment"
        Me.PaymentBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CommissionsBindingSource
        '
        Me.CommissionsBindingSource.DataMember = "Commissions"
        Me.CommissionsBindingSource.DataSource = Me.MyDataset
        '
        'AmountPaidTextBox
        '
        Me.AmountPaidTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "AmountPaid", True))
        Me.AmountPaidTextBox.Location = New System.Drawing.Point(146, 57)
        Me.AmountPaidTextBox.Name = "AmountPaidTextBox"
        Me.AmountPaidTextBox.Size = New System.Drawing.Size(232, 20)
        Me.AmountPaidTextBox.TabIndex = 5
        '
        'BalanceTextBox
        '
        Me.BalanceTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "Balance", True))
        Me.BalanceTextBox.Location = New System.Drawing.Point(146, 83)
        Me.BalanceTextBox.Name = "BalanceTextBox"
        Me.BalanceTextBox.Size = New System.Drawing.Size(232, 20)
        Me.BalanceTextBox.TabIndex = 7
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.PaymentIDTextBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.LastUpdatedDateTimePicker)
        Me.SplitContainer2.Panel1.Controls.Add(PaymentIDLabel)
        Me.SplitContainer2.Panel1.Controls.Add(LastUpdatedLabel)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(102, 583)
        Me.SplitContainer2.SplitterDistance = 546
        Me.SplitContainer2.TabIndex = 40
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(43, 197)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 39
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'PaymentIDTextBox
        '
        Me.PaymentIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.PaymentBindingSource, "PaymentID", True))
        Me.PaymentIDTextBox.Location = New System.Drawing.Point(17, 98)
        Me.PaymentIDTextBox.Name = "PaymentIDTextBox"
        Me.PaymentIDTextBox.Size = New System.Drawing.Size(72, 20)
        Me.PaymentIDTextBox.TabIndex = 1
        Me.PaymentIDTextBox.Visible = False
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(8, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(91, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'LastUpdatedDateTimePicker
        '
        Me.LastUpdatedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.PaymentBindingSource, "LastUpdated", True))
        Me.LastUpdatedDateTimePicker.Location = New System.Drawing.Point(18, 145)
        Me.LastUpdatedDateTimePicker.Name = "LastUpdatedDateTimePicker"
        Me.LastUpdatedDateTimePicker.Size = New System.Drawing.Size(78, 20)
        Me.LastUpdatedDateTimePicker.TabIndex = 9
        Me.LastUpdatedDateTimePicker.Visible = False
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(8, 7)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(91, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'PaymentTableAdapter
        '
        Me.PaymentTableAdapter.ClearBeforeFill = True
        '
        'CommissionsTableAdapter
        '
        Me.CommissionsTableAdapter.ClearBeforeFill = True
        '
        'PaymentDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "PaymentDialog"
        Me.Text = "Payments Details"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.PaymentBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CommissionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents PaymentBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents PaymentTableAdapter As MainDataSetTableAdapters.PaymentTableAdapter
    Friend WithEvents AmountPaidTextBox As System.Windows.Forms.TextBox
    Friend WithEvents BalanceTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PaymentIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LastUpdatedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents CommissionIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents CommEditButton As System.Windows.Forms.Button
    Friend WithEvents CommissionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CommissionsTableAdapter As MainDataSetTableAdapters.CommissionsTableAdapter
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
