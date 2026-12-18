Public Class EmpHousingList

    Private Sub EmpHousingList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpHousingList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary TableAdapters 

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpHousing()
        Call RefreshEmpHousingList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHousingDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpHousing(Me.EmpHousingDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHousingList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHousingDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpHousing(Me.EmpHousingDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHousingList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpHousingDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpHousing(Me.EmpHousingDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpHousingList()
        End If

    End Sub

    Private Sub EmpHousingDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHousingDataGridView.CellContentClick

    End Sub

    Private Sub EmpHousingDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpHousingDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub
End Class