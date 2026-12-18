Public Class EmpOwnerOccupiedDialog

    Private _EmpOwnerOccupiedID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpOwnerOccupiedID() As Integer
        Get
            Return _EmpOwnerOccupiedID
        End Get
        Set(ByVal value As Integer)
            _EmpOwnerOccupiedID = value
        End Set

    End Property

#End Region

    Private Sub EmpOwnerOccupiedDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpOwnerOccupiedDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)

        If _EmpOwnerOccupiedID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)

            With EmpOwnerOccupiedBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpOwnerOccupied"
                .Filter = "EmpOwnerOccupiedID = " & _EmpOwnerOccupiedID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(InterestPaidTextBox)
        FormatMe(InterestPMTextBox)

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        FormatMe(InterestPMTextBox)
        FormatMe(InterestPaidTextBox)

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.PayeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Payee"
            Me.PayeeIDComboBox.Focus()
            Exit Sub
        End If

        Dim EmpOwnerOccupiedRow As MainDataSet.EmpOwnerOccupiedRow
        Dim rowsAffected As Integer = 0

        FormatMe(InterestPaidTextBox)
        FormatMe(InterestPMTextBox)

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpOwnerOccupiedID = 0
        End If

        'check if it is a new record or edit
        If _EmpOwnerOccupiedID = 0 Then 'new record
            EmpOwnerOccupiedRow = MyDataSet.EmpOwnerOccupied.NewEmpOwnerOccupiedRow()

            With EmpOwnerOccupiedRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .OccupationNo = OccupationNoTextBox.Text
                .InterestPM = InterestPMTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .InterestPaid = InterestPaidTextBox.Text
                .LastUpdated = Date.Now()
            End With

            MyDataSet.EmpOwnerOccupied.AddEmpOwnerOccupiedRow(EmpOwnerOccupiedRow)

            Try

                rowsAffected = Me.EmpOwnerOccupiedTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Owner Occupied: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed   
            EmpOwnerOccupiedRow = MyDataSet.EmpOwnerOccupied.FindByEmpOwnerOccupiedID(_EmpOwnerOccupiedID)

            With EmpOwnerOccupiedRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .OccupationNo = OccupationNoTextBox.Text
                .InterestPM = InterestPMTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .InterestPaid = InterestPaidTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try

                rowsAffected = Me.EmpOwnerOccupiedTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Owner Occupied: " & ex.Message)
            End Try

        End If

        Call RefreshEmpOwnerOccupiedList()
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
        PayeeIDComboBox.SelectedValue = MyNewPayeeID

        Call RefreshEmpPayeeList()

    End Sub

    Private Sub InterestPMTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles InterestPMTextBox.Leave
        FormatMe(InterestPMTextBox)
    End Sub

    Private Sub InterestPMTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InterestPMTextBox.TextChanged
        ValidateMe(InterestPMTextBox)
        If Not IsNumeric(Me.InterestPMTextBox.Text) Then Me.InterestPMTextBox.Text = 0
        If CDec(Me.InterestPMTextBox.Text) < 0 Then Me.InterestPMTextBox.Text = 0
    End Sub

    Private Sub InterestPaidTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles InterestPaidTextBox.Leave
        FormatMe(InterestPaidTextBox)
    End Sub

    Private Sub InterestPaidTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InterestPaidTextBox.TextChanged
        ValidateMe(InterestPaidTextBox)
        If Not IsNumeric(Me.InterestPaidTextBox.Text) Then Me.InterestPaidTextBox.Text = 0
        If CDec(Me.InterestPaidTextBox.Text) < 0 Then Me.InterestPaidTextBox.Text = 0

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub PayeeIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.GotFocus

        Dim PayeeID As Integer = Me.PayeeIDComboBox.SelectedValue
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.PayeeIDComboBox.SelectedValue = PayeeID

    End Sub

    Private Sub PayeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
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