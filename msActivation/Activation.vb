Imports System.Windows.Forms

Module Activation

    Public LoginSuccess As Boolean = False
    Public LoginAttempts As Integer = 3
    Public SaveUser As Boolean = False
    Public SavePass As Boolean = False
    Public isTrial As Boolean = True
    Public isVendor As Boolean = False
    Public isReg As Boolean = False
    Public isPaid As Boolean = False
    Public isValid As Boolean = False
    Public isActive As Boolean = False
    Public instalDate As Date
    Public myUser As String = ""
    Public myPass As String = ""
    Public coTitle As String = ""

#Region "Activation"

#Region "WebRegVariables"

    Public uriString As String = ""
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
        Next

        mc.Dispose()

        'Dispose object variables.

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

        instalDrive = "C:"
        Dim List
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

#End Region

    Public Sub LoadValidation()

        Dim frm As New Registration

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
        frm.UserRegistrationTableAdapter.Fill(MainMDI.MainDataSet.UserRegistration)
        MainMDI.UserSellerTableAdapter.Fill(MainMDI.MainDataSet.UserSeller)
        MainMDI.UserPaymentTableAdapter.Fill(MainMDI.MainDataSet.UserPayment)
        'populate registration array
        'populate seller array if hasVendor is false
        'check if isTrial
        If Not isValid Then

            If isTrial = True Then
                'if isTrial then check if hasVendor
                If isVendor = False Then
                    'Dim sellRow As MainDataSet.SellerRow
                    Dim sellRows As Array = MainMDI.MainDataSet.UserSeller.Select
                    If sellRows.Length > 0 Then
                        'isTrial and hasVendor: in future check if that vendor code is valid...
                        isVendor = True
                    Else
                        'isTrial and isVendor is false: add Vendor
                        frm.VendorGroupBox.Visible = True
                        frm.ShowDialog()
                    End If
                End If
                'check if trial version period is exhausted
                Call CompInfo()
                Call GetProcessorIdAndMacAddress()
                'Dim regRow As MainDataSet.RegistrationRow
                Dim regRows As Array = MainMDI.MainDataSet.UserRegistration.Select("HDDSNo = '" & HDDSNo & "'")
                If regRows.Length > 0 Then 'user is registered, check period of trial
                    For Each regRow As mainDataSet.UserRegistrationRow In regRows
                        If DateDiff(DateInterval.Day, instalDate, regRow.LastUpdated) > 30 Then 'period exhausted
                            'show Registration form from the Buy level
                            frm.VendorGroupBox.Visible = False
                            frm.payPanel.Visible = True
                            frm.PayOptionGroupBox.Visible = True
                            'hide all other gb
                            frm.ShowDialog()
                        Else
                            'continue using software
                            Dim result As DialogResult = _
                            MessageBox.Show("You are currently using the trial version of " & _
                            My.Application.Info.Title & vbCr & vbCr & _
                            "Would you like to buy the license for full feature version?", "Trial Version", _
                            MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                            If result = Windows.Forms.DialogResult.Yes Then
                                frm.payPanel.Visible = True
                                frm.PayOptionGroupBox.Visible = True
                                frm.ShowDialog()
                            End If
                        End If

                    Next
                Else ' user isReg is False, register
                    frm.VendorGroupBox.Visible = False
                    frm.payPanel.Visible = True
                    frm.PayOptionGroupBox.Visible = False
                    frm.RegisterGroupBox.Visible = True
                    frm.ShowDialog()
                End If

            Else 'isTrial is False; it means payment has been made
                'check if license and period validity
                'check if trial version period is exhausted
                Call CompInfo()
                Call GetProcessorIdAndMacAddress()
                'Dim regRow As MainDataSet.RegistrationRow
                Dim regRows As Array = MainMDI.MainDataSet.UserRegistration.Select("HDDSNo = '" & HDDSNo & "'")
                If regRows.Length > 0 Then 'user is registered, check period of trial
                    For Each regRow As mainDataSet.UserRegistrationRow In regRows
                        license = regRow.LicenseKey
                    Next

                    If String.IsNullOrEmpty(license) Then 'no license
                        isValid = False
                        'user may have already bought the license but not yet entered, so check
                        Dim result As DialogResult = _
                        MessageBox.Show("You have not yet entered a valid license" & vbCr & _
                        "Have you already got your license key?" & vbCr & _
                        "Click Yes to enter the license key or No to purchase one", _
                        "Enter License key", MessageBoxButtons.YesNo, MessageBoxIcon.Question, _
                        MessageBoxDefaultButton.Button1)

                        If result = Windows.Forms.DialogResult.Yes Then
                            'open the form at the license posting level
                            frm.ActivateNowGroupBox.Visible = True
                        Else
                            'open the form at the purchase level
                            frm.PayOptionGroupBox.Visible = True
                        End If
                        frm.ShowDialog()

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
                            MainMDI.ActivateButton.Enabled = False

                        ElseIf valid = "validlapsed" Then
                            instalDate = Today()
                            isPaid = False
                            isValid = False
                            isActive = False
                            isTrial = True

                            MainMDI.UserLabel.Location = New Point(614, 0)
                            MainMDI.ActivateButton.Enabled = True

                        ElseIf valid = "invalid" Then
                            instalDate = Today()
                            isPaid = False
                            isValid = False
                            isActive = False
                            isTrial = True

                            MainMDI.UserLabel.Location = New Point(614, 0)
                            MainMDI.ActivateButton.Enabled = True

                        Else
                            instalDate = Today()
                            'isPaid = False
                            'isValid = False
                            'isActive = False
                            'isTrial = True
                            MainMDI.UserLabel.Location = New Point(614, 0)
                            MainMDI.ActivateButton.Enabled = True

                        End If 'valid status

                    End If 'check license

                End If 'isReg

            End If 'isTrial is True

        End If 'isValid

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

        Call CompInfo()
        Call GetProcessorIdAndMacAddress()

        Dim fileLicense As String = ""
        Dim regRows As mainDataSet.UserRegistrationRow
        Dim frm As New Registration
        'MDIAccounts.UserPaymentTableAdapter.Fill(MDIAccounts.MainDataSet.UserPayment)
        MainMDI.UserRegistrationTableAdapter.Fill(MainMDI.MainDataSet.UserRegistration)
        'search the database to see if the username and password supplied exit

        On Error Resume Next

        For Each regRows In MainMDI.MainDataSet.UserRegistration.Select("HDDSNo = '" & HDDSNo & "'")

            payID = regRows.RegID
            If String.IsNullOrEmpty(regRows.LicenseKey) Then
                fileLicense = ""
            Else
                fileLicense = regRows.LicenseKey
            End If
            Exit For

        Next

        If Not frm Is Nothing Then

            license = frm.ActivateTextBox.Text

        Else

            license = fileLicense

        End If

        ' Add necessary parameter/value pairs to the name/value container.
        myNameValueCollection.Add("macn", macNu)
        myNameValueCollection.Add("hdds", HDDSNo)
        myNameValueCollection.Add("lise", license)

        'uriString = "http://localhost:8080/myWebs/CyberExel/Payroll/vbcheckvalidity.php"
        uriString = "http://www.CyberExel.com/Payroll/vbcheckvalidity.php"
        ' Create a new WebClient instance.
        Dim myWebClient As New Net.WebClient()

        ' Upload the NameValueCollection.
        Dim responseArray As Byte() = myWebClient.UploadValues(uriString, "POST", myNameValueCollection)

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

        Dim hasNet As Boolean = False


        If My.Computer.Network.IsAvailable Then

            ' Create a new WebClient instance.
            Dim myWebClient As New Net.WebClient()

            ' Upload the NameValueCollection.
            Dim responseArray As Byte() = myWebClient.UploadValues(uriString, "POST", myNameValueCollection)

            ' Decode and display the response.
            stripped = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

        Else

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

        regd = True
        dRegd = Date.Now()
        ser = "AAA000"
        ver = "Trial"

        'TODO: Check no of machines registered; 
        'TODO: manage the active and deactivate
        'TODO: manage the already activated by another user
        'TODO: manage additional licences, upgrade and updates
        'TODO: generate a username and password for the user once registered
        ' Add necessary parameter/value pairs to the name/value container.
        myNameValueCollection.Add("fnam", FirstName)
        myNameValueCollection.Add("snam", Surname)
        myNameValueCollection.Add("coname", coName)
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
        'Console.WriteLine(ControlChars.Cr + "Uploading to {0} ...", uriString)
        ' Upload the NameValueCollection.
        Dim responseArray As Byte() = myWebClient.UploadValues(uriString, "POST", myNameValueCollection)
        ' Decode and display the response.
        Dim stripped As String = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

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
        'Console.WriteLine(ControlChars.Cr + "Uploading to {0} ...", uriString)
        ' Upload the NameValueCollection.
        Dim responseArray As Byte() = myWebClient.UploadValues(uriString, "POST", myNameValueCollection)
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
        'Console.WriteLine(ControlChars.Cr + "Uploading to {0} ...", uriString)
        ' Upload the NameValueCollection.
        Dim responseArray As Byte() = myWebClient.UploadValues(uriString, "POST", myNameValueCollection)
        ' Decode and display the response.
        Dim stripped As String = Replace(System.Text.Encoding.ASCII.GetString(responseArray), "<(.|\n)*?>", "")

        Return stripped

    End Function

    ''' <summary>
    ''' Saves registration to database
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SaveRegistration()

        'assign values
        FirstName = Registration.FirstNameTextBox.Text
        Surname = Registration.SurnameTextBox.Text
        coName = Registration.CompanyNameTextBox.Text
        PO = Registration.POBoxTextBox.Text
        PC = Registration.PostalCodeTextBox.Text
        st = Registration.StreetTextBox.Text
        bld = Registration.BuildingTextBox.Text
        town = Registration.TownTextBox.Text
        fax = Registration.FaxTextBox.Text
        tel = Registration.TelTextBox.Text
        mob = Registration.MobileTextBox.Text
        em = Registration.EmailTextBox.Text
        web = Registration.WebsiteTextBox.Text

        soft = My.Application.Info.Title

        'save the vendor information so it will be available in Help menu
        Dim regRow As mainDataSet.UserRegistrationRow
        regRow = Registration.MainDataSet.UserRegistration.NewUserRegistrationRow()
        With regRow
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
        Dim regRow As mainDataSet.UserRegistrationRow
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

        Dim frm As New Registration
        frm.payPanel.Visible = True
        frm.PayOptionGroupBox.Visible = True
        frm.ShowDialog()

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
            .LastLoginCompanyID = MyCompanyID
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
            For Each co As mainDataSet.CompanyInfoRow In coRows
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

            Dim frm As New Registration
            frm.payPanel.Visible = True
            frm.PayOptionGroupBox.Visible = True
            frm.ShowDialog()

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

#End Region

End Module
