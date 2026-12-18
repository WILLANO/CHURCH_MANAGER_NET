Public Class EmpPensionList

    Private Sub EmpPensionList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpPensionList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary TableAdapters 
        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpPension()
        Call RefreshEmpPensionList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.EmpPensionDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call EditEmpPension(Me.EmpPensionDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpPensionList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.EmpPensionDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call CloneEmpPension(Me.EmpPensionDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpPensionList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.EmpPensionDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call DeleteEmpPension(Me.EmpPensionDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpPensionList()

        End If

    End Sub

    Private Sub EmpPensionDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPensionDataGridView.CellContentClick

    End Sub

    Private Sub EmpPensionDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpPensionDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class