
Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime

Imports System.Data.OleDb
Imports System.Globalization
Imports OfficeOpenXml
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports System.IO


Public Class frmBalanceSheet

    Dim frmCrStatus As Boolean = False

    Private Sub frmBalanceSheet_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Function DateValidate() As Boolean

        'If CoProductID = 2 And Me.GrantComboBox.SelectedIndex = -1 Then
        '    System.Console.Beep()
        '    MainMDI.StatusLabel.Text = "Select the Program"
        '    MainMDI.StatusLabel.BackColor = Color.WhiteSmoke

        'ElseIf Me.EndDateDateTimePicker.Value > Date.Now() Then
        '    System.Console.Beep()
        '    MainMDI.StatusLabel.Text = "' BalanceSheet Date' should not be in future"
        '    MainMDI.StatusLabel.BackColor = Color.WhiteSmoke
        'Else
        DateValidate = True
        '   End If

    End Function

    Dim dgvBalanceSheet As New DataGridView

    Private Sub frmBalanceSheet_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        rptEndDate = Me.EndDateDateTimePicker.Value.Date
        MyEndDate = Me.EndDateDateTimePicker.Value.Date
        rptDateSelectRlt = 0
        MainMDI.StatusLabel.Text = "Ready"
        Call GenerateYearCheckboxes(5)

        ' Dynamically generate Grid only for Tab 3
        If MyTabTabControl.SelectedTab.Text = "AnalysisTabPage" Then
            dgvBalanceSheet.Name = "dgvBalanceSheet"
            dgvBalanceSheet.Size = SplitContainer1.Panel2.Size
            dgvBalanceSheet.Dock = DockStyle.Fill
            dgvBalanceSheet.AllowUserToAddRows = False
            SplitContainer1.Panel2.Controls.Clear()
            SplitContainer1.Panel2.Controls.Add(dgvBalanceSheet)

            GenerateBalanceSheet(New List(Of Integer) From {2023, 2024, 2025})
        End If
    End Sub

    Dim FrmShown As Boolean = False


    Private Sub frmBalanceSheet_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown


        FrmShown = True
        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

    Private Sub LoadReportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadReportButton.Click

        'Fill all Table Adapters Related to the Report
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        Me.AuditTrailTableAdapter.Fill(Me.MyDataSet.AuditTrail)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.AcHeadingTableAdapter.Fill(Me.MyDataSet.AcHeading)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)


        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crMy_BalSheet
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("StartDate", rptStartDate)
        cryRpt.SetParameterValue("EndDate", rptEndDate)
        cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Check whether there are Records
        If cryRpt.HasRecords = True Then
           
            Me.Text = "General Balance Sheet As at " & CDate(rptEndDate).ToString(" dd-MMM-yyyy ")

            crViewer.Show()

            crViewer.ReportSource = cryRpt
            MainMDI.StatusLabel.Text = "Balance Sheet as at " & CDate(rptEndDate).ToString(" dd-MMM-yyyy ")
            Me.Show()
        Else
            crViewer.Hide()
            MessageBox.Show("No records available to View!")
            MainMDI.StatusLabel.Text = "Ready"
            frmCrStatus = True
        End If

    End Sub

    Private Sub CloseBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseBtn.Click
        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    'Private Sub GenerateYearCheckboxesOLD(ByVal numYears As Integer)
    '    ' Clear existing checkboxes
    '    YearsGroupBox.Controls.Clear()

    '    ' Get current year
    '    Dim currentYear As Integer = DateTime.Now.Year

    '    ' Positioning variables
    '    Dim startX As Integer = 10 ' X position start
    '    Dim startY As Integer = 20 ' Y position start
    '    Dim spacingX As Integer = 70 ' Horizontal spacing between checkboxes
    '    Dim spacingY As Integer = 25 ' Vertical spacing for new rows
    '    Dim maxPerRow As Integer = 4 ' Number of checkboxes per row

    '    ' Loop to create checkboxes
    '    For i As Integer = 0 To numYears - 1
    '        Dim year As Integer = currentYear - i
    '        Dim chk As New CheckBox()

    '        ' Checkbox properties
    '        chk.Text = year.ToString()
    '        chk.Name = "chkYear" & year
    '        chk.AutoSize = True

    '        ' Positioning: Calculate X and Y
    '        Dim row As Integer = i \ maxPerRow ' Row index (integer division)
    '        Dim col As Integer = i Mod maxPerRow ' Column index (remainder)
    '        chk.Location = New Point(startX + (col * spacingX), startY + (row * spacingY))

    '        ' Add checkbox to the GroupBox
    '        YearsGroupBox.Controls.Add(chk)
    '    Next
    'End Sub

    Private Sub AnalysisBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AnalysisBtn.Click
        'Dim years As New List(Of Integer) From {2025, 2024, 2023}
        'Call GenerateBalanceSheet(years)


        ' Get selected years
        Dim selectedYears As List(Of Integer) = GetSelectedYears()
        '  Call GenerateBalanceSheet(selectedYears)

        ' Validate year selection
        If selectedYears.Count = 0 Then
            MessageBox.Show("Please select at least one year.", "Year Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Load and display the Balance Sheet
        Call LoadBalanceSheet(selectedYears)
    End Sub

    Private Sub GenerateBalanceSheet(ByVal years As List(Of Integer))
        Try
            Dim conn As New OleDbConnection(GetConString)
            Dim sql As String = "SELECT AcBStype, AcHead, Account, Amount, Dated FROM BSReportQ WHERE Dated BETWEEN ? AND ? ORDER BY AcBStype, AcHead, Account"
            Dim cmd As New OleDbCommand(sql, conn)

            If Not dgvBalanceSheet Is Nothing Then
                dgvBalanceSheet = New DataGridView()
                dgvBalanceSheet.Dock = DockStyle.Fill
                dgvBalanceSheet.AutoGenerateColumns = False
                dgvBalanceSheet.ReadOnly = True
                dgvBalanceSheet.AllowUserToAddRows = False
                SplitContainer1.Panel2.Controls.Add(dgvBalanceSheet)
                dgvBalanceSheet.BringToFront()
            End If

            dgvBalanceSheet.Rows.Clear()
            dgvBalanceSheet.Columns.Clear()

            dgvBalanceSheet.Columns.Add("Group", "Group")
            dgvBalanceSheet.Columns.Add("Heading", "Heading")
            dgvBalanceSheet.Columns.Add("Account", "Account")

            For Each yr As Integer In years
                dgvBalanceSheet.Columns.Add("Year" & yr, "Year " & yr)
            Next

            conn.Open()
            Dim adapter As New OleDbDataAdapter(cmd)
            Dim dt As New DataTable()

            Dim currentBSType As String = ""
            Dim currentHeading As String = ""
            Dim groupTotal As Decimal = 0

            For Each yr As Integer In years
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("?", New Date(yr, 1, 1))
                cmd.Parameters.AddWithValue("?", New Date(yr, 12, 31))
                dt.Clear()
                adapter.Fill(dt)

                Debug.WriteLine("Data fetched for year " & yr & ". Rows: " & dt.Rows.Count)

                For Each row As DataRow In dt.Rows
                    Dim BSType As String = row("AcBStype").ToString()
                    Dim Heading As String = row("AcHead").ToString()
                    Dim Account As String = row("Account").ToString()
                    Dim Amount As Decimal = Convert.ToDecimal(row("Amount"))

                    If BSType <> currentBSType Then
                        If groupTotal > 0 Then
                            AddTotalRow(currentHeading, groupTotal, years)
                            groupTotal = 0
                        End If
                        dgvBalanceSheet.Rows.Add(BSType, "", "")
                        currentBSType = BSType
                    End If

                    If Heading <> currentHeading Then
                        If groupTotal > 0 Then
                            AddTotalRow(currentHeading, groupTotal, years)
                            groupTotal = 0
                        End If
                        dgvBalanceSheet.Rows.Add("", Heading, "")
                        currentHeading = Heading
                    End If

                    Dim gridRow As DataGridViewRow = dgvBalanceSheet.Rows(dgvBalanceSheet.Rows.Add("", "", Account))
                    gridRow.Cells("Year" & yr).Value = Amount.ToString("N2", CultureInfo.InvariantCulture)
                    groupTotal += Amount
                Next

                If groupTotal > 0 Then
                    AddTotalRow(currentHeading, groupTotal, years)
                    groupTotal = 0
                End If
            Next

            conn.Close()

            Debug.WriteLine("Columns: " & dgvBalanceSheet.Columns.Count)
            Debug.WriteLine("Rows: " & dgvBalanceSheet.Rows.Count)

            dgvBalanceSheet.Refresh()
            dgvBalanceSheet.Show()
            SplitContainer1.Panel2.Refresh()
            SplitContainer1.Panel2.Show()
            Application.DoEvents() ' Force UI update

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub AddTotalRow(ByVal heading As String, ByVal total As Decimal, ByVal years As List(Of Integer))
        Debug.WriteLine("Adding total row for heading: " & heading)
        Dim totalRow As DataGridViewRow = dgvBalanceSheet.Rows(dgvBalanceSheet.Rows.Add("", heading & " Total", ""))
        totalRow.DefaultCellStyle.Font = New System.Drawing.Font(dgvBalanceSheet.Font, FontStyle.Bold)
        totalRow.Cells("Year" & years(years.Count - 1)).Value = total.ToString("N2", CultureInfo.InvariantCulture)
    End Sub
    Private Sub AddTotalRowOLD(ByVal Heading As String, ByVal Amount As Decimal)
        Dim row As DataGridViewRow = dgvBalanceSheet.Rows(dgvBalanceSheet.Rows.Add("", "Total " & Heading, ""))
        row.Cells(3).Value = Amount.ToString("N2", CultureInfo.InvariantCulture)
        row.DefaultCellStyle.Font = New System.Drawing.Font("Arial", 10, FontStyle.Bold)
        row.DefaultCellStyle.BackColor = Color.LightGray
    End Sub


    Private yearCheckboxes As New Dictionary(Of Integer, CheckBox)()
    Private isExpanded As Boolean = True


    Private Sub GenerateYearCheckboxes(ByVal numYears As Integer)
        ' Clear existing checkboxes
        FlowLayoutPanel1.Controls.Clear()

        ' Get current year
        Dim currentYear As Integer = DateTime.Now.Year

        ' Loop to create checkboxes
        For i As Integer = 0 To numYears - 1
            Dim year As Integer = currentYear - i
            Dim chk As New CheckBox()

            ' Checkbox properties
            chk.Text = year.ToString()
            chk.Name = "chkYear" & year
            chk.AutoSize = True
            chk.Checked = False ' Default to checked
            AddHandler chk.CheckedChanged, AddressOf YearCheckbox_CheckedChanged

            ' Add checkbox to FlowLayoutPanel
            FlowLayoutPanel1.Controls.Add(chk)

            ' Add to dictionary
            yearCheckboxes.Add(year, chk)
        Next
    End Sub

    Private Function GetSelectedYears() As List(Of Integer)
        ' Get selected years from checkboxes
        Dim selectedYears As New List(Of Integer)()

        For Each kvp As KeyValuePair(Of Integer, CheckBox) In yearCheckboxes
            If kvp.Value.Checked Then
                selectedYears.Add(kvp.Key)
            End If
        Next

        Return selectedYears
    End Function

    'Private Sub LoadBalanceSheetOLD(ByVal selectedYears As List(Of Integer))
    '    '' Clear existing DataGridView (if any)
    '    'If SplitContainer1.Panel2.Controls.Contains(DataGridView1) Then
    '    '    SplitContainer1.Panel2.Controls.Remove(DataGridView1)
    '    'End If

    '    ' Create a new DataGridView
    '    Dim dataGridView As New DataGridView()
    '    dataGridView.Name = "DataGridView1"
    '    dataGridView.Dock = DockStyle.Fill
    '    dataGridView.ReadOnly = True
    '    dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    '    ' Add columns to DataGridView
    '    dataGridView.Columns.Add("Category", "Category")
    '    dataGridView.Columns.Add("Subcategory", "Subcategory")
    '    dataGridView.Columns.Add("Account", "Account")

    '    For Each year As Integer In selectedYears
    '        dataGridView.Columns.Add("Year" & year, year.ToString())
    '    Next

    '    ' Fetch data from the database
    '    Dim connectionString As String = GetConString()
    '    Dim query As String = "SELECT AcBSType, AcHead, Account, YearID, Amount FROM BSReportQ WHERE YearID IN (" & String.Join(",", selectedYears) & ") ORDER BY AcBSType, AcHead, Account, YearID"

    '    Dim dataTable As New DataTable()
    '    Using connection As New OleDbConnection(connectionString)
    '        Using adapter As New OleDbDataAdapter(query, connection)
    '            adapter.Fill(dataTable)
    '        End Using
    '    End Using

    '    ' Group data by AcBSType, AcHead, and Account
    '    Dim groupedData = From row In dataTable.AsEnumerable()
    '                      Group row By AcBSType = row("AcBSType").ToString(),
    '                                  AcHead = row("AcHead").ToString(),
    '                                  Account = row("Account").ToString()
    '                      Into Group
    '                      Select New With {
    '                          .AcBSType = AcBSType,
    '                          .AcHead = AcHead,
    '                          .Account = Account,
    '                          .Amounts = Group.ToList()
    '                      }

    '    ' Add rows to DataGridView
    '    For Each Groups In groupedData
    '        ' Add Category row (if not already added)
    '        If Not dataGridView.Rows.Cast(Of DataGridViewRow)().Any(Function(r) r.Cells("Category").Value.ToString() = Group.AcBSType) Then
    '            Dim categoryRow As New DataGridViewRow()
    '            categoryRow.CreateCells(dataGridView)
    '            categoryRow.Cells("Category").Value = Group.AcBSType
    '            categoryRow.Cells("Category").Style.Font = New Font(dataGridView.Font, FontStyle.Bold)
    '            dataGridView.Rows.Add(categoryRow)
    '        End If

    '        ' Add Subcategory row (if not already added)
    '        If Not dataGridView.Rows.Cast(Of DataGridViewRow)().Any(Function(r) r.Cells("Subcategory").Value.ToString() = Group.AcHead) Then
    '            Dim subcategoryRow As New DataGridViewRow()
    '            subcategoryRow.CreateCells(dataGridView)
    '            subcategoryRow.Cells("Subcategory").Value = Group.AcHead
    '            subcategoryRow.Cells("Subcategory").Style.Font = New Font(dataGridView.Font, FontStyle.Italic)
    '            dataGridView.Rows.Add(subcategoryRow)
    '        End If

    '        ' Add Account row
    '        Dim accountRow As New DataGridViewRow()
    '        accountRow.CreateCells(dataGridView)
    '        accountRow.Cells("Account").Value = Group.Account

    '        ' Set amounts for each year
    '        For i As Integer = 0 To selectedYears.Count - 1
    '            Dim year As Integer = selectedYears(i)
    '            Dim amount = Group.Amounts.FirstOrDefault(Function(r) r("YearID").ToString() = year.ToString())("Amount")
    '            accountRow.Cells(3 + i).Value = If(amount IsNot Nothing, Convert.ToDecimal(amount), 0)
    '        Next

    '        dataGridView.Rows.Add(accountRow)
    '    Next

    '    ' Add totals rows
    '    AddTotalsRows(dataGridView, selectedYears)

    '    ' Add DataGridView to SplitContainer1.Panel2 and Tab 3
    '    SplitContainer1.Panel2.Controls.Add(dataGridView)
    '    MyTabTabControl.SelectedTab = MyTabTabControl.TabPages(2) ' Select Tab 3
    'End Sub


    Private Sub AddTotalsRows(ByVal dataGridView As DataGridView, ByVal selectedYears As List(Of Integer))

        ' Add totals for Assets
        Dim assetsTotalRow As New DataGridViewRow()
        assetsTotalRow.CreateCells(dataGridView)
        assetsTotalRow.Cells(0).Value = "Total Assets"
        assetsTotalRow.Cells(0).Style.Font = New System.Drawing.Font(dataGridView.Font, FontStyle.Bold)

        For i As Integer = 0 To selectedYears.Count - 1
            Dim total As Decimal = 0
            Dim yearIndex As Integer = 3 + i

            For Each r As DataGridViewRow In dataGridView.Rows
                If r.Cells("Category").Value IsNot Nothing AndAlso r.Cells("Category").Value.ToString() = "Assets" Then
                    If Not IsDBNull(r.Cells(yearIndex).Value) AndAlso IsNumeric(r.Cells(yearIndex).Value) Then
                        total += Convert.ToDecimal(r.Cells(yearIndex).Value)
                    End If
                End If
            Next

            assetsTotalRow.Cells(yearIndex).Value = total
        Next

        dataGridView.Rows.Add(assetsTotalRow)

        ' Add totals for Liabilities & Equity
        Dim liabilitiesTotalRow As New DataGridViewRow()
        liabilitiesTotalRow.CreateCells(dataGridView)
        liabilitiesTotalRow.Cells(0).Value = "Total Liabilities & Equity"
        liabilitiesTotalRow.Cells(0).Style.Font = New System.Drawing.Font(dataGridView.Font, FontStyle.Bold)

        For i As Integer = 0 To selectedYears.Count - 1
            Dim total As Decimal = 0
            Dim yearIndex As Integer = 3 + i

            For Each r As DataGridViewRow In dataGridView.Rows
                If r.Cells("Category").Value IsNot Nothing AndAlso r.Cells("Category").Value.ToString() = "Liabilities & Equity" Then
                    If Not IsDBNull(r.Cells(yearIndex).Value) AndAlso IsNumeric(r.Cells(yearIndex).Value) Then
                        total += Convert.ToDecimal(r.Cells(yearIndex).Value)
                    End If
                End If
            Next

            liabilitiesTotalRow.Cells(yearIndex).Value = total
        Next

        dataGridView.Rows.Add(liabilitiesTotalRow)

    End Sub

    Private Sub YearCheckbox_CheckedChanged(ByVal sender As Object, ByVal e As EventArgs)
        ' Reload data when year selection changes
        '  LoadBalanceSheet(GetSelectedYears())
    End Sub


    Private Sub LoadBalanceSheet(ByVal selectedYears As List(Of Integer))
        ' Clear existing DataGridView (if any)

        ' Create a new DataGridView
        Dim dataGridView As New DataGridView()
        dataGridView.Name = "DataGridView1"
        dataGridView.Dock = DockStyle.Fill
        dataGridView.ReadOnly = True
        dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Add columns to DataGridView
        dataGridView.Columns.Add("Category", "Category")
        dataGridView.Columns.Add("Subcategory", "Subcategory")
        dataGridView.Columns.Add("Account", "Account")

        For Each year As Integer In selectedYears
            dataGridView.Columns.Add("Year" & year, year.ToString())
        Next

        ' Fetch data from the database
        Dim connectionString As String = GetConString()
        Dim query As String = "SELECT * FROM BSReportQ WHERE YearID IN (" & String.Join(",", selectedYears) & ") ORDER BY AcBSType, AcHead, Account, YearID"

        Dim dataTable As New DataTable()
        Using connection As New OleDbConnection(connectionString)
            Using adapter As New OleDbDataAdapter(query, connection)
                adapter.Fill(dataTable)
            End Using
        End Using

        ' Group data by AcBSType, AcHead, and Account
        Dim groupedData As New Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, List(Of Decimal))))()
        ' Declare the loop variables first
        Dim acBSType As String
        Dim acHeadingID As String
        Dim account As String

        For Each row As DataRow In dataTable.Rows
            acBSType = row("AcBSType").ToString()
            acHeadingID = row("AcHead").ToString()
            account = row("Account").ToString()
            Dim yearID As Integer = Convert.ToInt32(row("YearID"))
            Dim amount As Decimal = Convert.ToDecimal(row("Amount"))

            ' Initialize dictionaries if they don't exist
            If Not groupedData.ContainsKey(acBSType) Then
                groupedData(acBSType) = New Dictionary(Of String, Dictionary(Of String, List(Of Decimal)))()
            End If

            If Not groupedData(acBSType).ContainsKey(acHeadingID) Then
                groupedData(acBSType)(acHeadingID) = New Dictionary(Of String, List(Of Decimal))()
            End If

            If Not groupedData(acBSType)(acHeadingID).ContainsKey(account) Then
                groupedData(acBSType)(acHeadingID)(account) = New List(Of Decimal)()
            End If

            ' Add the amount to the list
            groupedData(acBSType)(acHeadingID)(account).Add(amount)
        Next


        ' Add rows to DataGridView
        For Each acBSType In groupedData.Keys
            ' Add Category row
            Dim categoryRow As New DataGridViewRow()
            categoryRow.CreateCells(dataGridView)
            categoryRow.Cells(0).Value = acBSType ' Use index instead of "Category"
            categoryRow.Cells(0).Style.Font = New System.Drawing.Font(dataGridView.Font, FontStyle.Bold)
            dataGridView.Rows.Add(categoryRow)

            For Each acHeadingID In groupedData(acBSType).Keys
                ' Add Subcategory row
                Dim subcategoryRow As New DataGridViewRow()
                subcategoryRow.CreateCells(dataGridView)
                subcategoryRow.Cells(1).Value = acHeadingID ' Use index instead of "Subcategory"
                subcategoryRow.Cells(1).Style.Font = New System.Drawing.Font(dataGridView.Font, FontStyle.Italic)
                dataGridView.Rows.Add(subcategoryRow)

                For Each account In groupedData(acBSType)(acHeadingID).Keys
                    ' Add Account row
                    Dim accountRow As New DataGridViewRow()
                    accountRow.CreateCells(dataGridView)
                    accountRow.Cells(2).Value = account ' Use index instead of "Account"

                    ' Set amounts for each year
                    For i As Integer = 0 To selectedYears.Count - 1
                        Dim year As Integer = selectedYears(i)
                        Dim amount As Decimal = groupedData(acBSType)(acHeadingID)(account)(i)

                        If Not IsDBNull(amount) AndAlso IsNumeric(amount) Then
                            accountRow.Cells(3 + i).Value = amount
                        Else
                            accountRow.Cells(3 + i).Value = 0
                        End If
                    Next

                    dataGridView.Rows.Add(accountRow)
                Next
            Next
        Next

        '' Add rows to DataGridView
        'For Each acBSType In groupedData.Keys
        '    ' Add Category row
        '    Dim categoryRow As New DataGridViewRow()
        '    categoryRow.CreateCells(dataGridView)
        '    categoryRow.Cells("Category").Value = acBSType
        '    categoryRow.Cells("Category").Style.Font = New System.Drawing.Font(dataGridView.Font, FontStyle.Bold)
        '    dataGridView.Rows.Add(categoryRow)

        '    For Each acHeadingID In groupedData(acBSType).Keys
        '        ' Add Subcategory row
        '        Dim subcategoryRow As New DataGridViewRow()
        '        subcategoryRow.CreateCells(dataGridView)
        '        subcategoryRow.Cells("Subcategory").Value = acHeadingID
        '        subcategoryRow.Cells("Subcategory").Style.Font = New System.Drawing.Font(dataGridView.Font, FontStyle.Italic)
        '        dataGridView.Rows.Add(subcategoryRow)

        '        For Each account In groupedData(acBSType)(acHeadingID).Keys
        '            ' Add Account row
        '            Dim accountRow As New DataGridViewRow()
        '            accountRow.CreateCells(dataGridView)
        '            accountRow.Cells("Account").Value = account

        '            ' Set amounts for each year
        '            For i As Integer = 0 To selectedYears.Count - 1
        '                Dim year As Integer = selectedYears(i)
        '                Dim amount As Decimal = groupedData(acBSType)(acHeadingID)(account)(i)
        '                accountRow.Cells(3 + i).Value = amount
        '            Next

        '            dataGridView.Rows.Add(accountRow)
        '        Next
        '    Next
        'Next

        ' Add totals rows
        AddTotalsRows(dataGridView, selectedYears)

        ' Add DataGridView to SplitContainer1.Panel2 and Tab 3
        ' Add DataGridView to SplitContainer1.Panel2 and Tab 3
        SplitContainer1.Panel2.Controls.Add(dataGridView)
        MyTabTabControl.SelectedTab = MyTabTabControl.TabPages(2) ' Select Tab 3
    End Sub

End Class

