Public Class EmpLoanList

    Private Sub EmpLoanList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpLoanList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary TableAdapters 
        Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpLoan()
        Call RefreshEmpLoanList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpLoanDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpLoan(Me.EmpLoanDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpLoanList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpLoanDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpLoan(Me.EmpLoanDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpLoanList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpLoanDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpLoan(Me.EmpLoanDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpLoanList()
        End If

    End Sub

    Private Sub EmpLoanDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLoanDataGridView.CellContentClick

    End Sub

    Private Sub EmpLoanDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpLoanDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub
End Class