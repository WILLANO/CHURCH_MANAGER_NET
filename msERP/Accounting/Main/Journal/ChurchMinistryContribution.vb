Imports System.Data
Imports System.Data.OleDb
Imports System.Configuration

Public Class ActivityFundsDisbursement

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False
    Dim Pymtcount As Integer
    Dim _PymtID As Integer
    Dim f As New FillClass
    Dim isNewR As Boolean = False

    Dim valCustomerID As Integer = 0
    Dim valSupplierID As Integer = 0
    Dim valEmployeeID As Integer = 0
    Dim valPayeeID As Integer = 0


    'Copy times 
    Dim nCopy As Integer = 1
    'number of Start Page 
    Dim sPage As Integer = 1
    'number of End Page 
    Dim ePage As Integer = 3
    'printer name 
    Dim PrinterName As String = ""
    Dim PrintSet As Boolean = False
    Dim SaveSet As Boolean = False
    Dim destinationPath As String = Environment.SpecialFolder.Desktop

#Region "Journal"

    'Journal
    Dim isNew As Boolean = True
    Dim myJID As Integer = 0
    Dim dtd As Date = Date.Today()
    Dim jNo As String = "Ref"
    Dim PONo As String = ""
    Dim chqNo As String = ""
    Dim ttpID As Integer = 0
    Dim actID As Integer = 0
    Dim mainActID As Integer = 0
    Dim undepGp As Boolean = False
    Dim depTo As Boolean = True
    Dim depToID As Integer = 0
    Dim DrCrID As Integer = 0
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
    Dim nameID As Integer = 0
    Dim tblID As Integer = 2
    Dim tblName As String = "Company"
    Dim clsID As Integer = 1
    Dim pymthID As Integer = 0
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
    Dim Curr As Integer = CoHomeCurrID

    'BS
    Dim myBSID As Integer = 0
    Dim jID As Integer = 0
    Dim itemID As Integer = 38 'Rental Service
    Dim desc As String = ""
    Dim quan As Double = 0.0
    Dim rate As Double = 0.0
    Dim amt As Double = 0.0
    Dim taxID As Integer = 0
    Dim taxAmt As Double = 0.0
    Dim ItmactID As Integer = 48 'Rental Income

    'ActPost
    Dim jBSID As Integer = 0
    Dim jPLID As Integer = 0
    Dim dated As Date = Date.Today()
    Dim PostactID As Integer = 0

    Dim InvNewID As Integer = 0
    Dim PayNewID As Integer = 0
    Dim RefNo As String = ""
    Dim InvNo As String = ""

#End Region


    Private Sub ChurchMinistryContribution_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub ChurchMinistryContribution_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        If con.State = ConnectionState.Open Then con.Close()
        FrmClosing = True

    End Sub

    Private Sub ChurchMinistryContribution_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

        Call LoadMinistryList()
        Call LoadAccountsList()
        Call LoadPymtMethodList()

        FormatMe(Me.BalanceTextBox)
        FormatMe(Me.MemberContributionTextBox)
        FormatMe(Me.ChurchPledgeTextBox)
        FormatMe(Me.AmountTextBox)
        FormatMe(Me.DeficitTextBox)
        FormatMe(Me.ActiviyBudgetTextBox)
        FormatMe(Me.CurrentDisbursementTextBox)
        FormatMe(Me.DisbursedTextBox)

        'Added Codes
        FormatMe(Me.AvailableTextBox)
        FormatMe(Me.BalanceAvailableTextBox)


        Me.ActivityComboBox.SelectedIndex = -1
        Me.ActivityComboBox.Text = "-Select Activity-"
        Me.PayeeComboBox.Text = "-No Member-"

    End Sub

    Private Sub ChurchMinistryContribution_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        FormatMe(Me.AmountTextBox)
        FormatMe(Me.MemberContributionTextBox)
        FormatMe(Me.ChurchPledgeTextBox)
        FormatMe(Me.BalanceTextBox)

        If Me.MinistryComboBox.Enabled And Me.MinistryComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Ministry"
            Me.MinistryComboBox.Focus()
            Exit Sub
        End If

        If Me.ActivityComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Activity"
            Me.ActivityComboBox.Focus()
            Exit Sub
        End If

        If Me.GroupBox2.Enabled = True Then

            If Me.AccountsComboBox.SelectedIndex = -1 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Select Bank Account"
                Me.AccountsComboBox.Focus()
                Exit Sub
            End If

            If Me.PayeeComboBox.SelectedIndex = -1 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Select Payee (Member)"
                Me.PayeeComboBox.Focus()
                Exit Sub
            End If


            If CDec(Me.BalanceTextBox.Text) = 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Funds available in the selected Account"
                Me.AccountsComboBox.Focus()
                Exit Sub
            End If

            If CDec(Me.AmountTextBox.Text) <= 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Amount to Disburse should be more than zero"
                Me.AmountTextBox.Focus()
                Exit Sub
            End If

            If (CDec(Me.BalanceTextBox.Text) - CDec(Me.AmountTextBox.Text)) < 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No enough Funds in the selected Account"
                Me.AccountsComboBox.Focus()
                Exit Sub
            End If
        End If


        Dim ChurchCont As Double = CDec(Me.ChurchPledgeTextBox.Text)
        Dim MemberCont As Double = CDec(Me.MemberContributionTextBox.Text)
        Dim ActivityID As Integer = GetCurrentActivityID()
        custID = GetCurrentCustomerID()


        If Me.GroupBox2.Enabled Then
            suppID = 0
            jNo = "Bill "
            ttpID = 21
            tblID = 0 'Company
            actID = GetCurrentAccountID()
            ActivityID = GetCurrentActivityID()

            nameID = custID

            address = ""
            memo = "Funds Disbursment"
            desc = memo

            tblName = "Company"

            ItmactID = 52 'Ministry Expense

            cusMsg = "Funds Disbursment"
            quan = 1


            rate = CDec(Me.AmountTextBox.Text)
            amt = CDec(Me.AmountTextBox.Text)
            tAmt = amt
            amtdue = 0.0

            paid = False
            'ExchRate = ExRate
            'Curr = FCurrencyID
            dtd = Date.Today()
            active = True


            'check not to post journal if Pay groupbox is disabled

            Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

            If con.State = ConnectionState.Open Then con.Close()
            myJID = GetMyTableNewID("JournalID", "Journal")
            If con.State = ConnectionState.Open Then con.Close()

            jNo = TransactionSerialGen(myJID, 21)
            jBSID = 0
            jPLID = 0
            InvNo = jNo

            'Cr Bank
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

            '7: Salary Expense account
            'Save Details
            SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, ItmactID, 1, reconciled, ttpID, ActivityID)

            If con.State = ConnectionState.Open Then con.Close()
            jPLID = GetMyTableNewID("JournalPLID", "JournalPL")
            If con.State = ConnectionState.Open Then con.Close()

            'Dr Ministry Expense
            'Ministry/Activity Posting

            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, ItmactID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


            If con.State = ConnectionState.Open Then con.Close()

            'Reset the Activity
            Dim cContr As Double = 0.0
            cContr = CDec(Me.DisbursedTextBox.Text) + CDec(Me.AmountTextBox.Text)

            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            Dim EditRows As New OleDbCommand("UPDATE Activity SET FundsAllocated = " & True & _
                                                 ", MemberContAllocated = " & MemberCont & _
                                                 ", ChurchContAllocated = " & ChurchCont & _
                                                ", TotalDisbursed = " & cContr & _
                                                ", StaffID = " & LoginStaffID & _
                                                 " WHERE (ActivityID = " & ActivityID & ")", NewCon)

            EditRows.ExecuteNonQuery()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()

            'Change the Pledge Table if the Pledge exists
            Dim PledgeAmt As Double = Me.ChurchPledgeTextBox.Text
            If PledgeAmt > 0 Then

                Dim myID As Integer = 0
                myID = ActivityID
                'Find If newRecord o Not

                Dim count As Integer = 0

                If con.State = ConnectionState.Closed Then con.Open()
                Dim kdr As OleDbDataReader
                Dim rows As New OleDbCommand
                Dim str As String = "SELECT COUNT(*) AS RowCount FROM ActivityDisbursement WHERE ActivityID = " & myID

                rows.CommandText = str
                rows.Connection = con
                kdr = rows.ExecuteReader()
                Do While kdr.Read()
                    count = kdr("RowCount")
                    Exit Do
                Loop
                If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
                If con.State = ConnectionState.Closed Then con.Open()

                If count > 0 Then isNewR = False Else isNewR = True

                Dim StartD As Date = Date.Today()
                Dim EndD As Date = Date.Today()
                Dim mMinis As Boolean = Me.MinistryRadioButton.Checked
                Dim cChurch As Boolean = Me.ChurchRadioButton.Checked
                Dim myBudget As Double = Me.ActiviyBudgetTextBox.Text
                Dim myFee As Double = Me.ChurchPledgeTextBox.Text
                cContr = CDec(Me.DisbursedTextBox.Text) + CDec(Me.AmountTextBox.Text)

                Call SavePledges(isNewR, _
                                 GetCurrentMinistryID, _
                                 ActivityID, _
                                 StartD, _
                                 EndD, _
                                 myFee, _
                                 myBudget, _
                                 mMinis, _
                                 cChurch, _
                                 cContr)


            End If


            Dim rslt As DialogResult
            rslt = MessageBox.Show("Funds successfully Disbursed. Do you want to disburse more funds? ", "Funds disbursement", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            'Print Report
            msPrintMessageBox.ShowDialog()

            MySelectID = ActivityID
            rptTitle = Me.MinistryComboBox.Text

            If msPrintMessageBoxResult = 1 Then 'Preview

                MainMDI.StatusLabel.Text = "Please wait..."
                rptMyID = myJID
                frmActivityFundsAllocation.Close()
                ''call the form with the report
                Call OpenChildForm(frmActivityFundsAllocation)
                MainMDI.StatusLabel.Text = "Ready"

            ElseIf msPrintMessageBoxResult = 2 Then 'Print

                Call PrintSetting()

                If PrintSet = True Then 'print settings is True i.e OK
                    rptMyID = myJID

                    MainMDI.StatusLabel.Text = "Please wait..."

                    Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                    Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
                    Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

                    'Instantiate the Report
                    Dim cryRpt As New crActivityFundsAllocation
                    'Set the Report Document Datasource 
                    cryRpt.SetDataSource(Me.MyDataSet)
                    'Assign Parameters
                    cryRpt.SetParameterValue("ActivityID", MySelectID)
                    cryRpt.SetParameterValue("MinistryName", rptTitle)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                End If

            ElseIf msPrintMessageBoxResult = 3 Then 'SMS

            ElseIf msPrintMessageBoxResult = 4 Then 'Email

            End If

            If rslt = Windows.Forms.DialogResult.No Then
                Me.Close()
            Else

                Me.MinistryRadioButton.Checked = True
                Me.MinistryComboBox.Enabled = True
                Me.MinistryComboBox.SelectedIndex = -1
                Me.MinistryComboBox.Text = "-Select Ministry-"

                If Me.ActivityComboBox.Items.Count > 0 Then Me.ActivityComboBox.Items.Clear()
                Me.ActivityComboBox.SelectedIndex = -1
                Me.ActivityComboBox.Text = "-Select Activity-"
                Me.AccountsComboBox.SelectedIndex = -1
                Me.AccountsComboBox.Text = "-Select Bank Account-"
                Me.BalanceTextBox.Text = 0
                Me.AmountTextBox.Text = 0
                Me.CurrentDisbursementTextBox.Text = 0.0
                Call FormatMe(Me.CurrentDisbursementTextBox)
                FormatMe(Me.BalanceTextBox)
                FormatMe(Me.AmountTextBox)
                MainMDI.StatusLabel.Text = "Ready"

                Me.PayeeComboBox.SelectedIndex = -1
                Me.PayeeComboBox.Text = "-Select Member-"
                Call ResetFields()

            End If



        Else 'PLEDGES

            Dim myID As Integer = 0
            myID = ActivityID
            'Find If newRecord o Not

            Dim count As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim kdr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT COUNT(*) AS RowCount FROM ActivityDisbursement WHERE ActivityID = " & myID

            rows.CommandText = str
            rows.Connection = con
            kdr = rows.ExecuteReader()
            Do While kdr.Read()
                count = kdr("RowCount")
                Exit Do
            Loop
            If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
            If con.State = ConnectionState.Closed Then con.Open()

            If count > 0 Then isNewR = False Else isNewR = True

            Dim StartD As Date = Date.Today()
            Dim EndD As Date = Date.Today()
            Dim mMinis As Boolean = Me.MinistryRadioButton.Checked
            Dim cChurch As Boolean = Me.ChurchRadioButton.Checked
            Dim myBudget As Double = Me.ActiviyBudgetTextBox.Text
            Dim myFee As Double = Me.ChurchPledgeTextBox.Text
            Dim cContr As Double = CDec(Me.DisbursedTextBox.Text) + CDec(Me.AmountTextBox.Text)

            Call SavePledges(isNewR, _
                             GetCurrentMinistryID, _
                             ActivityID, _
                             StartD, _
                             EndD, _
                             myFee, _
                             myBudget, _
                             mMinis, _
                             cChurch, _
                            cContr)


            Dim rslt As DialogResult
            rslt = MessageBox.Show("Pledge successfully Saved. Proceed? ", "Funds disbursement", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If rslt = Windows.Forms.DialogResult.No Then
                Me.Close()
            Else

                Me.MinistryRadioButton.Checked = True
                Me.MinistryComboBox.Enabled = True
                Me.MinistryComboBox.SelectedIndex = -1
                Me.MinistryComboBox.Text = "-Select Ministry-"

                If Me.ActivityComboBox.Items.Count > 0 Then Me.ActivityComboBox.Items.Clear()
                Me.ActivityComboBox.SelectedIndex = -1
                Me.ActivityComboBox.Text = "-Select Activity-"
                Me.AccountsComboBox.SelectedIndex = -1
                Me.AccountsComboBox.Text = "-Select Bank Account-"
                Me.BalanceTextBox.Text = 0
                Me.AmountTextBox.Text = 0
                Me.CurrentDisbursementTextBox.Text = 0.0
                FormatMe(Me.CurrentDisbursementTextBox)
                FormatMe(Me.BalanceTextBox)
                FormatMe(Me.AmountTextBox)
                MainMDI.StatusLabel.Text = "Ready"

                Call ResetFields()
            End If

        End If



    End Sub

    Private Sub ResetFields()

        If FrmShown And Not FrmClosing Then
            Me.ChurchPledgeTextBox.Text = 0
            FormatMe(Me.ChurchPledgeTextBox)
            Dim MyID As Integer = GetCurrentActivityID()
            Me.MemberContributionTextBox.Text = GetActivityCollections(MyID)
            FormatMe(Me.MemberContributionTextBox)
            Me.ActiviyBudgetTextBox.Text = GetActivityBudget(MyID)
            FormatMe(Me.ActiviyBudgetTextBox)
            Me.DisbursedTextBox.Text = GetChurchDisbursed(MyID)
            FormatMe(Me.DisbursedTextBox)
            Me.ChurchPledgeTextBox.Text = GetChurchPledges(MyID)
            FormatMe(Me.ChurchPledgeTextBox)
            Call GetTotalContributions()
            Call GetDeficit()
        End If
    End Sub

    Private Sub SavePledges(ByVal isNew As Boolean, _
                                ByVal MinistyID As Integer, _
                                ByVal ActivityID As Integer, _
                                ByVal SDate As Date, _
                                ByVal EDate As Date, _
                                ByVal Fee As Double, _
                                ByVal Budget As Double, _
                                ByVal Mins As Boolean, _
                                ByVal Crch As Boolean, _
                                ByVal Contr As Double)

        Dim RecAffected As Integer = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Try

            If isNew Then

                Dim Rows As New OleDbCommand("INSERT INTO ActivityDisbursement (" & _
                                             "MinistryID," & _
                                             "ActivityID," & _
                                             "StartDate," & _
                                             "EndDate," & _
                                             "Fee," & _
                                             "Budget," & _
                                            "Ministry," & _
                                            "Church," & _
                                            "ChurchContAllocated," & _
                                             "LastUpdated)" & _
                                             " VALUES (" & MinistyID & ", " & _
                                             ActivityID & ", '" & _
                                             SDate & "', '" & _
                                             EDate & "', " & _
                                             Fee & ", " & _
                                             Budget & ", " & _
                                             Mins & ", " & _
                                             Crch & ", " & _
                                            Contr & ", '" & _
                                             Date.Now() & "')", NewCon)

                Rows.ExecuteNonQuery()

            Else

                'EDITED
                Dim EditRows As New OleDbCommand("UPDATE ActivityDisbursement SET MinistryID = " & MinistyID & _
                                                 ", ActivityID = " & ActivityID & ", StartDate = '" & SDate & _
                                                 "', EndDate = '" & EDate & "', Fee = " & Fee & ", ChurchContAllocated = " & Contr & _
                                                 ", Budget = " & Budget & ", Church = " & Crch & _
                                                 ", LastUpdated = '" & Date.Now() & "' WHERE (ActivityID = " & ActivityID & ")", NewCon)

                EditRows.ExecuteNonQuery()

            End If

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub


    Private Sub UpdatePledges(ByVal MemberCont As Double, ByVal ChurchCont As Integer, ByVal ActivityID As Integer)

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim EditRows As New OleDbCommand("UPDATE ActivityDisbursment SET isPaid = " & True & _
                                             ", MemberContAllocated = " & MemberCont & _
                                             ", ChurchContAllocated = " & ChurchCont & _
                                             ", StaffID = " & LoginStaffID & _
                                             " WHERE (ActivityID = " & ActivityID & ")", NewCon)

        EditRows.ExecuteNonQuery()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Private Sub LoadMinistryList()

        Dim item As ListItem 'this is a class file
        Dim count As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.MinistryComboBox.Items.Count > 0 Then Me.MinistryComboBox.Items.Clear()
            Me.MinistryComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT Ministry, MinistryID FROM Ministry"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""

                If Not dr("MinistryID") Is DBNull.Value Then MyID = dr("MinistryID")
                If Not dr("Ministry") Is DBNull.Value Then Nam = dr("Ministry")

                item = New ListItem(Nam, MyID)
                count += 1

                Me.MinistryComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            Me.MinistryComboBox.EndUpdate()

            Me.MinistryComboBox.SelectedIndex = -1
            If count = 0 Then
                Me.MinistryComboBox.Text = "-No Ministries-"
            Else
                Me.MinistryComboBox.Text = "-Select Ministry-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Ministry", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentMinistryID() As Integer

        If Me.MinistryComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.MinistryComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadActivityList(ByVal MinistryID As Integer)

        Dim item As ListItem 'this is a class file
        Dim count As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.ActivityComboBox.Items.Count > 0 Then Me.ActivityComboBox.Items.Clear()
            Me.ActivityComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT Activity, ActivityID FROM Activity WHERE Reserved = False And Closed = False And MinistryID = " & MinistryID
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""

                If Not dr("ActivityID") Is DBNull.Value Then MyID = dr("ActivityID")
                If Not dr("Activity") Is DBNull.Value Then Nam = dr("Activity")

                item = New ListItem(Nam, MyID)
                count += 1

                Me.ActivityComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            Me.ActivityComboBox.EndUpdate()

            Me.ActivityComboBox.SelectedIndex = -1
            If count = 0 Then
                Me.ActivityComboBox.Text = "-No Activities-"
            Else
                Me.ActivityComboBox.Text = "-Select Activity-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Activity", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentActivityID() As Integer

        If Me.ActivityComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.ActivityComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadAccountsList()

        Dim item As ListItem 'this is a class file
        Dim count As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Ac As String = ""
            Dim AcNo As String = ""
            Dim Nam As String = ""

            If Me.AccountsComboBox.Items.Count > 0 Then Me.AccountsComboBox.Items.Clear()
            Me.AccountsComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT Account, AccountNo, AccountID FROM Accounts WHERE AccountTypeID = 6 And AccountID <> 4"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                AcNo = ""

                If Not dr("AccountID") Is DBNull.Value Then MyID = dr("AccountID")
                If Not dr("Account") Is DBNull.Value Then Ac = dr("Account")
                If Not dr("AccountNo") Is DBNull.Value Then AcNo = dr("AccountNo")

                Nam = Ac & " - " & AcNo
                item = New ListItem(Nam, MyID)
                count += 1

                Me.AccountsComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            Me.AccountsComboBox.EndUpdate()

            Me.AccountsComboBox.SelectedIndex = -1
            If count = 0 Then
                Me.AccountsComboBox.Text = "-No Accounts-"
            Else
                Me.AccountsComboBox.Text = "-Select Account-"
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Accounts", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentAccountID() As Integer

        If Me.AccountsComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.AccountsComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub AccountsComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountsComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then

            If Me.AccountsComboBox.SelectedIndex > -1 Then
                Me.BalanceTextBox.Text = 0.0
                If con.State = ConnectionState.Open Then con.Close()
                Dim MyID As Integer = GetCurrentAccountID()
                Me.BalanceTextBox.Text = GetBankBalance(MyID, Date.Today(), False)
                If con.State = ConnectionState.Open Then con.Close()
            End If
            FormatMe(Me.BalanceTextBox)
        End If

    End Sub

    Private Sub AmountTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AmountTextBox.Leave
        'FormatMe(Me.AmountTextBox)
    End Sub

    Private Sub AmountTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmountTextBox.TextChanged
        'ValidateMe(Me.AmountTextBox)
    End Sub

    Private Sub MinistryComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MinistryComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then

            Dim MyID As Integer = 0
            If Me.MinistryComboBox.SelectedIndex > -1 Then MyID = GetCurrentMinistryID()
            Call LoadActivityList(MyID)

        End If

    End Sub

    Private Sub MinistryRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MinistryRadioButton.CheckedChanged

        'Check whether the form is open or is closing
        If FrmShown And Not FrmClosing Then

            If Me.MinistryRadioButton.Checked Then
                Me.MinistryComboBox.Enabled = True
                Me.MinistryComboBox.SelectedIndex = -1
                Me.MinistryComboBox.Text = "-Select Ministry-"

                If Me.ActivityComboBox.Items.Count > 0 Then Me.ActivityComboBox.Items.Clear()
                Me.ActivityComboBox.SelectedIndex = -1
                Me.ActivityComboBox.Text = "-Select Activity-"
            End If

        End If

    End Sub

    Private Sub ChurchRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChurchRadioButton.CheckedChanged

        'Check whether the form is open or is closing
        If FrmShown And Not FrmClosing Then

            If Me.ChurchRadioButton.Checked Then
                Me.MinistryComboBox.Enabled = False
                Me.MinistryComboBox.SelectedIndex = -1
                Me.MinistryComboBox.Text = ""
                Call LoadActivityList(0)
            End If

        End If

    End Sub

    Private Sub ChurchContributionTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChurchPledgeTextBox.Leave
        FormatMe(Me.ChurchPledgeTextBox)
    End Sub

    Private Sub ChurchContributionTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChurchPledgeTextBox.TextChanged


        If FrmShown And Not FrmClosing Then
            ValidateMe(Me.ChurchPledgeTextBox)

            If Me.ChurchPledgeTextBox.Text = "" Then Me.ChurchPledgeTextBox.Text = 0
            If CDec(Me.ChurchPledgeTextBox.Text) < 0 Then Me.ChurchPledgeTextBox.Text = 0

            If Me.AvailableTextBox.Text = "" Then Me.AvailableTextBox.Text = 0
            If CDec(Me.AvailableTextBox.Text) < 0 Then Me.AvailableTextBox.Text = 0

            ' Me.AvailableTextBox.Text = CDbl(Me.MemberContributionTextBox.Text) + CDbl(Me.ChurchPledgeTextBox.Text)

            Call GetTotalContributions()
            Call GetDeficit()

        End If

    End Sub

    Private Sub ActivityComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivityComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then
            If Me.ActivityComboBox.SelectedIndex > -1 Then
                Me.ChurchPledgeTextBox.Text = 0
                FormatMe(Me.ChurchPledgeTextBox)
                Dim MyID As Integer = GetCurrentActivityID()
                Me.MemberContributionTextBox.Text = GetActivityCollections(MyID)
                FormatMe(Me.MemberContributionTextBox)
                Me.ActiviyBudgetTextBox.Text = GetActivityBudget(MyID)
                FormatMe(Me.ActiviyBudgetTextBox)
                Me.DisbursedTextBox.Text = GetChurchDisbursed(MyID)
                FormatMe(Me.DisbursedTextBox)
                Me.ChurchPledgeTextBox.Text = GetChurchPledges(MyID)
                FormatMe(Me.ChurchPledgeTextBox)

                Call GetTotalContributions()
                Call GetDeficit()
                'Added code
                Dim myBal As Double = Me.ChurchPledgeTextBox.Text

                If myBal > 0 Then
                    Me.ChurchPledgeTextBox.Enabled = False
                Else
                    Me.ChurchPledgeTextBox.Enabled = True

                End If
            End If
        End If

    End Sub

    Private Sub GetDeficit()
        Dim Total As Double = 0.0
        Total = (CDec(Me.MemberContributionTextBox.Text) + CDec(Me.ChurchPledgeTextBox.Text)) - CDec(Me.ActiviyBudgetTextBox.Text)


        Dim Bal As Double = 0.0
        Bal = CDec(Me.MemberContributionTextBox.Text) + CDec(Me.ChurchPledgeTextBox.Text) - CDec(Me.DisbursedTextBox.Text)

        If Bal < 0 Then
            Bal = Bal * -1
        Else
            Bal = Bal
        End If

        Me.BalanceAvailableTextBox.Text = Bal
        FormatMe(Me.BalanceAvailableTextBox)


        Me.DeficitTextBox.Text = Total
        FormatMe(Me.DeficitTextBox)

    End Sub
    Private Sub GetTotalContributions()

        Dim Total As Double = 0.0
        Total = CDec(Me.MemberContributionTextBox.Text) + CDec(Me.ChurchPledgeTextBox.Text)


        Me.AvailableTextBox.Text = Total
        FormatMe(Me.AvailableTextBox)

    End Sub

    Private Sub CheckValue()

        Dim Total As Double = 0.0
        Total = CDec(Me.MemberContributionTextBox.Text) + CDec(Me.ChurchPledgeTextBox.Text) - CDec(Me.DisbursedTextBox.Text)

        Dim CDisrbusrse As Double = 0.0
        CDisrbusrse = CDec(Me.CurrentDisbursementTextBox.Text)

        If CDisrbusrse >= Total Then
            System.Console.Beep()

            CDisrbusrse = Total
            Me.CurrentDisbursementTextBox.Text = Total
            '  Call FormatMe(Me.CurrentDisbursementTextBox)

        End If

        If CDisrbusrse > Total Then
            Me.LimitLabel.ForeColor = Color.Red
        Else
            Me.LimitLabel.ForeColor = Color.Black
        End If
    End Sub


    Private Sub PrintSetting()

        Me.PrintDialog1.Reset()
        Me.PrintDialog1.Dispose()
        Me.PrintDocument1.Dispose()

        'Reset Variables
        nCopy = 1
        sPage = 1
        ePage = 3
        PrinterName = ""
        PrintSet = False

        'Open the PrintDialog 
        Me.PrintDialog1.Document = Me.PrintDocument1
        Dim dr As DialogResult = Me.PrintDialog1.ShowDialog()

        If dr = Windows.Forms.DialogResult.OK Then

            'Get the Copy times 
            nCopy = Me.PrintDocument1.PrinterSettings.Copies
            'Get the number of Start Page 
            sPage = Me.PrintDocument1.PrinterSettings.FromPage
            'Get the number of End Page 
            ePage = Me.PrintDocument1.PrinterSettings.ToPage
            'Get the printer name 
            PrinterName = Me.PrintDocument1.PrinterSettings.PrinterName


            PrintSet = True 'The user sets the printdialog

        Else
            PrintSet = False 'The user cancelled the printdialog
        End If

    End Sub

    Private Sub PayButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayButton.Click

        If Me.GroupBox2.Enabled Then

            Me.GroupBox2.Enabled = False
            Me.OKButton.Text = "Save"
            Me.BalanceTextBox.Text = GetBankBalance(0, Date.Today(), False)
            Call FormatMe(Me.BalanceTextBox)
            Me.AccountsComboBox.SelectedIndex = -1
            Me.AccountsComboBox.Text = "No Account-"
            Me.PayeeComboBox.SelectedIndex = -1
            Me.PayeeComboBox.Text = "-No Member-"

            Me.CurrentDisbursementTextBox.Enabled = False
            Me.CurrentDisbursementTextBox.Text = 0
            Call FormatMe(Me.CurrentDisbursementTextBox)
        Else

            Me.GroupBox2.Enabled = True
            Me.CurrentDisbursementTextBox.Enabled = True
            Me.OKButton.Text = "Disburse Funds"
            Call LoadCustomerList()
            'Call FillCombo()
            Call LoadAccountsList()

        End If

    End Sub


    Private Sub PaymntMethodComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PymtMethodIDComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then
            Dim ID As Integer = 0
            If Me.PymtMethodIDComboBox.SelectedIndex > -1 And Me.PymtMethodIDComboBox.SelectedIndex < Pymtcount Then
                ID = GetCurrentPymtMethodID()
            End If

            If ID = 1 Then 'cCash
                Me.DialogJournalChequeNoTextBox.Visible = False
                Me.DialogJournalChequeNoLabel.Visible = False

            ElseIf ID = 2 Then 'Cheque

                Me.DialogJournalChequeNoLabel.Text = "Cheque No:"
                Me.DialogJournalChequeNoTextBox.Visible = True
                Me.DialogJournalChequeNoLabel.Visible = True

            Else
                Me.DialogJournalChequeNoLabel.Text = "Trans Code:"
                Me.DialogJournalChequeNoTextBox.Visible = True
                Me.DialogJournalChequeNoLabel.Visible = True

            End If

            Me.MethodLabel.ForeColor = Color.Black
            MainMDI.StatusLabel.Text = "Ready"


        End If
    End Sub

    Private Sub PayeeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayeeComboBox.SelectedIndexChanged


    End Sub

    Private Sub FillCombo()
        'f.FillCombo(Me.PayeeComboBox, "Customer", "CustomerID", valCustomerID, "FirstName, MiddleName, Surname", "", False, True)
        f.FillCombo(Me.PayeeComboBox, "Customer", "CustomerID", valCustomerID, "Surname, FirstName", "isMember = True", False, True)
        'f.FillCombo(Me.PayeeComboBox, "Employee", "EmployeeID", valSupplierID, "Surname, FirstName", "isSupplier = True", False, True)
        'f.FillCombo(Me.PayeeComboBox, "Other", "OtherID", valPayeeID, "FirstName, MiddleName, Surname", "", False, True)

    End Sub

    Private Sub GetCurrentID()
        myComboTableName = f.SelectedTable(Me.PayeeComboBox)

        Select Case myComboTableName
            Case "Customer"
                _TableID = 1
                valCustomerID = f.SelectedID(Me.PayeeComboBox)
            Case "Other"
                _TableID = 9
                valPayeeID = f.SelectedID(Me.PayeeComboBox)
            Case "Employee"
                _TableID = 2
                valSupplierID = f.SelectedID(Me.PayeeComboBox)
        End Select
    End Sub

    Private Sub LoadCustomerList()

        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.CustomerRow

        Try

            Me.PayeeComboBox.Items.Clear()
            Me.PayeeComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Customer.Select("isMember = True")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim MemNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName

                Dim myName As String = SNam & " " & FNam & " " & MNam

                myName = myName & " (Member)"

                item = New ListItem(myName, myRow.CustomerID)
                Me.PayeeComboBox.Items.Add(item)

            Next

            Me.PayeeComboBox.EndUpdate()
            Me.PayeeComboBox.SelectedIndex = -1
            Me.PayeeComboBox.Text = "-Select Member-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Member", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentCustomerID() As Integer

        If Me.PayeeComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.PayeeComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadPymtMethodList()

        Dim item As ListItem 'this is a class file
        Pymtcount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.PymtMethodIDComboBox.Items.Count > 0 Then Me.PymtMethodIDComboBox.Items.Clear()
            Me.PymtMethodIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim Str As String = "SELECT PymtMethodID, PymtMethod FROM PymtMethod"
            rows.CommandText = Str
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""
                If Not dr("PymtMethodID") Is DBNull.Value Then MyID = dr("PymtMethodID")
                If Not dr("PymtMethod") Is DBNull.Value Then Nam = dr("PymtMethod")

                item = New ListItem(Nam, MyID)
                Pymtcount += 1
                If MyID = _PymtID Then selIndex = Pymtcount
                Me.PymtMethodIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.PymtMethodIDComboBox.Items.Add("   - - -   ")
            Me.PymtMethodIDComboBox.Items.Add("Add New...")
            Me.PymtMethodIDComboBox.EndUpdate()

            If _PymtID > 0 Then
                Me.PymtMethodIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.PymtMethodIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try
        If con.State = ConnectionState.Open Then con.Close()

    End Sub


    Private Function GetCurrentPymtMethodID() As Integer
        If Me.PymtMethodIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.PymtMethodIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function



    Private Sub DisbursedTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DisbursedTextBox.TextChanged
    End Sub

    Private Sub CurrentDisbursedTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CurrentDisbursementTextBox.Leave
        Call FormatMe(Me.CurrentDisbursementTextBox)
    End Sub

    Private Sub CurrentDisbursedTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrentDisbursementTextBox.TextChanged

        If FrmShown And Not FrmClosing Then
            ValidateMe(Me.CurrentDisbursementTextBox)
            If Me.CurrentDisbursementTextBox.Text = "" Then Me.CurrentDisbursementTextBox.Text = 0
            If CDec(Me.CurrentDisbursementTextBox.Text) < 0 Then Me.CurrentDisbursementTextBox.Text = 0
            Call GetTotalContributions()
            Call GetDeficit()
            Call CheckValue()

            Me.AmountTextBox.Text = CDec(Me.CurrentDisbursementTextBox.Text)
            Call FormatMe(Me.AmountTextBox)


            'If CDbl(Me.CurrentDisbursementTextBox.Text) > CDbl(Me.BalanceTextBox.Text) Then
            '    Me.CurrentDisbursementTextBox.Text = Me.BalanceTextBox.Text
            '    FormatMe(Me.CurrentDisbursementTextBox)
            '    Me.LimitLabel.ForeColor = Color.Red
            'End If
            'Me.BalanceAvailableTextBox.Text = CDbl(Me.AvailableTextBox.Text) - CDbl(Me.DisbursedTextBox.Text)
            'FormatMe(Me.BalanceTextBox)
            'Me.AmountTextBox.Text = CDec(Me.CurrentDisbursementTextBox.Text)
            'FormatMe(Me.AmountTextBox)
            'Call FormatMe(Me.AmountTextBox)

        End If
    End Sub
End Class