Imports System.Data.OleDb
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Drawing
Imports System.Globalization
Imports System.Text

Public Class FinancialReportForm
    Inherits Form

    ' Form Controls
    Private WithEvents dgvReport As DataGridView
    Private WithEvents btnShowChart As Button
    Private WithEvents btnCompare As Button
    Private WithEvents lstYears As CheckedListBox
    Private WithEvents lstMonths As CheckedListBox

    Private WithEvents lstAccounts As CheckedListBox
    Private WithEvents chkBusinessFunds As CheckBox
    Private WithEvents radReceipts As RadioButton
    Private WithEvents radExpenses As RadioButton
    Private WithEvents radComparison As RadioButton
    Private WithEvents StartDateDateTimePicker As DateTimePicker
    Private WithEvents EndDateDateTimePicker As DateTimePicker

    ' Data Structures
    Private openingBalances As Dictionary(Of Integer, Decimal)
    Private accountHierarchy As Dictionary(Of Integer, Integer)
    Private accountGroups As Dictionary(Of Integer, DataRow())

    ' Constants
    Private Const TRUST_FUND_KEY As Integer = -1
    Private Const THANKSGIVING_CHURCH_KEY As Integer = -2
    Private ReadOnly TrustFundAccounts As Integer() = {84, 85, 86, 87, 88}
    Private ReadOnly ThanksgivingENFAccounts As Integer() = {84, 86, 87, 88}

    Public Sub New()
        SetupCustomControls()
        LoadInitialData()
    End Sub

    Private Sub SetupCustomControls()
        ' Basic form setup
        Me.Text = "Business Accounts Analytics"
        Me.WindowState = FormWindowState.Maximized

        ' Date Range
        StartDateDateTimePicker = New DateTimePicker With {
            .Location = New Point(20, 20),
            .Width = 120,
            .Format = DateTimePickerFormat.Short
        }
        EndDateDateTimePicker = New DateTimePicker With {
            .Location = New Point(150, 20),
            .Width = 120,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Today
        }

        ' Year selection (now as CheckedListBox)
        lstYears = New CheckedListBox With {
            .Location = New Point(20, 60),
            .Width = 120,
            .Height = 150,
            .CheckOnClick = True
        }

        ' Year selection (now as CheckedListBox)
        lstMonths = New CheckedListBox With {
            .Location = New Point(20, 220),
            .Width = 120,
            .Height = 150,
            .CheckOnClick = True
        }

        ' Accounts list
        lstAccounts = New CheckedListBox With {
            .Location = New Point(20, 460),
            .Width = 200,
            .Height = 300,
            .CheckOnClick = True
        }

        ' Report type
        chkBusinessFunds = New CheckBox With {
            .Text = "Business Funds Report",
            .Location = New Point(240, 60),
            .Checked = True
        }

        ' View options
        radReceipts = New RadioButton With {
            .Text = "Receipts",
            .Location = New Point(240, 90),
            .Checked = True
        }
        radExpenses = New RadioButton With {
            .Text = "Expenses",
            .Location = New Point(240, 120)
        }
        radComparison = New RadioButton With {
            .Text = "Comparison",
            .Location = New Point(240, 150)
        }

        ' Buttons
        btnShowChart = New Button With {
            .Text = "Show Chart",
            .Location = New Point(240, 190),
            .Width = 120
        }
        btnCompare = New Button With {
            .Text = "Compare Selected",
            .Location = New Point(240, 230),
            .Width = 120
        }

        ' DataGridView
        dgvReport = New DataGridView With {
            .Location = New Point(380, 20),
            .Anchor = AnchorStyles.Left Or AnchorStyles.Top Or AnchorStyles.Right Or AnchorStyles.Bottom,
            .Width = Me.ClientSize.Width - 400,
            .Height = Me.ClientSize.Height - 40
        }

        ' Add controls to form
        Me.Controls.AddRange({
            StartDateDateTimePicker, EndDateDateTimePicker,
            lstYears, lstMonths, lstAccounts, chkBusinessFunds,
            radReceipts, radExpenses, radComparison,
            btnShowChart, btnCompare, dgvReport
        })
    End Sub

    Private Sub LoadMonths()
        lstMonths.Items.Clear()

        For m As Integer = 1 To 12
            Dim monthName As String = Microsoft.VisualBasic.MonthName(m, True) ' Jan, Feb, ...
            lstMonths.Items.Add(monthName, True)
        Next
    End Sub

    Private Sub LoadInitialData()
        ' Load years (last 5 years)
        For year As Integer = DateTime.Now.Year - 2 To DateTime.Now.Year
            lstYears.Items.Add(year)
        Next
        ' Select current year by default
        If lstYears.Items.Count > 0 Then
            lstYears.SetItemChecked(lstYears.Items.Count - 1, True)
        End If

        Call LoadMonths()


        ' Load business accounts (always checked)
        lstAccounts.Items.Add("ENF TrustFund", True)
        lstAccounts.Items.Add("Church Budget Fund", True)
        lstAccounts.Items.Add("Development Fund", True)
        lstAccounts.Items.Add("Other Church Funds", True)

        ' Load other accounts from database
        LoadRegularAccounts()

    End Sub

    Private Sub LoadRegularAccounts()
        Try
            Dim dtAccounts As DataTable = GetAccountsFromDB()
            For Each row As DataRow In dtAccounts.Rows
                lstAccounts.Items.Add(row("Account").ToString(), False)
            Next
        Catch ex As Exception
            MessageBox.Show("Error loading accounts: " & ex.Message)
        End Try
    End Sub

    Private Function GetAccountsFromDB() As DataTable
        Dim dt As New DataTable()
        Using conn As New OleDbConnection(GetConString())
            Dim cmd As New OleDbCommand(
                "SELECT AccountID, Account FROM Accounts WHERE AccountTypeID = 5 AND AccountID NOT IN (2,5,89)", conn)
            conn.Open()
            dt.Load(cmd.ExecuteReader())
        End Using
        Return dt
    End Function

    Private Sub btnCompare_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCompare.Click
        ' Process data
        Dim dtData As DataTable = GetContributionDataAll()

        openingBalances = GetOpeningBalances()
        accountHierarchy = GetAccountHierarchy(dtData)
        accountGroups = GroupDataByAccount(dtData)

        CompareSelectedAccounts()
    End Sub

    Private Sub CompareSelectedAccounts()
        ' Validate at least one year is selected
        If lstYears.CheckedItems.Count = 0 Then
            MessageBox.Show("Please select at least one year")
            Return
        End If


        ' Validate at least one account is selected
        If lstAccounts.CheckedItems.Count = 0 Then
            MessageBox.Show("Please select at least one account")
            Return
        End If

        ' Get data from database
        Dim dtData As DataTable = GetContributionDataAll()

        If dtData Is Nothing OrElse dtData.Rows.Count = 0 Then
            MessageBox.Show("No data found for selected criteria")
            Return
        End If

        ' Process data
        openingBalances = GetOpeningBalances()
        accountHierarchy = GetAccountHierarchy(dtData)
        accountGroups = GroupDataByAccount(dtData)

        ' Initialize grid
        dgvReport.Rows.Clear()
        SetupDataGridViewColumns()

        ' Process accounts
        Dim serialNo As Integer = 1
        Dim grandTotal As New AccountTotals()

        If chkBusinessFunds.Checked Then
            ' Process business funds with monthly breakdown
            serialNo = ProcessBusinessFundsWithMonths(serialNo, grandTotal)
        Else
            ' Process regular accounts
            For Each account As String In lstAccounts.CheckedItems
                Dim accountId As Integer = GetAccountIdByName(account)
                If accountId > 0 Then
                    serialNo = ProcessAccount(accountId, account, serialNo, grandTotal)
                End If
            Next
        End If

        ' Add totals row
        AddTotalsRow(grandTotal)
    End Sub

    Private Function ProcessAccount(ByVal accountId As Integer,
                              ByVal accountName As String,
                              ByVal serialNo As Integer,
                              ByRef grandTotal As AccountTotals) As Integer
        ' Check if we have data for this account
        If Not accountGroups.ContainsKey(accountId) Then Return serialNo

        ' Create totals for this account
        Dim accountTotal As New AccountTotals()
        accountTotal.AccountName = accountName

        ' Get opening balance if it exists
        accountTotal.Opening = If(openingBalances.ContainsKey(accountId), openingBalances(accountId), 0D)

        ' Process all transactions for this account
        For Each row As DataRow In accountGroups(accountId)
            Dim amount As Decimal = CDec(row("Amount"))
            Dim transTypeID As Integer = CInt(row("TransTypeID"))
            Dim drCrID As Integer = CInt(row("DrCrID"))

            ' Categorize as receipt or payment
            Select Case transTypeID
                Case 27 ' Receipt
                    accountTotal.Receipts += amount
                Case 14, 30 ' Payment
                    accountTotal.Payments += amount
                Case 29 ' Adjustable transaction
                    If drCrID = 2 Then ' Credit (receipt)
                        accountTotal.Receipts += amount
                    Else ' Debit (payment)
                        accountTotal.Payments += amount
                    End If
            End Select
        Next

        ' Calculate closing balance
        accountTotal.Balance = accountTotal.Opening + accountTotal.Receipts - accountTotal.Payments

        ' Add row to DataGridView
        AddAccountRow(serialNo, accountName, accountTotal)

        ' Update grand totals
        UpdateGrandTotals(grandTotal, accountTotal)

        ' Return next serial number
        Return serialNo + 1
    End Function

    Private Function GetContributionDataAllA() As DataTable
        Dim connectionString As String = GetConString()

        ' Get selected years
        Dim selectedYears As New List(Of Integer)
        For Each year As Object In lstYears.CheckedItems
            selectedYears.Add(CInt(year))
        Next

        ' Get selected months (as numbers)
        Dim selectedMonths As New List(Of Integer)
        For Each month As Object In lstMonths.CheckedItems
            selectedMonths.Add(GetMonthNumber(month.ToString()))
        Next

        ' Validate
        If selectedYears.Count = 0 OrElse selectedMonths.Count = 0 Then
            MessageBox.Show("Please select at least one month and one year.")
            Return Nothing
        End If

        ' Build SQL
        Dim query As New StringBuilder()
        query.AppendLine("SELECT ")
        query.AppendLine("  a.AccountID, ")
        query.AppendLine("  a.Account, ")
        query.AppendLine("  a.SubAccount, ")
        query.AppendLine("  a.MainAccount, ")
        query.AppendLine("  a.AccountTypeID, ")
        query.AppendLine("  c.Amount, ")
        query.AppendLine("  c.DrCrID, ")
        query.AppendLine("  c.TransTypeID, ")
        query.AppendLine("  c.Dated ")
        query.AppendLine("FROM Accounts a ")
        query.AppendLine("JOIN ActivityContributionsQ c ON a.AccountID = c.AccountID ")
        query.AppendLine("WHERE a.AccountTypeID = 5 ")
        query.AppendLine("  AND a.AccountID NOT IN (89, 2, 5) ")

        ' Add date range filters for each (month, year) pair
        Dim dateFilters As New List(Of String)
        For Each y As Integer In selectedYears
            For Each m As Integer In selectedMonths
                Dim startDate As DateTime = New DateTime(y, m, 1)
                Dim endDate As DateTime = startDate.AddMonths(1).AddSeconds(-1)
                dateFilters.Add(String.Format(
                    "(c.Dated >= #{0:yyyy-MM-dd}# AND c.Dated <= #{1:yyyy-MM-dd HH:mm:ss}#)", startDate, endDate))
            Next
        Next

        If dateFilters.Count > 0 Then
            query.AppendLine("  AND (" & String.Join(" OR ", dateFilters) & ")")
        End If

        query.AppendLine("ORDER BY a.AccountID, c.Dated")

        Using conn As New OleDbConnection(connectionString)
            Try
                conn.Open()
                Dim cmd As New OleDbCommand(query.ToString(), conn)

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                Return dt

            Catch ex As Exception
                MessageBox.Show("Error loading contribution data: " & ex.Message)
                Return Nothing
            End Try
        End Using
    End Function

    Private Function GetContributionDataAll() As DataTable
        Dim connectionString As String = GetConString()

        ' Collect selected years
        Dim selectedYears As New List(Of Integer)
        For Each year As Object In lstYears.CheckedItems
            selectedYears.Add(CInt(year))
        Next

        ' Collect selected months (convert to numbers)
        Dim selectedMonths As New List(Of Integer)
        For Each month As Object In lstMonths.CheckedItems
            selectedMonths.Add(GetMonthNumber(month.ToString()))
        Next

        ' Validate selection
        If selectedYears.Count = 0 OrElse selectedMonths.Count = 0 Then
            MessageBox.Show("Please select at least one month and one year.")
            Return Nothing
        End If

        ' Build SQL query
        Dim query As New StringBuilder()
        query.AppendLine("SELECT ")
        query.AppendLine("  Accounts.AccountID, ")
        query.AppendLine("  Accounts.Account, ")
        query.AppendLine("  Accounts.SubAccount, ")
        query.AppendLine("  Accounts.MainAccount, ")
        query.AppendLine("  Accounts.AccountTypeID, ")
        query.AppendLine("  ActivityContributionsQ.Amount, ")
        query.AppendLine("  ActivityContributionsQ.DrCrID, ")
        query.AppendLine("  ActivityContributionsQ.TransTypeID, ")
        query.AppendLine("  ActivityContributionsQ.Dated ")
        query.AppendLine("FROM Accounts ")
        query.AppendLine("INNER JOIN ActivityContributionsQ ON Accounts.AccountID = ActivityContributionsQ.AccountID ")
        query.AppendLine("WHERE Accounts.AccountTypeID = 5 ")
        query.AppendLine("  AND Accounts.AccountID NOT IN (89, 2, 5) ")

        ' Build dynamic month/year filters using Dated range
        Dim dateFilters As New List(Of String)
        For Each y As Integer In selectedYears
            For Each m As Integer In selectedMonths
                Dim startDate As DateTime = New DateTime(y, m, 1)
                Dim endDate As DateTime = startDate.AddMonths(1).AddSeconds(-1)

                dateFilters.Add(String.Format(
                    "(ActivityContributionsQ.Dated >= #{0:yyyy-MM-dd}# AND ActivityContributionsQ.Dated <= #{1:yyyy-MM-dd HH:mm:ss}#)",
                    startDate, endDate))
            Next
        Next

        If dateFilters.Count > 0 Then
            query.AppendLine("  AND (" & String.Join(" OR ", dateFilters) & ")")
        End If

        query.AppendLine("ORDER BY Accounts.AccountID, ActivityContributionsQ.Dated")

        ' Execute the query
        Using conn As New OleDbConnection(connectionString)
            Try
                conn.Open()
                Dim cmd As New OleDbCommand(query.ToString(), conn)

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                Return dt

            Catch ex As Exception
                MessageBox.Show("Error loading contribution data: " & ex.Message)
                Return Nothing
            End Try
        End Using
    End Function

    Private Function GetMonthNumber(ByVal monthName As String) As Integer
        Return DateTime.ParseExact(monthName, "MMM", System.Globalization.CultureInfo.InvariantCulture).Month
    End Function
    Private Function GetOpeningBalances() As Dictionary(Of Integer, Decimal)
        Dim balances As New Dictionary(Of Integer, Decimal)()
        Dim connectionString As String = GetConString()
        Dim startDate As DateTime = StartDateDateTimePicker.Value.Date

        ' Access version using IIf() instead of CASE WHEN
        Dim query As String = "SELECT  AccountID, SUM(IIf(DrCrID = 1, -Amount, Amount)) AS Balance  FROM(ActivityContributionsQ) WHERE Dated < @StartDate AND AccountTypeID = 5 GROUP BY AccountID"
        

    Using conn As New OleDbConnection(connectionString)
        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@StartDate", startDate)
            conn.Open()
            Using reader As OleDbDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Dim accountID As Integer = CInt(reader("AccountID"))
                    Dim balance As Decimal = CDec(reader("Balance"))
                    balances(accountID) = balance
                        End While
                    End Using
                End Using
            End Using

    Return balances
    End Function

    Private Function GetAccountHierarchy(ByVal dt As DataTable) As Dictionary(Of Integer, Integer)
        Dim hierarchy As New Dictionary(Of Integer, Integer)()
        Dim subAccountRows() As DataRow = dt.Select("SubAccount = True")

        For Each row As DataRow In subAccountRows
            Dim accountID As Integer = CInt(row("AccountID"))
            Dim mainAccountID As Integer = CInt(row("MainAccount"))
            If Not hierarchy.ContainsKey(accountID) Then
                hierarchy.Add(accountID, mainAccountID)
            End If
        Next

        Return hierarchy
    End Function

    Private Function GroupDataByAccount(ByVal dt As DataTable) As Dictionary(Of Integer, DataRow())
        Dim groups As New Dictionary(Of Integer, DataRow())()
        Dim dv As New DataView(dt)
        dv.Sort = "AccountID"

        Dim i As Integer = 0
        While i < dv.Count
            Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
            Dim accountRows As New List(Of DataRow)

            While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                accountRows.Add(dv(i).Row)
                i += 1
            End While

            groups.Add(currentAccountID, accountRows.ToArray())
        End While

        Return groups
    End Function

    Private Sub SetupDataGridViewColumns()
        dgvReport.Columns.Clear()

        ' Add basic columns
        dgvReport.Columns.Add("colNo", "S/No")
        dgvReport.Columns("colNo").Width = 50
        dgvReport.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgvReport.Columns.Add("colAccount", "Account")
        dgvReport.Columns("colAccount").DefaultCellStyle.BackColor = Color.LightBlue

        ' Add columns based on view mode
        If radReceipts.Checked Then
            SetupReceiptsColumns()
        ElseIf radExpenses.Checked Then
            SetupExpensesColumns()
        Else
            SetupComparisonColumns()
        End If
    End Sub

    Private Sub SetupReceiptsColumns()
        ' Opening balance
        Dim openingCol = dgvReport.Columns.Add("colOpening", "Opening")
        openingCol.DefaultCellStyle.BackColor = Color.LightYellow
        openingCol.DefaultCellStyle.Format = "#,##0.00"
        openingCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        ' Monthly receipts
        For m As Integer = 1 To 12
            Dim monthName = GetMonthName(m)
            Dim col = dgvReport.Columns.Add("colR_" & monthName, monthName)
            col.DefaultCellStyle.BackColor = Color.LightGreen
            col.DefaultCellStyle.Format = "#,##0.00"
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Next

        ' Total receipts
        Dim totalCol = dgvReport.Columns.Add("colTotalReceipts", "Total")
        totalCol.DefaultCellStyle.BackColor = Color.LightGreen
        totalCol.DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
        totalCol.DefaultCellStyle.Format = "#,##0.00"
        totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub SetupExpensesColumns()
        ' Monthly payments
        For m As Integer = 1 To 12
            Dim monthName = GetMonthName(m)
            Dim col = dgvReport.Columns.Add("colP_" & monthName, monthName)
            col.DefaultCellStyle.BackColor = Color.LightCoral
            col.DefaultCellStyle.Format = "#,##0.00"
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Next

        ' Total payments
        Dim totalCol = dgvReport.Columns.Add("colTotalPayments", "Total")
        totalCol.DefaultCellStyle.BackColor = Color.LightCoral
        totalCol.DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
        totalCol.DefaultCellStyle.Format = "#,##0.00"
        totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub SetupComparisonColumns()
        ' Opening balance
        Dim openingCol = dgvReport.Columns.Add("colOpening", "Opening")
        openingCol.DefaultCellStyle.BackColor = Color.LightYellow
        openingCol.DefaultCellStyle.Format = "#,##0.00"
        openingCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        ' Monthly columns (Receipts, Payments, Difference)
        For m As Integer = 1 To 12
            Dim monthName = GetMonthName(m)

            ' Receipts
            Dim rCol = dgvReport.Columns.Add("colR_" & monthName, monthName & " (R)")
            rCol.DefaultCellStyle.BackColor = Color.LightGreen
            rCol.DefaultCellStyle.Format = "#,##0.00"
            rCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

            ' Payments
            Dim pCol = dgvReport.Columns.Add("colP_" & monthName, monthName & " (P)")
            pCol.DefaultCellStyle.BackColor = Color.LightCoral
            pCol.DefaultCellStyle.Format = "#,##0.00"
            pCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

            ' Difference
            Dim dCol = dgvReport.Columns.Add("colD_" & monthName, monthName & " (D)")
            dCol.DefaultCellStyle.Format = "+#,##0.00;-#,##0.00"
            dCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Next

        ' Total columns
        Dim totalRCol = dgvReport.Columns.Add("colTotalReceipts", "Total R")
        totalRCol.DefaultCellStyle.BackColor = Color.LightGreen
        totalRCol.DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
        totalRCol.DefaultCellStyle.Format = "#,##0.00"
        totalRCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dim totalPCol = dgvReport.Columns.Add("colTotalPayments", "Total P")
        totalPCol.DefaultCellStyle.BackColor = Color.LightCoral
        totalPCol.DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
        totalPCol.DefaultCellStyle.Format = "#,##0.00"
        totalPCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Dim totalDCol = dgvReport.Columns.Add("colTotalDifference", "Total D")
        totalDCol.DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
        totalDCol.DefaultCellStyle.Format = "+#,##0.00;-#,##0.00"
        totalDCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Function ProcessBusinessFundsWithMonths(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
        Dim months As List(Of Integer) = GetSelectedMonths()
        Dim years As List(Of Integer) = GetSelectedYears()

        For Each accountInfo As KeyValuePair(Of Integer, String) In GetBusinessFundAccounts()
            Dim accountId As Integer = accountInfo.Key
            Dim accountName As String = accountInfo.Value
            Dim isThanksgiving As Boolean = (accountId = 86) ' Special 50% handling

            If accountGroups.ContainsKey(accountId) Then
                Dim accountTotal As New AccountTotals()
                accountTotal.AccountName = accountName

                ' Get opening balance (50% for Thanksgiving)
                Dim openingFactor As Decimal = If(isThanksgiving, 0.5D, 1D)
                accountTotal.Opening = If(openingBalances.ContainsKey(accountId),
                                        openingBalances(accountId) * openingFactor, 0)

                ' Process transactions
                For Each row As DataRow In accountGroups(accountId)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))
                    Dim monthNum As Integer = CInt(row("MonthNumber"))

                    ' Apply 50% factor for Thanksgiving
                    amount *= openingFactor

                    Select Case transTypeID
                        Case 27 ' Receipt
                            accountTotal.Receipts += amount
                        Case 14, 30 ' Payment
                            accountTotal.Payments += amount
                        Case 29 ' Adjustable
                            If drCrID = 2 Then
                                accountTotal.Receipts += amount
                            Else
                                accountTotal.Payments += amount
                            End If
                    End Select
                Next

                accountTotal.Balance = accountTotal.Opening + accountTotal.Receipts - accountTotal.Payments

                ' Add to grid
                AddAccountRow(serialNo, accountName, accountTotal)
                serialNo += 1
                UpdateGrandTotals(grandTotal, accountTotal)
            End If
        Next

        Return serialNo
    End Function

    Private Function GetBusinessFundAccounts() As Dictionary(Of Integer, String)
        Dim accounts As New Dictionary(Of Integer, String)()
        accounts.Add(84, "ENF TrustFund (Account 84)")
        accounts.Add(3, "Church Budget Fund (Account 3)")
        accounts.Add(107, "Development Fund (Account 107)")
        accounts.Add(86, "Other Church Funds (50% of Account 86)")
        Return accounts
    End Function

    Private Sub AddAccountRow(ByVal serialNo As Integer, ByVal accountName As String, ByVal totals As AccountTotals)
        Dim rowIndex As Integer = dgvReport.Rows.Add()
        Dim row As DataGridViewRow = dgvReport.Rows(rowIndex)

        ' Basic info
        row.Cells("colNo").Value = serialNo
        row.Cells("colAccount").Value = accountName

        ' Style business accounts differently
        If accountName.Contains("ENF") OrElse accountName.Contains("Church") OrElse
           accountName.Contains("Development") OrElse accountName.Contains("Other") Then
            row.DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
            row.DefaultCellStyle.BackColor = Color.LightYellow
        End If

        ' Set values based on view mode
        If radReceipts.Checked Then
            row.Cells("colOpening").Value = FormatNumber(totals.Opening)
            For m As Integer = 1 To 12
                row.Cells("colR_" & GetMonthName(m)).Value = FormatNumber(GetMonthlyReceipts(totals.AccountName, m))
            Next
            row.Cells("colTotalReceipts").Value = FormatNumber(totals.Receipts)
        ElseIf radExpenses.Checked Then
            For m As Integer = 1 To 12
                row.Cells("colP_" & GetMonthName(m)).Value = FormatNumber(GetMonthlyPayments(totals.AccountName, m))
            Next
            row.Cells("colTotalPayments").Value = FormatNumber(totals.Payments)
        Else
            row.Cells("colOpening").Value = FormatNumber(totals.Opening)
            For m As Integer = 1 To 12
                Dim receipts = GetMonthlyReceipts(totals.AccountName, m)
                Dim payments = GetMonthlyPayments(totals.AccountName, m)
                row.Cells("colR_" & GetMonthName(m)).Value = FormatNumber(receipts)
                row.Cells("colP_" & GetMonthName(m)).Value = FormatNumber(payments)
                row.Cells("colD_" & GetMonthName(m)).Value = FormatNumber(receipts - payments)

                ' Color code difference
                If receipts - payments < 0 Then
                    row.Cells("colD_" & GetMonthName(m)).Style.ForeColor = Color.Red
                Else
                    row.Cells("colD_" & GetMonthName(m)).Style.ForeColor = Color.Green
                End If
            Next
            row.Cells("colTotalReceipts").Value = FormatNumber(totals.Receipts)
            row.Cells("colTotalPayments").Value = FormatNumber(totals.Payments)

            Dim net = totals.Receipts - totals.Payments
            row.Cells("colTotalDifference").Value = FormatNumber(net)
            If net < 0 Then
                row.Cells("colTotalDifference").Style.ForeColor = Color.Red
            Else
                row.Cells("colTotalDifference").Style.ForeColor = Color.Green
            End If
        End If
    End Sub

    Private Function GetMonthlyReceipts(ByVal accountName As String, ByVal month As Integer) As Decimal
        ' In real implementation, this would query your database
        ' For demo, we'll return a portion of the total receipts
        'Dim accountId = GetAccountIdByName(accountName)
        'If accountGroups.ContainsKey(accountId) Then
        '    Dim monthlyTotal As Decimal = 0
        '    For Each row As DataRow In accountGroups(accountId)
        '        If CInt(row("AccountID")) = month Then
        '            Dim transTypeID As Integer = CInt(row("TransTypeID"))
        '            Dim drCrID As Integer = CInt(row("DrCrID"))

        '            If transTypeID = 27 OrElse (transTypeID = 29 AndAlso drCrID = 2) Then
        '                monthlyTotal += CDec(row("Amount"))
        '            End If
        '        End If
        '    Next

        '    ' Apply 50% factor for Thanksgiving
        '    If accountName.Contains("Other Church Funds") Then
        '        monthlyTotal *= 0.5D
        '    End If

        '    Return monthlyTotal
        'End If
        Return 0
    End Function

    Private Function GetMonthlyPayments(ByVal accountName As String, ByVal month As Integer) As Decimal
        ' Similar to GetMonthlyReceipts but for payments
        Dim accountId = GetAccountIdByName(accountName)
        'If accountGroups.ContainsKey(accountId) Then
        '    Dim monthlyTotal As Decimal = 0
        '    For Each row As DataRow In accountGroups(accountId)
        '        If CInt(row("MonthNumber")) = month Then
        '            Dim transTypeID As Integer = CInt(row("TransTypeID"))
        '            Dim drCrID As Integer = CInt(row("DrCrID"))

        '            If transTypeID = 14 OrElse transTypeID = 30 OrElse
        '               (transTypeID = 29 AndAlso drCrID = 1) Then
        '                monthlyTotal += CDec(row("Amount"))
        '            End If
        '        End If
        '    Next

        '    ' Apply 50% factor for Thanksgiving
        '    If accountName.Contains("Other Church Funds") Then
        '        monthlyTotal *= 0.5D
        '    End If

        '    Return monthlyTotal
        'End If
        Return 0
    End Function

    Private Function GetAccountIdByName(ByVal accountName As String) As Integer
        Select Case accountName
            Case "ENF TrustFund" : Return 84
            Case "Church Budget Fund" : Return 3
            Case "Development Fund" : Return 107
            Case "Other Church Funds" : Return 86
            Case Else
                ' For other accounts, you'd need to look up in database
                Return -1
        End Select
    End Function

    Private Sub AddTotalsRow(ByVal grandTotal As AccountTotals)
        Dim rowIndex As Integer = dgvReport.Rows.Add()
        Dim row As DataGridViewRow = dgvReport.Rows(rowIndex)

        ' Style totals row
        row.DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
        row.DefaultCellStyle.BackColor = Color.LightGray

        ' Set values
        row.Cells("colAccount").Value = "GRAND TOTAL"

        If radReceipts.Checked Then
            row.Cells("colOpening").Value = FormatNumber(grandTotal.Opening)
            For m As Integer = 1 To 12
                row.Cells("colR_" & GetMonthName(m)).Value = FormatNumber(GetMonthlyReceipts("TOTAL", m))
            Next
            row.Cells("colTotalReceipts").Value = FormatNumber(grandTotal.Receipts)
        ElseIf radExpenses.Checked Then
            For m As Integer = 1 To 12
                row.Cells("colP_" & GetMonthName(m)).Value = FormatNumber(GetMonthlyPayments("TOTAL", m))
            Next
            row.Cells("colTotalPayments").Value = FormatNumber(grandTotal.Payments)
        Else
            row.Cells("colOpening").Value = FormatNumber(grandTotal.Opening)
            For m As Integer = 1 To 12
                Dim receipts = GetMonthlyReceipts("TOTAL", m)
                Dim payments = GetMonthlyPayments("TOTAL", m)
                row.Cells("colR_" & GetMonthName(m)).Value = FormatNumber(receipts)
                row.Cells("colP_" & GetMonthName(m)).Value = FormatNumber(payments)
                row.Cells("colD_" & GetMonthName(m)).Value = FormatNumber(receipts - payments)

                ' Color code difference
                If receipts - payments < 0 Then
                    row.Cells("colD_" & GetMonthName(m)).Style.ForeColor = Color.Red
                Else
                    row.Cells("colD_" & GetMonthName(m)).Style.ForeColor = Color.Green
                End If
            Next
            row.Cells("colTotalReceipts").Value = FormatNumber(grandTotal.Receipts)
            row.Cells("colTotalPayments").Value = FormatNumber(grandTotal.Payments)

            Dim net = grandTotal.Receipts - grandTotal.Payments
            row.Cells("colTotalDifference").Value = FormatNumber(net)
            If net < 0 Then
                row.Cells("colTotalDifference").Style.ForeColor = Color.Red
            Else
                row.Cells("colTotalDifference").Style.ForeColor = Color.Green
            End If
        End If
    End Sub

    Private Sub UpdateGrandTotals(ByRef grandTotal As AccountTotals, ByVal accountTotal As AccountTotals)
        grandTotal.Opening += accountTotal.Opening
        grandTotal.Receipts += accountTotal.Receipts
        grandTotal.Payments += accountTotal.Payments
    End Sub

    Private Function GetSelectedYears() As List(Of Integer)
        Dim years As New List(Of Integer)()
        For Each year As Object In lstYears.CheckedItems
            years.Add(CInt(year))
        Next
        Return years
    End Function

    Private Function GetSelectedMonths() As List(Of Integer)
        ' For simplicity, we'll process all months
        ' You could add month selection if needed
        Dim months As New List(Of Integer)()
        For i As Integer = 1 To 12
            months.Add(i)
        Next
        Return months
    End Function

    Private Function GetMonthName(ByVal monthNumber As Integer) As String
        Return CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(monthNumber)
    End Function

    Private Function FormatNumber(ByVal value As Decimal) As String
        Return String.Format("{0:#,##0.00}", value)
    End Function


    Private Class AccountTotals
        Public Property AccountName As String
        Public Property Opening As Decimal
        Public Property Receipts As Decimal
        Public Property Payments As Decimal
        Public Property Balance As Decimal
    End Class

    Private Sub btnShowChart_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnShowChart.Click
        Dim dtData As DataTable = GetContributionDataAll()

        openingBalances = GetOpeningBalances()
        accountHierarchy = GetAccountHierarchy(dtData)
        accountGroups = GroupDataByAccount(dtData)

        ShowBusinessAccountsChart()
    End Sub

    Private Sub ShowBusinessAccountsChart()
        Dim chartForm As New Form With {
            .Text = "Business Accounts Analysis",
            .Width = 1000,
            .Height = 700
        }

        Dim chart As New Chart With {
            .Dock = DockStyle.Fill
        }
        chartForm.Controls.Add(chart)

        ' Setup chart area
        Dim area As New ChartArea("MainArea")
        With area.AxisX
            .Title = "Month"
            .Interval = 1
        End With
        With area.AxisY
            .Title = "Amount"
            .LabelStyle.Format = "#,##0"
        End With
        chart.ChartAreas.Add(area)

        ' Add series for each selected account
        For Each account As String In lstAccounts.CheckedItems
            Dim series As New Series(account) With {
                .ChartType = SeriesChartType.Column,
                .color = GetAccountColor(account),
                .IsValueShownAsLabel = True,
                .labelFormat = "#,##0"
            }

            ' Add monthly data
            For m As Integer = 1 To 12
                Dim value As Double
                If radReceipts.Checked Then
                    value = CDbl(GetMonthlyReceipts(account, m))
                ElseIf radExpenses.Checked Then
                    value = CDbl(GetMonthlyPayments(account, m))
                Else
                    value = CDbl(GetMonthlyReceipts(account, m) - GetMonthlyPayments(account, m))
                End If
                series.Points.AddXY(GetMonthName(m), value)
            Next

            chart.Series.Add(series)
        Next

        ' Add title
        Dim titleText As String
        If radReceipts.Checked Then
            titleText = "Monthly Receipts"
        ElseIf radExpenses.Checked Then
            titleText = "Monthly Expenses"
        Else
            titleText = "Monthly Comparison (Receipts - Expenses)"
        End If

        chart.Titles.Add(New Title With {
            .Text = titleText,
            .Font = New Font("Arial", 12, FontStyle.Bold)
        })

        chartForm.Show()
    End Sub

    Private Function GetAccountColor(ByVal accountName As String) As Color
        Select Case accountName
            Case "ENF TrustFund" : Return Color.SteelBlue
            Case "Church Budget Fund" : Return Color.ForestGreen
            Case "Development Fund" : Return Color.Goldenrod
            Case "Other Church Funds" : Return Color.Tomato
            Case Else : Return Color.LightGray
        End Select
    End Function

    Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(206, 12)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(191, 121)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'FinancialReportForm
        '
        Me.ClientSize = New System.Drawing.Size(1077, 505)
        Me.Controls.Add(Me.Button1)
        Me.Name = "FinancialReportForm"
        Me.ResumeLayout(False)

    End Sub

    Private Sub FinancialReportForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Set default date ranges
        StartDateDateTimePicker.Value = New DateTime(DateTime.Now.Year, 1, 1) ' January 1st of current year
        EndDateDateTimePicker.Value = DateTime.Now ' Current date

        ' Load initial data
        ' LoadInitialData()
    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ' Set default date ranges
        StartDateDateTimePicker.Value = New DateTime(DateTime.Now.Year, 1, 1) ' January 1st of current year
        EndDateDateTimePicker.Value = DateTime.Now ' Current date

        ' Load initial data
        LoadInitialData()

    End Sub
End Class