Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Imports System.Windows.Forms
Imports System.ComponentModel
Imports ChurchManagement.MainDataSet
Imports ChurchManagement.MainDataSetTableAdapters
Imports System.Management
Imports System.Configuration
Imports System.Security.AccessControl 'for folder sharing
Imports System.Reflection 'for browse network folders
Imports System.Runtime.Remoting.Contexts
Imports System.Data.SqlClient

Module usersModule

    'this retrieves the Company Initials
    Public CoInitials As String = ""
    Public coMemberNoFormat As String = ""
    Public CoShowToAll As Boolean = True
    Public CoShow As Boolean = True
    Public CoPostAutomatedTrns As Boolean = True
    Public CoVATReg As Boolean = False
    Public CoGenerateNo As Boolean = False
    Public CoHomeCurrID As Integer = 0
    Public CoApproveTransactions As Boolean = True
    Public CoProductID As Integer = 1

    Public CoMaxPettyCash As Double = 50000.0
    Public CoMinPettyCash As Double = 1000.0
    Public RcV As Boolean = True
    Public LoginEmployeeID As Integer = 0
    Public AppDate As Date = Date.Now()
    Public CoPharmacy As Boolean = False

    'this is to memorised template
    Public IsMemorised As Boolean = False
    Public SetIsMemo As Boolean = False

    Public chPayeeID As Integer
    Public chPayeeTyp As Integer

    Public PssGridLLordID As Integer
    Public PssGrdPropID As Integer
    Public PssGridUnitID As Integer
    Public jisThermalPrint As Boolean = False
    Public TaxStatus As Boolean = False

    Public MultUserRw As Integer = -1
    Public MultUserCol As Integer = 2
    Public CshaleChecked As Boolean = False

    Public MultUserManArray(MultUserRw, MultUserCol) As String
    Public SetUserAtStart As Boolean = False
    Public userSet As Boolean = True

    Public Newlogin As Boolean = True
    Public LoggedID As Integer = 0
    Public LoggedUser As String = ""
    Public LoggedUserNo As String = "0728172134"
    Public Username As String = ""
    Public RoleID As Integer = 0
    Public SaveUser As Boolean = False
    Public SavePass As Boolean = False
    Public LoginSuccess As Boolean = False
    Public LoginAttempts As Integer = 3
    Dim RemotePath As String = "http://localhost/myWebs/MamboSoftware/Updates/"
    ' Dim RemotePath As String = "http://MamboSoftware.com/Updates/"
    Public LoginDeptID As Integer = 1

    Public failedDownload As Integer = 0
    Public UpdateFileName As String = ""
    Public UpdateFileSize As Integer = 0

#Region "Permissions"

    'this refers to the operation type taking place (1:Add; 2:Edit; 3:Clone; 4:Delete)
    Public RecordOperationMode As Integer = 0

    Public AllowTenant As Boolean = False
    Public AllowLandlord As Boolean = False
    Public AllowProperty As Boolean = False
    Public AllowSupplier As Boolean = False
    Public AllowBanking As Boolean = False
    Public AllowReports As Boolean = False
    Public AllowUnits As Boolean = False

    Public AllowWriteCheque As Boolean = False
    Public AllowBankTransfer As Boolean = False
    Public AllowBankReconciliation As Boolean = False
    Public AllowBankStatement As Boolean = False

    Public AllowAddress As Boolean = False
    Public AllowAccounts As Boolean = False
    Public AllowItems As Boolean = False
    Public AllowEmployees As Boolean = False
    Public AllowRates As Boolean = False
    Public AllowUpdate As Boolean = False
    Public AllowBackUp As Boolean = False
    Public AllowImport As Boolean = False
    Public AllowCoReports As Boolean = False

    Public AllowQuote As Boolean = False
    Public AllowInvoice As Boolean = False
    Public AllowReceivePymt As Boolean = False
    Public AllowCreditNote As Boolean = False
    Public AllowBill As Boolean = False
    Public AllowPayBill As Boolean = False
    Public AllowReceiveCash As Boolean = False
    Public AllowPayCash As Boolean = False

    Public AllowAdd As Boolean = False
    Public AllowEdit As Boolean = False
    Public AllowClone As Boolean = False
    Public AllowView As Boolean = False
    Public AllowDelete As Boolean = False
    Public AllowActivate As Boolean = False
    Public AllowPrint As Boolean = False
    Public AllowExportTo As Boolean = False
    Public AllowEmail As Boolean = False

    Public Sub CoInfoAccess()

        'Access to Address

        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowAddress = aRow.Address_

                Exit For

            End If

        Next

        'Access to Accounts
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowAccounts = aRow.Accounts_

                Exit For

            End If

        Next

        'Access to Items
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowItems = aRow.Items_

                Exit For

            End If

        Next

        'Access to Employees
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowEmployees = aRow.Employees_

                Exit For

            End If

        Next

        'Access to Rates
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowRates = aRow.Rates_

                Exit For

            End If

        Next

        'Access to Update
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowUpdate = aRow.Update_

                Exit For

            End If


        Next

        'Access to BackUp
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowBackUp = aRow.BackUp_

                Exit For

            End If

        Next

        'Access to Import
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowImport = aRow.Import_

                Exit For

            End If

        Next

        'Access to Company Reports
        For Each aRow As MainDataSet.UserCoInfoRow In MainMDI.MyDataSet.UserCoInfo

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowCoReports = aRow.CoReports_
                AllowReports = AllowCoReports
                Exit For

            End If

            ' Call MainMDI.visibleMenus()

        Next

    End Sub

    Public Sub ModulesAccess()

        'Access to Landlord
        For Each aRow As MainDataSet.UserModulesRow In MainMDI.MyDataSet.UserModules

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then 'Set by User

                AllowLandlord = aRow.Landlord_
                'MainMDI.TenantsButton.Enabled = aRow.Address_
                'MainMDI.UnitsButton.Enabled = aRow.Address_
                'MainMDI.PropertiesButton.Enabled = aRow.Address_
                MainMDI.EmployeesButton.Enabled = aRow.Landlord_
                'MainMDI.BankingButton.Enabled = aRow.Address_
                'MainMDI.SuppliersButton.Enabled = aRow.Address_
                'MainMDI.ReportsButton.Enabled = aRow.Address_
                Exit For

            End If

        Next

        'Access to Property 
        For Each aRow As MainDataSet.UserModulesRow In MainMDI.MyDataSet.UserModules

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowProperty = aRow.Property_

                'MainMDI.TenantsButton.Enabled = aRow.Address_
                'MainMDI.UnitsButton.Enabled = aRow.Address_
                MainMDI.MembersButton.Enabled = aRow.Property_
                'MainMDI.LandlordsButton.Enabled = aRow.Landlord_
                'MainMDI.BankingButton.Enabled = aRow.Address_
                'MainMDI.SuppliersButton.Enabled = aRow.Address_
                'MainMDI.ReportsButton.Enabled = aRow.Address_
                MainMDI.CustomerButton.Enabled = aRow.Property_

                Exit For

            End If

        Next

        'Access to Tenant
        For Each aRow As MainDataSet.UserModulesRow In MainMDI.MyDataSet.UserModules

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowTenant = aRow.Tenant_

                '  MainMDI.TenantsButton.Enabled = aRow.Tenant_
                'MainMDI.UnitsButton.Enabled = aRow.Address_
                'MainMDI.PropertiesButton.Enabled = aRow.Property_
                'MainMDI.LandlordsButton.Enabled = aRow.Landlord_
                'MainMDI.BankingButton.Enabled = aRow.Address_
                'MainMDI.SuppliersButton.Enabled = aRow.Address_
                'MainMDI.ReportsButton.Enabled = aRow.Address_

                Exit For

            End If

        Next

        'Access to Supplier
        For Each aRow As MainDataSet.UserModulesRow In MainMDI.MyDataSet.UserModules

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowSupplier = aRow.Supplier_

                'MainMDI.TenantsButton.Enabled = aRow.Tenant_
                'MainMDI.UnitsButton.Enabled = aRow.Address_
                'MainMDI.PropertiesButton.Enabled = aRow.Property_
                'MainMDI.LandlordsButton.Enabled = aRow.Landlord_
                'MainMDI.BankingButton.Enabled = aRow.Address_
                MainMDI.SuppliersButton.Enabled = aRow.Supplier_
                'MainMDI.ReportsButton.Enabled = aRow.Address_
                Exit For

            End If

        Next

        'Access to Units
        For Each aRow As MainDataSet.UserModulesRow In MainMDI.MyDataSet.UserModules

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowUnits = aRow.Unit_

                'MainMDI.TenantsButton.Enabled = aRow.Tenant_
                MainMDI.ReportsButton.Enabled = aRow.Unit_
                'MainMDI.PropertiesButton.Enabled = aRow.Property_
                'MainMDI.LandlordsButton.Enabled = aRow.Landlord_
                'MainMDI.BankingButton.Enabled = aRow.Address_
                'MainMDI.SuppliersButton.Enabled = aRow.Supplier_
                'MainMDI.ReportsButton.Enabled = aRow.Address_

                Exit For

            End If

        Next

    End Sub

    Public Sub FinancialsAccess()

        'Access to Quote
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowQuote = aRow.Quote_

                Exit For
            End If
        Next

        'Access to Invoice
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowInvoice = aRow.Invoice_

                Exit For
            End If
        Next

        'Access to Receive Payment
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowReceivePymt = aRow.ReceivePymt_

                Exit For
            End If
        Next

        'Access to Credit Note
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowCreditNote = aRow.CreditNote_

                Exit For
            End If
        Next

        'Access to Bill
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowBill = aRow.Bill_

                Exit For
            End If
        Next

        'Access to Pay Bill
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowPayBill = aRow.PayBill_

                Exit For
            End If
        Next

        'Access to Receive Cash
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowReceiveCash = aRow.ReceiveCash_

                Exit For
            End If
        Next

        'Access to Pay Cash
        For Each aRow As MainDataSet.UserFinancialsRow In MainMDI.MyDataSet.UserFinancials

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowPayCash = aRow.PayCash_

                Exit For
            End If
        Next

    End Sub

    Public Sub BankingAccess()

        'Access to Write Cheque
        For Each aRow As MainDataSet.UserBankingRow In MainMDI.MyDataSet.UserBanking

            Dim usr = aRow.SetBy

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowWriteCheque = aRow.WriteCheque_

                Exit For
            End If
        Next

        'Access to Bank Transfer
        For Each aRow As MainDataSet.UserBankingRow In MainMDI.MyDataSet.UserBanking

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowBankTransfer = aRow.BankTransfer_

                Exit For
            End If
        Next

        'Access to Bank Reconciliation
        For Each aRow As MainDataSet.UserBankingRow In MainMDI.MyDataSet.UserBanking

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowBankReconciliation = aRow.BankReconciliation_

                Exit For
            End If
        Next

        'Access to Bank Statement
        For Each aRow As MainDataSet.UserBankingRow In MainMDI.MyDataSet.UserBanking

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowBankStatement = aRow.BankStatement_

                Exit For
            End If
        Next

        'Access to Banking
        For Each aRow As MainDataSet.UserBankingRow In MainMDI.MyDataSet.UserBanking

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowBanking = aRow.Banking_

                Exit For
            End If
        Next

    End Sub

    Public Sub RecordsAccess()

        'Access to Add
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowAdd = aRow.Add_

                Exit For

            End If

        Next

        'Access to Edit
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowEdit = aRow.Edit_

                Exit For

            End If

        Next

        'Access to Clone
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowClone = aRow.Clone_

                Exit For

            End If

        Next

        'Access to Delete
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowDelete = aRow.Delete_

                Exit For

            End If

        Next

        'Access to Activate
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowActivate = aRow.Activate_

                Exit For

            End If

        Next

        'Access to View
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowView = aRow.View_

                Exit For

            End If

        Next

        'Access to Print
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowPrint = aRow.Print_

                Exit For

            End If

        Next

        'Access to Print
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowExportTo = aRow.ExportTo_

                Exit For

            End If

        Next

        'Access to Email
        For Each aRow As MainDataSet.UserRecordsRow In MainMDI.MyDataSet.UserRecords

            If aRow.SetBy = "User" And aRow.RoleID = RoleID Then

                AllowEmail = aRow.Email_


                Exit For

            End If

        Next

    End Sub

#End Region

#Region "Login"

    Public myUser As String = ""
    Public myPass As String = ""
    Public coTitle As String = ""

    Public Sub LoginUser()

        'pop up the login dialogform
        Dim frm As New Login

        frm.AttemptsLabel.Text = "Login Attempts left : " & LoginAttempts.ToString()
        frm.ShowDialog()

        'check if user has clicked OK button on the dialogform
        If frm.DialogResult = DialogResult.OK Then

            'fill the dialogform with the userstableadpater
            ' frm.UserTableAdapter.Fill(Login.LoginDataSet.Users)
            Dim uRow As MainDataSet.UsersRow

            'search the database to see if the username and password supplied exit
            MainMDI.UsersTableAdapter.Fill(MainMDI.MyDataSet.Users)
            For Each uRow In MainMDI.MyDataSet.Users

                If uRow.Username = frm.UsernameTextBox.Text AndAlso uRow.Password = frm.PasswordTextBox.Text Then


                    LoginSuccess = True
                    If UsrName = frm.UsernameTextBox.Text And UsrPasswd = frm.PasswordTextBox.Text Then
                        Newlogin = False
                    Else
                        Newlogin = True
                    End If

                    UsrName = frm.UsernameTextBox.Text
                    UsrPasswd = frm.PasswordTextBox.Text

                    Username = uRow.Username
                    LoggedUser = uRow.FirstName & " " & uRow.Surname
                    RoleID = uRow.RoleID
                    LoginUserRoleID = RoleID
                    LoginGroupID = uRow.GroupID
                    LoginEmployeeID = uRow.EmployeeID
                    LoggedID = uRow.UsersID

                    LoginStaffID = LoggedID
                    LoggedUserNo = uRow.LoginPoint
                    LoginDeptID = uRow.DepartmentID

                    'login successful, set all required variables
                    LoginUserRole = MainMDI.MyDataSet.Role.FindByRoleID(RoleID).Role

                    If SaveUser = True Then
                        With My.Settings

                            .myUser = frm.UsernameTextBox.Text
                            .SaveUser = True

                            myUser = frm.UsernameTextBox.Text
                            SaveUser = True

                            .Save()
                        End With
                    Else
                        With My.Settings
                            .myUser = ""
                            .SaveUser = False

                            myUser = ""
                            SaveUser = False

                            .Save()
                        End With
                    End If

                    If SavePass = True Then
                        With My.Settings

                            .myPass = frm.PasswordTextBox.Text
                            .SavePass = True

                            myPass = frm.PasswordTextBox.Text
                            SavePass = True

                            .Save()
                        End With
                    Else
                        With My.Settings

                            .myPass = ""
                            .SavePass = False

                            myPass = ""
                            SavePass = False

                            .Save()
                        End With
                    End If

                    MainMDI.BankingButton.Enabled = True
                    MainMDI.EmployeesButton.Enabled = True
                    MainMDI.MembersButton.Enabled = True
                    MainMDI.ReportsButton.Enabled = True
                    ' MainMDI.TenantsButton.Enabled = True
                    MainMDI.ReportsButton.Enabled = True
                    MainMDI.SuppliersButton.Enabled = True
                    MainMDI.CustomerButton.Enabled = True


                    Exit For

                End If

            Next

            If Not LoginSuccess Then

                'reduce the no of LoginAttempts left
                frm.Close()

                Dim msg As String = ""

                If LoginAttempts > 1 Then

                    msg = "The username and password you supplied were not found" & vbCr & vbCr & _
                    "Please try again"

                ElseIf LoginAttempts = 1 Then

                    msg = "The username and password you supplied were not found" & vbCr & vbCr & _
                    "You have exceeded the permitted three (3) LoginAttempts. The application will shut down..."

                Else

                    Exit Sub

                End If

                MessageBox.Show(msg, _
                "Invalid login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                LoginAttempts -= 1

                frm.Close()

                If LoginAttempts > 0 Then LoginUser()

            End If

        Else 'Cancel

            Beep()
            MainMDI.StatusLabel.Text = "Login procedure cancelled. Click File > Switch User to login"

        End If

        Call LoginRoleAssign()

    End Sub

    Public Sub RemoveMe(ByVal frm As Form)


    End Sub

    Public Sub LoginRoleAssign()

        'General Settings
        For Each mn As ToolStripMenuItem In MainMDI.myMenuStrip.Items
            For Each mnu As ToolStripItem In mn.DropDownItems
                If Not TypeOf (mnu) Is ToolStripSeparator Then
                    If Newlogin = True Then

                        If LoginSuccess = True Then
                            mnu.Enabled = True
                        Else
                            mnu.Enabled = False
                        End If

                    End If

                End If
            Next
        Next


        MainMDI.UserManagementToolStripMenuItem.Enabled = True

        MainMDI.ExitToolStripMenuItem.Enabled = True
        MainMDI.AboutToolStripMenuItem.Enabled = True
        MainMDI.SwitchUserToolStripMenuItem.Enabled = True
        MainMDI.SwitchUserToolStripMenuItem.Text = "Change User"

        If LoginSuccess Then
            MainMDI.LogoutToolStripMenuItem.Enabled = True
            MainMDI.UserAccountToolStripMenuItem.Enabled = True
        Else
            MainMDI.LogoutToolStripMenuItem.Enabled = False
            MainMDI.UserAccountToolStripMenuItem.Enabled = False
        End If

        MainMDI.EmployeesToolStripMenuItem.Visible = False
        MainMDI.SetupUsersToolStripMenuItem.Visible = False

        If RoleID = 1 Then 'Admin

            MainMDI.UserAccountToolStripMenuItem.Enabled = True
            MainMDI.SetupUsersToolStripMenuItem.Enabled = True

            MainMDI.BankingButton.Enabled = True
            MainMDI.EmployeesButton.Enabled = True
            MainMDI.MembersButton.Enabled = True
            MainMDI.ReportsButton.Enabled = True
            MainMDI.SuppliersButton.Enabled = True
            MainMDI.CompanyButton.Enabled = True
            MainMDI.CompanyButton.Enabled = True
            MainMDI.CustomerButton.Enabled = True

            'MainMDI.PayrollReportsButton.Enabled = True

            MainMDI.EmployeesToolStripMenuItem.Visible = True
            MainMDI.SetupUsersToolStripMenuItem.Visible = True

        ElseIf RoleID = 2 Then 'SuperUser

            MainMDI.UserAccountToolStripMenuItem.Enabled = True
            MainMDI.SetupUsersToolStripMenuItem.Enabled = False

        ElseIf RoleID = 3 Then 'User

            MainMDI.UserAccountToolStripMenuItem.Enabled = True
            MainMDI.SetupUsersToolStripMenuItem.Enabled = False

        Else

            MainMDI.SetupUsersToolStripMenuItem.Enabled = False
            MainMDI.UserAccountToolStripMenuItem.Enabled = False

            MainMDI.BankingButton.Enabled = False
            MainMDI.EmployeesButton.Enabled = False
            MainMDI.MembersButton.Enabled = False
            MainMDI.ReportsButton.Enabled = False
            MainMDI.ReportsButton.Enabled = False
            MainMDI.SuppliersButton.Enabled = False
            MainMDI.CompanyButton.Enabled = False
            MainMDI.CustomerButton.Enabled = False

            'MainMDI.PayrollReportsButton.Enabled = False

        End If

        Select Case LoginGroupID

            Case 1 'Staff
                MainMDI.ItemsServicesRequestToolStripMenuItem.Visible = True
                MainMDI.ItemsServicesRequestedToolStripMenuItem.Visible = True
            Case 2 'Supervisor
                MainMDI.ItemsServicesRequestToolStripMenuItem.Visible = True
                MainMDI.ItemsServicesRequestedToolStripMenuItem.Visible = True
            Case 3 'Store
                MainMDI.ItemsServicesRequestToolStripMenuItem.Visible = True
                MainMDI.ItemsServicesRequestedToolStripMenuItem.Visible = True
            Case 4 'Procurement
                MainMDI.ItemsServicesRequestToolStripMenuItem.Visible = True
                MainMDI.ItemsServicesRequestedToolStripMenuItem.Visible = True
            Case 5 'Finance
                MainMDI.ItemsServicesRequestToolStripMenuItem.Visible = True
                MainMDI.ItemsServicesRequestedToolStripMenuItem.Visible = True
        End Select

        MainMDI.UsersManualToolStripMenuItem.Enabled = True
        MainMDI.VideoTutorialsToolStripMenuItem.Enabled = True
        MainMDI.OtherProductsToolStripMenuItem.Enabled = True
        MainMDI.SupportToolStripMenuItem.Enabled = True
        MainMDI.PAYEGuideToolStripMenuItem.Enabled = True
        MainMDI.NIHFRatesToolStripMenuItem.Enabled = True

        If userSet = False Then
            MainMDI.SwitchUserToolStripMenuItem.Enabled = False
            MainMDI.SetupUsersToolStripMenuItem.Enabled = True
        End If

    End Sub

    Public Sub ApplySettings()

        With My.Settings

            'Registration Settings
            isTrial = .isTrial
            isVendor = .isVendor
            isReg = .isReg
            isPaid = .isPaid
            isValid = .isValid
            isActive = .isActive
            instalDate = .instalDate

            'Login Settings
            myUser = .myUser
            myPass = .myPass
            SaveUser = .SaveUser
            SavePass = .SavePass

            'Version settings
            myVersion = .myVersion
            myEmployeeLimit = .myEmployeeLimit
            myPayslipLimit = .myPayslipLimit
            myCustomerLimit = .myCustomerLimit
            mySupplierLimit = .mySupplierLimit
            myItemsLimit = .myItemsLimit

        End With

    End Sub

    Public Function SaveUserGroupProperty(
                           ByVal UserGroupPropertyID As Integer,
                           ByVal UserGroupID As Integer,
                           ByVal PropertyID As String,
                           ByVal myGuid As String,
                           ByVal LastUpdated As DateTime) As Integer

        Dim result As Integer = 0
        Dim mySQL As String = String.Empty
        Dim isNew As Boolean = False 'used for updating the list form

        If UserGroupPropertyID > 0 Then
            mySQL = "UPDATE [UserGroupProperty] SET " &
                "  [UserGroupID] = @UserGroupID" &
                ", [PropertyID] = @PropertyID" &
                ", [myGuid] = @myGuid" &
                ", [LastUpdated] = @LastUpdated" &
                " WHERE ([UserGroupPropertyID] = @UserGroupPropertyID)"
        Else
            isNew = True
            mySQL = "INSERT INTO [UserGroupProperty] " &
                "(" &
                    "  [UserGroupID]" &
                    ", [PropertyID]" &
                    ", [myGuid]" &
                    ", [LastUpdated]" &
                ") Values (" &
                    "  @UserGroupID" &
                    ", @PropertyID" &
                    ", @myGuid" &
                    ", @LastUpdated" &
                ")"
        End If

        Dim paramObj As Object = Nothing
        Dim cmd As Object = Nothing

        Try

            'select the database type here...
            If ACCDB Then
                con = New OleDbConnection(GetConString())
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
            ElseIf SQLDB Then
                SQLCon = New SqlConnection(GetConString())
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
            End If


            If String.IsNullOrEmpty(myGuid) Then
                myGuid = UCase(System.Guid.NewGuid().ToString())
            Else
                If myGuid.Length < 32 Then myGuid = UCase(System.Guid.NewGuid().ToString())
            End If

            cmd.Parameters.AddWithValue("@UserGroupID", UserGroupID)
            cmd.Parameters.AddWithValue("@PropertyID", PropertyID)
            cmd.Parameters.AddWithValue("@myGuid", myGuid)
            cmd.Parameters.AddWithValue("@LastUpdated", Date.Parse(Date.Now()))
            If UserGroupPropertyID > 0 Then cmd.Parameters.AddWithValue("@UserGroupPropertyID", UserGroupPropertyID)

            paramObj = cmd.Parameters

            'If SQLDB Then
            '    If isNew Then result = cmd.ExecuteScalar() Else result = cmd.ExecuteNonQuery()
            'End If
            result = cmd.ExecuteNonQuery()

            cmd = Nothing
            paramObj = Nothing
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            If result = 0 Then

                Dim eMsg As String = "UserGroupProperty could not be saved"
                Call ShowErrorForm(paramObj, eMsg)

            Else

                'add names of the forms that need to be refreshed by this change
                '   result = GetFieldVal("UserGroupProperty", "UserGroupPropertyID", "myGuid LIKE '" & myGuid & "'")

            End If

        Catch ex As Exception

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Dim eMsg As String = "User Group Property save error: " & vbCr & ex.Message
            Call ShowErrorForm(paramObj, eMsg)

        Finally

        End Try

        Return result

    End Function
    Public Sub ResetSettings()

        My.Settings.Reset()
        ApplySettings()

    End Sub

    Public Sub CheckUsers()

        Dim frm As New MainMDI
        frm.UsersTableAdapter.Fill(frm.MyDataSet.Users)
        Dim myArray As Array = frm.MyDataSet.Users.Select("CompanyID =" & MyCompanyID)

        If myArray.Length = 0 Then 'No users exists
            UsersExist = False
        Else
            UsersExist = True
        End If

    End Sub

#End Region

#Region "Network"

    Public Sub listDrives()

        For Each drive As DriveInfo In My.Computer.FileSystem.Drives
            MessageBox.Show(My.Computer.FileSystem.Drives, "Drives in Comp")
        Next

    End Sub

    'Public Function CheckNetwork()

    '    'determine if network is available
    '    Dim isAvailable As Boolean = My.Computer.Network.IsAvailable

    '    Return isAvailable
    '    'Dim msg As String = ""

    '    'If isAvailable = True Then
    '    '    msg = "Network is available"
    '    'Else
    '    '    msg = "There is no network available"
    '    'End If
    '    ' MessageBox.Show(msg, "Network test")

    'End Function

    Public Sub PingComputer()

        'ping another computer
        Dim msg As String = ""
        Dim sUrl As String = "" ' websiteTextBox.Text

        Dim siteResponds As Boolean = False
        siteResponds = My.Computer.Network.Ping(sUrl)

        If siteResponds = True Then
            msg = "The computer " & sUrl & "is available"
        Else
            msg = "The computer " & sUrl & "is not available"
        End If

        MessageBox.Show(msg, "Ping IP")

    End Sub

    Public Sub UploadFiles()
        'upload a file using http
        My.Computer.Network.UploadFile("C:\fke.pdf", "http://MamboSoftware.com/upload.pdf", "cyber", "jamondo")

    End Sub

    Public Sub HashPassword()

        'hash code of password
        Dim sha1CryptoService As Security.Cryptography.SHA1CryptoServiceProvider = New Security.Cryptography.SHA1CryptoServiceProvider()
        Dim byteValue() As Byte = System.Text.Encoding.UTF8.GetBytes("passwordString")
        Dim hashValue() As Byte = sha1CryptoService.ComputeHash(byteValue)

        'MessageBox.Show(hashValue())

    End Sub

#End Region

    Public Sub AllowModule()

        Dim Allow As Boolean = False

        Dim myVal As Integer = 0
        Dim myRow As MainDataSet.UserModulesRow

        MainMDI.UserModulesTableAdapter.Fill(MainMDI.MyDataSet.UserModules)
        For Each myRow In MainMDI.MyDataSet.UserModules

            If myRow.SetBy = "Users" Then 'Deal only with the users' set roles

                If RoleID = myRow.RoleID Then 'Admin

                    'coInfo = myRow.CompanyInfo
                    'buyer = myRow.BuyerInfo
                    'sale = myRow.SalesInfo
                    'projects = myRow.Project
                    'phase = myRow.Phase
                    'unit = myRow.Unit
                    'financing = myRow.Financing
                    'reporting = myRow.Reporting

                    Exit For ' there is only one role at a time

                End If

            End If

        Next

    End Sub

    Public Function AllowAccess()

        Dim Allow As Boolean = False

        Dim myVal As Integer = 0
        Dim myRow As MainDataSet.UserModulesRow

        'mainMDI.UserModulesTableAdapter.Fill(mainMDI.myDataSet.UserModules)
        For Each myRow In MainMDI.MyDataSet.UserModules

            If myRow.SetBy = "Users" Then 'Deal only with the users' set roles

                If RoleID = myRow.RoleID Then 'Admin

                    'coInfo = myRow.CompanyInfo
                    'buyer = myRow.BuyerInfo
                    'sale = myRow.SalesInfo
                    'projects = myRow.Project
                    'phase = myRow.Phase
                    'unit = myRow.Unit
                    'financing = myRow.Financing
                    'reporting = myRow.Reporting

                End If

            End If

        Next

        Return Allow

    End Function

    Public Function AllowSave()

        Dim Allow As Boolean = False

        'Reset the CheckBoxes to the database values
        Dim myVal As Integer = 0
        Dim myRow As MainDataSet.JournalRow

        'For Each myRow In MainMDI.MyDataSet.UserModules

        '    'If Defaults Then

        '    '    If myRow.SetBy = "Defaults" Then
        '    '        myVal = myRow.RoleID
        '    '    End If

        '    'End If

        'Next

        Return Allow

    End Function

    Public Sub MDIMenu()
        'should take care of HotKeys, Alt-combination

    End Sub

    Public Sub MDIButtons()
        'Should take care of Hot Keys

    End Sub

    Public Sub FormButtons()
        'Save, Save&Close, Edit/Detail, Delete, Activate, Preview, Print, Email

    End Sub

    Public Sub RightMouseButton()
        'should take care of HotKeys


    End Sub

    Public Sub Reports()
        'should take care of report print, export, email

    End Sub

#Region "Settings"

    Private Sub ColourRange()

        'Dim ColorChoice As String
        'For Each ColorChoice In [Enum].GetNames(GetType(KnownColor))
        '   ' MainMDI.ColourComboBox.Items.Add(ColorChoice)
        'Next

    End Sub

    Declare Function GetUserName Lib "advapi32.dll" Alias _
      "GetUserNameA" (ByVal lpBuffer As String, _
      ByRef nSize As Integer) As Integer

    Public Function GetUserName() As String
        Dim iReturn As Integer
        Dim userName As String
        userName = New String(CChar(" "), 50)
        iReturn = GetUserName(userName, 50)
        GetUserName = userName.Substring(0, userName.IndexOf(Chr(0)))
    End Function

#End Region

End Module
