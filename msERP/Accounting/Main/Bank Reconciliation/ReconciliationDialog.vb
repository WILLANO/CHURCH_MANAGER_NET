
Public Class ReconciliationDialog

    'Reconciliation
    Dim DepJID As Integer
    Dim DepRecon As Integer
    Dim PymtJID As Integer
    Dim PymtRecon As Integer

    Dim _actReconID As Integer
    Dim BalDiff As Double = 0.0
    Dim Tdeposits As Double = 0.0
    Dim TWithdrawals As Double = 0.0

#Region "Journal"

    'Journal
    Dim isNew As Boolean = True
    Dim myJID As Integer
    Dim dtd As Date = Date.Today()
    Dim jNo As String = "Ref"
    Dim PONo As String = ""
    Dim chqNo As String = ""
    Dim ttpID As Integer
    Dim actID As Integer
    Dim mainActID As Integer
    Dim undepGp As Boolean = False
    Dim depTo As Boolean = True
    Dim depToID As Integer = 0
    Dim DrCrID As Integer
    Dim tAmt As Double = 0.0
    Dim suppID As Integer = 0
    Dim custID As Integer = 0
    Dim tenID As Integer = 0
    Dim lldID As Integer = 0
    Dim amtpd As Double = 0.0
    Dim bal As Double = 0.0
    Dim amtdue As Double = 0.0
    Dim credits As Double = 0.0
    Dim pymt As Double = 0.0
    Dim nameID As Integer
    Dim tblID As Integer = 0
    Dim tblName As String = ""
    Dim clsID As Integer = 1
    Dim pymthID As Integer
    Dim address As String = ""
    Dim memo As String = ""
    Dim cusMsg As String = ""
    Dim billRcd As Boolean = False
    Dim billed As Boolean = False
    Dim credit As Boolean = False
    Dim incVAT As Boolean = False
    Dim toPrint As Boolean = False
    Dim unDep As Boolean = False
    Dim delvd As Boolean = True
    Dim paid As Boolean = False
    Dim void As Boolean = False
    Dim refund As Boolean = False
    Dim refunded As Boolean = False
    Dim reconciled As Boolean = False
    Dim opening As Boolean = False
    Dim posted As Boolean = True
    Dim active As Boolean = True
    Dim FYclose As Boolean = False
    Dim ConvJID As Integer = 0
    Dim Conv As Boolean = False
    Dim ExchRate As Double = 1.0
    Dim linkedto As Integer = 0
    Dim Curr As Integer = 0

    'BS
    Dim myBSID As Integer = 0
    Dim jID As Integer
    Dim itemID As Integer = 38 'Rental Service
    Dim desc As String = ""
    Dim quan As Double = 0.0
    Dim rate As Double = 0.0
    Dim amt As Double = 0.0
    Dim taxID As Integer = 0
    Dim taxAmt As Double
    Dim ItmactID As Integer = 48 'Rental Income

    'ActPost
    Dim jBSID As Integer
    Dim jPLID As Integer
    Dim dated As Date = Date.Today()
    Dim PostactID As Integer
    Dim rtnOwner As Integer
    Dim rtnUnit As Integer

    Dim InvNewID As Integer
    Dim PayNewID As Integer
    Dim RefNo As String
    Dim InvNo As String

    Dim MyRent As Double = 0.0
    Dim MyRentPaid As Double = 0.0

#End Region


    Public Property ActReconID() As Integer
        Get
            Return _actReconID
        End Get
        Set(ByVal value As Integer)
            _actReconID = value
        End Set
    End Property


    Private Sub ReconciliationDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ReconciliationDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

    End Sub

    Private Sub ReconciliationDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Reconciliation Index Setup
        Me.DepJID = Me.ReconcDepositsDataGridJournalID.DisplayIndex
        Me.DepRecon = Me.ReconcDepositsDataGridReconcile.DisplayIndex
        Me.PymtJID = Me.ReconcPaymentsDataGridJournalID.DisplayIndex
        Me.PymtRecon = Me.ReconcPaymentsDataGridReconcile.DisplayIndex


        ' Me.ReconcDepositsBindingSource.Filter = "TransTypeID in (5, 8, 16, 10) And Reconciled = False And AccountID =" & _actReconID

        Me.ReconcDepositsBindingSource.Filter = _
    "((TransTypeID IN (5, 8, 16)) OR (TransTypeID = 10 AND DrCrID = 1)) AND Reconciled = False AND AccountID = " & _actReconID

        '  Me.ReconcPaymentsBindingSource.Filter = "TransTypeID in (3, 21, 14, 10) And Reconciled = False And AccountID =" & _actReconID

        Me.ReconcPaymentsBindingSource.Filter = _
    "((TransTypeID IN (3, 21, 14)) OR (TransTypeID = 10 AND DrCrID = 2)) AND Reconciled = False AND AccountID = " & _actReconID

        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ReconciliationTableAdapter.Fill(Me.MyDataSet.Reconciliation)

        'Hide BS n PL IDs 
        Me.ReconcDepositsDataGridJournalID.Visible = False
        Me.ReconcPaymentsDataGridJournalID.Visible = False
        Me.DialogReconciliationPanel.Dock = DockStyle.Fill

        FormatMe(Me.BalanceDiffTextBox)
        Call LastReconciliation()
        BalDiff = Me.BalanceDiffTextBox.Text

    End Sub

    Private Sub LastReconciliation()

        Dim reconCount As Integer = 0
        Dim LastDateRecon As Date = Date.Today().Date
        Dim ReconRow As MainDataSet.ReconciliationRow = Nothing
        Dim TransRow As MainDataSet.ActPostingRow = Nothing
        Dim ReconArray As Array
        Dim TransArray As Array
        ReconArray = Me.MyDataSet.Reconciliation.Select("AccountID =" & _actReconID)
        TransArray = Me.MyDataSet.ActPosting.Select("AccountID =" & _actReconID)
        For Each ReconRow In ReconArray
            reconCount += 1
            LastDateRecon = ReconRow.Dated.Date
        Next

        If reconCount = 0 Then 'Check Records
            For Each TransRow In TransArray
                LastDateRecon = TransRow.Dated.Date
                Exit For
            Next
        End If

        If reconCount > 0 Then
            LastDateRecon = DateAdd(DateInterval.Month, 1, LastDateRecon)
        End If

        Dim DtYr As Integer = Year(LastDateRecon)
        Dim DtMnth As Integer = Month(LastDateRecon)

        Dim LastDay As Integer = LastDayOfTheMonth(DtYr, DtMnth)
        Me.DialogReconcDateReconDateTimePicker.Value = DateSerial(DtYr, DtMnth, LastDay)

    End Sub

    Private Sub DialogReconcMarkAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcMarkAllButton.Click

        Dim DepCount As Integer = Me.ReconcDepositsDataGridView.RowCount
        Dim PymtCount As Integer = Me.ReconcPaymentsDataGridView.RowCount

        Dim i As Integer = 0

        'Looping for the Deposits grid
        Try
            i = 0
            Do While i < DepCount

                Me.ReconcDepositsDataGridView(DepRecon, i).Value = True

                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

        'Looping for the Payments grid
        Try
            i = 0
            Do While i < PymtCount

                Me.ReconcPaymentsDataGridView(PymtRecon, i).Value = True

                i += 1
            Loop

        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

        Call GridChanges()

    End Sub
    Private Sub DialogReconcUnMarkAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcUnMarkAllButton.Click

        Dim DepCount As Integer = Me.ReconcDepositsDataGridView.RowCount
        Dim PymtCount As Integer = Me.ReconcPaymentsDataGridView.RowCount

        Dim i As Integer = 0

        'Looping for the Deposits grid
        Try
            i = 0
            Do While i < DepCount

                Me.ReconcDepositsDataGridView(DepRecon, i).Value = False

                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

        'Looping for the Payments grid
        Try
            i = 0
            Do While i < PymtCount

                Me.ReconcPaymentsDataGridView(PymtRecon, i).Value = False

                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

        Call GridChanges()

    End Sub
    Private Sub DialogReconcCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcCancelButton.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub
    Private Sub DialogReconcSaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcSaveButton.Click

        FormatMe(Me.DialogReconcBankChargesTextBox)
        FormatMe(Me.DialogReconcIntChargedTextBox)
        FormatMe(Me.DialogReconcEndBalTextBox)

        If ReconciliationValidate() = True Then

            Dim myrtnID As Integer = 0

            Dim i As Integer = 0

            'Call RecordCounter()

            ''MessageBox.Show("Record selected = " & ReconCounter)

            'If ReconCounter = 0 Then
            '    MainMDI.MainStatusLabel.Text = "No record selected for reconciliation."
            'Else

            Dim DepCount As Integer = Me.ReconcDepositsDataGridView.RowCount
            Dim PymtCount As Integer = Me.ReconcPaymentsDataGridView.RowCount

            Try

                Dim ReconciliationRow As MainDataSet.ReconciliationRow
                ReconciliationRow = MyDataSet.Reconciliation.NewReconciliationRow()

                With ReconciliationRow

                    .Dated = Me.DialogReconcDateReconDateTimePicker.Value
                    .AccountID = _actReconID
                    .InterestEarned = Me.DialogReconcIntChargedTextBox.Text
                    .BankCharges = Me.DialogReconcBankChargesTextBox.Text
                    .CashBookBal = Me.DialogReconcBegBalTextBox.Text
                    .BankBal = Me.DialogReconcEndBalTextBox.Text
                    .LastUpdated = Date.Now()

                End With

                MyDataSet.Reconciliation.AddReconciliationRow(ReconciliationRow)
                Me.ReconciliationTableAdapter.Update(Me.MyDataSet)

                Dim My_TypedDataset As New TypedDataset
                My_TypedDataset = New TypedDataset
                myrtnID = My_TypedDataset.GetReconciliationNewID

                ' Dim i As Integer = 0

                'Looping for the Deposits grid
                Try
                    i = 0
                    Do While i < DepCount

                        If Me.ReconcDepositsDataGridView(DepRecon, i).Value = True Then

                            Dim ActPostID As Integer = Me.ReconcDepositsDataGridView(DepJID, i).Value
                            Dim ActPostRow As MainDataSet.ActPostingRow

                            'Mark the record in the Journal as reconciled
                            ActPostRow = MainMDI.MyDataSet.ActPosting.FindByActPostID(ActPostID)
                            With ActPostRow
                                .BeginEdit()
                                .Reconciled = True
                                .LastUpdated = Date.Now()
                                .EndEdit()
                            End With
                            MainMDI.ActPostingTableAdapter.Update(MainMDI.MyDataSet)

                        End If

                        i += 1
                    Loop
                Catch ex As Exception
                    MessageBox.Show("Error" & ex.Message)
                End Try

                'Looping for the Payments grid
                Try
                    i = 0
                    Do While i < PymtCount

                        If Me.ReconcPaymentsDataGridView(Me.ReconcPaymentsDataGridReconcile.DisplayIndex, i).Value = True Then

                            Dim ActPostID As Integer = Me.ReconcPaymentsDataGridView(PymtJID, i).Value
                            Dim ActPostRow As MainDataSet.ActPostingRow

                            'Mark the record in the Journal as reconciled
                            ActPostRow = MainMDI.MyDataSet.ActPosting.FindByActPostID(ActPostID)
                            With ActPostRow
                                .BeginEdit()
                                .Reconciled = True
                                .LastUpdated = Date.Now()
                                .EndEdit()
                            End With
                            MainMDI.ActPostingTableAdapter.Update(MainMDI.MyDataSet)

                        End If
                        i += 1
                    Loop
                Catch ex As Exception
                    MessageBox.Show("Error" & ex.Message)
                End Try

                Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
                MainMDI.StatusLabel.Text = "Reconciliation successful."

            Catch ex As Exception
                MessageBox.Show("Error in reconciliation" & ex.Message)
            End Try

            'Post Bank Charges
            If Me.DialogReconcBankChargesTextBox.Text > 0 Then
                BankCharges(Me.DialogReconcBankChargesTextBox.Text)
            End If

            'Post Bank Interest
            If Me.DialogReconcIntChargedTextBox.Text > 0 Then
                BankInterestCharged(Me.DialogReconcIntChargedTextBox.Text)
            End If

            Dim frm As New ReconciliationType

            With frm

                .ReconID = myrtnID
                .ActReconID = _actReconID
                .BankCharges = Me.DialogReconcBankChargesTextBox.Text
                .BankInterest = Me.DialogReconcIntChargedTextBox.Text
                .BalanceDiffTextBox.Text = Me.BalanceDiffTextBox.Text
                .ActPostingBindingSource.Filter = "TransTypeID in (3, 5, 21, 18, 19, 24) And Reconciled = False  And AccountID = " & _actReconID

            End With

            Call OpenChildForm(frm)
            frm = Nothing

            Me.Close()

        End If

        ' End If

    End Sub

    Private Sub BankCharges(ByVal AmPaid As Double)

        IsMemorised = False

        jNo = "BC "
        ttpID = 18 'Bank Charges
        actID = _actReconID 'Bank Account
        tAmt = AmPaid
        tenID = 0
        nameID = 0

        tblID = 0
        tblName = "Reconciliation"

        Dim Pymtmtd As Integer = 1 'Me.PymtMethodComboBox.SelectedValue
        Dim jBanked As Boolean = False
        If Pymtmtd = 3 Then
            jBanked = True
        End If
        chqNo = ""

        memo = "Bank Charges"
        desc = memo

        cusMsg = "Bank Charges"
        quan = 1
        rate = tAmt
        amt = tAmt

        'paid = Me.PaidCheckBox.Checked
        ExchRate = ExRate
        Curr = FCurrencyID


        chqNo = "" 'Me.TransCodeTextBox.Text

        Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 2, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, Pymtmtd, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtd.Date, 0)

        'Dim m_TypedDataSet As New TypedDataset
        'm_TypedDataSet = New TypedDataset
        'myJID = m_TypedDataSet.GetJournalNewID

        myJID = GetMyTableNewID("JournalID", "Journal")

        'Call RefNoGen(myJID, jNo)
        jNo = TransactionSerialGen(myJID, 18)
        jBSID = 0
        jPLID = 0

        'Credit Bank Account
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        'Debit Other Expense
        actID = 51
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


    End Sub

    Private Sub BankInterestCharged(ByVal AmPaid As Double)

        IsMemorised = False

        jNo = "BIC "
        ttpID = 19 'Bank Charges
        actID = _actReconID 'Bank Account
        tAmt = AmPaid
        tenID = 0
        nameID = 0

        tblID = 0
        tblName = "Reconciliation"

        Dim Pymtmtd As Integer = 1 'Me.PymtMethodComboBox.SelectedValue
        Dim jBanked As Boolean = False
        If Pymtmtd = 3 Then
            jBanked = True
        End If
        chqNo = ""

        memo = "Bank Interest Charged"
        desc = memo

        cusMsg = "Bank Interest Charged"
        quan = 1
        rate = tAmt
        amt = tAmt

        'paid = Me.PaidCheckBox.Checked
        ExchRate = ExRate
        Curr = FCurrencyID

        chqNo = "" 'Me.TransCodeTextBox.Text

        Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 2, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, Pymtmtd, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtd, 0)

        'Dim m_TypedDataSet As New TypedDataset
        'm_TypedDataSet = New TypedDataset
        'myJID = m_TypedDataSet.GetJournalNewID

        myJID = GetMyTableNewID("JournalID", "Journal")

        'Call RefNoGen(myJID, jNo)
        jNo = TransactionSerialGen(myJID, 19)
        jBSID = 0
        jPLID = 0

        'Credit Bank Account
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        'Debit Other Expense
        actID = 51
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


    End Sub

    Private Sub BankInterestEarned(ByVal AmPaid As Double)

        IsMemorised = False

        jNo = "BIE "
        ttpID = 24 'Bank Charges
        actID = _actReconID 'Bank Account
        tAmt = AmPaid
        tenID = 0
        nameID = 0

        tblID = 0
        tblName = "Reconciliation"

        Dim Pymtmtd As Integer = 1 'Me.PymtMethodComboBox.SelectedValue
        Dim jBanked As Boolean = False
        If Pymtmtd = 3 Then
            jBanked = True
        End If
        chqNo = ""

        memo = "Bank Interest Earned"
        desc = memo

        cusMsg = "Bank Interest Earned"
        quan = 1
        rate = tAmt
        amt = tAmt

        'paid = Me.PaidCheckBox.Checked
        ExchRate = ExRate
        Curr = FCurrencyID

        chqNo = "" 'Me.TransCodeTextBox.Text

        Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, Pymtmtd, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtd, 0)

        'Dim m_TypedDataSet As New TypedDataset
        'm_TypedDataSet = New TypedDataset
        'myJID = m_TypedDataSet.GetJournalNewID
        myJID = GetMyTableNewID("JournalID", "Journal")
        'Call RefNoGen(myJID, jNo)
        jNo = TransactionSerialGen(myJID, 24)
        jBSID = 0
        jPLID = 0

        'Debit Bank Account
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        'Cr Other Income
        actID = 50
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


    End Sub


    Private Sub RecordCounter()

        ReconCounter = 0

        Dim DepCount As Integer = Me.ReconcDepositsDataGridView.RowCount
        Dim PymtCount As Integer = Me.ReconcPaymentsDataGridView.RowCount

        Dim i As Integer = 0

        'Looping for the Deposits grid
        Try
            i = 0
            Do While i < DepCount
                If Me.ReconcDepositsDataGridView(DepRecon, i).Value = True Then
                    ReconCounter += 1
                End If
                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

        'Looping for the Payments grid
        Try
            i = 0
            Do While i < PymtCount
                If Me.ReconcPaymentsDataGridView(PymtRecon, i).Value = True Then
                    ReconCounter += 1
                End If
                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

    End Sub

    Private Function ReconciliationValidate() As Boolean

        If Me.DialogReconcBegBalTextBox.Text = "" Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Specify Begining balance...!"
            Me.DialogReconcBegBalTextBox.Focus()

        ElseIf IsNumeric(Me.DialogReconcBegBalTextBox.Text) = False Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Begining balance should be numerical...!"
            Me.DialogReconcBegBalTextBox.Focus()

        ElseIf Me.DialogReconcEndBalTextBox.Text = "" Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Specify Ending balance...!"
            Me.DialogReconcEndBalTextBox.Focus()

        ElseIf IsNumeric(Me.DialogReconcEndBalTextBox.Text) = False Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Ending balance should be numerical...!"
            Me.DialogReconcEndBalTextBox.Focus()

        ElseIf Me.DialogReconcBankChargesTextBox.Text = "" Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Specify Bank Charges...!"
            Me.DialogReconcBankChargesTextBox.Focus()

        ElseIf IsNumeric(Me.DialogReconcBankChargesTextBox.Text) = False Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Bank Charges should be numerical...!"
            Me.DialogReconcBankChargesTextBox.Focus()

        ElseIf Me.DialogReconcIntChargedTextBox.Text = "" Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Specify Earned Interest...!"
            Me.DialogReconcIntChargedTextBox.Focus()

        ElseIf IsNumeric(Me.DialogReconcIntChargedTextBox.Text) = False Then

            System.Console.Beep()
            ReconciliationValidate = False
            MainMDI.StatusLabel.Text = "Earned Interest should be numerical...!"
            Me.DialogReconcIntChargedTextBox.Focus()

        Else
            ReconciliationValidate = True
            MainMDI.StatusLabel.Text = "Ready"
        End If

    End Function

    Private Sub GridChanges()

        Dim DepCount As Integer = Me.ReconcDepositsDataGridView.RowCount
        Dim PymtCount As Integer = Me.ReconcPaymentsDataGridView.RowCount
        Tdeposits = 0.0
        TWithdrawals = 0.0

        'Looping for the Deposits grid
        Try
            i = 0
            Do While i < DepCount
                If Me.ReconcDepositsDataGridView(DepRecon, i).Value = True Then
                    Tdeposits += Me.ReconcDepositsDataGridView(Me.ReconcDepositsDataGridTotalAmt.DisplayIndex, i).Value
                End If
                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

        'Looping for the Payments grid
        Try
            i = 0
            Do While i < PymtCount
                If Me.ReconcPaymentsDataGridView(PymtRecon, i).Value = True Then
                    TWithdrawals += Me.ReconcPaymentsDataGridView(Me.ReconcPaymentsDataGridTotalAmt.DisplayIndex, i).Value
                End If
                i += 1
            Loop
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

        Me.BalanceDiffTextBox.Text = (BalDiff + Tdeposits) - TWithdrawals
        FormatMe(Me.BalanceDiffTextBox)

    End Sub


    Private Sub ReconcDepositsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReconcDepositsDataGridView.CellContentClick

    End Sub

    Sub ReconcDepositsDataGridView_CurrentCellDirtyStateChanged( _
    ByVal sender As Object, ByVal e As EventArgs) _
    Handles ReconcDepositsDataGridView.CurrentCellDirtyStateChanged

        If ReconcDepositsDataGridView.IsCurrentCellDirty Then
            ReconcDepositsDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)

        End If
        GridChanges()

    End Sub

    Private Sub ReconcDepositsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ReconcDepositsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data Error!"
    End Sub


    Private Sub ReconcPaymentsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReconcPaymentsDataGridView.CellContentClick

    End Sub

    Sub ReconcPaymentsDataGridView_CurrentCellDirtyStateChanged( _
    ByVal sender As Object, ByVal e As EventArgs) _
    Handles ReconcPaymentsDataGridView.CurrentCellDirtyStateChanged

        If ReconcPaymentsDataGridView.IsCurrentCellDirty Then
            ReconcPaymentsDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)

        End If
        GridChanges()

    End Sub

    Private Sub ReconcPaymentsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ReconcPaymentsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is Error!"
    End Sub

    Private Sub DialogReconcIntEarnedTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogReconcIntChargedTextBox.Leave
        FormatMe(Me.DialogReconcIntChargedTextBox)
    End Sub

    Private Sub DialogReconcIntEarnedTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcIntChargedTextBox.TextChanged

        ValidateMe(Me.DialogReconcIntChargedTextBox)
        If Me.DialogReconcIntChargedTextBox.Text = "" Then Me.DialogReconcIntChargedTextBox.Text = 0

    End Sub

    Private Sub DialogReconcBankChargesTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogReconcBankChargesTextBox.Leave
        FormatMe(Me.DialogReconcBankChargesTextBox)
    End Sub

    Private Sub DialogReconcBankChargesTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcBankChargesTextBox.TextChanged

        ValidateMe(Me.DialogReconcBankChargesTextBox)
        If Me.DialogReconcBankChargesTextBox.Text = "" Then Me.DialogReconcBankChargesTextBox.Text = 0

    End Sub

    Private Sub DialogReconcBegBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogReconcBegBalTextBox.Leave
        FormatMe(Me.DialogReconcBegBalTextBox)
    End Sub

    Private Sub DialogReconcBegBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcBegBalTextBox.TextChanged

        ValidateMe(Me.DialogReconcBegBalTextBox)
        If Me.DialogReconcBegBalTextBox.Text = "" Then Me.DialogReconcBegBalTextBox.Text = 0
        If Me.DialogReconcEndBalTextBox.Text = "" Then Me.DialogReconcEndBalTextBox.Text = 0

        Me.BalanceDiffTextBox.Text = Me.DialogReconcBegBalTextBox.Text - Me.DialogReconcEndBalTextBox.Text
        FormatMe(Me.BalanceDiffTextBox)

    End Sub

    Private Sub DialogReconcEndBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogReconcEndBalTextBox.Leave
        FormatMe(Me.DialogReconcEndBalTextBox)
    End Sub

    Private Sub DialogReconcEndBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogReconcEndBalTextBox.TextChanged

        ValidateMe(Me.DialogReconcEndBalTextBox)
        If Me.DialogReconcBegBalTextBox.Text = "" Then Me.DialogReconcBegBalTextBox.Text = 0
        If Me.DialogReconcEndBalTextBox.Text = "" Then Me.DialogReconcEndBalTextBox.Text = 0

        Me.BalanceDiffTextBox.Text = Me.DialogReconcBegBalTextBox.Text - Me.DialogReconcEndBalTextBox.Text
        FormatMe(Me.BalanceDiffTextBox)

    End Sub

    Private Sub BalanceDiffTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalanceDiffTextBox.TextChanged

    End Sub

End Class