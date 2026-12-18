Public Class EmpFurnitureList

    Private Sub EmpFurnitureList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpFurnitureList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary TableAdapters 
        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpFurniture()
        Call RefreshEmpFurnitureList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpFurnitureDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpFurniture(Me.EmpFurnitureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpFurnitureList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpFurnitureDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpFurniture(Me.EmpFurnitureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpFurnitureList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpFurnitureDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpFurniture(Me.EmpFurnitureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpFurnitureList()
        End If

    End Sub

    Private Sub EmpFurnitureDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFurnitureDataGridView.CellContentClick

    End Sub

    Private Sub EmpFurnitureDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpFurnitureDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class