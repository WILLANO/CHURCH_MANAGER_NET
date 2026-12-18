Public Class EmpLumpsumList

    Private Sub EmpLumpsumList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpLumpsumTableAdapter.Fill(Me.MyDataSet.EmpLumpsum)

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpLumpsumTableAdapter.Fill(Me.MyDataSet.EmpLumpsum)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpLumpsum()
        Call RefreshEmpLumpsumList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpLumpsumDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim MyID As Integer = Me.EmpLumpsumDataGridView.CurrentRow.Cells(0).Value
            Call EditEmpLumpsum(MyID)
            Call RefreshEmpLumpsumList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpLumpsumDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim MyID As Integer = Me.EmpLumpsumDataGridView.CurrentRow.Cells(0).Value
            Call CloneEmpLumpsum(MyID)
            Call RefreshEmpLumpsumList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpLumpsumDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim MyID As Integer = Me.EmpLumpsumDataGridView.CurrentRow.Cells(0).Value
            Call DeleteEmpLumpsum(MyID)
            Call RefreshEmpLumpsumList()

        End If

    End Sub

    Private Sub EmpLumpsumDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLumpsumDataGridView.CellContentClick

    End Sub

    Private Sub EmpLumpsumDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpLumpsumDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class