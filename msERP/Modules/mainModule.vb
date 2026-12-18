Imports System.Data
Imports System.Data.OleDb
Imports System.Configuration

Imports System.Windows.Forms
Imports System.ComponentModel
Imports ChurchManagement.MainDataSet
Imports ChurchManagement.MainDataSetTableAdapters

Module mainModule

    Public NoImage As String = Application.StartupPath & "\NoImage.png"

    'this retrieves the Company Initials
    Public AppPath As String = ""

    Public rowsAffect As Integer = 0
    Public rtnOBJD As Integer = 0
    Public rtnOBItmID As Integer = 0
    Public rtnOBValID As Integer = 0

    Public BillPosted As Boolean = False
    Public ChkBillRecd As Boolean = False

    Public ExRate As Double = 1.0
    Public FCurrencyID As Integer = 0

    Public SourcePath As String = My.Application.Info.DirectoryPath

    Dim myTrnsTyp As Integer

    Public MyCompanyID As Integer = 1 'Active Company
    Public UserSwitched As Boolean = False
    Public UsersExist As Boolean = False
    Public isNewReq As Boolean = False

    Public rptReconID As Integer = 0
    Public mySQLRows As New OleDbCommand
    Public mySQLString As String = ""
    Public mySQLdr As OleDbDataReader
    Public tAbbr As String = String.Empty
    Public isImportData As Boolean = False
    Public colCount As Integer = 80
    Public myGrid(,) As String

    Public rptCsSupplierID As Integer = 0

    Public _TransType As Integer = 0
    Public _jTransTypeRpt As Integer = 0
    Public rptSection As String = ""
    Public isCOPY As Boolean = False
    Public isMakePurchase As Boolean = False

    Public LoginProjectIDs As String = "1, 2"

#Region "Declarations"

    'User Login
    Public logoff As Integer = 0
    Public LoginStaffID As Integer = 0
    Public LoginUserName As String = ""
    Public LoginUserRoleID As Integer = 0
    Public LoginUserRole As String = ""
    Public LoginGroupID As Integer = 0

    Public msPrintMessageBoxResult As Integer = 0


    Public UsrName As String = ""
    Public UsrPasswd As String = ""

    'User audit
    Public OperationID As Integer = 0 '(1-Add; 2-Edit; 3-Delete)
    Public AuditTransNo As String = ""
    Public AuditTransTypeID As Integer = 0
    Public AuditAmount As Double = 0.0

    Public i As Integer = 0

    Public ClientCat As Integer = 0
    Public Clientresult As Integer = 0

    Public YearSelectRlt As Integer = 0
    Public YearEndingID As Integer = 0


    Public MySelectRslt As Integer = 0
    Public MySelectID As Integer = 0
    Public MyStartDate As Date = Date.Today()
    Public MyEndDate As Date = Date.Today()

    Public rptDateSelectRlt As Integer = 0
    Public rptStartDate As Date = Date.Today()
    Public rptEndDate As Date = Date.Today()
    Public rptBankID As Integer = 0
    Public rptInkind As Boolean = False
    Public rptTableID As Integer = 0
    Public rptInKindSelectID As Integer = 0
    Public myComboTableName As String = ""


    Public rptMyID As Integer
    Public rptTitle As String = ""
    Public rptJournNo As String = ""

    Public ActFlag As Integer= 0
    Public CurrentActID As Integer = 0

    Public CurrentMyID As Integer = 0

    Public TaxFlag As Integer = 0

    Public ActionStatus As String = ""
    Public ACTYP As Integer = 0

    Public JFYClosed As Boolean = False

    Public StockActID As Integer = 0

    Public ItemTaxID As Integer = 0
    Public ItemActID As Integer = 0
    Public ItemSupplierID As Integer = 0
    Public JournalActID As Integer = 0
    Public JournalSupplierID As Integer = 0
    Public JournalCustomerID As Integer = 0
    Public JournalClassID As Integer = 0

    Public ReconCounter As Integer = 0

    Public _PayeeID As Integer = 0

    Public _SelectedClientID As Integer = 0


    Public _JCrDrID As Integer = 0
    Public _JDCrDrID As Integer = 0
    Public _Posting As Boolean
    Public _ClosedFY As Boolean
    Public _TableID As Integer = 0
    Public Journ As String = ""

    Public _ClntID As Integer = 0
    Public _ActID As Integer = 0

    Public _JournActID As Integer = 0
    Public JournNo As String = ""
    Public JournDate As Date = Date.Today()
    Public JournNoGen As String = ""
    Public JournMemo As String = ""
    Public JournActBSTyp As Integer = 0
    Public JournAccountID1 As Integer = 0
    Public JournAccountID2 As Integer = 0

    Public _ARPDrCrID As Integer = 0

    Public JournItmTyp As Integer = 0 'Item Type
    Public JournItmBank As Integer = 0 'Bank/AR Account
    Public JournExpAct As Integer = 0 'Expense Account
    Public JournItmIncome As Integer = 0 'Items Income Account
    Public JournItmAsset As Integer = 0 'Items Income Account
    Public JournItmCOGS As Integer = 0 'Items COSG Account
    Public JournItmStockInH As Integer = 0 'Items Stock in Hand Account
    Public JournItmStockInTrs As Integer = 0 'Items Stock in Transit Account

    Public TrnsFlag As Integer = 0

    Public JournItmCost As Double = 0.0 'Item Cost
    Public JournItmSP As Double = 0.0 'Selling Price

    Public JournARAmt As Double = 0.0
    Public JournAPAmt As Double = 0.0
    Public JournAmount As Double = 0.0

    Public JournNameID As Integer = 0
    Public JournTableID As Integer = 0
    Public JournTableName As String

    'Variable for opening bal (items, customers, suppliers and accounts)
    Public _OBTransType As Integer = 0
    Public _OBJCrDrID As Integer = 0

    Public OBalCapitalDrCr As Integer = 0
    Public OBalSupCustDrCr As Integer = 0

    Public _OBPosting As Boolean
    Public _OBClosedFY As Boolean
    Public OBJourn As String = ""
    Public OBJournNo As String = ""
    Public OBJournNoGen As String = ""

    Public Delivered As Boolean = False

#End Region

#Region "ChildForm Operations"

    ''' <summary>
    ''' Sets parameters for ChildForm and opens is as child of the SplitContainer.Panel1
    ''' </summary>
    ''' <param name="cForm">Required: Name of form to open</param>
    ''' <param name="Operation">Optional: None, New, Clone or Edit as operations</param>
    ''' <param name="recordID">Optional: Record to Clone or Edit</param>
    ''' <remarks></remarks>

    Public Function EditMode(ByVal EditForm As String, ByVal recordID As Integer)
        '
        Dim OpenRead As String = ""

        Dim myNewID As Integer = 0
        Dim paramObj As Object = Nothing
        Dim result As Integer = 0


        Return OpenRead

    End Function

    Public myAccessLevelID As Integer = 5
    Public myProcedureID As Integer = 0
    Public myProcedureTransTypeID As Integer = 0

    Public Function EditComboChildSMS(ByVal frm As Form, ByVal myID As Integer) As Boolean

        Dim done As Boolean = False
        Dim txted As String = frm.Text.Replace("New", " ").Replace("Edit", " ").Replace("Clone", " ").Replace("Refresh", " ").Replace(":", " ").Trim
        txted = txted.Replace(" ", "")

        frm.Tag = myID
        'frm.AccountID = AcReceivableID
        frm.WindowState = FormWindowState.Normal
        frm.StartPosition = FormStartPosition.CenterParent

        Select Case myAccessLevelID

            Case 5 'All

                Dim result As DialogResult = frm.ShowDialog
                If result = Windows.Forms.DialogResult.OK Then done = True

            Case 4 'Add/Edit

                Dim result As DialogResult = frm.ShowDialog
                If result = Windows.Forms.DialogResult.OK Then done = True

            Case 3 'Add

                Dim result As DialogResult = frm.ShowDialog
                If result = Windows.Forms.DialogResult.OK Then done = True

            Case Else 'View

                done = False

        End Select

        Return done

        'Tag it here

    End Function

    Public Sub ListReminder(ByVal SName As String, ByVal JournalID As Integer)
        'List reminders
        Dim li As New ListViewItem
        li.Text = SName
        li.Tag = JournalID

    End Sub

    Public Function SearchRecord(ByVal table As String, ByVal fields As Array, ByVal criteria As String,
                                 Optional ByVal filter1 As String = "", Optional ByVal filter2 As String = "", Optional ByVal filter3 As String = "") As Integer

        Dim SearchID As Integer = 0

        Return SearchID

    End Function

#End Region

    Public trashCan As String = ""

    ''' <summary>
    ''' Deletes files that could not be deleted while the program is running
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ClearTrashCan()

        If trashCan <> "" Then
            Dim trash() As String = trashCan.Split("|")
            For Each tras As String In trash
                If System.IO.File.Exists(tras) Then System.IO.File.Delete(tras)
            Next
            trashCan = ""
        End If

    End Sub

    Public Sub CloseListForms()

        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            ChildForm.BringToFront()
            ChildForm.Close()
        Next

        MainMDI.MainSplitContainer.Panel2.Controls.Clear()
        Call ListForms()

    End Sub

    Public Sub RefreshPORequests()

    End Sub

    Public Sub FormatTMe(ByVal TxtBox As TextBox, Optional ByVal myDec As Integer = 0)

        Try
            Dim tDec As String = ""
            While myDec > 0
                If tDec = "" Then tDec = ".0" Else tDec &= "0"
                myDec -= 1
            End While

            If TxtBox.Text = "" Then 'if it is null
                TxtBox.Text = "0" & tDec
            Else
                Dim fig As Decimal = TxtBox.Text 'check if it is multiple zeros, <> 0
                If fig = 0 Then
                    TxtBox.Text = "0" & tDec
                Else 'the textbox has a value which needs to be rounded off to nearest 5 cents
                    Dim myMod As Decimal = TxtBox.Text Mod 0.05D

                    If myMod >= 0 AndAlso myMod < 0.025 Then
                        fig = System.Math.Round((fig - myMod), 2, MidpointRounding.AwayFromZero)
                    ElseIf myMod >= 0.025 Then
                        fig = System.Math.Round((fig - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
                    End If

                    TxtBox.Text = fig.ToString("###,###" & tDec) 'finally format the result

                End If
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Format Error!")
            'Finally
            'Return Box.Text 'send the result back to the requesting textbox
        End Try

    End Sub
    Public Sub ValidateTMe(ByVal TxtBox As TextBox, ByVal myPrec As Integer, Optional ByVal Typ As Integer = 0, Optional ByVal myDec As Integer = 0)

        If Typ = 0 Then 'Text 
            If Len(TxtBox.Text) > myPrec Then
                System.Console.Beep()
                Do Until Len(TxtBox.Text) = myPrec
                    TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, myPrec)
                Loop
            End If

        Else 'Numeric 

            Dim X As Integer 'the character supplied

            'reformat for decimal: 
            If TxtBox.Text <> "" Then
                If TxtBox.Text = "." Then 'if only . is supplied, add a leading 0
                    TxtBox.Text = "0."
                End If

                ''check for decimal'' this code doesnt look right!!!
                'If Microsoft.VisualBasic.Right(TxtBox.Text, 1) = ".0" Then
                '    System.Console.Beep() '1000, 3000)
                '    TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                'End If

                'check for repeating decimal, right to left
                X = 1
                Do Until Len(TxtBox.Text) = X
                    If Mid(TxtBox.Text, X, 1) = "." Then
                        Exit Do
                    End If
                    X = X + 1
                Loop

                ''check if maximum precision is exceeded
                'If X > myPrec Then 'trim all figures from the right
                '    System.Console.Beep()
                '    MessageBox.Show("The number you entered is larger than permissible" & vbCr & vbCr & _
                '    "Please enter a figure not exceeding 9,999,999,999,999.99", "Data Overflow", _
                '    MessageBoxButtons.OK, MessageBoxIcon.Hand)
                '    Do Until Len(TxtBox.Text) = myPrec
                '        TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                '    Loop
                'End If

                If Len(TxtBox.Text) <> X Then
                    If Microsoft.VisualBasic.Right(TxtBox.Text, 1) = "." Then
                        System.Console.Beep() '1000, 3000)
                        TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                    End If
                End If

                'check for - or / or * or +; user wants calculator?
                If Microsoft.VisualBasic.Left(TxtBox.Text, 1) = "-" Or Microsoft.VisualBasic.Left(TxtBox.Text, 1) = "+" Or IsNumeric(Microsoft.VisualBasic.Left(TxtBox.Text, 1)) Then
                    If Microsoft.VisualBasic.Right(TxtBox.Text, 1) = "-" _
                    Or Microsoft.VisualBasic.Right(TxtBox.Text, 1) = "+" _
                    Or Microsoft.VisualBasic.Right(TxtBox.Text, 1) = "/" _
                    Or Microsoft.VisualBasic.Right(TxtBox.Text, 1) = "*" Then
                        Dim frm As New Calculator
                        frm.FirstTextBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                        frm.ResultTextBox.Text = frm.FirstTextBox.Text
                        frm.SignLabel.Text = Microsoft.VisualBasic.Right(TxtBox.Text, 1)
                        frm.SecondTextBox.Focus()
                        frm.SecondTextBox.SelectAll()
                        TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                        Dim result As DialogResult = frm.ShowDialog
                        If result = DialogResult.OK Then
                            TxtBox.Text = frm.R
                        End If
                    End If
                End If

                'check for long decimals (>myDec)
                X = InStr(TxtBox.Text, ".")
                If TxtBox.Text <> "" Then
                    If X < Len(TxtBox.Text) - myDec AndAlso X <> 0 Then 'trim to 'myDec' dp (add rounding up!)
                        'System.Console.Beep() '1000, 3000)
                        Do Until X = Len(TxtBox.Text) - myDec
                            TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                        Loop
                    End If
                End If

                'check for space
                TxtBox.Text = LTrim(Trim(TxtBox.Text))

                'check for numeric
                If Not IsNumeric(TxtBox.Text) Then
                    If TxtBox.Text <> "" Then
                        System.Console.Beep() '1000, 3000)
                        Do Until IsNumeric(TxtBox.Text)
                            TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                        Loop

                        If Len(TxtBox.Text) = 0 Then
                            TxtBox.Text = 0
                        End If
                    End If
                End If

            End If

            TxtBox.SelectionStart = Len(TxtBox.Text)

        End If

    End Sub

    Public Function RT5(ByVal fig As Double)

        If fig < 0 OrElse Not fig.ToString.Contains("#") Then Return fig

        Dim myMod As Decimal = fig Mod 0.05D
        If myMod >= 0 AndAlso myMod < 0.025 Then
            fig = System.Math.Round((fig - myMod), 2, MidpointRounding.AwayFromZero)
        ElseIf myMod >= 0.025 Then
            fig = System.Math.Round((fig - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
        End If

        Return fig

    End Function

    Public Sub EditRequest(ByVal MyID As Integer, ByVal PO As Boolean, ByVal Iss As Boolean)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        RequestForm.Close()

        With RequestForm

            .DataSource = .MyDataSet
            .POID = MyID
            .POCreated = PO
            .Issued = Iss

        End With

        Call OpenChildForm(RequestForm)

    End Sub

#Region "Title"

    Public Sub AddTitle()

        Call AddMessage()

        'close the dialog form to reopen it again
        TitleDialog.Close()

        With TitleDialog
            .DataSource = .MyDataSet
            .TitleID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(TitleDialog)

    End Sub

    Public Sub EditTitle(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        TitleDialog.Close()

        With TitleDialog

            .DataSource = .MyDataSet
            .TitleID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(TitleDialog)

    End Sub

    Public Sub CloneTitle(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        TitleDialog.Close()

        With TitleDialog

            .DataSource = .MyDataSet
            .TitleID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(TitleDialog)

    End Sub

    Public Sub DeleteTitle(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New TitleList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Title?  " & _
        "You cannot undo once deleted.", _
        "Delete Title", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.TitleRow
                MyRow = frm.MyDataSet.Title.FindByTitleID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.TitleTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Title."
                End If

                Call RefreshTitleList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Title: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshTitleList()

        TitleList.TitleTableAdapter.Fill(TitleList.MyDataSet.Title)

    End Sub

#End Region

#Region "Items"

    Public Sub AddItem()

        Call AddMessage()

        'close the dialog form to reopen it again
        ItemsDialog.Close()

        With ItemsDialog
            .DataSource = .MyDataSet
            .ItemID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(ItemsDialog)

    End Sub

    Public Sub EditItem(ByVal MyID As Integer, ByVal MyPurchTax As Integer, ByVal MyCOGSAc As Integer, ByVal MySeller As Integer, ByVal MyIncomeAc As Integer, ByVal MySalesTax As Integer, ByVal MyPymtMtd As Integer, ByVal MyAssetAc As Integer, ByVal MyBankAc As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        ItemsDialog.Close()

        With ItemsDialog

            .DataSource = .MyDataSet
            .ItemID = MyID
            .PurchTaxID = MyPurchTax
            .COGSAcID = MyCOGSAc
            .SellerID = MySeller
            .IncomeAcID = MyIncomeAc
            .SalesTaxID = MySalesTax
            .PymtMethodID = MyPymtMtd
            .AssetAcID = MyAssetAc
            .BankAcID = MyBankAc
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(ItemsDialog)

    End Sub

    Public Sub CloneItem(ByVal MyID As Integer, ByVal MyPurchTax As Integer, ByVal MyCOGSAc As Integer, ByVal MySeller As Integer, ByVal MyIncomeAc As Integer, ByVal MySalesTax As Integer, ByVal MyPymtMtd As Integer, ByVal MyAssetAc As Integer, ByVal MyBankAc As Integer)


        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        ItemsDialog.Close()

        With ItemsDialog

            .DataSource = .MyDataSet
            .ItemID = MyID
            .PurchTaxID = MyPurchTax
            .COGSAcID = MyCOGSAc
            .SellerID = MySeller
            .IncomeAcID = MyIncomeAc
            .SalesTaxID = MySalesTax
            .PymtMethodID = MyPymtMtd
            .AssetAcID = MyAssetAc
            .BankAcID = MyBankAc
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(ItemsDialog)

    End Sub

    Public Sub DeleteItem(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Item?  " & _
        "You cannot undo once deleted.", _
        "Delete Item", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try

                'Call procedure to delete all the Transactions 
                'related to this Item
                Call DelTransactions(myID, 6) '1:Item CategoryID

                'Call delete record
                Dim MyRow As MainDataSet.ItemsRow
                MyRow = ItemsList.MyDataSet.Items.FindByItemID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = ItemsList.ItemsTableAdapter.Update(ItemsList.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Item."
                End If

                Call RefreshItemList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Item: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshItemList()

        ItemsList.ItemsTableAdapter.Fill(ItemsList.MyDataSet.Items)
        JournalDialog.ItemsTableAdapter.Fill(JournalDialog.MyDataSet.Items)

    End Sub

#End Region

#Region "Accounts"

    Public Sub AddAccount(Optional ByVal AcTypeID As Integer = 1)

        Call AddMessage()

        'close the dialog form to reopen it again
        AccountsDialog.Close()

        With AccountsDialog
            .DataSource = .MyDataSet
            .AccountID = 0
            .AccountTypeID = AcTypeID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(AccountsDialog)

    End Sub

    Public Sub EditAccount(ByVal myID As Integer, ByVal MyTax As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        AccountsDialog.Close()

        With AccountsDialog

            .DataSource = .MyDataSet
            .AccountID = myID
            .TaxID = MyTax
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(AccountsDialog)

    End Sub

    Public Sub CloneAccount(ByVal myID As Integer, ByVal MyTax As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        AccountsDialog.Close()

        With AccountsDialog

            .DataSource = .MyDataSet
            .AccountID = myID
            .TaxID = MyTax
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(AccountsDialog)

    End Sub

    Public Sub DeleteAccount(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Account?  " & _
        "You cannot undo once deleted.", _
        "Delete Account", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try

                'Call procedure to delete all the Transactions 
                'related to this Accounts
                Call DelTransactions(myID, 5) '5:Accounts CategoryID

                'Call delete record
                Dim MyRow As MainDataSet.AccountsRow
                MyRow = MainMDI.MyDataSet.Accounts.FindByAccountID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = MainMDI.AccountsTableAdapter.Update(MainMDI.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Account."
                End If

                Call RefreshAccountList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Account: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshAccountList()

        AccountsList.AccountsTableAdapter.Fill(AccountsList.MyDataSet.Accounts)
        ItemsDialog.AccountsTableAdapter.Fill(ItemsDialog.MyDataSet.Accounts)
        MainMDI.AccountsTableAdapter.Fill(MainMDI.MyDataSet.Accounts)
        JournalList.AccountsTableAdapter.Fill(JournalList.MyDataSet.Accounts)

    End Sub

#End Region

#Region "Journal"

    Public Sub AddJournal()

        Call AddMessage()

        Dim CurTitleNam As String = " " & Journ & " Entry"

        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                MainMDI.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        OperationID = 1

        Dim frm As New JournalDialog

        With frm

            'Assign Values
            ._ClntID = _ClntID
            ._ActID = _ActID

            ._OperationID = OperationID
            ._TableID = _TableID
            ._TransType = _TransType
            ._JCrDrID = _JCrDrID
            ._JDCrDrID = _JDCrDrID
            ._Posting = _Posting
            ._ClosedFY = _ClosedFY
            .Journ = Journ
            .JournNoGen = JournNoGen


            .DataSource = .MyDataSet
            .JournalID = 0

            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
            .Text = " " & Journ & " Entry"

        End With

        Call OpenChildForm(frm)

        'JournalDialog = Nothing


    End Sub

    Public Sub EditJournal(ByVal MyID As Integer, ByVal MyTransAct As Integer, ByVal MyTransClass As Integer, ByVal MySupplier As Integer, ByVal MyCustomer As Integer, ByVal MyDepositTo As Integer, ByVal MyPymtMtd As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        Dim CurTitleNam As String = " " & Journ & " Entry"

        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                MainMDI.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        OperationID = 2

        Dim frm As New JournalDialog

        With frm

            'Assign Values
            ._ClntID = _ClntID
            ._ActID = _ActID

            ._OperationID = OperationID
            ._TableID = _TableID
            ._TransType = _TransType
            ._JCrDrID = _JCrDrID
            ._JDCrDrID = _JDCrDrID
            ._Posting = _Posting
            ._ClosedFY = _ClosedFY
            .Journ = Journ
            .JournNoGen = JournNoGen


            .DataSource = .MyDataSet
            .JournalID = MyID
            .TransAccount = MyTransAct
            .ClassofTrans = MyTransClass
            .Supplier = MySupplier
            .Customer = MyCustomer
            .DepositTo = MyDepositTo
            .PymtMtd = MyPymtMtd

            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
            .Text = " " & Journ & " Entry"

        End With

        Call OpenChildForm(frm)

        'JournalDialog = Nothing

    End Sub

    Public Sub CloneJournal(ByVal MyID As Integer, ByVal MyTransAct As Integer, ByVal MyTransClass As Integer, ByVal MySupplier As Integer, ByVal MyCustomer As Integer, ByVal MyDepositTo As Integer, ByVal MyPymtMtd As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        Dim CurTitleNam As String = " " & Journ & " Entry"

        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            If ChildForm.Text = CurTitleNam Then
                ChildForm.BringToFront()
                MainMDI.StatusLabel.Text = "The same form is already open for other purposes!"
                Exit Sub
                Exit For
            End If
        Next

        OperationID = 1

        Dim frm As New JournalDialog

        With frm

            'Assign Values
            ._ClntID = _ClntID
            ._ActID = _ActID

            ._OperationID = OperationID
            ._TableID = _TableID
            ._TransType = _TransType
            ._JCrDrID = _JCrDrID
            ._JDCrDrID = _JDCrDrID
            ._Posting = _Posting
            ._ClosedFY = _ClosedFY
            .Journ = Journ
            .JournNoGen = JournNoGen


            .DataSource = .MyDataSet
            .JournalID = MyID
            .TransAccount = MyTransAct
            .ClassofTrans = MyTransClass
            .Supplier = MySupplier
            .Customer = MyCustomer
            .DepositTo = MyDepositTo
            .PymtMtd = MyPymtMtd

            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True
            .Text = " " & Journ & " Entry"

        End With

        Call OpenChildForm(frm)

        'frm = Nothing

    End Sub

    Public Sub DeleteJournal(ByVal myID As Integer)

        'Check transaction Type
        MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)
        myTrnsTyp = 0
        Dim itmQuan As Double = 0
        Dim itmBal As Double = 0
        Dim MyAmtDue As Double = 0.0
        Dim MyTotalAmt As Double = 0.0
        Dim MyPOID As Integer = 0
        Dim MyConvertedJID As Integer = 0

        Dim MyRefundable As Boolean = False

        Dim MyJRow As MainDataSet.JournalRow

        Dim myActive As Boolean

        MyJRow = MainMDI.MyDataSet.Journal.FindByJournalID(myID)
        myTrnsTyp = MyJRow.TransTypeID
        myActive = MyJRow.Active

        Dim TestCovJID = MyJRow.ConvertedJID
        If TestCovJID Is DBNull.Value Then
        Else
            MyConvertedJID = MyJRow.ConvertedJID
        End If

        MyTotalAmt = MyJRow.TotalAmt
        MyAmtDue = MyJRow.AmtDue

        'Check if the Record is active or not
        If myActive = True Then

            If myTrnsTyp = 3 Or myTrnsTyp = 5 Or myTrnsTyp = 22 Or myTrnsTyp = 23 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "System does not allow deletion of Payments and Refunds"
                Exit Sub 'exit sub
            End If
            If myTrnsTyp = 4 Then
                MyPOID = MyJRow.ConvertedJID

                If MyTotalAmt <> MyAmtDue Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "You cannot delete this Bill"
                    Exit Sub 'exit sub
                Else
                    Dim MyPORow As MainDataSet.JournalRow
                    MyPORow = MainMDI.MyDataSet.Journal.FindByJournalID(MyPOID)
                    MyPORow.ConvertedJID = 0
                    MyPORow.BillRecd = False
                End If

            End If

            Dim MyStkRow As MainDataSet.StockRow
            Dim MyStkArray As Array = MainMDI.MyDataSet.Stock.Select("JournalID =" & myID)
            For Each MyStkRow In MyStkArray
                itmQuan += MyStkRow.Quantity
                itmBal += MyStkRow.StockBal

            Next

            If myTrnsTyp = 2 Or myTrnsTyp = 6 Then
                If itmQuan <> itmBal Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "The Journal Selected Cannot be deleted"
                    Exit Sub 'exit sub

                End If
            End If

            'If is a Invoice, confirm whether is paid or not
            If myTrnsTyp = 1 Then

                If MyTotalAmt <> MyAmtDue Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "You cannot delete this invoice"
                    Exit Sub 'exit sub
                Else

                    Dim MySRow As MainDataSet.StockRow
                    Dim MySArray As Array = MainMDI.MyDataSet.Stock.Select("JournalID =" & myID)
                    For Each MySRow In MySArray
                        Dim rtnID As Integer = MySRow.RtnBSID
                        Dim Quan As Integer = MySRow.Quantity
                        Dim BSItemID As Integer = MySRow.ItemID
                        Dim MyAffectedStkRow As MainDataSet.StockRow
                        Dim MyAffectedStockArray As Array = MainMDI.MyDataSet.Stock.Select("JournalBSID =" & rtnID & "And ItemID =" & BSItemID)
                        For Each MyAffectedStkRow In MyAffectedStockArray
                            If MyAffectedStkRow.Quantity <> MyAffectedStkRow.StockBal Then
                                MyAffectedStkRow.StockBal += Quan
                            End If

                        Next
                    Next

                End If

            End If

            If myTrnsTyp = 14 Then 'Cash Purchse, Delete the fund line

                Dim Ks As Integer = DeleteRecordSQL("Journal", "ConvertedJID = " & myID)

            End If
            If myTrnsTyp = 11 Then

                'Check Whether the Cr Memo is Refunded
                If MyJRow.Refunded = True Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "You cannot delete this Cr Memo because some amount is already Refunded"
                    Exit Sub
                End If
                'Dim MyRefArray as Array=mdiaccounts.MyDataSet.Journal.Select("

                Dim MySRow As MainDataSet.StockRow
                Dim MySArray As Array = MainMDI.MyDataSet.Stock.Select("JournalID =" & myID)
                For Each MySRow In MySArray
                    Dim rtnID As Integer = MySRow.RtnBSID
                    Dim Quan As Integer = MySRow.Quantity
                    Dim BSItemID As Integer = MySRow.ItemID
                    Dim MyAffectedStkRow As MainDataSet.StockRow
                    Dim MyAffectedStockArray As Array = MainMDI.MyDataSet.Stock.Select("JournalBSID =" & rtnID & "And ItemID =" & BSItemID)
                    For Each MyAffectedStkRow In MyAffectedStockArray
                        MyAffectedStkRow.StockBal -= Quan
                    Next
                Next

            End If

            If myTrnsTyp = 12 Then
                'Check Whether the Dr Memo is Refunded
                If MyJRow.Refunded = True Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "You cannot delete this Dr Memo because some amount is already Refunded"
                    Exit Sub
                End If

                Dim MySRow As MainDataSet.StockRow
                Dim MySArray As Array = MainMDI.MyDataSet.Stock.Select("JournalID =" & myID)
                For Each MySRow In MySArray
                    Dim rtnID As Integer = MySRow.RtnBSID
                    Dim Quan As Integer = MySRow.Quantity
                    Dim BSItemID As Integer = MySRow.ItemID
                    Dim MyAffectedStkRow As MainDataSet.StockRow
                    Dim MyAffectedStockArray As Array = MainMDI.MyDataSet.Stock.Select("JournalBSID =" & rtnID & "And ItemID =" & BSItemID)
                    For Each MyAffectedStkRow In MyAffectedStockArray
                        If MyAffectedStkRow.Quantity <> MyAffectedStkRow.StockBal Then
                            MyAffectedStkRow.StockBal += Quan
                        End If

                    Next
                Next

            End If

        Else

        End If

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Journal?  " & _
        "You cannot undo once deleted.", _
        "Delete Journal", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then

            OperationID = 3 'Delete

            Try

                If myActive = True Then

                    If myTrnsTyp = 11 Then

                        'Get the Invoice Affected
                        Dim CreditAmt As Double
                        If MyTotalAmt <> MyAmtDue Then
                            CreditAmt = MyTotalAmt - MyAmtDue
                        Else
                            CreditAmt = MyTotalAmt
                        End If
                        Dim MyInvRow As MainDataSet.JournalRow
                        MyInvRow = MainMDI.MyDataSet.Journal.FindByJournalID(MyConvertedJID)
                        If MyInvRow Is Nothing Then
                        Else

                            MyInvRow.BeginEdit()
                            MyInvRow.AmtDue += CreditAmt
                            If MyInvRow.Credits >= CreditAmt Then
                                MyInvRow.Credits -= CreditAmt
                            Else
                                MyInvRow.Credits = 0.0
                            End If
                            MyInvRow.Paid = False
                            MyInvRow.EndEdit()
                            MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet)

                        End If

                    ElseIf myTrnsTyp = 12 Then

                        'Get the Invoice Affected
                        Dim CreditAmt As Double
                        If MyTotalAmt <> MyAmtDue Then
                            CreditAmt = MyTotalAmt - MyAmtDue
                        Else
                            CreditAmt = MyTotalAmt
                        End If

                        MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)

                        Dim MyBillRow As MainDataSet.JournalRow
                        Dim MyPORow As MainDataSet.JournalRow

                        MyPORow = MainMDI.MyDataSet.Journal.FindByJournalID(MyConvertedJID)
                        If MyPORow.BillRecd = True Then
                            Dim MyBillArray As Array = MainMDI.MyDataSet.Journal.Select("TransTypeID = 4 And ConvertedJID =" & MyConvertedJID)
                            For Each MyBillRow In MyBillArray

                                MyBillRow.BeginEdit()
                                MyBillRow.AmtDue += CreditAmt
                                If MyBillRow.Credits >= CreditAmt Then
                                    MyBillRow.Credits -= CreditAmt
                                Else
                                    MyBillRow.Credits = 0.0
                                End If
                                MyBillRow.Paid = False
                                MyBillRow.EndEdit()
                                MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet)

                            Next
                        End If

                        MyPORow.BeginEdit()
                        MyPORow.AmtDue += CreditAmt
                        If MyPORow.Credits >= CreditAmt Then
                            MyPORow.Credits -= CreditAmt
                        Else
                            MyPORow.Credits = 0.0
                        End If
                        MyPORow.Paid = False
                        MyPORow.EndEdit()
                        MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet)

                    End If

                End If


                'Update Audit Trail and Delete the Journal
                'Track the transaction
                Dim MyRow As MainDataSet.JournalRow
                MyRow = JournalList.MyDataSet.Journal.FindByJournalID(myID)
                'Get value
                AuditTransNo = MyRow.JournalNo
                AuditTransTypeID = MyRow.TransTypeID
                AuditAmount = MyRow.TotalAmt

                'Call delete record
                'Update the Stock
                MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet)
                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                Call DelJournal(myID)
                Call TransactionAudit()

                MainMDI.StatusLabel.Text = "Record deleted successfully."

                Call RefreshJournalList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Journal: " & ex.Message)
            End Try

        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshJournalList()

        JournalList.JournalTableAdapter.Fill(JournalList.MyDataSet.Journal)
        CustomerManager.JournalTableAdapter.Fill(CustomerManager.MyDataSet.Journal)
        SupplierManager.JournalTableAdapter.Fill(SupplierManager.MyDataSet.Journal)

    End Sub

    Public Sub TransactionAudit()

        Try
            'Track the transaction
            Dim MyRow As MainDataSet.AuditTrailRow

            MyRow = MainMDI.MyDataSet.AuditTrail.NewAuditTrailRow

            With MyRow

                .OperationID = OperationID
                .Dated = Date.Now()
                .TransNo = AuditTransNo
                .TransTypeID = AuditTransTypeID
                .Amount = AuditAmount
                .UserID = LoginStaffID
                .CompanyID = MyCompanyID

            End With

            MainMDI.MyDataSet.AuditTrail.AddAuditTrailRow(MyRow)
            MainMDI.AuditTrailTableAdapter.Update(MainMDI.MyDataSet)

        Catch ex As Exception
            MessageBox.Show("Problem Occured: " & ex.Message)
        End Try

    End Sub

#End Region

#Region "Reconciliation"

    Public Sub Reconcile()

        'close the dialog form to reopen it again
        ReconciliationDialog.Close()

        If con.State = ConnectionState.Open Then con.Close()

        Dim frm As New ReconciliationDialog

        With frm

            .DialogReconcBegBalTextBox.Text = ReconciliatonWizard.DialogBankReconciliationWizardBegBalTextBox.Text
            .DialogReconcEndBalTextBox.Text = ReconciliatonWizard.DialogBankReconciliationWizardEndBalTextBox.Text
            .DialogReconcBankChargesTextBox.Text = ReconciliatonWizard.DialogBankReconciliationWizardBankChargesTextBox.Text
            .DialogReconcIntChargedTextBox.Text = ReconciliatonWizard.DialogBankReconciliationWizardIntEarnedTextBox.Text
            .ActReconID = ReconciliatonWizard.DialogBankReconciliationWizardAccountComboBox.SelectedValue

            .BalanceDiffTextBox.Text = .DialogReconcBegBalTextBox.Text - .DialogReconcEndBalTextBox.Text

        End With
        'frm.Show()
        Call OpenChildForm(frm)

        frm = Nothing

    End Sub

    Public Sub BeginReconciliation(ByVal MyID As Integer)

        'close the dialog form to reopen it again
        ReconciliatonWizard.Close()

        With ReconciliatonWizard
            .DataSource = .MyDataSet
            .MyAccountID = MyID
        End With

        Call OpenChildForm(ReconciliatonWizard)

    End Sub

#End Region

#Region "Members/Customers"

    Public Sub AddMember()

        Call AddMessage()

        'close the dialog form to reopen it again
        MemberDialog.Close()

        With MemberDialog
            .DataSource = .MyDataSet
            .CustomerID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(MemberDialog)

    End Sub

    Public Sub EditMember(ByVal MyID As Integer, ByVal MyTitleID As Integer, ByVal MyActID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        MemberDialog.Close()

        With MemberDialog

            .DataSource = .MyDataSet
            .CustomerID = MyID
            .TitleID = MyTitleID
            .AccountID = MyActID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(MemberDialog)

    End Sub

    Public Sub CloneMember(ByVal MyID As Integer, ByVal MyTitleID As Integer, ByVal MyActID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        MemberDialog.Close()

        With MemberDialog

            .DataSource = .MyDataSet
            .CustomerID = MyID
            .TitleID = MyTitleID
            .AccountID = MyActID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(MemberDialog)

    End Sub


    Public Sub MyDelete(ByVal tableName As String, ByVal id As Integer, ByVal PK As String)

        Dim t As Integer = 0

        Try



            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM " & tableName & " WHERE " & PK & " = " & id, con)
            dr = delRows.ExecuteReader()
            t = dr.RecordsAffected
            dr.Close()
            con.Close()

            ' End If

        Catch ex As Exception
            MessageBox.Show("Error Deleting the Record! " & ex.Message, "Error")
        End Try

        If t > 0 Then
            MainMDI.StatusLabel.Text = "Record successfully deleted"
        Else
            MainMDI.StatusLabel.Text = "Record was not deleted"
        End If

    End Sub

    Private Function MyDelChild(ByVal tableName As String, ByVal id As Integer, ByVal level As Integer) As DataSet

        'Dim t As Integer = 0

        ''If there is child table, delete related records first
        'If con.State = ConnectionState.Open Then con.Close()
        'If con.State = ConnectionState.Closed Then con.Open()
        ''tableName = "Title"
        '' find tables with relationships
        'Dim SchemaTable As DataTable = con.GetOleDbSchemaTable(OleDbSchemaGuid.Foreign_Keys, New Object() {Nothing, Nothing, Nothing})
        ''
        ''find our table
        'Dim tds As New DataSet()
        ''Dim PKNam = MainMDI.MyDataSet.Subjects.C

        ''PKNam.

        'For int As Integer = 0 To SchemaTable.Rows.Count - 1

        '    Dim TestSch As String = SchemaTable.Rows(int).Item("PK_Table_Name").ToString()

        '    If SchemaTable.Rows(int).Item("PK_Table_Name").ToString() = tableName Then

        '        'deleted record has child tables
        '        'pick details of the child records from child table (TableName, ColName and IDs)
        '        Dim pkName As String = SchemaTable.Rows(int).Item("PK_Column_Name").ToString()
        '        Dim cTable As String = SchemaTable.Rows(int).Item("FK_Table_Name").ToString()
        '        Dim fkCol As String = SchemaTable.Rows(int).Item("FK_Column_Name").ToString()
        '        Dim cTPK As String = GetPF(cTable)

        '        Dim SQL As String = "DELETE * FROM " & cTable & " WHERE " & fkCol & " = " & id

        '        Dim dr As OleDbDataReader
        '        Dim delRows As New OleDbCommand(SQL, con)
        '        dr = delRows.ExecuteReader()
        '        t = dr.RecordsAffected
        '        dr.Close()

        '    End If

        'Next

        'con.Close()

        'Return ds

    End Function

    Public Sub DeleteMember(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "


        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Member?  " & _
        "You cannot undo once deleted.", _
        "Delete Member", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try

                'Call procedure to delete all the Transactions 
                'related to this Customer
                Call DelTransactions(myID, 1) '1:Customer CategoryID

                'Call delete record
                Dim MyRow As MainDataSet.CustomerRow
                MyRow = MemberList.MyDataSet.Customer.FindByCustomerID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = MemberList.CustomerTableAdapter.Update(MemberList.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Member."
                End If

                Call RefreshMemberList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Member: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub ManageMember(ByVal myID As Integer, ByVal myAcID As Integer)

        MainMDI.StatusLabel.Text = "Managing Member ... "

        CustomerManager.Close()

        With CustomerManager

            .CustMangCustomerBindingSource.Filter = "CustomerID = " & myID
            .QuotationsJournalBindingSource.Filter = "TransTypeID = 20 And TableID = 1 And NameID = " & myID
            .InvoicesJournalBindingSource.Filter = "TransTypeID = 1 And TableID = 1 And NameID = " & myID
            .PaymentsJournalBindingSource.Filter = "TransTypeID = 5 And TableID = 1 And NameID = " & myID
            .CrNotesJournalBindingSource.Filter = "TransTypeID = 11 And TableID = 1 And NameID = " & myID
            .AccountIDTextBox.Text = myAcID
            .CustIDTextBox.Text = myID

        End With

        Call OpenChildForm(CustomerManager)

    End Sub

    Public Sub RefreshMemberList()

        MemberList.CustomerTableAdapter.Fill(MemberList.MyDataSet.Customer)

    End Sub


    Public Sub AddCustomer()

        Call AddMessage()

        'close the dialog form to reopen it again
        CustomerDialog.Close()

        With CustomerDialog
            .DataSource = .MyDataSet
            .CustomerID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(CustomerDialog)

    End Sub

    Public Sub EditCustomer(ByVal MyID As Integer, ByVal MyTitleID As Integer, ByVal MyActID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        CustomerDialog.Close()

        With CustomerDialog

            .DataSource = .MyDataSet
            .CustomerID = MyID
            .TitleID = MyTitleID
            .AccountID = MyActID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(CustomerDialog)

    End Sub

    Public Sub CloneCustomer(ByVal MyID As Integer, ByVal MyTitleID As Integer, ByVal MyActID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        CustomerDialog.Close()

        With CustomerDialog

            .DataSource = .MyDataSet
            .CustomerID = MyID
            .TitleID = MyTitleID
            .AccountID = MyActID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(CustomerDialog)

    End Sub

    Public Sub DeleteCustomer(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Customer?  " & _
        "You cannot undo once deleted.", _
        "Delete Customer", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try

                'Call procedure to delete all the Transactions 
                'related to this Customer
                Call DelTransactions(myID, 1) '1:Customer CategoryID

                'Call delete record
                Dim MyRow As MainDataSet.CustomerRow
                MyRow = CustomerList.MyDataSet.Customer.FindByCustomerID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = CustomerList.CustomerTableAdapter.Update(CustomerList.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Customer."
                End If

                Call RefreshCustomerList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Customer: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If

    End Sub

    Public Sub ManageCustomer(ByVal myID As Integer, ByVal myAcID As Integer)

        MainMDI.StatusLabel.Text = "Managing Customer ... "

        CustomerManager.Close()

        With CustomerManager

            .CustMangCustomerBindingSource.Filter = "CustomerID = " & myID
            .QuotationsJournalBindingSource.Filter = "TransTypeID = 20 And TableID = 1 And NameID = " & myID
            .InvoicesJournalBindingSource.Filter = "TransTypeID = 1 And TableID = 1 And NameID = " & myID
            .PaymentsJournalBindingSource.Filter = "TransTypeID = 5 And TableID = 1 And NameID = " & myID
            .CrNotesJournalBindingSource.Filter = "TransTypeID = 11 And TableID = 1 And NameID = " & myID
            .AccountIDTextBox.Text = myAcID
            .CustIDTextBox.Text = myID

        End With

        Call OpenChildForm(CustomerManager)

    End Sub

    Public Sub RefreshCustomerList()

        CustomerList.CustomerTableAdapter.Fill(CustomerList.MyDataSet.Customer)

    End Sub

#End Region


#Region "Member Note"

    Public Sub AddMemberNote(Optional ByVal MemberID As Integer = 0)

        Call AddMessage()

        'close the dialog form to reopen it again
        MemberNotesDialog.Close()

        With MemberNotesDialog
            .DataSource = .MyDataSet
            .NoteID = 0
            .CustomerIDComboBox.Tag = MemberID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(MemberNotesDialog)

    End Sub

    Public Sub EditMemberNote(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        MemberNotesDialog.Close()

        With MemberNotesDialog

            .DataSource = .MyDataSet
            .NoteID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(MemberNotesDialog)

    End Sub

    Public Sub CloneMemberNote(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        MemberNotesDialog.Close()

        With MemberNotesDialog

            .DataSource = .MyDataSet
            .NoteID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(MemberNotesDialog)

    End Sub

    Public Sub DeleteMemberNote(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Member Note?  " & _
        "You cannot undo once deleted.", _
        "Delete Member Note", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record

                MainMDI.CustomerNoteTableAdapter.Fill(MainMDI.MyDataSet.CustomerNote)
                Dim MyRow As MainDataSet.CustomerNoteRow
                MyRow = MainMDI.MyDataSet.CustomerNote.FindByNoteID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = MainMDI.CustomerNoteTableAdapter.Update(MainMDI.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Member Note."
                End If

                Call RefreshMemberNoteList()
                If con.State = ConnectionState.Open Then con.Close()
                For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
                    If ChildForm.Name = "MemberNotesList" Then
                        ChildForm.BringToFront()
                        ChildForm.WindowState = FormWindowState.Minimized
                        ChildForm.WindowState = FormWindowState.Maximized
                        Exit For
                    End If
                Next

            Catch ex As Exception
                MessageBox.Show("Problem deleting Member Note: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshMemberNoteList()

        MemberNotesList.CustomerNoteTableAdapter.Fill(MemberNotesList.MyDataSet.CustomerNote)

    End Sub

#End Region


#Region "Pastoral"

    Public Sub AddPastoral()

        Call AddMessage()

        'close the dialog form to reopen it again
        PastoralDialog.Close()

        With PastoralDialog
            .DataSource = .MyDataSet
            .PastorID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(PastoralDialog)

    End Sub

    Public Sub EditPastoral(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        PastoralDialog.Close()

        With PastoralDialog

            .DataSource = .MyDataSet
            .PastorID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(PastoralDialog)

    End Sub

    Public Sub ClonePastoral(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        PastoralDialog.Close()

        With PastoralDialog

            .DataSource = .MyDataSet
            .PastorID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(PastoralDialog)

    End Sub

    Public Sub DeletePastoral(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Pastoral Details?  " & _
        "You cannot undo once deleted.", _
        "Delete Pastoral", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record

                MainMDI.PastoralTableAdapter.Fill(MainMDI.MyDataSet.Pastoral)
                Dim MyRow As MainDataSet.PastoralRow
                MyRow = MainMDI.MyDataSet.Pastoral.FindByPastoralID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = MainMDI.PastoralTableAdapter.Update(MainMDI.MyDataSet.Pastoral)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Pastoral."
                End If

                Call RefreshPastoralList()
                If con.State = ConnectionState.Open Then con.Close()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Pastoral: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshPastoralList()

        PastoralList.PastoralTableAdapter.Fill(PastoralList.MyDataSet.Pastoral)

    End Sub

#End Region

#Region "Activity"

    Public Sub AddActivity()

        Call AddMessage()

        'close the dialog form to reopen it again
        ActivityDialog.Close()

        With ActivityDialog
            .DataSource = .MyDataSet
            .ActivityID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(ActivityDialog)

    End Sub

    Public Sub EditActivity(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        ActivityDialog.Close()

        With ActivityDialog

            .DataSource = .MyDataSet
            .ActivityID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(ActivityDialog)

    End Sub

    Public Sub CloneActivity(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        ActivityDialog.Close()

        With ActivityDialog

            .DataSource = .MyDataSet
            .ActivityID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(ActivityDialog)

    End Sub

    Public Sub DeleteActivity(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Activity?  " & _
        "You cannot undo once deleted.", _
        "Delete Activity", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim frm As New ActivityList

                frm.ActivityTableAdapter.Fill(frm.MyDataSet.Activity)
                Dim MyRow As MainDataSet.ActivityRow
                MyRow = frm.MyDataSet.Activity.FindByActivityID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.ActivityTableAdapter.Update(frm.MyDataSet.Activity)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Activity."
                End If

                Call RefreshActivityList()
                If con.State = ConnectionState.Open Then con.Close()
                'For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
                '    If ChildForm.Name = "MemberNotesList" Then
                '        ChildForm.BringToFront()
                '        ChildForm.WindowState = FormWindowState.Minimized
                '        ChildForm.WindowState = FormWindowState.Maximized
                '        Exit For
                '    End If
                'Next

            Catch ex As Exception
                MessageBox.Show("Problem deleting Activity: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshActivityList()

        ActivityList.ActivityTableAdapter.Fill(ActivityList.MyDataSet.Activity)

    End Sub

#End Region

#Region "Supplier"

    Public Sub AddSupplier()

        Call AddMessage()

        'close the dialog form to reopen it again
        SupplierDialog.Close()

        With SupplierDialog
            .DataSource = .MyDataSet
            .SupplierID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(SupplierDialog)

    End Sub

    Public Sub EditSupplier(ByVal MyID As Integer, ByVal MyTitleID As Integer, ByVal MyActID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        SupplierDialog.Close()

        With SupplierDialog

            .DataSource = .MyDataSet
            .SupplierID = MyID
            .TitleID = MyTitleID
            .AccountID = MyActID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(SupplierDialog)

    End Sub

    Public Sub CloneSupplier(ByVal MyID As Integer, ByVal MyTitleID As Integer, ByVal MyActID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        SupplierDialog.Close()

        With SupplierDialog

            .DataSource = .MyDataSet
            .SupplierID = MyID
            .TitleID = MyTitleID
            .AccountID = MyActID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(SupplierDialog)

    End Sub

    Public Sub DeleteSupplier(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Supplier?  " & _
        "You cannot undo once deleted.", _
        "Delete Supplier", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try

                'Call procedure to delete all the Transactions 
                'related to this Supplier
                Call DelTransactions(myID, 2) '2:Supplier CategoryID


                'Call delete record
                Dim MyRow As MainDataSet.ProviderRow
                MyRow = SupplierList.MyDataSet.Provider.FindByProviderID(myID)
                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = SupplierList.ProviderTableAdapter.Update(SupplierList.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Supplier."
                End If

                Call RefreshSupplierList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Supplier: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub ManageSupplier(ByVal myID As Integer, ByVal myAcID As Integer)

        MainMDI.StatusLabel.Text = "Managing Supplier ... "

        SupplierManager.Close()

        With SupplierManager

            .SupplierMangProviderBindingSource.Filter = "EmployeeID = " & myID
            .POJournalBindingSource.Filter = "TransTypeID = 2 And TableID = 2 And NameID = " & myID
            .BillsJournalBindingSource.Filter = "TransTypeID = 4 And TableID = 2 And NameID = " & myID
            .PaymentsJournalBindingSource.Filter = "TransTypeID = 3 And TableID = 2 And NameID = " & myID
            .DrNotesJournalBindingSource.Filter = "TransTypeID = 12 And TableID = 2 And NameID = " & myID
            .AccountIDTextBox.Text = myAcID
            .CustIDTextBox.Text = myID

        End With

        Call OpenChildForm(SupplierManager)

    End Sub

    Public Sub RefreshSupplierList()

        SupplierList.EmployeeTableAdapter.Fill(SupplierList.MyDataSet.Employee)
        ItemsDialog.EmployeeTableAdapter.Fill(ItemsDialog.MyDataSet.Employee)

        SupplierList.ProviderTableAdapter.Fill(SupplierList.MyDataSet.Provider)
        ItemsDialog.ProviderTableAdapter.Fill(ItemsDialog.MyDataSet.Provider)

    End Sub

#End Region

#Region "Other Clients"

    Public Sub AddOther()

        Call AddMessage()

        'close the dialog form to reopen it again
        OtherDialog.Close()

        With OtherDialog
            .DataSource = .MyDataSet
            .OtherID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(OtherDialog)

    End Sub

    Public Sub EditOther(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        OtherDialog.Close()

        With OtherDialog

            .DataSource = .MyDataSet
            .OtherID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(OtherDialog)

    End Sub

    Public Sub CloneOther(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        OtherDialog.Close()

        With OtherDialog

            .DataSource = .MyDataSet
            .OtherID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(OtherDialog)

    End Sub

    Public Sub DeleteOther(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New OtherList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Other Client?  " & _
        "You cannot undo once deleted.", _
        "Delete Other Client", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try

                'Call procedure to delete all the Transactions 
                'related to this Other Clients
                Call DelTransactions(myID, 9) '9:Other Clients CategoryID

                'Call delete record
                Dim MyRow As MainDataSet.OtherRow
                MyRow = frm.MyDataSet.Other.FindByOtherID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.OtherTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Other Client."
                End If

                Call RefreshOtherList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Other Client: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshOtherList()

        OtherList.OtherTableAdapter.Fill(OtherList.MyDataSet.Other)

    End Sub


    Public Sub DeleteCurrentOther(ByVal myID As Integer)

        Try
            'Call delete record
            Dim frm As New OtherList
            frm.OtherTableAdapter.Fill(frm.MyDataSet.Other)

            Dim MyRow As MainDataSet.OtherRow

            MyRow = frm.MyDataSet.Other.FindByOtherID(myID)

            MyRow.Delete()

            frm.OtherTableAdapter.Update(frm.MyDataSet)

            Call RefreshOtherList()

        Catch ex As Exception
            MessageBox.Show("Error occured while deleting Other", ex.Message)
        End Try

    End Sub

#End Region

#Region "Class of Transaction"

    Public Sub AddClass()

        Call AddMessage()

        'close the dialog form to reopen it again
        ClassOfTransDialog.Close()

        With ClassOfTransDialog
            .DataSource = .MyDataSet
            .ClassID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(ClassOfTransDialog)

    End Sub

    Public Sub EditClass(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        ClassOfTransDialog.Close()

        With ClassOfTransDialog

            .DataSource = .MyDataSet
            .ClassID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(ClassOfTransDialog)

    End Sub

    Public Sub CloneClass(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        ClassOfTransDialog.Close()

        With ClassOfTransDialog

            .DataSource = .MyDataSet
            .ClassID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(ClassOfTransDialog)

    End Sub

    Public Sub DeleteClass(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Class of Transaction?  " & _
        "You cannot undo once deleted.", _
        "Delete Class of Transaction", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.ClassOfTransRow
                MyRow = MainMDI.MyDataSet.ClassOfTrans.FindByClassID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = MainMDI.ClassOfTransTableAdapter.Update(MainMDI.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Class of Transaction."
                End If

                Call RefreshClassList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Class of Transaction: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshClassList()

        ClassOfTransList.ClassOfTransTableAdapter.Fill(ClassOfTransList.MyDataSet.ClassOfTrans)
        MainMDI.ClassOfTransTableAdapter.Fill(MainMDI.MyDataSet.ClassOfTrans)

    End Sub

#End Region

#Region "Tax"

    Public Sub AddTax()

        Call AddMessage()

        'close the dialog form to reopen it again
        TaxDialog.Close()

        With TaxDialog
            .DataSource = .MyDataSet
            .TaxID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(TaxDialog)

    End Sub

    Public Sub EditTax(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        TaxDialog.Close()

        With TaxDialog

            .DataSource = .MyDataSet
            .TaxID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(TaxDialog)

    End Sub

    Public Sub CloneTax(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        TaxDialog.Close()

        With TaxDialog

            .DataSource = .MyDataSet
            .TaxID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(TaxDialog)

    End Sub

    Public Sub DeleteTax(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Taxation?  " & _
        "You cannot undo once deleted.", _
        "Delete Taxation", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.TaxCodeRow
                MyRow = MainMDI.MyDataSet.TaxCode.FindByTaxID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = MainMDI.TaxCodeTableAdapter.Update(MainMDI.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Taxation."
                End If

                Call RefreshTaxList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Taxation: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshTaxList()

        TaxList.TaxCodeTableAdapter.Fill(TaxList.MyDataSet.TaxCode)
        ItemsDialog.TaxCodeTableAdapter.Fill(ItemsDialog.MyDataSet.TaxCode)
        MainMDI.TaxCodeTableAdapter.Fill(MainMDI.MyDataSet.TaxCode)

    End Sub

#End Region

#Region "Payment Method"

    Public Sub AddPymtMethod()

        Call AddMessage()

        'close the dialog form to reopen it again
        PaymentMethodDialog.Close()

        With PaymentMethodDialog
            .DataSource = .MyDataSet
            .PymtMethodID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(PaymentMethodDialog)

    End Sub

    Public Sub EditPymtMethod(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        PaymentMethodDialog.Close()

        With PaymentMethodDialog

            .DataSource = .MyDataSet
            .PymtMethodID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(PaymentMethodDialog)

    End Sub

    Public Sub ClonePymtMethod(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        PaymentMethodDialog.Close()

        With PaymentMethodDialog

            .DataSource = .MyDataSet
            .PymtMethodID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(PaymentMethodDialog)

    End Sub

    Public Sub DeletePymtMethod(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Payment Method?  " & _
        "You cannot undo once deleted.", _
        "Delete Payment Method", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.PymtMethodRow
                MyRow = PaymentMethodList.MyDataSet.PymtMethod.FindByPymtMethodID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = PaymentMethodList.PymtMethodTableAdapter.Update(PaymentMethodList.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Payment Method."
                End If

                Call RefreshPymtMethodList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Payment Method: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshPymtMethodList()

        PaymentMethodList.PymtMethodTableAdapter.Fill(PaymentMethodList.MyDataSet.PymtMethod)
        ItemsDialog.PymtMethodTableAdapter.Fill(ItemsDialog.MyDataSet.PymtMethod)
        MainMDI.PymtMethodTableAdapter.Fill(MainMDI.MyDataSet.PymtMethod)

    End Sub

#End Region

#Region "Journal"

    ''' <summary>
    ''' Procedure to save Accounts Journal
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SaveAccountsJournal()

        Dim taxID As Integer = 0

        'get a new instance of the 'TypedDataSet'
        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset
        With m_TypedDataSet

            Try

                'assign control values to the property methods

                .Dated = JournDate
                'JournNo = MDIAccounts.DialogJournalJournalNoTextBox.Text
                .JournalNo = OBJournNoGen
                .TransTypeID = _OBTransType
                .NameID = JournNameID
                .TableName = JournTableName
                .TableID = JournTableID
                .Memo = JournMemo
                .FYClosed = JFYClosed

                .StaffID = LoginStaffID

                .DateDue = Date.Now()


                .ClassID = 0
                .PymtMethodID = 0

                If JournTableID = 7 Then
                    .Opening = False
                Else
                    .Opening = True
                End If

                .JournalID = _JournActID 'will not be sent to Insert procedure
                .JournalBSID = 0 '0 will be used by the ActPosting query
                .JournalPLID = 0 'DBNull.Value
                '.AccountID = MDIAccounts.DialogJournalAccountIDComboBox.SelectedValue
                .Amount = JournAmount
                .AccountID = JournAccountID1
                .ExchangeRate = ExRate
                .DrCrID = _OBJCrDrID 'Account payable/Recievable, etc (Dr/Cr)
                .Description = JournMemo

                .Posted = _OBPosting ' is not a posting transaction, untill delivered
                .ClosedFY = _OBClosedFY 'this is not a FY close out procedure
                .LastUpdated = Date.Now()

            Catch ex As Exception
                MessageBox.Show("Problem assigning Accounts Journal values to variables: " & ex.Message, "Values Assignment!")
            End Try

            'If JournTableID = 7 Then' Japhet to deal with this

            'Else

            'End If

            Try
                .JournalNo = OBJournNoGen

                'call save Journal Procedure
                Call .JournalCreate()

                'call the posting procedure
                .JournalID = .NewID 'reassigned after the transaction save procedure which returns .NewID
                rtnOBJD = .NewID

                'code to generate Journal No
                .JournalNo = OBJournNoGen & " " & .NewID
                MainMDI.JournalTableAdapter.Fill(MainMDI.MyDataSet.Journal)
                Dim MyJrnRow As MainDataSet.JournalRow
                MyJrnRow = MainMDI.MyDataSet.Journal.FindByJournalID(.NewID)
                MyJrnRow.JournalNo = OBJournNoGen & " " & .NewID
                MainMDI.JournalTableAdapter.Update(MainMDI.MyDataSet)
                JournNo = OBJournNoGen & " " & .NewID

            Catch ex As Exception
                MessageBox.Show("Problem saving data: " & ex.ToString(), "Saving New Journal")
            End Try

            'Check whether to save to the act posting or not
            If _OBPosting = True Then

                Try
                    'save the Accounts Journal details to the ActPosting
                    If JournTableID = 1 Then 'Customer 

                        'Account Recievable details
                        .AccountID = JournAccountID1
                        .DrCrID = OBalSupCustDrCr
                        Call .NewPosting()

                        'Equity Account details
                        .AccountID = JournAccountID2
                        .DrCrID = OBalCapitalDrCr
                        Call .NewPosting()

                    ElseIf JournTableID = 2 Then 'Supplier

                        'Account Payable details
                        .AccountID = JournAccountID1
                        .DrCrID = OBalSupCustDrCr
                        Call .NewPosting()

                        'Equity Account details
                        .AccountID = JournAccountID2
                        .DrCrID = OBalCapitalDrCr
                        Call .NewPosting()

                    ElseIf JournTableID = 3 Then 'Tenant

                        'Account Recievable details
                        .AccountID = JournAccountID1
                        .DrCrID = OBalSupCustDrCr
                        Call .NewPosting()

                        'Bank Account details
                        .AccountID = JournAccountID2
                        .DrCrID = OBalCapitalDrCr
                        Call .NewPosting()

                    ElseIf JournTableID = 4 Then 'Landlord

                        'Account Recievable details
                        .AccountID = JournAccountID1 'Account recievable/Payable
                        .DrCrID = _ARPDrCrID
                        Call .NewPosting()

                        'Equity Account details
                        .AccountID = JournAccountID2
                        .DrCrID = 2 'Credit
                        Call .NewPosting()
                        'reset amount
                        JournARAmt = 0

                    ElseIf JournTableID = 5 Then 'Account

                        If JournActBSTyp = 1 Then 'Asset

                            'Account details
                            .AccountID = JournAccountID1
                            .DrCrID = 1 'Debit
                            Call .NewPosting()

                            'Equity Account details
                            .AccountID = JournAccountID2
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                        ElseIf JournActBSTyp = 2 Then 'Liability

                            'Account details
                            .AccountID = JournAccountID1
                            .DrCrID = 2 'Credit
                            Call .NewPosting()

                            'Equity Account details
                            .AccountID = JournAccountID2
                            .DrCrID = 1 'Debit: reduce capital
                            Call .NewPosting()

                        ElseIf JournActBSTyp = 3 Then 'Equity

                            'Account details
                            .AccountID = JournAccountID1
                            .DrCrID = 2 'Credit: increase equity
                            Call .NewPosting()

                            'Capital Account details
                            .AccountID = JournAccountID2
                            .DrCrID = 1 'Debit: reduce capital
                            Call .NewPosting()

                        End If

                    ElseIf JournTableID = 6 Then 'Items

                        'this takes place only for the
                        'stock part items

                        'Account details
                        .AccountID = StockActID
                        .DrCrID = 1 'Debit
                        Call .NewPosting()

                        'Equity Account details
                        .AccountID = 2
                        .DrCrID = 2 'Credit
                        Call .NewPosting()

                    ElseIf JournTableID = 7 Then 'Items Sale

                        If TrnsFlag = 1 Then

                            'this takes place when selling items

                            If JournItmTyp = 2 Then 'Stock-Part

                                If _OBTransType = 1 Or _OBTransType = 8 Then 'Invoice(1)/Cash Sale(8)

                                    ''Bank/AR Account details
                                    '.Amount = JournItmSP
                                    '.AccountID = JournItmBank
                                    '.DrCrID = 1 'Debit
                                    'Call .NewPosting()

                                    ''Income Account details
                                    '.Amount = JournItmSP
                                    '.AccountID = JournItmIncome
                                    '.DrCrID = 2 'Credit
                                    'Call .NewPosting()

                                    'COGS Account details
                                    .Amount = JournItmCost
                                    .AccountID = JournItmCOGS
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                    'Stock Account details
                                    .Amount = JournItmCost
                                    .AccountID = JournItmStockInH
                                    .DrCrID = 2 'Credit
                                    Call .NewPosting()

                                ElseIf _OBTransType = 7 Or _OBTransType = 20 Then 'Sales Order(7)/Quotation(20)

                                    ''Bank/AR Account details
                                    '.Amount = JournItmSP
                                    '.AccountID = JournItmBank
                                    '.Posted = False
                                    '.DrCrID = 1 'Debit
                                    'Call .NewPosting()

                                    ''Income Account details
                                    '.Amount = JournItmSP
                                    '.Posted = False
                                    '.AccountID = JournItmIncome
                                    '.DrCrID = 2 'Credit
                                    'Call .NewPosting()

                                    'COGS Account details
                                    .Amount = JournItmCost
                                    .Posted = False
                                    .AccountID = JournItmCOGS
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                    'Stock Account details
                                    .Amount = JournItmCost 'Buying Price
                                    .Posted = False
                                    .AccountID = JournItmStockInH
                                    .DrCrID = 2 'Credit
                                    Call .NewPosting()

                                ElseIf _OBTransType = 11 Then 'Credit Memo

                                    ''Bank/AR Account details
                                    '.Amount = JournItmSP 'Selling Price
                                    '.AccountID = JournItmBank 'Bank/AR Account
                                    '.DrCrID = 2 'Credit
                                    'Call .NewPosting()

                                    ''Income Account details
                                    '.Amount = JournItmSP
                                    '.AccountID = JournItmIncome
                                    '.DrCrID = 1 'Debit
                                    'Call .NewPosting()

                                    'COGS Account details
                                    .Amount = JournItmCost
                                    .AccountID = JournItmCOGS
                                    .DrCrID = 2 'Credit
                                    Call .NewPosting()

                                    'Stock Account details
                                    .Amount = JournItmCost
                                    .AccountID = JournItmStockInH
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                    ''SUPPLIER
                                ElseIf _OBTransType = 2 Then 'PO

                                    'Bank/AR Account details
                                    .Amount = JournItmSP 'Selling Price
                                    .AccountID = JournItmBank 'Bank/AR Account
                                    .DrCrID = 2 'Credit
                                    Call .NewPosting()

                                    'Stock Account details
                                    .Amount = JournItmCost
                                    .AccountID = JournItmStockInH
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                ElseIf _OBTransType = 4 Then 'Bill

                                    'Bank/AR Account details
                                    .Amount = JournItmSP 'Selling Price
                                    .AccountID = JournItmBank 'Bank/AR Account
                                    .DrCrID = 2 'Credit
                                    Call .NewPosting()

                                    'Stock Account details
                                    .Amount = JournItmCost
                                    .AccountID = JournItmStockInH
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                ElseIf _OBTransType = 14 Then 'Cash Purchase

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

                                ElseIf _OBTransType = 12 Then 'Debit Note 

                                    'Bank/AR Account details
                                    .Amount = JournItmSP 'Selling Price
                                    .AccountID = JournItmBank 'Bank/AR Account
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                    'Stock Account details
                                    .Amount = JournItmCost
                                    .AccountID = JournItmStockInH
                                    .DrCrID = 2 'Credit
                                    Call .NewPosting()

                                End If

                            ElseIf JournItmTyp = 5 Then 'Discount

                                If _OBTransType = 1 Or _OBTransType = 8 Then 'Invoice(1)/Cash Sale(8)

                                    'Income Account details
                                    .Amount = JournItmSP
                                    .AccountID = JournAccountID1
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                End If

                            Else

                                If _OBTransType = 1 Or _OBTransType = 8 Then 'Invoice(1)/Cash Sale(8)

                                    'Bank/AR Account details
                                    .Amount = JournItmSP
                                    .AccountID = JournAccountID1
                                    .DrCrID = 1 'Debit
                                    Call .NewPosting()

                                    'Income Account details
                                    .Amount = JournItmSP
                                    .AccountID = JournAccountID2
                                    .DrCrID = 2 'Credit
                                    Call .NewPosting()

                                End If

                            End If

                        Else

                            If _OBTransType = 4 Or _OBTransType = 14 Then 'Bill(4)/Cash Purchase(14)

                                'Bank/AP Account details
                                .Amount = JournItmSP
                                .AccountID = JournItmBank
                                .DrCrID = 2 'Credit
                                Call .NewPosting()

                                'Expense Account details
                                .Amount = JournItmSP
                                .AccountID = JournExpAct
                                .DrCrID = 1 'Debit
                                Call .NewPosting()

                            End If

                        End If
                        TrnsFlag = 0

                    ElseIf JournTableID = 0 Then

                        'Debit Suspense/RE
                        .AccountID = JournAccountID2
                        .DrCrID = 1 'Debit
                        Call .NewPosting()

                        'Equity Account details
                        .AccountID = 2
                        .DrCrID = 2 'Credit
                        Call .NewPosting()

                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem saving data: " & ex.ToString(), "Posting New Journal")
                End Try

            Else
            End If
            '*******************************************************


        End With

    End Sub

#Region "Journal Delete Procedures"

    ''' <summary>
    ''' Delete Journal Procedure
    ''' </summary>
    ''' <param name="JournalID"></param>
    ''' <remarks></remarks>
    Public Sub DelJournal(ByVal JournalID As Integer)

        Try
            Call DelStock(JournalID)

            If myTrnsTyp = 1 Or myTrnsTyp = 2 Then
                Call DelRltJourn(JournalID)
            End If

            Call DelActPosting(JournalID)
            Call DelPLDetails(JournalID)
            Call DelBSDetails(JournalID)

            Dim sql As String = "DELETE FROM Journal WHERE JournalID = @JournalID"

            Using conn As New OleDbConnection(GetConString())
                conn.Open()
                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@JournalID", JournalID)
                    Dim sk As Integer = cmd.ExecuteNonQuery()
                End Using
            End Using

            'Dim MyRow As MainDataSet.JournalRow
            'MyRow = JournalList.MyDataSet.Journal.FindByJournalID(JournalID)
            'MyRow.Delete()
            'JournalList.JournalTableAdapter.Update(JournalList.MyDataSet)

            Call RefreshJournalList()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Journal: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete PL Procedure
    ''' </summary>
    ''' <param name="JournalID"></param>
    ''' <remarks></remarks>
    Public Sub DelPLDetails(ByVal JournalID As Integer)

        Try
            'Given a JournalID, delete all associated PLDetails 

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM JournalPL WHERE JournalID = " & JournalID, con)
            dr = delRows.ExecuteReader()
            'check if there is an existing record
            'If dr > 0 Then
            '    Call DeleteSuccessMessage()
            'Else
            '    Call ProblemMessage()
            'End If
            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Journal PL Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' Delete BS Procedure
    ''' </summary>
    ''' <param name="JournalID"></param>
    ''' <remarks></remarks>
    Public Sub DelBSDetails(ByVal JournalID As Integer)

        'Given a JournalID, delete all associated PLDetails 
        Try

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM JournalBS WHERE JournalID = " & JournalID, con)
            dr = delRows.ExecuteReader()
            'check if there is an existing record
            'If dr > 0 Then
            '    Call DeleteSuccessMessage()
            'Else
            '    Call ProblemMessage()
            'End If
            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Journal BS Details: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' The SQL statements are used where there is no form to contain the dataset
    ''' </summary>
    ''' <param name="JournalID"></param>
    ''' <remarks></remarks>
    Public Sub DelActPosting(ByVal JournalID As Integer)

        Try

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM ActPosting WHERE JournalID = " & JournalID, con)
            dr = delRows.ExecuteReader()
            'check if there is an existing record
            'If dr > 0 Then
            '    Call DeleteSuccessMessage()
            'Else
            '    Call ProblemMessage()
            'End If
            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Journal ActPosting: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' The SQL statements are used where there is no form to contain the dataset
    ''' </summary>
    ''' <param name="JournalID"></param>
    ''' <remarks></remarks>
    Public Sub DelStock(ByVal JournalID As Integer)

        Try
            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM Stock WHERE JournalID = " & JournalID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Stock: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' The SQL statements are used where there is no form to contain the dataset
    ''' </summary>
    ''' <param name="JournalID"></param>
    ''' <remarks></remarks>
    Public Sub DelRltJourn(ByVal JournalID As Integer)

        Try
            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM Journal WHERE ConvertedJID = " & JournalID, con)
            dr = delRows.ExecuteReader()

            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting Other Records: " & ex.Message)
        End Try

    End Sub


    ''' <summary>
    ''' BS Row delete procedure
    ''' </summary>
    ''' <param name="JournalBSID"></param>
    ''' <remarks></remarks>
    Public Sub DelBSDetailRow(ByVal JournalBSID As Integer)

        'Given a JournalID, delete all associated PLDetails 
        Try

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM JournalBS WHERE JournalBSID = " & JournalBSID, con)
            dr = delRows.ExecuteReader()
            'check if there is an existing record
            'If dr > 0 Then
            '    Call DeleteSuccessMessage()
            'Else
            '    Call ProblemMessage()
            'End If
            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting BS Row: " & ex.Message)
        End Try

    End Sub

    ''' <summary>
    ''' PL Row delete procedure
    ''' </summary>
    ''' <param name="JournalPLID"></param>
    ''' <remarks></remarks>
    Public Sub DelPLDetailRow(ByVal JournalPLID As Integer)

        'Given a JournalPLID, delete the PLDetail selected
        Try

            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader
            Dim delRows As New OleDbCommand("DELETE FROM JournalPL WHERE JournalPLID = " & JournalPLID, con)
            dr = delRows.ExecuteReader()
            'check if there is an existing record
            'If dr > 0 Then
            '    Call DeleteSuccessMessage()
            'Else
            '    Call ProblemMessage()
            'End If
            dr.Close()
            con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem deleting PL Row: " & ex.Message)
        End Try

    End Sub

#End Region

#End Region

#Region "Department"

    Public Sub AddDepartment()

        Call AddMessage()

        'close the dialog form to reopen it again
        DepartmentDialog.Close()

        With DepartmentDialog

            .DataSource = .MyDataSet
            .DepartID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(DepartmentDialog)

    End Sub

    Public Sub EditDepartment(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        DepartmentDialog.Close()

        With DepartmentDialog

            .DataSource = .MyDataSet
            .DepartID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(DepartmentDialog)

    End Sub

    Public Sub CloneDepartment(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        DepartmentDialog.Close()

        With DepartmentDialog

            .DataSource = .MyDataSet
            .DepartID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(DepartmentDialog)

    End Sub

    Public Sub DeleteDepartment(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        Call DeleteRecordMessage()

        Dim frm As New DepartmentList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Department?  " & _
        "You cannot undo once deleted.", _
        "Delete Department", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.DepartmentRow
                MyRow = frm.MyDataSet.Department.FindByDepartID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.DepartmentTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    Call DeleteSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

                frm.DepartmentTableAdapter.Fill(frm.MyDataSet.Department)

            Catch ex As Exception
                MessageBox.Show("Problem deleting Department: " & ex.Message)
            End Try
        Else
            Call DeleteCancelMessage()
        End If


    End Sub

    Public Sub RefreshDepartmentList()

        DepartmentList.DepartmentTableAdapter.Fill(DepartmentList.MyDataSet.Department)

    End Sub

#End Region

#Region "Role"

    Public Sub AddRole()

        Call AddMessage()

        'close the dialog form to reopen it again
        RoleDialog.Close()

        With RoleDialog
            .DataSource = .MyDataSet
            .RoleID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(RoleDialog)

    End Sub

    Public Sub EditRole(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        RoleDialog.Close()

        With RoleDialog

            .DataSource = .MyDataSet
            .RoleID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(RoleDialog)

    End Sub

    Public Sub CloneRole(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        RoleDialog.Close()

        With RoleDialog

            .DataSource = .MyDataSet
            .RoleID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(RoleDialog)

    End Sub

    Public Sub DeleteRole(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Role?  " & _
        "You cannot undo once deleted.", _
        "Delete Role", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.RoleRow
                MyRow = RoleList.MyDataSet.Role.FindByRoleID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = RoleList.RoleTableAdapter.Update(RoleList.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Role."
                End If

                RefreshRoleList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Role: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshRoleList()

        RoleList.RoleTableAdapter.Fill(RoleList.MyDataSet.Role)

    End Sub

#End Region

#Region "Users"

    Public Sub AddUser()

        Call AddMessage()

        'close the dialog form to reopen it again
        UsersDialog.Close()

        With UsersDialog
            .DataSource = .MyDataSet
            .UserID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        RecordOperationMode = 1 'Add

        Call OpenChildForm(UsersDialog)

    End Sub

    Public Sub EditUser(ByVal MyID As Integer, ByVal ID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        UsersDialog.Close()

        With UsersDialog

            .DataSource = .MyDataSet
            .UserID = MyID
            .EmpID = ID
            If MyID = LoginStaffID Then
                .RoleIDComboBox.Enabled = False
                .GroupIDComboBox.Enabled = False
                .DepartmentIDComboBox.Enabled = False
                .NoRadioButton.Enabled = False
                .YesRadioButton.Enabled = False
                MainMDI.StatusLabel.Text = "The system does not allow users to change their own roles  or Group!"
            End If
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        RecordOperationMode = 2 'Edit

        Call OpenChildForm(UsersDialog)

    End Sub

    Public Sub EditUserolder(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        UsersDialog.Close()

        With UsersDialog

            .DataSource = .MyDataSet
            .UserID = MyID
            If MyID = LoginStaffID Then
                .RoleIDComboBox.Enabled = False
                .GroupIDComboBox.Enabled = False
                MainMDI.StatusLabel.Text = "The system does not allow users to change their own roles  or Group!"
            End If
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        RecordOperationMode = 2 'Edit

        Call OpenChildForm(UsersDialog)

    End Sub

    Public Sub CloneUser(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        UsersDialog.Close()

        With UsersDialog

            .DataSource = .MyDataSet
            .UserID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        RecordOperationMode = 3 'Clone

        Call OpenChildForm(UsersDialog)

    End Sub

    Public Sub DeleteUser(ByVal myID As Integer)

        If AllowDelete = False Then
            MsgBox("You do not have sufficient privilege to Delete this Record.", MsgBoxStyle.Information, "Delete Record")
            Exit Sub
        End If

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current User?  " & _
        "You cannot undo once deleted.", _
        "Delete User", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.UsersRow
                MainMDI.UsersTableAdapter.Fill(MainMDI.MyDataSet.Users)
                MyRow = MainMDI.MyDataSet.Users.FindByUsersID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = MainMDI.UsersTableAdapter.Update(MainMDI.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting User."
                End If

                Call RefreshUserList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting User: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshUserList()

        UsersList.UsersTableAdapter.Fill(UsersList.MyDataSet.Users)

    End Sub

#End Region

#Region "Company Info"

    Public Sub AddCompanyInfo()

        Call AddMessage()

        'close the dialog form to reopen it again
        CompanyInfoDialog.Close()

        With CompanyInfoDialog
            .DataSource = .MyDataSet
            .CompanyID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(CompanyInfoDialog)

    End Sub

    Public Sub UpdateCompanyInfo(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        Dim frm As New CompanyInfoDialog
        If Not frm Is Nothing Then frm.Close()

        'declare the column that has the primary key, ie column 0
        With CompanyInfoDialog
            .DataSource = .MyDataSet
            .CompanyID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(CompanyInfoDialog)

    End Sub

#End Region

#Region "Scheduler"

    Public Sub AddScheduler()

        Call AddMessage()

        'close the dialog form to reopen it again

        JournalDialog.Close()

        OperationID = 1 'Add

        With JournalDialog

            .DataSource = .MyDataSet
            .JournalID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
            .Text = " " & Journ & " Entry"

        End With

        Call OpenChildForm(JournalDialog)

        'JournalDialog = Nothing

    End Sub

    Public Sub EditScheduler(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        SchedulerDialog.Close()

        With SchedulerDialog

            .DataSource = .MyDataSet
            .SchID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(SchedulerDialog)

    End Sub

    Public Sub CloneScheduler(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        SchedulerDialog.Close()

        With SchedulerDialog

            .DataSource = .MyDataSet
            .SchID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(SchedulerDialog)

    End Sub

    Public Sub DeleteScheduler(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New MainMDI
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Schedule?  " & _
        "You cannot undo once deleted.", _
        "Delete Schedule", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                Dim MyRow As MainDataSet.SchedulerRow
                MyRow = frm.MyDataSet.Scheduler.FindBySchID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.SchedulerTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    frm.StatusLabel.Text = "Record deleted successfully."
                Else
                    frm.StatusLabel.Text = "Problem deleting Schedule."
                End If

                frm.SchedulerTableAdapter.Fill(frm.MyDataSet.Scheduler)

            Catch ex As Exception
                MessageBox.Show("Problem deleting Schedule: " & ex.Message)
            End Try
        Else
            frm.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshSchedulerList()

        ScheduleList.SchedulerTableAdapter.Fill(ScheduleList.MyDataSet.Scheduler)
        MainMDI.SchedulerTableAdapter.Fill(MainMDI.MyDataSet.Scheduler)

    End Sub

#End Region

#Region "Financial Year End"

    Public Sub YrEnd_Delete()

        'THIS PROCESS WILL DO THE YEAR END AND DELETE ALL THE OLD RECORDS

        MainMDI.Cursor = Cursors.WaitCursor
        MainMDI.StatusLabel.Text = "Please wait 'Year End' Process to complete..."

        Try

            Dim frm As New MainMDI
            ' MsgBox(MDIAccounts.MainStatusLabel.Text)
            FCurrencyID = 0
            ExRate = 1.0
            'Case: Close and Continue
            'Case: CUSTOMER
            frm.CustomerTableAdapter.Fill(frm.MyDataSet.Customer)

            Dim myCustomerArray As Array = frm.MyDataSet.Customer.Select("CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim myCustomerRow As MainDataSet.CustomerRow
            Dim CustCount As Integer = 0
            'loop them in the Customer Array 
            For Each myCustomerRow In myCustomerArray

                CustCount += 1

                'Get Customer's ID:
                Dim MyID As Integer = myCustomerRow.CustomerID
                Dim Sname As String = myCustomerRow.Surname
                Dim Fname As String = myCustomerRow.FirstName
                Dim ActID As Integer = myCustomerRow.ARID

                'Collect all Act Posting Records belonging to the 
                'Selected customer into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And NameID = " & MyID & "And TableID = " & 1 & "And AccountID = " & ActID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0
                    'Dim CrAmt As Double

                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate
                    If DrCrID = 2 Then 'Credit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt

                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Cust/Open/Bal "
                _OBTransType = 16

                JournTableName = "Customer"
                JournTableID = 1
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 1
                JournAccountID1 = ActID
                JournMemo = Fname & " " & Sname & "'s" & " A/R Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                ' MessageBox.Show("Total Balance for customer " & CustCount & " is " & TotalBal)
            Next



            'Case: SUPPLIER
            frm.ProviderTableAdapter.Fill(frm.MyDataSet.Provider)
            Dim mySupplierArray As Array = frm.MyDataSet.Provider.Select("CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim mySupplierRow As MainDataSet.ProviderRow
            Dim SuppCount As Integer = 0
            'loop them in the Supplier Array 
            For Each mySupplierRow In mySupplierArray

                SuppCount += 1

                'Get Supplier's ID:
                Dim MyID As Integer = mySupplierRow.ProviderID
                Dim Sname As String = mySupplierRow.Surname
                Dim Fname As String = mySupplierRow.FirstName
                Dim ActID As Integer = mySupplierRow.APID

                'Collect all Act Posting Records belonging to the 
                'Selected supplier into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And NameID = " & MyID & "And TableID = " & 2 & "And AccountID =" & ActID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray
                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0
                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate
                    If DrCrID = 1 Then 'Debit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else 'Credit
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt
                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Sup/Open/Bal "
                _OBTransType = 16

                JournTableName = "Supplier"
                JournTableID = 2
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 2
                JournAccountID1 = ActID
                JournMemo = Fname & " " & Sname & "'s" & " A/P Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                ' MessageBox.Show("Total Balance for Supplier " & SuppCount & " is " & TotalBal)
            Next


            'Case: ITEMS
            frm.ItemsTableAdapter.Fill(frm.MyDataSet.Items)
            frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
            frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)

            Dim myStArray As Array = frm.MyDataSet.Stock.Select("TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14 Or TransTypeID = 16 And CompanyID =" & MyCompanyID)

            Dim MyStrow As MainDataSet.StockRow

            'Delete the Stock Record
            Call DelStock()

            'loop them in the table records
            For Each MyStrow In myStArray

                'Check the Stock Balance
                If MyStrow.StockBal > 0 Then

                    'Get the Item Details
                    Dim ItemRow As MainDataSet.ItemsRow
                    ItemRow = frm.MyDataSet.Items.FindByItemID(MyStrow.ItemID)
                    Dim MyID As Integer = ItemRow.ItemID
                    Dim name As String = ItemRow.ItemName
                    Dim ActID As Integer = ItemRow.StockInHandID
                    Dim StkVal As Integer = ItemRow.ValuationID

                    Dim DrCrID As Integer = 0
                    Dim TotalBal As Double = 0.0

                    Dim StkBal As Double = MyStrow.StockBal
                    Dim StkRt As Double = MyStrow.Rate
                    Dim MyExRt As Double = MyStrow.ExchangeRate

                    'TODO: To Be Confirmed
                    Delivered = True

                    ExRate = MyStrow.ExchangeRate
                    FCurrencyID = MyStrow.CurrencyID

                    TotalBal = StkBal * StkRt '* MyExRt 'Stock Value

                    'Transfer the Amount
                    'Populate values to save to the account posting
                    JournDate = Date.Now()
                    OBJournNoGen = "Itm/Open/Bal "
                    _OBTransType = 16

                    JournTableName = "Item"
                    JournTableID = 6
                    JournARAmt = TotalBal
                    JournAccountID2 = 2 'Equity account
                    JFYClosed = True
                    _OBPosting = True
                    _OBClosedFY = False
                    JournAmount = TotalBal
                    JournNameID = MyID
                    _ARPDrCrID = 1
                    _OBJCrDrID = 1

                    JournAccountID1 = ActID
                    StockActID = ActID

                    JournMemo = name & " Opening balance as on " & Date.Now()
                    Call SaveAccountsJournal() 'Post the Opening Balance
                    ' MessageBox.Show("Total Balance for " & name & " is " & TotalBal)

                    'Save the New Stock as the Opening Balance
                    Call NewJStock(rtnOBJD, 0, 0, MyID, 16, StkVal, StkBal, StkRt, Date.Now(), StkBal)

                End If

            Next



            'Case: BANK ACCOUNT
            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)
            Dim myAccountArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 6 And CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim myAccountRow As MainDataSet.AccountsRow
            Dim ActCount As Integer = 0
            'loop them in the Accounts Array 
            For Each myAccountRow In myAccountArray

                ActCount += 1

                'Get Supplier's ID:
                Dim MyID As Integer = myAccountRow.AccountID
                Dim name As String = myAccountRow.Account

                'Collect all Act Posting Records belonging to the 
                'Selected Accounts into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID = " & MyID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If DrCrID = 2 Then 'Credit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt

                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Ac/Open/Bal "
                _OBTransType = 16

                JournTableName = "Account"
                JournTableID = 5
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 1

                JournAccountID1 = MyID
                JournActBSTyp = 1 'Asset
                JournMemo = name & " Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                ' MessageBox.Show("Total Balance for Bank Accounts " & ActCount & " is " & TotalBal)
            Next


            'Case: ASSET
            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)
            Dim myAssetAcArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 1 or AccountTypeID = 2 And CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim myAssetRow As MainDataSet.AccountsRow
            Dim AssetCount As Integer = 0
            'loop them in the Accounts Array 
            For Each myAssetRow In myAssetAcArray

                AssetCount += 1

                'Get Asset Account ID:
                Dim MyID As Integer = myAssetRow.AccountID
                Dim name As String = myAssetRow.Account

                'Collect all Act Posting Records belonging to the 
                'Selected Accounts into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID = " & MyID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If DrCrID = 2 Then 'Credit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt

                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Ac/Open/Bal "
                _OBTransType = 16

                JournTableName = "Account"
                JournTableID = 5
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 1

                JournAccountID1 = MyID
                JournActBSTyp = 1 'Asset
                JournMemo = name & " Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                ' MessageBox.Show("Total Balance for Asset Account " & ActCount & " is " & TotalBal)
            Next

            'CAPITAL 
            'Suspense(Cr +Capital/Dr -Capital) & RE (Cr +Capital/Dr -Capital)
            'for RE, sum up all incomes - Expenses then Add the New RE to Capital

            'Suspense

            'Collect all Act Posting Records belonging to the 
            'Selected Accounts into an Array (MyArray)
            frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
            Dim mySuspArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID = " & 5 & "And CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim MySuspRow As MainDataSet.ActPostingRow

            Dim SuspTotalBal As Double = 0.0
            Dim SuspDrCrID As Integer = 0

            'loop them in the table records
            For Each MySuspRow In mySuspArray

                Dim DrCrAmt As Double = 0.0
                Dim MyExRt As Double = 1.0

                'Get Debit/Credit ID
                SuspDrCrID = MySuspRow.DrCrID
                MyExRt = MySuspRow.ExchangeRate

                ExRate = 1.0
                FCurrencyID = 0

                If SuspDrCrID = 2 Then 'Credit
                    DrCrAmt = MySuspRow.Amount * -1 * MyExRt
                Else
                    DrCrAmt = MySuspRow.Amount * MyExRt
                End If
                SuspTotalBal += DrCrAmt

            Next

            'Transfer the Amount
            'Populate values to save to the account posting
            JournDate = Date.Now()
            OBJournNoGen = "Cap "
            _OBTransType = 16

            JournTableName = "Company"
            JournTableID = 0
            JournARAmt = SuspTotalBal
            JournAccountID2 = 2 'Equity account
            JFYClosed = True
            _OBPosting = True
            _OBClosedFY = False
            JournAmount = SuspTotalBal
            JournNameID = 0
            _ARPDrCrID = 1
            _OBJCrDrID = 2
            JournAccountID1 = 5
            JournMemo = "Transfer From Suspense Account to Capital Account " & Date.Now()

            If SuspTotalBal <> 0 Then
                'Add the Suspense Amount to the Capital
                Call SaveAccountsJournal()
            End If

            ' MessageBox.Show("Total Balance for Suspense is " & SuspTotalBal)

            'Retained Earnings (RE) = Income - Expenses
            'Income = Sum all the Incomes(Profit(+) and Loss (-))
            'Expense = Sum all the Expenses

            Dim IncTotalBal As Double = 0.0
            Dim ExpTotalBal As Double = 0.0
            Dim RETotalBal As Double = 0.0

            'Incomes

            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)

            Dim MyIncAcArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 9 Or AccountTypeID = 10 And CompanyID =" & MyCompanyID)
            Dim MyIncAcRow As MainDataSet.AccountsRow

            For Each MyIncAcRow In MyIncAcArray
                Dim MyAcID As Integer = MyIncAcRow.AccountID

                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim MyIncArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID =" & MyAcID)

                Dim MyIncRow As MainDataSet.ActPostingRow

                'loop them in the table records
                For Each MyIncRow In MyIncArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    Dim IncDrCrID As Integer = 0

                    'Get Debit/Credit ID
                    IncDrCrID = MyIncRow.DrCrID
                    MyExRt = MyIncRow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If IncDrCrID = 1 Then 'Debit
                        DrCrAmt = MyIncRow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = MyIncRow.Amount * MyExRt
                    End If
                    IncTotalBal += DrCrAmt

                Next

            Next

            ' MessageBox.Show("Total Income Balance is " & IncTotalBal)


            'Expenses

            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)

            Dim MyExpAcArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 11 Or AccountTypeID = 12 Or AccountTypeID = 13 And CompanyID =" & MyCompanyID)
            Dim MyExpAcRow As MainDataSet.AccountsRow

            For Each MyExpAcRow In MyExpAcArray
                Dim MyAcID As Integer = MyExpAcRow.AccountID

                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim MyExpArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID =" & MyAcID)

                Dim MyExpRow As MainDataSet.ActPostingRow

                'loop them in the table records
                For Each MyExpRow In MyExpArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    Dim ExpDrCrID As Integer = 0

                    'Get Debit/Credit ID
                    ExpDrCrID = MyExpRow.DrCrID
                    MyExRt = MyExpRow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If ExpDrCrID = 2 Then 'Credit
                        DrCrAmt = MyExpRow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = MyExpRow.Amount * MyExRt
                    End If

                    ExpTotalBal += DrCrAmt

                Next

            Next

            'MessageBox.Show("Total Expense Balance is " & ExpTotalBal)


            'Calculate the RE 
            RETotalBal = IncTotalBal - ExpTotalBal

            'Transfer the Amount
            'Populate values to save to the account posting
            JournDate = Date.Now()
            OBJournNoGen = "Cap "
            _OBTransType = 16

            JournTableName = "Company"
            JournTableID = 0
            JournARAmt = RETotalBal
            JournAccountID2 = 2 'Equity Account
            JFYClosed = True
            _OBPosting = True
            _OBClosedFY = False
            JournAmount = RETotalBal
            JournNameID = 0
            _ARPDrCrID = 1
            _OBJCrDrID = 2
            JournAccountID1 = 3 'RE
            JournMemo = "Transfer From Retained Earnings to Capital Account " & Date.Now()

            If RETotalBal <> 0 Then
                'Add the Suspense Amount to the Capital
                Call SaveAccountsJournal()
            End If


            '  MessageBox.Show("Total RE Balance is " & RETotalBal)


            'Delete all Transactions
            frm.JournalTableAdapter.Fill(frm.MyDataSet.Journal)
            Dim myJournalArray As Array = frm.MyDataSet.Journal.Select("FYClosed = 0 And CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim myJournalRow As MainDataSet.JournalRow

            'loop them in the table records
            For Each myJournalRow In myJournalArray

                myJournalRow.Delete()
                frm.JournalTableAdapter.Update(frm.MyDataSet)

            Next

            'Reset the Record and Update FY Tracking record
            Call ResetFYRecords()

            Call RefreshJournalList()

            MainMDI.StatusLabel.Text = "Fiancial Year End Successful"

        Catch ex As Exception
            MessageBox.Show("Error occured while doing Financial Year End", ex.Message)
        End Try


    End Sub

    Public Sub YrEnd_Archive()

        'THIS PROCESS WILL DO YEAR END AND THEN ARCHIVE THE OLD RECORDS FOR FUTURE REFERENCE
        Try

            Dim frm As New MainMDI
            MainMDI.StatusLabel.Text = "Please wait 'Year End' Process to complete..."
            FCurrencyID = 0
            ExRate = 1.0

            'Case: Close and Archive
            'Case: CUSTOMER
            frm.CustomerTableAdapter.Fill(frm.MyDataSet.Customer)

            Dim myCustomerArray As Array = frm.MyDataSet.Customer.Select("CompanyID =" & MyCompanyID)

            'put them in array or rows
            Dim myCustomerRow As MainDataSet.CustomerRow
            Dim CustCount As Integer = 0
            'loop them in the Customer Array 
            For Each myCustomerRow In myCustomerArray

                CustCount += 1

                'Get Customer's ID:
                Dim MyID As Integer = myCustomerRow.CustomerID
                Dim Sname As String = myCustomerRow.Surname
                Dim Fname As String = myCustomerRow.FirstName
                Dim ActID As Integer = myCustomerRow.ARID

                'Collect all Act Posting Records belonging to the 
                'Selected customer into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)

                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And NameID = " & MyID & "And TableID = " & 1 & "And AccountID = " & ActID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0
                    'Dim CrAmt As Double

                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate
                    If DrCrID = 2 Then 'Credit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt

                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Cust/Open/Bal "
                _OBTransType = 16

                JournTableName = "Customer"
                JournTableID = 1
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 1
                JournAccountID1 = ActID
                JournMemo = Fname & " " & Sname & "'s" & " A/R Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                '   MessageBox.Show("Total Balance for customer " & CustCount & " is " & TotalBal)
            Next



            'Case: SUPPLIER
            frm.ProviderTableAdapter.Fill(frm.MyDataSet.Provider)

            Dim mySupplierArray As Array = frm.MyDataSet.Provider.Select("CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim mySupplierRow As MainDataSet.ProviderRow
            Dim SuppCount As Integer = 0
            'loop them in the Supplier Array 
            For Each mySupplierRow In mySupplierArray

                SuppCount += 1

                'Get Supplier's ID:
                Dim MyID As Integer = mySupplierRow.ProviderID
                Dim Sname As String = mySupplierRow.Surname
                Dim Fname As String = mySupplierRow.FirstName
                Dim ActID As Integer = mySupplierRow.APID

                'Collect all Act Posting Records belonging to the 
                'Selected supplier into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And NameID = " & MyID & "And TableID = " & 2 & "And AccountID =" & ActID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray
                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0
                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate
                    If DrCrID = 1 Then 'Debit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else 'Credit
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt
                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Sup/Open/Bal "
                _OBTransType = 16

                JournTableName = "Supplier"
                JournTableID = 2
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 2
                JournAccountID1 = ActID
                JournMemo = Fname & " " & Sname & "'s" & " A/P Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                ' MessageBox.Show("Total Balance for Supplier " & SuppCount & " is " & TotalBal)
            Next


            'Case: ITEMS
            frm.ItemsTableAdapter.Fill(frm.MyDataSet.Items)
            frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
            frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)

            Dim myStArray As Array = frm.MyDataSet.Stock.Select("TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14 Or TransTypeID = 16 And CompanyID =" & MyCompanyID)

            Dim MyStrow As MainDataSet.StockRow

            'Delete the Stock Record
            Call DelStock()

            'loop them in the table records
            For Each MyStrow In myStArray

                'Check the Stock Balance
                If MyStrow.StockBal > 0 Then

                    'Get the Item Details
                    Dim ItemRow As MainDataSet.ItemsRow
                    ItemRow = frm.MyDataSet.Items.FindByItemID(MyStrow.ItemID)
                    Dim MyID As Integer = ItemRow.ItemID
                    Dim name As String = ItemRow.ItemName
                    Dim ActID As Integer = ItemRow.StockInHandID
                    Dim StkVal As Integer = ItemRow.ValuationID

                    Dim DrCrID As Integer = 0
                    Dim TotalBal As Double = 0.0

                    Dim StkBal As Double = MyStrow.StockBal
                    Dim StkRt As Double = MyStrow.Rate
                    Dim MyExRt As Double = MyStrow.ExchangeRate

                    Delivered = True

                    ExRate = MyStrow.ExchangeRate
                    FCurrencyID = MyStrow.CurrencyID

                    TotalBal = StkBal * StkRt '* MyExRt 'Stock Value

                    'Transfer the Amount
                    'Populate values to save to the account posting
                    JournDate = Date.Now()
                    OBJournNoGen = "Itm/Open/Bal "
                    _OBTransType = 16

                    JournTableName = "Item"
                    JournTableID = 6
                    JournARAmt = TotalBal
                    JournAccountID2 = 2 'Equity account
                    JFYClosed = True
                    _OBPosting = True
                    _OBClosedFY = False
                    JournAmount = TotalBal
                    JournNameID = MyID
                    _ARPDrCrID = 1
                    _OBJCrDrID = 1

                    JournAccountID1 = ActID
                    StockActID = ActID

                    JournMemo = name & " Opening balance as on " & Date.Now()
                    Call SaveAccountsJournal() 'Post the Opening Balance
                    'MessageBox.Show("Total Balance for " & name & " is " & TotalBal)

                    'Save the New Stock as the Opening Balance
                    Call NewJStock(rtnOBJD, 0, 0, MyID, 16, StkVal, StkBal, StkRt, Date.Now(), StkBal)

                End If

            Next



            'Case: BANK ACCOUNT
            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)

            Dim myAccountArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 6 And CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim myAccountRow As MainDataSet.AccountsRow
            Dim ActCount As Integer = 0
            'loop them in the Accounts Array 
            For Each myAccountRow In myAccountArray

                ActCount += 1

                'Get Supplier's ID:
                Dim MyID As Integer = myAccountRow.AccountID
                Dim name As String = myAccountRow.Account

                'Collect all Act Posting Records belonging to the 
                'Selected Accounts into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID = " & MyID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If DrCrID = 2 Then 'Credit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt

                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Ac/Open/Bal "
                _OBTransType = 16

                JournTableName = "Account"
                JournTableID = 5
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 1

                JournAccountID1 = MyID
                JournActBSTyp = 1 'Asset
                JournMemo = name & " Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                'MessageBox.Show("Total Balance for Bank Accounts " & ActCount & " is " & TotalBal)
            Next


            'Case: ASSET
            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)
            Dim myAssetAcArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 1 or AccountTypeID = 2 And CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim myAssetRow As MainDataSet.AccountsRow
            Dim AssetCount As Integer = 0
            'loop them in the Accounts Array 
            For Each myAssetRow In myAssetAcArray

                AssetCount += 1

                'Get Asset Account ID:
                Dim MyID As Integer = myAssetRow.AccountID
                Dim name As String = myAssetRow.Account

                'Collect all Act Posting Records belonging to the 
                'Selected Accounts into an Array (MyArray)
                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim myArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID = " & MyID)
                'put them in array or rows
                Dim Myrow As MainDataSet.ActPostingRow

                Dim TotalBal As Double = 0.0
                Dim DrCrID As Integer = 0

                'loop them in the table records
                For Each Myrow In myArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    'Get Debit/Credit ID
                    DrCrID = Myrow.DrCrID
                    MyExRt = Myrow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If DrCrID = 2 Then 'Credit
                        DrCrAmt = Myrow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = Myrow.Amount * MyExRt
                    End If
                    TotalBal += DrCrAmt

                Next

                'Transfer the Amount
                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Ac/Open/Bal "
                _OBTransType = 16

                JournTableName = "Account"
                JournTableID = 5
                JournARAmt = TotalBal
                JournAccountID2 = 2 'Equity account
                JFYClosed = True
                _OBPosting = True
                _OBClosedFY = False
                JournAmount = TotalBal
                JournNameID = MyID
                _ARPDrCrID = 1
                _OBJCrDrID = 1

                JournAccountID1 = MyID
                JournActBSTyp = 1 'Asset
                JournMemo = name & " Opening balance as on " & Date.Now()

                If TotalBal <> 0 Then
                    Call SaveAccountsJournal()
                End If

                ' MessageBox.Show("Total Balance for Asset Account " & ActCount & " is " & TotalBal)
            Next

            'CAPITAL 
            'Suspense(Cr +Capital/Dr -Capital) & RE (Cr +Capital/Dr -Capital)
            'for RE, sum up all incomes - Expenses then Add the New RE to Capital

            'Suspense

            'Collect all Act Posting Records belonging to the 
            'Selected Accounts into an Array (MyArray)
            frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
            Dim mySuspArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID = " & 5 & "And CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim MySuspRow As MainDataSet.ActPostingRow

            Dim SuspTotalBal As Double = 0.0
            Dim SuspDrCrID As Integer = 0

            'loop them in the table records
            For Each MySuspRow In mySuspArray

                Dim DrCrAmt As Double = 0.0
                Dim MyExRt As Double = 1.0

                'Get Debit/Credit ID
                SuspDrCrID = MySuspRow.DrCrID
                MyExRt = MySuspRow.ExchangeRate

                ExRate = 1.0
                FCurrencyID = 0

                If SuspDrCrID = 2 Then 'Credit
                    DrCrAmt = MySuspRow.Amount * -1 * MyExRt
                Else
                    DrCrAmt = MySuspRow.Amount * MyExRt
                End If
                SuspTotalBal += DrCrAmt

            Next

            'Transfer the Amount
            'Populate values to save to the account posting
            JournDate = Date.Now()
            OBJournNoGen = "Cap "
            _OBTransType = 16

            JournTableName = "Company"
            JournTableID = 0
            JournARAmt = SuspTotalBal
            JournAccountID2 = 2 'Equity account
            JFYClosed = True
            _OBPosting = True
            _OBClosedFY = False
            JournAmount = SuspTotalBal
            JournNameID = 0
            _ARPDrCrID = 1
            _OBJCrDrID = 2
            JournAccountID1 = 5
            JournMemo = "Transfer From Suspense Account to Capital Account " & Date.Now()

            If SuspTotalBal <> 0 Then
                'Add the Suspense Amount to the Capital
                Call SaveAccountsJournal()
            End If

            'MessageBox.Show("Total Balance for Suspense is " & SuspTotalBal)

            'Retained Earnings (RE) = Income - Expenses
            'Income = Sum all the Incomes(Profit(+) and Loss (-))
            'Expense = Sum all the Expenses

            Dim IncTotalBal As Double = 0.0
            Dim ExpTotalBal As Double = 0.0
            Dim RETotalBal As Double = 0.0

            'Incomes

            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)

            Dim MyIncAcArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 9 Or AccountTypeID = 10 And CompanyID =" & MyCompanyID)
            Dim MyIncAcRow As MainDataSet.AccountsRow

            For Each MyIncAcRow In MyIncAcArray
                Dim MyAcID As Integer = MyIncAcRow.AccountID

                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim MyIncArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID =" & MyAcID)

                Dim MyIncRow As MainDataSet.ActPostingRow

                'loop them in the table records
                For Each MyIncRow In MyIncArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    Dim IncDrCrID As Integer = 0

                    'Get Debit/Credit ID
                    IncDrCrID = MyIncRow.DrCrID
                    MyExRt = MyIncRow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If IncDrCrID = 1 Then 'Debit
                        DrCrAmt = MyIncRow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = MyIncRow.Amount * MyExRt
                    End If
                    IncTotalBal += DrCrAmt

                Next

            Next

            ' MessageBox.Show("Total Income Balance is " & IncTotalBal)


            'Expenses

            frm.AccountsTableAdapter.Fill(frm.MyDataSet.Accounts)

            Dim MyExpAcArray As Array = frm.MyDataSet.Accounts.Select("AccountTypeID = 11 Or AccountTypeID = 12 Or AccountTypeID = 13 And CompanyID =" & MyCompanyID)
            Dim MyExpAcRow As MainDataSet.AccountsRow

            For Each MyExpAcRow In MyExpAcArray
                Dim MyAcID As Integer = MyExpAcRow.AccountID

                frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
                Dim MyExpArray As Array = frm.MyDataSet.ActPosting.Select("Active = 1 And AccountID =" & MyAcID)

                Dim MyExpRow As MainDataSet.ActPostingRow

                'loop them in the table records
                For Each MyExpRow In MyExpArray

                    Dim DrCrAmt As Double = 0.0
                    Dim MyExRt As Double = 1.0

                    Dim ExpDrCrID As Integer = 0

                    'Get Debit/Credit ID
                    ExpDrCrID = MyExpRow.DrCrID
                    MyExRt = MyExpRow.ExchangeRate

                    ExRate = 1.0
                    FCurrencyID = 0

                    If ExpDrCrID = 2 Then 'Credit
                        DrCrAmt = MyExpRow.Amount * -1 * MyExRt
                    Else
                        DrCrAmt = MyExpRow.Amount * MyExRt
                    End If

                    ExpTotalBal += DrCrAmt

                Next

            Next

            'MessageBox.Show("Total Expense Balance is " & ExpTotalBal)


            'Calculate the RE 
            RETotalBal = IncTotalBal - ExpTotalBal

            'Transfer the Amount
            'Populate values to save to the account posting
            JournDate = Date.Now()
            OBJournNoGen = "Cap "
            _OBTransType = 16

            JournTableName = "Company"
            JournTableID = 0
            JournARAmt = RETotalBal
            JournAccountID2 = 2 'Equity Account
            JFYClosed = True
            _OBPosting = True
            _OBClosedFY = False
            JournAmount = RETotalBal
            JournNameID = 0
            _ARPDrCrID = 1
            _OBJCrDrID = 2
            JournAccountID1 = 3 'RE
            JournMemo = "Transfer From Retained Earnings to Capital Account " & Date.Now()

            If RETotalBal <> 0 Then
                'Add the Suspense Amount to the Capital
                Call SaveAccountsJournal()
            End If


            'MessageBox.Show("Total RE Balance is " & RETotalBal)

            'Reset the Record and Update FY Tracking record
            Call ResetFYRecords()

            Call RefreshJournalList()

            MainMDI.StatusLabel.Text = "Fiancial Year End Successful"

        Catch ex As Exception
            MessageBox.Show("Error occured while doing Financial Year End", ex.Message)
        End Try

    End Sub

    Private Sub ResetFYRecords()

        Dim frm As New MainMDI

        frm.JournalTableAdapter.Fill(frm.MyDataSet.Journal)
        Dim myJournalArray As Array = frm.MyDataSet.Journal.Select("CompanyID =" & MyCompanyID)
        'put them in array or rows
        Dim myJournalRow As MainDataSet.JournalRow

        'loop them in the table records
        For Each myJournalRow In myJournalArray

            Dim JID As Integer
            Dim Active As Integer

            With myJournalRow
                .BeginEdit()
                If .FYClosed = True Then
                    .Active = True
                    .FYClosed = False
                    JID = .JournalID
                    Active = 1
                    Call ActivatePosting(JID, Active)
                Else
                    .Active = False
                    .FYClosed = False
                    JID = .JournalID
                    Active = 0
                    Call ActivatePosting(JID, Active)
                End If
                .EndEdit()
            End With
            frm.JournalTableAdapter.Update(frm.MyDataSet)

        Next

        'Update FY End Table

        frm.FYEndTableAdapter.Fill(frm.MyDataSet.FYEnd)
        Dim FYRow As MainDataSet.FYEndRow
        FYRow = frm.MyDataSet.FYEnd.NewFYEndRow
        With FYRow
            .Dated = Date.Now()
        End With
        frm.MyDataSet.FYEnd.AddFYEndRow(FYRow)
        frm.FYEndTableAdapter.Update(frm.MyDataSet)

    End Sub

    Private Sub ActivatePosting(ByVal JID As Integer, ByVal Active As Integer)

        Dim frm As New MainMDI
        frm.ActPostingTableAdapter.Fill(frm.MyDataSet.ActPosting)
        Dim myAcPostingArray As Array = frm.MyDataSet.ActPosting.Select("JournalID =" & JID)
        'put them in array or rows
        Dim myAcPostingRow As MainDataSet.ActPostingRow

        'loop them in the table records
        For Each myAcPostingRow In myAcPostingArray

            With myAcPostingRow
                .BeginEdit()
                .Active = Active
                .EndEdit()
            End With
            frm.ActPostingTableAdapter.Update(frm.MyDataSet)

        Next

    End Sub

    Public Sub DelTransactions(ByVal MyNameID As Integer, ByVal MyTableID As Integer)

        Try
            'Call delete record
            Dim frm As New MainMDI
            frm.JournalTableAdapter.Fill(frm.MyDataSet.Journal)
            Dim myArray As Array = frm.MyDataSet.Journal.Select("NameID = " & MyNameID & "And TableID = " & MyTableID)
            'put them in array or rows
            Dim myRow As MainDataSet.JournalRow

            'loop them in the table records
            For Each myRow In myArray

                myRow.Delete()
                frm.JournalTableAdapter.Update(frm.MyDataSet)

            Next

            Call RefreshOtherList()

        Catch ex As Exception
            MessageBox.Show("Error occured while deleting Journals", ex.Message)
        End Try

    End Sub

    Public Sub DelStock()

        Try
            'Call delete record
            Dim frm As New MainMDI
            frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
            Dim myArray As Array = frm.MyDataSet.Stock.Select("CompanyID =" & MyCompanyID)
            'put them in array or rows
            Dim myRow As MainDataSet.StockRow

            'loop them in the table records
            For Each myRow In myArray

                myRow.Delete() 'Delete all the Stock 
                frm.StockTableAdapter.Update(frm.MyDataSet)

            Next

            frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

        Catch ex As Exception
            MessageBox.Show("Error occured while deleting Stock", ex.Message)
        End Try

    End Sub

    Public Sub UpdateFYEndDate()

        Dim frm As New MainMDI
        frm.FYEndTableAdapter.Fill(frm.MyDataSet.FYEnd)
        Dim myArray As Array = frm.MyDataSet.FYEnd.Select("CompanyID =" & MyCompanyID)
        'put them in array or rows
        Dim myRow As MainDataSet.FYEndRow

        If Not myArray Is Nothing Then 'Repeated

            'loop them in the table records
            For Each myRow In myArray

                With myRow
                    .BeginEdit()
                    .Dated = Date.Now()
                    .EndEdit()
                End With
                frm.FYEndTableAdapter.Update(frm.MyDataSet)
            Next

        Else 'New Time

            myRow = frm.MyDataSet.FYEnd.NewFYEndRow
            With myRow
                .Dated = Date.Now()
                .CompanyID = MyCompanyID
            End With
            frm.MyDataSet.FYEnd.AddFYEndRow(myRow)
            frm.FYEndTableAdapter.Update(frm.MyDataSet)
        End If

    End Sub

#End Region

#Region "RecordOperationMessages"

    Public Sub AddMessage()

        MainMDI.StatusLabel.Text = "Creating new record ... "

    End Sub

    Public Sub AddMultipleMessage()

        MainMDI.StatusLabel.Text = "Creating new multiple records ... "

    End Sub

    Public Sub AddSuccessMessage()

        MainMDI.StatusLabel.Text = "New record successfully added"

    End Sub

    Public Sub SaveSuccessMessage()

        MainMDI.StatusLabel.Text = "Save Record successfully"

    End Sub

    Public Sub AddCancelMessage()

        MainMDI.StatusLabel.Text = "New record operation canceled."

    End Sub

    Public Sub EditRecordMessage()

        MainMDI.StatusLabel.Text = "Editing activity ..."

    End Sub

    Public Sub CloneRecordMessage()

        MainMDI.StatusLabel.Text = "Cloning Record ..."

    End Sub

    Public Sub EditSuccessMessage()

        MainMDI.StatusLabel.Text = "Edit record operation successful."

    End Sub

    Public Sub EditCancelMessage()

        MainMDI.StatusLabel.Text = "Edit record operation cancelled."

    End Sub

    Public Sub DeleteRecordMessage()

        MainMDI.StatusLabel.Text = "Deleting record ..."

    End Sub

    Public Sub DeleteSuccessMessage()

        MainMDI.StatusLabel.Text = "Record deleted successfully."

    End Sub

    Public Sub ActivateRecordMessage()

        MainMDI.StatusLabel.Text = "Activating record ..."

    End Sub

    Public Sub ActivateSuccessMessage()

        MainMDI.StatusLabel.Text = "Record successfully Activated."

    End Sub

    Public Sub ActivateCancelMessage()

        MainMDI.StatusLabel.Text = "Activate record operation cancelled"

    End Sub

    Public Sub DeactivateRecordMessage()

        MainMDI.StatusLabel.Text = "Deactivating record ..."

    End Sub

    Public Sub DeactivateSuccessMessage()

        MainMDI.StatusLabel.Text = "Record successfully Deactivated."

    End Sub

    Public Sub DeactivateCancelMessage()

        MainMDI.StatusLabel.Text = "Deactivate record operation cancelled"

    End Sub

    Public Sub AppointStaffMessage()

        MainMDI.StatusLabel.Text = "Appointing Staff ..."

    End Sub

    Public Sub AppointStaffSuccessMessage()

        MainMDI.StatusLabel.Text = "Staff successfully Appointed."

    End Sub

    Public Sub AppointStaffCancelMessage()

        MainMDI.StatusLabel.Text = "Appoint Staff operation cancelled"

    End Sub

    Public Sub AppointLecturerMessage()

        MainMDI.StatusLabel.Text = "Appointing Lecturer ..."

    End Sub

    Public Sub AppointLecturerSuccessMessage()

        MainMDI.StatusLabel.Text = "Lecturer successfully Appointed."

    End Sub

    Public Sub AppointLecturerCancelMessage()

        MainMDI.StatusLabel.Text = "Appoint Lecturer operation cancelled"

    End Sub

    Public Sub AdmitRecordMessage()

        MainMDI.StatusLabel.Text = "Admitting student ..."

    End Sub

    Public Sub AdmitSuccessMessage()

        MainMDI.StatusLabel.Text = "Student successfully Admitted."

    End Sub

    Public Sub AdmitCancelMessage()

        MainMDI.StatusLabel.Text = "Admit Student operation cancelled"

    End Sub

    Public Sub CloseRecordMessage()

        MainMDI.StatusLabel.Text = "Closing activity ..."

    End Sub

    Public Sub CloseSuccessMessage()

        MainMDI.StatusLabel.Text = "Activity successfully Closed."

    End Sub

    Public Sub CloseCancelMessage()

        MainMDI.StatusLabel.Text = "Close Activity operation cancelled"

    End Sub

    Public Sub OpenRecordMessage()

        MainMDI.StatusLabel.Text = "Opening activity ..."

    End Sub

    Public Sub OpenSuccessMessage()

        MainMDI.StatusLabel.Text = "Activity successfully Opened."

    End Sub

    Public Sub OpenCancelMessage()

        MainMDI.StatusLabel.Text = "Open Activity operation cancelled"

    End Sub

    Public Sub DeleteCancelMessage()

        MainMDI.StatusLabel.Text = "Delete record operation cancelled"

    End Sub

    Public Sub ProblemMessage()

        MainMDI.StatusLabel.Text = "Problem updating Record."

    End Sub

    Public Sub NoRecordMessage()

        MainMDI.StatusLabel.Text = "There is no record selected for this action"

    End Sub

#End Region

#Region "Forms layout Setup"

    ''' <summary>
    ''' Sets parameters for ChildForm and opens is as child of the MainPanel
    ''' </summary>
    ''' <param name="ChildForm"></param>
    ''' <remarks></remarks>
    Public Sub OpenChildForm(ByVal ChildForm As Form)

        'specify parameters before showing
        With ChildForm

            ' Make it a child of this MDI form before showing it.
            .MdiParent = MainMDI
            .TopLevel = False
            .WindowState = FormWindowState.Maximized
            .ShowInTaskbar = False
            .Size = New Size(830, 500)

            .FormBorderStyle = Windows.Forms.FormBorderStyle.FixedToolWindow

        End With

        'add to the containing Panel before showing new form
        MainMDI.MainSplitContainer.Panel2.Controls.Add(ChildForm)

        ChildForm.Show()

        Call ListForms() 'relist the forms (add to the list of open forms)

    End Sub
    ''' <summary>
    ''' Resets the list of open forms shown in the ListBox; Adds/Removes the appropriate forms
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub ListForms()

        'clear listbox before adding new forms
        MainMDI.FormsListBox.Items.Clear()

        'Relist open forms
        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            MainMDI.FormsListBox.Items.Add(ChildForm.Text)
        Next

    End Sub

    Public Sub ListReminder(ByVal SName As String)

        'List reminders
        MainMDI.ReminderListBox.Items.Add(SName)

    End Sub

#End Region

#Region "Textbox Validation code"
    ''' <summary>
    ''' Checks textbox for non-numeric, multiple decimals, decimal >2, -, characters. beeps and corrects
    ''' </summary>
    ''' <param name="TxtBox"></param>
    ''' <remarks></remarks>
    Public Sub ValidateMe(ByVal TxtBox As TextBox)

        Dim X As Integer 'the character supplied

        'reformat for decimal
        If TxtBox.Text <> "" Then
            If TxtBox.Text = "." Then
                TxtBox.Text = "0."
            End If

            'check for decimal'' this code doesnt look right!!!
            If Microsoft.VisualBasic.Right(TxtBox.Text, 1) = ".0" Then
                System.Console.Beep() '1000, 3000)
                TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
            End If

            'check for repeating decimal
            X = 1
            Do Until Len(TxtBox.Text) = X
                If Mid(TxtBox.Text, X, 1) = "." Then
                    Exit Do
                End If
                X = X + 1
            Loop

            If Len(TxtBox.Text) <> X Then
                If Microsoft.VisualBasic.Right(TxtBox.Text, 1) = "." Then
                    System.Console.Beep() '1000, 3000)
                    TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
                End If
            End If

            'check for long decimals
            X = InStr(TxtBox.Text, ".")
            If X < Len(TxtBox.Text) - 2 And X <> 0 Then
                ' System.Console.Beep() '1000, 3000)
                TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
            End If

            'check for - or / or * or +; user wants calculator? ' Or InStr(TxtBox.Text, "-") <> 0 _
            If InStr(TxtBox.Text, "+") <> 0 _
            Or InStr(TxtBox.Text, "*") <> 0 _
            Or InStr(TxtBox.Text, "/") <> 0 Then

                System.Console.Beep() '1000, 3000)
                TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)
            Else

            End If

            'check for space
            TxtBox.Text = Trim(TxtBox.Text)

            'check for numeric
            If Not IsNumeric(TxtBox.Text) Then
                If TxtBox.Text <> "" And TxtBox.Text <> "-" Then
                    'TxtToValidate.BackColor = Color.Red
                    System.Console.Beep() '1000, 3000)
                    TxtBox.Text = Microsoft.VisualBasic.Left(TxtBox.Text, Len(TxtBox.Text) - 1)

                    If Len(TxtBox.Text) = 0 Then
                        TxtBox.Text = 0
                    End If
                    'TxtToValidate.BackColor = Color.White
                End If
            End If

        End If

        TxtBox.SelectionStart = Len(TxtBox.Text)

    End Sub
    ''' <summary>
    ''' Receives TextBox name, picks its value, formats and returns value rounded off to nearest 5 cents
    ''' </summary>
    ''' <param name="TxtBox"></param>
    ''' <remarks></remarks>
    Public Sub FormatMe(ByVal TxtBox As TextBox)

        Try

            If TxtBox.Text = "" Then 'if it is null
                TxtBox.Text = "0.00"
            Else
                Dim fig As Decimal = TxtBox.Text 'check if it is multiple zeros, <> 0
                If fig = 0 Then
                    TxtBox.Text = "0.00"
                Else 'the textbox has a value which needs to be rounded off to nearest 5 cents
                    Dim myMod As Decimal = TxtBox.Text Mod 0.05D

                    If myMod >= 0 AndAlso myMod < 0.025 Then
                        fig = System.Math.Round((fig - myMod), 2, MidpointRounding.AwayFromZero)
                    ElseIf myMod >= 0.025 Then
                        fig = System.Math.Round((fig - myMod) + 0.05D, 2, MidpointRounding.AwayFromZero)
                    End If

                    TxtBox.Text = fig.ToString("###,###.00") 'finally format the result

                End If
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Format Error!")
            'Finally
            'Return Box.Text 'send the result back to the requesting textbox
        End Try

    End Sub

#End Region

#Region "Items Valuation"

    Private Sub SaveStock()

    End Sub

    Dim myID As Integer = 0

    Public Sub SaveActPosting(ByVal isNew As Boolean, _
                           ByVal JID As Integer, _
                           ByVal desc As String, _
                           ByVal jBSID As Integer, _
                           ByVal jPLID As Integer, _
                           ByVal jNo As String, _
                           ByVal dated As Date, _
                           ByVal TTypeID As Integer, _
                           ByVal actID As Integer, _
                           ByVal DrCrID As Integer, _
                           ByVal amt As Double, _
                           ByVal posted As Boolean, _
                           ByVal closed As Boolean, _
                           ByVal nameID As Integer, _
                           ByVal tblID As Integer, _
                           ByVal tblName As String, _
                           ByVal staffID As Integer, _
                           ByVal reconciled As Boolean, _
                           ByVal ExchRate As Double, _
                           ByVal currID As Integer, _
                          Optional ByVal BankID As Integer = 4, _
                          Optional ByVal FundTypeID As Integer = 2)

        Dim actRow As MainDataSet.ActPostingRow

        If isNew = True Then
            actRow = JournalDialog.MyDataSet.ActPosting.NewActPostingRow
        Else
            actRow = JournalDialog.MyDataSet.ActPosting.FindByActPostID(myID)
            actRow.BeginEdit()
        End If

        With actRow

            .JournalID = JID
            .Description = desc
            .JournalBSID = jBSID
            .JournalPLID = jPLID
            .JournalNo = jNo
            .Dated = dated
            .TransTypeID = TTypeID
            .AccountID = actID 'Cost of Goods Sold
            .DrCrID = DrCrID 'Debit/Credit
            .Amount = amt
            .Posted = posted
            .ClosedFY = closed
            .NameID = nameID '""
            .TableID = tblID '""
            .TableName = tblName
            .StaffID = staffID
            .Reconciled = reconciled
            .Active = 1
            .ExchangeRate = ExchRate
            .CurrencyID = currID
            .CompanyID = MyCompanyID

            .ActivityID = 1

            .StaffID = LoginStaffID
            .MinistryID = BankID
            .PayeeNameID = BankID
            .ClassID = FundTypeID
            .LastUpdated = Date.Now()

        End With

        If isNew = True Then
            JournalDialog.MyDataSet.ActPosting.AddActPostingRow(actRow)
        Else
            actRow.EndEdit()
        End If

        JournalDialog.ActPostingTableAdapter.Update(JournalDialog.MyDataSet)

    End Sub

    Public Sub SaveJournal(ByVal isNew As Boolean, _
                            ByVal myID As Integer, _
                            ByVal dtd As Date, _
                            ByVal jNo As String, _
                            ByVal PONo As String, _
                            ByVal chqNo As String, _
                            ByVal ttpID As Integer, _
                            ByVal actID As Integer, _
                            ByVal undepGp As Boolean, _
                            ByVal depTo As Boolean, _
                            ByVal depToID As Integer, _
                            ByVal DrCrID As Integer, _
                            ByVal tAmt As Double, _
                            ByVal suppID As Integer, _
                            ByVal custID As Integer, _
                            ByVal tenID As Integer, _
                            ByVal lldID As Integer, _
                            ByVal amtpd As Double, _
                            ByVal bal As Double, _
                            ByVal amtdue As Double, _
                            ByVal credits As Double, _
                            ByVal creditBF As Double, _
                            ByVal pymt As Double, _
                            ByVal nameID As Integer, _
                            ByVal tblID As Integer, _
                            ByVal tblName As String, _
                            ByVal clsID As Integer, _
                            ByVal pymthID As Integer, _
                            ByVal address As String, _
                            ByVal memo As String, _
                            ByVal cusMsg As String, _
                            ByVal billRcd As Boolean, _
                            ByVal billed As Boolean, _
                            ByVal credit As Boolean, _
                            ByVal incVAT As Boolean, _
                            ByVal toPrint As Boolean, _
                            ByVal unDep As Boolean, _
                            ByVal delvd As Boolean, _
                            ByVal paid As Boolean, _
                            ByVal void As Boolean, _
                            ByVal refund As Boolean, _
                            ByVal refunded As Boolean, _
                            ByVal reconciled As Boolean, _
                            ByVal opening As Boolean, _
                            ByVal posted As Boolean, _
                            ByVal active As Boolean, _
                            ByVal FYclose As Boolean, _
                            ByVal ConvJID As Integer, _
                            ByVal Conv As Boolean, _
                            ByVal ExchRate As Double, _
                            ByVal currID As Integer, _
                            Optional ByVal myDate As Date = #1/1/2000#, _
                            Optional ByVal SlipID As Integer = 0, _
                            Optional ByVal isReverse As Boolean = False)

        Dim journalRow As MainDataSet.JournalRow

        If isNew = True Then
            journalRow = JournalDialog.MyDataSet.Journal.NewJournalRow
        Else
            journalRow = JournalDialog.MyDataSet.Journal.FindByJournalID(myID)
            journalRow.BeginEdit()
        End If

        If myDate = #1/1/2000# Then
            myDate = Date.Today()
        End If

        With journalRow

            .Dated = dtd
            .DateDue = dtd
            .JournalNo = jNo
            .PONo = PONo
            .ChequeNo = chqNo
            .TransTypeID = ttpID
            .AccountID = actID
            .Undeposited = undepGp
            .DepositedTo = depTo
            .ActDepositedTo = depToID
            .DrCrID = DrCrID
            .TotalAmt = tAmt
            .ProviderID = suppID
            .CustomerID = custID
            .TenantID = tenID
            .LandLordID = lldID
            .AmountPaid = amtpd
            .Balance = bal
            .AmtDue = amtdue
            .Credits = credits
            .CreditsBF = creditBF
            .Payment = pymt
            .NameID = nameID
            .TableID = tblID
            .TableName = tblName
            .ClassID = clsID
            .PymtMethodID = pymthID
            .Address = address
            .Memo = memo
            .CustMsg = cusMsg
            .BillRecd = billRcd
            .Billed = billed
            .Credit = credit
            .InclVAT = incVAT
            .ToBePrinted = toPrint
            .Undeposited = unDep
            .Delivered = delvd
            .Paid = paid
            .Void = void

            .Reconciled = reconciled
            .Opening = opening
            .FYClosed = FYclose
            .ConvertedJID = ConvJID
            .Converted = Conv
            .ExchangeRate = ExchRate
            .CurrencyID = currID

            .CompanyID = MyCompanyID
            .Active = active

            ' .IsMemo = IsMemorised


            .isReverse = isReverse


            .StaffID = LoginStaffID
            .SlipID = SlipID

            .LastUpdated = Date.Now()

        End With

        If isNew = True Then
            JournalDialog.MyDataSet.Journal.AddJournalRow(journalRow)
        Else
            journalRow.EndEdit()
        End If

        JournalDialog.JournalTableAdapter.Update(JournalDialog.MyDataSet)

    End Sub

    Public Sub SaveJournalPL(ByVal isNew As Boolean, _
                              ByVal myID As Integer, _
                              ByVal jID As Integer, _
                              ByVal desc As String, _
                              ByVal amt As Double, _
                              ByVal taxID As Double, _
                              ByVal taxAmt As Double, _
                              ByVal actID As Integer, _
                              ByVal DrCrID As Integer, _
                              ByVal reconciled As Boolean, _
                              ByVal TrnsTypeID As Integer, _
                              ByVal ActivityID As Integer)

        Dim jPLRow As MainDataSet.JournalPLRow

        If isNew = True Then
            jPLRow = JournalDialog.MyDataSet.JournalPL.NewJournalPLRow
        Else
            jPLRow = JournalDialog.MyDataSet.JournalPL.FindByJournalPLID(myID)
            jPLRow.BeginEdit()
        End If

        With jPLRow

            .JournalID = jID
            .Description = desc
            .Amount = amt
            .TaxID = taxID
            .TaxAmt = taxAmt
            .AccountID = actID
            .DrCrID = DrCrID
            .Reconciled = reconciled
            .TransTypeID = TrnsTypeID
            .ActivityID = ActivityID
            .LastUpdated = Date.Now()

        End With

        If isNew = True Then
            JournalDialog.MyDataSet.JournalPL.AddJournalPLRow(jPLRow)
        Else
            jPLRow.EndEdit()
        End If

        JournalDialog.JournalPLTableAdapter.Update(JournalDialog.MyDataSet)

    End Sub

    Public Sub SaveJournalBS(ByVal isNew As Boolean, _
                              ByVal myID As Integer, _
                              ByVal jID As Integer, _
                              ByVal itemID As Integer, _
                              ByVal desc As String, _
                              ByVal quan As Double, _
                              ByVal rate As Double, _
                              ByVal amt As Double, _
                              ByVal taxID As Integer, _
                              ByVal taxAmt As Double, _
                              ByVal actID As Integer, _
                              ByVal DrCrID As Integer, _
                              ByVal reconciled As Boolean, _
                              ByVal lastUpdated As Date, _
                              ByVal TrnsTypeID As Integer)

        Dim jBSRow As MainDataSet.JournalBSRow

        If isNew = True Then
            jBSRow = JournalDialog.MyDataSet.JournalBS.NewJournalBSRow
        Else
            jBSRow = JournalDialog.MyDataSet.JournalBS.FindByJournalBSID(myID)
            jBSRow.BeginEdit()
        End If

        With jBSRow

            .JournalID = jID
            .ItemID = itemID
            .Description = desc
            .Quan = quan
            .Rate = rate
            .Amount = amt
            .TaxID = taxID
            .TaxAmt = taxAmt
            .AccountID = actID
            .DrCrID = DrCrID
            .Reconciled = reconciled
            .TransTypeID = TrnsTypeID
            .LastUpdated = Date.Now()

        End With

        If isNew = True Then
            JournalDialog.MyDataSet.JournalBS.AddJournalBSRow(jBSRow)
        Else
            jBSRow.EndEdit()
        End If

        JournalDialog.JournalBSTableAdapter.Update(JournalDialog.MyDataSet)

    End Sub

    Public Sub ItemsValuation(ByVal ItmID As Integer, _
                            ByVal Qn As Double, _
                            ByVal Rt As Double, _
                            ByVal ttp As Integer, _
                            ByVal iNew As Boolean, _
                            ByVal acPBSID As Integer, _
                            ByVal dtd As Date, _
                            ByVal JID As Integer, _
                            ByVal rtnJID As Integer, _
                            ByVal rtnBSID As Integer, _
                            ByVal preVal As Double, _
                            ByVal Description As String, _
                            ByVal inKind As Boolean, _
                            Optional ByVal myAccountID As Integer = 0)

        Dim IncomeAc As Integer
        Dim COGSAc As Integer
        Dim ItmCost As Double
        Dim StockAc As Integer
        Dim StockTransitAc As Integer = 6 'Reserved Account

        Dim MyExRate As Double = 1.0
        Dim MyCurrID As Integer = 0

        MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
        MainMDI.ItemsTableAdapter.Fill(MainMDI.MyDataSet.Items)

        'get the Valuation Method set for this item
        Dim myVal As Integer
        Dim myItmType As Integer = 0

        If ttp = 16 Then
            myVal = rtnOBValID
            myItmType = 2
            Delivered = True
        Else
            Dim valRow As MainDataSet.ItemsRow
            valRow = MainMDI.MyDataSet.Items.FindByItemID(ItmID)
            myItmType = valRow.ItemTypeID

            'Stock Accounts
            StockAc = valRow.StockInHandID
            StockTransitAc = valRow.StockInTransID

            myVal = valRow.ValuationID '1 = FIFO; 2 = LIFO; 3 = Av; 4 = WtAv; 5 = Valuation

            IncomeAc = valRow.IncAcID
            COGSAc = valRow.COGSAcID
            'StockAc = valRow.AssetAcID

        End If

        Dim qty As Double = 0
        Dim rat As Double = 0
        Dim ttyp As Integer = 0
        Dim inQty As Integer = 0
        Dim outQty As Integer = 0
        Dim rtnJBSID As Integer = 0

        Dim FIFOBal As Double = 0.0
        Dim LIFOBal As Double = 0.0
        Dim Bal As Double = 0.0

        Dim inStr As String = ""
        Dim outStr As String = ""
        Dim iCount As Integer = 0
        Dim oCount As Integer = 0
        'Dim inArray()
        'Dim outArray()

        Dim RemQty As Integer = 0
        Dim oldQty As Integer = 0
        Dim oldRemQty As Integer = 0
        Dim NewBal As Integer = 0
        Dim PrevQty As Double = 0.0
        Dim curQty As Double = 0.0

        If myItmType = 2 Then
            'ADDED CODE
            Select Case ttp

                'INVOICE AND CASH SALES
                Case 1, 8, 3 'REDUCES STOCK

                    MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                    Dim MyStkArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID = " & ItmID & "And StockBal > 0") '& " And TransTypeID = 16 Or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14 ")

                    If myVal = 1 Then 'FIFO

                        If iNew = True Then 'New Journal

                            Dim myRow As MainDataSet.StockRow
                            qty = Qn

                            MyExRate = 1.0
                            MyCurrID = 0

                            'Post the Income Account(Credit Income act);Both Invoice & CSs
                            ItmCost = Rt * Qn 'SP
                            MyExRate = ExRate
                            MyCurrID = FCurrencyID

                            If inKind = False Then SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)




                            For Each myRow In MyStkArray

                                'Filter the Transaction Type
                                If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


                                    rtnJBSID = myRow.JournalBSID
                                    ' Dim myTable As String = myRow.Table.ToString()
                                    Dim MainQty As Double = 0
                                    If qty = 0 Then
                                        Exit For
                                    End If

                                    If myRow.StockBal > 0 Then

                                        If myRow.StockBal >= qty Then
                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = qty
                                            myRow.StockBal = myRow.StockBal - qty
                                            myRow.EndEdit()
                                            qty = 0
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)
                                                ItmCost = myRow.Rate * MainQty 'BP

                                                MyExRate = 1.0
                                                MyCurrID = 1

                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID

                                                If myAccountID = 54 Then
                                                    'POST (DR INKIND 54)
                                                    Description = Description & "In Kind Issuance"
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, 54, 1, ItmCost, MyExRate, MyCurrID)
                                                Else
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)
                                                End If


                                                'Post the Stock Account(Cr Stock act)
                                                ItmCost = myRow.Rate * MainQty 'BP

                                                MyExRate = 1.0
                                                MyCurrID = 1

                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID


                                                If myAccountID = 54 Then 'REDUCES STOCK CR(STOCK)
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)
                                                Else
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)
                                                End If

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        Else

                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = myRow.StockBal
                                            RemQty = qty - myRow.StockBal
                                            myRow.StockBal = 0
                                            myRow.EndEdit()
                                            qty = RemQty
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)


                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        End If

                                    End If

                                End If

                            Next

                        Else 'Editing Journal

                            'BEGINS
                            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                            Dim MyInvArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
                            Dim myInvRow As MainDataSet.StockRow
                            'Check whether the array collected the records/return Qty to the PO
                            If MyInvArray.Length > 0 Then

                                Array.Reverse(MyInvArray) 'Reverse the array
                                For Each myInvRow In MyInvArray

                                    Dim MyInvID As Integer = myInvRow.StockID
                                    Dim POqty As Double = myInvRow.Quantity
                                    Dim rtnID As Integer = myInvRow.RtnBSID

                                    Dim mystkEditRow As MainDataSet.StockRow
                                    MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                                    Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)
                                    Array.Reverse(MyStkEditArray) 'Reverse the array
                                    'Return Invoice/Cash Sales quantity back to the affected PO
                                    For Each mystkEditRow In MyStkEditArray
                                        If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

                                            mystkEditRow.BeginEdit()
                                            rtnJBSID = mystkEditRow.JournalBSID
                                            mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
                                            mystkEditRow.EndEdit()
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                        End If

                                    Next


                                    Dim frm As New MainMDI
                                    frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
                                    Dim MyNewStk As MainDataSet.StockRow
                                    MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
                                    If MyNewStk Is Nothing Then
                                    Else
                                        MyNewStk.Delete() 'Delete the Record before posting
                                    End If

                                    frm.StockTableAdapter.Update(frm.MyDataSet)
                                    frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

                                Next

                            Else

                            End If

                            'Post New BS row 

                            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                            MyStkArray = Nothing
                            MyStkArray = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID)
                            Dim myRow As MainDataSet.StockRow

                            qty = Qn

                            'Post the Income Account(Credit Income act);Both Invoice & CSs

                            MyExRate = 1.0
                            MyCurrID = 0

                            ItmCost = Rt * Qn 'SP
                            MyExRate = ExRate
                            MyCurrID = FCurrencyID
                            Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

                            For Each myRow In MyStkArray
                                'Filter the Transaction Type
                                If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


                                    Dim MainQty As Double = 0
                                    If qty = 0 Then
                                        Exit For
                                    End If

                                    If myRow.StockBal > 0 Then

                                        If myRow.StockBal >= qty Then
                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = qty
                                            myRow.StockBal = myRow.StockBal - qty
                                            myRow.EndEdit()
                                            qty = 0
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        Else

                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = myRow.StockBal
                                            RemQty = qty - myRow.StockBal
                                            myRow.StockBal = 0
                                            myRow.EndEdit()
                                            qty = RemQty
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)
                                                ItmCost = myRow.Rate * MainQty 'BP
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        End If

                                    End If

                                End If

                            Next
                            'ENDS

                        End If



                    ElseIf myVal = 2 Then 'LIFO
                        'Reverse the array for the LIFO Operation (Last In First Out)
                        Array.Reverse(MyStkArray)

                        If iNew = True Then 'New Journal

                            Dim myRow As MainDataSet.StockRow
                            qty = Qn

                            'Post the Income Account(Credit Income act);Both Invoice & CSs

                            MyExRate = 1.0
                            MyCurrID = 0

                            ItmCost = Rt * Qn 'SP
                            MyExRate = ExRate
                            MyCurrID = FCurrencyID
                            Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

                            For Each myRow In MyStkArray

                                'Filter the Transaction Type
                                If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

                                    rtnJBSID = myRow.JournalBSID

                                    Dim MainQty As Double = 0
                                    If qty = 0 Then
                                        Exit For
                                    End If

                                    If myRow.StockBal > 0 Then

                                        If myRow.StockBal >= qty Then
                                            myRow.BeginEdit()
                                            MainQty = qty
                                            myRow.StockBal = myRow.StockBal - qty
                                            myRow.EndEdit()
                                            qty = 0
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        Else
                                            myRow.BeginEdit()
                                            RemQty = qty - myRow.StockBal
                                            MainQty = myRow.StockBal
                                            myRow.StockBal = 0
                                            myRow.EndEdit()
                                            qty = RemQty
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        End If

                                    End If

                                End If

                            Next

                        Else 'Editing

                            'BEGINS
                            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                            Dim MyInvArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

                            Dim myInvRow As MainDataSet.StockRow
                            'Check whether the array collected the records/return Qty to the PO
                            If MyInvArray.Length > 0 Then

                                'Array.Reverse(MyInvArray) 'Reverse the array
                                For Each myInvRow In MyInvArray

                                    Dim MyInvID As Integer = myInvRow.StockID
                                    Dim POqty As Double = myInvRow.Quantity
                                    Dim rtnID As Integer = myInvRow.RtnBSID

                                    Dim mystkEditRow As MainDataSet.StockRow
                                    Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)

                                    'Array.Reverse(MyStkEditArray) 'Reverse the array
                                    'Return Invoice/Cash Sales quantity back to the affected PO
                                    For Each mystkEditRow In MyStkEditArray

                                        If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

                                            mystkEditRow.BeginEdit()
                                            rtnJBSID = mystkEditRow.JournalBSID
                                            mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
                                            mystkEditRow.EndEdit()
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                        End If

                                    Next

                                    Dim frm As New MainMDI
                                    frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
                                    Dim MyNewStk As MainDataSet.StockRow
                                    MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
                                    If MyNewStk Is Nothing Then
                                    Else
                                        MyNewStk.Delete() 'Delete the Record before posting
                                    End If

                                    frm.StockTableAdapter.Update(frm.MyDataSet)
                                    frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

                                Next

                            Else

                            End If


                            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                            MyStkArray = Nothing
                            MyStkArray = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID)

                            Dim myRow As MainDataSet.StockRow
                            qty = Qn

                            'Post the Income Account(Credit Income act);Both Invoice & CSs

                            MyExRate = 1.0
                            MyCurrID = 0

                            ItmCost = Rt * Qn 'SP
                            MyExRate = ExRate
                            MyCurrID = FCurrencyID
                            Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

                            For Each myRow In MyStkArray

                                'Filter the Transaction Type
                                If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


                                    rtnJBSID = myRow.JournalBSID
                                    Dim MainQty As Double = 0
                                    If qty = 0 Then
                                        Exit For
                                    End If

                                    If myRow.StockBal > 0 Then

                                        If myRow.StockBal >= qty Then
                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = qty
                                            myRow.StockBal = myRow.StockBal - qty
                                            myRow.EndEdit()
                                            qty = 0
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        Else

                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = myRow.StockBal
                                            RemQty = qty - myRow.StockBal
                                            myRow.StockBal = 0
                                            myRow.EndEdit()
                                            qty = RemQty
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)


                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        End If

                                    End If

                                End If

                            Next

                        End If
                        'ENDS


                    Else 'Other Valuations

                        If iNew = True Then 'New Journal

                            Dim myRow As MainDataSet.StockRow
                            qty = Qn

                            'Post the Income Account(Credit Income act);Both Invoice & CSs

                            MyExRate = 1.0
                            MyCurrID = 0

                            ItmCost = Rt * Qn 'SP
                            MyExRate = ExRate
                            MyCurrID = FCurrencyID
                            Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

                            For Each myRow In MyStkArray

                                'Filter the Transaction Type
                                If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


                                    rtnJBSID = myRow.JournalBSID
                                    Dim MainQty As Double = 0
                                    If qty = 0 Then
                                        Exit For
                                    End If

                                    If myRow.StockBal > 0 Then

                                        If myRow.StockBal >= qty Then
                                            myRow.BeginEdit()
                                            MainQty = qty
                                            myRow.StockBal = myRow.StockBal - qty
                                            myRow.EndEdit()
                                            qty = 0

                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        Else
                                            myRow.BeginEdit()
                                            RemQty = qty - myRow.StockBal
                                            MainQty = myRow.StockBal
                                            myRow.StockBal = 0
                                            myRow.EndEdit()
                                            qty = RemQty

                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        End If

                                    End If

                                End If

                            Next

                        Else 'Editing Journal

                            'BEGINS
                            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                            Dim MyInvArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
                            Dim myInvRow As MainDataSet.StockRow
                            'Check whether the array collected the records/return Qty to the PO
                            If MyInvArray.Length > 0 Then

                                Array.Reverse(MyInvArray) 'Reverse the array
                                For Each myInvRow In MyInvArray

                                    Dim MyInvID As Integer = myInvRow.StockID
                                    Dim POqty As Double = myInvRow.Quantity
                                    Dim rtnID As Integer = myInvRow.RtnBSID

                                    Dim mystkEditRow As MainDataSet.StockRow
                                    Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)

                                    Array.Reverse(MyStkEditArray) 'Reverse the array
                                    'Return Invoice/Cash Sales quantity back to the affected PO
                                    For Each mystkEditRow In MyStkEditArray

                                        If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

                                            mystkEditRow.BeginEdit()
                                            rtnJBSID = mystkEditRow.JournalBSID
                                            mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
                                            mystkEditRow.EndEdit()
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                                        End If

                                    Next

                                    Dim frm As New MainMDI
                                    frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
                                    Dim MyNewStk As MainDataSet.StockRow
                                    MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
                                    If MyNewStk Is Nothing Then
                                    Else
                                        MyNewStk.Delete() 'Delete the Record before posting
                                    End If

                                    frm.StockTableAdapter.Update(frm.MyDataSet)
                                    frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

                                Next

                            Else

                            End If

                            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                            MyStkArray = Nothing
                            MyStkArray = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID)

                            Dim myRow As MainDataSet.StockRow
                            qty = Qn

                            'Post the Income Account(Credit Income act);Both Invoice & CSs

                            MyExRate = 1.0
                            MyCurrID = 0

                            ItmCost = Rt * Qn 'SP
                            MyExRate = ExRate
                            MyCurrID = FCurrencyID
                            Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

                            For Each myRow In MyStkArray

                                'Filter the Transaction Type
                                If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


                                    rtnJBSID = myRow.JournalBSID
                                    Dim MainQty As Double = 0
                                    If qty = 0 Then
                                        Exit For
                                    End If

                                    If myRow.StockBal > 0 Then

                                        If myRow.StockBal >= qty Then
                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = qty
                                            myRow.StockBal = myRow.StockBal - qty
                                            myRow.EndEdit()
                                            qty = 0
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        Else

                                            myRow.BeginEdit()
                                            rtnJBSID = myRow.JournalBSID
                                            MainQty = myRow.StockBal
                                            RemQty = qty - myRow.StockBal
                                            myRow.StockBal = 0
                                            myRow.EndEdit()
                                            qty = RemQty
                                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)


                                            'Save the Main Record
                                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                                            If Delivered = True Then

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock Account(Cr Stock act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                            Else

                                                'call posting procedure
                                                'Post the COGS Account(Dr COGS act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                MyExRate = 1.0
                                                MyCurrID = 0

                                                ItmCost = myRow.Rate * MainQty 'BP
                                                MyExRate = myRow.ExchangeRate
                                                MyCurrID = myRow.CurrencyID
                                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                            End If

                                        End If

                                    End If

                                End If

                            Next

                        End If
                        'ENDS

                    End If


                    'PO, CASH PURCHASE & OPENING BALANCE
                Case 2, 6, 14, 16, 5

                    If iNew = True Then

                        Bal = Qn

                        MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                        Dim myRow As MainDataSet.StockRow
                        myRow = MainMDI.MyDataSet.Stock.NewStockRow
                        With myRow

                            .JournalID = JID
                            .JournalBSID = acPBSID
                            .RtnBSID = rtnJBSID
                            .ItemID = ItmID
                            .TransTypeID = ttp
                            .ValuationMethodID = myVal
                            .Quantity = Qn
                            .Rate = Rt
                            .Dated = dtd
                            .StockBal = Bal

                            'Stock Status
                            If inKind Then Delivered = True
                            If Delivered = True Then
                                .StockStatus = 1 'Stock in Hand
                            Else
                                .StockStatus = 2 'Stock in Transit (In)
                            End If

                            .ExchangeRate = ExRate
                            .CurrencyID = FCurrencyID
                            .LastUpdated = Date.Now()

                        End With

                        MainMDI.MyDataSet.Stock.AddStockRow(myRow)
                        MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                    Else

                        MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                        'EDITED IT A BIT THE STOCK ARRAY 
                        Dim MysStkArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And TransTypeID =" & ttp & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
                        Dim myRow As MainDataSet.StockRow
                        For Each myRow In MysStkArray

                            myRow.BeginEdit()
                            myRow.StockBal += myRow.Quantity - Qn
                            myRow.Quantity = Qn

                            'Stock Status
                            If Delivered = True Then
                                myRow.StockStatus = 1 'Stock in Hand
                            Else
                                myRow.StockStatus = 2 'Stock in Transit (In)
                            End If

                            myRow.EndEdit()

                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                        Next

                    End If

                    'do the stock thing for inkind donations

                    If myAccountID = 53 And ttp = 5 Then
                        MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                    Dim MyStkArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID = " & ItmID & "And StockBal > 0")

                        If myVal = 1 Then 'FIFO

                            If iNew = True Then 'New Journal

                                Dim myRow As MainDataSet.StockRow
                                qty = Qn

                                MyExRate = 1.0
                                MyCurrID = 0

                                'Post the Income Account(Credit Income act);Both Invoice & CSs
                                ItmCost = Rt * Qn 'SP
                                MyExRate = ExRate
                                MyCurrID = FCurrencyID

                                For Each myRow In MyStkArray

                                    'Filter the Transaction Type
                                    If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

                                        rtnJBSID = myRow.JournalBSID
                                        ' Dim myTable As String = myRow.Table.ToString()
                                        Dim MainQty As Double = 0
                                        If qty = 0 Then
                                            Exit For
                                        End If

                                        If myRow.StockBal > 0 Then

                                            If myRow.StockBal >= qty Then
                                                myRow.BeginEdit()
                                                rtnJBSID = myRow.JournalBSID
                                                MainQty = qty
                                                ' myRow.StockBal = myRow.StockBal - qty
                                                myRow.EndEdit()
                                                qty = 0
                                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)


                                                If Delivered = True Then

                                                    'call posting procedure
                                                    'Post the STOCK Account(Dr STOCK act)
                                                    ItmCost = myRow.Rate * MainQty 'BP

                                                    MyExRate = 1.0
                                                    MyCurrID = 0

                                                    MyExRate = myRow.ExchangeRate
                                                    MyCurrID = myRow.CurrencyID
                                                    Description = "In-Kind Donation"
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

                                                    'Post the Stock Account(Cr Stock act)
                                                    ItmCost = myRow.Rate * MainQty 'BP

                                                    MyExRate = 1.0
                                                    MyCurrID = 0

                                                    MyExRate = myRow.ExchangeRate
                                                    MyCurrID = myRow.CurrencyID
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, myAccountID, 2, ItmCost, MyExRate, MyCurrID)


                                                End If

                                            Else

                                                myRow.BeginEdit()
                                                rtnJBSID = myRow.JournalBSID
                                                MainQty = myRow.StockBal
                                                RemQty = qty - myRow.StockBal
                                                myRow.StockBal = 0
                                                myRow.EndEdit()
                                                qty = RemQty
                                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)


                                                'Save the Main Record
                                                Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                                                If Delivered = True Then

                                                    'call posting procedure
                                                    'Post the COGS Account(Dr COGS act)

                                                    MyExRate = 1.0
                                                    MyCurrID = 0

                                                    ItmCost = myRow.Rate * MainQty 'BP
                                                    MyExRate = myRow.ExchangeRate
                                                    MyCurrID = myRow.CurrencyID
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                    'Post the Stock Account(Cr Stock act)

                                                    MyExRate = 1.0
                                                    MyCurrID = 0

                                                    ItmCost = myRow.Rate * MainQty 'BP
                                                    MyExRate = myRow.ExchangeRate
                                                    MyCurrID = myRow.CurrencyID
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

                                                Else

                                                    'call posting procedure
                                                    'Post the COGS Account(Dr COGS act)

                                                    MyExRate = 1.0
                                                    MyCurrID = 0

                                                    ItmCost = myRow.Rate * MainQty 'BP
                                                    MyExRate = myRow.ExchangeRate
                                                    MyCurrID = myRow.CurrencyID
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

                                                    'Post the Stock in Transit Account(Cr Stock in Transit act)

                                                    MyExRate = 1.0
                                                    MyCurrID = 0

                                                    ItmCost = myRow.Rate * MainQty 'BP
                                                    MyExRate = myRow.ExchangeRate
                                                    MyCurrID = myRow.CurrencyID
                                                    Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

                                                End If

                                            End If

                                        End If

                                    End If

                                Next

                            End If
                        End If

                    End if
        'CREDIT MEMO
                Case 11 'Credit Memo

        MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)

        Dim MyStkArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID)

        'Update the changes to the stock
        If myVal = 1 Then 'FIFO
            'Reverse the array for the FIFO Operation when doing Cr Memo
            Array.Reverse(MyStkArray)

            If iNew = False Then 'Editing Journal

                'BEGINS
                Dim MyCrArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

                Dim myCrRow As MainDataSet.StockRow
                'Check whether the array collected the records/return Qty to the PO
                If MyCrArray.Length > 0 Then

                    Array.Reverse(MyCrArray)

                    For Each myCrRow In MyCrArray

                        Dim MyCrID As Integer = myCrRow.StockID
                        Dim POqty As Double = myCrRow.Quantity

                        Dim rtnID As Integer = myCrRow.RtnBSID

                        Dim mystkEditRow As MainDataSet.StockRow
                        Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "Or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
                        'Array.Reverse(MyStkEditArray)

                        For Each mystkEditRow In MyStkEditArray

                            mystkEditRow.BeginEdit()
                            rtnJBSID = mystkEditRow.JournalBSID
                            mystkEditRow.StockBal = mystkEditRow.StockBal - POqty
                            mystkEditRow.EndEdit()
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                        Next

                        Dim frm As New MainMDI
                        frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
                        Dim MyNewStk As MainDataSet.StockRow
                        MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyCrID)
                        If MyNewStk Is Nothing Then
                        Else
                            MyNewStk.Delete() 'Delete the Record before posting
                        End If

                        frm.StockTableAdapter.Update(frm.MyDataSet)
                        frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

                    Next

                End If

                'ENDS

            End If


            'Update stock


            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
            MyStkArray = Nothing
            MyStkArray = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID)

            Dim myRow As MainDataSet.StockRow
            qty = Qn
            For Each myRow In MyStkArray
                If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Or myRow.TransTypeID = 16 Then

                    Dim myTable As String = myRow.Table.ToString()
                    'Get the return BSID of the PO affected
                    rtnJBSID = myRow.JournalBSID
                    Dim MainQty As Double = 0 'Reset the Main Qty 

                    If qty = 0 Then
                        Exit For
                    End If

                    If myRow.StockBal < myRow.Quantity Then

                        If myRow.StockBal + qty <= myRow.Quantity Then
                            myRow.BeginEdit()
                            MainQty = qty
                            myRow.StockBal = myRow.StockBal + qty
                            myRow.EndEdit()
                            qty = 0
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                            'Save the Main Record
                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            'Check whether the Items are dlivered before Posting
                            If Delivered = True Then

                                'call posting procedure
                                'Post the Stock In Hand Account(Dr Stock act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)


                                ''Post the Stock in Transit Account(Cr Transit act)
                                'ItmCost = myRow.Rate * MainQty 'BP
                                'Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost)

                            Else 'Not Delivered

                                'call posting procedure
                                'Post the Stock in Transit Account(Dr Transit act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            End If

                        Else
                            myRow.BeginEdit()
                            RemQty = qty + myRow.StockBal - myRow.Quantity
                            MainQty = myRow.Quantity - myRow.StockBal
                            myRow.StockBal = myRow.Quantity
                            myRow.EndEdit()
                            qty = RemQty
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                            'Save the Main Record
                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            'Check whether the Items are dlivered before Posting
                            If Delivered = True Then

                                'call posting procedure
                                'Post the Stock In Hand Account(Dr Stock act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)
                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            Else 'Not Delivered

                                'call posting procedure
                                'Post the Stock in Transit Account(Dr Transit act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            End If

                        End If

                    End If

                End If

            Next


        ElseIf myVal = 2 Then 'LIFO

            If iNew = False Then 'Editing

                'BEGINS
                MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                Dim MyCrArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

                Dim myCrRow As MainDataSet.StockRow
                'Check whether the array collected the records/return Qty to the PO
                If MyCrArray.Length > 0 Then

                    Array.Reverse(MyCrArray)

                    For Each myCrRow In MyCrArray

                        Dim MyCrID As Integer = myCrRow.StockID
                        Dim POqty As Double = myCrRow.Quantity

                        Dim rtnID As Integer = myCrRow.RtnBSID

                        Dim mystkEditRow As MainDataSet.StockRow
                        Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
                        Array.Reverse(MyStkEditArray)

                        For Each mystkEditRow In MyStkEditArray

                            mystkEditRow.BeginEdit()
                            rtnJBSID = mystkEditRow.JournalBSID
                            mystkEditRow.StockBal = mystkEditRow.StockBal - POqty
                            mystkEditRow.EndEdit()
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                        Next

                        Dim frm As New MainMDI
                        frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
                        Dim MyNewStk As MainDataSet.StockRow
                        MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyCrID)
                        If MyNewStk Is Nothing Then
                        Else
                            MyNewStk.Delete() 'Delete the Record before posting
                        End If

                        frm.StockTableAdapter.Update(frm.MyDataSet)
                        frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

                    Next

                End If

                'ENDS

            End If

            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
            MyStkArray = Nothing
            MyStkArray = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID)

            Dim myRow As MainDataSet.StockRow
            qty = Qn
            For Each myRow In MyStkArray

                If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Or myRow.TransTypeID = 16 Then

                    'Get the return BSID of the PO affected
                    rtnJBSID = myRow.JournalBSID
                    Dim MainQty As Double = 0 'Reset the Main Qty 

                    If qty = 0 Then
                        Exit For
                    End If

                    If myRow.StockBal < myRow.Quantity Then

                        If myRow.StockBal + qty <= myRow.Quantity Then
                            myRow.BeginEdit()
                            MainQty = qty
                            myRow.StockBal = myRow.StockBal + qty
                            myRow.EndEdit()
                            qty = 0
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                            'Save the Main Record
                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            'Check whether the Items are dlivered before Posting
                            If Delivered = True Then

                                'call posting procedure
                                'Post the Stock In Hand Account(Dr Stock act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            Else 'Not Delivered

                                'call posting procedure
                                'Post the Stock in Transit Account(Dr Transit act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            End If


                        Else
                            myRow.BeginEdit()
                            MainQty = myRow.Quantity - myRow.StockBal
                            RemQty = qty + myRow.StockBal - myRow.Quantity
                            myRow.StockBal = myRow.Quantity
                            myRow.EndEdit()
                            qty = RemQty
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                            'Save the Main Record
                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            'Check whether the Items are dlivered before Posting
                            If Delivered = True Then

                                'call posting procedure
                                'Post the Stock In Hand Account(Dr Stock act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            Else 'Not Delivered

                                'call posting procedure
                                'Post the Stock in Transit Account(Dr Transit act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)
                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            End If

                        End If

                    End If

                End If

            Next

        Else 'Other Valuations

            'Reverse the array for the Average Cost Operation when doing Cr Memo
            Array.Reverse(MyStkArray)

            If iNew = False Then 'Editing Journal

                'BEGIN EDITING
                MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                Dim MyCrArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

                Dim myCrRow As MainDataSet.StockRow
                'Check whether the array collected the records/return Qty to the PO
                If MyCrArray.Length > 0 Then

                    Array.Reverse(MyCrArray)

                    For Each myCrRow In MyCrArray

                        Dim MyCrID As Integer = myCrRow.StockID
                        Dim POqty As Double = myCrRow.Quantity

                        Dim rtnID As Integer = myCrRow.RtnBSID

                        Dim mystkEditRow As MainDataSet.StockRow
                        Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "Or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
                        'Array.Reverse(MyStkEditArray)

                        For Each mystkEditRow In MyStkEditArray

                            mystkEditRow.BeginEdit()
                            rtnJBSID = mystkEditRow.JournalBSID
                            mystkEditRow.StockBal = mystkEditRow.StockBal - POqty
                            mystkEditRow.EndEdit()
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                        Next

                        Dim frm As New MainMDI
                        frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
                        Dim MyNewStk As MainDataSet.StockRow
                        MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyCrID)
                        If MyNewStk Is Nothing Then
                        Else
                            MyNewStk.Delete() 'Delete the Record before posting
                        End If

                        frm.StockTableAdapter.Update(frm.MyDataSet)
                        frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

                    Next

                End If

                'ENDS

            End If

            MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
            MyStkArray = Nothing
            MyStkArray = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID)
            Dim myRow As MainDataSet.StockRow
            qty = Qn
            For Each myRow In MyStkArray

                If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Or myRow.TransTypeID = 16 Then

                    'Get the return BSID of the PO affected
                    rtnJBSID = myRow.JournalBSID
                    Dim MainQty As Double = 0 'Reset the Main Qty 

                    If qty = 0 Then
                        Exit For
                    End If

                    If myRow.StockBal < myRow.Quantity Then

                        If myRow.StockBal + qty <= myRow.Quantity Then
                            myRow.BeginEdit()
                            MainQty = qty
                            myRow.StockBal = myRow.StockBal + qty
                            myRow.EndEdit()
                            qty = 0
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                            'Save the Main Record
                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            'Check whether the Items are dlivered before Posting
                            If Delivered = True Then

                                'call posting procedure
                                'Post the Stock In Hand Account(Dr Stock act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            Else 'Not Delivered

                                'call posting procedure
                                'Post the Stock in Transit Account(Dr Transit act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)
                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            End If

                        Else
                            myRow.BeginEdit()
                            RemQty = qty + myRow.StockBal - myRow.Quantity
                            MainQty = myRow.Quantity - myRow.StockBal
                            myRow.StockBal = myRow.Quantity
                            myRow.EndEdit()
                            qty = RemQty
                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                            'Save the Main Record
                            Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            'Check whether the Items are dlivered before Posting
                            If Delivered = True Then

                                'call posting procedure
                                'Post the Stock In Hand Account(Dr Stock act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            Else 'Not Delivered

                                'call posting procedure
                                'Post the Stock in Transit Account(Dr Transit act)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

                                'Post the COGS Account(Cr COGS act with BP)

                                MyExRate = 1.0
                                MyCurrID = 0

                                ItmCost = myRow.Rate * MainQty 'BP
                                MyExRate = myRow.ExchangeRate
                                MyCurrID = myRow.CurrencyID
                                Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

                            End If

                        End If

                    End If

                End If

            Next

        End If



        'DEBIT MEMO BEGINS HERE
                Case 12 'Debit Memo

        MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
        Dim MyStkArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & rtnJID)

        'Update the changes to the stock

        If myVal = 1 Then 'FIFO

            If iNew = True Then 'New Journal

                Dim myRow As MainDataSet.StockRow
                qty = Qn
                For Each myRow In MyStkArray

                    If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

                        rtnJBSID = myRow.JournalBSID
                        Dim MainQty As Double = 0 'Reset the Main Qty 

                        If qty = 0 Then
                            Exit For
                        End If

                        'Check which PO to Return goods from
                        If myRow.StockBal > 0 Then

                            If myRow.StockBal >= qty Then
                                myRow.BeginEdit()
                                MainQty = qty
                                myRow.StockBal = myRow.StockBal - qty
                                myRow.EndEdit()
                                qty = 0
                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                'Save the Main Record
                                Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            Else
                                myRow.BeginEdit()
                                MainQty = myRow.StockBal
                                RemQty = qty - myRow.StockBal
                                myRow.StockBal = 0
                                myRow.EndEdit()
                                qty = RemQty
                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                'Save the Main Record
                                Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            End If

                        End If

                    End If

                Next

            Else 'Editing Journal

                'BEGINS
                MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                Dim MyDrArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
                Dim myDrRow As MainDataSet.StockRow
                For Each myDrRow In MyDrArray
                    PrevQty += myDrRow.Quantity 'Get the previous Quantity
                Next

                'Check whether the array collected the records
                If MyDrArray.Length > 0 Then

                    Array.Reverse(MyDrArray)
                    curQty = PrevQty - Qn 'Current Quantity 
                    Dim remDrqty As Double = 0

                    For Each myDrRow In MyDrArray
                        Dim POqty As Double = curQty
                        Dim RemPOqty As Double = 0

                        If curQty = 0 Then
                            Exit For
                        End If

                        Dim rtnID As Integer = myDrRow.RtnBSID

                        Dim mystkEditRow As MainDataSet.StockRow
                        Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID)
                        Array.Reverse(MyStkEditArray)

                        If myDrRow.Quantity - curQty > 0 Then

                            myDrRow.BeginEdit()
                            myDrRow.Quantity -= curQty

                            'Stock Status
                            If Delivered = True Then
                                myDrRow.StockStatus = 1 'Stock in Hand
                            Else
                                myDrRow.StockStatus = 3 'Stock in Transit (Out)
                            End If

                            curQty = 0
                            myDrRow.EndEdit()

                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                        Else

                            myDrRow.BeginEdit()
                            remDrqty = curQty - myDrRow.Quantity
                            myDrRow.Quantity -= curQty

                            'Stock Status
                            If Delivered = True Then
                                myDrRow.StockStatus = 1 'Stock in Hand
                            Else
                                myDrRow.StockStatus = 3 'Stock in Transit (Out)
                            End If

                            curQty = remDrqty
                            myDrRow.EndEdit()

                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                        End If

                        For Each mystkEditRow In MyStkEditArray

                            If mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

                                If POqty = 0 Then
                                    Exit For
                                End If

                                If mystkEditRow.StockBal + POqty > 0 Then
                                    mystkEditRow.BeginEdit()
                                    rtnJBSID = mystkEditRow.JournalBSID
                                    mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
                                    mystkEditRow.EndEdit()
                                    POqty = 0
                                    MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                                Else

                                    mystkEditRow.BeginEdit()
                                    rtnJBSID = mystkEditRow.JournalBSID
                                    RemPOqty = POqty - mystkEditRow.StockBal
                                    mystkEditRow.StockBal = 0
                                    mystkEditRow.EndEdit()
                                    POqty = RemPOqty
                                    MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                End If

                            End If

                        Next

                    Next

                End If
                'ENDS

            End If


        ElseIf myVal = 2 Then 'LIFO
            'Reverse the array for the LIFO Operation when doing Dr Memo
            Array.Reverse(MyStkArray)

            If iNew = True Then 'New Journal

                Dim myRow As MainDataSet.StockRow
                qty = Qn
                For Each myRow In MyStkArray

                    If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

                        rtnJBSID = myRow.JournalBSID
                        Dim MainQty As Double = 0 'Reset the Main Qty 

                        If qty = 0 Then
                            Exit For
                        End If

                        'Check which PO to Return goods from
                        If myRow.StockBal > 0 Then

                            If myRow.StockBal >= qty Then
                                myRow.BeginEdit()
                                MainQty = qty
                                myRow.StockBal = myRow.StockBal - qty
                                myRow.EndEdit()
                                qty = 0
                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                'Save the Main Record
                                Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            Else
                                myRow.BeginEdit()
                                MainQty = myRow.StockBal()
                                RemQty = qty - myRow.StockBal
                                myRow.StockBal = 0
                                myRow.EndEdit()
                                qty = RemQty
                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                'Save the Main Record
                                Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

                            End If

                        End If

                    End If

                Next

            Else 'Editing

                'BEGINS
                MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                Dim MyDrArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
                Dim myDrRow As MainDataSet.StockRow
                For Each myDrRow In MyDrArray
                    PrevQty += myDrRow.Quantity 'Get the previous Quantity
                Next

                'Check whether the array collected the records
                If MyDrArray.Length > 0 Then
                    'Array.Reverse(MyInvArray)
                    curQty = PrevQty - Qn 'Current Quantity 
                    Dim remInvqty As Double = 0

                    For Each myDrRow In MyDrArray
                        Dim POqty As Double = curQty
                        Dim RemPOqty As Double = 0

                        If curQty = 0 Then
                            Exit For
                        End If

                        Dim rtnID As Integer = myDrRow.RtnBSID

                        Dim mystkEditRow As MainDataSet.StockRow
                        Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "And TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
                        'Array.Reverse(MyStkEditArray)

                        If myDrRow.Quantity - curQty > 0 Then

                            myDrRow.BeginEdit()
                            myDrRow.Quantity -= curQty

                            'Stock Status
                            If Delivered = True Then
                                myDrRow.StockStatus = 1 'Stock in Hand
                            Else
                                myDrRow.StockStatus = 3 'Stock in Transit (Out)
                            End If

                            curQty = 0
                            myDrRow.EndEdit()

                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                        Else

                            myDrRow.BeginEdit()
                            remInvqty = curQty - myDrRow.Quantity
                            myDrRow.Quantity -= curQty

                            'Stock Status
                            If Delivered = True Then
                                myDrRow.StockStatus = 1 'Stock in Hand
                            Else
                                myDrRow.StockStatus = 3 'Stock in Transit (Out)
                            End If

                            curQty = remInvqty
                            myDrRow.EndEdit()

                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                        End If

                        For Each mystkEditRow In MyStkEditArray

                            If mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then


                                If POqty = 0 Then
                                    Exit For
                                End If

                                If mystkEditRow.StockBal + POqty > 0 Then
                                    mystkEditRow.BeginEdit()
                                    rtnJBSID = mystkEditRow.JournalBSID
                                    mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
                                    mystkEditRow.EndEdit()
                                    POqty = 0
                                    MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                                Else

                                    mystkEditRow.BeginEdit()
                                    rtnJBSID = mystkEditRow.JournalBSID
                                    RemPOqty = POqty - mystkEditRow.StockBal
                                    mystkEditRow.StockBal = 0
                                    mystkEditRow.EndEdit()
                                    POqty = RemPOqty
                                    MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                End If

                            End If

                        Next

                    Next

                End If
                'ENDS

            End If

        Else 'Other Valuations

            'Reverse the array for the Average Cost Operation when doing Cr Memo
            Array.Reverse(MyStkArray)

            If iNew = True Then 'New Journal

                Dim myRow As MainDataSet.StockRow
                qty = Qn
                For Each myRow In MyStkArray

                    If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


                        rtnJBSID = myRow.JournalBSID
                        Dim MainQty As Double = 0 'Reset the Main Qty 

                        If qty = 0 Then
                            Exit For
                        End If

                        'Check which PO to Return goods from
                        If myRow.StockBal > 0 Then

                            If myRow.StockBal >= qty Then
                                myRow.BeginEdit()
                                MainQty = qty
                                myRow.StockBal = myRow.StockBal - qty
                                myRow.EndEdit()
                                qty = 0
                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                            Else
                                myRow.BeginEdit()
                                MainQty = myRow.StockBal
                                RemQty = qty - myRow.StockBal
                                myRow.StockBal = 0
                                myRow.EndEdit()
                                qty = RemQty
                                MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                            End If

                        End If

                    End If

                Next

            Else 'Editing Journal

                'BEGINS
                MainMDI.StockTableAdapter.Fill(MainMDI.MyDataSet.Stock)
                Dim MyDrArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
                Dim myDrRow As MainDataSet.StockRow
                For Each myDrRow In MyDrArray
                    PrevQty += myDrRow.Quantity 'Get the previous Quantity
                Next

                'Check whether the array collected the records
                If MyDrArray.Length > 0 Then
                    Array.Reverse(MyDrArray)
                    curQty = PrevQty - Qn 'Current Quantity 
                    Dim remDrqty As Double = 0

                    For Each myDrRow In MyDrArray
                        Dim POqty As Double = curQty
                        Dim RemPOqty As Double = 0

                        If curQty = 0 Then
                            Exit For
                        End If

                        Dim rtnID As Integer = myDrRow.RtnBSID

                        Dim mystkEditRow As MainDataSet.StockRow
                        Dim MyStkEditArray As Array = MainMDI.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID)
                        Array.Reverse(MyStkEditArray)

                        If myDrRow.Quantity - curQty > 0 Then

                            myDrRow.BeginEdit()
                            myDrRow.Quantity -= curQty

                            'Stock Status
                            If Delivered = True Then
                                myDrRow.StockStatus = 1 'Stock in Hand
                            Else
                                myDrRow.StockStatus = 3 'Stock in Transit (Out)
                            End If

                            curQty = 0
                            myDrRow.EndEdit()

                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                        Else

                            myDrRow.BeginEdit()
                            remDrqty = curQty - myDrRow.Quantity
                            myDrRow.Quantity -= curQty

                            'Stock Status
                            If Delivered = True Then
                                myDrRow.StockStatus = 1 'Stock in Hand
                            Else
                                myDrRow.StockStatus = 3 'Stock in Transit (Out)
                            End If

                            curQty = remDrqty
                            myDrRow.EndEdit()

                            MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                        End If

                        For Each mystkEditRow In MyStkEditArray

                            If mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then


                                If POqty = 0 Then
                                    Exit For
                                End If

                                If mystkEditRow.StockBal + POqty > 0 Then
                                    mystkEditRow.BeginEdit()
                                    rtnJBSID = mystkEditRow.JournalBSID
                                    mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
                                    mystkEditRow.EndEdit()
                                    POqty = 0
                                    MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)
                                Else

                                    mystkEditRow.BeginEdit()
                                    rtnJBSID = mystkEditRow.JournalBSID
                                    RemPOqty = POqty - mystkEditRow.StockBal
                                    mystkEditRow.StockBal = 0
                                    mystkEditRow.EndEdit()
                                    POqty = RemPOqty
                                    MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

                                End If

                            End If

                        Next

                    Next

                End If
                'ENDS

            End If

        End If

            End Select

        End If

    End Sub


    ' ''' <summary>
    ' ''' Saves ActPosting record, given parameters
    ' ''' </summary>
    ' ''' <param name="isNew"></param>
    ' ''' <param name="JID"></param>
    ' ''' <param name="desc"></param>
    ' ''' <param name="jBSID"></param>
    ' ''' <param name="jPLID"></param>
    ' ''' <param name="jNo"></param>
    ' ''' <param name="dated"></param>
    ' ''' <param name="TTypeID"></param>
    ' ''' <param name="actID"></param>
    ' ''' <param name="DrCrID"></param>
    ' ''' <param name="amt"></param>
    ' ''' <param name="posted"></param>
    ' ''' <param name="closed"></param>
    ' ''' <param name="nameID"></param>
    ' ''' <param name="tblID"></param>
    ' ''' <param name="tblName"></param>
    ' ''' <param name="staffID"></param>
    ' ''' <param name="reconciled"></param>
    ' ''' <remarks></remarks>
    'Public Sub SaveActPosting(ByVal isNew As Boolean, _
    '                       ByVal JID As Integer, _
    '                       ByVal desc As String, _
    '                       ByVal jBSID As Integer, _
    '                       ByVal jPLID As Integer, _
    '                       ByVal jNo As String, _
    '                       ByVal dated As Date, _
    '                       ByVal TTypeID As Integer, _
    '                       ByVal actID As Integer, _
    '                       ByVal DrCrID As Integer, _
    '                       ByVal amt As Double, _
    '                       ByVal posted As Boolean, _
    '                       ByVal closed As Boolean, _
    '                       ByVal nameID As Integer, _
    '                       ByVal tblID As Integer, _
    '                       ByVal tblName As String, _
    '                       ByVal staffID As Integer, _
    '                       ByVal reconciled As Boolean)

    '    Dim frm As New MainMDI
    '    Dim actRow As MainDataSet.ActPostingRow
    '    actRow = frm.MyDataSet.ActPosting.NewActPostingRow

    '    With actRow

    '        .JournalID = JID
    '        .Description = desc
    '        .JournalBSID = jBSID
    '        .JournalPLID = jPLID
    '        .JournalNo = jNo
    '        .Dated = dated
    '        .TransTypeID = TTypeID
    '        .AccountID = actID 'Cost of Goods Sold
    '        .DrCrID = DrCrID 'Debit/Credit
    '        .Amount = amt
    '        .Posted = posted
    '        .ClosedFY = closed
    '        .NameID = nameID '""
    '        .TableID = tblID '""
    '        .TableName = tblName
    '        .StaffID = staffID
    '        .Reconciled = reconciled
    '        .Active = 1

    '        .CompanyID = MyCompanyID
    '        .LastUpdated = Date.Now()

    '    End With

    '    frm.MyDataSet.ActPosting.AddActPostingRow(actRow)
    '    frm.ActPostingTableAdapter.Update(frm.MyDataSet)

    'End Sub

    ' ''' <summary>
    ' ''' Saves the Journal record, given the parameters
    ' ''' </summary>
    ' ''' <param name="isNew"></param>
    ' ''' <param name="myID"></param>
    ' ''' <param name="dtd"></param>
    ' ''' <param name="jNo"></param>
    ' ''' <param name="PONo"></param>
    ' ''' <param name="chqNo"></param>
    ' ''' <param name="ttpID"></param>
    ' ''' <param name="actID"></param>
    ' ''' <param name="undepGp"></param>
    ' ''' <param name="depTo"></param>
    ' ''' <param name="depToID"></param>
    ' ''' <param name="DrCrID"></param>
    ' ''' <param name="tAmt"></param>
    ' ''' <param name="suppID"></param>
    ' ''' <param name="custID"></param>
    ' ''' <param name="tenID"></param>
    ' ''' <param name="lldID"></param>
    ' ''' <param name="amtpd"></param>
    ' ''' <param name="bal"></param>
    ' ''' <param name="amtdue"></param>
    ' ''' <param name="credits"></param>
    ' ''' <param name="pymt"></param>
    ' ''' <param name="nameID"></param>
    ' ''' <param name="tblID"></param>
    ' ''' <param name="tblName"></param>
    ' ''' <param name="clsID"></param>
    ' ''' <param name="pymthID"></param>
    ' ''' <param name="address"></param>
    ' ''' <param name="memo"></param>
    ' ''' <param name="cusMsg"></param>
    ' ''' <param name="billRcd"></param>
    ' ''' <param name="billed"></param>
    ' ''' <param name="credit"></param>
    ' ''' <param name="incVAT"></param>
    ' ''' <param name="toPrint"></param>
    ' ''' <param name="unDep"></param>
    ' ''' <param name="delvd"></param>
    ' ''' <param name="paid"></param>
    ' ''' <param name="void"></param>
    ' ''' <param name="reconciled"></param>
    ' ''' <param name="opening"></param>
    ' ''' <param name="lastUpdated"></param>
    ' ''' <remarks></remarks>
    'Public Sub SaveJournal(ByVal isNew As Boolean, _
    '                        ByVal myID As Integer, _
    '                        ByVal dtd As Date, _
    '                        ByVal jNo As String, _
    '                        ByVal PONo As String, _
    '                        ByVal chqNo As String, _
    '                        ByVal ttpID As Integer, _
    '                        ByVal actID As Integer, _
    '                        ByVal undepGp As Boolean, _
    '                        ByVal depTo As Boolean, _
    '                        ByVal depToID As Integer, _
    '                        ByVal DrCrID As Integer, _
    '                        ByVal tAmt As Double, _
    '                        ByVal suppID As Integer, _
    '                        ByVal custID As Integer, _
    '                        ByVal tenID As Integer, _
    '                        ByVal lldID As Integer, _
    '                        ByVal amtpd As Double, _
    '                        ByVal bal As Double, _
    '                        ByVal amtdue As Double, _
    '                        ByVal credits As Double, _
    '                        ByVal pymt As Double, _
    '                        ByVal nameID As Integer, _
    '                        ByVal tblID As Integer, _
    '                        ByVal tblName As String, _
    '                        ByVal clsID As Integer, _
    '                        ByVal pymthID As Integer, _
    '                        ByVal address As String, _
    '                        ByVal memo As String, _
    '                        ByVal cusMsg As String, _
    '                        ByVal billRcd As Boolean, _
    '                        ByVal billed As Boolean, _
    '                        ByVal credit As Boolean, _
    '                        ByVal incVAT As Boolean, _
    '                        ByVal toPrint As Boolean, _
    '                        ByVal unDep As Boolean, _
    '                        ByVal delvd As Boolean, _
    '                        ByVal paid As Boolean, _
    '                        ByVal void As Boolean, _
    '                        ByVal reconciled As Boolean, _
    '                        ByVal opening As Boolean, _
    '                        ByVal lastUpdated As Date)

    '    Dim journalRow As MainDataSet.JournalRow

    '    If isNew = True Then
    '        journalRow = JournalDialog.MyDataSet.Journal.NewJournalRow
    '    Else
    '        journalRow = JournalDialog.MyDataSet.Journal.FindByJournalID(myID)
    '        journalRow.BeginEdit()
    '    End If

    '    With journalRow

    '        .Dated = dtd
    '        .JournalNo = jNo
    '        .PONo = PONo
    '        .ChequeNo = chqNo
    '        .TransTypeID = ttpID
    '        .AccountID = actID
    '        .Undeposited = undepGp
    '        .DepositedTo = depTo
    '        .ActDepositedTo = depToID
    '        .DrCrID = DrCrID
    '        .TotalAmt = tAmt
    '        .ProviderID = suppID
    '        .CustomerID = custID
    '        .TenantID = tenID
    '        .LandLordID = lldID
    '        .AmountPaid = amtpd
    '        .Balance = bal
    '        .AmtDue = amtdue
    '        .Credits = credits
    '        .Payment = pymt
    '        .NameID = nameID
    '        .TableID = tblID
    '        .TableName = tblName
    '        .ClassID = clsID
    '        .PymtMethodID = pymthID
    '        .Address = address
    '        .Memo = memo
    '        .CustMsg = cusMsg
    '        .BillRecd = billRcd
    '        .Billed = billed
    '        .Credit = credit
    '        .InclVAT = incVAT
    '        .ToBePrinted = toPrint
    '        .Undeposited = unDep
    '        .Delivered = delvd
    '        .Paid = paid
    '        .Void = void
    '        .Reconciled = reconciled
    '        .Opening = opening

    '        .CompanyID = MyCompanyID
    '        .LastUpdated = Date.Now()

    '    End With

    '    If isNew = True Then
    '        JournalDialog.MyDataSet.Journal.AddJournalRow(journalRow)
    '    Else
    '        journalRow.EndEdit()
    '    End If

    '    JournalDialog.JournalTableAdapter.Update(JournalDialog.MyDataSet)

    'End Sub

    ' ''' <summary>
    ' ''' Saves the JournalPL record, given the parameters
    ' ''' </summary>
    ' ''' <param name="isNew"></param>
    ' ''' <param name="myID"></param>
    ' ''' <param name="jID"></param>
    ' ''' <param name="desc"></param>
    ' ''' <param name="amt"></param>
    ' ''' <param name="taxAmt"></param>
    ' ''' <param name="actID"></param>
    ' ''' <param name="DrCrID"></param>
    ' ''' <param name="reconciled"></param>
    ' ''' <remarks></remarks>
    'Public Sub SaveJournalPL(ByVal isNew As Boolean, _
    '                          ByVal myID As Integer, _
    '                          ByVal jID As Integer, _
    '                          ByVal desc As String, _
    '                          ByVal amt As Double, _
    '                          ByVal taxID As Double, _
    '                          ByVal taxAmt As Double, _
    '                          ByVal actID As Integer, _
    '                          ByVal DrCrID As Integer, _
    '                          ByVal reconciled As Boolean)

    '    Dim jPLRow As MainDataSet.JournalPLRow

    '    If isNew = True Then
    '        jPLRow = JournalDialog.MyDataSet.JournalPL.NewJournalPLRow
    '    Else
    '        jPLRow = JournalDialog.MyDataSet.JournalPL.FindByJournalPLID(myID)
    '        jPLRow.BeginEdit()
    '    End If

    '    With jPLRow

    '        .JournalID = jID
    '        .Description = desc
    '        .Amount = amt
    '        .TaxID = taxID
    '        .TaxAmt = taxAmt
    '        .AccountID = actID
    '        .DrCrID = DrCrID
    '        .Reconciled = reconciled

    '        .LastUpdated = Date.Now()

    '    End With

    '    If isNew = True Then
    '        JournalDialog.MyDataSet.JournalPL.AddJournalPLRow(jPLRow)
    '    Else
    '        jPLRow.EndEdit()
    '    End If

    '    JournalDialog.JournalPLTableAdapter.Update(JournalDialog.MyDataSet)

    'End Sub

    ' ''' <summary>
    ' ''' Saves the JournalBS record, given the parameters
    ' ''' </summary>
    ' ''' <param name="isNew"></param>
    ' ''' <param name="myID"></param>
    ' ''' <param name="jID"></param>
    ' ''' <param name="itemID"></param>
    ' ''' <param name="desc"></param>
    ' ''' <param name="quan"></param>
    ' ''' <param name="rate"></param>
    ' ''' <param name="amt"></param>
    ' ''' <param name="taxID"></param>
    ' ''' <param name="taxAmt"></param>
    ' ''' <param name="actID"></param>
    ' ''' <param name="DrCrID"></param>
    ' ''' <param name="reconciled"></param>
    ' ''' <param name="lastUpdated"></param>
    ' ''' <remarks></remarks>
    'Public Sub SaveJournalBS(ByVal isNew As Boolean, _
    '                          ByVal myID As Integer, _
    '                          ByVal jID As Integer, _
    '                          ByVal itemID As Integer, _
    '                          ByVal desc As Integer, _
    '                          ByVal quan As Integer, _
    '                          ByVal rate As Integer, _
    '                          ByVal amt As Integer, _
    '                          ByVal taxID As Integer, _
    '                          ByVal taxAmt As Integer, _
    '                          ByVal actID As Integer, _
    '                          ByVal DrCrID As Integer, _
    '                          ByVal reconciled As Integer, _
    '                          ByVal lastUpdated As Integer)

    '    Dim jBSRow As MainDataSet.JournalBSRow

    '    If isNew = True Then
    '        jBSRow = JournalDialog.MyDataSet.JournalBS.NewJournalBSRow
    '    Else
    '        jBSRow = JournalDialog.MyDataSet.JournalBS.FindByJournalBSID(myID)
    '        jBSRow.BeginEdit()
    '    End If

    '    With jBSRow

    '        .JournalID = jID
    '        .ItemID = itemID
    '        .Description = desc
    '        .Quan = quan
    '        .Rate = rate
    '        .Amount = amt
    '        .TaxID = taxID
    '        .TaxAmt = taxAmt
    '        .AccountID = actID
    '        .DrCrID = DrCrID
    '        .Reconciled = reconciled
    '        .LastUpdated = Date.Now()

    '    End With

    '    If isNew = True Then
    '        JournalDialog.MyDataSet.JournalBS.AddJournalBSRow(jBSRow)
    '    Else
    '        jBSRow.EndEdit()
    '    End If

    '    JournalDialog.JournalBSTableAdapter.Update(JournalDialog.MyDataSet)

    'End Sub



    'Public Sub ItemsValuation(ByVal ItmID As Integer, _
    '                        ByVal Qn As Double, _
    '                        ByVal Rt As Double, _
    '                        ByVal ttp As Integer, _
    '                        ByVal iNew As Boolean, _
    '                        ByVal acPBSID As Integer, _
    '                        ByVal dtd As Date, _
    '                        ByVal JID As Integer, _
    '                        ByVal rtnJID As Integer, _
    '                        ByVal rtnBSID As Integer, _
    '                        ByVal preVal As Double, _
    '                        ByVal Description As String)

    '    Dim IncomeAc As Integer
    '    Dim COGSAc As Integer
    '    Dim ItmCost As Double
    '    Dim StockAc As Integer
    '    Dim StockTransitAc As Integer = 6 'Reserved Account

    '    Dim AssetAc As Integer = 0
    '    Dim AssetCost As Double = 0.0

    '    Dim MyExRate As Double = 1.0
    '    Dim MyCurrID As Integer = 0

    '    'JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '    JournalDialog.ItemsTableAdapter.Fill(JournalDialog.MyDataSet.Items)

    '    'get the Valuation Method set for this item
    '    Dim myVal As Integer
    '    Dim myItmType As Integer = 0

    '    If ttp = 16 Then
    '        myVal = rtnOBValID
    '        myItmType = 2
    '        Delivered = True
    '    Else

    '        Dim valRow As MainDataSet.ItemsRow
    '        valRow = JournalDialog.MyDataSet.Items.FindByItemID(ItmID)
    '        myItmType = valRow.ItemTypeID

    '        If myItmType = 3 Then 'Asset
    '            AssetAc = valRow.AssetAcID
    '            AssetCost = valRow.Cost
    '        End If

    '        'Stock Accounts
    '        StockAc = valRow.StockInHandID
    '        StockTransitAc = valRow.StockInTransID

    '        myVal = valRow.ValuationID '1 = FIFO; 2 = LIFO; 3 = Av; 4 = WtAv; 5 = Valuation

    '        IncomeAc = valRow.IncAcID
    '        COGSAc = valRow.COGSAcID
    '        'StockAc = valRow.AssetAcID

    '    End If

    '    Dim qty As Double = 0
    '    Dim rat As Double = 0
    '    Dim ttyp As Integer = 0
    '    Dim inQty As Integer = 0
    '    Dim outQty As Integer = 0
    '    Dim rtnJBSID As Integer = 0

    '    Dim FIFOBal As Double = 0.0
    '    Dim LIFOBal As Double = 0.0
    '    Dim Bal As Double = 0.0

    '    Dim inStr As String = ""
    '    Dim outStr As String = ""
    '    Dim iCount As Integer = 0
    '    Dim oCount As Integer = 0
    '    'Dim inArray()
    '    'Dim outArray()

    '    Dim RemQty As Integer = 0
    '    Dim oldQty As Integer = 0
    '    Dim oldRemQty As Integer = 0
    '    Dim NewBal As Integer = 0
    '    Dim PrevQty As Double = 0.0
    '    Dim curQty As Double = 0.0


    '    If myItmType = 2 Then

    '        Select Case ttp

    '            'INVOICE AND CASH SALES
    '            Case 1, 8

    '                JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                Dim MyStkArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & "And StockBal > 0") '& " And TransTypeID = 16 Or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14 ")

    '                If myVal = 1 Then 'FIFO

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs
    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

    '                                rtnJBSID = myRow.JournalBSID
    '                                ' Dim myTable As String = myRow.Table.ToString()
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)
    '                                            ItmCost = myRow.Rate * MainQty 'BP

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)
    '                                            ItmCost = myRow.Rate * MainQty 'BP

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    Else

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)


    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing Journal

    '                        'BEGINS
    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)

    '                        Dim MyInvArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                        Dim myInvRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyInvArray.Length > 0 Then

    '                            Array.Reverse(MyInvArray) 'Reverse the array
    '                            For Each myInvRow In MyInvArray

    '                                Dim MyInvID As Integer = myInvRow.StockID
    '                                Dim POqty As Double = myInvRow.Quantity
    '                                Dim rtnID As Integer = myInvRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)

    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)
    '                                Array.Reverse(MyStkEditArray) 'Reverse the array
    '                                'Return Invoice/Cash Sales quantity back to the affected PO
    '                                For Each mystkEditRow In MyStkEditArray
    '                                    If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

    '                                        mystkEditRow.BeginEdit()
    '                                        rtnJBSID = mystkEditRow.JournalBSID
    '                                        mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                        mystkEditRow.EndEdit()
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                    End If

    '                                Next


    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        Else

    '                        End If

    '                        'Post New BS row 

    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                        MyStkArray = Nothing
    '                        MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)
    '                        Dim myRow As MainDataSet.StockRow

    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray
    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    Else

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)
    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    End If

    '                                End If

    '                            End If

    '                        Next
    '                        'ENDS

    '                    End If


    '                ElseIf myVal = 2 Then 'LIFO
    '                    'Reverse the array for the LIFO Operation (Last In First Out)
    '                    Array.Reverse(MyStkArray)

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

    '                                rtnJBSID = myRow.JournalBSID

    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        RemQty = qty - myRow.StockBal
    '                                        MainQty = myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing

    '                        'BEGINS
    '                        Dim MyInvArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

    '                        Dim myInvRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyInvArray.Length > 0 Then

    '                            'Array.Reverse(MyInvArray) 'Reverse the array
    '                            For Each myInvRow In MyInvArray

    '                                Dim MyInvID As Integer = myInvRow.StockID
    '                                Dim POqty As Double = myInvRow.Quantity
    '                                Dim rtnID As Integer = myInvRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)

    '                                'Array.Reverse(MyStkEditArray) 'Reverse the array
    '                                'Return Invoice/Cash Sales quantity back to the affected PO
    '                                For Each mystkEditRow In MyStkEditArray

    '                                    If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

    '                                        mystkEditRow.BeginEdit()
    '                                        rtnJBSID = mystkEditRow.JournalBSID
    '                                        mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                        mystkEditRow.EndEdit()
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    End If

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        Else

    '                        End If


    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                        MyStkArray = Nothing
    '                        MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    Else

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)


    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    End If
    '                    'ENDS


    '                Else 'Other Valuations

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0

    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        RemQty = qty - myRow.StockBal
    '                                        MainQty = myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty

    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing Journal

    '                        'BEGINS
    '                        Dim MyInvArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                        Dim myInvRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyInvArray.Length > 0 Then

    '                            Array.Reverse(MyInvArray) 'Reverse the array
    '                            For Each myInvRow In MyInvArray

    '                                Dim MyInvID As Integer = myInvRow.StockID
    '                                Dim POqty As Double = myInvRow.Quantity
    '                                Dim rtnID As Integer = myInvRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)

    '                                Array.Reverse(MyStkEditArray) 'Reverse the array
    '                                'Return Invoice/Cash Sales quantity back to the affected PO
    '                                For Each mystkEditRow In MyStkEditArray

    '                                    If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

    '                                        mystkEditRow.BeginEdit()
    '                                        rtnJBSID = mystkEditRow.JournalBSID
    '                                        mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                        mystkEditRow.EndEdit()
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                    End If

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        Else

    '                        End If

    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                        MyStkArray = Nothing
    '                        MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    Else

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)


    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        If Delivered = True Then

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock Account(Cr Stock act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        Else

    '                                            'call posting procedure
    '                                            'Post the COGS Account(Dr COGS act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                            'Post the Stock in Transit Account(Cr Stock in Transit act)

    '                                            MyExRate = 1.0
    '                                            MyCurrID = 0

    '                                            ItmCost = myRow.Rate * MainQty 'BP
    '                                            MyExRate = myRow.ExchangeRate
    '                                            MyCurrID = myRow.CurrencyID
    '                                            Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                        End If

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    End If
    '                    'ENDS

    '                End If
    '                'END OF NVOICE & CASH SALES


    '                'PO, CASH PURCHASE & OPENING BALANCE
    '            Case 2, 6, 14, 16

    '                If iNew = True Then

    '                    Bal = Qn
    '                    Dim myRow As MainDataSet.StockRow
    '                    myRow = JournalDialog.MyDataSet.Stock.NewStockRow
    '                    With myRow

    '                        .JournalID = JID
    '                        .JournalBSID = acPBSID
    '                        .RtnBSID = rtnJBSID
    '                        .ItemID = ItmID
    '                        .TransTypeID = ttp
    '                        .ValuationMethodID = myVal
    '                        .Quantity = Qn
    '                        .Rate = Rt
    '                        .Dated = dtd
    '                        .StockBal = Bal

    '                        'Stock Status
    '                        If Delivered = True Then
    '                            .StockStatus = 1 'Stock in Hand
    '                        Else
    '                            .StockStatus = 2 'Stock in Transit (In)
    '                        End If

    '                        .ExchangeRate = ExRate
    '                        .CurrencyID = FCurrencyID
    '                        .LastUpdated = Date.Now()

    '                    End With

    '                    JournalDialog.MyDataSet.Stock.AddStockRow(myRow)
    '                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                Else

    '                    Dim MyStkArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And TransTypeID =" & ttp & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                    Dim myRow As MainDataSet.StockRow
    '                    For Each myRow In MyStkArray

    '                        myRow.BeginEdit()
    '                        myRow.StockBal += myRow.Quantity - Qn
    '                        myRow.Quantity = Qn

    '                        'Stock Status
    '                        If Delivered = True Then
    '                            myRow.StockStatus = 1 'Stock in Hand
    '                        Else
    '                            myRow.StockStatus = 2 'Stock in Transit (In)
    '                        End If

    '                        myRow.EndEdit()

    '                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                    Next
    '                End If


    '                'CREDIT MEMO
    '            Case 11 'Credit Memo

    '                JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                Dim MyStkArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)

    '                'Update the changes to the stock
    '                If myVal = 1 Then 'FIFO
    '                    'Reverse the array for the FIFO Operation when doing Cr Memo
    '                    Array.Reverse(MyStkArray)

    '                    If iNew = False Then 'Editing Journal

    '                        'BEGINS
    '                        Dim MyCrArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

    '                        Dim myCrRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyCrArray.Length > 0 Then

    '                            Array.Reverse(MyCrArray)

    '                            For Each myCrRow In MyCrArray

    '                                Dim MyCrID As Integer = myCrRow.StockID
    '                                Dim POqty As Double = myCrRow.Quantity

    '                                Dim rtnID As Integer = myCrRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "Or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
    '                                'Array.Reverse(MyStkEditArray)

    '                                For Each mystkEditRow In MyStkEditArray

    '                                    mystkEditRow.BeginEdit()
    '                                    rtnJBSID = mystkEditRow.JournalBSID
    '                                    mystkEditRow.StockBal = mystkEditRow.StockBal - POqty
    '                                    mystkEditRow.EndEdit()
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyCrID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        End If

    '                        'ENDS

    '                    End If


    '                    'Update stock


    '                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                    MyStkArray = Nothing
    '                    MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)

    '                    Dim myRow As MainDataSet.StockRow
    '                    qty = Qn
    '                    For Each myRow In MyStkArray
    '                        If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Or myRow.TransTypeID = 16 Then

    '                            Dim myTable As String = myRow.Table.ToString()
    '                            'Get the return BSID of the PO affected
    '                            rtnJBSID = myRow.JournalBSID
    '                            Dim MainQty As Double = 0 'Reset the Main Qty 

    '                            If qty = 0 Then
    '                                Exit For
    '                            End If

    '                            If myRow.StockBal < myRow.Quantity Then

    '                                If myRow.StockBal + qty <= myRow.Quantity Then
    '                                    myRow.BeginEdit()
    '                                    MainQty = qty
    '                                    myRow.StockBal = myRow.StockBal + qty
    '                                    myRow.EndEdit()
    '                                    qty = 0
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                    'Save the Main Record
    '                                    Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    'Check whether the Items are dlivered before Posting
    '                                    If Delivered = True Then

    '                                        'call posting procedure
    '                                        'Post the Stock In Hand Account(Dr Stock act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)


    '                                        ''Post the Stock in Transit Account(Cr Transit act)
    '                                        'ItmCost = myRow.Rate * MainQty 'BP
    '                                        'Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 2, ItmCost)

    '                                    Else 'Not Delivered

    '                                        'call posting procedure
    '                                        'Post the Stock in Transit Account(Dr Transit act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                Else
    '                                    myRow.BeginEdit()
    '                                    RemQty = qty + myRow.StockBal - myRow.Quantity
    '                                    MainQty = myRow.Quantity - myRow.StockBal
    '                                    myRow.StockBal = myRow.Quantity
    '                                    myRow.EndEdit()
    '                                    qty = RemQty
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    'Save the Main Record
    '                                    Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    'Check whether the Items are dlivered before Posting
    '                                    If Delivered = True Then

    '                                        'call posting procedure
    '                                        'Post the Stock In Hand Account(Dr Stock act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else 'Not Delivered

    '                                        'call posting procedure
    '                                        'Post the Stock in Transit Account(Dr Transit act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        End If

    '                    Next


    '                ElseIf myVal = 2 Then 'LIFO

    '                    If iNew = False Then 'Editing

    '                        'BEGINS
    '                        Dim MyCrArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

    '                        Dim myCrRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyCrArray.Length > 0 Then

    '                            Array.Reverse(MyCrArray)

    '                            For Each myCrRow In MyCrArray

    '                                Dim MyCrID As Integer = myCrRow.StockID
    '                                Dim POqty As Double = myCrRow.Quantity

    '                                Dim rtnID As Integer = myCrRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
    '                                Array.Reverse(MyStkEditArray)

    '                                For Each mystkEditRow In MyStkEditArray

    '                                    mystkEditRow.BeginEdit()
    '                                    rtnJBSID = mystkEditRow.JournalBSID
    '                                    mystkEditRow.StockBal = mystkEditRow.StockBal - POqty
    '                                    mystkEditRow.EndEdit()
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyCrID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        End If

    '                        'ENDS

    '                    End If

    '                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                    MyStkArray = Nothing
    '                    MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)

    '                    Dim myRow As MainDataSet.StockRow
    '                    qty = Qn
    '                    For Each myRow In MyStkArray

    '                        If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Or myRow.TransTypeID = 16 Then

    '                            'Get the return BSID of the PO affected
    '                            rtnJBSID = myRow.JournalBSID
    '                            Dim MainQty As Double = 0 'Reset the Main Qty 

    '                            If qty = 0 Then
    '                                Exit For
    '                            End If

    '                            If myRow.StockBal < myRow.Quantity Then

    '                                If myRow.StockBal + qty <= myRow.Quantity Then
    '                                    myRow.BeginEdit()
    '                                    MainQty = qty
    '                                    myRow.StockBal = myRow.StockBal + qty
    '                                    myRow.EndEdit()
    '                                    qty = 0
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    'Save the Main Record
    '                                    Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    'Check whether the Items are dlivered before Posting
    '                                    If Delivered = True Then

    '                                        'call posting procedure
    '                                        'Post the Stock In Hand Account(Dr Stock act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else 'Not Delivered

    '                                        'call posting procedure
    '                                        'Post the Stock in Transit Account(Dr Transit act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If


    '                                Else
    '                                    myRow.BeginEdit()
    '                                    MainQty = myRow.Quantity - myRow.StockBal
    '                                    RemQty = qty + myRow.StockBal - myRow.Quantity
    '                                    myRow.StockBal = myRow.Quantity
    '                                    myRow.EndEdit()
    '                                    qty = RemQty
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    'Save the Main Record
    '                                    Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    'Check whether the Items are dlivered before Posting
    '                                    If Delivered = True Then

    '                                        'call posting procedure
    '                                        'Post the Stock In Hand Account(Dr Stock act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else 'Not Delivered

    '                                        'call posting procedure
    '                                        'Post the Stock in Transit Account(Dr Transit act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        End If

    '                    Next

    '                Else 'Other Valuations

    '                    'Reverse the array for the Average Cost Operation when doing Cr Memo
    '                    Array.Reverse(MyStkArray)

    '                    If iNew = False Then 'Editing Journal

    '                        'BEGIN EDITING
    '                        Dim MyCrArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

    '                        Dim myCrRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyCrArray.Length > 0 Then

    '                            Array.Reverse(MyCrArray)

    '                            For Each myCrRow In MyCrArray

    '                                Dim MyCrID As Integer = myCrRow.StockID
    '                                Dim POqty As Double = myCrRow.Quantity

    '                                Dim rtnID As Integer = myCrRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "Or TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
    '                                'Array.Reverse(MyStkEditArray)

    '                                For Each mystkEditRow In MyStkEditArray

    '                                    mystkEditRow.BeginEdit()
    '                                    rtnJBSID = mystkEditRow.JournalBSID
    '                                    mystkEditRow.StockBal = mystkEditRow.StockBal - POqty
    '                                    mystkEditRow.EndEdit()
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyCrID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        End If

    '                        'ENDS

    '                    End If

    '                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                    MyStkArray = Nothing
    '                    MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)
    '                    Dim myRow As MainDataSet.StockRow
    '                    qty = Qn
    '                    For Each myRow In MyStkArray

    '                        If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Or myRow.TransTypeID = 16 Then

    '                            'Get the return BSID of the PO affected
    '                            rtnJBSID = myRow.JournalBSID
    '                            Dim MainQty As Double = 0 'Reset the Main Qty 

    '                            If qty = 0 Then
    '                                Exit For
    '                            End If

    '                            If myRow.StockBal < myRow.Quantity Then

    '                                If myRow.StockBal + qty <= myRow.Quantity Then
    '                                    myRow.BeginEdit()
    '                                    MainQty = qty
    '                                    myRow.StockBal = myRow.StockBal + qty
    '                                    myRow.EndEdit()
    '                                    qty = 0
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    'Save the Main Record
    '                                    Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    'Check whether the Items are dlivered before Posting
    '                                    If Delivered = True Then

    '                                        'call posting procedure
    '                                        'Post the Stock In Hand Account(Dr Stock act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else 'Not Delivered

    '                                        'call posting procedure
    '                                        'Post the Stock in Transit Account(Dr Transit act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                Else
    '                                    myRow.BeginEdit()
    '                                    RemQty = qty + myRow.StockBal - myRow.Quantity
    '                                    MainQty = myRow.Quantity - myRow.StockBal
    '                                    myRow.StockBal = myRow.Quantity
    '                                    myRow.EndEdit()
    '                                    qty = RemQty
    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    'Save the Main Record
    '                                    Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    'Check whether the Items are dlivered before Posting
    '                                    If Delivered = True Then

    '                                        'call posting procedure
    '                                        'Post the Stock In Hand Account(Dr Stock act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else 'Not Delivered

    '                                        'call posting procedure
    '                                        'Post the Stock in Transit Account(Dr Transit act)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockTransitAc, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the COGS Account(Cr COGS act with BP)

    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, COGSAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        End If

    '                    Next

    '                End If



    '                'DEBIT MEMO BEGINS HERE
    '            Case 12 'Debit Memo

    '                JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                Dim MyStkArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & rtnJID)

    '                'Update the changes to the stock

    '                If myVal = 1 Then 'FIFO

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn
    '                        For Each myRow In MyStkArray

    '                            If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0 'Reset the Main Qty 

    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                'Check which PO to Return goods from
    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing Journal

    '                        'BEGINS
    '                        Dim MyDrArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                        Dim myDrRow As MainDataSet.StockRow
    '                        For Each myDrRow In MyDrArray
    '                            PrevQty += myDrRow.Quantity 'Get the previous Quantity
    '                        Next

    '                        'Check whether the array collected the records
    '                        If MyDrArray.Length > 0 Then

    '                            Array.Reverse(MyDrArray)
    '                            curQty = PrevQty - Qn 'Current Quantity 
    '                            Dim remDrqty As Double = 0

    '                            For Each myDrRow In MyDrArray
    '                                Dim POqty As Double = curQty
    '                                Dim RemPOqty As Double = 0

    '                                If curQty = 0 Then
    '                                    Exit For
    '                                End If

    '                                Dim rtnID As Integer = myDrRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID)
    '                                Array.Reverse(MyStkEditArray)

    '                                If myDrRow.Quantity - curQty > 0 Then

    '                                    myDrRow.BeginEdit()
    '                                    myDrRow.Quantity -= curQty

    '                                    'Stock Status
    '                                    If Delivered = True Then
    '                                        myDrRow.StockStatus = 1 'Stock in Hand
    '                                    Else
    '                                        myDrRow.StockStatus = 3 'Stock in Transit (Out)
    '                                    End If

    '                                    curQty = 0
    '                                    myDrRow.EndEdit()

    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                Else

    '                                    myDrRow.BeginEdit()
    '                                    remDrqty = curQty - myDrRow.Quantity
    '                                    myDrRow.Quantity -= curQty

    '                                    'Stock Status
    '                                    If Delivered = True Then
    '                                        myDrRow.StockStatus = 1 'Stock in Hand
    '                                    Else
    '                                        myDrRow.StockStatus = 3 'Stock in Transit (Out)
    '                                    End If

    '                                    curQty = remDrqty
    '                                    myDrRow.EndEdit()

    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                End If

    '                                For Each mystkEditRow In MyStkEditArray

    '                                    If mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

    '                                        If POqty = 0 Then
    '                                            Exit For
    '                                        End If

    '                                        If mystkEditRow.StockBal + POqty > 0 Then
    '                                            mystkEditRow.BeginEdit()
    '                                            rtnJBSID = mystkEditRow.JournalBSID
    '                                            mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                            mystkEditRow.EndEdit()
    '                                            POqty = 0
    '                                            JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                        Else

    '                                            mystkEditRow.BeginEdit()
    '                                            rtnJBSID = mystkEditRow.JournalBSID
    '                                            RemPOqty = POqty - mystkEditRow.StockBal
    '                                            mystkEditRow.StockBal = 0
    '                                            mystkEditRow.EndEdit()
    '                                            POqty = RemPOqty
    '                                            JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        End If

    '                                    End If

    '                                Next

    '                            Next

    '                        End If
    '                        'ENDS

    '                    End If


    '                ElseIf myVal = 2 Then 'LIFO
    '                    'Reverse the array for the LIFO Operation when doing Dr Memo
    '                    Array.Reverse(MyStkArray)

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn
    '                        For Each myRow In MyStkArray

    '                            If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0 'Reset the Main Qty 

    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                'Check which PO to Return goods from
    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        MainQty = myRow.StockBal()
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing

    '                        'BEGINS
    '                        Dim MyDrArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                        Dim myDrRow As MainDataSet.StockRow
    '                        For Each myDrRow In MyDrArray
    '                            PrevQty += myDrRow.Quantity 'Get the previous Quantity
    '                        Next

    '                        'Check whether the array collected the records
    '                        If MyDrArray.Length > 0 Then
    '                            'Array.Reverse(MyInvArray)
    '                            curQty = PrevQty - Qn 'Current Quantity 
    '                            Dim remInvqty As Double = 0

    '                            For Each myDrRow In MyDrArray
    '                                Dim POqty As Double = curQty
    '                                Dim RemPOqty As Double = 0

    '                                If curQty = 0 Then
    '                                    Exit For
    '                                End If

    '                                Dim rtnID As Integer = myDrRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID & "And TransTypeID = 2 Or TransTypeID = 6 Or TransTypeID = 14")
    '                                'Array.Reverse(MyStkEditArray)

    '                                If myDrRow.Quantity - curQty > 0 Then

    '                                    myDrRow.BeginEdit()
    '                                    myDrRow.Quantity -= curQty

    '                                    'Stock Status
    '                                    If Delivered = True Then
    '                                        myDrRow.StockStatus = 1 'Stock in Hand
    '                                    Else
    '                                        myDrRow.StockStatus = 3 'Stock in Transit (Out)
    '                                    End If

    '                                    curQty = 0
    '                                    myDrRow.EndEdit()

    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                Else

    '                                    myDrRow.BeginEdit()
    '                                    remInvqty = curQty - myDrRow.Quantity
    '                                    myDrRow.Quantity -= curQty

    '                                    'Stock Status
    '                                    If Delivered = True Then
    '                                        myDrRow.StockStatus = 1 'Stock in Hand
    '                                    Else
    '                                        myDrRow.StockStatus = 3 'Stock in Transit (Out)
    '                                    End If

    '                                    curQty = remInvqty
    '                                    myDrRow.EndEdit()

    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                End If

    '                                For Each mystkEditRow In MyStkEditArray

    '                                    If mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then


    '                                        If POqty = 0 Then
    '                                            Exit For
    '                                        End If

    '                                        If mystkEditRow.StockBal + POqty > 0 Then
    '                                            mystkEditRow.BeginEdit()
    '                                            rtnJBSID = mystkEditRow.JournalBSID
    '                                            mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                            mystkEditRow.EndEdit()
    '                                            POqty = 0
    '                                            JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                        Else

    '                                            mystkEditRow.BeginEdit()
    '                                            rtnJBSID = mystkEditRow.JournalBSID
    '                                            RemPOqty = POqty - mystkEditRow.StockBal
    '                                            mystkEditRow.StockBal = 0
    '                                            mystkEditRow.EndEdit()
    '                                            POqty = RemPOqty
    '                                            JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        End If

    '                                    End If

    '                                Next

    '                            Next

    '                        End If
    '                        'ENDS

    '                    End If

    '                Else 'Other Valuations

    '                    'Reverse the array for the Average Cost Operation when doing Cr Memo
    '                    Array.Reverse(MyStkArray)

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn
    '                        For Each myRow In MyStkArray

    '                            If myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0 'Reset the Main Qty 

    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                'Check which PO to Return goods from
    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing Journal

    '                        'BEGINS
    '                        Dim MyDrArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                        Dim myDrRow As MainDataSet.StockRow
    '                        For Each myDrRow In MyDrArray
    '                            PrevQty += myDrRow.Quantity 'Get the previous Quantity
    '                        Next

    '                        'Check whether the array collected the records
    '                        If MyDrArray.Length > 0 Then
    '                            Array.Reverse(MyDrArray)
    '                            curQty = PrevQty - Qn 'Current Quantity 
    '                            Dim remDrqty As Double = 0

    '                            For Each myDrRow In MyDrArray
    '                                Dim POqty As Double = curQty
    '                                Dim RemPOqty As Double = 0

    '                                If curQty = 0 Then
    '                                    Exit For
    '                                End If

    '                                Dim rtnID As Integer = myDrRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalBSID =" & rtnID)
    '                                Array.Reverse(MyStkEditArray)

    '                                If myDrRow.Quantity - curQty > 0 Then

    '                                    myDrRow.BeginEdit()
    '                                    myDrRow.Quantity -= curQty

    '                                    'Stock Status
    '                                    If Delivered = True Then
    '                                        myDrRow.StockStatus = 1 'Stock in Hand
    '                                    Else
    '                                        myDrRow.StockStatus = 3 'Stock in Transit (Out)
    '                                    End If

    '                                    curQty = 0
    '                                    myDrRow.EndEdit()

    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                Else

    '                                    myDrRow.BeginEdit()
    '                                    remDrqty = curQty - myDrRow.Quantity
    '                                    myDrRow.Quantity -= curQty

    '                                    'Stock Status
    '                                    If Delivered = True Then
    '                                        myDrRow.StockStatus = 1 'Stock in Hand
    '                                    Else
    '                                        myDrRow.StockStatus = 3 'Stock in Transit (Out)
    '                                    End If

    '                                    curQty = remDrqty
    '                                    myDrRow.EndEdit()

    '                                    JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                End If

    '                                For Each mystkEditRow In MyStkEditArray

    '                                    If mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then


    '                                        If POqty = 0 Then
    '                                            Exit For
    '                                        End If

    '                                        If mystkEditRow.StockBal + POqty > 0 Then
    '                                            mystkEditRow.BeginEdit()
    '                                            rtnJBSID = mystkEditRow.JournalBSID
    '                                            mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                            mystkEditRow.EndEdit()
    '                                            POqty = 0
    '                                            JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                        Else

    '                                            mystkEditRow.BeginEdit()
    '                                            rtnJBSID = mystkEditRow.JournalBSID
    '                                            RemPOqty = POqty - mystkEditRow.StockBal
    '                                            mystkEditRow.StockBal = 0
    '                                            mystkEditRow.EndEdit()
    '                                            POqty = RemPOqty
    '                                            JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        End If

    '                                    End If

    '                                Next

    '                            Next

    '                        End If
    '                        'ENDS

    '                    End If

    '                End If


    '                'STOCK ISSUANCE BEGINS HERE
    '            Case 13 'Stock Issuance

    '                JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                Dim MyStkArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & "And StockBal > 0")

    '                If myVal = 1 Then 'FIFO

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs
    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        'Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

    '                                rtnJBSID = myRow.JournalBSID
    '                                ' Dim myTable As String = myRow.Table.ToString()
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)


    '                                        'Post the Stock Account(Cr Stock act)
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)
    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)


    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)


    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0

    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)
    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing Journal

    '                        'BEGINS
    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                        Dim MyInvArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                        Dim myInvRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO

    '                        If MyInvArray.Length > 0 Then
    '                            Array.Reverse(MyInvArray) 'Reverse the array
    '                            For Each myInvRow In MyInvArray

    '                                Dim MyInvID As Integer = myInvRow.StockID
    '                                Dim POqty As Double = myInvRow.Quantity
    '                                Dim rtnID As Integer = myInvRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)

    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)
    '                                Array.Reverse(MyStkEditArray) 'Reverse the array
    '                                'Return Invoice/Cash Sales quantity back to the affected PO
    '                                For Each mystkEditRow In MyStkEditArray
    '                                    If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

    '                                        mystkEditRow.BeginEdit()
    '                                        rtnJBSID = mystkEditRow.JournalBSID
    '                                        mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                        mystkEditRow.EndEdit()
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                    End If

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        Else

    '                        End If

    '                        'Post New BS row 

    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                        MyStkArray = Nothing
    '                        MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)
    '                        Dim myRow As MainDataSet.StockRow

    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        'Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray
    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next
    '                        'ENDS

    '                    End If


    '                ElseIf myVal = 2 Then 'LIFO
    '                    'Reverse the array for the LIFO Operation (Last In First Out)
    '                    Array.Reverse(MyStkArray)

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        ' Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then

    '                                rtnJBSID = myRow.JournalBSID

    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        RemQty = qty - myRow.StockBal
    '                                        MainQty = myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing

    '                        'BEGINS
    '                        Dim MyInvArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)

    '                        Dim myInvRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyInvArray.Length > 0 Then

    '                            'Array.Reverse(MyInvArray) 'Reverse the array
    '                            For Each myInvRow In MyInvArray

    '                                Dim MyInvID As Integer = myInvRow.StockID
    '                                Dim POqty As Double = myInvRow.Quantity
    '                                Dim rtnID As Integer = myInvRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)

    '                                'Array.Reverse(MyStkEditArray) 'Reverse the array
    '                                'Return Invoice/Cash Sales quantity back to the affected PO
    '                                For Each mystkEditRow In MyStkEditArray

    '                                    If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

    '                                        mystkEditRow.BeginEdit()
    '                                        rtnJBSID = mystkEditRow.JournalBSID
    '                                        mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                        mystkEditRow.EndEdit()
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                    End If

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        Else

    '                        End If


    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                        MyStkArray = Nothing
    '                        MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        ' Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)


    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    End If
    '                    'ENDS


    '                Else 'Other Valuations

    '                    If iNew = True Then 'New Journal

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        ' Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0

    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else
    '                                        myRow.BeginEdit()
    '                                        RemQty = qty - myRow.StockBal
    '                                        MainQty = myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty

    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)


    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    Else 'Editing Journal

    '                        'BEGINS
    '                        Dim MyInvArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID & "And JournalID =" & JID & "And JournalBSID =" & acPBSID)
    '                        Dim myInvRow As MainDataSet.StockRow
    '                        'Check whether the array collected the records/return Qty to the PO
    '                        If MyInvArray.Length > 0 Then

    '                            Array.Reverse(MyInvArray) 'Reverse the array
    '                            For Each myInvRow In MyInvArray

    '                                Dim MyInvID As Integer = myInvRow.StockID
    '                                Dim POqty As Double = myInvRow.Quantity
    '                                Dim rtnID As Integer = myInvRow.RtnBSID

    '                                Dim mystkEditRow As MainDataSet.StockRow
    '                                Dim MyStkEditArray As Array = JournalDialog.MyDataSet.Stock.Select("ItemID = " & ItmID & " And JournalBSID = " & rtnID)

    '                                Array.Reverse(MyStkEditArray) 'Reverse the array
    '                                'Return Invoice/Cash Sales quantity back to the affected PO
    '                                For Each mystkEditRow In MyStkEditArray

    '                                    If mystkEditRow.TransTypeID = 16 Or mystkEditRow.TransTypeID = 2 Or mystkEditRow.TransTypeID = 6 Or mystkEditRow.TransTypeID = 14 Then

    '                                        mystkEditRow.BeginEdit()
    '                                        rtnJBSID = mystkEditRow.JournalBSID
    '                                        mystkEditRow.StockBal = mystkEditRow.StockBal + POqty
    '                                        mystkEditRow.EndEdit()
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)
    '                                    End If

    '                                Next

    '                                Dim frm As New MainMDI
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)
    '                                Dim MyNewStk As MainDataSet.StockRow
    '                                MyNewStk = frm.MyDataSet.Stock.FindByStockID(MyInvID)
    '                                If MyNewStk Is Nothing Then
    '                                Else
    '                                    MyNewStk.Delete() 'Delete the Record before posting
    '                                End If

    '                                frm.StockTableAdapter.Update(frm.MyDataSet)
    '                                frm.StockTableAdapter.Fill(frm.MyDataSet.Stock)

    '                            Next

    '                        Else

    '                        End If

    '                        JournalDialog.StockTableAdapter.Fill(JournalDialog.MyDataSet.Stock)
    '                        MyStkArray = Nothing
    '                        MyStkArray = JournalDialog.MyDataSet.Stock.Select("ItemID =" & ItmID)

    '                        Dim myRow As MainDataSet.StockRow
    '                        qty = Qn

    '                        'Post the Income Account(Credit Income act);Both Invoice & CSs

    '                        MyExRate = 1.0
    '                        MyCurrID = 0

    '                        ItmCost = Rt * Qn 'SP
    '                        MyExRate = ExRate
    '                        MyCurrID = FCurrencyID
    '                        ' Call SaveAcPost(JID, acPBSID, 0, Description, IncomeAc, 2, ItmCost, MyExRate, MyCurrID)

    '                        For Each myRow In MyStkArray

    '                            'Filter the Transaction Type
    '                            If myRow.TransTypeID = 16 Or myRow.TransTypeID = 2 Or myRow.TransTypeID = 6 Or myRow.TransTypeID = 14 Then


    '                                rtnJBSID = myRow.JournalBSID
    '                                Dim MainQty As Double = 0
    '                                If qty = 0 Then
    '                                    Exit For
    '                                End If

    '                                If myRow.StockBal > 0 Then

    '                                    If myRow.StockBal >= qty Then
    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = qty
    '                                        myRow.StockBal = myRow.StockBal - qty
    '                                        myRow.EndEdit()
    '                                        qty = 0
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)

    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    Else

    '                                        myRow.BeginEdit()
    '                                        rtnJBSID = myRow.JournalBSID
    '                                        MainQty = myRow.StockBal
    '                                        RemQty = qty - myRow.StockBal
    '                                        myRow.StockBal = 0
    '                                        myRow.EndEdit()
    '                                        qty = RemQty
    '                                        JournalDialog.StockTableAdapter.Update(JournalDialog.MyDataSet)


    '                                        'Save the Main Record
    '                                        Call NewJStock(JID, acPBSID, rtnJBSID, ItmID, ttp, myVal, MainQty, Rt, dtd, Bal)

    '                                        'call posting procedure
    '                                        'Post the Stock on Loan AR : (AccountID 48)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, 0, 0, Description, 48, 1, ItmCost, MyExRate, MyCurrID)

    '                                        'Post the Stock Account(Cr Stock act)
    '                                        MyExRate = 1.0
    '                                        MyCurrID = 0
    '                                        ItmCost = myRow.Rate * MainQty 'BP
    '                                        MyExRate = myRow.ExchangeRate
    '                                        MyCurrID = myRow.CurrencyID
    '                                        Call SaveAcPost(JID, acPBSID, 0, Description, StockAc, 2, ItmCost, MyExRate, MyCurrID)

    '                                    End If

    '                                End If

    '                            End If

    '                        Next

    '                    End If
    '                    'ENDS

    '                End If
    '                'STOCK ISSUANCE ENDS HERE

    '        End Select

    '    ElseIf myItmType = 3 Then 'Company Asset

    '        Select Case ttp
    '            Case 13 'Asset Issuance

    '                'call posting procedure
    '                'Post the Asset on Loan AR : (AccountID 49)
    '                MyExRate = 1.0
    '                MyCurrID = 0
    '                ItmCost = AssetCost 'BP
    '                Call SaveAcPost(JID, 0, 0, Description, 49, 1, ItmCost, MyExRate, MyCurrID)

    '                'Post the Stock Account(Cr Stock act)
    '                MyExRate = 1.0
    '                MyCurrID = 0
    '                ItmCost = AssetCost 'BP
    '                Call SaveAcPost(JID, acPBSID, 0, Description, AssetAc, 2, ItmCost, MyExRate, MyCurrID)

    '        End Select

    '    End If

    'End Sub

    Private Sub NewJStock(ByVal JID As Integer, ByVal acPBSID As Integer, ByVal rtnJBSID As Integer, ByVal ItmID As Integer, ByVal ttp As Integer, ByVal myVal As Integer, ByVal qty As Double, ByVal Rate As Double, ByVal dtd As Date, ByVal Bal As Double)

        'Save the Main Record
        Dim myStRow As MainDataSet.StockRow
        myStRow = MainMDI.MyDataSet.Stock.NewStockRow

        With myStRow

            .JournalID = JID
            .JournalBSID = acPBSID
            .RtnBSID = rtnJBSID
            .ItemID = ItmID
            .TransTypeID = ttp
            .ValuationMethodID = myVal
            .Quantity = qty
            .Rate = Rate
            .Dated = dtd
            .StockBal = Bal

            'Stock Status
            If Delivered = True Then 'this will also take care of the opening bal
                .StockStatus = 1
            Else
                If ttp = 1 Or ttp = 8 Then 'Invoice and Cash Sales
                    .StockStatus = 3 'Stock In  Transit (Out)
                ElseIf ttp = 11 Then 'Credit Memo
                    .StockStatus = 2 'Stock in Transit (In)
                ElseIf ttp = 12 Then 'Debit Memo
                    .StockStatus = 3 'Stock in Transit (Out)
                End If
            End If

            .ExchangeRate = ExRate
            .CurrencyID = FCurrencyID

            .CompanyID = 1 'MyCompanyID
            .LastUpdated = Date.Now()

        End With

        MainMDI.MyDataSet.Stock.AddStockRow(myStRow)
        MainMDI.StockTableAdapter.Update(MainMDI.MyDataSet)

    End Sub

    Private Sub SaveAcPost(ByVal passedJournalID As Integer, ByVal acPBSID As Integer, ByVal acPPLID As Integer, ByVal acPDescription As String, ByVal acPAccountID As Integer, ByVal acPDrCrID As Integer, ByVal acPAmount As Double, ByVal acExR As Double, ByVal acCurrID As Integer)

        Dim acPost As MainDataSet.ActPostingRow
        acPost = JournalDialog.MyDataSet.ActPosting.NewActPostingRow

        With acPost

            'assign control values to the property methods
            .JournalID = passedJournalID '1
            .Description = acPDescription 'BSCloneArray(bsr, 3)
            .JournalBSID = acPBSID
            .JournalPLID = acPPLID
            .JournalNo = JournNo
            .Dated = JournDate
            .TransTypeID = _TransType ' BSCloneArray(bsr, 8)
            .AccountID = acPAccountID
            .DrCrID = acPDrCrID
            .Amount = acPAmount
            .Posted = _Posting
            .ClosedFY = _ClosedFY
            .NameID = JournNameID
            .TableID = JournTableID
            .TableName = JournTableName
            .StaffID = LoginStaffID
            .Reconciled = False
            .ExchangeRate = acExR
            .CurrencyID = acCurrID
            .Active = 1

            .ActivityID = 1

            .CompanyID = MyCompanyID

            .StaffID = LoginStaffID

            .LastUpdated = Date.Now()

        End With

        JournalDialog.MyDataSet.ActPosting.AddActPostingRow(acPost)
        'Post the record permanent to the ActPosting Table
        JournalDialog.ActPostingTableAdapter.Update(JournalDialog.MyDataSet)

    End Sub

#End Region

    Public Sub GetStaff(ByVal UsrID As Integer)

        Dim frm As New EmployeeList
        'Check whether record exist
        frm.EmployeeTableAdapter.Fill(frm.MyDataSet.Employee)
        Dim myStaffArray As Array = frm.MyDataSet.Employee.Select("EmployeeID = " & UsrID)
        'put them in array or rows
        Dim myStaffRow As MainDataSet.EmployeeRow

        'loop them in the table records
        For Each myStaffRow In myStaffArray

            LoginUserName = myStaffRow.Surname & " " & myStaffRow.FirstName

        Next

    End Sub

    Public Sub CheckCompany()

        Dim frm As New MainMDI
        frm.CompanyInfoTableAdapter.Fill(frm.MyDataSet.CompanyInfo)
        Dim MyRow As MainDataSet.CompanyInfoRow
        MyRow = frm.MyDataSet.CompanyInfo.FindByCompanyID(MyCompanyID)
        If MyRow Is Nothing Then
            MyCompanyID = 1 'Reset the company to Default
        End If

    End Sub


#Region "Save Product Grid"

    Public Sub SaveProductGrid(ByVal myID As Integer, ByVal isClone As Boolean, ByVal isNew As Boolean)



        With ProductDialog

            ' Validate the values before saving

            Try
                '**********************************************************
                'Collect the grid values before saving the mainTable values
                'otherwise the grid will be orphaned and values lost

                Dim t As Integer = 0

                Dim dg As New DataGridView
                Dim r As Integer = 0
                Dim c As Integer = 0

                Dim maxR As Integer = 0
                Dim maxC As Integer = 0

                Dim ng As Integer = 0 'number of grids found in the form
                Dim dgrStr As String = "" 'temporary string for holding rows
                Dim dgcStr As String = "" 'temporary string for holding columns 
                Dim dgvStr As String = "" 'temporary string for holding cell values 
                Dim dgnStr As String = "" 'temporary string for holding grid names 
                Dim dgn As Array  'array for the Names of each grid found
                Dim dgr As Array  'array for the Rows in each grid found
                Dim dgc As Array  'array for the Columns in each grid found
                Dim dgVal As Array  'array for the Values in each cell of the grid found

                'Check if the form has a tab, ie more than 1 grid
                For Each tb As Control In .MainSplitContainer.Panel2.Controls
                    If TypeOf (tb) Is TabControl Then
                        t += 1
                        For Each pg As Control In .TabControl.Controls
                            If TypeOf (pg) Is TabPage Then
                                For Each dgv As Control In pg.Controls
                                    If TypeOf (dgv) Is DataGridView Then
                                        dg = dgv
                                        ng += 1

                                        r = dg.RowCount - 1
                                        c = dg.ColumnCount

                                        If dgrStr = "" Then dgrStr = r Else dgrStr &= "|" & r
                                        If dgcStr = "" Then dgcStr = c Else dgcStr &= "|" & c
                                        If dgnStr = "" Then dgnStr = dg.Name Else dgnStr &= "|" & dg.Name

                                        'Assign the values to the array
                                        Dim gr As Integer = 0
                                        For Each rw As DataGridViewRow In dg.Rows
                                            If gr < dg.RowCount - 1 Then
                                                For gc As Integer = 0 To c - 1
                                                    If dgvStr = "" Then
                                                        dgvStr = dg(gc, gr).Value
                                                    Else
                                                        dgvStr &= "|" & dg(gc, gr).Value
                                                    End If
                                                Next
                                                gr += 1
                                            End If
                                        Next

                                        If r > 0 Then
                                            maxR = Math.Max(r, maxR)
                                        End If
                                        If c > 0 Then
                                            maxC = Math.Max(c, maxC)
                                        End If

                                    End If

                                Next dgv
                            End If
                        Next pg
                        If t > 0 Then
                            Exit For
                        Else
                            For Each ctr As Control In .Controls
                                If TypeOf (ctr) Is DataGridView Then
                                    dg = ctr
                                    ng += 1

                                    r = dg.RowCount - 1
                                    c = dg.ColumnCount

                                    If dgrStr = "" Then dgrStr = r Else dgrStr &= "|" & r
                                    If dgcStr = "" Then dgcStr = c Else dgcStr &= "|" & c
                                    If dgnStr = "" Then dgnStr = dg.Name Else dgnStr &= "|" & dg.Name

                                    'Assign the values to the array
                                    Dim gr As Integer = 0
                                    For Each rw As DataGridViewRow In dg.Rows
                                        If gr < dg.RowCount - 1 Then
                                            For gc As Integer = 0 To c - 1
                                                If dgvStr = "" Then
                                                    dgvStr = dg(gc, gr).Value
                                                Else
                                                    dgvStr &= "|" & dg(gc, gr).Value
                                                End If
                                            Next gc
                                            gr += 1
                                        End If 'gr < dg.RowCount - 1
                                    Next rw

                                    If r > 0 Then
                                        maxR = Math.Max(r, maxR)
                                    End If
                                    If c > 0 Then
                                        maxC = Math.Max(c, maxC)
                                    End If

                                    Exit For

                                End If
                            Next ctr
                        End If
                    End If
                Next tb

                dgn = dgnStr.Split("|")
                dgr = dgrStr.Split("|")
                dgc = dgcStr.Split("|")
                dgVal = dgvStr.Split("|")

                If t = 0 Then t = 0 Else t -= 1
                If ng = 0 Then ng = 0 Else ng -= 1
                r = maxR
                c = maxC

                Dim GridArray(ng, r - 1, c - 1)

                Dim it As Integer = 0
                Dim ir As Integer = 0
                Dim ic As Integer = 0
                Dim i As Integer = 0

                For it = 0 To ng
                    For ir = 0 To dgr(it) - 1 'loop for rows
                        For ic = 0 To dgc(it) - 1 'loop for columns
                            GridArray(it, ir, ic) = dgVal(i) 'Assign the values to the array
                            i += 1
                        Next ' column
                    Next ' rows
                Next ' tabs
                '**************   end collection of dgv values   *************
                '*************************************************************
                '.ProductCommissionBindingSource.ResetBindings(True)
                '.ProductCommissionBindingSource.Filter = "TransactionDetailID = 0"

                '*************************************************************
                '**********      Save the MainTable  *************************
                Dim RowsAffected As Integer = 0
                Dim ProductRow As MainDataset.ProductRow 'reference the maintable row
                '******    Dim Encrypt As New EncryptData *******

                'check if new or edit record
                If myID = 0 Or isClone = True Then
                    ProductRow = .MyDataset.Product.NewProductRow
                Else
                    ProductRow = .MyDataset.Product.FindByProductID(myID)
                    ProductRow.BeginEdit()
                End If

                'assign values to the table fields
                ProductRow.ProductName = .ProductNameTextBox.Text
                ProductRow.Code = .CodeTextBox.Text
                ProductRow.Price = .PriceTextBox.Text
                ProductRow.LastUpdated = Date.Now


                'save the record, as a new or existing edit
                Dim mainID As Integer = myID
                If myID = 0 Or isClone = True Then
                    .MyDataset.Product.AddProductRow(ProductRow)
                    'commit the record to the database
                    RowsAffected = .ProductTableAdapter.Update(.MyDataset) 'save the maintable record
                    'get ID of the last saved record to assign to grid values before saving
                    Dim Cl As New TypedDataset 'reference class
                    Call Cl.GetProductNewID()
                    mainID = Cl.GetProductNewID 'get last save id from class
                Else
                    ProductRow.EndEdit()
                    'commit the record to the database
                    RowsAffected = .ProductTableAdapter.Update(.MyDataset) 'save the maintable record
                End If

                '**************   End Save Main Table   ***************************
                '******************************************************************

                '******************************************************************
                '**************   Create the datarows for the sub Tables     ******


                it = 0
                ir = 0
                ic = 0

                'Reset the Binding Source
                ProductDialog.ProductCommissionBindingSource.Filter = "ProductID =" & 0
                ProductDialog.ProductCommissionTableAdapter.Fill(ProductDialog.MyDataset.ProductCommission)
                ' .ProductCommissionTableAdapter.Fill(.MyDataset.ProductCommission)

                Dim NewRc As Boolean = False

                For it = 0 To ng


                    'loop through the TabPages, if any (Loop for TabPages)

                    If it = 0 Then
                        'start  Tab
                        Dim ProductCommissionRow As MainDataset.ProductCommissionRow

                        For ir = 0 To CInt(dgr(it)) - 1  'loop through the dgv rows
                            'set the type of table row; is record new or existing


                            If isClone = True Then
                                myID = 0
                            End If

                            If myID = 0 Then
                                NewRc = True

                                ProductCommissionRow = .MyDataset.ProductCommission.NewProductCommissionRow
                            Else 'Edit
                                Dim TransArray As Array = .MyDataset.ProductCommission.Select("ProductCommissionID =" & GridArray(it, ir, 0))
                                If TransArray.Length <> 0 Then
                                    ProductCommissionRow = .MyDataset.ProductCommission.FindByProductCommissionID(GridArray(it, ir, 0))
                                    NewRc = False
                                Else
                                    NewRc = True
                                    ProductCommissionRow = .MyDataset.ProductCommission.NewProductCommissionRow
                                End If

                            End If

                            If NewRc = False Then
                                ProductCommissionRow.BeginEdit()
                            End If

                            '******************************************************************
                            '************** assign values from the array to the datarow fields

                            ProductCommissionRow.ProductID = mainID 'GridArray(it, ir, 1)

                            'ProductCommissionRow.ProductCommissionRID = GridArray(it, ir, 0)
                            ProductCommissionRow.SalesQuantity = GridArray(it, ir, 2)
                            ProductCommissionRow.SalesCommission = GridArray(it, ir, 3)
                            ProductCommissionRow.LastUpdated = Date.Now 'GridArray(it, ir, 4)


                            If NewRc = False Then
                                ProductCommissionRow.EndEdit()
                            Else
                                .MyDataset.ProductCommission.AddProductCommissionRow(ProductCommissionRow)
                            End If

                        Next ir 'end  details

                    End If

                Next 'tab
                'Update the row
                RowsAffected = .ProductCommissionTableAdapter.Update(.MyDataset)
                Try
                    If NewRc = True Then
                        Dim Cl As New TypedDataset 'reference class
                    Else
                    End If


                Catch ex As Exception
                    MessageBox.Show("Problem creating Transaction Details: " & ex.Message)
                End Try

                '**************************************************************************************

                If RowsAffected > 0 Then

                    Call RefreshProductList()

                    MainMDI.StatusLabel.Text = "Record successfully saved"
                Else
                    MainMDI.StatusLabel.Text = "Record could not be saved due to some problems"
                    MessageBox.Show("Sorry, the record could not be saved due to some problem" & vbCr & _
                        "Please try again" & vbCr & vbCr & _
                        "If this problem persists, please contact your technical support", _
                        "Saving Problem", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End If
                '**************   End Create the datarows for the sub Tables ******
                '******************************************************************

                If isNew = False Then
                    ProductDialog.Close()
                Else
                    ProductDialog.Close()
                    Call OpenChildForm(ProductDialog)
                End If



            Catch ex As Exception

                MainMDI.StatusLabel.Text = "Record could not be saved due to some problems"
                MessageBox.Show("Sorry, the record could not be saved due to some problem" & vbCr & _
                    "Please try again" & vbCr & vbCr & _
                    "If this problem persists, please contact your technical support" & vbCr & vbCr & _
                    ex.ToString(), "Saving Problem", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                .Close()

                Exit Sub

            End Try

            Call RefreshProductList()

        End With

    End Sub

#End Region

#Region "Save Sales Grid"

    ''' <summary>
    ''' Saves record as new, edit or clone given RecordID, isClone and isNew parameters 
    ''' </summary>
    ''' <param name="myID"></param>
    ''' <param name="isClone"></param>
    ''' <param name="isNew"></param>
    ''' <remarks></remarks>
    Public Sub SaveSalesGrid(ByVal myID As Integer, ByVal isClone As Boolean, ByVal isNew As Boolean)

        With SalesDialog

            ' Validate the values before saving

            Try
                '**********************************************************
                'Collect the grid values before saving the mainTable values
                'otherwise the grid will be orphaned and values lost

                Dim t As Integer = 0

                Dim dg As New DataGridView
                Dim r As Integer = 0
                Dim c As Integer = 0

                Dim maxR As Integer = 0
                Dim maxC As Integer = 0

                Dim ng As Integer = 0 'number of grids found in the form
                Dim dgrStr As String = "" 'temporary string for holding rows
                Dim dgcStr As String = "" 'temporary string for holding columns 
                Dim dgvStr As String = "" 'temporary string for holding cell values 
                Dim dgnStr As String = "" 'temporary string for holding grid names 
                Dim dgn As Array  'array for the Names of each grid found
                Dim dgr As Array  'array for the Rows in each grid found
                Dim dgc As Array  'array for the Columns in each grid found
                Dim dgVal As Array  'array for the Values in each cell of the grid found

                'Check if the form has a tab, ie more than 1 grid
                For Each tb As Control In .MainSplitContainer.Panel2.Controls
                    If TypeOf (tb) Is TabControl Then
                        t += 1
                        For Each pg As Control In .TabControl.Controls
                            If TypeOf (pg) Is TabPage Then
                                For Each dgv As Control In pg.Controls
                                    If TypeOf (dgv) Is DataGridView Then
                                        dg = dgv
                                        ng += 1

                                        r = dg.RowCount - 1
                                        c = dg.ColumnCount

                                        If dgrStr = "" Then dgrStr = r Else dgrStr &= "|" & r
                                        If dgcStr = "" Then dgcStr = c Else dgcStr &= "|" & c
                                        If dgnStr = "" Then dgnStr = dg.Name Else dgnStr &= "|" & dg.Name

                                        'Assign the values to the array
                                        Dim gr As Integer = 0
                                        For Each rw As DataGridViewRow In dg.Rows
                                            If gr < dg.RowCount - 1 Then
                                                For gc As Integer = 0 To c - 1
                                                    If dgvStr = "" Then
                                                        dgvStr = dg(gc, gr).Value
                                                    Else
                                                        dgvStr &= "|" & dg(gc, gr).Value
                                                    End If
                                                Next
                                                gr += 1
                                            End If
                                        Next

                                        If r > 0 Then
                                            maxR = Math.Max(r, maxR)
                                        End If
                                        If c > 0 Then
                                            maxC = Math.Max(c, maxC)
                                        End If

                                    End If

                                Next dgv
                            End If
                        Next pg
                        If t > 0 Then
                            Exit For
                        Else
                            For Each ctr As Control In .Controls
                                If TypeOf (ctr) Is DataGridView Then
                                    dg = ctr
                                    ng += 1

                                    r = dg.RowCount - 1
                                    c = dg.ColumnCount

                                    If dgrStr = "" Then dgrStr = r Else dgrStr &= "|" & r
                                    If dgcStr = "" Then dgcStr = c Else dgcStr &= "|" & c
                                    If dgnStr = "" Then dgnStr = dg.Name Else dgnStr &= "|" & dg.Name

                                    'Assign the values to the array
                                    Dim gr As Integer = 0
                                    For Each rw As DataGridViewRow In dg.Rows
                                        If gr < dg.RowCount - 1 Then
                                            For gc As Integer = 0 To c - 1
                                                If dgvStr = "" Then
                                                    dgvStr = dg(gc, gr).Value
                                                Else
                                                    dgvStr &= "|" & dg(gc, gr).Value
                                                End If
                                            Next gc
                                            gr += 1
                                        End If 'gr < dg.RowCount - 1
                                    Next rw

                                    If r > 0 Then
                                        maxR = Math.Max(r, maxR)
                                    End If
                                    If c > 0 Then
                                        maxC = Math.Max(c, maxC)
                                    End If

                                    Exit For

                                End If
                            Next ctr
                        End If
                    End If
                Next tb

                dgn = dgnStr.Split("|")
                dgr = dgrStr.Split("|")
                dgc = dgcStr.Split("|")
                dgVal = dgvStr.Split("|")

                If t = 0 Then t = 0 Else t -= 1
                If ng = 0 Then ng = 0 Else ng -= 1
                r = maxR
                c = maxC

                Dim GridArray(ng, r - 1, c - 1)

                Dim it As Integer = 0
                Dim ir As Integer = 0
                Dim ic As Integer = 0
                Dim i As Integer = 0

                For it = 0 To ng
                    For ir = 0 To dgr(it) - 1 'loop for rows
                        For ic = 0 To dgc(it) - 1 'loop for columns
                            GridArray(it, ir, ic) = dgVal(i) 'Assign the values to the array
                            i += 1
                        Next ' column
                    Next ' rows
                Next ' tabs
                '**************   end collection of dgv values   *************
                '*************************************************************
                '.SalesDetailsBindingSource.ResetBindings(True)
                '.SalesDetailsBindingSource.Filter = "SalesDetailID = 0"

                '*************************************************************
                '**********      Save the MainTable  *************************
                Dim RowsAffected As Integer = 0
                Dim SalesRow As MainDataset.SalesRow 'reference the maintable row
                '******    Dim Encrypt As New EncryptData *******

                'check if new or edit record
                If myID = 0 Or isClone = True Then
                    SalesRow = .MyDataset.Sales.NewSalesRow
                Else
                    SalesRow = .MyDataset.Sales.FindBySalesID(myID)
                    SalesRow.BeginEdit()
                End If

                'assign values to the table fields
                SalesRow.SalesNo = .SalesNoTextBox.Text
                SalesRow.SalesPersonID = .ValPersID
                SalesRow.CustomerID = .ValCusID
                SalesRow.RegionID = .ValRegID
                SalesRow.DateOfSale = .DateOfSaleDateTimePicker.Value
                SalesRow.SalesStatusID = .SalesStatusIDComboBox.SelectedValue
                SalesRow.Percentage = .PercentageTextBox.Text
                SalesRow.Comments = .CommentsTextBox.Text
                SalesRow.LastUpdated = Date.Now



                'save the record, as a new or existing edit
                Dim mainID As Integer = myID
                If myID = 0 Or isClone = True Then
                    .MyDataset.Sales.AddSalesRow(SalesRow)
                    'commit the record to the database
                    RowsAffected = .SalesTableAdapter.Update(.MyDataset) 'save the maintable record
                    'get ID of the last saved record to assign to grid values before saving
                    Dim Cl As New TypedDataset 'reference class
                    Call Cl.GetSalesNewID()
                    mainID = Cl.GetSalesNewID 'get last save id from class
                Else
                    SalesRow.EndEdit()
                    'commit the record to the database
                    RowsAffected = .SalesTableAdapter.Update(.MyDataset) 'save the maintable record
                End If

                '**************   End Save Main Table   ***************************
                '******************************************************************

                '******************************************************************
                '**************   Create the datarows for the sub Tables     ******
                it = 0
                ir = 0
                ic = 0

                'Reset the Binding Source
                SalesDialog.SalesDetailsBindingSource.Filter = "SalesID =" & 0
                SalesDialog.SalesDetailsTableAdapter.Fill(SalesDialog.MyDataset.SalesDetails)

                Dim NewRc As Boolean = False

                For it = 0 To ng 'loop through the TabPages, if any

                    If it = 0 Then
                        'start  Tab
                        Dim SalesDetailRow As MainDataset.SalesDetailsRow

                        For ir = 0 To CInt(dgr(it)) - 1  'loop through the dgv rows
                            'set the type of table row; is record new or existing

                            If isClone = True Then
                                myID = 0
                            End If

                            If myID = 0 Then
                                NewRc = True
                                SalesDetailRow = .MyDataset.SalesDetails.NewSalesDetailsRow
                            Else 'Edit
                                Dim TransArray As Array = .MyDataset.SalesDetails.Select("DetailsID =" & GridArray(it, ir, 0))
                                If TransArray.Length <> 0 Then
                                    SalesDetailRow = .MyDataset.SalesDetails.FindByDetailsID(GridArray(it, ir, 0))
                                    NewRc = False
                                Else
                                    NewRc = True
                                    SalesDetailRow = .MyDataset.SalesDetails.NewSalesDetailsRow
                                End If

                            End If

                            If NewRc = False Then
                                SalesDetailRow.BeginEdit()
                            End If

                            '******************************************************************
                            '************** assign values from the array to the datarow fields

                            SalesDetailRow.SalesID = mainID 'GridArray(it, ir, 1)

                            'SalesDetailRow.SalesDetailID = GridArray(it, ir, 0)

                            'SalesDetailRow.DetailsID = GridArray(it, ir, 0)
                            SalesDetailRow.ProductID = GridArray(it, ir, 2)
                            If IsDBNull(GridArray(it, ir, 3)) Or GridArray(it, ir, 3) Is Nothing Then
                                SalesDetailRow.Quantity = 0.0
                            Else
                                SalesDetailRow.Quantity = (GridArray(it, ir, 3))
                            End If

                            If IsDBNull(GridArray(it, ir, 4)) Or GridArray(it, ir, 4) Is Nothing Then
                                SalesDetailRow.UnitPrice = 0.0
                            Else
                                SalesDetailRow.UnitPrice = (GridArray(it, ir, 4))
                            End If

                            If IsDBNull(GridArray(it, ir, 5)) Or GridArray(it, ir, 5) Is Nothing Then
                                SalesDetailRow.TotalAmount = 0.0
                            Else
                                SalesDetailRow.TotalAmount = (GridArray(it, ir, 5))
                            End If

                            If IsDBNull(GridArray(it, ir, 6)) Or GridArray(it, ir, 6) Is Nothing Then
                                SalesDetailRow.Commission = 0.0
                            Else
                                SalesDetailRow.Commission = (GridArray(it, ir, 6))
                            End If
                            SalesDetailRow.LastUpdated = Date.Now 'GridArray(it, ir, 7)


                            If NewRc = False Then
                                SalesDetailRow.EndEdit()
                            Else
                                .MyDataset.SalesDetails.AddSalesDetailsRow(SalesDetailRow)
                            End If
                            'Update the row
                            RowsAffected = .SalesDetailsTableAdapter.Update(.MyDataset)

                        Next ir 'end  details
                    End If
                Next 'tab

                Dim CommNew As Boolean = False

                Dim CommRow As MainDataset.CommissionsRow
                If isClone = True Then
                    myID = 0
                End If

                If myID = 0 Then
                    CommNew = True
                    CommRow = .MyDataset.Commissions.NewCommissionsRow
                Else 'Edit
                    .CommissionsTableAdapter.Fill(.MyDataset.Commissions)

                    Dim CommArray As Array = .MyDataset.Commissions.Select("SalesID =" & myID)

                    If CommArray.Length <> 0 Then
                        Dim myCommRow As MainDataset.CommissionsRow
                        Dim MyCommID As Integer

                        For Each myCommRow In CommArray
                            MyCommID = myCommRow.CommissionID
                        Next
                        CommRow = .MyDataset.Commissions.FindByCommissionID(MyCommID)
                        CommNew = False
                    Else
                        CommNew = True
                        CommRow = .MyDataset.Commissions.NewCommissionsRow

                    End If

                End If
                'check if it is a new record or edit
                If CommNew = False Then
                    CommRow.BeginEdit()
                End If


                CommRow.SalesID = myID & SalesRow.SalesPersonID
                CommRow.SalesAmount = .SalTotal
                CommRow.CommissionAmount = .CommTotal
                CommRow.LastUpdated = Date.Now



                If CommNew = False Then
                    CommRow.EndEdit()
                Else
                    .MyDataset.Commissions.AddCommissionsRow(CommRow)
                End If

                Try
                    .CommissionsTableAdapter.Update(.MyDataset.Commissions)
                Catch ex As Exception
                    MessageBox.Show("Problem creating Loan balance: " & ex.Message)
                End Try


                If RowsAffected > 0 Then

                    Call RefreshSalesList()

                    MainMDI.StatusLabel.Text = "Record successfully saved"
                Else
                    MainMDI.StatusLabel.Text = "Record could not be saved due to some problems"
                    MessageBox.Show("Sorry, the record could not be saved due to some problem" & vbCr & _
                        "Please try again" & vbCr & vbCr & _
                        "If this problem persists, please contact your technical support", _
                        "Saving Problem", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End If
                '**************   End Create the datarows for the sub Tables ******
                '******************************************************************

                If isNew = False Then
                    SalesDialog.Close()
                Else
                    SalesDialog.Close()
                    Call OpenChildForm(SalesDialog)
                End If



            Catch ex As Exception

                MainMDI.StatusLabel.Text = "Record could not be saved due to some problems"
                MessageBox.Show("Sorry, the record could not be saved due to some problem" & vbCr & _
                    "Please try again" & vbCr & vbCr & _
                    "If this problem persists, please contact your technical support" & vbCr & vbCr & _
                    ex.ToString(), "Saving Problem", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                .Close()

                Exit Sub

            End Try

            Call RefreshSalesList()

        End With

    End Sub

#End Region

#Region "Commissions"
    ''' <summary>
    ''' Add New Record 
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddCommissionsList()

        Call AddMessage()

        CommisionsDialog.Close()

        With CommisionsDialog

            .CommisionsID = 0
            .datasource = .MyDataset
        End With

        Call OpenChildForm(CommisionsDialog)

    End Sub

    ''' <summary>
    ''' Refresh Visit List
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshCommissionsList()

        CommissionsList.CommissionsTableAdapter.Fill(CommissionsList.MyDataset.Commissions)

    End Sub

    ''' <summary>
    ''' Editing a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditCommissionsList(ByVal i As Integer, ByVal SalesID As Integer)

        Call EditRecordMessage()

        CommisionsDialog.Close()

        With CommisionsDialog

            .CommisionsID = i
            .SalesID = SalesID
            .datasource = .MyDataset

        End With

        Call OpenChildForm(CommisionsDialog)

    End Sub

    ''' <summary>
    ''' Cloning a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneCommissionsList(ByVal i As Integer, ByVal SalesID As Integer)

        Call CloneRecordMessage()

        CommisionsDialog.Close()

        With CommisionsDialog

            .CommisionsID = i
            .SalesID = SalesID
            .datasource = .MyDataset

            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(CommisionsDialog)

    End Sub

    ''' <summary>
    ''' Deleting a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteCommissionsList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim Myrow As MainDataset.CommissionsRow
            Myrow = CommissionsList.MyDataset.Commissions.FindByCommissionID(i)
            Myrow.Delete()

            Dim RowsAffected As Integer = 0

            RowsAffected = CommissionsList.CommissionsTableAdapter.Update(CommissionsList.MyDataset)

            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshCommissionsList()

        Return

    End Sub
#End Region

#Region "Commission Status"

    ''' <summary>
    ''' Add A new Record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddCommissionsStatusList()

        Call AddMessage()

        CommissionStatusDialog.Close()

        With CommissionStatusDialog
            .StatusID = 0
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(CommissionStatusDialog)
    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshCommissionsStatusList()

        CommissionsStatusList.CommissionsStatusTableAdapter.Fill(CommissionsStatusList.MyDataset.CommissionsStatus)

    End Sub

    ''' <summary>
    ''' Editing a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditCommissionsStatusList(ByVal i As Integer)

        Call EditRecordMessage()

        CommissionStatusDialog.Close()

        With CommissionStatusDialog

            .StatusID = i
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(CommissionStatusDialog)

    End Sub

    ''' <summary>
    ''' Cloning a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneCommissionsStatusList(ByVal i As Integer)

        Call CloneRecordMessage()

        CommissionStatusDialog.Close()

        With CommissionStatusDialog

            .StatusID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(CommissionStatusDialog)

    End Sub

    ''' <summary>
    ''' Deleting a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteCommissionsStatusList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim Myrow As MainDataset.CommissionsStatusRow
            Myrow = CommissionsStatusList.MyDataset.CommissionsStatus.FindByStatusID(i)
            Myrow.Delete()

            Dim RowsAffected As Integer = 0

            RowsAffected = CommissionsStatusList.CommissionsStatusTableAdapter.Update(CommissionsStatusList.MyDataset)

            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshCommissionsStatusList()

        Return

    End Sub


#End Region

#Region "Product"

    ''' <summary>
    ''' Add a record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddProductList()

        Call AddMessage()

        ProductDialog.Close()

        With ProductDialog
            .ProductID = 0
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(ProductDialog)

    End Sub

    ''' <summary>
    ''' Edit a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditProductList(ByVal i As Integer)

        Call EditRecordMessage()

        ProductDialog.Close()

        With ProductDialog
            .ProductID = i
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(ProductDialog)

    End Sub

    ''' <summary>
    ''' Clone a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneProductList(ByVal i As Integer)

        Call CloneRecordMessage()

        ProductDialog.Close()

        With ProductDialog
            .ProductID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(ProductDialog)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshProductList()

        ProductList.ProductTableAdapter.Fill(ProductList.MyDataset.Product)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteProductList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this Record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim MyRow As MainDataset.ProductRow
            MyRow = ProductList.MyDataset.Product.FindByProductID(i)
            MyRow.Delete()

            Dim RowsAffected As Integer
            RowsAffected = ProductList.ProductTableAdapter.Update(ProductList.MyDataset)

            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshProductList()

        Return



    End Sub

#End Region

#Region "Promotions"

    ''' <summary>
    ''' Add a new Record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddPromotionsList()

        Call AddMessage()

        PromotionsDialog.Close()

        With PromotionsDialog
            .PromotionID = 0
            .Datasource = .MyDataset
        End With

        Call OpenChildForm(PromotionsDialog)

    End Sub

    Public Sub RefreshPromotionsList()

        PromotionsList.PromotionsTableAdapter.Fill(PromotionsList.MyDataset.Promotions)

    End Sub

    ''' <summary>
    ''' Edit a record
    ''' </summary>
    ''' <param name="I"></param>
    ''' <remarks></remarks>
    Public Sub EditPromotionsList(ByVal I As Integer, ByVal RegionsID As Integer, ByVal ProductID As Integer)

        Call EditRecordMessage()

        PromotionsDialog.Close()

        With PromotionsDialog
            .PromotionID = I
            .RegionsID = RegionsID
            .ProductID = ProductID
            .Datasource = .MyDataset
        End With

        Call OpenChildForm(PromotionsDialog)
    End Sub

    ''' <summary>
    ''' Clone a record
    ''' </summary>
    ''' <param name="I"></param>
    ''' <remarks></remarks>
    Public Sub ClonePromotionsList(ByVal I As Integer, ByVal RegionsID As Integer, ByVal ProductID As Integer)


        Call CloneRecordMessage()

        PromotionsDialog.Close()

        With PromotionsDialog
            .PromotionID = I
            .RegionsID = RegionsID
            .ProductID = ProductID
            .Datasource = .MyDataset
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(PromotionsDialog)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeletePromotionslist(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim MyRow As MainDataset.PromotionsRow
            MyRow = PromotionsList.MyDataset.Promotions.FindByPromotionID(i)
            MyRow.Delete()

            Dim RowsAffected As Integer

            RowsAffected = PromotionsList.PromotionsTableAdapter.Update(PromotionsList.MyDataset)

            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshPromotionsList()

        Return
    End Sub

#End Region

#Region "Payment"

    ''' <summary>
    ''' Add a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddPaymentList()

        Call AddMessage()

        PaymentDialog.Close()

        With PaymentDialog
            .PaymentID = 0
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(PaymentDialog)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshPaymentList()

        PaymentList.PaymentTableAdapter.Fill(PaymentList.MyDataset.Payment)

    End Sub

    ''' <summary>
    ''' Edit a Record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditPaymentList(ByVal i As Integer)

        Call EditRecordMessage()

        PaymentDialog.Close()

        With PaymentDialog
            .PaymentID = i
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(PaymentDialog)

    End Sub

    ''' <summary>
    ''' Clone A record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub ClonePaymentList(ByVal i As Integer)


        Call CloneRecordMessage()

        PaymentDialog.Close()

        With PaymentDialog
            .PaymentID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(PaymentList)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeletePaymentList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim MyRow As MainDataset.PaymentRow

            MyRow = PaymentList.MyDataset.Payment.FindByPaymentID(i)
            MyRow.Delete()

            Dim RowsAffected As Integer
            RowsAffected = PaymentList.PaymentTableAdapter.Update(PaymentList.MyDataset)

            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshPaymentList()

        Return

    End Sub

#End Region

#Region "Sales"

    ''' <summary>
    ''' Add a new Record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddSalesList()

        Call AddMessage()

        SalesDialog.Close()

        With SalesDialog
            .SalesID = 0
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesDialog)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshSalesList()

        SalesList.SalesTableAdapter.Fill(SalesList.MyDataset.Sales)

    End Sub

    ''' <summary>
    ''' Edit a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditSalesList(ByVal i As Integer, ByVal SalesPersonID As Integer, ByVal CustomerID As Integer, ByVal RegionsID As Integer)


        Call EditRecordMessage()

        SalesDialog.Close()

        With SalesDialog
            .SalesID = i
            .RegionsID = RegionsID
            .SalesPersonID = SalesPersonID
            .CustomerID = CustomerID
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesDialog)

    End Sub

    ''' <summary>
    ''' Clone a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneSalesList(ByVal i As Integer, ByVal SalesPersonID As Integer, ByVal CustomerID As Integer, ByVal RegionsID As Integer)

        Call CloneRecordMessage()

        SalesDialog.Close()

        With SalesDialog

            .SalesID = i
            .SalesPersonID = SalesPersonID
            .CustomerID = CustomerID
            .RegionsID = RegionsID
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(SalesDialog)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteSalesList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim MyRow As MainDataset.SalesRow
            MyRow = SalesList.MyDataset.Sales.FindBySalesID(i)
            MyRow.Delete()

            Dim RowsAffected As Integer
            RowsAffected = SalesList.SalesTableAdapter.Update(SalesList.MyDataset.Sales)


            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshSalesList()

        Return

    End Sub
#End Region

#Region "Sales Person"

    ''' <summary>
    ''' Add a new Record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddSalesPersonList()

        Call AddMessage()

        SalesPersonDialog.Close()

        With SalesPersonDialog
            .SalesPersonID = 0
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesPersonDialog)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshSalesPersonList()

        SalesPersonList.SalesPersonTableAdapter.Fill(SalesPersonList.MyDataset.SalesPerson)

    End Sub

    ''' <summary>
    ''' Edit a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditSalesPersonList(ByVal i As Integer)

        Call EditRecordMessage()

        SalesPersonDialog.Close()

        With SalesPersonDialog
            .SalesPersonID = i
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesPersonDialog)

    End Sub

    ''' <summary>
    ''' Clone a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneSalesPersonList(ByVal i As Integer)

        Call CloneRecordMessage()

        SalesPersonDialog.Close()

        With SalesPersonDialog
            .SalesPersonID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(SalesPersonDialog)

    End Sub

    ''' <summary>
    ''' Delete A record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteSalesPersonList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult
        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim MyRow As MainDataset.SalesPersonRow
            MyRow = SalesPersonList.MyDataset.SalesPerson.FindBySalesPersonID(i)
            MyRow.Delete()

            Dim RowsAffected As Integer

            RowsAffected = SalesPersonList.SalesPersonTableAdapter.Update(SalesPersonList.MyDataset.SalesPerson)


            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshSalesPersonList()

        Return

    End Sub
#End Region

#Region "Sales Region"
    ''' <summary>
    ''' Add a new Record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddSalesRegionList()

        Call AddMessage()

        SalesRegionDialog.Close()

        With SalesRegionDialog
            .RegionsID = 0
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesRegionDialog)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshSalesRegionList()

        SalesRegionList.SalesRegionsTableAdapter.Fill(SalesRegionList.MyDataset.SalesRegions)

    End Sub

    ''' <summary>
    ''' Edit a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditSalesRegionList(ByVal i As Integer)

        Call EditRecordMessage()

        SalesRegionDialog.Close()

        With SalesRegionDialog
            .RegionsID = i
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesRegionDialog)

    End Sub

    ''' <summary>
    ''' Clone a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneSalesRegionList(ByVal i As Integer)

        Call CloneRecordMessage()

        SalesRegionDialog.Close()

        With SalesRegionDialog
            .RegionsID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(SalesRegionDialog)

    End Sub

    ''' <summary>
    ''' Delete A record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteSalesRegionList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult
        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim MyRow As MainDataset.SalesRegionsRow
            MyRow = SalesRegionList.MyDataset.SalesRegions.FindByRegionsID(i)
            MyRow.Delete()

            Dim RowsAffected As Integer

            RowsAffected = SalesRegionList.SalesRegionsTableAdapter.Update(SalesRegionList.MyDataset.SalesRegions)


            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshSalesRegionList()

        Return

    End Sub
#End Region

#Region "Sales Status"
    ''' <summary>
    ''' Add a new Record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddSalesStatusList()

        Call AddMessage()

        SalesStatusDialog.Close()

        With SalesStatusDialog
            .SalesStatusID = 0
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesStatusDialog)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshSalesStatusList()

        SalesStatusList.SalesStatusTableAdapter.Fill(SalesStatusList.MyDataset.SalesStatus)

    End Sub

    ''' <summary>
    ''' Edit a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditSalesStatusList(ByVal i As Integer)

        Call EditRecordMessage()

        SalesStatusDialog.Close()

        With SalesStatusDialog
            .SalesStatusID = i
            .DataSource = .MyDataset
        End With

        Call OpenChildForm(SalesStatusDialog)

    End Sub

    ''' <summary>
    ''' Clone a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneSalesStatusList(ByVal i As Integer)

        Call CloneRecordMessage()

        SalesStatusDialog.Close()

        With SalesStatusDialog
            .SalesStatusID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(SalesStatusDialog)

    End Sub

    ''' <summary>
    ''' Delete A record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteSalesStatusList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult
        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim MyRow As MainDataset.SalesStatusRow
            MyRow = SalesStatusList.MyDataset.SalesStatus.FindBySalesStatusID(i)
            MyRow.Delete()

            Dim RowsAffected As Integer

            RowsAffected = SalesStatusList.SalesStatusTableAdapter.Update(SalesStatusList.MyDataset.SalesStatus)


            If RowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record Succesfully deleted"

            Else

                MainMDI.StatusLabel.Text = "Record was not deleted"

            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshSalesStatusList()

        Return

    End Sub

#End Region

#Region "Equipments Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddEquipmentsList()

        Call AddMessage()

        EquipmentsDetail.Close()

        With EquipmentsDetail

            .EquipmentID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(EquipmentsDetail)

    End Sub

    ''' <summary>
    ''' Refresh Equipments list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshEquipmentsList()

        EquipmentsList.EquipmentsTableAdapter.Fill(EquipmentsList.MyDataset.Equipments)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditEquipmentsList(ByVal i As Integer, ByVal DeptID As Integer)

        Call EditRecordMessage()

        EquipmentsDetail.Close()

        With EquipmentsDetail

            .EquipmentID = i
            .DepartmentsID = DeptID
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(EquipmentsDetail)

    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneEquipmentsList(ByVal i As Integer, ByVal DeptID As Integer)

        Call CloneRecordMessage()

        EquipmentsDetail.Close()

        With EquipmentsDetail

            .EquipmentID = i
            .DepartmentsID = DeptID
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With
        Call OpenChildForm(EquipmentsDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteEquipmentsList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim Myrow As MainDataset.EquipmentsRow
            Myrow = EquipmentsList.MyDataset.Equipments.FindByEquipmentID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = EquipmentsList.EquipmentsTableAdapter.Update(EquipmentsList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshEquipmentsList()

        Return

    End Sub

#End Region

#Region "Designations Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddDesignationsList()

        Call AddMessage()

        DesignationsDetail.Close()

        With DesignationsDetail

            .DesignationID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(DesignationsDetail)

    End Sub

    ''' <summary>
    ''' Refresh Designations list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshDesignationsList()

        DesignationsList.DesignationsTableAdapter.Fill(DesignationsList.MyDataset.Designations)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditDesignationsList(ByVal i As Integer)

        Call EditRecordMessage()

        DesignationsDetail.Close()

        With DesignationsDetail

            .DesignationID = i
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(DesignationsDetail)

    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneDesignationsList(ByVal i As Integer)

        Call CloneRecordMessage()

        DesignationsDetail.Close()

        With DesignationsDetail

            .DesignationID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With
        Call OpenChildForm(DesignationsDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteDesignationsList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim Myrow As MainDataset.DesignationsRow
            Myrow = DesignationsList.MyDataset.Designations.FindByDesignationID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = DesignationsList.DesignationsTableAdapter.Update(DesignationsList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshDesignationsList()

        Return

    End Sub

#End Region

#Region "Equipments Control Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddEquipmentscontrolList()

        Call AddMessage()

        EquipmentsControlDetail.Close()

        With EquipmentsControlDetail

            .EquipmentsControlID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(EquipmentsControlDetail)

    End Sub

    ''' <summary>
    ''' Refresh Equipments Control list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshEquipmentsControlList()

        EquipmentsControlList.EquipmentsControlTableAdapter.Fill(EquipmentsControlList.MyDataset.EquipmentsControl)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditEquipmentsControlList(ByVal i As Integer, ByVal EquipmentID As Integer, ByVal EmpID As Integer)

        Call EditRecordMessage()

        EquipmentsControlDetail.Close()

        With EquipmentsControlDetail

            .EquipmentsControlID = i
            .EquipmentID = EquipmentID
            .EmployeeID = EmpID
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(EquipmentsControlDetail)

    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneEquipmentsControlList(ByVal i As Integer, ByVal EquipmentID As Integer, ByVal EmpID As Integer)

        Call CloneRecordMessage()

        EquipmentsControlDetail.Close()

        With EquipmentsControlDetail

            .EquipmentsControlID = i
            .EquipmentID = EquipmentID
            .EmployeeID = EmpID
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(EquipmentsControlDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteEquipmentsControlList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim Myrow As MainDataset.EquipmentsControlRow

            Myrow = EquipmentsControlList.MyDataset.EquipmentsControl.FindByEquipmentsControlID(i)
            Myrow.Delete()

            Dim RowsAffected As Integer = 0

            RowsAffected = EquipmentsControlList.EquipmentsControlTableAdapter.Update(EquipmentsControlList.MyDataset)

            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshEquipmentsControlList()

        Return

    End Sub

#End Region

#Region "Assignments Control Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddAssignmentscontrolList()

        Call AddMessage()

        AssignmentsControlDetail.Close()

        With AssignmentsControlDetail

            .AssmntControlID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(AssignmentsControlDetail)

    End Sub

    ''' <summary>
    ''' Refresh Assignments Control list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshAssignmentsControlList()

        AssignmentsControlList.AssignmentsControlTableAdapter.Fill(AssignmentsControlList.MyDataset.AssignmentsControl)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditAssignmentsControlList(ByVal i As Integer, ByVal EmpID As Integer, ByVal AssmntID As Integer)

        Call EditRecordMessage()

        AssignmentsControlDetail.Close()

        With AssignmentsControlDetail

            .AssmntControlID = i
            .EmployeeID = EmpID
            .AssignmentsID = AssmntID
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(AssignmentsControlDetail)

    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneAssignmentsControlList(ByVal i As Integer, ByVal EmpID As Integer, ByVal AssmntID As Integer)

        Call CloneRecordMessage()

        AssignmentsControlDetail.Close()

        With AssignmentsControlDetail

            .AssmntControlID = i
            .EmployeeID = EmpID
            .AssignmentsID = AssmntID
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With
        Call OpenChildForm(AssignmentsControlDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteAssignmentsControlList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then

            Dim Myrow As MainDataset.AssignmentsControlRow

            Myrow = AssignmentsControlList.MyDataset.AssignmentsControl.FindByAssmentControlID(i)

            Myrow.Delete()

            Dim RowsAffected As Integer = 0

            RowsAffected = AssignmentsControlList.AssignmentsControlTableAdapter.Update(AssignmentsControlList.MyDataset)

            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshAssignmentsControlList()

        Return

    End Sub

#End Region

#Region "Branches Code"

    ''' <summary>
    ''' Add a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddBranchesList()

        Call AddMessage()

        BranchesDetail.Close()

        With BranchesDetail

            .BranchID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(BranchesDetail)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshBranchesList()
        BranchesList.BranchesTableAdapter.Fill(BranchesList.MyDataset.Branches)
    End Sub

    ''' <summary>
    ''' Edit an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditBranchesList(ByVal i As Integer)

        EditRecordMessage()

        BranchesDetail.Close()

        With BranchesDetail

            .BranchID = i
            .DataSource = .MyDataset

        End With
        Call OpenChildForm(BranchesDetail)

    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneBranchesList(ByVal i As Integer)

        CloneRecordMessage()

        BranchesDetail.Close()

        With BranchesDetail

            .BranchID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(BranchesDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteBranchesList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.BranchesRow
            Myrow = BranchesList.MyDataset.Branches.FindByBranchID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = BranchesList.BranchesTableAdapter.Update(BranchesList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshBranchesList()

        Return

    End Sub

#End Region

#Region "Assignments Code"

    ''' <summary>
    ''' Add a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddAssignmentsList()

        Call AddMessage()

        AssignmentsDetail.Close()

        With AssignmentsDetail

            .AssignmentID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(AssignmentsDetail)

    End Sub

    ''' <summary>
    ''' Refresh the form
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshAssignmentsList()
        AssignmentsList.AssignmentsTableAdapter.Fill(AssignmentsList.MyDataset.Assignments)
    End Sub

    ''' <summary>
    ''' Edit an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditAssignmentsList(ByVal i As Integer, ByVal AssmntTypeID As Integer)

        EditRecordMessage()

        AssignmentsDetail.Close()

        With AssignmentsDetail

            .AssignmentID = i
            .AssmntTypeID = AssmntTypeID
            .DataSource = .MyDataset

        End With
        Call OpenChildForm(AssignmentsDetail)

    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneAssignmentsList(ByVal i As Integer, ByVal AssmntTypeID As Integer)

        CloneRecordMessage()

        AssignmentsDetail.Close()

        With AssignmentsDetail

            .AssignmentID = i
            .AssmntTypeID = AssmntTypeID
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(AssignmentsDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteAssignmentsList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.AssignmentsRow
            Myrow = AssignmentsList.MyDataset.Assignments.FindByAssignmentID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = AssignmentsList.AssignmentsTableAdapter.Update(AssignmentsList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshAssignmentsList()

        Return

    End Sub

#End Region

#Region "Leave Type Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddLeaveTypesList()

        Call AddMessage()

        LeaveTypesDetail.Close()

        With LeaveTypesDetail

            .LeaveTypeID = 0
            .Datasource = .MyDataset

        End With

        Call OpenChildForm(LeaveTypesDetail)

    End Sub

    ''' <summary>
    ''' Refresh  list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshLeaveTypesList()
        LeaveTypesList.LeaveTypesTableAdapter.Fill(LeaveTypesList.MyDataset.LeaveTypes)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditLeaveTypesList(ByVal i As Integer)

        Call EditRecordMessage()

        LeaveTypesDetail.Close()

        With LeaveTypesDetail

            .LeaveTypeID = i
            .Datasource = .MyDataset

        End With

        Call OpenChildForm(LeaveTypesDetail)


    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneLeaveTypesList(ByVal i As Integer)

        Call CloneRecordMessage()

        LeaveTypesDetail.Close()

        With LeaveTypesDetail

            .LeaveTypeID = i
            .Datasource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(LeaveTypesDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteLeaveTypesList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.LeaveTypesRow
            Myrow = LeaveTypesList.MyDataset.LeaveTypes.FindByLeaveTypeID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = LeaveTypesList.LeaveTypesTableAdapter.Update(LeaveTypesList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshLeaveTypesList()

        Return

    End Sub

#End Region

#Region "Leave Application Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddLeaveAppList()

        Call AddMessage()

        LeaveAppDetail.Close()

        With LeaveAppDetail

            .LeaveAppID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(LeaveAppDetail)

    End Sub

    ''' <summary>
    ''' Refresh  list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshLeaveAppList()
        LeaveAppList.LeaveAppTableAdapter.Fill(LeaveAppList.MyDataset.LeaveApp)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditLeaveAppList(ByVal i As Integer, ByVal EmpID As Integer, ByVal LTypeID As Integer)

        Call EditRecordMessage()

        LeaveAppDetail.Close()

        With LeaveAppDetail

            .LeaveAppID = i
            .EmployeeID = EmpID
            .LeaveTypeID = LTypeID
            .DataSource = .MyDataset
            .EmpIDComboBox.Enabled = False
            .EmpEditBtn.Enabled = False
        End With

        Call OpenChildForm(LeaveAppDetail)


    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneLeaveAppList(ByVal i As Integer, ByVal EmpID As Integer, ByVal LTypeID As Integer)

        Call CloneRecordMessage()

        LeaveAppDetail.Close()

        With LeaveAppDetail

            .LeaveAppID = i
            .EmployeeID = EmpID
            .LeaveTypeID = LTypeID
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(LeaveAppDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteLeaveAppList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.LeaveAppRow
            Myrow = LeaveAppList.MyDataset.LeaveApp.FindByLeaveAppID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = LeaveAppList.LeaveAppTableAdapter.Update(LeaveAppList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshLeaveAppList()

        Return

    End Sub

#End Region

#Region "Leave code"

    '    ''' <summary>
    '    ''' Adds a new record
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Sub AddLeaveList()

    '        Call AddMessage()

    '        LeaveDetail.Close()

    '        With LeaveDetail

    '            .LeaveID = 0
    '            .DataSource = .MyDataset

    '        End With

    '        Call OpenChildForm(LeaveDetail)

    '    End Sub

    '    ''' <summary>
    '    ''' Refresh  list
    '    ''' </summary>
    '    ''' <remarks></remarks>
    '    Public Sub RefreshLeaveList()

    '        LeaveList.LeaveTableAdapter.Fill(LeaveList.MyDataset.Leave)

    '    End Sub

    '    ''' <summary>
    '    ''' Edit an Existing record
    '    ''' </summary>
    '    ''' <param name="i"></param>
    '    ''' <remarks></remarks>
    '    Public Sub EditLeaveList(ByVal i As Integer)

    '        Call EditRecordMessage()

    '        LeaveDetail.Close()

    '        With LeaveDetail

    '            .LeaveID = i
    '            .DataSource = .MyDataset

    '        End With

    '        Call OpenChildForm(LeaveDetail)


    '    End Sub

    '    ''' <summary>
    '    ''' Clone an existing record
    '    ''' </summary>
    '    ''' <param name="i"></param>
    '    ''' <remarks></remarks>
    '    Public Sub CloneLeaveList(ByVal i As Integer)

    '        Call CloneRecordMessage()

    '        LeaveDetail.Close()

    '        With LeaveDetail

    '            .LeaveID = i
    '            .DataSource = .MyDataset
    '            .CloneCheckBox.Checked = True

    '        End With

    '        Call OpenChildForm(LeaveDetail)

    '    End Sub

    '    ''' <summary>
    '    ''' Delete a record
    '    ''' </summary>
    '    ''' <param name="i"></param>
    '    ''' <remarks></remarks>
    '    Public Sub DeleteLeaveList(ByVal i As Integer)

    '        Call DeleteRecordMessage()

    '        Dim Result As DialogResult

    '        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
    '        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

    '        If Result = DialogResult.Yes Then
    '            Dim Myrow As MainDataset.LeaveRow
    '            Myrow = LeaveList.MyDataset.Leave.FindByLeaveID(i)
    '            Myrow.Delete()
    '            Dim RowsAffected As Integer = 0
    '            RowsAffected = LeaveList.LeaveTableAdapter.Update(LeaveList.MyDataset)
    '            If RowsAffected > 0 Then
    '                MainForm.MainStatusLabel.Text = "Record Succesfully deleted"
    '            Else
    '                MainForm.MainStatusLabel.Text = "Record was not deleted"
    '            End If
    '        Else

    '            MainForm.MainStatusLabel.Text = "Operation Aborted"

    '        End If

    '        Call RefreshLeaveList()

    '        Return

    '    End Sub

#End Region

#Region "Pay Grade Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddPayGradesList()

        Call AddMessage()

        PayGradesDetail.Close()

        With PayGradesDetail

            .PayGradeID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(PayGradesDetail)

    End Sub

    ''' <summary>
    ''' Refresh  list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshPayGradesList()

        PayGradesList.PayGradesTableAdapter.Fill(PayGradesList.MyDataset.PayGrades)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditPayGradesList(ByVal i As Integer)

        Call EditRecordMessage()

        PayGradesDetail.Close()

        With PayGradesDetail

            .PayGradeID = i
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(PayGradesDetail)


    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub ClonePayGradesList(ByVal i As Integer)

        Call CloneRecordMessage()

        PayGradesDetail.Close()

        With PayGradesDetail

            .PayGradeID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(PayGradesDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeletePayGradesList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.PayGradesRow
            Myrow = PayGradesList.MyDataset.PayGrades.FindByPayGradeID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = PayGradesList.PayGradesTableAdapter.Update(PayGradesList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If

        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshPayGradesList()

        Return

    End Sub

#End Region

#Region "Termination Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddTerminationList()

        Call AddMessage()

        TerminationDetail.Close()

        With TerminationDetail

            .TerminationID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(TerminationDetail)

    End Sub

    ''' <summary>
    ''' Refresh  list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshTerminationList()
        TerminationList.TerminationTableAdapter.Fill(TerminationList.MyDataset.Termination)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditTerminationList(ByVal i As Integer, ByVal EmployeeID As Integer)

        Call EditRecordMessage()

        TerminationDetail.Close()

        With TerminationDetail

            .TerminationID = i
            .EmployeeID = EmployeeID
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(TerminationDetail)


    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneTerminationList(ByVal i As Integer)

        Call CloneRecordMessage()

        TerminationDetail.Close()

        With TerminationDetail

            .TerminationID = i
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(TerminationDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteTerminationList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.TerminationRow
            Myrow = TerminationList.MyDataset.Termination.FindByTerminationID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = TerminationList.TerminationTableAdapter.Update(TerminationList.MyDataset)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshTerminationList()

        Return

    End Sub

#End Region

#Region "Vacancy application Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddVacancyAppList()

        Call AddMessage()

        VacancyAppDetail.Close()

        With VacancyAppDetail

            .EmployeeID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(VacancyAppDetail)

    End Sub

    ''' <summary>
    ''' Refresh  list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshVacancyAppList()

        VacancyAppList.EmployeeTableAdapter.Fill(VacancyAppList.MyDataset.Employee)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditVacancyAppList(ByVal i As Integer, ByVal VacancyID As Integer)

        Call EditRecordMessage()

        VacancyAppDetail.Close()

        With VacancyAppDetail

            .EmployeeID = i
            .VacancyID = VacancyID
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(VacancyAppDetail)

    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneVacancyAppList(ByVal i As Integer, ByVal VacancyID As Integer)

        Call EditRecordMessage()

        VacancyAppDetail.Close()

        With VacancyAppDetail

            .EmployeeID = i
            ' .VacancyID = VacancyID
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(VacancyAppDetail)


    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteVacancyAppList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.EmployeeRow
            Myrow = VacancyAppList.MyDataset.Employee.FindByEmployeeID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = VacancyAppList.EmployeeTableAdapter.Update(VacancyAppList.MyDataset)

            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshVacancyAppList()

        Return

    End Sub

#End Region

#Region "Vacancy Code"

    ''' <summary>
    ''' Adds a new record
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub AddVacancyList()

        Call AddMessage()

        VacancyDetail.Close()

        With VacancyDetail

            .VacancyID = 0
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(VacancyDetail)

    End Sub

    ''' <summary>
    ''' Refresh  list
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RefreshVacancyList()

        VacancyList.VacancyTableAdapter.Fill(VacancyList.MyDataset.Vacancy)

    End Sub

    ''' <summary>
    ''' Edit an Existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub EditVacancyList(ByVal i As Integer, ByVal BranchID As Integer, ByVal DeptID As Integer)

        Call EditRecordMessage()

        VacancyDetail.Close()

        With VacancyDetail

            .VacancyID = i
            .BranchID = BranchID
            .DepartmentID = DeptID
            .DataSource = .MyDataset

        End With

        Call OpenChildForm(VacancyDetail)


    End Sub

    ''' <summary>
    ''' Clone an existing record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub CloneVacancyList(ByVal i As Integer, ByVal BranchID As Integer, ByVal DeptID As Integer)

        Call CloneRecordMessage()

        VacancyDetail.Close()

        With VacancyDetail

            .VacancyID = i
            .BranchID = BranchID
            .DepartmentID = DeptID
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(VacancyDetail)

    End Sub

    ''' <summary>
    ''' Delete a record
    ''' </summary>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Public Sub DeleteVacancyList(ByVal i As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataset.VacancyRow
            Myrow = VacancyList.MyDataset.Vacancy.FindByVacancyID(i)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = VacancyList.VacancyTableAdapter.Update(VacancyList.MyDataset)

            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshVacancyAppList()

        Return

    End Sub

#End Region

#Region "Baptism Status"

    Public Sub AddBaptismStatus()

        Call AddMessage()

        'close the dialog form to reopen it again
        BaptismStatusDialog.Close()

        With BaptismStatusDialog
            .DataSource = .MyDataSet
            .MyID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(BaptismStatusDialog)

    End Sub

    Public Sub EditBaptismStatus(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        BaptismStatusDialog.Close()

        With BaptismStatusDialog

            .DataSource = .MyDataSet
            .MyID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(BaptismStatusDialog)

    End Sub

    Public Sub CloneBaptismStatus(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        BaptismStatusDialog.Close()

        With BaptismStatusDialog

            .DataSource = .MyDataSet
            .MyID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(BaptismStatusDialog)

    End Sub

    Public Sub DeleteBaptismStatus(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New BaptismStatusList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Baptism Status?  " & _
        "You cannot undo once deleted.", _
        "Delete Baptism Status", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try

                'Call delete record
                frm.BaptismStatusTableAdapter.Fill(frm.MyDataSet.BaptismStatus)
                Dim MyRow As MainDataSet.BaptismStatusRow
                MyRow = frm.MyDataSet.BaptismStatus.FindByBaptismStatusID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.BaptismStatusTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Baptism Status."
                End If

                Call RefreshBaptismStatusList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Baptism Status: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshBaptismStatusList()

        BaptismStatusList.BaptismStatusTableAdapter.Fill(BaptismStatusList.MyDataSet.BaptismStatus)

    End Sub

#End Region

#Region "Conversion Status"

    Public Sub AddConversionStatus()

        Call AddMessage()

        'close the dialog form to reopen it again
        ConversionStatusDialog.Close()

        With ConversionStatusDialog
            .DataSource = .MyDataSet
            .MyID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(ConversionStatusDialog)

    End Sub

    Public Sub EditConversionStatus(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        ConversionStatusDialog.Close()

        With ConversionStatusDialog

            .DataSource = .MyDataSet
            .MyID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(ConversionStatusDialog)

    End Sub

    Public Sub CloneConversionStatus(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        ConversionStatusDialog.Close()

        With ConversionStatusDialog

            .DataSource = .MyDataSet
            .MyID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(ConversionStatusDialog)

    End Sub

    Public Sub DeleteConversionStatus(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New ConversionStatusList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Conversion Status?  " & _
        "You cannot undo once deleted.", _
        "Delete Conversion Status", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                frm.ConversionStatusTableAdapter.Fill(frm.MyDataSet.ConversionStatus)
                Dim MyRow As MainDataSet.ConversionStatusRow
                MyRow = frm.MyDataSet.ConversionStatus.FindByConversionStatusID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.ConversionStatusTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Conversion Status."
                End If

                Call RefreshConversionStatusList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Conversion Status: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshConversionStatusList()

        ConversionStatusList.ConversionStatusTableAdapter.Fill(ConversionStatusList.MyDataSet.ConversionStatus)

    End Sub

#End Region


#Region "Charge Criteria"

    Public Sub AddChargePer()

        Call AddMessage()

        'close the dialog form to reopen it again
        ChargePerDialog.Close()

        With ChargePerDialog
            .DataSource = .MyDataSet
            .MyID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(ChargePerDialog)

    End Sub

    Public Sub EditChargePer(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        ChargePerDialog.Close()

        With ChargePerDialog

            .DataSource = .MyDataSet
            .MyID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(ChargePerDialog)

    End Sub

    Public Sub CloneChargeper(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        ChargePerDialog.Close()

        With ChargePerDialog

            .DataSource = .MyDataSet
            .MyID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(ChargePerDialog)

    End Sub

    Public Sub DeleteChargePer(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New ChargePerList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current charge criteria?  " & _
        "You cannot undo once deleted.", _
        "Delete Conversion Status", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                frm.ChargePerTableAdapter.Fill(frm.MyDataSet.ChargePer)
                Dim MyRow As MainDataSet.ChargePerRow
                MyRow = frm.MyDataSet.ChargePer.FindByChargePerID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.ChargePerTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Charge Criteria."
                End If

                Call RefreshChargePerList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Charge criteria: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshChargePerList()

        ChargePerList.ChargePerTableAdapter.Fill(ChargePerList.MyDataSet.ChargePer)

    End Sub

#End Region

#Region "Ministry"

    Public Sub AddMinistry()

        Call AddMessage()

        'close the dialog form to reopen it again
        MinistryDialog.Close()

        With MinistryDialog
            .DataSource = .MyDataSet
            .MyID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(MinistryDialog)

    End Sub

    Public Sub EditMinistry(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        MinistryDialog.Close()

        With MinistryDialog

            .DataSource = .MyDataSet
            .MyID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(MinistryDialog)

    End Sub

    Public Sub CloneMinistry(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        MinistryDialog.Close()

        With MinistryDialog

            .DataSource = .MyDataSet
            .MyID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(MinistryDialog)

    End Sub

    Public Sub DeleteMinistry(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New MinistryList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Ministry?  " & _
        "You cannot undo once deleted.", _
        "Delete Ministry", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                frm.MinistryTableAdapter.Fill(frm.MyDataSet.Ministry)
                Dim MyRow As MainDataSet.MinistryRow
                MyRow = frm.MyDataSet.Ministry.FindByMinistryID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.MinistryTableAdapter.Update(frm.MyDataSet.Ministry)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Ministry."
                End If

                Call RefreshMinistryList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Ministry: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshMinistryList()

        MinistryList.MinistryTableAdapter.Fill(MinistryList.MyDataSet.Ministry)

    End Sub

#End Region

#Region "Member Type"

    Public Sub AddMemberType()

        Call AddMessage()

        'close the dialog form to reopen it again
        MemberTypeDialog.Close()

        With MemberTypeDialog
            .DataSource = .MyDataSet
            .MyID = 0
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False
        End With

        Call OpenChildForm(MemberTypeDialog)

    End Sub

    Public Sub EditMemberType(ByVal MyID As Integer)

        'if a list exists and a row is selected, start editing
        Call EditRecordMessage()

        'close the dialog form to reopen it again
        MemberTypeDialog.Close()

        With MemberTypeDialog

            .DataSource = .MyDataSet
            .MyID = MyID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(MemberTypeDialog)

    End Sub

    Public Sub CloneMemberType(ByVal myID As Integer)

        'if a list exists and a row is selected, start editing
        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        MemberTypeDialog.Close()

        With MemberTypeDialog

            .DataSource = .MyDataSet
            .MyID = myID
            'reset to NOT Clone, in case clone had been run before
            .CloneCheckBox.Checked = True

        End With

        Call OpenChildForm(MemberTypeDialog)

    End Sub

    Public Sub DeleteMemberType(ByVal myID As Integer)

        'if a list exists and a row is selected, start deleting
        MainMDI.StatusLabel.Text = "Deleting record ... "

        Dim frm As New MemberTypeList
        Dim result As DialogResult

        result = MessageBox.Show("Are you sure you want to delete the current Member Type?  " & _
        "You cannot undo once deleted.", _
        "Delete Member Type", _
        MessageBoxButtons.YesNo, _
        MessageBoxIcon.Question, _
        MessageBoxDefaultButton.Button2)

        If result = Windows.Forms.DialogResult.Yes Then
            Try
                'Call delete record
                frm.MemberTypeTableAdapter.Fill(frm.MyDataSet.MemberType)
                Dim MyRow As MainDataSet.MemberTypeRow
                MyRow = frm.MyDataSet.MemberType.FindByMemberTypeID(myID)

                MyRow.Delete()

                Dim rowsAffected As Integer = 0
                rowsAffected = frm.MemberTypeTableAdapter.Update(frm.MyDataSet)

                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record deleted successfully."
                Else
                    MainMDI.StatusLabel.Text = "Problem deleting Member Type."
                End If

                Call RefreshMemberTypeList()

            Catch ex As Exception
                MessageBox.Show("Problem deleting Member Type: " & ex.Message)
            End Try
        Else
            MainMDI.StatusLabel.Text = "Delete record operation cancelled"
        End If


    End Sub

    Public Sub RefreshMemberTypeList()

        MemberTypeList.MemberTypeTableAdapter.Fill(MemberTypeList.MyDataSet.MemberType)

    End Sub

#End Region

#Region "Leave"

    Public Sub AddLeave()

        Call AddMessage()
        'close the dialog form to reopen it again
        LeaveDetail.Close()

        With LeaveDetail

            .LeaveID = 0
            .DataSource = .MyDataset
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(LeaveDetail)

    End Sub

    Public Sub EditLeave(ByVal myID As Integer)

        Call EditRecordMessage()

        'close the dialog form to reopen it again
        LeaveDetail.Close()

        With LeaveDetail

            .DataSource = .MyDataset
            .LeaveID = myID
            .CloneCheckBox.Checked = False

        End With

        Call OpenChildForm(LeaveDetail)

    End Sub

    Public Sub CloneLeave(ByVal myID As Integer)

        Call CloneRecordMessage()

        'close the dialog form to reopen it again
        LeaveDetail.Close()

        With LeaveDetail

            .DataSource = .MyDataset
            .LeaveID = myID
            .CloneCheckBox.Checked = True
        End With

        Call OpenChildForm(LeaveDetail)

    End Sub

    Public Sub DeleteLeave(ByVal myID As Integer)

        Call DeleteRecordMessage()

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = DialogResult.Yes Then
            Dim Myrow As MainDataSet.LeaveRow
            Myrow = LeaveList.MyDataSet.Leave.FindByLeaveID(myID)
            Myrow.Delete()
            Dim RowsAffected As Integer = 0
            RowsAffected = LeaveList.LeaveTableAdapter.Update(LeaveList.MyDataSet)
            If RowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record Succesfully deleted"
            Else
                MainMDI.StatusLabel.Text = "Record was not deleted"
            End If
        Else

            MainMDI.StatusLabel.Text = "Operation Aborted"

        End If

        Call RefreshLeaveList()

        Return



    End Sub

    Public Sub RefreshLeaveList()
        LeaveList.LeaveTableAdapter.Fill(LeaveList.MyDataSet.Leave)
        LeaveList.LeaveAppTableAdapter.Fill(LeaveList.MyDataSet.LeaveApp)
    End Sub

#End Region

End Module
