Public Class EmpLeaveDaysDialog

    Private _LeaveDaysID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property LeaveDaysID() As Integer
        Get
            Return _LeaveDaysID
        End Get
        Set(ByVal value As Integer)
            _LeaveDaysID = value
        End Set

    End Property

#End Region

    Private Sub EmpLeaveDaysDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpLeaveDaysDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _LeaveDaysID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpLeaveDaysTableAdapter.Fill(Me.MyDataSet.EmpLeaveDays)

            With Me.EmpLeaveDaysBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpLeaveDays"
                .Filter = "LeaveDaysID = " & _LeaveDaysID.ToString()
                .ResetBindings(True)
            End With

        End If

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim LeaveDaysRow As MainDataSet.EmpLeaveDaysRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _LeaveDaysID = 0
        End If

        'check if it is a new record or edit
        If _LeaveDaysID = 0 Then 'new record

            LeaveDaysRow = MyDataSet.EmpLeaveDays.NewEmpLeaveDaysRow()

            With LeaveDaysRow

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .StartDate = Me.StartDateDateTimePicker.Value
                .EndDate = Me.EndDateDateTimePicker.Value
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpLeaveDays.AddEmpLeaveDaysRow(LeaveDaysRow)

            Try
                rowsAffected = Me.EmpLeaveDaysTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Leave Days: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            LeaveDaysRow = MyDataSet.EmpLeaveDays.FindByLeaveDaysID(_LeaveDaysID)

            With LeaveDaysRow
                .BeginEdit()

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .StartDate = Me.StartDateDateTimePicker.Value
                .EndDate = Me.EndDateDateTimePicker.Value
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpLeaveDaysTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Leave Days: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

End Class