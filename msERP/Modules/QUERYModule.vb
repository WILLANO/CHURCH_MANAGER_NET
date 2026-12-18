Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Configuration
Imports Microsoft.VisualBasic
Imports System.Data.SqlTypes
Imports System.Text.RegularExpressions
Imports System.IO

Module QUERYModule

    Public LoanApplicationRecChanged As Boolean = False


    Public Function myGetData(ByVal oleCommand As String) As DataTable

        If con.State = ConnectionState.Closed Then con.Open()

        'Dim NewCon As New OleDbConnection(GetConString)
        'If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim command As New OleDbCommand(oleCommand, con)

        Dim adapter As OleDbDataAdapter = New OleDbDataAdapter()
        adapter.SelectCommand = command

        Dim table As New DataTable
        table.Locale = System.Globalization.CultureInfo.InvariantCulture
        adapter.Fill(table)

        Return table

    End Function

    Public Function RecordCount(ByVal Query As String, ByVal CountField As String)

        Dim count As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim Rows As New OleDbCommand(Query, con)
        Dim dr As OleDbDataReader = Rows.ExecuteReader()
        Do While dr.Read()
            count = dr(CountField)
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Return count

    End Function

    Public Sub ShowErrorForm(ByVal paramObj As Object, ByVal eMsg As String)

        Dim frm As New ErrorForm
        frm.QueryLabel.Text = "Would you like to send this error log to Sorcha Enterprises Solutions / 0728 172 134?"
        frm.ErrorTextBox.Text = "Manifest Save Error: " & vbCr & eMsg & vbCr

        'For x As Integer = 0 To paramObj.Parameters.Count - 1

        '    frm.errDataGridView.Rows.Add()

        '    frm.errDataGridView(frm.dgvSNo.DisplayIndex, x).Value = x + 1
        '    frm.errDataGridView(frm.dgvField.DisplayIndex, x).Value = paramObj.Parameters(x).ParameterName
        '    frm.errDataGridView(frm.dgvDataType.DisplayIndex, x).Value = paramObj.Parameters(x).DbType
        '    frm.errDataGridView(frm.dgvSize.DisplayIndex, x).Value = paramObj.Parameters(x).Size
        '    frm.errDataGridView(frm.dgvSupplied.DisplayIndex, x).Value = paramObj.Parameters(x).Value

        'Next

        frm.ShowDialog()

        If frm.DialogResult = DialogResult.Yes Then
            'send email to Mambo Software

        End If

    End Sub

#Region "Insert, Edit ItemDepreciation"

    ''' <summary>
    ''' Inserts new ItemDepreciation if DepreciationID value passed = 0; Updates existing ItemDepreciation if DepreciationID value passed > 0
    ''' </summary>
    ''' <param name="DepreciationID">Integer DataType</param>
    ''' <param name="ItemID">Integer DataType</param>
    ''' <param name="isLeased">Boolean DataType</param>
    ''' <param name="LeaseStartDate">Date DataType</param>
    ''' <param name="LeaseEndDate">Date DataType</param>
    ''' <param name="StartingBookValue">Integer DataType</param>
    ''' <param name="AccumulatedDepreciation">Double DataType</param>
    ''' <param name="CurrentBookValue">Double DataType</param>
    ''' <param name="UsefulLife">Integer DataType</param>
    ''' <param name="SalvageValue">Integer DataType</param>
    ''' <param name="UsefulLifeUnits">Integer DataType</param>
    ''' <param name="RemainingLife">Integer DataType</param>
    ''' <param name="DepreciationMethodID">Integer DataType</param>
    ''' <param name="Dated">Date DataType</param>
    ''' <param name="StartDate">Date DataType</param>
    ''' <param name="EndDate">Date DataType</param>
    ''' <param name="DepreciationAccountID">Integer DataType</param>
    ''' <param name="DepreciationRate">Double DataType</param>
    ''' <param name="DepreciationExpense">Double DataType</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveItemDepreciation(
                           ByVal DepreciationID As Integer,
                           ByVal ItemID As Integer,
                           ByVal isLeased As Boolean,
                           ByVal LeaseStartDate As DateTime,
                           ByVal LeaseEndDate As DateTime,
                           ByVal StartingBookValue As Integer,
                           ByVal AccumulatedDepreciation As Double,
                           ByVal CurrentBookValue As Double,
                           ByVal UsefulLife As Integer,
                           ByVal SalvageValue As Integer,
                           ByVal UsefulLifeUnits As Integer,
                           ByVal RemainingLife As Integer,
                           ByVal DepreciationMethodID As Integer,
                           ByVal Dated As DateTime,
                           ByVal StartDate As DateTime,
                           ByVal EndDate As DateTime,
                           ByVal DepreciationAccountID As Integer,
                           ByVal DepreciationRate As Double,
                           ByVal DepreciationExpense As Double,
                           ByVal myGuid As String,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If DepreciationID > 0 Then
            mySQL = "UPDATE [ItemDepreciation] SET " &
                "  [ItemID] = @ItemID" &
                ", [isLeased] = @isLeased" &
                ", [LeaseStartDate] = @LeaseStartDate" &
                ", [LeaseEndDate] = @LeaseEndDate" &
                ", [StartingBookValue] = @StartingBookValue" &
                ", [AccumulatedDepreciation] = @AccumulatedDepreciation" &
                ", [CurrentBookValue] = @CurrentBookValue" &
                ", [UsefulLife] = @UsefulLife" &
                ", [SalvageValue] = @SalvageValue" &
                ", [UsefulLifeUnits] = @UsefulLifeUnits" &
                ", [RemainingLife] = @RemainingLife" &
                ", [DepreciationMethodID] = @DepreciationMethodID" &
                ", [Dated] = @Dated" &
                ", [StartDate] = @StartDate" &
                ", [EndDate] = @EndDate" &
                ", [DepreciationAccountID] = @DepreciationAccountID" &
                ", [DepreciationRate] = @DepreciationRate" &
                ", [DepreciationExpense] = @DepreciationExpense" &
                ", [myGuid] = @myGuid" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([DepreciationID] = @DepreciationID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [ItemDepreciation] " &
                "(" &
                    "  [ItemID]" &
                    ", [isLeased]" &
                    ", [LeaseStartDate]" &
                    ", [LeaseEndDate]" &
                    ", [StartingBookValue]" &
                    ", [AccumulatedDepreciation]" &
                    ", [CurrentBookValue]" &
                    ", [UsefulLife]" &
                    ", [SalvageValue]" &
                    ", [UsefulLifeUnits]" &
                    ", [RemainingLife]" &
                    ", [DepreciationMethodID]" &
                    ", [Dated]" &
                    ", [StartDate]" &
                    ", [EndDate]" &
                    ", [DepreciationAccountID]" &
                    ", [DepreciationRate]" &
                    ", [DepreciationExpense]" &
                    ", [myGuid]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @ItemID" &
                    ", @isLeased" &
                    ", @LeaseStartDate" &
                    ", @LeaseEndDate" &
                    ", @StartingBookValue" &
                    ", @AccumulatedDepreciation" &
                    ", @CurrentBookValue" &
                    ", @UsefulLife" &
                    ", @SalvageValue" &
                    ", @UsefulLifeUnits" &
                    ", @RemainingLife" &
                    ", @DepreciationMethodID" &
                    ", @Dated" &
                    ", @StartDate" &
                    ", @EndDate" &
                    ", @DepreciationAccountID" &
                    ", @DepreciationRate" &
                    ", @DepreciationExpense" &
                    ", @myGuid" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim ACCCon As OleDbConnection = New OleDbConnection(GetConString())
        Dim SQLCon As SqlConnection = New SqlConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            cmd = New OleDbCommand(mySQL, con)
            If con.State = ConnectionState.Closed Then con.Open()

            cmd.Parameters.AddWithValue("@ItemID", ItemID)
            cmd.Parameters.AddWithValue("@isLeased", isLeased)
            cmd.Parameters.AddWithValue("@LeaseStartDate", Date.Parse(LeaseStartDate))
            cmd.Parameters.AddWithValue("@LeaseEndDate", Date.Parse(LeaseEndDate))
            cmd.Parameters.AddWithValue("@StartingBookValue", StartingBookValue)
            cmd.Parameters.AddWithValue("@AccumulatedDepreciation", AccumulatedDepreciation)
            cmd.Parameters.AddWithValue("@CurrentBookValue", CurrentBookValue)
            cmd.Parameters.AddWithValue("@UsefulLife", UsefulLife)
            cmd.Parameters.AddWithValue("@SalvageValue", SalvageValue)
            cmd.Parameters.AddWithValue("@UsefulLifeUnits", UsefulLifeUnits)
            cmd.Parameters.AddWithValue("@RemainingLife", RemainingLife)
            cmd.Parameters.AddWithValue("@DepreciationMethodID", DepreciationMethodID)
            cmd.Parameters.AddWithValue("@Dated", Date.Parse(Dated))
            cmd.Parameters.AddWithValue("@StartDate", Date.Parse(StartDate))
            cmd.Parameters.AddWithValue("@EndDate", Date.Parse(EndDate))
            cmd.Parameters.AddWithValue("@DepreciationAccountID", DepreciationAccountID)
            cmd.Parameters.AddWithValue("@DepreciationRate", DepreciationRate)
            cmd.Parameters.AddWithValue("@DepreciationExpense", DepreciationExpense)
            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If DepreciationID > 0 Then cmd.Parameters.AddWithValue("@DepreciationID", DepreciationID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If con.State = ConnectionState.Open Then con.Close()
            If result = 0 Then

                Dim eMsg As String = "Item Depreciation could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                '  Call RefreshRequired(ItemDepreciationList, DepreciationID)
                Dim newID As String = String.Empty
                If ReturnNewID AndAlso DepreciationID = 0 Then
                    newID = GetFieldVal("[ItemDepreciation]", "[DepreciationID]", "[myGuid] LIKE '" & myGuid & "'")
                    If newID <> "" Then result = CInt(newID)
                End If
                If RecordNoFld <> "" AndAlso DepreciationID = 0 Then
                    If newID = "" Then newID = GetFieldVal("[ItemDepreciation]", "[DepreciationID]", "[myGuid] LIKE '" & myGuid & "'")
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                    Dim rn As Integer = UpdateFieldVal("[ItemDepreciation]", "[DepreciationID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                    If rn <> 1 Then
                        Beep()
                        MainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                End If

            End If

        Catch ex As Exception

            If con.State = ConnectionState.Open Then con.Close()

            Dim eMsg As String = "Item Depreciation save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If con.State = ConnectionState.Open Then con.Close()

        End Try

        Return result

    End Function

#End Region

#Region "Insert, Edit Users"

    ''' <summary>
    ''' Inserts new Users if UsersID value passed = 0; Updates existing Users if UsersID value passed > 0
    ''' </summary>
    ''' <param name="UsersID">Integer DataType</param>
    ''' <param name="RoleID">Integer DataType</param>
    ''' <param name="DepartmentID">Integer DataType</param>
    ''' <param name="SectionID">Integer DataType</param>
    ''' <param name="FirstName">String DataType</param>
    ''' <param name="Surname">String DataType</param>
    ''' <param name="Email">String DataType</param>
    ''' <param name="Username">String DataType</param>
    ''' <param name="Password">String DataType</param>
    ''' <param name="LastLogin">String DataType</param>
    ''' <param name="Duration">String DataType</param>
    ''' <param name="LoginPoint">String DataType</param>
    ''' <param name="GroupID">Integer DataType</param>
    ''' <param name="EmployeeID">Integer DataType</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveUsers( _
                           ByVal UsersID As Integer, _
                           ByVal RoleID As Integer, _
                           ByVal DepartmentID As Integer, _
                           ByVal SectionID As Integer, _
                           ByVal FirstName As String, _
                           ByVal Surname As String, _
                           ByVal Email As String, _
                           ByVal Username As String, _
                           ByVal Password As String, _
                           ByVal LastLogin As String, _
                           ByVal Duration As String, _
                           ByVal LoginPoint As String, _
                           ByVal GroupID As Integer, _
                           ByVal EmployeeID As Integer) As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If UsersID > 0 Then
            mySQL = "UPDATE [Users] SET " & _
                "  [RoleID] = @RoleID" & _
                ", [DepartmentID] = @DepartmentID" & _
                ", [SectionID] = @SectionID" & _
                ", [FirstName] = @FirstName" & _
                ", [Surname] = @Surname" & _
                ", [Email] = @Email" & _
                ", [Username] = @Username" & _
                ", [Password] = @Password" & _
                ", [LastLogin] = @LastLogin" & _
                ", [Duration] = @Duration" & _
                ", [LoginPoint] = @LoginPoint" & _
                ", [GroupID] = @GroupID" & _
                ", [EmployeeID] = @EmployeeID" & _
                ", [LastUpdated] = @LastUpdated" & _
                " WHERE ([UsersID] = @UsersID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [Users] " & _
                "(" & _
                    "  [RoleID]" & _
                    ", [DepartmentID]" & _
                    ", [SectionID]" & _
                    ", [FirstName]" & _
                    ", [Surname]" & _
                    ", [Email]" & _
                    ", [Username]" & _
                    ", [Password]" & _
                    ", [LastLogin]" & _
                    ", [Duration]" & _
                    ", [LoginPoint]" & _
                    ", [GroupID]" & _
                    ", [EmployeeID]" & _
                    ", [LastUpdated]" & _
                ") Values (" & _
                    "  @RoleID" & _
                    ", @DepartmentID" & _
                    ", @SectionID" & _
                    ", @FirstName" & _
                    ", @Surname" & _
                    ", @Email" & _
                    ", @Username" & _
                    ", @Password" & _
                    ", @LastLogin" & _
                    ", @Duration" & _
                    ", @LoginPoint" & _
                    ", @GroupID" & _
                    ", @EmployeeID" & _
                    ", @LastUpdated" & _
                ")"
        End If

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            cmd = New OleDbCommand(mySQL, con)
            If con.State = ConnectionState.Closed Then con.Open()

            'If String.IsNullOrEmpty(myGuid) Then
            '    myGuid = UCase(System.Guid.NewGuid().ToString())
            'Else
            '    If myGuid.Length < 32 Then myGuid = UCase(System.Guid.NewGuid().ToString())
            'End If
            cmd.Parameters.AddWithValue("@RoleID", RoleID)
            cmd.Parameters.AddWithValue("@DepartmentID", DepartmentID)
            cmd.Parameters.AddWithValue("@SectionID", SectionID)
            cmd.Parameters.AddWithValue("@FirstName", FirstName)
            cmd.Parameters.AddWithValue("@Surname", Surname)
            cmd.Parameters.AddWithValue("@Email", Email)
            cmd.Parameters.AddWithValue("@Username", Username)
            cmd.Parameters.AddWithValue("@Password", Password)
            cmd.Parameters.AddWithValue("@LastLogin", LastLogin)
            cmd.Parameters.AddWithValue("@Duration", Duration)
            cmd.Parameters.AddWithValue("@LoginPoint", LoginPoint)
            cmd.Parameters.AddWithValue("@GroupID", GroupID)
            cmd.Parameters.AddWithValue("@EmployeeID", EmployeeID)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If UsersID > 0 Then cmd.Parameters.AddWithValue("@UsersID", UsersID)

            paramObj = cmd.Parameters
            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If con.State = ConnectionState.Open Then con.Close()

            If result = 0 Then

                Dim eMsg As String = "Users could not be saved"
                '   Call ShowErrorForm(paramObj, eMsg)

            Else

            End If

        Catch ex As Exception

            If con.State = ConnectionState.Open Then con.Close()
            Dim eMsg As String = "Users save error: " & vbCr & ex.Message

        Finally

        End Try

        Return result

    End Function

#End Region

    Public Sub SaveJournalBSSQL(ByVal isNew As Boolean, _
                                ByVal JournalBSID As Integer, _
                                ByVal JournalID As Integer, _
                                ByVal ItemID As Integer, _
                                ByVal Description As String, _
                                ByVal Quan As Double, _
                                ByVal Rate As Double, _
                                ByVal Amount As Double, _
                                ByVal TaxID As Integer, _
                                ByVal TaxAmt As Double, _
                                ByVal AccountID As Integer, _
                                ByVal DrCrID As Integer, _
                                ByVal TransTypeID As Integer, _
                                ByVal ActivityID As Integer, _
                                ByVal Reconciled As Boolean, _
                                Optional ByVal AmtDue As Double = 0.0)

        Dim RecAffected As Integer = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            If isNew Then

                Dim Rows As New OleDbCommand("INSERT INTO JournalBS (" & _
                                             "JournalID," & _
                                             "ItemID," & _
                                             "Description," & _
                                             "Quan," & _
                                             "Rate," & _
                                             "Amount," & _
                                             "TaxID," & _
                                             "TaxAmt," & _
                                             "AccountID," & _
                                             "DrCrID," & _
                                             "TransTypeID," & _
                                             "ActivityID," & _
                                             "Reconciled," & _
                                             "AmtDue," & _
                                             "LastUpdated)" & _
                                             " VALUES (" & JournalID & ", " & _
                                             ItemID & ", """ & _
                                             Description & """, " & _
                                             Quan & ", " & _
                                             Rate & ", " & _
                                             Amount & ", " & _
                                             TaxID & ", " & _
                                             TaxAmt & ", " & _
                                             AccountID & ", " & _
                                             DrCrID & ", " & _
                                             TransTypeID & ", " & _
                                             ActivityID & ", " & _
                                             Reconciled & ", " & _
                                             AmtDue & ", '" & _
                                             Date.Now() & "')", NewCon)

                Rows.ExecuteNonQuery()

            Else

                'EDITED
                Dim EditRows As New OleDbCommand("UPDATE JournalBS SET JournalID = " & JournalID & _
                                                 ", ItemID = " & ItemID & ", Description = """ & Description & _
                                                 """, Quan = " & Quan & ", Rate = " & Rate & _
                                                 ", Amount = " & Amount & ", TaxID = " & TaxID & _
                                                 ", TaxAmt = " & TaxAmt & ", AccountID = " & AccountID & _
                                                 ", DrCrID = " & DrCrID & ", TransTypeID = " & TransTypeID & _
                                                 ", ActivityID = " & ActivityID & _
                                                 ", Reconciled = " & Reconciled & _
                                                 ", AmtDue = " & AmtDue & _
                                                 ", LastUpdated = '" & Date.Now() & "' WHERE (JournalBSID = " & JournalBSID & ")", NewCon)

                EditRows.ExecuteNonQuery()

            End If

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Public Sub SaveJournalPLSQL(ByVal isNew As Boolean, _
                                ByVal JournalPLID As Integer, _
                                ByVal JournalID As Integer, _
                                ByVal Description As String, _
                                ByVal Amount As Double, _
                                ByVal TaxID As Integer, _
                                ByVal TaxAmt As Double, _
                                ByVal AccountID As Integer, _
                                ByVal DrCrID As Integer, _
                                ByVal ActivityID As Integer, _
                                ByVal Reconciled As Boolean, _
                                ByVal TrnsTypeID As Integer, _
                                Optional ByVal AmtDue As Double = 0.0)

        Dim RecAffected As Integer = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            If isNew Then

                Dim Rows As New OleDbCommand("INSERT INTO JournalPL (" & _
                                             "JournalID, " & _
                                             "Description, " & _
                                             "Amount, " & _
                                             "TaxID, " & _
                                             "TaxAmt, " & _
                                             "AccountID, " & _
                                             "DrCrID, " & _
                                             "ActivityID, " & _
                                             "Reconciled, " & _
                                             "TransTypeID, " & _
                                             "AmtDue, " & _
                                             "LastUpdated)" & _
                                             " VALUES (" & JournalID & ", """ & _
                                             Description & """, " & _
                                             Amount & ", " & _
                                             TaxID & ", " & _
                                             TaxAmt & ", " & _
                                             AccountID & ", " & _
                                             DrCrID & ", " & _
                                             ActivityID & ", " & _
                                             Reconciled & ", " & _
                                             TrnsTypeID & ", " & _
                                             AmtDue & ", '" & _
                                             Date.Now() & "')", NewCon)

                RecAffected = Rows.ExecuteNonQuery()

            Else

                'EDITED
                Dim EditRows As New OleDbCommand("UPDATE JournalPL SET JournalID = " & JournalID & _
                                                 ", Description = """ & Description & """, Amount = " & Amount & _
                                                 ", TaxID = " & TaxID & ", TaxAmt = " & TaxAmt & _
                                                 ", AccountID = " & AccountID & ", DrCrID = " & DrCrID & _
                                                 ", ActivityID = " & ActivityID & _
                                                 ", Reconciled = " & Reconciled & _
                                                 ", TransTypeID = " & TrnsTypeID & _
                                                 ", AmtDue = " & AmtDue & _
                                                 ", LastUpdated = '" & Date.Now() & "' WHERE (JournalPLID = " & JournalPLID & ")", NewCon)

                RecAffected = EditRows.ExecuteNonQuery()

            End If

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub
#Region "Insert, Edit POItemsRequest"

    ''' <summary>
    ''' Inserts new POItemsRequest if PORequestID value passed = 0; Updates existing POItemsRequest if PORequestID value passed > 0
    ''' </summary>
    ''' <param name="PORequestID">Integer DataType</param>
    ''' <param name="MyGUID">String DataType</param>
    ''' <param name="RequestTypeID">Integer DataType</param>
    ''' <param name="PONumber">String DataType</param>
    ''' <param name="CurrencyID">Integer DataType</param>
    ''' <param name="Description">String DataType</param>
    ''' <param name="UserID">Integer DataType</param>
    ''' <param name="DateRequested">Date DataType</param>
    ''' <param name="DateRequired">Date DataType</param>
    ''' <param name="Issued">Boolean DataType</param>
    ''' <param name="POCreated">Boolean DataType</param>
    ''' <param name="Cancelled">Boolean DataType</param>
    ''' <param name="Approved">Boolean DataType</param>
    ''' <param name="Received">Boolean DataType</param>
    ''' <param name="Ordered">Boolean DataType</param>
    ''' <param name="Pending">Boolean DataType</param>
    ''' <param name="Memo">String DataType</param>
    ''' <param name="ProjectID">Integer DataType</param>
    ''' <param name="GrantID">Integer DataType</param>
    ''' <param name="Level">Integer DataType</param>
    ''' <param name="EmployeeID">Integer DataType</param>
    ''' <param name="CheckedStatusID">Integer DataType</param>
    ''' <param name="CheckedByID">Integer DataType</param>
    ''' <param name="CheckedNote">String DataType</param>
    ''' <param name="CheckedDate">Date DataType</param>
    ''' <param name="ApprovedStatusID">Integer DataType</param>
    ''' <param name="ApprovedByID">Integer DataType</param>
    ''' <param name="ApprovedNote">String DataType</param>
    ''' <param name="ApprovedDate">Date DataType</param>
    ''' <param name="AuthorisedStatusID">Integer DataType</param>
    ''' <param name="AuthorisedByID">Integer DataType</param>
    ''' <param name="AuthorisedNote">String DataType</param>
    ''' <param name="AuthorisedDate">Date DataType</param>
    ''' <param name="ClearedStatusID">Integer DataType</param>
    ''' <param name="ClearedByID">Integer DataType</param>
    ''' <param name="ClearedNote">String DataType</param>
    ''' <param name="ClearedDate">Date DataType</param>
    ''' <param name="AuditedStatusID">Integer DataType</param>
    ''' <param name="AuditedByID">Integer DataType</param>
    ''' <param name="AuditedNote">String DataType</param>
    ''' <param name="AuditedDate">Date DataType</param>
    ''' <param name="TotalAmt">Double DataType</param>
    ''' <param name="DepartmentID">Integer DataType</param>
    ''' <param name="AttachedDocuments">String DataType</param>
    ''' <param name="CountyID">Integer DataType</param>
    ''' <param name="isPetrol">Boolean DataType</param>
    ''' <param name="Km">Integer DataType</param>
    ''' <param name="lperkm">Integer DataType</param>
    ''' <param name="FuelLitres">Integer DataType</param>
    ''' <param name="FuelRate">Integer DataType</param>
    ''' <param name="OilLitres">Integer DataType</param>
    ''' <param name="OilRate">Integer DataType</param>
    ''' <param name="FuelOilBudget">Double DataType</param>
    ''' <param name="DSABudget">Double DataType</param>
    ''' <param name="ContingencyBudget">Double DataType</param>
    ''' <param name="TotalBudget">Double DataType</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SavePOItemsRequest( _
                           ByVal PORequestID As Integer, _
                           ByVal MyGUID As String, _
                           ByVal RequestTypeID As Integer, _
                           ByVal PONumber As String, _
                           ByVal CurrencyID As Integer, _
                           ByVal Description As String, _
                           ByVal UserID As Integer, _
                           ByVal DateRequested As Date, _
                           ByVal DateRequired As Date, _
                           ByVal Issued As Boolean, _
                           ByVal POCreated As Boolean, _
                           ByVal Cancelled As Boolean, _
                           ByVal Approved As Boolean, _
                           ByVal Received As Boolean, _
                           ByVal Ordered As Boolean, _
                           ByVal Pending As Boolean, _
                           ByVal Memo As String, _
                           ByVal ProjectID As Integer, _
                           ByVal GrantID As Integer, _
                           ByVal Level As Integer, _
                           ByVal EmployeeID As Integer, _
                           ByVal CheckedStatusID As Integer, _
                           ByVal CheckedByID As Integer, _
                           ByVal CheckedNote As String, _
                           ByVal CheckedDate As Date, _
                           ByVal ApprovedStatusID As Integer, _
                           ByVal ApprovedByID As Integer, _
                           ByVal ApprovedNote As String, _
                           ByVal ApprovedDate As Date, _
                           ByVal AuthorisedStatusID As Integer, _
                           ByVal AuthorisedByID As Integer, _
                           ByVal AuthorisedNote As String, _
                           ByVal AuthorisedDate As Date, _
                           ByVal ClearedStatusID As Integer, _
                           ByVal ClearedByID As Integer, _
                           ByVal ClearedNote As String, _
                           ByVal ClearedDate As Date, _
                           ByVal AuditedStatusID As Integer, _
                           ByVal AuditedByID As Integer, _
                           ByVal AuditedNote As String, _
                           ByVal AuditedDate As Date, _
                           ByVal TotalAmount As Double, _
                           ByVal DepartmentID As Integer, _
                           ByVal AttachedDocuments As String, _
                           ByVal CountyID As Integer, _
                           ByVal isPetrol As Boolean, _
                           ByVal Km As Integer, _
                           ByVal lperkm As Integer, _
                           ByVal FuelLitres As Integer, _
                           ByVal FuelRate As Integer, _
                           ByVal OilLitres As Integer, _
                           ByVal OilRate As Integer, _
                           ByVal FuelOilBudget As Double, _
                           ByVal DSABudget As Double, _
                           ByVal ContigencyBudget As Double, _
                           ByVal TotalBudget As Double) As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If PORequestID > 0 Then
            mySQL = "UPDATE [POItemsRequest] SET " & _
                "  [MyGUID] = @MyGUID" & _
                ", [RequestTypeID] = @RequestTypeID" & _
                ", [PONumber] = @PONumber" & _
                ", [CurrencyID] = @CurrencyID" & _
                ", [Description] = @Description" & _
                ", [UserID] = @UserID" & _
                ", [DateRequested] = @DateRequested" & _
                ", [DateRequired] = @DateRequired" & _
                ", [Issued] = @Issued" & _
                ", [POCreated] = @POCreated" & _
                ", [Cancelled] = @Cancelled" & _
                ", [Approved] = @Approved" & _
                ", [Received] = @Received" & _
                ", [Ordered] = @Ordered" & _
                ", [Pending] = @Pending" & _
                ", [Memo] = @Memo" & _
                ", [ProjectID] = @ProjectID" & _
                ", [GrantID] = @GrantID" & _
                ", [Level] = @Level" & _
                ", [EmployeeID] = @EmployeeID" & _
                ", [CheckedStatusID] = @CheckedStatusID" & _
                ", [CheckedByID] = @CheckedByID" & _
                ", [CheckedNote] = @CheckedNote" & _
                ", [CheckedDate] = @CheckedDate" & _
                ", [ApprovedStatusID] = @ApprovedStatusID" & _
                ", [ApprovedByID] = @ApprovedByID" & _
                ", [ApprovedNote] = @ApprovedNote" & _
                ", [ApprovedDate] = @ApprovedDate" & _
                ", [AuthorisedStatusID] = @AuthorisedStatusID" & _
                ", [AuthorisedByID] = @AuthorisedByID" & _
                ", [AuthorisedNote] = @AuthorisedNote" & _
                ", [AuthorisedDate] = @AuthorisedDate" & _
                ", [ClearedStatusID] = @ClearedStatusID" & _
                ", [ClearedByID] = @ClearedByID" & _
                ", [ClearedNote] = @ClearedNote" & _
                ", [ClearedDate] = @ClearedDate" & _
                ", [AuditedStatusID] = @AuditedStatusID" & _
                ", [AuditedByID] = @AuditedByID" & _
                ", [AuditedNote] = @AuditedNote" & _
                ", [AuditedDate] = @AuditedDate" & _
                ", [TotalAmount] = @TotalAmount" & _
                ", [DepartmentID] = @DepartmentID" & _
                ", [AttachedDocuments] = @AttachedDocuments" & _
                ", [CountyID] = @CountyID" & _
                ", [isPetrol] = @isPetrol" & _
                ", [Km] = @Km" & _
                ", [lperkm] = @lperkm" & _
                ", [FuelLitres] = @FuelLitres" & _
                ", [FuelRate] = @FuelRate" & _
                ", [OilLitres] = @OilLitres" & _
                ", [OilRate] = @OilRate" & _
                ", [FuelOilBudget] = @FuelOilBudget" & _
                ", [DSABudget] = @DSABudget" & _
                ", [ContigencyBudget] = @ContigencyBudget" & _
                ", [TotalBudget] = @TotalBudget" & _
                ", [LastUpdated] = @LastUpdated" & _
                " WHERE ([PORequestID] = @PORequestID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [POItemsRequest] " & _
                "(" & _
                    "  [MyGUID]" & _
                    ", [RequestTypeID]" & _
                    ", [PONumber]" & _
                    ", [CurrencyID]" & _
                    ", [Description]" & _
                    ", [UserID]" & _
                    ", [DateRequested]" & _
                    ", [DateRequired]" & _
                    ", [Issued]" & _
                    ", [POCreated]" & _
                    ", [Cancelled]" & _
                    ", [Approved]" & _
                    ", [Received]" & _
                    ", [Ordered]" & _
                    ", [Pending]" & _
                    ", [Memo]" & _
                    ", [ProjectID]" & _
                    ", [GrantID]" & _
                    ", [Level]" & _
                    ", [EmployeeID]" & _
                    ", [CheckedStatusID]" & _
                    ", [CheckedByID]" & _
                    ", [CheckedNote]" & _
                    ", [CheckedDate]" & _
                    ", [ApprovedStatusID]" & _
                    ", [ApprovedByID]" & _
                    ", [ApprovedNote]" & _
                    ", [ApprovedDate]" & _
                    ", [AuthorisedStatusID]" & _
                    ", [AuthorisedByID]" & _
                    ", [AuthorisedNote]" & _
                    ", [AuthorisedDate]" & _
                    ", [ClearedStatusID]" & _
                    ", [ClearedByID]" & _
                    ", [ClearedNote]" & _
                    ", [ClearedDate]" & _
                    ", [AuditedStatusID]" & _
                    ", [AuditedByID]" & _
                    ", [AuditedNote]" & _
                    ", [AuditedDate]" & _
                    ", [TotalAmount]" & _
                    ", [DepartmentID]" & _
                    ", [AttachedDocuments]" & _
                    ", [CountyID]" & _
                    ", [isPetrol]" & _
                    ", [Km]" & _
                    ", [lperkm]" & _
                    ", [FuelLitres]" & _
                    ", [FuelRate]" & _
                    ", [OilLitres]" & _
                    ", [OilRate]" & _
                    ", [FuelOilBudget]" & _
                    ", [DSABudget]" & _
                    ", [ContigencyBudget]" & _
                    ", [TotalBudget]" & _
                    ", [LastUpdated]" & _
                ") Values (" & _
                    "  @MyGUID" & _
                    ", @RequestTypeID" & _
                    ", @PONumber" & _
                    ", @CurrencyID" & _
                    ", @Description" & _
                    ", @UserID" & _
                    ", @DateRequested" & _
                    ", @DateRequired" & _
                    ", @Issued" & _
                    ", @POCreated" & _
                    ", @Cancelled" & _
                    ", @Approved" & _
                    ", @Received" & _
                    ", @Ordered" & _
                    ", @Pending" & _
                    ", @Memo" & _
                    ", @ProjectID" & _
                    ", @GrantID" & _
                    ", @Level" & _
                    ", @EmployeeID" & _
                    ", @CheckedStatusID" & _
                    ", @CheckedByID" & _
                    ", @CheckedNote" & _
                    ", @CheckedDate" & _
                    ", @ApprovedStatusID" & _
                    ", @ApprovedByID" & _
                    ", @ApprovedNote" & _
                    ", @ApprovedDate" & _
                    ", @AuthorisedStatusID" & _
                    ", @AuthorisedByID" & _
                    ", @AuthorisedNote" & _
                    ", @AuthorisedDate" & _
                    ", @ClearedStatusID" & _
                    ", @ClearedByID" & _
                    ", @ClearedNote" & _
                    ", @ClearedDate" & _
                    ", @AuditedStatusID" & _
                    ", @AuditedByID" & _
                    ", @AuditedNote" & _
                    ", @AuditedDate" & _
                    ", @TotalAmount" & _
                    ", @DepartmentID" & _
                    ", @AttachedDocuments" & _
                    ", @CountyID" & _
                    ", @isPetrol" & _
                    ", @Km" & _
                    ", @lperkm" & _
                    ", @FuelLitres" & _
                    ", @FuelRate" & _
                    ", @OilLitres" & _
                    ", @OilRate" & _
                    ", @FuelOilBudget" & _
                    ", @DSABudget" & _
                    ", @ContigencyBudget" & _
                    ", @TotalBudget" & _
                    ", @LastUpdated" & _
                ")"
        End If

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New OleDbCommand(mySQL, con)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If String.IsNullOrEmpty(MyGUID) Then
                MyGUID = UCase(System.Guid.NewGuid().ToString())
            Else
                If MyGUID.Length < 32 Then MyGUID = UCase(System.Guid.NewGuid().ToString())
            End If
            cmd.Parameters.AddWithValue("@MyGUID", MyGUID)
            cmd.Parameters.AddWithValue("@RequestTypeID", RequestTypeID)
            cmd.Parameters.AddWithValue("@PONumber", PONumber)
            cmd.Parameters.AddWithValue("@CurrencyID", CurrencyID)
            cmd.Parameters.AddWithValue("@Description", Description)
            cmd.Parameters.AddWithValue("@UserID", UserID)
            cmd.Parameters.AddWithValue("@DateRequested", Date.Parse(DateRequested))
            cmd.Parameters.AddWithValue("@DateRequired", Date.Parse(DateRequired))
            cmd.Parameters.AddWithValue("@Issued", Issued)
            cmd.Parameters.AddWithValue("@POCreated", POCreated)
            cmd.Parameters.AddWithValue("@Cancelled", Cancelled)
            cmd.Parameters.AddWithValue("@Approved", Approved)
            cmd.Parameters.AddWithValue("@Received", Received)
            cmd.Parameters.AddWithValue("@Ordered", Ordered)
            cmd.Parameters.AddWithValue("@Pending", Pending)
            cmd.Parameters.AddWithValue("@Memo", Memo)
            cmd.Parameters.AddWithValue("@ProjectID", ProjectID)
            cmd.Parameters.AddWithValue("@GrantID", GrantID)
            cmd.Parameters.AddWithValue("@Level", Level)
            cmd.Parameters.AddWithValue("@EmployeeID", EmployeeID)
            cmd.Parameters.AddWithValue("@CheckedStatusID", CheckedStatusID)
            cmd.Parameters.AddWithValue("@CheckedByID", CheckedByID)
            cmd.Parameters.AddWithValue("@CheckedNote", CheckedNote)
            cmd.Parameters.AddWithValue("@CheckedDate", Date.Parse(CheckedDate))
            cmd.Parameters.AddWithValue("@ApprovedStatusID", ApprovedStatusID)
            cmd.Parameters.AddWithValue("@ApprovedByID", ApprovedByID)
            cmd.Parameters.AddWithValue("@ApprovedNote", ApprovedNote)
            cmd.Parameters.AddWithValue("@ApprovedDate", Date.Parse(ApprovedDate))
            cmd.Parameters.AddWithValue("@AuthorisedStatusID", AuthorisedStatusID)
            cmd.Parameters.AddWithValue("@AuthorisedByID", AuthorisedByID)
            cmd.Parameters.AddWithValue("@AuthorisedNote", AuthorisedNote)
            cmd.Parameters.AddWithValue("@AuthorisedDate", Date.Parse(AuthorisedDate))
            cmd.Parameters.AddWithValue("@ClearedStatusID", ClearedStatusID)
            cmd.Parameters.AddWithValue("@ClearedByID", ClearedByID)
            cmd.Parameters.AddWithValue("@ClearedNote", ClearedNote)
            cmd.Parameters.AddWithValue("@ClearedDate", Date.Parse(ClearedDate))
            cmd.Parameters.AddWithValue("@AuditedStatusID", AuditedStatusID)
            cmd.Parameters.AddWithValue("@AuditedByID", AuditedByID)
            cmd.Parameters.AddWithValue("@AuditedNote", AuditedNote)
            cmd.Parameters.AddWithValue("@AuditedDate", Date.Parse(AuditedDate))
            cmd.Parameters.AddWithValue("@TotalAmout", TotalAmount)
            cmd.Parameters.AddWithValue("@DepartmentID", DepartmentID)
            cmd.Parameters.AddWithValue("@AttachedDocuments", AttachedDocuments)
            cmd.Parameters.AddWithValue("@CountyID", CountyID)
            cmd.Parameters.AddWithValue("@isPetrol", isPetrol)
            cmd.Parameters.AddWithValue("@Km", Km)
            cmd.Parameters.AddWithValue("@lperkm", lperkm)
            cmd.Parameters.AddWithValue("@FuelLitres", FuelLitres)
            cmd.Parameters.AddWithValue("@FuelRate", FuelRate)
            cmd.Parameters.AddWithValue("@OilLitres", OilLitres)
            cmd.Parameters.AddWithValue("@OilRate", OilRate)
            cmd.Parameters.AddWithValue("@FuelOilBudget", FuelOilBudget)
            cmd.Parameters.AddWithValue("@DSABudget", DSABudget)
            cmd.Parameters.AddWithValue("@ContigencyBudget", ContigencyBudget)
            cmd.Parameters.AddWithValue("@TotalBudget", TotalBudget)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If PORequestID > 0 Then cmd.Parameters.AddWithValue("@PORequestID", PORequestID)

            paramObj = cmd.Parameters
            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If con.State = ConnectionState.Open Then con.Close()
            End If

            If result = 0 Then
                Dim eMsg As String = "POItemsRequest could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If con.State = ConnectionState.Open Then con.Close()
            End If
            Dim eMsg As String = "POItemsRequest save error: " & vbCr & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

        End Try

        Return result

    End Function

#End Region

    Public Sub SavePSSQL(ByVal isNew As Boolean, _
                               ByVal POStoreID As Integer, _
                                ByVal PIID As Integer, _
                                ByVal ItemID As Integer, _
                                ByVal Description As String, _
                                ByVal Quan As Double, _
                                ByVal Rate As Double, _
                                ByVal Amount As Double, _
                                ByVal UserID As Integer, _
                                ByVal EmployeeID As Integer, _
                                ByVal ProjectID As Integer, _
                                ByVal bsCurrID As Integer, _
                                ByVal GrantID As Integer, _
                                ByVal Level As Integer, _
                                ByVal myMemo As String, _
                                ByVal DRequested As Date, _
                                ByVal DRequired As Date, _
                                ByVal Approved As Integer, _
                                ByVal Level2ID As Integer)


        Dim RecAffected As Integer = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        If Approved = True Then Approved = True Else Approved = False
        Try

            If isNew Then

                Dim Rows As New OleDbCommand("INSERT INTO POStore (" & _
                                             "PIID," & _
                                             "ItemID," & _
                                             "Description," & _
                                             "Quantity," & _
                                             "Rate," & _
                                             "TotalAmt," & _
                                             "UserID," & _
                                             "EmployeeID," & _
                                             "ProjectID," & _
                                             "[CurrencyID]," & _
                                            "[GrantID]," & _
                                            "[LevelID]," & _
                                            "[Level]," & _
                                            "[isApproved]," & _
                                            "[QuantityIssued]," & _
                                            "[TotalIssued]," & _
                                            "[DateRequested]," & _
                                            "[DateRequired]," & _
                                            "LastUpdated)" & _
                                             " VALUES (" & PIID & ", " & _
                                             ItemID & ", '" & _
                                             Description & "', " & _
                                             Quan & ", " & _
                                             Rate & ", " & _
                                             Amount & ", " & _
                                             UserID & ", " & _
                                             EmployeeID & ", " & _
                                             ProjectID & ", " & _
                                             bsCurrID & ", " & _
                                             GrantID & ", " & _
                                             Level2ID & ", " & _
                                             Level & ", " & _
                                              Approved & ", " & _
                                            0 & ", " & _
                                             0 & ", #" & _
                                             DRequested & "#, #" & _
                                            DRequired & "#, #" & _
                                             Date.Now() & "#)", NewCon)

                Rows.ExecuteNonQuery()

            Else

                'EDITED

                Dim EditRows As New OleDbCommand("UPDATE POStore SET PIID = " & PIID & _
                                                 ", ItemID = " & ItemID & _
                                                 ", Description = '" & Description & _
                                                 "', Quantity = " & Quan & _
                                                 ", Rate = " & Rate & _
                                                ", TotalAmt = " & Amount & _
                                                 ", UserID = " & UserID & _
                                                 ", EmployeeID = " & EmployeeID & _
                                                 ", [ProjectID] = " & ProjectID & _
                                                ", [CurrencyID] = " & bsCurrID & _
                                                 ", [GrantID] = " & GrantID & _
                                                 ", [LevelID] = " & Level2ID & _
                                                 ", [Level] = " & Level & _
                                                 ", [isApproved] = " & Level & _
                                                 ", DateRequested = #" & DRequested & _
                                                "#, DateRequired = #" & DRequired & _
                                                "#, LastUpdated = #" & Date.Now() & _
                                                 "# WHERE (POStoreID = " & POStoreID & ")", NewCon)

                EditRows.ExecuteNonQuery()

            End If

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

#Region "Delete Purchase Requisitions"

    Public Sub DelPurchaseRequisition(ByVal RequisitionID As Integer)

        Try
            'Given a JournalID, delete all associated PLDetails 
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM POPurchaseRequisition WHERE PIID = " & RequisitionID, NewCon)
            dr = delRows.ExecuteReader()
            dr.Close()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Purchase Requisition Details: " & ex.Message)
        End Try

    End Sub

    Public Sub DelStoreRequisition(ByVal RequisitionID As Integer)

        Try
            'Given a JournalID, delete all associated PLDetails 
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM POStore WHERE PIID = " & RequisitionID, NewCon)
            dr = delRows.ExecuteReader()
            dr.Close()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Store Requisition Details: " & ex.Message)
        End Try

    End Sub

    Public Sub DelVehicleRequisition(ByVal RequisitionID As Integer)

        Try
            'Given a JournalID, delete all associated PLDetails 
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM POVehicleRequest WHERE PIID = " & RequisitionID, NewCon)
            dr = delRows.ExecuteReader()
            dr.Close()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Vehicle Requisition Details: " & ex.Message)
        End Try

    End Sub

#End Region

End Module
