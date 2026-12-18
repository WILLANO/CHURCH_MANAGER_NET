Public Class frmTender
    Dim frmShown As Boolean = False
    Dim amountTendered As Decimal = 0
    Dim change As Decimal = 0
    Private total As Decimal
    Public paymentDT As DataTable
    Public Property _Total() As Decimal
        Get
            Return total
        End Get
        Set(ByVal value As Decimal)
            total = value
        End Set
    End Property

    Private mpesaAmount As Decimal
    Public Property _MpesaAmount() As Decimal
        Get
            Return mpesaAmount
        End Get
        Set(ByVal value As Decimal)
            mpesaAmount = value
        End Set
    End Property

    Private GrandTotalTextBox As TextBox
    Public Property _GrandTotalTextBox As TextBox
        Get
            Return GrandTotalTextBox
        End Get
        Set(ByVal value As TextBox)
            GrandTotalTextBox = value
        End Set
    End Property

    Private CashTextBox As TextBox
    Public Property _CashTextBox As TextBox
        Get
            Return CashTextBox
        End Get
        Set(ByVal value As TextBox)
            CashTextBox = value
        End Set
    End Property

    Private ChangeTextBox As TextBox
    Public Property _ChangeTextBox As TextBox
        Get
            Return ChangeTextBox
        End Get
        Set(ByVal value As TextBox)
            ChangeTextBox = value
        End Set
    End Property

    Private SaveButton As Button
    Public Property _SaveButton As Button
        Get
            Return SaveButton
        End Get
        Set(ByVal value As Button)
            SaveButton = value
        End Set
    End Property

    Private PaymentModeLabel As Label
    Public Property _PaymentModeLabel As Label
        Get
            Return PaymentModeLabel
        End Get
        Set(ByVal value As Label)
            PaymentModeLabel = value
        End Set
    End Property

    Private Sub btnContactSearch_Click(sender As Object, e As EventArgs) Handles btnContactSearch.Click
        If Not frmShown Then Exit Sub
        Dim Diff As Decimal = 0
        Diff = total - amountTendered
        If Diff > 0 Then
            'Mpesa.Show()
            'frmMPESAContactSearch._listenForAmount = True
            'frmMPESAContactSearch._MpesaAmount = Diff
            'Call frmMPESAContactSearch.ShowDialog()
        End If

    End Sub

    Private Sub frmTender_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.txtCash.Select()
        lblAmtTendered.Text = 0
        txtMPESA.Text = 0
        txtCash.Enabled = True
        txtCash.Text = 0
        txtDebitCard.Text = 0
        txtCreditCard.Text = 0
        lblChange.Text = 0
        _MpesaAmount = 0
        lblTotal.Text = total

        ' lblAmtTendered.Text = amount.ToString("N2")  ' Output: 1,500.00

    End Sub

    Private Sub txtMPESA_TextChanged(sender As Object, e As EventArgs) Handles txtMPESA.TextChanged
        If Not frmShown Then Exit Sub
        If IsNumeric(txtMPESA.Text) Then
            If txtMPESA.Text >= total Then
                txtCash.Text = 0
                txtCash.Enabled = False
            End If
            amountTendered = CDec(txtCash.Text) + CDec(txtMPESA.Text) + CDec(txtDebitCard.Text) + CDec(txtCreditCard.Text)
            If txtCash.Text > 0 And amountTendered > total Then
                change = CDec(amountTendered) - CDec(total)
            Else
                change = 0
            End If

            lblAmtTendered.Text = CDec(amountTendered)
            lblChange.Text = CDec(change)
            If amountTendered >= total Then
                btnOkay.Enabled = True
                btnOkay.Focus()
                btnOkay.Select()
            Else
                btnOkay.Enabled = False
                txtMPESA.Select()
                'txtCash.Select()
            End If
        Else
            txtMPESA.Text = mpesaAmount
        End If
    End Sub

    Private Sub frmTender_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Me.txtCash.Select()
        lblAmtTendered.Text = 0
        txtMPESA.Text = 0
        txtCash.Enabled = True
        txtCash.Text = 0
        lblChange.Text = 0
        _MpesaAmount = 0
        lblTotal.Text = total
        frmShown = True
    End Sub

    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        If Not frmShown Then Exit Sub
        If IsNumeric(txtCash.Text) Then
            amountTendered = CDec(txtCash.Text) + CDec(txtMPESA.Text) + CDec(txtDebitCard.Text) + CDec(txtCreditCard.Text)

            If txtCash.Text > 0 And amountTendered > total Then
                change = CDec(amountTendered) - CDec(total)
            Else
                change = 0
            End If

            lblAmtTendered.Text = CDec(amountTendered)
            lblChange.Text = CDec(change)
            If amountTendered >= total Then
                btnOkay.Enabled = True
                'btnOkay.Select()
            Else
                btnOkay.Enabled = False
                'txtCash.Select()
            End If
        Else
            txtCash.Text = 0
        End If

    End Sub

    Private Sub btnOkay_Click(sender As Object, e As EventArgs) Handles btnOkay.Click

        If txtMPESA.Text > total Then
            Dim options As DialogResult = MessageBox.Show("Do you want to proceed with saving?", "No cash change with MPESA overpayment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If options = DialogResult.No Then
                Exit Sub
            End If
        End If
        Dim PaymentMode As String = String.Empty
        If txtCash.Text > 0 And txtMPESA.Text > 0 Then
            PaymentMode = "Cash & MPESA"
        ElseIf txtCash.Text > 0 And txtDebitCard.Text > 0 Then
            PaymentMode = "Cash & Debit"
        ElseIf txtCash.Text > 0 And txtCreditCard.Text > 0 Then
            PaymentMode = "Cash & Credit"
        ElseIf txtMPESA.Text > 0 And txtDebitCard.Text > 0 Then
            PaymentMode = "MPESA & Debit"
        ElseIf txtMPESA.Text > 0 And txtCreditCard.Text > 0 Then
            PaymentMode = "MPESA & Credit"
        ElseIf txtDebitCard.Text > 0 And txtCreditCard.Text > 0 Then
            PaymentMode = "Debit & Credit"
        ElseIf txtCash.Text > 0 Then
            PaymentMode &= "Cash"
        ElseIf txtMPESA.Text > 0 Then
            PaymentMode = "MPESA"
        ElseIf txtDebitCard.Text > 0 Then
            PaymentMode = "Debit"
        ElseIf txtCreditCard.Text > 0 Then
            PaymentMode = "Credit"
        Else
            PaymentMode = "Cash"
        End If

        'Save procedure here

        'frmPOS.lblPaymentMode.Text = PaymentMode
        'frmPOS.txtCash.Text = amountTendered
        'frmPOS.txtChange.Text = change
        'frmPOS.btnSave1.PerformClick()
        fillPaymentDt()
        Me.PaymentModeLabel.Text = PaymentMode
        CashTextBox.Text = amountTendered
        ChangeTextBox.Text = change
        '  SaveButton.PerformClick()
        ' Me.paymentDT.Clear()
        ' Me.paymentDT.Reset()

        Me.Close()
    End Sub

    Private Sub fillPaymentDt()

        paymentDT = New DataTable("PaymentDT")

        Dim colPaymentMode As DataColumn = New DataColumn("Payment Mode")
        colPaymentMode.DataType = System.Type.GetType("System.String")

        Dim colAmount As DataColumn = New DataColumn("Amount")
        colAmount.DataType = System.Type.GetType("System.Decimal")


        paymentDT.Columns.Add(colPaymentMode)
        paymentDT.Columns.Add(colAmount)


        Dim cash As Decimal = CDec(txtCash.Text)
        Dim debit As Decimal = CDec(txtDebitCard.Text)
        Dim credit As Decimal = CDec(txtCreditCard.Text)
        Dim mpesa As Decimal = CDec(txtMPESA.Text)

        If cash > 0 Then
            Dim row1 As DataRow
            row1 = paymentDT.NewRow()
            row1.Item("Payment Mode") = "Cash"
            row1.Item("Amount") = cash
            paymentDT.Rows.Add(row1)
        End If

        If debit > 0 Then
            Dim row1 As DataRow
            row1 = paymentDT.NewRow()
            row1.Item("Payment Mode") = "Debit Card"
            row1.Item("Amount") = debit
            paymentDT.Rows.Add(row1)
        End If

        If credit > 0 Then
            Dim row1 As DataRow
            row1 = paymentDT.NewRow()
            row1.Item("Payment Mode") = "Credit Card"
            row1.Item("Amount") = credit
            paymentDT.Rows.Add(row1)
        End If

        If mpesa > 0 Then
            Dim row1 As DataRow
            row1 = paymentDT.NewRow()
            row1.Item("Payment Mode") = "Mpesa"
            row1.Item("Amount") = mpesa
            paymentDT.Rows.Add(row1)
        End If

    End Sub

    Private Sub btnCancel_Click(sender As System.Object, e As System.EventArgs) Handles btnCancel.Click
        frmShown = False
        Me.Close()
    End Sub

    Private Sub txtDebitCard_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtDebitCard.TextChanged
        If Not frmShown Then Exit Sub
        If IsNumeric(txtDebitCard.Text) Then
            amountTendered = CDec(txtCash.Text) + CDec(txtMPESA.Text) + CDec(txtDebitCard.Text) + CDec(txtCreditCard.Text)

            If txtCash.Text > 0 And amountTendered > total Then
                change = CDec(amountTendered) - CDec(total)
            Else
                change = 0
            End If

            lblAmtTendered.Text = CDec(amountTendered)
            lblChange.Text = CDec(change)
            If amountTendered >= total Then
                btnOkay.Enabled = True
                'btnOkay.Select()
            Else
                btnOkay.Enabled = False
                'txtCash.Select()
            End If
        Else
            txtDebitCard.Text = 0
        End If
    End Sub

    Private Sub txtCreditCard_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtCreditCard.TextChanged
        If Not frmShown Then Exit Sub
        If IsNumeric(txtCreditCard.Text) Then
            amountTendered = CDec(txtCash.Text) + CDec(txtMPESA.Text) + CDec(txtDebitCard.Text) + CDec(txtCreditCard.Text)

            If txtCash.Text > 0 And amountTendered > total Then
                change = CDec(amountTendered) - CDec(total)
            Else
                change = 0
            End If

            lblAmtTendered.Text = CDec(amountTendered)
            lblChange.Text = CDec(change)
            If amountTendered >= total Then
                btnOkay.Enabled = True
                'btnOkay.Select()
            Else
                btnOkay.Enabled = False
                'txtCash.Select()
            End If
        Else
            txtCreditCard.Text = 0
        End If
    End Sub
End Class