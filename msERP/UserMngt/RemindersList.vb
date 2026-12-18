Public Class RemindersList

    Dim dDismiss As Integer = 0
    Dim dDismissApp As Integer = 0
    Dim dRemID As Integer = 0

    Private Sub RemindersList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dDismiss = Me.RemindersDataGridDismiss.DisplayIndex
        dDismissApp = Me.RemindersDataGridDismissApplied.DisplayIndex
        dRemID = Me.RemindersDataGridReminderID.DisplayIndex

        ' Me.ReminderActionsTableAdapter.Fill(Me.MyDataSet.ReminderActions)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.RemindersTableAdapter1.Fill(Me.MyDataSet.Reminders)

        Me.RemindersDataGridView.Focus()

        If Me.RemindersDataGridView.RowCount = 0 Then
            Me.SelectAllButton.Enabled = False
            Me.UnselectButton.Enabled = False
            Me.DismissButton.Enabled = False
            Me.ResetBtn.Enabled = False
        End If

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0
        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = Me.RemindersDataGridView(dDismiss, i).Value
            i += 1
        Loop

    End Sub

    Private Sub ResetBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetBtn.Click

        Me.RemindersTableAdapter1.Fill(Me.MyDataSet.Reminders)

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0
        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = Me.RemindersDataGridView(dDismiss, i).Value
            i += 1
        Loop

    End Sub

    Private Sub DismissButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DismissButton.Click


        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0

        Do While i < rws

            Dim myrow As mainDataSet.RemindersRow
            Dim myRemID As Integer = 0
            Dim myDismiss As Boolean = False
            myRemID = Me.RemindersDataGridView(dRemID, i).Value
            myDismiss = Me.RemindersDataGridView(dDismissApp, i).Value
            myrow = MainMDI.MyDataSet.Reminders.FindByReminderID(myRemID)
            If Not myrow Is Nothing Then
                With myrow
                    .BeginEdit()
                    .rDismiss = myDismiss
                    .EndEdit()
                End With
                MainMDI.RemindersTableAdapter.Update(MainMDI.MyDataSet.Reminders)
            End If
            i += 1
        Loop

        MainMDI.ReminderListBox.Items.Clear()

        'Check the reminders dues
        Dim remCount As Integer = 0
        For Each myRow As mainDataSet.RemindersRow In MainMDI.MyDataSet.Reminders

            If myRow.DueDate <= Date.Today() AndAlso myRow.rDismiss = False Then

                Dim RemName As String = myRow.rItem
                Dim RemUserID As Integer = myRow.UserNameID

                If CoShowToAll = False And myRow.UserNameID = LoggedID Then
                    remCount += 1
                    Call ListReminder(remCount & ".  " & RemName)
                ElseIf CoShowToAll = True Then
                    remCount += 1
                    Call ListReminder(remCount & ".  " & RemName)
                End If

            End If

        Next

        If remCount > 0 Then
            'Open the list of the reminders due
            If CoShowToAll = True Then
                ReminderFilter = "rDismiss = False and DueDate <='" & Date.Today() & "'"
            Else
                ReminderFilter = "rDismiss = False and UserNameID =" & LoggedID & " and DueDate <='" & Date.Today() & "'"
            End If
        End If

        Me.Close()

    End Sub

    Private Sub SelectAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectAllButton.Click

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0

        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = True
            i += 1
        Loop

    End Sub

    Private Sub UnselectButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UnselectButton.Click

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0

        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = False
            i += 1
        Loop

    End Sub

    Private Sub RemindersList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0
        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = Me.RemindersDataGridView(dDismiss, i).Value
            i += 1
        Loop

    End Sub

    Private Sub AllRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AllRadioButton.CheckedChanged
        Me.RemindersBindingSource.RemoveFilter()
        Me.RemindersTableAdapter1.Fill(MyDataSet.Reminders)

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0
        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = Me.RemindersDataGridView(dDismiss, i).Value
            i += 1
        Loop

    End Sub

    Private Sub DismissedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DismissedRadioButton.CheckedChanged
        Me.RemindersBindingSource.Filter = "rDismiss = True"
        Me.RemindersTableAdapter1.Fill(MyDataSet.Reminders)

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0
        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = Me.RemindersDataGridView(dDismiss, i).Value
            i += 1
        Loop

    End Sub

    Private Sub UndismissedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UndismissedRadioButton.CheckedChanged
        Me.RemindersBindingSource.Filter = "rDismiss = False"
        Me.RemindersTableAdapter1.Fill(MyDataSet.Reminders)

        Dim rws As Integer = Me.RemindersDataGridView.RowCount
        Dim i As Integer = 0
        Do While i < rws
            Me.RemindersDataGridView(dDismissApp, i).Value = Me.RemindersDataGridView(dDismiss, i).Value
            i += 1
        Loop

    End Sub

End Class