<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ApplicationSetup
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ApplicationSetup))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.OKButton = New System.Windows.Forms.Button()
        Me.CRMCheckBox = New System.Windows.Forms.CheckBox()
        Me.HRCheckBox = New System.Windows.Forms.CheckBox()
        Me.InventoryCheckBox = New System.Windows.Forms.CheckBox()
        Me.PayrollCheckBox = New System.Windows.Forms.CheckBox()
        Me.AccountsCheckBox = New System.Windows.Forms.CheckBox()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.PictureBox1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.OKButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.CRMCheckBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.HRCheckBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.InventoryCheckBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.PayrollCheckBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.AccountsCheckBox)
        Me.SplitContainer1.Size = New System.Drawing.Size(224, 187)
        Me.SplitContainer1.SplitterDistance = 41
        Me.SplitContainer1.TabIndex = 0
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PictureBox1.ErrorImage = Nothing
        Me.PictureBox1.Image = Global.ChurchManagement.My.Resources.Resources.Mambo_Software_Logo_Transparent
        Me.PictureBox1.InitialImage = Nothing
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(224, 41)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'OKButton
        '
        Me.OKButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OKButton.Location = New System.Drawing.Point(163, 109)
        Me.OKButton.Name = "OKButton"
        Me.OKButton.Size = New System.Drawing.Size(58, 23)
        Me.OKButton.TabIndex = 5
        Me.OKButton.Text = "&OK"
        Me.OKButton.UseVisualStyleBackColor = True
        '
        'CRMCheckBox
        '
        Me.CRMCheckBox.AutoSize = True
        Me.CRMCheckBox.Location = New System.Drawing.Point(12, 109)
        Me.CRMCheckBox.Name = "CRMCheckBox"
        Me.CRMCheckBox.Size = New System.Drawing.Size(50, 17)
        Me.CRMCheckBox.TabIndex = 4
        Me.CRMCheckBox.Text = "CRM"
        Me.CRMCheckBox.UseVisualStyleBackColor = True
        '
        'HRCheckBox
        '
        Me.HRCheckBox.AutoSize = True
        Me.HRCheckBox.Location = New System.Drawing.Point(12, 86)
        Me.HRCheckBox.Name = "HRCheckBox"
        Me.HRCheckBox.Size = New System.Drawing.Size(42, 17)
        Me.HRCheckBox.TabIndex = 3
        Me.HRCheckBox.Text = "HR"
        Me.HRCheckBox.UseVisualStyleBackColor = True
        '
        'InventoryCheckBox
        '
        Me.InventoryCheckBox.AutoSize = True
        Me.InventoryCheckBox.Location = New System.Drawing.Point(12, 63)
        Me.InventoryCheckBox.Name = "InventoryCheckBox"
        Me.InventoryCheckBox.Size = New System.Drawing.Size(70, 17)
        Me.InventoryCheckBox.TabIndex = 2
        Me.InventoryCheckBox.Text = "Inventory"
        Me.InventoryCheckBox.UseVisualStyleBackColor = True
        '
        'PayrollCheckBox
        '
        Me.PayrollCheckBox.AutoSize = True
        Me.PayrollCheckBox.Location = New System.Drawing.Point(12, 40)
        Me.PayrollCheckBox.Name = "PayrollCheckBox"
        Me.PayrollCheckBox.Size = New System.Drawing.Size(57, 17)
        Me.PayrollCheckBox.TabIndex = 1
        Me.PayrollCheckBox.Text = "Payroll"
        Me.PayrollCheckBox.UseVisualStyleBackColor = True
        '
        'AccountsCheckBox
        '
        Me.AccountsCheckBox.AutoSize = True
        Me.AccountsCheckBox.Location = New System.Drawing.Point(12, 17)
        Me.AccountsCheckBox.Name = "AccountsCheckBox"
        Me.AccountsCheckBox.Size = New System.Drawing.Size(71, 17)
        Me.AccountsCheckBox.TabIndex = 0
        Me.AccountsCheckBox.Text = "Accounts"
        Me.AccountsCheckBox.UseVisualStyleBackColor = True
        '
        'ApplicationSetup
        '
        Me.AcceptButton = Me.OKButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(224, 187)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(240, 225)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(240, 225)
        Me.Name = "ApplicationSetup"
        Me.Text = "Application Setup"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents CRMCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents HRCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents InventoryCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PayrollCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents AccountsCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents OKButton As System.Windows.Forms.Button
End Class
