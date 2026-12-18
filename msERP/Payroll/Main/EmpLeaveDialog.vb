Public Class EmpLeaveDialog

    Private _LeaveID As Integer
    Dim EmpID As Integer = 0
    Dim leaveDays As Decimal = 0

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property LeaveID() As Integer
        Get
            Return _LeaveID
        End Get
        Set(ByVal value As Integer)
            _LeaveID = value
        End Set

    End Property

#End Region

    Private Sub EmpLeaveDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpLeaveDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _LeaveID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpLeaveTableAdapter.Fill(Me.MyDataSet.EmpLeave)

            With Me.EmpLeaveBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpLeave"
                .Filter = "EmpLeaveID = " & _LeaveID.ToString()
                .ResetBindings(True)
            End With

        End If


        Call ResetValues()
        Call LeaveDaysCalculate()

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub DaysPATextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DaysPATextBox.Leave

        Call FormatMe(DaysPATextBox)
        Call LeaveDaysCalculate()

    End Sub

    Private Sub DaysPATextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DaysPATextBox.TextChanged

        Call ValidateMe(DaysPATextBox)

    End Sub

    Private Sub DaysPMTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DaysPMTextBox.Leave

        Call FormatMe(DaysPMTextBox)
        Call LeaveDaysCalculate()

    End Sub

    Private Sub DaysPMTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DaysPMTextBox.TextChanged

        Call ValidateMe(DaysPMTextBox)

    End Sub

    Private Sub DaysBFTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DaysBFTextBox.Leave

        Call FormatMe(DaysBFTextBox)
        Call LeaveDaysCalculate()

    End Sub

    Private Sub DaysBFTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DaysBFTextBox.TextChanged

        Call ValidateMe(DaysBFTextBox)

    End Sub

    Private Sub DaysDueTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DaysDueTextBox.Leave

        Call FormatMe(DaysDueTextBox)
        Call LeaveDaysCalculate()

    End Sub

    Private Sub DaysDueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DaysDueTextBox.TextChanged

        Call ValidateMe(DaysDueTextBox)

    End Sub

    Private Sub DaysTakenTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DaysTakenTextBox.Leave

        Call FormatMe(DaysTakenTextBox)
        Call LeaveDaysCalculate()

    End Sub

    Private Sub DaysTakenTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DaysTakenTextBox.TextChanged

        Call ValidateMe(DaysTakenTextBox)

    End Sub


    Private Sub EmployeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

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

    Private Sub GetLeaveDays(ByVal empID As Integer)

        Try

            'select all the records in the table and 
            Dim myArrays As Array = Me.MyDataSet.Employee.Select("EmployeeID = " & empID.ToString())

            'put them in array or rows
            Dim myArray As MainDataSet.EmployeeRow

            Dim dat As Date = Now()
            'loop them in a
            For Each myArray In myArrays
                With myArray
                    dat = .DateEmployed
                End With
            Next

            leaveDays = Me.DaysPMTextBox.Text * DateDiff(DateInterval.Month, Now(), dat)

            If leaveDays > 0 Then
                Me.DaysDueTextBox.Text = leaveDays.ToString("###,###.00")
            Else
                Me.DaysDueTextBox.Text = "0.00"
            End If
            'MessageBox.Show(emPeriod.ToString())
        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Leave Days Error!")
        End Try

    End Sub

    Private Sub ResetValues()

        FormatMe(DaysPATextBox)
        FormatMe(DaysPMTextBox)
        FormatMe(DaysBFTextBox)
        FormatMe(DaysTakenTextBox)
        FormatMe(DaysDueTextBox)

    End Sub

    Private Sub LeaveDaysCalculate()

        Dim daysdue As Double = Me.DaysDueTextBox.Text
        Dim dayslastYr As Double = Me.DaysBFTextBox.Text
        Dim daystaken As Double = Me.DaysTakenTextBox.Text
        DaysAvailableTextBox.Text = daysdue + dayslastYr - daystaken
        FormatMe(DaysAvailableTextBox)

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Call ResetValues()

        Dim LeaveRow As MainDataSet.EmpLeaveRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _LeaveID = 0
        End If

        'check if it is a new record or edit
        If _LeaveID = 0 Then 'new record

            LeaveRow = MyDataSet.EmpLeave.NewEmpLeaveRow()

            With LeaveRow

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .DaysPA = Me.DaysPATextBox.Text
                .DaysEarned = Me.DaysPMTextBox.Text
                .DaysBF = Me.DaysBFTextBox.Text
                .DaysTaken = Me.DaysTakenTextBox.Text
                .DaysDue = Me.DaysDueTextBox.Text

                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpLeave.AddEmpLeaveRow(LeaveRow)

            Try
                rowsAffected = Me.EmpLeaveTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Leave: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            LeaveRow = MyDataSet.EmpLeave.FindByEmpLeaveID(_LeaveID)

            With LeaveRow

                .BeginEdit()

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .DaysPA = Me.DaysPATextBox.Text
                .DaysEarned = Me.DaysPMTextBox.Text
                .DaysBF = Me.DaysBFTextBox.Text
                .DaysTaken = Me.DaysTakenTextBox.Text
                .DaysDue = Me.DaysDueTextBox.Text

                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpLeaveTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Leave: " & ex.Message)
            End Try

        End If

        Call RefreshEmpLeaveList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

End Class