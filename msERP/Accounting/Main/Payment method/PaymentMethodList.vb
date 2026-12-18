
Public Class PaymentMethodList

    Private Sub PaymentMethodList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub PaymentMethodList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddPymtMethod()
        Call RefreshPymtMethodList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.PymtMethodDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PymtMethodDataGridView.CurrentRow.Cells(0).Value

            Call EditPymtMethod(MyID)
            Call RefreshPymtMethodList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.PymtMethodDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PymtMethodDataGridView.CurrentRow.Cells(0).Value

            Call ClonePymtMethod(MyID)
            Call RefreshPymtMethodList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.PymtMethodDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PymtMethodDataGridView.CurrentRow.Cells(0).Value

            Call DeletePymtMethod(MyID)
            Call RefreshPymtMethodList()

        End If

    End Sub

    Private Sub PymtMethodDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles PymtMethodDataGridView.CellContentClick

    End Sub

    Private Sub PymtMethodDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles PymtMethodDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class