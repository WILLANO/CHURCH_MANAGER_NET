Imports System.Data.SqlClient
Imports System.IO
Imports Microsoft.SqlServer.Management.Smo
Public Class frmBackOffice
    Dim Filename As String
    Dim Allowed As Boolean
    Declare Function Wow64DisableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean
    Declare Function Wow64EnableWow64FsRedirection Lib "kernel32" (ByRef oldvalue As Long) As Boolean
    Private Sub btnCategories_Click(sender As System.Object, e As System.EventArgs) Handles btnCategories.Click
        GetUserPermission("Categories", LblUserType.Text)
        If Allowed Then
            ItemsList.Close()
            ItemsList.isAsset = 0
            Call OpenChildForm(ItemsList)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnRegistration_Click(sender As System.Object, e As System.EventArgs) Handles btnRegistration.Click
        GetUserPermission("Registration", LblUserType.Text)
        If Allowed Then
            AccountsList.Close()

            With AccountsList

                '.AccountsBindingSource.Filter = "CompanyID =" & MyCompanyID & "OR  CompanyID = 0"
                .Text = " Chart of Accounts"

            End With

            Call OpenChildForm(AccountsList)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnLogs_Click(sender As System.Object, e As System.EventArgs) Handles btnLogs.Click
        GetUserPermission("Logs", LblUserType.Text)
        If Allowed Then
            Call OpenChildForm(PettyCash)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BackUpProc()

        Try

            Cursor = Cursors.WaitCursor
            MainMDI.StatusLabel.Text = "Ready" = "Backuping data, please wait..."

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
                            MainMDI.StatusLabel.Text = "Ready" = "You data has been successfully backuped"

                        Else
                            MainMDI.StatusLabel.Text = "Ready" = "Backup cancelled..."
                            Cursor = Cursors.Default
                        End If
                    Else

                        System.IO.File.Copy(mySourceFile, myDestinyFile)
                        LastBackupPath = myNewFolder
                        Cursor = Cursors.Default
                        MainMDI.StatusLabel.Text = "You data has been successfully backuped"

                    End If
                Else

                    Cursor = Cursors.Default
                    MainMDI.StatusLabel.Text = "Ready"

                End If

            End If

        Catch ex As Exception
            MsgBox("An error occurred" & vbCr & vbCr & _
                   "Your data was not backuped. Please alert Mambo Software" & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
            Cursor = Cursors.Default
            MainMDI.StatusLabel.Text = "Ready" = "Backup failed!"

        End Try

        Cursor = Cursors.Default


    End Sub
    Dim LastBackupPath As String = ""

    Private Sub RestoreProc()

        Try

            Cursor = Cursors.WaitCursor
            MainMDI.StatusLabel.Text = "Ready" = "Restoring you data to last backup, please wait..."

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
                MainMDI.StatusLabel.Text = "Ready" = "Data successfully restored"

            Else
                Cursor = Cursors.Default
                MainMDI.StatusLabel.Text = "Ready" = "Data restoration cancelled"
            End If

            Cursor = Cursors.Default

        Catch ex As Exception
            MessageBox.Show("An Error occurred." & vbCr & vbCr & _
                   "Please alert Mambo Software to address this error" & vbCr & vbCr & _
                   "(" & ex.Message & ")", "Data Restore Error", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            MainMDI.StatusLabel.Text = "Ready" = "Data restoration failed"
            Cursor = Cursors.Default

        End Try


    End Sub

    Sub Backup()
        Try

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnDBBackup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDBBackup.Click
        GetUserPermission("DB Backup", LblUserType.Text)
        If Allowed Then
            With My.Settings
                LastBackupPath = .BackUpPath
            End With


            Call BackUpProc()
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnDBRestore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDBRestore.Click
        ' GetUserPermission("DB Restore", LblUserType.Text)

        Try
            '  Call RestoreProc()
            SendOpenSMS.Close()
            Call OpenChildForm(SendOpenSMS)

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Sub LogOut()
        Dim st As String = "Successfully logged out"
        LogFunc(lblUser.Text, st)
        Me.Hide()
    End Sub
    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancel.Click
    End Sub

    Private Sub btnMinimize_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMinimize.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub


    Private Sub btnSupplier_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSupplier.Click
        GetUserPermission("Supplier", LblUserType.Text)
        If Allowed Then
            ItemDepreciationList.Close()
            Call OpenChildForm(ItemDepreciationList)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnPurchase_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchase.Click
        GetUserPermission("Purchase", LblUserType.Text)
        If Allowed Then
            MemberList.Close()
            Call OpenChildForm(MemberList)

        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPayment.Click


        GetUserPermission("Expense Type Master", LblUserType.Text)
        If Allowed Then

            MainMDI.StatusLabel.Text = "Direct Expenses ... "

            Dim CurTitleNam As String = " Direct Expenses"

            For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
                If ChildForm.Text = CurTitleNam Then
                    ChildForm.BringToFront()
                    MainMDI.StatusLabel.Text = "The same form is already open for other purposes!"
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


        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnExpenseType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpenseType.Click
       

        GetUserPermission("Payment", LblUserType.Text)
        If Allowed Then
            EmployeeList.Close()
            Call OpenChildForm(EmployeeList)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    Private Sub btnExpense_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpense.Click
        GetUserPermission("Expense Master", LblUserType.Text)
        If Allowed Then
            RequestForm.Close()
            isNewReq = True
            If LoginGroupID = 11 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Authorised to do Requisitions, Contact Treasury Department"
                Exit Sub
            Else
                Call OpenChildForm(RequestForm)

            End If
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub BtnVoucher_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnVoucher.Click
        GetUserPermission("Vourcher", LblUserType.Text)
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
                    MainMDI.StatusLabel.Text = "No Permissions to view the list"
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

    Private Sub btnWarehouseType_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnWarehouseType.Click
       
    End Sub

    Private Sub btnWarehouse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnWarehouse.Click
        'GetUserPermission("Warehouse", LblUserType.Text)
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

    Private Sub btnStockTransfer_Issue_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStockTransfer_Issue.Click
        GetUserPermission("Stock Transfer/Issue", LblUserType.Text)
        If Allowed Then

            MainMDI.StatusLabel.Text = "Tithes & COntributions ... "

            Dim CurTitleNam As String = " Tithes & COntributions"

            For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
                If ChildForm.Text = CurTitleNam Then
                    ChildForm.BringToFront()
                    MainMDI.StatusLabel.Text = "The same form is already open for other purposes!"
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
            Journ = "Tithes & Offering"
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
                .JournalDataGridCustomerID.HeaderText = "Member"
                .dgridName.Visible = False
                .dgridName.HeaderText = "Member"
                ' .dgvproviderID.Visible = False

                .JournalBindingSource.Filter = "Active = 1 And TransTypeID = 8 And TableID = 1 And CompanyID =" & MyCompanyID
                .Text = " Direct Receipts"
                .dgridJournalNo.HeaderText = "ReceiptNo"

            End With

            Call OpenChildForm(frm)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub btnKeyboard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKeyboard.Click
        Dim old As Long
        If Environment.Is64BitOperatingSystem Then
            If Wow64DisableWow64FsRedirection(old) Then
                Process.Start("osk.exe")
                Wow64EnableWow64FsRedirection(old)
            End If
        Else
            Process.Start("osk.exe")
        End If
    End Sub

    Private Sub btnWorkPeriodReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPOSRecord.Click
        GetUserPermission("Pos Record", LblUserType.Text)
        If Allowed Then
            frmContributions.Close()
            Call OpenChildForm(frmContributions)

        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnCompanyInfo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCompanyInfo.Click
        GetUserPermission("Company Master", LblUserType.Text)
        If Allowed Then
            Call CompanyInfo()

        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSetting.Click
        GetUserPermission("Settings", LblUserType.Text)
        If Allowed Then
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnPurchaseReturn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchaseReturn.Click
        GetUserPermission("Purchase Return", LblUserType.Text)
        If Allowed Then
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
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnBarcodeLabelPrinting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBarcodeLabelPrinting.Click
        Dim Count As Integer = 0
        PettyCash.Close()
        Call OpenChildForm(PettyCash)

        '   If Count = 0 Then Call OpenChildForm(PettyCash)
    End Sub

    Private Sub Timer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer3.Tick
        Cursor = Cursors.Default
        Timer3.Enabled = False
    End Sub

    Private Sub Timer4_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer4.Tick
        lblDateTime.Text = Now.ToString("dddd, dd MMMM yyyy hh:mm:ss tt")
    End Sub

    Private Sub btnProductMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProductMaster.Click
        GetUserPermission("Categories", LblUserType.Text)
        If Allowed Then
            ItemsList.Close()
            ItemsList.isAsset = 2
            Call OpenChildForm(ItemsList)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnPurchaseOrder_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPurchaseOrder.Click
        GetUserPermission("Categories", LblUserType.Text)
        If Allowed Then
            ItemsList.Close()
            ItemsList.isAsset = 1
            Call OpenChildForm(ItemsList)
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnWorkPeriod_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnWorkPeriod.Click
        GetUserPermission("POS Work Period", LblUserType.Text)
        If Allowed Then
            Dim MyAcc As Integer = 0
            AccountsList.Close()

            With AccountsList

                .AcTypeID = 6
                .isBank = True
                .AccountsBindingSource.Filter = "AccountTypeID = 6" 'OR CompanyID = " & MyCompanyID & " And AccountTypeID = 6"
                .Text = " Bank Accounts"

            End With

            Call OpenChildForm(AccountsList)
            'Call BeginReconciliation(MyAcc)
            'MainMDI.StatusLabel.Text = "Ready" = "Bank reconiliation ... "

        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnRacking_Click(sender As System.Object, e As System.EventArgs) Handles btnRacking.Click
        GetUserPermission("Racking", LblUserType.Text)
        If Allowed Then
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
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnProductsLocation_Click(sender As System.Object, e As System.EventArgs) Handles btnProductsLocation.Click
        GetUserPermission("Products Location", LblUserType.Text)
        If Allowed Then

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
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnAccountingReports_Click(sender As System.Object, e As System.EventArgs) Handles btnAccountingReports.Click
        GetUserPermission("Accounting Reports", LblUserType.Text)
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

                MainMDI.StatusLabel.Text = "Bank Statement for the Period " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
            Else
                MainMDI.StatusLabel.Text = "Operation Canceled..."
            End If

        Catch ex As Exception
            MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
        End Try
    End Sub

    Private Sub btnUnit_Click(sender As System.Object, e As System.EventArgs) Handles btnUnit.Click
        GetUserPermission("Unit Master", LblUserType.Text)

        If Allowed Then
            Try

                rptDateSelectRlt = 0

                SelectAccount.ShowDialog()

                If MySelectRslt = 1 Then

                    frmAccountStatement.Close()

                    'call the form with the report
                    'The parameters and Datasource settings is done 
                    'on the report form load
                    Call OpenChildForm(frmAccountStatement)

                    MainMDI.StatusLabel.Text = "Account Statement for the Period " & CDate(rptStartDate).ToString(" dd - MMM - yyyy ") & " to " & CDate(rptEndDate).ToString(" dd - MMM - yyyy ")
                Else
                    MainMDI.StatusLabel.Text = "Operation Canceled..."
                End If

            Catch ex As Exception
                MsgBox("Unable to open the Report! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
            End Try
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    Private Sub btnPOSReport_Click(sender As System.Object, e As System.EventArgs) Handles btnPOSReport.Click
        GetUserPermission("POS Report", LblUserType.Text)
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
        Journ = "Bank Transfer/Withdrawals"
        JournNoGen = "MT "

        Call AddJournal()
        Call RefreshJournalList()
    End Sub

    Private Sub btnStockAdjustment_Click(sender As System.Object, e As System.EventArgs)
        GetUserPermission("DB Restore", LblUserType.Text)
        If Allowed Then
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSalesReturn_Click(sender As System.Object, e As System.EventArgs) Handles btnSalesReturn.Click
        GetUserPermission("Sales Return", LblUserType.Text)
        If Allowed Then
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
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnWallet_Click(sender As System.Object, e As System.EventArgs) Handles btnWallet.Click
        GetUserPermission("Wallet", LblUserType.Text)
        If Allowed Then
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnCreditCustomer_Click(sender As System.Object, e As System.EventArgs) Handles btnCreditCustomer.Click
        GetUserPermission("Credit Customer", LblUserType.Text)
        If Allowed Then
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnStockAdjustment_Click_1(sender As System.Object, e As System.EventArgs) Handles btnStockAdjustment.Click
        GetUserPermission("Stock Adjustment", LblUserType.Text)

        If Allowed Then
            SupplierList.Close()
            Call OpenChildForm(SupplierList)


        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnSalesmanMaster_Click(sender As System.Object, e As System.EventArgs) Handles btnSalesmanMaster.Click
        GetUserPermission("Salesman Master", LblUserType.Text)
        If Allowed Then
        Else
            MessageBox.Show("Permission Denied", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    Sub GetUserPermission(ByRef Role As String, ByRef Usertype As String)
        Allowed = True
 
    End Sub

    Private Sub lblDateTime_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblDateTime.Click

    End Sub

    Private Sub frmBackOffice_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.lblUser.Text = LoggedUser & " (" & LoginUserRole & ")"

    End Sub
End Class