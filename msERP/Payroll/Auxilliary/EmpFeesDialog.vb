Public Class EmpFeesDialog

    Private _EmpFeesID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpFeesID() As Integer
        Get
            Return _EmpFeesID
        End Get
        Set(ByVal value As Integer)
            _EmpFeesID = value
        End Set

    End Property

#End Region

    Private Sub EmpFeesDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpFeesDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary tableadapters

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _EmpFeesID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)

            With EmpFeesBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpFees"
                .Filter = "EmpFeesID = " & _EmpFeesID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(AmountTextBox)

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        FormatMe(AmountTextBox)

        ''set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        'SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        'CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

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
        FormatMe(AmountTextBox)

        Dim EmpFeesRow As MainDataSet.EmpFeesRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpFeesID = 0
        End If

        'check if it is a new record or edit
        If _EmpFeesID = 0 Then 'new record
            EmpFeesRow = MyDataSet.EmpFees.NewEmpFeesRow()

            With EmpFeesRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .EmpFeesNo = EmpFeesNoTextBox.Text
                .EmployerTaxed = EmployerTaxedCheckBox.Checked
                .Amount = AmountTextBox.Text
                .LastUpdated = LastUpdatedDateTimePicker.Value
            End With

            MyDataSet.EmpFees.AddEmpFeesRow(EmpFeesRow)

            Try
                rowsAffected = Me.EmpFeesTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Fees: " & ex.Message)
            End Try

        Else

            EmpFeesRow = MyDataSet.EmpFees.FindByEmpFeesID(_EmpFeesID)

            With EmpFeesRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .EmployerTaxed = EmployerTaxedCheckBox.Checked
                .EmpFeesNo = EmpFeesNoTextBox.Text
                .Amount = AmountTextBox.Text
                .LastUpdated = LastUpdatedDateTimePicker.Value

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpFeesTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Fees: " & ex.Message)
            End Try

        End If

        Call RefreshEmpFeesList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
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

    End Sub

    Private Sub AmountTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AmountTextBox.Leave
        FormatMe(AmountTextBox)
    End Sub

    Private Sub AmountTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmountTextBox.TextChanged
        ValidateMe(AmountTextBox)
        If Not IsNumeric(Me.AmountTextBox.Text) Then Me.AmountTextBox.Text = 0
        If CDec(Me.AmountTextBox.Text) < 0 Then Me.AmountTextBox.Text = 0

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