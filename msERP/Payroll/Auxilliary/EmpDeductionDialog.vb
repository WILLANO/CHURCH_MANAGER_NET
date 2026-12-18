Public Class EmpDeductionDialog

    Private _DedID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property DedID() As Integer
        Get
            Return _DedID
        End Get
        Set(ByVal value As Integer)
            _DedID = value
        End Set

    End Property

#End Region

    Private Sub EmpDeductionDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpDeductionDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _DedID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)

            With EmpDeductionsBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpDeductions"
                .Filter = "DedID = " & _DedID.ToString()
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

        Call ResetFields()

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Ready"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        End If

        Call ResetFields()

        Dim EmpDedRow As MainDataSet.EmpDeductionsRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _DedID = 0
        End If

        'check if it is a new record or edit
        If _DedID = 0 Then 'new record
            EmpDedRow = MyDataSet.EmpDeductions.NewEmpDeductionsRow()

            With EmpDedRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .Items = Me.ItemsTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .Rate = Me.RateTextBox.Text
                .Quan = Me.QuanTextBox.Text
                .Amount = Me.AmountTextBox.Text
                .Charged = Me.ChargedCheckBox.Checked
                .DateCharged = Me.DateChargedDateTimePicker.Value
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpDeductions.AddEmpDeductionsRow(EmpDedRow)

            Try
                rowsAffected = Me.EmpDeductionsTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Deduction: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed   
            EmpDedRow = MyDataSet.EmpDeductions.FindByDedID(_DedID)

            With EmpDedRow

                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .Items = Me.ItemsTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .Rate = Me.RateTextBox.Text
                .Quan = Me.QuanTextBox.Text
                .Amount = Me.AmountTextBox.Text
                .Charged = Me.ChargedCheckBox.Checked
                .DateCharged = Me.DateChargedDateTimePicker.Value
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.EmpDeductionsTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Deduction: " & ex.Message)
            End Try

        End If
        Call RefreshEmpDeductionsList()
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

    Private Sub RateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RateTextBox.Leave

        FormatMe(RateTextBox)
        Me.AmountTextBox.Text = Me.RateTextBox.Text * Me.QuanTextBox.Text
        FormatMe(AmountTextBox)

    End Sub

    Private Sub RateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RateTextBox.TextChanged
        ValidateMe(RateTextBox)
        If Not IsNumeric(Me.RateTextBox.Text) Then Me.RateTextBox.Text = 0
        If CDec(Me.RateTextBox.Text) < 0 Then Me.RateTextBox.Text = 0
        If Not IsNumeric(Me.QuanTextBox.Text) Then Me.QuanTextBox.Text = 0
        Me.AmountTextBox.Text = (CDec(Me.RateTextBox.Text) * CDec(Me.QuanTextBox.Text))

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
        If Not IsNumeric(Me.RateTextBox.Text) Then Me.RateTextBox.Text = 0
        Me.AmountTextBox.Text = (CDec(Me.RateTextBox.Text) * CDec(Me.QuanTextBox.Text))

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

    Private Sub SplitContainer2_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer2.Panel1.Paint

    End Sub
End Class