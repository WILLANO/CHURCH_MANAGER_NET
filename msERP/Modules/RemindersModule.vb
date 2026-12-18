Module RemindersModule

#Region "ReminderVariables"

    Public ReminderFilter As String = ""

    Dim MySubAgentID As Integer = 0
    Dim MySubAgentCollComm As Double = 0.0
    Dim MySubAgentMngtComm As Double = 0.0

    Dim penaltyAnn As Integer
    Dim penaltyDate As Date
    Dim Penaltychargeable As Boolean = False

#End Region

#Region "Procedures"

#Region "journal"

    Dim FrmDate As Date = Date.Today()
    Dim ToDate As Date = Date.Today()


    'Common (Journal)
    Dim isNew As Boolean
    Dim myJID As Integer
    Dim dtd As Date = Date.Today()
    Dim jNo As String
    Dim PONo As String
    Dim chqNo As String
    Dim ttpID As Integer
    Dim actID As Integer
    Dim mainActID As Integer
    Dim undepGp As Boolean
    Dim depTo As Boolean
    Dim depToID As Integer
    Dim DrCrID As Integer
    Dim tAmt As Double
    Dim suppID As Integer
    Dim custID As Integer
    Dim tenID As Integer
    Dim lldID As Integer
    Dim amtpd As Double
    Dim bal As Double
    Dim amtdue As Double
    Dim credits As Double
    Dim pymt As Double
    Dim nameID As Integer
    Dim tblID As Integer
    Dim tblName As String
    Dim clsID As Integer
    Dim pymthID As Integer
    Dim address As String
    Dim memo As String
    Dim cusMsg As String
    Dim billRcd As Boolean
    Dim billed As Boolean
    Dim credit As Boolean
    Dim incVAT As Boolean
    Dim toPrint As Boolean
    Dim unDep As Boolean
    Dim delvd As Boolean
    Dim paid As Boolean
    Dim void As Boolean
    Dim refund As Boolean
    Dim refunded As Boolean
    Dim reconciled As Boolean
    Dim opening As Boolean
    Dim posted As Boolean
    Dim active As Boolean
    Dim FYclose As Boolean
    Dim ConvJID As Integer
    Dim Conv As Boolean
    Dim ExchRate As Double
    Dim linkedTo As Integer
    Dim Curr As Integer

    'BS /PL/Account Posting
    Dim itemID As Integer
    Dim quan As Double
    Dim rate As Double
    Dim amt As Double
    Dim taxID As Integer
    Dim taxAmt As Double
    Dim BSDrCrID As Integer
    Dim PLDrCrID As Integer

    Dim JID As Integer
    Dim desc As String
    Dim jBSID As Integer
    Dim jPLID As Integer
    Dim dated As Date = Date.Today()
    Dim PostDrCrID As Integer
    Dim staffID As Integer
    Dim rtnOwner As Integer
    Dim rtnProperty As Integer
    Dim rtnUnit As Integer

#End Region

#Region "Invoice Commission"

    Dim COriginalAmt As Double = 0.0

    'Journal
    Dim CisNew As Boolean = True
    Dim CmyJID As Integer
    Dim Cdtd As Date = Date.Today()
    Dim CjNo As String = "Ref"
    Dim CPONo As String = ""
    Dim CchqNo As String = ""
    Dim CttpID As Integer
    Dim CactID As Integer
    Dim CundepGp As Boolean = False
    Dim CdepTo As Boolean = True
    Dim CdepToID As Integer = 0
    Dim CDrCrID As Integer
    Dim CtAmt As Double = 0.0
    Dim CsuppID As Integer = 0
    Dim CcustID As Integer = 0
    Dim CtenID As Integer = 0
    Dim ClldID As Integer = 0
    Dim Camtpd As Double = 0.0
    Dim Cbal As Double = 0.0
    Dim Camtdue As Double = 0.0
    Dim Ccredits As Double = 0.0
    Dim Cpymt As Double = 0.0
    Dim CnameID As Integer
    Dim CtblID As Integer = 3
    Dim CtblName As String = "Tenant"
    Dim CclsID As Integer = 1
    Dim CpymthID As Integer
    Dim Caddress As String = ""
    Dim Cmemo As String = ""
    Dim CcusMsg As String = ""
    Dim CbillRcd As Boolean = False
    Dim Cbilled As Boolean = False
    Dim Ccredit As Boolean = False
    Dim CincVAT As Boolean = False
    Dim CtoPrint As Boolean = False
    Dim CunDep As Boolean = False
    Dim Cdelvd As Boolean = True
    Dim Cpaid As Boolean = False
    Dim Cvoid As Boolean = False
    Dim Crefund As Boolean = False
    Dim Crefunded As Boolean = False
    Dim Creconciled As Boolean = False
    Dim Copening As Boolean = False
    Dim Cposted As Boolean = True
    Dim Cactive As Boolean = True
    Dim CFYclose As Boolean = False
    Dim CConvJID As Integer = 0
    Dim CConv As Boolean = False
    Dim CExchRate As Double = 1.0
    Dim CCurr As Integer = 0

    'BS
    Dim CmyBSID As Integer = 0
    Dim CjID As Integer
    Dim CitemID As Integer = 38 'Rental Service
    Dim Cdesc As String = ""
    Dim Cquan As Double = 0.0
    Dim Crate As Double = 0.0
    Dim Camt As Double = 0.0
    Dim CtaxID As Integer = 0
    Dim CtaxAmt As Double
    Dim CItmactID As Integer = 48 'Rental Income

    'ActPost
    Dim CjBSID As Integer
    Dim CjPLID As Integer
    Dim Cdated As Date = Date.Today()
    Dim CPostactID As Integer
    Dim CrtnOwner As Integer
    Dim CrtnUnit As Integer

    Dim InvNewID As Integer
    Dim PayNewID As Integer
    Dim RefNo As String
    Dim InvNo As String

    Dim Link As Integer = 0

#End Region

    ''' <summary>
    ''' Sets reminders as sent by various forms
    ''' </summary>
    ''' <param name="rItem">The title/description of the reminder</param>
    ''' <param name="recID">ID of the record to be opened if user wishes</param>
    ''' <param name="rForm">The form to be opened</param>
    ''' <param name="rDate">The date event occurs</param>
    ''' <param name="rSpan">Duration before event</param>
    ''' <param name="rAction">Reminder Action to take as ID</param>
    ''' <param name="rNew">If New Reminder = 0</param>
    ''' <remarks>Updates both new and existing remiders</remarks>
    Public Sub SetReminder(ByVal rItem As String,
                          ByVal recID As Integer,
                          ByVal rForm As String,
                          ByVal rDate As Date,
                          ByVal rSpan As Integer,
                          ByVal rAction As Integer,
                          ByVal rFreq As Integer,
                          ByVal rRecurring As Boolean,
                          ByVal rNew As Boolean,
                          ByVal rRemB4 As Boolean,
                          ByVal rPostRem As Boolean,
                          ByVal rNoRem As Boolean)

        If rDate.Date() >= Date.Today() Then

            Dim rRow As MainDataSet.RemindersRow

            If rNew = True Then
                rRow = MainMDI.MyDataSet.Reminders.NewRemindersRow
            Else
                MainMDI.RemindersTableAdapter.Fill(MainMDI.MyDataSet.Reminders)
                Dim MyArray As Array = MainMDI.MyDataSet.Reminders.Select("rForm LIKE'" & rForm & "' And rItem LIKE'" & rItem & "' And recID = " & recID)
                Dim mySelRow As MainDataSet.RemindersRow
                Dim myselRemID As Integer = 0

                Dim myselForm As String = ""
                For Each mySelRow In MyArray
                    myselRemID = mySelRow.ReminderID
                    Exit For
                Next
                If myselRemID > 0 Then
                    rRow = MainMDI.MyDataSet.Reminders.FindByReminderID(myselRemID)
                    rRow.BeginEdit()
                Else
                    rNew = True
                    rRow = MainMDI.MyDataSet.Reminders.NewRemindersRow
                End If

            End If

            If rNew = True Then
                rRow.Recurring = rRecurring
            End If
            rRow.Frequency = rFreq
            If rNew = False Then
                If rRow.Recurring = False Then
                    rRow.DueDate = rDate
                End If
            Else
                rRow.DueDate = rDate
            End If

            rRow.rItem = rItem
            rRow.recID = recID
            rRow.rForm = rForm
            rRow.UserNameID = LoggedID

            rRow.rSpan = rSpan
            rRow.rAction = rAction
            rRow.RemindB4 = rRemB4
            rRow.PostRemind = rPostRem
            rRow.PostNoRemind = rNoRem
            rRow.LastUpdated = Date.Now()

            If rNew = True Then
                MainMDI.MyDataSet.Reminders.AddRemindersRow(rRow)
            Else
                rRow.EndEdit()
            End If

            Try

                Dim rowsAffected As Integer = MainMDI.RemindersTableAdapter.Update(MainMDI.MyDataSet.Reminders)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Reminder: " & ex.Message)
            End Try

        End If

    End Sub
    Public Sub Reminders()

        'MainMDI.MainStatusLabel.Text = "Loading Reminders..."

        'Dim msg As String = ""
        'Dim remCount As Integer = 0
        'Dim postCount As Integer = 0
        'Dim postmsg As String = ""

        ''Check the reminders dues
        'For Each myRow As MainDataSet.RemindersRow In MainMDI.MyDataSet.Reminders

        '    If myRow.DueDate <= Date.Today() And myRow.rDismiss = False Then

        '        Dim RemName As String = myRow.rItem
        '        Dim RemID As Integer = myRow.ReminderID
        '        Dim RemUserID As Integer = myRow.UserNameID
        '        Dim RemRecID As Integer = myRow.recID
        '        Dim RemFreqID As Integer = myRow.Frequency
        '        Dim RemDate As Date = myRow.DueDate.Date()
        '        Dim RemRecurr As Boolean = myRow.Recurring

        '        Dim rRemB4 As Boolean = myRow.RemindB4
        '        Dim rPostRem As Boolean = myRow.PostRemind
        '        Dim rNoRem As Boolean = myRow.PostNoRemind

        '        FrmDate = RemDate
        '        ToDate = Date.Today()
        '        Dim nextRemDate As Date

        '        'this will take care for the recurring reminders
        '        If RemRecurr = True Then
        '            If RemFreqID = 1 Then 'Monthly
        '                ToDate = DateAdd(DateInterval.Month, 1, FrmDate)
        '            ElseIf RemFreqID = 2 Then 'Quarterly
        '                ToDate = DateAdd(DateInterval.Quarter, 1, FrmDate)
        '            ElseIf RemFreqID = 3 Then 'Half-Yearly
        '                ToDate = DateAdd(DateInterval.Month, 6, FrmDate)
        '            ElseIf RemFreqID = 4 Then 'Yearly
        '                ToDate = DateAdd(DateInterval.Year, 1, FrmDate)
        '            End If
        '            nextRemDate = ToDate.Date()
        '        End If

        '        If myRow.rAction = 3 Then 'TRANSACTIONS STARTS HERE

        '            If CoPostAutomatedTrns = True Then

        '                Dim myJrow As MainDataSet.JournalRow = MainMDI.MyDataSet.Journal.FindByJournalID(RemRecID)
        '                If Not myJrow Is Nothing Then
        '                    Dim transTypeID As Integer = myJrow.TransTypeID
        '                    Dim TableID As Integer = myJrow.TableID
        '                    Dim nameID As Integer = myJrow.NameID
        '                    JID = myJrow.JournalID

        '                    isNew = True
        '                    myJID = JID
        '                    dtd = Date.Today()
        '                    jNo = ""
        '                    PONo = myJrow.PONo
        '                    chqNo = myJrow.ChequeNo
        '                    ttpID = myJrow.TransTypeID
        '                    actID = myJrow.AccountID
        '                    mainActID = actID
        '                    undepGp = myJrow.UnDepositedGrp
        '                    depTo = myJrow.DepositedTo
        '                    depToID = myJrow.ActDepositedTo
        '                    DrCrID = myJrow.DrCrID
        '                    tAmt = myJrow.TotalAmt
        '                    COriginalAmt = tAmt
        '                    suppID = myJrow.ProviderID
        '                    custID = myJrow.CustomerID
        '                    tenID = myJrow.TenantID
        '                    lldID = myJrow.LandLordID
        '                    amtpd = myJrow.AmountPaid
        '                    bal = myJrow.Balance
        '                    amtdue = myJrow.AmtDue
        '                    credits = myJrow.Credits
        '                    pymt = myJrow.Payment
        '                    nameID = myJrow.NameID
        '                    tblID = myJrow.TableID
        '                    tblName = myJrow.TableName
        '                    clsID = myJrow.ClassID
        '                    pymthID = myJrow.PymtMethodID
        '                    address = myJrow.Address
        '                    memo = myJrow.Memo
        '                    cusMsg = myJrow.CustMsg
        '                    billRcd = myJrow.BillRecd
        '                    billed = myJrow.Billed
        '                    credit = myJrow.Credit
        '                    incVAT = myJrow.InclVAT
        '                    toPrint = myJrow.ToBePrinted
        '                    unDep = myJrow.Undeposited
        '                    delvd = myJrow.Delivered
        '                    paid = myJrow.Paid
        '                    void = myJrow.Void
        '                    refund = myJrow.Refundable
        '                    refunded = myJrow.Refunded
        '                    reconciled = myJrow.Reconciled
        '                    opening = False
        '                    posted = True
        '                    active = True
        '                    FYclose = False
        '                    ConvJID = myJrow.ConvertedJID
        '                    Conv = myJrow.Converted
        '                    ExchRate = myJrow.ExchangeRate
        '                    'linkedTo = myJrow.LinkedToID
        '                    Curr = myJrow.CurrencyID

        '                    tAmt = amtdue

        '                    Penaltychargeable = False
        '                    penaltyDate = Date.Today()

        '                    'If transTypeID = 1 And TableID = 3 Then 'Tenant Invoice

        '                    'Check the letting Details
        '                    '            Dim myletRow As MainDataSet.LettingRow
        '                    '            Dim myletArray As Array = MainMDI.MyDataSet.Letting.Select("TenantID =" & nameID)
        '                    '            For Each myletRow In myletArray

        '                    '                'test
        '                    '                penaltyAnn = myletRow.PenaltyAniversary
        '                    '                Penaltychargeable = True
        '                    '                Dim dated As Date = DateAdd(DateInterval.Month, 1, Date.Today())
        '                    '                penaltyDate = DateSerial(Year(dated), Month(dated), penaltyAnn)

        '                    '                If CheckCalculatedInvoice(FrmDate, ToDate, tenID, JID) = False Then

        '                    '                    If CoShowToAll = False And myRow.UserNameID = LoggedID Then

        '                    '                        If rRemB4 = True Then
        '                    '                            Dim result As DialogResult
        '                    '                            If CoShow = True Then
        '                    '                                result = MessageBox.Show("Automated Transaction ready to post (" & RemName & "). Do you want to post?", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        '                    '                                If result = DialogResult.Yes Then
        '                    '                                    Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                                End If
        '                    '                            Else
        '                    '                                Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                            End If

        '                    '                        ElseIf rPostRem = True Then
        '                    '                            Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                            If CoShow = True Then
        '                    '                                MessageBox.Show("Automated Transaction posted (" & RemName & ")", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        '                    '                            End If
        '                    '                        Else
        '                    '                            Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                        End If

        '                    '                        postCount += 1
        '                    '                        remCount += 1
        '                    '                        msg &= remCount & ".  " & RemName & vbCr
        '                    '                        Call ListReminder(remCount & ".  " & RemName)

        '                    '                    ElseIf CoShowToAll = True Then

        '                    '                        If rRemB4 = True Then
        '                    '                            Dim result As DialogResult
        '                    '                            If CoShow = True Then
        '                    '                                result = MessageBox.Show("Automated Transaction ready to post (" & RemName & "). Do you want to post?", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        '                    '                                If result = DialogResult.Yes Then
        '                    '                                    Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                                End If
        '                    '                            Else
        '                    '                                Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                            End If

        '                    '                        ElseIf rPostRem = True Then
        '                    '                            Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                            If CoShow = True Then
        '                    '                                MessageBox.Show("Automated Transaction posted (" & RemName & ")", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        '                    '                            End If
        '                    '                        Else
        '                    '                            Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                        End If

        '                    '                        postCount += 1
        '                    '                        remCount += 1
        '                    '                        msg &= remCount & ".  " & RemName & vbCr
        '                    '                        Call ListReminder(remCount & ".  " & RemName)

        '                    '                    End If

        '                    '                End If

        '                    '                If CoShowToAll = False And myRow.UserNameID = LoggedID Then
        '                    '                    If RemRecurr = True Then
        '                    '                        Call UpdateReminders(RemID, nextRemDate)
        '                    '                    End If
        '                    '                ElseIf CoShowToAll = True Then
        '                    '                    If RemRecurr = True Then
        '                    '                        Call UpdateReminders(RemID, nextRemDate)
        '                    '                    End If
        '                    '                End If

        '                    '                Exit For
        '                    '            Next

        '                    '        Else 'other Transactions

        '                    '            If CoShowToAll = False And myRow.UserNameID = LoggedID Then

        '                    '                If rRemB4 = True Then
        '                    '                    Dim result As DialogResult
        '                    '                    If CoShow = True Then
        '                    '                        result = MessageBox.Show("Automated Transaction ready to post (" & RemName & "). Do you want to post?", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        '                    '                        If result = DialogResult.Yes Then
        '                    '                            Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                        End If
        '                    '                    Else
        '                    '                        Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                    End If

        '                    '                ElseIf rPostRem = True Then
        '                    '                    Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                    If CoShow = True Then
        '                    '                        MessageBox.Show("Automated Transaction posted (" & RemName & ")", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        '                    '                    End If
        '                    '                Else
        '                    '                    Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                End If

        '                    '                postCount += 1
        '                    '                remCount += 1
        '                    '                msg &= remCount & ".  " & RemName & vbCr
        '                    '                Call ListReminder(remCount & ".  " & RemName)
        '                    '                If RemRecurr = True Then
        '                    '                    Call UpdateReminders(RemID, nextRemDate)
        '                    '                End If
        '                    '            ElseIf CoShowToAll = True Then

        '                    '                If rRemB4 = True Then
        '                    '                    Dim result As DialogResult
        '                    '                    If CoShow = True Then
        '                    '                        result = MessageBox.Show("Automated Transaction ready to post (" & RemName & "). Do you want to post?", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        '                    '                        If result = DialogResult.Yes Then
        '                    '                            Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                        End If
        '                    '                    Else
        '                    '                        Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                    End If

        '                    '                ElseIf rPostRem = True Then
        '                    '                    Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                    If CoShow = True Then
        '                    '                        MessageBox.Show("Automated Transaction posted (" & RemName & ")", "Automated Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
        '                    '                    End If
        '                    '                Else
        '                    '                    Call PostMemorisedTrans() 'Post the Teransaction
        '                    '                End If

        '                    '                postCount += 1
        '                    '                remCount += 1
        '                    '                msg &= remCount & ".  " & RemName & vbCr
        '                    '                Call ListReminder(remCount & ".  " & RemName)
        '                    '                If RemRecurr = True Then
        '                    '                    Call UpdateReminders(RemID, nextRemDate)
        '                    '                End If
        '                    '            End If

        '                    '        End If

        '                    '    End If

        '                    'End If
        '                    'TRANSACTIONS STARTS HERE

        '                Else 'OTHER REMINDERS
        '                    If CoShowToAll = False And myRow.UserNameID = LoggedID Then
        '                        remCount += 1
        '                        msg &= remCount & ".  " & RemName & vbCr
        '                        Call ListReminder(remCount & ".  " & RemName)
        '                        If RemRecurr = True Then
        '                            Call UpdateReminders(RemID, nextRemDate)
        '                        End If
        '                    ElseIf CoShowToAll = True Then
        '                        remCount += 1
        '                        msg &= remCount & ".  " & RemName & vbCr
        '                        Call ListReminder(remCount & ".  " & RemName)
        '                        If RemRecurr = True Then
        '                            Call UpdateReminders(RemID, nextRemDate)
        '                        End If
        '                    End If

        '                End If

        '            End If

        'Next


        'If postCount > 0 Then
        '    'Dim rems As String = ""
        '    'If postCount = 1 Then rems = postCount & " Transaction has been Posted;" Else rems = postCount & " Transactions has been posted;"
        '    'MessageBox.Show(rems, "Transactions Due", MessageBoxButtons.OK)
        'End If

        'If remCount > 0 Then

        '    If CoShowToAll = True Then
        '        ReminderFilter = "rDismiss = False and DueDate <='" & Date.Today() & "'"
        '    Else
        '        ReminderFilter = "rDismiss = False and UserNameID =" & LoggedID & " and DueDate <='" & Date.Today() & "'"
        '    End If

        '    Dim rems As String = ""
        '    If remCount = 1 Then rems = remCount & " Reminder is due;" Else rems = remCount & " Reminders are due;"
        '    Dim result As DialogResult

        '    If CoShow = True Then

        '        result = MessageBox.Show(msg, rems, MessageBoxButtons.OKCancel, MessageBoxIcon.Information)

        '        If result = DialogResult.OK Then

        '            'Open the list of the reminders due
        '            RemindersList.Close()
        '            With RemindersList
        '                .Text = " Reminders Due"
        '                If CoShowToAll = True Then
        '                    .RemindersBindingSource.Filter = ReminderFilter
        '                Else
        '                    .RemindersBindingSource.Filter = ReminderFilter
        '                End If

        '            End With

        '            Call OpenChildForm(RemindersList)

        '        End If

        '    End If

        'End If


    End Sub

    Private Sub UpdateReminders(ByVal RemID As Integer, ByVal NextDate As Date)

        Dim MyRow As MainDataSet.RemindersRow = MainMDI.MyDataSet.Reminders.FindByReminderID(RemID)
        If Not MyRow Is Nothing Then
            With MyRow
                .BeginEdit()
                .DueDate = NextDate.Date()
                .EndEdit()
            End With
            MainMDI.RemindersTableAdapter.Update(MainMDI.MyDataSet.Reminders)
        End If

    End Sub

    Private Sub PostMemorisedTrans()

        'Try

        '    nameID = tenID
        '    If tenID > 0 Then
        '        Call GetOwner(tenID)
        '    End If

        '    Call AssignTransType(ttpID)

        '    Call SaveJournal(isNew, myJID, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, DrCrID, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, linkedTo, Curr, rtnOwner, rtnProperty, rtnUnit, 0.0, 0.0, 0.0, FrmDate, ToDate, False, False, False, penaltyDate, Penaltychargeable, False)

        '    Dim m_TypedDataSet As New TypedDataset
        '    m_TypedDataSet = New TypedDataset
        '    myJID = m_TypedDataSet.GetJournalNewID

        '    jNo = TransactionSerialGen(myJID, ttpID)
        '    jBSID = 0
        '    jPLID = 0
        '    amt = tAmt

        '    'Post main Journal
        '    Call SaveActPosting(isNew, myJID, memo, jBSID, jPLID, jNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '    Call BSSave(JID, myJID, ttpID, jNo, FrmDate.Date(), ToDate.Date())
        '    Call PLSave(JID, myJID, jNo)


        'Catch ex As Exception
        '    MessageBox.Show("Problem occured while trying to post the transaction: " & ex.Message, "Transaction Posting!")
        'End Try

    End Sub

    Private Sub BSSave(ByVal JID As Integer, ByVal PassedJID As Integer, ByVal TransTyp As Integer, ByVal JNo As String, ByVal date1 As Date, ByVal date2 As Date)


        'MainMDI.JournalBSTableAdapter.Fill(MainMDI.MyDataSet.JournalBS)
        'Dim MyBSRow As MainDataSet.JournalBSRow
        'Dim MyBSArray As Array = MainMDI.MyDataSet.JournalBS.Select("JournalID = " & JID)

        ''loop them in the table records
        'For Each MyBSRow In MyBSArray

        '    SCbsItemID = 0
        '    SCbsRate = 0.0
        '    SCbsAmount = 0.0
        '    SCbsTaxID = 1
        '    SCbsTaxAmt = 0.0
        '    SCbsAccountID = 0

        '    Dim SCItmType As Integer = 0

        '    With MyBSRow

        '        itemID = .ItemID
        '        desc = .Description
        '        quan = .Quan
        '        rate = .Rate
        '        amt = .Amount
        '        taxID = .TaxID
        '        taxAmt = .TaxAmt
        '        actID = .AccountID
        '        DrCrID = .DrCrID

        '    End With

        '    SCItmType = GetItemType(itemID)

        '    JournItmTyp = 0
        '    JournItmStockInH = 0
        '    JournItmStockInTrs = 0

        '    JournItmCOGS = 0
        '    JournItmIncome = 0
        '    JournItmCost = 0.0

        '    Dim MyItemName As String = ""
        '    Dim Cost As Double = 0.0

        '    Dim myItem As MainDataSet.ItemsRow 'Items row
        '    myItem = MainMDI.MyDataSet.Items.FindByItemID(itemID) 'Find the row

        '    If Not myItem Is Nothing Then

        '        'Get the required Variables from the items table
        '        JournItmTyp = myItem.ItemTypeID

        '        JournItmStockInH = myItem.StockInHandID
        '        JournItmStockInTrs = myItem.StockInTransID

        '        JournItmCOGS = myItem.COGSAcID
        '        JournItmIncome = myItem.IncAcID
        '        MyItemName = myItem.ItemName
        '        Cost = myItem.Cost

        '    End If

        '    JournItmCost = Cost * quan 'Calculate total cost

        '    'Save BS
        '    Call SaveJournalBS(isNew, 0, myJID, itemID, desc, quan, rate, amt, taxID, taxAmt, actID, DrCrID, reconciled, date1, date2)

        '    If SCItmType = 4 Then 'Service item

        '        SCbsItemID = itemID
        '        SCbsRate = rate
        '        SCbsAmount = amt
        '        SCbsTaxID = taxID
        '        SCbsTaxAmt = taxAmt
        '        SCbsAccountID = actID


        '    End If

        '    Dim m_TypedDataSet As New TypedDataset
        '    m_TypedDataSet = New TypedDataset
        '    jBSID = m_TypedDataSet.GetBSNewID
        '    jPLID = 0

        '    'Posting

        '    Select Case ttpID

        '        Case 1, 8  'Invoice(1)/Cash Sale(8)

        '            If JournItmTyp = 1 Or JournItmTyp = 3 Then '1:Servic; 3:Non-Stock; 

        '                'Posting for Item's Income Account
        '                actID = JournItmIncome 'Income ac
        '                DrCrID = 2 'Credit Income Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                'Other Posting takes place in stock Update Procedure

        '            End If

        '            If JournItmTyp = 4 And ttpID <> 1 Then '4: Other Charge

        '                'Posting for Item's Income Account
        '                actID = JournItmIncome 'Income ac
        '                DrCrID = 2 'Credit Income Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '            End If

        '            If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount and Payments
        '                'Posting for the Main Account
        '                actID = JournItmIncome 'Ac Recievable
        '                DrCrID = 2 'Cr Ac Recievable/Bank

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                'Posting for Item's Expense Account/Bank Act for Payments
        '                actID = JournItmIncome 'Expense ac
        '                DrCrID = 1 'Debit Expense Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '            End If



        '            If JournItmTyp = 7 Then 'Group Items

        '                'Dim ItemID As Integer = BSCloneArray(bsr, 2)
        '                MainMDI.ItemGroupTableAdapter.Fill(MainMDI.MyDataSet.ItemGroup)
        '                Dim MyGrpRow As MainDataSet.ItemGroupRow
        '                Dim GrpArray As Array = MainMDI.MyDataSet.ItemGroup.Select("GroupID = " & itemID)
        '                For Each MyGrpRow In GrpArray

        '                    Dim grpAmt As Double = 0.0
        '                    Dim grpTAmt As Double = 0.0
        '                    Dim ItmInGrpID As Integer = MyGrpRow.itemInGroupID

        '                    'Get the Item of the Item in the Group
        '                    Dim ItmIngrpRow As MainDataSet.ItemsRow
        '                    ItmIngrpRow = MainMDI.MyDataSet.Items.FindByItemID(ItmInGrpID)
        '                    Dim ItmTypInGrp As Integer = ItmIngrpRow.ItemTypeID
        '                    Dim grpItemName As String = ItmIngrpRow.ItemName

        '                    Dim grpQuan As Double = MyGrpRow.Quantity
        '                    Dim grpRate As Double = ItmIngrpRow.SalePrice
        '                    Dim grpTaxID As Integer = MyGrpRow.Tax
        '                    Dim grpTaxRate As Double = 0.0 '% value
        '                    Dim grpIncActID As Integer = ItmIngrpRow.IncAcID

        '                    'Get the tax Rates
        '                    Dim grpTaxRow As MainDataSet.TaxCodeRow
        '                    grpTaxRow = MainMDI.MyDataSet.TaxCode.FindByTaxID(grpTaxID)
        '                    Dim grpTRate As Double = grpTaxRow.Rate
        '                    If grpTRate = 0 Then
        '                        grpTaxRate = 0.0
        '                    Else
        '                        grpTaxRate = grpTRate / 100
        '                    End If

        '                    grpAmt = grpRate * grpQuan
        '                    grpTAmt = grpAmt * grpTaxRate

        '                    Select Case ItmTypInGrp

        '                        Case 1, 3 '1:Service; 3: Non-Stock

        '                            'Post the BS Item

        '                            'Posting for Item's Income Account
        '                            actID = grpIncActID 'Income ac
        '                            amt = grpAmt
        '                            DrCrID = 2 'Credit Income Ac

        '                            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)


        '                            'Post the Tax Item

        '                        Case 2 'Stock

        '                            'Update item Stock

        '                            Dim ItID As Integer = ItmInGrpID
        '                            Dim Qn As Double = grpQuan
        '                            Dim Rt As Double = grpRate
        '                            Dim dtd As Date = Date.Today()

        '                            Dim PreVal As Double = 0
        '                            'If Not PrevDrCrMemoUnits Is Nothing Then PreVal = PrevDrCrMemoUnits(bsr)

        '                            Call ItemsValuation(ItID, Qn, Rt, ttpID, isNew, jBSID, dtd, myJID, 0, 0, PreVal, desc, rtnOwner, rtnUnit)


        '                    End Select

        '                    'Post the Tax Item
        '                    DrCrID = 2 'Credit Tax control A/C
        '                    desc = grpItemName & ": output tax on : " & grpAmt
        '                    actID = 1
        '                    amt = grpTAmt
        '                    If grpTAmt > 0 Then

        '                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                    End If

        '                Next

        '            End If

        '        Case 11  'Credit Memo


        '            If JournItmTyp = 1 Or JournItmTyp = 3 Then '1:Servic; 3:Non-Stock; 

        '                'Posting for Item's Income Account
        '                actID = JournItmIncome 'Income ac
        '                DrCrID = 1 'Debit Income Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                'Other Posting takes place in stock Update Procedure

        '            End If

        '            'If JournItmTyp = 4 Then '4: Other Charge

        '            '    'Posting for Item's Income Account
        '            '    actID = JournItmIncome 'Income ac
        '            '    DrCrID = 1 'Debit Income Ac

        '            '    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '            'End If


        '            If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount

        '                'Posting for the Main Account
        '                actID = JournItmIncome 'Ac Recievable
        '                DrCrID = 1 'Debit Ac Recievable/Bank

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                'Posting for Item's Expense Account/Bank Act for Payments
        '                actID = JournItmIncome 'Expense ac
        '                DrCrID = 2 'Credit Expense Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '            End If


        '            If JournItmTyp = 7 Then 'Group Items

        '                MainMDI.ItemGroupTableAdapter.Fill(MainMDI.MyDataSet.ItemGroup)
        '                Dim MyGrpRow As MainDataSet.ItemGroupRow
        '                Dim GrpArray As Array = MainMDI.MyDataSet.ItemGroup.Select("GroupID = " & itemID)
        '                For Each MyGrpRow In GrpArray

        '                    Dim grpAmt As Double = 0.0
        '                    Dim grpTAmt As Double = 0.0
        '                    Dim ItmInGrpID As Integer = MyGrpRow.itemInGroupID

        '                    'Get the Item of the Item in the Group
        '                    Dim ItmIngrpRow As MainDataSet.ItemsRow
        '                    ItmIngrpRow = MainMDI.MyDataSet.Items.FindByItemID(ItmInGrpID)
        '                    Dim ItmTypInGrp As Integer = ItmIngrpRow.ItemTypeID
        '                    Dim grpItemName As String = ItmIngrpRow.ItemName

        '                    Dim grpQuan As Double = MyGrpRow.Quantity
        '                    Dim grpRate As Double = ItmIngrpRow.SalePrice
        '                    Dim grpTaxID As Integer = MyGrpRow.Tax
        '                    Dim grpTaxRate As Double = 0.0 '% value
        '                    Dim grpIncActID As Integer = ItmIngrpRow.IncAcID

        '                    'Get the tax Rates
        '                    Dim grpTaxRow As MainDataSet.TaxCodeRow
        '                    grpTaxRow = MainMDI.MyDataSet.TaxCode.FindByTaxID(grpTaxID)
        '                    Dim grpTRate As Double = grpTaxRow.Rate
        '                    If grpTRate = 0 Then
        '                        grpTaxRate = 0.0
        '                    Else
        '                        grpTaxRate = grpTRate / 100
        '                    End If

        '                    grpAmt = grpRate * grpQuan
        '                    grpTAmt = grpAmt * grpTaxRate

        '                    Select Case ItmTypInGrp

        '                        Case 1, 3 '1:Service; 3: Non-Stock

        '                            'Post the BS Item

        '                            'Posting for Item's Income Account
        '                            actID = grpIncActID 'Income ac
        '                            amt = grpAmt
        '                            DrCrID = 1 'Debit Income Ac

        '                            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                            'Post the Tax Item

        '                        Case 2 'Stock

        '                            'Posting for Item's Income Account
        '                            actID = grpIncActID 'Income ac
        '                            amt = grpAmt
        '                            DrCrID = 1 'Debit Income Ac

        '                            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                            'Update item Stock

        '                            Dim ItID As Integer = ItmInGrpID
        '                            Dim Qn As Double = grpQuan
        '                            Dim Rt As Double = grpRate
        '                            'Dim dtd As Date = Date.Today()


        '                            Dim PreVal As Double = 0

        '                            Call ItemsValuation(ItID, Qn, Rt, ttpID, isNew, jBSID, dtd, myJID, 0, 0, PreVal, desc, rtnOwner, rtnUnit)

        '                    End Select

        '                    'Post the Tax Item
        '                    DrCrID = 1 'Debit Tax control A/C
        '                    desc = grpItemName & ": output tax on : " & grpAmt
        '                    actID = 1
        '                    amt = grpTAmt
        '                    If grpTAmt > 0 Then

        '                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                    End If

        '                Next

        '            End If


        '            If JournItmTyp = 2 Then 'Stock-Part

        '                'Posting for Item's Income Account
        '                actID = JournItmIncome 'Income ac
        '                DrCrID = 1 'Debit Income Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '            End If

        '            ''SUPPLIER
        '        Case 2, 6, 14  'PO, Bill, Item Receipt, Cash Purchases

        '            If JournItmTyp = 1 Then 'Service

        '            ElseIf JournItmTyp = 2 Then 'Stock-Part

        '                If Delivered = True Then

        '                    'Stock Account details
        '                    actID = JournItmStockInH 'Stock in Hand ac
        '                    DrCrID = 1 'Debit Stock in Hand Ac

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                Else

        '                    'Stock Account details
        '                    actID = JournItmStockInTrs 'Stock in Transit ac
        '                    DrCrID = 1 'Debit Stock in Transit Ac

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)


        '                End If

        '            End If

        '        Case 12  'Debit Note 

        '            If JournItmTyp = 1 Then 'Service

        '            ElseIf JournItmTyp = 2 Then 'Stock-Part

        '                'Check the delivery Notification
        '                If Delivered = True Then

        '                    'Stock Account details
        '                    actID = JournItmStockInH 'Stock In hand Account
        '                    DrCrID = 2 'Credit Stock in hand Ac

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                Else 'Not Delivered

        '                    'Stock Account details
        '                    actID = JournItmStockInTrs 'Stock in transit Account
        '                    DrCrID = 2 'Credit Stock in Trasnit Ac

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                End If

        '            End If

        '        Case 21  'Cheque

        '            If JournItmTyp = 1 Then 'Service

        '                'Posting for Item's Income Account
        '                actID = JournItmIncome 'Income ac
        '                DrCrID = 1 'Debit Income Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '            ElseIf JournItmTyp = 2 Then 'Stock-Part

        '                'Stock Account details
        '                actID = JournItmStockInH 'Stock ac
        '                DrCrID = 1 'Debit Stock Ac

        '                Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '            End If

        '    End Select

        '    'posting the TAX
        '    If taxID > 0 And taxAmt > 0 Then

        '        actID = 1 'the TaxControl Account
        '        If tblID = 1 Or tblID = 3 Then '1; Customer, 3; Tenant
        '            desc = MyItemName & "; output tax on : " & amt
        '        ElseIf tblID = 2 Then
        '            desc = MyItemName & "; Input tax on : " & amt
        '        Else
        '            desc = MyItemName & "; Tax on : " & amt
        '        End If

        '        Select Case ttpID

        '            Case 1, 8, 12 'Invoice, Cash Sale, Debit Memo

        '                If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount
        '                    DrCrID = 1 'Debit Tax control A/C

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, 2, taxAmt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, taxAmt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                ElseIf JournItmTyp = 1 Or JournItmTyp = 2 Or JournItmTyp = 3 Or JournItmTyp = 4 Then

        '                    DrCrID = 2 'Credit Tax control A/C
        '                    If ttpID <> 1 Then
        '                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, taxAmt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)
        '                    End If

        '                End If

        '            Case 2, 6, 11, 14 'PO, item Receipt, Credit Memo,Cash Purchase
        '                If JournItmTyp = 5 Or JournItmTyp = 6 Then 'Discount
        '                    DrCrID = 2 'Credit Tax control A/C

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, 1, taxAmt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, taxAmt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                ElseIf JournItmTyp = 1 Or JournItmTyp = 2 Or JournItmTyp = 3 Or JournItmTyp = 4 Then
        '                    DrCrID = 1 'Debit Tax control A/C

        '                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, taxAmt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '                End If

        '        End Select

        '    End If

        '    If SCItmType = 4 And ttpID = 1 Then

        '    End If

        '    'Create Service Charge
        '    If SCItmType = 4 And SCbsAmount > 0 Then
        '        Call CreateServiceCharge(myJID, SCbsAmount, SCbsRate, SCbsAccountID)
        '    End If

        'Next

    End Sub

    Private Sub PLSave(ByVal JID As Integer, ByVal PassedJID As Integer, ByVal JNo As String)

        'MainMDI.JournalPLTableAdapter.Fill(MainMDI.MyDataSet.JournalPL)
        'Dim MyPLRow As MainDataSet.JournalPLRow
        'Dim MyPLArray As Array = MainMDI.MyDataSet.JournalPL.Select("JournalID = " & JID)

        ''loop them in the table records
        'For Each MyPLRow In MyPLArray

        '    Dim TaxAmt As Double

        '    Call SaveJournalPL(isNew, myJID, JID, desc, amt, taxID, TaxAmt, actID, DrCrID, reconciled)

        '    Dim m_TypedDataSet As New TypedDataset
        '    m_TypedDataSet = New TypedDataset
        '    jPLID = m_TypedDataSet.GetPLNewID
        '    jBSID = 0

        '    Select Case ttpID
        '        Case 12
        '            DrCrID = 2 'Credit Expense
        '        Case Else
        '            DrCrID = 1 'Debit Expense
        '    End Select


        '    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, amt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)


        '    If taxID > 0 And TaxAmt > 0 Then

        '        actID = 1 'the TaxControl Account
        '        If tblID = 1 Or tblID = 3 Then '1; Customer, 3; Tenant
        '            desc = "Memo for tax: output tax on : " & amt
        '        ElseIf JournTableID = 2 Then
        '            desc = "Memo for tax : Input tax on : " & amt
        '        Else
        '            desc = "Memo for Tax on : " & amt
        '        End If

        '        Select Case ttpID

        '            Case 12
        '                DrCrID = 2 'Credit Expense
        '            Case Else
        '                DrCrID = 1 'Debit Expense
        '        End Select

        '        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, JNo, dtd, ttpID, actID, DrCrID, TaxAmt, posted, False, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, rtnOwner, rtnProperty, rtnUnit)

        '    End If

        'Next

    End Sub

#Region "Create Service Charge"

    Dim SCbsItemID As Integer = 0
    Dim SCbsRate As Double = 0.0
    Dim SCbsAmount As Double = 0.0
    Dim SCbsTaxID As Integer = 1
    Dim SCbsTaxAmt As Double = 0.0
    Dim SCbsAccountID As Integer = 0

    'Private Sub CreateServiceCharge(ByVal rltID As Integer, ByVal SCAmt As Double, ByVal SCRate As Double, ByVal SCActID As Integer)

    '    Dim scDesc As String = "Invoice for Service Charge"

    '    Try

    '        Call SaveJournal(isNew, 0, Date.Today(), jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, SCAmt, suppID, custID, tenID, lldID, 0.0, bal, SCAmt, credits, pymt, nameID, tblID, tblName, clsID, pymthID, address, scDesc, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, linkedTo, Curr, 0, rtnProperty, rtnUnit, 0.0, 0.0, 0.0, FrmDate, ToDate, True, False, False, penaltyDate, True, True)
    '        Dim m_TypedDataSet As New TypedDataset
    '        m_TypedDataSet = New TypedDataset

    '        Dim SCmyJID As Integer = m_TypedDataSet.GetJournalNewID

    '        jNo = TransactionSerialGen(SCmyJID, 1)
    '        jBSID = 0
    '        jPLID = 0
    '        InvNo = jNo

    '        'Post Main
    '        Call SaveActPosting(isNew, SCmyJID, scDesc, 0, 0, jNo, dtd, ttpID, actID, 1, SCAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, 0, rtnProperty, rtnUnit)

    '        'Save Details
    '        SaveJournalBS(isNew, 0, SCmyJID, SCbsItemID, scDesc, 0, SCRate, SCAmt, 1, 0.0, SCActID, 2, reconciled, FrmDate.Date(), ToDate.Date())
    '        Dim SCjBSID As Integer = m_TypedDataSet.GetBSNewID

    '        'Post Details
    '        Call SaveActPosting(isNew, SCmyJID, scDesc, SCjBSID, 0, jNo, dtd, ttpID, SCActID, 2, SCAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, 0, rtnProperty, rtnUnit)

    '    Catch ex As Exception
    '        MessageBox.Show("Error Creating Service Charge : " & ex.Message)
    '    End Try


    'End Sub

#End Region


    Private Sub AssignTransType(ByVal TrnsTyp As Integer)

        Select Case TrnsTyp

            Case 1 'Invoice/Demand Notes

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                DrCrID = 1
                jNo = "Inv "

            Case 2 'Purchase Orders

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                DrCrID = 2
                jNo = "PO "

            Case 4 'Bills

                OperationID = 1 'Add

                'Assign Values
                _Posting = False 'Account Posting
                _ClosedFY = False 'Closed FY
                DrCrID = 2
                jNo = "Bill "

            Case 6 'Item Receipt

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                DrCrID = 2
                jNo = "Rcp "

            Case 21 'Cheque

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                DrCrID = 2
                jNo = "Chq "

        End Select

    End Sub


    Private Sub CheckSubAgent(ByVal SAmyUnitID As Integer)

        'MySubAgentCollComm = 0.0
        'MySubAgentMngtComm = 0.0

        'Try
        '    MainMDI.UnitTableAdapter.Fill(MainMDI.MyDataSet.Unit)
        '    Dim myRow As MainDataSet.UnitRow
        '    myRow = MainMDI.MyDataSet.Unit.FindByUnitID(SAmyUnitID)
        '    If Not myRow Is Nothing Then
        '        If myRow.BusinessBroughtByAgent = True Then
        '            If myRow.SplitCommisions = True Then
        '                MySubAgentID = myRow.AgentID
        '                MySubAgentCollComm = myRow.CollectionComm
        '                MySubAgentMngtComm = myRow.ManagementComm

        '            End If
        '        End If

        '    End If
        'Catch ex As Exception
        '    MessageBox.Show(ex.Message & "Error", "Error")
        'End Try

    End Sub

    'Private Sub InvoiceAgency() 'Management Fee

    '    'Agency
    '    If MyAgencyTyp = True Then
    '        Dim valamt As Double = COriginalAmt * MyAgency / 100
    '        Dim txtAmt As New TextBox
    '        txtAmt.Text = valamt
    '        FormatMe(txtAmt)
    '        CtAmt = txtAmt.Text
    '    Else
    '        CtAmt = MyAgency
    '    End If

    '    'This Invoice for Agency fee
    '    'CtenID = 
    '    CactID = mainActID
    '    ClldID = MyOwnerID
    '    CjNo = "Inv "
    '    CttpID = 1
    '    CtblID = 4

    '    'CtAmt = MyAgency

    '    CnameID = ClldID

    '    Caddress = address
    '    Cmemo = "Invoice for Management Commission"
    '    Cdesc = Cmemo

    '    CtblName = "Landlord"


    '    CItmactID = 50 'Agency Account

    '    CcusMsg = "Rental"
    '    Cquan = 1
    '    Crate = CtAmt
    '    Camt = CtAmt
    '    Camtdue = CtAmt

    '    Cpaid = False
    '    CExchRate = ExRate
    '    CCurr = FCurrencyID

    '    Call SaveJournal(CisNew, 0, Cdtd, CjNo, CPONo, CchqNo, CttpID, CactID, CundepGp, CdepTo, CdepToID, 1, CtAmt, CsuppID, CcustID, CtenID, ClldID, Camtpd, Cbal, Camtdue, Ccredits, Cpymt, CnameID, CtblID, CtblName, CclsID, CpymthID, Caddress, Cmemo, CcusMsg, CbillRcd, Cbilled, Ccredit, CincVAT, CtoPrint, CunDep, Cdelvd, Cpaid, Cvoid, Crefund, Crefunded, Creconciled, Copening, Cposted, Cactive, CFYclose, CConvJID, CConv, CExchRate, myJID, CCurr, 0, rtnProperty, rtnUnit, 0.0, 0.0, 0.0, Date.Today(), Date.Today(), False, False)
    '    Dim m_TypedDataSet As New TypedDataset
    '    m_TypedDataSet = New TypedDataset
    '    CmyJID = m_TypedDataSet.GetJournalNewID
    '    'MyInvID = myJID
    '    'Call RefNoGen(CmyJID, CjNo)
    '    CjNo = TransactionSerialGen(CmyJID, 1)
    '    'Call linkMain(myJID, CmyJID)
    '    CjBSID = 0
    '    CjPLID = 0
    '    InvNo = CjNo

    '    'Post Main
    '    Call SaveActPosting(CisNew, CmyJID, Cdesc, CjBSID, CjPLID, CjNo, Cdated, CttpID, CactID, 1, CtAmt, Cposted, CFYclose, CnameID, CtblID, CtblName, LoginStaffID, Creconciled, CExchRate, CCurr, 0, MyPropertyID, MyUnitID)

    '    'Save Details
    '    SaveJournalBS(CisNew, 0, CmyJID, CitemID, Cdesc, Cquan, Crate, Camt, 1, 0.0, CItmactID, 2, Creconciled, Date.Today(), Date.Today())
    '    CjBSID = m_TypedDataSet.GetBSNewID

    '    'Post Details
    '    Call SaveActPosting(CisNew, CmyJID, Cdesc, CjBSID, CjPLID, CjNo, Cdated, CttpID, CItmactID, 2, CtAmt, Cposted, CFYclose, CnameID, CtblID, CtblName, LoginStaffID, Creconciled, CExchRate, CCurr, 0, MyPropertyID, MyUnitID)

    '    Call CheckSubAgent(MyUnitID)
    '    'Bill the Sub Agent management commission
    '    If MySubAgentMngtComm > 0 Then
    '        Call BillSubAgent(CtAmt, MySubAgentMngtComm, "Bill for Sub-Agent Management Commission", 53, MySubAgentID)
    '    End If

    'End Sub

    Private Sub BillAgencyCommission(ByVal bAmt As Double, ByVal bMemo As String, ByVal bExpAct As Integer)

        ''Agenc
        ''This Bill for Agency fee
        ''CtenID = 
        'ClldID = MyOwnerID
        'CjNo = "bill "
        'CttpID = 4
        'CtblID = 4
        'CactID = 21 'Account Payable

        'CnameID = ClldID

        'Caddress = address
        'Cmemo = bMemo
        'Cdesc = bMemo

        'CtblName = "Landlord"

        'CItmactID = bExpAct 'Expense Account

        'CcusMsg = "Rental"
        'Cquan = 1
        'Crate = bAmt
        'Camt = bAmt
        'Camtdue = bAmt

        'Cpaid = False
        'CExchRate = ExRate
        'CCurr = FCurrencyID

        'Call SaveJournal(CisNew, 0, Cdtd, CjNo, CPONo, CchqNo, CttpID, CactID, CundepGp, CdepTo, CdepToID, 1, Camt, CsuppID, CcustID, CtenID, ClldID, Camtpd, Cbal, Camtdue, Ccredits, Cpymt, CnameID, CtblID, CtblName, CclsID, CpymthID, Caddress, Cmemo, CcusMsg, CbillRcd, Cbilled, Ccredit, CincVAT, CtoPrint, CunDep, Cdelvd, Cpaid, Cvoid, Crefund, Crefunded, Creconciled, Copening, Cposted, Cactive, CFYclose, CConvJID, CConv, CExchRate, myJID, CCurr, MyOwnerID, MyPropertyID, MyUnitID, 0.0, 0.0, 0.0, Date.Today(), Date.Today(), False, False, False, Date.Today(), False, False)
        'Dim m_TypedDataSet As New TypedDataset
        'm_TypedDataSet = New TypedDataset
        'CmyJID = m_TypedDataSet.GetJournalNewID
        ''MyInvID = myJID
        ''Call RefNoGen(CmyJID, CjNo)
        'CjNo = TransactionSerialGen(CmyJID, 4)
        ''Call linkMain(myJID, CmyJID)

        'CjBSID = 0
        'CjPLID = 0
        'InvNo = CjNo

        ''Post Main
        'Call SaveActPosting(CisNew, CmyJID, Cdesc, CjBSID, CjPLID, CjNo, Cdtd, CttpID, CactID, 2, Camt, Cposted, CFYclose, CnameID, CtblID, CtblName, LoginStaffID, Creconciled, CExchRate, CCurr, MyOwnerID, MyPropertyID, MyUnitID)

        ''Save Details
        'SaveJournalPL(CisNew, 0, CmyJID, Cdesc, Camt, CtaxID, taxAmt, CItmactID, 2, Creconciled)
        'CjPLID = m_TypedDataSet.GetPLNewID

        ''Post Details
        'Call SaveActPosting(CisNew, CmyJID, Cdesc, CjBSID, CjPLID, CjNo, Cdtd, CttpID, CItmactID, 1, Camt, Cposted, CFYclose, CnameID, CtblID, CtblName, LoginStaffID, Creconciled, CExchRate, CCurr, MyOwnerID, MyPropertyID, MyUnitID)

    End Sub

    Private Sub GetOwner(ByVal TenID As Integer)

        'rtnProperty = 0
        'rtnUnit = 0
        'rtnOwner = 0

        'MyCommTyp = False
        'MyAgencyTyp = False
        'MyLatePenTyp = False
        'MyCommission = 0.0
        'MyAgency = 0.0
        'MyLatePenalty = 0.0

        'MainMDI.LettingTableAdapter.Fill(MainMDI.MyDataSet.Letting)
        'Dim MyRow As MainDataSet.LettingRow
        'Dim MyArray As Array = MainMDI.MyDataSet.Letting.Select("TenantID =" & TenID)
        'If MyArray.Length > 0 Then

        '    For Each MyRow In MyArray
        '        MyCommTyp = MyRow.CommissionChk
        '        MyLatePenTyp = MyRow.LatePymtIntChk
        '        MyCommission = MyRow.Commission
        '        MyLatePenalty = MyRow.LatePymtInt
        '    Next

        'End If

        'MainMDI.TenantTableAdapter.Fill(MainMDI.MyDataSet.Tenant)
        'Dim MyTRow As MainDataSet.TenantRow
        'MyTRow = MainMDI.MyDataSet.Tenant.FindByTenantID(TenID)
        'If MyTRow Is Nothing Then
        'Else

        '    'MyRtnOwnerID = MyTRow.PropertyID
        '    rtnProperty = MyTRow.PropertyID
        '    rtnUnit = MyTRow.UnitID

        'End If
        'MainMDI.PropertyTableAdapter.Fill(MainMDI.MyDataSet._Property)
        'Dim MyPRow As MainDataSet.PropertyRow
        'MyPRow = MainMDI.MyDataSet._Property.FindByPropertyID(rtnProperty)
        'If MyPRow Is Nothing Then
        'Else

        '    rtnOwner = MyPRow.ClientID

        'End If

        'MyPropertyID = rtnProperty
        'MyUnitID = rtnUnit
        'MyOwnerID = rtnOwner

    End Sub

#End Region

End Module
