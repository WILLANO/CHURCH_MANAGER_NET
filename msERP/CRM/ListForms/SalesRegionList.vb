Public Class SalesRegionList

    Private Sub SalesRegionList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub SalesRegionList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
        Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddSalesRegionList()
        Call RefreshSalesRegionList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.SalesRegionDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim RegionsID As Integer = Me.SalesRegionDataGridView.CurrentRow.Cells(0).Value

            Call EditSalesRegionList(RegionsID)
            Call RefreshSalesRegionList()


        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.SalesRegionDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim RegionsID As Integer = Me.SalesRegionDataGridView.CurrentRow.Cells(0).Value

            Call CloneSalesRegionList(RegionsID)
            Call RefreshSalesRegionList()


        End If
    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.SalesRegionDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim RegionsID As Integer = Me.SalesRegionDataGridView.CurrentRow.Cells(0).Value

            Call DeleteSalesRegionList(RegionsID)
            Call RefreshSalesRegionList()


        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()

    End Sub


    Private Sub SalesRegionDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles SalesRegionDataGridView.DataError

        MainMDI.StatusLabel.Text = " Data Missing"

    End Sub

End Class