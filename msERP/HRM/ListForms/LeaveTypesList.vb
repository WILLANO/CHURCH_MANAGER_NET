Public Class LeaveTypesList

    Private Sub LeaveTypesList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub LeaveTypeList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.LeaveTypesTableAdapter.Fill(Me.MyDataset.LeaveTypes)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddLeaveTypesList()
        Call RefreshLeaveTypesList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.LeaveTypesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim LeaveTypeID As Integer = Me.LeaveTypesDataGridView.CurrentRow.Cells(0).Value
            Call EditLeaveTypesList(LeaveTypeID)
            Call RefreshLeaveTypesList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.LeaveTypesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim LeaveTypeID As Integer = Me.LeaveTypesDataGridView.CurrentRow.Cells(0).Value
            Call CloneLeaveTypesList(LeaveTypeID)
            Call RefreshLeaveTypesList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.LeaveTypesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim LeaveTypeID As Integer = Me.LeaveTypesDataGridView.CurrentRow.Cells(0).Value
            Call DeleteLeaveTypesList(LeaveTypeID)
            Call RefreshLeaveTypesList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub LeaveTypesBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.LeaveTypesBindingSource.EndEdit()
        Me.LeaveTypesTableAdapter.Update(Me.MyDataset.LeaveTypes)

    End Sub
End Class