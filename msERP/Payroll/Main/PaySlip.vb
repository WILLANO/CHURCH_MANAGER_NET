Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Windows.Forms
Imports System.ComponentModel

Imports System.Data.OleDb
Imports System.Math
Imports System.Text.RegularExpressions
'Imports Microsoft.Office.Interop
Imports Microsoft.VisualBasic.Strings

Public Class PaySlip

    ''' <summary>
    ''' An arraylist containing
    ''' all attachments
    ''' </summary>
    ''' <remarks></remarks>
    Dim allAttachments As ArrayList

    Dim toAddress As String
    Dim fromAddress As String
    Dim emailSubject As String
    Dim emailBody As String
    Dim attachedFile As String

    Dim attach As String = ""

    Private _slipID As Integer
    Private _employeeID As Integer

    Dim frmShown As Boolean = False
    Dim frmClosing As Boolean = False

    Dim currHELB As Double = 0.0

#Region "Journal"

    'Journal
    Dim isNew As Boolean = True
    Dim myJID As Integer
    Dim dtd As Date = Date.Today()
    Dim jNo As String = "Ref"
    Dim PONo As String = ""
    Dim chqNo As String = ""
    Dim ttpID As Integer
    Dim actID As Integer
    Dim mainActID As Integer
    Dim undepGp As Boolean = False
    Dim depTo As Boolean = True
    Dim depToID As Integer = 0
    Dim DrCrID As Integer
    Dim tAmt As Double = 0.0
    Dim suppID As Integer = 0
    Dim custID As Integer = 0
    Dim tenID As Integer = 0
    Dim lldID As Integer = 0
    Dim amtpd As Double = 0.0
    Dim bal As Double = 0.0
    Dim amtdue As Double = 0.0
    Dim credits As Double = 0.0
    Dim pymt As Double = 0.0
    Dim nameID As Integer
    Dim tblID As Integer = 2
    Dim tblName As String = "Supplier"
    Dim clsID As Integer = 1
    Dim pymthID As Integer
    Dim address As String = ""
    Dim memo As String = ""
    Dim cusMsg As String = ""
    Dim billRcd As Boolean = False
    Dim billed As Boolean = False
    Dim credit As Boolean = False
    Dim incVAT As Boolean = False
    Dim toPrint As Boolean = False
    Dim unDep As Boolean = False
    Dim delvd As Boolean = True
    Dim paid As Boolean = False
    Dim void As Boolean = False
    Dim refund As Boolean = False
    Dim refunded As Boolean = False
    Dim reconciled As Boolean = False
    Dim opening As Boolean = False
    Dim posted As Boolean = True
    Dim active As Boolean = True
    Dim FYclose As Boolean = False
    Dim ConvJID As Integer = 0
    Dim Conv As Boolean = False
    Dim ExchRate As Double = 1.0
    Dim linkedto As Integer = 0
    Dim Curr As Integer = 0

    'BS
    Dim myBSID As Integer = 0
    Dim jID As Integer
    Dim itemID As Integer = 38 'Rental Service
    Dim desc As String = ""
    Dim quan As Double = 0.0
    Dim rate As Double = 0.0
    Dim amt As Double = 0.0
    Dim taxID As Integer = 0
    Dim taxAmt As Double
    Dim ItmactID As Integer = 48 'Rental Income

    'ActPost
    Dim jBSID As Integer
    Dim jPLID As Integer
    Dim dated As Date = Date.Today()
    Dim PostactID As Integer

    Dim InvNewID As Integer
    Dim PayNewID As Integer
    Dim RefNo As String
    Dim InvNo As String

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

    Public Property SlipID() As Integer
        Get
            Return _slipID
        End Get
        Set(ByVal value As Integer)
            _slipID = value
        End Set
    End Property

    Public Property EmployeeID() As Integer
        Get
            Return _employeeID
        End Get
        Set(ByVal value As Integer)
            _employeeID = value
        End Set

    End Property

#End Region

#Region "ConstantVariablesDeclaration"

    Dim tCountryID As Integer
    Dim tYearID As Integer
    'the Variable and the Database Field it will be picking from
    Dim conPersRelief As Decimal = 0 'PersonalRelief (1,164)
    Dim conInsureRelief As Decimal = 0 'InsuranceRelief (600)
    Dim conPerdiemRate As Decimal = 0 'perdiemRate (2,000)
    Dim conOtherInsureAmt As Decimal = 0 'maxPersLifeEducInsurePrem (20,000)
    Dim conOtherInsureRate As Decimal = 0 'maxPersLifeEducInsureRate (5%)
    Dim conOtherStart As Date 'PersLifeEducStart (1/1/2003)
    Dim conPensionAmt As Decimal = 0 '
    Dim conPensionRate As Decimal = 0
    Dim conMinWageAmt As Decimal = 0
    Dim conMinTaxableSal As Decimal = 0
    Dim conMinNSSFAmt As Decimal = 0
    Dim conMinNSSFRate As Decimal = 0
    Dim conMinNHIFAmt As Decimal = 0
    Dim conMinHELBAmt As Decimal = 0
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
    Dim conMaxInKind As Decimal = 0
    Dim conMaxPerDiem As Decimal = 0
    Dim conMinInt As Decimal = 0
    Dim conHOSPpm As Decimal = 0
    Dim conHOSPYr As Decimal = 0
    Dim conMaxOwnerInt As Decimal = 0
    Dim conMaxMedScheme As Decimal = 0
    Dim conEmpPension As Decimal = 0
    Dim conMaxDirMed As Decimal = 0
    Dim conCarRate As Decimal = 0
    Dim conTel As Decimal = 0
    Dim conFurn As Decimal = 0
    Dim conMaid As Decimal = 0 'Maid ()
    Dim conWatch As Decimal = 0 'FringeWatchman ()
    Dim conGarden As Decimal = 0 'FringeGardener ()
    Dim conRentAgr As Decimal = 0 'HousingAgr ()
    Dim conRentOther As Decimal = 0 'HousingOther ()
    Dim conElecAgr As Decimal = 0 'ElectricityAgr ()
    Dim conElecOther As Decimal = 0 'ElectricityOther ()
    Dim conWaterAgr As Decimal = 0 'WaterAgr ()
    Dim conWaterOther As Decimal = 0 'WaterOther ()

#End Region

#Region "CalculationAmounts"

    Dim allowedNSSFAmt As Double = 0
    Dim HELBAmt As Double = 0
    Dim SACCOAmt As Double = 0
    Dim LoanAmt As Double = 0
    Dim intBenefit As Double = 0
    Dim allowedProvidend As Double = 0
    Dim taxableProvidend As Double = 0
    Dim allowedEducPrem As Double = 0
    Dim taxableEducPrem As Double = 0
    Dim EducInsureRate As Decimal = 0
    Dim EducInsureAmt As Decimal = 0
    Dim allowedLifePrem As Double = 0
    Dim taxableLifePrem As Double = 0
    Dim allowedMedicalPrem As Double = 0
    Dim taxableMedicalPrem As Double = 0
    Dim HOSPPrem As Double = 0
    Dim fringHousing As Double = 0
    Dim fringCar As Double = 0
    Dim House As Double = 0
    Dim feeBenefit As Double = 0
    Dim fringFurn As Double = 0
    Dim fringElec As Double = 0
    Dim Elec As Double = 0
    Dim Water As Double = 0
    Dim fringWater As Double = 0
    Dim fringWatch As Double = 0
    Dim fringGarden As Double = 0
    Dim fringMaid As Double = 0
    Dim rentRate As Double = 0
    Dim fringRent As Double = 0
    Dim telRate As Double = 0
    Dim telPaid As Double = 0
    Dim fringTel As Double = 0
    Dim Pension As Double = 0
    Dim taxableHome As Double = 0
    Dim allowableHome As Double = 0
    Dim allowedHOSP As Double = 0
    Dim taxableHOSP As Double = 0
    Dim taxedAllowance As Decimal = 0
    Dim remPension As Decimal = 0

#End Region

#Region "EmployeeOptions"

    Dim sur As String 'surname
    Dim fn As String 'firstname

    Public isAgr As Boolean = False
    Public isOtherDir As Boolean = False
    Public isFullDir As Boolean = False
    Public isOtherEmp As Boolean = False
    Public isHELB As Boolean = False
    Public isHomeOwner As Boolean = False
    Public isHOSP As Boolean = False
    Public isLife As Boolean = False
    Public isEduc As Boolean = False
    Public isRetiree As Boolean = False
    Public isPension As Boolean = False
    Public isCar As Boolean = False
    Public isElec As Boolean = False
    Public isWatch As Boolean = False
    Public isHouse As Boolean = False
    Public isMedical As Boolean = False
    Public isTel As Boolean = False
    Public isGarden As Boolean = False
    Public isFurniture As Boolean = False
    Public isFees As Boolean = False
    Public isMaid As Boolean = False
    Public isWater As Boolean = False
    Public isSACCO As Boolean = False
    Public isLoan As Boolean = False

    Public DoB As Date
    Public DoE As Date
    Public DoEx As Date

#End Region

#Region "Variables..."

    Dim thisYear As Integer = 0
    Dim thisMonth As Integer = 0
    Dim fThisDate As Integer = 0
    Dim tThisDate As Integer = 0

    Dim MySlipID As Integer = 0

    Dim CurrYear As Integer = DatePart(DateInterval.Year, Now())
    Dim CurrMonth As Integer = DatePart(DateInterval.Month, Now())
    Dim fCurrDay As Integer = DatePart(DateInterval.Day, Now())
    Dim tCurrDay As Integer = DatePart(DateInterval.Day, Now())

    Dim destinationPath As String = Environment.SpecialFolder.Desktop

    Dim EmplsID As Integer = 0
    Dim MonthsID As Integer = 0
    Dim YearsID As Integer = 0
    Dim EmpFromID As Integer = 0
    Dim EmpToID As Integer = 0


    'Copy times 
    Dim nCopy As Integer = 1
    'number of Start Page 
    Dim sPage As Integer = 1
    'number of End Page 
    Dim ePage As Integer = 3
    'printer name 
    Dim PrinterName As String = ""
    Dim PrintSet As Boolean = False
    Dim SaveSet As Boolean = False
    Dim NewNHIFRates As Boolean = False

#End Region

    Private Sub PaySlip_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        frmClosing = True
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"
        MainMDI.StatusLabel.ForeColor = Color.Black
        Call RefreshEmpDeductionsList()
    End Sub

    Private Sub Slip_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call FormatValues()

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

        Me.AccountsBindingSource.Filter = "AccountTypeID = 6 AND AccountID <> 4"

        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        Me.NHIFNewCatTableAdapter.Fill(Me.MyDataSet.NHIFNewCat)
        Me.CalendarDayTableAdapter.Fill(Me.MyDataSet.CalendarDay)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmpIntRateTableAdapter.Fill(Me.MyDataSet.EmpIntRate)
        Me.EmpIntRateTableAdapter.Fill(Me.MyDataSet.EmpIntRate)
        Me.NHIFCatTableAdapter.Fill(Me.MyDataSet.NHIFCat)
        Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
        Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)
        Me.EmpSACCOTableAdapter.Fill(Me.MyDataSet.EmpSACCO)
        Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
        Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)
        Me.EmpMedicalTableAdapter.Fill(Me.MyDataSet.EmpMedical)
        Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
        Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
        Me.EmpHOSPTableAdapter.Fill(Me.MyDataSet.EmpHOSP)
        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
        Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
        Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
        Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.RemindRetireTableAdapter.Fill(Me.MyDataSet.RemindRetire)
        Me.EmpSalaryTableAdapter.Fill(Me.MyDataSet.EmpSalary)
        Me.AnnDetailsTableAdapter.Fill(Me.MyDataSet.AnnDetails)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmployeePayeeGridTableAdapter.Fill(Me.MyDataSet.EmployeePayeeGrid)


        Me.EmployeeIDComboBox.SelectedIndex = -1
        Me.EmployeeIDComboBox.Text = "- Select Employee -"

        Me.PayslipYearBindingSource.Filter = ("PayrollYear <= " & CurrYear.ToString())
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

        'pcLabel.Location = New Point(115, 142)
        'PDRateLabel.Location = New Point(168, 38)

        'With Me.EmployeeBindingSource
        '    .DataSource = MyDataSet
        '    .DataMember = "Employee"
        '    .ResetBindings(True)
        'End With

        'check whether the form is opened for new record or updating current
        'if slipID > 0, then it is an update

        If _slipID > 0 Then

            'Me.EmployeeIDComboBox.SelectedValue = 0

            PreviousmonthButton.Enabled = False
            'tableadapter to refill the dialog fields
            'Me.PayslipItemsBindingSource.Filter = "SlipID=" & _slipID
            Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)

            With Me.PayslipItemsBindingSource

                .DataSource = MyDataSet
                .DataMember = "PayslipItems"
                .Filter = "SlipID=" & _slipID.ToString()
                .ResetBindings(True)

            End With

            Me.AllowButton.Enabled = True
            Me.OtherDedButton.Enabled = True
            Me.SaveButton.Enabled = True
            Me.ComputeButton.Enabled = True

        Else 'New record

            Me.EmployeeBindingSource.Filter = "Active = True"

            PreviousmonthButton.Enabled = True
            'get the current year and month, use them to provide defaults for Year & Month ComboBoxes
            thisYear = DatePart(DateInterval.Year, Now())
            Me.YearIDComboBox.Text = thisYear
            thisMonth = DatePart(DateInterval.Month, Now())
            Me.MonthIDComboBox.SelectedValue = thisMonth
            fThisDate = DatePart(DateInterval.Day, Now())
            Me.FromComboBox.Text = fThisDate
            tThisDate = DatePart(DateInterval.Day, Now())

            If _employeeID > 0 Then

                Me.EmployeeIDComboBox.SelectedValue = _employeeID.ToString()

                Call ResetFields()

                If Me.EmployeeIDComboBox.SelectedIndex > -1 Then
                    MyEmpID = Me.EmployeeIDComboBox.SelectedValue
                    Call GetConstants()
                    Call GetEmployeeOptions(MyEmpID)
                    Call InitialisePayslip(MyEmpID)
                    ' Me.Text = "  " & fn & " " & sur & "'s Pay Slip"

                    Me.AllowButton.Enabled = True
                    Me.OtherDedButton.Enabled = True
                    Me.SaveButton.Enabled = True
                    Me.ComputeButton.Enabled = True

                    If Me.CloneCheckBox.Checked = False Then Call CheckAnniversary(MyEmpID, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue)

                End If

            Else
                Me.EmployeeIDComboBox.SelectedIndex = -1
                Me.EmployeeIDComboBox.Text = "- Select Employee -"
                'Me.Text = "   Employee's Pay Slip"

                Me.RetireePensionTextBox.Visible = False
                Me.PensionLabel.Visible = False
                Me.AllowButton.Enabled = False
                Me.OtherDedButton.Enabled = False
                'Me.SaveButton.Enabled = False
                Me.ComputeButton.Enabled = False

            End If


            Me.BasicPayTextBox.Size = New Size(214, 20)
            'Me.LoanRepayTextBox.Size = New Size(199, 20)
            'Me.IntBenefitTextBox.Visible = False
            'Me.intBenefitLabel.Visible = False


        End If


        If CopyPayslip = True Then

            Me.YearIDComboBox.Text = CurrYear.ToString()
            Me.MonthIDComboBox.SelectedValue = CurrMonth

        End If

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel
        'reset all empty (Null) controls to 0 to avoid computation errors
        Call FormatValues()

        'Set up the Bank account to pay employee
        If _slipID = 0 Or Me.CloneCheckBox.Checked = True Then
            Me.AccountGroupBox.Visible = True
        End If

        Call RefreshEmpDeductionsList()
    End Sub

    Private Sub PaySlip_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        frmShown = True
        Call RefreshEmpDeductionsList()

        If _slipID = 0 Then
            If Me.EmployeeIDComboBox.SelectedIndex > -1 Then
                MyEmpID = 0
                MyEmpID = Me.EmployeeIDComboBox.SelectedValue
                Call GetConstants()
                Call GetEmployeeOptions(MyEmpID)
                Call InitialisePayslip(MyEmpID)
                'Me.Text = fn & " " & sur & "'s Pay Slip"
                Me.AllowButton.Enabled = True
                Me.OtherDedButton.Enabled = True

                Me.ComputeButton.Enabled = True
                Call Compute()
            End If
            Call FormatValues()
            MainMDI.StatusLabel.ForeColor = Color.Black
            MainMDI.StatusLabel.Text = "Ready"
        Else

            currHELB = Me.HELBTextBox.Text

            If Me.ClosedCheckBox.Checked = True Then
                Me.SaveButton.Enabled = False
                MainMDI.StatusLabel.Text = "This Payslip is closed for editing"
            Else
                Me.SaveButton.Enabled = True
                MainMDI.StatusLabel.Text = "Ready"
            End If
            If Me.CloneCheckBox.Checked = True Then
                Me.SaveButton.Enabled = True
                MainMDI.StatusLabel.Text = "Ready"
            End If
        End If
        Call RefreshEmpDeductionsList()
    End Sub

    Private Sub EmployeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

        Call ResetFields()
        'MessageBox.Show("Index : " & Me.EmployeeIDComboBox.SelectedIndex.ToString())

        If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

            MyEmpID = 0
            MyEmpID = Me.EmployeeIDComboBox.SelectedValue
            Call GetConstants()
            Call GetEmployeeOptions(MyEmpID)
            Call InitialisePayslip(MyEmpID)
            'Me.Text = fn & " " & sur & "'s Pay Slip"

            Me.AllowButton.Enabled = True
            Me.OtherDedButton.Enabled = True
            ' Me.SaveButton.Enabled = True
            Me.ComputeButton.Enabled = True

            If Me.CloneCheckBox.Checked = False Then Call CheckAnniversary(MyEmpID, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue, FromComboBox.SelectedValue, ToComboBox.SelectedValue)
            Call ProrateSalary()
            Call Compute()

        End If

        Call FormatValues()

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub MonthIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthIDComboBox.SelectedIndexChanged

        If frmShown And Not frmClosing Then

            If Me.MonthIDComboBox.SelectedValue <> thisMonth Then
                Call ResetFields()

                If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

                    Call GetEmployeeOptions(Me.EmployeeIDComboBox.SelectedValue)
                    If Me.CloneCheckBox.Checked = False Then Call CheckAnniversary(Me.EmployeeIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue, Me.FromComboBox.SelectedValue, Me.ToComboBox.SelectedValue)
                    Call CheckPayslipExists(Me.EmployeeIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue)

                End If

                If _slipID = 0 Then
                    Call GetConstants()
                    Call InitialisePayslip(Me.EmployeeIDComboBox.SelectedValue)
                End If
            End If

            Select Case Me.MonthIDComboBox.SelectedValue

                Case 1, 3, 5, 7, 8, 10, 12
                    Me.ToComboBox.SelectedValue = 31
                Case 4, 6, 9, 11
                    Me.ToComboBox.SelectedValue = 30
                Case 2
                    Me.ToComboBox.SelectedValue = 29
            End Select

            Call ProrateSalary()

            MainMDI.StatusLabel.ForeColor = Color.Black
            MainMDI.StatusLabel.Text = "Ready"

        End If

    End Sub

    Private Sub YearIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles YearIDComboBox.SelectedIndexChanged

        If frmShown And Not frmClosing Then

            If Me.YearIDComboBox.Text <> thisYear.ToString() Then
                Call ResetFields()
                If Me.EmployeeIDComboBox.SelectedIndex > -1 Then
                    Call GetEmployeeOptions(Me.EmployeeIDComboBox.SelectedValue)
                    If Me.CloneCheckBox.Checked = False Then Call CheckAnniversary(Me.EmployeeIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue)

                    If _slipID = 0 Then
                        Call GetConstants()
                        Call InitialisePayslip(Me.EmployeeIDComboBox.SelectedValue)
                    End If
                End If
            End If

            Select Case Me.MonthIDComboBox.SelectedValue

                Case 1, 3, 5, 7, 8, 10, 12
                    Me.ToComboBox.SelectedValue = 31
                Case 4, 6, 9, 11
                    Me.ToComboBox.SelectedValue = 30
                Case 2
                    Me.ToComboBox.SelectedValue = 29
            End Select

            Call ProrateSalary()

            MainMDI.StatusLabel.ForeColor = Color.Black
            MainMDI.StatusLabel.Text = "Ready"

        End If

    End Sub

    Private Sub GetConstants()

        tCountryID = 1
        tYearID = 5
        'Get constants from the Constants table
        Try
            'select all the records in the table and 
            Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
            Dim sqlSelect As String = "CountryID = " & tCountryID.ToString() & " AND TaxYearID = " & tYearID.ToString()
            Dim aOption As Array = MyDataSet.Constant.Select(sqlSelect)
            'put them in array or rows
            Dim sOption As MainDataSet.ConstantRow

            'loop them in a
            For Each sOption In aOption
                With sOption

                    conPersRelief = .PersonalRelief
                    conInsureRelief = .InsureRelief
                    conOtherInsureAmt = .OtherInsurePremLimit
                    conOtherInsureRate = .OtherInsureRateLimit
                    conOtherStart = .OtherInsureStartDate.Date()
                    conPensionAmt = .maxPensionAmt

                    remPension = .maxPensionAmt 'this will be used to check max allowable pension pm

                    conPensionRate = .maxPensionRate
                    conMinWageAmt = .minWage
                    conMinTaxableSal = .minTaxSalary
                    conMinNSSFRate = .minNSSFRate
                    conMinNSSFAmt = .minNSSF
                    conPerdiemRate = .maxNonTaxPerDiem
                    conMinHELBAmt = .minHELB
                    conFstRate = .firstRate
                    conFstAmt = .firstAmt
                    conSndRate = .secondRate
                    conSndAmt = .secondAmt
                    conThdRate = .thirdRate
                    conThdAmt = .thirdAmt
                    conFthRate = .fourthRate
                    conFthAmt = .fourthAmt
                    conFfthRate = .fifthRate
                    conMaxInKind = .maxNonTaxInKind
                    conMaxPerDiem = .maxNonTaxPerDiem
                    conHOSPpm = .maxHOSPlanpm
                    conHOSPYr = .maxHOSPlanYears
                    conMaxOwnerInt = .OwnerOccupierIntPM
                    conMaxDirMed = .DirMaxMedical
                    conCarRate = .CarBenefitRate
                    conTel = .Telephone
                    conFurn = .Furniture
                    conMaid = .Maid
                    conWatch = .FringeWatchman
                    conGarden = .FringeGardener
                    conRentOther = .HousingOther
                    conRentAgr = .HousingAgr
                    conElecAgr = .ElectricityAgr
                    conElecOther = .ElectricityOther
                    conWaterAgr = .WaterAgr
                    conWaterOther = .WaterOther

                    'MessageBox.Show(conWatch.ToString() & " " & conGarden.ToString())
                End With
            Next

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & vbCr & ex.Message, MsgBoxStyle.OkOnly, "Get Constants Error!")
        End Try

        Try

            Dim rateMonth As Integer = 0
            Dim rateYear As Integer = 0
            Dim rateRange As Integer = 0

            Me.EmpIntRateTableAdapter.Fill(Me.MyDataSet.EmpIntRate)
            Dim myArrays() = Me.MyDataSet.EmpIntRate.Select("")
            Dim myArray As MainDataSet.EmpIntRateRow

            For Each myArray In myArrays
                With myArray
                    rateYear = DatePart(DateInterval.Year, .StartDate)
                    rateMonth = DatePart(DateInterval.Month, .StartDate)
                    rateRange = DateDiff(DateInterval.Month, .StartDate, .EndDate)
                    If rateYear = CInt(thisYear) And CInt(thisMonth) - rateMonth <= rateRange Then
                        conMinInt = .CurrentRate
                    End If
                End With
            Next
        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Get Constants Error!")
        End Try

    End Sub

    Public Sub GetEmployeeOptions(ByVal EmpID As Integer)

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'NB: This relavant tableAdapter must be a member of the form for this code to work!
        'Dim Emps() As MainDataSet.EmployeeRow

        Dim drEmp As OleDbDataReader

        Dim checkEmployee As New OleDbCommand("SELECT Employee.* FROM Employee WHERE Employee.EmployeeID = " & EmpID, con)
        drEmp = checkEmployee.ExecuteReader()

        Do While drEmp.Read()

            sur = drEmp("Surname")
            fn = drEmp("FirstName")

            isFullDir = drEmp("FullTimeDirector")
            isOtherDir = drEmp("OtherDirector")
            isAgr = drEmp("Agricultural")
            isOtherEmp = drEmp("OtherEmployment")
            isRetiree = drEmp("Retired")
            DoB = drEmp("DateOfBirth")
            DoE = drEmp("DateEmployed")
            'DoEx = drEmp("DateExited")
            isSACCO = drEmp("SACCO")
            isLoan = drEmp("Loan")
            isCar = drEmp("Car")

            isHELB = drEmp("HELBBeneficiary")
            isLife = drEmp("LifeInsure")
            isEduc = drEmp("EducInsure")
            isHomeOwner = drEmp("HomeOwner")
            isHOSP = drEmp("HOSPlan")

            isWatch = drEmp("Watchman")
            isGarden = drEmp("Gardener")
            isMaid = drEmp("Househelp")
            isTel = drEmp("Telephone")
            isHouse = drEmp("Housing")
            isElec = drEmp("Electricity")
            isWater = drEmp("Water")
            isFurniture = drEmp("Furniture")
            isFees = drEmp("SchoolFees")
            isMedical = drEmp("Medical")
            isPension = drEmp("Pension")

        Loop

        drEmp.Close() 'close the dr
        con.Close() 'Close connection

    End Sub

    Private Sub ResetFields()

        BasicPayTextBox.Text = "0.00"
        PdTotalTextBox.Text = "0.00"
        PdRateTextBox.Text = "0.00"
        PdDaysTextBox.Text = "0.00"
        HomeIntPaidTextBox.Text = "0.00"
        HomeAllowTextBox.Text = "0.00"
        HOSPlanPaidTextBox.Text = "0.00"
        HOSPAllowTextBox.Text = "0.00"
        CarValueTextBox.Text = "0.00"
        FringCarTextBox.Text = "0.00"
        FringHouseTextBox.Text = "0.00"
        ValueOfQuatersTextBox.Text = "0.00"
        FringTelTextBox.Text = "0.00"
        TelCostTextBox.Text = "0.00"
        FringFurnitureTextBox.Text = "0.00"
        FringElecTextBox.Text = "0.00"
        FringWaterTextBox.Text = "0.00"
        FringMaidTextBox.Text = "0.00"
        FringWatchTextBox.Text = "0.00"
        FringeGardenTextBox.Text = "0.00"
        SchFeesPaidTextBox.Text = "0.00"
        FringeFeesTextBox.Text = "0.00"
        AdvanceTextBox.Text = "0.00"
        PAYETextBox.Text = "0.00"
        PersReliefTextBox.Text = "0.00"
        NSSFTextBox.Text = "0.00"
        NHIFTextBox.Text = "0.00"
        HELBTextBox.Text = "0.00"
        SACCOTextBox.Text = "0.00"
        OwnProvidePaidTextBox.Text = "0.00"
        OwnProvidendAllowedTextBox.Text = "0.00"
        EducInsureTextBox.Text = "0.00"
        EducAllowedTextBox.Text = "0.00"
        MedicalPaidTextBox.Text = "0.00"
        MedicalAllowedTextbox.Text = "0.00"
        LoanRepayTextBox.Text = "0.00"
        IntBenefitTextBox.Text = "0.00"
        EmployerPensionPaidTextBox.Text = "0.00"
        EmployerProvidendAllowedTextBox.Text = "0.00"
        RetireePensionTextBox.Text = "0.00"
        GrossIncomeTextBox.Text = "0.00"
        TotalDeductionsTextBox.Text = "0.00"
        TaxableIncomeTextBox.Text = "0.00"
        NetIncomeTextBox.Text = "0.00"
        OtherIncomesTextBox.Text = "0.00"
        InKindTextBox.Text = "0.00"
        OtherDeductionTextBox.Text = "0.00"

    End Sub

#Region "MessageInitialisation - Default message if no calculation"

    'this phrase will be picked up by any item which did not have special report
    Dim noRpt As String = "There is no special calculations for this item"

    Dim msgBasic As String = "Basic Pay:" & vbCrLf & noRpt
    Dim msgPerdiem As String = "Per Diem:" & vbCrLf & noRpt
    Dim msgPDRate As String = "Per Diem Rate:" & vbCrLf & noRpt
    Dim msgPDDay As String = "Per Diem Days:" & vbCrLf & noRpt
    Dim msgOtherIncome As String = "Other Incomes:" & vbCrLf & noRpt
    Dim msgPersonalRelief As String = "Personal Relief:" & vbCrLf & noRpt
    Dim msgOtherDed As String = "Other Deductions:" & vbCrLf & noRpt
    Dim msgTelCost As String = "Telephone Cost:" & vbCrLf & noRpt
    Dim msgFringeTel As String = "Telephone Benefit:" & vbCrLf & noRpt
    Dim msgHome As String = "Home Loan Interest:" & vbCrLf & noRpt
    Dim msgCar As String = "Car Benefit:" & vbCrLf & noRpt
    Dim msgCarValue As String = "Car Value:" & vbCrLf & noRpt
    Dim msgRent As String = "Rent Benefit:" & vbCrLf & noRpt
    Dim msgRentPaid As String = "Rent Paid:" & vbCrLf & noRpt
    Dim msgFee As String = "School Fees Benefit:" & vbCrLf & noRpt
    Dim msgFurniture As String = "Furniture Benefit:" & vbCrLf & noRpt
    Dim msgElec As String = "Electricity Benefit:" & vbCrLf & noRpt
    Dim msgWater As String = "Water Benefit:" & vbCrLf & noRpt
    Dim msgMaid As String = "Maid Benefit:" & vbCrLf & noRpt
    Dim msgGuard As String = "Guard Benefit:" & vbCrLf & noRpt
    Dim msgGardener As String = "Gardener Benefit:" & vbCrLf & noRpt
    Dim msgFeePaid As String = "School Fees Paid:" & vbCrLf & noRpt
    Dim msgLifeInsure As String = "Life Insurance:" & vbCrLf & noRpt
    Dim msgEducInsure As String = "Education Insurance:" & vbCrLf & noRpt
    Dim msgMedical As String = "Medical Insurance:" & vbCrLf & noRpt
    Dim msgHosp As String = "Hospital Contribution:" & vbCrLf & noRpt
    Dim msgAllow As String = "Allowances:" & vbCrLf & noRpt
    Dim msgGross As String = "Gross Pay:" & vbCrLf & noRpt
    Dim msgTaxInc As String = "Taxable Income:" & vbCrLf & noRpt
    Dim msgNetInc As String = "Net Income:" & vbCrLf & noRpt
    Dim msgAdv As String = "Salary Advance:" & vbCrLf & noRpt
    Dim msgPAYE As String = "Pay As You Earn (PAYE):" & vbCrLf & noRpt
    Dim msgNSSF As String = "National Social Security Fund (NSSF) Contribution:" & vbCrLf & noRpt
    Dim msgNHIF As String = "National Hospital Insurance Fund (NHIF) Contribution:" + vbCrLf + noRpt
    Dim msgHELB As String = "Higher Education Loans Board (HELB) Repayment:" & vbCrLf & noRpt
    Dim msgSACCO As String = "Savings & Credit Cooperative (SACCO) Contributions/Repayment:" & vbCrLf & noRpt
    Dim msgLoan As String = "Loan Repayment:" & vbCrLf & noRpt
    Dim msgLoanInt As String = "Loan Interest Benefit: " & vbCrLf & noRpt
    Dim msgInsure As String = "Insurance:" & vbCrLf & noRpt
    Dim msgEmpPension As String = "Pension:" & vbCrLf & noRpt
    Dim msgDed As String = "Deduction:" + vbCrLf + noRpt
    Dim msgHomeInt As String = "Non-Taxed Home Owner Interest:" & vbCrLf & noRpt
    Dim msgHOSPlan As String = "Home Saving Plan" & vbCrLf & noRpt
    Dim tDedMsg As String = "Total Deductions: " + vbCrLf + noRpt

    Dim msgPensionAllowed As String = "Pension Allowance: " + vbCrLf + noRpt
    Dim msgLifeAllowed As String = "Life Insurance Allowance: " + vbCrLf + noRpt
    Dim msgEduAllowed As String = "Education Insurance Allowance: " + vbCrLf + noRpt
    Dim msgHomeAllowed As String = "Home Allowance: " + vbCrLf + noRpt
    Dim msgHOSPAllowed As String = "Home Saving Plan Allowance: " + vbCrLf + noRpt
    Dim msgMedicalAllowed As String = "Medical Allowance: " + vbCrLf + noRpt

    Dim msgTotAllow As String = "Total Allowance: " + vbCrLf + noRpt
    Dim msgTDed As String = "Total Deductions: " + vbCrLf + noRpt
    Dim msgNonCash As String = "Total Non-Cash Allowance: " + vbCrLf + noRpt

#End Region

#Region "DoubleClicked - Notes on the double clicked item"

    Private Sub BasicPayTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles BasicPayTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgBasic

    End Sub

    Private Sub PerDiemTextBox_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

        msgTextBox.Text = ""
        msgTextBox.Text = msgPerdiem

    End Sub

    Private Sub PdRateTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PdRateTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgPDRate

    End Sub

    Private Sub FringCarTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringCarTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgCar

    End Sub

    Private Sub FringHouseTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringHouseTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgRent

    End Sub

    Private Sub HospContrTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs)

        msgTextBox.Text = ""
        msgTextBox.Text = msgHosp

    End Sub

    Private Sub TaxableIncomeTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles TaxableIncomeTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgTaxInc

    End Sub

    Private Sub GrossIncomeTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles GrossIncomeTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgGross

    End Sub

    Private Sub NetIncomeTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles NetIncomeTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgNetInc

    End Sub

    Private Sub AdvanceTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles AdvanceTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgAdv

    End Sub

    Private Sub PAYETextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PAYETextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgPAYE

    End Sub

    Private Sub NSSFTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles NSSFTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgNSSF

    End Sub

    Private Sub NHIFTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles NHIFTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgNHIF

    End Sub

    Private Sub HELBTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles HELBTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgHELB

    End Sub

    Private Sub SACCOTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SACCOTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgSACCO

    End Sub

    Private Sub LoanRepayTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles LoanRepayTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgLoan

    End Sub

    Private Sub IntBenefitTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles IntBenefitTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgLoanInt

    End Sub

    Private Sub HOSPlanPaidTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles HOSPlanPaidTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgHOSPlan

    End Sub

    Private Sub HomeOwnerTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs)

        msgTextBox.Text = ""
        msgTextBox.Text = msgHome

    End Sub

    Private Sub PdDaysTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PdDaysTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgPDDay

    End Sub

    Private Sub OtherIncomesTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles OtherIncomesTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgOtherIncome

    End Sub

    Private Sub ReliefTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PersReliefTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgPersonalRelief

    End Sub

    Private Sub OtherDeductionTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles OtherDeductionTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgOtherDed

    End Sub

    Private Sub TelCostTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles TelCostTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgTelCost

    End Sub

    Private Sub FringTelTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringTelTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgFringeTel

    End Sub

    Private Sub CarValueTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles CarValueTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgCarValue

    End Sub

    Private Sub RentPaidTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs)

        msgTextBox.Text = ""
        msgTextBox.Text = msgRentPaid

    End Sub

    Private Sub SchFeesPaidTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SchFeesPaidTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgFeePaid

    End Sub

    Private Sub FringeFeesTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringeFeesTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgFee

    End Sub

    Private Sub FringFurnitureTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringFurnitureTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgFurniture

    End Sub

    Private Sub FringElecTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringElecTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgElec

    End Sub

    Private Sub FringWaterTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringWaterTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgWater

    End Sub

    Private Sub FringMaidTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringMaidTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgMaid

    End Sub

    Private Sub FringWatchTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringWatchTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgGuard

    End Sub

    Private Sub FringeGardenTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FringeGardenTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgGardener

    End Sub

    Private Sub EmployerPensionTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployerPensionPaidTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgEmpPension

    End Sub

    Private Sub LifeInsureTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles OwnProvidePaidTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgLifeInsure

    End Sub

    Private Sub EducInsureTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles EducInsureTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgEducInsure

    End Sub

    Private Sub HomeIntPaidTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles HomeIntPaidTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgHomeInt

    End Sub

    Private Sub MedicalPaidTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles MedicalPaidTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgMedical

    End Sub

    Private Sub TotalDeductionsTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles TotalDeductionsTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgTDed

    End Sub

    Private Sub PensionAllowedTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployerProvidendAllowedTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgPensionAllowed

    End Sub

    Private Sub LifeAllowedTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles OwnProvidendAllowedTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgLifeAllowed

    End Sub

    Private Sub EducAllowedTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles EducAllowedTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgEduAllowed

    End Sub

    Private Sub HomeAllowTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles HomeAllowTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgHomeAllowed

    End Sub

    Private Sub HOSPAllowTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles HOSPAllowTextBox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgHOSPAllowed

    End Sub

    Private Sub MedicalAllowedTextbox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles MedicalAllowedTextbox.DoubleClick

        msgTextBox.Text = ""
        msgTextBox.Text = msgMedicalAllowed

    End Sub

#End Region

#Region "TextboxChange - Validates textboxes, and formats values input"

    Private Sub PdDaysTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PdDaysTextBox.Leave
        FormatMe(Me.PdDaysTextBox)
    End Sub

    Private Sub PdDaysTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PdDaysTextBox.TextChanged


        If IsNumeric(Me.PdDaysTextBox.Text) = True Then
            Call pdCompute()
        Else
            Me.PdDaysTextBox.Text = 0
        End If
        If frmShown = True And PdDaysTextBox.Focused = True Then Call Compute()

    End Sub

    Private Sub PdRateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PdRateTextBox.Leave
        FormatMe(Me.PdRateTextBox)
    End Sub

    Private Sub PdRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PdRateTextBox.TextChanged

        If IsNumeric(Me.PdRateTextBox.Text) = True Then
            Call pdCompute()
        Else
            Me.PdRateTextBox.Text = 0
        End If

        If frmShown = True Then Call Compute()

    End Sub

    Private Sub OtherIncomesTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles OtherIncomesTextBox.Leave
        FormatMe(Me.OtherIncomesTextBox)
    End Sub

    Private Sub OtherIncomesTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OtherIncomesTextBox.TextChanged

        Call ValidateMe(Me.OtherIncomesTextBox)

    End Sub

    Private Sub pdCompute()

        If PdDaysTextBox.Text <> "" And Me.PdRateTextBox.Text <> "" Then

            Dim pdTotal As Decimal = Round((Me.PdRateTextBox.Text * Me.PdDaysTextBox.Text), 2, MidpointRounding.AwayFromZero)
            Dim pdMod As Decimal = pdTotal Mod 0.05D

            If pdMod <= 0.024 Then
                pdTotal = System.Math.Round((pdTotal - pdMod), 2, MidpointRounding.AwayFromZero)
            Else
                pdTotal = System.Math.Round((pdTotal - pdMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
            End If

            Me.PdTotalTextBox.Text = pdTotal.ToString("###,###.00")

        End If

    End Sub

    Private Sub TelCostTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles TelCostTextBox.Leave

        Call FormatMe(Me.TelCostTextBox)
        Call FormatMe(Me.FringTelTextBox)
        Call TelCompute()

    End Sub

    Private Sub TelCostTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TelCostTextBox.TextChanged

        ValidateMe(Me.TelCostTextBox)
        If IsNumeric(Me.TelCostTextBox.Text) = False Then Me.TelCostTextBox.Text = 0
        If frmShown = True Then Call Compute()

    End Sub

    Private Sub TelCompute()

        If TelCostTextBox.Text <> "" Then
            FringTelTextBox.Text = Round(TelCostTextBox.Text * (conTel), 2, MidpointRounding.AwayFromZero).ToString()
        End If

    End Sub

    Private Sub AdvanceTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AdvanceTextBox.Leave
        FormatMe(Me.AdvanceTextBox)
    End Sub

    Private Sub AdvanceTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdvanceTextBox.TextChanged

        ValidateMe(Me.AdvanceTextBox)
        If IsNumeric(Me.AdvanceTextBox.Text) = False Then Me.AdvanceTextBox.Text = 0
        If frmShown = True Then Call Compute()

    End Sub

    Private Sub NSSFTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles NSSFTextBox.Leave
        FormatMe(Me.NSSFTextBox)

        'Call AllowedEmpPension(MyEmpID)
        'Call AllowedOwnProvidend(MyEmpID)
        'Call AllowedEmpProvidend(MyEmpID)

    End Sub

    Private Sub NSSFTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NSSFTextBox.TextChanged

        ValidateMe(Me.NSSFTextBox)
        If IsNumeric(Me.NSSFTextBox.Text) = False Then Me.NSSFTextBox.Text = 0
        If frmShown = True And Me.NSSFTextBox.Focused = True Then Call Compute()

    End Sub

    Private Sub HELBTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles HELBTextBox.Leave
        FormatMe(Me.HELBTextBox)
    End Sub

    Private Sub HELBTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HELBTextBox.TextChanged
        ValidateMe(Me.HELBTextBox)
        If IsNumeric(Me.HELBTextBox.Text) = False Then Me.HELBTextBox.Text = 0
        If frmShown = True And Me.HELBTextBox.Focused = True Then Call Compute()
    End Sub

    Private Sub SACCOTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles SACCOTextBox.Leave
        FormatMe(Me.SACCOTextBox)
    End Sub

    Private Sub SACCOTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SACCOTextBox.TextChanged
        ValidateMe(Me.SACCOTextBox)
        If IsNumeric(Me.SACCOTextBox.Text) = False Then Me.SACCOTextBox.Text = 0
        If frmShown = True And Me.SACCOTextBox.Focused = True Then Call Compute()
    End Sub

    Private Sub OtherDeductionTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles OtherDeductionTextBox.Leave
        FormatMe(Me.OtherDeductionTextBox)
    End Sub

    Private Sub OtherDeductionTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OtherDeductionTextBox.TextChanged
        ValidateMe(Me.OtherDeductionTextBox)
        If frmShown = True And Me.OtherDeductionTextBox.Focused = True Then Call Compute()
    End Sub

    Private Sub LoanRepayTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles LoanRepayTextBox.Leave
        FormatMe(Me.LoanRepayTextBox)
        'Call LoanBenefitCalc(MyEmpID)
    End Sub

    Private Sub LoanRepayTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoanRepayTextBox.TextChanged
        ValidateMe(Me.LoanRepayTextBox)
        If IsNumeric(Me.LoanRepayTextBox.Text) = False Then Me.LoanRepayTextBox.Text = 0
        If frmShown = True And Me.LoanRepayTextBox.Focused = True Then Call Compute()
    End Sub

    Private Sub BasicPayTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BasicPayTextBox.Leave
        FormatMe(Me.BasicPayTextBox)
    End Sub

    Private Sub BasicPayTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BasicPayTextBox.TextChanged
        ValidateMe(Me.BasicPayTextBox)
    End Sub

    Private Sub InKindTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles InKindTextBox.Leave
        Call FormatMe(Me.InKindTextBox)
    End Sub

    Private Sub InKindTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InKindTextBox.TextChanged
        Call ValidateMe(Me.InKindTextBox)
    End Sub

#End Region


    Dim myPensionOwnID As Integer = 0
    Dim myPensionEmpID As Integer = 0
    Dim myEducID As Integer = 0
    Dim mySACCOID As Integer = 0
    Dim myHOSPID As Integer = 0
    Dim myOwnerOccupierID As Integer = 0
    Dim myMedicalID As Integer = 0
    Dim myLifeInsureOwnID As Integer = 0
    Dim myLifeInsureEmpID As Integer = 0

#Region "InitialValues - Sets default values of new Payslip"

    Public Sub InitialisePayslip(ByVal EmpID As Integer)

        Call InitialBasic(EmpID)
        Call AllowedEmpPensionOwn(EmpID)
        Call AllowedEmpPensionEmp(EmpID)
        Call InitialLifeInsureRelief(EmpID)
        Call InitialNSSF(EmpID)
        ' Call InitialNHIF(NewNHIFRates)
        Call InitialHELB(EmpID)
        Call InitialSACCO(EmpID)
        Call LoanBenefitCalc(EmpID)
        Call AllowedHomeCalc(EmpID)
        Call AllowedHOSPCalc(EmpID)
        Call fringHousingValue(EmpID)
        Call InitialMedical(EmpID)
        Call InitialFurniture(EmpID)
        Call InitialFees(EmpID)
        Call FringElecValue()
        Call FringWaterValue()
        Call FringTelValue()
        Call FringWatchValue()
        Call FringMaidValue()
        Call FringGardenValue()
        Call FringCarValue(EmpID)
        Call InitialFurniture(EmpID)
        Call AllowedEducCalc(EmpID)
        'Call AllowedOwnProvidend(EmpID)
        'Call AllowedEmpProvidend(EmpID)
        Call OtherPayCalc(EmpID)
        Call OtherDedCalc(EmpID)
        Call CheckRetire(EmpID)

    End Sub

    Dim sal As Double = 0

    Private Sub InitialBasic(ByVal EmpID As Integer)

        Try
            'select all the records in the table and 
            Me.EmpSalaryTableAdapter.Fill(Me.MyDataSet.EmpSalary)
            Dim aOption As Array = Me.MyDataSet.EmpSalary.Select("EmployeeID = " & EmpID.ToString())
            'put them in array or rows
            Dim sOption As MainDataSet.EmpSalaryRow

            Dim NoofDays As Integer = 0
            'loop them in a
            For Each sOption In aOption
                With sOption
                    sal = .BasicSalary
                End With
            Next

            If sal > 0 Then

                Me.BasicPayTextBox.Text = sal
                FormatMe(Me.BasicPayTextBox)

            End If
            '    sal = Round(sal, 2, MidpointRounding.AwayFromZero).ToString()
            '    Dim myMod As Decimal = sal Mod 0.05D

            '    If myMod <= 0.024 Then
            '        sal = System.Math.Round((sal - myMod), 2, MidpointRounding.AwayFromZero)
            '    Else
            '        sal = System.Math.Round((sal - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
            '    End If
            '    Me.BasicPayTextBox.Text = sal.ToString("###,###.00")
            'Else
            '    sal = 0


        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Initial Basic Error!")
        End Try

    End Sub

    Public Sub InitialNSSF(ByVal EmpID As Integer)

        '****************** Start NSSF ******************
        'min is 5% of salary if < 4000pm or 200; employer adds similar amount; total used to reduce taxable income
        If CDec(BasicPayTextBox.Text) > 0 AndAlso CDec(BasicPayTextBox.Text) < 4000 Then
            Me.NSSFTextBox.Text = conMinNSSFRate * CDec(Me.BasicPayTextBox.Text)
        ElseIf NSSFTextBox.Text < conMinNSSFAmt And BasicPayTextBox.Text >= 4000 Then
            NSSFTextBox.Text = Round(conMinNSSFAmt, 2, MidpointRounding.AwayFromZero)
            allowedNSSFAmt = NSSFTextBox.Text
            msgNSSF = "National Social Security Fund (NSSF):" & vbCrLf & "You have contributed the minimum NSSF of Ksh" & conMinNSSFAmt & ". The employer will contribute a similar amount"
        ElseIf NSSFTextBox.Text Then
            allowedNSSFAmt = Round(CDec(NSSFTextBox.Text), 2, MidpointRounding.AwayFromZero)
            msgNSSF = "National Social Security Fund (NSSF):" & vbCrLf & " You contributed Ksh" & NSSFTextBox.Text & "The employer will contribute a similar amount"
        End If

    End Sub

    Private Sub InitialNHIF(ByVal NewRates As Boolean)

        '****************** Start NHIF ******************
        conMinNHIFAmt = 0
        Dim rowNo As Integer = 0
        Dim NoOfRows As Integer = 0

        If NewRates = True Then 'Use new rates

            '****************** Start NHIF ******************

            Try
                'select all the records in the table and 
                Me.NHIFNewCatTableAdapter.Fill(Me.MyDataSet.NHIFNewCat)
                Dim aOption As Array = MyDataSet.NHIFNewCat.Select()
                'put them in array or rows
                Dim sOption As MainDataSet.NHIFNewCatRow
                'loop them in a

                Dim i As Integer = 0
                rowNo = 0
                For Each sOption In aOption
                    With sOption

                        NoOfRows = sOption.Table.Rows.Count() - 1

                        If CDec(Me.GrossIncomeTextBox.Text) > CDec(.NHIFCat) AndAlso rowNo < NoOfRows Then
                            conMinNHIFAmt = .NHIFCatAmt
                            Exit For
                        ElseIf CDec(Me.GrossIncomeTextBox.Text) < CDec(.NHIFCat) AndAlso rowNo = NoOfRows Then
                            conMinNHIFAmt = .NHIFCatAmt
                        End If

                    End With
                    rowNo += 1
                Next


            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "NHIF Error!")
            End Try

            msgNHIF = "NHIF:" + vbCrLf + "NHIF amount paid is adjusted to the minimum (Ksh" + conMinNHIFAmt.ToString() + ") based on the employee's Gross Salary"

            If Me.conMinNHIFAmt > 0 Then
                Me.NHIFTextBox.Text = Round(conMinNHIFAmt, 2, MidpointRounding.AwayFromZero).ToString("###,###.00")
            Else
                Me.NHIFTextBox.Text = "0.00"
            End If

            '****************** End NHIF ********************
        Else 'Apply Old rates

            '****************** Start NHIF ******************

            Try
                'select all the records in the table and 
                Me.NHIFCatTableAdapter.Fill(Me.MyDataSet.NHIFCat)
                Dim aOption As Array = MyDataSet.NHIFCat.Select()
                'put them in array or rows
                Dim sOption As MainDataSet.NHIFCatRow
                'loop them in a

                Dim i As Integer = 0
                rowNo = 0
                For Each sOption In aOption
                    With sOption
                        NoOfRows = sOption.Table.Rows.Count() - 1
                        If CDec(Me.GrossIncomeTextBox.Text) > .NHIFCat AndAlso rowNo = 0 Then
                            conMinNHIFAmt = .NHIFCatAmt
                            Exit For
                        ElseIf CDec(Me.GrossIncomeTextBox.Text) > .NHIFCat AndAlso rowNo < NoOfRows Then
                            conMinNHIFAmt = .NHIFCatAmt
                            Exit For
                        ElseIf CDec(Me.GrossIncomeTextBox.Text) <= .NHIFCat AndAlso rowNo = NoOfRows Then
                            conMinNHIFAmt = 0
                            Exit For
                        End If

                    End With
                    rowNo += 1
                Next


            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "NHIF Error!")
            End Try

            msgNHIF = "NHIF:" + vbCrLf + "NHIF amount paid is adjusted to the minimum (Ksh" + conMinNHIFAmt.ToString() + ") based on the employee's Gross Salary"

            If Me.conMinNHIFAmt > 0 Then
                Me.NHIFTextBox.Text = Round(conMinNHIFAmt, 2, MidpointRounding.AwayFromZero).ToString("###,###.00")
            Else
                Me.NHIFTextBox.Text = "0.00"
            End If

            '****************** End NHIF ********************
        End If

    End Sub

    Public Sub InitialHELB(ByVal EmpID As Integer)
        '*************************initialise HELB********************
        If isHELB = True Then 'get the designated repayment amount
            HELBTextBox.Enabled = True

            Try
                'select all the records in the table and 
                Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)
                Dim aOption As Array = MyDataSet.EmpHELB.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpHELBRow
                Dim bal As Double = 0.0
                Dim due As Double = 0.0
                Dim myID As Integer = 0
                Dim Paid As Double = 0.0
                'loop them in a

                For Each sOption In aOption
                    With sOption
                        bal = .LoanBal
                        due = .Repaymentpm
                        Paid = .AmtPaid
                        myID = .HELBID
                    End With
                Next
                If (bal - Paid) < due Then due = (bal - Paid)

                If due > 0 Then HELBAmt = due
                If HELBAmt > 0 Then
                    HELBTextBox.Text = HELBAmt 'Round(HELBAmt, 2, MidpointRounding.AwayFromZero).ToString("###,###.00")
                    FormatMe(HELBTextBox)
                Else
                    HELBTextBox.Text = "0.00"
                End If

                If bal < conMinHELBAmt Then
                    Return
                ElseIf due < conMinHELBAmt Then

                    'Do While due < minHELBAmt


                    Dim result As DialogResult
                    result = MessageBox.Show("The HELB repayment amount in file is less than the authorised min Amount (Ksh" & conMinHELBAmt.ToString() & ")." & vbCrLf & "Please make adjustment to this record", "HELB alert", MessageBoxButtons.YesNo, MessageBoxIcon.Information)

                    If result = Windows.Forms.DialogResult.No Then
                        Return
                    Else
                        Call EditEmpHELB(myID)
                        EmpHELBDialog.RepaymentpmTextBox.Focus()
                    End If

                End If

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "HELB Error!")
            End Try

        Else
            HELBTextBox.Enabled = False
            HELBTextBox.Text = "0.00"
        End If

    End Sub

    Public Sub InitialSACCO(ByVal EmpID As Integer)

        '*********************Initialise SACCO ************
        If isSACCO = True Then 'get the designated repayment amount
            SACCOTextBox.Enabled = True
            Try
                'select all the records in the table and 
                Me.EmpSACCOTableAdapter.Fill(Me.MyDataSet.EmpSACCO)
                Dim aOption As Array = Me.MyDataSet.EmpSACCO.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpSACCORow
                Dim starts As Date
                Dim ends As Date
                Dim dep As Double = 0
                Dim bal As Double = 0

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        mySACCOID = .PayeeID
                        dep = .Depositpm
                        starts = .StartDate
                        ends = .EndDate
                    End With
                Next

                If starts <= Date.Today() And ends >= Date.Today() Then SACCOAmt = dep

                If SACCOAmt > 0 Then
                    SACCOTextBox.Text = Round(SACCOAmt, 2, MidpointRounding.AwayFromZero).ToString("###,###.00")
                Else
                    SACCOTextBox.Text = "0.00"
                End If

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Life Insurance Error!")
            End Try
        Else
            SACCOTextBox.Text = "0.00"
            SACCOTextBox.ReadOnly = True
        End If

    End Sub

    Public Sub LoanBenefitCalc(ByVal EmpID As Integer)

        '*********************Initialise Loan ************
        If isLoan = True Then 'get the designated repayment amount
            Me.LoanRepayTextBox.Enabled = True
            Me.IntBenefitTextBox.Enabled = True
            Try
                'select all the records in the table and 
                Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
                Dim aOption As Array = Me.MyDataSet.EmpLoan.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpLoanRow
                Dim myInt As Double = 0
                Dim repay As Double = 0
                Dim bal As Double = 0
                Dim starts As Date
                Dim ends As Date
                Dim emp As Boolean = False

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        emp = .Employer
                        bal = .Bal
                        myInt = .IntRate
                        repay = .Repaypm
                        starts = .StartDate
                        ends = .EndDate
                    End With
                Next

                If bal > 0 Then
                    If starts <= Date.Today() And ends >= Date.Today() And bal >= repay Then
                        LoanAmt = repay
                    ElseIf starts <= Date.Today() And ends >= Date.Today() And bal < repay Then
                        LoanAmt = bal
                    End If
                    If ends < Date.Now() Then
                        Dim result As DialogResult
                        result = MessageBox.Show("Employee has a closed loan but has a unpaid balance in file. Would you like to clear the balance?", "Uncleared Loan", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                        If result = Windows.Forms.DialogResult.Yes Then
                            LoanAmt = bal
                        End If
                    End If
                End If

                LoanRepayTextBox.Text = Round(LoanAmt, 2, MidpointRounding.AwayFromZero).ToString("###,###.00")

                If emp = True Then
                    IntBenefitTextBox.Visible = True
                    intBenefitLabel.Visible = True
                    LoanRepayTextBox.Size = New Size(70, 20)
                    If myInt < conMinInt Then
                        intBenefit = (conMinInt - myInt) * repay
                        'msgLoanInt = "Loan Interest:" & vbCrLf & "The employee has a company loan at a lower interest. The fringe benefit on this loan is computed for tax as Ksh" & intBenefit.ToString()
                    End If
                Else
                    IntBenefitTextBox.Visible = False
                    intBenefitLabel.Visible = False
                    LoanRepayTextBox.Size = New Size(199, 20)
                End If

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Loan Int Error!")
            End Try
        Else
            LoanRepayTextBox.Text = "0.00"
            LoanRepayTextBox.Size = New Size(199, 20)
            IntBenefitTextBox.Enabled = False
            'IntBenefitTextBox.Text = "0.00"
            LoanRepayTextBox.Enabled = False
            IntBenefitTextBox.Visible = False
            intBenefitLabel.Visible = False
        End If

        IntBenefitTextBox.Text = intBenefit
        FormatMe(Me.LoanRepayTextBox)
        FormatMe(Me.IntBenefitTextBox)

    End Sub

    'Public Sub AllowedOwnProvidend(ByVal EmpID As Integer)

    '    '*********************Initialise OwnProvidend Insurance************
    '    Try
    '        Dim prem As Double = 0
    '        If isLife = True Then 'get the designated repayment amount
    '            OwnProvidendAllowedTextBox.Enabled = True
    '            OwnProvidePaidTextBox.Enabled = True
    '            'select all the records in the table and 
    '            Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
    '            Dim myRows As Array = Me.MyDataSet.EmpLifeInsure.Select("EmployeeID = " & EmpID)
    '            'put them in array or rows
    '            Dim myRow As MainDataSet.EmpLifeInsureRow

    '            'loop them in a
    '            Dim starts As Date
    '            Dim ends As Date
    '            Dim reg As Boolean = False

    '            'loop them in a
    '            For Each myRow In myRows
    '                With myRow
    '                    reg = .registered
    '                    prem = .PremiumPM
    '                    starts = .StartDate
    '                    ends = .EndDate
    '                End With
    '            Next

    '            If prem > 0 Then

    '                If starts <= Date.Now() And ends > Date.Now() Then

    '                    If reg = True Then

    '                        If starts >= conOtherStart Then

    '                            Me.InsureReliefTextBox.Text = conInsureRelief
    '                            'Dim premPC As Double = PerInsureRate * prem
    '                            If BasicPayTextBox.Text = "" Then FormatMe(BasicPayTextBox)
    '                            allowedLifePrem = System.Math.Min((conPensionRate * CDec(BasicPayTextBox.Text)), conPensionAmt)
    '                            allowedLifePrem = System.Math.Min(prem, allowedLifePrem)
    '                            'the full amt should include nssf paid is 20,000
    '                            If allowedLifePrem >= conPensionAmt Then allowedLifePrem = allowedLifePrem - allowedNSSFAmt

    '                        Else


    '                        End If 'starts


    '                        If prem > allowedLifePrem Then
    '                            taxableLifePrem = prem - allowedLifePrem
    '                        End If

    '                    Else
    '                        allowedLifePrem = 0
    '                        taxableLifePrem = CDec(Me.OwnProvidePaidTextBox.Text)
    '                        OwnProvidendAllowedTextBox.Enabled = False
    '                        OwnProvidePaidTextBox.Enabled = False
    '                    End If 'reg

    '                    Me.OwnProvidendAllowedTextBox.Text = allowedLifePrem
    '                    Me.OwnProvidePaidTextBox.Text = prem

    '                Else

    '                End If 'starts, ends

    '            Else 'isLife
    '                allowedLifePrem = 0
    '                taxableLifePrem = CDec(Me.OwnProvidePaidTextBox.Text)
    '                OwnProvidendAllowedTextBox.Enabled = False
    '                OwnProvidePaidTextBox.Enabled = False
    '            End If 'isLife

    '        End If 'premium paid

    '    Catch ex As Exception
    '        MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Life Insurance Error!")
    '    End Try

    '    Call FormatMe(Me.OwnProvidePaidTextBox)
    '    Call FormatMe(Me.OwnProvidendAllowedTextBox)

    'End Sub

    Public Sub AllowedEmpPensionEmp(ByVal EmpID As Integer)

        '*********************Initialise EmpProvidend Insurance************
        Try
            If isPension = True Then 'get the designated repayment amount

                'select all the records in the table and 
                Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
                Dim aOption As Array = Me.MyDataSet.EmpPension.Select("EmployerPaid = False and EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpPensionRow

                Dim prem As Double = 0
                Dim reg As Boolean = False
                Dim empPay As Boolean = False
                Dim start As Date
                Dim ends As Date
                'loop them in a
                For Each sOption In aOption

                    With sOption

                        myPensionEmpID = .PayeeID
                        prem = .PremiumPM
                        start = .StartDate
                        ends = .EndDate
                        reg = .Registered
                        empPay = .EmployerPaid

                    End With

                Next

                'check if OwnProvidend has already topped the limit (20,000)
                If allowedLifePrem >= conPensionAmt Then 'check OwnProvidend balance
                    'there will be no further allowablePension
                    If empPay = True Then
                        Me.EmployerPensionPaidTextBox.Text = prem
                        Me.EmployerProvidendAllowedTextBox.Text = 0
                        Me.OwnProvidePaidTextBox.Text = 0.0
                        Me.OwnProvidendAllowedTextBox.Text = 0.0
                    Else
                        Me.OwnProvidePaidTextBox.Text = prem
                        Me.OwnProvidendAllowedTextBox.Text = 0
                        Me.EmployerPensionPaidTextBox.Text = 0.0
                        Me.EmployerProvidendAllowedTextBox.Text = 0.0
                    End If

                    'FormatMe(Me.PensionAllowedTextBox)
                    taxableProvidend = CDec(EmployerPensionPaidTextBox.Text)

                    'Exit Sub 'exit OwnProvident Balance
                Else 'continue OwnProvidend Balance

                    remPension = conPensionAmt - allowedLifePrem

                    EmployerPensionPaidTextBox.Enabled = True
                    EmployerProvidendAllowedTextBox.Enabled = True
                    EmployerProvidendAllowedTextBox.ReadOnly = True

                    If start <= Date.Today() And ends > Date.Today() Then 'start started and not ended

                        If reg = True Then 'reg

                            'find out the lowest value of three
                            Dim allowPremPC As Decimal = 0
                            FormatMe(BasicPayTextBox)
                            allowPremPC = BasicPayTextBox.Text * (conPensionRate)

                            allowedProvidend = System.Math.Min(prem, allowPremPC)
                            allowedProvidend = System.Math.Min(allowedProvidend, remPension)

                            If allowedProvidend + allowedLifePrem >= conPensionAmt Then allowedProvidend = allowedProvidend - allowedNSSFAmt

                            If prem > allowedProvidend Then
                                taxableProvidend = prem - allowedProvidend
                            End If

                        Else 'continue reg

                            allowedProvidend = 0
                            taxableProvidend = EmployerPensionPaidTextBox.Text

                        End If 'end reg

                    End If 'end started and not ended
                    If empPay = True Then
                        Me.EmployerPensionPaidTextBox.Text = prem
                        Me.EmployerProvidendAllowedTextBox.Text = allowedProvidend
                        Me.OwnProvidePaidTextBox.Text = 0.0
                        Me.OwnProvidendAllowedTextBox.Text = 0.0
                    Else
                        Me.OwnProvidePaidTextBox.Text = prem
                        Me.OwnProvidendAllowedTextBox.Text = allowedProvidend
                        Me.EmployerPensionPaidTextBox.Text = 0.0
                        Me.EmployerProvidendAllowedTextBox.Text = 0.0
                    End If


                    FormatMe(Me.EmployerPensionPaidTextBox)
                    FormatMe(Me.EmployerProvidendAllowedTextBox)

                    FormatMe(Me.OwnProvidePaidTextBox)
                    FormatMe(Me.OwnProvidendAllowedTextBox)

                End If 'end OwnProvidend Balance

            Else 'continue isPension
                'EmployerPensionTextBox.Text = 0
                'PensionAllowedTextBox.Text = 0
                EmployerPensionPaidTextBox.Enabled = False
                EmployerProvidendAllowedTextBox.Enabled = False
            End If 'end isPension

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Providend Error!")
        End Try

    End Sub

    Public Sub AllowedEmpPensionOwn(ByVal EmpID As Integer)

        '*********************Initialise EmpProvidend Insurance************
        Try
            If isPension = True Then 'get the designated repayment amount

                'select all the records in the table and 
                Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
                Dim aOption As Array = Me.MyDataSet.EmpPension.Select("EmployerPaid = True and EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpPensionRow

                Dim prem As Double = 0
                Dim reg As Boolean = False
                Dim empPay As Boolean = False
                Dim start As Date
                Dim ends As Date
                'loop them in a
                For Each sOption In aOption

                    With sOption

                        myPensionOwnID = .PayeeID
                        prem = .PremiumPM
                        start = .StartDate
                        ends = .EndDate
                        reg = .Registered
                        empPay = .EmployerPaid

                    End With

                Next

                'check if OwnProvidend has already topped the limit (20,000)
                If allowedLifePrem >= conPensionAmt Then 'check OwnProvidend balance
                    'there will be no further allowablePension
                    If empPay = True Then
                        Me.EmployerPensionPaidTextBox.Text = prem
                        Me.EmployerProvidendAllowedTextBox.Text = 0
                        Me.OwnProvidePaidTextBox.Text = 0.0
                        Me.OwnProvidendAllowedTextBox.Text = 0.0
                    Else
                        Me.OwnProvidePaidTextBox.Text = prem
                        Me.OwnProvidendAllowedTextBox.Text = 0
                        Me.EmployerPensionPaidTextBox.Text = 0.0
                        Me.EmployerProvidendAllowedTextBox.Text = 0.0
                    End If

                    'FormatMe(Me.PensionAllowedTextBox)
                    taxableProvidend = CDec(EmployerPensionPaidTextBox.Text)

                    'Exit Sub 'exit OwnProvident Balance
                Else 'continue OwnProvidend Balance

                    remPension = conPensionAmt - allowedLifePrem

                    EmployerPensionPaidTextBox.Enabled = True
                    EmployerProvidendAllowedTextBox.Enabled = True
                    EmployerProvidendAllowedTextBox.ReadOnly = True

                    If start <= Date.Today() And ends > Date.Today() Then 'start started and not ended

                        If reg = True Then 'reg

                            'find out the lowest value of three
                            Dim allowPremPC As Decimal = 0
                            FormatMe(BasicPayTextBox)
                            allowPremPC = BasicPayTextBox.Text * (conPensionRate)

                            allowedProvidend = System.Math.Min(prem, allowPremPC)
                            allowedProvidend = System.Math.Min(allowedProvidend, remPension)

                            If allowedProvidend + allowedLifePrem >= conPensionAmt Then allowedProvidend = allowedProvidend - allowedNSSFAmt

                            If prem > allowedProvidend Then
                                taxableProvidend = prem - allowedProvidend
                            End If

                        Else 'continue reg

                            allowedProvidend = 0
                            taxableProvidend = EmployerPensionPaidTextBox.Text

                        End If 'end reg

                    End If 'end started and not ended
                    If empPay = True Then
                        Me.EmployerPensionPaidTextBox.Text = prem
                        Me.EmployerProvidendAllowedTextBox.Text = allowedProvidend
                        Me.OwnProvidePaidTextBox.Text = 0.0
                        Me.OwnProvidendAllowedTextBox.Text = 0.0
                    Else
                        Me.OwnProvidePaidTextBox.Text = prem
                        Me.OwnProvidendAllowedTextBox.Text = allowedProvidend
                        Me.EmployerPensionPaidTextBox.Text = 0.0
                        Me.EmployerProvidendAllowedTextBox.Text = 0.0
                    End If


                    FormatMe(Me.EmployerPensionPaidTextBox)
                    FormatMe(Me.EmployerProvidendAllowedTextBox)

                    FormatMe(Me.OwnProvidePaidTextBox)
                    FormatMe(Me.OwnProvidendAllowedTextBox)

                End If 'end OwnProvidend Balance

            Else 'continue isPension
                'EmployerPensionTextBox.Text = 0
                'PensionAllowedTextBox.Text = 0
                EmployerPensionPaidTextBox.Enabled = False
                EmployerProvidendAllowedTextBox.Enabled = False
            End If 'end isPension

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Providend Error!")
        End Try

    End Sub

    Public Sub AllowedEducCalc(ByVal EmpID As Integer)
        '*********************Initialise Education Insurance************
        If isEduc = True Then 'get the designated repayment amount
            EducInsureTextBox.Enabled = True
            EducAllowedTextBox.Enabled = True
            Try
                'select all the records in the table and 
                Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
                Dim myRows As Array = Me.MyDataSet.EmpEducInsure.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim myRow As MainDataSet.EmpEducInsureRow

                Dim reg As Boolean = False
                Dim prem As Double = 0
                Dim starts As Date
                Dim ends As Date

                'loop them in a
                For Each myRow In myRows
                    With myRow
                        myEducID = .PayeeID
                        reg = .registered
                        prem = .Premiumpm
                        starts = .StartDate
                        ends = .EndDate
                    End With
                Next

                If reg = True And starts <= Date.Today() And ends > Date.Today() Then

                    'compute the value of allowed EducInsure Premium
                    If starts > conOtherStart And DateDiff(DateInterval.Year, starts, ends) > 10 Then
                        allowedEducPrem = conOtherInsureRate * prem
                        'take the minimum of the two
                        If allowedEducPrem > conOtherInsureAmt Then
                            allowedEducPrem = conOtherInsureAmt
                            taxableEducPrem = prem - conOtherInsureAmt
                        Else
                            taxableEducPrem = prem - allowedEducPrem
                        End If

                    End If

                End If 'end reg

                Me.EducInsureTextBox.Text = prem
                Me.EducAllowedTextBox.Text = allowedEducPrem

                Call FormatMe(Me.EducAllowedTextBox)
                Call FormatMe(Me.EducInsureTextBox)

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Education Insurance Error!")
            End Try
        End If

    End Sub

    Public Sub AllowedHomeCalc(ByVal EmpID As Integer)
        '*********************Initialise Home Owner************
        If isHomeOwner = True Then 'get the designated repayment amount
            HomeAllowTextBox.Enabled = True
            HomeIntPaidTextBox.Enabled = True
            Try
                'select all the records in the table and 
                Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)
                Dim aOption As Array = Me.MyDataSet.EmpOwnerOccupied.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpOwnerOccupiedRow

                Dim reg As Boolean = False
                Dim repay As Integer = 0
                Dim starts As Date
                Dim ends As Date

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        myOwnerOccupierID = .PayeeID
                        reg = .registered
                        repay = .InterestPaid
                        starts = .StartDate
                        ends = .EndDate
                    End With
                Next

                If reg = True Then

                    If starts <= Date.Today() And ends >= Date.Today() Then
                        If repay > conMaxOwnerInt Then
                            taxableHome = repay - conMaxOwnerInt
                            allowableHome = conMaxOwnerInt
                        Else
                            taxableHome = 0
                            allowableHome = repay
                        End If
                    End If

                End If

                Me.HomeAllowTextBox.Text = allowableHome
                Me.HomeIntPaidTextBox.Text = repay

                Call FormatMe(Me.HomeIntPaidTextBox)
                Call FormatMe(Me.HomeAllowTextBox)

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Home Owner Error!")
            End Try

        End If

    End Sub

    Public Sub AllowedHOSPCalc(ByVal EmpID As Integer)
        '*********************Initialise HOS Plan************
        If isHOSP = True Then 'get the designated repayment amount
            HOSPlanPaidTextBox.Enabled = True
            HOSPAllowTextBox.Enabled = True
            Try
                'select all the records in the table and 
                Me.EmpHOSPTableAdapter.Fill(Me.MyDataSet.EmpHOSP)
                Dim aOption As Array = Me.MyDataSet.EmpHOSP.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpHOSPRow

                Dim prem As Integer = 0
                Dim yr As Double = 0
                Dim starts As Date
                Dim ends As Date

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        myHOSPID = .PayeeID
                        prem = .Depositpm
                        starts = .StartDate
                        ends = .EndDate
                    End With
                Next

                If starts <= Date.Today() And ends > Date.Today() Then
                    If DateDiff(DateInterval.Year, starts, Date.Today()) <= conHOSPYr Then
                        If prem > conHOSPpm Then
                            allowedHOSP = conHOSPpm
                            taxableHOSP = prem - conHOSPpm
                        Else
                            allowedHOSP = prem
                            taxableHOSP = 0
                        End If

                    End If

                End If

                HOSPlanPaidTextBox.Text = prem
                HOSPAllowTextBox.Text = allowedHOSP

                Call FormatMe(Me.HOSPAllowTextBox)
                Call FormatMe(Me.HOSPlanPaidTextBox)

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Initial HOSP Error!")
            End Try

        End If

    End Sub

    Public Sub InitialMedical(ByVal EmpID As Integer)
        '*********************Initialise Life Insurance************
        If isMedical = True Then 'get the designated repayment amount

            MedicalAllowedTextbox.Enabled = True
            MedicalPaidTextBox.Enabled = True

            Try
                'select all the records in the table and 
                Me.EmpMedicalTableAdapter.Fill(Me.MyDataSet.EmpMedical)
                Dim aOption As Array = Me.MyDataSet.EmpMedical.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpMedicalRow

                Dim reg As Boolean = False
                Dim freq As Boolean = False
                Dim paid As Double = 0

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        myMedicalID = .EmpPayeeID
                        paid = .AmountPaid
                        reg = .RegScheme
                        freq = .pa
                    End With
                Next

                If reg = True Then
                    If freq = True Then
                        allowedMedicalPrem = paid
                    Else
                        allowedMedicalPrem = (paid / 12)
                    End If
                Else
                    If freq = True Then
                        taxableMedicalPrem = paid
                    Else
                        taxableMedicalPrem = (paid / 12)
                    End If

                End If

                If isOtherDir Then 'check this, summ up for the sevaral months
                    'select all the records in the table and 
                    Dim myArrays As Array = EmployeeList.MyDataSet.PayslipItems.Select("EmployeeID = " & EmpID)
                    'put them in array or rows
                    Dim myArray As MainDataSet.PayslipItemsRow

                    Dim check As Decimal = 0
                    'loop them in a
                    For Each myArray In myArrays
                        With myArray
                            check = .MedicalDirector
                        End With
                    Next

                    Dim newCheck As Decimal = check + paid

                    If newCheck > conMaxDirMed Then
                        taxableMedicalPrem = newCheck - conMaxDirMed
                        If check < conMaxDirMed Then
                            allowedMedicalPrem = conMaxDirMed - check
                        Else
                            allowedMedicalPrem = 0
                        End If
                    Else
                        taxableMedicalPrem = 0
                        allowedMedicalPrem = paid
                    End If

                End If

                Me.MedicalPaidTextBox.Text = paid
                Me.MedicalAllowedTextbox.Text = allowedMedicalPrem

                Call FormatMe(Me.MedicalAllowedTextbox)
                Call FormatMe(Me.MedicalPaidTextBox)

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Medical Error!")
            End Try

        End If

    End Sub

    Public Sub InitialFurniture(ByVal EmpID As Integer)
        '*********************Initialise Life Insurance************
        If isFurniture = True Then 'get the designated repayment amount
            FringFurnitureTextBox.Enabled = True
            Try
                'select all the records in the table and 
                Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
                Dim aOption As Array = Me.MyDataSet.EmpFurniture.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpFurnitureRow

                Dim ren As Boolean = False
                Dim rent As Double = 0
                Dim value As Double = 0

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        ren = .rented
                        rent = .Rentpm
                        value = .Cost
                    End With
                Next

                If ren = True Then
                    fringFurn = rent
                Else
                    fringFurn = (conFurn) * value
                End If
                If fringFurn > 0 Then
                    FringFurnitureTextBox.Text = Round(fringFurn, 2, MidpointRounding.AwayFromZero).ToString("###,###.00")
                Else
                    FringFurnitureTextBox.Text = "0.00"
                End If

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Initial Furniture Error!")
            End Try
        Else
            FringFurnitureTextBox.Enabled = False
            FringFurnitureTextBox.Text = "0.00"
        End If

    End Sub

    Public Sub InitialFees(ByVal EmpID As Integer)
        '*********************Initialise Life Insurance************
        If isFees = True Then 'get the designated repayment amount
            SchFeesPaidTextBox.Enabled = True
            FringeFeesTextBox.Enabled = False
            Try
                'select all the records in the table and 
                Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
                Dim aOption As Array = Me.MyDataSet.EmpFees.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpFeesRow

                Dim taxed As Boolean = False
                Dim fee As Double = 0

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        'fee = Round((.Amount), 2, MidpointRounding.AwayFromZero).ToString()
                        fee = .Amount
                        taxed = .EmployerTaxed
                    End With
                Next

                If taxed = False Then
                    feeBenefit = Round(fee, 2, MidpointRounding.AwayFromZero).ToString()
                    Dim myMod As Decimal = feeBenefit Mod 0.05D

                    If myMod <= 0.024 Then
                        feeBenefit = System.Math.Round((feeBenefit - myMod), 2, MidpointRounding.AwayFromZero)
                    Else
                        feeBenefit = System.Math.Round((feeBenefit - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
                    End If
                    FringeFeesTextBox.Text = feeBenefit.ToString("###,###.00")
                Else
                    feeBenefit = 0
                    FringeFeesTextBox.Text = feeBenefit.ToString("0.00")
                End If

                If fee > 0 Then
                    fee = Round(fee, 2, MidpointRounding.AwayFromZero).ToString()
                    Dim myMod As Decimal = fee Mod 0.05D

                    If myMod <= 0.024 Then
                        fee = System.Math.Round((fee - myMod), 2, MidpointRounding.AwayFromZero)
                    Else
                        fee = System.Math.Round((fee - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
                    End If
                    SchFeesPaidTextBox.Text = fee.ToString("###,###.00")
                Else
                    SchFeesPaidTextBox.Text = "0.00"
                End If

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Fees Error!")
            End Try
        Else
            SchFeesPaidTextBox.Text = "0.00"
            SchFeesPaidTextBox.Enabled = False
            FringeFeesTextBox.Enabled = False
            FringeFeesTextBox.Text = "0.00"
        End If

    End Sub

    Private Sub OtherPayCalc(ByVal EmpID As Integer)

        Try
            'select all the records in the table and 
            Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)
            Dim myArrays As Array = Me.MyDataSet.EmpAllowances.Select("EmployeeID = " & EmpID.ToString())
            'put them in array or rows
            Dim myArray As MainDataSet.EmpAllowancesRow

            Dim taxedInKind As Decimal = 0
            Dim allowedInKind As Decimal = 0

            Dim iamt As Decimal = 0
            Dim oamt As Decimal = 0
            Dim tamt As Decimal = 0
            Dim ink As Boolean = True
            Dim chagd As Boolean = True

            'loop them in a
            For Each myArray In myArrays
                With myArray
                    chagd = .Charged
                    If chagd = False Then
                        ink = .InKind
                        If ink = True Then
                            iamt += .Amount
                        Else
                            oamt += .Amount
                        End If
                    End If
                End With
            Next

            OtherIncomesTextBox.Text = oamt
            InKindTextBox.Text = iamt
            If (iamt + fringTel) > conMaxInKind Then
                allowedInKind = 0
                taxedInKind = iamt + oamt
            Else
                allowedInKind = (iamt + fringTel)
                taxedInKind = 0
            End If

            taxedAllowance = (oamt + iamt) - allowedInKind

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Inkind Calculation Error!")
        End Try

    End Sub

    Private Sub OtherDedCalc(ByVal EmpID As Integer)

        Try
            'select all the records in the table and 
            Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
            Dim myArrays As Array = Me.MyDataSet.EmpDeductions.Select("EmployeeID = " & EmpID.ToString())
            'put them in array or rows
            Dim myArray As MainDataSet.EmpDeductionsRow

            Dim amt As Decimal = 0
            Dim chagd As Boolean = True

            'loop them in a
            For Each myArray In myArrays
                With myArray
                    chagd = .Charged
                    If chagd = False Then
                        amt += .Amount
                    End If
                End With
            Next

            OtherDeductionTextBox.Text = amt

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Deductions Error!")
        End Try

    End Sub

    Private Sub CheckRetire(ByVal EmpID As Integer)

        If DateDiff(DateInterval.Year, Now(), DoB) > 65 And isRetiree = False Then

            Try
                'select all the records in the table and 
                Me.RemindRetireTableAdapter.Fill(Me.MyDataSet.RemindRetire)
                Dim aOption As Array = Me.MyDataSet.RemindRetire.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.RemindRetireRow

                Dim reminder As Boolean = False

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        reminder = .Remind
                    End With
                Next

                If reminder = False Then

                    Dim result As DialogResult
                    result = MessageBox.Show("This employee is older than 65. Would you like to compute payslip as employee or retiree?" & vbCr & vbCr & _
                    "Click Yes to continue as normal employee, Click No to compute as Retiree", "Employee / Retiree", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                    If result = Windows.Forms.DialogResult.Yes Then
                        Me.RetireePensionTextBox.Visible = False
                        Dim result2 As DialogResult
                        result2 = MessageBox.Show("Would you like to be reminded again about this employee status?", "Remind me", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                        If result2 = Windows.Forms.DialogResult.Yes Then
                            Call EditReminder(EmpID)
                        End If
                    Else
                        Me.RetireePensionTextBox.Visible = True
                    End If

                End If

            Catch ex As Exception

                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Initial Furniture Error!")
            End Try

        End If

    End Sub

    Private Sub AdvanceBalance(ByVal EmpID As Integer)

        Dim myRows As Array = Me.MyDataSet.Advances.Select("EmployeeID = " & EmpID.ToString())
        'put them in array or rows 'put them in array or rows
        Dim myRow As MainDataSet.AdvancesRow

        Dim bal As Double = 0
        Dim dat As Double = 0

        'loop them in a
        For Each myRow In myRows
            With myRow
                bal += .Balance
                dat = DateDiff(DateInterval.Day, .DateTaken, Date.Now())

            End With
        Next

        If bal > 0 Then

            bal = Round(bal, 2, MidpointRounding.AwayFromZero).ToString()
            Dim myMod As Decimal = bal Mod 0.05D

            If myMod <= 0.024 Then
                bal = System.Math.Round((bal - myMod), 2, MidpointRounding.AwayFromZero)
            Else
                bal = System.Math.Round((bal - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
            End If
            Me.AdvanceTextBox.Text = bal
        Else
            Me.AdvanceTextBox.Text = "0.00"
        End If

        FormatMe(Me.AdvanceTextBox)

    End Sub

    Private Sub InitialLifeInsureRelief(ByVal empID As Integer)

        Dim myRows As Array = Me.MyDataSet.EmpLifeInsure.Select("EmployeeID = " & empID.ToString())
        'put them in array or rows 'put them in array or rows
        'Dim myRow As MainDataSet.AdvancesRow
        If isLife = True Then 'get the designated repayment amount

            ' Dim prem As Double = 0
            Dim starts As Date
            Dim ends As Date
            Dim reg As Boolean = False

            'loop them in a
            For Each myRow As MainDataSet.EmpLifeInsureRow In myRows
                With myRow
                    ' prem = .PremiumPM
                    starts = .StartDate
                    ends = .EndDate
                    reg = .registered
                    myLifeInsureEmpID = .PayeeID
                End With
            Next

            If reg = True Then

                If starts > conOtherStart AndAlso ends > Date.Today() Then
                    FormatMe(Me.LifeInsurePaidTextBox)
                    If Not CDec(Me.LifeInsurePaidTextBox.Text) > 0 Then
                        conInsureRelief = 0
                    End If
                Else
                    conInsureRelief = 0
                End If

            Else
                conInsureRelief = 0
            End If
        Else
            conInsureRelief = 0
        End If

        Me.InsureReliefTextBox.Text = conInsureRelief

        Call FormatMe(Me.LifeInsureAllowedTextBox)
        Call FormatMe(Me.LifeInsurePaidTextBox)
        Call FormatMe(Me.InsureReliefTextBox)


        ''*********************Initialise OwnProvidend Insurance************
        'Try
        '    Dim prem As Double = 0
        '    If isLife = True Then 'get the designated repayment amount
        '        OwnProvidendAllowedTextBox.Enabled = True
        '        OwnProvidePaidTextBox.Enabled = True
        '        'select all the records in the table and 
        '        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
        '        Dim myRows As Array = Me.MyDataSet.EmpLifeInsure.Select("EmployeeID = " & empID)
        '        'put them in array or rows
        '        Dim myRow As MainDataSet.EmpLifeInsureRow

        '        'loop them in a
        '        Dim starts As Date
        '        Dim ends As Date
        '        Dim reg As Boolean = False

        '        'loop them in a
        '        For Each myRow In myRows
        '            With myRow
        '                reg = .registered
        '                prem = .PremiumPM
        '                starts = .StartDate
        '                ends = .EndDate
        '            End With
        '        Next

        '        If prem > 0 Then

        '            If starts <= Date.Now() And ends > Date.Now() Then

        '                If reg = True Then

        '                    If starts >= conOtherStart Then

        '                        Me.InsureReliefTextBox.Text = conInsureRelief
        '                        'Dim premPC As Double = PerInsureRate * prem
        '                        If BasicPayTextBox.Text = "" Then FormatMe(BasicPayTextBox)
        '                        allowedLifePrem = System.Math.Min((conPensionRate * CDec(BasicPayTextBox.Text)), conPensionAmt)
        '                        allowedLifePrem = System.Math.Min(prem, allowedLifePrem)
        '                        'the full amt should include nssf paid is 20,000
        '                        If allowedLifePrem >= conPensionAmt Then allowedLifePrem = allowedLifePrem - allowedNSSFAmt

        '                    Else

        '                        conInsureRelief = 0

        '                    End If 'starts


        '                    If prem > allowedLifePrem Then
        '                        taxableLifePrem = prem - allowedLifePrem
        '                    End If

        '                Else
        '                    conInsureRelief = 0
        '                    allowedLifePrem = 0
        '                    taxableLifePrem = CDec(Me.OwnProvidePaidTextBox.Text)
        '                    OwnProvidendAllowedTextBox.Enabled = False
        '                    OwnProvidePaidTextBox.Enabled = False
        '                End If 'reg

        '                Me.OwnProvidendAllowedTextBox.Text = allowedLifePrem
        '                Me.OwnProvidePaidTextBox.Text = prem

        '            Else
        '                conInsureRelief = 0

        '            End If 'starts, ends

        '        Else 'isLife
        '            conInsureRelief = 0
        '            allowedLifePrem = 0
        '            taxableLifePrem = CDec(Me.OwnProvidePaidTextBox.Text)
        '            OwnProvidendAllowedTextBox.Enabled = False
        '            OwnProvidePaidTextBox.Enabled = False
        '        End If 'isLife

        '    End If 'premium paid

        'Catch ex As Exception
        '    MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Life Insurance Error!")
        'End Try

        'Call FormatMe(Me.OwnProvidePaidTextBox)
        'Call FormatMe(Me.OwnProvidendAllowedTextBox)
        'Call FormatMe(Me.InsureReliefTextBox)



    End Sub

#End Region

#Region "FringeBenefits - Sets Values of Fringe Benefits"


    Public Sub FringElecValue()
        '****************** Start Elec ******************
        If isElec = True Then
            FringElecTextBox.Enabled = True
            If isAgr = True Then
                fringElec = conElecAgr
            Else
                fringElec = conElecOther
            End If

        Else
            FringElecTextBox.Enabled = False
            FringElecTextBox.Text = "0.00"
        End If
        FormatMe(FringElecTextBox)

        '******************* End Elec ******************
    End Sub

    Public Sub FringWaterValue()
        '****************** Start Water ******************
        If isWater = True Then
            FringWaterTextBox.Enabled = True
            If isAgr = True Then
                fringWater = conWaterAgr
            Else
                fringWater = conWaterOther
            End If
            FringWaterTextBox.Text = fringWater.ToString("###,###.00")
        Else
            FringWaterTextBox.Text = "0.00"
            FringWaterTextBox.Enabled = False
        End If

        '****************** End Water ******************
    End Sub

    Public Sub FringMaidValue()

        If isMaid = True Then
            FringMaidTextBox.Enabled = True
            fringMaid = conMaid
            FringMaidTextBox.Text = fringMaid.ToString("###,###.00")
        Else
            FringMaidTextBox.Enabled = False
            FringMaidTextBox.Text = "0.00"
        End If

    End Sub

    Public Sub fringHousingValue(ByVal EmpID As Integer)

        '********************* Initialise Housing ************
        If isHouse = True Then 'get the designated repayment amount

            'FringHouseTextBox.Visible = True
            'RentPaidTextBox.Visible = True

            Try
                'select all the records in the table and 
                Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
                Dim aOption As Array = Me.MyDataSet.EmpHousing.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim sOption As MainDataSet.EmpHousingRow

                Dim myRent As Double = 0
                Dim myValue As Double = 0
                Dim eOwn As Boolean = False

                'loop them in a
                For Each sOption In aOption
                    With sOption
                        eOwn = .EmployerOwn
                        myRent = .EmployeeRent
                        myValue = .MarketValue
                    End With
                Next

                If eOwn = True Then

                    If myRent < myValue Then
                        myRent = myValue
                    Else
                        myRent = myRent
                    End If

                End If

                If isAgr = True Then
                    rentRate = conRentAgr
                Else
                    rentRate = conRentOther
                End If

                Dim r As Double = (rentRate) * CDbl(BasicPayTextBox.Text)

                fringHousing = System.Math.Max(myRent, r)

                FringHouseTextBox.Text = fringHousing.ToString("###,###.00")
                ValueOfQuatersTextBox.Text = myRent.ToString("###,###.00")

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Initial Rent Error!")
            End Try

        Else

            'FringHouseTextBox.Enabled = False
            'RentPaidTextBox.Enabled = False

            FringHouseTextBox.Text = "0.00"
            ValueOfQuatersTextBox.Text = "0.00"

        End If

    End Sub

    Public Sub FringTelValue()
        '****************** Start Tel ******************
        If isTel = True Then

            FringTelTextBox.Enabled = True
            TelCostTextBox.Enabled = True

            fringTel = (conTel) * TelCostTextBox.Text
            'FringTelTextBox.Text = fringTel.ToString("###,###.00")

        Else

            'TelCostTextBox.Text = "0.00"
            'FringTelTextBox.Text = "0.00"
            FringTelTextBox.Enabled = True
            TelCostTextBox.Enabled = True

        End If

        FormatMe(Me.TelCostTextBox)
        FormatMe(Me.FringTelTextBox)

    End Sub

    Private Sub FringGardenValue()

        If isGarden = True Then
            FringeGardenTextBox.Enabled = True
            fringGarden = conGarden
            FringeGardenTextBox.Text = fringGarden.ToString("###,###.00")
        Else
            FringeGardenTextBox.Enabled = False
            FringeGardenTextBox.Text = "0.00"
        End If

    End Sub

    Private Sub FringWatchValue()

        If isWatch = True Then
            FringWatchTextBox.Enabled = True
            fringWatch = conWatch
            FringWatchTextBox.Text = fringWatch.ToString("###,###.00")
        Else
            FringWatchTextBox.Enabled = False
            FringWatchTextBox.Text = "0.00"
        End If

    End Sub

    Private Sub FringCarValue(ByVal EmpID As Integer)

        If isCar = True Then
            CarValueTextBox.Enabled = True
            FringCarTextBox.Enabled = True
            '*********************Initialise Life Insurance************
            Try
                'select all the records in the table and 
                Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
                Dim myRows As Array = Me.MyDataSet.EmpCar.Select("EmployeeID = " & EmpID.ToString())
                'put them in array or rows
                Dim myRow As MainDataSet.EmpCarRow

                Dim ben As Integer = 0

                'loop them in a
                For Each myRow In myRows
                    With myRow
                        ben = .CarValue
                    End With
                Next

                fringCar = conCarRate * ben

                If fringCar > 0 Then
                    FringCarTextBox.Text = Round(fringCar, 2, MidpointRounding.AwayFromZero)
                Else
                    FringCarTextBox.Text = "0.00"
                End If

                If ben > 0 Then
                    CarValueTextBox.Text = Round(ben, 2, MidpointRounding.AwayFromZero)
                Else
                    CarValueTextBox.Text = "0.00"
                End If

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Fringe Car Error!")
            End Try
        Else
            FringCarTextBox.Enabled = False
            CarValueTextBox.Enabled = False

            CarValueTextBox.Text = "0.00"
            FringCarTextBox.Text = "0.00"
        End If
        FormatMe(Me.FringCarTextBox)
        FormatMe(Me.CarValueTextBox)
    End Sub

#End Region

    Private Sub AllowButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AllowButton.Click

        If Me.EmployeeIDComboBox.SelectedValue > 0 Then
            EmpAllowDedList.Close()
            EmpAllowDedList.EmployeeID = Me.EmployeeIDComboBox.SelectedValue
            EmpAllowDedList.Allow = True
            Call OpenChildForm(EmpAllowDedList)
            Call RefreshEmpDeductionsList()
        End If

    End Sub

    Private Sub OtherDedButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OtherDedButton.Click

        If Me.EmployeeIDComboBox.SelectedValue > 0 Then
            EmpAllowDedList.Close()
            EmpAllowDedList.EmployeeID = Me.EmployeeIDComboBox.SelectedValue
            EmpAllowDedList.Allow = False
            Call OpenChildForm(EmpAllowDedList)
            Call RefreshEmpDeductionsList()

        End If

    End Sub

    Private Sub ComputeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComputeButton.Click

        Call Compute()

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        'Check the Application Selection
        If appPayroll = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy payroll to access this module!" & vbCrLf & _
                            "Do you want to buy now?", "Mambo Software", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If Result = Windows.Forms.DialogResult.Yes Then
                Try
                    Process.Start("http://mambosoftware.com/products")
                Catch ex As Exception
                    MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                End Try
            End If
            Exit Sub
        End If

        Call Compute()

        If SaveValidate() = True Then

            'check first if this employee has a payslip already recorded for this period
            Dim EmpID As Integer = CInt(EmployeeIDComboBox.SelectedValue)
            Dim YearID As Integer = CInt(YearIDComboBox.SelectedValue)
            Dim MonthID As Integer = CInt(MonthIDComboBox.SelectedValue)
            Dim FromID As Integer = CInt(FromComboBox.SelectedValue)
            Dim ToID As Integer = CInt(ToComboBox.SelectedValue)

            Call CheckPayslipExists(EmpID, YearID, MonthID)

            If MySlipID > 0 Then 'This means that the payslip already exists 
                'if so, do not save this record
                Dim result As DialogResult
                result = MessageBox.Show("A Pay slip exists for this employee for the selected payroll period." + _
                vbCrLf + vbCrLf + "Would you like to view it?", "Payslip Exists!", _
                MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

                'if Yes selected, open the pay slip
                If result = Windows.Forms.DialogResult.Yes Then
                    Cursor = Cursors.WaitCursor
                    Call EditPayslipItems(MySlipID)
                    Cursor = Cursors.Default
                    Me.Close()
                Else
                    Return
                End If

            Else


                If _slipID = 0 Or Me.CloneCheckBox.Checked = True Then
                    If CheckPayslipNo() = True Then Exit Sub
                End If

                Call SaveSlipPayroll()
                Call UpdateDeduction(EmpID)
                Call UpdateAllowance(EmpID)
                Call RefreshPayslipItemsList()
                Cursor = Cursors.Default
                Me.Close()

            End If

        End If

    End Sub

    Private Sub UpdateHelb(ByVal MyID As Integer, ByVal NewAmt As Double, Optional ByVal MyPrevAmt As Double = 0)

        MainMDI.EmpHELBTableAdapter.Fill(MainMDI.MyDataSet.EmpHELB)
        Dim myArray As Array = MainMDI.MyDataSet.EmpHELB.Select("EmployeeID = " & MyID)
        Dim Balance As Double = 0.0
        For Each myRow As MainDataSet.EmpHELBRow In myArray
            With myRow
                .BeginEdit()
                If MyPrevAmt > 0 Then
                    .AmtPaid = (.AmtPaid - MyPrevAmt) + NewAmt
                Else
                    .AmtPaid = NewAmt
                End If
                Balance = .LoanBal - .AmtPaid
                .EndEdit()
            End With
            MainMDI.EmpHELBTableAdapter.Update(MainMDI.MyDataSet.EmpHELB)
            If Balance <= 0 Then Call CloseEmpHELB(MyID)
            Exit For
        Next


    End Sub

    Private Sub CloseEmpHELB(ByVal MyID As Integer)

        MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
        Dim myRow As MainDataSet.EmployeeRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(MyID)
        If Not myRow Is Nothing Then
            With myRow
                .BeginEdit()
                .HELBBeneficiary = False
                .EndEdit()
            End With
            MainMDI.EmployeeTableAdapter.Update(MainMDI.MyDataSet.Employee)
        End If

    End Sub

    Private Function SaveValidate() As Boolean

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Employee first..."

        ElseIf Me.YearIDComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select PayrollYear..."

        ElseIf Me.MonthIDComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select PayrollMonth..."

        ElseIf Me.ProratedCheckBox.Checked = True And Me.ToComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select End Day..."

        ElseIf Me.ProratedCheckBox.Checked = True And Me.FromComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Start Day..."
        Else
            SaveValidate = True
        End If

    End Function

    Private Sub UpdateDeduction(ByVal EmpID As Integer)

        Try
            'select all the records in the table and 
            Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
            Dim myArrays As Array = Me.MyDataSet.EmpDeductions.Select("EmployeeID = " & EmpID.ToString())
            'put them in array or rows
            Dim myArray As MainDataSet.EmpDeductionsRow

            'loop them in a
            For Each myArray In myArrays
                With myArray
                    .Charged = True
                    Me.EmpDeductionsTableAdapter.Update(Me.MyDataSet)
                End With
            Next

        Catch ex As Exception
            MsgBox("Problem saving data: " & ex.ToString(), "Error")
        End Try


    End Sub

    Private Sub UpdateAllowance(ByVal EmpID As Integer)

        Try
            'select all the records in the table and 
            Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)
            Dim myArrays As Array = Me.MyDataSet.EmpAllowances.Select("EmployeeID = " & EmpID.ToString())
            'put them in array or rows
            Dim myArray As MainDataSet.EmpAllowancesRow

            'loop them in a
            For Each myArray In myArrays
                With myArray
                    .Charged = True
                    Me.EmpAllowancesTableAdapter.Update(Me.MyDataSet)
                End With
            Next

        Catch ex As Exception
            MsgBox("Problem saving data: " & ex.ToString(), "Error")
        End Try

    End Sub

    ''' <summary>
    ''' Sums up Payslip items and computes PAYE
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Compute()

        '************************* Start Get Constants *********************
        'Call GetConstants()
        '****************** End Get Constants ************

        'reset all empty (Null) controls to 0 to avoid computation errors
        Call Pre_FormatValues()

        'call procedures for cells that may have been changed
        Call TelCompute()
        Call pdCompute()

        Dim incomes As Decimal = _
        CDec(BasicPayTextBox.Text) + _
        CDec(PdTotalTextBox.Text) + _
        CDec(OtherIncomesTextBox.Text) + _
        CDec(InKindTextBox.Text)

        Dim fBenefits As Decimal = _
        CDec(FringFurnitureTextBox.Text) + _
        CDec(FringElecTextBox.Text) + _
        CDec(FringWaterTextBox.Text) + _
        CDec(FringMaidTextBox.Text) + _
        CDec(FringWatchTextBox.Text) + _
        CDec(FringeGardenTextBox.Text) + _
        CDec(FringTelTextBox.Text) + _
        CDec(FringCarTextBox.Text) + _
        CDec(FringHouseTextBox.Text) + _
        CDec(FringeFeesTextBox.Text)

        Dim taxableExp As Decimal = _
        CDec(EmployerPensionPaidTextBox.Text) + _
        CDec(OwnProvidePaidTextBox.Text) + _
        CDec(EducInsureTextBox.Text) + _
        CDec(HomeIntPaidTextBox.Text) + _
        CDec(HOSPlanPaidTextBox.Text) + _
        CDec(MedicalPaidTextBox.Text) + _
        CDec(IntBenefitTextBox.Text)
        ' + _
        'CDec(OtherIncomesTextBox.Text)
        '######################

        GrossIncomeTextBox.Text = (incomes + fBenefits + taxableExp).ToString("###,###.00")

        Dim allowableExp As Decimal = _
        CDec(EmployerProvidendAllowedTextBox.Text) + _
        CDec(OwnProvidendAllowedTextBox.Text) + _
        CDec(EducAllowedTextBox.Text) + _
        CDec(HomeAllowTextBox.Text) + _
        CDec(HOSPAllowTextBox.Text) + _
        CDec(MedicalAllowedTextbox.Text)

        Dim taxPD As Decimal = 0 '##########################
        If PdRateTextBox.Text > conPerdiemRate Then
            taxPD = (PdRateTextBox.Text) * PdDaysTextBox.Text
        Else
            taxPD = 0
        End If

        '*******
        'taxedAllowance calculation has taken care of inkind allowances in the InKindCalc
        Dim taxables As Decimal = _
        CDec(GrossIncomeTextBox.Text) + _
        CDec(taxPD - PdTotalTextBox.Text) - _
        CDec(OtherIncomesTextBox.Text) - _
        CDec(NSSFTextBox.Text) + _
        CDec(taxedAllowance) - _
        CDec(allowableExp)


        '  Dim taxables As Decimal = _
        'CDec(GrossIncomeTextBox.Text) + _
        'CDec(taxPD - PdTotalTextBox.Text) - _
        'CDec(OtherIncomesTextBox.Text) + _
        'CDec(taxedAllowance) - _
        'CDec(allowableExp)

        TaxableIncomeTextBox.Text = taxables.ToString("###,###.00")

        '****************** Start PAYE ******************
        Dim PAYE As Double = 0
        'taxables = 43800
        Dim firstPAYE As Decimal = 0 'Round((conFstRate) * conFstAmt, 0, MidpointRounding.AwayFromZero)
        Dim secondPAYE As Decimal = 0 'Round((conSndRate) * (conSndAmt - conFstAmt), 0, MidpointRounding.AwayFromZero)
        Dim thirdPAYE As Decimal = 0 'Round((conThdRate) * (conThdAmt - conSndAmt), 0, MidpointRounding.AwayFromZero)
        Dim fourthPAYE As Decimal = 0 ' Round((conFthRate) * (conFthAmt - conThdAmt), 0, MidpointRounding.AwayFromZero)
        Dim fifthRate As Decimal = 0 '(conFfthRate)
        Dim fifthPAYE As Decimal = 0
        If taxables > conMinTaxableSal Then
            firstPAYE = Round(conFstRate * conFstAmt, 2)
            taxables -= conFstAmt
            If taxables > conSndAmt Then
                secondPAYE = Round(conSndRate * conSndAmt, 2)
                taxables -= conSndAmt
                If taxables > conThdAmt Then
                    thirdPAYE = Round(conThdRate * conThdAmt, 2)
                    taxables -= conThdAmt
                    If taxables > conFthAmt Then
                        fourthPAYE = Round(conFthRate * conFthAmt, 2)
                        taxables -= conFthAmt
                        If taxables > 0 Then fifthPAYE = Round(conFfthRate * taxables, 2)
                    ElseIf taxables > 0 Then
                        fourthPAYE = Round(conFthRate * taxables, 2)
                    End If
                ElseIf taxables > 0 Then
                    thirdPAYE = Round(conThdRate * taxables, 2)
                End If
            ElseIf taxables > 0 Then
                secondPAYE = Round(conSndRate * taxables, 2)
            End If
        End If

        PAYE = firstPAYE + secondPAYE + thirdPAYE + fourthPAYE + fifthPAYE
        'firstPAYE = Round((conFstRate) * conFstAmt, 0, MidpointRounding.AwayFromZero)
        'secondPAYE = Round((conSndRate) * (conSndAmt - conFstAmt), 0, MidpointRounding.AwayFromZero)
        'thirdPAYE = Round((conThdRate) * (conThdAmt - conSndAmt), 0, MidpointRounding.AwayFromZero)
        'fourthPAYE = Round((conFthRate) * (conFthAmt - conThdAmt), 0, MidpointRounding.AwayFromZero)
        'fifthRate = (conFfthRate)

        If taxables > conMinTaxableSal Then

            msgPAYE = "Pay As You Earn (PAYE):" + vbCrLf + "PAYE tax is charged according to the prevailing rates" + "gross " + GrossIncomeTextBox.Text + ", taxed rent " + conRentOther.ToString() + ", car " + fringCar.ToString() + ", taxed loan int " + intBenefit.ToString()

        Else

            msgPAYE = "Pay As You Earn (PAYE):" + vbCrLf + "The gross pay for this employee is less than the minimum taxable amount. Therefore, no PAYE tax has been charged"

        End If

        If PAYE > 0 Then
            PersReliefTextBox.Text = CDec(conPersRelief).ToString("###,###.00")
        Else
            PersReliefTextBox.Text = "0.00"
        End If

        PAYETextBox.Text = Round(PAYE - CDec(PersReliefTextBox.Text), 2, MidpointRounding.AwayFromZero).ToString("###,###.00")

        '****************** End PAYE ******************

        FormatMe(Me.PAYETextBox)
        FormatMe(Me.GrossIncomeTextBox)

        'Format the textboxes
        'BasicPayTextBox.Text = TaxInc.ToString("n2")

        'Calculate NHIF on Gross Income
        Call InitialNHIF(NewNHIFRates)

        TotalDeductionsTextBox.Text = Round(PAYETextBox.Text + allowableExp + NSSFTextBox.Text + NHIFTextBox.Text + HELBTextBox.Text + SACCOTextBox.Text + OtherDeductionTextBox.Text + LoanRepayTextBox.Text + AdvanceTextBox.Text, 2, MidpointRounding.AwayFromZero).ToString("###,##.00")

        NetIncomeTextBox.Text = Round(GrossIncomeTextBox.Text - TotalDeductionsTextBox.Text, 2, MidpointRounding.AwayFromZero).ToString("###,##.00")

        '****************** End PAYE ******************

    End Sub

    Private Sub SalaryBill(ByVal bAmt As Double, ByVal MyID As Integer, ByVal SlpID As Integer, ByVal myDesc As String)

        lldID = 0
        suppID = MyID
        jNo = "Bill "
        ttpID = 4
        tblID = 2 'Supplier
        actID = 21 'Account Payable

        nameID = suppID

        address = ""
        memo = myDesc
        desc = memo

        tblName = "Supplier"

        ItmactID = 7 'Salary Account

        cusMsg = "Rental"
        quan = 1

        If MyID = 16 Then tAmt = (bAmt * 2) Else tAmt = bAmt

        rate = bAmt
        amt = bAmt
        amtdue = bAmt

        paid = False
        ExchRate = ExRate
        Curr = FCurrencyID
        dtd = Date.Today()
        active = True


        Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr, dtd.Date, SlpID)
        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset
        myJID = m_TypedDataSet.GetJournalNewID
        'MyNewBillID = myJID
        'MyInvID = myJID
        'Call RefNoGen(myJID, jNo)
        jNo = TransactionSerialGen(myJID, 4)
        jBSID = 0
        jPLID = 0
        InvNo = jNo

        'Post Main
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        If MyID = 16 Then

            '7: Salary Expense account
            'Save Details
            SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, 7, 1, reconciled, ttpID, 1)
            jPLID = m_TypedDataSet.GetPLNewID

            'Post Details
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, 7, 1, bAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

            desc = "Employer NSSF contribution"

            SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, 7, 1, reconciled, ttpID, 1)
            jPLID = m_TypedDataSet.GetPLNewID

            'post details
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, 7, 1, bAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        Else

            '7: Salary Expense account
            'Save Details
            SaveJournalPL(isNew, 0, myJID, desc, amt, taxID, taxAmt, 7, 1, reconciled, ttpID, 1)
            jPLID = m_TypedDataSet.GetPLNewID

            'Post Details
            Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, 7, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        End If


    End Sub

    Private Sub SaveSlipPayroll()

        Dim mySlipID As Integer = _slipID
        Dim Closing As Boolean = False
        Dim result As DialogResult
        Dim PayslipItemsRow As MainDataSet.PayslipItemsRow
        Dim rowsAffected As Integer = 0

        Dim MyEmpID As Integer = Me.EmployeeIDComboBox.SelectedValue
        Dim MyNSSFID As Integer = 16
        Dim MyNHIFID As Integer = 15
        Dim MyHELBID As Integer = 14
        Dim MyPAYEID As Integer = 13

        Dim SalaryAmt As Double = Me.NetIncomeTextBox.Text
        Dim NSSFAmt As Double = Me.NSSFTextBox.Text
        Dim NHIFAmt As Double = Me.NHIFTextBox.Text
        Dim HELBAmt As Double = Me.HELBTextBox.Text
        Dim PAYEAmt As Double = Me.PAYETextBox.Text

        'others
        Dim OwnPensionAmt As Double = Me.EmployerPensionPaidTextBox.Text
        Dim EmpPensionAmt As Double = Me.OwnProvidePaidTextBox.Text
        Dim EmpEducationAmt As Double = Me.SACCOTextBox.Text
        Dim EmpMedicalAmt As Double = Me.SACCOTextBox.Text
        Dim EmpLifeInsureAmt As Double = Me.SACCOTextBox.Text
        Dim EmpHOSPAmt As Double = Me.SACCOTextBox.Text
        Dim EmpHomeOwnAmt As Double = Me.SACCOTextBox.Text
        Dim EmpSACCOAmt As Double = Me.SACCOTextBox.Text

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _slipID = 0
        End If

        'check if it is a new record or edit

        Cursor = Cursors.WaitCursor

        If _slipID = 0 Then 'new record

            result = MessageBox.Show("Do you want to close this payslip?  ", "Close Payslip", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            Cursor = Cursors.WaitCursor

            PayslipItemsRow = MyDataSet.PayslipItems.NewPayslipItemsRow()

            With PayslipItemsRow

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .YearID = YearIDComboBox.SelectedValue
                .MonthID = MonthIDComboBox.SelectedValue
                .ToID = ToComboBox.SelectedValue
                .FromID = FromComboBox.SelectedValue
                .BasicPay = BasicPayTextBox.Text
                .pdRate = PdRateTextBox.Text
                .pdDays = PdDaysTextBox.Text
                .pdTotal = PdTotalTextBox.Text
                .HomeIntPaid = HomeIntPaidTextBox.Text
                .HomeAllow = HomeAllowTextBox.Text
                .HOSPlanPaid = HOSPlanPaidTextBox.Text
                .HOSPAllow = HOSPAllowTextBox.Text
                .CarValue = CarValueTextBox.Text
                .FringCar = FringCarTextBox.Text
                .FringHouse = FringHouseTextBox.Text
                .ValueOfQuaters = ValueOfQuatersTextBox.Text
                .FringTel = FringTelTextBox.Text
                .TelCost = TelCostTextBox.Text
                .FringFurniture = FringFurnitureTextBox.Text
                .FringElec = FringElecTextBox.Text
                .FringWater = FringWaterTextBox.Text
                .FringMaid = FringMaidTextBox.Text
                .FringWatch = FringWatchTextBox.Text
                .FringeGarden = FringeGardenTextBox.Text
                .SchFeesPaid = SchFeesPaidTextBox.Text
                .FringeFees = FringeFeesTextBox.Text
                .OtherIncomes = OtherIncomesTextBox.Text
                .Advance = AdvanceTextBox.Text
                .PAYE = PAYETextBox.Text
                .PersRelief = PersReliefTextBox.Text
                .InsureRelief = InsureReliefTextBox.Text
                .NSSF = NSSFTextBox.Text
                .NHIF = NHIFTextBox.Text
                .HELB = HELBTextBox.Text
                .SACCO = SACCOTextBox.Text
                .LifeInsure = OwnProvidePaidTextBox.Text
                .LifeAllowed = OwnProvidendAllowedTextBox.Text
                .EducInsure = EducInsureTextBox.Text
                .EducAllowed = EducAllowedTextBox.Text
                .MedicalPaid = MedicalPaidTextBox.Text
                If isOtherDir = True Then
                    .MedicalDirector = Me.MedicalPaidTextBox.Text
                End If
                .MedicalAllowed = MedicalAllowedTextbox.Text
                .LoanRepay = LoanRepayTextBox.Text
                .intBenefit = IntBenefitTextBox.Text
                .EmployerPension = EmployerPensionPaidTextBox.Text
                .PensionAllowed = EmployerProvidendAllowedTextBox.Text
                .RetireePension = RetireePensionTextBox.Text
                .OtherDeduction = OtherDeductionTextBox.Text
                .GrossIncome = GrossIncomeTextBox.Text
                .InKindIncome = InKindTextBox.Text
                .TotalDeductions = TotalDeductionsTextBox.Text
                .TaxableIncome = TaxableIncomeTextBox.Text
                .NetIncome = NetIncomeTextBox.Text

                'Closing the pay slip
                If result = Windows.Forms.DialogResult.Yes Then
                    .Closed = True
                Else
                    .Closed = False
                End If

                .LastUpdated = Date.Now()

            End With

            MyDataSet.PayslipItems.AddPayslipItemsRow(PayslipItemsRow)

            Try
                rowsAffected = Me.PayslipItemsTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then

                    Call AddSuccessMessage()

                    Dim m_TypedDataSet As New TypedDataset
                    m_TypedDataSet = New TypedDataset
                    mySlipID = m_TypedDataSet.GetSlipNewID

                    'Call PostAccount()
                    'Parmanent 
                    Dim myDesc As String = "Employee salary Bill"
                    If SalaryAmt > 0 Then Call SalaryBill(SalaryAmt, MyEmpID, mySlipID, myDesc)
                    myDesc = "Employee NSSF contribution"
                    If NSSFAmt > 0 Then Call SalaryBill(NSSFAmt, MyNSSFID, mySlipID, myDesc)
                    myDesc = "Employee NHIF contribution"
                    If NHIFAmt > 0 Then Call SalaryBill(NHIFAmt, MyNHIFID, mySlipID, myDesc)
                    myDesc = "Employee HELB Loan Repayment"
                    If HELBAmt > 0 Then Call SalaryBill(HELBAmt, MyHELBID, mySlipID, myDesc)
                    Call UpdateHelb(MyEmpID, HELBAmt)
                    myDesc = "Employee PAYE"
                    If PAYEAmt > 0 Then Call SalaryBill(PAYEAmt, MyPAYEID, mySlipID, myDesc)
                    'Others
                    myDesc = "Employee Own Pension Paid"
                    If OwnPensionAmt > 0 Then Call SalaryBill(OwnPensionAmt, myPensionOwnID, mySlipID, myDesc)
                    myDesc = "Employee Employer Pension Paid"
                    If EmpPensionAmt > 0 Then Call SalaryBill(EmpPensionAmt, myPensionEmpID, mySlipID, myDesc)
                    myDesc = "Employee Education contribution"
                    If EmpEducationAmt > 0 Then Call SalaryBill(EmpEducationAmt, myEducID, mySlipID, myDesc)
                    myDesc = "Employee Medical contribution"
                    If EmpMedicalAmt > 0 Then Call SalaryBill(EmpMedicalAmt, myMedicalID, mySlipID, myDesc)
                    myDesc = "Employee Life Insure contribution"
                    If EmpLifeInsureAmt > 0 Then Call SalaryBill(EmpLifeInsureAmt, myLifeInsureEmpID, mySlipID, myDesc)
                    myDesc = "Employee HOSP contribution"
                    If EmpHOSPAmt > 0 Then Call SalaryBill(EmpHOSPAmt, myHOSPID, mySlipID, myDesc)
                    myDesc = "Employee Home Owner contribution"
                    If EmpHomeOwnAmt > 0 Then Call SalaryBill(EmpHomeOwnAmt, myOwnerOccupierID, mySlipID, myDesc)
                    myDesc = "Employee SACCO contribution"
                    If EmpSACCOAmt > 0 Then Call SalaryBill(EmpSACCOAmt, mySACCOID, mySlipID, myDesc)

                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating PayslipItems: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            PayslipItemsRow = MyDataSet.PayslipItems.FindBySlipID(_slipID)

            If PayslipItemsRow.Closed = False Then
                Closing = True
                result = MessageBox.Show("Do you want to close this payslip?  ", "Close Payslip", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            Else
                Closing = False
            End If

            Cursor = Cursors.WaitCursor

            With PayslipItemsRow
                .BeginEdit()

                .EmployeeID = EmployeeIDComboBox.SelectedValue
                .YearID = YearIDComboBox.SelectedValue
                .MonthID = MonthIDComboBox.SelectedValue
                .MonthID = MonthIDComboBox.SelectedValue
                .ToID = ToComboBox.SelectedValue
                .BasicPay = BasicPayTextBox.Text
                .pdRate = PdRateTextBox.Text
                .pdDays = PdDaysTextBox.Text
                .pdTotal = PdTotalTextBox.Text
                .HomeIntPaid = HomeIntPaidTextBox.Text
                .HomeAllow = HomeAllowTextBox.Text
                .HOSPlanPaid = HOSPlanPaidTextBox.Text
                .HOSPAllow = HOSPAllowTextBox.Text
                .CarValue = CarValueTextBox.Text
                .FringCar = FringCarTextBox.Text
                .FringHouse = FringHouseTextBox.Text
                .ValueOfQuaters = ValueOfQuatersTextBox.Text
                .FringTel = FringTelTextBox.Text
                .TelCost = TelCostTextBox.Text
                .FringFurniture = FringFurnitureTextBox.Text
                .FringElec = FringElecTextBox.Text
                .FringWater = FringWaterTextBox.Text
                .FringMaid = FringMaidTextBox.Text
                .FringWatch = FringWatchTextBox.Text
                .FringeGarden = FringeGardenTextBox.Text
                .SchFeesPaid = SchFeesPaidTextBox.Text
                .FringeFees = FringeFeesTextBox.Text
                .OtherIncomes = OtherIncomesTextBox.Text
                .Advance = AdvanceTextBox.Text
                .PAYE = PAYETextBox.Text
                .PersRelief = PersReliefTextBox.Text
                .InsureRelief = InsureReliefTextBox.Text
                .NSSF = NSSFTextBox.Text
                .NHIF = NHIFTextBox.Text
                .HELB = HELBTextBox.Text
                .SACCO = SACCOTextBox.Text
                .LifeInsure = OwnProvidePaidTextBox.Text
                .LifeAllowed = OwnProvidendAllowedTextBox.Text
                .EducInsure = EducInsureTextBox.Text
                .EducAllowed = EducAllowedTextBox.Text
                .MedicalPaid = MedicalPaidTextBox.Text
                If isOtherDir = True Then
                    .MedicalDirector = Me.MedicalPaidTextBox.Text
                End If
                .MedicalAllowed = MedicalAllowedTextbox.Text
                .LoanRepay = LoanRepayTextBox.Text
                .intBenefit = IntBenefitTextBox.Text
                .EmployerPension = EmployerPensionPaidTextBox.Text
                .PensionAllowed = EmployerProvidendAllowedTextBox.Text
                .RetireePension = RetireePensionTextBox.Text
                .OtherDeduction = OtherDeductionTextBox.Text
                .GrossIncome = GrossIncomeTextBox.Text
                .TotalDeductions = TotalDeductionsTextBox.Text
                .TaxableIncome = TaxableIncomeTextBox.Text
                .NetIncome = NetIncomeTextBox.Text
                .InKindIncome = InKindTextBox.Text
                .LastUpdated = Date.Now()

                'Closing the pay slip
                If Closing = True Then

                    If result = Windows.Forms.DialogResult.Yes Then
                        .Closed = True
                    Else
                        .Closed = False
                    End If

                End If

                .EndEdit()
            End With

            Try
                rowsAffected = Me.PayslipItemsTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                    mySlipID = _slipID
                    MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)
                    Dim JArray As Array = MainMDI.MyDataSet.Journal.Select("SlipID = " & mySlipID)
                    Dim JRw As MainDataSet.JournalRow
                    For Each JRw In JArray
                        JRw.Delete()
                        MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet.Journal)
                    Next

                    'Call PostAccount()
                    'Parmanent 
                    Dim myDesc As String = "Employee salary Bill"
                    If SalaryAmt > 0 Then Call SalaryBill(SalaryAmt, MyEmpID, mySlipID, myDesc)
                    myDesc = "Employee NSSF contribution"
                    If NSSFAmt > 0 Then Call SalaryBill(NSSFAmt, MyNSSFID, mySlipID, myDesc)
                    myDesc = "Employee NHIF contribution"
                    If NHIFAmt > 0 Then Call SalaryBill(NHIFAmt, MyNHIFID, mySlipID, myDesc)
                    myDesc = "Employee HELB Loan Repayment"
                    If HELBAmt > 0 Then Call SalaryBill(HELBAmt, MyHELBID, mySlipID, myDesc)
                    Call UpdateHelb(MyEmpID, HELBAmt, currHELB)

                    myDesc = "Employee PAYE"
                    If PAYEAmt > 0 Then Call SalaryBill(PAYEAmt, MyPAYEID, mySlipID, myDesc)
                    'Others
                    myDesc = "Employee Own Pension Paid"
                    If OwnPensionAmt > 0 Then Call SalaryBill(OwnPensionAmt, myPensionOwnID, mySlipID, myDesc)
                    myDesc = "Employee Employer Pension Paid"
                    If EmpPensionAmt > 0 Then Call SalaryBill(EmpPensionAmt, myPensionEmpID, mySlipID, myDesc)
                    myDesc = "Employee Education contribution"
                    If EmpEducationAmt > 0 Then Call SalaryBill(EmpEducationAmt, myEducID, mySlipID, myDesc)
                    myDesc = "Employee Medical contribution"
                    If EmpMedicalAmt > 0 Then Call SalaryBill(EmpMedicalAmt, myMedicalID, mySlipID, myDesc)
                    myDesc = "Employee Life Insure contribution"
                    If EmpLifeInsureAmt > 0 Then Call SalaryBill(EmpLifeInsureAmt, myLifeInsureEmpID, mySlipID, myDesc)
                    myDesc = "Employee HOSP contribution"
                    If EmpHOSPAmt > 0 Then Call SalaryBill(EmpHOSPAmt, myHOSPID, mySlipID, myDesc)
                    myDesc = "Employee Home Owner contribution"
                    If EmpHomeOwnAmt > 0 Then Call SalaryBill(EmpHomeOwnAmt, myOwnerOccupierID, mySlipID, myDesc)
                    myDesc = "Employee SACCO contribution"
                    If EmpSACCOAmt > 0 Then Call SalaryBill(EmpSACCOAmt, mySACCOID, mySlipID, myDesc)

                Else

                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Payslip : " & ex.Message)
            End Try

        End If

        Call RefreshPayslipItemsList()
        Call RefreshEmployeeList()

        PaySlipItemsList.PayslipItemsTableAdapter.Fill(PaySlipItemsList.MyDataSet.PayslipItems)
        PayrollOptions.PayslipItemsTableAdapter.Fill(PayrollOptions.MyDataSet.PayslipItems)

        EmployeeList.PayslipItemsTableAdapter.Fill(EmployeeList.MyDataSet.PayslipItems)

    End Sub


#Region "Reports - Preview, Print and Export Reports"

    Public Sub ReportByEmployeeID()

        'Dim cryRpt As New ReportDocument
        'cryRpt.Load(SourcePath & "\AppData\crPayslip.rpt")

        'Dim crParameterFieldDefinitions As ParameterFieldDefinitions
        'Dim crParameterFieldDefinition As ParameterFieldDefinition
        'Dim crParameterValues As New ParameterValues
        'Dim crParameterDiscreteValue As New ParameterDiscreteValue

        ''insert the value = the selected employeeID
        'crParameterDiscreteValue.Value = EmployeeList.EmployeeDataGridView.CurrentRow.Cells(0).Value

        'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields

        ''the parameter is EmployeeID
        'crParameterFieldDefinition = crParameterFieldDefinitions.Item("EmployeeID")
        'crParameterValues = crParameterFieldDefinition.CurrentValues

        'crParameterValues.Clear()
        'crParameterValues.Add(crParameterDiscreteValue)
        'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

        ''use correct names of the form and the corresponding crystalreportviewer
        'frmSlipReport.crViewer.ReportSource = cryRpt
        'frmSlipReport.crViewer.Refresh()

    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        'Call ReportByEmployeeID()
        '' PayslipReport.ShowDialog()
        'Call OpenChildForm(frmSlipReport)

    End Sub

    Private Sub pdfButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pdfButton.Click

        Call Compute()

        If SaveValidate() = True Then

            Dim rslt As DialogResult
            rslt = MessageBox.Show("This operation will save the payslip and create a PDF copy!" + _
            vbCrLf + vbCrLf + "Would you like to continue? ", "Exporting Payslip to PDF!", _
            MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

            If rslt = Windows.Forms.DialogResult.Yes Then

                EmplsID = Me.EmployeeIDComboBox.SelectedValue
                YearsID = Me.YearIDComboBox.SelectedValue
                MonthsID = Me.MonthIDComboBox.SelectedValue
                EmpToID = Me.ToComboBox.SelectedValue
                EmpFromID = Me.FromComboBox.SelectedValue

                'check first if this employee has a payslip already recorded for this period
                Dim EmpID As Integer = CInt(EmployeeIDComboBox.SelectedValue)
                Dim YearID As Integer = CInt(YearIDComboBox.SelectedValue)
                Dim MonthID As Integer = CInt(MonthIDComboBox.SelectedValue)
                Dim ToID As Integer = CInt(ToComboBox.SelectedValue)
                Dim FromID As Integer = CInt(FromComboBox.SelectedValue)

                Call CheckPayslipExists(EmpID, YearID, MonthID, ToID, FromID)

                If MySlipID > 0 Then 'This means that the payslip already exists 
                    'if so, do not save this record
                    Dim result As DialogResult
                    result = MessageBox.Show("A Pay slip exists for this employee for the selected payroll period." + _
                    vbCrLf + vbCrLf + "Would you like to view it?", "Payslip Exists!", _
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

                    'if Yes selected, open the pay slip
                    If result = Windows.Forms.DialogResult.Yes Then

                        Cursor = Cursors.WaitCursor
                        Call EditPayslipItems(MySlipID)
                        Cursor = Cursors.Default

                        Me.Close()
                    Else
                        Return
                    End If
                Else

                    If _slipID = 0 Or Me.CloneCheckBox.Checked = True Then
                        If CheckPayslipNo() = True Then Exit Sub
                    End If

                    Call SaveSlipPayroll()
                    Call CreatePDFReport()
                    Call PrintPDF()
                    Cursor = Cursors.Default
                    Me.Close()

                End If

            Else
                Return
            End If

        End If

    End Sub

    Private Sub ExcelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExcelButton.Click

        Call Compute()

        If SaveValidate() = True Then

            Dim rslt As DialogResult
            rslt = MessageBox.Show("This operation will save the payslip and create an Excel copy!" + _
            vbCrLf + vbCrLf + "Would you like to continue? ", "Exporting Payslip to PDF!", _
            MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

            If rslt = Windows.Forms.DialogResult.Yes Then

                EmplsID = Me.EmployeeIDComboBox.SelectedValue
                YearsID = Me.YearIDComboBox.SelectedValue
                MonthsID = Me.MonthIDComboBox.SelectedValue
                EmpToID = Me.ToComboBox.SelectedValue
                EmpFromID = Me.FromComboBox.SelectedValue

                'check first if this employee has a payslip already recorded for this period
                Dim EmpID As Integer = CInt(EmployeeIDComboBox.SelectedValue)
                Dim YearID As Integer = CInt(YearIDComboBox.SelectedValue)
                Dim MonthID As Integer = CInt(MonthIDComboBox.SelectedValue)
                Dim ToID As Integer = CInt(ToComboBox.SelectedValue)
                Dim FromID As Integer = CInt(FromComboBox.SelectedValue)

                Call CheckPayslipExists(EmpID, YearID, MonthID, ToID, FromID)

                If MySlipID > 0 Then 'This means that the payslip already exists 
                    'if so, do not save this record
                    Dim result As DialogResult
                    result = MessageBox.Show("A Pay slip exists for this employee for the selected payroll period." + _
                    vbCrLf + vbCrLf + "Would you like to view it?", "Payslip Exists!", _
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

                    'if Yes selected, open the pay slip
                    If result = Windows.Forms.DialogResult.Yes Then

                        Cursor = Cursors.WaitCursor
                        Call EditPayslipItems(MySlipID)
                        Cursor = Cursors.Default

                        Me.Close()
                    Else
                        Return
                    End If
                Else

                    If _slipID = 0 Or Me.CloneCheckBox.Checked = True Then
                        If CheckPayslipNo() = True Then Exit Sub
                    End If

                    Call SaveSlipPayroll()
                    Call CreateExcelReport()
                    Cursor = Cursors.Default
                    Me.Close()

                End If

            Else
                Return
            End If

        End If

    End Sub

    Private Sub EmailPDFButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailPDFButton.Click

        Call Compute()


        fromAddress = ""
        'select all the records in the table and 
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Dim myArray As Array = Me.MyDataSet.CompanyInfo.Select("CompanyID = " & 1)
        'put them in array or rows
        Dim myRow As MainDataSet.CompanyInfoRow
        'loop 
        For Each myRow In myArray
            fromAddress = myRow.EmailAddress
        Next

        If SaveValidate() = True Then

            Dim rslt As DialogResult
            rslt = MessageBox.Show("This operation will save the payslip and create a PDF copy!" + _
            vbCrLf + vbCrLf + "Would you like to continue? ", "Exporting Payslip to PDF!", _
            MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

            If rslt = Windows.Forms.DialogResult.Yes Then

                EmplsID = Me.EmployeeIDComboBox.SelectedValue
                YearsID = Me.YearIDComboBox.SelectedValue
                MonthsID = Me.MonthIDComboBox.SelectedValue
                EmpFromID = Me.FromComboBox.SelectedValue
                EmpToID = Me.ToComboBox.SelectedValue

                'check first if this employee has a payslip already recorded for this period
                Dim EmpID As Integer = CInt(EmployeeIDComboBox.SelectedValue)
                Dim YearID As Integer = CInt(YearIDComboBox.SelectedValue)
                Dim MonthID As Integer = CInt(MonthIDComboBox.SelectedValue)
                Dim ToID As Integer = CInt(ToComboBox.SelectedValue)
                Dim FromID As Integer = CInt(FromComboBox.SelectedValue)

                Call CheckPayslipExists(EmpID, YearID, MonthID, ToID, FromID)

                If MySlipID > 0 Then 'This means that the payslip already exists 
                    'if so, do not save this record
                    Dim result As DialogResult
                    result = MessageBox.Show("A Pay slip exists for this employee for the selected payroll period." + _
                    vbCrLf + vbCrLf + "Would you like to view it?", "Payslip Exists!", _
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

                    'if Yes selected, open the pay slip
                    If result = Windows.Forms.DialogResult.Yes Then

                        Cursor = Cursors.WaitCursor
                        Call EditPayslipItems(MySlipID)
                        Cursor = Cursors.Default

                        Me.Close()
                    Else
                        Return
                    End If
                Else

                    If _slipID = 0 Or Me.CloneCheckBox.Checked = True Then
                        If CheckPayslipNo() = True Then Exit Sub
                    End If

                    Call SaveSlipPayroll()
                    Call CreatePDFReport()


                    'Get the employee's email address
                    Dim toAddrss As String = ""


                    If con.State = ConnectionState.Closed Then
                        con.Open() 'Open connection
                    End If

                    Dim dr As OleDbDataReader

                    Dim checkEmployee As New OleDbCommand("SELECT Employee.Email FROM Employee WHERE Employee.EmployeeID = " & EmpID, con)
                    dr = checkEmployee.ExecuteReader()

                    Do While dr.Read()
                        toAddrss = dr("Email")
                    Loop
                    dr.Close() 'close the dr
                    con.Close() 'Close connection


                    'call procedure to send the mail
                    Call EmailSending(toAddrss, attach)
                    Cursor = Cursors.Default
                    Me.Close()

                End If

            Else
                Return
            End If

        End If

    End Sub

    ''' <summary>
    ''' Prewiew in Crystal Reports
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PreviewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewButton.Click

        Call Compute()

        If SaveValidate() = True Then

            Dim rslt As DialogResult
            rslt = MessageBox.Show("This operation will save the payslip and open payslip report for viewing!" + _
            vbCrLf + vbCrLf + "Would you like to continue? ", "Previewing payslip report!", _
            MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

            If rslt = Windows.Forms.DialogResult.Yes Then

                EmplsID = Me.EmployeeIDComboBox.SelectedValue
                YearsID = Me.YearIDComboBox.SelectedValue
                MonthsID = Me.MonthIDComboBox.SelectedValue
                EmpToID = Me.ToComboBox.SelectedValue
                EmpFromID = Me.FromComboBox.SelectedValue

                'check first if this employee has a payslip already recorded for this period
                Dim EmpID As Integer = CInt(EmployeeIDComboBox.SelectedValue)
                Dim YearID As Integer = CInt(YearIDComboBox.SelectedValue)
                Dim MonthID As Integer = CInt(MonthIDComboBox.SelectedValue)
                Dim ToID As Integer = CInt(ToComboBox.SelectedValue)
                Dim FromID As Integer = CInt(FromComboBox.SelectedValue)

                Call CheckPayslipExists(EmpID, YearID, MonthID, ToID, FromID)

                If MySlipID > 0 Then 'This means that the payslip already exists 
                    'if so, do not save this record
                    Dim result As DialogResult
                    result = MessageBox.Show("A Pay slip exists for this employee for the selected payroll period." + _
                    vbCrLf + vbCrLf + "Would you like to view it?", "Payslip Exists!", _
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

                    'if Yes selected, open the pay slip
                    If result = Windows.Forms.DialogResult.Yes Then

                        Cursor = Cursors.WaitCursor
                        Call EditPayslipItems(MySlipID)
                        Cursor = Cursors.Default

                        Me.Close()
                    Else
                        Return
                    End If
                Else

                    If _slipID = 0 Or Me.CloneCheckBox.Checked = True Then
                        If CheckPayslipNo() = True Then Exit Sub
                    End If

                    Call SaveSlipPayroll()
                    Call PreviewReport()

                    Cursor = Cursors.Default
                    Me.Close()

                End If

            Else
                Return
            End If

        End If

    End Sub

    Private Sub CreatePDFReport()

        Call SaveSettings()

        Cursor = Cursors.WaitCursor

        If SaveSet = True Then

            attach = ""

            'Declare variables needed to pass the parameters to the viewer control.
            'Load the report

            Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
            Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
            Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
            Me.CalendarDayTableAdapter.Fill(Me.MyDataSet.CalendarDay)

            'Instantiate the Report
            Dim cryRpt As New crPayslip
            'Declare a variable of the type Dataset
            Dim myDataset As DataSet
            'Assign the declared Dataset to Reportform Dataset
            myDataset = Me.MyDataSet
            'Set the Report Document Datasource 
            cryRpt.SetDataSource(myDataset)

            cryRpt.SetParameterValue("EmpID", EmplsID)
            cryRpt.SetParameterValue("YearID", YearsID)
            cryRpt.SetParameterValue("MonthID", MonthsID)
            cryRpt.SetParameterValue("ToID", EmpToID)
            cryRpt.SetParameterValue("FromID", EmpFromID)

            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\" & Me.EmployeeIDComboBox.Text & "'s Payslip.pdf")

            attach = destinationPath & "\" & Me.EmployeeIDComboBox.Text & "'s Payslip.pdf"

            MainMDI.StatusLabel.Text = "Successful"

        Else
            MainMDI.StatusLabel.Text = "Export Cancelled"
        End If

    End Sub

    Private Sub PrintPDF()

        'Printing the exported copy
        'TO DO: Printig exported document
        Dim DocPath As String = destinationPath & "\" & Me.EmployeeIDComboBox.Text & "'s Payslip.pdf"
        Dim rtvPDFcpy As New Printing.PrintDocument
        rtvPDFcpy.DocumentName = DocPath
        'rtvPDFcpy.PrinterSettings.PrinterName = PrinterName
        rtvPDFcpy.Print()

        MainMDI.StatusLabel.Text = "Successful"

    End Sub

    Private Sub CreateExcelReport()

        Call SaveSettings()

        If SaveSet = True Then

            Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
            Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
            Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
            Me.CalendarDayTableAdapter.Fill(Me.MyDataSet.CalendarDay)

            'Instantiate the Report
            Dim cryRpt As New crPayslip
            'Declare a variable of the type Dataset
            Dim myDataset As DataSet
            'Assign the declared Dataset to Reportform Dataset
            myDataset = Me.MyDataSet
            'Set the Report Document Datasource 
            cryRpt.SetDataSource(myDataset)

            cryRpt.SetParameterValue("EmpID", EmplsID)
            cryRpt.SetParameterValue("YearID", YearsID)
            cryRpt.SetParameterValue("MonthID", MonthsID)
            cryRpt.SetParameterValue("FromID", EmpFromID)
            cryRpt.SetParameterValue("ToID", EmpToID)

            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\" & Me.EmployeeIDComboBox.Text & "'s Payslip.xls")

            MainMDI.StatusLabel.Text = "Successful"

        Else
            MainMDI.StatusLabel.Text = "Export Cancelled"
        End If


    End Sub

    Private Sub PreviewReport()

        frmSlipReport.Close()

        rptEmpID = EmplsID
        rptYearID = YearsID
        rptMonthID = MonthsID
        rptFromDay = EmpFromID
        rptToDay = EmpToID

        ''call the form with the report
        Call OpenChildForm(frmSlipReport)

        MainMDI.StatusLabel.Text = "Successful"

    End Sub


#Region "Email Procedures"

    Private Sub EmailSending(ByVal toAddrss As String, ByVal attach As String)

        'Reset Variables
        toAddress = ""
        emailSubject = ""
        emailBody = ""
        attachedFile = ""
        Dim i As Integer = 0

        toAddress = toAddrss
        emailSubject = "Payslip"
        emailBody = "Payslip attached"
        attachedFile = attach
        'declare the textbox variables, replace , with ; for email separation
        '************************************************************

        MsgBox("toaddress " + toAddress)

        ' check for missing form fields

        ' check for a missing sender email address
        '************************************************************
        If (String.IsNullOrEmpty(fromAddress)) Then
            MessageBox.Show("Missing sender address.", "Email Error")
            Return
        Else
            'check if sender address is valid
            '************************************************************
            Dim testAddress As Boolean = ValidateEmailAddress(fromAddress)
            If (testAddress = False) Then
                MessageBox.Show("Invalid sender email address: " + fromAddress, "Email Error")
                Return
            End If
        End If

        ' check for a missing subject line
        '************************************************************
        If (String.IsNullOrEmpty(emailSubject)) Then
            MessageBox.Show("Missing subject line.", "Email Error")
            Return
        End If

        ' check for a missing email message
        '************************************************************
        If (String.IsNullOrEmpty(emailBody)) Then
            MessageBox.Show("Missing message.", "Email Error")
            Return
        End If

        'check if attachments are fine
        '************************************************************
        If attachedFile IsNot "" Then

            Dim attachArray() As String = attachedFile.Split(";")

            'populate the attachments list
            allAttachments = New ArrayList()
            For i = 0 To attachArray.Length - 1
                Dim eachAttach As String = attachArray(i).ToString().Trim()
                'if attachment exists, add it to array
                If (String.IsNullOrEmpty(eachAttach) = False) Then
                    allAttachments.Add(eachAttach)
                End If
            Next i

        End If

        ' check for a missing recipient email address
        '************************************************************
        If (String.IsNullOrEmpty(toAddress)) Then
            MessageBox.Show("Missing recipient address.", "Email Error")
            Return
        Else

            'if addresses are provided put them in string array, split them at ;
            '************************************************************
            Dim toArray() As String = toAddress.Split(";")

            For i = 0 To toArray.Length - 1
                Dim eachTo As String = toArray(i).ToString().Trim()
                'MsgBox("eachto " + eachTo)
                'check that email provided is not null
                '***************************************************************
                If (String.IsNullOrEmpty(eachTo) = False) Then
                    'check that email provided is valid 
                    '***************************************************************
                    Dim testAddress As Boolean = ValidateEmailAddress(eachTo)
                    If (testAddress = False) Then
                        MessageBox.Show("Invalid recipient email address: " + eachTo, "Email Error")
                        Return
                    Else

                        'everything is fine if you reach here, therefore send email
                        Call NowSend(fromAddress, eachTo, emailSubject, emailBody, allAttachments)

                        'allTo = New ArrayList()
                        'if address is valid, populate the recipient arraylist
                        '***************************************************************
                        'allTo.Add(eachTo)
                    End If

                End If

            Next i

        End If

    End Sub

    Public Sub NowSend(ByVal fromaddress As String, ByVal emailsubject As String, ByVal emailbody As String, ByVal toaddress As String, ByVal allAttachments As ArrayList)

        'all checks have been done, now create the email class to start sending
        '************************************************************
        Dim em As New SendClass.Email
        'send the variables one by one, by email addresses in the array
        ' For Each emailaddress As String In allTo

        'check it this emai has attachment to add, otherwise attachment is nothing
        Dim txtMsg As String = ""
        If (allAttachments.Count = 0) Then
            allAttachments = Nothing
            txtMsg = "out"
        End If

        'MsgBox("emailaddress " + toaddress)

        'provide the EmailSender module with the variables
        Dim result = em.SendEmail(fromaddress, toaddress, emailsubject, emailbody, allAttachments)

        'confirms to user that the email was sent
        MainMDI.StatusLabel.Text = (result + " with" + txtMsg + " an attachment")
        'MessageBox.Show(result + " with" + txtMsg + " an attachment")
        'ProgressBar.Maximum = allTo.Count

        ''the attempt has been made to send email, therefore add details to the database
        'Call NewEmail()

    End Sub

    ''' <summary>
    ''' Confirm that an email address is valid
    ''' in format
    ''' </summary>
    ''' <param name="emailAddress">Full email address to validate</param>
    ''' <returns>True if email address is valid</returns>
    Public Shared Function ValidateEmailAddress(ByVal emailAddress As String) As Boolean

        Try

            Dim TextToValidate As String = emailAddress
            Dim expression As New Regex("\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}")

            ' test email address with expression
            If (expression.IsMatch(TextToValidate)) Then
                ' is valid email address
                Return True
            Else
                ' is not valid email address
                Return False
            End If

        Catch ex As Exception

            Throw ex

        End Try

    End Function

#End Region


    Private Sub SaveSettings()

        Dim dialog As New FolderBrowserDialog

        dialog.Description = "Select or create a new destination folder where the files will be exported to:"
        dialog.RootFolder = Environment.SpecialFolder.Desktop

        Dim result As DialogResult = dialog.ShowDialog()

        If result = Windows.Forms.DialogResult.OK Then

            destinationPath = dialog.SelectedPath
            SaveSet = True

        Else
            SaveSet = False
            Dim result2 As DialogResult = MessageBox.Show("You did not select a destination folder for exporting the files" & vbCr & _
            "Your files will not be exported" & vbCr & vbCr & _
            "Would you like to select Export destination?", "No Export Destination", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
            If result2 = Windows.Forms.DialogResult.OK Then
                dialog.ShowDialog()
            Else
                Exit Sub
            End If
        End If

    End Sub

#End Region


    Private Sub Pre_FormatValues()

        FormatMe(Me.BasicPayTextBox)
        FormatMe(Me.PdTotalTextBox)
        FormatMe(Me.HomeIntPaidTextBox)
        FormatMe(Me.HomeAllowTextBox)
        FormatMe(Me.HOSPlanPaidTextBox)
        FormatMe(Me.HOSPAllowTextBox)
        FormatMe(Me.CarValueTextBox)
        FormatMe(Me.FringCarTextBox)
        FormatMe(Me.FringHouseTextBox)
        FormatMe(Me.ValueOfQuatersTextBox)
        FormatMe(Me.FringCarTextBox)
        FormatMe(Me.FringFurnitureTextBox)
        FormatMe(Me.FringElecTextBox)
        FormatMe(Me.FringWaterTextBox)
        FormatMe(Me.FringMaidTextBox)
        FormatMe(Me.FringWatchTextBox)
        FormatMe(Me.FringeGardenTextBox)
        FormatMe(Me.SchFeesPaidTextBox)
        FormatMe(Me.FringeFeesTextBox)
        FormatMe(Me.OtherIncomesTextBox)
        FormatMe(Me.PAYETextBox)
        FormatMe(Me.PersReliefTextBox)
        FormatMe(Me.NHIFTextBox)
        FormatMe(Me.OwnProvidePaidTextBox)
        FormatMe(Me.OwnProvidendAllowedTextBox)
        FormatMe(Me.EducInsureTextBox)
        FormatMe(Me.EducAllowedTextBox)
        FormatMe(Me.MedicalPaidTextBox)
        FormatMe(Me.MedicalAllowedTextbox)
        FormatMe(Me.IntBenefitTextBox)
        FormatMe(Me.EmployerPensionPaidTextBox)
        FormatMe(Me.EmployerProvidendAllowedTextBox)
        FormatMe(Me.RetireePensionTextBox)
        FormatMe(Me.GrossIncomeTextBox)
        FormatMe(Me.TotalDeductionsTextBox)
        FormatMe(Me.TaxableIncomeTextBox)
        FormatMe(Me.NetIncomeTextBox)
        FormatMe(Me.InKindTextBox)

    End Sub

    Private Sub FormatValues()

        FormatMe(Me.BasicPayTextBox)
        FormatMe(Me.PdRateTextBox)
        FormatMe(Me.PdDaysTextBox)
        FormatMe(Me.PdTotalTextBox)
        FormatMe(Me.HomeIntPaidTextBox)
        FormatMe(Me.HomeAllowTextBox)
        FormatMe(Me.HOSPlanPaidTextBox)
        FormatMe(Me.HOSPAllowTextBox)
        FormatMe(Me.CarValueTextBox)
        FormatMe(Me.FringCarTextBox)
        FormatMe(Me.FringHouseTextBox)
        FormatMe(Me.ValueOfQuatersTextBox)
        FormatMe(Me.FringCarTextBox)
        FormatMe(Me.TelCostTextBox)
        FormatMe(Me.FringFurnitureTextBox)
        FormatMe(Me.FringElecTextBox)
        FormatMe(Me.FringWaterTextBox)
        FormatMe(Me.FringMaidTextBox)
        FormatMe(Me.FringWatchTextBox)
        FormatMe(Me.FringeGardenTextBox)
        FormatMe(Me.SchFeesPaidTextBox)
        FormatMe(Me.FringeFeesTextBox)
        FormatMe(Me.OtherIncomesTextBox)
        FormatMe(Me.AdvanceTextBox)
        FormatMe(Me.PAYETextBox)
        FormatMe(Me.PersReliefTextBox)
        FormatMe(Me.NSSFTextBox)
        FormatMe(Me.NHIFTextBox)
        FormatMe(Me.HELBTextBox)
        FormatMe(Me.SACCOTextBox)
        FormatMe(Me.OwnProvidePaidTextBox)
        FormatMe(Me.OwnProvidendAllowedTextBox)
        FormatMe(Me.EducInsureTextBox)
        FormatMe(Me.EducAllowedTextBox)
        FormatMe(Me.MedicalPaidTextBox)
        FormatMe(Me.MedicalAllowedTextbox)
        FormatMe(Me.LoanRepayTextBox)
        FormatMe(Me.IntBenefitTextBox)
        FormatMe(Me.EmployerPensionPaidTextBox)
        FormatMe(Me.EmployerProvidendAllowedTextBox)
        FormatMe(Me.RetireePensionTextBox)
        FormatMe(Me.OtherDeductionTextBox)
        FormatMe(Me.GrossIncomeTextBox)
        FormatMe(Me.TotalDeductionsTextBox)
        FormatMe(Me.TaxableIncomeTextBox)
        FormatMe(Me.NetIncomeTextBox)
        FormatMe(Me.InKindTextBox)

    End Sub

    Private Sub CheckPayslipExists(ByVal empID As Integer, ByVal yearID As Integer, ByVal monthID As Integer, Optional ByVal FromID As Integer = 0, Optional ByVal ToID As Integer = 0)

        If Me.CloneCheckBox.Checked = True Or _slipID = 0 Then 'this is a clone

            MySlipID = 0


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader

            Dim checkSlip As New OleDbCommand("SELECT PayslipItems.SlipID FROM PayslipItems WHERE PayslipItems.EmployeeID = " & empID & "And PayslipItems.MonthID = " & monthID & "And PayslipItems.YearID = " & yearID & "And PayslipItems.FromID = " & FromID & "And PayslipItems.ToID = " & ToID, con)
            dr = checkSlip.ExecuteReader()

            Do While dr.Read()
                MySlipID = dr("SlipID")
            Loop
            dr.Close() 'close the dr
            con.Close() 'Close connection

        Else

            MySlipID = 0

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click


        Cursor = Cursors.Default
        Me.Close()

    End Sub

    Private Sub ResetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetButton.Click

        Call ResetFields()
        'MessageBox.Show("Index : " & Me.EmployeeIDComboBox.SelectedIndex.ToString())
        If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

            MyEmpID = Me.EmployeeIDComboBox.SelectedValue
            Call GetConstants()
            Call GetEmployeeOptions(MyEmpID)
            Call InitialisePayslip(MyEmpID)
            Me.Text = fn & " " & sur & "'s Pay Slip"

            Me.AllowButton.Enabled = True
            Me.OtherDedButton.Enabled = True
            ' Me.SaveButton.Enabled = True
            Me.ComputeButton.Enabled = True

            If Me.CloneCheckBox.Checked = False Then Call CheckAnniversary(MyEmpID, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue, Me.FromComboBox.SelectedValue, Me.ToComboBox.SelectedValue)

        End If

    End Sub

    Private Sub PreviousmonthButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviousmonthButton.Click

        MainMDI.StatusLabel.Text = "Ready"

        If appPayroll = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy payroll to access this module!" & vbCrLf & _
                           "Do you want to buy now?", "Mambo Software", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If Result = Windows.Forms.DialogResult.Yes Then
                Try
                    Process.Start("http://mambosoftware.com/products")
                Catch ex As Exception
                    MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                End Try
            End If
            Exit Sub
        End If

        CopyPayslip = False
        Try

            Dim MyYearID As Integer = 0
            Dim myID As Integer = 0
            Dim MyCurrYear As Integer = 0
            Dim MyCurrMonth As Integer = 0
            Dim myFrom As Integer = 0
            Dim myTo As Integer = 0

            'Check whether is the begining of the year i.e January
            If CurrMonth = 1 Then
                'MessageBox.Show("This is January; go to December of previous year")
                MyCurrMonth = 12
                MyCurrYear = CurrYear - 1
            Else
                'MessageBox.Show("Nothing will change")
                MyCurrMonth = CurrMonth - 1
                MyCurrYear = CurrYear
            End If



            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim drYr As OleDbDataReader
            Dim MyEmID As Integer = Me.EmployeeIDComboBox.SelectedValue

            Dim checkPayrollYr As New OleDbCommand("SELECT PayrollYear.YearID FROM PayrollYear WHERE PayrollYear.PayrollYear = " & MyCurrYear, con)
            drYr = checkPayrollYr.ExecuteReader()

            Do While drYr.Read()
                MyYearID = drYr("YearID")
            Loop
            drYr.Close() 'close the dr
            con.Close() 'Close connection
            'MessageBox.Show(" MyYearID" & MyYearID.ToString())

            '###############################


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader

            Dim checkPayslip As New OleDbCommand("SELECT PayslipItems.SlipID FROM PayslipItems WHERE PayslipItems.EmployeeID = " & MyEmID & "And PayslipItems.MonthID = " & MyCurrMonth & "And PayslipItems.YearID = " & MyYearID & "And Payslipitems.FromID = " & myFrom & "And Payslipitems.ToID = " & myTo, con)
            dr = checkPayslip.ExecuteReader()

            Do While dr.Read()
                myID = dr("SlipID")
            Loop
            dr.Close() 'close the dr
            con.Close() 'Close connection

            If myID = 0 Then
                MainMDI.StatusLabel.Text = "No previous month payslip for the selected employee"
            Else
                'if a list exists and a row is selected, start editing
                MainMDI.StatusLabel.Text = "Ready"
                'call clone procedure
                CopyPayslip = True

                Cursor = Cursors.WaitCursor
                Call ClonePayslipItems(myID)
                Call RefreshPayslipItemsList()
                Cursor = Cursors.Default

                Me.Close()

            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Copying Payslip Error!")
        End Try

    End Sub

    Private Sub NHIFCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NHIFCheckBox.CheckedChanged

        If Me.NHIFCheckBox.Checked Then
            NewNHIFRates = True
        Else
            NewNHIFRates = False
        End If

        Call Compute()

        ' Call InitialNHIF(NewNHIFRates)
    End Sub

    Private Sub ProratedCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProratedCheckBox.CheckedChanged

        Dim sal2 As Double = 0
        Dim NoofDays As Integer = 0
        'loop them in a
        If Me.ProratedCheckBox.Checked Then
            Me.ToComboBox.Visible = True
            Me.FromComboBox.Visible = True
            Me.FromLabel.Visible = True
            Me.ToLabel.Visible = True
            Me.ToComboBox.Enabled = True
            Me.FromComboBox.Enabled = True

            Call ProrateSalary()
            Call Compute()
        Else
            Me.ToComboBox.Visible = False
            Me.FromComboBox.Visible = False
            Me.ToLabel.Visible = False
            Me.FromLabel.Visible = False

            Me.BasicPayTextBox.Text = sal
            Call Compute()
        End If

        FormatMe(Me.BasicPayTextBox)

    End Sub

    Private Sub FromComboBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles FromComboBox.Leave

    End Sub


    Private Sub FromComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FromComboBox.SelectedIndexChanged

        If Me.FromComboBox.SelectedValue <> fThisDate Then
            'Call ResetFields()

            If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

                Call GetEmployeeOptions(Me.EmployeeIDComboBox.SelectedValue)
                'If Me.CloneCheckBox.Checked = False Then Call CheckAnniversary(Me.EmployeeIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue, Me.FromComboBox.SelectedValue, Me.ToComboBox.SelectedValue)
                Call CheckPayslipExists(Me.EmployeeIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue, Me.FromComboBox.SelectedValue, Me.ToComboBox.SelectedValue)

            End If

            If _slipID = 0 Then
                Call GetConstants()
                Call InitialisePayslip(Me.EmployeeIDComboBox.SelectedValue)
            End If
        End If

        Call ProrateSalary()
        Call Compute()

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"


    End Sub

    Private Function ExcludeWeekends(ByVal StartDate As Date, ByVal StopDate As Date) As Integer

        'StartDate = #1/1/2012#
        'StopDate = #12/31/2012#

        Dim ActualDays As Integer
        Dim BusinessDays As Integer
        Dim NextDate As Date
        Dim x As Double

        If StopDate <= StartDate Then Return -1

        ActualDays = DateDiff(DateInterval.Day, StartDate, StopDate)
        BusinessDays = ActualDays + 1

        For x = 0 To ActualDays
            ' loop through all dates between the start and 
            ' end date and check if either a weekend day 
            NextDate = DateAdd(DateInterval.Day, x, StartDate)

            If NextDate.DayOfWeek = DayOfWeek.Saturday Or _
                NextDate.DayOfWeek = DayOfWeek.Sunday Then
                BusinessDays = BusinessDays - 1
            End If

            'If Array.IndexOf(BankHolidays, NextDate) > 0 Then
            '    BusinessDays = BusinessDays - 1
            'End If
        Next

        Return BusinessDays

    End Function

    Private Sub ProrateSalary()

        If Me.ProratedCheckBox.Checked Then

            Dim NoofDays As Integer = 0
            Dim sal2 As Double = 0

            Dim Yr As Integer = 0
            Dim Mnth As Integer = 0
            Dim BusinessDays As Integer = 0
            If Me.MonthIDComboBox.SelectedIndex > -1 Then Mnth = Me.MonthIDComboBox.SelectedValue
            If Me.YearIDComboBox.SelectedIndex > -1 And IsNumeric(Me.YearIDComboBox.Text) Then Yr = Int(Me.YearIDComboBox.Text)
            Dim FDay As Integer = CInt(FromComboBox.SelectedValue)
            Dim EDay As Integer = CInt(ToComboBox.SelectedValue)
            Dim wFDate As Date = Date.Today()
            Dim wEDate As Date = Date.Today()
            Dim FDate As Date = Date.Today()
            Dim EDate As Date = Date.Today()
            Dim LastDay As Integer = LastDayOfTheMonth(Yr, Mnth)

            FDate = DateSerial(Yr, Mnth, 1)
            wFDate = DateSerial(Yr, Mnth, FDay)
            wEDate = DateSerial(Yr, Mnth, EDay)
            EDate = DateSerial(Yr, Mnth, LastDay)

            NoofDays = ExcludeWeekends(wFDate, wEDate)
            BusinessDays = ExcludeWeekends(FDate, EDate)

            If BusinessDays <> 0 Then sal2 = (sal / BusinessDays) * NoofDays
            FormatMe(Me.BasicPayTextBox)
            Me.BasicPayTextBox.Text = sal2

        End If

        FormatMe(Me.BasicPayTextBox)

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub
    Private Sub ToComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToComboBox.SelectedIndexChanged

        If Me.ToComboBox.SelectedValue <> tThisDate Then
            'Call ResetFields()

            If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

                Call GetEmployeeOptions(Me.EmployeeIDComboBox.SelectedValue)
                'If Me.CloneCheckBox.Checked = False Then Call CheckAnniversary(Me.EmployeeIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue, Me.FromComboBox.SelectedValue, Me.ToComboBox.SelectedValue)
                Call CheckPayslipExists(Me.EmployeeIDComboBox.SelectedValue, Me.YearIDComboBox.SelectedValue, Me.MonthIDComboBox.SelectedValue, Me.FromComboBox.SelectedValue, Me.ToComboBox.SelectedValue)

            End If

            If _slipID = 0 Then
                Call GetConstants()
                Call InitialisePayslip(Me.EmployeeIDComboBox.SelectedValue)
            End If
        End If


    End Sub

End Class

