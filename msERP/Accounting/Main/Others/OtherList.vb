Public Class OtherList

    Private Sub OtherList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub OtherList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.OtherBindingSource.Filter = "CompanyID =" & MyCompanyID
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)

        Me.OtherDataGridView.Focus()

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddOther()
        Call RefreshOtherList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.OtherDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.OtherDataGridView.CurrentRow.Cells(0).Value

            Call EditOther(MyID)
            Call RefreshOtherList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.OtherDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.OtherDataGridView.CurrentRow.Cells(0).Value

            Call CloneOther(MyID)
            Call RefreshOtherList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.OtherDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.OtherDataGridView.CurrentRow.Cells(0).Value

            Call DeleteOther(MyID)
            Call RefreshOtherList()

        End If

    End Sub

    Private Sub OtherDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles OtherDataGridView.CellDoubleClick

        If Me.OtherDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.OtherDataGridView.CurrentRow.Cells(0).Value

            Call EditOther(MyID)
            Call RefreshOtherList()

        End If

    End Sub

    Private Sub OtherDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles OtherDataGridView.DataError

    End Sub

End Class