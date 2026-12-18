<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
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
        Dim UsernameLabel As System.Windows.Forms.Label
        Dim PasswordLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Me.UsernameTextBox = New System.Windows.Forms.TextBox()
        Me.LoginButton = New System.Windows.Forms.Button()
        Me.CanceButton = New System.Windows.Forms.Button()
        Me.AttemptsLabel = New System.Windows.Forms.Label()
        Me.UserBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LoginDataSet = New MainDataSet()
        Me.UserTableAdapter = New MainDataSetTableAdapters.UsersTableAdapter()
        Me.UsernameCheckBox = New System.Windows.Forms.CheckBox()
        Me.PasswordCheckBox = New System.Windows.Forms.CheckBox()
        Me.PasswordTextBox = New System.Windows.Forms.TextBox()
        UsernameLabel = New System.Windows.Forms.Label()
        PasswordLabel = New System.Windows.Forms.Label()
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LoginDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UsernameLabel
        '
        UsernameLabel.AutoSize = True
        UsernameLabel.Location = New System.Drawing.Point(48, 30)
        UsernameLabel.Name = "UsernameLabel"
        UsernameLabel.Size = New System.Drawing.Size(58, 13)
        UsernameLabel.TabIndex = 1
        UsernameLabel.Text = "Username:"
        '
        'PasswordLabel
        '
        PasswordLabel.AutoSize = True
        PasswordLabel.Location = New System.Drawing.Point(48, 61)
        PasswordLabel.Name = "PasswordLabel"
        PasswordLabel.Size = New System.Drawing.Size(56, 13)
        PasswordLabel.TabIndex = 3
        PasswordLabel.Text = "Password:"
        '
        'UsernameTextBox
        '
        Me.UsernameTextBox.Location = New System.Drawing.Point(112, 27)
        Me.UsernameTextBox.Name = "UsernameTextBox"
        Me.UsernameTextBox.Size = New System.Drawing.Size(156, 20)
        Me.UsernameTextBox.TabIndex = 2
        Me.UsernameTextBox.Text = "MamboSoftware.com/"
        '
        'LoginButton
        '
        Me.LoginButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.LoginButton.Enabled = False
        Me.LoginButton.Location = New System.Drawing.Point(112, 84)
        Me.LoginButton.Name = "LoginButton"
        Me.LoginButton.Size = New System.Drawing.Size(75, 23)
        Me.LoginButton.TabIndex = 5
        Me.LoginButton.Text = "Login"
        Me.LoginButton.UseVisualStyleBackColor = True
        '
        'CanceButton
        '
        Me.CanceButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CanceButton.Location = New System.Drawing.Point(193, 84)
        Me.CanceButton.Name = "CanceButton"
        Me.CanceButton.Size = New System.Drawing.Size(75, 23)
        Me.CanceButton.TabIndex = 6
        Me.CanceButton.Text = "Cancel"
        Me.CanceButton.UseVisualStyleBackColor = True
        '
        'AttemptsLabel
        '
        Me.AttemptsLabel.AutoSize = True
        Me.AttemptsLabel.Location = New System.Drawing.Point(109, 120)
        Me.AttemptsLabel.Name = "AttemptsLabel"
        Me.AttemptsLabel.Size = New System.Drawing.Size(68, 13)
        Me.AttemptsLabel.TabIndex = 7
        Me.AttemptsLabel.Text = "Attempts left:"
        '
        'UserBindingSource
        '
        Me.UserBindingSource.DataMember = "Users"
        Me.UserBindingSource.DataSource = Me.LoginDataSet
        '
        'LoginDataSet
        '
        Me.LoginDataSet.DataSetName = "UserDataSet"
        Me.LoginDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'UserTableAdapter
        '
        Me.UserTableAdapter.ClearBeforeFill = True
        '
        'UsernameCheckBox
        '
        Me.UsernameCheckBox.AutoSize = True
        Me.UsernameCheckBox.Location = New System.Drawing.Point(274, 29)
        Me.UsernameCheckBox.Name = "UsernameCheckBox"
        Me.UsernameCheckBox.Size = New System.Drawing.Size(102, 17)
        Me.UsernameCheckBox.TabIndex = 8
        Me.UsernameCheckBox.TabStop = False
        Me.UsernameCheckBox.Text = "Save Username"
        Me.UsernameCheckBox.UseVisualStyleBackColor = True
        '
        'PasswordCheckBox
        '
        Me.PasswordCheckBox.AutoSize = True
        Me.PasswordCheckBox.Enabled = False
        Me.PasswordCheckBox.Location = New System.Drawing.Point(274, 61)
        Me.PasswordCheckBox.Name = "PasswordCheckBox"
        Me.PasswordCheckBox.Size = New System.Drawing.Size(100, 17)
        Me.PasswordCheckBox.TabIndex = 9
        Me.PasswordCheckBox.TabStop = False
        Me.PasswordCheckBox.Text = "Save Password"
        Me.PasswordCheckBox.UseVisualStyleBackColor = True
        '
        'PasswordTextBox
        '
        Me.PasswordTextBox.Location = New System.Drawing.Point(112, 58)
        Me.PasswordTextBox.Name = "PasswordTextBox"
        Me.PasswordTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextBox.Size = New System.Drawing.Size(156, 20)
        Me.PasswordTextBox.TabIndex = 4
        Me.PasswordTextBox.Text = "property"
        '
        'Login
        '
        Me.AcceptButton = Me.LoginButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.CanceButton
        Me.ClientSize = New System.Drawing.Size(413, 162)
        Me.Controls.Add(Me.PasswordCheckBox)
        Me.Controls.Add(Me.UsernameCheckBox)
        Me.Controls.Add(Me.AttemptsLabel)
        Me.Controls.Add(Me.CanceButton)
        Me.Controls.Add(Me.LoginButton)
        Me.Controls.Add(PasswordLabel)
        Me.Controls.Add(Me.PasswordTextBox)
        Me.Controls.Add(UsernameLabel)
        Me.Controls.Add(Me.UsernameTextBox)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Login"
        Me.ShowInTaskbar = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Mambo Software Payroll Login"
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LoginDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    '
    Friend WithEvents LoginDataSet As MainDataSet
    Friend WithEvents UserBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UserTableAdapter As MainDataSetTableAdapters.UsersTableAdapter
    Friend WithEvents UsernameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents LoginButton As System.Windows.Forms.Button
    Friend WithEvents CanceButton As System.Windows.Forms.Button
    Friend WithEvents AttemptsLabel As System.Windows.Forms.Label
    Friend WithEvents UsernameCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PasswordCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents PasswordTextBox As System.Windows.Forms.TextBox
    '
End Class
