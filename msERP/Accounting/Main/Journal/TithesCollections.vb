Imports System.Data.OleDb

Public Class TithesCollections


    ' Private GetConString As String = con
    Private dgv As New DataGridView()

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        SetupDataGridView()
    End Sub

    Private Sub SetupDataGridView()
        ' Configure DataGridView properties
        dgv.Dock = DockStyle.Fill
        dgv.AllowUserToAddRows = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.DefaultCellStyle.Format = "N2"

        ' Fetch data
        Dim items As DataTable = GetItems()
        Dim members As DataTable = GetMembers()

        ' Add columns dynamically
        dgv.Columns.Clear()
        dgv.Columns.Add("CustomerID", "Member ID") ' Hidden column for CustomerID
        dgv.Columns("CustomerID").Visible = False
        dgv.Columns.Add("CustomerDetails", "Member Name")

        ' Add Serial Number Column
        Dim snColumn As New DataGridViewTextBoxColumn()
        snColumn.HeaderText = "S/N"
        snColumn.Name = "SerialNumber"
        snColumn.ReadOnly = True ' Prevents user edits
        snColumn.Width = 50 ' Adjust width
        dgv.Columns.Add(snColumn)

        ' Add DataGridViewComboBoxColumns for each Item
        For Each row As DataRow In items.Rows
            Dim col As New DataGridViewComboBoxColumn()
            col.HeaderText = row("ItemName").ToString()
            col.Name = "Item_" & row("ItemID").ToString()
            col.ValueMember = "ItemID"
            col.DisplayMember = "ItemName"
            col.DataPropertyName = "Amount"
            ' col.Width = 120
            col.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
            dgv.Columns.Add(col)
        Next

        ' Loop through each row and column to set default values
        For Each row As DataGridViewRow In dgv.Rows
            For Each col As DataGridViewColumn In dgv.Columns
                If TypeOf col Is DataGridViewComboBoxColumn Then
                    row.Cells(col.Index).Value = 0 ' Default value
                End If
            Next
        Next

        ' Add Totals Column
        Dim totalCol As New DataGridViewTextBoxColumn()
        totalCol.HeaderText = "Total"
        totalCol.Name = "Total"
        totalCol.ReadOnly = True
        dgv.Columns.Add(totalCol)

        ' Add Rows dynamically for members
        For Each row As DataRow In members.Rows
            Dim memberID As Integer = CInt(row("CustomerID"))
            Dim memberName As String = row("CustomerDetails").ToString()
            Dim rowIndex As Integer = dgv.Rows.Add()
            dgv.Rows(rowIndex).Cells("CustomerID").Value = memberID
            dgv.Rows(rowIndex).Cells("CustomerDetails").Value = memberName

            ' Initialize item cells to 0
            For Each col As DataGridViewColumn In dgv.Columns
                If col.Name.StartsWith("Item_") Then
                    dgv.Rows(rowIndex).Cells(col.Name).Value = 0D
                End If
            Next
        Next

        ' Add a row for totals
        Dim totalsRowIndex As Integer = dgv.Rows.Add()
        dgv.Rows(totalsRowIndex).DefaultCellStyle.BackColor = Color.LightGray ' Highlight row
        dgv.Rows(totalsRowIndex).DefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgv.Rows(totalsRowIndex).Cells(0).Value = "TOTALS" ' Label the first column

        ' Add the last row for Totals
        Dim totalRowIndex As Integer = dgv.Rows.Add()
        dgv.Rows(totalRowIndex).Cells("CustomerDetails").Value = "TOTAL"
        dgv.Rows(totalRowIndex).DefaultCellStyle.BackColor = Color.LightGray
        dgv.Rows(totalRowIndex).ReadOnly = True

        ' Handle Cell Value Change Event
        AddHandler dgv.CellValueChanged, AddressOf dgv_CellValueChanged
        AddHandler dgv.DataError, AddressOf dgv_DataError
        AddHandler dgv.CellFormatting, AddressOf dgv_CellFormatting
        AddHandler dgv.RowPostPaint, AddressOf dgv_RowPostPaint
        AddHandler dgv.CellValueChanged, AddressOf dgv_CellValueChanged

        ' Add the grid to the form
        Me.SplitContainer1.Panel1.Controls.Add(dgv) ' Ensure dgv is added to the correct panel
        Me.SplitContainer1.Panel1.Refresh() ' Refresh the panel to reflect changes
        dgv.BackgroundColor = Color.LightGray


        ' Load initial values from Journal
        '  LoadJournalData()


    End Sub


    'Private Sub dgv_CellValueChanged(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
    '    If e.RowIndex < 0 OrElse e.ColumnIndex < 1 Then Exit Sub ' Ignore header row and serial column

    '    Dim columnTotal As Decimal = 0

    '    ' Loop through each row except the last totals row
    '    For i As Integer = 0 To dgv.Rows.Count - 2
    '        Dim cellValue As Object = dgv.Rows(i).Cells(e.ColumnIndex).Value
    '        If IsNumeric(cellValue) Then
    '            columnTotal += Convert.ToDecimal(cellValue)
    '        End If
    '    Next

    '    ' Update the total row for this column
    '    dgv.Rows(dgv.Rows.Count - 1).Cells(e.ColumnIndex).Value = Format(columnTotal, "0.00")
    'End Sub

    ' Handle DataError event
    'AddHandler dgv.DataError, AddressOf dgv_DataError
    ' Handle CellFormatting event

    Private Sub dgv_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs)
        'If IsNumeric(e.Value) Then
        '    e.Value = Format(e.Value, "0.00") ' Ensures two decimal places
        '    e.FormattingApplied = True
        'End If

        If e.RowIndex >= 0 AndAlso e.ColumnIndex > 0 Then
            If e.Value Is Nothing OrElse String.IsNullOrEmpty(e.Value.ToString()) Then
                e.Value = "0.00"
                e.FormattingApplied = True
            ElseIf IsNumeric(e.Value) Then
                e.Value = Format(Convert.ToDecimal(e.Value), "0.00") ' Format to 2 decimal places
                e.FormattingApplied = True
            End If
        End If
    End Sub

    Private Sub dgv_DataError(ByVal sender As Object, ByVal e As DataGridViewDataErrorEventArgs)
        'MessageBox.Show("Invalid input. Please select a valid option.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'e.ThrowException = False ' Prevents crashing
    End Sub

    ' Get Items for ItemTypeID = 1
    Private Function GetItems() As DataTable
        Dim query As String = "SELECT ItemID, ItemName FROM Items WHERE ItemTypeID = 1 and ItemID < 6"



        Dim dt As New DataTable()
        Using conn As New OleDbConnection(GetConString), cmd As New OleDbCommand(query, conn)
            conn.Open()
            dt.Load(cmd.ExecuteReader())
        End Using
        ' If conn.State = ConnectionState.Open Then conn.Close()


        Return dt
    End Function


    Private Sub dgv_RowPostPaint(ByVal sender As Object, ByVal e As DataGridViewRowPostPaintEventArgs)
        ' Assign row number automatically
        dgv.Rows(e.RowIndex).Cells("SerialNumber").Value = (e.RowIndex + 1).ToString()
    End Sub

    ' Get Customers
    Private Function GetMembers() As DataTable
        Dim query As String = "SELECT CustomerID, CustomerDetails FROM Customer WHERE CustomerID < 6"
        Dim dt As New DataTable()
        Using conn As New OleDbConnection(GetConString), cmd As New OleDbCommand(query, conn)
            conn.Open()
            dt.Load(cmd.ExecuteReader())
        End Using
        Return dt
    End Function

    ' Load Journal Data
    Private Sub LoadJournalData()
        For Each row As DataGridViewRow In dgv.Rows
            If row.Cells("CustomerID").Value IsNot Nothing Then
                Dim memberID As Integer = CInt(row.Cells("CustomerID").Value)
                For Each col As DataGridViewColumn In dgv.Columns
                    If col.Name.StartsWith("Item_") Then
                        Dim itemID As Integer = Integer.Parse(col.Name.Replace("Item_", ""))
                        Dim amount As Decimal = 0
                        row.Cells(col.Name).Value = amount
                    End If
                Next
            End If
        Next
        CalculateTotals()
    End Sub

    ' Fetch Amount from Journal table
    Private Function GetJournalAmount(ByVal memberID As Integer, ByVal itemID As Integer) As Decimal
        Dim query As String = "SELECT ISNULL(SUM(Amount), 0) FROM Journal WHERE CustomerID = @CustomerID"
        Using conn As New OleDbConnection(GetConString), cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@CustomerID", memberID)
            cmd.Parameters.AddWithValue("@ItemID", itemID)
            conn.Open()
            Return Convert.ToDecimal(cmd.ExecuteScalar())
        End Using
    End Function


    ' Recalculate Totals when values change
    Private Sub dgv_CellValueChanged(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)

        If e.RowIndex < 0 OrElse e.ColumnIndex < 1 Then Exit Sub ' Ignore header row and serial column

        Dim columnTotal As Decimal = 0

        ' Loop through each row except the last totals row
        For i As Integer = 0 To dgv.Rows.Count - 2
            Dim cellValue As Object = dgv.Rows(i).Cells(e.ColumnIndex).Value
            If IsNumeric(cellValue) Then
                columnTotal += Convert.ToDecimal(cellValue)
            End If
        Next

        ' Update the total row for this column
        dgv.Rows(dgv.Rows.Count - 1).Cells(e.ColumnIndex).Value = Format(columnTotal, "0.00")

        If e.RowIndex >= 0 AndAlso dgv.Columns(e.ColumnIndex).Name.StartsWith("Item_") Then
            CalculateTotals()
        End If


    End Sub

    ' Calculate Totals
    Private Sub CalculateTotals()
        ' Reset all totals
        For Each row As DataGridViewRow In dgv.Rows
            If row.Cells("Total") IsNot Nothing Then
                row.Cells("Total").Value = 0D
            End If
        Next

        ' Sum row-wise
        For Each row As DataGridViewRow In dgv.Rows
            If row.Cells("CustomerID").Value IsNot Nothing Then
                Dim total As Decimal = 0D
                For Each col As DataGridViewColumn In dgv.Columns
                    If col.Name.StartsWith("Item_") Then
                        Dim value As Decimal = Convert.ToDecimal(row.Cells(col.Name).Value)
                        total += value
                    End If
                Next
                row.Cells("Total").Value = total.ToString("N2")
            End If
        Next

        ' Sum column-wise for the last row
        Dim totalRowIndex As Integer = dgv.Rows.Count - 1
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Name.StartsWith("Item_") OrElse col.Name = "Total" Then
                Dim colTotal As Decimal = 0D
                For Each row As DataGridViewRow In dgv.Rows
                    If row.Index <> totalRowIndex AndAlso row.Cells(col.Name).Value IsNot Nothing Then
                        colTotal += Convert.ToDecimal(row.Cells(col.Name).Value)
                    End If
                Next
                dgv.Rows(totalRowIndex).Cells(col.Name).Value = colTotal.ToString("N2")
            End If
        Next
    End Sub


End Class

