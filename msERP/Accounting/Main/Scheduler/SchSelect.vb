Public Class SchSelect

    Private Sub SelectButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectButton.Click

        If InvoiceRadioButton.Checked = True Then

            OperationID = 1 'Add

            'Assign Values
            _TableID = 1
            _TransType = 1 'Invoice
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Invoice"
            JournNoGen = "Inv "

            'ElseIf Me.RentDemandRadioButton.Checked = True Then

            '    OperationID = 1 'Add

            '    'Assign Values
            '    _TableID = 3
            '    _TransType = 1 'Invoice
            '    _JCrDrID = 1 'Debit
            '    _JDCrDrID = 2 'Credit
            '    _Posting = True 'Account Posting
            '    _ClosedFY = False 'Closed FY
            '    Journ = "Demand Note"
            '    JournNoGen = "Inv "

        ElseIf PORadioButton.Checked Then

            OperationID = 1 'Add

            'Assign Values
            _TableID = 2
            _TransType = 2 'PO
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Purchase Order"
            JournNoGen = "PO "

        ElseIf BillRadioButton.Checked = True Then

            OperationID = 1 'Add

            'Assign Values
            _TableID = 2
            _TransType = 4 'Bill
            _JCrDrID = 2 'Credit
            _JDCrDrID = 1 'Debit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Bill "
            JournNoGen = "Bill "

        ElseIf ItemRadioButton.Checked = True Then

            OperationID = 1 'Add

            'Assign Values
            _TableID = 2
            _TransType = 6 'Item Receipt
            _JCrDrID = 1 'Debit
            _JDCrDrID = 2 'Credit
            _Posting = True 'Account Posting
            _ClosedFY = False 'Closed FY
            Journ = "Item Receipt "
            JournNoGen = "Rcp "

        ElseIf ChequeRadioButton.Checked = True Then

            Dim OldClientCat As Integer = ClientCat
            ClientCat = 3

            Clientresult = 0

            ClientSelect.ShowDialog()

            If Clientresult = 1 Then

                OperationID = 1 'Add

                'Assign Values
                _TransType = 21 'Write Cheque
                _JCrDrID = 2 'Credit
                _JDCrDrID = 1 'Debit
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                Journ = "Write Cheque "
                JournNoGen = "Chq "

                ClientCat = OldClientCat

            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
                ClientCat = OldClientCat
            End If

        End If

    End Sub

    Private Sub InvoiceRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InvoiceRadioButton.CheckedChanged

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub PORadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PORadioButton.CheckedChanged

    End Sub

    Private Sub BillRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BillRadioButton.CheckedChanged

    End Sub

    Private Sub ItemRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemRadioButton.CheckedChanged

    End Sub

    Private Sub ChequeRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChequeRadioButton.CheckedChanged

    End Sub
End Class