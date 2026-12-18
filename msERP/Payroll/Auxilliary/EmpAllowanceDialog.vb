Public Class EmpAllowanceDialog

    Private _AllowID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property AllowID() As Integer
        Get
            Return _AllowID
        End Get
        Set(ByVal value As Integer)
            _AllowID = value
        End Set

    End Property

#End Region

    Private Sub EmpAllowanceDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpAllowanceDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _AllowID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)

            With EmpAllowancesBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpAllowances"
                .Filter = "AllowID = " & _AllowID.ToString()
                .ResetBindings(True)
            End With

        End If
        Call ResetFields()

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

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select the Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        End If
        Call ResetFields()

        Dim EmpAllowRow As MainDataSet.EmpAllowancesRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _AllowID = 0
        End If

        'check if it is a new record or edit
        If _AllowID = 0 Then 'new record
            EmpAllowRow = MyDataSet.EmpAllowances.NewEmpAllowancesRow()

            With EmpAllowRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .DateIssued = Me.DateIssuedDateTimePicker.Value
                .Items = Me.ItemsTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .Rate = Me.RateTextBox.Text
                .Quan = Me.QuanTextBox.Text
                .Amount = Me.AmountTextBox.Text
                .InKind = Me.InKindCheckBox.Checked
                .Charged = Me.ChargedCheckBox.Checked
                .DateCharged = Me.DateChargedDateTimePicker.Value
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpAllowances.AddEmpAllowancesRow(EmpAllowRow)

            Try
                rowsAffected = Me.EmpAllowancesTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Allowance: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed   
            EmpAllowRow = MyDataSet.EmpAllowances.FindByAllowID(_AllowID)

            With EmpAllowRow

                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .DateIssued = Me.DateIssuedDateTimePicker.Value
                .Items = Me.ItemsTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .Rate = Me.RateTextBox.Text
                .Quan = Me.QuanTextBox.Text
                .Amount = Me.AmountTextBox.Text
                .InKind = Me.InKindCheckBox.Checked
                .Charged = Me.ChargedCheckBox.Checked
                .DateCharged = Me.DateChargedDateTimePicker.Value
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpAllowancesTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Allowance: " & ex.Message)
            End Try

        End If

        Call RefreshEmpAllowancesList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub RateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RateTextBox.Leave

        FormatMe(RateTextBox)
        Me.AmountTextBox.Text = Me.RateTextBox.Text * Me.QuanTextBox.Text
        FormatMe(AmountTextBox)

    End Sub

    Private Sub RateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RateTextBox.TextChanged

        ValidateMe(RateTextBox)
        If Not IsNumeric(Me.RateTextBox.Text) Then Me.RateTextBox.Text = 0
        If CDec(Me.RateTextBox.Text) < 0 Then Me.RateTextBox.Text = 0

    End Sub

    Private Sub QuanTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles QuanTextBox.Leave

        FormatMe(QuanTextBox)
        Me.AmountTextBox.Text = Me.RateTextBox.Text * Me.QuanTextBox.Text
        FormatMe(AmountTextBox)

    End Sub

    Private Sub QuanTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuanTextBox.TextChanged

        ValidateMe(QuanTextBox)
        If Not IsNumeric(Me.QuanTextBox.Text) Then Me.QuanTextBox.Text = 0
        If CDec(Me.QuanTextBox.Text) < 0 Then Me.QuanTextBox.Text = 0

    End Sub

    Private Sub AmountTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AmountTextBox.Leave
        FormatMe(AmountTextBox)
    End Sub

    Private Sub AmountTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmountTextBox.TextChanged
        ValidateMe(AmountTextBox)
    End Sub

    Private Sub ResetFields()

        FormatMe(RateTextBox)
        FormatMe(QuanTextBox)
        FormatMe(AmountTextBox)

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