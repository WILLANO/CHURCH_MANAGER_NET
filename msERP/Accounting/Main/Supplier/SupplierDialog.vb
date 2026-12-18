
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient.SqlCommand

Public Class SupplierDialog

    Dim docFolder As String = AppPath & "\SupplierDocs\"
    Dim newFile As String = ""

    Private _supplierID As Integer
    Private _accountID As Integer
    Private _titleID As Integer

    Dim Actcount As Integer = 0
    Dim Titlecount As Integer = 0

#Region "Journal"

    'Journal
    Dim jisNew As Boolean = True
    Dim jmyJID As Integer
    Dim jdtd As Date = Date.Today()
    Dim jjNo As String = "Sup/Open/Bal "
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
    Dim jtblID As Integer = 2
    Dim jtblName As String = "Supplier"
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

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property SupplierID() As Integer
        Get
            Return _supplierID
        End Get
        Set(ByVal value As Integer)
            _supplierID = value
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

    Public Property TitleID() As Integer
        Get
            Return _titleID
        End Get
        Set(ByVal value As Integer)
            _titleID = value
        End Set
    End Property

#End Region

    Private Sub SupplierDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub SupplierDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.MyTabControl.SelectedTab = Me.OtherInformationTab
        Me.MyTabControl.SelectedTab = Me.IdentificationTab

        Me.DialogProviderAPBindingSource.Filter = "AccountTypeID = 8"

        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        If _supplierID > 0 Then

            'fill tableadapter 
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

            Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)

            With Me.EmployeeBindingSource
                .DataSource = MyDataSet
                .DataMember = "Employee"
                .Filter = "EmployeeID = " & _supplierID.ToString()
                .ResetBindings(True)
            End With

            'Hide the Account details
            Me.ActGroupBox.Visible = False

        End If

        FormatMe(Me.DialogProviderAPOpeningBalTextBox)

        Call LoadTitleList()
        Call LoadAccountsList()

        Dim MyAcID As Integer = GetCurrentAccountID()
        Call GetCurrency(MyAcID)

        'Load images and Documents
        Call LoadImage()

    End Sub

#Region "Provider Buttons"

    ''' <summary>
    ''' Save Button Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogProviderSaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim NewMyID As Integer
        Dim Title As String = Me.TitleIDComboBox.Text
        Dim Sname As String = Me.DialogProviderSurnameTextBox.Text
        Dim Fname As String = Me.DialogProviderFirstNameTextBox.Text

        Me.MyTabControl.SelectedTab = Me.OtherInformationTab
        Me.MyTabControl.SelectedTab = Me.IdentificationTab

        FormatMe(Me.DialogProviderAPOpeningBalTextBox)

        If Me.ExchangeRateTextBox.Visible = True Then
            If Me.ExchangeRateTextBox.Text <= 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Exchange Rate should be greater than Zero"
                Exit Sub

            End If
            ExRate = Me.ExchangeRateTextBox.Text
        Else
            Me.ExchangeRateTextBox.Text = 1
            FormatMe(Me.ExchangeRateTextBox)
            ExRate = 1.0
        End If

        If ProviderValidate() = True Then

            Dim m_TypedDataSet As New TypedDataset
            m_TypedDataSet = New TypedDataset

            'Populate values to save to the account posting
            JournDate = Date.Now()
            OBJournNoGen = "Sup/Open/Bal "
            _OBTransType = 16 'Capitalisation

            JournTableName = "Supplier"
            JournTableID = 2
            JournAPAmt = Me.DialogProviderAPOpeningBalTextBox.Text
            JournAccountID2 = 2 'Equity account

            _OBPosting = True
            _OBClosedFY = False
            JFYClosed = False

            Dim MyRow As MainDataSet.EmployeeRow

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _SupplierID = 0
            End If

            'check if it is a new record or edit
            If _SupplierID = 0 Then 'new record
                _JournActID = 0

                MyRow = MyDataSet.Employee.NewEmployeeRow()

                With MyRow

                    .FirstName = Me.DialogProviderFirstNameTextBox.Text
                    .MiddleName = Me.DialogProviderMiddleNameTextBox.Text
                    .Surname = Me.DialogProviderSurnameTextBox.Text
                    .TitleID = GetCurrentTitleID()
                    .CompanyName = Me.DialogProviderCompanyNameTextBox.Text
                    .LegalName = Me.DialogProviderLegalNameTextBox.Text
                    .POBox = Me.DialogProviderPOBoxTextBox.Text
                    .PostalCode = Me.DialogProviderPostalCodeTextBox.Text
                    .Town = Me.DialogProviderTownTextBox.Text
                    .Tel = Me.DialogProviderTelTextBox.Text
                    .Fax = Me.DialogProviderFaxTextBox.Text
                    .Email = Me.DialogProviderEmailTextBox.Text
                    .Website = Me.DialogProviderWebsiteTextBox.Text
                    .IDNo = Me.DialogProviderIDNoTextBox.Text
                    .Active = Me.DialogProviderActiveCheckBox.Checked

                    .ProviderDetails = Title & " " & Sname & " " & Fname

                    .APID = GetCurrentAccountID()
                    .AcPayableID = GetCurrentAccountID()
                    .APOpeningBal = Me.DialogProviderAPOpeningBalTextBox.Text

                    .isSupplier = True

                    If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                    If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                    .AttachedDocuments = Me.FileListBox.Tag
                    .ProviderDetails = Me.DialogProviderCompanyNameTextBox.Text
                    .CompanyID = MyCompanyID
                    .LastUpdated = Date.Now()

                End With

                MyDataSet.Employee.AddEmployeeRow(MyRow)

                Try
                    Dim rowsAffected As Integer = 0
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then
                        MainMDI.StatusLabel.Text = "New record successfully added."

                    Else
                        MainMDI.StatusLabel.Text = "Problem updating Record."
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem updating Supplier: " & ex.Message)
                End Try

                NewMyID = m_TypedDataSet.GetEmployeeNewID
                JournNameID = m_TypedDataSet.GetEmployeeNewID


                'Posting Opening Balance
                JournMemo = Title & " " & Sname & "'s" & " A/P Opening balance as on " & Date.Today()
                jdtd = Date.Today()
                jsuppID = NewMyID
                jactID = GetCurrentAccountID()
                JournAmount = Me.DialogProviderAPOpeningBalTextBox.Text

                If JournAPAmt <> 0 Then

                    Call CreateDeposits(JournMemo, JournAmount)

                End If

            Else 'editing

                MyRow = MyDataSet.Employee.FindByEmployeeID(_supplierID)

                With MyRow

                    .BeginEdit()

                    .FirstName = Me.DialogProviderFirstNameTextBox.Text
                    .MiddleName = Me.DialogProviderMiddleNameTextBox.Text
                    .Surname = Me.DialogProviderSurnameTextBox.Text
                    .TitleID = GetCurrentTitleID()
                    .CompanyName = Me.DialogProviderCompanyNameTextBox.Text
                    .LegalName = Me.DialogProviderLegalNameTextBox.Text
                    .POBox = Me.DialogProviderPOBoxTextBox.Text
                    .PostalCode = Me.DialogProviderPostalCodeTextBox.Text
                    .Town = Me.DialogProviderTownTextBox.Text
                    .Tel = Me.DialogProviderTelTextBox.Text
                    .Fax = Me.DialogProviderFaxTextBox.Text
                    .Email = Me.DialogProviderEmailTextBox.Text
                    .Website = Me.DialogProviderWebsiteTextBox.Text
                    .IDNo = Me.DialogProviderIDNoTextBox.Text
                    .Active = Me.DialogProviderActiveCheckBox.Checked

                    .ProviderDetails = Title & " " & Sname & " " & Fname
                    .ProviderDetails = Me.DialogProviderCompanyNameTextBox.Text
                    If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                    If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                    .AttachedDocuments = Me.FileListBox.Tag

                    .isSupplier = True

                    .CompanyID = MyCompanyID
                    .LastUpdated = Date.Now()

                    .EndEdit()

                End With
                NewMyID = CurrentMyID
                JournNameID = Me.DialogProviderProviderIDTextBox.Text
                _JournActID = 0

                Try
                    Dim rowsAffected As Integer = 0
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then
                        MainMDI.StatusLabel.Text = "Edit record operation successful."
                    Else
                        MainMDI.StatusLabel.Text = "Problem updating Record."
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem updating Supplier: " & ex.Message)
                End Try


            End If

            Call RefreshEmployeeList()
            Me.Close()

        End If

    End Sub

    Private Sub CreateDeposits(ByVal MyPassMemo As String, ByVal MyAmt As Double)

        Dim MyPassAmt As Double = 0

        If MyAmt > 0 Then
            MyPassAmt = MyAmt
        Else
            MyPassAmt = MyAmt * -1
            jactID = 46 'Prepayments
            'jactID = jactID
        End If

        Dim MyPassAmtDue As Double = MyPassAmt
        If MyPassAmtDue < 0 Then MyPassAmtDue = 0.0

        jjNo = "Ac/Open/Bal "
        jttpID = 16 'capitalisation

        jtAmt = MyPassAmt
        jnameID = jsuppID
        jaddress = " "
        jmemo = MyPassMemo
        jdesc = MyPassMemo

        jcusMsg = "Rental"
        jquan = 1
        jrate = jtAmt
        jamt = jtAmt

        Dim frmDate As Date = Date.Today()
        Dim toDate As Date = Date.Today()
        Dim IsRental As Boolean = False

        If MyPassAmtDue <= 0.0 Then
            jpaid = True
            jrefund = True
        Else
            jpaid = False
            jrefund = False
        End If
        jamtdue = MyPassAmtDue
        jExchRate = ExRate
        curr = FCurrencyID

        Call SaveJournal(jisNew, 0, jdtd, jjNo, jPONo, jchqNo, jttpID, jactID, jundepGp, jdepTo, jdepToID, 1, jtAmt, jsuppID, jcustID, jtenID, jlldID, jamtpd, jbal, jamtdue, jcredits, 0.0, jpymt, jnameID, jtblID, jtblName, jclsID, jpymthID, jaddress, jmemo, jcusMsg, jbillRcd, jbilled, jcredit, jincVAT, jtoPrint, junDep, jdelvd, jpaid, jvoid, jrefund, jrefunded, jreconciled, jopening, jposted, jactive, jFYclose, jConvJID, jConv, jExchRate, jCurr)

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset
        jmyJID = m_TypedDataSet.GetJournalNewID

        jjNo = TransactionSerialGen(jmyJID, jttpID)
        jjBSID = 0
        jjPLID = 0
        jInvNo = jjNo

        If MyAmt > 0 Then

            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)
            'Cr Capital: Increases capital
            jactID = 2 'Capital Account
            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

        Else

            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)
            'Cr Capital: Increases capital
            jactID = 2 'Capital Account
            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)


            Dim pCrBF As Double = MyAmt * -1
            Dim pNewCr As Double = 0

            Call CrBF_UnUsedCr(jmyJID, pCrBF, pNewCr)

            Dim CrToUpdate As Double = pCrBF - pNewCr

            Dim OverPayID As Integer = 0
            Dim OverPayAmt As Double = 0.0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim OvPayDr As OleDbDataReader = Nothing
            Dim myOvPayRows As New OleDbCommand
            Dim OvPayQuery As String = ""

            OvPayQuery = "SELECT SupplierOverPaymentID As OverPaymentID, Amount FROM SupplierOverPayment WHERE SupplierID = " & jsuppID

            myOvPayRows.CommandText = OvPayQuery
            myOvPayRows.Connection = con
            OvPayDr = myOvPayRows.ExecuteReader()

            Do While OvPayDr.Read()
                If Not OvPayDr("OverPaymentID") Is DBNull.Value Then OverPayID = OvPayDr("OverPaymentID")
                If Not OvPayDr("Amount") Is DBNull.Value Then OverPayAmt = OvPayDr("Amount")
                Exit Do
            Loop
            If Not OvPayDr Is Nothing Then If Not OvPayDr.IsClosed Then OvPayDr.Close()
            myOvPayRows.Dispose()

            If OverPayID > 0 Then

                If con.State = ConnectionState.Closed Then con.Open()

                OvPayQuery = "UPDATE SupplierOverPayment SET Amount = " & (OverPayAmt + CrToUpdate) & _
                                             " WHERE (SupplierOverPaymentID = " & OverPayID & ")"

                myOvPayRows.CommandText = OvPayQuery
                myOvPayRows.Connection = con
                myOvPayRows.ExecuteNonQuery()


            Else 'New Record

                If Not OvPayDr Is Nothing Then If Not OvPayDr.IsClosed Then OvPayDr.Close()
                myOvPayRows.Dispose()

                If con.State = ConnectionState.Closed Then con.Open()

                OvPayQuery = "INSERT INTO SupplierOverPayment (" & _
                     "SupplierID, " & _
                     "Amount, " & _
                     "LastUpdated)" & _
                     " VALUES (" & jsuppID & ", " & _
                     CrToUpdate & ", '" & _
                     Date.Now() & "')"

                myOvPayRows.CommandText = OvPayQuery
                myOvPayRows.Connection = con
                myOvPayRows.ExecuteNonQuery()


            End If

        End If


    End Sub

    ''' <summary>
    ''' Cancel Button Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    ''' 
    Private Sub DialogProviderCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderCancelButton.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub


#End Region

#Region "Provider Procedures"

    ''' <summary>
    ''' Provider Data Entry Validation Method
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function ProviderValidate() As Boolean

        If Me.TitleIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.DialogProviderTitleIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Title"

        ElseIf Me.DialogProviderSurnameTextBox.Text = "" Then
            System.Console.Beep()
            Me.DialogProviderSurnameLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Surname"
            Me.DialogProviderSurnameTextBox.Focus()

        ElseIf Me.DialogProviderFirstNameTextBox.Text = "" Then
            System.Console.Beep()
            Me.DialogProviderFirstNameLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify First Name"
            Me.DialogProviderFirstNameTextBox.Focus()

        ElseIf Me.DialogProviderTownTextBox.Text = "" Then
            System.Console.Beep()
            Me.DialogProviderTownLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Town"
            Me.DialogProviderTownTextBox.Focus()

        ElseIf Me.APIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.DialogProviderAPIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Account Payable"

        ElseIf Me.DialogProviderAPOpeningBalTextBox.Text <> "" And IsNumeric(Me.DialogProviderAPOpeningBalTextBox.Text) = False Then
            System.Console.Beep()
            Me.DialogProviderAPOpeningBalLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Account Payable Opening balance should be numerical"

        Else
            ProviderValidate = True
        End If

    End Function


    ''' <summary>
    ''' Data Entry
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DialogProvidertitleComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleIDComboBox.SelectedIndexChanged

        Me.DialogProviderTitleIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.TitleIDComboBox.SelectedIndex = Titlecount Then
            Me.TitleIDComboBox.SelectedIndex = -1
            Me.TitleIDComboBox.Text = "-Select Title-"

        ElseIf Me.TitleIDComboBox.SelectedIndex = Titlecount + 1 Then

            Call AddMessage()

            Dim frm As New TitleDialog

            With frm

                .DataSource = .MyDataSet
                .TitleID = 0
                'reset to NOT Clone, in case clone had been run before
                ' .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadTitleList()

        End If

    End Sub

    Private Sub DialogProviderSurnameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderSurnameTextBox.TextChanged

        Me.DialogProviderSurnameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderFirstNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderFirstNameTextBox.TextChanged

        Me.DialogProviderFirstNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderMiddleNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderMiddleNameTextBox.TextChanged

        Me.DialogProviderMiddleNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderCompanyNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderCompanyNameTextBox.TextChanged

        Me.DialogProviderCompanyNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderLegalNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderLegalNameTextBox.TextChanged

        Me.DialogProviderLegalNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderPOBoxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderPOBoxTextBox.TextChanged

        Me.DialogProviderPOBoxLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderPostalCodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderPostalCodeTextBox.TextChanged

        Me.DialogProviderPostalCodeLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderLocationTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EstateTextBox.TextChanged

        Me.DialogProviderLocationLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderTownTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderTownTextBox.TextChanged

        Me.DialogProviderTownLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderTelTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderTelTextBox.TextChanged

        Me.DialogProviderTelLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderFaxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderFaxTextBox.TextChanged

        Me.DialogProviderFaxLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderEmailTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderEmailTextBox.TextChanged

        Me.DialogProviderEmailLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderWebsiteTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderWebsiteTextBox.TextChanged

        Me.DialogProviderWebsiteLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderIDNoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderIDNoTextBox.TextChanged

        Me.DialogProviderIDNoLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderAPOpeningBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogProviderAPOpeningBalTextBox.Leave

        FormatMe(Me.DialogProviderAPOpeningBalTextBox)

    End Sub

    Private Sub DialogProviderAPOpeningBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogProviderAPOpeningBalTextBox.TextChanged

        '  ValidateMe(Me.DialogProviderAPOpeningBalTextBox)
        Me.DialogProviderAPOpeningBalLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogProviderAPIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles APIDComboBox.SelectedIndexChanged

        Me.DialogProviderAPIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.APIDComboBox.SelectedIndex = Actcount Then
            Me.APIDComboBox.SelectedIndex = -1

        ElseIf Me.APIDComboBox.SelectedIndex = Actcount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                .AccountTypeID = 8
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAccountsList()

        Else

        End If

        If Me.APIDComboBox.SelectedIndex = -1 Then
            Me.APIDComboBox.Text = "-Select-"
        End If

        Dim MyAcID As Integer = GetCurrentAccountID()
        Call GetCurrency(MyAcID)

    End Sub

    Private Sub GetCurrency(ByVal MyAcID As Integer)
        'Reset the CurrencyID
        FCurrencyID = 0
        Dim MyAcRow As MainDataSet.AccountsRow

        Dim CurrRow As MainDataSet.CurrencyRow
        Dim CurrSymbl As String
        Dim CurrID As Integer
        MyAcRow = Me.MyDataSet.Accounts.FindByAccountID(MyAcID)

        If MyAcRow Is Nothing Then 'hide the exchange rate
            ExRate = 1.0 'Default(Ksh)
            FCurrencyID = 0
            Me.ExchangeRateTextBox.Visible = False
            Me.ExchangeRateLabel.Visible = False
        Else
            If MyAcRow.Foreign = True Then
                CurrID = MyAcRow.CurrencyID
                FCurrencyID = CurrID
                CurrRow = Me.MyDataSet.Currency.FindByCurrencyID(CurrID)
                CurrSymbl = CurrRow.Symbol

                Me.ExchangeRateTextBox.Visible = True
                Me.ExchangeRateLabel.Visible = True
                Me.ExchangeRateLabel.Text = "Exchange Rate (" & CurrSymbl & ")"
                FormatMe(Me.ExchangeRateTextBox)
            Else
                ExRate = 1.0
                FCurrencyID = 0
                Me.ExchangeRateTextBox.Visible = False
                Me.ExchangeRateLabel.Visible = False
            End If
        End If

    End Sub

#End Region

#Region "Load List"

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadTitleList()

        Dim item As ListItem 'this is a class file
        Titlecount = 0

        Dim myRow As MainDataSet.TitleRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

            Me.TitleIDComboBox.Items.Clear()
            Me.TitleIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Title

                item = New ListItem(myRow.Title.Trim, myRow.TitleID)

                Titlecount += 1

                If myRow.TitleID = _titleID Then
                    selIndex = Titlecount
                End If


                Me.TitleIDComboBox.Items.Add(item)

            Next

            Me.TitleIDComboBox.Items.Add("   - - -   ")
            Me.TitleIDComboBox.Items.Add("Add Title...")
            Me.TitleIDComboBox.EndUpdate()

            If _titleID > 0 Then
                Me.TitleIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.TitleIDComboBox.SelectedIndex = 0
                Me.TitleIDComboBox.Text = "-Select Title-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Title", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentTitleID() As Integer
        If Me.TitleIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.TitleIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadAccountsList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        Actcount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.APIDComboBox.Items.Clear()
            Me.APIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Accounts

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 8 And myRow.AccountID <> 46 Then

                    str = " - " & myRow.AccountNo.Trim

                    ' Add item to combobox
                    item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                    Actcount += 1

                    If myRow.AccountID = _accountID Then
                        selIndex = Actcount
                    End If


                    Me.APIDComboBox.Items.Add(item)

                End If

            Next

            Me.APIDComboBox.Items.Add("   - - -   ")
            Me.APIDComboBox.Items.Add("Add Account...")
            Me.APIDComboBox.EndUpdate()

            If _accountID > 0 Then
                Me.APIDComboBox.SelectedIndex = selIndex - 1
            Else

                If Actcount > 0 Then
                    Me.APIDComboBox.SelectedIndex = 0
                Else
                    Me.APIDComboBox.SelectedIndex = -1
                    Me.APIDComboBox.Text = "-No Accounts-"
                End If


            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Accounts", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Payee
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentAccountID() As Integer
        If Me.APIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.APIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

    Private Sub ExchangeRateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ExchangeRateTextBox.Leave
        FormatMe(Me.ExchangeRateTextBox)
    End Sub

    Private Sub ExchangeRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExchangeRateTextBox.TextChanged
        ValidateMe(Me.ExchangeRateTextBox)
    End Sub

#Region "FileManagement"

    Private Sub AddFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddFileButton.Click

        Call CheckName(False, False) 'not image file, not rename
        mainMDI.StatusStrip.Text = "Ready"

    End Sub

    Private Sub RenameFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RenameFileButton.Click

        Call CheckName(False, True) 'not image file, is rename

    End Sub

    Private Sub DelFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelFileButton.Click

        Dim result As DialogResult = _
MessageBox.Show("Are you sure you want to delete the selected file(s)?  ", "Delete file(s)", _
MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = Windows.Forms.DialogResult.Yes Then
            'For Each file As String In Me.FileListBox.SelectedItems
            Call RemoveFile(Me.FileListBox.SelectedItem)

        End If

    End Sub

    Private Sub EmailFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailFileButton.Click


    End Sub

    Private Sub PrintFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintFileButton.Click


    End Sub

    Private Sub FileListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.DoubleClick

        If Me.FileListBox.SelectedItems.Count = 1 Then
            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file
            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()
            Dim p As Process = Process.Start(myFile)
        End If

    End Sub

    Private Sub FileListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FileListBox.SelectedIndexChanged

        If Me.FileListBox.SelectedItems.Count = 1 Then

            Me.RenameFileButton.Enabled = True
            Me.DelFileButton.Enabled = True
            Me.EnlargeButton.Enabled = True

            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

            If Not Me.FileListBox.SelectedItem Is Nothing Then

                Dim file As String = Me.FileListBox.SelectedItem
                Dim len As Integer = file.Length
                Dim pos As Integer = file.LastIndexOf(".")
                Dim ext As String = file.Substring(pos, len - pos)

                If ext = ".jpg" Or ext = ".bmp" Or ext = ".jpeg" Or ext = ".png" Or ext = ".gif" Then
                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(docFolder & file)
                    ' Me.FileListBox.Dispose()
                Else
                    'Place icon of the file
                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)
                End If

            End If

        ElseIf Me.FileListBox.SelectedItems.Count > 1 Then

            Me.RenameFileButton.Enabled = False
            Me.DelFileButton.Enabled = True
            Me.EnlargeButton.Enabled = False

            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

        ElseIf Me.FileListBox.SelectedItems.Count = 0 Then

            Me.RenameFileButton.Enabled = False
            Me.DelFileButton.Enabled = False
            Me.EnlargeButton.Enabled = False
            Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)

        End If

        If Me.FileListBox.SelectedIndex = 0 Then
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            Me.MoveButton.Tag = "down"
        ElseIf Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Me.MoveButton.Tag = "up"
        End If

    End Sub

    Private Sub CheckPath(ByVal fileName As String, ByVal pos As Integer)

        If Not Me.FileListBox.SelectedItem Is Nothing Then

            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()

            If System.IO.File.Exists(myFile) = False Then

                Dim msg As DialogResult = MessageBox.Show("The selected file " & Me.FileListBox.SelectedItem & " is either corrupted or does not exist" & _
                vbCr & vbCr & "Please remove it from the list", "Missing file", MessageBoxButtons.OK, _
                MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                'If msg = Windows.Forms.DialogResult.Yes Then
                RemoveFile(Me.FileListBox.SelectedItem)

                If Me.FileListBox.Items.Count > 0 Then
                    Me.FileListBox.SelectedIndex = 0
                    Me.FileListBox.SelectedItem = pos
                    Call CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex)
                End If

                'End If

            Else
                Return
            End If
        End If

    End Sub

    Private Sub RenameFile()

        'Recursively build the folder structure.
        Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
        Dim myFolder As String = docFolder
        Dim index As Integer = Me.FileListBox.SelectedIndex

        Dim len As Integer = oldName.Length
        Dim pos As Integer = oldName.LastIndexOf(".")
        Dim ext As String = oldName.Substring(pos, len - pos)

        Dim newName As String = docFolder & newFile & ext

        'Copy the selected file to the selected folder
        System.IO.File.Copy(oldName, newName, True)

        RemoveFile(Me.FileListBox.SelectedItem)
        Me.FileListBox.Items.Insert(index, newFile & ext)
        Me.FileListBox.SelectedIndex = index

        mainMDI.StatusStrip.Text = "File successfully renamed..."

    End Sub

    Public Shared Function FindIndexInUnsortedArray(ByVal vArray As Object(), ByVal vToSearch As Object) As Boolean

        Dim retVal As Boolean = False
        Dim myArray As Array = DirectCast(vArray, Array)
        Dim found As Integer = Array.IndexOf(myArray, vToSearch)

        'If found <> -1 Then
        If found >= 0 Then
            retVal = True
        End If

        Return retVal

    End Function

    Public Sub CheckName(ByVal image As Boolean, ByVal rename As Boolean)

        Dim ErrorMsg As String = ""
        Dim nameUsed As Boolean = False

        newFile = InputBox("Type the name of the file to add...", "File Name")

        If newFile <> "" Then

            'Check if this name is already used
            If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
            If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

            nameUsed = Me.FileListBox.Tag.ToString.Contains(newFile)

            If nameUsed Then
                ErrorMsg = "This name is already used. Please try another name"
            ElseIf newFile.Contains("|") Then
                ErrorMsg = "The character ""|"" cannot be used as part of the file name"
            End If

            If ErrorMsg <> "" Then
                Dim msg As DialogResult = MsgBox(ErrorMsg, MsgBoxStyle.Exclamation, "File name error")
                If msg = Windows.Forms.DialogResult.OK Then
                    Call CheckName(image, rename)
                ElseIf msg = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If
            End If

            If rename Then Call RenameFile() Else Call AddFile(image) 'not image file

        Else
            MainMDI.StatusLabel.Text = "No Name supplied!"
        End If

    End Sub

    Private Sub AddFile(ByVal image As Boolean)

        'check whether there is another file with the same Name
        Dim dialog As New OpenFileDialog
        'if it is image file the filter the dialog listing
        If image Then dialog.Filter = "Pictures (*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF)|*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF"
        Dim result As DialogResult = dialog.ShowDialog
        'Check to make sure the user didn't click cancel.
        If result = Windows.Forms.DialogResult.OK Then
            'Recursively build the folder structure.
            Dim fileSource As String = dialog.FileName
            Dim len As Integer = fileSource.Length
            Dim pos As Integer = fileSource.LastIndexOf(".")
            Dim ext As String = fileSource.Substring(pos, len - pos)

            'Check whether the folder (Project) exist if not, create a new folder
            Dim MyFolder As String = docFolder
            If System.IO.Directory.Exists(MyFolder) = False Then
                System.IO.Directory.CreateDirectory(MyFolder)
            End If

            'Check whether the file exists
            Dim tempFile As String = MyFolder & newFile & ext

            If System.IO.File.Exists(tempFile) = True Then

                Dim msg As DialogResult = MessageBox.Show("Another file with the same name exists" & vbCr & _
                "Please try a different name", "File name error", MessageBoxButtons.OKCancel)
                If msg = Windows.Forms.DialogResult.OK Then
                    Call CheckName(image, False) 'not rename
                Else
                    Exit Sub
                End If

            Else 'no similar file exists

                'Copy the selected file to the selected folder
                System.IO.File.Copy(fileSource, tempFile)
                Dim cTime As DateTime = System.IO.File.GetCreationTime(tempFile)

                'Assign the ListBox tag for storage
                If Me.FileListBox.Tag.ToString() = "" Then
                    Me.FileListBox.Tag = newFile & ext
                    'ReDim files(0)
                    'files(0) = Me.FileListBox.Tag
                Else
                    Me.FileListBox.Tag &= "|" & newFile & ext
                    'ReDim files(UBound(files) + 1)
                    'files = Me.FileListBox.Tag.ToString.Split("|")
                End If

                mainMDI.StatusStrip.Text = newFile & " successfully added..."

                Me.FileListBox.Items.Add(newFile & ext)
                Me.FileListBox.SelectedItem = newFile & ext

            End If

        End If

    End Sub

    Private Sub RemoveFile(ByVal file As String)

        'Confirm whether the directory is valid
        Dim filePos As Integer = Me.FileListBox.SelectedIndex
        Dim splitter As String = ""
        If filePos > 0 Then splitter = "|"

        Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
        Dim myDir As String = System.IO.Path.GetDirectoryName(oldName)

        'remove the file from the ListBox
        Me.FileListBox.Items.Remove(file)

        'Remove the file from the tags
        Me.FileListBox.Tag = ""
        Dim c As Integer = 0
        For Each item As String In Me.FileListBox.Items
            If Me.FileListBox.Tag = "" Then Me.FileListBox.Tag = item Else Me.FileListBox.Tag &= "|" & item
            c += 1
        Next

        'keep the old filename in the trash been to delete when system refreshes
        If System.IO.File.Exists(oldName) = True Then
            If trashCan = "" Then trashCan = oldName Else trashCan &= "|" & oldName
            'System.IO.File.Delete(oldName)'wont work; keep file in trash until refresh
        End If

        mainMDI.StatusStrip.Text = file & " successfully deleted"

        If Me.FileListBox.Items.Count > 0 Then
            If Me.FileListBox.Items.Count - 1 > filePos Then
                Me.FileListBox.SelectedIndex = filePos
            Else
                Me.FileListBox.SelectedIndex = filePos - 1
            End If
        End If

    End Sub

    'This variable will be the loop stopper
    Private stopped As Boolean = False
    Private direction As String = "Forward"

    ''' <summary>
    ''' Starts the slide show in the backward direction
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BackButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackPlayButton.Click

        Me.StopButton.Enabled = True
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplayed
        ' Me.BackPlayButton.Enabled = False
        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        direction = "backward"
        Call SlideShow()

    End Sub

    ''' <summary>
    ''' Stops the slideshow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StopButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StopButton.Click

        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopped
        ' Me.StopButton.Enabled = False
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        stopped = True

    End Sub

    Private Sub PlayButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PlayButton.Click

        Me.StopButton.Enabled = True
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.played
        ' Me.PlayButton.Enabled = False
        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        direction = "Forward"
        Call SlideShow()

    End Sub

    ''' <summary>
    ''' Initialises the timer variable and calls the slide showing procedure
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SlideShow()

        ' Run this procedure in an appropriate event.
        Call Showing()

        stopped = False
        Timer.Interval = 1500
        Timer.Enabled = True

    End Sub

    ''' <summary>
    ''' Checks system time and executes procedures in every second
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Timer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer.Tick

        If stopped = False Then Call Showing() Else Timer.Enabled = False

    End Sub


    ''' <summary>
    ''' Displays the slides either forward or backward depending on direction set
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Showing()

        If direction = "Forward" Then

            Dim sel As Integer = Me.FileListBox.SelectedIndex
            If Me.FileListBox.Items.Count > sel + 1 Then
                Me.FileListBox.SelectedIndex = sel + 1
            Else 'No listed files
                Me.FileListBox.SelectedIndex = -1
            End If

        Else 'back

            Dim sel As Integer = Me.FileListBox.SelectedIndex
            If Me.FileListBox.SelectedIndex = 0 Then
                Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1
            Else
                If sel > 0 Then
                    Me.FileListBox.SelectedIndex = sel - 1
                ElseIf sel = 0 Then
                    Me.FileListBox.SelectedIndex = sel 'First image
                Else

                End If

            End If

        End If

    End Sub

    ''' <summary>
    ''' Moves the visible slide either up or down depending on the position in teh list
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MoveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MoveButton.Click

        stopped = True

        'If Me.FileListBox.Items.Count > 0 Then
        Dim sel As Integer = Me.FileListBox.SelectedIndex
        Dim count As Integer = Me.FileListBox.Items.Count
        Dim dir As Integer = 1
        Dim rItem As String = Me.FileListBox.SelectedItem

        If sel = 0 Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel

            If count = 2 Then
                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = sel - 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Else
                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            End If

        ElseIf sel = 1 Then

            If Me.MoveButton.Tag = "up" Then

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel - 1

                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown

            Else

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown

            End If

        ElseIf sel = count - 1 Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel - 1

            Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
            Me.FileListBox.SelectedIndex = sel - 1
            Me.MoveButton.Tag = "up"
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

        ElseIf sel = count - 2 Then

            If Me.MoveButton.Tag = "up" Then

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Insert(sel - 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 2
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

            Else

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

            End If

        ElseIf Me.MoveButton.Tag = "down" Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel

            If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Else
                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            End If

        ElseIf Me.MoveButton.Tag = "up" Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel - 1

            If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
                Me.FileListBox.Items.Add(rItem)
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            Else
                Me.FileListBox.Items.Insert(sel - 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            End If

        End If

    End Sub

    Private Sub EnlargeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnlargeButton.Click

        stopped = True

        If Me.FileListBox.SelectedIndex = -1 Then
            MainMDI.StatusLabel.Text = "No File selected!"
        Else
            Dim frm As New EnlargeForm
            frm.Image = docFolder & Me.FileListBox.SelectedItem
            frm.ShowDialog()
        End If

    End Sub

    Private Sub LoadImage()

        If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
        If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

        If Me.FileListBox.Tag <> "" Then

            Dim pic() As String = Me.FileListBox.Tag.ToString.Split("|")
            For Each p As String In pic
                Me.FileListBox.Items.Add(p)
            Next

            If Me.FileListBox.Items.Count > 0 Then Me.FileListBox.SelectedIndex = 0

        End If

    End Sub

    Private Sub FileListBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.TextChanged

        If Me.FileListBox.Items.Count = 0 Then

            Me.PlayButton.Enabled = False
            Me.BackPlayButton.Enabled = False

        ElseIf Me.FileListBox.Items.Count = 1 Then

            Me.BackPlayButton.Enabled = False
            Me.PlayButton.Enabled = False

        ElseIf Me.FileListBox.Items.Count > 1 Then

            Me.BackPlayButton.Enabled = True
            Me.PlayButton.Enabled = True

        End If

    End Sub

#End Region


End Class