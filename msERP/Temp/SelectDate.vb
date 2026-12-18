Public Class SelectDate

    Private Sub SelectDate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Year, -1, Date.Now())
        rptDateSelectRlt = 0
        Me.StatusLabel.Text = "Ready"
        Me.EndDateDateTimePicker.Value = DateAdd(DateInterval.Day, 1, Date.Now())

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If DateValidate() = True Then
            'set parameters
            rptStartDate = Me.StartDateDateTimePicker.Value.Date
            rptEndDate = Me.EndDateDateTimePicker.Value.Date

            rptDateSelectRlt = 1
            Me.Close()

        End If

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        rptDateSelectRlt = 0
        Me.Close()

    End Sub

    Private Function DateValidate() As Boolean

        'If Me.StartDateDateTimePicker.Value > Date.Now() Or Me.EndDateDateTimePicker.Value > Date.Now() Then

        '    Me.StatusLabel.Text = "'Start Date' or 'End Date' should not be in future"
        '    Me.StatusLabel.ForeColor = Color.Red

        If Me.StartDateDateTimePicker.Value > Me.EndDateDateTimePicker.Value Then

            Me.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"
            Me.StatusLabel.ForeColor = Color.Red

        Else
            DateValidate = True
        End If

    End Function

    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged
        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

End Class