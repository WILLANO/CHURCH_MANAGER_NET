Public Class EmpMedicalDialog

    Private _EmpMedicalID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpMedicalID() As Integer
        Get
            Return _EmpMedicalID
        End Get
        Set(ByVal value As Integer)
            _EmpMedicalID = value
        End Set

    End Property

#End Region

    Private Sub EmpMedicalDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpMedicalDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)

        If _EmpMedicalID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpMedicalTableAdapter.Fill(Me.MyDataSet.EmpMedical)

            With EmpMedicalBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpMedical"
                .Filter = "EmpMedicalID = " & _EmpMedicalID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(AmountPaidTextBox)

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

         FormatMe(AmountPaidTextBox)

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

        FormatMe(AmountPaidTextBox)

        Dim EmpMedicalRow As MainDataSet.EmpMedicalRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpMedicalID = 0
        End If

        'check if it is a new record or edit
        If _EmpMedicalID = 0 Then 'new record
            EmpMedicalRow = MyDataSet.EmpMedical.NewEmpMedicalRow()

            With EmpMedicalRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .EmpPayeeID = PayeeIDComboBox.SelectedValue
                .RegScheme = EmployerRegisteredCheckBox.Checked
                .AmountPaid = AmountPaidTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpMedical.AddEmpMedicalRow(EmpMedicalRow)

            Try

                rowsAffected = Me.EmpMedicalTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Medical: " & ex.Message)
            End Try

        Else

            EmpMedicalRow = MyDataSet.EmpMedical.FindByEmpMedicalID(_EmpMedicalID)

            With EmpMedicalRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .EmpPayeeID = PayeeIDComboBox.SelectedValue
                .RegScheme = EmployerRegisteredCheckBox.Checked
                .AmountPaid = AmountPaidTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try

                rowsAffected = Me.EmpMedicalTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Medical: " & ex.Message)
            End Try

        End If

        Call RefreshEmpMedicalList()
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

    Private Sub AmountPaidTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AmountPaidTextBox.Leave
        FormatMe(AmountPaidTextBox)
    End Sub

    Private Sub AmountPaidTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmountPaidTextBox.TextChanged

        ValidateMe(AmountPaidTextBox)
        If Not IsNumeric(Me.AmountPaidTextBox.Text) Then Me.AmountPaidTextBox.Text = 0
        If CDec(Me.AmountPaidTextBox.Text) < 0 Then Me.AmountPaidTextBox.Text = 0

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