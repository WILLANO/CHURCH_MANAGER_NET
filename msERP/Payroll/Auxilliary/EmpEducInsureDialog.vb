Public Class EmpEducInsureDialog

    Private _EmpEducInsureID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpEducInsureID() As Integer
        Get
            Return _EmpEducInsureID
        End Get
        Set(ByVal value As Integer)
            _EmpEducInsureID = value
        End Set

    End Property

#End Region

    Private Sub EmpEducInsureDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        ListForms()

    End Sub

    Private Sub EmpEducInsureDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary tableadapters

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _EmpEducInsureID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)

            With EmpEducInsureBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpEducInsure"
                .Filter = "EmpEducInsureID = " & _EmpEducInsureID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(PremiumpmTextBox)

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        FormatMe(PremiumpmTextBox)

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.PayeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Insurer"
            Me.PayeeIDComboBox.Focus()
            Exit Sub
        End If
        FormatMe(PremiumpmTextBox)

        Dim EmpEducInsureRow As MainDataSet.EmpEducInsureRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpEducInsureID = 0
        End If

        'check if it is a new record or edit
        If _EmpEducInsureID = 0 Then 'new record
            EmpEducInsureRow = MyDataSet.EmpEducInsure.NewEmpEducInsureRow()

            With EmpEducInsureRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .registered = RegisteredCheckBox.Checked
                .Premiumpm = PremiumpmTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpEducInsure.AddEmpEducInsureRow(EmpEducInsureRow)

            Try

                rowsAffected = Me.EmpEducInsureTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Education Insurance: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            EmpEducInsureRow = MyDataSet.EmpEducInsure.FindByEmpEducInsureID(_EmpEducInsureID)

            With EmpEducInsureRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .registered = RegisteredCheckBox.Checked
                .Premiumpm = PremiumpmTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try

                rowsAffected = Me.EmpEducInsureTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Education Insurance: " & ex.Message)
            End Try

        End If

        Call RefreshEmpEducInsureList()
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

    Private Sub PremiumpmTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PremiumpmTextBox.Leave
        FormatMe(PremiumpmTextBox)
    End Sub

    Private Sub PremiumpmTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PremiumpmTextBox.TextChanged

        ValidateMe(PremiumpmTextBox)
        If Not IsNumeric(Me.PremiumpmTextBox.Text) Then Me.PremiumpmTextBox.Text = 0
        If CDec(Me.PremiumpmTextBox.Text) < 0 Then Me.PremiumpmTextBox.Text = 0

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