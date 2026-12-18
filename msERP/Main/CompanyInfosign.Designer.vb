<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CompanyInfosign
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
        Me.components = New System.ComponentModel.Container()
        Dim CompanyNameLabel As System.Windows.Forms.Label
        Dim LegalNameLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CompanyInfosign))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.dgvID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSerialNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvDesignation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvCoInitials = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSign = New System.Windows.Forms.DataGridViewImageColumn()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.IdentityGroupBox = New System.Windows.Forms.GroupBox()
        Me.IDTextBox = New System.Windows.Forms.TextBox()
        Me.CoInitialsTextBox = New System.Windows.Forms.TextBox()
        Me.CoInitialsLabel = New System.Windows.Forms.Label()
        Me.LogoButton = New System.Windows.Forms.Button()
        Me.CompanyLogoPictureBox = New System.Windows.Forms.PictureBox()
        Me.DesignationTextbox = New System.Windows.Forms.TextBox()
        Me.NameOfSignatoryTextbox = New System.Windows.Forms.TextBox()
        Me.ResetButton = New System.Windows.Forms.Button()
        Me.NewBtn = New System.Windows.Forms.Button()
        Me.CloseBtn = New System.Windows.Forms.Button()
        Me.OKButton = New System.Windows.Forms.Button()
        Me.OpenImageFileDialog = New System.Windows.Forms.OpenFileDialog()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        CompanyNameLabel = New System.Windows.Forms.Label()
        LegalNameLabel = New System.Windows.Forms.Label()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.IdentityGroupBox.SuspendLayout()
        CType(Me.CompanyLogoPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CompanyNameLabel
        '
        CompanyNameLabel.AutoSize = True
        CompanyNameLabel.Location = New System.Drawing.Point(6, 16)
        CompanyNameLabel.Name = "CompanyNameLabel"
        CompanyNameLabel.Size = New System.Drawing.Size(99, 13)
        CompanyNameLabel.TabIndex = 2
        CompanyNameLabel.Text = "Name Of Signatory:"
        '
        'LegalNameLabel
        '
        LegalNameLabel.AutoSize = True
        LegalNameLabel.Location = New System.Drawing.Point(6, 66)
        LegalNameLabel.Name = "LegalNameLabel"
        LegalNameLabel.Size = New System.Drawing.Size(63, 13)
        LegalNameLabel.TabIndex = 4
        LegalNameLabel.Text = "Designation"
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.DataGridView1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(720, 354)
        Me.SplitContainer1.SplitterDistance = 156
        Me.SplitContainer1.TabIndex = 0
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvID, Me.dgvSerialNo, Me.dgvName, Me.dgvDesignation, Me.dgvCoInitials, Me.dgvSign})
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.Size = New System.Drawing.Size(718, 154)
        Me.DataGridView1.TabIndex = 0
        '
        'dgvID
        '
        Me.dgvID.HeaderText = "ID"
        Me.dgvID.Name = "dgvID"
        Me.dgvID.ReadOnly = True
        Me.dgvID.Visible = False
        Me.dgvID.Width = 40
        '
        'dgvSerialNo
        '
        Me.dgvSerialNo.HeaderText = "S/No."
        Me.dgvSerialNo.Name = "dgvSerialNo"
        Me.dgvSerialNo.ReadOnly = True
        Me.dgvSerialNo.Width = 40
        '
        'dgvName
        '
        Me.dgvName.HeaderText = "NameOfSignatory"
        Me.dgvName.Name = "dgvName"
        Me.dgvName.ReadOnly = True
        Me.dgvName.Width = 350
        '
        'dgvDesignation
        '
        Me.dgvDesignation.HeaderText = "Designation"
        Me.dgvDesignation.Name = "dgvDesignation"
        Me.dgvDesignation.ReadOnly = True
        Me.dgvDesignation.Width = 150
        '
        'dgvCoInitials
        '
        Me.dgvCoInitials.HeaderText = "Initials"
        Me.dgvCoInitials.Name = "dgvCoInitials"
        Me.dgvCoInitials.ReadOnly = True
        Me.dgvCoInitials.Width = 70
        '
        'dgvSign
        '
        Me.dgvSign.HeaderText = "Signature"
        Me.dgvSign.Name = "dgvSign"
        Me.dgvSign.ReadOnly = True
        Me.dgvSign.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvSign.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.IdentityGroupBox)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.ResetButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.NewBtn)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloseBtn)
        Me.SplitContainer2.Panel2.Controls.Add(Me.OKButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(720, 194)
        Me.SplitContainer2.SplitterDistance = 141
        Me.SplitContainer2.TabIndex = 0
        '
        'IdentityGroupBox
        '
        Me.IdentityGroupBox.Controls.Add(Me.CoInitialsTextBox)
        Me.IdentityGroupBox.Controls.Add(Me.CoInitialsLabel)
        Me.IdentityGroupBox.Controls.Add(Me.LogoButton)
        Me.IdentityGroupBox.Controls.Add(Me.CompanyLogoPictureBox)
        Me.IdentityGroupBox.Controls.Add(CompanyNameLabel)
        Me.IdentityGroupBox.Controls.Add(Me.DesignationTextbox)
        Me.IdentityGroupBox.Controls.Add(Me.NameOfSignatoryTextbox)
        Me.IdentityGroupBox.Controls.Add(LegalNameLabel)
        Me.IdentityGroupBox.Controls.Add(Me.IDTextBox)
        Me.IdentityGroupBox.Dock = System.Windows.Forms.DockStyle.Fill
        Me.IdentityGroupBox.Location = New System.Drawing.Point(0, 0)
        Me.IdentityGroupBox.Name = "IdentityGroupBox"
        Me.IdentityGroupBox.Size = New System.Drawing.Size(718, 139)
        Me.IdentityGroupBox.TabIndex = 1
        Me.IdentityGroupBox.TabStop = False
        Me.IdentityGroupBox.Text = "Information"
        '
        'IDTextBox
        '
        Me.IDTextBox.Enabled = False
        Me.IDTextBox.Location = New System.Drawing.Point(508, 29)
        Me.IDTextBox.MaxLength = 5
        Me.IDTextBox.Name = "IDTextBox"
        Me.IDTextBox.ReadOnly = True
        Me.IDTextBox.Size = New System.Drawing.Size(53, 20)
        Me.IDTextBox.TabIndex = 83
        '
        'CoInitialsTextBox
        '
        Me.CoInitialsTextBox.Location = New System.Drawing.Point(379, 63)
        Me.CoInitialsTextBox.MaxLength = 5
        Me.CoInitialsTextBox.Name = "CoInitialsTextBox"
        Me.CoInitialsTextBox.Size = New System.Drawing.Size(106, 20)
        Me.CoInitialsTextBox.TabIndex = 2
        '
        'CoInitialsLabel
        '
        Me.CoInitialsLabel.AutoSize = True
        Me.CoInitialsLabel.Location = New System.Drawing.Point(288, 66)
        Me.CoInitialsLabel.Name = "CoInitialsLabel"
        Me.CoInitialsLabel.Size = New System.Drawing.Size(70, 13)
        Me.CoInitialsLabel.TabIndex = 82
        Me.CoInitialsLabel.Text = "Name Initials:"
        '
        'LogoButton
        '
        Me.LogoButton.Location = New System.Drawing.Point(491, 86)
        Me.LogoButton.Name = "LogoButton"
        Me.LogoButton.Size = New System.Drawing.Size(85, 23)
        Me.LogoButton.TabIndex = 7
        Me.LogoButton.Text = "Load Sign..."
        Me.LogoButton.UseVisualStyleBackColor = True
        '
        'CompanyLogoPictureBox
        '
        Me.CompanyLogoPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CompanyLogoPictureBox.Location = New System.Drawing.Point(491, 13)
        Me.CompanyLogoPictureBox.Name = "CompanyLogoPictureBox"
        Me.CompanyLogoPictureBox.Size = New System.Drawing.Size(85, 70)
        Me.CompanyLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.CompanyLogoPictureBox.TabIndex = 29
        Me.CompanyLogoPictureBox.TabStop = False
        '
        'DesignationTextbox
        '
        Me.DesignationTextbox.Location = New System.Drawing.Point(111, 63)
        Me.DesignationTextbox.Name = "DesignationTextbox"
        Me.DesignationTextbox.Size = New System.Drawing.Size(171, 20)
        Me.DesignationTextbox.TabIndex = 1
        '
        'NameOfSignatoryTextbox
        '
        Me.NameOfSignatoryTextbox.Location = New System.Drawing.Point(111, 13)
        Me.NameOfSignatoryTextbox.Name = "NameOfSignatoryTextbox"
        Me.NameOfSignatoryTextbox.Size = New System.Drawing.Size(374, 20)
        Me.NameOfSignatoryTextbox.TabIndex = 0
        '
        'ResetButton
        '
        Me.ResetButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ResetButton.BackColor = System.Drawing.Color.OrangeRed
        Me.ResetButton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.ResetButton.Location = New System.Drawing.Point(353, 7)
        Me.ResetButton.Name = "ResetButton"
        Me.ResetButton.Size = New System.Drawing.Size(83, 33)
        Me.ResetButton.TabIndex = 3
        Me.ResetButton.Text = "&Reset"
        Me.ResetButton.UseVisualStyleBackColor = False
        '
        'NewBtn
        '
        Me.NewBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NewBtn.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.NewBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.NewBtn.Location = New System.Drawing.Point(446, 8)
        Me.NewBtn.Name = "NewBtn"
        Me.NewBtn.Size = New System.Drawing.Size(83, 33)
        Me.NewBtn.TabIndex = 2
        Me.NewBtn.Text = "&New Sign"
        Me.NewBtn.UseVisualStyleBackColor = False
        '
        'CloseBtn
        '
        Me.CloseBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.CloseBtn.BackColor = System.Drawing.Color.DodgerBlue
        Me.CloseBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.CloseBtn.Location = New System.Drawing.Point(624, 8)
        Me.CloseBtn.Name = "CloseBtn"
        Me.CloseBtn.Size = New System.Drawing.Size(83, 33)
        Me.CloseBtn.TabIndex = 1
        Me.CloseBtn.Text = "Close"
        Me.CloseBtn.UseVisualStyleBackColor = False
        '
        'OKButton
        '
        Me.OKButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OKButton.BackColor = System.Drawing.Color.Green
        Me.OKButton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.OKButton.Location = New System.Drawing.Point(535, 8)
        Me.OKButton.Name = "OKButton"
        Me.OKButton.Size = New System.Drawing.Size(83, 33)
        Me.OKButton.TabIndex = 0
        Me.OKButton.Text = "&Save"
        Me.OKButton.UseVisualStyleBackColor = False
        '
        'OpenImageFileDialog
        '
        Me.OpenImageFileDialog.FileName = "OpenImageFileDialog"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenImageFileDialog"
        '
        'CompanyInfosign
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(720, 354)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CompanyInfosign"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "CompanyInfosign"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.ResumeLayout(False)
        Me.IdentityGroupBox.ResumeLayout(False)
        Me.IdentityGroupBox.PerformLayout()
        CType(Me.CompanyLogoPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloseBtn As System.Windows.Forms.Button
    Friend WithEvents OKButton As System.Windows.Forms.Button
    Friend WithEvents IdentityGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents CoInitialsTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CoInitialsLabel As System.Windows.Forms.Label
    Friend WithEvents LogoButton As System.Windows.Forms.Button
    Friend WithEvents CompanyLogoPictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents DesignationTextbox As System.Windows.Forms.TextBox
    Friend WithEvents NameOfSignatoryTextbox As System.Windows.Forms.TextBox
    Friend WithEvents OpenImageFileDialog As System.Windows.Forms.OpenFileDialog
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents Timer As System.Windows.Forms.Timer
    Friend WithEvents NewBtn As System.Windows.Forms.Button
    Friend WithEvents IDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents dgvID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSerialNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvDesignation As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvCoInitials As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSign As System.Windows.Forms.DataGridViewImageColumn
End Class
