Public Class AssignmentsControlList

    Dim dEmpID As Integer
    Dim dAssmntID As Integer

    Private Sub AssignmentsControlList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.AssignmentsControlTableAdapter.Fill(Me.MyDataset.AssignmentsControl)

        Me.AssignmentsTableAdapter.Fill(Me.MyDataset.Assignments)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

    End Sub

    Private Sub Closebtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Closebtn.Click
        Me.Close()
    End Sub

    Private Sub EditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditBtn.Click

        If Me.AssignmentsControlDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim AssignmentsControlID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(0).Value

            Dim EmpID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(dEmpID).Value
            Dim AssmntID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(dAssmntID).Value

            Call EditAssignmentsControlList(AssignmentsControlID, EmpID, AssmntID)
            Call RefreshEquipmentsList()

        End If
    End Sub

    Private Sub AddBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBtn.Click
        Call AddAssignmentscontrolList()
        Call RefreshAssignmentsControlList()
    End Sub

    Private Sub CloneBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneBtn.Click

        If Me.AssignmentsControlDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim AssignmentsControlID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(0).Value
            Dim EmpID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(dEmpID).Value
            Dim AssmntID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(dAssmntID).Value

            Call CloneAssignmentsControlList(AssignmentsControlID, EmpID, AssmntID)
            Call RefreshEquipmentsList()

        End If
    End Sub

    Private Sub DeleteBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBtn.Click

        If Me.AssignmentsControlDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim AssignmentsControlID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(0).Value
            Dim EmpID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(dEmpID).Value
            Dim AssmntID As Integer = Me.AssignmentsControlDataGridView.CurrentRow.Cells(dAssmntID).Value

            Call DeleteAssignmentsControlList(AssignmentsControlID)
            Call RefreshEquipmentsList()

        End If
    End Sub

End Class