Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.ComponentModel
Imports System.Management
Imports System.Configuration
Imports System.Security.AccessControl
Imports System.Reflection 'for browse network folders
Imports System.Runtime.Remoting.Contexts
Imports System.IO
Imports System.Threading

Module connectionsModule

    Public con As New OleDbConnection(GetConString(""))
    Public ACCDB As Boolean = True
    Public SQLDB As Boolean = False
    Public SQLCon As SqlConnection = Nothing

    ''' <summary>
    ''' Gets the Application's ConnectionString stored in the App.Config file
    ''' </summary>
    ''' <param name="conName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetConString(Optional ByVal conName As String = "") As String
        'Declare a string to hold the connection string
        Dim sReturn As New String("")
        'Check to see if they provided a connection string name
        If Not String.IsNullOrEmpty(conName) Then
            'Retrieve the connection string from the app.config
            sReturn = ConfigurationManager.ConnectionStrings(conName).ConnectionString
        Else
            'Since they didnt provide the name of the connection string just grab the default from app.config
            sReturn = ConfigurationManager.ConnectionStrings( _
                My.Application.Info.AssemblyName & ".My.MySettings.mainConString").ConnectionString
        End If
        'Return the connection string to the calling method
        Return sReturn

    End Function

    ''' <summary>
    ''' Encrypts or Decrypts ConnectionStrings
    ''' </summary>
    ''' <param name="encrypt">True = Encrypt; False = Decrypt</param>
    ''' <remarks></remarks>
    Public Sub EncryptConString(ByVal fName As String, ByVal encrypt As Boolean)

        'Dim strProvider As String = "RSAProtectedConfigurationProvider"
        'Dim strProvider As String = "DataProtectionConfigurationProvider"
        Dim strProvider As String = "DPAPIProtection"

        Try
            ' Open the configuration file and retrieve 
            ' the connectionStrings section.
            Dim config As Configuration = ConfigurationManager.OpenExeConfiguration(fName)

            Dim section As ConnectionStringsSection = DirectCast(config.GetSection("connectionStrings"), ConnectionStringsSection)

            If encrypt = True Then
                If Not section.SectionInformation.IsProtected Then
                    ' Encrypt the section.
                    section.SectionInformation.ProtectSection(strProvider)
                End If
            Else
                If section.SectionInformation.IsProtected Then
                    ' Remove encryption.
                    section.SectionInformation.UnprotectSection()
                End If
            End If
            ' Save the current configuration.
            section.SectionInformation.ForceSave = True
            config.Save()

            'Console.WriteLine("Protected={0}", section.SectionInformation.IsProtected)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Console.WriteLine(ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Checks if database exists in location; starts ServerConfiguration
    ''' </summary>
    ''' <param name="isLoad">True if called from MDILoad; False if called by user</param>
    ''' <remarks></remarks>
    Public Sub ConfigureServer(ByVal isLoad As Boolean, Optional ByVal AllowImport As Boolean = True)
        '
        'possible scenarios:
        '
        '1. Database is missing from the set location
        '   a. Start the server configruation to reset
        '   b. Exit application for user to restore the missing database
        '2. Server = "" this is at fresh installation
        '   a. User supplies single installation
        '       dont change current locations
        '       save current path
        '   b. User supplies multiple installation, this is server
        '       i.  User maintains default folder
        '           dont change locations
        '           share this folder
        '           create permissions to folder
        '           save current path
        '       ii. User changes newDataFile
        '           change location
        '           if folder is new create it
        '           copy database to new folder
        '           share this folder
        '           create permissions to folder
        '           save current path
        '   c. User supplies multiple, this is not server
        '       check network
        '       check if dbase exists in supplied folder
        '       save new path
        '       ? delete local database

        'create a registry value if it didnt exist
        'If regKey.GetValue(regLoc, Nothing) Is Nothing Then regKey.CreateSubKey(regLoc)
        'regKey = regKey.OpenSubKey(regLoc, True)

        Dim path As String = ""
        Dim firstRun As Boolean = False
        'MsgBox(Directory.GetParent(Application.ExecutablePath).ToString() & "\AppData\Path.txt")
        ' MsgBox(GetAppDataDirectory() & "\Path.txt")

        If File.Exists(Directory.GetParent(Application.ExecutablePath).ToString() & "\AppData\Path.txt") Then
            ' MsgBox("first")
            firstRun = True
            My.Settings.Reset()
            My.Settings.Reload()
            My.Settings.instalDate = Now()
            'save to registry
            ' regKey.SetValue("instalDate", Now())
            'Dim pathtext() As String = _
            '    File.ReadAllText(Directory.GetParent(Application.ExecutablePath).ToString() & "\AppData\Path.txt").Split(vbCr)
            My.Settings.dataPath = Directory.GetParent(Application.ExecutablePath).ToString() & "\AppData\Property.accdb"
            'save to registry
            ' regKey.SetValue("dataPath", Directory.GetParent(Application.ExecutablePath).ToString() & "\AppData\Property.accdb")
            'My.Settings.dataPath = GetAppDataDirectory() & "\Property.accdb"
            File.Delete(Directory.GetParent(Application.ExecutablePath).ToString() & "\AppData\Path.txt")
            'File.Delete(GetAppDataDirectory() & "\Path.txt")
        End If

        If Not firstRun AndAlso isLoad Then 'had been set; called by Load; check if database exists

            If My.Settings.dataPath <> "" AndAlso My.Settings.dataPath.Contains("\") Then
                'If regKey.GetValue("dataPath") <> "" AndAlso regKey.GetValue("dataPath").Contains("\") Then

                If Not File.Exists(My.Settings.dataPath) Then 'missing database; reset
                    'If Not File.Exists(regKey.GetValue("dataPath")) Then 'missing database; reset
                    path = My.Settings.dataPath.Substring(0, My.Settings.dataPath.LastIndexOf("\"))
                    'path = regKey.GetValue("dataPath").Substring(0, regKey.GetValue("dataPath").LastIndexOf("\"))
                    Dim result As DialogResult = _
                        MessageBox.Show("The datasource for " & Application.ProductName & " is missing from the set location: " _
                                        & vbCr & path & vbCr & vbCr & _
                                        "If it has been deleted please restore it to the set location" & vbCr & _
                                        "If it has been moved then please change your settings using the Server Configuration" & _
                                        "to point to the new location" & vbCr & vbCr & _
                                        "Click OK to start Server Configuration" & vbCr & _
                                        "Click Cancel to exit " & Application.ProductName & " restore the datasource to " & path & _
                                        vbCr & vbCr & _
                                        "If this error persists then you will need to reinstal " & Application.ProductName, _
                                        Application.ProductName & "'s DataSource is missing", MessageBoxButtons.OKCancel, _
                                        MessageBoxIcon.Warning)
                    If result <> DialogResult.OK Then

                        Application.Exit()
                        Exit Sub

                    End If

                Else 'called by load; database exists, exit
                    Exit Sub
                End If

            End If

        End If


        'called by user

        'If Not AllowImport AndAlso Not isLoad Then
        '    MessageBox.Show("Sorry, you do not have permission to change your server settings" & vbCr & _
        '           "Please ask your administrator to make these changes for you", "Server Configuration Access", _
        '           MessageBoxButtons.OK, MessageBoxIcon.Hand)
        '    Exit Sub
        'End If

        'User has permission, start configuration
        '
        Try
            '
            'Dim newDataFile As String = ""
            ' Dim appData As String = "" 'includes the database name and extension
            'ecrypt the config file before rewrite
            ' Call EncryptConfigFile(True)

            'If Not msCheckLogin.StartedAsAdmin() Then
            '    MsgBox("Sorry, you need to log in as admin to perform server configuration", MsgBoxStyle.OkOnly, "No privileges")
            '    Exit Sub
            'End If

            Dim frm As New SetServerForm

            If frm.ShowDialog() = DialogResult.OK Then
                '
                path = frm.pathTextBox.Text
                '
                '#1 Start single installation
                '
                If frm.OneRadioButton.Checked = True Then 'use the default installation; don't share folder

                    Call ChangeConnectionString(path, 1) 'Single computer

                    Exit Sub
                    '
                    '#2a Start this is server computer
                    '
                ElseIf frm.SeveralRadioButton.Checked AndAlso frm.NoRadioButton.Checked Then
                    '
                    '#2aiiB Start this is NOT server
                    '
                    If CheckNetwork() Then
                        '
                        'rewrite the new path into the config file
                        Call ChangeConnectionString(path, 2) 'Multiple, Not Server
                        '
                        'checknetwork code will handle the else situation

                    Else

                        If My.Settings.dataPath = "" Then My.Settings.dataPath = Application.StartupPath & "\AppData"

                    End If

                ElseIf frm.SeveralRadioButton.Checked AndAlso frm.YesRadioButton.Checked Then
                    '
                    '#2ai Start this is server, database in a network location
                    '
                    'share the folder with the database
                    If Not Directory.Exists(frm.pathTextBox.Text) Then Directory.CreateDirectory(frm.pathTextBox.Text)
                    Call ShareFolderCreatePermissions(frm.pathTextBox.Text)
                    Call ChangeConnectionString(path, 3) 'Multiple, Server
                    '
                    '#2aiiA End this is server, folder selected different from default install location
                    '
                Else 'user cancelled setserverform

                    MsgBox("To restart the server configuration, Go to Company Menu > Company Info > Set Server... ", _
                           MsgBoxStyle.OkOnly, "Missing Resources Folder")

                End If

            Else

                'default to one computer, current AppData path
                If firstRun Then
                    'MsgBox("isfirst cancelled")
                    My.Settings.dataPath = Application.StartupPath() & "\AppData"
                    My.Settings.Save()
                    'AppPath = My.Settings.dataPath
                    'ChangeConnectionString(GetAppDataDirectory, 1)
                End If

            End If
            '
        Catch ex As Exception
            MessageBox.Show(ex.ToString(), "Server Configuration Error")
        End Try

    End Sub

    Public Sub ChangeConnectionString(ByVal path As String, ByVal comp As Integer)

        Dim oldCon As String = GetConnectionStringByName( _
            My.Application.Info.AssemblyName & ".My.MySettings.MainConString").ToString()

        Dim starts As Integer = oldCon.IndexOf("Data Source") + 11
        Dim ends As Integer = oldCon.IndexOf(".accdb") + 6

        Dim oldDataFile As String = oldCon.Substring(starts, ends - starts).Replace("=", "").Trim

        Dim db As String = oldDataFile.Substring(oldDataFile.LastIndexOf("\") + 1)
        Dim newCon As String = oldCon.Replace(oldDataFile, path & "\" & db)
        Dim newDataFile As String = path & "\" & db

        'Read source text file
        Dim FileContents As Object = Nothing
        Dim dFileContents As Object = Nothing

        'decrypt the config file before rewrite
        Call EncryptConString(Application.ExecutablePath, False)

        FileContents = File.ReadAllText(Application.ExecutablePath & ".config")
        Thread.Sleep(50)

        'ecrypt back the config file the config file before rewrite
        Call EncryptConString(Application.ExecutablePath, True)

        Dim f As New FileInfo(oldDataFile.Replace("|DataDirectory|\", "")) 'Replace if exists
        If oldDataFile <> newDataFile Then

            'create new content for the new config file
            dFileContents = Replace(FileContents, oldDataFile, newDataFile, 1, 1, 1)
            'MsgBox(oldDataFile & vbCr & newDataFile)
            Thread.Sleep(50)

            'warn if anyone is connected to the database
            If comp = 3 Then 'Server
                MessageBox.Show("This procedure will move " & Application.ProductName & "'s resources" & vbCr & vbCr & _
                                "Please ensure that no other user is currently running " & Application.ProductName & _
                                " before proceeding", "Close Data Access Points", MessageBoxButtons.OK, _
                                MessageBoxIcon.Exclamation)

            End If

            If File.Exists(newDataFile) Then
                If comp = 3 Then 'Server
                    'check if the new location already has the database
                    Dim result As DialogResult = _
                      MessageBox.Show("Due to the change in location of the 'Shared Resources' folder, " & _
                                      "some files need to be moved to this new location: " & vbCr & _
                                      newDataFile & vbCr & _
                                      "However, the new location already has files with names similar to these" & vbCr & vbCr & _
                                      "Would you like to overwrite existing files in this new location?" & vbCr & vbCr & _
                                      "Click Yes to overwrite existing files in the new location" & vbCr & _
                                      "Click No to use the existing resources in the new location" & vbCr & _
                                      "Click Cancel to abort the server configuration procedure", _
                                      "Replace existing resources", MessageBoxButtons.YesNoCancel, _
                                      MessageBoxIcon.Question)

                    'if yes, replace; if No do not copy; if cancel abort the change
                    If result = DialogResult.Yes Then
                        'copy the database to the server folder
                        f.CopyTo(newDataFile, True)
                        'delay the copy procedure based on the size of the file
                        Thread.Sleep(f.Length / 10000) 'wait for copy process to complete
                        'set the old copy for trashing
                        'If trashCan = "" Then trashCan = oldDataFile Else trashCan &= "|" & oldDataFile

                    ElseIf result = DialogResult.Cancel Then
                        MainMDI.StatusLabel.Text = "Change of resources folder aborted"
                        Exit Sub
                    End If
                End If 'isServer

            Else 'file doesnot exists

                If comp = 3 Then 'server

                    'copy the database to the server folder
                    f.CopyTo(newDataFile, True)
                    'delay the copy procedure based on the size of the file
                    Thread.Sleep(f.Length / 10000) 'wait for copy process to complete
                    'set the old copy for trashing
                    ' If trashCan = "" Then trashCan = oldDataFile Else trashCan &= "|" & oldDataFile

                ElseIf comp = 1 Or comp = 2 Then 'not server

                    MessageBox.Show("The location you have chosen " & path & " does not contain the applications database" & vbCr & _
                                    "Please check that this is the valid location set by the network administrator" & vbCr & vbCr & _
                                    "If you have not yet installed " & Application.ProductName & _
                                    " on the server computer then please install it there first before installing on this (client) computer, or copy the database to this new location and try running this configuration again." & vbCr & vbCr & _
                                        "Terminating server configuration procedure", "Missing Server File", MessageBoxButtons.OK, MessageBoxIcon.Stop)

                    'set the path to the default if first
                    If My.Settings.dataPath = "" Then My.Settings.dataPath = Application.StartupPath & "\AppData"
                    Exit Sub
                End If

            End If 'file exists

            'create a new config file
            File.AppendAllText(Application.ExecutablePath & ".config.config", dFileContents)
            Thread.Sleep(50)

            'ecrypt the new config file 
            Call EncryptConString(Application.ExecutablePath & ".config", True)

            'Reset isServerSet  
            My.Settings.dataPath = newDataFile
            f = New FileInfo(newDataFile)
            My.Settings.Save()

            Call ResetAppServer()
            Application.Exit()

        Else

            'Reset isServerSet  
            My.Settings.dataPath = newDataFile
            f = New FileInfo(newDataFile)
            My.Settings.Save()

        End If

    End Sub
    Private WithEvents myProcess As New Process()

    Private Sub ResetAppServer()

        Try
            With myProcess
                .StartInfo.WorkingDirectory = Application.StartupPath
                .StartInfo.FileName = Application.StartupPath & "\msSetServer.exe"
                '.StartInfo.Arguments = Application.ExecutablePath & ".config"
                .StartInfo.CreateNoWindow = True
                '.EnableRaisingEvents = True
                '.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal
                .StartInfo.WindowStyle = ProcessWindowStyle.Hidden
            End With

            myProcess.Start()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Public Function CheckNetwork() As Boolean

        Dim isNet As Boolean = False

        If Not My.Computer.Network.IsAvailable Then
            Dim result As DialogResult = _
                MessageBox.Show("Sorry, there is no network connection to other computers" & vbCr & vbCr & _
                             "Please check your wireless or LAN points and try the configuration again", "Network Error", _
                             MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Information)
            If result = Windows.Forms.DialogResult.Retry Then
                Call CheckNetwork()
            ElseIf result = Windows.Forms.DialogResult.Abort Then
                Call noPath()
            Else
                Call ManualPath()
            End If

        Else
            isNet = True
        End If

        Return isNet

    End Function

    Public Sub noPath()

        MessageBox.Show("You did not select the database path" & vbCr & vbCr & _
                 "This computer will only be able to run the local version of msPayroll Manager" & _
                 "Changes made in this computer or will not be visible to other computers." & vbCr & _
                 "Changes made in other computers will not be visible to this computer", _
                 "Configuration Aborted", MessageBoxButtons.OK)

    End Sub

    Public Sub ManualPath()

        MessageBox.Show("You did not select the database path" & vbCr & vbCr & _
                 "If you have the path, you can type or paste in the textbox provided" & vbCr & vbCr & _
                 "This procedure should only be done by network administrators if you know the path or intend to create it after this configuration procedure", _
                 "Configuration Cancelled", MessageBoxButtons.OK)

    End Sub

    Public Sub ShareFolderCreatePermissions(ByVal localPath As String, Optional ByVal myComp As String = "")

        'create the folder if it doesnt already exist
        'If Not Directory.Exists(localPath) Then Directory.CreateDirectory(localPath)

        'Create a list that will hold our permissions
        Dim PermissionsList As New List(Of SharePermissionEntry)

        'Create a new permission entry for the Everyone group and specify that we want to allow them Read access
        Dim PermEveryone As New SharePermissionEntry(String.Empty, _
                                                     "Everyone", _
                                                     SharedFolder.SharePermissions.FullControl, _
                                                     True)

        'Create a new permission entry for the currently logged on user and specify that we want to allow them Full Control
        Dim PermUser As New SharePermissionEntry(Environment.UserDomainName, _
                                                 Environment.UserName, _
                                                 SharedFolder.SharePermissions.FullControl, _
                                                 True)

        'Add the two entries declared above to our list
        PermissionsList.Add(PermUser)
        PermissionsList.Add(PermEveryone)

        'Share the folder as "Test Share" and pass in the desired permissions list
        Dim Result As SharedFolder.NET_API_STATUS = _
        SharedFolder.ShareExistingFolder(localPath, _
                                        Application.ProductName & " SharedResources", _
                                         localPath, _
                                         PermissionsList, _
                                         myComp)


        'Show the result
        If Result = SharedFolder.NET_API_STATUS.NERR_Success Then
            MessageBox.Show("Share and permissions successfully created")
        Else
            MessageBox.Show("Share was not created due to the following error: " & vbCr & Result.ToString)
        End If

    End Sub

    Public Sub GetConnectionStrings()

        Dim settings As ConnectionStringSettingsCollection = ConfigurationManager.ConnectionStrings

        If Not settings Is Nothing Then
            For Each cs As ConnectionStringSettings In settings
                MessageBox.Show(cs.Name & vbCr & cs.ProviderName & vbCr & cs.ConnectionString)
                Console.WriteLine(cs.Name)
                Console.WriteLine(cs.ProviderName)
                Console.WriteLine(cs.ConnectionString)
            Next
        End If

    End Sub

    ''' <summary>
    ''' Retrieves a connection string by name; Returns Nothing if the name is not found
    ''' </summary>
    ''' <param name="name">ConnectionString Name; case sensitive</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetConnectionStringByName(ByVal name As String) As String

        ' Assume failure
        Dim returnValue As String = Nothing

        ' Look for the name in the connectionStrings section.
        Dim settings As ConnectionStringSettings = ConfigurationManager.ConnectionStrings(name)

        ' If found, return the connection string.
        If Not settings Is Nothing Then
            returnValue = settings.ConnectionString
        End If

        Return returnValue

    End Function

    ''' <summary>
    ''' Retrieve a connection string by specifying the providerName
    ''' Assumes one connection string per provider in the config file
    ''' </summary>
    ''' <param name="providerName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetConnectionStringByProvider(ByVal providerName As String) As String

        'Return Nothing on failure.
        Dim returnValue As String = Nothing

        ' Get the collection of connection strings.
        Dim settings As ConnectionStringSettingsCollection = ConfigurationManager.ConnectionStrings

        ' Walk through the collection and return the first 
        ' connection string matching the providerName.
        If Not settings Is Nothing Then
            For Each cs As ConnectionStringSettings In settings
                If cs.ProviderName = providerName Then
                    returnValue = cs.ConnectionString
                    Exit For
                End If
            Next
        End If

        Return returnValue
    End Function

    Public Sub ResetDatabase()

        Dim rsts As DialogResult = _
    MessageBox.Show("Would you like to reset the Shared Resources Folder?" & vbCr & vbCr & _
                 "Click Yes to continue" & vbCr & _
                 "Click No to close " & My.Application.Info.ProductName & vbCr & vbCr & _
                 "Note: Reset procedure should only be carried out by Network Administrator or an expert", _
                 "Reset Shared Resources Folder", _
                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If rsts = DialogResult.Yes Then
            'add procedure here to force user to login as admin, again
            'My.Settings.isServerSet = False
            'My.Settings.Save()
            Call ConfigureServer(False)

        End If

    End Sub

    Public Function GetAppDataDirectory() As String

        Dim companyName As String = Application.CompanyName ' "SomeCompany"
        Dim productName As String = Application.ProductName ' "Awesome Product"
        Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
        ' Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)

        Dim fullPath As String = IO.Path.Combine(appData, companyName)
        fullPath = IO.Path.Combine(fullPath, productName)

        Return fullPath

    End Function

End Module
