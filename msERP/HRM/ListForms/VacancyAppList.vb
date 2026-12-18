Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data.OleDb

Public Class VacancyAppList

    Dim dEmpID As Integer

    Dim dPayslipCalc As Integer
    Dim dActive As Integer
    Dim dStatusID As Integer

    Dim CurrYear As Integer = DatePart(DateInterval.Year, Now())
    Dim CurrMonth As Integer = DatePart(DateInterval.Month, Now())

    Private Sub EmployeeList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmployeeList_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.GotFocus

        'Check payslips exists
        Call PayslipExist()

    End Sub

    Private Sub Employee_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'check the license

        'login user

        'Assign index values
        dEmpID = Me.VacancyAppDataGridViewEmployeeID.DisplayIndex
        ' dPayslipCalc = Me.EmployeeDataGridPayslipCalculated.DisplayIndex
        dActive = Me.VacancyAppDataGridViewActive.DisplayIndex
        dStatusID = Me.VacancyAppStatusDataGridViewVacancyAppStatusID.DisplayIndex

        'load the tableadapters
        Me.EmployeeBindingSource.Filter = "VacancyAppStatusID <> 1"
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)
        Me.PayGradesTableAdapter.Fill(Me.MyDataset.PayGrades)
        Me.DesignationsTableAdapter.Fill(Me.MyDataset.Designations)
        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)

        'Check payslips exists
        Call PayslipExist()

        'check PAYE dates
        Call CheckPAYEDates()

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        MainMDI.StatusLabel.ForeColor = Color.Black

        Call AddVacancyAppList()
        Call RefreshVacancyList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        MainMDI.StatusLabel.ForeColor = Color.Black

        If Me.EmployeeDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            ''Call EditVacancyAppList(Me.EmployeeDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshVacancyAppList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        MainMDI.StatusLabel.ForeColor = Color.Black

        If Me.EmployeeDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            ''Call CloneVacancyAppList(Me.EmployeeDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshVacancyAppList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.EmployeeDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim MyID As Integer = Me.EmployeeDataGridView.CurrentRow.Cells(dEmpID).Value

            If MyID = LoginStaffID Then
                MainMDI.StatusLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "System does not allow employees to delete their own Records! Please contact the administrator"
            Else
                MainMDI.StatusLabel.ForeColor = Color.Black
                Call DeleteVacancyAppList(MyID)
                Call RefreshVacancyAppList()

            End If

        End If

    End Sub

    Private Sub EnterPayslipButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterPayslipButton.Click

        CopyPayslip = False
        If Me.EmployeeDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            If Me.EmployeeDataGridView.CurrentRow.Cells(dPayslipCalc).Value = True Then
                MainMDI.StatusLabel.Text = "Payslip is already calculated"
            Else
                MyEmployeeID = 0
                MyEmployeeID = Me.EmployeeDataGridView.CurrentRow.Cells(0).Value
                Call AddPayslipItems()
            End If

        End If

    End Sub

    Private Sub PayslipListButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayslipListButton.Click

        If Me.EmployeeDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            PaySlipItemsList.Close()

            With PaySlipItemsList

                .EmployeeID = Me.EmployeeDataGridView.CurrentRow.Cells(dEmpID).Value
                MyEmployeeID = 0
                MyEmployeeID = Me.EmployeeDataGridView.CurrentRow.Cells(dEmpID).Value

                If Me.EmployeeDataGridView.CurrentRow.Cells(dActive).Value = False Then

                    .AddButton.Enabled = False
                    .EditButton.Enabled = False

                Else

                    .AddButton.Enabled = True
                    .EditButton.Enabled = True

                End If

            End With

            Call OpenChildForm(PaySlipItemsList)

        End If


    End Sub

    Private Sub CheckPAYEDates()

    End Sub

    Public Sub PayslipExist()

        'Select the yearID
        Dim MyYearID As Integer = 0

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        Dim drYr As OleDbDataReader

        Dim checkHRMYr As New OleDbCommand("SELECT PayrollYear.YearID FROM PayrollYear WHERE PayrollYear.PayrollYear = " & CurrYear, con)
        drYr = checkHRMYr.ExecuteReader()

        Do While drYr.Read()
            MyYearID = drYr("YearID")
        Loop
        drYr.Close() 'close the dr
        con.Close() 'Close connection
        'MessageBox.Show("Year ID = " & MyYearID.ToString())

        If MyYearID = 0 Then
            MainMDI.StatusLabel.Text = "HRM Year does not exist! Please contact the administrator."
        Else

            'Declare variables
            Dim rowCount As Integer = Me.EmployeeDataGridView.RowCount
            Dim i As Integer = 0
            Dim Count As Integer = 0

            Try
                'Looping through the employee list
                Do While i < rowCount

                    Dim MyID As Integer = Me.EmployeeDataGridView(dEmpID, i).Value
                    Dim MySlipID As Integer = 0


                    If con.State = ConnectionState.Closed Then
                        con.Open() 'Open connection
                    End If

                    Dim dr As OleDbDataReader

                    Dim checkSlip As New OleDbCommand("SELECT PayslipItems.SlipID FROM PayslipItems WHERE PayslipItems.EmployeeID = " & MyID & "And PayslipItems.MonthID = " & CurrMonth & "And PayslipItems.YearID = " & MyYearID, con)
                    dr = checkSlip.ExecuteReader()

                    Do While dr.Read()
                        MySlipID = dr("SlipID")
                        Count += 1
                    Loop
                    dr.Close() 'close the dr
                    con.Close() 'Close connection


                    If MySlipID > 0 Then
                        Me.EmployeeDataGridView(dPayslipCalc, i).Value = True
                    Else
                        Me.EmployeeDataGridView(dPayslipCalc, i).Value = False
                    End If

                    'Increament Count
                    i += 1

                Loop
                If Count > 0 Then
                    MainMDI.StatusLabel.Text = "Only " & Count & " employee(s) with calculated payslip(s) "
                Else
                    MainMDI.StatusLabel.Text = "No Employees with calculated payslips "
                End If

            Catch ex As Exception
                MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Payslip Check Error!")
                MainMDI.StatusLabel.Text = "Error occurred"
            End Try

        End If

    End Sub

    Private Sub EmployeeDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmployeeDataGridView.CellClick

        If Me.EmployeeDataGridView.CurrentRow.Cells(dActive).Value = False Then

            EnterPayslipButton.Enabled = False

        Else

            EnterPayslipButton.Enabled = True

        End If

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmployeeDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmployeeDataGridView.CellContentClick

    End Sub

    Private Sub EmployeeDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmployeeDataGridView.CellEnter

        If Me.EmployeeDataGridView.CurrentRow.Cells(dActive).Value = False Then

            EnterPayslipButton.Enabled = False

        Else

            EnterPayslipButton.Enabled = True

        End If

        'Short list the pending Applicants
        If Me.EmployeeDataGridView.CurrentRow.Cells(dStatusID).Value = 2 Then
            Me.ShortListButton.Enabled = True
        Else
            Me.ShortListButton.Enabled = False
        End If

        MainMDI.StatusLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmployeeDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmployeeDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub ShortListButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ShortListButton.Click


        If Me.EmployeeDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim myID As Integer = Me.EmployeeDataGridView.CurrentRow.Cells(dEmpID).Value
            Dim myRow As MainDataset.EmployeeRow
            myRow = Me.MyDataset.Employee.FindByEmployeeID(myID)
            If myRow Is Nothing Then
            Else

                myRow.BeginEdit()
                myRow.VacancyAppStatusID = 3
                myRow.EndEdit()
                Me.EmployeeTableAdapter.Update(Me.MyDataset)
                Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

            End If

        End If

    End Sub


    Private Sub PendingRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PendingRadioButton.CheckedChanged

        Me.EmployeeBindingSource.Filter = "VacancyAppStatusID = 2"
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

    End Sub

    Private Sub ShortListedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ShortListedRadioButton.CheckedChanged

        Me.EmployeeBindingSource.Filter = "VacancyAppStatusID = 3"
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

    End Sub

    Private Sub RejectedRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RejectedRadioButton.CheckedChanged

        Me.EmployeeBindingSource.Filter = "VacancyAppStatusID = 4"
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

    End Sub

    Private Sub BothRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BothRadioButton.CheckedChanged

        Me.EmployeeBindingSource.Filter = "VacancyAppStatusID <> 1"
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

    End Sub

End Class