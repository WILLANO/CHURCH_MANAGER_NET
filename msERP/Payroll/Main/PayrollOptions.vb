Imports System.Data

Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared


Public Class PayrollOptions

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

#Region "Declaration"

    Dim MyID As Integer
    Dim EmpID As Integer
    Dim PayeeID As Integer


    Dim DeptID As Integer

    Dim HelbID As Integer
    Dim HelbEmp As Integer
    Dim HelbPayee As Integer

    Dim LoanID As Integer
    Dim LoanEmp As Integer

    Dim SaccoID As Integer
    Dim SaccoEmp As Integer
    Dim SaccoPayee As Integer

    Dim HouseID As Integer
    Dim HouseEmp As Integer

    Dim FurnID As Integer
    Dim FurnEmp As Integer

    Dim CarID As Integer
    Dim CarEmp As Integer

    Dim FeeID As Integer
    Dim FeeEmp As Integer
    Dim FeePayee As Integer

    Dim LumpID As Integer
    Dim LumpEmp As Integer

    Dim LeaveID As Integer
    Dim LeaveEmp As Integer

    Dim AllowID As Integer
    Dim AllowEmp As Integer
    Dim AllowPayee As Integer

    Dim DedID As Integer
    Dim DedEmp As Integer
    Dim DedPayee As Integer

    Dim SlipID As Integer
    Dim SlipEmp As Integer

    Dim MedicalID As Integer
    Dim MedicalEmp As Integer

    Dim HomeID As Integer
    Dim HomeEmp As Integer
    Dim HomePayee As Integer

    Dim HOSPID As Integer
    Dim HOSPEmp As Integer
    Dim HOSPPayee As Integer

    Dim NHIFCatID As Integer

    Dim TerminateID As Integer
    Dim SalID As Integer
    Dim BAccountID As Integer

    Dim RemID As Integer

    Dim LifeInsID As Integer
    Dim PensionID As Integer

#End Region

#Region "Form Load"

    Private Sub PayrollOptions_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub PayrollListsDialogs_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.PayeeBindingSource.Filter = "isPayee =True"
        Me.AccountsBindingSource.Filter = ""

        Me.ReconciliationTableAdapter.Fill(Me.MyDataSet.Reconciliation)
        Me.PaymentDetailsTableAdapter.Fill(Me.MyDataSet.PaymentDetails)
        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
        Me.NHIFNewCatTableAdapter.Fill(Me.MyDataSet.NHIFNewCat)
        Me.CountryTableAdapter.Fill(Me.MyDataSet.Country)
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.NextOfKinTableAdapter.Fill(Me.MyDataSet.NextOfKin)
        Me.FYEndTableAdapter.Fill(Me.MyDataSet.FYEnd)
        Me.FrequencyTableAdapter.Fill(Me.MyDataSet.Frequency)
        Me.EmpLumpsumDetailTableAdapter.Fill(Me.MyDataSet.EmpLumpsumDetail)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.EmpLeaveDaysTableAdapter.Fill(Me.MyDataSet.EmpLeaveDays)
        Me.EmpIntRateTableAdapter.Fill(Me.MyDataSet.EmpIntRate)
        Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
        Me.EmpAllowTypeTableAdapter.Fill(Me.MyDataSet.EmpAllowType)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.BudgetTableAdapter.Fill(Me.MyDataSet.Budget)
        Me.AuditTrailTableAdapter.Fill(Me.MyDataSet.AuditTrail)
        Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)
        Me.AnnDetailsTableAdapter.Fill(Me.MyDataSet.AnnDetails)
        Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)
        Me.EmployeeProjectTableAdapter.Fill(Me.MyDataSet.EmployeeProject)
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)
        Me.BankListTableAdapter.Fill(Me.MyDataSet.BankList)
        Me.EmployeeBankTableAdapter.Fill(Me.MyDataSet.EmployeeBank)

        Me.ShowInTaskbar = False
        Me.WindowState = FormWindowState.Maximized
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.TopLevel = False

        Me.PayrollLists.TabPages.Remove(Me.TimeSheetTab)

        Call AssignVariables()

        'Fill Table Adapters
        Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
        Me.RemindRetireTableAdapter.Fill(Me.MyDataSet.RemindRetire)
        Me.EmpCategoryTableAdapter.Fill(Me.MyDataSet.EmpCategory)
        Me.EmpScaleTableAdapter.Fill(Me.MyDataSet.EmpScale)
        Me.EmpSalaryTableAdapter.Fill(Me.MyDataSet.EmpSalary)
        Me.EmpTerminateTableAdapter.Fill(Me.MyDataSet.EmpTerminate)
        Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.NHIFCatTableAdapter.Fill(Me.MyDataSet.NHIFCat)
        Me.ProjectTableAdapter.Fill(Me.MyDataSet.Project)
        Me.EmpTimeSheetTableAdapter.Fill(Me.MyDataSet.EmpTimeSheet)
        Me.EmpLeaveTableAdapter.Fill(Me.MyDataSet.EmpLeave)
        Me.EmpLumpsumTableAdapter.Fill(Me.MyDataSet.EmpLumpsum)
        Me.EmpHOSPTableAdapter.Fill(Me.MyDataSet.EmpHOSP)
        Me.EmpOwnerOccupiedTableAdapter.Fill(Me.MyDataSet.EmpOwnerOccupied)
        Me.EmpMedicalTableAdapter.Fill(Me.MyDataSet.EmpMedical)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
        Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)
        Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
        Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmpSACCOTableAdapter.Fill(Me.MyDataSet.EmpSACCO)
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
        Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
        Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)

        Call DisableEnableButtons()

    End Sub

    Private Sub AssignVariables()

        DeptID = Me.DepartmentDataGridDepartID.DisplayIndex

        HelbID = Me.EmpHELBDataGridHELBID.DisplayIndex
        HelbEmp = Me.EmpHELBDataGridEmployeeID.DisplayIndex
        HelbPayee = Me.EmpHELBDataGridPayeeID.DisplayIndex

        PayeeID = Me.EmpPayeeDataGridEmpPayeeID.DisplayIndex

        LoanID = Me.EmpLoanDataGridLoanID.DisplayIndex
        LoanEmp = Me.EmpLoanDataGridEmployeeID.DisplayIndex

        SaccoID = Me.EmpSACCODataGridEmpSACCOID.DisplayIndex
        SaccoEmp = Me.EmpSACCODataGridEmployeeID.DisplayIndex
        SaccoPayee = Me.EmpSACCODataGridPayeeID.DisplayIndex

        HouseID = Me.EmpHousingDataGridEmpHouseID.DisplayIndex
        HouseEmp = Me.EmpHousingDataGridEmployeeID.DisplayIndex

        FurnID = Me.EmpFurnitureDataGridEmpFurnitureID.DisplayIndex
        FurnEmp = Me.EmpFurnitureDataGridEmployeeID.DisplayIndex

        CarID = Me.EmpCarDataGridEmpCarID.DisplayIndex
        CarEmp = Me.EmpCarDataGridEmployeeID.DisplayIndex

        FeeID = Me.EmpFeesDataGridEmpFeesID.DisplayIndex
        FeeEmp = Me.EmpFeesDataGridEmployeeID.DisplayIndex
        FeePayee = Me.EmpFeesDataGridPayeeID.DisplayIndex

        LumpID = Me.EmpLumpsumDataGridLumpsumID.DisplayIndex
        LumpEmp = Me.EmpLumpsumDataGridEmployeeID.DisplayIndex

        LeaveID = Me.EmpLeaveDataGridEmpLeaveID.DisplayIndex
        LeaveEmp = Me.EmpLeaveDataGridEmployeeID.DisplayIndex

        AllowID = Me.EmpAllowancesDataGridAllowID.DisplayIndex
        AllowEmp = Me.EmpAllowancesDataGridEmployeeID.DisplayIndex

        DedID = Me.EmpDeductionsDataGridDedID.DisplayIndex
        DedEmp = Me.EmpDeductionsDataGridEmployeeID.DisplayIndex
        DedPayee = Me.EmpDeductionsDataGridPayeeID.DisplayIndex

        SlipID = Me.PayslipItemsDataGridSlipID.DisplayIndex
        SlipEmp = Me.PayslipItemsDataGridEmployeeID.DisplayIndex

        MedicalID = Me.EmpMedicalDataGridEmpMedicalID.DisplayIndex
        MedicalEmp = Me.EmpMedicalDataGridEmployeeID.DisplayIndex

        HomeID = Me.EmpOwnerOccupiedDataGridEmpOwnerOccupiedID.DisplayIndex
        HomeEmp = Me.EmpOwnerOccupiedDataGridEmployeeID.DisplayIndex
        HomePayee = Me.EmpOwnerOccupiedDataGridPayeeID.DisplayIndex

        HOSPID = Me.EmpHOSPDataGridEmpHOSPID.DisplayIndex
        HOSPEmp = Me.EmpHOSPDataGridEmployeeID.DisplayIndex
        HOSPPayee = Me.EmpHOSPDataGridPayeeID.DisplayIndex

        TerminateID = Me.EmpTerminateDataGridEmpTerminateID.DisplayIndex

        SalID = Me.EmpSalaryDataGridEmpSalID.DisplayIndex
        BAccountID = Me.EmpBankAccEmployeeBankID.DisplayIndex

        RemID = Me.RemindRetireDataGridRetireID.DisplayIndex

        LifeInsID = Me.EmpLifeInsureDataGridEmpLifeInsureID.DisplayIndex
        PensionID = Me.EmpPensionDataGridEmpPensionID.DisplayIndex

    End Sub

#End Region

#Region "CRUD Buttons"

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Select Case True

            Case Me.DepartmentDataGridView.Visible

                Call AddDept()
                Call refreshDept()

            Case Me.EmpHELBDataGridView.Visible

                Call AddEmpHELB()
                Call RefreshEmpHELBList()

            Case Me.EmpBankAccountDataGridView.Visible


            Case Me.EmployeeProjectDataGridView.Visible
                Call AddEmpProject()
                Call RefreshEmpProjectList()

            Case Me.EmpLoanDataGridView.Visible

                Call AddEmpLoan()
                Call RefreshEmpLoanList()

            Case Me.EmpSACCODataGridView.Visible

                Call AddEmpSACCO()
                Call RefreshEmpSACCOList()

            Case Me.EmpHousingDataGridView.Visible

                Call AddEmpHousing()
                Call RefreshEmpHousingList()

            Case Me.EmpFurnitureDataGridView.Visible

                Call AddEmpFurniture()
                Call RefreshEmpFurnitureList()

            Case Me.EmpCarDataGridView.Visible

                Call AddEmpCar()
                Call RefreshEmpCarList()

            Case Me.EmpFeesDataGridView.Visible

                Call AddEmpFees()
                Call RefreshEmpFeesList()

            Case Me.EmpAllowancesDataGridView.Visible

                Call AddEmpAllowances()
                Call RefreshEmpAllowancesList()

            Case Me.EmpDeductionsDataGridView.Visible

                Call AddEmpDeductions()
                Call RefreshEmpDeductionsList()

            Case Me.PayslipItemsDataGridView.Visible

                CopyPayslip = False
                Call AddPayslipItems()
                Call RefreshPayslipItemsList()

            Case Me.EmpMedicalDataGridView.Visible

                Call AddEmpMedical()
                Call RefreshEmpMedicalList()

            Case Me.EmpOwnerOccupiedDataGridView.Visible

                Call AddEmpOwnerOccupied()
                Call RefreshEmpOwnerOccupiedList()

            Case Me.EmpHOSPDataGridView.Visible

                Call AddEmpHOSP()
                Call RefreshEmpHOSPList()

            Case Me.EmpLumpsumDataGridView.Visible

                Call AddEmpLumpsum()
                Call RefreshEmpLumpsumList()

            Case Me.EmpLeaveDataGridView.Visible

                Call AddEmpLeave()
                Call RefreshEmpLeaveList()

            Case Me.EmpTerminateDataGridView.Visible

                Call AddEmpTerminate()
                Call RefreshEmpTerminateList()


            Case Me.EmpSalaryDataGridView.Visible

                Call AddEmpSalary()
                Call RefreshEmpSalaryList()

            Case Me.RemindRetireDataGridView.Visible

                Call AddReminder()
                Call RefreshReminderList()

            Case Me.EmpPayeeDataGridView.Visible

                Call AddEmpPayee()
                Call RefreshEmpPayeeList()

            Case Me.EmpLifeInsureDataGridView.Visible

                Call AddEmpPayee()
                Call RefreshEmpPayeeList()

            Case Me.EmpPensionDataGridView.Visible

                Call AddEmpPayee()
                Call RefreshEmpPayeeList()

        End Select

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        Select Case True

            Case Me.DepartmentDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.DepartmentDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.DepartmentDataGridView.CurrentRow.Cells(DeptID).Value
                    Call EditDept(MyID)
                    Call refreshDept()
                End If

            Case Me.EmpHELBDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHELBDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHELBDataGridView.CurrentRow.Cells(HelbID).Value
                    Call EditEmpHELB(MyID)
                    Call RefreshEmpHELBList()
                End If

            Case Me.EmpLoanDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLoanDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLoanDataGridView.CurrentRow.Cells(LoanID).Value
                    Call EditEmpLoan(MyID)
                    Call RefreshEmpLoanList()
                End If

            Case Me.EmpSACCODataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpSACCODataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpSACCODataGridView.CurrentRow.Cells(SaccoID).Value
                    Call EditEmpSACCO(MyID)
                    Call RefreshEmpSACCOList()

                End If

            Case Me.EmpHousingDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHousingDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHousingDataGridView.CurrentRow.Cells(HouseID).Value
                    Call EditEmpHousing(MyID)
                    Call RefreshEmpHousingList()
                End If

            Case Me.EmpFurnitureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpFurnitureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpFurnitureDataGridView.CurrentRow.Cells(FurnID).Value
                    Call EditEmpFurniture(MyID)
                    Call RefreshEmpFurnitureList()
                End If

            Case Me.EmpCarDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpCarDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpCarDataGridView.CurrentRow.Cells(CarID).Value
                    Call EditEmpCar(MyID)
                    Call RefreshEmpCarList()
                End If

            Case Me.EmpFeesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpFeesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpFeesDataGridView.CurrentRow.Cells(FeeID).Value
                    Call EditEmpFees(MyID)
                    Call RefreshEmpFeesList()
                End If

            Case Me.EmpAllowancesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpAllowancesDataGridView.CurrentRow.Cells(AllowID).Value
                    Call EditEmpAllowances(MyID)
                    Call RefreshEmpAllowancesList()
                End If

            Case Me.EmpDeductionsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpDeductionsDataGridView.CurrentRow.Cells(DedID).Value
                    Call EditEmpDeductions(MyID)
                    Call RefreshEmpDeductionsList()
                End If

            Case Me.PayslipItemsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                CopyPayslip = False
                If Me.PayslipItemsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.PayslipItemsDataGridView.CurrentRow.Cells(SlipID).Value
                    Call EditPayslipItems(MyID)
                    Call RefreshPayslipItemsList()

                End If

            Case Me.EmpMedicalDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpMedicalDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpMedicalDataGridView.CurrentRow.Cells(MedicalID).Value
                    Call EditEmpMedical(MyID)
                    Call RefreshEmpMedicalList()

                End If

            Case Me.EmpOwnerOccupiedDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpOwnerOccupiedDataGridView.CurrentRow.Cells(HomeID).Value
                    Call EditEmpOwnerOccupied(MyID)
                    Call RefreshEmpOwnerOccupiedList()

                End If

            Case Me.EmpHOSPDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHOSPDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHOSPDataGridView.CurrentRow.Cells(HOSPID).Value
                    Call EditEmpHOSP(MyID)
                    Call RefreshEmpHOSPList()

                End If

            Case Me.EmpLumpsumDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLumpsumDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLumpsumDataGridView.CurrentRow.Cells(LumpID).Value
                    Call EditEmpLumpsum(MyID)
                    Call RefreshEmpLumpsumList()

                End If

            Case Me.EmpLeaveDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLeaveDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLeaveDataGridView.CurrentRow.Cells(LeaveID).Value
                    Call EditEmpLeave(MyID)
                    Call RefreshEmpLeaveList()

                End If

            Case Me.EmpBankAccountDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpBankAccountDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpBankAccountDataGridView.CurrentRow.Cells(BAccountID).Value

                End If

            Case Me.EmpTerminateDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpTerminateDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpTerminateDataGridView.CurrentRow.Cells(TerminateID).Value
                    Call EditEmpTerminate(MyID)
                    Call RefreshEmpTerminateList()

                End If

            Case Me.EmpSalaryDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpSalaryDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpSalaryDataGridView.CurrentRow.Cells(SalID).Value
                    Call EditEmpSalary(MyID)
                    Call RefreshEmpSalaryList()

                End If

            Case Me.RemindRetireDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.RemindRetireDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.RemindRetireDataGridView.CurrentRow.Cells(RemID).Value
                    Call EditReminder(MyID)
                    Call RefreshReminderList()

                End If

            Case Me.EmpPayeeDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpPayeeDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpPayeeDataGridView.CurrentRow.Cells(PayeeID).Value
                    Call EditEmpPayee(MyID)
                    Call RefreshEmpPayeeList()

                End If

            Case Me.EmpLifeInsureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLifeInsureDataGridView.CurrentRow.Cells(LifeInsID).Value
                    Call EditEmpLifeInsure(MyID)
                    Call RefreshEmpLifeInsureList()

                End If

            Case Me.EmpPensionDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpPensionDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpPensionDataGridView.CurrentRow.Cells(PensionID).Value
                    Call EditEmpPension(MyID)
                    Call RefreshEmpPensionList()

                End If

        End Select

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        Select Case True

            Case Me.DepartmentDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.DepartmentDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.DepartmentDataGridView.CurrentRow.Cells(DeptID).Value
                    Call CloneDept(MyID)
                    Call refreshDept()
                End If

            Case Me.EmpHELBDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHELBDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHELBDataGridView.CurrentRow.Cells(HelbID).Value
                    Call CloneEmpHELB(MyID)
                    Call RefreshEmpHELBList()
                End If

            Case Me.EmpLoanDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLoanDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLoanDataGridView.CurrentRow.Cells(LoanID).Value
                    Call CloneEmpLoan(MyID)
                    Call RefreshEmpLoanList()
                End If

            Case Me.EmpSACCODataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpSACCODataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpSACCODataGridView.CurrentRow.Cells(LoanID).Value
                    Call CloneEmpSACCO(MyID)
                    Call RefreshEmpSACCOList()
                End If

            Case Me.EmpHousingDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHousingDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHousingDataGridView.CurrentRow.Cells(HouseID).Value
                    Call CloneEmpHousing(MyID)
                    Call RefreshEmpHousingList()
                End If

            Case Me.EmpFurnitureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpFurnitureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpFurnitureDataGridView.CurrentRow.Cells(FurnID).Value
                    Call CloneEmpFurniture(MyID)
                    Call RefreshEmpFurnitureList()
                End If

            Case Me.EmpCarDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpCarDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpCarDataGridView.CurrentRow.Cells(CarID).Value
                    Call CloneEmpCar(MyID)
                    Call RefreshEmpCarList()
                End If

            Case Me.EmpFeesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpFeesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpFeesDataGridView.CurrentRow.Cells(FeeID).Value
                    Call CloneEmpFees(MyID)
                    Call RefreshEmpFeesList()
                End If

            Case Me.EmpAllowancesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpAllowancesDataGridView.CurrentRow.Cells(AllowID).Value
                    Call CloneEmpAllowances(MyID)
                    Call RefreshEmpAllowancesList()
                End If

            Case Me.EmpDeductionsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpDeductionsDataGridView.CurrentRow.Cells(DedID).Value
                    Call CloneEmpDeductions(MyID)
                    Call RefreshEmpDeductionsList()
                End If

            Case Me.EmpBankAccountDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpBankAccountDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpBankAccountDataGridView.CurrentRow.Cells(BAccountID).Value

                End If

            Case Me.PayslipItemsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                CopyPayslip = False
                If Me.PayslipItemsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.PayslipItemsDataGridView.CurrentRow.Cells(SlipID).Value
                    Call ClonePayslipItems(MyID)
                    Call RefreshPayslipItemsList()

                End If

            Case Me.EmpMedicalDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpMedicalDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpMedicalDataGridView.CurrentRow.Cells(MedicalID).Value
                    Call CloneEmpMedical(MyID)
                    Call RefreshEmpMedicalList()

                End If

            Case Me.EmpOwnerOccupiedDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpOwnerOccupiedDataGridView.CurrentRow.Cells(HomeID).Value
                    Call CloneEmpOwnerOccupied(MyID)
                    Call RefreshEmpOwnerOccupiedList()

                End If

            Case Me.EmpHOSPDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHOSPDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHOSPDataGridView.CurrentRow.Cells(HOSPID).Value
                    Call CloneEmpHOSP(MyID)
                    Call RefreshEmpHOSPList()

                End If

            Case Me.EmpLumpsumDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLumpsumDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLumpsumDataGridView.CurrentRow.Cells(LumpID).Value
                    Call CloneEmpLumpsum(MyID)
                    Call RefreshEmpLumpsumList()

                End If

            Case Me.EmpLeaveDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLeaveDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLeaveDataGridView.CurrentRow.Cells(LeaveID).Value
                    Call CloneEmpLeave(MyID)
                    Call RefreshEmpLeaveList()

                End If

            Case Me.EmpTerminateDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpTerminateDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpTerminateDataGridView.CurrentRow.Cells(TerminateID).Value
                    Call CloneEmpTerminate(MyID)
                    Call RefreshEmpTerminateList()

                End If

            Case Me.EmpSalaryDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpSalaryDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpSalaryDataGridView.CurrentRow.Cells(SalID).Value
                    Call CloneEmpSalary(MyID)
                    Call RefreshEmpSalaryList()

                End If

            Case Me.RemindRetireDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.RemindRetireDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.RemindRetireDataGridView.CurrentRow.Cells(RemID).Value
                    Call CloneReminder(MyID)
                    Call RefreshReminderList()

                End If

            Case Me.EmpPayeeDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpPayeeDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpPayeeDataGridView.CurrentRow.Cells(PayeeID).Value
                    Call CloneEmpPayee(MyID)
                    Call RefreshEmpPayeeList()

                End If

            Case Me.EmpLifeInsureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLifeInsureDataGridView.CurrentRow.Cells(LifeInsID).Value
                    Call CloneEmpLifeInsure(MyID)
                    Call RefreshEmpLifeInsureList()

                End If

            Case Me.EmpPensionDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpPensionDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpPensionDataGridView.CurrentRow.Cells(PensionID).Value
                    Call CloneEmpPension(MyID)
                    Call RefreshEmpPensionList()
                End If

        End Select

    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click


        Select Case True

            Case Me.DepartmentDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.DepartmentDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK


                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."


                        'Instantiate the Report
                        Dim cryRpt As New crDepartmentList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpHELBDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHELBDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crHelbList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpLoanDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpLoanDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crLoanList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpSACCODataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpSACCODataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crSaccoList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpHousingDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpHousingDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crHousingList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpFurnitureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpFurnitureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        MainMDI.StatusLabel.Text = "Please wait ..."
                        Me.Cursor = Cursors.WaitCursor

                        'Instantiate the Report
                        Dim cryRpt As New crFurnitureList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpCarDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpCarDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crCarList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpFeesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpFeesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crFeesList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpAllowancesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crAllowanceList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpDeductionsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crDeductionsList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.PayslipItemsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.PayslipItemsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crPayslipList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpMedicalDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpMedicalDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crMedicalList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpOwnerOccupiedDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crOwnerOccupierList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpHOSPDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpHOSPDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crHOSPList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpLumpsumDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpLumpsumDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Declare variables needed to pass the parameters to the viewer control.

                        'Instantiate the Report
                        Dim cryRpt As New crLumpsumList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpLeaveDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpLeaveDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crLeaveList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpTerminateDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpTerminateDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crTerminateList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpBankAccountDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpBankAccountDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crSalaryList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpSalaryDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpSalaryDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crSalaryList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.RemindRetireDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.RemindRetireDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crReminderList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpPayeeDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpPayeeDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crPayeeList
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpLifeInsureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crLifeInsurance
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

            Case Me.EmpPensionDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action

                If Me.EmpPensionDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    Call PrintSetting()

                    If PrintSet = True Then 'print settings is True i.e OK

                        Me.Cursor = Cursors.WaitCursor
                        MainMDI.StatusLabel.Text = "Please wait ..."

                        'Instantiate the Report
                        Dim cryRpt As New crPensionPaid
                        'Declare a variable of the type Dataset
                        Dim myDataset As DataSet
                        'Assign the declared Dataset to Reportform Dataset
                        myDataset = Me.MyDataSet
                        'Set the Report Document Datasource 
                        cryRpt.SetDataSource(myDataset)

                        cryRpt.PrintOptions.PrinterName = PrinterName
                        cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                        MainMDI.StatusLabel.Text = "Print Successful"

                        Me.Cursor = Cursors.Default

                    End If

                End If

        End Select

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        Select Case True

            Case Me.DepartmentDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.DepartmentDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.DepartmentDataGridView.CurrentRow.Cells(DeptID).Value
                    Call DeleteDept(MyID)
                    Call refreshDept()
                End If

            Case Me.EmpHELBDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHELBDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHELBDataGridView.CurrentRow.Cells(HelbID).Value
                    Call DeleteEmpHELB(MyID)
                    Call RefreshEmpHELBList()
                End If

            Case Me.EmpLoanDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLoanDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLoanDataGridView.CurrentRow.Cells(LoanID).Value
                    Call DeleteEmpLoan(MyID)
                    Call RefreshEmpLoanList()
                End If

            Case Me.EmpSACCODataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpSACCODataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpSACCODataGridView.CurrentRow.Cells(LoanID).Value
                    Call DeleteEmpSACCO(MyID)
                    Call RefreshEmpSACCOList()
                End If

            Case Me.EmpHousingDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHousingDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHousingDataGridView.CurrentRow.Cells(HouseID).Value
                    Call DeleteEmpHousing(MyID)
                    Call RefreshEmpHousingList()
                End If

            Case Me.EmpFurnitureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpFurnitureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpFurnitureDataGridView.CurrentRow.Cells(FurnID).Value
                    Call DeleteEmpFurniture(MyID)
                    Call RefreshEmpFurnitureList()
                End If

            Case Me.EmpCarDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpCarDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpCarDataGridView.CurrentRow.Cells(CarID).Value
                    Call DeleteEmpCar(MyID)
                    Call RefreshEmpCarList()
                End If

            Case Me.EmpFeesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpFeesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpFeesDataGridView.CurrentRow.Cells(FeeID).Value
                    Call DeleteEmpFees(MyID)
                    Call RefreshEmpFeesList()
                End If

            Case Me.EmpAllowancesDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpAllowancesDataGridView.CurrentRow.Cells(AllowID).Value
                    Call DeleteEmpAllowances(MyID)
                    Call RefreshEmpAllowancesList()
                End If

            Case Me.EmpDeductionsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpDeductionsDataGridView.CurrentRow.Cells(DedID).Value
                    Call DeleteEmpDeductions(MyID)
                    Call RefreshEmpDeductionsList()
                End If

            Case Me.PayslipItemsDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.PayslipItemsDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.PayslipItemsDataGridView.CurrentRow.Cells(SlipID).Value
                    Call DeletePayslipItems(MyID)
                    Call RefreshPayslipItemsList()

                End If

            Case Me.EmpMedicalDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpMedicalDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpMedicalDataGridView.CurrentRow.Cells(MedicalID).Value
                    Call DeleteEmpMedical(MyID)
                    Call RefreshEmpMedicalList()

                End If

            Case Me.EmpOwnerOccupiedDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpOwnerOccupiedDataGridView.CurrentRow.Cells(HomeID).Value
                    Call DeleteEmpOwnerOccupied(MyID)
                    Call RefreshEmpOwnerOccupiedList()

                End If

            Case Me.EmpHOSPDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpHOSPDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpHOSPDataGridView.CurrentRow.Cells(HOSPID).Value
                    Call DeleteEmpHOSP(MyID)
                    Call RefreshEmpHOSPList()

                End If

            Case Me.EmpLumpsumDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLumpsumDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLumpsumDataGridView.CurrentRow.Cells(LumpID).Value
                    Call DeleteEmpLumpsum(MyID)
                    Call RefreshEmpLumpsumList()

                End If

            Case Me.EmpLeaveDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLeaveDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLeaveDataGridView.CurrentRow.Cells(LeaveID).Value
                    Call DeleteEmpLeave(MyID)
                    Call RefreshEmpLeaveList()

                End If

            Case Me.EmpTerminateDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpTerminateDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpTerminateDataGridView.CurrentRow.Cells(TerminateID).Value
                    Call DeleteEmpTerminate(MyID)
                    Call RefreshEmpTerminateList()

                End If

            Case Me.EmpBankAccountDataGridView.Visible

                If Me.EmpBankAccountDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpBankAccountDataGridView.CurrentRow.Cells(BAccountID).Value

                End If

            Case Me.EmpSalaryDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpSalaryDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpSalaryDataGridView.CurrentRow.Cells(SalID).Value
                    Call DeleteEmpSalary(MyID)
                    Call RefreshEmpSalaryList()

                End If

            Case Me.RemindRetireDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.RemindRetireDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.RemindRetireDataGridView.CurrentRow.Cells(RemID).Value
                    Call DeleteReminder(MyID)
                    Call RefreshReminderList()

                End If

            Case Me.EmpPayeeDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpPayeeDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpPayeeDataGridView.CurrentRow.Cells(PayeeID).Value
                    Call DeleteEmpPayee(MyID)
                    Call RefreshEmpPayeeList()

                End If

            Case Me.EmpLifeInsureDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpLifeInsureDataGridView.CurrentRow.Cells(LifeInsID).Value
                    Call DeleteEmpLifeInsure(MyID)
                    Call RefreshEmpLifeInsureList()

                End If

            Case Me.EmpPensionDataGridView.Visible

                'check if gridview has a list for action. if not, report take no action
                If Me.EmpPensionDataGridView.RowCount = 0 Then
                    Call NoRecordMessage()
                Else

                    MyID = Me.EmpPensionDataGridView.CurrentRow.Cells(PensionID).Value
                    Call DeleteEmpPension(MyID)
                    Call RefreshEmpPensionList()
                End If

        End Select

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

#End Region

#Region "Tab Controls"

    Private Sub PayrollLists_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayrollLists.SelectedIndexChanged

        If Me.PayrollLists.SelectedTab Is DepartmentTabPage Then 'Department Tab
            Me.DepartmentDataGridDepartID.Visible = False
            Call GridSetup()
            Me.DepartmentDataGridView.Visible = True
            Me.DepartmentDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Department..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HELBTabPage Then 'HELB Tab
            Me.EmpHELBDataGridHELBID.Visible = False
            Call GridSetup()
            Me.EmpHELBDataGridView.Visible = True
            Me.EmpHELBDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "HELB..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.EmpProjectTab Then 'ProjectsTab
            Me.dgvEployeeProjectID.Visible = False
            Call GridSetup()
            Me.EmployeeProjectDataGridView.Visible = True
            Me.EmployeeProjectDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Projects"

        ElseIf Me.PayrollLists.SelectedTab Is Me.EmpBankTab Then 'BankTab
            Me.EmpBankAccEmployeeBankID.Visible = False
            Call GridSetup()
            Me.EmpBankAccountDataGridView.Visible = True
            Me.EmpBankAccountDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Banks"

        ElseIf Me.PayrollLists.SelectedTab Is Me.LoansTabPage Then 'Loans Tab
            Me.EmpLoanDataGridLoanID.Visible = False
            Call GridSetup()
            Me.EmpLoanDataGridView.Visible = True
            Me.EmpLoanDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Loans..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.SACCOTabPage Then 'SACCO Tab
            Me.EmpSACCODataGridEmpSACCOID.Visible = False
            Call GridSetup()
            Me.EmpSACCODataGridView.Visible = True
            Me.EmpSACCODataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "SACCO..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HousingTabPage Then 'Housing Tab
            Me.EmpHousingDataGridEmpHouseID.Visible = False
            Call GridSetup()
            Me.EmpHousingDataGridView.Visible = True
            Me.EmpHousingDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Housing..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.FurnitureTabPage Then 'Furniture Tab
            Me.EmpFurnitureDataGridEmpFurnitureID.Visible = False
            Call GridSetup()
            Me.EmpFurnitureDataGridView.Visible = True
            Me.EmpFurnitureDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Furniture..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.CarsTabPage Then 'Cars Tab
            Me.EmpCarDataGridEmpCarID.Visible = False
            Call GridSetup()
            Me.EmpCarDataGridView.Visible = True
            Me.EmpCarDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Cars..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.SchoolFeesTabPage Then 'School Fees Tab
            Me.EmpFeesDataGridEmpFeesID.Visible = False
            Call GridSetup()
            Me.EmpFeesDataGridView.Visible = True
            Me.EmpFeesDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "School Fees..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.OtherIncomesTabPage Then 'OtherIncomes Tab
            Me.EmpAllowancesDataGridAllowID.Visible = False
            Call GridSetup()
            Me.EmpAllowancesDataGridView.Visible = True
            Me.EmpAllowancesDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Other Incomes..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.OtherDeductionsTabPage Then 'Other Deductions Tab
            Me.EmpDeductionsDataGridDedID.Visible = False
            Call GridSetup()
            Me.EmpDeductionsDataGridView.Visible = True
            Me.EmpDeductionsDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Other Deductions..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.PayslipTabPage Then 'Payslips Tab
            Me.PayslipItemsDataGridSlipID.Visible = False
            Call GridSetup()
            Me.PayslipItemsDataGridView.Visible = True
            Me.PayslipItemsDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Payslip..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.MedicalTabPage Then 'Medical Tab
            Me.EmpMedicalDataGridEmpMedicalID.Visible = False
            Call GridSetup()
            Me.EmpMedicalDataGridView.Visible = True
            Me.EmpMedicalDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Medical..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HomeOwnerTabPage Then 'Home Owner Tab
            Me.EmpOwnerOccupiedDataGridEmpOwnerOccupiedID.Visible = False
            Call GridSetup()
            Me.EmpOwnerOccupiedDataGridView.Visible = True
            Me.EmpOwnerOccupiedDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Home Owner..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HOSPTabPage Then 'HOSP Tab
            Me.EmpHOSPDataGridEmpHOSPID.Visible = False
            Call GridSetup()
            Me.EmpHOSPDataGridView.Visible = True
            Me.EmpHOSPDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "HOSPlan..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.LeaveTab Then 'Leave Tab
            Me.EmpLeaveDataGridEmpLeaveID.Visible = False
            Call GridSetup()
            Me.EmpLeaveDataGridView.Visible = True
            Me.EmpLeaveDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Leave..."


        ElseIf Me.PayrollLists.SelectedTab Is Me.LumpsumTab Then 'Lumpsum Tab
            Me.EmpLumpsumDataGridLumpsumID.Visible = False
            Call GridSetup()
            Me.EmpLumpsumDataGridView.Visible = True
            Me.EmpLumpsumDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Lumpsum..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.TimeSheetTab Then 'Time sheet Tab
            Me.EmpTimeSheetDataGridEmpTimesheetID.Visible = False
            Call GridSetup()
            Me.EmpTimeSheetDataGridView.Visible = True
            Me.EmpTimeSheetDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Time Sheet..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.TerminationTab Then 'Termination Tab
            Me.EmpTerminateDataGridEmpTerminateID.Visible = False
            Call GridSetup()
            Me.EmpTerminateDataGridView.Visible = True
            Me.EmpTerminateDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Terminate..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.EmpBankTab Then 'AccountsTab
            Me.EmpBankAccEmployeeBankID.Visible = False
            Call GridSetup()
            Me.EmpBankAccountDataGridView.Visible = True
            Me.EmpBankAccountDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Bank Accounts..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.SalaryTab Then 'Salary Tab
            Me.EmpSalaryDataGridEmpSalID.Visible = False
            Call GridSetup()
            Me.EmpSalaryDataGridView.Visible = True
            Me.EmpSalaryDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Salary..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.ReminderTab Then 'Reminder Tab
            Me.RemindRetireDataGridRetireID.Visible = False
            Call GridSetup()
            Me.RemindRetireDataGridView.Visible = True
            Me.RemindRetireDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Reminder..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.PayeeTab Then 'Payee Tab
            Me.EmpPayeeDataGridEmpPayeeID.Visible = False
            Call GridSetup()
            Me.EmpPayeeDataGridView.Visible = True
            Call DisableEnableButtons()
            Me.EmpPayeeDataGridView.Focus()
            MainMDI.StatusLabel.Text = "Payee..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.LifeInsuranceTab Then 'Payee Tab
            Me.EmpLifeInsureDataGridEmpLifeInsureID.Visible = False
            Call GridSetup()
            Me.EmpLifeInsureDataGridView.Visible = True
            Me.EmpLifeInsureDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Life Insurance..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.PensionTab Then 'Payee Tab
            Me.EmpPensionDataGridEmpPensionID.Visible = False
            Call GridSetup()
            Me.EmpPensionDataGridView.Visible = True
            Me.EmpPensionDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Pension..."

        End If

    End Sub

    Private Sub PayrollLists_TabIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayrollLists.TabIndexChanged

        If Me.PayrollLists.SelectedTab Is DepartmentTabPage Then 'Department Tab
            Me.DepartmentDataGridDepartID.Visible = False
            Call GridSetup()
            Me.DepartmentDataGridView.Visible = True
            Me.DepartmentDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Department..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HELBTabPage Then 'HELB Tab
            Me.EmpHELBDataGridHELBID.Visible = False
            Call GridSetup()
            Me.EmpHELBDataGridView.Visible = True
            Me.EmpHELBDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "HELB..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.LoansTabPage Then 'Loans Tab
            Me.EmpLoanDataGridLoanID.Visible = False
            Call GridSetup()
            Me.EmpLoanDataGridView.Visible = True
            Me.EmpLoanDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Loans..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.SACCOTabPage Then 'SACCO Tab
            Me.EmpSACCODataGridEmpSACCOID.Visible = False
            Call GridSetup()
            Me.EmpSACCODataGridView.Visible = True
            Me.EmpSACCODataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "SACCO..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HousingTabPage Then 'Housing Tab
            Me.EmpHousingDataGridEmpHouseID.Visible = False
            Call GridSetup()
            Me.EmpHousingDataGridView.Visible = True
            Me.EmpHousingDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Housing..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.FurnitureTabPage Then 'Furniture Tab
            Me.EmpFurnitureDataGridEmpFurnitureID.Visible = False
            Call GridSetup()
            Me.EmpFurnitureDataGridView.Visible = True
            Me.EmpFurnitureDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Furniture..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.CarsTabPage Then 'Cars Tab
            Me.EmpCarDataGridEmpCarID.Visible = False
            Call GridSetup()
            Me.EmpCarDataGridView.Visible = True
            Me.EmpCarDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Cars..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.SchoolFeesTabPage Then 'School Fees Tab
            Me.EmpFeesDataGridEmpFeesID.Visible = False
            Call GridSetup()
            Me.EmpFeesDataGridView.Visible = True
            Me.EmpFeesDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "School Fees..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.OtherIncomesTabPage Then 'OtherIncomes Tab
            Me.EmpAllowancesDataGridAllowID.Visible = False
            Call GridSetup()
            Me.EmpAllowancesDataGridView.Visible = True
            Me.EmpAllowancesDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Other Incomes..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.OtherDeductionsTabPage Then 'Other Deductions Tab
            Me.EmpDeductionsDataGridDedID.Visible = False
            Call GridSetup()
            Me.EmpDeductionsDataGridView.Visible = True
            Me.EmpDeductionsDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Other Deductions..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.PayslipTabPage Then 'Payslips Tab
            Me.PayslipItemsDataGridSlipID.Visible = False
            Call GridSetup()
            Me.PayslipItemsDataGridView.Visible = True
            Me.PayslipItemsDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Payslip..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.MedicalTabPage Then 'Medical Tab
            Me.EmpMedicalDataGridEmpMedicalID.Visible = False
            Call GridSetup()
            Me.EmpMedicalDataGridView.Visible = True
            Me.EmpMedicalDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Medical..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HomeOwnerTabPage Then 'Home Owner Tab
            Me.EmpOwnerOccupiedDataGridEmpOwnerOccupiedID.Visible = False
            Call GridSetup()
            Me.EmpOwnerOccupiedDataGridView.Visible = True
            Me.EmpOwnerOccupiedDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Home Owner..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.HOSPTabPage Then 'HOSP Tab
            Me.EmpHOSPDataGridEmpHOSPID.Visible = False
            Call GridSetup()
            Me.EmpHOSPDataGridView.Visible = True
            Me.EmpHOSPDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "HOSPlan..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.LeaveTab Then 'Leave Tab
            Me.EmpLeaveDataGridEmpLeaveID.Visible = False
            Call GridSetup()
            Me.EmpLeaveDataGridView.Visible = True
            Me.EmpLeaveDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Leave..."


        ElseIf Me.PayrollLists.SelectedTab Is Me.LumpsumTab Then 'Lumpsum Tab
            Me.EmpLumpsumDataGridLumpsumID.Visible = False
            Call GridSetup()
            Me.EmpLumpsumDataGridView.Visible = True
            Me.EmpLumpsumDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Lumpsum..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.TimeSheetTab Then 'Time sheet Tab
            Me.EmpTimeSheetDataGridEmpTimesheetID.Visible = False
            Call GridSetup()
            Me.EmpTimeSheetDataGridView.Visible = True
            Me.EmpTimeSheetDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Time Sheet..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.EmpBankTab Then

            Me.EmpBankAccEmployeeBankID.Visible = False
            Call GridSetup()
            Me.EmpBankAccountDataGridView.Visible = True
            Me.EmpBankAccountDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Bank Accounts..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.TerminationTab Then 'Termination Tab
            Me.EmpTerminateDataGridEmpTerminateID.Visible = False
            Call GridSetup()
            Me.EmpTerminateDataGridView.Visible = True
            Me.EmpTerminateDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Terminate..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.SalaryTab Then 'Salary Tab
            Me.EmpSalaryDataGridEmpSalID.Visible = False
            Call GridSetup()
            Me.EmpSalaryDataGridView.Visible = True
            Me.EmpSalaryDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Salary..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.ReminderTab Then 'Reminder Tab
            Me.RemindRetireDataGridRetireID.Visible = False
            Call GridSetup()
            Me.RemindRetireDataGridView.Visible = True
            Me.RemindRetireDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Reminder..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.PayeeTab Then 'Payee Tab
            Me.EmpPayeeDataGridEmpPayeeID.Visible = False
            Call GridSetup()
            Me.EmpPayeeDataGridView.Visible = True
            Call DisableEnableButtons()
            Me.EmpPayeeDataGridView.Focus()
            MainMDI.StatusLabel.Text = "Payee..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.LifeInsuranceTab Then 'Payee Tab
            Me.EmpLifeInsureDataGridView.Visible = False
            Call GridSetup()
            Me.EmpLifeInsureDataGridView.Visible = True
            Me.EmpLifeInsureDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Life Insurance..."

        ElseIf Me.PayrollLists.SelectedTab Is Me.PensionTab Then 'Payee Tab
            Me.EmpPensionDataGridView.Visible = False
            Call GridSetup()
            Me.EmpPensionDataGridView.Visible = True
            Me.EmpPensionDataGridView.Focus()
            Call DisableEnableButtons()
            MainMDI.StatusLabel.Text = "Pension..."

        End If

    End Sub

#End Region


#Region "Procedure"

    ''' <summary>
    ''' Gridview Setup procedure
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GridSetup()

        'Hide Grids
        Me.DepartmentDataGridView.Visible = False
        Me.EmpHELBDataGridView.Visible = False
        Me.EmpLoanDataGridView.Visible = False
        Me.EmpSACCODataGridView.Visible = False
        Me.EmpHousingDataGridView.Visible = False
        Me.EmpFurnitureDataGridView.Visible = False
        Me.EmpCarDataGridView.Visible = False
        Me.EmpFeesDataGridView.Visible = False
        Me.EmpBankAccountDataGridView.Visible = False
        Me.EmpAllowancesDataGridView.Visible = False
        Me.EmployeeProjectDataGridView.Visible = False

        Me.EmpDeductionsDataGridView.Visible = False
        Me.PayslipItemsDataGridView.Visible = False
        Me.EmpMedicalDataGridView.Visible = False
        Me.EmpOwnerOccupiedDataGridView.Visible = False
        Me.EmpHOSPDataGridView.Visible = False
        Me.EmpLumpsumDataGridView.Visible = False
        Me.EmpLeaveDataGridView.Visible = False
        Me.EmpTimeSheetDataGridView.Visible = False
        Me.EmpTerminateDataGridView.Visible = False
        Me.EmpSalaryDataGridView.Visible = False
        Me.RemindRetireDataGridView.Visible = False
        Me.EmpPayeeDataGridView.Visible = False
        Me.EmpLifeInsureDataGridView.Visible = False
        Me.EmpPensionDataGridView.Visible = False

        'Fill grids to the container
        Me.DepartmentDataGridView.Dock = DockStyle.Fill
        Me.EmpHELBDataGridView.Dock = DockStyle.Fill
        Me.EmpLoanDataGridView.Dock = DockStyle.Fill
        Me.EmpSACCODataGridView.Dock = DockStyle.Fill
        Me.EmpHousingDataGridView.Dock = DockStyle.Fill
        Me.EmpFurnitureDataGridView.Dock = DockStyle.Fill
        Me.EmpCarDataGridView.Dock = DockStyle.Fill
        Me.EmpFeesDataGridView.Dock = DockStyle.Fill
        Me.EmpBankAccountDataGridView.Dock = DockStyle.Fill
        Me.EmpAllowancesDataGridView.Dock = DockStyle.Fill
        Me.EmployeeProjectDataGridView.Dock = DockStyle.Fill

        Me.EmpDeductionsDataGridView.Dock = DockStyle.Fill
        Me.PayslipItemsDataGridView.Dock = DockStyle.Fill
        Me.EmpMedicalDataGridView.Dock = DockStyle.Fill
        Me.EmpOwnerOccupiedDataGridView.Dock = DockStyle.Fill
        Me.EmpHOSPDataGridView.Dock = DockStyle.Fill
        Me.EmpLumpsumDataGridView.Dock = DockStyle.Fill
        Me.EmpLeaveDataGridView.Dock = DockStyle.Fill
        Me.EmpTimeSheetDataGridView.Dock = DockStyle.Fill
        Me.EmpTerminateDataGridView.Dock = DockStyle.Fill
        Me.EmpSalaryDataGridView.Dock = DockStyle.Fill
        Me.RemindRetireDataGridView.Dock = DockStyle.Fill
        Me.EmpPayeeDataGridView.Dock = DockStyle.Fill
        Me.EmpLifeInsureDataGridView.Dock = DockStyle.Fill
        Me.EmpPensionDataGridView.Dock = DockStyle.Fill

    End Sub

    ''' <summary>
    ''' Enable/Disable Buttons
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub DisableEnableButtons()

        Select Case True

            Case Me.DepartmentDataGridView.Visible

                AddButton.Enabled = True

                If Me.DepartmentDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmployeeProjectDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmployeeProjectDataGridView.RowCount = 0 Then

                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpBankAccountDataGridView.Visible
                AddButton.Visible = True

                If Me.EmpBankAccountDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If
            Case Me.EmpHELBDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpHELBDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpLoanDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpLoanDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpSACCODataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpSACCODataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpHousingDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpHousingDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpFurnitureDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpFurnitureDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpCarDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpCarDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpFeesDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpFeesDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If


            Case Me.EmpAllowancesDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If


            Case Me.EmpDeductionsDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.PayslipItemsDataGridView.Visible

                AddButton.Enabled = True

                If Me.PayslipItemsDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpMedicalDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpMedicalDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpOwnerOccupiedDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpOwnerOccupiedDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpHOSPDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpHOSPDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpLumpsumDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpLumpsumDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpLeaveDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpLeaveDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpTimeSheetDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpTimeSheetDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpTerminateDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpTerminateDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpBankAccountDataGridView.Visible
                AddButton.Enabled = True

                If Me.EmpBankAccountDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False
                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True
                End If

            Case Me.EmpSalaryDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpSalaryDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.RemindRetireDataGridView.Visible

                AddButton.Enabled = True

                If Me.RemindRetireDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpPayeeDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpPayeeDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpLifeInsureDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpLifeInsureDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Me.EmpPensionDataGridView.Visible

                AddButton.Enabled = True

                If Me.EmpPensionDataGridView.RowCount = 0 Then
                    DeleteButton.Enabled = False
                    CloneButton.Enabled = False
                    EditButton.Enabled = False
                    PrintButton.Enabled = False

                Else
                    DeleteButton.Enabled = True
                    CloneButton.Enabled = True
                    EditButton.Enabled = True
                    PrintButton.Enabled = True

                End If

            Case Else

                AddButton.Enabled = False
                DeleteButton.Enabled = False
                CloneButton.Enabled = False
                EditButton.Enabled = False
                PrintButton.Enabled = False

        End Select

    End Sub

    Private Sub DepartmentDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DepartmentDataGridView.CellClick

        If Me.DepartmentDataGridView.RowCount = 0 Then
            DeleteButton.Enabled = False
            CloneButton.Enabled = False
            EditButton.Enabled = False
            PrintButton.Enabled = False

        Else
            DeleteButton.Enabled = True
            CloneButton.Enabled = True
            EditButton.Enabled = True
            PrintButton.Enabled = True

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

#End Region


#Region "Datagrid Settings"

    Private Sub PayslipItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles PayslipItemsDataGridView.CellContentClick

    End Sub

    Private Sub PayslipItemsDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles PayslipItemsDataGridView.CellDoubleClick

    End Sub

    Private Sub PayslipItemsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles PayslipItemsDataGridView.CellEnter

    End Sub

    Private Sub PayslipItemsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles PayslipItemsDataGridView.DataError

    End Sub


    Private Sub DepartmentDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DepartmentDataGridView.CellContentClick

    End Sub

    Private Sub DepartmentDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DepartmentDataGridView.CellDoubleClick

    End Sub

    Private Sub DepartmentDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DepartmentDataGridView.CellEnter

    End Sub

    Private Sub DepartmentDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DepartmentDataGridView.DataError

    End Sub


    Private Sub EmpHELBDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHELBDataGridView.CellContentClick

    End Sub

    Private Sub EmpHELBDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHELBDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpHELBDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHELBDataGridView.CellEnter

    End Sub

    Private Sub EmpHELBDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpHELBDataGridView.DataError

    End Sub


    Private Sub EmpLoanDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLoanDataGridView.CellContentClick

    End Sub

    Private Sub EmpLoanDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLoanDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpLoanDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLoanDataGridView.CellEnter

    End Sub

    Private Sub EmpLoanDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpLoanDataGridView.DataError

    End Sub


    Private Sub EmpSACCODataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpSACCODataGridView.CellContentClick

    End Sub

    Private Sub EmpSACCODataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpSACCODataGridView.CellDoubleClick

    End Sub

    Private Sub EmpSACCODataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpSACCODataGridView.CellEnter

    End Sub

    Private Sub EmpSACCODataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpSACCODataGridView.DataError

    End Sub


    Private Sub EmpHousingDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHousingDataGridView.CellContentClick

    End Sub

    Private Sub EmpHousingDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHousingDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpHousingDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHousingDataGridView.CellEnter

    End Sub

    Private Sub EmpHousingDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpHousingDataGridView.DataError

    End Sub


    Private Sub EmpFurnitureDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFurnitureDataGridView.CellContentClick

    End Sub

    Private Sub EmpFurnitureDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFurnitureDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpFurnitureDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFurnitureDataGridView.CellEnter

    End Sub

    Private Sub EmpFurnitureDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpFurnitureDataGridView.DataError

    End Sub


    Private Sub EmpCarDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpCarDataGridView.CellContentClick

    End Sub

    Private Sub EmpCarDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpCarDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpCarDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpCarDataGridView.CellEnter

    End Sub

    Private Sub EmpCarDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpCarDataGridView.DataError

    End Sub


    Private Sub EmpFeesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFeesDataGridView.CellContentClick

    End Sub

    Private Sub EmpFeesDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFeesDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpFeesDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpFeesDataGridView.CellEnter

    End Sub

    Private Sub EmpFeesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpFeesDataGridView.DataError

    End Sub


    Private Sub EmpAllowancesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpAllowancesDataGridView.CellContentClick

    End Sub

    Private Sub EmpAllowancesDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpAllowancesDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpAllowancesDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpAllowancesDataGridView.CellEnter

    End Sub

    Private Sub EmpAllowancesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpAllowancesDataGridView.DataError

    End Sub


    Private Sub EmpDeductionsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpDeductionsDataGridView.CellContentClick

    End Sub

    Private Sub EmpDeductionsDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpDeductionsDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpDeductionsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpDeductionsDataGridView.CellEnter

    End Sub

    Private Sub EmpDeductionsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpDeductionsDataGridView.DataError

    End Sub


    Private Sub EmpMedicalDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpMedicalDataGridView.CellContentClick

    End Sub

    Private Sub EmpMedicalDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpMedicalDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpMedicalDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpMedicalDataGridView.CellEnter

    End Sub

    Private Sub EmpMedicalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpMedicalDataGridView.DataError

    End Sub


    Private Sub EmpOwnerOccupiedDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpOwnerOccupiedDataGridView.CellContentClick

    End Sub

    Private Sub EmpOwnerOccupiedDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpOwnerOccupiedDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpOwnerOccupiedDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpOwnerOccupiedDataGridView.CellEnter

    End Sub

    Private Sub EmpOwnerOccupiedDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpOwnerOccupiedDataGridView.DataError

    End Sub


    Private Sub EmpHOSPDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHOSPDataGridView.CellContentClick

    End Sub

    Private Sub EmpHOSPDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHOSPDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpHOSPDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpHOSPDataGridView.CellEnter

    End Sub

    Private Sub EmpHOSPDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpHOSPDataGridView.DataError

    End Sub


    Private Sub EmpLeaveDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLeaveDataGridView.CellContentClick

    End Sub

    Private Sub EmpLeaveDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLeaveDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpLeaveDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLeaveDataGridView.CellEnter

    End Sub

    Private Sub EmpLeaveDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpLeaveDataGridView.DataError

    End Sub


    Private Sub EmpTimeSheetDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpTimeSheetDataGridView.CellContentClick

    End Sub

    Private Sub EmpTimeSheetDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpTimeSheetDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpTimeSheetDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpTimeSheetDataGridView.CellEnter

    End Sub

    Private Sub EmpTimeSheetDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpTimeSheetDataGridView.DataError

    End Sub


    Private Sub EmpTerminateDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpTerminateDataGridView.CellContentClick

    End Sub

    Private Sub EmpTerminateDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpTerminateDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpTerminateDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpTerminateDataGridView.CellEnter

    End Sub

    Private Sub EmpTerminateDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpTerminateDataGridView.DataError

    End Sub


    Private Sub EmpSalaryDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpSalaryDataGridView.CellContentClick

    End Sub

    Private Sub EmpSalaryDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpSalaryDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpSalaryDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpSalaryDataGridView.CellEnter

    End Sub

    Private Sub EmpSalaryDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpSalaryDataGridView.DataError

    End Sub


    Private Sub RemindRetireDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles RemindRetireDataGridView.CellContentClick

    End Sub

    Private Sub RemindRetireDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles RemindRetireDataGridView.CellDoubleClick

    End Sub

    Private Sub RemindRetireDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles RemindRetireDataGridView.CellEnter

    End Sub

    Private Sub RemindRetireDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles RemindRetireDataGridView.DataError

    End Sub


    Private Sub EmpPayeeDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPayeeDataGridView.CellContentClick

    End Sub

    Private Sub EmpPayeeDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPayeeDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpPayeeDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpPayeeDataGridView.DataError

    End Sub

    Private Sub EmpPayeeDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPayeeDataGridView.CellEnter

        Dim MyID As Integer = Me.EmpPayeeDataGridView.CurrentRow.Cells(Me.EmpPayeeDataGridEmpPayeeID.DisplayIndex).Value

        Select Case MyID

            Case 13, 14, 15, 16 '13:PAYE; 14:HELB; 15:NHIF; 16:NSSF
                Me.DeleteButton.Enabled = False
            Case Else
                Me.DeleteButton.Enabled = True
        End Select

    End Sub


    Private Sub EmpLumpsumDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLumpsumDataGridView.CellContentClick

    End Sub

    Private Sub EmpLumpsumDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLumpsumDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpLumpsumDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLumpsumDataGridView.CellEnter

    End Sub

    Private Sub EmpLumpsumDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpLumpsumDataGridView.DataError

    End Sub


    Private Sub EmpLifeInsureDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLifeInsureDataGridView.CellContentClick

    End Sub

    Private Sub EmpLifeInsureDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLifeInsureDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpLifeInsureDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpLifeInsureDataGridView.CellEnter

    End Sub

    Private Sub EmpLifeInsureDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpLifeInsureDataGridView.DataError

    End Sub


    Private Sub EmpPensionDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPensionDataGridView.CellContentClick

    End Sub

    Private Sub EmpPensionDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPensionDataGridView.CellDoubleClick

    End Sub

    Private Sub EmpPensionDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpPensionDataGridView.CellEnter

    End Sub

    Private Sub EmpPensionDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpPensionDataGridView.DataError

    End Sub

    Private Sub EmpBankAccountDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub EmpBankAccountDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub
#End Region


    Private Sub EmpBankAccountDataGridView_CellContentClick_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpBankAccountDataGridView.CellContentClick

    End Sub
    Private Sub EmpBankAccountDataGridView_DataError1(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpBankAccountDataGridView.DataError

    End Sub

    Private Sub EmployeeProjectDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmployeeProjectDataGridView.DataError

    End Sub
End Class