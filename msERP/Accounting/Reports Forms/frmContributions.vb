Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Drawing.Printing
Imports Microsoft.VisualBasic.PowerPacks.Printing
Imports System.Net
Imports System.Net.Mail
Imports System.IO
Imports System.Net.NetworkInformation

Imports iTextSharp.text
Imports iTextSharp.text.pdf

Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Text

Imports System.Web

Imports System.Web.Script.Serialization
Imports System.Xml
Imports log4net.Appender.ColoredConsoleAppender

Imports System.Linq
Imports System.Drawing.Imaging

' Add these right after your Imports statements but before your form class


Public Class frmContributions

    Dim frmCrStatus As Boolean = False
    Dim fc As New FillClass

    ' Add this declaration at the class level (not inside any method)
    Private WithEvents dgvReport As New DataGridView()

    Private Sub frmCashSale_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

#Region "Items"

    Private Sub LoadContributions()

        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.ItemsRow

        Try

            Me.ItemsIDComboBox.Items.Clear()
            Me.ItemsIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            Dim SrchStr As String = "ItemID > 0"

            Me.ItemsIDComboBox.Items.Add("All Contributions")

            For Each myRow In Me.MyDataSet.Items.Select(SrchStr, Me.MyDataSet.Items.ItemNameColumn.ColumnName & " ASC, " & Me.MyDataSet.Items.ItemCodeColumn.ColumnName & " ASC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim MemNo As String = ""
                If myRow.IsItemNameNull = False Then coNam = myRow.ItemName
                Dim myName As String = coNam

                ' Add item to combobox
                item = New ListItem(myName, myRow.ItemID)
                Me.ItemsIDComboBox.Items.Add(item)

            Next

            Me.ItemsIDComboBox.EndUpdate()
            Me.ItemsIDComboBox.SelectedIndex = 0


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Items", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentItemID() As Integer

        If Me.ItemsIDComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.ItemsIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


#End Region

    Private Sub LoadCustomerList()

        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.CustomerRow

        Try

            Me.CustomerComboBox.Items.Clear()
            Me.CustomerComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            Dim SrchStr As String = "CustomerID > 0"

            Me.CustomerComboBox.Items.Add("All Members")

            For Each myRow In Me.MyDataSet.Customer.Select(SrchStr, Me.MyDataSet.Customer.FirstNameColumn.ColumnName & " ASC, " & Me.MyDataSet.Customer.SurnameColumn.ColumnName & " ASC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim MemNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                Dim myName As String = FNam & " " & SNam & " " & MNam

                ' Add item to combobox
                item = New ListItem(myName, myRow.CustomerID)
                Me.CustomerComboBox.Items.Add(item)

            Next

            Me.CustomerComboBox.EndUpdate()
            Me.CustomerComboBox.SelectedIndex = 0


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Customer", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentCustomerID() As Integer

        If Me.CustomerComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.CustomerComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Private Sub frmContributions_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True

    End Sub

    Private printDoc As New PrintDocument()

    'Private Sub PrintPageHandler(ByVal sender As Object, ByVal e As PrintPageEventArgs)
    '    Dim font As New Font("Arial", 10)
    '    Dim xPos As Integer = 50
    '    Dim yPos As Integer = 50
    '    Dim rowHeight As Integer = 25

    '    ' Print Headers
    '    For Each col As DataGridViewColumn In ContributionsDataGridView.Columns
    '        e.Graphics.DrawString(col.HeaderText, font, Brushes.Black, xPos, yPos)
    '        xPos += 100
    '    Next
    '    yPos += rowHeight

    '    ' Print Rows
    '    For Each row As DataGridViewRow In ContributionsDataGridView.Rows
    '        xPos = 50
    '        For Each cell As DataGridViewCell In row.Cells
    '            Dim text As String = If(cell.Value IsNot Nothing, cell.Value.ToString(), "")
    '            e.Graphics.DrawString(text, font, Brushes.Black, xPos, yPos)
    '            xPos += 100
    '        Next
    '        yPos += rowHeight
    '    Next
    'End Sub

    'Private Sub PrintPivotedDataGridView(ByVal dgv As DataGridView)
    '    Dim dt As New DataTable()

    '    ' 🔹 Step 1: Add First Column for Serial Numbers
    '    dt.Columns.Add("S/N", GetType(Integer))
    '    dt.Columns.Add("Item Name", GetType(String))

    '    ' 🔹 Step 2: Create Columns for Members
    '    For Each row As DataGridViewRow In dgv.Rows
    '        If Not row.IsNewRow Then
    '            Dim memberName As String = row.Cells("Member Name").Value.ToString()
    '            dt.Columns.Add(memberName, GetType(Double))
    '        End If
    '    Next

    '    ' 🔹 Step 3: Pivot the Data (Rows to Columns)
    '    Dim rowIndex As Integer = 1
    '    For Each col As DataGridViewColumn In dgv.Columns
    '        If col.Index > 1 Then ' Skip Serial Number & Member Name
    '            Dim dr As DataRow = dt.NewRow()
    '            dr("S/N") = rowIndex
    '            dr("Item Name") = col.HeaderText ' Use Column Name as Row Header
    '            Dim total As Double = 0

    '            For Each row As DataGridViewRow In dgv.Rows
    '                If Not row.IsNewRow Then
    '                    Dim memberName As String = row.Cells("Member Name").Value.ToString()
    '                    Dim value As Object = row.Cells(col.Index).Value
    '                    Dim amount As Double = If(IsDBNull(value) OrElse value Is Nothing, 0, CDbl(value))
    '                    dr(memberName) = Math.Round(amount, 2)
    '                    total += amount
    '                End If
    '            Next

    '            dr("Total") = Math.Round(total, 2)
    '            dt.Rows.Add(dr)
    '            rowIndex += 1
    '        End If
    '    Next

    '    ' 🔹 Step 4: Add Final "Totals" Row
    '    Dim totalRow As DataRow = dt.NewRow()
    '    totalRow("S/N") = ""
    '    totalRow("Item Name") = "Total"

    '    For Each col As DataColumn In dt.Columns
    '        If col.ColumnName <> "S/N" AndAlso col.ColumnName <> "Item Name" Then
    '            Dim sum As Double = dt.AsEnumerable().Sum(Function(x) If(IsDBNull(x(col)), 0, CDbl(x(col))))
    '            totalRow(col.ColumnName) = Math.Round(sum, 2)
    '        End If
    '    Next

    '    Dim sum As Double = 0

    '    For Each row As DataRow In dt.Rows
    '        If Not IsDBNull(row(col)) AndAlso row(col) IsNot Nothing Then
    '            sum += CDbl(row(col))
    '        End If
    '    Next

    '    dt.Rows.Add(totalRow)

    '    ' 🔹 Step 5: Show Print Preview
    '    Dim dgvPrint As New DataGridView With {.DataSource = dt, .Dock = DockStyle.Fill}
    '    Dim printDialog As New PrintPreviewDialog()
    '    AddHandler printDoc.PrintPage, AddressOf PrintPageHandler
    '    printDialog.Document = printDoc
    '    printDialog.ShowDialog()
    'End Sub

    Function GetDataTableFromGrid(ByVal dgv As DataGridView) As DataTable
        Dim dt As New DataTable()

        ' Add columns to DataTable
        dt.Columns.Add("S/No", GetType(Integer))
        dt.Columns.Add("FundType", GetType(String))
        dt.Columns.Add("OpeningBalance", GetType(Double))
        dt.Columns.Add("Collections", GetType(Double))
        dt.Columns.Add("Expenses", GetType(Double))
        dt.Columns.Add("TotalBalance", GetType(Double))

        ' Add rows from DataGridView
        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then

                If (IsDBNull(row.Cells("dgvItem").Value) Or row.Cells("dgvItem").Value Is Nothing Or row.Cells("dgvItem").Value = "TOTALS:") Then Continue For

                dt.Rows.Add(
                    If(IsDBNull(row.Cells("dgvSNo").Value) OrElse row.Cells("dgvSNo").Value Is Nothing, 0, Convert.ToInt32(row.Cells("dgvSNo").Value)),
                    If(IsDBNull(row.Cells("dgvItem").Value) OrElse row.Cells("dgvItem").Value Is Nothing, "", row.Cells("dgvItem").Value.ToString()),
                    If(IsDBNull(row.Cells("dgvOpeningBalance").Value) OrElse row.Cells("dgvOpeningBalance").Value Is Nothing, 0.0, Convert.ToDouble(row.Cells("dgvOpeningBalance").Value)),
                    If(IsDBNull(row.Cells("dgvCollections").Value) OrElse row.Cells("dgvCollections").Value Is Nothing, 0.0, Convert.ToDouble(row.Cells("dgvCollections").Value)),
                    If(IsDBNull(row.Cells("dgvExpenses").Value) OrElse row.Cells("dgvExpenses").Value Is Nothing, 0.0, Convert.ToDouble(row.Cells("dgvExpenses").Value)),
                    If(IsDBNull(row.Cells("dgvAmount").Value) OrElse row.Cells("dgvAmount").Value Is Nothing, 0.0, Convert.ToDouble(row.Cells("dgvAmount").Value)))

            End If

        Next


        Return dt
    End Function

#Region ""

    Private Sub LoadDataGridViewYears()
        Using con As New OleDbConnection(connectionString)
            con.Open()

            ' Step 1: Fetch Selected Years from GroupBox
            Dim selectedYears As New List(Of Integer)

            For Each ctrl As Control In YearsGroupBox.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim chk As CheckBox = CType(ctrl, CheckBox)
                    If chk.Checked Then
                        selectedYears.Add(Convert.ToInt32(chk.Text)) ' Year is stored as CheckBox text
                    End If
                End If
            Next

            ' If no year is selected, exit
            If selectedYears.Count = 0 Then
                MessageBox.Show("Please select at least one year!")
                Return
            End If

            ' Step 2: Fetch Items (Columns)
            Dim itemList As New Dictionary(Of Integer, String)

            If Me.FilterItemsCheckBox.Checked Then
                itemList = GetSelectedItemIDsA()

            Else
                Using itemCmd As New OleDbCommand("SELECT DISTINCT ItemID, ItemCode FROM ActivityContributionsQuery WHERE ItemID > 0", con)
                    Using itemReader As OleDbDataReader = itemCmd.ExecuteReader()
                        While itemReader.Read()
                            itemList.Add(itemReader("ItemID"), itemReader("ItemCode").ToString())
                        End While
                    End Using
                End Using

            End If

            ' Step 3: Create DataTable for Binding
            Dim dt As New DataTable()
            dt.Columns.Add("Year", GetType(Integer)) ' First column for Year

            ' Add dynamic columns for each ItemName
            Dim addedItemIDs As New HashSet(Of Integer)
            For Each item As KeyValuePair(Of Integer, String) In itemList
                If Not addedItemIDs.Contains(item.Key) Then
                    dt.Columns.Add(item.Value, GetType(Decimal))
                    addedItemIDs.Add(item.Key)
                End If
            Next

            dt.Columns.Add("TOTAL", GetType(Decimal)) ' Column for row totals

            ' Step 4: Fetch Contributions for Selected Years & Populate DataTable
            If selectedYears.Count = 0 Then
                ' No year selected, fetch all transactions
                Dim row As DataRow = dt.NewRow()
                row("Year") = "ALL YEARS"
                Dim rowTotal As Decimal = 0

                For Each item As KeyValuePair(Of Integer, String) In itemList
                    ' Get Amount from ActivityContributionsQuery for all years
                    Using amountCmd As New OleDbCommand("SELECT SUM(Amount) FROM ActivityContributionsQuery WHERE ItemID = ?", con)
                        amountCmd.Parameters.AddWithValue("@ItemID", item.Key)

                        Dim amountResult As Object = amountCmd.ExecuteScalar()
                        Dim amount As Decimal = If(amountResult IsNot DBNull.Value, Convert.ToDecimal(amountResult), 0)
                        row(item.Value) = amount
                        rowTotal += amount
                    End Using
                Next

                row("TOTAL") = rowTotal ' Store row-wise total
                dt.Rows.Add(row)
            Else
                ' If years are selected, filter by Dated field
                For Each year As Integer In selectedYears
                    Dim row As DataRow = dt.NewRow()
                    row("Year") = year
                    Dim rowTotal As Decimal = 0

                    ' Define the start and end date for the selected year
                    Dim startDate As Date = New Date(year, 1, 1) ' 1st January
                    Dim endDate As Date = New Date(year, 12, 31) ' 31st December

                    For Each item As KeyValuePair(Of Integer, String) In itemList
                        ' Get Amount from ActivityContributionsQuery for the selected year using the "Dated" field
                        Using amountCmd As New OleDbCommand("SELECT SUM(Amount) FROM ActivityContributionsQuery WHERE Dated BETWEEN ? AND ? AND ItemID = ?", con)
                            amountCmd.Parameters.AddWithValue("@StartDate", startDate)
                            amountCmd.Parameters.AddWithValue("@EndDate", endDate)
                            amountCmd.Parameters.AddWithValue("@ItemID", item.Key)

                            Dim amountResult As Object = amountCmd.ExecuteScalar()
                            Dim amount As Decimal = If(amountResult IsNot DBNull.Value, Convert.ToDecimal(amountResult), 0)
                            row(item.Value) = amount
                            rowTotal += amount
                        End Using
                    Next

                    row("TOTAL") = rowTotal ' Store row-wise total
                    dt.Rows.Add(row)
                Next
            End If

            ' Step 5: Add Column Totals Row
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Year") = DBNull.Value ' No year label for the total row
            totalRow("TOTAL") = 0

            ' Calculate Column Totals
            Dim grandTotal As Decimal = 0
            For Each item As KeyValuePair(Of Integer, String) In itemList
                Dim colTotal As Decimal = 0
                For Each row As DataRow In dt.Rows
                    If Not IsDBNull(row(item.Value)) Then
                        colTotal += Convert.ToDecimal(row(item.Value))
                    End If
                Next
                totalRow(item.Value) = colTotal
                grandTotal += colTotal
            Next

            totalRow("TOTAL") = grandTotal ' Grand total of all amounts
            dt.Rows.Add(totalRow)

            ' Step 6: Bind DataTable to DataGridView
            Dim dgvControls() As Control = MyTabControl.TabPages(3).Controls.Find("DataGridView1", True)
            Dim dgv As DataGridView = Nothing
            If dgvControls.Length > 0 Then dgv = CType(dgvControls(0), DataGridView)

            If dgv IsNot Nothing Then
                dgv.DataSource = dt
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None ' Disable auto resize
                dgv.Columns("Year").Width = 70
                For Each item As KeyValuePair(Of Integer, String) In itemList
                    dgv.Columns(item.Value).Width = 150
                Next
                dgv.Columns("TOTAL").Width = 150

                ' Format numerical columns to 2 decimal places
                For Each column As DataGridViewColumn In dgv.Columns
                    If column.Name <> "Year" Then
                        column.DefaultCellStyle.Format = "N2"
                    End If
                Next

                ' Make TOTAL row bold
                Dim totalRowIndex As Integer = dgv.Rows.Count - 1
                If totalRowIndex >= 0 Then
                    dgv.Rows(totalRowIndex).DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                    dgv.Rows(totalRowIndex).Cells("TOTAL").Style.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                End If

                ' Make column totals bold
                For Each column As DataGridViewColumn In dgv.Columns
                    If column.Name <> "Year" Then
                        column.HeaderCell.Style.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                    End If
                Next

                '' For DataGridView styling
                'dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
                'dgv.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Regular)

                '' For iTextSharp PDF generation
                'Dim pdfFont As iTextSharp.text.Font = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 12)

                ' Maintain previous styles
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("Year").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
                dgv.ColumnHeadersHeight = 30
                dgv.EnableHeadersVisualStyles = False

                dgv.RowTemplate.Height = 25
                dgv.RowHeadersVisible = False
                dgv.ReadOnly = True
                dgv.AllowUserToAddRows = False
            End If

            ' Check if DataGridView is found
            If dgv Is Nothing Then
                MessageBox.Show("DataGridView1 not found in Tab3!")
                Return
            End If

            ' Check if DataTable has rows
            If dt.Rows.Count = 0 Then
                MessageBox.Show("No data found. Check database queries!")
                Return
            End If

            ' Make DataGridView visible
            dgv.Visible = True
            dgv.BringToFront()
            dgv.Size = New Size(800, 400)

            ' Bind DataTable
            dgv.DataSource = dt
            Call ExportDataTableToPDF(dt)
            '    If Me.LineCheckBox.Checked Then Call CreateLineGraphA(dt) Else CreateBarGraph(dt)

        End Using
    End Sub

    Private Sub LoadDataGridViewYearsBusinessOLD()
        Using con As New OleDbConnection(connectionString)
            con.Open()

            ' Step 1: Get selected years
            Dim selectedYears As New List(Of Integer)
            For Each ctrl As Control In YearsGroupBox.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim chk As CheckBox = CType(ctrl, CheckBox)
                    If chk.Checked Then
                        selectedYears.Add(CInt(chk.Text))
                    End If
                End If
            Next
            If selectedYears.Count = 0 Then
                MessageBox.Show("Please select at least one year!")
                Return
            End If

            ' Step 2: Setup DataTable and Group Columns
            Dim dt As New DataTable()
            dt.Columns.Add("Year", GetType(Integer))
            dt.Columns.Add("ENF TRUSTFUNDS", GetType(Decimal))
            dt.Columns.Add("CHURCH BUDGET FUND", GetType(Decimal))
            dt.Columns.Add("DEVELOPMENT FUND", GetType(Decimal))
            dt.Columns.Add("OTHER CHURCH FUNDS", GetType(Decimal))
            dt.Columns.Add("TOTAL", GetType(Decimal))

            ' Fund group definitions
            Dim enfAccounts() As Integer = {84, 85, 86, 87, 88}
            Dim budgetAccount As Integer = 3
            Dim devAccount As Integer = 107
            Dim excludedAccounts As New List(Of Integer)(enfAccounts)
            excludedAccounts.AddRange({budgetAccount, 2, 89, devAccount})

            ' Step 3: Process each year
            For Each year As Integer In selectedYears
                Dim row As DataRow = dt.NewRow()
                row("Year") = year
                Dim rowTotal As Decimal = 0

                Dim startDate As Date = New Date(year, 1, 1)
                Dim endDate As Date = New Date(year, 12, 31)

                ' Query all relevant contributions for the year
                Dim sql As String = "SELECT AccountID, Amount FROM ActivityContributionsQuery WHERE Dated BETWEEN ? AND ?"
                Using cmd As New OleDbCommand(sql, con)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        Dim groupTotals As New Dictionary(Of String, Decimal) From {
                            {"ENF TRUSTFUNDS", 0D},
                            {"CHURCH BUDGET FUND", 0D},
                            {"DEVELOPMENT FUND", 0D},
                            {"OTHER CHURCH FUNDS", 0D}
                        }

                        While reader.Read()
                            Dim accountID As Integer = CInt(reader("AccountID"))
                            Dim amount As Decimal = CDec(reader("Amount"))

                            If enfAccounts.Contains(accountID) Then
                                If accountID = 86 Then
                                    groupTotals("ENF TRUSTFUNDS") += amount * 0.5D
                                    groupTotals("OTHER CHURCH FUNDS") += amount * 0.5D
                                Else
                                    groupTotals("ENF TRUSTFUNDS") += amount
                                End If
                            ElseIf accountID = budgetAccount Then
                                groupTotals("CHURCH BUDGET FUND") += amount
                            ElseIf accountID = devAccount Then
                                groupTotals("DEVELOPMENT FUND") += amount
                            Else
                                groupTotals("OTHER CHURCH FUNDS") += amount
                            End If
                        End While

                        ' Add values to DataRow
                        For Each grp As String In groupTotals.Keys
                            row(grp) = groupTotals(grp)
                            rowTotal += groupTotals(grp)
                        Next

                        row("TOTAL") = rowTotal
                        dt.Rows.Add(row)
                    End Using
                End Using
            Next

            ' Step 4: Add Grand Total Row
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Year") = DBNull.Value
            Dim grandTotal As Decimal = 0
            For Each colName As String In {"ENF TRUSTFUNDS", "CHURCH BUDGET FUND", "DEVELOPMENT FUND", "OTHER CHURCH FUNDS"}
                Dim colTotal As Decimal = 0
                For Each row As DataRow In dt.Rows
                    If Not IsDBNull(row(colName)) Then
                        colTotal += CDec(row(colName))
                    End If
                Next
                totalRow(colName) = colTotal
                grandTotal += colTotal
            Next
            totalRow("TOTAL") = grandTotal
            dt.Rows.Add(totalRow)

            ' Step 5: Bind to DataGridView
            Dim dgvControls() As Control = MyTabControl.TabPages(3).Controls.Find("DataGridView1", True)
            If dgvControls.Length = 0 Then
                MessageBox.Show("DataGridView1 not found in Tab3!")
                Return
            End If
            Dim dgv As DataGridView = CType(dgvControls(0), DataGridView)
            dgv.DataSource = dt

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            dgv.Columns("Year").Width = 70
            For Each col As DataColumn In dt.Columns
                If col.ColumnName <> "Year" Then
                    dgv.Columns(col.ColumnName).Width = 150
                    dgv.Columns(col.ColumnName).DefaultCellStyle.Format = "N2"
                End If
            Next

            Dim totalRowIndex As Integer = dgv.Rows.Count - 1
            dgv.Rows(totalRowIndex).DefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)

            dgv.ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
            dgv.ColumnHeadersHeight = 30
            dgv.EnableHeadersVisualStyles = False

            dgv.RowTemplate.Height = 25
            dgv.RowHeadersVisible = False
            dgv.ReadOnly = True
            dgv.AllowUserToAddRows = False
            dgv.Visible = True
            dgv.BringToFront()
            dgv.Size = New Size(800, 400)

            ' Export
            Call ExportDataTableToPDF(dt)
        End Using
    End Sub

    Private Sub LoadDataGridViewYearsBusinessOLD2()
        Using con As New OleDbConnection(connectionString)
            con.Open()

            ' Step 1: Get selected years
            Dim selectedYears As New List(Of Integer)
            For Each ctrl As Control In YearsGroupBox.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim chk As CheckBox = CType(ctrl, CheckBox)
                    If chk.Checked Then selectedYears.Add(CInt(chk.Text))
                End If
            Next
            If selectedYears.Count = 0 Then
                MessageBox.Show("Please select at least one year!")
                Return
            End If

            ' Step 2: Setup DataTable
            Dim dt As New DataTable()
            dt.Columns.Add("Year", GetType(Integer))
            Dim groupNames() As String = {"ENF TRUSTFUNDS", "CHURCH BUDGET FUND", "DEVELOPMENT FUND", "OTHER CHURCH FUNDS"}

            For Each groups As String In groupNames
                dt.Columns.Add(groups & " Receipts", GetType(Decimal))
                dt.Columns.Add(groups & " Payments", GetType(Decimal))
            Next
            dt.Columns.Add("TOTAL", GetType(Decimal))

            ' Fund account definitions
            Dim enfAccounts() As Integer = {84, 85, 86, 87, 88}
            Dim budgetAccount As Integer = 3
            Dim devAccount As Integer = 107

            ' Step 3: Process each year
            For Each year As Integer In selectedYears
                Dim row As DataRow = dt.NewRow()
                row("Year") = year
                Dim rowTotal As Decimal = 0

                Dim startDate As Date = New Date(year, 1, 1)
                Dim endDate As Date = New Date(year, 12, 31)

                Dim sql As String = "SELECT AccountID, Amount, TransTypeID, DrCrID FROM ActivityContributionsQ WHERE TransTypeID IN (27, 16, 14, 30, 29) AND Dated BETWEEN ? AND ?"
                Using cmd As New OleDbCommand(sql, con)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        ' Initialize dictionary
                        Dim totals As New Dictionary(Of String, Decimal)
                        For Each g As String In groupNames
                            totals(g & " Receipts") = 0D
                            totals(g & " Payments") = 0D
                        Next

                        While reader.Read()
                            Dim accountID As Integer = CInt(reader("AccountID"))
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                            Dim drCrID As Integer = CInt(reader("DrCrID"))

                            Dim isCollection As Boolean = False
                            Dim isExpense As Boolean = False
                            Dim value As Decimal = 0

                            Select Case transTypeID
                                Case 27, 16, 29
                                    isCollection = True
                                    value = If(transTypeID = 27, amount, If(drCrID = 2, amount, -amount))
                                Case 14, 30
                                    isExpense = True
                                    value = amount
                            End Select

                            Dim groupKey As String = ""
                            If enfAccounts.Contains(accountID) Then
                                groupKey = "ENF TRUSTFUNDS"
                                If accountID = 86 Then
                                    If isCollection Then
                                        totals("ENF TRUSTFUNDS Receipts") += value / 2
                                        totals("OTHER CHURCH FUNDS Receipts") += value / 2
                                    End If
                                    If isExpense Then
                                        totals("ENF TRUSTFUNDS Payments") += value / 2
                                        totals("OTHER CHURCH FUNDS Payments") += value / 2
                                    End If
                                    Continue While
                                End If
                            ElseIf accountID = budgetAccount Then
                                groupKey = "CHURCH BUDGET FUND"
                            ElseIf accountID = devAccount Then
                                groupKey = "DEVELOPMENT FUND"
                            Else
                                groupKey = "OTHER CHURCH FUNDS"
                            End If

                            If isCollection Then totals(groupKey & " Receipts") += value
                            If isExpense Then totals(groupKey & " Payments") += value
                        End While

                        ' Populate DataRow
                        For Each g As String In groupNames
                            row(g & " Receipts") = totals(g & " Receipts")
                            row(g & " Payments") = totals(g & " Payments")
                            rowTotal += totals(g & " Receipts") + totals(g & " Payments")
                        Next
                        row("TOTAL") = rowTotal
                        dt.Rows.Add(row)
                    End Using
                End Using
            Next

            ' Step 4: Grand Total
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Year") = DBNull.Value
            Dim grandTotal As Decimal = 0

            For Each col As DataColumn In dt.Columns
                If col.ColumnName <> "Year" AndAlso col.ColumnName <> "TOTAL" Then
                    Dim colSum As Decimal = dt.AsEnumerable().Sum(Function(r) If(IsDBNull(r(col.ColumnName)), 0D, CDec(r(col.ColumnName))))
                    totalRow(col.ColumnName) = colSum
                    grandTotal += colSum
                End If
            Next
            totalRow("TOTAL") = grandTotal
            dt.Rows.Add(totalRow)

            ' Step 5: Bind to DataGridView
            Dim dgv As DataGridView = CType(MyTabControl.TabPages(3).Controls.Find("DataGridView1", True)(0), DataGridView)
            dgv.DataSource = dt

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            dgv.Columns("Year").Width = 70

            For Each col As DataColumn In dt.Columns
                If col.ColumnName <> "Year" Then
                    dgv.Columns(col.ColumnName).Width = 140
                    dgv.Columns(col.ColumnName).DefaultCellStyle.Format = "N2"
                    dgv.Columns(col.ColumnName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If
            Next

            dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgv.EnableHeadersVisualStyles = False
            dgv.RowHeadersVisible = False
            dgv.ReadOnly = True
            dgv.AllowUserToAddRows = False
            dgv.Visible = True
            dgv.BringToFront()
            dgv.Size = New Size(850, 400)

            ' Export
            ExportDataTableToPDF(dt)
        End Using
    End Sub


    Private Sub GenerateYearCheckboxes(ByVal numYears As Integer)
        ' Clear existing checkboxes
        YearsGroupBox.Controls.Clear()

        ' Get current year
        Dim currentYear As Integer = DateTime.Now.Year
        currentYear = 2025
        ' Positioning variables
        Dim startX As Integer = 10 ' X position start
        Dim startY As Integer = 20 ' Y position start
        Dim spacingX As Integer = 70 ' Horizontal spacing between checkboxes
        Dim spacingY As Integer = 25 ' Vertical spacing for new rows
        Dim maxPerRow As Integer = 4 ' Number of checkboxes per row

        ' Loop to create checkboxes
        For i As Integer = 0 To numYears - 1
            Dim year As Integer = currentYear + i
            Dim chk As New CheckBox()

            ' Checkbox properties
            chk.Text = year.ToString()
            chk.Name = "chkYear" & year
            chk.AutoSize = True

            ' Positioning: Calculate X and Y
            Dim row As Integer = i \ maxPerRow ' Row index (integer division)
            Dim col As Integer = i Mod maxPerRow ' Column index (remainder)
            chk.Location = New Point(startX + (col * spacingX), startY + (row * spacingY))

            ' Add checkbox to the GroupBox
            YearsGroupBox.Controls.Add(chk)
        Next
    End Sub

    Private Sub GenerateDynamicPeriodCheckboxes()
        ' Clear any previous checkboxes
        MonthsGroupBox.Controls.Clear()

        Dim labels As List(Of String) = New List(Of String)()

        If FilterMonthsCheckBox.Checked Then
            labels = New List(Of String) From {"Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                               "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}
        ElseIf QuarterlyCheckBox.Checked Then
            labels = New List(Of String) From {"Q1", "Q2", "Q3", "Q4"}
        Else
            labels = New List(Of String) From {"Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                               "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}
        End If

        ' Positioning variables
        Dim startX As Integer = 10
        Dim startY As Integer = 20
        Dim spacingX As Integer = 70
        Dim spacingY As Integer = 25
        Dim maxPerRow As Integer = 4

        For i As Integer = 0 To labels.Count - 1
            Dim chk As New CheckBox()
            chk.Text = labels(i)
            chk.Name = "chkPeriod" & (i + 1)
            chk.AutoSize = True

            Dim row As Integer = i \ maxPerRow
            Dim col As Integer = i Mod maxPerRow
            chk.Location = New Point(startX + (col * spacingX), startY + (row * spacingY))

            MonthsGroupBox.Controls.Add(chk)
        Next
    End Sub

    Private Sub MonthlyAnalysisCheckBox_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        ' Loop through all checkboxes in the MonthsGroupBox
        For Each ctrl As Control In MonthsGroupBox.Controls
            If TypeOf ctrl Is CheckBox Then
                Dim chk As CheckBox = CType(ctrl, CheckBox)
                chk.Checked = FilterMonthsCheckBox.Checked ' Set the checkbox state based on MonthlyAnalysisCheckBox
            End If
        Next
    End Sub


#End Region

#Region "New Analysisi"

    ' Add this event handler to your form's initialization code

    ' Define the event handler
    Private Sub dgv_DataBindingComplete(ByVal sender As Object, ByVal e As DataGridViewBindingCompleteEventArgs)

        If Me.FilterMonthsCheckBox.Checked = False Then Exit Sub

        Dim dgv As DataGridView = CType(sender, DataGridView)

        ' Apply styling AFTER binding the DataTable
        For Each row As DataGridViewRow In dgv.Rows
            ' Check if the row and cell are not null
            If row IsNot Nothing AndAlso row.Cells("Period") IsNot Nothing AndAlso Not IsDBNull(row.Cells("Period").Value) Then
                ' Check if the cell value starts with "Total"
                If row.Cells("Period").Value.ToString().StartsWith("Total") Then
                    row.DefaultCellStyle.BackColor = Color.DodgerBlue
                    row.DefaultCellStyle.Font = New System.Drawing.Font("NunitoSans", 9, FontStyle.Regular Or FontStyle.Italic)
                End If
            End If
        Next

        ' Apply styling to Grand Total row
        Dim grandTotalRowIndex As Integer = dgv.Rows.Count - 1
        If grandTotalRowIndex >= 0 Then
            dgv.Rows(grandTotalRowIndex).DefaultCellStyle.BackColor = Color.MediumSeaGreen
            dgv.Rows(grandTotalRowIndex).DefaultCellStyle.Font = New System.Drawing.Font("NunitoSans", 9, FontStyle.Regular)
        End If
    End Sub

    Private Sub LoadDataGridViewMonths()
        Using con As New OleDbConnection(connectionString)
            con.Open()

            ' Step 1: Fetch Selected Years from GroupBox
            Dim selectedYears As New List(Of Integer)

            For Each ctrl As Control In YearsGroupBox.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim chk As CheckBox = CType(ctrl, CheckBox)
                    If chk.Checked Then
                        selectedYears.Add(Convert.ToInt32(chk.Text)) ' Year is stored as CheckBox text
                    End If
                End If
            Next

            '
            ' If no year is selected, exit
            If selectedYears.Count = 0 Then
                MessageBox.Show("Please select at least one year!")
                Return
            End If

            ' Step 2: Fetch Items (Columns)
            Dim itemList As New Dictionary(Of Integer, String)

            If Me.FilterItemsCheckBox.Checked Then
                itemList = GetSelectedItemIDsA()

            ElseIf Me.BusinessFundsReport.Checked Then


                Using itemCmd As New OleDbCommand("SELECT DISTINCT ActivitySponsorsID, SponsorName FROM ActivitySponsors WHERE ActivitySponsorsID > 0", con)
                    Using itemReader As OleDbDataReader = itemCmd.ExecuteReader()
                        While itemReader.Read()
                            itemList.Add(itemReader("ActivitySponsorsID"), itemReader("SponsorName").ToString())
                        End While
                    End Using
                End Using

            Else

                Using itemCmd As New OleDbCommand("SELECT DISTINCT ItemID, ItemCode FROM ActivityContributionsQuery WHERE ItemID > 0", con)
                    Using itemReader As OleDbDataReader = itemCmd.ExecuteReader()
                        While itemReader.Read()
                            itemList.Add(itemReader("ItemID"), itemReader("ItemCode").ToString())
                        End While
                    End Using
                End Using

            End If


            ' Step 3: Create DataTable for Binding
            Dim dt As New DataTable()
            dt.Columns.Add("Period", GetType(String)) ' First column for Period (Year or Month)
            dt.Columns.Add("Year", GetType(Integer)) ' Second column for Year

            ' Add dynamic columns for each ItemName
            Dim addedItemIDs As New HashSet(Of Integer)
            For Each item As KeyValuePair(Of Integer, String) In itemList
                If Not addedItemIDs.Contains(item.Key) Then
                    dt.Columns.Add(item.Value, GetType(Decimal))
                    addedItemIDs.Add(item.Key)
                End If
            Next

            dt.Columns.Add("TOTAL", GetType(Decimal)) ' Column for row totals

            ' Step 4: Check if MonthsAnalysis checkbox is checked
            Dim monthsAnalysisChecked As Boolean = FilterMonthsCheckBox.Checked

            ' Step 5: Fetch Contributions for Selected Years & Populate DataTable
            For Each year As Integer In selectedYears
                If monthsAnalysisChecked Then
                    ' Loop through each month
                    Dim selectedMonths As List(Of Integer) = GetSelectedMonths()
                    If selectedMonths.Count = 0 Then
                        MessageBox.Show("Please select at least one month!")
                        Return
                    End If

                    For Each month As Integer In selectedMonths
                        Dim monthName As String = New DateTime(year, month, 1).ToString("MMM yyyy")
                        Dim row As DataRow = dt.NewRow()
                        row("Period") = monthName
                        row("Year") = year
                        Dim rowTotal As Decimal = 0

                        ' Define the start and end date for the selected month
                        Dim startDate As DateTime = New Date(year, month, 1)
                        Dim endDate As Date = startDate.AddMonths(1).AddDays(-1)

                        ' Set full day coverage for dates
                        startDate = startDate.Date
                        endDate = endDate.Date.AddDays(1).AddSeconds(-1)


                        For Each item As KeyValuePair(Of Integer, String) In itemList
                            ' Get Amount from ActivityContributionsQuery for the selected month
                            Using amountCmd As New OleDbCommand("SELECT SUM(Amount) FROM ActivityContributionsQuery WHERE Dated BETWEEN ? AND ? AND ItemID = ?", con)
                                amountCmd.Parameters.AddWithValue("@StartDate", startDate)
                                amountCmd.Parameters.AddWithValue("@EndDate", endDate)
                                amountCmd.Parameters.AddWithValue("@ItemID", item.Key)

                                Dim amountResult As Object = amountCmd.ExecuteScalar()
                                Dim amount As Decimal = If(amountResult IsNot DBNull.Value, Convert.ToDecimal(amountResult), 0)
                                row(item.Value) = amount
                                rowTotal += amount
                            End Using
                        Next

                        row("TOTAL") = rowTotal ' Store row-wise total
                        dt.Rows.Add(row)
                    Next

                    ' Add a total row for the year
                    Dim yearTotalRow As DataRow = dt.NewRow()
                    yearTotalRow("Period") = "Total " & year
                    yearTotalRow("Year") = year
                    Dim yearTotal As Decimal = 0

                    For Each item As KeyValuePair(Of Integer, String) In itemList
                        Dim colTotal As Decimal = 0
                        For Each row As DataRow In dt.Rows
                            If Not IsDBNull(row("Year")) AndAlso Convert.ToInt32(row("Year")) = year AndAlso Not IsDBNull(row(item.Value)) Then
                                colTotal += Convert.ToDecimal(row(item.Value))
                            End If
                        Next
                        yearTotalRow(item.Value) = colTotal
                        yearTotal += colTotal
                    Next

                    yearTotalRow("TOTAL") = yearTotal ' Store year-wise total
                    dt.Rows.Add(yearTotalRow)



                ElseIf Me.QuarterlyCheckBox.Checked Then
                    ' Loop through each quarter (Q1-Q4)
                    For quarter As Integer = 1 To 4
                        Dim quarterName As String = "Q" & quarter & " " & year
                        Dim row As DataRow = dt.NewRow()
                        row("Period") = quarterName
                        row("Year") = year
                        Dim rowTotal As Decimal = 0

                        ' Define the start and end date for the selected quarter with proper time components
                        Dim startDate As Date
                        Dim endDate As Date

                        Select Case quarter
                            Case 1 ' Q1: Jan 1 00:00:00 - Mar 31 23:59:59
                                startDate = New Date(year, 1, 1, 0, 0, 0)
                                endDate = New Date(year, 3, 31, 23, 59, 59)
                            Case 2 ' Q2: Apr 1 00:00:00 - Jun 30 23:59:59
                                startDate = New Date(year, 4, 1, 0, 0, 0)
                                endDate = New Date(year, 6, 30, 23, 59, 59)
                            Case 3 ' Q3: Jul 1 00:00:00 - Sep 30 23:59:59
                                startDate = New Date(year, 7, 1, 0, 0, 0)
                                endDate = New Date(year, 9, 30, 23, 59, 59)
                            Case 4 ' Q4: Oct 1 00:00:00 - Dec 31 23:59:59
                                startDate = New Date(year, 10, 1, 0, 0, 0)
                                endDate = New Date(year, 12, 31, 23, 59, 59)
                        End Select

                        For Each item As KeyValuePair(Of Integer, String) In itemList
                            ' Get Amount from ActivityContributionsQuery for the selected quarter
                            Using amountCmd As New OleDbCommand("SELECT SUM(Amount) FROM ActivityContributionsQuery WHERE Dated BETWEEN ? AND ? AND ItemID = ?", con)
                                amountCmd.Parameters.AddWithValue("@StartDate", startDate)
                                amountCmd.Parameters.AddWithValue("@EndDate", endDate)
                                amountCmd.Parameters.AddWithValue("@ItemID", item.Key)

                                Dim amountResult As Object = amountCmd.ExecuteScalar()
                                Dim amount As Decimal = If(amountResult IsNot DBNull.Value, Convert.ToDecimal(amountResult), 0)
                                row(item.Value) = amount
                                rowTotal += amount
                            End Using
                        Next

                        row("TOTAL") = rowTotal ' Store row-wise total
                        dt.Rows.Add(row)
                    Next
                Else
                    ' If MonthsAnalysis is not checked, process by year
                    Dim row As DataRow = dt.NewRow()
                    row("Period") = year.ToString()
                    row("Year") = year
                    Dim rowTotal As Decimal = 0

                    ' Define the start and end date for the selected year
                    Dim startDate As Date = New Date(year, 1, 1) ' 1st January
                    Dim endDate As Date = New Date(year, 12, 31) ' 31st December

                    For Each item As KeyValuePair(Of Integer, String) In itemList
                        ' Get Amount from ActivityContributionsQuery for the selected year
                        Using amountCmd As New OleDbCommand("SELECT SUM(Amount) FROM ActivityContributionsQuery WHERE Dated BETWEEN ? AND ? AND ItemID = ?", con)
                            amountCmd.Parameters.AddWithValue("@StartDate", startDate)
                            amountCmd.Parameters.AddWithValue("@EndDate", endDate)
                            amountCmd.Parameters.AddWithValue("@ItemID", item.Key)

                            Dim amountResult As Object = amountCmd.ExecuteScalar()
                            Dim amount As Decimal = If(amountResult IsNot DBNull.Value, Convert.ToDecimal(amountResult), 0)
                            row(item.Value) = amount
                            rowTotal += amount
                        End Using
                    Next

                    row("TOTAL") = rowTotal ' Store row-wise total
                    dt.Rows.Add(row)
                End If
            Next

            ' Step 6: Add Column Totals Row (Grand Total)
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Period") = "Grand Total"
            totalRow("Year") = DBNull.Value ' No year label for the total row
            totalRow("TOTAL") = 0

            ' Calculate Column Totals (excluding Year Total rows)
            Dim grandTotal As Decimal = 0
            For Each item As KeyValuePair(Of Integer, String) In itemList
                Dim colTotal As Decimal = 0
                For Each row As DataRow In dt.Rows
                    If Not IsDBNull(row("Period")) AndAlso Not row("Period").ToString().StartsWith("Total") AndAlso Not IsDBNull(row(item.Value)) Then
                        colTotal += Convert.ToDecimal(row(item.Value))
                    End If
                Next
                totalRow(item.Value) = colTotal
                grandTotal += colTotal
            Next

            totalRow("TOTAL") = grandTotal ' Grand total of all amounts
            dt.Rows.Add(totalRow)

            ' Step 7: Bind DataTable to DataGridView

            ' Step 7: Bind DataTable to DataGridView
            Dim dgvControls() As Control = MyTabControl.TabPages(3).Controls.Find("DataGridView1", True)
            Dim dgv As DataGridView = Nothing
            If dgvControls.Length > 0 Then dgv = CType(dgvControls(0), DataGridView)

            If dgv IsNot Nothing Then
                dgv.DataSource = dt ' Bind the DataTable to the DataGridView

                ' Apply styling to Grand Total row
                Dim grandTotalRowIndex As Integer = dgv.Rows.Count - 1
                If grandTotalRowIndex >= 0 Then
                    dgv.Rows(grandTotalRowIndex).DefaultCellStyle.BackColor = Color.MediumSeaGreen
                    dgv.Rows(grandTotalRowIndex).DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 12, FontStyle.Bold)
                End If

                ' Other DataGridView settings
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None ' Disable auto resize
                dgv.Columns("Period").Width = 100
                dgv.Columns("Year").Width = 70
                For Each item As KeyValuePair(Of Integer, String) In itemList
                    dgv.Columns(item.Value).Width = 150
                Next
                dgv.Columns("TOTAL").Width = 150

                ' Format numerical columns to 2 decimal places
                For Each column As DataGridViewColumn In dgv.Columns
                    If column.Name <> "Period" AndAlso column.Name <> "Year" Then
                        column.DefaultCellStyle.Format = "N2"
                    End If
                Next

                ' Maintain previous styles
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("Period").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                dgv.Columns("Year").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
                dgv.ColumnHeadersHeight = 30
                dgv.EnableHeadersVisualStyles = False

                dgv.RowTemplate.Height = 25
                dgv.RowHeadersVisible = False
                dgv.ReadOnly = True
                dgv.AllowUserToAddRows = False
            End If

            ' Check if DataGridView is found
            If dgv Is Nothing Then
                MessageBox.Show("DataGridView1 not found in Tab3!")
                Return
            End If

            ' Check if DataTable has rows
            If dt.Rows.Count = 0 Then
                MessageBox.Show("No data found. Check database queries!")
                Return
            End If

            ' Make DataGridView visible
            dgv.Visible = True
            dgv.BringToFront()
            dgv.Size = New Size(800, 400)

            ' Bind DataTable
            dgv.DataSource = dt

            AddHandler dgv.DataBindingComplete, AddressOf dgv_DataBindingComplete


            Call ExportDataTableToPDF(dt)
            Call ExportDataTableToPDFNew(dt, dgv)
            Call ExportDataTableToExcel(dt)

            ' Example: Plot 5 columns
            Dim selectedColumns As List(Of String) = GetSelectedCheckboxNames()

            ' Validate at least one checkbox is selected
            If selectedColumns.Count = 0 Then
                MessageBox.Show("Please select at least one FUnd Type to proceed",
                               "Selection Required",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Exclamation)
                Return ' Exit the sub if nothing selected
            End If


            Select Case Me.SelectGraphComboBox.SelectedIndex

                Case 0
                    CreateProfessionalMultiBarGraph(dt, selectedColumns)
                Case 1
                    CreateProfessionalMultiLineGraph(dt, selectedColumns)
                Case 2
                    ' CreateProfessionalPieChart(dt)
                    GeneratePieChartAndExportToPDF(dt)
                Case 3
                    CreateBarLineComboChart(dt, selectedColumns)
            End Select
        End Using

    End Sub
    Private Function GetSignaturesWithWhiteBackground(ByVal isWHo As Integer) As iTextSharp.text.Image
        Dim query As String = "SELECT CompanyLogo FROM CompanyInfoSign WHERE ID = " & isWHo
        Dim logo As iTextSharp.text.Image = Nothing

        Try
            Using conn As New OleDbConnection(connectionString),
                  cmd As New OleDbCommand(query, conn)

                conn.Open()
                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Dim bytes As Byte() = DirectCast(result, Byte())

                    ' Create a white background PNG
                    Dim whiteBackgroundBytes As Byte() = CreateWhiteBackgroundPng(bytes)

                    logo = iTextSharp.text.Image.GetInstance(whiteBackgroundBytes)
                    logo.ScaleToFit(100, 100)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading signature for PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return logo
    End Function

    Private Function CreateWhiteBackgroundPng(ByVal originalBytes As Byte()) As Byte()
        Try
            Using originalMs As New MemoryStream(originalBytes)
                Dim originalImage As System.Drawing.Image = System.Drawing.Image.FromStream(originalMs)
                Dim whiteBackgroundImage As New Bitmap(originalImage.Width, originalImage.Height)

                Using g As System.Drawing.Graphics = System.Drawing.Graphics.FromImage(whiteBackgroundImage)
                    g.Clear(System.Drawing.Color.White)
                    g.DrawImage(originalImage, 0, 0, originalImage.Width, originalImage.Height)
                End Using

                Using resultMs As New MemoryStream()
                    whiteBackgroundImage.Save(resultMs, System.Drawing.Imaging.ImageFormat.Png)
                    originalImage.Dispose()
                    whiteBackgroundImage.Dispose()
                    Return resultMs.ToArray()
                End Using
            End Using

        Catch ex As Exception
            ' Return original bytes if error
            Return originalBytes
        End Try
    End Function
    Private Function GetSelectedCheckboxNames() As List(Of String)
        Dim selectedNames As New List(Of String)

        ' Find the panel control
        Dim panelControl As Panel = CType(Me.Controls.Find("ItemsPanel", True)(0), Panel)

        ' Loop through checkboxes
        For Each ctrl As Control In panelControl.Controls
            If TypeOf ctrl Is CheckBox Then
                Dim chk As CheckBox = CType(ctrl, CheckBox)
                If chk.Checked Then
                    ' Add just the checkbox text to the list
                    selectedNames.Add(chk.Text)
                End If
            End If
        Next

        Return selectedNames
    End Function
    Private Function GetSelectedMonths() As List(Of Integer)
        Dim selectedMonths As New List(Of Integer)
        For Each ctrl As Control In MonthsGroupBox.Controls
            If TypeOf ctrl Is CheckBox Then
                Dim chk As CheckBox = CType(ctrl, CheckBox)
                If chk.Checked Then
                    ' Assume Month names like "Jan", "Feb", etc.
                    Dim monthName As String = chk.Text
                    Dim monthNumber As Integer = DateTime.ParseExact(monthName, "MMM", System.Globalization.CultureInfo.InvariantCulture).Month
                    selectedMonths.Add(monthNumber)
                End If
            End If
        Next
        Return selectedMonths
    End Function

    Private Sub CreateProfessionalMultiLineGraphold(ByVal dt As DataTable, ByVal columnNames As List(Of String))
        chartData.Series.Clear()
        chartData.Annotations.Clear()

        ' VS 2010 compatible color array initialization
        Dim colors As Color() = New Color() {
            Color.FromArgb(31, 119, 180),
            Color.FromArgb(255, 127, 14),
            Color.FromArgb(44, 160, 44),
            Color.FromArgb(214, 39, 40),
            Color.FromArgb(148, 103, 189),
            Color.FromArgb(140, 86, 75),
            Color.FromArgb(227, 119, 194),
            Color.FromArgb(127, 127, 127),
            Color.FromArgb(188, 189, 34),
            Color.FromArgb(23, 190, 207),
            Color.FromArgb(174, 199, 232),
            Color.FromArgb(255, 187, 120)
        }

        ' Create each series
        For i As Integer = 0 To columnNames.Count - 1
            Dim colName As String = columnNames(i)
            If Not dt.Columns.Contains(colName) Then Continue For

            Dim series As New Series(colName)
            series.ChartType = SeriesChartType.Line
            series.BorderWidth = 2
            series.Color = colors(i Mod colors.Length)
            series.MarkerStyle = MarkerStyle.Circle
            series.MarkerSize = 6
            series.MarkerColor = colors(i Mod colors.Length)
            series.IsValueShownAsLabel = False
            series.SmartLabelStyle.Enabled = True
            series.SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Partial
            series.SmartLabelStyle.CalloutLineColor = Color.Gray

            ' Add data points
            For Each row As DataRow In dt.Rows
                Dim period As String = row("Period").ToString()
                If period.Contains("Total") Then Continue For

                Dim yValue As Double
                If Double.TryParse(row(colName).ToString(), yValue) Then
                    Dim ptIndex As Integer = series.Points.AddXY(period, yValue)
                    series.Points(ptIndex).ToolTip = period & ": " & colName & " = " & yValue.ToString("#,##0.##")
                Else
                    series.Points.AddXY(period, 0)
                End If
            Next

            chartData.Series.Add(series)
        Next

        ' Smart label management
        ApplySmartLabels(chartData, columnNames.Count)

        ' Professional chart styling
        With chartData.ChartAreas(0)
            .AxisX.Title = "Period"
            .AxisX.Interval = 1
            .AxisY.Title = "Amount"
            .AxisY.LabelStyle.Format = "#,##0.##"
            .AxisX.MajorGrid.Enabled = False
            .AxisY.MajorGrid.LineColor = Color.FromArgb(235, 235, 235)
            .AxisX.LabelStyle.Angle = -45
            .AxisX.LabelStyle.Font = New System.Drawing.Font("Arial", 8)
            .AxisY.LabelStyle.Font = New System.Drawing.Font("Arial", 8)
            .BackColor = Color.White
            .ShadowOffset = 2
            .Position.Height = 70
            .Position.Width = 85
        End With

        ' Interactive legend
        With chartData.Legends(0)
            .Docking = Docking.Bottom
            .Alignment = StringAlignment.Center
            .Font = New System.Drawing.Font("Arial", 9, FontStyle.Bold)
            .BackColor = Color.FromArgb(248, 248, 248)
            .BorderColor = Color.LightGray
            .BorderWidth = 1
            .LegendStyle = LegendStyle.Row
            .TableStyle = LegendTableStyle.Tall
        End With

        ' Add dynamic title
        chartData.Titles.Clear()
        Dim title As New Title
        title.Text = columnNames.Count.ToString() & "-Metric Trend Analysis"
        title.Font = New System.Drawing.Font("Arial", 12, FontStyle.Bold)
        title.ForeColor = Color.FromArgb(70, 70, 70)
        chartData.Titles.Add(title)

        ' Add hover effects
        AddHoverEffects(chartData)

        ' 2. Let user choose save location
        Using saveDialog As New SaveFileDialog()
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
            saveDialog.Title = "Save Chart as PDF"
            saveDialog.FileName = "Analysis_Trend_{DateTime.Now:yyyyMMdd}.pdf"
            saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

            If saveDialog.ShowDialog() = DialogResult.OK Then
                ' 3. Temporarily enlarge chart for better PDF quality
                Dim originalSize = chartData.Size
                chartData.Size = New Size(1200, 800)

                ' 4. Export to PDF
                ExportChartToPDF(saveDialog.FileName)

                ' 5. Restore original size
                chartData.Size = originalSize

                MessageBox.Show("Chart saved to {saveDialog.FileName}", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub CreateProfessionalMultiLineGraph(ByVal dt As DataTable, ByVal columnNames As List(Of String))
        chartData.Series.Clear()
        chartData.Annotations.Clear()

        ' Dark, bold professional colors (flat, no fading)
        Dim colors As Color() = New Color() {
            Color.DarkBlue, Color.DarkRed, Color.DarkGreen,
            Color.DarkOrange, Color.MidnightBlue, Color.Maroon,
            Color.Teal, Color.Indigo, Color.Brown,
            Color.DarkSlateGray, Color.Firebrick, Color.SaddleBrown
        }

        ' Create each series
        For i As Integer = 0 To columnNames.Count - 1
            Dim colName As String = columnNames(i)
            If Not dt.Columns.Contains(colName) Then Continue For

            Dim series As New Series(colName)
            With series
                .ChartType = SeriesChartType.Line
                .BorderWidth = 3
                .Color = colors(i Mod colors.Length)
                .MarkerStyle = MarkerStyle.Circle
                .MarkerSize = 6
                .MarkerColor = colors(i Mod colors.Length)
                .IsValueShownAsLabel = False
            End With

            ' Add data points
            For Each row As DataRow In dt.Rows
                Dim period As String = row("Period").ToString()
                If period.Contains("Total") Then Continue For

                Dim yValue As Double
                If Double.TryParse(row(colName).ToString(), yValue) Then
                    Dim ptIndex As Integer = series.Points.AddXY(period, yValue)
                    series.Points(ptIndex).ToolTip = String.Format("{0}: {1} = {2:#,##0.00}", period, colName, yValue)
                Else
                    series.Points.AddXY(period, 0)
                End If
            Next

            chartData.Series.Add(series)
        Next

        ' Chart area formatting
        With chartData.ChartAreas(0)
            .AxisX.Title = "Period"
            .AxisX.Interval = 1
            .AxisX.LabelStyle.Angle = -45
            .AxisX.LabelStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            .AxisX.MajorGrid.Enabled = False

            .AxisY.Title = "Amount"
            .AxisY.LabelStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            .AxisY.LabelStyle.Format = "#,##0.00"
            .AxisY.MajorGrid.LineColor = Color.LightGray

            .BackColor = Color.White
            .ShadowOffset = 0
            .Area3DStyle.Enable3D = False

            .InnerPlotPosition.Auto = False
            .InnerPlotPosition.Width = 90
            .InnerPlotPosition.Height = 85
            .InnerPlotPosition.X = 5
            .InnerPlotPosition.Y = 5
        End With

        ' Legend
        With chartData.Legends(0)
            .Docking = Docking.Bottom
            .Alignment = StringAlignment.Center
            .Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            .BackColor = Color.White
            .BorderColor = Color.LightGray
            .BorderWidth = 1
            .LegendStyle = LegendStyle.Row
            .TableStyle = LegendTableStyle.Wide
        End With

        ' Title

        chartData.Titles.Clear()
        Dim title As New Title()
        title.Text = columnNames.Count.ToString() & "-Metric Trend Analysis"
        title.Font = New Drawing.Font("Segoe UI", 12, FontStyle.Bold)
        title.ForeColor = Color.FromArgb(60, 60, 60)
        chartData.Titles.Add(title)

        ' Dock and draw chart
        chartData.Dock = DockStyle.Fill

        ' Save as PDF
        Using saveDialog As New SaveFileDialog()
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
            saveDialog.Title = "Save Chart as PDF"
            saveDialog.FileName = "Analysis_Trend_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"
            saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim originalSize As Size = chartData.Size
                chartData.Size = New Size(1400, 1000) ' high-res for PDF

                ExportChartToPDF(saveDialog.FileName)

                chartData.Size = originalSize

                MessageBox.Show("Chart saved to: " & saveDialog.FileName, "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub ApplySmartLabels(ByVal chart As Chart, ByVal seriesCount As Integer)
        For Each series As Series In chart.Series
            Dim showLabels As Boolean = (seriesCount <= 3) OrElse HasSignificantVariation(series)

            For Each point As DataPoint In series.Points
                If showLabels AndAlso point.YValues(0) <> 0 Then
                    point.Label = point.YValues(0).ToString("#,##0.##")
                Else
                    point.Label = ""
                End If
                point.LabelForeColor = series.Color
                point.LabelAngle = -45
                point.LabelBackColor = Color.FromArgb(150, 255, 255, 255)
            Next
        Next
    End Sub

    Private Function HasSignificantVariation(ByVal series As Series) As Boolean
        If series.Points.Count < 2 Then Return False

        Dim minVal As Double = Double.MaxValue
        Dim maxVal As Double = Double.MinValue

        For Each point As DataPoint In series.Points
            If point.YValues(0) < minVal Then minVal = point.YValues(0)
            If point.YValues(0) > maxVal Then maxVal = point.YValues(0)
        Next

        Return (maxVal - minVal) > (0.1 * maxVal)
    End Function

    'Private Sub AddHoverEffects(ByVal chart As Chart)
    '    For Each series As Series In chart.Series
    '        AddHandler series.PostPaint, AddressOf Series_PostPaint
    '    Next
    '    AddHandler chart.MouseMove, AddressOf Chart_MouseMove
    'End Sub

    Private Sub Series_PostPaint(ByVal sender As Object, ByVal e As ChartPaintEventArgs)
        Dim series As Series = CType(sender, Series)
        If series.Tag IsNot Nothing AndAlso CStr(series.Tag) = "Highlight" Then
            series.BorderWidth = 4
            series.MarkerSize = 10
        Else
            series.BorderWidth = 2
            series.MarkerSize = 6
        End If
    End Sub

    Private Sub AddHoverEffects(ByVal chart As Chart)
        AddHandler chart.MouseMove, AddressOf Chart_MouseMove
    End Sub

    Private Sub Chart_MouseMove(ByVal sender As Object, ByVal e As MouseEventArgs)
        Dim chart As Chart = CType(sender, Chart)
        Dim result As HitTestResult = chart.HitTest(e.X, e.Y)

        ' Clear previous highlights
        For Each series As Series In chart.Series
            For Each point As DataPoint In series.Points
                point.MarkerSize = 6
                point.MarkerStyle = MarkerStyle.Circle
                point.BorderWidth = 1
            Next
        Next

        ' Apply highlight if mouse is over a point
        If result.ChartElementType = ChartElementType.DataPoint Then
            Dim pointIndex As Integer = result.PointIndex
            Dim series As Series = result.Series
            If pointIndex >= 0 AndAlso pointIndex < series.Points.Count Then
                Dim point As DataPoint = series.Points(pointIndex)
                point.MarkerSize = 10
                point.MarkerStyle = MarkerStyle.Star5
                point.BorderWidth = 3
            End If
        End If
    End Sub

    Private Sub Series_Prepaint(ByVal sender As Object, ByVal e As ChartPaintEventArgs)
        Dim series As Series = CType(sender, Series)
        If series.Tag IsNot Nothing AndAlso CStr(series.Tag) = "Highlight" Then
            series.BorderWidth = 4
            series.MarkerSize = 10
        Else
            series.BorderWidth = 2
            series.MarkerSize = 6
        End If
    End Sub

    'Private Sub Chart_MouseMove(ByVal sender As Object, ByVal e As MouseEventArgs)
    '    Dim hitTest As HitTestResult = chartData.HitTest(e.X, e.Y)
    '    If hitTest.ChartElementType = ChartElementType.LegendItem Then
    '        For Each series As Series In chartData.Series
    '            series.Tag = If(series.Name = hitTest.Series.Name, "Highlight", Nothing)
    '        Next
    '        chartData.Invalidate()
    '    End If
    'End Sub


#End Region
    Private WithEvents checkedListBox As New CheckedListBox()
    Private WithEvents dropDownButton As New Button()
    Private itemIDs As New List(Of Integer)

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

            Dim Str As String = "SELECT Account, AccountNo, AccountID FROM Accounts WHERE AccountTypeID = 6"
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


    Private Sub LoadSuppliersList()

        Dim item As ListItem 'this is a class file
        Dim count As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Ac As String = ""
            Dim AcNo As String = ""
            Dim Nam As String = ""

            If Me.DepartmentIDComboBox.Items.Count > 0 Then Me.DepartmentIDComboBox.Items.Clear()
            Me.DepartmentIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT * FROM Employee WHERE isSupplier = True"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                AcNo = ""

                If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                If Not dr("CompanyName") Is DBNull.Value Then Ac = dr("CompanyName")
                ' If Not dr("AccountNo") Is DBNull.Value Then AcNo = dr("AccountNo")

                Nam = Ac
                item = New ListItem(Nam, MyID)
                count += 1

                Me.DepartmentIDComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            Me.DepartmentIDComboBox.EndUpdate()

            Me.DepartmentIDComboBox.SelectedIndex = -1
            If count = 0 Then
                Me.DepartmentIDComboBox.Text = "-No Departments-"
            Else
                Me.DepartmentIDComboBox.Text = "-Select Department-"
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Departments", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentSupplierID() As Integer

        If Me.DepartmentIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.DepartmentIDComboBox.SelectedItem, ListItem).Value, Integer)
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

    Dim Pymtcount As Integer
    Dim _PymtID As Integer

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

            'Me.PymtMethodIDComboBox.Items.Add("   - - -   ")
            'Me.PymtMethodIDComboBox.Items.Add("Add New...")
            Me.PymtMethodIDComboBox.EndUpdate()

            'If _PymtID > 0 Then
            '    Me.PymtMethodIDComboBox.SelectedIndex = selIndex - 1
            'Else
            Me.PymtMethodIDComboBox.SelectedIndex = 0
            '  End If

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


    Private Sub frmCashSale_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.StartDateDateTimePicker.Value = Date.Today() 'New Date(2025, 1, 4)
        Me.StartDateDateTimePicker.CustomFormat = "dd-MMM-yyyy"
        Me.StartDateDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.EndDateDateTimePicker.Value = Me.StartDateDateTimePicker.Value
        Call LoadCustomerList()
        Call LoadContributions()
        Call LoadMinistryList()

        Me.ActivityComboBox.SelectedIndex = -1
        Me.ActivityComboBox.Text = "-Select Activity-"

        Dim panel As Panel = Me.ItemsPanel
        Call LoadItemsIntoPanel()
        Call GenerateYearCheckboxes(5)
        Call GenerateDynamicPeriodCheckboxes()

        Call LoadAccountsList()
        Call LoadPymtMethodList()
        Call LoadSuppliersList()

        Me.PreviousOverAmountTextBox.Text = 0

        FormatMe(Me.BalanceTextBox)
        FormatMe(Me.AmountTextBox)
        FormatMe(Me.PreviousOverAmountTextBox)

        '  Me.cboDisplay.SelectedIndex = 0

        cboDisplay.Items.AddRange({"Collections", "Payments", "Collections vs Payments"})
        cboDisplay.SelectedIndex = 0
        Me.CollectionstypeIDComboBox.SelectedIndex = 0
        'btnShowChart.Text = "Show Chart"
        'btnShowChart.Visible = False

        Me.SelectGraphComboBox.SelectedIndex = 0
        Me.ItemIDcombobox.Text = "All Funds"
    End Sub


    ' Load Items from Database
    Private Sub LoadItems()
        checkedListBox.Items.Clear()
        checkedListBox.Items.Add("All Items", False) ' First item, not from DB

        ' Load from Database
        Dim query As String = "SELECT ItemID, ItemName FROM Items WHERE ItemTypeID = 1 And ItemID > 0"
        Dim dt As New DataTable()

        Using conn As New OleDbConnection(GetConString)
            conn.Open()
            Using cmd As New OleDbCommand(query, conn)
                Dim adapter As New OleDbDataAdapter(cmd)
                adapter.Fill(dt)
            End Using
        End Using

        ' Add items from DB
        For Each row As DataRow In dt.Rows
            checkedListBox.Items.Add(row("ItemName").ToString(), False)
            itemIDs.Add(CInt(row("ItemID"))) ' Store ItemIDs
        Next
    End Sub

    ' Show CheckedListBox when clicking ComboBox
    Private Sub ShowCheckedListBox(ByVal sender As Object, ByVal e As EventArgs)
        checkedListBox.Location = ItemIDcombobox.PointToScreen(New Point(0, ItemIDcombobox.Height))
        checkedListBox.Visible = Not checkedListBox.Visible
    End Sub

    ' Capture Selected ItemIDs
    Private Function GetSelectedItemIDs2() As List(Of Integer)
        Dim selectedIDs As New List(Of Integer)

        For i As Integer = 0 To checkedListBox.Items.Count - 1
            If checkedListBox.GetItemChecked(i) Then
                If i = 0 Then ' "All Items" Selected
                    Return itemIDs ' Return all ItemIDs
                Else
                    selectedIDs.Add(itemIDs(i - 1)) ' Get corresponding ItemID
                End If
            End If
        Next

        Return selectedIDs
    End Function

    ' Get Total Amount for Selected Items from Database
    Private Function GetTotalAmount() As Decimal

        Dim selectedIDs = GetSelectedItemIDs()
        If selectedIDs.Count = 0 Then Return 0 ' No items selected

        Dim totalAmount As Decimal = 0
        Dim query As String = "SELECT SUM(Amount) FROM ActivityContributionsQuery WHERE ItemID IN (" & String.Join(",", selectedIDs) & ")"

        Using conn As New OleDbConnection(GetConString)
            conn.Open()
            Using cmd As New OleDbCommand(query, conn)
                Dim result = cmd.ExecuteScalar()
                If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                    totalAmount = Convert.ToDecimal(result)
                End If
            End Using
        End Using

        Return totalAmount
    End Function

#Region ""

    Private Sub LoadItemsIntoPanelOLD()
        Dim xOffset As Integer = 10 ' Start X position
        Dim yOffset As Integer = 10 ' Start Y position
        Dim spacing As Integer = 120 ' Horizontal space between checkboxes
        Dim maxPerRow As Integer = 5 ' 5 checkboxes per row
        Dim counter As Integer = 0 ' Track items per row

        If Me.BusinessFundsReport.Checked Then maxPerRow = 1

        Dim panelControl As Panel = CType(Me.Controls.Find("ItemsPanel", True)(0), Panel)
        panelControl.Controls.Clear() ' Clear previous controls

        ' Fetch items from the database
        Dim items As New List(Of KeyValuePair(Of Integer, String))()
        items.Add(New KeyValuePair(Of Integer, String)(0, "All Funds")) ' First checkbox

        If Me.BusinessFundsReport.Checked Then

            Using conn As New OleDbConnection(GetConString)
                conn.Open()
                Using cmd As New OleDbCommand("SELECT DISTINCT ActivitySponsorsID, SponsorName FROM ActivitySponsors WHERE ActivitySponsorsID > 0", conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            items.Add(New KeyValuePair(Of Integer, String)(reader("ActivitySponsorsID"), reader("SponsorName").ToString()))
                        End While
                    End Using
                End Using
            End Using

        Else
            Using conn As New OleDbConnection(GetConString)
                conn.Open()
                Using cmd As New OleDbCommand("SELECT DISTINCT ItemID, ItemName, ItemCode FROM ActivityContributionsQuery WHERE ItemID > 0", conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            items.Add(New KeyValuePair(Of Integer, String)(reader("ItemID"), reader("ItemCode").ToString()))
                        End While
                    End Using
                End Using
            End Using
        End If


        ' Create checkboxes dynamically
        For Each item As KeyValuePair(Of Integer, String) In items
            Dim chk As New CheckBox With {
                .Text = item.Value,
                .Tag = item.Key,
                .AutoSize = True,
                .Location = New Point(xOffset, yOffset)
            }
            panelControl.Controls.Add(chk)

            counter += 1
            If counter Mod maxPerRow = 0 Then
                xOffset = 10
                yOffset += 30 ' Move to next row
            Else
                xOffset += spacing ' Move right
            End If
        Next
    End Sub

    Private Function GetSelectedItemIDs() As List(Of Integer)
        Dim selectedIDs As New List(Of Integer)

        Dim panelControl As Panel = CType(Me.Controls.Find("ItemsPanel", True)(0), Panel)

        ' Loop through checkboxes
        For Each ctrl As Control In panelControl.Controls
            If TypeOf ctrl Is CheckBox Then
                Dim chk As CheckBox = CType(ctrl, CheckBox)
                If chk.Checked Then
                    selectedIDs.Add(CInt(chk.Tag)) ' Get ItemID
                End If
            End If
        Next

        Return selectedIDs
    End Function


    Private Sub LoadDataGridViewMonthsBusiness()
        Using con As New OleDbConnection(connectionString)
            con.Open()

            ' Get selected years
            Dim selectedYears As New List(Of Integer)
            For Each ctrl As Control In YearsGroupBox.Controls
                If TypeOf ctrl Is CheckBox AndAlso CType(ctrl, CheckBox).Checked Then
                    selectedYears.Add(CInt(CType(ctrl, CheckBox).Text))
                End If
            Next
            If selectedYears.Count = 0 Then
                MessageBox.Show("Please select at least one year!")
                Return
            End If

            Dim isMonthly As Boolean = FilterMonthsCheckBox.Checked
            Dim isQuarterly As Boolean = QuarterlyCheckBox.Checked

            ' Validate Months or Quarters selection
            If isMonthly OrElse isQuarterly Then
                Dim atLeastOneSelected As Boolean = False

                For Each ctrl As Control In MonthsGroupBox.Controls
                    If TypeOf ctrl Is CheckBox AndAlso CType(ctrl, CheckBox).Checked Then
                        atLeastOneSelected = True
                        Exit For
                    End If
                Next

                If Not atLeastOneSelected Then
                    Dim mode As String = If(isMonthly, "Month", "Quarter")
                    MessageBox.Show("Please select at least one " & mode & "!")
                    Return
                End If
            End If

            ' Get selected groups
            Dim selectedGroups As New Dictionary(Of Integer, String)
            For Each ctrl As Control In ItemsPanel.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim cb As CheckBox = CType(ctrl, CheckBox)
                    If cb.Checked Then
                        Dim grpName As String = cb.Text.Trim()
                        Select Case grpName
                            Case "ENF TRUSTFUNDS" : selectedGroups.Add(1, grpName)
                            Case "CHURCH BUDGET FUNDS" : selectedGroups.Add(2, grpName)
                            Case "DEVELOPMENT FUNDS" : selectedGroups.Add(3, grpName)
                            Case "OTHER CHURCH FUNDS" : selectedGroups.Add(4, grpName)
                        End Select
                    End If
                End If
            Next
            If selectedGroups.Count = 0 Then
                MessageBox.Show("Please tick at least one account group in ItemsPanel!")
                Return
            End If


            Dim displayMode As Integer = cboDisplay.SelectedIndex ' 0 = Collections, 1 = Expenses, 2 = Both
            Dim dt As New DataTable()
            dt.Columns.Add("Period", GetType(String))
            dt.Columns.Add("Year", GetType(Integer))

            Dim mView As Integer = Me.CollectionstypeIDComboBox.SelectedIndex

            ' Add dynamic group columns
            For Each grpName As String In selectedGroups.Values
                Select Case displayMode
                    Case 0, 1
                        dt.Columns.Add(grpName, GetType(Decimal))
                    Case 2
                        dt.Columns.Add(grpName & " Receipts", GetType(Decimal))
                        dt.Columns.Add(grpName & " Payments", GetType(Decimal))
                End Select
            Next
            dt.Columns.Add("TOTAL", GetType(Decimal))


            For Each year As Integer In selectedYears
                Dim monthsToProcess As List(Of Integer) = If(isMonthly, GetSelectedMonths(), Enumerable.Range(1, 12).ToList())

                If isMonthly Then
                    For Each month As Integer In monthsToProcess
                        Dim row As DataRow = dt.NewRow()
                        row("Period") = New DateTime(year, month, 1).ToString("MMM yyyy")
                        row("Year") = year : row("TOTAL") = 0D
                        InitializeRowColumns(row, selectedGroups.Values, displayMode)

                        If displayMode = 1 Then
                            AddGroupDataEX(row, con, New Date(year, month, 1), New Date(year, month, 1).AddMonths(1).AddSeconds(-1), selectedGroups, displayMode)
                            dt.Rows.Add(row)

                        Else
                            AddGroupData(row, con, New Date(year, month, 1), New Date(year, month, 1).AddMonths(1).AddSeconds(-1), selectedGroups, displayMode)
                            dt.Rows.Add(row)

                        End If
                    Next
                ElseIf isQuarterly Then
                    For Each ctrl As Control In MonthsGroupBox.Controls
                        If TypeOf ctrl Is CheckBox Then
                            Dim chk As CheckBox = CType(ctrl, CheckBox)
                            If chk.Checked Then
                                ' Extract quarter number from checkbox text (e.g., "Q1")
                                Dim q As Integer = Integer.Parse(chk.Text.Substring(1))
                                Dim startMonth As Integer = (q - 1) * 3 + 1

                                Dim row As DataRow = dt.NewRow()
                                row("Period") = "Q" & q.ToString() & " " & year.ToString()
                                row("Year") = year
                                row("TOTAL") = 0D
                                InitializeRowColumns(row, selectedGroups.Values, displayMode)

                                If displayMode = 1 Then
                                    AddGroupDataEX(row, con,
                                  New Date(year, startMonth, 1),
                                  New Date(year, startMonth, 1).AddMonths(3).AddSeconds(-1),
                                  selectedGroups, displayMode)
                                Else
                                    AddGroupData(row, con,
                                  New Date(year, startMonth, 1),
                                  New Date(year, startMonth, 1).AddMonths(3).AddSeconds(-1),
                                  selectedGroups, displayMode)
                                End If
                              

                                dt.Rows.Add(row)
                            End If
                        End If
                    Next
                Else
                    Dim row As DataRow = dt.NewRow()
                    row("Period") = year.ToString()
                    row("Year") = year : row("TOTAL") = 0D
                    InitializeRowColumns(row, selectedGroups.Values, displayMode)

                    If mView = 2 Then
                        AddGroupDataEX(row, con, New Date(year, 1, 1), New Date(year, 12, 31, 23, 59, 59), selectedGroups, displayMode)
                    Else
                        AddGroupData(row, con, New Date(year, 1, 1), New Date(year, 12, 31, 23, 59, 59), selectedGroups, displayMode)
                    End If
                    dt.Rows.Add(row)
                End If
            Next

            ' Add Grand Total
            Dim grandRow As DataRow = dt.NewRow()
            grandRow("Period") = "Grand Total"
            grandRow("Year") = DBNull.Value
            grandRow("TOTAL") = 0D

            For Each g As String In selectedGroups.Values
                Select Case displayMode
                    Case 0, 1
                        Dim sum As Decimal = dt.AsEnumerable().Sum(Function(r) CDec(r(g)))
                        grandRow(g) = sum
                        grandRow("TOTAL") = CDec(grandRow("TOTAL")) + sum
                    Case 2
                        Dim sumR As Decimal = dt.AsEnumerable().Sum(Function(r) CDec(r(g & " Receipts")))
                        Dim sumP As Decimal = dt.AsEnumerable().Sum(Function(r) CDec(r(g & " Payments")))
                        grandRow(g & " Receipts") = sumR
                        grandRow(g & " Payments") = sumP
                        grandRow("TOTAL") = CDec(grandRow("TOTAL")) + sumR - sumP
                End Select
            Next
            dt.Rows.Add(grandRow)
            dt.AcceptChanges()

            ' Display
            Dim dgv As DataGridView = CType(MyTabControl.TabPages(3).Controls.Find("DataGridView1", True)(0), DataGridView)
            dgv.DataSource = dt
            dgv.Visible = True : dgv.BringToFront()

            ' Grid formatting
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgv.Columns("Period").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            dgv.Columns("Year").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
            dgv.ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
            dgv.EnableHeadersVisualStyles = False

            For Each col As DataGridViewColumn In dgv.Columns
                col.Width = 120
                If col.Name.ToUpper() <> "PERIOD" AndAlso col.Name.ToUpper() <> "YEAR" Then
                    col.DefaultCellStyle.Format = "N2" ' e.g., 1,234.56
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If
            Next

            ' Export
            ExportDataTableToPDF(dt)
            ExportDataTableToPDFNew(dt, dgv)
            ExportDataTableToExcel(dt)

            ' Graph
            Dim selectedColumns As New List(Of String)
            For Each g As String In selectedGroups.Values
                Select Case displayMode
                    Case 0, 1
                        selectedColumns.Add(g)
                    Case 2
                        selectedColumns.Add(g & " Receipts")
                        selectedColumns.Add(g & " Payments")
                End Select
            Next

            Select Case Me.SelectGraphComboBox.SelectedIndex

                Case 0
                    CreateProfessionalMultiBarGraph(dt, selectedColumns)
                Case 1
                    CreateProfessionalMultiLineGraph(dt, selectedColumns)
                Case 2
                    GenerateDynamicPieChart(dt)
                Case 3

            End Select
        End Using

    End Sub

    Private Sub InitializeRowColumns(ByVal row As DataRow, ByVal groups As ICollection(Of String), ByVal mode As Integer)
        For Each g As String In groups
            Select Case mode
                Case 0, 1
                    row(g) = 0D
                Case 2
                    row(g & " Receipts") = 0D
                    row(g & " Payments") = 0D
            End Select
        Next
    End Sub


    Private Sub AddGroupDataEX(ByRef row As DataRow, ByVal con As OleDbConnection, ByVal startDate As Date, ByVal endDate As Date, ByVal groupList As Dictionary(Of Integer, String), ByVal mode As Integer)
        Dim query As String = "SELECT AccountID, Amount, TransTypeID, DrCrID FROM ActivityContributionsQ WHERE TRANSTYPEID IN (27, 16, 14, 30, 29) AND AccountTypeID = 5 AND AccountID NOT IN (2, 5, 89) AND Dated BETWEEN ? AND ?"

        Using cmd As New OleDbCommand(query, con)
            cmd.Parameters.AddWithValue("@start", startDate)
            cmd.Parameters.AddWithValue("@end", endDate)

            Using reader As OleDbDataReader = cmd.ExecuteReader()
                Dim collections As New Dictionary(Of String, Decimal)()
                Dim expenses As New Dictionary(Of String, Decimal)()

                For Each g As String In groupList.Values
                    collections(g) = 0D
                    expenses(g) = 0D
                Next

                While reader.Read()
                    Dim accID As Integer = CInt(reader("AccountID"))
                    Dim amount As Decimal = CDec(reader("Amount"))
                    Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                    Dim drCrID As Integer = CInt(reader("DrCrID"))
                    Dim groupKey As String = ""

                    ' 🟨 Special handling for AccountID = 86
                    If accID = 86 Then
                        If mode = 0 Or mode = 2 Then
                            Dim value As Decimal = If({27, 16, 29}.Contains(transTypeID), If(transTypeID = 27 OrElse drCrID = 2, amount / 2, -amount / 2), 0)
                            If groupList.Values.Contains("ENF TRUSTFUNDS") Then collections("ENF TRUSTFUNDS") += value
                            If groupList.Values.Contains("OTHER CHURCH FUNDS") Then collections("OTHER CHURCH FUNDS") += value
                        End If
                        If mode = 1 Or mode = 2 Then
                            Dim value As Decimal = If({14, 30}.Contains(transTypeID), amount / 2, 0)
                            If groupList.Values.Contains("ENF TRUSTFUNDS") Then expenses("ENF TRUSTFUNDS") += value
                            If groupList.Values.Contains("OTHER CHURCH FUNDS") Then expenses("OTHER CHURCH FUNDS") += value
                        End If
                        Continue While
                    End If

                    ' 🟩 Main account grouping
                    If {84, 85, 87, 88}.Contains(accID) Then
                        groupKey = "ENF TRUSTFUNDS"
                    ElseIf accID = 3 Then
                        groupKey = "CHURCH BUDGET FUNDS"
                    ElseIf accID = 107 Then
                        groupKey = "DEVELOPMENT FUNDS"
                    ElseIf Not {2, 5, 89, 84, 85, 86, 87, 88, 3, 107}.Contains(accID) Then
                        groupKey = "OTHER CHURCH FUNDS"
                    Else
                        ' Skip anything else
                        Continue While
                    End If

                    If Not groupList.Values.Contains(groupKey) Then Continue While

                    ' 💰 Process Receipts
                    If mode = 0 Or mode = 2 Then
                        If {27, 16, 29}.Contains(transTypeID) Then
                            Dim value As Decimal = If(transTypeID = 27 OrElse drCrID = 2, amount, -amount)
                            collections(groupKey) += value
                        End If
                    End If

                    ' 💸 Process Payments
                    If mode = 1 Or mode = 2 Then
                        If {14, 30}.Contains(transTypeID) Then
                            expenses(groupKey) += amount
                        End If
                    End If
                End While

                ' Final data output
                For Each g As String In groupList.Values
                    Select Case mode
                        Case 0
                            row(g) = collections(g)
                            row("TOTAL") = CDec(row("TOTAL")) + collections(g)
                        Case 1
                            row(g) = expenses(g)
                            row("TOTAL") = CDec(row("TOTAL")) + expenses(g)
                        Case 2
                            row(g & " Receipts") = collections(g)
                            row(g & " Payments") = expenses(g)
                            row("TOTAL") = CDec(row("TOTAL")) + collections(g) - expenses(g)
                    End Select
                Next
            End Using
        End Using
    End Sub

    Private Sub AddGroupDataFIX(ByRef row As DataRow, ByVal con As OleDbConnection, ByVal startDate As Date, ByVal endDate As Date, ByVal groupList As Dictionary(Of Integer, String), ByVal mode As Integer)

        Dim query As String = "SELECT AccountID, Amount, TransTypeID, DrCrID FROM ActivityContributionsQ WHERE TRANSTYPEID IN (27, 16, 14, 30, 29) AND AccountTypeID = 5 AND AccountID NOT IN (2, 5, 89) AND Dated BETWEEN ? AND ?"

        Dim otherChurchFundIDs As Integer() = {
            3, 90, 100, 107, 108, 109, 110, 111, 112, 113, 114, 115, 116, 118,
            120, 122, 130, 132, 134, 135, 138, 139, 140, 142, 145, 146, 150,
            151, 152, 155, 156, 158, 160, 170, 171, 172, 173, 174, 180, 181,
            182, 183, 184, 185, 186, 187, 188, 189
        }

        Using cmd As New OleDbCommand(query, con)
            cmd.Parameters.AddWithValue("@start", startDate)
            cmd.Parameters.AddWithValue("@end", endDate)

            Using reader As OleDbDataReader = cmd.ExecuteReader()
                Dim collections As New Dictionary(Of String, Decimal)()
                Dim expenses As New Dictionary(Of String, Decimal)()

                For Each g As String In groupList.Values
                    collections(g) = 0D
                    expenses(g) = 0D
                Next

                While reader.Read()
                    Dim accID As Integer = CInt(reader("AccountID"))
                    Dim amount As Decimal = CDec(reader("Amount"))
                    Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                    Dim drCrID As Integer = CInt(reader("DrCrID"))
                    Dim groupKey As String = ""

                    ' Special handling for AccountID = 86
                    If accID = 86 Then
                        If mode = 0 Or mode = 2 Then
                            Dim value As Decimal = If({27, 16, 29}.Contains(transTypeID), If(transTypeID = 27 OrElse drCrID = 2, amount / 2, -amount / 2), 0)
                            If groupList.Values.Contains("ENF TRUSTFUNDS") Then collections("ENF TRUSTFUNDS") += value
                            If groupList.Values.Contains("OTHER CHURCH FUNDS") Then collections("OTHER CHURCH FUNDS") += value
                        End If
                        If mode = 1 Or mode = 2 Then
                            Dim value As Decimal = If({14, 30}.Contains(transTypeID), amount / 2, 0)
                            If groupList.Values.Contains("ENF TRUSTFUNDS") Then expenses("ENF TRUSTFUNDS") += value
                            If groupList.Values.Contains("OTHER CHURCH FUNDS") Then expenses("OTHER CHURCH FUNDS") += value
                        End If
                        Continue While
                    End If

                    ' Main group mapping
                    If {84, 85, 87, 88}.Contains(accID) Then
                        groupKey = "ENF TRUSTFUNDS"
                    ElseIf accID = 3 Then
                        groupKey = "CHURCH BUDGET FUNDS"
                    ElseIf accID = 107 Then
                        groupKey = "DEVELOPMENT FUNDS"
                    ElseIf otherChurchFundIDs.Contains(accID) Then
                        groupKey = "OTHER CHURCH FUNDS"
                    Else
                        Continue While
                    End If

                    If Not groupList.Values.Contains(groupKey) Then Continue While

                    ' Receipts
                    If mode = 0 Or mode = 2 Then
                        If {27, 16, 29}.Contains(transTypeID) Then
                            Dim value As Decimal = If(transTypeID = 27 OrElse drCrID = 2, amount, -amount)
                            collections(groupKey) += value
                        End If
                    End If

                    ' Payments
                    If mode = 1 Or mode = 2 Then
                        If {14, 30}.Contains(transTypeID) Then
                            expenses(groupKey) += amount
                        End If
                    End If
                End While

                ' Final output to row
                For Each g As String In groupList.Values
                    Select Case mode
                        Case 0
                            row(g) = collections(g)
                            row("TOTAL") = CDec(row("TOTAL")) + collections(g)
                        Case 1
                            row(g) = expenses(g)
                            row("TOTAL") = CDec(row("TOTAL")) + expenses(g)
                        Case 2
                            row(g & " Receipts") = collections(g)
                            row(g & " Payments") = expenses(g)
                            row("TOTAL") = CDec(row("TOTAL")) + collections(g) - expenses(g)
                    End Select
                Next
            End Using
        End Using
    End Sub

    Private Sub AddGroupData(ByRef row As DataRow, ByVal con As OleDbConnection, ByVal startDate As Date, ByVal endDate As Date, ByVal groupList As Dictionary(Of Integer, String), ByVal mode As Integer)
        ' Initialize dictionaries for collections and expenses
        Dim collections As New Dictionary(Of String, Decimal)()
        Dim expenses As New Dictionary(Of String, Decimal)()

        ' Initialize all groups
        For Each g As String In groupList.Values
            collections(g) = 0D
            expenses(g) = 0D
        Next

        Dim mView As Integer = Me.CollectionstypeIDComboBox.SelectedIndex

        ' ===== PROCESS COLLECTIONS =====
        Dim collectionsQuery As String = "SELECT AccountID, Amount, TransTypeID, DrCrID, ItemID FROM ActivityContributionsQuery " & _
                                       "WHERE TRANSTYPEID IN (8) And AccountTypeID = 9 " & _
                                       "AND Dated BETWEEN ? AND ?"

        Select Case mView

            Case 0 'Itemized
                Using cmd As New OleDbCommand(collectionsQuery, con)
                    cmd.Parameters.AddWithValue("@start", startDate)
                    cmd.Parameters.AddWithValue("@end", endDate)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim accID As Integer = CInt(reader("ItemID"))
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                            Dim drCrID As Integer = CInt(reader("DrCrID"))
                            Dim groupKey As String = ""

                            ' Special handling for AccountID = 80 (collections equivalent of AccountID 86)
                            If accID = 4 Then
                                If mode = 0 Or mode = 2 Then
                                    Dim value As Decimal = 0
                                    If {8}.Contains(transTypeID) Then
                                        value = If(transTypeID = 27 OrElse drCrID = 2, amount / 2, -amount / 2)
                                    End If

                                    If groupList.Values.Contains("ENF TRUSTFUNDS") Then collections("ENF TRUSTFUNDS") += value
                                    If groupList.Values.Contains("OTHER CHURCH FUNDS") Then collections("OTHER CHURCH FUNDS") += value
                                End If
                                Continue While
                            End If

                            ' Main account grouping for collections
                            If {1, 20, 3, 2}.Contains(accID) Then
                                groupKey = "ENF TRUSTFUNDS"
                            ElseIf accID = 5 Then
                                groupKey = "CHURCH BUDGET FUNDS"
                            ElseIf accID = 27 Then
                                groupKey = "DEVELOPMENT FUNDS"
                            ElseIf Not {1, 20, 4, 3, 2, 5, 27}.Contains(accID) Then
                                groupKey = "OTHER CHURCH FUNDS"
                            Else
                                Continue While
                            End If

                            If Not groupList.Values.Contains(groupKey) Then Continue While

                            ' Process receipts (collections)
                            If mode = 0 Or mode = 2 Then
                                If {8}.Contains(transTypeID) Then
                                    Dim value As Decimal = If(transTypeID = 27 OrElse drCrID = 2, amount, -amount)
                                    collections(groupKey) += value
                                End If
                            End If
                        End While
                    End Using
                End Using
            Case 1
                Using cmd As New OleDbCommand(collectionsQuery, con)
                    cmd.Parameters.AddWithValue("@start", startDate)
                    cmd.Parameters.AddWithValue("@end", endDate)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim accID As Integer = CInt(reader("AccountID"))
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                            Dim drCrID As Integer = CInt(reader("DrCrID"))
                            Dim groupKey As String = ""

                            ' Special handling for AccountID = 80 (collections equivalent of AccountID 86)
                            If accID = 80 Then
                                If mode = 0 Or mode = 2 Then
                                    Dim value As Decimal = 0
                                    If {8}.Contains(transTypeID) Then
                                        value = If(transTypeID = 27 OrElse drCrID = 2, amount / 2, -amount / 2)
                                    End If

                                    If groupList.Values.Contains("ENF TRUSTFUNDS") Then collections("ENF TRUSTFUNDS") += value
                                    If groupList.Values.Contains("OTHER CHURCH FUNDS") Then collections("OTHER CHURCH FUNDS") += value
                                End If
                                Continue While
                            End If

                            ' Main account grouping for collections
                            If {68, 78, 70, 79}.Contains(accID) Then
                                groupKey = "ENF TRUSTFUNDS"
                            ElseIf accID = 195 Then
                                groupKey = "CHURCH BUDGET FUNDS"
                            ElseIf accID = 71 Then
                                groupKey = "DEVELOPMENT FUNDS"
                            ElseIf Not {68, 78, 80, 70, 79, 195, 71}.Contains(accID) Then
                                groupKey = "OTHER CHURCH FUNDS"
                            Else
                                Continue While
                            End If

                            If Not groupList.Values.Contains(groupKey) Then Continue While

                            ' Process receipts (collections)
                            If mode = 0 Or mode = 2 Then
                                If {8}.Contains(transTypeID) Then
                                    Dim value As Decimal = If(transTypeID = 27 OrElse drCrID = 2, amount, -amount)
                                    collections(groupKey) += value
                                End If
                            End If
                        End While
                    End Using
                End Using
            Case 2

        End Select


        ' ===== PROCESS EXPENSES =====
        Dim expensesQuery As String = "SELECT AccountID, Amount, TransTypeID, DrCrID FROM ActivityContributionsQ " & _
                                    "WHERE TRANSTYPEID IN (27, 16, 14, 30, 29) AND AccountTypeID = 5 " & _
                                    "AND AccountID NOT IN (2, 5, 89) AND Dated BETWEEN ? AND ?"

        Using cmd As New OleDbCommand(expensesQuery, con)
            cmd.Parameters.AddWithValue("@start", startDate)
            cmd.Parameters.AddWithValue("@end", endDate)

            Using reader As OleDbDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Dim accID As Integer = CInt(reader("AccountID"))
                    Dim amount As Decimal = CDec(reader("Amount"))
                    Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                    Dim drCrID As Integer = CInt(reader("DrCrID"))
                    Dim groupKey As String = ""

                    ' Special handling for AccountID = 86 (expenses)
                    If accID = 86 Then
                        If mode = 1 Or mode = 2 Then
                            Dim value As Decimal = 0
                            If {14, 30}.Contains(transTypeID) Then
                                value = amount / 2
                            End If

                            If groupList.Values.Contains("ENF TRUSTFUNDS") Then expenses("ENF TRUSTFUNDS") += value
                            If groupList.Values.Contains("OTHER CHURCH FUNDS") Then expenses("OTHER CHURCH FUNDS") += value
                        End If
                        Continue While
                    End If

                    ' Main account grouping for expenses
                    If {84, 85, 87, 88}.Contains(accID) Then
                        groupKey = "ENF TRUSTFUNDS"
                    ElseIf accID = 3 Then
                        groupKey = "CHURCH BUDGET FUNDS"
                    ElseIf accID = 107 Then
                        groupKey = "DEVELOPMENT FUNDS"
                    ElseIf Not {2, 5, 89, 84, 85, 86, 87, 88, 3, 107}.Contains(accID) Then
                        groupKey = "OTHER CHURCH FUNDS"
                    Else
                        Continue While
                    End If

                    If Not groupList.Values.Contains(groupKey) Then Continue While

                    ' Process payments (expenses)
                    If mode = 1 Or mode = 2 Then
                        If {14, 30}.Contains(transTypeID) Then
                            expenses(groupKey) += amount
                        End If
                    End If
                End While
            End Using
        End Using

        ' ===== FINAL DATA OUTPUT =====
        For Each g As String In groupList.Values
            Select Case mode
                Case 0  ' Receipts only
                    row(g) = collections(g)
                    row("TOTAL") = CDec(row("TOTAL")) + collections(g)
                Case 1  ' Payments only
                    row(g) = expenses(g)
                    row("TOTAL") = CDec(row("TOTAL")) + expenses(g)
                Case 2  ' Both receipts and payments
                    row(g & " Receipts") = collections(g)
                    row(g & " Payments") = expenses(g)
                    row("TOTAL") = CDec(row("TOTAL")) + collections(g) - expenses(g)
            End Select
        Next
    End Sub
Private Sub LoadDataGridViewYearsBusiness()
        Using con As New OleDbConnection(connectionString)
            con.Open()

            ' Step 1: Get selected years
            Dim selectedYears As New List(Of Integer)
            For Each ctrl As Control In YearsGroupBox.Controls
                If TypeOf ctrl Is CheckBox AndAlso CType(ctrl, CheckBox).Checked Then
                    selectedYears.Add(CInt(CType(ctrl, CheckBox).Text))
                End If
            Next
            If selectedYears.Count = 0 Then
                MessageBox.Show("Please select at least one year!")
                Return
            End If


            ' Step 2: Get selected fund groups
            Dim selectedGroups As New List(Of String)
            For Each ctrl As Control In ItemsPanel.Controls
                If TypeOf ctrl Is CheckBox AndAlso CType(ctrl, CheckBox).Checked Then
                    selectedGroups.Add(CType(ctrl, CheckBox).Text.Trim().ToUpper())
                End If
            Next
            If selectedGroups.Count = 0 Then
                MessageBox.Show("Please select at least one fund group!")
                Return
            End If

            ' Step 3: Setup DataTable
            Dim dt As New DataTable()
            dt.Columns.Add("Year", GetType(Integer))
            Dim mode As Integer = cboDisplay.SelectedIndex ' 0: Collections, 1: Expenses, 2: Both

            For Each group As String In selectedGroups
                If mode = 2 Then
                    dt.Columns.Add(group & " Receipts", GetType(Decimal))
                    dt.Columns.Add(group & " Payments", GetType(Decimal))
                Else
                    dt.Columns.Add(group, GetType(Decimal))
                End If
            Next
            dt.Columns.Add("TOTAL", GetType(Decimal))

            ' Step 4: Mapping
            Dim enfAccounts() As Integer = {84, 85, 86, 87, 88}
            Dim budgetAccount As Integer = 3
            Dim devAccount As Integer = 107

            ' Step 5: Loop years
            For Each year As Integer In selectedYears
                Dim row As DataRow = dt.NewRow()
                row("Year") = year
                Dim rowTotal As Decimal = 0D
                Dim startDate As New Date(year, 1, 1)
                Dim endDate As New Date(year, 12, 31)

                Dim sql As String = "SELECT AccountID, Amount, TransTypeID, DrCrID FROM ActivityContributionsQ WHERE Dated BETWEEN ? AND ?"
                Using cmd As New OleDbCommand(sql, con)
                    cmd.Parameters.AddWithValue("@Start", startDate)
                    cmd.Parameters.AddWithValue("@End", endDate)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        Dim groupTotals As New Dictionary(Of String, Decimal)
                        For Each group As String In selectedGroups
                            If mode = 2 Then
                                groupTotals(group & " Receipts") = 0D
                                groupTotals(group & " Payments") = 0D
                            Else
                                groupTotals(group) = 0D
                            End If
                        Next

                        While reader.Read()
                            Dim accountID As Integer = CInt(reader("AccountID"))
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                            Dim drCrID As Integer = CInt(reader("DrCrID"))

                            ' Determine fund group
                            Dim groupName As String = ""
                            If enfAccounts.Contains(accountID) Then
                                groupName = "ENF TRUSTFUNDS"
                            ElseIf accountID = budgetAccount Then
                                groupName = "CHURCH BUDGET FUND"
                            ElseIf accountID = devAccount Then
                                groupName = "DEVELOPMENT FUND"
                            Else
                                groupName = "OTHER CHURCH FUNDS"
                            End If
                            If Not selectedGroups.Contains(groupName) Then Continue While

                            Dim isCollection As Boolean = (transTypeID = 27 OrElse transTypeID = 16 OrElse transTypeID = 29)
                            Dim isExpense As Boolean = (transTypeID = 14 OrElse transTypeID = 30)
                            If mode = 0 AndAlso Not isCollection Then Continue While
                            If mode = 1 AndAlso Not isExpense Then Continue While
                            If mode = 2 AndAlso Not (isCollection OrElse isExpense) Then Continue While

                            Dim value As Decimal = If(isCollection, If(transTypeID = 27, amount, If(drCrID = 2, amount, -amount)), amount)

                            ' Special case for 86
                            If accountID = 86 Then
                                If selectedGroups.Contains("ENF TRUSTFUNDS") Then
                                    If mode = 2 Then
                                        groupTotals("ENF TRUSTFUNDS Receipts") += value * 0.5D
                                    Else
                                        groupTotals("ENF TRUSTFUNDS") += value * 0.5D
                                    End If
                                End If
                                If selectedGroups.Contains("OTHER CHURCH FUNDS") Then
                                    If mode = 2 Then
                                        groupTotals("OTHER CHURCH FUNDS Receipts") += value * 0.5D
                                    Else
                                        groupTotals("OTHER CHURCH FUNDS") += value * 0.5D
                                    End If
                                End If
                            Else
                                If mode = 2 Then
                                    Dim colName As String = groupName & If(isCollection, " Receipts", " Payments")
                                    groupTotals(colName) += value
                                Else
                                    groupTotals(groupName) += value
                                End If
                            End If
                        End While

                        ' Write row values
                        For Each kvp As KeyValuePair(Of String, Decimal) In groupTotals
                            row(kvp.Key) = kvp.Value
                            rowTotal += kvp.Value
                        Next

                        row("TOTAL") = rowTotal
                        dt.Rows.Add(row)
                    End Using
                End Using
            Next

            ' Step 6: Grand Total Row
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Year") = DBNull.Value
            Dim grandTotal As Decimal = 0D

            For Each col As DataColumn In dt.Columns
                If col.ColumnName <> "Year" Then
                    Dim sum As Decimal = dt.AsEnumerable().Where(Function(r) Not IsDBNull(r(col.ColumnName))).Sum(Function(r) CDec(r(col.ColumnName)))
                    totalRow(col.ColumnName) = sum
                    If col.ColumnName <> "TOTAL" Then
                        grandTotal += sum
                    End If
                End If
            Next
            totalRow("TOTAL") = grandTotal
            dt.Rows.Add(totalRow)

            ' Step 7: Bind
            Dim dgvControls() As Control = MyTabControl.TabPages(3).Controls.Find("DataGridView1", True)
            If dgvControls.Length = 0 Then
                MessageBox.Show("DataGridView1 not found!")
                Return
            End If

            Dim dgv As DataGridView = CType(dgvControls(0), DataGridView)
            dgv.DataSource = dt
            dgv.Columns("Year").Width = 70

            For Each col As DataColumn In dt.Columns
                If col.ColumnName <> "Year" Then
                    dgv.Columns(col.ColumnName).Width = 150
                    dgv.Columns(col.ColumnName).DefaultCellStyle.Format = "N2"
                    dgv.Columns(col.ColumnName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If
            Next

            dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
            dgv.ColumnHeadersHeight = 30
            dgv.EnableHeadersVisualStyles = False
            dgv.RowTemplate.Height = 25
            dgv.RowHeadersVisible = False
            dgv.ReadOnly = True
            dgv.AllowUserToAddRows = False
            dgv.Visible = True
            dgv.BringToFront()
            dgv.Size = New Size(900, 400)

            ' Export
            ExportDataTableToPDF(dt)
            ExportDataTableToExcel(dt)
        End Using
    End Sub



#End Region
    Private Sub frmCashSale_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
        End If
        FrmShown = True

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        MainMDI.StatusLabel.Text = "Ready..."
        Me.Close()

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If FrmShown And Not FrmClosing Then

            Call FillStudentsGrid()

            Call LoadReports()

        End If
    End Sub

    Private bmp As Bitmap

    Sub SendAllSMS(ByVal startDate As Date, ByVal endDate As Date)
        Dim con As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Church.accdb;")
        con.Open()

        ' Query the ActivityContributionsQuery with the necessary conditions
        Dim query As String = "SELECT JournalID, MemberName, Phone, SabbathDate, Contribution, Amount FROM ActivityContributionsQuery WHERE Posted=True AND isSent=False AND Dated BETWEEN ? AND ?"
        Dim cmd As New OleDbCommand(query, con)
        cmd.Parameters.AddWithValue("?", startDate)
        cmd.Parameters.AddWithValue("?", endDate)

        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        Dim messagesSent As New List(Of String)
        Dim journalMessages As New Dictionary(Of Integer, String) ' Dictionary to hold messages per JournalID

        ' Loop through the results from the query
        While reader.Read()
            Dim journalID As Integer = reader("JournalID")
            Dim name As String = reader("MemberName").ToString()
            Dim phone As String = reader("Phone").ToString()
            Dim sabbathDate As String = CDate(reader("SabbathDate")).ToString("dd-MMM-yyyy")
            Dim contribution As String = reader("Contribution").ToString()
            Dim amount As String = FormatNumber(reader("Amount"), 2)

            ' Check if this JournalID is already in the dictionary
            If Not journalMessages.ContainsKey(journalID) Then
                ' If not, add a new entry
                journalMessages(journalID) = "Dear " & name & ", your contribution(s) for Sabbath " & sabbathDate & ":" & vbCrLf
            End If

            ' Append the current contribution and amount to the message for this JournalID
            journalMessages(journalID) &= "- " & contribution & ": KES " & amount & vbCrLf
        End While

        reader.Close()

        ' Add a final "Thank you" and church sign off to the message
        Dim churchSignOff As String = "Thank you for your contribution! From EMBAKASI CENTRAL SDA Church."

        ' Now, send SMS for each JournalID
        For Each journalID As Integer In journalMessages.Keys
            Dim phone As String = GetPhoneNumberForJournalID(con, journalID) ' Fetch phone number for JournalID
            Dim message As String = journalMessages(journalID) & vbCrLf & churchSignOff

            ' Validate phone number before sending SMS
            If IsValidKenyanNumber(phone) Then
                ' Send SMS
                If SendSMS(phone, message) Then
                    ' Mark as sent in the Journal table after sending SMS
                    Dim updateCmd As New OleDbCommand("UPDATE Journal SET isSent=True WHERE JournalID=?", con)
                    updateCmd.Parameters.AddWithValue("?", journalID)
                    updateCmd.ExecuteNonQuery()

                    messagesSent.Add("SMS sent to " & phone)
                Else
                    messagesSent.Add("❌ Failed to send SMS to " & phone)
                End If
            Else
                messagesSent.Add("❌ Invalid phone for JournalID " & journalID)
            End If
        Next

        con.Close()

        ' Show summary of sent SMS
        MsgBox("SMS Summary:" & vbCrLf & String.Join(vbCrLf, messagesSent))
    End Sub

    ' Helper function to get the phone number for a JournalID
    Function GetPhoneNumberForJournalID(ByVal con As OleDbConnection, ByVal journalID As Integer) As String
        Dim cmd As New OleDbCommand("SELECT Phone FROM Journal WHERE JournalID=?", con)
        cmd.Parameters.AddWithValue("?", journalID)
        Dim phone As String = cmd.ExecuteScalar().ToString()
        Return phone
    End Function

    ' Simple Kenyan phone validator
    Function IsValidKenyanNumber(ByVal number As String) As Boolean
        Return number.Length = 10 AndAlso (number.StartsWith("07") OrElse number.StartsWith("01")) AndAlso IsNumeric(number)
    End Function

    ' Function to send SMS and track it in the SMS_Sent table
    Sub SendSMSAndTrackOLDS(ByVal journalID As Integer, ByVal phone As String, ByVal message As String)
        ' Example SMS sending function (replace this with your actual API call)
        ' Assuming SendSMS returns True if the SMS was successfully sent
        If SendSMS(phone, message) Then
            ' If SMS was sent successfully, insert the record into SMS_Sent table

            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed, Depa) VALUES (?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Sent")
                insertSMS.Parameters.AddWithValue("?", False) ' False means not failed

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try
        Else
            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed) VALUES (?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Failed")
                insertSMS.Parameters.AddWithValue("?", True) ' False means not failed

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try

        End If
    End Sub

    Sub SendSMSAndTrack(ByVal journalID As Integer, ByVal phone As String, ByVal message As String, Optional ByVal myDepartmentID As Integer = 0)
        ' Example SMS sending function (replace this with your actual API call)
        ' Assuming SendSMS returns True if the SMS was successfully sent
        If SendSMS(phone, message) Then
            ' If SMS was sent successfully, insert the record into SMS_Sent table

            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed, DepartmentID) VALUES (?, ?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Sent")
                insertSMS.Parameters.AddWithValue("?", False) ' False means not failed
                insertSMS.Parameters.AddWithValue("?", myDepartmentID)

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try
        Else
            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed, DepartmentID) VALUES (?, ?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Failed")
                insertSMS.Parameters.AddWithValue("?", True) ' False means not failed
                insertSMS.Parameters.AddWithValue("?", myDepartmentID)

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try

        End If
    End Sub

    Sub SendAllSMSTwo(ByVal startDate As Date, ByVal endDate As Date)

        Dim con As New OleDbConnection(GetConString)
        con.Open()

        ' 1. Fetch all relevant records within date range
        Dim query As String = "SELECT JournalID, MemberName, Tel, Dated, ItemName, Amount, ItemCode, JournalNo FROM ActivityContributionsQuery WHERE isSent = False And Dated BETWEEN ? AND ? ORDER BY JournalID"
        Dim cmd As New OleDbCommand(query, con)
        cmd.Parameters.AddWithValue("?", startDate)
        cmd.Parameters.AddWithValue("?", endDate)

        Dim reader As OleDbDataReader = cmd.ExecuteReader()

        ' 2. Dictionary to group by JournalID
        Dim journalData As New Dictionary(Of Integer, List(Of String))()
        Dim journalInfo As New Dictionary(Of Integer, Tuple(Of String, String, String))() ' JournalID -> (MemberName, Phone, Date)
        Dim Rcpt As String = ""

        While reader.Read()
            Dim journalID As Integer = reader("JournalID")
            Dim name As String = reader("MemberName").ToString()
            Dim phone As String = reader("Tel").ToString()
            Dim dated As String = CDate(reader("Dated")).ToString("dd-MM-yy")
            Dim item As String = ""
            item = reader("ItemCode").ToString()

            Dim fullName As String = reader("MemberName").ToString().Trim()
            fullName = System.Text.RegularExpressions.Regex.Replace(fullName, "\s+", " ")

            Dim parts() As String = fullName.Split(" "c)

            Dim shortName As String = ""

            If parts.Length >= 2 Then
                shortName = parts(0) & " " & parts(1)
            ElseIf parts.Length = 1 Then
                shortName = parts(0)
            End If

            If item.Length = 0 Or item = "" Then
                item = reader("ItemName").ToString()

            End If

            Rcpt = reader("JournalNo").ToString()
            Dim amount As String = FormatNumber(reader("Amount"), 0)
            name = shortName

            ' Add each item contribution to the list
            If Not journalData.ContainsKey(journalID) Then
                journalData(journalID) = New List(Of String)()
                journalInfo(journalID) = Tuple.Create(name, phone, dated)
            End If

            journalData(journalID).Add(item & "-" & amount & "/=")
        End While
        reader.Close()

        Dim total As Integer = journalData.Count
        Dim counter As Integer = 0

        Dim smsForm As New frmSmsProgress()
        smsForm.progressBarSms.Maximum = total
        smsForm.Show()
        ' 3. Send SMS per JournalID
        For Each journalID As Integer In journalData.Keys

            counter += 1

            Dim contributions As List(Of String) = journalData(journalID)
            Dim info = journalInfo(journalID)
            Dim name As String = info.Item1
            Dim phone As String = info.Item2
            Dim dated As String = info.Item3
            'Dim Rcpt As String = info.Item7
            Rcpt = GetFieldVal("Journal", "JournalNo", "JournalID = " & journalID, "journalID > 0", )

            'Get field Val
            ' phone = "0728172134" ' <-- For testing: remove this in production
            ' Format phone number (remove leading 0, add +254)
            If phone.StartsWith("0") AndAlso phone.Length > 1 Then
                phone = "+254" & phone.Substring(1)
            ElseIf phone.StartsWith("254") Then
                phone = "+" & phone
            ElseIf Not phone.StartsWith("+254") Then
                phone = "+254" & phone ' For numbers without leading 0
            End If

            ' Build message
            '  Dim message As String = "Dear " & name & ", your contributions on " & dated & " for :" & vbCrLf
            Dim message As String = "Dear " & name
            message &= vbCrLf & "Your contributions on " & dated & " is received:" & vbCrLf
            message &= String.Join(vbCrLf, contributions) & vbCrLf
            message &= "RCPT No.:" & Rcpt
            message &= vbCrLf & "Thanks. TREASURY."
            message &= vbCrLf & vbCrLf & "Any Inquiries Contact - 0706 268876."

            ' 👉 Update popup form
            smsForm.UpdateProgress(phone, counter, total)

            ' Optional: Check length of message
            If phone.Length > 0 Then

                If message.Length <= 160 Then
                    SendSMSAndTrack(journalID, phone, message)
                Else
                    ' You can choose to send as is, split, or trim - for now we just send it
                    SendSMSAndTrack(journalID, phone, message)
                End If



            End If
        Next

        smsForm.Close()
        MsgBox("All SMS messages have been sent.", MsgBoxStyle.Information)

    End Sub

    Public Function SendSMS(ByVal phoneNumber As String, ByVal message As String) As Boolean
        Try
            ' Force TLS 1.2 for security
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' TLS 1.2

            Dim username As String = "EMBACENTSDA"
            Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
            Dim senderId As String = "EMBACENTSDA" ' Add your approved sender ID here
            Dim url As String = "https://api.africastalking.com/version1/messaging"

            ' Prepare POST data with senderId (added 'from' parameter)
            Dim postData As String = String.Format("username={0}&to={1}&message={2}&from={3}",
                                                 username,
                                                 phoneNumber,
                                                 Uri.EscapeDataString(message),
                                                 senderId)

            ' Create request
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.Headers.Add("apiKey", apiKey)
            request.ContentType = "application/x-www-form-urlencoded"

            ' Write data
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)
            request.ContentLength = byteArray.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(byteArray, 0, byteArray.Length)
            End Using


            ' Get response
            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim result As String = reader.ReadToEnd()

                    ' Check for XML response format
                    If result.Contains("<AfricasTalkingResponse>") Then
                        ' Check for success (look for "Sent to 1/1" in the message)
                        If result.Contains("<Message>Sent to 1/1") Then
                            Return True
                        ElseIf result.Contains("<status>UserInBlacklist</status>") Then
                            ' Check if this is a premium/shortcode number that can bypass restrictions
                            If phoneNumber.StartsWith("+2547") Or phoneNumber.StartsWith("+2541") Then ' Kenyan mobile number
                                ' Attempt to unblock via USSD (this may not work for all carriers)
                                Dim ussdCode As String = "*456*9#"
                                MsgBox("Number {phoneNumber} is blocked. Ask recipient to dial {ussdCode} to unblock promotional messages")

                                ' Optionally try resending as transactional SMS
                                ' You would need to check with Africa's Talking for proper implementation
                                ' Dim transactionalResult = SendTransactionalSMS(phoneNumber, message)
                            End If

                            ' Refund wallet since message wasn't delivered
                            '  RefundWalletDeduction(phoneNumber, message.Length) ' Implement this function

                            Return False
                        Else
                            ' Try to extract the error message from XML
                            Dim msgStart As Integer = result.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = result.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                Dim errorMsg As String = result.Substring(msgStart, msgEnd - msgStart)
                                MsgBox("SMS sending failed: " & errorMsg)
                            Else
                                MsgBox("SMS sending failed. Response: " & result)
                            End If
                            Return False
                        End If
                    Else
                        ' Handle non-XML responses
                        MsgBox("Unexpected response format: " & result)
                        Return False
                    End If
                End Using
            End Using


        Catch ex As WebException
            ' Handle web exceptions specifically
            If ex.Response IsNot Nothing Then
                Using stream As Stream = ex.Response.GetResponseStream()
                    Using reader As New StreamReader(stream)
                        Dim errorResponse As String = reader.ReadToEnd()
                        If errorResponse.Contains("<AfricasTalkingResponse>") Then
                            Dim msgStart As Integer = errorResponse.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = errorResponse.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                MsgBox("API Error: " & errorResponse.Substring(msgStart, msgEnd - msgStart))
                            Else
                                MsgBox("API Error: " & errorResponse)
                            End If
                        Else
                            MsgBox("API Error: " & errorResponse)
                        End If
                    End Using
                End Using
            Else
                MsgBox("Network Error: " & ex.Message)
            End If
            Return False

        Catch ex As Exception
            MsgBox("Error sending SMS: " & ex.Message)
            Return False
        End Try
    End Function

    ' Main SMS sending function with complete error handling
    Public Function SendSMSNEW2025(ByVal phoneNumber As String, ByVal message As String) As Boolean
        Try
            ' Force TLS 1.2
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

            Dim atResponse = SendSMS(phoneNumber, message)
            Dim xmlDoc As New XmlDocument()
            xmlDoc.LoadXml(atResponse)

            ' Parse response
            Dim statusNode = xmlDoc.SelectSingleNode("//status")
            Dim messageNode = xmlDoc.SelectSingleNode("//Message")

            If messageNode.InnerText.Contains("Sent to 1/1") Then
                Return True
            ElseIf statusNode IsNot Nothing Then
                HandleSMSFailure(statusNode.InnerText, phoneNumber, message.Length, atResponse)
            Else
                HandleGenericFailure(atResponse)
            End If

            Return False
        Catch ex As Exception
            LogError("SMS sending failed: " & ex.ToString())
            Return False
        End Try
    End Function

    Private Sub HandleGenericFailure(ByVal fullResponse As String)
        Try
            ' Log to database
            LogGenericFailure("UNKNOWN", fullResponse) ' Phone number unknown in this context

            ' Extract error message if possible
            Dim errorMsg As String = "Unknown error occurred"
            If fullResponse.Contains("<Message>") Then
                Dim msgStart As Integer = fullResponse.IndexOf("<Message>") + 9
                Dim msgEnd As Integer = fullResponse.IndexOf("</Message>", msgStart)
                If msgStart >= 0 AndAlso msgEnd > msgStart Then
                    errorMsg = fullResponse.Substring(msgStart, msgEnd - msgStart)
                End If
            End If

            ' Show user-friendly message
            MsgBox("Message sending failed: {errorMsg}" & vbCrLf &
               "Please check logs for details.",
               MsgBoxStyle.Exclamation,
               "SMS Error")

            ' Optional: Alert technical team
            AlertTechnicalTeam("Generic SMS Failure: {errorMsg}", fullResponse)

        Catch ex As Exception
            ' If even error handling fails
            File.AppendAllText("CriticalErrors.log",
                "{DateTime.Now}: Failed to handle generic failure - {ex.Message}{vbCrLf}")
        End Try
    End Sub

    Private Sub AlertTechnicalTeam(ByVal alertMessage As String, ByVal fullDetails As String)
        Try
            ' Store alert in database
            Using conn As New OleDbConnection(GetConString())
                Dim cmd As New OleDbCommand(
                    "INSERT INTO TechnicalAlerts (AlertMessage, Details, AlertDate) " &
                    "VALUES (?, ?, ?)", conn)

                cmd.Parameters.AddWithValue("?", alertMessage)
                cmd.Parameters.AddWithValue("?", fullDetails)
                cmd.Parameters.AddWithValue("?", DateTime.Now)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using

            ' Optional: Send email alert (uncomment to use)
            ' SendEmailAlert("tech-team@yourdomain.com", "SMS Failure Alert", alertMessage)

        Catch ex As Exception
            LogError("Failed to send technical alert: {ex.Message}")
        End Try
    End Sub
    ' Supporting functions (add these to your class)
    Private Sub HandleSMSFailure(ByVal status As String, ByVal phoneNumber As String, ByVal messageLength As Integer, ByVal fullResponse As String)
        Select Case status
            Case "UserInBlacklist"
                LogBlacklistedAttempt(phoneNumber, fullResponse)
                ShowUserOptInInstructions(phoneNumber)
                RefundWalletDeduction(phoneNumber, messageLength)

            Case "RejectedByGateway"
                LogGatewayRejection(phoneNumber, fullResponse)
                MsgBox("Message rejected by carrier gateway")

            Case Else
                LogGenericFailure(phoneNumber, fullResponse)
                MsgBox("Message failed with status: {status}")
        End Select
    End Sub

    ' ========== IMPLEMENT THESE REQUIRED FUNCTIONS ==========

    Private Sub LogBlacklistedAttempt(ByVal phoneNumber As String, ByVal response As String)
        Try
            Using conn As New OleDbConnection(GetConString())
                Dim cmd As New OleDbCommand(
                    "INSERT INTO BlacklistedAttempts (PhoneNumber, Response, AttemptDate) " &
                    "VALUES (?, ?, ?)", conn)

                cmd.Parameters.AddWithValue("?", phoneNumber)
                cmd.Parameters.AddWithValue("?", response)
                cmd.Parameters.AddWithValue("?", DateTime.Now)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            LogError("Failed to log blacklisted attempt: " & ex.Message)
        End Try
    End Sub

    Private Sub RefundWalletDeduction(ByVal phoneNumber As String, ByVal messageLength As Integer)
        Try
            Dim refundAmount = CalculateMessageCost(messageLength)

            Using conn As New OleDbConnection(GetConString())
                Dim cmd As New OleDbCommand(
                    "UPDATE Wallets SET Balance = Balance + ? " &
                    "WHERE UserID = (SELECT UserID FROM Users WHERE Phone = ?)", conn)

                cmd.Parameters.AddWithValue("?", refundAmount)
                cmd.Parameters.AddWithValue("?", phoneNumber)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            LogError("Failed to process refund: " & ex.Message)
        End Try
    End Sub

    Private Sub ShowUserOptInInstructions(ByVal phoneNumber As String)
        If IsKenyanNumber(phoneNumber) Then
            Dim carrier = GetCarrier(phoneNumber)
            Dim ussdCode = If(carrier = "Safaricom", "*456*9#", "*456*5#")

            MsgBox("Recipient must dial {ussdCode} to allow messages." & vbCrLf &
               "Phone: {phoneNumber}", MsgBoxStyle.Exclamation)
        End If
    End Sub

    ' ========== UTILITY FUNCTIONS ==========

    Private Function IsKenyanNumber(ByVal phoneNumber As String) As Boolean
        Return phoneNumber.StartsWith("+254") OrElse
               phoneNumber.StartsWith("254") OrElse
               phoneNumber.StartsWith("07") OrElse
               phoneNumber.StartsWith("01")
    End Function

    Private Function GetCarrier(ByVal phoneNumber As String) As String
        ' Simple carrier detection - extend as needed
        If phoneNumber.StartsWith("+2547") OrElse phoneNumber.StartsWith("2547") OrElse phoneNumber.StartsWith("07") Then
            Return "Safaricom"
        ElseIf phoneNumber.StartsWith("+2541") OrElse phoneNumber.StartsWith("2541") OrElse phoneNumber.StartsWith("01") Then
            Return "Airtel"
        Else
            Return "Unknown"
        End If
    End Function

    Private Function CalculateMessageCost(ByVal messageLength As Integer) As Decimal
        ' Implement your actual pricing logic
        Return Math.Ceiling(messageLength / 160) * 0.8 ' Example: 0.5 per SMS unit
    End Function


    ' ========== COMPLETE LOGGING FUNCTIONS ==========

    Private Sub LogGatewayRejection(ByVal phoneNumber As String, ByVal fullResponse As String)
        Try
            Using conn As New OleDbConnection(GetConString())
                Dim cmd As New OleDbCommand(
                    "INSERT INTO GatewayRejections (PhoneNumber, Response, RejectionDate) " &
                    "VALUES (?, ?, ?)", conn)

                cmd.Parameters.AddWithValue("?", phoneNumber)
                cmd.Parameters.AddWithValue("?", fullResponse)
                cmd.Parameters.AddWithValue("?", DateTime.Now)

                conn.Open()
                cmd.ExecuteNonQuery()

                ' Additional console log for debugging
                Debug.WriteLine("Gateway rejection logged for {phoneNumber} at {DateTime.Now}")
            End Using
        Catch ex As Exception
            LogError("Failed to log gateway rejection: " & ex.Message)
        End Try
    End Sub

    Private Sub LogGenericFailure(ByVal phoneNumber As String, ByVal fullResponse As String)
        Try
            Using conn As New OleDbConnection(GetConString())
                Dim cmd As New OleDbCommand(
                    "INSERT INTO SMSFailures (PhoneNumber, Response, FailureDate, FailureType) " &
                    "VALUES (?, ?, ?, ?)", conn)

                cmd.Parameters.AddWithValue("?", phoneNumber)
                cmd.Parameters.AddWithValue("?", fullResponse)
                cmd.Parameters.AddWithValue("?", DateTime.Now)
                cmd.Parameters.AddWithValue("?", "Generic")

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            LogError("Failed to log generic failure: " & ex.Message)
        End Try
    End Sub


    ' ========== ENHANCED ERROR HANDLING ==========

    Private Sub LogError(ByVal errorMessage As String)
        Try
            ' Log to file
            File.AppendAllText("SMS_Errors.log",
                "{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {errorMessage}{vbCrLf}")

            ' Optional: Log to database
            Using conn As New OleDbConnection(GetConString())
                Dim cmd As New OleDbCommand(
                    "INSERT INTO ErrorLogs (ErrorMessage, LogDate) VALUES (?, ?)", conn)
                cmd.Parameters.AddWithValue("?", errorMessage)
                cmd.Parameters.AddWithValue("?", DateTime.Now)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using

        Catch ex As Exception
            ' Last resort if even error logging fails
            Debug.WriteLine("CRITICAL: Failed to log error - {ex.Message}")
        End Try
    End Sub

    ' Africastalking SMS sender
    Function SendSMSOLD(ByVal phoneNumber As String, ByVal message As String) As Boolean
        Try
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' 3072 = TLS 1.2

            Dim username As String = "EMBACENTSDA" ' ALWAYS "sandbox" for testing
            Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07" ' From dashboard

            Dim url As String = "https://api.africastalking.com/version1/messaging"

            Dim postData As String = "username=" & username & "&to=" & phoneNumber & "&message=" & Uri.EscapeDataString(message)
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.Headers.Add("apiKey", apiKey)
            request.ContentType = "application/x-www-form-urlencoded"

            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)
            request.ContentLength = byteArray.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(byteArray, 0, byteArray.Length)
            End Using
            Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
            Dim reader As New StreamReader(response.GetResponseStream())
            Dim result As String = reader.ReadToEnd()

            Return result.ToLower().Contains("message sent")
        Catch ex As Exception
            MsgBox("Error sending SMS: " & ex.Message)
            Return False
        End Try
    End Function
    Public Function SendSMS2(ByVal phoneNumber As String, ByVal message As String) As Boolean

        Try
            ' Force TLS 1.2 for security
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' TLS 1.2

            Dim username As String = "EMBACENTSDA"
            Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
            Dim url As String = "https://api.africastalking.com/version1/messaging"

            ' Prepare POST data
            Dim postData As String = String.Format("username={0}&to={1}&message={2}",
                                                 username,
                                                 phoneNumber,
                                                 Uri.EscapeDataString(message))

            ' Create request
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.Headers.Add("apiKey", apiKey)
            request.ContentType = "application/x-www-form-urlencoded"

            ' Write data
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)
            request.ContentLength = byteArray.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(byteArray, 0, byteArray.Length)
            End Using

            ' Get response
            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim result As String = reader.ReadToEnd()

                    ' Check for XML response format
                    If result.Contains("<AfricasTalkingResponse>") Then
                        ' Check for success (look for "Sent to 1/1" in the message)
                        If result.Contains("<Message>Sent to 1/1") Then
                            Return True
                        ElseIf result.Contains("<status>UserInBlacklist</status>") Then
                            MsgBox("Failed: The recipient number is blacklisted and cannot receive messages")
                        Else
                            ' Try to extract the error message from XML
                            Dim msgStart As Integer = result.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = result.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                Dim errorMsg As String = result.Substring(msgStart, msgEnd - msgStart)
                                MsgBox("SMS sending failed: " & errorMsg)
                            Else
                                MsgBox("SMS sending failed. Response: " & result)
                            End If
                        End If
                        Return False
                    Else
                        ' Handle non-XML responses (though Africa's Talking should always return XML)
                        MsgBox("Unexpected response format: " & result)
                        Return False
                    End If
                End Using
            End Using

        Catch ex As WebException
            ' Handle web exceptions specifically
            If ex.Response IsNot Nothing Then
                Using stream As Stream = ex.Response.GetResponseStream()
                    Using reader As New StreamReader(stream)
                        Dim errorResponse As String = reader.ReadToEnd()
                        If errorResponse.Contains("<AfricasTalkingResponse>") Then
                            ' Try to extract the error message from XML
                            Dim msgStart As Integer = errorResponse.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = errorResponse.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                MsgBox("API Error: " & errorResponse.Substring(msgStart, msgEnd - msgStart))
                            Else
                                MsgBox("API Error: " & errorResponse)
                            End If
                        Else
                            MsgBox("API Error: " & errorResponse)
                        End If
                    End Using
                End Using
            Else
                MsgBox("Network Error: " & ex.Message)
            End If
            Return False

        Catch ex As Exception
            MsgBox("Error sending SMS: " & ex.Message)
            Return False
        End Try

    End Function

    Public Function SendSMS1(ByVal phoneNumber As String, ByVal message As String) As Boolean
        Try
            ' Force TLS 1.2 for security
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' TLS 1.2

            Dim username As String = "EMBACENTSDA"
            Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
            Dim url As String = "https://api.africastalking.com/version1/messaging"

            ' Prepare POST data
            Dim postData As String = String.Format("username={0}&to={1}&message={2}",
                                                 username,
                                                 phoneNumber,
                                                 Uri.EscapeDataString(message))

            ' Create request
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.Headers.Add("apiKey", apiKey)
            request.ContentType = "application/x-www-form-urlencoded"

            ' Write data
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)
            request.ContentLength = byteArray.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(byteArray, 0, byteArray.Length)
            End Using

            ' Get response
            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim result As String = reader.ReadToEnd()

                    ' Parse the JSON response to check status
                    If result.ToLower().Contains("status") AndAlso result.ToLower().Contains("success") Then
                        Return True
                    Else
                        ' Log detailed error if available
                        If result.ToLower().Contains("message") Then
                            Dim errorMessage As String = ExtractErrorMessage(result)
                            MsgBox("SMS sending failed: " & errorMessage)
                        Else
                            MsgBox("SMS sending failed. Response: " & result)
                        End If
                        Return False
                    End If
                End Using
            End Using

        Catch ex As WebException
            ' Handle web exceptions specifically
            If ex.Response IsNot Nothing Then
                Using stream As Stream = ex.Response.GetResponseStream()
                    Using reader As New StreamReader(stream)
                        Dim errorResponse As String = reader.ReadToEnd()
                        MsgBox("API Error: " & errorResponse)
                    End Using
                End Using
            Else
                MsgBox("Network Error: " & ex.Message)
            End If
            Return False

        Catch ex As Exception
            MsgBox("Error sending SMS: " & ex.Message)
            Return False
        End Try
    End Function

    Private Function ExtractErrorMessage(ByVal jsonResponse As String) As String
        ' Simple JSON parsing - consider using a proper JSON parser for more complex scenarios
        Try
            Dim startIndex As Integer = jsonResponse.IndexOf("""message"":") + 11
            Dim endIndex As Integer = jsonResponse.IndexOf("""", startIndex)
            Return jsonResponse.Substring(startIndex, endIndex - startIndex)
        Catch
            Return jsonResponse
        End Try
    End Function

    Private Sub SendSMSButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendSMSButton.Click
        ' Create Bitmap of DataGridView
        If FrmShown Then
            Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
            Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date

            Dim mySDated As Date = DateAdd(DateInterval.Day, -1, StartDate.Date)
            Dim myEDated As Date = DateAdd(DateInterval.Day, 1, EndDate.Date)

            Call SendAllSMSTwo(mySDated, myEDated)
        End If

    End Sub

    ' Function to get SMS balance

    Function GetSMSBalance() As String

        ' Force TLS 1.2 for security
        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' TLS 1.2

        Dim url As String = "https://api.africastalking.com/version1/misc/balance"
        Dim username As String = "EMBACENTSDA"
        Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"

        Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
        request.Headers.Add("apikey", apiKey)
        request.Method = "GET"

        Try
            Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
            Using reader As New StreamReader(response.GetResponseStream())
                Dim jsonResponse As String = reader.ReadToEnd()

                ' Use JavaScriptSerializer to parse JSON response
                Dim serializer As New JavaScriptSerializer()
                Dim json As Object = serializer.Deserialize(Of Object)(jsonResponse)

                ' Extract the SMS balance (adapt based on response structure)
                Dim balance As String = json("data")("SMS")("current_balance").ToString()
                Return balance
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching SMS balance: " & ex.Message)
            Return "Error"
        End Try
    End Function
    '#Region "Old Load Grid"

#Region "Expenses Management"

    'Private Sub LoadDataGridViewExpenses()
    '    Try
    '        ' Find or create DataGridView in Tab7
    '        Dim dgv As DataGridView = Nothing
    '        Dim foundControls = MyTabControl.TabPages(8).Controls.Find("DataGridView1", True)

    '        If foundControls.Length > 0 Then
    '            dgv = DirectCast(foundControls(0), DataGridView)
    '            dgv.DataSource = Nothing
    '            dgv.Columns.Clear()
    '        Else
    '            dgv = New DataGridView With {
    '                .Name = "DataGridView1",
    '                .Dock = DockStyle.Fill
    '            }
    '            MyTabControl.TabPages(8).Controls.Add(dgv)
    '        End If
    '        With dgv
    '            .AllowUserToAddRows = False
    '            .ReadOnly = True
    '            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    '            .RowHeadersVisible = False
    '            .DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9)

    '            ' Add columns with specific widths
    '            .Columns.Add("SNo", "S/No")
    '            .Columns.Add("Dated", "Date")
    '            .Columns.Add("DateDue", "DateDue")
    '            .Columns.Add("Account", "Account")
    '            .Columns.Add("Description", "Description")
    '            .Columns.Add("Amount", "Amount")

    '            ' Set column widths
    '            .Columns("SNo").Width = 50
    '            .Columns("Dated").Width = 100
    '            .Columns("DateDue").Width = 100
    '            .Columns("Account").Width = 150
    '            .Columns("Description").Width = 300
    '            .Columns("Amount").Width = 150
    '            .Columns("Amount").DefaultCellStyle.Format = "N2"
    '            .Columns("Amount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    '        End With

    '        ' Get all suppliers with transactions in date range
    '        Dim suppliers As List(Of SupplierInfo) = GetSuppliersWithTransactions()
    '        Dim grandTotal As Decimal = 0
    '        Dim rowNum As Integer = 1

    '        ' Process each supplier
    '        For Each supplier As SupplierInfo In suppliers
    '            ' Add supplier header row
    '            dgv.Rows.Add()
    '            Dim headerRow = dgv.Rows(dgv.Rows.Count - 1)
    '            headerRow.Cells(0).Value = supplier.SupplierName & " (DepartmentID: " & supplier.SupplierID & ")"
    '            headerRow.DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold)
    '            headerRow.DefaultCellStyle.BackColor = Color.LightGray

    '            ' Make header span all columns
    '            For i As Integer = 1 To dgv.Columns.Count - 1
    '                headerRow.Cells(i).Value = ""
    '            Next

    '            ' Get transactions for this supplier
    '            Dim transactions As List(Of TransactionInfo) = GetSupplierTransactions(supplier.SupplierID)
    '            Dim supplierTotal As Decimal = 0

    '            ' Add transaction rows
    '            For Each trans As TransactionInfo In transactions
    '                dgv.Rows.Add(rowNum,
    '                            trans.Dated.ToString("dd-MMM-yyyy"),
    '                            trans.DateDue.ToString("dd-MMM-yyyy"),
    '                            trans.Account,
    '                            trans.Description,
    '                            trans.Amount.ToString("N2"))
    '                supplierTotal += trans.Amount
    '                rowNum += 1
    '            Next

    '            ' Add supplier total row - corrected column index for the total
    '            dgv.Rows.Add("", "", "", "", "Total (" & supplier.SupplierName & ")", supplierTotal.ToString("N2"))
    '            dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold)
    '            grandTotal += supplierTotal
    '        Next

    '        ' Add grand total row - corrected column index for the total
    '        dgv.Rows.Add("", "", "", "", "GRAND TOTAL", grandTotal.ToString("N2"))
    '        dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold Or FontStyle.Underline)
    '        dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.BackColor = Color.LightBlue

    '        ' Select the tab
    '        MyTabControl.SelectedTab = MyTabControl.TabPages(8)
    '        mReport = Me.ReportTitleTextBox.Text

    '        Call ExportGroupedDataGridViewToPDF2()

    '    Catch ex As Exception
    '        MessageBox.Show("Error loading report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    'Private Function GetSuppliersWithTransactions() As List(Of SupplierInfo)
    '    Dim suppliers As New List(Of SupplierInfo)()
    '    Dim connString As String = GetConString()

    '    ' Get date range from controls
    '    Dim fromDate As Date = Me.StartDateDateTimePicker.Value.Date
    '    Dim toDate As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

    '    Dim query As String = "SELECT DISTINCT SupplierID, SupplierName FROM JournalPLQ " & _
    '                         "WHERE Dated BETWEEN @FromDate AND @ToDate " & _
    '                         "ORDER BY SupplierName"

    '    Using conn As New OleDbConnection(connString)
    '        Using cmd As New OleDbCommand(query, conn)
    '            cmd.Parameters.AddWithValue("@FromDate", fromDate)
    '            cmd.Parameters.AddWithValue("@ToDate", toDate)

    '            conn.Open()
    '            Using reader As OleDbDataReader = cmd.ExecuteReader()
    '                While reader.Read()
    '                    suppliers.Add(New SupplierInfo With {
    '                        .SupplierID = reader("SupplierID").ToString(),
    '                        .SupplierName = reader("SupplierName").ToString()
    '                    })
    '                End While
    '            End Using
    '        End Using
    '    End Using

    '    Return suppliers
    'End Function

    'Private Function GetSupplierTransactions(ByVal supplierID As String) As List(Of TransactionInfo)
    '    Dim transactions As New List(Of TransactionInfo)()
    '    Dim connString As String = GetConString()

    '    ' Get date range from controls
    '    Dim fromDate As Date = Me.StartDateDateTimePicker.Value.Date
    '    Dim toDate As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

    '    Dim query As String = "SELECT Dated, Account, Description, Amount, TrransTypeID, JournalNo, DateDue " & _
    '                         "FROM JournalPLQ " & _
    '                         "WHERE SupplierID = @SupplierID AND DateDue BETWEEN @FromDate AND @ToDate " & _
    '                         "ORDER BY Dated DESC"

    '    Using conn As New OleDbConnection(connString)
    '        Using cmd As New OleDbCommand(query, conn)
    '            cmd.Parameters.AddWithValue("@SupplierID", supplierID)
    '            cmd.Parameters.AddWithValue("@FromDate", fromDate)
    '            cmd.Parameters.AddWithValue("@ToDate", toDate)

    '            conn.Open()
    '            Using reader As OleDbDataReader = cmd.ExecuteReader()
    '                While reader.Read()
    '                    transactions.Add(New TransactionInfo With {
    '                        .Dated = CDate(reader("Dated")),
    '                        .DateDue = CDate(reader("DateDue")),
    '                        .Account = reader("Account").ToString(),
    '                        .Description = reader("Description").ToString(),
    '                        .Amount = CDec(reader("Amount")),
    '                        .JournalNo = reader("JournalNo").ToString()
    '                    })
    '                End While
    '            End Using
    '        End Using
    '    End Using

    '    Return transactions
    'End Function


    'FundTypes

    Public Class FundTypeInfo
        Public Property FundTypeID As Integer
        Public Property FundType As String
    End Class

    Private Sub LoadDataGridViewExpenses(ByVal isByDepartment As Boolean)
        Try
            ' Find or create DataGridView in Tab7
            Dim dgv As DataGridView = Nothing
            Dim foundControls = MyTabControl.TabPages(8).Controls.Find("DataGridView1", True)

            If foundControls.Length > 0 Then
                dgv = DirectCast(foundControls(0), DataGridView)
                dgv.DataSource = Nothing
                dgv.Columns.Clear()
            Else
                dgv = New DataGridView With {
                    .Name = "DataGridView1",
                    .Dock = DockStyle.Fill
                }
                MyTabControl.TabPages(8).Controls.Add(dgv)
            End If

            ' Configure DataGridView
            With dgv
                .AllowUserToAddRows = False
                .ReadOnly = True
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .RowHeadersVisible = False
                .DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9)

                ' Add columns with specific widths
                .Columns.Add("SNo", "S/No")
                .Columns.Add("Dated", "Date")
                .Columns.Add("DateDue", "DateDue")
                .Columns.Add("Account", "Account")
                .Columns.Add("Description", "Description")
                .Columns.Add("Amount", "Amount")

                ' Set column widths
                .Columns("SNo").Width = 50
                .Columns("Dated").Width = 100
                .Columns("DateDue").Width = 100
                .Columns("Account").Width = 150
                .Columns("Description").Width = 300
                .Columns("Amount").Width = 150
                .Columns("Amount").DefaultCellStyle.Format = "N2"
                .Columns("Amount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End With

            ' Determine grouping mode (you can make this configurable)
            Dim groupByFundType As Boolean = isByDepartment ' Set to False to group by Supplier instead

            Dim grandTotal As Decimal = 0
            Dim rowNum As Integer = 1

            If groupByFundType = False Then
                ' GROUP BY FUND TYPE LOGIC
                Dim fundTypes As List(Of FundTypeInfo) = GetFundTypesWithTransactions()

                ' Process each fund type
                For Each fundType As FundTypeInfo In fundTypes
                    ' Add fund type header row
                    dgv.Rows.Add()
                    Dim headerRow = dgv.Rows(dgv.Rows.Count - 1)
                    headerRow.Cells(0).Value = fundType.FundType & " (FundType: " & fundType.FundTypeID & ")"
                    headerRow.DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold)
                    headerRow.DefaultCellStyle.BackColor = Color.LightGray

                    ' Make header span all columns
                    For i As Integer = 1 To dgv.Columns.Count - 1
                        headerRow.Cells(i).Value = ""
                    Next

                    ' Get transactions for this fund type
                    Dim transactions As List(Of TransactionInfo) = GetFundTypeTransactions(fundType.FundTypeID)
                    Dim fundTypeTotal As Decimal = 0

                    ' Add transaction rows
                    For Each trans As TransactionInfo In transactions
                        dgv.Rows.Add(rowNum,
                                    trans.Dated.ToString("dd-MMM-yyyy"),
                                    trans.DateDue.ToString("dd-MMM-yyyy"),
                                    trans.Account,
                                    trans.Description,
                                    trans.Amount.ToString("N2"))
                        fundTypeTotal += trans.Amount
                        rowNum += 1
                    Next

                    ' Add fund type total row
                    dgv.Rows.Add("", "", "", "", "Total (" & fundType.FundType & ")", fundTypeTotal.ToString("N2"))
                    dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold)
                    grandTotal += fundTypeTotal
                Next
            Else
                ' GROUP BY SUPPLIER LOGIC (original code)
                Dim suppliers As List(Of SupplierInfo) = GetSuppliersWithTransactions()

                ' Process each supplier
                For Each supplier As SupplierInfo In suppliers
                    ' Add supplier header row
                    dgv.Rows.Add()
                    Dim headerRow = dgv.Rows(dgv.Rows.Count - 1)
                    headerRow.Cells(0).Value = supplier.SupplierName & " (Department: " & supplier.SupplierID & ")"
                    headerRow.DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold)
                    headerRow.DefaultCellStyle.BackColor = Color.LightGray

                    ' Make header span all columns
                    For i As Integer = 1 To dgv.Columns.Count - 1
                        headerRow.Cells(i).Value = ""
                    Next

                    ' Get transactions for this supplier
                    Dim transactions As List(Of TransactionInfo) = GetSupplierTransactions(supplier.SupplierID)
                    Dim supplierTotal As Decimal = 0

                    ' Add transaction rows
                    For Each trans As TransactionInfo In transactions
                        dgv.Rows.Add(rowNum,
                                    trans.Dated.ToString("dd-MMM-yyyy"),
                                    trans.DateDue.ToString("dd-MMM-yyyy"),
                                    trans.Account,
                                    trans.Description,
                                    trans.Amount.ToString("N2"))
                        supplierTotal += trans.Amount
                        rowNum += 1
                    Next

                    ' Add supplier total row
                    dgv.Rows.Add("", "", "", "", "Total (" & supplier.SupplierName & ")", supplierTotal.ToString("N2"))
                    dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold)
                    grandTotal += supplierTotal
                Next
            End If

            ' Add grand total row
            dgv.Rows.Add("", "", "", "", "GRAND TOTAL", grandTotal.ToString("N2"))
            dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.Font = New System.Drawing.Font(dgv.Font, FontStyle.Bold Or FontStyle.Underline)
            dgv.Rows(dgv.Rows.Count - 1).DefaultCellStyle.BackColor = Color.LightBlue

            ' Select the tab
            MyTabControl.SelectedTab = MyTabControl.TabPages(8)
            mReport = Me.ReportTitleTextBox.Text

            Call ExportGroupedDataGridViewToPDF2()

        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Supporting functions for FundType grouping
    Private Function GetFundTypesWithTransactions2() As List(Of FundTypeInfo)



        Dim fundTypes As New List(Of FundTypeInfo)()
        Dim connString As String = GetConString()

        ' Get date range from controls
        Dim fromDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim toDate As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        Dim query As String = "SELECT DISTINCT FundTypeID, FundType FROM JournalPLQ " & _
                             "WHERE Dated BETWEEN @FromDate AND @ToDate " & _
                             "ORDER BY FundType"

        Using conn As New OleDbConnection(connString)
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@FromDate", fromDate)
                cmd.Parameters.AddWithValue("@ToDate", toDate)

                conn.Open()
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        fundTypes.Add(New FundTypeInfo With {
                            .FundTypeID = reader("FundTypeID").ToString(),
                            .FundType = reader("FundType").ToString()
                        })
                    End While
                End Using
            End Using
        End Using

        Return fundTypes
    End Function

    Private Function GetFundTypesWithTransactions() As List(Of FundTypeInfo)
        Dim fundTypes As New List(Of FundTypeInfo)()
        Dim connString As String = GetConString()

        Try
            ' Get date range from controls
            Dim fromDate As Date = Me.StartDateDateTimePicker.Value.Date
            Dim toDate As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

            ' Build query and parameters dynamically
            Dim query As String = "SELECT DISTINCT FundTypeID, FundType FROM JournalPLQ " & _
                                 "WHERE Dated BETWEEN @FromDate AND @ToDate "

            ' Check if specific FundType is selected
            If Me.ItemIDcombobox.SelectedIndex > 0 Then
                Dim FundTypeID As Integer = GetCurrentDepartmentID()
                query &= "AND FundTypeID = @FundTypeID "
            End If

            query &= "ORDER BY FundType"

            Using conn As New OleDbConnection(connString)
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@FromDate", fromDate)
                    cmd.Parameters.AddWithValue("@ToDate", toDate)

                    ' Add FundTypeID parameter only when needed
                    If Me.ItemIDcombobox.SelectedIndex > 0 Then
                        cmd.Parameters.AddWithValue("@FundTypeID", GetCurrentDepartmentID())
                    End If

                    conn.Open()
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            fundTypes.Add(New FundTypeInfo With {
                                .FundTypeID = reader("FundTypeID").ToString(),
                                .FundType = reader("FundType").ToString()
                            })
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading fund types: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return fundTypes
    End Function

    Private Function GetFundTypeTransactions(ByVal fundTypeID As String) As List(Of TransactionInfo)
        Dim transactions As New List(Of TransactionInfo)()
        Dim connString As String = GetConString()

        ' Get date range from controls
        Dim fromDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim toDate As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        Dim query As String = "SELECT Dated, Account, Description, Amount, TransTypeID, JournalNo, DateDue " & _
                             "FROM JournalPLQ " & _
                             "WHERE FundTypeID = @FundTypeID AND DateDue BETWEEN @FromDate AND @ToDate " & _
                             "ORDER BY Dated DESC"

        Using conn As New OleDbConnection(connString)
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@FundTypeID", fundTypeID)
                cmd.Parameters.AddWithValue("@FromDate", fromDate)
                cmd.Parameters.AddWithValue("@ToDate", toDate)

                conn.Open()
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        transactions.Add(New TransactionInfo With {
                            .Dated = CDate(reader("Dated")),
                            .DateDue = CDate(reader("DateDue")),
                            .Account = reader("Account").ToString(),
                            .Description = reader("Description").ToString(),
                            .Amount = CDec(reader("Amount")),
                            .JournalNo = reader("JournalNo").ToString()
                        })
                    End While
                End Using
            End Using
        End Using

        Return transactions
    End Function

    ' Original functions for Supplier grouping (kept for reference)
    Private Function GetSuppliersWithTransactions() As List(Of SupplierInfo)
        Dim suppliers As New List(Of SupplierInfo)()
        Dim connString As String = GetConString()

        ' Get date range from controls
        Dim fromDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim toDate As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        Dim query As String = "SELECT DISTINCT SupplierID, SupplierName FROM JournalPLQ " & _
                             "WHERE Dated BETWEEN @FromDate AND @ToDate " & _
                             "ORDER BY SupplierName"

        Using conn As New OleDbConnection(connString)
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@FromDate", fromDate)
                cmd.Parameters.AddWithValue("@ToDate", toDate)

                conn.Open()
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        suppliers.Add(New SupplierInfo With {
                            .SupplierID = reader("SupplierID").ToString(),
                            .SupplierName = reader("SupplierName").ToString()
                        })
                    End While
                End Using
            End Using
        End Using

        Return suppliers
    End Function

    Private Function GetSupplierTransactions(ByVal supplierID As String) As List(Of TransactionInfo)
        Dim transactions As New List(Of TransactionInfo)()
        Dim connString As String = GetConString()

        ' Get date range from controls
        Dim fromDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim toDate As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        Dim query As String = "SELECT Dated, Account, Description, Amount, TransTypeID, JournalNo, DateDue " & _
                             "FROM JournalPLQ " & _
                             "WHERE SupplierID = @SupplierID AND DateDue BETWEEN @FromDate AND @ToDate " & _
                             "ORDER BY Dated DESC"

        Using conn As New OleDbConnection(connString)
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@SupplierID", supplierID)
                cmd.Parameters.AddWithValue("@FromDate", fromDate)
                cmd.Parameters.AddWithValue("@ToDate", toDate)

                conn.Open()
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        transactions.Add(New TransactionInfo With {
                            .Dated = CDate(reader("Dated")),
                            .DateDue = CDate(reader("DateDue")),
                            .Account = reader("Account").ToString(),
                            .Description = reader("Description").ToString(),
                            .Amount = CDec(reader("Amount")),
                            .JournalNo = reader("JournalNo").ToString()
                        })
                    End While
                End Using
            End Using
        End Using

        Return transactions
    End Function
#End Region

    Private Sub btnCheckBalance_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCheckBalance.Click
        ' Ensure the DataGridView is in Panel2 of SplitContainer1 inside Tab3
        'If MyTabControl.TabPages(8).Controls.Find("DataGridView1", True).Length = 0 Then
        '    Dim dgv As New DataGridView With {
        '        .Name = "DataGridView1",
        '        .Dock = DockStyle.Fill
        '    }
        '    MyTabControl.TabPages(8).Controls.Add(dgv)
        'End If
        'MyTabControl.SelectedTab = MyTabControl.TabPages(8)
        'mReport = Me.ReportTitleTextBox.Text
        Dim isDepart As Boolean = Me.SelectedExpenseTypeCheckBox.Checked

        Call LoadDataGridViewExpenses(isDepart) ' Load data when the form loads
    End Sub

    Function IsValidKenyanNumberNew(ByVal number As String) As Boolean
        Dim pattern As String = "^(07|01)\d{8}$"
        Return System.Text.RegularExpressions.Regex.IsMatch(number, pattern)
    End Function

    Sub LogSMSToDB(ByVal memberName As String, ByVal phone As String, ByVal message As String)
        Using con As New OleDbConnection(GetConString)
            con.Open()
            Dim cmd As New OleDbCommand("INSERT INTO SMS_Sent (MemberName, Phone, Message, DateSent) VALUES (?, ?, ?, ?)", con)
            cmd.Parameters.AddWithValue("?", memberName)
            cmd.Parameters.AddWithValue("?", phone)
            cmd.Parameters.AddWithValue("?", message)
            cmd.Parameters.AddWithValue("?", Now)
            cmd.ExecuteNonQuery()
        End Using
    End Sub


    Private Sub LoadReports()

        Me.ActivityContributionsQueryTableAdapter.Fill(Me.MyDataSet.ActivityContributionsQuery)

        'Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Dim ItemIDs As Integer = 0
        Dim MemberID As Integer = 0
        Dim ActivityIDs As Integer = 0
        Dim MinsID As Integer = 0

        Dim MembStr As String = ""
        Dim Itemstr As String = ""
        Dim ActStr As String = ""
        Dim MinStr As String = ""
        'Dim GenderStr As String = ""
        'Dim StdTypeStr As String = ""

        If Me.CustomerComboBox.SelectedIndex > 0 Then MemberID = GetCurrentCustomerID()
        If Me.ItemsIDComboBox.SelectedIndex > 0 Then ItemIDs = GetCurrentItemID()
        If Me.MinistryComboBox.SelectedIndex > 0 Then MinsID = GetCurrentMinistryID()
        If Me.ActivityComboBox.SelectedIndex > 0 Then ActivityIDs = GetCurrentActivityID()

        Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date
        Dim ReportTitle As String = "Financial Summary Report for " & Me.CustomerComboBox.Text & " . " & Me.ItemsIDComboBox.Text

        If Me.ExpenseAnalysisCheckBox.Checked Then

        End If
        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crItemizedContributionStatement
        'Set the Report Document Datasource using the form's Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("CustomerID", MemberID)
        cryRpt.SetParameterValue("ItemID", ItemIDs)
        cryRpt.SetParameterValue("MinistryID", MinsID)
        cryRpt.SetParameterValue("ActivityID", ActivityIDs)
        cryRpt.SetParameterValue("StartDate", StartDate)
        cryRpt.SetParameterValue("EndDate", EndDate)
        cryRpt.SetParameterValue("mTitle", ReportTitle)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document

        'Check whether there are Records
        If cryRpt.HasRecords = True Then
            crViewer.ReportSource = cryRpt
            Me.Show()
        Else
            MessageBox.Show("No Records available!")
            frmCrStatus = True
        End If

        ' Convert DataGridView to DataTable
        Dim dt As DataTable = GetDataTableFromGrid(Me.ContributionsDataGridView) ' Change Form1 to your actual form name

        ' Load Report
        Dim rpt As New crAllContributionStatement ' Your Crystal Report file
        rpt.SetDataSource(dt)
        ' Set the Parameter Value for Report Title
        'Dim paramFields As ParameterFieldDefinitions = rpt.DataDefinition.ParameterFields
        'Dim paramTitle As ParameterFieldDefinition = paramFields("mTitle")
        'Dim paramValues As New ParameterValues()
        'Dim paramValue As New ParameterDiscreteValue()
        'paramValue.Value = ReportTitle ' Set Your Dynamic Title Here
        'paramValues.Add(paramValue)
        'paramTitle.ApplyCurrentValues(paramValues)

        'rpt.SetParameterValue("StartDate", StartDate)
        'rpt.SetParameterValue("EndDate", EndDate)
        rpt.SetParameterValue("mTitle", ReportTitle)
        Me.CrystalReportViewer1.ParameterFieldInfo = rpt.ParameterFields

        ' Assign to CrystalReportViewer
        CrystalReportViewer1.ReportSource = rpt
        CrystalReportViewer1.Refresh()
        '    End If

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

    Dim isMyFirstR As String = "0000"
    Dim isMyLastR As String = "XXXX"

    Private Sub FillStudentsGrid()

        If Me.MemberContributionsDataGridView.RowCount > 0 Then Me.MemberContributionsDataGridView.Rows.Clear()

        Dim Count As Integer = 0

        Dim CustomerID As Integer = 0
        Dim MemberName As String = ""
        Dim ItemID As Integer = 0
        Dim ItemName As String = "MyName"
        ' Dim Terms As String = ""
        Dim ActivityID As Integer = 0
        Dim Activity As String = ""
        Dim MinistryID As Integer = 0
        Dim Ministry As String = ""

        'Dim GenderID As Integer = 0
        'Dim StudentTypeID As Integer = 0

        '  Dim GuardianID As Integer = 0
        Dim Email As String = ""
        Dim Tel As String = ""
        '  Dim GuardianPlaceOfWork As String = ""
        '   Dim GuardianPOBox As String = ""
        '  Dim GuardianPostalCode As String = ""
        'Dim GuardianTown As String = ""
        Dim GuardianTel As String = ""

        'Dim StudentContact As String = ""
        'Dim StudentPOBox As String = ""
        'Dim StudentPostalCode As String = ""
        'Dim StudentResidence As String = ""
        Dim RefNo As String = ""
        Dim Dated As Date = Date.Today
        'Dim DateOfBirth As Date = Date.Today
        'Dim StudentTown As String = ""


        Me.MemberContributionsDataGridView.Rows.Clear()
        Me.MemberContributionsDataGridView.AllowUserToAddRows = True

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim ItemIDs As Integer = 0
        Dim MemberID As Integer = 0
        Dim ActivityIDs As Integer = 0
        Dim MinsID As Integer = 0

        Dim MembStr As String = ""
        Dim Itemstr As String = ""
        Dim ActStr As String = ""
        Dim MinStr As String = ""
        'Dim GenderStr As String = ""
        'Dim StdTypeStr As String = ""

        If Me.CustomerComboBox.SelectedIndex > 0 Then MemberID = GetCurrentCustomerID()
        If Me.ItemsIDComboBox.SelectedIndex > 0 Then ItemIDs = GetCurrentItemID()
        If Me.MinistryComboBox.SelectedIndex > 0 Then MinsID = GetCurrentMinistryID()
        If Me.ActivityComboBox.SelectedIndex > 0 Then ActivityIDs = GetCurrentActivityID()

        'If Me.GenderIDComboBox.SelectedIndex > 0 Then GenderID = GetCurrentGenderID()
        'If Me.StudentTypeIDComboBox.SelectedIndex > 0 Then StudentTypeID = GetCurrentStudentTypeID()

        If MemberID = 0 Then
            MembStr = "NameID > 0"
        ElseIf MemberID > 0 Then
            MembStr = "NameID = " & MemberID
        End If

        If ItemIDs = 0 Then
            Itemstr = "ItemID > 0"
        ElseIf ItemIDs > 0 Then
            Itemstr = "ItemID = " & ItemIDs
        End If

        If ActivityIDs = 0 Then
            ActStr = "ActivityID > 0"
        ElseIf ActivityIDs > 0 Then
            ActStr = "ActivityID = " & ActivityIDs
        End If

        If MinsID = 0 Then
            MinStr = "MinistryID > 0"
        ElseIf MinsID > 0 Then
            MinStr = "MinistryID = " & MinsID
        End If

        Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date

        Dim mySDated As DateTime = StartDateDateTimePicker.Value.Date
        Dim myEDated As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)


        Dim DateStr As String = "Dated >= #" & mySDated & "# And Dated <= #" & myEDated & "#"



        Dim myFilter As String = ""
        Dim str As String = ""

        myFilter = MembStr & " And " & Itemstr & " And " & ActStr & " And " & MinStr & DateStr
        Dim SrchField As String = ""
        Dim SentFilt As String = ""

        Dim oMyFiltStr As String = ""
        Dim iMyStar As String = Itemstr

        If Me.SearchCriteriaGuardianComboBox.SelectedIndex > -1 Then
            Select Case Me.SearchCriteriaGuardianComboBox.SelectedIndex

                Case 0 'Surname
                    SrchField = "CustomerDetails"
                Case 1 'FirstName
                    SrchField = "RefNo"
                Case 2 'Mobile
                    SrchField = "Tel"
                Case 3 'EmpNo
                    SrchField = "FirstName"

            End Select
        Else

        End If


        myFilter = MembStr & " And " & Itemstr & " And " & ActStr & " And " & MinStr & " And " & DateStr & " And Active = True"

        myFilter = MembStr & " And " & Itemstr & " And " & ActStr & " And " & MinStr & " And " & DateStr

        If Me.NameTextBox.Text <> "" And SrchField <> "" Then
            SentFilt = SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'" & " And " & myFilter
            'str = "SELECT * FROM ActivityContributionsQuery WHERE " & SentFilt & " And isTransferred = False ORDER BY JournalID ASC, FirstName DESC"
            str = "SELECT * FROM ActivityContributionsQuery WHERE " & SentFilt & " And JournalID > 0 ORDER BY JournalNo ASC, FirstName DESC"

        Else

            SentFilt = myFilter
            str = "SELECT  * FROM ActivityContributionsQuery WHERE " & SentFilt & " And JournalID > 0 ORDER BY JournalNo ASC, FirstName DESC"

        End If

        oMyFiltStr = MembStr & " And " & ActStr & " And " & MinStr

        Dim newRw As Integer = 0
        Dim TInvoices As Double = 0
        Dim TPayments As Double = 0
        Dim TBal As Double = 0.0

        rows.CommandText = str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Dim Amount As Double = 0
        Dim JournalNo As String = ""
        Dim JournalIDs As Integer = 0
        Dim IDSet As New HashSet(Of String) ' HashSet to store unique IDs
        Dim IDs As String = "" ' String to store the final ID list
        Dim isTr As Boolean = False

        Dim isFirstR As String = ""

        Do While dr.Read()

            CustomerID = 0
            MemberName = ""

            ItemID = 0
            ItemName = "2024"

            ActivityID = 0
            Activity = ""
            MinistryID = 0
            Ministry = ""

            Email = ""
            Tel = ""
            RefNo = ""

            Dated = Date.Today
            Amount = 0
            JournalNo = ""
            JournalIDs = 0

            Count += 1
            isTr = False


            If Not dr("CustomerID") Is DBNull.Value Then CustomerID = dr("CustomerID")
            If Not dr("CustomerDetails") Is DBNull.Value Then MemberName = dr("CustomerDetails")
            If Not dr("ItemID") Is DBNull.Value Then ItemID = dr("ItemID")
            If Not dr("ItemName") Is DBNull.Value Then ItemName = dr("ItemName")
            If Not dr("ActivityID") Is DBNull.Value Then ActivityID = dr("ActivityID")
            If Not dr("Activity") Is DBNull.Value Then Activity = dr("Activity")
            If Not dr("MinistryID") Is DBNull.Value Then MinistryID = dr("MinistryID")
            If Not dr("Ministry") Is DBNull.Value Then Ministry = dr("Ministry")

            If Not dr("Email") Is DBNull.Value Then Email = dr("Email")
            If Not dr("Tel") Is DBNull.Value Then Tel = dr("Tel")
            If Not dr("RefNo") Is DBNull.Value Then RefNo = dr("RefNo")

            If Not dr("Dated") Is DBNull.Value Then Dated = dr("Dated")
            If Not dr("Amount") Is DBNull.Value Then Amount = dr("Amount")

            If Not dr("JournalID") Is DBNull.Value Then JournalIDs = dr("JournalID")
            If Not dr("isTransferred") Is DBNull.Value Then isTr = dr("isTransferred")

            GuardianPayments = Amount

            If Not dr("JournalNo") Is DBNull.Value Then JournalNo = dr("JournalNo")

            If JournalIDs = 1522 Then
                Continue Do
            End If
            Me.MemberContributionsDataGridView.Rows.Add()
            newRw = Me.MemberContributionsDataGridView.NewRowIndex - 1
            GuardianBal = 0

            'Fill the fields
            Me.MemberContributionsDataGridView(Me.dgvMemberID.DisplayIndex, newRw).Value = CustomerID
            Me.MemberContributionsDataGridView(Me.dgvMemberName.DisplayIndex, newRw).Value = MemberName

            Me.MemberContributionsDataGridView(Me.dgvItemName.DisplayIndex, newRw).Value = ItemName

            Me.MemberContributionsDataGridView(Me.dgvActivity.DisplayIndex, newRw).Value = Activity
            Me.MemberContributionsDataGridView(Me.dgvMinistry.DisplayIndex, newRw).Value = Ministry

            Me.MemberContributionsDataGridView(Me.dgvEmail.DisplayIndex, newRw).Value = Email
            Me.MemberContributionsDataGridView(Me.dgvMobileNo.DisplayIndex, newRw).Value = Tel
            Me.MemberContributionsDataGridView(Me.dgvMemberNo.DisplayIndex, newRw).Value = RefNo

            Me.MemberContributionsDataGridView(Me.dgvDated.DisplayIndex, newRw).Value = Dated
            Me.MemberContributionsDataGridView(Me.dgvAmountC.DisplayIndex, newRw).Value = Amount
            Me.MemberContributionsDataGridView(Me.dgvJournalNo.DisplayIndex, newRw).Value = JournalNo

            Me.MemberContributionsDataGridView(Me.dgvJournalID.DisplayIndex, newRw).Value = JournalIDs

            Me.MemberContributionsDataGridView(Me.dgvisTransferred.DisplayIndex, newRw).Value = isTr


            If isTr Then
                Me.MemberContributionsDataGridView.Rows(newRw).DefaultCellStyle.BackColor = Color.SandyBrown
            Else
                Me.MemberContributionsDataGridView.Rows(newRw).DefaultCellStyle.BackColor = Color.WhiteSmoke
            End If
            'Me.MemberContributionsDataGridView(Me.dgvPoBox.DisplayIndex, newRw).Value = GuardianInvoices
            'Me.MemberContributionsDataGridView(Me.dgvPostalCode.DisplayIndex, newRw).Value = GuardianPayments
            'GuardianBal = Me.MemberContributionsDataGridView(Me.dgvTown.DisplayIndex, newRw).Value

            Dim ID As String = Me.MemberContributionsDataGridView(Me.dgvJournalID.DisplayIndex, newRw).Value.ToString().Trim()
            If Not IDSet.Contains(ID) Then ' Check if the ID is already added
                IDSet.Add(ID) ' Add to HashSet
            End If

            GuardianBal = GuardianInvoices - GuardianPayments
            TInvoices += GuardianInvoices
            TPayments += GuardianPayments
            TBal += GuardianBal

            If Count = 1 Then
                isMyFirstR = JournalNo
            Else
                isMyLastR = JournalNo

            End If


            Me.MemberContributionsDataGridView(Me.dgvSeriaNo.DisplayIndex, newRw).Value = Count

        Loop


        ' Convert HashSet to a comma-separated string
        If IDSet.Count > 0 Then
            IDs = "(" & String.Join(", ", IDSet) & ")"
        Else
            IDs = "(0)"
        End If
        myJournalIDs = IDs 'Set

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()


        Me.MemberContributionsDataGridView.AllowUserToAddRows = False


        Dim RwCount As Integer = Me.MemberContributionsDataGridView.RowCount
        If RwCount > 0 Then
            Me.MemberContributionsDataGridView.Rows.Add()
            Me.MemberContributionsDataGridView.Rows(newRw + 1).DefaultCellStyle.BackColor = Color.Cyan
            Me.MemberContributionsDataGridView(Me.dgvMemberName.DisplayIndex, newRw + 1).Value = "TOTALS:"
            Me.MemberContributionsDataGridView(Me.dgvAmountC.DisplayIndex, newRw + 1).Value = TPayments
        End If

        Me.TotalsTextBox.Text = Count

        Me.ContributionsDataGridView.Rows.Clear()

        If isTr Then
            Me.PostToTransBtn.Enabled = False
        Else
            Me.PostToTransBtn.Enabled = True
        End If
        If Count > 0 Then
            Call FillContributionTotals(oMyFiltStr, Itemstr)

        End If
        'Now Fillthe other Grid

    End Sub

    Dim myJournalIDs As String = ""


    Private Sub FillContributionTotals(ByVal isMyStr As String, ByVal itmStr As String)

        Me.ContributionsDataGridView.Rows.Clear()

        Dim Count As Integer = 0

        Dim ItemID As Integer = 0
        Dim ItemName As String = "MyName"

        Me.ContributionsDataGridView.Rows.Clear()
        Me.ContributionsDataGridView.AllowUserToAddRows = True

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim myFilter As String = ""
        Dim str As String = ""

        ' myFilter = MembStr & " And " & Itemstr & " And " & ActStr & " And " & MinStr
        myFilter = isMyStr

        Dim SrchField As String = ""
        Dim SentFilt As String = ""


        If Me.SearchCriteriaGuardianComboBox.SelectedIndex > -1 Then
            Select Case Me.SearchCriteriaGuardianComboBox.SelectedIndex

                Case 0 'Surname
                    SrchField = "MemberName"
                Case 1 'FirstName
                    SrchField = "Surname"
                Case 2 'Mobile
                    SrchField = "RefNo"
                Case 3 'EmpNo
                    SrchField = "Tel"

            End Select
        Else

        End If


        myFilter = isMyStr


        If Me.NameTextBox.Text <> "" And SrchField <> "" Then
            SentFilt = SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'" & " And " & myFilter
            str = "SELECT * FROM Items WHERE " & itmStr & " ORDER BY ItemName ASC"

        Else

            SentFilt = myFilter
            str = "SELECT  * FROM Items WHERE " & itmStr & " ORDER BY ItemName ASC"

        End If



        Dim newRw As Integer = 0
        Dim TInvoices As Double = 0
        Dim TPayments As Double = 0
        Dim TBal As Double = 0.0

        rows.CommandText = str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Dim Amount As Double = 0
        TBal = 0
        Dim ItmStrs As String = ""

        Do While dr.Read()
            ItemID = 0
            ItemName = "2024"
            Amount = 0

            itmStr = ""


            If Not dr("ItemID") Is DBNull.Value Then ItemID = dr("ItemID")
            If Not dr("ItemName") Is DBNull.Value Then ItemName = dr("ItemName")


            ItmStrs = SentFilt & " And ItemID = " & ItemID

            Amount = GetOBBalances(ItmStrs, False)

            If Amount <= 0 Then

                Continue Do

            Else
                Count += 1

            End If

            Me.ContributionsDataGridView.Rows.Add()
            newRw = Me.ContributionsDataGridView.NewRowIndex - 1
            GuardianBal = 0

            'Fill the fields
            Me.ContributionsDataGridView(Me.dgvItemsID.DisplayIndex, newRw).Value = ItemID
            Me.ContributionsDataGridView(Me.dgvItem.DisplayIndex, newRw).Value = ItemName
            Me.ContributionsDataGridView(Me.dgvAmount.DisplayIndex, newRw).Value = Amount
            TBal += Amount
            Me.ContributionsDataGridView(Me.dgvSNo.DisplayIndex, newRw).Value = Count

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()


        Me.ContributionsDataGridView.AllowUserToAddRows = False


        Dim RwCount As Integer = Me.ContributionsDataGridView.RowCount
        If RwCount > 0 Then
            Me.ContributionsDataGridView.Rows.Add()
            Me.ContributionsDataGridView.Rows(newRw + 1).DefaultCellStyle.BackColor = Color.MediumSeaGreen
            Me.ContributionsDataGridView(Me.dgvItem.DisplayIndex, newRw + 1).Value = "TOTALS:"
            Me.ContributionsDataGridView(Me.dgvAmount.DisplayIndex, newRw + 1).Value = TBal
        End If


    End Sub

    Private Sub FillOthers()

        Me.TransfersDataGridView.Rows.Clear()

        Dim Count As Integer = 0

        Dim AccountID As Integer = 0
        Dim Account As String = "MyName"

        Me.TransfersDataGridView.Rows.Clear()
        Me.TransfersDataGridView.AllowUserToAddRows = True

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim myFilter As String = ""
        Dim str As String = ""


        Dim SrchField As String = ""
        Dim SentFilt As String = ""

        SentFilt = myFilter
        str = "SELECT  * FROM Accounts WHERE AccountTypeID  = 5 And SubAccount = True And AccountID IN (88, 89, 86) ORDER BY Account DESC"

        If Me.OtherTransfersCheckBox.Checked Then str = "SELECT  * FROM Accounts WHERE AccountTypeID  = 5 ORDER BY Account DESC"



        If Me.OtherTransfersCheckBox.Checked Then
            fc.FillDGVComboNews(Me.dgvToAccount, "Accounts", "AccountID", AccountID, "Account", "AccountTypeID = 5", False, False)
        Else
            fc.FillDGVComboNews(Me.dgvToAccount, "Accounts", "AccountID", AccountID, "Account", "isTransfer = True", False, False)

        End If
        Dim newRw As Integer = 0
        Dim TInvoices As Double = 0
        Dim TPayments As Double = 0
        Dim TBal As Double = 0.0

        rows.CommandText = str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Dim Amount As Double = 0
        TBal = 0
        Dim ItmStrs As String = ""

        Do While dr.Read()
            AccountID = 0
            Account = "2024"
            Amount = 0
            If Not dr("AccountID") Is DBNull.Value Then AccountID = dr("AccountID")
            If Not dr("Account") Is DBNull.Value Then Account = dr("Account")
            Amount = GetBankBalance(AccountID, Me.EndDateDateTimePicker.Value.Date, False, True)

            If Amount <= 0 Then

                Continue Do

            Else
                Count += 1

            End If

            Me.TransfersDataGridView.Rows.Add()
            newRw = Me.TransfersDataGridView.NewRowIndex - 1
            GuardianBal = 0

            'Fill the fields
            Me.TransfersDataGridView(Me.dgvFromAccountID.DisplayIndex, newRw).Value = AccountID
            Me.TransfersDataGridView(Me.dgvFromAccountName.DisplayIndex, newRw).Value = Account
            Me.TransfersDataGridView(Me.dgvFromBal.DisplayIndex, newRw).Value = Amount

            If AccountID = 89 Then 'Loose

                If Me.AllLooseCheckBox.Checked Then
                    Me.TransfersDataGridView(Me.dgvPerToMove.DisplayIndex, newRw).Value = 100
                    Me.TransfersDataGridView(Me.dgvAmtToTransfer.DisplayIndex, newRw).Value = 1 * Amount

                Else
                    Me.TransfersDataGridView(Me.dgvPerToMove.DisplayIndex, newRw).Value = 50
                    Me.TransfersDataGridView(Me.dgvAmtToTransfer.DisplayIndex, newRw).Value = 0.5 * Amount

                End If
            Else
                Me.TransfersDataGridView(Me.dgvPerToMove.DisplayIndex, newRw).Value = 50
                Me.TransfersDataGridView(Me.dgvAmtToTransfer.DisplayIndex, newRw).Value = 0.5 * Amount

            End If



            Me.TransfersDataGridView(Me.dgvFromBal.DisplayIndex, newRw).Value = Amount



            TBal += Amount
            Me.TransfersDataGridView(Me.dgvISNo.DisplayIndex, newRw).Value = Count

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()


        Me.TransfersDataGridView.AllowUserToAddRows = False


        Dim RwCount As Integer = Me.TransfersDataGridView.RowCount
        If RwCount > 0 Then
            Me.TransfersDataGridView.Rows.Add()
            Me.TransfersDataGridView.Rows(newRw + 1).DefaultCellStyle.BackColor = Color.MediumSeaGreen
            Me.TransfersDataGridView(Me.dgvItem.DisplayIndex, newRw + 1).Value = "TOTALS:"
            Me.TransfersDataGridView(Me.dgvFromBal.DisplayIndex, newRw + 1).Value = TBal
        End If


    End Sub


    Private Sub FillChurchContributions(ByVal isMyStr As String, ByVal itmStr As String)

        Me.ContributionsDataGridView.Rows.Clear()

        Dim Count As Integer = 0

        Dim ItemID As Integer = 0
        Dim ItemName As String = "MyName"

        Me.ContributionsDataGridView.Rows.Clear()
        Me.ContributionsDataGridView.AllowUserToAddRows = True

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim myFilter As String = ""
        Dim str As String = ""

        ' myFilter = MembStr & " And " & Itemstr & " And " & ActStr & " And " & MinStr
        myFilter = isMyStr

        Dim SrchField As String = ""
        Dim SentFilt As String = ""


        If Me.SearchCriteriaGuardianComboBox.SelectedIndex > -1 Then
            Select Case Me.SearchCriteriaGuardianComboBox.SelectedIndex

                Case 0 'Surname
                    SrchField = "MemberName"
                Case 1 'FirstName
                    SrchField = "Surname"
                Case 2 'Mobile
                    SrchField = "RefNo"
                Case 3 'EmpNo
                    SrchField = "Tel"

            End Select
        Else

        End If


        myFilter = isMyStr


        If Me.NameTextBox.Text <> "" And SrchField <> "" Then
            SentFilt = SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'" & " And " & myFilter
            str = "SELECT * FROM Items WHERE " & itmStr & " ORDER BY ItemName ASC"
        Else
            SentFilt = myFilter
            str = "SELECT  * FROM Items WHERE " & itmStr & " ORDER BY ItemName ASC"
        End If



        Dim newRw As Integer = 0
        Dim TInvoices As Double = 0
        Dim TPayments As Double = 0
        Dim TBal As Double = 0.0

        rows.CommandText = str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Dim Amount As Double = 0
        TBal = 0
        Dim ItmStrs As String = ""

        Do While dr.Read()
            ItemID = 0
            ItemName = "2024"
            Amount = 0

            itmStr = ""


            If Not dr("ItemID") Is DBNull.Value Then ItemID = dr("ItemID")
            If Not dr("ItemName") Is DBNull.Value Then ItemName = dr("ItemName")


            ItmStrs = SentFilt & " And ItemID = " & ItemID

            Amount = GetOBBalances(ItmStrs, False)

            If Amount <= 0 Then

                Continue Do

            Else
                Count += 1

            End If

            Me.ContributionsDataGridView.Rows.Add()
            newRw = Me.ContributionsDataGridView.NewRowIndex - 1
            GuardianBal = 0

            'Fill the fields
            Me.ContributionsDataGridView(Me.dgvItemsID.DisplayIndex, newRw).Value = ItemID
            Me.ContributionsDataGridView(Me.dgvItem.DisplayIndex, newRw).Value = ItemName
            Me.ContributionsDataGridView(Me.dgvAmount.DisplayIndex, newRw).Value = Amount
            TBal += Amount
            Me.ContributionsDataGridView(Me.dgvSNo.DisplayIndex, newRw).Value = Count

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()


        Me.ContributionsDataGridView.AllowUserToAddRows = False


        Dim RwCount As Integer = Me.ContributionsDataGridView.RowCount
        If RwCount > 0 Then
            Me.ContributionsDataGridView.Rows.Add()
            Me.ContributionsDataGridView.Rows(newRw + 1).DefaultCellStyle.BackColor = Color.MediumSeaGreen
            Me.ContributionsDataGridView(Me.dgvItem.DisplayIndex, newRw + 1).Value = "TOTALS:"
            Me.ContributionsDataGridView(Me.dgvAmount.DisplayIndex, newRw + 1).Value = TBal
        End If


    End Sub

    Private Sub FillFundRemmittances()

        If Me.FundRemmittanceDataGridView.RowCount > 0 Then Me.FundRemmittanceDataGridView.Rows.Clear()

        Dim Count As Integer = 0

        Dim AccountID As Integer = 0
        Dim AccountName As String = "MyName"

        Me.FundRemmittanceDataGridView.Rows.Clear()
        Me.FundRemmittanceDataGridView.AllowUserToAddRows = True

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand

        Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date
        Dim DateStr As String = " And Dated >= #" & StartDate & "# And Dated <= #" & EndDate & "#"


        rows.CommandText = mySQLString

        Dim myFilter As String = ""
        Dim str As String = ""

        Dim SrchField As String = ""
        Dim SentFilt As String = ""


        If Me.SearchCriteriaGuardianComboBox.SelectedIndex > -1 Then
            Select Case Me.SearchCriteriaGuardianComboBox.SelectedIndex

                Case 0 'Surname
                    SrchField = "AccountName"
                Case 1 'FirstName
                    SrchField = "AccountNo"
                Case 2 'Mobile
                    SrchField = "RefNo"
                Case 3 'EmpNo
                    SrchField = "Tel"

            End Select
        Else

        End If

        If Me.NameTextBox.Text <> "" And SrchField <> "" Then
            SentFilt = SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'" & " And " & myFilter
            str = "SELECT * FROM Accounts WHERE AccountTypeID  = 5 And SubAccount = True And isRemitted = True And " & SentFilt & " ORDER BY Account ASC"
        Else

            SentFilt = myFilter
            str = "SELECT  * FROM Accounts WHERE AccountTypeID  = 5 And SubAccount = True And isRemitted = True ORDER BY Account ASC"

        End If



        Dim newRw As Integer = 0
        Dim TInvoices As Double = 0
        Dim TPayments As Double = 0
        Dim TBal As Double = 0.0

        rows.CommandText = str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Dim Amount As Double = 0
        TBal = 0
        Dim ItmStrs As String = ""
        Dim mItemID As Integer = 1
        Dim AmtToRem As Double = 0
        Dim isToRemit As Boolean = False


        Do While dr.Read()
            AccountID = 0
            AccountName = "2025"
            Amount = 0

            SentFilt = ""
            If Not dr("AccountID") Is DBNull.Value Then AccountID = dr("AccountID")
            If Not dr("Account") Is DBNull.Value Then AccountName = dr("Account")
            If Not dr("ItemID") Is DBNull.Value Then mItemID = dr("ItemID")

            ItmStrs = "AccountID = " & AccountID

            'Check in the JournalTable if this account between those Dates have been remitted
            isToRemit = isRemitted(AccountID)

            Amount = GetBankBalance(AccountID, Me.EndDateDateTimePicker.Value.Date, False, True)

            If Amount <= 0 Or isToRemit = True Then
                Continue Do
            Else
                Count += 1

            End If

            Me.FundRemmittanceDataGridView.Rows.Add()
            newRw = Me.FundRemmittanceDataGridView.NewRowIndex - 1
            GuardianBal = 0

            'Fill the fields
            Me.FundRemmittanceDataGridView(Me.dgvAccountRemittFrom.DisplayIndex, newRw).Value = AccountName
            Me.FundRemmittanceDataGridView(Me.dgvRemittAccountID.DisplayIndex, newRw).Value = AccountID
            Me.FundRemmittanceDataGridView(Me.dgvChurchConferenceAPID.DisplayIndex, newRw).Value = 83
            Me.FundRemmittanceDataGridView(Me.dgvChurchConferencePayable.DisplayIndex, newRw).Value = "Church Conference Payable"

            Me.FundRemmittanceDataGridView(Me.dgvAccountBal.DisplayIndex, newRw).Value = Amount

            If mItemID = 1 Or mItemID = 3 Or mItemID = 20 Or mItemID = 2 Or mItemID = 4 Then
                Me.FundRemmittanceDataGridView(Me.dgvPRemit.DisplayIndex, newRw).Value = 100
                Me.FundRemmittanceDataGridView(Me.dgvAmountToRemmit.DisplayIndex, newRw).Value = 1 * Amount

            Else
                Me.FundRemmittanceDataGridView(Me.dgvPRemit.DisplayIndex, newRw).Value = 50
                Me.FundRemmittanceDataGridView(Me.dgvAmountToRemmit.DisplayIndex, newRw).Value = 0.5 * Amount

            End If
            AmtToRem = 0

            AmtToRem = Me.FundRemmittanceDataGridView(Me.dgvAmountToRemmit.DisplayIndex, newRw).Value

            TBal += Amount
            TPayments += AmtToRem
            Me.FundRemmittanceDataGridView(Me.dgvSerialNos.DisplayIndex, newRw).Value = Count
            Me.FundRemmittanceDataGridView(Me.dgvSels.DisplayIndex, newRw).Value = True

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()


        Me.FundRemmittanceDataGridView.AllowUserToAddRows = False


        Dim RwCount As Integer = Me.FundRemmittanceDataGridView.RowCount
        If RwCount > 0 Then
            Me.FundRemmittanceDataGridView.Rows.Add()
            Me.FundRemmittanceDataGridView.Rows(newRw + 1).DefaultCellStyle.BackColor = Color.MediumSeaGreen
            Me.FundRemmittanceDataGridView(Me.dgvAccountRemittFrom.DisplayIndex, newRw + 1).Value = "TOTALS:"
            Me.FundRemmittanceDataGridView(Me.dgvAccountBal.DisplayIndex, newRw + 1).Value = TBal
            Me.FundRemmittanceDataGridView(Me.dgvAmountToRemmit.DisplayIndex, newRw + 1).Value = TPayments

        End If

        Me.AmountTextBox.Text = TPayments
        FormatMe(Me.AmountTextBox)

    End Sub

    'Sub TestInternet()
    '    ' Check if there is an internet connection
    '    If IsInternetAvailable() Then
    '        ' Proceed with email sending if internet is available
    '        Dim result As String = SendEmailWithAttachment()
    '        Console.WriteLine(result)
    '    Else
    '        Console.WriteLine("No internet connection. Please check your network and try again.")
    '    End If
    'End Sub

    ' Function to check internet connectivity
    Private Function IsInternetAvailable() As Boolean
        Try
            ' Ping Google's public DNS server to check for connectivity
            Using ping As New Ping()
                Dim reply As PingReply = ping.Send("8.8.8.8")
                Return reply.Status = IPStatus.Success
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Function to send an email with a PDF attachment
    'Private Function SendEmailWithAttachment() As String
    '    Try
    '        ' Define the email sender and recipient
    '        Dim senderEmail As String = "quicktalksolutions@gmail.com"
    '        Dim senderPassword As String = "Jalambwe2022" ' Use app password if 2FA is enabled
    '        Dim recipientEmail As String = "william.mugenya@gmail.com"

    '        ' Create the mail message
    '        Dim mail As New MailMessage()
    '        mail.From = New MailAddress(senderEmail)
    '        mail.To.Add(recipientEmail)
    '        mail.Subject = "Here is your PDF attachment"
    '        mail.Body = "Please find the attached PDF."

    '        ' Attach the PDF file
    '        Dim pdfPath As String = "C:\Users\WillianM\OneDrive\Desktop\SentMails\TithesReport.pdf"
    '        Dim attachment As New Attachment(pdfPath)
    '        mail.Attachments.Add(attachment)

    '        ' Configure the SMTP client
    '        Dim smtpClient As New SmtpClient("smtp.gmail.com")
    '        smtpClient.Port = 587
    '        smtpClient.EnableSsl = True
    '        smtpClient.Credentials = New NetworkCredential(senderEmail, senderPassword)

    '        ' Send the email
    '        smtpClient.Send(mail)

    '        ' Return success message
    '        Return "Email sent successfully with attachment."
    '    Catch ex As SmtpException
    '        ' Return error message if email sending fails
    '        Return "Error sending email: {ex.Message}"
    '    Catch ex As Exception
    '        Return "Unexpected error: {ex.Message}"
    '    End Try
    'End Function

    Sub Main()
        Try
            ' Define the email sender and recipient
            Dim senderEmail As String = "QuickTalkSolutions@gmail.com"
            Dim senderPassword As String = "Jalambwe2022" ' Use app password if 2FA is enabled
            Dim recipientEmail As String = "william.mugenya@gmail.com"

            ' Create the mail message
            Dim mail As New MailMessage()
            mail.From = New MailAddress(senderEmail)
            mail.To.Add(recipientEmail)
            mail.Subject = "Here is your PDF attachment"
            mail.Body = "Please find the attached PDF."

            ' Attach the PDF file
            Dim pdfPath As String = "C:\Users\WillianM\OneDrive\Desktop\SentMails\TithesReport"
            Dim attachment As New Attachment(pdfPath)
            mail.Attachments.Add(attachment)

            ' Configure the SMTP client
            Dim smtpClient As New SmtpClient("smtp.gmail.com")
            smtpClient.Port = 587
            smtpClient.EnableSsl = True
            smtpClient.Credentials = New NetworkCredential(senderEmail, senderPassword)

            ' Send the email
            smtpClient.Send(mail)

            Console.WriteLine("Email sent successfully with attachment.")
        Catch ex As Exception
            Console.WriteLine("Error sending email: " & ex.Message)
        End Try
    End Sub
    Dim GuardianInvoices As Double = 0
    Dim GuardianPayments As Double = 0
    Dim GuardianBal As Double = 0


    Public Function isRemitted(ByVal AccountID As Integer) As Boolean


        Dim isRemit As Boolean = False


        Dim mySDated As Date = Me.StartDateDateTimePicker.Value.Date
        Dim myEDated As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        Dim DateStr As String = " And Dated >= #" & mySDated & "# And Dated <= #" & myEDated & "#"
        ' Dim DateStr As String = " And Dated <= #" & myEDated & "#"
        If con.State = ConnectionState.Closed Then con.Open()

        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        mySQLString = "SELECT * FROM Journal WHERE TransTypeID = 30 And AccountID = " & AccountID & DateStr & " ORDER BY JournalID DESC"

        rows.CommandText = mySQLString
        rows.Connection = con
        dr = rows.ExecuteReader()
        Dim JisID As Integer = 0

        Dim isCount As Integer = 0
        Dim ismeRemit As Boolean = False

        Do While dr.Read()
            If Not dr("isRemitted") Is DBNull.Value Then ismeRemit = dr("isRemitted")
            If Not dr("JournalID") Is DBNull.Value Then JisID = dr("JournalID")

            isCount += 1
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If con.State = ConnectionState.Open Then con.Close()

        If isCount > 0 Then isRemit = True Else isRemit = False

        Return isRemit

    End Function


    Public Function GetBankBalance(ByVal BankID As Integer, ByVal dated As Date, ByVal chkDate As Boolean, Optional ByVal isTrustFund As Boolean = False)

        Dim myBal As Double = 0.0
        Dim amt As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim DrCrID As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand

        Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date

        Dim mySDated As Date = Me.StartDateDateTimePicker.Value.Date
        Dim myEDated As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        ' Dim DateStr As String = " And Dated >= #" & mySDated & "# And Dated <= #" & myEDated & "#"
        Dim DateStr As String = " And Dated <= #" & myEDated & "#"

        If isTrustFund Then
            DateStr = " And Dated >= #" & mySDated & "# And Dated <= #" & myEDated & "#"
            mySQLString = "SELECT * FROM ActPosting WHERE TransTypeID IN(27, 29, 30) And AccountID = " & BankID & DateStr & " ORDER BY JournalID DESC"

        Else
            mySQLString = "SELECT * FROM ActPosting WHERE AccountID = " & BankID & DateStr & " ORDER BY JournalID DESC"

        End If

        Rows.CommandText = mySQLString
        Rows.Connection = con
        dr = Rows.ExecuteReader()

        Do While dr.Read()
            DrCrID = 0
            amt = 0.0

            If Not dr("Amount") Is DBNull.Value Then amt = dr("Amount")
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Dated") Is DBNull.Value Then myDated = dr("Dated")

            If isTrustFund Then

                If DrCrID = 2 Then myBal += amt Else myBal -= amt

            Else
                If chkDate = True And myDated.Date > dated.Date Then
                    If DrCrID = 1 Then myBal += amt Else myBal -= amt
                Else
                    If DrCrID = 1 Then myBal += amt Else myBal -= amt
                End If

            End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Return myBal

    End Function


    Private Function GetOBBalances(ByVal ItemIDstr As String, ByVal isInternalFTransfers As Boolean) As Double


        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date


        Dim mySDated As Date = Me.StartDateDateTimePicker.Value.Date
        Dim myEDated As Date = Me.EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' Make it 23:59:59

        Dim DateStr As String = " And Dated >= #" & mySDated & "# And Dated <= #" & myEDated & "#"

        mySQLString = "SELECT * FROM ActivityContributionsQuery WHERE TransTypeID IN (1, 11, 16, 5, 8) AND " & ItemIDstr & DateStr & " ORDER BY JournalID DESC, JournalNo ASC"


        If isInternalFTransfers Then

            mySQLString = "SELECT * FROM ActivityContributionsQuery WHERE TransTypeID IN (27) And isTransferred = True And AccountTypeID  = 5" & DateStr & " ORDER BY Account DESC, AccountID ASC"

        End If
        Rows.CommandText = mySQLString
        Rows.Connection = NewCon
        Dim I As Boolean = False
        dr = Rows.ExecuteReader()
        Dim MName As String = ""
        Dim OBBalance As Decimal = 0
        Dim CUstName As String = ""
        Dim CustomerID As Integer = 0
        Dim DrCrID As Integer = 1
        Dim TransTypeID As Integer = 1
        GuardianInvoices = 0
        GuardianPayments = 0

        Do While dr.Read()
            '  If Not dr("AmtDue") Is DBNull.Value Then OBBalance += dr("AmtDue")

            If isInternalFTransfers Then

                If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")

                If DrCrID = 2 Then 'Add
                    If Not dr("Amount") Is DBNull.Value Then GuardianPayments += dr("Amount")

                Else
                    If Not dr("Amount") Is DBNull.Value Then GuardianPayments -= dr("Amount")

                End If


            Else
                If Not dr("TransTypeID") Is DBNull.Value Then TransTypeID = dr("TransTypeID")

                If TransTypeID = 1 Or TransTypeID = 16 Then
                    If Not dr("Amount") Is DBNull.Value Then GuardianInvoices += dr("Amount")

                ElseIf TransTypeID = 5 Or TransTypeID = 8 Then
                    If Not dr("Amount") Is DBNull.Value Then GuardianPayments += dr("Amount")

                ElseIf TransTypeID = 11 Then
                    If Not dr("Amount") Is DBNull.Value Then GuardianInvoices -= dr("Amount")

                Else
                    Continue Do

                End If
                If Not dr("NameID") Is DBNull.Value Then CustomerID = dr("NameID")

            End If




        Loop
        OBBalance = GuardianPayments

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return OBBalance

    End Function

    Private Sub MinistryComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MinistryComboBox.SelectedIndexChanged
        If FrmShown And Not FrmClosing Then

            Dim MyID As Integer = 0
            If Me.MinistryComboBox.SelectedIndex > -1 Then MyID = GetCurrentMinistryID()
            Call LoadActivityList(MyID)

        End If

    End Sub

    Private Sub LoadListsBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadListsBtn.Click
        If FrmShown And Not FrmClosing Then

            Call FillStudentsGrid()

        End If

    End Sub

#Region "Printing"

#Region "Member Variables"

    'Const strConnectionString As String = "data source=localhost;Integrated Security=SSPI;Initial Catalog=Accounts;"

    Private strFormat As StringFormat    'Used to format the grid rows.
    Private arrColumnLefts As New ArrayList()    'Used to save left coordinates of columns
    Private arrColumnWidths As New ArrayList()    'Used to save column widths
    Private iCellHeight As Integer = 0    'Used to get/set the datagridview cell height
    Private iTotalWidth As Integer = 0
    '
    Private iRow As Integer = 0    'Used as counter
    Private bFirstPage As Boolean = False    'Used to check whether we are printing first page
    Private bNewPage As Boolean = False    ' Used to check whether we are printing a new page
    Private iHeaderHeight As Integer = 0    'Used for the header height

#End Region


    ''' <summary>
    ''' Handles the begin print event of print document
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub PrintDocument_BeginPrint(ByVal sender As Object, ByVal e As Drawing.Printing.PrintEventArgs) Handles PrintDocument.BeginPrint

        Try

            strFormat = New StringFormat()
            strFormat.Alignment = StringAlignment.Near
            strFormat.LineAlignment = StringAlignment.Center
            strFormat.Trimming = StringTrimming.EllipsisCharacter

            arrColumnLefts.Clear()
            arrColumnWidths.Clear()
            iCellHeight = 0
            iRow = 0
            bFirstPage = True
            bNewPage = True

            ' Calculating Total Widths
            iTotalWidth = 0
            For Each dgvGridCol As DataGridViewColumn In Me.MemberContributionsDataGridView.Columns
                If dgvGridCol.Visible Then
                    iTotalWidth += dgvGridCol.Width
                End If
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try

    End Sub

    ''' <summary>
    ''' Handles the print page event of print document
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' 

    'Private Sub printDocument_PrintPage(ByVal sender As Object, ByVal e As Drawing.Printing.PrintPageEventArgs) Handles PrintDocument.PrintPage

    '    Try
    '        'Set the left margin
    '        Dim iLeftMargin As Integer = e.MarginBounds.Left
    '        'Set the top margin
    '        Dim iTopMargin As Integer = e.MarginBounds.Top
    '        'Whether more pages have to print or not
    '        Dim bMorePagesToPrint As Boolean = False
    '        Dim iTmpWidth As Integer = 0

    '        'For the first page to print set the cell width and header height
    '        If bFirstPage Then
    '            For Each GridCol As DataGridViewColumn In Me.MemberContributionsDataGridView.Columns
    '                If GridCol.Visible = True Then

    '                    iTmpWidth = CInt(Math.Truncate(Math.Floor(CDbl(CDbl(GridCol.Width) / CDbl(iTotalWidth) * CDbl(iTotalWidth) * (CDbl(e.MarginBounds.Width) / CDbl(iTotalWidth))))))

    '                    iHeaderHeight = CInt(Math.Truncate(e.Graphics.MeasureString(GridCol.HeaderText, GridCol.InheritedStyle.Font, iTmpWidth).Height)) + 11

    '                    ' Save width and height of headers
    '                    arrColumnLefts.Add(iLeftMargin)
    '                    arrColumnWidths.Add(iTmpWidth)
    '                    iLeftMargin += iTmpWidth
    '                End If
    '            Next
    '        End If
    '        'Loop till all the grid rows not get printed
    '        While iRow <= Me.MemberContributionsDataGridView.Rows.Count - 1
    '            Dim GridRow As DataGridViewRow = Me.MemberContributionsDataGridView.Rows(iRow)
    '            'Set the cell height
    '            iCellHeight = GridRow.Height + 5
    '            Dim iCount As Integer = 0
    '            'Check whether the current page settings allows more rows to print
    '            If iTopMargin + iCellHeight >= e.MarginBounds.Height + e.MarginBounds.Top Then
    '                bNewPage = True
    '                bFirstPage = False
    '                bMorePagesToPrint = True
    '                Exit While
    '            Else
    '                If bNewPage Then

    '                    Dim dgv As DataGridView = Me.MemberContributionsDataGridView
    '                    'Draw Page Header
    '                    Dim coName As String = MainMDI.MyDataSet.CompanyInfo.FindByCompanyID(1).CompanyName
    '                    '  Dim myPeriod As String = "From: " & Me.StartDateDateTimePicker.Text & " To: " & Me.EndDateDateTimePicker.Text
    '                    '  Dim myText As String = "StockAdjustment AuditTrail"
    '                    Dim ReportTitle As String = "Tithe & Contributions Report for: " & Me.CustomerComboBox.Text & " ," & Me.ItemsIDComboBox.Text & " From " & Me.StartDateDateTimePicker.Text & " To " & Me.EndDateDateTimePicker.Text

    '                    e.Graphics.DrawString(coName & " : " & Me.Text, New Font(Me.MemberContributionsDataGridView.Font, FontStyle.Bold), Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top - e.Graphics.MeasureString(ReportTitle, New Font(dgv.Font.FontFamily, dgv.Font.Size, FontStyle.Bold), e.MarginBounds.Width).Height - 30)

    '                    'Draw Report Header
    '                    e.Graphics.DrawString(ReportTitle, New Font(Me.MemberContributionsDataGridView.Font, FontStyle.Bold), Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top - e.Graphics.MeasureString(ReportTitle, New Font(Me.MemberContributionsDataGridView.Font, FontStyle.Bold), e.MarginBounds.Width).Height - 13)

    '                    Dim strDate As [String] = DateTime.Now.ToLongDateString() & " " & DateTime.Now.ToShortTimeString()
    '                    'Draw Date
    '                    e.Graphics.DrawString(strDate, New Font(Me.MemberContributionsDataGridView.Font, FontStyle.Bold), Brushes.Black, e.MarginBounds.Left + (e.MarginBounds.Width - e.Graphics.MeasureString(strDate, New Font(Me.MemberContributionsDataGridView.Font, FontStyle.Bold), e.MarginBounds.Width).Width), e.MarginBounds.Top - e.Graphics.MeasureString(ReportTitle, New Font(New Font(Me.MemberContributionsDataGridView.Font, FontStyle.Bold), FontStyle.Bold), e.MarginBounds.Width).Height - 13)

    '                    'Draw Columns                 
    '                    iTopMargin = e.MarginBounds.Top
    '                    For Each GridCol As DataGridViewColumn In Me.MemberContributionsDataGridView.Columns
    '                        If GridCol.Visible Then

    '                            e.Graphics.FillRectangle(New SolidBrush(Color.LightGray), New Rectangle(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iHeaderHeight))

    '                            e.Graphics.DrawRectangle(Pens.LightGray, New Rectangle(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iHeaderHeight))

    '                            e.Graphics.DrawString(GridCol.HeaderText, GridCol.InheritedStyle.Font, New SolidBrush(GridCol.InheritedStyle.ForeColor), New RectangleF(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iHeaderHeight), strFormat)
    '                            iCount += 1
    '                        End If
    '                    Next
    '                    bNewPage = False
    '                    iTopMargin += iHeaderHeight
    '                End If
    '                iCount = 0
    '                'Draw Columns Contents                
    '                For Each Cel As DataGridViewCell In GridRow.Cells
    '                    If Cel.Visible Then

    '                        If Cel.Value IsNot Nothing Then
    '                            'e.Graphics.DrawString(Cel.Value.ToString(), Cel.InheritedStyle.Font, New SolidBrush(Cel.InheritedStyle.ForeColor), New RectangleF(CInt(arrColumnLefts(iCount)), CSng(iTopMargin), CInt(arrColumnWidths(iCount)), CSng(iCellHeight)), strFormat)
    '                            e.Graphics.DrawString(Cel.Value.ToString(), Cel.InheritedStyle.Font, New SolidBrush(Cel.InheritedStyle.ForeColor), New RectangleF(CInt(arrColumnLefts(iCount)), CSng(iTopMargin), CInt(arrColumnWidths(iCount)), CSng(iCellHeight)), strFormat)
    '                        End If
    '                        'Drawing Cells Borders 
    '                        e.Graphics.DrawRectangle(Pens.LightGray, New Rectangle(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iCellHeight))

    '                        iCount += 1
    '                    End If
    '                Next
    '            End If
    '            iRow += 1
    '            iTopMargin += iCellHeight
    '        End While

    '        'If more lines exist, print another page.
    '        If bMorePagesToPrint Then
    '            e.HasMorePages = True
    '        Else
    '            e.HasMorePages = False
    '        End If
    '    Catch exc As Exception
    '        MessageBox.Show(exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
    '    End Try

    'End Sub

    'Protected Overridable Function onMeasureColumnHeaderHeight(ByVal g As Graphics, ByVal font As Font) As Single

    '    Dim maxH As Single = 0

    '    ' Calculate header row height
    '    Dim lines As Integer = 0
    '    'For i As Integer = m_SelArea.StartCol To m_SelArea.EndCol
    '    '    Dim l As Double = g.MeasureString(Me.dataGridView1.Columns(i).HeaderText, font).Width / Me.dataGridView1.Columns(i).Width
    '    '    Dim ll As Integer = Convert.ToInt32(l) + 1
    '    '    If lines < ll Then
    '    '        lines = ll
    '    '    End If
    '    'Next

    '    maxH = g.MeasureString("A", font).Height * lines

    '    '
    '    '    for (int i = m_SelArea.StartCol; i <= m_SelArea.StartCol; i++)
    '    '    {
    '    '        string s = m_AttachedGrid.Columns[i].HeaderText;
    '    '        float w = m_AttachedGrid.Columns[i].Width;
    '    '        SizeF sizeF = g.MeasureString(s, font);
    '    '        if (sizeF.Height > maxH)
    '    '        {
    '    '            maxH = sizeF.Height;
    '    '        }
    '    '    }
    '    '     


    '    Return maxH

    'End Function

    Private Sub pdfToolStripButton_Click()

        'With Me.PrintForm

        '    .PrinterSettings.PrinterName = "Adobe PDF"

        '    Dim MyMargins As New System.Drawing.Margins

        '    With MyMargins
        '        .Left = 37
        '        .Right = 0
        '        .Top = 40
        '        .Bottom = 0
        '    End With

        '    .PrinterSettings.DefaultPageSettings.Margins = MyMargins
        '    .Print(Me, PowerPacks.Printing.PrintForm.PrintOption.Scrollable)

        'End With

        'Dim objControl As Control
        'For Each objControl In Me.Controls
        '    With objControl
        '        Select Case TypeName(objControl)
        '            Case "TextBox"
        '                PDFPrinter.PDFTextOut.Text, .Top + 15, .Left + 15
        '            Case "Label"
        '                PDFPrinter.PDFTextOut.Text, .Top, .Left
        '        End Select
        '    End With
        'Next objControl

    End Sub

#End Region

    Sub SendMain()
        Try
            ' Set up the SMTP client
            ServicePointManager.SecurityProtocol = CType(
                SecurityProtocolType.Tls, 
                                SecurityProtocolType)

            'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            'ssl.AuthenticateAsClient(url, null, SslProtocols.Tls12, false);

            ' ServicePointManager.SecurityProtocol = CType(SecurityProtocolType)(0xc0 | 0x300 | 0xc00))

            ' ServicePointManager.SecurityProtocol =CType (SecurityProtocolType),3072



            ' Set up the email message
            Dim mail As New MailMessage()
            Dim smtpClient As New SmtpClient("mail.ruralmosaic.or.ke") ' Replace with your SMTP server

            mail.From = New MailAddress("williamm@ruralmosaic.or.ke") ' Your email on your domain
            mail.To.Add("quicktalksolutions@gmail.com") ' Recipient's email address
            mail.Subject = "Welcome to Rural Mosaic!"
            mail.Body = "Hello! This is a welcome email from Rural Mosaic. We are excited to have you!"
            smtpClient.UseDefaultCredentials = False
            smtpClient.Port = 587 ' Common port for TLS
            smtpClient.Credentials = New NetworkCredential("williamm@ruralmosaic.or.ke", "Jalambwe2022") ' Replace with your actual email and password
            smtpClient.EnableSsl = True ' Enable SSL for secure connection
            mail.IsBodyHtml = True
            ' Optional: add CC or BCC recipients
            ' mail.CC.Add("cc@example.com")
            ' mail.Bcc.Add("bcc@example.com")

            ' Send the email
            smtpClient.Send(mail)
            Console.WriteLine("Email sent successfully!")

        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ReportBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportBtn.Click

        If Me.MemberContributionsDataGridView.RowCount <= 1 Then Exit Sub

        ' Call SendMain()

        '   Call SendEmailWithAttachment()
        Call LoadReports()


        Dim printDialog As New PrintDialog()
        printDialog.Document = PrintDocument
        printDialog.UseEXDialog = True

        Dim ReportTitle As String = "Tithe & Contributions Report for " & Me.CustomerComboBox.Text & " " & Me.ItemsIDComboBox.Text & " " & Me.StartDateDateTimePicker.Text & " To " & Me.EndDateDateTimePicker.Text
        'Get the document
        If DialogResult.OK = printDialog.ShowDialog() Then
            PrintDocument.DocumentName = ReportTitle
            PrintDocument.Print()
        End If

        Dim printDialog2 As New PrintDialog()
        printDialog2.Document = PrintDocumentT
        printDialog2.UseEXDialog = True

        'Get the document
        If DialogResult.OK = printDialog2.ShowDialog() Then
            PrintDocumentT.DocumentName = ReportTitle
            PrintDocumentT.Print()
        End If

        '  Call SendEmailWithAttachment()

    End Sub

    Public Shared Sub SendEmailWithAttachment()
        ' Define SMTP server details (you may need to get these from your hosting provider or domain registrar)
        'Dim smtpHost As String = "smtp.yourdomain.com" ' Example: smtp.gmail.com, smtp.mailtrap.io, etc.
        'Dim smtpPort As Integer = 587 ' Typically 587 for TLS or 465 for SSL, check your provider's documentation
        'Dim smtpUser As String = "your-email@yourdomain.com" ' Your full email address
        'Dim smtpPass As String = "your-email-password" ' Your email password

        '' Email details
        'Dim fromEmail As String = "your-email@yourdomain.com"
        'Dim toEmail As String = "recipient@example.com" ' The recipient's email address
        'Dim subject As String = "Test Email with Attachment from VB.NET"
        'Dim body As String = "This email includes an attachment. Please find the TitheContribution document attached."

        Dim smtpHost As String = "smtp.ruralmosaic.or.ke" ' Example: smtp.gmail.com, smtp.mailtrap.io, etc.
        Dim smtpPort As Integer = 465 ' Typically 587 for TLS or 465 for SSL, check your provider's documentation
        Dim smtpUser As String = "williamm@ruralmosaic.or.ke" ' Your full email address
        Dim smtpPass As String = "Jalambwe2022" ' Your email password

        ' Email details
        Dim fromEmail As String = "your-email@yourdomain.com"
        Dim toEmail As String = "williamm@ruralmosaic.or.ke" ' The recipient's email address
        Dim subject As String = "Test Email from VB.NET"
        Dim body As String = "This is a test email sent from VB.NET!"

        ' Define the file path for the attachment (on the Desktop)
        Dim attachmentPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "TitheContribution.pdf")

        ' Check if the file exists
        If Not File.Exists(attachmentPath) Then
            MessageBox.Show("Attachment file not found: " & attachmentPath, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Create an instance of the SmtpClient class
        Dim smtp As New SmtpClient(smtpHost)

        ' Set SMTP client properties
        smtp.Port = smtpPort
        smtp.Credentials = New NetworkCredential(smtpUser, smtpPass)
        smtp.EnableSsl = True ' Set to True if SSL is required, False for non-SSL
        smtp.Timeout = 10000 ' Timeout for the connection (in milliseconds)

        ' Create the MailMessage instance
        Dim mail As New MailMessage()
        mail.From = New MailAddress(fromEmail)
        mail.To.Add(toEmail)
        mail.Subject = subject
        mail.Body = body

        Try
            ' Attach the file (TitheContribution.pdf) from the Desktop
            Dim attachment As New Attachment(attachmentPath)
            mail.Attachments.Add(attachment)

            ' Send the email
            smtp.Send(mail)
            MessageBox.Show("Email sent successfully with attachment!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As SmtpException
            ' Catch SMTP specific exceptions
            MessageBox.Show("Error sending email: " & ex.Message, "SMTP Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As InvalidOperationException
            ' Catch invalid operation exceptions
            MessageBox.Show("Invalid operation: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            ' General catch for any other exceptions
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Shared Sub SendEmail()
        ' Define SMTP server details (you may need to get these from your hosting provider or domain registrar)
        Dim smtpHost As String = "smtp.ruralmosaic.or.ke" ' Example: smtp.gmail.com, smtp.mailtrap.io, etc.
        Dim smtpPort As Integer = 587 ' Typically 587 for TLS or 465 for SSL, check your provider's documentation
        Dim smtpUser As String = "williamm@ruralmosaic.or.ke" ' Your full email address
        Dim smtpPass As String = "Jalambwe2022" ' Your email password

        ' Email details
        Dim fromEmail As String = "your-email@yourdomain.com"
        Dim toEmail As String = "williamm@ruralmosaic.or.ke" ' The recipient's email address
        Dim subject As String = "Test Email from VB.NET"
        Dim body As String = "This is a test email sent from VB.NET!"

        ' Create an instance of the SmtpClient class
        Dim smtp As New SmtpClient(smtpHost)

        ' Set SMTP client properties
        smtp.Port = smtpPort
        smtp.Credentials = New NetworkCredential(smtpUser, smtpPass)
        smtp.EnableSsl = True ' Set to True if SSL is required, False for non-SSL
        smtp.Timeout = 10000 ' Timeout for the connection (in milliseconds)

        ' Create the MailMessage instance
        Dim mail As New MailMessage()
        mail.From = New MailAddress(fromEmail)
        mail.To.Add(toEmail)
        mail.Subject = subject
        mail.Body = body

        Try
            ' Send the email
            smtp.Send(mail)
            MessageBox.Show("Email sent successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As SmtpException
            ' Catch SMTP specific exceptions
            MessageBox.Show("Error sending email: " & ex.Message, "SMTP Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As InvalidOperationException
            ' Catch invalid operation exceptions
            MessageBox.Show("Invalid operation: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            ' General catch for any other exceptions
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintDocumentT_BeginPrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles PrintDocumentT.BeginPrint
        Try

            strFormat = New StringFormat()
            strFormat.Alignment = StringAlignment.Near
            strFormat.LineAlignment = StringAlignment.Center
            strFormat.Trimming = StringTrimming.EllipsisCharacter

            arrColumnLefts.Clear()
            arrColumnWidths.Clear()
            iCellHeight = 0
            iRow = 0
            bFirstPage = True
            bNewPage = True

            ' Calculating Total Widths
            iTotalWidth = 0
            For Each dgvGridCol As DataGridViewColumn In Me.MemberContributionsDataGridView.Columns
                If dgvGridCol.Visible Then
                    iTotalWidth += dgvGridCol.Width
                End If
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try

    End Sub

    'Private Sub PrintDocumentT_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocumentT.PrintPage
    '    Try
    '        'Set the left margin
    '        Dim iLeftMargin As Integer = e.MarginBounds.Left
    '        'Set the top margin
    '        Dim iTopMargin As Integer = e.MarginBounds.Top
    '        'Whether more pages have to print or not
    '        Dim bMorePagesToPrint As Boolean = False
    '        Dim iTmpWidth As Integer = 0

    '        'For the first page to print set the cell width and header height
    '        If bFirstPage Then
    '            For Each GridCol As DataGridViewColumn In Me.ContributionsDataGridView.Columns
    '                If GridCol.Visible = True Then

    '                    iTmpWidth = CInt(Math.Truncate(Math.Floor(CDbl(CDbl(GridCol.Width) / CDbl(iTotalWidth) * CDbl(iTotalWidth) * (CDbl(e.MarginBounds.Width) / CDbl(iTotalWidth))))))

    '                    iHeaderHeight = CInt(Math.Truncate(e.Graphics.MeasureString(GridCol.HeaderText, GridCol.InheritedStyle.Font, iTmpWidth).Height)) + 11

    '                    ' Save width and height of headers
    '                    arrColumnLefts.Add(iLeftMargin)
    '                    arrColumnWidths.Add(iTmpWidth)
    '                    iLeftMargin += iTmpWidth
    '                End If
    '            Next
    '        End If
    '        'Loop till all the grid rows not get printed
    '        While iRow <= Me.ContributionsDataGridView.Rows.Count - 1
    '            Dim GridRow As DataGridViewRow = Me.ContributionsDataGridView.Rows(iRow)
    '            'Set the cell height
    '            iCellHeight = GridRow.Height + 5
    '            Dim iCount As Integer = 0
    '            'Check whether the current page settings allows more rows to print
    '            If iTopMargin + iCellHeight >= e.MarginBounds.Height + e.MarginBounds.Top Then
    '                bNewPage = True
    '                bFirstPage = False
    '                bMorePagesToPrint = True
    '                Exit While
    '            Else
    '                If bNewPage Then

    '                    Dim dgv As DataGridView = Me.ContributionsDataGridView
    '                    'Draw Page Header
    '                    Dim coName As String = MainMDI.MyDataSet.CompanyInfo.FindByCompanyID(1).CompanyName
    '                    '  Dim myPeriod As String = "From: " & Me.StartDateDateTimePicker.Text & " To: " & Me.EndDateDateTimePicker.Text
    '                    '  Dim myText As String = "StockAdjustment AuditTrail"
    '                    Dim ReportTitle As String = "Tithe & Contributions Report for: " & Me.CustomerComboBox.Text & " " & Me.ItemsIDComboBox.Text & " " & Me.StartDateDateTimePicker.Text & " To " & Me.EndDateDateTimePicker.Text

    '                    e.Graphics.DrawString(coName & " : " & Me.Text, New Font(Me.ContributionsDataGridView.Font, FontStyle.Bold), Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top - e.Graphics.MeasureString(ReportTitle, New Font(dgv.Font.FontFamily, dgv.Font.Size, FontStyle.Bold), e.MarginBounds.Width).Height - 30)

    '                    'Draw Report Header
    '                    e.Graphics.DrawString(ReportTitle, New Font(Me.ContributionsDataGridView.Font, FontStyle.Bold), Brushes.Black, e.MarginBounds.Left, e.MarginBounds.Top - e.Graphics.MeasureString(ReportTitle, New Font(Me.ContributionsDataGridView.Font, FontStyle.Bold), e.MarginBounds.Width).Height - 13)

    '                    Dim strDate As [String] = DateTime.Now.ToLongDateString() & " " & DateTime.Now.ToShortTimeString()
    '                    'Draw Date
    '                    e.Graphics.DrawString(strDate, New Font(Me.ContributionsDataGridView.Font, FontStyle.Bold), Brushes.Black, e.MarginBounds.Left + (e.MarginBounds.Width - e.Graphics.MeasureString(strDate, New Font(Me.ContributionsDataGridView.Font, FontStyle.Bold), e.MarginBounds.Width).Width), e.MarginBounds.Top - e.Graphics.MeasureString(ReportTitle, New Font(New Font(Me.ContributionsDataGridView.Font, FontStyle.Bold), FontStyle.Bold), e.MarginBounds.Width).Height - 13)

    '                    'Draw Columns                 
    '                    iTopMargin = e.MarginBounds.Top
    '                    For Each GridCol As DataGridViewColumn In Me.ContributionsDataGridView.Columns
    '                        If GridCol.Visible Then

    '                            e.Graphics.FillRectangle(New SolidBrush(Color.LightGray), New Rectangle(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iHeaderHeight))

    '                            e.Graphics.DrawRectangle(Pens.LightGray, New Rectangle(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iHeaderHeight))

    '                            e.Graphics.DrawString(GridCol.HeaderText, GridCol.InheritedStyle.Font, New SolidBrush(GridCol.InheritedStyle.ForeColor), New RectangleF(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iHeaderHeight), strFormat)
    '                            iCount += 1
    '                        End If
    '                    Next
    '                    bNewPage = False
    '                    iTopMargin += iHeaderHeight
    '                End If
    '                iCount = 0
    '                'Draw Columns Contents                
    '                For Each Cel As DataGridViewCell In GridRow.Cells
    '                    If Cel.Visible Then

    '                        If Cel.Value IsNot Nothing Then
    '                            'e.Graphics.DrawString(Cel.Value.ToString(), Cel.InheritedStyle.Font, New SolidBrush(Cel.InheritedStyle.ForeColor), New RectangleF(CInt(arrColumnLefts(iCount)), CSng(iTopMargin), CInt(arrColumnWidths(iCount)), CSng(iCellHeight)), strFormat)
    '                            e.Graphics.DrawString(Cel.Value.ToString(), Cel.InheritedStyle.Font, New SolidBrush(Cel.InheritedStyle.ForeColor), New RectangleF(CInt(arrColumnLefts(iCount)), CSng(iTopMargin), CInt(arrColumnWidths(iCount)), CSng(iCellHeight)), strFormat)
    '                        End If
    '                        'Drawing Cells Borders 
    '                        e.Graphics.DrawRectangle(Pens.LightGray, New Rectangle(CInt(arrColumnLefts(iCount)), iTopMargin, CInt(arrColumnWidths(iCount)), iCellHeight))

    '                        iCount += 1
    '                    End If
    '                Next
    '            End If
    '            iRow += 1
    '            iTopMargin += iCellHeight
    '        End While

    '        'If more lines exist, print another page.
    '        If bMorePagesToPrint Then
    '            e.HasMorePages = True
    '        Else
    '            e.HasMorePages = False
    '        End If
    '    Catch exc As Exception
    '        MessageBox.Show(exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
    '    End Try


    'End Sub

    Private Sub PrintDocument1_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        ' Print DataGridView Image
        e.Graphics.DrawImage(bmp, 50, 50)
    End Sub

    Private Sub DataButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DataButton.Click

        ' Ensure the DataGridView is in Panel2 of SplitContainer1 inside Tab3
        If MyTabControl.TabPages(4).Controls.Find("DataGridView1", True).Length = 0 Then
            Dim dgv As New DataGridView With {
                .Name = "DataGridView1",
                .Dock = DockStyle.Fill
            }
            MyTabControl.TabPages(4).Controls.Add(dgv)
        End If
        MyTabControl.SelectedTab = MyTabControl.TabPages(4)
        mReport = Me.ReportTitleTextBox.Text
        Call LoadDataGridView() ' Load data when the form loads

    End Sub



    ' Define your Access Database connection string
    Dim connectionString As String = GetConString()
    Dim mReport As String = ""

    Private Function GetSelectedItemIDsA() As Dictionary(Of Integer, String)
        Dim itemList As New Dictionary(Of Integer, String)

        Dim panelControl As Panel = CType(Me.Controls.Find("ItemsPanel", True)(0), Panel)

        ' Loop through checkboxes
        For Each ctrl As Control In panelControl.Controls
            If TypeOf ctrl Is CheckBox Then
                Dim chk As CheckBox = CType(ctrl, CheckBox)
                If chk.Checked Then
                    ' Add ItemID (from Tag) and CheckBox text to the dictionary
                    itemList.Add(CInt(chk.Tag), chk.Text)
                End If
            End If
        Next

        Return itemList
    End Function

    Private Sub LoadDataGridView()
        Using con As New OleDbConnection(connectionString)
            con.Open()
            Dim MembStr As String = ""
            Dim Itemstr As String = ""
            Dim ActStr As String = ""
            Dim MinStr As String = ""

            Dim MemberID As Integer = 0
            Dim mItemID As Integer = 0
            Dim itemList As New Dictionary(Of Integer, String)
            'Add the date here
            'Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
            'Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date


            Dim mySDated As DateTime = StartDateDateTimePicker.Value.Date
            Dim myEDated As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

            Dim sql As String = ""

            If Me.FilterItemsCheckBox.Checked Then
                itemList = GetSelectedItemIDsA()
            Else
                If Me.ItemsIDComboBox.SelectedIndex > 0 Then mItemID = GetCurrentItemID()
                If mItemID = 0 Then
                    Itemstr = "ItemID > 0"
                ElseIf mItemID > 0 Then
                    Itemstr = "ItemID = " & mItemID
                End If

                sql = "SELECT DISTINCT ItemID, ItemName, ItemCode FROM ActivityContributionsQuery " &
                                "WHERE Dated > ? AND Dated < ?"
                If Not String.IsNullOrEmpty(Itemstr) Then
                    sql &= " AND " & Itemstr
                End If
                sql &= " ORDER BY ItemName"

                Using itemCmd As New OleDbCommand(sql, con)
                    itemCmd.Parameters.AddWithValue("@p1", mySDated)
                    itemCmd.Parameters.AddWithValue("@p2", myEDated)

                    Using itemReader = itemCmd.ExecuteReader()
                        While itemReader.Read()
                            itemList.Add(itemReader("ItemID"), itemReader("ItemCode").ToString())
                        End While
                    End Using
                End Using
            End If

            ' Step 2: Fetch Customers
            If Me.CustomerComboBox.SelectedIndex > 0 Then MemberID = GetCurrentCustomerID()

            If MemberID = 0 Then
                MembStr = "CustomerID > 0"
            ElseIf MemberID > 0 Then
                MembStr = "CustomerID = " & MemberID
            End If

            Dim customerList As New Dictionary(Of Integer, String)

            sql = "SELECT DISTINCT CustomerID, CustomerDetails FROM ActivityContributionsQuery " &
                               "WHERE Dated >= ? AND Dated <= ?"
            If Not String.IsNullOrEmpty(MembStr) Then
                sql &= " AND " & MembStr
            End If
            sql &= " ORDER BY CustomerDetails"

            Using itemCmd As New OleDbCommand(sql, con)
                itemCmd.Parameters.AddWithValue("@p1", mySDated)
                itemCmd.Parameters.AddWithValue("@p2", myEDated)

                Using itemReader = itemCmd.ExecuteReader()
                    While itemReader.Read()
                        customerList.Add(itemReader("CustomerID"), itemReader("CustomerDetails").ToString())
                    End While
                End Using
            End Using

            ' Step 3: Create DataTable for Binding
            Dim dt As New DataTable()
            dt.Columns.Add("S/No.", GetType(Integer))
            dt.Columns.Add("Member Name", GetType(String))
            dt.Columns.Add("ReceiptNo", GetType(String)) ' ADDED NEW COLUMN HERE

            ' Add dynamic columns for each ItemName
            Dim addedItemIDs As New HashSet(Of Integer)
            For Each item As KeyValuePair(Of Integer, String) In itemList
                If Not addedItemIDs.Contains(item.Key) Then
                    dt.Columns.Add(item.Value, GetType(Integer))
                    addedItemIDs.Add(item.Key)
                End If
            Next

            dt.Columns.Add("TOTAL", GetType(Integer))

         
            ' Step 4: Fetch Data & Populate DataTable
            Dim serialNumber As Integer = 1
            For Each customer As KeyValuePair(Of Integer, String) In customerList
                Dim row As DataRow = dt.NewRow()
                row("S/No.") = serialNumber
                row("Member Name") = customer.Value

                ' Get ReceiptNo for this customer (keeping the original logic)
                Dim receiptNo As String = ""
                Using receiptCmd As New OleDbCommand("SELECT TOP 1 JournalNo FROM ActivityContributionsQuery WHERE CustomerID = ? AND Dated BETWEEN ? AND ? ORDER BY Dated DESC", con)
                    receiptCmd.Parameters.AddWithValue("@CustomerID", customer.Key)
                    receiptCmd.Parameters.AddWithValue("@StartDate", mySDated)
                    receiptCmd.Parameters.AddWithValue("@EndDate", myEDated)
                    Dim result = receiptCmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        receiptNo = result.ToString()
                    End If
                End Using
                row("ReceiptNo") = receiptNo

                Dim rowTotal As Decimal = 0
                For Each item As KeyValuePair(Of Integer, String) In itemList
                    ' Modified to SUM all amounts for this ItemID and CustomerID
                    Using amountCmd As New OleDbCommand("SELECT SUM(Amount) FROM ActivityContributionsQuery WHERE Dated BETWEEN ? AND ? AND CustomerID = ? AND ItemID = ?", con)
                        amountCmd.Parameters.AddWithValue("@StartDate", mySDated)
                        amountCmd.Parameters.AddWithValue("@EndDate", myEDated)
                        amountCmd.Parameters.AddWithValue("@CustomerID", customer.Key)
                        amountCmd.Parameters.AddWithValue("@ItemID", item.Key)

                        Dim amountResult As Object = amountCmd.ExecuteScalar()
                        Dim amount As Decimal = If(amountResult IsNot Nothing AndAlso amountResult IsNot DBNull.Value, Convert.ToDecimal(amountResult), 0)
                        row(item.Value) = amount
                        rowTotal += amount
                    End Using
                Next

                row("TOTAL") = rowTotal
                dt.Rows.Add(row)
                serialNumber += 1
            Next

            ' Step 5: Add Column Totals Row
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Member Name") = "TOTAL"
            totalRow("S/No.") = DBNull.Value
            totalRow("ReceiptNo") = DBNull.Value ' ADDED FOR RECEIPTNO COLUMN
            Dim grandTotal As Integer = 0

            For Each item As KeyValuePair(Of Integer, String) In itemList
                Dim colTotal As Integer = 0
                For Each row As DataRow In dt.Rows
                    If Not IsDBNull(row(item.Value)) Then
                        colTotal += Convert.ToInt32(row(item.Value))
                    End If
                Next
                totalRow(item.Value) = colTotal
                grandTotal += colTotal
            Next

            totalRow("TOTAL") = grandTotal
            dt.Rows.Add(totalRow)

            ' Step 6: Bind DataTable to DataGridView
            Dim dgvControls() As Control = MyTabControl.TabPages(4).Controls.Find("DataGridView1", True)
            Dim dgv As DataGridView = Nothing
            If dgvControls.Length > 0 Then
                dgv = CType(dgvControls(0), DataGridView)
            End If

            If dgvControls.Length = 0 Then
                ' Check nested containers
                For Each ctrl As Control In MyTabControl.TabPages(4).Controls
                    If TypeOf ctrl Is Panel Or TypeOf ctrl Is GroupBox Then
                        dgvControls = ctrl.Controls.Find("DataGridView1", True)
                        If dgvControls.Length > 0 Then Exit For
                    End If
                Next
            End If
            If dgv IsNot Nothing Then
                dgv.DataSource = dt
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None

                ' Set column widths
                dgv.Columns("S/No.").Width = 35
                dgv.Columns("Member Name").Width = 150
                dgv.Columns("ReceiptNo").Width = 100 ' ADDED WIDTH FOR NEW COLUMN
                For Each item As KeyValuePair(Of Integer, String) In itemList
                    dgv.Columns(item.Value).Width = 150
                Next
                dgv.Columns("TOTAL").Width = 150

                ' Format numerical columns
                For Each column As DataGridViewColumn In dgv.Columns
                    If column.Name <> "S/No." And column.Name <> "Member Name" And column.Name <> "ReceiptNo" Then
                        column.DefaultCellStyle.Format = "N0"
                    End If
                Next

                ' Make TOTAL row bold
                Dim totalRowIndex As Integer = dgv.Rows.Count - 1
                If totalRowIndex >= 0 Then
                    dgv.Rows(totalRowIndex).DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                    dgv.Rows(totalRowIndex).Cells("TOTAL").Style.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                End If

                ' Other styling
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft
                dgv.Columns("Member Name").DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft
                dgv.Columns("S/No.").DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft
                dgv.Columns("ReceiptNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft ' ADDED ALIGNMENT

                dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
                dgv.ColumnHeadersHeight = 30
                dgv.EnableHeadersVisualStyles = False
                dgv.RowTemplate.Height = 25
                dgv.RowHeadersVisible = False
                dgv.ReadOnly = True
                dgv.AllowUserToAddRows = False
            End If

            ' Rest of your existing code...
            Call ExportDataTableToPDFData(dt)
            '  Call CreateBarGraph(dt)
        End Using
    End Sub
    Private Sub LoadDataGridViewOLd()
        Using con As New OleDbConnection(connectionString)
            con.Open()
            Dim MembStr As String = ""
            Dim Itemstr As String = ""
            Dim ActStr As String = ""
            Dim MinStr As String = ""

            Dim MemberID As Integer = 0
            Dim mItemID As Integer = 0
            Dim itemList As New Dictionary(Of Integer, String)
            'Add the date here
            Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
            Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date

            Dim mySDated As Date = DateAdd(DateInterval.Day, -1, StartDate.Date)
            Dim myEDated As Date = DateAdd(DateInterval.Day, 1, EndDate.Date)
            Dim sql As String = ""

            If Me.FilterItemsCheckBox.Checked Then
                itemList = GetSelectedItemIDsA()
                'If selectedIDs.Count = 0 Then mItemID = 0 ' No items selected

                Dim totalAmount As Decimal = 0

            Else

                If Me.ItemsIDComboBox.SelectedIndex > 0 Then mItemID = GetCurrentItemID()
                ' Exit Sub
                If mItemID = 0 Then
                    Itemstr = "ItemID > 0"
                ElseIf mItemID > 0 Then
                    Itemstr = "ItemID = " & mItemID
                End If

                '' Step 1: Fetch Items

                sql = "SELECT DISTINCT ItemID, ItemName, ItemCode FROM ActivityContributionsQuery " &
                                "WHERE Dated > ? AND Dated < ?"
                If Not String.IsNullOrEmpty(Itemstr) Then
                    sql &= " AND {Itemstr}"
                End If
                sql &= " ORDER BY ItemID"

                Using itemCmd As New OleDbCommand(sql, con)
                    itemCmd.Parameters.AddWithValue("@p1", mySDated)
                    itemCmd.Parameters.AddWithValue("@p2", myEDated)

                    Using itemReader = itemCmd.ExecuteReader()
                        While itemReader.Read()
                            itemList.Add(itemReader("ItemID"), itemReader("ItemName").ToString())
                        End While
                    End Using
                End Using
            End If



            ' Step 2: Fetch Customers

            If Me.CustomerComboBox.SelectedIndex > 0 Then MemberID = GetCurrentCustomerID()

            If MemberID = 0 Then
                MembStr = "CustomerID > 0"
                '   MembStr = "CustomerID IN (8, 15, 437, 598,497, 495, 363)"

            ElseIf MemberID > 0 Then
                MembStr = "CustomerID = " & MemberID
            End If

            'Just for now

            Dim customerList As New Dictionary(Of Integer, String)

            sql = "SELECT DISTINCT CustomerID, CustomerDetails FROM ActivityContributionsQuery " &
                               "WHERE Dated > ? AND Dated < ?"
            If Not String.IsNullOrEmpty(MembStr) Then
                sql &= " AND {MembStr}"
            End If
            sql &= " ORDER BY FirstName"

            Using itemCmd As New OleDbCommand(sql, con)
                itemCmd.Parameters.AddWithValue("@p1", mySDated)
                itemCmd.Parameters.AddWithValue("@p2", myEDated)

                Using itemReader = itemCmd.ExecuteReader()
                    While itemReader.Read()
                        itemList.Add(itemReader("CustomerID"), itemReader("CustomerDetails").ToString())
                    End While
                End Using
            End Using


            ' Step 3: Create DataTable for Binding
            Dim dt As New DataTable()
            dt.Columns.Add("S/No.", GetType(Integer)) ' First column for Serial Number
            dt.Columns.Add("Member Name", GetType(String)) ' Second column for Customer Name
            dt.Columns.Add("ReceiptNo", GetType(String)) ' Add this new column

            ' Add dynamic columns for each ItemName
            'For Each item As KeyValuePair(Of Integer, String) In itemList
            '    dt.Columns.Add(item.Value, GetType(Decimal)) ' Now item.Value works!
            'Next

            Dim addedItemIDs As New HashSet(Of Integer)

            For Each item As KeyValuePair(Of Integer, String) In itemList
                ' Check if ItemID was already added
                If Not addedItemIDs.Contains(item.Key) Then
                    dt.Columns.Add(item.Value, GetType(Decimal))
                    addedItemIDs.Add(item.Key) ' Mark as added
                End If
            Next

            dt.Columns.Add("TOTAL", GetType(Decimal)) ' Column for row totals

            'Dim startDate As Date = Me.StartDateDateTimePicker.Value.Date
            'Dim endDate As Date = Me.EndDateDateTimePicker.Value.Date

            ' Step 4: Fetch JournalBS Data & Populate DataTable
            Dim serialNumber As Integer = 1
            For Each customer As KeyValuePair(Of Integer, String) In customerList
                Dim row As DataRow = dt.NewRow()
                row("S/No.") = serialNumber
                row("Member Name") = customer.Value
                Dim rowTotal As Decimal = 0

                For Each item As KeyValuePair(Of Integer, String) In itemList
                    ' Get Amount from JournalBS
                    Using amountCmd As New OleDbCommand("SELECT Amount, JournalNo FROM ActivityContributionsQuery WHERE Dated BETWEEN ? AND ? AND CustomerID = ? AND ItemID = ?", con)
                        amountCmd.Parameters.AddWithValue("@StartDate", OleDbType.Date).Value = mySDated
                        amountCmd.Parameters.AddWithValue("@EndDate", OleDbType.Date).Value = myEDated
                        amountCmd.Parameters.AddWithValue("@CustomerID", customer.Key)
                        amountCmd.Parameters.AddWithValue("@ItemID", item.Key)

                        Dim amountResult As Object = amountCmd.ExecuteScalar()
                        Dim amount As Decimal = If(amountResult IsNot DBNull.Value, Convert.ToDecimal(amountResult), 0)
                        row(item.Value) = amount
                        rowTotal += amount
                    End Using
                Next

                row("TOTAL") = rowTotal ' Store row-wise total
                dt.Rows.Add(row)
                serialNumber += 1
            Next

            ' Step 5: Add Column Totals Row
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Member Name") = "TOTAL"
            totalRow("S/No.") = DBNull.Value ' No serial number for the total row
            totalRow("ReceiptNo") = DBNull.Value ' No serial number for the total row

            Dim grandTotal As Decimal = 0

            ' Calculate Column Totals
            'For Each item As KeyValuePair(Of Integer, String) In itemList
            '    Dim colTotal As Decimal = dt.AsEnumerable().Sum(Function(r) If(IsDBNull(r(item.Value)), 0, Convert.ToDecimal(r(item.Value))))
            '    totalRow(item.Value) = colTotal
            '    grandTotal += colTotal
            'Next

            ' Calculate Column Totals
            For Each item As KeyValuePair(Of Integer, String) In itemList
                Dim colTotal As Decimal = 0
                For Each row As DataRow In dt.Rows
                    If Not IsDBNull(row(item.Value)) Then
                        colTotal += Convert.ToDecimal(row(item.Value))
                    End If
                Next
                totalRow(item.Value) = colTotal
                grandTotal += colTotal
            Next

            totalRow("Total") = grandTotal ' Grand total of all amounts
            dt.Rows.Add(totalRow)

            ' Step 6: Bind DataTable to DataGridView in Tab3
            '  Dim dgv As DataGridView = CType(MyTabControl.TabPages(2).Controls.Find("DataGridView1", True).FirstOrDefault(), DataGridView)


            ' Find the DataGridView control in Tab3
            Dim dgvControls() As Control = MyTabControl.TabPages(3).Controls.Find("DataGridView1", True)

            ' Check if any controls were found before accessing
            Dim dgv As DataGridView = Nothing
            If dgvControls.Length > 0 Then
                dgv = CType(dgvControls(0), DataGridView)
            End If

            If dgv IsNot Nothing Then
                dgv.DataSource = dt
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None ' Disable auto resize

                ' ✅ Set column widths
                dgv.Columns("S/No.").Width = 40
                dgv.Columns("Member Name").Width = 150
                dgv.Columns("ReceiptNo").Width = 100 ' Or your preferred width
                For Each item As KeyValuePair(Of Integer, String) In itemList
                    dgv.Columns(item.Value).Width = 150
                Next
                dgv.Columns("TOTAL").Width = 150

                ' ✅ Format numerical columns to 2 decimal places
                For Each column As DataGridViewColumn In dgv.Columns
                    If column.Name <> "S/No." And column.Name <> "Member Name" And column.Name <> "ReceiptNo" Then
                        column.DefaultCellStyle.Format = "N0" ' 2 decimal places
                    End If
                Next

                ' ✅ Hide first row (index 0)
                If dgv.Rows.Count > 0 Then
                    '   dgv.Rows(0).Visible = False
                End If

                ' ✅ Make TOTAL row bold
                Dim totalRowIndex As Integer = dgv.Rows.Count - 1
                If totalRowIndex >= 0 Then
                    dgv.Rows(totalRowIndex).DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                End If


                ' ✅ Make TOTAL row bold (row and its cells)
                '   Dim totalRowIndex As Integer = dgv.Rows.Count - 1
                If totalRowIndex >= 0 Then
                    ' Make entire row bold
                    dgv.Rows(totalRowIndex).DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)

                    ' Make the "Total" column cells bold
                    dgv.Rows(totalRowIndex).Cells("TOTAL").Style.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                End If

                ' ✅ Make column totals bold
                For Each column As DataGridViewColumn In dgv.Columns
                    If column.Name <> "S/No." And column.Name <> "Member Name" Then
                        column.HeaderCell.Style.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                    End If
                Next

                ' ✅ Maintain previous styles
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgv.Columns("Member Name").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                dgv.Columns("S/No.").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

                dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
                dgv.ColumnHeadersHeight = 30
                dgv.EnableHeadersVisualStyles = False ' To apply custom colors

                '  dgv.DefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Regular)
                dgv.RowTemplate.Height = 25
                dgv.RowHeadersVisible = False

                dgv.ReadOnly = True ' Make DataGridView ReadOnly
                dgv.AllowUserToAddRows = False
            End If


            'New Code


            ' Check if DataGridView is found
            If dgv Is Nothing Then
                MessageBox.Show("DataGridView1 not found in Tab3!")
                Return
            End If

            ' Debugging: Check if DataTable has rows
            If dt.Rows.Count = 0 Then
                MessageBox.Show("No data found. Check database queries!")
                Return
            End If

            ' Make DataGridView visible
            dgv.Visible = True
            dgv.BringToFront()

            ' Set DataGridView size
            dgv.Size = New Size(800, 400)

            ' Bind DataTable
            ' dgv.Rows.Clear()
            dgv.DataSource = dt

            Call ExportDataTableToPDFData(dt)
            Call CreateBarGraph(dt)
        End Using
    End Sub

#Region "Printing the Grid"

    Public Sub ExportGroupedDataGridViewToPDF2()
        ' Prompt user to select save location
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save Report as PDF"
        saveFileDialog.FileName = "ChurchExpensesReport_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            Return
        End If

        ' Get the DataGridView from Tab8
        Dim dgv As DataGridView = Nothing
        Dim foundControls = MyTabControl.TabPages(8).Controls.Find("DataGridView1", True)
        If foundControls.Length = 0 Then
            MessageBox.Show("No data to export", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        dgv = DirectCast(foundControls(0), DataGridView)

        ' Create document in landscape mode
        Dim document As New Document(PageSize.A4.Rotate(), 20, 20, 40, 40)

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(saveFileDialog.FileName, FileMode.Create))

            ' Add custom header and footer
            writer.PageEvent = New ChurchReportPageEvent(Me.ReportTitleTextBox.Text, "Seventh-day Adventist Church Embakasi Central")

            document.Open()

            ' Font setup
            Dim baseFont As BaseFont = baseFont.CreateFont(baseFont.HELVETICA, baseFont.CP1252, baseFont.NOT_EMBEDDED)
            Dim fontNormal As New Font(baseFont, 10)
            Dim fontBold As New Font(baseFont, 10, Font.Bold)
            Dim fontHeader As New Font(baseFont, 12, Font.Bold)

            ' Add report title
            Dim title As New Paragraph("EXPENSES REPORT", fontHeader)
            title.Alignment = Element.ALIGN_CENTER
            document.Add(title)

            ' Add date range
            Dim dates As New Paragraph("From " & StartDateDateTimePicker.Text & " to " & EndDateDateTimePicker.Text, fontNormal)
            dates.Alignment = Element.ALIGN_CENTER
            document.Add(dates)

            document.Add(New Paragraph(" ")) ' Add space

            ' Create table with 6 columns (matching your updated DataGridView)
            Dim pdfTable As New PdfPTable(6)
            pdfTable.WidthPercentage = 100
            pdfTable.SpacingBefore = 10
            pdfTable.SpacingAfter = 10

            ' Set column widths (matches your updated DataGridView)
            ' SNo:50, Dated:100, DateDue:100, Account:150, Description:300, Amount:150
            Dim widths As Single() = {0.5F, 1.0F, 1.0F, 1.5F, 3.0F, 1.5F}
            pdfTable.SetWidths(widths)

            ' Add column headers
            For Each column As DataGridViewColumn In dgv.Columns
                Dim headerCell As New PdfPCell(New Phrase(column.HeaderText, fontBold))
                headerCell.BackgroundColor = New BaseColor(Color.LightGray)
                headerCell.HorizontalAlignment = Element.ALIGN_CENTER
                pdfTable.AddCell(headerCell)
            Next

            ' Process each row in DataGridView
            For Each dgvRow As DataGridViewRow In dgv.Rows
                ' Skip if row is empty or new row
                If dgvRow.IsNewRow Then Continue For

                ' Create cells for PDF table
                Dim cells As New List(Of PdfPCell)

                For i As Integer = 0 To dgvRow.Cells.Count - 1
                    Dim cellValue As String = If(dgvRow.Cells(i).Value.ToString(), "")
                    Dim cell As New PdfPCell(New Phrase(cellValue, fontNormal))

                    ' Apply formatting based on DataGridView
                    If dgvRow.DefaultCellStyle IsNot Nothing AndAlso
                       dgvRow.DefaultCellStyle.BackColor = Color.LightGray Then
                        ' Supplier header row
                        cell.BackgroundColor = New BaseColor(Color.LightGray)
                        cell.Phrase.Font = fontBold
                        If i = 0 Then
                            ' Merge cells for supplier header
                            cell.Colspan = 6 ' Now 6 columns to span
                        Else
                            ' Skip other cells (already merged)
                            Continue For
                        End If
                    ElseIf dgvRow.DefaultCellStyle IsNot Nothing AndAlso
                           dgvRow.DefaultCellStyle.BackColor = Color.LightBlue Then
                        ' Grand total row
                        cell.BackgroundColor = New BaseColor(Color.LightBlue)
                        cell.Phrase.Font = fontBold
                        If i = 4 AndAlso cellValue IsNot Nothing AndAlso cellValue.Contains("GRAND TOTAL") Then
                            cell.Phrase.Font = New Font(baseFont, 10, Font.Bold Or Font.Underline)
                        End If
                    ElseIf dgvRow.DefaultCellStyle IsNot Nothing AndAlso
                           dgvRow.DefaultCellStyle.Font IsNot Nothing AndAlso
                           dgvRow.DefaultCellStyle.Font.Bold AndAlso
                           cellValue IsNot Nothing AndAlso
                           cellValue.StartsWith("Total") Then
                        ' Supplier total row
                        cell.Phrase.Font = fontBold
                        If i = 5 Then ' Amount column is now index 5
                            cell.HorizontalAlignment = Element.ALIGN_RIGHT
                        End If
                    Else
                        ' Normal transaction row
                        If i = 5 Then ' Amount column is now index 5
                            cell.HorizontalAlignment = Element.ALIGN_RIGHT
                        End If
                    End If

                    cells.Add(cell)
                Next

                ' Add cells to table
                For Each cell As PdfPCell In cells
                    pdfTable.AddCell(cell)
                Next
            Next

            document.Add(pdfTable)

            MessageBox.Show("Report exported successfully to:" & vbCrLf & saveFileDialog.FileName, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error exporting PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            document.Close()
        End Try
    End Sub

    Public Sub ExportGroupedDataGridViewToPDF2OLd()
        ' Prompt user to select save location
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save Report as PDF"
        saveFileDialog.FileName = "ChurchExpensesReport_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            Return
        End If

        ' Get the DataGridView from Tab8
        Dim dgv As DataGridView = Nothing
        Dim foundControls = MyTabControl.TabPages(8).Controls.Find("DataGridView1", True)
        If foundControls.Length = 0 Then
            MessageBox.Show("No data to export", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        dgv = DirectCast(foundControls(0), DataGridView)

        ' Create document in landscape mode
        Dim document As New Document(PageSize.A4.Rotate(), 20, 20, 40, 40)

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(saveFileDialog.FileName, FileMode.Create))

            ' Add custom header and footer
            writer.PageEvent = New ChurchReportPageEvent(Me.ReportTitleTextBox.Text, "Seventh-day Adventist Church Embakasi Central")

            document.Open()

            ' Font setup
            Dim baseFont As BaseFont = baseFont.CreateFont(baseFont.HELVETICA, baseFont.CP1252, baseFont.NOT_EMBEDDED)
            Dim fontNormal As New Font(baseFont, 10)
            Dim fontBold As New Font(baseFont, 10, Font.Bold)
            Dim fontHeader As New Font(baseFont, 12, Font.Bold)

            ' Add report title
            Dim title As New Paragraph("EXPENSES REPORT", fontHeader)
            title.Alignment = Element.ALIGN_CENTER
            document.Add(title)

            ' Add date range
            Dim dates As New Paragraph("From " & StartDateDateTimePicker.Text & " to " & EndDateDateTimePicker.Text, fontNormal)
            dates.Alignment = Element.ALIGN_CENTER
            document.Add(dates)

            document.Add(New Paragraph(" ")) ' Add space

            ' Create table with 5 columns (matching your DataGridView)
            Dim pdfTable As New PdfPTable(5)
            pdfTable.WidthPercentage = 100
            pdfTable.SpacingBefore = 10
            pdfTable.SpacingAfter = 10

            ' Set column widths (matches your DataGridView)
            Dim widths As Single() = {0.5F, 1.0F, 1.5F, 3.0F, 1.5F} ' Ratio of 50:100:150:300:150
            pdfTable.SetWidths(widths)

            ' Add column headers
            For Each column As DataGridViewColumn In dgv.Columns
                Dim headerCell As New PdfPCell(New Phrase(column.HeaderText, fontBold))
                headerCell.BackgroundColor = New BaseColor(Color.LightGray)
                headerCell.HorizontalAlignment = Element.ALIGN_CENTER
                pdfTable.AddCell(headerCell)
            Next

            ' Process each row in DataGridView
            For Each dgvRow As DataGridViewRow In dgv.Rows
                ' Skip if row is empty or new row
                If dgvRow.IsNewRow Then Continue For

                ' Create cells for PDF table
                Dim cells As New List(Of PdfPCell)

                For i As Integer = 0 To dgvRow.Cells.Count - 1
                    Dim cellValue As String = If(dgvRow.Cells(i).Value.ToString(), "")
                    Dim cell As New PdfPCell(New Phrase(cellValue, fontNormal))

                    ' Apply formatting based on DataGridView
                    If dgvRow.DefaultCellStyle IsNot Nothing AndAlso
                       dgvRow.DefaultCellStyle.BackColor = Color.LightGray Then
                        ' Supplier header row
                        cell.BackgroundColor = New BaseColor(Color.LightGray)
                        cell.Phrase.Font = fontBold
                        If i = 0 Then
                            ' Merge cells for supplier header
                            cell.Colspan = 5
                        Else
                            ' Skip other cells (already merged)
                            Continue For
                        End If
                    ElseIf dgvRow.DefaultCellStyle IsNot Nothing AndAlso
                           dgvRow.DefaultCellStyle.BackColor = Color.LightBlue Then
                        ' Grand total row
                        cell.BackgroundColor = New BaseColor(Color.LightBlue)
                        cell.Phrase.Font = fontBold
                        If i = 3 AndAlso cellValue IsNot Nothing AndAlso cellValue.Contains("GRAND TOTAL") Then
                            cell.Phrase.Font = New Font(baseFont, 10, Font.Bold Or Font.Underline)
                        End If
                    ElseIf dgvRow.DefaultCellStyle IsNot Nothing AndAlso
                           dgvRow.DefaultCellStyle.Font IsNot Nothing AndAlso
                           dgvRow.DefaultCellStyle.Font.Bold AndAlso
                           cellValue IsNot Nothing AndAlso
                           cellValue.StartsWith("Total") Then
                        ' Supplier total row
                        cell.Phrase.Font = fontBold
                        If i = 4 Then ' Amount column
                            cell.HorizontalAlignment = Element.ALIGN_RIGHT
                        End If
                    Else
                        ' Normal transaction row
                        If i = 4 Then ' Amount column
                            cell.HorizontalAlignment = Element.ALIGN_RIGHT
                        End If
                    End If

                    cells.Add(cell)
                Next

                ' Add cells to table
                For Each cell As PdfPCell In cells
                    pdfTable.AddCell(cell)
                Next
            Next


            document.Add(pdfTable)

            MessageBox.Show("Report exported successfully to:" & vbCrLf & saveFileDialog.FileName, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error exporting PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            document.Close()
        End Try
    End Sub

    ' Custom class for header and footer
    Public Class ChurchReportPageEvent
        Inherits PdfPageEventHelper

        Private _reportTitle As String
        Private _organization As String

        Public Sub New(ByVal reportTitle As String, ByVal organization As String)
            _reportTitle = reportTitle
            _organization = organization
        End Sub

        Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
            ' Header
            Dim baseFont As BaseFont = baseFont.CreateFont(baseFont.HELVETICA, baseFont.CP1252, baseFont.NOT_EMBEDDED)
            '  Dim fontHeader As New Font(baseFont, 10, Font.BOLD)

            Dim fontHeader As New iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD)

            Dim headerTable As New PdfPTable(1)
            headerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin
            headerTable.DefaultCell.Border = Rectangle.NO_BORDER

            Dim headerCell As New PdfPCell(New Phrase(_organization & " - " & _reportTitle, fontHeader))
            headerCell.Border = Rectangle.NO_BORDER
            headerCell.HorizontalAlignment = Element.ALIGN_CENTER
            headerCell.PaddingBottom = 5
            headerTable.AddCell(headerCell)

            headerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.PageSize.Height - document.TopMargin + 20, writer.DirectContent)

            ' Footer
            Dim fontFooter As New Font(baseFont, 8)
            Dim footerTable As New PdfPTable(1)
            footerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin
            footerTable.DefaultCell.Border = Rectangle.NO_BORDER

            ' Add "Approved" with space for signature
            Dim footerCell As New PdfPCell(New Phrase("Approved By: ___________________________", fontFooter))
            footerCell.Border = Rectangle.TOP_BORDER
            footerCell.BorderWidthTop = 0.5F
            footerCell.BorderColorTop = BaseColor.GRAY
            footerCell.PaddingTop = 5
            footerCell.HorizontalAlignment = Element.ALIGN_RIGHT
            footerTable.AddCell(footerCell)

            ' Add page number
            Dim pageCell As New PdfPCell(New Phrase("Page " & writer.PageNumber, fontFooter))
            pageCell.Border = Rectangle.NO_BORDER
            pageCell.HorizontalAlignment = Element.ALIGN_CENTER
            footerTable.AddCell(pageCell)

            footerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin - 10, writer.DirectContent)
        End Sub
    End Class

#End Region
#Region "New Code Printing"

    Public Sub ExportDataTableToPDFDataWorking(ByVal dt As DataTable)
        ' Prompt the user to select a file path
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save PDF File"
        saveFileDialog.FileName = "GridExport.pdf" ' Default file name

        If saveFileDialog.ShowDialog() = DialogResult.OK Then
            Dim filePath As String = saveFileDialog.FileName

            ' Fetch company details from the database
            Dim companyName As String = ""
            Dim poBox As String = ""
            Dim postalCode As String = ""
            Dim town As String = ""
            Dim building As String = ""
            Dim emailAddress As String = ""
            Dim tel As String = ""

            Using con As New OleDbConnection(connectionString)
                con.Open()
                Using cmd As New OleDbCommand("SELECT CompanyName, POBox, PostalCode, Town, Building, EmailAddress, Tel1 FROM CompanyInfo WHERE CompanyID = 1", con)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            companyName = reader("CompanyName").ToString()
                            poBox = reader("POBox").ToString()
                            postalCode = reader("PostalCode").ToString()
                            town = reader("Town").ToString()
                            building = reader("Building").ToString()
                            emailAddress = reader("EmailAddress").ToString()
                            tel = reader("Tel1").ToString()
                        End If
                    End Using
                End Using
            End Using

            companyName = companyName & " - " & Me.ReportTitleTextBox.Text

            ' Create a document object in landscape mode
            Dim document As New Document(PageSize.A4.Rotate(), 50, 50, 50, 50)
            Try
                Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

                ' Add a custom header and footer
                writer.PageEvent = New HeaderFooterPageEvent(companyName, poBox, postalCode, town, building, emailAddress, tel)

                document.Open()

                ' Load Nunito Sans font (ensure the font file is in your project)
                Dim nunitoPath As String = Path.Combine(Application.StartupPath, "NunitoSans-Regular.ttf")
                Dim nunitoFont As BaseFont = BaseFont.CreateFont(nunitoPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
                Dim fontNormal As New iTextSharp.text.Font(nunitoFont, 8)
                Dim fontBold As New iTextSharp.text.Font(nunitoFont, 8, iTextSharp.text.Font.BOLD)

                ' Create a PDF table with the same number of columns as the DataTable
                Dim pdfTable As New PdfPTable(dt.Columns.Count)
                pdfTable.DefaultCell.Padding = 3
                pdfTable.WidthPercentage = 100
                pdfTable.SpacingBefore = 10
                pdfTable.SpacingAfter = 10

                ' Set column widths
                Dim columnWidths As Single() = New Single(dt.Columns.Count - 1) {}

                columnWidths(0) = 40 ' First column width
                columnWidths(1) = 150 ' Second column width
                columnWidths(2) = 100 ' Second column width

                For i As Integer = 3 To dt.Columns.Count - 1
                    columnWidths(i) = (document.PageSize.Width - 240) / (dt.Columns.Count - 3) ' Equal spacing for remaining columns
                Next
                pdfTable.SetWidths(columnWidths)

                ' Add headers
                For Each column As DataColumn In dt.Columns
                    Dim cell As New PdfPCell(New Phrase(column.ColumnName, fontBold))
                    cell.BackgroundColor = New BaseColor(60, 179, 113) ' Medium Sea Green color
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.Padding = 5
                    pdfTable.AddCell(cell)
                Next

                ' Add rows
                For Each row As DataRow In dt.Rows
                    For Each column As DataColumn In dt.Columns
                        Dim cell As New PdfPCell(New Phrase(row(column).ToString(), fontNormal))

                        ' Align first and second columns to the left
                        If dt.Columns.IndexOf(column) = 0 Or dt.Columns.IndexOf(column) = 1 Then
                            cell.HorizontalAlignment = Element.ALIGN_LEFT
                        Else
                            cell.HorizontalAlignment = Element.ALIGN_CENTER
                        End If

                        cell.VerticalAlignment = Element.ALIGN_MIDDLE
                        cell.Padding = 5

                        '' Color and bold the last row
                        'If dt.Rows.IndexOf(row) = dt.Rows.Count - 1 Then
                        '    cell.BackgroundColor = New BaseColor(0, 191, 255) ' Deep Sky Blue
                        '    cell.Phrase.Font = fontBold ' Bold font for the last row
                        'End If
                        ' Change it to:
                        If dt.Rows.IndexOf(row) = dt.Rows.Count - 1 Then
                            cell.BackgroundColor = New BaseColor(0, 191, 255) ' Deep Sky Blue
                            cell.Phrase.Font = fontBold ' Bold font for the last row
                            cell.NoWrap = True ' Add this line to prevent wrapping
                            If dt.Columns.IndexOf(column) = dt.Columns.Count - 1 Then ' If amount column
                                cell.Phrase = New Phrase(Decimal.Parse(row(column).ToString()).ToString("N0"), fontBold) ' Format with commas
                            End If
                        End If

                        ' Bold the last column
                        If dt.Columns.IndexOf(column) = dt.Columns.Count - 1 Then
                            cell.Phrase.Font = fontBold ' Bold font for the last column
                        End If

                        pdfTable.AddCell(cell)
                    Next
                Next

                ' Add the table to the document
                document.Add(pdfTable)
                MessageBox.Show("PDF exported successfully to: " & filePath)
            Catch ex As Exception
                MessageBox.Show("Error exporting PDF: " & ex.Message)
            Finally
                document.Close()
            End Try
        Else
            MessageBox.Show("Export canceled by the user.")
        End If
    End Sub

    'Public Sub ExportDataTableToPDFData21(ByVal dt As DataTable)
    '    ' Prompt the user to select a file path
    '    Dim saveFileDialog As New SaveFileDialog()
    '    saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
    '    saveFileDialog.Title = "Save PDF File"
    '    saveFileDialog.FileName = "GridExport.pdf" ' Default file name

    '    If saveFileDialog.ShowDialog() = DialogResult.OK Then
    '        Dim filePath As String = saveFileDialog.FileName

    '        ' Fetch company details from the database
    '        Dim companyName As String = ""
    '        Dim poBox As String = ""
    '        Dim postalCode As String = ""
    '        Dim town As String = ""
    '        Dim building As String = ""
    '        Dim emailAddress As String = ""
    '        Dim tel As String = ""

    '        Using con As New OleDbConnection(connectionString)
    '            con.Open()
    '            Using cmd As New OleDbCommand("SELECT CompanyName, POBox, PostalCode, Town, Building, EmailAddress, Tel1 FROM CompanyInfo WHERE CompanyID = 1", con)
    '                Using reader As OleDbDataReader = cmd.ExecuteReader()
    '                    If reader.Read() Then
    '                        companyName = reader("CompanyName").ToString()
    '                        poBox = reader("POBox").ToString()
    '                        postalCode = reader("PostalCode").ToString()
    '                        town = reader("Town").ToString()
    '                        building = reader("Building").ToString()
    '                        emailAddress = reader("EmailAddress").ToString()
    '                        tel = reader("Tel1").ToString()
    '                    End If
    '                End Using
    '            End Using
    '        End Using

    '        companyName = companyName & " - " & Me.ReportTitleTextBox.Text

    '        ' Create a document object in landscape mode
    '        Dim document As New Document(PageSize.A4.Rotate(), 50, 50, 50, 50)
    '        Try
    '            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

    '            ' Create a custom page event helper to handle headers and footers
    '            Dim pageEvent As New CustomPageEvent(companyName, poBox, postalCode, town, building, emailAddress, tel)
    '            writer.PageEvent = pageEvent

    '            document.Open()

    '            ' Load Nunito Sans font
    '            Dim nunitoPath As String = Path.Combine(Application.StartupPath, "NunitoSans-Regular.ttf")
    '            Dim nunitoFont As BaseFont = BaseFont.CreateFont(nunitoPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
    '            Dim fontNormal As New iTextSharp.text.Font(nunitoFont, 8)
    '            Dim fontBold As New iTextSharp.text.Font(nunitoFont, 8, iTextSharp.text.Font.BOLD)

    '            ' Create a PDF table with the same number of columns as the DataTable
    '            Dim pdfTable As New PdfPTable(dt.Columns.Count)
    '            pdfTable.DefaultCell.Padding = 3
    '            pdfTable.WidthPercentage = 100
    '            pdfTable.SpacingBefore = 10
    '            pdfTable.SpacingAfter = 10
    '            pdfTable.HeaderRows = 1 ' This makes the first row repeat on each page

    '            ' Set column widths
    '            Dim columnWidths As Single() = New Single(dt.Columns.Count - 1) {}

    '            columnWidths(0) = 40 ' First column width
    '            columnWidths(1) = 150 ' Second column width
    '            columnWidths(2) = 100 ' Third column width

    '            For i As Integer = 3 To dt.Columns.Count - 1
    '                columnWidths(i) = (document.PageSize.Width - 240) / (dt.Columns.Count - 3) ' Equal spacing for remaining columns
    '            Next
    '            pdfTable.SetWidths(columnWidths)

    '            ' Add headers
    '            For Each column As DataColumn In dt.Columns
    '                Dim cell As New PdfPCell(New Phrase(column.ColumnName, fontBold))
    '                cell.BackgroundColor = New BaseColor(60, 179, 113) ' Medium Sea Green color
    '                cell.HorizontalAlignment = Element.ALIGN_CENTER
    '                cell.VerticalAlignment = Element.ALIGN_MIDDLE
    '                cell.Padding = 5
    '                pdfTable.AddCell(cell)
    '            Next

    '            ' Store the table in the page event so we can add the approval section after it
    '            pageEvent.MainTable = pdfTable

    '            ' Add rows
    '            For Each row As DataRow In dt.Rows
    '                For Each column As DataColumn In dt.Columns
    '                    Dim cell As New PdfPCell(New Phrase(row(column).ToString(), fontNormal))

    '                    ' Align first and second columns to the left
    '                    If dt.Columns.IndexOf(column) = 0 Or dt.Columns.IndexOf(column) = 1 Then
    '                        cell.HorizontalAlignment = Element.ALIGN_LEFT
    '                    Else
    '                        cell.HorizontalAlignment = Element.ALIGN_CENTER
    '                    End If

    '                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
    '                    cell.Padding = 5

    '                    If dt.Rows.IndexOf(row) = dt.Rows.Count - 1 Then
    '                        cell.BackgroundColor = New BaseColor(0, 191, 255) ' Deep Sky Blue
    '                        cell.Phrase.Font = fontBold ' Bold font for the last row
    '                        cell.NoWrap = True ' Add this line to prevent wrapping
    '                        If dt.Columns.IndexOf(column) = dt.Columns.Count - 1 Then ' If amount column
    '                            cell.Phrase = New Phrase(Decimal.Parse(row(column).ToString()).ToString("N0"), fontBold) ' Format with commas
    '                        End If
    '                    End If

    '                    ' Bold the last column
    '                    If dt.Columns.IndexOf(column) = dt.Columns.Count - 1 Then
    '                        cell.Phrase.Font = fontBold ' Bold font for the last column
    '                    End If

    '                    pdfTable.AddCell(cell)
    '                Next
    '            Next

    '            ' Add the table to the document
    '            document.Add(pdfTable)

    '            ' Add approval section (will be handled by the page event on the last page)
    '            pageEvent.HasApprovalSection = True
    '            ' Add approval section directly to document (not in OnEndPage)
    '            Dim _footerFont As Font

    '            If pageEvent.HasApprovalSection Then
    '                ' Add some space
    '                document.Add(New Paragraph(" "))

    '                ' Create the approval section
    '                Dim approvalText As String = "Prepared By____________________________________________________________________Sign:_____________Date:________" &
    '                                            vbCrLf & vbCrLf &
    '                                            "Approved By____________________________________________________________________Sign:_____________Date:________"

    '                Dim approvalParagraph As New Paragraph(approvalText, _footerFont)
    '                document.Add(approvalParagraph)
    '            End If

    '            ' Add spacing between tables
    '            document.Add(New Paragraph(" ")) ' Empty paragraph for spacing

    '            ' Create the Trust Funds remittance table (3 columns)
    '            Dim trustFundsTable As New PdfPTable(3)
    '            trustFundsTable.WidthPercentage = 100
    '            trustFundsTable.SpacingBefore = 20.0F
    '            trustFundsTable.SpacingAfter = 20.0F

    '            ' Set column widths (adjust as needed)
    '            trustFundsTable.SetWidths(New Single() {50, 25, 25})

    '            ' Add headers
    '            trustFundsTable.AddCell(New Phrase("TRUST FUNDS REMITTED", fontBold))
    '            trustFundsTable.AddCell(New Phrase("SHS.", fontBold))
    '            trustFundsTable.AddCell(New Phrase("CTS.", fontBold))

    '            ' Calculate values from your DataTable
    '            Dim titheTotal As Decimal = 0
    '            Dim combOffTotal As Decimal = 0
    '            Dim campOffTotal As Decimal = 0
    '            Dim thanksTotal As Decimal = 0

    '            ' Assuming your DataTable has columns named "Tithe", "CombOff", "CampOff", "Thanks"
    '            For Each row As DataRow In dt.Rows
    '                titheTotal += If(IsDBNull(row("Tithe")), 0, Convert.ToDecimal(row("Tithe")))
    '                combOffTotal += If(IsDBNull(row("Comb Off")), 0, Convert.ToDecimal(row("Comb Off")))
    '                campOffTotal += If(IsDBNull(row("Camp Off")), 0, Convert.ToDecimal(row("Camp Off")))
    '                thanksTotal += If(IsDBNull(row("Thanks")), 0, Convert.ToDecimal(row("Thanks")))
    '            Next

    '            ' Calculate the values you specified
    '            Dim combOffValue As Decimal = combOffTotal / 2
    '            Dim totalRemitted As Decimal = titheTotal + combOffValue + campOffTotal + thanksTotal

    '            ' Add rows to the table
    '            AddTrustFundsRow(trustFundsTable, "Tithe", titheTotal.ToString("N0"), "", fontNormal)
    '            AddTrustFundsRow(trustFundsTable, "Combined Offering", combOffValue.ToString("N0"), "", fontNormal)
    '            AddTrustFundsRow(trustFundsTable, "Camp Meeting", campOffTotal.ToString("N0"), "", fontNormal)
    '            AddTrustFundsRow(trustFundsTable, "Thanks", thanksTotal.ToString("N0"), "", fontNormal)
    '            AddTrustFundsRow(trustFundsTable, "TOTAL REMITTED", totalRemitted.ToString("N0"), "", fontBold)

    '            ' Add the table to the document
    '            document.Add(trustFundsTable)

    '            ' Add approval section (will be handled by the page event on the last page)
    '            pageEvent.HasApprovalSection = True

    '            MessageBox.Show("PDF exported successfully to: " & filePath)
    '        Catch ex As Exception
    '            MessageBox.Show("Error exporting PDF: " & ex.Message)
    '        Finally
    '            document.Close()
    '        End Try
    '    Else
    '        MessageBox.Show("Export canceled by the user.")
    '    End If
    'End Sub

    Public Sub ExportDataTableToPDFData(ByVal dt As DataTable)
        ' Prompt the user to select a file path
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save PDF File"
        saveFileDialog.FileName = "SabbathDayCollectionsReport.pdf" ' Default file name

        If saveFileDialog.ShowDialog() = DialogResult.OK Then
            Dim filePath As String = saveFileDialog.FileName

            ' Fetch company details from the database
            Dim companyName As String = ""
            Dim poBox As String = ""
            Dim postalCode As String = ""
            Dim town As String = ""
            Dim building As String = ""
            Dim emailAddress As String = ""
            Dim tel As String = ""

            Using con As New OleDbConnection(connectionString)
                con.Open()
                Using cmd As New OleDbCommand("SELECT CompanyName, POBox, PostalCode, Town, Building, EmailAddress, Tel1 FROM CompanyInfo WHERE CompanyID = 1", con)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            companyName = reader("CompanyName").ToString()
                            poBox = reader("POBox").ToString()
                            postalCode = reader("PostalCode").ToString()
                            town = reader("Town").ToString()
                            building = reader("Building").ToString()
                            emailAddress = reader("EmailAddress").ToString()
                            tel = reader("Tel1").ToString()
                        End If
                    End Using
                End Using
            End Using

            companyName = companyName & " - " & Me.ReportTitleTextBox.Text

            ' Create a document object in landscape mode
            Dim document As New Document(PageSize.A4.Rotate(), 50, 50, 50, 50)
            Try
                Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

                ' Create a custom page event helper to handle page numbers
                writer.PageEvent = New CustomPageEvent()

                document.Open()

                ' Load Nunito Sans font
                Dim nunitoPath As String = Path.Combine(Application.StartupPath, "NunitoSans-Regular.ttf")
                Dim nunitoFont As BaseFont = BaseFont.CreateFont(nunitoPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
                Dim fontNormal As New iTextSharp.text.Font(nunitoFont, 8)
                Dim fontBold As New iTextSharp.text.Font(nunitoFont, 8, iTextSharp.text.Font.BOLD)
                Dim fontHeader As New iTextSharp.text.Font(nunitoFont, 10, iTextSharp.text.Font.BOLD)

                ' 1. ADD PROPER HEADER WITH COMPANY INFO
                Dim headerTable As New PdfPTable(1)
                headerTable.WidthPercentage = 100
                headerTable.SpacingAfter = 15

                ' Company Name
                Dim companyCell As New PdfPCell(New Phrase(companyName, fontHeader))
                companyCell.Border = Rectangle.NO_BORDER
                companyCell.HorizontalAlignment = Element.ALIGN_CENTER
                headerTable.AddCell(companyCell)

                ' Address Info
                Dim addressInfo As String = "P.O. Box 233-00521 Nairobi | Embakasi Central SDA | Tel: 0705 353 777"
                Dim addressCell As New PdfPCell(New Phrase(addressInfo, fontNormal))
                addressCell.Border = Rectangle.NO_BORDER
                addressCell.HorizontalAlignment = Element.ALIGN_CENTER
                headerTable.AddCell(addressCell)

                ' Report Title
                Dim reportCell As New PdfPCell(New Phrase(Me.ReportTitleTextBox.Text, fontBold))
                reportCell.Border = Rectangle.NO_BORDER
                reportCell.HorizontalAlignment = Element.ALIGN_CENTER
                headerTable.AddCell(reportCell)

                document.Add(headerTable)

                ' Create a PDF table with the same number of columns as the DataTable
                Dim pdfTable As New PdfPTable(dt.Columns.Count)
                pdfTable.DefaultCell.Padding = 3
                pdfTable.WidthPercentage = 100
                pdfTable.SpacingBefore = 10
                pdfTable.SpacingAfter = 10
                pdfTable.HeaderRows = 1 ' This makes the first row repeat on each page

                ' Set column widths
                Dim columnWidths As Single() = New Single(dt.Columns.Count - 1) {}

                columnWidths(0) = 40 ' First column width
                columnWidths(1) = 150 ' Second column width
                columnWidths(2) = 100 ' Third column width

                For i As Integer = 3 To dt.Columns.Count - 1
                    columnWidths(i) = (document.PageSize.Width - 240) / (dt.Columns.Count - 3) ' Equal spacing for remaining columns
                Next
                pdfTable.SetWidths(columnWidths)

                ' Add headers
                For Each column As DataColumn In dt.Columns
                    Dim cell As New PdfPCell(New Phrase(column.ColumnName, fontBold))
                    cell.BackgroundColor = New BaseColor(60, 179, 113) ' Medium Sea Green color
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.Padding = 5
                    pdfTable.AddCell(cell)
                Next

                ' Add rows
                For Each row As DataRow In dt.Rows
                    For Each column As DataColumn In dt.Columns
                        Dim cell As New PdfPCell(New Phrase(row(column).ToString(), fontNormal))

                        ' Align first and second columns to the left
                        If dt.Columns.IndexOf(column) = 0 Or dt.Columns.IndexOf(column) = 1 Then
                            cell.HorizontalAlignment = Element.ALIGN_LEFT
                        Else
                            cell.HorizontalAlignment = Element.ALIGN_CENTER
                        End If

                        cell.VerticalAlignment = Element.ALIGN_MIDDLE
                        cell.Padding = 5

                        If dt.Rows.IndexOf(row) = dt.Rows.Count - 1 Then
                            cell.BackgroundColor = New BaseColor(0, 255, 255) ' Deep Sky Blue
                            cell.Phrase.Font = fontBold ' Bold font for the last row
                            cell.NoWrap = True ' Add this line to prevent wrapping
                            If dt.Columns.IndexOf(column) = dt.Columns.Count - 1 Then ' If amount column
                                cell.Phrase = New Phrase(Decimal.Parse(row(column).ToString()).ToString("N0"), fontBold) ' Format with commas
                            End If
                        End If

                        ' Bold the last column
                        If dt.Columns.IndexOf(column) = dt.Columns.Count - 1 Then
                            cell.Phrase.Font = fontBold ' Bold font for the last column
                        End If

                        pdfTable.AddCell(cell)
                    Next
                Next

                ' Add the main table to the document
                document.Add(pdfTable)

                ' Add spacing between tables
                document.Add(New Paragraph(" "))

                ' 2. CREATE TRUST FUNDS TABLE WITH CORRECT CALCULATIONS AND CTS COLUMN
                Dim trustFundsTable As New PdfPTable(3)
                trustFundsTable.WidthPercentage = 100
                trustFundsTable.SpacingBefore = 20.0F
                trustFundsTable.SpacingAfter = 20.0F
                trustFundsTable.SetWidths(New Single() {50, 25, 25})

                ' Add headers
                trustFundsTable.AddCell(New Phrase("TRUST FUNDS REMITTED", fontBold))
                trustFundsTable.AddCell(New Phrase("SHS.", fontBold))
                trustFundsTable.AddCell(New Phrase("CTS.", fontBold))

                ' Calculate values with correct formulas
                Dim titheTotal As Decimal = 0
                Dim combOffTotal As Decimal = 0
                Dim campOffTotal As Decimal = 0
                Dim thanksTotal As Decimal = 0
                Dim looseTotal As Decimal = 0

                For Each row As DataRow In dt.Rows
                    titheTotal += If(IsDBNull(row("Tithe")), 0, Convert.ToDecimal(row("Tithe")))
                    combOffTotal += If(IsDBNull(row("Comb Off")), 0, Convert.ToDecimal(row("Comb Off")))
                    campOffTotal += If(IsDBNull(row("Camp Off")), 0, Convert.ToDecimal(row("Camp Off")))
                    thanksTotal += If(IsDBNull(row("Thanks")), 0, Convert.ToDecimal(row("Thanks")))
                    looseTotal += If(IsDBNull(row("Loose")), 0, Convert.ToDecimal(row("Loose")))

                Next

                ' Apply correct calculations
                Dim lLoseValue As Decimal = looseTotal * 0.25D
                Dim partCombValue As Decimal = combOffTotal * 0.5D

                Dim combOffValue As Decimal = (partCombValue + lLoseValue) * 0.5D
                Dim newCombOffValue As Decimal = partCombValue * 0.5D

                If AllLooseCheckBox.Checked = False Then
                    combOffValue = (partCombValue + lLoseValue) * 0.5D
                Else
                    combOffValue = newCombOffValue

                End If

                Dim thanksValue As Decimal = thanksTotal * 0.25D
                titheTotal = titheTotal * 0.5D
                campOffTotal = campOffTotal * 0.5D
                Dim totalRemitted As Decimal = titheTotal + combOffValue + campOffTotal + thanksValue

                ' Add rows with CTS values as 0
                AddTrustFundsRow(trustFundsTable, "Tithe", titheTotal.ToString("N2"), "0", fontNormal)
                AddTrustFundsRow(trustFundsTable, "Combined Offering", combOffValue.ToString("N2"), "0", fontNormal)
                AddTrustFundsRow(trustFundsTable, "Camp Meeting", campOffTotal.ToString("N2"), "0", fontNormal)
                AddTrustFundsRow(trustFundsTable, "Thanks", thanksValue.ToString("N2"), "0", fontNormal)
                AddTrustFundsRow(trustFundsTable, "TOTAL REMITTED", totalRemitted.ToString("N2"), "0", fontBold)

                document.Add(trustFundsTable)

                ' 3. ADD APPROVAL SECTION IMMEDIATELY AFTER TABLES
                document.Add(New Paragraph(" "))
                '   Dim Logo As Image = GetChurchLogo()


                'Dim approvalText As String = "Prepared By LEONARD MUTUNGA_______Sign: LM " & Logo & "Date:" & Date.Today() &
                '                            vbCrLf & vbCrLf &
                '                            "Approved By: ELDER PHILIP BOSIRE____Sign:__PB_____________________________________Date:" & Date.Today()

                'Dim approvalParagraph As New Paragraph(approvalText, fontNormal)
                'document.Add(approvalParagraph)

                ' 3. ADD APPROVAL SECTION IMMEDIATELY AFTER TABLES

                Dim Logo As iTextSharp.text.Image = GetChurchLogo()
                Logo.ScaleToFit(50, 25) ' resize signature image nicely
                Logo.Alignment = Element.ALIGN_LEFT

                Dim approvalParagraph As New Paragraph()

                Dim Logo2 As iTextSharp.text.Image = GetSignaturesWithWhiteBackground(3)
                Logo2.ScaleToFit(50, 25) ' resize signature image nicely
                Logo2.Alignment = Element.ALIGN_LEFT

                ' Prepared By row
                approvalParagraph.Add(New Chunk("Prepared By: Benvolet Benson   Sign: BB  ", fontNormal))
                approvalParagraph.Add(New Chunk(Logo2, 0, 0, True))  ' <-- insert signature image here
                approvalParagraph.Add(New Chunk("   Date: " & Date.Today().ToString("dd-MMM-yyyy"), fontNormal))
                approvalParagraph.Add(Chunk.NEWLINE)
                approvalParagraph.Add(Chunk.NEWLINE)

                ' Approved By row
                approvalParagraph.Add(New Chunk("Approved By: ELDER Philip Bosire   Sign: PB  ", fontNormal))
                approvalParagraph.Add(New Chunk(Logo, 0, 0, True))  ' <-- insert signature image here
                approvalParagraph.Add(New Chunk("   Date: " & Date.Today().ToString("dd-MMM-yyyy"), fontNormal))
                approvalParagraph.Add(Chunk.NEWLINE)
                approvalParagraph.Add(Chunk.NEWLINE)

                ' Finally add to the document
                document.Add(approvalParagraph)





                MessageBox.Show("PDF exported successfully to: " & filePath)
            Catch ex As Exception
                MessageBox.Show("Error exporting PDF: " & ex.Message)
            Finally
                document.Close()
            End Try
        Else
            MessageBox.Show("Export canceled by the user.")
        End If
    End Sub

    Private Sub AddTrustFundsRow(ByVal table As PdfPTable, ByVal description As String, ByVal shsValue As String, ByVal ctsValue As String, ByVal font As Font)
        Dim cell1 As New PdfPCell(New Phrase(description, font))
        Dim cell2 As New PdfPCell(New Phrase(shsValue, font))
        Dim cell3 As New PdfPCell(New Phrase(ctsValue, font))

        cell1.HorizontalAlignment = Element.ALIGN_LEFT
        cell2.HorizontalAlignment = Element.ALIGN_RIGHT
        cell3.HorizontalAlignment = Element.ALIGN_RIGHT

        cell1.Border = Rectangle.BOX
        cell2.Border = Rectangle.BOX
        cell3.Border = Rectangle.BOX

        cell1.Padding = 5
        cell2.Padding = 5
        cell3.Padding = 5

        table.AddCell(cell1)
        table.AddCell(cell2)
        table.AddCell(cell3)
    End Sub

    Public Class CustomPageEvent
        Inherits PdfPageEventHelper

        Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
            ' Only add page numbers
            Dim footerText As String = "Page " & writer.PageNumber
            Dim footerFont As New iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8)
            Dim footer As New Paragraph(footerText, footerFont)
            footer.Alignment = Element.ALIGN_CENTER
            ColumnText.ShowTextAligned(writer.DirectContent, Element.ALIGN_CENTER, footer,
                                     document.PageSize.Width / 2, document.BottomMargin - 10, 0)
        End Sub
    End Class

    Public Sub ExportDataTableToPDF99(ByVal dt As DataTable)
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save PDF File"
        saveFileDialog.FileName = "ChurchFinancialReport_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then Return

        ' Get company info
        Dim companyInfo = GetCompanyInfo()
        companyInfo.CompanyName &= " - " & Me.ReportTitleTextBox.Text

        ' Create document with wider right margin for numbers
        Dim document As New Document(PageSize.A4.Rotate(), 40, 60, 60, 40) ' Left, Right, Top, Bottom

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(saveFileDialog.FileName, FileMode.Create))
            writer.PageEvent = New HeaderFooterPageEvent(companyInfo.CompanyName, companyInfo.POBox,
                                                       companyInfo.PostalCode, companyInfo.Town,
                                                       companyInfo.Building, companyInfo.EmailAddress,
                                                       companyInfo.Tel)

            '  Declare the pageEvent variable here
            document.Open()

            ' Font configuration
            Dim baseFont As BaseFont = baseFont.CreateFont(baseFont.HELVETICA, baseFont.CP1252, baseFont.NOT_EMBEDDED)
            Dim fontNormal As New Font(baseFont, 9)
            Dim fontBold As New Font(baseFont, 9, Font.Bold)
            Dim fontHeader As New Font(baseFont, 9, Font.Bold) ' Smaller header font

            ' Create table with optimized column widths
            Dim pdfTable As New PdfPTable(dt.Columns.Count)
            pdfTable.WidthPercentage = 98 ' Slightly less than full width
            pdfTable.SpacingBefore = 10
            pdfTable.DefaultCell.Padding = 3
            pdfTable.DefaultCell.PaddingTop = 4

            ' Set column widths - adjust these ratios as needed
            Dim colWidths As Single() = CalculateColumnWidths(dt)
            pdfTable.SetWidths(colWidths)

            ' Add headers with improved wrapping
            For Each column As DataColumn In dt.Columns
                Dim cell As New PdfPCell(New Phrase(GetShortHeader(column.ColumnName), fontHeader))
                cell.BackgroundColor = New BaseColor(60, 179, 113) ' Medium Sea Green
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                cell.VerticalAlignment = Element.ALIGN_MIDDLE
                cell.Padding = 4
                cell.NoWrap = False ' Allow wrapping for headers
                cell.FixedHeight = 20 ' Ensure consistent header height
                pdfTable.AddCell(cell)
            Next

            ' Add data rows with whole numbers
            For Each row As DataRow In dt.Rows
                For Each column As DataColumn In dt.Columns
                    Dim cellText As String = FormatCellValueAsWholeNumber(row(column), column.DataType)
                    Dim cell As New PdfPCell(New Phrase(cellText, fontNormal))

                    ' Apply alignment
                    If IsNumericColumn(column) Then
                        cell.HorizontalAlignment = Element.ALIGN_RIGHT
                        cell.PaddingRight = 5 ' Extra padding for numbers
                    Else
                        cell.HorizontalAlignment = If(dt.Columns.IndexOf(column) <= 1, Element.ALIGN_LEFT, Element.ALIGN_CENTER)
                    End If

                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.NoWrap = True ' Prevent text wrapping in cells

                    ' Highlight totals row
                    If dt.Rows.IndexOf(row) = dt.Rows.Count - 1 Then
                        cell.BackgroundColor = New BaseColor(0, 191, 255) ' Deep Sky Blue
                        cell.Phrase.Font = fontBold
                    End If

                    pdfTable.AddCell(cell)
                    'Check the values here and there

                Next
            Next

            document.Add(pdfTable)

            ' ... [Your existing code up to where you add the main table] ...

            ' Add the main table to the document

            ' ... [Rest of your existing code] ...

            ' Helper method to add rows to the trust funds table
            MessageBox.Show("PDF exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error exporting PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            document.Close()
        End Try
    End Sub

    Public Sub ExportDataTableToPDF(ByVal dt As DataTable)
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save PDF File"
        saveFileDialog.FileName = "ChurchFinancialReport_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then Return

        ' Get company info
        Dim companyInfo = GetCompanyInfo()
        companyInfo.CompanyName &= " - " & Me.ReportTitleTextBox.Text

        ' Create document with optimized margins (landscape)
        Dim document As New Document(PageSize.A4.Rotate(), 20, 20, 50, 30) ' Left, Right, Top, Bottom

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(saveFileDialog.FileName, FileMode.Create))
            writer.PageEvent = New HeaderFooterPageEvent(companyInfo.CompanyName, companyInfo.POBox,
                                                       companyInfo.PostalCode, companyInfo.Town,
                                                       companyInfo.Building, companyInfo.EmailAddress,
                                                       companyInfo.Tel)

            document.Open()

            ' Font configuration - optimized for space
            Dim baseFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED)
            Dim fontNormal As New Font(baseFont, 7) ' Reduced font size
            Dim fontBold As New Font(baseFont, 7, Font.BOLD)
            Dim fontHeader As New Font(baseFont, 7, Font.BOLD)
            Dim fontTotal As New Font(baseFont, 7, Font.BOLD Or Font.UNDERLINE)

            ' Create main table
            Dim pdfTable As New PdfPTable(dt.Columns.Count)
            pdfTable.WidthPercentage = 100 ' Use full width
            pdfTable.SpacingBefore = 5
            pdfTable.DefaultCell.Padding = 2
            pdfTable.DefaultCell.PaddingTop = 2
            pdfTable.DefaultCell.BorderWidth = 0.5F

            ' Calculate dynamic column widths (serial#, name get more space)
            Dim colWidths As Single() = New Single(dt.Columns.Count - 1) {}
            For i As Integer = 0 To dt.Columns.Count - 1
                Select Case i
                    Case 0 ' Serial number
                        colWidths(i) = 4
                    Case 1 ' Name column
                        colWidths(i) = 20
                    Case Else ' Numeric columns
                        colWidths(i) = 8
                End Select
            Next
            pdfTable.SetWidths(colWidths)

            ' Add compact headers
            For Each column As DataColumn In dt.Columns
                Dim headerText = column.ColumnName
                ' Truncate long headers
                If headerText.Length > 12 Then
                    headerText = headerText.Substring(0, 10) & ".."
                End If

                Dim cell As New PdfPCell(New Phrase(headerText, fontHeader))
                cell.BackgroundColor = New BaseColor(60, 179, 113) ' Medium Sea Green
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                cell.VerticalAlignment = Element.ALIGN_MIDDLE
                cell.Padding = 3
                cell.NoWrap = True ' Prevent header text wrapping
                cell.BorderWidth = 0.5F
                pdfTable.AddCell(cell)
            Next

            ' Add data rows with optimized formatting
            For Each row As DataRow In dt.Rows
                For Each column As DataColumn In dt.Columns
                    Dim cellText As String = FormatCellValue2(row(column), column.DataType)

                    Dim cell As New PdfPCell(New Phrase(cellText, fontNormal))
                    cell.BorderWidth = 0.5F

                    ' Apply alignment
                    If IsNumericColumn2(column) Then
                        cell.HorizontalAlignment = Element.ALIGN_RIGHT
                        cell.PaddingRight = 5
                    Else
                        cell.HorizontalAlignment = If(dt.Columns.IndexOf(column) <= 1, Element.ALIGN_LEFT, Element.ALIGN_CENTER)
                    End If

                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.NoWrap = True ' Prevent text wrapping

                    ' Highlight totals row
                    If dt.Rows.IndexOf(row) = dt.Rows.Count - 1 Then
                        cell.BackgroundColor = New BaseColor(0, 191, 255) ' Deep Sky Blue
                        cell.Phrase.Font = fontTotal
                    End If

                    pdfTable.AddCell(cell)
                Next
            Next

            ' Add table to document
            document.Add(pdfTable)

            ' Add report summary
            Dim paragraph As New Paragraph("Report generated on: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontNormal)
            paragraph.Alignment = Element.ALIGN_RIGHT
            document.Add(paragraph)

            MessageBox.Show("PDF exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error exporting PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            document.Close()
        End Try
    End Sub


    ' Helper function to format cell values
    Private Function FormatCellValue2(ByVal value As Object, ByVal dataType As Type) As String
        If value Is DBNull.Value Then Return ""

        If dataType Is GetType(Decimal) OrElse
           dataType Is GetType(Double) OrElse
           dataType Is GetType(Integer) Then
            ' Format as whole number without decimals
            Return Math.Round(Convert.ToDecimal(value)).ToString("#,##0")
        ElseIf dataType Is GetType(DateTime) Then
            Return CDate(value).ToString("dd/MM/yyyy")
        Else
            Return value.ToString()
        End If
    End Function

    ' Helper function to check if column contains numeric data
    Private Function IsNumericColumn2(ByVal column As DataColumn) As Boolean
        Return column.DataType Is GetType(Decimal) OrElse
               column.DataType Is GetType(Double) OrElse
               column.DataType Is GetType(Integer)
    End Function

    Public Sub ExportDataTableToExcel(ByVal dt As DataTable)
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
        saveFileDialog.Title = "Save Excel File"
        saveFileDialog.FileName = "ChurchFinancialReport_" & DateTime.Now.ToString("yyyyMMdd") & ".xlsx"

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then Return

        Try
            ' Create Excel Application
            Dim excelApp As New Microsoft.Office.Interop.Excel.Application()
            Dim workbook As Microsoft.Office.Interop.Excel.Workbook = excelApp.Workbooks.Add()
            Dim worksheet As Microsoft.Office.Interop.Excel.Worksheet = workbook.ActiveSheet

            ' Add headers
            For col As Integer = 0 To dt.Columns.Count - 1
                worksheet.Cells(1, col + 1) = dt.Columns(col).ColumnName
                worksheet.Cells(1, col + 1).Font.Bold = True
                worksheet.Cells(1, col + 1).Interior.Color = RGB(60, 179, 113)
            Next

            ' Add data
            For row As Integer = 0 To dt.Rows.Count - 1
                For col As Integer = 0 To dt.Columns.Count - 1
                    If IsNumeric(dt.Rows(row)(col)) Then
                        worksheet.Cells(row + 2, col + 1) = CDbl(dt.Rows(row)(col))
                        worksheet.Cells(row + 2, col + 1).NumberFormat = "#,##0"
                    Else
                        worksheet.Cells(row + 2, col + 1) = dt.Rows(row)(col).ToString()
                    End If
                Next
            Next

            ' Format totals row
            Dim lastRow As Integer = dt.Rows.Count + 1
            For col As Integer = 1 To dt.Columns.Count
                worksheet.Cells(lastRow, col).Font.Bold = True
                worksheet.Cells(lastRow, col).Interior.Color = RGB(0, 191, 255)
            Next

            ' Auto-fit columns
            worksheet.Columns.AutoFit()

            ' Save and cleanup
            workbook.SaveAs(saveFileDialog.FileName)
            workbook.Close()
            excelApp.Quit()

            MessageBox.Show("Excel file exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error exporting to Excel: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function GetShortHeader(ByVal headerText As String) As String
        ' Shorten long headers for better display
        Dim shortHeaders As New Dictionary(Of String, String) From {
            {"Tithes", "Tithes"},
            {"CampOfferings", "Camp Offer"},
            {"DevelopmentFees", "Dev Fees"},
            {"Total", "Total"}
        }

        Return If(shortHeaders.ContainsKey(headerText), shortHeaders(headerText), headerText)
    End Function

    Private Function FormatCellValueAsWholeNumber(ByVal value As Object, ByVal dataType As Type) As String
        If value Is DBNull.Value Then Return ""

        If dataType Is GetType(Decimal) OrElse dataType Is GetType(Double) OrElse dataType Is GetType(Single) Then
            Return Convert.ToDecimal(value).ToString("N0") ' Whole numbers with commas
        ElseIf dataType Is GetType(DateTime) Then
            Return Convert.ToDateTime(value).ToString("dd/MM/yyyy")
        End If

        Return value.ToString()
    End Function

    Private Function CalculateColumnWidths(ByVal dt As DataTable) As Single()
        Dim widths(dt.Columns.Count - 1) As Single
        Dim firstColWidth As Single = If(Me.FilterMonthsCheckBox.Checked, 60, 80)
        Dim secondColWidth As Single = 40

        ' Fixed widths for first columns
        widths(0) = firstColWidth
        widths(1) = secondColWidth

        ' Calculate remaining space - give more width to numeric columns
        Dim remainingWidth As Single = 700 - firstColWidth - secondColWidth ' Approximate space
        Dim numericColWidth As Single = remainingWidth * 0.4 / CountNumericColumns(dt)
        Dim textColWidth As Single = remainingWidth * 0.6 / (dt.Columns.Count - 2 - CountNumericColumns(dt))

        For i As Integer = 2 To dt.Columns.Count - 1
            widths(i) = If(IsNumericColumn(dt.Columns(i)), numericColWidth, textColWidth)
        Next

        Return widths
    End Function

    Private Function CountNumericColumns(ByVal dt As DataTable) As Integer
        Dim count As Integer = 0
        For Each col As DataColumn In dt.Columns
            If IsNumericColumn(col) Then count += 1
        Next
        Return count
    End Function

    Private Function GetCompanyInfo() As CompanyInfo
        Dim info As New CompanyInfo()
        Using con As New OleDbConnection(connectionString)
            con.Open()
            Using cmd As New OleDbCommand("SELECT CompanyName, POBox, PostalCode, Town, Building, EmailAddress, Tel1 FROM CompanyInfo WHERE CompanyID = 1", con)
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        info.CompanyName = reader("CompanyName").ToString()
                        info.POBox = reader("POBox").ToString()
                        info.PostalCode = reader("PostalCode").ToString()
                        info.Town = reader("Town").ToString()
                        info.Building = reader("Building").ToString()
                        info.EmailAddress = reader("EmailAddress").ToString()
                        info.Tel = reader("Tel1").ToString()
                    End If
                End Using
            End Using
        End Using
        Return info
    End Function

    Private Function CalculateColumnWidths(ByVal dt As DataTable, ByVal totalWidth As Single) As Single()
        Dim widths(dt.Columns.Count - 1) As Single
        Dim firstColWidth As Single = If(Me.FilterMonthsCheckBox.Checked, 60, 80)
        Dim secondColWidth As Single = 40

        widths(0) = firstColWidth
        widths(1) = secondColWidth

        ' Calculate remaining width for other columns
        Dim remainingWidth As Single = totalWidth - firstColWidth - secondColWidth
        Dim otherColWidth As Single = remainingWidth / (dt.Columns.Count - 2)

        For i As Integer = 2 To dt.Columns.Count - 1
            widths(i) = otherColWidth
        Next

        Return widths
    End Function

    Private Function FormatCellValue(ByVal value As Object, ByVal dataType As Type) As String
        If value Is DBNull.Value Then Return ""

        If dataType Is GetType(Decimal) OrElse dataType Is GetType(Double) OrElse dataType Is GetType(Single) Then
            Return Convert.ToDecimal(value).ToString("N1") ' One decimal place
        ElseIf dataType Is GetType(DateTime) Then
            Return Convert.ToDateTime(value).ToString("dd/MM/yyyy")
        End If

        Return value.ToString()
    End Function

    Private Function IsNumericColumn(ByVal column As DataColumn) As Boolean
        Return column.DataType Is GetType(Decimal) OrElse
               column.DataType Is GetType(Double) OrElse
               column.DataType Is GetType(Single) OrElse
               column.DataType Is GetType(Integer)
    End Function

    ' Helper class for company info
    Private Class CompanyInfo
        Public Property CompanyName As String
        Public Property POBox As String
        Public Property PostalCode As String
        Public Property Town As String
        Public Property Building As String
        Public Property EmailAddress As String
        Public Property Tel As String
    End Class
    ' Custom class for header and footer
    Public Class HeaderFooterPageEvent
        Inherits PdfPageEventHelper

        Private _companyName As String
        Private _poBox As String
        Private _postalCode As String
        Private _town As String
        Private _building As String
        Private _emailAddress As String
        Private _tel As String

        Public Sub New(ByVal companyName As String, ByVal poBox As String, ByVal postalCode As String, ByVal town As String, ByVal building As String, ByVal emailAddress As String, ByVal tel As String)
            Me._companyName = companyName
            Me._poBox = poBox
            Me._postalCode = postalCode
            Me._town = town
            Me._building = building
            Me._emailAddress = emailAddress
            Me._tel = tel
        End Sub

        'Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
        '    ' Load Nunito Sans font
        '    Dim nunitoPath As String = Path.Combine(Application.StartupPath, "NunitoSans-Regular.ttf")
        '    Dim nunitoFont As BaseFont = BaseFont.CreateFont(nunitoPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
        '    Dim fontNormal As New iTextSharp.text.Font(nunitoFont, 8)
        '    Dim fontBold As New iTextSharp.text.Font(nunitoFont, 8, iTextSharp.text.Font.BOLD)

        '    ' Add header
        '    Dim headerTable As New PdfPTable(1)
        '    headerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin
        '    headerTable.DefaultCell.Border = Rectangle.NO_BORDER
        '    headerTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER

        '    ' Company Name
        '    Dim headerCell As New PdfPCell(New Phrase(_companyName, fontBold))
        '    headerCell.Border = Rectangle.NO_BORDER
        '    headerTable.AddCell(headerCell)

        '    ' Dim Strs As String = _companyName & mReport
        '    ' Address Details
        '    ' Address Details
        '    Dim addressDetails As String = "POBOX: " & _poBox & vbCrLf & vbCrLf &
        '                                   "Postal Code:  " & _postalCode & vbCrLf & vbCrLf &
        '                                   "Town:  " & _town & vbCrLf & vbCrLf &
        '                                   "Church Info:  " & _companyName & vbCrLf & vbCrLf &
        '                                   "Email Adress:  " & _emailAddress & vbCrLf & vbCrLf &
        '                                   "Mobile:  " & _tel
        '    headerCell = New PdfPCell(New Phrase(addressDetails, fontBold))



        '    headerCell.Border = Rectangle.NO_BORDER
        '    headerTable.AddCell(headerCell)

        '    headerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.PageSize.Height - document.TopMargin + headerTable.TotalHeight, writer.DirectContent)

        '    ' Add footer
        '    Dim footerTable As New PdfPTable(1)
        '    footerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin
        '    footerTable.DefaultCell.Border = Rectangle.NO_BORDER
        '    footerTable.DefaultCell.HorizontalAlignment = Element.ALIGN_CENTER


        '    ' Prepared By and Approved By
        '    Dim footerText As String = "Prepared By____________________________________________________________________Sign:_____________Date:________" & vbCrLf & vbCrLf & vbCrLf &
        '                               "Approved By____________________________________________________________________Sign:_____________Date:________" & vbCrLf & vbCrLf & vbCrLf &
        '                                "Page " & writer.PageNumber

        '    Dim footerCell As New PdfPCell(New Phrase(footerText, fontBold))
        '    footerCell.Border = Rectangle.NO_BORDER
        '    footerTable.AddCell(footerCell)

        '    footerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin, writer.DirectContent)
        'End Sub
    End Class



    Public Sub ExportDataTableToPDFNew(ByVal dt As DataTable, ByVal dgv As DataGridView)
        ' Prompt the user to select a file path
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save PDF File"
        saveFileDialog.FileName = "GridExport.pdf" ' Default file name

        If saveFileDialog.ShowDialog() = DialogResult.OK Then
            Dim filePath As String = saveFileDialog.FileName

            ' Fetch company details from the database
            Dim companyName As String = ""
            Dim poBox As String = ""
            Dim postalCode As String = ""
            Dim town As String = ""
            Dim building As String = ""
            Dim emailAddress As String = ""
            Dim tel As String = ""

            Using con As New OleDbConnection(connectionString)
                con.Open()
                Using cmd As New OleDbCommand("SELECT CompanyName, POBox, PostalCode, Town, Building, EmailAddress, Tel1 FROM CompanyInfo WHERE CompanyID = 1", con)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            companyName = reader("CompanyName").ToString()
                            poBox = reader("POBox").ToString()
                            postalCode = reader("PostalCode").ToString()
                            town = reader("Town").ToString()
                            building = reader("Building").ToString()
                            emailAddress = reader("EmailAddress").ToString()
                            tel = reader("Tel1").ToString()
                        End If
                    End Using
                End Using
            End Using

            companyName = companyName & " - " & Me.ReportTitleTextBox.Text

            ' Create a document object in landscape mode
            Dim document As New Document(PageSize.A4.Rotate(), 50, 50, 50, 50)
            Try
                Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

                ' Add a custom header and footer
                writer.PageEvent = New HeaderFooterPageEvent(companyName, poBox, postalCode, town, building, emailAddress, tel)

                document.Open()

                ' Load Nunito Sans font (ensure the font file is in your project)
                Dim nunitoPath As String = Path.Combine(Application.StartupPath, "NunitoSans-Regular.ttf")
                Dim nunitoFont As BaseFont = BaseFont.CreateFont(nunitoPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
                Dim fontNormal As New iTextSharp.text.Font(nunitoFont, 8)
                Dim fontBold As New iTextSharp.text.Font(nunitoFont, 8, iTextSharp.text.Font.BOLD)

                ' Create a PDF table with the same number of columns as the DataGridView
                Dim pdfTable As New PdfPTable(dgv.Columns.Count)
                pdfTable.DefaultCell.Padding = 3
                pdfTable.WidthPercentage = 100
                pdfTable.SpacingBefore = 10
                pdfTable.SpacingAfter = 10

                ' Set column widths based on the DataGridView
                Dim columnWidths As Single() = New Single(dgv.Columns.Count - 1) {}
                For i As Integer = 0 To dgv.Columns.Count - 1
                    columnWidths(i) = dgv.Columns(i).Width
                Next
                pdfTable.SetWidths(columnWidths)

                ' Add headers
                For Each column As DataGridViewColumn In dgv.Columns
                    Dim cell As New PdfPCell(New Phrase(column.HeaderText, fontBold))
                    cell.BackgroundColor = New BaseColor(60, 179, 113) ' Medium Sea Green color
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.Padding = 5
                    pdfTable.AddCell(cell)
                Next

                ' Add rows
                For Each row As DataGridViewRow In dgv.Rows
                    For Each cell As DataGridViewCell In row.Cells
                        Dim pdfCell As New PdfPCell(New Phrase(cell.Value.ToString(), fontNormal))

                        ' Apply alignment based on the DataGridView cell alignment
                        Select Case cell.Style.Alignment
                            Case DataGridViewContentAlignment.TopLeft, DataGridViewContentAlignment.MiddleLeft, DataGridViewContentAlignment.BottomLeft
                                pdfCell.HorizontalAlignment = Element.ALIGN_LEFT
                            Case DataGridViewContentAlignment.TopCenter, DataGridViewContentAlignment.MiddleCenter, DataGridViewContentAlignment.BottomCenter
                                pdfCell.HorizontalAlignment = Element.ALIGN_CENTER
                            Case DataGridViewContentAlignment.TopRight, DataGridViewContentAlignment.MiddleRight, DataGridViewContentAlignment.BottomRight
                                pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT
                            Case Else
                                pdfCell.HorizontalAlignment = Element.ALIGN_LEFT
                        End Select

                        pdfCell.VerticalAlignment = Element.ALIGN_MIDDLE
                        pdfCell.Padding = 5

                        ' Apply background color if set in the DataGridView
                        If cell.Style.BackColor <> Color.Empty Then
                            pdfCell.BackgroundColor = New BaseColor(cell.Style.BackColor)
                        End If

                        pdfTable.AddCell(pdfCell)
                    Next
                Next

                ' Add the table to the document
                document.Add(pdfTable)
                MessageBox.Show("PDF exported successfully to: " & filePath)
            Catch ex As Exception
                MessageBox.Show("Error exporting PDF: " & ex.Message)
            Finally
                document.Close()
            End Try
        Else
            MessageBox.Show("Export canceled by the user.")
        End If
    End Sub

    Private Sub CreateLineGraphA(ByVal dt As DataTable, ByVal valueColumnName As String)
        ' Clear any existing data
        chartData.Series.Clear()
        ' Validate the column exists
        If Not dt.Columns.Contains(valueColumnName) Then
            MessageBox.Show("Column '" & valueColumnName & "' not found in data table!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Add a new series for the chart
        Dim series As New Series(valueColumnName & " Trend")
        With series
            .ChartType = SeriesChartType.Line
            .BorderWidth = 3
            .Color = Color.SteelBlue
            .MarkerStyle = MarkerStyle.Circle
            .MarkerSize = 8
            .MarkerColor = Color.DarkOrange
            .IsValueShownAsLabel = True
        End With

        ' Add data points to the series, filtering out totals
        For Each row As DataRow In dt.Rows
            Dim period As String = row("Period").ToString()
            Dim yValue As Double

            ' Skip rows with "Total" or "Grand Total" in Period
            If period.Contains("Total") Then Continue For

            If Double.TryParse(row(valueColumnName).ToString(), yValue) Then
                Dim pointIndex As Integer = series.Points.AddXY(period, yValue)
                With series.Points(pointIndex)
                    .ToolTip = "Period: " & period & Environment.NewLine & valueColumnName & ": " & yValue.ToString("C")
                    .Label = yValue.ToString("C")
                    .LabelForeColor = Color.DarkBlue
                End With
            Else
                Dim pointIndex As Integer = series.Points.AddXY(period, 0)
                With series.Points(pointIndex)
                    .ToolTip = "Period: " & period & Environment.NewLine & "Invalid " & valueColumnName & " Value"
                    .Label = "N/A"
                    .LabelForeColor = Color.Red
                End With
            End If
        Next

        ' Add the series to the chart
        chartData.Series.Add(series)

        ' Customize the chart appearance
        With chartData.ChartAreas(0)
            .AxisX.Title = "Period"
            .AxisY.Title = valueColumnName
            .AxisX.Interval = 1
            .AxisY.LabelStyle.Format = "C" ' Currency format
            .AxisX.MajorGrid.Enabled = False
            .AxisY.MajorGrid.LineColor = Color.LightGray
            .AxisY.LabelAutoFitStyle = LabelAutoFitStyles.None
        End With

        ' Add chart title and customize legend
        chartData.Titles.Clear()
        Dim chartTitle As New Title(valueColumnName & " Monthly Trend")
        chartTitle.Font = New Drawing.Font("Segoe UI", 11, FontStyle.Bold)
        chartTitle.ForeColor = Color.DarkSlateGray
        chartData.Titles.Add(chartTitle)

        With chartData.Legends(0)
            .Docking = Docking.Bottom
            .Alignment = StringAlignment.Center
            .Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
        End With

        ' Final chart appearance tweaks
        chartData.BackColor = Color.WhiteSmoke
        chartData.BorderSkin.SkinStyle = BorderSkinStyle.Emboss

    End Sub



    Private Sub CreateAndExportLineGraph(ByVal dt As DataTable, ByVal valueColumnName As String)
        ' 1. First create the chart
        CreateLineGraph(dt, valueColumnName)

        ' 2. Let user choose save location
        Using saveDialog As New SaveFileDialog()
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
            saveDialog.Title = "Save Chart as PDF"
            saveDialog.FileName = "Analysis_Trend_{DateTime.Now:yyyyMMdd}.pdf"
            saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

            If saveDialog.ShowDialog() = DialogResult.OK Then
                ' 3. Temporarily enlarge chart for better PDF quality
                Dim originalSize = chartData.Size
                chartData.Size = New Size(1200, 800)

                ' 4. Export to PDF
                ExportChartToPDF(saveDialog.FileName)

                ' 5. Restore original size
                chartData.Size = originalSize

                MessageBox.Show("Chart saved to {saveDialog.FileName}", "Success",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub CreateLineGraph(ByVal dt As DataTable, ByVal valueColumnName As String)
        chartData.Series.Clear()

        If Not dt.Columns.Contains(valueColumnName) Then
            MessageBox.Show("Column '{valueColumnName}' not found!", "Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim series As New Series(valueColumnName)
        With series
            .ChartType = SeriesChartType.Line
            .BorderWidth = 3
            .Color = Color.SteelBlue
            .MarkerStyle = MarkerStyle.Circle
            .MarkerSize = 8
            .MarkerColor = Color.DarkOrange
            .IsValueShownAsLabel = True
        End With

        For Each row As DataRow In dt.Rows
            Dim period As String = row("Period").ToString()
            If period.Contains("Total") Then Continue For

            Dim yValue As Double
            If Double.TryParse(row(valueColumnName).ToString(), yValue) Then
                ' Correct way to add points with tooltips:
                Dim pointIndex As Integer = series.Points.AddXY(period, yValue)
                With series.Points(pointIndex)
                    .ToolTip = period & ": " & yValue.ToString("#,##0.##")
                    .Label = yValue.ToString("#,##0.##")
                    .LabelForeColor = Color.DarkBlue
                End With
            Else
                Dim pointIndex As Integer = series.Points.AddXY(period, 0)
                With series.Points(pointIndex)
                    .ToolTip = period & ": Invalid Data"
                    .Label = "N/A"
                    .LabelForeColor = Color.Red
                End With
            End If

        Next

        chartData.Series.Add(series)

        With chartData.ChartAreas(0)
            .AxisX.Title = "Period"
            .AxisY.Title = valueColumnName
            .AxisX.Interval = 1
            .AxisY.LabelStyle.Format = "#,##0.##"
            .AxisX.MajorGrid.Enabled = False
            .AxisY.MajorGrid.LineColor = Color.LightGray
            .Position.Width = 90
            .Position.Height = 80
            .AxisX.LabelStyle.Angle = -45 ' Diagonal labels for better fit
        End With

        chartData.Titles.Clear()
        Dim title As New Title(valueColumnName & " Trend")

        title.Font = New System.Drawing.Font("Arial", 12, FontStyle.Bold)
        chartData.Titles.Add(title)
    End Sub

    Private Sub CreateBarLineComboChart(ByVal dt As DataTable, ByVal columnNames As List(Of String))
        chartData.Series.Clear()
        chartData.Annotations.Clear()

        ' --- Colors ---
        Dim colors As Color() = {
            Color.DarkBlue, Color.DarkGreen, Color.Maroon,
            Color.Indigo, Color.DarkSlateGray, Color.DarkGoldenrod,
            Color.DarkRed, Color.RoyalBlue, Color.Teal,
            Color.Firebrick, Color.OliveDrab, Color.DarkCyan
        }

        ' --- Plot bar series ---
        For i As Integer = 0 To columnNames.Count - 2 ' All except last = bars
            Dim colName As String = columnNames(i)
            If Not dt.Columns.Contains(colName) Then Continue For

            Dim series As New Series(colName)
            With series
                .ChartType = SeriesChartType.Column
                .Color = colors(i Mod colors.Length)
                .IsValueShownAsLabel = True
                .LabelFormat = "#,##0.00"
                .LabelForeColor = Color.Black
                .Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                .CustomProperties = "DrawingStyle=Default, PointWidth=0.8"
            End With

            For Each row As DataRow In dt.Rows
                Dim period As String = row("Period").ToString()
                If period.ToLower().Contains("total") Then Continue For

                Dim yValue As Double
                If Double.TryParse(row(colName).ToString(), yValue) Then
                    Dim ptIndex As Integer = series.Points.AddXY(period, yValue)
                    series.Points(ptIndex).ToolTip = String.Format("{0}: {1} = {2:#,##0.00}", period, colName, yValue)
                End If
            Next

            chartData.Series.Add(series)
        Next

        ' --- Plot line series (assumed last column) ---
        Dim lineCol As String = columnNames(columnNames.Count - 1)
        If dt.Columns.Contains(lineCol) Then
            Dim lineSeries As New Series(lineCol)
            With lineSeries
                .ChartType = SeriesChartType.Line
                .BorderWidth = 3
                .Color = Color.Orange
                .MarkerStyle = MarkerStyle.Circle
                .MarkerSize = 8
                .IsValueShownAsLabel = True
                .Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                .LabelForeColor = Color.DarkOrange
            End With

            For Each row As DataRow In dt.Rows
                Dim period As String = row("Period").ToString()
                If period.ToLower().Contains("total") Then Continue For

                Dim yValue As Double
                If Double.TryParse(row(lineCol).ToString(), yValue) Then
                    Dim ptIndex As Integer = lineSeries.Points.AddXY(period, yValue)
                    lineSeries.Points(ptIndex).ToolTip = String.Format("{0}: {1} = {2:#,##0.00}", period, lineCol, yValue)
                End If
            Next

            chartData.Series.Add(lineSeries)
        End If

        ' --- Chart Area Styling ---
        With chartData.ChartAreas(0)
            .AxisX.Title = "Period"
            .AxisX.TitleFont = New Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            .AxisX.LabelStyle.Angle = -45
            .AxisX.LabelStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            .AxisX.MajorGrid.Enabled = False

            .AxisY.Title = "Amount"
            .AxisY.TitleFont = New Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            .AxisY.LabelStyle.Format = "#,##0.00"
            .AxisY.LabelStyle.Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            .AxisY.MajorGrid.LineColor = Color.LightGray
            .AxisY.IsStartedFromZero = True

            .BackColor = Color.White
            .ShadowOffset = 0
            .Area3DStyle.Enable3D = False
        End With

        ' --- Legend ---
        With chartData.Legends(0)
            .Docking = Docking.Bottom
            .Alignment = StringAlignment.Center
            .Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            .BackColor = Color.White
            .BorderColor = Color.LightGray
        End With

        ' --- Title ---
        chartData.Titles.Clear()
        Dim chartTitle As New Title("Fund Comparison with Trend Line", Docking.Top, New Drawing.Font("Segoe UI", 12, FontStyle.Bold), Color.Black)
        chartData.Titles.Add(chartTitle)

        ' --- Full-Screen for PDF ---
        chartData.Dock = DockStyle.Fill

        ' --- Save to PDF ---
        Using saveDialog As New SaveFileDialog()
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
            saveDialog.Title = "Save Chart as PDF"
            saveDialog.FileName = "BarLineComboChart_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"
            saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim originalSize As Size = chartData.Size
                chartData.Size = New Size(1600, 1200)

                ExportChartToPDF(saveDialog.FileName)

                chartData.Size = originalSize
                MessageBox.Show("Chart saved to: " & saveDialog.FileName, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub



    Private Sub ExportChartToPDF(ByVal filePath As String)
        Try
            ' Enlarge chart before export (for high resolution)
            Dim originalSize As Size = chartData.Size
            chartData.Size = New Size(2400, 1800) ' Maintain high resolution

            ' Save chart image as PNG
            Dim tempImage = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".png")
            chartData.SaveImage(tempImage, ChartImageFormat.Png)

            ' Restore original size
            chartData.Size = originalSize

            ' Prepare PDF with minimal margins (landscape A4)
            ' Margins: left 10, right 10, top 40 (for header), bottom 30 (for footer)
            Dim doc As New Document(PageSize.A4.Rotate(), 10, 10, 40, 30)
            Using writer = PdfWriter.GetInstance(doc, New FileStream(filePath, FileMode.Create))
                doc.Open()

                ' === COMPACT HEADER ===
                Dim titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK) ' Smaller font
                Dim title = New Paragraph("FUND TRENDS ANALYSIS REPORT", titleFont)
                title.Alignment = Element.ALIGN_CENTER
                title.SpacingAfter = 2 ' Minimal spacing
                doc.Add(title)

                Dim subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.DARK_GRAY) ' Smaller font
                Dim subTitle = New Paragraph("Prepared by Embakasi SDA Treasury | Powered by RafikiERP Consulting Group", subTitleFont)
                subTitle.Alignment = Element.ALIGN_CENTER
                subTitle.SpacingAfter = 2 ' Minimal spacing
                doc.Add(subTitle)

                ' === FULL-PAGE CHART ===
                Dim img As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(tempImage)
                img.Alignment = Element.ALIGN_CENTER

                ' Calculate available space (page size minus minimal margins)
                Dim maxWidth As Single = doc.PageSize.Width - 20 ' 20 = left + right margins
                Dim maxHeight As Single = doc.PageSize.Height - 50 ' 50 = space for compact header + footer

                ' Scale to fill nearly entire page while maintaining aspect ratio
                Dim scaleRatio As Single = Math.Min(maxWidth / img.Width, maxHeight / img.Height)
                img.ScaleAbsolute(img.Width * scaleRatio, img.Height * scaleRatio)

                ' Optional: Uncomment to stretch to exact dimensions (may distort)
                ' img.ScaleAbsolute(maxWidth, maxHeight)

                doc.Add(img)

                ' === COMPACT FOOTER ===
                Dim footerFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 8, BaseColor.GRAY) ' Smaller font
                Dim footer = New Paragraph("Generated: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm"), footerFont)
                footer.Alignment = Element.ALIGN_RIGHT
                doc.Add(footer)

                doc.Close()
            End Using

            ' Clean up temp image
            File.Delete(tempImage)

        Catch ex As Exception
            MessageBox.Show("Error creating PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub CreateBarGraph(ByVal dt As DataTable)
        ' Clear any existing data
        chartData.Series.Clear()

        ' Add a new series for the chart
        Dim series As New Series("DataSeries")
        series.ChartType = SeriesChartType.Column ' Bar graph

        ' Add data points to the series
        For Each row As DataRow In dt.Rows
            Dim xValue As String = row(0).ToString() ' First column as X-axis
            Dim yValue As Double

            ' Ensure yValue is numeric
            If Double.TryParse(row(1).ToString(), yValue) Then
                ' Add the point to the series
                series.Points.AddXY(xValue, yValue)

                ' Set tooltip for the last added point
                series.Points(series.Points.Count - 1).ToolTip = "Row: {xValue}, Value: {yValue}"
            Else
                ' Handle non-numeric values (e.g., skip or set to 0)
                series.Points.AddXY(xValue, 0)

                ' Set tooltip for the last added point
                series.Points(series.Points.Count - 1).ToolTip = "Row: {xValue}, Value: 0 (Invalid Data)"
            End If
        Next

        ' Add the series to the chart
        chartData.Series.Add(series)

        ' Customize the chart
        chartData.ChartAreas(0).AxisX.Title = "Rows"
        chartData.ChartAreas(0).AxisY.Title = "Values"
        chartData.Titles.Add("Bar Graph of Data")
    End Sub



    Private Sub CreateMultiLineGraph(ByVal dt As DataTable, ByVal columnNames As List(Of String))
        chartData.Series.Clear()

        ' Define a color palette for the lines
        Dim colors As Color() = {Color.SteelBlue, Color.DarkOrange, Color.Green,
                                Color.Purple, Color.Red, Color.Teal}

        ' Create a series for each column
        For i As Integer = 0 To columnNames.Count - 1
            Dim colName As String = columnNames(i)
            If Not dt.Columns.Contains(colName) Then Continue For

            Dim series As New Series(colName)
            With series
                .ChartType = SeriesChartType.Line
                .BorderWidth = 3
                .Color = colors(i Mod colors.Length) ' Cycle through colors
                .MarkerStyle = MarkerStyle.Circle
                .MarkerSize = 8
                .MarkerColor = colors(i Mod colors.Length)
                .IsValueShownAsLabel = (columnNames.Count <= 3) ' Show values if ≤3 series
            End With

            ' Add data points
            For Each row As DataRow In dt.Rows
                Dim period As String = row("Period").ToString()
                If period.Contains("Total") Then Continue For

                Dim yValue As Double
                If Double.TryParse(row(colName).ToString(), yValue) Then
                    Dim ptIndex = series.Points.AddXY(period, yValue)
                    series.Points(ptIndex).ToolTip = "{period}: {colName} = {yValue:#,##0.##}"
                Else
                    series.Points.AddXY(period, 0)
                End If
            Next

            chartData.Series.Add(series)
        Next

        ' Chart styling
        With chartData.ChartAreas(0)
            .AxisX.Title = "Period"
            .AxisX.Interval = 1
            .AxisY.LabelStyle.Format = "#,##0.##"
            .AxisX.MajorGrid.Enabled = False
            .AxisY.MajorGrid.LineColor = Color.LightGray
            .AxisX.LabelStyle.Angle = -45 ' Diagonal labels
        End With

        chartData.Titles.Clear()
        chartData.Titles.Add(New Title("Tithes&Collections Trend Analysis") With {
            .Font = New System.Drawing.Font("Arial", 12, FontStyle.Bold)
        })
    End Sub
#End Region

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles ItemsPanel.Paint

    End Sub

#Region "Chart Done"
    Public Class FundData
        Public Property Year As Integer
        Public Property Month As Integer
        Public Property Quarter As Integer
        Public Property ENFTrustFund As Decimal
        Public Property ChurchBudget As Decimal
        Public Property DevelopmentFund As Decimal
        Public Property OtherFunds As Decimal

        Public ReadOnly Property Total As Decimal
            Get
                Return ENFTrustFund + ChurchBudget + DevelopmentFund + OtherFunds
            End Get
        End Property
    End Class

    
#End Region
    Private Sub YearsBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles YearsBtn.Click
        ' Ensure the DataGridView is in Panel2 of SplitContainer1 inside Tab3
        If MyTabControl.TabPages(3).Controls.Find("DataGridView1", True).Length = 0 Then
            Dim dgv As New DataGridView With {
                .Name = "DataGridView1",
                .Dock = DockStyle.Fill
            }
            MyTabControl.TabPages(3).Controls.Add(dgv)
        End If
        MyTabControl.SelectedTab = MyTabControl.TabPages(3)

        If Me.BusinessFundsReport.Checked Then
            If FilterMonthsCheckBox.Checked Or Me.QuarterlyCheckBox.Checked Then Call LoadDataGridViewMonthsBusiness() Else Call LoadDataGridViewYearsBusiness()

        Else
            If FilterMonthsCheckBox.Checked Or Me.QuarterlyCheckBox.Checked Then Call LoadDataGridViewMonths() Else Call LoadDataGridViewYears()

        End If

    End Sub

    Private Sub LoadFundsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadFundsButton.Click
        If FrmShown Then

            If Me.FundTransfersRadioButton.Checked Then
                MyTabControl.SelectedTab = MyTabControl.TabPages(3)

                Call FillOthers()

            Else

                MyTabControl.SelectedTab = MyTabControl.TabPages(7)

                Call FillFundRemmittances()

            End If
        End If




    End Sub

    Private Sub FundRemmittanceDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles FundRemmittanceDataGridView.CellContentClick

        If Not FrmShown Then Exit Sub


    End Sub

    Private Sub FundRemmittanceDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles FundRemmittanceDataGridView.CellLeave

    End Sub

    Private Sub FundRemmittanceDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles FundRemmittanceDataGridView.DataError

    End Sub


    Private Sub InternalFundTransfersDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub InternalFundTransfersDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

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

    Dim ActivityID As Integer = 1

#End Region

    Private Sub PostToTransBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PostToTransBtn.Click

        If Not FrmShown Then Exit Sub

        Try

            Dim K As Integer = Me.ContributionsDataGridView.Rows.Count - 1
            Dim Ks As Integer = 0
            Dim isTransferred As Boolean = False

            Do While Ks < K
                Dim mItemID As Integer = 0
                Dim mAmount As Integer = 0
                Dim mFundAccountID As Integer = 0
                Dim mIncomeAccounID As Integer = 0

                ' isTransferred = Me.ContributionsDataGridView(Me.dgvisTransferred.DisplayIndex, Ks).Value

                If isTransferred Then
                    Ks += 1
                    Continue Do
                End If


                Dim isAccFound As Boolean = False
                mItemID = Me.ContributionsDataGridView(Me.dgvItemsID.DisplayIndex, Ks).Value 'Item posted

                Dim PVIDs As String = GetFieldVal("Accounts", "AccountID", "ItemID = " & mItemID, "AccountID > 0", ) 'FundAccountID' So an account has to be linked to an ite
                If Not String.IsNullOrEmpty(PVIDs) Then
                    mFundAccountID = CInt(PVIDs)
                End If

                '
                Dim PVIDk As String = GetFieldVal("Items", "IncAcID", "ItemID = " & mItemID, "ItemID > 0", ) 'Income ID
                If Not String.IsNullOrEmpty(PVIDk) Then
                    mIncomeAccounID = CInt(PVIDk)
                End If


                mAmount = Me.ContributionsDataGridView(Me.dgvAmount.DisplayIndex, Ks).Value

                If mFundAccountID = 0 Then mFundAccountID = 3 ' General Retained Funds

                If mFundAccountID > 0 And mAmount > 0 Then


                    suppID = 0
                    jNo = "ContraEntry "
                    ttpID = 27
                    tblID = 0 'Company
                    actID = mIncomeAccounID
                    ActivityID = 1

                    nameID = 519 ' General Church

                    address = ""
                    memo = "Funds Collections from Tithes & Offerings"
                    desc = memo

                    tblName = "Company"

                    ItmactID = mIncomeAccounID 'Ministry Expense

                    cusMsg = "Funds Collections from Tithes & Offerings"
                    quan = 1
                    custID = 519

                    rate = mAmount
                    amt = mAmount
                    tAmt = amt
                    amtdue = 0.0

                    paid = False
                    'ExchRate = ExRate
                    'Curr = FCurrencyID
                    dtd = Me.EndDateDateTimePicker.Value.Date
                    active = True


                    'check not to post journal if Pay groupbox is disabled

                    Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

                    If con.State = ConnectionState.Open Then con.Close()
                    myJID = GetMyTableNewID("JournalID", "Journal")
                    If con.State = ConnectionState.Open Then con.Close()

                    jNo = TransactionSerialGen(myJID, 27)
                    jBSID = 0
                    jPLID = 0
                    InvNo = jNo

                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, ItmactID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


                    ''Save Details
                    'SaveJournalBS(isNew, 0, myJID, mItemID, desc, 1, rate, amt, taxID, taxAmt, mIncomeAccounID, 2, False, dtd, ttpID)

                    'If con.State = ConnectionState.Open Then con.Close()
                    'jBSID = GetMyTableNewID("JournalBSID", "JournalBS")
                    'If con.State = ConnectionState.Open Then con.Close()


                    'Cr Bank
                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mFundAccountID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                    '7: Salary Expense account
                    'Save Details
                    'Dr Ministry Expense
                    'Ministry/Activity Posting




                    If con.State = ConnectionState.Open Then con.Close()

                    'Reset the Activity
                    '  If Approved = True Then
                    Dim NewCon1 As New OleDbConnection(GetConString)
                    If NewCon1.State = ConnectionState.Closed Then NewCon1.Open()
                    Dim Jrows As New OleDbCommand
                    Dim Jstr As String = "UPDATE Journal SET isTransferred = True WHERE (JournalID IN " & myJournalIDs & ")"
                    Jrows.CommandText = Jstr
                    Jrows.Connection = NewCon1
                    Dim kst As Integer = Jrows.ExecuteNonQuery()
                    If NewCon1.State = ConnectionState.Open Then NewCon1.Close()

                    'Get all the Journals Related to the respective Item from the BS for the Selected Dates

                    'Dim cContr As Double = 0.0
                    'cContr = CDec(Me.DisbursedTextBox.Text) + CDec(Me.AmountTextBox.Text)

                    'Dim NewCon As New OleDbConnection(GetConString)
                    'If NewCon.State = ConnectionState.Closed Then NewCon.Open()
                    'Dim EditRows As New OleDbCommand("UPDATE Activity SET FundsAllocated = " & True & _
                    '                                     ", MemberContAllocated = " & MemberCont & _
                    '                                     ", ChurchContAllocated = " & ChurchCont & _
                    '                                    ", TotalDisbursed = " & cContr & _
                    '                                    ", StaffID = " & LoginStaffID & _
                    '                                     " WHERE (ActivityID = " & ActivityID & ")", NewCon)

                    'EditRows.ExecuteNonQuery()
                    'If NewCon.State = ConnectionState.Open Then NewCon.Close()
                End If



                Ks += 1
            Loop
            If con.State = ConnectionState.Open Then con.Close()
            MainMDI.StatusLabel.Text = "Transactions Successfully moved"


            Dim rslt As DialogResult
            rslt = MessageBox.Show("Transactions Successfully Updated. Do you want to Approve to another Transaction? ", "Fund Movement to Restricted Funds Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If rslt = Windows.Forms.DialogResult.No Then
                Me.Close()

            Else
                Me.Close()

                'Call LoadFormsApp()
                'Call GetSerialNo()
                'Call Naming()
            End If


        Catch ex As Exception

            MessageBox.Show("Error occurred while doing the Fund Transfers of the selected Fund Movement to Restricted Funds Approval!  " & vbCrLf & _
                                ex.ToString(), "Fund Movement to Restricted Funds Approval")
            MainMDI.StatusLabel.Text = "Fund Movement to Restricted Funds Approval!"


        End Try


    End Sub


    Public Function GetARAPID(ByVal MyID As Integer, ByVal isLandLord As Boolean)

        Dim IDs As String = ""
        Dim ID As Integer = 0
        Dim Count As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand
        Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
        Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date
        Dim DateStr As String = "Dated >= #" & StartDate & "# And Dated <= #" & EndDate & "#"

        If isLandLord Then
            mySQLString = "SELECT AccountID FROM Accounts WHERE AccountTypeID IN (1, 7, 8, 5)"
        Else
            mySQLString = "SELECT AccountID FROM Accounts WHERE AccountTypeID = " & MyID
        End If
        Rows.CommandText = mySQLString
        Rows.Connection = con
        dr = Rows.ExecuteReader()
        Do While dr.Read()
            ID = 0
            If Not dr("AccountID") Is DBNull.Value Then ID = dr("AccountID")
            If Count = 0 Then
                IDs = "(" & ID
            Else
                IDs = IDs & ", " & ID
            End If

            Count += 1
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        If Count = 0 Then IDs = "(" & 0 & ")" Else IDs = IDs & ")"

        Return IDs

        If con.State = ConnectionState.Open Then con.Close()

    End Function



    Private Sub ProcessTransfers()
        ' Implement your actual transfer processing logic here
        For Each row As DataGridViewRow In TransfersDataGridView.Rows
            Dim chkSelect As DataGridViewCheckBoxCell = TryCast(row.Cells("dgvSelects"), DataGridViewCheckBoxCell)

            If chkSelect IsNot Nothing AndAlso Convert.ToBoolean(chkSelect.Value) Then
                ' Get transfer details
                Dim fromAccountID As Integer = Convert.ToInt32(row.Cells("dgvFromAccountID").Value)
                Dim toAccountID As Integer = Convert.ToInt32(row.Cells("dgvToAccount").Value)
                Dim amount As Decimal = Convert.ToDecimal(row.Cells("dgvAmtToTransfer").Value)

                ' TODO: Add your database transfer logic here
                ' Example: TransferFunds(fromAccountID, toAccountID, amount)

                ' Mark as processed (optional)
                chkSelect.Value = False
            End If
        Next

        MessageBox.Show("Funds transfer completed successfully.", "Completed", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub PostRemittances()
        ' Implement your actual transfer processing logic here
        For Each row As DataGridViewRow In TransfersDataGridView.Rows
            Dim chkSelect As DataGridViewCheckBoxCell = TryCast(row.Cells("dgvSelects"), DataGridViewCheckBoxCell)

            If chkSelect IsNot Nothing AndAlso Convert.ToBoolean(chkSelect.Value) Then
                ' Get transfer details
                Dim fromAccountID As Integer = Convert.ToInt32(row.Cells("dgvRemittAccountID").Value)
                Dim toAccountID As Integer = Convert.ToInt32(row.Cells("dgvChurchConferenceAPID").Value)
                Dim amount As Decimal = Convert.ToDecimal(row.Cells("dgvAmountToRemmit").Value)

                ' TODO: Add your database transfer logic here
                ' Example: TransferFunds(fromAccountID, toAccountID, amount)

                ' Mark as processed (optional)
                chkSelect.Value = False
            End If
        Next

        MessageBox.Show("Funds transfer completed successfully.", "Completed", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    Private Sub PostSelectedTransfersButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PostSelectedTransfersButton.Click
        If Not FrmShown Then Exit Sub

        Try
            Dim transferDetails As New StringBuilder()
            Dim totalAmount As Decimal = 0
            Dim hasSelectedTransfers As Boolean = False

            '' Loop through all rows in the grid
            'For Each row As DataGridViewRow In TransfersDataGridView.Rows
            '    ' Check if checkbox is ticked
            '    Dim chkSelect As DataGridViewCheckBoxCell = TryCast(row.Cells("dgvSelects"), DataGridViewCheckBoxCell)

            '    If chkSelect IsNot Nothing AndAlso Convert.ToBoolean(chkSelect.Value) Then
            '        hasSelectedTransfers = True

            '        ' Get transfer details
            '        Dim fromAccount As String = row.Cells("dgvFromAccountName").Value.ToString()
            '        Dim toAccounts As String = row.Cells("dgvToAccount").Value.ToString()

            '        Dim toAccount As String = GetFieldVal("Accounts", "Account", "AccountID = " & toAccounts)

            '        Dim amount As Decimal = Convert.ToDecimal(row.Cells("dgvAmtToTransfer").Value)

            '        ' Add to summary
            '        transferDetails.AppendLine(String.Format("- Transfer {0:C} from {1} to {2}", amount, fromAccount, toAccount))
            '        totalAmount += amount
            '    End If
            'Next

            For Each row As DataGridViewRow In TransfersDataGridView.Rows
                ' Check if checkbox is ticked
                Dim chkSelect As DataGridViewCheckBoxCell = TryCast(row.Cells("dgvSelects"), DataGridViewCheckBoxCell)

                If chkSelect IsNot Nothing AndAlso Convert.ToBoolean(chkSelect.Value) Then
                    hasSelectedTransfers = True

                    ' Get transfer details
                    Dim fromAccount As String = row.Cells("dgvFromAccountName").Value.ToString()
                    Dim toAccounts As String = row.Cells("dgvToAccount").Value.ToString()
                    Dim amount As Decimal = Convert.ToDecimal(row.Cells("dgvAmtToTransfer").Value)
                    Dim toAccount As String = GetFieldVal("Accounts", "Account", "AccountID = " & toAccounts)

                    ' Add to summary with spacing and Kshs format
                    transferDetails.AppendLine()
                    transferDetails.AppendLine(String.Format("  Transfer Kshs {0:N2} from {1} to {2}", amount, fromAccount, toAccount))
                    transferDetails.AppendLine() ' Adds extra blank line after each transfer
                    totalAmount += amount
                End If
            Next

            ' Then in your confirmation message:
            Dim confirmationMessage As New StringBuilder()
            confirmationMessage.AppendLine("YOU ARE ABOUT TO TRANSFER THESE FUNDS:")
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine()
            confirmationMessage.Append(transferDetails.ToString())
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine(String.Format("TOTAL AMOUNT: Kshs {0:N2}", totalAmount))
            confirmationMessage.AppendLine()
            confirmationMessage.AppendLine("THIS PROCESS IS IRREVERSIBLE.")
            confirmationMessage.AppendLine("CONFIRM TO PROCEED OR EXIT IF NOT SURE.")
            confirmationMessage.AppendLine("------------------------------------")
            ' Check if any transfers were selected
            If Not hasSelectedTransfers Then
                MessageBox.Show("Please select at least one transfer to proceed.", "No Transfers Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Show confirmation dialog
            Dim result As DialogResult = MessageBox.Show(
                confirmationMessage.ToString(),
                "Confirm Funds Transfer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)

            If result = DialogResult.Yes Then
                ' User confirmed - proceed with transfers
                '  ProcessTransfers()
            Else
                Exit Sub
                MessageBox.Show("Transfer cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            Dim K As Integer = Me.TransfersDataGridView.Rows.Count - 1
            Dim Ks As Integer = 0

            Do While Ks < K

                Dim isSelected As Boolean = False
                isSelected = Me.TransfersDataGridView(Me.dgvSelects.DisplayIndex, Ks).Value


                Dim mItemID As Integer = 0
                Dim mAmount As Double = 0
                Dim mFromAccountID As Integer = 0
                Dim mToAccountID As Integer = 0
                Dim FrmAccountName As String = ""

                mFromAccountID = Me.TransfersDataGridView(Me.dgvFromAccountID.DisplayIndex, Ks).Value
                mToAccountID = Me.TransfersDataGridView(Me.dgvToAccount.DisplayIndex, Ks).Value

                FrmAccountName = Me.TransfersDataGridView(Me.dgvFromAccountName.DisplayIndex, Ks).Value

                'Dim PVIDs As String = GetFieldVal("Accounts", "ItemID", "AccountID = " & mToAccountID, "AccountID > 0", )
                'If Not String.IsNullOrEmpty(PVIDs) Then
                '    mItemID = CInt(PVIDs)
                'End If

                'Dim PVIDk As String = GetFieldVal("Items", "IncAcID", "ItemID = " & mItemID, "ItemID > 0", )
                'If Not String.IsNullOrEmpty(PVIDk) Then
                '    mIncomeAccounID = CInt(PVIDk)
                'End If
                mAmount = Me.TransfersDataGridView(Me.dgvAmtToTransfer.DisplayIndex, Ks).Value

                If mAmount > 0 And isSelected Then


                    suppID = 0
                    jNo = "Internal Fund Transfers "
                    ttpID = 29
                    tblID = 0 'Company
                    actID = mFromAccountID
                    ActivityID = 1

                    nameID = 519 ' General Church
                    custID = nameID
                    address = ""
                    memo = "Internal Fund Transfers from " & FrmAccountName
                    desc = memo

                    tblName = "Company"

                    ItmactID = mToAccountID 'Ministry Expense

                    cusMsg = desc
                    quan = 1


                    rate = mAmount
                    amt = mAmount
                    tAmt = amt
                    amtdue = 0.0

                    paid = False
                    'ExchRate = ExRate
                    'Curr = FCurrencyID
                    dtd = Me.EndDateDateTimePicker.Value.Date
                    active = True


                    'check not to post journal if Pay groupbox is disabled

                    Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

                    If con.State = ConnectionState.Open Then con.Close()
                    myJID = GetMyTableNewID("JournalID", "Journal")
                    If con.State = ConnectionState.Open Then con.Close()

                    jNo = TransactionSerialGen(myJID, 29)
                    jBSID = 0
                    jPLID = 0
                    InvNo = jNo




                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mFromAccountID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


                    '  SaveJournalBS(isNew, 0, myJID, mItemID, desc, 1, rate, amt, taxID, taxAmt, mIncomeAccounID, 2, False, dtd, ttpID)

                    'Cr Bank
                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mToAccountID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                    '7: Salary Expense account
                    'Save Details
                    'Dr Ministry Expense
                    'Ministry/Activity Posting
                    'Save Details

                    If con.State = ConnectionState.Open Then con.Close()
                    jBSID = GetMyTableNewID("JournalBSID", "JournalBS")
                    If con.State = ConnectionState.Open Then con.Close()



                    If con.State = ConnectionState.Open Then con.Close()

                    ''Reset the Activity
                    ''  If Approved = True Then
                    'Dim NewCon1 As New OleDbConnection(GetConString)
                    'If NewCon1.State = ConnectionState.Closed Then NewCon1.Open()
                    'Dim Jrows As New OleDbCommand
                    'Dim Jstr As String = "UPDATE Journal SET isTransferred = True WHERE (JournalID IN " & myJournalIDs & ")"
                    'Jrows.CommandText = Jstr
                    'Jrows.Connection = NewCon1
                    'Dim kst As Integer = Jrows.ExecuteNonQuery()
                    'If NewCon1.State = ConnectionState.Open Then NewCon1.Close()

                    'Get all the Journals Related to the respective Item from the BS for the Selected Dates

                End If



                Ks += 1
            Loop
            If con.State = ConnectionState.Open Then con.Close()
            MainMDI.StatusLabel.Text = "Transactions Successfully moved"


            Dim rslt As DialogResult
            rslt = MessageBox.Show("Transactions Successfully Updated. Do you want to do another Internal Fund Transfer? ", "Internal Fund Transfers", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If rslt = Windows.Forms.DialogResult.No Then
                Me.Close()
            Else
                Me.Close()

                'Call LoadFormsApp()
                'Call GetSerialNo()
                'Call Naming()
            End If


        Catch ex As Exception

            MessageBox.Show("Error occurred while doing the Internal Fund Transfers!  " & vbCrLf & _
                                ex.ToString(), "Fund Movement to Restricted Funds Approval")
            MainMDI.StatusLabel.Text = "Fund Movement to Restricted Funds Approval!"


        End Try
    End Sub

    Private Sub PostRemittance()
        If Not FrmShown Then Exit Sub

        Try
            Dim transferDetails As New StringBuilder()
            Dim totalAmount As Decimal = 0
            Dim hasSelectedTransfers As Boolean = False


            For Each row As DataGridViewRow In FundRemmittanceDataGridView.Rows
                ' Check if checkbox is ticked
                Dim chkSelect As DataGridViewCheckBoxCell = TryCast(row.Cells("dgvSels"), DataGridViewCheckBoxCell)

                If chkSelect IsNot Nothing AndAlso Convert.ToBoolean(chkSelect.Value) Then
                    hasSelectedTransfers = True

                    ' Get transfer details
                    Dim fromAccount As String = row.Cells("dgvAccountRemittFrom").Value.ToString()
                    Dim toAccount As String = row.Cells("dgvChurchConferencePayable").Value.ToString()
                    Dim amount As Decimal = Convert.ToDecimal(row.Cells("dgvAmountToRemmit").Value)
                    ' Dim toAccount As String = GetFieldVal("Accounts", "Account", "AccountID = " & toAccounts)

                    ' Add to summary with spacing and Kshs format
                    transferDetails.AppendLine()
                    transferDetails.AppendLine(String.Format("  Remitt Kshs {0:N2} from {1} to {2}", amount, fromAccount, toAccount))
                    transferDetails.AppendLine() ' Adds extra blank line after each transfer
                    totalAmount += amount
                End If
            Next

            ' Then in your confirmation message:
            Dim confirmationMessage As New StringBuilder()
            confirmationMessage.AppendLine("YOU ARE ABOUT TO REMITT THESE FUNDS:")
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine()
            confirmationMessage.Append(transferDetails.ToString())
            confirmationMessage.AppendLine("------------------------------------")
            confirmationMessage.AppendLine(String.Format("TOTAL AMOUNT: Kshs {0:N2}", totalAmount))
            confirmationMessage.AppendLine()
            confirmationMessage.AppendLine("THIS PROCESS IS IRREVERSIBLE.")
            confirmationMessage.AppendLine("CONFIRM TO PROCEED OR EXIT IF NOT SURE.")
            confirmationMessage.AppendLine("------------------------------------")
            ' Check if any transfers were selected
            If Not hasSelectedTransfers Then
                MessageBox.Show("Please select at least one fund account to proceed.", "No Remittance Account Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Show confirmation dialog
            Dim result As DialogResult = MessageBox.Show(
                confirmationMessage.ToString(),
                "Confirm Funds Remittance",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2)

            If result = DialogResult.Yes Then
                ' User confirmed - proceed with transfers
                ' ProcessTransfers()
            Else
                MessageBox.Show("Remittance cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub

            End If
            Dim K As Integer = Me.FundRemmittanceDataGridView.Rows.Count - 1
            Dim Ks As Integer = 0

            FormatMe(Me.AmountTextBox)
            FormatMe(Me.BalanceTextBox)

            If Me.AccountsComboBox.SelectedIndex = -1 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Select Bank Account"
                Me.AccountsComboBox.Focus()
                Exit Sub
            End If

            'If Me.PayeeComboBox.SelectedIndex = -1 Then
            '    System.Console.Beep()
            '    MainMDI.StatusLabel.Text = "Select Payee (Member)"
            '    Me.PayeeComboBox.Focus()
            '    Exit Sub
            'End If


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

            pymthID = GetCurrentPymtMethodID()
            Dim mToAccountID As Integer = 0

            Do While Ks < K

                Dim isSelected As Boolean = False
                isSelected = Me.FundRemmittanceDataGridView(Me.dgvSels.DisplayIndex, Ks).Value


                Dim mItemID As Integer = 0
                Dim mAmount As Double = 0
                Dim mFromAccountID As Integer = 0
                Dim AccounNae As String = ""

                mFromAccountID = Me.FundRemmittanceDataGridView(Me.dgvRemittAccountID.DisplayIndex, Ks).Value
                mToAccountID = Me.FundRemmittanceDataGridView(Me.dgvChurchConferenceAPID.DisplayIndex, Ks).Value

                Dim PVIDs As String = GetFieldVal("Accounts", "Account", "AccountID = " & mFromAccountID, "AccountID > 0", )
                If Not String.IsNullOrEmpty(PVIDs) Then
                    AccounNae = CStr(PVIDs)
                End If

                'Dim PVIDk As String = GetFieldVal("Items", "IncAcID", "ItemID = " & mItemID, "ItemID > 0", )
                'If Not String.IsNullOrEmpty(PVIDk) Then
                '    mIncomeAccounID = CInt(PVIDk)
                'End If
                mAmount = Me.FundRemmittanceDataGridView(Me.dgvAmountToRemmit.DisplayIndex, Ks).Value

                clsID = mFromAccountID

                If mAmount > 0 And isSelected Then


                    suppID = GetCurrentSupplierID()
                    jNo = "REM "
                    ttpID = 30
                    tblID = 0 'Company
                    actID = mFromAccountID
                    ActivityID = 1

                    nameID = suppID ' General Church
                    custID = 0
                    address = ""
                    cusMsg = "Conference Fund Remittance of " & AccounNae & " on " & Me.EndDateDateTimePicker.Text
                    memo = cusMsg
                    desc = memo

                    tblName = "Company"

                    ItmactID = mToAccountID 'Ministry Expense

                    cusMsg = "Conference Fund Remittance of " & AccounNae & " on " & Me.EndDateDateTimePicker.Text
                    quan = 1


                    rate = mAmount
                    amt = mAmount
                    tAmt = amt
                    amtdue = 0.0

                    paid = False
                    'ExchRate = ExRate
                    'Curr = FCurrencyID
                    dtd = Me.DialogJournalDatedDateTimePicker.Value.Date
                    active = True


                    'check not to post journal if Pay groupbox is disabled

                    Call SaveJournal(isNew, 0, dtd, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

                    If con.State = ConnectionState.Open Then con.Close()
                    myJID = GetMyTableNewID("JournalID", "Journal")
                    If con.State = ConnectionState.Open Then con.Close()

                    jNo = TransactionSerialGen(myJID, 30)
                    jBSID = 0
                    jPLID = 0
                    InvNo = jNo

                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mFromAccountID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


                    'Subscriptions

                    Call SaveJournalPL(isNew, 0, myJID, AccounNae & " - Subscriptions & ENF Payments (Conference)", tAmt, taxID, taxAmt, 61, 1, False, ttpID, 1)

                    'SaveJournalPL
                    'Cr Bank
                    Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mToAccountID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                    '7: Salary Expense account
                    'Save Details
                    'Dr Ministry Expense
                    'Ministry/Activity Posting
                    'Save Details


                    If con.State = ConnectionState.Open Then con.Close()


                End If



                Ks += 1
            Loop
            If con.State = ConnectionState.Open Then con.Close()

            MainMDI.StatusLabel.Text = "Transactions Successfully moved"

            'Now affect the bank
            custID = 0
            suppID = 0
            jNo = "REM "
            ttpID = 10
            tblID = 0 'Company
            actID = GetCurrentAccountID()
            ActivityID = 1

            nameID = custID
            cusMsg = "Conference Fund Remittance on " & Me.EndDateDateTimePicker.Text
            cusMsg = Me.DialogJournalMemoTextBox.Text


            address = ""
            memo = "Conference Fund Remittance on " & Me.EndDateDateTimePicker.Text
            memo = cusMsg

            desc = memo

            tblName = "Company"

            ItmactID = 52 'Ministry Expense

            cusMsg = memo
            quan = 1


            rate = CDec(Me.AmountTextBox.Text)
            amt = CDec(Me.AmountTextBox.Text)
            tAmt = amt
            amtdue = 0.0

            paid = False
            'ExchRate = ExRate
            'Curr = FCurrencyID
            dtd = Me.DialogJournalDatedDateTimePicker.Value.Date

            active = True
            ConvJID = myJID
            'check not to post journal if Pay groupbox is disabled

            Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

            If con.State = ConnectionState.Open Then con.Close()
            myJID = GetMyTableNewID("JournalID", "Journal")
            If con.State = ConnectionState.Open Then con.Close()

            jNo = TransactionSerialGen(myJID, 10)
            jBSID = 0
            jPLID = 0
            InvNo = jNo

            'Cr Bank
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

            ' draw liabili
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mToAccountID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


            If con.State = ConnectionState.Open Then con.Close()

            Dim PrevAmt As Decimal = CDec(Me.PreviousOverAmountTextBox.Text)

            If PrevAmt <> 0 Then

                Dim rslt2 As DialogResult
                rslt2 = MessageBox.Show("Transactions Successfully Remitted. A previous amount has been indicated to be replenished ", "A Replenished Conference Fund Remittance", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If rslt2 = Windows.Forms.DialogResult.No Then

                Else
                    'Post here

                    rate = CDec(Me.PreviousOverAmountTextBox.Text)
                    amt = CDec(Me.PreviousOverAmountTextBox.Text)
                    tAmt = amt
                    amtpd = tAmt
                    memo = memo & " Replenishment"
                    cusMsg = memo

                    Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

                    If con.State = ConnectionState.Open Then con.Close()
                    myJID = GetMyTableNewID("JournalID", "Journal")
                    If con.State = ConnectionState.Open Then con.Close()

                    jNo = TransactionSerialGen(myJID, 10)
                    jBSID = 0
                    jPLID = 0
                    InvNo = jNo

                    If PrevAmt < 0 Then 'We paid less last time

                        'Cr Bank
                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                        ' draw liabili
                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mToAccountID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


                    Else
                        'Cr Bank
                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                        ' draw liabili
                        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, mToAccountID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

                    End If


                    If con.State = ConnectionState.Open Then con.Close()


                End If


            End If



            Dim rslt As DialogResult
            rslt = MessageBox.Show("Transactions Successfully Remitted. Do you want to do another Conference Remittance? ", "Conference Fund Remittance", MessageBoxButtons.YesNo, MessageBoxIcon.Question)




            If rslt = Windows.Forms.DialogResult.No Then
                Me.Close()
            Else
                Me.Close()

            End If


        Catch ex As Exception

            MessageBox.Show("Error occurred while doing the Fund Remittance!  " & vbCrLf & _
                                ex.ToString(), "Fund Movement to Restricted Funds Approval")
            MainMDI.StatusLabel.Text = "Fund Movement to Restricted Funds Approval!"


        End Try
    End Sub

    Private Sub PostBankRemittance()

    End Sub
    Private Sub FundTransfersRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FundTransfersRadioButton.CheckedChanged
        If FrmShown Then

            If Me.FundTransfersRadioButton.Checked Then
                MyTabControl.SelectedTab = MyTabControl.TabPages(3)

                Call FillOthers()

            Else

                MyTabControl.SelectedTab = MyTabControl.TabPages(7)

                Call FillFundRemmittances()

            End If
        End If
    End Sub

    Private Sub InternalFundTransfersDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub

    Private Sub TransfersDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TransfersDataGridView.CellContentClick

    End Sub

    Private Sub FundRemmittanceRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FundRemmittanceRadioButton.CheckedChanged

    End Sub

    Private Sub RemittButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RemittButton.Click

        If Me.FundRemmittanceRadioButton.Checked Then Call PostRemittance()

    End Sub

    Private Sub StartDateDateTimePicker_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.Leave
        If FrmShown Then
            If Me.CollectionsCheckBox.Checked Then
                Me.EndDateDateTimePicker.Value = Me.StartDateDateTimePicker.Value
            End If

        End If
    End Sub

    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

    End Sub

    Private Sub EndDateDateTimePicker_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.Leave
        If FrmShown Then
            If Me.CollectionsCheckBox.Checked Then
                Me.EndDateDateTimePicker.Value = Me.StartDateDateTimePicker.Value
            End If

        End If

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

    End Sub

    Private Sub PymtMethodIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PymtMethodIDComboBox.SelectedIndexChanged
        If FrmShown And Not FrmClosing Then
            Dim ID As Integer = 0
            If Me.PymtMethodIDComboBox.SelectedIndex > -1 And Me.PymtMethodIDComboBox.SelectedIndex < Pymtcount Then
                ID = GetCurrentPymtMethodID()
            End If

            If ID = 1 Then 'cCash
                'Me.DialogJournalChequeNoTextBox.Visible = False
                'Me.DialogJournalChequeNoLabel.Visible = False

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

    Private Function DateValidate() As Boolean


        If Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"

        Else
            DateValidate = True
        End If


    End Function

    Private Sub LoadReportsMonthly()

        If DateValidate() = True Then

            Dim selectedDate As DateTime = StartDateDateTimePicker.Value
            Dim monthYear As String = selectedDate.ToString("MMMM, yyyy")

            'MessageBox.Show(monthYear)

            rptStartDate = Me.StartDateDateTimePicker.Value.Date
            rptEndDate = Me.EndDateDateTimePicker.Value.Date
            rptStartDate = Me.StartDateDateTimePicker.Value.Date
            rptEndDate = Me.EndDateDateTimePicker.Value.Date

            'VBReport
            MyStartDate = Me.StartDateDateTimePicker.Value.Date
            MyEndDate = Me.EndDateDateTimePicker.Value.Date

            rptDateSelectRlt = 1


            'Load the Report now
            Cursor = Cursors.WaitCursor

            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
            Me.ActivityContributionsQueryTableAdapter.Fill(Me.MyDataSet.ActivityContributionsQuery)

            Dim mySD As Date = Me.StartDateDateTimePicker.Value.Date
            Dim myED As Date = Me.EndDateDateTimePicker.Value.Date
            Dim myDa As String = CDate(mySD).ToString(" dd-MMM-yyyy ")
            Dim myEDa As String = CDate(myED).ToString("dd-MMM-yyyy")


            'Declare the Report Document to bind the Embedded Report
            'Dim cryRpt As New crMy_PnLSingle
            Dim cryRpt As New MonthlyOfferingSummary
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("StartDate", rptStartDate)
            cryRpt.SetParameterValue("EndDate", rptEndDate)
            cryRpt.SetParameterValue("MyNames", monthYear)

            'Set the parameter fields collection into the ReportViewer
            Me.CrystalReportViewer1.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            If cryRpt.HasRecords = True Then

                Me.Text = "Statement of Financial Activities"
                CrystalReportViewer1.Show()
                CrystalReportViewer1.ReportSource = cryRpt
                ' Assign to CrystalReportViewer
                CrystalReportViewer1.Refresh()

                MainMDI.StatusLabel.Text = "Statement of Financial Activities from " & CDate(rptStartDate).ToString(" dd-MMM-yyyy ") & " to " & CDate(rptEndDate).ToString(" dd-MMM -yyyy ")

                Me.Show()

            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If


            Cursor = Cursors.Default
        Else
            'Hide the Report
            Me.Text = "Statement of Financial Activities"
            crViewer.Hide()

        End If
    End Sub

    Private Sub CreateProfessionalMultiBarGraph(ByVal dt As DataTable, ByVal columnNames As List(Of String))
        chartData.Series.Clear()
        chartData.Annotations.Clear()

        ' Use bold, flat, dark colors
        Dim colors As Color() = {
            Color.DarkBlue, Color.MediumSeaGreen, Color.Crimson,
            Color.OrangeRed, Color.Gold, Color.DarkGoldenrod,
            Color.DarkRed, Color.RoyalBlue, Color.Teal,
            Color.Firebrick, Color.DarkGreen, Color.DarkCyan
        }

        ' Create one series per column (fund group)
        For i As Integer = 0 To columnNames.Count - 1
            Dim colName As String = columnNames(i)
            If Not dt.Columns.Contains(colName) Then Continue For

            Dim series As New Series(colName)
            With series
                .ChartType = SeriesChartType.Column
                .Color = colors(i Mod colors.Length)
                .IsValueShownAsLabel = True
                .LabelFormat = "#,##0.00"
                .LabelForeColor = Color.Black
                .Font = New Drawing.Font("Segoe UI", 14, FontStyle.Bold)
                .CustomProperties = "DrawingStyle=Default, PointWidth=0.8" ' Flat bar
            End With

            ' Add each point
            For Each row As DataRow In dt.Rows
                Dim period As String = row("Period").ToString()
                If period.ToLower().Contains("total") Then Continue For

                Dim yValue As Double
                If Double.TryParse(row(colName).ToString(), yValue) Then
                    Dim ptIndex As Integer = series.Points.AddXY(period, yValue)
                    series.Points(ptIndex).ToolTip = String.Format("{0}: {1} = {2:#,##0.00}", period, colName, yValue)
                Else
                    series.Points.AddXY(period, 0)
                End If
            Next

            chartData.Series.Add(series)
        Next

        ' --- Chart Area Styling ---
        With chartData.ChartAreas(0)
            .AxisX.Title = "Period"
            .AxisX.TitleFont = New Drawing.Font("Segoe UI", 16, FontStyle.Bold)
            .AxisX.LabelStyle.Angle = -45
            .AxisX.LabelStyle.Font = New Drawing.Font("Segoe UI", 14, FontStyle.Bold)
            .AxisX.MajorGrid.Enabled = False

            .AxisY.Title = "Amount"
            .AxisY.TitleFont = New Drawing.Font("Segoe UI", 16, FontStyle.Bold)
            .AxisY.LabelStyle.Format = "#,##0.00"
            .AxisY.LabelStyle.Font = New Drawing.Font("Segoe UI", 14, FontStyle.Bold)
            .AxisY.MajorGrid.LineColor = Color.LightGray
            .AxisY.IsStartedFromZero = True

            .BackColor = Color.White
            .ShadowOffset = 0
            .Area3DStyle.Enable3D = False
        End With

        ' --- Legend ---
        With chartData.Legends(0)
            .Docking = Docking.Bottom
            .Alignment = StringAlignment.Center
            .Font = New Drawing.Font("Segoe UI", 14, FontStyle.Bold)
            .BackColor = Color.White
            .BorderColor = Color.LightGray
        End With

        ' --- Title (uses textbox value now) ---
        chartData.Titles.Clear()
        Dim chartTitleText As String = "Fund Types Comparison"
        If Not String.IsNullOrWhiteSpace(ReportTitleTextBox.Text) Then
            chartTitleText = ReportTitleTextBox.Text
        End If
        Dim chartTitle As New Title(chartTitleText, Docking.Top, New Drawing.Font("Segoe UI", 18, FontStyle.Bold), Color.Black)
        chartData.Titles.Add(chartTitle)

        ' Fill the available space on the form/control
        chartData.Dock = DockStyle.Fill

        ' Optional: Hover effects
        AddBarHoverEffects()

        ' Ask user to save to PDF
        Using saveDialog As New SaveFileDialog()
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
            saveDialog.Title = "Save Chart as PDF"
            saveDialog.FileName = String.Format("Analysis_Trend_{0:yyyyMMdd}.pdf", DateTime.Now)
            saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

            If saveDialog.ShowDialog() = DialogResult.OK Then
                ' Enlarge for clearer PDF output
                Dim originalSize As Size = chartData.Size
                chartData.Size = New Size(1600, 1200) ' Full-page size

                ' Export
                ExportChartToPDF(saveDialog.FileName)

                ' Restore original size
                chartData.Size = originalSize

                MessageBox.Show("Chart saved to: " & saveDialog.FileName, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub


    Private Sub AddBarHoverEffects()
        AddHandler chartData.MouseMove, AddressOf Chart_MouseMoveForBars
    End Sub

    Private Sub Chart_MouseMoveForBars(ByVal sender As Object, ByVal e As MouseEventArgs)
        ' Store original colors if needed (declare at class level)
        If _originalColors Is Nothing Then
            _originalColors = New Dictionary(Of String, Color)
            For Each s As Series In chartData.Series
                _originalColors.Add(s.Name, s.Color)
            Next
        End If

        Dim hitTest As HitTestResult = chartData.HitTest(e.X, e.Y)

        ' Reset all series
        For Each s As Series In chartData.Series
            s.Color = _originalColors(s.Name)
            s.BorderWidth = 1
        Next

        ' Highlight hovered
        If hitTest.ChartElementType = ChartElementType.LegendItem AndAlso
           hitTest.Series IsNot Nothing Then
            With hitTest.Series
                .Color = Color.FromArgb(200, .Color)
                .BorderWidth = 3
                .BorderColor = Color.Black
            End With
        End If

        chartData.Invalidate()
    End Sub


    Private Sub GeneratePieChartAndExportToPDF(ByVal dt As DataTable)
        Try
            ' === Step 1: Prompt user to save PDF ===
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Title = "Save Pie Chart as PDF"
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
            saveDialog.FileName = "PieChart_" & Now.ToString("yyyyMMdd_HHmmss") & ".pdf"

            If saveDialog.ShowDialog() <> DialogResult.OK Then Exit Sub
            Dim pdfPath As String = saveDialog.FileName

            ' === Step 2: Create Chart ===
            Dim pieChart As New Chart()
            pieChart.Width = 800
            pieChart.Height = 600

            ' Create chart area
            Dim chartArea As New ChartArea("PieArea")
            pieChart.ChartAreas.Add(chartArea)

            ' Create series
            Dim series As New Series("Funds")
            series.ChartType = SeriesChartType.Pie
            series.IsValueShownAsLabel = True
            pieChart.Series.Add(series)

            ' === Step 3: Add data from dt (skip GrandTotal row) ===
            For i As Integer = 0 To dt.Rows.Count - 2
                Dim label As String = dt.Rows(i)("Period").ToString()
                Dim totalValue As Decimal
                Decimal.TryParse(dt.Rows(i)("TOTAL").ToString(), totalValue)
                series.Points.AddXY(label, totalValue)
            Next

            ' === Step 4: Save chart as image ===
            Dim tempImagePath As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".png")
            pieChart.SaveImage(tempImagePath, ChartImageFormat.Png)

            ' === Step 5: Export to PDF ===
            Using fs As New FileStream(pdfPath, FileMode.Create)
                Using doc As New Document(PageSize.A4.Rotate(), 20, 20, 20, 20)
                    PdfWriter.GetInstance(doc, fs)
                    doc.Open()

                    Dim chartImg As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(tempImagePath)
                    chartImg.ScaleToFit(doc.PageSize.Width - 40, doc.PageSize.Height - 40)
                    chartImg.Alignment = Element.ALIGN_CENTER
                    doc.Add(chartImg)

                    doc.Close()
                End Using
            End Using

            ' === Step 6: Clean up temp image ===
            If File.Exists(tempImagePath) Then File.Delete(tempImagePath)

            MessageBox.Show("PDF Exported Successfully to:" & vbCrLf & pdfPath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub GenerateDynamicPieChart(ByVal dt As DataTable)

        Try
            If dt Is Nothing OrElse dt.Rows.Count < 2 Then
                MessageBox.Show("Not enough data to generate chart.")
                Exit Sub
            End If

            ' === Get GrandTotal row
            Dim grandTotalRow As DataRow = dt.Rows(dt.Rows.Count - 1)

            ' === Excluded columns (non-numeric or labels)
            Dim excludeCols() As String = {"PERIOD", "YEAR", "TOTAL"}

            ' === Define color palette
            Dim colors() As Color = {
                Color.OrangeRed,
                Color.MediumSeaGreen,
                Color.DarkBlue,
                Color.Crimson,
                Color.IndianRed,
                Color.Violet,
                Color.Teal,
                Color.DarkOrange
            }

            Dim chartPie As New Chart()
            chartPie.Width = 1200
            chartPie.Height = 800
            chartPie.BackColor = Color.White

            Dim chartArea As New ChartArea("PieArea")
            chartArea.Area3DStyle.Enable3D = True
            chartArea.Area3DStyle.Inclination = 45
            chartArea.BackColor = Color.White
            chartPie.ChartAreas.Add(chartArea)

            Dim series As New Series("Funds")
            series.ChartType = SeriesChartType.Pie
            series.IsValueShownAsLabel = True
            series.Font = New Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            series.LabelForeColor = Color.Black
            series.LabelFormat = "#,##0"

            ' === Loop through columns dynamically
            Dim col As DataColumn
            Dim idx As Integer
            Dim colorIndex As Integer

            For Each col In dt.Columns
                Dim colName As String = col.ColumnName.ToUpper().Trim()

                ' Skip excluded
                Dim skip As Boolean = False
                Dim i As Integer
                For i = 0 To excludeCols.Length - 1
                    If colName.Contains(excludeCols(i)) Then
                        skip = True
                        Exit For
                    End If
                Next
                If skip Then Continue For

                ' Try parse value
                Dim value As Decimal
                If Decimal.TryParse(grandTotalRow(col.ColumnName).ToString(), value) Then
                    If value > 0 Then
                        idx = series.Points.AddXY(col.ColumnName, value)
                        If colorIndex < colors.Length Then
                            series.Points(idx).Color = colors(colorIndex)
                        End If
                        series.Points(idx).Label = col.ColumnName & " (" & value.ToString("#,##0") & ")"
                        series.Points(idx).ToolTip = col.ColumnName & ": " & value.ToString("#,##0")
                        colorIndex = colorIndex + 1
                    End If
                End If
            Next

            chartPie.Series.Add(series)

            ' === Add title
            Dim title As New Title()
            title.Text = "Fund Distribution: " & dt.Rows(0)("Period").ToString() & " to " & dt.Rows(dt.Rows.Count - 2)("Period").ToString()
            title.Font = New Drawing.Font("Segoe UI", 14, FontStyle.Bold)
            title.ForeColor = Color.Black
            title.DockedToChartArea = "PieArea"
            chartPie.Titles.Add(title)

            ' === Legend
            Dim legend As New Legend()
            legend.Font = New Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            legend.Docking = Docking.Right
            legend.BackColor = Color.White
            legend.ForeColor = Color.Black
            chartPie.Legends.Add(legend)

            ' === Save Dialog
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
            saveDialog.FileName = "DynamicPieChart_" & DateTime.Now.ToString("yyyyMMddHHmmss") & ".pdf"
            If saveDialog.ShowDialog() <> DialogResult.OK Then Exit Sub

            Dim filePath As String = saveDialog.FileName

            ' === Render chart to image
            Using bmp As New Bitmap(chartPie.Width, chartPie.Height)
                chartPie.DrawToBitmap(bmp, New Drawing.Rectangle(0, 0, bmp.Width, bmp.Height))
                Dim tempImagePath As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".png")
                bmp.Save(tempImagePath, System.Drawing.Imaging.ImageFormat.Png)

                ' === Export to PDF
                Using fs As New FileStream(filePath, FileMode.Create)
                    Using doc As New Document(PageSize.A4.Rotate(), 10, 10, 10, 10)
                        PdfWriter.GetInstance(doc, fs)
                        doc.Open()
                        Dim chartImg As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(tempImagePath)
                        chartImg.ScaleToFit(doc.PageSize.Width - 20, doc.PageSize.Height - 20)
                        chartImg.Alignment = Element.ALIGN_CENTER
                        doc.Add(chartImg)
                        doc.Close()
                    End Using
                End Using
                File.Delete(tempImagePath)
            End Using

            MessageBox.Show("Dynamic PieChart saved to PDF.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ExportPieChartToPDF(ByVal filePath As String)
        Try
            ' Create high-quality bitmap
            Using bmp As New Bitmap(chartData.Width, chartData.Height)
                ' Draw chart to bitmap
                chartData.DrawToBitmap(bmp, New Drawing.Rectangle(0, 0, bmp.Width, bmp.Height))

                ' Save temporary image with maximum quality
                Dim encoderParams As New System.Drawing.Imaging.EncoderParameters(1)
                encoderParams.Param(0) = New System.Drawing.Imaging.EncoderParameter( _
                    System.Drawing.Imaging.Encoder.Quality, 100L)

                Dim tempImagePath As String = Path.Combine( _
                    Path.GetTempPath(), _
                    Guid.NewGuid().ToString() & ".png")

                bmp.Save(tempImagePath, GetEncoder(System.Drawing.Imaging.ImageFormat.Png), encoderParams)

                ' Create PDF document
                Using fs As New FileStream(filePath, FileMode.Create)
                    Using doc As New Document(PageSize.A4.Rotate(), 10, 10, 10, 10)
                        PdfWriter.GetInstance(doc, fs)
                        doc.Open()

                        ' Load and scale image
                        Dim chartImg As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(tempImagePath)

                        ' Calculate scaling to fill page
                        Dim scaleWidth As Single = doc.PageSize.Width - 20
                        Dim scaleHeight As Single = doc.PageSize.Height - 20
                        chartImg.ScaleToFit(scaleWidth, scaleHeight)
                        chartImg.Alignment = Element.ALIGN_CENTER
                        doc.Add(chartImg)

                        doc.Close()
                    End Using
                End Using

                ' Clean up temp file
                If File.Exists(tempImagePath) Then
                    File.Delete(tempImagePath)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error exporting PDF: " & ex.Message, _
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub CreateProfessionalPieChartOLD(ByVal dt As DataTable, ByVal valueColumn As String, ByVal labelColumn As String)
        Try
            ' Clear and prepare chart
            chartData.Series.Clear()
            chartData.Annotations.Clear()

            ' === Color Palette ===
            Dim colors As Color() = {
                Color.DarkBlue, Color.DarkGreen, Color.Maroon,
                Color.Indigo, Color.DarkSlateGray, Color.DarkGoldenrod,
                Color.DarkRed, Color.RoyalBlue, Color.Teal,
                Color.Firebrick, Color.OliveDrab, Color.DarkCyan
            }

            ' === Series Configuration ===
            Dim series As New Series("PieChart")
            With series
                .ChartType = SeriesChartType.Pie
                .Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                .IsValueShownAsLabel = True
                .LabelForeColor = Color.White
                .LabelFormat = "#,##0.00"
                .CustomProperties = "PieLabelStyle=Outside, DoughnutRadius=60, CollectedThreshold=2, CollectedLabel=Others"
            End With

            ' === Add Data Points ===
            Dim total As Double = 0
            Dim colorIndex As Integer = 0

            For Each row As DataRow In dt.Rows
                Dim label As String = row(labelColumn).ToString()
                Dim value As Double

                If Double.TryParse(row(valueColumn).ToString(), value) AndAlso value > 0 Then
                    total += value
                    Dim ptIndex As Integer = series.Points.AddXY(label, value)
                    With series.Points(ptIndex)
                        .ToolTip = label & ": " & value.ToString("#,##0.00")
                        .Color = colors(colorIndex Mod colors.Length)
                        .Label = label & " (" & value.ToString("#,##0.00") & ")"
                    End With
                    colorIndex += 1
                End If
            Next

            chartData.Series.Add(series)

            ' === Chart Styling ===
            With chartData.ChartAreas(0)
                .BackColor = Color.White
                .Area3DStyle.Enable3D = True
                .Area3DStyle.Inclination = 45
                .ShadowOffset = 0
            End With

            ' === Legend Configuration ===
            With chartData.Legends(0)
                .Enabled = True
                .Docking = Docking.Right
                .Font = New Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                .BackColor = Color.White
                .BorderColor = Color.LightGray
            End With

            ' === Chart Title ===
            chartData.Titles.Clear()
            chartData.Titles.Add(New Title("Distribution Overview", Docking.Top, _
                                    New Drawing.Font("Segoe UI", 12, FontStyle.Bold), Color.Black))

            ' === Total Annotation ===
            Dim annotation As New TextAnnotation()
            annotation.Text = "Total: " & total.ToString("#,##0.00")
            annotation.Font = New Drawing.Font("Segoe UI", 10, FontStyle.Bold)
            annotation.ForeColor = Color.Black
            annotation.AnchorX = 50
            annotation.AnchorY = 5
            chartData.Annotations.Add(annotation)

            ' === Ensure Visible ===
            chartData.Visible = True
            chartData.Dock = DockStyle.Fill

            ' Force immediate rendering
            chartData.Update()
            chartData.Invalidate()
            Application.DoEvents()
            System.Threading.Thread.Sleep(300) ' Ensure complete rendering

            ' === PDF Export ===
            Using saveDialog As New SaveFileDialog()
                saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
                saveDialog.Title = "Save Pie Chart as PDF"
                saveDialog.FileName = "PieChart_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    ' Temporarily increase size for high-quality export
                    Dim originalSize As Size = chartData.Size
                    chartData.Size = New Size(2000, 1500)

                    ' Double ensure rendering
                    chartData.Update()
                    chartData.Invalidate()
                    Application.DoEvents()
                    System.Threading.Thread.Sleep(300)

                    ' Export to PDF
                    ExportPieChartToPDF(saveDialog.FileName)

                    ' Restore original size
                    chartData.Size = originalSize
                    MessageBox.Show("Pie Chart saved to: " & saveDialog.FileName, _
                                  "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error creating pie chart: " & ex.Message, _
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Function GetEncoder(ByVal format As System.Drawing.Imaging.ImageFormat) As System.Drawing.Imaging.ImageCodecInfo
        Dim codecs As System.Drawing.Imaging.ImageCodecInfo() = System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders()
        For Each codec As System.Drawing.Imaging.ImageCodecInfo In codecs
            If codec.FormatID = format.Guid Then
                Return codec
            End If
        Next
        Return Nothing
    End Function
    Private dgvGroupedData As DataGridView ' Add this at class leve

    Private Sub CreateDynamicDataGridViewWithGrouping()
        Try
            ' Clear any existing DataGridView
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is DataGridView Then
                    Me.Controls.Remove(ctrl)
                    ctrl.Dispose()
                End If
            Next

            ' Create new DataGridView
            dgvGroupedData = New DataGridView()
            With dgvGroupedData
                .Name = "dgvGroupedData"
                .Dock = DockStyle.Fill
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .ReadOnly = True
                .RowHeadersVisible = False
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .DefaultCellStyle.Font = New Drawing.Font("Microsoft Sans Serif", 9)
                .ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Microsoft Sans Serif", 9, FontStyle.Bold)

                ' Add columns
                .Columns.Add("Description", "Description")
                .Columns.Add("Amount", "Amount")
                .Columns("Amount").DefaultCellStyle.Format = "N2"
                .Columns("Amount").DefaultCellStyle.Format = "#,##0.00"
                .Columns("Amount").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End With

            ' Add to form
            Me.Controls.Add(dgvGroupedData)
            dgvGroupedData.BringToFront()

            ' Get data from Access with date filtering
            Dim dtData As DataTable = GetFilteredDataFromAccess()

            If dtData Is Nothing OrElse dtData.Rows.Count = 0 Then
                MessageBox.Show("No data found for the selected date range.")
                Return
            End If

            ' Process data and add to DataGridView with grouping
            AddGroupedDataToGrid(dgvGroupedData, dtData)

            Call AutoExportPDF()

        Catch ex As Exception
            MessageBox.Show("Error generating report: " & ex.Message)
        End Try
    End Sub



    Private Function GetFilteredDataFromAccess() As DataTable
        Dim connectionString As String = GetConString() ' Your existing connection string function
        Dim query As String = "SELECT FundType, Account, Amount, DrCrID , FundTypeID, AccountID, Dated FROM ActPostingFundTypeQ " & _
                              "WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                              "ORDER BY Dated, FundTypeID, Account"

        Using conn As New OleDbConnection(connectionString)
            Using cmd As New OleDbCommand(query, conn)
                ' Set time components for full day coverage
                Dim startDate As DateTime = StartDateDateTimePicker.Value.Date
                Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

                cmd.Parameters.AddWithValue("@StartDate", startDate)
                cmd.Parameters.AddWithValue("@EndDate", endDate)

                Dim dt As New DataTable()
                Try
                    conn.Open()
                    dt.Load(cmd.ExecuteReader())
                    Return dt
                Catch ex As Exception
                    MessageBox.Show("Error loading data: " & ex.Message)
                    Return Nothing
                End Try
            End Using
        End Using
    End Function


    Private Sub AddGroupedDataToGrid1(ByVal dgv As DataGridView, ByVal dt As DataTable)
        Dim grandTotal As Decimal = 0

        ' Create a DataView for grouping - sorted by FundTypeID
        Dim dv As New DataView(dt)
        dv.Sort = "FundTypeID, Account"

        ' Collections to store account totals
        Dim fundTypes As New Dictionary(Of Integer, String) ' Key: FundTypeID, Value: FundTypeName
        Dim accountTotals As New Dictionary(Of Integer, Dictionary(Of String, Decimal)) ' Key: FundTypeID

        ' Special handling for AccountID 86
        Dim account86Total As Decimal = 0

        ' First pass: Calculate all account totals
        Dim i As Integer = 0
        While i < dv.Count
            Dim fundType As String = dv(i)("FundType").ToString()
            Dim account As String = dv(i)("Account").ToString()
            Dim amount As Decimal = CDec(dv(i)("Amount"))
            Dim drCrId As Integer = CInt(dv(i)("DrCrID"))
            Dim fundTypeID As Integer = CInt(dv(i)("FundTypeID"))
            Dim accountID As Integer = CInt(dv(i)("AccountID"))

            ' Apply DrCrID logic
            Dim adjustedAmount As Decimal = If(drCrId = 2, amount, -amount)

            ' Special handling for AccountID 86
            If accountID = 86 Then
                account86Total += adjustedAmount
                i += 1
                Continue While
            End If

            ' Track unique fund types by ID
            If Not fundTypes.ContainsKey(fundTypeID) Then
                fundTypes.Add(fundTypeID, fundType)
                accountTotals.Add(fundTypeID, New Dictionary(Of String, Decimal))
            End If

            ' Accumulate account total
            If accountTotals(fundTypeID).ContainsKey(account) Then
                accountTotals(fundTypeID)(account) += adjustedAmount
            Else
                accountTotals(fundTypeID).Add(account, adjustedAmount)
            End If

            i += 1
        End While

        ' Process FundTypeID=3 accounts to be moved under FundTypeID=2 as "All Other Funds"
        If accountTotals.ContainsKey(3) Then
            If Not accountTotals.ContainsKey(2) Then
                accountTotals.Add(2, New Dictionary(Of String, Decimal))
            End If

            ' Calculate total for FundTypeID=3 accounts (using While loop)
            Dim otherFundsTotal As Decimal = 0
            Dim accountKeys As List(Of String) = accountTotals(3).Keys.ToList()
            Dim keyIndex As Integer = 0
            While keyIndex < accountKeys.Count
                otherFundsTotal += accountTotals(3)(accountKeys(keyIndex))
                keyIndex += 1
            End While

            If otherFundsTotal > 0 Then
                accountTotals(2).Add("All Other Funds", otherFundsTotal)
            End If
        End If

        ' Add split AccountID 86 amounts
        If account86Total > 0 Then
            ' Add half to FundTypeID 1
            If Not accountTotals.ContainsKey(1) Then
                accountTotals.Add(1, New Dictionary(Of String, Decimal))
            End If
            accountTotals(1).Add("Thanks Trust Fund (50%)", account86Total / 2)

            ' Add half to FundTypeID 2
            If Not accountTotals.ContainsKey(2) Then
                accountTotals.Add(2, New Dictionary(Of String, Decimal))
            End If
            accountTotals(2).Add("Thanks Local Fund (50%)", account86Total / 2)
        End If

        ' Sort fund types by FundTypeID
        Dim sortedFundTypeIDs As New List(Of Integer)(fundTypes.Keys)
        sortedFundTypeIDs.Sort()

        ' Second pass: Display the data (using While loops)
        Dim typeIndex As Integer = 0
        While typeIndex < sortedFundTypeIDs.Count
            Dim fundTypeID As Integer = sortedFundTypeIDs(typeIndex)

            ' Skip FundTypeID 3 as we've moved its accounts
            If fundTypeID <> 3 Then
                Dim fundType As String = fundTypes(fundTypeID)
                Dim fundTypeTotal As Decimal = 0
                Dim hasPositiveAccounts As Boolean = False

                ' Add FundType header row with larger bold font
                dgv.Rows.Add(fundType, "")
                With dgv.Rows(dgv.Rows.Count - 1)
                    .DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 10, FontStyle.Bold)
                    .DefaultCellStyle.BackColor = Color.LightGray
                End With

                ' Get all accounts for this fund type
                Dim accounts As New List(Of String)(accountTotals(fundTypeID).Keys)
                Dim accountIndex As Integer = 0
                While accountIndex < accounts.Count
                    Dim account As String = accounts(accountIndex)
                    Dim accountTotal As Decimal = accountTotals(fundTypeID)(account)

                    ' Only show accounts with positive totals
                    If accountTotal > 0 Then
                        dgv.Rows.Add("   " & account, accountTotal) ' Triple space for indentation
                        fundTypeTotal += accountTotal
                        hasPositiveAccounts = True
                    End If

                    accountIndex += 1
                End While

                ' Only show fund type if it has positive accounts
                If hasPositiveAccounts Then
                    ' Add fund type total
                    dgv.Rows.Add("Total " & fundType, fundTypeTotal)
                    With dgv.Rows(dgv.Rows.Count - 1)
                        .DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9, FontStyle.Bold)
                        .DefaultCellStyle.BackColor = Color.LightYellow
                    End With

                    ' Add to grand total
                    grandTotal += fundTypeTotal
                Else
                    ' Remove the fund type header if no accounts were shown
                    dgv.Rows.RemoveAt(dgv.Rows.Count - 1)
                End If
            End If

            typeIndex += 1
        End While

        ' Add grand total if we have any data
        If grandTotal > 0 Then
            dgv.Rows.Add("GRAND TOTAL", grandTotal)
            With dgv.Rows(dgv.Rows.Count - 1)
                .DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 10, FontStyle.Bold)
                .DefaultCellStyle.BackColor = Color.LightGreen
            End With
        End If
    End Sub

    Private Sub AddGroupedDataToGrid(ByVal dgv As DataGridView, ByVal dt As DataTable)
        Dim grandTotal As Decimal = 0

        ' Create a DataView for grouping
        Dim dv As New DataView(dt)

        ' Create a new DataTable with the same structure plus our sort priority column
        Dim sortedDt As New DataTable
        For Each col As DataColumn In dt.Columns
            sortedDt.Columns.Add(col.ColumnName, col.DataType)
        Next
        sortedDt.Columns.Add("SortPriority", GetType(Integer))

        ' Populate the new DataTable with the priority column
        For Each row As DataRow In dt.Rows
            Dim newRow As DataRow = sortedDt.NewRow()
            For Each col As DataColumn In dt.Columns
                newRow(col.ColumnName) = row(col.ColumnName)
            Next
            newRow("SortPriority") = If(CInt(row("AccountID")) = 84, 0, 1)
            sortedDt.Rows.Add(newRow)
        Next

        ' Create a DataView from our enhanced DataTable
        Dim sortedDv As New DataView(sortedDt)
        sortedDv.Sort = "SortPriority, FundTypeID, Account"

        ' Collections to store account totals
        Dim fundTypes As New Dictionary(Of Integer, String)
        Dim accountTotals As New Dictionary(Of Integer, Dictionary(Of String, Decimal))

        ' Special handling for AccountID 86
        Dim account86Total As Decimal = 0

        ' First pass: Calculate all account totals (using sortedDv now)
        Dim i As Integer = 0
        While i < sortedDv.Count
            Dim fundType As String = sortedDv(i)("FundType").ToString()
            Dim account As String = sortedDv(i)("Account").ToString()
            Dim amount As Decimal = CDec(sortedDv(i)("Amount"))
            Dim drCrId As Integer = CInt(sortedDv(i)("DrCrID"))
            Dim fundTypeID As Integer = CInt(sortedDv(i)("FundTypeID"))
            Dim accountID As Integer = CInt(sortedDv(i)("AccountID"))

            ' Apply DrCrID logic
            Dim adjustedAmount As Decimal = If(drCrId = 2, amount, -amount)

            ' Special handling for AccountID 86
            If accountID = 86 Then
                account86Total += adjustedAmount
                i += 1
                Continue While
            End If

            ' Track unique fund types by ID
            If Not fundTypes.ContainsKey(fundTypeID) Then
                fundTypes.Add(fundTypeID, fundType)
                accountTotals.Add(fundTypeID, New Dictionary(Of String, Decimal))
            End If

            ' Accumulate account total
            If accountTotals(fundTypeID).ContainsKey(account) Then
                accountTotals(fundTypeID)(account) += adjustedAmount
            Else
                accountTotals(fundTypeID).Add(account, adjustedAmount)
            End If

            i += 1
        End While

        ' [Rest of your original method remains exactly the same...]
        ' Process FundTypeID=3 accounts to be moved under FundTypeID=2 as "All Other Funds"
        If accountTotals.ContainsKey(3) Then
            If Not accountTotals.ContainsKey(2) Then
                accountTotals.Add(2, New Dictionary(Of String, Decimal))
            End If

            Dim otherFundsTotal As Decimal = 0
            Dim accountKeys As List(Of String) = accountTotals(3).Keys.ToList()
            Dim keyIndex As Integer = 0
            While keyIndex < accountKeys.Count
                otherFundsTotal += accountTotals(3)(accountKeys(keyIndex))
                keyIndex += 1
            End While

            If otherFundsTotal > 0 Then
                accountTotals(2).Add("All Other Funds", otherFundsTotal)
            End If
        End If

        ' Add split AccountID 86 amounts
        If account86Total > 0 Then
            If Not accountTotals.ContainsKey(1) Then
                accountTotals.Add(1, New Dictionary(Of String, Decimal))
            End If

            accountTotals(1).Add("Thanks Trust Fund (50%)", account86Total / 1) 'Changed from 1 to 2 because its already been acted upon somwehwre else in Transfers so no need of split here

            If Not accountTotals.ContainsKey(2) Then
                accountTotals.Add(2, New Dictionary(Of String, Decimal))
            End If
            accountTotals(2).Add("Thanks Local Fund (50%)", account86Total / 1)
        End If

        ' Sort fund types by FundTypeID
        Dim sortedFundTypeIDs As New List(Of Integer)(fundTypes.Keys)
        sortedFundTypeIDs.Sort()

        ' Second pass: Display the data
        Dim typeIndex As Integer = 0
        While typeIndex < sortedFundTypeIDs.Count
            Dim fundTypeID As Integer = sortedFundTypeIDs(typeIndex)

            ' Skip FundTypeID 3 as we've moved its accounts
            If fundTypeID <> 3 Then
                Dim fundType As String = fundTypes(fundTypeID)
                Dim fundTypeTotal As Decimal = 0
                Dim hasPositiveAccounts As Boolean = False

                ' Add FundType header row with larger bold font
                dgv.Rows.Add(fundType, "")
                With dgv.Rows(dgv.Rows.Count - 1)
                    .DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 10, FontStyle.Bold)
                    .DefaultCellStyle.BackColor = Color.LightGray
                End With

                ' Get all accounts for this fund type
                Dim accounts As New List(Of String)(accountTotals(fundTypeID).Keys)
                Dim accountIndex As Integer = 0
                While accountIndex < accounts.Count
                    Dim account As String = accounts(accountIndex)
                    Dim accountTotal As Decimal = accountTotals(fundTypeID)(account)

                    ' Only show accounts with positive totals
                    If accountTotal > 0 Then
                        dgv.Rows.Add("   " & account, accountTotal) ' Triple space for indentation
                        fundTypeTotal += accountTotal
                        hasPositiveAccounts = True
                    End If

                    accountIndex += 1
                End While

                ' Only show fund type if it has positive accounts
                If hasPositiveAccounts Then
                    ' Add fund type total
                    dgv.Rows.Add("Total " & fundType, fundTypeTotal)
                    With dgv.Rows(dgv.Rows.Count - 1)
                        .DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9, FontStyle.Bold)
                        .DefaultCellStyle.BackColor = Color.LightYellow
                    End With

                    ' Add to grand total
                    grandTotal += fundTypeTotal
                Else
                    ' Remove the fund type header if no accounts were shown
                    dgv.Rows.RemoveAt(dgv.Rows.Count - 1)
                End If
            End If

            typeIndex += 1
        End While

        ' Add grand total if we have any data
        If grandTotal > 0 Then
            dgv.Rows.Add("GRAND TOTAL", grandTotal)
            With dgv.Rows(dgv.Rows.Count - 1)
                .DefaultCellStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 10, FontStyle.Bold)
                .DefaultCellStyle.BackColor = Color.LightGreen
            End With
        End If
    End Sub
    Private Sub AutoExportPDF()
        ' Generate default PDF path on desktop
        Dim desktopPath As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        Dim fileName As String = "EastNairobiFieldCountReport_" & EndDateDateTimePicker.Value.ToString("MMMM_yyyy") & ".pdf"

        Dim filePath As String = Path.Combine(desktopPath, fileName)

        ' Check if file exists - append number if it does
        Dim counter As Integer = 1
        'While File.Exists(filePath)
        '    fileName = "CashCountReport.pdf"
        '    filePath = Path.Combine(desktopPath, fileName)
        '    counter += 1
        'End While

        ' Export the PDF
        ExportToPDF(dgvGroupedData, filePath)

        ' Optional: Show confirmation
        If MessageBox.Show("Report exported to:{vbCrLf}{filePath}{vbCrLf}{vbCrLf}Open file now?",
                      "Export Complete",
                      MessageBoxButtons.YesNo,
                      MessageBoxIcon.Information) = DialogResult.Yes Then
            Process.Start(filePath)
        End If
    End Sub


    ' Add this class definition for the header/footer

    Private Sub ExportToPDF4(ByVal grid As DataGridView, ByVal filePath As String)
        ' Increase top margin to prevent header overlap (changed from 50 to 80)
        ' Increase bottom margin to prevent footer overlap (changed from 50 to 100)
        Dim document As New Document(PageSize.A4.Rotate(), 20, 20, 80, 100)

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

            ' Add custom header/footer with adjusted positioning
            writer.PageEvent = New PDFHeaderFooter() With {
                .ReportTitle = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL",
                .SubTitle = "EAST NAIROBI FIELD",
                .ReportPeriod = "CASH COUNT AND OFFERINGS REPORT SUMMARY FOR THE MONTH OF " &
                               EndDateDateTimePicker.Value.ToString("MMMM yyyy").ToUpper()
            }

            document.Open()

            ' Add report content with adjusted spacing
            Dim table As New PdfPTable(grid.Columns.Count)
            table.WidthPercentage = 100
            table.DefaultCell.Padding = 3
            table.SpacingBefore = 30 ' Increased from 10 to give more space below header

            ' Add column headers
            For Each column As DataGridViewColumn In grid.Columns
                Dim cellFont As Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)
                Dim phrase As New Phrase(column.HeaderText, cellFont)
                Dim cell As New PdfPCell(phrase)
                table.AddCell(cell)
            Next

            ' Add rows with formatting
            For Each row As DataGridViewRow In grid.Rows
                If Not row.IsNewRow Then
                    For Each dgvCell As DataGridViewCell In row.Cells
                        ' Preserve formatting
                        Dim isBold As Boolean = row.DefaultCellStyle.Font IsNot Nothing AndAlso row.DefaultCellStyle.Font.Bold
                        Dim cellFont As Font = If(isBold,
                                            FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9),
                                            FontFactory.GetFont(FontFactory.HELVETICA, 9))

                        Dim cellText As String = If(dgvCell.Value IsNot Nothing, dgvCell.Value.ToString().Trim(), "")
                        Dim phrase As New Phrase(cellText, cellFont)
                        Dim pdfCell As New PdfPCell(phrase)

                        ' Set background color
                        If row.DefaultCellStyle.BackColor <> Color.Empty Then
                            pdfCell.BackgroundColor = New BaseColor(row.DefaultCellStyle.BackColor)
                        End If

                        pdfCell.Padding = 5

                        ' Handle indentation
                        If cellText.StartsWith("   ") Then
                            pdfCell.Indent = 20
                        End If

                        table.AddCell(pdfCell)
                    Next
                End If
            Next

            document.Add(table)
        Catch ex As Exception
            MessageBox.Show("Error exporting to PDF: " & ex.Message)
        Finally
            document.Close()
        End Try
    End Sub

    Public Class PDFHeaderFooter4
        Inherits PdfPageEventHelper
        Public Property ReportTitle As String
        Public Property SubTitle As String
        Public Property ReportPeriod As String

        Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
            Dim content As PdfContentByte = writer.DirectContent
            Dim pageSize As Rectangle = document.PageSize

            ' HEADER - Adjusted to be more compact
            content.BeginText()
            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD).BaseFont, 12) ' Reduced from 14
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetTop(30)) ' Moved down from 40
            content.ShowText(ReportTitle)

            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA).BaseFont, 10) ' Reduced from 12
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetTop(42)) ' Adjusted spacing
            content.ShowText(SubTitle)

            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD).BaseFont, 10) ' Reduced from 11
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetTop(54)) ' Adjusted spacing
            content.ShowText(ReportPeriod)
            content.EndText()

            ' FOOTER - Adjusted to be higher on page
            content.BeginText()
            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD).BaseFont, 10)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(90)) ' Moved up from bottom
            content.ShowText("TREASURERS CASH STATEMENT SHEETS SUMMARY")

            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA).BaseFont, 10)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(105))
            content.ShowText("From No.______________________________")

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(120))
            content.ShowText("To No.______________________________")

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(135))
            content.ShowText("CHECKED AND CONFIRMED BY:")

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(150))
            content.ShowText("CHURCH PASTOR.........................................")

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(165))
            content.ShowText("ENF TREASURY STAFF.................................")

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(180))
            content.ShowText("DATE......................................................")

            content.SetTextMatrix(pageSize.GetRight(200), pageSize.GetBottom(135))
            content.ShowText("CHECKED BY:")

            content.SetTextMatrix(pageSize.GetRight(200), pageSize.GetBottom(150))
            content.ShowText("CONFERENCE AUDITOR_____________________")

            content.SetTextMatrix(pageSize.GetRight(200), pageSize.GetBottom(165))
            content.ShowText("DATE___________________________________")
            content.EndText()
        End Sub
    End Class

    Private Sub ExportToPDF(ByVal grid As DataGridView, ByVal filePath As String)
        Dim document As New Document(PageSize.A4, 20, 20, 80, 100)

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

            writer.PageEvent = New PDFHeaderFooter() With {
                .ReportTitle = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL",
                .SubTitle = "EAST NAIROBI FIELD",
                .isMyFirstRN = isMyFirstR,
                .isMyLastRN = isMyLastR,
                .isPastorsSign = GetChurchLogo(),
            .ReportPeriod = "CASH COUNT AND OFFERINGS REPORT SUMMARY FOR THE PERIOD FROM " &
               StartDateDateTimePicker.Value.ToString("dd/MM/yyyy") & " TO " &
               EndDateDateTimePicker.Value.ToString("dd/MM/yyyy")
            }

            document.Open()

            ' Create table with relative column widths
            Dim colWidths As Single() = {3.5F, 1.5F}
            Dim table As New PdfPTable(colWidths)
            table.WidthPercentage = 95
            table.DefaultCell.Padding = 3
            table.SpacingBefore = 30

            ' Add column headers
            For Each column As DataGridViewColumn In grid.Columns
                Dim cellFont As Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)
                Dim phrase As New Phrase(column.HeaderText, cellFont)
                Dim cell As New PdfPCell(phrase)
                cell.HorizontalAlignment = If(column.Index = 1, Element.ALIGN_RIGHT, Element.ALIGN_LEFT)
                table.AddCell(cell)
            Next

            ' Add rows with formatting
            For Each row As DataGridViewRow In grid.Rows
                If Not row.IsNewRow Then
                    For Each dgvCell As DataGridViewCell In row.Cells
                        Dim isBold As Boolean = row.DefaultCellStyle.Font IsNot Nothing AndAlso row.DefaultCellStyle.Font.Bold
                        Dim cellFont As Font = If(isBold,
                                            FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9),
                                            FontFactory.GetFont(FontFactory.HELVETICA, 9))

                        ' Handle number formatting for the Amount column
                        Dim cellText As String
                        If dgvCell.Value IsNot Nothing Then
                            If dgvCell.ColumnIndex = 1 AndAlso IsNumeric(dgvCell.Value) Then ' Assuming Amount is column 1
                                Dim amount As Decimal = CDec(dgvCell.Value)
                                cellText = amount.ToString("N2") ' This will format with thousands separators
                            Else
                                cellText = dgvCell.Value.ToString().Trim()
                            End If
                        Else
                            cellText = ""
                        End If

                        Dim phrase As New Phrase(cellText, cellFont)
                        Dim pdfCell As New PdfPCell(phrase)

                        ' Set background color
                        If row.DefaultCellStyle.BackColor <> Color.Empty Then
                            pdfCell.BackgroundColor = New BaseColor(row.DefaultCellStyle.BackColor)
                        End If

                        pdfCell.Padding = 5
                        pdfCell.HorizontalAlignment = If(dgvCell.ColumnIndex = 1, Element.ALIGN_RIGHT, Element.ALIGN_LEFT)

                        ' Handle indentation
                        If dgvCell.ColumnIndex = 0 AndAlso cellText.StartsWith("   ") Then
                            pdfCell.Indent = 20
                        End If

                        table.AddCell(pdfCell)
                    Next
                End If
            Next

            document.Add(table)
        Catch ex As Exception
            MessageBox.Show("Error exporting to PDF: " & ex.Message)
        Finally
            document.Close()
        End Try
    End Sub


    Public Class PDFHeaderFooter
        Inherits PdfPageEventHelper
        Public Property ReportTitle As String
        Public Property SubTitle As String
        Public Property ReportPeriod As String
        Public Property isMyFirstRN As String
        Public Property isMyLastRN As String
        Public Property isPastorsSign As Image


        Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
            Dim content As PdfContentByte = writer.DirectContent
            Dim pageSize As Rectangle = document.PageSize
            Dim todayDate As String = DateTime.Now.ToString("dd-MMM-yyyy")

            ' HEADER - Adjusted for portrait
            content.BeginText()
            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD).BaseFont, 12)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetTop(50))
            content.ShowText(ReportTitle)

            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA).BaseFont, 10)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetTop(62))
            content.ShowText(SubTitle)

            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD).BaseFont, 10)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetTop(74))
            content.ShowText(ReportPeriod)
            content.EndText()

            ' FOOTER - Original content
            content.BeginText()
            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD).BaseFont, 10)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(30))
            content.ShowText("TREASURERS CASH STATEMENT SHEETS SUMMARY")

            'Get the Last and the first Receipt Nos
            Dim firstReceiptNo As String = "AAAA"
            Dim lastReceiptNo As String = "1050"


            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA).BaseFont, 10)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(45))
            content.ShowText("From No. " & isMyFirstRN)

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(60))
            content.ShowText("To No. " & isMyLastRN)

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(75))
            content.ShowText("CHECKED AND CONFIRMED BY:")

            'content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(90))
            'content.ShowText("CHURCH PASTOR.........PST PHILIP MASESE...................")

            ' Draw the text first
            ' content.BeginText()
            content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA).BaseFont, 10)
            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(90))
            content.ShowText("CHURCH PASTOR: PASTOR Yobes Nyagaka")
            ' content.EndText()

            ' Now draw the signature image beside it
            Dim pastorSignature As iTextSharp.text.Image = isPastorsSign() ' <-- fetched from DB
            pastorSignature.ScaleToFit(60, 30) ' resize
            ' Position signature to appear after the text (tune X,Y as needed)
            pastorSignature.SetAbsolutePosition(pageSize.GetLeft(300), pageSize.GetBottom(80))
            content.AddImage(pastorSignature)


            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(105))
            content.ShowText("ENF TREASURY STAFF........................................")

            content.SetTextMatrix(pageSize.GetLeft(40), pageSize.GetBottom(120))
            content.ShowText("DATE: " & todayDate)

            content.SetTextMatrix(pageSize.GetRight(120), pageSize.GetBottom(75))
            content.ShowText("CHECKED BY:")

            content.SetTextMatrix(pageSize.GetRight(120), pageSize.GetBottom(90))
            content.ShowText("CONFERENCE AUDITOR:_______________________________________")

            content.SetTextMatrix(pageSize.GetRight(120), pageSize.GetBottom(105))
            content.ShowText("DATE: " & Today)
            content.EndText()

            ' ===== ADD BARCODE AND SYSTEM GENERATED TEXT =====
            ' Position them above the existing footer content
            Dim barcodeY As Single = pageSize.GetBottom(140)
            Dim textY As Single = pageSize.GetBottom(155)

            ' Add random barcode (centered)
            Dim barcode As New Barcode128()
            barcode.Code = Guid.NewGuid().ToString().Substring(0, 15) ' Random ID
            barcode.BarHeight = 15
            barcode.Font = Nothing ' No text below barcode

            Dim barcodeImage As iTextSharp.text.Image = barcode.CreateImageWithBarcode(content, Nothing, Nothing)
            Dim barcodeWidth As Single = barcodeImage.ScaledWidth
            barcodeImage.SetAbsolutePosition((pageSize.Width - barcodeWidth) / 2, barcodeY)
            content.AddImage(barcodeImage)

            ' Add "system generated" text (centered)
            Dim footerText As String = "This report is system generated and therefore valid without a stamp"
            Dim textFont As BaseFont = baseFont.CreateFont(baseFont.HELVETICA_OBLIQUE, baseFont.WINANSI, baseFont.NOT_EMBEDDED)
            Dim textWidth As Single = textFont.GetWidthPoint(footerText, 8)

            content.BeginText()
            content.SetFontAndSize(textFont, 8)
            content.SetTextMatrix((pageSize.Width - textWidth) / 2, textY)
            content.ShowText(footerText)
            content.EndText()
        End Sub
    End Class
    Private _originalColors As Dictionary(Of String, Color)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ''Dim result As String = SendSandboxSMS("+254711082123", "Test: Sunday service at 9AM.")
        ''MessageBox.Show(result) ' Check for "Success" or errors


        ''Dim testNumber As String = "+254728172134" ' Must be whitelisted
        ''Dim testMessage As String = "Test: Church service is at 10 AM tomorrow. Blessings!"
        ''Dim results As String = SendSandboxSMSN(testNumber, testMessage)
        ''MessageBox.Show(results)
        'ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' 3072 = TLS 1.2

        'Dim url As String = "https://api.africastalking.com/version1/messaging"

        'Dim username As String = "EMBACENTSDA"
        'Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
        'Dim senderId As String = "EMBACENTSDA" ' Add your approved sender ID here

        Try
            '    Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            '    request.Method = "GET"
            '    request.Headers.Add("apiKey", apiKey)
            '    request.ContentType = "application/x-www-form-urlencoded"

            '    Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)

            '    Dim result As String = ""
            '    Using reader As New StreamReader(response.GetResponseStream())
            '        result = reader.ReadToEnd()
            '    End Using

            '    ' Very basic regex approach to extract phone number and status
            '    Dim matches As MatchCollection = Regex.Matches(result, """number"":\s*""(\+?\d+)"".*?""status"":\s*""(\w+)""", RegexOptions.Singleline)

            '    For Each row As DataGridViewRow In MemberContributionsDataGridView.Rows
            '        If Not row.IsNewRow Then
            '            Dim phone As String = row.Cells("MobileNo").Value.ToString()

            '            For Each m As Match In matches
            '                Dim apiPhone As String = m.Groups(1).Value
            '                Dim status As String = m.Groups(2).Value

            '                If phone = apiPhone Then
            '                    row.Cells("DeliveryStatus").Value = status

            '                    ' Update in DB
            '                    Using conn As New OleDbConnection(GetConString)
            '                        conn.Open()
            '                        Dim cmd As New OleDbCommand("UPDATE Tithes SET DeliveryStatus = ? WHERE PhoneNumber = ?", conn)
            '                        cmd.Parameters.AddWithValue("?", status)
            '                        cmd.Parameters.AddWithValue("?", phone)
            '                        cmd.ExecuteNonQuery()
            '                    End Using

            '                End If
            '            Next
            '        End If
            '    Next

            '    MessageBox.Show("Delivery statuses updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            MyTabControl.SelectedTab = MyTabControl.TabPages(2)

            'Call LoadReportsMonthly()
            Call CreateDynamicDataGridViewWithGrouping()

        Catch ex As Exception
            MessageBox.Show("Error fetching delivery reports: " & ex.Message)
        End Try
    End Sub



    Function SendSandboxSMS(ByVal phoneNumber As String, ByVal message As String) As String

        ' Enforce TLS 1.2 (critical for VB.NET 2010)
        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' 3072 = TLS 1.2

        ' Dim url As String = "https://api.sandbox.africastalking.com/version1/messaging" ' SANDBOX URL
        Dim url As String = "https://api.africastalking.com/version1/messaging"

        Dim username As String = "EMBACENTSDA" ' ALWAYS "sandbox" for testing
        Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07" ' From dashboard

        Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
        request.Method = "POST"
        request.ContentType = "application/x-www-form-urlencoded"
        ' request.Headers.Add("apiKey", apiKey)
        request.Headers.Add("apiKey", apiKey) ' ← "apiKey" must be exact casing

        Dim postData As String = "username={username}&to={phoneNumber}&message={message}"
        Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)

        Try
            Using dataStream As Stream = request.GetRequestStream()
                dataStream.Write(byteArray, 0, byteArray.Length)
            End Using

            Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
            Using reader As New StreamReader(response.GetResponseStream())
                Dim jsonResponse As String = reader.ReadToEnd()
                Dim serializer As New JavaScriptSerializer()
                Dim result As Dictionary(Of String, Object) = serializer.Deserialize(Of Dictionary(Of String, Object))(jsonResponse)

                If result.ContainsKey("SMSMessageData") Then
                    Dim smsData As Dictionary(Of String, Object) = CType(result("SMSMessageData"), Dictionary(Of String, Object))
                    Return "SANDBOX SUCCESS! Status: " & smsData("Message")
                Else
                    Return "Sandbox failed. Check response."
                End If
            End Using
        Catch ex As Exception
            Return "SANDBOX ERROR: {ex.Message}"
        End Try
    End Function


    Function SendSandboxSMSN(ByVal phoneNumber As String, ByVal message As String) As String
        '' Force TLS 1.2 (numeric value for .NET 4.0)
        'ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

        'Dim url As String = "https://api.sandbox.africastalking.com/version1/messaging"
        'Dim username As String = "sandbox" ' ← Must be lowercase
        'Dim apiKey As String = "atsk_d96cafd8d525d4ec70ab06d2ce50c7173fd75df8afa73be7e0275e01d345fe8336536296" ' ← From Sandbox dashboard
        ''Dim phoneNumber As String = "+254711082123" ' ← Sandbox test number
        ''Dim message As String = "Test from church app"

        'Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
        'request.Method = "POST"
        'request.ContentType = "application/x-www-form-urlencoded"
        'request.Headers.Add("apiKey", apiKey) ' ← Exact header name

        'Dim postData As String = "username={username}&to={phoneNumber}&message={message}"
        'Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)

        'Try
        '    Using dataStream As Stream = request.GetRequestStream()
        '        dataStream.Write(byteArray, 0, byteArray.Length)
        '    End Using

        '    Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
        '    Using reader As New StreamReader(response.GetResponseStream())
        '        Return reader.ReadToEnd() ' Returns raw API response
        '    End Using
        'Catch ex As WebException
        '    If ex.Response IsNot Nothing Then
        '        Using reader As New StreamReader(ex.Response.GetResponseStream())
        '            Return "ERROR: {reader.ReadToEnd()}" ' Shows detailed 401 reason
        '        End Using
        '    End If
        '    Return "Exception: {ex.Message}"
        'End Try

        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

        Dim url As String = "https://api.sandbox.africastalking.com/version1/messaging"
        Dim username As String = "sandbox"
        Dim apiKey As String = "atsk_d96cafd8d525d4ec70ab06d2ce50c7173fd75df8afa73be7e0275e01d345fe8336536296"
        'Dim phoneNumber As String = "+254711082123"
        'Dim message As String = "Test from church app"

        Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
        request.Method = "POST"
        request.ContentType = "application/x-www-form-urlencoded"
        request.Headers.Add("apiKey", apiKey)

        Dim postData As String = "username={username}&to={HttpUtility.UrlEncode(phoneNumber)}&message={HttpUtility.UrlEncode(message)}"
        Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)

        Try
            Using dataStream As Stream = request.GetRequestStream()
                dataStream.Write(byteArray, 0, byteArray.Length)
            End Using

            Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
            Using reader As New StreamReader(response.GetResponseStream())
                Return reader.ReadToEnd()
            End Using
        Catch ex As WebException
            If ex.Response IsNot Nothing Then
                Using reader As New StreamReader(ex.Response.GetResponseStream())
                    Return "ERROR: {reader.ReadToEnd()}"
                End Using
            End If
            Return "Exception: {ex.Message}"

        End Try

    End Function

    Private Sub SplitContainer1_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel1.Paint

    End Sub

    Private Sub ExpenseAnalysisCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExpenseAnalysisCheckBox.CheckedChanged

    End Sub

    Private Sub FilterItemsCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FilterItemsCheckBox.CheckedChanged
        If FrmShown Then Call LoadItemsIntoPanel()

    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CollectionsCheckBox.CheckedChanged

    End Sub

    Private Sub LocalChurchAnalysisButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LocalChurchAnalysisButton.Click


        MyTabControl.SelectedTab = MyTabControl.TabPages(2)

        Call GenerateContributionReport()

        If Me.OptInCheckBox.Checked = False Then
            Call AddPrintButton()
        End If
    End Sub

#Region "BrandFreshLook"
#Region "Account Processing"

    ' Class level variables
    Private accountGroups As New Dictionary(Of Integer, DataRow())
    Private openingBalances As New Dictionary(Of Integer, Decimal)
    Private accountHierarchy As New Dictionary(Of Integer, Integer)
    Private Const TRUST_FUND_KEY As Integer = 1 ' Adjust to your actual values
    Private Const THANKSGIVING_CHURCH_KEY As Integer = 2 ' Adjust to your actual values
    Private TrustFundAccounts As New List(Of Integer)({TRUST_FUND_KEY}) ' Add other special accounts if needed
    Private ThanksgivingENFAccounts As New List(Of Integer)({84, 85, 86, 87, 88}) ' ENF Thanksgiving accounts
    Public Property Account As String

    Private Class AccountTotals
        Public Opening As Decimal = 0
        Public Receipts As Decimal = 0
        Public Payments As Decimal = 0
        Public Balance As Decimal = 0
        Public AccountName As String = ""
        Public Property OpeningBalance As Decimal
    End Class


    Private Function ProcessSpecialAccounts(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
        ' Process ENF TRUSTFUND with its components (84,85,86,87,88)
        If openingBalances.ContainsKey(TRUST_FUND_KEY) Then
            Dim enfTotal As New AccountTotals()
            Dim enfComponents As New List(Of AccountTotals)()

            ' Calculate components and totals
            For Each accountID As Integer In ThanksgivingENFAccounts
                If accountGroups.ContainsKey(accountID) Then
                    Dim component As New AccountTotals()
                    component.AccountName = accountGroups(accountID)(0)("Account").ToString()

                    ' Special handling for account 86 (Thanksgiving)
                    If accountID = 86 Then
                        component.AccountName = "Thanksgiving ENF Funds"
                        ' Take 50% for ENF
                        component.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID) * 1D, 0)
                        enfTotal.Opening += component.Opening ' THIS WAS MISSING - NOW FIXED

                        For Each row As DataRow In accountGroups(accountID)
                            Dim amount As Decimal = CDec(row("Amount"))
                            Dim transTypeID As Integer = CInt(row("TransTypeID"))
                            Dim drCrID As Integer = CInt(row("DrCrID"))
                            Dim sDated As Date = CDate(row("Dated"))

                            If transTypeID = 14 Or transTypeID = 30 Then
                                amount = CDec(row("Amount"))

                            End If
                            Select Case transTypeID
                                Case 27 ' Receipt
                                    component.Receipts += amount
                                    enfTotal.Receipts += amount
                                Case 29
                                    If drCrID = 2 Then
                                        component.Receipts += amount
                                        enfTotal.Receipts += amount
                                    Else
                                        component.Receipts -= amount
                                        enfTotal.Receipts -= amount
                                    End If
                                Case 14, 30 ' Payment
                                    component.Payments += amount
                                    enfTotal.Payments += amount
                            End Select
                        Next
                    Else
                        ' Full amount for other accounts
                        component.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                        enfTotal.Opening += component.Opening

                        For Each row As DataRow In accountGroups(accountID)
                            Dim amount As Decimal = CDec(row("Amount"))
                            Dim transTypeID As Integer = CInt(row("TransTypeID"))
                            Dim drCrID As Integer = CInt(row("DrCrID"))

                            Select Case transTypeID
                                Case 27 ' Receipt
                                    component.Receipts += amount
                                    enfTotal.Receipts += amount
                                Case 29
                                    If drCrID = 2 Then
                                        component.Receipts += amount
                                        enfTotal.Receipts += amount
                                    Else
                                        component.Receipts -= amount
                                        enfTotal.Receipts -= amount
                                    End If
                                Case 14, 30 ' Payment
                                    component.Payments += amount
                                    enfTotal.Payments += amount
                            End Select
                        Next
                    End If

                    component.Balance = component.Opening + component.Receipts - component.Payments
                    enfComponents.Add(component)
                End If
            Next

            enfTotal.Balance = enfTotal.Opening + enfTotal.Receipts - enfTotal.Payments

            ' Add ENF TRUSTFUND main row
            Dim enfRowIndex As Integer = dgvReport.Rows.Add()
            With dgvReport.Rows(enfRowIndex)
                .Cells("colNo").Value = serialNo.ToString()
                .Cells("colExpand").Value = True ' Expandable
                .Cells("colAccount").Value = "ENF TRUSTFUND"
                .Cells("colOpening").Value = enfTotal.Opening
                .Cells("colReceipts").Value = enfTotal.Receipts
                .Cells("colPayments").Value = enfTotal.Payments
                .Cells("colBalance").Value = enfTotal.Balance
                .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
                .DefaultCellStyle.BackColor = Color.LightBlue
                .Tag = "MAIN|ENF|" & TRUST_FUND_KEY
            End With

            ' Add component rows (hidden by default)
            For Each component As AccountTotals In enfComponents
                Dim subRowIndex As Integer = dgvReport.Rows.Add()
                With dgvReport.Rows(subRowIndex)
                    .Cells("colNo").Value = ""
                    .Cells("colExpand").Value = False
                    .Cells("colAccount").Value = "    " & component.AccountName
                    .Cells("colOpening").Value = component.Opening
                    .Cells("colReceipts").Value = component.Receipts
                    .Cells("colPayments").Value = component.Payments
                    .Cells("colBalance").Value = component.Balance
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                    .DefaultCellStyle.BackColor = Color.Lavender
                    .Tag = "SUB|ENF|" & TRUST_FUND_KEY
                    .Visible = False
                End With
            Next

            serialNo += 1
            UpdateGrandTotals(grandTotal, enfTotal)
        End If

        'ITS NOW A NORMAL ACCOUT SO WE DONT NEED THIS

        '' Process THANKSGIVING LOCAL CHURCH (remaining 50% of account 86)
        'If openingBalances.ContainsKey(THANKSGIVING_CHURCH_KEY) Then
        '    Dim thanksgivingTotal As New AccountTotals()
        '    Dim account86ID As Integer = 86

        '    If accountGroups.ContainsKey(account86ID) Then
        '        ' Get remaining 50% of account 86
        '        thanksgivingTotal.Opening = If(openingBalances.ContainsKey(account86ID), openingBalances(account86ID) * 0.5D, 0)

        '        For Each row As DataRow In accountGroups(account86ID)
        '            Dim amount As Decimal = CDec(row("Amount")) * 0.5D
        '            Dim transTypeID As Integer = CInt(row("TransTypeID"))
        '            Dim drCrID As Integer = CInt(row("DrCrID"))

        '            Select Case transTypeID
        '                Case 27 ' Receipt
        '                    thanksgivingTotal.Receipts += amount
        '                Case 29
        '                    If drCrID = 2 Then
        '                        thanksgivingTotal.Receipts += amount
        '                    Else
        '                        thanksgivingTotal.Receipts -= amount
        '                    End If
        '                Case 14, 30 ' Payment
        '                    'thanksgivingTotal.Payments += amount
        '                    'Make this 0 all the time bro
        '                    thanksgivingTotal.Payments += 0

        '            End Select
        '        Next
        '    End If

        '    thanksgivingTotal.Balance = thanksgivingTotal.Opening + thanksgivingTotal.Receipts - thanksgivingTotal.Payments

        '    ' Add Thanksgiving row
        '    Dim thanksRowIndex As Integer = dgvReport.Rows.Add()
        '    With dgvReport.Rows(thanksRowIndex)
        '        .Cells("colNo").Value = serialNo.ToString()
        '        .Cells("colExpand").Value = False
        '        .Cells("colAccount").Value = "THANKSGIVING LOCAL CHURCH"
        '        .Cells("colOpening").Value = thanksgivingTotal.Opening
        '        .Cells("colReceipts").Value = thanksgivingTotal.Receipts
        '        .Cells("colPayments").Value = thanksgivingTotal.Payments
        '        .Cells("colBalance").Value = thanksgivingTotal.Balance
        '        .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
        '        .DefaultCellStyle.BackColor = Color.LightGreen
        '    End With

        '    serialNo += 1
        '    UpdateGrandTotals(grandTotal, thanksgivingTotal)
        'End If

        Return serialNo
    End Function


Private Sub dgvReport_CellContentClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvReport.CellContentClick
        If e.ColumnIndex < 0 OrElse e.RowIndex < 0 Then Exit Sub
        If dgvReport.Columns(e.ColumnIndex).Name <> "colExpand" Then Exit Sub

        Dim row As DataGridViewRow = dgvReport.Rows(e.RowIndex)
        Dim isChecked As Boolean = CBool(row.Cells("colExpand").Value)

        ' Toggle the checkbox
        row.Cells("colExpand").Value = Not isChecked

        ' Handle expansion/collapse
        If row.Tag IsNot Nothing Then
            Dim tagParts() As String = row.Tag.ToString().Split("|"c)
            Dim rowType As String = tagParts(0)
            Dim rowID As String = If(tagParts.Length > 1, tagParts(1), "")

            If rowType = "MAIN" Then
                ' For both ENF and regular accounts
                For Each childRow As DataGridViewRow In dgvReport.Rows
                    If childRow.Tag IsNot Nothing AndAlso childRow.Tag.ToString().StartsWith("SUB|" & rowID) Then
                        childRow.Visible = Not isChecked
                    End If
                Next
            End If
        End If

        dgvReport.Refresh()
    End Sub

    Private Sub AddRowFromData(ByVal row As DataRow, ByVal serialNo As Integer, ByRef total As AccountTotals)
        Dim opening As Decimal = Convert.ToDecimal(row("OpeningBalance"))
        Dim receipts As Decimal = Convert.ToDecimal(row("Receipts"))
        Dim payments As Decimal = Convert.ToDecimal(row("Payments"))
        Dim balance As Decimal = Convert.ToDecimal(row("Balance"))

        Dim gridRow As New DataGridViewRow()
        gridRow.CreateCells(dgvReport)
        gridRow.Cells(0).Value = serialNo
        gridRow.Cells(1).Value = row("AccountName").ToString()
        gridRow.Cells(2).Value = FormatNumber(opening, 2)
        gridRow.Cells(3).Value = FormatNumber(receipts, 2)
        gridRow.Cells(4).Value = FormatNumber(payments, 2)
        gridRow.Cells(5).Value = FormatNumber(balance, 2)
        dgvReport.Rows.Add(gridRow)

        ' Update totals
        total.Opening += opening
        total.Receipts += receipts
        total.Payments += payments
        total.Balance += balance
    End Sub

    Private Function ProcessBusinessFunds(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
        ' 1. Process ENF TRUSTFUND (using existing special account logic)
        If openingBalances.ContainsKey(TRUST_FUND_KEY) Then
            serialNo = ProcessENFTrustFund(serialNo, grandTotal)
        End If

        ' 2. Church Budget Fund Trust (AccountID = 3)
        Dim churchBudgetTotal As AccountTotals = ProcessSingleAccount(3, "Church Budget Fund Trust")
        If churchBudgetTotal IsNot Nothing Then
            AddAccountRow(serialNo, "Church Budget Fund Trust", churchBudgetTotal)
            UpdateGrandTotals(grandTotal, churchBudgetTotal)
            serialNo += 1
        End If

        ' 3. Development Fund (AccountID = 107)
        Dim devFundTotal As AccountTotals = ProcessSingleAccount(107, "Development Fund")
        If devFundTotal IsNot Nothing Then
            AddAccountRow(serialNo, "Development Fund", devFundTotal)
            UpdateGrandTotals(grandTotal, devFundTotal)
            serialNo += 1
        End If

        ' 4. OTHER CHURCH FUNDS (sum of AccountTypeID = 5, excluding AccountID 2 and 89)
        Dim otherFundsTotal As AccountTotals = CalculateOtherChurchFunds()
        If otherFundsTotal IsNot Nothing Then
            AddAccountRow(serialNo, "OTHER CHURCH FUNDS", otherFundsTotal)
            UpdateGrandTotals(grandTotal, otherFundsTotal)
            serialNo += 1
        End If

        Return serialNo
    End Function

    Private Sub LoadItemsIntoPanel()
        Dim xOffset As Integer = 10
        Dim yOffset As Integer = 10
        Dim spacing As Integer = 200 ' Make spacing wider for fund names
        Dim maxPerRow As Integer = 1
        Dim counter As Integer = 0

        If Not Me.BusinessFundsReport.Checked Then maxPerRow = 5

        Dim panelControl As Panel = CType(Me.Controls.Find("ItemsPanel", True)(0), Panel)
        panelControl.Controls.Clear()

        Dim items As New List(Of KeyValuePair(Of Integer, String))()

        If Me.BusinessFundsReport.Checked Then
            ' Hardcoded Group Accounts
            ' Use negative IDs or constants to distinguish group types later if needed

            ' Convention: Use custom negative IDs to distinguish from real ItemIDs
            items.Add(New KeyValuePair(Of Integer, String)(-1, "ENF TRUSTFUNDS"))
            items.Add(New KeyValuePair(Of Integer, String)(-2, "CHURCH BUDGET FUNDS"))
            items.Add(New KeyValuePair(Of Integer, String)(-3, "DEVELOPMENT FUNDS"))
            items.Add(New KeyValuePair(Of Integer, String)(-4, "OTHER CHURCH FUNDS"))

        Else
            ' Load real item-level accounts from ActivityContributionsQuery
            Using conn As New OleDbConnection(GetConString())
                conn.Open()
                Using cmd As New OleDbCommand("SELECT DISTINCT ItemID, ItemName, ItemCode FROM ActivityContributionsQuery WHERE ItemID > 0", conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            items.Add(New KeyValuePair(Of Integer, String)(reader("ItemID"), reader("ItemCode").ToString()))
                        End While
                    End Using
                End Using
            End Using

            ' Add "All Funds" if not in BusinessFundsReport
            items.Insert(0, New KeyValuePair(Of Integer, String)(0, "All Funds"))
        End If

        ' Create checkboxes dynamically
        For Each item As KeyValuePair(Of Integer, String) In items
            Dim chk As New CheckBox With {
                .Text = item.Value,
                .Tag = item.Key,
                .AutoSize = True,
                .Location = New Point(xOffset, yOffset)
            }
            panelControl.Controls.Add(chk)

            counter += 1
            If counter Mod maxPerRow = 0 Then
                xOffset = 10
                yOffset += 30
            Else
                xOffset += spacing
            End If
        Next
    End Sub

    Private Function ProcessENFTrustFund(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
        ' This is your existing ENF TrustFund processing logic
        Dim enfTotal As New AccountTotals()
        Dim enfComponents As New List(Of AccountTotals)()

        ' Calculate components and totals
        For Each accountID As Integer In ThanksgivingENFAccounts
            If accountGroups.ContainsKey(accountID) Then
                Dim component As New AccountTotals()
                component.AccountName = accountGroups(accountID)(0)("Account").ToString()

                ' Special handling for account 86 (Thanksgiving)
                If accountID = 86 Then
                    component.AccountName = "Thanksgiving ENF Funds"
                    ' Take 50% for ENF
                    component.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID) * 1D, 0)
                    enfTotal.Opening += component.Opening

                    For Each row As DataRow In accountGroups(accountID)
                        Dim amount As Decimal = CDec(row("Amount")) * 1
                        Dim transTypeID As Integer = CInt(row("TransTypeID"))
                        Dim drCrID As Integer = CInt(row("DrCrID"))

                        Select Case transTypeID
                            Case 27 ' Receipt
                                component.Receipts += amount
                                enfTotal.Receipts += amount
                            Case 29
                                If drCrID = 2 Then
                                    component.Receipts += amount
                                    enfTotal.Receipts += amount
                                Else
                                    component.Receipts -= amount
                                    enfTotal.Receipts -= amount
                                End If
                            Case 14, 30 ' Payment
                                component.Payments += amount
                                enfTotal.Payments += amount
                        End Select
                    Next
                Else
                    ' Full amount for other accounts
                    component.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                    enfTotal.Opening += component.Opening

                    For Each row As DataRow In accountGroups(accountID)
                        Dim amount As Decimal = CDec(row("Amount"))
                        Dim transTypeID As Integer = CInt(row("TransTypeID"))
                        Dim drCrID As Integer = CInt(row("DrCrID"))

                        Select Case transTypeID
                            Case 27 ' Receipt
                                component.Receipts += amount
                                enfTotal.Receipts += amount
                            Case 29
                                If drCrID = 2 Then
                                    component.Receipts += amount
                                    enfTotal.Receipts += amount
                                Else
                                    component.Receipts -= amount
                                    enfTotal.Receipts -= amount
                                End If
                            Case 14, 30 ' Payment
                                component.Payments += amount
                                enfTotal.Payments += amount
                        End Select
                    Next
                End If

                component.Balance = component.Opening + component.Receipts - component.Payments
                enfComponents.Add(component)
            End If
        Next

        enfTotal.Balance = enfTotal.Opening + enfTotal.Receipts - enfTotal.Payments

        ' Add ENF TRUSTFUND main row
        Dim enfRowIndex As Integer = dgvReport.Rows.Add()
        With dgvReport.Rows(enfRowIndex)
            .Cells("colNo").Value = serialNo.ToString()
            .Cells("colExpand").Value = True ' Expandable
            .Cells("colAccount").Value = "ENF TRUSTFUND"
            .Cells("colOpening").Value = enfTotal.Opening
            .Cells("colReceipts").Value = enfTotal.Receipts
            .Cells("colPayments").Value = enfTotal.Payments
            .Cells("colBalance").Value = enfTotal.Balance
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightBlue
            .Tag = "MAIN|ENF|" & TRUST_FUND_KEY
        End With

        ' Add component rows (hidden by default)
        For Each component As AccountTotals In enfComponents
            Dim subRowIndex As Integer = dgvReport.Rows.Add()
            With dgvReport.Rows(subRowIndex)
                .Cells("colNo").Value = ""
                .Cells("colExpand").Value = False
                .Cells("colAccount").Value = "    " & component.AccountName
                .Cells("colOpening").Value = component.Opening
                .Cells("colReceipts").Value = component.Receipts
                .Cells("colPayments").Value = component.Payments
                .Cells("colBalance").Value = component.Balance
                .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                .DefaultCellStyle.BackColor = Color.Lavender
                .Tag = "SUB|ENF|" & TRUST_FUND_KEY
                .Visible = False
            End With
        Next

        UpdateGrandTotals(grandTotal, enfTotal)
        Return serialNo + 1
    End Function

    Private Function ProcessSingleAccount(ByVal accountID As Integer, ByVal accountName As String) As AccountTotals

        If Not accountGroups.ContainsKey(accountID) Then Return Nothing

        Dim result As New AccountTotals()
        result.AccountName = accountName
        result.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)

        For Each row As DataRow In accountGroups(accountID)
            Dim amount As Decimal = CDec(row("Amount"))
            Dim transTypeID As Integer = CInt(row("TransTypeID"))
            Dim drCrID As Integer = CInt(row("DrCrID"))

            Select Case transTypeID
                Case 27 ' Receipt
                    result.Receipts += amount
                Case 29
                    If drCrID = 2 Then
                        result.Receipts += amount
                    Else
                        result.Receipts -= amount
                    End If
                Case 14, 30 ' Payment
                    result.Payments += amount
            End Select
        Next

        result.Balance = result.Opening + result.Receipts - result.Payments
        Return result
    End Function

    Private Function CalculateOtherChurchFunds() As AccountTotals
        Dim result As New AccountTotals()
        Dim hasData As Boolean = False
        Dim excludedAccounts As New List(Of Integer)({84, 85, 86, 87, 88, 2, 89, 3, 107}) ' Accounts to exclude

        ' First process regular accounts (excluding special ones)
        For Each accountID As Integer In accountGroups.Keys
            Dim row As DataRow = accountGroups(accountID)(0)
            ' Dim accountTypeID As Integer = CInt(row("AccountTypeID"))

            ' Check if account meets criteria (AccountTypeID = 5 and not in excluded list)
            If Not excludedAccounts.Contains(accountID) Then
                hasData = True
                Dim accountTotal As AccountTotals = ProcessSingleAccount(accountID, row("Account").ToString())

                result.Opening += accountTotal.Opening
                result.Receipts += accountTotal.Receipts
                result.Payments += accountTotal.Payments
                result.Balance += accountTotal.Balance
            End If
        Next


        Return If(hasData, result, Nothing)
    End Function

    Private Sub AddAccountRow(ByVal serialNo As Integer, ByVal accountName As String, ByVal totals As AccountTotals)
        Dim rowIndex As Integer = dgvReport.Rows.Add()
        With dgvReport.Rows(rowIndex)
            .Cells("colNo").Value = serialNo.ToString()
            .Cells("colAccount").Value = accountName
            .Cells("colOpening").Value = totals.Opening
            .Cells("colReceipts").Value = totals.Receipts
            .Cells("colPayments").Value = totals.Payments
            .Cells("colBalance").Value = totals.Balance
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
        End With
    End Sub

    Private Function ProcessRegularAccounts(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer

        For Each accountID As Integer In accountGroups.Keys

            ' Skip if: special account, subaccount, or ENF component
            If Not TrustFundAccounts.Contains(accountID) AndAlso _
               Not accountHierarchy.ContainsKey(accountID) AndAlso _
               Not ThanksgivingENFAccounts.Contains(accountID) Then
                Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                Dim mainValues As AccountTotals = CalculateMainAccountOnly(accountID)
                Dim subValues As List(Of AccountTotals) = CalculateSubAccountsOnly(accountID)
                Dim hasSubAccounts As Boolean = (subValues.Count > 0)
                Dim combinedValues As AccountTotals = CombineAccountValues(mainValues, subValues)

                ' Add main account row
                Dim rowIndex As Integer = dgvReport.Rows.Add()
                With dgvReport.Rows(rowIndex)
                    .Cells("colNo").Value = serialNo.ToString()
                    .Cells("colExpand").Value = hasSubAccounts
                    .Cells("colAccount").Value = accountName
                    .Cells("colOpening").Value = combinedValues.Opening
                    .Cells("colReceipts").Value = combinedValues.Receipts
                    .Cells("colPayments").Value = combinedValues.Payments
                    .Cells("colBalance").Value = combinedValues.Balance

                    If hasSubAccounts Then
                        .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
                        .DefaultCellStyle.BackColor = Color.LightYellow
                        .Tag = "MAIN|" & accountID ' Changed to use accountID instead of "REGULAR"
                        ' Store values for toggling
                        .Cells("colOpening").Tag = mainValues.Opening
                        .Cells("colReceipts").Tag = mainValues.Receipts
                        .Cells("colPayments").Tag = mainValues.Payments
                        .Cells("colBalance").Tag = mainValues.Balance
                    Else
                        .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Regular)
                    End If
                End With

                ' Add subaccounts if they exist
                For Each subAccount As AccountTotals In subValues
                    Dim subRowIndex As Integer = dgvReport.Rows.Add()
                    With dgvReport.Rows(subRowIndex)
                        .Cells("colNo").Value = ""
                        .Cells("colExpand").Value = False
                        .Cells("colAccount").Value = "    " & subAccount.AccountName
                        .Cells("colOpening").Value = subAccount.Opening
                        .Cells("colReceipts").Value = subAccount.Receipts
                        .Cells("colPayments").Value = subAccount.Payments
                        .Cells("colBalance").Value = subAccount.Balance
                        .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                        .DefaultCellStyle.BackColor = Color.Lavender
                        .Tag = "SUB|" & accountID ' Changed to use accountID instead of "REGULAR"
                        .Visible = False
                    End With
                Next

                serialNo += 1
                UpdateGrandTotals(grandTotal, combinedValues)
            End If
        Next

        Return serialNo
    End Function



    Public Class FinancialReportForm
        Inherits Form

        ' Constants
        Private Const TRUST_FUND_KEY As Integer = -1
        Private Const THANKSGIVING_CHURCH_KEY As Integer = -2
        Private ReadOnly TrustFundAccounts As Integer() = {84, 85, 86, 87, 88}
        Private ReadOnly ThanksgivingENFAccounts As Integer() = {84, 86, 87, 88}

        ' Form controls
        Private WithEvents dgvReport As DataGridView
        Private WithEvents cboDisplay As ComboBox
        Private WithEvents btnGenerate As Button
        Private WithEvents btnShowChart As Button
        Private WithEvents OptInCheckBox As CheckBox
        Private WithEvents BusinessFundsReport As CheckBox
        Private WithEvents YearsGroupBox As GroupBox
        Private WithEvents MonthsGroupBox As GroupBox
        Private WithEvents StartDateDateTimePicker As DateTimePicker
        Private WithEvents EndDateDateTimePicker As DateTimePicker
        Private WithEvents CompareYearsCheckBox As CheckBox

        ' Data structures
        Private openingBalances As Dictionary(Of Integer, Decimal)
        Private accountHierarchy As Dictionary(Of Integer, Integer)
        Private accountGroups As Dictionary(Of Integer, DataRow())



        '======================================================================
        ' DATA RETRIEVAL METHODS (YOUR EXISTING WORKING CODE)
        '======================================================================

        Private Function GetOpeningBalances2() As Dictionary(Of Integer, Decimal)
            ' Your existing implementation remains exactly the same
            Dim balances As New Dictionary(Of Integer, Decimal)
            Dim connectionString As String = GetConString()

            Dim handleIndividually As Boolean = OptInCheckBox.Checked
            Dim isJan1_2025 As Boolean = (StartDateDateTimePicker.Value.Date = New DateTime(2025, 1, 1))

            Dim query As String
            If isJan1_2025 Then
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE (Dated = @StartDate AND TransTypeID = 16 And AccountID NOT IN (2, 89)) OR Dated < @StartDate"
            Else
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE AccountID NOT IN (2, 89) And Dated < @StartDate"
            End If

            If Not handleIndividually Then
                For Each accountId As Integer In TrustFundAccounts
                    balances(accountId) = 0
                Next
            End If

            Using conn As New OleDbConnection(connectionString)
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", StartDateDateTimePicker.Value.Date)
                    conn.Open()
                    Dim reader As OleDbDataReader = cmd.ExecuteReader()

                    If Not handleIndividually Then
                        balances(TRUST_FUND_KEY) = 0
                        balances(THANKSGIVING_CHURCH_KEY) = 0
                    End If

                    While reader.Read()
                        Dim accountID As Integer = CInt(reader("AccountID"))
                        Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                        Dim amount As Decimal = CDec(reader("Amount"))
                        Dim drCrID As Integer = If(IsDBNull(reader("DrCrID")), 0, CInt(reader("DrCrID")))

                        Dim adjustedAmount As Decimal = 0
                        Select Case transTypeID
                            Case 16, 27
                                If transTypeID = 16 Then
                                    adjustedAmount = If(drCrID = 1, -amount, amount)
                                Else
                                    adjustedAmount = amount
                                End If
                            Case 14, 30
                                adjustedAmount = -amount
                            Case 29
                                adjustedAmount = If(drCrID = 2, amount, -amount)
                        End Select

                        If balances.ContainsKey(accountID) Then
                            balances(accountID) += adjustedAmount
                        Else
                            balances(accountID) = adjustedAmount
                        End If
                    End While

                    If Not handleIndividually Then
                        Try
                            Dim trustFundValue As Decimal = 0
                            If balances.ContainsKey(84) Then trustFundValue += balances(84)
                            If balances.ContainsKey(88) Then trustFundValue += balances(88)
                            If balances.ContainsKey(87) Then trustFundValue += balances(87)
                            If balances.ContainsKey(86) Then trustFundValue += (balances(86) / 2)
                            balances(TRUST_FUND_KEY) = trustFundValue

                            balances(THANKSGIVING_CHURCH_KEY) = If(balances.ContainsKey(86), balances(86) / 2, 0)
                        Catch ex As Exception
                            balances(TRUST_FUND_KEY) = 0
                            balances(THANKSGIVING_CHURCH_KEY) = 0
                        End Try
                    End If
                End Using
            End Using

            Return balances
        End Function

        Private Function GetAccountHierarchy2(ByVal dt As DataTable) As Dictionary(Of Integer, Integer)
            ' Your existing implementation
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

        Private Function GroupDataByAccount2(ByVal dt As DataTable) As Dictionary(Of Integer, DataRow())
            ' Your existing implementation
            Dim groups As New Dictionary(Of Integer, DataRow())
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

        '======================================================================
        ' PROCESSING METHODS (UPDATED FOR FLEXIBLE VIEWS)
        '======================================================================

        Private Sub ProcessContributionDataHY(ByVal dt As DataTable)
            openingBalances = GetOpeningBalances2()
            accountHierarchy = GetAccountHierarchy2(dt)
            accountGroups = GroupDataByAccount2(dt)

            dgvReport.Rows.Clear()
            SetupDataGridViewColumns()

            Dim serialNo As Integer = 1
            Dim grandTotal As New AccountTotals()

            If BusinessFundsReport.Checked Then
                serialNo = ProcessBusinessFunds(serialNo, grandTotal)
            Else
                serialNo = ProcessSpecialAccounts(serialNo, grandTotal)
                serialNo = ProcessRegularAccounts(serialNo, grandTotal)
            End If

            AddTotalsRow(grandTotal)
            btnShowChart.Visible = (dgvReport.Rows.Count > 0)
        End Sub

        Private Sub SetupDataGridViewColumns()

            ' Column 1: Serial Number
            Dim colNo As New DataGridViewTextBoxColumn()
            colNo.Name = "colNo"
            colNo.HeaderText = "S/No"
            colNo.Width = 50
            dgvReport.Columns.Add(colNo)

            ' Column 2: Expand Column (no header)
            Dim colExpand As New DataGridViewTextBoxColumn()
            colExpand.Name = "colExpand"
            colExpand.HeaderText = ""
            colExpand.Width = 30
            dgvReport.Columns.Add(colExpand)

            ' Column 3: Account
            Dim colAccount As New DataGridViewTextBoxColumn()
            colAccount.Name = "colAccount"
            colAccount.HeaderText = "Account"
            colAccount.Width = 200
            dgvReport.Columns.Add(colAccount)

            Select Case cboDisplay.SelectedIndex
                Case 0 ' Receipts Only
                    AddReceiptsColumns()
                Case 1 ' Expenses Only
                    AddExpensesColumns()
                Case 2 ' Receipts vs Expenses
                    AddComparisonColumns()
            End Select

            ' Style the columns
            For Each col As DataGridViewColumn In dgvReport.Columns
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                If col.Name <> "colAccount" Then
                    col.DefaultCellStyle.Format = "#,##0.00"
                End If
            Next
        End Sub

        Private Sub AddReceiptsColumns()
            dgvReport.Columns.Add("colOpening", "Opening")

            For Each month As String In GetSelectedMonthNames()
                Dim col As New DataGridViewTextBoxColumn()
                col.Name = "colR_" & month
                col.HeaderText = month
                dgvReport.Columns.Add(col)
            Next

            dgvReport.Columns.Add("colTotalReceipts", "Total")
        End Sub

        Private Sub AddExpensesColumns()
            For Each month As String In GetSelectedMonthNames()
                Dim col As New DataGridViewTextBoxColumn()
                col.Name = "colP_" & month
                col.HeaderText = month
                dgvReport.Columns.Add(col)
            Next

            dgvReport.Columns.Add("colTotalPayments", "Total")
        End Sub

        Private Sub AddComparisonColumns()
            dgvReport.Columns.Add("colOpening", "Opening")

            For Each month As String In GetSelectedMonthNames()
                ' Receipts column
                Dim rCol As New DataGridViewTextBoxColumn()
                rCol.Name = "colR_" & month
                rCol.HeaderText = month & " (R)"
                dgvReport.Columns.Add(rCol)

                ' Payments column
                Dim pCol As New DataGridViewTextBoxColumn()
                pCol.Name = "colP_" & month
                pCol.HeaderText = month & " (P)"
                dgvReport.Columns.Add(pCol)

                ' Difference column
                Dim dCol As New DataGridViewTextBoxColumn()
                dCol.Name = "colD_" & month
                dCol.HeaderText = month & " (D)"
                dgvReport.Columns.Add(dCol)
            Next

            dgvReport.Columns.Add("colTotalReceipts", "Total R")
            dgvReport.Columns.Add("colTotalPayments", "Total P")
            dgvReport.Columns.Add("colTotalDifference", "Total D")
        End Sub

        Private Function ProcessBusinessFunds(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
            If openingBalances.ContainsKey(TRUST_FUND_KEY) Then
                serialNo = ProcessENFTrustFund(serialNo, grandTotal)
            End If

            Dim churchBudgetTotal As AccountTotals = ProcessSingleAccount(3, "Church Budget Fund Trust")
            If churchBudgetTotal IsNot Nothing Then
                AddAccountRow(serialNo, "Church Budget Fund Trust", churchBudgetTotal)
                UpdateGrandTotals(grandTotal, churchBudgetTotal)
                serialNo += 1
            End If

            Dim devFundTotal As AccountTotals = ProcessSingleAccount(107, "Development Fund")
            If devFundTotal IsNot Nothing Then
                AddAccountRow(serialNo, "Development Fund", devFundTotal)
                UpdateGrandTotals(grandTotal, devFundTotal)
                serialNo += 1
            End If

            Dim otherFundsTotal As AccountTotals = CalculateOtherChurchFunds()
            If otherFundsTotal IsNot Nothing Then
                AddAccountRow(serialNo, "OTHER CHURCH FUNDS", otherFundsTotal)
                UpdateGrandTotals(grandTotal, otherFundsTotal)
                serialNo += 1
            End If

            Return serialNo
        End Function

        Private Function ProcessENFTrustFund(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
            Dim enfTotal As New AccountTotals()
            Dim enfComponents As New List(Of AccountTotals)()

            For Each accountID As Integer In ThanksgivingENFAccounts
                If accountGroups.ContainsKey(accountID) Then
                    Dim component As New AccountTotals()
                    component.AccountName = accountGroups(accountID)(0)("Account").ToString()

                    If accountID = 86 Then
                        component.AccountName = "Thanksgiving ENF Funds"
                        component.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID) * 0.5D, 0)
                        enfTotal.Opening += component.Opening

                        For Each row As DataRow In accountGroups(accountID)
                            Dim amount As Decimal = CDec(row("Amount")) * 0.5D
                            Dim transTypeID As Integer = CInt(row("TransTypeID"))
                            Dim drCrID As Integer = CInt(row("DrCrID"))

                            Select Case transTypeID
                                Case 27, 29
                                    If transTypeID = 29 AndAlso drCrID = 1 Then
                                        component.Receipts -= amount
                                        enfTotal.Receipts -= amount
                                    Else
                                        component.Receipts += amount
                                        enfTotal.Receipts += amount
                                    End If
                                Case 14, 30
                                    component.Payments += amount
                                    enfTotal.Payments += amount
                            End Select
                        Next
                    Else
                        component.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                        enfTotal.Opening += component.Opening

                        For Each row As DataRow In accountGroups(accountID)
                            Dim amount As Decimal = CDec(row("Amount"))
                            Dim transTypeID As Integer = CInt(row("TransTypeID"))
                            Dim drCrID As Integer = CInt(row("DrCrID"))

                            Select Case transTypeID
                                Case 27, 29
                                    If transTypeID = 29 AndAlso drCrID = 1 Then
                                        component.Receipts -= amount
                                        enfTotal.Receipts -= amount
                                    Else
                                        component.Receipts += amount
                                        enfTotal.Receipts += amount
                                    End If
                                Case 14, 30
                                    component.Payments += amount
                                    enfTotal.Payments += amount
                            End Select
                        Next
                    End If

                    component.Balance = component.Opening + component.Receipts - component.Payments
                    enfComponents.Add(component)
                End If
            Next

            enfTotal.Balance = enfTotal.Opening + enfTotal.Receipts - enfTotal.Payments
            AddAccountRow(serialNo, "ENF TRUSTFUND", enfTotal, True)


            For Each component As AccountTotals In enfComponents
                AddSubAccountRow(component, "ENF")
            Next

            UpdateGrandTotals(grandTotal, enfTotal)
            Return serialNo + 1
        End Function

        Private Function ProcessSingleAccount(ByVal accountID As Integer, ByVal accountName As String) As AccountTotals
            If Not accountGroups.ContainsKey(accountID) Then Return Nothing

            Dim result As New AccountTotals()
            result.AccountName = accountName
            result.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)

            For Each row As DataRow In accountGroups(accountID)
                Dim amount As Decimal = CDec(row("Amount"))
                Dim transTypeID As Integer = CInt(row("TransTypeID"))
                Dim drCrID As Integer = CInt(row("DrCrID"))

                Select Case transTypeID
                    Case 27
                        result.Receipts += amount
                    Case 29
                        result.Receipts += If(drCrID = 2, amount, -amount)
                    Case 14, 30
                        result.Payments += amount
                End Select
            Next

            result.Balance = result.Opening + result.Receipts - result.Payments
            Return result
        End Function

        Private Function CalculateOtherChurchFunds() As AccountTotals
            Dim result As New AccountTotals()
            Dim hasData As Boolean = False
            Dim excludedAccounts As New List(Of Integer)({84, 85, 86, 87, 88, 2, 89, 3, 107})

            For Each accountID As Integer In accountGroups.Keys
                Dim row As DataRow = accountGroups(accountID)(0)
                If Not excludedAccounts.Contains(accountID) Then
                    hasData = True
                    Dim accountTotal As AccountTotals = ProcessSingleAccount(accountID, row("Account").ToString())
                    result.Opening += accountTotal.Opening
                    result.Receipts += accountTotal.Receipts
                    result.Payments += accountTotal.Payments
                    result.Balance += accountTotal.Balance
                End If
            Next

            If accountGroups.ContainsKey(86) Then
                hasData = True
                Dim thanksgivingTotal As New AccountTotals()
                thanksgivingTotal.Opening = If(openingBalances.ContainsKey(86), openingBalances(86) * 0.5D, 0)
                result.Opening += thanksgivingTotal.Opening

                For Each row As DataRow In accountGroups(86)
                    Dim amount As Decimal = CDec(row("Amount")) * 0.5D
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    Select Case transTypeID
                        Case 27, 29
                            thanksgivingTotal.Receipts += If(transTypeID = 29 AndAlso drCrID = 1, -amount, amount)
                        Case 14, 30
                            thanksgivingTotal.Payments += amount
                    End Select
                Next

                result.Receipts += thanksgivingTotal.Receipts
                result.Payments += thanksgivingTotal.Payments
                result.Balance += (thanksgivingTotal.Opening + thanksgivingTotal.Receipts - thanksgivingTotal.Payments)
            End If

            Return If(hasData, result, Nothing)
        End Function

        Private Function ProcessSpecialAccounts(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
            ' Process Thanksgiving Church (50% of account 86)
            If openingBalances.ContainsKey(THANKSGIVING_CHURCH_KEY) AndAlso accountGroups.ContainsKey(86) Then
                Dim thanksgivingTotal As New AccountTotals()
                thanksgivingTotal.AccountName = "THANKSGIVING LOCAL CHURCH"
                thanksgivingTotal.Opening = openingBalances(THANKSGIVING_CHURCH_KEY)

                For Each row As DataRow In accountGroups(86)
                    Dim amount As Decimal = CDec(row("Amount")) * 0.5D
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    Select Case transTypeID
                        Case 27, 29
                            If transTypeID = 29 AndAlso drCrID = 1 Then
                                thanksgivingTotal.Receipts -= amount
                            Else
                                thanksgivingTotal.Receipts += amount
                            End If
                        Case 14, 30
                            thanksgivingTotal.Payments += amount
                    End Select
                Next

                thanksgivingTotal.Balance = thanksgivingTotal.Opening + thanksgivingTotal.Receipts - thanksgivingTotal.Payments
                AddAccountRow(serialNo, thanksgivingTotal.AccountName, thanksgivingTotal)
                UpdateGrandTotals(grandTotal, thanksgivingTotal)
                serialNo += 1
            End If

            Return serialNo
        End Function

        Private Function ProcessRegularAccounts(ByVal serialNo As Integer, ByRef grandTotal As AccountTotals) As Integer
            For Each accountID As Integer In accountGroups.Keys
                If Not TrustFundAccounts.Contains(accountID) AndAlso _
                   Not accountHierarchy.ContainsKey(accountID) AndAlso _
                   Not ThanksgivingENFAccounts.Contains(accountID) Then

                    Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                    Dim mainValues As AccountTotals = CalculateMainAccountOnly(accountID)
                    Dim subValues As List(Of AccountTotals) = CalculateSubAccountsOnly(accountID)
                    Dim hasSubAccounts As Boolean = (subValues.Count > 0)
                    Dim combinedValues As AccountTotals = CombineAccountValues(mainValues, subValues)

                    AddAccountRow(serialNo, accountName, combinedValues, hasSubAccounts)

                   
                    For Each subAccount As AccountTotals In subValues
                        AddSubAccountRow(subAccount, accountID.ToString())
                    Next
                    serialNo += 1
                    UpdateGrandTotals(grandTotal, combinedValues)
                End If
            Next

            Return serialNo
        End Function

        Private Function CalculateMainAccountOnly(ByVal accountID As Integer) As AccountTotals
            Dim result As New AccountTotals()
            result.AccountName = accountGroups(accountID)(0)("Account").ToString()
            result.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)

            For Each row As DataRow In accountGroups(accountID)
                If Not CBool(row("SubAccount")) Then
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    Select Case transTypeID
                        Case 27, 29
                            If transTypeID = 29 AndAlso drCrID = 1 Then
                                result.Receipts -= amount
                            Else
                                result.Receipts += amount
                            End If
                        Case 14, 30
                            result.Payments += amount
                    End Select
                End If
            Next

            result.Balance = result.Opening + result.Receipts - result.Payments
            Return result
        End Function

        Private Function CalculateSubAccountsOnly(ByVal accountID As Integer) As List(Of AccountTotals)
            Dim results As New List(Of AccountTotals)()
            Dim subAccountIDs As New List(Of Integer)()

            ' Find all subaccounts for this main account
            For Each kvp As KeyValuePair(Of Integer, Integer) In accountHierarchy
                If kvp.Value = accountID Then
                    subAccountIDs.Add(kvp.Key)
                End If
            Next

            ' Process each subaccount
            For Each subID As Integer In subAccountIDs
                If accountGroups.ContainsKey(subID) Then
                    Dim subResult As New AccountTotals()
                    subResult.AccountName = accountGroups(subID)(0)("Account").ToString()
                    subResult.Opening = If(openingBalances.ContainsKey(subID), openingBalances(subID), 0)

                    For Each row As DataRow In accountGroups(subID)
                        Dim amount As Decimal = CDec(row("Amount"))
                        Dim transTypeID As Integer = CInt(row("TransTypeID"))
                        Dim drCrID As Integer = CInt(row("DrCrID"))

                        Select Case transTypeID
                            Case 27, 29
                                If transTypeID = 29 AndAlso drCrID = 1 Then
                                    subResult.Receipts -= amount
                                Else
                                    subResult.Receipts += amount
                                End If
                            Case 14, 30
                                subResult.Payments += amount
                        End Select
                    Next

                    subResult.Balance = subResult.Opening + subResult.Receipts - subResult.Payments
                    results.Add(subResult)
                End If
            Next

            Return results
        End Function

        Private Function CombineAccountValues(ByVal main As AccountTotals, ByVal subs As List(Of AccountTotals)) As AccountTotals
            Dim combined As New AccountTotals()
            combined.AccountName = main.AccountName
            combined.Opening = main.Opening
            combined.Receipts = main.Receipts
            combined.Payments = main.Payments

            For Each subAccount As AccountTotals In subs
                combined.Opening += subAccount.Opening
                combined.Receipts += subAccount.Receipts
                combined.Payments += subAccount.Payments
            Next
            combined.Balance = combined.Opening + combined.Receipts - combined.Payments
            Return combined
        End Function

        Private Sub AddAccountRow(ByVal serialNo As Integer, ByVal accountName As String,
                                 ByVal totals As AccountTotals, Optional ByVal hasSubAccounts As Boolean = False)
            Dim rowIndex As Integer = dgvReport.Rows.Add()
            With dgvReport.Rows(rowIndex)
                .Cells("colNo").Value = serialNo.ToString()
                .Cells("colExpand").Value = hasSubAccounts
                .Cells("colAccount").Value = accountName

                Select Case cboDisplay.SelectedIndex
                    Case 0 ' Receipts Only
                        .Cells("colOpening").Value = totals.Opening
                        For i As Integer = 0 To GetSelectedMonthNames().Count - 1
                            .Cells(4 + i).Value = GetMonthlyAmount(totals, i + 1, True)
                        Next
                        .Cells("colTotalReceipts").Value = totals.Receipts

                    Case 1 ' Expenses Only
                        For i As Integer = 0 To GetSelectedMonthNames().Count - 1
                            .Cells(3 + i).Value = GetMonthlyAmount(totals, i + 1, False)
                        Next
                        .Cells("colTotalPayments").Value = totals.Payments

                    Case 2 ' Comparison
                        .Cells("colOpening").Value = totals.Opening
                        Dim monthIndex As Integer = 0
                        For Each month As String In GetSelectedMonthNames()
                            .Cells(4 + (monthIndex * 3)).Value = GetMonthlyAmount(totals, monthIndex + 1, True)
                            .Cells(5 + (monthIndex * 3)).Value = GetMonthlyAmount(totals, monthIndex + 1, False)

                            Dim diff As Decimal = GetMonthlyAmount(totals, monthIndex + 1, True) - _
                                                  GetMonthlyAmount(totals, monthIndex + 1, False)

                            .Cells(6 + (monthIndex * 3)).Value = diff

                            If diff < 0 Then
                                .Cells(6 + (monthIndex * 3)).Style.ForeColor = Color.Red
                            Else
                                .Cells(6 + (monthIndex * 3)).Style.ForeColor = Color.Green
                            End If

                            monthIndex += 1
                        Next

                        .Cells("colTotalReceipts").Value = totals.Receipts
                        .Cells("colTotalPayments").Value = totals.Payments
                        .Cells("colTotalDifference").Value = totals.Receipts - totals.Payments
                End Select

                If hasSubAccounts Then
                    .DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Bold)
                    .DefaultCellStyle.BackColor = Color.LightYellow
                    .Tag = "MAIN|" & accountName
                End If
            End With
        End Sub

        Private Sub AddSubAccountRow(ByVal subAccount As AccountTotals, ByVal parentKey As String)
            Dim rowIndex As Integer = dgvReport.Rows.Add()
            With dgvReport.Rows(rowIndex)
                .Cells("colNo").Value = ""
                .Cells("colExpand").Value = False
                .Cells("colAccount").Value = "    " & subAccount.AccountName

                Select Case cboDisplay.SelectedIndex
                    Case 0 ' Receipts Only
                        .Cells("colOpening").Value = subAccount.Opening
                        For i As Integer = 0 To GetSelectedMonthNames().Count - 1
                            .Cells(4 + i).Value = GetMonthlyAmount(subAccount, i + 1, True)
                        Next
                        .Cells("colTotalReceipts").Value = subAccount.Receipts

                    Case 1 ' Expenses Only
                        For i As Integer = 0 To GetSelectedMonthNames().Count - 1
                            .Cells(3 + i).Value = GetMonthlyAmount(subAccount, i + 1, False)
                        Next
                        .Cells("colTotalPayments").Value = subAccount.Payments

                    Case 2 ' Comparison
                        .Cells("colOpening").Value = subAccount.Opening
                        Dim monthIndex As Integer = 0
                        For Each month As String In GetSelectedMonthNames()
                            .Cells(4 + (monthIndex * 3)).Value = GetMonthlyAmount(subAccount, monthIndex + 1, True)
                            .Cells(5 + (monthIndex * 3)).Value = GetMonthlyAmount(subAccount, monthIndex + 1, False)
                            Dim diff As Decimal = GetMonthlyAmount(subAccount, monthIndex + 1, True) -
                                                GetMonthlyAmount(subAccount, monthIndex + 1, False)
                            .Cells(6 + (monthIndex * 3)).Value = diff
                            If diff < 0 Then
                                .Cells(6 + (monthIndex * 3)).Style.ForeColor = Color.Red
                            Else
                                .Cells(6 + (monthIndex * 3)).Style.ForeColor = Color.Green
                            End If
                            monthIndex += 1
                        Next
                        .Cells("colTotalReceipts").Value = subAccount.Receipts
                        .Cells("colTotalPayments").Value = subAccount.Payments
                        .Cells("colTotalDifference").Value = subAccount.Receipts - subAccount.Payments
                End Select

                .DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Italic)
                .DefaultCellStyle.BackColor = Color.Lavender
                .Tag = "SUB|" & parentKey
                .Visible = False
            End With
        End Sub

        Private Function GetMonthlyAmount(ByVal totals As AccountTotals, ByVal month As Integer, ByVal isReceipt As Boolean) As Decimal
            ' This is a simplified version - you would need to implement actual monthly breakdown
            ' For now, we'll just divide the total evenly across months
            Dim monthCount As Integer = GetSelectedMonthNames().Count
            Return If(isReceipt, totals.Receipts / monthCount, totals.Payments / monthCount)
        End Function

        Private Sub AddTotalsRow(ByVal grandTotal As AccountTotals)
            Dim rowIndex As Integer = dgvReport.Rows.Add()
            With dgvReport.Rows(rowIndex)
                .Cells("colNo").Value = "Total"
                .Cells("colAccount").Value = ""
                .DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Bold)
                .DefaultCellStyle.BackColor = Color.LightGray

                Select Case cboDisplay.SelectedIndex
                    Case 0 ' Receipts Only
                        .Cells("colOpening").Value = grandTotal.Opening
                        For i As Integer = 0 To GetSelectedMonthNames().Count - 1
                            .Cells(4 + i).Value = GetMonthlyAmount(grandTotal, i + 1, True)
                        Next
                        .Cells("colTotalReceipts").Value = grandTotal.Receipts

                    Case 1 ' Expenses Only
                        For i As Integer = 0 To GetSelectedMonthNames().Count - 1
                            .Cells(3 + i).Value = GetMonthlyAmount(grandTotal, i + 1, False)
                        Next
                        .Cells("colTotalPayments").Value = grandTotal.Payments

                    Case 2 ' Comparison
                        .Cells("colOpening").Value = grandTotal.Opening
                        Dim monthIndex As Integer = 0
                        For Each month As String In GetSelectedMonthNames()
                            .Cells(4 + (monthIndex * 3)).Value = GetMonthlyAmount(grandTotal, monthIndex + 1, True)
                            .Cells(5 + (monthIndex * 3)).Value = GetMonthlyAmount(grandTotal, monthIndex + 1, False)
                            Dim diff As Decimal = GetMonthlyAmount(grandTotal, monthIndex + 1, True) -
                                                GetMonthlyAmount(grandTotal, monthIndex + 1, False)
                            .Cells(6 + (monthIndex * 3)).Value = diff
                            If diff < 0 Then
                                .Cells(6 + (monthIndex * 3)).Style.ForeColor = Color.Red
                            Else
                                .Cells(6 + (monthIndex * 3)).Style.ForeColor = Color.Green
                            End If
                            monthIndex += 1
                        Next
                        .Cells("colTotalReceipts").Value = grandTotal.Receipts
                        .Cells("colTotalPayments").Value = grandTotal.Payments
                        .Cells("colTotalDifference").Value = grandTotal.Receipts - grandTotal.Payments
                End Select
            End With
        End Sub

        Private Sub UpdateGrandTotals(ByRef grandTotal As AccountTotals, ByVal accountTotal As AccountTotals)
            grandTotal.Opening += accountTotal.Opening
            grandTotal.Receipts += accountTotal.Receipts
            grandTotal.Payments += accountTotal.Payments
        End Sub

        '======================================================================
        ' HELPER METHODS
        '======================================================================

        '======================================================================
        ' EVENT HANDLERS
        '======================================================================
        Private Sub GenerateFinancialReport()
            Try
                ' Clear existing DataGridView
                If dgvReport IsNot Nothing Then
                    Me.Controls.Remove(dgvReport)
                    dgvReport.Dispose()
                End If

                ' Create new DataGridView with basic properties
                dgvReport = New DataGridView()
                With dgvReport
                    .Name = "dgvFinancialReport"
                    .Dock = DockStyle.Fill
                    .AllowUserToAddRows = False
                    .AllowUserToDeleteRows = False
                    .ReadOnly = True
                    .RowHeadersVisible = False
                    .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    .DefaultCellStyle.Font = New Drawing.Font("Arial", 9)
                    .ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Arial", 9, FontStyle.Bold)
                    .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .EnableHeadersVisualStyles = False
                    .ColumnHeadersDefaultCellStyle.BackColor = Color.Navy
                    .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                End With

                ' Add to form
                Me.Controls.Add(dgvReport)
                dgvReport.BringToFront()

                ' Set date range to full day coverage
                Dim startDate As DateTime = StartDateDateTimePicker.Value.Date
                Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

                ' Get the data based on selected options
                Dim dtData As DataTable
                If OptInCheckBox.Checked Then
                    ' Get all accounts individually
                    dtData = GetContributionDataAll()
                Else
                    ' Get grouped data
                    dtData = GetContributionData()
                End If

                If dtData Is Nothing OrElse dtData.Rows.Count = 0 Then
                    MessageBox.Show("No data found for the selected criteria.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                ' Process and display the data based on report type
                If BusinessFundsReport.Checked Then
                    ' Process as Business Funds Report
                    ProcessContributionDataHY(dtData)
                Else
                    ' Process as regular report with selected view option
                    Select Case cboDisplay.SelectedIndex
                        Case 0 ' Receipts Only
                            ProcessReceiptsView(dtData)
                        Case 1 ' Expenses Only
                            ProcessExpensesView(dtData)
                        Case 2 ' Receipts vs Expenses
                            ProcessComparisonView(dtData)
                    End Select
                End If

                ' Enable chart button if we have data
                btnShowChart.Visible = (dgvReport.Rows.Count > 0)

                ' Auto-export if enabled
                'If AutoExportCheckBox.Checked Then
                '    AutoGeneratePDF(dgvReport)
                'End If

            Catch ex As Exception
                MessageBox.Show("Error generating report: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

        Private Function GetContributionDataAll() As DataTable
            Dim connectionString As String = GetConString()
            Dim startDate As DateTime = StartDateDateTimePicker.Value.Date
            Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

            ' Get selected years and months
            Dim selectedYears As List(Of Integer) = GetSelectedYears()
            Dim selectedMonths As List(Of Integer) = GetSelectedMonthNumbers()

            Dim query As New StringBuilder()
            query.AppendLine("SELECT ")
            query.AppendLine("  a.AccountID, ")
            query.AppendLine("  a.Account, ")
            query.AppendLine("  a.SubAccount, ")
            query.AppendLine("  a.MainAccount, ")
            query.AppendLine("  a.AccountTypeID, ")

            ' Opening balances for each selected year
            For Each year As Integer In selectedYears
                query.AppendLine("SUM(CASE WHEN YEAR(c.Dated) = {year} AND c.TransTypeID = 1 THEN " &
                                 "CASE WHEN c.DrCrID = 1 THEN -c.Amount ELSE c.Amount END ELSE 0 END) AS Opening_{year}, ")
            Next

            ' Monthly transactions
            For Each year As Integer In selectedYears
                For Each month As Integer In selectedMonths
                    ' Receipts
                    query.AppendLine("  SUM(CASE WHEN YEAR(c.Dated) = {year} AND MONTH(c.Dated) = {month} " &
                                    "AND (c.TransTypeID = 27 OR (c.TransTypeID = 29 AND c.DrCrID = 2)) " &
                                    "THEN c.Amount ELSE 0 END) AS Receipt_{year}_{month}, ")

                    ' Payments
                    query.AppendLine("  SUM(CASE WHEN YEAR(c.Dated) = {year} AND MONTH(c.Dated) = {month} " &
                                    "AND (c.TransTypeID IN (14,30) OR (c.TransTypeID = 29 AND c.DrCrID = 1)) " &
                                    "THEN c.Amount ELSE 0 END) AS Payment_{year}_{month}, ")
                Next
            Next

            query.AppendLine("FROM Accounts a ")
            query.AppendLine("LEFT JOIN ActivityContributionsQ c ON a.AccountID = c.AccountID ")
            query.AppendLine("WHERE a.AccountTypeID = 5 AND a.AccountID NOT IN (89, 2, 5) ")
            query.AppendLine("  AND c.Dated BETWEEN @StartDate AND @EndDate ")

            If selectedYears.Count > 0 Then
                query.AppendLine("  AND YEAR(c.Dated) IN (" & String.Join(",", selectedYears) & ") ")
            End If

            If selectedMonths.Count > 0 Then
                query.AppendLine("  AND MONTH(c.Dated) IN (" & String.Join(",", selectedMonths) & ") ")
            End If

            query.AppendLine("GROUP BY a.AccountID, a.Account, a.SubAccount, a.MainAccount, a.AccountTypeID ")
            query.AppendLine("ORDER BY a.Account")

            Using conn As New OleDbConnection(connectionString)
                Try
                    conn.Open()
                    Dim cmd As New OleDbCommand(query.ToString(), conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Dim adapter As New OleDbDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    Return dt

                Catch ex As Exception
                    MessageBox.Show("Error loading contribution data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return Nothing
                End Try
            End Using
        End Function

        Private Function GetContributionData() As DataTable
            Dim connectionString As String = GetConString()
            Dim startDate As DateTime = StartDateDateTimePicker.Value.Date
            Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

            Dim query As String = "SELECT AccountID, Account, Amount, DrCrID, TransTypeID, " & _
                                 "Dated, JournalID, ConvertedJID, Memo, SubAccount, MainAccount " & _
                                 "FROM ActivityContributionsQ " & _
                                 "WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                                 "AND AccountID NOT IN (89, 2, 5) " & _
                                 "ORDER BY AccountID, Dated"

            Using conn As New OleDbConnection(connectionString)
                Try
                    conn.Open()
                    Dim cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Dim adapter As New OleDbDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    Return dt

                Catch ex As Exception
                    MessageBox.Show("Error loading contribution data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return Nothing
                End Try
            End Using
        End Function

        Private Sub ProcessReceiptsView(ByVal dtData As DataTable)
            ' Clear and setup grid
            dgvReport.Columns.Clear()
            SetupReceiptsColumns()

            ' Get selected years and months
            Dim years As List(Of Integer) = GetSelectedYears()
            Dim months As List(Of String) = GetSelectedMonthNames()

            ' Process each account
            For Each row As DataRow In dtData.Rows
                Dim accountID As Integer = CInt(row("AccountID"))
                Dim accountName As String = row("Account").ToString()

                ' Add main account row
                Dim newRow As DataGridViewRow = dgvReport.Rows(dgvReport.Rows.Add())

                ' Basic info
                newRow.Cells("colNo").Value = dgvReport.Rows.Count
                newRow.Cells("colAccount").Value = accountName

                ' Opening balance (first selected year)
                Dim openingKey As String = String.Format("Opening_{0}", years(0))
                If dtData.Columns.Contains(openingKey) AndAlso Not IsDBNull(row(openingKey)) Then
                    newRow.Cells("colOpening").Value = FormatNumber(row(openingKey))
                End If

                ' Monthly receipts
                For m As Integer = 0 To months.Count - 1
                    Dim monthColKey As String = String.Format("Receipt_{0}_{1}", years(0), m + 1)
                    Dim cellKey As String = String.Format("colR_{0}", months(m))
                    If dtData.Columns.Contains(monthColKey) AndAlso Not IsDBNull(row(monthColKey)) Then
                        newRow.Cells(cellKey).Value = FormatNumber(row(monthColKey))
                    End If
                Next

                ' Calculate total receipts
                Dim totalReceipts As Decimal = 0
                For m As Integer = 0 To months.Count - 1
                    Dim monthColKey As String = String.Format("Receipt_{0}_{1}", years(0), m + 1)
                    If dtData.Columns.Contains(monthColKey) AndAlso Not IsDBNull(row(monthColKey)) Then
                        totalReceipts += CDec(row(monthColKey))
                    End If
                Next
                newRow.Cells("colTotalReceipts").Value = FormatNumber(totalReceipts)
            Next

            ' Add totals row
            AddReceiptsTotalsRow()
        End Sub

        Private Sub AddReceiptsTotalsRow()
            Dim totalsRow As DataGridViewRow = dgvReport.Rows(dgvReport.Rows.Add())
            totalsRow.DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, System.Drawing.FontStyle.Bold)
            totalsRow.DefaultCellStyle.BackColor = Color.LightGray

            totalsRow.Cells("colNo").Value = "Total"

            ' Calculate opening total
            Dim openingTotal As Decimal = 0
            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow AndAlso row.Cells("colOpening").Value IsNot Nothing Then
                    openingTotal += CDec(row.Cells("colOpening").Value)
                End If
            Next
            totalsRow.Cells("colOpening").Value = FormatNumber(openingTotal)

            ' Get selected months
            Dim months As List(Of String) = GetSelectedMonthNames()
            Dim receiptTotals(months.Count - 1) As Decimal

            ' Calculate monthly receipts
            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow Then
                    For m As Integer = 0 To months.Count - 1
                        Dim colKey As String = "colR_" & months(m)
                        If dgvReport.Columns.Contains(colKey) AndAlso row.Cells(colKey).Value IsNot Nothing Then
                            receiptTotals(m) += CDec(row.Cells(colKey).Value)
                        End If
                    Next
                End If
            Next

            ' Set monthly totals in the totals row
            For m As Integer = 0 To months.Count - 1
                Dim colKey As String = "colR_" & months(m)
                If dgvReport.Columns.Contains(colKey) Then
                    totalsRow.Cells(colKey).Value = FormatNumber(receiptTotals(m))
                End If
            Next

            ' Set total receipts
            totalsRow.Cells("colTotalReceipts").Value = FormatNumber(receiptTotals.Sum())
        End Sub
        Private Sub ProcessExpensesView(ByVal dtData As DataTable)
            ' Clear and setup grid
            dgvReport.Columns.Clear()
            SetupExpensesColumns()

            ' Get selected years and months
            Dim years As List(Of Integer) = GetSelectedYears()
            Dim months As List(Of String) = GetSelectedMonthNames()

            ' Process each account
            For Each row As DataRow In dtData.Rows
                Dim accountID As Integer = CInt(row("AccountID"))
                Dim accountName As String = row("Account").ToString()

                ' Add main account row
                Dim newRow As DataGridViewRow = dgvReport.Rows(dgvReport.Rows.Add())

                ' Basic info
                newRow.Cells("colNo").Value = dgvReport.Rows.Count
                newRow.Cells("colAccount").Value = accountName

                ' Monthly payments
                For m As Integer = 0 To months.Count - 1
                    Dim colKey As String = "colP_" & months(m)
                    Dim dataKey As String = "Payment_" & years(0) & "_" & (m + 1)
                    If dtData.Columns.Contains(dataKey) AndAlso Not IsDBNull(row(dataKey)) Then
                        newRow.Cells(colKey).Value = FormatNumber(row(dataKey))
                    End If
                Next

                ' Calculate total payments
                Dim totalPayments As Decimal = 0
                For m As Integer = 0 To months.Count - 1
                    Dim dataKey As String = "Payment_" & years(0) & "_" & (m + 1)
                    If dtData.Columns.Contains(dataKey) AndAlso Not IsDBNull(row(dataKey)) Then
                        totalPayments += CDec(row(dataKey))
                    End If
                Next
                newRow.Cells("colTotalPayments").Value = FormatNumber(totalPayments)
            Next

            ' Add totals row
            AddExpensesTotalsRow()
        End Sub
        Private Sub AddExpensesTotalsRow()
            Dim totalsRow As DataGridViewRow = dgvReport.Rows(dgvReport.Rows.Add())
            totalsRow.DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, System.Drawing.FontStyle.Bold)
            totalsRow.DefaultCellStyle.BackColor = Color.LightGray

            totalsRow.Cells("colNo").Value = "Total"

            ' Calculate monthly and total payments
            Dim months As List(Of String) = GetSelectedMonthNames()
            Dim paymentTotals(months.Count - 1) As Decimal

            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow Then
                    For m As Integer = 0 To months.Count - 1
                        Dim colKey As String = "colP_" & months(m)
                        If dgvReport.Columns.Contains(colKey) AndAlso row.Cells(colKey).Value IsNot Nothing Then
                            paymentTotals(m) += CDec(row.Cells(colKey).Value)
                        End If
                    Next
                End If
            Next

            For m As Integer = 0 To months.Count - 1
                Dim colKey As String = "colP_" & months(m)
                If dgvReport.Columns.Contains(colKey) Then
                    totalsRow.Cells(colKey).Value = FormatNumber(paymentTotals(m))
                End If
            Next

            totalsRow.Cells("colTotalPayments").Value = FormatNumber(paymentTotals.Sum())
        End Sub

        Private Sub ProcessComparisonView(ByVal dtData As DataTable)
            ' Clear and setup grid
            dgvReport.Columns.Clear()
            SetupComparisonColumns()

            ' Get selected years and months
            Dim years As List(Of Integer) = GetSelectedYears()
            Dim months As List(Of String) = GetSelectedMonthNames()

            ' Process each account
            For Each row As DataRow In dtData.Rows
                Dim accountID As Integer = CInt(row("AccountID"))
                Dim accountName As String = row("Account").ToString()

                ' Add main account row
                Dim newRow As DataGridViewRow = dgvReport.Rows(dgvReport.Rows.Add())

                ' Basic info
                newRow.Cells("colNo").Value = dgvReport.Rows.Count
                newRow.Cells("colAccount").Value = accountName

                ' Opening balance
                Dim openingKey As String = "Opening_" & years(0)
                If dtData.Columns.Contains(openingKey) AndAlso Not IsDBNull(row(openingKey)) Then
                    newRow.Cells("colOpening").Value = FormatNumber(row(openingKey))
                End If

                ' Monthly transactions and differences
                Dim totalReceipts As Decimal = 0
                Dim totalPayments As Decimal = 0

                For m As Integer = 0 To months.Count - 1
                    Dim monthNum As Integer = m + 1
                    Dim rKey As String = "Receipt_" & years(0) & "_" & monthNum
                    Dim pKey As String = "Payment_" & years(0) & "_" & monthNum
                    Dim colR As String = "colR_" & months(m)
                    Dim colP As String = "colP_" & months(m)
                    Dim colD As String = "colD_" & months(m)

                    Dim receipts As Decimal = 0
                    Dim payments As Decimal = 0

                    If dtData.Columns.Contains(rKey) AndAlso Not IsDBNull(row(rKey)) Then
                        receipts = CDec(row(rKey))
                    End If
                    If dtData.Columns.Contains(pKey) AndAlso Not IsDBNull(row(pKey)) Then
                        payments = CDec(row(pKey))
                    End If

                    Dim difference As Decimal = receipts - payments

                    If dgvReport.Columns.Contains(colR) Then
                        newRow.Cells(colR).Value = FormatNumber(receipts)
                    End If
                    If dgvReport.Columns.Contains(colP) Then
                        newRow.Cells(colP).Value = FormatNumber(payments)
                    End If
                    If dgvReport.Columns.Contains(colD) Then
                        newRow.Cells(colD).Value = FormatNumber(difference)
                        If difference < 0 Then
                            newRow.Cells(colD).Style.ForeColor = Color.Red
                        Else
                            newRow.Cells(colD).Style.ForeColor = Color.Green
                        End If
                    End If

                    totalReceipts += receipts
                    totalPayments += payments
                Next

                newRow.Cells("colTotalReceipts").Value = FormatNumber(totalReceipts)
                newRow.Cells("colTotalPayments").Value = FormatNumber(totalPayments)

                Dim totalDifference As Decimal = totalReceipts - totalPayments
                newRow.Cells("colTotalDifference").Value = FormatNumber(totalDifference)
                If totalDifference < 0 Then
                    newRow.Cells("colTotalDifference").Style.ForeColor = Color.Red
                Else
                    newRow.Cells("colTotalDifference").Style.ForeColor = Color.Green
                End If
            Next

            ' Add totals row
            AddComparisonTotalsRow()
        End Sub

        Private Sub AddComparisonTotalsRow()
            Dim totalsRow As DataGridViewRow = dgvReport.Rows(dgvReport.Rows.Add())
            totalsRow.DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, System.Drawing.FontStyle.Bold)
            totalsRow.DefaultCellStyle.BackColor = Color.LightGray

            totalsRow.Cells("colNo").Value = "Total"

            ' Opening total
            Dim openingTotal As Decimal = 0
            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow AndAlso row.Cells("colOpening").Value IsNot Nothing Then
                    openingTotal += CDec(row.Cells("colOpening").Value)
                End If
            Next
            totalsRow.Cells("colOpening").Value = FormatNumber(openingTotal)

            ' Monthly totals
            Dim months As List(Of String) = GetSelectedMonthNames()
            Dim receiptTotals(months.Count - 1) As Decimal
            Dim paymentTotals(months.Count - 1) As Decimal

            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow Then
                    For m As Integer = 0 To months.Count - 1
                        Dim colR As String = "colR_" & months(m)
                        Dim colP As String = "colP_" & months(m)

                        If dgvReport.Columns.Contains(colR) AndAlso row.Cells(colR).Value IsNot Nothing Then
                            receiptTotals(m) += CDec(row.Cells(colR).Value)
                        End If
                        If dgvReport.Columns.Contains(colP) AndAlso row.Cells(colP).Value IsNot Nothing Then
                            paymentTotals(m) += CDec(row.Cells(colP).Value)
                        End If
                    Next
                End If
            Next

            ' Write monthly totals and differences
            Dim grandTotalReceipts As Decimal = 0
            Dim grandTotalPayments As Decimal = 0

            For m As Integer = 0 To months.Count - 1
                Dim colR As String = "colR_" & months(m)
                Dim colP As String = "colP_" & months(m)
                Dim colD As String = "colD_" & months(m)

                Dim difference As Decimal = receiptTotals(m) - paymentTotals(m)

                If dgvReport.Columns.Contains(colR) Then
                    totalsRow.Cells(colR).Value = FormatNumber(receiptTotals(m))
                End If
                If dgvReport.Columns.Contains(colP) Then
                    totalsRow.Cells(colP).Value = FormatNumber(paymentTotals(m))
                End If
                If dgvReport.Columns.Contains(colD) Then
                    totalsRow.Cells(colD).Value = FormatNumber(difference)
                    If difference < 0 Then
                        totalsRow.Cells(colD).Style.ForeColor = Color.Red
                    Else
                        totalsRow.Cells(colD).Style.ForeColor = Color.Green
                    End If
                End If

                grandTotalReceipts += receiptTotals(m)
                grandTotalPayments += paymentTotals(m)
            Next

            ' Final grand totals
            totalsRow.Cells("colTotalReceipts").Value = FormatNumber(grandTotalReceipts)
            totalsRow.Cells("colTotalPayments").Value = FormatNumber(grandTotalPayments)

            Dim grandDifference As Decimal = grandTotalReceipts - grandTotalPayments
            totalsRow.Cells("colTotalDifference").Value = FormatNumber(grandDifference)
            If grandDifference < 0 Then
                totalsRow.Cells("colTotalDifference").Style.ForeColor = Color.Red
            Else
                totalsRow.Cells("colTotalDifference").Style.ForeColor = Color.Green
            End If
        End Sub

        Private Sub SetupComparisonColumns()
            ' Clear existing columns
            dgvReport.Columns.Clear()

            ' Add basic columns
            dgvReport.Columns.Add("colNo", "S/No")
            With dgvReport.Columns("colNo")
                .Width = 50
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End With

            dgvReport.Columns.Add("colExpand", "+") ' For expand/collapse
            With dgvReport.Columns("colExpand")
                .Width = 30
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            End With

            dgvReport.Columns.Add("colAccount", "Account")
            dgvReport.Columns("colAccount").DefaultCellStyle.BackColor = Color.LightBlue

            ' Opening Balance
            Dim openingCol As New DataGridViewTextBoxColumn()
            With openingCol
                .Name = "colOpening"
                .HeaderText = "Opening"
                .DefaultCellStyle.BackColor = Color.LightYellow
                .DefaultCellStyle.Format = "#,##0.00"
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End With
            dgvReport.Columns.Add(openingCol)

            ' Monthly columns: Receipts (R), Payments (P), Differences (D)
            Dim months As List(Of String) = GetSelectedMonthNames()
            For Each month As String In months
                ' Receipt column
                Dim rCol As New DataGridViewTextBoxColumn()
                With rCol
                    .Name = "colR_" & month
                    .HeaderText = month & " (R)"
                    .DefaultCellStyle.BackColor = Color.LightGreen
                    .DefaultCellStyle.Format = "#,##0.00"
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End With
                dgvReport.Columns.Add(rCol)

                ' Payment column
                Dim pCol As New DataGridViewTextBoxColumn()
                With pCol
                    .Name = "colP_" & month
                    .HeaderText = month & " (P)"
                    .DefaultCellStyle.BackColor = Color.LightCyan
                    .DefaultCellStyle.Format = "#,##0.00"
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End With
                dgvReport.Columns.Add(pCol)

                ' Difference column
                Dim dCol As New DataGridViewTextBoxColumn()
                With dCol
                    .Name = "colD_" & month
                    .HeaderText = month & " (D)"
                    .DefaultCellStyle.Format = "#,##0.00"
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End With
                dgvReport.Columns.Add(dCol)
            Next

            ' Total Receipts
            Dim totalRCol As New DataGridViewTextBoxColumn()
            With totalRCol
                .Name = "colTotalReceipts"
                .HeaderText = "Total R"
                .DefaultCellStyle.BackColor = Color.LightGreen
                .DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Bold)
                .DefaultCellStyle.Format = "#,##0.00"
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End With
            dgvReport.Columns.Add(totalRCol)

            ' Total Payments
            Dim totalPCol As New DataGridViewTextBoxColumn()
            With totalPCol
                .Name = "colTotalPayments"
                .HeaderText = "Total P"
                .DefaultCellStyle.BackColor = Color.LightCyan
                .DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Bold)
                .DefaultCellStyle.Format = "#,##0.00"
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End With
            dgvReport.Columns.Add(totalPCol)

            ' Total Difference
            Dim totalDCol As New DataGridViewTextBoxColumn()
            With totalDCol
                .Name = "colTotalDifference"
                .HeaderText = "Total D"
                .DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Bold)
                .DefaultCellStyle.Format = "#,##0.00"
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End With
            dgvReport.Columns.Add(totalDCol)
        End Sub

        Private Sub SetupExpensesColumns()
            ' Clear existing columns
            dgvReport.Columns.Clear()

            ' Add basic columns
            dgvReport.Columns.Add("colNo", "S/No")
            dgvReport.Columns("colNo").Width = 50
            dgvReport.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            dgvReport.Columns.Add("colExpand", "+") ' For expand/collapse
            dgvReport.Columns("colExpand").Width = 30
            dgvReport.Columns("colExpand").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            dgvReport.Columns.Add("colAccount", "Account")
            dgvReport.Columns("colAccount").DefaultCellStyle.BackColor = Color.LightBlue

            ' Add columns for each selected month
            Dim months As List(Of String) = GetSelectedMonthNames()
            For Each month As String In months
                Dim col As New DataGridViewTextBoxColumn()
                col.Name = "colP_" & month
                col.HeaderText = month
                col.DefaultCellStyle.BackColor = Color.LightCyan
                col.DefaultCellStyle.Format = "#,##0.00"
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgvReport.Columns.Add(col)
            Next

            ' Add Total Payments column
            Dim totalCol As New DataGridViewTextBoxColumn()
            totalCol.Name = "colTotalPayments"
            totalCol.HeaderText = "Total"
            totalCol.DefaultCellStyle.BackColor = Color.LightCyan
            totalCol.DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Bold)
            totalCol.DefaultCellStyle.Format = "#,##0.00"
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvReport.Columns.Add(totalCol)
        End Sub

        Private Sub SetupReceiptsColumns()
            ' Clear existing columns
            dgvReport.Columns.Clear()

            ' Add basic columns
            dgvReport.Columns.Add("colNo", "S/No")
            dgvReport.Columns("colNo").Width = 50
            dgvReport.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            dgvReport.Columns.Add("colExpand", "+") ' For expand/collapse
            dgvReport.Columns("colExpand").Width = 30
            dgvReport.Columns("colExpand").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

            dgvReport.Columns.Add("colAccount", "Account")
            dgvReport.Columns("colAccount").DefaultCellStyle.BackColor = Color.LightBlue

            ' Add Opening Balance column
            Dim openingCol As New DataGridViewTextBoxColumn()
            openingCol.Name = "colOpening"
            openingCol.HeaderText = "Opening"
            openingCol.DefaultCellStyle.BackColor = Color.LightYellow
            openingCol.DefaultCellStyle.Format = "#,##0.00"
            openingCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvReport.Columns.Add(openingCol)

            ' Add columns for each selected month
            Dim months As List(Of String) = GetSelectedMonthNames()
            For Each month As String In months
                Dim col As New DataGridViewTextBoxColumn()
                col.Name = "colR_" & month
                col.HeaderText = month
                col.DefaultCellStyle.BackColor = Color.LightGreen
                col.DefaultCellStyle.Format = "#,##0.00"
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                dgvReport.Columns.Add(col)
            Next

            ' Add Total Receipts column
            Dim totalCol As New DataGridViewTextBoxColumn()
            totalCol.Name = "colTotalReceipts"
            totalCol.HeaderText = "Total"
            totalCol.DefaultCellStyle.BackColor = Color.LightGreen
            totalCol.DefaultCellStyle.Font = New Drawing.Font(dgvReport.Font, FontStyle.Bold)
            totalCol.DefaultCellStyle.Format = "#,##0.00"
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            dgvReport.Columns.Add(totalCol)
        End Sub
        Private Sub btnGenerate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGenerate.Click
            GenerateFinancialReport()
        End Sub

        Private Sub btnShowChart_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnShowChart.Click
            ShowChart()
        End Sub

        Private Sub dgvReport_CellContentClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles dgvReport.CellContentClick
            If e.ColumnIndex = 1 AndAlso e.RowIndex >= 0 Then ' Expand/collapse column
                Dim row As DataGridViewRow = dgvReport.Rows(e.RowIndex)
                If row.Cells("colExpand").Value IsNot Nothing AndAlso CBool(row.Cells("colExpand").Value) Then
                    ToggleSubAccounts(row)
                End If
            End If
        End Sub

        Private Sub ToggleSubAccounts(ByVal mainRow As DataGridViewRow)
            If mainRow.Tag Is Nothing Then Exit Sub

            Dim parts() As String = mainRow.Tag.ToString().Split("|"c)
            If parts.Length < 2 Then Exit Sub

            Dim key As String = parts(1)
            Dim isExpanded As Boolean = (parts(0) = "MAIN")

            ' Toggle visibility of all subrows
            For Each row As DataGridViewRow In dgvReport.Rows
                If row.Tag IsNot Nothing AndAlso row.Tag.ToString().StartsWith("SUB|" & key) Then
                    row.Visible = Not row.Visible
                End If
            Next

            ' Update expand/collapse indicator
            If isExpanded Then
                mainRow.Cells("colExpand").Value = False
                mainRow.Tag = "COLLAPSED|" & key
            Else
                mainRow.Cells("colExpand").Value = True
                mainRow.Tag = "MAIN|" & key
            End If
        End Sub

        '======================================================================
        ' CHART VISUALIZATION
        '======================================================================

        Private Sub ShowChart()
            If dgvReport.Rows.Count = 0 Then Return

            Dim chartForm As New Form()
            chartForm.Text = "Financial Data Visualization"
            chartForm.Width = 800
            chartForm.Height = 600

            Dim chart As New DataVisualization.Charting.Chart()
            chart.Dock = DockStyle.Fill
            chartForm.Controls.Add(chart)

            chart.Series.Clear()
            chart.ChartAreas.Clear()
            chart.ChartAreas.Add("MainArea")
            chart.ChartAreas(0).AxisY.Title = "Amount"
            chart.ChartAreas(0).AxisX.Title = "Account"

            Select Case cboDisplay.SelectedIndex
                Case 0 ' Receipts Only
                    CreateReceiptsChart(chart)
                Case 1 ' Expenses Only
                    CreateExpensesChart(chart)
                Case 2 ' Comparison
                    CreateComparisonChart(chart)
            End Select

            chartForm.Show()
        End Sub

        Private Sub CreateReceiptsChart(ByVal chart As DataVisualization.Charting.Chart)
            Dim series As New DataVisualization.Charting.Series("Receipts")
            series.ChartType = DataVisualization.Charting.SeriesChartType.Column

            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow AndAlso Not row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                    Dim accountName As String = row.Cells("colAccount").Value.ToString()
                    Dim totalReceipts As Decimal = 0

                    If Decimal.TryParse(row.Cells("colTotalReceipts").Value.ToString(), totalReceipts) Then
                        series.Points.AddXY(accountName, totalReceipts)
                    End If
                End If
            Next

            chart.Series.Add(series)
            chart.Titles.Add("Total Receipts by Account")
        End Sub

        Private Sub CreateExpensesChart(ByVal chart As DataVisualization.Charting.Chart)
            Dim series As New DataVisualization.Charting.Series("Payments")
            series.ChartType = DataVisualization.Charting.SeriesChartType.Column

            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow AndAlso Not row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                    Dim accountName As String = row.Cells("colAccount").Value.ToString()
                    Dim totalPayments As Decimal = 0

                    If Decimal.TryParse(row.Cells("colTotalPayments").Value.ToString(), totalPayments) Then
                        series.Points.AddXY(accountName, totalPayments)
                    End If
                End If
            Next

            chart.Series.Add(series)
            chart.Titles.Add("Total Payments by Account")
        End Sub

        Private Sub CreateComparisonChart(ByVal chart As DataVisualization.Charting.Chart)
            Dim receiptsSeries As New DataVisualization.Charting.Series("Receipts")
            receiptsSeries.ChartType = DataVisualization.Charting.SeriesChartType.Column

            Dim paymentsSeries As New DataVisualization.Charting.Series("Payments")
            paymentsSeries.ChartType = DataVisualization.Charting.SeriesChartType.Column

            For Each row As DataGridViewRow In dgvReport.Rows
                If Not row.IsNewRow AndAlso Not row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                    Dim accountName As String = row.Cells("colAccount").Value.ToString()
                    Dim totalReceipts As Decimal = 0
                    Dim totalPayments As Decimal = 0

                    If Decimal.TryParse(row.Cells("colTotalReceipts").Value.ToString(), totalReceipts) AndAlso
                       Decimal.TryParse(row.Cells("colTotalPayments").Value.ToString(), totalPayments) Then
                        receiptsSeries.Points.AddXY(accountName, totalReceipts)
                        paymentsSeries.Points.AddXY(accountName, totalPayments)
                    End If
                End If
            Next

            chart.Series.Add(receiptsSeries)
            chart.Series.Add(paymentsSeries)
            chart.Titles.Add("Receipts vs Payments by Account")
        End Sub

        '======================================================================
        ' DATA CLASSES
        '======================================================================

        Private Class AccountTotals
            Public Property AccountName As String
            Public Property Opening As Decimal
            Public Property Receipts As Decimal
            Public Property Payments As Decimal
            Public Property Balance As Decimal
        End Class

        Private Function FormatNumber(ByVal value As Decimal) As String
            Return String.Format("{0:#,##0.00}", value)
        End Function

        Private Function GetSelectedYears() As List(Of Integer)
            Dim years As New List(Of Integer)()
            For Each ctrl As Control In YearsGroupBox.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim chk As CheckBox = DirectCast(ctrl, CheckBox)
                    If chk.Checked Then
                        years.Add(CInt(chk.Text))
                    End If
                End If
            Next
            Return If(years.Count > 0, years, New List(Of Integer) From {DateTime.Now.Year})
        End Function

        Private Function GetSelectedMonthNumbers() As List(Of Integer)
            Dim months As New List(Of Integer)()
            Dim monthNames As String() = {"Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                         "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}
            For Each ctrl As Control In MonthsGroupBox.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim chk As CheckBox = DirectCast(ctrl, CheckBox)
                    If chk.Checked Then
                        months.Add(Array.IndexOf(monthNames, chk.Text) + 1)
                    End If
                End If
            Next
            Return If(months.Count > 0, months, Enumerable.Range(1, 12).ToList())
        End Function

        Private Function GetSelectedMonthNames() As List(Of String)
            Dim months As New List(Of String)()
            For Each ctrl As Control In MonthsGroupBox.Controls
                If TypeOf ctrl Is CheckBox Then
                    Dim chk As CheckBox = DirectCast(ctrl, CheckBox)
                    If chk.Checked Then
                        months.Add(chk.Text)
                    End If
                End If
            Next
            Return If(months.Count > 0, months,
                      New List(Of String) From {"Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                               "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"})
        End Function
    End Class
#End Region

#End Region
#Region "BrandNewClean"
#Region "Account Processing"

    ' Class level variables
    'Private accountGroups As New Dictionary(Of Integer, DataRow())
    'Private openingBalances As New Dictionary(Of Integer, Decimal)
    'Private accountHierarchy As New Dictionary(Of Integer, Integer)
    'Private Const TRUST_FUND_KEY As Integer = 1 ' Adjust to your actual values
    'Private Const THANKSGIVING_CHURCH_KEY As Integer = 2 ' Adjust to your actual values
    'Private TrustFundAccounts As New List(Of Integer)({TRUST_FUND_KEY}) ' Add other special accounts if needed

    'Private Class AccountTotals
    '    Public Opening As Decimal = 0
    '    Public Receipts As Decimal = 0
    '    Public Payments As Decimal = 0
    '    Public Balance As Decimal = 0
    '    Public AccountName As String = ""
    'End Class
    'Public Class AccountTotals
    '    Public Property OpeningBalance As Decimal
    '    Public Property Receipts As Decimal
    '    Public Property Payments As Decimal
    '    Public Property Balance As Decimal
    'End Class

    Private Sub ProcessContributionDataHY(ByVal dt As DataTable)
        ' 1. Get required data
        openingBalances = GetOpeningBalances()
        accountHierarchy = GetAccountHierarchy(dt)
        accountGroups = GroupDataByAccount(dt)

        ' 2. Initialize grid
        dgvReport.Rows.Clear()
        SetupDataGridViewColumns()

        ' 3. Process accounts
        Dim serialNo As Integer = 1
        Dim grandTotal As New AccountTotals()

        If BusinessFundsReport.Checked And Me.ExpenseAnalysisCheckBox.Checked Then ' Just the 4 accounts
            ' BUSINESS FUNDS REPORT (4 specific records)
            serialNo = ProcessBusinessFunds(serialNo, grandTotal)
        Else
            ' REGULAR REPORT (original logic)
            serialNo = ProcessSpecialAccounts(serialNo, grandTotal)
            serialNo = ProcessRegularAccounts(serialNo, grandTotal)
        End If

        ' 4. Add totals row
        AddTotalsRow(grandTotal)
    End Sub



    ' Keep all your existing methods (ProcessSpecialAccounts, ProcessRegularAccounts, etc.) exactly as they were

    Private Function GroupDataByAccount(ByVal dt As DataTable) As Dictionary(Of Integer, DataRow())
        Dim groups As New Dictionary(Of Integer, DataRow())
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


    Private Function CalculateMainAccountOnly(ByVal accountID As Integer) As AccountTotals
        Dim result As New AccountTotals()
        result.Opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)

        If accountGroups.ContainsKey(accountID) Then
            For Each row As DataRow In accountGroups(accountID)
                ProcessTransactionRow(row, result)
            Next
        End If

        result.Balance = result.Opening + result.Receipts - result.Payments
        Return result
    End Function

    Private Function CalculateSubAccountsOnly(ByVal mainAccountID As Integer) As List(Of AccountTotals)
        Dim subAccounts As New List(Of AccountTotals)()

        For Each subID As Integer In accountHierarchy.Keys
            If accountHierarchy(subID) = mainAccountID AndAlso accountGroups.ContainsKey(subID) Then
                Dim subValues As New AccountTotals()
                subValues.Opening = If(openingBalances.ContainsKey(subID), openingBalances(subID), 0)
                subValues.AccountName = accountGroups(subID)(0)("Account").ToString()

                For Each row As DataRow In accountGroups(subID)
                    ProcessTransactionRow(row, subValues)
                Next

                subValues.Balance = subValues.Opening + subValues.Receipts - subValues.Payments
                subAccounts.Add(subValues)
            End If
        Next

        Return subAccounts
    End Function

    Private Function CombineAccountValues(ByVal mainValues As AccountTotals, ByVal subValues As List(Of AccountTotals)) As AccountTotals
        Dim combined As New AccountTotals()
        combined.Opening = mainValues.Opening
        combined.Receipts = mainValues.Receipts
        combined.Payments = mainValues.Payments

        For Each subAccount As AccountTotals In subValues
            combined.Opening += subAccount.Opening
            combined.Receipts += subAccount.Receipts
            combined.Payments += subAccount.Payments
        Next


        combined.Balance = combined.Opening + combined.Receipts - combined.Payments
        Return combined
    End Function

    Private Sub UpdateGrandTotals(ByRef grandTotal As AccountTotals, ByVal accountValues As AccountTotals)
        grandTotal.Opening += accountValues.Opening
        grandTotal.Receipts += accountValues.Receipts
        grandTotal.Payments += accountValues.Payments
        grandTotal.Balance += accountValues.Balance
    End Sub

    Private Sub SetupDataGridViewColumns()

        dgvReport.Columns.Clear()

        ' Add columns in correct order
        Dim colNo As New DataGridViewTextBoxColumn()
        colNo.Name = "colNo"
        colNo.HeaderText = "S/No."
        colNo.Width = 50
        dgvReport.Columns.Add(colNo)

        Dim colExpand As New DataGridViewCheckBoxColumn()
        colExpand.Name = "colExpand"
        colExpand.HeaderText = "Sel"
        colExpand.Width = 40
        dgvReport.Columns.Add(colExpand)

        Dim colAccount As New DataGridViewTextBoxColumn()
        colAccount.Name = "colAccount"
        colAccount.HeaderText = "Account"
        colExpand.Width = 350
        dgvReport.Columns.Add(colAccount)

        Dim colOpening As New DataGridViewTextBoxColumn()
        colOpening.Name = "colOpening"
        colOpening.HeaderText = "Opening"
        colOpening.DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns.Add(colOpening)

        Dim colReceipts As New DataGridViewTextBoxColumn()
        colReceipts.Name = "colReceipts"
        colReceipts.HeaderText = "Receipts"
        colReceipts.DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns.Add(colReceipts)

        Dim colPayments As New DataGridViewTextBoxColumn()
        colPayments.Name = "colPayments"
        colPayments.HeaderText = "Payments"
        colPayments.DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns.Add(colPayments)

        Dim colBalance As New DataGridViewTextBoxColumn()
        colBalance.Name = "colBalance"
        colBalance.HeaderText = "Balance"
        colBalance.DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns.Add(colBalance)
    End Sub

    Private Sub AddTotalsRow(ByVal grandTotal As AccountTotals)
        Dim totalsRowIndex As Integer = dgvReport.Rows.Add()
        With dgvReport.Rows(totalsRowIndex)
            .Cells("colAccount").Value = "TOTALS"
            .Cells("colOpening").Value = grandTotal.Opening
            .Cells("colReceipts").Value = grandTotal.Receipts
            .Cells("colPayments").Value = grandTotal.Payments
            .Cells("colBalance").Value = grandTotal.Balance
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub

    Private Sub ProcessTransactionRow(ByVal row As DataRow, ByRef totals As AccountTotals)
        Dim amount As Decimal = CDec(row("Amount"))
        Dim transTypeID As Integer = CInt(row("TransTypeID"))
        Dim drCrID As Integer = CInt(row("DrCrID"))

        Select Case transTypeID
            Case 27 ' Receipt
                totals.Receipts += amount
            Case 29
                If drCrID = 2 Then
                    totals.Receipts += amount
                Else
                    totals.Receipts -= amount
                End If
            Case 14, 30 ' Payment
                totals.Payments += amount
        End Select
    End Sub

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

#End Region
#End Region

#Region ""

#End Region
#Region "Local Church"


    '  Private dgvReport As DataGridView

    Private Function GetContributionDataAll() As DataTable
        Dim connectionString As String = GetConString()

        ' First, get all accounts with AccountTypeID = 5
        Dim accountsTable As New DataTable()
        Dim accountsQuery As String = "SELECT AccountID, Account, SubAccount, MainAccount FROM Accounts WHERE AccountTypeID = 5 And AccountID NOT IN (89, 2, 5, 222)"
        ' Dim accountsQuery As String = "SELECT AccountID, Account, SubAccount, MainAccount FROM Accounts WHERE AccountID = 122"

        ' Then get contributions data within date range
        Dim contributionsQuery As String = "SELECT AccountID, Account, Amount, DrCrID, TransTypeID, Dated, JournalID, ConvertedJID, Memo, SubAccount, MainAccount FROM ActivityContributionsQ " & _
                                        "WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                                      "ORDER BY AccountID, Dated"


       

        ' Set full day coverage for dates
        Dim startDate As DateTime = StartDateDateTimePicker.Value.Date
        Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)


        Using conn As New OleDbConnection(connectionString)
            Try
                conn.Open()

                ' Step 1: Get all accounts of type 5
                Using cmdAccounts As New OleDbCommand(accountsQuery, conn)
                    accountsTable.Load(cmdAccounts.ExecuteReader())
                End Using

                ' Step 2: Get contributions data for date range
                Dim contributionsTable As New DataTable()
                Using cmdContributions As New OleDbCommand(contributionsQuery, conn)
                    cmdContributions.Parameters.AddWithValue("@StartDate", startDate)
                    cmdContributions.Parameters.AddWithValue("@EndDate", endDate)
                    contributionsTable.Load(cmdContributions.ExecuteReader())
                End Using

                ' Step 3: Create result table with all accounts
                Dim resultTable As New DataTable()
                ' Add columns to match your original structure
                resultTable.Columns.Add("AccountID", GetType(Integer))
                resultTable.Columns.Add("Account", GetType(String))
                resultTable.Columns.Add("Amount", GetType(Decimal))
                resultTable.Columns.Add("DrCrID", GetType(Integer))
                resultTable.Columns.Add("TransTypeID", GetType(Integer))
                resultTable.Columns.Add("Dated", GetType(DateTime))
                resultTable.Columns.Add("JournalID", GetType(Integer))
                resultTable.Columns.Add("ConvertedJID", GetType(Integer))
                resultTable.Columns.Add("Memo", GetType(String))
                resultTable.Columns.Add("SubAccount", GetType(Boolean))
                resultTable.Columns.Add("MainAccount", GetType(Integer))

                ' Step 4: For each account, either add contribution data or create empty row
                For Each accountRow As DataRow In accountsTable.Rows
                    Dim accountId As Integer = CInt(accountRow("AccountID"))

                    Dim accountName As String = accountRow("Account").ToString()
                    Dim subaccount As String = accountRow("subaccount").ToString()
                    Dim MainAccount As String = accountRow("MainAccount").ToString()

                    ' Find contributions for this account
                    Dim contributionsForAccount() As DataRow = contributionsTable.Select("AccountID = " & accountId)

                    If contributionsForAccount.Length > 0 Then
                        ' Add all contribution rows for this account
                        For Each contribRow As DataRow In contributionsForAccount
                            resultTable.ImportRow(contribRow)
                        Next
                    Else
                        ' Create empty row for accounts with no contributions
                        Dim newRow As DataRow = resultTable.NewRow()
                        newRow("AccountID") = accountId
                        newRow("Account") = accountName
                        newRow("Amount") = 0
                        newRow("DrCrID") = 1
                        newRow("TransTypeID") = 0
                        newRow("JournalID") = 0
                        newRow("ConvertedJID") = 0
                        newRow("Memo") = ""
                        newRow("Dated") = Date.Today()
                        newRow("SubAccount") = subaccount
                        newRow("MainAccount") = MainAccount
                        newRow("JournalID") = 0

                        resultTable.Rows.Add(newRow)
                    End If
                Next

                Return resultTable

            Catch ex As Exception
                MessageBox.Show("Error loading data: " & ex.Message)
                Return Nothing
            End Try
        End Using
    End Function

    Private Function GetContributionData() As DataTable
        Dim connectionString As String = GetConString()
        Dim query As String = "SELECT AccountID, Account, Amount, DrCrID, TransTypeID, Dated FROM ActivityContributionsQ " & _
                              "WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                              "ORDER BY AccountID, Dated"

        Using conn As New OleDbConnection(connectionString)
            Using cmd As New OleDbCommand(query, conn)
                ' Set full day coverage
                Dim startDate As DateTime = StartDateDateTimePicker.Value.Date
                Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

                cmd.Parameters.AddWithValue("@StartDate", startDate)
                cmd.Parameters.AddWithValue("@EndDate", endDate)

                Dim dt As New DataTable()
                Try
                    conn.Open()
                    dt.Load(cmd.ExecuteReader())
                    Return dt
                Catch ex As Exception
                    MessageBox.Show("Error loading data: " & ex.Message)
                    Return Nothing
                End Try
            End Using
        End Using
    End Function

    Private Sub ProcessContributionData2(ByVal dt As DataTable)
        ' Get opening balances (TransTypeID = 16 only)
        Dim openingBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()

        ' Group data by AccountID
        Dim accountGroups As New Dictionary(Of Integer, DataRow())
        Dim accountIDs As New List(Of Integer)

        Dim dv As New DataView(dt)
        dv.Sort = "AccountID"

        Dim i As Integer = 0
        While i < dv.Count
            Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
            accountIDs.Add(currentAccountID)

            ' Find all rows for this account
            Dim accountRows As New List(Of DataRow)
            While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                accountRows.Add(dv(i).Row)
                i += 1
            End While

            accountGroups.Add(currentAccountID, accountRows.ToArray())
        End While

        ' Process each account
        Dim grandTotalOpening As Decimal = 0
        Dim grandTotalReceipts As Decimal = 0
        Dim grandTotalPayments As Decimal = 0
        Dim grandTotalBalance As Decimal = 0
        Dim serialNo As Integer = 1

        For Each accountID As Integer In accountIDs
            Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
            Dim openingBalance As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
            Dim receipts As Decimal = 0
            Dim payments As Decimal = 0

            ' Calculate receipts (TransTypeID = 27 & 29 only) and payments 
            For Each row As DataRow In accountGroups(accountID)
                Dim amount As Decimal = CDec(row("Amount"))
                Dim transTypeID As Integer = CInt(row("TransTypeID"))

                If transTypeID = 27 Then
                    receipts += amount
                ElseIf transTypeID = 29 Then
                    Dim drCrID As Integer = CInt(row("DrCrID"))
                    If drCrID = 2 Then
                        receipts += amount
                    ElseIf drCrID = 1 Then
                        payments += amount
                    End If
                ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                    payments += amount


                End If
            Next


            Dim balance As Decimal = openingBalance + receipts - payments

            ' Add to DataGridView with formatted numbers
            dgvReport.Rows.Add(serialNo,
                              accountName,
                              openingBalance.ToString("#,##0.00"),
                              receipts.ToString("#,##0.00"),
                              payments.ToString("#,##0.00"),
                              balance.ToString("#,##0.00"))
            serialNo += 1

            ' Add to grand totals
            grandTotalOpening += openingBalance
            grandTotalReceipts += receipts
            grandTotalPayments += payments
            grandTotalBalance += balance
        Next

        ' Add totals row
        Dim rowIndex As Integer = dgvReport.Rows.Add("",
                                                    "TOTALS",
                                                    grandTotalOpening.ToString("#,##0.00"),
                                                    grandTotalReceipts.ToString("#,##0.00"),
                                                    grandTotalPayments.ToString("#,##0.00"),
                                                    grandTotalBalance.ToString("#,##0.00"))
        With dgvReport.Rows(rowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub

    Private Sub ProcessContributionData3(ByVal dt As DataTable)
        ' Get opening balances
        Dim rawOpeningBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()

        ' Group data by AccountID
        Dim accountGroups As New Dictionary(Of Integer, DataRow())
        Dim accountIDs As New List(Of Integer)

        Dim dv As New DataView(dt)
        dv.Sort = "AccountID"

        Dim i As Integer = 0
        While i < dv.Count
            Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
            accountIDs.Add(currentAccountID)

            Dim accountRows As New List(Of DataRow)
            While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                accountRows.Add(dv(i).Row)
                i += 1
            End While

            accountGroups.Add(currentAccountID, accountRows.ToArray())
        End While

        ' Prepare accumulators
        Dim serialNo As Integer = 1
        Dim grandTotalOpening As Decimal = 0
        Dim grandTotalReceipts As Decimal = 0
        Dim grandTotalPayments As Decimal = 0
        Dim grandTotalBalance As Decimal = 0

        ' TRUST FUND grouping
        Dim trustFundIDs As Integer() = {6, 7, 8, 9, 10}
        Dim trustOpening, trustReceipts, trustPayments As Decimal

        ' ThanksGiving Local (half of AccountID 10)
        Dim thanksOpening, thanksReceipts, thanksPayments As Decimal

        For Each accountID As Integer In accountIDs
            Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
            Dim rows = accountGroups(accountID)

            Dim openingBalance As Decimal = If(rawOpeningBalances.ContainsKey(accountID), rawOpeningBalances(accountID), 0)
            Dim receipts As Decimal = 0
            Dim payments As Decimal = 0

            For Each row As DataRow In rows
                Dim amount As Decimal = CDec(row("Amount"))
                Dim transTypeID As Integer = CInt(row("TransTypeID"))
                Dim drCrID As Integer = If(IsDBNull(row("DrCrID")), 0, CInt(row("DrCrID")))

                If transTypeID = 27 Then
                    receipts += amount
                ElseIf transTypeID = 29 Then
                    If drCrID = 2 Then
                        receipts += amount
                    ElseIf drCrID = 1 Then
                        payments += amount
                    End If
                ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                    payments += amount
                End If
            Next

            ' Special logic for AccountID = 10
            If accountID = 10 Then
                ' 50% to ThanksGiving Local
                thanksOpening += openingBalance / 2
                thanksReceipts += receipts / 2
                thanksPayments += payments / 2

                ' 50% to Trust Fund
                trustOpening += openingBalance / 2
                trustReceipts += receipts / 2
                trustPayments += payments / 2

            ElseIf trustFundIDs.Contains(accountID) Then
                ' Group into Trust Fund
                trustOpening += openingBalance
                trustReceipts += receipts
                trustPayments += payments
            Else
                ' Regular account
                Dim balance = openingBalance + receipts - payments
                dgvReport.Rows.Add(serialNo,
                                   accountName,
                                   openingBalance.ToString("#,##0.00"),
                                   receipts.ToString("#,##0.00"),
                                   payments.ToString("#,##0.00"),
                                   balance.ToString("#,##0.00"))
                serialNo += 1

                grandTotalOpening += openingBalance
                grandTotalReceipts += receipts
                grandTotalPayments += payments
                grandTotalBalance += balance
            End If
        Next

        ' Add ThanksGiving Local
        Dim thanksBalance As Decimal = thanksOpening + thanksReceipts - thanksPayments
        dgvReport.Rows.Add(serialNo, "ThanksGiving Local",
                           thanksOpening.ToString("#,##0.00"),
                           thanksReceipts.ToString("#,##0.00"),
                           thanksPayments.ToString("#,##0.00"),
                           thanksBalance.ToString("#,##0.00"))
        serialNo += 1
        grandTotalOpening += thanksOpening
        grandTotalReceipts += thanksReceipts
        grandTotalPayments += thanksPayments
        grandTotalBalance += thanksBalance

        ' Add Trust Fund
        Dim trustBalance As Decimal = trustOpening + trustReceipts - trustPayments
        dgvReport.Rows.Add(serialNo, "TRUST FUND",
                           trustOpening.ToString("#,##0.00"),
                           trustReceipts.ToString("#,##0.00"),
                           trustPayments.ToString("#,##0.00"),
                           trustBalance.ToString("#,##0.00"))
        serialNo += 1
        grandTotalOpening += trustOpening
        grandTotalReceipts += trustReceipts
        grandTotalPayments += trustPayments
        grandTotalBalance += trustBalance

        ' Totals row
        Dim rowIndex As Integer = dgvReport.Rows.Add("",
            "TOTALS",
            grandTotalOpening.ToString("#,##0.00"),
            grandTotalReceipts.ToString("#,##0.00"),
            grandTotalPayments.ToString("#,##0.00"),
            grandTotalBalance.ToString("#,##0.00"))
        With dgvReport.Rows(rowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub

    ' Add these at the CLASS LEVEL (not inside any method)
    'Private Const TRUST_FUND_KEY As Integer = -1
    'Private Const THANKSGIVING_CHURCH_KEY As Integer = -2
    'Private ReadOnly TrustFundAccounts As Integer() = {84, 88, 87, 86, 85} ' Must match ProcessContributionData
    Private Const AccountToSplit As Integer = 86 ' The account that gets split (86 instead of 10)

    Private Sub ProcessContributionDataWorking(ByVal dt As DataTable)
        Dim openingBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()

        ' Get pre-calculated opening balances
        Dim trustFundOpening As Decimal = If(openingBalances.ContainsKey(TRUST_FUND_KEY), openingBalances(TRUST_FUND_KEY), 0)
        Dim thanksgivingOpening As Decimal = If(openingBalances.ContainsKey(THANKSGIVING_CHURCH_KEY), openingBalances(THANKSGIVING_CHURCH_KEY), 0)

        ' Group data by AccountID
        Dim accountGroups As New Dictionary(Of Integer, DataRow())
        Dim accountIDs As New List(Of Integer)

        Dim dv As New DataView(dt)
        dv.Sort = "AccountID"

        Dim i As Integer = 0
        While i < dv.Count
            Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
            accountIDs.Add(currentAccountID)

            ' Find all rows for this account
            Dim accountRows As New List(Of DataRow)
            While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                accountRows.Add(dv(i).Row)
                i += 1
            End While

            accountGroups.Add(currentAccountID, accountRows.ToArray())
        End While

        ' Variables for transaction totals
        Dim trustFundReceipts As Decimal = 0
        Dim trustFundPayments As Decimal = 0
        Dim thanksgivingReceipts As Decimal = 0
        Dim thanksgivingPayments As Decimal = 0

        ' Process special accounts
        For Each accountID As Integer In accountIDs
            If TrustFundAccounts.Contains(accountID) Then
                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If accountID = AccountToSplit Then
                        ' Split transactions for account 86
                        Dim halfAmount As Decimal = amount / 2

                        If transTypeID = 27 Then ' Receipt
                            thanksgivingReceipts += halfAmount
                            trustFundReceipts += halfAmount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then ' Receipt
                                thanksgivingReceipts += halfAmount
                                trustFundReceipts += halfAmount
                            Else ' Payment
                                thanksgivingPayments += halfAmount
                                trustFundPayments += halfAmount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then ' Payment
                            thanksgivingPayments += halfAmount
                            trustFundPayments += halfAmount
                        End If
                    Else
                        ' Regular trust fund accounts
                        If transTypeID = 27 Then
                            trustFundReceipts += amount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then
                                trustFundReceipts += amount
                            Else
                                trustFundPayments += amount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                            trustFundPayments += amount
                        End If
                    End If
                Next
            End If
        Next

        ' Calculate final balances
        Dim trustFundBalance As Decimal = trustFundOpening + trustFundReceipts - trustFundPayments
        Dim thanksgivingBalance As Decimal = thanksgivingOpening + thanksgivingReceipts - thanksgivingPayments

        ' Display in DataGridView
        dgvReport.Rows.Clear()
        Dim serialNo As Integer = 1

        ' Add special account rows
        dgvReport.Rows.Add(serialNo, "ENF TRUSTFUND",
                          trustFundOpening.ToString("#,##0.00"),
                          trustFundReceipts.ToString("#,##0.00"),
                          trustFundPayments.ToString("#,##0.00"),
                          trustFundBalance.ToString("#,##0.00"))
        serialNo += 1

        dgvReport.Rows.Add(serialNo, "THANKSGIVING LOCAL CHURCH",
                          thanksgivingOpening.ToString("#,##0.00"),
                          thanksgivingReceipts.ToString("#,##0.00"),
                          thanksgivingPayments.ToString("#,##0.00"),
                          thanksgivingBalance.ToString("#,##0.00"))
        serialNo += 1

        ' Process regular accounts
        Dim grandTotalOpening As Decimal = trustFundOpening + thanksgivingOpening
        Dim grandTotalReceipts As Decimal = trustFundReceipts + thanksgivingReceipts
        Dim grandTotalPayments As Decimal = trustFundPayments + thanksgivingPayments
        Dim grandTotalBalance As Decimal = trustFundBalance + thanksgivingBalance

        For Each accountID As Integer In accountIDs
            If Not TrustFundAccounts.Contains(accountID) Then
                Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                Dim receipts As Decimal = 0
                Dim payments As Decimal = 0

                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If transTypeID = 27 Then
                        receipts += amount
                    ElseIf transTypeID = 29 Then
                        If drCrID = 2 Then
                            receipts += amount
                        Else
                            payments += amount
                        End If
                    ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                        payments += amount
                    End If
                Next

                Dim balance As Decimal = accountOpening + receipts - payments
                dgvReport.Rows.Add(serialNo, accountName,
                                  accountOpening.ToString("#,##0.00"),
                                  receipts.ToString("#,##0.00"),
                                  payments.ToString("#,##0.00"),
                                  balance.ToString("#,##0.00"))
                serialNo += 1

                ' Update grand totals
                grandTotalOpening += accountOpening
                grandTotalReceipts += receipts
                grandTotalPayments += payments
                grandTotalBalance += balance
            End If
        Next

        ' Add totals row
        Dim rowIndex As Integer = dgvReport.Rows.Add("", "TOTALS",
                                                    grandTotalOpening.ToString("#,##0.00"),
                                                    grandTotalReceipts.ToString("#,##0.00"),
                                                    grandTotalPayments.ToString("#,##0.00"),
                                                    grandTotalBalance.ToString("#,##0.00"))
        With dgvReport.Rows(rowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub


    Private Sub ProcessContributionDataNOENF(ByVal dt As DataTable)
        Dim openingBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()

        ' Get pre-calculated opening balances
        Dim trustFundOpening As Decimal = If(openingBalances.ContainsKey(TRUST_FUND_KEY), openingBalances(TRUST_FUND_KEY), 0)
        Dim thanksgivingOpening As Decimal = If(openingBalances.ContainsKey(THANKSGIVING_CHURCH_KEY), openingBalances(THANKSGIVING_CHURCH_KEY), 0)

        ' Group data by AccountID
        Dim accountGroups As New Dictionary(Of Integer, DataRow())
        Dim accountIDs As New List(Of Integer)

        Dim dv As New DataView(dt)
        dv.Sort = "AccountID"

        Dim i As Integer = 0
        While i < dv.Count
            Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
            accountIDs.Add(currentAccountID)

            ' Find all rows for this account
            Dim accountRows As New List(Of DataRow)
            While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                accountRows.Add(dv(i).Row)
                i += 1
            End While

            accountGroups.Add(currentAccountID, accountRows.ToArray())
        End While

        ' Variables for transaction totals
        Dim trustFundReceipts As Decimal = 0
        Dim trustFundPayments As Decimal = 0
        Dim thanksgivingReceipts As Decimal = 0
        Dim thanksgivingPayments As Decimal = 0

        ' Process special accounts
        For Each accountID As Integer In accountIDs
            If TrustFundAccounts.Contains(accountID) Then
                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If accountID = AccountToSplit Then
                        ' Split transactions for account 86
                        Dim halfAmount As Decimal = amount / 2

                        If transTypeID = 27 Then ' Receipt
                            thanksgivingReceipts += halfAmount
                            trustFundReceipts += halfAmount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then ' Receipt
                                thanksgivingReceipts += halfAmount
                                trustFundReceipts += halfAmount
                            Else ' Payment
                                thanksgivingPayments += halfAmount
                                trustFundPayments += halfAmount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then ' Payment
                            thanksgivingPayments += halfAmount
                            trustFundPayments += halfAmount
                        End If
                    Else
                        ' Regular trust fund accounts
                        If transTypeID = 27 Then
                            trustFundReceipts += amount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then
                                trustFundReceipts += amount
                            Else
                                trustFundPayments += amount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                            trustFundPayments += amount
                        End If
                    End If
                Next
            End If
        Next

        ' Calculate final balances
        Dim trustFundBalance As Decimal = trustFundOpening + trustFundReceipts - trustFundPayments
        Dim thanksgivingBalance As Decimal = thanksgivingOpening + thanksgivingReceipts - thanksgivingPayments

        ' Display in DataGridView
        dgvReport.Rows.Clear()
        Dim serialNo As Integer = 1

        ' Add ENF TRUSTFUND group header
        Dim trustFundRowIndex As Integer = dgvReport.Rows.Add(serialNo, "ENF TRUSTFUND",
                          trustFundOpening.ToString("#,##0.00"),
                          trustFundReceipts.ToString("#,##0.00"),
                          trustFundPayments.ToString("#,##0.00"),
                          trustFundBalance.ToString("#,##0.00"))
        With dgvReport.Rows(trustFundRowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
        End With
        serialNo += 1

        ' Add individual trust fund accounts under the group (in italics)
        For Each accountID As Integer In accountIDs
            If TrustFundAccounts.Contains(accountID) AndAlso accountID <> AccountToSplit Then
                Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                Dim receipts As Decimal = 0
                Dim payments As Decimal = 0

                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If transTypeID = 27 Then
                        receipts += amount
                    ElseIf transTypeID = 29 Then
                        If drCrID = 2 Then
                            receipts += amount
                        Else
                            payments += amount
                        End If
                    ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                        payments += amount
                    End If
                Next

                Dim balance As Decimal = accountOpening + receipts - payments
                Dim accountRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    " & accountName,
                                  accountOpening.ToString("#,##0.00"),
                                  receipts.ToString("#,##0.00"),
                                  payments.ToString("#,##0.00"),
                                  balance.ToString("#,##0.00"))
                With dgvReport.Rows(accountRowIndex)
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                End With
                serialNo += 1
            End If
        Next

        ' Add THANKSGIVING LOCAL CHURCH group header
        Dim thanksgivingRowIndex As Integer = dgvReport.Rows.Add(serialNo, "THANKSGIVING LOCAL CHURCH",
                          thanksgivingOpening.ToString("#,##0.00"),
                          thanksgivingReceipts.ToString("#,##0.00"),
                          thanksgivingPayments.ToString("#,##0.00"),
                          thanksgivingBalance.ToString("#,##0.00"))
        With dgvReport.Rows(thanksgivingRowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
        End With
        serialNo += 1

        ' Add the split account (86) under Thanksgiving group (in italics)
        If accountIDs.Contains(AccountToSplit) Then
            Dim splitAccountName As String = accountGroups(AccountToSplit)(0)("Account").ToString()
            Dim splitAccountOpening As Decimal = If(openingBalances.ContainsKey(AccountToSplit), openingBalances(AccountToSplit) / 2, 0)
            Dim splitReceipts As Decimal = 0
            Dim splitPayments As Decimal = 0

            For Each row As DataRow In accountGroups(AccountToSplit)
                Dim amount As Decimal = CDec(row("Amount"))
                Dim transTypeID As Integer = CInt(row("TransTypeID"))
                Dim drCrID As Integer = CInt(row("DrCrID"))

                Dim halfAmount As Decimal = amount / 2

                If transTypeID = 27 Then
                    splitReceipts += halfAmount
                ElseIf transTypeID = 29 Then
                    If drCrID = 2 Then
                        splitReceipts += halfAmount
                    Else
                        splitPayments += halfAmount
                    End If
                ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                    splitPayments += halfAmount
                End If
            Next

            Dim splitBalance As Decimal = splitAccountOpening + splitReceipts - splitPayments
            Dim splitRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    " & splitAccountName,
                              splitAccountOpening.ToString("#,##0.00"),
                              splitReceipts.ToString("#,##0.00"),
                              splitPayments.ToString("#,##0.00"),
                              splitBalance.ToString("#,##0.00"))
            With dgvReport.Rows(splitRowIndex)
                .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
            End With
            serialNo += 1
        End If

        ' Process regular accounts (non-trust fund)
        Dim grandTotalOpening As Decimal = trustFundOpening + thanksgivingOpening
        Dim grandTotalReceipts As Decimal = trustFundReceipts + thanksgivingReceipts
        Dim grandTotalPayments As Decimal = trustFundPayments + thanksgivingPayments
        Dim grandTotalBalance As Decimal = trustFundBalance + thanksgivingBalance

        For Each accountID As Integer In accountIDs
            If Not TrustFundAccounts.Contains(accountID) Then
                Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                Dim receipts As Decimal = 0
                Dim payments As Decimal = 0

                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If transTypeID = 27 Then
                        receipts += amount
                    ElseIf transTypeID = 29 Then
                        If drCrID = 2 Then
                            receipts += amount
                        Else
                            payments += amount
                        End If
                    ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                        payments += amount
                    End If
                Next

                Dim balance As Decimal = accountOpening + receipts - payments
                dgvReport.Rows.Add(serialNo, accountName,
                                  accountOpening.ToString("#,##0.00"),
                                  receipts.ToString("#,##0.00"),
                                  payments.ToString("#,##0.00"),
                                  balance.ToString("#,##0.00"))
                serialNo += 1

                ' Update grand totals
                grandTotalOpening += accountOpening
                grandTotalReceipts += receipts
                grandTotalPayments += payments
                grandTotalBalance += balance
            End If
        Next

        ' Add totals row
        Dim totalsRowIndex As Integer = dgvReport.Rows.Add("", "TOTALS",
                                                    grandTotalOpening.ToString("#,##0.00"),
                                                    grandTotalReceipts.ToString("#,##0.00"),
                                                    grandTotalPayments.ToString("#,##0.00"),
                                                    grandTotalBalance.ToString("#,##0.00"))
        With dgvReport.Rows(totalsRowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub

#Region "Here then"
    Private Sub ProcessContributionDataOLD(ByVal dt As DataTable)

        Dim openingBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()

        ' Get pre-calculated opening balances
        Dim trustFundOpening As Decimal = If(openingBalances.ContainsKey(TRUST_FUND_KEY), openingBalances(TRUST_FUND_KEY), 0)
        Dim thanksgivingOpening As Decimal = If(openingBalances.ContainsKey(THANKSGIVING_CHURCH_KEY), openingBalances(THANKSGIVING_CHURCH_KEY), 0)

        ' Group data by AccountID
        Dim accountGroups As New Dictionary(Of Integer, DataRow())
        Dim accountIDs As New List(Of Integer)

        Dim dv As New DataView(dt)
        dv.Sort = "AccountID"

        Dim i As Integer = 0
        While i < dv.Count
            Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
            accountIDs.Add(currentAccountID)

            ' Find all rows for this account
            Dim accountRows As New List(Of DataRow)
            While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                accountRows.Add(dv(i).Row)
                i += 1
            End While

            accountGroups.Add(currentAccountID, accountRows.ToArray())
        End While

        ' Variables for transaction totals
        Dim trustFundReceipts As Decimal = 0
        Dim trustFundPayments As Decimal = 0
        Dim thanksgivingReceipts As Decimal = 0
        Dim thanksgivingPayments As Decimal = 0
        Dim thanksgivingENFReceipts As Decimal = 0
        Dim thanksgivingENFPayments As Decimal = 0

        ' Process special accounts
        For Each accountID As Integer In accountIDs
            If TrustFundAccounts.Contains(accountID) Then
                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If accountID = AccountToSplit Then
                        ' Split transactions for account 86
                        Dim halfAmount As Decimal = amount / 2

                        If transTypeID = 27 Then ' Receipt
                            thanksgivingReceipts += halfAmount
                            trustFundReceipts += halfAmount
                            thanksgivingENFReceipts += halfAmount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then ' Receipt
                                thanksgivingReceipts += halfAmount
                                trustFundReceipts += halfAmount
                                thanksgivingENFReceipts += halfAmount
                            Else ' Payment
                                thanksgivingReceipts -= halfAmount
                                trustFundReceipts -= halfAmount
                                thanksgivingENFReceipts -= halfAmount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then ' Payment
                            thanksgivingPayments += halfAmount
                            trustFundPayments += halfAmount
                            thanksgivingENFPayments += halfAmount
                        End If
                    Else
                        ' Regular trust fund accounts
                        If transTypeID = 27 Then
                            trustFundReceipts += amount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then
                                trustFundReceipts += amount
                            Else
                                trustFundReceipts -= amount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                            trustFundPayments += amount
                        End If
                    End If
                Next
            End If
        Next

        ' Calculate final balances
        Dim trustFundBalance As Decimal = trustFundOpening + trustFundReceipts - trustFundPayments
        Dim thanksgivingBalance As Decimal = thanksgivingOpening + thanksgivingReceipts - thanksgivingPayments
        Dim thanksgivingENFBalance As Decimal = (If(openingBalances.ContainsKey(AccountToSplit), openingBalances(AccountToSplit) / 2, 0)) + _
                                               thanksgivingENFReceipts - thanksgivingENFPayments

        ' Display in DataGridView
        dgvReport.Rows.Clear()
        Dim serialNo As Integer = 1

        ' Add ENF TRUSTFUND group header
        Dim trustFundRowIndex As Integer = dgvReport.Rows.Add(serialNo, "ENF TRUSTFUND",
                          trustFundOpening.ToString("#,##0.00"),
                          trustFundReceipts.ToString("#,##0.00"),
                          trustFundPayments.ToString("#,##0.00"),
                          trustFundBalance.ToString("#,##0.00"))
        With dgvReport.Rows(trustFundRowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
        End With
        serialNo += 1

        ' Add individual trust fund accounts under the group (in italics)
        For Each accountID As Integer In accountIDs
            If TrustFundAccounts.Contains(accountID) AndAlso accountID <> AccountToSplit Then
                Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                Dim receipts As Decimal = 0
                Dim payments As Decimal = 0

                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If transTypeID = 27 Then
                        receipts += amount
                    ElseIf transTypeID = 29 Then
                        If drCrID = 2 Then
                            receipts += amount
                        Else
                            receipts -= amount
                        End If
                    ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                        payments += amount
                    End If
                Next

                Dim balance As Decimal = accountOpening + receipts - payments
                Dim accountRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    " & accountName,
                                  accountOpening.ToString("#,##0.00"),
                                  receipts.ToString("#,##0.00"),
                                  payments.ToString("#,##0.00"),
                                  balance.ToString("#,##0.00"))
                With dgvReport.Rows(accountRowIndex)
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                End With
                serialNo += 1
            End If
        Next

        ' Add the ENF portion of Thanksgiving under ENF TRUSTFUND group
        If accountIDs.Contains(AccountToSplit) Then
            Dim thanksgivingENFRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    Thanks Giving ENF Funds",
                              (If(openingBalances.ContainsKey(AccountToSplit), openingBalances(AccountToSplit) / 2, 0)).ToString("#,##0.00"),
                              thanksgivingENFReceipts.ToString("#,##0.00"),
                              thanksgivingENFPayments.ToString("#,##0.00"),
                              thanksgivingENFBalance.ToString("#,##0.00"))
            With dgvReport.Rows(thanksgivingENFRowIndex)
                .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
            End With
            serialNo += 1
        End If

        ' Add THANKSGIVING LOCAL CHURCH group header
        Dim thanksgivingRowIndex As Integer = dgvReport.Rows.Add(serialNo, "THANKSGIVING LOCAL CHURCH",
                          thanksgivingOpening.ToString("#,##0.00"),
                          thanksgivingReceipts.ToString("#,##0.00"),
                          thanksgivingPayments.ToString("#,##0.00"),
                          thanksgivingBalance.ToString("#,##0.00"))
        With dgvReport.Rows(thanksgivingRowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
        End With
        serialNo += 1

        ' Add the split account (86) under Thanksgiving group (in italics)
        If accountIDs.Contains(AccountToSplit) Then
            Dim splitAccountName As String = accountGroups(AccountToSplit)(0)("Account").ToString()
            Dim splitAccountOpening As Decimal = If(openingBalances.ContainsKey(AccountToSplit), openingBalances(AccountToSplit) / 2, 0)
            Dim splitReceipts As Decimal = 0
            Dim splitPayments As Decimal = 0

            For Each row As DataRow In accountGroups(AccountToSplit)
                Dim amount As Decimal = CDec(row("Amount"))
                Dim transTypeID As Integer = CInt(row("TransTypeID"))
                Dim drCrID As Integer = CInt(row("DrCrID"))

                Dim halfAmount As Decimal = amount / 2

                If transTypeID = 27 Then
                    splitReceipts += halfAmount
                ElseIf transTypeID = 29 Then
                    If drCrID = 2 Then
                        splitReceipts += halfAmount
                    Else
                        splitReceipts -= halfAmount
                    End If
                ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                    splitPayments += halfAmount
                End If
            Next

            Dim splitBalance As Decimal = splitAccountOpening + splitReceipts - splitPayments
            Dim splitRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    " & splitAccountName,
                              splitAccountOpening.ToString("#,##0.00"),
                              splitReceipts.ToString("#,##0.00"),
                              splitPayments.ToString("#,##0.00"),
                              splitBalance.ToString("#,##0.00"))
            With dgvReport.Rows(splitRowIndex)
                .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
            End With
            serialNo += 1
        End If

        ' Process regular accounts (non-trust fund)
        Dim grandTotalOpening As Decimal = trustFundOpening + thanksgivingOpening
        Dim grandTotalReceipts As Decimal = trustFundReceipts + thanksgivingReceipts
        Dim grandTotalPayments As Decimal = trustFundPayments + thanksgivingPayments
        Dim grandTotalBalance As Decimal = trustFundBalance + thanksgivingBalance

        For Each accountID As Integer In accountIDs
            If Not TrustFundAccounts.Contains(accountID) Then
                Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                Dim receipts As Decimal = 0
                Dim payments As Decimal = 0

                For Each row As DataRow In accountGroups(accountID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If transTypeID = 27 Then
                        receipts += amount
                    ElseIf transTypeID = 29 Then
                        If drCrID = 2 Then
                            receipts += amount
                        Else
                            receipts -= amount
                        End If
                    ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                        payments += amount
                    End If
                Next

                Dim balance As Decimal = accountOpening + receipts - payments
                dgvReport.Rows.Add(serialNo, accountName,
                                  accountOpening.ToString("#,##0.00"),
                                  receipts.ToString("#,##0.00"),
                                  payments.ToString("#,##0.00"),
                                  balance.ToString("#,##0.00"))
                serialNo += 1

                ' Update grand totals
                grandTotalOpening += accountOpening
                grandTotalReceipts += receipts
                grandTotalPayments += payments
                grandTotalBalance += balance
            End If
        Next

        ' Add totals row
        Dim totalsRowIndex As Integer = dgvReport.Rows.Add("", "TOTALS",
                                                    grandTotalOpening.ToString("#,##0.00"),
                                                    grandTotalReceipts.ToString("#,##0.00"),
                                                    grandTotalPayments.ToString("#,##0.00"),
                                                    grandTotalBalance.ToString("#,##0.00"))
        With dgvReport.Rows(totalsRowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub

    Private Sub ProcessContributionDataOLD1(ByVal dt As DataTable)
        Dim openingBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()
        Dim handleIndividually As Boolean = OptInCheckBox.Checked

        Try
            ' Group data by AccountID
            Dim accountGroups As New Dictionary(Of Integer, DataRow())
            Dim accountIDs As New List(Of Integer)

            Dim dv As New DataView(dt)
            dv.Sort = "AccountID"

            Dim i As Integer = 0
            While i < dv.Count
                Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
                accountIDs.Add(currentAccountID)

                ' Find all rows for this account
                Dim accountRows As New List(Of DataRow)
                While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                    accountRows.Add(dv(i).Row)
                    i += 1
                End While

                accountGroups.Add(currentAccountID, accountRows.ToArray())
            End While

            ' Clear the DataGridView
            dgvReport.Rows.Clear()
            Dim serialNo As Integer = 1
            Dim grandTotalOpening As Decimal = 0
            Dim grandTotalReceipts As Decimal = 0
            Dim grandTotalPayments As Decimal = 0
            Dim grandTotalBalance As Decimal = 0

            If handleIndividually Then
                ' Process all accounts individually without any grouping
                Dim sortedAccounts = From accountID In accountIDs
                    Let accountName = accountGroups(accountID)(0)("Account").ToString()
                    Order By accountName
                    Select accountID

                For Each accountID As Integer In sortedAccounts
                    Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                    Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                    Dim receipts As Decimal = 0
                    Dim payments As Decimal = 0

                    For Each row As DataRow In accountGroups(accountID)
                        Dim amount As Decimal = CDec(row("Amount"))
                        Dim transTypeID As Integer = CInt(row("TransTypeID"))
                        Dim drCrID As Integer = CInt(row("DrCrID"))

                        If transTypeID = 27 Then ' Receipt
                            receipts += amount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then ' Receipt
                                receipts += amount
                            Else ' Payment
                                receipts -= amount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then ' Payment
                            payments += amount
                        End If
                    Next

                    Dim balance As Decimal = accountOpening + receipts - payments
                    dgvReport.Rows.Add(serialNo, accountName,
                                      accountOpening.ToString("#,##0.00"),
                                      receipts.ToString("#,##0.00"),
                                      payments.ToString("#,##0.00"),
                                      balance.ToString("#,##0.00"))
                    serialNo += 1

                    ' Update grand totals
                    grandTotalOpening += accountOpening
                    grandTotalReceipts += receipts
                    grandTotalPayments += payments
                    grandTotalBalance += balance
                Next
            Else
                ' Original grouping logic for when OptInCheckBox is not checked
                ' Get pre-calculated opening balances
                Dim trustFundOpening As Decimal = If(openingBalances.ContainsKey(TRUST_FUND_KEY), openingBalances(TRUST_FUND_KEY), 0)
                Dim thanksgivingOpening As Decimal = If(openingBalances.ContainsKey(THANKSGIVING_CHURCH_KEY), openingBalances(THANKSGIVING_CHURCH_KEY), 0)

                ' Variables for transaction totals
                Dim trustFundReceipts As Decimal = 0
                Dim trustFundPayments As Decimal = 0
                Dim thanksgivingReceipts As Decimal = 0
                Dim thanksgivingPayments As Decimal = 0
                Dim thanksgivingENFReceipts As Decimal = 0
                Dim thanksgivingENFPayments As Decimal = 0

                ' Process special accounts
                For Each accountID As Integer In accountIDs
                    If TrustFundAccounts.Contains(accountID) Then
                        For Each row As DataRow In accountGroups(accountID)
                            Dim amount As Decimal = CDec(row("Amount"))
                            Dim transTypeID As Integer = CInt(row("TransTypeID"))
                            Dim drCrID As Integer = CInt(row("DrCrID"))

                            If accountID = AccountToSplit Then
                                ' Split transactions for account 86
                                Dim halfAmount As Decimal = amount / 2

                                If transTypeID = 27 Then ' Receipt
                                    thanksgivingReceipts += halfAmount
                                    trustFundReceipts += halfAmount
                                    thanksgivingENFReceipts += halfAmount
                                ElseIf transTypeID = 29 Then
                                    If drCrID = 2 Then ' Receipt
                                        thanksgivingReceipts += halfAmount
                                        trustFundReceipts += halfAmount
                                        thanksgivingENFReceipts += halfAmount
                                    Else ' Payment
                                        thanksgivingReceipts -= halfAmount
                                        trustFundReceipts -= halfAmount
                                        thanksgivingENFReceipts -= halfAmount
                                    End If
                                ElseIf transTypeID = 14 OrElse transTypeID = 30 Then ' Payment
                                    thanksgivingPayments += halfAmount
                                    trustFundPayments += halfAmount
                                    thanksgivingENFPayments += halfAmount
                                End If
                            Else
                                ' Regular trust fund accounts
                                If transTypeID = 27 Then
                                    trustFundReceipts += amount
                                ElseIf transTypeID = 29 Then
                                    If drCrID = 2 Then
                                        trustFundReceipts += amount
                                    Else
                                        trustFundReceipts -= amount
                                    End If
                                ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                                    trustFundPayments += amount
                                End If
                            End If
                        Next
                    End If
                Next

                ' Calculate final balances
                Dim trustFundBalance As Decimal = trustFundOpening + trustFundReceipts - trustFundPayments
                Dim thanksgivingBalance As Decimal = thanksgivingOpening + thanksgivingReceipts - thanksgivingPayments
                Dim thanksgivingENFBalance As Decimal = (If(openingBalances.ContainsKey(AccountToSplit), openingBalances(AccountToSplit) / 2, 0)) + _
                                                       thanksgivingENFReceipts - thanksgivingENFPayments

                ' Add ENF TRUSTFUND group header
                Dim trustFundRowIndex As Integer = dgvReport.Rows.Add(serialNo, "ENF TRUSTFUND",
                                  trustFundOpening.ToString("#,##0.00"),
                                  trustFundReceipts.ToString("#,##0.00"),
                                  trustFundPayments.ToString("#,##0.00"),
                                  trustFundBalance.ToString("#,##0.00"))
                With dgvReport.Rows(trustFundRowIndex)
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
                End With
                serialNo += 1
                grandTotalOpening += trustFundOpening
                grandTotalReceipts += trustFundReceipts
                grandTotalPayments += trustFundPayments
                grandTotalBalance += trustFundBalance

                ' Add individual trust fund accounts under the group (in italics)
                For Each accountID As Integer In accountIDs
                    If TrustFundAccounts.Contains(accountID) AndAlso accountID <> AccountToSplit Then
                        Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                        Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                        Dim receipts As Decimal = 0
                        Dim payments As Decimal = 0

                        For Each row As DataRow In accountGroups(accountID)
                            Dim amount As Decimal = CDec(row("Amount"))
                            Dim transTypeID As Integer = CInt(row("TransTypeID"))
                            Dim drCrID As Integer = CInt(row("DrCrID"))

                            If transTypeID = 27 Then
                                receipts += amount
                            ElseIf transTypeID = 29 Then
                                If drCrID = 2 Then
                                    receipts += amount
                                Else
                                    receipts -= amount
                                End If
                            ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                                payments += amount
                            End If
                        Next

                        Dim balance As Decimal = accountOpening + receipts - payments
                        Dim accountRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    " & accountName,
                                          accountOpening.ToString("#,##0.00"),
                                          receipts.ToString("#,##0.00"),
                                          payments.ToString("#,##0.00"),
                                          balance.ToString("#,##0.00"))
                        With dgvReport.Rows(accountRowIndex)
                            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                        End With
                        serialNo += 1
                    End If
                Next

                ' Add the ENF portion of Thanksgiving under ENF TRUSTFUND group
                If accountIDs.Contains(AccountToSplit) Then
                    Dim thanksgivingENFRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    Thanks Giving ENF Funds",
                                      (If(openingBalances.ContainsKey(AccountToSplit), openingBalances(AccountToSplit) / 2, 0)).ToString("#,##0.00"),
                                      thanksgivingENFReceipts.ToString("#,##0.00"),
                                      thanksgivingENFPayments.ToString("#,##0.00"),
                                      thanksgivingENFBalance.ToString("#,##0.00"))
                    With dgvReport.Rows(thanksgivingENFRowIndex)
                        .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                    End With
                    serialNo += 1
                End If

                ' Add THANKSGIVING LOCAL CHURCH group header
                Dim thanksgivingRowIndex As Integer = dgvReport.Rows.Add(serialNo, "THANKSGIVING LOCAL CHURCH",
                                  thanksgivingOpening.ToString("#,##0.00"),
                                  thanksgivingReceipts.ToString("#,##0.00"),
                                  thanksgivingPayments.ToString("#,##0.00"),
                                  thanksgivingBalance.ToString("#,##0.00"))
                With dgvReport.Rows(thanksgivingRowIndex)
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
                End With
                serialNo += 1
                grandTotalOpening += thanksgivingOpening
                grandTotalReceipts += thanksgivingReceipts
                grandTotalPayments += thanksgivingPayments
                grandTotalBalance += thanksgivingBalance

                ' Add the split account (86) under Thanksgiving group (in italics)
                If accountIDs.Contains(AccountToSplit) Then
                    Dim splitAccountName As String = accountGroups(AccountToSplit)(0)("Account").ToString()
                    Dim splitAccountOpening As Decimal = If(openingBalances.ContainsKey(AccountToSplit), openingBalances(AccountToSplit) / 2, 0)
                    Dim splitReceipts As Decimal = 0
                    Dim splitPayments As Decimal = 0

                    For Each row As DataRow In accountGroups(AccountToSplit)
                        Dim amount As Decimal = CDec(row("Amount"))
                        Dim transTypeID As Integer = CInt(row("TransTypeID"))
                        Dim drCrID As Integer = CInt(row("DrCrID"))

                        Dim halfAmount As Decimal = amount / 2

                        If transTypeID = 27 Then
                            splitReceipts += halfAmount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then
                                splitReceipts += halfAmount
                            Else
                                splitReceipts -= halfAmount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                            splitPayments += halfAmount
                        End If
                    Next

                    Dim splitBalance As Decimal = splitAccountOpening + splitReceipts - splitPayments
                    Dim splitRowIndex As Integer = dgvReport.Rows.Add(serialNo, "    " & splitAccountName,
                                      splitAccountOpening.ToString("#,##0.00"),
                                      splitReceipts.ToString("#,##0.00"),
                                      splitPayments.ToString("#,##0.00"),
                                      splitBalance.ToString("#,##0.00"))
                    With dgvReport.Rows(splitRowIndex)
                        .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                    End With
                    serialNo += 1
                End If

                ' Process regular accounts (non-trust fund)
                For Each accountID As Integer In accountIDs
                    If Not TrustFundAccounts.Contains(accountID) Then
                        Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                        Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                        Dim receipts As Decimal = 0
                        Dim payments As Decimal = 0

                        For Each row As DataRow In accountGroups(accountID)
                            Dim amount As Decimal = CDec(row("Amount"))
                            Dim transTypeID As Integer = CInt(row("TransTypeID"))
                            Dim drCrID As Integer = CInt(row("DrCrID"))

                            If transTypeID = 27 Then
                                receipts += amount
                            ElseIf transTypeID = 29 Then
                                If drCrID = 2 Then
                                    receipts += amount
                                Else
                                    receipts -= amount
                                End If
                            ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                                payments += amount
                            End If
                        Next

                        Dim balance As Decimal = accountOpening + receipts - payments
                        dgvReport.Rows.Add(serialNo, accountName,
                                          accountOpening.ToString("#,##0.00"),
                                          receipts.ToString("#,##0.00"),
                                          payments.ToString("#,##0.00"),
                                          balance.ToString("#,##0.00"))
                        serialNo += 1

                        ' Update grand totals
                        grandTotalOpening += accountOpening
                        grandTotalReceipts += receipts
                        grandTotalPayments += payments
                        grandTotalBalance += balance
                    End If
                Next
            End If

            ' Add totals row
            Dim totalsRowIndex As Integer = dgvReport.Rows.Add("", "TOTALS",
                                                        grandTotalOpening.ToString("#,##0.00"),
                                                        grandTotalReceipts.ToString("#,##0.00"),
                                                        grandTotalPayments.ToString("#,##0.00"),
                                                        grandTotalBalance.ToString("#,##0.00"))
            With dgvReport.Rows(totalsRowIndex)
                .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
                .DefaultCellStyle.BackColor = Color.LightGray
            End With

        Catch ex As Exception
            MessageBox.Show("Error processing contribution data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ProcessContributionDataAll(ByVal dt As DataTable)

        Dim openingBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()


        Dim handleIndividually As Boolean = OptInCheckBox.Checked

        Try
            ' Group data by AccountID
            Dim accountGroups As New Dictionary(Of Integer, DataRow())
            Dim accountIDs As New List(Of Integer)

            Dim dv As New DataView(dt)
            dv.Sort = "AccountID"

            Dim i As Integer = 0
            While i < dv.Count
                Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
                accountIDs.Add(currentAccountID)

                ' Find all rows for this account
                Dim accountRows As New List(Of DataRow)
                While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                    accountRows.Add(dv(i).Row)
                    i += 1
                End While

                accountGroups.Add(currentAccountID, accountRows.ToArray())
            End While

            ' Clear the DataGridView
            dgvReport.Rows.Clear()
            Dim serialNo As Integer = 1
            Dim grandTotalOpening As Decimal = 0
            Dim grandTotalReceipts As Decimal = 0
            Dim grandTotalPayments As Decimal = 0
            Dim grandTotalBalance As Decimal = 0

            If handleIndividually Then
                ' Process all accounts individually without any grouping, sorted alphabetically
                Dim sortedAccounts = From accountID In accountIDs
                                    Let accountName = accountGroups(accountID)(0)("Account").ToString()
                                    Order By accountName
                                    Select accountID

                For Each accountID As Integer In sortedAccounts
                    Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                    Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                    Dim receipts As Decimal = 0
                    Dim payments As Decimal = 0

                    For Each row As DataRow In accountGroups(accountID)
                        Dim amount As Decimal = CDec(row("Amount"))
                        Dim transTypeID As Integer = CInt(row("TransTypeID"))
                        Dim drCrID As Integer = CInt(row("DrCrID"))

                        If transTypeID = 27 Then ' Receipt
                            receipts += amount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then ' Receipt
                                receipts += amount
                            Else ' Payment
                                receipts -= amount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then ' Payment
                            payments += amount
                        End If
                    Next

                    Dim balance As Decimal = accountOpening + receipts - payments
                    dgvReport.Rows.Add(serialNo, accountName,
                                      accountOpening.ToString("#,##0.00"),
                                      receipts.ToString("#,##0.00"),
                                      payments.ToString("#,##0.00"),
                                      balance.ToString("#,##0.00"))
                    serialNo += 1

                    ' Update grand totals
                    grandTotalOpening += accountOpening
                    grandTotalReceipts += receipts
                    grandTotalPayments += payments
                    grandTotalBalance += balance
                Next
            Else
                ' Original grouping logic with alphabetical sorting for regular accounts
                ' [Keep all the trust fund and thanksgiving grouping code exactly as is...]

                ' Only change needed is for regular accounts processing:
                ' Process regular accounts (non-trust fund) alphabetically
                Dim sortedRegularAccounts = From accountID In accountIDs
                                           Where Not TrustFundAccounts.Contains(accountID)
                                           Let accountName = accountGroups(accountID)(0)("Account").ToString()
                                           Order By accountName
                                           Select accountID

                For Each accountID As Integer In sortedRegularAccounts
                    Dim accountName As String = accountGroups(accountID)(0)("Account").ToString()
                    Dim accountOpening As Decimal = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
                    Dim receipts As Decimal = 0
                    Dim payments As Decimal = 0

                    For Each row As DataRow In accountGroups(accountID)
                        Dim amount As Decimal = CDec(row("Amount"))
                        Dim transTypeID As Integer = CInt(row("TransTypeID"))
                        Dim drCrID As Integer = CInt(row("DrCrID"))

                        If transTypeID = 27 Then
                            receipts += amount
                        ElseIf transTypeID = 29 Then
                            If drCrID = 2 Then
                                receipts += amount
                            Else
                                receipts -= amount
                            End If
                        ElseIf transTypeID = 14 OrElse transTypeID = 30 Then
                            payments += amount
                        End If
                    Next

                    Dim balance As Decimal = accountOpening + receipts - payments
                    dgvReport.Rows.Add(serialNo, accountName,
                                      accountOpening.ToString("#,##0.00"),
                                      receipts.ToString("#,##0.00"),
                                      payments.ToString("#,##0.00"),
                                      balance.ToString("#,##0.00"))
                    serialNo += 1

                    ' Update grand totals
                    grandTotalOpening += accountOpening
                    grandTotalReceipts += receipts
                    grandTotalPayments += payments
                    grandTotalBalance += balance
                Next
            End If

            ' Add totals row (unchanged)
            Dim totalsRowIndex As Integer = dgvReport.Rows.Add("", "TOTALS",
                                                        grandTotalOpening.ToString("#,##0.00"),
                                                        grandTotalReceipts.ToString("#,##0.00"),
                                                        grandTotalPayments.ToString("#,##0.00"),
                                                        grandTotalBalance.ToString("#,##0.00"))
            With dgvReport.Rows(totalsRowIndex)
                .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
                .DefaultCellStyle.BackColor = Color.LightGray
            End With

        Catch ex As Exception
            MessageBox.Show("Error processing contribution data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' Constants
    'Private Const TRUST_FUND_KEY As Integer = -1
    'Private Const THANKSGIVING_CHURCH_KEY As Integer = -2
    'Private ReadOnly TrustFundAccounts As New List(Of Integer)({84, 88, 87, 86, 85})
    'Private Const AccountToSplit As Integer = 86 ' Thanksgiving account that splits 50/50

    '' Form controls
    'Private WithEvents dgvReport As New DataGridView
    'Private OptInCheckBox As New CheckBox
    'Private StartDateDateTimePicker As New DateTimePicker
    Public Structure AccountDetails
        Public Name As String
        Public IsSubAccount As Boolean
        Public MainAccountID As Integer
    End Structure

    Private Sub ProcessContributionData(ByVal dt As DataTable)
        Dim openingBalances As Dictionary(Of Integer, Decimal) = GetOpeningBalances()
        Dim handleIndividually As Boolean = OptInCheckBox.Checked

        ' Clear and setup DataGridView
        dgvReport.Rows.Clear()
        SetupDataGridViewColumnsOLD()
        RemoveHandler dgvReport.CellClick, AddressOf DgvReport_CellClick
        AddHandler dgvReport.CellClick, AddressOf DgvReport_CellClick

        Try
            ' Group data by AccountID
            Dim accountGroups As New Dictionary(Of Integer, DataRow())
            Dim accountIDs As New List(Of Integer)

            Dim dv As New DataView(dt)
            dv.Sort = "AccountID"

            Dim i As Integer = 0
            While i < dv.Count
                Dim currentAccountID As Integer = CInt(dv(i)("AccountID"))
                accountIDs.Add(currentAccountID)

                ' Find all rows for this account
                Dim accountRows As New List(Of DataRow)
                While i < dv.Count AndAlso CInt(dv(i)("AccountID")) = currentAccountID
                    accountRows.Add(dv(i).Row)
                    i += 1
                End While

                accountGroups.Add(currentAccountID, accountRows.ToArray())
            End While

            '' Create dictionaries for quick lookup

            ' Create dictionaries for quick lookup
            Dim accountInfo As New Dictionary(Of Integer, AccountDetails)

            ' First pass: Collect account information
            For Each row As DataRow In dt.Rows
                Dim accountID As Integer = CInt(row("AccountID"))

                ' Only add account info if we haven't seen this account before
                If Not accountInfo.ContainsKey(accountID) Then
                    Dim isSubAccount As Boolean = If(IsDBNull(row("SubAccount")), False, CBool(row("SubAccount")))
                    Dim mainAccountID As Integer = If(IsDBNull(row("MainAccount")), 0, CInt(row("MainAccount")))

                    Dim accInfo As New AccountDetails
                    accInfo.Name = row("Account").ToString()
                    accInfo.IsSubAccount = isSubAccount
                    accInfo.MainAccountID = mainAccountID

                    accountInfo.Add(accountID, accInfo)
                End If
            Next

            ' Prepare for display
            Dim serialNo As Integer = 1
            Dim grandTotalOpening As Decimal = 0
            Dim grandTotalReceipts As Decimal = 0
            Dim grandTotalPayments As Decimal = 0
            Dim grandTotalBalance As Decimal = 0

            If handleIndividually Then
            
            Else
                ' 1. Process ENF Accounts first (collapsed by default)
                Dim trustFundOpening As Decimal = If(openingBalances.ContainsKey(TRUST_FUND_KEY), openingBalances(TRUST_FUND_KEY), 0)
                Dim trustFundRowIndex As Integer = dgvReport.Rows.Add(serialNo, "ENF TRUSTFUND", _
                                      trustFundOpening.ToString("#,##0.00"), _
                                      "0.00", "0.00", _
                                      trustFundOpening.ToString("#,##0.00"))

                With dgvReport.Rows(trustFundRowIndex)
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
                    .Tag = New RowTagInfo With {
                        .RowType = RowType.ENFGroup,
                        .AccountID = TRUST_FUND_KEY,
                        .IsExpanded = False,
                        .ChildAccountIDs = TrustFundAccounts.ToList()
                    }
                End With

                serialNo += 1
                grandTotalOpening += trustFundOpening
                grandTotalBalance += trustFundOpening

                ' 2. Process other accounts (excluding ENF accounts and subaccounts)
                Dim regularAccounts As New List(Of Integer)

                ' First collect all regular accounts (those that aren't TrustFund and meet regular account criteria)
                For Each accountID As Integer In accountInfo.Keys
                    Dim accountData As AccountDetails = accountInfo(accountID)

                    ' Check if this is a TrustFund account
                    Dim isTrustFund As Boolean = False
                    For Each tfID As Integer In TrustFundAccounts
                        If accountID = tfID Then
                            isTrustFund = True
                            Exit For
                        End If
                    Next

                    ' Check if it's a regular account (not TrustFund and meets regular account criteria)
                    If Not isTrustFund AndAlso (accountData.MainAccountID = 0 OrElse accountData.MainAccountID = 2) Then
                        regularAccounts.Add(accountID)
                    End If
                Next

                ' Sort the accounts by name
                regularAccounts.Sort(Function(x, y) accountInfo(x).Name.CompareTo(accountInfo(y).Name))

                For Each accountID As Integer In regularAccounts
                    Dim accountData As AccountDetails = accountInfo(accountID)

                    ' Check if this account has subaccounts (MainAccountID > 2 and IsSubAccount = true)
                    Dim hasSubAccounts As Boolean = False
                    For Each id As Integer In accountGroups.Keys
                        If accountInfo.ContainsKey(id) AndAlso
                           accountInfo(id).IsSubAccount AndAlso
                           accountInfo(id).MainAccountID > 2 AndAlso
                           accountInfo(id).MainAccountID = accountID Then
                            hasSubAccounts = True
                            Exit For
                        End If
                    Next

                    If hasSubAccounts Then
                        ' Process as main account with subaccounts
                        Dim allAccountIDs As New List(Of Integer)
                        allAccountIDs.Add(accountID)

                        ' Find all subaccounts for this main account
                        For Each id As Integer In accountGroups.Keys
                            If accountInfo.ContainsKey(id) AndAlso
                               accountInfo(id).IsSubAccount AndAlso
                               accountInfo(id).MainAccountID > 2 AndAlso
                               accountInfo(id).MainAccountID = accountID Then
                                allAccountIDs.Add(id)
                            End If
                        Next

                        Dim mainRowIndex As Integer = AddMainAccountRow(serialNo, accountID, accountData.Name, allAccountIDs, accountGroups, openingBalances)
                        serialNo += 1

                        ' Update grand totals with main account + subaccounts
                        For Each accID As Integer In allAccountIDs
                            UpdateGrandTotals(accID, accountGroups, openingBalances, grandTotalOpening, grandTotalReceipts, grandTotalPayments, grandTotalBalance)
                        Next
                    Else
                        ' Process as regular account
                        Dim rowIndex As Integer = AddRegularAccountRow(serialNo, accountID, accountData.Name, accountGroups, openingBalances)
                        serialNo += 1

                        ' Update grand totals
                        UpdateGrandTotals(accountID, accountGroups, openingBalances, grandTotalOpening, grandTotalReceipts, grandTotalPayments, grandTotalBalance)
                    End If
                Next
            End If

            ' Add totals row
            AddTotalsRow(grandTotalOpening, grandTotalReceipts, grandTotalPayments, grandTotalBalance)

        Catch ex As Exception
            MessageBox.Show("Error processing data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub UpdateGrandTotals(ByVal accountID As Integer, ByVal accountGroups As Dictionary(Of Integer, DataRow()),
                                ByVal openingBalances As Dictionary(Of Integer, Decimal),
                                ByRef grandTotalOpening As Decimal,
                                ByRef grandTotalReceipts As Decimal,
                                ByRef grandTotalPayments As Decimal,
                                ByRef grandTotalBalance As Decimal)

        If openingBalances.ContainsKey(accountID) Then
            grandTotalOpening += openingBalances(accountID)
            grandTotalBalance += openingBalances(accountID)
        End If

        If accountGroups.ContainsKey(accountID) Then
            For Each row As DataRow In accountGroups(accountID)
                Dim amount As Decimal = CDec(row("Amount"))
                Dim transTypeID As Integer = CInt(row("TransTypeID"))
                Dim drCrID As Integer = CInt(row("DrCrID"))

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

    Private Function AddMainAccountRow(ByVal serialNo As Integer, ByVal accountID As Integer, ByVal accountName As String,
                                     ByVal allAccountIDs As List(Of Integer), ByVal accountGroups As Dictionary(Of Integer, DataRow()),
                                     ByVal openingBalances As Dictionary(Of Integer, Decimal)) As Integer
        ' Calculate totals for main account + subaccounts
        Dim opening As Decimal = 0
        Dim receipts As Decimal = 0
        Dim payments As Decimal = 0

        For Each accID As Integer In allAccountIDs
            If openingBalances.ContainsKey(accID) Then opening += openingBalances(accID)

            If accountGroups.ContainsKey(accID) Then
                For Each row As DataRow In accountGroups(accID)
                    Dim amount As Decimal = CDec(row("Amount"))
                    Dim transTypeID As Integer = CInt(row("TransTypeID"))
                    Dim drCrID As Integer = CInt(row("DrCrID"))

                    If IsReceipt(transTypeID, drCrID) Then
                        receipts += amount
                    Else
                        payments += amount
                    End If
                Next
            End If
        Next


        Dim balance = opening + receipts - payments
        ' Do this during DataGridView setup (e.g., in SetupDataGridViewColumnsOLD())
        dgvReport.Columns("OpeningBalance").DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns("Receipts").DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns("Payments").DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns("Balance").DefaultCellStyle.Format = "#,##0.00"

        ' Then add raw numbers (no .ToString() formatting)
        Dim rowIndex = dgvReport.Rows.Add(serialNo, accountName, opening, receipts, payments, balance)

        With dgvReport.Rows(rowIndex)
            .Tag = New RowTagInfo With {
                .RowType = RowType.MainAccount,
                .AccountID = accountID,
                .IsExpanded = False,
                .ChildAccountIDs = allAccountIDs.Where(Function(id) id <> accountID).ToList()
            }
            .Cells(1).Style.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Underline)
            .Cells(1).Style.ForeColor = Color.Blue
        End With

        'Dim rowIndex = dgvReport.Rows.Add(serialNo, accountName, opening.ToString("#,##0.00"),
        '                                 receipts.ToString("#,##0.00"), payments.ToString("#,##0.00"),
        '                                 balance.ToString("#,##0.00"))

        'With dgvReport.Rows(rowIndex)
        '    .Tag = New RowTagInfo With {
        '        .RowType = RowType.MainAccount,
        '        .AccountID = accountID,
        '        .IsExpanded = False,
        '        .ChildAccountIDs = allAccountIDs.Where(Function(id) id <> accountID).ToList()
        '    }
        '    .Cells(1).Style.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Underline)
        '    .Cells(1).Style.ForeColor = Color.Blue
        'End With

        Return rowIndex
    End Function

    Private Function AddRegularAccountRow(ByVal serialNo As Integer, ByVal accountID As Integer, ByVal accountName As String,
                                        ByVal accountGroups As Dictionary(Of Integer, DataRow()),
                                        ByVal openingBalances As Dictionary(Of Integer, Decimal)) As Integer
        Dim opening = If(openingBalances.ContainsKey(accountID), openingBalances(accountID), 0)
        Dim receipts As Decimal = 0
        Dim payments As Decimal = 0

        If accountGroups.ContainsKey(accountID) Then
            For Each row As DataRow In accountGroups(accountID)
                Dim amount = CDec(row("Amount"))
                Dim transTypeID = CInt(row("TransTypeID"))
                Dim drCrID = CInt(row("DrCrID"))

                If IsReceipt(transTypeID, drCrID) Then
                    receipts += amount
                Else
                    payments += amount
                End If
            Next
        End If

        Dim balance = opening + receipts - payments
        ' Run this during DataGridView setup (e.g., in `SetupDataGridViewColumnsOLD()`)
        dgvReport.Columns("Opening").DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns("Receipts").DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns("Payments").DefaultCellStyle.Format = "#,##0.00"
        dgvReport.Columns("Balance").DefaultCellStyle.Format = "#,##0.00"

        ' Now add raw numbers (no .ToString() formatting)
        Dim rowIndex = dgvReport.Rows.Add(serialNo, accountName, opening, receipts, payments, balance)

        With dgvReport.Rows(rowIndex)
            .Tag = New RowTagInfo With {
                .RowType = RowType.Regular,
                .AccountID = accountID
            }
        End With

        Return rowIndex
    End Function

    Private Sub AddTotalsRow(ByVal opening As Decimal, ByVal receipts As Decimal, ByVal payments As Decimal, ByVal balance As Decimal)
        Dim rowIndex = dgvReport.Rows.Add("", "TOTALS", opening.ToString("#,##0.00"),
                                         receipts.ToString("#,##0.00"), payments.ToString("#,##0.00"),
                                         balance.ToString("#,##0.00"))

        With dgvReport.Rows(rowIndex)
            .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With
    End Sub

    Private Function IsReceipt(ByVal transTypeID As Integer, ByVal drCrID As Integer) As Boolean
        Return transTypeID = 27 OrElse (transTypeID = 29 AndAlso drCrID = 2)
    End Function

    Private Sub SetupDataGridViewColumnsOLD()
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

    Private Sub DgvReport_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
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
            ' Add individual ENF accounts
            For Each accountID As Integer In tagInfo.ChildAccountIDs
                Dim accountName As String = GetAccountName(accountID)
                Dim opening As Decimal = GetOpeningBalance(accountID)
                Dim receipts As Decimal = GetReceiptsTotal(accountID)
                Dim payments As Decimal = GetPaymentsTotal(accountID)
                Dim balance As Decimal = opening + receipts - payments

                ' Insert the row at the correct position
                dgvReport.Rows.Insert(nextRowIndex, "", "    " & accountName,
                                      opening.ToString("#,##0.00"),
                                      receipts.ToString("#,##0.00"),
                                      payments.ToString("#,##0.00"),
                                      balance.ToString("#,##0.00"))

                ' Set properties on the newly inserted row
                With dgvReport.Rows(nextRowIndex)
                    .Tag = New RowTagInfo With {
                        .RowType = RowType.ENFAccount,
                        .AccountID = accountID,
                        .ParentRowIndex = dgvReport.Rows.IndexOf(clickedRow)
                    }
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                    .DefaultCellStyle.ForeColor = Color.DarkGreen
                End With

                ' Move to the next insertion row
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
            clickedRow.Cells(1).Style.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Underline)
            tagInfo.IsExpanded = False
        Else
            ' Expand - add child rows
            Dim nextRowIndex = dgvReport.Rows.IndexOf(clickedRow) + 1

            ' Add subaccounts
            For Each accountID As Integer In tagInfo.ChildAccountIDs
                Dim accountName As String = GetAccountName(accountID)
                Dim opening As Decimal = GetOpeningBalance(accountID)
                Dim receipts As Decimal = GetReceiptsTotal(accountID)
                Dim payments As Decimal = GetPaymentsTotal(accountID)
                Dim balance As Decimal = opening + receipts - payments

                ' Insert the row at the desired position (Insert returns no value)
                dgvReport.Rows.Insert(nextRowIndex, "", "    " & accountName,
                                      opening.ToString("#,##0.00"),
                                      receipts.ToString("#,##0.00"),
                                      payments.ToString("#,##0.00"),
                                      balance.ToString("#,##0.00"))

                ' Access the inserted row and style it
                With dgvReport.Rows(nextRowIndex)
                    .Tag = New RowTagInfo With {
                        .RowType = RowType.SubAccount,
                        .AccountID = accountID,
                        .ParentRowIndex = dgvReport.Rows.IndexOf(clickedRow)
                    }
                    .DefaultCellStyle.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Italic)
                    .DefaultCellStyle.ForeColor = Color.DarkBlue
                End With

                nextRowIndex += 1
            Next


            clickedRow.Cells(1).Style.Font = New System.Drawing.Font(dgvReport.Font, FontStyle.Underline Or FontStyle.Italic)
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

    ' Helper methods to get data (implement based on your data access)
    Private Function GetAccountName(ByVal accountID As Integer) As String
        ' Implement database lookup for account name
        Return "Account " & accountID
    End Function

    Private Function GetOpeningBalance(ByVal accountID As Integer) As Decimal
        ' Implement database lookup for opening balance
        Return 0
    End Function

    Private Function GetReceiptsTotal(ByVal accountID As Integer) As Decimal
        ' Implement database lookup or calculation for receipts
        Return 0
    End Function

    Private Function GetPaymentsTotal(ByVal accountID As Integer) As Decimal
        ' Implement database lookup or calculation for payments
        Return 0
    End Function


    ' Row type enumeration
    Private Enum RowType
        Regular
        MainAccount
        SubAccount
        ENFGroup
        ENFAccount
    End Enum

    ' Enhanced Tag class
    Private Class RowTagInfo
        Public Property RowType As RowType
        Public Property AccountID As Integer
        Public Property IsExpanded As Boolean
        Public Property ChildAccountIDs As List(Of Integer)
        Public Property ParentRowIndex As Integer = -1
    End Class
#End Region

#Region "Opening Balances"

    Private Function GetOpeningBalancesORIGI() As Dictionary(Of Integer, Decimal)



        Dim balances As New Dictionary(Of Integer, Decimal)

        If Me.ShowOBCheckBox.Checked = False Then

            Return balances

            Exit Function

        End If
        Dim connectionString As String = GetConString()

        ' Check if OptInCheckBox is checked - if so, we'll handle accounts individually
        Dim handleIndividually As Boolean = OptInCheckBox.Checked

        Try
            ' Determine if we're looking at January 1st, 2025
            Dim isJan1_2025 As Boolean = (StartDateDateTimePicker.Value.Date = New DateTime(2025, 1, 1))

            ' Build the query based on the date condition
            Dim query As String
            If isJan1_2025 Then
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE (Dated = @StartDate AND TransTypeID = 16 And AccountID NOT IN (2, 89)) OR Dated < @StartDate"
            Else
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE AccountID NOT IN (2, 89) And Dated < @StartDate"

                '        query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                '"FROM ActivityContributionsQ " & _
                '"WHERE AccountID = 87 And Dated < @StartDate"

            End If

            ' Initialize all trust fund accounts to 0 first if we're doing grouping
            If Not handleIndividually Then
                Dim trustFundAccounts() As Integer = New Integer() {84, 88, 87, 86, 85}
                For i As Integer = 0 To trustFundAccounts.Length - 1
                    balances(trustFundAccounts(i)) = 0
                Next
            End If

            Using conn As New OleDbConnection(connectionString)
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", StartDateDateTimePicker.Value.Date)

                    conn.Open()
                    Dim reader As OleDbDataReader = cmd.ExecuteReader()

                    ' Initialize special keys if we're doing grouping
                    If Not handleIndividually Then
                        balances(TRUST_FUND_KEY) = 0
                        balances(THANKSGIVING_CHURCH_KEY) = 0
                    End If

                    While reader.Read()
                        Try
                            Dim accountID As Integer = CInt(reader("AccountID"))
                            Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim drCrID As Integer = If(IsDBNull(reader("DrCrID")), 0, CInt(reader("DrCrID")))

                            ' Calculate the adjusted amount based on transaction type
                            Dim adjustedAmount As Decimal = 0
                            Select Case transTypeID
                                Case 16, 27
                                    If transTypeID = 16 Then
                                        If drCrID = 1 Then
                                            adjustedAmount = -amount
                                        Else
                                            adjustedAmount = amount
                                        End If
                                    Else
                                        adjustedAmount = amount
                                    End If
                                Case 14, 30
                                    adjustedAmount = -amount
                                Case 29
                                    If drCrID = 2 Then
                                        adjustedAmount = amount
                                    ElseIf drCrID = 1 Then
                                        adjustedAmount = -amount
                                    End If
                            End Select

                            ' Store individual account balances
                            If balances.ContainsKey(accountID) Then
                                balances(accountID) += adjustedAmount
                            Else
                                balances(accountID) = adjustedAmount
                            End If
                        Catch ex As Exception
                            ' Log individual record processing errors but continue
                            Debug.WriteLine("Error processing record: " & ex.Message)
                        End Try
                    End While

                    ' Calculate the special balances if we're doing grouping
                    If Not handleIndividually Then
                        Try
                            ' Trust Fund = 84 + 88 + 87 + (half of 86)
                            Dim trustFundValue As Decimal = 0
                            If balances.ContainsKey(84) Then trustFundValue += balances(84)
                            If balances.ContainsKey(88) Then trustFundValue += balances(88)
                            If balances.ContainsKey(87) Then trustFundValue += balances(87)
                            If balances.ContainsKey(86) Then trustFundValue += (balances(86) / 2)
                            balances(TRUST_FUND_KEY) = trustFundValue

                            ' Thanksgiving = half of 86
                            If balances.ContainsKey(86) Then
                                balances(THANKSGIVING_CHURCH_KEY) = balances(86) / 2
                            Else
                                balances(THANKSGIVING_CHURCH_KEY) = 0
                            End If
                        Catch ex As Exception
                            Debug.WriteLine("Error calculating special balances: " & ex.Message)
                            ' Ensure we have default values if calculation fails
                            balances(TRUST_FUND_KEY) = 0
                            balances(THANKSGIVING_CHURCH_KEY) = 0
                        End Try
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading opening balances: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Return empty dictionary on critical error
            Return New Dictionary(Of Integer, Decimal)
        End Try

        Return balances
    End Function


    Private Function GetOpeningBalances() As Dictionary(Of Integer, Decimal)



        Dim balances As New Dictionary(Of Integer, Decimal)

        If Me.ShowOBCheckBox.Checked = False Then

            Return balances

            Exit Function

        End If
        Dim connectionString As String = GetConString()

        ' Check if OptInCheckBox is checked - if so, we'll handle accounts individually
        Dim handleIndividually As Boolean = OptInCheckBox.Checked

        Try
            ' Determine if we're looking at January 1st, 2025
            Dim isJan1_2025 As Boolean = (StartDateDateTimePicker.Value.Date = New DateTime(2025, 1, 1))

            ' Build the query based on the date condition
            Dim query As String
            If isJan1_2025 Then
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE (Dated = @StartDate AND TransTypeID = 16 And AccountID NOT IN (2, 89)) OR Dated < @StartDate"
            Else
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE AccountID NOT IN (2, 89) And Dated < @StartDate"

                '        query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                '"FROM ActivityContributionsQ " & _
                '"WHERE AccountID = 87 And Dated < @StartDate"

            End If

            ' Initialize all trust fund accounts to 0 first if we're doing grouping
            If Not handleIndividually Then
                Dim trustFundAccounts() As Integer = New Integer() {84, 88, 87, 86, 85}
                For i As Integer = 0 To trustFundAccounts.Length - 1
                    balances(trustFundAccounts(i)) = 0
                Next
            End If

            Using conn As New OleDbConnection(connectionString)
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", StartDateDateTimePicker.Value.Date)

                    conn.Open()
                    Dim reader As OleDbDataReader = cmd.ExecuteReader()

                    ' Initialize special keys if we're doing grouping
                    If Not handleIndividually Then
                        balances(TRUST_FUND_KEY) = 0
                        balances(THANKSGIVING_CHURCH_KEY) = 0
                    End If

                    While reader.Read()
                        Try
                            Dim accountID As Integer = CInt(reader("AccountID"))
                            ' accountID = 122

                            Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim drCrID As Integer = If(IsDBNull(reader("DrCrID")), 0, CInt(reader("DrCrID")))

                            ' Calculate the adjusted amount based on transaction type
                            Dim adjustedAmount As Decimal = 0
                            Select Case transTypeID
                                Case 16, 27
                                    If transTypeID = 16 Then
                                        If drCrID = 1 Then
                                            adjustedAmount = -amount
                                        Else
                                            adjustedAmount = amount
                                        End If
                                    Else
                                        adjustedAmount = amount
                                    End If
                                Case 14, 30
                                    adjustedAmount = -amount
                                Case 29
                                    If drCrID = 2 Then
                                        adjustedAmount = amount
                                    ElseIf drCrID = 1 Then
                                        adjustedAmount = -amount
                                    End If
                            End Select

                            ' Store individual account balances
                            If balances.ContainsKey(accountID) Then
                                balances(accountID) += adjustedAmount
                            Else
                                balances(accountID) = adjustedAmount
                            End If
                        Catch ex As Exception
                            ' Log individual record processing errors but continue
                            Debug.WriteLine("Error processing record: " & ex.Message)
                        End Try
                    End While

                    ' Calculate the special balances if we're doing grouping
                    If Not handleIndividually Then
                        Try
                            ' Trust Fund = 84 + 88 + 85+ 87 + (half of 86)
                            Dim trustFundValue As Decimal = 0
                            If balances.ContainsKey(84) Then trustFundValue += balances(84)
                            If balances.ContainsKey(88) Then trustFundValue += balances(88)
                            If balances.ContainsKey(87) Then trustFundValue += balances(87)
                            If balances.ContainsKey(86) Then trustFundValue += balances(86)
                            If balances.ContainsKey(86) Then trustFundValue += balances(85)

                            balances(TRUST_FUND_KEY) = trustFundValue

                            ' Thanksgiving = half of 86
                            If balances.ContainsKey(86) Then
                                balances(THANKSGIVING_CHURCH_KEY) = balances(86)
                            Else
                                balances(THANKSGIVING_CHURCH_KEY) = 0
                            End If
                        Catch ex As Exception
                            Debug.WriteLine("Error calculating special balances: " & ex.Message)
                            ' Ensure we have default values if calculation fails
                            balances(TRUST_FUND_KEY) = 0
                            balances(THANKSGIVING_CHURCH_KEY) = 0
                        End Try
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading opening balances: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Return empty dictionary on critical error
            Return New Dictionary(Of Integer, Decimal)
        End Try

        Return balances
    End Function

    Private Function GetOpeningBalancesNOT() As Dictionary(Of Integer, Decimal)
        Dim balances As New Dictionary(Of Integer, Decimal)

        If Me.ShowOBCheckBox.Checked = False Then
            Return balances
            Exit Function
        End If

        Dim connectionString As String = GetConString()
        Dim handleIndividually As Boolean = OptInCheckBox.Checked

        ' Define separate keys for ENF and LOCAL versions of Account 86
        Const ACCOUNT_86_ENF As Integer = 86
        Const ACCOUNT_86_LOCAL As Integer = 186 ' Use a different key for LOCAL

        Try
            ' Determine if we're looking at January 1st, 2025
            Dim isJan1_2025 As Boolean = (StartDateDateTimePicker.Value.Date = New DateTime(2025, 1, 1))

            ' Build the query based on the date condition
            Dim query As String
            If isJan1_2025 Then
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE (Dated = @StartDate AND TransTypeID = 16 And AccountID NOT IN (2, 89)) OR Dated < @StartDate"
            Else
                query = "SELECT AccountID, TransTypeID, DrCrID, Amount " & _
                        "FROM ActivityContributionsQ " & _
                        "WHERE AccountID NOT IN (2, 89) And Dated < @StartDate"
            End If

            ' Initialize all trust fund accounts to 0 first if we're doing grouping
            If Not handleIndividually Then
                Dim trustFundAccounts() As Integer = New Integer() {84, 88, 87, ACCOUNT_86_ENF, ACCOUNT_86_LOCAL, 85}
                For i As Integer = 0 To trustFundAccounts.Length - 1
                    balances(trustFundAccounts(i)) = 0
                Next
            End If

            Using conn As New OleDbConnection(connectionString)
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", StartDateDateTimePicker.Value.Date)

                    conn.Open()
                    Dim reader As OleDbDataReader = cmd.ExecuteReader()

                    ' Initialize special keys if we're doing grouping
                    If Not handleIndividually Then
                        balances(TRUST_FUND_KEY) = 0
                        balances(THANKSGIVING_CHURCH_KEY) = 0
                    End If

                    While reader.Read()
                        Try
                            Dim accountID As Integer = CInt(reader("AccountID"))
                            Dim transTypeID As Integer = CInt(reader("TransTypeID"))
                            Dim amount As Decimal = CDec(reader("Amount"))
                            Dim drCrID As Integer = If(IsDBNull(reader("DrCrID")), 0, CInt(reader("DrCrID")))

                            ' Calculate the adjusted amount based on transaction type
                            ' SPECIAL HANDLING FOR ACCOUNT 86 (TrustFund)
                            If accountID = 86 Then
                                ' Process for both ENF and LOCAL separately
                                Dim adjustedAmountENF As Decimal = 0
                                Dim adjustedAmountLOCAL As Decimal = 0

                                If transTypeID = 14 Or transTypeID = 30 Then
                                    amount = CDec(reader("Amount"))
                                Else
                                    amount = CDec(reader("Amount")) * 0.5D
                                End If

                                Select Case transTypeID
                                    Case 16, 27 ' Receipts - both ENF and LOCAL get full amount
                                        If transTypeID = 16 Then
                                            If drCrID = 1 Then
                                                adjustedAmountENF = -amount
                                                adjustedAmountLOCAL = -amount
                                            Else
                                                adjustedAmountENF = amount
                                                adjustedAmountLOCAL = amount
                                            End If
                                        Else
                                            adjustedAmountENF = amount
                                            adjustedAmountLOCAL = amount
                                        End If

                                    Case 14, 30 ' Payments - only ENF pays, LOCAL unaffected
                                        adjustedAmountENF = -amount ' ENF pays full amount
                                        adjustedAmountLOCAL = -0     ' LOCAL pays nothing

                                    Case 29 ' Adjustments - handle normally for both
                                        If drCrID = 2 Then
                                            adjustedAmountENF = amount
                                            adjustedAmountLOCAL = amount
                                        ElseIf drCrID = 1 Then
                                            adjustedAmountENF = -amount
                                            adjustedAmountLOCAL = -amount
                                        End If
                                End Select

                                ' Store both ENF and LOCAL balances
                                balances(ACCOUNT_86_ENF) += adjustedAmountENF
                                balances(ACCOUNT_86_LOCAL) += adjustedAmountLOCAL

                            Else
                                ' Normal handling for other accounts
                                Dim adjustedAmount As Decimal = 0
                                Select Case transTypeID
                                    Case 16, 27
                                        If transTypeID = 16 Then
                                            If drCrID = 1 Then
                                                adjustedAmount = -amount
                                            Else
                                                adjustedAmount = amount
                                            End If
                                        Else
                                            adjustedAmount = amount
                                        End If
                                    Case 14, 30
                                        adjustedAmount = -amount
                                    Case 29
                                        If drCrID = 2 Then
                                            adjustedAmount = amount
                                        ElseIf drCrID = 1 Then
                                            adjustedAmount = -amount
                                        End If
                                End Select

                                ' Store individual account balances
                                If balances.ContainsKey(accountID) Then
                                    balances(accountID) += adjustedAmount
                                Else
                                    balances(accountID) = adjustedAmount
                                End If
                            End If
                        Catch ex As Exception
                            ' Log individual record processing errors but continue
                            Debug.WriteLine("Error processing record: " & ex.Message)
                        End Try
                    End While

                    ' Calculate the special balances if we're doing grouping
                    If Not handleIndividually Then
                        Try
                            ' Trust Fund = 84 + 88 + 87 + ENF portion of 86
                            Dim trustFundValue As Decimal = 0
                            If balances.ContainsKey(84) Then trustFundValue += balances(84)
                            If balances.ContainsKey(88) Then trustFundValue += balances(88)
                            If balances.ContainsKey(87) Then trustFundValue += balances(87)
                            If balances.ContainsKey(ACCOUNT_86_ENF) Then trustFundValue += balances(ACCOUNT_86_ENF)
                            balances(TRUST_FUND_KEY) = trustFundValue

                            ' Thanksgiving = LOCAL portion of 86
                            If balances.ContainsKey(ACCOUNT_86_LOCAL) Then
                                balances(THANKSGIVING_CHURCH_KEY) = balances(ACCOUNT_86_LOCAL)
                            Else
                                balances(THANKSGIVING_CHURCH_KEY) = 0
                            End If
                        Catch ex As Exception
                            Debug.WriteLine("Error calculating special balances: " & ex.Message)
                            balances(TRUST_FUND_KEY) = 0
                            balances(THANKSGIVING_CHURCH_KEY) = 0
                        End Try
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading opening balances: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return New Dictionary(Of Integer, Decimal)
        End Try

        Return balances
    End Function
#End Region

#Region "NewWave"
    ' Call this from Form_Load or wherever appropriate
    Private Sub btnPrint_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Ask user if they want expanded or collapsed view
        Dim result As DialogResult = MessageBox.Show("Generate PDF in EXPANDED view?" & vbCrLf & vbCrLf &
                                                  "Click Yes for Expanded, No for Collapsed",
                                                  "PDF Options",
                                                  MessageBoxButtons.YesNoCancel,
                                           MessageBoxIcon.Question)

        If result = DialogResult.Cancel Then
            Return
        End If

        ' Generate PDF with selected view
        Dim printExpanded As Boolean = (result = DialogResult.Yes)

        ' Temporarily expand/collapse rows for PDF generation
        Dim originalStates As New Dictionary(Of Integer, Boolean)
        For Each row As DataGridViewRow In dgvReport.Rows
            If Not row.IsNewRow Then
                originalStates.Add(row.Index, row.Visible)

                ' For child rows (indented), set visibility based on user choice
                If row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                    row.Visible = printExpanded
                End If
            End If
        Next

        ' Generate the PDF
        If Me.OptInCheckBox.Checked Then
            AutoGeneratePDF(dgvReport)
        Else
            AutoGeneratePDF222(dgvReport, printExpanded)
        End If

        ' Restore original visibility states
        For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
            dgvReport.Rows(kvp.Key).Visible = kvp.Value
        Next

    End Sub
    Private Sub AddPrintButton()
        Dim btnPrint As New Button With {
            .Text = "Generate PDF Report",
            .Width = 120,
            .Height = 40,
            .Top = 10,
            .Left = Me.Width - 150,
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        }

        ' Attach the event handler
        AddHandler btnPrint.Click, AddressOf btnPrint_Click

        ' Add to form controls
        Me.Controls.Add(btnPrint)
        btnPrint.BringToFront()
    End Sub



    ' Kenyan culture for proper number formatting
    Private kenyanCulture As New System.Globalization.CultureInfo("en-KE")


    Private Sub AutoGeneratePDF222OLD3(ByVal grid As DataGridView)
        Dim result As DialogResult = MessageBox.Show("Generate PDF in EXPANDED view?" & vbCrLf & vbCrLf &
                                                      "Click Yes for Expanded, No for Collapsed",
                                                      "PDF Options",
                                                      MessageBoxButtons.YesNoCancel,
                                                      MessageBoxIcon.Question)

        If result = DialogResult.Cancel Then Return

        Dim originalStates As New Dictionary(Of Integer, Boolean)
        For Each row As DataGridViewRow In grid.Rows
            If Not row.IsNewRow Then
                originalStates.Add(row.Index, row.Visible)
            End If
        Next

        Dim printExpanded As Boolean = (result = DialogResult.Yes)
        For Each row As DataGridViewRow In grid.Rows
            If Not row.IsNewRow Then
                If row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                    row.Visible = printExpanded
                End If
            End If
        Next

        Dim defaultFileName As String = "Local Church Financial Report (Consolidated)_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf"
        saveFileDialog.FileName = defaultFileName
        saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                grid.Rows(kvp.Key).Visible = kvp.Value
            Next
            Return
        End If

        Dim savePath As String = saveFileDialog.FileName
        Dim document As New Document(PageSize.A4, 20, 20, 70, 40)

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(savePath, FileMode.Create))
            writer.PageEvent = New PdfPageEvents() With {
                .ReportTitle = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL",
                .ReportPeriod = "FINANCIAL REPORT FOR " & StartDateDateTimePicker.Value.ToString("dd/MM/yyyy") & " TO " &
                                EndDateDateTimePicker.Value.ToString("dd/MM/yyyy")
            }

            document.Open()

            Dim columnsToInclude As New List(Of DataGridViewColumn)
            For Each col As DataGridViewColumn In grid.Columns
                If col.Name <> "colExpand" Then
                    columnsToInclude.Add(col)
                End If
            Next

            If columnsToInclude.Count = 0 Then
                MessageBox.Show("No columns available for PDF export")
                For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                    grid.Rows(kvp.Key).Visible = kvp.Value
                Next
                Return
            End If

            Dim pdfTable As New PdfPTable(columnsToInclude.Count)
            pdfTable.WidthPercentage = 95

            Dim columnWidths(columnsToInclude.Count - 1) As Single
            For i As Integer = 0 To columnsToInclude.Count - 1
                Select Case columnsToInclude(i).Name
                    Case "colNo"
                        columnWidths(i) = 0.4F
                    Case "colAccount"
                        columnWidths(i) = 5.0F
                    Case Else
                        columnWidths(i) = 1.5F
                End Select
            Next
            pdfTable.SetWidths(columnWidths)

            For Each col As DataGridViewColumn In columnsToInclude
                Dim headerFont As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9)
                Dim cell As New PdfPCell(New Phrase(col.HeaderText, headerFont))
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                cell.BorderWidth = 0.5F
                pdfTable.AddCell(cell)
            Next

            For Each row As DataGridViewRow In grid.Rows
                If Not row.IsNewRow AndAlso row.Visible Then
                    For Each col As DataGridViewColumn In columnsToInclude
                        Dim cell As DataGridViewCell = row.Cells(col.Name)
                        Dim cellValue As String = ""
                        Dim isChildRow As Boolean = False
                        Dim fontStyle As Integer = iTextSharp.text.Font.NORMAL
                        Dim textColor As BaseColor = BaseColor.BLACK

                        If col.Name = "colAccount" AndAlso cell.Value IsNot Nothing AndAlso
                           cell.Value.ToString().StartsWith("    ") Then
                            isChildRow = True
                        End If

                        If cell.Value IsNot Nothing Then
                            If col.Name = "OpeningBalance" OrElse col.Name = "Receipts" OrElse
                               col.Name = "Payments" OrElse col.Name = "Balance" Then
                                Dim numericValue As Decimal
                                If Decimal.TryParse(cell.Value.ToString(), numericValue) Then
                                    cellValue = numericValue.ToString("N2", kenyanCulture)
                                Else
                                    cellValue = "0.00"
                                End If
                            Else
                                cellValue = cell.Value.ToString()
                            End If
                        End If

                        If col.Name = "colAccount" Then
                            If cellValue.StartsWith("ENF TRUSTFUND") OrElse
                               cellValue.StartsWith("TOTALS") Then
                                fontStyle = iTextSharp.text.Font.BOLD
                            ElseIf isChildRow Then
                                fontStyle = iTextSharp.text.Font.ITALIC
                                textColor = New BaseColor(128, 0, 128)
                            End If
                        End If

                        ' Create the correct styled font
                        Dim styledFont As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, 8, fontStyle, textColor)
                        Dim pdfCell As New PdfPCell(New Phrase(cellValue, styledFont))

                        pdfCell.HorizontalAlignment = If(col.Name = "colNo", Element.ALIGN_CENTER,
                                                         If(col.Name = "colAccount", Element.ALIGN_LEFT,
                                                         Element.ALIGN_RIGHT))

                        If row.Cells("colAccount").Value IsNot Nothing AndAlso
                           row.Cells("colAccount").Value.ToString() = "TOTALS" Then
                            pdfCell.BackgroundColor = New BaseColor(Color.LightGray)
                        End If

                        pdfTable.AddCell(pdfCell)
                    Next
                End If
            Next

            document.Add(pdfTable)
            MessageBox.Show("PDF saved successfully: " & savePath)

        Catch ex As Exception
            MessageBox.Show("Error generating PDF: " & ex.Message)
        Finally
            For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                grid.Rows(kvp.Key).Visible = kvp.Value
            Next
            If document.IsOpen Then document.Close()
        End Try
    End Sub

    Private Sub AutoGeneratePDF222OLD4(ByVal grid As DataGridView)
        Dim result As DialogResult = MessageBox.Show("Generate PDF in EXPANDED view?" & vbCrLf & vbCrLf &
                                                      "Click Yes for Expanded, No for Collapsed",
                                                      "PDF Options",
                                                      MessageBoxButtons.YesNoCancel,
                                                      MessageBoxIcon.Question)

        If result = DialogResult.Cancel Then Return

        Dim originalStates As New Dictionary(Of Integer, Boolean)
        For Each row As DataGridViewRow In grid.Rows
            If Not row.IsNewRow Then
                originalStates.Add(row.Index, row.Visible)
            End If
        Next

        Dim printExpanded As Boolean = (result = DialogResult.Yes)
        For Each row As DataGridViewRow In grid.Rows
            If Not row.IsNewRow Then
                If row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                    row.Visible = printExpanded
                End If
            End If
        Next

        Dim defaultFileName As String = "Local Church Financial Report (Consolidated)_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf"
        saveFileDialog.FileName = defaultFileName
        saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                grid.Rows(kvp.Key).Visible = kvp.Value
            Next
            Return
        End If

        Dim savePath As String = saveFileDialog.FileName
        Dim document As New Document(PageSize.A4, 20, 20, 70, 40)

        ' Ensure culture has thousands separator
        Dim kenyanCulture As New Globalization.CultureInfo("en-KE")
        kenyanCulture.NumberFormat.NumberGroupSeparator = ","
        kenyanCulture.NumberFormat.NumberDecimalSeparator = "."

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(savePath, FileMode.Create))
            writer.PageEvent = New PdfPageEvents() With {
                .ReportTitle = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL",
                .ReportPeriod = "FINANCIAL REPORT FOR " & StartDateDateTimePicker.Value.ToString("dd/MM/yyyy") & " TO " &
                                EndDateDateTimePicker.Value.ToString("dd/MM/yyyy")
            }

            document.Open()

            Dim columnsToInclude As New List(Of DataGridViewColumn)
            For Each col As DataGridViewColumn In grid.Columns
                If col.Name <> "colExpand" Then
                    columnsToInclude.Add(col)
                End If
            Next

            If columnsToInclude.Count = 0 Then
                MessageBox.Show("No columns available for PDF export")
                For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                    grid.Rows(kvp.Key).Visible = kvp.Value
                Next
                Return
            End If

            Dim pdfTable As New PdfPTable(columnsToInclude.Count)
            pdfTable.WidthPercentage = 95

            Dim columnWidths(columnsToInclude.Count - 1) As Single
            For i As Integer = 0 To columnsToInclude.Count - 1
                Select Case columnsToInclude(i).Name
                    Case "colNo"
                        columnWidths(i) = 0.4F
                    Case "colAccount"
                        columnWidths(i) = 5.0F
                    Case Else
                        columnWidths(i) = 1.5F
                End Select
            Next
            pdfTable.SetWidths(columnWidths)

            For Each col As DataGridViewColumn In columnsToInclude
                Dim headerFont As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9)
                Dim cell As New PdfPCell(New Phrase(col.HeaderText, headerFont))
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                cell.BorderWidth = 0.5F
                pdfTable.AddCell(cell)
            Next

            For Each row As DataGridViewRow In grid.Rows
                If Not row.IsNewRow AndAlso row.Visible Then
                    Dim isChildRow As Boolean = False

                    ' Determine once if it's a child row
                    If row.Cells("colAccount").Value IsNot Nothing AndAlso row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                        isChildRow = True
                    End If

                    For Each col As DataGridViewColumn In columnsToInclude
                        Dim cell As DataGridViewCell = row.Cells(col.Name)
                        Dim cellValue As String = ""
                        Dim fontStyle As Integer = iTextSharp.text.Font.NORMAL
                        Dim textColor As BaseColor = BaseColor.BLACK

                        ' Apply row-wide style for child rows
                        If isChildRow Then
                            fontStyle = iTextSharp.text.Font.ITALIC
                            textColor = New BaseColor(128, 0, 128) ' purple
                        End If

                        If cell.Value IsNot Nothing Then
                            If col.Name = "OpeningBalance" OrElse col.Name = "Receipts" OrElse
                               col.Name = "Payments" OrElse col.Name = "Balance" Then
                                Dim numericValue As Decimal
                                If Decimal.TryParse(cell.Value.ToString(), numericValue) Then
                                    cellValue = numericValue.ToString("#,##0.00", kenyanCulture)
                                Else
                                    cellValue = "0.00"
                                End If
                            Else
                                cellValue = cell.Value.ToString()
                            End If
                        End If

                        ' Override font for special accounts
                        If col.Name = "colAccount" Then
                            If cellValue.StartsWith("ENF TRUSTFUND") OrElse cellValue.StartsWith("TOTALS") Then
                                fontStyle = iTextSharp.text.Font.BOLD
                                textColor = BaseColor.BLACK
                            End If
                        End If

                        ' Create final font with style + color
                        Dim styledFont As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, 8, fontStyle, textColor)
                        Dim pdfCell As New PdfPCell(New Phrase(cellValue, styledFont))

                        pdfCell.HorizontalAlignment = If(col.Name = "colNo", Element.ALIGN_CENTER,
                                                         If(col.Name = "colAccount", Element.ALIGN_LEFT,
                                                         Element.ALIGN_RIGHT))

                        ' Highlight TOTALS row
                        If row.Cells("colAccount").Value IsNot Nothing AndAlso
                           row.Cells("colAccount").Value.ToString() = "TOTALS" Then
                            pdfCell.BackgroundColor = New BaseColor(Color.LightGray)
                        End If

                        pdfTable.AddCell(pdfCell)
                    Next
                End If
            Next

            document.Add(pdfTable)
            MessageBox.Show("PDF saved successfully: " & savePath)

        Catch ex As Exception
            MessageBox.Show("Error generating PDF: " & ex.Message)
        Finally
            For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                grid.Rows(kvp.Key).Visible = kvp.Value
            Next
            If document.IsOpen Then document.Close()
        End Try
    End Sub


    Private Function CreateWhiteBackgroundSignatureFromBytes(ByVal imageBytes As Byte()) As System.Drawing.Image
        Try
            Using ms As New MemoryStream(imageBytes)
                Dim originalImage As System.Drawing.Image = System.Drawing.Image.FromStream(ms)

                ' Create white background image
                Dim whiteBackgroundImage As New Bitmap(originalImage.Width, originalImage.Height)

                Using g As System.Drawing.Graphics = System.Drawing.Graphics.FromImage(whiteBackgroundImage)
                    ' Set high quality rendering
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality
                    g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic

                    ' Fill with pure white background
                    g.Clear(System.Drawing.Color.White)

                    ' Draw the original signature
                    g.DrawImage(originalImage, 0, 0, originalImage.Width, originalImage.Height)
                End Using

                originalImage.Dispose()
                Return whiteBackgroundImage

            End Using

        Catch ex As Exception
            ' If error occurs, try to return the original image
            Try
                Using ms As New MemoryStream(imageBytes)
                    Return System.Drawing.Image.FromStream(ms)
                End Using
            Catch
                Return Nothing
            End Try
        End Try
    End Function
    Private Function GetSignatures(ByVal isWHo As Integer) As iTextSharp.text.Image
        Dim query As String = "SELECT CompanyLogo FROM CompanyInfoSign WHERE ID = " & isWHo
        Dim logo As iTextSharp.text.Image = Nothing

        Try
            Using conn As New OleDbConnection(connectionString),
                  cmd As New OleDbCommand(query, conn)

                conn.Open()
                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Dim bytes As Byte() = DirectCast(result, Byte())

                    ' First create a white background version
                    Dim whiteBackgroundImage As System.Drawing.Image = CreateWhiteBackgroundSignatureFromBytes(bytes)

                    ' Convert to bytes for iTextSharp
                    Using ms As New MemoryStream()
                        whiteBackgroundImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                        ms.Position = 0

                        logo = iTextSharp.text.Image.GetInstance(ms.ToArray())
                        logo.ScaleToFit(100, 100) ' Adjust size as needed

                        ' Clean up
                        whiteBackgroundImage.Dispose()
                    End Using
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading signature for PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return logo
    End Function
    Private Function GetChurchLogo() As Image
        Dim query As String = "SELECT CompanyLogo FROM CompanyInfo WHERE CompanyID = 1"
        Dim logo As Image = Nothing

        Using conn As New OleDbConnection(connectionString),
              cmd As New OleDbCommand(query, conn)

            conn.Open()
            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                Dim bytes As Byte() = DirectCast(result, Byte())
                Using ms As New MemoryStream(bytes)
                    logo = Image.GetInstance(ms)
                    logo.ScaleToFit(100, 100) ' Adjust size as needed
                End Using
            End If
        End Using

        Return logo
    End Function

    Private Sub AutoGeneratePDF222(ByVal grid As DataGridView, ByVal isExpanded As Boolean)
        ' Ask user if they want expanded or collapsed view
        Dim result As DialogResult = MessageBox.Show("Generate PDF in EXPANDED view?" & vbCrLf & vbCrLf &
                                                  "Click Yes for Expanded, No for Collapsed",
                                                  "PDF Options",
                                                  MessageBoxButtons.YesNoCancel,
                                                  MessageBoxIcon.Question)
        If result = DialogResult.Cancel Then Return

        ' Store original row visibility states
        Dim originalStates As New Dictionary(Of Integer, Boolean)
        For Each row As DataGridViewRow In grid.Rows
            If Not row.IsNewRow Then
                originalStates.Add(row.Index, row.Visible)
            End If
        Next

        Dim logo As Image = GetChurchLogo()

        ' Temporarily set visibility based on user choice
        Dim printExpanded As Boolean = (result = DialogResult.Yes)
        For Each row As DataGridViewRow In grid.Rows
            If Not row.IsNewRow Then
                If row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                    row.Visible = printExpanded
                End If
            End If
        Next

        Dim defaultFileName As String = "Local Church Financial Report (Consolidated)_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf"
        saveFileDialog.FileName = defaultFileName
        saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                grid.Rows(kvp.Key).Visible = kvp.Value
            Next
            Return
        End If

        Dim ischecked As Boolean = Me.OptInCheckBox.Checked
        If isExpanded Then ischecked = True

        Dim savePath As String = saveFileDialog.FileName
        Dim document As New Document(PageSize.A4, 20, 20, 90, 60)
        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(savePath, FileMode.Create))
            writer.PageEvent = New PdfPageEvents() With {
                .ReportTitle = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL",
                .barcodeAdded = ischecked,
            .Logo = GetChurchLogo(),
            .ReportPeriod = "FINANCIAL REPORT FOR THE PERIOD " & StartDateDateTimePicker.Value.ToString("dd/MM/yyyy") & " TO " &
                            EndDateDateTimePicker.Value.ToString("dd/MM/yyyy")
            }

            document.Open()
            ' document.Add(New Paragraph(" ") With {.SpacingAfter = 20}) 'Just Added

            Dim columnsToInclude As New List(Of DataGridViewColumn)
            For Each col As DataGridViewColumn In grid.Columns
                If col.Name <> "colExpand" Then
                    columnsToInclude.Add(col)
                End If
            Next

            If columnsToInclude.Count = 0 Then
                MessageBox.Show("No columns available for PDF export")
                For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                    grid.Rows(kvp.Key).Visible = kvp.Value
                Next
                Return
            End If

            Dim pdfTable As New PdfPTable(columnsToInclude.Count)
            pdfTable.WidthPercentage = 95

            Dim columnWidths(columnsToInclude.Count - 1) As Single
            For i As Integer = 0 To columnsToInclude.Count - 1
                Select Case columnsToInclude(i).Name
                    Case "colNo" : columnWidths(i) = 0.4F
                    Case "colAccount" : columnWidths(i) = 5.0F
                    Case Else : columnWidths(i) = 1.5F
                End Select
            Next
            pdfTable.SetWidths(columnWidths)

            ' Add headers
            For Each col As DataGridViewColumn In columnsToInclude
                Dim headerFont As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9)
                Dim cell As New PdfPCell(New Phrase(col.HeaderText, headerFont))
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                cell.BorderWidth = 0.5F
                pdfTable.AddCell(cell)
            Next

            ' Add content rows
            For Each row As DataGridViewRow In grid.Rows
                If Not row.IsNewRow AndAlso row.Visible Then
                    Dim isChildRow As Boolean = False
                    If row.Cells("colAccount").Value IsNot Nothing AndAlso row.Cells("colAccount").Value.ToString().StartsWith("    ") Then
                        isChildRow = True
                    End If

                    For Each col As DataGridViewColumn In columnsToInclude
                        Dim cell As DataGridViewCell = row.Cells(col.Name)
                        Dim cellValue As String = ""
                        Dim fontStyle As Integer = iTextSharp.text.Font.NORMAL
                        Dim textColor As BaseColor = BaseColor.BLACK

                        ' Style for child rows
                        If isChildRow Then
                            fontStyle = iTextSharp.text.Font.ITALIC
                            textColor = New BaseColor(128, 0, 128) ' Purple
                        End If

                        ' Get the FORMATTED value from the grid cell
                        If cell.Value IsNot Nothing Then
                            If col.Name = "OpeningBalance" OrElse col.Name = "Receipts" OrElse
                               col.Name = "Payments" OrElse col.Name = "Balance" Then
                                ' Use the formatted text from the grid cell
                                cellValue = cell.FormattedValue.ToString()

                                ' Ensure proper formatting if grid formatting fails
                                Dim numericValue As Decimal
                                If Decimal.TryParse(cell.Value.ToString(), numericValue) Then
                                    If Not cellValue.Contains(",") Then ' If formatting was lost
                                        cellValue = String.Format("{0:#,##0.00}", numericValue)
                                    End If
                                Else
                                    cellValue = "0.00"
                                End If
                            Else
                                cellValue = cell.FormattedValue.ToString()
                            End If
                        End If

                        ' Bold font override for ENF TRUSTFUND or TOTALS
                        If col.Name = "colAccount" Then
                            If cellValue.StartsWith("ENF TRUSTFUND") OrElse cellValue = "TOTALS" Then
                                fontStyle = iTextSharp.text.Font.BOLD
                                textColor = BaseColor.BLACK
                            End If
                        End If

                        ' Create PDF cell with style
                        Dim styledFont As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, 8, fontStyle, textColor)
                        Dim pdfCell As New PdfPCell(New Phrase(cellValue, styledFont))

                        pdfCell.HorizontalAlignment = If(col.Name = "colNo", Element.ALIGN_CENTER,
                                                         If(col.Name = "colAccount", Element.ALIGN_LEFT,
                                                         Element.ALIGN_RIGHT))

                        ' Highlight TOTALS row
                        If row.Cells("colAccount").Value IsNot Nothing AndAlso
                           row.Cells("colAccount").Value.ToString() = "TOTALS" Then
                            pdfCell.BackgroundColor = New BaseColor(Color.LightGray)
                        End If

                        pdfTable.AddCell(pdfCell)
                    Next
                End If
            Next

            document.Add(pdfTable)
            MessageBox.Show("PDF saved successfully: " & savePath)

        Catch ex As Exception
            MessageBox.Show("Error generating PDF: " & ex.Message)
        Finally
            For Each kvp As KeyValuePair(Of Integer, Boolean) In originalStates
                grid.Rows(kvp.Key).Visible = kvp.Value
            Next
            If document.IsOpen Then document.Close()
        End Try
    End Sub
#End Region

    Private Sub GenerateContributionReport()
        Try
            ' Clear existing DataGridView
            If dgvReport IsNot Nothing Then
                Me.Controls.Remove(dgvReport)
                dgvReport.Dispose()
            End If

            ' Create new DataGridView with colors (only for display)
            dgvReport = New DataGridView()
            With dgvReport
                .Name = "dgvContributionReport"
                .Dock = DockStyle.Fill
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .ReadOnly = True
                .RowHeadersVisible = False
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                .DefaultCellStyle.Font = New System.Drawing.Font("Arial", 9)
                .ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Arial", 9, FontStyle.Bold)
                .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .EnableHeadersVisualStyles = False
                .ColumnHeadersDefaultCellStyle.BackColor = Color.Navy
                .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

                ' Add columns with serial number
                .Columns.Add("SNo", "S/No.")
                .Columns.Add("AccountItem", "ACCOUNT/ITEM")
                .Columns.Add("OpeningBalance", "OPENING BALANCE")
                .Columns.Add("Receipts", "RECEIPTS")
                .Columns.Add("Payments", "PAYMENTS")
                .Columns.Add("Balance", "BALANCE")

                ' Format columns
                .Columns("SNo").Width = 40 ' Fixed width for serial number
                .Columns("SNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns("AccountItem").DefaultCellStyle.BackColor = Color.LightBlue

                ' Format numeric columns with different colors
                .Columns("OpeningBalance").DefaultCellStyle.BackColor = Color.LightYellow
                .Columns("Receipts").DefaultCellStyle.BackColor = Color.LightGreen
                .Columns("Payments").DefaultCellStyle.BackColor = Color.LightCyan
                .Columns("Balance").DefaultCellStyle.BackColor = Color.LightGray

                ' Format numeric columns with thousand separators
                For Each colName As String In {"OpeningBalance", "Receipts", "Payments", "Balance"}
                    .Columns(colName).DefaultCellStyle.Format = "#,##0.00"
                    .Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                Next
            End With

            ' Add to form
            Me.Controls.Add(dgvReport)
            dgvReport.BringToFront()

            ' Get and process data

            If OptInCheckBox.Checked Then ' All Accounts Individually
                Dim dtData2 As DataTable = GetContributionDataAll()

                If dtData2 Is Nothing OrElse dtData2.Rows.Count = 0 Then
                    MessageBox.Show("No data found for the selected date range.")
                    Return
                End If

                ProcessContributionDataAll(dtData2)
            Else
                'Dim dtData As DataTable = GetContributionData()
                'If dtData Is Nothing OrElse dtData.Rows.Count = 0 Then
                '    MessageBox.Show("No data found for the selected date range.")
                '    Return
                'End If

                'ProcessContributionData(dtData)

                Dim dtData2 As DataTable = GetContributionDataAll()

                If dtData2 Is Nothing OrElse dtData2.Rows.Count = 0 Then
                    MessageBox.Show("No data found for the selected date range.")
                    Return
                End If

                ProcessContributionDataHY(dtData2)
            End If


            ' AUTO-EXPORT PDF AFTER GRID IS CREATED
            If Me.OptInCheckBox.Checked Then AutoGeneratePDF(dgvReport)
        Catch ex As Exception
            MessageBox.Show("Error generating report: " & ex.Message)
        End Try
    End Sub


    Private Sub AutoGeneratePDF1(ByVal grid As DataGridView)
        Dim savePath As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "Local Church FinancialReport 2025.pdf")

        ' Increased top margin from 40 to 70 to prevent header overlap
        Dim document As New Document(PageSize.A4.Rotate(), 20, 20, 70, 40)

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(savePath, FileMode.Create))
            writer.PageEvent = New PdfPageEvents() With {
                .ReportTitle = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL",
                .ReportPeriod = "FINANCIAL REPORT FOR THE PERIOD " &
                               StartDateDateTimePicker.Value.ToString("dd/MM/yyyy") & " TO " &
                               EndDateDateTimePicker.Value.ToString("dd/MM/yyyy")
            }

            document.Open()

            ' Create table
            Dim pdfTable As New PdfPTable(grid.Columns.Count)
            pdfTable.WidthPercentage = 95
            pdfTable.SetWidths(New Single() {0.5F, 3.0F, 1.5F, 1.5F, 1.5F, 1.5F})

            ' Add headers
            For Each col As DataGridViewColumn In grid.Columns
                Dim cell As New PdfPCell(New Phrase(col.HeaderText,
                                          FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9)))
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                pdfTable.AddCell(cell)
            Next

            ' Add rows
            For Each row As DataGridViewRow In grid.Rows
                If Not row.IsNewRow Then
                    For Each cell As DataGridViewCell In row.Cells
                        Dim pdfCell As New PdfPCell(New Phrase(cell.Value.ToString(),
                                                     FontFactory.GetFont(FontFactory.HELVETICA, 8)))

                        If cell.ColumnIndex = 0 Then
                            pdfCell.HorizontalAlignment = Element.ALIGN_CENTER
                        ElseIf cell.ColumnIndex = 1 Then
                            pdfCell.HorizontalAlignment = Element.ALIGN_LEFT
                        Else
                            pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT
                        End If

                        pdfTable.AddCell(pdfCell)
                    Next
                End If
            Next

            document.Add(pdfTable)

            ' Add notes and footer
            '  AddPdfFooter(writer, document, pdfTable.TotalHeight)
            Dim currentY As Single = writer.GetVerticalPosition(True)
            ' AddPdfFooter(writer, document, currentY)

            MessageBox.Show("PDF automatically generated at:" & vbCrLf & savePath)

        Catch ex As Exception
            MessageBox.Show("PDF generation error: " & ex.Message)
        Finally
            If document.IsOpen() Then document.Close()
        End Try
    End Sub

    Private Sub AutoGeneratePDF(ByVal grid As DataGridView)
        ' Set default filename
        Dim defaultFileName As String = "Local Church FinancialReport (Single) " & DateTime.Now.Year & ".pdf"

        ' Create SaveFileDialog
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf"
        saveFileDialog.Title = "Save Financial Report As"
        saveFileDialog.FileName = defaultFileName
        saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

        ' If user cancels the dialog, exit the sub
        If saveFileDialog.ShowDialog() <> DialogResult.OK Then
            Return
        End If
        Dim logo As Image = GetChurchLogo()
        Dim savePath As String = saveFileDialog.FileName

        ' Changed from PageSize.A4.Rotate() to PageSize.A4 for portrait orientation
        Dim document As New Document(PageSize.A4, 20, 20, 70, 40)

        Try
            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(savePath, FileMode.Create))
            writer.PageEvent = New PdfPageEvents() With {
                .ReportTitle = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL",
                .barcodeAdded = True,
            .Logo = GetChurchLogo(),
            .ReportPeriod = "FINANCIAL REPORT FOR THE PERIOD " &
                           StartDateDateTimePicker.Value.ToString("dd/MM/yyyy") & " TO " &
                           EndDateDateTimePicker.Value.ToString("dd/MM/yyyy")
            }

            document.Open()

            ' Create table
            Dim pdfTable As New PdfPTable(grid.Columns.Count)
            pdfTable.WidthPercentage = 95
            pdfTable.SetWidths(New Single() {0.5F, 3.0F, 1.5F, 1.5F, 1.5F, 1.5F})

            ' Add headers
            For Each col As DataGridViewColumn In grid.Columns
                Dim cell As New PdfPCell(New Phrase(col.HeaderText,
                                          FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9)))
                cell.HorizontalAlignment = Element.ALIGN_CENTER
                pdfTable.AddCell(cell)
            Next

            ' Add rows
            For Each row As DataGridViewRow In grid.Rows
                If Not row.IsNewRow Then
                    For Each cell As DataGridViewCell In row.Cells
                        Dim fontStyle As String = "Helvetica"
                        Dim fontSize As Single = 8

                        If row.Cells(1).Value.ToString().StartsWith("ENF TRUSTFUND") OrElse
                           row.Cells(1).Value.ToString().StartsWith("THANKSGIVING LOCAL CHURCH") OrElse
                           row.Cells(1).Value.ToString().StartsWith("TOTALS") Then
                            fontStyle = "Helvetica-Bold"
                        ElseIf row.Cells(1).Value.ToString().StartsWith("    ") Then
                            fontStyle = "Helvetica-Oblique"
                        End If

                        If row.Cells(1).Value.ToString() = "TOTALS" Then
                            fontSize = 9
                        End If

                        Dim pdfCell As New PdfPCell(New Phrase(cell.Value.ToString(),
                                                     FontFactory.GetFont(fontStyle, fontSize)))

                        ' Set alignment
                        If cell.ColumnIndex = 0 Then
                            pdfCell.HorizontalAlignment = Element.ALIGN_CENTER
                        ElseIf cell.ColumnIndex = 1 Then
                            pdfCell.HorizontalAlignment = Element.ALIGN_LEFT
                        Else
                            pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT
                        End If

                        ' Gray background for totals row
                        If row.Cells(1).Value.ToString() = "TOTALS" Then
                            pdfCell.BackgroundColor = New BaseColor(Color.LightGray)
                        End If

                        pdfTable.AddCell(pdfCell)
                    Next
                End If
            Next

            document.Add(pdfTable)

            ' Add notes and footer
            Dim currentY As Single = writer.GetVerticalPosition(True)
            '   AddPdfFooter(writer, document, currentY)

            MessageBox.Show("PDF successfully generated at:" & vbCrLf & savePath)

        Catch ex As Exception
            MessageBox.Show("PDF generation error: " & ex.Message)
        Finally
            If document.IsOpen() Then document.Close()
        End Try
    End Sub

    Private Sub AddPdfFooter9(ByVal writer As PdfWriter, ByVal document As Document, ByVal yPositionAfterTable As Single)
        Dim content As PdfContentByte = writer.DirectContent
        Dim pageSize As Rectangle = document.PageSize

        Dim notesTop As Single = yPositionAfterTable - 30 ' Leave some spacing after table

        ' Notes box
        content.Rectangle(40, notesTop - 25, pageSize.Width - 80, 25)
        content.Stroke()

        content.BeginText()
        content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA_BOLD).BaseFont, 9)
        content.SetTextMatrix(45, notesTop - 15)
        content.ShowText("NOTES:")
        content.EndText()

        ' Signatures
        Dim yPos As Single = notesTop - 45

        content.BeginText()
        content.SetFontAndSize(FontFactory.GetFont(FontFactory.HELVETICA).BaseFont, 9)

        content.SetTextMatrix(40, yPos)
        content.ShowText("Prepared By: ___________ Date: " & DateTime.Now.ToString("dd/MM/yyyy") & " Sign: _________")

        yPos -= 15
        content.SetTextMatrix(40, yPos)
        content.ShowText("Approved By: ___________ Date: " & DateTime.Now.ToString("dd/MM/yyyy") & " Sign: _________")

        content.EndText()
    End Sub
    'OLD Code here

    Private Class PdfPageEvents
        Inherits PdfPageEventHelper

        Public Property ReportTitle As String
        Public Property ReportPeriod As String
        Private footerAdded As Boolean = False
        Public Property barcodeAdded As Boolean
        Public Property Logo As Image ' New property for the logo
        Public Property PastorSign As Image
        Public Property EldersSign As Image
        Public Property DeaconsSign As Image


        Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
            ' Add header only on first page
            If writer.PageNumber = 1 Then
                AddHeader(writer, document)
            End If

            ' Add footer to every page at the very bottom
            AddPdfFooter(writer, document)
        End Sub


        Private Sub AddHeader(ByVal writer As PdfWriter, ByVal document As Document)
            Dim content As PdfContentByte = writer.DirectContent
            Dim pageSize As Rectangle = document.PageSize

            ' Use cached fonts
            Dim boldFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)

            ' ====== SMALLER LOGO POSITIONING ======
            If Logo IsNot Nothing Then
                ' Reduced logo size (60x60 instead of 80x80)
                Logo.ScaleToFit(60, 60)
                ' Position logo at top right with more margin
                Logo.SetAbsolutePosition(pageSize.Width - document.RightMargin - 70, pageSize.Height - 70)
                content.AddImage(Logo)
            End If

            ' Title (adjusted Y position to align with smaller logo)
            content.BeginText()
            content.SetFontAndSize(boldFont, 12)
            content.SetTextMatrix(40, pageSize.Height - 35) ' Changed from -30
            content.ShowText(ReportTitle)
            content.EndText()

            ' Period (adjusted Y position)
            content.BeginText()
            content.SetFontAndSize(boldFont, 10)
            content.SetTextMatrix(40, pageSize.Height - 50) ' Changed from -45
            content.ShowText(ReportPeriod)
            content.EndText()
        End Sub

        'Private Sub AddPdfFooter(ByVal writer As PdfWriter, ByVal document As Document)
        '    Dim content As PdfContentByte = writer.DirectContent
        '    Dim pageSize As Rectangle = document.PageSize

        '    ' Calculate available footer space (using document.BottomMargin)
        '    Dim footerStartY As Single = document.BottomMargin - 30 ' Start footer 30 units above margin

        '    ' Use cached fonts
        '    Dim italicFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA_OBLIQUE, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)
        '    Dim normalFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)

        '    ' ===== FOOTER ELEMENT POSITIONS =====
        '    ' All positions now calculated from document.BottomMargin

        '    ' 1. Barcode (if enabled) - positioned first at the top of footer area
        '    If barcodeAdded = False Then
        '        Dim barcode As New Barcode128()
        '        barcode.Code = Guid.NewGuid().ToString().Substring(0, 15)
        '        barcode.BarHeight = 12 ' Reduced height
        '        barcode.Font = Nothing

        '        Dim barcodeImage As iTextSharp.text.Image = barcode.CreateImageWithBarcode(content, Nothing, Nothing)
        '        Dim barcodeWidth As Single = barcodeImage.ScaledWidth
        '        barcodeImage.SetAbsolutePosition((pageSize.Width - barcodeWidth) / 2, footerStartY + 25)
        '        content.AddImage(barcodeImage)
        '    End If

        '    ' 2. System generated text - below barcode
        '    Dim footerText As String = "This report is system generated and therefore valid without a stamp"
        '    Dim textWidth As Single = italicFont.GetWidthPoint(footerText, 8)
        '    content.BeginText()
        '    content.SetFontAndSize(italicFont, 8)
        '    content.SetTextMatrix((pageSize.Width - textWidth) / 2, footerStartY + 10)
        '    content.ShowText(footerText)
        '    content.EndText()

        '    ' 3. Page number - at the very bottom
        '    Dim pageText As String = "Page " & writer.PageNumber
        '    Dim pageTextWidth As Single = normalFont.GetWidthPoint(pageText, 8)
        '    content.BeginText()
        '    content.SetFontAndSize(normalFont, 8)
        '    content.SetTextMatrix((pageSize.Width - pageTextWidth) / 2, footerStartY)
        '    content.ShowText(pageText)
        '    content.EndText()
        'End Sub
        Private Sub AddPdfFooter(ByVal writer As PdfWriter, ByVal document As Document)
            Dim content As PdfContentByte = writer.DirectContent
            Dim pageSize As Rectangle = document.PageSize

            ' Use cached fonts
            Dim italicFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA_OBLIQUE, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)
            Dim normalFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)

            ' ====== NEW POSITIONING ======
            ' All values now relative to document.Bottom (absolute bottom of page)
            Dim footerSpacing As Single = 10 ' Space between footer elements
            Dim currentY As Single = document.Bottom ' Start at absolute bottom

            ' 1. Page Number (Very bottom)
            Dim pageText As String = "Page " & writer.PageNumber
            Dim pageTextWidth As Single = normalFont.GetWidthPoint(pageText, 8)
            currentY += 10 ' 10 units from bottom

            content.BeginText()
            content.SetFontAndSize(normalFont, 8)
            content.SetTextMatrix((pageSize.Width - pageTextWidth) / 2, currentY)
            content.ShowText(pageText)
            content.EndText()


            ' 3. Barcode (Above system text, only if enabled)
            If barcodeAdded = False Then

                ' 2. System Generated Text (Above page number)
                currentY += footerSpacing + 10 ' Additional space
                Dim footerText As String = "This report is system generated and therefore valid without a stamp"
                Dim textWidth As Single = italicFont.GetWidthPoint(footerText, 8)

                content.BeginText()
                content.SetFontAndSize(italicFont, 8)
                content.SetTextMatrix((pageSize.Width - textWidth) / 2, currentY)
                content.ShowText(footerText)
                content.EndText()
                currentY += footerSpacing + 15 ' Additional space
                Dim barcode As New Barcode128()
                barcode.Code = Guid.NewGuid().ToString().Substring(0, 15)
                barcode.BarHeight = 12 ' Slightly smaller barcode
                barcode.Font = Nothing

                Dim barcodeImage As iTextSharp.text.Image = barcode.CreateImageWithBarcode(content, Nothing, Nothing)
                Dim barcodeWidth As Single = barcodeImage.ScaledWidth
                barcodeImage.SetAbsolutePosition((pageSize.Width - barcodeWidth) / 2, currentY)
                content.AddImage(barcodeImage)
            End If

            ' 4. Generated At Date (far right corner)
            Dim generatedAtText As String = "Generated at " & Date.Now.ToString("dd-MMM-yyyy hh:mm tt")
            Dim generatedAtWidth As Single = normalFont.GetWidthPoint(generatedAtText, 8)

            content.BeginText()
            content.SetFontAndSize(normalFont, 8)
            content.SetTextMatrix(pageSize.Width - generatedAtWidth - 40, document.Bottom + 10) ' Push to right
            content.ShowText(generatedAtText)
            content.EndText()
        End Sub
    End Class

    'Private Class PdfPageEvents
    '    Inherits PdfPageEventHelper

    '    Public Property ReportTitle As String
    '    Public Property ReportPeriod As String
    '    Private footerAdded As Boolean = False
    '    Public Property barcodeAdded As Boolean


    '    Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
    '        ' Add header only on first page
    '        If writer.PageNumber = 1 Then
    '            AddHeader(writer, document)
    '        End If

    '        ' Add footer to every page at the very bottom
    '        AddPdfFooter(writer, document)
    '    End Sub

    '    Private Sub AddHeader(ByVal writer As PdfWriter, ByVal document As Document)
    '        Dim content As PdfContentByte = writer.DirectContent
    '        Dim pageSize As Rectangle = document.PageSize

    '        ' Use cached fonts
    '        Dim boldFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)

    '        ' Title
    '        content.BeginText()
    '        content.SetFontAndSize(boldFont, 12)
    '        content.SetTextMatrix(40, pageSize.Height - 30)
    '        content.ShowText(ReportTitle)
    '        content.EndText()

    '        ' Period
    '        content.BeginText()
    '        content.SetFontAndSize(boldFont, 10)
    '        content.SetTextMatrix(40, pageSize.Height - 45)
    '        content.ShowText(ReportPeriod)
    '        content.EndText()
    '    End Sub

    '    Private Sub AddPdfFooter(ByVal writer As PdfWriter, ByVal document As Document)
    '        Dim content As PdfContentByte = writer.DirectContent
    '        Dim pageSize As Rectangle = document.PageSize

    '        ' Use cached fonts
    '        Dim italicFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA_OBLIQUE, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)
    '        Dim normalFont As BaseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED)

    '        ' Calculate positions for bottom-aligned elements
    '        Dim footerTextY As Single = document.Bottom + 40
    '        Dim barcodeY As Single = footerTextY + 15
    '        Dim pageNumberY As Single = document.Bottom + 20

    '        If barcodeAdded Then


    '        Else
    '            ' Add random barcode (centered above the text)
    '            Dim barcode As New Barcode128()
    '            barcode.Code = Guid.NewGuid().ToString().Substring(0, 15) ' Random barcode value
    '            barcode.BarHeight = 15
    '            barcode.Font = Nothing ' No text below barcode

    '            Dim barcodeImage As iTextSharp.text.Image = barcode.CreateImageWithBarcode(content, Nothing, Nothing)
    '            Dim barcodeWidth As Single = barcodeImage.ScaledWidth
    '            barcodeImage.SetAbsolutePosition((pageSize.Width - barcodeWidth) / 2, barcodeY)
    '            writer.DirectContent.AddImage(barcodeImage)

    '        End If

    '        ' Add the "system generated" text (centered at the very bottom)
    '        Dim footerText As String = "This report is system generated and therefore valid without a stamp"
    '        Dim textWidth As Single = italicFont.GetWidthPoint(footerText, 8)

    '        content.BeginText()
    '        content.SetFontAndSize(italicFont, 8)
    '        content.SetTextMatrix((pageSize.Width - textWidth) / 2, footerTextY)
    '        content.ShowText(footerText)
    '        content.EndText()

    '        ' Add page number at bottom center
    '        Dim pageText As String = "Page " & writer.PageNumber
    '        Dim pageTextWidth As Single = normalFont.GetWidthPoint(pageText, 8)

    '        content.BeginText()
    '        content.SetFontAndSize(normalFont, 8)
    '        content.SetTextMatrix((pageSize.Width - pageTextWidth) / 2, pageNumberY)
    '        content.ShowText(pageText)
    '        content.EndText()
    '    End Sub
    'End Class


#End Region



#Region "Update and Reverse"
    Private Sub UpdateAndDeleteTransactions()
        ' Get the selected date range
        Dim startDate As DateTime = StartDateDateTimePicker.Value.Date ' Start of start day (00:00:00)
        Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' End of end day (23:59:59)

        ' Connection string for MS Access - modify this to match your database
        Dim connectionString As String = GetConString()
        ' Update path

        ' MS Access requires dates in #mm/dd/yyyy# format regardless of regional settings
        Dim accessStartDate As String = "#" & startDate.ToString("MM/dd/yyyy HH:mm:ss") & "#"
        Dim accessEndDate As String = "#" & endDate.ToString("MM/dd/yyyy HH:mm:ss") & "#"

        ' First operation: Update records with TranstypeID = 8
        Dim updateQuery As String = "UPDATE Journal SET isTransferred = False " & _
                                   "WHERE [Dated] BETWEEN " & accessStartDate & " AND " & accessEndDate & " " & _
                                   "AND TranstypeID = 8"

        ' Second operation: Delete records with TranstypeID = 27
        Dim deleteQuery As String = "DELETE FROM Journal " & _
                                   "WHERE [Dated] BETWEEN " & accessStartDate & " AND " & accessEndDate & " " & _
                                   "AND TranstypeID IN(29,27)"

        Using connection As New OleDbConnection(connectionString)
            Try
                connection.Open()

                ' Start a transaction to ensure both operations complete successfully
                Using transaction As OleDbTransaction = connection.BeginTransaction()
                    Try
                        ' Execute the UPDATE operation
                        Using updateCommand As New OleDbCommand(updateQuery, connection, transaction)
                            Dim rowsUpdated As Integer = updateCommand.ExecuteNonQuery()
                            MessageBox.Show(String.Format("{0} records updated (TranstypeID = 8)", rowsUpdated))
                        End Using

                        ' Execute the DELETE operation
                        Using deleteCommand As New OleDbCommand(deleteQuery, connection, transaction)
                            Dim rowsDeleted As Integer = deleteCommand.ExecuteNonQuery()
                            MessageBox.Show(String.Format("{0} records deleted (TranstypeID = 27)", rowsDeleted))
                        End Using

                        ' Commit the transaction if both operations succeeded
                        transaction.Commit()
                        MessageBox.Show("Operations completed successfully!")

                    Catch ex As Exception
                        ' Roll back the transaction if any error occurs
                        Try
                            transaction.Rollback()
                        Catch rollbackEx As Exception
                            ' Ignore rollback errors
                        End Try
                        MessageBox.Show("Error performing database operations: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using

            Catch ex As Exception
                MessageBox.Show("Error connecting to database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If connection.State = ConnectionState.Open Then
                    connection.Close()
                End If
            End Try
        End Using
    End Sub

    Private Sub UpdateJournalAndActPostingDates()
        ' Define the old and new dates
        Dim oldDate As DateTime = New DateTime(2025, 4, 2) ' 2nd April 2025
        Dim newDate As DateTime = New DateTime(2025, 4, 5) ' 5th April 2025

        ' MS Access formatted dates
        Dim accessOldDate As String = "#" & oldDate.ToString("MM/dd/yyyy") & "#"
        Dim accessNewDate As String = "#" & newDate.ToString("MM/dd/yyyy") & "#"

        ' Connection string - update with your actual database path
        Dim connectionString As String = GetConString()


        Using connection As New OleDbConnection(connectionString)
            Try
                connection.Open()

                ' Start transaction
                Using transaction As OleDbTransaction = connection.BeginTransaction()
                    Try
                        ' First update the Journal table
                        Dim updateJournalQuery As String = "UPDATE Journal SET " & _
                                                        "[Dated] = " & accessNewDate & ", " & _
                                                        "[DateDue] = " & accessNewDate & " " & _
                                                        "WHERE [Dated] = " & accessOldDate

                        Dim journalUpdateCommand As New OleDbCommand(updateJournalQuery, connection, transaction)
                        Dim journalRowsUpdated As Integer = journalUpdateCommand.ExecuteNonQuery()

                        ' Get the JournalIDs that were updated
                        Dim getJournalIDsQuery As String = "SELECT JournalID FROM Journal WHERE [Dated] = " & accessNewDate
                        Dim journalIDs As New List(Of Integer)

                        Dim getJournalIDsCommand As New OleDbCommand(getJournalIDsQuery, connection, transaction)
                        Using reader As OleDbDataReader = getJournalIDsCommand.ExecuteReader()
                            While reader.Read()
                                journalIDs.Add(Convert.ToInt32(reader("JournalID")))
                            End While
                        End Using

                        ' Update ActPosting table for each JournalID
                        Dim actPostingRowsUpdated As Integer = 0
                        For Each journalID As Integer In journalIDs
                            Dim updateActPostingQuery As String = "UPDATE ActPosting SET " & _
                                                                "[Dated] = " & accessNewDate & " " & _
                                                                "WHERE JournalID = " & journalID

                            Dim actPostingUpdateCommand As New OleDbCommand(updateActPostingQuery, connection, transaction)
                            actPostingRowsUpdated += actPostingUpdateCommand.ExecuteNonQuery()
                        Next

                        ' Commit transaction
                        transaction.Commit()

                        MessageBox.Show(String.Format("Successfully updated:{0}{1} Journal records{0}{2} ActPosting records", _
                                                    Environment.NewLine, journalRowsUpdated, actPostingRowsUpdated), _
                                                    "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Rollback transaction on error
                        Try
                            transaction.Rollback()
                        Catch rollbackEx As Exception
                            ' Ignore rollback errors
                        End Try
                        MessageBox.Show("Error updating records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using

            Catch ex As Exception
                MessageBox.Show("Error connecting to database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If connection.State = ConnectionState.Open Then
                    connection.Close()
                End If
            End Try
        End Using
    End Sub

    Private Sub DeleteJournalRecords()
        ' Create your connection string (replace with your actual connection string)
        Dim connectionString As String = GetConString()


        ' Create the SQL command with parameters
        Dim sql As String = "DELETE FROM Journal WHERE JournalID IN (?, ?, ?, ?, ?, ?, ?, ?, ?)"

        ' Create a list of JournalIDs to delete
        Dim journalIdsToDelete() As Integer = {2651, 2958, 2998, 2966, 2672, 2968, 2678, 2680, 2682}

        ' Create and open the connection
        Dim connection As New OleDbConnection(connectionString)

        Try
            connection.Open()

            ' Create the command with parameters
            Dim command As New OleDbCommand(sql, connection)

            ' Add parameters for each JournalID
            For i As Integer = 0 To journalIdsToDelete.Length - 1
                command.Parameters.AddWithValue("?", journalIdsToDelete(i))
            Next

            ' Execute the command and get number of rows affected
            Dim rowsAffected As Integer = command.ExecuteNonQuery()

            ' Show result to user
            MessageBox.Show(rowsAffected.ToString() & " records deleted successfully.", "Deletion Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            ' Handle any errors
            MessageBox.Show("Error deleting records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Ensure connection is closed
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
            connection.Dispose()
        End Try
    End Sub

    Private Sub UpdateFuelTransactions()
        ' Get the selected date range
        Dim startDate As DateTime = StartDateDateTimePicker.Value.Date ' Start of start day (00:00:00)
        Dim endDate As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' End of end day (23:59:59)

        ' The new date to set (28-Feb-26 12:17:16)
        Dim newDate As DateTime = New DateTime(2026, 2, 28, 12, 17, 16)

        ' Format dates for Access
        Dim accessStartDate As String = "#" & startDate.ToString("MM/dd/yyyy HH:mm:ss") & "#"
        Dim accessEndDate As String = "#" & endDate.ToString("MM/dd/yyyy HH:mm:ss") & "#"
        Dim accessNewDate As String = "#" & newDate.ToString("MM/dd/yyyy HH:mm:ss") & "#"

        Dim connectionString As String = GetConString()

        Using connection As New OleDbConnection(connectionString)
            Try
                connection.Open()

                ' STEP 1: First, let's find and confirm the records to be updated
                Dim selectQuery As String = "SELECT JournalID, TotalAmt, CustMsg" & _
                                           "FROM Journal " & _
                                           "WHERE [Dated] BETWEEN " & accessStartDate & " AND " & accessEndDate & " " & _
                                           "AND TranstypeID = 8 " & _
                                           "ORDER BY Dated"

                Dim selectCmd As New OleDbCommand(selectQuery, connection)
                Dim reader As OleDbDataReader = selectCmd.ExecuteReader()

                ' Build confirmation message
                Dim recordsFound As New List(Of String)()
                Dim sb As New StringBuilder()

                If reader.HasRows Then
                    sb.AppendLine("The following records will be updated:")
                    sb.AppendLine("=".PadRight(80, "="))
                    sb.AppendLine(String.Format("{0,-10} {1,-15} {2,-30} {3,-15}", "JournalID", "TotalAmt", "CustMsg", "SerialNo"))
                    sb.AppendLine("=".PadRight(80, "="))
                Else
                    sb.AppendLine("NO RECORDS FOUND in the selected date range.")
                End If

                Dim recordCount As Integer = 0
                Dim journalIDs As New List(Of Integer)()

                ' Read all records
                While reader.Read()
                    recordCount += 1
                    Dim journalID As Integer = reader("JournalID")
                    Dim totalAmt As Decimal = CDec(reader("TotalAmt"))
                    Dim custMsg As String = ""
                    If Not IsDBNull(reader("CustMsg")) Then
                        custMsg = reader("CustMsg").ToString()
                    End If
                    ' Dim serialNo As String = ""
                    'If Not IsDBNull(reader("SerialNo")) Then
                    '    serialNo = reader("SerialNo").ToString()
                    'End If

                    journalIDs.Add(journalID)

                    sb.AppendLine(String.Format("{0,-10} {1,-15:N2} {2,-30} {3,-15}", _
                                               journalID, totalAmt, custMsg, recordCount))
                End While
                reader.Close()

                sb.AppendLine("=".PadRight(80, "="))
                sb.AppendLine("Total records found: " & recordCount)

                If recordCount = 0 Then
                    MessageBox.Show("No records found in the selected date range with TranstypeID = 8.", _
                                   "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                ' STEP 2: Ask for confirmation
                Dim result As DialogResult = MessageBox.Show(sb.ToString() & vbCrLf & vbCrLf & _
                                                            "Do you want to proceed with updating these records?", _
                                                            "Confirm Update", _
                                                            MessageBoxButtons.YesNo, _
                                                            MessageBoxIcon.Question)

                If result = DialogResult.No Then
                    Return
                End If

                ' STEP 3: Start transaction for updates
                Using transaction As OleDbTransaction = connection.BeginTransaction()
                    Try
                        ' Update Journal records
                        Dim updateJournalQuery As String = "UPDATE Journal SET [Dated] = ?, DateDue = ? " & _
                                                          "WHERE [Dated] BETWEEN ? AND ? AND TranstypeID = 8"

                        Dim updateJournalCmd As New OleDbCommand(updateJournalQuery, connection, transaction)
                        updateJournalCmd.Parameters.AddWithValue("?", newDate)
                        updateJournalCmd.Parameters.AddWithValue("?", newDate)
                        updateJournalCmd.Parameters.AddWithValue("?", startDate)
                        updateJournalCmd.Parameters.AddWithValue("?", endDate)

                        Dim rowsUpdated As Integer = updateJournalCmd.ExecuteNonQuery()

                        ' STEP 4: Update ActPosting records for these JournalIDs
                        If journalIDs.Count > 0 Then
                            ' For Access, we need to build the IN clause differently
                            ' Since Access has parameter limitations, we'll loop through each JournalID
                            Dim actPostingRowsUpdated As Integer = 0

                            For Each journalID As Integer In journalIDs
                                Dim updateActPostingQuery As String = "UPDATE ActPosting SET Dated = ? " & _
                                                                      "WHERE JournalID = ?"

                                Dim updateActPostingCmd As New OleDbCommand(updateActPostingQuery, connection, transaction)
                                updateActPostingCmd.Parameters.AddWithValue("?", newDate)
                                updateActPostingCmd.Parameters.AddWithValue("?", journalID)

                                actPostingRowsUpdated += updateActPostingCmd.ExecuteNonQuery()
                            Next

                            ' STEP 5: Show detailed results
                            Dim resultSb As New StringBuilder()
                            resultSb.AppendLine("UPDATE COMPLETED SUCCESSFULLY")
                            resultSb.AppendLine("=".PadRight(60, "="))
                            resultSb.AppendLine("Journal records updated: " & rowsUpdated)
                            resultSb.AppendLine("ActPosting records updated: " & actPostingRowsUpdated)
                            resultSb.AppendLine("=".PadRight(60, "="))
                            resultSb.AppendLine("New date set to: " & newDate.ToString("dd-MMM-yyyy HH:mm:ss"))

                            MessageBox.Show(resultSb.ToString(), "Update Successful", _
                                           MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("Journal records updated: " & rowsUpdated & vbCrLf & _
                                           "No ActPosting records to update.", _
                                           "Update Completed", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If

                        ' Commit transaction
                        transaction.Commit()

                    Catch ex As Exception
                        ' Rollback on error
                        transaction.Rollback()
                        MessageBox.Show("Error updating records: " & ex.Message, "Error", _
                                       MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If connection.State = ConnectionState.Open Then
                    connection.Close()
                End If
            End Try
        End Using
    End Sub
#End Region

    Private Sub ReverseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReverseButton.Click

        Call UpdateFuelTransactions()

        Call UpdateAndDeleteTransactions()

        'Call DeleteJournalRecordsByDateRange()

    End Sub

    Private Sub QuickUpdateConvertedJIDs()
        Dim connectionString As String = GetConString()

        Dim sqlUpdates As String() = {
            "UPDATE Journal SET ConvertedJID = 2909 WHERE JournalID = 2908",
            "UPDATE Journal SET ConvertedJID = 2913 WHERE JournalID = 2912"
        }

        Using connection As New OleDb.OleDbConnection(connectionString)
            Try
                connection.Open()
                Dim totalUpdates As Integer = 0

                ' Execute each update separately
                For Each sqls As String In sqlUpdates
                    Using command As New OleDb.OleDbCommand(sqls, connection)
                        totalUpdates += command.ExecuteNonQuery()
                    End Using
                Next

                MessageBox.Show("Successfully updated " & totalUpdates.ToString() & " journal records",
                                "Quick Update Complete",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("Update failed: " & ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            End Try
        End Using


        '' Single SQL command to perform both updates
        'Dim sql As String = "UPDATE Journal SET ConvertedJID = 2909 WHERE JournalID = 2908; " & _
        '                   "UPDATE Journal SET ConvertedJID = 2913 WHERE JournalID = 2912"

        'Using connection As New OleDbConnection(connectionString)
        '    Try
        '        connection.Open()

        '        Using command As New OleDbCommand(sql, connection)
        '            Dim totalUpdates As Integer = command.ExecuteNonQuery()

        '            ' Show simple confirmation
        '            MessageBox.Show("Successfully updated {totalUpdates} journal records",
        '                      "Quick Update Complete",
        '                      MessageBoxButtons.OK,
        '                      MessageBoxIcon.Information)
        '        End Using

        '    Catch ex As Exception
        '        MessageBox.Show("Update failed: {ex.Message}",
        '                  "Error",
        '                  MessageBoxButtons.OK,
        '                  MessageBoxIcon.Error)
        '    End Try
        'End Using
    End Sub
    Private Sub DeleteJournalRecordsByDateRange()
        ' Get connection string
        Dim connectionString As String = GetConString()

        ' Get dates from form controls
        Dim startDate As Date = StartDateDateTimePicker.Value.Date ' Midnight at start of day
        Dim endDate As Date = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1) ' 11:59:59 PM

        ' Create SQL command
        Dim sql As String = "DELETE FROM Journal WHERE TranstypeID = 14 And AccountID IN (107, 108) And Dated BETWEEN ? AND ? AND ConvertedJID = 0"

        ' Create and open connection
        Dim connection As New OleDbConnection(connectionString)

        Try
            connection.Open()

            ' Create command with parameters
            Using command As New OleDbCommand(sql, connection)
                ' Add parameters with proper date/time values
                command.Parameters.AddWithValue("@StartDate", startDate)
                command.Parameters.AddWithValue("@EndDate", endDate)

                ' Execute command
                Dim rowsAffected As Integer = command.ExecuteNonQuery()

                ' Show result to user
                MessageBox.Show(rowsAffected.ToString() & " journal records deleted successfully.", _
                              "Deletion Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using

        Catch ex As Exception
            ' Handle errors
            MessageBox.Show("Error deleting journal records: " & ex.Message, _
                           "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Clean up connection
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
            connection.Dispose()
        End Try
    End Sub

    Private Sub PymethodsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PymethodsButton.Click
        ' Ensure the DataGridView is in Panel2 of SplitContainer1 inside Tab3
        If MyTabControl.TabPages(4).Controls.Find("DataGridView1", True).Length = 0 Then
            Dim dgv As New DataGridView With {
                .Name = "DataGridView1",
                .Dock = DockStyle.Fill
            }
            MyTabControl.TabPages(4).Controls.Add(dgv)
        End If
        MyTabControl.SelectedTab = MyTabControl.TabPages(4)
        mReport = Me.ReportTitleTextBox.Text
        Call LoadPaymentMethodReport() ' Load data when the form loads



    End Sub



#Region "PayMethod"
    Private Sub LoadPaymentMethodReport()
        Using con As New OleDbConnection(connectionString)
            con.Open()

            ' Get date range
            Dim mySDated As DateTime = StartDateDateTimePicker.Value.Date
            Dim myEDated As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

            ' Step 1: Create DataTable structure
            Dim dt As New DataTable()
            dt.Columns.Add("S/No.", GetType(Integer))
            dt.Columns.Add("Member Name", GetType(String))
            dt.Columns.Add("ReceiptNo", GetType(String))
            dt.Columns.Add("CASH", GetType(Decimal))
            dt.Columns.Add("MPESA", GetType(Decimal))
            dt.Columns.Add("OTHERS", GetType(Decimal))
            dt.Columns.Add("TOTAL", GetType(Decimal))

            ' Step 2: Get unique JournalIDs with member names
            Dim journalQuery As String = "SELECT DISTINCT JournalNo, MemberName " & _
                           "FROM PayMethodQ " & _
                           "WHERE Dated BETWEEN #" & mySDated.ToString("MM/dd/yyyy") & "# " & _
                           "AND #" & myEDated.ToString("MM/dd/yyyy") & " 23:59:59#" & _
                           " ORDER BY MemberName"


            Using journalCmd As New OleDbCommand(journalQuery, con)
                journalCmd.Parameters.AddWithValue("@p1", mySDated.Date) ' June 7, 2025 00:00:00
                journalCmd.Parameters.AddWithValue("@p2", myEDated.Date.AddDays(1)) ' June 8, 2025 00:00:00

                Dim serialNumber As Integer = 1
                Using journalReader = journalCmd.ExecuteReader()
                    While journalReader.Read()
                        Dim journalNo As String = journalReader("JournalNo").ToString()
                        Dim memberName As String = journalReader("MemberName").ToString()

                        ' Get payment method totals for this journal
                        Dim cashTotal As Decimal = 0
                        Dim mpesaTotal As Decimal = 0
                        Dim othersTotal As Decimal = 0

                        Dim paymentQuery As String = "SELECT PayMethodID, SUM(Amount) AS TotalAmount " & _
                                "FROM PayMethodQ " & _
                                "WHERE JournalNo = ? AND Dated BETWEEN #" & mySDated.ToString("MM/dd/yyyy") & "# " & _
                                "AND #" & myEDated.ToString("MM/dd/yyyy") & " 23:59:59#" & _
                                "GROUP BY PayMethodID"

                        Using paymentCmd As New OleDbCommand(paymentQuery, con)
                            paymentCmd.Parameters.AddWithValue("@p1", journalNo)

                            Using paymentReader = paymentCmd.ExecuteReader()
                                While paymentReader.Read()
                                    Dim payMethodID As Integer = Convert.ToInt32(paymentReader("PayMethodID"))
                                    Dim amount As Decimal = Convert.ToDecimal(paymentReader("TotalAmount"))

                                    Select Case payMethodID
                                        Case 1
                                            cashTotal = amount
                                        Case 2
                                            mpesaTotal = amount
                                        Case Else
                                            othersTotal += amount
                                    End Select
                                End While
                            End Using
                        End Using

                        ' Add row to DataTable
                        Dim rowTotal As Decimal = cashTotal + mpesaTotal + othersTotal
                        Dim row As DataRow = dt.NewRow()
                        row("S/No.") = serialNumber
                        row("Member Name") = memberName
                        row("ReceiptNo") = journalNo
                        row("CASH") = cashTotal
                        row("MPESA") = mpesaTotal
                        row("OTHERS") = othersTotal
                        row("TOTAL") = rowTotal
                        dt.Rows.Add(row)

                        serialNumber += 1
                    End While
                End Using
            End Using

            ' Step 3: Add Totals row
            Dim totalRow As DataRow = dt.NewRow()
            totalRow("Member Name") = "TOTAL"
            totalRow("S/No.") = DBNull.Value
            totalRow("ReceiptNo") = DBNull.Value

            Dim cashSum As Decimal = 0
            Dim mpesaSum As Decimal = 0
            Dim othersSum As Decimal = 0
            Dim grandTotal As Decimal = 0

            For Each row As DataRow In dt.Rows
                cashSum += If(IsDBNull(row("CASH")), 0, Convert.ToDecimal(row("CASH")))
                mpesaSum += If(IsDBNull(row("MPESA")), 0, Convert.ToDecimal(row("MPESA")))
                othersSum += If(IsDBNull(row("OTHERS")), 0, Convert.ToDecimal(row("OTHERS")))
            Next

            grandTotal = cashSum + mpesaSum + othersSum

            totalRow("CASH") = cashSum
            totalRow("MPESA") = mpesaSum
            totalRow("OTHERS") = othersSum
            totalRow("TOTAL") = grandTotal
            dt.Rows.Add(totalRow)

            ' Step 4: Bind to DataGridView
            Dim dgv As DataGridView = TryCast(MyTabControl.TabPages(4).Controls.Find("DataGridView1", True).FirstOrDefault(), DataGridView)

            ' Check nested containers if not found directly
            If dgv Is Nothing Then
                For Each ctrl As Control In MyTabControl.TabPages(4).Controls
                    If TypeOf ctrl Is Panel Or TypeOf ctrl Is GroupBox Then
                        dgv = TryCast(ctrl.Controls.Find("DataGridView1", True).FirstOrDefault(), DataGridView)
                        If dgv IsNot Nothing Then Exit For
                    End If
                Next
            End If

            If dgv IsNot Nothing Then
                dgv.DataSource = dt

                ' Format DataGridView
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
                dgv.Columns("S/No.").Width = 40
                dgv.Columns("Member Name").Width = 200
                dgv.Columns("ReceiptNo").Width = 100
                dgv.Columns("CASH").Width = 100
                dgv.Columns("MPESA").Width = 100
                dgv.Columns("OTHERS").Width = 100
                dgv.Columns("TOTAL").Width = 100

                ' Set column colors
                dgv.Columns("CASH").DefaultCellStyle.BackColor = Color.LightGreen
                dgv.Columns("MPESA").DefaultCellStyle.BackColor = Color.LightBlue
                dgv.Columns("OTHERS").DefaultCellStyle.BackColor = Color.LightSalmon

                ' Format numerical columns
                For Each column As DataGridViewColumn In dgv.Columns
                    If column.Name <> "S/No." And column.Name <> "Member Name" And column.Name <> "ReceiptNo" Then
                        column.DefaultCellStyle.Format = "N0"
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                    End If
                Next

                ' Make TOTAL row bold
                Dim totalRowIndex As Integer = dgv.Rows.Count - 1
                If totalRowIndex >= 0 Then
                    dgv.Rows(totalRowIndex).DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                End If

                ' Other styling
                dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                dgv.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen
                dgv.ColumnHeadersHeight = 30
                dgv.EnableHeadersVisualStyles = False
                dgv.RowTemplate.Height = 25
                dgv.RowHeadersVisible = False
                dgv.ReadOnly = True
                dgv.AllowUserToAddRows = False
            End If

            ' Generate PDF report
            Call ExportPaymentReportToPDF(dt)
        End Using
    End Sub

    Private Sub ExportPaymentReportToPDF(ByVal dt As DataTable)
        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveDialog.Title = "Save Report as PDF"
        saveDialog.FileName = "SabbathCollectionReport_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"

        If saveDialog.ShowDialog() = DialogResult.OK Then
            ' Create PDF document
            Dim document As New iTextSharp.text.Document(iTextSharp.text.PageSize.A4)

            Try
                ' Create writer instance
                Dim writer As iTextSharp.text.pdf.PdfWriter = iTextSharp.text.pdf.PdfWriter.GetInstance(document, New FileStream(saveDialog.FileName, FileMode.Create))

                ' Open document
                document.Open()

                ' Set up fonts
                Dim titleFont = iTextSharp.text.FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.BOLD)
                Dim headerFont = iTextSharp.text.FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)
                Dim normalFont = iTextSharp.text.FontFactory.GetFont("Arial", 10)
                Dim footerFont = iTextSharp.text.FontFactory.GetFont("Arial", 9)

                ' Add report header
                Dim title As New iTextSharp.text.Paragraph("SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL", titleFont)
                title.Alignment = iTextSharp.text.Element.ALIGN_CENTER
                title.SpacingAfter = 10
                document.Add(title)

                Dim periodText As String = "SABBATH COLLECTION REPORT FOR THE PERIOD " & _
                                          StartDateDateTimePicker.Value.ToString("dd/MM/yyyy") & " TO " & _
                                          EndDateDateTimePicker.Value.ToString("dd/MM/yyyy")
                Dim period As New iTextSharp.text.Paragraph(periodText, headerFont)
                period.Alignment = iTextSharp.text.Element.ALIGN_CENTER
                period.SpacingAfter = 20
                document.Add(period)

                ' Create PDF table
                Dim pdfTable As New iTextSharp.text.pdf.PdfPTable(dt.Columns.Count)
                pdfTable.WidthPercentage = 100
                pdfTable.SpacingBefore = 10
                pdfTable.SpacingAfter = 10

                ' Set column widths
                Dim colWidths As Single() = {0.5F, 2.5F, 1.5F, 1.0F, 1.0F, 1.0F, 1.0F} ' Relative widths
                pdfTable.SetWidths(colWidths)

                ' Add table headers
                For Each column As DataColumn In dt.Columns
                    Dim cell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(column.ColumnName, headerFont))
                    cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER
                    cell.BackgroundColor = New iTextSharp.text.BaseColor(60, 179, 113) ' MediumSeaGreen
                    pdfTable.AddCell(cell)
                Next

                ' Add table rows
                For Each row As DataRow In dt.Rows
                    For Each column As DataColumn In dt.Columns
                        Dim cellText As String = If(row.IsNull(column.ColumnName), "", row(column.ColumnName).ToString())

                        ' Format numbers
                        If column.ColumnName <> "S/No." And column.ColumnName <> "Member Name" And column.ColumnName <> "ReceiptNo" Then
                            If Not String.IsNullOrEmpty(cellText) AndAlso IsNumeric(cellText) Then
                                cellText = FormatNumber(cellText, 0)
                            End If
                        End If

                        Dim cell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(cellText, normalFont))

                        ' Highlight totals row
                        If row("Member Name").ToString() = "TOTAL" Then
                            cell.BackgroundColor = New iTextSharp.text.BaseColor(220, 220, 220) ' Light gray
                        End If

                        ' Set alignment
                        If column.ColumnName = "S/No." Or column.ColumnName = "Member Name" Or column.ColumnName = "ReceiptNo" Then
                            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT
                        Else
                            cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT
                        End If

                        pdfTable.AddCell(cell)
                    Next
                Next

                document.Add(pdfTable)

                ' Add footer on last page
                writer.PageEvent = New FooterHelper()

            Catch ex As Exception
                MessageBox.Show("Error generating PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                document.Close()
            End Try

            MessageBox.Show("Report saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' Helper class for footer
    Public Class FooterHelper
        Inherits iTextSharp.text.pdf.PdfPageEventHelper

        Public Overrides Sub OnEndPage(ByVal writer As iTextSharp.text.pdf.PdfWriter, ByVal document As iTextSharp.text.Document)
            If writer.PageNumber = writer.PageNumber Then ' Only on last page
                Dim footerTable As New iTextSharp.text.pdf.PdfPTable(1)
                footerTable.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin
                footerTable.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER

                ' Add prepared by section
                Dim preparedBy As New iTextSharp.text.Phrase()
                preparedBy.Add(New iTextSharp.text.Chunk("Prepared By: ___________________ Sign _______________ Dated _______________", _
                                          iTextSharp.text.FontFactory.GetFont("Arial", 9)))

                Dim preparedByCell As New iTextSharp.text.pdf.PdfPCell(preparedBy)
                preparedByCell.Border = iTextSharp.text.Rectangle.NO_BORDER
                preparedByCell.PaddingTop = 20
                footerTable.AddCell(preparedByCell)

                ' Add approved by section
                Dim approvedBy As New iTextSharp.text.Phrase()
                approvedBy.Add(New iTextSharp.text.Chunk("Approved By: ___________________ Sign _______________ Dated _______________", _
                                        iTextSharp.text.FontFactory.GetFont("Arial", 9)))

                Dim approvedByCell As New iTextSharp.text.pdf.PdfPCell(approvedBy)
                approvedByCell.Border = iTextSharp.text.Rectangle.NO_BORDER
                approvedByCell.PaddingTop = 10
                footerTable.AddCell(approvedByCell)

                ' Add witnessed by section
                Dim witnessedBy As New iTextSharp.text.Phrase()
                witnessedBy.Add(New iTextSharp.text.Chunk("Witnessed By: ___________________ Sign _______________ Dated _______________", _
                                         iTextSharp.text.FontFactory.GetFont("Arial", 9)))

                Dim witnessedByCell As New iTextSharp.text.pdf.PdfPCell(witnessedBy)
                witnessedByCell.Border = iTextSharp.text.Rectangle.NO_BORDER
                witnessedByCell.PaddingTop = 10
                footerTable.AddCell(witnessedByCell)

                ' Position the footer at the bottom
                footerTable.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin, writer.DirectContent)
            End If
        End Sub
    End Class
#End Region

    Private Sub BusinessFundsReport_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BusinessFundsReport.CheckedChanged
        If FrmShown Then Call LoadItemsIntoPanel()
    End Sub

    Private Sub QuarterlyCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuarterlyCheckBox.CheckedChanged
        If QuarterlyCheckBox.Checked Then
            FilterMonthsCheckBox.Checked = False ' uncheck the other
        End If
        GenerateDynamicPeriodCheckboxes()
    End Sub

    Private Sub FilterMonthsCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FilterMonthsCheckBox.CheckedChanged
        If FilterMonthsCheckBox.Checked Then
            QuarterlyCheckBox.Checked = False ' uncheck the other
        End If
        GenerateDynamicPeriodCheckboxes()
    End Sub

    Private Sub btnShowChart_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub PreviousOverAmountTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PreviousOverAmountTextBox.Leave
        Call FormatMe(Me.PreviousOverAmountTextBox)

    End Sub

    Private Sub PreviousOverAmountTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviousOverAmountTextBox.TextChanged
        ValidateMe(PreviousOverAmountTextBox)
        Me.Label11.ForeColor = Color.Black
    End Sub

    Private Sub ItemIDcombobox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemIDcombobox.SelectedIndexChanged

    End Sub

#Region ""
    Private Sub LoadDepartmentsLIst()

        Dim item As ListItem 'this is a class file
        Dim count As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Ac As String = ""
            Dim AcNo As String = ""
            Dim Nam As String = ""

            If Me.ItemIDcombobox.Items.Count > 0 Then Me.ItemIDcombobox.Items.Clear()
            Me.ItemIDcombobox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Me.ItemIDcombobox.Items.Add("All Funds")

            Dim Str As String = "SELECT * FROM Accounts WHERE AccountTypeID = 5 ORDER BY Account"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                AcNo = ""

                If Not dr("AccountID") Is DBNull.Value Then MyID = dr("AccountID")
                If Not dr("Account") Is DBNull.Value Then Ac = dr("Account")
                ' If Not dr("AccountNo") Is DBNull.Value Then AcNo = dr("AccountNo")

                Nam = Ac
                item = New ListItem(Nam, MyID)
                count += 1

                Me.ItemIDcombobox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            Me.ItemIDcombobox.EndUpdate()

            Me.ItemIDcombobox.SelectedIndex = 0
            If count = 0 Then
                Me.ItemIDcombobox.Text = "-No Funds-"
            Else

                Me.ItemIDcombobox.Text = "All Funds"
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Funds", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentDepartmentID() As Integer

        If Me.ItemIDcombobox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.ItemIDcombobox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


#End Region

    Private Sub SelectedExpenseTypeCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectedExpenseTypeCheckBox.CheckedChanged

        If FrmShown Then
            If Me.SelectedExpenseTypeCheckBox.Checked Then

            Else

                Call LoadDepartmentsLIst()

            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        'Try
        '    Dim mySDated As DateTime = StartDateDateTimePicker.Value.Date
        '    Dim myEDated As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

        '    ' Use the NOT IN approach (most reliable for MS Access)
        '    Dim missingJournalIDs As List(Of Integer) = FindMissingJournalIDsNotIn(mySDated, myEDated)

        '    ' Display results in ListView
        '    '  DisplayMissingJournalIDs(missingJournalIDs)

        'Catch ex As Exception
        '    MessageBox.Show("Error finding missing JournalIDs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try
        Try
            Dim mySDated As DateTime = StartDateDateTimePicker.Value.Date
            Dim myEDated As DateTime = EndDateDateTimePicker.Value.Date.AddDays(1).AddSeconds(-1)

            ' Option 1: Simple list of mismatched IDs
            'Dim mismatchedJournalIDs As List(Of Integer) = FindMismatchedJournalIDs(mySDated, myEDated)
            'DisplayMismatchedJournalIDs(mismatchedJournalIDs)

            ' Option 2: Detailed information about mismatches

            Call DebugAllJournalIDsInDateRange(mySDated, myEDated)

            Dim mismatchedDetails As DataTable = FindAllMismatchedJournalIDs(mySDated, myEDated)


            '   DisplayMismatchedJournalIDsWithDetails(mismatchedDetails)

        Catch ex As Exception
            MessageBox.Show("Error finding mismatched JournalIDs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function FindMissingJournalIDsNotIn(ByVal startDate As DateTime, ByVal endDate As DateTime) As List(Of Integer)
        Dim missingIDs As New List(Of Integer)()
        Dim connString As String = GetConString()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' MS Access compatible query using NOT IN
                Dim query As String = "SELECT DISTINCT JournalID " & _
                                    "FROM ActivityContributionsQuery " & _
                                    "WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                                    "AND JournalID NOT IN (SELECT JournalID FROM Journal) " & _
                                    "ORDER BY JournalID"

                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            missingIDs.Add(Convert.ToInt32(reader("JournalID")))
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error executing query: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return missingIDs
    End Function

    Private Sub DebugSpecificJournalID(ByVal journalID As Integer)
        Dim connString As String = GetConString()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Check the sum in ActivityContributionsQuery for this JournalID
                Dim sumQuery As String = "SELECT SUM(Amount) AS TotalSum, COUNT(*) AS RecordCount " & _
                                       "FROM ActivityContributionsQuery " & _
                                       "WHERE JournalID = @JournalID"

                Using sumCmd As New OleDbCommand(sumQuery, conn)
                    sumCmd.Parameters.AddWithValue("@JournalID", journalID)

                    Using sumReader As OleDbDataReader = sumCmd.ExecuteReader()
                        If sumReader.Read() Then
                            Dim totalSum As Decimal = If(IsDBNull(sumReader("TotalSum")), 0, Convert.ToDecimal(sumReader("TotalSum")))
                            Dim recordCount As Integer = Convert.ToInt32(sumReader("RecordCount"))

                            ' Get the TotalAmt from Journal table
                            Dim journalQuery As String = "SELECT TotalAmt FROM Journal WHERE JournalID = @JournalID"
                            Using journalCmd As New OleDbCommand(journalQuery, conn)
                                journalCmd.Parameters.AddWithValue("@JournalID", journalID)
                                Dim journalTotalAmt As Object = journalCmd.ExecuteScalar()

                                Dim message As String = "JournalID: " & journalID & Environment.NewLine &
                                                      "Records in ActivityContributionsQuery: " & recordCount & Environment.NewLine &
                                                      "Sum in ActivityContributionsQuery: " & totalSum.ToString("N2") & Environment.NewLine &
                                                      "TotalAmt in Journal: " & If(journalTotalAmt Is Nothing OrElse IsDBNull(journalTotalAmt), "NULL", Convert.ToDecimal(journalTotalAmt).ToString("N2")) & Environment.NewLine &
                                                      "Difference: " & (totalSum - If(journalTotalAmt Is Nothing OrElse IsDBNull(journalTotalAmt), 0, Convert.ToDecimal(journalTotalAmt))).ToString("N2")

                                MessageBox.Show(message, "Debug JournalID: " & journalID, MessageBoxButtons.OK, MessageBoxIcon.Information)
                            End Using
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error debugging JournalID: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DebugAllJournalIDsInDateRange(ByVal startDate As DateTime, ByVal endDate As DateTime)
        Dim connString As String = GetConString()
        Dim debugResults As New StringBuilder()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Get ALL JournalIDs from ActivityContributionsQuery in the date range
                Dim journalIDsQuery As String = "SELECT DISTINCT JournalID FROM ActivityContributionsQuery WHERE Dated BETWEEN @StartDate AND @EndDate ORDER BY JournalID"
                Dim journalIDs As New List(Of Integer)()

                Using cmd As New OleDbCommand(journalIDsQuery, conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            journalIDs.Add(Convert.ToInt32(reader("JournalID")))
                        End While
                    End Using
                End Using

                debugResults.AppendLine("Found " & journalIDs.Count & " JournalIDs in date range")
                debugResults.AppendLine("")

                ' Check each JournalID for mismatches
                For Each journalID As Integer In journalIDs
                    ' Get sum from ActivityContributionsQuery
                    Dim sumQuery As String = "SELECT SUM(Amount) AS TotalSum FROM ActivityContributionsQuery WHERE JournalID = @JournalID"
                    Dim totalSum As Decimal = 0

                    Using sumCmd As New OleDbCommand(sumQuery, conn)
                        sumCmd.Parameters.AddWithValue("@JournalID", journalID)
                        Dim sumResult As Object = sumCmd.ExecuteScalar()
                        If sumResult IsNot Nothing AndAlso Not IsDBNull(sumResult) Then
                            totalSum = Convert.ToDecimal(sumResult)
                        End If
                    End Using

                    ' Get TotalAmt from Journal table
                    Dim journalQuery As String = "SELECT TotalAmt FROM Journal WHERE JournalID = @JournalID"
                    Dim journalTotalAmt As Decimal = 0
                    Dim journalExists As Boolean = False

                    Using journalCmd As New OleDbCommand(journalQuery, conn)
                        journalCmd.Parameters.AddWithValue("@JournalID", journalID)
                        Dim journalResult As Object = journalCmd.ExecuteScalar()
                        If journalResult IsNot Nothing AndAlso Not IsDBNull(journalResult) Then
                            journalTotalAmt = Convert.ToDecimal(journalResult)
                            journalExists = True
                        End If
                    End Using

                    ' Check if there's a mismatch
                    If journalExists Then
                        Dim difference As Decimal = totalSum - journalTotalAmt
                        If Math.Abs(difference) > 0.01 Then
                            debugResults.AppendLine("JournalID: " & journalID & " | DIFFERENCE: " & difference.ToString("N2"))
                            debugResults.AppendLine("  - Sum in Query: " & totalSum.ToString("N2"))
                            debugResults.AppendLine("  - TotalAmt in Journal: " & journalTotalAmt.ToString("N2"))
                            debugResults.AppendLine("")
                        End If
                    Else
                        debugResults.AppendLine("JournalID: " & journalID & " | NOT FOUND in Journal table")
                        debugResults.AppendLine("")
                    End If
                Next

            End Using

            ' Show results
            If debugResults.Length > 0 Then
                MessageBox.Show(debugResults.ToString(), "Debug Results", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("No JournalIDs found in the date range or no mismatches detected.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Error debugging JournalIDs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function FindAllMismatchedJournalIDs(ByVal startDate As DateTime, ByVal endDate As DateTime) As DataTable
        Dim resultTable As New DataTable()
        Dim connString As String = GetConString()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Get ALL JournalIDs in the date range and check for mismatches
                Dim query As String = "SELECT J.JournalID, J.TotalAmt, AC.SumAmount, (AC.SumAmount - J.TotalAmt) AS Difference " & _
                                    "FROM Journal AS J " & _
                                    "INNER JOIN (" & _
                                    "    SELECT JournalID, SUM(Amount) AS SumAmount " & _
                                    "    FROM ActivityContributionsQuery " & _
                                    "    WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                                    "    GROUP BY JournalID" & _
                                    ") AS AC ON J.JournalID = AC.JournalID " & _
                                    "WHERE ABS(AC.SumAmount - J.TotalAmt) > 0.01 " & _
                                    "ORDER BY ABS(AC.SumAmount - J.TotalAmt) DESC"

                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(resultTable)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error executing query: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return resultTable
    End Function
    Private Function FindMismatchedJournalIDsWithDetails(ByVal startDate As DateTime, ByVal endDate As DateTime) As DataTable
        Dim resultTable As New DataTable()
        Dim connString As String = GetConString()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Comprehensive query that checks both mismatches and missing JournalIDs
                Dim query As String = "SELECT J.JournalID, J.TotalAmt, AC.SumAmount, (AC.SumAmount - J.TotalAmt) AS Difference, " & _
                                    "CASE WHEN AC.SumAmount IS NULL THEN 'Missing in Query' " & _
                                    "     WHEN J.TotalAmt IS NULL THEN 'Missing in Journal' " & _
                                    "     WHEN ABS(AC.SumAmount - J.TotalAmt) > 0.01 THEN 'Amount Mismatch' " & _
                                    "     ELSE 'OK' END AS Status " & _
                                    "FROM (" & _
                                    "    SELECT JournalID, TotalAmt FROM Journal " & _
                                    "    UNION " & _
                                    "    SELECT DISTINCT JournalID, NULL AS TotalAmt FROM ActivityContributionsQuery WHERE Dated BETWEEN @StartDate AND @EndDate" & _
                                    ") AS J " & _
                                    "LEFT JOIN (" & _
                                    "    SELECT JournalID, SUM(Amount) AS SumAmount " & _
                                    "    FROM ActivityContributionsQuery " & _
                                    "    WHERE Dated BETWEEN @StartDate AND @EndDate " & _
                                    "    GROUP BY JournalID" & _
                                    ") AS AC ON J.JournalID = AC.JournalID " & _
                                    "WHERE AC.SumAmount IS NULL OR J.TotalAmt IS NULL OR ABS(AC.SumAmount - J.TotalAmt) > 0.01 " & _
                                    "ORDER BY ABS(AC.SumAmount - J.TotalAmt) DESC"

                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(resultTable)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error executing query: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return resultTable
    End Function
    Private Function FindMissingJournalIDsWithDetails2(ByVal startDate As DateTime, ByVal endDate As DateTime) As DataTable
        Dim resultTable As New DataTable()
        Dim connString As String = GetConString()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' MS Access compatible query with details
                Dim query As String = "SELECT AC.JournalID, AC.Dated, AC.AccountID, AC.Amount " & _
                                    "FROM ActivityContributionsQuery AS AC " & _
                                    "WHERE AC.Dated BETWEEN @StartDate AND @EndDate " & _
                                    "AND AC.JournalID NOT IN (SELECT JournalID FROM Journal) " & _
                                    "ORDER BY AC.JournalID"

                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@StartDate", startDate)
                    cmd.Parameters.AddWithValue("@EndDate", endDate)

                    Using adapter As New OleDbDataAdapter(cmd)
                        adapter.Fill(resultTable)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error executing query: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return resultTable
    End Function
End Class

