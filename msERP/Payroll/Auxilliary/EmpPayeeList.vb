Public Class EmpPayeeList

    Dim dPayeeID As Integer

    Private Sub EmpPayeeList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpPayeeList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dPayeeID = Me.EmpPayeeDataGridEmpPayeeID.DisplayIndex

        Me.EmpPayeeBindingSource.Filter = "isPayee = True"
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpPayee()
        Call RefreshEmpPayeeList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpPayeeDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call EditEmpPayee(Me.EmpPayeeDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpPayeeList()
        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpPayeeDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call CloneEmpPayee(Me.EmpPayeeDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpPayeeList()
        End If

    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpPayeeDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call PrintEmpPayee(Me.EmpPayeeDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpPayeeList()
        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpPayeeDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Call DeleteEmpPayee(Me.EmpPayeeDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpPayeeList()
        End If

    End Sub

    Private Sub EmpPayeeDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPayeeDataGridView.CellContentClick

    End Sub

    Private Sub EmpPayeeDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPayeeDataGridView.CellEnter

        Dim MyID As Integer = Me.EmpPayeeDataGridView.CurrentRow.Cells(dPayeeID).Value

        Select Case MyID

            Case 13, 14, 15, 16 '13:PAYE; 14:HELB; 15:NHIF; 16:NSSF
                Me.DeleteButton.Enabled = False
            Case Else
                Me.DeleteButton.Enabled = True
        End Select

    End Sub

    Private Sub EmpPayeeDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpPayeeDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class