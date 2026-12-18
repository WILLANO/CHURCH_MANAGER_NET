Public Class LeaveAppList

    Dim myLeaveAppID As Integer

    Dim dEmpID As Integer
    Dim dLTypeID As Integer
    Dim dLeaveAppStatusID As Integer


    Private Sub LeaveAppList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.LeaveAppStatusTableAdapter.Fill(Me.MyDataset.LeaveAppStatus)
        Me.LeaveTypesTableAdapter.Fill(Me.MyDataset.LeaveTypes)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)

        myLeaveAppID = Me.LeaveAppDataGridViewLeaveAppID.DisplayIndex
        dEmpID = Me.LeaveAppDataGridViewEmpID.DisplayIndex
        dLTypeID = Me.LeaveAppDataGridViewLTypeID.DisplayIndex
        dLeaveAppStatusID = Me.LeaveAppDataGridViewLeaveAppStatusID.DisplayIndex

    End Sub

    Private Sub AddBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBtn.Click

        Call AddLeaveAppList()
        Call RefreshLeaveAppList()

    End Sub

    Private Sub EditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditBtn.Click

        If Me.LeaveAppDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim LeaveAppID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(0).Value
            Dim EmpID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(dEmpID).Value
            Dim LTypeID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(dLTypeID).Value

            Call EditLeaveAppList(LeaveAppID, EmpID, LTypeID)
            Call RefreshLeaveAppList()
        End If

    End Sub

    Private Sub CloneBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneBtn.Click

        If Me.LeaveAppDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim LeaveAppID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(0).Value
            Dim EmpID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(dEmpID).Value
            Dim LTypeID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(dLTypeID).Value

            Call CloneLeaveAppList(LeaveAppID, EmpID, LTypeID)
            Call RefreshLeaveAppList()
        End If

    End Sub

    Private Sub DeleteBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBtn.Click

        If Me.LeaveAppDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim LeaveAppID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(0).Value
            Dim EmpID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(dEmpID).Value
            Dim LTypeID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(dLTypeID).Value

            Call DeleteLeaveAppList(LeaveAppID)
            Call RefreshLeaveAppList()
        End If

    End Sub

    Private Sub PendingRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PendingRadioButton.CheckedChanged

        If Me.PendingRadioButton.Checked Then
            Me.LeaveAppBindingSource.Filter = "LeaveAppStatusID = 1"
            Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        End If

    End Sub

    Private Sub AwardedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AwardedRadioButton.CheckedChanged

        If Me.AwardedRadioButton.Checked Then
            Me.LeaveAppBindingSource.Filter = "LeaveAppStatusID = 2"
            Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)
        End If

    End Sub

    Private Sub RejectedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RejectedRadioButton.CheckedChanged

        If Me.RejectedRadioButton.Checked Then
            Me.LeaveAppBindingSource.Filter = "LeaveAppStatusID = 3"
            Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)
        End If

    End Sub

    Private Sub AllRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AllRadioButton.CheckedChanged

        If Me.AllRadioButton.Checked Then
            Me.LeaveAppBindingSource.RemoveFilter()
            Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)
        End If

    End Sub

    Private Sub AwardLeaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AwardLeaveBtn.Click

        If Me.LeaveAppDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim myID As Integer = Me.LeaveAppDataGridView.CurrentRow.Cells(myLeaveAppID).Value
            Dim myRow As MainDataset.LeaveAppRow

            myRow = Me.MyDataset.LeaveApp.FindByLeaveAppID(myID)

            If myRow Is Nothing Then

            Else
                myRow.BeginEdit()
                myRow.LeaveAppStatusID = 2
                myRow.EndEdit()

                Me.LeaveAppTableAdapter.Update(Me.MyDataset)
                Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)
            End If

        End If

    End Sub

    Private Sub LeaveTypesButton_Click(sender As System.Object, e As System.EventArgs) Handles LeaveTypesButton.Click


    End Sub

    Private Sub LeaveAppDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles LeaveAppDataGridView.CellContentClick

    End Sub

    Private Sub LeaveAppDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles LeaveAppDataGridView.DataError

    End Sub

End Class