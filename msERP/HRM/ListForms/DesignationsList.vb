Public Class DesignationsList

    Private Sub DesignationssList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DesignationsTableAdapter.Fill(Me.MyDataset.Designations)

    End Sub

    Private Sub CloneBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneBtn.Click

        If Me.DesignationsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim DesignationID As Integer = Me.DesignationsDataGridView.CurrentRow.Cells(0).Value

            Call CloneDesignationsList(DesignationID)
            Call RefreshDesignationsList()

        End If

    End Sub

    Private Sub DeleteBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBtn.Click

        If Me.DesignationsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim DesignationID As Integer = Me.DesignationsDataGridView.CurrentRow.Cells(0).Value

            Call DeleteDesignationsList(DesignationID)
            Call RefreshDesignationsList()

        End If
    End Sub

    Private Sub EditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditBtn.Click

        If Me.DesignationsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim DesignationID As Integer = Me.DesignationsDataGridView.CurrentRow.Cells(0).Value

            Call EditDesignationsList(DesignationID)
            Call RefreshDesignationsList()

        End If
    End Sub

    Private Sub AddBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBtn.Click
        Call AddDesignationsList()
        Call RefreshDesignationsList()
    End Sub
End Class