Public Class EmpHELBDialog

    Private _HELBID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property HELBID() As Integer
        Get
            Return _HELBID
        End Get
        Set(ByVal value As Integer)
            _HELBID = value
        End Set

    End Property

#End Region

    Private Sub EmpHELBDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpHELBDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub EmpHELBDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)

        If _HELBID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)

            With EmpHELBBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpHELB"
                .Filter = "HELBID = " & _HELBID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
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

        FormatMe(RepaymentpmTextBox)
        FormatMe(LoanBalTextBox)
       
    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.UniversityTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify University Name"
            Me.UniversityTextBox.Focus()
            Exit Sub
        End If

        FormatMe(RepaymentpmTextBox)
        FormatMe(LoanBalTextBox)

        Dim CountryID As Integer = 1
        Dim tYearID As Integer = 1
        Dim minHELBAmt As Double = 0
        'MessageBox.Show(CountryID.ToString())
        Try
            'select all the records in the table and 
            Dim sqlSelect As String = "CountryID = " & CountryID '& " AND TaxYearID = " & tYearID.ToString()
            Dim aOption As Array = Me.MyDataSet.Constant.Select(sqlSelect)
            'put them in array or rows
            Dim sOption As MainDataSet.ConstantRow

            'loop them in a

            For Each sOption In aOption
                With sOption
                    minHELBAmt = .minHELB
                End With
            Next

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Get Constants Error!")
        End Try

        If RepaymentpmTextBox.Text = "" Then RepaymentpmTextBox.Text = 0
        If RepaymentpmTextBox.Text < minHELBAmt Then

            'Do While due < minHELBAmt
            Dim result As DialogResult
            result = MessageBox.Show("The HELB repayment amount entered is less than the authorised min Amount (Ksh" & minHELBAmt.ToString() & ")." & vbCrLf & "Please make adjustment to this record", "HELB alert", MessageBoxButtons.YesNo, MessageBoxIcon.Information)

            If result = Windows.Forms.DialogResult.No Then
                Call SaveHELB()
            Else
                Me.Hide()
                Call EditEmpHELB(Me.EmployeeIDComboBox.SelectedValue)
                Me.BringToFront()
                Me.RepaymentpmTextBox.Focus()
            End If
        Else
            Call SaveHELB()
        End If

    End Sub

    Private Sub SaveHELB()

        Call ResetFields()

        Dim EmpHELBRow As MainDataSet.EmpHELBRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _HELBID = 0
        End If 'check if it is a new record or edit

        If _HELBID = 0 Then 'new record

            EmpHELBRow = MyDataSet.EmpHELB.NewEmpHELBRow()

            With EmpHELBRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = 14
                .HELBNo = HELBNoTextBox.Text
                .University = UniversityTextBox.Text
                .StartYear = StartYearDateTimePicker.Value
                .EndYear = EndYearDateTimePicker.Value
                .LoanBal = LoanBalTextBox.Text
                .AmtPaid = AmtPaidTextBox.Text
                .Repaymentpm = RepaymentpmTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpHELB.AddEmpHELBRow(EmpHELBRow)

            Try
                rowsAffected = Me.EmpHELBTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()

                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating HELB: " & ex.Message)
            End Try

        Else

            EmpHELBRow = MyDataSet.EmpHELB.FindByHELBID(_HELBID)

            With EmpHELBRow
                .BeginEdit()
                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .PayeeID = 2
                .HELBNo = HELBNoTextBox.Text
                .University = UniversityTextBox.Text
                .StartYear = StartYearDateTimePicker.Value
                .EndYear = EndYearDateTimePicker.Value
                .LoanBal = LoanBalTextBox.Text
                .AmtPaid = AmtPaidTextBox.Text
                .Repaymentpm = RepaymentpmTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpHELBTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()

                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating HELB: " & ex.Message)
            End Try

        End If

        '  If the instance still exists... (ie. it's Not Nothing)
        If Not IsNothing(PaySlip) Then
            PaySlip.WindowState = FormWindowState.Normal  ' Optional
            PaySlip.BringToFront() '  Optional
        End If

        PaySlip.EmpHELBTableAdapter.Fill(PaySlip.MyDataSet.EmpHELB)
        Call PaySlip.GetEmployeeOptions(Me.EmployeeIDComboBox.SelectedValue)
        Call PaySlip.InitialHELB(Me.EmployeeIDComboBox.SelectedValue)

        Call RefreshEmpHELBList()
        Me.Close()

    End Sub


    Private Sub LoanBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles LoanBalTextBox.Leave
        FormatMe(LoanBalTextBox)
    End Sub

    Private Sub LoanBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoanBalTextBox.TextChanged

        ValidateMe(LoanBalTextBox)
        If Not IsNumeric(Me.LoanBalTextBox.Text) Then Me.LoanBalTextBox.Text = 0
        If CDec(Me.LoanBalTextBox.Text) < 0 Then Me.LoanBalTextBox.Text = 0

    End Sub

    Private Sub RepaymentpmTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RepaymentpmTextBox.Leave
        FormatMe(RepaymentpmTextBox)
    End Sub

    Private Sub RepaymentpmTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RepaymentpmTextBox.TextChanged

        ValidateMe(RepaymentpmTextBox)
        If Not IsNumeric(Me.RepaymentpmTextBox.Text) Then Me.RepaymentpmTextBox.Text = 0
        If CDec(Me.RepaymentpmTextBox.Text) < 0 Then Me.RepaymentpmTextBox.Text = 0

    End Sub

    Private Sub AmtPaidTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AmtPaidTextBox.Leave
        FormatMe(AmtPaidTextBox)
    End Sub

    Private Sub AmtPaidTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AmtPaidTextBox.TextChanged
        ValidateMe(AmtPaidTextBox)
    End Sub

    Private Sub ResetFields()

        FormatMe(LoanBalTextBox)
        FormatMe(RepaymentpmTextBox)
        FormatMe(AmtPaidTextBox)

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

    Private Sub UniversityTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UniversityTextBox.TextChanged

        MainMDI.StatusLabel.Text = "Ready"

    End Sub
End Class