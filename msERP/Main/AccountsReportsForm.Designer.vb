<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AccountsReportsForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AccountsReportsForm))
        Me.AssetsButton = New System.Windows.Forms.Button()
        Me.LiabilitiesButton = New System.Windows.Forms.Button()
        Me.TrialBalanceButton = New System.Windows.Forms.Button()
        Me.IncomeStatementButton = New System.Windows.Forms.Button()
        Me.BalanceSheetButton = New System.Windows.Forms.Button()
        Me.CashFlowStatementButton = New System.Windows.Forms.Button()
        Me.TaxStatementButton = New System.Windows.Forms.Button()
        Me.AuditTrailButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'AssetsButton
        '
        Me.AssetsButton.Location = New System.Drawing.Point(12, 12)
        Me.AssetsButton.Name = "AssetsButton"
        Me.AssetsButton.Size = New System.Drawing.Size(222, 23)
        Me.AssetsButton.TabIndex = 0
        Me.AssetsButton.Text = "Assets"
        Me.AssetsButton.UseVisualStyleBackColor = True
        '
        'LiabilitiesButton
        '
        Me.LiabilitiesButton.Location = New System.Drawing.Point(12, 41)
        Me.LiabilitiesButton.Name = "LiabilitiesButton"
        Me.LiabilitiesButton.Size = New System.Drawing.Size(222, 23)
        Me.LiabilitiesButton.TabIndex = 1
        Me.LiabilitiesButton.Text = "Liabilities"
        Me.LiabilitiesButton.UseVisualStyleBackColor = True
        '
        'TrialBalanceButton
        '
        Me.TrialBalanceButton.Location = New System.Drawing.Point(12, 70)
        Me.TrialBalanceButton.Name = "TrialBalanceButton"
        Me.TrialBalanceButton.Size = New System.Drawing.Size(222, 23)
        Me.TrialBalanceButton.TabIndex = 2
        Me.TrialBalanceButton.Text = "Trial Balance"
        Me.TrialBalanceButton.UseVisualStyleBackColor = True
        '
        'IncomeStatementButton
        '
        Me.IncomeStatementButton.Location = New System.Drawing.Point(12, 99)
        Me.IncomeStatementButton.Name = "IncomeStatementButton"
        Me.IncomeStatementButton.Size = New System.Drawing.Size(222, 23)
        Me.IncomeStatementButton.TabIndex = 3
        Me.IncomeStatementButton.Text = "Income Statment"
        Me.IncomeStatementButton.UseVisualStyleBackColor = True
        '
        'BalanceSheetButton
        '
        Me.BalanceSheetButton.Location = New System.Drawing.Point(12, 128)
        Me.BalanceSheetButton.Name = "BalanceSheetButton"
        Me.BalanceSheetButton.Size = New System.Drawing.Size(222, 23)
        Me.BalanceSheetButton.TabIndex = 4
        Me.BalanceSheetButton.Text = "Balance Sheet"
        Me.BalanceSheetButton.UseVisualStyleBackColor = True
        '
        'CashFlowStatementButton
        '
        Me.CashFlowStatementButton.Location = New System.Drawing.Point(12, 157)
        Me.CashFlowStatementButton.Name = "CashFlowStatementButton"
        Me.CashFlowStatementButton.Size = New System.Drawing.Size(222, 23)
        Me.CashFlowStatementButton.TabIndex = 5
        Me.CashFlowStatementButton.Text = "Cash Flow Statement"
        Me.CashFlowStatementButton.UseVisualStyleBackColor = True
        '
        'TaxStatementButton
        '
        Me.TaxStatementButton.Location = New System.Drawing.Point(12, 186)
        Me.TaxStatementButton.Name = "TaxStatementButton"
        Me.TaxStatementButton.Size = New System.Drawing.Size(222, 23)
        Me.TaxStatementButton.TabIndex = 6
        Me.TaxStatementButton.Text = "Tax Statement"
        Me.TaxStatementButton.UseVisualStyleBackColor = True
        '
        'AuditTrailButton
        '
        Me.AuditTrailButton.Location = New System.Drawing.Point(12, 215)
        Me.AuditTrailButton.Name = "AuditTrailButton"
        Me.AuditTrailButton.Size = New System.Drawing.Size(222, 23)
        Me.AuditTrailButton.TabIndex = 7
        Me.AuditTrailButton.Text = "Audit Trail"
        Me.AuditTrailButton.UseVisualStyleBackColor = True
        '
        'AccountsReportsForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(254, 252)
        Me.Controls.Add(Me.AuditTrailButton)
        Me.Controls.Add(Me.TaxStatementButton)
        Me.Controls.Add(Me.CashFlowStatementButton)
        Me.Controls.Add(Me.BalanceSheetButton)
        Me.Controls.Add(Me.IncomeStatementButton)
        Me.Controls.Add(Me.TrialBalanceButton)
        Me.Controls.Add(Me.LiabilitiesButton)
        Me.Controls.Add(Me.AssetsButton)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "AccountsReportsForm"
        Me.Text = " Reports"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents AssetsButton As System.Windows.Forms.Button
    Friend WithEvents LiabilitiesButton As System.Windows.Forms.Button
    Friend WithEvents TrialBalanceButton As System.Windows.Forms.Button
    Friend WithEvents IncomeStatementButton As System.Windows.Forms.Button
    Friend WithEvents BalanceSheetButton As System.Windows.Forms.Button
    Friend WithEvents CashFlowStatementButton As System.Windows.Forms.Button
    Friend WithEvents TaxStatementButton As System.Windows.Forms.Button
    Friend WithEvents AuditTrailButton As System.Windows.Forms.Button
End Class
