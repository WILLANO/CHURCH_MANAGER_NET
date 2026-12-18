Public Class ItemStock

    Dim dItemID As Integer = 0
    Dim dStock As Integer = 0
    Dim dStockInTransIn As Integer = 0
    Dim dStockInTransOut As Integer = 0

    Private Sub ItemStock_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dItemID = Me.ItemsDataGridItemID.DisplayIndex
        dStock = Me.ItemsDataGridStock.DisplayIndex
        dStockInTransIn = Me.ItemsDataGridStockInTransIn.DisplayIndex
        dStockInTransOut = Me.ItemsDataGridStockInTransOut.DisplayIndex

        'Me.StockBindingSource.Filter = "CompanyID =" & MyCompanyID
        Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
        Me.ValuationMethodTableAdapter.Fill(Me.MyDataSet.ValuationMethod)
        Me.ItemsBindingSource.Filter = "ItemTypeID = 2"
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)

    End Sub

    Private Sub ItemStock_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Call GetStockQuans()

    End Sub

    Public Sub GetStockQuans()

        'Get the No of rows
        Dim rowCount As Integer = Me.ItemsDataGridView.RowCount
        'Loop the Record in the Grid
        Dim i As Integer = 0
        Do While i < rowCount

            Dim itemID As Integer = 0

            Dim StockInHand As Double = 0.0
            Dim StockInTransIn As Double = 0.0
            Dim StockInTransOut As Double = 0.0

            itemID = Me.ItemsDataGridView(dItemID, i).Value
            'Sum the Stock Quantities from the Stock Table
            Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
            Dim StockRow As MainDataSet.StockRow
            Dim StockArray As Array = Me.MyDataSet.Stock.Select("ItemID = " & itemID) '& "And CompanyID =" & MyCompanyID)
            For Each StockRow In StockArray

                'Stock += StockRow.StockBal

                If StockRow.TransTypeID = 2 Or StockRow.TransTypeID = 6 Or StockRow.TransTypeID = 14 Or StockRow.TransTypeID = 16 Or StockRow.TransTypeID = 5 Then
                    If StockRow.StockStatus = 1 Then 'Stock in Hand
                        StockInHand += StockRow.StockBal
                    Else
                        StockInTransIn += StockRow.StockBal
                    End If
                End If

                If StockRow.TransTypeID = 1 Or StockRow.TransTypeID = 8 Or StockRow.TransTypeID = 3 Then
                    If StockRow.StockStatus = 3 Then 'Stock in Transit (Out)
                        StockInTransOut += StockRow.Quantity
                    End If
                End If

            Next

            Me.ItemsDataGridView(dStock, i).Value = StockInHand
            Me.ItemsDataGridView(dStockInTransIn, i).Value = StockInTransIn
            Me.ItemsDataGridView(dStockInTransOut, i).Value = StockInTransOut


            i += 1 'Move to the Next Item
        Loop
    End Sub

    Private Sub ItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellContentClick

    End Sub

    Private Sub ItemsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemsDataGridView.DataError

    End Sub
End Class