Imports System.Data.OleDb

Public Class TithesData


    Private WithEvents dgv As New DataGridView()

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        ' Set up the DataGridView properties
        dgv.Dock = DockStyle.Fill
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False
        dgv.RowHeadersVisible = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Add DataGridView to the form (inside a SplitPanel if needed)
        Me.Controls.Add(dgv)

        ' Generate the DataGridView with data from the database
        GenerateDataGridViewOL()
    End Sub

    Private Function btnGenerate() As String
        'Dim rand As New Random()
        'Dim randomDecimal As Decimal = Math.Round(rand.NextDouble() * (5000 - 100) + 100, 2) ' Generate decimal
        'Dim result As String = randomDecimal.ToString() ' Convert to string

        Dim rand As New Random()
        Dim randomWholeNumber As Integer = rand.Next(100, 5001) ' Generates whole number between 100 and 5000
        Dim currencyFormat As String = randomWholeNumber.ToString("C0", New Globalization.CultureInfo("sw-KE")) ' Formats as currency, no decimals
        Return currencyFormat
        '  Dim currencyFormat As String = randomWholeNumber.ToString("C0", New Globalization.CultureInfo("sw-KE"))

    End Function

    Private Sub CreateDataGridView()
        ' Clear existing columns and rows
        dgv.Columns.Clear()
        dgv.Rows.Clear()

        ' Add Serial Number column
        Dim colSerial As New DataGridViewTextBoxColumn()
        colSerial.Name = "SerialNumber"
        colSerial.HeaderText = "#"
        colSerial.ReadOnly = True
        dgv.Columns.Add(colSerial)

        ' Add Member Name column
        Dim colMember As New DataGridViewTextBoxColumn()
        colMember.Name = "MemberName"
        colMember.HeaderText = "Member Name"
        colMember.ReadOnly = True
        dgv.Columns.Add(colMember)

        ' Fetch Item columns dynamically
        Dim itemColumns As New Dictionary(Of String, Integer) ' To store ItemName -> ItemID
        Using conn As New OleDbConnection(GetConString)
            Dim cmd As New OleDbCommand("SELECT ItemID, ItemName FROM Items WHERE ItemTypeID = 1 and ItemID < 11", conn)
            conn.Open()
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            While reader.Read()
                Dim itemID As Integer = reader("ItemID")
                Dim itemName As String = "Item_" & itemID

                Dim colItem As New DataGridViewComboBoxColumn()
                colItem.Name = itemName
                colItem.HeaderText = reader("ItemName").ToString()
                colItem.ValueMember = "ItemID"
                colItem.DisplayMember = "ItemName"
                colItem.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing

                dgv.Columns.Add(colItem)
                itemColumns.Add(itemName, itemID)
            End While
        End Using

        ' Add Totals column
        Dim colTotal As New DataGridViewTextBoxColumn()
        colTotal.Name = "Total"
        colTotal.HeaderText = "Total"
        colTotal.ReadOnly = True
        dgv.Columns.Add(colTotal)

        ' Populate Member Rows
        Using conn As New OleDbConnection(GetConString)
            Dim cmd As New OleDbCommand("SELECT CustomerID, CustomerDetails FROM Customer WHERE CustomerID < 11", conn)
            conn.Open()
            Dim reader As OleDbDataReader = cmd.ExecuteReader()
            Dim rowIndex As Integer = 0

            While reader.Read()
                Dim row As New DataGridViewRow()
                row.CreateCells(dgv)
                row.Cells(0).Value = rowIndex + 1 ' Serial Number
                row.Cells(1).Value = reader("CustomerDetails").ToString() ' Member Name

                ' Set default values (0.00) for item columns
                For i As Integer = 2 To dgv.ColumnCount - 2
                    row.Cells(i).Value = "0.00"
                Next

                dgv.Rows.Add(row)
                FillJournalValues(reader("CustomerID"), rowIndex, itemColumns) ' Populate values from Journal
                rowIndex += 1
            End While
        End Using

        ' Add Totals Row at the Bottom
        Dim totalsRow As New DataGridViewRow()
        totalsRow.CreateCells(dgv)
        totalsRow.Cells(0).Value = "Totals" ' Label for totals row
        For i As Integer = 2 To dgv.ColumnCount - 1
            totalsRow.Cells(i).Value = "0.00"
        Next
        dgv.Rows.Add(totalsRow)

        ' ===========================
        ' 📌 Set Column Widths Here
        ' ===========================
        dgv.Columns("SerialNumber").Width = 50 ' Set Serial Number column width
        dgv.Columns("MemberName").Width = 200 ' Set Member Name column width

        ' Set width for all dynamically created item columns
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Name.StartsWith("Item_") Then
                col.Width = 150
            End If
        Next

        dgv.Columns("Total").Width = 100 ' Set width for total column

    End Sub

    Private Sub GenerateDataGridViewOL()
        dgv.Columns.Clear()

        ' 🟢 Add Serial Number Column
        Dim snColumn As New DataGridViewTextBoxColumn()
        snColumn.HeaderText = "S/N"
        snColumn.Name = "SerialNumber"
        snColumn.ReadOnly = True
        snColumn.Width = 50
        dgv.Columns.Add(snColumn)

        ' 🟢 Add Member Name Column
        Dim memberColumn As New DataGridViewTextBoxColumn()
        memberColumn.HeaderText = "Member Name"
        memberColumn.Name = "MemberName"
        memberColumn.ReadOnly = True
        dgv.Columns.Add(memberColumn)

        ' 🟢 Fetch and Add Dynamic Columns from Items Table (Where ItemTypeID = 1)
        Dim itemColumns As New Dictionary(Of String, Integer) ' Stores Column Name & ItemID
        Using conn As New OleDbConnection(GetConString)
            Dim cmd As New OleDbCommand("SELECT ItemID, ItemName FROM Items WHERE ItemTypeID = 1 and ItemID < 7", conn)
            conn.Open()
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            While reader.Read()
                Dim itemID As Integer = reader("ItemID")
                Dim itemName As String = reader("ItemName").ToString()

                Dim itemColumn As New DataGridViewComboBoxColumn()
                itemColumn.HeaderText = itemName
                itemColumn.Name = "Item_" & itemID
                itemColumn.ValueMember = "ItemID"
                itemColumn.DisplayMember = "ItemName"
                itemColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                dgv.Columns.Add(itemColumn)

                itemColumns.Add(itemColumn.Name, itemID) ' Store column names with their ItemID
            End While
            reader.Close()
        End Using

        ' 🟢 Add Totals Column (for each row)
        Dim totalColumn As New DataGridViewTextBoxColumn()
        totalColumn.HeaderText = "Totals"
        totalColumn.Name = "TotalColumn"
        totalColumn.ReadOnly = True
        dgv.Columns.Add(totalColumn)

        ' 🟢 Fetch and Add Rows from Members Table
        Using conn As New OleDbConnection(GetConString)
            Dim cmd As New OleDbCommand("SELECT CustomerID, CustomerDetails FROM Customer WHERE CustomerID < 21 ORDER BY FirstName", conn)
            conn.Open()
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            While reader.Read()
                Dim rowIndex As Integer = dgv.Rows.Add()
                dgv.Rows(rowIndex).Cells("SerialNumber").Value = rowIndex + 1
                dgv.Rows(rowIndex).Cells("MemberName").Value = reader("CustomerDetails")
                dgv.Rows(rowIndex).Tag = reader("CustomerID") ' Store MemberID in Tag for later reference

                ' 🟢 Fetch Values from Journal Table for this MemberID
                Dim memberID As Integer = reader("CustomerID")
                FillJournalValues(memberID, rowIndex, itemColumns)
            End While
            reader.Close()
        End Using

        ' 🟢 Add a Totals Row at the Bottom
        Dim totalsRowIndex As Integer = dgv.Rows.Add()
        dgv.Rows(totalsRowIndex).DefaultCellStyle.BackColor = Color.LightGray
        dgv.Rows(totalsRowIndex).DefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgv.Rows(totalsRowIndex).Cells("MemberName").Value = "TOTALS"

        ' Set column widths
        dgv.Columns("SerialNumber").Width = 50 ' Serial Number column
        dgv.Columns("MemberName").Width = 200 ' Member Name column

        ' Loop through item columns and set their width to 150
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Name.StartsWith("Item_") Then
                col.Width = 150
            End If
        Next

        ' 🟢 Handle Events for Auto Calculations
        AddHandler dgv.CellValueChanged, AddressOf dgv_CellValueChanged
        AddHandler dgv.DataError, AddressOf dgv_DataError
        AddHandler dgv.CellValueChanged, AddressOf dgv_CellValueChanged
        AddHandler dgv.CellFormatting, AddressOf dgv_CellFormatting
        '  AddHandler dgv.RowPostPaint, AddressOf dgv_RowPostPaint
        AddHandler dgv.CellValueChanged, AddressOf dgv_CellValueChanged
        '   Me.Panel1.Refresh() ' Refresh the panel to reflect changes
        AddHandler dgv.DataError, AddressOf dgv_DataError

    End Sub

    'Private Sub GridStyles()

    '    DataGridView.EnableHeadersVisualStyles = False
    '    JournalBSDataGridView.ColumnHeadersHeight = 40
    '    ' Set the header height

    '    ' Customize the header style
    '    With JournalBSDataGridView.ColumnHeadersDefaultCellStyle
    '        .BackColor = Color.MediumSeaGreen
    '        .ForeColor = Color.White  ' Optional: To ensure text is readable
    '        .Font = New Font("Segoe UI", 11, FontStyle.Bold) ' Optional: Adjust font style
    '        .Alignment = DataGridViewContentAlignment.MiddleLeft ' Center-align header text
    '    End With
    '    ' Set the style for the grid contents
    '    With JournalBSDataGridView.DefaultCellStyle
    '        .Font = New Font("Segoe UI", 9, FontStyle.Regular) ' Font size and style
    '        .ForeColor = Color.Black   ' Cell text color
    '        .BackColor = Color.White       ' Optional: Ensure background color is set if needed
    '    End With

    '    JournalBSDataGridView.RowTemplate.Height = 30

    'End Sub

    Private Sub dgv_RowPostPaint(ByVal sender As Object, ByVal e As DataGridViewRowPostPaintEventArgs)
        ' Assign row number automatically
        dgv.Rows(e.RowIndex).Cells("SerialNumber").Value = (e.RowIndex + 1).ToString()
    End Sub

    Private Sub dgv_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs)
        'If IsNumeric(e.Value) Then
        '    e.Value = Format(e.Value, "0.00") ' Ensures two decimal places
        '    e.FormattingApplied = True
        'End If

        If e.RowIndex >= 0 AndAlso e.ColumnIndex > 0 Then
            If e.Value Is Nothing OrElse String.IsNullOrEmpty(e.Value.ToString()) Then

                Dim ks As String = btnGenerate()
                e.Value = ks

                e.FormattingApplied = True
            ElseIf IsNumeric(e.Value) Then
                e.Value = Format(Convert.ToDecimal(e.Value), "0.00") ' Format to 2 decimal places
                e.FormattingApplied = True
            End If
        End If
    End Sub

    ' 🔵 Fetch values from Journal Table and fill the DataGridView

    Private Sub FillJournalValuesOld(ByVal memberID As Integer, ByVal rowIndex As Integer, ByVal itemColumns As Dictionary(Of String, Integer))

        Using conn As New OleDbConnection(GetConString)
            conn.Open()

            For Each kvp As KeyValuePair(Of String, Integer) In itemColumns
                Dim colName As String = kvp.Key ' Column name (e.g., "Item_1", "Item_2")
                Dim itemID As Integer = kvp.Value ' ItemID from Items table

                Dim cmd As New OleDbCommand("SELECT Amount FROM ActivityContributionsQuery WHERE TransTypeID = 8 And CustomerID = @MemberID AND ItemID = @ItemID", conn)
                cmd.Parameters.AddWithValue("@MemberID", memberID)
                cmd.Parameters.AddWithValue("@ItemID", itemID)

                Dim result As Object = cmd.ExecuteScalar()
                Dim amount As Decimal = If(IsDBNull(result) OrElse result Is Nothing, 0D, Convert.ToDecimal(result))

                dgv.Rows(rowIndex).Cells(colName).Value = amount.ToString("0.00") ' Ensures "0.00" is displayed if no value found
            Next
        End Using
    End Sub

    Private Sub FillJournalValues2(ByVal memberID As Integer, ByVal rowIndex As Integer, ByVal itemColumns As Dictionary(Of String, Integer))
        Using conn As New OleDbConnection(GetConString)
            conn.Open()
            For Each colName As String In itemColumns.Keys
                Dim itemID As Integer = itemColumns(colName)
                Dim cmd As New OleDbCommand("SELECT Amount FROM ActivityContributionsQuery WHERE TransTypeID = 8 And CustomerID = @MemberID AND ItemID = @ItemID", conn)
                cmd.Parameters.AddWithValue("@MemberID", memberID)
                cmd.Parameters.AddWithValue("@ItemID", itemID)

                Dim amount As Object = cmd.ExecuteScalar()
                If amount IsNot Nothing AndAlso Not DBNull.Value.Equals(amount) Then
                    dgv.Rows(rowIndex).Cells(colName).Value = Format(CDbl(amount), "0.00")
                Else
                    dgv.Rows(rowIndex).Cells(colName).Value = "0.00"
                End If
            Next
        End Using
    End Sub

    Private Sub FillJournalValuesK(ByVal memberID As Integer, ByVal rowIndex As Integer, ByVal itemColumns As Dictionary(Of String, Integer))
        Using conn As New OleDbConnection(GetConString)
            conn.Open()
            For Each colName As String In itemColumns.Keys
                Dim itemID As Integer = itemColumns(colName) ' Get the correct ItemID for the column

                Dim cmd As New OleDbCommand("SELECT Amount FROM ActivityContributionsQuery WHERE TransTypeID = 8 And CustomerID = @MemberID AND ItemID = @ItemID", conn)
                cmd.Parameters.AddWithValue("@MemberID", memberID)
                cmd.Parameters.AddWithValue("@ItemID", itemID)

                Dim amount As Object = cmd.ExecuteScalar()
                Dim formattedAmount As String = "0.00" ' Default to 0.00

                ' Ensure we have a valid amount before assigning
                If amount IsNot Nothing AndAlso Not DBNull.Value.Equals(amount) Then
                    formattedAmount = Format(CDbl(amount), "0.00")
                End If

                ' 🔹 Now assign to the correct column (ItemName column, NOT ItemID)
                dgv.Rows(rowIndex).Cells(colName).Value = formattedAmount
            Next
        End Using
    End Sub

    Private Sub FillJournalValues(ByVal memberID As Integer, ByVal rowIndex As Integer, ByVal itemColumns As Dictionary(Of String, Integer))
        Using conn As New OleDbConnection(GetConString)
            conn.Open()

            For Each colName As String In itemColumns.Keys
                Dim itemID As Integer = itemColumns(colName) ' Get the correct ItemID

                Dim cmd As New OleDbCommand("SELECT Amount FROM ActivityContributionsQuery WHERE TransTypeID = 8 And CustomerID = @MemberID AND ItemID = @ItemID", conn)
                cmd.Parameters.AddWithValue("@MemberID", memberID)
                cmd.Parameters.AddWithValue("@ItemID", itemID)

                Dim amount As Object = cmd.ExecuteScalar() ' Fetch the amount

                If memberID = 1 Then
                    amount = 120
                ElseIf memberID = 120 Then
                    amount = 50
                ElseIf memberID = 3 Then
                    amount = 120
                Else
                    amount = 120
                End If



                ' Debugging: Check what is retrieved from the database
                If amount IsNot Nothing AndAlso Not DBNull.Value.Equals(amount) Then
                    Debug.WriteLine("MemberID: {memberID}, ItemID: {itemID}, Amount: {amount}")
                    dgv.Rows(rowIndex).Cells(colName).Value = Format(CDbl(amount), "0.00")
                Else
                    Debug.WriteLine("MemberID: {memberID}, ItemID: {itemID}, Amount: NULL or Not Found")
                    dgv.Rows(rowIndex).Cells(colName).Value = "0.00" ' Default value
                End If
            Next
        End Using

        ' 🔹 Ensure DataGridView refreshes the UI
        '  dgv.Refresh()
    End Sub


    ' 🔵 Auto-update Row Totals when values change
    Private Sub dgv_CellValueChanged(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 2 Then Exit Sub ' Ignore headers & serial number column

        Dim row As DataGridViewRow = dgv.Rows(e.RowIndex)
        If row.Index = dgv.Rows.Count - 1 Then Exit Sub ' Ignore totals row

        Dim total As Decimal = 0
        For i As Integer = 2 To dgv.Columns.Count - 2 ' Exclude first 2 columns & last total column
            Dim cellValue As Object = row.Cells(i).Value
            If IsNumeric(cellValue) Then
                total += Convert.ToDecimal(cellValue)
            End If
        Next
        row.Cells("TotalColumn").Value = Format(total, "0.00")

        ' 🔵 Update Column Totals
        Dim columnTotal As Decimal = 0
        For i As Integer = 0 To dgv.Rows.Count - 2
            Dim cellValue As Object = dgv.Rows(i).Cells(e.ColumnIndex).Value
            If IsNumeric(cellValue) Then
                columnTotal += Convert.ToDecimal(cellValue)
            End If
        Next
        dgv.Rows(dgv.Rows.Count - 1).Cells(e.ColumnIndex).Value = Format(columnTotal, "0.00")
    End Sub

    ' 🔴 Handle ComboBox Errors
    Private Sub dgv_DataError(ByVal sender As Object, ByVal e As DataGridViewDataErrorEventArgs)
        'MessageBox.Show("Invalid input. Please select a valid option.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'e.ThrowException = False
    End Sub
End Class

