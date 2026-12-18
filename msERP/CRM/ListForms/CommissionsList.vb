Public Class CommissionsList

    Dim dCommID As Integer
    Dim dStatID As Integer
    Dim dSalID As Integer




    Private Sub CommissionsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub


    Private Sub CommissionsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dSalID = Me.CommissionsDataGridSalesID.DisplayIndex

        Me.SalesStatusTableAdapter.Fill(Me.MyDataset.SalesStatus)
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)
        Me.CommissionsTableAdapter.Fill(Me.MyDataset.Commissions)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddCommissionsList()
        Call RefreshCommissionsList()


    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click
        If Me.CommissionsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim CommissionID As Integer = Me.CommissionsDataGridView.CurrentRow.Cells(dCommID).Value
            Dim SalesID As Integer = Me.CommissionsDataGridView.CurrentRow.Cells(dSalID).Value

            Call EditCommissionsList(CommissionID, SalesID)
            Call RefreshCommissionsList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click
        If Me.CommissionsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim CommissionID As Integer = Me.CommissionsDataGridView.CurrentRow.Cells(dCommID).Value
            Dim SalesID As Integer = Me.CommissionsDataGridView.CurrentRow.Cells(dSalID).Value

            Call CloneCommissionsList(CommissionID, SalesID)
            Call RefreshCommissionsList()

        End If
    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click
        If Me.CommissionsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim CommissionID As Integer = Me.CommissionsDataGridView.CurrentRow.Cells(0).Value

            Call DeleteCommissionsList(CommissionID)
            Call RefreshCommissionsList()

        End If
    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()

    End Sub

    Private Sub CommissionsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles CommissionsDataGridView.CellContentClick

    End Sub

    Private Sub CommissionsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles CommissionsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Some data Missing"
    End Sub
End Class