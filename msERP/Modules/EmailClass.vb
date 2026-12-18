Imports System.Net
Imports System.Net.Mail
Imports System.IO

Public Class EmailClass

#Region "EmailCredentials"

    Dim eSenderName As String = String.Empty
    Dim eSenderEmail As String = String.Empty
    Dim eReplyToName As String = String.Empty
    Dim eReplyToEmail As String = String.Empty
    Dim eCompany As String = String.Empty
    Dim eLocation As String = String.Empty
    Dim eSignature As String = String.Empty
    Dim eUsername As String = String.Empty
    Dim ePassword As String = String.Empty
    Dim eSendHost As String = String.Empty
    Dim eInHost As String = String.Empty
    Dim eSendTo As String = String.Empty
    Dim eStart As Date
    Dim eEnd As Date
    Dim eMax As Integer = 0
    Dim eNoSent As Integer = 0

#End Region

    Public trashCan As String = String.Empty

    ''' <summary>
    ''' Sends email according to parameters received
    ''' </summary>
    ''' <param name="eTo"></param>
    ''' <param name="eCc"></param>
    ''' <param name="eBcc"></param>
    ''' <param name="eSubject"></param>
    ''' <param name="eBody"></param>
    ''' <param name="eAttach"></param>
    ''' <param name="eHTML"></param>
    ''' <param name="ePriorityID"></param>
    ''' <param name="eReceived"></param>
    ''' <param name="eRead"></param>
    ''' <param name="eOutlook"></param>
    ''' <param name="eAccountID"></param>
    ''' <param name="isBulk"></param>
    ''' <param name="eBulkID"></param>
    ''' <remarks></remarks>
    Public Function SendEmail(ByVal emailID As Integer, _
                         ByVal eTo As String, _
                         Optional ByVal eCc As String = "", _
                         Optional ByVal eBcc As String = "", _
                         Optional ByVal eSubject As String = "", _
                         Optional ByVal eBody As String = "", _
                         Optional ByVal eAttach As String = "", _
                         Optional ByVal eHTML As Boolean = False, _
                         Optional ByVal ePriorityID As Integer = 2, _
                         Optional ByVal eReceived As Boolean = False, _
                         Optional ByVal eRead As Boolean = False, _
                         Optional ByVal eOutlook As Boolean = False, _
                         Optional ByVal eAccountID As Integer = 0, _
                         Optional ByVal isBulk As Boolean = False, _
                         Optional ByVal eBulkID As Integer = 0) As Integer

        Dim success As Integer = 0
        'create the mail message
        Dim mail As New MailMessage()
        Dim sendErrors As String = String.Empty

        MainMDI.StatusLabel.Text = "Creating email..."

        ''get time left before one hour is reached
        'Dim timeLeft As Integer = DateDiff(DateInterval.Minute, eEnd, Date.Now)

        'If timeLeft > 60 Then

        '    'reset start and end times
        '    MainMDI.EmailCredentialsTableAdapter.Fill(MainMDI.MyDataset.EmailCredentials)
        '    Dim eRow As MainDataSet.EmailCredentialsRow
        '    eRow = MainMDI.MyDataset.EmailCredentials.FindByID(eAccountID)

        '    eRow.BeginEdit()

        '    With eRow

        '        .StartTime = Date.Now()
        '        .NumberSent = 0

        '    End With

        '    eRow.EndEdit()

        '    Dim lastUpdated As Integer = MainMDI.EmailCredentialsTableAdapter.Update(MainMDI.MyDataset.EmailCredentials)

        'End If

        'get credentials from bulk or from credentials
        If isBulk Then

        Else

            Dim CredentialID As Integer = 1
            MainMDI.EmailCredentialsTableAdapter.Fill(MainMDI.MyDataSet.EmailCredentials)

            Dim cRow As MainDataSet.EmailCredentialsRow
            cRow = MainMDI.MyDataSet.EmailCredentials.FindByID(CredentialID)

            With cRow

                eSenderName = .SenderName
                eSenderEmail = .SenderEmail
                eReplyToName = .ReplyToName
                eReplyToEmail = .ReplyToEmail

                eUsername = .Username
                ePassword = .Password
                eSendHost = .SendingHost

                MyCompanyID = .CompanyNameID
                ' eLocation = .Location
                eSignature = ""

                eMax = .MaxHour
                eNoSent = .NoSent
                eStart = .StartTime
                eEnd = .EndTime

            End With

        End If

        ''get the number remaining to send
        Dim noToSend As Integer = eMax - eNoSent

        'If noToSend = 0 Then 'reset when to restart, exit sub

        '    'send them to bulkControl and start the bulkTimer
        '    MainMDI.BulkTimer.Stop()
        '    MainMDI.BulkTimer.Interval = timeLeft * 60

        '    If Not isBulk Then Call AddToBulk(eAccountID, eTo, eCc, eBcc, eSubject, eBody, eAttach, eSignature, eReplyToEmail, eReplyToName, eHTML, ePriorityID, eBulkID)

        '    MainMDI.BulkTimer.Start()
        '    Exit Sub

        'End If

        ' add the addresses to send to as senderEmail[, senderName]
        If eSenderEmail <> "" AndAlso eSenderName <> "" Then
            mail.From = New MailAddress(eSenderEmail, eSenderName)
        ElseIf eSenderEmail <> "" Then
            mail.From = New MailAddress(eSenderEmail)
        End If

        If eReplyToEmail <> "" AndAlso eReplyToName <> "" Then
            mail.ReplyTo = New MailAddress(eReplyToEmail, eReplyToName)
        ElseIf eReplyToEmail <> "" Then
            mail.ReplyTo = New MailAddress(eReplyToEmail)
        End If

        'to add custom headers, we use the Headers.Add(...) method to add headers to the 
        '.Headers collection
        If eCompany <> "" Then mail.Headers.Add("X-Company", eCompany)
        If eLocation <> "" Then mail.Headers.Add("X-Location", eLocation)

        'set the subject
        If eSubject <> "" Then mail.Subject = eSubject

        'first we create the Plain Text part
        Dim plainView As AlternateView = AlternateView.CreateAlternateViewFromString(eBody, Nothing, "text/plain")

        'add both so the user gets what they opted for
        mail.AlternateViews.Add(plainView)

        'then we create the Html part
        If eHTML Then
            'to embed images, we need to use the prefix 'cid' in the img src value
            'the cid value will map to the Content-Id of a Linked resource.
            'thus <img src='cid:companylogo'> will map to a LinkedResource with a ContentId of 'companylogo'
            Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString( _
                "<b>" & eBody & "</b>" & _
                "<p>" & eSenderEmail & "</p>" & _
                "<p><img src=cid:signature></p>", _
                Nothing, "text/html")
            'create the LinkedResource (embedded image) as image.ext
            If eSignature <> "" Then
                eSignature = AppPath & "\CoInfo\plus.png"
                Dim sign As New LinkedResource(eSignature)
                sign.ContentId = "signature"
                'add the LinkedResource to the appropriate view
                htmlView.LinkedResources.Add(sign)
            End If
            mail.AlternateViews.Add(htmlView)
        End If

        'optional: add an attachment as file.ext from the filesystem
        If eAttach.Trim().Length > 0 Then
            Try
                If eAttach.Contains(";") Then
                    Dim att() As String = eAttach.Split(";")
                    For Each a As String In att
                        If Trim(a).Length > 0 Then mail.Attachments.Add(New Attachment(a))
                    Next
                Else
                    mail.Attachments.Add(New Attachment(eAttach))
                End If

            Catch ex As Exception

                sendErrors = "Attachments " & eAttach & " for email " & eSubject & " could not be found. Please delete this email from Outbox" & vbCr & ex.ToString()
                'MessageBox.Show("Attachments " & eAttach & " for email " & eSubject & " could not be found. Please delete this email from Outbox", "Missing Attachment", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

                'Dim myID As Integer = Outbox.EmailOutboxDataGridView.CurrentRow.Cells(0).Value
                'Dim eRow As MainDataSet.EmailOutboxRow
                'Dim rowsAffected As Integer = 0
                'eRow = Outbox.myDataSet.EmailOutbox.FindByEmailID(myID)
                'eRow.Delete()
                'rowsAffected = Outbox.EmailOutboxTableAdapter.Update(Outbox.myDataSet.EmailOutbox)
                'Outbox.EmailOutboxTableAdapter.Fill(Outbox.myDataSet.EmailOutbox)

                Exit Function

            End Try

        End If

        'optional: specify the priority of the mail message
        If ePriorityID = 1 Then
            mail.Priority = MailPriority.High
        ElseIf ePriorityID = 3 Then
            mail.Priority = MailPriority.Low
        Else
            mail.Priority = MailPriority.Normal
        End If

        'To request a read receipt, we need ot add a custom header named 'Disposition-Notification-To'
        'in this example, read receipts will go back to 'someaddress@mydomain.com'
        'it's important to note that read receipts will only be sent by those mail clients that 
        'a) support them
        'and
        'b) have them enabled/accepted.
        If eReceived Then mail.Headers.Add("Disposition-Notification-To", eReplyToEmail & ", " & eReplyToName)

        'send the message
        'specify the mail server address 
        Dim server, port As String
        If eSendHost.Contains(":") Then
            server = eSendHost.Substring(0, eSendHost.IndexOf(":"))
            port = CInt(eSendHost.Substring(eSendHost.IndexOf(":")))
        ElseIf eSendHost <> "" Then
            server = eSendHost
            port = 465
        Else
            server = "127.0.0.1"
            port = 25
        End If

        Dim smtp As New SmtpClient(server)

        'optional: to change the port (default is 25), we set the port property
        'If eSendHost.Contains(":") Then smtp.Port = port Else port = 25
        'optional: to authenticate we set the username and password properites on the SmtpClient
        smtp.Credentials = New NetworkCredential(eUsername, ePassword)

        MainMDI.StatusLabel.Text = "Sending Email..."

        'mail.To.Add(New MailAddress("you@yourcompany.com", "Beth Jones"))
        'add the addresses to send to as toEmail[, toName]
        Dim tStarted As Date = Date.Now
        Dim sentNo As Integer = 0
        Dim eToBulk As String = String.Empty
        If eTo.Trim.Length > 0 Then
            Dim toArray() As String = eTo.Split(";")
            For Each t As String In toArray
                Dim tEmail As String = Trim(t)
                If sentNo <= noToSend Then
                    Try
                        If t.Contains("(") Then
                            Dim tLen As Integer = t.Trim.Length
                            Dim tStart As Integer = t.IndexOf("(") + 1
                            tEmail = t.Substring(tStart, (tLen - tStart - 1)).Trim
                            Dim tName As String = ""
                            If Not tStart = 0 Then tName = t.Substring(0, tStart - 1).Trim
                            mail.To.Add(New MailAddress(tEmail, tName))
                        Else
                            mail.To.Add(New MailAddress(t))
                        End If
                        smtp.Send(mail)
                        success = 1
                        mail.To.Remove(New MailAddress(t))
                        sentNo += 1

                    Catch ex As Exception

                        sendErrors &= "Email " & eSubject & " to " & t & " could not be sent due to server/email address rejection. Please delete this email from Outbox" & vbCr & ex.Message
                        'MessageBox.Show("Email " & eSubject & " to " & t & " could not be sent due to server/email address rejection. Please delete this email from Outbox", "Missing Attachment", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

                    End Try
                Else
                    'add the rest to EmailBulk
                    If eToBulk = "" Then eToBulk = t Else eToBulk &= "; " & t
                End If
            Next
        End If

        'add the addresses to send to as cEmail[, cName]
        Dim eCcBulk As String = String.Empty
        If eCc <> "" Then
            Dim toArray() As String = eTo.Split(";")
            For Each t As String In toArray
                Dim tEmail As String = t
                If sentNo <= noToSend Then
                    Try

                        If t.Contains("(") Then
                            Dim tLen As Integer = t.Trim.Length
                            Dim tStart As Integer = t.IndexOf("(") + 1
                            tEmail = t.Substring(tStart, (tLen - tStart - 1)).Trim
                            Dim tName As String = ""
                            If Not tStart = 0 Then tName = t.Substring(0, tStart - 1).Trim
                            mail.CC.Add(New MailAddress(tEmail, tName))
                        Else
                            mail.CC.Add(New MailAddress(t))
                        End If

                        smtp.Send(mail)
                        mail.CC.Remove(New MailAddress(t))
                        sentNo += 1

                    Catch ex As Exception
                        sendErrors &= "Email " & eSubject & " copied to " & t & " could not be sent due to server/email address rejection. Please delete this email from Outbox" & vbCr & ex.Message
                        'MessageBox.Show("Email " & eSubject & " copied to " & t & " could not be sent due to server/email address rejection. Please delete this email from Outbox", "Missing Attachment", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

                    End Try
                Else
                    'add the rest to EmailBulk
                    If eCcBulk = "" Then eCcBulk = t Else eCcBulk &= "; " & t
                End If
            Next
        End If

        'add the addresses to send to as bEmail[, cName]
        Dim eBccBulk As String = String.Empty
        If eBcc <> "" Then
            Dim toArray() As String = eTo.Split(";")
            For Each b As String In toArray
                Dim bEmail As String = ""
                If sentNo <= noToSend Then
                    Try
                        If b.Contains("(") Then
                            Dim bLen As Integer = b.Trim.Length
                            Dim bStart As Integer = b.IndexOf("(") + 1
                            bEmail = b.Substring(bStart, (bLen - bStart - 1)).Trim
                            Dim bName As String = ""
                            If Not bStart = 0 Then bName = b.Substring(0, bStart - 1).Trim
                            mail.Bcc.Add(New MailAddress(bEmail, bName))
                        Else
                            mail.Bcc.Add(New MailAddress(b))
                        End If
                        smtp.Send(mail)
                        mail.Bcc.Remove(New MailAddress(b))
                        sentNo += 1
                    Catch ex As Exception
                        sendErrors &= "Email " & eSubject & " blind copied to " & b & " could not be sent due to server/email address rejection. Please delete this email from Outbox" & vbCr & ex.Message
                        'MessageBox.Show("Email " & eSubject & " blind copied to " & b & " could not be sent due to server/email address rejection. Please delete this email from Outbox", "Missing Attachment", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

                    End Try
                Else
                    'add the rest to EmailBulk
                    If eBccBulk = "" Then eBccBulk = b Else eBccBulk &= "; " & b
                End If
            Next
        End If

        'smtp.Send(mail)
        mail.Dispose()

        'If eToBulk <> "" Or eCcBulk <> "" Or eBccBulk <> "" Then

        '    MainMDI.StatusLabel.Text = "adding emails to bulk queue..."

        '    Call AddToBulk(eAccountID, eToBulk, eCcBulk, eBccBulk, eSubject, eBody, eAttach, eSignature, eReplyToEmail, eReplyToName, eBulkID, eHTML, ePriorityID)

        '    If sentNo > 0 Then
        '        MainMDI.StatusLabel.Text = eSubject & " Email successfully sent"

        '    End If
        '    MainMDI.StatusLabel.Text = "Bulk emails have been queued for sending later"

        'End If

        ''If eTo <> "" Or eCc <> "" Or eBcc <> "" Then
        'If sentNo > 0 Then

        '    MainMDI.StatusLabel.Text = eSubject & " Email successfully sent"
        '    'add to sent emails
        '    'remove from outbox
        '    'update status of email quota
        '    Call AddToSentEmails(eAccountID, eTo, eCc, eBcc, eSubject, eBody, eAttach, eSignature, eReplyToEmail, eReplyToName, eBulkID, eHTML, ePriorityID)

        '    Dim eRow As MainDataSet.EmailCredentialsRow
        '    eRow = MainMDI.MyDataset.EmailCredentials.FindByID(eAccountID)

        '    With eRow

        '        eRow.BeginEdit()

        '        .StartTime = tStarted
        '        .EndTime = Date.Now
        '        .NumberSent = sentNo
        '        .LastUpdated = Date.Now

        '        eRow.EndEdit()

        '    End With

        '    MainMDI.EmailCredentialsTableAdapter.Update(MainMDI.MyDataset.EmailCredentials)

        'Else

        '    Call SaveErrors(emailID, sendErrors)
        '    MainMDI.StatusLabel.Text = "Sending Email failed"
        '    'sendErrors &= "Email " & eSubject & " could not be sent due to some errors. Please delete this email from Outbox"

        'End If
        Return success
    End Function

    'Private Sub SaveErrors(ByVal emailID As Integer, ByVal errors As String)

    '    Dim cRow As MainDataSet.EmailOutboxRow
    '    cRow = MainMDI.MyDataset.EmailOutbox.FindByEmailID(emailID)

    '    cRow.BeginEdit()

    '    cRow.Report = errors
    '    cRow.Skip = True

    '    cRow.EndEdit()

    '    MainMDI.EmailOutboxTableAdapter.Update(MainMDI.MyDataset.EmailOutbox)

    '    If Not Outbox Is Nothing Then Outbox.EmailOutboxTableAdapter.Fill(Outbox.myDataSet.EmailOutbox)

    'End Sub

    'Private Sub AddToBulk(ByVal eAccountID As Integer, _
    '                      ByVal eTo As String, _
    '                      ByVal eCc As String, _
    '                      ByVal eBcc As String, _
    '                      ByVal eSub As String, _
    '                      ByVal eBody As String, _
    '                      ByVal eAttach As String, _
    '                      Optional ByVal eSign As String = "", _
    '                      Optional ByVal eReplyEmail As String = "", _
    '                      Optional ByVal eReplyName As String = "", _
    '                      Optional ByVal eBulkID As Integer = 0, _
    '                      Optional ByVal eHTML As Boolean = True, _
    '                      Optional ByVal ePriorityID As Integer = 2, _
    '                      Optional ByVal isReceived As Boolean = False, _
    '                      Optional ByVal isRead As Boolean = False, _
    '                      Optional ByVal isOutlook As Boolean = False)

    '    Dim cRow As MainDataSet.EmailBulkControlRow
    '    cRow = MainMDI.MyDataset.EmailBulkControl.NewEmailBulkControlRow

    '    With cRow

    '        .AccountID = eAccountID

    '        .toAddress = eTo
    '        .ccAddress = eCc
    '        .bcAddress = eBcc
    '        .emailSubject = eSub
    '        .emailBody = eBody
    '        .attachedFile = eAttach

    '        .HTML = eHTML
    '        .PriorityID = ePriorityID '1=High; 2=Normal; 3=Low
    '        .ConfirmReceived = isReceived
    '        .ConfirmRead = isRead
    '        .Outlook = isOutlook
    '        .Signature = eSign

    '        .LastUpdated = Date.Now()

    '    End With

    '    MainMDI.MyDataset.EmailBulkControl.AddEmailBulkControlRow(cRow)

    '    Dim rowsAffected As Integer = MainMDI.EmailBulkControlTableAdapter.Update(MainMDI.MyDataset.EmailBulkControl)

    'End Sub

    'Private Sub AddToSentEmails(ByVal eAccountID As Integer, _
    '                          ByVal eTo As String, _
    '                          ByVal eCc As String, _
    '                          ByVal eBcc As String, _
    '                          ByVal eSub As String, _
    '                          ByVal eBody As String, _
    '                          ByVal eAttach As String, _
    '                          Optional ByVal eSign As String = "", _
    '                          Optional ByVal eReplyEmail As String = "", _
    '                          Optional ByVal eReplyName As String = "", _
    '                          Optional ByVal eBulkID As Integer = 0, _
    '                          Optional ByVal eHTML As Boolean = True, _
    '                          Optional ByVal ePriorityID As Integer = 2, _
    '                          Optional ByVal isReceived As Boolean = False, _
    '                          Optional ByVal isRead As Boolean = False, _
    '                          Optional ByVal isOutlook As Boolean = False)

    '    Dim cRow As MainDataSet.EmailSentRow
    '    cRow = MainMDI.MyDataset.EmailSent.NewEmailSentRow

    '    With cRow

    '        .AccountID = eAccountID

    '        .toAddress = eTo
    '        .ccAddress = eCc
    '        .bcAddress = eBcc
    '        .emailSubject = eSub
    '        .emailBody = eBody
    '        .attachedFile = eAttach

    '        .HTML = eHTML
    '        .PriorityID = ePriorityID '1=High; 2=Normal; 3=Low
    '        .ConfirmReceived = isReceived
    '        .ConfirmRead = isRead
    '        .Outlook = isOutlook

    '        .LastUpdated = Date.Now()

    '    End With

    '    MainMDI.MyDataset.EmailSent.AddEmailSentRow(cRow)

    '    Dim rowsAffected As Integer = MainMDI.EmailSentTableAdapter.Update(MainMDI.MyDataset.EmailSent)

    '    If Not SentEmails Is Nothing Then SentEmails.EmailSentTableAdapter.Fill(SentEmails.myDataSet.EmailSent)

    'End Sub

End Class
