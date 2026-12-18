Public Class BranchesList

    Dim dBranchID As Integer = 0

    Private Sub BranchesList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub BranchesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)

        dBranchID = Me.BranchesDataGridviewBranchID.DisplayIndex


    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddBranchesList()
        Call RefreshBranchesList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.BranchesDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim BranchID As Integer = Me.BranchesDataGridView.CurrentRow.Cells(0).Value

            Call EditBranchesList(BranchID)
            Call RefreshBranchesList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.BranchesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim BranchID As Integer = Me.BranchesDataGridView.CurrentRow.Cells(0).Value
            Call CloneBranchesList(BranchID)
            Call RefreshBranchesList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.BranchesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim BranchID As Integer = Me.BranchesDataGridView.CurrentRow.Cells(0).Value
            Call DeleteBranchesList(BranchID)
            Call RefreshBranchesList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub
End Class