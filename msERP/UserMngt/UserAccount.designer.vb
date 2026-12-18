<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserAccount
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UserAccount))
        Me.TaskPanel = New System.Windows.Forms.Panel()
        Me.UserNameLinkLabel = New System.Windows.Forms.LinkLabel()
        Me.PasswordLinkLabel = New System.Windows.Forms.LinkLabel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PasswordPanel = New System.Windows.Forms.Panel()
        Me.PassCancelButton = New System.Windows.Forms.Button()
        Me.PasswordButton = New System.Windows.Forms.Button()
        Me.ConfirmNewPasswordTextBox = New System.Windows.Forms.TextBox()
        Me.NewPasswordTextBox = New System.Windows.Forms.TextBox()
        Me.CurrentPasswordTextBox = New System.Windows.Forms.TextBox()
        Me.ConfirmNewPassLabel = New System.Windows.Forms.Label()
        Me.NewPassLabel = New System.Windows.Forms.Label()
        Me.CurrPassLabel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.UserNamePanel = New System.Windows.Forms.Panel()
        Me.UserCancelButton = New System.Windows.Forms.Button()
        Me.UsernameButton = New System.Windows.Forms.Button()
        Me.NewUsernameTextBox = New System.Windows.Forms.TextBox()
        Me.CurrentUsernameTextBox = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.UsersBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UsersTableAdapter = New ChurchManagement.MainDataSetTableAdapters.UsersTableAdapter()
        Me.TaskPanel.SuspendLayout()
        Me.PasswordPanel.SuspendLayout()
        Me.UserNamePanel.SuspendLayout()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TaskPanel
        '
        Me.TaskPanel.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TaskPanel.Controls.Add(Me.UserNameLinkLabel)
        Me.TaskPanel.Controls.Add(Me.PasswordLinkLabel)
        Me.TaskPanel.Controls.Add(Me.Label1)
        Me.TaskPanel.Location = New System.Drawing.Point(3, 311)
        Me.TaskPanel.Name = "TaskPanel"
        Me.TaskPanel.Size = New System.Drawing.Size(149, 23)
        Me.TaskPanel.TabIndex = 0
        '
        'UserNameLinkLabel
        '
        Me.UserNameLinkLabel.AutoSize = True
        Me.UserNameLinkLabel.Location = New System.Drawing.Point(53, 95)
        Me.UserNameLinkLabel.Name = "UserNameLinkLabel"
        Me.UserNameLinkLabel.Size = New System.Drawing.Size(109, 13)
        Me.UserNameLinkLabel.TabIndex = 2
        Me.UserNameLinkLabel.TabStop = True
        Me.UserNameLinkLabel.Text = "Change my username"
        '
        'PasswordLinkLabel
        '
        Me.PasswordLinkLabel.AutoSize = True
        Me.PasswordLinkLabel.Location = New System.Drawing.Point(53, 63)
        Me.PasswordLinkLabel.Name = "PasswordLinkLabel"
        Me.PasswordLinkLabel.Size = New System.Drawing.Size(108, 13)
        Me.PasswordLinkLabel.TabIndex = 1
        Me.PasswordLinkLabel.TabStop = True
        Me.PasswordLinkLabel.Text = "Change my password"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Label1.Location = New System.Drawing.Point(9, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(223, 37)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Pick a task ..."
        '
        'PasswordPanel
        '
        Me.PasswordPanel.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PasswordPanel.Controls.Add(Me.PassCancelButton)
        Me.PasswordPanel.Controls.Add(Me.PasswordButton)
        Me.PasswordPanel.Controls.Add(Me.ConfirmNewPasswordTextBox)
        Me.PasswordPanel.Controls.Add(Me.NewPasswordTextBox)
        Me.PasswordPanel.Controls.Add(Me.CurrentPasswordTextBox)
        Me.PasswordPanel.Controls.Add(Me.ConfirmNewPassLabel)
        Me.PasswordPanel.Controls.Add(Me.NewPassLabel)
        Me.PasswordPanel.Controls.Add(Me.CurrPassLabel)
        Me.PasswordPanel.Controls.Add(Me.Label2)
        Me.PasswordPanel.Location = New System.Drawing.Point(3, 8)
        Me.PasswordPanel.Name = "PasswordPanel"
        Me.PasswordPanel.Size = New System.Drawing.Size(445, 138)
        Me.PasswordPanel.TabIndex = 1
        Me.PasswordPanel.Visible = False
        '
        'PassCancelButton
        '
        Me.PassCancelButton.Location = New System.Drawing.Point(345, 237)
        Me.PassCancelButton.Name = "PassCancelButton"
        Me.PassCancelButton.Size = New System.Drawing.Size(57, 23)
        Me.PassCancelButton.TabIndex = 9
        Me.PassCancelButton.Text = "Cancel"
        Me.PassCancelButton.UseVisualStyleBackColor = True
        '
        'PasswordButton
        '
        Me.PasswordButton.Location = New System.Drawing.Point(238, 237)
        Me.PasswordButton.Name = "PasswordButton"
        Me.PasswordButton.Size = New System.Drawing.Size(101, 23)
        Me.PasswordButton.TabIndex = 8
        Me.PasswordButton.Text = "Change password"
        Me.PasswordButton.UseVisualStyleBackColor = True
        '
        'ConfirmNewPasswordTextBox
        '
        Me.ConfirmNewPasswordTextBox.Location = New System.Drawing.Point(38, 198)
        Me.ConfirmNewPasswordTextBox.MaxLength = 50
        Me.ConfirmNewPasswordTextBox.Name = "ConfirmNewPasswordTextBox"
        Me.ConfirmNewPasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.ConfirmNewPasswordTextBox.Size = New System.Drawing.Size(364, 20)
        Me.ConfirmNewPasswordTextBox.TabIndex = 7
        '
        'NewPasswordTextBox
        '
        Me.NewPasswordTextBox.Location = New System.Drawing.Point(38, 145)
        Me.NewPasswordTextBox.MaxLength = 50
        Me.NewPasswordTextBox.Name = "NewPasswordTextBox"
        Me.NewPasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.NewPasswordTextBox.Size = New System.Drawing.Size(364, 20)
        Me.NewPasswordTextBox.TabIndex = 6
        '
        'CurrentPasswordTextBox
        '
        Me.CurrentPasswordTextBox.Location = New System.Drawing.Point(38, 88)
        Me.CurrentPasswordTextBox.MaxLength = 50
        Me.CurrentPasswordTextBox.Name = "CurrentPasswordTextBox"
        Me.CurrentPasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.CurrentPasswordTextBox.Size = New System.Drawing.Size(364, 20)
        Me.CurrentPasswordTextBox.TabIndex = 5
        '
        'ConfirmNewPassLabel
        '
        Me.ConfirmNewPassLabel.AutoSize = True
        Me.ConfirmNewPassLabel.Location = New System.Drawing.Point(35, 182)
        Me.ConfirmNewPassLabel.Name = "ConfirmNewPassLabel"
        Me.ConfirmNewPassLabel.Size = New System.Drawing.Size(201, 13)
        Me.ConfirmNewPassLabel.TabIndex = 4
        Me.ConfirmNewPassLabel.Text = "Type the new password again to confirm:"
        '
        'NewPassLabel
        '
        Me.NewPassLabel.AutoSize = True
        Me.NewPassLabel.Location = New System.Drawing.Point(35, 129)
        Me.NewPassLabel.Name = "NewPassLabel"
        Me.NewPassLabel.Size = New System.Drawing.Size(114, 13)
        Me.NewPassLabel.TabIndex = 3
        Me.NewPassLabel.Text = "Type a new password:"
        '
        'CurrPassLabel
        '
        Me.CurrPassLabel.AutoSize = True
        Me.CurrPassLabel.Location = New System.Drawing.Point(35, 72)
        Me.CurrPassLabel.Name = "CurrPassLabel"
        Me.CurrPassLabel.Size = New System.Drawing.Size(141, 13)
        Me.CurrPassLabel.TabIndex = 2
        Me.CurrPassLabel.Text = "Type your current password:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Label2.Location = New System.Drawing.Point(9, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(367, 37)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Change your password"
        '
        'UserNamePanel
        '
        Me.UserNamePanel.BackColor = System.Drawing.Color.WhiteSmoke
        Me.UserNamePanel.Controls.Add(Me.UserCancelButton)
        Me.UserNamePanel.Controls.Add(Me.UsernameButton)
        Me.UserNamePanel.Controls.Add(Me.NewUsernameTextBox)
        Me.UserNamePanel.Controls.Add(Me.CurrentUsernameTextBox)
        Me.UserNamePanel.Controls.Add(Me.Label8)
        Me.UserNamePanel.Controls.Add(Me.Label9)
        Me.UserNamePanel.Controls.Add(Me.Label3)
        Me.UserNamePanel.Location = New System.Drawing.Point(59, 169)
        Me.UserNamePanel.Name = "UserNamePanel"
        Me.UserNamePanel.Size = New System.Drawing.Size(389, 99)
        Me.UserNamePanel.TabIndex = 2
        '
        'UserCancelButton
        '
        Me.UserCancelButton.Location = New System.Drawing.Point(345, 211)
        Me.UserCancelButton.Name = "UserCancelButton"
        Me.UserCancelButton.Size = New System.Drawing.Size(57, 23)
        Me.UserCancelButton.TabIndex = 17
        Me.UserCancelButton.Text = "Cancel"
        Me.UserCancelButton.UseVisualStyleBackColor = True
        '
        'UsernameButton
        '
        Me.UsernameButton.Location = New System.Drawing.Point(230, 211)
        Me.UsernameButton.Name = "UsernameButton"
        Me.UsernameButton.Size = New System.Drawing.Size(109, 23)
        Me.UsernameButton.TabIndex = 16
        Me.UsernameButton.Text = "Change user name"
        Me.UsernameButton.UseVisualStyleBackColor = True
        '
        'NewUsernameTextBox
        '
        Me.NewUsernameTextBox.Location = New System.Drawing.Point(38, 138)
        Me.NewUsernameTextBox.MaxLength = 50
        Me.NewUsernameTextBox.Name = "NewUsernameTextBox"
        Me.NewUsernameTextBox.Size = New System.Drawing.Size(364, 20)
        Me.NewUsernameTextBox.TabIndex = 14
        '
        'CurrentUsernameTextBox
        '
        Me.CurrentUsernameTextBox.Location = New System.Drawing.Point(38, 81)
        Me.CurrentUsernameTextBox.MaxLength = 50
        Me.CurrentUsernameTextBox.Name = "CurrentUsernameTextBox"
        Me.CurrentUsernameTextBox.Size = New System.Drawing.Size(364, 20)
        Me.CurrentUsernameTextBox.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(35, 122)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(118, 13)
        Me.Label8.TabIndex = 11
        Me.Label8.Text = "Type a new user name:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(35, 65)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(145, 13)
        Me.Label9.TabIndex = 10
        Me.Label9.Text = "Type your current user name:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Label3.Location = New System.Drawing.Point(9, 14)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(381, 37)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Change your user name"
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'UsersBindingSource
        '
        Me.UsersBindingSource.DataMember = "Users"
        Me.UsersBindingSource.DataSource = Me.MyDataSet
        '
        'UsersTableAdapter
        '
        Me.UsersTableAdapter.ClearBeforeFill = True
        '
        'UserAccount
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(452, 336)
        Me.Controls.Add(Me.UserNamePanel)
        Me.Controls.Add(Me.PasswordPanel)
        Me.Controls.Add(Me.TaskPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(468, 374)
        Me.MinimumSize = New System.Drawing.Size(468, 374)
        Me.Name = "UserAccount"
        Me.Text = " User Account"
        Me.TaskPanel.ResumeLayout(False)
        Me.TaskPanel.PerformLayout()
        Me.PasswordPanel.ResumeLayout(False)
        Me.PasswordPanel.PerformLayout()
        Me.UserNamePanel.ResumeLayout(False)
        Me.UserNamePanel.PerformLayout()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsersBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TaskPanel As System.Windows.Forms.Panel
    Friend WithEvents UserNameLinkLabel As System.Windows.Forms.LinkLabel
    Friend WithEvents PasswordLinkLabel As System.Windows.Forms.LinkLabel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PasswordPanel As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents UserNamePanel As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents ConfirmNewPasswordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents NewPasswordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CurrentPasswordTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ConfirmNewPassLabel As System.Windows.Forms.Label
    Friend WithEvents NewPassLabel As System.Windows.Forms.Label
    Friend WithEvents CurrPassLabel As System.Windows.Forms.Label
    Friend WithEvents PassCancelButton As System.Windows.Forms.Button
    Friend WithEvents PasswordButton As System.Windows.Forms.Button
    Friend WithEvents UserCancelButton As System.Windows.Forms.Button
    Friend WithEvents UsernameButton As System.Windows.Forms.Button
    Friend WithEvents NewUsernameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents CurrentUsernameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents UsersBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UsersTableAdapter As MainDataSetTableAdapters.UsersTableAdapter
End Class
