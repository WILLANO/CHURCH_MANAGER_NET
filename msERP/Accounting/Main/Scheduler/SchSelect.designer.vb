<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SchSelect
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SchSelect))
        Me.InvoiceRadioButton = New System.Windows.Forms.RadioButton()
        Me.PORadioButton = New System.Windows.Forms.RadioButton()
        Me.BillRadioButton = New System.Windows.Forms.RadioButton()
        Me.ItemRadioButton = New System.Windows.Forms.RadioButton()
        Me.ChequeRadioButton = New System.Windows.Forms.RadioButton()
        Me.LabelSelect = New System.Windows.Forms.Label()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SelectButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'InvoiceRadioButton
        '
        Me.InvoiceRadioButton.AutoSize = True
        Me.InvoiceRadioButton.Checked = True
        Me.InvoiceRadioButton.Location = New System.Drawing.Point(129, 37)
        Me.InvoiceRadioButton.Name = "InvoiceRadioButton"
        Me.InvoiceRadioButton.Size = New System.Drawing.Size(60, 17)
        Me.InvoiceRadioButton.TabIndex = 0
        Me.InvoiceRadioButton.TabStop = True
        Me.InvoiceRadioButton.Text = "Invoice"
        Me.InvoiceRadioButton.UseVisualStyleBackColor = True
        '
        'PORadioButton
        '
        Me.PORadioButton.AutoSize = True
        Me.PORadioButton.Location = New System.Drawing.Point(129, 60)
        Me.PORadioButton.Name = "PORadioButton"
        Me.PORadioButton.Size = New System.Drawing.Size(99, 17)
        Me.PORadioButton.TabIndex = 1
        Me.PORadioButton.TabStop = True
        Me.PORadioButton.Text = "Purchase Order"
        Me.PORadioButton.UseVisualStyleBackColor = True
        '
        'BillRadioButton
        '
        Me.BillRadioButton.AutoSize = True
        Me.BillRadioButton.Location = New System.Drawing.Point(129, 83)
        Me.BillRadioButton.Name = "BillRadioButton"
        Me.BillRadioButton.Size = New System.Drawing.Size(38, 17)
        Me.BillRadioButton.TabIndex = 2
        Me.BillRadioButton.TabStop = True
        Me.BillRadioButton.Text = "Bill"
        Me.BillRadioButton.UseVisualStyleBackColor = True
        '
        'ItemRadioButton
        '
        Me.ItemRadioButton.AutoSize = True
        Me.ItemRadioButton.Location = New System.Drawing.Point(129, 106)
        Me.ItemRadioButton.Name = "ItemRadioButton"
        Me.ItemRadioButton.Size = New System.Drawing.Size(85, 17)
        Me.ItemRadioButton.TabIndex = 3
        Me.ItemRadioButton.TabStop = True
        Me.ItemRadioButton.Text = "Item Receipt"
        Me.ItemRadioButton.UseVisualStyleBackColor = True
        '
        'ChequeRadioButton
        '
        Me.ChequeRadioButton.AutoSize = True
        Me.ChequeRadioButton.Location = New System.Drawing.Point(129, 129)
        Me.ChequeRadioButton.Name = "ChequeRadioButton"
        Me.ChequeRadioButton.Size = New System.Drawing.Size(106, 17)
        Me.ChequeRadioButton.TabIndex = 4
        Me.ChequeRadioButton.TabStop = True
        Me.ChequeRadioButton.Text = "Cheque Payment"
        Me.ChequeRadioButton.UseVisualStyleBackColor = True
        '
        'LabelSelect
        '
        Me.LabelSelect.AutoSize = True
        Me.LabelSelect.Location = New System.Drawing.Point(10, 9)
        Me.LabelSelect.Name = "LabelSelect"
        Me.LabelSelect.Size = New System.Drawing.Size(188, 13)
        Me.LabelSelect.TabIndex = 7
        Me.LabelSelect.Text = "Select Transaction type to scheduling:"
        '
        'CancelBtn
        '
        Me.CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CancelBtn.Location = New System.Drawing.Point(209, 152)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 6
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'SelectButton
        '
        Me.SelectButton.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.SelectButton.Location = New System.Drawing.Point(128, 152)
        Me.SelectButton.Name = "SelectButton"
        Me.SelectButton.Size = New System.Drawing.Size(75, 23)
        Me.SelectButton.TabIndex = 5
        Me.SelectButton.Text = "Select"
        Me.SelectButton.UseVisualStyleBackColor = True
        '
        'SchSelect
        '
        Me.AcceptButton = Me.SelectButton
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(348, 201)
        Me.Controls.Add(Me.SelectButton)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.LabelSelect)
        Me.Controls.Add(Me.ChequeRadioButton)
        Me.Controls.Add(Me.ItemRadioButton)
        Me.Controls.Add(Me.BillRadioButton)
        Me.Controls.Add(Me.PORadioButton)
        Me.Controls.Add(Me.InvoiceRadioButton)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SchSelect"
        Me.Text = " Schedule Selection"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents InvoiceRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents PORadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents BillRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ItemRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents ChequeRadioButton As System.Windows.Forms.RadioButton
    Friend WithEvents LabelSelect As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents SelectButton As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
End Class
