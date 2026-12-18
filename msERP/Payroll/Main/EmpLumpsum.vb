Imports System.Math

Public Class EmpLumpsum

#Region "Declarations"

    Private _LumpsumID As Integer
    Dim EmpID As Integer = 0
    Dim sal As Decimal = 0
    Dim emPeriod As Decimal = 0
    Dim leaveDays As Decimal = 0
    Dim prevDays As Decimal = 0
    Dim noticePay As Decimal = 0
    Dim severe As Decimal = 0
    Dim adv As Decimal = 0
    Dim cClosed As Boolean = False
    Dim payePaid As Decimal = 0
    Dim endYearID As Integer = 0
    Dim startYearID As Integer = 0
    Dim ends As Date = Now()
    Dim exits As Date = Now()

    Dim tCountryID As Integer = 0
    Dim tYearID As Integer = 0
    Dim conFstRate As Decimal = 0
    Dim conFstAmt As Decimal = 0
    Dim conFsndRate As Decimal = 0
    Dim conSndAmt As Decimal = 0
    Dim conSndRate As Decimal = 0
    Dim conThdRate As Decimal = 0
    Dim conThdAmt As Decimal = 0
    Dim conFthRate As Decimal = 0
    Dim conFthAmt As Decimal = 0
    Dim conFfthRate As Decimal = 0
    Dim conPersRelief As Decimal = 0
    Dim conPensionRate As Decimal = 0

    Dim firstPAYE As Decimal = 0
    Dim secondPAYE As Decimal = 0
    Dim thirdPAYE As Decimal = 0
    Dim fourthPAYE As Decimal = 0
    Dim fifthRate As Decimal = 0

    Dim LumpIDCol As Integer

    Dim dgr As Integer = 9
    Dim dgc As Integer = 10

    Dim dgArray(dgc, dgr)

#End Region

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property LumpsumID() As Integer
        Get
            Return _LumpsumID
        End Get
        Set(ByVal value As Integer)
            _LumpsumID = value
        End Set

    End Property

#End Region

    Private Sub EmpLumpsum_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub LumpsumDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'LumpIDCol = Me.EmpLumpsumDetailDataGridEmpLumpsumID.DisplayIndex

        'load the necessary tableadapters

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpLeaveTableAdapter.Fill(Me.MyDataSet.EmpLeave)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.EmpSalaryTableAdapter.Fill(Me.MyDataSet.EmpSalary)

        If _LumpsumID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpLumpsumTableAdapter.Fill(Me.MyDataSet.EmpLumpsum)
            Me.EmpLumpsumDetailBindingSource.Filter = "EmpLumpsumID = " & _LumpsumID.ToString()
            Me.EmpLumpsumDetailTableAdapter.Fill(Me.MyDataSet.EmpLumpsumDetail)

            With LumpsumBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpLumpsum"
                .Filter = "LumpsumID = " & _LumpsumID.ToString()
                .ResetBindings(True)
            End With

            Me.ComputeButton.Enabled = True
            Me.SaveButton.Enabled = True
            Me.PreviewButton.Enabled = True

            'Me.Text = Me.EmployeeIDComboBox.SelectedItem & "'s Lumpsum"
        Else

            Me.EmployeeIDComboBox.SelectedIndex = -1

            'Call GetConstants(1, 1)

            Me.ComputeButton.Enabled = False
            Me.SaveButton.Enabled = False
            Me.PreviewButton.Enabled = False

            If EmployeeTermination > 0 Then

                Me.EmployeeIDComboBox.SelectedValue = EmployeeTermination

            End If

        End If

        Call ResetValues()

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub ResetValues()

        FormatMe(Me.BasicPayTextBox)
        FormatMe(Me.DaysPMTextBox)
        FormatMe(Me.RatePDTextBox)
        FormatMe(Me.PAYETextBox)
        FormatMe(Me.TotalTextBox)
        FormatMe(Me.LeaveTextBox)
        FormatMe(Me.LeaveDaysTextBox)
        FormatMe(Me.GratuityMonthsTextBox)
        FormatMe(Me.GratuityTextBox)
        FormatMe(Me.NoticeTextBox)
        FormatMe(Me.CompensationTextBox)
        FormatMe(Me.AdvancePaidTextBox)
        FormatMe(Me.PAYEPaidTextBox)
        FormatMe(Me.BalanceTextBox)
        FormatMe(Me.AdvancePaidTextBox)

        'reset the datagridview
        'Dim r, c As Integer
        'Dim rw As Integer = Me.EmpLumpsumDetailDataGridView.RowCount
        'Dim cl As Integer = Me.EmpLumpsumDetailDataGridView.ColumnCount
        Dim fillYear As Integer = GetYearID(DatePart(DateInterval.Year, Date.Now())) ' + 5

        Dim newRow As Integer = 0

        If _LumpsumID > 0 Then

            'Get dgArray values from the table if it is edit
            Dim myRows As Array = Me.MyDataSet.EmpLumpsumDetail.Select("EmpLumpsumID = " & _LumpsumID.ToString())
            Dim myRow As MainDataSet.EmpLumpsumDetailRow

            For Each myRow In myRows

                With myRow

                    dgArray(0, newRow) = .EmpLumpsumDetailID
                    dgArray(1, newRow) = .EmpLumpsumID
                    dgArray(2, newRow) = .TaxYear
                    dgArray(3, newRow) = .TaxableIncome
                    dgArray(4, newRow) = .PAYESubmitted
                    dgArray(5, newRow) = .LumpsumIncome
                    dgArray(6, newRow) = .NewTaxableIncome
                    dgArray(7, newRow) = .NewPAYE
                    dgArray(8, newRow) = .PersRelief
                    dgArray(9, newRow) = .NetPAYE
                    dgArray(10, newRow) = .LastUpdated

                End With

                newRow += 1

                ' MessageBox.Show(dgArray(3, newRow).ToString())

            Next

            ''************ START :: Clear all the existing rows in the DGV before re-populating ***********
            'Dim rowCount As Integer = Me.EmpLumpsumDetailDataGridView.RowCount
            'Do While rowCount > 0
            '    Me.EmpLumpsumDetailDataGridView.Rows.Remove(Me.EmpLumpsumDetailDataGridView.CurrentRow)
            '    rowCount = Me.EmpLumpsumDetailDataGridView.RowCount
            'Loop
            ''************ END :: Clear all the existing rows in the DGV before re-populating ***********

            'For r = 0 To newRow 'dgr
            '    For c = 0 To 10 'dgc
            '        Me.EmpLumpsumDetailDataGridView.Rows.Add()
            '        EmpLumpsumDetailDataGridView(c, r).Value = dgArray(c, r)
            '        'MessageBox.Show(dgArray(c, r - 1).ToString() & " c = " & c.ToString() & " r = " & r.ToString())
            '        'DetailsDataGridView(2, 0).Value = 0
            '        'MessageBox.Show("dgv : " & DetailsDataGridView(c, r).Value.ToString())
            '    Next
            'Next

        End If
        '    ' Else

        '    ''Set dgArray values to zero and defaults if it is a new record
        '    'For r = 0 To 4 'dgr
        '    '    For c = 2 To 9 'dgc
        '    '        If c = 2 Then
        '    '            dgArray(c, r) = fillYear 'TaxYear
        '    '            'Me.EmpLumpsumDetailDataGridView(c, r).Value = fillYear
        '    '            fillYear -= 1
        '    '        ElseIf c = 10 Then
        '    '            dgArray(c, r) = Date.Now() 'LastUpdated
        '    '            'Me.EmpLumpsumDetailDataGridView(c, r).Value = Now()
        '    '        Else
        '    '            dgArray(c, r) = 0 '
        '    '            'Me.EmpLumpsumDetailDataGridView(c, r).Value = 0
        '    '        End If
        '    '    Next
        '    'Next

        'End If
        'Now fill the datagrid view

    End Sub

    Private Sub EmployeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

        'MessageBox.Show(Me.EmployeeIDComboBox.SelectedIndex.ToString())
        If Me.EmployeeIDComboBox.SelectedIndex > -1 Then
            EmpID = Me.EmployeeIDComboBox.SelectedValue
            'get the employees basic pay
            Call ResetValues()
            Call GetBasicNoticeSeverePays(EmpID)
            Call GetEmployeeDetails(EmpID)
            startYearID = GetYearID(DatePart(DateInterval.Year, Me.StartDateDateTimePicker.Value))
            endYearID = GetYearID(DatePart(DateInterval.Year, Me.EndDateDateTimePicker.Value))
            Call GetLeaveDays(EmpID)

            Call CalcRate()
            Call CalcGratuity()
            Call CalcLeave()
            Call GetConstants(1, 1)
            Call sumTotal()
            'Call CalcPAYE(EmpID, endYearID) 'also fills the DataGridView

            Me.ComputeButton.Enabled = True
            Me.SaveButton.Enabled = True
            Me.PreviewButton.Enabled = True

            'Me.Text = Me.EmployeeIDComboBox.SelectedItem + "'s Lumpsum"
            'MessageBox.Show(Me.EmployeeIDComboBox.SelectedText.ToString())

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        'Call ResetValues()
        'Now fill the array from the datagrid view
        Dim r As Integer = 0
        Dim c As Integer = 0
        Dim rowsAffected As Integer = 0
        Dim rowCount As Integer = Me.EmpLumpsumDetailDataGridView.RowCount
        Dim colCount As Integer = Me.EmpLumpsumDetailDataGridView.ColumnCount

        For r = 0 To rowCount - 1
            For c = 0 To colCount - 1
                dgArray(c, r) = EmpLumpsumDetailDataGridView(c, r).Value
            Next
        Next

        Dim MyNewID As Integer = 0
        Dim newRow As Integer = 0

        Dim EmpLumpsumRow As MainDataSet.EmpLumpsumRow
        Dim EmpLumpsumDetailRow As MainDataSet.EmpLumpsumDetailRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _LumpsumID = 0
        End If

        'check if it is a new record or edit
        If _LumpsumID = 0 Then 'new record
            EmpLumpsumRow = MyDataSet.EmpLumpsum.NewEmpLumpsumRow()

            With EmpLumpsumRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .Gratuity = GratuityTextBox.Text
                .Leave = LeaveTextBox.Text
                .LeaveDays = LeaveDaysTextBox.Text
                .Notice = NoticeTextBox.Text
                .Compensation = CompensationTextBox.Text
                .Balance = BalanceTextBox.Text
                .Total = TotalTextBox.Text
                .BasicPay = BasicPayTextBox.Text
                .DaysPM = DaysPMTextBox.Text
                .RatePD = RatePDTextBox.Text
                .PAYE = PAYETextBox.Text
                .PAYEPaid = PAYEPaidTextBox.Text
                .AdvancePaid = AdvancePaidTextBox.Text
                .ClosedContract = ClosedContractCheckBox.Checked
                .Closed = ClosedCheckBox.Checked
                .GratuityMonths = GratuityMonthsTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LumpsumDate = LumpsumDateDateTimePicker.Value
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpLumpsum.AddEmpLumpsumRow(EmpLumpsumRow)

            Try
                rowsAffected = Me.EmpLumpsumTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Creating Lumpsum: " & ex.Message)
            End Try

            MyNewID = EmpLumpsumRow.LumpsumID

            EmpLumpsumDetailRow = MyDataSet.EmpLumpsumDetail.NewEmpLumpsumDetailRow()

            Do Until newRow = rowCount - 1
                With EmpLumpsumDetailRow
                    .EmpLumpsumID = MyNewID
                    .TaxYear = dgArray(2, newRow)
                    .TaxableIncome = dgArray(3, newRow)
                    .LumpsumIncome = dgArray(4, newRow)
                    .PAYESubmitted = dgArray(5, newRow)
                    .NewTaxableIncome = dgArray(6, newRow)
                    .NewPAYE = dgArray(7, newRow)
                    .PersRelief = dgArray(8, newRow)
                    .NetPAYE = dgArray(9, newRow)
                    .LastUpdated = Date.Now()
                End With

                Me.EmpLumpsumDetailTableAdapter.Update(Me.MyDataSet)

                newRow += 1

            Loop

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            EmpLumpsumRow = MyDataSet.EmpLumpsum.FindByLumpsumID(_LumpsumID)

            With EmpLumpsumRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .Gratuity = GratuityTextBox.Text
                .Leave = LeaveTextBox.Text
                .LeaveDays = LeaveDaysTextBox.Text
                .Notice = NoticeTextBox.Text
                .Compensation = CompensationTextBox.Text
                .Balance = BalanceTextBox.Text
                .Total = TotalTextBox.Text
                .BasicPay = BasicPayTextBox.Text
                .DaysPM = DaysPMTextBox.Text
                .RatePD = RatePDTextBox.Text
                .PAYE = PAYETextBox.Text
                .PAYEPaid = PAYEPaidTextBox.Text
                .AdvancePaid = AdvancePaidTextBox.Text
                .ClosedContract = ClosedContractCheckBox.Checked
                .Closed = ClosedCheckBox.Checked
                .GratuityMonths = GratuityMonthsTextBox.Text
                .StartDate = StartDateDateTimePicker.Value
                .EndDate = EndDateDateTimePicker.Value
                .LumpsumDate = LumpsumDateDateTimePicker.Value
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmpLumpsumTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Lumpsum: " & ex.Message)
            End Try


            Do Until newRow = rowCount - 1

                EmpLumpsumDetailRow = MyDataSet.EmpLumpsumDetail.FindByEmpLumpsumDetailID(dgArray(0, newRow))

                With EmpLumpsumDetailRow
                    'MessageBox.Show(dgArray(0, newRow).ToString() & " " & dgArray(1, newRow).ToString())

                    .EmpLumpsumID = 1 '_LumpsumID 'dgArray(1, newRow)
                    .TaxYear = dgArray(2, newRow)
                    .TaxableIncome = dgArray(3, newRow)
                    .LumpsumIncome = dgArray(4, newRow)
                    .PAYESubmitted = dgArray(5, newRow)
                    .NewTaxableIncome = dgArray(6, newRow)
                    .NewPAYE = dgArray(7, newRow)
                    .PersRelief = dgArray(8, newRow)
                    .NetPAYE = dgArray(9, newRow)
                    .LastUpdated = Date.Now()
                End With

                rowsAffected = Me.EmpLumpsumTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

                newRow += 1

            Loop

        End If

        'Me.Validate()
        'Me.EmpLumpsumDetailBindingSource.EndEdit()
        'Me.EmpLumpsumDetailTableAdapter.Update(Me.MyDataSet.EmpLumpsumDetail)
        Call OpenChildForm(PayrollOptions)

        Call RefreshEmpLumpsumList()
        Me.Close()

    End Sub

#Region "GetValues - from database tables"

    Private Sub GetConstants(ByVal tCountryID As Integer, ByVal tYearID As Integer)

        'Get constants from the Constants table
        Try
            'select all the records in the table and 
            Dim sqlSelect As String = "CountryID = " & tCountryID.ToString() & " AND TaxYearID = " & tYearID.ToString()
            Dim aOption As Array = MyDataSet.Constant.Select(sqlSelect)
            'put them in array or rows
            Dim sOption As MainDataSet.ConstantRow

            'loop them in a
            For Each sOption In aOption
                With sOption

                    conPersRelief = .PersonalRelief
                    conFstAmt = .firstAmtpa
                    conSndRate = .secondRate
                    conSndAmt = .secondAmtpa
                    conThdRate = .thirdRate
                    conThdAmt = .thirdAmtpa
                    conFthRate = .fourthRate
                    conFthAmt = .fourthAmtpa
                    conFfthRate = .fifthRate

                    conPensionRate = .maxPensionRate
                    'MessageBox.Show(conWatch.ToString() & " " & conGarden.ToString())
                End With
            Next

            firstPAYE = Round((conFstRate) * conFstAmt, 0, MidpointRounding.AwayFromZero)
            secondPAYE = Round((conSndRate) * (conSndAmt - conFstAmt), 0, MidpointRounding.AwayFromZero)
            thirdPAYE = Round((conThdRate) * (conThdAmt - conSndAmt), 0, MidpointRounding.AwayFromZero)
            fourthPAYE = Round((conFthRate) * (conFthAmt - conThdAmt), 0, MidpointRounding.AwayFromZero)
            fifthRate = conFfthRate

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & vbCr & ex.Message, MsgBoxStyle.OkOnly, "Get Constants Error!")
        End Try

    End Sub

    Private Function GetYearID(ByVal myYear As Integer)

        Dim myYearID As Integer = 0

        Try

            Dim myArrays() = Me.MyDataSet.PayrollYear.Select("PayrollYear = " & myYear)
            Dim myArray As MainDataSet.PayrollYearRow

            For Each myArray In myArrays
                With myArray
                    myYearID = .YearID
                End With
            Next

            myYear = 0

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & vbCr & ": " & ex.Message, MsgBoxStyle.OkOnly, "Get YearID Error!")
        End Try

        Return myYearID

    End Function

    Private Sub GetBasicNoticeSeverePays(ByVal empID As Integer)

        Try
            'select all the records in the table and 
            Dim myArrays As Array = Me.MyDataSet.EmpSalary.Select("EmployeeID = " & empID.ToString())

            'put them in array or rows
            Dim myArray As MainDataSet.EmpSalaryRow

            'loop them 
            For Each myArray In myArrays
                With myArray
                    sal = .BasicSalary
                    noticePay = .PayInLieuOfNotice
                    severe = .SeverancePay
                End With
            Next

            Me.BasicPayTextBox.Text = sal
            Me.DaysPMTextBox.Text = "24.00"
            FormatMe(Me.BasicPayTextBox)

            Me.NoticeTextBox.Text = noticePay
            FormatMe(Me.NoticeTextBox)

            Me.CompensationTextBox.Text = severe
            FormatMe(Me.CompensationTextBox)

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Basic Pay Error!")
        End Try

    End Sub

    ''' <summary>
    ''' Calculates PAYE prev, due, Relief, Taxable income prev, due, notice, severe, gratuity, ex-gratia
    ''' </summary>
    ''' <param name="empID"></param>
    ''' <param name="yearID"></param>
    ''' <remarks></remarks>
    Private Sub CalcPAYE(ByVal empID As Integer, ByVal yearID As Integer)

        Dim i As Integer = 0

        'reset controls that will get new values
        Me.PAYETextBox.Text = 0
        Me.PAYEPaidTextBox.Text = 0
        'these variables need to be reset to 0 at the start of each loop
        Dim oldTaxableIncome As Decimal = 0
        Dim newTaxableIncome As Decimal = 0

        Dim PAYEPaid As Decimal = 0
        Dim PAYEDue As Decimal = 0

        Dim noticePart As Decimal = CDec(Me.NoticeTextBox.Text)

        Dim annualLumpsum As Decimal = 0
        If CDec(Me.GratuityMonthsTextBox.Text) >= 12 Then
            annualLumpsum = CDec(Me.BasicPayTextBox.Text) * 12
        Else
            annualLumpsum = CDec(Me.GratuityTextBox.Text)
        End If

        Dim exGratia As Decimal = 0
        Dim balance As Decimal = CDec(Me.GratuityTextBox.Text)
        Dim severePay As Decimal = CDec(Me.CompensationTextBox.Text)

        '******************START :: Get the number of rows needed for the DGV*****************
        Dim cYears As Decimal
        If Me.TotalTextBox.Text > 0 Then

            cYears = System.Math.Ceiling(CDec(Me.TotalTextBox.Text) / annualLumpsum)

        Else
            cYears = 0.0
        End If
        Dim empYears As Integer = _
         System.Math.Ceiling(DateDiff(DateInterval.Year, Me.StartDateDateTimePicker.Value, _
         Me.EndDateDateTimePicker.Value)) + 1
        Dim rows As Integer = System.Math.Min(cYears, empYears)
        rows = System.Math.Min(rows, 5)

        Dim compRows As Integer = 0
        Dim lumpsumYearID As Integer = GetYearID(DatePart(DateInterval.Year, Me.LumpsumDateDateTimePicker.Value))

        If Me.CompensationTextBox.Text > 0 Then
            If cClosed = True Then
                compRows = 3
            Else
                Dim afterPeriod As Integer = DateDiff(DateInterval.Year, Me.LumpsumDateDateTimePicker.Value, ends)
                If afterPeriod > 5 Then
                    Dim results As DialogResult
                    results = MessageBox.Show("Sorry, limit of contracts terminated before end is 5 years" & _
                    vbCr & vbCr & "Please check this employee's details if dates for end of contract were correctly entered and try again", "Contract Date Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Return
                Else
                    compRows = afterPeriod
                End If
            End If
        End If

        yearID = yearID + compRows
        Dim iRows As Integer = rows + compRows
        '******************END :: Get the number of rows needed for the DGV*****************

        '************ START :: Clear all the existing rows in the DGV before re-populating ***********
        Dim rowCount As Integer = Me.EmpLumpsumDetailDataGridView.RowCount
        Do While rowCount > 0
            Me.EmpLumpsumDetailDataGridView.Rows.Remove(Me.EmpLumpsumDetailDataGridView.CurrentRow)
            rowCount = Me.EmpLumpsumDetailDataGridView.RowCount
        Loop
        '************ END :: Clear all the existing rows in the DGV before re-populating ***********

        Do While i < iRows 'PAYE paid since employment upto 5 years ago

            'these variables need to be reset to 0 at the start of each loop
            oldTaxableIncome = 0
            newTaxableIncome = 0

            PAYEPaid = 0
            PAYEDue = 0

            Dim sqlString As String = "EmployeeID = " & empID & " AND YearID = " & yearID
            Dim myArrays() = Me.MyDataSet.PayslipItems.Select(sqlString)
            Dim myArray As MainDataSet.PayslipItemsRow

            For Each myArray In myArrays
                With myArray
                    oldTaxableIncome = .TaxableIncome
                    PAYEPaid = .PAYE
                End With
            Next

            'start creating rows in the datagridview
            Me.EmpLumpsumDetailDataGridView.Rows.Add()
            'now start filling the datagridview
            'the first two columns, PK(0) and FK(1) will be filled when saving the record
            'Me.EmpLumpsumDetailDataGridView(0, i).Value = dgArray(0, i)
            Me.EmpLumpsumDetailDataGridView(1, i).Value = _LumpsumID 'dgArray(1, i)
            Me.EmpLumpsumDetailDataGridView(2, i).Value = yearID 'TaxYear

            Me.EmpLumpsumDetailDataGridView(3, i).Value = oldTaxableIncome 'old Taxable Income
            Me.EmpLumpsumDetailDataGridView(4, i).Value = PAYEPaid 'old PAYE

            'Get the annual lumpsum figure
            'or the balance if the YearID = startYearID, or YearID is fifth Year
            If yearID <= lumpsumYearID Then

                If CDec(Me.GratuityMonthsTextBox.Text) >= 12 Then
                    annualLumpsum = CDec(Me.BasicPayTextBox.Text) * 12
                Else
                    annualLumpsum = CDec(Me.GratuityTextBox.Text)
                End If

                If balance > annualLumpsum Then
                    annualLumpsum = annualLumpsum
                Else
                    annualLumpsum = balance
                End If

                If yearID = lumpsumYearID - 4 Then
                    annualLumpsum = balance
                End If

                If yearID = lumpsumYearID Then
                    exGratia = CDec(Me.BalanceTextBox.Text)
                Else
                    exGratia = 0
                End If

            Else
                annualLumpsum = 0
            End If
            balance = balance - annualLumpsum

            '***********************Begin Notice Pay *************************
            'Pay in Liue of Notice is calculated in the period immediately after termination
            'therefore it should be added to the annualLumpsum for current or future period
            Dim noticeLumpsum As Decimal = 0
            If CDec(Me.NoticeTextBox.Text) > 0 AndAlso yearID = lumpsumYearID Then
                noticeLumpsum = noticePay
            End If
            '***********************End Notice Pay *************************

            '***********************Begin Leave Pay *************************
            'Leave Pay is to be paid and taxed in the year the leave was due
            Dim leaveLumpsum As Decimal = 0

            If CDec(Me.LeaveTextBox.Text) > 0 AndAlso yearID = lumpsumYearID Or yearID = lumpsumYearID - 1 Then

                Dim prevLeave As Decimal = 0

                If prevDays > 0 Then
                    prevLeave = CDec(prevDays / leaveDays * Me.LeaveTextBox.Text)
                Else
                    prevLeave = 0.0
                End If

                If yearID = lumpsumYearID Then
                    leaveLumpsum = CDec(Me.LeaveTextBox.Text - prevLeave)
                End If

                If yearID = lumpsumYearID - 1 Then
                    leaveLumpsum = prevLeave
                End If

            End If
            '***********************End Leave Pay *************************

            '***********************Begin Compensation Pay *************************
            'Where the contract is for a specified term, amount received as compensation on 
            'termination of contract shall be deemed to have accrued evenly and assessed over the unexpired period.
            Dim severeLumpsum As Decimal = 0
            If severePay > 0 Then
                If yearID > lumpsumYearID Then
                    severeLumpsum = CDec(Me.CompensationTextBox.Text / compRows)
                End If
                severePay = severePay - severeLumpsum
            End If
            '***********************End Notice Pay *************************

            'Annual Lumpsum
            Dim taxableLumpsum As Decimal = _
            annualLumpsum + _
            exGratia + _
            noticeLumpsum + _
            leaveLumpsum + _
            severeLumpsum

            Me.EmpLumpsumDetailDataGridView(5, i).Value = taxableLumpsum

            'New Taxable Income
            newTaxableIncome = oldTaxableIncome + taxableLumpsum
            Me.EmpLumpsumDetailDataGridView(6, i).Value = newTaxableIncome 'new Taxable Income

            Select Case newTaxableIncome

                Case Is > CDec(conFthAmt)

                    PAYEDue = firstPAYE + secondPAYE + thirdPAYE + fourthPAYE + _
                Round((fifthRate * (newTaxableIncome - conFthAmt)), 0, MidpointRounding.AwayFromZero)

                Case Is > CDec(conThdAmt)

                    PAYEDue = firstPAYE + secondPAYE + thirdPAYE + _
                   Round((conFthRate * (newTaxableIncome - conThdAmt)), 0, MidpointRounding.AwayFromZero)

                Case Is > CDec(conSndAmt)

                    PAYEDue = firstPAYE + secondPAYE + _
                   Round((conThdRate * (newTaxableIncome - conSndAmt)), 0, MidpointRounding.AwayFromZero)

                Case Is > CDec(conFstAmt)

                    PAYEDue = firstPAYE + _
                    Round((conSndRate * (newTaxableIncome - conFstAmt)), 0, MidpointRounding.AwayFromZero)

            End Select
            Me.EmpLumpsumDetailDataGridView(7, i).Value = PAYEDue

            If yearID <= lumpsumYearID AndAlso newTaxableIncome > 0 Then
                Me.EmpLumpsumDetailDataGridView(8, i).Value = conPersRelief
            End If

            'Net PAYE Calculation
            Me.EmpLumpsumDetailDataGridView(9, i).Value = _
            PAYEDue - conPersRelief
            Me.EmpLumpsumDetailDataGridView(10, i).Value = Date.Now()

            'MessageBox.Show("Annual Lumpsum : " & annualLumpsum.ToString() & vbCr & _
            '"Leave Pay : " & leaveLumpsum.ToString() & vbCr & _
            '"Ex-Gratia : " & exGratia.ToString() & vbCr & _
            '"Notice Pay : " & noticeLumpsum.ToString() & vbCr & _
            '"PAYE Due : " & PAYEDue.ToString() & vbCr & _
            '"Personal Relief : " & conPersRelief.ToString() & vbCr & _
            '"Severe Pay : " & severeLumpsum.ToString(), _
            '"Values for year " & yearID.ToString() & ", Round " & i.ToString())

            yearID -= 1
            i += 1
            'iRows -= 1

            Me.PAYEPaidTextBox.Text += PAYEPaid
            Me.PAYETextBox.Text += PAYEDue

        Loop

        FormatMe(Me.PAYEPaidTextBox)
        FormatMe(Me.PAYETextBox)

    End Sub

    ''' <summary>
    ''' Get Date Employed, Type of Contract, Date of Termination
    ''' </summary>
    ''' <param name="empID"></param>
    ''' <remarks></remarks>
    Private Sub GetEmployeeDetails(ByVal empID As Integer)

        Try

            'select all the records in the table and 
            Dim myRows As Array = Me.MyDataSet.Employee.Select("EmployeeID = " & empID.ToString())
            Dim myRow As MainDataSet.EmployeeRow

            Dim dat As Date = Now()

            'loop them in a
            For Each myRow In myRows
                With myRow
                    dat = .DateEmployed
                    cClosed = .ClosedContract
                    ends = .DateEnding

                    If .DateExited > Date.Now() Then
                        exits = Date.Now()
                    Else
                        exits = .DateExited
                    End If

                End With
            Next

            Me.StartDateDateTimePicker.Value = dat
            'startYearID = GetYearID(DatePart(DateInterval.Year, dat))
            emPeriod = DateDiff(DateInterval.Month, dat, Now())
            Me.GratuityMonthsTextBox.Text = emPeriod
            FormatMe(Me.GratuityMonthsTextBox)
            'MessageBox.Show(emPeriod.ToString())
        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Start Date Error!")
        End Try

    End Sub

    Private Sub GetLeaveDays(ByVal empID As Integer)

        Try

            'select all the records in the table and 
            Dim rowsArray As Array = Me.MyDataSet.EmpLeave.Select("EmployeeID = " & empID.ToString())
            Dim myRow As MainDataSet.EmpLeaveRow

            'loop them in a
            For Each myRow In rowsArray
                With myRow
                    leaveDays = .DaysDue
                    prevDays = .DaysBF
                End With
            Next

            Me.LeaveDaysTextBox.Text = leaveDays
            FormatMe(Me.LeaveDaysTextBox)

            'MessageBox.Show(emPeriod.ToString())
        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Leave Days Error!")
        End Try

    End Sub

#End Region

#Region "TextBoxChanges"

    Private Sub DaysPMTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DaysPMTextBox.Leave

        If Me.DaysPMTextBox.Text = "" Then
            Me.DaysPMTextBox.Text = "0.00"
        Else
            Dim fig As Decimal = Me.DaysPMTextBox.Text
            If fig = 0 Then
                Me.DaysPMTextBox.Text = "0.00"
            Else
                Dim myMod As Decimal = Me.DaysPMTextBox.Text Mod 0.05D

                If myMod >= 0 AndAlso myMod < 0.025 Then
                    fig = System.Math.Round((fig - myMod), 2, MidpointRounding.AwayFromZero)
                ElseIf myMod >= 0.025 Then
                    fig = System.Math.Round((fig - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
                End If
                'MessageBox.Show(sal.ToString())
                Me.DaysPMTextBox.Text = fig.ToString("###,###.00")
            End If

        End If

        Call CalcRate()
        Call CalcLeave()
        Call sumTotal()

    End Sub

    Private Sub DaysPMTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DaysPMTextBox.TextChanged

        Dim text As TextBox = Me.DaysPMTextBox
        ValidateMe(text)
        If Me.DaysPMTextBox.Text <> "" Then
            If Me.DaysPMTextBox.Text > 30 Then
                MessageBox.Show("Sorry, Accounting month cannot have more than 30 days" & vbCr & _
                "Please enter a lower value", "Accounting Month Error")
                Me.DaysPMTextBox.Text = "30.00"
            End If
        End If

    End Sub

    Private Sub BasicPayTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BasicPayTextBox.Leave

        FormatMe(Me.BasicPayTextBox)

        Call CalcRate()
        Call CalcLeave()
        Call CalcGratuity()
        Call sumTotal()

    End Sub

    Private Sub BasicPayTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BasicPayTextBox.TextChanged

        ValidateMe(Me.BasicPayTextBox)

    End Sub

    Private Sub NoticeTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles NoticeTextBox.Leave

        FormatMe(Me.NoticeTextBox)
        Call sumTotal()

    End Sub

    Private Sub NoticeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NoticeTextBox.TextChanged
        Call ValidateMe(Me.NoticeTextBox)
    End Sub

    Private Sub CompensationTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CompensationTextBox.Leave
        Call FormatMe(Me.CompensationTextBox)
        Call sumTotal()
    End Sub

    Private Sub CompensationTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompensationTextBox.TextChanged
        Call ValidateMe(Me.CompensationTextBox)
    End Sub

    Private Sub BalanceTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BalanceTextBox.Leave

        Call FormatMe(Me.BalanceTextBox)
        Call sumTotal()

    End Sub

    Private Sub BalanceTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalanceTextBox.TextChanged
        Call ValidateMe(Me.BalanceTextBox)
    End Sub

    Private Sub AdvancePaidTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AdvancePaidTextBox.Leave

        Call FormatMe(Me.AdvancePaidTextBox)
        Call sumTotal()

    End Sub

    Private Sub AdvancePaidTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdvancePaidTextBox.TextChanged
        Call ValidateMe(Me.AdvancePaidTextBox)
    End Sub

    Private Sub PAYEPaidTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PAYEPaidTextBox.Leave

        Call FormatMe(Me.PAYEPaidTextBox)
        Call sumTotal()

    End Sub

    Private Sub PAYEPaidTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PAYEPaidTextBox.TextChanged
        Call ValidateMe(Me.PAYEPaidTextBox)
    End Sub

    Private Sub GratuityMonthsTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles GratuityMonthsTextBox.Leave

        Call FormatMe(Me.GratuityMonthsTextBox)
        Call CalcGratuity()
        Call sumTotal()

    End Sub

    Private Sub GratuityMonthsTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GratuityMonthsTextBox.TextChanged

        ValidateMe(Me.GratuityMonthsTextBox)

        If Me.GratuityMonthsTextBox.Text > emPeriod Then
            MessageBox.Show("Sorry, the employee has worked for only " & emPeriod.ToString() & _
            " months." & vbCr & vbCr & _
            "Please enter a lower value", "Gratuity Period Error")
        End If

    End Sub

    Private Sub LeaveDaysTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles LeaveDaysTextBox.Leave

        Call FormatMe(Me.LeaveDaysTextBox)
        Call CalcLeave()
        Call sumTotal()

    End Sub

    Private Sub LeaveDaysTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveDaysTextBox.TextChanged

        ValidateMe(Me.LeaveDaysTextBox)

        If Me.LeaveDaysTextBox.Text > leaveDays Then
            MessageBox.Show("Sorry, the employee has only " & leaveDays.ToString() & " leave days due " & _
            vbCr & vbCr & _
            "Please enter a lower value", "Leave Days Error")
        End If

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        endYearID = GetYearID(DatePart(DateInterval.Year, Me.EndDateDateTimePicker.Value))

    End Sub

#End Region

#Region "Calculations"

    Private Sub CalcRate()

        FormatMe(Me.DaysPMTextBox)
        FormatMe(Me.BasicPayTextBox)
        Me.RatePDTextBox.Text = Me.BasicPayTextBox.Text / Me.DaysPMTextBox.Text
        FormatMe(Me.RatePDTextBox)

    End Sub

    Private Sub CalcGratuity()

        FormatMe(Me.GratuityMonthsTextBox)
        FormatMe(Me.BasicPayTextBox)
        Me.GratuityTextBox.Text = Me.BasicPayTextBox.Text * Me.GratuityMonthsTextBox.Text
        FormatMe(Me.GratuityTextBox)

    End Sub

    Private Sub CalcLeave()

        FormatMe(Me.LeaveDaysTextBox)
        FormatMe(Me.RatePDTextBox)
        Me.LeaveTextBox.Text = Me.LeaveDaysTextBox.Text * Me.RatePDTextBox.Text
        FormatMe(Me.LeaveTextBox)

    End Sub

    Private Sub ComputeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComputeButton.Click

        Call Compute()

    End Sub

    Private Sub Compute()

        Call CalcRate()
        Call CalcLeave()
        Call CalcGratuity()
        Call sumTotal()

        'Dim rowCount As Integer = Me.EmpLumpsumDetailDataGridView.RowCount

        'Do While rowCount > 0
        '    Me.EmpLumpsumDetailDataGridView.Rows.Remove()
        '    rowCount -= 1
        'Loop
        Call CalcPAYE(EmpID, GetYearID(DatePart(DateInterval.Year, Me.EndDateDateTimePicker.Value)))

    End Sub

    Private Sub sumTotal()

        Try
            Me.TotalTextBox.Text = _
            CDec(Me.GratuityTextBox.Text) + _
            CDec(Me.LeaveTextBox.Text) + _
            CDec(Me.NoticeTextBox.Text) + _
            CDec(Me.CompensationTextBox.Text) + _
            CDec(Me.BalanceTextBox.Text) - _
            CDec(Me.AdvancePaidTextBox.Text)

            FormatMe(Me.TotalTextBox)

        Catch ex As Exception
            MessageBox.Show(ex, "Total Error")
        End Try

    End Sub

#End Region

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

End Class