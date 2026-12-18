Public Class EmpMedicalList

    Private Sub EmpMedicalList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpMedicalList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary TableAdapters 
        Me.EmpMedicalTableAdapter.Fill(Me.MyDataSet.EmpMedical)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpMedical()
        Call RefreshEmpMedicalList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpMedicalDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpMedical(Me.EmpMedicalDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpMedicalList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpMedicalDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpMedical(Me.EmpMedicalDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpMedicalList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpMedicalDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpMedical(Me.EmpMedicalDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpMedicalList()
        End If

    End Sub

    Private Sub EmpMedicalDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpMedicalDataGridView.CellContentClick

    End Sub

    Private Sub EmpMedicalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpMedicalDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class