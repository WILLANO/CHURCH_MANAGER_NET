
Public Class TaxList

    Private Sub TaxList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub TaxList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddTax()
        Call RefreshTaxList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.TaxCodeDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.TaxCodeDataGridView.CurrentRow.Cells(0).Value

            Call EditTax(MyID)
            Call RefreshTaxList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.TaxCodeDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.TaxCodeDataGridView.CurrentRow.Cells(0).Value

            Call CloneTax(MyID)
            Call RefreshTaxList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.TaxCodeDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.TaxCodeDataGridView.CurrentRow.Cells(0).Value

            Call DeleteTax(MyID)
            Call RefreshTaxList()

        End If

    End Sub

    Private Sub TaxCodeDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TaxCodeDataGridView.CellContentClick

    End Sub

    Private Sub TaxCodeDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles TaxCodeDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class