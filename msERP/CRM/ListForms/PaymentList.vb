Public Class PaymentList

    Dim dPayID As Integer
    Dim dCommID As Integer

    Private Sub PaymentList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()


    End Sub

    Private Sub PaymentList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dCommID = Me.PaymentDataGridCommissionID.DisplayIndex
        dPayID = Me.PaymentDataGridPaymentID.DisplayIndex


        Me.CommissionsTableAdapter.Fill(Me.MyDataset.Commissions)
        Me.PaymentTableAdapter.Fill(Me.MyDataset.Payment)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddPaymentList()
        Call RefreshPaymentList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.PaymentDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim PaymentID As Integer = Me.PaymentDataGridView.CurrentRow.Cells(dPayID).Value

            Call EditPaymentList(PaymentID)
            Call RefreshPaymentList()

        End If
    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.PaymentDataGridView.RowCount = 0 Then

            Call NoRecordMessage()
        Else
            Dim PaymentID As Integer = Me.PaymentDataGridView.CurrentRow.Cells(dPayID).Value

            Call ClonePaymentList(PaymentID)
            Call RefreshPaymentList()

        End If
    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.PaymentDataGridView.RowCount = 0 Then

            Call NoRecordMessage()
        Else
            Dim PaymentID As Integer = Me.PaymentDataGridView.CurrentRow.Cells(0).Value

            Call DeletePaymentList(PaymentID)
            Call RefreshPaymentList()

        End If
    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()

    End Sub


    Private Sub PaymentDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles PaymentDataGridView.DataError

        MainMDI.StatusLabel.Text = "Data is missing"

    End Sub
End Class