Imports System.Data.OleDb
Imports iTextSharp.text
Imports System.IO

Public Class CRM

    Dim StatementReady As Boolean = False
    Dim TransactionReady As Boolean = False
    Dim CustomerID As Integer = 0

    'TransTypeIDs
    '1  =   Invoice; 
    '5  =   Payment; 
    '11 =   CreditMemo; 
    '16 =   OpeningBal; 
    '22 =   RefundsMade; 
    '27 =   ContraEntry

    'ActTypeIDs
    '4  =   Advance Receipt
    '7  =   Account Receivable

    'The customer list loads all customers will balances, filtered by acttype 4 (Adv Receipt) and 7 (AR)
    'The statements loads the Journals filtered by the customerID
    'The transactions loads:
    'a) the JournalBS filtered by the JournalID from the customer statement above
    'a) the JournalPL filtered by the JournalID from the customer statement above

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DebtorsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Call FillCustomersActPosting()
        Call FillCustomersJournal()

        'hide these until when coded
        Me.TabControl.TabPages.Remove(Me.PaymentsPage)
        Me.TabControl.TabPages.Remove(Me.ItemsPage)
        Me.TabControl.TabPages.Remove(Me.TurnoverPage)
        Me.TabControl.TabPages.Remove(Me.ProfitabilityPage)
        Me.TabControl.TabPages.Remove(Me.NotesTabPage)
        Me.TabControl.TabPages.Remove(Me.ContactsPage)

    End Sub

    Private Sub DebtorsList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        'frmShown = True

    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub FillCustomersActPosting()

        Dim sql As String = "SELECT TransTypeID, Amount, JournalPLID, JournalBSID, DrCrID, NameID, NameID (SELECT FirstName FROM Customer WHERE (ActPosting.NameID = Customer.CustomerID)) AS Customer, AccountID (SELECT AccountTypeID FROM Accounts WHERE (ActPosting.AccountID = Accounts.AccountID)) AS AccountTypeID FROM ActPosting WHERE (TransTypeID IN (1, 5, 11, 22, 16, 27)) AND (JournalBSID = 0) AND (JournalPLID = 0)  AND (Posted = True) ORDER BY NameID"

        Dim cmd As New OleDbCommand(sql, con)
        Dim dr As OleDbDataReader = Nothing

        Try

            If con.State = ConnectionState.Closed Then con.Open()
            dr = cmd.ExecuteReader
            Dim r As Integer = 0

            Dim NameID As Integer = 0
            Dim AccountTypeID As Integer = 0
            Dim currNameID As Integer = 0
            Dim Customer As String = String.Empty
            Dim DrCrID As Integer = 0
            Dim Days30 As Decimal = 0
            Dim Days60 As Decimal = 0
            Dim Days90 As Decimal = 0
            Dim Days90Plus As Decimal = 0

            Dim Total30 As Decimal = 0
            Dim Total60 As Decimal = 0
            Dim Total90 As Decimal = 0
            Dim Total90Plus As Decimal = 0

            StatementReady = False

            Me.ListDataGridView.Rows.Clear()

            While dr.Read

                If Not IsDBNull(dr("AccountTypeID")) Then AccountTypeID = CInt(dr("AccountTypeID"))

                If AccountTypeID = 4 Or AccountTypeID = 7 Then 'Account Receivable, Advance Receipt

                    If NameID = 0 Then

                        Me.ListDataGridView.Rows.Add()
                        If Me.ListDataGridView.Rows.Count Mod 2 = 0 Then
                            Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
                        Else
                            Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
                        End If

                        If Not IsDBNull(dr("Customer")) Then Customer = dr("Customer")
                        If Not IsDBNull(dr("NameID")) Then NameID = CInt(dr("NameID"))
                        If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))

                        If Not IsDBNull(dr("Amount")) Then
                            Days30 = dr("Amount")
                            If DrCrID = 2 Then Days30 = Days30 * -1
                        End If
                        If Not IsDBNull(dr("Amount")) Then
                            Days60 = dr("Amount")
                            If DrCrID = 2 Then Days60 = Days60 * -1
                        End If
                        If Not IsDBNull(dr("Amount")) Then
                            Days90 = dr("Amount")
                            If DrCrID = 2 Then Days90 = Days90 * -1
                        End If
                        If Not IsDBNull(dr("Amount")) Then
                            Days90Plus = dr("Amount")
                            If DrCrID = 2 Then Days90Plus = Days90Plus * -1
                        End If

                        Me.ListDataGridView(Me.dgvCustomerID.DisplayIndex, r).Value = NameID
                        Me.ListDataGridView(Me.dgvCustomerName.DisplayIndex, r).Value = Customer
                        Me.ListDataGridView(Me.dgv30days.DisplayIndex, r).Value = Days30
                        Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r).Value = Days60
                        Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r).Value = Days90
                        Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r).Value = Days90Plus

                        currNameID = NameID

                    Else

                        If Not IsDBNull(dr("NameID")) Then NameID = CInt(dr("NameID"))
                        If currNameID = NameID Then

                            If Not IsDBNull(dr("Customer")) Then Customer = dr("Customer")
                            If Not IsDBNull(dr("NameID")) Then NameID = CInt(dr("NameID"))
                            If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))

                            If Not IsDBNull(dr("Amount")) Then
                                If DrCrID = 1 Then Days30 += dr("Amount") Else Days30 += dr("Amount") * -1
                            End If
                            If Not IsDBNull(dr("Amount")) Then
                                If DrCrID = 1 Then Days60 += dr("Amount") Else Days60 += dr("Amount") * -1
                            End If
                            If Not IsDBNull(dr("Amount")) Then
                                If DrCrID = 1 Then Days90 += dr("Amount") Else Days90 += dr("Amount") * -1
                            End If
                            If Not IsDBNull(dr("Amount")) Then
                                If DrCrID = 1 Then Days90Plus += dr("Amount") Else Days90Plus += dr("Amount") * -1
                            End If

                            Me.ListDataGridView(Me.dgvCustomerID.DisplayIndex, r).Value = NameID
                            Me.ListDataGridView(Me.dgvCustomerName.DisplayIndex, r).Value = Customer
                            Me.ListDataGridView(Me.dgv30days.DisplayIndex, r).Value = Days30
                            Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r).Value = Days60
                            Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r).Value = Days90
                            Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r).Value = Days90Plus

                            currNameID = NameID

                        Else

                            Me.ListDataGridView.Rows.Add()
                            If Me.ListDataGridView.CurrentRow.Index Mod 2 = 0 Then Me.ListDataGridView.RowsDefaultCellStyle.BackColor = Color.Red
                            r += 1
                            If Me.ListDataGridView.Rows.Count Mod 2 = 0 Then
                                Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
                            Else
                                Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
                            End If

                            If Not IsDBNull(dr("Customer")) Then Customer = dr("Customer")
                            If Not IsDBNull(dr("NameID")) Then NameID = CInt(dr("NameID"))
                            If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))

                            If Not IsDBNull(dr("Amount")) Then
                                Days30 = dr("Amount")
                                If DrCrID = 2 Then Days30 = Days30 * -1
                            End If
                            If Not IsDBNull(dr("Amount")) Then
                                Days60 = dr("Amount")
                                If DrCrID = 2 Then Days60 = Days60 * -1
                            End If
                            If Not IsDBNull(dr("Amount")) Then
                                Days90 = dr("Amount")
                                If DrCrID = 2 Then Days90 = Days90 * -1
                            End If
                            If Not IsDBNull(dr("Amount")) Then
                                Days90Plus = dr("Amount")
                                If DrCrID = 2 Then Days90Plus = Days90Plus * -1
                            End If

                            Me.ListDataGridView(Me.dgvCustomerID.DisplayIndex, r).Value = NameID
                            Me.ListDataGridView(Me.dgvCustomerName.DisplayIndex, r).Value = Customer
                            Me.ListDataGridView(Me.dgv30days.DisplayIndex, r).Value = Days30
                            Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r).Value = Days60
                            Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r).Value = Days90
                            Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r).Value = Days90Plus

                            currNameID = NameID

                        End If

                    End If

                End If

                Total30 += Days30
                Total60 += Days60
                Total90 += Days90
                Total90Plus += Days90Plus

            End While

            Me.StatementDataGridView.Rows.Add()
            Me.ListDataGridView.RowsDefaultCellStyle.BackColor = Color.Beige

            Me.ListDataGridView(Me.dgvCustomerName.DisplayIndex, r + 1).Value = "Total"
            Me.ListDataGridView(Me.dgv30days.DisplayIndex, r + 1).Value = Total30
            Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r + 1).Value = Total60
            Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r + 1).Value = Total90
            Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r + 1).Value = Total90Plus

            StatementReady = True

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error Listing Transactions")
        End Try

    End Sub

    Private Sub FillCustomersJournal()

        'Dim sql As String = "SELECT JournalID, Dated, TotalAmt, AmtDue, DrCrID, TransTypeID, CurrencyID, CustomerID, CustomerID (SELECT FirstName FROM Customer WHERE (Journal.CustomerID = Customer.CustomerID)) AS Customer, AccountID (SELECT AccountTypeID FROM Accounts WHERE (Journal.AccountID = Accounts.AccountID)) AS AccountTypeID FROM Journal WHERE (TransTypeID IN (1, 5, 11, 22, 16, 27)) AND (TableID = 1) AND (Posted = True) AND (Active = True) ORDER BY CustomerID"
        Dim sql As String = "SELECT * FROM CustomerBalanceListingQuery"

        Dim cmd As New OleDbCommand(sql, con)
        Dim dr As OleDbDataReader = Nothing


        Try

            If con.State = ConnectionState.Closed Then con.Open()
            dr = cmd.ExecuteReader
            Dim r As Integer = 0

            Dim currNameID As Integer = 0
            Dim AccountTypeID As Integer = 0
            Dim CompanyName As String = String.Empty
            Dim ContactName As String = String.Empty
            Dim Currency As String = "KES"
            Dim ExchangeRate As Decimal = 1
            Dim CurrToHome As Boolean = False
            Dim Email As String = String.Empty
            Dim Tel As String = String.Empty
            Dim Town As String = String.Empty
            Dim CreditDays As Integer = 30
            Dim CreditLimit As Decimal = 1000
            Dim DrCrID As Integer = 0
            Dim TransTypeID As Integer = 0
            Dim Days30 As Decimal = 0
            Dim Days60 As Decimal = 0
            Dim Days90 As Decimal = 0
            Dim Days90Plus As Decimal = 0

            Dim Total30 As Decimal = 0
            Dim Total60 As Decimal = 0
            Dim Total90 As Decimal = 0
            Dim Total90Plus As Decimal = 0

            Dim InvAmt As Decimal = 0
            Dim TotInVAmt As Decimal = 0

            Dim TotPaid As Decimal = 0
            Dim Paid As Decimal = 0

            StatementReady = False

            Me.ListDataGridView.Columns(Me.dgv30days.DisplayIndex).HeaderCell.Style.BackColor = Color.PaleGreen
            Me.ListDataGridView.Columns(Me.dgv60Days.DisplayIndex).HeaderCell.Style.BackColor = Color.Yellow
            Me.ListDataGridView.Columns(Me.dgv90Days.DisplayIndex).HeaderCell.Style.BackColor = Color.Orange
            Me.ListDataGridView.Columns(Me.dgv90PlusDays.DisplayIndex).HeaderCell.Style.BackColor = Color.Tomato

            Me.ListDataGridView.Rows.Clear()
            CustomerID = 0

            While dr.Read

                Dim Customer As String = String.Empty
                If Not IsDBNull(dr("FirstName")) Then ContactName = dr("FirstName")
                If Not IsDBNull(dr("MiddleName")) Then ContactName &= " " & dr("MiddleName")
                If Not IsDBNull(dr("Surname")) Then ContactName &= " " & dr("Surname")
                If Not IsDBNull(dr("CustomerDetails")) Then CompanyName = dr("CustomerDetails")
                If Not IsDBNull(dr("Email")) Then Email = dr("Email")
                If Not IsDBNull(dr("Tel")) Then Tel = dr("Tel")
                If Not IsDBNull(dr("Town")) Then Town = dr("Town")
                '  If Not IsDBNull(dr("CreditDays")) Then CreditDays = dr("CreditDays")
                ' If Not IsDBNull(dr("CreditLimit")) Then CreditLimit = dr("CreditLimit")
                If Not IsDBNull(dr("AccountTypeID")) Then AccountTypeID = CInt(dr("AccountTypeID"))
                If Not IsDBNull(dr("TransTypeID")) Then TransTypeID = CInt(dr("TransTypeID"))
                If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))
                ' If Not IsDBNull(dr("Currency")) Then Currency = dr("Currency")
                '   If Not IsDBNull(dr("ExchangeRate")) Then ExchangeRate = CDec(dr("ExchangeRate"))
                ' If Not IsDBNull(dr("CurrToHome")) Then CurrToHome = dr("CurrToHome")
                '  If Not IsDBNull(dr("ExchangeRate")) Then ExchangeRate = CDec(dr("ExchangeRate"))
                ' If Not IsDBNull(dr("CurrToHome")) Then CurrToHome = dr("CurrToHome")

                If CompanyName = "" Then Customer = ContactName Else Customer = CompanyName

                If CustomerID = 0 Then

                    Me.ListDataGridView.Rows.Add()
                    If Me.ListDataGridView.Rows.Count Mod 2 = 0 Then
                        Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
                    Else
                        Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
                    End If

                    If Not IsDBNull(dr("CustomerID")) Then CustomerID = CInt(dr("CustomerID"))
                    Me.ListDataGridView(Me.dgvCustomerID.DisplayIndex, r).Value = CustomerID
                    Me.ListDataGridView(Me.dgvCustomerName.DisplayIndex, r).Value = Customer
                    Me.ListDataGridView(Me.dgvCurrency.DisplayIndex, r).Value = Currency
                    Me.ListDataGridView(Me.dgvCreditDays.DisplayIndex, r).Value = CreditDays
                    Me.ListDataGridView(Me.dgvCreditLimit.DisplayIndex, r).Value = CreditLimit
                    Me.ListDataGridView(Me.dgvTel.DisplayIndex, r).Value = dr("Tel")
                    Me.ListDataGridView(Me.dgvEmail.DisplayIndex, r).Value = dr("Email")
                    Me.ListDataGridView(Me.dgvTown.DisplayIndex, r).Value = dr("Town")

                    Call GetMyAgingBal(CustomerID, Me.FromDateTimePicker.Value.Date)

                    If Not IsDBNull(dr("TotalAmt")) Then
                        If TransTypeID = 5 Or TransTypeID = 11 Or TransTypeID = 22 Or TransTypeID = 27 Then
                            If CurrToHome Then
                                Days30 = (dr("TotalAmt") * -1) / ExchangeRate
                            Else
                                Days30 = (dr("TotalAmt") * -1) * ExchangeRate
                            End If
                        Else
                            If CurrToHome Then
                                Days30 = dr("TotalAmt") / ExchangeRate
                            Else
                                Days30 = dr("TotalAmt") * ExchangeRate
                            End If
                        End If

                        If TransTypeID = 1 Then
                            InvAmt = (dr("TotalAmt") * -1) / ExchangeRate

                        End If
                    End If

                    Me.ListDataGridView(Me.dgv30days.DisplayIndex, r).Value = P30Sum
                    Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r).Value = P3060Sum
                    Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r).Value = P6090Sum
                    Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r).Value = P90Sum
                    Me.ListDataGridView(Me.dgvTotalDue.DisplayIndex, r).Value = P30Sum + P3060Sum + P6090Sum + P90Sum

                    Me.ListDataGridView(Me.dgvPastCreditDays.DisplayIndex, r).Value = PInvSum - (P30Sum + P3060Sum + P6090Sum + P90Sum)
                    Me.ListDataGridView(Me.dgvPastLimit.DisplayIndex, r).Value = PInvSum
                    currNameID = CustomerID

                    Me.ListDataGridView(Me.dgvSerialNo.DisplayIndex, r).Value = (r + 1)

                Else

                    If Not IsDBNull(dr("CustomerID")) Then CustomerID = CInt(dr("CustomerID"))
                    If currNameID = CustomerID Then
                        Call GetMyAgingBal(CustomerID, Me.FromDateTimePicker.Value.Date)

                        If Not IsDBNull(dr("CustomerID")) Then CustomerID = CInt(dr("CustomerID"))
                        If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))

                        If Not IsDBNull(dr("TotalAmt")) Then
                            If TransTypeID = 5 Or TransTypeID = 11 Or TransTypeID = 22 Or TransTypeID = 27 Then
                                If CurrToHome Then
                                    Days30 += (dr("TotalAmt") * -1) / ExchangeRate
                                Else
                                    Days30 += (dr("TotalAmt") * -1) * ExchangeRate
                                End If
                            Else
                                If CurrToHome Then
                                    Days30 += dr("TotalAmt") / ExchangeRate
                                Else
                                    Days30 += dr("TotalAmt") * ExchangeRate
                                End If
                            End If
                        End If

                        Me.ListDataGridView(Me.dgvTel.DisplayIndex, r).Value = dr("Tel")

                        Me.ListDataGridView(Me.dgv30days.DisplayIndex, r).Value = P30Sum
                        Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r).Value = P3060Sum
                        Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r).Value = P6090Sum
                        Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r).Value = P90Sum
                        Me.ListDataGridView(Me.dgvTotalDue.DisplayIndex, r).Value = P30Sum + P3060Sum + P6090Sum + P90Sum

                        Me.ListDataGridView(Me.dgvPastCreditDays.DisplayIndex, r).Value = PInvSum - (P30Sum + P3060Sum + P6090Sum + P90Sum)
                        Me.ListDataGridView(Me.dgvPastLimit.DisplayIndex, r).Value = PInvSum
                        Me.ListDataGridView(Me.dgvSerialNo.DisplayIndex, r).Value = (r + 1)

                        currNameID = CustomerID

                    Else

                        Me.ListDataGridView.Rows.Add()
                        r += 1
                        If Me.ListDataGridView.Rows.Count Mod 2 = 0 Then
                            Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
                        Else
                            Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
                        End If
                        Me.ListDataGridView(Me.dgvTel.DisplayIndex, r).Value = dr("Tel")

                        If Not IsDBNull(dr("CustomerID")) Then CustomerID = CInt(dr("CustomerID"))
                        Call GetMyAgingBal(CustomerID, Me.FromDateTimePicker.Value.Date)

                        If Not IsDBNull(dr("TotalAmt")) Then
                            If TransTypeID = 5 Or TransTypeID = 11 Or TransTypeID = 22 Or TransTypeID = 27 Then
                                If CurrToHome Then
                                    Days30 = (dr("TotalAmt") * -1) / ExchangeRate
                                Else
                                    Days30 = (dr("TotalAmt") * -1) * ExchangeRate
                                End If
                            Else
                                If CurrToHome Then
                                    Days30 = dr("TotalAmt") / ExchangeRate
                                Else
                                    Days30 = dr("TotalAmt") * ExchangeRate
                                End If
                            End If
                        End If

                        Me.ListDataGridView(Me.dgvCustomerID.DisplayIndex, r).Value = CustomerID
                        Me.ListDataGridView(Me.dgvCustomerName.DisplayIndex, r).Value = Customer

                        Me.ListDataGridView(Me.dgv30days.DisplayIndex, r).Value = P30Sum
                        Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r).Value = P3060Sum
                        Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r).Value = P6090Sum
                        Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r).Value = P90Sum
                        Me.ListDataGridView(Me.dgvTotalDue.DisplayIndex, r).Value = P30Sum + P3060Sum + P6090Sum + P90Sum
                        Me.ListDataGridView(Me.dgvPastCreditDays.DisplayIndex, r).Value = PInvSum - (P30Sum + P3060Sum + P6090Sum + P90Sum)
                        Me.ListDataGridView(Me.dgvPastLimit.DisplayIndex, r).Value = PInvSum
                        Me.ListDataGridView(Me.dgvSerialNo.DisplayIndex, r).Value = (r + 1)

                        currNameID = CustomerID

                    End If

                End If

                Total30 += P30Sum
                Total60 += P3060Sum
                Total90 += P6090Sum
                Total90Plus += P90Sum
                TotInVAmt += PInvSum


            End While

            Me.ListDataGridView.Rows.Add()
            r += 1
            Me.ListDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.PeachPuff
            'Me.ListDataGridView.Rows(r).DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)

            Dim ks As Integer = 0
            Dim Rws As Integer = Me.ListDataGridView.RowCount
            Total30 = 0
            Total60 = 0
            Total90 = 0
            Total90Plus = 0
            TotInVAmt = 0
            TotPaid = 0

            Do While ks < Rws
                Total30 += Me.ListDataGridView(Me.dgv30days.DisplayIndex, ks).Value
                Total60 += Me.ListDataGridView(Me.dgv60Days.DisplayIndex, ks).Value
                Total90 += Me.ListDataGridView(Me.dgv90Days.DisplayIndex, ks).Value
                Total90Plus += Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, ks).Value
                TotInVAmt += Me.ListDataGridView(Me.dgvPastLimit.DisplayIndex, ks).Value
                TotPaid += Me.ListDataGridView(Me.dgvPastCreditDays.DisplayIndex, ks).Value
                ks += 1
            Loop

            Me.ListDataGridView(Me.dgvCustomerName.DisplayIndex, r).Value = "Totals"
            Me.ListDataGridView(Me.dgv30days.DisplayIndex, r).Value = Total30
            Me.ListDataGridView(Me.dgv60Days.DisplayIndex, r).Value = Total60
            Me.ListDataGridView(Me.dgv90Days.DisplayIndex, r).Value = Total90
            Me.ListDataGridView(Me.dgv90PlusDays.DisplayIndex, r).Value = Total90Plus

            Me.ListDataGridView(Me.dgvPastLimit.DisplayIndex, r).Value = TotInVAmt
            Me.ListDataGridView(Me.dgvPastCreditDays.DisplayIndex, r).Value = TotPaid
            Me.ListDataGridView(Me.dgvTotalDue.DisplayIndex, r).Value = Total90Plus + Total90 + Total60 + Total30

            StatementReady = True

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error Listing Transactions")
        End Try

    End Sub


    Dim P30Sum As Double = 0.0
    Dim P3060Sum As Double = 0.0
    Dim P6090Sum As Double = 0.0
    Dim P90Sum As Double = 0.0

    Dim PInvSum As Double = 0
    Dim PInv As Double = 0

    Private Sub GetMyAgingBal(ByVal MyID As Integer, ByVal Dated As Date)

        Dim Credits As Double = 0.0
        Dim amtDue As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim myAmt As Double = 0.0
        P30Sum = 0.0
        P3060Sum = 0.0
        P6090Sum = 0.0
        P90Sum = 0.0

        PInvSum = 0.0

        Dim TranstypeID As Integer = 0
        Dim amtT As Double = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand

        mySQLString = "SELECT Credits, AmtDue, Dated, TotalAmt, TransTypeID FROM Journal WHERE IsMemo = False And AmtDue > 0 And TableID = 1 And NameID = " & MyID & " And TransTypeID IN (1, 16)"
        Rows.CommandText = mySQLString
        Rows.Connection = con
        dr = Rows.ExecuteReader()
        Do While dr.Read()

            Credits = 0.0
            amtDue = 0.0
            myAmt = 0.0

            If Not dr("AmtDue") Is DBNull.Value Then amtDue = dr("AmtDue")
            If Not dr("Credits") Is DBNull.Value Then Credits = dr("Credits")
            If Not dr("Dated") Is DBNull.Value Then myDated = dr("Dated")

            'Added
            If Not dr("TransTypeID") Is DBNull.Value Then TranstypeID = dr("TransTypeID")
            If Not dr("TotalAmt") Is DBNull.Value Then amtT = dr("TotalAmt")

            If amtDue >= 0 Then myAmt = amtDue Else myAmt = 0

            If myDated.Date <= Dated.Date Then

                If DateDiff(DateInterval.Day, myDated, Date.Today()) < 30 Then
                    P30Sum += myAmt
                ElseIf DateDiff(DateInterval.Day, myDated, Date.Today()) >= 30 And DateDiff(DateInterval.Day, myDated, Date.Today()) < 60 Then
                    P3060Sum += myAmt
                ElseIf DateDiff(DateInterval.Day, myDated, Date.Today()) >= 60 And DateDiff(DateInterval.Day, myDated, Date.Today()) < 90 Then
                    P6090Sum += myAmt
                ElseIf DateDiff(DateInterval.Day, myDated, Date.Today()) >= 90 Then
                    P90Sum += myAmt
                End If

                If TranstypeID = 1 Then
                    PInvSum += amtT
                End If
            End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Dim Memo As String = String.Empty
    Dim CustMsg As String = String.Empty

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="myID"></param>
    ''' <remarks></remarks>
    Private Sub FillStatement(ByVal myID As Integer)

        Dim sql As String = "SELECT JournalID, Dated, JournalNo, ChequeNo, Memo, CustMsg, TotalAmt, AmtDue, DrCrID, TransTypeID, CurrencyID, StaffID (SELECT Surname FROM Users WHERE (Users.UsersID = Journal.StaffID)) AS Staff FROM Journal WHERE (TransTypeID IN (1, 5, 11, 22, 16, 27)) AND (TableID = 1) AND (NameID = " & myID & ") AND (Posted = True) AND (Active = True) ORDER BY Dated"

        Dim cmd As New OleDbCommand(sql, con)
        Dim dr As OleDbDataReader = Nothing

        Try

            If con.State = ConnectionState.Closed Then con.Open()
            dr = cmd.ExecuteReader
            Dim r As Integer = 0

            TransactionReady = False

            Dim TotalVal As Decimal = 0

            Me.StatementDataGridView.Rows.Clear()

            While dr.Read

                Dim JournalID As Integer = 0
                Dim Dated As Date
                Dim JournalNo As String = String.Empty
                Dim DrCrID As Integer = 0
                Dim CurrencyID As Integer = 0
                Dim TransTypeID As Integer = 0
                Dim TotalAmt As Decimal = 0
                Dim AmtDue As Decimal = 0
                Dim Staff As String = String.Empty
                Dim Typ As String = String.Empty

                Me.StatementDataGridView.Rows.Add()
                If Me.StatementDataGridView.Rows.Count Mod 2 = 0 Then
                    Me.StatementDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
                Else
                    Me.StatementDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
                End If

                If Not IsDBNull(dr("JournalID")) Then JournalID = dr("JournalID")
                If Not IsDBNull(dr("Dated")) Then Dated = dr("Dated")
                If Not IsDBNull(dr("JournalNo")) Then JournalNo = dr("JournalNo")
                If Not IsDBNull(dr("Memo")) Then Memo = dr("Memo")
                If Not IsDBNull(dr("CustMsg")) Then CustMsg = dr("CustMsg")
                If Not IsDBNull(dr("TotalAmt")) Then TotalAmt = CDec(dr("TotalAmt"))
                If Not IsDBNull(dr("AmtDue")) Then AmtDue = CDec(dr("AmtDue"))
                If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))
                If Not IsDBNull(dr("CurrencyID")) Then DrCrID = CInt(dr("CurrencyID"))
                If Not IsDBNull(dr("TransTypeID")) Then TransTypeID = CInt(dr("TransTypeID"))
                If Not IsDBNull(dr("Staff")) Then Staff = dr("Staff")

                If Not IsDBNull(dr("TotalAmt")) Then
                    TotalAmt = dr("TotalAmt")
                    If TransTypeID = 5 Or TransTypeID = 11 Or TransTypeID = 22 Or TransTypeID = 27 Then
                        TotalAmt = TotalAmt * -1
                    End If
                End If
                Select Case TransTypeID
                    Case 1 'Invoice
                        Typ = "Inv"
                    Case 5 'Payment Receive
                        Typ = "Pay"
                    Case 11 'Credit Memo
                        Typ = "CrN"
                    Case 16 'Opening Balance
                        Typ = "OBl"
                    Case 22 'Refunds
                        Typ = "Ref"
                    Case 27 'Contra-Entry
                        Typ = "Ctr"
                End Select

                Me.StatementDataGridView(Me.dgvCustomerIDState.DisplayIndex, r).Value = myID
                Me.StatementDataGridView(Me.dgvTransTypeID.DisplayIndex, r).Value = TransTypeID
                Me.StatementDataGridView(Me.dgvJournalID.DisplayIndex, r).Value = JournalID
                Me.StatementDataGridView(Me.dgvDated.DisplayIndex, r).Value = Dated.ToString("dd MMM yy")
                Me.StatementDataGridView(Me.dgvJournalNo.DisplayIndex, r).Value = JournalNo
                Me.StatementDataGridView(Me.dgvMemo.DisplayIndex, r).Value = Memo
                Me.StatementDataGridView(Me.dgvTotalAmount.DisplayIndex, r).Value = TotalAmt
                Me.StatementDataGridView(Me.dgvBalance.DisplayIndex, r).Value = AmtDue
                Me.StatementDataGridView(Me.dgvStaff.DisplayIndex, r).Value = Staff
                Me.StatementDataGridView(Me.dgvTransType.DisplayIndex, r).Value = Typ

                r += 1

                TotalVal += TotalAmt

            End While

            Me.StatementDataGridView.Rows.Add()
            'r += 1
            Me.StatementDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.PeachPuff
            'Me.StatementDataGridView.Rows(r).DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)

            Me.StatementDataGridView(Me.dgvDated.DisplayIndex, r).Value = "Total"
            Me.StatementDataGridView(Me.dgvTotalAmount.DisplayIndex, r).Value = TotalVal

            TransactionReady = True

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error Listing Transactions")
        End Try

    End Sub

    Dim t As Integer = 0

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="myID"></param>
    ''' <remarks></remarks>
    Private Sub FillTransactions(ByVal myID As Integer)

        Call FillJournalBS(myID)
        Call FillJournalPL(myID)

    End Sub

    Private Sub FillJournalBS(ByVal myID As Integer)

        Dim sql As String = "SELECT ItemID (SELECT ItemName FROM Items WHERE (Items.ItemID = JournalBS.ItemID)) AS Item, Rate, Quan, TaxAmt, TransTypeID, DrCrID FROM JournalBS WHERE (JournalID = " & myID & ") ORDER BY LastUpdated"

        Dim cmd As New OleDbCommand(Sql, con)
        Dim dr As OleDbDataReader = Nothing

        Try

            If con.State = ConnectionState.Closed Then con.Open()
            dr = cmd.ExecuteReader
            'Dim r As Integer = 0

            Me.TransactionDataGridView.Rows.Clear()
            t = 0
            Dim TotalVal As Decimal = 0

            While dr.Read

                Dim Item As String = "NoItem" 'String.Empty
                Dim Rate As Decimal = 0
                Dim Quan As Decimal = 0
                Dim Amount As Decimal = 0
                Dim TaxAmt As Decimal = 0
                Dim DrCrID As Integer = 0
                Dim CurrencyID As Integer = 1
                Dim TransTypeID As Integer = 0
                Dim Total As Decimal = 0


                Me.TransactionDataGridView.Rows.Add()
                If Me.TransactionDataGridView.Rows.Count Mod 2 = 0 Then
                    Me.TransactionDataGridView.Rows(t).DefaultCellStyle.BackColor = Color.Linen
                Else
                    Me.TransactionDataGridView.Rows(t).DefaultCellStyle.BackColor = Color.White
                End If

                If Not IsDBNull(dr("Item")) Then Item = dr("Item")
                If Not IsDBNull(dr("Rate")) Then Rate = dr("Rate")
                If Not IsDBNull(dr("Quan")) Then Quan = dr("Quan")
                If Not IsDBNull(dr("TaxAmt")) Then TaxAmt = CDec(dr("TaxAmt"))
                If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))
                '  If Not IsDBNull(dr("CurrencyID")) Then CurrencyID = CInt(dr("CurrencyID"))
                If Not IsDBNull(dr("TransTypeID")) Then TransTypeID = CInt(dr("TransTypeID"))

                Amount = Rate * Quan
                Total = Amount + TaxAmt
                'If TransTypeID = 5 Or TransTypeID = 11 Or TransTypeID = 22 Or TransTypeID = 27 Then
                '    Total = Total * -1
                'End If

                Me.TransactionDataGridView(Me.dgvItem.DisplayIndex, t).Value = Item
                Me.TransactionDataGridView(Me.dgvRate.DisplayIndex, t).Value = Rate
                Me.TransactionDataGridView(Me.dgvQuantity.DisplayIndex, t).Value = Quan
                Me.TransactionDataGridView(Me.dgvAmount.DisplayIndex, t).Value = Amount
                Me.TransactionDataGridView(Me.dgvTax.DisplayIndex, t).Value = TaxAmt
                Me.TransactionDataGridView(Me.dgvTotal.DisplayIndex, t).Value = Total

                TotalVal += Total

                t += 1

            End While

            If t > 0 Then
                Me.TransactionDataGridView.Rows.Add()
                't += 1
                Me.TransactionDataGridView.Rows(t).DefaultCellStyle.BackColor = Color.PeachPuff
                'Me.TransactionDataGridView.Rows(t).DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)

                Me.TransactionDataGridView(Me.dgvItem.DisplayIndex, t).Value = "Total"
                Me.TransactionDataGridView(Me.dgvTotal.DisplayIndex, t).Value = TotalVal
            End If

            Me.MessageTextBox.Text = CustMsg
            Me.MemoTextBox.Text = Memo

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error Listing Transactions")
        End Try

    End Sub

    Private Sub FillJournalPL(ByVal myID As Integer)

        Dim sql As String = "SELECT AccountID (SELECT Account FROM Accounts WHERE (Accounts.AccountID = JournalPL.AccountID)) AS Account, Description, Amount, TaxAmt, DrCrID FROM JournalPL WHERE (JournalID = " & myID & ") ORDER BY LastUpdated"

        Dim cmd As New OleDbCommand(sql, con)
        Dim dr As OleDbDataReader = Nothing
        Dim TotalVal As Decimal = 0

        Try

            If con.State = ConnectionState.Closed Then con.Open()
            dr = cmd.ExecuteReader
            Dim r As Integer = t

            'Me.TransactionDataGridView.Rows.Clear()

            While dr.Read

                Dim Account As String = String.Empty
                Dim Amount As Decimal = 0
                Dim TaxAmt As Decimal = 0
                Dim DrCrID As Integer = 0
                Dim CurrencyID As Integer = 1
                Dim Total As Decimal = 0

                Me.TransactionDataGridView.Rows.Add()
                If Me.TransactionDataGridView.Rows.Count Mod 2 = 0 Then
                    Me.TransactionDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.Linen
                Else
                    Me.TransactionDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.White
                End If

                If Not IsDBNull(dr("Account")) Then Account = dr("Account")
                If Not IsDBNull(dr("Amount")) Then Amount = dr("Amount")
                If Not IsDBNull(dr("TaxAmt")) Then TaxAmt = CDec(dr("TaxAmt"))
                If Not IsDBNull(dr("DrCrID")) Then DrCrID = CInt(dr("DrCrID"))
                If Not IsDBNull(dr("CurrencyID")) Then DrCrID = CInt(dr("CurrencyID"))

                Total = Amount + TaxAmt
                'If TransTypeID = 5 Or TransTypeID = 11 Or TransTypeID = 22 Or TransTypeID = 27 Then
                '    Total = Total * -1
                'End If

                Me.TransactionDataGridView(Me.dgvItem.DisplayIndex, t).Value = Account
                Me.TransactionDataGridView(Me.dgvRate.DisplayIndex, t).Value = 1
                Me.TransactionDataGridView(Me.dgvQuantity.DisplayIndex, t).Value = Amount
                Me.TransactionDataGridView(Me.dgvTax.DisplayIndex, t).Value = TaxAmt
                Me.TransactionDataGridView(Me.dgvTotal.DisplayIndex, t).Value = Total

                TotalVal += Total

                t += 1

            End While

            If t > r Then
                Me.TransactionDataGridView.Rows.Add()
                't += 1
                Me.TransactionDataGridView.Rows(r).DefaultCellStyle.BackColor = Color.PeachPuff
                'Me.TransactionDataGridView.Rows(r).DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)

                Me.TransactionDataGridView(Me.dgvItem.DisplayIndex, t).Value = "Total"
                Me.TransactionDataGridView(Me.dgvTotal.DisplayIndex, t).Value = TotalVal
            End If

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error Listing Transactions")
        End Try

    End Sub

    Private Sub RefreshButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshButton.Click

        'frmShown = False
        'Call FillCustomersActPosting()
        'Call FillCustomersActPosting()
        Call FillCustomersJournal()

        'hide these until when coded
        Me.TabControl.TabPages.Remove(Me.PaymentsPage)
        Me.TabControl.TabPages.Remove(Me.ItemsPage)
        Me.TabControl.TabPages.Remove(Me.TurnoverPage)
        Me.TabControl.TabPages.Remove(Me.ProfitabilityPage)
        Me.TabControl.TabPages.Remove(Me.NotesTabPage)
        Me.TabControl.TabPages.Remove(Me.ContactsPage)

    End Sub

    Private Sub ListDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ListDataGridView.CellLeave

        'If StatementReady Then Call CallStatement()

    End Sub

    Private Sub CallStatement()

        Dim myID As Integer = Me.ListDataGridView.CurrentRow.Cells(Me.dgvCustomerID.DisplayIndex).Value
        Call FillStatement(myID)

    End Sub

    'Private Sub ListDataGridView_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ListDataGridView.CellContentClick

    '    Dim myID As Integer = Me.ListDataGridView.CurrentRow.Cells(Me.dgvCustomerID.DisplayIndex).Value
    '    Call FillStatement(myID)

    'End Sub

    'Private Sub ListDataGridView_RowEnter(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ListDataGridView.RowEnter

    '    'If frmShown Then
    '    '    Dim myID As Integer = Me.ListDataGridView.CurrentRow.Cells(Me.dgvCustomerID.DisplayIndex).Value
    '    '    Call FillStatement(myID)
    '    'End If

    'End Sub

    'Private Sub StatementDataGridView_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles StatementDataGridView.CellContentClick

    'End Sub

    'Private Sub StatementDataGridView_RowEnter(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles StatementDataGridView.RowEnter

    '    'If frmShown Then
    '    '    Dim myID As Integer = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvTransactionID.DisplayIndex).Value
    '    '    Call FillTransactions(myID)
    '    'End If

    'End Sub

    'Private Sub ListDataGridView_SelectionChanged(sender As Object, e As System.EventArgs) Handles ListDataGridView.SelectionChanged

    '    Call CallStatement()

    'End Sub

    'Private Sub StatementDataGridView_SelectionChanged(sender As Object, e As System.EventArgs) Handles StatementDataGridView.SelectionChanged

    '    Call CallTransactions()

    'End Sub

    Private Sub StatementDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles StatementDataGridView.CellLeave

        ' If TransactionReady Then Call CallTransactions()

    End Sub

    Private Sub CallTransactions()

        Dim myID As Integer = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvJournalID.DisplayIndex).Value
        Call FillTransactions(myID)

    End Sub

    Private Sub ListDataGridView_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles ListDataGridView.CellMouseClick

        If StatementReady Then
            If Me.ListDataGridView.CurrentRow.Index < Me.ListDataGridView.Rows.Count - 1 Then
                Call CallStatement()
                Me.ClientNameLabel.Text = Me.ListDataGridView.CurrentRow.Cells(Me.dgvCustomerName.DisplayIndex).Value
                Me.TelEmailLabel.Text = Me.ListDataGridView.CurrentRow.Cells(Me.dgvTel.DisplayIndex).Value
            Else
                Me.StatementDataGridView.Rows.Clear()
                Me.ClientNameLabel.Text = ""
                Me.TelEmailLabel.Text = ""
            End If
        End If
        Me.TransactionDataGridView.Rows.Clear()
        Me.NameLabel.Text = ""
        Me.DateLabel.Text = ""
        Me.NoLabel.Text = ""
        Me.MessageTextBox.Text = ""
        Me.MemoTextBox.Text = ""

    End Sub

    Private Sub StatementDataGridView_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles StatementDataGridView.CellMouseClick

        If TransactionReady AndAlso Me.StatementDataGridView.CurrentRow.Index < Me.StatementDataGridView.Rows.Count - 1 Then

            Call CallTransactions()
            Me.NameLabel.Text = ""
            Me.DateLabel.Text = ""
            Me.NoLabel.Text = ""
            Me.MessageTextBox.Text = ""
            Me.MemoTextBox.Text = ""
            Me.TypeLabel.Text = ""
            Me.AmountLabel.Text = ""
            Me.TaxLabel.Text = ""
            Me.TotalLabel.Text = ""
            Me.NameLabel.Text = Me.ClientNameLabel.Text
            Me.DateLabel.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvDated.DisplayIndex).Value
            Me.NoLabel.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvJournalNo.DisplayIndex).Value
            Me.MemoTextBox.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvMemo.DisplayIndex).Value
            Me.MessageTextBox.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvCustMsg.DisplayIndex).Value
            Me.TypeLabel.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvTransType.DisplayIndex).Value
            Me.AmountLabel.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvAmt.DisplayIndex).Value
            Me.TaxLabel.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvTaxAmt.DisplayIndex).Value
            Me.TotalLabel.Text = Me.StatementDataGridView.CurrentRow.Cells(Me.dgvTotal.DisplayIndex).Value
        Else
            Me.TransactionDataGridView.Rows.Clear()
            Me.NameLabel.Text = ""
            Me.DateLabel.Text = ""
            Me.NoLabel.Text = ""
            Me.MessageTextBox.Text = ""
            Me.MemoTextBox.Text = ""
            Me.TypeLabel.Text = ""
            Me.AmountLabel.Text = ""
            Me.TaxLabel.Text = ""
            Me.TotalLabel.Text = ""
        End If

    End Sub
#Region "NotesTab"

    Private Sub DateButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateButton.Click

        Me.NotesRichTextBox.AppendText(Date.Today.ToString("dd MMM yy hh:mm"))

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Me.NotesDataGridView.Rows.Insert(0, 1)
        Me.NotesDataGridView.Rows(0).Selected = True
        Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNoteID.DisplayIndex).Value = 0
        Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNotesCustomerID.DisplayIndex).Value = Customerid
        Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNoteDate.DisplayIndex).Value = Date.Today.ToString("dd MMM yy hh:mm")
        Me.NotesRichTextBox.Text = ""
        Me.NotesRichTextBox.Enabled = True

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        Me.NotesRichTextBox.AppendText("")
        Me.NotesRichTextBox.Enabled = True

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'Dim con As New OleDbConnection()
        Dim NoteID As Integer = Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNoteID.DisplayIndex).Value
        Dim cmd As OleDbCommand = Nothing
        Dim sql As String = "DELETE FROM CustomerNotes WHERE NoteID = " & NoteID

        If con.State = ConnectionState.Closed Then con.Open()
        cmd.CommandText = sql
        cmd.Connection = con
        Dim del As Integer = cmd.ExecuteNonQuery()
        If del > 0 Then
            MainMDI.StatusLabel.Text = "Customer Note Deleted"
        Else
            MainMDI.StatusLabel.Text = "Customer Note could not be deleted"
        End If
        con.Close()

    End Sub

    Private Sub CancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelButton.Click


    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim NoteID As Integer = Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNoteID.DisplayIndex).Value
        Dim Note As String = ""
        If Not String.IsNullOrEmpty(Me.NotesRichTextBox.Text) Then Note = Me.NotesRichTextBox.Text
        Dim Dated As Date = Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNoteDate.DisplayIndex).Value

        Call SaveCustomerNote(NoteID, CustomerID, Note, Dated)

    End Sub

    ''' <summary>
    ''' Inserts new CustomerNote if NoteID value passed = 0; Updates existing CustomerNote if NoteID value passed > 0
    ''' </summary>
    ''' <param name="NoteID"></param>
    ''' <param name="CustomerID"></param>
    ''' <param name="Note"></param>
    ''' <param name="Dated"></param>
    ''' <returns>1 = Save Successful; 0 Save Failed</returns>
    ''' <remarks>All required fields should be passed. NoteID </remarks>
    Public Function SaveCustomerNote( _
                           ByVal NoteID As Integer, _
                           ByVal CustomerID As Integer, _
                           ByVal Note As String, _
                           ByVal Dated As Date
                           )

        Dim result As Integer = 0
        Dim Query As String = String.Empty

        If NoteID > 0 Then
            Query = "UPDATE [CustomerNote] SET " & _
                "  [NoteID] = @NoteID" & _
                ", [CustomerID] = @CustomerID" & _
                ", [Note] = @Note" & _
                ", [Dated] = @Dated" & _
                " WHERE ([NoteID] = @NoteID)"
        Else
            Query = "INSERT INTO [CustomerNote] " & _
                "(" & _
                    "  [CustomerID]" & _
                    ", [Note]" & _
                    ", [Dated]" & _
                ") Values (" & _
                    "  @CustomerID" & _
                    ", @Note" & _
                    ", @Dated" & _
                ")"
        End If

        'Dim GetConString As String = Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\Accounts.accdb"
        Dim cn As OleDbConnection = New OleDbConnection(GetConString)

        Try

            Using cmd As New OleDbCommand(Query, cn)

                cmd.Parameters.AddWithValue("@CustomerID", OleDbType.Integer).Value = CustomerID
                cmd.Parameters.AddWithValue("@Note", OleDbType.VarWChar).Value = Note
                cmd.Parameters.AddWithValue("@Dated", OleDbType.DBTimeStamp).Value = Dated
                If NoteID > 0 Then cmd.Parameters.AddWithValue("@NoteID", OleDbType.Integer).Value = NoteID

                If cn.State = ConnectionState.Closed Then cn.Open()
                result = cmd.ExecuteNonQuery()

                If result = 0 Then

                    Dim err As New ErrorForm
                    err.ErrorTextBox.Text = "The CustomerNote could not be saved" & vbCr
                    err.QueryLabel.Text = "Would you like to send this error log to Mambo Software?"

                    'If isDebug Then

                    Dim r As Integer = 0
                    For i = 0 To cmd.Parameters.Count - 1

                        err.errDataGridView.Rows.Add()

                        err.errDataGridView(err.dgvSNo.DisplayIndex, i).Value = i + 1
                        err.errDataGridView(err.dgvField.DisplayIndex, i).Value = cmd.Parameters(i).ParameterName
                        err.errDataGridView(err.dgvDataType.DisplayIndex, i).Value = cmd.Parameters(i).DbType
                        err.errDataGridView(err.dgvSize.DisplayIndex, i).Value = cmd.Parameters(i).Size
                        err.errDataGridView(err.dgvSupplied.DisplayIndex, i).Value = cmd.Parameters(i).Value

                    Next

                    'End If

                    err.ShowDialog()
                    If err.DialogResult = DialogResult.Yes Then
                        'send email to Mambo Software
                    End If
                    'err.Close()
                    Return 0
                Else
                    'MainMDI.StatusLabel.Text = "Adding CustomerNote failed"
                End If

            End Using

        Catch ex As Exception

            Dim err As DialogResult = MessageBox.Show(ex.Message, "Insert CustomerNote Error", MessageBoxButtons.YesNo, _
                            MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)

            'save error to error log file

            If err = DialogResult.Yes Then 'send email to Mambo Software
                err = True
            End If

        Finally

            If cn.State = ConnectionState.Open Then cn.Close()

        End Try

        Return result

    End Function

    Private Sub NotesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles NotesDataGridView.CellContentClick

        'if a new row is being left before saving ask user to save, otherwise delete row
        'If Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNoteID.DisplayIndex).Value = 0 then
        Dim NoteID As Integer = Me.NotesDataGridView.CurrentRow.Cells(Me.dgvNoteID.DisplayIndex).Value
        If NoteID > 0 Then Me.NotesRichTextBox.Text = GetFieldVal("CustomerNotes", "Notes", "NoteID") Else NotesRichTextBox.Text = ""
    End Sub

#End Region

    Private Sub ListDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ListDataGridView.CellContentClick

    End Sub

    Private Sub ListDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ListDataGridView.DataError

    End Sub

    Private Sub StatementDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles StatementDataGridView.CellContentClick

    End Sub

    Private Sub StatementDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles StatementDataGridView.DataError

    End Sub

    Private Sub TransactionDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TransactionDataGridView.CellContentClick

    End Sub

    Private Sub TransactionDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles TransactionDataGridView.DataError

    End Sub

    Private Sub ReportsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportsToolStripMenuItem.Click
        If Me.ListDataGridView.RowCount - 1 = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ListDataGridView.CurrentRow.Cells(Me.dgvCustomerID.DisplayIndex).Value

            rptDateSelectRlt = 0

            SelectCustomer.CustomerID = MyID
            SelectCustomer.ShowDialog()
            'SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmCustomerStatement.Close()
                MySelectID = MyID
                MyStartDate = rptStartDate
                MyEndDate = rptEndDate
                ''call the form with the report
                Call OpenChildForm(frmCustomerStatement)

                MainMDI.StatusLabel.Text = "Member Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
            End If

        End If
    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click

    End Sub


    Private Sub ExportButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ExportButton.Click

        Try
            If ListDataGridView.Rows.Count = 0 OrElse ListDataGridView.Rows.Count = 1 AndAlso ListDataGridView.Rows(0).IsNewRow Then
                MessageBox.Show("No data to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Using saveDialog As New SaveFileDialog()
                saveDialog.Filter = "PDF Files|*.pdf"
                saveDialog.Title = "Save PDF Report"
                saveDialog.FileName = "Members_Transactions_Report_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".pdf"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    Cursor = Cursors.WaitCursor
                    GeneratePDFReport(saveDialog.FileName)
                    Cursor = Cursors.Default

                    MessageBox.Show("PDF report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    If MessageBox.Show("Do you want to open the PDF file?", "Open PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        Process.Start(saveDialog.FileName)
                    End If
                End If
            End Using

        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error generating PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GeneratePDFReport(ByVal filePath As String)
        Dim document As New iTextSharp.text.Document(iTextSharp.text.PageSize.A4)
        Dim writer As iTextSharp.text.pdf.PdfWriter = iTextSharp.text.pdf.PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

        document.Open()

        ' Add title
        Dim titleFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 16, iTextSharp.text.BaseColor.BLUE)
        Dim title As New iTextSharp.text.Paragraph("Members Contributions Report", titleFont)
        title.Alignment = iTextSharp.text.Element.ALIGN_CENTER
        title.SpacingAfter = 10.0F
        document.Add(title)

        ' Add date
        Dim dateFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 10, iTextSharp.text.BaseColor.BLACK)
        Dim dateText As New iTextSharp.text.Paragraph("Generated on: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), dateFont)
        dateText.Alignment = iTextSharp.text.Element.ALIGN_CENTER
        dateText.SpacingAfter = 15.0F
        document.Add(dateText)

        ' Create table with 6 columns
        Dim columnCount As Integer = 6
        Dim dataTable As New iTextSharp.text.pdf.PdfPTable(columnCount)
        dataTable.WidthPercentage = 100
        dataTable.SpacingBefore = 10.0F
        dataTable.SpacingAfter = 10.0F

        ' Set column widths
        Dim columnWidths As Single() = New Single() {8.0F, 25.0F, 15.0F, 15.0F, 15.0F, 15.0F}
        dataTable.SetWidths(columnWidths)

        ' Add table headers - using simple blue color
        Dim headerFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 9, iTextSharp.text.BaseColor.WHITE)
        Dim headerColor As New iTextSharp.text.BaseColor(70, 130, 180) ' Simple steel blue

        Dim headers As String() = New String() {"S/No.", "MemberName", "MobileNo", "Total", "Paid", "Bal"}
        For i As Integer = 0 To headers.Length - 1
            Dim cell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(headers(i), headerFont))
            cell.BackgroundColor = headerColor
            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER
            cell.Padding = 4.0F
            dataTable.AddCell(cell)
        Next

        ' Add data rows
        Dim dataFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 8, iTextSharp.text.BaseColor.BLACK)
        Dim rowIndex As Integer = 0

        For Each row As DataGridViewRow In ListDataGridView.Rows
            If Not row.IsNewRow Then
                ' Get values from specific columns
                Dim serialNo As String = If(row.Cells("dgvSerialNo").Value Is Nothing, "", row.Cells("dgvSerialNo").Value.ToString())
                Dim customerName As String = If(row.Cells("dgvCustomerName").Value Is Nothing, "", row.Cells("dgvCustomerName").Value.ToString())
                Dim tel As String = If(row.Cells("dgvTel").Value Is Nothing, "", row.Cells("dgvTel").Value.ToString())
                Dim pastLimit As String = If(row.Cells("dgvPastLimit").Value Is Nothing, "", row.Cells("dgvPastLimit").Value.ToString())
                Dim pastCreditDays As String = If(row.Cells("dgvPastCreditDays").Value Is Nothing, "", row.Cells("dgvPastCreditDays").Value.ToString())
                Dim totalDue As String = If(row.Cells("dgvTotalDue").Value Is Nothing, "", row.Cells("dgvTotalDue").Value.ToString())
                ' Check if this is the total row
                Dim isTotalRow As Boolean = (customerName = "Total" OrElse String.IsNullOrEmpty(serialNo))

                ' Format numeric values
                If IsNumeric(totalDue) Then totalDue = Format(Convert.ToDecimal(totalDue), "N2")
                If IsNumeric(pastCreditDays) Then pastCreditDays = Format(Convert.ToDecimal(pastCreditDays), "N2")
                If IsNumeric(pastLimit) Then pastLimit = Format(Convert.ToDecimal(pastLimit), "N2")

                ' Create cells
                Dim cells As String() = New String() {serialNo, customerName, tel, pastLimit, pastCreditDays, totalDue}

                For i As Integer = 0 To cells.Length - 1
                    Dim pdfCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(cells(i), dataFont))
                    pdfCell.Padding = 3.0F

                    ' Style for total row
                    If isTotalRow Then
                        pdfCell.BackgroundColor = New iTextSharp.text.BaseColor(255, 215, 0) ' Gold for total
                    Else
                        ' Alternate row colors
                        If rowIndex Mod 2 = 0 Then
                            pdfCell.BackgroundColor = New iTextSharp.text.BaseColor(245, 245, 245)
                        End If
                    End If

                    dataTable.AddCell(pdfCell)
                Next

                rowIndex += 1
            End If
        Next

        document.Add(dataTable)

        ' Add signing space
        AddSigningSpace(document)

        document.Close()
        writer.Close()
    End Sub

    Private Sub AddSigningSpace(ByVal document As iTextSharp.text.Document)
        document.Add(New iTextSharp.text.Paragraph(" "))
        document.Add(New iTextSharp.text.Paragraph(" "))

        Dim prepFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 10, iTextSharp.text.BaseColor.BLACK)

        ' Prepared By
        Dim prepText As String = "Prepared By __________________________ Dated: " & DateTime.Now.ToString("dd/MM/yyyy") & " Sign_______________"
        Dim prepParagraph As New iTextSharp.text.Paragraph(prepText, prepFont)
        prepParagraph.SpacingAfter = 15.0F
        document.Add(prepParagraph)

        ' Approved By
        Dim apprText As String = "Approved By: _________________________ Dated: " & DateTime.Now.ToString("dd/MM/yyyy") & " Sign_______________"
        Dim apprParagraph As New iTextSharp.text.Paragraph(apprText, prepFont)
        apprParagraph.SpacingAfter = 15.0F
        document.Add(apprParagraph)

        ' Report timestamp
        Dim reportTimeFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_OBLIQUE, 8, iTextSharp.text.BaseColor.GRAY)
        Dim reportTimeText As String = "Report generated on: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
        Dim reportTimeParagraph As New iTextSharp.text.Paragraph(reportTimeText, reportTimeFont)
        reportTimeParagraph.Alignment = iTextSharp.text.Element.ALIGN_RIGHT
        document.Add(reportTimeParagraph)
    End Sub

    Private Function IsNumeric(ByVal value As String) As Boolean
        If String.IsNullOrEmpty(value) Then Return False
        Dim result As Decimal
        Return Decimal.TryParse(value, result)
    End Function
End Class