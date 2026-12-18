Public Class EmpHOSPDialog

    Private _EmpHOSPID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpHOSPID() As Integer
        Get
            Return _EmpHOSPID
        End Get
        Set(ByVal value As Integer)
            _EmpHOSPID = value
        End Set

    End Property

#End Region

    Private Sub EmpHOSPDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpHOSPDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        'load the necessary tableadapters

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _EmpHOSPID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpHOSPTableAdapter.Fill(Me.MyDataSet.EmpHOSP)

            With EmpHOSPBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpHOSP"
                .Filter = "EmpHOSPID = " & _EmpHOSPID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(DepositpmTextBox)

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        FormatMe(DepositpmTextBox)

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.ProviderComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Provider"
            Me.ProviderComboBox.Focus()
            Exit Sub
        End If

        Dim EmpHOSPRow As MainDataSet.EmpHOSPRow

        FormatMe(DepositpmTextBox)

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpHOSPID = 0
        End If

        'check if it is a new record or edit
        If _EmpHOSPID = 0 Then 'new record
            EmpHOSPRow = MyDataSet.EmpHOSP.NewEmpHOSPRow()

            With EmpHOSPRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = ProviderComboBox.SelectedValue
                .HOSPNo = HOSPNoTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .Depositpm = DepositpmTextBox.Text
                .LastUpdated = Date.Now()
            End With

            MyDataSet.EmpHOSP.AddEmpHOSPRow(EmpHOSPRow)

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmpHOSPTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating HOSP: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed   
            EmpHOSPRow = MyDataSet.EmpHOSP.FindByEmpHOSPID(_EmpHOSPID)

            With EmpHOSPRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = ProviderComboBox.SelectedValue
                .HOSPNo = HOSPNoTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .Depositpm = DepositpmTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmpHOSPTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating HOSP: " & ex.Message)
            End Try

        End If

        Call RefreshEmpHOSPList()
        Me.Close()

    End Sub

    Private Sub AddPayeeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddPayeeButton.Click

        Call AddMessage()
        'close the dialog form to reopen it again
        EmpPayeeDialog.Close()
        With EmpPayeeDialog
            .DataSource = .MyDataSet
            .PayeeID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With
        EmpPayeeDialog.ShowDialog()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        ProviderComboBox.SelectedValue = MyNewPayeeID

        Call RefreshEmpPayeeList()

    End Sub

    Private Sub DepositpmTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DepositpmTextBox.Leave
        FormatMe(DepositpmTextBox)
    End Sub

    Private Sub DepositpmTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepositpmTextBox.TextChanged
        ValidateMe(DepositpmTextBox)
        If Not IsNumeric(Me.DepositpmTextBox.Text) Then Me.DepositpmTextBox.Text = 0
        If CDec(Me.DepositpmTextBox.Text) < 0 Then Me.DepositpmTextBox.Text = 0
    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub ProviderComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ProviderComboBox.GotFocus

        Dim PayeeID As Integer = Me.ProviderComboBox.SelectedValue
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.ProviderComboBox.SelectedValue = PayeeID

    End Sub

    Private Sub ProviderComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProviderComboBox.SelectedIndexChanged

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
End Class