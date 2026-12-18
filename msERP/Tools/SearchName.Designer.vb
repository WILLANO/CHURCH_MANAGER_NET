<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SearchName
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.SearchComboBox = New System.Windows.Forms.ComboBox()
        Me.SearchTextBox = New System.Windows.Forms.TextBox()
        Me.myDataGridView = New System.Windows.Forms.DataGridView()
        Me.CancelButton = New System.Windows.Forms.Button()
        Me.OKButton = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ClearButton = New System.Windows.Forms.Button()
        Me.RefreshButton = New System.Windows.Forms.Button()
        Me.TotalLabel = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dgvSNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvRefNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvOtherNames = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTown = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.myDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SearchComboBox
        '
        Me.SearchComboBox.FormattingEnabled = True
        Me.SearchComboBox.Location = New System.Drawing.Point(76, 12)
        Me.SearchComboBox.Name = "SearchComboBox"
        Me.SearchComboBox.Size = New System.Drawing.Size(196, 21)
        Me.SearchComboBox.TabIndex = 0
        '
        'SearchTextBox
        '
        Me.SearchTextBox.Enabled = False
        Me.SearchTextBox.Location = New System.Drawing.Point(358, 12)
        Me.SearchTextBox.Name = "SearchTextBox"
        Me.SearchTextBox.Size = New System.Drawing.Size(219, 20)
        Me.SearchTextBox.TabIndex = 1
        '
        'myDataGridView
        '
        Me.myDataGridView.AllowUserToAddRows = False
        Me.myDataGridView.AllowUserToDeleteRows = False
        Me.myDataGridView.AllowUserToOrderColumns = True
        Me.myDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.myDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvSNo, Me.dgvCustomerID, Me.dgvRefNo, Me.dgvFirstName, Me.dgvSurname, Me.dgvOtherNames, Me.dgvTel, Me.dgvTown})
        Me.myDataGridView.Location = New System.Drawing.Point(15, 39)
        Me.myDataGridView.Name = "myDataGridView"
        Me.myDataGridView.ReadOnly = True
        Me.myDataGridView.RowHeadersVisible = False
        Me.myDataGridView.Size = New System.Drawing.Size(717, 252)
        Me.myDataGridView.TabIndex = 2
        '
        'CancelButton
        '
        Me.CancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.CancelButton.Location = New System.Drawing.Point(485, 297)
        Me.CancelButton.Name = "CancelButton"
        Me.CancelButton.Size = New System.Drawing.Size(75, 23)
        Me.CancelButton.TabIndex = 3
        Me.CancelButton.Text = "&Cancel"
        Me.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.CancelButton.UseVisualStyleBackColor = True
        '
        'OKButton
        '
        Me.OKButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.OKButton.Location = New System.Drawing.Point(566, 297)
        Me.OKButton.Name = "OKButton"
        Me.OKButton.Size = New System.Drawing.Size(75, 23)
        Me.OKButton.TabIndex = 4
        Me.OKButton.Text = "&OK"
        Me.OKButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.OKButton.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Search by:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(278, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Search Value:"
        '
        'ClearButton
        '
        Me.ClearButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ClearButton.Location = New System.Drawing.Point(583, 9)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(58, 25)
        Me.ClearButton.TabIndex = 7
        Me.ClearButton.Text = "Clear"
        Me.ClearButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ClearButton.UseVisualStyleBackColor = True
        '
        'RefreshButton
        '
        Me.RefreshButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.RefreshButton.Location = New System.Drawing.Point(12, 297)
        Me.RefreshButton.Name = "RefreshButton"
        Me.RefreshButton.Size = New System.Drawing.Size(75, 23)
        Me.RefreshButton.TabIndex = 8
        Me.RefreshButton.Text = "&Refresh"
        Me.RefreshButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.RefreshButton.UseVisualStyleBackColor = True
        '
        'TotalLabel
        '
        Me.TotalLabel.AutoSize = True
        Me.TotalLabel.Location = New System.Drawing.Point(176, 302)
        Me.TotalLabel.Name = "TotalLabel"
        Me.TotalLabel.Size = New System.Drawing.Size(34, 13)
        Me.TotalLabel.TabIndex = 9
        Me.TotalLabel.Text = "Rows"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(93, 302)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 13)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "Total Records:"
        '
        'dgvSNo
        '
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.dgvSNo.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvSNo.HeaderText = "SNo"
        Me.dgvSNo.Name = "dgvSNo"
        Me.dgvSNo.ReadOnly = True
        Me.dgvSNo.Width = 30
        '
        'dgvCustomerID
        '
        Me.dgvCustomerID.HeaderText = "CustomerID"
        Me.dgvCustomerID.Name = "dgvCustomerID"
        Me.dgvCustomerID.ReadOnly = True
        Me.dgvCustomerID.Visible = False
        '
        'dgvRefNo
        '
        Me.dgvRefNo.HeaderText = "Ref No"
        Me.dgvRefNo.Name = "dgvRefNo"
        Me.dgvRefNo.ReadOnly = True
        Me.dgvRefNo.Width = 70
        '
        'dgvFirstName
        '
        Me.dgvFirstName.HeaderText = "First Name"
        Me.dgvFirstName.Name = "dgvFirstName"
        Me.dgvFirstName.ReadOnly = True
        '
        'dgvSurname
        '
        Me.dgvSurname.HeaderText = "Surname"
        Me.dgvSurname.Name = "dgvSurname"
        Me.dgvSurname.ReadOnly = True
        '
        'dgvOtherNames
        '
        Me.dgvOtherNames.HeaderText = "Other Names"
        Me.dgvOtherNames.Name = "dgvOtherNames"
        Me.dgvOtherNames.ReadOnly = True
        '
        'dgvTel
        '
        Me.dgvTel.HeaderText = "Telephone"
        Me.dgvTel.Name = "dgvTel"
        Me.dgvTel.ReadOnly = True
        '
        'dgvTown
        '
        Me.dgvTown.HeaderText = "Member Details"
        Me.dgvTown.Name = "dgvTown"
        Me.dgvTown.ReadOnly = True
        Me.dgvTown.Width = 200
        '
        'SearchName
        '
        Me.AcceptButton = Me.OKButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(734, 331)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TotalLabel)
        Me.Controls.Add(Me.RefreshButton)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.OKButton)
        Me.Controls.Add(Me.CancelButton)
        Me.Controls.Add(Me.myDataGridView)
        Me.Controls.Add(Me.SearchTextBox)
        Me.Controls.Add(Me.SearchComboBox)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(750, 370)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(750, 370)
        Me.Name = "SearchName"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Search Name"
        CType(Me.myDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SearchComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents SearchTextBox As System.Windows.Forms.TextBox
    Friend WithEvents myDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents CancelButton As System.Windows.Forms.Button
    Friend WithEvents OKButton As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ClearButton As System.Windows.Forms.Button
    Friend WithEvents RefreshButton As System.Windows.Forms.Button
    Friend WithEvents TotalLabel As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents dgvSNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvRefNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvOtherNames As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTown As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
