Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime
Imports System.IO
Imports System.Data.OleDb
Imports System.Configuration

Public Class MainMDI

    Dim myExePath As String = Directory.GetParent(Application.ExecutablePath).ToString()

    Dim Loggedout As Boolean = False

    Dim backupTimes() As String = {"09:00", "14:27", "17:00", "19:00"}
    Dim lastBackupDone As String = ""

#Region "Declaration"

    Dim TryPath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

    Dim TaxableAmt As Double = 0.0
    Dim LastBackupPath As String = ""

    Dim GetSupplierID As Integer = 0
    Dim GetCustomerID As Integer = 0
    Dim GetTenantID As Integer = 0
    Dim GetLandlordID As Integer = 0
    Dim GetNameID As Integer = 0
    Dim GetTableID As Integer = 0
    Dim GetTableName As String = ""
    Dim FYDone As Boolean = False
    Dim FYReady As Boolean = False

#End Region

#Region "Menu Settings"

    Private Sub ShowNewForm(ByVal sender As Object, ByVal e As EventArgs)
        '' Create a new instance of the child form.
        'Dim ChildForm As New System.Windows.Forms.Form
        '' Make it a child of this MDI form before showing it.
        'ChildForm.MdiParent = Me

        'm_ChildFormNumber += 1
        'ChildForm.Text = "Window " & m_ChildFormNumber

        'ChildForm.Show()

    End Sub

    Private Sub OpenFile(ByVal sender As Object, ByVal e As EventArgs)
        'Dim OpenFileDialog As New OpenFileDialog
        'OpenFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        'OpenFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
        'If (OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
        '    Dim FileName As String = OpenFileDialog.FileName
        '    ' TODO: Add code here to open the file.
        'End If
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim SaveFileDialog As New SaveFileDialog
        SaveFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        SaveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"

        If (SaveFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            Dim FileName As String = SaveFileDialog.FileName
            ' TODO: Add code here to save the current contents of the form to a file.
        End If
    End Sub

    Private Sub CascadeToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.Cascade)
    End Sub

    Private Sub TileVerticleToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.TileVertical)
    End Sub

    Private Sub TileHorizontalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.TileHorizontal)
    End Sub

    Private Sub ArrangeIconsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.ArrangeIcons)
    End Sub

    Private Sub CloseAllToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Close all child forms of the parent.
        For Each ChildForm As Form In Me.MdiChildren
            ChildForm.Close()
        Next
    End Sub

    Private m_ChildFormNumber As Integer = 0

#End Region

#Region "Form Load"

    Private Sub MainMDI_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        If e.CloseReason = CloseReason.UserClosing Then
            Dim result As DialogResult = MessageBox.Show("Would you like to backup before exiting?",
                                                      "Backup Before Closing",
                                                      MessageBoxButtons.YesNoCancel,
                                                      MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                SilentBackup()
            ElseIf result = DialogResult.Cancel Then
                e.Cancel = True ' Cancel the closing if user clicks Cancel
            End If
        End If
        Call CloseSettings()

        Call ClearTrashCan()

        ' Only prompt if the user is closing the form (not system shutdown)
        Dim isServer As Boolean = Environment.MachineName.ToUpper() = "Treasury-1"

        '  If isServer Then


        '  End If

        ' Clean up
        If idleTimer IsNot Nothing Then
            idleTimer.Stop()
            idleTimer.Dispose()
        End If

        If con.State = ConnectionState.Open Then con.Close()

        If myVersion = "Trial" Then

            Try
                Process.Start("http://mambosoftware.com/products")
            Catch ex As Exception
                MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
            End Try

        End If

    End Sub

    Private Function IsThisTheServer() As Boolean
        Dim serverName As String = "Treasury-1" ' <-- Replace with actual server name
        Return Environment.MachineName.ToUpper() = serverName.ToUpper()
    End Function

    Private Sub StartBackupTimer()
        Dim t As New Timer()
        AddHandler t.Tick, AddressOf BackupTimer_Tick
        t.Interval = 60000 ' every 1 minute
        t.Start()
    End Sub

    ' Dim isServer As Boolean = Environment.MachineName.ToUpper() = "SERVER-PC-NAME"
    Private idleTimer As New Timer()
    Private lastActivityTime As DateTime
    Private idleTimeoutMinutes As Integer = 10

    Private Sub MainMDI_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress
        ResetIdleTimer()
    End Sub ' 10 minutes timeout

    Private Sub MainMDI_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmailTableAdapter.Fill(Me.MyDataSet.Email)
        Me.EmailCredentialsTableAdapter.Fill(Me.MyDataSet.EmailCredentials)

        'Dim g = Guid.NewGuid()
        'Dim h = Guid.NewGuid()
        'Dim f = Guid.NewGuid()

        Me.PaymentDetailsTableAdapter.Fill(Me.MyDataSet.PaymentDetails)
        Me.EmpHELBTableAdapter.Fill(Me.MyDataSet.EmpHELB)
        Me.Icon = Global.ChurchManagement.My.Resources.Resources.favicon
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)

        isDebug = True

        Try
            Dim u = My.Settings.myUser
        Catch ex As ConfigurationErrorsException
            Dim badFile = DirectCast(ex.InnerException, ConfigurationErrorsException).Filename
            If IO.File.Exists(badFile) Then
                IO.File.Delete(badFile)
                MessageBox.Show("Corrupt user.config deleted. Please restart the app.")
                Application.Exit()
            End If
        End Try

        'My.Settings.Reset()

        appSet = True

        'appSet = My.Settings.appSet
        'If appSet = False Then
        'ApplicationSetup.ShowDialog()
        'End If

        appAccounts = True
        appPayroll = True
        appInventory = True
        appHR = True
        appCRM = True

        With My.Settings
            'appAccounts = .appAccounts
            'appPayroll = .appPayroll
            'appInventory = .appInventory
            'appHR = .appHR
            'appCRM = .appCRM
        End With


        Call ApplySettings()
        Me.Text = "ImaniFedha Church Management ERP"

        If Not isDebug Then
            Call ConfigureServer(True, True)
            AppPath = Directory.GetParent(My.Settings.dataPath).ToString() & "\"
        Else
            AppPath = Application.StartupPath & "\AppData\"
        End If

        GetWebAddress()


        'Set up backup here
        Dim isServer As Boolean = Environment.MachineName.ToUpper() = "Treasury-1"


        If IsThisTheServer() Then
            ' Call StartBackupTimer()

            ' Initialize backup timer
            BackupTimer = New System.Windows.Forms.Timer()
            BackupTimer.Interval = initialDelayMinutes * 60 * 1000 ' Convert minutes to milliseconds
            BackupTimer.Enabled = True
            AddHandler BackupTimer.Tick, AddressOf BackupTimer_Tick

            ' Set initial last backup time
            lastBackupTime = DateTime.Now

            ' Start the timer
            BackupTimer.Start()
        End If

        ' Initialize idle timer
        idleTimer.Interval = 1000 ' Check every second
        AddHandler idleTimer.Tick, AddressOf IdleTimers_Tick
        ResetIdleTimer()
        idleTimer.Start()

        ' Track application-wide events
        Application.AddMessageFilter(New UserActivityMessageFilter(Me))

        Me.StatusLabel.Text = "Loading..."
        Cursor = Cursors.WaitCursor

        'Dim strcon = My.Settings.MainConString
        'Main form layout
        Me.WindowState = FormWindowState.Maximized

        'load the Login table adapters
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.RoleTableAdapter.Fill(Me.MyDataSet.Role)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        'call ApplySettings()

        Call LoginRoleAssign()

        'Check whether users exist
        Dim usrArray As Array = Me.MyDataSet.Users.Select()
        If usrArray.Length = 0 Then 'No users available

            SetUserAtStart = True 'No users exists; this allows the user to setup users before starting
            userSet = False

            Dim result As DialogResult
            result = MessageBox.Show("No users have been created in " & My.Application.Info.ProductName & vbCr & vbCr & _
                                     "Would you like to create users now?", My.Application.Info.ProductName & " Users Setup", MessageBoxButtons.YesNo)

            If result = Windows.Forms.DialogResult.Yes Then

                Dim frm As New UsersDialog
                With frm
                    .DataSource = .MyDataSet
                    .UserID = 0
                    .RoleIDComboBox.Enabled = False
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With
                frm.ShowDialog()
                frm = Nothing

                'UsersList.ShowDialog()
                'UsersList = Nothing

                With My.Settings

                    .myUser = ""
                    .SaveUser = False
                    myUser = ""
                    SaveUser = False

                    .myPass = ""
                    .SavePass = False
                    myPass = ""
                    SavePass = False

                    .Save()

                End With

            Else
                userSet = False
            End If

        End If

        'Get the Company Initials
        Try
            Dim myCoRow As MainDataSet.CompanyInfoRow
            Dim myCoArray As Array = Me.MyDataSet.CompanyInfo.Select()
            For Each myCoRow In myCoArray

                CoInitials = myCoRow.CompanyInitials
                coMemberNoFormat = myCoRow.MemberNoFormat
                CoShowToAll = myCoRow.ShowToall
                CoGenerateNo = myCoRow.GenerateNo
                CoHomeCurrID = myCoRow.CurrencyID
                CoApproveTransactions = myCoRow.Approve

                CoMaxPettyCash = myCoRow.PettyCashMax
                CoMinPettyCash = myCoRow.PettyCashMin

                'CoShow = myCoRow.Show
                'CoPostAutomatedTrns = myCoRow.PostAutomated

                CoVATReg = myCoRow.VATReg
                tAbbr = myCoRow.CompanyInitials

            Next
        Catch ex As Exception
            MsgBox(" Error" & ex.Message)
        End Try

        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.RoleTableAdapter.Fill(Me.MyDataSet.Role)

        Try

            If userSet = True Then
                Call LoginUser()
            Else

                LoginSuccess = False
                Call LoginRoleAssign()
                Me.SwitchUserToolStripMenuItem.Enabled = False

                Me.ReportsButton.Enabled = False
                Me.MembersButton.Enabled = False
                Me.EmployeesButton.Enabled = False
                Me.SuppliersButton.Enabled = False
                Me.BankingButton.Enabled = False
                Me.ReportsButton.Enabled = False
                Me.CustomerButton.Enabled = False

            End If

        Catch ex As Exception
            MsgBox(" Error" & ex.Message)
        End Try

        If LoginSuccess = True Then

            Cursor = Cursors.WaitCursor
            logoff = 0

            'Me.MainStatusLabel.Text = "Please wait..."


            'load all other TableAdapters 
            Call FillTableAdapters()

            'Main form layout
            Me.WindowState = FormWindowState.Maximized

            Call memorisedTrans()

            ''Load permissions: Each permission should correspond to each stage of user management
            Call CoInfoAccess()
            Call ModulesAccess()
            Call FinancialsAccess()
            Call BankingAccess()
            Call RecordsAccess()

            'Reminders
            Me.ReminderListBox.Items.Clear()
            'Call UnitManagement()
            Call Reminders()
            If CoShow = True Then
                'Call UnPaidInvoices()
            End If

            Me.StatusLabel.Text = "Loading System Settings..."

            Me.Cursor = Cursors.WaitCursor

            Me.UserLabel.Text = LoggedUser & " (" & LoginUserRole & ")"

            'Get the last Backup Database path
            With My.Settings
                LastBackupPath = .BackUpPath
            End With

            'Call visibleMenus()
            ' Call msOnlineUpdate.UpdateStatus()
            If LoginGroupID = 1 Then
                frmBackOffice.Close()
                Call OpenChildForm(frmBackOffice)

            End If

            Cursor = Cursors.Default
            Me.StatusLabel.Text = "Ready"

        End If

        'If isTrial = True Then
        '    Me.ActivationToolStripMenuItem.Visible = True
        'Else
        '    Me.ActivationToolStripMenuItem.Visible = False
        'End If

        Cursor = Cursors.Default
        Me.StatusLabel.Text = "Ready"

        If Not isDebug AndAlso My.Settings.LastUpdated.AddDays(14) < Today Then Call msOnlineUpdate.UpdateStatus()
        If Not isDebug Then Call LoadValidation()

        Call ApplySettings()
        Me.Text = "ImaniFedha Church Management ERP"

        Me.Icon = Global.ChurchManagement.My.Resources.Resources.favicon

        If LoginSuccess Then

            frmBackOffice.Close()
            frmBackOffice.lblUser.Text = LoggedUser & " (" & LoginUserRole & ")"
            '  frmBackOffice.LblUserType.Text = LoginUserRole
            Call OpenChildForm(frmBackOffice)

        Else
            frmBackOffice.Close()
            frmBackOffice.Enabled = False
            frmBackOffice.lblUser.Text = "No user logged in" 'LoggedUser & " (" & LoginUserRole & ")"
            '  frmBackOffice.LblUserType.Text = LoginUserRole
            Call OpenChildForm(frmBackOffice)

        End If

    End Sub

    Private Sub MainMDI_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseMove
        ResetIdleTimer()
    End Sub

    Private Sub MainMDI_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged

        'For Each ChildForm As Form In Me.MdiChildren
        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            ChildForm.WindowState = FormWindowState.Normal ' first reset to normal
            ChildForm.WindowState = FormWindowState.Maximized  ' then maximise
            'ChildForm.Dock = DockStyle.Fill
        Next

    End Sub

    Private Sub FillTableAdapters()

        'Fill table adapters
        Me.UserModulesTableAdapter.Fill(Me.MyDataSet.UserModules)
        'Me.RemindersTableAdapter.Fill(Me.MyDataSet.Reminders)
        Me.FYEndTableAdapter.Fill(Me.MyDataSet.FYEnd)
        Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.SchedulerTableAdapter.Fill(Me.MyDataSet.Scheduler)
        Me.AuditTrailTableAdapter.Fill(Me.MyDataSet.AuditTrail)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
        Me.ValuationMethodTableAdapter.Fill(Me.MyDataSet.ValuationMethod)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

    End Sub

    Public Sub visibleMenus()

        'Left navigate Buttons
        'Me.TenantsButton.Enabled = AllowTenant
        'Me.UnitsButton.Enabled = AllowUnits
        Me.MembersButton.Enabled = AllowProperty
        Me.EmployeesButton.Enabled = AllowLandlord
        Me.SuppliersButton.Enabled = AllowSupplier
        Me.BankingButton.Enabled = AllowBanking
        Me.ReportsButton.Enabled = AllowCoReports
        Me.CustomerButton.Enabled = AllowProperty

        'Module ToolStrip MenuItems Enable/Disable
        'Me.TenantToolStripMenuItem.Enabled = AllowTenant
        ' Me.LandlordsToolStripMenuItem.Enabled = AllowLandlord
        Me.SuppliersToolStripMenuItem.Enabled = AllowSupplier
        ' Me.UnitsToolStripMenuItem.Enabled = AllowUnits

        Me.ReportsToolStripMenuItem.Enabled = AllowCoReports
        ' Me.LandlordReportsToolStripMenuItem.Enabled = AllowCoReports

        'Banking ToolStrip MenuItems Enable/Disable
        Me.BankTransfersToolStripMenuItem.Enabled = AllowBankTransfer
        Me.BankReconciliationToolStripMenuItem.Enabled = AllowBankReconciliation
        Me.BankStatementToolStripMenuItem.Enabled = AllowBankStatement

        'CoInfo ToolStrip MenuItems Enable/Disable
        Me.ChartOfAccountsToolStripMenuItem.Enabled = AllowAccounts
        Me.ItemsToolStripMenuItem.Enabled = AllowItems
        'Me.EmployeeToolStripMenuItem.Enabled = AllowEmployees
        Me.UpdateToolStripMenuItem.Enabled = AllowUpdate
        Me.DatabaseBackUpToolStripMenuItem.Enabled = AllowBackUp
        Me.DatabaseRestoreToolStripMenuItem.Enabled = AllowImport

        'Financials ToolStrip MenuItems Enable/Disable
        Me.InvoicesToolStripMenuItem.Enabled = AllowInvoice
        'Me.ReceivePaymentToolStripMenuItem.Enabled = AllowReceivePymt
        'Me.TenantCreditMemosToolStripMenuItem.Enabled = AllowCreditNote
        'Me.ReceiveBillToolStripMenuItem.Enabled = AllowBill
        Me.PayBillToolStripMenuItem.Enabled = AllowPayBill
        'Me.TenantReceivePaymentToolStripMenuItem.Enabled = AllowReceivePymt

    End Sub

    Private Sub memorisedTrans()

        Dim Count As Integer = 0

        Me.SchedulerTableAdapter.Fill(Me.MyDataSet.Scheduler)
        Dim MyArray As Array = Me.MyDataSet.Scheduler.Select("CompanyID = " & MyCompanyID)
        'put them in array or rows
        Dim MyRow As MainDataSet.SchedulerRow

        'loop them in the table records
        For Each MyRow In MyArray

            Dim SchID As Integer = MyRow.SchID
            Dim JID As Integer = MyRow.JournalID
            Dim RemName As String = MyRow.sName
            Dim TransTypeID As Integer = MyRow.TransTypeID
            Dim RemB4 As Boolean = MyRow.RemindB4
            Dim PostRem As Boolean = MyRow.PostRemind
            Dim PostNoRem As Boolean = MyRow.PostNoRemind
            Dim Posted As Boolean = MyRow.Posted

            Dim StartDate As Date = MyRow.Starts
            Dim EndDate As Date = MyRow.Ends

            If StartDate <= Date.Today() And EndDate >= Date.Today() Then
                Count += 1
                Call ListReminder(RemName)

                If RemB4 = True Then

                    Dim result As DialogResult = MessageBox.Show(RemName & " Memorised Transaction is due. Do you want to post it? ", "Memorised Transaction", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                    If result = Windows.Forms.DialogResult.Yes Then
                        'Call the posting procedure
                        PostMemorisedTrans(SchID, JID)
                    End If

                ElseIf PostRem = True Then

                    'Call the posting procedure
                    PostMemorisedTrans(SchID, JID)
                    MessageBox.Show(RemName & " Memorised transaction has been posted")

                Else

                    'Call the posting procedure
                    PostMemorisedTrans(SchID, JID)

                End If

            End If
        Next

    End Sub

    Private Sub PostMemorisedTrans(ByVal SchID As Integer, ByVal JID As Integer)

        Dim PassedJID As Integer
        Dim TransTypeID As Integer
        Dim JNo As String = ""
        Try

            'Get the records from the Database
            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
            Dim MyJournalRow As MainDataSet.JournalRow
            'put them in array or rows
            Dim MyJournalArray As Array = Me.MyDataSet.Journal.Select("JournalID = " & JID)

            'loop them in the table records
            For Each MyJournalRow In MyJournalArray

                Dim m_TypedDataSet As New TypedDataset
                With m_TypedDataSet

                    'Assign Values from the main journal to the 
                    'TypedDataset properties
                    .Dated = Date.Now()
                    .DateDue = Date.Now()
                    .JournalNo = MyJournalRow.JournalNo
                    .PONo = MyJournalRow.PONo
                    .ChequeNo = MyJournalRow.ChequeNo
                    .TransTypeID = MyJournalRow.TransTypeID
                    TransTypeID = MyJournalRow.TransTypeID
                    .AccountID = MyJournalRow.AccountID
                    .DrCrID = MyJournalRow.DrCrID
                    .Amount = MyJournalRow.TotalAmt
                    .AmtPaid = 0.0
                    .AmtDue = 0.0

                    .SupplierID = MyJournalRow.ProviderID
                    .CustomerID = MyJournalRow.CustomerID
                    '.TenantID = MyJournalRow.TenantID
                    '.LandlordID = MyJournalRow.LandLordID
                    .NameID = MyJournalRow.NameID
                    .TableID = MyJournalRow.TableID
                    .TableName = MyJournalRow.TableName

                    GetSupplierID = MyJournalRow.ProviderID
                    GetCustomerID = MyJournalRow.CustomerID
                    GetTenantID = MyJournalRow.TenantID
                    GetLandlordID = MyJournalRow.LandLordID
                    GetNameID = MyJournalRow.NameID
                    GetTableID = MyJournalRow.TableID
                    GetTableName = MyJournalRow.TableName

                    .ClassID = MyJournalRow.ClassID
                    .PymtMethodID = MyJournalRow.PymtMethodID
                    .Address = MyJournalRow.Address
                    .Memo = MyJournalRow.Memo
                    .CustMsg = MyJournalRow.CustMsg
                    .BillRecd = MyJournalRow.BillRecd
                    .Billed = MyJournalRow.Billed
                    .Credit = MyJournalRow.Credit
                    .InclVAT = MyJournalRow.InclVAT
                    .ToBePrinted = MyJournalRow.ToBePrinted
                    .Undeposited = MyJournalRow.Undeposited
                    .Delivered = MyJournalRow.Delivered
                    .Paid = MyJournalRow.Paid
                    .Void = MyJournalRow.Void
                    .DepositedTo = MyJournalRow.DepositedTo
                    .ActDepositedTo = MyJournalRow.ActDepositedTo
                    .UndepositedGrp = MyJournalRow.UnDepositedGrp
                    .Description = MyJournalRow.Memo

                    .LastUpdated = Date.Now

                    Call AssignTransType(TransTypeID)

                    'call save Journal Procedure
                    Call .JournalCreate()

                    'call the posting procedure
                    .JournalID = .NewID 'reassigned after the Journal Save procedure which returns .NewID
                    PassedJID = .NewID
                    'code to generate Journal No
                    .JournalNo = JournNoGen & .NewID
                    JNo = JournNoGen & .NewID

                    Call .JournalEdit()

                    If _Posting = True Then
                        .JournalNo = JNo
                        Call .NewPosting()
                    End If

                End With

                Call BSSave(JID, PassedJID, TransTypeID, JNo)
                Call PLSave(JID, PassedJID, JNo)

            Next

        Catch ex As Exception
            MessageBox.Show("Problem occured while trying to post the transaction: " & ex.Message, "Transaction Posting!")

        End Try

    End Sub

    Private Sub BSSave(ByVal JID As Integer, ByVal PassedJID As Integer, ByVal TransTyp As Integer, ByVal JNo As String)


        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Dim MyBSRow As MainDataSet.JournalBSRow
        Dim MyBSArray As Array = Me.MyDataSet.JournalBS.Select("JournalID = " & JID)

        'loop them in the table records
        For Each MyBSRow In MyBSArray
            Dim ItemID As Integer
            Dim Cost As Double
            Dim Quan As Double
            Dim TaxAmt As Double
            Dim ItmTyp As Integer
            Dim OnHand As Double
            Dim OnOrder As Double
            Dim Min As Double
            Dim Max As Double

            Dim m_TypedDataSet As New TypedDataset
            With m_TypedDataSet

                .StaffID = LoginStaffID
                .JournalID = PassedJID
                .ItemID = MyBSRow.ItemID
                ItemID = MyBSRow.ItemID
                .Description = MyBSRow.Description
                .Quan = MyBSRow.Quan
                Quan = MyBSRow.Quan
                .Rate = MyBSRow.Rate
                .Amount = MyBSRow.Amount
                TaxableAmt = MyBSRow.Amount
                .TaxID = MyBSRow.TaxID
                .TaxAmt = MyBSRow.TaxAmt
                TaxAmt = MyBSRow.TaxAmt
                .AccountID = MyBSRow.AccountID
                .DrCrID = MyBSRow.DrCrID
                .LastUpdated = Date.Now()
                .JournalNo = JNo

                .SupplierID = GetSupplierID
                .CustomerID = GetCustomerID
                '.TenantID = GetTenantID
                '.LandlordID = GetLandlordID
                .NameID = GetNameID
                .TableID = GetTableID
                .TableName = GetTableName

                Call .JournalBSAdd()

                .JournalBSID = .BSNewID
                .JournalPLID = 0

                'find the item
                Dim MyItemRow As MainDataSet.ItemsRow
                Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
                MyItemRow = Me.MyDataSet.Items.FindByItemID(ItemID)

                ItmTyp = MyItemRow.ItemTypeID
                OnHand = MyItemRow.OnHand
                OnOrder = MyItemRow.OnOrder
                Min = MyItemRow.Min
                Max = MyItemRow.Max

                JournItmTyp = MyItemRow.ItemTypeID 'ItemType
                JournItmIncome = MyItemRow.IncAcID 'Income Account
                JournItmCOGS = MyItemRow.COGSAcID 'Cost of Goods Sold Account
                JournItmStockInH = MyItemRow.StockInHandID 'Stock in hand Account
                JournItmStockInTrs = MyItemRow.StockInTransID 'Stock in Transit Account
                Cost = MyItemRow.Cost 'Cost of the Item
                JournItmCost = Cost * Quan 'Calculate total cost

                '' ***************  STOCK UPDATE CODE BEGINS HERE  **************
                'Determine the transaction type
                If TransTyp = 1 Or TransTyp = 8 Or TransTyp = 12 Then
                    'Key: 1=Invoice; 8=Cash Sale; 12=Cr Memo
                    If ItmTyp = 2 Then 'Stock part item
                        Dim NewStock As Double = 0.0
                        NewStock = OnHand - Quan

                        'Update stock
                        MyItemRow.OnHand = NewStock
                        Me.ItemsTableAdapter.Update(Me.MyDataSet.Items)

                    End If

                ElseIf TransTyp = 4 Or TransTyp = 11 Then
                    '4=Bill; 11=Dr Memo
                    If ItmTyp = 2 Then 'Stock part item
                        Dim NewStock As Double = Quan + OnHand

                        'Update stock
                        MyItemRow.OnHand = NewStock
                        Me.ItemsTableAdapter.Update(Me.MyDataSet.Items)

                    End If

                ElseIf TransTyp = 2 Then '2=PO

                    Dim NewStock As Double = Quan + OnOrder

                    'Update stock
                    MyItemRow.OnOrder = NewStock
                    Me.ItemsTableAdapter.Update(Me.MyDataSet.Items)

                End If
                '' ***************  STOCK UPDATE CODE ENDS HERE  **************



                '' ***************  ACTPOSTING CODE BEGINS HERE  **************
                If _Posting = True Then

                    JournItmCost = Cost * Quan 'Calculate total cost

                    If TransTyp = 1 Or TransTyp = 8 Then 'Invoice(1)/Cash Sale(8)
                        If JournItmTyp = 1 Then 'Service

                            'Posting for Item's Income Account
                            .DrCrID = 2
                            Call .NewPosting()

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Posting for Item's Income Account
                            .DrCrID = 2
                            Call .NewPosting()

                            'Stock Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmStockInH
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                            'COGS Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmCOGS
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                        End If

                    ElseIf TransTyp = 7 Then 'Sales Order(7)

                        If JournItmTyp = 1 Then 'Service

                            'Posting for Item's Income Account
                            .DrCrID = 2
                            Call .NewPosting()

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Posting for Item's Income Account
                            .DrCrID = 2
                            Call .NewPosting()

                            'Stock Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmStockInH
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                            'COGS Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmCOGS
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                        End If

                    ElseIf TransTyp = 11 Then 'Credit Memo

                        If JournItmTyp = 1 Then 'Service

                            'Posting for Item's Income Account
                            .DrCrID = 1
                            Call .NewPosting()

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Posting for Item's Income Account
                            .DrCrID = 1
                            Call .NewPosting()

                            'Stock Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmStockInH
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                            'COGS Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmCOGS
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                        End If

                        ''SUPPLIER
                    ElseIf TransTyp = 2 Then 'PO

                        If JournItmTyp = 1 Then 'Service

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Stock Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmStockInH
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                            'COGS Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmCOGS
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                        End If

                    ElseIf TransTyp = 4 Then 'Bill

                        If JournItmTyp = 1 Then 'Service

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Stock Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmStockInH
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                            'COGS Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmCOGS
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                        End If

                    ElseIf TransTyp = 14 Then 'Cash Purchase

                        If JournItmTyp = 1 Then 'Service

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Bank/AR Account details
                            .Amount = JournItmSP 'Selling Price
                            .AccountID = JournItmBank 'Bank/Cash Account
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                            'Stock Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmStockInH
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                        End If

                    ElseIf TransTyp = 12 Then 'Debit Note 

                        If JournItmTyp = 1 Then 'Service

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Stock Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmStockInH
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                            'COGS Account details
                            .Amount = JournItmCost
                            .AccountID = JournItmCOGS
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                        End If

                    ElseIf TransTyp = 21 Then 'Cheque

                        If JournItmTyp = 1 Then 'Service

                            'Posting for Item's Income Account
                            .DrCrID = 1 'Debit Income
                            Call .NewPosting()

                        ElseIf JournItmTyp = 2 Then 'Stock-Part

                            'Stock Account details
                            .AccountID = JournItmStockInH
                            .DrCrID = 1 'Debit Stock
                            Call .NewPosting()

                        End If

                    End If

                    'posting the TAX
                    If TaxAmt > 0.0 Then

                        .Amount = TaxAmt
                        .AccountID = 1 'the TaxControl Account
                        .Description = "Memo for Tax on : " & TaxableAmt
                        Call .NewPosting() 'Posting for Tax

                    End If

                End If

                '' ***************  ACTPOSTING CODE ENDS HERE  **************

            End With

        Next

    End Sub

    Private Sub PLSave(ByVal JID As Integer, ByVal PassedJID As Integer, ByVal JNo As String)

        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
        Dim MyPLRow As MainDataSet.JournalPLRow
        Dim MyPLArray As Array = Me.MyDataSet.JournalPL.Select("JournalID = " & JID)

        'loop them in the table records
        For Each MyPLRow In MyPLArray

            Dim TaxAmt As Double

            Dim m_TypedDataSet As New TypedDataset
            With m_TypedDataSet

                .StaffID = LoginStaffID
                .JournalID = PassedJID
                .AccountID = MyPLRow.AccountID
                .Description = MyPLRow.Description
                .Amount = MyPLRow.Amount
                .TaxID = MyPLRow.TaxID
                .TaxAmt = MyPLRow.TaxAmt
                TaxAmt = MyPLRow.TaxAmt
                .DrCrID = MyPLRow.DrCrID
                .LastUpdated = Date.Now()
                .JournalNo = JNo

                .SupplierID = GetSupplierID
                .CustomerID = GetCustomerID
                '.TenantID = GetTenantID
                '.LandlordID = GetLandlordID
                .NameID = GetNameID
                .TableID = GetTableID
                .TableName = GetTableName

                Call .JournalPLAdd()

                .JournalPLID = .PLNewID
                .JournalBSID = 0

                '' ***************  ACTPOSTING CODE BEGINS HERE  **************

                If _Posting = True Then

                    'call posting procedure
                    Call .NewPosting()

                    'posting the TAX
                    If TaxAmt > 0.0 Then

                        .Amount = TaxAmt
                        .AccountID = 1 'the TaxControl Account
                        .Description = "Memo for Tax on : " & TaxableAmt
                        Call .NewPosting() 'Posting for Tax

                    End If

                End If

                '' ***************  ACTPOSTING CODE ENDS HERE  **************

            End With

        Next

    End Sub

    Private Sub AssignTransType(ByVal TrnsTyp As Integer)

        Select Case TrnsTyp

            Case 1 'Invoice/Demand Notes

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                JournNoGen = "Inv "

            Case 2 'Purchase Orders

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                JournNoGen = "PO "

            Case 4 'Bills

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                JournNoGen = "Bill "

            Case 6 'Item Receipt

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                JournNoGen = "Rcp "

            Case 21 'Cheque

                OperationID = 1 'Add

                'Assign Values
                _Posting = True 'Account Posting
                _ClosedFY = False 'Closed FY
                JournNoGen = "Chq "

        End Select

    End Sub


    Private Sub FormsListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FormsListBox.SelectedIndexChanged

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = Me.FormsListBox.SelectedItem Then
                ChildForm.BringToFront()
            End If
        Next

    End Sub

    Private Sub MainSplitContainer_SplitterMoved(ByVal sender As System.Object, ByVal e As System.Windows.Forms.SplitterEventArgs) Handles MainSplitContainer.SplitterMoved

        'For Each ChildForm As Form In Me.MdiChildren
        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            ChildForm.WindowState = FormWindowState.Normal ' first reset to normal
            ChildForm.WindowState = FormWindowState.Maximized  ' then maximise
            'ChildForm.Dock = DockStyle.Fill
        Next

    End Sub

#End Region

#Region "Menu Buttons"

#Region "File"

    Private Sub ExitToolsStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ExitToolStripMenuItem.Click
        Global.System.Windows.Forms.Application.Exit()
    End Sub

    Private Sub UserAccountToolStripMenuItemOLD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        UserAccount.ShowDialog()

    End Sub

    Private Sub SwitchUserToolStripMenuItemOLD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim frm As DialogResult = MessageBox.Show("This action will log out the current user." & vbCr & vbCr & _
        "Are you sure you want to continue?", "Change current login", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If frm = Windows.Forms.DialogResult.Yes Then
            LoginSuccess = False
            LoginAttempts = 3
            Call LoginUser()
        Else
            Return
        End If

    End Sub

#End Region

#Region "Company"

    Private Sub CompanyInfoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyInfoToolStripMenuItem.Click

        Call CompanyInfo()

    End Sub

    Private Sub ChartOfAccountsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChartOfAccountsToolStripMenuItem.Click

        AccountsList.Close()

        With AccountsList

            '.AccountsBindingSource.Filter = "CompanyID =" & MyCompanyID & "OR  CompanyID = 0"
            .Text = " Chart of Accounts"

        End With

        Call OpenChildForm(AccountsList)

    End Sub

    Private Sub ItemsListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemsListToolStripMenuItem.Click

        ItemsList.Close()
        Call OpenChildForm(ItemsList)

    End Sub

    Private Sub StockItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockItemsToolStripMenuItem.Click

        'Check the Application Selection
        If appInventory = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy Inventory to access this module!" & vbCrLf & _
                            "Do you want to buy now?", "Mambo Software", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If Result = Windows.Forms.DialogResult.Yes Then
                Try
                    Process.Start("http://mambosoftware.com/products")
                Catch ex As Exception
                    MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                End Try
            End If
            Exit Sub
        End If

        ItemStock.Close()
        Call OpenChildForm(ItemStock)

    End Sub

    Private Sub ClassOfTransactionsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClassOfTransactionsToolStripMenuItem.Click

        ClassOfTransList.Close()
        Call OpenChildForm(ClassOfTransList)

    End Sub

    Private Sub TitleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleToolStripMenuItem.Click

        TitleList.Close()
        Call OpenChildForm(TitleList)

    End Sub

    Private Sub CapitalisationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        OperationID = 1 'Add
        'Assign Values
        _TableID = 0
        _TransType = 16 'Capitalisation
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Capitalisation"
        JournNoGen = "Cap "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub DepreciationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        OperationID = 1 'Add
        'Assign Values
        _TableID = 0
        _TransType = 17 'Amortisation
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Amortisation"
        JournNoGen = "Am "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub CapitalisationsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.StatusLabel.Text = "Capitalisations ... "

        Dim CurTitleNam As String = " Capitalisations"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 0
        _TransType = 16 'Capitalisation
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Capitalisation"
        JournNoGen = "Cap "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "TransTypeID = 16 And Opening = False And CompanyID =" & MyCompanyID
            .Text = " Capitalisations"
            .JournalDataGridTableID.Visible = False

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub DepreciationsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.StatusLabel.Text = "Depreciations ... "

        Dim CurTitleNam As String = " Depreciations"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 0
        _TransType = 17 'Amortisation
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Amortisation"
        JournNoGen = "Am "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "TransTypeID = 17 And CompanyID =" & MyCompanyID
            .Text = " Depreciations"
            .JournalDataGridTableID.Visible = False

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub SetupUsersToolStripMenuItemOLD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        UsersList.Close()
        Call OpenChildForm(UsersList)

    End Sub

    Private Sub OtherClientsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        OtherList.Close()
        Call OpenChildForm(OtherList)

    End Sub

#End Region

#Region "Customer"

    ''' <summary>
    ''' Customer Transactions
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CreateQuotationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1
        _TransType = 20 'Estimate
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Quotation"
        JournNoGen = "Est "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub CreateInvoiceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CreateInvoiceToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1
        _TransType = 1 'Invoice
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Pledges Entry"
        JournNoGen = "Inv "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub IssueCreditMemoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IssueCreditMemoToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1
        _TransType = 11 'Credit Memo
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Reversal of Contribution"
        JournNoGen = "CrM "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub MakeSalesOrderToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1
        _TransType = 7 'Sales Order
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Sales Order"
        JournNoGen = "SO "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub MakeCashSaleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MakeCashSaleToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1
        _TransType = 8 'Cash Sales
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Tithes && Offerings Entry"
        JournNoGen = "CR "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub RecievePaymentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecievePaymentToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1

        _TransType = 5 'Recieve Payment
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Receipt on Pledges"
        JournNoGen = "RP "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub MakeRefundToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MakeRefundToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1

        _TransType = 22 'Make Refund
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Contribution Reimbursement"
        JournNoGen = "MR "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub CustomerStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerStatementToolStripMenuItem.Click

        MySelectRslt = 0
        rptInKindSelectID = 5
        SelectCustomer.ShowDialog()

        If MySelectRslt = 1 Then

            frmCustomerStatement.Close()

            ''call the form with the report
            Call OpenChildForm(frmCustomerStatement)

            Me.StatusLabel.Text = "Customer Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectCustomer = Nothing

    End Sub

    Private Sub CashSaleStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashSaleStatementToolStripMenuItem.Click

        MySelectRslt = 0
        rptInkind = False
        SelectMultCustomer.ShowDialog()

        If MySelectRslt = 1 Then

            frmCashSale.Close()

            ''call the form with the report
            Call OpenChildForm(frmCashSale)

            Me.StatusLabel.Text = "Cash Sale Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectMultCustomer = Nothing

    End Sub

    'Customer Transactions Lists
    Private Sub QuotationsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.StatusLabel.Text = "Quotations ... "

        Dim CurTitleNam As String = " Quotations"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 20 'Estimate
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Quotation"
        JournNoGen = "Est "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen


            .dgridTotalAmt.HeaderText = "Amount"
            .JournalDataGridTableID.Visible = False

            .dgridName.Visible = True
            .dgridName.HeaderText = "Customer"

            'TODO: Filter the Records based on the user Privilege

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 20 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Quotations"
            .dgridJournalNo.HeaderText = "Ref. No"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub InvoicesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InvoicesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Invoices ... "

        Dim CurTitleNam As String = " Invoices"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 1 'Invoice
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Invoice"
        JournNoGen = "Inv"

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .dgridTotalAmt.HeaderText = "Amount Invoiced"
            .JournalDataGridTableID.Visible = False

            .dgridName.Visible = True
            .dgridName.HeaderText = "Customer"

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 1 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Invoices"
            .dgridJournalNo.HeaderText = "Invoice No"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub CreditMemosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CreditMemosToolStripMenuItem.Click

        Me.StatusLabel.Text = "Credit Memo ... "

        Dim CurTitleNam As String = " Credit Memos Issued"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 11 'Credit Memo
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Credit Memo"
        JournNoGen = "CrM "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .dgridTotalAmt.HeaderText = "Amount"
            .JournalDataGridTableID.Visible = False

            .dgridName.Visible = True
            .dgridName.HeaderText = "Customer"

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 11 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Credit Memos Issued"
            .dgridJournalNo.HeaderText = "Ref. No"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub SalesOrdersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.StatusLabel.Text = "Recieved Orders ... "

        Dim CurTitleNam As String = " Credit Memos Issued"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1
        _TransType = 7 'Sales Order
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Sales Order"
        JournNoGen = "SO "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .dgridTotalAmt.HeaderText = "Amount"
            .JournalDataGridTableID.Visible = False

            .dgridName.Visible = True
            .dgridName.HeaderText = "Customer"


            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 7 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Recieved Orders"
            .dgridJournalNo.HeaderText = "Order No"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub CashSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashSalesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Tithes & COntributions ... "

        Dim CurTitleNam As String = " Tithes & COntributions"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 8 'Cash Sales
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Tithes & COntributions"
        JournNoGen = "CS "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .dgridTotalAmt.HeaderText = "Amount"
            .JournalDataGridTableID.Visible = False

            .dgridName.Visible = True
            .dgridName.HeaderText = "Member"

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Direct Receipts"
            .dgridJournalNo.HeaderText = "Receipt No"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub RecievedPaymentsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecievedPaymentsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Receipts on Account ... "

        Dim CurTitleNam As String = " Receipts on Account"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 5 'Receive Payment
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Receipt on Account"
        JournNoGen = "RP "

        Dim frm As New JournalList

        With frm

            If RoleID = 1 Then .ReverseButton.Visible = True

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 5 And TableID = 1 And CompanyID =" & MyCompanyID
            .EditButton.Visible = False
            .CloneButton.Visible = False
            .Text = " Receipts on Account"

            .dgridJournalNo.HeaderText = "Ref. No"
            .dgridCredits.Visible = True
            .dgridCreditsBF.Visible = True

            .dgridTotalAmt.HeaderText = "Amount Received"
            .JournalDataGridTableID.Visible = False

            .dgridisReversed.Visible = True
            '.dgridisReverse.Visible = True

            .dgridName.Visible = True
            .dgridName.HeaderText = "Client"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub NewCustomerToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewCustomerToolStripMenuItem.Click

        Call AddMember()

    End Sub

    Private Sub NewCustomerToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewCustomerToolStripMenuItem1.Click

        Call AddCustomer()

    End Sub

#End Region

#Region "Supplier"

    ''Supplier Transactions
    Private Sub CreatePurchaseOrderToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CreatePurchaseOrderToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 2
        _TransType = 2 'PO
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Procurement Request (LPO)"
        JournNoGen = "PO "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub RecieveItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecieveItemsToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 2
        _TransType = 6 'Item Receipt
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Item Receipt "
        JournNoGen = "Rcp "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub RecieveBillToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecieveBillToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 2
        _TransType = 4 'Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Church Financial Obligation "
        JournNoGen = "Bill "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub PayBillToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayBillToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 2

        _TransType = 3 'Pay Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Settle Church Obligation "
        JournNoGen = "PB "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub MakeCashPurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MakeCashPurchaseToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 2
        _TransType = 14 'Cash Purchase
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Direct Ministry Expense "
        JournNoGen = "CP "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub EnterDebitNoteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnterDebitNoteToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 2
        _TransType = 12 'Debit Memo
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Expense Reversal Note"
        JournNoGen = "DrM "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub SupplierStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierStatementToolStripMenuItem.Click

        MySelectRslt = 0

        SelectSupplier.ShowDialog()

        If MySelectRslt = 1 Then
            rptInkind = False
            frmSupplierStatement.Close()

            ''call the form with the report
            Call OpenChildForm(frmSupplierStatement)

            Me.StatusLabel.Text = "Supplier Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectSupplier = Nothing

    End Sub

    Private Sub ReceiveRefundToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReceiveRefundToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 2

        _TransType = 23 'Pay Bill
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Vendor Reimbursement "
        JournNoGen = "RR "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub


    ''Supplier Transactions Lists
    Private Sub PurchaseOrdersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchaseOrdersToolStripMenuItem.Click

        Me.StatusLabel.Text = "Purchase Orders ... "

        Dim CurTitleNam As String = " Purchase Orders"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 2 'PO
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Purchase Order"
        JournNoGen = "PO "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 2 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Purchase Orders"
            .dgridJournalNo.HeaderText = "PO No"

            .dgridName.Visible = True
            .dgridName.HeaderText = "Supplier"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub RecievedItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecievedItemsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Item Receipts ... "

        Dim CurTitleNam As String = " Item Receipts"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2
        _TransType = 6 'Item Receipt
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Item Receipt "
        JournNoGen = "Rcp "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 6 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Item Receipts"
            .dgridJournalNo.HeaderText = "Receipt No"

            .dgridName.Visible = True
            .dgridName.HeaderText = "Supplier"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub RecievedBillsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RecievedBillsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Bills ... "

        Dim CurTitleNam As String = " Bills"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 4 'Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Bill "
        JournNoGen = "Bill "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 4 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Bills"
            .dgridJournalNo.HeaderText = "Bill No"
            .EditButton.Text = "Details"
            .CloneButton.Visible = False

            .dgridName.Visible = True
            .dgridName.HeaderText = "Supplier"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub BillPaymentsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BillPaymentsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Payments made ... "

        Dim CurTitleNam As String = " Payments made"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 3 'Pay Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Pay Bill "
        JournNoGen = "PB "

        Dim frm As New JournalList

        With frm

            If RoleID = 1 Then .ReverseButton.Visible = True

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 3 And TableID = 2 And CompanyID =" & MyCompanyID
            .EditButton.Visible = False
            .CloneButton.Visible = False
            .Text = " Payments made"
            .dgridJournalNo.HeaderText = "Ref. No"

            .dgridTotalAmt.HeaderText = "Amount Received"
            .JournalDataGridTableID.Visible = False

            .dgridisReversed.Visible = True
            '.dgridisReverse.Visible = True

            .dgridName.Visible = True
            .dgridName.HeaderText = "Supplier"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub CashPurchasesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashPurchasesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Direct Expenses ... "

        Dim CurTitleNam As String = " Direct Expenses"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 14 'Cash Purchase
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Cash Purchase "
        JournNoGen = "CP "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 14 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Direct Expenses"
            .dgridJournalNo.HeaderText = "Ref. No"

            .dgridName.Visible = False
            .dgridName.HeaderText = "Supplier/Department"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub DebitNotesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DebitNotesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Debit Memo ... "

        Dim CurTitleNam As String = " Debit Memos Issued"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 12 'Debit Memo
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Debit Memo"
        JournNoGen = "DrM "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 12 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Debit Memos Issued"
            .dgridJournalNo.HeaderText = "Ref. No"

            .dgridName.Visible = True
            .dgridName.HeaderText = "Supplier"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub NewSupplierToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewSupplierToolStripMenuItem.Click

        SupplierDialog.Close()
        Call OpenChildForm(SupplierDialog)

    End Sub

#End Region

#Region "Bank"

    ''Bank Transactions
    Private Sub WriteChequeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TransType = 21 'Write Cheque
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Write Cheque "
        JournNoGen = "Chq "

        Call AddJournal()
        Call RefreshJournalList()


        'Dim OldClientCat As Integer = ClientCat
        'ClientCat = 3

        'Clientresult = 0

        'ClientSelect.ShowDialog()

        'If Clientresult = 1 Then

        '    _ClntID = 0
        '    _ActID = 0

        '    OperationID = 1 'Add

        '    'Assign Values
        '    _TransType = 21 'Write Cheque
        '    _JCrDrID = 2 'Credit
        '    _JDCrDrID = 1 'Debit
        '    _Posting = True 'Account Posting
        '    _ClosedFY = False 'Closed FY
        '    Journ = "Write Cheque "
        '    JournNoGen = "Chq "

        '    ClientCat = OldClientCat

        '    Call AddJournal()
        '    Call RefreshJournalList()

        'Else
        '    Me.MainStatusLabel.Text = "Operation Canceled..."
        '    ClientCat = OldClientCat
        'End If

    End Sub

    Private Sub BankTransferToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankTransferToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 0
        _TransType = 10 'Bank Transfer
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Bank Transfer"
        JournNoGen = "MT "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub BankReconciliationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankReconciliationToolStripMenuItem.Click

        Dim MyAcc As Integer = 0
        Call BeginReconciliation(MyAcc)
        Me.StatusLabel.Text = "Bank reconiliation ... "

    End Sub

    Private Sub BankStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankStatementToolStripMenuItem.Click

        Try

            rptDateSelectRlt = 0
            SelectBank.Text = "Bank Statement"
            SelectBank.YearLabel.Text = "Bank"

            SelectBank.ShowDialog()

            If MySelectRslt = 1 Then

                frmBankStatement.Close()

                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmBankStatement)

                Me.StatusLabel.Text = "Bank Statement for the Period " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    ''Bank Transactions Lists
    Private Sub WrittenChequesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WrittenChequesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Fund Remittances ... "

        Dim CurTitleNam As String = " Fund Remittances ..."

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        ClientCat = 3
        'Assign Values
        _TransType = 21 'Write Cheque
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Write Cheque "
        JournNoGen = "Chq "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 30 And CompanyID =" & MyCompanyID
            .Text = " Funds Remitted"
            .dgridJournalNo.HeaderText = "Ref No"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub BankTransfersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankTransfersToolStripMenuItem.Click

        Me.StatusLabel.Text = "Bank Transfers ... "

        Dim CurTitleNam As String = " Bank Transfers"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 0
        _TransType = 10 'Bank Transfer
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Bank Transfers/Withdrawals"
        JournNoGen = "MT "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 10 And CompanyID =" & MyCompanyID
            .Text = " Bank Transfers/Withdrawals"
            .dgridJournalNo.HeaderText = "Ref. No"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub BankReconciliationsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankReconciliationsToolStripMenuItem.Click

        ReconciliationList.Close()
        Call OpenChildForm(ReconciliationList)

    End Sub

    Private Sub BankAccountListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankAccountListToolStripMenuItem.Click

        AccountsList.Close()

        With AccountsList

            .AcTypeID = 6
            .isBank = True
            .AccountsBindingSource.Filter = "AccountTypeID = 6" 'OR CompanyID = " & MyCompanyID & " And AccountTypeID = 6"
            .Text = " Bank Accounts"

        End With

        Call OpenChildForm(AccountsList)

    End Sub

#End Region

#Region "Archived Records"

    'Customers
    Private Sub ArchiveQuotationsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveQuotationsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Quotations ... "

        Dim CurTitleNam As String = " Quotations"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 20 'Estimate
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Quotation"
        JournNoGen = "Est "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            'TODO: Filter the Records based on the user Privilege

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 20 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Quotations"
            .dgridJournalNo.HeaderText = "Ref. No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveInvoicesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveInvoicesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Invoices ... "

        Dim CurTitleNam As String = " Invoices"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 1 'Invoice
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Invoice"
        JournNoGen = "Inv"

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 1 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Invoices"
            .dgridJournalNo.HeaderText = "Invoice No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveCreditMemosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveCreditMemosToolStripMenuItem.Click

        Me.StatusLabel.Text = "Credit Memo ... "

        Dim CurTitleNam As String = " Credit Memos Issued"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 11 'Credit Memo
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Credit Memo"
        JournNoGen = "CrM "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 11 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Credit Memos Issued"
            .dgridJournalNo.HeaderText = "Ref. No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveSalesOrdersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveSalesOrdersToolStripMenuItem.Click

        Me.StatusLabel.Text = "Recieved Orders ... "

        Dim CurTitleNam As String = " Recieved Orders"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1
        _TransType = 7 'Sales Order
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Sales Order"
        JournNoGen = "SO "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 7 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Recieved Orders"
            .dgridJournalNo.HeaderText = "Order No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveCashSalesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveCashSalesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Cash Sales ... "

        Dim CurTitleNam As String = " Cash Sales"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 8 'Cash Sales
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Cash Sales"
        JournNoGen = "CS "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 8 And TableID = 1 And CompanyID =" & MyCompanyID
            .Text = " Cash Sales"
            .dgridJournalNo.HeaderText = "Sales No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveRecievedPaymentsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveRecievedPaymentsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Payments Recieved ... "

        Dim CurTitleNam As String = " Payments Recieved"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 1 'Customer
        _TransType = 5 'Recieve Payment
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Recieve Payment"
        JournNoGen = "RP "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 5 And TableID = 1 And CompanyID =" & MyCompanyID
            .EditButton.Visible = False
            .CloneButton.Visible = False
            .Text = " Payments Recieved"
            .dgridJournalNo.HeaderText = "Ref. No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub


    'Suppliers
    Private Sub ArchivePurchaseOrdersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchivePurchaseOrdersToolStripMenuItem.Click

        Me.StatusLabel.Text = "Purchase Orders ... "

        Dim CurTitleNam As String = " Purchase Orders"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 2 'PO
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Purchase Order"
        JournNoGen = "PO "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 2 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Purchase Orders"
            .dgridJournalNo.HeaderText = "PO No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveRecievedItemsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveRecievedItemsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Item Receipts ... "

        Dim CurTitleNam As String = " Item Receipts"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2
        _TransType = 6 'Item Receipt
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Item Receipt "
        JournNoGen = "Rcp "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 6 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Item Receipts"
            .dgridJournalNo.HeaderText = "Receipt No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveRecievedBillsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveRecievedBillsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Bills ... "

        Dim CurTitleNam As String = " Bills"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 4 'Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = False 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Bill "
        JournNoGen = "Bill "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 4 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Bills"
            .dgridJournalNo.HeaderText = "Bill No"

            .EditButton.Text = "Details"
            .CloneButton.Visible = False

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveBillPaymentsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveBillPaymentsToolStripMenuItem.Click

        Me.StatusLabel.Text = "Payments made ... "

        Dim CurTitleNam As String = " Payments made"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 3 'Pay Bill
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Pay Bill "
        JournNoGen = "PB "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 3 And TableID = 2 And CompanyID =" & MyCompanyID
            .EditButton.Visible = False
            .CloneButton.Visible = False
            .Text = " Payments made"
            .dgridJournalNo.HeaderText = "Ref. No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveCashPurchasesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveCashPurchasesToolStripMenuItem.Click

        Me.StatusLabel.Text = "Cash Purchases ... "

        Dim CurTitleNam As String = " Cash Purchases"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 14 'Cash Purchase
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Cash Purchase "
        JournNoGen = "CP "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 14 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Cash Purchases"
            .dgridJournalNo.HeaderText = "Ref. No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub ArchiveDebitMemosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ArchiveDebitMemosToolStripMenuItem.Click

        Me.StatusLabel.Text = "Debit Memo ... "

        Dim CurTitleNam As String = " Debit Memos Issued"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 2 'Supplier
        _TransType = 12 'Debit Memo
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Debit Memo"
        JournNoGen = "DrM "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 12 And TableID = 2 And CompanyID =" & MyCompanyID
            .Text = " Debit Memos Issued"
            .dgridJournalNo.HeaderText = "Ref. No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub


    'Banking
    Private Sub BankTransfersToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankTransfersToolStripMenuItem1.Click

        Me.StatusLabel.Text = "Bank Transfers ... "

        Dim CurTitleNam As String = " Bank Transfers"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        'Assign Values
        _TableID = 0
        _TransType = 10 'Bank Transfer
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Bank Transfer"
        JournNoGen = "MT "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 10 And CompanyID =" & MyCompanyID
            .Text = " Bank Transfers"
            .dgridJournalNo.HeaderText = "Ref. No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

    Private Sub WrittenChequeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WrittenChequeToolStripMenuItem.Click

        Me.StatusLabel.Text = "Cheques Written ... "

        Dim CurTitleNam As String = " Cheques Written"

        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                Me.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        ClientCat = 3
        'Assign Values
        _TransType = 21 'Write Cheque
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Write Cheque "
        JournNoGen = "Chq "

        Dim frm As New JournalList

        With frm

            ._jTableID = _TableID
            ._jTransType = _TransType
            ._jJCrDrID = _JCrDrID
            ._jJDCrDrID = _JDCrDrID
            ._jPosting = _Posting
            ._jClosedFY = _ClosedFY
            .jJourn = Journ
            .jJournNoGen = JournNoGen

            .JournalBindingSource.Filter = "Active = 0 And TransTypeID = 21 And CompanyID =" & MyCompanyID
            .Text = " Cheques Written"
            .dgridJournalNo.HeaderText = "Cheque No"

            .AddButton.Visible = False
            .CloneButton.Visible = False
            .EditButton.Location = New Point(5, 12)
            .EditButton.Text = "Details"

        End With

        Call OpenChildForm(frm)

    End Sub

#End Region

#Region "Reports"

    Private Sub LiabilitiesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Try

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub TrialBalanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TrialBalanceToolStripMenuItem.Click


        Try

            rptDateSelectRlt = 0

            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmTrialBalance.Close()

                ''call the form with the report
                Call OpenChildForm(frmTrialBalance)

                Me.StatusLabel.Text = "Trial Balance as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub IncomeStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IncomeStatementToolStripMenuItem.Click

        frmPnLsingle.Close()
        Call OpenChildForm(frmPnLsingle)

        'Try

        '    rptDateSelectRlt = 0

        '    SelectDate.ShowDialog()

        '    If rptDateSelectRlt = 1 Then

        '        frmPnLsingle.Close()

        '        ''call the form with the report
        '        Call OpenChildForm(frmPnLsingle)

        '        Me.StatusLabel.Text = "Income Statement as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
        '    Else
        '        Me.StatusLabel.Text = "Operation Canceled..."
        '    End If

        'Catch ex As Exception
        '    MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        'End Try

    End Sub

    Private Sub BalanceSheetToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BalanceSheetToolStripMenuItem.Click


        frmBalanceSheet.Close()
        Call OpenChildForm(frmBalanceSheet)

        'Try

        '    rptDateSelectRlt = 0

        '    SelectDate.ShowDialog()

        '    If rptDateSelectRlt = 1 Then

        '        'Close the Report Form if open before opening
        '        frmBalanceSheet.Close()

        '        'call the form with the report
        '        'The parameters and Datasource settings is done 
        '        'on the report form load
        '        Call OpenChildForm(frmBalanceSheet)

        '        Me.StatusLabel.Text = "Balance Sheet as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")

        '    Else ' The report loading is canceled
        '        Me.StatusLabel.Text = "Operation Canceled..."
        '    End If

        'Catch ex As Exception
        '    MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        'End Try

    End Sub

    Private Sub CashFlowStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashFlowStatementToolStripMenuItem.Click

        frmDailyCashflowStatement.Close()
        Call OpenChildForm(frmDailyCashflowStatement)

    End Sub

    Private Sub TaxStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TaxStatementToolStripMenuItem.Click


        Try

            rptDateSelectRlt = 0
            rptInKindSelectID = 5
            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmTaxStatement.Close()

                ''call the form with the report
                Call OpenChildForm(frmTaxStatement)

                Me.StatusLabel.Text = "Tax Statement as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub AuditTrailToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AuditTrailToolStripMenuItem.Click

        Try

            rptDateSelectRlt = 0

            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmAuditTrail.Close()

                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmAuditTrail)

                Me.StatusLabel.Text = "Audit Trail as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub BudgetVarianceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BudgetVarianceToolStripMenuItem.Click

        Try

            frmVarianceAnalysis.Close()
            Call OpenChildForm(frmVarianceAnalysis)

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

#End Region

#Region "Tools"

    Private Sub CalculatorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CalculatorToolStripMenuItem.Click

        Dim PathFound As Boolean = False

        'Check the Path 
        Dim MyPath As String = "C:\WINDOWS\system32\calc.exe" 'Dir C: Default
        Dim MyDir As String = System.IO.Path.GetDirectoryName(MyPath)
        If System.IO.Directory.Exists(MyDir) = True Then
            PathFound = True
        Else 'Dir D:
            MyPath = "D:\WINDOWS\system32\calc.exe"
            MyDir = System.IO.Path.GetDirectoryName(MyPath)
            If System.IO.Directory.Exists(MyDir) = True Then
                PathFound = True
            Else 'Dir E:
                MyPath = "E:\WINDOWS\system32\calc.exe"
                MyDir = System.IO.Path.GetDirectoryName(MyPath)
                If System.IO.Directory.Exists(MyDir) = True Then
                    PathFound = True
                Else 'Dir F:
                    MyPath = "F:\WINDOWS\system32\calc.exe"
                    MyDir = System.IO.Path.GetDirectoryName(MyPath)
                    If System.IO.Directory.Exists(MyDir) = True Then
                        PathFound = True
                    Else 'Dir G:
                        MyPath = "G:\WINDOWS\system32\calc.exe"
                        MyDir = System.IO.Path.GetDirectoryName(MyPath)
                        If System.IO.Directory.Exists(MyDir) = True Then
                            PathFound = True
                        End If

                    End If

                End If

            End If

        End If

        If PathFound = True Then
            Dim p As Process = Process.Start(MyPath)
        End If

    End Sub

#End Region

#Region "Help"

    Private Sub SalesTrackingToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim link As String = "http://www.CyberExel.com/sales tracking"
        Dim sInfo As New ProcessStartInfo(link)
        Process.Start(sInfo)

    End Sub

    Private Sub InventoryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim link As String = "http://www.CyberExel.com/Inventory"
        Dim sInfo As New ProcessStartInfo(link)
        Process.Start(sInfo)

    End Sub

    Private Sub PayrollToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim link As String = "http://www.CyberExel.com/payroll"
        Dim sInfo As New ProcessStartInfo(link)
        Process.Start(sInfo)

    End Sub

    Private Sub HRMToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim link As String = "http://www.CyberExel.com/HRM"
        Dim sInfo As New ProcessStartInfo(link)
        Process.Start(sInfo)

    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        AboutBox1.ShowDialog()
    End Sub

    Private Sub SupportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupportToolStripMenuItem.Click


        Try

            Dim link As String = "http://www.MamboSoftware.com/support"
            Dim sInfo As New ProcessStartInfo(link)
            Process.Start(sInfo)

        Catch ex As Exception
            MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

        Dim selRows As Array = Me.MyDataSet.UserSeller.Select

        If selRows.Length > 0 Then

            For Each selRow As MainDataSet.UserSellerRow In selRows
                With selRow
                    'inform the user of the dealer contacts
                    MessageBox.Show("Your dealer and support contact is:" & vbCr & vbCr & _
            "Dealer Name   : " & .TradeName & vbCr & _
            "Contact Name : " & .Title & " " & .FirstName & " " & .Surname & " (" & .Designation & ")" & vbCr & _
            "Telephone       : " & sell & "/" & .Telephone2 & vbCr & _
            "Location          : " & .Building & ", " & .Country & vbCr & _
            "Email Address  : " & .Email & vbCr & _
            "Website           : " & .Website & vbCr & vbCr & _
            "This information is available in the " & My.Application.Info.Title & "'s Help menu", _
            "Support Centre Details", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly, False)
                    Exit For
                End With
            Next

        Else

            Dim result As DialogResult = _
            MessageBox.Show("You have not yet registered your dealer's contacts" & vbCr & vbCr & _
            "Would you like to register now?", "Missing Dealer", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)

            If result = Windows.Forms.DialogResult.Yes Then

                ' Dim frm As New Registration
                Registration.VendorGroupBox.Visible = True
                Registration.ShowDialog()

            End If

        End If


    End Sub

    Private Sub UpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateToolStripMenuItem.Click

        Try

            Call msOnlineUpdate.UpdateStatus()

        Catch ex As Exception
            MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub ActivationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivationToolStripMenuItem.Click

        Call RegStatus()
        Call LoadValidation()

    End Sub

#End Region

#End Region

#Region "Left Navigate"

    Private Sub CustomersButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MembersButton.Click

        MemberList.Close()
        Call OpenChildForm(MemberList)

    End Sub

    Private Sub CustomerButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerButton.Click

        CustomerList.Close()
        Call OpenChildForm(CustomerList)

    End Sub

    Private Sub SuppliersButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SuppliersButton.Click

        SupplierList.Close()
        Call OpenChildForm(SupplierList)

    End Sub

    Private Sub EmployeesButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeesButton.Click

        EmployeeList.Close()
        Call OpenChildForm(EmployeeList)

    End Sub

    Private Sub CompanyButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyButton.Click

        CompanyForm.Close()
        Call OpenChildForm(CompanyForm)

    End Sub

    Private Sub ReportsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportsButton.Click
        If LoginSuccess Then
            frmBackOffice.Close()
            Call OpenChildForm(frmBackOffice)

        End If

    End Sub

    Private Sub BankingButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankingButton.Click

        AccountsList.Close()

        With AccountsList

            .AccountsBindingSource.Filter = "AccountTypeID = 6"
            .Text = " Bank Accounts"

        End With

        Call OpenChildForm(AccountsList)

    End Sub

#End Region

#Region "Employee"

    Private Sub PayslipsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayslipsToolStripMenuItem.Click

        PaySlipItemsList.Close()
        Call OpenChildForm(PaySlipItemsList)

    End Sub

    Private Sub PaySalariesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PaySalariesToolStripMenuItem.Click

        SalaryPaymentWizard.Close()
        Call OpenChildForm(SalaryPaymentWizard)

    End Sub

    Private Sub EmployeePaySummaryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeePaySummaryToolStripMenuItem.Click

        Try

            MySelectRslt = 0

            SelectPayrollPeriod.ShowDialog()

            If MySelectRslt = 1 Then

                frmPayslipList.Close()

                ''call the form with the report
                Call OpenChildForm(frmPayslipList)

                Me.StatusLabel.Text = "Employee pay Summary "

            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

        SelectPayrollPeriod = Nothing

    End Sub

    Private Sub PayrollReportsToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollReportsToolStripMenuItem1.Click

        If Not ReportForm Is Nothing Then ReportForm.Close()
        Call OpenChildForm(ReportForm)

    End Sub

    Private Sub EmployeeListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeListToolStripMenuItem.Click

        EmployeeList.Close()
        Call OpenChildForm(EmployeeList)

    End Sub

    Private Sub NewEmployeeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewEmployeeToolStripMenuItem.Click

        Call AddEmployee()

    End Sub

    Private Sub PayrollOptionsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollOptionsToolStripMenuItem.Click

        PayrollOptions.Close()
        Call OpenChildForm(PayrollOptions)

    End Sub

    Private Sub LeaveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveToolStripMenuItem.Click

        LeaveAppList.Close()
        Call OpenChildForm(LeaveAppList)

    End Sub

    Private Sub EquipmentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EquipmentToolStripMenuItem.Click

        EquipmentList.Close()
        Call OpenChildForm(EquipmentList)

    End Sub

    Private Sub AssignmentsTasksToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssignmentsTasksToolStripMenuItem.Click

        AssignmentsList.Close()
        Call OpenChildForm(AssignmentsList)

    End Sub

    Private Sub EmployeeNotesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeNotesToolStripMenuItem.Click

    End Sub

    Private Sub VacanciesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VacanciesToolStripMenuItem.Click

        Call OpenChildForm(VacancyList)

    End Sub

#End Region


#Region "Others"

    Private Sub ReminderListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ReminderListBox.DoubleClick

        If ReminderListBox.Items.Count > 0 Then

            ScheduleList.Close()

            With ScheduleList

                .SchedulerBindingSource.Filter = "CompanyID = " & MyCompanyID & "And Starts <='" & Date.Today() & "'" & "And Ends >='" & Date.Today() & "'"

            End With

            Call OpenChildForm(ScheduleList)

        End If

    End Sub

    Private Sub ReminderListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReminderListBox.SelectedIndexChanged

        Dim RemText As String = ReminderListBox.Text

    End Sub

    Private Sub CloseAndContinueToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseAndContinueToolStripMenuItem.Click

        FYDone = False
        FYReady = True
        Call FYCheck()

        If FYReady = False Then
            Me.StatusLabel.Text = "Year End date is not yet"
            Exit Sub
        End If

        If FYDone = True Then
            Me.StatusLabel.Text = "Year End is Already done"
            Exit Sub
        End If

        Me.StatusLabel.Text = "Please wait 'Year End' Process to complete..."

        Dim result As DialogResult
        result = MessageBox.Show("This will do the Year End and Delete the old Records! Do you want to continue?  ", "Year End", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = Windows.Forms.DialogResult.Yes Then

            Me.StatusLabel.Text = "Please wait 'Year End' Process to complete..."
            Me.Cursor = Cursors.WaitCursor
            Call YrEnd_Delete()
            Call UpdateFYEndDate()
            Me.Cursor = Cursors.Default
        End If

    End Sub

    Private Sub CloseAndArchiveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseAndArchiveToolStripMenuItem.Click

        FYDone = False
        FYReady = True
        Call FYCheck()


        If FYReady = False Then
            Me.StatusLabel.Text = "Year End date is not yet"
            Exit Sub
        End If

        If FYDone = True Then
            Me.StatusLabel.Text = "Year End is Already done"
            Exit Sub
        End If

        Me.StatusLabel.Text = "Please wait 'Year End' Process to complete..."

        Dim result As DialogResult
        result = MessageBox.Show("This will do the Year End and Deactive the old Records! Do you want to continue?  ", "Year End", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = Windows.Forms.DialogResult.Yes Then

            Me.StatusLabel.Text = "Please wait 'Year End' Process to complete..."

            Me.Cursor = Cursors.WaitCursor
            Call YrEnd_Archive()
            Call UpdateFYEndDate()
            Me.Cursor = Cursors.Default
        Else
            Me.StatusLabel.Text = "Ready"
        End If

    End Sub

    Private Sub FYCheck()

        Dim FYMonth As Integer
        Dim FYDay As Integer
        Dim TodayMonth As Integer = Month(Date.Today())
        Dim TodayDay As Integer = Microsoft.VisualBasic.DateAndTime.Day(Date.Today())
        Dim TodayYr As Integer = Year(Date.Today)

        Dim MyCount As Integer = 0

        'Get the Company Year End Date
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Dim CoInfoRow As MainDataSet.CompanyInfoRow
        For Each CoInfoRow In Me.MyDataSet.CompanyInfo.Select("companyID =" & MyCompanyID)
            MyCount += 1 'Increament count
            FYMonth = Month(CoInfoRow.FYEnd)
            FYDay = Microsoft.VisualBasic.DateAndTime.Day(CoInfoRow.FYEnd)
        Next
        Dim MyFYDate As Date
        Dim GetFYDate As Date = "#" & FYMonth & "/" & FYDay & "/" & TodayYr & "#"
        MyFYDate = CDate(GetFYDate)

        If FYMonth = TodayMonth Then
            If TodayDay >= FYDay Then
                FYReady = True
            Else
                FYReady = False
                Exit Sub
            End If

        ElseIf TodayMonth > FYMonth Then
            FYReady = True
        ElseIf TodayMonth < FYMonth Then
            FYReady = False
            Exit Sub
        End If

        Me.FYEndTableAdapter.Fill(Me.MyDataSet.FYEnd)
        Dim FYRow As MainDataSet.FYEndRow
        Dim FYArray As Array = Me.MyDataSet.FYEnd.Select("CompanyID=" & MyCompanyID)

        For Each FYRow In FYArray
            Dim FYDat = DateDiff(DateInterval.Month, FYRow.Dated, MyFYDate)
            If FYDat < 6 Then
                FYDone = True
                Exit For
                Exit Sub
            End If
        Next

        'FYReady = True
        'FYDone = False

    End Sub


    Private Sub BackUpProjectToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ''"C:\Documents and Settings\Japheth\My Documents\Visual Studio 2005\Projects\Inventory"
        'Dim MyFolder As String = "C:\Documents and Settings\Japheth\My Documents\Visual Studio 2005\Projects\TestMove"

        'Dim BackupFolder As String = Environment.SpecialFolder.MyMusic
        'If System.IO.Directory.Exists(MyFolder) = False Then
        'Else
        '    System.IO.Directory.Move(MyFolder, BackupFolder)
        '    System.IO.Directory()
        'End If
    End Sub

    Private Sub SwitchCompanyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SwitchCompanyToolStripMenuItem.Click

        Try

            Dim frm As New CompanySwitchBoard

            frm.ShowDialog()
            frm = Nothing

            If UserSwitched = True Then

                Call CloseListForms() 'Closes the Opened forms from the Previous company

                Call AppTitle()
                Call CheckUsers() 'Checks whether there are users for the selected company
                If UsersExist = True Then
                    Call LoginUser()
                End If



            End If

            UserSwitched = False

        Catch ex As Exception
            MsgBox("Unable to Switch the Company! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub


    Private Sub OnlineUpdateToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Call msOnlineUpdate.UpdateStatus()

    End Sub

    Private Sub StockIssuanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockIssuanceToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 8
        _TransType = 13 'Stock Issuance
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Item Issuance"
        JournNoGen = "SI "

        Call AddJournal()
        Call RefreshJournalList()

    End Sub

    Private Sub StockReturnToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StockReturnToolStripMenuItem.Click
        MessageBox.Show("To be updated later!!", "Production Department", MessageBoxButtons.OK)

        '_ClntID = 0
        '_ActID = 0

        'OperationID = 1 'Add

        ''Assign Values
        '_TableID = 8
        '_TransType = 24 'Stock Issuance
        '_JCrDrID = 2 'Credit
        '_JDCrDrID = 1 'Debit
        '_Posting = True 'Account Posting
        '_ClosedFY = False 'Closed FY
        'Journ = "Item Return"
        'JournNoGen = "IR "

        'Call AddJournal()
        'Call RefreshJournalList()

    End Sub


    Private Sub CommentsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Try

            Dim link As String = "http://www.MamboSoftware.com/support"
            Dim sInfo As New ProcessStartInfo(link)
            Process.Start(sInfo)

        Catch ex As Exception
            MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub UsersManualToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UsersManualToolStripMenuItem.Click

        Try

            'Dim p As Process = Process.Start(myExePath & "\Documents\msPayroll Manager Users Manual.pdf")

        Catch ex As Exception
            MsgBox("Unable to open the Document! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Document Missing!")
        End Try

    End Sub

    Private Sub OtherProductsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OtherProductsToolStripMenuItem.Click

        Try

            Process.Start("http://mambosoftware.com/products")

        Catch ex As Exception
            MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub PAYEGuideToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PAYEGuideToolStripMenuItem.Click

        Try

            Dim p As Process = Process.Start(myExePath & "\Documents\PAYE tax guide 11-1-07.pdf")

        Catch ex As Exception
            MsgBox("Unable to open the Document! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Document Missing!")
        End Try

    End Sub

    Private Sub NIHFRatesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NIHFRatesToolStripMenuItem.Click

        Try

            Dim link As String = "http://www.nhif.or.ke"
            Dim sInfo As New ProcessStartInfo(link)
            Process.Start(sInfo)

        Catch ex As Exception
            MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub CustomerStatementToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerStatementToolStripMenuItem1.Click

        MySelectRslt = 0

        SelectCustomer.ShowDialog()

        If MySelectRslt = 1 Then

            frmCustomerStatement.Close()

            ''call the form with the report
            Call OpenChildForm(frmCustomerStatement)

            Me.StatusLabel.Text = "Member Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectCustomer = Nothing

    End Sub

    Private Sub CashSaleStatementToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashSaleStatementToolStripMenuItem1.Click

        MySelectRslt = 0

        SelectMultCustomer.ShowDialog()

        If MySelectRslt = 1 Then

            frmCashSale.Close()

            ''call the form with the report
            Call OpenChildForm(frmCashSale)

            Me.StatusLabel.Text = "Tithes && Contributions statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectMultCustomer = Nothing

    End Sub

    Private Sub SupplierStatementToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SupplierStatementToolStripMenuItem1.Click

        MySelectRslt = 0

        SelectSupplier.ShowDialog()

        If MySelectRslt = 1 Then

            frmSupplierStatement.Close()

            ''call the form with the report
            Call OpenChildForm(frmSupplierStatement)

            Me.StatusLabel.Text = "Supplier Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectSupplier = Nothing

    End Sub

    Private Sub CashPurchaseStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashPurchaseStatementToolStripMenuItem.Click

        MySelectRslt = 0

        SelectMultSupplier.ShowDialog()

        If MySelectRslt = 1 Then

            frmCashPurchaseStatement.Close()

            ''call the form with the report
            Call OpenChildForm(frmCashPurchaseStatement)

            Me.StatusLabel.Text = "Cash Purchase Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectMultSupplier = Nothing

    End Sub

    Private Sub PayrollReportsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollReportsToolStripMenuItem.Click

        ReportForm.Close()
        Call OpenChildForm(ReportForm)

    End Sub

    Private Sub CashPurchaseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CashPurchaseToolStripMenuItem.Click

        MySelectRslt = 0

        SelectMultSupplier.ShowDialog()

        If MySelectRslt = 1 Then

            frmCashPurchaseStatement.Close()

            ''call the form with the report
            Call OpenChildForm(frmCashPurchaseStatement)

            Me.StatusLabel.Text = "Cash Purchase Statement as from " & CDate(MyStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(MyEndDate).ToString(" dd - MMM - yyyy ")
        Else
            Me.StatusLabel.Text = "Operation Canceled..."
        End If

        SelectMultSupplier = Nothing

    End Sub

    Private Sub DatabaseBackUpToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatabaseBackUpToolStripMenuItem.Click
        Call BackUpProc()
    End Sub

    Private Sub DatabaseRestoreToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatabaseRestoreToolStripMenuItem.Click
        Call RestoreProc()
    End Sub

    Private Sub BackUpProc()

        Try

            Cursor = Cursors.WaitCursor
            Me.StatusLabel.Text = "Backuping data, please wait..."

            Dim mySourceFile As String = ""
            Dim myDestinyFile As String = ""

            Dim mySourceFolder As String = AppPath

            If System.IO.Directory.Exists(mySourceFolder) = True Then
                mySourceFile = mySourceFolder & "Accounts.accdb"

                Dim myNewFolder As String = ""
                Dim dialog As New FolderBrowserDialog
                dialog.Description = "Select the location to place the application's data"

                If LastBackupPath <> "" Then
                    'Test whether the directory exists
                    If System.IO.Directory.Exists(LastBackupPath) = True Then
                        dialog.SelectedPath = LastBackupPath
                    Else
                        dialog.RootFolder = System.Environment.SpecialFolder.MyDocuments
                    End If
                Else
                    dialog.RootFolder = System.Environment.SpecialFolder.MyDocuments
                End If

                Dim result As DialogResult = dialog.ShowDialog

                If result = Windows.Forms.DialogResult.OK Then

                    myNewFolder = dialog.SelectedPath

                    myDestinyFile = myNewFolder & "\Accounts.accdb"

                    If System.IO.File.Exists(myDestinyFile) = True Then
                        Dim myRslt As DialogResult
                        myRslt = MessageBox.Show("An older backup exists in this location" & vbCr & _
                                                 "Would you like to replace it?", "Replace Back Up", MessageBoxButtons.YesNo)
                        If myRslt = Windows.Forms.DialogResult.Yes Then

                            'System.IO.File.Delete(myDestinyFile)
                            System.IO.File.Copy(mySourceFile, myDestinyFile, True)
                            LastBackupPath = myNewFolder
                            Cursor = Cursors.Default
                            Me.StatusLabel.Text = "You data has been successfully backuped"

                        Else
                            Me.StatusLabel.Text = "Backup cancelled..."
                            Cursor = Cursors.Default
                        End If
                    Else

                        System.IO.File.Copy(mySourceFile, myDestinyFile)
                        LastBackupPath = myNewFolder
                        Cursor = Cursors.Default
                        Me.StatusLabel.Text = "You data has been successfully backuped"

                    End If
                Else

                    Cursor = Cursors.Default
                    Me.StatusLabel.Text = "Ready"

                End If

            End If

        Catch ex As Exception
            MsgBox("An error occurred" & vbCr & vbCr & _
                   "Your data was not backuped. Please alert Mambo Software" & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
            Cursor = Cursors.Default
            Me.StatusLabel.Text = "Backup failed!"

        End Try

        Cursor = Cursors.Default


    End Sub

    Private Sub RestoreProc()

        Try

            Cursor = Cursors.WaitCursor
            Me.StatusLabel.Text = "Restoring you data to last backup, please wait..."

            Dim myBackpFile As String = ""
            Dim myDestinyFile As String = ""

            Dim myDestinyFolder As String = AppPath

            Dim myNewFolder As String = ""
            Dim dialog As New OpenFileDialog

            If LastBackupPath <> "" Then
                'Test whether the directory exists
                If System.IO.Directory.Exists(LastBackupPath) = True Then
                    dialog.InitialDirectory = LastBackupPath
                Else
                    dialog.InitialDirectory = System.Environment.SpecialFolder.MyDocuments
                End If
            Else
                dialog.InitialDirectory = System.Environment.SpecialFolder.MyDocuments
            End If

            Dim result As DialogResult = dialog.ShowDialog
            If result = Windows.Forms.DialogResult.OK Then

                myBackpFile = dialog.FileName

                myDestinyFile = myDestinyFolder & "Accounts.accdb"

                If System.IO.File.Exists(myDestinyFile) = True Then
                    'Create the Back up of the original Database
                    Dim newBackup As String = myDestinyFolder & "Original Backup\"
                    If Not System.IO.Directory.Exists(newBackup) Then System.IO.Directory.CreateDirectory(newBackup)
                    System.IO.File.Copy(myDestinyFile, newBackup & "Accounts.accdb", True)
                    System.IO.File.Delete(myDestinyFile)
                End If

                System.IO.File.Copy(myBackpFile, myDestinyFile)
                Cursor = Cursors.Default
                Me.StatusLabel.Text = "Data successfully restored"

            Else
                Cursor = Cursors.Default
                Me.StatusLabel.Text = "Data restoration cancelled"
            End If

            Cursor = Cursors.Default

        Catch ex As Exception
            MessageBox.Show("An Error occurred." & vbCr & vbCr & _
                   "Please alert Mambo Software to address this error" & vbCr & vbCr & _
                   "(" & ex.Message & ")", "Data Restore Error", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            Me.StatusLabel.Text = "Data restoration failed"
            Cursor = Cursors.Default

        End Try


    End Sub


    Private Sub CustomersToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomersToolStripMenuItem1.Click

    End Sub

    Private Sub WebLinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)

        Try
            Process.Start("http://mambosoftware.com/products")
        Catch ex As Exception
            MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub SuppliersListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SuppliersListToolStripMenuItem.Click

        SupplierList.Close()
        Call OpenChildForm(SupplierList)

    End Sub

#End Region


#Region "User Management"

    Private Sub UserAccountToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UserAccountToolStripMenuItem.Click

        UserAccount.ShowDialog()
        UserAccount = Nothing

    End Sub

    Private Sub SwitchUserToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SwitchUserToolStripMenuItem.Click

        If Loggedout Then

            ' Close all child forms of the parent.
            Me.MainSplitContainer.Panel2.Controls.Clear()
            'clear listbox before adding new forms
            Me.FormsListBox.Items.Clear()

            LoginSuccess = False
            LoginAttempts = 3

            UsrName = ""
            UsrPasswd = ""

            myUser = ""
            myPass = ""
            SaveUser = False
            SavePass = False

            Username = ""
            LoggedUser = ""
            RoleID = 0
            LoginGroupID = 0

            LoginUserRoleID = RoleID
            LoggedID = 0

            LoginStaffID = LoggedID

            Call LoginUser()

            Me.UserLabel.Text = LoggedUser & " (" & LoginUserRole & ")"

            Exit Sub

        End If

        Dim frm As DialogResult = MessageBox.Show("This action will log out the current user." & vbCr & vbCr & _
        "Are you sure you want to continue?", "Change current login", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)

        If frm = Windows.Forms.DialogResult.Yes Then

            ' Close all child forms of the parent.
            Me.MainSplitContainer.Panel2.Controls.Clear()
            'clear listbox before adding new forms
            Me.FormsListBox.Items.Clear()

            LoginSuccess = False
            LoginAttempts = 3

            UsrName = ""
            UsrPasswd = ""

            myUser = ""
            myPass = ""
            SaveUser = False
            SavePass = False

            Username = ""
            LoggedUser = ""
            RoleID = 0
            LoginGroupID = 0
            LoggedUserNo = ""

            LoginUserRoleID = RoleID
            LoggedID = 0

            LoginStaffID = LoggedID

            Call LoginUser()
        Else
            Return
        End If

        Me.UserLabel.Text = LoggedUser & " (" & LoginUserRole & ")"

    End Sub

    Private Sub SetupUsersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SetupUsersToolStripMenuItem.Click

        UsersList.Close()
        Call OpenChildForm(UsersList)

    End Sub

    Private Sub LogoutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LogoutToolStripMenuItem.Click

        'General Settings
        For Each mn As ToolStripMenuItem In Me.myMenuStrip.Items
            For Each mnu As ToolStripItem In mn.DropDownItems
                If Not TypeOf (mnu) Is ToolStripSeparator Then
                    mnu.Enabled = False
                End If
            Next
        Next

        Loggedout = True

        ' Close all child forms of the parent.
        Me.MainSplitContainer.Panel2.Controls.Clear()
        'clear listbox before adding new forms
        Me.FormsListBox.Items.Clear()

        LoginSuccess = False
        LoginAttempts = 3

        UsrName = ""
        UsrPasswd = ""

        myUser = ""
        myPass = ""
        SaveUser = False
        SavePass = False

        Username = ""
        LoggedUser = ""
        RoleID = 0
        LoginGroupID = 0

        LoginUserRoleID = RoleID
        LoggedID = 0

        LoginStaffID = LoggedID

        Me.UserManagementToolStripMenuItem.Enabled = True

        Me.ExitToolStripMenuItem.Enabled = True
        Me.AboutToolStripMenuItem.Enabled = True
        Me.SwitchUserToolStripMenuItem.Enabled = True

        Me.LogoutToolStripMenuItem.Enabled = False
        Me.UserAccountToolStripMenuItem.Enabled = False
        Me.SwitchUserToolStripMenuItem.Text = "Login"

        Me.SetupUsersToolStripMenuItem.Enabled = False
        Me.BankingButton.Enabled = False
        Me.EmployeesButton.Enabled = False
        Me.MembersButton.Enabled = False
        Me.ReportsButton.Enabled = False
        Me.ReportsButton.Enabled = False
        Me.SuppliersButton.Enabled = False
        Me.CompanyButton.Enabled = False
        Me.CustomerButton.Enabled = False

        'Me.PayrollReportsButton.Enabled = False

        Me.UserLabel.Text = "No User Logged in"

    End Sub

#End Region

    Private Sub ItemsServicesRequestedToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemsServicesRequestedToolStripMenuItem.Click

        StoresItemsPORequestList.Close()

        With StoresItemsPORequestList

            Select Case LoginGroupID

                Case 1 'Staff
                    .SplitContainer2.Panel2Collapsed = True
                    .SplitContainer1.Panel2Collapsed = True
                    .dgridMemo.ReadOnly = True
                    .dgirdQuantity.ReadOnly = True
                    .dgridPurchaseDesc.ReadOnly = True
                    .dgridPOCreated.Visible = True
                    .dgridPOCreated.ReadOnly = True
                    .dgridPOCreated.HeaderText = "Ordered"
                    .dgridApproved.Visible = True
                    .dgridApproved.ReadOnly = True
                    .dgridRejected.ReadOnly = True
                    .dgridRejected.Visible = True
                    .POItemsRequestBindingSource.Filter = "UserID = " & LoginStaffID

                Case 2 'Supervisor
                    .SplitContainer2.Panel2Collapsed = True
                    .dgridMemo.ReadOnly = False
                    .dgirdQuantity.ReadOnly = False
                    .dgridPurchaseDesc.ReadOnly = False
                    .dgridPurchaseCost.Visible = True
                    .dgridApproved.Visible = True
                    .dgridApproved.ReadOnly = False
                    .dgridRejected.ReadOnly = False
                    .dgridRejected.Visible = True
                    .POItemsRequestBindingSource.Filter = "Approved = False and Cancelled = False"

                Case 3 'Store
                    .SupplierGroupBox.Visible = False
                    .dgridMemo.ReadOnly = False
                    .dgirdQuantity.ReadOnly = False
                    .dgridPurchaseDesc.ReadOnly = False
                    .dgridPurchaseCost.Visible = False
                    .dgridIssued.Visible = True
                    .dgridIssued.ReadOnly = False
                    .POItemsRequestBindingSource.Filter = "Approved = True"

                Case 4 'Procurement
                    .dgridMemo.ReadOnly = False
                    .dgirdQuantity.ReadOnly = False
                    .dgridAmount.Visible = True
                    .dgridTaxID.Visible = True
                    .dgridTaxAmount.Visible = True
                    .dgridPurchaseDesc.ReadOnly = False
                    .dgridPurchaseCost.Visible = True
                    .dgridPOCreated.Visible = True
                    .dgridPOCreated.ReadOnly = False
                    .dgridPOCreated.HeaderText = "Order"
                    .POItemsRequestBindingSource.Filter = "Approved = True and POCreated = False and Received = False"

                Case 5 'Finance
                    .SplitContainer2.Panel2Collapsed = True
                    .SplitContainer1.Panel2Collapsed = True
                    .dgridMemo.ReadOnly = True
                    .dgirdQuantity.ReadOnly = True
                    .dgridPurchaseDesc.ReadOnly = True
                    .dgridPOCreated.Visible = True
                    .dgridPOCreated.ReadOnly = True
                    .dgridPOCreated.HeaderText = "Ordered"
                    .dgridApproved.Visible = True
                    .dgridApproved.ReadOnly = True
                    .dgridRejected.ReadOnly = True
                    .dgridRejected.Visible = True
                    .POItemsRequestBindingSource.Filter = "UserID = " & LoginStaffID

                Case Else
                    System.Console.Beep()
                    Me.StatusLabel.Text = "You do not have privilege to carryout this operation!"
            End Select

        End With

        Call OpenChildForm(StoresItemsPORequestList)

    End Sub

    Private Sub ItemsServicesRequestToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemsServicesRequestToolStripMenuItem.Click
        RequestForm.Close()
        isNewReq = True
        If LoginGroupID = 6 Then
            System.Console.Beep()
            Me.StatusLabel.Text = "No Authorised to do Requisitions, Contact Finance Department"
            Exit Sub
        Else
            Call OpenChildForm(RequestForm)

        End If
    End Sub

    Private Sub ProjectslistToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProjectslistToolStripMenuItem.Click
        ProjectsList.Close()
        Call OpenChildForm(ProjectsList)
    End Sub

    Private Sub MinistryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MinistryToolStripMenuItem.Click
        MinistryList.Close()
        Call OpenChildForm(MinistryList)
    End Sub

    Private Sub ActivitiesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivitiesToolStripMenuItem.Click
        ActivityList.Close()
        Call OpenChildForm(ActivityList)
    End Sub

    Private Sub MemberTypeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MemberTypeToolStripMenuItem.Click
        MemberTypeList.Close()
        Call OpenChildForm(MemberTypeList)
    End Sub

    Private Sub ConversionStatusToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConversionStatusToolStripMenuItem.Click
        ConversionStatusList.Close()
        Call OpenChildForm(ConversionStatusList)
    End Sub

    Private Sub BaptismStatusToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BaptismStatusToolStripMenuItem.Click
        BaptismStatusList.Close()
        Call OpenChildForm(BaptismStatusList)
    End Sub

    Private Sub ActivityContributionListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivityContributionListToolStripMenuItem.Click

        frmActivityContributions.Close()
        Call OpenChildForm(frmActivityContributions)

    End Sub

    Private Sub TransactionApprovalToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransactionApprovalToolStripMenuItem.Click

        TransactionApproval.Close()
        Call OpenChildForm(TransactionApproval)

    End Sub

    Private Sub DesignationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DesignationToolStripMenuItem.Click

        DesignationsList.Close()
        Call OpenChildForm(DesignationsList)

    End Sub

    Private Sub FundAllocationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FundAllocationToolStripMenuItem.Click

        ActivityFundsDisbursement.Close()
        Call OpenChildForm(ActivityFundsDisbursement)

    End Sub

    Private Sub MemberNotesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MemberNotesToolStripMenuItem.Click

        frmMemberNotes.Close()
        Call OpenChildForm(frmMemberNotes)

    End Sub

    Private Sub PettyCashToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PettyCashToolStripMenuItem.Click

        Dim Count As Integer = 0
        For Each ChildForm As Form In Me.MainSplitContainer.Panel2.Controls
            If ChildForm.Name = "PettyCash" Then
                ChildForm.BringToFront()
                ChildForm.WindowState = FormWindowState.Minimized
                ChildForm.WindowState = FormWindowState.Maximized
                Count = 1
                Exit For
            End If
        Next

        If Count = 0 Then Call OpenChildForm(PettyCash)

    End Sub

    Private Sub PettyCashStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PettyCashStatementToolStripMenuItem.Click

        Try

            rptDateSelectRlt = 0
            rptInkind = False
            SelectEmployee.Text = "Select Church Leader"
            SelectEmployee.EmployeeLabel.Text = "Church Leader:"

            SelectEmployee.ShowDialog()

            If MySelectRslt = 1 Then

                frmPettyCash.Close()

                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmPettyCash)

                Me.StatusLabel.Text = "PettyCash Report " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub TestedToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TestedToolStripMenuItem.Click
        OtherList.Close()
        Call OpenChildForm(OtherList)
    End Sub

    Private Sub InKindStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InKindStatementToolStripMenuItem.Click

        Try
            rptInkind = True
            rptDateSelectRlt = 0
            SelectDate.ShowDialog()

            If rptDateSelectRlt = 1 Then

                frmDailyStatement.Close()

                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmDailyStatement)

                Me.StatusLabel.Text = "In Kind Report for the Period " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub InKindMemberStatementsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InKindMemberStatementsToolStripMenuItem.Click
        Try

            rptDateSelectRlt = 0
            rptInkind = True
            rptInKindSelectID = 3
            SelectEmployee.Text = "Select Other Visitors"
            SelectEmployee.EmployeeLabel.Text = "Visitors:"
            SelectEmployee.ShowDialog()

            If MySelectRslt = 1 Then
                frmPettyCash.Close()
                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmPettyCash)

                Me.StatusLabel.Text = "Other Visitors In Kind Contribution Report " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub InKindStatementToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InKindStatementToolStripMenuItem1.Click

        Try

            rptDateSelectRlt = 0
            rptInkind = True
            rptInKindSelectID = 2
            SelectEmployee.Text = "Select Supplier"
            SelectEmployee.EmployeeLabel.Text = "Supplier:"
            myComboTableName = "Employee"
            SelectEmployee.ShowDialog()

            If MySelectRslt = 1 Then

                frmPettyCash.Close()

                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmPettyCash)

                Me.StatusLabel.Text = "Suppliers In Kind Contribution Report " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try
    End Sub

    Private Sub InKindTatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InKindTatementToolStripMenuItem.Click

        Try
            rptDateSelectRlt = 0
            rptInkind = True
            rptInKindSelectID = 1
            SelectEmployee.Text = "Select Member/Customer"
            SelectEmployee.EmployeeLabel.Text = "Member:"
            SelectEmployee.ShowDialog()

            If MySelectRslt = 1 Then

                frmPettyCash.Close()

                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmPettyCash)

                Me.StatusLabel.Text = "Members In Kind Contribution Report " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub PaymentsReceivedInKindToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PaymentsReceivedInKindToolStripMenuItem.Click

        Try

            rptDateSelectRlt = 0
            rptInKindSelectID = 6
            SelectDate.ShowDialog()


            If rptDateSelectRlt = 1 Then

                frmCustomerStatement.Close()

                ''call the form with the report
                Call OpenChildForm(frmCustomerStatement)

                Me.StatusLabel.Text = "Payments Received In-Kind Statement as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try
    End Sub

    Private Sub PaymentsMadeInKindToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PaymentsMadeInKindToolStripMenuItem.Click
        Try

            rptDateSelectRlt = 0
            rptInKindSelectID = 7
            SelectDate.ShowDialog()


            If rptDateSelectRlt = 1 Then

                rptInkind = True
                frmSupplierStatement.Close()

                ''call the form with the report
                Call OpenChildForm(frmSupplierStatement)

                Me.StatusLabel.Text = "Payments Received In-Kind Statement as from " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try
    End Sub


    Private Sub CustomersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomersToolStripMenuItem.Click

    End Sub

    Private Sub PastoralListToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles PastoralListToolStripMenuItem.Click
        PastoralList.Close()
        Call OpenChildForm(PastoralList)
    End Sub

    Private Sub OverallContributionsStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OverallContributionsStatementToolStripMenuItem.Click
        frmContributions.Close()
        Call OpenChildForm(frmContributions)
    End Sub

    Private Sub ConferenceManagementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConferenceManagementToolStripMenuItem.Click
        'frmContributionReport.Close()
        'Call OpenChildForm(frmContributionReport)

        SendOpenSMS.Close()
        Call OpenChildForm(SendOpenSMS)
    End Sub

    Public Sub ProcessJournalIDs()
        Dim connectionString As String = GetConString()

        Dim journalIDs As New List(Of Integer)

        ' Step 1: Retrieve all Journal IDs
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' Get all Journal IDs
                Dim selectQuery As String = "SELECT JournalID FROM ActPosting WHERE TransTypeID = 14 And AccountID = 4 ORDER BY JournalID"
                Using cmd As New OleDbCommand(selectQuery, conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            journalIDs.Add(Convert.ToInt32(reader("JournalID")))
                        End While
                    End Using
                End Using

                ' Step 2: Process each Journal ID
                For Each journalId As Integer In journalIDs
                    ProcessSingleJournal(journalId, conn)
                Next

                MessageBox.Show("Processed {journalIDs.Count} journal entries successfully.", "Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error processing journal entries: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ProcessSingleJournal(ByVal journalId As Integer, ByVal connection As OleDbConnection)
        Try
            ' Example processing - modify as needed
            Dim updateQuery As String = "UPDATE ActPosting SET AccountID = 163 WHERE AccountID = 4 And TransTypeID = 14 and DrcrID = 2 And JournalID = @JournalID"

            Using cmd As New OleDbCommand(updateQuery, connection)
                cmd.Parameters.AddWithValue("@JournalID", journalId)
                Dim ks As Integer = cmd.ExecuteNonQuery()
            End Using

            ' Add your custom processing logic here

            Debug.WriteLine("Processed Journal ID: {journalId}")


        Catch ex As Exception
            Debug.WriteLine("Error processing Journal ID {journalId}: {ex.Message}")
            ' Continue with next record even if one fails
        End Try
    End Sub

    Private Sub DirectApproveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DirectApproveToolStripMenuItem.Click

        '  If Approved = True Then

        'Go to the ActPosting Table with the JournalID
        'All the Records
        'Dim NewCons As New OleDbConnection(GetConString)
        'If NewCons.State = ConnectionState.Closed Then NewCons.Open()
        'Dim AcProws As New OleDbCommand
        'Dim AcPstr As String = "UPDATE ActPosting SET Approved = True"
        'AcProws.CommandText = AcPstr
        'AcProws.Connection = NewCons
        'AcProws.ExecuteNonQuery()
        'If NewCons.State = ConnectionState.Open Then NewCons.Close()

        Call DeleteJournalRecords()

        '   Call ProcessJournalIDs()


        Dim NewCon1 As New OleDbConnection(GetConString)
        If NewCon1.State = ConnectionState.Closed Then NewCon1.Open()
        Dim Jrows As New OleDbCommand
        Dim Jstr As String = "UPDATE Journal SET Approved = True"
        Jrows.CommandText = Jstr
        Jrows.Connection = NewCon1
        Jrows.ExecuteNonQuery()
        If NewCon1.State = ConnectionState.Open Then NewCon1.Close()

        Dim kp As Integer = UpdateFieldVal("ActPosting", "ActPostID", 78, "Approved = " & True)


    End Sub
    Private Sub DeleteJournalRecords()
        ' Create your connection string (replace with your actual connection string)
        Dim connectionString As String = GetConString()


        ' Create the SQL command with parameters
        Dim sql As String = "DELETE FROM Journal WHERE JournalID IN (?)"

        ' Create a list of JournalIDs to delete
        Dim journalIdsToDelete() As Integer = {5127}

        ' Create and open the connection
        Dim connection As New OleDbConnection(connectionString)

        Try
            connection.Open()

            ' Create the command with parameters
            Dim command As New OleDbCommand(sql, connection)

            ' Add parameters for each JournalID
            For i As Integer = 0 To journalIdsToDelete.Length - 1
                command.Parameters.AddWithValue("?", journalIdsToDelete(i))
            Next

            ' Execute the command and get number of rows affected
            Dim rowsAffected As Integer = command.ExecuteNonQuery()

            ' Show result to user
            MessageBox.Show(rowsAffected.ToString() & " records deleted successfully.", "Deletion Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            ' Handle any errors
            MessageBox.Show("Error deleting records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Ensure connection is closed
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
            connection.Dispose()
        End Try
    End Sub

    Private Sub UpdateApprovedStatus()
        Dim connectionString As String = GetConString()
        ' Update with your actual path
        Dim updateQuery As String = "UPDATE ActPosting SET Approved = True"

        Using conn As New OleDb.OleDbConnection(connectionString)
            Using cmd As New OleDb.OleDbCommand(updateQuery, conn)
                Try
                    conn.Open()
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    MessageBox.Show("Successfully updated {rowsAffected} records.", "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("Error updating records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub


    Private Sub MainSplitContainer_Panel2_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MainSplitContainer.Panel2.Paint

    End Sub

    Private Sub AccountsStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountsStatementToolStripMenuItem.Click
        Try

            rptDateSelectRlt = 0

            SelectAccount.ShowDialog()

            If MySelectRslt = 1 Then

                frmAccountStatement.Close()

                'call the form with the report
                'The parameters and Datasource settings is done 
                'on the report form load
                Call OpenChildForm(frmAccountStatement)

                Me.StatusLabel.Text = "Account Statement for the Period " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                Me.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try

    End Sub

    Private Sub ItemsServicesRequistionListsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemsServicesRequistionListsToolStripMenuItem.Click
        RequestsList.Close()

        isNewReq = False
        With RequestsList

            .SupplierComboBox.Enabled = False
            .InquiryBtn.Enabled = False
            .DelButton.Enabled = False
            '.SplitContainer3.Panel2.Hide()
            '.SplitContainer3.SplitterDistance = .SplitContainer3.Height - 5

            Select Case LoginGroupID

                Case 1 'Staff
                    System.Console.Beep()
                    Me.StatusLabel.Text = "No Permissions to view the list"
                    Exit Sub
                Case 2 'PM
                    .DelButton.Enabled = True

                    '.SplitContainer1.Panel2Collapsed = True
                    '.SplitContainer2.Panel2Collapsed = True
                Case 3 'HOU
                    '.SplitContainer1.Panel2Collapsed = True
                    '.SplitContainer2.Panel2Collapsed = True
                    .DelButton.Enabled = True

                Case 4 'Operat
                    '.SplitContainer1.Panel2Collapsed = True
                    '.SplitContainer2.Panel2Collapsed = True
                    .DelButton.Enabled = True

                Case 5 'Finance
                    '.SplitContainer1.Panel2Collapsed = True
                    '.SplitContainer2.Panel2Collapsed = True
                    .DelButton.Enabled = True

                Case 6 'Principal Investigator
                    '.SplitContainer3.SplitterDistance = .SplitContainer3.Height - 210
                    '.SplitContainer3.Panel2.Show()
                    .DelButton.Enabled = False

                Case 7 'Procure
                    .SupplierComboBox.Enabled = True
                    .InquiryBtn.Enabled = True
                    .InquiryBtn.Text = "Request Quotation"
                    .DelButton.Enabled = True

                Case 8 'Store
                    .SupplierComboBox.Enabled = False
                    .InquiryBtn.Text = "Issue Items"
                    .InquiryBtn.Enabled = True
                    .DelButton.Enabled = True

                Case 9 'Transport
                    .SupplierComboBox.Enabled = False
                    .InquiryBtn.Text = "Create Trip"
                    .InquiryBtn.Enabled = True
                    .DelButton.Enabled = True

            End Select
        End With
        Call OpenChildForm(RequestsList)
    End Sub

    Private Sub AccountAnalysisToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountAnalysisToolStripMenuItem.Click
        Dim frm As New FinancialReportForm
        frm.ShowDialog()


    End Sub

    Private Sub ChurchLeadersListToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChurchLeadersListToolStripMenuItem.Click
        EmployeeList.Close()
        Call OpenChildForm(EmployeeList)

    End Sub

    Private Sub NewChurchLeaderToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewChurchLeaderToolStripMenuItem.Click
        Call AddEmployee()

    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("https://sorchaconsulting.netlify.app/")
    End Sub

    Private Sub MemeberIncentiveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MemeberIncentiveToolStripMenuItem.Click

        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1
        _TransType = 1 'Invoice
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Member/Welfare Advances"
        JournNoGen = "Inv "

        Call AddJournal()
        Call RefreshJournalList()
    End Sub

    Private Sub ReceivePaymentsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReceivePaymentsToolStripMenuItem.Click
        _ClntID = 0
        _ActID = 0

        OperationID = 1 'Add

        'Assign Values
        _TableID = 1

        _TransType = 5 'Recieve Payment
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Member Advances Repayment"
        JournNoGen = "RP "

        Call AddJournal()
        Call RefreshJournalList()
    End Sub

    Private Sub BackupTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackupTimer.Tick

        'Dim nowTime As String = Now.ToString("HH:mm")

        'For Each t As String In backupTimes
        '    If nowTime = t AndAlso lastBackupDone <> t Then
        '        lastBackupDone = t
        '        SilentBackup()
        '        Exit For
        '    End If
        'Next

        ' First check if we're doing the initial delay backup
        If BackupTimer.Interval = initialDelayMinutes * 60 * 1000 Then
            ' This is the initial 2-minute backup
            BackupTimer.Interval = backupIntervalMinutes * 60 * 1000 ' Set to 2-hour interval
            PromptForBackup("System startup backup recommended. Would you like to backup now?")
        Else
            ' Regular 2-hour interval backup check
            If (DateTime.Now - lastBackupTime).TotalMinutes >= backupIntervalMinutes Then
                PromptForBackup("Regular backup is due. Would you like to backup now?")
            End If
        End If
    End Sub



    Private Sub CreateBackup2(ByVal rootPath As String)
        Try
            Dim sourceFile As String = Path.Combine(Application.StartupPath, "Accounts.accdb")

            ' Create backup folder structure
            Dim backupRootFolder As String = Path.Combine(rootPath, "ERPBACKUPS")
            If Not Directory.Exists(backupRootFolder) Then Directory.CreateDirectory(backupRootFolder)

            ' Create unique subfolder with timestamp
            Dim timestamp As String = Now.ToString("yyyyMMdd_HHmmss")
            Dim backupFolder As String = Path.Combine(backupRootFolder, "Backup_" & timestamp)
            Directory.CreateDirectory(backupFolder)

            Dim machineName As String = Environment.MachineName
            Dim backupFileName As String = "Accounts_" & machineName & "_" & timestamp & ".accdb"
            Dim backupFilePath As String = Path.Combine(backupFolder, backupFileName)

            ' Copy the database file to the backup location
            File.Copy(sourceFile, backupFilePath, True)

        Catch ex As Exception
            ' If external drive fails, continue with local backup
            If rootPath <> Application.StartupPath Then
                MessageBox.Show("Failed to backup to external location: " & ex.Message, _
                               "Backup Warning", _
                               MessageBoxButtons.OK, _
                               MessageBoxIcon.Warning)
            Else
                Throw ' Re-throw if local backup fails
            End If
        End Try
    End Sub



    Private Function GetExternalDrivePath2() As String
        ' Wait a moment for user to connect drive if needed
        System.Threading.Thread.Sleep(2000)

        ' Get all removable drives
        Dim allDrives() As DriveInfo = DriveInfo.GetDrives()
        Dim removableDrives As New List(Of DriveInfo)

        For Each drive As DriveInfo In allDrives
            If drive.DriveType = DriveType.Removable AndAlso drive.IsReady Then
                removableDrives.Add(drive)
            End If
        Next

        ' If no drives found, return empty
        If removableDrives.Count = 0 Then Return ""

        ' If only one drive, use it automatically
        If removableDrives.Count = 1 Then Return removableDrives(0).RootDirectory.FullName

        ' If multiple drives, let user choose
        Dim driveSelector As New Form()
        driveSelector.Text = "Select Backup Drive"
        driveSelector.Size = New Size(300, 200)
        driveSelector.StartPosition = FormStartPosition.CenterScreen

        Dim lblPrompt As New Label()
        lblPrompt.Text = "Select the external drive for backup:"
        lblPrompt.Location = New Point(10, 10)
        lblPrompt.AutoSize = True
        driveSelector.Controls.Add(lblPrompt)

        Dim driveList As New ListBox()
        driveList.Location = New Point(10, 40)
        driveList.Size = New Size(260, 100)
        For Each drive As DriveInfo In removableDrives
            driveList.Items.Add(drive.Name & " (" & drive.VolumeLabel & ")")
        Next
        driveSelector.Controls.Add(driveList)

        Dim btnOK As New Button()
        btnOK.Text = "OK"
        btnOK.DialogResult = DialogResult.OK
        btnOK.Location = New Point(100, 150)
        driveSelector.Controls.Add(btnOK)

        If driveSelector.ShowDialog() = DialogResult.OK AndAlso driveList.SelectedIndex >= 0 Then
            Return removableDrives(driveList.SelectedIndex).RootDirectory.FullName
        End If

        Return ""
    End Function



    Private Function GetExternalDrivePath() As String
        ' Wait a moment for user to connect drive if needed
        System.Threading.Thread.Sleep(2000)

        ' Get all potential backup drives (removable AND fixed external drives)
        Dim allDrives() As System.IO.DriveInfo = System.IO.DriveInfo.GetDrives()
        Dim backupDrives As New List(Of System.IO.DriveInfo)
        Dim driveInfoList As New List(Of String)

        For Each drive As System.IO.DriveInfo In allDrives
            Try
                ' Include both removable drives AND fixed drives that aren't system drives
                If (drive.DriveType = System.IO.DriveType.Removable OrElse
                   (drive.DriveType = System.IO.DriveType.Fixed AndAlso Not drive.Name.StartsWith("C:"))) AndAlso
                   drive.IsReady Then

                    backupDrives.Add(drive)

                    ' Build display info with more details
                    Dim info As String = drive.Name
                    If Not String.IsNullOrEmpty(drive.VolumeLabel) Then
                        info = info & " [" & drive.VolumeLabel & "]"
                    End If

                    info = info & " (" & GetDriveTypeDescription(drive.DriveType) & ")"

                    Try
                        info = info & " " & (drive.TotalSize / (1024 * 1024 * 1024)).ToString("0.0") & "GB"
                        info = info & " Free: " & (drive.AvailableFreeSpace / (1024 * 1024 * 1024)).ToString("0.0") & "GB"
                    Catch
                        ' Ignore size errors
                    End Try

                    driveInfoList.Add(info)
                End If
            Catch
                ' Skip drives that cause errors
                Continue For
            End Try
        Next

        ' If no drives found, return empty
        If backupDrives.Count = 0 Then
            MessageBox.Show("No external drives detected." & vbCrLf &
                           "Please ensure your drive is connected and try again.",
                           "No Drives Found",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Warning)
            Return ""
        End If

        ' If only one drive, ask for confirmation
        If backupDrives.Count = 1 Then
            Dim result As DialogResult = MessageBox.Show(
                "Use this drive for backup?" & vbCrLf & vbCrLf &
                driveInfoList(0) & vbCrLf & vbCrLf &
                "Click Yes to use this drive or No to cancel.",
                "Confirm Backup Drive",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Return backupDrives(0).RootDirectory.FullName
            Else
                Return ""
            End If
        End If

        ' If multiple drives, let user choose with improved dialog
        Dim driveSelector As New Form()
        driveSelector.Text = "Select Backup Drive"
        driveSelector.Size = New Size(450, 300)
        driveSelector.StartPosition = FormStartPosition.CenterScreen
        driveSelector.FormBorderStyle = FormBorderStyle.FixedDialog
        driveSelector.MaximizeBox = False

        Dim lblPrompt As New Label()
        lblPrompt.Text = "Select the external drive for backup:"
        lblPrompt.Location = New Point(10, 10)
        lblPrompt.AutoSize = True
        driveSelector.Controls.Add(lblPrompt)

        ' Use ListView for better display
        Dim drivesListView As New ListView()
        drivesListView.View = View.Details
        drivesListView.FullRowSelect = True
        drivesListView.Location = New Point(10, 40)
        drivesListView.Size = New Size(410, 180)
        drivesListView.Columns.Add("Drive", 60)
        drivesListView.Columns.Add("Label", 100)
        drivesListView.Columns.Add("Type", 80)
        drivesListView.Columns.Add("Size", 80)
        drivesListView.Columns.Add("Free", 80)

        ' Add drives to ListView
        For i As Integer = 0 To backupDrives.Count - 1
            Dim drive As System.IO.DriveInfo = backupDrives(i)
            Dim item As New ListViewItem(drive.Name)

            ' Handle null volume labels
            Dim volumeLabel As String = If(String.IsNullOrEmpty(drive.VolumeLabel), "[No Label]", drive.VolumeLabel)
            item.SubItems.Add(volumeLabel)
            item.SubItems.Add(GetDriveTypeDescription(drive.DriveType))

            ' Add size information with error handling
            Try
                item.SubItems.Add((drive.TotalSize / (1024 * 1024 * 1024)).ToString("0.0") & "GB")
                item.SubItems.Add((drive.AvailableFreeSpace / (1024 * 1024 * 1024)).ToString("0.0") & "GB")
            Catch
                item.SubItems.Add("N/A")
                item.SubItems.Add("N/A")
            End Try

            drivesListView.Items.Add(item)
        Next

        driveSelector.Controls.Add(drivesListView)

        ' Add buttons
        Dim btnOK As New Button()
        btnOK.Text = "Select"
        btnOK.DialogResult = DialogResult.OK
        btnOK.Location = New Point(250, 230)
        driveSelector.Controls.Add(btnOK)

        Dim btnCancel As New Button()
        btnCancel.Text = "Cancel"
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Location = New Point(340, 230)
        driveSelector.Controls.Add(btnCancel)

        ' Show dialog
        If driveSelector.ShowDialog() = DialogResult.OK AndAlso drivesListView.SelectedItems.Count > 0 Then
            Return backupDrives(drivesListView.SelectedIndices(0)).RootDirectory.FullName
        End If

        Return ""
    End Function

    Private Function GetDriveTypeDescription(ByVal driveType As System.IO.DriveType) As String
        Select Case driveType
            Case System.IO.DriveType.Removable
                Return "Removable"
            Case System.IO.DriveType.Fixed
                Return "Fixed Disk"
            Case System.IO.DriveType.Network
                Return "Network"
            Case System.IO.DriveType.CDRom
                Return "CD/DVD"
            Case System.IO.DriveType.Ram
                Return "RAM Disk"
            Case Else
                Return "Unknown"
        End Select
    End Function
#Region "BackUp Module"
    ' Private backupTimer As System.Windows.Forms.Timer
    Private lastBackupTime As DateTime
    Private Const backupIntervalMinutes As Integer = 60 ' 2 hours
    Private Const initialDelayMinutes As Integer = 1 ' 1 minutes after startup

    'Private Sub SilentBackup(Optional ByVal silentMode As Boolean = False)
    '    Try
    '        ' Check if source file exists
    '        Dim appPath As String = Application.StartupPath
    '        Dim sourceFile As String = Path.Combine(appPath, "Accounts.accdb")
    '        If Not File.Exists(sourceFile) Then Exit Sub

    '        Dim performBackup As Boolean = True
    '        Dim backupToExternal As DialogResult = DialogResult.No
    '        Dim externalDrivePath As String = ""

    '        ' Only prompt for external backup if not in silent mode (automatic backups)
    '        If Not silentMode Then
    '            backupToExternal = MessageBox.Show("Would you like to backup to an external drive?" & vbCrLf & _
    '                                              "Please connect the drive now if you want to use it.", _
    '                                              "External Backup", _
    '                                              MessageBoxButtons.YesNo, _
    '                                              MessageBoxIcon.Question)

    '            If backupToExternal = DialogResult.Yes Then
    '                ' Prompt user to select external drive
    '                externalDrivePath = GetExternalDrivePath()
    '                If String.IsNullOrEmpty(externalDrivePath) Then
    '                    MessageBox.Show("No external drive selected or detected. Backup will proceed to local folder only.", _
    '                                   "Backup Notice", _
    '                                   MessageBoxButtons.OK, _
    '                                   MessageBoxIcon.Information)
    '                End If
    '            End If
    '        End If

    '        ' Create local backup
    '        If CreateBackup(appPath) Then
    '            ' Update last backup time on successful backup
    '            lastBackupTime = DateTime.Now

    '            ' If external drive was selected and we're not in silent mode, create backup there too
    '            If Not silentMode AndAlso Not String.IsNullOrEmpty(externalDrivePath) Then
    '                CreateBackup(externalDrivePath)
    '            End If

    '            ' Update status if not in silent mode
    '            If Not silentMode Then
    '                Me.Text = "Backup Done at " & Now.ToString("hh:mm tt")
    '                MessageBox.Show("Backup completed successfully.", "Backup Status", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '            End If
    '        Else
    '            If Not silentMode Then
    '                MessageBox.Show("Backup was not completed successfully.", "Backup Status", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            End If
    '        End If

    '    Catch ex As Exception
    '        If silentMode Then
    '            ' Log to file or silent error handling for automatic backups
    '            Debug.WriteLine("Silent backup failed: " & ex.Message)
    '        Else
    '            MsgBox("Backup failed: " & ex.Message, MsgBoxStyle.Critical, "Backup Error")
    '        End If
    '    End Try
    'End Sub

    'Private Function CreateBackup(ByVal rootPath As String) As Boolean
    '    Try
    '        Dim sourceFile As String = Path.Combine(Application.StartupPath, "Accounts.accdb")

    '        ' Create backup folder structure
    '        Dim backupRootFolder As String = Path.Combine(rootPath, "ERPBACKUPS")
    '        If Not Directory.Exists(backupRootFolder) Then Directory.CreateDirectory(backupRootFolder)

    '        ' Create unique subfolder with timestamp
    '        Dim timestamp As String = Now.ToString("yyyyMMdd_HHmmss")
    '        Dim backupFolder As String = Path.Combine(backupRootFolder, "Backup_" & timestamp)
    '        Directory.CreateDirectory(backupFolder)

    '        Dim machineName As String = Environment.MachineName
    '        Dim backupFileName As String = "Accounts_" & machineName & "_" & timestamp & ".accdb"
    '        Dim backupFilePath As String = Path.Combine(backupFolder, backupFileName)

    '        ' Copy the database file to the backup location
    '        File.Copy(sourceFile, backupFilePath, True)

    '        Return True

    '    Catch ex As Exception
    '        ' If external drive fails, continue with local backup
    '        If rootPath <> Application.StartupPath Then
    '            Debug.WriteLine("Failed to backup to external location: " & ex.Message)
    '            Return False
    '        Else
    '            Throw ' Re-throw if local backup fails
    '        End If
    '    End Try
    'End Function

    Private Sub SilentBackup(Optional ByVal silentMode As Boolean = False)
        Try
            ' Check if source file exists in AppData folder
            Dim appPath As String = Application.StartupPath
            Dim appDataPath As String = Path.Combine(appPath, "AppData")
            Dim sourceFile As String = Path.Combine(appDataPath, "Accounts.accdb")

            If Not File.Exists(sourceFile) Then
                If Not silentMode Then
                    MessageBox.Show("Database file not found in AppData folder.", "Backup Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                Exit Sub
            End If

            Dim performBackup As Boolean = True
            Dim backupToExternal As DialogResult = DialogResult.No
            Dim externalDrivePath As String = ""

            ' Only prompt for external backup if not in silent mode
            If Not silentMode Then
                backupToExternal = MessageBox.Show("Would you like to backup to an external drive?" & vbCrLf & _
                                                  "Please connect the drive now if you want to use it.", _
                                                  "External Backup", _
                                                  MessageBoxButtons.YesNo, _
                                                  MessageBoxIcon.Question)

                If backupToExternal = DialogResult.Yes Then
                    externalDrivePath = GetExternalDrivePath()
                    If String.IsNullOrEmpty(externalDrivePath) Then
                        MessageBox.Show("No external drive selected or detected. Backup will proceed to local folder only.", _
                                       "Backup Notice", _
                                       MessageBoxButtons.OK, _
                                       MessageBoxIcon.Information)
                    End If
                End If
            End If

            ' Create backups
            Dim backupSuccess As Boolean = CreateBackup(appDataPath, appPath)  ' Modified to include both paths

            If backupSuccess Then
                lastBackupTime = DateTime.Now

                ' External backup if requested
                If Not silentMode AndAlso Not String.IsNullOrEmpty(externalDrivePath) Then
                    CreateBackup(appDataPath, externalDrivePath)
                End If

                If Not silentMode Then
                    Me.Text = "Backup Done at " & Now.ToString("hh:mm tt")
                    MessageBox.Show("Backup completed successfully.", "Backup Status", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            ElseIf Not silentMode Then
                MessageBox.Show("Backup was not completed successfully.", "Backup Status", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            If silentMode Then
                Debug.WriteLine("Silent backup failed: " & ex.Message)
            Else
                MsgBox("Backup failed: " & ex.Message, MsgBoxStyle.Critical, "Backup Error")
            End If
        End Try
    End Sub

    Private Function CreateBackup(ByVal sourceFolder As String, ByVal backupRootPath As String) As Boolean
        Try
            Dim sourceFile As String = Path.Combine(sourceFolder, "Accounts.accdb")

            ' Create backup folder structure
            Dim backupRootFolder As String = Path.Combine(backupRootPath, "ERPBACKUPS")
            If Not Directory.Exists(backupRootFolder) Then
                Directory.CreateDirectory(backupRootFolder)
            End If

            ' Create timestamped subfolder
            Dim timestamp As String = DateTime.Now.ToString("yyyyMMdd_HHmmss")
            Dim backupFolder As String = Path.Combine(backupRootFolder, "Backup_" & timestamp)
            Directory.CreateDirectory(backupFolder)

            ' Generate backup filename
            Dim machineName As String = Environment.MachineName
            Dim backupFileName As String = String.Format("Accounts_{0}_{1}.accdb", machineName, timestamp)
            Dim backupFilePath As String = Path.Combine(backupFolder, backupFileName)

            ' Perform the backup
            File.Copy(sourceFile, backupFilePath, True)
            Return True

        Catch ex As Exception
            Debug.WriteLine("Backup failed: " & ex.Message)
            Return False
        End Try
    End Function
    Private Sub PromptForBackup(ByVal message As String)
        Dim result As DialogResult = MessageBox.Show(message, "Backup Recommendation Timer",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            SilentBackup()
            lastBackupTime = DateTime.Now
        End If
    End Sub
#End Region

    Private Sub BulkSMSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BulkSMSToolStripMenuItem.Click
        '' Ask for confirmation
        'Dim result As DialogResult = MessageBox.Show("Are you sure you want to update all records with TransTypeID = 30 and AccountID = 11 to TransTypeID = 28?",
        '                                           "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        'If result = DialogResult.Yes Then
        '    UpdateTransactionTypesSingleQuery() ' Use the most efficient method
        'End If

        ' Ask for confirmation
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to update TotalAmt values based on ConvertedJID records?",
                                                   "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            UpdateJournalTotalAmountsEfficient() ' Use the most efficient method
        End If
    End Sub

    Private Sub UpdateJournalTotalAmountsEfficient()
        Try
            Using connection As New OleDbConnection(GetConString())
                connection.Open()

                ' Start transaction
                Using transaction As OleDbTransaction = connection.BeginTransaction()
                    Try
                        ' First update: Update both TotalAmt and PymtMethodID in target records
                        Dim updateQuery1 As String = "UPDATE Journal AS target " &
                                                    "INNER JOIN Journal AS source ON target.JournalID = source.ConvertedJID " &
                                                    "SET target.TotalAmt = source.TotalAmt, target.PymtMethodID = 1 " &
                                                    "WHERE source.TransTypeID = 14 AND source.TableID = 2 AND source.ConvertedJID > 0 AND source.PymtMethodID = 1"

                        Dim recordsAffected1 As Integer = 0
                        Using updateCommand1 As New OleDbCommand(updateQuery1, connection)
                            updateCommand1.Transaction = transaction
                            recordsAffected1 = updateCommand1.ExecuteNonQuery()
                        End Using

                        ' Second update: Set PymtMethodID = 0 in source records
                        Dim updateQuery2 As String = "UPDATE Journal " &
                                                    "SET PymtMethodID = 0 " &
                                                    "WHERE TransTypeID = 14 AND TableID = 2 AND ConvertedJID > 0 AND PymtMethodID = 1"

                        Dim recordsAffected2 As Integer = 0
                        Using updateCommand2 As New OleDbCommand(updateQuery2, connection)
                            updateCommand2.Transaction = transaction
                            recordsAffected2 = updateCommand2.ExecuteNonQuery()
                        End Using

                        ' Commit transaction
                        transaction.Commit()

                        MessageBox.Show("Update completed successfully!" & Environment.NewLine &
                                       "Target records updated (TotalAmt + PymtMethodID): " & recordsAffected1.ToString() & Environment.NewLine &
                                       "Source records updated (PymtMethodID = 0): " & recordsAffected2.ToString(),
                                       "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Catch ex As Exception
                        ' Rollback transaction if any error occurs
                        transaction.Rollback()
                        Throw
                    End Try
                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub UpdateTransactionTypesSingleQuery()
        Try
            Using connection As New OleDbConnection(GetConString())
                connection.Open()

                ' Update both tables in one go using JOIN or subquery
                Dim updateQuery As String = "UPDATE Journal SET TransTypeID = 28 WHERE TransTypeID = 30 AND AccountID = 11"
                Dim journalRecordsAffected As Integer = 0

                Using journalCommand As New OleDbCommand(updateQuery, connection)
                    journalRecordsAffected = journalCommand.ExecuteNonQuery()
                End Using

                ' Update ActPosting table for the same JournalIDs
                Dim actPostingUpdateQuery As String = "UPDATE ActPosting SET TransTypeID = 28 WHERE TransTypeID = 30 AND AccountID IN (11, 163)"

                Dim actPostingRecordsAffected As Integer = 0

                Using actPostingCommand As New OleDbCommand(actPostingUpdateQuery, connection)
                    actPostingRecordsAffected = actPostingCommand.ExecuteNonQuery()
                End Using

                ' Show results
                Dim message As String = "Update completed successfully!" & Environment.NewLine &
                                       "Journal records updated: " & journalRecordsAffected.ToString() & Environment.NewLine &
                                       "ActPosting records updated: " & actPostingRecordsAffected.ToString()

                MessageBox.Show(message, "Update Results", MessageBoxButtons.OK, MessageBoxIcon.Information)

            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating records: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GeneralLedgersToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GeneralLedgersToolStripMenuItem.Click
        frmGeneralLedger.Close()
        Call OpenChildForm(frmGeneralLedger)
    End Sub

    Private Sub IdleTimers_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IdleTimers.Tick
        Dim idleTime As TimeSpan = DateTime.Now.Subtract(lastActivityTime)

        If idleTime.TotalMinutes >= idleTimeoutMinutes Then
            idleTimer.Stop()
            CloseApplicationDueToIdle()
        End If
    End Sub

    Public Sub ResetIdleTimer()
        lastActivityTime = DateTime.Now
    End Sub

    Private Sub CloseApplicationDueToIdle()
        ' Stop the timer first
        idleTimer.Stop()

        ' Show notification to user
        MessageBox.Show("Application has been idle for " & idleTimeoutMinutes & " minutes and will now close.",
                       "Auto Close",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Information)

        ' Close all open forms
        For Each form As Form In Application.OpenForms
            If form IsNot Me Then ' Don't close main form yete
                form.Close()
                form.Dispose()
            End If
        Next


        ' Finally close the main form (which closes the application)
        Me.Close()
    End Sub

    Private Sub CRMStatementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CRMStatementToolStripMenuItem.Click
        CRM.Close()
        Call OpenChildForm(CRM)
    End Sub

    Private Sub ReportsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ReportsToolStripMenuItem.Click

    End Sub
End Class
' Message filter class (put this in a separate file or at the end of your main form file)

