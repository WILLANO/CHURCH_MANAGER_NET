<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserManagement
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UserManagement))
        Me.PreviousButton = New System.Windows.Forms.Button()
        Me.NextButton = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.FinishLabel = New System.Windows.Forms.Label()
        Me.BankingLabel = New System.Windows.Forms.Label()
        Me.FinancialLabel = New System.Windows.Forms.Label()
        Me.RecordsLabel = New System.Windows.Forms.Label()
        Me.CompanyLabel = New System.Windows.Forms.Label()
        Me.ModulesLabel = New System.Windows.Forms.Label()
        Me.IntroLabel = New System.Windows.Forms.Label()
        Me.SplitContainer = New System.Windows.Forms.SplitContainer()
        Me.SplitContainer.Panel1.SuspendLayout()
        Me.SplitContainer.SuspendLayout()
        Me.SuspendLayout()
        '
        'PreviousButton
        '
        '    Me.PreviousButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        Me.PreviousButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PreviousButton.Location = New System.Drawing.Point(569, 426)
        Me.PreviousButton.Name = "PreviousButton"
        Me.PreviousButton.Size = New System.Drawing.Size(75, 23)
        Me.PreviousButton.TabIndex = 2
        Me.PreviousButton.Text = "&Previous"
        Me.PreviousButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.PreviousButton.UseVisualStyleBackColor = True
        '
        'NextButton
        '
        '  Me.NextButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        Me.NextButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.NextButton.Location = New System.Drawing.Point(650, 426)
        Me.NextButton.Name = "NextButton"
        Me.NextButton.Size = New System.Drawing.Size(75, 23)
        Me.NextButton.TabIndex = 3
        Me.NextButton.Text = "&Next"
        Me.NextButton.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        '   Me.SaveButton.Image = Global.ChurchManagement.My.Resources.Resources.stopped
        Me.SaveButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SaveButton.Location = New System.Drawing.Point(226, 426)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(95, 23)
        Me.SaveButton.TabIndex = 4
        Me.SaveButton.Text = "&Save && Leave"
        Me.SaveButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'FinishLabel
        '
        Me.FinishLabel.AutoSize = True
        Me.FinishLabel.ForeColor = System.Drawing.Color.Blue
        Me.FinishLabel.Location = New System.Drawing.Point(25, 298)
        Me.FinishLabel.Name = "FinishLabel"
        Me.FinishLabel.Size = New System.Drawing.Size(34, 13)
        Me.FinishLabel.TabIndex = 6
        Me.FinishLabel.Text = "Finish"
        '
        'BankingLabel
        '
        Me.BankingLabel.AutoSize = True
        Me.BankingLabel.ForeColor = System.Drawing.Color.Blue
        Me.BankingLabel.Location = New System.Drawing.Point(25, 254)
        Me.BankingLabel.Name = "BankingLabel"
        Me.BankingLabel.Size = New System.Drawing.Size(100, 13)
        Me.BankingLabel.TabIndex = 5
        Me.BankingLabel.Text = "Banking Operations"
        '
        'FinancialLabel
        '
        Me.FinancialLabel.AutoSize = True
        Me.FinancialLabel.ForeColor = System.Drawing.Color.Blue
        Me.FinancialLabel.Location = New System.Drawing.Point(25, 206)
        Me.FinancialLabel.Name = "FinancialLabel"
        Me.FinancialLabel.Size = New System.Drawing.Size(103, 13)
        Me.FinancialLabel.TabIndex = 4
        Me.FinancialLabel.Text = "Financial Operations"
        '
        'RecordsLabel
        '
        Me.RecordsLabel.AutoSize = True
        Me.RecordsLabel.ForeColor = System.Drawing.Color.Blue
        Me.RecordsLabel.Location = New System.Drawing.Point(25, 159)
        Me.RecordsLabel.Name = "RecordsLabel"
        Me.RecordsLabel.Size = New System.Drawing.Size(96, 13)
        Me.RecordsLabel.TabIndex = 3
        Me.RecordsLabel.Text = "Record Operations"
        '
        'CompanyLabel
        '
        Me.CompanyLabel.AutoSize = True
        Me.CompanyLabel.ForeColor = System.Drawing.Color.Blue
        Me.CompanyLabel.Location = New System.Drawing.Point(25, 116)
        Me.CompanyLabel.Name = "CompanyLabel"
        Me.CompanyLabel.Size = New System.Drawing.Size(92, 13)
        Me.CompanyLabel.TabIndex = 2
        Me.CompanyLabel.Text = "Company Settings"
        '
        'ModulesLabel
        '
        Me.ModulesLabel.AutoSize = True
        Me.ModulesLabel.ForeColor = System.Drawing.Color.Blue
        Me.ModulesLabel.Location = New System.Drawing.Point(25, 72)
        Me.ModulesLabel.Name = "ModulesLabel"
        Me.ModulesLabel.Size = New System.Drawing.Size(102, 13)
        Me.ModulesLabel.TabIndex = 1
        Me.ModulesLabel.Text = "Application Modules"
        '
        'IntroLabel
        '
        Me.IntroLabel.AutoSize = True
        Me.IntroLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IntroLabel.ForeColor = System.Drawing.Color.Blue
        Me.IntroLabel.Location = New System.Drawing.Point(25, 33)
        Me.IntroLabel.Name = "IntroLabel"
        Me.IntroLabel.Size = New System.Drawing.Size(63, 13)
        Me.IntroLabel.TabIndex = 0
        Me.IntroLabel.Text = "Introduction"
        '
        'SplitContainer
        '
        Me.SplitContainer.Location = New System.Drawing.Point(12, 0)
        Me.SplitContainer.Name = "SplitContainer"
        '
        'SplitContainer.Panel1
        '
        Me.SplitContainer.Panel1.Controls.Add(Me.FinishLabel)
        Me.SplitContainer.Panel1.Controls.Add(Me.ModulesLabel)
        Me.SplitContainer.Panel1.Controls.Add(Me.BankingLabel)
        Me.SplitContainer.Panel1.Controls.Add(Me.IntroLabel)
        Me.SplitContainer.Panel1.Controls.Add(Me.FinancialLabel)
        Me.SplitContainer.Panel1.Controls.Add(Me.CompanyLabel)
        Me.SplitContainer.Panel1.Controls.Add(Me.RecordsLabel)
        Me.SplitContainer.Size = New System.Drawing.Size(713, 420)
        Me.SplitContainer.SplitterDistance = 185
        Me.SplitContainer.TabIndex = 7
        '
        'UserManagement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(737, 461)
        Me.Controls.Add(Me.SplitContainer)
        Me.Controls.Add(Me.SaveButton)
        Me.Controls.Add(Me.NextButton)
        Me.Controls.Add(Me.PreviousButton)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "UserManagement"
        Me.Text = "UserManagement"
        Me.SplitContainer.Panel1.ResumeLayout(False)
        Me.SplitContainer.Panel1.PerformLayout()
        Me.SplitContainer.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PreviousButton As System.Windows.Forms.Button
    Friend WithEvents NextButton As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents FinishLabel As System.Windows.Forms.Label
    Friend WithEvents BankingLabel As System.Windows.Forms.Label
    Friend WithEvents FinancialLabel As System.Windows.Forms.Label
    Friend WithEvents RecordsLabel As System.Windows.Forms.Label
    Friend WithEvents CompanyLabel As System.Windows.Forms.Label
    Friend WithEvents ModulesLabel As System.Windows.Forms.Label
    Friend WithEvents IntroLabel As System.Windows.Forms.Label
    Friend WithEvents SplitContainer As System.Windows.Forms.SplitContainer
End Class
