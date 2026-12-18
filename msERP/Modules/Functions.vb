Imports System.Data
Imports System.Data.OleDb
Imports System.Configuration

Imports System.Windows.Forms
Imports System.ComponentModel
Imports System.Text.RegularExpressions

Module Functions

    Public TenUnitName As String = ""

    Public SrchItmCod As String = ""
    Public SrchItmID As Integer = 0
    Public SrchComplete As Boolean = False
    Public cmd, cmd1, cmd2, cmd3, cmd4 As OleDbCommand

    ''' <summary>
    ''' Confirm that an email address is valid
    ''' in format
    ''' </summary>
    ''' <param name="emailAddress">Full email address to validate</param>
    ''' <returns>True if email address is valid</returns>
    Public Function ValidateEmailAddress(ByVal emailAddress As String) As Boolean

        Try

            Dim expression As New Regex("\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}")

            ' test email address with expression
            If (expression.IsMatch(emailAddress)) Then
                ' is valid email address
                Return True
            Else
                ' is not valid email address
                Return False
            End If

        Catch ex As Exception

            MessageBox.Show("Email validation error: " & vbCr & ex.ToString(), "Validation Error", MessageBoxButtons.OK)
            Return False

        End Try

    End Function

    Public Function GetEmailAdress(ByVal UserID As Integer) As String

        'Dim Item As String = ""
        'Dim NewCon As New SqlConnection(GetConString)
        'If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        'Dim dr As SqlDataReader
        'Dim Rows As New SqlCommand
        'Dim myStr As String = "SELECT Email FROM Users WHERE UsersID = " & UserID
        'Rows.CommandText = myStr
        'Rows.Connection = NewCon
        'dr = Rows.ExecuteReader()
        'Do While dr.Read()
        '    Item = ""
        '    If Not dr("Email") Is DBNull.Value Then Item = dr("Email")
        '    Exit Do
        'Loop

        'If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        'If NewCon.State = ConnectionState.Open Then NewCon.Close()

        'Return Item

    End Function

    Public Sub GetTaxStatus(ByVal myID As Integer)


    End Sub

    Sub LogFunc(ByVal st1 As String, ByVal st2 As String)
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim cb As String = "insert into Logs(UserID,Dated,Operation) VALUES (@d1,@d2,@d3)"
        cmd = New OleDbCommand(cb)
        cmd.Connection = NewCon
        cmd.Parameters.AddWithValue("@d1", st1)
        cmd.Parameters.AddWithValue("@d2", System.DateTime.Now)
        cmd.Parameters.AddWithValue("@d3", st2)
        cmd.ExecuteReader()
        NewCon.Close()
    End Sub

    Public Function GetFieldValSMS(ByVal myTab As String, ByVal rField As String, ByVal FieldVal As String, _
                                 Optional ByVal FieldVal2 As String = "", Optional ByVal FieldVal3 As String = "", _
                                 Optional ByVal FieldVal4 As String = "", Optional ByVal FieldVal5 As String = "", _
                                 Optional ByVal separator As String = "|", Optional ByVal multipleRows As Boolean = False, _
                                 Optional ByVal OrderBy As String = "", Optional ByVal TopRecords As Integer = 0, _
                                 Optional ByVal Unique As Boolean = False, Optional ByVal ConString As String = "") As Object

        Dim value As String = String.Empty
        Dim valueRows() As String = Nothing
        Dim mySQL As String = String.Empty


        Dim myField As String = FieldVal
        Dim myField2 As String = FieldVal2
        Dim myField3 As String = FieldVal3
        Dim myField4 As String = FieldVal3
        Dim myField5 As String = FieldVal3

        Dim rFields() As String = Nothing

        Try

            Dim field As String = String.Empty
            If rField.Contains(",") Then
                rFields = rField.Split(",")
                For Each st As String In rFields
                    If st.Trim.StartsWith("[") AndAlso st.Trim.EndsWith("]") Then st = st.Trim Else st = "[" & st.Trim & "]"
                    If field = "" Then field = st.Trim Else field &= ", " & st.Trim
                Next
            Else
                If rField.Trim.StartsWith("[") AndAlso rField.Trim.EndsWith("]") Then field = rField.Trim Else field = "[" & rField.Trim & "]"
            End If

            If FieldVal <> "" Then
                myField = FormatSQL(FieldVal)
                If myField = "" Then
                    Call ShowErrorForm(Nothing, "Get Field Value Error : " & myTab)
                    Return ""
                End If
            End If
            If FieldVal2 <> "" Then
                myField2 = FormatSQL(FieldVal2)
                If myField2 = "" Then
                    Call ShowErrorForm(Nothing, "Get Field Value Error : " & myTab)
                    Return ""
                End If
            End If

            If FieldVal3 <> "" Then
                myField3 = FormatSQL(FieldVal3)
                If myField3 = "" Then
                    Call ShowErrorForm(Nothing, "Get Field Value Error : " & myTab)
                    Return ""
                End If
            End If
            If FieldVal4 <> "" Then
                myField4 = FormatSQL(FieldVal4)
                If myField4 = "" Then
                    Call ShowErrorForm(Nothing, "Get Field Value Error : " & myTab)
                    Return ""
                End If
            End If
            If FieldVal5 <> "" Then
                myField5 = FormatSQL(FieldVal5)
                If myField5 = "" Then
                    Call ShowErrorForm(Nothing, "Get Field Value Error : " & myTab)
                    Return ""
                End If
            End If

            Dim Tops As String = String.Empty
            If TopRecords > 0 Then Tops = "Top " & TopRecords

            Dim Distinct As String = String.Empty
            If Unique Then Distinct = "DISTINCT"

            If myTab.Trim.StartsWith("[") AndAlso myTab.Trim.EndsWith("]") Then myTab = myTab.Trim Else myTab = "[" & myTab.Trim & "]"
            mySQL = "SELECT " & Distinct & " " & Tops & " " & field & " FROM " & myTab

            If myField <> "" Then
                mySQL &= " WHERE " &
                    "(" &
                         myField
                If FieldVal2.Length > 0 Then mySQL &=
                        ") And (" & myField2
                If FieldVal3.Length > 0 Then mySQL &=
                        ") And (" & myField3
                If FieldVal4.Length > 0 Then mySQL &=
                        ") And (" & myField4
                If FieldVal5.Length > 0 Then mySQL &=
                        ") And (" & myField5
                mySQL &=
                    ")"

            End If

            If OrderBy <> "" Then
                Dim order As String = String.Empty
                If OrderBy.Contains(",") Then
                    Dim orders() As String = OrderBy.Split(",")
                    For Each o As String In orders
                        If UCase(o).Contains(" ASC") Or UCase(o).Contains(" DESC") Then
                            If order = "" Then order = o Else order &= ", " & o
                        Else 'by default, order asc
                            If order = "" Then order = o & " ASC" Else order &= ", " & o & " ASC"
                        End If
                    Next
                Else
                    If UCase(OrderBy).Contains(" ASC") Or UCase(OrderBy).Contains(" DESC") Then
                        order = OrderBy
                    Else 'by default, order asc
                        order = OrderBy & " ASC"
                    End If
                End If
                mySQL &= " ORDER BY " & order
            End If

        Catch ex As Exception
            MessageBox.Show("GetFieldValue failed To compose the required statement" & vbLf & myTab,
                            "GetFieldValue", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Return String.Empty
        End Try

        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing
        'Dim GetConString As String = Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\Accounts.accdb"
        'Dim cn As SqlConnection = New SqlConnection(GetConString)

        'this procedure may be called within a table loop, therefore it needs its own connection object
        Dim acon As OleDbConnection = Nothing
        Try

            'select the database type here...
            If ConString = "" Then ConString = GetConString()

            acon = New OleDbConnection(ConString)
            cmd = New OleDbCommand(mySQL, acon)
            dr = CType(odr, OleDbDataReader) 'type conversion, however it is still not invoking intellisense...
            If acon.State = ConnectionState.Closed Then acon.Open()

            dr = cmd.ExecuteReader()

            Dim valStr As String = String.Empty
            If dr.HasRows Then
                Dim i As Integer = 0
                While dr.Read
                    value = String.Empty
                    If rFields IsNot Nothing Then
                        For c As Integer = 0 To dr.FieldCount - 1
                            If c = 0 Then
                                If Not IsDBNull(dr(c)) Then value = dr(c) Else value = ""
                            Else
                                If Not IsDBNull(dr(c)) Then value &= separator & dr(c) Else value &= separator & ""
                            End If
                        Next
                    Else
                        Dim c As Integer = 0
                        If rField = "*" Then
                            For c = 0 To dr.FieldCount - 1
                                If c = 0 Then
                                    If Not IsDBNull(dr(c)) Then value = dr(c) Else value = ""
                                Else
                                    If Not IsDBNull(dr(c)) Then value &= separator & dr(c) Else value &= separator & ""
                                End If
                            Next
                        Else
                            'If rField.Trim.StartsWith("[") Then rField = rField.Trim.Replace("[", "").Replace("]", "")
                            'If Not IsDBNull(dr(rField)) Then value = dr(rField) Else value = ""
                            If Not IsDBNull(dr(c)) Then value = dr(c) Else value = ""
                        End If
                    End If
                    If multipleRows Then
                        'If valStr = "" Then valStr = value Else valStr &= "^" & value
                        If i = 0 Then valStr = value Else valStr &= "^" & value
                    Else
                        Exit While
                    End If
                    i += 1
                End While
            End If
            If multipleRows Then valueRows = valStr.Split("^")

            'If value > 0 Then
            '    'MainMDI.StatusLabel.Text = "Country successfully added"
            'Else
            '    'MainMDI.StatusLabel.Text = "Adding Country failed"
            'End If

        Catch ex As Exception

            'close depending on the database type
            If acon.State = ConnectionState.Open Then acon.Close()

            Call ShowErrorForm(Nothing, "Get Field Value: " & myTab & vbCr & " " & ex.Message)

        Finally

            If Not dr Is Nothing Then dr = Nothing
            If Not cmd Is Nothing Then cmd.Dispose()
            If acon.State = ConnectionState.Open Then acon.Close()

        End Try

        If multipleRows Then Return valueRows Else Return value

    End Function
    Public Function ValidatePassword(ByVal pwd As String,
        Optional ByVal minLength As Integer = 8,
        Optional ByVal numUpper As Integer = 1,
        Optional ByVal numLower As Integer = 1,
        Optional ByVal numNumbers As Integer = 1,
        Optional ByVal numSpecial As Integer = 1) As Boolean

        ' Replace [A-Z] with \p{Lu}, to allow for Unicode uppercase letters.
        Dim upper As New System.Text.RegularExpressions.Regex("[A-Z]")
        Dim lower As New System.Text.RegularExpressions.Regex("[a-z]")
        Dim number As New System.Text.RegularExpressions.Regex("[0-9]")
        ' Special is "none of the above".
        Dim special As New System.Text.RegularExpressions.Regex("[^a-zA-Z0-9]")

        ' Check the length.
        Select Case upper.Matches(pwd).Count

        End Select

        If Len(pwd) < minLength Then Return False
        ' Check for minimum number of occurrences.
        If upper.Matches(pwd).Count < numUpper Then Return False
        If lower.Matches(pwd).Count < numLower Then Return False
        If number.Matches(pwd).Count < numNumbers Then Return False
        If special.Matches(pwd).Count < numSpecial Then Return False

        ' Passed all checks.
        Return True
    End Function

    ''' <summary>
    ''' Deletes record from myTable given the logic of field name and value
    ''' </summary>
    ''' <param name="myTable">Table name to delete record from</param>
    ''' <param name="Logic1">1st Logic of record selection, eg "ID = 1"</param>
    ''' <param name="Logic2">2nd Logic of record selection, eg "FirstName LIKE 'John'"</param>
    ''' <param name="Logic3">3rd Logic of record selection, eg "Active = False"</param>
    ''' <remarks></remarks>
    Public Function DeleteRecordSQL(ByVal myTable As String, _
                               Optional ByVal Logic1 As String = "", _
                               Optional ByVal Logic2 As String = "", _
                               Optional ByVal Logic3 As String = "") As Integer

        Dim del As Integer = 0

        Dim mySQL As String = String.Empty
        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing

        mySQL = "DELETE FROM " & myTable

        Dim ac As New OleDbConnection(GetConString)

        Try

            If Logic1 <> "" Then
                mySQL &= " WHERE (" & Logic1 & ")"
            ElseIf Logic2 <> "" Then
                If Logic1 <> "" Then
                    mySQL &= " AND (" & Logic2 & ")"
                Else
                    mySQL &= " WHERE (" & Logic1 & ")"
                End If
            ElseIf Logic3 <> "" Then
                If Logic1 <> "" Or Logic2 <> "" Then
                    mySQL &= " AND (" & Logic3 & ")"
                Else
                    mySQL &= " WHERE (" & Logic1 & ")"
                End If
            End If


            'select the database type here...
            cmd = New OleDbCommand(mySQL, ac)
            If ac.State = ConnectionState.Closed Then ac.Open()
            dr = CType(odr, OleDbDataReader) 'type conversion, however it is still not invoking intellisense...

            'main code is now independent of database type
            del = cmd.ExecuteNonQuery

            'close depending on the database type
            If cmd IsNot Nothing Then cmd.Dispose()
            If Not dr IsNot Nothing Then dr = Nothing
            If cmd Is Nothing Then cmd.Dispose()
            If ac.State = ConnectionState.Open Then ac.Close()

        Catch ex As Exception

            If cmd IsNot Nothing Then cmd.Dispose()
            If Not dr IsNot Nothing Then dr = Nothing
            cmd = New OleDbCommand(mySQL, ac)
            If ac.State = ConnectionState.Open Then ac.Close()
            Call ShowErrorForm(Nothing, "Delete Record Function: " & vbLf & ex.Message)

        End Try

        Return del

    End Function

    Public Function UpdateFieldVal(ByVal myTab As String, ByVal PKField As String, ByVal PKVal As Integer, ByVal SetFields As String)
        Dim result As Integer = 0
        Dim SFs() As String = Nothing
        Dim SetF As String = String.Empty
        If SetFields.Contains("|") Then
            SFs = SetFields.Split("|")
            For i As Integer = 0 To SFs.Length - 1
                If SetF = "" Then SetF = SFs(i) Else SetF &= ", " & SFs(i)
            Next
        Else
            SetF = SetFields
        End If

        Dim sql As String = "UPDATE " & myTab & " SET " & SetF & " WHERE " & PKField & " = " & PKVal
        'this procedure may be called within a table loop, therefore it needs its own connection object
        Dim acon As OleDbConnection = Nothing
        Dim cmd As Object = Nothing

        Try
            acon = New OleDbConnection(GetConString())
            If acon.State <> ConnectionState.Open Then acon.Open()
            cmd = New OleDbCommand(sql, acon)

            result = cmd.ExecuteNonQuery

        Catch ex As Exception
            '  Beep()
            MainMDI.StatusLabel.Text = ex.Message
            If acon.State <> ConnectionState.Closed Then acon.Close()
        Finally
            If acon.State <> ConnectionState.Closed Then acon.Close()
        End Try

        Return result

    End Function
    Public Function GetFieldVal(ByVal myTab As String, ByVal rField As String, ByVal sField As String, _
                                         Optional ByVal sField2 As String = "", Optional ByVal sField3 As String = "", _
                                         Optional ByVal separator As String = " ", Optional ByVal multipleRows As Boolean = False) As Object

        Dim value As String = String.Empty
        Dim valueRows() As String = Nothing
        Dim Query As String = String.Empty

        Dim sOperator As String = String.Empty
        Dim sOperator2 As String = String.Empty
        Dim sOperator3 As String = String.Empty

        Dim sVal As String = String.Empty
        Dim sVal2 As String = String.Empty
        Dim sVal3 As String = String.Empty

        Dim myField As String = sField
        Dim myField2 As String = sField2
        Dim myField3 As String = sField3

        Dim rFields() As String = Nothing
        Dim field As String = String.Empty
        'If rField.Contains(",") Then myF = rField.Split(",")
        If rField.Contains(",") Then
            rFields = rField.Split(",")
            'myFs = String.Empty
            For Each st As String In rFields
                If field = "" Then field &= "[" & st.Trim & "]" Else field &= ", [" & st.Trim & "]"
            Next
        Else
            field = "[" & rField & "]"
        End If

        myField = sField.Trim.Substring(0, sField.IndexOf(" "))
        Query = sField.Replace(myField, "").Trim
        sOperator = Query.Trim.Substring(0, Query.IndexOf(" "))
        sVal = Query.Replace(sOperator, "").Trim
        If sOperator = "LIKE" Then sVal = "'" & sVal & "'"

        If sField2.Trim.Length > 0 Then
            myField2 = sField2.Trim.Substring(0, sField2.IndexOf(" "))
            Query = sField2.Replace(myField2, "").Trim
            sOperator2 = Query.Trim.Substring(0, Query.IndexOf(" "))
            sVal2 = Query.Replace(sOperator2, "").Trim
            If sOperator2 = "LIKE" Then sVal2 = "'" & sVal2 & "'"
        End If

        If sField3.Trim.Length > 0 Then
            myField3 = sField3.Trim.Substring(0, sField3.IndexOf(" "))
            Query = sField3.Replace(myField3, "").Trim
            sOperator3 = Query.Trim.Substring(0, Query.IndexOf(" "))
            sVal3 = Query.Replace(sOperator3, "").Trim
            If sOperator3 = "LIKE" Then sVal3 = "'" & sVal3 & "'"
        End If

        Query = "SELECT " & field & " FROM [" & myTab & "] WHERE " & _
                "(" & _
                    "[" & myField & "] " & sOperator & "  " & sVal
        If sField2.Length > 0 Then Query &= _
                    ") AND ([" & myField2 & "] " & sOperator2 & "  " & sVal2
        If sField3.Length > 0 Then Query &= _
                    ") AND ([" & myField3 & "] " & sOperator3 & "  " & sVal3
        Query &= _
                ")"

        'Dim GetConString As String = Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\Accounts.accdb"
        'Dim cn As OleDbConnection = New OleDbConnection(GetConString)
        Dim dr As OleDbDataReader = Nothing

        Try

            Using cmd As New OleDbCommand(Query, con)

                'cmd.Parameters.Add(New OleDbParameter("@" & sField, sVal))

                If con.State = ConnectionState.Closed Then con.Open()
                dr = cmd.ExecuteReader()
                Dim valStr As String = String.Empty
                If dr.HasRows Then
                    Dim i As Integer = 0
                    While dr.Read
                        If rFields IsNot Nothing Then
                            For Each st As String In rFields
                                If value = "" Then value = dr(st.Trim) Else value &= separator & dr(st.Trim)
                            Next
                        Else
                            value = dr(rField)
                        End If
                        If multipleRows Then
                            If valStr = "" Then valStr = value Else valStr &= "^" & value
                        Else
                            Exit While
                        End If
                        i += 1
                    End While
                End If
                If multipleRows Then valueRows = valStr.Split("^")

                'If value > 0 Then
                '    'MainMDI.StatusLabel.Text = "Country successfully added"
                'Else
                '    'MainMDI.StatusLabel.Text = "Adding Country failed"
                'End If

            End Using

        Catch ex As Exception

            If con.State = ConnectionState.Open Then con.Close()
            If Not dr Is Nothing Then dr = Nothing
            Dim err As DialogResult = _
                MessageBox.Show(ex.Message, "Get Field Value Error", MessageBoxButtons.YesNo, _
                                MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)

            'save error to error log file

            If err = DialogResult.Yes Then 'send email to Mambo Software
                Dim e As Boolean = True
            End If

        Finally

            If Not dr Is Nothing Then dr = Nothing

        End Try

        If multipleRows Then Return valueRows Else Return value

    End Function
    Public Function FormatLabel(ByVal txt As String) As String

        If txt.Contains("_") Then
            txt = txt.Replace("_", " ")
        Else
            Dim pos As Integer = 0
            Dim len As Integer = txt.Length
            Dim uLabel As String = UCase(txt)
            Dim x As Integer = 0
            Dim y As Integer = 0
            Dim z As Integer = 0

            Do While len > 0
                y = String.CompareOrdinal(txt, pos, uLabel, pos, 1)
                If x <> y AndAlso pos > 1 Then
                    If z > 0 Then
                        If txt.Chars(pos - 2) <> " " Then
                            txt = txt.Insert(pos - 1, " ")
                            uLabel = uLabel.Insert(pos, " ")
                            len += 1
                        End If
                        z = 0
                    Else
                        If txt.Chars(pos - 2) <> " " Then
                            txt = txt.Insert(pos, " ")
                            uLabel = uLabel.Insert(pos, " ")
                            len += 1
                        End If
                    End If

                End If
                x = y
                If x = 0 AndAlso pos > 1 Then z += 1

                pos += 1
                len -= 1
            Loop

        End If

        If txt.EndsWith(" ID") Then txt = txt.Replace(" ID", "")

        Return txt.Trim

    End Function

    Public Function GetMyBalance(ByVal Dated As Date)

        Dim myBal As Double = 0.0
        Dim amt As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim DrCrID As Integer = 0
        Dim myExRated As Double = 1
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand

        mySQLString = "SELECT Amount, DrCrID, TransTypeID, Dated, ExchangeRate FROM ActPosting WHERE JournalBSID = 0 And JournalPLID = 0 And AccountID <> 4 And TransTypeID IN (3, 5, 8, 14, 23, 10, 30)"
        Rows.CommandText = mySQLString
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()
        Do While dr.Read()
            DrCrID = 0
            amt = 0.0

            If Not dr("Amount") Is DBNull.Value Then amt = dr("Amount")
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Dated") Is DBNull.Value Then myDated = dr("Dated")
            '  If Not dr("ExchangeRate") Is DBNull.Value Then myExRated = dr("ExchangeRate")

            If myDated.Date.ToString("dd MMM yyyy") = Dated.Date.ToString("dd MMM yyyy") Then
                If DrCrID = 1 Then myBal += amt Else myBal -= amt
            End If

            'If myDated.Date.ToString("dd MMM yyyy") = Dated.Date.ToString("dd MMM yyyy") Then
            '    If DrCrID = 1 Then myBal += amt Else myBal -= amt
            'End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myBal

    End Function

    Public Function GetMemberID(ByVal UnitID As Integer) As Integer

        Dim ItemTypeID As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()

        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        mySQLString = "SELECT CustomerID FROM Tenant WHERE UnitID = " & UnitID
        rows.CommandText = mySQLString
        rows.Connection = con
        dr = rows.ExecuteReader()
        Do While dr.Read()
            If Not dr("TenantID") Is DBNull.Value Then ItemTypeID = dr("TenantID")
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Return ItemTypeID

    End Function

    Public Function TestComboItems(ByVal myCombo As ComboBox) As Boolean

        Dim i As Integer = 0
        Dim Count As Integer = myCombo.Items.Count
        Dim exists As Boolean = False

        Do While i < Count

            Dim myItem = myCombo.Items.Item(i)
            Dim myComboTxt As String = myItem.ToString()
            If myComboTxt Like myCombo.Text Then
                exists = True
                Exit Do
            End If
            i += 1

        Loop

        Return exists

    End Function


    Public Function LastDayOfTheMonth(ByVal Yr As Integer, ByVal Mnth As Integer) As Integer
        Dim LastDay As Integer = Microsoft.VisualBasic.Day(DateSerial(Yr, Mnth + 1, 0))
        Return LastDay
    End Function



    Public Sub CrBF_UnUsedCr(ByVal JID As Integer, ByVal jCrBF As Double, ByVal jCrUnused As Double)

        If con.State = ConnectionState.Closed Then con.Open()

        Try

            Dim Rows As New OleDbCommand


            Dim N As Integer = JID
            Dim M As Double = jCrBF
            Dim X As Double = jCrUnused


            Dim Str As String = "UPDATE Journal SET Credits = " & jCrUnused & _
                                        ", CreditsBF = " & jCrBF & _
                                         " WHERE (JournalID = " & JID & ")"

            Rows.CommandText = Str
            Rows.Connection = con
            Rows.ExecuteNonQuery()

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

    End Sub

    Public Function CheckTransactions(ByVal myTableID As Integer, ByVal myNameID As Integer) As Boolean

        Dim rtnVal As Boolean = False

        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)
        Dim myArray As Array
        myArray = MainMDI.MyDataSet.Journal.Select("TableID = " & myTableID & " And NameID = " & myNameID)
        If myArray.Length > 0 Then
            rtnVal = True
        End If

        Return rtnVal

    End Function

    Public Sub DeleteMemoTransactions(ByVal myTableID As Integer, ByVal myNameID As Integer)

        Try
            MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)
            Dim myArray As Array
            Dim myRw As MainDataSet.JournalRow = Nothing
            myArray = MainMDI.MyDataSet.Journal.Select("IsMemo = True And TableID = " & myTableID & " And NameID = " & myNameID)

            If myArray.Length > 0 Then

                For Each myRw In myArray
                    Dim remJID As Integer = myRw.JournalID
                    myRw.Delete()
                    MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet)
                    'Delete The reminder
                    MainMDI.RemindersTableAdapter.Fill(MainMDI.MyDataSet.Reminders)
                    Dim myRemArray As Array
                    Dim myRemRw As MainDataSet.RemindersRow = Nothing

                    myRemArray = MainMDI.MyDataSet.Reminders.Select("rAction = 3 And recID = " & remJID)
                    For Each myRemRw In myRemArray
                        myRemRw.Delete()
                        MainMDI.RemindersTableAdapter.Update(MainMDI.MyDataSet)
                    Next

                Next

            End If


        Catch ex As Exception
            MessageBox.Show("Problem Deleting Memorised Transaction: " & ex.Message)
        End Try

    End Sub

    Public Function GetItemType(ByVal ItemID As Integer) As Integer

        Dim ItemTypeID = 1
        ItemTypeID = GetFieldVal("Items", "ItemTypeID", "ItemID = " & ItemID)

        Return ItemTypeID

    End Function

    Public Function TransactionSerialGen(ByVal JID As Integer, ByVal TransTypeID As Integer)

        If con.State = ConnectionState.Open Then con.Close()

        'Declare variable for new populated serial No
        Dim NewSerial As String = ""

        Try

            Dim TransInitial As String = ""
            Dim LastTransNo As Integer = 0
            MainMDI.TransTypeTableAdapter.Fill(MainMDI.MyDataSet.TransType)
            MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)
            Dim TransRow As MainDataSet.TransTypeRow
            TransRow = MainMDI.MyDataSet.TransType.FindByTransTypeID(TransTypeID)
            Dim JRow As MainDataSet.JournalRow
            JRow = MainMDI.MyDataSet.Journal.FindByJournalID(JID)

            'Get Transaction Details
            If Not TransRow Is Nothing Then
                With TransRow
                    TransInitial = TransRow.TransInitial
                    LastTransNo = TransRow.LastTransNo + 1
                    TransRow.LastTransNo = LastTransNo
                End With
                MainMDI.TransTypeTableAdapter.Update(MainMDI.MyDataSet.TransType)
            End If

            NewSerial = CoInitials & " " & TransInitial & " " & LastTransNo

            'Update the Transaction
            If Not JRow Is Nothing Then
                With JRow
                    JRow.JournalNo = NewSerial
                End With
                MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet.Journal)
            End If

        Catch ex As Exception
            MsgBox(" Error" & ex.Message)
        End Try

        Return NewSerial

    End Function


#Region "Get New IDs"


    Public Function GetMyTableNewID(ByVal MyPK As String, ByVal MyTable As String)

        Dim myNewID As Integer = 0
        'Dim NewCon As New OleDbConnection(GetConString)
        'If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        If con.State = ConnectionState.Closed Then con.Open()

        Dim myRows As New OleDbCommand
        Dim dr As OleDbDataReader
        Dim myStr As String = "SELECT MAX(" & MyPK & ") AS NewID FROM " & MyTable
        myRows.CommandText = myStr
        myRows.Connection = con
        dr = myRows.ExecuteReader()

        Do While dr.Read
            myNewID = dr("NewID")
            Exit Do
        Loop

        'If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        'If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myNewID

    End Function

#End Region

    Public Function GetBankBalanceBA(ByVal BankID As Integer, ByVal dated As Date, ByVal OPBAL As Boolean, Optional ByVal chkDate As Boolean = False)

        Dim PettyCashBalance As Double = 0.0
        Dim myBal As Double = 0.0
        Dim amt As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim DrCrID As Integer = 0
        Dim Rate As Double = 0.0
        Dim myTransTypeID As Integer = 0
        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand

        Dim myStr As String = "SELECT Amount, DrCrID, Dated, ExchangeRate, TransTypeID FROM ActPosting WHERE AccountID = " & BankID
        Rows.CommandText = myStr
        Rows.Connection = con
        dr = Rows.ExecuteReader()

        Do While dr.Read()

            DrCrID = 0
            amt = 0.0
            Rate = 0.0
            myTransTypeID = 0

            If Not dr("Amount") Is DBNull.Value Then amt = dr("Amount")
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Dated") Is DBNull.Value Then myDated = dr("Dated")
            If Not dr("ExchangeRate") Is DBNull.Value Then Rate = dr("ExchangeRate")

            If Not dr("TransTypeID") Is DBNull.Value Then myTransTypeID = dr("TransTypeID")
            If myTransTypeID = 35 Then
                If DrCrID = 1 Then amt = amt Else amt = amt * -1
            End If


            'Is it the OP

            If OPBAL Then
                If myDated.Date < dated.Date Then
                    If DrCrID = 1 Then PettyCashBalance += (amt * Rate) Else PettyCashBalance -= (amt * Rate)
                End If

            Else
                If chkDate = True And myDated.Date > dated.Date Then
                    If DrCrID = 1 Then myBal += (amt) Else myBal -= (amt)
                    If DrCrID = 1 Then PettyCashBalance += (amt * Rate) Else PettyCashBalance -= (amt * Rate)
                Else
                    If DrCrID = 1 Then myBal += (amt) Else myBal -= (amt)
                    If DrCrID = 1 Then PettyCashBalance += (amt * Rate) Else PettyCashBalance -= (amt * Rate)

                End If


            End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        '   Return myBal
        Return PettyCashBalance

    End Function

    Public Function GetDataTable(ByVal myTab As String, ByVal rFields As String, ByVal Filters() As String,
                             Optional ByVal GroupBy() As String = Nothing, Optional ByVal Having() As String = Nothing,
                             Optional ByVal separator As String = "|", Optional ByVal multipleRows As Boolean = True,
                             Optional ByVal OrderBy As String() = Nothing, Optional ByVal TopRecords As Integer = 0,
                             Optional ByVal Unique As Boolean = False, Optional ByVal ConString As String = "") As DataTable



        'create the datatable
        Dim dtName As String = myTab
        If myTab.Contains(",") Then
            dtName = myTab.Substring(myTab.IndexOf(",") + 1)
            myTab = myTab.Substring(0, myTab.IndexOf(","))
        End If
        Dim dt As New DataTable(dtName) 'do not add name; it is sent by the calling procedure

        Dim mySQL As String = String.Empty

        Dim ReturnFields As String = String.Empty
        Dim GroupFields As String = String.Empty
        Dim HavingFields As String = String.Empty
        Dim IncSNo As Boolean = False

        If rFields.Trim.Length = 0 Then
            Call ShowErrorForm(Nothing, "Get Field Value Error : Missing required field " & vbLf & myTab)
            Return dt
        End If
        If rFields.Contains("|") Then
            Dim f() As String = rFields.Split("|")
            For Each s As String In f
                If s.Trim.Length = 0 Then Continue For
                If s.Contains("(") AndAlso UCase(s).Contains(" AS ") Then
                    If ReturnFields = "" Then ReturnFields = s.Trim Else ReturnFields &= ", " & s.Trim
                Else
                    If s.Contains(",") Then
                        For Each str As String In s.Split(",")
                            If str.Trim.Length = 0 Then Continue For
                            Dim fld As String = String.Empty
                            If UCase(str).Trim.Contains(" AS ") Then
                                fld = UCase(str).Trim.Substring(UCase(str).Trim.IndexOf(" AS "))
                                str = UCase(str).Trim.Substring(0, UCase(str).Trim.IndexOf(" AS "))
                            End If
                            If Not (str.Contains("(") Or str.Trim = "*") Then If Not str.Trim.StartsWith("[") Then str = "[" & str.Trim & "]"
                            If ReturnFields = "" Then ReturnFields = str.Trim & fld Else ReturnFields &= ", " & str.Trim & fld
                        Next
                    ElseIf s.Trim = "" Then
                        Call ShowErrorForm(Nothing, "Get Field Value Error : Missing required field " & vbLf & myTab)
                        Return dt
                    Else
                        If Not (s.Contains("(") Or s.Contains(")")) Then If Not s.Trim.StartsWith("[") Then s = "[" & s.Trim & "]"
                        If ReturnFields = "" Then ReturnFields = s.Trim Else ReturnFields &= ", " & s.Trim
                    End If
                End If
            Next
        Else
            If rFields.Contains(",") Then
                For Each str As String In rFields.Split(",")
                    If str.Trim.Length = 0 Then Continue For
                    Dim fld As String = String.Empty
                    If UCase(str).Trim.Contains(" AS ") Then
                        fld = UCase(str).Trim.Substring(UCase(str).Trim.IndexOf(" AS "))
                        str = UCase(str).Trim.Substring(0, UCase(str).Trim.IndexOf(" AS "))
                    End If
                    If Not (str.Contains("(") Or str.Trim = "*") Then If Not str.Trim.StartsWith("[") Then str = "[" & str.Trim & "]"
                    If ReturnFields = "" Then ReturnFields = str.Trim & fld Else ReturnFields &= ", " & str.Trim & fld
                Next
            ElseIf rFields.Trim = "" Then
                Call ShowErrorForm(Nothing, "Get Field Value Error : Missing required field " & vbLf & myTab)
                Return dt
            Else
                If rFields <> "*" AndAlso Not (rFields.Contains("(") Or rFields.Contains(")")) Then
                    If Not rFields.Trim.StartsWith("[") Then rFields = "[" & rFields.Trim & "]"
                End If
                If rFields.Trim.Length > 0 Then If ReturnFields = "" Then ReturnFields = rFields Else ReturnFields &= ", " & rFields
            End If
        End If

        ReturnFields = ReturnFields.Trim.Replace(",,", ", ")

        Try

            Dim Distinct As String = String.Empty
            If Unique Then Distinct = "DISTINCT"

            Dim Tops As String = String.Empty
            If TopRecords > 0 Then Tops = "Top " & TopRecords

            If myTab.Trim.StartsWith("[") AndAlso myTab.Trim.EndsWith("]") Then myTab = myTab.Trim Else myTab = "[" & myTab.Trim & "]"
            mySQL = "SELECT " & Distinct & " " & Tops & " " & ReturnFields & " FROM " & myTab

            If Not Filters Is Nothing Then

                Dim ORStart As Integer = -1
                Dim ORSplit As Integer = -1
                Dim ORStop As Integer = -1

                Dim FL As String = String.Empty
                For f As Integer = 0 To Filters.Length - 1
                    If Filters(f) = "" Then Continue For
                    Dim FilterOr() As String = Nothing
                    Filters(f) = Filters(f).Replace(" OR ", "||")
                    If Filters(f).Contains("||") Then
                        FilterOr = Filters(f).Split("||")
                        Dim OrFilter As String = String.Empty
                        For Each Str As String In FilterOr
                            If Str.Trim = "" Then Continue For
                            Str = Str.Replace("(", "").Replace(")", "")
                            Str = FormatSQL(Str.Trim)
                            If OrFilter = "" Then OrFilter = "(" & Str & ")" Else OrFilter &= " OR (" & Str & ")"
                        Next
                        If FL = "" Then FL = OrFilter Else FL &= " AND (" & OrFilter & ")"
                    Else
                        Filters(f) = FormatSQL(Filters(f).Trim)
                        'If f = ORStart Then
                        '    Filters(f) = "(" & Filters(f) 'start OR Statement
                        'ElseIf f = ORSplit Then
                        '    Filters(f) = Filters(f) & ") OR (" 'middle of OR
                        'ElseIf f = ORStop Then
                        '    Filters(f) = Filters(f) & ")"
                        'End If
                        If FL = "" Then FL = "(" & Filters(f) & ")" Else FL &= " AND (" & Filters(f) & ")"
                    End If
                Next

                If FL <> "" Then mySQL &= " WHERE " & FL

            End If

            If GroupBy IsNot Nothing Then

                For Each g As String In GroupBy
                    If g.Contains(",") Then 'remove this part, only works for P&L and Ledger
                        Dim str As String() = g.Split(",")
                        For f As Integer = 0 To str.Length - 1
                            If str(f).Trim = "" Then Continue For
                            If Not str(f).Contains("[") Then str(f) = "[" & str(f).Trim & "]"
                            If GroupFields = "" Then GroupFields = str(f) Else GroupFields &= ", " & str(f)
                        Next
                    Else
                        If Not g.Contains("[") Then g = "[" & g.Trim & "]"
                        If GroupFields = "" Then GroupFields = g Else GroupFields &= ", " & g
                    End If

                Next

            End If

            If Having IsNot Nothing Then
                For f As Integer = 0 To Having.Length - 1
                    If Having(f).Trim = "" Then Continue For
                    Dim str() As String = Having(f).Split(" ")
                    For d As Integer = 0 To str.Length - 1
                        If Not str(0).Trim.Contains("[") Then str(0) = "[" & str(0).Trim & "] " & str(1).Trim
                        If HavingFields = "" Then HavingFields = str(0) Else HavingFields &= ", " & str(0).Trim
                        Exit For
                    Next
                Next
            End If

            If GroupFields <> "" Then mySQL &= vbLf & " GROUP BY " & GroupFields
            If HavingFields <> "" Then mySQL &= vbLf & " HAVING " & HavingFields

            Dim orderedby As String = String.Empty
            If Not OrderBy Is Nothing Then

                For o As Integer = 0 To OrderBy.Length - 1

                    If OrderBy(o).Trim = "" Then Continue For
                    If OrderBy(o).Contains(",") Then
                        For Each order As String In OrderBy(o).Split(",")
                            If order.Trim.Contains(" ") Then
                                Dim orders() As String = order.Split(" ")
                                For d As Integer = 0 To orders.Length - 1
                                    If orders(0).Trim = "" Then Continue For
                                    If Not orders(0).Trim.Contains("[") Then orders(0) = "[" & orders(0).Trim & "] " & orders(1).Trim
                                    If orderedby = "" Then orderedby = orders(0).Trim & " " & orders(1) Else orderedby &= ", " & orders(0).Trim & " " & orders(1)
                                    Exit For
                                Next
                            Else
                                If order.Trim.Contains("[") Then order = "[" & order.Trim & "]"
                                If orderedby = "" Then orderedby = order Else orderedby &= order
                            End If
                        Next
                    Else
                        If OrderBy(o).Trim.Contains(" ") Then
                            Dim orders() As String = OrderBy(o).Trim.Split(" ")
                            For d As Integer = 0 To orders.Length - 1
                                If orders(0).Trim = "" Then Continue For
                                If Not orders(0).Trim.Contains("[") Then orders(0) = "[" & orders(0).Trim & "] " & orders(1).Trim
                                If orderedby = "" Then orderedby = orders(0).Trim Else orderedby &= ", " & orders(0).Trim
                                Exit For
                            Next
                        Else
                            If Not OrderBy(o).Trim.Contains("[") Then OrderBy(0) = "[" & OrderBy(o).Trim & "] "
                            If orderedby = "" Then orderedby = OrderBy(o).Trim Else orderedby &= ", " & OrderBy(o).Trim
                        End If
                    End If

                Next

            End If

            If orderedby <> "" Then mySQL &= " ORDER BY " & orderedby

        Catch ex As Exception
            MessageBox.Show("GetDataTable failed To compose the required statement" & vbLf & myTab,
                            "GetDataTable", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Return dt
        End Try

        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing

        Try

            'select the database type here...
            If ConString = "" Then ConString = GetConString()

            con = New OleDbConnection(ConString)
            cmd = New OleDbCommand(mySQL, con)
            If con.State = ConnectionState.Closed Then con.Open()
            dt.Load(cmd.ExecuteReader())

        Catch ex As Exception

            'close depending on the database type
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Call ShowErrorForm(Nothing, "GetDataTable: " & myTab & " " & vbLf & ex.Message)

        Finally

            If Not dr Is Nothing Then dr = Nothing
            If Not cmd Is Nothing Then cmd.Dispose()
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return dt

    End Function
    Private Function FormatSQL(ByVal mySQL As String) As String

        Dim newSQL As String = String.Empty
        Dim field As String = String.Empty
        Dim oper As String = String.Empty
        Dim val As String = String.Empty

        Try
            If mySQL.Contains("|") Then
                Dim orSQL() As String = UCase(mySQL).Split("|")
                Dim isAdd As Boolean = False
                For Each oSql As String In orSQL
                    If oSql.Trim = "" Then Continue For
                    oSql = UCase(oSql).Replace("OR>", "").Trim
                    If UCase(oSql).Contains(" AND ") Then
                        oSql = UCase(oSql).Replace(" AND ", " & ").Trim
                        isAdd = True
                        Dim andSQL As String() = oSql.Split("&")
                        For Each aSQL As String In andSQL
                            If aSQL.Trim = "" Then Continue For
                            field = aSQL.Trim.Substring(0, aSQL.Trim.IndexOf(" ")).Trim
                            oper = aSQL.Replace(field, "").Trim.Substring(0, aSQL.Replace(field, "").Trim.IndexOf(" ")).Trim
                            val = aSQL.Replace(field, "").Replace(oper, "").Trim

                            'add [] if not supplied by user'Corrects field that are keywords or have spaces
                            If Not field.Contains("[") Then field = "[" & field & "]"
                            'add '' if missing in string val
                            If oper = "LIKE" Then If Not val.StartsWith("'") And val.EndsWith("'") Then val = "'" & val & "'"

                            If newSQL = "" Then newSQL = field & " " & oper & " " & val Else newSQL &= " AND " & field & " " & oper & " " & val

                        Next

                    End If

                    If Not isAdd Then
                        field = oSql.Substring(0, oSql.IndexOf(" ")).Trim
                        oper = oSql.Replace(field, "").Trim.Substring(0, oSql.Replace(field, "").Trim.IndexOf(" ")).Trim
                        val = oSql.Replace(field, "").Replace(oper, "").Trim
                        'add [] if not supplied by user'Corrects field that are keywords or have spaces
                        If Not field.Contains("[") Then field = "[" & field & "]"
                        'add '' if missing in string val
                        If oper = "LIKE" Then If Not val.StartsWith("'") And val.EndsWith("'") Then val = "'" & val & "'"
                    Else
                        isAdd = True
                    End If

                    If newSQL = "" Then newSQL = field & " " & oper & " " & val Else newSQL &= " OR " & field & " " & oper & " " & val

                Next

            Else
                If mySQL.StartsWith("'") Or mySQL.StartsWith("#") Then
                    newSQL = mySQL
                Else
                    field = mySQL.Substring(0, mySQL.IndexOf(" ")).Trim
                    oper = mySQL.Replace(field, "").Trim.Substring(0, mySQL.Replace(field, "").Trim.IndexOf(" ")).Trim
                    val = mySQL.Replace(field, "").Replace(oper, "").Trim
                    'add [] if not supplied by user'Corrects field that are keywords or have spaces
                    If Not field.Contains("[") Then
                        If field.StartsWith("(") Then
                            field = field.Insert(field.LastIndexOf("(") + 1, "[") & "]"
                        Else
                            field = "[" & field & "]"
                        End If
                    End If

                    'add '' if missing in string val
                    If UCase(oper) = "LIKE" Then If Not val.StartsWith("'") And val.EndsWith("'") Then val = "'" & val & "'"

                    If newSQL = "" Then newSQL = field & " " & oper & " " & val Else newSQL &= " OR " & field & " " & oper & " " & val
                End If

            End If

        Catch ex As Exception
            newSQL = ""
        End Try

        Return newSQL

    End Function

    Public Function GetBankBalances(ByVal BankID As Integer, ByVal dated As Date, ByVal OPBAL As Boolean, Optional ByVal chkDate As Boolean = False)

        Dim PettyCashBalance As Double = 0.0
        Dim myBal As Double = 0.0
        Dim amt As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim DrCrID As Integer = 0
        Dim Rate As Double = 0.0
        Dim myTransTypeID As Integer = 0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand

        Dim myStr As String = "SELECT Amount, DrCrID, Dated, ExchangeRate, TransTypeID FROM ActPosting WHERE AccountID = " & BankID
        Rows.CommandText = myStr
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Do While dr.Read()

            DrCrID = 0
            amt = 0.0
            Rate = 1
            myTransTypeID = 0

            If Not dr("Amount") Is DBNull.Value Then amt = dr("Amount")
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Dated") Is DBNull.Value Then myDated = dr("Dated")
            ' If Not dr("ExchangeRate") Is DBNull.Value Then Rate = dr("ExchangeRate")

            If Not dr("TransTypeID") Is DBNull.Value Then myTransTypeID = dr("TransTypeID")
            If myTransTypeID = 35 Then
                If DrCrID = 1 Then amt = amt Else amt = amt * -1
            End If


            'Is it the OP

            If OPBAL Then
                If myDated.Date < dated.Date Then
                    If DrCrID = 1 Then PettyCashBalance += (amt * Rate) Else PettyCashBalance -= (amt * Rate)
                End If

            Else
                If chkDate = True And myDated.Date > dated.Date Then
                    If DrCrID = 1 Then myBal += (amt) Else myBal -= (amt)
                    If DrCrID = 1 Then PettyCashBalance += (amt * Rate) Else PettyCashBalance -= (amt * Rate)
                Else
                    If DrCrID = 1 Then myBal += (amt) Else myBal -= (amt)
                    If DrCrID = 1 Then PettyCashBalance += (amt * Rate) Else PettyCashBalance -= (amt * Rate)

                End If


            End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        '   Return myBal
        Return PettyCashBalance

    End Function

    Public Function GetBankBalance(ByVal BankID As Integer, ByVal dated As Date, ByVal chkDate As Boolean, Optional ByVal isTrustFund As Boolean = False)

        Dim myBal As Double = 0.0
        Dim amt As Double = 0.0
        Dim myDated As Date = Date.Today()
        Dim DrCrID As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader

        Dim Rows As New OleDbCommand


        Dim myStr As String = "SELECT Amount, DrCrID, Dated  FROM ActPosting WHERE AccountID = " & BankID
        Rows.CommandText = myStr
        Rows.Connection = con
        dr = Rows.ExecuteReader()

        Do While dr.Read()
            DrCrID = 0
            amt = 0.0

            If Not dr("Amount") Is DBNull.Value Then amt = dr("Amount")
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Dated") Is DBNull.Value Then myDated = dr("Dated")

            If isTrustFund Then

                If DrCrID = 2 Then myBal += amt Else myBal -= amt

            Else
                If chkDate = True And myDated.Date > dated.Date Then
                    If DrCrID = 1 Then myBal += amt Else myBal -= amt
                Else
                    If DrCrID = 1 Then myBal += amt Else myBal -= amt
                End If

            End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Return myBal

    End Function

    Public Function GetActivityMinistryID(ByVal MyID As Integer) As Integer

        Dim MinistryID As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand

        Dim myStr As String = "SELECT MinistryID FROM Activity WHERE ActivityID = " & MyID
        Rows.CommandText = myStr
        Rows.Connection = con
        dr = Rows.ExecuteReader()

        Do While dr.Read()
            If Not dr("MinistryID") Is DBNull.Value Then MinistryID = dr("MinistryID")
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If con.State = ConnectionState.Open Then con.Close()

        Return MinistryID


    End Function

    Public AccountWithRecords As Boolean = False

    Public Function GetActivityCollections(ByVal MyID As Integer) As Double

        Dim myAmt As Double = 0.0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim MyRows As New OleDbCommand
        Dim str As String = ""
        Dim MyStr As String = ""
        str = "SELECT TransTypeID, AmtDue, Amount, TaxAmt FROM JournalBS WHERE TransTypeID IN (1, 8, 11) And ActivityID = " & MyID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Dim TrnsTypeID As Integer = 0
        Dim AmtDue As Double = 0.0
        Dim Amt As Double = 0.0
        Dim TaxAmt As Double = 0.0

        Do While dr.Read()

            TrnsTypeID = 0
            AmtDue = 0.0
            Amt = 0.0
            TaxAmt = 0.0

            If Not dr("TransTypeID") Is DBNull.Value Then TrnsTypeID = dr("TransTypeID")
            If Not dr("Amount") Is DBNull.Value Then Amt = dr("Amount")
            If Not dr("TaxAmt") Is DBNull.Value Then TaxAmt = dr("TaxAmt")
            If Not dr("AmtDue") Is DBNull.Value Then AmtDue = dr("AmtDue")

            If TrnsTypeID = 8 Then
                myAmt += (Amt + TaxAmt)
            ElseIf TrnsTypeID = 1 Then
                myAmt += ((Amt + TaxAmt) - AmtDue)
            ElseIf TrnsTypeID = 11 Then
                myAmt -= (Amt + TaxAmt)
            End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        MyRows.Dispose()
        Rows.Dispose()

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myAmt

    End Function

    Public Function GetActivityBudget(ByVal MyID As Integer) As Double

        Dim myAmt As Double = 0.0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim MyRows As New OleDbCommand
        Dim str As String = ""
        Dim MyStr As String = ""
        str = "SELECT * FROM Activity WHERE ActivityID = " & MyID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Dim TrnsTypeID As Integer = 0
        Dim AmtDue As Double = 0.0
        Dim Amt As Double = 0.0
        Dim TaxAmt As Double = 0.0

        Do While dr.Read()

            TrnsTypeID = 0
            AmtDue = 0.0
            Amt = 0.0
            TaxAmt = 0.0

            If Not dr("ActivityID") Is DBNull.Value Then TrnsTypeID = dr("ActivityID")
            If Not dr("Budget") Is DBNull.Value Then Amt = dr("Budget")
            myAmt += (Amt + TaxAmt)
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        MyRows.Dispose()
        Rows.Dispose()

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myAmt

    End Function

    Public Function GetChurchDisbursed(ByVal MyID As Integer) As Double

        Dim myAmt As Double = 0.0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim MyRows As New OleDbCommand
        Dim str As String = ""
        Dim MyStr As String = ""
        str = "SELECT * FROM ActivityDisbursement WHERE ActivityID = " & MyID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Dim TrnsTypeID As Integer = 0
        Dim AmtDue As Double = 0.0
        Dim Amt As Double = 0.0
        Dim TaxAmt As Double = 0.0

        Do While dr.Read()

            TrnsTypeID = 0
            AmtDue = 0.0
            Amt = 0.0
            TaxAmt = 0.0

            If Not dr("ActivityID") Is DBNull.Value Then TrnsTypeID = dr("ActivityID")
            If Not dr("ChurchContAllocated") Is DBNull.Value Then Amt = dr("ChurchContAllocated")
            myAmt += (Amt + TaxAmt)
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        MyRows.Dispose()
        Rows.Dispose()

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myAmt

    End Function

    Public Function GetChurchPledges(ByVal MyID As Integer) As Double

        Dim myAmt As Double = 0.0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim MyRows As New OleDbCommand
        Dim str As String = ""
        Dim MyStr As String = ""
        str = "SELECT * FROM ActivityDisbursement WHERE ActivityID = " & MyID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Dim TrnsTypeID As Integer = 0
        Dim AmtDue As Double = 0.0
        Dim Amt As Double = 0.0
        Dim TaxAmt As Double = 0.0

        Do While dr.Read()

            TrnsTypeID = 0
            AmtDue = 0.0
            Amt = 0.0
            TaxAmt = 0.0

            If Not dr("ActivityID") Is DBNull.Value Then TrnsTypeID = dr("ActivityID")
            If Not dr("Fee") Is DBNull.Value Then Amt = dr("Fee")
            myAmt += (Amt + TaxAmt)
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        MyRows.Dispose()
        Rows.Dispose()

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myAmt

    End Function


    Public Function GetActivityExpenses(ByVal MyID As Integer) As Double

        Dim myAmt As Double = 0.0


        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim str As String = ""

        Dim TrnsTypeID As Integer = 0
        Dim AmtDue As Double = 0.0
        Dim Amt As Double = 0.0
        Dim TaxAmt As Double = 0.0

        'Get BS Values
        str = "SELECT TransTypeID, AmtDue, Amount, TaxAmt FROM JournalBS WHERE TransTypeID IN (4, 12, 14) And ActivityID = " & MyID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Do While dr.Read()

            TrnsTypeID = 0
            AmtDue = 0.0
            Amt = 0.0
            TaxAmt = 0.0

            If Not dr("TransTypeID") Is DBNull.Value Then TrnsTypeID = dr("TransTypeID")
            If Not dr("Amount") Is DBNull.Value Then Amt = dr("Amount")
            If Not dr("TaxAmt") Is DBNull.Value Then TaxAmt = dr("TaxAmt")
            If Not dr("AmtDue") Is DBNull.Value Then AmtDue = dr("AmtDue")

            If TrnsTypeID = 12 Then
                myAmt -= (Amt + TaxAmt)
            Else
                myAmt += (Amt + TaxAmt)
            End If

            'If TrnsTypeID = 14 Then
            '    myAmt += (Amt + TaxAmt)
            'Else
            '    myAmt += ((Amt + TaxAmt) - AmtDue)
            'End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        Rows.Dispose()

        'Get PL Values
        str = "SELECT TransTypeID, AmtDue, Amount, TaxAmt FROM JournalPL WHERE TransTypeID IN (4, 14) And ActivityID = " & MyID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Do While dr.Read()

            TrnsTypeID = 0
            AmtDue = 0.0
            Amt = 0.0
            TaxAmt = 0.0

            If Not dr("TransTypeID") Is DBNull.Value Then TrnsTypeID = dr("TransTypeID")
            If Not dr("Amount") Is DBNull.Value Then Amt = dr("Amount")
            If Not dr("TaxAmt") Is DBNull.Value Then TaxAmt = dr("TaxAmt")
            If Not dr("AmtDue") Is DBNull.Value Then AmtDue = dr("AmtDue")

            myAmt += (Amt + TaxAmt)

            'If TrnsTypeID = 14 Then
            '    myAmt += (Amt + TaxAmt)
            'Else
            '    myAmt += ((Amt + TaxAmt) - AmtDue)
            'End If
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        Rows.Dispose()

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myAmt

    End Function


End Module
