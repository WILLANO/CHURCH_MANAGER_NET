Public Class LeaveList

    Dim dLeaveID As Integer


    Private Sub LeaveList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.LeaveAppTableAdapter.Fill(Me.MyDataSet.LeaveApp)
        Me.LeaveTableAdapter.Fill(Me.MyDataSet.Leave)
        dLeaveID = Me.dgvLeaveID.DisplayIndex
    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click
        Call AddLeave()
        Call RefreshLeaveList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.LeaveDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim LeaveID As Integer = Me.LeaveDataGridView.CurrentRow.Cells(0).Value

            Call EditLeave(LeaveID)
            Call RefreshLeaveList()

        End If
    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.LeaveDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim LeaveID As Integer = Me.LeaveDataGridView.CurrentRow.Cells(0).Value

            Call CloneLeave(LeaveID)
            Call RefreshLeaveList()
        End If

    End Sub

    Private Sub CanButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CanButton.Click

        If Me.LeaveDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim LeaveID As Integer = Me.LeaveDataGridView.CurrentRow.Cells(0).Value

            Call DeleteLeave(LeaveID)
            Call RefreshLeaveList()
        End If


    End Sub

    Private Sub LeaveDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles LeaveDataGridView.CellContentClick

    End Sub

    Private Sub LeaveDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles LeaveDataGridView.DataError

    End Sub
End Class