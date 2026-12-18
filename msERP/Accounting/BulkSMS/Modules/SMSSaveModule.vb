Imports System.Data.OleDb
Imports System.Data.SqlClient

Module SMSSaveModule

#Region "Insert, Edit SMSEmailCategory"

    ''' <summary>
    ''' Inserts new SMSEmailCategory if SMSCategoryID value passed = 0; Updates existing SMSEmailCategory if SMSCategoryID value passed > 0
    ''' </summary>
    ''' <param name="SMSCategoryID">Integer DataType</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="Category">String DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveSMSEmailCategory(
                           ByVal SMSCategoryID As Integer,
                           ByVal myGuid As String,
                           ByVal Category As String,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If SMSCategoryID > 0 Then
            mySQL = "UPDATE [SMSEmailCategory] SET " &
                "  [myGuid] = @myGuid" &
                ", [Category] = @Category" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([SMSCategoryID] = @SMSCategoryID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSEmailCategory] " &
                "(" &
                    "  [myGuid]" &
                    ", [Category]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @myGuid" &
                    ", @Category" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim con As OleDbConnection = New OleDbConnection(GetConString())
        Dim SQLCon As SqlConnection = New SqlConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@Category", Category)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If SMSCategoryID > 0 Then cmd.Parameters.AddWithValue("@SMSCategoryID", SMSCategoryID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMS Email Category could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                Dim newID As String = String.Empty
                If ReturnNewID AndAlso SMSCategoryID = 0 Then
                    newID = GetFieldVal("[SMSEmailCategory]", "[SMSCategoryID]", "[myGuid] LIKE '" & myGuid & "'")
                    If newID <> "" Then result = CInt(newID)
                End If
                If RecordNoFld <> "" AndAlso SMSCategoryID = 0 Then
                    If newID = "" Then newID = GetFieldVal("[SMSEmailCategory]", "[SMSCategoryID]", "[myGuid] LIKE '" & myGuid & "'")
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                    Dim rn As Integer = UpdateFieldVal("[SMSEmailCategory]", "[SMSCategoryID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                    If rn <> 1 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                End If

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "SMS Email Category save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function

#End Region

#Region "Insert, Edit SMSEmailSetting"

    ''' <summary>
    ''' Inserts new SMSEmailSetting if ID value passed = 0; Updates existing SMSEmailSetting if ID value passed > 0
    ''' </summary>
    ''' <param name="ID">Integer DataType</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="isSMS">Boolean DataType</param>
    ''' <param name="CategoryID">Integer DataType</param>
    ''' <param name="Subject">String DataType</param>
    ''' <param name="SenderEmail">String DataType</param>
    ''' <param name="Username">String DataType</param>
    ''' <param name="Password">String DataType</param>
    ''' <param name="OutgoingServer">String DataType</param>
    ''' <param name="MaxPerHour">Integer DataType</param>
    ''' <param name="DefaultTo">String DataType</param>
    ''' <param name="EmailBody">String DataType</param>
    ''' <param name="POSPrinter">String DataType</param>
    ''' <param name="A4Printer">String DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveSMSEmailSettings(
                           ByVal ID As Integer,
                           ByVal myGuid As String,
                           ByVal isSMS As Boolean,
                           ByVal CategoryID As Integer,
                           ByVal Subject As String,
                           ByVal SenderEmail As String,
                           ByVal Username As String,
                           ByVal Password As String,
                           ByVal OutgoingServer As String,
                           ByVal MaxPerHour As Integer,
                           ByVal DefaultTo As String,
                           ByVal EmailBody As String,
                           ByVal POSPrinter As String,
                           ByVal A4Printer As String,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If ID > 0 Then
            mySQL = "UPDATE [SMSEmailSetting] SET " &
                "  [myGuid] = @myGuid" &
                ", [isSMS] = @isSMS" &
                ", [CategoryID] = @CategoryID" &
                ", [Subject] = @Subject" &
                ", [SenderEmail] = @SenderEmail" &
                ", [Username] = @Username" &
                ", [Password] = @Password" &
                ", [OutgoingServer] = @OutgoingServer" &
                ", [MaxPerHour] = @MaxPerHour" &
                ", [DefaultTo] = @DefaultTo" &
                ", [EmailBody] = @EmailBody" &
                ", [POSPrinter] = @POSPrinter" &
                ", [A4Printer] = @A4Printer" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([ID] = @ID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSEmailSetting] " &
                "(" &
                    "  [myGuid]" &
                    ", [isSMS]" &
                    ", [CategoryID]" &
                    ", [Subject]" &
                    ", [SenderEmail]" &
                    ", [Username]" &
                    ", [Password]" &
                    ", [OutgoingServer]" &
                    ", [MaxPerHour]" &
                    ", [DefaultTo]" &
                    ", [EmailBody]" &
                    ", [POSPrinter]" &
                    ", [A4Printer]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @myGuid" &
                    ", @isSMS" &
                    ", @CategoryID" &
                    ", @Subject" &
                    ", @SenderEmail" &
                    ", @Username" &
                    ", @Password" &
                    ", @OutgoingServer" &
                    ", @MaxPerHour" &
                    ", @DefaultTo" &
                    ", @EmailBody" &
                    ", @POSPrinter" &
                    ", @A4Printer" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim con As OleDbConnection = New OleDbConnection(GetConString())
        Dim SQLCon As SqlConnection = New SqlConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@isSMS", isSMS)
            cmd.Parameters.AddWithValue("@CategoryID", CategoryID)
            cmd.Parameters.AddWithValue("@Subject", Subject)
            cmd.Parameters.AddWithValue("@SenderEmail", SenderEmail)
            cmd.Parameters.AddWithValue("@Username", Username)
            cmd.Parameters.AddWithValue("@Password", Password)
            cmd.Parameters.AddWithValue("@OutgoingServer", OutgoingServer)
            cmd.Parameters.AddWithValue("@MaxPerHour", MaxPerHour)
            cmd.Parameters.AddWithValue("@DefaultTo", DefaultTo)
            cmd.Parameters.AddWithValue("@EmailBody", EmailBody)
            cmd.Parameters.AddWithValue("@POSPrinter", POSPrinter)
            cmd.Parameters.AddWithValue("@A4Printer", A4Printer)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If ID > 0 Then cmd.Parameters.AddWithValue("@ID", ID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMS Email Settings could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                Dim newID As String = String.Empty
                If ReturnNewID AndAlso ID = 0 Then
                    newID = GetFieldVal("[SMSEmailSetting]", "[ID]", "[myGuid] LIKE '" & myGuid & "'")
                    If newID <> "" Then result = CInt(newID)
                End If
                If RecordNoFld <> "" AndAlso ID = 0 Then
                    If newID = "" Then newID = GetFieldVal("[SMSEmailSetting]", "[ID]", "[myGuid] LIKE '" & myGuid & "'")
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                    Dim rn As Integer = UpdateFieldVal("[SMSEmailSetting]", "[ID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                    If rn <> 1 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                End If

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "SMS Email Settings save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function

#End Region

#Region "Insert, Edit SMSEmailTemplate"

    ''' <summary>
    ''' Inserts new SMSEmailTemplate if SMSTemplateID value passed = 0; Updates existing SMSEmailTemplate if SMSTemplateID value passed > 0
    ''' </summary>
    ''' <param name="SMSTemplateID">Integer DataType</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="isSMS">Boolean DataType</param>
    ''' <param name="CategoryID">Integer DataType</param>
    ''' <param name="Template">String DataType</param>
    ''' <param name="Message">String DataType</param>
    ''' <param name="Signature">String DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveSMSEmailTemplate(
                           ByVal SMSTemplateID As Integer,
                           ByVal myGuid As String,
                           ByVal isSMS As Boolean,
                           ByVal CategoryID As Integer,
                           ByVal Template As String,
                           ByVal Message As String,
                           ByVal Signature As String,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If SMSTemplateID > 0 Then
            mySQL = "UPDATE [SMSEmailTemplate] SET " &
                "  [myGuid] = @myGuid" &
                ", [isSMS] = @isSMS" &
                ", [CategoryID] = @CategoryID" &
                ", [Template] = @Template" &
                ", [Message] = @Message" &
                ", [Signature] = @Signature" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([SMSTemplateID] = @SMSTemplateID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSEmailTemplate] " &
                "(" &
                    "  [myGuid]" &
                    ", [isSMS]" &
                    ", [CategoryID]" &
                    ", [Template]" &
                    ", [Message]" &
                    ", [Signature]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @myGuid" &
                    ", @isSMS" &
                    ", @CategoryID" &
                    ", @Template" &
                    ", @Message" &
                    ", @Signature" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim con As OleDbConnection = New OleDbConnection(GetConString())
        Dim SQLCon As SqlConnection = New SqlConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@isSMS", isSMS)
            cmd.Parameters.AddWithValue("@CategoryID", CategoryID)
            cmd.Parameters.AddWithValue("@Template", Template)
            cmd.Parameters.AddWithValue("@Message", Message)
            cmd.Parameters.AddWithValue("@Signature", Signature)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If SMSTemplateID > 0 Then cmd.Parameters.AddWithValue("@SMSTemplateID", SMSTemplateID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMS Email Template could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                If Not IsNothing(SendOpenSMS) Then SendOpenSMS.RefreshButton.PerformClick()

                Dim newID As String = String.Empty
                If ReturnNewID AndAlso SMSTemplateID = 0 Then
                    newID = GetFieldVal("[SMSEmailTemplate]", "[SMSTemplateID]", "[myGuid] LIKE '" & myGuid & "'")
                    If newID <> "" Then result = CInt(newID)
                End If
                If RecordNoFld <> "" AndAlso SMSTemplateID = 0 Then
                    If newID = "" Then newID = GetFieldVal("[SMSEmailTemplate]", "[SMSTemplateID]", "[myGuid] LIKE '" & myGuid & "'")
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                    Dim rn As Integer = UpdateFieldVal("[SMSEmailTemplate]", "[SMSTemplateID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                    If rn <> 1 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                End If

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "SMS Email Template save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function

#End Region

#Region "Insert, Edit SMSEmailSchedule"

    ''' <summary>
    ''' Inserts new SMSEmailSchedule if SMSEmailScheduleID value passed = 0; Updates existing SMSEmailSchedule if SMSEmailScheduleID value passed > 0
    ''' </summary>
    ''' <param name="SMSEmailScheduleID">Primary Key, Integer DataType</param>
    ''' <param name="SMSEmailTemplateID">Foreign Key, Integer DataType, Value > 0</param>
    ''' <param name="SendDate">Date DataType</param>
    ''' <param name="SendTo">String DataType</param>
    ''' <param name="Sent">Boolean DataType, True/False, or -1/0</param>
    ''' <param name="isSMS">Boolean DataType, True/False, or -1/0</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveSMSEmailSchedule(
                           ByVal SMSEmailScheduleID As Integer,
                           ByVal SMSEmailTemplateID As Integer,
                           ByVal SendDate As DateTime,
                           ByVal SendTo As String,
                           ByVal Sent As Boolean,
                           ByVal isSMS As Boolean,
                           ByVal myGuid As String,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If SMSEmailScheduleID > 0 Then
            mySQL = "UPDATE [SMSEmailSchedule] SET " &
                "  [SMSEmailTemplateID] = @SMSEmailTemplateID" &
                ", [SendDate] = @SendDate" &
                ", [SendTo] = @SendTo" &
                ", [Sent] = @Sent" &
                ", [isSMS] = @isSMS" &
                ", [myGuid] = @myGuid" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([SMSEmailScheduleID] = @SMSEmailScheduleID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSEmailSchedule] " &
                "(" &
                    "  [SMSEmailTemplateID]" &
                    ", [SendDate]" &
                    ", [SendTo]" &
                    ", [Sent]" &
                    ", [isSMS]" &
                    ", [myGuid]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @SMSEmailTemplateID" &
                    ", @SendDate" &
                    ", @SendTo" &
                    ", @Sent" &
                    ", @isSMS" &
                    ", @myGuid" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim con As OleDbConnection = New OleDbConnection(GetConString())
        Dim SQLCon As SqlConnection = New SqlConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            cmd.Parameters.AddWithValue("@SMSEmailTemplateID", SMSEmailTemplateID)
            If SendDate = Nothing Then SendDate = "#01 Jan 1753 00:00:01#" Else SendDate = SendDate.ToString("dd MMM yyyy HH:mm:ss")
            cmd.Parameters.AddWithValue("@SendDate", SendDate)
            cmd.Parameters.AddWithValue("@SendTo", SendTo)
            cmd.Parameters.AddWithValue("@Sent", Sent)
            cmd.Parameters.AddWithValue("@isSMS", isSMS)
            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Now().ToString("dd MMM yyyy HH:mm:ss"))
            If SMSEmailScheduleID > 0 Then cmd.Parameters.AddWithValue("@SMSEmailScheduleID", SMSEmailScheduleID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMS Email Schedule could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                Dim newID As String = String.Empty
                If (ReturnNewID AndAlso SMSEmailScheduleID = 0) Then
                    If myGuid.Length > 0 Then
                        i = 0
                        Do While newID = "" AndAlso i < 20
                            Threading.Thread.Sleep(100)
                            newID = GetFieldVal("SMSEmailSchedule", "SMSEmailScheduleID", "myGuid LIKE '" & myGuid & "'")
                            i += 1
                        Loop
                    End If
                    If newID <> "" Then
                        result = CInt(newID)
                    Else
                        Beep()
                        mainMDI.StatusLabel.ForeColor = Color.Red
                        mainMDI.StatusLabel.Text = "New ID could not be assigned"
                    End If

                End If

                If RecordNoFld <> "" AndAlso SMSEmailScheduleID = 0 Then
                    'If newID = "" Then newID = CInt(My.Settings.SMSEmailScheduleNo) + 1 
                    If newID = "" Then
                        If myGuid.Length > 0 Then
                            i = 0
                            Do While newID = "" AndAlso i < 5
                                Threading.Thread.Sleep(100)
                                newID = GetFieldVal("SMSEmailSchedule", "SMSEmailScheduleID", "myGuid LIKE '" & myGuid & "'")
                                i += 1
                            Loop
                        End If
                    End If
                    If newID <> "" Then
                        result = CInt(newID)
                        Dim rn As Integer = UpdateFieldVal("[SMSEmailSchedule]", "[SMSEmailScheduleID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                        If rn <> 1 Then
                            Beep()
                            mainMDI.StatusLabel.ForeColor = Color.Red
                            mainMDI.StatusLabel.Text = "Record Number was not created!"
                        End If
                    Else
                        Beep()
                        mainMDI.StatusLabel.ForeColor = Color.Red
                        mainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                    'newID = CInt(My.Settings.SMSEmailScheduleNo) + 1
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                End If

                'add names of the forms that need to be refreshed by this change

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "SMSEmailSchedule save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function

#End Region

    Public Function SaveSMSSettings(ByVal ID As Integer,
                                        ByVal myGuid As String,
                                        ByVal isSMS As Boolean,
                                        ByVal RegisteredName As String,
                                        ByVal APIKey As String) As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If ID > 0 Then
            mySQL = "UPDATE [SMSEmailSetting] SET " &
                "  [myGuid] = @myGuid" &
                ", [isSMS] = @isSMS" &
                ", [CategoryID] = @CategoryID" &
                ", [RegisteredName] = @RegisteredName" &
                ", [APIKey] = @APIKey" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([ID] = @ID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSEmailSetting] " &
                "(" &
                    "  [myGuid]" &
                    ", [isSMS]" &
                    ", [CategoryID]" &
                    ", [RegisteredName]" &
                    ", [APIKey]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @myGuid" &
                    ", @isSMS" &
                    ", @CategoryID" &
                    ", @RegisteredName" &
                    ", @APIKey" &
                    ", @LastUpdated" &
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
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@isSMS", isSMS)
            cmd.Parameters.AddWithValue("@CategoryID", 1)
            cmd.Parameters.AddWithValue("@RegisteredName", RegisteredName)
            cmd.Parameters.AddWithValue("@APIKey", APIKey)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If ID > 0 Then cmd.Parameters.AddWithValue("@ID", ID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMSEmailSetting could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                'Call RefreshRequired(CalendarYearList, YearID)
                'Dim newID As String = String.Empty
                'If ReturnNewID AndAlso YearID = 0 Then
                '    newID = GetFieldVal("[CalendarYear]", "[YearID]", "[myGuid] LIKE '" & myGuid & "'")
                '    If newID <> "" Then result = CInt(newID)
                'End If
                'If RecordNoFld <> "" AndAlso YearID = 0 Then
                '    If newID = "" Then newID = GetFieldVal("[CalendarYear]", "[YearID]", "[myGuid] LIKE '" & myGuid & "'")
                '    'replace tAbbr with a desired prefix in the Company Settings or right here
                '    Dim rn As Integer = UpdateFieldVal("[CalendarYear]", "[YearID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                '    If rn <> 1 Then
                '        Beep()
                '        mainMDI.StatusLabel.Text = "Record Number was not created!"
                '    End If
                'End If

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "Calendar Year save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function
#Region "Insert, Edit SMSCategory"

    ''' <summary>
    ''' Inserts new SMSCategory if SMSCategoryID value passed = 0; Updates existing SMSCategory if SMSCategoryID value passed > 0
    ''' </summary>
    ''' <param name="SMSCategoryID">Integer DataType</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="Category">String DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveSMSCategory(
                           ByVal SMSCategoryID As Integer,
                           ByVal myGuid As String,
                           ByVal Category As String,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If SMSCategoryID > 0 Then
            mySQL = "UPDATE [SMSCategory] SET " &
                "  [myGuid] = @myGuid" &
                ", [Category] = @Category" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([SMSCategoryID] = @SMSCategoryID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSCategory] " &
                "(" &
                    "  [myGuid]" &
                    ", [Category]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @myGuid" &
                    ", @Category" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim con As OleDbConnection = New OleDbConnection(GetConString())
        Dim SQLCon As SqlConnection = New SqlConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@Category", Category)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If SMSCategoryID > 0 Then cmd.Parameters.AddWithValue("@SMSCategoryID", SMSCategoryID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMS Category could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                Dim newID As String = String.Empty
                If ReturnNewID AndAlso SMSCategoryID = 0 Then
                    newID = GetFieldVal("[SMSCategory]", "[SMSCategoryID]", "[myGuid] LIKE '" & myGuid & "'")
                    If newID <> "" Then result = CInt(newID)
                End If
                If RecordNoFld <> "" AndAlso SMSCategoryID = 0 Then
                    If newID = "" Then newID = GetFieldVal("[SMSCategory]", "[SMSCategoryID]", "[myGuid] LIKE '" & myGuid & "'")
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                    Dim rn As Integer = UpdateFieldVal("[SMSCategory]", "[SMSCategoryID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                    If rn <> 1 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                End If

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "SMS Category save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function

#End Region

#Region "Insert, Edit SMSTemplate"

    ''' <summary>
    ''' Inserts new SMSTemplate if SMSTemplateID value passed = 0; Updates existing SMSTemplate if SMSTemplateID value passed > 0
    ''' </summary>
    ''' <param name="SMSTemplateID">Integer DataType</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="CategoryID">Integer DataType</param>
    ''' <param name="Template">String DataType</param>
    ''' <param name="Message">String DataType</param>
    ''' <param name="Signature">String DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveSMSTemplate(
                           ByVal SMSTemplateID As Integer,
                           ByVal myGuid As String,
                           ByVal CategoryID As Integer,
                           ByVal Template As String,
                           ByVal Message As String,
                           ByVal Signature As String,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If SMSTemplateID > 0 Then
            mySQL = "UPDATE [SMSEmailTemplate] SET " &
                "  [myGuid] = @myGuid" &
                ", [CategoryID] = @CategoryID" &
                ", [isSMS] = @isSMS" &
                ", [Template] = @Template" &
                ", [Message] = @Message" &
                ", [Signature] = @Signature" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([SMSTemplateID] = @SMSTemplateID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSEmailTemplate] " &
                "(" &
                    "  [myGuid]" &
                    ", [CategoryID]" &
                    ", [isSMS]" &
                    ", [Template]" &
                    ", [Message]" &
                    ", [Signature]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @myGuid" &
                    ", @CategoryID" &
                    ", @isSMS" &
                    ", @Template" &
                    ", @Message" &
                    ", @Signature" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim con As OleDbConnection = New OleDbConnection(GetConString())
        ' Dim SQLCon As OleDbConnection = New OleDbConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@CategoryID", CategoryID)
            cmd.Parameters.AddWithValue("@isSMS", True)
            cmd.Parameters.AddWithValue("@Template", Template)
            cmd.Parameters.AddWithValue("@Message", Message)
            cmd.Parameters.AddWithValue("@Signature", Signature)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If SMSTemplateID > 0 Then cmd.Parameters.AddWithValue("@SMSTemplateID", SMSTemplateID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMS Template could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                Dim newID As String = String.Empty
                If ReturnNewID AndAlso SMSTemplateID = 0 Then
                    newID = GetFieldVal("[SMSTemplate]", "[SMSTemplateID]", "[myGuid] LIKE '" & myGuid & "'")
                    If newID <> "" Then result = CInt(newID)
                End If
                If RecordNoFld <> "" AndAlso SMSTemplateID = 0 Then
                    If newID = "" Then newID = GetFieldVal("[SMSTemplate]", "[SMSTemplateID]", "[myGuid] LIKE '" & myGuid & "'")
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                    Dim rn As Integer = UpdateFieldVal("[SMSTemplate]", "[SMSTemplateID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                    If rn <> 1 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                End If

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "SMS Template save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function

#End Region

#Region "Insert, Edit SMSEmailAutoSent"

    ''' <summary>
    ''' Inserts new SMSEmailAutoSent if ID value passed = 0; Updates existing SMSEmailAutoSent if ID value passed > 0
    ''' </summary>
    ''' <param name="ID">Integer DataType</param>
    ''' <param name="myGuid">String DataType</param>
    ''' <param name="isSMS">Boolean DataType</param>
    ''' <param name="Title">String DataType</param>
    ''' <param name="StartDate">Date DataType</param>
    ''' <param name="EndDate">Date DataType</param>
    ''' <param name="FrequencyID">Integer DataType</param>
    ''' <param name="SendStartDate">Date DataType</param>
    ''' <param name="LastSent">Date DataType</param>
    ''' <param name="ReturnNewID">Boolean; True if saved ID is needed; False if not needed</param>
    ''' <param name="RecordNoFld">String; Name of field that saves record number, eg MemberNo</param>
    ''' <returns>1 = Save Successful; 0 = Save Failed</returns>
    ''' <remarks>All required fields should be passed. PK Value = 0 for New Record; PK Value > 0 for Update Record</remarks>
    Public Function SaveSMSEmailAutoSent(
                           ByVal ID As Integer,
                           ByVal myGuid As String,
                           ByVal isSMS As Boolean,
                           ByVal Title As String,
                           ByVal StartDate As DateTime,
                           ByVal EndDate As DateTime,
                           ByVal FrequencyID As Integer,
                           ByVal SendStartDate As DateTime,
                           ByVal LastSent As DateTime,
                           Optional ByVal ReturnNewID As Boolean = False,
                           Optional ByVal RecordNoFld As String = "") As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If ID > 0 Then
            mySQL = "UPDATE [SMSEmailAutoSent] SET " &
                "  [myGuid] = @myGuid" &
                ", [isSMS] = @isSMS" &
                ", [Title] = @Title" &
                ", [StartDate] = @StartDate" &
                ", [EndDate] = @EndDate" &
                ", [FrequencyID] = @FrequencyID" &
                ", [SendStartDate] = @SendStartDate" &
                ", [LastSent] = @LastSent" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([ID] = @ID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [SMSEmailAutoSent] " &
                "(" &
                    "  [myGuid]" &
                    ", [isSMS]" &
                    ", [Title]" &
                    ", [StartDate]" &
                    ", [EndDate]" &
                    ", [FrequencyID]" &
                    ", [SendStartDate]" &
                    ", [LastSent]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @myGuid" &
                    ", @isSMS" &
                    ", @Title" &
                    ", @StartDate" &
                    ", @EndDate" &
                    ", @FrequencyID" &
                    ", @SendStartDate" &
                    ", @LastSent" &
                    ", @LastUpdated" &
                ")"
        End If

        'Dim ConString As String = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=|DataDirectory|\ACCDB.accdb; Integrated Security=True"
        'Dim ConString As String = "ProviderName=System.Data.SqlClient; Data Source=localhost;Initial Catalog=SQLDB; Integrated Security=True"
        'Dim con As OleDbConnection = New OleDbConnection(GetConString())
        Dim SQLCon As SqlConnection = New SqlConnection(GetConString())

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If

            If myGuid.Trim.Length < 36 Then myGuid = UCase(System.Guid.NewGuid.ToString())
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@isSMS", isSMS)
            cmd.Parameters.AddWithValue("@Title", Title)
            cmd.Parameters.AddWithValue("@StartDate", Date.Parse(StartDate))
            cmd.Parameters.AddWithValue("@EndDate", Date.Parse(EndDate))
            cmd.Parameters.AddWithValue("@FrequencyID", FrequencyID)
            cmd.Parameters.AddWithValue("@SendStartDate", Date.Parse(SendStartDate))
            cmd.Parameters.AddWithValue("@LastSent", Date.Parse(LastSent))
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If ID > 0 Then cmd.Parameters.AddWithValue("@ID", ID)

            paramObj = cmd.Parameters

            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "SMS Email Auto Sent could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                Dim newID As String = String.Empty
                If ReturnNewID AndAlso ID = 0 Then
                    newID = GetFieldVal("[SMSEmailAutoSent]", "[ID]", "[myGuid] LIKE '" & myGuid & "'")
                    If newID <> "" Then result = CInt(newID)
                End If
                If RecordNoFld <> "" AndAlso ID = 0 Then
                    If newID = "" Then newID = GetFieldVal("[SMSEmailAutoSent]", "[ID]", "[myGuid] LIKE '" & myGuid & "'")
                    'replace tAbbr with a desired prefix in the Company Settings or right here
                    Dim rn As Integer = UpdateFieldVal("[SMSEmailAutoSent]", "[ID]", newID, "[" & RecordNoFld & "] = '" & tAbbr & newID & "'")
                    If rn <> 1 Then
                        Beep()
                        mainMDI.StatusLabel.Text = "Record Number was not created!"
                    End If
                End If

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "SMS Email Auto Sent save error: " & vbLf & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try

        Return result

    End Function

#End Region

End Module
