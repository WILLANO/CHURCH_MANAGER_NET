Public Class EmpHELBList

    Private Sub EmpHELBList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpHELBList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary TableAdapters 

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpHELB()
        Call RefreshEmpHELBList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHELBDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpHELB(Me.EmpHELBDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHELBList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHELBDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpHELB(Me.EmpHELBDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHELBList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHELBDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Call DeleteEmpHELB(Me.EmpHELBDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHELBList()

        End If

    End Sub

    Private Sub EmpHELBDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHELBDataGridView.CellContentClick

    End Sub

    Private Sub EmpHELBDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpHELBDataGridView.DataError
        MainMDI.StatusLabel.Text = " "
    End Sub

End Class