Public Class EmpLifeInsureDialog

    Private _EmpLifeInsureID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpLifeInsureID() As Integer
        Get
            Return _EmpLifeInsureID
        End Get
        Set(ByVal value As Integer)
            _EmpLifeInsureID = value
        End Set

    End Property

#End Region

    Private Sub EmpLifeInsureDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpLifeInsureDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        'load the necessary tableadapters
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _EmpLifeInsureID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)

            With EmpLifeInsureBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpLifeInsure"
                .Filter = "EmpLifeInsureID = " & _EmpLifeInsureID.ToString()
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
        ElseIf Me.InsurerComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Insurer"
            Me.InsurerComboBox.Focus()
            Exit Sub
        End If

        FormatMe(PremiumPMTextBox)

        Dim EmpLifeInsureRow As MainDataSet.EmpLifeInsureRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpLifeInsureID = 0
        End If

        'check if it is a new record or edit
        If _EmpLifeInsureID = 0 Then 'new record
            EmpLifeInsureRow = MyDataSet.EmpLifeInsure.NewEmpLifeInsureRow()

            With EmpLifeInsureRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = InsurerComboBox.SelectedValue
                .InsuranceNo = InsuranceNoTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .PremiumPM = PremiumPMTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpLifeInsure.AddEmpLifeInsureRow(EmpLifeInsureRow)

            Try
                rowsAffected = Me.EmpLifeInsureTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Life Insurance: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed   
            EmpLifeInsureRow = MyDataSet.EmpLifeInsure.FindByEmpLifeInsureID(_EmpLifeInsureID)

            With EmpLifeInsureRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = InsurerComboBox.SelectedValue
                .InsuranceNo = InsuranceNoTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .PremiumPM = PremiumPMTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpLifeInsureTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating Life Insurance: " & ex.Message)
            End Try

        End If

        Call RefreshEmpLifeInsureList()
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
        InsurerComboBox.SelectedValue = MyNewPayeeID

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

    Private Sub InsurerComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles InsurerComboBox.GotFocus

        Dim PayeeID As Integer = Me.InsurerComboBox.SelectedValue
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.InsurerComboBox.SelectedValue = PayeeID

    End Sub

    Private Sub InsurerComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InsurerComboBox.SelectedIndexChanged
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

    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

    End Sub

    Private Sub StartDateLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub EndDateLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub InsurerLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

    End Sub

    Private Sub PremiumPMLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class