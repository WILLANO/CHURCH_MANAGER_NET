Public Class EmpFeesList

    Private Sub EmpFeesList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpFeesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary TableAdapters 

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpFees()
        Call RefreshEmpFeesList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpFeesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpFees(Me.EmpFeesDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpFeesList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpFeesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpFees(Me.EmpFeesDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpFeesList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpFeesDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpFees(Me.EmpFeesDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpFeesList()
        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub EmpFeesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFeesDataGridView.CellContentClick

    End Sub

    Private Sub EmpFeesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpFeesDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class