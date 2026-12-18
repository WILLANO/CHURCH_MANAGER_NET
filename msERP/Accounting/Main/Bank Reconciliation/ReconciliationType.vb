Public Class ReconciliationType

    Dim _ReconID As Integer
    Public Property ReconID() As Integer
        Get
            Return _ReconID
        End Get
        Set(ByVal value As Integer)
            _ReconID = value
        End Set
    End Property

    Dim _ActReconID As Integer
    Public Property ActReconID() As Integer
        Get
            Return _ActReconID
        End Get
        Set(ByVal value As Integer)
            _ActReconID = value
        End Set
    End Property

    Dim _bankCharges As Double
    Public Property BankCharges() As Double
        Get
            Return _bankCharges
        End Get
        Set(ByVal value As Double)
            _bankCharges = value
        End Set
    End Property

    Dim _bankInterest As Double
    Public Property BankInterest() As Double
        Get
            Return _bankInterest
        End Get
        Set(ByVal value As Double)
            _bankInterest = value
        End Set
    End Property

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


    Private Sub ReconciliationType_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.ReconciliationDetailTableAdapter.Fill(Me.MyDataSet.ReconciliationDetail)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ReconciliationTypeTableAdapter.Fill(Me.MyDataSet.ReconciliationType)

        FormatMe(Me.BalanceDiffTextBox)

    End Sub

    Private Sub ReconciliationType_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Dim rCount As Integer = Me.ReconDataGridView.RowCount

        'Looping for the Deposits grid

        Try

            Dim i As Integer = 0

            Do While i < rCount - 1

                Dim TrnsTyp As Integer = Me.ReconDataGridView(Me.dgridTransTypeID.DisplayIndex, i).Value

                If TrnsTyp = 5 Then 'Deposits
                    Me.ReconDataGridView(Me.dgridType.DisplayIndex, i).Value = 1
                ElseIf TrnsTyp = 3 Or TrnsTyp = 21 Then 'Withdraws
                    Me.ReconDataGridView(Me.dgridType.DisplayIndex, i).Value = 2
                ElseIf TrnsTyp = 18 Then 'Bank Charges
                    Me.ReconDataGridView(Me.dgridType.DisplayIndex, i).Value = 3
                ElseIf TrnsTyp = 19 Then 'Bank Interest charged
                    Me.ReconDataGridView(Me.dgridType.DisplayIndex, i).Value = 4
                End If

                Me.ReconDataGridView(Me.dgridDrCr.DisplayIndex, i).Value = "Non Posting" 'Non Posting
                Me.ReconDataGridView(Me.dgridDrCr.DisplayIndex, i).ReadOnly = True
                ' Me.ReconDataGridView(Me.dgridDrCr.DisplayIndex, i). = True
                Me.ReconDataGridView(Me.dgridType.DisplayIndex, i).ReadOnly = True
                'Me.ReconDataGridView(Me.dgridType.DisplayIndex, i).Style.Format = DataGridViewComboBoxDisplayStyle.Nothing

                i += 1

            Loop

        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

    End Sub

    Private Sub ReocnDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles ReconDataGridView.CellBeginEdit

        Me.ReconDataGridView.CurrentRow.Cells(Me.dgridReconciled.DisplayIndex).Value = False
        Me.ReconDataGridView.CurrentRow.Cells(Me.dgridTransTypeID.DisplayIndex).Value = 5
        Me.ReconDataGridView.CurrentRow.Cells(Me.dgridAccountID.DisplayIndex).Value = _ActReconID

    End Sub

    Private Sub ReocnDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReconDataGridView.CellContentClick

    End Sub

    Private Sub ReocnDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ReconDataGridView.DataError

    End Sub


    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        Dim rCount As Integer = Me.ReconDataGridView.RowCount

        'Looping for the Deposits grid

        Try
            Dim i As Integer = 0
            Do While i < rCount - 1

                Dim ReconRow As MainDataSet.ReconciliationDetailRow
                ReconRow = MyDataSet.ReconciliationDetail.NewReconciliationDetailRow()

                Dim ActPostingID As Integer = Me.ReconDataGridView(Me.dgridActPostID.DisplayIndex, i).Value
                Dim rcnType As Integer = Me.ReconDataGridView(Me.dgridType.DisplayIndex, i).Value
                Dim rcnDesc As String = Me.ReconDataGridView(Me.dgridDescription.DisplayIndex, i).Value
                Dim rcnAmt As Double = Me.ReconDataGridView(Me.dgridAmount.DisplayIndex, i).Value
                Dim rcnDrCr As String = Me.ReconDataGridView(Me.dgridDrCr.DisplayIndex, i).Value

                With ReconRow

                    .ReconciliationID = _ReconID
                    .Type = rcnType
                    .Description = rcnDesc
                    .Amount = rcnAmt
                    .DrCr = rcnDrCr

                End With

                MyDataSet.ReconciliationDetail.AddReconciliationDetailRow(ReconRow)
                Me.ReconciliationDetailTableAdapter.Update(Me.MyDataSet)

                If rcnType = 3 Or rcnType = 4 Then 'Bank Charges and interest
                    Dim myActPostRow As MainDataSet.ActPostingRow
                    MainMDI.ActPostingTableAdapter.Fill(MainMDI.MyDataSet.ActPosting)
                    myActPostRow = MainMDI.MyDataSet.ActPosting.FindByActPostID(ActPostingID)
                    If Not myActPostRow Is Nothing Then
                        With myActPostRow
                            .BeginEdit()
                            .Reconciled = True
                            .EndEdit()
                        End With
                        MainMDI.ActPostingTableAdapter.Update(MainMDI.MyDataSet)
                    End If
                End If

                If rcnDrCr = "Debit (Dr)" Then 'Dr
                    DrError(rcnAmt, rcnDesc)
                ElseIf rcnDrCr = "Credit (Cr)" Then 'Cr
                    CrError(rcnAmt, rcnDesc)
                End If

                i += 1

            Loop

            'Call Reconciliation Report
            rptReconID = _ReconID
            frmReconciliationStatement.Close()
            Call OpenChildForm(frmReconciliationStatement)

            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try

    End Sub

    Private Sub CrError(ByVal AmPaid As Double, ByVal erDesc As String)

        IsMemorised = False

        jNo = "ER "
        ttpID = 19 'Bank Charges
        actID = _ActReconID 'Bank Account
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

        memo = erDesc
        desc = memo

        cusMsg = erDesc
        quan = 1
        rate = tAmt
        amt = tAmt

        'paid = Me.PaidCheckBox.Checked
        ExchRate = ExRate
        Curr = FCurrencyID

        chqNo = "" 'Me.TransCodeTextBox.Text

        Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 2, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, Pymtmtd, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, True, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtd.Date, 0)

        'Dim m_TypedDataSet As New TypedDataset
        'm_TypedDataSet = New TypedDataset
        'myJID = m_TypedDataSet.GetJournalNewID
        myJID = GetMyTableNewID("JournalID", "Journal")
        'Call RefNoGen(myJID, jNo)
        jNo = TransactionSerialGen(myJID, 19)
        jBSID = 0
        jPLID = 0

        'Credit Bank Account
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, True, ExchRate, Curr)

        'Debit Other Expense
        actID = 51
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, True, ExchRate, Curr)


    End Sub

    Private Sub DrError(ByVal AmPaid As Double, ByVal erDesc As String)

        IsMemorised = False

        jNo = "ED "
        ttpID = 24 'Interest Earned
        actID = _ActReconID 'Bank Account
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

        memo = erDesc
        desc = memo

        cusMsg = erDesc
        quan = 1
        rate = tAmt
        amt = tAmt

        'paid = Me.PaidCheckBox.Checked
        ExchRate = ExRate
        Curr = FCurrencyID

        chqNo = "" 'Me.TransCodeTextBox.Text

        Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, Pymtmtd, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, True, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtd.Date, 0)

        'Dim m_TypedDataSet As New TypedDataset
        'm_TypedDataSet = New TypedDataset
        'myJID = m_TypedDataSet.GetJournalNewID
        myJID = GetMyTableNewID("JournalID", "Journal")
        'Call RefNoGen(myJID, jNo)
        jNo = TransactionSerialGen(myJID, 24)
        jBSID = 0
        jPLID = 0

        'Debit Bank Account
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, True, ExchRate, Curr)

        'Cr Other Income
        actID = 50
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, True, ExchRate, Curr)


    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

End Class