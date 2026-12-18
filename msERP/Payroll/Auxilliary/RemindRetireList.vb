Public Class RemindRetireList

    Private Sub RemindRetireList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub RemindRetireList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary TableAdapters 
        Me.RemindRetireTableAdapter.Fill(Me.MyDataSet.RemindRetire)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddReminder()
        Call RefreshReminderList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.RemindRetireDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.RemindRetireDataGridView.CurrentRow.Cells(0).Value
            Call EditReminder(MyID)
            Call RefreshReminderList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.RemindRetireDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.RemindRetireDataGridView.CurrentRow.Cells(0).Value
            Call CloneReminder(MyID)
            Call RefreshReminderList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.RemindRetireDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.RemindRetireDataGridView.CurrentRow.Cells(0).Value
            Call DeleteReminder(MyID)
            Call RefreshReminderList()

        End If

    End Sub

    Private Sub RemindRetireDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles RemindRetireDataGridView.CellContentClick

    End Sub

    Private Sub RemindRetireDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles RemindRetireDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub
End Class