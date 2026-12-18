<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CompanyForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CompanyForm))
        Me.CompanyInfoButton = New System.Windows.Forms.Button()
        Me.ChartOfAccountsButton = New System.Windows.Forms.Button()
        Me.ItemsButton = New System.Windows.Forms.Button()
        Me.ClassOfTransactionsButton = New System.Windows.Forms.Button()
        Me.TitleButton = New System.Windows.Forms.Button()
        Me.CapitalisationButton = New System.Windows.Forms.Button()
        Me.DepreciationButton = New System.Windows.Forms.Button()
        Me.SetupUsersButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'CompanyInfoButton
        '
        Me.CompanyInfoButton.Location = New System.Drawing.Point(12, 12)
        Me.CompanyInfoButton.Name = "CompanyInfoButton"
        Me.CompanyInfoButton.Size = New System.Drawing.Size(222, 23)
        Me.CompanyInfoButton.TabIndex = 0
        Me.CompanyInfoButton.Text = "Company Info"
        Me.CompanyInfoButton.UseVisualStyleBackColor = True
        '
        'ChartOfAccountsButton
        '
        Me.ChartOfAccountsButton.Location = New System.Drawing.Point(12, 41)
        Me.ChartOfAccountsButton.Name = "ChartOfAccountsButton"
        Me.ChartOfAccountsButton.Size = New System.Drawing.Size(222, 23)
        Me.ChartOfAccountsButton.TabIndex = 1
        Me.ChartOfAccountsButton.Text = "Chart of Accounts"
        Me.ChartOfAccountsButton.UseVisualStyleBackColor = True
        '
        'ItemsButton
        '
        Me.ItemsButton.Location = New System.Drawing.Point(12, 69)
        Me.ItemsButton.Name = "ItemsButton"
        Me.ItemsButton.Size = New System.Drawing.Size(222, 23)
        Me.ItemsButton.TabIndex = 2
        Me.ItemsButton.Text = "Items"
        Me.ItemsButton.UseVisualStyleBackColor = True
        '
        'ClassOfTransactionsButton
        '
        Me.ClassOfTransactionsButton.Location = New System.Drawing.Point(12, 98)
        Me.ClassOfTransactionsButton.Name = "ClassOfTransactionsButton"
        Me.ClassOfTransactionsButton.Size = New System.Drawing.Size(222, 23)
        Me.ClassOfTransactionsButton.TabIndex = 3
        Me.ClassOfTransactionsButton.Text = "Class of Transactions"
        Me.ClassOfTransactionsButton.UseVisualStyleBackColor = True
        '
        'TitleButton
        '
        Me.TitleButton.Location = New System.Drawing.Point(12, 127)
        Me.TitleButton.Name = "TitleButton"
        Me.TitleButton.Size = New System.Drawing.Size(222, 23)
        Me.TitleButton.TabIndex = 4
        Me.TitleButton.Text = "Title"
        Me.TitleButton.UseVisualStyleBackColor = True
        '
        'CapitalisationButton
        '
        Me.CapitalisationButton.Location = New System.Drawing.Point(12, 156)
        Me.CapitalisationButton.Name = "CapitalisationButton"
        Me.CapitalisationButton.Size = New System.Drawing.Size(222, 23)
        Me.CapitalisationButton.TabIndex = 5
        Me.CapitalisationButton.Text = "Capitalisation"
        Me.CapitalisationButton.UseVisualStyleBackColor = True
        '
        'DepreciationButton
        '
        Me.DepreciationButton.Location = New System.Drawing.Point(12, 185)
        Me.DepreciationButton.Name = "DepreciationButton"
        Me.DepreciationButton.Size = New System.Drawing.Size(222, 23)
        Me.DepreciationButton.TabIndex = 6
        Me.DepreciationButton.Text = "Depreciation"
        Me.DepreciationButton.UseVisualStyleBackColor = True
        '
        'SetupUsersButton
        '
        Me.SetupUsersButton.Location = New System.Drawing.Point(12, 214)
        Me.SetupUsersButton.Name = "SetupUsersButton"
        Me.SetupUsersButton.Size = New System.Drawing.Size(222, 23)
        Me.SetupUsersButton.TabIndex = 7
        Me.SetupUsersButton.Text = "Setup Users"
        Me.SetupUsersButton.UseVisualStyleBackColor = True
        '
        'CompanyForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(267, 261)
        Me.Controls.Add(Me.SetupUsersButton)
        Me.Controls.Add(Me.DepreciationButton)
        Me.Controls.Add(Me.CapitalisationButton)
        Me.Controls.Add(Me.TitleButton)
        Me.Controls.Add(Me.ClassOfTransactionsButton)
        Me.Controls.Add(Me.ItemsButton)
        Me.Controls.Add(Me.ChartOfAccountsButton)
        Me.Controls.Add(Me.CompanyInfoButton)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CompanyForm"
        Me.Text = " Company"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CompanyInfoButton As System.Windows.Forms.Button
    Friend WithEvents ChartOfAccountsButton As System.Windows.Forms.Button
    Friend WithEvents ItemsButton As System.Windows.Forms.Button
    Friend WithEvents ClassOfTransactionsButton As System.Windows.Forms.Button
    Friend WithEvents TitleButton As System.Windows.Forms.Button
    Friend WithEvents CapitalisationButton As System.Windows.Forms.Button
    Friend WithEvents DepreciationButton As System.Windows.Forms.Button
    Friend WithEvents SetupUsersButton As System.Windows.Forms.Button
End Class
