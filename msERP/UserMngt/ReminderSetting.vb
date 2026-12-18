Public Class ReminderSetting

#Region "Property Settings"

    Public Property DataSource() As mainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As mainDataSet)
            MyDataSet = value
        End Set
    End Property

#End Region

    Private Sub ReminderSetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        ' Me.IntervalsTableAdapter.Fill(Me.MyDataSet.Intervals)

        If Me.RecurringCheckBox.Checked = True Then
            Me.FrequencyComboBox.Enabled = True
            Me.FrequencyComboBox.SelectedValue = 1
        Else
            Me.FrequencyComboBox.Enabled = False
            Me.FrequencyComboBox.SelectedValue = 0
            Me.FrequencyComboBox.Text = ""
        End If

    End Sub

    Private Sub RecurringCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecurringCheckBox.CheckedChanged

        If Me.RecurringCheckBox.Checked = True Then
            Me.FrequencyComboBox.Enabled = True
            Me.FrequencyComboBox.SelectedValue = 1
        Else
            Me.FrequencyComboBox.Enabled = False
            Me.FrequencyComboBox.SelectedValue = 0
            Me.FrequencyComboBox.Text = ""
        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.RItemTextBox.Text = "" Then
            System.Console.Beep()
        Else
            Me.Close()
        End If

    End Sub

End Class