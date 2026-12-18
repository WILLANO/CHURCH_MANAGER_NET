Imports System.Data
Imports System.Data.OleDb

Public Class frmContributionReport
    ' Constants
    Private Const TRUST_FUND_KEY As Integer = -1
    Private Const THANKSGIVING_CHURCH_KEY As Integer = -2
    Private TrustFundAccounts() As Integer = {84, 88, 87, 86, 85}
    Private Const AccountToSplit As Integer = 86 ' Thanksgiving account that splits 50/50

    ' Form controls
    Private WithEvents dgvReport As New DataGridView
    Private WithEvents btnGenerate As New Button
    Private WithEvents OptInCheckBox As New CheckBox
    Private WithEvents StartDateDateTimePicker As New DateTimePicker
    Private WithEvents EndDateDateTimePicker As New DateTimePicker

    ' Data storage
    Private _accountGroups As New Dictionary(Of Integer, DataRow())
    Private _accountInfo As New Dictionary(Of Integer, AccountInfo)
    Private _openingBalances As New Dictionary(Of Integer, Decimal)
    Private _expandedAccounts As New Dictionary(Of Integer, Boolean)

    Private Structure AccountInfo
        Public Name As String
        Public IsSubAccount As Boolean
        Public MainAccountID As Integer
    End Structure

    Private Sub Form_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        ' Initialize form controls
        Me.Text = "Contribution Report"
        Me.Width = 1000
        Me.Height = 600

        ' Setup controls
        StartDateDateTimePicker.Location = New Point(20, 20)
        EndDateDateTimePicker.Location = New Point(220, 20)
        OptInCheckBox.Location = New Point(420, 20)
        OptInCheckBox.Text = "Process Individually"
        btnGenerate.Location = New Point(20, 60)
        btnGenerate.Text = "Generate Report"
        btnGenerate.Width = 150

        dgvReport.Location = New Point(20, 100)
        dgvReport.Width = Me.Width - 50
        dgvReport.Height = Me.Height - 150
        dgvReport.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top Or AnchorStyles.Bottom

        ' Add controls to form
        Me.Controls.Add(StartDateDateTimePicker)
        Me.Controls.Add(EndDateDateTimePicker)
        Me.Controls.Add(OptInCheckBox)
        Me.Controls.Add(btnGenerate)
        Me.Controls.Add(dgvReport)

        ' Set default dates
        StartDateDateTimePicker.Value = New DateTime(DateTime.Today.Year, 1, 1)
        EndDateDateTimePicker.Value = DateTime.Today

        ' Initialize DataGridView
        SetupDataGridViewColumns()
    End Sub

    Private Sub btnGenerate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGenerate.Click
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim dt As DataTable = GetContributionData()
            ProcessContributionData(dt)
        Catch ex As Exception
            MessageBox.Show("Error generating report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Function GetContributionData() As DataTable
        Dim dt As New DataTable()
        Dim connString As String = GetConString()


        Dim query As String = "SELECT AccountID, Account, Amount, DrCrID, TransTypeID, Dated, JournalID, ConvertedJID, Memo, SubAccount, MainAccount FROM ActivityContributionsQ " & _
                                          "WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                                          "ORDER BY AccountID, Dated"

        Using conn As New OleDbConnection(connString)
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@StartDate", StartDateDateTimePicker.Value.Date)
                cmd.Parameters.AddWithValue("@EndDate", EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1))

                conn.Open()
                Using adapter As New OleDbDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Private Function GetOpeningBalances() As Dictionary(Of Integer, Decimal)
        Dim balances As New Dictionary(Of Integer, Decimal)
        Dim connString As String = GetConString()


        Dim query As String = "SELECT AccountID, " & _
                            "SUM(IIf((TransTypeID = 16 OR (TransTypeID = 29 AND DrCrID = 2)), Amount, " & _
                            "IIf((TransTypeID = 14 OR TransTypeID = 30 OR (TransTypeID = 29 AND DrCrID = 1)), -Amount, 0))) AS Balance " & _
                            "FROM ActivityContributionsQ " & _
                            "WHERE Dated < @StartDate AND AccountID NOT IN (2, 89) " & _
                            "GROUP BY AccountID"


      

        Using conn As New OleDbConnection(connString)
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@StartDate", StartDateDateTimePicker.Value.Date)

                conn.Open()
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        balances(CInt(reader("AccountID"))) = CDec(reader("Balance"))
                    End While
                End Using
            End Using
        End Using

        ' Calculate special balances
        Dim trustFundBalance As Decimal = 0
        Dim thanksgivingBalance As Decimal = 0

        For Each accountID As Integer In TrustFundAccounts
            If balances.ContainsKey(accountID) Then
                If accountID = AccountToSplit Then
                    trustFundBalance += balances(accountID) / 2
                    thanksgivingBalance += balances(accountID) / 2
                Else
                    trustFundBalance += balances(accountID)
                End If
            End If
        Next


        balances(TRUST_FUND_KEY) = trustFundBalance
        balances(THANKSGIVING_CHURCH_KEY) = thanksgivingBalance

        Return balances
    End Function

    Private Sub ProcessContributionData(ByVal dt As DataTable)
        _openingBalances = GetOpeningBalances()
        _accountGroups.Clear()
        _accountInfo.Clear()
        _expandedAccounts.Clear()
        dgvReport.Rows.Clear()

        Dim handleIndividually As Boolean = OptInCheckBox.Checked

        Try
            ' Group data by AccountID
            Dim dv As New DataView(dt)
            dv.Sort = "AccountID"
            Dim i As Integer = 0
            While i < dv.Count
                Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
                Dim accountRows As New List(Of DataRow)

                ' Get all rows for this account
                While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                    accountRows.Add(dv(i).Row)
                    i += 1
                End While

                _accountGroups(currentAccountID) = accountRows.ToArray()

                ' Store account info
                Dim info As New AccountInfo
                info.Name = dv(0)("Account").ToString()
                info.IsSubAccount = If(IsDBNull(dv(0)("SubAccount")), False, CBool(dv(0)("SubAccount")))
                info.MainAccountID = If(IsDBNull(dv(0)("MainAccount")), 0, CInt(dv(0)("MainAccount")))
                _accountInfo(currentAccountID) = info
            End While

            ' Prepare for display
            Dim serialNo As Integer = 1
            Dim grandTotalOpening As Decimal = 0
            Dim grandTotalReceipts As Decimal = 0
            Dim grandTotalPayments As Decimal = 0
            Dim grandTotalBalance As Decimal = 0
            handleIndividually = False

            If handleIndividually Then
                ' Process all accounts individually without any grouping, sorted alphabetically
                Dim accountList As New List(Of Integer)(_accountInfo.Keys)
                accountList.Sort(Function(a, b) _accountInfo(a).Name.CompareTo(_accountInfo(b).Name))

                For Each accountID As Integer In accountList
                    Dim accountData = _accountInfo(accountID)
                    Dim rowIndex = AddRegularAccountRow(serialNo, accountID, accountData.Name)
                    serialNo += 1

                    ' Update grand totals
                    UpdateGrandTotals(accountID, grandTotalOpening, grandTotalReceipts, grandTotalPayments, grandTotalBalance)
                Next
            Else
                ' 1. Process ENF Accounts first (collapsed by default)
                Dim trustFundOpening As Decimal = If(_openingBalances.ContainsKey(TRUST_FUND_KEY), _openingBalances(TRUST_FUND_KEY), 0)
                Dim trustFundRowIndex As Integer = dgvReport.Rows.Add(serialNo, "ENF TRUSTFUND", _
                                          trustFundOpening.ToString("#,##0.00"), _
                                          "0.00", "0.00", _
                                          trustFundOpening.ToString("#,##0.00"))

                With dgvReport.Rows(trustFundRowIndex)
                    .DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
                    .Tag = New RowTagInfo With {
                        .RowType = RowType.ENFGroup,
                        .AccountID = TRUST_FUND_KEY,
                        .IsExpanded = False,
                        .ChildAccountIDs = New List(Of Integer)(TrustFundAccounts)
                    }
                End With

                serialNo += 1
                grandTotalOpening += trustFundOpening
                grandTotalBalance += trustFundOpening

                ' 2. Process other accounts (excluding ENF accounts and subaccounts)
                Dim regularAccounts As New List(Of Integer)
                For Each accountID as Integer In _accountInfo.Keys
                    If Not IsTrustFundAccount(accountID) AndAlso Not _accountInfo(accountID).IsSubAccount Then
                        regularAccounts.Add(accountID)
                    End If
                Next

                ' Sort alphabetically by account name
                regularAccounts.Sort(Function(a, b) _accountInfo(a).Name.CompareTo(_accountInfo(b).Name))

                ' Process each account
                For Each accountID As Integer In regularAccounts
                    Dim accountData As AccountInfo = _accountInfo(accountID)

                    ' Use a different variable name to avoid conflict with the function
                    Dim hasSubs As Boolean = HasSubAccounts(accountID)

                    If hasSubs Then
                        ' Process as main account with subaccounts
                        Dim allAccountIDs As New List(Of Integer)
                        allAccountIDs.Add(accountID)
                        allAccountIDs.AddRange(GetSubAccountIDs(accountID))

                        Dim mainRowIndex As Integer = AddMainAccountRow(serialNo, accountID, accountData.Name, allAccountIDs)
                        serialNo += 1

                        ' Update grand totals with main account + subaccounts
                        For Each accID As Integer In allAccountIDs
                            UpdateGrandTotals(accID, grandTotalOpening, grandTotalReceipts, grandTotalPayments, grandTotalBalance)
                        Next
                    Else
                        ' Process as regular account
                        Dim rowIndex As Integer = AddRegularAccountRow(serialNo, accountID, accountData.Name)
                        serialNo += 1

                        ' Update grand totals
                        UpdateGrandTotals(accountID, grandTotalOpening, grandTotalReceipts, grandTotalPayments, grandTotalBalance)
                    End If
                Next


            End If

            ' Add totals row
            AddTotalsRow(grandTotalOpening, grandTotalReceipts, grandTotalPayments, grandTotalBalance)

        Catch ex As Exception
            MessageBox.Show("Error processing data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function IsTrustFundAccount(ByVal accountID As Integer) As Boolean
        For Each id As Integer In TrustFundAccounts
            If id = accountID Then Return True
        Next
        Return False
    End Function

    Private Function HasSubAccounts(ByVal mainAccountID As Integer) As Boolean
        For Each accountID As Integer In _accountInfo.Keys
            If _accountInfo(accountID).MainAccountID = mainAccountID Then
                Return True
            End If
        Next
        Return False
    End Function

    Private Function GetSubAccountIDs(ByVal mainAccountID As Integer) As List(Of Integer)
        Dim subAccounts As New List(Of Integer)
        For Each accountID As Integer In _accountInfo.Keys
            If _accountInfo(accountID).MainAccountID = mainAccountID Then
                subAccounts.Add(accountID)
            End If
        Next
        Return subAccounts
    End Function

    Private Function AddMainAccountRow(ByVal serialNo As Integer, ByVal accountID As Integer, ByVal accountName As String, ByVal allAccountIDs As List(Of Integer)) As Integer
        Dim opening As Decimal = 0
        Dim receipts As Decimal = 0
        Dim payments As Decimal = 0

        For Each accID As Integer In allAccountIDs
            If _openingBalances.ContainsKey(accID) Then opening += _openingBalances(accID)
            If _accountGroups.ContainsKey(accID) Then
                For Each row As DataRow In _accountGroups(accID)
                    Dim amount = CDec(row("Amount"))
                    Dim transTypeID = CInt(row("TransTypeID"))
                    Dim drCrID = If(IsDBNull(row("DrCrID")), 0, CInt(row("DrCrID")))

                    If IsReceipt(transTypeID, drCrID) Then
                        receipts += amount
                    Else
                        payments += amount
                    End If
                Next
            End If
        Next

        Dim balance = opening + receipts - payments
        Dim rowIndex = dgvReport.Rows.Add(serialNo, accountName, opening.ToString("#,##0.00"),
                                         receipts.ToString("#,##0.00"), payments.ToString("#,##0.00"),
                                         balance.ToString("#,##0.00"))

        Dim childAccountIDs As New List(Of Integer)
        For Each id As Integer In allAccountIDs
            If id <> accountID Then
                childAccountIDs.Add(id)
            End If
        Next

        With dgvReport.Rows(rowIndex)
            .Tag = New RowTagInfo With {
                .RowType = RowType.MainAccount,
                .AccountID = accountID,
                .IsExpanded = False,
                .ChildAccountIDs = childAccountIDs
            }
            .Cells(1).Style.Font = New Font(dgvReport.Font, FontStyle.Underline)
            .Cells(1).Style.ForeColor = Color.Blue
        End With


        Return rowIndex
    End Function

    Private Function AddRegularAccountRow(ByVal serialNo As Integer, ByVal accountID As Integer, ByVal accountName As String) As Integer
        Dim opening = If(_openingBalances.ContainsKey(accountID), _openingBalances(accountID), 0)
        Dim receipts As Decimal = 0
        Dim payments As Decimal = 0

        If _accountGroups.ContainsKey(accountID) Then
            For Each row As DataRow In _accountGroups(accountID)
                Dim amount = CDec(row("Amount"))
                Dim transTypeID = CInt(row("TransTypeID"))
                Dim drCrID = If(IsDBNull(row("DrCrID")), 0, CInt(row("DrCrID")))

                If IsReceipt(transTypeID, drCrID) Then
                    receipts += amount
                Else
                    payments += amount
                End If
            Next
        End If

        Dim balance = opening + receipts - payments
        Dim rowIndex = dgvReport.Rows.Add(serialNo, accountName, opening.ToString("#,##0.00"),
                                         receipts.ToString("#,##0.00"), payments.ToString("#,##0.00"),
                                         balance.ToString("#,##0.00"))

        With dgvReport.Rows(rowIndex)
            .Tag = New RowTagInfo With {
                .RowType = RowType.Regular,
                .AccountID = accountID
            }
        End With

        Return rowIndex
    End Function

    Private Sub UpdateGrandTotals(ByVal accountID As Integer, ByRef grandTotalOpening As Decimal,
                                ByRef grandTotalReceipts As Decimal, ByRef grandTotalPayments As Decimal,
                                ByRef grandTotalBalance As Decimal)

        If _openingBalances.ContainsKey(accountID) Then
            grandTotalOpening += _openingBalances(accountID)
            grandTotalBalance += _openingBalances(accountID)
        End If

        If _accountGroups.ContainsKey(accountID) Then
            For Each row As DataRow In _accountGroups(accountID)
                Dim amount = CDec(row("Amount"))
                Dim transTypeID = CInt(row("TransTypeID"))
                Dim drCrID = If(IsDBNull(row("DrCrID")), 0, CInt(row("DrCrID")))

                If IsReceipt(transTypeID, drCrID) Then
                    grandTotalReceipts += amount
                    grandTotalBalance += amount
                Else
                    grandTotalPayments += amount
                    grandTotalBalance -= amount
                End If
            Next
        End If
    End Sub

    Private Function IsReceipt(ByVal transTypeID As Integer, ByVal drCrID As Integer) As Boolean
        Return transTypeID = 27 OrElse (transTypeID = 29 AndAlso drCrID = 2)
    End Function

    Private Sub AddTotalsRow(ByVal opening As Decimal, ByVal receipts As Decimal, ByVal payments As Decimal, ByVal balance As Decimal)
        Dim rowIndex = dgvReport.Rows.Add("", "TOTALS", opening.ToString("#,##0.00"),
                                         receipts.ToString("#,##0.00"), payments.ToString("#,##0.00"),
                                         balance.ToString("#,##0.00"))

        With dgvReport.Rows(rowIndex)
            .DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub

    Private Sub SetupDataGridViewColumns()
        dgvReport.Columns.Clear()

        dgvReport.Columns.Add("Serial", "#")
        dgvReport.Columns.Add("Account", "Account")
        dgvReport.Columns.Add("Opening", "Opening Balance")
        dgvReport.Columns.Add("Receipts", "Receipts")
        dgvReport.Columns.Add("Payments", "Payments")
        dgvReport.Columns.Add("Balance", "Balance")

        ' Format numeric columns
        For Each col As DataGridViewColumn In dgvReport.Columns
            If col.Name <> "Serial" AndAlso col.Name <> "Account" Then
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                col.DefaultCellStyle.Format = "N2"
            End If
        Next
    End Sub

    Private Sub DgvReport_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvReport.CellClick
        If e.RowIndex < 0 Or e.RowIndex >= dgvReport.Rows.Count Then Return
        If e.ColumnIndex < 1 Then Return ' Only respond to clicks on Account column or beyond

        Dim clickedRow = dgvReport.Rows(e.RowIndex)
        If clickedRow.Tag Is Nothing Then Return

        Dim tagInfo = DirectCast(clickedRow.Tag, RowTagInfo)

        Select Case tagInfo.RowType
            Case RowType.ENFGroup
                ToggleENFGroup(clickedRow, tagInfo)
            Case RowType.MainAccount
                ToggleSubAccounts(clickedRow, tagInfo)
        End Select
    End Sub

    Private Sub ToggleENFGroup(ByVal clickedRow As DataGridViewRow, ByVal tagInfo As RowTagInfo)
        If tagInfo.IsExpanded Then
            ' Collapse - remove all child rows
            RemoveChildRows(clickedRow)
            clickedRow.Cells(1).Value = "ENF TRUSTFUND"
            tagInfo.IsExpanded = False
        Else
            ' Expand - add child rows
            Dim nextRowIndex = dgvReport.Rows.IndexOf(clickedRow) + 1

            ' Add individual ENF accounts
            For Each accountID As Integer In tagInfo.ChildAccountIDs
                Dim accountName = _accountInfo(accountID).Name
                Dim opening = If(_openingBalances.ContainsKey(accountID), _openingBalances(accountID), 0)
                Dim receipts As Decimal = 0
                Dim payments As Decimal = 0

                If _accountGroups.ContainsKey(accountID) Then
                    For Each row As DataRow In _accountGroups(accountID)
                        Dim amount = CDec(row("Amount"))
                        Dim transTypeID = CInt(row("TransTypeID"))
                        Dim drCrID = If(IsDBNull(row("DrCrID")), 0, CInt(row("DrCrID")))

                        If IsReceipt(transTypeID, drCrID) Then
                            receipts += amount
                        Else
                            payments += amount
                        End If
                    Next
                End If

                Dim balance = opening + receipts - payments
                dgvReport.Rows.Insert(nextRowIndex, "", "    " & accountName,
                                                   opening.ToString("#,##0.00"),
                                                   receipts.ToString("#,##0.00"),
                                                   payments.ToString("#,##0.00"),
                                                   balance.ToString("#,##0.00"))

                With dgvReport.Rows(nextRowIndex)
                    .Tag = New RowTagInfo With {
                        .RowType = RowType.ENFAccount,
                        .AccountID = accountID,
                        .ParentRowIndex = dgvReport.Rows.IndexOf(clickedRow)
                    }
                    .DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Italic)
                    .DefaultCellStyle.ForeColor = Color.DarkGreen
                End With

                nextRowIndex += 1
            Next

            clickedRow.Cells(1).Value = "ENF TRUSTFUND (-)"
            tagInfo.IsExpanded = True
        End If
    End Sub

    Private Sub ToggleSubAccounts(ByVal clickedRow As DataGridViewRow, ByVal tagInfo As RowTagInfo)
        If tagInfo.IsExpanded Then
            ' Collapse - remove all child rows
            RemoveChildRows(clickedRow)
            clickedRow.Cells(1).Style.Font = New Font(dgvReport.Font, FontStyle.Underline)
            tagInfo.IsExpanded = False
        Else
            ' Expand - add child rows
            Dim nextRowIndex = dgvReport.Rows.IndexOf(clickedRow) + 1

            ' Add subaccounts
            For Each accountID As Integer In tagInfo.ChildAccountIDs
                Dim accountName = _accountInfo(accountID).Name
                Dim opening = If(_openingBalances.ContainsKey(accountID), _openingBalances(accountID), 0)
                Dim receipts As Decimal = 0
                Dim payments As Decimal = 0

                If _accountGroups.ContainsKey(accountID) Then
                    For Each row As DataRow In _accountGroups(accountID)
                        Dim amount = CDec(row("Amount"))
                        Dim transTypeID = CInt(row("TransTypeID"))
                        Dim drCrID = If(IsDBNull(row("DrCrID")), 0, CInt(row("DrCrID")))

                        If IsReceipt(transTypeID, drCrID) Then
                            receipts += amount
                        Else
                            payments += amount
                        End If
                    Next
                End If

                Dim balance = opening + receipts - payments
                'Dim childRow = dgvReport.Rows.Insert(nextRowIndex, "", "    " & accountName,
                '                                   opening.ToString("#,##0.00"),
                '                                   receipts.ToString("#,##0.00"),
                '                                   payments.ToString("#,##0.00"),
                '                                   balance.ToString("#,##0.00"))

                ' Insert the row (does not return a value)
                dgvReport.Rows.Insert(nextRowIndex, "", "    " & accountName,
                                      opening.ToString("#,##0.00"),
                                      receipts.ToString("#,##0.00"),
                                      payments.ToString("#,##0.00"),
                                      balance.ToString("#,##0.00"))


                With dgvReport.Rows(nextRowIndex)
                    .Tag = New RowTagInfo With {
                        .RowType = RowType.SubAccount,
                        .AccountID = accountID,
                        .ParentRowIndex = dgvReport.Rows.IndexOf(clickedRow)
                    }
                    .DefaultCellStyle.Font = New Font(dgvReport.Font, FontStyle.Italic)
                    .DefaultCellStyle.ForeColor = Color.DarkBlue
                End With


                nextRowIndex += 1
            Next

            clickedRow.Cells(1).Style.Font = New Font(dgvReport.Font, FontStyle.Underline Or FontStyle.Italic)
            tagInfo.IsExpanded = True
        End If
    End Sub

    Private Sub RemoveChildRows(ByVal parentRow As DataGridViewRow)
        Dim parentIndex = dgvReport.Rows.IndexOf(parentRow)
        Dim rowsToRemove As New List(Of DataGridViewRow)

        ' Find all child rows (immediately following the parent with higher indent)
        For i = parentIndex + 1 To dgvReport.Rows.Count - 1
            Dim currentRow = dgvReport.Rows(i)
            If currentRow.Tag Is Nothing Then Exit For

            Dim currentTag = DirectCast(currentRow.Tag, RowTagInfo)
            If currentTag.ParentRowIndex = parentIndex Then
                rowsToRemove.Add(currentRow)
            Else
                Exit For
            End If
        Next

        ' Remove in reverse order to avoid index shifting
        For i = rowsToRemove.Count - 1 To 0 Step -1
            dgvReport.Rows.Remove(rowsToRemove(i))
        Next
    End Sub

    Private Class RowTagInfo
        Public Property RowType As RowType
        Public Property AccountID As Integer
        Public Property IsExpanded As Boolean
        Public Property ChildAccountIDs As List(Of Integer)
        Public Property ParentRowIndex As Integer = -1
    End Class

    Private Enum RowType
        Regular
        MainAccount
        SubAccount
        ENFGroup
        ENFAccount
    End Enum
End Class