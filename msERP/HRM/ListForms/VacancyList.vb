Public Class VacancyList

    Dim dVacancyID As Integer = 0
    Dim dDepartmentID As Integer = 0
    Dim dBranchID As Integer = 0

    Private Sub VacancyList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub VacancyList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dVacancyID = Me.VacancyDataGridViewVacancyID.DisplayIndex
        dDepartmentID = Me.VacancyDataGridDeptID.DisplayIndex
        dBranchID = Me.VacancyDataGridViewBranchID.DisplayIndex

        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.VacancyTableAdapter.Fill(Me.MyDataset.Vacancy)


    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddVacancyList()
        Call RefreshVacancyList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.VacancyDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim VacancyID As Integer = Me.VacancyDataGridView.CurrentRow.Cells(0).Value
            Dim DeptID As Integer = Me.VacancyDataGridView.CurrentRow.Cells(dDepartmentID).Value
            Dim BranchID As Integer = Me.VacancyDataGridView.CurrentRow.Cells(dBranchID).Value

            Call EditVacancyList(VacancyID, BranchID, DeptID)
            Call RefreshVacancyList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.VacancyDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim VacancyID As Integer = Me.VacancyDataGridView.CurrentRow.Cells(0).Value
            Dim DeptID As Integer = Me.VacancyDataGridView.CurrentRow.Cells(dDepartmentID).Value
            Dim BranchID As Integer = Me.VacancyDataGridView.CurrentRow.Cells(dBranchID).Value

            Call CloneVacancyList(VacancyID, BranchID, DeptID)
            Call RefreshVacancyList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.VacancyDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim VacancyID As Integer = Me.VacancyDataGridView.CurrentRow.Cells(0).Value
            Call DeleteVacancyList(VacancyID)
            Call RefreshVacancyList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub VacancyBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.VacancyBindingSource.EndEdit()
        Me.VacancyTableAdapter.Update(Me.MyDataset.Vacancy)

    End Sub

    Private Sub VacancyBindingNavigatorSaveItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.VacancyBindingSource.EndEdit()
        Me.VacancyTableAdapter.Update(Me.MyDataset.Vacancy)

    End Sub

    Private Sub VacancyDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub VacancyDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub

    Private Sub VacancyBindingNavigatorSaveItem_Click_2(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.VacancyBindingSource.EndEdit()
        Me.VacancyTableAdapter.Update(Me.MyDataset.Vacancy)

    End Sub
End Class