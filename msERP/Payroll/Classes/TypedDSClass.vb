Imports System.Data.OleDb
Public Class TypedDSClass

    Public PayslipExists As Boolean = False
    Public ExistID As Integer = 0

#Region "PrivateProperties"

    Private _slipID As Integer = 0

    Private _annDetID As Integer = 0
    Private _annID As Integer = 0
    Private _empID As Integer = 0
    Private _desc As String = ""
    Private _annDate As Date = Now()
    Private _applied As Boolean = False
    Private _yearID As Integer = 0
    Private _monthID As Integer = 0
    Private _LastUpdated As Date = Now()

    Private _user As String = ""
    Private _pass As String = ""

    Private _userID As Integer = 0
    Private _roleID As Integer = 0
    Private _role As String = ""

    Private _advID As Integer
    Private _amt As Double
    Private _DateTaken As Date
    Private _AmtRecvd As Double
    Private _DateRecvd As Date
    Private _Bal As Double
    Private _Cleared As Boolean
    Private _DateCleared As Date

    Private _employer As Boolean
    Private _chequeName As String
    Private _repaypm As Double
    Private _intrate As Double

#End Region

#Region "PropertyValues"

    Public Property SlipID() As Integer
        Get
            Return _slipID
        End Get
        Set(ByVal value As Integer)
            _slipID = value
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

    Public Property AnnID() As Integer
        Get
            Return _annID
        End Get
        Set(ByVal value As Integer)
            _annID = value
        End Set
    End Property

    Public Property Desc() As String
        Get
            Return _desc
        End Get
        Set(ByVal value As String)
            _desc = value
        End Set
    End Property

    Public Property AnnDate() As Date
        Get
            Return _annDate
        End Get
        Set(ByVal value As Date)
            _annDate = value
        End Set
    End Property

    Public Property Applied() As Boolean
        Get
            Return _applied
        End Get
        Set(ByVal value As Boolean)
            _applied = value
        End Set
    End Property

    Public Property YearID() As Integer
        Get
            Return _yearID
        End Get
        Set(ByVal value As Integer)
            _yearID = value
        End Set
    End Property

    Public Property MonthID() As Integer
        Get
            Return _monthID
        End Get
        Set(ByVal value As Integer)
            _monthID = value
        End Set
    End Property

    Public Property LastUpdated() As Date
        Get
            Return _LastUpdated
        End Get
        Set(ByVal value As Date)
            _LastUpdated = value
        End Set
    End Property

    Public Property User() As String
        Get
            Return _user
        End Get
        Set(ByVal value As String)
            _user = value
        End Set
    End Property

    Public Property Pass() As String
        Get
            Return _pass
        End Get
        Set(ByVal value As String)
            _pass = value
        End Set
    End Property

    Public Property UserID() As Integer
        Get
            Return _userID
        End Get
        Set(ByVal value As Integer)
            _userID = value
        End Set
    End Property

    Public Property RoleID() As Integer
        Get
            Return _roleID
        End Get
        Set(ByVal value As Integer)
            _roleID = value
        End Set
    End Property

    Public Property Role() As String
        Get
            Return _role
        End Get
        Set(ByVal value As String)
            _role = value
        End Set
    End Property

#End Region

#Region "AdvanceToLoan"

    Public Property AdvID() As Integer
        Get
            Return _advID
        End Get
        Set(ByVal value As Integer)
            _advID = value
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

    Public Property Amt() As Double
        Get
            Return _amt
        End Get
        Set(ByVal value As Double)
            _amt = value
        End Set
    End Property

    Public Property DateTaken() As Date
        Get
            Return _DateTaken
        End Get
        Set(ByVal value As Date)
            _DateTaken = value
        End Set
    End Property

    Public Property AmtRecvd() As Double
        Get
            Return _AmtRecvd
        End Get
        Set(ByVal value As Double)
            _AmtRecvd = value
        End Set
    End Property

    Public Property Bal() As Double
        Get
            Return _Bal
        End Get
        Set(ByVal value As Double)
            _Bal = value
        End Set
    End Property

    Public Property Cleared() As Boolean
        Get
            Return _Cleared
        End Get
        Set(ByVal value As Boolean)
            _Cleared = value
        End Set
    End Property

    Public Property DateCleared() As Date
        Get
            Return _DateCleared
        End Get
        Set(ByVal value As Date)
            _DateCleared = value
        End Set
    End Property

    Public Property DateRecovered() As Date
        Get
            Return _DateRecvd
        End Get
        Set(ByVal value As Date)
            _DateRecvd = value
        End Set
    End Property

    Public Property Employer() As Boolean
        Get
            Return _employer
        End Get
        Set(ByVal value As Boolean)
            _employer = value
        End Set
    End Property

    Public Property ChequeName() As String
        Get
            Return _chequeName
        End Get
        Set(ByVal value As String)
            _chequeName = value
        End Set
    End Property

    Public Property IntRate() As Double
        Get
            Return _intrate
        End Get
        Set(ByVal value As Double)
            _intrate = value
        End Set
    End Property

    Public Property Repaypm() As Double
        Get
            Return _repaypm
        End Get
        Set(ByVal value As Double)
            _repaypm = value
        End Set
    End Property

#End Region

    ''' <summary>
    ''' Checks if AnnDetail for employee exists and alerts user, opens list
    ''' </summary>
    ''' <param name="EmployeeID"></param>
    ''' <param name="YearID"></param>
    ''' <param name="MonthID"></param>
    ''' <remarks></remarks>
    Public Sub CheckAnnDetExist(ByVal EmployeeID As Integer, ByVal YearID As Integer, ByVal MonthID As Integer)

        'Dim pApplied As Boolean = False

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdSelectAnnDetByEmpYrMoID.Connection = con
        cmdSelectAnnDetByEmpYrMoID.Parameters("EmployeeID").Value = EmployeeID
        cmdSelectAnnDetByEmpYrMoID.Parameters("YearID").Value = YearID
        cmdSelectAnnDetByEmpYrMoID.Parameters("MonthID").Value = MonthID
        'cmdSelectAnnDetByEmpYrMoID.Parameters("@pApplied").Value = pApplied

        Dim dr As OleDbDataReader
        'for SQL
        'Dim dr As SqlClient.SqlDataReader

        dr = cmdSelectAnnDetByEmpYrMoID.ExecuteReader

        'if selected rows exist, then return message box
        If dr.HasRows Then

            Dim result As DialogResult
            result = MessageBox.Show("This employee has an anniversary due this period." + vbCr + "Would you like to view it?", "Anniversary Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Information)

            'if Yes selected, open the anniversaryList
            If result = DialogResult.Yes Then

                Call OpenAnnDetListByEmployee(EmployeeID)

            End If

        End If

        dr.Close()
        MyCon.Close()

    End Sub

    ''
    'Public Sub CheckPayslipExist(ByVal EmployeeID As Integer, ByVal YearID As Integer, ByVal MonthID As Integer)

    '    con.Open()
    '    'select rows with the three variables
    '    cmdSelectSlipByYrIDMonID.Parameters("@EmployeeID").Value = EmployeeID
    '    cmdSelectSlipByYrIDMonID.Parameters("@YearID").Value = YearID
    '    cmdSelectSlipByYrIDMonID.Parameters("@MonthID").Value = MonthID

    '    'for Access
    '    Dim dr As SqlClient.SqlDataReader
    '    'for SQL
    '    'Dim dr As SqlClient.SqlDataReader

    '    dr = cmdSelectSlipByYrIDMonID.ExecuteReader

    '    'if selected rows exist, then return message box
    '    If dr.HasRows = True Then

    '        While dr.Read
    '            _slipID = dr("@SlipID")
    '        End While

    '        Dim result As DialogResult

    '        result = MessageBox.Show("A payslip for this employee exists for the selected payroll period." + vbCr + "Would you like to view it?", "Payslip Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

    '        'if Yes, open the anniversaryList
    '        If result = DialogResult.Yes Then

    '            'call the existing payslips from the module, passing in the SlipID
    '            Call OpenSlipListByEmployee(EmpID)
    '            'close the open payslip
    '            'PaySlipNew.Close()

    '        End If

    '    End If

    '    dr.Close()
    '    con.Close()

    'End Sub

    Public Sub CheckBeforeSave(ByVal EmpID As Integer, ByVal YearID As Integer, ByVal MonthID As Integer)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdSelectSlipByYrIDMonID.Connection = con

        cmdSelectSlipByYrIDMonID.Parameters("EmployeeID").Value = EmpID
        cmdSelectSlipByYrIDMonID.Parameters("YearID").Value = YearID
        cmdSelectSlipByYrIDMonID.Parameters("MonthID").Value = MonthID

        'for Access
        'Dim dr As SqlClient.SqlDataReader
        'for SQL
        'Dim dr As SqlClient.SqlDataReader


    End Sub

    Public Sub GetAnnDetailsByID(ByVal pAnnDetID As Integer)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdSelectAnnDetByID.Connection = con

        cmdSelectAnnDetByID.Parameters("AnnDetailID").Value = pAnnDetID

        'for Access
        Dim dr As OleDbDataReader
        'for SQL
        'Dim dr As SqlClient.SqlDataReader

        dr = cmdSelectAnnDetByID.ExecuteReader

        While dr.Read

            _annDetID = dr("AnnDetailID")
            _annID = dr("AnnID")
            _empID = dr("EmployeeID")
            _desc = dr("Description")
            _annDate = dr("AnnDate")
            _applied = dr("Applied")
            _yearID = dr("YearID")
            _monthID = dr("MonthID")
            _LastUpdated = dr("LastUpdated")

        End While

        dr.Close()
        MyCon.Close()

    End Sub

    Public Sub Login(ByVal User As String, ByVal Pass As String)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdLogin.Connection = con


        'select rows with the variables
        cmdLogin.Parameters("Username").Value = User
        cmdLogin.Parameters("Password").Value = Pass

        'for Access
        Dim dr As OleDbDataReader
        'for SQL
        'Dim dr As SqlClient.SqlDataReader

        dr = cmdLogin.ExecuteReader

        'if selected rows exist, then return message box
        If dr.HasRows = False Then

            Dim result As DialogResult

            MessageBox.Show("The user name and password you supplied were not found", "Access Denied!", MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation)

            'if Yes selected, open the anniversaryList
            If result = DialogResult.Retry Then

                'call the existing payslips from the module, passing in the SlipID
                Return

            End If

        Else

            While dr.Read
                _userID = dr("UserID")
                _roleID = dr("RoleID")
                _role = dr("Role")
            End While

            MessageBox.Show("You have successfully logged in as " + User + _
            vbCrLf + vbCrLf + "Your role is " + Role, "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            'LoginForm.Close()
            'MainWindow.ShowDialog()

        End If

        dr.Close()
        MyCon.Close()

    End Sub

    Public Sub DismissAnnDet(ByVal pAnnDetID)

        'get the values from the database and assign them to the properties
        Call GetAnnDetailsByID(pAnnDetID)

        Dim pApplied As Boolean = True

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'assign the values retrieved to the parameters
        With cmdDismissAnnDetByEmpID

            .Connection = con

            .Parameters("Original_AnnDetailID").Value = AnnDetID
            .Parameters("AnnID").Value = AnnID
            .Parameters("EmployeeID").Value = EmpID
            .Parameters("Description").Value = Desc
            .Parameters("AnnDate").Value = AnnDate.ToShortDateString
            .Parameters("Applied").Value = pApplied
            .Parameters("YearID").Value = YearID
            .Parameters("MonthID").Value = MonthID
            .Parameters("LastUpdated").Value = Date.Now()

        End With


        If MyCon.State = ConnectionState.Closed Then
            MyCon.Open() 'Open connection
        End If

        Dim rowsAffected As Integer
        'update using a nonQuery command: we do not need retrieval
        rowsAffected = cmdDismissAnnDetByEmpID.ExecuteNonQuery

        If rowsAffected > 0 Then
            'MessageBox.Show("successful")
            Call AddSuccessMessage()
        Else
            'MessageBox.Show("failed")

            Call ProblemMessage()
        End If

        MyCon.Close()

    End Sub

    Public Sub DelAnnDetsByEmpID(ByVal pEmpID As Integer)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdDelAnnDetSByEmpID.Connection = con

        cmdDelAnnDetSByEmpID.Parameters("EmployeeID").Value = pEmpID



        Dim rowsAffected As Integer
        rowsAffected = cmdDelAnnDetSByEmpID.ExecuteNonQuery()

        If rowsAffected > 0 Then
            'MsgBox("saved")
        Else
            'MsgBox("No changes made", MsgBoxStyle.OkOnly, "Confirmation")
        End If

        MyCon.Close()

    End Sub

    Public Sub DismissAllAnnDet(ByVal pEmpID As Integer)

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdSelectAnnDetByEmpID.Connection = con

        'get values by EmpID as supplied, Applied is false from the table
        cmdSelectAnnDetByEmpID.Parameters("EmployeeID").Value = pEmpID
        cmdSelectAnnDetByEmpID.Parameters("Applied").Value = False

        'read the data
        Dim dr As OleDbDataReader

        dr = cmdSelectAnnDetByEmpID.ExecuteReader()

        'declare a counting parameter, optional to check no of records affected
        Dim recs As Integer = 0

        'assign current db values to the private properties for each row found
        While dr.Read

            _annDetID = dr("AnnDetailID")
            _annID = dr("AnnID")
            _empID = dr("EmployeeID")
            _desc = dr("Description")
            _annDate = dr("AnnDate")
            _applied = dr("Applied")
            _yearID = dr("YearID")
            _monthID = dr("MonthID")
            _LastUpdated = dr("LastUpdated")

            'assign the values retrieved to the parameters, changing Applied to True
            Dim pApplied As Boolean = True

            With cmdDismissAnnDetByEmpID

                .Parameters("Original_AnnDetailID").Value = AnnDetID
                .Parameters("AnnID").Value = AnnID
                .Parameters("EmployeeID").Value = EmpID
                .Parameters("Description").Value = Desc
                .Parameters("AnnDate").Value = AnnDate.ToShortDateString
                .Parameters("Applied").Value = pApplied
                .Parameters("YearID").Value = YearID
                .Parameters("MonthID").Value = MonthID
                .Parameters("LastUpdated").Value = Date.Now()

            End With

            Dim rowsAffected As Integer = 0
            'update using a nonQuery command: we do not need retrieval
            rowsAffected = cmdDismissAnnDetByEmpID.ExecuteNonQuery

            If rowsAffected > 0 Then
                'MsgBox("saved")
            Else
                'MsgBox("No changes made", MsgBoxStyle.OkOnly, "Confirmation")
            End If

            recs += 1

        End While

        'MsgBox("Records affected: " + recs.ToString())

        dr.Close()
        MyCon.Close()

    End Sub

    Public Sub DelAllCarsEmpID(ByVal pEmpID As Integer)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdDelAllCarsEmpID.Connection = con

        cmdDelAllCarsEmpID.Parameters("EmployeeID").Value = pEmpID


        Dim rowsAffected As Integer
        rowsAffected = cmdDelAllCarsEmpID.ExecuteNonQuery()

        If rowsAffected > 0 Then
            'MessageBox.Show("successful")
            Call AddSuccessMessage()
        Else
            'MessageBox.Show("failed")

            Call ProblemMessage()
        End If

        MyCon.Close()
        MyCon = Nothing

    End Sub

    Public Sub DelAllUsersEmpID(ByVal pEmpID As Integer)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdDelAllUsersEmpID.Connection = con


        cmdDelAllUsersEmpID.Parameters("EmployeeID").Value = pEmpID


        Dim rowsAffected As Integer
        rowsAffected = cmdDelAllUsersEmpID.ExecuteNonQuery()

        If rowsAffected > 0 Then
            'MessageBox.Show("successful")
            Call AddSuccessMessage()
        Else
            'MessageBox.Show("failed")

            Call ProblemMessage()
        End If

        MyCon.Close()

    End Sub

    Public Function CheckHELB(ByVal pEmpID As Integer)

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'select rows with the three variables
        cmdCheckHELB.Connection = con

        'select rows with the three variables
        cmdCheckHELB.Parameters("EmployeeID").Value = pEmpID

        Dim dr As OleDbDataReader
        'for SQL
        'Dim dr As SqlClient.SqlDataReader

        dr = cmdCheckHELB.ExecuteReader

        'if selected rows exist, then return message box
        Return dr.HasRows

        dr.Close()
        MyCon.Close()

    End Function

    Public Sub UpdateAdvance(ByVal advID As Integer)

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'set parameters
        With cmdUpdateAdvance

            .Connection = con
            .Parameters("AmtRecovered").Value = AmtRecvd
            .Parameters("DateRecovered").Value = Date.Now()
            .Parameters("Balance").Value = 0.0
            .Parameters("Cleared").Value = True
            .Parameters("DateCleared").Value = Date.Now()
            .Parameters("LastUpdated").Value = Date.Now()

            .Parameters("Original_AdvID").Value = advID

            Dim rowsAffected As Integer
            'open the connection

            If MyCon.State = ConnectionState.Closed Then
                MyCon.Open() 'Open connection
            End If

            rowsAffected = .ExecuteNonQuery
            MyCon.Close()

            If rowsAffected > 0 Then
                'MessageBox.Show("Posting successful", "Posting")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("Posting failed", "Posting")
                Call ProblemMessage()
            End If


        End With

    End Sub

    Public Sub CreateLoan(ByVal empID As Integer)

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        'set parameters
        With cmdCreateLoan

            .Connection = con
            .Parameters("EmployeeID").Value = empID
            .Parameters("Employer").Value = _employer
            .Parameters("ChequeName").Value = _chequeName
            .Parameters("Bal").Value = _Bal
            .Parameters("Repaypm").Value = _repaypm
            .Parameters("IntRate").Value = _intrate
            .Parameters("StartDate").Value = Date.Now()
            .Parameters("EndDate").Value = DateAdd(DateInterval.Day, 30, Date.Now())
            .Parameters("LastUpdated").Value = Date.Now()

            Dim rowsAffected As Integer
            'open the connection

            If MyCon.State = ConnectionState.Closed Then
                MyCon.Open() 'Open connection
            End If

            rowsAffected = .ExecuteNonQuery
            MyCon.Close()

            If rowsAffected > 0 Then
                'MessageBox.Show("Posting successful", "Posting")
                Call AddSuccessMessage()
            Else
                'MessageBox.Show("Posting failed", "Posting")
                Call ProblemMessage()
            End If

        End With

    End Sub


End Class
