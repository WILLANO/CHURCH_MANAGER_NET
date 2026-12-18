Public Class EmpHousingDialog

    Private _EmpHouseID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpHouseID() As Integer
        Get
            Return _EmpHouseID
        End Get
        Set(ByVal value As Integer)
            _EmpHouseID = value
        End Set

    End Property

#End Region

    Private Sub EmpHousingDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpHousingDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'load the necessary tableadapters
        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _EmpHouseID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)

            With EmpHousingBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpHousing"
                .Filter = "EmpHouseID = " & _EmpHouseID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        FormatMe(RentEmployeeTextBox)
        FormatMe(MarketValueTextBox)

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

        FormatMe(RentEmployeeTextBox)
        FormatMe(MarketValueTextBox)

        Dim rowsAffected As Integer = 0

        Dim EmpHousingRow As MainDataSet.EmpHousingRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpHouseID = 0
        End If

        'check if it is a new record or edit
        If _EmpHouseID = 0 Then 'new record
            EmpHousingRow = MyDataSet.EmpHousing.NewEmpHousingRow()

            With EmpHousingRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .HousingNo = HousingNoTextBox.Text
                .EmployeeRent = RentEmployeeTextBox.Text
                .MarketValue = MarketValueTextBox.Text
                .EmployerOwn = Me.EmployerOwnCheckBox.Checked
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpHousing.AddEmpHousingRow(EmpHousingRow)

            Try
                rowsAffected = Me.EmpHousingTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Housing: " & ex.Message)
            End Try

        Else

            EmpHousingRow = MyDataSet.EmpHousing.FindByEmpHouseID(_EmpHouseID)

            With EmpHousingRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = PayeeIDComboBox.SelectedValue
                .HousingNo = HousingNoTextBox.Text
                .EmployeeRent = RentEmployeeTextBox.Text
                .MarketValue = MarketValueTextBox.Text
                .EmployerOwn = Me.EmployerOwnCheckBox.Checked
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpHousingTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Housing: " & ex.Message)
            End Try

        End If

        Call RefreshEmpHousingList()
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

    Private Sub RentEmployeeTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RentEmployeeTextBox.Leave
        FormatMe(RentEmployeeTextBox)
    End Sub

    Private Sub RentEmployeeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RentEmployeeTextBox.TextChanged

        ValidateMe(RentEmployeeTextBox)
        If Not IsNumeric(Me.RentEmployeeTextBox.Text) Then Me.RentEmployeeTextBox.Text = 0
        If CDec(Me.RentEmployeeTextBox.Text) < 0 Then Me.RentEmployeeTextBox.Text = 0

    End Sub

    Private Sub MarketValueTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MarketValueTextBox.Leave
        FormatMe(MarketValueTextBox)
    End Sub

    Private Sub MarketValueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MarketValueTextBox.TextChanged

        ValidateMe(MarketValueTextBox)
        If Not IsNumeric(Me.MarketValueTextBox.Text) Then Me.MarketValueTextBox.Text = 0
        If CDec(Me.MarketValueTextBox.Text) < 0 Then Me.MarketValueTextBox.Text = 0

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