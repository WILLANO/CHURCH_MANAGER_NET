Imports System.Data.OleDb
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq
Imports System.IO
Imports System.Net.Mail
Imports System.Net
Imports System.Text

Public Class SendOpenSMS

    Dim table As String = String.Empty
    Dim PKF As String = String.Empty
    Dim apiUrl As String = "https://example-sms-gateway.com/send"
    Dim apiKey As String = "your_api_key_here"

    ''' <summary>
    ''' NOTES:
    ''' Add data types
    ''' Add filters based on value ranges, dates, groups, alphabets, etc
    ''' Add groupings: eg, group by name picks all transactions belonging to that person in one message
    ''' Selecting a value field selects it all
    ''' Choose tables and fields to hide from the tables and fields list
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    ''' 

    Dim fc As New FillClass

    Private Sub SendOpenSMS_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Me.SourceSplitContainer.SplitterDistance = 50
        'Me.SendSplitContainer.SplitterDistance = 50
        'Me.fieldsSplitContainer.SplitterDistance = 100

        'Me.PreviewSplitContainer.SplitterDistance = 40
        'Me.composeSplitContainer.SplitterDistance = 40

        'Me.contactsSplitContainer.SplitterDistance = Me.contactsSplitContainer.Width / 2
        'Me.MessageSplitContainer.SplitterDistance = Me.MessageSplitContainer.Width / 2

        'Me.TableSplitContainer.SplitterDistance = 170

        Call LoadTemplates()
        Call LoadTables()
        Call LoadEmployeeList()
        Me.SendListBox.Items.Clear()
        '  Call fc.FillCombo(Me.MembershipIDComboBox, "Employee", "EmployeeID", 0, "CompanyName", "EmployeeID > 0 And isSupplier = " & True, False) ', "CompanyID = " & myCompanyID)

    End Sub

#Region ""

    Dim count As Integer = 0
    Private _employeeID As Integer


    Public Property EmployeeID() As Integer
        Get
            Return _employeeID
        End Get
        Set(ByVal value As Integer)
            _employeeID = value

        End Set
    End Property

    Private Sub LoadEmployeeList()

        Dim item As ListItem 'this is a class file


        Try

            Me.MembershipIDComboBox.Items.Clear()
            Me.MembershipIDComboBox.BeginUpdate()

            Me.MembershipIDComboBox.Items.Add("All Members")
            Dim selIndex As Integer = 0
            count = 0

            Dim MyID As Integer = 0
            Dim coNam As String = ""
            Dim FNam As String = ""
            Dim SNam As String = ""
            Dim MNam As String = ""
            Dim EmpNo As String = ""
            Dim myName As String = ""

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim str As String = "SELECT * FROM Employee WHERE isSupplier = True ORDER BY CompanyName"
            rows.CommandText = str
            rows.Connection = con
            dr = rows.ExecuteReader()
            Do While dr.Read()

                MyID = 0
                coNam = ""
                FNam = ""
                SNam = ""
                MNam = ""
                EmpNo = ""

                If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                If Not dr("CompanyName") Is DBNull.Value Then coNam = dr("CompanyName")
                If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                If Not dr("EmpNo") Is DBNull.Value Then EmpNo = dr("EmpNo")
                myName = SNam & " " & FNam & " " & MNam & " - " & EmpNo
                myName = coNam

                item = New ListItem(myName, MyID)
                count += 1

                If MyID = _employeeID Then selIndex = count
                Me.MembershipIDComboBox.Items.Add(item)

                'count += 1

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            If con.State = ConnectionState.Open Then con.Close()

            Me.MembershipIDComboBox.EndUpdate()

            Me.MembershipIDComboBox.SelectedIndex = 0
            Me.MembershipIDComboBox.Text = "All Members"


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load church Leade", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentEmployeeID() As Integer

        If Me.MembershipIDComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.MembershipIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region
    Private Sub RefreshButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshButton.Click

        'Call LoadMembers()
        Call LoadTemplates()
        'Call LoadTables()

    End Sub

    Private Sub LoadTables()
        Me.TableComboBox.Items.AddRange({"Members"})
        Me.TableComboBox.SelectedIndex = 0
    End Sub

    Private Sub LoadFields()

    End Sub

    Public Sub LoadTemplates()

        'TemplateDataGridView.ClearSelection()
        'If TemplateDataGridView.RowCount > 0 Then
        '    
        'End If
        Me.TemplateDataGridView.Rows.Clear()

        Try

            Dim dt As DataTable = GetDataTable("SMSEmailTemplate", "*", Nothing)
            If IsNothing(dt) OrElse dt.Rows.Count = 0 Then
                MsgBox("No templates were found", MsgBoxStyle.OkOnly, "Missing Templates")
                Exit Sub
            End If

            i = 0
            For Each dr As DataRow In dt.Rows
                With Me.TemplateDataGridView
                    If CBool(dr("isSMS")) Then

                        .Rows.Add()

                        .Rows(i).Cells(Me.dgvSNo.DisplayIndex).Value = i + 1
                        .Rows(i).Cells(Me.dgvID.DisplayIndex).Value = dr("SMSTemplateID")
                        .Rows(i).Cells(Me.dgvTemplate.DisplayIndex).Value = dr("Template")
                        .Rows(i).Cells(Me.dgvMessage.DisplayIndex).Value = dr("Message")
                        .Rows(i).Cells(Me.dgvSignature.DisplayIndex).Value = dr("Signature")
                        .Rows(i).Cells(Me.dgvLastUpdated.DisplayIndex).Value = dr("LastUpdated")

                        i += 1
                    End If
                End With
            Next

        Catch ex As Exception

            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error in Templates List")

        Finally


        End Try

    End Sub

    Dim ks As Integer = 0

    Private Sub LoadMembers()

        Me.SourceListBox.Items.Clear()
        '  

        Select Case Me.TableComboBox.Text
            Case "MemberQ"
                table = "MemberQ"
                PKF = "MemberID"
            Case "SupplierQ"
                table = "SupplierQ"
                PKF = "SupplierID"
            Case "Members"
                table = "CustomerNames"
                PKF = "CustomerID"
            Case "CongregationQ"
                table = "CongregationQ"
                PKF = "CongregationID"
            Case "LandlordQ"
                table = "LandlordQ"
                PKF = "LandlordID"
            Case "TenantQ"
                table = "TenantQ"
                PKF = "TenantID"
            Case "TeacherQ"
                table = "TeacherQ"
                PKF = "TeacherID"
            Case "StudentQ"
                table = "StudentQ"
                PKF = "StudentID"
            Case "EmployeeQ"
                table = "EmployeeQ"
                PKF = "EmployeeID"
            Case "DonorQ"
                table = "DonorQ"
                PKF = "DonorID"
            Case "DoctorQ"
                table = "DoctorQ"
                PKF = "DoctorID"
            Case "PatientQ"
                table = "PatientQ"
                PKF = "PatientID"
        End Select

        Try

            Me.FieldsListBox.Items.Clear()

            'Dim dt As DataTable = GetDataTable(table, "*", {PKF & " > 1"})
            Dim dr As Object = Nothing
            Dim cmd As Object = Nothing
            ' Dim sql As String = "SELECT * FROM " & table & " WHERE " & PKF & " > 1 And Tel <> "" ORDER BY Firsname"
            Dim sql As String = ""


            Dim mMembershipID As Integer = 0

            If Me.MembershipIDComboBox.SelectedIndex > 0 Then mMembershipID = GetCurrentEmployeeID()
            Dim mStr As String = ""

            Dim SrchField As String = " And CustomerDetails"
            Dim SrchStr As String = ""
            Dim mSrchStr As String = ""

            If Me.SearchTextBox.Text <> "" And SrchField <> "" Then

                SrchStr = SrchField & " LIKE '%" & Me.SearchTextBox.Text & "%'" & " And isMember = True "
            Else
                SrchStr = " And isMember = True "
            End If

            If mMembershipID > 0 Then
                ' This pattern works for ALL cases in Access:
                ' 1. Exact matches ("67")
                ' 2. Start of list ("67,89")
                ' 3. Middle of list ("45,67,89")
                ' 4. End of list ("45,67")

                sql = "SELECT * FROM " & table & " " & _
       "WHERE " & PKF & " > 0 " & _
       "AND Tel IS NOT NULL " & _
       "AND Tel <> '' " & _
       "AND (',' & PropertyID & ',' LIKE '%," & mMembershipID.ToString() & ",%') " & SrchStr & _
        "ORDER BY FirstName"

            Else
                ' Query when no membership filter
                sql = "SELECT * FROM " & table & " " & _
                      "WHERE " & PKF & " > 0 " & _
                      "AND Tel IS NOT NULL " & _
                      "AND Tel <> '' " & SrchStr & _
                      "ORDER BY FirstName"
            End If

            If ACCDB Then
                con = New OleDbConnection(GetConString())
                cmd = New OleDbCommand(sql, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                SQLCon = New SqlConnection(GetConString())
                cmd = New SqlCommand(sql, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            dr = cmd.ExecuteReader
            For d As Integer = 0 To dr.VisibleFieldCount - 1
                Me.FieldsListBox.Items.Add(dr.GetName(d))
            Next
            allItems = New List(Of ListItem)
            ks = 0
            Do While dr.Read

                Dim item As String = dr("Tel") & " - " & dr("CustomerDetails")
                'allItems.Add(item)
                allItems.Add(New ListItem(item, dr(PKF), ""))
                Me.SourceListBox.Items.Add(New ListItem(item, dr(PKF), ""))
                'Dim items() As String = {"one", "two", "three", "four", "five"}
                'Dim datasource = items.Select(Function(text, index) _
                '                                 New With { _
                '                                 .display = text, _
                '                                 .value = (index + 1) * 10}).ToArray
                'Me.SourceListBox.DisplayMember = "display"
                'Me.SourceListBox.ValueMember = "value"
                'Me.SourceListBox.DataSource = datasource
                ks += 1
            Loop

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If
            MsgBox(ex.Message, MsgBoxStyle.OkOnly, "Error in Contact List")

        Finally

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Me.TotalLabel.Text = ks

    End Sub

#Region "MoveItems"

    Private Sub SourceListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SourceListBox.SelectedIndexChanged
        Call PreviewData()
    End Sub

    Private Sub SourceListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SourceListBox.DoubleClick

        If Me.SourceListBox.SelectedItems.Count > 0 Then
            If Me.SourceListBox.SelectedItem.ToString.StartsWith("0") Or Me.SourceListBox.SelectedItem.ToString.StartsWith("+") Then
                Me.SendListBox.Items.Add(Me.SourceListBox.SelectedItem)
                Me.SourceListBox.Items.Remove(Me.SourceListBox.SelectedItem)
                Me.SendListBox.SelectedItem = Me.SendListBox.Items.Count - 1
            Else
                Beep()
                MainMDI.StatusLabel.Text = "Selected contact does not have a valid mobile number"
            End If
        End If
        Me.SendLabel.Text = Me.SendListBox.Items.Count & "/" & i
        Me.TotalLabel.Text = Me.SourceListBox.Items.Count

    End Sub
    Private Function SelectedID(ByVal myList As Windows.Forms.ListBox) As Integer

        If myList.SelectedIndex = -1 Then
            Return -1 ' no item exist!
        Else
            'Return CType(CType(myList.SelectedValue, ListItem).Value, Integer)
            Return CType(CType(myList.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub SendListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendListBox.SelectedIndexChanged
        Call PreviewData()
    End Sub

    Private Sub SendListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles SendListBox.DoubleClick
        If Me.SendListBox.SelectedItems.Count > 0 Then
            Me.SourceListBox.Items.Add(Me.SendListBox.SelectedItem)
            If Not IsNothing(SendListArr) Then SendListArr.Remove(Me.SendListBox.SelectedItem.ToString())
            If Me.SendListBox.Items.Count > 0 Then Me.SendListBox.Items.Remove(Me.SendListBox.SelectedItem)
            Me.SourceListBox.SelectedItem = Me.SourceListBox.Items.Count - 1
        End If

    End Sub

    Private Sub SelectAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectAllButton.Click

        SendListArr = New ArrayList

        For Each s As ListItem In Me.SourceListBox.Items
            If s.ToString.StartsWith("0") Or s.ToString.StartsWith("+") Then
                Me.SendListBox.Items.Add(s)
                SendListArr.Add(s.ToString())
            End If
        Next

        For s As Integer = 0 To SendListArr.Count - 1
            Dim index As Integer = Me.SourceListBox.FindString(SendListArr(s))
            If index > -1 Then Me.SourceListBox.Items.RemoveAt(index)
        Next
        'Me.SourceListBox.Items.Clear()
        Me.SendLabel.Text = Me.SendListBox.Items.Count & "/" & i
        Me.TotalLabel.Text = Me.SourceListBox.Items.Count
        Beep()
        MainMDI.StatusLabel.Text = "All contacts with valid mobile numbers have been selected for sending"

    End Sub

    Dim SendListArr As ArrayList = Nothing

    Private Sub RemoveAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RemoveAllButton.Click

        SendListArr = New ArrayList

        For Each s As ListItem In Me.SendListBox.Items
            Me.SourceListBox.Items.Add(s)
        Next

        Me.SendListBox.Items.Clear()
        Me.SendLabel.Text = Me.SendListBox.Items.Count & "/" & i
        Me.TotalLabel.Text = Me.SourceListBox.Items.Count

    End Sub

#End Region

    Dim sent As Integer = 0

    'Private Sub SendEmails()
    '    Dim eTo As String = String.Empty
    '    Dim eCc As String = String.Empty
    '    Dim eBc As String = String.Empty

    '    Dim sEmail As String = String.Empty
    '    Dim sName As String = String.Empty
    '    Dim eReply As String = String.Empty
    '    Dim myCred As String = String.Empty 'username;password
    '    Dim mySmtp As String = String.Empty 'smtp:port

    '    Dim mySub As String = String.Empty
    '    Dim myBody As String = String.Empty
    '    Dim myFlag As String = "Normal"
    '    Dim isHtml As Boolean = True
    '    Dim eNotify As String = String.Empty '
    '    eTo = "william.mugenya@gmail.com|willmuh@yahoo.com"

    '    mainMDI.StatusLabel.Text = "Collecting email addresses..."
    '    Dim frm As New EmailForm

    '    With frm
    '        frm.ShowDialog()
    '        'reset email addresses in case this form had been open earlier
    '        eTo = ""
    '        eCc = ""
    '        eBc = ""
    '        If frm.DialogResult = vbOK Then
    '            For Each myAddress As String In frm.RecipientListBox.Items
    '                If myAddress.EndsWith("(To)") Then
    '                    If eTo = "" Then eTo = Replace(myAddress, " (To)", "") Else eTo &= "|" & Replace(myAddress, " (To)", "")
    '                ElseIf myAddress.EndsWith("(Cc)") Then
    '                    If eCc = "" Then eCc = Replace(myAddress, " (Cc)", "") Else eCc &= "|" & Replace(myAddress, " (Cc)", "")
    '                ElseIf myAddress.EndsWith("(Bc)") Then
    '                    If eBc = "" Then eBc = Replace(myAddress, " (Bc)", "") Else eBc &= "|" & Replace(myAddress, " (Bc)", "")
    '                End If
    '            Next

    '            Dim eTos() As String = eTo.Split("|")
    '            Dim eCcs() As String = eCc.Split("|")
    '            Dim eBcs() As String = eBc.Split("|")

    '            sEmail = "WILLIAM" & " (" & "williamm@ruralmosaic.or.ke" & ")"
    '            eReply = sEmail
    '            eNotify = sEmail

    '            mySub = "Title Detail"
    '            myBody = "Please find attached Title Details"
    '            mySmtp = "ruralmosaic.or.ke"
    '            myCred = "williamm@ruralmosaic.co.ke, Jalambwe2022"

    '            mainMDI.StatusLabel.Text = "Generating report..."

    '            'Dim rpt As New ItemReports
    '            'With rpt
    '            '    .PrinTo = "Email"
    '            '    .myTable = SetRpTable(myPanel)
    '            '    .Opacity = 0
    '            '    .Show()
    '            '    .Close()
    '            'End With

    '            Dim myAttach() As String = eAttachPath.Split("|")
    '            Dim em As New EmailClass
    '            em.myEmail(sEmail, myCompany, coLoc, coLogo, eNotify, eTos, eCcs, eBcs, mySub, myBody, isHtml, myAttach, myFlag, mySmtp, eNotify, myCred)
    '        Else
    '            mainMDI.StatusLabel.Text = "Emailing process cancelled"
    '        End If

    '    End With
    'End Sub
    Private Sub SendButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendButton.Click

        'APIKey = Me.APIKeyTextBox.Text



        Dim filterby As String = String.Empty
        Dim msg As String = Me.ComposeRichTextBox.Text
        Dim sign As String = Me.SignatureRichTextBox.Text
        Dim NoField As String = "Tel"
        Dim toNo As String = String.Empty

        If msg <> "" Then dbFields = extractFields(msg, True)
        If sign <> "" Then coFields = extractFields(sign, False)
        Dim coFilter As String = "CompanyID = " & MyCompanyID
        If msg = "" Then
            Beep()
            MainMDI.StatusLabel.Text = "You have not created a message to send"
            Exit Sub
        End If

        Dim toName As String = String.Empty
        Try

            If Me.SendListBox.Items.Count = 1 Then
                filterby = PKF & " = " & SelectedID(Me.SendListBox)
                toNo = Me.SendListBox.Text.ToString.Substring(0, Me.SendListBox.Text.ToString.IndexOf("-")).Trim
                toName = Me.SendListBox.Text.ToString.Substring(Me.SendListBox.Text.ToString.IndexOf("-") + 1).Trim
            ElseIf Me.SendListBox.Items.Count > 1 Then
                Dim IDS As String = String.Empty
                Dim i As Integer = 0
                For Each item As ListItem In Me.SendListBox.Items
                    toNo = item.Text.ToString.Substring(0, item.Text.ToString.IndexOf("-")).Trim
                    toName = item.Text.ToString.Substring(item.Text.ToString.IndexOf("-")).Trim
                    If toNo.Trim.Length > 1 Then 'no found
                        If IDS = "" Then IDS = item.Value Else IDS &= "," & item.Value
                        i += 1
                    Else
                        Beep()
                        MainMDI.StatusLabel.Text = "There is no number"
                        Continue For
                    End If
                Next
                MainMDI.StatusLabel.Text = "Message will be sent to " & i & " recepients"
                filterby = PKF & " IN (" & IDS & ")"
            Else
                Beep()
                MainMDI.StatusLabel.Text = "There are no contacts selected"
                Exit Sub
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.OkOnly, "Error")
            Exit Sub
        End Try

        'Dim sms As New SMSSetUpClass
        'Call PrepareOpenMessage(msg, NoField, Me.TableComboBox.Text, dbFields, filterby,
        '                            "CompanyInfo", sign, coFields, coFilter)

        Call PrepareOpenMessage(msg, NoField, Me.TableComboBox.Text, dbFields, filterby,
                                    "CompanyInfo", sign, coFields, coFilter)

        '   Call ImportSaveLog(mainMDI.LogListBox, "Sent")
        'MessageBox.Show("You have successfully sent " & sent & " messages", "SMS Report", MessageBoxButtons.OK)

        'Dim field As String = String.Join(",", fields)
        'Dim s As String = String.Join(",", sign)

    End Sub



    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="msg"></param>
    ''' <param name="NoField"></param>
    ''' <param name="TableName"></param>
    ''' <param name="TableFields"></param>
    ''' <param name="FilterBy"></param>
    ''' <param name="coTable"></param>
    ''' <param name="sign"></param>
    ''' <param name="coFields"></param>
    ''' <param name="coFilter"></param>
    ''' <remarks></remarks>
    Public Sub PrepareOpenMessageOK(ByVal msg As String, ByVal NoField As String,
                                  ByVal TableName As String, ByVal TableFields As String, ByVal FilterBy As String,
                                  ByVal coTable As String, ByVal sign As String, ByVal coFields As String, ByVal coFilter As String)

        sent = 0

        Dim toNo As String = String.Empty
        Dim toName As String = String.Empty
        Dim Message As String = String.Empty
        Dim Sender As String = String.Empty

        'Dim field As String = listFields(Me.PreviewRichTextBox.Text, True)
        Dim co As String = String.Empty
        Dim m As Integer
        If TableName = "Members" Then TableName = "Customer"

        If coFields <> "" Then
            Dim T As Object = GetFieldValSMS(coTable, coFields.Replace("<<", "").Replace(">>", ""), coFilter, "", "", "", "", "|", False, "", 0, True, "")
            If CType(T, String) <> "" Then co = CType(T, String)
            'For m = 0 To coFields.Split(",").Length - 1
            '    sign = sign.Replace(coFields.Split(",")(m), co.Split("|")(m))
            'Next
            Dim coFieldsArray() As String = coFields.Split(","c)
            Dim coArray() As String = co.Split("|"c)

            For m = 0 To coFieldsArray.Length - 1
                If m < coArray.Length Then
                    sign = sign.Replace(coFieldsArray(m), coArray(m))
                End If
            Next
        End If

        Dim rows() As String = Nothing
        If TableFields = "" Then
            rows = GetFieldValSMS(TableName, NoField, FilterBy, "", "", "", "", ",", True)
        Else
            rows = GetFieldValSMS(TableName, TableFields.Replace("<<", "").Replace(">>", "") & ", " & NoField, FilterBy,
                               "", "", "", "", ",", True)
        End If

        Dim r As Integer = 0
        If rows IsNot Nothing Then ' we are not getting fields, just send text as received
            If rows(0) <> "" Then
                For i As Integer = 0 To rows.Length - 1

                    Dim ma As Integer = 0
                    Message = msg
                    If TableFields.Length > 0 Then
                        For ma = 0 To TableFields.Split(",").Length - 1
                            Message = Message.Replace(TableFields.Split(",")(ma), rows(i).Split(",")(ma))
                        Next
                    End If
                    Message.Replace("Unspecified", "")

                    If sign <> "" Then Message &= vbCr & sign
                    toNo = rows(i).Split(",")(ma).Replace("-", "").Replace("'", "").Replace(" ", "")
                    Dim result As String = String.Empty
                    'toNo = "0720449595"

                    If toNo.Contains(";") Then
                        Dim nm As String() = toNo.Split(";")
                        For n As Integer = 0 To nm.Length - 1
                            toNo = nm(n)
                            If toNo.Length < 9 Then
                                Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                                Continue For
                            End If
                            Message = Message.Replace("Unspecified", "")
                            '###########################################################################
                            'result = SMSClass.SendSMS(SMSSenderID, toNo, Message).Trim
                            ' result = SMS.Send(toNo, Message).Trim

                            result = SendSMS(toNo, Message)

                            '###########################################################################
                        Next
                    ElseIf toNo.Contains(",") Then
                        Dim nm As String() = toNo.Split(",")
                        For n As Integer = 0 To nm.Length - 1
                            toNo = nm(n)
                            If toNo.Length < 9 Then
                                Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                                Continue For
                            End If
                            Message = Message.Replace("Unspecified", "")
                            '###########################################################################
                            'result = SMSClass.SendSMS(SMSSenderID, toNo, Message).Trim
                            ' result = SMS.Send(toNo, Message).Trim
                            result = SendSMS(toNo, Message)

                            '###########################################################################
                        Next
                    Else
                        If toNo.Length < 9 Then
                            Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                            Continue For
                        End If
                        Message = Message.Replace("Unspecified", "")
                        '###########################################################################
                        'Dim result As String = SMSClass.SendSMS("NBISouthSDA", toNo, Message, APIKey).Trim
                        'result = SMS.Send(toNo, Message).Trim
                        'result = SMS.SendSMS(Message, toNo).Trim
                        result = SendSMS(toNo, Message)

                        '###########################################################################
                    End If
                    'toNo = "0733658324"
                    ' APIKey = "69Mzb-HpVQM-tjhK4-CLxST-uwqyC"'main
                    If UCase(result).Contains("SUCCESS") Then
                        Me.LogListBox.Items.Insert(0, toName & " " & toNo)
                        r += 1
                        sent += 1
                        Continue For
                    End If
                    If UCase(result).Contains("EXHAUSTED") Then
                        MsgBox("You have exhausted your credit" & vbCr &
                               "Please contact Sorcha Enterprises Solutions +254 728 172134 to topup", MsgBoxStyle.OkOnly, "Exhausted credit")

                        Me.LogListBox.Items.Insert(0, toNo & " - Exhausted credit")

                        Exit For
                    End If

                    If result.Contains("404") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - Server could not be found")
                        Exit For
                    End If
                    If UCase(result).Contains("SERVER HAS GONE AWAY") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - Server has gone away")
                        Continue For
                    End If
                    If LCase(result).Contains("the underlying connection was closed") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - The underlying connection was closed")
                        Continue For
                    End If
                    If LCase(result).Contains("unable to connect to the remote server") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - Unable to connect to the remote server")
                        Continue For
                    End If
                    If result.Contains("[") Then result = result.Replace("[", "").Replace("]", "")
                    If result.Contains("could not be resolved") Then
                        MsgBox("You dont seem to have internet connection" & vbLf & "Please connect to internet and try again later", MsgBoxStyle.OkOnly, "No internet")
                        Exit For
                    End If

                    Me.LogListBox.Items.Insert(0, toName & " " & toNo)
                    r += 1
                Next
            End If
        End If

    End Sub

    Public Sub PrepareOpenMessageKS(ByVal msg As String, ByVal NoField As String,
                              ByVal TableName As String, ByVal TableFields As String, ByVal FilterBy As String,
                              ByVal coTable As String, ByVal sign As String, ByVal coFields As String, ByVal coFilter As String)

        sent = 0
        Dim totalRecipients As Integer = 0
        Dim progressForm As New Form()

        ' Set up the progress form
        progressForm.Text = "Sending Messages"
        progressForm.Size = New Size(400, 200)
        progressForm.StartPosition = FormStartPosition.CenterScreen
        progressForm.FormBorderStyle = FormBorderStyle.FixedDialog
        progressForm.MaximizeBox = False
        progressForm.MinimizeBox = False

        Dim lblStatus As New Label()
        lblStatus.Text = "Preparing to send messages..."
        lblStatus.Location = New Point(20, 20)
        lblStatus.AutoSize = True
        progressForm.Controls.Add(lblStatus)

        Dim lblCurrentRecipient As New Label()
        lblCurrentRecipient.Text = ""
        lblCurrentRecipient.Location = New Point(20, 50)
        lblCurrentRecipient.AutoSize = True
        progressForm.Controls.Add(lblCurrentRecipient)

        Dim progressBar As New ProgressBar()
        progressBar.Location = New Point(20, 80)
        progressBar.Size = New Size(350, 20)
        progressForm.Controls.Add(progressBar)

        ' Show the progress form modelessly
        progressForm.Show()
        Application.DoEvents()

        Dim toNo As String = String.Empty
        Dim toName As String = String.Empty
        Dim Message As String = String.Empty
        Dim Senders As String = String.Empty

        If TableName = "Members" Then TableName = "Customer"
        Dim co As String = String.Empty
        Dim m As Integer

        ' Process company/signature info
        If coFields <> "" Then
            Dim T As Object = GetFieldValSMS(coTable, coFields.Replace("<<", "").Replace(">>", ""), coFilter, "", "", "", "", "|", False, "", 0, True, "")
            If CType(T, String) <> "" Then co = CType(T, String)
            Dim coFieldsArray() As String = coFields.Split(","c)
            Dim coArray() As String = co.Split("|"c)

            For m = 0 To coFieldsArray.Length - 1
                If m < coArray.Length Then
                    sign = sign.Replace(coFieldsArray(m), coArray(m))
                End If
            Next
        End If

        ' Get recipient data
        Dim rows() As String = Nothing
        If TableFields = "" Then
            rows = GetFieldValSMS(TableName, NoField, FilterBy, "", "", "", "", ",", True)
        Else
            rows = GetFieldValSMS(TableName, TableFields.Replace("<<", "").Replace(">>", "") & ", " & NoField, FilterBy,
                               "", "", "", "", ",", True)
        End If

        ' Calculate total recipients for progress bar
        If rows IsNot Nothing AndAlso rows(0) <> "" Then
            totalRecipients = rows.Length
            progressBar.Maximum = totalRecipients
        End If

        Dim r As Integer = 0
        If rows IsNot Nothing AndAlso rows(0) <> "" Then
            For i As Integer = 0 To rows.Length - 1
                ' Update progress form
                lblCurrentRecipient.Text = "Sending to: " & rows(i).Split(",")(0) & " (" & rows(i).Split(",")(rows(i).Split(",").Length - 1) & ")"
                progressBar.Value = i + 1
                Application.DoEvents()

                Dim ma As Integer = 0
                Message = msg
                If TableFields.Length > 0 Then
                    For ma = 0 To TableFields.Split(",").Length - 1
                        Message = Message.Replace(TableFields.Split(",")(ma), rows(i).Split(",")(ma))
                    Next
                End If
                Message.Replace("Unspecified", "")

                If sign <> "" Then Message &= vbCr & sign
                toNo = rows(i).Split(",")(ma).Replace("-", "").Replace("'", "").Replace(" ", "")
                Dim result As String = String.Empty

                ' Process phone numbers (with ; or , separators)
                If toNo.Contains(";") Then
                    Dim nm As String() = toNo.Split(";")
                    For n As Integer = 0 To nm.Length - 1
                        toNo = nm(n)
                        If toNo.Length < 9 Then
                            Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                            Continue For
                        End If
                        Message = Message.Replace("Unspecified", "")
                        result = SendSMS(toNo, Message)
                    Next
                ElseIf toNo.Contains(",") Then
                    Dim nm As String() = toNo.Split(",")
                    For n As Integer = 0 To nm.Length - 1
                        toNo = nm(n)
                        If toNo.Length < 9 Then
                            Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                            Continue For
                        End If
                        Message = Message.Replace("Unspecified", "")
                        result = SendSMS(toNo, Message)
                    Next
                Else
                    If toNo.Length < 9 Then
                        Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                        Continue For
                    End If
                    Message = Message.Replace("Unspecified", "")
                    result = SendSMS(toNo, Message)
                End If

                ' Handle results
                If UCase(result).Contains("SUCCESS") Then
                    Me.LogListBox.Items.Insert(0, toName & " " & toNo)
                    r += 1
                    sent += 1
                    Continue For
                End If
                If UCase(result).Contains("EXHAUSTED") Then
                    progressForm.Close()
                    MsgBox("You have exhausted your credit" & vbCr &
                           "Please contact Sorcha Enterprises Solutions +254 728 172134 to topup", MsgBoxStyle.OkOnly, "Exhausted credit")
                    Me.LogListBox.Items.Insert(0, toNo & " - Exhausted credit")
                    Exit For
                End If

                ' Other error handling (unchanged from original)
                If result.Contains("404") Then
                    Me.LogListBox.Items.Insert(0, toNo & " - Server could not be found")
                    Exit For
                End If
                ' ... [rest of your error handling code] ...

                Me.LogListBox.Items.Insert(0, toName & " " & toNo)
                r += 1
            Next
        End If

        ' Update progress form with completion status
        progressBar.Value = progressBar.Maximum
        lblStatus.Text = "Message broadcasting complete!"
        lblCurrentRecipient.Text = "Sent to " & sent & " of " & totalRecipients & " recipients"

        ' Add OK button for completion
        Dim btnOK As New Button()
        btnOK.Text = "OK"
        btnOK.DialogResult = DialogResult.OK
        btnOK.Location = New Point(progressForm.Width - 90, progressForm.Height - 70)
        progressForm.Controls.Add(btnOK)

        ' Add button to view log
        Dim btnViewLog As New Button()
        btnViewLog.Text = "View Log"
        btnViewLog.Location = New Point(progressForm.Width - 180, progressForm.Height - 70)
        AddHandler btnViewLog.Click, Sub(sender As Object, e As EventArgs)
                                         ' You could add code here to show a more detailed log if needed
                                         MsgBox("Check the main application window for detailed sending log.", MsgBoxStyle.Information, "Message Log")
                                     End Sub
        progressForm.Controls.Add(btnViewLog)

        ' Show the form as dialog now that sending is complete
        progressForm.ShowDialog()
    End Sub
    Public Sub PrepareOpenMessage(ByVal msg As String, ByVal NoField As String,
                              ByVal TableName As String, ByVal TableFields As String, ByVal FilterBy As String,
                              ByVal coTable As String, ByVal sign As String, ByVal coFields As String, ByVal coFilter As String)

        sent = 0
        Dim totalRecipients As Integer = 0

        ' Create and configure the progress form
        Dim progressForm As New Form()
        progressForm.Text = "Sending Messages"
        progressForm.Size = New Size(400, 200)
        progressForm.StartPosition = FormStartPosition.CenterScreen
        progressForm.FormBorderStyle = FormBorderStyle.FixedDialog
        progressForm.MaximizeBox = False
        progressForm.MinimizeBox = False

        Dim lblStatus As New Label()
        lblStatus.Text = "Preparing to send messages..."
        lblStatus.Location = New Point(20, 20)
        lblStatus.AutoSize = True
        progressForm.Controls.Add(lblStatus)

        Dim lblCurrentRecipient As New Label()
        lblCurrentRecipient.Text = ""
        lblCurrentRecipient.Location = New Point(20, 50)
        lblCurrentRecipient.AutoSize = True
        progressForm.Controls.Add(lblCurrentRecipient)

        Dim progressBar As New ProgressBar()
        progressBar.Location = New Point(20, 80)
        progressBar.Size = New Size(350, 20)
        progressForm.Controls.Add(progressBar)

        ' Create buttons but don't add them yet
        Dim btnOK As New Button()
        btnOK.Text = "OK"
        btnOK.DialogResult = DialogResult.OK
        btnOK.Location = New Point(progressForm.Width - 90, progressForm.Height - 70)

        Dim btnViewLog As New Button()
        btnViewLog.Text = "View Log"
        btnViewLog.Location = New Point(progressForm.Width - 180, progressForm.Height - 70)
        AddHandler btnViewLog.Click, Sub(sender As Object, e As EventArgs)
                                         MsgBox("Check the main application window for detailed sending log.", MsgBoxStyle.Information, "Message Log")
                                     End Sub

        ' Show the progress form modelessly
        progressForm.Show()
        progressForm.TopMost = True ' Keep it on top of other windows
        Application.DoEvents()

        Try
            Dim toNo As String = String.Empty
            Dim toName As String = String.Empty
            Dim Message As String = String.Empty
            Dim Sender As String = String.Empty

            If TableName = "Members" Then TableName = "Customer"

            ' Process company/signature info
            If coFields <> "" Then
                Dim T As Object = GetFieldValSMS(coTable, coFields.Replace("<<", "").Replace(">>", ""), coFilter, "", "", "", "", "|", False, "", 0, True, "")
                If CType(T, String) <> "" Then
                    Dim co As String = CType(T, String)
                    Dim coFieldsArray() As String = coFields.Split(","c)
                    Dim coArray() As String = co.Split("|"c)

                    For m As Integer = 0 To coFieldsArray.Length - 1
                        If m < coArray.Length Then
                            sign = sign.Replace(coFieldsArray(m), coArray(m))
                        End If
                    Next
                End If
            End If

            ' Get recipient data
            Dim rows() As String = Nothing
            If TableFields = "" Then
                rows = GetFieldValSMS(TableName, NoField, FilterBy, "", "", "", "", ",", True)
            Else
                rows = GetFieldValSMS(TableName, TableFields.Replace("<<", "").Replace(">>", "") & ", " & NoField, FilterBy, "", "", "", "", ",", True)
            End If

            ' Calculate total recipients for progress bar
            If rows IsNot Nothing AndAlso rows(0) <> "" Then
                totalRecipients = rows.Length
                progressBar.Maximum = totalRecipients
            End If

            Dim r As Integer = 0
            If rows IsNot Nothing AndAlso rows(0) <> "" Then
                For i As Integer = 0 To rows.Length - 1
                    ' Update progress form
                    lblCurrentRecipient.Text = "Sending to: " & rows(i).Split(",")(0) & " (" & rows(i).Split(",")(rows(i).Split(",").Length - 1) & ")"
                    progressBar.Value = i + 1
                    Application.DoEvents()

                    Dim ma As Integer = 0
                    Message = msg
                    If TableFields.Length > 0 Then
                        For ma = 0 To TableFields.Split(",").Length - 1
                            Message = Message.Replace(TableFields.Split(",")(ma), rows(i).Split(",")(ma))
                        Next
                    End If
                    Message = Message.Replace("Unspecified", "")

                    If sign <> "" Then Message &= vbCr & sign
                    toNo = rows(i).Split(",")(ma).Replace("-", "").Replace("'", "").Replace(" ", "")
                    Dim result As String = String.Empty

                    ' Process phone numbers (with ; or , separators)
                    If toNo.Contains(";") Then
                        Dim nm As String() = toNo.Split(";")
                        For n As Integer = 0 To nm.Length - 1
                            toNo = nm(n)
                            If toNo.Length < 9 Then
                                Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                                Continue For
                            End If
                            Message = Message.Replace("Unspecified", "")
                            result = SendSMS(toNo, Message)
                        Next
                    ElseIf toNo.Contains(",") Then
                        Dim nm As String() = toNo.Split(",")
                        For n As Integer = 0 To nm.Length - 1
                            toNo = nm(n)
                            If toNo.Length < 9 Then
                                Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                                Continue For
                            End If
                            Message = Message.Replace("Unspecified", "")
                            result = SendSMS(toNo, Message)
                        Next
                    Else
                        If toNo.Length < 9 Then
                            Me.LogListBox.Items.Insert(0, toNo & " - Invalid number")
                            Continue For
                        End If
                        Message = Message.Replace("Unspecified", "")
                        result = SendSMS(toNo, Message)
                    End If


                    '' Handle results
                    'If UCase(result).Contains("True") Then
                    '    Me.LogListBox.Items.Insert(0, toName & " " & toNo)
                    '    r += 1
                    '    sent += 1
                    '    Continue For
                    'End If

                    If result Then
                        Me.LogListBox.Items.Insert(0, toName & " " & toNo)
                        r += 1
                        sent += 1
                        Continue For

                    End If

                    If UCase(result).Contains("EXHAUSTED") Then
                        progressForm.Close()
                        MsgBox("You have exhausted your credit" & vbCr &
                               "Please contact Sorcha Enterprises Solutions +254 728 172134 to topup", MsgBoxStyle.OkOnly, "Exhausted credit")
                        Me.LogListBox.Items.Insert(0, toNo & " - Exhausted credit")
                        Exit Sub
                    End If

                    If result.Contains("404") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - Server could not be found")
                        Exit For
                    End If
                    If UCase(result).Contains("SERVER HAS GONE AWAY") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - Server has gone away")
                        Continue For
                    End If
                    If LCase(result).Contains("the underlying connection was closed") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - The underlying connection was closed")
                        Continue For
                    End If
                    If LCase(result).Contains("unable to connect to the remote server") Then
                        Me.LogListBox.Items.Insert(0, toNo & " - Unable to connect to the remote server")
                        Continue For
                    End If
                    If result.Contains("[") Then result = result.Replace("[", "").Replace("]", "")
                    If result.Contains("could not be resolved") Then
                        MsgBox("You dont seem to have internet connection" & vbLf & "Please connect to internet and try again later", MsgBoxStyle.OkOnly, "No internet")
                        Exit For
                    End If

                    Me.LogListBox.Items.Insert(0, toName & " " & toNo)
                    r += 1
                Next
            End If

            ' Update progress form with completion status
            progressBar.Value = progressBar.Maximum
            lblStatus.Text = "Message broadcasting complete!"
            lblCurrentRecipient.Text = "Sent to " & sent & " of " & totalRecipients & " recipients"

            ' Add the buttons to the form
            progressForm.Controls.Add(btnOK)
            progressForm.Controls.Add(btnViewLog)

            ' Hide the modeless form and show as modal dialog
            progressForm.Hide()
            progressForm.ShowDialog()

        Catch ex As Exception
            ' Ensure form is closed if an error occurs
            progressForm.Close()
            MsgBox("An error occurred during message sending: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
    Public Function SendSMS(ByVal phoneNumber As String, ByVal message As String) As Boolean
        Try
            ' Force TLS 1.2 for security
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' TLS 1.2

            Dim username As String = "EMBACENTSDA"
            Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
            Dim senderId As String = "EMBACENTSDA" ' Add your approved sender ID here
            Dim url As String = "https://api.africastalking.com/version1/messaging"

            ' Prepare POST data with senderId (added 'from' parameter)
            Dim postData As String = String.Format("username={0}&to={1}&message={2}&from={3}",
                                                 username,
                                                 phoneNumber,
                                                 Uri.EscapeDataString(message),
                                                 senderId)

            ' Create request
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.Headers.Add("apiKey", apiKey)
            request.ContentType = "application/x-www-form-urlencoded"

            ' Write data
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)
            request.ContentLength = byteArray.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(byteArray, 0, byteArray.Length)
            End Using


            ' Get response
            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim result As String = reader.ReadToEnd()

                    ' Check for XML response format
                    If result.Contains("<AfricasTalkingResponse>") Then
                        ' Check for success (look for "Sent to 1/1" in the message)
                        If result.Contains("<Message>Sent to 1/1") Then
                            Return True
                        ElseIf result.Contains("<status>UserInBlacklist</status>") Then
                            ' Check if this is a premium/shortcode number that can bypass restrictions
                            If phoneNumber.StartsWith("+2547") Or phoneNumber.StartsWith("+2541") Then ' Kenyan mobile number
                                ' Attempt to unblock via USSD (this may not work for all carriers)
                                Dim ussdCode As String = "*456*9#"
                                MsgBox("Number {phoneNumber} is blocked. Ask recipient to dial {ussdCode} to unblock promotional messages")

                                ' Optionally try resending as transactional SMS
                                ' You would need to check with Africa's Talking for proper implementation
                                ' Dim transactionalResult = SendTransactionalSMS(phoneNumber, message)
                            End If

                            ' Refund wallet since message wasn't delivered
                            '  RefundWalletDeduction(phoneNumber, message.Length) ' Implement this function

                            Return False
                        Else
                            ' Try to extract the error message from XML
                            Dim msgStart As Integer = result.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = result.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                Dim errorMsg As String = result.Substring(msgStart, msgEnd - msgStart)
                                MsgBox("SMS sending failed: " & errorMsg)
                            Else
                                MsgBox("SMS sending failed. Response: " & result)
                            End If
                            Return False
                        End If
                    Else
                        ' Handle non-XML responses
                        MsgBox("Unexpected response format: " & result)
                        Return False
                    End If
                End Using
            End Using


        Catch ex As WebException
            ' Handle web exceptions specifically
            If ex.Response IsNot Nothing Then
                Using stream As Stream = ex.Response.GetResponseStream()
                    Using reader As New StreamReader(stream)
                        Dim errorResponse As String = reader.ReadToEnd()
                        If errorResponse.Contains("<AfricasTalkingResponse>") Then
                            Dim msgStart As Integer = errorResponse.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = errorResponse.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                MsgBox("API Error: " & errorResponse.Substring(msgStart, msgEnd - msgStart))
                            Else
                                MsgBox("API Error: " & errorResponse)
                            End If
                        Else
                            MsgBox("API Error: " & errorResponse)
                        End If
                    End Using
                End Using
            Else
                MsgBox("Network Error: " & ex.Message)
            End If
            Return False

        Catch ex As Exception
            MsgBox("Error sending SMS: " & ex.Message)
            Return False
        End Try
    End Function

    Private Sub TableComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TableComboBox.SelectedIndexChanged

        If Not frmShown Then Exit Sub
        Call LoadMembers()

    End Sub

    Private Sub FieldsListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FieldsListBox.SelectedIndexChanged

    End Sub

    Private Sub FieldsListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FieldsListBox.DoubleClick

        If Me.FieldsListBox.SelectedItems.Count > 0 Then
            index = ComposeRichTextBox.SelectionStart
            'Dim currentLine As Integer = ComposeRichTextBox.GetLineFromCharIndex(index)
            'Dim currentColumn As Integer = index - ComposeRichTextBox.GetFirstCharIndexFromLine(currentLine)
            addField = True
            Me.ComposeRichTextBox.Text = Me.ComposeRichTextBox.Text.Insert(index, "<<" & Me.FieldsListBox.SelectedItem & ">>")
            Me.ComposeRichTextBox.SelectionStart = index
            Me.ComposeRichTextBox.SelectionLength = ("<<" & Me.FieldsListBox.SelectedItem & ">>").Length
        End If

        addField = False

    End Sub

    Private Sub ComposeRichTextBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComposeRichTextBox.Click

    End Sub

    Dim addField As Boolean = False
    Dim index As Integer = 0

    Private Sub ComposeRichTextBox_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ComposeRichTextBox.SelectionChanged

        Call SelectField(Me.ComposeRichTextBox)

    End Sub

    Private Sub SelectField(ByVal TxtBox As RichTextBox)

        If addField Then Exit Sub

        Dim txt As String = String.Empty
        index = TxtBox.SelectionStart

        Dim msg As String = TxtBox.Text
        Dim value As String = String.Empty
        Dim i As Integer = 1

        If msg.Trim.Length < 5 Then Exit Sub

        If index - 1 > 0 Then
            If msg.Substring(index - 1, i) = " " Then Exit Sub 'a character before
        Else
            Exit Sub
        End If
        If index + 1 <= msg.Trim.Length Then
            If msg.Substring(index, i) = " " Then Exit Sub ' a character after
        Else
            Exit Sub
        End If

        If msg.Length > 1 Then
            If index = 0 Then 'this is the start of the text, so we only move forward
                Dim isValue As Boolean = False
                i = 1
                Do While Not isValue
                    txt = msg.Substring(index, i)
                    value &= txt
                    If value.Trim.EndsWith(">>") Then 'this is the end of a value, now let's find its beginning
                        isValue = True
                        Dim begFound As Boolean = False
                        Do While Not begFound
                            txt = msg.Substring(index - i, i)
                        Loop
                    End If
                    If index + i < msg.Length Then i += 1 Else Exit Do
                Loop

            ElseIf index < msg.Length Then 'let's count backwards

                Dim isValue As Boolean = False
                i = 1

                Do While Not isValue

                    If index + i <= msg.Length Then txt = msg.Substring(index, i) Else Exit Sub

                    If txt = ">" Then 'test for >> to the right

                        '############ Starts : testing for the last character #################
                        If index + 2 <= msg.Length Then 'it is not the last character, test to the right

                            If msg.Substring(index, 2) = ">>" Then

                                Call BuildLeft(msg, txt, index, i, TxtBox)

                            End If

                        Else 'it is the last character, test to the left

                            If index - 2 > 0 Then 'we can test backward

                                If msg.Substring(index - 1, 2) = ">>" Then ' test for >> to the left
                                    'its a value, now let's build to the left  

                                    Call BuildLeft(msg, txt, index, i, TxtBox)

                                End If

                            End If

                        End If

                        '############ Ends : testing for the last character #################

                        If msg.Substring(index, 2) = ">>" Then

                            Call BuildLeft(msg, txt, index, i, TxtBox)

                        ElseIf msg.Substring(index - 1, 2) = ">>" Then ' test for >> to the left

                            Call BuildLeft(msg, txt, index, i, TxtBox)

                        Else 'it is just a >, not part of a value

                            Exit Sub

                        End If

                    ElseIf txt = "<" Then 'test for << backward

                        Dim b As String = msg.Substring(index - 1, 2)
                        If b = "><" Then Exit Sub 'it is an intersection of values
                        Dim f As String = msg.Substring(index, 2)
                        If b = "<<" Then ' this is beginning. let's build forward

                            isValue = True
                            value = txt
                            Do While isValue
                                If index + 1 > msg.Length Then Exit Sub
                                txt = msg.Substring(index, 1)
                                value &= txt
                                If value.Trim.EndsWith(">>") Then

                                    TxtBox.SelectionStart = index + 1 - value.Length
                                    TxtBox.SelectionLength = value.Length
                                    txt = String.Empty
                                    value = String.Empty
                                    isValue = False
                                    Exit Sub

                                End If
                                If index + 1 < msg.Length Then index += 1 Else Exit Sub
                            Loop

                        ElseIf f = "<<" Then

                            isValue = True
                            'value = txt
                            Do While isValue
                                If index + 1 < msg.Length Then txt = msg.Substring(index, 1) Else Exit Sub
                                value &= txt
                                If value.Trim.EndsWith(">>") Then

                                    TxtBox.SelectionStart = index + 1 - value.Length
                                    TxtBox.SelectionLength = value.Length
                                    txt = String.Empty
                                    value = String.Empty
                                    isValue = False
                                    Exit Sub

                                End If
                                If index + 1 < msg.Length Then index += 1 Else Exit Sub
                            Loop

                        Else
                            txt = String.Empty
                            value = String.Empty
                            isValue = False
                            Exit Sub

                        End If

                    ElseIf txt.Length > 1 AndAlso txt.EndsWith(">") Then 'normal text
                        'test forward for >>
                        If index + i < msg.Length Then
                            Dim f As String = msg.Substring(index + i - 1, 2)
                            If f = ">>" Then 'it is end of a value, let's build it backward

                                isValue = True
                                value = txt + ">"
                                i = 1
                                Do While isValue
                                    If index - 1 > 0 Then txt = msg.Substring(index - i, 1) Else Exit Sub
                                    value = txt & value
                                    If value.Trim.StartsWith("<<") Then 'we found the beginning of the value!

                                        TxtBox.SelectionStart = index - i
                                        TxtBox.SelectionLength = value.Length
                                        txt = String.Empty
                                        value = String.Empty
                                        isValue = False
                                        Exit Sub

                                    End If
                                    If index - i > 0 Then i += 1 Else Exit Do
                                Loop

                            End If
                        Else
                            Exit Sub
                        End If
                    ElseIf txt.Contains(" ") Or txt.Contains(",") Or txt.Contains(".") Then
                        Exit Sub
                    End If
                    If index + i < msg.Length Then i += 1 Else Exit Do
                Loop

            End If

        End If

    End Sub

    Private Sub BuildLeft(ByVal msg As String, ByVal txt As String, ByVal index As Integer, ByVal i As Integer,
                          ByVal TxtBox As RichTextBox)

        'If msg.Substring(index, 2) = ">>" Then
        'its a value, now let's build to the left  
        Dim isValue As Boolean = True
        txt = txt.Substring(0, txt.LastIndexOf(">") + 1)
        Dim value As String = txt
        i = 1
        Dim begFound As Boolean = False
        Do While Not begFound
            If index - 1 > 0 Then txt = msg.Substring(index - i, 1) Else Exit Sub
            value = txt & value
            If value.Trim.StartsWith("<<") Then 'we found the beginning of the value!

                'begFound = True
                TxtBox.SelectionStart = index - i
                TxtBox.SelectionLength = value.Length
                txt = String.Empty
                value = String.Empty
                isValue = False
                Exit Sub

            End If
            If index - i > 0 Then i += 1 Else Exit Do
        Loop

        'End If

    End Sub

    Private Sub BuildBackward(ByVal txt As String, ByVal msg As String)

        txt = txt.Substring(0, txt.LastIndexOf(">") + 1)
        Dim value As String = txt
        Dim i As Integer = 1
        Dim begFound As Boolean = False
        Do While Not begFound
            If index - 1 > 0 Then txt = msg.Substring(index - i, 1) Else Exit Sub
            value = txt & value
            If value.Trim.StartsWith("<<") Then 'we found the beginning of the value!

                begFound = True
                Me.ComposeRichTextBox.SelectionStart = index - i
                Me.ComposeRichTextBox.SelectionLength = value.Length
                Exit Sub

            End If
            If index - i > 0 Then i += 1 Else Exit Do
        Loop
    End Sub

    Private Sub ComposeRichTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComposeRichTextBox.TextChanged
        Me.PreviewRichTextBox.Text = Me.ComposeRichTextBox.Text
    End Sub

    Private Sub TemplateDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TemplateDataGridView.CellContentClick
    End Sub

    Private Sub TemplateDataGridView_CellContentDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TemplateDataGridView.CellContentDoubleClick
        EditProc()
    End Sub

    Private Sub TemplateDataGridView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles TemplateDataGridView.Click
        If frmShown AndAlso Me.TemplateDataGridView.SelectedRows.Count > 0 Then
            If Me.TemplateDataGridView.Rows.Count > 0 Then
                With Me.TemplateDataGridView.CurrentRow
                    Me.ComposeRichTextBox.Tag = .Cells(Me.dgvTemplate.DisplayIndex).Value.ToString()
                    'MsgBox(.Cells(Me.dgvMessage.DisplayIndex).Value.ToString() & vbCr & .Cells(Me.dgvSignature.DisplayIndex).Value.ToString())
                    Try

                        If Not IsNothing(.Cells(Me.dgvMessage.DisplayIndex).Value) Then Me.ComposeRichTextBox.Text = .Cells(Me.dgvMessage.DisplayIndex).Value.ToString()
                        If Not IsNothing(.Cells(Me.dgvSignature.DisplayIndex).Value) Then Me.SignatureRichTextBox.Text = .Cells(Me.dgvSignature.DisplayIndex).Value.ToString()
                    Catch ex As Exception
                        MsgBox(ex.ToString)
                    End Try
                End With
            End If
        End If

    End Sub

    Private Sub TemplateDataGridView_ColumnRemoved(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewColumnEventArgs) Handles TemplateDataGridView.ColumnRemoved

    End Sub

    Private Sub TemplateDataGridView_RowEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles TemplateDataGridView.RowEnter

    End Sub

    Private Sub TemplateDataGridView_RowPostPaint(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewRowPostPaintEventArgs) Handles TemplateDataGridView.RowPostPaint
    End Sub

    Private Sub TemplateDataGridView_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TemplateDataGridView.SelectionChanged

    End Sub

    Dim ID As Integer = 0
    Dim myGuid As String = String.Empty
    Dim CategoryID As Integer = 0
    Dim Template As String = String.Empty
    Dim Message As String = String.Empty
    Dim Signature As String = String.Empty
    Dim LastUpdated As DateTime

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        CategoryID = 1
        'If Me.CategoryIDComboBox.SelectedIndex > -1 Then
        '    CategoryID = fc.SelectedID(Me.CategoryIDComboBox)
        'Else
        '    Media.SystemSounds.Asterisk.Play()
        '    mainMDI.StatusLabel.ForeColor = Color.Red
        '    mainMDI.StatusLabel.Text = "Category is required"
        '    Exit Sub
        'End If

        Dim saveType As String = "Overwrite Template"
        If Me.ComposeRichTextBox.Tag IsNot Nothing Then
            Template = Me.ComposeRichTextBox.Tag
            saveType &= " As '" & Template & "'"
            ID = Me.TemplateDataGridView.CurrentRow.Cells(Me.dgvID.DisplayIndex).Value
        Else
            Template = "TemplateName"
            saveType = "Save New Template"
            ID = 0
        End If

        Template = InputBox(saveType, "Template Name", Template)
        If Template = "" Then
            Beep()
            MainMDI.StatusLabel.Text = "Template not saved"
            Exit Sub
        End If
        Message = Me.ComposeRichTextBox.Text
        Signature = Me.SignatureRichTextBox.Text

        MainMDI.StatusLabel.ForeColor = Color.Black
        Dim saved As Integer =
           SaveSMSTemplate(ID, myGuid, CategoryID, Template, Message, Signature)

        If saved = 1 Then
            MainMDI.StatusLabel.Text = "SMSTemplate successfully saved"
        Else
            MainMDI.StatusLabel.Text = "SMSTemplate could not be saved"
        End If

        Call LoadTemplates()

    End Sub

    Dim frmShown As Boolean = False
    Private Sub SendOpenSMS_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        frmShown = True
    End Sub

    Dim sign() As String = Nothing
    Dim fields() As String = Nothing
    Dim coFields As String = String.Empty
    Dim dbFields As String = String.Empty

    Private Sub PreviewRichTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewRichTextBox.TextChanged

        Call PreviewData()

    End Sub

    Private Sub PreviewData()

        Me.PreviewRichTextBox.Text = Me.ComposeRichTextBox.Text

        If Me.SendListBox.SelectedItems.Count = 0 AndAlso Me.SourceListBox.SelectedItems.Count = 0 Then
            'MessageBox.Show("Please select a list to send to", "No list selected", MessageBoxButtons.OK)

            Exit Sub
        End If

        If Not (Me.PreviewRichTextBox.Text.Contains("<<") AndAlso Me.PreviewRichTextBox.Text.Contains(">>")) Then
            Exit Sub
        End If

        Dim sampleID As Integer = 0
        Dim mTable As String = "Customer"

        If Me.SendListBox.Items.Count > 0 Then
            If Me.SendListBox.SelectedItems.Count = 0 Then Me.SendListBox.SelectedIndex = 0
            sampleID = SelectedID(Me.SendListBox)
        Else
            If Me.SourceListBox.Items.Count > 0 Then
                If Me.SourceListBox.SelectedItems.Count = 0 Then Me.SourceListBox.SelectedIndex = 0
            End If
            sampleID = SelectedID(Me.SourceListBox)
        End If

        coFields = extractFields(Me.PreviewRichTextBox.Text, False)
        If coFields.Contains("<<") AndAlso coFields.Contains(">>") Then

            Dim field As String = coFields.Replace("<<", "").Replace(">>", "").Trim

            If Me.TableComboBox.Text = "Members" Then mTable = "Customer"
            Dim d As String = GetFieldValSMS(mTable, field, PKF & " = " & sampleID, "", "", "", "", ",")
            If d <> "" Then
                Dim db() As String = d.Split(",")
                'TODO: Edit to avoid replacing << and >> where they are used as text, not enclosing values
                For i As Integer = 0 To field.Split(",").Length - 1
                    Me.PreviewRichTextBox.Text = Me.PreviewRichTextBox.Text.Replace(field.Split(",")(i), db(i)).Replace("<<", "").Replace(">>", "")
                Next
                fields = field.Split(",")
            End If

        End If

        dbFields = extractFields(Me.SignatureRichTextBox.Text, False)
        If coFields.Contains("<<") AndAlso coFields.Contains(">>") Then
            Dim field As String = dbFields.Replace("<<", "").Replace(">>", "").Trim

            If field.Trim.Length > 0 Then

                Dim d As String = GetFieldValSMS("CompanyInfo", field, "CompanyID = " & 1, "", "", "", "", ",")
                If d <> "" Then
                    Dim db() As String = d.Split(",")
                    Dim sText As String = String.Empty
                    For i As Integer = 0 To field.Split(",").Length - 1
                        sText = Me.SignatureRichTextBox.Text.Replace(field.Split(",")(i), db(i)).Replace("<<", "").Replace(">>", "")
                    Next
                    Me.PreviewRichTextBox.AppendText(" " & sText)
                    sign = field.Split(",")
                End If
            End If
        End If

    End Sub

    Private Sub SignatureRichTextBox_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SignatureRichTextBox.SelectionChanged

        Call SelectField(Me.SignatureRichTextBox)

    End Sub


    Private Sub SignatureRichTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SignatureRichTextBox.TextChanged
        Call PreviewData()
    End Sub

    Private Sub SearchTextBox_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SearchTextBox.TextChanged

        If Not frmShown Then Exit Sub
        Call LoadMembers()

        'If Me.SearchTextBox.Text.Trim.Length > 0 Then
        '    Me.SearchButton.Enabled = True
        '    Me.ClearButton.Enabled = True
        'Else
        '    Me.SearchButton.Enabled = False
        '    Me.ClearButton.Enabled = False
        'End If
    End Sub

    Dim allItems As List(Of ListItem) = Nothing
    Private Sub SearchButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles SearchButton.Click
        'Dim ind As String = String.Empty
        'For i As Integer = 0 To Me.SourceListBox.Items.Count - 1
        '    If Me.SourceListBox.Items(i).ToString.Contains(Me.SearchTextBox.Text) Then
        '        If ind = "" Then ind = i Else ind &= "," & i
        '    End If
        'Next
        'For i As Integer = 0 To ind.Split(",").Length - 0
        '    Me.SourceListBox.Items.RemoveAt(i)
        'Next

        'Dim searchString As String = Me.SearchTextBox.Text
        '' Ensure we have a proper string to search for.
        'If searchString <> String.Empty Then
        '    ' Find the item in the list and store the index to the item.
        '    Dim index As Integer = Me.SourceListBox.FindString(searchString)
        '    ' Determine if a valid index is returned. Select the item if it is valid.
        '    If index <> -1 Then
        '        Me.SourceListBox.SetSelected(index, True)
        '    Else
        '        MessageBox.Show("The search string did not match any items in the ListBox")
        '    End If
        'End If

        Me.SourceListBox.Items.Clear()
        For Each item As ListItem In allItems
            'If item.StartsWith(Me.SearchSTextBox.Text, StringComparison.CurrentCultureIgnoreCase) Then
            If UCase(item.Text).Contains(UCase(Me.SearchTextBox.Text).Trim) Then
                Me.SourceListBox.Items.Add(item)
                ' Me.SourceListBox.Items.Add(New ListItem(item, dr(PKF), ""))
            End If
        Next

    End Sub

    Private Sub ClearButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ClearButton.Click

        Me.SearchTextBox.Text = ""
        Me.SendListBox.Items.Clear()
        Call LoadMembers()

    End Sub

    Private Sub SearchSTextBox_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles SearchSTextBox.TextChanged

        If Not frmShown Then Exit Sub
        If Me.SearchSTextBox.Text.Trim.Length > 0 Then
            Me.SearchSButton.Enabled = True
            Me.ClearSButton.Enabled = True
        Else
            Me.SearchSButton.Enabled = False
            Me.ClearSButton.Enabled = False
        End If

    End Sub

    Private Sub SearchSButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles SearchSButton.Click

        For i As Integer = 0 To Me.SendListBox.Items.Count - 1
            If Me.SendListBox.Items(i).ToString.Contains(Me.SearchSTextBox.Text) Then
                Me.SendListBox.Items.RemoveAt(i)
            End If
        Next

    End Sub

    Private Sub ClearSButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ClearSButton.Click
        Me.SearchSTextBox.Text = ""
        For i As Integer = 0 To SendListArr.Count - 1
            Me.SendListBox.Items.Add(SendListArr.Item(i))
        Next

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click
        Call AddProc()
    End Sub

    Private Sub AddProc()


    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click
        EditProc()
    End Sub

    Private Sub EditProc()


    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click
        Dim SMSTemplateIDs As String = ""
        For Each row As DataGridViewRow In TemplateDataGridView.SelectedRows
            With TemplateDataGridView
                Dim SMSTemplateID As Integer = .CurrentRow.Cells("dgvID").Value

                SMSTemplateIDs &= SMSTemplateID & ","
            End With

        Next

        If Not String.IsNullOrEmpty(SMSTemplateIDs) Then
            SMSTemplateIDs = SMSTemplateIDs.Remove(SMSTemplateIDs.Length - 1)
        End If

        Dim choice As Integer = MessageBox.Show("Do you want to delete the selected records", "Deleting Records", MessageBoxButtons.YesNo)
        If choice = vbYes Then
            Call DeleteRecordSQL("SMSEmailTemplate", "SMSTemplateID IN (" & SMSTemplateIDs & ")")
        End If

        Call LoadTemplates()

    End Sub

    Private Sub EditTemplateToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles EditTemplateToolStripMenuItem.Click
    End Sub

    Private Sub AddTemplateToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles AddTemplateToolStripMenuItem.Click
        Call AddProc()
    End Sub

    Private Sub DeleteTemplateToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles DeleteTemplateToolStripMenuItem.Click
        Dim SMSTemplateIDs As String = ""
        For Each row As DataGridViewRow In TemplateDataGridView.SelectedRows
            With TemplateDataGridView
                Dim SMSTemplateID As Integer = .CurrentRow.Cells("dgvID").Value

                SMSTemplateIDs &= SMSTemplateID & ","
            End With

        Next

        If Not String.IsNullOrEmpty(SMSTemplateIDs) Then
            SMSTemplateIDs = SMSTemplateIDs.Remove(SMSTemplateIDs.Length - 1)
        End If

        Dim choice As Integer = MessageBox.Show("Do you want to delete the selected records", "Deleting Records", MessageBoxButtons.YesNo)
        If choice = vbYes Then
            Call DeleteRecordSQL("SMSEmailTemplate", "SMSTemplateID IN (" & SMSTemplateIDs & ")")
        End If

        Call LoadTemplates()
    End Sub

    Private Sub EditContactToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles EditContactToolStripMenuItem.Click

        Dim id As Integer = Me.SourceListBox.SelectedValue
        Select Case Me.TableComboBox.Text
            Case "MemberQ"
                table = "Member"
                PKF = "MemberID"
            Case "SupplierQ"
                table = "Supplier"
                PKF = "SupplierID"
            Case "Members"
                table = "Customer"
                PKF = "CustomerID"
            Case "CongregationQ"
                table = "Congregation"
                PKF = "CongregationID"
            Case "LandlordQ"
                table = "Landlord"
                PKF = "LandlordID"
            Case "TenantQ"
                table = "Tenant"
                PKF = "TenantID"
            Case "TeacherQ"
                table = "Teacher"
                PKF = "TeacherID"
            Case "StudentQ"
                table = "Student"
                PKF = "StudentID"
            Case "EmployeeQ"
                table = "Employee"
                PKF = "EmployeeID"
            Case "DonorQ"
                table = "Donor"
                PKF = "DonorID"
            Case "DoctorQ"
                table = "Doctor"
                PKF = "DoctorID"
            Case "PatientQ"
                table = "Patient"
                PKF = "PatientID"
        End Select

    End Sub

    Private Sub ResendButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResendButton.Click

        Call OpenFile("txt")
        If newFile <> "" Then
            'remove all names with the numbers in the file
            Dim lines = File.ReadAllLines(newFile)

            For Each line As String In lines

                Dim no As String = line.Trim
                If no.Length > 0 Then
                    If no.Contains(" ") Then
                        no = no.Substring(0, no.Trim.IndexOf(" ")).Trim
                    End If
                    For Each s As ListItem In Me.SendListBox.Items
                        If s.Text.Trim.StartsWith(no) Then
                            Me.SourceListBox.Items.Add(s)
                            'SendListArr.Remove(s.ToString())
                            Me.SendListBox.Items.Remove(s)
                            'Me.SourceListBox.SelectedItem = Me.SourceListBox.Items.Count - 1
                            Exit For
                        End If
                    Next
                Else
                    Continue For
                End If
                'SendListArr = New ArrayList

            Next
        End If
    End Sub

    Dim newFile As String = String.Empty
    Private Sub OpenFile(Optional ByVal typ As String = "")

        'check whether there is another file with the same Name
        Dim dialog As New OpenFileDialog
        dialog.InitialDirectory = My.Application.Info.DirectoryPath & "\SendLog\"
        dialog.RestoreDirectory = True

        'if it is image file the filter the dialog listing
        Select Case typ
            Case "image"
                dialog.Filter = "Pictures (*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF;*.ICO)|*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF;*.ICO)"
            Case "txt"
                dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
            Case "pdf"
            Case "doc" Or "docx"
            Case "xls" Or "xlsx"
            Case Else
        End Select
        Dim result As DialogResult = dialog.ShowDialog
        'Check to make sure the user didn't click cancel.
        If result = DialogResult.OK Then
            'Recursively build the folder structure.
            'Dim fileSource As String = dialog.FileName
            'Dim len As Integer = fileSource.Length
            'Dim pos As Integer = fileSource.LastIndexOf(".")
            'Dim ext As String = fileSource.Substring(pos, len - pos)
            'pos = fileSource.LastIndexOf("\") + 1
            'newFile = fileSource.Substring(pos, len - pos).Replace(ext, "")
            newFile = dialog.FileName
            'Check whether the folder (Project) exist if not, create a new folder

        End If

    End Sub


    Dim SMSEmailScheduleID As Integer = 0
    Dim SMSEmailTemplateID As Integer = 0
    Dim SMSEmailTemplateIDCount As Integer = 0
    Dim SendDate As DateTime = Nothing
    Dim SendTo As String = String.Empty
    'Dim Sent As Boolean = False
    Dim isSMS As Boolean = False
    'Dim myGuid As String = String.Empty
    'Dim LastUpdated As DateTime  = Nothing

    ''' <summary>
    ''' Calls the Record Save procedure from the Module
    ''' </summary>
    ''' <remarks></remarks>
    Private Function AssignSaveValues() As Boolean

        If Me.TemplateDataGridView.RowCount > 0 Then
            If Me.TemplateDataGridView.SelectedRows.Count = 1 Then
                SMSEmailTemplateID = Me.TemplateDataGridView.CurrentRow.Cells(Me.dgvID.DisplayIndex).Value
            Else
                Media.SystemSounds.Asterisk.Play()
                'Me.SMSEmailTemplateIDLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "SMS Template is required"
                'If _isImport Then LogInsert("SMS Email Template is required")
                'Me.SMSEmailTemplateIDComboBox.Focus()
                Return False
            End If
        Else
            Media.SystemSounds.Asterisk.Play()
            'Me.SMSEmailTemplateIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "SMS Template is required"
            'If _isImport Then LogInsert("SMS Email Template is required")
            'Me.SMSEmailTemplateIDComboBox.Focus()
            Return False
        End If
        'If Me.SMSEmailTemplateIDComboBox.SelectedIndex > -1 Then
        '    SMSEmailTemplateID = fc.SelectedID(Me.SMSEmailTemplateIDComboBox)
        '    MainMDI.StatusLabel.ForeColor = Color.Black
        '    Me.SMSEmailTemplateIDLabel.ForeColor = Color.Maroon
        'ElseIf Not isV AndAlso Me.SMSEmailTemplateIDComboBox.Tag IsNot Nothing Then
        '    SMSEmailTemplateID = Me.SMSEmailTemplateIDComboBox.Tag 'Introduced for Data Importation
        '    MainMDI.StatusLabel.ForeColor = Color.Black
        '    Me.SMSEmailTemplateIDLabel.ForeColor = Color.Maroon
        'Else
        '    Media.SystemSounds.Asterisk.Play()
        '    Me.SMSEmailTemplateIDLabel.ForeColor = Color.Red
        '    MainMDI.StatusLabel.ForeColor = Color.Red
        '    MainMDI.StatusLabel.Text = "SMS Email Template is required"
        '    If _isImport Then LogInsert("SMS Email Template is required")
        '    Me.SMSEmailTemplateIDComboBox.Focus()
        '    Return False
        'End If

        SendDate = Me.SendDateDateTimePicker.Value
        If Me.SendListBox.Items.Count > 0 Then
            SendTo = Me.TableComboBox.Text & ":" & vbLf
            For Each r As String In Me.SendListBox.Items
                SendTo &= r.ToString & ";" & vbLf
            Next
        Else
            Media.SystemSounds.Asterisk.Play()
            'Me.SMSEmailTemplateIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "There are no recepients to send to"
            'If _isImport Then LogInsert("SMS Email Template is required")
            'Me.SMSEmailTemplateIDComboBox.Focus()
            Return False
        End If
        'If Not String.IsNullOrEmpty(Me.SendToTextBox.Text) Then SendTo = Me.SendToTextBox.Text
        'If Not String.IsNullOrEmpty(Me.SendToTextBox.Text) Then SendTo = Me.SendToTextBox.Text
        sent = False ' Me.SentYesRadioButton.Checked
        isSMS = True ' Me.isSMSYesRadioButton.Checked
        'If Me.myGuidTextBox.Text.Length > 255 Then
        '    Media.SystemSounds.Asterisk.Play()
        '    Me.myGuidLabel.ForeColor = Color.Red
        '    mainMDI.StatusLabel.ForeColor = Color.Red
        '    mainMDI.StatusLabel.Text = "my Guid length (" & Me.myGuidTextBox.Text.Length & ") is longer than the acceptable 255 characters"
        '    If _isImport Then LogInsert("my Guid length (" & Me.myGuidTextBox.Text.Length & ") is longer than the acceptable 255 characters")
        '    Me.myGuidTextBox.Focus()
        '    Return False
        'Else
        '    Me.myGuidLabel.ForeColor = Color.Black
        '    mainMDI.StatusLabel.ForeColor = Color.Black
        '    If Not String.IsNullOrEmpty(Me.myGuidTextBox.Text) Then myGuid = Me.myGuidTextBox.Text
        'End If

        LastUpdated = Date.Now() ' Me.LastUpdatedDateTimePicker.Value
        MainMDI.StatusLabel.ForeColor = Color.Black
        Return True
    End Function

    Private Sub SaveScheduleButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveScheduleButton.Click

        If Not AssignSaveValues() Then Exit Sub

        Dim ReturnNewID As Boolean = False 'Change to true if required
        Dim RecordNoFld As String = String.Empty ' supply the field which will hold record numbering



    End Sub

    Private Sub NowRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NowRadioButton.CheckedChanged

        If Not frmShown Then Exit Sub
        If Me.NowRadioButton.Checked Then Call ScheduleSMS()

    End Sub


    Private Sub LaterRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LaterRadioButton.CheckedChanged

        If Not frmShown Then Exit Sub
        If Me.NowRadioButton.Checked Then Call ScheduleSMS()

    End Sub

    Private Sub ScheduleSMS()

        Me.SendButton.Enabled = Me.NowRadioButton.Checked

    End Sub

    Private Sub MembershipIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MembershipIDComboBox.SelectedIndexChanged
        If Not frmShown Then Exit Sub
        Call LoadMembers()

    End Sub
End Class


