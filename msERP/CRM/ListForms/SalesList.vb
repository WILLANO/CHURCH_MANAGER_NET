Public Class SalesList

    Dim dSalesID As Integer
    Dim dSalPersonID As Integer
    Dim dCustomerID As Integer
    Dim dRegionID As Integer
    Dim dStatusID As Integer






    Private Sub SalesList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub SalesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dSalesID = Me.SalesDataGridSalesID.DisplayIndex
        dSalPersonID = Me.SalesDataGridSalesPersonID.DisplayIndex
        dCustomerID = Me.SalesDataGridCustomerID.DisplayIndex
        dRegionID = Me.SalesDataGridRegionID.DisplayIndex

        Me.SalesStatusTableAdapter.Fill(Me.MyDataset.SalesStatus)
        Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)
        Me.CustomerTableAdapter.Fill(Me.MyDataset.Customer)
        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddSalesList()
        Call RefreshSalesList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.SalesDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dSalesID).Value
            Dim SalesPersonID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dSalPersonID).Value
            Dim CustomerID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim RegionsID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dRegionID).Value

            Call EditSalesList(SalesID, SalesPersonID, CustomerID, RegionsID)
            Call RefreshSalesList()


        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.SalesDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dSalesID).Value
            Dim SalesPersonID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dSalPersonID).Value
            Dim CustomerID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim RegionsID As Integer = Me.SalesDataGridView.CurrentRow.Cells(dRegionID).Value

            Call CloneSalesList(SalesID, SalesPersonID, CustomerID, RegionsID)
            Call RefreshSalesList()



        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.SalesDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesID As Integer = Me.SalesDataGridView.CurrentRow.Cells(0).Value

            Call DeleteSalesList(SalesID)
            Call RefreshSalesList()


        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()

    End Sub

    Private Sub SalesDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SalesDataGridView.CellEnter

    End Sub


    Private Sub SalesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles SalesDataGridView.DataError

        MainMDI.StatusLabel.Text = "Data Missing"

    End Sub

    Private Sub ProspectsRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProspectsRadioButton.CheckedChanged

        Me.SalesBindingSource.Filter = "SalesStatusID = 1"
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

    End Sub

    Private Sub ConfirmedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConfirmedRadioButton.CheckedChanged

        Me.SalesBindingSource.Filter = "SalesStatusID = 2"
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

    End Sub

    Private Sub BothRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BothRadioButton.CheckedChanged

        Me.SalesBindingSource.RemoveFilter()
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

    End Sub

    Private Sub SalesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SalesDataGridView.CellContentClick

    End Sub
End Class