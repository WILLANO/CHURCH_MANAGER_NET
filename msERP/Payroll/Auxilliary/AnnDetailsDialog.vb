Public Class AnnDetailsDialog

    Private _annDetID As Integer
    Private _empID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property AnnDetID() As Integer
        Get
            Return _annDetID
        End Get
        Set(ByVal value As Integer)
            _annDetID = value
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

#End Region

    Private Sub AnnDetailsDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub AnnDetailsDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'load the tables

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)


        With EmployeeBindingSource
            .DataSource = MyDataSet
            .DataMember = "Employee"
            .ResetBindings(True)
        End With

        EmpIDComboBox.SelectedValue = _empID

        If _annDetID > 0 Then
            Me.AnnDetailsTableAdapter.Fill(Me.MyDataSet.AnnDetails)

            With AnnDetBindingSource
                .DataSource = MyDataSet
                .DataMember = "AnnDetails"
                .Filter = "AnnDetailID = " & _annDetID.ToString()
                .ResetBindings(True)
            End With

        End If

        If Me.EmpIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmpIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.AnnIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select the Anniversary"
            Me.AnnIDComboBox.Focus()
            Exit Sub
        ElseIf Me.EmpIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmpIDComboBox.Focus()
            Exit Sub
        ElseIf Me.YearIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Year"
            YearIDComboBox.Focus()
            Exit Sub
        ElseIf Me.MonthIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Month"
            Exit Sub
        End If

        'note: this is an OK DialogButton
        Dim rowsAffected As Integer = 0

        Dim annDetRow As MainDataSet.AnnDetailsRow

        If _annDetID = 0 Then

            annDetRow = MyDataSet.AnnDetails.NewAnnDetailsRow()

            With annDetRow
                .AnnID = AnnIDComboBox.SelectedValue
                .EmployeeID = EmpIDComboBox.SelectedValue
                .Description = DescriptionTextBox.Text
                .AnnDate = AnnDateDateTimePicker.Value
                .Applied = AppliedCheckBox.Checked
                .YearID = YearIDComboBox.SelectedValue
                .MonthID = MonthIDComboBox.SelectedValue
                .LastUpdated = Date.Now
            End With

            MyDataSet.AnnDetails.AddAnnDetailsRow(annDetRow)

            Try
                rowsAffected = Me.AnnDetailsTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Aniversary Details: " & ex.Message)
            End Try

        Else

            annDetRow = MyDataSet.AnnDetails.FindByAnnDetailID(_annDetID)

            With annDetRow
                .BeginEdit()

                .AnnID = AnnIDComboBox.SelectedValue
                .EmployeeID = EmpIDComboBox.SelectedValue
                .Description = DescriptionTextBox.Text
                .AnnDate = AnnDateDateTimePicker.Value
                .Applied = AppliedCheckBox.Checked
                .YearID = YearIDComboBox.SelectedValue
                .MonthID = MonthIDComboBox.SelectedValue
                .LastUpdated = Date.Now

                .EndEdit()
            End With

            Try
                rowsAffected = Me.AnnDetailsTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating Aniversary Details: " & ex.Message)
            End Try

        End If

        If Not IsNothing(PaySlipItemsList) Then
            PaySlipItemsList.WindowState = FormWindowState.Normal  ' Optional
            PaySlipItemsList.BringToFront() '  Optional
            Call CheckAnniversary(Me.EmpIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue)
        End If

        Call RefreshAnnDetList()
        Me.Close()

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

    Private Sub EmpIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpIDComboBox.SelectedIndexChanged

        If Me.EmpIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmpIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

    End Sub

    Private Sub AnniversaryBindingSource1_CurrentChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AnniversaryBindingSource.CurrentChanged

    End Sub
End Class