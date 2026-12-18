Imports System.Text
Imports System.Management
Imports System.Net.NetworkInformation
Imports System.Threading

Module Activation

    Public isDebug As Boolean = False
    Public WebAddress As String = "http://www.MamboSoftware.com/" 'localhost web address is assigned by GetWebAddress
    Public AgentSite As String = "Agents/vbfindagent.php"
    Public RegisterSite As String = "Register/vbregister.php"
    Public BuySite As String = "Register/vbpaysite.php"
    Public UpdateSite As String = "Updates/" & My.Application.Info.AssemblyName
    Public ActivationSite As String = "Register/vbcheckvalidity.php"
    Public ErrorSite As String = "Support/vberrorlog.php"
    '
    Public isValid As Boolean = False
    Public isTrial As Boolean = True
    Public isVendor As Boolean = False
    Public isReg As Boolean = False
    Public isPaid As Boolean = False
    Public isActive As Boolean = False
    Public instalDate As Date

    Dim myCompanyID As Integer = 1

    Public Function GetWebAddress() As String

        If isDebug Then WebAddress = "http://localhost/myWebs/MamboSoftware/"

        Return WebAddress

    End Function

#Region "WebRegVariables"

    Public sell As String = ""
    Public instalDrive As String ' user should select drive at the start of installation
    Public HDDSNo As String = ""
    Public license As String = ""

    Dim SNo As String = ""
    Dim passd As Boolean = False
    Dim dPassd As Date = #1/1/2010#
    Dim regd As Boolean = False
    Dim dRegd As Date = #1/1/2010#
    Dim activ As Boolean = False
    Dim dActiv As Date = #1/1/2010#
    Dim macNu As String = ""
    Dim noma As Integer = 0
    Dim OSNam As String = ""
    Dim OSVr As String = ""
    Dim cMan As String = ""
    Dim cMod As String = ""
    Dim sysTyp As String = ""
    Dim cpuIDNo As String = ""
    Dim cpuNam As String = ""
    Dim cpuVr As String = ""
    Dim cpuMan As String = ""
    Dim PriMachine As Boolean
    Dim PriMac As String = ""
    Dim mother As String = ""
    Dim bios As String = ""
    Dim hddspa As String = ""
    Dim totSpace As String = ""

    Dim FirstName As String = ""
    Dim Surname As String = ""
    Dim coName As String = ""
    Dim PO As String = ""
    Dim PC As String = ""
    Dim st As String = ""
    Dim bld As String = ""
    Dim town As String = ""
    Dim ctry As String = ""
    Dim fax As String = ""
    Dim tel As String = ""
    Dim mob As String = ""
    Dim em As String = ""
    Dim web As String = ""
    Dim speed As String = ""

    Public soft As String = ""
    Public ser As String = ""
    Public curr As String = ""
    Public ver As String = ""
    Public terms As String = ""
    Public nos As String = ""
    Public amt As Double = 0
    Public due As Double = 0
    Public meth As String = ""
    Public trID As String = ""
    Public code As String = ""
    Public payID As Integer

#End Region

#Region "CPU Info"

    'add .NET Reference: System.Management
    Private objOS As Management.ManagementObjectSearcher
    Private objCS As Management.ManagementObjectSearcher
    Private objMgmt As Management.ManagementObject
    Private objMO As Management.ManagementObject
    Private objMOS As Management.ManagementObjectSearcher
    Private objMOC As Management.ManagementObjectCollection

    '    class Win32_LogicalDisk : CIM_LogicalDisk
    '{
    '  uint16   Access;
    '  uint16   Availability;
    '  uint64   BlockSize;
    '  string   Caption;
    '  boolean  Compressed;
    '  uint32   ConfigManagerErrorCode;
    '  boolean  ConfigManagerUserConfig;
    '  string   CreationClassName;
    '  string   Description;
    '  string   DeviceID;
    '  uint32   DriveType;
    '  boolean  ErrorCleared;
    '  string   ErrorDescription;
    '  string   ErrorMethodology;
    '  string   FileSystem;
    '  uint64   FreeSpace;
    '  datetime InstallDate;
    '  uint32   LastErrorCode;
    '  uint32   MaximumComponentLength;
    '  uint32   MediaType;
    '  string   Name;
    '  uint64   NumberOfBlocks;
    '  string   PNPDeviceID;
    '  uint16   PowerManagementCapabilities[];
    '  boolean  PowerManagementSupported;
    '  string   ProviderName;
    '  string   Purpose;
    '  boolean  QuotasDisabled;
    '  boolean  QuotasIncomplete;
    '  boolean  QuotasRebuilding;
    '  uint64   Size;
    '  string   Status;
    '  uint16   StatusInfo;
    '  boolean  SupportsDiskQuotas;
    '  boolean  SupportsFileBasedCompression;
    '  string   SystemCreationClassName;
    '  string   SystemName;
    '  boolean  VolumeDirty;
    '  string   VolumeName;
    '  string   VolumeSerialNumber;
    '};

    '####

    '    class Win32_Processor : CIM_Processor
    '{
    '  uint16   AddressWidth;
    '  uint16   Architecture;
    '  uint16   Availability;
    '  string   Caption;
    '  uint32   ConfigManagerErrorCode;
    '  boolean  ConfigManagerUserConfig;
    '  uint16   CpuStatus;
    '  string   CreationClassName;
    '  uint32   CurrentClockSpeed;
    '  uint16   CurrentVoltage;
    '  uint16   DataWidth;
    '  string   Description;
    '  string   DeviceID;
    '  boolean  ErrorCleared;
    '  string   ErrorDescription;
    '  uint32   ExtClock;
    '  uint16   Family;
    '  datetime InstallDate;
    '  uint32   L2CacheSize;
    '  uint32   L2CacheSpeed;
    '  uint32   L3CacheSize;
    '  uint32   L3CacheSpeed;
    '  uint32   LastErrorCode;
    '  uint16   Level;
    '  uint16   LoadPercentage;
    '  string   Manufacturer;
    '  uint32   MaxClockSpeed;
    '  string   Name;
    '  uint32   NumberOfCores;
    '  uint32   NumberOfLogicalProcessors;
    '  string   OtherFamilyDescription;
    '  string   PNPDeviceID;
    '  uint16   PowerManagementCapabilities[];
    '  boolean  PowerManagementSupported;
    '  string   ProcessorId;
    '  uint16   ProcessorType;
    '  uint16   Revision;
    '  string   Role;
    '  string   SocketDesignation;
    '  string   Status;
    '  uint16   StatusInfo;
    '  string   Stepping;
    '  string   SystemCreationClassName;
    '  string   SystemName;
    '  string   UniqueId;
    '  uint16   UpgradeMethod;
    '  string   Version;
    '  uint32   VoltageCaps;
    '};

    Public Sub CompInfo()


        objOS = New Management.ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem")
        objCS = New Management.ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem")
        objMOS = New Management.ManagementObjectSearcher("Select * From Win32_Processor")

        ''Additional code that may be usefull later

        'Dim list As New ArrayList()
        'Dim mos As New ManagementObjectSearcher()

        'mos.Query.QueryString = "Select * From Win32_Process"
        'list.AddRange(mos.Get())
        'mos.Query.QueryString = "Select * From Win32_Service"
        'list.AddRange(mos.Get())

        'For Each instance As ManagementObject In list
        '    ' Console.WriteLine(instance("Name"))
        '    ' MsgBox(instance("Name"))
        'Next

        ''Dispose object variables.
        'objMOS.Dispose()
        'objMOS = Nothing
        'objMO.Dispose()
        'objMO = Nothing

        For Each objMgmt In objOS.Get
            OSNam = objMgmt("name").ToString()
            OSVr = objMgmt("version").ToString()
        Next

        For Each objMgmt In objCS.Get
            cMan = objMgmt("manufacturer").ToString()
            cMod = objMgmt("model").ToString()
            sysTyp = objMgmt("systemtype").ToString
            'm_strTPM = objMgmt("totalphysicalmemory").ToString()
        Next

        objMOC = objMOS.Get

        For Each objMO In objMOC

            cpuIDNo = objMO("ProcessorID").ToString()
            speed = (objMO("CurrentClockSpeed") / 1000).ToString() & "MHz"
            cpuNam = objMO("Name").ToString()
            cpuVr = objMO("Version").ToString()
            cpuMan = objMO("Manufacturer").ToString()

        Next

        Dim mc As New Management.ManagementClass("Win32_NetworkAdapterConfiguration")
        'Get network adapters collection
        Dim moc As Management.ManagementObjectCollection = mc.GetInstances

        'Here we iterate over available network adapters, 
        'picking the first possible one
        For Each mo As Management.ManagementObject In moc
            If mo.Item("IPEnabled") Then
                macNu = mo.Item("MacAddress").ToString()
                Exit For
            End If
            'MsgBox(mo.Item("Value").ToString())
        Next

        'works for windows 7
        If macNu = "" Then
            objMOS = New ManagementObjectSearcher("Select * From Win32_NetworkAdapter")
            objMOC = objMOS.Get

            For Each objMO In objMOC
                'MessageBox.Show(objMO("MACAddress"))
                If objMO("MACAddress") <> "" Then
                    macNu = objMO("MACAddress").ToString()
                    Exit For
                End If
            Next
        End If

        'Dispose object variables.
        mc.Dispose()

        objMOS.Dispose()
        objMOS = Nothing

        objMO.Dispose()
        objMO = Nothing

        'MessageBox.Show(macNu & " " & cpuIDNo & " " & cpuNam & " " & cpuVr & " " & cpuMan & " " & OSNam & " " & OSVr & " " & cMan & " " & cMod & " " & sysTyp)

    End Sub

    Public Sub ValidCompany()

        Dim frm As New MainMDI
        frm.CompanyInfoTableAdapter.Fill(frm.MyDataSet.CompanyInfo)
        Dim myArray As Array = frm.MyDataSet.CompanyInfo.Select("CompanyID = " & MyCompanyID)

        If myArray.Length = 0 Then 'No users exists
            MyCompanyID = 1
        End If

    End Sub

    Function GetProcessorIdAndMacAddress() As String

        instalDrive = Application.StartupPath.Substring(0, 2) ' "C:"
        Dim List As ArrayList = Nothing
        Dim Msg As String = ""
        Dim Objects

        On Error Resume Next

        List = GetObject("winmgmts:{impersonationLevel=impersonate}").InstancesOf("Win32_BaseBoard")
        For Each Objects In List
            mother = Objects.SerialNumber
            Msg = Msg & "Motherboard Serial Number: " & mother & vbCrLf
        Next
        List = GetObject("winmgmts:{impersonationLevel=impersonate}").InstancesOf("Win32_Processor")
        For Each Objects In List
            Msg = Msg & "Processor Unique ID: " & Objects.UniqueID & vbCrLf
        Next
        List = GetObject("winmgmts:{impersonationLevel=impersonate}").InstancesOf("Win32_BIOS")
        For Each Objects In List
            bios = Objects.SerialNumber
            Msg = Msg & "BIOS Serial Number: " & bios & vbCrLf
        Next
        List = GetObject("winmgmts:{impersonationLevel=impersonate}").InstancesOf("Win32_LogicalDisk")
        For Each Objects In List
            If Objects.DeviceID = instalDrive Then
                HDDSNo = Objects.VolumeSerialNumber
                Dim DeviceID As String = Objects.DeviceID
                hddspa = (Objects.FreeSpace / 1048576).ToString() & "G"
                totSpace = Objects.TotalPhysicalMemory
                totSpace = Math.Round((My.Computer.Info.TotalPhysicalMemory / 1024), 2).ToString() & "G"
                hddspa = Math.Round((My.Computer.Info.AvailablePhysicalMemory / 1024), 2).ToString() & "G"
                Dim Provider As String = Objects.Manufacturer & " PrimaryOwner: " & Objects.PrimaryOwnerName
                Dim Desc As String = Objects.Description
                Msg = Msg & "Disk Serial Number: " & HDDSNo & " (" & DeviceID & ", " & Objects.VolumeName & ", " & Provider & ", " & hddspa & ")" & vbCrLf
                Exit For
            End If
        Next

        Return Msg

    End Function

    Public Function GetMac()

        Dim mc As New Management.ManagementClass("Win32_NetworkAdapterConfiguration")
        'Get network adapters collection
        Dim moc As Management.ManagementObjectCollection = mc.GetInstances

        'Here we iterate over available network adapters, picking the first possible one
        For Each mo As Management.ManagementObject In moc
            If mo.Item("IPEnabled") Then
                macNu = mo.Item("MacAddress").ToString()
                Exit For
            End If
            'MsgBox(mo.Item("Value").ToString())
        Next

        'works for windows 7
        If macNu = "" Then
            objMOS = New ManagementObjectSearcher("Select * From Win32_NetworkAdapter")
            objMOC = objMOS.Get

            For Each objMO In objMOC
                'MessageBox.Show(objMO("MACAddress"))
                If objMO("MACAddress") <> "" Then
                    macNu = objMO("MACAddress").ToString()
                    Exit For
                End If
            Next
        End If

        Return macNu

    End Function

#End Region

    Public Sub LoadValidation()

        'Dim frm As New Registration

        'check if isTrial
        'if isTrial then check if hasVendor
        'if isTrial and not hasVendor then provide Vendor
        'if isTrial and hasVendor then check if isReg; 
        'if isTrial and hasVendor and Not isReg Then register()
        'if isTrial and hasVendor and isReg then check if Trial period is exhausted
        'if isTrial and hasVendor and isReg and trialperiod exhausted, pop-up Buy Now
        '
        '(can't be not isTrial and not isReg)
        '
        'if not isTrial then check if isActive
        'if not isTrial and not isActive then pop up Buy Now
        'if not isTrial and isActive then check if isValid
        'if not isTrial and isActive and isValid then continue using
        'if not isTrial and isActive and isValid then change to isTrial, remind renewal

        'if isTrial and hasVendor then check if isReg; 
        MainMDI.UserRegistrationTableAdapter.Fill(MainMDI.myDataSet.UserRegistration)
        MainMDI.UserSellerTableAdapter.Fill(MainMDI.myDataSet.UserSeller)
        MainMDI.UserPaymentTableAdapter.Fill(MainMDI.myDataSet.UserPayment)
        'populate registration array
        'populate seller array if hasVendor is false
        'check if isTrial
        With My.Settings

            If Not .isValid Then

                If .isTrial Then

                    'if isTrial then check if hasVendor
                    If Not .isVendor Then
                        'Dim sellRow As MainDataSet.SellerRow
                        'Dim sellRows As Array = MainMDI.MyDataSet.UserSeller.Select
                        'If sellRows.Length > 0 Then
                        '    'isTrial and hasVendor: in future check if that vendor code is valid...
                        '    isVendor = True
                        'Else
                        'isTrial and isVendor is false: add Vendor
                        Registration.VendorGroupBox.Visible = True
                        Registration.ShowDialog()
                        Registration = Nothing
                        'End If
                    End If

                    If Not .isReg Then
                        Registration.RegisterGroupBox.Visible = True
                        Registration.ShowDialog()
                        Registration = Nothing
                    End If

                    'check if trial version period is exhausted
                    'Call CompInfo()
                    'Call GetProcessorIdAndMacAddress()
                    'Dim regRow As MainDataSet.RegistrationRow
                    'Dim regRows As Array = MainMDI.MyDataSet.UserRegistration.Select("MAC = '" & macNu & "'")
                    'If regRows.Length > 0 Then 'user is registered, check period of trial
                    '    For Each regRow As MainDataSet.UserRegistrationRow In regRows
                    If DateDiff(DateInterval.Day, .instalDate, Today()) > 30 Then 'period exhausted
                        'show Registration form from the Buy level
                        'Registration.VendorGroupBox.Visible = False
                        'Registration.payPanel.Visible = False
                        'Registration.PayOptionGroupBox.Visible = False
                        Registration.RegSuccessGroupBox.Visible = True

                        'hide all other gb
                        Registration.ShowDialog()
                        Registration = Nothing
                    Else
                        'continue using software
                        Dim result As DialogResult = _
                        MessageBox.Show("You are currently using the trial version of " & _
                        Application.ProductName & vbCr & vbCr & _
                        "Would you like to buy the license for full feature version?", "Trial Version", _
                        MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                        If result = Windows.Forms.DialogResult.Yes Then
                            'Registration.payPanel.Visible = True
                            'Registration.PayOptionGroupBox.Visible = True
                            Registration.RegSuccessGroupBox.Visible = True
                            Registration.ShowDialog()
                            Registration = Nothing
                        End If
                    End If

                    'Next
                    'Else ' user isReg is False, register
                    '    Registration.VendorGroupBox.Visible = False
                    '    Registration.payPanel.Visible = True
                    '    Registration.PayOptionGroupBox.Visible = False
                    '    Registration.RegisterGroupBox.Visible = True
                    '    Registration.ShowDialog()
                    'End If

                Else 'isTrial is False; it means payment has been made
                    'check if license and period validity
                    'check if trial version period is exhausted
                    Call CompInfo()
                    Call GetProcessorIdAndMacAddress()
                    'Dim regRow As MainDataSet.RegistrationRow
                    Dim regRows As Array = MainMDI.MyDataSet.UserRegistration.Select("HDDSNo = '" & HDDSNo & "'")
                    If regRows.Length > 0 Then 'user is registered, check period of trial
                        For Each regRow As MainDataSet.UserRegistrationRow In regRows
                            license = regRow.LicenseKey
                        Next

                        If String.IsNullOrEmpty(license) Then 'no license
                            .isValid = False
                            'user may have already bought the license but not yet entered, so check
                            Dim result As DialogResult = _
                            MessageBox.Show("You have not yet entered a valid license" & vbCr & _
                            "Have you already got your license key?" & vbCr & _
                            "Click Yes to enter the license key or No to purchase one", _
                            "Enter License key", MessageBoxButtons.YesNo, MessageBoxIcon.Question, _
                            MessageBoxDefaultButton.Button1)

                            If result = Windows.Forms.DialogResult.Yes Then
                                'open the form at the license posting level
                                Registration.ActivateNowGroupBox.Visible = True
                            Else
                                'open the form at the purchase level
                                Registration.PayOptionGroupBox.Visible = True
                            End If
                            Registration.ShowDialog()
                            Registration = Nothing

                        Else 'check license

                            Dim valid As String = CheckValidity()

                            If valid = "validcurrent" Then
                                'continue using the software
                                instalDate = DateAdd(DateInterval.Day, 30, Date.Now())
                                isPaid = True
                                isValid = True
                                isActive = True
                                isTrial = False

                                MainMDI.UserLabel.Location = New Point(680, 0)
                                ' MainMDI.ActivateButton.Enabled = False

                            ElseIf valid = "validlapsed" Then
                                instalDate = Today()
                                isPaid = False
                                isValid = False
                                isActive = False
                                isTrial = True

                                MainMDI.UserLabel.Location = New Point(614, 0)
                                ' MainMDI.ActivateButton.Enabled = True

                            ElseIf valid = "invalid" Then
                                instalDate = Today()
                                isPaid = False
                                isValid = False
                                isActive = False
                                isTrial = True

                                MainMDI.UserLabel.Location = New Point(614, 0)
                                ' MainMDI.ActivateButton.Enabled = True

                            Else
                                instalDate = Today()
                                'isPaid = False
                                'isValid = False
                                'isActive = False
                                'isTrial = True
                                MainMDI.UserLabel.Location = New Point(614, 0)
                                ' MainMDI.ActivateButton.Enabled = True

                            End If 'valid status

                        End If 'check license

                    End If 'isReg

                End If 'isTrial is True

            End If 'isValid

        End With

        Call CloseSettings()

    End Sub

    ''' <summary>
    ''' Checks validity of licence key:
    ''' 1) if at time of registration, checks if endGroupBox is visible and
    ''' sends code supplied
    ''' 2) if periodic, picks the licensekey, cpuid 
    ''' macnu from the dbase
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckValidity()

        ' Create a new NameValueCollection instance to hold some custom parameters to be posted to the URL.
        Dim myNameValueCollection As New Specialized.NameValueCollection()

        'Call CompInfo()
        'Call GetProcessorIdAndMacAddress()

        'Dim fileLicense As String = ""
        'Dim regRows As MainDataSet.UserRegistrationRow
        'Dim frm As New Registration
        ''MDIAccounts.UserPaymentTableAdapter.Fill(MDIAccounts.MainDataSet.UserPayment)
        'MainMDI.UserRegistrationTableAdapter.Fill(MainMDI.myDataSet.UserRegistration)
        'search the database to see if the username and password supplied exit

        'On Error Resume Next

        'For Each regRows In MainMDI.myDataSet.UserRegistration.Select("HDDSNo = '" & HDDSNo & "'")

        '    payID = regRows.RegID
        '    If String.IsNullOrEmpty(regRows.LicenseKey) Then
        '        fileLicense = ""
        '    Else
        '        fileLicense = regRows.LicenseKey
        '    End If
        '    Exit For

        'Next

        If Not Registration Is Nothing Then

            With Registration
                license = .KeyOne.Text.Trim & "-" & _
                    .KeyTwo.Text.Trim & "-" & _
                    .KeyThree.Text.Trim & "-" & _
                    .KeyFour.Text.Trim & "-" & _
                    .KeyFive.Text.Trim
            End With

        Else

            license = My.Settings.ProductKey

        End If

        ' Add necessary parameter/value pairs to the name/value container.
        myNameValueCollection.Add("macn", GetMac())
        myNameValueCollection.Add("hdds", HDDSNo)
        myNameValueCollection.Add("lise", license)

        'ActivationSite = "http://localhost/myWebs/MamboSoftware/Activation/vbcheckvalidity.php"
        'ActivationSite = "http://www.MamboSoftware.com/Activation/vbcheckvalidity.php"
        ' Create a new WebClient instance.
        Dim myWebClient As New Net.WebClient()

        ' Upload the NameValueCollection.
        Dim responseArray As Byte() = myWebClient.UploadValues(WebAddress & ActivationSite, "POST", myNameValueCollection)

        ' Decode and display the response.
        Dim stripped As String = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

        Return stripped

    End Function

    ''' <summary>
    ''' Gets dealers address from the website
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function FindVendor()

        Dim stripped As String = ""
        ' Create a new NameValueCollection instance to hold some custom parameters to be posted to the URL.
        Dim myNameValueCollection As New Specialized.NameValueCollection()

        ' Add necessary parameter/value pairs to the name/value container.
        myNameValueCollection.Add("sell", sell)

        If CheckInetConnection() Then

            ' Create a new WebClient instance.
            Dim myWebClient As New Net.WebClient()
            Dim responseArray As Byte() = Nothing

            Try
                ' Upload the NameValueCollection.
                responseArray = myWebClient.UploadValues(WebAddress & AgentSite, "POST", myNameValueCollection)
                ' Decode and display the response.
                stripped = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

            Catch ex As Exception

                Dim sendError As DialogResult = _
                    MessageBox.Show("An error occured while contacting " & Application.CompanyName & vbCr & vbCr & _
                        "Please click OK to send this error to " & Application.CompanyName & vbCr & _
                        "Click Cancel to exit this procedure", _
                         "Web Error", _
                         MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)

                If sendError = DialogResult.OK Then

                    Call ErrorLog(ex.ToString)

                End If

            End Try

        Else
            Application.Exit()
        End If

        Return stripped

    End Function

    ''' <summary>
    ''' Sends user and machine information to the website
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function RegToWebsite()

        ' Create a new NameValueCollection instance to hold some custom parameters to be posted to the URL.
        Dim myNameValueCollection As New Specialized.NameValueCollection()
        Dim stripped As String = ""

        Try

            dRegd = Date.Now()
            ser = "AAA000"
            ver = "Trial"

            'TODO: Check no of machines registered; 
            'TODO: manage the active and deactivate
            'TODO: manage the already activated by another user
            'TODO: manage additional licences, upgrade and updates
            'TODO: generate a username and password for the user once registered
            ' Add necessary parameter/value pairs to the name/value container.
            myNameValueCollection.Add("coname", coName)
            myNameValueCollection.Add("fnam", FirstName)
            myNameValueCollection.Add("snam", Surname)
            myNameValueCollection.Add("em", em)
            myNameValueCollection.Add("mob", mob)
            myNameValueCollection.Add("tel", tel)
            myNameValueCollection.Add("fax", fax)
            myNameValueCollection.Add("web", web)
            myNameValueCollection.Add("bld", bld)
            myNameValueCollection.Add("st", st)
            myNameValueCollection.Add("po", PO)
            myNameValueCollection.Add("pc", PC)
            myNameValueCollection.Add("town", town)
            myNameValueCollection.Add("ctr", ctry)
            myNameValueCollection.Add("regd", regd)
            myNameValueCollection.Add("dregd", dRegd)
            myNameValueCollection.Add("sell", sell)

            'machine details
            myNameValueCollection.Add("soft", soft)
            myNameValueCollection.Add("ser", ser)
            myNameValueCollection.Add("ver", ver)
            myNameValueCollection.Add("ser", coName)
            myNameValueCollection.Add("regd", regd)
            myNameValueCollection.Add("regdat", dRegd)
            myNameValueCollection.Add("mac", macNu)
            myNameValueCollection.Add("hdd", HDDSNo)
            myNameValueCollection.Add("osn", OSNam)
            myNameValueCollection.Add("osv", OSVr)
            myNameValueCollection.Add("cman", cMan)
            myNameValueCollection.Add("cmod", cMod)
            myNameValueCollection.Add("systp", sysTyp)
            myNameValueCollection.Add("cpuid", cpuIDNo)
            myNameValueCollection.Add("cpunam", cpuNam)
            myNameValueCollection.Add("cpuvr", cpuVr)
            myNameValueCollection.Add("cpuman", cpuMan)
            myNameValueCollection.Add("bio", bios)
            myNameValueCollection.Add("driv", instalDrive)
            myNameValueCollection.Add("spac", hddspa)
            myNameValueCollection.Add("moth", mother)
            myNameValueCollection.Add("cpupri", PriMachine)
            myNameValueCollection.Add("primac", PriMac)
            myNameValueCollection.Add("spd", speed)
            '
            ' Create a new WebClient instance.
            Dim myWebClient As New Net.WebClient()
            'Console.WriteLine(ControlChars.Cr + "Uploading to {0} ...", ActivationSite)
            ' Upload the NameValueCollection.
            Dim responseArray As Byte() = myWebClient.UploadValues(WebAddress & RegisterSite, "POST", myNameValueCollection)
            ' Decode and display the response.
            stripped = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

            regd = True

        Catch ex As Exception

            stripped = "failed"
            Call ErrorLog(ex.ToString())

        End Try

        Return stripped

    End Function

    ''' <summary>
    ''' Submits payment details to the website
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function SubmitPayDetail()

        ' Create a new NameValueCollection instance to hold some custom parameters to be posted to the URL.
        Dim myNameValueCollection As New Specialized.NameValueCollection()

        'TODO: Check no of machines registered; 
        'TODO: manage the active and deactivate
        'TODO: manage the already activated by another user
        'TODO: manage additional licences, upgrade and updates
        'TODO: generate a username and password for the user once registered
        ' Add necessary parameter/value pairs to the name/value container.
        '
        myNameValueCollection.Add("sell", sell)
        'machine details
        myNameValueCollection.Add("soft", soft)
        myNameValueCollection.Add("ser", ser)
        myNameValueCollection.Add("macn", macNu)
        myNameValueCollection.Add("hdds", HDDSNo)
        myNameValueCollection.Add("cpuid", cpuIDNo)
        '
        'payment details
        myNameValueCollection.Add("curr", curr)
        myNameValueCollection.Add("ver", ver)
        myNameValueCollection.Add("term", terms)
        myNameValueCollection.Add("nos", nos)
        myNameValueCollection.Add("meth", meth)
        myNameValueCollection.Add("ful", amt)
        myNameValueCollection.Add("due", due)
        myNameValueCollection.Add("cod", code)
        '
        ' Create a new WebClient instance.
        Dim myWebClient As New Net.WebClient()
        'Console.WriteLine(ControlChars.Cr + "Uploading to {0} ...", ActivationSite)
        ' Upload the NameValueCollection.
        Dim responseArray As Byte() = myWebClient.UploadValues(WebAddress & BuySite, "POST", myNameValueCollection)
        ' Decode and display the response.
        Dim stripped As String = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

        Return stripped

    End Function

    ''' <summary>
    ''' Submits the payment transactionID to the website
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function TransactionID()

        ' Create a new NameValueCollection instance to hold some custom parameters to be posted to the URL.
        Dim myNameValueCollection As New Specialized.NameValueCollection()

        myNameValueCollection.Add("mac", macNu)
        myNameValueCollection.Add("hdd", HDDSNo)
        myNameValueCollection.Add("cpuid", cpuIDNo)
        'transactionid
        myNameValueCollection.Add("trID", trID)

        ' Create a new WebClient instance.
        Dim myWebClient As New Net.WebClient()
        'Console.WriteLine(ControlChars.Cr + "Uploading to {0} ...", ActivationSite)
        ' Upload the NameValueCollection.
        Dim responseArray As Byte() = myWebClient.UploadValues(ActivationSite, "POST", myNameValueCollection)
        ' Decode and display the response.
        Dim stripped As String = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

        Return stripped

    End Function

    ''' <summary>
    ''' Saves registration to database
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SaveRegistration()

        With Registration

            'assign values
            FirstName = .FirstNameTextBox.Text
            Surname = .SurnameTextBox.Text
            coName = .CompanyNameTextBox.Text
            PO = .POBoxTextBox.Text
            PC = .PostalCodeTextBox.Text
            st = .StreetTextBox.Text
            bld = .BuildingTextBox.Text
            town = .TownTextBox.Text
            fax = .FaxTextBox.Text
            tel = .TelTextBox.Text
            mob = .MobileTextBox.Text
            em = .EmailTextBox.Text
            web = .WebsiteTextBox.Text
            ctry = .CountryTextBox.Text

            soft = My.Application.Info.AssemblyName

        End With
        'save the vendor information so it will be available in Help menu
        Dim frm As New Registration
        Dim isNewRc As Boolean = True
        frm.UserRegistrationTableAdapter.Fill(frm.MainDataSet.UserRegistration)
        Dim myArray As Array = frm.MainDataSet.UserRegistration.Select()

        Dim regRow As MainDataSet.UserRegistrationRow = Nothing

        If myArray.Length > 0 Then
            isNewRc = False
        End If
        If isNewRc = True Then
            regRow = frm.MainDataSet.UserRegistration.NewUserRegistrationRow()
        Else 'Existing record
            For Each regRow In myArray
                Exit For
            Next
        End If

        With regRow

            If isNewRc = False Then
                .BeginEdit()
            End If

            .FirstName = FirstName
            .Surname = Surname
            .CompanyName = coName
            .FloorBuilding = bld
            .Street = st
            .POBox = PO
            .PostalCode = PC
            .Town = town
            .Country = ctry
            .Tel = tel
            .Mobile = mob
            .Email = em
            .Website = web
            .Fax = fax
            .SellerCode = sell
            .Registered = True
            .DateRegistered = Date.Now()
            .PrimaryMachine = PriMachine
            .PrimaryMAC = PriMac
            .MAC = macNu
            .osName = OSNam
            .osVersion = OSVr
            .HDDSNo = HDDSNo
            .cManufacturer = cMan
            .cModel = cMod
            .SysType = sysTyp
            .cpuID = cpuIDNo
            .cpuName = cpuNam
            .cpuManufacturer = cpuMan
            .cpuVersion = cpuVr
            .LastUpdated = Date.Now()

            If isNewRc = False Then
                .EndEdit()
            End If

        End With
        'save to database

        If isNewRc = True Then
            frm.MainDataSet.UserRegistration.AddUserRegistrationRow(regRow)
        End If

        Try
            Dim rowsAffected As Integer = 0
            rowsAffected = frm.UserRegistrationTableAdapter.Update(frm.MainDataSet.UserRegistration)
            If rowsAffected > 0 Then
                Registration.StatusLabel.Text = "User Information successfully updated"
            Else
                Registration.StatusLabel.Text = "Problem updating User Information"
            End If
        Catch ex As Exception
            MessageBox.Show("Problem updating User Information: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' TO DO:
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SavePayment()

        'assign values
        With Registration

            soft = My.Application.Info.Title
            ver = .VersionComboBox.SelectedItem

        End With

        'save the vendor information so it will be available in Help menu
        Dim regRow As MainDataSet.UserRegistrationRow
        regRow = Registration.MainDataSet.UserRegistration.NewUserRegistrationRow()
        With regRow
            .PrimaryMachine = PriMachine
            .PrimaryMAC = PriMac
            .MAC = macNu
            .osName = OSNam
            .osVersion = OSVr
            .HDDSNo = HDDSNo
            .cManufacturer = cMan
            .cModel = cMod
            .SysType = sysTyp
            .cpuID = cpuIDNo
            .cpuName = cpuNam
            .cpuManufacturer = cpuMan
            .cpuVersion = cpuVr
            .LastUpdated = Date.Now()

        End With
        'save to database
        Registration.MainDataSet.UserRegistration.AddUserRegistrationRow(regRow)

        Try
            Dim rowsAffected As Integer = 0
            rowsAffected = Registration.UserRegistrationTableAdapter.Update(Registration.MainDataSet.UserRegistration)
            If rowsAffected > 0 Then
                Registration.StatusLabel.Text = "User Information successfully updated"
            Else
                Registration.StatusLabel.Text = "Problem updating User Information"
            End If
        Catch ex As Exception
            MessageBox.Show("Problem updating User Information: " & ex.Message)
        End Try

    End Sub

    Public Sub ActivateClick()

        'Dim frm As New Registration
        Registration.payPanel.Visible = True
        Registration.PayOptionGroupBox.Visible = True
        Registration.ShowDialog()

    End Sub

    Public Sub RegStatus()

        MessageBox.Show( _
"Vendor registered : " & My.Settings.isVendor & vbCr & _
"Software registered : " & My.Settings.isReg & vbCr & _
"Payment made : " & My.Settings.isPaid & vbCr & _
"Activated : " & My.Settings.isActive & vbCr & _
"Trial Version : " & My.Settings.isTrial & vbCr & _
"Valid License : " & My.Settings.isValid, "Software status", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

    Public Sub CloseSettings()

        With My.Settings

            .isTrial = isTrial
            .isVendor = isVendor
            .isReg = isReg
            .isPaid = isPaid
            .isValid = isValid
            .isActive = isActive
            .myUser = myUser
            .myPass = myPass
            .SaveUser = SaveUser
            .SavePass = SavePass
            .instalDate = instalDate
            .LastLoginCompanyID = myCompanyID

            .Save()

        End With

    End Sub

    Public Sub AppTitle()

        Dim coRows As Array
        MainMDI.CompanyInfoTableAdapter.Fill(MainMDI.MyDataSet.CompanyInfo)

        'If isTrial Then
        '    coRows = MainMDI.MyDataSet.CompanyInfo.Select("CompanyID = 1")
        'Else
        '    coRows = MainMDI.MyDataSet.CompanyInfo.Select("CompanyID =" & MyCompanyID)
        'End If

        coRows = MainMDI.MyDataSet.CompanyInfo.Select("CompanyID =" & MyCompanyID)

        If coRows.Length > 0 Then 'user is registered, check period of trial
            For Each co As MainDataSet.CompanyInfoRow In coRows
                coTitle = " - " & co.CompanyName
            Next
        End If

        ' MainMDI.Text = My.Application.Info.Title & coTitle

    End Sub

    Public Sub DenySave()

        Dim result As DialogResult = _
MessageBox.Show("Your license is invalid or expired" & vbCr & vbCr & _
"You are therefore not able to save changes to these records" & vbCr & _
"Would you like to buy a license for the software?", "Invalid License Key", _
MessageBoxButtons.YesNo, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
        If result = Windows.Forms.DialogResult.Yes Then

            'Dim frm As New Registration
            Registration.payPanel.Visible = True
            Registration.PayOptionGroupBox.Visible = True
            Registration.ShowDialog()

        Else

            Return

        End If

    End Sub

    Public Sub CompanyInfo()

        Call UpdateCompanyInfo(MyCompanyID)

        'Dim coRows As Array

        'If Not isTrial Then
        '    coRows = MainMDI.MyDataSet.CompanyInfo.Select("CompanyID = 2")
        '    If coRows.Length > 0 Then 'a company exists, edit
        '        Call UpdateCompanyInfo(2)
        '    Else
        '        Call AddCompanyInfo()
        '    End If
        'Else
        '    MessageBox.Show("Sorry, this is a trial version of " & My.Application.Info.Title & vbCr & vbCr & _
        '    "You cannot create or edit your company information")
        'End If

    End Sub

#Region "InternetConnectionAndType"

    Public ConnectionStateString As String

    Private Declare Function InternetGetConnectedState Lib "wininet.dll" (ByRef lpSFlags As Int32, ByVal dwReserved As Int32) As Boolean

    Public Enum InetConnState
        modem = &H1
        lan = &H2
        proxy = &H4
        ras = &H10
        offline = &H20
        configured = &H40
    End Enum

    Dim lngFlags As Long
    Dim connected As Boolean = False

    Public Function CheckInetConnection()


        If isDebug Then

            'Try
            '    ("localhost")
            'Catch ex As Exception

            'End Try

            Dim addr As String = "localhost" & ",3000"
            Dim host As String() = addr.Split(",")

            Try

                ' PingHost.Main(host)
                Pinged(host)
                PingResult = True
                'Thread.Sleep(3000)
                If PingResult Then
                    connected = True
                Else

                    Dim result As DialogResult = _
        MessageBox.Show("Localhost connection did not respond" & vbCr & _
                        "Please activate your localhost server and Retry.", _
                        "Localhost Disconnected", MessageBoxButtons.RetryCancel, MessageBoxIcon.Information)
                    If result = DialogResult.Retry Then
                        Call CheckInetConnection()
                    Else
                        Return connected
                        Exit Function
                    End If

                End If

            Catch ex As Exception

                Dim result As DialogResult = _
    MessageBox.Show("Localhost connection did not respond" & vbCr & ex.ToString() & vbCr & _
                    "Please activate your localhost server and Retry.", _
                    "Localhost Disconnected", MessageBoxButtons.RetryCancel, MessageBoxIcon.Information)
                If result = DialogResult.Retry Then
                    Call CheckInetConnection()
                Else
                    Return connected
                    Exit Function
                End If

            End Try

        Else

            If InternetGetConnectedState(lngFlags, 0) Then

                connected = True
                Return connected
                Exit Function
                'Call DownloadUpdates(RemotePath)

            Else

                Dim result As DialogResult = _
                    MessageBox.Show("Online Activation server could not be reached" & vbCr & vbCr & _
                                    "Please check your internet connections and Retry.", _
                                    "Internet Disconnected", MessageBoxButtons.RetryCancel, MessageBoxIcon.Information)
                If result = DialogResult.Retry Then

                    If connected = False Then

                    End If
                    Call CheckInetConnection()
                Else


                    Dim caclresult As DialogResult = _
                        MessageBox.Show("Canceling without setting up the internet will terminate the application! " & vbCr & _
                                        "Do you want to terminate the application?", _
                                        "No Internet Connection", MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                    If caclresult = DialogResult.No Then
                        Call CheckInetConnection()
                    Else

                        Return connected
                        Exit Function
                    End If

                End If

            End If

        End If

        Return connected

    End Function

#End Region

    ''' <summary>
    ''' Gets error details from all procedures
    ''' Gets other info from HDD and OS
    ''' Submits to online error log and email notification
    ''' If user not online, it will be placed in temporary storage until when connection is available
    ''' </summary>
    ''' <param name="err"></param>
    ''' <remarks></remarks>
    Public Sub ErrorLog(ByVal err As String)

        'Dim stripped As String = ""
        '' Create a new NameValueCollection instance to hold some custom parameters to be posted to the URL.
        'Dim myNameValueCollection As New Specialized.NameValueCollection()

        '' Add necessary parameter/value pairs to the name/value container.
        'myNameValueCollection.Add("app", My.Application.Info.AssemblyName)
        'myNameValueCollection.Add("err", err)
        'myNameValueCollection.Add("osn", OSNam)
        'myNameValueCollection.Add("osv", OSVr)
        'myNameValueCollection.Add("hdd", hddspa)
        'myNameValueCollection.Add("mac", macNu)
        'myNameValueCollection.Add("dat", Now())
        'myNameValueCollection.Add("email", em)

        '' Create a new WebClient instance.
        'Dim myWebClient As New Net.WebClient()
        'Dim responseArray As Byte() = Nothing

        'responseArray = myWebClient.UploadValues(WebAddress & "errorlog.php", "POST", myNameValueCollection)

        '' Decode and display the response.
        'stripped = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

    End Sub

    Dim PingResult As Boolean = False
    Public Sub Pinged(ByVal args As String())

        If args.Length = 0 Then
            Throw New ArgumentException("Ping needs a host or IP Address.")
        End If

        Dim waiter As New AutoResetEvent(False)
        Dim who As String = args(0)
        ' Wait 3 seconds for a reply.
        Dim timeout As Integer = args(1)
        Dim pingSender As New Ping()

        ' When the PingCompleted event is raised, the PingCompletedCallback method is called.
        AddHandler pingSender.PingCompleted, New PingCompletedEventHandler(AddressOf PingCompletedCallback)

        ' Create a buffer of 32 bytes of data to be transmitted.
        Dim data As String = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"
        Dim buffer As Byte() = Encoding.ASCII.GetBytes(data)

        ' Set options for transmission:
        ' The data can go through 64 gateways or routers before it is destroyed, 
        ' and the data packet cannot be fragmented.
        Dim options As New PingOptions(64, True)

        'Console.WriteLine("Time to live: {0}", options.Ttl)
        'Console.WriteLine("Don't fragment: {0}", options.DontFragment)

        ' Send the ping asynchronously.
        ' Use the waiter as the user token.
        ' When the callback completes, it can wake up this thread.
        ' PingResult = False
        pingSender.SendAsync(who, timeout, buffer, options, waiter)
        'Thread.Sleep(5000)
        'Return rst

    End Sub

    Private Sub PingCompletedCallback(ByVal sender As Object, ByVal e As PingCompletedEventArgs)

        ' If the operation was canceled, display a message to the user.
        If e.Cancelled Then
            Console.WriteLine("Ping canceled.")
            PingResult = False
            ' Let the main thread resume. 
            ' UserToken is the AutoResetEvent object that the main thread 
            ' is waiting for.
            DirectCast(e.UserState, AutoResetEvent).[Set]()
        End If

        ' If an error occurred, display the exception to the user.
        If e.[Error] IsNot Nothing Then
            Console.WriteLine("Ping failed:")
            Console.WriteLine(e.[Error].ToString())
            PingResult = False

            ' Let the main thread resume. 
            DirectCast(e.UserState, AutoResetEvent).[Set]()

        Else

            PingResult = True

        End If

        'Dim reply As PingReply = e.Reply

        'DisplayReply(reply)

        '' Let the main thread resume.
        'DirectCast(e.UserState, AutoResetEvent).[Set]()

    End Sub

End Module
