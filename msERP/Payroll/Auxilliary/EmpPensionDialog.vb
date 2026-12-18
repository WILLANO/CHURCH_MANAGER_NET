
Public Class EmpPensionDialog

    Private _EmpPensionID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpPensionID() As Integer
        Get
            Return _EmpPensionID
        End Get
        Set(ByVal value As Integer)
            _EmpPensionID = value
        End Set

    End Property

#End Region

    Private Sub EmpPensionDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        ListForms()

    End Sub

    Private Sub EmpPensionDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)

        If _EmpPensionID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)

            With EmpPensionBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpPension"
                .Filter = "EmpPensionID = " & _EmpPensionID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(PremiumPMTextBox)

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

         FormatMe(PremiumPMTextBox)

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

        Dim EmpPensionRow As MainDataSet.EmpPensionRow
        Dim rowsAffected As Integer = 0

        FormatMe(PremiumPMTextBox)

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpPensionID = 0
        End If

        'check if it is a new record or edit
        If _EmpPensionID = 0 Then 'new record
            EmpPensionRow = MyDataSet.EmpPension.NewEmpPensionRow()

            With EmpPensionRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .PensionNo = PensionNoTextBox.Text
                .Registered = RegisteredCheckBox.Checked
                .PremiumPM = PremiumPMTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .EmployerPaid = Me.EmployerPaidCheckBox.Checked

                .LastUpdated = Date.Now()
            End With

            MyDataSet.EmpPension.AddEmpPensionRow(EmpPensionRow)

            Try

                rowsAffected = Me.EmpPensionTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Pension: " & ex.Message)
            End Try

        Else

            EmpPensionRow = MyDataSet.EmpPension.FindByEmpPensionID(_EmpPensionID)

            With EmpPensionRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .PensionNo = PensionNoTextBox.Text
                .Registered = RegisteredCheckBox.Checked
                .PremiumPM = PremiumPMTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = Me.EndDateDateTimePicker.Value
                .EmployerPaid = Me.EmployerPaidCheckBox.Checked

                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try

                rowsAffected = Me.EmpPensionTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Pension: " & ex.Message)
            End Try

        End If

        Call RefreshEmpPensionList()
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

    Private Sub PremiumPMTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PremiumPMTextBox.Leave
        FormatMe(PremiumPMTextBox)
    End Sub

    Private Sub PremiumPMTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PremiumPMTextBox.TextChanged

        ValidateMe(PremiumPMTextBox)
        If Not IsNumeric(Me.PremiumPMTextBox.Text) Then Me.PremiumPMTextBox.Text = 0
        If CDec(Me.PremiumPMTextBox.Text) < 0 Then Me.PremiumPMTextBox.Text = 0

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