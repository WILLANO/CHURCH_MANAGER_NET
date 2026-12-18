'**** This section contains code for the ListForm ****
'**** Code for List Form ****
Public Class ScheduleList

    Private Sub ScheduleList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub ScheduleList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load tas
        Me.FrequencyTableAdapter.Fill(Me.MyDataSet.Frequency)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.SchedulerTableAdapter.Fill(Me.MyDataSet.Scheduler)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Dim result As DialogResult
        Dim frm As New SchSelect
        result = frm.ShowDialog
        If result = Windows.Forms.DialogResult.OK Then
            Call AddScheduler()
            Call RefreshSchedulerList()
        End If


    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.SchedulerDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.SchedulerDataGridView.CurrentRow.Cells(0).Value

            Call EditScheduler(MyID)
            Call RefreshSchedulerList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.SchedulerDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.SchedulerDataGridView.CurrentRow.Cells(0).Value

            Call CloneScheduler(MyID)
            Call RefreshSchedulerList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.SchedulerDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.SchedulerDataGridView.CurrentRow.Cells(0).Value

            Call DeleteScheduler(MyID)
            Call RefreshSchedulerList()

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        Dim memTrans As Array = _
Me.MyDataSet.Scheduler.Select("RemindB4 = True") ' AND Ends > " & DateTime.Now)

        'If memTrans(0) <> "" Then

        'put them in array or rows
        Dim memTran As MainDataSet.SchedulerRow

        Dim msg As String = ""
        'loop them in a 
        For Each memTran In memTrans

            Dim called As String = memTran.sName
            Dim started As String = memTran.Starts
            Dim ending As String = memTran.Ends

            'display the data returned
            msg += vbCrLf & "Called : " & called & vbCrLf & _
            "Starts : " & started & vbCrLf & _
            "Ends   : " & ending & vbCrLf

        Next
        MessageBox.Show("There are transactions to be entered: " & msg, "Memorised Transactions")

        'Else
        'MessageBox.Show("Has nothing")
        'End If

    End Sub

    Private Sub SchedulerDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles SchedulerDataGridView.CellContentClick

    End Sub

    Private Sub SchedulerDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles SchedulerDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing!"
    End Sub

End Class
