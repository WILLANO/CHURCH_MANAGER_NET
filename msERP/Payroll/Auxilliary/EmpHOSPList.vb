Public Class EmpHOSPList

    Private Sub EmpHOSPList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpHOSPList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        Me.EmpPayeeTableAdapter.Fill(Me.EmpHOSPDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.EmpHOSPDataSet.Employee)
        Me.EmpHOSPTableAdapter.Fill(Me.EmpHOSPDataSet.EmpHOSP)

        'load the necessary TableAdapters 
        Me.EmpHOSPTableAdapter.Fill(Me.EmpHOSPDataSet.EmpHOSP)
        Me.EmployeeTableAdapter.Fill(Me.EmpHOSPDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpHOSP()
        Call RefreshEmpHOSPList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHOSPDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpHOSP(Me.EmpHOSPDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHOSPList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHOSPDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpHOSP(Me.EmpHOSPDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHOSPList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHOSPDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpHOSP(Me.EmpHOSPDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHOSPList()
        End If

    End Sub

    Private Sub EmpHOSPDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHOSPDataGridView.CellContentClick

    End Sub

    Private Sub EmpHOSPDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpHOSPDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class