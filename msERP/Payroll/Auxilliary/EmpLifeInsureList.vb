Public Class EmpLifeInsureList
    Private Sub EmpLifeInsureList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpLifeInsureList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary TableAdapters 
        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpLifeInsure()
        Call RefreshEmpLifeInsureList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call EditEmpLifeInsure(Me.EmpLifeInsureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpLifeInsureList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call CloneEmpLifeInsure(Me.EmpLifeInsureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpLifeInsureList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call DeleteEmpLifeInsure(Me.EmpLifeInsureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpLifeInsureList()

        End If

    End Sub

    Private Sub EmpLifeInsureDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLifeInsureDataGridView.CellContentClick

    End Sub

    Private Sub EmpLifeInsureDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpLifeInsureDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class