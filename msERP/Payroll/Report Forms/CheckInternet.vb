Option Explicit On

''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
' Copyright ©1996-2009 VBnet, Randy Birch, All Rights Reserved.
' Some pages may also contain other copyrights by the author.
''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
' Distribution: You can freely use this code in your own
'               applications, but you may not reproduce 
'               or publish this code on any web site,
'               online service, or distribute as source 
'               on any media without express permission.
''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

Imports System.Net.Mail
Imports System.Text
Imports System.IO.Ports
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Security.Cryptography
Imports System.Deployment

Imports System.Data.SqlClient
Imports System.IO
Imports System.Collections.ObjectModel

Public Class CheckInternet

    Private Const FLAG_ICC_FORCE_CONNECTION = &H1

    Private Declare Function InternetCheckConnection Lib "wininet.dll" _
       Alias "InternetCheckConnectionA" _
      (ByVal lpszUrl As String, _
       ByVal dwFlags As Long, _
       ByVal dwReserved As Long) As Long

    Private Sub Form_Load()

        CheckButton.Text = "Test Connection"

    End Sub

    Private Function CheckInetConnection(ByVal sUrlOfInterest As String) As Boolean

        CheckInetConnection = InternetCheckConnection(sUrlOfInterest, FLAG_ICC_FORCE_CONNECTION, 0&)

    End Function

    Private Sub CheckButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckButton.Click

        Dim sUrl As String

        sUrl = "http://www.yahoo.com/"

        If CheckInetConnection(sUrl) Then

            MsgBox("Connection to " & sUrl & " can be made.", vbInformation)

        Else

            MsgBox("Connection to " & sUrl & " is not possible at this time.", vbExclamation)

        End If

    End Sub

    Private Sub sendmail()
        'create an email message
        Dim message As New MailMessage("sender@address", "from@address", "Subject", "Message Text")
        Dim emailClient As New SmtpClient("Email Server Name")
        emailClient.Send(message)

        'determine if network is available
        Dim isAvailable As Boolean
        isAvailable = My.Computer.Network.IsAvailable

    End Sub

    Private Sub download()
        '*************************************
        'download a file using http
        My.Computer.Network.DownloadFile("http://www.URLtoDownloadFrom.net", "C:\filename.html")

    End Sub

    Private Sub uploadfile()
        'upload a file using http
        My.Computer.Network.UploadFile("c:\File.txt", "http://www.someserver.com/upload.aspx")
    End Sub

    Private Sub enumerateports()
        '**********************************
        'enumerate serial ports
        For Each portName As String In My.Computer.Ports.SerialPortNames

        Next

    End Sub

    Private Sub pingcomputer()
        '********************************************************
        'ping another computer
        Dim siteResponds As Boolean = False
        siteResponds = My.Computer.Network.Ping("somehost.my.domain")

    End Sub

    Private Sub readserialport()
        'read data from a serial port
        Dim buffer As New StringBuilder()
        Using comPort As SerialPort = My.Computer.Ports.OpenSerialPort("COM1")
            Do
                Dim line As String = comPort.ReadLine()
                If line Is Nothing Then
                    Exit Do
                Else
                    buffer.AppendLine(line)
                End If
            Loop
        End Using

    End Sub
    'Crystal Reports:
    '**************************************************
    Private Sub changeserveranddatabase()

        'change a server name and database
        Dim report As New ReportDocument()
        Dim connection As IConnectionInfo
        Dim oldServerName As String = "OldServer"
        Dim newServerName As String = "NewServer"
        Dim oldDatabaseName As String = "OldDatabase"
        Dim newDatabaseName As String = "NewDatabase"
        Dim userID As String = "MyUserID"
        Dim password As String = "MyPassword"

        report.Load("C:\My Crystal Reports\Report Name.rpt")

        ' Change the server name and database in main reports
        For Each connection In report.DataSourceConnections
            If (String.Compare(connection.ServerName, oldServerName, True) = 0 _
                And String.Compare(connection.DatabaseName, oldDatabaseName, True) = 0) Then
                ' SetConnection can also be used to set new logon and new database table
                report.DataSourceConnections(oldServerName, oldDatabaseName).SetConnection( _
                newServerName, newDatabaseName, userID, password)
            End If
        Next

        ' Change the server name and database in subreports
        Dim subreport As ReportDocument
        For Each subreport In report.Subreports
            For Each connection In subreport.DataSourceConnections
                If (String.Compare(connection.ServerName, oldServerName, True) = 0 _
                    And String.Compare(connection.DatabaseName, oldDatabaseName, True) = 0) Then
                    ' SetConnection can also be used to set new logon and new database table
                    subreport.DataSourceConnections(oldServerName, oldDatabaseName).SetConnection( _
                    newServerName, newDatabaseName, userID, password)
                End If

            Next

        Next

    End Sub

    Private Sub goie()

        '*****************************

        ' You can change other export options like page range by calling Export method with a ExportOptions object.
        Dim report1 As New ReportDocument()
        report1.Load("C:\My Crystal Reports\Report Name.rpt")
        report1.ExportToDisk(ExportFormatType.PortableDocFormat, "C:\My Crystal Reports\Report Name.pdf")
        report1.Close()

        '***********************

        Dim report2 As New ReportDocument()
        Dim exportOptions As New ExportOptions()
        Dim pdfExportFormatOptions As New PdfRtfWordFormatOptions()
        Dim diskDestinationOptions As New DiskFileDestinationOptions()

        ' Set the export format and format options
        exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
        pdfExportFormatOptions.FirstPageNumber = 1
        pdfExportFormatOptions.LastPageNumber = 5
        pdfExportFormatOptions.UsePageRange = True
        exportOptions.ExportFormatOptions = pdfExportFormatOptions

        ' Set the disk file options.
        exportOptions.ExportDestinationType = ExportDestinationType.DiskFile
        diskDestinationOptions.DiskFileName = "C:\My Crystal Reports\Report Name.pdf"
        exportOptions.DestinationOptions = diskDestinationOptions

        report2.Load("C:\My Crystal Reports\Report Name.rpt")
        report2.Export(exportOptions)
        report2.Close()

        '********************************
        ' You can change more print options via PrintOptions property of ReportDocument
        Dim report3 As New ReportDocument()
        report3.Load("C:\My Crystal Reports\Report Name.rpt")
        report3.PrintToPrinter(1, True, 0, 0)
        report3.Close()

        '"************************
        Dim report4 As New ReportDocument()
        report4.Load("C:\My Crystal Reports\Report Name.rpt")

        Dim parameterField As ParameterField
        parameterField = report4.ParameterFields("Parameter1")

        ' If the parameter is from a subreport, specify the subreport name
        ' parameterField = report.ParameterFields("Parameter1", subreportName.rpt)

        ' Add all parameters value here
        parameterField.CurrentValues.AddValue(100.0)

        '*****************************
        Dim report5 As New ReportDocument()
        report5.Load("C:\My Crystal Reports\Report Name.rpt")

        Dim parameterField1 As ParameterField
        parameterField1 = report5.ParameterFields("Parameter1")

        ' If the parameter is from a subreport, specify the subreport name
        ' parameterField = report.ParameterFields("Parameter1", subreportName.rpt)

        ' Add all parameters value here
        parameterField1.CurrentValues.AddRange(0.0, 100.0, RangeBoundType.BoundInclusive, RangeBoundType.BoundInclusive)


        '******************************
        'Dim report6 As New ReportDocument()
        'Dim connection1 As IConnectionInfo
        'Dim serverName1 As String = "Server1"
        'Dim userID1 As String = "MyUserID"
        'Dim password1 As String = "MyPassword"

        'report6.Load("C:\My Crystal Reports\Report Name.rpt")

        '' Set Database Logon to main report
        'For Each connection1 In report6.DataSourceConnections
        '    Select Case connection1.ServerName
        '        Case serverName1
        '            connection.SetLogon(userID, password)
        '    End Select
        'Next

        '' Set Database Logon to subreport
        'Dim subreport1 As ReportDocument
        'For Each subreport1 In report6.Subreports
        '    For Each connection1 In subreport1.DataSourceConnections
        '        Select Case connection1.ServerName
        '            Case serverName1
        '                connection.SetLogon(userID, password)
        '        End Select
        '    Next
        'Next

        '*************************************
        'Datatypes in Visual Basic
        '************************************
        Dim oldDate As Date = #1/1/2002#
        Dim newDate As Date = Now
        Dim differenceInDays As Long = DateDiff(DateInterval.Day, oldDate, newDate)
        Dim spanFromDays As TimeSpan = New TimeSpan(CInt(differenceInDays), 0, 0, 0)

        '**********************************
        Dim oldTime As Date = Today
        Dim newTime As Date = Now

        ' You can also determine the difference in times in other units.
        Dim differenceInSeconds As Long = DateDiff(DateInterval.Second, oldTime, newTime)
        Dim spanFromSeconds As TimeSpan = New TimeSpan(0, 0, CInt(differenceInSeconds))


        '****************************
        Dim longString As String
        longString = _
            "This is the first line of my string." & ControlChars.CrLf & _
            "This is the second line of my string." & ControlChars.CrLf & _
            "This is the third line of my string."

        '**********************************
        Dim withParts As String = "Books and Chapters and Pages"
        Dim withoutParts As String = Replace(withParts, "and ", "")

        '****************************
        'Security
        '*****************************
        Dim username As String = My.User.Name

        '*************************
        'hash code of password
        Dim sha1CryptoService As SHA1CryptoServiceProvider = New SHA1CryptoServiceProvider()
        Dim byteValue() As Byte = Encoding.UTF8.GetBytes("passwordString")
        Dim hashValue() As Byte = sha1CryptoService.ComputeHash(byteValue)


        '*************************
        Dim randomNumGen As RandomNumberGenerator = RNGCryptoServiceProvider.Create()
        Dim randomBytes(8) As Byte

        randomNumGen.GetBytes(randomBytes)

        '******************************
        Process.Start("about:blank")

        '****************************
        My.Application.Log.WriteEntry("Action complete.")

        '*****************************
        AppActivate("Untitled - Notepad")

        '******************************
        'If My.Application.IsNetworkDeployed Then

        '    currentAppVersion = My.Application.Deployment.CurrentVersion
        '    lastUpdateDate = My.Application.Deployment.TimeOfLastUpdateCheck

        'End If

        ''****************************
        'Dim cmd As New SqlCommand
        'cmd.CommandType = CommandType.Text
        'cmd.CommandText = "SELECT CustomerID, CompanyName FROM Customers WHERE CompanyName LIKE @companyName"
        'cmd.Connection = conn
        '' Create a SqlParameter for each parameter in the stored procedure.
        'Dim companyNameParam As New SqlParameter("@companyName", "a%")
        'cmd.Parameters.Add(companyNameParam)


        '**************************
        'Dim newRow As NorthwindDataSet.CustomersRow = Me.NorthwindDataSet.Customers.NewRow()
        'newRow.CustomerID = "A124"
        'newRow.CompanyName = "Acme"
        'Me.NorthwindDataSet.Customers.Rows.Add(newRow)

        '**********************************
        For Each drive As DriveInfo In My.Computer.FileSystem.Drives

        Next

        '**********************
        My.Computer.FileSystem.CreateDirectory("C:\NewDirectory")

        '************************************
        My.Computer.FileSystem.DeleteFile("C:\Test.txt", FileIO.UIOption.AllDialogs, FileIO.RecycleOption.SendToRecycleBin)

        '*************************
        Dim fileExists As Boolean
        fileExists = My.Computer.FileSystem.FileExists("C:\Test.txt")

        '************************
        My.Computer.FileSystem.RenameDirectory("C:\OldDirectory", "NewDirectory")

        '************************
        Dim fileData As FileInfo = My.Computer.FileSystem.GetFileInfo("C:\Test.txt")

        '**********************
        My.Computer.FileSystem.MoveFile("C:\OldDirectory\File.txt", "c:\NewDirectory\File.txt")

        '*************************
        'search text in file
        My.Computer.FileSystem.FindInFiles("c:\mydirector\file.txt", "mambo", True, FileIO.SearchOption.SearchAllSubDirectories = 3)

        '*****************************8
        Dim fileContents As String
        fileContents = My.Computer.FileSystem.ReadAllText("C:\Test.txt")

        '*******************************
        Dim files As ReadOnlyCollection(Of String)
        files = My.Computer.FileSystem.FindInFiles("C:\", "Text To Search For", True, FileIO.SearchOption.SearchAllSubDirectories, "*.txt")

        '*******************************
        Dim futureValue As Double = 0
        Dim payment As Double
        payment = Pmt(0.05 / 12, 36, -1000, futureValue, DueDate.EndOfPeriod)

        '*******************************
        ' frmTransparentForm.Opacity = 0.83

        '**********************
        My.Computer.Audio.Play("ringout.wav", AudioPlayMode.WaitToComplete)

        My.Computer.Audio.Play("SoundFile.wav", AudioPlayMode.BackgroundLoop)

        '*************************
        My.Application.ChangeCulture("en-us")
        My.Application.ChangeUICulture("en-us")




    End Sub

    Private Sub CheckInternet_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub

    Private Sub CheckInternet_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class