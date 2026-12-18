Public Class DepartmentList

    Private Sub DepartmentList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DepartmentList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DepartmentBindingSource.Filter = "CompanyID =" & MyCompanyID
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddDepartment()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.DepartmentDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.DepartmentDataGridView.CurrentRow.Cells(0).Value

            Call EditDepartment(MyID)
            Call RefreshDepartmentList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.DepartmentDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.DepartmentDataGridView.CurrentRow.Cells(0).Value

            Call CloneDepartment(MyID)
            Call RefreshDepartmentList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.DepartmentDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.DepartmentDataGridView.CurrentRow.Cells(0).Value

            Call DeleteDepartment(MyID)
            Call RefreshDepartmentList()

        End If

    End Sub

    Private Sub DepartmentDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DepartmentDataGridView.CellContentClick

        If Me.DepartmentDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.DepartmentDataGridView.CurrentRow.Cells(0).Value

            Call EditDepartment(MyID)
            Call RefreshDepartmentList()

        End If

    End Sub

    Private Sub DepartmentDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DepartmentDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class