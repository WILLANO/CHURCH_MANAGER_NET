Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Configuration
Imports System.Configuration.Install
Imports System.IO

Namespace msPayroll

    <RunInstaller(True)> _
    Partial Public Class InstallerClass
        Inherits Installer

        ''' <summary>
        ''' The main entry point for the application.
        ''' </summary>
        <STAThread()> _
        Private Shared Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.Run(New MainMDI())
        End Sub

        Public Overrides Sub Install(ByVal stateSaver As System.Collections.IDictionary)

            MyBase.Install(stateSaver)
            '
            'My.Settings.dataPath = ""
            ' My.Settings.Save()
            ' MsgBox(My.Settings.dataPath)
            '
            'Message Section
            '
            'get the user message input
            'Dim myInput As String = Me.Context.Parameters.Item("Path")
            'Dim isLAN As Boolean = Me.Context.Parameters.Item("Lan")

            'If myInput Is Nothing Then
            ' myInput = "There was no path specified"
            ' End If

            'Call SetSharedFolder(isLAN)

            ' newLocation = myInput

            'MsgBox(newLocation & vbCr & isLAN.ToString())
            '
            'Encryption Section
            '
            'get Protected Configuration Provider name from custom action parameter
            Dim provName As String = Me.Context.Parameters("provName")

            ' get the exe path from the default context parameters
            Dim exeFilePath As String = Me.Context.Parameters("assemblypath")

            'Call CreatePermission(Context.Parameters("target").ToString())
            'encrypt the configuration section
            ProtectSection(provName, exeFilePath)
            'MsgBox("install complete")

            stateSaver.Add("TargetDir", Context.Parameters("target").ToString())

            Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
            stateSaver.Add("instDir", appData)

        End Sub

        Public Overrides Sub Commit(ByVal savedState As System.Collections.IDictionary)

            MyBase.Commit(savedState)

            Dim sw As New StreamWriter(savedState("TargetDir").ToString() & "AppData\Data.txt", False)
            ' Dim sw As New StreamWriter(Me.Context.Parameters("target").ToString() & "\Data.txt", False)

            sw.WriteLine("savedState count : " & savedState.Count.ToString())
            sw.WriteLine("savedState keys : " & savedState.Keys.Count.ToString())
            sw.WriteLine("savedState values : " & savedState.Values.Count.ToString())

            For Each k As String In savedState.Keys
                sw.WriteLine("savedState key[" & k & "]= " & savedState(k).ToString())
            Next

            writeContext(sw)

            sw.Flush()
            sw.Close()

            'MsgBox(savedState("TargetDir").ToString())
            Dim sp As New StreamWriter(savedState("TargetDir").ToString() & "\AppData\Path.txt", False)
            'Dim sp As New StreamWriter(GetAppDataDirectory() & "\AppData\Path.txt", False)
            Dim dataPath As String = savedState("TargetDir").ToString()
            dataPath = dataPath.Substring(0, dataPath.Length - 1)
            sp.WriteLine(dataPath, False)
            'writeContext(sp)
            sp.Flush()
            sp.Close()

            'MsgBox(savedState("TargetDir").ToString())
            'Call CreatePermission(savedState("TargetDir").ToString().ToString())

            'let's launch the application 
            Process.Start(Me.Context.Parameters("assemblypath"))
            'MsgBox(savedState("TargetDir").ToString())
            ' My.Settings.dataPath = savedState("TargetDir").ToString()

        End Sub

        Public Overrides Sub Rollback(ByVal savedState As System.Collections.IDictionary)
            MyBase.Rollback(savedState)
        End Sub

        Public Overrides Sub Uninstall(ByVal savedState As System.Collections.IDictionary)
            MyBase.Uninstall(savedState)

            Dim _TargetDir As String

            _TargetDir = savedState("TargetDir").ToString()

            If File.Exists(_TargetDir & "DB.log") = True Then
                File.Delete(_TargetDir & "DB.log")
            End If
            If File.Exists(_TargetDir & "DB_Settings.log") = True Then
                File.Delete(_TargetDir & "DB_Settings.log")
            End If
            If File.Exists(_TargetDir & "DB.config") = True Then
                File.Delete(_TargetDir & "DB.config")
            End If

        End Sub

        Private Sub ProtectSection(ByVal provName As String, ByVal exeFilePath As String)

            Dim config As Configuration = Nothing
            Dim section As ConfigurationSection = Nothing
            Dim sectionName As String = ""

            config = ConfigurationManager.OpenExeConfiguration(exeFilePath)

            'encrypt a named section
            'sectionName = Me.Context.Parameters("passSection") 'in the Custom Action
            'section = config.GetSection(sectionName)
            'If Not section.SectionInformation.IsProtected Then
            '    'Protecting the specified section with the specified provider
            '    section.SectionInformation.ProtectSection(provName)
            'End If
            'section.SectionInformation.ForceSave = True

            'encrypt connectionString section 
            sectionName = Me.Context.Parameters("conSection") 'in the Custom Action
            section = config.GetSection(sectionName)

            If Not section.SectionInformation.IsProtected Then
                'Protecting the specified section with the specified provider
                section.SectionInformation.ProtectSection(provName)
            End If
            section.SectionInformation.ForceSave = True

            config.Save(ConfigurationSaveMode.Modified)

        End Sub

        Private Sub CreatePermission(ByVal localPath As String)

            'MsgBox("permission")

            'Create a list that will hold our permissions
            Dim PermissionsList As New List(Of SharePermissionEntry)

            'Create a new permission entry for the currently logged on user and specify that we want to allow them Full Control
            Dim PermUser As New SharePermissionEntry(Environment.UserDomainName, _
                                                     Environment.UserName, _
                                                     SharedFolder.SharePermissions.FullControl, _
                                                     True)

            'Add the two entries declared above to our list
            PermissionsList.Add(PermUser)

            'Share the folder as "Test Share" and pass in the desired permissions list
            Dim Result As SharedFolder.NET_API_STATUS = _
            SharedFolder.ShareExistingFolder(localPath, _
                                            Application.ProductName & " SharedResources", _
                                             localPath, _
                                             PermissionsList)

            ''Show the result
            'If Result = SharedFolder.NET_API_STATUS.NERR_Success Then
            '    MessageBox.Show("Share and permissions successfully created")
            'Else
            '    MessageBox.Show("Share was not created due to the following error: " & vbCr & Result.ToString)
            'End If

        End Sub

        Private Sub writeContext(ByVal wrkSW As StreamWriter)

            wrkSW.WriteLine("Context Parameters")
            wrkSW.WriteLine("Count : " & Context.Parameters.Count.ToString())
            wrkSW.WriteLine("Keys : " & Context.Parameters.Keys.Count.ToString())
            wrkSW.WriteLine("Values : " & Context.Parameters.Values.Count.ToString())

            For Each k As String In Context.Parameters.Keys
                wrkSW.WriteLine("ContextKey [" & k & "]=" & Context.Parameters(k).ToString())
            Next

        End Sub

    End Class

End Namespace