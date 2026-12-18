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
Public Class TransactionApproval

    Dim frmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Dim Journcount As Integer


    Private Sub TransactionApproval_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.Statuslabel.Text = "Ready"

    End Sub

    Private Sub TransactionApproval_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        frmShown = True
        Call GetSerialNo()
    End Sub

    Private Sub TransactionApproval_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True
        If con.State = ConnectionState.Open Then con.Close()
    End Sub

    Private Sub LoadFormsApp()

        'filter the Binding Source
        Me.PIStatusBindingSource.Filter = "StatusID <> 5"
        Me.FinanceStatusBindingSource.Filter = "StatusID <> 5"
        'Fill the table adapter
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Me.SubjectClassListView.FullRowSelect = True
        Me.SubjectClassListView.MultiSelect = False
        Me.SubjectClassListView.Scrollable = True
        Me.SubjectClassListView.View = View.Details
        Me.TotalAmtTextBox.Text = 0
        Call FormatMe(Me.TotalAmtTextBox)

        Call FillTransTypes()
        SingleColumnHeader.Width = SubjectClassListView.Size.Width ' this will be the length of your listview minus the scroll bar
        Dim myIDs As Integer = CInt(Me.TransTextBox.Text)

        Me.TransTypeBindingSource.Sort = "TransType ASC"
        If LoginGroupID = 5 Then
            If myIDs = 3 Or myIDs = 4 Then
                '  If Me.BillsRadioButton.Checked Then
                Call FillBillsGrid(myIDs)
                'Else
                '    Call FillOtherTotals(myIDs)
                'End If
            Else
                Call FillBillsGrid(myIDs)

            End If

        ElseIf LoginGroupID = 6 Then
            ' Me.JournalBindingSource.Filter = "AuthorisedStatusID = 2 And TransTypeID = " & myIDs
            Call FillBillsGrid(myIDs)

        End If

        'Control How the view is made
        Call ControlsCheck()

        Me.FinaceDateTimePicker.Value = Date.Today()
        Me.PIDateTimePicker.Value = Date.Today()
        Me.InvSaleNoComboBox.Enabled = False
        Me.Label1.Enabled = False
        Call GetSerialNo()


    End Sub
    Dim CurrYear As Integer = DatePart(DateInterval.Year, Now())
    Dim CurrMonth As Integer = DatePart(DateInterval.Month, Now())

    Private Sub TransactionApproval_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.TotalAmtTextBox.Text = 0
        Call FormatMe(Me.TotalAmtTextBox)
        'filter the Binding Source
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollYearBindingSource.Filter = ("PayrollYear <= " & CurrYear.ToString())
        Me.PIStatusBindingSource.Filter = "StatusID <> 5"
        Me.FinanceStatusBindingSource.Filter = "StatusID <> 5"
        'Fill the table adapter
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

        'Load the Transaction Type List
        '  LoadTransTypeList()

        'Me.TeacherSubjectListView.Columns(1).Width = 150
        ' Me.SubjectClassListView.View = View.Details 'makes the column run vertically only
        Me.SubjectClassListView.FullRowSelect = True
        Me.SubjectClassListView.MultiSelect = False
        Me.SubjectClassListView.Scrollable = True
        Me.SubjectClassListView.View = View.Details

        Call FillTransTypes()
        SingleColumnHeader.Width = SubjectClassListView.Size.Width ' this will be the length of your listview minus the scroll bar


        Me.TransTypeBindingSource.Sort = "TransType ASC"

        Call LoadFinanceList()
        Call LoadHoUnitList()
        Call LoadInvestigatorList()
        Call LoadOManagerList()

        'Control How the view is made
        Call ControlsCheck()

        Me.FinaceDateTimePicker.Value = Date.Today()
        Me.PIDateTimePicker.Value = Date.Today()
        Me.InvSaleNoComboBox.Enabled = False
        Me.Label1.Enabled = False
        Call GetSerialNo()

        If Not LoginGroupID = 10 Then 'Auditor General
            Me.btnActivities.ReadOnly = True
        Else
            Me.btnActivities.ReadOnly = False
        End If

        If LoginGroupID = 5 Or LoginGroupID = 6 Then
            Me.OKButton.Enabled = True
        Else
            Me.OKButton.Enabled = False

        End If
    End Sub

    Private Sub FillTransTypes()

        Me.SubjectClassListView.Items.Clear()

        Dim r As Integer = 0
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Dim Nam As String = ""
        Dim TTypeID As Integer = 0
        Dim MyAccName As String = ""
        Dim SNo As Integer = 1

        For Each s As MainDataSet.TransTypeRow In Me.MyDataSet.Tables("TransType").Select("TransTypeID > 0", "TransType ASC")

            Dim li As New ListViewItem
            Nam = ""
            MyAccName = ""
            If Not s.IsTransTypeNull Then Nam = s.TransType
            TTypeID = s.TransTypeID

            'Go to the Journal And find the one not yet approved
            'Count
            Dim count As Integer = 0

            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            Dim kdr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT COUNT(*) AS RowsCount FROM Journal WHERE Approved = 0 And isReversed = 0 And TransTypeID = " & TTypeID
            rows.CommandText = str
            rows.Connection = NewCon
            kdr = rows.ExecuteReader()
            Do While kdr.Read()
                count = kdr("RowsCount")
                Exit Do
            Loop
            If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()


            If count > 0 Then MyAccName = SNo & " ." & Nam & " (" & count & ")" Else MyAccName = SNo & " ." & Nam


            li = Me.SubjectClassListView.Items.Add(MyAccName)
            '  li.Tag = "TransTypeID:" & s.TTypeID & "|SubjectClassID:" & s.SubjectClassID
            li.Tag = "TransTypeID:" & s.TransTypeID

            r += 1
            SNo += 1
        Next


    End Sub

#Region "LoadLists"


    Private Sub LoadHoUnitList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim _HOUID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow
        Dim SuppCount As Integer = 0
        Try
            If Me.HoUComboBox.Tag Is DBNull.Value Then Me.HoUComboBox.Tag = 0
            If Me.HoUComboBox.Tag Is Nothing Then Me.HoUComboBox.Tag = 0
            ' _HOUID = Me.HoUComboBox.Tag
            If LoginGroupID = 3 Then _HOUID = LoginEmployeeID Else _HOUID = Me.HoUComboBox.Tag

            Me.HoUComboBox.Items.Clear()
            Me.HoUComboBox.BeginUpdate()

            Dim selIndex As Integer = 0


            For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = 1", "isEmployee DESC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                Dim myName As String = SNam & " " & FNam & " " & MNam

                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)

                SuppCount += 1
                If myRow.EmployeeID = _HOUID Then selIndex = SuppCount

                Me.HoUComboBox.Items.Add(item)

            Next

            Me.HoUComboBox.EndUpdate()

            If _HOUID > 0 Then
                Me.HoUComboBox.SelectedIndex = selIndex - 1
            Else
                Me.HoUComboBox.SelectedIndex = -1
                Me.HoUComboBox.Text = "-Select Clerk-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load HeadOfUnit", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentHoUID() As Integer

        If Me.HoUComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.HoUComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Public Sub LoadOManagerList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim count As Integer = 0
        Dim _OmanagerID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow

        Try
            If Me.OperationsComboBox.Tag Is DBNull.Value Then Me.OperationsComboBox.Tag = 0
            If Me.OperationsComboBox.Tag Is Nothing Then Me.OperationsComboBox.Tag = 0
            If LoginGroupID = 4 Then _OmanagerID = LoginEmployeeID Else _OmanagerID = Me.OperationsComboBox.Tag
            Me.OperationsComboBox.Items.Clear()
            Me.OperationsComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = 1", "isEmployee DESC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                Dim myName As String = SNam & " " & FNam & " " & MNam


                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)
                count += 1

                If myRow.EmployeeID = _OmanagerID Then selIndex = count
                Me.OperationsComboBox.Items.Add(item)

            Next

            Me.OperationsComboBox.EndUpdate()

            If _OmanagerID > 0 Then
                Me.OperationsComboBox.SelectedIndex = selIndex - 1
            Else
                Me.OperationsComboBox.SelectedIndex = -1
                Me.OperationsComboBox.Text = "-Select Assistant Treasurer-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Operations Manager", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Public Function GetCurrentOManagerID() As Integer

        If Me.OperationsComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.OperationsComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadFinanceList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim _FinanceID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow
        Dim SuppCount As Integer = 0
        Try
            If Me.FinanceComboBox.Tag Is DBNull.Value Then Me.FinanceComboBox.Tag = 0
            If Me.FinanceComboBox.Tag Is Nothing Then Me.FinanceComboBox.Tag = 0
            _FinanceID = Me.FinanceComboBox.Tag
            If LoginGroupID = 5 Then _FinanceID = LoginEmployeeID Else _FinanceID = Me.FinanceComboBox.Tag

            Me.FinanceComboBox.Items.Clear()
            Me.FinanceComboBox.BeginUpdate()

            Dim selIndex As Integer = 0


            For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = 1", "isEmployee DESC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                Dim myName As String = SNam & " " & FNam & " " & MNam


                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)

                SuppCount += 1

                If myRow.EmployeeID = _FinanceID Then selIndex = SuppCount

                Me.FinanceComboBox.Items.Add(item)

            Next

            Me.FinanceComboBox.EndUpdate()

            If _FinanceID > 0 Then
                Me.FinanceComboBox.SelectedIndex = selIndex - 1
            Else
                Me.FinanceComboBox.SelectedIndex = -1
                Me.FinanceComboBox.Text = "-Select Church Treasurer-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load FinanceOfficer", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentFinanceID() As Integer

        If Me.FinanceComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.FinanceComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    'Public Sub LoadInvestigatorList()

    '    Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
    '    Dim count As Integer = 0
    '    Dim _InvID As Integer = 0
    '    Dim item As ListItem 'this is a class file
    '    Dim myRow As MainDataSet.EmployeeRow

    '    Try
    '        If Me.PrinInvestigatorComboBox.Tag Is DBNull.Value Then Me.PrinInvestigatorComboBox.Tag = 0
    '        If Me.PrinInvestigatorComboBox.Tag Is Nothing Then Me.PrinInvestigatorComboBox.Tag = 0
    '        If LoginGroupID = 6 Then _InvID = LoginEmployeeID Else _InvID = Me.PrinInvestigatorComboBox.Tag

    '        Me.PrinInvestigatorComboBox.Items.Clear()
    '        Me.PrinInvestigatorComboBox.BeginUpdate()

    '        Dim selIndex As Integer = 0

    '        For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = 1", "isEmployee DESC")

    '            Dim coNam As String = ""
    '            Dim FNam As String = ""
    '            Dim SNam As String = ""
    '            Dim MNam As String = ""
    '            Dim EmpNo As String = ""
    '            If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
    '            If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
    '            If myRow.IsSurnameNull = False Then SNam = myRow.Surname
    '            If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
    '            If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
    '            Dim myName As String = SNam & " " & FNam & " " & MNam

    '            ' Add item to combobox
    '            item = New ListItem(myName, myRow.EmployeeID)
    '            count += 1
    '            If myRow.EmployeeID = _InvID Then selIndex = count

    '            Me.PrinInvestigatorComboBox.Items.Add(item)

    '        Next
    '        Me.PrinInvestigatorComboBox.EndUpdate()

    '        If _InvID > 0 Then
    '            Me.PrinInvestigatorComboBox.SelectedIndex = selIndex - 1
    '        Else

    '            Me.PrinInvestigatorComboBox.SelectedIndex = -1
    '            Me.PrinInvestigatorComboBox.Text = "-Select Principal Investigator-"
    '        End If

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message, "Load Principal Investigator", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '    End Try

    'End Sub

    Public Sub LoadInvestigatorList()
        '  Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

        Dim count As Integer = 0
        Dim _InvID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.UsersRow

        Try
            If Me.PrinInvestigatorComboBox.Tag Is DBNull.Value Then Me.PrinInvestigatorComboBox.Tag = 0
            If Me.PrinInvestigatorComboBox.Tag Is Nothing Then Me.PrinInvestigatorComboBox.Tag = 0
            '  If LoginGroupID = 6 Then _InvID = LoginEmployeeID Else _InvID = Me.PrinInvestigatorComboBox.Tag
            If LoginGroupID = 6 Then _InvID = LoginStaffID Else _InvID = Me.PrinInvestigatorComboBox.Tag

            Me.PrinInvestigatorComboBox.Items.Clear()
            Me.PrinInvestigatorComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            '   For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = True", "isEmployee DESC")
            For Each myRow In Me.MyDataSet.Tables("Users").Select("UsersID > 0", "FirstName ASC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                '   If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                '   If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                '   If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                Dim myName As String = SNam & " " & FNam & " " & MNam

                ' Add item to combobox
                item = New ListItem(myName, myRow.UsersID)
                count += 1
                If myRow.UsersID = _InvID Then selIndex = count

                Me.PrinInvestigatorComboBox.Items.Add(item)

            Next
            Me.PrinInvestigatorComboBox.EndUpdate()

            If _InvID > 0 Then
                Me.PrinInvestigatorComboBox.SelectedIndex = selIndex - 1
            Else

                Me.PrinInvestigatorComboBox.SelectedIndex = -1
                Me.PrinInvestigatorComboBox.Text = "-Select Pastor / Board-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Principal Investigator", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Public Function GetCurrentPInvestigatiorID() As Integer

        If Me.PrinInvestigatorComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.PrinInvestigatorComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


#End Region

    Private Sub ControlsCheck()

        Select Case LoginGroupID

            Case 5 'Finance

                If Me.PrinInvestApprovalComboBox.SelectedValue <> 2 Then

                    Me.FinanceApprovalComboBox.Enabled = True
                    Me.FinanceComboBox.Enabled = False
                    Me.FinanceLabel.Enabled = True
                    Me.FinanceRichTextBox.Enabled = True
                    Me.FinaceDateTimePicker.Enabled = True

                    Me.PILabel.Enabled = False
                    Me.PrinInvestigatorComboBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PIDateTimePicker.Enabled = False

                Else
                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceComboBox.Enabled = False
                    Me.FinanceLabel.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinaceDateTimePicker.Enabled = False

                    Me.PILabel.Enabled = False
                    Me.PrinInvestigatorComboBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PIDateTimePicker.Enabled = False

                End If


            Case 6 'Principal Investigator

                If Me.FinanceApprovalComboBox.SelectedValue = 2 Then
                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceComboBox.Enabled = False
                    Me.FinanceLabel.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinaceDateTimePicker.Enabled = False

                    Me.PILabel.Enabled = True
                    Me.PrinInvestigatorComboBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = True
                    Me.PrinInvestRichTextBox.Enabled = True
                    Me.PIDateTimePicker.Enabled = True

                Else
                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceComboBox.Enabled = False
                    Me.FinanceLabel.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinaceDateTimePicker.Enabled = False

                    Me.PILabel.Enabled = False
                    Me.PrinInvestigatorComboBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PIDateTimePicker.Enabled = False

                End If

            Case Else

                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False

                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False
                Me.PIDateTimePicker.Enabled = False

                Me.OKButton.Enabled = False
        End Select

    End Sub

    Private Sub GetSerialNo()

        Dim i As Integer = 0
        Dim count As Integer = 0
        Dim TTYpeID As Integer = 0

        Dim rws As Integer = Me.JournalDataGridView.RowCount
        Do While i < rws
            count += 1
            Me.JournalDataGridView(Me.dgvSerial.DisplayIndex, i).Value = count
            TTYpeID = Me.JournalDataGridView(Me.dgridTransTypeID.DisplayIndex, i).Value

            If Me.JournalDataGridView(Me.dgvApproved.DisplayIndex, i).Value = True Then
                Me.JournalDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.Bisque

                If TTYpeID = 4 Then
                    Me.JournalDataGridView.Rows(i).ReadOnly = False
                    Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, i).ReadOnly = False
                    Me.OKButton.Enabled = True

                Else
                    Me.JournalDataGridView.Rows(i).ReadOnly = True
                    Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, i).ReadOnly = True
                    Me.OKButton.Enabled = False

                End If
            Else
                Me.JournalDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.WhiteSmoke
                Me.JournalDataGridView.Rows(i).ReadOnly = False
                Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, i).ReadOnly = False
                If LoginGroupID = 5 Or LoginGroupID = 6 Then Me.OKButton.Enabled = True Else Me.OKButton.Enabled = False

            End If


            i += 1
        Loop
    End Sub


    'Private Sub FillOtherTotals(ByVal TTypeID As Integer)

    '    Dim STotal1 As Double = 0.0
    '    Dim FringeTotal1 As Double = 0.0
    '    Dim STotal2 As Double = 0.0
    '    Dim FringeTotal2 As Double = 0.0
    '    Dim STotal3 As Double = 0.0
    '    Dim FringeTotal3 As Double = 0.0
    '    Dim STotal4 As Double = 0.0
    '    Dim FringeTotal4 As Double = 0.0
    '    Dim STotal5 As Double = 0.0
    '    Dim FringeTotal5 As Double = 0.0
    '    Dim STotal6 As Double = 0.0
    '    Dim FringeTotal6 As Double = 0.0
    '    Dim STotal7 As Double = 0.0
    '    Dim FringeTotal7 As Double = 0.0
    '    Dim STotal8 As Double = 0.0
    '    Dim FringeTotal8 As Double = 0.0
    '    Dim STotal9 As Double = 0.0
    '    Dim FringeTotal9 As Double = 0.0
    '    Dim STotal10 As Double = 0.0
    '    Dim FringeTotal10 As Double = 0.0
    '    Dim STotal11 As Double = 0.0
    '    Dim FringeTotal11 As Double = 0.0
    '    Dim STotal12 As Double = 0.0
    '    Dim FringeTotal12 As Double = 0.0

    '    'Get the month Stated
    '    Dim myStr As String = ""
    '    Dim statusStr As String = ""
    '    Dim MyEndFilter As String = ""
    '    Dim m As Integer = 1
    '    Dim NoOfLoops As Integer = 12
    '    Dim bLineLoops As Integer = 2
    '    Dim b As Integer = 1

    '    Dim myStartDate As Date = Date.Today()
    '    Dim myEndDate As Date = Date.Today()
    '    If Not IsNumeric(Me.YearIDComboBox.Text) Then Me.YearIDComboBox.Text = CurrYear
    '    Dim Yr As Integer = CInt(YearIDComboBox.Text)
    '    Dim YrID As Integer = Me.YearIDComboBox.SelectedValue

    '    Dim Mnth As Integer = 0
    '    Dim LastDay As Integer = 0
    '    Dim ProjectID As Integer = 110

    '    If Me.MonthIDComboBox.SelectedIndex = 0 Then
    '        Mnth = 0
    '    Else
    '        Mnth = GetCurrentMonthID()
    '    End If
    '    If Me.JournalDataGridView.RowCount > 0 Then Me.JournalDataGridView.Rows.Clear()
    '    Me.JournalDataGridView.Rows.Clear()
    '    Me.JournalDataGridView.AllowUserToAddRows = True
    '    Dim Totals As Double = 0.0

    '    If Mnth = 0 Then 'We want to get The Amounts for all the balances of Salaries/Frinde for all the 12 months
    '        Exit Sub
    '        Do While m < NoOfLoops
    '            Select Case m
    '                Case 1

    '                Case 2

    '                Case 3

    '                Case 4

    '                Case 5

    '                Case 6

    '                Case 7

    '                Case 8

    '                Case 9

    '                Case 10

    '                Case 11

    '                Case 12

    '            End Select

    '            LastDay = LastDayOfTheMonth(Yr, m)
    '            myStartDate = DateSerial(Yr, m, 1)
    '            myEndDate = DateSerial(Yr, m, LastDay)
    '            'Get the January Salaries And Fringes for the month and add to the grid

    '            Do While b < bLineLoops

    '                b += 1
    '            Loop

    '            Me.JournalDataGridView.Rows.Add()
    '            Dim newRw As Integer = Me.JournalDataGridView.NewRowIndex - 1
    '            Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = 0
    '            Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = ProjectID

    '            m += 1
    '        Loop

    '        Me.JournalDataGridView.AllowUserToAddRows = False

    '    Else 'Just one Month
    '        LastDay = LastDayOfTheMonth(Yr, Mnth)
    '        myStartDate = DateSerial(Yr, Mnth, 1)
    '        myEndDate = DateSerial(Yr, Mnth, LastDay)
    '        'Get Slaries And Fringes
    '        statusStr = " And DateDue >= '" & myStartDate & "' And DateDue <= '" & myEndDate & "'"
    '        'Loop only when the respective month has slips
    '        If TTypeID = 3 Then 'Bills Paid
    '            'Check if there is any Bills Pid for the selected month
    '            MyEndFilter = "Approved = 0 And SlipID > 999999 And TransTypeID = " & TTypeID & " And GrantID = " & 0 & statusStr
    '            Dim TotalPaidSalarys As Double = GetBudgetLineTotals(MyEndFilter)
    '            MyEndFilter = "Approved = 0 And SlipID > 999999 And TransTypeID = " & TTypeID & " And GrantID = " & 0 & statusStr
    '            Dim TotalPaidFringe As Double = GetBudgetLineTotals(MyEndFilter)
    '            MyEndFilter = "Approved = 0 And SlipID > 999999 And TransTypeID = " & TTypeID & " And GrantID = " & 0 & statusStr
    '            Dim TotalPaidGratuity As Double = GetBudgetLineTotals(MyEndFilter)

    '            If TotalPaidFringe > 0 And TotalPaidSalarys > 0 Then 'Only Paid and UnApproved Bills

    '                Do While b < 4
    '                    Me.JournalDataGridView.Rows.Add()
    '                    Dim newRw As Integer = Me.JournalDataGridView.NewRowIndex - 1
    '                    If b = 1 Then
    '                        MyEndFilter = "Approved = 0 And SlipID > 999999 And TransTypeID = " & TTypeID & " And GrantID = " & 8 & statusStr
    '                        Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = GetBudgetLineTotals(MyEndFilter)
    '                        Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = 8 'Salaries
    '                        Me.JournalDataGridView(Me.dgvMemo.DisplayIndex, newRw).Value = "Salaries/Wages Payments for " & Me.MonthIDComboBox.Text & " " & Me.YearIDComboBox.Text

    '                    ElseIf b = 2 Then

    '                        MyEndFilter = "Approved = 0 And SlipID > 999999 And TransTypeID = " & TTypeID & " And GrantID = " & 10 & statusStr
    '                        Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = GetBudgetLineTotals(MyEndFilter)
    '                        Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = 10 'Fringes
    '                        Me.JournalDataGridView(Me.dgvMemo.DisplayIndex, newRw).Value = "Fringe Benefits Payments for " & Me.MonthIDComboBox.Text & " " & Me.YearIDComboBox.Text

    '                    Else 'Gratuity
    '                        MyEndFilter = "Approved = 0 And SlipID > 999999 And TransTypeID = " & TTypeID & " And GrantID = " & 9 & statusStr
    '                        Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = GetBudgetLineTotals(MyEndFilter)
    '                        Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = 9 'Salaries
    '                        Me.JournalDataGridView(Me.dgvMemo.DisplayIndex, newRw).Value = "Gratuity Payments for " & Me.MonthIDComboBox.Text & " " & Me.YearIDComboBox.Text
    '                    End If

    '                    Me.JournalDataGridView(Me.dgridTransTypeID.DisplayIndex, newRw).Value = TTypeID
    '                    Me.JournalDataGridView(Me.dgridStaffID.DisplayIndex, newRw).Value = 1027
    '                    Me.JournalDataGridView(Me.dgridJournalDated.DisplayIndex, newRw).Value = myEndDate
    '                    Me.JournalDataGridView(Me.dgridName.DisplayIndex, newRw).Value = "Employees"
    '                    Me.JournalDataGridView(Me.JournalDataGridTableID.DisplayIndex, newRw).Value = 2
    '                    Me.JournalDataGridView(Me.btnActivities.DisplayIndex, newRw).Value = "Comments"

    '                    Totals += Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value
    '                    b += 1
    '                Loop
    '            End If

    '        Else 'BILLS RECEIVED

    '            Dim SlipDone As Boolean = isSlipDone(Mnth, YrID)
    '            MyEndFilter = "SlipID > 0 And Approved = 0 And TransTypeID = " & TTypeID & statusStr
    '            Dim isApproed As Boolean = isSlipApproved(MyEndFilter)

    '            'Check if the month had been approved Before 
    '            If SlipDone = True And isApproed = True Then
    '                Do While b < 4

    '                    Me.JournalDataGridView.Rows.Add()
    '                    Dim newRw As Integer = Me.JournalDataGridView.NewRowIndex - 1
    '                    If b = 1 Then
    '                        MyEndFilter = "SlipID > 0 And TransTypeID = " & TTypeID & " And GrantID = " & 8 & statusStr
    '                        Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = GetBudgetLineTotals(MyEndFilter)
    '                        Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = 8 'Salaries
    '                        Me.JournalDataGridView(Me.dgvMemo.DisplayIndex, newRw).Value = "Salaries/Wages Bills for " & Me.MonthIDComboBox.Text & " " & Me.YearIDComboBox.Text

    '                    ElseIf b = 2 Then
    '                        MyEndFilter = "SlipID > 0 And TransTypeID = " & TTypeID & " And GrantID = " & 10 & statusStr
    '                        Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = GetBudgetLineTotals(MyEndFilter)
    '                        Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = 10 'Fringes
    '                        Me.JournalDataGridView(Me.dgvMemo.DisplayIndex, newRw).Value = "Fringe Benefits Bills for " & Me.MonthIDComboBox.Text & " " & Me.YearIDComboBox.Text

    '                    Else
    '                        MyEndFilter = "SlipID > 0 And TransTypeID = " & TTypeID & " And GrantID = " & 9 & statusStr
    '                        Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = GetBudgetLineTotals(MyEndFilter)
    '                        Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = 9 'Fringes
    '                        Me.JournalDataGridView(Me.dgvMemo.DisplayIndex, newRw).Value = "Gratuity Bills for " & Me.MonthIDComboBox.Text & " " & Me.YearIDComboBox.Text

    '                    End If

    '                    Me.JournalDataGridView(Me.dgridTransTypeID.DisplayIndex, newRw).Value = TTypeID
    '                    Me.JournalDataGridView(Me.dgridStaffID.DisplayIndex, newRw).Value = 2025
    '                    Me.JournalDataGridView(Me.dgridJournalDated.DisplayIndex, newRw).Value = myEndDate
    '                    Me.JournalDataGridView(Me.dgridName.DisplayIndex, newRw).Value = "Employees"
    '                    Me.JournalDataGridView(Me.JournalDataGridTableID.DisplayIndex, newRw).Value = 2
    '                    Me.JournalDataGridView(Me.btnActivities.DisplayIndex, newRw).Value = "Auditor Comments"

    '                    Totals += Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value

    '                    b += 1
    '                Loop
    '            End If
    '        End If

    '    End If

    '    Me.TotalAmtTextBox.Text = Totals
    '    Call FormatMe(Me.TotalAmtTextBox)

    '    Me.JournalDataGridView.AllowUserToAddRows = False

    '    'Fill the Grid With the Totals

    '    Me.FinaceDateTimePicker.Value = Date.Today()
    '    Me.PIDateTimePicker.Value = Date.Today()
    '    Me.FinanceApprovalComboBox.SelectedIndex = 0
    '    Me.PrinInvestApprovalComboBox.SelectedValue = 1
    '    Me.InvSaleNoComboBox.Enabled = True
    '    Me.Label1.Enabled = True
    '    Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
    '    Call LoadFinanceList()
    '    Call LoadInvestigatorList()
    '    Call ControlsCheck()

    '    Call GetSerialNo()
    '    '  Call Naming()

    'End Sub

    Private Function GetBudgetLineTotals(ByVal myFilter As String) As Double

        Dim rtnVal As Double = 0.0
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader = Nothing

        Try
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT TotalAmt FROM Journal WHERE " & myFilter
            rows.CommandText = str
            rows.Connection = NewCon
            dr = rows.ExecuteReader()
            Do While dr.Read()
                If Not dr("TotalAmt") Is DBNull.Value Then rtnVal += dr("TotalAmt")
            Loop

        Catch ex As Exception
            MessageBox.Show("Unable to Sum ! " & ex.Message, "Totals")
        End Try

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return rtnVal

    End Function


    Private Sub MarkAllCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MarkAllCheckBox.CheckedChanged

        If Me.JournalDataGridView.RowCount = 0 Then
            MainMDI.StatusLabel.Text = "No Transactions to approve!"
            Me.MarkAllCheckBox.Checked = False
        Else

            Dim rws As Integer = Me.JournalDataGridView.RowCount
            Dim j As Integer = 0
            Do While j < rws
                Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, j).Value = True

                If Me.MarkAllCheckBox.Checked = True Then
                    Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, j).Value = True
                Else
                    Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, j).Value = False
                End If

                j += 1

            Loop

        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click


        If TransReadyToApprove() = False Then
            ' System.Console.Beep()
            '  MainMDI.StatusLabel.Text = "No Transactions Selected to Approve"
        Else
            Dim result As DialogResult
            Dim MyDisplayText As String = "Approve"
            Dim MySel As Integer = Me.FinanceApprovalComboBox.SelectedIndex
            Dim MyTitles As String = "Approval"
            Select Case MySel
                Case 0 'Pending
                    MyDisplayText = "Put on Hold the"
                    MyTitles = "Pending"
                Case 1 ' Approved
                    MyDisplayText = "Approve the"
                    MyTitles = "Approval"

                Case 2 'rejected
                    MyDisplayText = "Reject the"
                    MyTitles = "Rejection"
                Case 3 'Auditor
                    MyDisplayText = "Reject the"
                    MyTitles = "Rejection"

            End Select

            result = MessageBox.Show("Are you sure you want to " & MyDisplayText & " selected Transactions?  " & vbCrLf & _
                                    "You cannot undo this process!", _
                                    "Transaction " & MyTitles, MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = Windows.Forms.DialogResult.Yes Then

                Dim rws As Integer = Me.JournalDataGridView.RowCount
                Dim j As Integer = 0

                'Added Fields
                Dim HoUStatusID As Integer = 1
                Dim OpStatusID As Integer = 1
                Dim FinStatusID As Integer = Me.FinanceApprovalComboBox.SelectedValue
                Dim PIStatusID As Integer = Me.PrinInvestApprovalComboBox.SelectedValue


                Dim HoUID As Integer = 0
                Dim OpID As Integer = 0
                Dim FinanceID As Integer = GetCurrentFinanceID()
                Dim PIID As Integer = GetCurrentPInvestigatiorID()

                Dim HDated As Date = Date.Today()
                Dim ODated As Date = Date.Today()
                Dim FDated As Date = Date.Today()
                Dim PIDated As Date = Date.Today()

                Dim HNotes As String = ""
                Dim ONotes As String = ""
                Dim FNotes As String = Me.FinanceRichTextBox.Text
                Dim PINotes As String = Me.PrinInvestRichTextBox.Text

                Dim Approved As Boolean = False
                Dim myTransTypeID As Integer = GetCurrentTransTypeID()

                ' Dim myTransTypeIDs As Integer = CInt(Me.TransTextBox.Text)
                Dim myTransTypeIDs As Integer = 0
                Dim AuditorComments As String = ""

                'TODO
                'Add the code that checks the CoInfo that reuires the PI also
                'Set Defaults
                '  If CoIsFinance = True Then 'Finance does allapproval
                If LoginGroupID = 5 Then 'Finance
                    ' PIStatusID = 1
                    ' PIID = 104
                    '  PINotes = FNotes
                ElseIf LoginGroupID = 6 Then 'PI
                    PIStatusID = PIStatusID
                    PIID = GetCurrentPInvestigatiorID()
                    PINotes = PINotes

                End If

                Try
                    MainMDI.StatusLabel.Text = "Please wait!! This may take sometime to complete!!..."
                    Cursor = Cursors.WaitCursor
                    Dim NewCon As New OleDbConnection(GetConString)
                    If NewCon.State = ConnectionState.Closed Then NewCon.Open()


                    Do While j < rws
                        If Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, j).Value = True Then

                            Dim myID As Integer = Me.JournalDataGridView(Me.dgridJournalID.DisplayIndex, j).Value

                            If FinStatusID = 2 And PIStatusID = 2 Then Approved = 1 Else Approved = 0

                            Dim krows As New OleDbCommand
                            Dim kStr As String = "UPDATE Journal SET CheckedStatusID = " & 1 & _
                                 ", CheckedByID = " & LoginStaffID & _
                                 ", CheckedNote = '" & FNotes & _
                                 "', CheckedDate = '" & Date.Today() & _
                                "', ApprovedStatusID = " & 1 & _
                                 ", ApprovedByID = " & LoginStaffID & _
                                 ", ApprovedNote = '" & FNotes & _
                                 "', [ApprovedDate] = '" & Date.Today() & _
                                "', [AuthorisedStatusID] = " & FinStatusID & _
                                 ", [AuthorisedByID] = " & FinanceID & _
                                 ", [AuthorisedNote] = '" & FNotes & _
                                 "', AuthorisedDate = '" & FDated & _
                                "', ClearedStatusID = " & PIStatusID & _
                                ", ClearedByID = " & PIID & _
                                 ", ClearedNote = '" & PINotes & _
                                 "', ClearedDate = '" & PIDated & _
                                 "', LastUpdated = '" & Date.Now() & _
                                 "' WHERE (JournalID = " & myID & ")"

                            krows.CommandText = kStr
                            krows.Connection = NewCon
                            krows.ExecuteNonQuery()

                            '  If Approved = True Then
                            Dim NewCon1 As New OleDbConnection(GetConString)
                            If NewCon1.State = ConnectionState.Closed Then NewCon1.Open()
                            Dim SqlApproved As Int16 = Approved
                            Dim Jrows As New OleDbCommand
                            Dim Jstr As String = "UPDATE Journal SET Approved = " & SqlApproved & " WHERE (JournalID = " & myID & ")"
                            Jrows.CommandText = Jstr
                            Jrows.Connection = NewCon1
                            Jrows.ExecuteNonQuery()
                            If NewCon1.State = ConnectionState.Open Then NewCon1.Close()

                            'Go to the ActPosting Table with the JournalID
                            'All the Records
                            Dim NewCons As New OleDbConnection(GetConString)
                            If NewCons.State = ConnectionState.Closed Then NewCons.Open()
                            Dim AcProws As New OleDbCommand
                            Dim AcPstr As String = "UPDATE ActPosting SET Approved = " & SqlApproved & " WHERE (JournalID = " & myID & ")"
                            AcProws.CommandText = AcPstr
                            AcProws.Connection = NewCons
                            AcProws.ExecuteNonQuery()
                            If NewCons.State = ConnectionState.Open Then NewCons.Close()

                        End If

                        j += 1

                    Loop
                    If NewCon.State = ConnectionState.Open Then NewCon.Close()
                    MainMDI.StatusLabel.Text = "Transactions Successfully Approved"


                    Dim rslt As DialogResult
                    rslt = MessageBox.Show("Transactions Successfully Updated. Do you want to Approve another Transaction? ", "Transaction Approval Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If rslt = Windows.Forms.DialogResult.No Then
                        Me.Close()
                    Else

                        Call LoadFormsApp()
                        Call GetSerialNo()
                        Call Naming()
                    End If

                    'Me.Close()

                Catch ex As Exception
                    MessageBox.Show("Error occurred while Approving the selected Transactions!  " & vbCrLf & _
                                    ex.ToString(), "Transaction Approval")
                    MainMDI.StatusLabel.Text = "Transaction Approval Failed!"
                End Try
                Cursor = Cursors.Default

            End If

        End If

    End Sub

    Private Function TransReadyToApprove() As Boolean
        TransReadyToApprove = False
        Dim TTypeID As Integer = GetCurrentTransTypeID()

        Dim count As Integer = 0
        Dim rws As Integer = Me.JournalDataGridView.RowCount
        Dim j As Integer = 0
        Do While j < rws
            If Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, j).Value = True Then
                count += 1
            End If
            j += 1
        Loop

        If count > 0 Then
            TransReadyToApprove = True
        End If

        If rws = 0 Then
            TransReadyToApprove = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Transactions Selected for Approval"
            Return TransReadyToApprove
            Exit Function
        End If

        If Me.FinanceComboBox.Enabled And Me.FinanceComboBox.SelectedIndex = -1 Then
            TransReadyToApprove = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Finance Manager Selected"
            Return TransReadyToApprove
            Exit Function
        End If

        'If Me.PayrollRadioButton.Checked Then 'Payroll bills
        '    If Me.FinanceComboBox.Enabled And Me.MonthIDComboBox.SelectedIndex <= 0 Then
        '        TransReadyToApprove = False
        '        System.Console.Beep()
        '        MainMDI.StatusLabel.Text = "Select the Payroll Month"
        '        Return TransReadyToApprove
        '        Exit Function
        '    End If


        'End If


        If LoginGroupID = 6 Then
            If Me.PrinInvestigatorComboBox.Enabled And Me.PrinInvestigatorComboBox.SelectedIndex = -1 Then
                TransReadyToApprove = False
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Principal Investigator Selected"
                Return TransReadyToApprove
                Exit Function
            End If
        End If

        j = 0

        Do While j < rws
            If Me.JournalDataGridView(Me.dgridApprove.DisplayIndex, j).Value = True Then
                If Me.JournalDataGridView(Me.dgvApproved.DisplayIndex, j).Value = True Then
                    TTypeID = Me.JournalDataGridView(Me.dgridTransTypeID.DisplayIndex, j).Value
                    If Not TTypeID = 4 Then
                        TransReadyToApprove = False
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "The Selected Transaction had been approved"
                        Return TransReadyToApprove
                        Exit Function
                    End If

                End If

            End If
            j += 1
        Loop

        If Me.FinanceApprovalComboBox.Enabled = False And Me.PrinInvestApprovalComboBox.Enabled = False Then
            TransReadyToApprove = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Consult the Finance Department for this Approval"
            Return TransReadyToApprove
            Exit Function

        End If
        Return TransReadyToApprove

    End Function

    'Loads the Transaction list
    Private Sub LoadTransTypeList()

        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)

        Dim item As ListItem 'this is a class file

        Dim myRow As mainDataSet.TransTypeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
            Me.TransTypeBindingSource.Sort = "TransType ASC"

            Me.TransTypeComboBox.Items.Clear()
            Me.TransTypeComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            ' Me.TransTypeComboBox.Items.Add("All")

            Dim Nam As String = ""
            Dim TTypeID As Integer = 0
            Dim MyAccName As String = ""
            For Each myRow In Me.MyDataSet.Tables("TransType").Select("TransTypeID > 0 And TransTypeID <> 20", "TransType ASC")
                Nam = ""
                MyAccName = ""
                If Not myRow.IsTransTypeNull Then Nam = myRow.TransType
                TTypeID = myRow.TransTypeID

                'Go to the Journal And find the one not yet approved
                'Count
                Dim count As Integer = 0
                Dim NewCon As New OleDbConnection(GetConString)
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()
                Dim kdr As OleDbDataReader
                Dim rows As New OleDbCommand
                Dim str As String = "SELECT COUNT(*) AS RowsCount FROM Journal WHERE Approved = 0 And TransTypeID = " & TTypeID
                rows.CommandText = str
                rows.Connection = NewCon
                kdr = rows.ExecuteReader()
                Do While kdr.Read()
                    count = kdr("RowsCount")
                    Exit Do
                Loop
                If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
                If NewCon.State = ConnectionState.Open Then NewCon.Close()

                If count > 0 Then MyAccName = Nam & " (" & count & ")" Else MyAccName = Nam

                Me.SubjectClassListView.Items.Add(MyAccName, myRow.TransTypeID)

                item = New ListItem(MyAccName, myRow.TransTypeID)
                Me.TransTypeComboBox.Items.Add(item)

            Next

            Me.TransTypeComboBox.EndUpdate()
            Me.TransTypeComboBox.SelectedIndex = -1
            Me.TransTypeComboBox.Text = "-Select TransType-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Transaction Types", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    Private Function GetCurrentTransTypeID() As Integer

        If Me.TransTypeComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.TransTypeComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function
    Private Sub LoadJournalList()

        Dim item As ListItem 'this is a class file

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyCustID As Integer = GetCurrentTransTypeID()

            Me.InvSaleNoComboBox.Items.Clear()
            Me.InvSaleNoComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim myJNo As String = ""
            Dim myMemo As String = ""
            Dim myJID As Integer = 0

            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            Dim dr As OleDbDataReader = Nothing
            Dim myRows As New OleDbCommand
            Dim Query As String = ""

            Query = "SELECT JournalID, JournalNo, Memo FROM Journal WHERE Approved = 0 And TransTypeID = " & MyCustID
            myRows.CommandText = Query
            myRows.Connection = NewCon
            dr = myRows.ExecuteReader()

            If Not dr Is Nothing Then
                If Not dr.IsClosed Then

                    Do While dr.Read()
                        myMemo = ""
                        myJNo = ""
                        If Not dr("JournalID") Is DBNull.Value Then myJID = dr("JournalID")
                        If Not dr("JournalNo") Is DBNull.Value Then myJNo = dr("JournalNo")
                        If Not dr("Memo") Is DBNull.Value Then myMemo = dr("Memo")
                        item = New ListItem(myJNo & " - " & myMemo, myJID)
                        Journcount += 1
                        Me.InvSaleNoComboBox.Items.Add(item)
                    Loop

                    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                    If NewCon.State = ConnectionState.Open Then NewCon.Close()

                End If

            End If

            Me.InvSaleNoComboBox.EndUpdate()

            Me.InvSaleNoComboBox.SelectedIndex = -1
            Me.InvSaleNoComboBox.Text = "-Select Transaction/JNo.-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, " Load Journals", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    Private Function GetCurrentJournalID() As Integer
        If Me.InvSaleNoComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.InvSaleNoComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub TransTypeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransTypeComboBox.SelectedIndexChanged

        If frmShown = True Then

            'If Me.TransTypeComboBox.SelectedIndex > -1 Then
            '    Dim myID As Integer = GetCurrentTransTypeID()
            '    Me.JournalBindingSource.Filter = "Approved = 0 And TransTypeID = " & myID
            '    Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            '    Call LoadFinanceList()
            '    Call LoadInvestigatorList()
            '    Call ControlsCheck()

            'End If

            If Me.TransTypeComboBox.SelectedIndex > -1 Then
                Dim myID As Integer = GetCurrentTransTypeID()

                If LoginGroupID = 5 Then
                    Me.JournalBindingSource.Filter = "TransTypeID = " & myID
                ElseIf LoginGroupID = 6 Then
                    Me.JournalBindingSource.Filter = "AuthorisedStatusID = 2 And TransTypeID = " & myID
                End If
                '  Me.JournalBindingSource.Filter = "TransTypeID = " & myID
                Me.FinaceDateTimePicker.Value = Date.Today()
                Me.PIDateTimePicker.Value = Date.Today()
                Me.FinanceApprovalComboBox.SelectedIndex = 0
                Me.PrinInvestApprovalComboBox.SelectedValue = 1
                Me.InvSaleNoComboBox.Enabled = True
                Me.Label1.Enabled = True

                Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
                Call LoadFinanceList()
                Call LoadInvestigatorList()
                Call ControlsCheck()

                Call GetSerialNo()
                ' Call LoadJournalList()
            End If

        End If

    End Sub

    Private Sub JournalDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellClick

        If frmShown Then
            Dim i As Integer = 0
            Dim Rws As Integer = Me.JournalDataGridView.RowCount
            Dim JID As Integer = 0
            JID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
            Dim TTypeID As Integer = GetCurrentTransTypeID()

            'Get the Details of the selected specific Transaction
            'Bind the lower TextBoxes here/Leave the grid intact
            Dim FEmpID As Integer = 0
            Dim IEmpID As Integer = 0

            Dim FStatusID As Integer = 1
            Dim FmyDated As Date = Date.Today()
            Dim FMyNotes As String = ""

            Dim IStatusID As Integer = 1
            Dim ImyDated As Date = Date.Today()
            Dim IMyNotes As String = ""
            Dim isApproved As Boolean = False
            Dim isReversed As Boolean = False

            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
            Dim MyAcRow As MainDataSet.JournalRow

            Dim MyAcArray As Array = Me.MyDataSet.Tables("Journal").Select("JournalID =" & JID)

            For Each MyAcRow In MyAcArray
                'Rememeber to Test the Null Values for this

                'If Not MyAcRow.IsAuthorisedByIDNull Then FEmpID = MyAcRow.AuthorisedByID
                'If Not MyAcRow.IsAuthorisedStatusIDNull Then FStatusID = MyAcRow.AuthorisedStatusID
                'If Not MyAcRow.IsAuthorisedDateNull Then FmyDated = MyAcRow.AuthorisedDate.Date
                'If Not MyAcRow.IsAuthorisedNoteNull Then FMyNotes = MyAcRow.AuthorisedNote

                'If Not MyAcRow.IsClearedByIDNull Then IEmpID = MyAcRow.ClearedByID
                'If Not MyAcRow.IsClearedStatusIDNull Then IStatusID = MyAcRow.ClearedStatusID
                'If Not MyAcRow.IsClearedDateNull Then ImyDated = MyAcRow.ClearedDate.Date
                'If Not MyAcRow.IsClearedNoteNull Then IMyNotes = MyAcRow.ClearedNote
                isApproved = MyAcRow.Approved

                If Not MyAcRow.IsTransTypeIDNull Then TTypeID = MyAcRow.TransTypeID

                Exit For
            Next

            'Set the textboxes
            Me.FinanceComboBox.Tag = FEmpID
            Me.FinanceApprovalComboBox.SelectedValue = FStatusID
            Me.FinaceDateTimePicker.Value = FmyDated
            Me.FinanceRichTextBox.Text = FMyNotes

            Me.PrinInvestigatorComboBox.Tag = IEmpID
            Me.PrinInvestApprovalComboBox.SelectedValue = IStatusID
            Me.PIDateTimePicker.Value = ImyDated
            Me.PrinInvestRichTextBox.Text = IMyNotes

            Call LoadFinanceList()
            Call LoadInvestigatorList()
            Call ControlsCheck()

            'Test whologs in
            If Not isApproved And IEmpID <> 2 Then
                Me.OKButton.Enabled = True
            Else

                If TTypeID = 4 Then
                    Me.OKButton.Enabled = True
                Else
                    Me.OKButton.Enabled = False

                End If

            End If
            ' Call GetSerialNo()
        End If

    End Sub

    Private Sub JournalDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellContentClick


        'Ignore clicks that are not on button cells. 
        If e.RowIndex < 0 Or Not e.ColumnIndex = JournalDataGridView.Columns("btnActivities").Index Then
            Return
        Else
            If Me.JournalDataGridView.CurrentRow.IsNewRow Then Return

            If LoginGroupID = 10 Then
                If Me.JournalDataGridView.CurrentRow.Cells(Me.dgridApprove.DisplayIndex).Value Then
                    'Dim PBill As Boolean = Me.PayrollRadioButton.Checked
                    'Dim myStartDate As Date = Date.Today()
                    'Dim myEndDate As Date = Date.Today()
                    'If Not IsNumeric(Me.YearIDComboBox.Text) Then Me.YearIDComboBox.Text = CurrYear
                    'Dim Yr As Integer = CInt(YearIDComboBox.Text)
                    'Dim YrID As Integer = Me.YearIDComboBox.SelectedValue
                    'Dim Mnth As Integer = 0
                    'Dim LastDay As Integer = 0
                    'Dim myTransTypeIDs As Integer = CInt(Me.TransTextBox.Text)

                    'Mnth = GetCurrentMonthID()
                    'LastDay = LastDayOfTheMonth(Yr, Mnth)
                    'myStartDate = DateSerial(Yr, Mnth, 1)
                    'myEndDate = DateSerial(Yr, Mnth, LastDay)

                    Dim JID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
                    'Added
                    Dim frm As New AuditorComments
                    frm.AJID = JID
                    ' frm.PayrolBills = PBill
                    frm.MySdated = myStartDate
                    frm.MyeDated = myEndDate
                    '  frm.MyMonthID = Mnth
                    'frm.MyTransID = myTransTypeIDs
                    frm.ShowDialog()
                    frm = Nothing

                End If
            Else
                'Dim PBill As Boolean = Me.PayrollRadioButton.Checked
                'Dim myStartDate As Date = Date.Today()
                'Dim myEndDate As Date = Date.Today()
                'If Not IsNumeric(Me.YearIDComboBox.Text) Then Me.YearIDComboBox.Text = CurrYear
                'Dim Yr As Integer = CInt(YearIDComboBox.Text)
                'Dim YrID As Integer = Me.YearIDComboBox.SelectedValue
                'Dim Mnth As Integer = 0
                'Dim LastDay As Integer = 0
                'Dim myTransTypeIDs As Integer = CInt(Me.TransTextBox.Text)

                'Mnth = GetCurrentMonthID()
                'LastDay = LastDayOfTheMonth(Yr, Mnth)
                'myStartDate = DateSerial(Yr, Mnth, 1)
                'myEndDate = DateSerial(Yr, Mnth, LastDay)

                Dim JID As Integer = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
                'Added
                Dim frm As New AuditorComments
                frm.AJID = JID
                '   frm.PayrolBills = PBill
                frm.MySdated = myStartDate
                frm.MyeDated = myEndDate
                ' frm.MyMonthID = Mnth
                '  frm.MyTransID = myTransTypeIDs
                frm.ShowDialog()
                frm = Nothing

            End If

        End If
    End Sub

    Private Sub JournalDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles JournalDataGridView.CellDoubleClick
    End Sub

    Private Sub JournalDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles JournalDataGridView.DataError

    End Sub

    Private Sub InvSaleNoComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InvSaleNoComboBox.SelectedIndexChanged

        If frmShown Then
            If Me.InvSaleNoComboBox.SelectedIndex > -1 Then
                Dim myID As Integer = GetCurrentTransTypeID()
                Dim InvID As Integer = GetCurrentJournalID()
                Me.JournalBindingSource.Filter = "Approved = 0 And TransTypeID = " & myID & " And JournalID = " & InvID
                Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
                Call LoadFinanceList()
                Call LoadInvestigatorList()
                Call ControlsCheck()

            End If

        End If
    End Sub

    Private Sub JournalDataGridView_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles JournalDataGridView.Leave

    End Sub

    Private Sub ApproveControl()
        Try
            If frmShown Then
                Dim i As Integer = Me.JournalDataGridView.RowCount
                Dim App As Boolean = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridApprove.DisplayIndex).Value
                If i > 1 Then
                    For Each row As DataGridViewRow In Me.JournalDataGridView.Rows
                        If row.Index = Me.JournalDataGridView.CurrentRow.Index Then
                            row.Cells(Me.dgridApprove.DisplayIndex).Value = True
                        Else
                            row.Cells(Me.dgridApprove.DisplayIndex).Value = False
                        End If
                    Next

                Else

                End If

            End If
        Catch ex As Exception

        End Try


    End Sub

    Private Sub JournalDataGridView_Sorted(ByVal sender As Object, ByVal e As System.EventArgs) Handles JournalDataGridView.Sorted
        If frmShown Then
            Call GetSerialNo()

        End If
    End Sub

    Public Sub Naming()

        Dim i As Integer = 0
        Dim Rws As Integer = Me.JournalDataGridView.RowCount

        Do While i < Rws

            Dim myID As Integer = Me.JournalDataGridView(Me.dgridNameID.DisplayIndex, i).Value
            Dim TableID As Integer = Me.JournalDataGridView(Me.JournalDataGridTableID.DisplayIndex, i).Value
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim Str As String = ""

            Dim thisUser As String = ""
            Dim sNam As String = ""
            Dim fNam As String = ""
            Dim mNam As String = ""
            Dim Nam As String = ""
            Dim isEmp As Boolean = False
            Dim isSup As Boolean = False
            Dim isPayee As Boolean = False
            Dim DonorName As String = ""
            Dim CoName As String = ""

            Select Case TableID

                Case 1, 4 'Customer

                    Dim NewCon As New OleDbConnection(GetConString)
                    If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                    If TableID = 1 Then Me.dgridName.HeaderText = "Members" Else Me.dgridName.HeaderText = "Donors"
                    Str = "SELECT * FROM Customer WHERE CustomerID = " & myID
                    rows.CommandText = Str
                    rows.Connection = NewCon
                    dr = rows.ExecuteReader
                    Do While dr.Read()
                        If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
                        If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
                        If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
                        '   If Not dr("Donor") Is DBNull.Value Then DonorName = dr("Donor")
                        Exit Do
                    Loop
                    If NewCon.State = ConnectionState.Open Then NewCon.Close()

                    If TableID = 1 Then Nam = fNam & " " & mNam & " " & sNam Else Nam = DonorName

                Case 2 'Supplier

                    Dim NewCon As New OleDbConnection(GetConString)
                    If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                    Str = "SELECT * FROM Employee WHERE EmployeeID = " & myID
                    rows.CommandText = Str
                    rows.Connection = NewCon
                    dr = rows.ExecuteReader
                    Do While dr.Read()
                        If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
                        If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
                        If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
                        If Not dr("CompanyName") Is DBNull.Value Then CoName = dr("CompanyName")
                        If Not dr("isEmployee") Is DBNull.Value Then isEmp = dr("isEmployee")
                        If Not dr("isSupplier") Is DBNull.Value Then isSup = dr("isSupplier")
                        If Not dr("isPayee") Is DBNull.Value Then isPayee = dr("isPayee")
                        Exit Do
                    Loop
                    If NewCon.State = ConnectionState.Open Then NewCon.Close()

                    If isEmp Then
                        Nam = fNam & " " & mNam & " " & sNam & " (Employee)"
                        Me.dgridName.HeaderText = "Employees"
                    ElseIf isSup Then
                        If CoName.Length > 1 Then Nam = CoName & " (Supplier)" Else Nam = fNam & " " & mNam & " " & sNam & " (Supplier)"
                        Me.dgridName.HeaderText = "Suppliers"

                    ElseIf isPayee Then
                        Me.dgridName.HeaderText = "Payees"

                        Nam = sNam & " (Payee)"
                    End If

                Case 3 'Tenant

                Case 4 'LandLord

                Case 5 'Accounts
                    Nam = "Accounts"
                Case 6 'Items
                    Nam = "Items"
                Case 8
                    Nam = "Staff/Employees"
                Case 9
                    Nam = "Others"
                Case 0
                    Nam = "Organization"
            End Select

            Me.JournalDataGridView(Me.dgridName.DisplayIndex, i).Value = Nam
            i += 1
        Loop

    End Sub

    Private Sub SubjectClassListView_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SubjectClassListView.SelectedIndexChanged

        If frmShown = True Then
            '  If Me.TransTypeComboBox.SelectedIndex > -1 Then
            Dim myIDs As String = 0

            Dim myListView As ListView = SubjectClassListView
            For i As Integer = 0 To myListView.Items.Count - 1
                If myListView.Items(i).Selected = True Then
                    '  myListView.Items(i).BackColor = Color.LightSkyBlue
                    myIDs = myListView.Items(i).Tag
                    myIDs = myIDs.Replace("TransTypeID:", "")
                    'update the Visual Labels for programmer:
                    Dim myTag As String = myListView.Items(i).Tag
                End If
            Next

            If myIDs < 1 Then Exit Sub

            Me.TransTextBox.Text = myIDs

            'If myIDs = 4 Or myIDs = 3 Then
            '    Me.BillsRadioButton.Enabled = True
            '    Me.PayrollRadioButton.Enabled = True

            'Else

            '    Me.BillsRadioButton.Enabled = False
            '    Me.PayrollRadioButton.Enabled = False
            '    Me.MonthIDComboBox.Enabled = False
            '    Me.MonthIDLabel.Enabled = False
            '    Me.YearIDComboBox.Enabled = False
            '    Me.YearIDLabel.Enabled = False
            'End If

            If LoginGroupID = 5 Or LoginGroupID = 10 Then
                'If myIDs = 3 Or myIDs = 4 Then
                '    If Me.BillsRadioButton.Checked Then
                '        Call FillBillsGrid(myIDs)
                '    Else
                '        Call FillOtherTotals(myIDs)
                '    End If
                'Else
                Call FillBillsGrid(myIDs)

                '  End If

            ElseIf LoginGroupID = 6 Then
                ' Me.JournalBindingSource.Filter = "AuthorisedStatusID = 2 And TransTypeID = " & myIDs
                Call FillBillsGrid(myIDs)

            End If
            Me.FinaceDateTimePicker.Value = Date.Today()
            Me.PIDateTimePicker.Value = Date.Today()
            Me.FinanceApprovalComboBox.SelectedIndex = 0
            Me.PrinInvestApprovalComboBox.SelectedValue = 1
            Me.InvSaleNoComboBox.Enabled = True
            Me.Label1.Enabled = True

            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            Call LoadFinanceList()
            Call LoadInvestigatorList()
            Call ControlsCheck()

            Call GetSerialNo()
            Call Naming()
        End If


    End Sub

    Private Sub TransactionApproval_DockChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.DockChanged
        If Me.Dock = DockStyle.Fill Then
            frmShown = True
            Call FillTransTypes()
        Else
            frmShown = False
            Exit Sub
        End If

    End Sub

    'Private Sub BillsRadioButton_CheckedChanged(sender As System.Object, e As System.EventArgs)

    '    If frmShown And Not FrmClosing Then
    '        If Me.BillsRadioButton.Checked Then
    '            Me.MonthIDComboBox.Enabled = False
    '            Me.MonthIDLabel.Enabled = False
    '            Me.YearIDComboBox.Enabled = False
    '            Me.YearIDLabel.Enabled = False
    '            Me.dgridName.Visible = True
    '            Me.dgvProjectID.Visible = False
    '            Dim myIDs As Integer = 0
    '            If Not IsNumeric(Me.TransTextBox.Text) Then Me.TransTextBox.Text = 0
    '            myIDs = Me.TransTextBox.Text
    '            If myIDs > 0 Then
    '                If Me.BillsRadioButton.Checked Then Call FillBillsGrid(myIDs)
    '            End If
    '            Me.FinaceDateTimePicker.Value = Date.Today()
    '            Me.PIDateTimePicker.Value = Date.Today()
    '            Me.FinanceApprovalComboBox.SelectedIndex = 0
    '            Me.PrinInvestApprovalComboBox.SelectedValue = 1
    '            Me.InvSaleNoComboBox.Enabled = True
    '            Me.Label1.Enabled = True

    '            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
    '            Call LoadFinanceList()
    '            Call LoadInvestigatorList()
    '            Call ControlsCheck()

    '            Call GetSerialNo()
    '            Call Naming()

    '        Else
    '            Me.MonthIDComboBox.Enabled = True
    '            Me.MonthIDLabel.Enabled = True
    '            Me.YearIDComboBox.Enabled = True
    '            Me.YearIDLabel.Enabled = True
    '            Me.dgridName.Visible = False
    '            Me.dgvProjectID.Visible = True


    '        End If
    '    End If
    'End Sub

    'Private Sub PayrollRadioButton_CheckedChanged(sender As System.Object, e As System.EventArgs)
    '    If frmShown And Not FrmClosing Then
    '        If Me.BillsRadioButton.Checked Then
    '            Me.MonthIDComboBox.Enabled = False
    '            Me.MonthIDLabel.Enabled = False
    '            Me.YearIDComboBox.Enabled = False
    '            Me.YearIDLabel.Enabled = False
    '            Me.dgridName.Visible = True
    '            Me.dgvProjectID.Visible = False
    '        Else
    '            Me.MonthIDComboBox.Enabled = True
    '            Me.MonthIDLabel.Enabled = True
    '            Me.YearIDComboBox.Enabled = True
    '            Me.YearIDLabel.Enabled = True
    '            Me.dgridName.Visible = False
    '            Me.dgvProjectID.Visible = True

    '        End If

    '        Call FillTransTypes()

    '        Dim myIDs As Integer = 0
    '        If Not IsNumeric(Me.TransTextBox.Text) Then Me.TransTextBox.Text = 0
    '        myIDs = Me.TransTextBox.Text
    '        If myIDs > 0 Then
    '            If Me.PayrollRadioButton.Checked Then Call FillOtherTotals(myIDs)
    '        End If

    '    End If
    'End Sub

    Private Sub FillBillsGrid(ByVal TTypeID As Integer)

        If Me.JournalDataGridView.RowCount > 0 Then Me.JournalDataGridView.Rows.Clear()
        Dim Count As Integer = 0
        Dim PID As Integer = 0
        Dim MyID As Integer = 0
        Dim Dated As Date = Date.Today()
        Dim JournalNo As String = ""
        Dim TransTypeID As Integer = 0
        Dim NameID As Integer = 0
        Dim TotalAmt As Double = 0.0
        Dim Memo As String = ""
        Dim StaffID As Integer = 0
        Dim DateDue As Date = Date.Today()
        Dim TableID As Integer = 0
        Dim TableName As String = ""
        Dim Approved As Boolean = False
        Dim SlipID As Integer = 0
        Dim ProjectID As Integer = 1
        Me.JournalDataGridView.Rows.Clear()
        Me.JournalDataGridView.AllowUserToAddRows = True

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim statusStr As String = ""
        Dim myStartDate As Date = Date.Today()
        Dim myEndDate As Date = Date.Today()
        Dim Yr As Integer = 0
        Dim Mnth As Integer = 0
        'Get the month Stated
        Dim LastDay As Integer = LastDayOfTheMonth(Yr, Mnth)
        myStartDate = DateSerial(Yr, Mnth, 1)
        myEndDate = DateSerial(Yr, Mnth, LastDay)
        Dim myFilter As String = ""

        Dim Totals As Double = 0.0
        myStartDate = Me.StartDateDateTimePicker.Value.Date
        myEndDate = Me.EndDateDateTimePicker.Value.Date
        statusStr = " And DateDue >= #" & myStartDate & "# And DateDue <= #" & myEndDate & "#"

        If LoginGroupID = 5 Or LoginGroupID = 10 Or LoginGroupID = 4 Then
            myFilter = "Approved = False And TransTypeID = " & TTypeID
            'End If

        ElseIf LoginGroupID = 6 Then
            myFilter = "Approved = False And AuthorisedStatusID = 2 And TransTypeID = " & TTypeID
        End If

        Dim str As String = "SELECT * FROM Journal WHERE " & myFilter & statusStr & " ORDER BY Dated DESC, JournalNo DESC"
        rows.CommandText = str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Do While dr.Read()

            MyID = 0
            Dated = Date.Today()
            TransTypeID = 0
            JournalNo = ""
            NameID = 0
            TotalAmt = 0.0
            Memo = ""
            StaffID = 0
            DateDue = Date.Today()
            TableID = 0
            TableName = ""
            Approved = False
            SlipID = 0
            ProjectID = 1

            If Not dr("JournalID") Is DBNull.Value Then MyID = dr("JournalID")
            If Not dr("Dated") Is DBNull.Value Then Dated = dr("Dated")
            If Not dr("JournalNo") Is DBNull.Value Then JournalNo = dr("JournalNo")
            If Not dr("TransTypeID") Is DBNull.Value Then TransTypeID = dr("TransTypeID")
            If Not dr("NameID") Is DBNull.Value Then NameID = dr("NameID")
            If Not dr("TotalAmt") Is DBNull.Value Then TotalAmt = dr("TotalAmt")
            If Not dr("Memo") Is DBNull.Value Then Memo = dr("Memo")
            If Not dr("StaffID") Is DBNull.Value Then StaffID = dr("StaffID")
            If Not dr("DateDue") Is DBNull.Value Then DateDue = dr("DateDue")
            If Not dr("TableID") Is DBNull.Value Then TableID = dr("TableID")
            If Not dr("TableName") Is DBNull.Value Then TableName = dr("TableName")
            If Not dr("Approved") Is DBNull.Value Then isActive = dr("Approved")
            If Not dr("SlipID") Is DBNull.Value Then SlipID = dr("SlipID")
            '  If Not dr("GrantID") Is DBNull.Value Then ProjectID = dr("GrantID")

            Me.JournalDataGridView.Rows.Add()
            Dim newRw As Integer = Me.JournalDataGridView.NewRowIndex - 1

            'Fill the fields
            Me.JournalDataGridView(Me.dgridJournalID.DisplayIndex, newRw).Value = MyID
            Me.JournalDataGridView(Me.dgridJournalDated.DisplayIndex, newRw).Value = Dated
            Me.JournalDataGridView(Me.dgridJournalNo.DisplayIndex, newRw).Value = JournalNo
            Me.JournalDataGridView(Me.dgridTransTypeID.DisplayIndex, newRw).Value = TransTypeID
            Me.JournalDataGridView(Me.dgridNameID.DisplayIndex, newRw).Value = NameID
            Me.JournalDataGridView(Me.dgridTotalAmount.DisplayIndex, newRw).Value = TotalAmt
            Me.JournalDataGridView(Me.dgvMemo.DisplayIndex, newRw).Value = Memo
            Me.JournalDataGridView(Me.dgridStaffID.DisplayIndex, newRw).Value = StaffID
            Me.JournalDataGridView(Me.dgvDateDue.DisplayIndex, newRw).Value = DateDue
            Me.JournalDataGridView(Me.dgvTableName.DisplayIndex, newRw).Value = TableName
            Me.JournalDataGridView(Me.JournalDataGridTableID.DisplayIndex, newRw).Value = TableID
            Me.JournalDataGridView(Me.dgvApproved.DisplayIndex, newRw).Value = isActive
            Me.JournalDataGridView(Me.dgvSlipID.DisplayIndex, newRw).Value = SlipID
            Me.JournalDataGridView(Me.btnActivities.DisplayIndex, newRw).Value = "Comments"

            Totals += TotalAmt

            If TTypeID = 4 Or TTypeID = 3 Then 'BillsPaid/Received
                '  Me.JournalDataGridView(Me.dgvProjectID.DisplayIndex, newRw).Value = ProjectID
                '  Me.JournalDataGridView(Me.dgvSlipID.DisplayIndex, newRw).Value = SlipID
            End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()
        Me.TotalAmtTextBox.Text = Totals
        Call FormatMe(Me.TotalAmtTextBox)

        Me.JournalDataGridView.AllowUserToAddRows = False


    End Sub

    'Private Sub MonthIDComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs)
    '    If frmShown And Not FrmClosing Then
    '        Dim myIDs As Integer = 0
    '        If Not IsNumeric(Me.TransTextBox.Text) Then Me.TransTextBox.Text = 0
    '        myIDs = Me.TransTextBox.Text
    '        If myIDs > 0 Then
    '            Call FillOtherTotals(myIDs)
    '        End If

    '    End If
    'End Sub

    'Private Sub YearIDComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs)
    '    If frmShown And Not FrmClosing Then
    '        Dim myIDs As Integer = 0
    '        If Not IsNumeric(Me.TransTextBox.Text) Then Me.TransTextBox.Text = 0
    '        myIDs = Me.TransTextBox.Text
    '        If myIDs > 0 Then
    '            If Me.PayrollRadioButton.Checked Then Call FillOtherTotals(myIDs)
    '        End If

    '    End If
    'End Sub

    Private Sub RefreshButton_Click(sender As System.Object, e As System.EventArgs) Handles RefreshButton.Click
        If frmShown And Not FrmClosing Then
            Dim myIDs As Integer = 0
            If Not IsNumeric(Me.TransTextBox.Text) Then Me.TransTextBox.Text = 0
            myIDs = Me.TransTextBox.Text
            If myIDs > 0 Then
                Call FillBillsGrid(myIDs)
                If LoginGroupID = 5 Or LoginGroupID = 10 Then
                    Call FillBillsGrid(myIDs)
                ElseIf LoginGroupID = 6 Then
                    Call FillBillsGrid(myIDs)

                End If
                Me.FinaceDateTimePicker.Value = Date.Today()
                Me.PIDateTimePicker.Value = Date.Today()
                Me.FinanceApprovalComboBox.SelectedIndex = 0
                Me.PrinInvestApprovalComboBox.SelectedValue = 1
                Me.InvSaleNoComboBox.Enabled = True
                Me.Label1.Enabled = True

                Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
                Call LoadFinanceList()
                Call LoadInvestigatorList()
                Call ControlsCheck()

                Call GetSerialNo()
                Call Naming()
            End If
        End If


    End Sub

    Private Sub StartDateDateTimePicker_ValueChanged(sender As System.Object, e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

        If frmShown And Not FrmClosing Then
            If Me.EndDateDateTimePicker.Value.Date < Me.StartDateDateTimePicker.Value.Date Then
                Me.EndDateDateTimePicker.Value = Date.Today()
            End If
        End If
    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(sender As System.Object, e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        If frmShown And Not FrmClosing Then
            If frmShown Then
                If Me.EndDateDateTimePicker.Value.Date < Me.StartDateDateTimePicker.Value.Date Then
                    Me.EndDateDateTimePicker.Value = Date.Today()
                End If
            End If
        End If
    End Sub

    Private Sub ViewGroupItemsToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ViewGroupItemsToolStripMenuItem.Click

        If Me.JournalDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            MainMDI.StatusLabel.Text = "Please wait ..."
            Me.Cursor = Cursors.WaitCursor
            Dim _jTransType As Integer = 0

            rptMyID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
            _jTransType = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridTransTypeID.DisplayIndex).Value


            Select Case _jTransType

                Case 1 'Invoice Customer

                    CshaleChecked = False
                    frmCustomerInvoice.Close()
                    rptTitle = "Donor Obligation Invoice"
                    rptJournNo = "Obligation No:"

                    ''call the form with the report-+*
                    frmCustomerInvoice.Text = " Donor Obligation Invoice"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 2 'Issue PO
                    RcV = False
                    rptTitle = "Local Purchase/Service Order"
                    rptJournNo = "LPO/LSO No:"

                    frmSupplierItemReceipt.Close()
                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Local Purchase/Service Order"
                    Call OpenChildForm(frmSupplierItemReceipt)


                Case 3 'Make Payment

                    Dim frm As New MainMDI
                    frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                    Dim MyCount As Integer = frm.MyDataSet.Tables("PaymentDetails").Select("JournalID =" & rptMyID).Length
                    If MyCount > 0 Then
                        frmSupplierPayment.Close()
                        Call OpenChildForm(frmSupplierPayment)
                    Else
                        'frmSupplierAdvancePymt.Close()
                        'Call OpenChildForm(frmSupplierAdvancePymt)
                        frmSupplierPayment.Close()
                        Call OpenChildForm(frmSupplierPayment)

                    End If

                Case 4 'Receive Bill



                Case 5 'Recieve Payment

                    Dim frm As New MainMDI
                    frm.PaymentDetailsTableAdapter.Fill(frm.MyDataSet.PaymentDetails)
                    Dim MyCount As Integer = frm.MyDataSet.Tables("PaymentDetails").Select("JournalID =" & rptMyID).Length

                    '   rptMyID = 0

                    If MyCount > 0 Then
                        frmCustomerPayment.Close()
                        Call OpenChildForm(frmCustomerPayment)
                    Else
                        frmCustomerAdvancePymt.Close()
                        Call OpenChildForm(frmCustomerAdvancePymt)
                    End If

                Case 6 'Receive Items

                    rptTitle = "Item Receipt"
                    rptJournNo = "Ref No:"

                    frmSupplierItemReceipt.Close()
                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Item Receipt"
                    Call OpenChildForm(frmSupplierItemReceipt)


                Case 7 'Receive Sales Order

                    rptTitle = "Customer Sales Order"
                    rptJournNo = "Ref No:"
                    CshaleChecked = False

                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Customer Sales Order"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 8 'Cash Sales

                    rptTitle = "Customer Cash Sales"
                    rptJournNo = "Ref No:"

                    CshaleChecked = True
                    frmCustomerInvoice.Close()

                    ''call the form with the report
                    frmCustomerInvoice.Text = " Customer Cash Sales"
                    Call OpenChildForm(frmCustomerInvoice)


                Case 9 'Bank Deposit


                Case 10 'Bank Transfer


                Case 11 'Issue Credit Memo

                    rptTitle = "Credit Memo"
                    rptJournNo = "Credit No:"
                    CshaleChecked = False

                    frmCustomerInvoice.Close()
                    ''call the form with the report
                    frmCustomerInvoice.Text = " Credit Memo"
                    Call OpenChildForm(frmCustomerInvoice)

                Case 12 'Debit Memo

                    rptTitle = "Debit Memo"
                    rptJournNo = "Debit No:"

                    frmSupplierItemReceipt.Close()
                    ''call the form with the report
                    frmSupplierItemReceipt.Text = " Debit Memo"
                    Call OpenChildForm(frmSupplierItemReceipt)

                Case 13 'Stock Issuance
                    rptMyID = rptMyID
                    '   MySelectID = GetCurrentSupplierID()
                    RcV = True
                    'frmGoodsReceivedNote.Close()
                    ' ''call the form with the report
                    'Call OpenChildForm(frmGoodsReceivedNote)
                    RcV = False

                Case 14 'Cash Purchase


                Case 15 'Direct Debit


                Case 16 'Capitalisation


                Case 17 'Amortisation


                Case 18 'Bank Charges


                Case 19 'Bank Interest


                Case 20 'Issue Quotation

                    'rptTitle = "Customer Quotation"
                    'rptJournNo = "Ref No:"
                    'CshaleChecked = False

                    'frmCustomerInvoice.Close()

                    ' ''call the form with the report
                    'frmCustomerInvoice.Text = " Customer Quotation"
                    'Call OpenChildForm(frmCustomerInvoice)


                Case 21 'Write Cheque




                Case 22

                    frmCustomerRefund.Close()
                    ''call the form with the report
                    Call OpenChildForm(frmCustomerRefund)

                Case 23

                    frmSupplierRefund.Close()
                    ''call the form with the report
                    Call OpenChildForm(frmSupplierRefund)

                Case 29

                    rptMyID = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalID.DisplayIndex).Value
                    rptJournNo = Me.JournalDataGridView.CurrentRow.Cells(Me.dgridJournalNo.DisplayIndex).Value

                    'frmPurchaseInquiry.Close()
                    'Call OpenChildForm(frmPurchaseInquiry)

            End Select

            MainMDI.StatusLabel.Text = "Ready"
            Me.Cursor = Cursors.Default

        End If
    End Sub

    Private Sub ViewTransactionBtn_Click(sender As System.Object, e As System.EventArgs) Handles ViewTransactionBtn.Click

    End Sub
End Class