
Public Class EmpSalaryDialog

    Private _salaryID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property SalaryID() As Integer
        Get
            Return _salaryID
        End Get
        Set(ByVal value As Integer)
            _salaryID = value
        End Set

    End Property

#End Region

    Private Sub EmpSalaryDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpSalaryDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpCategoryTableAdapter.Fill(Me.MyDataSet.EmpCategory)
        Me.EmpScaleTableAdapter.Fill(Me.MyDataSet.EmpScale)
        Me.EmpHOSPTableAdapter.Fill(Me.MyDataSet.EmpHOSP)

        If _salaryID > 0 Then

            'tableadapter to refill the dialog fields
            Me.EmpSalaryTableAdapter.Fill(Me.MyDataSet.EmpSalary)

            With Me.EmpSalaryBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpSalary"
                .Filter = "EmpSalID = " & _salaryID.ToString()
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

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.CategoryIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Category"
            Me.CategoryIDComboBox.Focus()
            Exit Sub
        ElseIf Me.ScaleIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Scale"
            Me.ScaleIDComboBox.Focus()
            Exit Sub
        End If

        Dim SalaryRow As MainDataSet.EmpSalaryRow
        Dim rowsAffected As Integer = 0

        Call ResetFields()

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _salaryID = 0
        End If

        'check if it is a new record or edit
        If _salaryID = 0 Then 'new record
            SalaryRow = MyDataSet.EmpSalary.NewEmpSalaryRow()

            With SalaryRow

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .CategoryID = Me.CategoryIDComboBox.SelectedValue
                .ScaleID = Me.ScaleIDComboBox.SelectedValue
                .BasicSalary = Me.BasicSalaryTextBox.Text
                .PayInLieuOfNotice = Me.PayInLieuOfNoticeTextBox.Text
                .SeverancePay = Me.SeverancePayTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpSalary.AddEmpSalaryRow(SalaryRow)

            Try
                rowsAffected = Me.EmpSalaryTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Salary: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            SalaryRow = MyDataSet.EmpSalary.FindByEmpSalID(_salaryID)

            With SalaryRow

                .BeginEdit()

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .CategoryID = Me.CategoryIDComboBox.SelectedValue
                .ScaleID = Me.ScaleIDComboBox.SelectedValue
                .BasicSalary = Me.BasicSalaryTextBox.Text
                .PayInLieuOfNotice = Me.PayInLieuOfNoticeTextBox.Text
                .SeverancePay = Me.SeverancePayTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.EmpSalaryTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Salary: " & ex.Message)
            End Try

        End If

        Call RefreshEmpSalaryList()

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub BasicSalaryTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BasicSalaryTextBox.Leave
        FormatMe(BasicSalaryTextBox)
    End Sub

    Private Sub BasicSalaryTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BasicSalaryTextBox.TextChanged
        ValidateMe(BasicSalaryTextBox)
        If Not IsNumeric(Me.BasicSalaryTextBox.Text) Then Me.BasicSalaryTextBox.Text = 0
        If CDec(Me.BasicSalaryTextBox.Text) < 0 Then Me.BasicSalaryTextBox.Text = 0

    End Sub

    Private Sub PayInLieuOfNoticeTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayInLieuOfNoticeTextBox.Leave
        FormatMe(PayInLieuOfNoticeTextBox)
    End Sub

    Private Sub PayInLieuOfNoticeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayInLieuOfNoticeTextBox.TextChanged
        ValidateMe(PayInLieuOfNoticeTextBox)
        If Not IsNumeric(Me.PayInLieuOfNoticeTextBox.Text) Then Me.PayInLieuOfNoticeTextBox.Text = 0
        If CDec(Me.PayInLieuOfNoticeTextBox.Text) < 0 Then Me.PayInLieuOfNoticeTextBox.Text = 0

    End Sub

    Private Sub SeverancePayTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles SeverancePayTextBox.Leave
        FormatMe(SeverancePayTextBox)
    End Sub

    Private Sub SeverancePayTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SeverancePayTextBox.TextChanged
        ValidateMe(SeverancePayTextBox)
        If Not IsNumeric(Me.SeverancePayTextBox.Text) Then Me.SeverancePayTextBox.Text = 0
        If CDec(Me.SeverancePayTextBox.Text) < 0 Then Me.SeverancePayTextBox.Text = 0

    End Sub

    Private Sub ResetFields()

        FormatMe(BasicSalaryTextBox)
        FormatMe(PayInLieuOfNoticeTextBox)
        FormatMe(SeverancePayTextBox)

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

    Private Sub CategoryIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CategoryIDComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub ScaleIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ScaleIDComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
End Class