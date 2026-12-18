<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NextOfKinDialog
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
        Dim POBoxLabel As System.Windows.Forms.Label
        Dim PostalCodeLabel As System.Windows.Forms.Label
        Dim EmailLabel As System.Windows.Forms.Label
        Dim FaxLabel As System.Windows.Forms.Label
        Dim TelLabel As System.Windows.Forms.Label
        Dim TownLabel As System.Windows.Forms.Label
        Dim FirstNameLabel As System.Windows.Forms.Label
        Dim EmployeeIDLabel As System.Windows.Forms.Label
        Dim MiddleNameLabel As System.Windows.Forms.Label
        Dim TitleIDLabel As System.Windows.Forms.Label
        Dim SurnameLabel As System.Windows.Forms.Label
        Dim IDNoLabel As System.Windows.Forms.Label
        Dim ActiveLabel As System.Windows.Forms.Label
        Dim KinIDLabel As System.Windows.Forms.Label
        Dim LastEditedLabel As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NextOfKinDialog))
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.NextOfKinBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.NextOfKinTableAdapter = New ChurchManagement.MainDataSetTableAdapters.NextOfKinTableAdapter()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.POBoxTextBox = New System.Windows.Forms.TextBox()
        Me.EmailTextBox = New System.Windows.Forms.TextBox()
        Me.PostalCodeTextBox = New System.Windows.Forms.TextBox()
        Me.FaxTextBox = New System.Windows.Forms.TextBox()
        Me.TelTextBox = New System.Windows.Forms.TextBox()
        Me.TownTextBox = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TitleIDComboBox = New System.Windows.Forms.ComboBox()
        Me.EmployeeIDComboBox = New System.Windows.Forms.ComboBox()
        Me.FirstNameTextBox = New System.Windows.Forms.TextBox()
        Me.MiddleNameTextBox = New System.Windows.Forms.TextBox()
        Me.SurnameTextBox = New System.Windows.Forms.TextBox()
        Me.IDNoTextBox = New System.Windows.Forms.TextBox()
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox()
        Me.CloneCheckBox = New System.Windows.Forms.CheckBox()
        Me.KinIDTextBox = New System.Windows.Forms.TextBox()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.LastEditedDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        POBoxLabel = New System.Windows.Forms.Label()
        PostalCodeLabel = New System.Windows.Forms.Label()
        EmailLabel = New System.Windows.Forms.Label()
        FaxLabel = New System.Windows.Forms.Label()
        TelLabel = New System.Windows.Forms.Label()
        TownLabel = New System.Windows.Forms.Label()
        FirstNameLabel = New System.Windows.Forms.Label()
        EmployeeIDLabel = New System.Windows.Forms.Label()
        MiddleNameLabel = New System.Windows.Forms.Label()
        TitleIDLabel = New System.Windows.Forms.Label()
        SurnameLabel = New System.Windows.Forms.Label()
        IDNoLabel = New System.Windows.Forms.Label()
        ActiveLabel = New System.Windows.Forms.Label()
        KinIDLabel = New System.Windows.Forms.Label()
        LastEditedLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NextOfKinBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'POBoxLabel
        '
        POBoxLabel.AutoSize = True
        POBoxLabel.Location = New System.Drawing.Point(6, 19)
        POBoxLabel.Name = "POBoxLabel"
        POBoxLabel.Size = New System.Drawing.Size(43, 13)
        POBoxLabel.TabIndex = 16
        POBoxLabel.Text = "POBox:"
        '
        'PostalCodeLabel
        '
        PostalCodeLabel.AutoSize = True
        PostalCodeLabel.Location = New System.Drawing.Point(6, 45)
        PostalCodeLabel.Name = "PostalCodeLabel"
        PostalCodeLabel.Size = New System.Drawing.Size(67, 13)
        PostalCodeLabel.TabIndex = 18
        PostalCodeLabel.Text = "Postal Code:"
        '
        'EmailLabel
        '
        EmailLabel.AutoSize = True
        EmailLabel.Location = New System.Drawing.Point(6, 149)
        EmailLabel.Name = "EmailLabel"
        EmailLabel.Size = New System.Drawing.Size(35, 13)
        EmailLabel.TabIndex = 30
        EmailLabel.Text = "Email:"
        '
        'FaxLabel
        '
        FaxLabel.AutoSize = True
        FaxLabel.Location = New System.Drawing.Point(6, 123)
        FaxLabel.Name = "FaxLabel"
        FaxLabel.Size = New System.Drawing.Size(27, 13)
        FaxLabel.TabIndex = 28
        FaxLabel.Text = "Fax:"
        '
        'TelLabel
        '
        TelLabel.AutoSize = True
        TelLabel.Location = New System.Drawing.Point(6, 97)
        TelLabel.Name = "TelLabel"
        TelLabel.Size = New System.Drawing.Size(25, 13)
        TelLabel.TabIndex = 26
        TelLabel.Text = "Tel:"
        '
        'TownLabel
        '
        TownLabel.AutoSize = True
        TownLabel.Location = New System.Drawing.Point(6, 71)
        TownLabel.Name = "TownLabel"
        TownLabel.Size = New System.Drawing.Size(37, 13)
        TownLabel.TabIndex = 24
        TownLabel.Text = "Town:"
        '
        'FirstNameLabel
        '
        FirstNameLabel.AutoSize = True
        FirstNameLabel.Location = New System.Drawing.Point(6, 74)
        FirstNameLabel.Name = "FirstNameLabel"
        FirstNameLabel.Size = New System.Drawing.Size(60, 13)
        FirstNameLabel.TabIndex = 4
        FirstNameLabel.Text = "First Name:"
        '
        'EmployeeIDLabel
        '
        EmployeeIDLabel.AutoSize = True
        EmployeeIDLabel.Location = New System.Drawing.Point(6, 20)
        EmployeeIDLabel.Name = "EmployeeIDLabel"
        EmployeeIDLabel.Size = New System.Drawing.Size(59, 13)
        EmployeeIDLabel.TabIndex = 2
        EmployeeIDLabel.Text = "Employee :"
        '
        'MiddleNameLabel
        '
        MiddleNameLabel.AutoSize = True
        MiddleNameLabel.Location = New System.Drawing.Point(6, 100)
        MiddleNameLabel.Name = "MiddleNameLabel"
        MiddleNameLabel.Size = New System.Drawing.Size(72, 13)
        MiddleNameLabel.TabIndex = 6
        MiddleNameLabel.Text = "Middle Name:"
        '
        'TitleIDLabel
        '
        TitleIDLabel.AutoSize = True
        TitleIDLabel.Location = New System.Drawing.Point(6, 47)
        TitleIDLabel.Name = "TitleIDLabel"
        TitleIDLabel.Size = New System.Drawing.Size(33, 13)
        TitleIDLabel.TabIndex = 10
        TitleIDLabel.Text = "Title :"
        '
        'SurnameLabel
        '
        SurnameLabel.AutoSize = True
        SurnameLabel.Location = New System.Drawing.Point(181, 47)
        SurnameLabel.Name = "SurnameLabel"
        SurnameLabel.Size = New System.Drawing.Size(52, 13)
        SurnameLabel.TabIndex = 8
        SurnameLabel.Text = "Surname:"
        '
        'IDNoLabel
        '
        IDNoLabel.AutoSize = True
        IDNoLabel.Location = New System.Drawing.Point(6, 126)
        IDNoLabel.Name = "IDNoLabel"
        IDNoLabel.Size = New System.Drawing.Size(35, 13)
        IDNoLabel.TabIndex = 34
        IDNoLabel.Text = "IDNo:"
        '
        'ActiveLabel
        '
        ActiveLabel.AutoSize = True
        ActiveLabel.Location = New System.Drawing.Point(430, 20)
        ActiveLabel.Name = "ActiveLabel"
        ActiveLabel.Size = New System.Drawing.Size(40, 13)
        ActiveLabel.TabIndex = 36
        ActiveLabel.Text = "Active:"
        '
        'KinIDLabel
        '
        KinIDLabel.AutoSize = True
        KinIDLabel.Location = New System.Drawing.Point(8, 154)
        KinIDLabel.Name = "KinIDLabel"
        KinIDLabel.Size = New System.Drawing.Size(39, 13)
        KinIDLabel.TabIndex = 0
        KinIDLabel.Text = "Kin ID:"
        KinIDLabel.Visible = False
        '
        'LastEditedLabel
        '
        LastEditedLabel.AutoSize = True
        LastEditedLabel.Location = New System.Drawing.Point(8, 193)
        LastEditedLabel.Name = "LastEditedLabel"
        LastEditedLabel.Size = New System.Drawing.Size(63, 13)
        LastEditedLabel.TabIndex = 40
        LastEditedLabel.Text = "Last Edited:"
        LastEditedLabel.Visible = False
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataSet
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'NextOfKinBindingSource
        '
        Me.NextOfKinBindingSource.DataMember = "NextOfKin"
        Me.NextOfKinBindingSource.DataSource = Me.MyDataSet
        '
        'NextOfKinTableAdapter
        '
        Me.NextOfKinTableAdapter.ClearBeforeFill = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(POBoxLabel)
        Me.GroupBox2.Controls.Add(Me.POBoxTextBox)
        Me.GroupBox2.Controls.Add(Me.EmailTextBox)
        Me.GroupBox2.Controls.Add(PostalCodeLabel)
        Me.GroupBox2.Controls.Add(EmailLabel)
        Me.GroupBox2.Controls.Add(Me.PostalCodeTextBox)
        Me.GroupBox2.Controls.Add(Me.FaxTextBox)
        Me.GroupBox2.Controls.Add(FaxLabel)
        Me.GroupBox2.Controls.Add(Me.TelTextBox)
        Me.GroupBox2.Controls.Add(TelLabel)
        Me.GroupBox2.Controls.Add(Me.TownTextBox)
        Me.GroupBox2.Controls.Add(TownLabel)
        Me.GroupBox2.Location = New System.Drawing.Point(5, 167)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(419, 184)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Address"
        '
        'POBoxTextBox
        '
        Me.POBoxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "POBox", True))
        Me.POBoxTextBox.Location = New System.Drawing.Point(98, 16)
        Me.POBoxTextBox.Name = "POBoxTextBox"
        Me.POBoxTextBox.Size = New System.Drawing.Size(307, 20)
        Me.POBoxTextBox.TabIndex = 0
        '
        'EmailTextBox
        '
        Me.EmailTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "Email", True))
        Me.EmailTextBox.Location = New System.Drawing.Point(98, 146)
        Me.EmailTextBox.Name = "EmailTextBox"
        Me.EmailTextBox.Size = New System.Drawing.Size(307, 20)
        Me.EmailTextBox.TabIndex = 5
        '
        'PostalCodeTextBox
        '
        Me.PostalCodeTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "PostalCode", True))
        Me.PostalCodeTextBox.Location = New System.Drawing.Point(98, 42)
        Me.PostalCodeTextBox.Name = "PostalCodeTextBox"
        Me.PostalCodeTextBox.Size = New System.Drawing.Size(307, 20)
        Me.PostalCodeTextBox.TabIndex = 1
        '
        'FaxTextBox
        '
        Me.FaxTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "Fax", True))
        Me.FaxTextBox.Location = New System.Drawing.Point(98, 120)
        Me.FaxTextBox.Name = "FaxTextBox"
        Me.FaxTextBox.Size = New System.Drawing.Size(307, 20)
        Me.FaxTextBox.TabIndex = 4
        '
        'TelTextBox
        '
        Me.TelTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "Tel", True))
        Me.TelTextBox.Location = New System.Drawing.Point(98, 94)
        Me.TelTextBox.Name = "TelTextBox"
        Me.TelTextBox.Size = New System.Drawing.Size(307, 20)
        Me.TelTextBox.TabIndex = 3
        '
        'TownTextBox
        '
        Me.TownTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "Town", True))
        Me.TownTextBox.Location = New System.Drawing.Point(98, 68)
        Me.TownTextBox.Name = "TownTextBox"
        Me.TownTextBox.Size = New System.Drawing.Size(307, 20)
        Me.TownTextBox.TabIndex = 2
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TitleIDComboBox)
        Me.GroupBox1.Controls.Add(Me.EmployeeIDComboBox)
        Me.GroupBox1.Controls.Add(FirstNameLabel)
        Me.GroupBox1.Controls.Add(EmployeeIDLabel)
        Me.GroupBox1.Controls.Add(Me.FirstNameTextBox)
        Me.GroupBox1.Controls.Add(MiddleNameLabel)
        Me.GroupBox1.Controls.Add(TitleIDLabel)
        Me.GroupBox1.Controls.Add(Me.MiddleNameTextBox)
        Me.GroupBox1.Controls.Add(Me.SurnameTextBox)
        Me.GroupBox1.Controls.Add(SurnameLabel)
        Me.GroupBox1.Controls.Add(Me.IDNoTextBox)
        Me.GroupBox1.Controls.Add(IDNoLabel)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(419, 156)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Identity"
        '
        'TitleIDComboBox
        '
        Me.TitleIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.NextOfKinBindingSource, "TitleID", True))
        Me.TitleIDComboBox.DataSource = Me.TitleBindingSource
        Me.TitleIDComboBox.DisplayMember = "Title"
        Me.TitleIDComboBox.FormattingEnabled = True
        Me.TitleIDComboBox.Location = New System.Drawing.Point(98, 44)
        Me.TitleIDComboBox.Name = "TitleIDComboBox"
        Me.TitleIDComboBox.Size = New System.Drawing.Size(77, 21)
        Me.TitleIDComboBox.TabIndex = 1
        Me.TitleIDComboBox.ValueMember = "TitleID"
        '
        'EmployeeIDComboBox
        '
        Me.EmployeeIDComboBox.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.NextOfKinBindingSource, "EmployeeID", True))
        Me.EmployeeIDComboBox.DataSource = Me.EmployeeBindingSource
        Me.EmployeeIDComboBox.DisplayMember = "Surname"
        Me.EmployeeIDComboBox.FormattingEnabled = True
        Me.EmployeeIDComboBox.Location = New System.Drawing.Point(98, 17)
        Me.EmployeeIDComboBox.Name = "EmployeeIDComboBox"
        Me.EmployeeIDComboBox.Size = New System.Drawing.Size(307, 21)
        Me.EmployeeIDComboBox.TabIndex = 0
        Me.EmployeeIDComboBox.ValueMember = "EmployeeID"
        '
        'FirstNameTextBox
        '
        Me.FirstNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "FirstName", True))
        Me.FirstNameTextBox.Location = New System.Drawing.Point(98, 71)
        Me.FirstNameTextBox.Name = "FirstNameTextBox"
        Me.FirstNameTextBox.Size = New System.Drawing.Size(307, 20)
        Me.FirstNameTextBox.TabIndex = 3
        '
        'MiddleNameTextBox
        '
        Me.MiddleNameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "MiddleName", True))
        Me.MiddleNameTextBox.Location = New System.Drawing.Point(98, 97)
        Me.MiddleNameTextBox.Name = "MiddleNameTextBox"
        Me.MiddleNameTextBox.Size = New System.Drawing.Size(307, 20)
        Me.MiddleNameTextBox.TabIndex = 4
        '
        'SurnameTextBox
        '
        Me.SurnameTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "Surname", True))
        Me.SurnameTextBox.Location = New System.Drawing.Point(239, 44)
        Me.SurnameTextBox.Name = "SurnameTextBox"
        Me.SurnameTextBox.Size = New System.Drawing.Size(166, 20)
        Me.SurnameTextBox.TabIndex = 2
        '
        'IDNoTextBox
        '
        Me.IDNoTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "IDNo", True))
        Me.IDNoTextBox.Location = New System.Drawing.Point(98, 123)
        Me.IDNoTextBox.Name = "IDNoTextBox"
        Me.IDNoTextBox.Size = New System.Drawing.Size(307, 20)
        Me.IDNoTextBox.TabIndex = 5
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.DataBindings.Add(New System.Windows.Forms.Binding("CheckState", Me.NextOfKinBindingSource, "Active", True))
        Me.ActiveCheckBox.Location = New System.Drawing.Point(476, 15)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.ActiveCheckBox.Size = New System.Drawing.Size(19, 24)
        Me.ActiveCheckBox.TabIndex = 2
        '
        'CloneCheckBox
        '
        Me.CloneCheckBox.AutoSize = True
        Me.CloneCheckBox.Location = New System.Drawing.Point(9, 81)
        Me.CloneCheckBox.Name = "CloneCheckBox"
        Me.CloneCheckBox.Size = New System.Drawing.Size(53, 17)
        Me.CloneCheckBox.TabIndex = 37
        Me.CloneCheckBox.Text = "Clone"
        Me.CloneCheckBox.UseVisualStyleBackColor = True
        Me.CloneCheckBox.Visible = False
        '
        'KinIDTextBox
        '
        Me.KinIDTextBox.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.NextOfKinBindingSource, "KinID", True))
        Me.KinIDTextBox.Location = New System.Drawing.Point(11, 170)
        Me.KinIDTextBox.Name = "KinIDTextBox"
        Me.KinIDTextBox.Size = New System.Drawing.Size(61, 20)
        Me.KinIDTextBox.TabIndex = 1
        Me.KinIDTextBox.Visible = False
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(9, 10)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(75, 23)
        Me.SaveButton.TabIndex = 0
        Me.SaveButton.Text = "Save"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CancelBtn.Location = New System.Drawing.Point(9, 454)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'LastEditedDateTimePicker
        '
        Me.LastEditedDateTimePicker.DataBindings.Add(New System.Windows.Forms.Binding("Value", Me.NextOfKinBindingSource, "LastEdited", True))
        Me.LastEditedDateTimePicker.Location = New System.Drawing.Point(11, 209)
        Me.LastEditedDateTimePicker.Name = "LastEditedDateTimePicker"
        Me.LastEditedDateTimePicker.Size = New System.Drawing.Size(60, 20)
        Me.LastEditedDateTimePicker.TabIndex = 41
        Me.LastEditedDateTimePicker.Visible = False
        '
        'SplitContainer2
        '
        Me.SplitContainer2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(ActiveLabel)
        Me.SplitContainer2.Panel1.Controls.Add(Me.ActiveCheckBox)
        Me.SplitContainer2.Panel1.Controls.Add(Me.GroupBox2)
        Me.SplitContainer2.Panel1.Controls.Add(Me.GroupBox1)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(KinIDLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.SaveButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloneCheckBox)
        Me.SplitContainer2.Panel2.Controls.Add(LastEditedLabel)
        Me.SplitContainer2.Panel2.Controls.Add(Me.KinIDTextBox)
        Me.SplitContainer2.Panel2.Controls.Add(Me.LastEditedDateTimePicker)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CancelBtn)
        Me.SplitContainer2.Size = New System.Drawing.Size(724, 491)
        Me.SplitContainer2.SplitterDistance = 620
        Me.SplitContainer2.TabIndex = 25
        '
        'NextOfKinDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(724, 491)
        Me.Controls.Add(Me.SplitContainer2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "NextOfKinDialog"
        Me.Text = "Next Of Kin Details"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NextOfKinBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.PerformLayout()
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.Panel2.PerformLayout()
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents NextOfKinBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents NextOfKinTableAdapter As MainDataSetTableAdapters.NextOfKinTableAdapter
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents POBoxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents EmailTextBox As System.Windows.Forms.TextBox
    Friend WithEvents PostalCodeTextBox As System.Windows.Forms.TextBox
    Friend WithEvents FaxTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TelTextBox As System.Windows.Forms.TextBox
    Friend WithEvents TownTextBox As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TitleIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EmployeeIDComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents FirstNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents MiddleNameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SurnameTextBox As System.Windows.Forms.TextBox
    Friend WithEvents IDNoTextBox As System.Windows.Forms.TextBox
    Friend WithEvents ActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents CloneCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents KinIDTextBox As System.Windows.Forms.TextBox
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents LastEditedDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
End Class
