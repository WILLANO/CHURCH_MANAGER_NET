<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReconciliatonWizard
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
        Me.MyDataSet = New MainDataSet()
        Me.AccountsTableAdapter = New MainDataSetTableAdapters.AccountsTableAdapter()
        Me.ReconAccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DialogBankReconciliationWizardPanel = New System.Windows.Forms.Panel()
        Me.DialogBankReconciliationWizardCancelButton = New System.Windows.Forms.Button()
        Me.DialogBankReconciliationWizardContinueButton = New System.Windows.Forms.Button()
        Me.DialogBankReconciliationWizardIntEarnedTextBox = New System.Windows.Forms.TextBox()
        Me.DialogBankReconciliationWizardBankChargesTextBox = New System.Windows.Forms.TextBox()
        Me.DialogBankReconciliationWizardEndBalTextBox = New System.Windows.Forms.TextBox()
        Me.DialogBankReconciliationWizardBegBalTextBox = New System.Windows.Forms.TextBox()
        Me.DialogBankReconciliationWizardStatementDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.DialogBankReconciliationWizardAccountComboBox = New System.Windows.Forms.ComboBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReconAccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DialogBankReconciliationWizardPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'ReconAccountsBindingSource
        '
        Me.ReconAccountsBindingSource.DataMember = "Accounts"
        Me.ReconAccountsBindingSource.DataSource = Me.MyDataSet
        '
        'DialogBankReconciliationWizardPanel
        '
        Me.DialogBankReconciliationWizardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardCancelButton)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardContinueButton)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardIntEarnedTextBox)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardBankChargesTextBox)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardEndBalTextBox)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardBegBalTextBox)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardStatementDateDateTimePicker)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.DialogBankReconciliationWizardAccountComboBox)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.Label18)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.Label17)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.Label16)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.Label15)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.Label14)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.Label13)
        Me.DialogBankReconciliationWizardPanel.Controls.Add(Me.Label12)
        Me.DialogBankReconciliationWizardPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DialogBankReconciliationWizardPanel.Location = New System.Drawing.Point(0, 0)
        Me.DialogBankReconciliationWizardPanel.Name = "DialogBankReconciliationWizardPanel"
        Me.DialogBankReconciliationWizardPanel.Size = New System.Drawing.Size(599, 433)
        Me.DialogBankReconciliationWizardPanel.TabIndex = 0
        '
        'DialogBankReconciliationWizardCancelButton
        '
        Me.DialogBankReconciliationWizardCancelButton.Location = New System.Drawing.Point(252, 299)
        Me.DialogBankReconciliationWizardCancelButton.Name = "DialogBankReconciliationWizardCancelButton"
        Me.DialogBankReconciliationWizardCancelButton.Size = New System.Drawing.Size(75, 23)
        Me.DialogBankReconciliationWizardCancelButton.TabIndex = 7
        Me.DialogBankReconciliationWizardCancelButton.Text = "Cancel"
        Me.DialogBankReconciliationWizardCancelButton.UseVisualStyleBackColor = True
        '
        'DialogBankReconciliationWizardContinueButton
        '
        Me.DialogBankReconciliationWizardContinueButton.Location = New System.Drawing.Point(162, 299)
        Me.DialogBankReconciliationWizardContinueButton.Name = "DialogBankReconciliationWizardContinueButton"
        Me.DialogBankReconciliationWizardContinueButton.Size = New System.Drawing.Size(75, 23)
        Me.DialogBankReconciliationWizardContinueButton.TabIndex = 6
        Me.DialogBankReconciliationWizardContinueButton.Text = "Continue"
        Me.DialogBankReconciliationWizardContinueButton.UseVisualStyleBackColor = True
        '
        'DialogBankReconciliationWizardIntEarnedTextBox
        '
        Me.DialogBankReconciliationWizardIntEarnedTextBox.Location = New System.Drawing.Point(119, 232)
        Me.DialogBankReconciliationWizardIntEarnedTextBox.Name = "DialogBankReconciliationWizardIntEarnedTextBox"
        Me.DialogBankReconciliationWizardIntEarnedTextBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.DialogBankReconciliationWizardIntEarnedTextBox.Size = New System.Drawing.Size(251, 20)
        Me.DialogBankReconciliationWizardIntEarnedTextBox.TabIndex = 5
        '
        'DialogBankReconciliationWizardBankChargesTextBox
        '
        Me.DialogBankReconciliationWizardBankChargesTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.DialogBankReconciliationWizardBankChargesTextBox.Location = New System.Drawing.Point(119, 206)
        Me.DialogBankReconciliationWizardBankChargesTextBox.Name = "DialogBankReconciliationWizardBankChargesTextBox"
        Me.DialogBankReconciliationWizardBankChargesTextBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.DialogBankReconciliationWizardBankChargesTextBox.Size = New System.Drawing.Size(251, 20)
        Me.DialogBankReconciliationWizardBankChargesTextBox.TabIndex = 4
        '
        'DialogBankReconciliationWizardEndBalTextBox
        '
        Me.DialogBankReconciliationWizardEndBalTextBox.Location = New System.Drawing.Point(119, 141)
        Me.DialogBankReconciliationWizardEndBalTextBox.Name = "DialogBankReconciliationWizardEndBalTextBox"
        Me.DialogBankReconciliationWizardEndBalTextBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.DialogBankReconciliationWizardEndBalTextBox.Size = New System.Drawing.Size(251, 20)
        Me.DialogBankReconciliationWizardEndBalTextBox.TabIndex = 3
        '
        'DialogBankReconciliationWizardBegBalTextBox
        '
        Me.DialogBankReconciliationWizardBegBalTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.DialogBankReconciliationWizardBegBalTextBox.Location = New System.Drawing.Point(119, 113)
        Me.DialogBankReconciliationWizardBegBalTextBox.Name = "DialogBankReconciliationWizardBegBalTextBox"
        Me.DialogBankReconciliationWizardBegBalTextBox.ReadOnly = True
        Me.DialogBankReconciliationWizardBegBalTextBox.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.DialogBankReconciliationWizardBegBalTextBox.Size = New System.Drawing.Size(251, 20)
        Me.DialogBankReconciliationWizardBegBalTextBox.TabIndex = 2
        '
        'DialogBankReconciliationWizardStatementDateDateTimePicker
        '
        Me.DialogBankReconciliationWizardStatementDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DialogBankReconciliationWizardStatementDateDateTimePicker.Location = New System.Drawing.Point(120, 75)
        Me.DialogBankReconciliationWizardStatementDateDateTimePicker.Name = "DialogBankReconciliationWizardStatementDateDateTimePicker"
        Me.DialogBankReconciliationWizardStatementDateDateTimePicker.Size = New System.Drawing.Size(250, 20)
        Me.DialogBankReconciliationWizardStatementDateDateTimePicker.TabIndex = 1
        '
        'DialogBankReconciliationWizardAccountComboBox
        '
        Me.DialogBankReconciliationWizardAccountComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.DialogBankReconciliationWizardAccountComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.DialogBankReconciliationWizardAccountComboBox.DataSource = Me.ReconAccountsBindingSource
        Me.DialogBankReconciliationWizardAccountComboBox.DisplayMember = "Account"
        Me.DialogBankReconciliationWizardAccountComboBox.FormattingEnabled = True
        Me.DialogBankReconciliationWizardAccountComboBox.Location = New System.Drawing.Point(119, 48)
        Me.DialogBankReconciliationWizardAccountComboBox.Name = "DialogBankReconciliationWizardAccountComboBox"
        Me.DialogBankReconciliationWizardAccountComboBox.Size = New System.Drawing.Size(251, 21)
        Me.DialogBankReconciliationWizardAccountComboBox.TabIndex = 0
        Me.DialogBankReconciliationWizardAccountComboBox.ValueMember = "AccountID"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(10, 235)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(88, 13)
        Me.Label18.TabIndex = 6
        Me.Label18.Text = "Interest Charged:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(10, 209)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(83, 13)
        Me.Label17.TabIndex = 5
        Me.Label17.Text = "Service Charge:"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(10, 144)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(77, 13)
        Me.Label16.TabIndex = 4
        Me.Label16.Text = "Bank Balance:"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(10, 116)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(100, 13)
        Me.Label15.TabIndex = 3
        Me.Label15.Text = "Cashbook Balance:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(10, 79)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(107, 13)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "Last Statement Date:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(10, 51)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(50, 13)
        Me.Label13.TabIndex = 1
        Me.Label13.Text = "Account:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Blue
        Me.Label12.Location = New System.Drawing.Point(344, 9)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(202, 24)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "Begin Reconciliation"
        '
        'ReconciliatonWizard
        '
        Me.AcceptButton = Me.DialogBankReconciliationWizardContinueButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(599, 433)
        Me.Controls.Add(Me.DialogBankReconciliationWizardPanel)
        Me.Name = "ReconciliatonWizard"
        Me.Text = " Reconciliaton Wizard"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReconAccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DialogBankReconciliationWizardPanel.ResumeLayout(False)
        Me.DialogBankReconciliationWizardPanel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents ReconAccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DialogBankReconciliationWizardPanel As System.Windows.Forms.Panel
    Friend WithEvents DialogBankReconciliationWizardCancelButton As System.Windows.Forms.Button
    Friend WithEvents DialogBankReconciliationWizardContinueButton As System.Windows.Forms.Button
    Friend WithEvents DialogBankReconciliationWizardIntEarnedTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogBankReconciliationWizardBankChargesTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogBankReconciliationWizardEndBalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogBankReconciliationWizardBegBalTextBox As System.Windows.Forms.TextBox
    Friend WithEvents DialogBankReconciliationWizardStatementDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents DialogBankReconciliationWizardAccountComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
End Class
