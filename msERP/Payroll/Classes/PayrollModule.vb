Imports System.Data
Imports System.Data.OleDb
Imports System.Windows.Forms
Imports System.ComponentModel
Imports ChurchManagement.MainDataSet
Imports ChurchManagement.MainDataSetTableAdapters
'Imports Microsoft.Office.Interop
Imports System.Diagnostics

Module PayrollModule

    'Report Variable
    Public rptEmpID As Integer
    Public rptYearID As Integer
    Public rptMonthID As Integer
    Public rptSlipID As Integer
    Public rptToDay As Integer
    Public rptFromDay As Integer

    Dim IDCol As Integer = 0
    Public CopyPayslip As Boolean = False
    Public OldMyEmpID As Integer
    Public MyEmpID As Integer
    Public MyEmployeeID As Integer

    Public EmpActiveState As Boolean

    Public MyNewPayeeID As Integer
    Public MyOldPayeeID As Integer

    Public EmployeeTermination As Integer

    Public MySelectYrID As Integer
    Public MySelectEmpID As Integer
    Public MySelectMonthID As Integer
    Public MySelectToDay As Integer
    Public MySelectFromDay As Integer

    'Public MySelectRslt As Integer

    'User Login

    Public LoginUserActiveStatus As Boolean

    Public TDate As Date = DateAdd(DateInterval.Day, 1, Date.Today())
    Public YDate As Date = DateAdd(DateInterval.Day, -1, Date.Today())

#Region "PayrollModuleCode"

#Region "Employee"

    Public Sub AddEmployee()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmployeeDialog.Close()

        With EmployeeDialog

            .DataSource = .MyDataSet
            .EmployeeID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmployeeDialog)

    End Sub

    Public Sub EditEmployee(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmployeeDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmployeeDialog

            .DataSource = .MyDataSet
            .EmployeeID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmployeeDialog)

    End Sub

    Public Sub CloneEmployee(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmployeeDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmployeeDialog

            .DataSource = .MyDataSet
            .EmployeeID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmployeeDialog)

    End Sub

    Public Sub DeleteEmployee(ByVal MyID As Integer)

        'check if gridview has a list for action. if not, report take no action
        If EmployeeList.EmployeeDataGridView.Rows.Count = 0 Then

            MainMDI.StatusLabel.Text = "There is no record selected for the action"

        Else
            'if a list exists and a row is selected, start editing

            MainMDI.StatusLabel.Text = "Deleting Member ... "

            Dim result As DialogResult
            result = MessageBox.Show("Are you sure you want to delete the current Employee?  " & _
                        "Doing so will also delete all the Payslips, Anniversaries, Allowances, Deductions and Messages associated with this Employee?", _
                        "Delete Employee?", _
                        MessageBoxButtons.YesNo, _
                        MessageBoxIcon.Question, _
                        MessageBoxDefaultButton.Button2, _
                        MessageBoxOptions.DefaultDesktopOnly, _
                        False)


            If result = Windows.Forms.DialogResult.Yes Then

                Try

                    ' Delete all the records relating to the current Employee.
                    Call deleteAllPayslips(MyID)
                    Call deleteAllAdvances(MyID)
                    Call deleteAllAnnDetails(MyID)
                    Call deleteAllAllowances(MyID)
                    Call deleteAllCars(MyID)
                    Call deleteAllDeductions(MyID)
                    Call deleteAllDependants(MyID)
                    Call deleteAllEducInsures(MyID)
                    Call deleteAllFees(MyID)
                    Call deleteAllFurnitures(MyID)
                    Call deleteAllHelbs(MyID)
                    Call deleteAllHOSPs(MyID)
                    Call deleteAllHousing(MyID)
                    Call deleteAllLeaves(MyID)
                    Call deleteAllLeaveDays(MyID)
                    Call deleteAllLifeInsure(MyID)
                    Call deleteAllLoans(MyID)
                    Call deleteAllLumpsums(MyID)
                    Call deleteAllMedicals(MyID)
                    Call deleteAllOwnerOccupied(MyID)
                    Call deleteAllPensions(MyID)
                    Call deleteAllSACCOs(MyID)
                    Call deleteAllSalaries(MyID)
                    Call deleteAllTerminates(MyID)
                    Call deleteAllTimeSheets(MyID)
                    Call deleteAllNextOfKin(MyID)
                    Call deleteAllReminders(MyID)
                    Call deleteAllUsers(MyID)

                    ' Delete the Employee.
                    Dim empRow As MainDataSet.EmployeeRow
                    empRow = EmployeeList.MyDataSet.Employee.FindByEmployeeID(MyID)
                    empRow.Delete()

                    Dim rowsAffected As Integer = 0
                    rowsAffected = EmployeeList.EmployeeTableAdapter.Update(EmployeeList.MyDataSet)

                    If rowsAffected > 0 Then
                        MainMDI.StatusLabel.Text = "Employee successfully deleted."
                    Else
                        MainMDI.StatusLabel.Text = "Employee was not deleted."
                    End If

                    Call MultipleRefreshList()

                Catch ex As Exception
                    MessageBox.Show("Problem when deleting Employee: " & ex.Message)
                End Try

            Else
                MainMDI.StatusLabel.Text = "Delete Employee operation cancelled."
            End If

        End If

    End Sub

    Public Sub deleteEmployees()

        'TODO: may be needed in future versions

    End Sub

    Public Sub PrintEmployee()

        'check if gridview has a list for action. if not, report take no action
        If EmployeeList.EmployeeDataGridView.Rows.Count = 0 Then

            MainMDI.StatusLabel.Text = "There is no member selected for the action"

        Else
            'if a list exists and a row is selected, start editing

            'TODO: print members summary information

        End If

    End Sub

    Public Sub RefreshEmployeeList()

        EmployeeList.EmployeeTableAdapter.Fill(EmployeeList.MyDataSet.Employee)
        SupplierList.EmployeeTableAdapter.Fill(SupplierList.MyDataSet.Employee)
        PayrollOptions.EmployeeTableAdapter.Fill(PayrollOptions.MyDataSet.Employee)
        EmpPayeeList.EmployeeTableAdapter.Fill(EmpPayeeList.MyDataSet.Employee)
        Call EmployeeList.PayslipExist()

    End Sub

    Private Sub MultipleRefreshList()

        EmployeeList.EmployeeTableAdapter.Fill(EmployeeList.MyDataSet.Employee)
        PayrollOptions.PayslipItemsTableAdapter.Fill(PayrollOptions.MyDataSet.PayslipItems)
        PaySlipItemsList.PayslipItemsTableAdapter.Fill(PaySlipItemsList.MyDataSet.PayslipItems)
        AdvList.AdvancesTableAdapter.Fill(AdvList.MyDataSet.Advances)
        AnnList.AnniversaryTableAdapter.Fill(AnnList.MyDataSet.Anniversary)
        AnnDetailsList.AnnDetailsTableAdapter.Fill(AnnDetailsList.MyDataSet.AnnDetails)
        EmpOwnerOccupiedList.EmpOwnerOccupiedTableAdapter.Fill(EmpOwnerOccupiedList.MyDataSet.EmpOwnerOccupied)
        PayrollOptions.EmpOwnerOccupiedTableAdapter.Fill(PayrollOptions.MyDataSet.EmpOwnerOccupied)
        EmpHELBList.EmpHELBTableAdapter.Fill(EmpHELBList.MyDataSet.EmpHELB)
        PayrollOptions.EmpHELBTableAdapter.Fill(PayrollOptions.MyDataSet.EmpHELB)
        EmpFeesList.EmpFeesTableAdapter.Fill(EmpFeesList.MyDataSet.EmpFees)
        PayrollOptions.EmpFeesTableAdapter.Fill(PayrollOptions.MyDataSet.EmpFees)
        EmpMedicalList.EmpMedicalTableAdapter.Fill(EmpMedicalList.MyDataSet.EmpMedical)
        PayrollOptions.EmpMedicalTableAdapter.Fill(PayrollOptions.MyDataSet.EmpMedical)
        EmpHousingList.EmpHousingTableAdapter.Fill(EmpHousingList.MyDataSet.EmpHousing)
        PayrollOptions.EmpHousingTableAdapter.Fill(PayrollOptions.MyDataSet.EmpHousing)
        EmpLifeInsureList.EmpLifeInsureTableAdapter.Fill(EmpLifeInsureList.MyDataSet.EmpLifeInsure)
        EmpEducInsureList.EmpEducInsureTableAdapter.Fill(EmpEducInsureList.MyDataSet.EmpEducInsure)
        EmpFurnitureList.EmpFurnitureTableAdapter.Fill(EmpFurnitureList.MyDataSet.EmpFurniture)
        PayrollOptions.EmpFurnitureTableAdapter.Fill(PayrollOptions.MyDataSet.EmpFurniture)
        EmpPensionList.EmpPensionTableAdapter.Fill(EmpPensionList.MyDataSet.EmpPension)
        EmpLoanList.EmpLoanTableAdapter.Fill(EmpLoanList.MyDataSet.EmpLoan)
        PayrollOptions.EmpLoanTableAdapter.Fill(PayrollOptions.MyDataSet.EmpLoan)
        PayrollOptions.EmpSACCOTableAdapter.Fill(PayrollOptions.MyDataSet.EmpSACCO)
        PayrollOptions.EmpAllowancesTableAdapter.Fill(PayrollOptions.MyDataSet.EmpAllowances)
        PayrollOptions.EmpDeductionsTableAdapter.Fill(PayrollOptions.MyDataSet.EmpDeductions)
        EmpHOSPList.EmpHOSPTableAdapter.Fill(EmpHOSPList.EmpHOSPDataSet.EmpHOSP)
        PayrollOptions.EmpHOSPTableAdapter.Fill(PayrollOptions.MyDataSet.EmpHOSP)
        EmpCarList.EmpCarTableAdapter.Fill(EmpCarList.MyDataSet.EmpCar)
        PayrollOptions.EmpCarTableAdapter.Fill(PayrollOptions.MyDataSet.EmpCar)
        EmpPayeeList.EmpPayeeTableAdapter.Fill(EmpPayeeList.MyDataSet.EmpPayee)
        PayrollOptions.EmpPayeeTableAdapter.Fill(PayrollOptions.MyDataSet.EmpPayee)
        PayrollOptions.EmpLumpsumTableAdapter.Fill(PayrollOptions.MyDataSet.EmpLumpsum)
        EmpLumpsumList.EmpLumpsumTableAdapter.Fill(EmpLumpsumList.MyDataSet.EmpLumpsum)
        PayrollOptions.EmpLeaveTableAdapter.Fill(PayrollOptions.MyDataSet.EmpLeave)
        PayrollOptions.EmpSalaryTableAdapter.Fill(PayrollOptions.MyDataSet.EmpSalary)
        'UsersList.UsersTableAdapter.Fill(UsersList.MyDataSet.Users)

    End Sub

#Region "Related Tables to delete"

    ''' <summary>
    ''' Delete Advances Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllAdvances(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM Advances WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Advances: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Anniversary Details Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllAnnDetails(ByVal MyID As Integer)

        Try

            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM AnnDetails WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Anniversary Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Allowances Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllAllowances(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpAllowances WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Allowances: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Cars Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllCars(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpCar WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Cars: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Deductions Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllDeductions(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpDeductions WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Deductions: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Dependants Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllDependants(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpDependant WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Dependants: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Education Insurance Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllEducInsures(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpEducInsure WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Education Insurance: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Fees Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllFees(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpFees WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Fees: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Furniture Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllFurnitures(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpFurniture WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Furniture: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Helb Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllHelbs(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpHELB WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  HELB Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete HOSP Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllHOSPs(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpHOSP WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  HOSPs Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Housing Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllHousing(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpHousing WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Housing: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Leaves Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllLeaves(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpLeave WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Leaves: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Leave Days Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllLeaveDays(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpLeaveDays WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Leave Days: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Life Insurance Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllLifeInsure(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpLifeInsure WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Life Insurance: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Loans Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllLoans(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpLoan WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Loan: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Lumpsums Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllLumpsums(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpLumpsum WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Lumpsum: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Medical Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllMedicals(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpMedical WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Medicals: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Owner Occupied Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllOwnerOccupied(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpOwnerOccupied WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Owner Occupied: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Pension Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllPensions(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpPension WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Pensions: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete SACCO Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllSACCOs(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpSACCO WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  SACCO Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Salaries Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllSalaries(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpSalary WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Salary Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Terminate Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllTerminates(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpTerminate WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Termination Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Time Sheets Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllTimeSheets(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM EmpTimeSheet WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Time Sheet: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Next of Kin Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllNextOfKin(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM NextOfKin WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Next of Kin: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Payslips Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllPayslips(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM PayslipItems WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Payslips: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Reminders Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllReminders(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM RemindRetire WHERE EmployeeID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  Reminders: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete Users Procedure
    ''' </summary>
    ''' <param name="MyID"></param>
    ''' <remarks></remarks>
    Public Sub deleteAllUsers(ByVal MyID As Integer)

        Try
            'Given a EmployeeID, 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM Users WHERE UsersID = " & MyID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting  User Details: " & ex.Message)
        End Try

    End Sub

#End Region

#End Region

#Region "PayslipItems"

    Public Sub AddPayslipItems()

        Call AddMessage()

        'close the dialog form to reopen it again
        PaySlip.Close()

        With PaySlip

            .DataSource = .MyDataSet
            .SlipID = 0
            .EmployeeID = MyEmployeeID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(PaySlip)

    End Sub

    Public Sub EditPayslipItems(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        PaySlip.Close()

        With PaySlip

            .DataSource = .MyDataSet
            .SlipID = myID

            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        'Dim result As DialogResult
        '' result = frm.ShowDialog

        Call OpenChildForm(PaySlip)

    End Sub

    Public Sub ClonePayslipItems(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        PaySlip.Close()

        With PaySlip

            .DataSource = .MyDataSet
            .SlipID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(PaySlip)

    End Sub

    Public Sub PrintPayslipItems(ByVal myID As Integer)

    End Sub

    Public Sub DeletePayslipItems(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        ' Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Payslip-Items?  " & _
        "You cannot undo once deleted.", _
        "Delete Payslip-Items", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Call delete transactions
                Dim PayslipItemsRow As MainDataSet.PayslipItemsRow
                PayslipItemsRow = PayrollOptions.MyDataSet.PayslipItems.FindBySlipID(myID)
                PayslipItemsRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = PayrollOptions.PayslipItemsTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Payslip-Items: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshPayslipItemsList()

        PayrollOptions.PayslipItemsTableAdapter.Fill(PayrollOptions.MyDataSet.PayslipItems)
        PaySlipItemsList.PayslipItemsTableAdapter.Fill(PaySlipItemsList.MyDataSet.PayslipItems)

    End Sub

#End Region

#Region "Advance"

    Public Sub AddAdvance()

        'Display the SubscriptonDialog. Set the SubscriptionID to 0. 
        'This tells the SubscriptonDialog to go into the "new subscription" mode. 
        'if SubscriptionID were to be >0, we would be telling SubscriptonDialog to go 
        'into "edit member" mode
        Call AddMessage()

        'close the dialog form to reopen it again
        AdvDialog.Close()

        With AdvDialog

            .Datasource = .MyDataSet
            .AdvID = 0
            .EmpID = MyEmpID

        End With

        Call OpenChildForm(AdvDialog)

    End Sub

    Public Sub EditAdvance()

        'check if gridview has a list for action. if not, report take no action
        If AdvList.AdvancesDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else
            'if a list exists and a row is selected, start editing

            Call EditRecordMessage()

            'close the dialog form to reopen it again
            AdvDialog.Close()

            With AdvDialog

                .Datasource = .MyDataSet
                .AdvID = AdvList.AdvancesDataGridView.CurrentRow.Cells(IDCol).Value
                .EmpID = MyEmpID

            End With

            Call OpenChildForm(AdvDialog)

        End If

    End Sub

    Public Sub DeleteAdvance()

        'check if gridview has a list for action. if not, report take no action
        If AdvList.AdvancesDataGridView.Rows.Count = 0 Then

            Call DeleteRecordMessage()

        Else
            'if a list exists and a row is selected, start editing

            MainMDI.StatusLabel.Text = "Deleting advance ..."

            Dim result As DialogResult

            result = MessageBox.Show("Are you sure you want to delete the current Advance?  " & _
                    "Delete cannot be reversed.", _
                    "Delete Advance", _
                    MessageBoxButtons.YesNo, _
                    MessageBoxIcon.Question, _
                    MessageBoxDefaultButton.Button2, _
                    MessageBoxOptions.DefaultDesktopOnly, _
                    False)

            If result = Windows.Forms.DialogResult.Yes Then

                Try
                    ' Delete the selected subscription

                    'declare the column you want to work with, 0 is first column, 
                    'usually the ID column. to keep it available, change the ID column to 
                    'visible instead of removing it in the edit columns of dgv properties

                    Dim delAdvID As Integer = AdvList.AdvancesDataGridView.CurrentRow.Cells(IDCol).Value

                    ' Delete the Subscription
                    Dim advRow As MainDataSet.AdvancesRow
                    advRow = AdvList.MyDataSet.Advances.FindByAdvID(delAdvID)
                    advRow.Delete()

                    Dim rowsAffected As Integer = 0
                    AdvList.AdvancesTableAdapter.Update(AdvList.MyDataSet)

                    rowsAffected = AdvList.AdvancesTableAdapter.Update(AdvList.MyDataSet)

                    If rowsAffected > 0 Then
                        Call DeleteSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem deleting Advance: " & ex.Message)
                End Try

            Else
                Call DeleteCancelMessage()
            End If

        End If

    End Sub

    Public Sub deleteAdvances(ByVal empID As Integer)

    End Sub

    Public Sub PrintAdvance()

    End Sub

    Public Sub RefreshAdvance()

        AdvList.AdvancesTableAdapter.Fill(AdvList.MyDataSet.Advances)

    End Sub

#End Region

#Region "Department"

    Public Sub AddDept()

        'Display the Payslip form. Set the incomeID to 0. 
        'This tells the Payslip form to go into the "new payslip" mode. 
        'if incomeID were to be >0, we would be telling Payslip form to go 
        'into "edit payslip" mode

        Call AddMessage()

        'close the dialog form to reopen it again
        DeptDialog.Close()

        With DeptDialog

            .DeptID = 0
            .DataSource = .MyDataSet
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(DeptDialog)

    End Sub

    Public Sub EditDept(ByVal myID As Integer)

        Call EditRecordMessage()

        'close the dialog form to reopen it again
        DeptDialog.Close()

        With DeptDialog

            .DataSource = .MyDataSet
            .DeptID = myID
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(DeptDialog)

    End Sub

    Public Sub CloneDept(ByVal myID As Integer)

        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        DeptDialog.Close()

        With DeptDialog

            .DataSource = .MyDataSet
            .DeptID = myID
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(DeptDialog)

    End Sub

    Public Sub DeleteDept(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Department?  " & _
        "You cannot undo once deleted.", _
        "Delete Department", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Call delete transactions
                Dim DeptRow As MainDataSet.DepartmentRow
                DeptRow = PayrollOptions.MyDataSet.Department.FindByDepartID(myID)
                DeptRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.DepartmentTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Department: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub PrintDept(ByVal myID As Integer)

    End Sub

    Public Sub refreshDept()

        'refresh the datagrid so you can immediately see the changes made
        ' If DeptList.MyDataSet.Department.Count >= 0 Then
        DeptList.DepartmentTableAdapter.Fill(DeptList.MyDataSet.Department)
        PayrollOptions.DepartmentTableAdapter.Fill(PayrollOptions.MyDataSet.Department)
        'End If

    End Sub

#End Region

#Region "PayrollYear"

    'Public Sub AddYear()

    '    Call AddMessage()

    '    'close the dialog form to reopen it again
    '    YearDialog.Close()

    '    With YearDialog

    '        .YearID = 0
    '        .DataSource = .MyDataSet

    '    End With

    '    Call OpenChildForm(YearDialog)

    'End Sub

    'Public Sub EditYear()

    '    'check if gridview has a list for action. if not, report take no action
    '    If YearList.PayrollYearDataGridView.RowCount = 0 Then

    '        YearList.StatusLabel.Text = "There is no Payroll year selected for the action"

    '    Else
    '        'if a list exists and a row is selected, start editing

    '        Call EditRecordMessage()

    '        'close the dialog form to reopen it again
    '        YearDialog.Close()

    '        With YearDialog

    '            .DataSource = .MyDataSet
    '            .YearID = YearList.PayrollYearDataGridView.CurrentRow.Cells(IDCol).Value

    '        End With

    '        Call OpenChildForm(YearDialog)

    '    End If

    'End Sub

    'Public Sub DeleteYear()

    '    'check if gridview has a list for action. if not, report take no action
    '    If YearList.PayrollYearDataGridView.Rows.Count = 0 Then

    '        YearList.StatusLabel.Text = "There is no year selected for the action"

    '    Else
    '        'if a list exists and a row is selected, start editing

    '        YearList.StatusLabel.Text = "Deleting year ... "

    '        Dim result As DialogResult

    '        result = MessageBox.Show("Are you sure you want to delete the current Year?  " & _
    '                    "Doing so will also delete all the Payslips contained in that Member?", _
    '                    "Delete Year?", _
    '                    MessageBoxButtons.YesNo, _
    '                    MessageBoxIcon.Question, _
    '                    MessageBoxDefaultButton.Button2, _
    '                    MessageBoxOptions.DefaultDesktopOnly, _
    '                    False)

    '        If result = Windows.Forms.DialogResult.Yes Then

    '            Try
    '                ' Delete all the records relating to the current Member.
    '                Dim delYearID As Integer = YearList.PayrollYearDataGridView.CurrentRow.Cells(IDCol).Value
    '                'Call deleteSubscriptions(MemberID)
    '                'Call deleteActivities(MemberID)

    '                ' Delete the Member itself.
    '                Dim Yearrow As MainDataSet.PayrollYearRow
    '                Yearrow = YearList.MyDataSet.PayrollYear.FindByYearID(delYearID)
    '                Yearrow.Delete()

    '                Dim rowsAffected As Integer = 0
    '                rowsAffected = YearList.PayrollYearTableAdapter.Update(YearList.MyDataSet)

    '                If rowsAffected > 0 Then
    '                    YearList.StatusLabel.Text = "Year successfully deleted."
    '                Else
    '                    YearList.StatusLabel.Text = "Year was not deleted."
    '                End If

    '            Catch ex As Exception
    '                MessageBox.Show("Problem when deleting Year: " & ex.Message)
    '            End Try

    '        Else
    '            YearList.StatusLabel.Text = "Delete Year operation cancelled."
    '        End If

    '    End If

    'End Sub

    'Public Sub deleteYears(ByVal empID As Integer)

    'End Sub

    'Public Sub printYear()

    'End Sub

    'Public Sub refreshYear()

    '    YearList.PayrollYearTableAdapter.Fill(YearList.MyDataSet.PayrollYear)

    'End Sub

#End Region

#Region "PayrollMonth"

    Public Sub AddMonth()


    End Sub

    Public Sub EditMonth()

    End Sub

    Public Sub DeleteMonth()

    End Sub

    Public Sub deleteMonths(ByVal empID As Integer)

    End Sub

    Public Sub printMonth()

    End Sub

    Public Sub refreshMonth()

    End Sub

#End Region

#Region "Anniversary"

    Public Sub AddAnn()

        Call AddMessage()

        'close the dialog form to reopen it again
        AnnDialog.Close()

        With AnnDialog

            .DataSource = .MyDataSet
            .AnnID = 0

        End With

        Call OpenChildForm(AnnDialog)

    End Sub

    Public Sub EditAnn()

        'check if gridview has a list for action. if not, report take no action
        If AnnList.AnniversaryDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else
            'if a list exists and a row is selected, start editing

            Call EditRecordMessage()

            'close the dialog form to reopen it again
            AnnDialog.Close()

            With AnnDialog

                .DataSource = .MyDataSet
                .AnnID = AnnList.AnniversaryDataGridView.CurrentRow.Cells(0).Value

            End With

            Call OpenChildForm(AnnDialog)

        End If

    End Sub

    Public Sub DeleteAnn()
        'check if gridview has a list for action. if not, report take no action
        If AnnList.AnniversaryDataGridView.Rows.Count = 0 Then

            MainMDI.StatusLabel.Text = "There is no anniversary selected for the deletion"

        Else
            'if a list exists and a row is selected, start editing

            MainMDI.StatusLabel.Text = "Deleting anniversary ... "

            Dim result As DialogResult

            result = MessageBox.Show("Are you sure you want to delete the current Anniversary?  " & _
                        "Doing so will also delete all the items associated with that Anniversary?", _
                        "Delete Anniversary?", _
                        MessageBoxButtons.YesNo, _
                        MessageBoxIcon.Question, _
                        MessageBoxDefaultButton.Button2, _
                        MessageBoxOptions.DefaultDesktopOnly, _
                        False)

            If result = Windows.Forms.DialogResult.Yes Then

                Try
                    ' Delete all the records relating to the current Member.
                    Dim delAnnID As Integer = AnnList.AnniversaryDataGridView.CurrentRow.Cells(IDCol).Value
                    'Call deleteSubscriptions(MemberID)
                    'Call deleteActivities(MemberID)

                    ' Delete the Member itself.
                    Dim annRow As MainDataSet.AnniversaryRow
                    annRow = AnnList.MyDataSet.Anniversary.FindByAnnID(delAnnID)
                    annRow.Delete()

                    Dim rowsAffected As Integer = 0
                    rowsAffected = AnnList.AnniversaryTableAdapter.Update(AnnList.MyDataSet)

                    If rowsAffected > 0 Then
                        MainMDI.StatusLabel.Text = "Anniversary successfully deleted."
                    Else
                        MainMDI.StatusLabel.Text = "Anniversary was not deleted."
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem when deleting Anniversary: " & ex.Message)
                End Try

            Else
                MainMDI.StatusLabel.Text = "Delete Anniversary operation cancelled."
            End If


        End If

        Call refreshAnn()

    End Sub

    Public Sub deleteAnns(ByVal empID As Integer)

    End Sub

    Public Sub printAnn()

    End Sub

    Public Sub refreshAnn()

        'refresh the datagrid so you can immediately see the changes made
        AnnList.AnniversaryTableAdapter.Fill(AnnList.MyDataSet.Anniversary)

    End Sub

#End Region

#Region "AnnDetails"

    Public Sub AddAnnDetail()

        'Display the Payslip form. Set the incomeID to 0. 
        'This tells the Payslip form to go into the "new payslip" mode. 
        'if incomeID were to be >0, we would be telling Payslip form to go 
        'into "edit payslip" mode

        Call AddMessage()

        'close the dialog form to reopen it again
        AnnDetailsDialog.Close()

        Dim frm As New AnnDetailsDialog

        With frm
            .AnnDetID = 0
            .DataSource = frm.MyDataSet
            .EmpID = EmployeeList.EmployeeDataGridView.CurrentRow.Cells(IDCol).Value

        End With

        Call OpenChildForm(frm)

        frm = Nothing

    End Sub

    Public Sub EditAnnDetail(ByVal EmpID As Integer)

        If AnnDetailsList.AnnDetailsDataGridView.Rows.Count <= 0 Then
            MessageBox.Show("There is no record selected for editing", "No Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'StatusLabel.Text = "Editing allowance ..."
        Else

            'close the dialog form to reopen it again
            AnnDetailsDialog.Close()

            Dim frm As New AnnDetailsDialog

            With frm
                .DataSource = .MyDataSet
                .AnnDetID = AnnDetailsList.AnnDetailsDataGridView.CurrentRow.Cells(IDCol).Value
                .EmpID = EmpID
            End With

            Call OpenChildForm(frm)

            frm = Nothing

        End If

    End Sub

    Public Sub DeleteAnnDetail()

        If AnnDetailsList.AnnDetailsDataGridView.Rows.Count <= 0 Then
            MessageBox.Show("There is no record selected for editing", "No Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'StatusLabel.Text = "Editing allowance ..."
        Else

            'StatusLabel.Text = "Deleting allowance ..."

            Dim result As DialogResult

            result = MessageBox.Show("Are you sure you want to delete the current Allowance?", _
                    "Delete Anniversary", _
                    MessageBoxButtons.YesNo, _
                    MessageBoxIcon.Question, _
                    MessageBoxDefaultButton.Button2, _
                    MessageBoxOptions.DefaultDesktopOnly, _
                    False)

            If result = Windows.Forms.DialogResult.Yes Then

                Try
                    ' Delete NewsItems associated with this Allowance

                    Dim annDetID As Integer = AnnDetailsList.AnnDetailsDataGridView.CurrentRow.Cells(IDCol).Value

                    ' Delete the Allowance
                    Dim annDetRow As MainDataSet.AnnDetailsRow
                    annDetRow = AnnDetailsList.MyDataSet.AnnDetails.FindByAnnDetailID(annDetID)

                    annDetRow.Delete()

                    Dim rowsAffected As Integer = 0
                    rowsAffected = AnnDetailsList.AnnDetailsTableAdapter.Update(AnnDetailsList.MyDataSet)

                    If rowsAffected > 0 Then
                        'StatusLabel.Text = "Allowance deleted successfully."
                    Else
                        'StatusLabel.Text = "Problem deleting allowance."
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem deleting Allowance: " & ex.Message)
                End Try

            Else
                'StatusLabel.Text = "Delete allowance operation cancelled."
            End If

        End If

    End Sub

    Public Sub deleteAnnDetails()

        'this is run by a typed-dataset class: AnnDetClass
        Dim annDetCl As New TypedDSClass

        'get the values of the currently selected anniversary
        Dim pEmpID As Integer = EmployeeList.EmployeeDataGridView.CurrentRow.Cells(IDCol).Value

        annDetCl = New TypedDSClass

        'pass the current AnnDetailID value to the OleDbCommand parameters
        annDetCl.DelAnnDetsByEmpID(pEmpID)

    End Sub

    Public Sub DismissAnnDetail()

        'this is run by a typed-dataset class: AnnDetClass
        Dim annDetCl As New TypedDSClass

        'get the value of the currently selected AnnDetID
        Dim pAnnDetID As Integer = AnnDetailsList.AnnDetailsDataGridView.CurrentRow.Cells(IDCol).Value

        annDetCl = New TypedDSClass

        'pass the current AnnDetailID value to the OleDbCommand parameters
        annDetCl.DismissAnnDet(pAnnDetID)

    End Sub

    Public Sub DismissAllAnnDet()

        'this is run by a typed-dataset class: AnnDetClass
        Dim annDetCl As New TypedDSClass

        'get the values of the currently selected anniversary
        Dim pEmpID As Integer = EmployeeList.EmployeeDataGridView.CurrentRow.Cells(IDCol).Value

        annDetCl = New TypedDSClass

        'pass the current AnnDetailID value to the OleDbCommand parameters
        annDetCl.DismissAllAnnDet(pEmpID)

    End Sub

    Public Sub RefreshAnnDetList()

        'refresh the datagrid so you can immediately see the changes made
        AnnDetailsList.AnnDetailsTableAdapter.Fill(AnnDetailsList.MyDataSet.AnnDetails)

    End Sub

#End Region

#Region "Constants"

    Public Sub AddConstant()


    End Sub

    Public Sub EditConstant()

    End Sub

    Public Sub DeleteConstant()

    End Sub

    Public Sub deleteConstants(ByVal empID As Integer)

    End Sub

    Public Sub printConstant()

    End Sub

    Public Sub refreshConstant()

    End Sub

#End Region

#Region "EmpOwnerOccupied"

    Public Sub AddEmpOwnerOccupied()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpOwnerOccupiedDialog.Close()

        With EmpOwnerOccupiedDialog

            .DataSource = .MyDataSet
            .EmpOwnerOccupiedID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpOwnerOccupiedDialog)

    End Sub

    Public Sub EditEmpOwnerOccupied(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpOwnerOccupiedDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpOwnerOccupiedDialog

            .DataSource = .MyDataSet
            .EmpOwnerOccupiedID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpOwnerOccupiedDialog)

    End Sub

    Public Sub CloneEmpOwnerOccupied(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpOwnerOccupiedDialog.Close()

        'declare the column that has the primary key, ie column 0

        With EmpOwnerOccupiedDialog

            .DataSource = .MyDataSet
            .EmpOwnerOccupiedID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpOwnerOccupiedDialog)

    End Sub

    Public Sub PrintEmpOwnerOccupied(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpOwnerOccupied(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New EmpOwnerOccupiedList

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Owner Occupied?  " & _
        "You cannot undo once deleted.", _
        "Delete Owner Occupied", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Call delete transactions
                Dim EmpOwnerOccupiedRow As MainDataSet.EmpOwnerOccupiedRow
                EmpOwnerOccupiedRow = PayrollOptions.MyDataSet.EmpOwnerOccupied.FindByEmpOwnerOccupiedID(myID)
                EmpOwnerOccupiedRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpOwnerOccupiedTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Owner Occupied: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpOwnerOccupiedList()

        EmpOwnerOccupiedList.EmpOwnerOccupiedTableAdapter.Fill(EmpOwnerOccupiedList.MyDataSet.EmpOwnerOccupied)
        PayrollOptions.EmpOwnerOccupiedTableAdapter.Fill(PayrollOptions.MyDataSet.EmpOwnerOccupied)

    End Sub

#End Region

#Region "EmpHELB"

    Public Sub AddEmpHELB()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpHELBDialog.Close()

        With EmpHELBDialog

            .DataSource = .MyDataSet
            .HELBID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpHELBDialog)

    End Sub

    Public Sub EditEmpHELB(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpHELBDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpHELBDialog

            .DataSource = .MyDataSet
            .HELBID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpHELBDialog)

    End Sub

    Public Sub CloneEmpHELB(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpHELBDialog.Close()

        With EmpHELBDialog

            .DataSource = .MyDataSet
            .HELBID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpHELBDialog)

    End Sub

    Public Sub PrintEmpHELB(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpHELB(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current HELB?  " & _
        "You cannot undo once deleted.", _
        "Delete HELB", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try
                'Dim HELBID As Integer = EmpHELBID
                'Call delete transactions
                Dim EmpHELBRow As MainDataSet.EmpHELBRow
                EmpHELBRow = PayrollOptions.MyDataSet.EmpHELB.FindByHELBID(myID)
                EmpHELBRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpHELBTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting HELB: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpHELBList()

        EmpHELBList.EmpHELBTableAdapter.Fill(EmpHELBList.MyDataSet.EmpHELB)
        PayrollOptions.EmpHELBTableAdapter.Fill(PayrollOptions.MyDataSet.EmpHELB)

    End Sub

#End Region

#Region "EmpFees"

    Public Sub AddEmpFees()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpFeesDialog.Close()

        With EmpFeesDialog

            .DataSource = .MyDataSet
            .EmpFeesID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpFeesDialog)

    End Sub

    Public Sub EditEmpFees(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpFeesDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpFeesDialog

            .DataSource = .MyDataSet
            .EmpFeesID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpFeesDialog)


    End Sub

    Public Sub CloneEmpFees(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpFeesDialog.Close()

        'declare the column that has the primary key, ie column 0

        With EmpFeesDialog

            .DataSource = .MyDataSet
            .EmpFeesID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpFeesDialog)

    End Sub

    Public Sub PrintEmpFees(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpFees(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New EmpFeesList

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Fees?  " & _
        "You cannot undo once deleted.", _
        "Delete Fees", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try
                'Dim EmpFeesID As Integer = EmpFeesList.EmpFeesDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim EmpFeesRow As MainDataSet.EmpFeesRow
                EmpFeesRow = PayrollOptions.MyDataSet.EmpFees.FindByEmpFeesID(myID)
                EmpFeesRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpFeesTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Fees: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpFeesList()

        EmpFeesList.EmpFeesTableAdapter.Fill(EmpFeesList.MyDataSet.EmpFees)
        PayrollOptions.EmpFeesTableAdapter.Fill(PayrollOptions.MyDataSet.EmpFees)

    End Sub

#End Region

#Region "EmpMedical"

    Public Sub AddEmpMedical()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpMedicalDialog.Close()

        With EmpMedicalDialog

            .DataSource = .MyDataSet
            .EmpMedicalID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpMedicalDialog)

    End Sub

    Public Sub EditEmpMedical(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpMedicalDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpMedicalDialog

            .DataSource = .MyDataSet
            .EmpMedicalID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpMedicalDialog)

    End Sub

    Public Sub CloneEmpMedical(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpMedicalDialog.Close()

        With EmpMedicalDialog

            .DataSource = .MyDataSet
            .EmpMedicalID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpMedicalDialog)

    End Sub

    Public Sub PrintEmpMedical(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpMedical(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Medical?  " & _
        "You cannot undo once deleted.", _
        "Delete Medical", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try
                'Dim EmpMedicalID As Integer = myid
                'Call delete transactions
                Dim EmpMedicalRow As MainDataSet.EmpMedicalRow
                EmpMedicalRow = PayrollOptions.MyDataSet.EmpMedical.FindByEmpMedicalID(myID)
                EmpMedicalRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpMedicalTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Medical: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpMedicalList()

        EmpMedicalList.EmpMedicalTableAdapter.Fill(EmpMedicalList.MyDataSet.EmpMedical)
        PayrollOptions.EmpMedicalTableAdapter.Fill(PayrollOptions.MyDataSet.EmpMedical)

    End Sub

#End Region

#Region "EmpHousing"

    Public Sub AddEmpHousing()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpHousingDialog.Close()

        With EmpHousingDialog

            .DataSource = .MyDataSet
            .EmpHouseID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpHousingDialog)

    End Sub

    Public Sub EditEmpHousing(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpHousingDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpHousingDialog

            .DataSource = .MyDataSet
            .EmpHouseID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpHousingDialog)

    End Sub

    Public Sub CloneEmpHousing(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpHousingDialog.Close()

        'declare the column that has the primary key, ie column 0

        With EmpHousingDialog

            .DataSource = .MyDataSet
            .EmpHouseID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpHousingDialog)

    End Sub

    Public Sub PrintEmpHousing(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpHousing(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Housing?  " & _
        "You cannot undo once deleted.", _
        "Delete Housing", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Dim EmpHouseID As Integer = EmpHousingList.EmpHousingDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim EmpHousingRow As MainDataSet.EmpHousingRow
                EmpHousingRow = PayrollOptions.MyDataSet.EmpHousing.FindByEmpHouseID(myID)
                EmpHousingRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpHousingTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Housing: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpHousingList()

        EmpHousingList.EmpHousingTableAdapter.Fill(EmpHousingList.MyDataSet.EmpHousing)
        PayrollOptions.EmpHousingTableAdapter.Fill(PayrollOptions.MyDataSet.EmpHousing)

    End Sub

#End Region

#Region "EmpLifeInsure"

    Public Sub AddEmpLifeInsure()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpLifeInsureDialog.Close()

        With EmpLifeInsureDialog

            .DataSource = .MyDataSet
            .EmpLifeInsureID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpLifeInsureDialog)

    End Sub

    Public Sub EditEmpLifeInsure(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpLifeInsureDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpLifeInsureDialog

            .DataSource = .MyDataSet
            .EmpLifeInsureID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpLifeInsureDialog)

    End Sub

    Public Sub CloneEmpLifeInsure(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpLifeInsureDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpLifeInsureDialog

            .DataSource = .MyDataSet
            .EmpLifeInsureID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(EmpLifeInsureDialog)

    End Sub

    Public Sub PrintEmpLifeInsure(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpLifeInsure(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing

        Call DeleteRecordMessage()

        Dim frm As New EmpLifeInsureList

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current EmpLifeInsure?  " & _
        "You cannot undo once deleted.", _
        "Delete EmpLifeInsure", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Dim EmpLifeInsureID As Integer = EmpLifeInsureList.EmpLifeInsureDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim EmpLifeInsureRow As MainDataSet.EmpLifeInsureRow
                EmpLifeInsureRow = EmpLifeInsureList.MyDataSet.EmpLifeInsure.FindByEmpLifeInsureID(myID)
                EmpLifeInsureRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpLifeInsureTableAdapter.Update(EmpLifeInsureList.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting EmpLifeInsure: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpLifeInsureList()

        EmpLifeInsureList.EmpLifeInsureTableAdapter.Fill(EmpLifeInsureList.MyDataSet.EmpLifeInsure)
        PayrollOptions.EmpLifeInsureTableAdapter.Fill(PayrollOptions.MyDataSet.EmpLifeInsure)

    End Sub

#End Region

#Region "EmpEducInsure"

    Public Sub AddEmpEducInsure()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpEducInsureDialog.Close()

        With EmpEducInsureDialog

            .DataSource = .MyDataSet
            .EmpEducInsureID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpEducInsureDialog)

    End Sub

    Public Sub EditEmpEducInsure(ByVal myID As Integer)


        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpEducInsureDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpEducInsureDialog

            .DataSource = .MyDataSet
            .EmpEducInsureID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpEducInsureDialog)

    End Sub

    Public Sub CloneEmpEducInsure(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpEducInsureDialog.Close()

        With EmpEducInsureDialog

            .DataSource = .MyDataSet
            .EmpEducInsureID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpEducInsureDialog)

    End Sub

    Public Sub PrintEmpEducInsure(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpEducInsure(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing

        Call DeleteRecordMessage()

        Dim frm As New EmpEducInsureList

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current EmpEducInsure?  " & _
        "You cannot undo once deleted.", _
        "Delete EmpEducInsure", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Call delete transactions
                Dim EmpEducInsureRow As MainDataSet.EmpEducInsureRow
                EmpEducInsureRow = EmpEducInsureList.MyDataSet.EmpEducInsure.FindByEmpEducInsureID(myID)
                EmpEducInsureRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpEducInsureTableAdapter.Update(EmpEducInsureList.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting EmpEducInsure: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpEducInsureList()

        EmpEducInsureList.EmpEducInsureTableAdapter.Fill(EmpEducInsureList.MyDataSet.EmpEducInsure)

    End Sub

#End Region

#Region "EmpBank"

    Public Sub AddEmpBank()
        Call AddMessage()
        'close the dialog form to reopen it again
        EmpBankDialog.Close()

        With EmpBankDialog
            .DataSource = .MyDataSet
            .EmpBankID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpBankDialog)

    End Sub

    Public Sub EditEmpBank(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpProjectDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpProjectDialog

            .DataSource = .MyDataSet
            .EmpProjectID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpProjectDialog)

    End Sub

#End Region
#Region "EmpProject"

    Public Sub AddEmpProject()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpProjectDialog.Close()

        With EmpProjectDialog

            .DataSource = .MyDataSet
            .EmpProjectID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpProjectDialog)

    End Sub

    Public Sub EditEmpProject(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpProjectDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpProjectDialog

            .DataSource = .MyDataSet
            .EmpProjectID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpProjectDialog)

    End Sub

    Public Sub CloneEmpProject(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpProjectDialog.Close()

        With EmpProjectDialog

            .DataSource = .MyDataSet
            .EmpProjectID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(EmpProjectDialog)

    End Sub

    Public Sub DeleteEmpProject(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Project?  " & _
        "You cannot undo once deleted.", _
        "Delete Project", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Dim EmpFurnitureID As Integer = EmpFurnitureList.EmpFurnitureDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim EmpProjectRow As MainDataSet.EmployeeProjectRow
                EmpProjectRow = PayrollOptions.MyDataSet.EmployeeProject.FindByEmployeeProjectID(myID)
                EmpProjectRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmployeeProjectTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Project: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpProjectList()

        ProjectsList.ProjectsTableAdapter.Fill(ProjectsList.MyDataSet.Projects)
        PayrollOptions.ProjectsTableAdapter.Fill(PayrollOptions.MyDataSet.Projects)

    End Sub

#End Region

#Region "EmpFurniture"

    Public Sub AddEmpFurniture()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpFurnitureDialog.Close()

        With EmpFurnitureDialog

            .DataSource = .MyDataSet
            .EmpFurnitureID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpFurnitureDialog)

    End Sub

    Public Sub EditEmpFurniture(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpFurnitureDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpFurnitureDialog

            .DataSource = .MyDataSet
            .EmpFurnitureID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpFurnitureDialog)

    End Sub

    Public Sub CloneEmpFurniture(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpFurnitureDialog.Close()

        With EmpFurnitureDialog

            .DataSource = .MyDataSet
            .EmpFurnitureID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(EmpFurnitureDialog)

    End Sub

    Public Sub PrintEmpFurniture(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpFurniture(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Furniture?  " & _
        "You cannot undo once deleted.", _
        "Delete Furniture", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Dim EmpFurnitureID As Integer = EmpFurnitureList.EmpFurnitureDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim EmpFurnitureRow As MainDataSet.EmpFurnitureRow
                EmpFurnitureRow = PayrollOptions.MyDataSet.EmpFurniture.FindByEmpFurnitureID(myID)
                EmpFurnitureRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpFurnitureTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Furniture: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpFurnitureList()

        EmpFurnitureList.EmpFurnitureTableAdapter.Fill(EmpFurnitureList.MyDataSet.EmpFurniture)
        PayrollOptions.EmpFurnitureTableAdapter.Fill(PayrollOptions.MyDataSet.EmpFurniture)

    End Sub

#End Region

#Region "EmpPension"

    Public Sub AddEmpPension()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpPensionDialog.Close()

        With EmpPensionDialog

            .DataSource = .MyDataSet
            .EmpPensionID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpPensionDialog)

    End Sub

    Public Sub EditEmpPension(ByVal myID As Integer)

        'check if gridview has a list for action. if not, report take no action

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpPensionDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpPensionDialog

            .DataSource = .MyDataSet
            .EmpPensionID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpPensionDialog)

    End Sub

    Public Sub CloneEmpPension(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpPensionDialog.Close()

        With EmpPensionDialog

            .DataSource = .MyDataSet
            .EmpPensionID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpPensionDialog)

    End Sub

    Public Sub DeleteEmpPension(ByVal myID As Integer)


        'if a list exists and a row is selected, start editing

        Call DeleteRecordMessage()

        Dim frm As New EmpPensionList

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Pension?  " & _
        "You cannot undo once deleted.", _
        "Delete Pension", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try

                Dim EmpPensionRow As MainDataSet.EmpPensionRow
                EmpPensionRow = EmpPensionList.MyDataSet.EmpPension.FindByEmpPensionID(myID)
                EmpPensionRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpPensionTableAdapter.Update(EmpPensionList.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Pension: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpPensionList()

        EmpPensionList.EmpPensionTableAdapter.Fill(EmpPensionList.MyDataSet.EmpPension)
        PayrollOptions.EmpPensionTableAdapter.Fill(PayrollOptions.MyDataSet.EmpPension)

    End Sub

#End Region

#Region "EmpLoan"

    Public Sub AddEmpLoan()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpLoanDialog.Close()

        With EmpLoanDialog

            .DataSource = .MyDataSet
            .LoanID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpLoanDialog)

    End Sub

    Public Sub EditEmpLoan(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpLoanDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpLoanDialog

            .DataSource = .MyDataSet
            .LoanID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpLoanDialog)

    End Sub

    Public Sub CloneEmpLoan(ByVal myID As Integer)


        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpLoanDialog.Close()

        With EmpLoanDialog

            .DataSource = .MyDataSet
            .LoanID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(EmpLoanDialog)

    End Sub

    Public Sub PrintEmpLoan(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpLoan(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing

        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Loan?  " & _
        "You cannot undo once deleted.", _
        "Delete Loan", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Dim LoanID As Integer = EmpLoanList.EmpLoanDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim EmpLoanRow As MainDataSet.EmpLoanRow
                EmpLoanRow = PayrollOptions.MyDataSet.EmpLoan.FindByLoanID(myID)
                EmpLoanRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpLoanTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Loan: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpLoanList()

        EmpLoanList.EmpLoanTableAdapter.Fill(EmpLoanList.MyDataSet.EmpLoan)
        PayrollOptions.EmpLoanTableAdapter.Fill(PayrollOptions.MyDataSet.EmpLoan)

    End Sub

#End Region

#Region "EmpSACCO"

    Public Sub AddEmpSACCO()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpSACCODialog.Close()

        With EmpSACCODialog

            .DataSource = .MyDataSet
            .SACCOID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpSACCODialog)

    End Sub

    Public Sub EditEmpSACCO(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpSACCODialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpSACCODialog

            .DataSource = .MyDataSet
            .SACCOID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpSACCODialog)

    End Sub

    Public Sub CloneEmpSACCO(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpSACCODialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpSACCODialog

            .DataSource = .MyDataSet
            .SACCOID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpSACCODialog)

    End Sub

    Public Sub PrintEmpSACCO(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpSACCO(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current SACCO Details?  " & _
        "You cannot undo once deleted.", _
        "Delete SACCO Details", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Call delete transactions
                Dim MyRow As MainDataSet.EmpSACCORow
                MyRow = PayrollOptions.MyDataSet.EmpSACCO.FindByEmpSACCOID(myID)
                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpSACCOTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Sacco Details: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If


    End Sub

    Public Sub RefreshEmpSACCOList()

        PayrollOptions.EmpSACCOTableAdapter.Fill(PayrollOptions.MyDataSet.EmpSACCO)

    End Sub

#End Region

#Region "EmpAllowances"

    Public Sub AddEmpAllowances()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpAllowanceDialog.Close()

        With EmpAllowanceDialog

            .DataSource = .MyDataSet
            .AllowID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpAllowanceDialog)

    End Sub

    Public Sub EditEmpAllowances(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpAllowanceDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpAllowanceDialog

            .DataSource = .MyDataSet
            .AllowID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpAllowanceDialog)

    End Sub

    Public Sub CloneEmpAllowances(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpAllowanceDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpAllowanceDialog

            .DataSource = .MyDataSet
            .AllowID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpAllowanceDialog)

    End Sub

    Public Sub PrintEmpAllowances(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpAllowances(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing

        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Allowance?  " & _
        "You cannot undo once deleted.", _
        "Delete Allowance", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Dim LoanID As Integer = EmpLoanList.EmpLoanDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim EmpAllowRow As MainDataSet.EmpAllowancesRow
                EmpAllowRow = PayrollOptions.MyDataSet.EmpAllowances.FindByAllowID(myID)
                EmpAllowRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpAllowancesTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Allowance: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If


    End Sub

    Public Sub RefreshEmpAllowancesList()

        PayrollOptions.EmpAllowancesTableAdapter.Fill(PayrollOptions.MyDataSet.EmpAllowances)
        EmpAllowDedList.EmpAllowancesTableAdapter.Fill(EmpAllowDedList.MyDataSet.EmpAllowances)
        EmpAllowDedList.EmpDeductionsTableAdapter.Fill(EmpAllowDedList.MyDataSet.EmpDeductions)

    End Sub

#End Region

#Region "EmpDeductions"

    Public Sub AddEmpDeductions()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpDeductionDialog.Close()

        With EmpDeductionDialog

            .DataSource = .MyDataSet
            .DedID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpDeductionDialog)

    End Sub

    Public Sub EditEmpDeductions(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpDeductionDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpDeductionDialog

            .DataSource = .MyDataSet
            .DedID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpDeductionDialog)

    End Sub

    Public Sub CloneEmpDeductions(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpDeductionDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpDeductionDialog

            .DataSource = .MyDataSet
            .DedID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpDeductionDialog)

    End Sub

    Public Sub PrintEmpDeductions(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpDeductions(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing

        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Deduction?  " & _
        "You cannot undo once deleted.", _
        "Delete Deduction", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Call delete transactions
                Dim EmpDedRow As MainDataSet.EmpDeductionsRow
                EmpDedRow = PayrollOptions.MyDataSet.EmpDeductions.FindByDedID(myID)
                EmpDedRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpDeductionsTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Deduction: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If


    End Sub

    Public Sub RefreshEmpDeductionsList()

        PayrollOptions.EmpDeductionsTableAdapter.Fill(PayrollOptions.MyDataSet.EmpDeductions)
        EmpAllowDedList.EmpDeductionsTableAdapter.Fill(EmpAllowDedList.MyDataSet.EmpDeductions)
        PaySlip.EmpDeductionsTableAdapter.Fill(PaySlip.MyDataSet.EmpDeductions)

    End Sub

#End Region

#Region "EmpHOSP"

    Public Sub AddEmpHOSP()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpHOSPDialog.Close()

        With EmpHOSPDialog

            .DataSource = .MyDataSet
            .EmpHOSPID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpHOSPDialog)

    End Sub

    Public Sub EditEmpHOSP(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpHOSPDialog.Close()

        Dim frm As New EmpHOSPDialog

        'declare the column that has the primary key, ie column 0
        With frm
            .DataSource = .MyDataSet
            .EmpHOSPID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(frm)

        frm = Nothing

    End Sub

    Public Sub CloneEmpHOSP(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpHOSPDialog.Close()

        With EmpHOSPDialog

            .DataSource = .MyDataSet
            .EmpHOSPID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpHOSPDialog)

    End Sub

    Public Sub PrintEmpHOSP(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpHOSP(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current HOSP?  " & _
        "You cannot undo once deleted.", _
        "Delete HOSP", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then


            Try

                'Call delete transactions
                Dim EmpHOSPRow As MainDataSet.EmpHOSPRow

                EmpHOSPRow = PayrollOptions.MyDataSet.EmpHOSP.FindByEmpHOSPID(myID)
                EmpHOSPRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpHOSPTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting HOSP: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpHOSPList()

        EmpHOSPList.EmpHOSPTableAdapter.Fill(EmpHOSPList.EmpHOSPDataSet.EmpHOSP)
        PayrollOptions.EmpHOSPTableAdapter.Fill(PayrollOptions.MyDataSet.EmpHOSP)

    End Sub

#End Region

#Region "EmpCar"

    Public Sub AddEmpCar()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpCarDialog.Close()

        With EmpCarDialog

            .DataSource = .MyDataSet

            .EmpCarID = 0

            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpCarDialog)

    End Sub

    Public Sub EditEmpCar(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpCarDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpCarDialog

            .DataSource = .MyDataSet
            .EmpCarID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpCarDialog)

    End Sub

    Public Sub CloneEmpCar(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpCarDialog.Close()

        With EmpCarDialog

            .DataSource = .MyDataSet
            .EmpCarID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpCarDialog)

    End Sub

    Public Sub PrintEmpCar(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpCar(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Car?  " & _
        "You cannot undo once deleted.", _
        "Delete Car", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Call delete transactions
                Dim EmpCarRow As MainDataSet.EmpCarRow
                EmpCarRow = PayrollOptions.MyDataSet.EmpCar.FindByEmpCarID(myID)
                EmpCarRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpCarTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Car: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpCarList()

        EmpCarList.EmpCarTableAdapter.Fill(EmpCarList.MyDataSet.EmpCar)
        PayrollOptions.EmpCarTableAdapter.Fill(PayrollOptions.MyDataSet.EmpCar)

    End Sub

#End Region

#Region "EmpPayee"

    Public Sub AddEmpPayee()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpPayeeDialog.Close()

        With EmpPayeeDialog

            .DataSource = .MyDataSet
            .PayeeID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpPayeeDialog)

    End Sub

    Public Sub EditEmpPayee(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpPayeeDialog.Close()

        With EmpPayeeDialog

            .DataSource = .MyDataSet
            .PayeeID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpPayeeDialog)

    End Sub

    Public Sub CloneEmpPayee(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpPayeeDialog.Close()

        With EmpPayeeDialog

            .DataSource = .MyDataSet
            .PayeeID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpPayeeDialog)

    End Sub

    Public Sub PrintEmpPayee(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpPayee(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Payee?  " & _
        "You cannot undo once deleted.", _
        "Delete Payee", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)


        If result = DialogResult.Yes Then
            Try

                'Call delete transactions

                Dim EmpPayeeRow As MainDataSet.EmpPayeeRow
                EmpPayeeRow = PayrollOptions.MyDataSet.EmpPayee.FindByEmpPayeeID(myID)
                EmpPayeeRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpPayeeTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Payee: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpPayeeList()

        EmpPayeeList.EmpPayeeTableAdapter.Fill(EmpPayeeList.MyDataSet.EmpPayee)
        PayrollOptions.EmpPayeeTableAdapter.Fill(PayrollOptions.MyDataSet.EmpPayee)

    End Sub

#End Region

#Region "EmpLumpsum"

    Public Sub AddEmpLumpsum()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpLumpsum.Close()

        With EmpLumpsum

            .DataSource = .MyDataSet
            .LumpsumID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(EmpLumpsum)

    End Sub

    Public Sub EditEmpLumpsum(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpLumpsum.Close()

        'declare the column that has the primary key, ie column 0
        With EmpLumpsum

            .DataSource = .MyDataSet
            .LumpsumID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpLumpsum)

    End Sub

    Public Sub CloneEmpLumpsum(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpLumpsum.Close()

        With EmpLumpsum

            .DataSource = .MyDataSet
            .LumpsumID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpLumpsum)

    End Sub

    Public Sub PrintEmpLumpsum(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpLumpsum(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Lumpsum?  " & _
        "You cannot undo once deleted.", _
        "Delete Lumpsum", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Call delete transactions
                Dim LumpsumRow As MainDataSet.EmpLumpsumRow

                LumpsumRow = PayrollOptions.MyDataSet.EmpLumpsum.FindByLumpsumID(myID)
                LumpsumRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpLumpsumTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Lumpsum: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpLumpsumList()

        PayrollOptions.EmpLumpsumTableAdapter.Fill(PayrollOptions.MyDataSet.EmpLumpsum)
        EmpLumpsumList.EmpLumpsumTableAdapter.Fill(EmpLumpsumList.MyDataSet.EmpLumpsum)

    End Sub

#End Region

#Region "EmpNHIFCat"

    Public Sub AddEmpNHIFCat()

        Call AddMessage()

        'close the dialog form to reopen it again
        NHIFCatDialog.Close()

        With NHIFCatDialog

            .DataSource = .MyDataSet
            .NHIFCatID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(NHIFCatDialog)

    End Sub

    Public Sub EditEmpNHIFCat(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        NHIFCatDialog.Close()

        'declare the column that has the primary key, ie column 0
        With NHIFCatDialog

            .DataSource = .MyDataSet
            .NHIFCatID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(NHIFCatDialog)

    End Sub

    Public Sub CloneEmpNHIFCat(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        NHIFCatDialog.Close()

        'declare the column that has the primary key, ie column 0
        With NHIFCatDialog

            .DataSource = .MyDataSet
            .NHIFCatID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(NHIFCatDialog)

    End Sub

    Public Sub PrintEmpNHIFCat(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpNHIFCat(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current NHIF Category?  " & _
        "You cannot undo once deleted.", _
        "Delete NHIF Category", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Call delete transactions
                Dim NHIFCatRow As MainDataSet.NHIFCatRow

                NHIFCatRow = PayrollOptions.MyDataSet.NHIFCat.FindByNHIFCatID(myID)
                NHIFCatRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.NHIFCatTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting NHIF Category: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpNHIFCatList()

        PayrollOptions.NHIFCatTableAdapter.Fill(PayrollOptions.MyDataSet.NHIFCat)

    End Sub

#End Region

#Region "EmpLeave"

    Public Sub AddEmpLeave()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpLeaveDialog.Close()

        With EmpLeaveDialog

            .DataSource = .MyDataSet
            .LeaveID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpLeaveDialog)

    End Sub

    Public Sub EditEmpLeave(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpLeaveDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpLeaveDialog

            .DataSource = .MyDataSet
            .LeaveID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpLeaveDialog)

    End Sub

    Public Sub CloneEmpLeave(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpLeaveDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpLeaveDialog

            .DataSource = .MyDataSet
            .LeaveID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpLeaveDialog)

    End Sub

    Public Sub PrintEmpLeave(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpLeave(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Leave?  " & _
        "You cannot undo once deleted.", _
        "Delete Leave", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Call delete transactions
                Dim EmpLeaveRow As MainDataSet.EmpLeaveRow

                EmpLeaveRow = PayrollOptions.MyDataSet.EmpLeave.FindByEmpLeaveID(myID)
                EmpLeaveRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpLeaveTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Leave: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpLeaveList()

        PayrollOptions.EmpLeaveTableAdapter.Fill(PayrollOptions.MyDataSet.EmpLeave)

    End Sub

#End Region

#Region "EmpBankAccount"


#End Region

#Region "EmpSalary"

    Public Sub AddEmpSalary()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpSalaryDialog.Close()

        With EmpSalaryDialog

            .DataSource = .MyDataSet
            .SalaryID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpSalaryDialog)

    End Sub

    Public Sub EditEmpSalary(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpSalaryDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpSalaryDialog

            .DataSource = .MyDataSet
            .SalaryID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpSalaryDialog)

    End Sub

    Public Sub CloneEmpSalary(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpSalaryDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpSalaryDialog

            .DataSource = .MyDataSet
            .SalaryID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpSalaryDialog)

    End Sub

    Public Sub DeleteEmpSalary(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Salary Details?  " & _
        "You cannot undo once deleted.", _
        "Delete Salary Details", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Call delete transactions
                Dim EmpSalaryRow As MainDataSet.EmpSalaryRow

                EmpSalaryRow = PayrollOptions.MyDataSet.EmpSalary.FindByEmpSalID(myID)
                EmpSalaryRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpSalaryTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Salary Details: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

        Call RefreshEmpSalaryList()

    End Sub

    Public Sub RefreshEmpSalaryList()

        PayrollOptions.EmpSalaryTableAdapter.Fill(PayrollOptions.MyDataSet.EmpSalary)

    End Sub

#End Region

#Region "Dependant"

    Public Sub AddEmpDependant(ByVal MyEID As Integer)

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpDependantDialog.Close()

        With EmpDependantDialog

            .DataSource = .MyDataSet
            .DependantID = 0
            .EmployeeID = MyEID

        End With

        Call OpenChildForm(EmpDependantDialog)

    End Sub

    Public Sub EditEmpDependant(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpDependantDialog.Close()

        With EmpDependantDialog

            .DataSource = .MyDataSet
            .DependantID = myID

        End With

        Call OpenChildForm(EmpDependantDialog)

    End Sub

    Public Sub DeleteEmpDependant(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing

        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Dependant?  " & _
        "You cannot undo once deleted.", _
        "Delete Dependant", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then
            Try
                'Dim LoanID As Integer = EmpLoanList.EmpLoanDataGridView.CurrentRow.Cells(0).Value
                'Call delete transactions
                Dim DependantRow As MainDataSet.EmpDependantRow
                DependantRow = PayrollOptions.MyDataSet.EmpDependant.FindByEmpDependantID(myID)
                DependantRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpDependantTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Dependant: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpDependantList()

        EmpDependantList.EmpDependantTableAdapter.Fill(EmpDependantList.MyDataSet.EmpDependant)
        PayrollOptions.EmpDependantTableAdapter.Fill(PayrollOptions.MyDataSet.EmpDependant)

    End Sub

#End Region

    '#Region "Title"

    '    Public Sub AddTitle()

    '        Call AddMessage()

    '        'close the dialog form to reopen it again
    '        TitleDialog.Close()

    '        With TitleDialog

    '            .DataSource = .MyDataSet
    '            .TitleID = 0

    '        End With

    '        Call OpenChildForm(TitleDialog)

    '    End Sub

    '    Public Sub EditTitle(ByVal myID As Integer)

    '        'if a list exists and a row is selected, start editing
    '        Call EditRecordMessage()

    '        'close the dialog form to reopen it again
    '        TitleDialog.Close()

    '        With TitleDialog

    '            .DataSource = .MyDataSet
    '            .TitleID = myID

    '        End With

    '        Call OpenChildForm(TitleDialog)

    '    End Sub

    '    Public Sub DeleteTitle(ByVal myID As Integer)

    '        'if a list exists and a row is selected, start editing

    '        Call DeleteRecordMessage()

    '        Dim frm As New PayrollOptions

    '        Dim result As DialogResult
    '        result = MessageBox.Show("Are you sure you want to delete the current Title?  " & _
    '        "You cannot undo once deleted.", _
    '        "Delete Title", _
    '        MessageBoxButtons.YesNo, _
    '        MessageBoxIcon.Question, _
    '        MessageBoxDefaultButton.Button2)

    '        If result = DialogResult.Yes Then
    '            Try
    '                'Dim LoanID As Integer = EmpLoanList.EmpLoanDataGridView.CurrentRow.Cells(0).Value
    '                'Call delete transactions
    '                Dim TitleRow As MainDataSet.TitleRow
    '                TitleRow = PayrollOptions.MyDataSet.Title.FindByTitleID(myID)
    '                TitleRow.Delete()
    '                Dim rowsAffected As Integer = 0
    '                rowsAffected = frm.TitleTableAdapter.Update(PayrollOptions.MyDataSet)

    '                If rowsAffected > 0 Then
    '                    Call DeleteSuccessMessage()
    '                Else
    '                    Call ProblemMessage()
    '                End If

    '            Catch ex As Exception

    '                MessageBox.Show("Problem deleting Title: " & ex.Message)

    '            End Try

    '        Else

    '            Call DeleteCancelMessage()

    '        End If

    '    End Sub

    '    Public Sub RefreshTitleList()

    '        TitleList.TitleTableAdapter.Fill(TitleList.MyDataSet.Title)

    '    End Sub

    '#End Region

#Region "Company Info"

    Public Sub AddCompanyInfo()

        Call AddMessage()

        'close the dialog form to reopen it again
        CompanyInfoDialog.Close()

        With CompanyInfoDialog

            .DataSource = .MyDataSet
            .CompanyID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(CompanyInfoDialog)

    End Sub

    Public Sub EditCompanyInfo(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        CompanyInfoDialog.Close()

        'declare the column that has the primary key, ie column 0
        With CompanyInfoDialog

            .DataSource = .MyDataSet
            .CompanyID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(CompanyInfoDialog)

    End Sub

#End Region

#Region "Users"

    'Public Sub AddUser()

    '    Call AddMessage()

    '    'close the dialog form to reopen it again
    '    UserDialog.Close()

    '    With UserDialog

    '        .DataSource = .MyDataSet
    '        .UserID = 0

    '    End With

    '    Call OpenChildForm(UserDialog)

    'End Sub

    'Public Sub EditUser(ByVal myID As Integer)

    '    'if a list exists and a row is selected, start editing
    '    Call EditRecordMessage()

    '    'close the dialog form to reopen it again
    '    UserDialog.Close()

    '    With UserDialog

    '        .DataSource = .MyDataSet
    '        .UserID = myID

    '    End With

    '    Call OpenChildForm(UserDialog)

    'End Sub

    'Public Sub DeleteUser(ByVal myID As Integer)

    '    'if a list exists and a row is selected, start editing

    '    Call DeleteRecordMessage()

    '    Dim frm As New UsersList

    '    Dim result As DialogResult
    '    result = MessageBox.Show("Are you sure you want to delete the current User?  " & _
    '    "You cannot undo once deleted.", _
    '    "Delete User", _
    '    MessageBoxButtons.YesNo, _
    '    MessageBoxIcon.Question, _
    '    MessageBoxDefaultButton.Button2)

    '    If result = DialogResult.Yes Then
    '        Try
    '            'Dim LoanID As Integer = EmpLoanList.EmpLoanDataGridView.CurrentRow.Cells(0).Value
    '            'Call delete transactions
    '            Dim UserRow As MainDataSet.UsersRow
    '            UserRow = UsersList.MyDataSet.Users.FindByUsersID(myID)
    '            UserRow.Delete()
    '            Dim rowsAffected As Integer = 0
    '            rowsAffected = frm.UsersTableAdapter.Update(UsersList.MyDataSet)

    '            If rowsAffected > 0 Then
    '                Call DeleteSuccessMessage()
    '            Else
    '                Call ProblemMessage()
    '            End If

    '        Catch ex As Exception

    '            MessageBox.Show("Problem deleting User: " & ex.Message)

    '        End Try

    '    Else

    '        Call DeleteCancelMessage()

    '    End If

    'End Sub

    'Public Sub RefreshUserList()

    '    UsersList.UsersTableAdapter.Fill(UsersList.MyDataSet.Users)

    'End Sub

#End Region

#Region "Role"

    'Public Sub AddRole()

    '    Call AddMessage()

    '    'close the dialog form to reopen it again
    '    RoleDialog.Close()

    '    With RoleDialog

    '        .DataSource = .MyDataSet
    '        .RoleID = 0

    '    End With

    '    Call OpenChildForm(RoleDialog)

    'End Sub

    'Public Sub EditRole(ByVal myID As Integer)

    '    'if a list exists and a row is selected, start editing
    '    Call EditRecordMessage()

    '    'close the dialog form to reopen it again
    '    RoleDialog.Close()

    '    With RoleDialog

    '        .DataSource = .MyDataSet
    '        .RoleID = myID

    '    End With

    '    Call OpenChildForm(RoleDialog)

    'End Sub

    'Public Sub DeleteRole(ByVal myID As Integer)

    '    'if a list exists and a row is selected, start editing

    '    Call DeleteRecordMessage()

    '    Dim frm As New RoleList

    '    Dim result As DialogResult
    '    result = MessageBox.Show("Are you sure you want to delete the current User-Role?  " & _
    '    "You cannot undo once deleted.", _
    '    "Delete User-Role", _
    '    MessageBoxButtons.YesNo, _
    '    MessageBoxIcon.Question, _
    '    MessageBoxDefaultButton.Button2)

    '    If result = DialogResult.Yes Then

    '        Try
    '            'Dim LoanID As Integer = EmpLoanList.EmpLoanDataGridView.CurrentRow.Cells(0).Value
    '            'Call delete transactions
    '            Dim RoleRow As MainDataSet.UserRoleRow
    '            RoleRow = RoleList.MyDataSet.UserRole.FindByUserRoleID(myID)
    '            RoleRow.Delete()
    '            Dim rowsAffected As Integer = 0
    '            rowsAffected = frm.RoleTableAdapter.Update(RoleList.MyDataSet)

    '            If rowsAffected > 0 Then
    '                Call DeleteSuccessMessage()
    '            Else
    '                Call ProblemMessage()
    '            End If

    '        Catch ex As Exception

    '            MessageBox.Show("Problem deleting Role: " & ex.Message)

    '        End Try

    '    Else

    '        Call DeleteCancelMessage()

    '    End If

    'End Sub

    'Public Sub RefreshRoleList()

    '    RoleList.RoleTableAdapter.Fill(RoleList.MyDataSet.UserRole)

    'End Sub

#End Region

#Region "Terminate"

    Public Sub AddEmpTerminate()

        Call AddMessage()

        'close the dialog form to reopen it again
        EmpTerminateDialog.Close()

        With EmpTerminateDialog

            .DataSource = .MyDataSet
            .TerminateID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpTerminateDialog)

    End Sub

    Public Sub EditEmpTerminate(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        EmpTerminateDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpTerminateDialog

            .DataSource = .MyDataSet
            .TerminateID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(EmpTerminateDialog)

    End Sub

    Public Sub CloneEmpTerminate(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        EmpTerminateDialog.Close()

        'declare the column that has the primary key, ie column 0
        With EmpTerminateDialog

            .DataSource = .MyDataSet
            .TerminateID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EmpTerminateDialog)

    End Sub

    Public Sub PrintEmpTerminate(ByVal myID As Integer)

    End Sub

    Public Sub DeleteEmpTerminate(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions

        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to delete the current Termination Record?  " & _
        "You cannot undo once deleted.", _
        "Delete Termination Record", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try

                'Call delete transactions
                Dim EmpTerminateRow As MainDataSet.EmpTerminateRow

                EmpTerminateRow = PayrollOptions.MyDataSet.EmpTerminate.FindByEmpTerminateID(myID)
                EmpTerminateRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.EmpTerminateTableAdapter.Update(PayrollOptions.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Termination: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

    End Sub

    Public Sub RefreshEmpTerminateList()

        PayrollOptions.EmpTerminateTableAdapter.Fill(PayrollOptions.MyDataSet.EmpTerminate)

    End Sub

#End Region

#Region "Reminder"

    Public Sub AddReminder()

        Call AddMessage()

        'close the dialog form to reopen it again
        remindRetireDialog.Close()

        With remindRetireDialog

            .DataSource = .MyDataSet
            .RetireID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(remindRetireDialog)

    End Sub

    Public Sub EditReminder(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        remindRetireDialog.Close()

        With remindRetireDialog

            .DataSource = .MyDataSet
            .RetireID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(remindRetireDialog)

    End Sub

    Public Sub CloneReminder(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        remindRetireDialog.Close()

        With remindRetireDialog

            .DataSource = .MyDataSet
            .RetireID = myID
            'check cloning checkbox to pass to save button as clone
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(remindRetireDialog)

    End Sub

    Public Sub DeleteReminder(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call DeleteRecordMessage()

        Dim frm As New PayrollOptions
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Reminder?  " & _
        "You cannot undo once deleted.", _
        "Delete Reminder", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = DialogResult.Yes Then

            Try
                'Call delete transactions
                Dim RemindRetireRow As MainDataSet.RemindRetireRow
                RemindRetireRow = RemindRetireList.MyDataSet.RemindRetire.FindByRetireID(myID)
                RemindRetireRow.Delete()
                Dim rowsAffected As Integer = 0
                rowsAffected = frm.RemindRetireTableAdapter.Update(RemindRetireList.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception

                MessageBox.Show("Problem deleting Reminder: " & ex.Message)

            End Try

        Else

            Call DeleteCancelMessage()

        End If

        Call RefreshReminderList()
        Call RefreshOtherReminders()

    End Sub

    Public Sub RefreshReminderList()

        RemindRetireList.RemindRetireTableAdapter.Fill(RemindRetireList.MyDataSet.RemindRetire)
        PayrollOptions.RemindRetireTableAdapter.Fill(PayrollOptions.MyDataSet.RemindRetire)

    End Sub

#End Region

    Public Sub OpenCarListByEmployee(ByVal myID As Integer)

        'this procedure ensures that when the PayslipList form opens,
        'the various table adapters needed by the drop downs are open and
        'also filters out records by the Employee selected in EmployeeList

        EmpCarList.EmployeeBindingSource.Filter = "EmployeeID = " & myID.ToString()
        'show the form
        'EmpCarList.ShowDialog()
        EmpCarDialog.EmployeeBindingSource.Filter = "EmployeeID = " & myID.ToString()
        Call AddEmpCar()
        Call RefreshEmpCarList()

    End Sub

    Public Sub OpenSlipListByEmployee(ByVal EmpID As Integer)

        'this procedure ensures that when the PayslipList form opens,
        'the various table adapters needed by the drop downs are open and
        'also filters out records by the Employee selected in EmployeeList

        'This table adapter should only be loaded if the form is going to
        'open without its dependency table open at the same time
        'PayslipList.EmployeeTableAdapter.Fill(EmployeeList.MainDataSet.Employee)

        'with its records filtered as per selection of the MembersDataGridView

        PaySlipItemsList.Close()

        With PaySlipItemsList

            .DataSource = .MyDataSet
            .EmployeeID = EmpID

        End With

        Call OpenChildForm(PaySlipItemsList)

    End Sub

    Public Sub OpenAdvanceByEmployee(ByVal myID As Integer)

        'this procedure ensures that when the PayslipList form opens,
        'the various table adapters needed by the drop downs are open and
        'also filters out records by the Employee selected in EmployeeList

        'This table adapter should only be loaded if the form is going to
        'open without its dependency table open at the same time
        'PayslipList.EmployeeTableAdapter.Fill(EmployeeList.MainDataSet.Employee)

        'with its records filtered as per selection of the MembersDataGridView
        AdvList.EmployeeBindingSource.Filter = "EmployeeID = " & myID.ToString()
        'EmployeeList.EmployeeDataGridView.CurrentRow.Cells(IDCol).Value

        'show the form
        'AdvList.ShowDialog()

        Call EditAdvance()
        Call RefreshAdvance()

    End Sub

    Public Sub OpenAdvListByEmployee()

        'with its records filtered as per selection of the MembersDataGridView
        AdvList.EmployeeBindingSource.Filter = "EmployeeID = " & EmployeeList.EmployeeDataGridView.CurrentRow.Cells(IDCol).Value

        'show the form
        AdvList.ShowDialog()

    End Sub

    Public Sub RefreshPayslip()

        'refresh the datagrid so you can immediately see the changes made
        PaySlipItemsList.PayslipItemsTableAdapter.Fill(PaySlipItemsList.MyDataSet.PayslipItems)
        PaySlipItemsList.PayslipItemsDataGridView.Refresh()

    End Sub

    Public Sub RefreshEmployee()

        'refresh the datagrid so you can immediately see the changes made
        EmployeeList.EmployeeTableAdapter.Fill(EmployeeList.MyDataSet.Employee)
        EmployeeList.EmployeeDataGridView.Refresh()

    End Sub

    ''' <summary>
    ''' check if there is advance owing
    ''' </summary>
    ''' <param name="advPaid"></param>
    ''' <remarks></remarks>
    Public Sub AdvancePayment(ByVal advPaid As Double)

        Dim frm As New AdvDialog

        With frm
            .Datasource = frm.MyDataSet
            .AdvID = AdvList.AdvancesDataGridView.CurrentRow.Cells(IDCol).Value
            .EmpID = EmployeeList.EmployeeDataGridView.CurrentRow.Cells(IDCol).Value
        End With

        Dim result As DialogResult
        result = frm.ShowDialog

        If result = Windows.Forms.DialogResult.OK Then
            frm.AmountTextBox.Text = 0

        Else

            Call ProblemMessage()

        End If

        frm = Nothing

    End Sub

    ''' <summary>
    ''' if an anniversary exists, show the list to the user
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub OpenAnnDetListByEmployee(ByVal empID As Integer)

        'this call is made from the typed-dataset class
        'opens the existing annivesaries for the particular employee

        AnnDetailsList.EmployeeBindingSource.Filter = "EmployeeID = " & empID.ToString()
        'show the form
        AnnDetailsList.ShowDialog()

    End Sub

    ''' <summary>
    ''' if a payslip is already entered, show the existing payslipS to the user
    ''' </summary>
    ''' <param name="SlipID"></param>
    ''' <remarks></remarks>
    Public Sub ShowPayslipList(ByVal SlipID As Integer)

        Dim frm As New PaySlipItemsList

        With frm

            .PayslipItemsBindingSource.Filter = "SlipID = " & SlipID.ToString()
            .PayslipItemsTableAdapter.Fill(.MyDataSet.PayslipItems)
            .ShowDialog()

        End With

    End Sub

    '#Region "Role"

    '    Public Sub AddRole()

    '        'Display the Payslip form. Set the incomeID to 0. 
    '        'This tells the Payslip form to go into the "new payslip" mode. 
    '        'if incomeID were to be >0, we would be telling Payslip form to go 
    '        'into "edit payslip" mode

    '        Call PRAddMessage()

    '        Dim frm As New RoleDialog

    '        With frm
    '            .RoleID = 0
    '            .DataSource = frm.MyDataSet
    '        End With

    '        Dim result As DialogResult
    '        result = frm.ShowDialog

    '        If result = Windows.Forms.DialogResult.OK Then

    '            Try
    '                Dim rowsAffected As Integer = 0
    '                rowsAffected = frm.RoleTableAdapter.Update(frm.MyDataSet)

    '                If rowsAffected > 0 Then
    '                    Call PRAddSuccessMessage()
    '                Else
    '                    Call PRProblemMessage()
    '                End If

    '            Catch ex As Exception
    '                MessageBox.Show("Problem creating role: " & ex.Message)
    '            End Try

    '        Else
    '            Call PRAddCancelMessage()
    '        End If

    '        frm = Nothing

    '    End Sub

    '    Public Sub EditRole()

    '        If RoleList.RoleDataGridView.Rows.Count <= 0 Then
    '            MessageBox.Show("There is no record selected for editing", "No Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            'StatusLabel.Text = "Editing role ..."
    '        Else

    '            Dim frm As New RoleDialog

    '            With frm
    '                .DataSource = .MyDataSet
    '                .RoleID = RoleList.RoleDataGridView.CurrentRow.Cells(IDCol).Value
    '            End With

    '            Dim result As DialogResult
    '            result = frm.ShowDialog

    '            If result = Windows.Forms.DialogResult.OK Then

    '                Try
    '                    Dim rowsAffected As Integer = 0
    '                    rowsAffected = frm.RoleTableAdapter.Update(frm.MyDataSet)

    '                    If rowsAffected > 0 Then
    '                        'StatusLabel.Text = "Allowance updated successfully."
    '                    Else
    '                        ' StatusLabel.Text = "Problem updating allowance."
    '                    End If

    '                Catch ex As Exception
    '                    MessageBox.Show("Problem updating role: " & ex.Message)
    '                End Try

    '            Else
    '                'StatusLabel.Text = "Edit allowance operation cancelled."
    '            End If

    '            frm = Nothing

    '        End If

    '    End Sub

    '    Public Sub DeleteRole()

    '        If RoleList.RoleDataGridView.Rows.Count <= 0 Then
    '            MessageBox.Show("There is no record selected for deletion", "No Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            'StatusLabel.Text = "Deleting role ..."
    '        Else

    '            'StatusLabel.Text = "Deleting title ..."

    '            Dim result As DialogResult

    '            result = MessageBox.Show("Are you sure you want to delete the current Role?", _
    '                    "Delete Title", _
    '                    MessageBoxButtons.YesNo, _
    '                    MessageBoxIcon.Question, _
    '                    MessageBoxDefaultButton.Button2, _
    '                    MessageBoxOptions.DefaultDesktopOnly, _
    '                    False)

    '            If result = Windows.Forms.DialogResult.Yes Then

    '                Try
    '                    ' Delete record associated with this TitleID
    '                    Dim delRoleID As Integer = RoleList.RoleDataGridView.CurrentRow.Cells(IDCol).Value

    '                    ' Delete the Title
    '                    Dim roleRow As MainDataSet.RoleRow
    '                    roleRow = RoleList.MyDataSet.Role.FindByRoleID(delRoleID)
    '                    roleRow.Delete()

    '                    Dim rowsAffected As Integer = 0
    '                    rowsAffected = RoleList.RoleTableAdapter.Update(RoleList.MyDataSet)

    '                    If rowsAffected > 0 Then
    '                        'StatusLabel.Text = "Allowance deleted successfully."
    '                    Else
    '                        'StatusLabel.Text = "Problem deleting allowance."
    '                    End If

    '                Catch ex As Exception
    '                    MessageBox.Show("Problem deleting Role: " & ex.Message)
    '                End Try

    '            Else
    '                'StatusLabel.Text = "Delete allowance operation cancelled."
    '            End If

    '        End If

    '    End Sub

    '    Public Sub deleteRoles(ByVal empID As Integer)

    '    End Sub

    '    Public Sub printRole()

    '    End Sub

    '    Public Sub refreshRole()

    '        'refresh the datagrid so you can immediately see the changes made
    '        If RoleList.MyDataSet.Role.Count > 0 Then
    '            RoleList.RoleTableAdapter.Fill(RoleList.MyDataSet.Role)
    '        End If

    '    End Sub

    '#End Region


#End Region

#Region "Textbox Validation code"

    ' ''' <summary>
    ' ''' Checks textbox for non-numeric, multiple decimals, decimal >2, -, characters. beeps and corrects
    ' ''' </summary>
    ' ''' <param name="TxtBox"></param>
    ' ''' <remarks></remarks>
    'Public Sub ValidateMe(ByVal TxtBox As TextBox)

    '    Dim X As Integer 'the character supplied

    '    'reformat for decimal
    '    If TxtBox.Text <> "" Then
    '        If TxtBox.Text = "." Then
    '            TxtBox.Text = "0."
    '        End If

    '        'check for decimal'' this code doesnt look right!!!
    '        If Microsoft.VisualBasic.Right(TxtBox.Text, 1) = ".0" Then
    '            System.Console.Beep() '1000, 3000)
    '            TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
    '        End If

    '        'check for repeating decimal
    '        X = 1
    '        Do Until Len(TxtBox.Text) = X
    '            If Mid(TxtBox.Text, X, 1) = "." Then
    '                Exit Do
    '            End If
    '            X = X + 1
    '        Loop

    '        If Len(TxtBox.Text) <> X Then
    '            If Microsoft.VisualBasic.Right(TxtBox.Text, 1) = "." Then
    '                System.Console.Beep() '1000, 3000)
    '                TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
    '            End If
    '        End If

    '        'check for long decimals
    '        X = InStr(TxtBox.Text, ".")
    '        If X < Len(TxtBox.Text) - 2 And X <> 0 Then
    '            'System.Console.Beep() '1000, 3000)
    '            TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
    '        End If

    '        'check for - or / or * or +; user wants calculator?
    '        If InStr(TxtBox.Text, "+") <> 0 _
    '        Or InStr(TxtBox.Text, "-") <> 0 _
    '        Or InStr(TxtBox.Text, "*") <> 0 _
    '        Or InStr(TxtBox.Text, "/") <> 0 _
    '        Then
    '            System.Console.Beep() '1000, 3000)
    '            TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
    '        Else

    '        End If

    '        'check for space
    '        TxtBox.Text = Trim(TxtBox.Text)

    '        'check for numeric
    '        If IsNumeric(TxtBox.Text) = False Then
    '            If TxtBox.Text <> "" Then
    '                'TxtToValidate.BackColor = Color.Red
    '                System.Console.Beep() '1000, 3000)
    '                TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)

    '                If Len(TxtBox.Text) = 0 Then
    '                    TxtBox.Text = 0
    '                End If
    '                'TxtToValidate.BackColor = Color.White
    '            End If
    '        End If

    '    End If

    '    TxtBox.SelectionStart = Len(TxtBox.Text)

    'End Sub

    ' ''' <summary>
    ' ''' Receives TextBox name, picks its value, formats and returns value rounded off to nearest 5 cents
    ' ''' </summary>
    ' ''' <param name="TxtBox"></param>
    ' ''' <remarks></remarks>
    'Public Sub FormatMe(ByVal TxtBox As TextBox)

    '    Try

    '        If TxtBox.Text = "" Then 'if it is null
    '            TxtBox.Text = "0.00"
    '        Else
    '            Dim fig As Decimal = TxtBox.Text 'check if it is multiple zeros, <> 0
    '            If fig = 0 Then
    '                TxtBox.Text = "0.00"
    '            Else 'the textbox has a value which needs to be rounded off to nearest 5 cents
    '                Dim myMod As Decimal = TxtBox.Text Mod 0.05D

    '                If myMod >= 0 AndAlso myMod < 0.025 Then
    '                    fig = System.Math.Round((fig - myMod), 2, MidpointRounding.AwayFromZero)
    '                ElseIf myMod >= 0.025 Then
    '                    fig = System.Math.Round((fig - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
    '                End If

    '                TxtBox.Text = fig.ToString("###,###.00") 'finally format the result

    '            End If
    '        End If

    '    Catch ex As Exception
    '        MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Format Error!")
    '        'Finally
    '        'Return Box.Text 'send the result back to the requesting textbox
    '    End Try

    'End Sub

#End Region

#Region "Forms Layouts"

    ' ''' <summary>
    ' ''' Sets parameters for ChildForm and opens it as child of the MainPanel
    ' ''' </summary>
    ' ''' <param name="ChildForm"></param>
    ' ''' <remarks></remarks>
    'Public Sub OpenChildForm(ByVal ChildForm As Form)
    '    'specify parameters before showing
    '    With ChildForm
    '        ' Make it a child of this MDI form before showing it.
    '        .MdiParent = MDIMain
    '        .TopLevel = False
    '        .WindowState = FormWindowState.Maximized
    '        .ShowInTaskbar = False
    '        .Size = New Size(830, 500)
    '        .FormBorderStyle = Windows.Forms.FormBorderStyle.FixedToolWindow
    '    End With
    '    'add to the containing Panel before showing new form
    '    MDIMain.SplitContainer.Panel2.Controls.Add(ChildForm)

    '    ChildForm.Show()
    '    Call ListForms() 'relist the forms (add to the list of open forms)

    'End Sub

    ' ''' <summary>
    ' ''' Resets the list of open forms shown in the ListBox; Adds/Removes the appropriate forms
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Public Sub ListForms()

    '    'clear listbox before adding new forms
    '    MDIMain.FormsListBox.Items.Clear()

    '    'Relist open forms
    '    For Each ChildForm As Form In MDIMain.SplitContainer.Panel2.Controls
    '        MDIMain.FormsListBox.Items.Add(ChildForm.Text)
    '    Next

    'End Sub

    'Public Sub ListReminder(ByVal RemDesc As String)

    '    'List reminders
    '    MDIMain.ReminderListBox.Items.Add(RemDesc)

    'End Sub

    Public Sub RefreshOtherReminders()

        'Check whether the returns 
        Dim RemID As Integer = 0
        Dim RemDesc As String = ""
        Dim Count As Integer = 0

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        Dim dr As OleDbDataReader

        MainMDI.ReminderListBox.Items.Clear()

        Dim checkRems As New OleDbCommand("SELECT RemindRetire.RetireID, RemindRetire.Description, RemindRetire.DateRemind FROM RemindRetire WHERE RemindRetire.Remind = Yes", con)
        dr = checkRems.ExecuteReader()

        Do While dr.Read()
            Dim RemDate As Date = dr("DateRemind")
            If RemDate = Date.Today() Then
                Count += 1
                RemID = dr("RetireID")
                RemDesc = Count & ". " & dr("Description")
                Call ListReminder(RemDesc)

            End If
        Loop
        dr.Close() 'close the dr
        con.Close() 'Close connection

    End Sub

#End Region

    ''' <summary>
    ''' checks if an anniversary exists for the current employee in the current period
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CheckAnniversary(ByVal empID As Integer, ByVal yearID As Integer, ByVal monthID As Integer, Optional ByVal fDay As Integer = 0, Optional ByVal tDay As Integer = 0)

        'declare the class to use
        Dim annDetCl As New TypedDSClass

        'get an instance of the class
        annDetCl = New TypedDSClass

        'check if the employee has an anniversary, with the parameters
        annDetCl.CheckAnnDetExist(empID, yearID, monthID)

    End Sub

    ''' <summary>
    ''' this has not been used; figuresonlytextbox were used
    ''' </summary>
    ''' <param name="fig"></param>
    ''' <remarks></remarks>
    Public Sub Validation(ByVal fig As String)

        If Not IsNumeric(fig) And fig <> "" Then
            Dim len As Integer = fig.Length - 1
            MessageBox.Show("Please enter only numeric characters", "Error in Figure", MessageBoxButtons.OK, MessageBoxIcon.Hand)

        End If

    End Sub

    '#Region "RecordOperationMessages"

    '    Public Sub AddMessage()

    '        MainMDI.MainStatusLabel.Text = "Creating new record ... "

    '    End Sub

    '    Public Sub AddMultipleMessage()

    '        MainMDI.MainStatusLabel.Text = "Creating new multiple records ... "

    '    End Sub

    '    Public Sub AddSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "New record successfully added"

    '    End Sub

    '    Public Sub AddCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "New record operation canceled."

    '    End Sub

    '    Public Sub EditRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Editing activity ..."

    '    End Sub

    '    Public Sub CloneRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Cloning Record ..."

    '    End Sub

    '    Public Sub EditSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Edit record operation successful."

    '    End Sub

    '    Public Sub EditCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Edit record operation cancelled."

    '    End Sub

    '    Public Sub DeleteRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Deleting record ..."

    '    End Sub

    '    Public Sub DeleteSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Record deleted successfully."

    '    End Sub

    '    Public Sub ActivateRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Activating record ..."

    '    End Sub

    '    Public Sub ActivateSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Record successfully Activated."

    '    End Sub

    '    Public Sub ActivateCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Activate record operation cancelled"

    '    End Sub

    '    Public Sub DeactivateRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Deactivating record ..."

    '    End Sub

    '    Public Sub DeactivateSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Record successfully Deactivated."

    '    End Sub

    '    Public Sub DeactivateCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Deactivate record operation cancelled"

    '    End Sub

    '    Public Sub AppointStaffMessage()

    '        MainMDI.MainStatusLabel.Text = "Appointing Staff ..."

    '    End Sub

    '    Public Sub AppointStaffSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Staff successfully Appointed."

    '    End Sub

    '    Public Sub AppointStaffCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Appoint Staff operation cancelled"

    '    End Sub

    '    Public Sub AppointLecturerMessage()

    '        MainMDI.MainStatusLabel.Text = "Appointing Lecturer ..."

    '    End Sub

    '    Public Sub AppointLecturerSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Lecturer successfully Appointed."

    '    End Sub

    '    Public Sub AppointLecturerCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Appoint Lecturer operation cancelled"

    '    End Sub

    '    Public Sub AdmitRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Admitting student ..."

    '    End Sub

    '    Public Sub AdmitSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Student successfully Admitted."

    '    End Sub

    '    Public Sub AdmitCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Admit Student operation cancelled"

    '    End Sub

    '    Public Sub CloseRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Closing activity ..."

    '    End Sub

    '    Public Sub CloseSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Activity successfully Closed."

    '    End Sub

    '    Public Sub CloseCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Close Activity operation cancelled"

    '    End Sub

    '    Public Sub OpenRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "Opening activity ..."

    '    End Sub

    '    Public Sub OpenSuccessMessage()

    '        MainMDI.MainStatusLabel.Text = "Activity successfully Opened."

    '    End Sub

    '    Public Sub OpenCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Open Activity operation cancelled"

    '    End Sub

    '    Public Sub DeleteCancelMessage()

    '        MainMDI.MainStatusLabel.Text = "Delete record operation cancelled"

    '    End Sub

    '    Public Sub ProblemMessage()

    '        MainMDI.MainStatusLabel.Text = "Problem updating Record."

    '    End Sub

    '    Public Sub NoRecordMessage()

    '        MainMDI.MainStatusLabel.Text = "There is no record selected for this action"

    '    End Sub

    '#End Region


    'Public Sub GetStaff(ByVal UsrID As Integer)

    '    'Check whether the username and password exist

    '    If con.State = ConnectionState.Closed Then
    '        con.Open() 'Open connection
    '    End If

    '    Dim drStaff As OleDb.OleDbDataReader

    '    Dim checkStaff As New OleDbCommand("SELECT Employee.Surname, Employee.FirstName, Employee.Active FROM Employee WHERE Employee.EmployeeID = " & UsrID, con)
    '    drStaff = checkStaff.ExecuteReader()

    '    Do While drStaff.Read()

    '        LoginUserName = drStaff("Surname") & " " & drStaff("FirstName")
    '        LoginUserActiveStatus = drStaff("Active")

    '    Loop
    '    drStaff.Close() 'close the dr
    '    con.Close() 'Close connection

    'End Sub

    Public Sub EmployeeStatus(ByVal MyID As Integer)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        Dim drStaff As OleDbDataReader

        Dim checkStaff As New OleDbCommand("SELECT Employee.Active FROM Employee WHERE Employee.EmployeeID = " & MyID, con)
        drStaff = checkStaff.ExecuteReader()

        Do While drStaff.Read()

            EmpActiveState = drStaff("Active")

        Loop
        drStaff.Close() 'close the dr
        con.Close() 'Close connection

    End Sub

    Public Sub Updator()

    End Sub

    Public Sub Licensing()

        MsgBox("You are good!")

    End Sub

    'Dim wb As Excel.Workbook

    'Public Sub OpenSpreadSheet()

    '    Dim FilePath As String = ""

    '    Dim dialog As New OpenFileDialog
    '    dialog.Filter = "Ms Excel 97 - 2003 Files (*.xls)|*.xls|Ms Excel 2007 Files (*.xlsx)|*.xlsx"
    '    dialog.Title = "Select Microsoft Excel File"
    '    dialog.Multiselect = False
    '    Dim result As DialogResult = dialog.ShowDialog()
    '    If result = Windows.Forms.DialogResult.OK Then
    '        dialog.AddExtension = True
    '        If dialog.CheckFileExists = False Then
    '            FilePath = ""
    '            Call OpenSpreadSheet()
    '        Else
    '            FilePath = dialog.FileName
    '        End If
    '    Else
    '        FilePath = ""
    '        Dim result2 As DialogResult = MessageBox.Show("You did not select a file to import from" & vbCr & _
    '         "The importation will abort" & vbCr & vbCr & _
    '         "Would you like to Select a file to import or Cancel the importation?" & vbCr & _
    '         "Click Yes to Select a file, No to Cancel importation", _
    '         "No File Selected", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
    '        If result2 = DialogResult.Yes Then
    '            FilePath = ""
    '            Call OpenSpreadSheet()
    '        End If
    '    End If

    '    If FilePath <> "" Then
    '        MsgBox("Path : " & FilePath)
    '        Dim ImportArray(99, 59, 59)
    '        wb.Worksheets.Visible = False

    '        Dim sheets = wb.Worksheets
    '        'Dim cLoc As Range
    '        Dim oExcel As Excel.Application = CreateObject("Excel.Application")
    '        Dim oBook As Excel.Workbook = _
    '        oExcel.Workbooks.Open("C:\Users\ThisUser\Documents\Data.xlsx", , True)
    '        oExcel.Visible = False
    '        Dim oSheet As Excel.Worksheet
    '        oSheet = oBook.Worksheets("LookupLists")

    '        ' To find range in excel and send them to combo box(cboName)
    '        'For Each cPart In oSheet.Range("NameRng")
    '        '    With Me.cboName
    '        '        .Items.Add(cPart.Value)
    '        '        '.AddItem(cPart.Value)
    '        '        '.List(.ListCount - 1, 1) = cPart.Offset(0, 1).Value
    '        '    End With
    '        'Next cPart
    '        oBook.Close()

    '        ImportArray(0, 0, 0) = sheets

    '    End If

    'End Sub

End Module
