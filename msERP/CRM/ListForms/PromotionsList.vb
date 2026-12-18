Public Class PromotionsList
    Dim dRegionID As Integer
    Dim dProductID As Integer
    Dim dPromoID As Integer



    Private Sub PromotionsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub PromotionsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dRegionID = Me.PromotionsDataGridRegionsID.DisplayIndex
        dProductID = Me.PromotionsDataGridProductID.DisplayIndex
        dPromoID = Me.PromotionsDataGridPromotionID.DisplayIndex

        Me.ProductTableAdapter.Fill(Me.MyDataset.Product)
        Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)
        Me.PromotionsTableAdapter.Fill(Me.MyDataset.Promotions)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddPromotionsList()
        Call RefreshPromotionsList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.PromotionsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim PromotionsID As Integer = Me.PromotionsDataGridView.CurrentRow.Cells(dPromoID).Value
            Dim RegionsID As Integer = Me.PromotionsDataGridView.CurrentRow.Cells(dRegionID).Value
            Dim ProductID As Integer = Me.PromotionsDataGridView.CurrentRow.Cells(dProductID).Value

            Call EditPromotionsList(PromotionsID, RegionsID, ProductID)
            Call RefreshPromotionsList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.PromotionsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else
            Dim PromotionsID As Integer = Me.PromotionsDataGridView.CurrentRow.Cells(dPromoID).Value
            Dim RegionsID As Integer = Me.PromotionsDataGridView.CurrentRow.Cells(dRegionID).Value
            Dim ProductID As Integer = Me.PromotionsDataGridView.CurrentRow.Cells(dProductID).Value

            Call ClonePromotionsList(PromotionsID, RegionsID, ProductID)
            Call RefreshPromotionsList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.PromotionsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim PromotionsID As Integer = Me.PromotionsDataGridView.CurrentRow.Cells(0).Value

            Call DeletePromotionslist(PromotionsID)
            Call RefreshPromotionsList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub


    Private Sub PromotionsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles PromotionsDataGridView.DataError

        MainMDI.StatusLabel.Text = "Data Missing"

    End Sub
End Class