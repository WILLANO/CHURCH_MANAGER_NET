Public Class EmpCarList

    Private Sub EmpCarList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"
    End Sub



    Private Sub EmpCarList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary TableAdapters 
        Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpCar()
        Call RefreshEmpCarList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpCarDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpCar(Me.EmpCarDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpCarList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpCarDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpCar(Me.EmpCarDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpCarList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpCarDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpCar(Me.EmpCarDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpCarList()
        End If

    End Sub

    Private Sub EmpCarDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpCarDataGridView.CellContentClick

    End Sub

    Private Sub EmpCarDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpCarDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub SplitContainer1_SplitterMoved(ByVal sender As System.Object, ByVal e As System.Windows.Forms.SplitterEventArgs) Handles SplitContainer1.SplitterMoved

    End Sub
End Class