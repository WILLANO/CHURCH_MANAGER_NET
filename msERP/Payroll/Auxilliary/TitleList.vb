Public Class TitleList

    Private Sub TitleList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub TitleList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddTitle()
        Call RefreshTitleList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.TitleDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call EditTitle(Me.TitleDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshTitleList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.TitleDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call DeleteTitle(Me.TitleDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshTitleList()

        End If

    End Sub

    Private Sub TitleDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TitleDataGridView.CellContentClick

    End Sub

    Private Sub TitleDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles TitleDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class