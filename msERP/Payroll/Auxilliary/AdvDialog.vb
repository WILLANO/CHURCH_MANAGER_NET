Public Class AdvDialog

    Private _advID As Integer
    Private _empID As Integer
    'this is for clearing advance recovered
    Private _advRcd As Double

    Public Property AdvID() As Integer

        Get
            Return _advID
        End Get
        Set(ByVal value As Integer)
            _advID = value
        End Set
    End Property

    Public Property Datasource() As MainDataSet

        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value

        End Set
    End Property

    Public Property EmpID() As Integer
        Get
            Return _empID
        End Get
        Set(ByVal value As Integer)
            _empID = value

        End Set
    End Property

    Private Sub AdvDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub AdvDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.AmtRecoveredTextBox.Enabled = False
        Me.DateRecoveredDateTimePicker.Enabled = False
        Me.employeeComboBox.Enabled = True

        If _advID > 0 Then
            'this is a recovery, disable the recording controls
            Me.AmtRecoveredTextBox.Enabled = True
            Me.DateRecoveredDateTimePicker.Enabled = True
            Me.employeeComboBox.Enabled = False

            'this table adapter is added to refill the dialog fields; 
            'otherwise it initially failed
            Me.AdvancesTableAdapter.Fill(Me.MyDataSet.Advances)

            With AdvancesBindingSource
                .DataSource = MyDataSet
                .DataMember = "Advances"
                .Filter = "AdvID = " & _advID.ToString()
                .ResetBindings(True)
            End With

        End If

        If Me.employeeComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.employeeComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.Save_Button.Enabled = False
            Else
                Me.Save_Button.Enabled = True
            End If

        End If

        Call FormatFields()

    End Sub

    Private Sub Save_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Save_Button.Click

        Call FormatFields()

        Dim advRow As MainDataSet.AdvancesRow
        Dim rowsAffected As Integer = 0

        If _advID = 0 Then
            'this is recording advance taken, disable recovery

            advRow = MyDataSet.Advances.NewAdvancesRow()

            With advRow

                .EmployeeID = employeeComboBox.SelectedValue
                .Amount = AmountTextBox.Text
                .Description = DescriptionTextBox.Text
                .DateTaken = DateTakenDateTimePicker.Value
                .AmtRecovered = AmtRecoveredTextBox.Text
                .Balance = (AmountTextBox.Text - AmtRecoveredTextBox.Text)
                .DateRecovered = Date.Now()
                .LastUpdated = Date.Now()

            End With

            MyDataSet.Advances.AddAdvancesRow(advRow)

            Try

                rowsAffected = Me.AdvancesTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating advance: " & ex.Message)
            End Try

        Else

            advRow = MyDataSet.Advances.FindByAdvID(_advID)

            With advRow
                .BeginEdit()

                .EmployeeID = employeeComboBox.SelectedValue
                .Amount = AmountTextBox.Text
                .Description = DescriptionTextBox.Text
                .AmtRecovered = AmtRecoveredTextBox.Text
                .Balance = (AmountTextBox.Text - AmtRecoveredTextBox.Text)
                .DateRecovered = Date.Now()
                .DateTaken = DateTakenDateTimePicker.Value
                '.DateTaken = DateTime.Parse(DateTakenDateTimePicker.Value)
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try

                rowsAffected = Me.AdvancesTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating advance: " & ex.Message)
            End Try

        End If

        Call RefreshAdvance()

        Me.Close()


    End Sub

    Private Function SaveValidate() As Boolean

        If employeeComboBox.SelectedValue = Nothing Then

        ElseIf AmountTextBox.Text = "" Then

        ElseIf AmountTextBox.Text <= 0 Then

        Else
            SaveValidate = True
        End If

    End Function


    Private Sub AmountTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AmountTextBox.Leave
        Call FormatMe(AmountTextBox)
    End Sub

    Private Sub AmountTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmountTextBox.TextChanged

        Call ValidateMe(AmountTextBox)
        If Not IsNumeric(Me.AmountTextBox.Text) Then Me.AmountTextBox.Text = 0
        If CDec(Me.AmountTextBox.Text) < 0 Then Me.AmountTextBox.Text = 0

    End Sub

    Private Sub BalanceTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BalanceTextBox.Leave
        Call FormatMe(BalanceTextBox)
    End Sub

    Private Sub BalanceTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalanceTextBox.TextChanged
        Call ValidateMe(BalanceTextBox)
    End Sub

    Private Sub AmtRecoveredTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AmtRecoveredTextBox.Leave
        Call FormatMe(AmtRecoveredTextBox)
    End Sub

    Private Sub AmtRecoveredTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmtRecoveredTextBox.TextChanged

        Call ValidateMe(AmtRecoveredTextBox)
        If Not IsNumeric(Me.AmtRecoveredTextBox.Text) Then Me.AmtRecoveredTextBox.Text = 0
        If CDec(Me.AmtRecoveredTextBox.Text) < 0 Then Me.AmtRecoveredTextBox.Text = 0

    End Sub


    Private Sub FormatFields()

        Call FormatMe(AmountTextBox)
        Call FormatMe(BalanceTextBox)
        Call FormatMe(AmtRecoveredTextBox)

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.Close()
    End Sub

    Private Sub employeeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles employeeComboBox.SelectedIndexChanged

        If Me.employeeComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.employeeComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.Save_Button.Enabled = False
            Else
                Me.Save_Button.Enabled = True
            End If

        End If

    End Sub

End Class