<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTender
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTender))
        Me.txtMPESA = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblChange = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblAmtTendered = New System.Windows.Forms.Label()
        Me.lblTender = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCreditCard = New System.Windows.Forms.TextBox()
        Me.txtDebitCard = New System.Windows.Forms.TextBox()
        Me.txtCash = New System.Windows.Forms.TextBox()
        Me.btnOkay = New System.Windows.Forms.Button()
        Me.btnContactSearch = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtMPESA
        '
        Me.txtMPESA.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMPESA.Location = New System.Drawing.Point(104, 62)
        Me.txtMPESA.Name = "txtMPESA"
        Me.txtMPESA.Size = New System.Drawing.Size(303, 35)
        Me.txtMPESA.TabIndex = 1
        Me.txtMPESA.Text = "0"
        Me.txtMPESA.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.lblChange)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.lblAmtTendered)
        Me.Panel1.Controls.Add(Me.lblTender)
        Me.Panel1.Controls.Add(Me.lblTotal)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.txtCreditCard)
        Me.Panel1.Controls.Add(Me.txtDebitCard)
        Me.Panel1.Controls.Add(Me.txtCash)
        Me.Panel1.Controls.Add(Me.txtMPESA)
        Me.Panel1.Controls.Add(Me.btnOkay)
        Me.Panel1.Controls.Add(Me.btnContactSearch)
        Me.Panel1.Location = New System.Drawing.Point(4, 54)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(460, 452)
        Me.Panel1.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label4.Location = New System.Drawing.Point(3, 233)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(210, 31)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Total:"
        '
        'lblChange
        '
        Me.lblChange.BackColor = System.Drawing.Color.White
        Me.lblChange.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChange.ForeColor = System.Drawing.Color.Black
        Me.lblChange.Location = New System.Drawing.Point(219, 337)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.Size = New System.Drawing.Size(116, 31)
        Me.lblChange.TabIndex = 3
        Me.lblChange.Text = "0"
        Me.lblChange.Visible = False
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label5.Location = New System.Drawing.Point(3, 337)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(210, 31)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Change:"
        Me.Label5.Visible = False
        '
        'lblAmtTendered
        '
        Me.lblAmtTendered.BackColor = System.Drawing.Color.White
        Me.lblAmtTendered.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmtTendered.ForeColor = System.Drawing.Color.Black
        Me.lblAmtTendered.Location = New System.Drawing.Point(219, 283)
        Me.lblAmtTendered.Name = "lblAmtTendered"
        Me.lblAmtTendered.Size = New System.Drawing.Size(98, 31)
        Me.lblAmtTendered.TabIndex = 3
        Me.lblAmtTendered.Text = "0"
        '
        'lblTender
        '
        Me.lblTender.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.lblTender.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTender.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.lblTender.Location = New System.Drawing.Point(3, 283)
        Me.lblTender.Name = "lblTender"
        Me.lblTender.Size = New System.Drawing.Size(210, 31)
        Me.lblTender.TabIndex = 2
        Me.lblTender.Text = "Amount Collected:"
        '
        'lblTotal
        '
        Me.lblTotal.BackColor = System.Drawing.Color.White
        Me.lblTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.ForeColor = System.Drawing.Color.Black
        Me.lblTotal.Location = New System.Drawing.Point(219, 233)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(98, 26)
        Me.lblTotal.TabIndex = 3
        Me.lblTotal.Text = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label7.Location = New System.Drawing.Point(3, 163)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(173, 26)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "CREDIT CARD"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label6.Location = New System.Drawing.Point(3, 113)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(155, 26)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "DEBIT CARD"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label3.Location = New System.Drawing.Point(3, 13)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 26)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "CASH"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(3, 63)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 26)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "MPESA"
        '
        'txtCreditCard
        '
        Me.txtCreditCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCreditCard.Location = New System.Drawing.Point(182, 162)
        Me.txtCreditCard.Name = "txtCreditCard"
        Me.txtCreditCard.Size = New System.Drawing.Size(225, 35)
        Me.txtCreditCard.TabIndex = 4
        Me.txtCreditCard.Text = "0"
        Me.txtCreditCard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDebitCard
        '
        Me.txtDebitCard.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDebitCard.Location = New System.Drawing.Point(164, 112)
        Me.txtDebitCard.Name = "txtDebitCard"
        Me.txtDebitCard.Size = New System.Drawing.Size(243, 35)
        Me.txtDebitCard.TabIndex = 3
        Me.txtDebitCard.Text = "0"
        Me.txtDebitCard.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtCash
        '
        Me.txtCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCash.Location = New System.Drawing.Point(104, 12)
        Me.txtCash.Name = "txtCash"
        Me.txtCash.Size = New System.Drawing.Size(303, 35)
        Me.txtCash.TabIndex = 0
        Me.txtCash.Text = "0"
        Me.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnOkay
        '
        Me.btnOkay.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.btnOkay.Enabled = False
        Me.btnOkay.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnOkay.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOkay.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnOkay.Location = New System.Drawing.Point(173, 385)
        Me.btnOkay.Name = "btnOkay"
        Me.btnOkay.Size = New System.Drawing.Size(144, 40)
        Me.btnOkay.TabIndex = 5
        Me.btnOkay.Text = "OK"
        Me.btnOkay.UseVisualStyleBackColor = False
        '
        'btnContactSearch
        '
        Me.btnContactSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnContactSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnContactSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnContactSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.btnContactSearch.Location = New System.Drawing.Point(413, 62)
        Me.btnContactSearch.Name = "btnContactSearch"
        Me.btnContactSearch.Size = New System.Drawing.Size(42, 35)
        Me.btnContactSearch.TabIndex = 2
        Me.btnContactSearch.UseVisualStyleBackColor = False
        Me.btnContactSearch.Visible = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(4, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(335, 46)
        Me.Panel2.TabIndex = 386
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(98, 6)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(227, 32)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "PAYMENT METHOD"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCancel.BackColor = System.Drawing.Color.Transparent
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.FlatAppearance.BorderSize = 0
        Me.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCancel.ForeColor = System.Drawing.Color.White
        Me.btnCancel.Location = New System.Drawing.Point(417, 2)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(52, 49)
        Me.btnCancel.TabIndex = 387
        Me.btnCancel.Text = "X"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'frmTender
        '
        Me.AcceptButton = Me.btnContactSearch
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.ClientSize = New System.Drawing.Size(470, 510)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmTender"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Change Quantity"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtMPESA As System.Windows.Forms.TextBox
    Friend WithEvents btnContactSearch As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCash As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblAmtTendered As Label
    Friend WithEvents lblTender As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblChange As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnOkay As Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtDebitCard As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtCreditCard As System.Windows.Forms.TextBox
End Class
