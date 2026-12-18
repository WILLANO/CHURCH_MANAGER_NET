Public Class TerminationList

    Dim dTerminationID As Integer
    Dim dEmployeeID As Integer

    Private Sub TerminationList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub TerminationList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.TerminationTableAdapter.Fill(Me.MyDataset.Termination)

        dTerminationID = Me.TerminationDataGridViewTerminationID.DisplayIndex
        dEmployeeID = Me.TerminationDataGridViewEmployeeID.DisplayIndex

        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.TerminationTableAdapter.Fill(Me.MyDataset.Termination)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddTerminationList()
        Call RefreshTerminationList()


    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.TerminationDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim TerminantionID As Integer = Me.TerminationDataGridView.CurrentRow.Cells(0).Value
            Dim EmployeeID As Integer = Me.TerminationDataGridView.CurrentRow.Cells(dEmployeeID).Value


            Call EditTerminationList(TerminantionID, EmployeeID)
            Call RefreshTerminationList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.TerminationDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim TerminantionID As Integer = Me.TerminationDataGridView.CurrentRow.Cells(0).Value
            Call CloneTerminationList(TerminantionID)
            Call RefreshTerminationList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.TerminationDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim TerminantionID As Integer = Me.TerminationDataGridView.CurrentRow.Cells(0).Value
            Call DeleteTerminationList(TerminantionID)
            Call RefreshTerminationList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub TerminationDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TerminationDataGridView.CellContentClick

    End Sub

    Private Sub TerminationDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles TerminationDataGridView.DataError

    End Sub
End Class