
Imports System.Data
Imports System.AppDomain
Imports System.Windows.Forms
Imports System.ComponentModel
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data.OleDb
Imports System.Text.RegularExpressions

Public Class ReportForm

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

    Dim CurrYear As Integer = DatePart(DateInterval.Year, Now())
    Dim CurrMonth As Integer = DatePart(DateInterval.Month, Now())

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

    Dim destinationPath As String = Environment.SpecialFolder.Desktop
    Dim TryPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
    Dim TryPathTest As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

    'Dim con As New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\AppData\Payroll.mdb")

    Private Sub ReportForm_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ReportForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.RemindRetireTableAdapter.Fill(Me.MyDataSet.RemindRetire)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.ProjectTableAdapter.Fill(Me.MyDataSet.Project)
        Me.NHIFNewCatTableAdapter.Fill(Me.MyDataSet.NHIFNewCat)
        Me.NHIFCatTableAdapter.Fill(Me.MyDataSet.NHIFCat)
        Me.NextOfKinTableAdapter.Fill(Me.MyDataSet.NextOfKin)
        Me.FYEndTableAdapter.Fill(Me.MyDataSet.FYEnd)
        Me.FrequencyTableAdapter.Fill(Me.MyDataSet.Frequency)
        Me.EmpTimeSheetTableAdapter.Fill(Me.MyDataSet.EmpTimeSheet)
        Me.EmpScaleTableAdapter.Fill(Me.MyDataSet.EmpScale)
        Me.EmpSalaryTableAdapter.Fill(Me.MyDataSet.EmpSalary)
        Me.EmpSACCOTableAdapter.Fill(Me.MyDataSet.EmpSACCO)
        Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)
        Me.EmpMedicalTableAdapter.Fill(Me.MyDataSet.EmpMedical)
        Me.EmpLumpsumDetailTableAdapter.Fill(Me.MyDataSet.EmpLumpsumDetail)
        Me.EmpLumpsumTableAdapter.Fill(Me.MyDataSet.EmpLumpsum)
        Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
        Me.EmpLeaveDaysTableAdapter.Fill(Me.MyDataSet.EmpLeaveDays)
        Me.EmpLeaveTableAdapter.Fill(Me.MyDataSet.EmpLeave)
        Me.EmpIntRateTableAdapter.Fill(Me.MyDataSet.EmpIntRate)
        Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
        Me.EmpHOSPTableAdapter.Fill(Me.MyDataSet.EmpHOSP)
        Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)
        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
        Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
        Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
        Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)
        Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
        Me.EmpCategoryTableAdapter.Fill(Me.MyDataSet.EmpCategory)
        Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
        Me.EmpAllowTypeTableAdapter.Fill(Me.MyDataSet.EmpAllowType)
        Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.CountryTableAdapter.Fill(Me.MyDataSet.Country)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)
        Me.AnnDetailsTableAdapter.Fill(Me.MyDataSet.AnnDetails)

        If con.State = ConnectionState.Closed Then
            con.Open()
        End If

        Me.PayrollReturnsTableAdapter.Fill(Me.MyDataSet.PayrollReturns)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)

        Me.PayrollYearBindingSource.Filter = ("PayrollYear <= " & CurrYear.ToString())
        Me.PayrollYearBindingSource1.Filter = ("PayrollYear <= " & CurrYear.ToString())

        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)


        Me.YearComboBox.Text = CurrYear.ToString()
        Me.MonthComboBox.SelectedValue = CurrMonth

        Me.ReportComboBox.SelectedIndex = 0
        Me.FormatComboBox.SelectedIndex = 0
        Me.EmployeeComboBox.SelectedIndex = -1
        Me.EmployeeComboBox.Text = "-Select Employee-"
        MainMDI.StatusLabel.Text = "Reports..."
        Me.ReturnsRptSelectComboBox.SelectedIndex = 0

    End Sub

    Private Sub FillTables()

        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.RemindRetireTableAdapter.Fill(Me.MyDataSet.RemindRetire)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.ProjectTableAdapter.Fill(Me.MyDataSet.Project)
        Me.NHIFNewCatTableAdapter.Fill(Me.MyDataSet.NHIFNewCat)
        Me.NHIFCatTableAdapter.Fill(Me.MyDataSet.NHIFCat)
        Me.NextOfKinTableAdapter.Fill(Me.MyDataSet.NextOfKin)
        Me.FYEndTableAdapter.Fill(Me.MyDataSet.FYEnd)
        Me.FrequencyTableAdapter.Fill(Me.MyDataSet.Frequency)
        Me.EmpTimeSheetTableAdapter.Fill(Me.MyDataSet.EmpTimeSheet)
        Me.EmpScaleTableAdapter.Fill(Me.MyDataSet.EmpScale)
        Me.EmpSalaryTableAdapter.Fill(Me.MyDataSet.EmpSalary)
        Me.EmpSACCOTableAdapter.Fill(Me.MyDataSet.EmpSACCO)
        Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)
        Me.EmpMedicalTableAdapter.Fill(Me.MyDataSet.EmpMedical)
        Me.EmpLumpsumDetailTableAdapter.Fill(Me.MyDataSet.EmpLumpsumDetail)
        Me.EmpLumpsumTableAdapter.Fill(Me.MyDataSet.EmpLumpsum)
        Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
        Me.EmpLeaveDaysTableAdapter.Fill(Me.MyDataSet.EmpLeaveDays)
        Me.EmpLeaveTableAdapter.Fill(Me.MyDataSet.EmpLeave)
        Me.EmpIntRateTableAdapter.Fill(Me.MyDataSet.EmpIntRate)
        Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
        Me.EmpHOSPTableAdapter.Fill(Me.MyDataSet.EmpHOSP)
        Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)
        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
        Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
        Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
        Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)
        Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
        Me.EmpCategoryTableAdapter.Fill(Me.MyDataSet.EmpCategory)
        Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
        Me.EmpAllowTypeTableAdapter.Fill(Me.MyDataSet.EmpAllowType)
        Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.CountryTableAdapter.Fill(Me.MyDataSet.Country)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)
        Me.AnnDetailsTableAdapter.Fill(Me.MyDataSet.AnnDetails)

        Me.PayrollReturnsTableAdapter.Fill(Me.MyDataSet.PayrollReturns)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

    End Sub

    Private Sub YearComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles YearComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub MonthComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub EmployeeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub


    Private Sub ViewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewButton.Click

        rptEmpID = 0
        rptYearID = 0
        rptMonthID = 0


        If Me.YearComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Year"
            MainMDI.StatusLabel.ForeColor = Color.Red

        ElseIf Me.MonthComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Month"
            MainMDI.StatusLabel.ForeColor = Color.Red

        ElseIf Me.ReportComboBox.SelectedIndex = 0 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Report to View"

        ElseIf Me.EmployeeComboBox.SelectedValue = Nothing And Me.EmployeeComboBox.Enabled = True Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Employee"
            MainMDI.StatusLabel.ForeColor = Color.Red

        Else


            Me.Cursor = Cursors.WaitCursor
            MainMDI.StatusLabel.Text = "Please wait ..."

            If Me.ReportComboBox.SelectedIndex = 1 Then 'Payslip Item

                If Me.EmployeeComboBox.SelectedValue = Nothing Then
                    MainMDI.StatusLabel.Text = "Please select employee"
                    MainMDI.StatusLabel.ForeColor = Color.Red
                    Me.Cursor = Cursors.Default
                    Exit Sub
                Else

                    frmSlipReport.Close()

                    rptEmpID = Me.EmployeeComboBox.SelectedValue
                    rptYearID = Me.YearComboBox.SelectedValue
                    rptMonthID = Me.MonthComboBox.SelectedValue

                    ''call the form with the report
                    Call OpenChildForm(frmSlipReport)

                End If


            ElseIf Me.ReportComboBox.SelectedIndex = 2 Then 'Monthly Statutory

                frmMonthlyReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmMonthlyReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 3 Then 'Annual Statutory

                frmAnnualReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmAnnualReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 4 Then 'Monthly Tax (P11)

                frmMonthlyTax.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmMonthlyTax)

            ElseIf Me.ReportComboBox.SelectedIndex = 5 Then 'P9A1A

                frmP9A1AReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptEmpID = Me.EmployeeComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP9A1AReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 6 Then 'P9A2A

                frmP9A2AReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptEmpID = Me.EmployeeComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP9A2AReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 7 Then 'P9AHOSP

                frmP9AHOSPReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptEmpID = Me.EmployeeComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP9AHOSPReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 8 Then 'P9B

                frmP9BReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptEmpID = Me.EmployeeComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP9BReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 9 Then 'P10

                frmP10Report.Close()

                rptYearID = Me.YearComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP10Report)

            ElseIf Me.ReportComboBox.SelectedIndex = 10 Then 'P10A

                frmP10AReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP10AReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 11 Then 'P10B

                frmP10BReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP10BReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 12 Then 'P10C

                frmP10CReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmP10CReport)



                '****************************************************************************************************************

            ElseIf Me.ReportComboBox.SelectedIndex = 13 Then 'Education Insurance

                frmEducInsuranceReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmEducInsuranceReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 14 Then 'Fees Paid

                frmFeesPaidReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmFeesPaidReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 15 Then 'Furniture

                frmFurnitureReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmFurnitureReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 16 Then 'Helb

                frmHELBReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue


                ''call the form with the report
                Call OpenChildForm(frmHELBReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 17 Then 'Home Owner

                frmHomeOwnerOccupierReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmHomeOwnerOccupierReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 18 Then 'HOSPlan

                frmHOSPlanReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmHOSPlanReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 19 Then 'Life Insuarance

                frmLifeInsuranceReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmLifeInsuranceReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 20 Then 'Medical Insuarance

                frmMedicalInsuranceReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmMedicalInsuranceReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 21 Then 'NHIF

                frmNHIFReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmNHIFReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 22 Then 'NSSF

                frmNSSFReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmNSSFReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 23 Then 'PAYE

                frmPAYEReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmPAYEReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 24 Then 'Pension

                frmPensionPaidReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmPensionPaidReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 25 Then 'Rent

                frmRentPaidReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmRentPaidReport)

            ElseIf Me.ReportComboBox.SelectedIndex = 26 Then 'SACCO

                frmSACCOReport.Close()

                rptYearID = Me.YearComboBox.SelectedValue
                rptMonthID = Me.MonthComboBox.SelectedValue

                ''call the form with the report
                Call OpenChildForm(frmSACCOReport)

            End If

            Me.Cursor = Cursors.Default
            MainMDI.StatusLabel.Text = "Ready"

        End If

    End Sub

    Private Sub ExportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportButton.Click

        rptEmpID = 0
        rptYearID = 0
        rptMonthID = 0

        Dim Whos As String = ""
        Dim AsOn As String = ""


        If Me.YearComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Year"
            MainMDI.StatusLabel.ForeColor = Color.Red

        ElseIf Me.MonthComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Month"
            MainMDI.StatusLabel.ForeColor = Color.Red

        ElseIf Me.ReportComboBox.SelectedIndex = 0 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Report to Export"

        ElseIf Me.EmployeeComboBox.SelectedValue = Nothing And Me.EmployeeComboBox.Enabled = True Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Employee"
            MainMDI.StatusLabel.ForeColor = Color.Red

        ElseIf Me.FormatComboBox.SelectedIndex = 0 Then
            MainMDI.StatusLabel.Text = "Select the Report Format to export to"
            MainMDI.StatusLabel.ForeColor = Color.Red

        Else

            Me.Cursor = Cursors.WaitCursor
            MainMDI.StatusLabel.Text = "Exporting..."

            Call SaveSettings()

            If SaveSet = True Then 'Save settings is True i.e OK


                If Me.ReportComboBox.SelectedIndex = 1 Then 'Payslip Item


                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        Whos = Me.EmployeeComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPayslip

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("EmpID", Me.EmployeeComboBox.SelectedValue)
                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\" & Whos & "'s Payslip.xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        Whos = Me.EmployeeComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPayslip

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("EmpID", Me.EmployeeComboBox.SelectedValue)
                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\" & Whos & "'s Payslip.pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        Whos = Me.EmployeeComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPayslip

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("EmpID", Me.EmployeeComboBox.SelectedValue)
                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\" & Whos & "'s Payslip.doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        Whos = Me.EmployeeComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPayslip

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("EmpID", Me.EmployeeComboBox.SelectedValue)
                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\" & Whos & "'s Payslip.html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"


                ElseIf Me.ReportComboBox.SelectedIndex = 2 Then 'Monthly Statutory

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Monthly Statuary (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Monthly Statuary (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Monthly Statuary (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Monthly Statuary (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 3 Then 'Annual Statutory

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crAnnualStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Annual Statuary (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crAnnualStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Annual Statuary (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crAnnualStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Annual Statuary (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crAnnualStatutory

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Annual Statuary (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 4 Then 'Monthly Tax (P11)

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyTax

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Monthly Tax (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyTax

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Monthly Tax (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyTax

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Monthly Tax (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMonthlyTax

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Monthly Tax (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 5 Then 'P9A1A

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A1A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P9A1A (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A1A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9A1A (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A1A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P9A1A (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A1A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P9A1A (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 6 Then 'P9A2A

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A2A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P9A2A (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A2A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9A2A (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A2A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P9A2A (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9A2A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P9A2A (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 7 Then 'P9AHOSP

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9AHOSP

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P9AHOSP (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9AHOSP

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9AHOSP (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9AHOSP

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P9AHOSP (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9AHOSP

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P9AHOSP (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 8 Then 'P9B

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P9B (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9B (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P9B (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP9B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P9B (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 9 Then 'P10

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P10 (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10 (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P10 (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P10 (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 10 Then 'P10A

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P10A (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10A (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P10A (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10A

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P10A (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 11 Then 'P10B

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P10B (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10B (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P10B (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10B

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P10B (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 12 Then 'P10C

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10C

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\P10C (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10C

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10C (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10C

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\P10C (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crP10C

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\P10C (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"



                    '****************************************************************************************************************

                ElseIf Me.ReportComboBox.SelectedIndex = 13 Then 'Education Insurance

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crEducInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Education Insurance (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crEducInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Education Insurance (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crEducInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Education Insurance (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crEducInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Education Insurance (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 14 Then 'Fees Paid

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFeesPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Fees Paid (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFeesPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Fees Paid (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFeesPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Fees Paid (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFeesPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Fees Paid (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 15 Then 'Furniture

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFurniture

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Furniture (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFurniture

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Furniture (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFurniture

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Furniture (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crFurniture

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Furniture (" & AsOn & ").html")

                    End If
                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 16 Then 'Helb

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHELB

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\HELB (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHELB

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\HELB (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHELB

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\HELB (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHELB

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\HELB (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 17 Then 'Home Owner

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHomeOwnerOccupier

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Home Owner Occupier (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHomeOwnerOccupier

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Home Owner Occupier (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHomeOwnerOccupier

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Home Owner Occupier (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHomeOwnerOccupier

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Home Owner Occupier (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 18 Then 'HOSPlan

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHOSPlan

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\HOSPlan (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHOSPlan

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\HOSPlan (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHOSPlan

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\HOSPlan (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crHOSPlan

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\HOSPlan (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 19 Then 'Life Insuarance

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crLifeInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Life Insurance (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crLifeInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Life Insurance (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crLifeInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Life Insurance (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crLifeInsurance

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Life Insurance (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 20 Then 'Medical Insuarance

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMedical

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Medical Insurance (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMedical

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Medical Insurance (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMedical

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Medical Insurance (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crMedical

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Medical Insurance (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 21 Then 'NHIF

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNHIF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\NHIF (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNHIF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\NHIF (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNHIF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\NHIF (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNHIF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\NHIF (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 22 Then 'NSSF

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNSSF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\NSSF (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNSSF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\NSSF (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNSSF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\NSSF (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crNSSF

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\NSSF (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 23 Then 'PAYE

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPAYE

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\PAYE (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPAYE

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\PAYE (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPAYE

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\PAYE (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPAYE

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\PAYE (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 24 Then 'Pension

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPensionPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Pension Paid (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPensionPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Pension Paid (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPensionPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Pension Paid (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crPensionPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Pension Paid (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 25 Then 'Rent

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crRentPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\Rent Paid (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crRentPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Rent Paid (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crRentPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\Rent Paid (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crRentPaid

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\Rent Paid (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 26 Then 'SACCO

                    If Me.FormatComboBox.SelectedIndex = 1 Then 'Excel

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crSACCO

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\SACCO (" & AsOn & ").xls")

                    ElseIf Me.FormatComboBox.SelectedIndex = 2 Then 'PDF

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crSACCO

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\SACCO (" & AsOn & ").pdf")

                    ElseIf Me.FormatComboBox.SelectedIndex = 3 Then 'Ms Word

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crSACCO

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\SACCO (" & AsOn & ").doc")

                    ElseIf Me.FormatComboBox.SelectedIndex = 4 Then 'HTML

                        AsOn = Me.MonthComboBox.Text & "-" & Me.YearComboBox.Text

                        'Instantiate the Report
                        Dim cryRpt As New crSACCO

                        cryRpt.SetDataSource(Me.MyDataSet)

                        cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                        cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.HTML40, destinationPath & "\SACCO (" & AsOn & ").html")

                    End If

                    Me.Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Export Successful"

                End If

            Else 'Save settings is false i.e Cancelled
                Me.Cursor = Cursors.Default
                MainMDI.StatusLabel.Text = "Export Cancelled"
            End If

        End If

    End Sub

    Private Sub PrintRptButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintRptButton.Click

        rptEmpID = 0
        rptYearID = 0
        rptMonthID = 0

        If Me.YearComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Year"
            MainMDI.StatusLabel.ForeColor = Color.Red

        ElseIf Me.MonthComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Month"
            MainMDI.StatusLabel.ForeColor = Color.Red

        ElseIf Me.ReportComboBox.SelectedIndex = 0 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Report type"

        ElseIf Me.EmployeeComboBox.SelectedValue = Nothing And Me.EmployeeComboBox.Enabled = True Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Please select Employee"
            MainMDI.StatusLabel.ForeColor = Color.Red

        Else

            MainMDI.StatusLabel.Text = "Printing..."
            Me.Cursor = Cursors.WaitCursor

            Call PrintSetting()

            If PrintSet = True Then 'print settings is True i.e OK


                If Me.ReportComboBox.SelectedIndex = 1 Then 'Payslip Item

                    'Instantiate the Report
                    Dim cryRpt As New crPayslip

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("EmpID", Me.EmployeeComboBox.SelectedValue)
                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"


                ElseIf Me.ReportComboBox.SelectedIndex = 2 Then 'Monthly Statutory

                    'Instantiate the Report
                    Dim cryRpt As New crMonthlyStatutory

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 3 Then 'Annual Statutory

                    'Instantiate the Report
                    Dim cryRpt As New crAnnualStatutory

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 4 Then 'Monthly Tax (P11)

                    'Instantiate the Report
                    Dim cryRpt As New crMonthlyTax

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("MonthID", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 5 Then 'P9A1A

                    'Instantiate the Report
                    Dim cryRpt As New crP9A1A

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 6 Then 'P9A2A

                    'Instantiate the Report
                    Dim cryRpt As New crP9A2A

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 7 Then 'P9AHOSP

                    'Instantiate the Report
                    Dim cryRpt As New crP9AHOSP

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 8 Then 'P9B

                    'Instantiate the Report
                    Dim cryRpt As New crP9B

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("EmployeeID", Me.EmployeeComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 9 Then 'P10

                    'Instantiate the Report
                    Dim cryRpt As New crP10

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 10 Then 'P10A

                    'Instantiate the Report
                    Dim cryRpt As New crP10A

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 11 Then 'P10B

                    'Instantiate the Report
                    Dim cryRpt As New crP10B

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 12 Then 'P10C

                    'Instantiate the Report
                    Dim cryRpt As New crP10C

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"



                    '****************************************************************************************************************

                ElseIf Me.ReportComboBox.SelectedIndex = 13 Then 'Education Insurance

                    'Instantiate the Report
                    Dim cryRpt As New crEducInsurance

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 14 Then 'Fees Paid

                    'Instantiate the Report
                    Dim cryRpt As New crFeesPaid

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 15 Then 'Furniture

                    'Instantiate the Report
                    Dim cryRpt As New crFurniture

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 16 Then 'Helb

                    'Instantiate the Report
                    Dim cryRpt As New crHELB

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 17 Then 'Home Owner

                    'Instantiate the Report
                    Dim cryRpt As New crHomeOwnerOccupier

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 18 Then 'HOSPlan

                    'Instantiate the Report
                    Dim cryRpt As New crHOSPlan

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 19 Then 'Life Insuarance

                    'Instantiate the Report
                    Dim cryRpt As New crLifeInsurance

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 20 Then 'Medical Insuarance

                    'Instantiate the Report
                    Dim cryRpt As New crMedical

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 21 Then 'NHIF

                    'Instantiate the Report
                    Dim cryRpt As New crNHIF

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 22 Then 'NSSF

                    'Instantiate the Report
                    Dim cryRpt As New crNSSF

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 23 Then 'PAYE

                    'Instantiate the Report
                    Dim cryRpt As New crPAYE

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 24 Then 'Pension

                    'Instantiate the Report
                    Dim cryRpt As New crPensionPaid

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 25 Then 'Rent

                    'Instantiate the Report
                    Dim cryRpt As New crRentPaid

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                ElseIf Me.ReportComboBox.SelectedIndex = 26 Then 'SACCO

                    'Instantiate the Report
                    Dim cryRpt As New crSACCO

                    cryRpt.SetDataSource(Me.MyDataSet)

                    cryRpt.SetParameterValue("Year", Me.YearComboBox.SelectedValue)
                    cryRpt.SetParameterValue("Month", Me.MonthComboBox.SelectedValue)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                End If

                Me.Cursor = Cursors.Default

            Else 'print settings is false i.e Cancelled

                MainMDI.StatusLabel.Text = "Print Cancelled"
                Me.Cursor = Cursors.Default

            End If


        End If

    End Sub


    Private Sub ReportComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportComboBox.SelectedIndexChanged

        If Me.ReportComboBox.SelectedIndex = 0 Then 'Nothing selected
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 1 Then 'Payslip Item
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = True
            Me.EmployeeComboBox.SelectedIndex = -1
            Me.EmployeeComboBox.Text = "-Select Employee-"

        ElseIf Me.ReportComboBox.SelectedIndex = 2 Then 'Monthly Statuary
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 3 Then 'Annual Statutary
            'MonthComboBox.Enabled = False
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 4 Then 'Monthly Tax
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 5 Then 'P9A1A
            EmployeeComboBox.Enabled = True
            Me.EmployeeComboBox.SelectedIndex = -1
            Me.EmployeeComboBox.Text = "-Select Employee-"

        ElseIf Me.ReportComboBox.SelectedIndex = 6 Then 'P9A2A
            EmployeeComboBox.Enabled = True
            Me.EmployeeComboBox.SelectedIndex = -1
            Me.EmployeeComboBox.Text = "-Select Employee-"

        ElseIf Me.ReportComboBox.SelectedIndex = 7 Then 'P9AHOSP
            EmployeeComboBox.Enabled = True
            Me.EmployeeComboBox.SelectedIndex = -1
            Me.EmployeeComboBox.Text = "-Select Employee-"

        ElseIf Me.ReportComboBox.SelectedIndex = 8 Then 'P9B
            EmployeeComboBox.Enabled = True
            Me.EmployeeComboBox.SelectedIndex = -1
            Me.EmployeeComboBox.Text = "-Select Employee-"

        ElseIf Me.ReportComboBox.SelectedIndex = 9 Then 'P10
            'MonthComboBox.Enabled = False
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 10 Then 'P10A
            'MonthComboBox.Enabled = False
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 11 Then 'P10B
            'MonthComboBox.Enabled = False
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 12 Then 'P10
            'MonthComboBox.Enabled = False
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 13 Then 'Education Insurance
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 14 Then 'Fees Paid
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 15 Then 'Furniture
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 16 Then 'Helb
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 17 Then 'Home Owner
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 18 Then 'HOSPlan
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 19 Then 'Life Insuarance
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 20 Then 'Medical Insuarance
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 21 Then 'NHIF
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 22 Then 'NSSF
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 23 Then 'PAYE
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 24 Then 'Pension
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 25 Then 'Rent
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        ElseIf Me.ReportComboBox.SelectedIndex = 26 Then 'SACCO
            'MonthComboBox.Enabled = True
            EmployeeComboBox.Enabled = False
            Me.EmployeeComboBox.Text = ""

        End If

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ReturnsRptSelectComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnsRptSelectComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.ReturnsRptSelectComboBox.SelectedIndex = 1 Then
            Me.NoteTextBox.Visible = True
        Else
            Me.NoteTextBox.Visible = False
        End If

    End Sub


    Private Sub QuickRptOKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuickRptOKButton.Click

        Try

            If QuickRptPDFRadioButton.Checked = True Then
                MainMDI.StatusLabel.Text = "Exporting..."
                Call SaveSettings()

            ElseIf QuickRptEmailRadioButton.Checked = True Then
                MainMDI.StatusLabel.Text = "Sendig..."

                Call SaveSettings()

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

            ElseIf QuickRptPrintRadioButton.Checked = True Then
                MainMDI.StatusLabel.Text = "Printing..."
                Call PrintSetting()

            End If

            Dim MyCurrYear As Integer = Me.YearComboBox.Text
            Dim MyCurrMonth As Integer = Me.MonthComboBox.SelectedValue
            Dim MyYearID As Integer

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim drYr As OleDbDataReader

            Dim checkPayrollYr As New OleDbCommand("SELECT PayrollYear.YearID FROM PayrollYear WHERE PayrollYear.PayrollYear = " & MyCurrYear, con)
            drYr = checkPayrollYr.ExecuteReader()

            Do While drYr.Read()
                MyYearID = drYr("YearID")
            Loop
            drYr.Close() 'close the dr
            con.Close() 'Close connection
            'MessageBox.Show(" MyYearID" & MyYearID.ToString())

            'Check printer Settings
            If QuickRptPrintRadioButton.Checked = True And PrintSet = False Then

                MainMDI.StatusLabel.Text = "Printing Cancelled"

                'Check save Settings
            ElseIf QuickRptPDFRadioButton.Checked = True And SaveSet = False Then

                MainMDI.StatusLabel.Text = "Export Cancelled"

                'Check save Settings
            ElseIf QuickRptEmailRadioButton.Checked = True And SaveSet = False Then

                MainMDI.StatusLabel.Text = "Emailing Cancelled"

            Else


                If con.State = ConnectionState.Closed Then
                    con.Open() 'Open connection
                End If

                Dim dr As OleDbDataReader
                Dim myID As Integer
                Dim Count As Integer = 0

                Dim checkEmployee As New OleDbCommand("SELECT PayslipItems.EmployeeID FROM PayslipItems WHERE PayslipItems.MonthID = " & MyCurrMonth & "And PayslipItems.YearID = " & MyYearID, con)
                dr = checkEmployee.ExecuteReader()

                Do While dr.Read()
                    myID = dr("EmployeeID")
                    Count += 1
                    Call QuickPayslips(myID, MyYearID, MyCurrMonth, Count)
                Loop
                dr.Close() 'close the dr
                con.Close() 'Close connection

                If Count = 0 Then
                    MessageBox.Show("No Payslips available for the selected year and month ")
                    MainMDI.StatusLabel.Text = "No Payslips available for the selected year and month "
                Else
                    ' MDIPayroll.StatusLabel.Text = "Operation Successful"
                End If

            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Quick reports Error!")
            MainMDI.StatusLabel.Text = "Error occurred"
        End Try

    End Sub

    Private Sub ReturnsRptOKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnsRptOKButton.Click

        Try

            MainMDI.StatusLabel.Text = "Processing..."

            Dim MyCurrYear As Integer = Me.YearComboBox.Text
            Dim MyCurrMonth As Integer = Me.MonthComboBox.SelectedValue
            Dim MyYearID As Integer
            Dim MyEmpID As Integer = Me.EmployeeComboBox.SelectedValue

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim drYr As OleDbDataReader

            Dim checkPayrollYr As New OleDbCommand("SELECT PayrollYear.YearID FROM PayrollYear WHERE PayrollYear.PayrollYear = " & MyCurrYear, con)
            drYr = checkPayrollYr.ExecuteReader()

            Do While drYr.Read()
                MyYearID = drYr("YearID")
            Loop
            drYr.Close() 'close the dr
            con.Close() 'Close connection
            'MessageBox.Show(" MyYearID" & MyYearID.ToString())

            If Me.ReturnsRptSelectComboBox.SelectedIndex = 1 Then 'Monthly returns

                'call procedure to maneuver monthly returns
                Call MonthlyReturns(MyYearID, MyCurrMonth)
                Call ClosingPayslipsMonthlyReturns(MyYearID, MyCurrMonth)

            ElseIf Me.ReturnsRptSelectComboBox.SelectedIndex = 2 Then 'Annual returns

                'call procedure to maneuver Yearly returns
                Call YearlyReturns(MyYearID)

            Else

                MainMDI.StatusLabel.Text = "Select Returns first "

            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Returns Error!")
            MainMDI.StatusLabel.Text = "Error occurred"
        End Try

    End Sub


    Private Sub QuickPayslips(ByVal EmpID As Integer, ByVal YearID As Integer, ByVal MonthID As Integer, ByVal Count As Integer)

        Dim Whos As String = ""
        Dim toAddrss As String = ""
        Dim attach As String = ""

        'select all the records in the table and 
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim myArray As Array = Me.MyDataSet.Employee.Select("isEmployee = True and EmployeeID = " & EmpID.ToString())
        'put them in array or rows
        Dim myRow As MainDataSet.EmployeeRow
        'loop 
        For Each myRow In myArray
            Whos = myRow.Surname
            toAddrss = myRow.Email
        Next

        If QuickRptPDFRadioButton.Checked = True Then

            Dim cryRpt As New crPayslip

            cryRpt.SetDataSource(Me.MyDataSet)

            cryRpt.SetParameterValue("EmpID", EmpID)
            cryRpt.SetParameterValue("YearID", YearID)
            cryRpt.SetParameterValue("MonthID", MonthID)
            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\ " & Count & "-" & Whos & "'s Payslip.pdf")

            MainMDI.StatusLabel.Text = "Export Successful"

        ElseIf QuickRptEmailRadioButton.Checked = True Then


            Dim cryRpt As New crPayslip

            cryRpt.SetDataSource(Me.MyDataSet)

            cryRpt.SetParameterValue("EmpID", EmpID)
            cryRpt.SetParameterValue("YearID", YearID)
            cryRpt.SetParameterValue("MonthID", MonthID)
            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\ " & Count & "-" & Whos & "'s Payslip.pdf")

            attach = destinationPath & "\ " & Count & "-" & Whos & "'s Payslip.pdf"

            'call procedure to send the mail
            Call EmailSending(toAddrss, attach)

            MainMDI.StatusLabel.Text = "E-Mail sending Successful"

        ElseIf QuickRptPrintRadioButton.Checked = True Then


            Dim cryRpt As New crPayslip

            cryRpt.SetDataSource(Me.MyDataSet)

            cryRpt.SetParameterValue("EmpID", EmpID)
            cryRpt.SetParameterValue("YearID", YearID)
            cryRpt.SetParameterValue("MonthID", MonthID)

            cryRpt.PrintOptions.PrinterName = PrinterName
            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

            MainMDI.StatusLabel.Text = "Print Successful"

        End If

    End Sub

    Private Sub MonthlyReturns(ByVal YearID As Integer, ByVal MonthID As Integer)

        If Me.ReturnsRptPDFRadioButton.Checked = True Then

            Call SaveSettings()

            If SaveSet = True Then


                '###@@@@@@@@@@@  Monthly Statutory @@@@@@@@### 

                Dim cryRpt1 As New crMonthlyStatutory

                cryRpt1.SetDataSource(Me.MyDataSet)

                cryRpt1.SetParameterValue("YearID", YearID)
                cryRpt1.SetParameterValue("MonthID", MonthID)
                cryRpt1.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Monthly Statuary.pdf")


                '###@@@@@@@@@@@  P11 (Monthly Tax) @@@@@@@@### 

                Dim cryRpt2 As New crMonthlyTax

                cryRpt2.SetDataSource(Me.MyDataSet)

                cryRpt2.SetParameterValue("YearID", YearID)
                cryRpt2.SetParameterValue("MonthID", MonthID)
                cryRpt2.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Monthly Tax(P11).pdf")

                MainMDI.StatusLabel.Text = "Export Successful"

            Else
                MainMDI.StatusLabel.Text = "Export Cancelled"
            End If


        ElseIf Me.ReturnsRptPrinterRadioButton.Checked = True Then

            'Call procedure to setup printer
            Call PrintSetting()

            If PrintSet = True Then


                '###@@@@@@@@@@@  Monthly Statutory @@@@@@@@### 

                Dim cryRpt1 As New crMonthlyStatutory

                cryRpt1.SetDataSource(Me.MyDataSet)

                cryRpt1.SetParameterValue("YearID", YearID)
                cryRpt1.SetParameterValue("MonthID", MonthID)
                cryRpt1.PrintOptions.PrinterName = PrinterName
                cryRpt1.PrintToPrinter(nCopy, False, sPage, ePage)

                '###@@@@@@@@@@@  P11 (Monthly Tax) @@@@@@@@### 

                Dim cryRpt2 As New crMonthlyTax

                cryRpt2.SetDataSource(Me.MyDataSet)

                cryRpt2.SetParameterValue("YearID", YearID)
                cryRpt2.SetParameterValue("MonthID", MonthID)
                cryRpt2.PrintOptions.PrinterName = PrinterName
                cryRpt2.PrintToPrinter(nCopy, False, sPage, ePage)

                MainMDI.StatusLabel.Text = "Print Successful"

            Else
                MainMDI.StatusLabel.Text = "Printing cancelled"
            End If

        End If

    End Sub

    Private Sub YearlyReturns(ByVal YearID As Integer)

        If Me.ReturnsRptPDFRadioButton.Checked = True Then

            Call SaveSettings()

            If SaveSet = True Then

                Dim cryRpt1 As New crAnnualStatutory
                cryRpt1.SetDataSource(Me.MyDataSet)

                cryRpt1.SetParameterValue("YearID", YearID)
                cryRpt1.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Annual Statuary.pdf")

                'Get all the Employees
                Dim frm As New ReportForm

                frm.EmployeeBindingSource.Filter = "isEmployee = True"
                frm.EmployeeTableAdapter.Fill(frm.MyDataSet.Employee)
                Dim myrow As MainDataSet.EmployeeRow
                For Each myrow In frm.MyDataSet.Employee

                    If myrow.isEmployee = True Then

                        Dim EmpID As Integer = myrow.EmployeeID
                        Dim Nam As String = ""
                        Dim surNam As String = ""
                        Dim firstNam As String = ""
                        Dim empNo As String = ""
                        If myrow.IsSurnameNull = False Then surNam = myrow.Surname
                        If myrow.IsFirstNameNull = False Then firstNam = myrow.FirstName
                        If myrow.IsEmpNoNull = False Then empNo = myrow.EmpNo
                        Nam = surNam & " " & firstNam & "_" & empNo
                        'P9A1A
                        Dim cryRpt2 As New crP9A1A
                        cryRpt2.SetDataSource(Me.MyDataSet)

                        cryRpt2.SetParameterValue("YearID", YearID)
                        cryRpt2.SetParameterValue("EmployeeID", EmpID)
                        cryRpt2.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9A1A(" & Nam & ").pdf")

                        'P9A2A
                        Dim cryRpt3 As New crP9A2A
                        cryRpt3.SetDataSource(Me.MyDataSet)

                        cryRpt3.SetParameterValue("YearID", YearID)
                        cryRpt3.SetParameterValue("EmployeeID", EmpID)
                        cryRpt3.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9A2A(" & Nam & ").pdf")

                        'P9AHOSP
                        Dim cryRpt4 As New crP9AHOSP
                        cryRpt4.SetDataSource(Me.MyDataSet)

                        cryRpt4.SetParameterValue("YearID", YearID)
                        cryRpt4.SetParameterValue("EmployeeID", EmpID)
                        cryRpt4.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9AHOSP(" & Nam & ").pdf")

                        'P9B
                        Dim cryRpt5 As New crP9B
                        cryRpt5.SetDataSource(Me.MyDataSet)

                        cryRpt5.SetParameterValue("YearID", YearID)
                        cryRpt5.SetParameterValue("EmployeeID", EmpID)
                        cryRpt5.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P9B(" & Nam & ").pdf")

                    End If

                Next

                'P10
                Dim cryRpt6 As New crP10
                cryRpt6.SetDataSource(Me.MyDataSet)

                cryRpt6.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                cryRpt6.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10.pdf")

                'P10A
                Dim cryRpt7 As New crP10A
                cryRpt7.SetDataSource(Me.MyDataSet)

                cryRpt7.SetParameterValue("YearID", YearID)
                cryRpt7.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10A.pdf")

                'P10B
                Dim cryRpt8 As New crP10B
                cryRpt8.SetDataSource(Me.MyDataSet)

                cryRpt8.SetParameterValue("YearID", YearID)
                cryRpt8.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10B.pdf")

                'P10C
                Dim cryRpt9 As New crP10C
                cryRpt9.SetDataSource(Me.MyDataSet)

                cryRpt9.SetParameterValue("YearID", YearID)
                cryRpt9.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\P10C.pdf")

                MainMDI.StatusLabel.Text = "Export Successful"

            Else
                MainMDI.StatusLabel.Text = "Export Cancelled"
            End If

        ElseIf Me.ReturnsRptPrinterRadioButton.Checked = True Then

            'Call procedure to setup printer
            Call PrintSetting()

            If PrintSet = True Then

                'Declare variables needed to pass the parameters to the viewer control.

                Dim cryRpt As New crAnnualStatutory
                cryRpt.SetDataSource(Me.MyDataSet)

                cryRpt.SetParameterValue("YearID", YearID)
                cryRpt.PrintOptions.PrinterName = PrinterName
                cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                'Get all the Employees
                Dim frm As New ReportForm
                frm.EmployeeTableAdapter.Fill(frm.MyDataSet.Employee)
                Dim myrow As MainDataSet.EmployeeRow

                For Each myrow In frm.MyDataSet.Employee

                    If myrow.isEmployee = True Then

                        Dim EmpID As Integer = myrow.EmployeeID

                        'P9A1A
                        Dim cryRpt2 As New crP9A1A
                        cryRpt2.SetDataSource(Me.MyDataSet)

                        cryRpt2.SetParameterValue("YearID", YearID)
                        cryRpt2.SetParameterValue("EmployeeID", EmpID)
                        cryRpt2.PrintOptions.PrinterName = PrinterName
                        cryRpt2.PrintToPrinter(nCopy, False, sPage, ePage)

                        'P9A2A
                        Dim cryRpt3 As New crP9A2A
                        cryRpt3.SetDataSource(Me.MyDataSet)

                        cryRpt3.SetParameterValue("YearID", YearID)
                        cryRpt3.SetParameterValue("EmployeeID", EmpID)
                        cryRpt3.PrintOptions.PrinterName = PrinterName
                        cryRpt3.PrintToPrinter(nCopy, False, sPage, ePage)

                        'P9AHOSP
                        Dim cryRpt4 As New crP9AHOSP
                        cryRpt4.SetDataSource(Me.MyDataSet)

                        cryRpt4.SetParameterValue("YearID", YearID)
                        cryRpt4.SetParameterValue("EmployeeID", EmpID)
                        cryRpt4.PrintOptions.PrinterName = PrinterName
                        cryRpt4.PrintToPrinter(nCopy, False, sPage, ePage)

                        'P9B
                        Dim cryRpt5 As New crP9B
                        cryRpt5.SetDataSource(Me.MyDataSet)

                        cryRpt5.SetParameterValue("YearID", YearID)
                        cryRpt5.SetParameterValue("EmployeeID", EmpID)
                        cryRpt5.PrintOptions.PrinterName = PrinterName
                        cryRpt5.PrintToPrinter(nCopy, False, sPage, ePage)

                    End If

                Next

                'P10
                Dim cryRpt6 As New crP10
                cryRpt6.SetDataSource(Me.MyDataSet)

                cryRpt6.SetParameterValue("YearID", Me.YearComboBox.SelectedValue)
                cryRpt6.PrintOptions.PrinterName = PrinterName
                cryRpt6.PrintToPrinter(nCopy, False, sPage, ePage)

                'P10A
                Dim cryRpt7 As New crP10A
                cryRpt7.SetDataSource(Me.MyDataSet)

                cryRpt7.SetParameterValue("YearID", YearID)
                cryRpt7.PrintOptions.PrinterName = PrinterName
                cryRpt7.PrintToPrinter(nCopy, False, sPage, ePage)

                'P10B
                Dim cryRpt8 As New crP10C
                cryRpt8.SetDataSource(Me.MyDataSet)

                cryRpt8.SetParameterValue("YearID", YearID)
                cryRpt8.PrintOptions.PrinterName = PrinterName
                cryRpt8.PrintToPrinter(nCopy, False, sPage, ePage)

                'P10C
                Dim cryRpt9 As New crP10C
                cryRpt9.SetDataSource(Me.MyDataSet)

                cryRpt9.SetParameterValue("YearID", YearID)
                cryRpt9.PrintOptions.PrinterName = PrinterName
                cryRpt9.PrintToPrinter(nCopy, False, sPage, ePage)


                MainMDI.StatusLabel.Text = "Print Successful"

            Else
                MainMDI.StatusLabel.Text = "Printing cancelled"
            End If

        End If

    End Sub


    Private Sub PrintSetting()

        Me.PrintDialog1.Reset()
        Me.PrintDialog1.Dispose()
        Me.PrintDocument1.Dispose()

        'Reset Variables
        nCopy = 1
        sPage = 1
        ePage = 3
        PrinterName = ""
        PrintSet = False

        'Open the PrintDialog 
        Me.PrintDialog1.Document = Me.PrintDocument1
        Dim dr As DialogResult = Me.PrintDialog1.ShowDialog()

        If dr = Windows.Forms.DialogResult.OK Then

            'Get the Copy times 
            nCopy = Me.PrintDocument1.PrinterSettings.Copies
            'Get the number of Start Page 
            sPage = Me.PrintDocument1.PrinterSettings.FromPage
            'Get the number of End Page 
            ePage = Me.PrintDocument1.PrinterSettings.ToPage
            'Get the printer name 
            PrinterName = Me.PrintDocument1.PrinterSettings.PrinterName

            PrintSet = True 'The user sets the printdialog

        Else
            PrintSet = False 'The user cancelled the printdialog
        End If

    End Sub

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


    Private Sub ClosingPayslipsMonthlyReturns(ByVal myYear As Integer, ByVal myMonth As Integer)

        If Me.ReturnsRptYesRadioButton.Checked = True Then


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader


            Dim checkEmployee As New OleDbCommand("SELECT PayslipItems.SlipID FROM PayslipItems WHERE PayslipItems.MonthID = " & myMonth & "And PayslipItems.YearID = " & myYear, con)
            dr = checkEmployee.ExecuteReader()

            Do While dr.Read()

                Dim myID As Integer = dr("SlipID")
                Dim PayslipItemsRow As MainDataSet.PayslipItemsRow
                PayslipItemsRow = MyDataSet.PayslipItems.FindBySlipID(myID)
                PayslipItemsRow.Closed = True
                Me.PayslipItemsTableAdapter.Update(Me.MyDataSet)

            Loop

            dr.Close() 'close the dr
            con.Close() 'Close connection



            'Update returns table 
            Dim ReturnID As Integer = 0

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim drRtns As OleDbDataReader

            Dim checkReturns As New OleDbCommand("SELECT PayrollReturns.ReturnID FROM PayrollReturns WHERE PayrollReturns.YearID = " & myYear & "And PayrollReturns.MonthID = " & myMonth, con)
            drRtns = checkReturns.ExecuteReader()

            Do While drRtns.Read()
                ReturnID = drRtns("ReturnID")
            Loop
            drRtns.Close() 'close the dr
            con.Close() 'Close connection


            Dim ReturnsRow As MainDataSet.PayrollReturnsRow
            Dim rowsAffected As Integer = 0

            If ReturnID > 0 Then

                ReturnsRow = MyDataSet.PayrollReturns.FindByReturnID(ReturnID)
                ReturnsRow.Returned = True
                ReturnsRow.LastUpdated = Date.Now()

                Try
                    rowsAffected = Me.PayrollReturnsTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then
                        Call EditSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem Updating Returns: " & ex.Message)
                End Try

            Else
                ReturnsRow = MyDataSet.PayrollReturns.NewPayrollReturnsRow()

                With ReturnsRow

                    .YearID = myYear
                    .MonthID = myMonth
                    .Returned = True
                    .LastUpdated = Date.Now()

                End With

                MyDataSet.PayrollReturns.AddPayrollReturnsRow(ReturnsRow)

                Try
                    rowsAffected = Me.PayrollReturnsTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then
                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem creating Returns: " & ex.Message)
                End Try

            End If

        End If

    End Sub

    Private Sub ClosingPayslipsYearlyReturns(ByVal myYear As Integer)

        If Me.ReturnsRptYesRadioButton.Checked = True Then

        End If

    End Sub


    Private Sub QuickRptYearComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub QuickRptMonthComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub


    Private Sub QuickRptPDFRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuickRptPDFRadioButton.CheckedChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub QuickRptEmailRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuickRptEmailRadioButton.CheckedChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub QuickRptPrintRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuickRptPrintRadioButton.CheckedChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub


    Private Sub ReturnsRptYesRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnsRptYesRadioButton.CheckedChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub ReturnsRptNoRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnsRptNoRadioButton.CheckedChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub ReturnsRptPDFRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnsRptPDFRadioButton.CheckedChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub ReturnsRptPrinterRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReturnsRptPrinterRadioButton.CheckedChanged
        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub FormatComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FormatComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

End Class