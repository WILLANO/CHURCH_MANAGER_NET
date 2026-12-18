Public Class remindRetireDialog

    Private _RetireID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property RetireID() As Integer
        Get
            Return _RetireID
        End Get
        Set(ByVal value As Integer)
            _RetireID = value
        End Set

    End Property

#End Region

    Private Sub remindRetireDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub RemindRetireDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _RetireID > 0 Then
            'tableadapter to refill the dialog fields
            Me.RemindRetireTableAdapter.Fill(Me.MyDataSet.RemindRetire)

            With RemindRetireBindingSource
                .DataSource = MyDataSet
                .DataMember = "RemindRetire"
                .Filter = "RetireID = " & _RetireID.ToString()
                .ResetBindings(True)
            End With

        End If

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If


    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        End If

        Dim RemindRetireRow As MainDataSet.RemindRetireRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _RetireID = 0
        End If

        'check if it is a new record or edit
        If _RetireID = 0 Then 'new record
            RemindRetireRow = MyDataSet.RemindRetire.NewRemindRetireRow()

            With RemindRetireRow

                .Remind = Me.RemindCheckBox.Checked
                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .DateRemind = Me.DateRemindDateTimePicker.Value
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.RemindRetire.AddRemindRetireRow(RemindRetireRow)

            Try
                rowsAffected = Me.RemindRetireTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Reminder: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            RemindRetireRow = MyDataSet.RemindRetire.FindByRetireID(_RetireID)

            With RemindRetireRow
                .BeginEdit()

                .Remind = Me.RemindCheckBox.Checked
                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .DateRemind = Me.DateRemindDateTimePicker.Value
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.RemindRetireTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Reminder: " & ex.Message)
            End Try

        End If


        Call RefreshReminderList()
        Call RefreshOtherReminders()

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub EmployeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

    End Sub
End Class