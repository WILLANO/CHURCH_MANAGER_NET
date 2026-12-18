Public Class EmpEducInsureList

 
    Private Sub EmpEducInsureList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub EmpEducInsureList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary TableAdapters 

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        ' Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)


    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpEducInsure()
        Call RefreshEmpEducInsureList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.EmpEducInsureDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call EditEmpEducInsure(Me.EmpEducInsureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpEducInsureList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.EmpEducInsureDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call CloneEmpEducInsure(Me.EmpEducInsureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpEducInsureList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.EmpEducInsureDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call DeleteEmpEducInsure(Me.EmpEducInsureDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpEducInsureList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub EmpEducInsureDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpEducInsureDataGridView.CellContentClick

    End Sub

    Private Sub EmpEducInsureDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpEducInsureDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class