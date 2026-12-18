Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class AccountsDialog

#Region "General Declaration"

    Private _accountID As Integer
    Private _SubaccountID As Integer
    Private _accountTypeID As Integer
    Private _taxID As Integer
    Private _currencyID As Integer

    Dim count As Integer = 0
    Dim Currcount As Integer = 0
    Dim ValTaxID As Integer = 0
    Dim ValCurrID As Integer = 0


    Dim SubAcCount As Integer = 0
    Dim TaxCount As Integer = 0
    
    Dim frmShown As Boolean = True
    Dim frmClosing As Boolean = False
    Dim _PymtID As Integer

#End Region

#Region "Journal"

    'Journal
    Dim jisNew As Boolean = True
    Dim jmyJID As Integer
    Dim jdtd As Date = Date.Today()
    Dim jjNo As String = "Ac/Open/Bal "
    Dim jPONo As String = ""
    Dim jchqNo As String = ""
    Dim jttpID As Integer = 16 'Capital
    Dim jactID As Integer
    Dim jmainActID As Integer
    Dim jundepGp As Boolean = False
    Dim jdepTo As Boolean = True
    Dim jdepToID As Integer = 0
    Dim jDrCrID As Integer
    Dim jtAmt As Double = 0.0
    Dim jsuppID As Integer = 0
    Dim jcustID As Integer = 0
    Dim jtenID As Integer = 0
    Dim jlldID As Integer = 0
    Dim jamtpd As Double = 0.0
    Dim jbal As Double = 0.0
    Dim jamtdue As Double = 0.0
    Dim jcredits As Double = 0.0
    Dim jpymt As Double = 0.0
    Dim jnameID As Integer
    Dim jtblID As Integer = 5
    Dim jtblName As String = "Account"
    Dim jclsID As Integer = 1
    Dim jpymthID As Integer
    Dim jaddress As String = ""
    Dim jmemo As String = ""
    Dim jcusMsg As String = ""
    Dim jbillRcd As Boolean = False
    Dim jbilled As Boolean = False
    Dim jcredit As Boolean = False
    Dim jincVAT As Boolean = False
    Dim jtoPrint As Boolean = False
    Dim junDep As Boolean = False
    Dim jdelvd As Boolean = True
    Dim jpaid As Boolean = False
    Dim jvoid As Boolean = False
    Dim jrefund As Boolean = False
    Dim jrefunded As Boolean = False
    Dim jreconciled As Boolean = False
    Dim jopening As Boolean = False
    Dim jposted As Boolean = True
    Dim jactive As Boolean = True
    Dim jFYclose As Boolean = False
    Dim jConvJID As Integer = 0
    Dim jConv As Boolean = False
    Dim jExchRate As Double = 1.0
    Dim jlinkedto As Integer = 0
    Dim jCurr As Integer = 0
    Dim isForeign As Boolean = False

    'BS
    Dim jmyBSID As Integer = 0
    Dim jjID As Integer
    Dim jitemID As Integer = 0
    Dim jdesc As String = ""
    Dim jquan As Double = 0.0
    Dim jrate As Double = 0.0
    Dim jamt As Double = 0.0
    Dim jtaxID As Integer = 0
    Dim jtaxAmt As Double
    Dim jItmactID As Integer = 0

    'ActPost
    Dim jjBSID As Integer
    Dim jjPLID As Integer
    Dim jdated As Date = Date.Today()
    Dim jPostactID As Integer
    Dim jrtnOwner As Integer
    Dim jrtnUnit As Integer

    Dim jInvNewID As Integer
    Dim jPayNewID As Integer
    Dim jRefNo As String
    Dim jInvNo As String

#End Region

    Dim NewAccountID As Integer
    Dim Pymtcount As Integer

    Dim f As New FillClass

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadPymtMethodList()

        Dim item As ListItem 'this is a class file
        Pymtcount = 0

        Dim myRow As MainDataSet.LetterRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.LetterTableAdapter.Fill(Me.MyDataSet.Letter)

            Me.PymtMethodIDComboBox.Items.Clear()
            Me.PymtMethodIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Letter

                item = New ListItem(myRow.Letter.Trim, myRow.LetterID)

                Pymtcount += 1

                If myRow.LetterID = _PymtID Then
                    selIndex = Pymtcount
                End If


                Me.PymtMethodIDComboBox.Items.Add(item)

            Next

            'Me.PymtMethodIDComboBox.Items.Add("   - - -   ")
            'Me.PymtMethodIDComboBox.Items.Add("Add a new Payment Method...")
            Me.PymtMethodIDComboBox.EndUpdate()

            If _PymtID > 0 Then
                Me.PymtMethodIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.PymtMethodIDComboBox.SelectedIndex = 0
                ' Me.PymtMethodIDComboBox.Text = "-Select Payment Method-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentPymtMethodID() As Integer
        If Me.PymtMethodIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.PymtMethodIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property PymtMethodID() As Integer
        Get
            Return _PymtID
        End Get
        Set(ByVal value As Integer)
            _PymtID = value
        End Set
    End Property

    Public Property AccountID() As Integer
        Get
            Return _accountID
        End Get
        Set(ByVal value As Integer)
            _accountID = value
        End Set
    End Property

    Public Property SubAccountID() As Integer
        Get
            Return _SubaccountID
        End Get
        Set(ByVal value As Integer)
            _SubaccountID = value
        End Set
    End Property

    Public Property AccountTypeID() As Integer
        Get
            Return _accountTypeID
        End Get
        Set(ByVal value As Integer)
            _accountTypeID = value
        End Set
    End Property

    Public Property TaxID() As Integer
        Get
            Return _taxID
        End Get
        Set(ByVal value As Integer)
            _taxID = value
        End Set
    End Property

    Public Property CurrencyID() As Integer
        Get
            Return _currencyID
        End Get
        Set(ByVal value As Integer)
            _currencyID = value
        End Set
    End Property

#End Region

    Private Sub AccountsDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Dim valItemID As Integer = 1
    Dim ValFundTypeID As Integer = 1
    Dim ValBAnkID As Integer = 2
    Dim ExistingJournalID As Integer = 0
    Private Sub AccountsDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.LetterTableAdapter.Fill(Me.MyDataSet.Letter)

        '        Creating a new account:
        'Opening balance and opening balance date appear
        '        Editing account
        'Opening balance and opening balance date don’t appear
        '        Account types
        'Bank Account types: all fields appear
        'Account types: non-posting account type should not appear in the drop down
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)

        Dim valisToRemit As Boolean = False

        If _accountID > 0 Then

            'fill tableadapter 
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            With Me.AccountsBindingSource

                .DataSource = MyDataSet
                .DataMember = "Accounts"
                .Filter = "AccountID = " & _accountID.ToString()
                .ResetBindings(True)

            End With

            'Check if there's an Opening Balance first
            Dim Gp As DataTable = Nothing
            Dim rows As Integer = 0
            Dim JournalIDs As Integer = 0
            Gp = GetDataTable("ActPosting", "*", {"AccountID = " & _accountID, "TransTypeID = 17"})
            If IsNothing(Gp) OrElse Gp.Rows.Count = 0 Then

            End If
            rows = Gp.Rows.Count

            For g As Integer = 0 To rows - 1
                JournalIDs = Gp.Rows(g)("JournalID")
                ExistingJournalID = JournalIDs
                Exit For
            Next

            If JournalIDs > 0 Then
                Me.OpeningBalLabel.Visible = True
                Me.OpeningBalTextBox.Visible = True
                Me.BalDateDateTimePicker.Visible = True
                Me.BalDateLabel.Visible = True


            Else
                Me.OpeningBalLabel.Visible = True
                Me.OpeningBalTextBox.Visible = True
                Me.BalDateDateTimePicker.Visible = True
                Me.BalDateLabel.Visible = True


            End If

            Dim MyID As Integer = _accountID

            If Me.ReservedAcCheckBox.Checked Then 'Reserved Accounts
                Me.AccountTypeIDComboBox.Enabled = False
            Else 'User Defined accounts
                Me.AccountTypeIDComboBox.Enabled = True
            End If
            valItemID = GetFieldVal("Accounts", "ItemID", "AccountID = " & _accountID)
            valisToRemit = GetFieldVal("Accounts", "isRemitted", "AccountID = " & _accountID)
            ValFundTypeID = GetFieldVal("Accounts", "FundTypeID", "AccountID = " & _accountID)

            Me.isToRemitCheckBox.Checked = valisToRemit


        Else
            If _accountTypeID > 0 Then
                Me.AccountTypeIDComboBox.SelectedValue = _accountTypeID
            End If

        End If

        If Me.AccountTypeIDComboBox.SelectedValue <> Nothing Then
            Call AcFieldsDisplay(Me.AccountTypeIDComboBox.SelectedValue)
        End If

        If SubAccountCheckBox.Checked = True Then
            MainAccountComboBox.Enabled = True
        Else
            MainAccountComboBox.Enabled = False
            MainAccountComboBox.Text = "None"
        End If

        If Me.AccountTypeIDComboBox.SelectedValue <> Nothing Then
            Me.MainAccountsBindingSource.Filter = "CompanyID =" & MyCompanyID & "And AccountTypeID = " & Me.AccountTypeIDComboBox.SelectedValue
        Else
            Me.MainAccountsBindingSource.Filter = "AccountTypeID = " & 0
        End If

        Me.MainAccountsBindingSource.ResetBindings(True)

        If Me.SubAccountCheckBox.Checked = True Then
            Me.MainAccountComboBox.Enabled = True
        Else
            Me.MainAccountComboBox.Enabled = False
            Me.MainAccountComboBox.SelectedIndex = -1
            Me.MainAccountComboBox.Text = ""
        End If

        _PymtID = ValFundTypeID

        Call LoadTaxList()
        Call LoadCurrencyList()
        Call LoadPymtMethodList()

        f.FillCombo(Me.ItemIDComboBox, "Items", "ItemID", valItemID, "ItemName", "ItemTypeID = 1", False, True, True, "FundType")
        f.FillCombo(Me.BankIDComboBox, "Accounts", "AccountID", ValBAnkID, "Account", "AccountTYpeID = 6", False, True, True, "Bank")
        f.FillCombo(Me.FundTrustIDComboBox, "Accounts", "AccountID", 0, "Account", "AccountTYpeID = 5", False, True, True, "TrustFund")

        If Me.ForeignCheckBox.Checked = True Then

            Me.CurrencyIDComboBox.Enabled = True
            Me.EditCurrButton.Enabled = True
            'Me.ExchangeRateTextBox.ReadOnly = False
            'Me.ExchangeRateTextBox.Visible = True
            'Me.ExchangeRateLabel.Visible = True

            If _accountID = 0 Then
                Me.CurrencyIDComboBox.SelectedIndex = -1
                Me.CurrencyIDComboBox.Text = "-Select Currency-"
            End If

        Else

            Me.CurrencyIDComboBox.Enabled = False
            Me.EditCurrButton.Enabled = False
            Me.CurrencyIDComboBox.SelectedIndex = -1
            Me.CurrencyIDComboBox.Text = ""
            'Me.ExchangeRateTextBox.Text = 1
            'Me.ExchangeRateTextBox.ReadOnly = True
            'Me.ExchangeRateTextBox.BackColor = Color.Silver
            'Me.ExchangeRateTextBox.Visible = False
            'Me.ExchangeRateLabel.Visible = False

        End If

        '  FormatMe(Me.ExchangeRateTextBox)
        FormatMe(Me.OpeningBalTextBox)

        'Me.ExchangeRateTextBox.Visible = False
        'Me.ExchangeRateLabel.Visible = False
        If Not LoginGroupID = 99 Then
            Me.SaveButton.Enabled = False
            MainMDI.StatusLabel.Text = "Contact System Admin to make any changes...."
        End If

    End Sub

#Region "Account Buttons"


    Private Sub GetCurrentIDs()

        If Me.TaxIDComboBox.SelectedIndex > -1 And Me.TaxIDComboBox.SelectedIndex < count Then
            ValTaxID = GetCurrentTaxID()
        End If

        If Me.CurrencyIDComboBox.SelectedIndex > -1 And Me.CurrencyIDComboBox.SelectedIndex < Currcount Then
            ValCurrID = GetCurrentCurrencyID()
        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        FormatMe(Me.OpeningBalTextBox)

        If AccountsValidate() = True Then

            Dim m_TypedDataSet As New TypedDataset
            m_TypedDataSet = New TypedDataset

            'Call procedure to get IDs
            Call GetCurrentIDs()

            Dim ActTypID As Integer = AccountTypeIDComboBox.SelectedValue
            Dim isRemit As Boolean = False
            Dim isPOstEdit As Boolean = False




            Call SelectAcType(ActTypID)

            'Populate values to save to the account posting
            jdtd = Me.BalDateDateTimePicker.Value
            JournDate = jdtd
            JournMemo = Me.AccountTextBox.Text & " Opening balance as on " & JournDate
            JournMemo = Me.AccountTextBox.Text & " Opening balance as on " & JournDate

            JournAmount = Me.OpeningBalTextBox.Text
            _OBPosting = True
            _OBClosedFY = False
            JFYClosed = False

            Dim MyRow As MainDataSet.AccountsRow

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _accountID = 0
            End If

            'check if it is a new record or edit
            If _accountID = 0 Then 'new record

                _JournActID = 0

                MyRow = MyDataSet.Accounts.NewAccountsRow()

                With MyRow

                    .AccountTypeID = Me.AccountTypeIDComboBox.SelectedValue
                    .AccountNo = Me.AccountNoTextBox.Text
                    .Account = Me.AccountTextBox.Text

                    'Currency Details
                    .Foreign = Me.ForeignCheckBox.Checked
                    ' .ExchangeRate = Me.ExchangeRateTextBox.Text
                    '  ExRate = Me.ExchangeRateTextBox.Text
                    isForeign = Me.ForeignCheckBox.Checked

                    If Me.ForeignCheckBox.Checked = True Then
                        .CurrencyID = GetCurrentCurrencyID()
                        FCurrencyID = GetCurrentCurrencyID()
                    Else
                        .CurrencyID = 1
                        FCurrencyID = 1
                    End If

                    If SubAccountCheckBox.Checked = True Then
                        If Me.MainAccountComboBox.SelectedValue >= 1 Then
                            .SubAccount = Me.SubAccountCheckBox.Checked
                            .MainAccount = Me.MainAccountComboBox.SelectedValue
                        Else
                            .MainAccount = 0
                            .SubAccount = False
                        End If
                    Else
                        .MainAccount = 0
                        .SubAccount = False
                    End If

                    .Active = Me.OtherListsAccountsActiveCheckBox.Checked
                    .Description = Me.DescriptionTextBox.Text
                    .BankAcNo = Me.BankAcNoTextBox.Text
                    .OpeningBal = CDec(Me.OpeningBalTextBox.Text)

                    'get the id of the account you are creating
                    'populate all the Journal and AcPosting fields
                    'if it is an asset, Dr Ac, Cr Equity
                    'if it is an liability, Cr Ac, Cr Equity
                    'if it is an equity, Cr Ac, Cr Equity
                    'transtype = 16: capitalisation

                    .BalDate = Me.BalDateDateTimePicker.Value.Date
                    .Bank = Me.BankTextBox.Text
                    .Notes = Me.NotesTextBox.Text

                    If Me.TaxIDComboBox.Visible = False Then
                        .TaxID = 1
                    Else
                        If ValTaxID = 0 Then
                            .TaxID = 1
                        Else
                            .TaxID = ValTaxID
                        End If
                    End If

                    .ReservedAc = False
                    .CompanyID = MyCompanyID 'Active Company
                    .LastEdited = Date.Now()

                End With

                MyDataSet.Accounts.AddAccountsRow(MyRow)

                Try

                    Dim rowsAffected As Integer = 0
                    rowsAffected = Me.AccountsTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then
                        MainMDI.StatusLabel.Text = "New record successfully added."

                        'Call RefreshAccountList()
                        'Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

                    Else
                        MainMDI.StatusLabel.Text = "Problem updating Record."
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem updating Account: " & ex.Message)
                End Try

                NewAccountID = m_TypedDataSet.GetAccountNewID
                JournNameID = m_TypedDataSet.GetAccountNewID
                JournAccountID1 = m_TypedDataSet.GetAccountNewID


                Select Case JournActBSTyp

                    Case 1, 2, 3 '1:Asset; 2:Liability; 3; Equity

                        'Post only if  Bal is > 0
                        If Me.OpeningBalTextBox.Text <> 0 Then
                            'call the journal saving procedure
                            Call CreateDeposits(JournMemo, JournAmount, ActTypID)
                        End If

                End Select

                Dim ks As Integer = UpdateFieldVal("Accounts", "AccountID", NewAccountID, "isRemitted = " & isRemit)
                ks = UpdateFieldVal("Accounts", "AccountID", NewAccountID, "ItemID = " & f.SelectedID(Me.ItemIDComboBox))
                ks = UpdateFieldVal("Accounts", "AccountID", NewAccountID, "FundTypeID = " & GetCurrentPymtMethodID())
                ks = UpdateFieldVal("Accounts", "AccountID", NewAccountID, "FundTypeID = " & 1) 'Make it by Default Local Funds

            Else 'editing

                MyRow = MyDataSet.Accounts.FindByAccountID(_accountID)

                With MyRow

                    .BeginEdit()

                    .AccountTypeID = Me.AccountTypeIDComboBox.SelectedValue
                    .AccountNo = Me.AccountNoTextBox.Text
                    .Account = Me.AccountTextBox.Text

                    'Currency Details
                    .Foreign = Me.ForeignCheckBox.Checked
                    '.ExchangeRate = Me.ExchangeRateTextBox.Text
                    'ExRate = Me.ExchangeRateTextBox.Text
                    isForeign = Me.ForeignCheckBox.Checked

                    If Me.ForeignCheckBox.Checked = True Then
                        .CurrencyID = GetCurrentCurrencyID()
                    Else
                        .CurrencyID = 0
                    End If

                    If SubAccountCheckBox.Checked = True Then
                        If Me.MainAccountComboBox.SelectedValue <> Nothing Then
                            .SubAccount = Me.SubAccountCheckBox.Checked
                            .MainAccount = Me.MainAccountComboBox.SelectedValue
                        Else
                            .SubAccount = False
                            .MainAccount = 0
                        End If
                    Else
                        .SubAccount = False
                        .MainAccount = 0
                    End If

                    .Active = Me.OtherListsAccountsActiveCheckBox.Checked

                    .Description = Me.DescriptionTextBox.Text
                    .BankAcNo = Me.BankAcNoTextBox.Text
                    '.OpeningBal = Me.OpeningBalTextBox.Text
                    '.BalDate = Me.BalDateDateTimePicker.Value
                    .Bank = Me.BankTextBox.Text
                    .Notes = Me.NotesTextBox.Text

                    If Me.TaxIDComboBox.Visible = False Then
                        .TaxID = 1
                    Else
                        If ValTaxID = 0 Then
                            .TaxID = 1
                        Else
                            .TaxID = ValTaxID
                        End If
                    End If

                    .CompanyID = MyCompanyID 'Active Company
                    .LastEdited = Date.Now()

                    .EndEdit()

                End With

                Try
                    Dim rowsAffected As Integer = 0
                    rowsAffected = Me.AccountsTableAdapter.Update(Me.MyDataSet)
                    isRemit = Me.isToRemitCheckBox.Checked

                    If rowsAffected > 0 Then
                        MainMDI.StatusLabel.Text = "Edit record operation successful."
                        Dim ks As Integer = UpdateFieldVal("Accounts", "AccountID", _accountID, "isRemitted = " & isRemit)

                        ks = UpdateFieldVal("Accounts", "AccountID", _accountID, "ItemID = " & f.SelectedID(Me.ItemIDComboBox))

                        'ks = UpdateFieldVal("Accounts", "AccountID", _accountID, "FundTypeID = " & GetCurrentPymtMethodID())

                        NewAccountID = _accountID
                        JournNameID = _accountID
                        JournAccountID1 = _accountID



                        If _accountID > 0 Then

                            'Check if there's an Opening Balance first
                            Dim Gp As DataTable = Nothing
                            Dim rows As Integer = 0
                            Dim JournalIDs As Integer = 0
                            Gp = GetDataTable("ActPosting", "*", {"AccountID = " & _accountID, "TransTypeID = 16"})
                            If IsNothing(Gp) OrElse Gp.Rows.Count = 0 Then

                            End If
                            rows = Gp.Rows.Count

                            For g As Integer = 0 To rows - 1
                                JournalIDs = Gp.Rows(g)("JournalID")
                                ExistingJournalID = JournalIDs
                                Exit For
                            Next

                            If ExistingJournalID > 0 Then
                                Dim response As DialogResult = MessageBox.Show("The account you've selected already has an opening balance recorded." & vbCrLf &
                                                                               "Would you like to edit or Create a New the existing opening balance?",
                                                                               "Opening Balance Exists",
                                                                               MessageBoxButtons.YesNo,
                                                                               MessageBoxIcon.Question)

                                If response = DialogResult.Yes Then
                                    ' Proceed to post or allow editing
                                    isPOstEdit = True
                                    ks = DeleteRecordSQL("Journal", "JournalID = " & ExistingJournalID)
                                    ks = DeleteRecordSQL("ActPosting", "JournalID = " & ExistingJournalID)
                                    ks = DeleteRecordSQL("JournalBS", "JournalID = " & ExistingJournalID)

                                    Select Case JournActBSTyp

                                        Case 1, 2, 3 '1:Asset; 2:Liability; 3; Equity

                                            'Post only if  Bal is > 0
                                            If Me.OpeningBalTextBox.Text <> 0 And Me.OpeningBalTextBox.Text = Visible Then
                                                'call the journal saving procedure
                                                Call CreateDeposits(JournMemo, JournAmount, ActTypID)
                                            End If

                                    End Select
                                Else
                                    'Select Case JournActBSTyp

                                    '    Case 1, 2, 3 '1:Asset; 2:Liability; 3; Equity

                                    '        'Post only if  Bal is > 0
                                    '        If Me.OpeningBalTextBox.Text <> 0 And Me.OpeningBalTextBox.Text = Visible Then
                                    '            'call the journal saving procedure
                                    '            Call CreateDeposits(JournMemo, JournAmount, ActTypID)
                                    '        End If

                                    'End Select

                                    ' Do nothing, user declined
                                    MessageBox.Show("No changes were made to the opening balance.", "Action Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                End If
                            Else
                                ' No existing record, safe to post
                                Select Case JournActBSTyp

                                    Case 1, 2, 3 '1:Asset; 2:Liability; 3; Equity

                                        'Post only if  Bal is > 0
                                        If Me.OpeningBalTextBox.Text <> 0 And Me.OpeningBalTextBox.Text = Visible Then
                                            'call the journal saving procedure
                                            Call CreateDeposits(JournMemo, JournAmount, ActTypID)
                                        End If

                                End Select
                            End If
                        End If


                    Else
                        MainMDI.StatusLabel.Text = "Problem updating Record."
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem updating Account: " & ex.Message)
                End Try

            End If

            Call RefreshAccountList()
            Me.Close()

        End If

    End Sub

    'Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

    '    FormatMe(Me.OpeningBalTextBox)

    '    If AccountsValidate() = True Then

    '        Dim m_TypedDataSet As New TypedDataset
    '        m_TypedDataSet = New TypedDataset

    '        'Call procedure to get IDs
    '        Call GetCurrentIDs()

    '        Dim ActTypID As Integer = AccountTypeIDComboBox.SelectedValue

    '        Call SelectAcType(ActTypID)

    '        'Populate values to save to the account posting
    '        jdtd = Me.BalDateDateTimePicker.Value
    '        JournMemo = Me.AccountTextBox.Text & " Opening balance as on " & JournDate
    '        JournAmount = Me.OpeningBalTextBox.Text
    '        _OBPosting = True
    '        _OBClosedFY = False
    '        JFYClosed = False

    '        Dim MyRow As MainDataSet.AccountsRow

    '        'check if it is clone
    '        If Me.CloneCheckBox.Checked = True Then 'this is a clone
    '            _accountID = 0
    '        End If

    '        'check if it is a new record or edit
    '        If _accountID = 0 Then 'new record

    '            _JournActID = 0

    '            MyRow = MyDataSet.Accounts.NewAccountsRow()

    '            With MyRow

    '                .AccountTypeID = Me.AccountTypeIDComboBox.SelectedValue
    '                .AccountNo = Me.AccountNoTextBox.Text
    '                .Account = Me.AccountTextBox.Text

    '                'Currency Details
    '                .Foreign = Me.ForeignCheckBox.Checked
    '                .ExchangeRate = Me.ExchangeRateTextBox.Text
    '                ExRate = Me.ExchangeRateTextBox.Text
    '                isForeign = Me.ForeignCheckBox.Checked

    '                If Me.ForeignCheckBox.Checked = True Then
    '                    .CurrencyID = GetCurrentCurrencyID()
    '                    FCurrencyID = GetCurrentCurrencyID()
    '                Else
    '                    .CurrencyID = CoHomeCurrID
    '                    FCurrencyID = CoHomeCurrID
    '                End If

    '                If SubAccountCheckBox.Checked = True Then
    '                    If Me.MainAccountComboBox.SelectedValue >= 1 Then
    '                        .SubAccount = Me.SubAccountCheckBox.Checked
    '                        .MainAccount = Me.MainAccountComboBox.SelectedValue
    '                    Else
    '                        .SubAccount = False
    '                    End If
    '                Else
    '                    .SubAccount = False
    '                End If

    '                .Description = Me.DescriptionTextBox.Text
    '                .BankAcNo = Me.BankAcNoTextBox.Text
    '                .OpeningBal = Me.OpeningBalTextBox.Text

    '                'get the id of the account you are creating
    '                'populate all the Journal and AcPosting fields
    '                'if it is an asset, Dr Ac, Cr Equity
    '                'if it is an liability, Cr Ac, Cr Equity
    '                'if it is an equity, Cr Ac, Cr Equity
    '                'transtype = 16: capitalisation

    '                .BalDate = Me.BalDateDateTimePicker.Value
    '                .Bank = Me.BankTextBox.Text
    '                .Notes = Me.NotesTextBox.Text

    '                If Me.TaxIDComboBox.Visible = False Then
    '                    .TaxID = 1
    '                Else
    '                    If ValTaxID = 0 Then
    '                        .TaxID = 1
    '                    Else
    '                        .TaxID = ValTaxID
    '                    End If
    '                End If

    '                .ReservedAc = False
    '                .CompanyID = MyCompanyID 'Active Company
    '                .LastEdited = Date.Now()

    '            End With

    '            MyDataSet.Accounts.AddAccountsRow(MyRow)

    '            Try

    '                Dim rowsAffected As Integer = 0
    '                rowsAffected = Me.AccountsTableAdapter.Update(Me.MyDataSet)
    '                If rowsAffected > 0 Then
    '                    MainMDI.MainStatusLabel.Text = "New record successfully added."

    '                Else
    '                    MainMDI.MainStatusLabel.Text = "Problem updating Record."
    '                End If

    '            Catch ex As Exception
    '                MessageBox.Show("Problem updating Account: " & ex.Message)
    '            End Try

    '            NewAccountID = m_TypedDataSet.GetAccountNewID
    '            JournNameID = m_TypedDataSet.GetAccountNewID
    '            JournAccountID1 = m_TypedDataSet.GetAccountNewID

    '            Select Case JournActBSTyp

    '                Case 1, 2, 3 '1:Asset; 2:Liability; 3; Equity

    '                    'Post only if  Bal is > 0
    '                    If Me.OpeningBalTextBox.Text > 0 Then
    '                        'call the journal saving procedure
    '                        Call CreateDeposits(JournMemo, JournAmount)
    '                    End If

    '            End Select

    '        Else 'editing

    '            MyRow = MyDataSet.Accounts.FindByAccountID(_accountID)

    '            With MyRow

    '                .BeginEdit()

    '                .AccountTypeID = Me.AccountTypeIDComboBox.SelectedValue
    '                .AccountNo = Me.AccountNoTextBox.Text
    '                .Account = Me.AccountTextBox.Text

    '                'Currency Details
    '                .Foreign = Me.ForeignCheckBox.Checked
    '                .ExchangeRate = Me.ExchangeRateTextBox.Text
    '                ExRate = Me.ExchangeRateTextBox.Text
    '                If Me.ForeignCheckBox.Checked = True Then
    '                    .CurrencyID = GetCurrentCurrencyID()
    '                Else
    '                    .CurrencyID = 0
    '                End If

    '                If SubAccountCheckBox.Checked = True Then
    '                    If Me.MainAccountComboBox.SelectedValue <> Nothing Then
    '                        .SubAccount = Me.SubAccountCheckBox.Checked
    '                        .MainAccount = Me.MainAccountComboBox.SelectedValue
    '                    Else
    '                        .SubAccount = False
    '                    End If
    '                Else
    '                    .SubAccount = False
    '                End If

    '                .Description = Me.DescriptionTextBox.Text
    '                .BankAcNo = Me.BankAcNoTextBox.Text
    '                .OpeningBal = Me.OpeningBalTextBox.Text
    '                .BalDate = Me.BalDateDateTimePicker.Value
    '                .Bank = Me.BankTextBox.Text
    '                .Notes = Me.NotesTextBox.Text

    '                If Me.TaxIDComboBox.Visible = False Then
    '                    .TaxID = 1
    '                Else
    '                    If ValTaxID = 0 Then
    '                        .TaxID = 1
    '                    Else
    '                        .TaxID = ValTaxID
    '                    End If
    '                End If

    '                .CompanyID = MyCompanyID 'Active Company
    '                .LastEdited = Date.Now()

    '                .EndEdit()

    '            End With

    '            Try
    '                Dim rowsAffected As Integer = 0
    '                rowsAffected = Me.AccountsTableAdapter.Update(Me.MyDataSet)
    '                If rowsAffected > 0 Then
    '                    MainMDI.MainStatusLabel.Text = "Edit record operation successful."
    '                Else
    '                    MainMDI.MainStatusLabel.Text = "Problem updating Record."
    '                End If
    '            Catch ex As Exception
    '                MessageBox.Show("Problem updating Account: " & ex.Message)
    '            End Try

    '        End If

    '        Call RefreshAccountList()
    '        Me.Close()

    '    End If

    'End Sub


    Private Sub CancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    Private Sub CreateDeposits(ByVal MyPassMemo As String, ByVal MyPassAmt As Double, ByVal ActTypeID As Integer)

        Dim MyPassAmtDue As Double = MyPassAmt
        If MyPassAmtDue < 0 Then MyPassAmtDue = 0.0

        jjNo = "Ac/Open/Bal "
        jttpID = 16 'capitalisation
        jactID = NewAccountID
        jtAmt = MyPassAmt
        jnameID = jtenID
        jaddress = " "
        jmemo = MyPassMemo
        jdesc = MyPassMemo
        If jtAmt < 0 Then jtAmt = jtAmt * -1

        jcusMsg = "Rental"
        jquan = 1
        jrate = jtAmt
        jamt = jtAmt

        Dim frmDate As Date = Me.BalDateDateTimePicker.Value
        Dim toDate As Date = Me.BalDateDateTimePicker.Value
        Dim IsRental As Boolean = False

        If MyPassAmtDue <= 0.0 Then
            jpaid = True
            jrefund = True
        Else
            jpaid = False
            jrefund = False
        End If
        jamtdue = MyPassAmtDue
        JournDate = jdtd

        Call SaveJournal(jisNew, 0, jdtd, jjNo, jPONo, jchqNo, jttpID, jactID, jundepGp, jdepTo, jdepToID, 1, jtAmt, jsuppID, jcustID, jtenID, jlldID, jamtpd, jbal, jamtdue, jcredits, 0.0, jpymt, jnameID, jtblID, jtblName, jclsID, jpymthID, jaddress, jmemo, jcusMsg, jbillRcd, jbilled, jcredit, jincVAT, jtoPrint, junDep, jdelvd, jpaid, jvoid, jrefund, jrefunded, jreconciled, jopening, jposted, jactive, jFYclose, jConvJID, jConv, jExchRate, jCurr)

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset
        jmyJID = m_TypedDataSet.GetJournalNewID

        jjNo = TransactionSerialGen(jmyJID, jttpID)
        jjBSID = 0
        jjPLID = 0
        jInvNo = jjNo


        If JournActBSTyp = 1 Then 'Asset

            If ActTypeID = 6 Then
                ValFundTypeID = f.SelectedID(Me.FundTrustIDComboBox)

                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr, jactID, ValFundTypeID)

                'Cr Capital: Increases capital
                jactID = 2 'Capital Account
                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr, jactID, ValFundTypeID)

            Else

                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                'Cr Capital: Increases capital
                jactID = 2 'Capital Account
                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

            End If


        ElseIf JournActBSTyp = 2 Then 'Liability

            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

            'Cr Capital: Increases capital
            jactID = 2 'Capital Account
            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

        ElseIf JournActBSTyp = 3 Then 'Equity

            If ActTypeID = 5 Then 'TrustFud

                ValBAnkID = f.SelectedID(Me.BankIDComboBox)
                If MyPassAmt > 0 Then
                    'Cr the FundTrus
                    'Dr 2
                    Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr, ValBAnkID, ValFundTypeID)

                    'SaveJournalBS if its a remitted account
                    valItemID = f.SelectedID(Me.ItemIDComboBox)
                    Dim mJdesc As String = Me.ItemIDComboBox.Text & " OB as on " & JournDate
                    If Me.isToRemitCheckBox.Checked Then SaveJournalBS(jisNew, 0, jmyJID, valItemID, mJdesc, 1, jtAmt, jtAmt, jtaxID, jtaxAmt, jactID, 2, False, jdtd.Date, jttpID)

                    'Cr Capital: Increases capital
                    jactID = 2 'Capital Account

                    Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr, ValBAnkID, ValFundTypeID)
                Else

                    Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr, ValBAnkID, ValFundTypeID)

                    'Cr Capital: Increases capital
                    jactID = 2 'Capital Account

                    Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr, ValBAnkID, ValFundTypeID)

                End If
            Else

                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

                'Cr Capital: Increases capital
                jactID = 2 'Capital Account

                Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd.Date, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

            End If

        End If

    End Sub

    Private Sub RefNoGen(ByVal JID As Integer, ByVal No As String)

        Dim frm As New MainMDI
        Dim MyRef As String = No & JID
        jjNo = MyRef
        frm.JournalTableAdapter.Fill(frm.MyDataSet.Journal)
        Dim MyRow As MainDataSet.JournalRow
        MyRow = frm.MyDataSet.Journal.FindByJournalID(JID)

        If Not MyRow Is Nothing Then

            With MyRow
                .BeginEdit()
                .JournalNo = MyRef
                .EndEdit()
            End With
            frm.JournalTableAdapter.Update(frm.MyDataSet)

        End If

    End Sub

#End Region

#Region "Account Procedures"

    ''' <summary>
    ''' Account Data Entry Validation Method
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function AccountsValidate() As Boolean

        AccountsValidate = False

        If Me.AccountTypeIDComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            Me.AccountTypeIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Account Type ...!"

        ElseIf Me.AccountNoTextBox.Text = "" Then
            System.Console.Beep()
            Me.AccountNoLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Account No ..."

        ElseIf Me.AccountTextBox.Text = "" Then
            System.Console.Beep()
            Me.AccountLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Account ..."

        ElseIf Me.CurrencyIDComboBox.Enabled = True And Me.CurrencyIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Currency..."

            'ElseIf Me.CurrencyIDComboBox.Enabled = True And Me.ExchangeRateTextBox.Text <= 0 Then
            '    System.Console.Beep()
            '    MainMDI.MainStatusLabel.Text = "Specify Exchange Rate..."

        ElseIf Me.OpeningBalTextBox.Visible = True And IsNumeric(Me.OpeningBalTextBox.Text) = False Then
            System.Console.Beep()
            Me.BankAcNoLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Opening balance should be numerical ..."

        ElseIf Me.BankAcNoTextBox.Visible = True And Me.BankAcNoTextBox.Text = "" Then
            System.Console.Beep()
            Me.BankAcNoLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Bank A/c No ..."

        ElseIf Me.BankTextBox.Visible = True And Me.BankTextBox.Text = "" Then
            System.Console.Beep()
            Me.BankLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Bank ..."

        Else
            AccountsValidate = True
        End If

    End Function

    Private Sub AccountTypeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountTypeIDComboBox.SelectedIndexChanged

        If Me.AccountTypeIDComboBox.SelectedValue = Nothing Then
            Exit Sub
        End If

        Dim ActTypID As Integer = Me.AccountTypeIDComboBox.SelectedValue

        Call SelectAcType(ActTypID)
        Call AcFieldsDisplay(ActTypID)

        Me.MainAccountsBindingSource.Filter = "CompanyID =" & MyCompanyID & "And AccountTypeID = " & ActTypID

        Me.MainAccountsBindingSource.ResetBindings(True)

        Me.AccountTypeIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub SelectAcType(ByVal ActTypID As Integer)

        Dim AcHeadID As Integer = 0
        Dim AcBSTypID As Integer = 0
        Dim MyID As Integer = 0

        Dim frm As New AccountsList
        'Dim frm As New AccountsList
        'Refill table adapters
        frm.AcBSTypeTableAdapter.Fill(frm.MyDataSet.AcBSType)
        frm.AcHeadingTableAdapter.Fill(frm.MyDataSet.AcHeading)
        frm.AccountTypeTableAdapter.Fill(frm.MyDataSet.AccountType)

        'Get the AcHeadID from the AccountType
        Dim myAcTypArray As Array = frm.myDataSet.AccountType.Select(frm.myDataSet.AccountType.AccountTypeIDColumn.ColumnName & " = " & ActTypID)
        'put them in array or rows
        Dim myAcTypRow As MainDataSet.AccountTypeRow

        'loop them in the table records
        For Each myAcTypRow In myAcTypArray

            AcHeadID = myAcTypRow.AcHeadID

        Next

        'Get the AcBSTypeID from the AcHeading
        Dim myAcHeadArray As Array = frm.MyDataSet.AcHeading.Select("AcHeadID = " & AcHeadID)
        'put them in array or rows
        Dim myAcHeadRow As MainDataSet.AcHeadingRow

        'loop them in the table records
        For Each myAcHeadRow In myAcHeadArray

            AcBSTypID = myAcHeadRow.AcBSTypeID

        Next

        If AcBSTypID <> 0 Then
            JournActBSTyp = AcBSTypID
        End If

    End Sub

    Private Sub AcFieldsDisplay(ByVal ActTypID As Integer)

        Me.RequestLabel.Visible = False
        Me.ItemIDComboBox.Visible = False
        Me.EditRequestNoButton.Visible = False
        Me.BankPanel.Visible = False
        Me.FundTypePanel.Visible = False

        Select Case ActTypID

            Case 6 'Bank

                Me.BankAcNoTextBox.Visible = True
                Me.BankAcNoLabel.Visible = True
                Me.BankTextBox.Visible = True
                Me.BankLabel.Visible = True

                Me.ForeignCheckBox.Visible = True
                Me.CurrencyIDComboBox.Visible = True
                Me.CurrencyIDLabel.Visible = True
                Me.EditCurrButton.Visible = True
                'Me.ExchangeRateTextBox.Visible = True
                'Me.ExchangeRateLabel.Visible = True

                If _accountID = 0 Then
                    Me.OpeningBalTextBox.Visible = True
                    Me.OpeningBalLabel.Visible = True
                    Me.BalDateLabel.Visible = True
                    Me.BalDateDateTimePicker.Visible = True
                End If

                Me.TaxIDComboBox.Visible = False
                Me.TaxIDLabel.Visible = False
                Me.FundTypePanel.Visible = True


            Case 9, 10, 11, 12, 13, 14, 22, 23, 24, 25, 26, 27, 29 'Profit & Loss Items

                Me.BankAcNoTextBox.Visible = False
                Me.BankAcNoLabel.Visible = False
                Me.BankTextBox.Visible = False
                Me.BankLabel.Visible = False
                Me.OpeningBalTextBox.Visible = False
                Me.OpeningBalLabel.Visible = False
                Me.BalDateLabel.Visible = False
                Me.BalDateDateTimePicker.Visible = False
                Me.TaxIDComboBox.Visible = True
                Me.TaxIDLabel.Visible = True

                Me.ForeignCheckBox.Visible = False
                Me.CurrencyIDComboBox.Visible = False
                Me.CurrencyIDLabel.Visible = False
                Me.EditCurrButton.Visible = False
                'Me.ExchangeRateTextBox.Visible = False
                'Me.ExchangeRateLabel.Visible = False

            Case 7, 8 'AP & AR

                Me.BankAcNoTextBox.Visible = False
                Me.BankAcNoLabel.Visible = False
                Me.BankTextBox.Visible = False
                Me.BankLabel.Visible = False

                Me.ForeignCheckBox.Visible = True
                Me.CurrencyIDComboBox.Visible = True
                Me.CurrencyIDLabel.Visible = True
                Me.EditCurrButton.Visible = True
                'Me.ExchangeRateTextBox.Visible = False
                'Me.ExchangeRateLabel.Visible = False

                Me.OpeningBalTextBox.Visible = False
                Me.OpeningBalLabel.Visible = False
                Me.BalDateLabel.Visible = False
                Me.BalDateDateTimePicker.Visible = False

                Me.TaxIDComboBox.Visible = False
                Me.TaxIDLabel.Visible = False

            Case Else 'Balance sheet Items

                Me.BankAcNoTextBox.Visible = False
                Me.BankAcNoLabel.Visible = False
                Me.BankTextBox.Visible = False
                Me.BankLabel.Visible = False

                Me.ForeignCheckBox.Visible = True
                Me.CurrencyIDComboBox.Visible = True
                Me.CurrencyIDLabel.Visible = True
                Me.EditCurrButton.Visible = True
                'Me.ExchangeRateTextBox.Visible = True
                'Me.ExchangeRateLabel.Visible = True

                If _accountID = 0 Then

                    Me.OpeningBalTextBox.Visible = True
                    Me.OpeningBalLabel.Visible = True
                    Me.BalDateLabel.Visible = True
                    Me.BalDateDateTimePicker.Visible = True

                End If

                Me.TaxIDComboBox.Visible = False
                Me.TaxIDLabel.Visible = False

        End Select

        If ActTypID = 5 Then
            Me.RequestLabel.Visible = True
            Me.ItemIDComboBox.Visible = True
            Me.EditRequestNoButton.Visible = True
            Me.BankPanel.Visible = True
            Me.FundTypePanel.Visible = False


        End If

        If ActTypID = 6 Then
            Me.BankAcNoTextBox.Visible = True
            Me.BankAcNoLabel.Visible = True
            Me.BankPanel.Visible = False

        Else
            Me.BankAcNoTextBox.Visible = False
            Me.BankAcNoLabel.Visible = False

        End If

    End Sub

#End Region

#Region "Load List"


    Private Sub LoadAccountsList()

        Dim item As ListItem 'this is a class file

        SubAcCount = 0
        _SubaccountID = 0
        Dim MyAcID As Integer = _accountID
        If Me.CloneCheckBox.Checked Then MyAcID = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim ActTypID As Integer = AccountTypeIDComboBox.SelectedValue

            If Me.MainAccountComboBox.Tag Is DBNull.Value Then Me.MainAccountComboBox.Tag = 0
            If Me.MainAccountComboBox.Tag Is Nothing Then Me.MainAccountComboBox.Tag = 0
            _SubaccountID = Me.MainAccountComboBox.Tag

            Me.MainAccountComboBox.Items.Clear()
            Me.MainAccountComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim MyID As Integer = 0
            Dim Nam As String = ""
            Dim AcNo As String = ""

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim Str As String = "SELECT AccountID, Account, AccountNo FROM Accounts WHERE AccountTypeID = " & ActTypID & " And AccountID <> " & MyAcID
            rows.CommandText = Str
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""
                AcNo = ""

                If Not dr("AccountID") Is DBNull.Value Then MyID = dr("AccountID")
                If Not dr("Account") Is DBNull.Value Then Nam = dr("Account")
                If Not dr("AccountNo") Is DBNull.Value Then AcNo = " - " & dr("AccountNo")

                item = New ListItem(Nam & AcNo, MyID)
                SubAcCount += 1
                If MyID = _SubaccountID Then selIndex = SubAcCount
                Me.MainAccountComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.MainAccountComboBox.EndUpdate()

            If _SubaccountID > 0 Then
                Me.MainAccountComboBox.SelectedIndex = selIndex - 1
            Else
                Me.MainAccountComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Main Accounts", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub


    Private Function GetCurrentAccountID() As Integer
        If Me.MainAccountComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.MainAccountComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadTaxList()

        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

        Dim item As ListItem 'this is a class file
        TaxCount = 0
        _taxID = 0

        Me.TaxIDComboBox.Items.Clear()

        Try

            If Me.TaxIDComboBox.Tag Is DBNull.Value Then Me.TaxIDComboBox.Tag = 0
            If Me.TaxIDComboBox.Tag Is Nothing Then Me.TaxIDComboBox.Tag = 0
            _taxID = Me.TaxIDComboBox.Tag

            Me.TaxIDComboBox.Items.Clear()
            Me.TaxIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim Str As String = "SELECT TaxID, ShortCode FROM TaxCode"
            rows.CommandText = Str
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""

                If Not dr("TaxID") Is DBNull.Value Then MyID = dr("TaxID")
                If Not dr("ShortCode") Is DBNull.Value Then Nam = dr("ShortCode")

                item = New ListItem(Nam, MyID)
                TaxCount += 1
                If MyID = _taxID Then selIndex = TaxCount
                Me.TaxIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.TaxIDComboBox.Items.Add("   - - -   ")
            Me.TaxIDComboBox.Items.Add("Add a new Tax...")
            Me.TaxIDComboBox.EndUpdate()



            If _taxID > 0 Then
                Me.TaxIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.TaxIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Tax", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub


    Private Function GetCurrentTaxID() As Integer
        If Me.TaxIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.TaxIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadCurrencyList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        Currcount = 0
        Dim myRow As MainDataSet.CurrencyRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            'Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)

            Me.CurrencyIDComboBox.Items.Clear()
            Me.CurrencyIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim symbol As String = ""
            Dim Currency As String = ""

            For Each myRow In Me.MyDataSet.Currency.Select("CurrencyID <> " & CoHomeCurrID)
                symbol = ""
                Currency = ""
                If Not myRow.IsSymbolNull Then symbol = " - (" & myRow.Symbol & ")"
                If Not myRow.IsCurrencyNull Then Currency = myRow.Currency

                str = Currency & symbol
                ' Add item to combobox
                item = New ListItem(str, myRow.CurrencyID)

                Currcount += 1

                If myRow.CurrencyID = _currencyID Then
                    selIndex = Currcount
                End If

                Me.CurrencyIDComboBox.Items.Add(item)

            Next

            Me.CurrencyIDComboBox.Items.Add("   - - -   ")
            Me.CurrencyIDComboBox.Items.Add("Add a new Currency...")
            Me.CurrencyIDComboBox.EndUpdate()

            If _currencyID > 0 Then
                Me.CurrencyIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.CurrencyIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Currency", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    Private Function GetCurrentCurrencyID() As Integer
        If Me.CurrencyIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.CurrencyIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

#Region "The Others"

    Private Sub SubAccountCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SubAccountCheckBox.CheckedChanged

        If Me.SubAccountCheckBox.Checked = True Then
            Me.MainAccountComboBox.Enabled = True
            Me.MainAccountComboBox.SelectedIndex = -1
            Me.MainAccountComboBox.Text = "-Select-"
        Else
            Me.MainAccountComboBox.Enabled = False
            Me.MainAccountComboBox.SelectedIndex = -1
            Me.MainAccountComboBox.Text = ""
        End If

    End Sub

    Private Sub MainAccountComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MainAccountComboBox.SelectedIndexChanged

    End Sub

    Private Sub TaxIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TaxIDComboBox.SelectedIndexChanged

        If Me.TaxIDComboBox.SelectedIndex = TaxCount Then
            Me.TaxIDComboBox.SelectedIndex = -1
            Me.TaxIDComboBox.Text = "-Select Tax-"

        ElseIf Me.TaxIDComboBox.SelectedIndex = TaxCount + 1 Then

            Call AddMessage()

            Dim frm As New TaxDialog

            With frm

                .DataSource = .MyDataSet
                .TaxID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            Call LoadTaxList()

        End If

    End Sub

    Private Sub OpeningBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles OpeningBalTextBox.Leave
        FormatMe(Me.OpeningBalTextBox)
    End Sub

    Private Sub OpeningBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpeningBalTextBox.TextChanged

        ValidateMe(Me.OpeningBalTextBox)
        If Me.OpeningBalTextBox.Text = "" Then Me.OpeningBalTextBox.Text = 0

    End Sub

    Private Sub ForeignCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ForeignCheckBox.CheckedChanged

        If Me.ForeignCheckBox.Checked = True Then
            Me.CurrencyIDComboBox.Enabled = True
            Me.EditCurrButton.Enabled = True
            Me.CurrencyIDComboBox.SelectedIndex = -1
            Me.CurrencyIDComboBox.Text = "-Select Currency-"
        Else
            Me.CurrencyIDComboBox.Enabled = False
            Me.EditCurrButton.Enabled = False
            Me.CurrencyIDComboBox.SelectedIndex = -1
            Me.CurrencyIDComboBox.Text = ""
        End If


    End Sub

    Private Sub AccountNoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountNoTextBox.TextChanged

        Me.AccountNoLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub AccountTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AccountTextBox.TextChanged

        Me.AccountLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub CurrencyIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyIDComboBox.SelectedIndexChanged

        If Me.CurrencyIDComboBox.SelectedIndex = Currcount Then
            Me.CurrencyIDComboBox.SelectedIndex = -1

        ElseIf Me.CurrencyIDComboBox.SelectedIndex = Currcount + 1 Then

            Call AddMessage()

            Dim frm As New CurrencyDialog

            With frm

                .DataSource = .MyDataSet
                .CurrencyID = 0

            End With

            frm.ShowDialog()
            frm = Nothing
            Call LoadCurrencyList()

        End If

    End Sub

    Private Sub EditCurrButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditCurrButton.Click

        If Me.CurrencyIDComboBox.SelectedIndex = -1 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentCurrencyID()
            Me.CurrencyID = MyID

            Call EditRecordMessage()

            Dim frm As New CurrencyDialog

            With frm

                .DataSource = .MyDataSet
                .CurrencyID = MyID

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadCurrencyList()

        End If

    End Sub

#End Region

    Private Sub OpeningBalLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpeningBalLabel.Click

    End Sub

    Private Sub AccountsDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Dim ActTypID As Integer = Me.AccountTypeIDComboBox.SelectedValue

        If ActTypID = 5 Then
            Me.RequestLabel.Visible = True
            Me.ItemIDComboBox.Visible = True
            Me.EditRequestNoButton.Visible = True
            Me.BankPanel.Visible = True
            Me.FundTypePanel.Visible = False


        End If

        If ActTypID = 6 Then
            Me.BankAcNoTextBox.Visible = True
            Me.BankAcNoLabel.Visible = True
            Me.BankPanel.Visible = False

        Else
            Me.BankAcNoTextBox.Visible = False
            Me.BankAcNoLabel.Visible = False

        End If
    End Sub
End Class
