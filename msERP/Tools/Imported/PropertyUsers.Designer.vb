<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PropertyUsers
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
        Me.PropertyIDComboBox = New System.Windows.Forms.ComboBox()
        Me.UserGroupCheckedListBox = New System.Windows.Forms.CheckedListBox()
        Me.PropertyLabel = New System.Windows.Forms.Label()
        Me.UserGroupLabel = New System.Windows.Forms.Label()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.CancelButton = New System.Windows.Forms.Button()
        Me.PayeesDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvPayeeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSelect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgvPayee = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.PayeesDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PropertyIDComboBox
        '
        Me.PropertyIDComboBox.FormattingEnabled = True
        Me.PropertyIDComboBox.Location = New System.Drawing.Point(96, 10)
        Me.PropertyIDComboBox.Margin = New System.Windows.Forms.Padding(2)
        Me.PropertyIDComboBox.Name = "PropertyIDComboBox"
        Me.PropertyIDComboBox.Size = New System.Drawing.Size(317, 21)
        Me.PropertyIDComboBox.TabIndex = 0
        '
        'UserGroupCheckedListBox
        '
        Me.UserGroupCheckedListBox.FormattingEnabled = True
        Me.UserGroupCheckedListBox.Location = New System.Drawing.Point(548, 46)
        Me.UserGroupCheckedListBox.Margin = New System.Windows.Forms.Padding(2)
        Me.UserGroupCheckedListBox.Name = "UserGroupCheckedListBox"
        Me.UserGroupCheckedListBox.Size = New System.Drawing.Size(53, 34)
        Me.UserGroupCheckedListBox.TabIndex = 1
        Me.UserGroupCheckedListBox.Visible = False
        '
        'PropertyLabel
        '
        Me.PropertyLabel.AutoSize = True
        Me.PropertyLabel.Location = New System.Drawing.Point(11, 34)
        Me.PropertyLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.PropertyLabel.Name = "PropertyLabel"
        Me.PropertyLabel.Size = New System.Drawing.Size(67, 13)
        Me.PropertyLabel.TabIndex = 2
        Me.PropertyLabel.Text = "Membership:"
        '
        'UserGroupLabel
        '
        Me.UserGroupLabel.AutoSize = True
        Me.UserGroupLabel.Location = New System.Drawing.Point(11, 13)
        Me.UserGroupLabel.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.UserGroupLabel.Name = "UserGroupLabel"
        Me.UserGroupLabel.Size = New System.Drawing.Size(81, 13)
        Me.UserGroupLabel.TabIndex = 3
        Me.UserGroupLabel.Text = "Select Member:"
        '
        'SaveButton
        '
        Me.SaveButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SaveButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.SaveButton.Location = New System.Drawing.Point(313, 638)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(100, 23)
        Me.SaveButton.TabIndex = 214
        Me.SaveButton.Text = "&Save"
        Me.SaveButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'CancelButton
        '
        Me.CancelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CancelButton.Location = New System.Drawing.Point(96, 638)
        Me.CancelButton.Name = "CancelButton"
        Me.CancelButton.Size = New System.Drawing.Size(100, 23)
        Me.CancelButton.TabIndex = 215
        Me.CancelButton.Text = "&Cancel"
        Me.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CancelButton.UseVisualStyleBackColor = True
        '
        'PayeesDataGridView
        '
        Me.PayeesDataGridView.AllowUserToAddRows = False
        Me.PayeesDataGridView.AllowUserToDeleteRows = False
        Me.PayeesDataGridView.BackgroundColor = System.Drawing.SystemColors.Control
        Me.PayeesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.PayeesDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvPayeeID, Me.dgvSelect, Me.dgvPayee})
        Me.PayeesDataGridView.GridColor = System.Drawing.SystemColors.Control
        Me.PayeesDataGridView.Location = New System.Drawing.Point(96, 36)
        Me.PayeesDataGridView.Name = "PayeesDataGridView"
        Me.PayeesDataGridView.RowHeadersVisible = False
        Me.PayeesDataGridView.RowHeadersWidth = 51
        Me.PayeesDataGridView.Size = New System.Drawing.Size(317, 596)
        Me.PayeesDataGridView.TabIndex = 216
        '
        'dgvPayeeID
        '
        Me.dgvPayeeID.HeaderText = "PropertyID"
        Me.dgvPayeeID.MinimumWidth = 6
        Me.dgvPayeeID.Name = "dgvPayeeID"
        Me.dgvPayeeID.ReadOnly = True
        Me.dgvPayeeID.Visible = False
        Me.dgvPayeeID.Width = 125
        '
        'dgvSelect
        '
        Me.dgvSelect.HeaderText = "√"
        Me.dgvSelect.MinimumWidth = 6
        Me.dgvSelect.Name = "dgvSelect"
        Me.dgvSelect.Width = 25
        '
        'dgvPayee
        '
        Me.dgvPayee.HeaderText = "Membership Group"
        Me.dgvPayee.MinimumWidth = 6
        Me.dgvPayee.Name = "dgvPayee"
        Me.dgvPayee.ReadOnly = True
        Me.dgvPayee.Width = 250
        '
        'PropertyUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(435, 673)
        Me.Controls.Add(Me.PayeesDataGridView)
        Me.Controls.Add(Me.SaveButton)
        Me.Controls.Add(Me.CancelButton)
        Me.Controls.Add(Me.UserGroupLabel)
        Me.Controls.Add(Me.PropertyLabel)
        Me.Controls.Add(Me.UserGroupCheckedListBox)
        Me.Controls.Add(Me.PropertyIDComboBox)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "PropertyUsers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Membership And Groups"
        CType(Me.PayeesDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PropertyIDComboBox As ComboBox
    Friend WithEvents UserGroupCheckedListBox As CheckedListBox
    Friend WithEvents PropertyLabel As Label
    Friend WithEvents UserGroupLabel As Label
    Friend WithEvents SaveButton As Button
    Friend WithEvents CancelButton As Button
    Friend WithEvents PayeesDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents dgvPayeeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSelect As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgvPayee As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
