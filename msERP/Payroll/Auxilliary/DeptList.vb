Public Class DeptList

    Private Sub DeptList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DepartmentList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddDept()
        Call refreshDept()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.DepartmentDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Call EditDept(Me.DepartmentDataGridView.CurrentRow.Cells(0).Value)
            Call refreshDept()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.DepartmentDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Call DeleteDept(Me.DepartmentDataGridView.CurrentRow.Cells(0).Value)
            Call refreshDept()

        End If

    End Sub

    Private Sub DepartmentDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DepartmentDataGridView.CellContentClick

    End Sub

    Private Sub DepartmentDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DepartmentDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class