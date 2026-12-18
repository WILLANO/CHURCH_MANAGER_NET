Public Class EmpOwnerOccupiedList

    Private Sub EmpOwnerOccupiedList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpOwnerOccupiedList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        ' Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        'load the necessary TableAdapters 
        Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpOwnerOccupied()
        Call RefreshEmpOwnerOccupiedList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpOwnerOccupied(Me.EmpOwnerOccupiedDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpOwnerOccupiedList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpOwnerOccupied(Me.EmpOwnerOccupiedDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpOwnerOccupiedList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpOwnerOccupied(Me.EmpOwnerOccupiedDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpOwnerOccupiedList()
        End If

    End Sub

    Private Sub EmpOwnerOccupiedDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpOwnerOccupiedDataGridView.CellContentClick

    End Sub

    Private Sub EmpOwnerOccupiedDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpOwnerOccupiedDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class