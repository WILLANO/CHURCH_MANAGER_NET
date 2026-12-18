Public Class EmpCarDialog

    Private _EmpCarID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpCarID() As Integer
        Get
            Return _EmpCarID
        End Get
        Set(ByVal value As Integer)
            _EmpCarID = value
        End Set

    End Property

#End Region

    Private Sub EmpCarDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpCarDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _EmpCarID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)

            With EmpCarBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpCar"
                .Filter = "EmpCarID = " & _EmpCarID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(CarValueTextBox)

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If
        FormatMe(CarValueTextBox)

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        FormatMe(CarValueTextBox)

        Dim EmpCarRow As MainDataSet.EmpCarRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpCarID = 0
        End If

        'check if it is a new record or edit
        If _EmpCarID = 0 Then 'new record
            EmpCarRow = MyDataSet.EmpCar.NewEmpCarRow()

            With EmpCarRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .CarReg = CarRegTextBox.Text
                .CarValue = CarValueTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LastUpdated = Date.Now()
            End With

            MyDataSet.EmpCar.AddEmpCarRow(EmpCarRow)

            Try
                rowsAffected = Me.EmpCarTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Car: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed   
            EmpCarRow = MyDataSet.EmpCar.FindByEmpCarID(_EmpCarID)

            With EmpCarRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .CarReg = CarRegTextBox.Text
                .CarValue = CarValueTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpCarTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Car: " & ex.Message)
            End Try

        End If

        Call RefreshEmpCarList()
        Me.Close()

    End Sub

    Private Sub CarValueTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CarValueTextBox.Leave
        FormatMe(CarValueTextBox)
    End Sub

    Private Sub CarValueTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CarValueTextBox.TextChanged

        ValidateMe(CarValueTextBox)
        If Not IsNumeric(Me.CarValueTextBox.Text) Then Me.CarValueTextBox.Text = 0
        If CDec(Me.CarValueTextBox.Text) < 0 Then Me.CarValueTextBox.Text = 0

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

    Private Sub CarRegTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CarRegTextBox.Leave

    End Sub

    Private Sub CarRegTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CarRegTextBox.TextChanged

    End Sub
End Class