Imports System.Windows.Forms

Public Class SchedulerDialog

    Private _SchID As Integer
    Private _JournalID As Integer
    Private _TransTypeID As Integer
    Private _JournalNo As String = ""

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property SchID() As Integer
        Get
            Return _SchID
        End Get
        Set(ByVal value As Integer)
            _SchID = value
        End Set
    End Property

    Public Property JournalID() As Integer
        Get
            Return _JournalID
        End Get
        Set(ByVal value As Integer)
            _JournalID = value
        End Set
    End Property

    Public Property JournalNo() As String
        Get
            Return _JournalNo
        End Get
        Set(ByVal value As String)
            _JournalNo = value
        End Set
    End Property

    Public Property TransTypeID() As String
        Get
            Return _TransTypeID
        End Get
        Set(ByVal value As String)
            _TransTypeID = value
        End Set
    End Property

#End Region

    Private Sub SchedulerDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    '**** Code for Form Load ***
    Private Sub SchedulerForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary tableadapters
        Me.FrequencyTableAdapter.Fill(Me.MyDataSet.Frequency)
        If _SchID > 0 Then 'Editing

            'tableadapter to refill the dialog fields
            Me.SchedulerTableAdapter.Fill(Me.MyDataSet.Scheduler)

            With SchedulerBindingSource

                .DataSource = MyDataSet
                .DataMember = "Scheduler"
                .Filter = "SchID = " & _SchID.ToString()
                .ResetBindings(True)

            End With

        Else 'New Record

            Me.JournalNoTextBox.Text = _JournalNo
            Me.JournalIDTextBox.Text = _JournalID
            Me.TransTypeIDTextBox.Text = _TransTypeID

        End If

        FormatMe(Me.TimesTextBox)
        'Change the values as shown in the words

        'this can also be done in the property window
        SaveBtn.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    '**** Code for Save Procedure ****
    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Dim SchedulerRow As MainDataSet.SchedulerRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _SchID = 0
        End If

        'check if it is a new record or edit
        If _SchID = 0 Then 'new record

            SchedulerRow = MyDataSet.Scheduler.NewSchedulerRow()

            With SchedulerRow

                .sName = NameTextBox.Text
                .JournalID = JournalIDTextBox.Text
                .JournalNo = Me.JournalNoTextBox.Text
                .TransTypeID = Me.TransTypeIDTextBox.Text
                .RemindB4 = RemindB4RadioButton.Checked
                .PostRemind = PostRemindRadioButton.Checked
                .PostNoRemind = PostNoRemindRadioButton.Checked
                .Starts = StartsDateTimePicker.Value
                .Ends = EndsDateTimePicker.Value
                .FreqID = FreqIDComboBox.SelectedValue
                .Times = TimesTextBox.Text

                .CompanyID = MyCompanyID
                .LastUpdated = Date.Now()

            End With

            MyDataSet.Scheduler.AddSchedulerRow(SchedulerRow)

            Try
                rowsAffected = Me.SchedulerTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Scheduler: " & ex.Message)
            End Try

        Else

            SchedulerRow = MyDataSet.Scheduler.FindBySchID(_SchID)

            With SchedulerRow
                .BeginEdit()

                .sName = NameTextBox.Text
                .JournalID = JournalIDTextBox.Text
                .JournalNo = Me.JournalNoTextBox.Text
                .TransTypeID = Me.TransTypeIDTextBox.Text
                .RemindB4 = RemindB4RadioButton.Checked
                .PostRemind = PostRemindRadioButton.Checked
                .PostNoRemind = PostNoRemindRadioButton.Checked
                .Starts = StartsDateTimePicker.Value
                .Ends = EndsDateTimePicker.Value
                .FreqID = FreqIDComboBox.SelectedValue
                .Times = TimesTextBox.Text

                .CompanyID = MyCompanyID
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.SchedulerTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating Scheduler: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub TimesTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TimesTextBox.Leave

        If IsNumeric(TimesTextBox.Text) = False Then
            System.Console.Beep()
            TimesTextBox.Text = 0
        End If

    End Sub

    Private Sub TimesTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimesTextBox.TextChanged

        If IsNumeric(TimesTextBox.Text) = False Then
            System.Console.Beep()
            TimesTextBox.Text = 0
        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

End Class
