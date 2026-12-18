<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ErrorForm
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
        Me.dgvSupplied = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSize = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ErrorTextBox = New System.Windows.Forms.TextBox()
        Me.QueryLabel = New System.Windows.Forms.Label()
        Me.dgvDataType = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel = New System.Windows.Forms.Panel()
        Me.errDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgvSNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvField = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NoButton = New System.Windows.Forms.Button()
        Me.YesButton = New System.Windows.Forms.Button()
        Me.DetailsButton = New System.Windows.Forms.Button()
        Me.Panel.SuspendLayout()
        CType(Me.errDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvSupplied
        '
        Me.dgvSupplied.HeaderText = "Supplied"
        Me.dgvSupplied.Name = "dgvSupplied"
        Me.dgvSupplied.ReadOnly = True
        Me.dgvSupplied.Width = 90
        '
        'dgvSize
        '
        Me.dgvSize.HeaderText = "Size"
        Me.dgvSize.Name = "dgvSize"
        Me.dgvSize.ReadOnly = True
        Me.dgvSize.Width = 90
        '
        'ErrorTextBox
        '
        Me.ErrorTextBox.BackColor = System.Drawing.SystemColors.Control
        Me.ErrorTextBox.Location = New System.Drawing.Point(12, 12)
        Me.ErrorTextBox.Multiline = True
        Me.ErrorTextBox.Name = "ErrorTextBox"
        Me.ErrorTextBox.Size = New System.Drawing.Size(581, 58)
        Me.ErrorTextBox.TabIndex = 13
        Me.ErrorTextBox.Text = "Error Message"
        Me.ErrorTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'QueryLabel
        '
        Me.QueryLabel.AutoSize = True
        Me.QueryLabel.Location = New System.Drawing.Point(109, 73)
        Me.QueryLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.QueryLabel.Name = "QueryLabel"
        Me.QueryLabel.Size = New System.Drawing.Size(368, 17)
        Me.QueryLabel.TabIndex = 11
        Me.QueryLabel.Text = "Would you like to send this error log to Mambo Software?"
        '
        'dgvDataType
        '
        Me.dgvDataType.HeaderText = "Data Type"
        Me.dgvDataType.Name = "dgvDataType"
        Me.dgvDataType.ReadOnly = True
        Me.dgvDataType.Width = 90
        '
        'Panel
        '
        Me.Panel.Controls.Add(Me.errDataGridView)
        Me.Panel.Location = New System.Drawing.Point(16, 170)
        Me.Panel.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel.Name = "Panel"
        Me.Panel.Size = New System.Drawing.Size(577, 255)
        Me.Panel.TabIndex = 10
        '
        'errDataGridView
        '
        Me.errDataGridView.AllowUserToAddRows = False
        Me.errDataGridView.AllowUserToDeleteRows = False
        Me.errDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.errDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvSNo, Me.dgvField, Me.dgvDataType, Me.dgvSize, Me.dgvSupplied})
        Me.errDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.errDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.errDataGridView.Margin = New System.Windows.Forms.Padding(4)
        Me.errDataGridView.Name = "errDataGridView"
        Me.errDataGridView.ReadOnly = True
        Me.errDataGridView.RowHeadersVisible = False
        Me.errDataGridView.Size = New System.Drawing.Size(577, 255)
        Me.errDataGridView.TabIndex = 2
        '
        'dgvSNo
        '
        Me.dgvSNo.HeaderText = "SNo"
        Me.dgvSNo.Name = "dgvSNo"
        Me.dgvSNo.ReadOnly = True
        Me.dgvSNo.Width = 30
        '
        'dgvField
        '
        Me.dgvField.HeaderText = "Field"
        Me.dgvField.Name = "dgvField"
        Me.dgvField.ReadOnly = True
        '
        'NoButton
        '
        Me.NoButton.DialogResult = System.Windows.Forms.DialogResult.No
        Me.NoButton.Location = New System.Drawing.Point(493, 117)
        Me.NoButton.Margin = New System.Windows.Forms.Padding(4)
        Me.NoButton.Name = "NoButton"
        Me.NoButton.Size = New System.Drawing.Size(100, 28)
        Me.NoButton.TabIndex = 9
        Me.NoButton.Text = "No"
        Me.NoButton.UseVisualStyleBackColor = True
        '
        'YesButton
        '
        Me.YesButton.DialogResult = System.Windows.Forms.DialogResult.Yes
        Me.YesButton.Location = New System.Drawing.Point(385, 117)
        Me.YesButton.Margin = New System.Windows.Forms.Padding(4)
        Me.YesButton.Name = "YesButton"
        Me.YesButton.Size = New System.Drawing.Size(100, 28)
        Me.YesButton.TabIndex = 8
        Me.YesButton.Text = "Yes"
        Me.YesButton.UseVisualStyleBackColor = True
        '
        'DetailsButton
        '
        Me.DetailsButton.Location = New System.Drawing.Point(12, 117)
        Me.DetailsButton.Margin = New System.Windows.Forms.Padding(4)
        Me.DetailsButton.Name = "DetailsButton"
        Me.DetailsButton.Size = New System.Drawing.Size(100, 28)
        Me.DetailsButton.TabIndex = 12
        Me.DetailsButton.Text = "+ Details"
        Me.DetailsButton.UseVisualStyleBackColor = True
        Me.DetailsButton.Visible = False
        '
        'ErrorForm
        '
        Me.AcceptButton = Me.YesButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.NoButton
        Me.ClientSize = New System.Drawing.Size(610, 439)
        Me.Controls.Add(Me.ErrorTextBox)
        Me.Controls.Add(Me.QueryLabel)
        Me.Controls.Add(Me.Panel)
        Me.Controls.Add(Me.NoButton)
        Me.Controls.Add(Me.YesButton)
        Me.Controls.Add(Me.DetailsButton)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ErrorForm"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
Me.Tag = "0|0"
        Me.Text = "Error Log"
        Me.TopMost = True
        Me.Panel.ResumeLayout(False)
        CType(Me.errDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvSupplied As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSize As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ErrorTextBox As System.Windows.Forms.TextBox
    Friend WithEvents QueryLabel As System.Windows.Forms.Label
    Friend WithEvents dgvDataType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Panel As System.Windows.Forms.Panel
    Friend WithEvents errDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents dgvSNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvField As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents NoButton As System.Windows.Forms.Button
    Friend WithEvents YesButton As System.Windows.Forms.Button
    Friend WithEvents DetailsButton As System.Windows.Forms.Button
End Class
