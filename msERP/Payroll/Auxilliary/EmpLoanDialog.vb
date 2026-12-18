Public Class EmpLoanDialog

    Private _LoanID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property LoanID() As Integer
        Get
            Return _LoanID
        End Get
        Set(ByVal value As Integer)
            _LoanID = value
        End Set

    End Property

#End Region

    Private Sub EmpLoanDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpLoanDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _LoanID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)

            With EmpLoanBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpLoan"
                .Filter = "LoanID = " & _LoanID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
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

        Call ResetFields()

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        End If

        Dim EmpLoanRow As MainDataSet.EmpLoanRow
        Dim rowsAffected As Integer = 0

        Call ResetFields()

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _LoanID = 0
        End If

        'check if it is a new record or edit
        If _LoanID = 0 Then 'new record
            EmpLoanRow = MyDataSet.EmpLoan.NewEmpLoanRow()

            With EmpLoanRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .Employer = EmployerCheckBox.Checked
                .ChequeName = ChequeNameTextBox.Text
                .Bal = BalTextBox.Text
                .Repaypm = RepaypmTextBox.Text
                .IntRate = IntRateTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpLoan.AddEmpLoanRow(EmpLoanRow)

            Try
                rowsAffected = Me.EmpLoanTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Loan: " & ex.Message)
            End Try

        Else

            EmpLoanRow = MyDataSet.EmpLoan.FindByLoanID(_LoanID)

            With EmpLoanRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .Employer = EmployerCheckBox.Checked
                .ChequeName = ChequeNameTextBox.Text
                .Bal = BalTextBox.Text
                .Repaypm = RepaypmTextBox.Text
                .IntRate = IntRateTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LastUpdated = Date.Now()


                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpLoanTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Loan: " & ex.Message)
            End Try

        End If

        Call RefreshEmpLoanList()
        Me.Close()

    End Sub

    Private Sub BalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BalTextBox.Leave
        FormatMe(BalTextBox)
    End Sub

    Private Sub BalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalTextBox.TextChanged

        ValidateMe(BalTextBox)
        If Not IsNumeric(Me.BalTextBox.Text) Then Me.BalTextBox.Text = 0
        If CDec(Me.BalTextBox.Text) < 0 Then Me.BalTextBox.Text = 0

    End Sub

    Private Sub IntRateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles IntRateTextBox.Leave
        FormatMe(IntRateTextBox)
    End Sub

    Private Sub IntRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IntRateTextBox.TextChanged

        ValidateMe(IntRateTextBox)
        If Not IsNumeric(Me.IntRateTextBox.Text) Then Me.IntRateTextBox.Text = 0
        If CDec(Me.IntRateTextBox.Text) < 0 Then Me.IntRateTextBox.Text = 0

    End Sub

    Private Sub RepaypmTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RepaypmTextBox.Leave
        FormatMe(RepaypmTextBox)
    End Sub

    Private Sub RepaypmTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RepaypmTextBox.TextChanged

        ValidateMe(RepaypmTextBox)
        If Not IsNumeric(Me.RepaypmTextBox.Text) Then Me.RepaypmTextBox.Text = 0
        If CDec(Me.RepaypmTextBox.Text) < 0 Then Me.RepaypmTextBox.Text = 0

    End Sub

    Private Sub ResetFields()

        FormatMe(BalTextBox)
        FormatMe(IntRateTextBox)
        FormatMe(RepaypmTextBox)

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

    Private Sub LastUpdatedLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub LastUpdatedDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LastUpdatedDateTimePicker.ValueChanged

    End Sub
    Private Sub LoanIDLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub LoanIDTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoanIDTextBox.TextChanged

    End Sub
    Private Sub CloneCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneCheckBox.CheckedChanged

    End Sub
End Class