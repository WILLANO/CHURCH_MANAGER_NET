Public Class AssignmentsList

    Dim dAssignmentID As Integer
    Dim dAssmntTypeID As Integer

    Private Sub AssignmentsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dAssmntTypeID = Me.AssignmentDataGridViewAssmntTypeID.DisplayIndex

        Me.AssignmentTypesTableAdapter.Fill(Me.MyDataset.AssignmentTypes)
        Me.AssignmentsTableAdapter.Fill(Me.MyDataset.Assignments)

    End Sub

    Private Sub AddBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBtn.Click

        Call AddAssignmentsList()

    End Sub

    Private Sub EditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditBtn.Click

        If Me.AssignmentsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim AssignmentID As Integer = Me.AssignmentsDataGridView.CurrentRow.Cells(0).Value
            Dim AssmntTypeID As Integer = Me.AssignmentsDataGridView.CurrentRow.Cells(dAssmntTypeID).Value

            Call EditAssignmentsList(AssignmentID, AssmntTypeID)

        End If
    End Sub

    Private Sub CloneBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneBtn.Click

        If Me.AssignmentsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim AssignmentID As Integer = Me.AssignmentsDataGridView.CurrentRow.Cells(0).Value
            Dim AssmntTypeID As Integer = Me.AssignmentsDataGridView.CurrentRow.Cells(dAssmntTypeID).Value

            Call CloneAssignmentsList(AssignmentID, AssmntTypeID)

        End If
    End Sub

    Private Sub DeleteBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBtn.Click

        If Me.AssignmentsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim AssignmentID As Integer = Me.AssignmentsDataGridView.CurrentRow.Cells(0).Value
            Dim AssmntTypeID As Integer = Me.AssignmentsDataGridView.CurrentRow.Cells(dAssmntTypeID).Value

            Call DeleteAssignmentsList(AssignmentID)

        End If
    End Sub
End Class