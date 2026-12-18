'http://www.progtalk.com/ViewArticle.aspx?ArticleID=52

Imports System
Imports System.Data
Imports System.Configuration
Imports System.Web
Imports System.Net.Mail

Namespace SendClass

    ''' <summary>
    ''' Summary description for Email by Nubyra
    ''' </summary>
    Public Class Email

        ''' <summary>
        ''' receives the proper variables one at a time from SendButton event
        ''' </summary>
        ''' <param name="SentFrom"></param>
        ''' <param name="SentTo"></param>
        ''' <param name="eSubject"></param>
        ''' <param name="eBody"></param>
        ''' <param name="allAttachments"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function SendEmail(ByVal SentFrom As String, ByVal SentTo As String, ByVal eSubject As String, ByVal eBody As String, ByVal allAttachments As ArrayList, Optional ByVal Pass As String = "xxxx", Optional ByVal MyHosts As String = "") As String

            Try
                'indicate to user that a message is being sent
                MainMDI.StatusLabel.Text = "Please wait... an email is being sent to " + SentTo
                Dim em As New MailMessage(SentFrom, SentTo, eSubject, eBody)
                ' The attachments arraylist should point to a file location where
                ' the attachment resides - add the attachments to the message
                If (Not allAttachments Is Nothing) Then

                    Dim attach As String

                    For Each attach In allAttachments
                        Dim attached As New Attachment(attach)
                        em.Attachments.Add(attached)
                    Next

                End If

                Dim smtp As SmtpClient = New SmtpClient()
                smtp.Host = "mail.mambographics.com"
                'smtp.Port = 26
                'smtp.Credentials = New Net.NetworkCredential(SentFrom, "jamondo")
                smtp.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis
                'the code that sends the email
                smtp.Send(em)

                'option: add code here to save the details of sent email to the database
                'Call AddtoTable()
                'this is however handled in the email form

                'communicate to user: successfully sent
                Return "Message sent to " + SentTo + " at " + DateTime.Now.ToString()

            Catch ex As Exception

                Return ex.Message

            End Try

        End Function

    End Class

End Namespace
